#!/usr/bin/env bash
# M12.1 M11 analysis transfer: isolated tests on disposable synthetic databases. Version 1 (Bridge run 20261224-001).
#
# usage: run-isolated-tests.sh <evidence-dir>
#
# Creates ONLY its own resources, all named rt-m121-test-* and labelled rt.test=m12.1: one network, a target container
# from the live ReligiousTexts PostgreSQL image (no pgvector), a source container from the local M11 pgvector image, an
# API container from the live API image (backward compatibility), and the newly built API on the host (loopback only).
# Data directories are tmpfs: no volume is created. Refuses to start if any such resource or port already exists, and
# removes exactly these resources at the end. Never connects to a live container or database.
#
# Requires: the solution built (Debug), the M11 schema-only dump at $M11_SCHEMA_DUMP, docker, node, curl.

set -Eeuo pipefail
trap '' PIPE   # see common.sh: a closed pipe must give EPIPE, not kill the process group
export MSYS_NO_PATHCONV=1
EVIDENCE=${1:?usage: run-isolated-tests.sh <evidence-dir>}
HERE=$(cd "$(dirname "$0")" && { pwd -W 2>/dev/null || pwd; })
TOOLS=$(cd "$HERE/.." && { pwd -W 2>/dev/null || pwd; })
REPO=$(cd "$HERE/../../../.." && { pwd -W 2>/dev/null || pwd; })
API_DLL="$REPO/backend/ReligiousTexts.Api/bin/Debug/net10.0/ReligiousTexts.Api.dll"
M11_SCHEMA_DUMP=${M11_SCHEMA_DUMP:?set M11_SCHEMA_DUMP to the schema-only dump of the M11 analysis store}

TARGET_IMAGE=sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6   # live religiontexts-postgres-1 image
SOURCE_IMAGE=sha256:73832c22d8f5e02f31b6f8087e7912ad3716a8434790ddcfec19a440a1edda09   # rt-m11-pgvector:20261208-001
OLD_API_IMAGE=sha256:dbc3a911fdd164d41a53a1bb0ef8350189fc192278d7ae24beb7bf880fc2310f  # live religiontexts-api-1 image
STAND_API_IMAGE=sha256:5b6e37d1f17e50468331746b2f83123c42ad273ac0f3cc8f34a4bd6789f9a0ac  # live rt20261208-m11-api-1 image (the M11 stand)
NET=rt-m121-test-net; TGT=rt-m121-test-target; SRC=rt-m121-test-source; OLDAPI=rt-m121-test-api-old; RST=rt-m121-test-restore
TGT_PORT=15491; SRC_PORT=15492; API_PORT=18791; OLDAPI_PORT=18792
LABEL=rt.test=m12.1-20261224-001
# Test-only passwords, generated now, kept only in this process; never written to the evidence.
TGT_PW=$(od -An -N16 -tx1 /dev/urandom | tr -d ' \n'); SRC_PW=$(od -An -N16 -tx1 /dev/urandom | tr -d ' \n')

mkdir -p "$EVIDENCE"
SUMMARY="$EVIDENCE/summary.tsv"; : > "$SUMMARY"
log() { echo "[$(date -u +%H:%M:%S)] $*"; }
record() { printf '%s\t%s\t%s\n' "$1" "$2" "$3" >> "$SUMMARY"; log "$1 $2 $3"; }
# expect <id> <expected exit> <description> <command...>: runs the command, output to <id>.log; records PASS when the
# exit code is the expected one.
expect() {
  local id=$1 want=$2 what=$3; shift 3
  set +e; "$@" > "$EVIDENCE/$id.log" 2>&1; local got=$?; set -e
  if [ "$got" = "$want" ]; then record "$id" PASS "$what (exit $got)"; else record "$id" FAIL "$what (exit $got, expected $want)"; fi
}

tpsql() { local db=$1; shift; docker exec -i "$TGT" psql -X -q -v ON_ERROR_STOP=1 -U religiontexts -d "$db" "$@"; }
spsql() { local db=$1; shift; docker exec -i "$SRC" psql -X -q -v ON_ERROR_STOP=1 -U postgres -d "$db" "$@"; }
api_env() { echo "Host=127.0.0.1;Port=$TGT_PORT;Database=$1;Username=religiontexts;Password=$TGT_PW"; }

# ---- preflight: nothing of ours exists, ports are free, images are present -------------------------------------------
preflight() {
  local bad=0
  for c in $TGT $SRC $OLDAPI $RST; do docker container inspect "$c" > /dev/null 2>&1 && { log "container $c exists"; bad=1; }; done
  docker network inspect "$NET" > /dev/null 2>&1 && { log "network $NET exists"; bad=1; }
  [ -z "$(docker volume ls -q --filter "label=$LABEL")" ] || { log "volumes with $LABEL exist"; bad=1; }
  for p in $TGT_PORT $SRC_PORT $API_PORT $OLDAPI_PORT; do
    netstat -an | grep -E "LISTEN" | grep -qE "[:.]$p[[:space:]]" && { log "port $p is in use"; bad=1; }
  done
  for i in $TARGET_IMAGE $SOURCE_IMAGE $OLD_API_IMAGE $STAND_API_IMAGE; do docker image inspect "$i" > /dev/null 2>&1 || { log "image $i missing"; bad=1; }; done
  [ -f "$API_DLL" ] || { log "API not built: $API_DLL"; bad=1; }
  [ -f "$M11_SCHEMA_DUMP" ] || { log "schema dump missing"; bad=1; }
  return $bad
}

API_PID=""
cleanup() {
  set +e
  [ -n "$API_PID" ] && kill "$API_PID" 2>/dev/null
  for c in $OLDAPI $RST $SRC $TGT; do
    if [ "$(docker inspect -f '{{index .Config.Labels "rt.test"}}' "$c" 2>/dev/null)" = "${LABEL#rt.test=}" ]; then docker rm -f "$c" > /dev/null; fi
  done
  if [ "$(docker network inspect -f '{{index .Labels "rt.test"}}' "$NET" 2>/dev/null)" = "${LABEL#rt.test=}" ]; then docker network rm "$NET" > /dev/null; fi
  docker ps -a --filter "label=$LABEL" --format '{{.Names}}' > "$EVIDENCE/cleanup-remaining-containers.txt"
  docker network ls --filter "label=$LABEL" --format '{{.Name}}' > "$EVIDENCE/cleanup-remaining-networks.txt"
  docker volume ls --filter "label=$LABEL" --format '{{.Name}}' > "$EVIDENCE/cleanup-remaining-volumes.txt"
}

if ! preflight > "$EVIDENCE/preflight.log" 2>&1; then cat "$EVIDENCE/preflight.log"; echo "STOP: the isolated test environment cannot be created safely"; exit 2; fi
record T00 PASS "isolation preflight: no rt-m121-test resource, ports $TGT_PORT/$SRC_PORT/$API_PORT/$OLDAPI_PORT free, images present"
trap cleanup EXIT
trap 'exit 130' INT TERM

docker network create --label "$LABEL" "$NET" > /dev/null
docker run -d --name "$TGT" --label "$LABEL" --network "$NET" -p 127.0.0.1:$TGT_PORT:5432 \
  --mount type=tmpfs,destination=/var/lib/postgresql -e POSTGRES_USER=religiontexts -e POSTGRES_DB=religiontexts \
  -e POSTGRES_PASSWORD="$TGT_PW" "$TARGET_IMAGE" > /dev/null
docker run -d --name "$SRC" --label "$LABEL" --network "$NET" -p 127.0.0.1:$SRC_PORT:5432 \
  --mount type=tmpfs,destination=/var/lib/postgresql -e POSTGRES_PASSWORD="$SRC_PW" "$SOURCE_IMAGE" > /dev/null
for c in $TGT $SRC; do
  for _ in $(seq 1 60); do docker exec "$c" pg_isready -q -U postgres > /dev/null 2>&1 && docker exec "$c" psql -X -q -U "$( [ $c = $TGT ] && echo religiontexts || echo postgres )" -d postgres -c 'SELECT 1' > /dev/null 2>&1 && break; sleep 1; done
done
{ docker inspect -f '{{.Name}} {{.Image}} {{json .Mounts}} {{json .HostConfig.Mounts}}' "$TGT" "$SRC"; docker volume ls --filter "label=$LABEL" -q; } > "$EVIDENCE/resources.txt"
record T01 PASS "isolated containers ready: $TGT ($(docker exec $TGT psql -XAt -U religiontexts -d postgres -c 'SHOW server_version')), $SRC ($(docker exec $SRC psql -XAt -U postgres -d postgres -c 'SHOW server_version'))"

# ---- target databases: migrate with the built CLI, then the synthetic catalogue -------------------------------------
migrate() { ConnectionStrings__Main=$(api_env "$1") Logging__EventLog__LogLevel__Default=None dotnet "$API_DLL" migrate; }
tpsql postgres -c "CREATE DATABASE rt_fx_migrated"
expect T02 0 "migrate a fresh database through all 17 migrations with the built CLI" migrate rt_fx_migrated
tpsql rt_fx_migrated -At -c "SELECT migration_id FROM \"__EFMigrationsHistory\" ORDER BY 1" > "$EVIDENCE/T02-history.txt"
tpsql rt_fx_migrated -At -c "SELECT nspname, obj_description(oid, 'pg_namespace') FROM pg_namespace WHERE nspname IN ('processing', 'embeddings', 'semantics') ORDER BY 1" > "$EVIDENCE/T02-schemas.txt"
tpsql rt_fx_migrated -At -c "SELECT extname FROM pg_extension ORDER BY 1" > "$EVIDENCE/T02-extensions.txt"

# public schema identical before and after the new migration: a database at FullTextSearch vs one at UnifiedAnalysisSchemas.
tpsql postgres -c "CREATE DATABASE rt_fx_previous"
ef_update() { (cd "$REPO" && Logging__EventLog__LogLevel__Default=None dotnet ef database update "$2" --project backend/ReligiousTexts.Infrastructure \
  --startup-project backend/ReligiousTexts.Api --no-build --connection "$(api_env "$1")"); }
expect T03a 0 "migrate a second database only up to FullTextSearch (the live state)" ef_update rt_fx_previous 20261127102340_FullTextSearch
docker exec "$TGT" pg_dump -U religiontexts -s -n public --no-owner rt_fx_previous | grep -v '^\\\(un\)\?restrict ' > "$EVIDENCE/T03-public-previous.sql"
docker exec "$TGT" pg_dump -U religiontexts -s -n public --no-owner rt_fx_migrated | grep -v '^\\\(un\)\?restrict ' > "$EVIDENCE/T03-public-migrated.sql"
expect T03 0 "public schema DDL identical without and with UnifiedAnalysisSchemas (additive migration)" cmp "$EVIDENCE/T03-public-previous.sql" "$EVIDENCE/T03-public-migrated.sql"
expect T03b 0 "apply UnifiedAnalysisSchemas on the FullTextSearch database (the live upgrade path)" migrate rt_fx_previous

fixture_target() { local db=$1; shift; tpsql postgres -c "CREATE DATABASE $db TEMPLATE rt_fx_migrated"; cat "$HERE/fixture-texts.sql" "$HERE/fixture-target.sql" | tpsql "$db" "$@" -f -; }
fixture_target rt_fx_same -v id_offset=0
fixture_target rt_fx_shift -v id_offset=5000
record T04 PASS "synthetic catalogues: rt_fx_same (segment ids as the source) and rt_fx_shift (ids +5000)"

# ---- source: the M11 schema (DDL only) and the synthetic analysis store ---------------------------------------------
spsql postgres -c "CREATE ROLE rt_m11 LOGIN" -c "CREATE ROLE rt_m11_reader LOGIN PASSWORD '$SRC_PW'" \
  -c "ALTER ROLE rt_m11_reader SET default_transaction_read_only = on" -c "CREATE DATABASE rt_m11_fixture OWNER rt_m11"
spsql rt_m11_fixture -f - < "$M11_SCHEMA_DUMP" > "$EVIDENCE/T05-schema-restore.log" 2>&1
cat "$HERE/fixture-texts.sql" "$HERE/fixture-source.sql" | spsql rt_m11_fixture -f - > "$EVIDENCE/T05-fixture.log" 2>&1
spsql rt_m11_fixture -At -c "SELECT 'units', count(*) FROM analysis_unit UNION ALL SELECT 'vectors', (SELECT count(*) FROM embedding_384) + (SELECT count(*) FROM embedding_1024) UNION ALL SELECT 'candidates', count(*) FROM candidate UNION ALL SELECT 'judgments', count(*) FROM pair_judgment UNION ALL SELECT 'relations', count(*) FROM relation UNION ALL SELECT 'context_candidates', count(*) FROM context_candidate" > "$EVIDENCE/T05-counts.txt"
record T05 PASS "synthetic M11 store on the M11 schema version 3: $(tr '\n|' ' =' < "$EVIDENCE/T05-counts.txt")"

SRC_ID=$(docker exec "$SRC" psql -XAt -U postgres -d postgres -c "SELECT system_identifier FROM pg_control_system()")
TGT_ID=$(docker exec "$TGT" psql -XAt -U religiontexts -d postgres -c "SELECT system_identifier FROM pg_control_system()")
SAMPLES="0193f000-0000-7000-8000-000000000041:A.1.1,0193f000-0000-7000-8000-000000000042:B.2.2,0193f000-0000-7000-8000-000000000043:G.1.2"
conf() { # conf <name> <target db> [NLI use] [work dir name]
  cat > "$EVIDENCE/$1.conf" <<EOF
SRC_CONTAINER=$SRC
SRC_DB=${SRC_DB_OVERRIDE:-rt_m11_fixture}
SRC_ROLE=rt_m11_reader
DST_CONTAINER=$TGT
DST_DB=$2
DST_ROLE=religiontexts
EXPECT_SRC_SYSTEM_ID=$SRC_ID
EXPECT_DST_SYSTEM_ID=$TGT_ID
WORK_DIR=$EVIDENCE/work/${4:-export-1}
SOURCE_KEY=rt_m11_analysis
NLI_USE=${3-llm_inference}
SAMPLE_KEYS=$SAMPLES
EOF
}
T() { echo "$TOOLS/$1"; }
counts() { tpsql "$1" -At -c "SELECT (SELECT count(*) FROM processing.input_revision) + (SELECT count(*) FROM processing.analysis_run) + (SELECT count(*) FROM embeddings.segment_embedding) + (SELECT count(*) FROM semantics.pair_judgment) + (SELECT count(*) FROM processing.analysis_import)"; }

# ---- export ------------------------------------------------------------------------------------------------------------
conf happy rt_fx_shift
expect T06 0 "preflight (read-only) on the synthetic pair" bash "$(T preflight.sh)" --config "$EVIDENCE/happy.conf" --result "$EVIDENCE/T06.json"
expect T07 0 "export (read-only source, one snapshot) with manifest" bash "$(T export.sh)" --config "$EVIDENCE/happy.conf" --result "$EVIDENCE/T07.json"
conf happy2 rt_fx_shift llm_inference export-2
expect T08 0 "second export of the unchanged source" bash "$(T export.sh)" --config "$EVIDENCE/happy2.conf"
expect T08b 0 "the two exports have the same manifest (deterministic, byte-identical sections)" cmp "$EVIDENCE/work/export-1/manifest.tsv" "$EVIDENCE/work/export-2/manifest.tsv"
expect T08c 2 "export refuses a non-empty work directory" bash "$(T export.sh)" --config "$EVIDENCE/happy.conf"
grep -c . "$EVIDENCE/work/export-1/manifest.tsv" > /dev/null
expect T08d 1 "no text in the export (no fixture sentence appears in any section)" grep -rl "Placeholder" "$EVIDENCE/work/export-1/sections"

# ---- backup of the source and its independent restore check (another cluster: a third disposable container) --------
docker run -d --name "$RST" --label "$LABEL" --network "$NET" --mount type=tmpfs,destination=/var/lib/postgresql \
  -e POSTGRES_PASSWORD="$SRC_PW" "$SOURCE_IMAGE" > /dev/null
for _ in $(seq 1 60); do docker exec "$RST" psql -X -q -U postgres -d postgres -c 'SELECT 1' > /dev/null 2>&1 && break; sleep 1; done
docker exec "$RST" psql -X -q -U postgres -d postgres -c "CREATE DATABASE rt_m11_restored" -c "CREATE DATABASE rt_m11_restored_bad"
conf backup rt_fx_shift
printf 'RESTORE_CONTAINER=%s\nRESTORE_DB=rt_m11_restored\nSRC_DUMP_ROLE=rt_m11\n' "$RST" >> "$EVIDENCE/backup.conf"
expect T25 0 "backup of the source (digest by the read-only role before and after; pg_dump as the owner in its read-only snapshot)" bash "$(T backup-source.sh)" --config "$EVIDENCE/backup.conf" --out "$EVIDENCE/work/backup-1" --result "$EVIDENCE/T25.json"
expect T25b 2 "backup refuses an existing directory" bash "$(T backup-source.sh)" --config "$EVIDENCE/backup.conf" --out "$EVIDENCE/work/backup-1"
sed 's|^SRC_DUMP_ROLE=.*|SRC_DUMP_ROLE=rt_m11_reader|' "$EVIDENCE/backup.conf" > "$EVIDENCE/backup-reader.conf"
expect T25c 1 "a dump as the read-only role fails (no SELECT on the identity sequences, as on the live store)" bash "$(T backup-source.sh)" --config "$EVIDENCE/backup-reader.conf" --out "$EVIDENCE/work/backup-reader"
grep -q 'lack SELECT privilege on the sequence' "$EVIDENCE/T25c.log" && record T25c-why PASS "pg_dump names the missing sequence privilege" || record T25c-why FAIL "another cause"
expect T26 0 "independent restore into another cluster: same versions, same 21-table digest as at backup time and as the export" \
  bash "$(T verify-source-backup.sh)" --config "$EVIDENCE/backup.conf" --out "$EVIDENCE/work/backup-1" --result "$EVIDENCE/T26.json"
sed "s|^RESTORE_CONTAINER=.*|RESTORE_CONTAINER=$SRC|; s|^RESTORE_DB=.*|RESTORE_DB=postgres|" "$EVIDENCE/backup.conf" > "$EVIDENCE/backup-same-cluster.conf"
expect T27 2 "restore check refuses the source cluster" bash "$(T verify-source-backup.sh)" --config "$EVIDENCE/backup-same-cluster.conf" --out "$EVIDENCE/work/backup-1"
expect T27b 2 "restore check refuses a database that is not empty (the one just restored)" bash "$(T verify-source-backup.sh)" --config "$EVIDENCE/backup.conf" --out "$EVIDENCE/work/backup-1"
cp -r "$EVIDENCE/work/backup-1" "$EVIDENCE/work/backup-corrupt"
printf '\001' | dd of="$EVIDENCE/work/backup-corrupt/analysis.dump" bs=1 seek=4096 conv=notrunc status=none
sed 's|^RESTORE_DB=.*|RESTORE_DB=rt_m11_restored_bad|' "$EVIDENCE/backup.conf" > "$EVIDENCE/backup-bad.conf"
expect T28 1 "restore check fails a dump changed by one byte (before restoring anything)" bash "$(T verify-source-backup.sh)" --config "$EVIDENCE/backup-bad.conf" --out "$EVIDENCE/work/backup-corrupt"
[ "$(docker exec "$RST" psql -XAt -U postgres -d rt_m11_restored_bad -c "SELECT count(*) FROM pg_tables WHERE schemaname = 'public'")" = 0 ] \
  && record T28-empty PASS "nothing restored from the corrupt dump" || record T28-empty FAIL "the corrupt dump was restored"
docker rm -f "$RST" > /dev/null

# ---- negative cases: each on its own database; each must fail closed and leave the target empty ---------------------
neg() { # neg <id> <gate> <db> <fixture vars...>
  local id=$1 gate=$2 db=$3; shift 3
  fixture_target "$db" -v id_offset=5000 "$@"
  conf "$id" "$db" "${NLI_OVERRIDE-llm_inference}"
  sed -i "s|^WORK_DIR=.*|WORK_DIR=$EVIDENCE/work/export-1|" "$EVIDENCE/$id.conf"
  expect "$id" 1 "load fails closed at $gate" bash "$(T load.sh)" --config "$EVIDENCE/$id.conf" --result "$EVIDENCE/$id.json"
  grep -q "RT-GATE $gate" "$EVIDENCE/$id.log" && record "$id-gate" PASS "failure names RT-GATE $gate" || record "$id-gate" FAIL "RT-GATE $gate not reported"
  [ "$(counts "$db")" = 0 ] && record "$id-empty" PASS "target unchanged (0 analysis rows)" || record "$id-empty" FAIL "target changed"
}
neg N01 segment-identity rt_neg_text -v tamper_key=B.1.2
neg N02 revision-identity rt_neg_missing -v missing_work=fixture-gamma
neg N03 revision-identity rt_neg_digest -v digest_work=fixture-beta
neg N04 authorization rt_neg_auth -v "auth_reference=FIXTURE-OTHER"
neg N05 authorization rt_neg_ambiguous -v duplicate_auth=1
neg N06 nli-authorization rt_neg_nli -v no_nli=1
NLI_OVERRIDE="" neg N07 nli-authorization rt_neg_nli_undecided

# Tampered export: one byte changed in a section -> load refuses before connecting a transaction.
cp -r "$EVIDENCE/work/export-1" "$EVIDENCE/work/export-tampered"
sed -i '1s/\(.\)$/\1 /' "$EVIDENCE/work/export-tampered/sections/pair_judgment.tsv"
conf N08 rt_fx_shift llm_inference export-tampered
expect N08 2 "load refuses an export whose section no longer matches its manifest" bash "$(T load.sh)" --config "$EVIDENCE/N08.conf"
# Consistent but wrong export: a vector element changed and the manifest rewritten -> the preservation proof fails.
cp -r "$EVIDENCE/work/export-1" "$EVIDENCE/work/export-forged"
f="$EVIDENCE/work/export-forged/sections/embedding.tsv"
awk -F'\t' 'BEGIN { OFS = "\t" } NR == 3 { sub(/\{[^,]*/, "{0.123456", $6) } { print }' "$f" > "$f.new" && mv "$f.new" "$f"
m="$EVIDENCE/work/export-forged/manifest.tsv"
awk -F'\t' -v sha="$(sha256sum "$f" | cut -d' ' -f1)" 'BEGIN { OFS = "\t" } $1 == "section" && $2 == "embedding" { $4 = sha } { print }' "$m" > "$m.new" && mv "$m.new" "$m"
sha256sum "$m" | cut -d' ' -f1 > "$EVIDENCE/work/export-forged/manifest.sha256"
fixture_target rt_neg_forged -v id_offset=5000
conf N09 rt_neg_forged llm_inference export-forged
expect N09 1 "load of a self-consistent but altered export fails the preservation proof" bash "$(T load.sh)" --config "$EVIDENCE/N09.conf"
grep -q "RT-GATE preservation" "$EVIDENCE/N09.log" && record N09-gate PASS "failure names RT-GATE preservation (segment_embedding)" || record N09-gate FAIL "preservation gate not reported"
[ "$(counts rt_neg_forged)" = 0 ] && record N09-empty PASS "target unchanged" || record N09-empty FAIL "target changed"

# ---- rehearsal, interruption, load, idempotency ------------------------------------------------------------------------
expect T09 0 "rehearsal: every gate, insert and the preservation proof, then rollback" bash "$(T load.sh)" --config "$EVIDENCE/happy.conf" --rehearsal --result "$EVIDENCE/T09.json"
[ "$(counts rt_fx_shift)" = 0 ] && record T09-empty PASS "rehearsal left the target empty" || record T09-empty FAIL "rehearsal left rows"

bash "$(T load.sh)" --config "$EVIDENCE/happy.conf" --pause-seconds 30 > "$EVIDENCE/T10.log" 2>&1 &
LOAD_PID=$!
for _ in $(seq 1 60); do
  w=$(tpsql rt_fx_shift -At -c "SELECT count(*) FROM pg_stat_activity WHERE application_name = 'rt-m11-unify-load' AND query LIKE '%pg_sleep%'")
  [ "$w" = 1 ] && break; sleep 1
done
inflight=$(tpsql rt_fx_shift -At -c "SELECT count(*) FROM pg_stat_activity WHERE application_name = 'rt-m11-unify-load' AND state = 'active'")
tpsql rt_fx_shift -At -c "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE application_name = 'rt-m11-unify-load'" > "$EVIDENCE/T10-terminate.txt"
set +e; wait "$LOAD_PID"; load_exit=$?; set -e
[ "$inflight" = 1 ] && [ "$load_exit" = 1 ] && record T10 PASS "load interrupted after all inserts, before commit (backend terminated); load exit 1" \
  || record T10 FAIL "interruption test: in flight $inflight, exit $load_exit"
[ "$(counts rt_fx_shift)" = 0 ] && record T10-empty PASS "the interrupted load left the target empty" || record T10-empty FAIL "the interrupted load left rows"

expect T11 0 "load after the interruption (same command)" bash "$(T load.sh)" --config "$EVIDENCE/happy.conf" --result "$EVIDENCE/T11.json"
expect T12 0 "verify: digests, unchanged source, integrity, import record, semantic parity" bash "$(T verify.sh)" --config "$EVIDENCE/happy.conf" --result "$EVIDENCE/T12.json"
cp "$EVIDENCE/work/export-1/verify/parity.json" "$EVIDENCE/T12-parity.json" 2>/dev/null || true
tpsql rt_fx_shift -At -c "SELECT row_counts, details->'id_maps' FROM processing.analysis_import" > "$EVIDENCE/T12-import-record.txt"
expect T13 0 "rerun of the load is a no-op (idempotent)" bash "$(T load.sh)" --config "$EVIDENCE/happy.conf"
grep -q "already imported with the same manifest" "$EVIDENCE/T13.log" && record T13-noop PASS "rerun recognized the import record" || record T13-noop FAIL "rerun did not recognize the import"
expect T14 0 "verify after the rerun (nothing changed)" bash "$(T verify.sh)" --config "$EVIDENCE/happy.conf"

# A different export (the source changed after the import) is refused on the imported target.
spsql postgres -c "CREATE DATABASE rt_m11_fixture_changed TEMPLATE rt_m11_fixture"
spsql rt_m11_fixture_changed -c "UPDATE candidate SET score = score + 1e-9 WHERE ctid = (SELECT min(ctid) FROM candidate)"
SRC_DB_OVERRIDE=rt_m11_fixture_changed conf changed rt_fx_shift llm_inference export-changed
expect T15 0 "export of the changed source" bash "$(T export.sh)" --config "$EVIDENCE/changed.conf"
expect T15b 2 "load of another manifest into the imported target stops" bash "$(T load.sh)" --config "$EVIDENCE/changed.conf"

# verify.sh is not vacuous: one probability changed by 1e-6 in a copy of the loaded database must fail its digest.
tpsql postgres -c "CREATE DATABASE rt_fx_drift TEMPLATE rt_fx_shift"
tpsql rt_fx_drift -c "UPDATE semantics.pair_judgment SET entailment = CASE WHEN entailment > 0.5 THEN entailment - 1e-6 ELSE entailment + 1e-6 END WHERE id = (SELECT min(id) FROM semantics.pair_judgment)"
mkdir -p "$EVIDENCE/work/export-drift" && cp -r "$EVIDENCE/work/export-1/sections" "$EVIDENCE/work/export-1/manifest.tsv" "$EVIDENCE/work/export-1/manifest.sha256" "$EVIDENCE/work/export-drift/"
conf drift rt_fx_drift llm_inference export-drift
expect T24 1 "verify detects a changed judgment probability in the target" bash "$(T verify.sh)" --config "$EVIDENCE/drift.conf" --skip-source
[ "$(grep -c '^[<>]' "$EVIDENCE/work/export-drift/verify/target-digest.diff")" = 2 ] && [ "$(grep '^[<>]' "$EVIDENCE/work/export-drift/verify/target-digest.diff" | grep -vc pair_judgment)" = 0 ] && record T24-table PASS "the digest difference is exactly the pair_judgment line (one row changed)" \
  || record T24-table FAIL "digest difference does not name pair_judgment"

fixture_target rt_fx_empty -v id_offset=0   # catalogue present, analysis schemas empty (a copy that has not been loaded)
# ---- constraints of the new schema reject invalid rows (on the loaded database, each in a rolled-back transaction) ----
constraint() { # constraint <id> <expected constraint> <sql>
  local out; out=$(printf 'BEGIN;\n%s;\nROLLBACK;\n' "$3" | tpsql "${CDB:-rt_fx_shift}" -f - 2>&1) && { record "$1" FAIL "accepted: $3"; return; }
  echo "$out" > "$EVIDENCE/$1.log"
  grep -q "$2" <<< "$out" && record "$1" PASS "rejected by $2" || record "$1" FAIL "rejected, but not by $2"
}
constraint C01 ck_segment_embedding_vector "UPDATE embeddings.segment_embedding SET embedding = embedding[1:10] WHERE ctid = (SELECT min(ctid) FROM embeddings.segment_embedding)"
constraint C02 ck_segment_embedding_vector "UPDATE embeddings.segment_embedding SET embedding[1] = 'NaN' WHERE ctid = (SELECT min(ctid) FROM embeddings.segment_embedding)"
constraint C03 ck_segment_embedding_vector "UPDATE embeddings.segment_embedding SET embedding[2] = NULL WHERE ctid = (SELECT min(ctid) FROM embeddings.segment_embedding)"
constraint C04 fk_segment_embedding_encoding_config "UPDATE embeddings.segment_embedding SET dimension = 1024, embedding = array_fill(0.5::real, ARRAY[1024]) WHERE encoding_config_id = (SELECT min(id) FROM embeddings.encoding_config WHERE dimension = 384) AND ctid = (SELECT min(ctid) FROM embeddings.segment_embedding WHERE dimension = 384)"
constraint C05 fk_segment_embedding_encoding_config "INSERT INTO embeddings.segment_embedding SELECT (SELECT id FROM embeddings.encoding_config WHERE unit_kind = 'context_span' AND dimension = 384), segment_id, 384, 'segment', input_sha256, embedding, run_id, created_at FROM embeddings.segment_embedding WHERE dimension = 384 LIMIT 1"
constraint C06 fk_analysis_unit_segment "INSERT INTO processing.analysis_unit VALUES (999999, (SELECT min(revision_id::text)::uuid FROM processing.input_revision))"
constraint C07 "fk_analysis_unit_segment\\|fk_[a-z_]*_analysis_unit" "UPDATE processing.analysis_unit SET revision_id = (SELECT revision_id FROM processing.input_revision ORDER BY scope_order DESC LIMIT 1) WHERE segment_id = (SELECT min(segment_id) FROM processing.analysis_unit)"
constraint C08 "fk_[a-z_]*input_revision" "DELETE FROM processing.input_revision WHERE revision_id = (SELECT revision_id FROM processing.input_revision ORDER BY scope_order LIMIT 1)"
constraint C08b "DELETE of published revision" "DELETE FROM public.text_version_revision WHERE id = (SELECT revision_id FROM processing.input_revision ORDER BY scope_order LIMIT 1)"
constraint C09 ux_pair_judgment_pair "INSERT INTO semantics.pair_judgment (classifier_config_id, premise_context_method_id, premise_segment_id, hypothesis_segment_id, entailment, neutral, contradiction, run_id) SELECT classifier_config_id, premise_context_method_id, premise_segment_id, hypothesis_segment_id, entailment, neutral, contradiction, run_id FROM semantics.pair_judgment WHERE premise_context_method_id IS NULL LIMIT 1"
constraint C10 ck_analysis_run_subject "UPDATE processing.analysis_run SET retrieval_method_id = (SELECT min(id) FROM embeddings.retrieval_method) WHERE kind = 'encode' AND ctid = (SELECT min(ctid) FROM processing.analysis_run WHERE kind = 'encode')"
constraint C11 fk_context_span_member_analysis_unit "UPDATE semantics.context_span_member SET segment_id = (SELECT min(segment_id) FROM processing.analysis_unit u WHERE u.revision_id <> context_span_member.revision_id) WHERE ctid = (SELECT min(ctid) FROM semantics.context_span_member)"
constraint C12 ck_input_authorization_use "UPDATE processing.input_authorization SET use = 'nli' WHERE ctid = (SELECT min(ctid) FROM processing.input_authorization)"
# On the unloaded catalogue: the composite key and the RESTRICT rule on their own (no dependent row, no published guard).
ADMIT="INSERT INTO processing.input_revision (revision_id, content_digest, segment_count, scope_order, admitted_at) SELECT id, content_digest, (SELECT count(*) FROM public.segment s WHERE s.revision_id = r.id), row_number() OVER (ORDER BY id), now() FROM public.text_version_revision r"
CDB=rt_fx_empty constraint C13 fk_analysis_unit_segment "$ADMIT; INSERT INTO processing.analysis_unit (segment_id, revision_id) SELECT s.id, (SELECT min(r.id::text)::uuid FROM public.text_version_revision r WHERE r.id <> s.revision_id) FROM public.segment s ORDER BY s.id LIMIT 1"
CDB=rt_fx_empty constraint C14 fk_analysis_unit_segment "$ADMIT; INSERT INTO processing.analysis_unit (segment_id, revision_id) SELECT id, revision_id FROM public.segment; ALTER TABLE public.segment DISABLE TRIGGER trg_segment_revision_importing; DELETE FROM public.segment WHERE id = (SELECT min(id) FROM public.segment)"

# ---- API: the new build (unified reader vs the M11 reader) and the live image (backward compatibility) ----------------
fixture_load_same() { conf same rt_fx_same llm_inference export-1; bash "$(T load.sh)" --config "$EVIDENCE/same.conf"; }
expect T16 0 "load the same export into rt_fx_same (segment ids equal to the source's)" fixture_load_same
start_api() { # start_api <db> [analysis connection string]
  ( export ConnectionStrings__Main="$(api_env "$1")" Logging__EventLog__LogLevel__Default=None ASPNETCORE_URLS="http://127.0.0.1:$API_PORT"
    [ -n "${2:-}" ] && export ConnectionStrings__Analysis="$2"
    cd "$(dirname "$API_DLL")" && exec dotnet "$API_DLL" ) > "$EVIDENCE/api-$1-${3:-run}.log" 2>&1 &
  API_PID=$!
  for _ in $(seq 1 60); do curl -s -o NUL -w '%{http_code}' "http://127.0.0.1:$API_PORT/health/live" 2>/dev/null | grep -q 200 && return 0; sleep 1; done
  return 1
}
stop_api() { kill "$API_PID" 2>/dev/null || true; wait "$API_PID" 2>/dev/null || true; API_PID=""; for _ in $(seq 1 20); do curl -s -o NUL "http://127.0.0.1:$API_PORT/health/live" 2>/dev/null || return 0; sleep 1; done; }
get() { curl -s "http://127.0.0.1:$API_PORT$1"; }
SEGMENTS="fixture-alpha-v:A.1.1 fixture-beta-v:B.2.2 fixture-gamma-v:G.1.2 fixture-alpha-v:A.2.1"
snap() { # snap <label>
  for s in $SEGMENTS; do get "/api/text-versions/${s%%:*}/similar?segment=${s##*:}" > "$EVIDENCE/api-$1-${s%%:*}-${s##*:}.json"; done
  curl -s -o "$EVIDENCE/api-$1-text.json" -w '%{http_code}' "http://127.0.0.1:$API_PORT/api/text-versions/fixture-alpha-v" > "$EVIDENCE/api-$1-text.code"
  curl -s -o "$EVIDENCE/api-$1-ready.txt" -w '%{http_code}' "http://127.0.0.1:$API_PORT/health/ready" > "$EVIDENCE/api-$1-ready.code"
}
start_api rt_fx_same "Host=127.0.0.1;Port=$SRC_PORT;Database=rt_m11_fixture;Username=rt_m11_reader;Password=$SRC_PW" legacy && snap legacy; stop_api
start_api rt_fx_same "" unified && snap unified; stop_api
start_api rt_fx_empty "" empty && snap empty; stop_api
same=1; for s in $SEGMENTS; do cmp -s "$EVIDENCE/api-legacy-${s%%:*}-${s##*:}.json" "$EVIDENCE/api-unified-${s%%:*}-${s##*:}.json" || same=0; done
analyzed=$(grep -l '"state":"Analyzed"' "$EVIDENCE"/api-unified-*.json 2>/dev/null | wc -l | tr -d ' ')
[ "$same" = 1 ] && [ "$analyzed" -ge 3 ] && record T17 PASS "similar API: unified reader JSON byte-identical to the M11 reader for 4 passages ($analyzed analyzed)" \
  || record T17 FAIL "similar API parity: identical $same, analyzed $analyzed"
grep -q '"NotConfigured"' "$EVIDENCE/api-empty-fixture-alpha-v-A.1.1.json" 2>/dev/null && record T18 PASS "empty analysis schemas: the reader says NotConfigured (as a copy without results today)" \
  || record T18 FAIL "empty schemas did not give NotConfigured"
[ "$(cat "$EVIDENCE/api-unified-ready.code")" = 200 ] && [ "$(cat "$EVIDENCE/api-unified-text.code")" = 200 ] && [ "$(cat "$EVIDENCE/api-empty-text.code")" = 200 ] \
  && record T19 PASS "new build: /health/ready 200 and the text endpoint 200 on the loaded and on the empty migrated database" || record T19 FAIL "new build: ready or text endpoint not 200"

docker run -d --name "$OLDAPI" --label "$LABEL" --network "$NET" -p 127.0.0.1:$OLDAPI_PORT:8080 \
  -e ConnectionStrings__Main="Host=$TGT;Port=5432;Database=rt_fx_same;Username=religiontexts;Password=$TGT_PW" \
  -e Logging__EventLog__LogLevel__Default=None "$OLD_API_IMAGE" > /dev/null
for _ in $(seq 1 60); do curl -s -o NUL -w '%{http_code}' "http://127.0.0.1:$OLDAPI_PORT/health/live" 2>/dev/null | grep -q 200 && break; sleep 1; done
old_ready=$(curl -s -o "$EVIDENCE/api-old-ready.txt" -w '%{http_code}' "http://127.0.0.1:$OLDAPI_PORT/health/ready")
old_text=$(curl -s -o "$EVIDENCE/api-old-text.json" -w '%{http_code}' "http://127.0.0.1:$OLDAPI_PORT/api/text-versions/fixture-alpha-v")
curl -s "http://127.0.0.1:$OLDAPI_PORT/api/text-versions/fixture-alpha-v/similar?segment=A.1.1" > "$EVIDENCE/api-old-similar.json"
docker logs "$OLDAPI" > "$EVIDENCE/api-old-container.log" 2>&1
[ "$old_ready" = 200 ] && [ "$old_text" = 200 ] && record T20 PASS "live API image on the migrated and loaded database: ready 200, text 200 (rollback of the application is safe)" \
  || record T20 FAIL "live API image: ready $old_ready, text $old_text"
docker rm -f "$OLDAPI" > /dev/null

# The stand's image (M11 reader on the separate store) on the migrated and loaded database: rollback of the stand.
docker run -d --name "$OLDAPI" --label "$LABEL" --network "$NET" -p 127.0.0.1:$OLDAPI_PORT:8080 \
  -e ConnectionStrings__Main="Host=$TGT;Port=5432;Database=rt_fx_same;Username=religiontexts;Password=$TGT_PW" \
  -e ConnectionStrings__Analysis="Host=$SRC;Port=5432;Database=rt_m11_fixture;Username=rt_m11_reader;Password=$SRC_PW" \
  -e ImportJobs__Worker__Enabled=false -e Logging__EventLog__LogLevel__Default=None "$STAND_API_IMAGE" > /dev/null
for _ in $(seq 1 60); do curl -s -o NUL -w '%{http_code}' "http://127.0.0.1:$OLDAPI_PORT/health/live" 2>/dev/null | grep -q 200 && break; sleep 1; done
stand_ready=$(curl -s -o "$EVIDENCE/api-stand-ready.txt" -w '%{http_code}' "http://127.0.0.1:$OLDAPI_PORT/health/ready")
curl -s "http://127.0.0.1:$OLDAPI_PORT/api/text-versions/fixture-alpha-v/similar?segment=A.1.1" > "$EVIDENCE/api-stand-similar.json"
docker logs "$OLDAPI" > "$EVIDENCE/api-stand-container.log" 2>&1
grep -q '"state":"Analyzed"' "$EVIDENCE/api-stand-similar.json" && [ "$stand_ready" = 200 ] \
  && record T20b PASS "stand image on the migrated database with its separate store: ready 200, similar Analyzed (JSON identical to the new build's: $(cmp -s "$EVIDENCE/api-stand-similar.json" "$EVIDENCE/api-legacy-fixture-alpha-v-A.1.1.json" && echo yes || echo no))" \
  || record T20b FAIL "stand image: ready $stand_ready, similar not Analyzed"
# The live acceptance sweep, at fixture scale: stand image (M11 reader) as the reference, new build (unified schemas).
start_api rt_fx_same "" sweep
conf sweep rt_fx_same
printf 'SWEEP_A_URL=http://127.0.0.1:%s\nSWEEP_B_URL=http://127.0.0.1:%s\n' "$OLDAPI_PORT" "$API_PORT" >> "$EVIDENCE/sweep.conf"
expect T20c 0 "api-sweep: every analysis unit, stand image (M11 reader) vs new build (unified schemas), byte-identical" \
  bash "$(T api-sweep.sh)" --config "$EVIDENCE/sweep.conf" --out "$EVIDENCE/work/sweep" --result "$EVIDENCE/T20c.json"
stop_api
start_api rt_fx_empty "" sweep-negative
expect T20d 1 "api-sweep detects differences (B on a database whose analysis schemas are empty)" \
  bash "$(T api-sweep.sh)" --config "$EVIDENCE/sweep.conf" --out "$EVIDENCE/work/sweep-negative"
stop_api
docker rm -f "$OLDAPI" > /dev/null

# ---- migration Down and Up on a loaded copy ----------------------------------------------------------------------------
tpsql postgres -c "CREATE DATABASE rt_fx_down TEMPLATE rt_fx_same"
docker exec "$TGT" pg_dump -U religiontexts -a -n public --no-owner rt_fx_down | grep -v '^\\\(un\)\?restrict ' | grep -v '^-- Dumped' > "$EVIDENCE/T21-public-data-before.sql"
expect T21 0 "migration Down (to FullTextSearch) on a loaded database" ef_update rt_fx_down 20261127102340_FullTextSearch
tpsql rt_fx_down -At -c "SELECT count(*) FROM pg_namespace WHERE nspname IN ('processing', 'embeddings', 'semantics')" > "$EVIDENCE/T21-schemas-after-down.txt"
docker exec "$TGT" pg_dump -U religiontexts -a -n public --no-owner rt_fx_down | grep -v '^\\\(un\)\?restrict ' | grep -v '^-- Dumped' | grep -v '20261224092632_UnifiedAnalysisSchemas' > "$EVIDENCE/T21-public-data-after.sql"
grep -v '20261224092632_UnifiedAnalysisSchemas' "$EVIDENCE/T21-public-data-before.sql" > "$EVIDENCE/T21-public-data-before-nohistory.sql"
[ "$(cat "$EVIDENCE/T21-schemas-after-down.txt")" = 0 ] && cmp -s "$EVIDENCE/T21-public-data-before-nohistory.sql" "$EVIDENCE/T21-public-data-after.sql" \
  && record T21b PASS "Down removed the three schemas; public data unchanged (except the migration history row)" || record T21b FAIL "Down result unexpected"
expect T22 0 "migration Up again on the same database" migrate rt_fx_down

# ---- pgvector consideration: real[] vectors usable by pgvector where the extension exists (source container only) ----
spsql postgres -c "CREATE DATABASE rt_m121_pgv"
spsql rt_m121_pgv -f - > "$EVIDENCE/T23-pgvector.log" 2>&1 <<'SQL'
CREATE EXTENSION vector;
CREATE TABLE segment_embedding (encoding_config_id smallint, segment_id bigint, dimension int, embedding real[] NOT NULL,
  PRIMARY KEY (encoding_config_id, segment_id));
INSERT INTO segment_embedding SELECT c, s, 384, (SELECT array_agg(random()::real) FROM generate_series(1, 384) WHERE s > 0)
FROM generate_series(1, 2) c, generate_series(1, 2000) s;
-- One expression index per configuration and dimension (partial): pgvector indexes need a fixed dimension.
CREATE INDEX segment_embedding_c1_hnsw ON segment_embedding USING hnsw ((embedding::vector(384)) vector_cosine_ops) WHERE encoding_config_id = 1;
ANALYZE segment_embedding;
SET enable_seqscan = off;
EXPLAIN (COSTS OFF) SELECT segment_id FROM segment_embedding WHERE encoding_config_id = 1
ORDER BY embedding::vector(384) <=> (SELECT embedding::vector(384) FROM segment_embedding WHERE encoding_config_id = 1 AND segment_id = 7) LIMIT 10;
SELECT 'exact_cast_roundtrip', count(*) FILTER (WHERE (embedding::vector(384))::real[] = embedding) = count(*) FROM segment_embedding;
SQL
grep -q "segment_embedding_c1_hnsw" "$EVIDENCE/T23-pgvector.log" && grep -q "exact_cast_roundtrip | t" "$EVIDENCE/T23-pgvector.log" \
  && record T23 PASS "pgvector (where installed): partial HNSW expression index on real[]::vector(384) is used; real[] <-> vector cast is exact" \
  || record T23 FAIL "pgvector experiment"

# No test password reached the evidence (logs, configs, exports, API output).
if grep -rqF -e "$TGT_PW" -e "$SRC_PW" "$EVIDENCE"; then record T99 FAIL "a test password appears in the evidence"; else record T99 PASS "no test password in the evidence"; fi

log "done"
awk -F'\t' '{ n[$2]++ } END { for (k in n) printf "%s %d\n", k, n[k] }' "$SUMMARY" | sort > "$EVIDENCE/summary-counts.txt"
cat "$EVIDENCE/summary-counts.txt"
awk -F"\t" '$2 == "FAIL" { f = 1 } END { exit f }' "$SUMMARY"
