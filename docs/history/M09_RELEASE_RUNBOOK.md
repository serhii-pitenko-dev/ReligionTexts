# M09: local release and rollback (executed on live on 2026-11-26)

**Executed:** 2026-11-26 by the worker (Claude Code), Bridge run 20261124-002, task 006, under the owner's authorization
[D-116](DECISIONS.md#d-116), after the owner's acceptance of M09 ([D-115](DECISIONS.md#d-115)). Every gate passed; no
rollback was needed. The record is §6; the evidence is `data/verification/20261124-002/task006/` (gitignored).

**What the release does.** It promotes the accepted M09 image to the local stack (`religiontexts`) by its ID, without
rebuilding, downloading or importing anything, and changes nothing else:
1. tag the previous live image for rollback and the accepted image for the release;
2. move `religiontexts-api:local` to the accepted image;
3. recreate only `api` with `--no-deps --no-build --pull never --force-recreate --wait`.

M09 adds no migration and changes no stored data: the database, the store, `backend/.env` and the PostgreSQL container
stay as they are. No `migrate`, `acquire`, `import`, `batch` or `record` command runs against live.

## 1. Inputs

| Item | Value (2026-11-26) |
|---|---|
| **Live before (M08)** | `religiontexts-api:local` = `m08-20261122` = build 3, `sha256:2b0f4abfbd6830ff7e23ad4d0e00b2182494049ebe4bf38911cee47cc1200fc2`; container `religiontexts-api-1` |
| **Accepted image (M09)** | `sha256:bd1c6013b5772b3e5d8349c4b82c6afea056909f0c0045bd139080ff59e02ada`, built 2026-11-26T10:22:06Z from the working tree (stages 1–5) as `rt20261126-m09s5-api:candidate`; verified on the isolated candidate `rt20261126-m09s5` (127.0.0.1:18680, a restore of the M08 release package) in task 005; accepted in D-115 |
| **Database** | `religiontexts` on `religiontexts-postgres-1` (`postgres:18@sha256:edb0c08d…`): 14 migrations, the last `20261120201210_WitnessRecordsAndRestatements`; whole fingerprint (`scripts/backup/fingerprint.sql`, SHA-256 of the output) `ae92aec1…`, the M08 package's. The M09 image needs no other migration: the working tree adds none, and the candidate ran on a restore of the same package |
| **Store and configuration** | `data/source-files-m08-20261122` (9 files), mounted read-only through `SOURCE_FILES_DIR` in `backend/.env`; unchanged |
| **API change** | Additive only: the witness passage (`GET /api/works/{work}/witnesses`) gives each witness's transcription language. Of the 259 reads of `scripts/backup/api-compare.js`, only the two John witness passage reads differ from M08 |

**Promote, do not rebuild.** Every gate checks image IDs, not tags.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m08-20261126` | M08 build 3 `sha256:2b0f4abf…` | **New** |
| `religiontexts-api:m09-20261126` | M09 `sha256:bd1c6013…` | **New** release tag |
| `religiontexts-api:local` | M08 → M09 | Moved; moved back only by the rollback |

## 2. Binding the commit to the image

The accepted image was built from the uncommitted working tree. Two checks bind it to what is committed (files in
`data/verification/20261124-002/task006/run/`):

- **Before the release** (s0b, `s0b-binding.txt`): the same `docker build -f backend/Dockerfile .` ran again on the
  working tree under a temporary tag.
  - Every step was a BuildKit cache hit, including each `COPY` of the sources (keyed on the content of the copied
    files) and `dotnet publish`.
  - The image ID differed, because the image configuration carries its creation time. So the `/app` files of both
    images were compared: **294 of 294 byte-equal**.
- **After the push** (s4a and s4b, `s4-commit-binding.txt`, `s4b-commit-eol.txt`): the pushed commit
  `9a8a8cb182e6eca810944bf0fc60d03b2226ed8a` was exported with `git archive` and built the same way.
  - **Exported as stored (LF everywhere):** 3 of 294 `/app` files differ: `ReligionTexts.Infrastructure.dll`, its
    `.pdb` and the static web assets endpoints manifest.
  - **The cause is line endings.** 42 build-context files of the working tree differ from the commit by CR only.
    Git checked them out with CRLF (`core.autocrlf=true`), and M09 did not change them: 28 EF migration sources, 12
    `.resx` files and 2 `launchSettings.json`. The commit stores them with LF (`text=auto`).
  - **Built from the commit with only those 42 files in their checked-out form (CRLF): 293 of 294 files are
    byte-equal**, including every assembly. The endpoints manifest differs only in its 742 `Last-Modified` header
    values (file times). Its routes, ETags and every other field are equal.
- Inside the build context, only `frontend/README.md` changed after s0b, and it does not reach `/app`.
- The temporary images were removed; the accepted image was not touched.

So the released image is what this commit builds when it is checked out on this machine. A checkout with LF line endings
(for example on Linux) builds a byte-different `ReligionTexts.Infrastructure.dll` and `.pdb`, because those 28
migration sources then differ in line endings. Those migrations are already applied on live, and the release ran none.
The commit message of `9a8a8cb` states the s0b result only ("byte-equal (294 files)" of the working tree); this section
is the exact record.

## 3. Steps

Conventions as in [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md#3-steps): Git Bash from the repository root with
`MSYS_NO_PATHCONV=1` and `curl -o NUL`; `dc` is `(cd backend && docker compose …)` with the live `.env` and the Compose
variables removed from the shell; one script per phase (`data/verification/20261124-002/task006/`), frozen by SHA-256
before the live phase. Every write is limited to an allow-list: three tags by exact name and ID, and `up` of `api` only.

| Phase | What | Gate | Live change |
|---|---|---|---|
| **s0. Baseline** (read-only) | HEAD = `origin/main` = remote; D-115 names the image; the working tree against the end of task 005; live image, readiness, 14 migrations, fingerprint = the package's; no `cli` or `migrate`; `.env` and the store mount; the accepted image by ID; release tags free; rollback assets (M07 database, M08 backups); the other stacks 200 | All PASS | None |
| **s0b. Binding** | §2 | `/app` equal | None (a temporary image, removed) |
| **s1. Backup and capture** (read-only) | `scripts/backup/backup.sh` (version 1) of the live database and store into `backups/m09-20261126-1/pre` (it runs `verify-backup.sh`); every live API read captured (`api-compare.js` of live against itself) | PASS; fingerprint in the backup = live | None |
| **s2. Switch** | Pre-gates again; the three tags; `dc up -d --no-deps --no-build --pull never --force-recreate --wait api`; a `/health/ready` poller every 0.2 s | Running image = M09 by ID; ready; database, store mount (read-only), `.env`, PostgreSQL (ID, start), 14 migrations and fingerprint unchanged | Tags; the API container |
| **s3. Checks** (read-only) | `scripts/smoke.ps1` (no `-Import`) with the live store; every API read against the accepted candidate (18680); against the s1 capture; data, backups and rollback assets; the other stacks and containers | Smoke passes; every read equal to the candidate; only the witness passage reads differ from M08; unchanged data; only `religiontexts-api-1` changed | None |
| **UI** (read-only) | The task 005 browser checks (`m09s5-browser.js`) against 8080: Translations actions on desktop and phone, the ten L10N-14 criteria, metadata fallback and the Pali label, the disabled demonstrations, the journeys, comparable screenshots | No failure | None |

## 4. Rollback

**If a gate fails after the switch** (`data/verification/20261124-002/task006/rollback.sh`, frozen with the phases):
1. tag `religiontexts-api:rollback-m08-20261126` (M08 build 3) as `local`;
2. `dc up -d --no-deps --no-build --pull never --force-recreate --wait api`;
3. check: the running image is M08 build 3 by ID; `/health/ready` 200; the fingerprint is the package's; every API read
   equals the s1 capture.

The release changes no data, so the rollback is the image switch alone. It is the tag-and-recreate recovery of the M08
runbook (§4, steps 3–4), rehearsed in run 20261122-001 as part of R-SWITCH (`local` moved back and the previous image
recreated, every API read equal to the capture). It was not rehearsed separately for M09.

**If the database were in question:** `backups/m09-20261126-1/pre` (`backup.sh` 18/18, the whole fingerprint `ae92aec1…`)
restores with `scripts/backup/restore.sh` into a new empty database. The M08 and M07 rollback assets stay as they were:
`religiontexts_m07_20261122`, `data/source-files`, `religiontexts-api:rollback-m07def-20261122` and
`backups/m08-20261122-1/`.

**Never done:** `docker compose down` or `down -v`, `up` without `--no-deps`, `build` on live, `prune`, deleting a tag
that names a kept image, a database, a row or a stored file.

## 5. After the release

- `religiontexts-api:rollback-m08-20261126`, `backups/m09-20261126-1/` and the isolated candidate `rt20261126-m09s5`
  (18680) stay as they are until the owner decides. The stage review stands (18650, 18660, 18670) and the preview 18630
  are unchanged.
- A local backup on the same disk is not disaster recovery; no off-host copy exists (as for M08).

## 6. Execution record (2026-11-26, Bridge run 20261124-002, task 006)

Authorized by the owner on 2026-11-26 ([D-116](DECISIONS.md#d-116)). Executed by the worker (Claude Code) from frozen
scripts (`run/frozen-scripts.sha256`; the paths below are under `data/verification/20261124-002/task006/`). Times are
UTC.

| Phase | Time | Result |
|---|---|---|
| s0. Baseline | 17:53:57 | All gates PASS. HEAD = `origin/main` = remote `3aec3131607b8162389ba2dd28bbc8f49f26af68`. Against the end of task 005 only `docs/DECISIONS.md` (D-115), `docs/ROADMAP.md` and `docs/STATUS.md` (the acceptance notes) had changed. Live ran M08 build 3 by ID, ready 200, 14 migrations, fingerprint = the package's, no `cli` or `migrate`. The accepted image was present; the release tags were free; the other stacks answered 200 (`run/s0-baseline.txt`) |
| s0b. Binding | 17:54:33 | 14 of 14 build steps cached; `/app` 294 of 294 files equal to the accepted image's; the temporary image removed (`run/s0b-binding.txt`) |
| s1. Backup and capture | 17:55:02–17:55:15 | `backup.sh` 18/18 PASS into `backups/m09-20261126-1/pre` (12,659,446 bytes; fingerprint = the package's = live); 259 API reads captured from M08 (`run/s1-backup.txt`) |
| Preview | 17:55:48–17:55:51 | `docker compose --dry-run` of the switch: only `religiontexts-api-1` recreated (`run/s2-dry-run.txt`). Live M08 against the candidate: 257 of 259 reads equal (`run/s2-pre-live-vs-candidate.tsv`), the two John witness passage reads differ (the additive language field) |
| s2. Switch | 17:55:58–17:56:12 | Pre-gates PASS. Tags set and checked by ID. `up` exit 0 (Recreate, Started, Healthy) between 17:56:01.930 and 17:56:08.330; the new container started at 17:56:02.618. The poller had 1 failed sample of 27 (17:56:02.315, no connection) between 200 at 17:56:02.037 and 200 from the sample at 17:56:02.613, so `/health/ready` was unavailable for well under a second. Post-gates all PASS: image M09 by ID, ready 200, database `religiontexts`, store read-only and unchanged, PostgreSQL ID and start unchanged, `.env` unchanged, 14 migrations, fingerprint unchanged (`run/s2-switch.txt`, `run/s2-ready-poll.txt`) |
| s3. Checks | 17:56:43–17:56:58 | All gates PASS: smoke 66/66 (no import); 259 of 259 reads equal to the accepted candidate (18680); against M08 only the two John witness passage reads changed; fingerprint, migrations, store and M08 backups unchanged; the pre-release backup verifies again; the rollback tags, the M07 database and the frozen `rollback.sh` in place; the other stacks 200; of all containers only `religiontexts-api-1` changed (`96a657fc…` → `53e9350e…`); volumes unchanged (`run/s3-checks.txt`) |
| UI | 17:57:10–18:05:34 | `m09s5-browser.js` of task 005 (unchanged, `run/ui-scripts-sha256.txt`) against 8080: **163 checks, 157 pass, 0 fail, 6 unavailable** (J-05 timeline and J-22 parallels in 3 languages: no such data in the corpus). It covered the Translations actions on desktop and the phone sheet in en/uk/ru, the ten L10N-14 criteria, the metadata fallback and the Pali label, the disabled demonstrations, the journeys including the Textual witnesses at John 3:16 and the chapter transcription, 6 axe scans (0 violations), and 36 screenshots (3 languages × 2 themes, at 1920, 1366 and 390 px). The 3 console errors are the 404s of the deliberate unknown-version check (`run/ui.log`, `run/ui/`) |

No gate failed and `rollback.sh` was not run. After the release, live runs `religiontexts-api:local` =
`religiontexts-api:m09-20261126` = `sha256:bd1c6013…2ada`. `religiontexts-api:rollback-m08-20261126` names M08 build 3,
and `m08-20261122` and `rollback-m07def-20261122` are unchanged.

| Step | Time | Result |
|---|---|---|
| Commit | 18:06:56 | `9a8a8cb182e6eca810944bf0fc60d03b2226ed8a` on `3aec313`: 63 files (51 changed, 12 added), reviewed before staging: no `.env`, `data/`, `backups/`, database or corpus file, no secret value, `git diff --cached --check` clean |
| Push | 18:07:06 | `git push origin main`, normal: `3aec313..9a8a8cb`; the remote `refs/heads/main` = `origin/main` = HEAD |
| s4a, s4b. Commit binding | 18:07:51–18:14:09 | §2: from the commit with this checkout's line endings, 293 of 294 `/app` files byte-equal; the endpoints manifest differs only in `Last-Modified` dates |
| s5. After the push | 18:15:19 | Live: M09 by ID, ready 200, `/health/live` and the home page 200; fingerprint, 14 migrations, store, tags, backup, M07 database unchanged; no `cli` or `migrate`; the other stacks 200; containers as after s3 (`run/s5-post-push1.txt`). The only open item was this record, completed in a follow-up documentation commit |

**Limits of the checks.** The phone views are emulated in desktop Chrome; accessibility was checked with automated tools
(axe); the timeline and parallels exist only as their unavailable states. These are the limits recorded in D-115.

## Appendix A. Revision history

| Date, run | Change |
|---|---|
| 2026-11-26, 20261124-002 task 006 | Written and executed on live under D-116 (§6); committed in `9a8a8cb` |
| 2026-11-26, 20261124-002 task 006 | §2 records the binding of the pushed commit (s4a, s4b) precisely; §6 records the commit, the push and the state after it. Documentation only |
