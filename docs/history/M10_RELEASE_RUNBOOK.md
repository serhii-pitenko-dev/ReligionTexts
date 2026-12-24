# M10: local release and rollback (executed on live on 2026-12-06)

**Executed:** 2026-12-06 by the worker (Claude Code), Bridge run 20261206-001, task 001, under the owner's authorization
[D-120](DECISIONS.md#d-120), after the owner's acceptance of M10 including the header shown on the preview 18710
([D-119](DECISIONS.md#d-119)). Every gate passed; no rollback was needed. The record is §6; the evidence is
`data/verification/20261206-001/task001/` (gitignored).

**What the release does.** Unlike M09, M10 changes stored data. Inside one maintenance window, with the API stopped:
1. keep the M09 database as an exact rollback copy (`CREATE DATABASE … TEMPLATE religiontexts STRATEGY FILE_COPY`);
2. apply the two M10 migrations with the release image's `migrate` service;
3. record, with the application's own commands, the curated work reference names, the curated rights records of the
   nine datasets (the [D-117](DECISIONS.md#d-117) LexicalIndexing authorizations, local index only) and the local search
   data (`search index`), each run twice to show the second run changes nothing;
4. start the accepted integrated image, promoted by ID, not rebuilt, with
   `--no-deps --no-build --pull never --force-recreate --wait`.

Nothing is downloaded, acquired or imported. The source store, `backend/.env` and the PostgreSQL container stay as they
are. No other dataset's permission changes: AI processing, public redistribution and deployment stay unauthorized.

## 1. Inputs

| Item | Value (2026-12-06) |
|---|---|
| **Live before (M09)** | `religiontexts-api:local` = `m09-20261126` = `sha256:bd1c6013b5772b3e5d8349c4b82c6afea056909f0c0045bd139080ff59e02ada`; container `religiontexts-api-1` |
| **Accepted image (M10 with the header)** | `sha256:dbc3a911fdd164d41a53a1bb0ef8350189fc192278d7ae24beb7bf880fc2310f`, built from the working tree in Bridge run 20261129-002, task 001 as `rt20261129-002-hdr-api:candidate` (the M10 acceptance candidate of run 20261129-001, `sha256:3b44d86b…`, plus the header) and shown on the preview 127.0.0.1:18710; accepted in D-119 |
| **Database** | `religiontexts` on `religiontexts-postgres-1` (`postgres:18@sha256:edb0c08d…`): 14 migrations, the last `20261120201210_WitnessRecordsAndRestatements`; whole fingerprint (`scripts/backup/fingerprint.sql`) `ae92aec1…`, unchanged since the M08 package. M10 adds `20261126192906_LexicalSearchAndReferenceNames` and `20261127102340_FullTextSearch` (16 migrations) |
| **Store and configuration** | `data/source-files-m08-20261122` (9 files), mounted read-only through `SOURCE_FILES_DIR` in `backend/.env`; unchanged |
| **Data recorded** | `catalogue reference-names` (curated `reference-names.json`); `rights record <dataset>` for `ebible-engwebp`, `ebible-russyn`, `ebible-ukr1871`, `gutenberg-2017`, `vri-dhammapada`, `cntr-01`, `cntr-03`, `cntr-05`, `cntr-p66` (curated rights files with the D-117 authorizations); `search index`. Expected: exactly the nine LexicalIndexing verdicts change from denied to allowed; search data for all 12 versions (8 editions and translations, 4 CNTR transcriptions of John), 9,681 passages |
| **API change** | Additive. Of the 259 reads of `scripts/backup/api-compare.js`, 8 differ from M09: the version details (`/api/text-versions/{key}?lang=en`) of the 8 readable versions, where `provenance.uses[LexicalIndexing].allowed` becomes true with the D-117 reason. The search endpoints are new |

**Promote, do not rebuild.** Every gate checks image IDs, not tags.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m09-20261206` | M09 `sha256:bd1c6013…` | **New** |
| `religiontexts-api:m10-20261206` | M10 `sha256:dbc3a911…` | **New** release tag |
| `religiontexts-api:local` | M09 → M10 | Moved; moved back only by the rollback |

## 2. Binding the source to the image

The accepted image was built from the uncommitted working tree.

- **Before the release** (s0b): the same `docker build -f backend/Dockerfile .` ran on the working tree under a temporary
  tag. All 14 build steps were cache hits. Of the 295 `/app` files, 294 are byte-equal; the static web assets endpoints
  manifest differs only in its 757 `Last-Modified` values (file times). The temporary image was removed.
- **Before the commit** (s4): the staged tree (`git write-tree`) was exported with `git archive`, the files that differ
  from the working tree by CR only were put back in this checkout's form (`core.autocrlf=true`; the commit stores LF, see
  [M09_RELEASE_RUNBOOK §2](M09_RELEASE_RUNBOOK.md#2-binding-the-commit-to-the-image)), and the export was built and
  compared the same way. The result is in §6.

A checkout with LF line endings builds a byte-different `ReligionTexts.Infrastructure.dll`, as for M09.

## 3. Steps

Conventions as in [M09_RELEASE_RUNBOOK](M09_RELEASE_RUNBOOK.md#3-steps): Git Bash from the repository root with
`MSYS_NO_PATHCONV=1` and `curl -o NUL`; `dc` is `(cd backend && docker compose …)` with the live `.env` and the Compose
variables removed from the shell; one script per phase (`data/verification/20261206-001/task001/`), frozen by SHA-256
before the live phase. `cli` and `migrate` run with `--no-deps -T --pull never`. The only SQL that writes is the
allow-listed `CREATE DATABASE religiontexts_m09_20261206 TEMPLATE religiontexts STRATEGY FILE_COPY` (and, for the
rollback, two allow-listed renames). Every other database write is the application's own command.

| Phase | What | Gate | Live change |
|---|---|---|---|
| **s0. Baseline** (read-only) | HEAD = `origin/main` = remote; the working tree against the end of run 20261129-002; no build-context file newer than the accepted build; live image, readiness, 14 migrations, fingerprint, `.env`, store mount, verdicts; the accepted image by ID and still run by 18710; release tags and rollback names free; rollback assets; the other stacks | All PASS | None |
| **s0b. Binding** | §2 | `/app` equal | None (a temporary image, removed) |
| **s1. Backup and capture** (read-only) | `scripts/backup/backup.sh` of the live database and store into `backups/m10-20261206-1/pre` (it runs `verify-backup.sh`); every live API read captured | PASS; fingerprint in the backup = live | None |
| **Rehearsal** (isolated) | Stand `rt20261206-rel` (18720): `restore.sh` of the s1 backup, `verify-restore.sh` with live as the reference; then `s2-release.sh rel` and `rollback.sh rel` with the same scripts as live | All gates PASS; rollback reads = the s1 capture | None |
| **Regression** (isolated) | The M10 suites on the accepted image (§6) | Each result equal to its accepted baseline | None |
| **s2. Release** | Pre-gates; the three tags; stop `api`; no session on `religiontexts`; the rollback copy and its fingerprint; `migrate`; `catalogue reference-names`; `rights record` ×9, twice; `search index`, twice; `up` of `api`; a `/health/ready` poller | Image M10 by ID; ready; database `religiontexts`; store (read-only), `.env` and PostgreSQL (ID, start) unchanged; 16 migrations; rollback copy = the pre-release fingerprint; exactly the 9 verdicts changed; pass 2 `Unchanged`, index 2 built 0; 12 versions with search data for 9,681 passages | Tags; the API container; the database |
| **s3. Checks** (read-only) | State and rollback assets; search data and verdicts against the rehearsal; coverage through the API; every search and read against the rehearsal, 18710 and 18697; reads against the s1 capture; smoke with `-Performance`; INF-16; the browser suites | All PASS; equal to the rehearsal and the accepted stands; only the 8 expected reads changed | None |
| **s4. Commit binding** (read-only) | §2 on the staged tree | `/app` equal apart from `Last-Modified` | None |

## 4. Rollback

**If a gate fails after the window opens** (`data/verification/20261206-001/task001/rollback.sh live`, frozen with the
phases; rehearsed on the stand in about 10 s):
1. stop `api`;
2. rename `religiontexts` to `religiontexts_m10_attempt_20261206` and `religiontexts_m09_20261206` to `religiontexts`
   (the two allow-listed renames);
3. check the fingerprint (`ae92aec1…`) and 14 migrations;
4. tag `religiontexts-api:rollback-m09-20261206` (M09) as `local` and `dc up -d --no-deps --no-build --pull never
   --force-recreate --wait api`;
5. check: the running image is M09 by ID; `/health/ready` 200; every API read equals the s1 capture.

The M10 attempt stays as a renamed database for diagnosis. The M09 image then runs on the exact
pre-release copy.

**If the database were in question:** `backups/m10-20261206-1/pre` (`backup.sh` 18/18, fingerprint `ae92aec1…`) restores
with `scripts/backup/restore.sh` into a new empty database; its recovery was verified on the rehearsal stand
(`verify-restore.sh` 33/33). The earlier rollback assets stay as they were: `religiontexts_m07_20261122`,
`religiontexts-api:rollback-m08-20261126`, `backups/m09-20261126-1/` and `backups/m08-20261122-1/`.

**Never done:** `docker compose down` or `down -v`, `up` without `--no-deps`, `build` on live, `prune`, dropping a
database, deleting a tag that names a kept image, a row or a stored file.

## 5. After the release

- `religiontexts_m09_20261206` (the exact M09 database), `religiontexts-api:rollback-m09-20261206` and
  `backups/m10-20261206-1/` (`pre`, the M09 state; `post`, the M10 state after the release) stay as they are until the
  owner decides.
- The stands of this run, `rt20261206-rel` (18720–18723) and `rt20261206-fx` (18724–18725), the preview 18710, the review
  stands 18697/18698 and the earlier stands are kept.
- A local backup on the same disk is not disaster recovery; no off-host copy exists (as for M08 and M09).

## 6. Execution record (2026-12-06, Bridge run 20261206-001, task 001)

Authorized by the owner on 2026-12-06 ([D-120](DECISIONS.md#d-120)). Executed by the worker (Claude Code) from frozen
scripts (`run/frozen-scripts.sha256`; the paths below are under `data/verification/20261206-001/task001/`). Times are
UTC.

| Phase | Time | Result |
|---|---|---|
| s0. Baseline | 14:21:01–14:21:40 | All gates PASS. HEAD = `origin/main` = remote `d04446a8defa0f0b6ad44b373f9f946768da8150`. The 72 status lines equal the end of run 20261129-002; no build-context file newer than the accepted build. Live ran M09 by ID, ready 200, 14 migrations, fingerprint `ae92aec1…`, 81 verdicts with no LexicalIndexing allowed. The accepted image was present and run by 18710 (`run/s0-baseline.txt`) |
| s0b. Binding | 14:21:59–14:22:05 | 14 of 14 steps cached; 295 `/app` files, 294 byte-equal, the endpoints manifest equal apart from 757 `Last-Modified` values (`run/s0b-binding.txt`) |
| s1. Backup and capture | 14:22:24–14:22:37 | `backup.sh` 18/18 PASS into `backups/m10-20261206-1/pre` (12,659,446 bytes; dump 1,320,083 bytes; fingerprint = live); `MANIFEST.json` SHA-256 `2cff2144…`, 19 of 19 artifacts equal; 259 API reads captured (`run/s1-backup.txt`) |
| Rehearsal | 14:23:13–14:27:46 | On `rt20261206-rel`: `restore.sh` 8/8, `verify-restore.sh` 33/33 (259 of 259 reads equal to live, smoke). `s2-release.sh rel`: every gate PASS; API down about 62 s. `rollback.sh rel`: every gate PASS, every read equal to the s1 capture, about 10 s (`run/s2-rel.txt`, `run/rollback-rel.txt`, `evidence/rel-*.txt`) |
| Regression | 14:30–15:05 | On the accepted image (REL with the real corpus, `rt20261206-fx` with the synthetic rights fixtures of run 20261129-001): real-corpus API 166/166; fixture API (g-api) 135/185, the 50 documented differences of run 20261129-001; contract 17/17 on both; rights 18/18 at every step; coverage through the API 21/21; browser: header 228/228, M10 suite 79/79, M10b suite 54/56 (the 2 documented D-117 differences); M09 reader walk 64 of 67 observations equal to M09, the 3 differences of run 20261129-001 (none from the header); smoke `-Performance` 69/69; INF-16 reader page p95 6.3 ms, lexical 21.0 ms. Every search (62) and read (259) of REL equal to 18710 and 18697 (`evidence/`) |
| s0. Pre-live | 15:05:28–15:05:46 | Gates as in s0, all PASS except the expected "attempt folder free" (s1 had created it) (`run/s0-prelive.txt`) |
| s2. Release | 15:05:56–15:07:19 | Pre-gates PASS. Tags set by ID. API stopped 15:06:02.535; no session; rollback copy 15:06:04.182 (fingerprint `ae92aec1…`); `migrate` to 16 migrations; reference names `Recorded`; rights pass 1 `Recorded` ×9, pass 2 `Unchanged` ×9; index 1 built 12, index 2 built 0; API up, ready 200 at 15:07:12.778. `/health/ready` failed from 15:06:03.291 to 15:07:05.667 (about 62 s, as rehearsed). Post-gates all PASS: image M10 by ID, store, `.env` and PostgreSQL unchanged, exactly the 9 LexicalIndexing verdicts changed, 12 versions with search data for 9,681 passages. Fingerprint after `98a23eb4…` (`run/s2-live.txt`, `run/s2-live/`) |
| s3. Checks | 15:07:31–15:08:00 | All gates PASS: state, tags, rollback copy, store, `.env`, PostgreSQL, M07 database; of all containers only `religiontexts-api-1` changed (`53e9350e…` → `91717bd4…`); volumes and the other stacks unchanged; the pre-release backup verifies (33/33) and the M09 and M08 backups are unchanged; search data and verdicts equal to the rehearsal's; coverage through the API 21/21; 62 of 62 searches and 259 of 259 reads equal to the rehearsal, 18710 and 18697; against the s1 capture exactly the 8 expected reads changed. The whole fingerprint after the release (`98a23eb4…`) differs from the rehearsal's (`a0177766…`) in 6 of 82 lines: the six tables the release commands write, which are row for row equal once their time columns (`recorded_at`, `computed_at`, `built_at` and the like) and the ids generated by the release are left out (`run/s3-checks.txt`, `run/s3/`, `run/s3/release-tables-rel-vs-live.txt`) |
| Smoke and INF-16 | 15:08–15:09:31 | `smoke.ps1 -Performance` with the live store: 69/69; reader pages p95 6 ms, lexical searches p95 20.2 ms. INF-16 (run 20261129-001's method, the same request lists as on REL): reader page p95 6.1 ms (7.5 ms at concurrency 4), lexical 21.0 ms (20.5 ms at concurrency 4), no failure (`run/s3/smoke-performance-live.txt`, `run/s3/perf-live/`) |
| UI | 15:09:35–15:26:18 | The browser suites run on the accepted image, now against 8080 (headless Chrome, axe-core 4.14.0, GET only): header (run 20261129-002) 228/228; M10 (run 20261129-001, synthetic parts on the fixture stand 18724) 79/79; each equal check by check to the rehearsal; the one page error is the favicon 404 also seen on REL. The M09 reader walk: 67 of 67 observations equal to the walk of the accepted image on REL, console errors equal (`run/s3-ui.txt`, `run/s3/`) |
| Post-release backup | 15:26:26–15:26:35 | `backup.sh` 18/18 PASS into `backups/m10-20261206-1/post` (13,449,937 bytes; fingerprint `98a23eb4…` = live; `MANIFEST.json` SHA-256 `4c72e0f6…`) |
| s4. Commit binding | 15:27:22–15:27:33 | The staged tree `644d5fc7…` (81 paths: 52 changed, 29 added; nothing else left in the working tree) exported with `git archive`; 428 files put back in this checkout's line endings, no other difference; 14 of 14 build steps cached; of 295 `/app` files 294 byte-equal, the endpoints manifest equal apart from its `Last-Modified` values; the temporary image removed (`run/s4-binding.txt`). Only this record changed afterwards (documentation, which the Dockerfile does not copy) |

No gate failed and `rollback.sh live` was not run. After the release, live runs `religiontexts-api:local` =
`religiontexts-api:m10-20261206` = `sha256:dbc3a911…310f` on the database `religiontexts` with 16 migrations.

The commit and the push are recorded in the run's report (`data/verification/20261206-001/task001/report.md`,
gitignored), not here, because a commit cannot contain its own hash.

**Limits of the checks.** Narrow screens are emulated in desktop Chrome; accessibility was checked with automated tools
(axe), with no screen-reader test; languages without stemming (Ukrainian, Pali, Ancient Greek) match whole word forms;
transcriptions are searched in the first hand's stored text. These are the limits recorded in D-119.

## Appendix A. Revision history

| Date, run | Change |
|---|---|
| 2026-12-06, 20261206-001 task 001 | Written and executed on live under D-120 (§6) |
