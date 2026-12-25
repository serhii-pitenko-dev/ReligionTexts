#!/usr/bin/env bash
# ReligiousTexts: verification of a restored target against its backup. Version 1 (M08, Bridge run 20261120-004;
# replaces the run 20261120-003 evidence script, which printed failures but exited 0). Writes no database row and no
# stored file: SQL runs in read-only transactions, the API is only read (GET), and the CLI runs only 'import validate',
# which writes nothing (the fingerprint is taken again afterwards to prove it).
#
# usage: bash scripts/backup/verify-restore.sh --target <target.sh> <backup-dir> <out-dir> [--result <file.json>]
# The target file sets PG_CONTAINER, PG_DB (the restored database), STORE_DIR (the restored store), API_URL and
# API_CONTAINER (an API running on the restored database and store), and defines rt_cli (the application CLI against
# the restored database and store). Optional: REFERENCE_API_URL (an API of the backup source, compared read-only),
# SMOKE_PS1 (scripts/smoke.ps1, run against API_URL when powershell is available).
#
# Every check runs and is counted; any failure makes the result FAIL (exit 1). Exit 2 is a usage or precondition stop.
source "$(dirname "${BASH_SOURCE[0]}")/common.sh"
parse_common "$@"
set -- ${RT_ARGS[@]+"${RT_ARGS[@]}"}
[ $# -eq 2 ] || stop "usage: verify-restore.sh --target <target.sh> <backup-dir> <out-dir> [--result <file>]"
BK=$1; O=$2
need_vars PG_CONTAINER PG_DB STORE_DIR API_URL API_CONTAINER
[ -f "$BK/MANIFEST.json" ] || stop "no MANIFEST.json in $BK"
[ -d "$STORE_DIR" ] || stop "the restored store $STORE_DIR does not exist"
command -v node >/dev/null 2>&1 || stop "node is required"
mkdir -p "$O"
echo "verify-restore v$RT_SCRIPTS_VERSION: $API_URL on $PG_CONTAINER/$PG_DB, store $STORE_DIR, against $BK"

for u in /health/live /health/ready; do
  status_ok() { [ "$(rt_http_status "$API_URL$1")" = "200" ]; }
  check "health $u answers 200" status_ok "$u"
done

mount_ok() { [ "$(norm_path "$(rt_api_mount_source)")" = "$(norm_path "$STORE_DIR")" ]; }
check "the API mounts the restored store at $STORE_MOUNT_DEST" mount_ok
db_ok() { [ "$(rt_api_database)" = "$PG_DB" ]; }
check "the API reads database $PG_DB" db_ok

fp() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/fingerprint.sql" > "$1" && [ -s "$1" ] && cmp -s "$1" "$BK/db/fingerprint-before-dump.txt"; }
check "the database fingerprint equals the backup's" fp "$O/fingerprint.txt"
facts_ok() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/release-facts.sql" > "$O/release-facts.json" \
  && node "$(native_path "$RT_SCRIPTS_DIR/compare-facts.js")" "$(native_path "$O/release-facts.json")" "$(native_path "$BK/db/release-facts-source.json")"; }
check "the release facts equal the backup's" facts_ok

# Every source_file row of the restored database has its file in the restored store, with its SHA-256 and size; the
# row count equals the manifest's; the store holds exactly those files.
rows_file=$O/source-files.tsv
rows_read() { echo "SELECT storage_key || E'\t' || sha256 || E'\t' || size_bytes FROM source_file ORDER BY storage_key;" | rt_psql "$PG_DB" -At > "$rows_file" && [ -s "$rows_file" ]; }
check "source_file rows read" rows_read
row_ok() { [ -f "$STORE_DIR/$1" ] && [ "$(sha256_of "$STORE_DIR/$1")" = "$2" ] && [ "$(size_of "$STORE_DIR/$1")" = "$3" ]; }
n=0
if [ -s "$rows_file" ]; then
  while IFS=$'\t' read -r key sha size; do
    [ -n "$key" ] || continue
    n=$((n + 1)); check "stored file of row $key" row_ok "$key" "$sha" "$size"
  done < "$rows_file"
fi
count_ok() { [ "$n" -gt 0 ] && [ "$n" = "$(manifest_field "$BK/MANIFEST.json" totals.sourceFileCount)" ]; }
check "source_file row count $n equals the manifest's" count_ok
files_ok() { [ "$(cd "$STORE_DIR" && find . -type f | grep -c .)" = "$n" ]; }
check "the restored store holds exactly the $n referenced files" files_ok

# The application reads the restored store: 'import validate' of every published profile must exit 0 and report
# sameAsPublished = true (the stored file still yields exactly the published revision).
profiles=$(node -e 'const j=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"));for(const v of j.versions)if(v.profile)console.log(v.profile)' "$(native_path "$O/release-facts.json")" 2>/dev/null || true)
[ -n "$profiles" ] || fail "no published profile found in the restored release facts"
validate_ok() { # validate_ok <profile>
  rt_cli import validate "$1" > "$O/validate-$1.json" 2> "$O/validate-$1.err" || { echo "  exit $? $(tail -c 300 "$O/validate-$1.err")"; return 1; }
  node -e 'const j=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"));if(j.sameAsPublished!==true){console.log("  sameAsPublished="+j.sameAsPublished);process.exit(1)}' "$(native_path "$O/validate-$1.json")"
}
for p in $profiles; do check "import validate $p: exit 0 and sameAsPublished" validate_ok "$p"; done
check "the fingerprint is unchanged after the validations" fp "$O/fingerprint-after-validate.txt"

if [ -n "${REFERENCE_API_URL:-}" ]; then
  api_same() { node "$(native_path "$RT_SCRIPTS_DIR/api-compare.js")" "$REFERENCE_API_URL" "$API_URL" "$(native_path "$O/api-compare.tsv")" > "$O/api-compare.txt" 2>&1; }
  check "every API read equals the reference API $REFERENCE_API_URL" api_same
  tail -3 "$O/api-compare.txt" 2>/dev/null | sed 's/^/  /' || true
else
  note "no reference API compared (REFERENCE_API_URL not set)"
fi

if [ -n "${SMOKE_PS1:-}" ]; then
  smoke_ok() { powershell -NoProfile -File "$(native_path "$SMOKE_PS1")" -BaseUrl "$API_URL" > "$O/smoke.txt" 2>&1; }
  check "smoke.ps1 against $API_URL" smoke_ok
else
  note "smoke not run (SMOKE_PS1 not set)"
fi
finish
