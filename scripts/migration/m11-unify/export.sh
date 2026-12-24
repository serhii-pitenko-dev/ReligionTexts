#!/usr/bin/env bash
# M12.1 M11 analysis transfer: export. Version 1. READ-ONLY on the source; writes only into a new WORK_DIR on the host.
#
# usage: export.sh --config <file> [--result <file>]
#
# One psql session as the source's read-only role runs sql/source-export.sql and sql/source-digest.sql in one
# repeatable-read read-only transaction; the stream is split into sections/<name>.tsv. manifest.tsv records, per
# section, its row count and SHA-256, the source facts and the canonical digest; manifest.sha256 is its hash. The
# export holds hashes of texts, never a text. Refuses a WORK_DIR that exists and is not empty.
. "$(dirname "$0")/common.sh"
parse_args "$@"

if [ -e "$WORK_DIR" ] && [ -n "$(ls -A "$WORK_DIR" 2>/dev/null)" ]; then stop "WORK_DIR $WORK_DIR exists and is not empty"; fi
src_id=$(src_value "SELECT system_identifier FROM pg_control_system()")
[ -n "$EXPECT_SRC_SYSTEM_ID" ] || stop "EXPECT_SRC_SYSTEM_ID is not pinned"
[ "$src_id" = "$EXPECT_SRC_SYSTEM_ID" ] || stop "source cluster $src_id is not the pinned $EXPECT_SRC_SYSTEM_ID"
[ "$(src_value "SHOW default_transaction_read_only")" = on ] || stop "the source role $SRC_ROLE is not read-only by default"

mkdir -p "$WORK_DIR/sections"
stream="$WORK_DIR/export.stream"
started=$(date -u +%FT%TZ)
{
  cat "$M11U_SQL/source-export.sql"
  printf '%s\n' "SET LOCAL work_mem = '256MB';" '\echo --rt-section digest' 'COPY ('
  cat "$M11U_SQL/source-digest.sql"
  printf '%s\n' ') TO STDOUT;' 'COMMIT;'
} | src_psql -At -f - > "$stream"
pass "export stream written ($(wc -c < "$stream" | tr -d ' ') bytes)"

awk -v dir="$WORK_DIR/sections" '
  /^--rt-section / { if (f) close(f); f = dir "/" $2 ".tsv"; printf "" > f; next }
  { if (!f) { print "data before the first section" > "/dev/stderr"; exit 3 } print > f }' "$stream"

for s in "${M11U_SECTIONS[@]}"; do
  check "section $s present" test -f "$WORK_DIR/sections/$s.tsv"
done
[ ${#_failures[@]} -eq 0 ] || finish
check "digest section has 21 tables" test "$(wc -l < "$WORK_DIR/sections/digest.tsv" | tr -d ' ')" = 21

# Section rows agree with the digest's counts (the same snapshot).
digest_n() { awk -F'\t' -v t="$1" '$1 == t { print $2 }' "$WORK_DIR/sections/digest.tsv"; }
rows() { wc -l < "$WORK_DIR/sections/$1.tsv" | tr -d ' '; }
for pair in input_revision:input_revision analysis_unit:analysis_unit encoding_config:encoding_config \
  retrieval_method:retrieval_method context_method:context_method classifier_config:classifier_config \
  relation_method:relation_method embedding:segment_embedding context_span:context_span unit_context:unit_context \
  context_embedding:context_embedding candidate:similarity_candidate candidate_source:similarity_candidate_source \
  verse_neighbor:segment_neighbor span_neighborhood:span_neighborhood pair_judgment:pair_judgment \
  context_candidate:context_candidate relation:passage_relation relation_source:relation_source; do
  check "section ${pair%%:*} rows = digest ${pair##*:} count" test "$(rows "${pair%%:*}")" = "$(digest_n "${pair##*:}")"
done
check "runs: analysis_run + relation_run = digest analysis_run" test $(( $(rows analysis_run) + $(rows relation_run) )) = "$(digest_n analysis_run)"

{
  while IFS=$'\t' read -r k v; do printf 'meta\t%s\t%s\n' "$k" "$v"; done < "$WORK_DIR/sections/meta.tsv"
  for s in "${M11U_SECTIONS[@]}"; do printf 'section\t%s\t%s\t%s\n' "$s" "$(rows "$s")" "$(sha256_file "$WORK_DIR/sections/$s.tsv")"; done
  while IFS=$'\t' read -r t n h; do printf 'digest\t%s\t%s\t%s\n' "$t" "$n" "$h"; done < "$WORK_DIR/sections/digest.tsv"
} > "$(manifest_file)"
manifest_sha > "$WORK_DIR/manifest.sha256"
rm -f "$stream"
{
  printf '{\n  "exportedAt": %s,\n  "finishedAt": %s,\n' "$(json_str "$started")" "$(json_str "$(date -u +%FT%TZ)")"
  printf '  "sourceContainer": %s,\n  "sourceImageId": %s,\n' "$(json_str "$SRC_CONTAINER")" "$(json_str "$(docker inspect -f '{{.Image}}' "$SRC_CONTAINER")")"
  printf '  "sourceDatabase": %s,\n  "sourceRole": %s,\n  "manifestSha256": %s\n}\n' "$(json_str "$SRC_DB")" "$(json_str "$SRC_ROLE")" "$(json_str "$(manifest_sha)")"
} > "$WORK_DIR/export-info.json"
check "work directory verifies against its manifest" verify_work_dir
note "manifest $(manifest_sha)"
finish
