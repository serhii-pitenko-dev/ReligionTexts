#!/usr/bin/env bash
# ReligiousTexts: restore a backup into a NEW, EMPTY database and a NEW, EMPTY store directory. Version 1 (M08, Bridge
# run 20261120-004; replaces the run 20261120-003 evidence script, which printed some failures but exited 0).
#
# usage: bash scripts/backup/restore.sh --target <target.sh> <backup-dir> [--result <file.json>]
# The target file sets PG_CONTAINER and PG_DB (an existing, empty database of a running PostgreSQL container: the
# operator creates it, for example as the only database of a new isolated Compose project) and STORE_DIR (the restored
# store; it must not exist). It never names a protected database: the script refuses a database that has any table.
#
# Fail-fast: the backup must verify first; the store copy must verify exactly; pg_restore runs in one transaction with
# --exit-on-error (an error restores nothing); the restored database's whole fingerprint and release facts must equal
# the backup's. Starting the API on the restored database and store, and the application-level checks, are
# verify-restore.sh's. Exit 0 PASS, 1 FAIL, 2 STOP.
source "$(dirname "${BASH_SOURCE[0]}")/common.sh"
parse_common "$@"
set -- ${RT_ARGS[@]+"${RT_ARGS[@]}"}
[ $# -eq 1 ] || stop "usage: restore.sh --target <target.sh> <backup-dir> [--result <file>]"
BK=$1
need_vars PG_CONTAINER PG_DB STORE_DIR
[ -f "$BK/MANIFEST.json" ] || stop "no MANIFEST.json in $BK"
[ -e "$STORE_DIR" ] && stop "the target store $STORE_DIR exists (never overwritten)"
command -v node >/dev/null 2>&1 || stop "node is required"
WORK=${RESTORE_WORK_DIR:-$(dirname "$STORE_DIR")/restore-work}
mkdir -p "$WORK"
echo "restore v$RT_SCRIPTS_VERSION: $BK -> $PG_CONTAINER/$PG_DB, store $STORE_DIR"

tables=$(echo "SELECT count(*) FROM pg_tables WHERE schemaname = 'public';" | rt_psql "$PG_DB" -At) || stop "the target database $PG_DB cannot be read"
[ "$tables" = "0" ] || stop "the target database $PG_DB has $tables table(s); a restore needs an empty database"
pass "the target database is empty"

backup_ok() { bash "$RT_SCRIPTS_DIR/verify-backup.sh" "$BK" ${RT_TARGET_ARGS[@]+"${RT_TARGET_ARGS[@]}"} --exact-store --result "$WORK/verify-backup.json" > "$WORK/verify-backup.txt" 2>&1; }
check "the backup verifies (verify-backup.sh, exact store)" backup_ok
[ ${#_rt_failures[@]} -eq 0 ] || finish

copy_store() { mkdir -p "$STORE_DIR" && cp -rp "$BK/store/." "$STORE_DIR/"; }
check "the backup's store copied to $STORE_DIR" copy_store
store_ok() { bash "$RT_SCRIPTS_DIR/verify-backup.sh" "$BK" ${RT_TARGET_ARGS[@]+"${RT_TARGET_ARGS[@]}"} --store "$STORE_DIR" --exact-store --no-dump-check --result "$WORK/verify-restored-store.json" > "$WORK/verify-restored-store.txt" 2>&1; }
check "the restored store verifies against the manifest (exact)" store_ok
[ ${#_rt_failures[@]} -eq 0 ] || finish

server_same() { rt_server_version > "$WORK/server-version.txt" && cmp -s "$WORK/server-version.txt" "$BK/db/server-version.txt"; }
if server_same; then pass "the server version equals the source's"; else note "the server version differs from the source's: $(cat "$WORK/server-version.txt" 2>/dev/null | cut -c1-80)"; fi

T=$(date +%s%N)
restore_db() { rt_pg_restore < "$BK/$(manifest_field "$BK/MANIFEST.json" dump.path)" > "$WORK/pg_restore.out" 2> "$WORK/pg_restore.err"; }
check "pg_restore (one transaction, exit on error)" restore_db
echo "  pg_restore $(( ($(date +%s%N) - T) / 1000000 )) ms; stderr $(size_of "$WORK/pg_restore.err") B"
[ ${#_rt_failures[@]} -eq 0 ] || finish

fp_same() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/fingerprint.sql" > "$WORK/fingerprint-restored.txt" && [ -s "$WORK/fingerprint-restored.txt" ] \
  && cmp -s "$WORK/fingerprint-restored.txt" "$BK/db/fingerprint-before-dump.txt"; }
check "the restored database's fingerprint equals the backup's (every table, schema, sequences)" fp_same
facts_same() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/release-facts.sql" > "$WORK/release-facts-restored.json" \
  && node "$(native_path "$RT_SCRIPTS_DIR/compare-facts.js")" "$(native_path "$WORK/release-facts-restored.json")" "$(native_path "$BK/db/release-facts-source.json")"; }
check "the restored release facts equal the backup's" facts_same
finish
