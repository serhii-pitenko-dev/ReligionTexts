#!/usr/bin/env bash
# ReligiousTexts: a local backup of one database and the stored source files it references. Version 1 (M08, Bridge run
# 20261120-004). Reads the source only: the fingerprint and facts queries and pg_dump run in read-only transactions;
# stored files are copied, never moved. Writes only under <out-dir>, which must not exist (never overwritten). No
# secret is written. A local backup is not an off-site copy; the API image is identified, not exported.
#
# usage: bash scripts/backup/backup.sh --target <target.sh> <out-dir> [--result <file.json>]
# The target file sets PG_CONTAINER, PG_DB and STORE_DIR (the store the database's source_file rows point into), and
# optionally PG_USER (default religiontexts), API_IMAGE (an image reference to identify) and COMPOSE_FILE (copied).
#
# Steps, each stopping the backup at its first failure: fingerprint, dump, fingerprint again (must be identical: no
# write during the dump), facts, the dump's own source_file rows, a verified copy of exactly those files, the manifest,
# then verify-backup.sh on the result (must PASS). Exit 0 PASS, 1 FAIL, 2 STOP.
source "$(dirname "${BASH_SOURCE[0]}")/common.sh"
parse_common "$@"
set -- ${RT_ARGS[@]+"${RT_ARGS[@]}"}
[ $# -eq 1 ] || stop "usage: backup.sh --target <target.sh> <out-dir> [--result <file>]"
OUT=$1
need_vars PG_CONTAINER PG_DB STORE_DIR
[ -e "$OUT" ] && stop "$OUT exists (a backup is never overwritten)"
[ -d "$STORE_DIR" ] || stop "store directory $STORE_DIR does not exist"
command -v node >/dev/null 2>&1 || stop "node is required to write the manifest"
ms_since() { echo $(( ($(date +%s%N) - $1) / 1000000 )); }
START=$(date -u +%FT%TZ)
echo "backup v$RT_SCRIPTS_VERSION: $PG_CONTAINER/$PG_DB -> $OUT (store $STORE_DIR) at $START"
mkdir -p "$OUT/db" "$OUT/store" "$OUT/config"

fingerprint() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/fingerprint.sql" > "$1" && [ -s "$1" ]; }
check "fingerprint before the dump" fingerprint "$OUT/db/fingerprint-before-dump.txt"
[ ${#_rt_failures[@]} -eq 0 ] || finish

T=$(date +%s%N)
dump() { rt_pg_dump > "$OUT/db/database.dump" && [ -s "$OUT/db/database.dump" ]; }
check "pg_dump (read-only transaction, custom format)" dump
DUMP_MS=$(ms_since "$T")
[ ${#_rt_failures[@]} -eq 0 ] || finish
echo "  dump $(size_of "$OUT/db/database.dump") B in $DUMP_MS ms"

check "fingerprint after the dump" fingerprint "$OUT/db/fingerprint-after-dump.txt"
same_fp() { cmp -s "$OUT/db/fingerprint-before-dump.txt" "$OUT/db/fingerprint-after-dump.txt"; }
check "no write during the dump (fingerprints identical)" same_fp
facts() { rt_psql "$PG_DB" -At < "$RT_SCRIPTS_DIR/release-facts.sql" > "$OUT/db/release-facts-source.json" && node -e 'JSON.parse(require("fs").readFileSync(process.argv[1],"utf8"))' "$(native_path "$OUT/db/release-facts-source.json")"; }
check "release facts of the source" facts
versions() { rt_server_version > "$OUT/db/server-version.txt" && [ -s "$OUT/db/server-version.txt" ]; }
check "server version recorded" versions
[ ${#_rt_failures[@]} -eq 0 ] || finish

rows() {
  rt_dump_table "$OUT/db/database.dump" source_file | awk '/^COPY public.source_file/{f=1;next} /^\\\.$/{f=0} f' > "$OUT/db/source_file-rows.tsv" \
    && [ -s "$OUT/db/source_file-rows.tsv" ] \
    && rt_dump_table "$OUT/db/database.dump" __EFMigrationsHistory | awk '/^COPY public."__EFMigrationsHistory"/{f=1;next} /^\\\.$/{f=0} f' > "$OUT/db/migrations.tsv" \
    && [ -s "$OUT/db/migrations.tsv" ] \
    && rt_dump_toc "$OUT/db/database.dump" > "$OUT/db/dump-toc.txt" && [ -s "$OUT/db/dump-toc.txt" ]
}
check "the dump's source_file rows, migrations and table of contents" rows
[ ${#_rt_failures[@]} -eq 0 ] || finish
echo "  the dump references $(grep -c . "$OUT/db/source_file-rows.tsv") stored files and $(grep -c . "$OUT/db/migrations.tsv") migrations"

T=$(date +%s%N)
copy_file() { # copy_file <key> <sha256> <size>
  local src=$STORE_DIR/$1 dst=$OUT/store/$1
  [ -f "$src" ] || { echo "  missing in the source store: $1"; return 1; }
  mkdir -p "$(dirname "$dst")" && cp -p "$src" "$dst" || return 1
  [ "$(sha256_of "$dst")" = "$2" ] && [ "$(size_of "$dst")" = "$3" ] || { echo "  hash or size differs after the copy: $1"; return 1; }
}
while IFS=$'\t' read -r id dv key name url sha size media at; do
  [ -n "$key" ] || continue
  check "copy of $key" copy_file "$key" "$sha" "$size"
done < "$OUT/db/source_file-rows.tsv"
STORE_MS=$(ms_since "$T")
[ ${#_rt_failures[@]} -eq 0 ] || finish

if [ -n "${COMPOSE_FILE:-}" ]; then cp -p "$COMPOSE_FILE" "$OUT/config/docker-compose.yml"; fi
PGIMG=$(rt_pg_image)
{
  echo "postgres image: $PGIMG"
  echo "postgres image id: $(docker image inspect --format '{{.Id}}' "$PGIMG" 2>/dev/null || echo unknown)"
  if [ -n "${API_IMAGE:-}" ]; then
    echo "api image: $API_IMAGE"
    echo "api image id: $(docker image inspect --format '{{.Id}}' "$API_IMAGE" 2>/dev/null || echo unknown)"
  fi
} > "$OUT/config/images.txt"
API_ID=""; [ -n "${API_IMAGE:-}" ] && API_ID=$(docker image inspect --format '{{.Id}}' "$API_IMAGE" 2>/dev/null || true)
META=$(printf '{"scriptsVersion":%s,"start":%s,"end":%s,"target":%s,"database":%s,"apiImageId":%s,"postgresImage":%s,"timingsMs":{"pgDump":%s,"storeCopyAndVerify":%s}}' \
  "$RT_SCRIPTS_VERSION" "$(json_str "$START")" "$(json_str "$(date -u +%FT%TZ)")" "$(json_str "$_rt_target")" "$(json_str "$PG_CONTAINER/$PG_DB")" \
  "$(json_str "$API_ID")" "$(json_str "$PGIMG")" "$DUMP_MS" "$STORE_MS")
manifest() { node "$(native_path "$RT_SCRIPTS_DIR/write-manifest.js")" "$(native_path "$OUT")" "$META" && sha256_of "$OUT/MANIFEST.json" > "$OUT/MANIFEST.json.sha256"; }
check "manifest written" manifest
[ ${#_rt_failures[@]} -eq 0 ] || finish

verify() { bash "$RT_SCRIPTS_DIR/verify-backup.sh" "$OUT" ${RT_TARGET_ARGS[@]+"${RT_TARGET_ARGS[@]}"} --exact-store --result "$OUT/../$(basename "$OUT")-verify.json" > "$OUT/../$(basename "$OUT")-verify.txt" 2>&1; }
check "verify-backup.sh on the new backup (exact store)" verify
echo "backup total $(du -sb "$OUT" | cut -f1) B; end $(date -u +%FT%TZ)"
finish
