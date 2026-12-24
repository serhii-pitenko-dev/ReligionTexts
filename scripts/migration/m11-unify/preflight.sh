#!/usr/bin/env bash
# M12.1 M11 analysis transfer: preflight. Version 1. READ-ONLY on both databases; writes only its --result file.
#
# usage: preflight.sh --config <file> [--result <file>]
#
# Checks, each PASS or FAIL: the containers run; the clusters are the pinned ones; the source is the reviewed M11
# schema version 3 with pgvector and no running job; the target has the UnifiedAnalysisSchemas migration and empty
# analysis schemas (or this source's import record); every source revision exists in the target by UUID with the same
# content digest and segment count; the embeddings authorization exists again in the target by its natural key with
# an allowed verdict; the NLI use decided by the owner (NLI_USE) has an approved authorization and an allowed verdict;
# free space for the export and for the target's growth.
. "$(dirname "$0")/common.sh"
parse_args "$@"

running() { [ "$(docker inspect -f '{{.State.Running}}' "$1" 2>/dev/null)" = true ]; }
check "source container $SRC_CONTAINER runs" running "$SRC_CONTAINER"
check "target container $DST_CONTAINER runs" running "$DST_CONTAINER"
[ ${#_failures[@]} -eq 0 ] || finish

src_id=$(src_value "SELECT system_identifier FROM pg_control_system()")
dst_id=$(dst_value "SELECT system_identifier FROM pg_control_system()")
note "source system identifier $src_id, target $dst_id"
if [ -n "$EXPECT_SRC_SYSTEM_ID" ]; then check "source is the pinned cluster" test "$src_id" = "$EXPECT_SRC_SYSTEM_ID"; else fail "EXPECT_SRC_SYSTEM_ID is not pinned"; fi
if [ -n "$EXPECT_DST_SYSTEM_ID" ]; then check "target is the pinned cluster" test "$dst_id" = "$EXPECT_DST_SYSTEM_ID"; else fail "EXPECT_DST_SYSTEM_ID is not pinned"; fi
check "source and target are different clusters" test "$src_id" != "$dst_id"

# ---- source ----
check "source role is read-only by default" test "$(src_value "SHOW default_transaction_read_only")" = on
check "source schema version is 3" test "$(src_value "SELECT max(version) FROM schema_version")" = 3
vector=$(src_value "SELECT extversion FROM pg_extension WHERE extname = 'vector'")
note "source pgvector $vector, server $(src_value "SHOW server_version")"
check "source has pgvector" test -n "$vector"
check "source has no running job" test "$(src_value "SELECT (SELECT count(*) FROM analysis_run WHERE status = 'running') + (SELECT count(*) FROM relation_run WHERE status = 'running')")" = 0
others=$(src_value "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND pid <> pg_backend_pid() AND state <> 'idle'")
check "source has no other active session" test "$others" = 0

# ---- target ----
dst_version=$(dst_value "SHOW server_version_num")
note "target server $(dst_value "SHOW server_version")"
check "target is PostgreSQL 18 or later (uuidv7)" test "$dst_version" -ge 180000
check "target has migration $M11U_MIGRATION" test "$(dst_value "SELECT count(*) FROM \"__EFMigrationsHistory\" WHERE migration_id = '$M11U_MIGRATION'")" = 1
marker=$(dst_value "SELECT coalesce((SELECT manifest_sha256 FROM processing.analysis_import WHERE source_key = '$SOURCE_KEY'), '')" 2>/dev/null || echo "?")
rows=$(dst_value "SELECT (SELECT count(*) FROM processing.input_revision) + (SELECT count(*) FROM processing.analysis_unit) + (SELECT count(*) FROM embeddings.encoding_config) + (SELECT count(*) FROM semantics.context_span) + (SELECT count(*) FROM processing.analysis_run)" 2>/dev/null || echo "?")
if [ -n "$marker" ] && [ "$marker" != "?" ]; then
  note "target already has the import record of $SOURCE_KEY (manifest $marker): load.sh will only verify"
  pass "target state is known (imported)"
else
  check "target analysis schemas are empty" test "$rows" = 0
fi

# ---- cross-store identity (read-only on both sides) ----
src_revisions=$(src_value "SELECT string_agg(revision_id || '|' || content_digest || '|' || segment_count || '|' || text_version_key, ',' ORDER BY revision_id) FROM input_revision")
IFS=',' read -r -a revs <<< "$src_revisions"
for r in "${revs[@]}"; do
  IFS='|' read -r rid digest count key <<< "$r"
  got=$(dst_value "SELECT coalesce((SELECT r.status || '|' || coalesce(r.content_digest, '') || '|' || (SELECT count(*) FROM segment g WHERE g.revision_id = r.id) || '|' || tv.key FROM text_version_revision r JOIN text_version tv ON tv.id = r.text_version_id WHERE r.id = '$rid'), 'missing')")
  case $got in
    published"|$digest|$count|$key"|superseded"|$digest|$count|$key") pass "revision $key ($rid) present with equal digest and $count segments" ;;
    *) fail "revision $key ($rid): target has '$got', source digest $digest, $count segments" ;;
  esac
done

auth=$(src_value "SELECT dataset_key || '|' || use || '|' || basis || '|' || decision_reference FROM usage_authorization_ref ORDER BY authorization_id")
while IFS='|' read -r dataset use basis reference; do
  [ -n "$dataset" ] || continue
  esc=${reference//\'/\'\'}
  n=$(dst_value "SELECT count(*) FROM usage_authorization ua JOIN dataset d ON d.id = ua.dataset_id WHERE d.key = '$dataset' AND ua.use = '$use' AND ua.status = 'approved' AND ua.basis = '$basis' AND ua.decision_reference = '$esc'")
  v=$(dst_value "SELECT coalesce((SELECT v.outcome FROM usage_verdict v JOIN dataset d ON d.id = v.dataset_id WHERE d.key = '$dataset' AND v.use = '$use'), 'none')")
  check "target has exactly one approved $use authorization of $dataset with the source's decision reference" test "$n" = 1
  check "target $use verdict of $dataset is allowed" test "$v" = allowed
done <<< "$auth"

if [ -z "$NLI_USE" ]; then
  fail "NLI_USE is empty: the owner has not decided which use authorizes the NLI results (runbook, decision N1)"
else
  datasets=$(src_value "SELECT string_agg(DISTINCT dataset_key, ',') FROM input_revision")
  IFS=',' read -r -a ds <<< "$datasets"
  for d in "${ds[@]}"; do
    n=$(dst_value "SELECT count(*) FROM usage_authorization ua JOIN dataset d ON d.id = ua.dataset_id WHERE d.key = '$d' AND ua.use = '$NLI_USE' AND ua.status = 'approved'")
    v=$(dst_value "SELECT coalesce((SELECT v.outcome FROM usage_verdict v JOIN dataset d ON d.id = v.dataset_id WHERE d.key = '$d' AND v.use = '$NLI_USE'), 'none')")
    check "target has exactly one approved $NLI_USE authorization of $d (NLI results)" test "$n" = 1
    check "target $NLI_USE verdict of $d is allowed" test "$v" = allowed
  done
fi

# ---- space ----
src_bytes=$(src_value "SELECT pg_database_size(current_database())")
note "source database size $src_bytes bytes"
probe=$WORK_DIR; while [ ! -d "$probe" ]; do probe=$(dirname "$probe"); done
host_free_kb=$(df -Pk "$probe" | awk 'NR == 2 { print $4 }')
dst_free_kb=$(docker exec "$DST_CONTAINER" df -Pk /var/lib/postgresql | awk 'NR == 2 { print $4 }')
note "free: host $((host_free_kb / 1024)) MiB at $probe, target data volume $((dst_free_kb / 1024)) MiB"
# Export: about the source size without its text and index pages; target peak: staging + tables + indexes + WAL, about
# three times the source size (runbook, storage estimate). Required with a margin.
check "host free space >= 2 x source size for the export" test $((host_free_kb * 1024)) -ge $((src_bytes * 2))
check "target free space >= 4 x source size for the load" test $((dst_free_kb * 1024)) -ge $((src_bytes * 4))

finish
