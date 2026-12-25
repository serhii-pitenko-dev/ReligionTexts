# M12.1 M11 analysis transfer: shared library. Version 1 (Bridge run 20261224-001). Sourced, never run directly.
#
# Outcome contract (as scripts/backup): exit 0 PASS, exit 1 FAIL (every failed check listed), exit 2 STOP (a precondition
# or usage error; nothing more was done). --result <file> writes a JSON result.
#
# Configuration: --config <file>, a shell file that sets the variables below (see config.example). It holds names
# only, never a password: every database is reached with `docker exec <container> psql` over the container's local
# socket, so no credential passes through these scripts or their logs.
#
#   SRC_CONTAINER SRC_DB SRC_ROLE   the M11 analysis store (read-only role)
#   DST_CONTAINER DST_DB DST_ROLE   the ReligiousTexts database (its owner role, for the load)
#   EXPECT_SRC_SYSTEM_ID            the source cluster's system identifier (pg_control_system), pinned by the operator
#   EXPECT_DST_SYSTEM_ID            the target cluster's system identifier; load.sh refuses any other cluster
#   WORK_DIR                        export directory on the host: new, outside every container; under data/ (gitignored)
#   SOURCE_KEY                      the import record's source key (rt_m11_analysis)
#   NLI_USE                         owner decision: the usage that authorizes the NLI results (empty = not decided)
#   SAMPLE_KEYS                     semantic parity sample: "<revision uuid>:<segment_key>,..."
#   SRC_DUMP_ROLE                   backup-source.sh only: the role pg_dump runs as. The M11 read-only role has no SELECT
#                                   on the 7 identity sequences (observed 2026-12-24), so this is the owner (rt_m11);
#                                   pg_dump reads in its own read-only snapshot
#   RESTORE_CONTAINER RESTORE_DB    verify-source-backup.sh only: an EMPTY database in a disposable container of another
#   RESTORE_ROLE                    cluster (the source image), and a role that may create extensions there (default postgres)
#   SWEEP_A_URL SWEEP_B_URL         api-sweep.sh only: the reference API and the API on the unified schemas

set -Eeuo pipefail
# A psql that stops at a failed gate closes its input early; under Git Bash the resulting SIGPIPE can reach the whole
# process group. Ignore it: writers then get EPIPE (an error, not a signal) and the exit status decides.
trap '' PIPE
export MSYS_NO_PATHCONV=1
M11U_VERSION=1
# Windows form (D:/...) under Git Bash, so Windows programs such as node get a usable path; POSIX form elsewhere.
M11U_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })
M11U_SQL="$M11U_DIR/sql"
M11U_MIGRATION=20261224092632_UnifiedAnalysisSchemas
# Export sections in stream order; s_<name> staging tables in target-load-head.sql.
M11U_SECTIONS=(meta usage_authorization_ref input_revision analysis_unit encoding_config retrieval_method context_method
  classifier_config relation_method analysis_run relation_run embedding context_span unit_context context_embedding candidate
  candidate_source verse_neighbor span_neighborhood pair_judgment context_candidate relation relation_source digest)

_passed=0; _failures=(); _notes=(); _started=$(date -u +%FT%TZ); _result_file=""; _script=$(basename "$0")
pass() { _passed=$((_passed + 1)); echo "PASS $*"; }
fail() { _failures+=("$*"); echo "FAIL $*"; }
note() { _notes+=("$*"); echo "NOTE $*"; }
check() { local name=$1; shift; if "$@"; then pass "$name"; else fail "$name"; fi; }

json_str() { local s=${1//\\/\\\\}; s=${s//\"/\\\"}; s=${s//$'\n'/\\n}; s=${s//$'\t'/\\t}; s=${s//$'\r'/}; printf '"%s"' "$s"; }
json_list() { local first=1 item; printf '['; for item in "$@"; do [ $first -eq 1 ] || printf ', '; first=0; json_str "$item"; done; printf ']'; }

write_result() {
  local result=$1 reason=${2:-}
  [ -n "$_result_file" ] || return 0
  mkdir -p "$(dirname "$_result_file")"
  {
    printf '{\n  "script": %s,\n  "version": %s,\n' "$(json_str "$_script")" "$M11U_VERSION"
    printf '  "startedAt": %s,\n  "endedAt": %s,\n' "$(json_str "$_started")" "$(json_str "$(date -u +%FT%TZ)")"
    printf '  "result": %s,\n  "reason": %s,\n  "passed": %s,\n  "failed": %s,\n' \
      "$(json_str "$result")" "$(json_str "$reason")" "$_passed" "${#_failures[@]}"
    printf '  "failures": %s,\n' "$(json_list ${_failures[@]+"${_failures[@]}"})"
    printf '  "notes": %s\n}\n' "$(json_list ${_notes[@]+"${_notes[@]}"})"
  } > "$_result_file"
}

stop() { echo "STOP $*"; write_result STOP "$*"; exit 2; }

finish() {
  echo "checks passed $_passed, failed ${#_failures[@]}"
  if [ ${#_failures[@]} -eq 0 ] && [ $_passed -gt 0 ]; then echo PASS; write_result PASS; exit 0; fi
  echo FAIL; write_result FAIL "${#_failures[@]} check(s) failed"; exit 1
}

# parse_args "$@": --config, --result and the per-script flags given in $M11U_FLAGS (name=variable pairs).
parse_args() {
  local config=""
  while [ $# -gt 0 ]; do
    case $1 in
      --config) config=${2:?--config needs a file}; shift 2 ;;
      --result) _result_file=${2:?--result needs a file}; shift 2 ;;
      --rehearsal) M11U_REHEARSAL=1; shift ;;
      --pause-seconds) M11U_PAUSE=${2:?}; shift 2 ;;
      --skip-source) M11U_SKIP_SOURCE=1; shift ;;
      --out) M11U_OUT=${2:?--out needs a directory}; shift 2 ;;
      *) stop "unknown argument $1" ;;
    esac
  done
  [ -n "$config" ] || stop "--config <file> is required"
  [ -f "$config" ] || stop "config file not found: $config"
  # shellcheck disable=SC1090
  . "$config"
  : "${SRC_CONTAINER:?} ${SRC_DB:?} ${SRC_ROLE:?} ${DST_CONTAINER:?} ${DST_DB:?} ${DST_ROLE:?} ${WORK_DIR:?} ${SOURCE_KEY:?}"
  NLI_USE=${NLI_USE:-}; SAMPLE_KEYS=${SAMPLE_KEYS:-}; EXPECT_SRC_SYSTEM_ID=${EXPECT_SRC_SYSTEM_ID:-}; EXPECT_DST_SYSTEM_ID=${EXPECT_DST_SYSTEM_ID:-}
  M11U_REHEARSAL=${M11U_REHEARSAL:-0}; M11U_PAUSE=${M11U_PAUSE:-0}; M11U_SKIP_SOURCE=${M11U_SKIP_SOURCE:-0}
  M11U_OUT=${M11U_OUT:-}; RESTORE_CONTAINER=${RESTORE_CONTAINER:-}; RESTORE_DB=${RESTORE_DB:-}; RESTORE_ROLE=${RESTORE_ROLE:-postgres}; SRC_DUMP_ROLE=${SRC_DUMP_ROLE:-}
  SWEEP_A_URL=${SWEEP_A_URL:-}; SWEEP_B_URL=${SWEEP_B_URL:-}
}

# psql over the container's local socket; -X ignores any psqlrc, ON_ERROR_STOP makes every error fatal.
src_psql() { docker exec -i "$SRC_CONTAINER" psql -X -q -v ON_ERROR_STOP=1 -U "$SRC_ROLE" -d "$SRC_DB" "$@"; }
dst_psql() { docker exec -i "$DST_CONTAINER" psql -X -q -v ON_ERROR_STOP=1 -U "$DST_ROLE" -d "$DST_DB" "$@"; }
src_value() { src_psql -At -c "$1"; }
dst_value() { dst_psql -At -c "$1"; }

sha256_file() { sha256sum "$1" | cut -d' ' -f1; }

# The manifest (time-independent: an unchanged source exports the same manifest) and its SHA-256.
manifest_file() { echo "$WORK_DIR/manifest.tsv"; }
manifest_sha() { sha256_file "$(manifest_file)"; }

# verify_work_dir: the manifest and every section file are intact (sizes and SHA-256 as recorded).
verify_work_dir() {
  local m; m=$(manifest_file)
  [ -f "$m" ] || { echo "no manifest in $WORK_DIR"; return 1; }
  [ "$(cat "$WORK_DIR/manifest.sha256")" = "$(manifest_sha)" ] || { echo "manifest.sha256 does not match manifest.tsv"; return 1; }
  local name rows sha bad=0
  while IFS=$'\t' read -r kind name rows sha; do
    [ "$kind" = section ] || continue
    local f="$WORK_DIR/sections/$name.tsv"
    if [ ! -f "$f" ]; then echo "missing section file $name"; bad=1; continue; fi
    [ "$(sha256_file "$f")" = "$sha" ] || { echo "section $name: SHA-256 differs"; bad=1; }
    [ "$(wc -l < "$f" | tr -d ' ')" = "$rows" ] || { echo "section $name: row count differs"; bad=1; }
  done < "$m"
  return $bad
}
