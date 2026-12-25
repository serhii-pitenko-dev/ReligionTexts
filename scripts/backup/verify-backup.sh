#!/usr/bin/env bash
# ReligiousTexts: READ-ONLY verification of a backup directory, or of a store directory against a backup's manifest.
# Version 1 (M08, Bridge run 20261120-004; replaces the run 20261120-003 evidence script, which printed failures but
# exited 0 in some paths). Changes nothing.
#
# usage: bash scripts/backup/verify-backup.sh <backup-dir> [--store <dir>] [--exact-store] [--no-dump-check]
#                                             [--result <file.json>]
#   --store <dir>    check this store instead of <backup-dir>/store (for example a restored store)
#   --exact-store    files in the store that the manifest does not name are a failure (use for a restored store)
#   --no-dump-check  do not read the dump with pg_restore (no Docker); recorded as a note, never as a pass
#
# Checks: the manifest's own SHA-256; every listed artifact exists with its size and SHA-256; every stored source file
# named by the manifest exists at <store>/<storageKey> with its SHA-256 and size; the number of source files equals the
# manifest's count; the manifest's source-file rows equal the dump's source_file rows. Exit 0 PASS, 1 FAIL, 2 STOP.
source "$(dirname "${BASH_SOURCE[0]}")/common.sh"
parse_common "$@"
set -- ${RT_ARGS[@]+"${RT_ARGS[@]}"}
[ $# -ge 1 ] || stop "usage: verify-backup.sh <backup-dir> [--store <dir>] [--exact-store] [--no-dump-check] [--result <file>]"
BK=$1; shift
STORE=$BK/store; EXACT=0; DUMPCHECK=1
while [ $# -gt 0 ]; do
  case "$1" in
    --store) [ $# -ge 2 ] || stop "--store needs a directory"; STORE=$2; shift 2;;
    --exact-store) EXACT=1; shift;;
    --no-dump-check) DUMPCHECK=0; shift;;
    *) stop "unknown argument $1";;
  esac
done
_rt_target=${_rt_target:-$BK}
M=$BK/MANIFEST.json
[ -f "$M" ] || stop "no MANIFEST.json in $BK"
[ -f "$M.sha256" ] || stop "no MANIFEST.json.sha256 in $BK"
[ -d "$STORE" ] || stop "store directory $STORE does not exist"
command -v node >/dev/null 2>&1 || stop "node is required to read the manifest"
echo "verify-backup v$RT_SCRIPTS_VERSION: backup $BK, store $STORE (exact: $EXACT)"

manifest_hash_ok() { [ "$(sha256_of "$M")" = "$(tr -d ' \r\n' < "$M.sha256")" ]; }
check "manifest SHA-256 matches MANIFEST.json.sha256" manifest_hash_ok

file_ok() { # file_ok <path> <bytes> <sha256>
  [ -f "$1" ] || { echo "  missing: $1"; return 1; }
  [ "$(size_of "$1")" = "$2" ] || { echo "  size differs: $1"; return 1; }
  [ "$(sha256_of "$1")" = "$3" ] || { echo "  SHA-256 differs: $1"; return 1; }
}

artifacts=$(manifest_artifacts "$M")
na=0
while IFS=$'\t' read -r p bytes sha; do
  [ -n "$p" ] || continue
  na=$((na + 1))
  case "$p" in store/*) f="$STORE/${p#store/}";; *) f="$BK/$p";; esac
  check "artifact $p" file_ok "$f" "$bytes" "$sha"
done <<< "$artifacts"
count_artifacts_ok() { [ "$na" -gt 0 ] && [ "$na" = "$(manifest_field "$M" totals.artifactCount)" ]; }
check "artifact count $na equals the manifest's" count_artifacts_ok

rows=$(manifest_rows "$M")
nr=0
while IFS=$'\t' read -r key sha size; do
  [ -n "$key" ] || continue
  nr=$((nr + 1))
  check "stored source file $key" file_ok "$STORE/$key" "$size" "$sha"
done <<< "$rows"
count_rows_ok() { [ "$nr" -gt 0 ] && [ "$nr" = "$(manifest_field "$M" totals.sourceFileCount)" ]; }
check "source file count $nr equals the manifest's" count_rows_ok

extra=$(cd "$STORE" && find . -type f | sed 's|^\./||' | LC_ALL=C sort | LC_ALL=C comm -23 - <(printf '%s\n' "$rows" | cut -f1 | LC_ALL=C sort))
nextra=$(printf '%s' "$extra" | grep -c . || true)
if [ "$nextra" -gt 0 ]; then
  if [ $EXACT -eq 1 ]; then fail "the store holds $nextra file(s) the manifest does not name: $(printf '%s' "$extra" | head -3 | tr '\n' ' ')"
  else note "the store holds $nextra file(s) the manifest does not name (allowed without --exact-store)"; fi
else
  pass "the store holds no file the manifest does not name"
fi

DUMP=$(manifest_field "$M" dump.path)
if [ $DUMPCHECK -eq 1 ]; then
  [ -n "$DUMP" ] && [ -f "$BK/$DUMP" ] || stop "the manifest names no dump file, or it is missing"
  dump_rows_ok() {
    local img from_dump from_manifest
    img=$(manifest_field "$M" source.postgresImage)
    [ -n "$img" ] || { echo "  the manifest names no postgres image"; return 1; }
    from_dump=$(rt_dump_rows_image "$BK/$DUMP" "$img" \
      | awk '/^COPY public.source_file/{f=1;next} /^\\\.$/{f=0} f' | awk -F'\t' '{print $3"\t"$6"\t"$7}' | LC_ALL=C sort) || return 1
    from_manifest=$(printf '%s\n' "$rows" | LC_ALL=C sort)
    [ -n "$from_dump" ] && [ "$from_dump" = "$from_manifest" ]
  }
  check "the manifest's source files equal the dump's source_file rows" dump_rows_ok
else
  note "dump check not run (--no-dump-check)"
fi
finish
