#!/usr/bin/env bash
# M12.1 M11 analysis transfer: independent restore check of a backup-source.sh backup. Version 1. Never touches the
# source: it reads the backup directory and writes only into RESTORE_DB, an EMPTY database of ANOTHER cluster (a
# disposable container from the source's image, created by the operator for this check and removed afterwards).
#
# usage: verify-source-backup.sh --config <file> --out <backup-dir> [--result <file>]
#
# The dump's SHA-256 must match BACKUP.tsv; pg_restore runs in one transaction with --exit-on-error; the restored
# database's server version, extensions and schema version must match the backup's facts, and its canonical digest
# (sql/source-digest.sql: row counts and SHA-256 of all 21 transferred tables) must equal the digest taken at backup
# time. When WORK_DIR holds an export, the digest must also equal that export's manifest digest.
. "$(dirname "$0")/common.sh"
parse_args "$@"
BK=$M11U_OUT
[ -n "$BK" ] || stop "--out <backup-dir> is required"
[ -f "$BK/BACKUP.tsv" ] && [ -f "$BK/analysis.dump" ] || stop "no backup in $BK"
[ -n "$RESTORE_CONTAINER" ] && [ -n "$RESTORE_DB" ] || stop "RESTORE_CONTAINER and RESTORE_DB must name the restore database"
fact() { awk -F'\t' -v k="$1" '$1 == k { print $2 }' "$BK/BACKUP.tsv"; }
rst_psql() { docker exec -i "$RESTORE_CONTAINER" psql -X -q -v ON_ERROR_STOP=1 -U "$RESTORE_ROLE" -d "$RESTORE_DB" "$@"; }
rst_value() { rst_psql -At -c "$1"; }

rst_id=$(rst_value "SELECT system_identifier FROM pg_control_system()") || stop "the restore database cannot be reached"
[ "$rst_id" != "$(fact system_identifier)" ] || stop "the restore database is in the source cluster; use a disposable container"
[ -z "$EXPECT_DST_SYSTEM_ID" ] || [ "$rst_id" != "$EXPECT_DST_SYSTEM_ID" ] || stop "the restore database is in the target cluster"
[ "$(rst_value "SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname NOT IN ('pg_catalog', 'information_schema', 'pg_toast') AND c.relkind IN ('r', 'p', 'v', 'm', 'S')")" = 0 ] \
  || stop "the restore database $RESTORE_DB is not empty"
pass "restore database is empty and in another cluster ($rst_id)"

check "dump SHA-256 matches BACKUP.tsv" test "$(sha256_file "$BK/analysis.dump")" = "$(fact dump_sha256)"
check "digest file SHA-256 matches BACKUP.tsv" test "$(sha256_file "$BK/digest-before.tsv")" = "$(fact digest_sha256)"
[ ${#_failures[@]} -eq 0 ] || finish
restore() { docker exec -i "$RESTORE_CONTAINER" pg_restore -U "$RESTORE_ROLE" -d "$RESTORE_DB" --single-transaction --exit-on-error \
  --no-owner --no-privileges < "$BK/analysis.dump" > "$BK/restore.log" 2>&1; }
check "pg_restore in one transaction, exit on error" restore
[ ${#_failures[@]} -eq 0 ] || { tail -5 "$BK/restore.log"; finish; }

check "server major version matches" test "$(( $(rst_value "SHOW server_version_num") / 10000 ))" = "$(( $(fact server_version_num) / 10000 ))"
check "extensions and versions match" test "$(rst_value "SELECT string_agg(extname || ' ' || extversion, ', ' ORDER BY extname) FROM pg_extension")" = "$(fact extensions)"
check "schema version matches" test "$(rst_value "SELECT max(version) FROM schema_version")" = "$(fact schema_version)"
{ printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' "SET LOCAL work_mem = '256MB';" 'COPY ('
  cat "$M11U_SQL/source-digest.sql"; printf '%s\n' ') TO STDOUT;' 'COMMIT;'; } | rst_psql -At -f - > "$BK/digest-restored.tsv"
check "restored digest equals the digest at backup time (21 tables, counts and SHA-256)" cmp -s "$BK/digest-before.tsv" "$BK/digest-restored.tsv"
if [ -f "$WORK_DIR/sections/digest.tsv" ]; then
  check "restored digest equals the export's manifest digest" cmp -s "$WORK_DIR/sections/digest.tsv" "$BK/digest-restored.tsv"
else
  note "no export in WORK_DIR; the comparison with an export manifest was not made"
fi
finish
