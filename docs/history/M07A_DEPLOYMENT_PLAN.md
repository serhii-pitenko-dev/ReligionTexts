# M07-A deployment plan: for owner review

**Prepared:** 2026-11-10 by the worker (Claude Code), Bridge run 20261109-004, task 003; corrected in task 004 after review (shell failure handling, backup immutability, failure states, authorization wording, full hash pins) · Related: [M07_PROGRESS](M07_PROGRESS.md) · [STATUS](STATUS.md) · [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md) · [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a)

**This is a proposal. Nothing in it has been executed, and nothing is authorized by it.** The owner's acceptance of M07-A (2026-11-10) accepts the implementation block; it does not authorize deployment. The plan adds no decision and does not resolve OQ-49 or OQ-50.

**Erratum (Windows compatibility), applied 2026-11-12.** In `http_is`, the curl argument `-o /dev/null` is now `-o NUL`. The prelude exports `MSYS_NO_PATHCONV=1`, so Git Bash passes `/dev/null` literally to the native `curl.exe`, which cannot write there: it exits 23 although the answer is 200. This stopped run 20261110-001 at its read-only step 0 on 2026-11-10, before any change. The fix was checked read-only by the worker and independently on 2026-11-10: `-o NUL` gives 200 and exit 0. Shell redirections to `/dev/null` are unaffected and unchanged. Nothing else changed: no operation, image, gate or recovery rule. The version before the erratum has SHA-256 `70593f1fa4571f41bc878f2b3a7f9f3abe8855cb6399bb5dce90ab06c7811643`; a frozen copy is kept in `data/verification/20261110-001/`. The SHA-256 of this version is recorded in [M07_PROGRESS](M07_PROGRESS.md), because a file cannot contain its own hash.

**Executed on 2026-11-12; now a historical plan.** Bridge run 20261110-001, task 002 ran the version with the erratum, SHA-256 `219d6b297137fa464e796c28ff9ec909f9ea46a8b43ffe47b49f60685c712de4`, under the owner's authorization of the local rollout. Every step passed, and M07-A is deployed to the local stack. It is not committed (§7 was not selected). The executed version is frozen at `data/verification/20261110-001/rev2/M07A_DEPLOYMENT_PLAN.erratum.md` and copied into the attempt folder. This note was added after the run, so this file's hash now differs from the executed version. The rest of the plan, including "This is a proposal" above and the state in §2, keeps its wording from before the run. The results are in [M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12) and [STATUS](STATUS.md).

The plan deploys block M07-A to the local stack (`religiontexts`). It pins the reviewed image by ID, applies only the migration `CatalogueTraditions`, records the curated catalogue and recreates only `api`. PostgreSQL, its container and its volume are not touched.

## 1. What would be deployed

| Item | Value |
|---|---|
| **Candidate image** | `religiontexts-api:verify-m07a-r1-20261110`, ID `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`, created 2026-11-10T11:14:52Z |
| **How it was built** | Task 002 ran `docker build -f backend/Dockerfile -t religiontexts-api:verify-m07a-r1-20261110 .` on the working tree: commit `59bd98b` plus the uncommitted M07-A changes and the R1 fix. It used the pinned base images and the central package versions. The build printed only NU1903 (§8) |
| **Reviewed as** | This exact image ran in the isolated project `rtm07a-upgrade`. Its independent review of 2026-11-10 (REVIEW-002) reported smoke 42/42 and browser 31/31 |
| **What pins it** | Every step checks the image **ID** `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`, not a tag. What runs is the image that was reviewed at runtime |

**Source parity: evidence, not proof.** Two read-only observations of 2026-11-10 support that the image was built from the code now in the working tree:
- among the build inputs, only Markdown files changed after the image was created;
- `Curation/Library/catalogue.json` has the same SHA-256 in the repository and in the image.

File times and one file's hash do not prove that every code file is byte-for-byte what the image was built from. That is why the deployment relies on the image ID, and why step 0 stops if a non-Markdown build input is newer than the image.

**Promote, do not rebuild.** `docker compose build api` would produce a new, untested image: the restore and the base layers are resolved again. Rebuild only if a build input changes or the image is lost. Then:
1. build under a new verification tag;
2. run the smoke and the R1 browser checks in an isolated project;
3. compare `dotnet list ReligionTexts.sln package --include-transitive` with the candidate's;
4. have it reviewed again, and pin its new ID here before promoting it.

## 2. The live stack now, and the tags

Inspected read-only on 2026-11-10:
- **Compose.** Project `religiontexts` (`backend/docker-compose.yml` with `backend/.env`, which holds `POSTGRES_PASSWORD` and `API_PORT`). The services `api`, `migrate` and `cli` all use **`religiontexts-api:local`**. `cli` mounts `data/source-files`. `postgres` is pinned by digest and uses the volume `religiontexts_pgdata`. The API is published on `127.0.0.1:8080` only.
- **Image.** `religiontexts-api:local` = `religiontexts-api:m06-20261109` = `sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174` (M06). It **has no `catalogue` commands**. So `migrate` and `cli` must run on the candidate, which is why `local` moves to the candidate in step 3.
- **Database.** Only `20261026092328_InitialSlice` is applied. The fingerprints of the 15 original tables, the identifiers and the schema objects equal task 001's baseline of 2026-11-09.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m06-20261109` | `sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174` (M06) | **New**, made from `m06-20261109`. If it already exists, it must already be M06; it is never re-pointed |
| `religiontexts-api:m07a-20261110` | `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7` (candidate) | **New** release tag. If it already exists, it must already be the candidate; it is never re-pointed |
| `religiontexts-api:local` | M06 → candidate | **Moved** in step 3. It is moved back by the recovery blocks |
| `m06-20261109`, `rollback-m05-20261105`, `verify-*` | unchanged | Kept. No tag is removed |

## 3. Authorization

**What each part changes:**

| ID | Operation | What it changes | Interruption |
|---|---|---|---|
| A1 | Step 1: rollback rehearsal | Test resources only: the `rtm07a-upgrade` `api` container is recreated on the M06 image; that project runs briefly and is stopped again | None |
| A2 | Step 2: backup and restore check | Reads the live database (read-only transaction). Writes a new attempt folder under `backups/m07a-deployment/`. Creates a disposable project `rtm07a-dc-<attempt>` (container, volume, network) and leaves it stopped | None |
| A3 | Steps 3–7: the live rollout | Image tags; one migration and two catalogue commands on the live database; recreation of the `api` container; checks | Step 6: a few seconds while `api` restarts. Open pages must be reloaded |
| A3-R | API-only rollback, or containment, when a gate fails ([§6](#6-failure-states-and-recovery)) | The tag `local` and the `api` container; or stopping `api` | A few seconds; containment stops the API until the owner decides |
| — | Database restore | **Never part of this plan.** It needs its own plan and explicit confirmation | — |
| A5 | Commit and push ([§7](#7-commit-and-push-a-separately-selectable-scope)) | The repository | None |

**Proposed combined authorization.** One decision can cover the whole local rollout:

> I authorize the local rollout of M07-A as described in `docs/M07A_DEPLOYMENT_PLAN.md`, in the version I reviewed, with image `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`. It covers the isolated rollback rehearsal, the backup with its isolated restore check, the deployment (tags, the migration `CatalogueTraditions`, `catalogue traditions`, `catalogue associations`, recreation of `api`), the checks after it, and, when a gate fails, the plan's API-only rollback or containment. It does not cover any database restore, or commit and push.

**Optional, selectable separately:**

> I also authorize the commit and push described in §7 *(after the rollout's checks pass / before the rollout)*.

**Where it can run.** A1 and A2 are preparatory. They change no live resource (A2 only reads the live database), so run 20261109-004's goal does not in itself rule them out; they still need the owner's authorization. The live changes of A3 and A3-R need a run whose goal includes live deployment; run 20261109-004's goal excludes it. This plan, and the task that corrected it, authorize nothing.

## 4. Shell conventions and helpers

Use **Git Bash** from the repository root (`cd /d/Development/ReligionTexts`). Its redirection keeps the binary dump intact; Windows PowerShell 5.1 would re-encode it.

**How a failure stops everything after it:**
- Every step is one copyable block, run as a subshell with `set -euC -o pipefail`: the first failing command ends the block.
- Paste each block at the prompt as it is. Bash ignores `set -e` inside anything that is tested, for example after `if`, `!`, `&&` or `||`, or in a function called that way. `errexit_guard`, the first command of each block, detects that and ends the block before it does anything.
- `-C` (noclobber) refuses to overwrite an existing file.
- No mutation's output goes through `| tee`. `logrun` writes the output and the real exit status (`exit=N`) to a new log, and returns that status. `capture` does the same for a command whose output is a file, such as the dump: the output goes unchanged to its own file, the messages and the status to the log.
- A block passes only when its last line writes a marker (`<step>.ok`) in the attempt folder. Each block first checks the markers it depends on, so a block that follows a failed one does nothing.
- Expected differences are checked against the exact expected content (`expect_diff`). Zero matches of a pattern is a result, not an error (`count`).
- A failed block is never run again in the same attempt folder: its log already exists. Inspect the state read-only, then start a new attempt ([§6](#6-failure-states-and-recovery)).

**Prelude: run once per shell session.**

```bash
# [block: prelude]
set -o pipefail
export MSYS_NO_PATHCONV=1
BROOT="backups/m07a-deployment"   # gitignored (/backups/); a one-off location for this rollout, not an answer to OQ-49
V="data/verification/20261109-004"; SQL="$V/sql"
CAND="religiontexts-api:verify-m07a-r1-20261110"
CAND_ID="sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7"
M06_ID="sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174"
M05_ID="sha256:18b5a0e1f4d1b3cbc18074a1bc5741a1459cb14aa375ec0bd79c18aacd011203"
PG="postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6"
MIG="20261109220020_CatalogueTraditions"
PRE_STATE=$'migration|0\ncatalogue_tables|0\ntradition|-1\ntradition_name|-1\nassociation|-1'
MIGRATED_STATE=$'migration|1\ncatalogue_tables|3\ntradition|0\ntradition_name|0\nassociation|0'
TRADITIONS_STATE=$'migration|1\ncatalogue_tables|3\ntradition|2\ntradition_name|6\nassociation|0'
FINAL_STATE=$'migration|1\ncatalogue_tables|3\ntradition|2\ntradition_name|6\nassociation|1'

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
expect_additive_schema() { local got rc=0 r a f; got=$(ldiff "$1" "$2") || rc=$?; [ "$rc" -le 1 ] || return 2
  read -r r a f < <(awk '/^</{r++} /^>/{a++; if ($0 !~ /tradition/) f++} END{print r+0, a+0, f+0}' <<<"$got")
  [ "$r" -eq 0 ] && [ "$a" -gt 0 ] && [ "$f" -eq 0 ] || { stop_ "schema: $r removed/changed, $a added, $f added outside the catalogue tables"; return 1; }
  echo "schema: $a lines added, all for the catalogue tables"; }
img_is() { local id; id=$(docker image inspect "$1" --format '{{.Id}}') || { stop_ "no image $1"; return 1; }
           [ "$id" = "$2" ] || { stop_ "$1 is $id, expected $2"; return 1; }; }
http_is() { local got; got=$(curl -s -o NUL -w '%{http_code}' "$2") || { stop_ "curl failed: $2"; return 1; }
            [ "$got" = "$1" ] || { stop_ "$2 answered $got, expected $1"; return 1; }; }
dc()     { (cd backend && docker compose "$@"); }
live_ro() { docker exec -i -e PGOPTIONS='-c default_transaction_read_only=on' religiontexts-postgres-1 \
              psql -X -q -U religiontexts -d religiontexts -v ON_ERROR_STOP=1; }
live_state() { live_ro <<'SQL'
\pset tuples_only on
\pset format unaligned
\pset fieldsep '|'
SELECT 'migration', count(*) FROM "__EFMigrationsHistory" WHERE migration_id = '20261109220020_CatalogueTraditions';
SELECT 'catalogue_tables', count(*) FROM pg_tables WHERE schemaname = 'public' AND tablename IN ('tradition', 'tradition_name', 'work_tradition_association');
SELECT 'tradition', CASE WHEN to_regclass('public.tradition') IS NULL THEN -1 ELSE (xpath('/row/c/text()', query_to_xml('SELECT count(*) AS c FROM public.tradition', false, true, '')))[1]::text::int END;
SELECT 'tradition_name', CASE WHEN to_regclass('public.tradition_name') IS NULL THEN -1 ELSE (xpath('/row/c/text()', query_to_xml('SELECT count(*) AS c FROM public.tradition_name', false, true, '')))[1]::text::int END;
SELECT 'association', CASE WHEN to_regclass('public.work_tradition_association') IS NULL THEN -1 ELSE (xpath('/row/c/text()', query_to_xml('SELECT count(*) AS c FROM public.work_tradition_association', false, true, '')))[1]::text::int END;
SQL
}
snap()   { local q; for q in fingerprints identifiers schema-objects; do
             live_ro <"$SQL/$q.sql" >"$A/$1-$q.txt" || { stop_ "snapshot $q failed"; return 1; }
             [ -s "$A/$1-$q.txt" ] || { stop_ "snapshot $q is empty"; return 1; }; done; }
mark()   { : >"$A/$1.ok"; }
need()   { [ -n "${A:-}" ] && [ -e "$A/$1.ok" ] || { stop_ "'$1' has not passed in ${A:-<no attempt>}"; return 1; }; }
need_any() { [ -e "${A:-/nonexistent}/$1.ok" ] || [ -e "${BASE:-/nonexistent}/$1.ok" ] || { stop_ "'$1' has not passed"; return 1; }; }
need_base() { [ -n "${BASE:-}" ] && [ -e "$BASE/backup.ok" ] && [ -e "$BASE/restore-check.ok" ] || { stop_ "no verified backup in ${BASE:-<none>}"; return 1; }
              (cd "$BASE" && sha256sum -c --quiet 01-live-before-m07a.dump.sha256) || { stop_ "the backup in $BASE no longer matches its hash"; return 1; }; }
begin_attempt() { unset A BASE; local d; d="$BROOT/attempt-$(date -u +%Y%m%dt%H%M%Sz)"
                  mkdir -p -- "$BROOT" && mkdir -- "$d" || { stop_ "cannot create a new attempt folder $d"; return 1; }
                  A=$d; BASE=$d; echo "attempt: $A (its own backup is the baseline)"; }
begin_resume()  { local orig=${1:?the original attempt folder}; unset A BASE
                  BASE=$orig need_base || return 1
                  begin_attempt || return 1; BASE=$orig; echo "resuming: the baseline stays $BASE"; }
```

**Attempts.** `begin_attempt` creates a new folder, `backups/m07a-deployment/attempt-<UTC time>`, and fails if it already exists. That attempt's backup becomes the baseline (`BASE`). `begin_resume <folder>` is for a run after a partial rollout ([§6](#6-failure-states-and-recovery)). It also creates a new folder for the logs, but keeps the earlier attempt's verified backup as the baseline. A post-change database is never dumped as a baseline: the backup block refuses unless the database is in its pre-change state. Backup files are never overwritten, and they are made read-only after verification.

## 5. Steps

Start with `begin_attempt` (a first rollout) or `begin_resume <folder>` (§6). Then run the blocks in order. Each prints `STOP: …` and returns non-zero if it fails.

### Step 0: pre-flight (read-only)

```bash
# [block: step0-preflight]
( set -euC -o pipefail; errexit_guard
  [ -n "${A:-}" ] || stop_ "run begin_attempt or begin_resume first"
  printf '%s  %s\n' \
    70721341094f948bf873a2913569c21eb2c15400d39223030920dc022d375399 "$SQL/fingerprints.sql" \
    62624b1f0be5e45d9e1310101c8f8b42ad6729bae99cdbd77fb03672f5e8f8ec "$SQL/identifiers.sql" \
    6cd1ec2b5f3f8d17c6cd68b7fa3cd572afc02fac185c92b98be87f96267df46f "$SQL/schema-objects.sql" \
    | sha256sum -c --quiet
  newer=$(find backend frontend nuget.config Directory.Build.props Directory.Packages.props -type f \
            -newermt '2026-11-10 11:14:52 UTC' -not -path '*/bin/*' -not -path '*/obj/*' -not -name '*.md')
  [ -z "$newer" ] || stop_ "build inputs changed after the candidate was built: $newer"
  img_is "$CAND" "$CAND_ID"
  img_is religiontexts-api:m06-20261109 "$M06_ID"
  [ "$(docker run --rm --network none "$CAND" help | count '^  catalogue ')" -eq 2 ] || stop_ "the candidate lacks the catalogue commands"
  api_img=$(docker inspect religiontexts-api-1 --format '{{.Image}}')
  [ "$api_img" = "$M06_ID" ] || [ "$api_img" = "$CAND_ID" ] || stop_ "the live api runs an unexpected image: $api_img"
  [ "$(docker inspect religiontexts-postgres-1 --format '{{.State.Health.Status}}')" = healthy ] || stop_ "postgres is not healthy"
  dc --profile tools config --images | sort >"$A/00-compose-images.txt"
  [ "$(cat "$A/00-compose-images.txt")" = "$(printf '%s\n' "$PG" religiontexts-api:local religiontexts-api:local religiontexts-api:local | sort)" ] \
    || stop_ "unexpected Compose images"
  http_is 200 http://127.0.0.1:8080/health/ready
  s=$(live_state); printf '%s\n' "$s" >"$A/00-state.txt"
  if [ "$BASE" = "$A" ]; then
    [ "$s" = "$PRE_STATE" ] || stop_ "the database is not in its pre-change state: resume with the original attempt (§6)"
  else
    case "$s" in "$PRE_STATE"|"$MIGRATED_STATE"|"$TRADITIONS_STATE"|"$FINAL_STATE") ;;
      *) stop_ "the database is in no state this plan produces: contain and report (§6)" ;; esac
  fi
  { echo "live api image: $api_img"; git status --short; } >"$A/00-preflight.txt"
  mark preflight )
```

On a first attempt, step 0 requires the pre-change state. On a resumed attempt it accepts only the four states this plan can leave: before the migration, after it, after `catalogue traditions`, and after `catalogue associations`.

### Step 1: rollback rehearsal in isolation (A1)

The rollback in §6 runs the M06 image on a database that has `CatalogueTraditions`. Reading the code, M06's readiness counts only the migrations that M06 itself contains (`MigrationStatus.GetPendingAsync` at `59bd98b`), so it should stay ready. This has **not been run yet**. `rtm07a-upgrade` is a restored copy of the live database with M07-A migrated and recorded. The block stops that project again when it ends, whether it passes or fails.

```bash
# [block: step1-rehearsal]
( set -euC -o pipefail; errexit_guard
  need preflight
  r1() { docker compose -p rtm07a-upgrade -f backend/docker-compose.yml -f "$A/rehearsal-m06.override.yml" --env-file "$V/compose/upgrade.env" "$@"; }
  printf 'services:\n  api:\n    image: religiontexts-api:m06-20261109\n' >"$A/rehearsal-m06.override.yml"
  r1 config | sed -E 's/(Password=)[^;"]*/\1<redacted>/; s/(POSTGRES_PASSWORD: ).*/\1<redacted>/' >"$A/05-rehearsal-config.txt"
  [ "$(count '^name: rtm07a-upgrade$' "$A/05-rehearsal-config.txt")" -eq 1 ] \
    && [ "$(count 'image: religiontexts-api:m06-20261109' "$A/05-rehearsal-config.txt")" -eq 1 ] \
    && [ "$(count 'published: "18472"' "$A/05-rehearsal-config.txt")" -eq 1 ] \
    && [ "$(count 'name: rtm07a-upgrade_pgdata' "$A/05-rehearsal-config.txt")" -eq 1 ] \
    && [ "$(count 'religiontexts_pgdata' "$A/05-rehearsal-config.txt")" -eq 0 ] || stop_ "not the isolated test project"
  trap 'r1 stop >"$A/05-rehearsal-stop.log" 2>&1' EXIT
  logrun "$A/05-rehearsal-up.log" r1 up -d --no-build --wait api
  http_is 200 http://127.0.0.1:18472/health/ready
  http_is 200 'http://127.0.0.1:18472/api/text-versions?lang=en'
  http_is 200 'http://127.0.0.1:18472/api/text-versions/synodal-john/reader?division=1&after=0&lang=en'
  http_is 404 http://127.0.0.1:18472/api/traditions
  mark rehearsal )
```

If this block fails, the API rollback is not shown to be safe after the migration. **Do not continue**; the plan needs revision.

### Step 2: backup and isolated restore check (A2)

The backup is taken only from the pre-change state, and only once per attempt. It is a custom-format `pg_dump` in a read-only transaction, written into the attempt folder. The block then checks that the dump is non-empty, records its SHA-256, lists it (16 table-data entries: the 15 tables and the migration history) and confirms that the migration and catalogue state did not change during the dump. Finally it makes the backup files read-only. The original tables are checked by the restore check, which compares the restored copy with the snapshot taken just before the dump.

```bash
# [block: step2-backup]
( set -euC -o pipefail; errexit_guard
  need preflight
  [ "$BASE" = "$A" ] || stop_ "a resumed attempt reuses the baseline in $BASE; do not take a new backup"
  [ "$(live_state)" = "$PRE_STATE" ] || stop_ "the live database is not in its pre-change state; see §6 (resuming)"
  snap 00
  sha256sum data/source-files/sha256/*/* >"$A/00-source-files.sha256"
  capture "$A/01-live-before-m07a.dump" "$A/01-pg_dump.log" docker exec -e PGOPTIONS='-c default_transaction_read_only=on' \
    religiontexts-postgres-1 pg_dump -U religiontexts -d religiontexts --format=custom
  [ -s "$A/01-live-before-m07a.dump" ] || stop_ "the dump is empty"
  (cd "$A" && sha256sum 01-live-before-m07a.dump >01-live-before-m07a.dump.sha256)
  capture "$A/01-dump-list.txt" "$A/01-dump-list.log" docker run --rm -i --network none "$PG" pg_restore --list \
    <"$A/01-live-before-m07a.dump"
  [ "$(count 'TABLE DATA public' "$A/01-dump-list.txt")" -eq 16 ] || stop_ "the dump does not list the 16 tables"
  [ "$(live_state)" = "$PRE_STATE" ] || stop_ "the database changed during the backup"
  chmod a-w "$A"/00-* "$A"/01-*
  mark backup )
```

The restore check runs in a disposable project named after the attempt. It has its own volume, a dummy password and no published database port. The block stops that project when it ends.

```bash
# [block: step2-restore-check]
( set -euC -o pipefail; errexit_guard
  need backup
  CKP="rtm07a-dc-${A##*attempt-}"
  ck() { docker compose -p "$CKP" -f backend/docker-compose.yml --env-file "$A/deploycheck.env" "$@"; }
  ! docker volume inspect "${CKP}_pgdata" >/dev/null 2>&1 || stop_ "volume ${CKP}_pgdata already exists"
  printf 'POSTGRES_PASSWORD=dc-%s\nAPI_PORT=18479\n' "$RANDOM$RANDOM" >"$A/deploycheck.env"
  ck config | sed -E 's/(Password=)[^;"]*/\1<redacted>/; s/(POSTGRES_PASSWORD: ).*/\1<redacted>/' >"$A/02-deploycheck-config.txt"
  [ "$(count "^name: $CKP\$" "$A/02-deploycheck-config.txt")" -eq 1 ] \
    && [ "$(count "name: ${CKP}_pgdata" "$A/02-deploycheck-config.txt")" -eq 1 ] \
    && [ "$(count 'religiontexts_pgdata' "$A/02-deploycheck-config.txt")" -eq 0 ] || stop_ "not the disposable project"
  trap 'ck stop >"$A/02-deploycheck-stop.log" 2>&1' EXIT
  logrun "$A/02-deploycheck-up.log" ck up -d --wait postgres
  logrun "$A/02-restore.log" docker exec -i "$CKP-postgres-1" pg_restore -U religiontexts -d religiontexts \
    --single-transaction --exit-on-error <"$A/01-live-before-m07a.dump"
  for q in fingerprints identifiers schema-objects; do
    docker exec -i -e PGOPTIONS='-c default_transaction_read_only=on' "$CKP-postgres-1" \
      psql -X -q -U religiontexts -d religiontexts -v ON_ERROR_STOP=1 <"$SQL/$q.sql" >"$A/02-restored-$q.txt"
    same "$A/00-$q.txt" "$A/02-restored-$q.txt"
  done
  mark restore-check )
```

The backup counts only with both markers present. A volume that is kept is not a backup.

### Step 3: tags (A3 starts)

```bash
# [block: step3-tags]
( set -euC -o pipefail; errexit_guard
  need preflight; need_any rehearsal; need_base
  img_is religiontexts-api:m06-20261109 "$M06_ID"
  if docker image inspect religiontexts-api:rollback-m06-20261109 >/dev/null 2>&1; then
    img_is religiontexts-api:rollback-m06-20261109 "$M06_ID"
  else
    docker tag religiontexts-api:m06-20261109 religiontexts-api:rollback-m06-20261109
  fi
  img_is "$CAND" "$CAND_ID"
  if docker image inspect religiontexts-api:m07a-20261110 >/dev/null 2>&1; then
    img_is religiontexts-api:m07a-20261110 "$CAND_ID"     # never re-pointed
  else
    docker tag "$CAND" religiontexts-api:m07a-20261110
  fi
  docker tag "$CAND" religiontexts-api:local
  img_is religiontexts-api:local "$CAND_ID"; img_is religiontexts-api:m07a-20261110 "$CAND_ID"
  img_is religiontexts-api:rollback-m06-20261109 "$M06_ID"; img_is religiontexts-api:rollback-m05-20261105 "$M05_ID"
  for t in local m07a-20261110 rollback-m06-20261109 m06-20261109 rollback-m05-20261105; do
    docker image inspect "religiontexts-api:$t" --format "$t {{.Id}}"; done >"$A/03-tags.txt"
  mark tags )
```

There is no interruption: a running container keeps its image. From here on, `migrate` and `cli` run the candidate.

### Step 4: apply only `CatalogueTraditions`

`--no-deps` leaves the running `postgres` alone. The checks compare the result with the baseline, so they also hold when a resumed attempt finds the migration already applied.

```bash
# [block: step4-migrate]
( set -euC -o pipefail; errexit_guard
  need tags; need_base
  logrun "$A/10-migrate.log" dc --profile tools run --rm --no-deps migrate
  snap 10
  same "$BASE/00-fingerprints.txt" "$A/10-fingerprints.txt"
  expect_diff "$BASE/00-identifiers.txt" "$A/10-identifiers.txt" "> migration|$MIG|10.0.13"
  expect_additive_schema "$BASE/00-schema-objects.txt" "$A/10-schema-objects.txt"
  http_is 200 http://127.0.0.1:8080/health/ready
  mark migrated )
```

The expected output is `Applying 1 migration(s): 20261109220020_CatalogueTraditions`, or on a resumed attempt a report that nothing is pending. The rehearsal added 42 schema lines.

### Step 5: record the curated catalogue, one command per block

Each command is atomic on its own; the pair is not. So each runs in its own block, behind a hard gate that reads the resulting state.

```bash
# [block: step5a-traditions]
( set -euC -o pipefail; errexit_guard
  need migrated; need_base
  logrun "$A/11-catalogue-traditions.log" dc --profile tools run --rm --no-deps cli catalogue traditions
  s=$(live_state)
  [ "$(sed -n 1,4p <<<"$s")" = $'migration|1\ncatalogue_tables|3\ntradition|2\ntradition_name|6' ] || stop_ "unexpected state: $s"
  snap 11
  same "$BASE/00-fingerprints.txt" "$A/11-fingerprints.txt"
  same "$A/10-identifiers.txt" "$A/11-identifiers.txt"; same "$A/10-schema-objects.txt" "$A/11-schema-objects.txt"
  mark traditions )
```

```bash
# [block: step5b-associations]
( set -euC -o pipefail; errexit_guard
  need traditions; need_base
  logrun "$A/12-catalogue-associations.log" dc --profile tools run --rm --no-deps cli catalogue associations
  [ "$(live_state)" = "$FINAL_STATE" ] || stop_ "unexpected state after catalogue associations"
  snap 12
  same "$BASE/00-fingerprints.txt" "$A/12-fingerprints.txt"
  same "$A/10-identifiers.txt" "$A/12-identifiers.txt"; same "$A/10-schema-objects.txt" "$A/12-schema-objects.txt"
  mark associations )
```

The output is `"outcome": "Recorded"` on a first run and `"Unchanged"` on a resumed one. The gate is the database state, not the wording.

### Step 6: switch the API (the only interruption)

```bash
# [block: step6-api]
( set -euC -o pipefail; errexit_guard
  need associations
  pg_before=$(docker inspect religiontexts-postgres-1 --format '{{.Id}} {{.State.StartedAt}}')
  logrun "$A/20-api-up.log" dc up -d --no-deps --no-build --force-recreate --wait api
  [ "$(docker inspect religiontexts-api-1 --format '{{.Image}}')" = "$CAND_ID" ] || stop_ "the api container does not run the candidate"
  [ "$(docker inspect religiontexts-postgres-1 --format '{{.Id}} {{.State.StartedAt}}')" = "$pg_before" ] || stop_ "postgres changed"
  mark api )
```

### Step 7: checks after the deployment (read-only)

The fingerprints are taken before anything that could write. The smoke runs **without `-Import`**, so it adds no live `import_run`. A repeat import would need its own authorization.

```bash
# [block: step7-checks]
( set -euC -o pipefail; errexit_guard
  need api; need_base
  http_is 200 http://127.0.0.1:8080/health/live; http_is 200 http://127.0.0.1:8080/health/ready
  for l in en uk ru; do
    for p in traditions traditions/christianity traditions/buddhism works/john; do
      curl -sf "http://127.0.0.1:8080/api/$p?lang=$l" >"$A/21-${p//\//-}-$l.json"; done; done
  snap 22
  same "$BASE/00-fingerprints.txt" "$A/22-fingerprints.txt"
  same "$A/12-identifiers.txt" "$A/22-identifiers.txt"
  sha256sum -c --quiet "$BASE/00-source-files.sha256"
  dc logs --no-color --no-log-prefix api >"$A/23-api.log"
  [ "$(count '"LogLevel":"\(Error\|Critical\)"' "$A/23-api.log")" -eq 0 ] || stop_ "the API logged errors"
  logrun "$A/24-smoke.log" powershell.exe -NoProfile -File scripts/smoke.ps1
  [ "$(count '42/42 checks passed' "$A/24-smoke.log")" -eq 1 ] || stop_ "the smoke did not pass 42/42"
  mark checked )
```

Then check in a browser, in en, uk and ru:
- home → Christianity → John, chapter 1;
- the navigation lists both traditions;
- the breadcrumb shows Christianity;
- Buddhism shows its empty state.

### Step 8: record

Update [M07_PROGRESS](M07_PROGRESS.md), [STATUS](STATUS.md) and [DOCKER_DEPLOYMENT §13](architecture/DOCKER_DEPLOYMENT.md) with:
- the image ID and the tags;
- the attempt folder;
- the results.

Removing the disposable project, or any other resource, is the owner's call.

## 6. Failure states and recovery

**First, read the state.** A non-zero exit does not prove that nothing was committed. A command can commit and then lose its connection, or fail while reporting. Before any retry or recovery, read the state, which writes only into the attempt folder:

```bash
live_state; docker inspect religiontexts-api-1 --format '{{.Image}}'; docker image inspect religiontexts-api:local --format '{{.Id}}'
```

| Where it failed | What the state can be | Recovery |
|---|---|---|
| Steps 0–2 | Nothing live changed. The failed attempt folder stays as it is | Fix the cause, then `begin_attempt` again. The new attempt takes its own backup, because the database is still in its pre-change state |
| Step 3 | Only tags changed | Run *recover-tags* (below) |
| Step 4 | `migrate` runs in one transaction, but a non-zero exit can still follow a commit. `live_state` shows either `migration\|0` with no catalogue tables (not applied) or `migration\|1` with 3 tables (applied) | Not applied: *recover-tags*, or resume later. Applied: resume (below), or *recover-tags* and stop with M06 serving. Any other combination: *contain*, and do not repair by hand |
| Step 5a | `catalogue traditions` is atomic. It may have committed before a failure was reported | Read `live_state`. Resume, or *recover-tags* and stop with M06 serving |
| Step 5b | **`catalogue traditions` has already committed** (2 traditions, 6 names). The association may or may not be committed | The same. Committed catalogue rows can stay: M06 ignores the new tables. **Never delete them automatically** |
| Step 6, or a step-7 check fails, while the original-table fingerprints are unchanged | Candidate or uncertain API; additive tables and rows in place | *api-rollback* (A3-R) |
| Any gate on the original-table fingerprints, or a state that cannot be explained | Data integrity is in question | *contain* (A3-R), then report. **No restore, automatic or otherwise**: a database restore is a separate decision with its own plan, and it must account for anything written after the backup |

**Resuming after a partial rollout.** Use the earlier attempt's verified backup as the baseline; never use a new dump.

```bash
begin_resume backups/m07a-deployment/attempt-<the first attempt>
```

Then run steps 0, 3, 4, 5a, 5b, 6 and 7 again in the new attempt folder. The rehearsal marker is taken from the baseline attempt. Every step is safe to repeat: `migrate` finds nothing pending, the catalogue commands answer `Unchanged`, and the gates compare with the baseline. The backup block refuses to run on a resumed attempt.

```bash
# [block: recover-tags]
( set -euC -o pipefail; errexit_guard
  img_is religiontexts-api:rollback-m06-20261109 "$M06_ID"
  [ "$(docker inspect religiontexts-api-1 --format '{{.Image}}')" = "$M06_ID" ] || stop_ "the api container is not M06: use api-rollback"
  docker tag religiontexts-api:rollback-m06-20261109 religiontexts-api:local
  img_is religiontexts-api:local "$M06_ID"
  live_state >"$A/90-state.txt"; snap 90
  same "$BASE/00-fingerprints.txt" "$A/90-fingerprints.txt"
  mark tags-restored )
```

```bash
# [block: api-rollback]
( set -euC -o pipefail; errexit_guard
  img_is religiontexts-api:rollback-m06-20261109 "$M06_ID"
  docker tag religiontexts-api:rollback-m06-20261109 religiontexts-api:local
  img_is religiontexts-api:local "$M06_ID"
  logrun "$A/91-rollback-up.log" dc up -d --no-deps --no-build --force-recreate --wait api
  [ "$(docker inspect religiontexts-api-1 --format '{{.Image}}')" = "$M06_ID" ] || stop_ "the api container is not M06"
  http_is 200 http://127.0.0.1:8080/health/ready
  http_is 200 'http://127.0.0.1:8080/api/text-versions?lang=en'
  http_is 404 http://127.0.0.1:8080/api/traditions
  live_state >"$A/91-state.txt"; snap 91
  same "$BASE/00-fingerprints.txt" "$A/91-fingerprints.txt"
  mark rolled-back )
```

The API rollback **leaves** the migration-history row, the three tables and their rows in place, as step 1 rehearsed. They are not dropped.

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

*contain* stops only the API, which stops serving possibly altered data. If the block fails, the API may still be serving: check `docker ps` and report. It leaves PostgreSQL and every image, tag and volume as they are. The owner decides what follows.

**This plan never** runs any of these on the live project:
- `docker compose down` or `down -v`;
- `up` without `--no-deps`;
- `build`, `acquire`, `import` or `rights …`;
- `smoke.ps1 -Import`;
- a restore.

It changes no `.env`, Compose file, source file or package. It removes no image, tag, container, volume, row or table.

## 7. Commit and push (a separately selectable scope)

This task prepares the commit only. The commit can come before or after the rollout; if it comes first, the deployed image has a commit to refer to.

**Review before and after staging:**

```bash
git status --short
git status --short --ignored | grep -E '^!! (data/|backups/|backend/\.env)'   # these must stay ignored
git diff --check
# after staging:
git diff --cached --name-status         # compare with the expected paths below, one by one
git diff --cached                       # read the whole staged diff
```

**Secrets.** No search pattern proves that staged content holds no secret. The person committing reads the whole staged diff, including every new file. A `grep` for words such as `password` may help, but it is not the check.

**Expected scope:**
- **M07-A code:**
  - the backend files under `ReligionTexts.Api` (`Program.cs`, `.csproj`, `Tools/CommandLine.cs`, `Endpoints/CatalogueEndpoints.cs`, `Curation/Library/catalogue.json`), `.Application`, `.Domain/Library`, and `.Infrastructure`, including the migration `20261109220020_CatalogueTraditions` and its snapshot;
  - the Web changes, including the deletion of `Traditions/TraditionCatalog.cs` and the new `Services/TraditionDirectory.cs` and `Traditions/TraditionPresentation.cs`;
  - `scripts/smoke.ps1`.
- **M07-A documentation:** `docs/M07_PROGRESS.md`, this plan, the M07 lines of `docs/STATUS.md`, `docs/ROADMAP.md` and `docs/README.md`, `backend/README.md` and `frontend/README.md`.
- **The preserved M06 acceptance record of 2026-11-09:** the opening note of `docs/M06_ACCEPTANCE_REPORT.md` and the M06 lines of STATUS, ROADMAP and the documentation map.
- **Excluded, and gitignored:** `data/` (evidence, store, dumps), `backups/`, `backend/.env`, `bin/` and `obj/`.

**Proposed message:**

```text
feat: catalogue traditions and work associations from the database (M07-A)

Block M07-A (Bridge run 20261109-004), accepted by the owner on 2026-11-10:
- Domain and Infrastructure: Tradition with localized names and
  WorkTraditionAssociation; additive migration CatalogueTraditions
  (three tables, three indexes).
- Application and Api: idempotent curation commands (catalogue traditions,
  catalogue associations) from Curation/Library/catalogue.json; read APIs
  GET /api/traditions, /api/traditions/{key}, /api/works/{key} with the
  existing rights filter.
- Web: home, navigation, tradition page and reader breadcrumb read the API;
  the M05 mapping is removed; TraditionDirectory shares one request;
  ReaderApi maps HttpClient timeouts and malformed success bodies to
  controlled results (review finding R1).
- scripts/smoke.ps1: catalogue checks and isolated-stack parameters.
- Docs: M07_PROGRESS, M07A_DEPLOYMENT_PLAN, STATUS, ROADMAP, documentation
  map, backend and frontend READMEs.

Also records the owner's M06 acceptance of 2026-11-09.
```

The message claims no model authorship. Any attribution trailer follows the conventions of whoever makes the commit. Push only to `origin` `main`, with no force (D-048).

## 8. Kept separate

- **Package advisory.** `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13, which both the live M06 image and the candidate contain. The previous review (REVIEW-001) describes the advisory as a Blazor debugger scenario, with 10.0.14 named as fixed. It is not an established failure of the reader. Deploying the candidate does not change this exposure. Any update is a separate, reviewed package change ([M07_PROGRESS §4](M07_PROGRESS.md#4-limits-and-open-points)).
- **Not prerequisites of this deployment:** the rest of M07 (approved descriptions, collections, schemes, bibliography, datings, references), the M03 sign-off question (STATUS discrepancy 1), and OQ-49, OQ-50 and OQ-54. No evidence ties any of them to this additive step.
