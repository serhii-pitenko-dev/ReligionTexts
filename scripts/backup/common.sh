# ReligiousTexts backup/restore scripts: shared library. Version 1 (M08, Bridge run 20261120-004).
#
# Sourced by backup.sh, verify-backup.sh, restore.sh, verify-restore.sh and selftest.sh; never run directly.
#
# Outcome contract (every script):
#   exit 0  PASS: every check passed.
#   exit 1  FAIL: at least one check failed; every failed check is listed, none is skipped silently.
#   exit 2  STOP: a precondition or usage error; nothing (more) was done.
#   The machine result is a JSON file (--result <file>) with "result": "PASS" | "FAIL" | "STOP".
#
# Errors are never swallowed: the scripts run with errexit, nounset and pipefail, a check is a function whose exit
# status decides it (a failing command inside a pipeline fails the pipeline), and a failed check is recorded and counted.
#
# External effects go through the rt_* functions below. A target file (--target <file>, a shell file sourced after this
# library) sets the target's variables and may replace any rt_* function; selftest.sh replaces them with mocks to show
# that every failure reaches the exit code without touching Docker or a database.

set -Eeuo pipefail
export MSYS_NO_PATHCONV=1
RT_SCRIPTS_VERSION=1
RT_SCRIPTS_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)

# ---- outcome accounting -------------------------------------------------------------------------------------------
_rt_passed=0
_rt_failures=()
_rt_notes=()
_rt_started=$(date -u +%FT%TZ)
_rt_result_file=""
_rt_script=""
_rt_target=""

pass() { _rt_passed=$((_rt_passed + 1)); echo "PASS $*"; }
fail() { _rt_failures+=("$*"); echo "FAIL $*"; }
note() { _rt_notes+=("$*"); echo "NOTE $*"; }

# check <name> <command...>: runs the command; its exit status decides. Output of the command is kept.
check() {
  local name=$1; shift
  if "$@"; then pass "$name"; else fail "$name"; fi
}

json_str() {
  local s=${1//\\/\\\\}
  s=${s//\"/\\\"}; s=${s//$'\n'/\\n}; s=${s//$'\t'/\\t}; s=${s//$'\r'/}
  printf '"%s"' "$s"
}

json_list() {
  local first=1 item
  printf '['
  for item in "$@"; do
    [ $first -eq 1 ] || printf ', '
    first=0; json_str "$item"
  done
  printf ']'
}

# write_result <PASS|FAIL|STOP> [reason]
write_result() {
  local result=$1 reason=${2:-}
  [ -n "$_rt_result_file" ] || return 0
  mkdir -p "$(dirname "$_rt_result_file")"
  {
    printf '{\n  "script": %s,\n  "scriptsVersion": %s,\n  "target": %s,\n' "$(json_str "$_rt_script")" "$RT_SCRIPTS_VERSION" "$(json_str "$_rt_target")"
    printf '  "startedAt": %s,\n  "endedAt": %s,\n' "$(json_str "$_rt_started")" "$(json_str "$(date -u +%FT%TZ)")"
    printf '  "result": %s,\n  "reason": %s,\n' "$(json_str "$result")" "$(json_str "$reason")"
    printf '  "passed": %s,\n  "failed": %s,\n' "$_rt_passed" "${#_rt_failures[@]}"
    printf '  "failures": %s,\n' "$(json_list ${_rt_failures[@]+"${_rt_failures[@]}"})"
    printf '  "notes": %s\n}\n' "$(json_list ${_rt_notes[@]+"${_rt_notes[@]}"})"
  } > "$_rt_result_file"
}

# finish: PASS (exit 0) when no check failed and at least one passed; FAIL (exit 1) otherwise.
finish() {
  if [ ${#_rt_failures[@]} -eq 0 ] && [ $_rt_passed -gt 0 ]; then
    echo "checks passed $_rt_passed, failed 0"; echo "PASS"; write_result PASS; exit 0
  fi
  echo "checks passed $_rt_passed, failed ${#_rt_failures[@]}"
  [ $_rt_passed -gt 0 ] || [ ${#_rt_failures[@]} -gt 0 ] || _rt_failures+=("no check ran")
  echo "FAIL"; write_result FAIL "${#_rt_failures[@]} check(s) failed"; exit 1
}

# stop <reason>: a precondition or usage error (exit 2). Nothing further runs.
stop() { echo "STOP $*"; write_result STOP "$*"; exit 2; }

# An unexpected command failure outside a check is never ignored: it ends the script as STOP with the line number.
trap 'rc=$?; echo "STOP unexpected failure (exit $rc) at line $LINENO: $BASH_COMMAND"; write_result STOP "unexpected failure (exit $rc) at line $LINENO"; exit 2' ERR

# ---- arguments ----------------------------------------------------------------------------------------------------
# parse_common "$@": --target <file> (sourced), --result <file>; the remaining arguments are left in RT_ARGS.
RT_ARGS=()
RT_TARGET_ARGS=()
parse_common() {
  _rt_script=$(basename "$0")
  while [ $# -gt 0 ]; do
    case "$1" in
      --target) [ $# -ge 2 ] || stop "--target needs a file"; _rt_target=$2; RT_TARGET_ARGS=(--target "$2")
        [ -f "$2" ] || stop "target file $2 does not exist"
        # shellcheck disable=SC1090
        source "$2"; shift 2;;
      --result) [ $# -ge 2 ] || stop "--result needs a file"; _rt_result_file=$2; shift 2;;
      *) RT_ARGS+=("$1"); shift;;
    esac
  done
}

need_vars() { local v; for v in "$@"; do [ -n "${!v:-}" ] || stop "the target file does not set $v"; done; }

# ---- helpers ------------------------------------------------------------------------------------------------------
sha256_of() { sha256sum "$1" | cut -d' ' -f1; }
size_of() { stat -c %s "$1"; }
# A path as Docker or a person may write it: lower case, forward slashes, no trailing slash.
norm_path() { printf '%s' "$1" | tr '\\' '/' | tr '[:upper:]' '[:lower:]' | sed 's:/*$::'; }
# A path for node on Windows (Git Bash) or as is elsewhere.
native_path() { if command -v cygpath >/dev/null 2>&1; then cygpath -w "$1"; else printf '%s' "$1"; fi; }
manifest_field() { node -e 'const m=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"));const v=process.argv[2].split(".").reduce((o,k)=>o==null?o:o[k],m);console.log(v==null?"":v)' "$(native_path "$1")" "$2"; }
manifest_rows() { node -e 'const m=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"));for(const r of m.sourceFiles)console.log([r.storageKey,r.sha256,r.sizeBytes].join("\t"))' "$(native_path "$1")"; }
manifest_artifacts() { node -e 'const m=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"));for(const a of m.artifacts)console.log([a.path,a.bytes,a.sha256].join("\t"))' "$(native_path "$1")"; }

# ---- external effects (a target file may replace any of these) ------------------------------------------------------
PG_USER=${PG_USER:-religiontexts}
STORE_MOUNT_DEST=${STORE_MOUNT_DEST:-/data/source-files}

# rt_psql <db> [psql args]: SQL from stdin, in a read-only default transaction, stopping at the first error.
rt_psql() {
  local db=$1; shift
  docker exec -i -e PGOPTIONS='-c default_transaction_read_only=on' "$PG_CONTAINER" psql -X -q -v ON_ERROR_STOP=1 -U "$PG_USER" -d "$db" "$@"
}
# rt_pg_dump: a custom-format dump of PG_DB to stdout, in a read-only transaction.
rt_pg_dump() { docker exec -e PGOPTIONS='-c default_transaction_read_only=on' "$PG_CONTAINER" pg_dump -Fc -U "$PG_USER" -d "$PG_DB"; }
# rt_pg_restore: restores the dump on stdin into PG_DB in one transaction; any error rolls everything back.
rt_pg_restore() { docker exec -i "$PG_CONTAINER" pg_restore --exit-on-error --single-transaction --no-owner --no-privileges -U "$PG_USER" -d "$PG_DB"; }
rt_pg_image() { docker inspect --format '{{.Config.Image}}' "$PG_CONTAINER"; }
rt_server_version() { echo "SELECT version();" | rt_psql "$PG_DB" -At; }
# rt_dump_table <dump> <table>: the data section of one table, read from a dump file in a throwaway container without
# network (no database is touched).
rt_dump_table() { docker run --rm -i --network none --entrypoint pg_restore "$(rt_pg_image)" -a -t "$2" -f - < "$1"; }
# rt_dump_rows_image <dump> <postgres-image>: the source_file data section of a dump file, read in a throwaway container.
rt_dump_rows_image() { docker run --rm -i --network none --entrypoint pg_restore "$2" -a -t source_file -f - < "$1"; }
rt_dump_toc() { docker run --rm -i --network none --entrypoint pg_restore "$(rt_pg_image)" -l < "$1"; }
# rt_http_status <url>: the HTTP status code (000 when unreachable).
rt_http_status() { curl -sS --max-time 30 -o /dev/null -w '%{http_code}' "$1" 2>/dev/null || true; }
rt_http_get() { curl -sS --max-time 60 -f "$1"; }
# rt_api_mount_source: the host path mounted at STORE_MOUNT_DEST in API_CONTAINER.
rt_api_mount_source() {
  docker inspect --format '{{range .Mounts}}{{if eq .Destination "'"$STORE_MOUNT_DEST"'"}}{{.Source}}{{end}}{{end}}' "$API_CONTAINER"
}
rt_api_database() {
  docker exec "$API_CONTAINER" printenv ConnectionStrings__Main | tr ';' '\n' | sed -n 's/^Database=//p'
}
# rt_cli <args>: the application CLI against the target database and store. No default: the target file defines it
# when a script needs it (verify-restore.sh uses it only for 'import validate', which writes nothing).
rt_cli() { echo "rt_cli is not defined by the target file" >&2; return 2; }

# MSYS (Git Bash) gives native curl the literal /dev/null; use NUL there.
case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*)
  rt_http_status() { curl -sS --max-time 30 -o NUL -w '%{http_code}' "$1" 2>/dev/null || true; };;
esac
