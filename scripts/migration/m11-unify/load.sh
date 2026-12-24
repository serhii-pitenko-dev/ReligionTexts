#!/usr/bin/env bash
# M12.1 M11 analysis transfer: load. Version 1. WRITES to the target database, in one transaction, only after approval.
#
# usage: load.sh --config <file> [--rehearsal] [--pause-seconds <n>] [--result <file>]
#
#   --rehearsal       run every gate, insert and the preservation proof, then ROLL BACK (nothing stays)
#   --pause-seconds   test hook: sleep inside the transaction before the commit decision (interruption tests)
#
# Refuses unless: the target is the pinned cluster (EXPECT_DST_SYSTEM_ID) and has the UnifiedAnalysisSchemas migration;
# WORK_DIR verifies against its manifest. Idempotent: when the target already holds this source's import record with
# the same manifest, nothing is loaded and the result is PASS (verify.sh confirms the data); with another manifest it
# stops. Interruption at any point leaves the target as it was (one transaction): rerun the same command.
. "$(dirname "$0")/common.sh"
parse_args "$@"

[ -n "$EXPECT_DST_SYSTEM_ID" ] || stop "EXPECT_DST_SYSTEM_ID is not pinned"
dst_id=$(dst_value "SELECT system_identifier FROM pg_control_system()")
[ "$dst_id" = "$EXPECT_DST_SYSTEM_ID" ] || stop "target cluster $dst_id is not the pinned $EXPECT_DST_SYSTEM_ID"
[ "$(dst_value "SELECT count(*) FROM \"__EFMigrationsHistory\" WHERE migration_id = '$M11U_MIGRATION'")" = 1 ] \
  || stop "the target database lacks migration $M11U_MIGRATION (apply it with the migrate command first)"
verify_work_dir || stop "WORK_DIR $WORK_DIR does not verify against its manifest"
pass "work directory verifies against its manifest"
manifest=$(manifest_sha)

existing=$(dst_value "SELECT coalesce((SELECT manifest_sha256 FROM processing.analysis_import WHERE source_key = '$SOURCE_KEY'), '')")
if [ -n "$existing" ]; then
  if [ "$existing" = "$manifest" ]; then
    note "the target already holds $SOURCE_KEY with manifest $manifest: nothing to load (idempotent rerun)"
    pass "already imported with the same manifest"
    finish
  fi
  stop "the target holds $SOURCE_KEY with another manifest ($existing); this export is $manifest. Investigate; do not load twice"
fi

commit=true; [ "$M11U_REHEARSAL" = 1 ] && commit=false
log="$WORK_DIR/load-$(date -u +%Y%m%dT%H%M%SZ).log"
note "load log $log"
set +e
{
  cat "$M11U_SQL/target-load-head.sql"
  for s in "${M11U_SECTIONS[@]}"; do
    printf 'COPY s_%s FROM STDIN;\n' "$s"
    cat "$WORK_DIR/sections/$s.tsv"
    printf '\\.\n'
  done
  cat "$M11U_SQL/target-load-tail.sql"
  echo 'CREATE TEMP TABLE t_digest ON COMMIT DROP AS'
  cat "$M11U_SQL/target-digest.sql"
  echo ';'
  cat "$M11U_SQL/target-load-finish.sql"
} | dst_psql -At -v source_key="$SOURCE_KEY" -v manifest_sha256="$manifest" -v nli_use="$NLI_USE" \
    -v commit="$commit" -v pause_seconds="$M11U_PAUSE" -f - > "$log" 2>&1
status=${PIPESTATUS[1]}
set -e
grep -E '^(ERROR|FATAL|RT-LOAD|psql:)' "$log" | sed 's/^/  /' || true

if [ "$status" -ne 0 ]; then
  gate=$(grep -o 'RT-GATE [a-z-]*' "$log" | head -n 1 || true)
  fail "load transaction failed (psql exit $status${gate:+, $gate}); the target is unchanged"
  finish
fi
if [ "$commit" = true ]; then
  check "load committed" grep -q '^RT-LOAD committed' "$log"
  check "import record written" test "$(dst_value "SELECT manifest_sha256 FROM processing.analysis_import WHERE source_key = '$SOURCE_KEY'")" = "$manifest"
  # Planner statistics for the new rows (the reader's queries); outside the load transaction.
  dst_psql -c "ANALYZE processing.input_revision, processing.input_authorization, processing.analysis_unit, processing.analysis_run,
    embeddings.encoding_config, embeddings.segment_embedding, embeddings.context_embedding, embeddings.retrieval_method,
    embeddings.similarity_candidate, embeddings.similarity_candidate_source, embeddings.segment_neighbor, embeddings.span_neighborhood,
    semantics.context_method, semantics.context_span, semantics.context_span_member, semantics.unit_context, semantics.classifier_config,
    semantics.pair_judgment, semantics.relation_method, semantics.context_candidate, semantics.passage_relation, semantics.relation_source" \
    && pass "statistics updated" || fail "ANALYZE failed (data is committed; rerun ANALYZE)"
else
  check "rehearsal verified and rolled back" grep -q '^RT-LOAD rehearsal rolled back' "$log"
  check "rehearsal left no import record" test "$(dst_value "SELECT count(*) FROM processing.analysis_import WHERE source_key = '$SOURCE_KEY'")" = 0
fi
finish
