# M07-B/C deployment runbook

**Prepared and executed:** 2026-11-13 by the worker (Claude Code), Bridge run 20261113-002, task 001 · Related: [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md) · [M07_PROGRESS](M07_PROGRESS.md) · [STATUS](STATUS.md) · [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) (the executed M07-A runbook this one follows) · [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md)

**Authorization.** On 2026-11-13 the owner accepted blocks M07-B and M07-C after the independent review of run 20261113-001 (REVIEW-001), and explicitly approved the five closeout steps. Run 20261113-002's owner-approved goal covers this local rollout: the read-only backup with an isolated restore check, an isolated upgrade and API-rollback rehearsal, the deployment, the checks, and API-only rollback or containment when a gate fails. It excludes any database restore, Down migration or destructive reversal. Commit and push are authorized after an independent review of the rollout, and are reserved for the coordinator (Codex); this runbook does not commit. It adds no decision and does not complete M07.

**Executed on 2026-11-13; now a historical runbook.**
- Run 20261113-002 extracted the blocks from this file, froze them, and ran them in the attempt `backups/m07bc-deployment/attempt-20261113t173341z` (gitignored).
- Every block passed on its first run. M07-B and M07-C are deployed to the local stack; the API runs `sha256:43f8ce6e…`.
- The results are in [M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002) and [STATUS](STATUS.md).
- The executed version has SHA-256 `6ea18e9dee027446b165cac209dbfed0a8c079bc177ff566bd02d0ec7bd7e754`. It is frozen, with its blocks, in `data/verification/20261113-002/runbook/` (gitignored). Only this paragraph changed afterwards; the rest keeps the executed wording.

The runbook deploys blocks M07-B and M07-C to the local stack (`religiontexts`). It pins the reviewed candidate by image ID, applies only the migrations `CatalogueCollections` and `CatalogueReferenceSchemes`, records the curated collections, schemes and locators, and recreates only `api`. PostgreSQL, its container and its volume are not touched.

## 1. Inputs

| Item | Value |
|---|---|
| **Candidate image** | `religiontexts-api:verify-m07c-20261113`, ID `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4`, created 2026-11-13T09:47:45.611Z by `docker build -f backend/Dockerfile` on the working tree (`d5625650` plus the B/C changes) |
| **Reviewed as** | This image ran in the isolated projects `rtm07c-*`. The independent review (run 20261113-001, REVIEW-001) ran it on `rtm07c-fresh`: smoke 66/66, browser 103/103 |
| **Live now (M07-A)** | `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`, tagged `local`, `m07a-20261110` and `verify-m07a-r1-20261110`. Migrations `InitialSlice`, `CatalogueTraditions` |
| **PostgreSQL** | `postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6`, container `religiontexts-postgres-1`, volume `religiontexts_pgdata`. Never restarted or recreated |
| **Migrations to apply** | Exactly `20261112212207_CatalogueCollections` and `20261113094610_CatalogueReferenceSchemes`. Any other pending migration stops the run |
| **Curated files** | `Curation/Library/collections.json`, `reference-schemes.json` (and M07-A's `catalogue.json`, unchanged) |

**Source parity: evidence, not proof.** File times and hashes do not prove that the image was built byte for byte from the code in the working tree. The run therefore relies on the image ID that was tested and reviewed, and step 0 records the build-input evidence that is available:
- no non-Markdown build input (the Docker build context: `backend/`, `frontend/`, `nuget.config`, `Directory.*.props`, without `bin/` and `obj/`) is newer than the image; only `backend/README.md` and `frontend/README.md` are;
- the 18 files that the image carries verbatim (the 3 curated JSON files and the 15 static `wwwroot` files) have the same SHA-256 in the image and in the working tree.

Compiled code (C#, Razor, `.resx`) cannot be compared this way. A non-Markdown build input newer than the image stops the run.

**Promote, do not rebuild.** No image is built. `local` moves to the candidate by ID; every gate checks image IDs, not tags.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m07a-20261113` | M07-A `sha256:dcfb0963…` | **New**, from `m07a-20261110`. If it exists it must already be M07-A; never re-pointed |
| `religiontexts-api:m07bc-20261113` | candidate `sha256:43f8ce6e…` | **New** release tag. If it exists it must already be the candidate; never re-pointed |
| `religiontexts-api:local` | M07-A → candidate | **Moved** in step 4; moved back only by the recovery blocks |
| every other `religiontexts-api` tag | unchanged | Kept. Step 4 checks that only these three lines changed |

## 2. Expected deltas

**Live state** (`live_state`), by stage:

| Stage | Migrations | B/C tables | collection / name / member | scheme / level / level name / canonical | locator set / locators | Digest |
|---|---|---|---|---|---|---|
| Before (`PRE`) | 2 | 0 | — | — | — | — |
| After `migrate` (`MIGRATED`) | 4 | 9 | 0 / 0 / 0 | 0 / 0 / 0 / 0 | 0 / 0 | — |
| After `catalogue collections` (`COLL`) | 4 | 9 | 1 / 3 / 1 | 0 / 0 / 0 / 0 | 0 / 0 | — |
| After `catalogue schemes` (`SCHEMES`) | 4 | 9 | 1 / 3 / 1 | 1 / 3 / 9 / 1 | 0 / 0 | — |
| After `catalogue locators` (`FINAL`) | 4 | 9 | 1 / 3 / 1 | 1 / 3 / 9 / 1 | 1 / 879 | `0057dce809be5e0600ac8693f2fd4fc2a90065b0824b940dd46cf9dc75794e76` |

If `migrate` commits the first migration only, the state `MIGB` (3 migrations, 3 collection tables) can occur; it is accepted only on a resumed attempt.

**Content.** The new rows, projected without database IDs or times by `bc-content.sql` (below), must equal `bc-content.expected.txt`: the same projection taken from the reviewed isolated copy `rtm07c-upgrade` (an M07-A live dump upgraded with this candidate). It holds the collection `new-testament` (`partial_selection`, names en/uk/ru, member 1 = work `john`, no label), the scheme `nt-verse` (`book_chapter_verse`, levels book/chapter/verse with 9 names), `john` → `nt-verse` with prefix `John`, and the locator set of `synodal-john`'s current revision (`usfx_bcv` v1, 879 locators). The listing hash computed in SQL equals the digest the application recorded, every locator's segment is of the set's revision, and no segment of that revision lacks a locator.

**Unchanged:**
- the 15 original tables (source, rights, import, work, revision, division, segment): their row fingerprints, compared with the backup baseline at every stage;
- the identifiers (IDs, keys, hashes, revisions, import runs): only the two migration-history lines are added;
- the M07-A catalogue rows (`tradition` 2, `tradition_name` 6, `work_tradition_association` 1): row count and row hash;
- the source store (`data/source-files`): SHA-256 of every file;
- PostgreSQL: container ID, image, start time, restart count, mounts, server start time, and the volume.

**Schema.** Nothing removed or changed. Additions only on the nine new tables, the function `collection_member_no_cycle` with its trigger, and, on the existing table `segment`, the unique constraint `ak_segment_id_revision_id` and its index. The live schema after `migrate` must equal the rehearsal's exactly.

## 3. Shell conventions

The conventions are those of the executed M07-A runbook ([M07A_DEPLOYMENT_PLAN §4](M07A_DEPLOYMENT_PLAN.md#4-shell-conventions-and-helpers)), with its Windows erratum:
- Git Bash from the repository root, `MSYS_NO_PATHCONV=1`, and the native `curl` with `-o NUL`, never `/dev/null`.
- Every block is one subshell with `set -euC -o pipefail`. `errexit_guard` ends it if `set -e` is not in effect. No mutation's output goes through a pipe: `logrun` and `capture` write the output and the real exit status to a new file.
- `-C` (noclobber) refuses to overwrite an existing file. A block passes only when it writes its marker (`<step>.ok`). Each block checks the markers it depends on.
- A failed block is never run again in the same attempt folder. Read the state, then start a new attempt (§6).

Each block was run by a small wrapper that sources the prelude and then the block file in a fresh Git Bash process: `run-block.sh <block>`. It writes a start and an end line, with the exit status, to `runs.log`. The step 7 block ran inside `with-poll.sh`, which polls readiness during the switch. Both are in the evidence folder.

**Attempts.** `begin_attempt` creates a new folder, `backups/m07bc-deployment/attempt-<UTC time>` (gitignored), and fails if it exists. That attempt's backup is the baseline (`BASE`). `begin_resume <folder>` is for a run after a partial rollout: it creates a new folder for the logs and keeps the earlier attempt's verified backup and rehearsal as the baseline. A post-change database is never dumped as a baseline.

### Prelude and helpers

```bash
# [block: prelude]
set -o pipefail
export MSYS_NO_PATHCONV=1
BROOT="backups/m07bc-deployment"                     # gitignored (/backups/); a one-off location for this rollout
V="data/verification/20261113-002"                   # gitignored (/data/): this run's evidence
SQL="data/verification/20261109-004/sql"             # fingerprints, identifiers, schema-objects (pinned in step 0)
CATSQL="data/verification/20261112-001/sql/catalogue.sql"
CONTSQL="$V/runbook/bc-content.sql"; CONTEXP="$V/runbook/bc-content.expected.txt"
RROOT=$(pwd -W)                                       # D:/Development/ReligionTexts, for Compose env files
CAND="religiontexts-api:verify-m07c-20261113"
CAND_ID="sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4"
M07A="religiontexts-api:m07a-20261110"
M07A_ID="sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7"
PG="postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6"
PG_ID="sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6"
REL="religiontexts-api:m07bc-20261113"
RB="religiontexts-api:rollback-m07a-20261113"
MIGS="20261112212207_CatalogueCollections, 20261113094610_CatalogueReferenceSchemes"
DIGEST="0057dce809be5e0600ac8693f2fd4fc2a90065b0824b940dd46cf9dc75794e76"
TAGS="local m07a-20261110 verify-m07a-r1-20261110 verify-m07a-20261109 m06-20261109 rollback-m06-20261109 rollback-m05-20261105 verify-t006-20261108-final verify-t006-20261108 verify-m07b-20261112 verify-m07c-20261113 m07bc-20261113 rollback-m07a-20261113"
st() { printf 'migrations|%s\nmig_b|%s\nmig_c|%s\nbc_tables|%s\ncollection|%s\ncollection_name|%s\ncollection_member|%s\nreference_scheme|%s\nreference_scheme_level|%s\nreference_scheme_level_name|%s\nwork_canonical_scheme|%s\nsegment_locator_set|%s\nsegment_locator|%s\nlocator_digest|%s' "$@"; }
PRE_STATE=$(st 2 0 0 0 -1 -1 -1 -1 -1 -1 -1 -1 -1 -)
MIGB_STATE=$(st 3 1 0 3 0 0 0 -1 -1 -1 -1 -1 -1 -)
MIGRATED_STATE=$(st 4 1 1 9 0 0 0 0 0 0 0 0 0 -)
COLL_STATE=$(st 4 1 1 9 1 3 1 0 0 0 0 0 0 -)
SCHEMES_STATE=$(st 4 1 1 9 1 3 1 1 3 9 1 0 0 -)
FINAL_STATE=$(st 4 1 1 9 1 3 1 1 3 9 1 1 879 "$DIGEST")

stop_()  { echo "STOP: $*" >&2; return 1; }
errexit_guard() {   # only as a block's first command. Two probes: each catches contexts the other misses
  local a="$(set -e; false; echo ignored)" b=; read -r b < <(set -e; false; echo ignored) || true
  [ -z "$a$b" ] || { echo "STOP: set -e is not in effect: paste the block at the prompt as it is" >&2; exit 1; }; }
logrun() { local log=$1 rc=0; shift; [ ! -e "$log" ] || { stop_ "$log already exists"; return 1; }
           "$@" >"$log" 2>&1 || rc=$?; echo "exit=$rc" >>"$log"; cat "$log"; return "$rc"; }
capture() { local out=$1 log=$2 rc=0; shift 2; [ ! -e "$out" ] && [ ! -e "$log" ] || { stop_ "$out or $log already exists"; return 1; }
           "$@" >"$out" 2>"$log" || rc=$?; echo "exit=$rc" >>"$log"; cat "$log"; return "$rc"; }   # binary stdout to $out
count()  { local n rc=0; n=$(grep -c -e "$1" "${@:2}") || rc=$?
           [ "$rc" -le 1 ] || { stop_ "grep failed ($rc)"; return 2; }; echo "$n"; }
same()   { cmp -s -- "$1" "$2" || { stop_ "$1 and $2 differ"; diff -- "$1" "$2" | head -20 >&2; return 1; }; }
ldiff()  { diff --unchanged-line-format= --old-line-format='< %L' --new-line-format='> %L' -- "$1" "$2"; }
expect_diff() { local got rc=0; got=$(ldiff "$1" "$2") || rc=$?; [ "$rc" -le 1 ] || { stop_ "diff failed ($rc)"; return 2; }
                [ "$got" = "$3" ] || { stop_ "unexpected difference $1 -> $2"; printf '%s\n' "$got" | head -40 >&2; return 1; }; }
expect_additive_schema() { local got rc=0 r a f; got=$(ldiff "$1" "$2") || rc=$?; [ "$rc" -le 1 ] || { stop_ "diff failed ($rc)"; return 2; }
  read -r r a f < <(awk -F'|' '
    /^</ { r++ }
    /^>/ { a++; k = substr($1, 3); t = $2
           ok = (t ~ /^(collection|collection_name|collection_member|reference_scheme|reference_scheme_level|reference_scheme_level_name|work_canonical_scheme|segment_locator_set|segment_locator)$/) ||
                (k == "function" && t == "collection_member_no_cycle") ||
                ((k == "constraint" || k == "index") && t == "segment" && $3 == "ak_segment_id_revision_id")
           if (!ok) f++ }
    END { print r + 0, a + 0, f + 0 }' <<<"$got")
  [ "$r" -eq 0 ] && [ "$a" -gt 0 ] && [ "$f" -eq 0 ] || { stop_ "schema: $r removed/changed, $a added, $f added outside the B/C objects"; return 1; }
  echo "schema: $a lines added, all for the B/C objects"; }
img_is() { local id; id=$(docker image inspect "$1" --format '{{.Id}}') || { stop_ "no image $1"; return 1; }
           [ "$id" = "$2" ] || { stop_ "$1 is $id, expected $2"; return 1; }; }
api_is() { local id; id=$(docker inspect religiontexts-api-1 --format '{{.Image}}') || { stop_ "no api container"; return 1; }
           [ "$id" = "$1" ] || { stop_ "the live api runs $id, expected $1"; return 1; }; }
http_is() { local got; got=$(curl -s -o NUL -w '%{http_code}' "$2") || { stop_ "curl failed: $2"; return 1; }
            [ "$got" = "$1" ] || { stop_ "$2 answered $got, expected $1"; return 1; }; }
redact() { sed -E 's/(Password=)[^;"]*/\1<redacted>/; s/(POSTGRES_PASSWORD: ).*/\1<redacted>/'; }
dc()     { (cd backend && docker compose "$@"); }
ro_in()  { docker exec -i -e PGOPTIONS='-c default_transaction_read_only=on' "$1" \
             psql -X -q -U religiontexts -d religiontexts -v ON_ERROR_STOP=1; }
live_ro() { ro_in religiontexts-postgres-1; }
state_in() { ro_in "$1" <<'SQL'
\pset tuples_only on
\pset format unaligned
\pset fieldsep '|'
SELECT 'migrations', count(*) FROM "__EFMigrationsHistory";
SELECT 'mig_b', count(*) FROM "__EFMigrationsHistory" WHERE migration_id = '20261112212207_CatalogueCollections';
SELECT 'mig_c', count(*) FROM "__EFMigrationsHistory" WHERE migration_id = '20261113094610_CatalogueReferenceSchemes';
SELECT 'bc_tables', count(*) FROM pg_tables WHERE schemaname = 'public' AND tablename IN ('collection', 'collection_name', 'collection_member', 'reference_scheme', 'reference_scheme_level', 'reference_scheme_level_name', 'work_canonical_scheme', 'segment_locator_set', 'segment_locator');
SELECT t, CASE WHEN to_regclass('public.' || t) IS NULL THEN -1 ELSE (xpath('/row/c/text()', query_to_xml(format('SELECT count(*) AS c FROM public.%I', t), false, true, '')))[1]::text::int END
  FROM unnest(ARRAY['collection', 'collection_name', 'collection_member', 'reference_scheme', 'reference_scheme_level', 'reference_scheme_level_name', 'work_canonical_scheme', 'segment_locator_set', 'segment_locator']) WITH ORDINALITY AS u(t, n) ORDER BY n;
SELECT 'locator_digest', CASE WHEN to_regclass('public.segment_locator_set') IS NULL THEN '-' ELSE coalesce((xpath('/row/d/text()', query_to_xml('SELECT string_agg(digest, '','' ORDER BY digest) AS d FROM public.segment_locator_set', false, true, '')))[1]::text, '-') END;
SQL
}
live_state() { state_in religiontexts-postgres-1; }
snap_in() { local q f; for q in fingerprints identifiers schema-objects catalogue; do
              if [ "$q" = catalogue ]; then f=$CATSQL; else f=$SQL/$q.sql; fi
              ro_in "$1" <"$f" >"$2-$q.txt" || { stop_ "snapshot $q failed in $1"; return 1; }
              [ -s "$2-$q.txt" ] || { stop_ "snapshot $q is empty"; return 1; }; done; }
snap()   { snap_in religiontexts-postgres-1 "$A/$1"; }
content_in() { ro_in "$1" <"$CONTSQL" >"$2-content.txt" || { stop_ "content query failed in $1"; return 1; }
               [ -s "$2-content.txt" ] || { stop_ "content is empty"; return 1; }; }
content() { content_in religiontexts-postgres-1 "$A/$1"; }
content_part() { local a b   # the lines of the named records in $1 equal the expected content's
  a=$(grep -E "^($2)\|" "$CONTEXP") || { stop_ "no expected $2"; return 1; }
  b=$(grep -E "^($2)\|" "$1") || { stop_ "no $2 in $1"; return 1; }
  [ "$a" = "$b" ] || { stop_ "$2 in $1 differs from the expected content"; return 1; }; }
m07a_rows() { local a b re='^rows\|(tradition|tradition_name|work_tradition_association)\|'
  a=$(grep -E "$re" "$1") || { stop_ "no M07-A rows in $1"; return 1; }
  b=$(grep -E "$re" "$2") || { stop_ "no M07-A rows in $2"; return 1; }
  [ "$a" = "$b" ] && [ "$(wc -l <<<"$a")" -eq 3 ] || { stop_ "the M07-A catalogue rows differ: $1 -> $2"; return 1; }; }
iso_cfg_ok() { # <config> <project> <port>: an isolated project with its own volume, port and source store
  [ "$(count "^name: $2\$" "$1")" -eq 1 ] && [ "$(count "name: $2_pgdata" "$1")" -eq 1 ] \
    && [ "$(count 'religiontexts_pgdata' "$1")" -eq 0 ] && [ "$(count "published: \"$3\"" "$1")" -eq 1 ] \
    && [ "$(count 'published: "8080"' "$1")" -eq 0 ] && [ "$(count 'iso-store' "$1")" -ge 1 ] \
    && [ "$(count 'ReligionTexts.data.source-files' "$1")" -eq 0 ] || { stop_ "$1 is not the isolated project $2"; return 1; }; }
pg_identity() {
  docker inspect religiontexts-postgres-1 --format 'container {{.Id}} image={{.Image}} started={{.State.StartedAt}} restarts={{.RestartCount}} mounts={{range .Mounts}}{{.Name}}:{{.Destination}} {{end}}' || return 1
  docker volume inspect religiontexts_pgdata --format 'volume {{.Name}} created={{.CreatedAt}} mountpoint={{.Mountpoint}}' || return 1
  live_ro <<'SQL'
\pset tuples_only on
\pset format unaligned
SET TimeZone = 'UTC';
SELECT 'postmaster_start ' || pg_postmaster_start_time();
SQL
}
pg_same() { pg_identity >"$A/$1-pg.txt" || { stop_ "cannot read the postgres identity"; return 1; }; same "$A/00-pg.txt" "$A/$1-pg.txt"; }
api_identity() { docker inspect religiontexts-api-1 --format 'container {{.Id}} image={{.Image}} started={{.State.StartedAt}} restarts={{.RestartCount}}'; }
tags_now() { local t id; for t in $TAGS; do id=$(docker image inspect "religiontexts-api:$t" --format '{{.Id}}' 2>/dev/null) || id=absent; echo "$t $id"; done; }
mark()   { : >"$A/$1.ok"; }
need()   { [ -n "${A:-}" ] && [ -e "$A/$1.ok" ] || { stop_ "'$1' has not passed in ${A:-<no attempt>}"; return 1; }; }
need_any() { [ -e "${A:-/nonexistent}/$1.ok" ] || [ -e "${BASE:-/nonexistent}/$1.ok" ] || { stop_ "'$1' has not passed"; return 1; }; }
need_base() { [ -n "${BASE:-}" ] && [ -e "$BASE/backup.ok" ] && [ -e "$BASE/restore-check.ok" ] || { stop_ "no verified backup in ${BASE:-<none>}"; return 1; }
              (cd "$BASE" && sha256sum -c --quiet 01-live-before-m07bc.dump.sha256) || { stop_ "the backup in $BASE no longer matches its hash"; return 1; }; }
begin_attempt() { unset A BASE; local d; d="$BROOT/attempt-$(date -u +%Y%m%dt%H%M%Sz)"
                  mkdir -p -- "$BROOT" && mkdir -- "$d" || { stop_ "cannot create a new attempt folder $d"; return 1; }
                  A=$d; BASE=$d; echo "attempt: $A (its own backup is the baseline)"; }
begin_resume()  { local orig=${1:?the original attempt folder}; unset A BASE
                  BASE=$orig need_base || return 1
                  begin_attempt || return 1; BASE=$orig; echo "resuming: the baseline stays $BASE"; }
```

### The content projection

`bc-content.sql` lists the B/C rows without database IDs or times. The listing hash of the `segment_locator` line follows the application's digest rule (segment key, source label, source locator, locus and sort key, tab-separated, one line each, in sort-key order).

```sql
-- [file: bc-content.sql]
\pset tuples_only on
\pset format unaligned
\pset fieldsep '|'
SET TimeZone = 'UTC';
SELECT 'collection', c.key, c.contents, c.decision_reference FROM public.collection c ORDER BY 2;
SELECT 'collection_name', c.key, n.language, n.value, n.origin
  FROM public.collection_name n JOIN public.collection c ON c.id = n.collection_id ORDER BY 2, 3;
SELECT 'collection_member', c.key, m.position, coalesce(w.key, '-'), coalesce(cc.key, '-'), coalesce(m.label, '(none)'), m.origin, m.decision_reference
  FROM public.collection_member m JOIN public.collection c ON c.id = m.collection_id
  LEFT JOIN public.work w ON w.id = m.work_id LEFT JOIN public.collection cc ON cc.id = m.child_collection_id ORDER BY 2, 3;
SELECT 'reference_scheme', s.key, s.syntax, s.decision_reference FROM public.reference_scheme s ORDER BY 2;
SELECT 'reference_scheme_level', s.key, l.depth, l.key
  FROM public.reference_scheme_level l JOIN public.reference_scheme s ON s.id = l.scheme_id ORDER BY 2, 3;
SELECT 'reference_scheme_level_name', s.key, l.depth, n.language, n.value, n.origin
  FROM public.reference_scheme_level_name n JOIN public.reference_scheme_level l ON l.id = n.level_id
  JOIN public.reference_scheme s ON s.id = l.scheme_id ORDER BY 2, 3, 4;
SELECT 'work_canonical_scheme', w.key, s.key, coalesce(x.locus_prefix, '(none)'), x.origin, x.decision_reference
  FROM public.work_canonical_scheme x JOIN public.work w ON w.id = x.work_id JOIN public.reference_scheme s ON s.id = x.scheme_id ORDER BY 2;
SELECT 'segment_locator_set', tv.key, r.id = tv.current_revision_id, r.content_digest, s.key, x.method, x.method_version, x.locator_count, x.digest, x.decision_reference
  FROM public.segment_locator_set x JOIN public.text_version_revision r ON r.id = x.revision_id
  JOIN public.text_version tv ON tv.id = r.text_version_id JOIN public.reference_scheme s ON s.id = x.scheme_id ORDER BY 2, 5;
SELECT 'segment_locator', tv.key, count(l.id), count(*) FILTER (WHERE l.revision_id <> x.revision_id OR sg.revision_id <> l.revision_id),
       encode(sha256(convert_to(string_agg(sg.segment_key || E'\t' || l.source_label || E'\t' || l.locator_verbatim || E'\t' || l.locus_path || E'\t' || l.sort_key::text || E'\n', '' ORDER BY l.sort_key), 'UTF8')), 'hex')
  FROM public.segment_locator_set x JOIN public.segment_locator l ON l.set_id = x.id JOIN public.segment sg ON sg.id = l.segment_id
  JOIN public.text_version_revision r ON r.id = x.revision_id JOIN public.text_version tv ON tv.id = r.text_version_id
 GROUP BY x.id, tv.key ORDER BY 2;
SELECT 'segment_without_locator', count(*) FROM public.segment sg JOIN public.segment_locator_set x ON x.revision_id = sg.revision_id
  LEFT JOIN public.segment_locator l ON l.set_id = x.id AND l.segment_id = sg.id WHERE l.id IS NULL;
```

## 4. Steps

Start with `begin_attempt` (a first rollout) or `begin_resume <folder>` (§6), then run the blocks in order. Each prints `STOP: …` and returns non-zero if it fails. Steps 0–3 change nothing live; step 3 must pass before step 4.

### Step 0: pre-flight (read-only)

```bash
# [block: step0-preflight]
( set -euC -o pipefail; errexit_guard
  [ -n "${A:-}" ] || stop_ "run begin_attempt or begin_resume first"
  printf '%s  %s\n' \
    70721341094f948bf873a2913569c21eb2c15400d39223030920dc022d375399 "$SQL/fingerprints.sql" \
    62624b1f0be5e45d9e1310101c8f8b42ad6729bae99cdbd77fb03672f5e8f8ec "$SQL/identifiers.sql" \
    6cd1ec2b5f3f8d17c6cd68b7fa3cd572afc02fac185c92b98be87f96267df46f "$SQL/schema-objects.sql" \
    684feebbb91468eb2409429aa119b66f474acc3b7aff898aebd003db24fe0925 "$CATSQL" \
    196574335ab37e4edc796ec6dee60d3188ec23a38c56c1b34e82e380e19fc117 "$CONTSQL" \
    3cb7106f1edb658bcce4500cecc643b8d03314d88da28911d37fa6e6e5fc1d2f "$CONTEXP" \
    | sha256sum -c --quiet
  # build-input evidence (§1)
  newer=$(find backend frontend nuget.config Directory.Build.props Directory.Packages.props -type f \
            -newermt '2026-11-13 09:47:45 UTC' -not -path '*/bin/*' -not -path '*/obj/*' -not -name '*.md')
  [ -z "$newer" ] || stop_ "build inputs changed after the candidate was built: $newer"
  img_is "$CAND" "$CAND_ID"
  [ "$(docker image inspect "$CAND" --format '{{.Created}}')" = 2026-11-13T09:47:45.611327962Z ] || stop_ "unexpected candidate creation time"
  { (cd backend/ReligionTexts.Api && ls Curation/Library/*.json); (cd frontend/ReligionTexts.Web && find wwwroot -type f | LC_ALL=C sort); } >"$A/00-verbatim-paths.txt"
  [ "$(wc -l <"$A/00-verbatim-paths.txt")" -eq 18 ] || stop_ "expected 18 verbatim files"
  while IFS= read -r p; do
    case $p in Curation/*) f=backend/ReligionTexts.Api/$p ;; *) f=frontend/ReligionTexts.Web/$p ;; esac
    h=$(sha256sum <"$f" | cut -d' ' -f1); printf '%s  %s\n' "$h" "$p"
  done <"$A/00-verbatim-paths.txt" >"$A/00-verbatim-repo.txt"
  xargs -d '\n' docker run --rm --network none --workdir /app --entrypoint sha256sum "$CAND" <"$A/00-verbatim-paths.txt" >"$A/00-verbatim-image.txt"
  same "$A/00-verbatim-repo.txt" "$A/00-verbatim-image.txt"
  [ "$(docker run --rm --network none "$CAND" help | count '^  catalogue \(collections\|schemes\|locators\) ')" -eq 3 ] || stop_ "the candidate lacks the B/C catalogue commands"
  # images and tags
  img_is "$M07A" "$M07A_ID"; img_is religiontexts-api:verify-m07a-r1-20261110 "$M07A_ID"
  if docker image inspect "$REL" >/dev/null 2>&1; then img_is "$REL" "$CAND_ID"; fi
  if docker image inspect "$RB" >/dev/null 2>&1; then img_is "$RB" "$M07A_ID"; fi
  if [ "$BASE" = "$A" ]; then api_is "$M07A_ID"; img_is religiontexts-api:local "$M07A_ID"
  else case "$(docker inspect religiontexts-api-1 --format '{{.Image}}')" in "$M07A_ID"|"$CAND_ID") ;; *) stop_ "the live api runs an unexpected image" ;; esac; fi
  # postgres, Compose, readiness, database state
  [ "$(docker inspect religiontexts-postgres-1 --format '{{.State.Health.Status}}')" = healthy ] || stop_ "postgres is not healthy"
  [ "$(docker inspect religiontexts-postgres-1 --format '{{.Image}}')" = "$PG_ID" ] || stop_ "postgres runs an unexpected image"
  dc --profile tools config --images | sort >"$A/00-compose-images.txt"
  [ "$(cat "$A/00-compose-images.txt")" = "$(printf '%s\n' "$PG" religiontexts-api:local religiontexts-api:local religiontexts-api:local | sort)" ] \
    || stop_ "unexpected Compose images"
  http_is 200 http://127.0.0.1:8080/health/ready
  s=$(live_state); printf '%s\n' "$s" >"$A/00-state.txt"
  if [ "$BASE" = "$A" ]; then
    [ "$s" = "$PRE_STATE" ] || stop_ "the database is not in its pre-change state: resume with the original attempt (§6)"
  else
    case "$s" in "$PRE_STATE"|"$MIGB_STATE"|"$MIGRATED_STATE"|"$COLL_STATE"|"$SCHEMES_STATE"|"$FINAL_STATE") ;;
      *) stop_ "the database is in no state this runbook produces: contain and report (§6)" ;; esac
  fi
  pg_identity >"$A/00-pg.txt"; api_identity >"$A/00-api.txt"; tags_now >"$A/00-tags.txt"
  [ "$BASE" = "$A" ] || same "$BASE/00-pg.txt" "$A/00-pg.txt"
  { echo "HEAD $(git rev-parse HEAD)"; echo "origin/main $(git rev-parse origin/main)"; git status --short; } >"$A/00-git.txt"
  mark preflight )
```

### Step 1: backup (read-only on the live database)

A custom-format `pg_dump` in a read-only transaction, taken only from the pre-change state and once per attempt. The block records the four snapshots and the source store's hashes first. It checks that the dump is non-empty, records its SHA-256, lists it (19 table-data entries: 15 original tables, the migration history and the 3 M07-A tables), and checks that nothing changed during the dump. Then it makes the backup files read-only.

```bash
# [block: step1-backup]
( set -euC -o pipefail; errexit_guard
  need preflight
  [ "$BASE" = "$A" ] || stop_ "a resumed attempt reuses the baseline in $BASE; do not take a new backup"
  [ "$(live_state)" = "$PRE_STATE" ] || stop_ "the live database is not in its pre-change state"
  snap 00
  sha256sum data/source-files/sha256/*/* >"$A/00-source-files.sha256"
  capture "$A/01-live-before-m07bc.dump" "$A/01-pg_dump.log" docker exec -e PGOPTIONS='-c default_transaction_read_only=on' \
    religiontexts-postgres-1 pg_dump -U religiontexts -d religiontexts --format=custom
  [ -s "$A/01-live-before-m07bc.dump" ] || stop_ "the dump is empty"
  (cd "$A" && sha256sum 01-live-before-m07bc.dump >01-live-before-m07bc.dump.sha256)
  capture "$A/01-dump-list.txt" "$A/01-dump-list.log" docker run --rm -i --network none "$PG" pg_restore --list \
    <"$A/01-live-before-m07bc.dump"
  [ "$(count 'TABLE DATA public' "$A/01-dump-list.txt")" -eq 19 ] || stop_ "the dump does not list the 19 tables"
  [ "$(live_state)" = "$PRE_STATE" ] || stop_ "the database changed during the backup"
  snap 01
  for q in fingerprints identifiers schema-objects catalogue; do same "$A/00-$q.txt" "$A/01-$q.txt"; done
  pg_same 01
  chmod a-w "$A"/00-* "$A"/01-*
  mark backup )
```

### Step 2: isolated restore check

A disposable project named after the attempt, with its own volume, a random dummy password, an empty source store, no published database port and API port 18491. Its resolved configuration is checked before anything starts. The block stops the project when it ends; nothing is removed.

```bash
# [block: step2-restore-check]
( set -euC -o pipefail; errexit_guard
  need backup
  CKP="rtm07bc-dc-${A##*attempt-}"; CKC="$CKP-postgres-1"
  ck() { docker compose -p "$CKP" -f backend/docker-compose.yml --env-file "$A/dc.env" "$@"; }
  ! docker volume inspect "${CKP}_pgdata" >/dev/null 2>&1 || stop_ "volume ${CKP}_pgdata already exists"
  [ -d "$A/iso-store" ] || mkdir -- "$A/iso-store"
  printf 'POSTGRES_PASSWORD=dc-%s\nAPI_PORT=18491\nSOURCE_FILES_DIR=%s\n' "$RANDOM$RANDOM$RANDOM" "$RROOT/$A/iso-store" >"$A/dc.env"
  ck --profile tools config | redact >"$A/02-dc-config.txt"
  iso_cfg_ok "$A/02-dc-config.txt" "$CKP" 18491
  trap 'ck stop >"$A/02-dc-stop.log" 2>&1' EXIT
  logrun "$A/02-dc-up.log" ck up -d --wait postgres
  logrun "$A/02-restore.log" docker exec -i "$CKC" pg_restore -U religiontexts -d religiontexts \
    --single-transaction --exit-on-error <"$A/01-live-before-m07bc.dump"
  snap_in "$CKC" "$A/02-restored"
  for q in fingerprints identifiers schema-objects catalogue; do same "$A/00-$q.txt" "$A/02-restored-$q.txt"; done
  [ "$(state_in "$CKC")" = "$PRE_STATE" ] || stop_ "the restored copy is not in the pre-change state"
  mark restore-check )
```

### Step 3: isolated upgrade and rollback rehearsal

A second disposable project restores the same dump and follows the live sequence: M07-A serves while the candidate migrates and records; then the candidate API serves the upgraded copy; then the API rolls back to M07-A. M07-A's readiness counts only the migrations it contains, so the added migrations and tables do not make it unready; the block demonstrates that. The M07-A smoke is the version published in `d5625650`. The project uses port 18492 and an empty source store, and is stopped at the end.

```bash
# [block: step3-rehearsal]
( set -euC -o pipefail; errexit_guard
  need restore-check
  [ "$BASE" = "$A" ] || stop_ "the rehearsal belongs to the first attempt"
  RH="rtm07bc-rh-${A##*attempt-}"; RP=18492; RC="$RH-postgres-1"; RU="http://127.0.0.1:$RP"
  rh() { local o=$1; shift; docker compose -p "$RH" -f backend/docker-compose.yml -f "$A/$o" --env-file "$A/rh.env" "$@"; }
  ! docker volume inspect "${RH}_pgdata" >/dev/null 2>&1 || stop_ "volume ${RH}_pgdata already exists"
  printf 'POSTGRES_PASSWORD=rh-%s\nAPI_PORT=%s\nSOURCE_FILES_DIR=%s\n' "$RANDOM$RANDOM$RANDOM" "$RP" "$RROOT/$A/iso-store" >"$A/rh.env"
  printf 'services:\n  api:\n    image: %s\n  migrate:\n    image: %s\n  cli:\n    image: %s\n' "$M07A" "$CAND" "$CAND" >"$A/rh-a.override.yml"
  printf 'services:\n  api:\n    image: %s\n  migrate:\n    image: %s\n  cli:\n    image: %s\n' "$CAND" "$CAND" "$CAND" >"$A/rh-c.override.yml"
  for o in a c; do rh "rh-$o.override.yml" --profile tools config | redact >"$A/03-rh-$o-config.txt"; iso_cfg_ok "$A/03-rh-$o-config.txt" "$RH" "$RP"; done
  img_is "$CAND" "$CAND_ID"; img_is "$M07A" "$M07A_ID"
  trap 'rh rh-a.override.yml stop >"$A/03-rh-stop.log" 2>&1' EXIT
  # the restored pre-change copy, with M07-A serving
  logrun "$A/03-rh-up-postgres.log" rh rh-a.override.yml up -d --wait postgres
  logrun "$A/03-rh-restore.log" docker exec -i "$RC" pg_restore -U religiontexts -d religiontexts \
    --single-transaction --exit-on-error <"$A/01-live-before-m07bc.dump"
  snap_in "$RC" "$A/03-rh-00"
  for q in fingerprints identifiers schema-objects catalogue; do same "$A/00-$q.txt" "$A/03-rh-00-$q.txt"; done
  logrun "$A/03-rh-up-api-m07a.log" rh rh-a.override.yml up -d --no-deps --no-build --wait api
  [ "$(docker inspect "$RH-api-1" --format '{{.Image}}')" = "$M07A_ID" ] || stop_ "the rehearsal api is not M07-A"
  http_is 200 "$RU/health/ready"
  # migrate with the candidate while M07-A serves: exactly the two B/C migrations
  logrun "$A/03-rh-10-migrate.log" rh rh-a.override.yml --profile tools run --rm --no-deps migrate
  [ "$(count "^Applying 2 migration(s): $MIGS\$" "$A/03-rh-10-migrate.log")" -eq 1 ] || stop_ "the candidate did not apply exactly the two B/C migrations"
  [ "$(state_in "$RC")" = "$MIGRATED_STATE" ] || stop_ "unexpected state after migrate"
  snap_in "$RC" "$A/03-rh-10"
  same "$A/00-fingerprints.txt" "$A/03-rh-10-fingerprints.txt"
  expect_diff "$A/00-identifiers.txt" "$A/03-rh-10-identifiers.txt" \
    $'> migration|20261112212207_CatalogueCollections|10.0.13\n> migration|20261113094610_CatalogueReferenceSchemes|10.0.13'
  expect_additive_schema "$A/00-schema-objects.txt" "$A/03-rh-10-schema-objects.txt"
  m07a_rows "$A/00-catalogue.txt" "$A/03-rh-10-catalogue.txt"
  http_is 200 "$RU/health/ready"; http_is 200 "$RU/api/traditions?lang=en"
  # the three catalogue commands, each gated by the resulting state
  logrun "$A/03-rh-11-collections.log" rh rh-a.override.yml --profile tools run --rm --no-deps cli catalogue collections
  [ "$(state_in "$RC")" = "$COLL_STATE" ] || stop_ "unexpected state after catalogue collections"
  logrun "$A/03-rh-12-schemes.log" rh rh-a.override.yml --profile tools run --rm --no-deps cli catalogue schemes
  [ "$(state_in "$RC")" = "$SCHEMES_STATE" ] || stop_ "unexpected state after catalogue schemes"
  logrun "$A/03-rh-13-locators.log" rh rh-a.override.yml --profile tools run --rm --no-deps cli catalogue locators
  [ "$(state_in "$RC")" = "$FINAL_STATE" ] || stop_ "unexpected state after catalogue locators"
  snap_in "$RC" "$A/03-rh-13"; content_in "$RC" "$A/03-rh-13"
  same "$A/00-fingerprints.txt" "$A/03-rh-13-fingerprints.txt"
  same "$A/03-rh-10-identifiers.txt" "$A/03-rh-13-identifiers.txt"; same "$A/03-rh-10-schema-objects.txt" "$A/03-rh-13-schema-objects.txt"
  m07a_rows "$A/00-catalogue.txt" "$A/03-rh-13-catalogue.txt"
  same "$CONTEXP" "$A/03-rh-13-content.txt"
  # a repeat changes nothing
  for c in collections schemes locators; do
    logrun "$A/03-rh-14-$c.log" rh rh-a.override.yml --profile tools run --rm --no-deps cli catalogue "$c"
    [ "$(count '"outcome": "Unchanged"' "$A/03-rh-14-$c.log")" -eq 1 ] || stop_ "the repeat of catalogue $c was not Unchanged"
  done
  snap_in "$RC" "$A/03-rh-14"; content_in "$RC" "$A/03-rh-14"
  for q in fingerprints identifiers schema-objects catalogue content; do same "$A/03-rh-13-$q.txt" "$A/03-rh-14-$q.txt"; done
  http_is 200 "$RU/health/ready"; http_is 200 "$RU/api/text-versions?lang=en"
  # the candidate API on the upgraded copy
  logrun "$A/03-rh-20-up-api-cand.log" rh rh-c.override.yml up -d --no-deps --no-build --force-recreate --wait api
  [ "$(docker inspect "$RH-api-1" --format '{{.Image}}')" = "$CAND_ID" ] || stop_ "the rehearsal api is not the candidate"
  logrun "$A/03-rh-21-smoke-cand.log" powershell.exe -NoProfile -File scripts/smoke.ps1 -BaseUrl "$RU"
  [ "$(count '^66/66 checks passed' "$A/03-rh-21-smoke-cand.log")" -eq 1 ] || stop_ "the candidate smoke did not pass 66/66"
  # API-only rollback to M07-A on the upgraded copy
  git show d5625650bc2902364ff5b6d526a09e671564238b:scripts/smoke.ps1 >"$A/smoke-m07a.ps1"
  logrun "$A/03-rh-22-up-api-rollback.log" rh rh-a.override.yml up -d --no-deps --no-build --force-recreate --wait api
  [ "$(docker inspect "$RH-api-1" --format '{{.Image}}')" = "$M07A_ID" ] || stop_ "the rehearsal api is not M07-A after the rollback"
  http_is 200 "$RU/health/ready"; http_is 404 "$RU/api/collections?lang=en"
  logrun "$A/03-rh-23-smoke-m07a.log" powershell.exe -NoProfile -File "$A/smoke-m07a.ps1" -BaseUrl "$RU" -SourceFilesRoot "$RROOT/data/source-files"
  [ "$(count '^42/42 checks passed' "$A/03-rh-23-smoke-m07a.log")" -eq 1 ] || stop_ "the M07-A smoke on the upgraded copy did not pass 42/42"
  snap_in "$RC" "$A/03-rh-24"; content_in "$RC" "$A/03-rh-24"
  for q in fingerprints identifiers schema-objects catalogue content; do same "$A/03-rh-13-$q.txt" "$A/03-rh-24-$q.txt"; done
  mark rehearsal )
```

If this block fails, the live rollout does not start: the API-only rollback is not shown to be safe, or the candidate does not upgrade the copy as expected.

### Step 4: tags (the live rollout starts)

```bash
# [block: step4-tags]
( set -euC -o pipefail; errexit_guard
  need preflight; need_base; need_any rehearsal
  img_is "$M07A" "$M07A_ID"; img_is "$CAND" "$CAND_ID"
  if docker image inspect "$RB" >/dev/null 2>&1; then img_is "$RB" "$M07A_ID"; else docker tag "$M07A" "$RB"; fi
  if docker image inspect "$REL" >/dev/null 2>&1; then img_is "$REL" "$CAND_ID"; else docker tag "$CAND" "$REL"; fi
  docker tag "$CAND" religiontexts-api:local
  img_is religiontexts-api:local "$CAND_ID"; img_is "$REL" "$CAND_ID"; img_is "$RB" "$M07A_ID"
  tags_now >"$A/04-tags.txt"
  sed -e "s|^local .*|local $CAND_ID|" -e "s|^m07bc-20261113 .*|m07bc-20261113 $CAND_ID|" \
      -e "s|^rollback-m07a-20261113 .*|rollback-m07a-20261113 $M07A_ID|" "$A/00-tags.txt" >"$A/04-tags.expected.txt"
  same "$A/04-tags.expected.txt" "$A/04-tags.txt"
  [ "$BASE" != "$A" ] || api_is "$M07A_ID"
  pg_same 04
  mark tags )
```

There is no interruption: the running `api` container keeps its image. From here on, `migrate` and `cli` run the candidate.

### Step 5: apply only the two B/C migrations

`--no-deps` leaves the running `postgres` alone. On a first attempt the log must name exactly the two migrations, and the live identifiers, schema and catalogue after `migrate` must equal the rehearsal's.

```bash
# [block: step5-migrate]
( set -euC -o pipefail; errexit_guard
  need tags; need_base; need_any rehearsal
  img_is religiontexts-api:local "$CAND_ID"
  logrun "$A/10-migrate.log" dc --profile tools run --rm --no-deps migrate
  s=$(live_state); printf '%s\n' "$s" >"$A/10-state.txt"
  if [ "$BASE" = "$A" ]; then
    [ "$(count "^Applying 2 migration(s): $MIGS\$" "$A/10-migrate.log")" -eq 1 ] || stop_ "migrate did not apply exactly the two B/C migrations"
    [ "$s" = "$MIGRATED_STATE" ] || stop_ "unexpected state after migrate"
  else
    case "$s" in "$MIGRATED_STATE"|"$COLL_STATE"|"$SCHEMES_STATE"|"$FINAL_STATE") ;; *) stop_ "unexpected state after migrate" ;; esac
  fi
  snap 10
  same "$BASE/00-fingerprints.txt" "$A/10-fingerprints.txt"
  same "$BASE/03-rh-10-identifiers.txt" "$A/10-identifiers.txt"
  same "$BASE/03-rh-10-schema-objects.txt" "$A/10-schema-objects.txt"
  expect_additive_schema "$BASE/00-schema-objects.txt" "$A/10-schema-objects.txt"
  m07a_rows "$BASE/00-catalogue.txt" "$A/10-catalogue.txt"
  [ "$BASE" != "$A" ] || same "$BASE/03-rh-10-catalogue.txt" "$A/10-catalogue.txt"
  http_is 200 http://127.0.0.1:8080/health/ready
  [ "$BASE" != "$A" ] || api_is "$M07A_ID"
  pg_same 10
  mark migrated )
```

### Step 6: record the curated catalogue, one command per block

Each command is atomic on its own; the sequence is not. Each block gates on the resulting state and content, and the next block needs the previous marker. A resumed attempt reruns the commands: a recorded part answers `Unchanged`, and the gates read the database.

```bash
# [block: step6a-collections]
( set -euC -o pipefail; errexit_guard
  need migrated; need_base
  img_is religiontexts-api:local "$CAND_ID"
  logrun "$A/11-catalogue-collections.log" dc --profile tools run --rm --no-deps cli catalogue collections
  s=$(live_state); printf '%s\n' "$s" >"$A/11-state.txt"
  if [ "$BASE" = "$A" ]; then [ "$s" = "$COLL_STATE" ] || stop_ "unexpected state after catalogue collections"
  else case "$s" in "$COLL_STATE"|"$SCHEMES_STATE"|"$FINAL_STATE") ;; *) stop_ "unexpected state after catalogue collections" ;; esac; fi
  snap 11; content 11
  same "$BASE/00-fingerprints.txt" "$A/11-fingerprints.txt"
  same "$A/10-identifiers.txt" "$A/11-identifiers.txt"; same "$A/10-schema-objects.txt" "$A/11-schema-objects.txt"
  m07a_rows "$BASE/00-catalogue.txt" "$A/11-catalogue.txt"
  content_part "$A/11-content.txt" 'collection|collection_name|collection_member'
  http_is 200 http://127.0.0.1:8080/health/ready
  pg_same 11
  mark collections )
```

```bash
# [block: step6b-schemes]
( set -euC -o pipefail; errexit_guard
  need collections; need_base
  img_is religiontexts-api:local "$CAND_ID"
  logrun "$A/12-catalogue-schemes.log" dc --profile tools run --rm --no-deps cli catalogue schemes
  s=$(live_state); printf '%s\n' "$s" >"$A/12-state.txt"
  if [ "$BASE" = "$A" ]; then [ "$s" = "$SCHEMES_STATE" ] || stop_ "unexpected state after catalogue schemes"
  else case "$s" in "$SCHEMES_STATE"|"$FINAL_STATE") ;; *) stop_ "unexpected state after catalogue schemes" ;; esac; fi
  snap 12; content 12
  same "$BASE/00-fingerprints.txt" "$A/12-fingerprints.txt"
  same "$A/10-identifiers.txt" "$A/12-identifiers.txt"; same "$A/10-schema-objects.txt" "$A/12-schema-objects.txt"
  m07a_rows "$BASE/00-catalogue.txt" "$A/12-catalogue.txt"
  content_part "$A/12-content.txt" 'collection|collection_name|collection_member|reference_scheme|reference_scheme_level|reference_scheme_level_name|work_canonical_scheme'
  http_is 200 http://127.0.0.1:8080/health/ready
  pg_same 12
  mark schemes )
```

```bash
# [block: step6c-locators]
( set -euC -o pipefail; errexit_guard
  need schemes; need_base
  img_is religiontexts-api:local "$CAND_ID"
  logrun "$A/13-catalogue-locators.log" dc --profile tools run --rm --no-deps cli catalogue locators
  s=$(live_state); printf '%s\n' "$s" >"$A/13-state.txt"
  [ "$s" = "$FINAL_STATE" ] || stop_ "unexpected state after catalogue locators"
  snap 13; content 13
  same "$BASE/00-fingerprints.txt" "$A/13-fingerprints.txt"
  same "$A/10-identifiers.txt" "$A/13-identifiers.txt"; same "$A/10-schema-objects.txt" "$A/13-schema-objects.txt"
  m07a_rows "$BASE/00-catalogue.txt" "$A/13-catalogue.txt"
  same "$CONTEXP" "$A/13-content.txt"
  http_is 200 http://127.0.0.1:8080/health/ready
  pg_same 13
  mark locators )
```

The command output is `"outcome": "Recorded"` on a first run and `"Unchanged"` on a resumed one; the gate is the database, not the wording.

### Step 7: switch the API (the only interruption)

Only `api` is recreated, from the candidate, with `--no-deps --no-build`. The gate is the running container's image ID. `with-poll.sh` runs this block while a separate loop requests `/health/ready` back to back and writes one line per request; it was tested in isolation first.

```bash
# [block: step7-api]
( set -euC -o pipefail; errexit_guard
  need locators; need_base
  img_is religiontexts-api:local "$CAND_ID"
  api_identity >"$A/19-api-before.txt"
  logrun "$A/20-api-up.log" dc up -d --no-deps --no-build --force-recreate --wait api
  api_is "$CAND_ID"
  api_identity >"$A/20-api-after.txt"
  pg_same 20
  http_is 200 http://127.0.0.1:8080/health/ready
  mark api )
```

### Step 8: checks after the switch (read-only)

The smoke runs **without `-Import`**, so it adds no live `import_run`. Its 66 checks include all 879 verses and every locator compared with an independent parse of the source.

```bash
# [block: step8-checks]
( set -euC -o pipefail; errexit_guard
  need api; need_base
  api_is "$CAND_ID"
  http_is 200 http://127.0.0.1:8080/health/live; http_is 200 http://127.0.0.1:8080/health/ready
  snap 21; content 21
  same "$BASE/00-fingerprints.txt" "$A/21-fingerprints.txt"
  for q in identifiers schema-objects catalogue content; do same "$A/13-$q.txt" "$A/21-$q.txt"; done
  sha256sum -c --quiet "$BASE/00-source-files.sha256"
  for l in en uk ru; do
    for p in collections collections/new-testament reference-schemes reference-schemes/nt-verse works/john traditions traditions/christianity traditions/buddhism; do
      curl -sf "http://127.0.0.1:8080/api/$p?lang=$l" >"$A/22-${p//\//-}-$l.json"; done; done
  curl -sf http://127.0.0.1:8080/api/text-versions/synodal-john/locators >"$A/22-locators.json"
  [ "$(count "\"$DIGEST\"" "$A/22-locators.json")" -ge 1 ] || stop_ "the locator API does not report the expected digest"
  for u in / /collections /collections/new-testament /traditions/christianity /traditions/buddhism /read/synodal-john/1 /read/synodal-john/21; do
    http_is 200 "http://127.0.0.1:8080$u"; done
  http_is 200 'http://127.0.0.1:8080/api/text-versions/synodal-john/reader?division=1&after=0&lang=en'
  logrun "$A/24-smoke.log" powershell.exe -NoProfile -File scripts/smoke.ps1
  [ "$(count '^66/66 checks passed' "$A/24-smoke.log")" -eq 1 ] || stop_ "the smoke did not pass 66/66"
  snap 25; content 25
  for q in fingerprints identifiers schema-objects catalogue content; do same "$A/21-$q.txt" "$A/25-$q.txt"; done
  dc logs --no-color --no-log-prefix api >"$A/26-api.log"
  [ "$(count '"LogLevel":"\(Error\|Critical\)"' "$A/26-api.log")" -eq 0 ] || stop_ "the API logged errors"
  pg_same 26
  mark checked )
```

### Step 8b: browser journeys on live (read-only)

Real journeys in Chrome (headless, outside the repository), in en, uk and ru, at 1440×900 light and 360×780 dark: home and navigation; collections list → New Testament → reader; the partial-selection and editorial notes; refresh and deep links; an unknown collection; the existing tradition journeys (home → Christianity → John, the reader breadcrumb, Buddhism's empty state). No request is intercepted, no fixture is used, nothing is written, the clipboard is not used, and no verse text is printed or captured in a screenshot.

```bash
# [block: step8b-browser]
( set -euC -o pipefail; errexit_guard
  need checked
  api_is "$CAND_ID"
  mkdir -- "$A/27-browser"
  logrun "$A/27-browser.log" node "$V/browser/live-journeys.js" "$RROOT/$A/27-browser" http://127.0.0.1:8080
  t=$(grep -E '^[0-9]+/[0-9]+ checks passed' "$A/27-browser.log") || stop_ "no browser summary"
  [ "${t%%/*}" = "$(cut -d/ -f2 <<<"${t%% checks*}")" ] || stop_ "browser: $t"
  mark browser )
```

### Step 9: final record (read-only)

```bash
# [block: step9-final]
( set -euC -o pipefail; errexit_guard
  need browser; need_base
  api_is "$CAND_ID"; http_is 200 http://127.0.0.1:8080/health/ready
  snap 30; content 30
  for q in fingerprints identifiers schema-objects catalogue content; do same "$A/21-$q.txt" "$A/30-$q.txt"; done
  same "$BASE/00-fingerprints.txt" "$A/30-fingerprints.txt"
  sha256sum -c --quiet "$BASE/00-source-files.sha256"
  dc logs --no-color --no-log-prefix api >"$A/31-api.log"
  [ "$(count '"LogLevel":"\(Error\|Critical\)"' "$A/31-api.log")" -eq 0 ] || stop_ "the API logged errors"
  pg_same 31; api_identity >"$A/31-api.txt"; tags_now >"$A/31-tags.txt"
  same "$A/04-tags.txt" "$A/31-tags.txt"
  printf '%s\n' "$(live_state)" >"$A/31-state.txt"; [ "$(cat "$A/31-state.txt")" = "$FINAL_STATE" ] || stop_ "unexpected final state"
  mark final )
```

Then update [M07_PROGRESS](M07_PROGRESS.md), [STATUS](STATUS.md), [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md) and [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md) with the image ID, the tags, the attempt folder and the results. Removing the disposable projects or any other resource is the owner's call.

## 5. Interruption and resumption

- **Steps 0–3** change nothing live. Stopping between them is always safe.
- **Steps 4–6** change tags and the database while M07-A keeps serving. M07-A ignores the new tables and migrations (step 3 shows it). Stopping between blocks leaves M07-A serving.
- **Step 7** is the only interruption of service: the readiness gap while `api` is recreated.
- A block that failed is never rerun in the same attempt. To continue, read the state (§6), then `begin_resume <first attempt>` and run steps 0, 4, 5, 6a, 6b, 6c, 7, 8, 8b and 9 in the new attempt folder. The backup and the rehearsal stay those of the first attempt; the backup block refuses to run on a resumed attempt.

## 6. Failure states and recovery

**First, read the state.** A non-zero exit does not prove that nothing was committed: a command can commit and then fail while reporting. Before any recovery, read the state (this writes nothing live):

```bash
live_state; docker inspect religiontexts-api-1 --format '{{.Image}}'; docker image inspect religiontexts-api:local --format '{{.Id}}'
```

| Where it failed | What the state can be | Recovery |
|---|---|---|
| Steps 0–3 | Nothing live changed | Fix the cause, then `begin_attempt` again. The new attempt takes its own backup |
| Step 4 | Only tags changed | *recover-tags* |
| Step 5 | `PRE` (nothing applied), `MIGB` or `MIGRATED` | Resume, or *recover-tags* and stop with M07-A serving. Any other state: *contain*, no repair by hand |
| Steps 6a–6c | Each command is atomic and may have committed before a failure was reported | Read `live_state`. Resume, or *recover-tags* and stop with M07-A serving. Recorded catalogue rows stay: M07-A ignores them. **Never delete them** |
| Step 7, or a step 8–9 check fails, with the original fingerprints unchanged | Candidate or uncertain API; additive tables and rows in place | *api-rollback* |
| Any gate on the original fingerprints, the identifiers, the M07-A rows or PostgreSQL's identity, or a state that cannot be explained | Data integrity is in question | *contain*, then report. **No restore**: a database restore is a separate decision with its own plan |

```bash
# [block: recover-tags]
( set -euC -o pipefail; errexit_guard
  img_is "$RB" "$M07A_ID"
  api_is "$M07A_ID"
  docker tag "$RB" religiontexts-api:local
  img_is religiontexts-api:local "$M07A_ID"
  live_state >"$A/90-state.txt"; snap 90
  same "$BASE/00-fingerprints.txt" "$A/90-fingerprints.txt"
  mark tags-restored )
```

```bash
# [block: api-rollback]
( set -euC -o pipefail; errexit_guard
  need_any rehearsal
  img_is "$RB" "$M07A_ID"
  docker tag "$RB" religiontexts-api:local
  img_is religiontexts-api:local "$M07A_ID"
  logrun "$A/91-rollback-up.log" dc up -d --no-deps --no-build --force-recreate --wait api
  api_is "$M07A_ID"
  http_is 200 http://127.0.0.1:8080/health/ready
  http_is 200 'http://127.0.0.1:8080/api/text-versions?lang=en'
  http_is 200 'http://127.0.0.1:8080/api/traditions?lang=en'
  http_is 404 'http://127.0.0.1:8080/api/collections?lang=en'
  live_state >"$A/91-state.txt"; snap 91
  same "$BASE/00-fingerprints.txt" "$A/91-fingerprints.txt"
  pg_same 91
  mark rolled-back )
```

The API rollback **leaves** the two migration-history rows, the nine tables and their rows in place, as step 3 rehearsed. They are not dropped, and no `Down` migration runs.

```bash
# [block: contain]
( set -uC -o pipefail     # no -e: every containment step runs; each status is shown, and the block fails if any failed
  f=0
  dc stop api;                    s=$?; echo "stop api: exit=$s"; [ "$s" -eq 0 ] || f=1
  r=$(docker inspect religiontexts-api-1 --format '{{.State.Running}}'); echo "api running: $r"; [ "$r" = false ] || f=1
  live_state >"$A/95-state.txt";  s=$?; echo "state: exit=$s";    [ "$s" -eq 0 ] || f=1
  snap 95;                        s=$?; echo "snapshot: exit=$s"; [ "$s" -eq 0 ] || f=1
  exit "$f" )
```

*contain* stops only the API. It leaves PostgreSQL and every image, tag and volume as they are. The owner decides what follows.

**This runbook never** runs any of these on the live project:
- `docker compose down` or `down -v`, or `up` without `--no-deps`;
- `build`, `acquire`, `import`, `rights …`, `smoke.ps1 -Import`;
- a restore, a `Down` migration, or a delete of rows or tables.

It changes no `.env`, Compose file, source file or package. It removes no image, tag, container, volume, row or table.
