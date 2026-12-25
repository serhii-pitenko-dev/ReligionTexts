#!/usr/bin/env bash
# M12.1 M11 analysis transfer: logical backup of the M11 analysis store. Version 1. READ-ONLY on the source; writes
# only into a new directory on the host.
#
# usage: backup-source.sh --config <file> --out <dir> [--result <file>]
#
# scripts/backup/backup.sh covers a ReligiousTexts database and its file store; the M11 store has another schema and no
# file store, so it has this one. Steps: the canonical digest (sql/source-digest.sql) in a read-only transaction;
# pg_dump in custom format as SRC_DUMP_ROLE (the read-only role cannot read the sequences), in its own read-only
# snapshot; the digest again (must be identical: nothing was written during the dump); the dump's table of contents;
# BACKUP.tsv with the dump's SHA-256 and size, the source facts and the digest.
# verify-source-backup.sh restores it into another cluster and proves it holds the same rows.
. "$(dirname "$0")/common.sh"
parse_args "$@"
OUT=$M11U_OUT
[ -n "$OUT" ] || stop "--out <dir> is required"
[ -e "$OUT" ] && stop "$OUT exists (a backup is never overwritten)"
src_id=$(src_value "SELECT system_identifier FROM pg_control_system()")
[ -n "$EXPECT_SRC_SYSTEM_ID" ] || stop "EXPECT_SRC_SYSTEM_ID is not pinned"
[ "$src_id" = "$EXPECT_SRC_SYSTEM_ID" ] || stop "source cluster $src_id is not the pinned $EXPECT_SRC_SYSTEM_ID"
[ "$(src_value "SHOW default_transaction_read_only")" = on ] || stop "the source role $SRC_ROLE is not read-only by default"
[ -n "$SRC_DUMP_ROLE" ] || stop "SRC_DUMP_ROLE is not set (the role pg_dump runs as; see common.sh)"
mkdir -p "$OUT"

digest() { { printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' "SET LOCAL work_mem = '256MB';" 'COPY ('
  cat "$M11U_SQL/source-digest.sql"; printf '%s\n' ') TO STDOUT;' 'COMMIT;'; } | src_psql -At -f - > "$1" && [ "$(wc -l < "$1" | tr -d ' ')" = 21 ]; }
check "canonical digest before the dump (21 tables)" digest "$OUT/digest-before.tsv"
[ ${#_failures[@]} -eq 0 ] || finish

started=$(date +%s)
dump() { docker exec "$SRC_CONTAINER" pg_dump -U "$SRC_DUMP_ROLE" -d "$SRC_DB" -Fc > "$OUT/analysis.dump" && [ -s "$OUT/analysis.dump" ]; }
check "pg_dump (custom format, as $SRC_DUMP_ROLE, in its own read-only snapshot)" dump
seconds=$(( $(date +%s) - started ))
[ ${#_failures[@]} -eq 0 ] || finish
check "canonical digest after the dump" digest "$OUT/digest-after.tsv"
check "no write during the dump (digests identical)" cmp -s "$OUT/digest-before.tsv" "$OUT/digest-after.tsv"
toc() { docker exec -i "$SRC_CONTAINER" pg_restore -l < "$OUT/analysis.dump" > "$OUT/analysis.toc" && grep -q "TABLE DATA" "$OUT/analysis.toc"; }
check "the dump's table of contents is readable and has table data" toc
tables=$(grep -c " TABLE DATA " "$OUT/analysis.toc" || true)
check "table data entries for every table of the source ($tables)" test "$tables" = "$(src_value "SELECT count(*) FROM pg_tables WHERE schemaname = 'public'")"

{
  printf 'format\trt-m11-backup-1\n'
  printf 'database\t%s\n' "$SRC_DB"
  printf 'system_identifier\t%s\n' "$src_id"
  printf 'server_version_num\t%s\n' "$(src_value "SHOW server_version_num")"
  printf 'extensions\t%s\n' "$(src_value "SELECT string_agg(extname || ' ' || extversion, ', ' ORDER BY extname) FROM pg_extension")"
  printf 'schema_version\t%s\n' "$(src_value "SELECT max(version) FROM schema_version")"
  printf 'database_size_bytes\t%s\n' "$(src_value "SELECT pg_database_size(current_database())")"
  printf 'dump_sha256\t%s\n' "$(sha256_file "$OUT/analysis.dump")"
  printf 'dump_bytes\t%s\n' "$(wc -c < "$OUT/analysis.dump" | tr -d ' ')"
  printf 'dump_seconds\t%s\n' "$seconds"
  printf 'digest_sha256\t%s\n' "$(sha256_file "$OUT/digest-before.tsv")"
  printf 'taken_at\t%s\n' "$(date -u +%FT%TZ)"
} > "$OUT/BACKUP.tsv"
pass "BACKUP.tsv written (dump $(wc -c < "$OUT/analysis.dump" | tr -d ' ') B in $seconds s)"
finish
