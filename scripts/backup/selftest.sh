#!/usr/bin/env bash
# ReligiousTexts backup scripts: self-test with fixtures and mocks. Version 1 (M08, Bridge run 20261120-004).
# Touches no Docker container, database or real store: it builds a tiny fixture backup under <out-dir> (which must not
# exist) and runs the four scripts against mock target files that replace every rt_* function. It shows that each
# failure reaches the exit code and the machine result (FAIL exit 1, STOP exit 2) and that the good paths PASS.
#
# Paths may hold spaces and shell characters (run 20261121-001, Codex REVIEW-001 of run 20261120-004): every shell
# assignment written into a generated target file is quoted with printf %q, and no path is substituted into sed.
#
# usage: bash scripts/backup/selftest.sh <out-dir> [--result <file.json>]
source "$(dirname "${BASH_SOURCE[0]}")/common.sh"
parse_common "$@"
set -- ${RT_ARGS[@]+"${RT_ARGS[@]}"}
[ $# -eq 1 ] || stop "usage: selftest.sh <out-dir> [--result <file>]"
X=$1
[ -e "$X" ] && stop "$X exists"
command -v node >/dev/null 2>&1 || stop "node is required"
mkdir -p "$X"
X=$(cd "$X" && pwd)
S=$RT_SCRIPTS_DIR
echo "selftest v$RT_SCRIPTS_VERSION in $X"

# ---- the fixture backup: two stored files, their rows, facts, fingerprint, a fake dump, the manifest ----------------
F=$X/fixture-backup
mkdir -p "$F/db" "$F/store" "$F/config"
mkfile() { mkdir -p "$(dirname "$F/store/$1")"; printf '%s' "$2" > "$F/store/$1"; }
k1=sha256/aa/a1.txt; k2=sha256/bb/b2.zip
mkfile "$k1" "first stored file"
mkfile "$k2" "second stored file, a little longer"
for k in $k1 $k2; do
  printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "id-$k" "dv-$k" "$k" "$(basename "$k")" "https://example.invalid/$k" \
    "$(sha256_of "$F/store/$k")" "$(size_of "$F/store/$k")" "text/plain" "2026-11-20T00:00:00Z"
done > "$F/db/source_file-rows.tsv"
printf '{"versions":[{"profile":"fixture-profile"}],"totals":{"sourceFiles":2},"migrations":{"count":1}}\n' > "$F/db/release-facts-source.json"
printf 'table|a|1|x\ntable|b|2|y\n' > "$F/db/fingerprint-before-dump.txt"
cp "$F/db/fingerprint-before-dump.txt" "$F/db/fingerprint-after-dump.txt"
printf 'PostgreSQL 18.6 (fixture)\n' > "$F/db/server-version.txt"
printf 'PGDMP fixture bytes' > "$F/db/database.dump"
echo "postgres image: postgres:fixture" > "$F/config/images.txt"
node "$(native_path "$S/write-manifest.js")" "$(native_path "$F")" \
  '{"scriptsVersion":1,"start":"s","end":"e","target":"fixture","database":"fixture/db","postgresImage":"postgres:fixture","timingsMs":{"pgDump":0,"storeCopyAndVerify":0}}' > /dev/null
sha256_of "$F/MANIFEST.json" > "$F/MANIFEST.json.sha256"

# ---- the mock target: every external effect is a function reading MOCK_* settings ----------------------------------
cat > "$X/mock-target.sh" <<'EOT'
# Mock target for selftest.sh: no Docker, no database. MOCK_* variables steer the outcomes.
PG_CONTAINER=mock-postgres; PG_DB=mock_db; API_CONTAINER=mock-api; API_URL=http://mock.invalid
rt_psql() {
  local sql; sql=$(cat)
  [ "${MOCK_PSQL_RC:-0}" = "0" ] || { echo "mock psql failure" >&2; return "$MOCK_PSQL_RC"; }
  case "$sql" in
    *pg_tables*) echo "${MOCK_TABLES:-0}";;
    *gexec*) _mock_fp_calls=$(( ${_mock_fp_calls:-0} + 1 ))
      if [ -n "${MOCK_FP_LATER:-}" ] && [ $_mock_fp_calls -gt 1 ]; then cat "$MOCK_FP_LATER"; else cat "${MOCK_FP:-$MOCK_FIXTURE/db/fingerprint-before-dump.txt}"; fi;;
    *storage_key*) awk -F'\t' '{print $3"\t"$6"\t"$7}' "$MOCK_FIXTURE/db/source_file-rows.tsv";;
    *json_build_object*) cat "${MOCK_FACTS:-$MOCK_FIXTURE/db/release-facts-source.json}";;
    *) echo "unexpected SQL" >&2; return 3;;
  esac
}
rt_server_version() { cat "$MOCK_FIXTURE/db/server-version.txt"; }
rt_pg_dump() { [ "${MOCK_DUMP_RC:-0}" = "0" ] || return "$MOCK_DUMP_RC"; printf 'PGDMP mock dump'; }
rt_pg_restore() { cat > /dev/null; return "${MOCK_RESTORE_RC:-0}"; }
rt_pg_image() { echo "postgres:mock"; }
rt_dump_table() {
  case "$2" in
    source_file) echo "COPY public.source_file (id) FROM stdin;"; cat "$MOCK_FIXTURE/db/source_file-rows.tsv"; echo '\.';;
    __EFMigrationsHistory) echo 'COPY public."__EFMigrationsHistory" (migration_id) FROM stdin;'; printf 'm1\t10.0\n'; echo '\.';;
  esac
}
rt_dump_toc() { echo "; mock table of contents"; }
rt_dump_rows_image() { echo "COPY public.source_file (id) FROM stdin;"; cat "$MOCK_FIXTURE/db/source_file-rows.tsv"; echo '\.'; }
rt_http_status() { echo "${MOCK_HEALTH:-200}"; }
rt_api_mount_source() { echo "${MOCK_MOUNT:-$STORE_DIR}"; }
rt_api_database() { echo "$PG_DB"; }
rt_cli() { [ "$1 $2" = "import validate" ] || return 9; printf '{"sameAsPublished": %s}\n' "${MOCK_SAME:-true}"; }
EOT
export MOCK_FIXTURE=$F

# expect <name> <expected-exit> <expected-result> <command...>: runs a script, then checks its exit code and its JSON.
n=0
expect() {
  local name=$1 want_rc=$2 want=$3; shift 3
  n=$((n + 1))
  local res=$X/case-$n.json log=$X/case-$n.txt rc=0
  ( "$@" --result "$res" ) > "$log" 2>&1 || rc=$?
  local got; got=$(node -e 'try{console.log(JSON.parse(require("fs").readFileSync(process.argv[1],"utf8")).result)}catch{console.log("none")}' "$(native_path "$res")")
  if [ "$rc" = "$want_rc" ] && [ "$got" = "$want" ]; then pass "case $n: $name (exit $rc, $got)"
  else fail "case $n: $name: expected exit $want_rc $want, got exit $rc $got (see $log)"; fi
}
copy_backup() { cp -rp "$F" "$X/$1"; }

# verify-backup.sh
expect "verify-backup: intact fixture" 0 PASS bash "$S/verify-backup.sh" "$F" --exact-store --no-dump-check
expect "verify-backup: intact fixture with the (mock) dump check" 0 PASS bash "$S/verify-backup.sh" "$F" --target "$X/mock-target.sh" --exact-store
copy_backup b-missing; mv "$X/b-missing/store/$k2" "$X/b-missing-moved-aside"
expect "verify-backup: a stored file is missing" 1 FAIL bash "$S/verify-backup.sh" "$X/b-missing" --no-dump-check
copy_backup b-altered; printf 'X' | dd of="$X/b-altered/store/$k1" bs=1 seek=3 conv=notrunc status=none
expect "verify-backup: a stored file is altered (same size)" 1 FAIL bash "$S/verify-backup.sh" "$X/b-altered" --no-dump-check
copy_backup b-manifest; sed -i 's/"sizeBytes": 17/"sizeBytes": 18/' "$X/b-manifest/MANIFEST.json"
expect "verify-backup: the manifest was changed after hashing" 1 FAIL bash "$S/verify-backup.sh" "$X/b-manifest" --no-dump-check
copy_backup b-extra; printf 'stray' > "$X/b-extra/store/stray.txt"
expect "verify-backup: an unlisted file with --exact-store" 1 FAIL bash "$S/verify-backup.sh" "$X/b-extra" --exact-store --no-dump-check
expect "verify-backup: an unlisted file without --exact-store (a note)" 0 PASS bash "$S/verify-backup.sh" "$X/b-extra" --no-dump-check
copy_backup b-dumprows; sed -i '1d' "$X/b-dumprows/db/source_file-rows.tsv"
expect "verify-backup: the dump's rows differ from the manifest's (mock dump)" 1 FAIL env MOCK_FIXTURE="$X/b-dumprows" bash "$S/verify-backup.sh" "$X/b-dumprows" --target "$X/mock-target.sh"
expect "verify-backup: no such backup" 2 STOP bash "$S/verify-backup.sh" "$X/does-not-exist"

# backup.sh (mock database)
# set_store <target-file> <dir>: appends the target's STORE_DIR, quoted with %q so that any path stays one word when sourced.
set_store() { printf 'STORE_DIR=%q\n' "$2" >> "$1"; }
set_store "$X/mock-target.sh" "$F/store"
expect "backup: good path (mock database, fixture store)" 0 PASS bash "$S/backup.sh" --target "$X/mock-target.sh" "$X/out-backup-good"
expect "backup: pg_dump fails" 1 FAIL env MOCK_DUMP_RC=1 bash "$S/backup.sh" --target "$X/mock-target.sh" "$X/out-backup-dumpfail"
printf 'table|a|1|changed\n' > "$X/fp-changed.txt"
expect "backup: the database changed during the dump" 1 FAIL env MOCK_FP_LATER="$X/fp-changed.txt" bash "$S/backup.sh" --target "$X/mock-target.sh" "$X/out-backup-fpchange"
expect "backup: the output exists" 2 STOP bash "$S/backup.sh" --target "$X/mock-target.sh" "$X/out-backup-good"
no_manifest() { [ ! -e "$X/out-backup-dumpfail/MANIFEST.json" ]; }
check "case: a failed backup writes no manifest" no_manifest

# restore.sh (mock database)
# target_with_store <name>: a copy of the mock target whose STORE_DIR is $X/<name> (the old line dropped, a quoted one added).
target_with_store() { grep -v '^STORE_DIR=' "$X/mock-target.sh" > "$X/mock-target-$1.sh"; set_store "$X/mock-target-$1.sh" "$X/$1"; echo "$X/mock-target-$1.sh"; }
expect "restore: good path" 0 PASS bash "$S/restore.sh" --target "$(target_with_store r-good)" "$F"
expect "restore: the target database is not empty" 2 STOP env MOCK_TABLES=3 bash "$S/restore.sh" --target "$(target_with_store r-notempty)" "$F"
expect "restore: pg_restore fails" 1 FAIL env MOCK_RESTORE_RC=1 bash "$S/restore.sh" --target "$(target_with_store r-restorefail)" "$F"
expect "restore: the restored fingerprint differs" 1 FAIL env MOCK_FP="$X/fp-changed.txt" bash "$S/restore.sh" --target "$(target_with_store r-fp)" "$F"
expect "restore: the backup does not verify" 1 FAIL bash "$S/restore.sh" --target "$(target_with_store r-bad)" "$X/b-altered"
expect "restore: the target store exists" 2 STOP bash "$S/restore.sh" --target "$(target_with_store r-good)" "$F"

# verify-restore.sh (mock API and database; the restored store of the good restore case)
VT=$(target_with_store r-good)
expect "verify-restore: good path" 0 PASS bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-good"
expect "verify-restore: health answers 500" 1 FAIL env MOCK_HEALTH=500 bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-health"
expect "verify-restore: the API mounts another store" 1 FAIL env MOCK_MOUNT="$F/store" bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-mount"
expect "verify-restore: import validate says sameAsPublished=false" 1 FAIL env MOCK_SAME=false bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-same"
expect "verify-restore: psql fails inside a pipeline" 1 FAIL env MOCK_PSQL_RC=3 bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-psql"
expect "verify-restore: the fingerprint differs" 1 FAIL env MOCK_FP="$X/fp-changed.txt" bash "$S/verify-restore.sh" --target "$VT" "$F" "$X/vr-fp"
mkdir -p "$X/r-missing/$(dirname "$k1")"; cp -p "$X/r-good/$k1" "$X/r-missing/$k1"
expect "verify-restore: a restored stored file is missing" 1 FAIL bash "$S/verify-restore.sh" --target "$(target_with_store r-missing)" "$F" "$X/vr-missing"
cp -rp "$X/r-good" "$X/r-extra"; printf 'stray' > "$X/r-extra/stray.txt"
expect "verify-restore: the restored store holds an extra file" 1 FAIL bash "$S/verify-restore.sh" --target "$(target_with_store r-extra)" "$F" "$X/vr-extra"
finish
