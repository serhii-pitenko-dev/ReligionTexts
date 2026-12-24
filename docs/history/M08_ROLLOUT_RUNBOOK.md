# M08: local rollout and rollback runbook (executed on live on 2026-11-22)

**Prepared:** 2026-11-21 by the worker (Claude Code), Bridge run 20261120-004, task 001 ([D-112](DECISIONS.md#d-112)).
**Revised:** 2026-11-21, Bridge run 20261121-001, task 001, after Codex REVIEW-001: the release packages are pinned by
their verified hashes and nothing is acquired again from the (mutable) source URLs; the candidate is build 3. What changed
is listed in [Appendix A](#appendix-a-revision-history).
**Revised:** 2026-11-22, Bridge run 20261122-001, task 001, after the owner's acceptance of M08
([D-113](DECISIONS.md#d-113)):
- every step and both recoveries were rehearsed end to end on disposable isolated objects (§3.1);
- two refinements came from the rehearsal: `--pull never` and `RESTORE_WORK_DIR`;
- the rehearsed blocks (`data/verification/20261122-001/s3-rehearsal.sh`, one phase per step) are the model for the
  frozen live blocks; the live values and the commands are listed in `data/verification/20261122-001/release-ready-ru.md`.

**Status: executed on live on 2026-11-22 (Bridge run 20261122-002, task 001), under the owner's instruction
[D-114](DECISIONS.md#d-114). Every gate passed; no rollback was needed. The record is §8.**
- M08 was accepted on 2026-11-22 ([D-113](DECISIONS.md#d-113)). D-114 then instructed the release, the commit and the
  push.
- Codex reviewed the rehearsal record (§3.1) and the plan before the live run. The executed blocks were frozen by
  SHA-256 and compared with the rehearsed ones before execution (§8).
- *Until 2026-11-22, 13:16Z this section read: "rehearsed in isolation on 2026-11-22. It has never been run against the
  live stack", and the rollout needed a separate authorization that did not exist yet. The earlier text is kept in
  `data/verification/20261122-002/checks/docs-before/` (gitignored).*

**What the rollout does.** It promotes the verified M08 release to the local stack (`religiontexts`) without rebuilding,
downloading or importing anything:
1. pin the candidate image by its ID (build 3);
2. keep the M07 database and store exactly as they are: the database is only renamed, the store folder is not touched;
3. restore the verified release package `m08-final` into a new, empty `religiontexts` database and a new store folder,
   with `scripts/backup/restore.sh` (version 1);
4. point the store setting at the new folder and recreate only `api`.

No `migrate`, `acquire`, `import`, `batch` or `record` command runs against live, and the rollout uses no network. The
PostgreSQL container and volume are not recreated or restarted.

**Why not acquire on live.** `acquire` downloads from URLs whose packages upstream republishes (eBible: `engwebp` on 17
and 19 Nov 2026, `russyn` on 30 Oct). New bytes are recorded as a new dataset version and stored before any check can
stop them, so a hash gate after the download comes too late. The package holds exactly the bytes that were verified.

## 1. Inputs

| Item | Value (2026-11-21) |
|---|---|
| **Live now (M07)** | API image `sha256:e24436477964d94124f0c984483162eaa3ab4496e3d44f941a948bc20a9b098b` (tags `local`, `m07def-20261115`); container `religiontexts-api-1`. 8 migrations, the last `20261115114934_PublicationDateClaims`. One dataset (`ebible-russyn`, package `32b2f254…`, 1 733 575 B) and one text version (`synodal-john`, digest `5d684d72…`). Store: `data/source-files` (`SOURCE_FILES_DIR` is not set in `backend/.env`, so the Compose default applies). |
| **Live fingerprint gate (G-LIVE)** | `scripts/backup/fingerprint.sql` on live must equal `data/verification/20261120-004/run/s1/fp-live.txt`: the read-only dump that the release package was upgraded from. Equal at 20:24Z, 22:56Z, 12:45Z (after a reboot) and 13:38Z and 13:50Z on 2026-11-21 (run 20261121-001), and at 12:05Z, 12:15Z and 12:23Z on 2026-11-22 (run 20261122-001), after two Docker Desktop restarts in which live PostgreSQL recovered from an unclean stop. **If it differs, live has changed since the dump; restoring the package would drop that change. Stop: a new package is needed.** |
| **PostgreSQL** | `postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6`, server 18.6, container `religiontexts-postgres-1`, volume `religiontexts_pgdata`. Never restarted or recreated by this runbook. |
| **Candidate image (build 3)** | `religiontexts-api:verify-m08h3-20261121`, ID `sha256:2b0f4abfbd6830ff7e23ad4d0e00b2182494049ebe4bf38911cee47cc1200fc2`. Built 2026-11-21T13:46Z from the uncommitted working tree on `7bc6e2b` (M07). It differs from build 2 only in the witness read contracts (REVIEW-001 finding 2); the schema, curated files and migrations are build 2's. |
| **Superseded candidates** | Build 2 `verify-m08h2-20261120` (`sha256:1d137a7a…`): its witness API returns the registration-time identity text unlabelled, next to holdings and dates that contradict it. Build 1 `verify-m08h-20261120` (`sha256:c9eb405d…`): its `/api/witnesses` lists no transcriptions. Never deploy either. |
| **Release package (pinned)** | `data/verification/20261120-004/backup/m08-final` (gitignored; never modified). `MANIFEST.json` SHA-256 `f95200758aa5472c466225f22d8050fefc834ff364446be49f6af73d1c403b37`; 19 artefacts, 12 647 360 B. It is the `backup.sh` backup (18/18) of database `f_neg`, which is the live M07 dump upgraded on build 2 by the in-place steps of this runbook's first version. The database has 14 migrations, the last `20261120201210_WitnessRecordsAndRestatements`, which is also build 3's last. |
| **Package history** | Run 004: restored into an empty database by `restore.sh` (8/8, 9 s); `verify-restore.sh` 33/33. Run 20261121-001, with build 3: `import validate` 12/12 `sameAsPublished`, witness records, unchanged fingerprint and release facts; `verify-backup.sh` with dump check and `--exact-store` 33/33 (`data/verification/20261121-001/run/s5-package.txt`). Its 12 versions equal the preview `f_up` in key, profile, digest and source files (`run/s4b-validate.txt`). Run 20261122-001, with build 3 (the rehearsal, §3.1): `restore.sh` 8/8 in 11 s into a new empty database; `verify-restore.sh` 32/32; content of the 12 versions (digests, sources, rights) equal to the package's and to the accepted preview's; the backup after has the package's fingerprint. Its file set and hashes checked order-independently (`scripts/backup/tree-check.js`, moved into the repository on 2026-11-22 from `data/verification/20261122-001/checks/`). Run 20261122-002: restored on live, §8 |
| **Backup scripts** | `scripts/backup/` version 1. REVIEW-001 finding 1 is fixed: `selftest.sh` now quotes the paths it generates, and the full self-test passes 28/28 also on a path with spaces and shell characters. `backup.sh`, `verify-backup.sh`, `restore.sh` and `verify-restore.sh` are unchanged (SHA-256 in `data/verification/20261121-001/checks/selftest/backup-scripts-changed.txt`). **They do not support the M07 schema:** `release-facts.sql` reads M08 tables. The pre-rollout backup of M07 therefore uses the manual procedure (step 1). |

**Pinned source packages** (inside the release package, under `store/`; the list with URLs and retrieval times is
`data/verification/20261121-001/run/s5-package/release-source-packages.json`):

| Package | SHA-256 | Bytes | Text versions |
|---|---|---|---|
| `russyn_usfx.zip` | `32b2f25461bba5d45ac333bc4140009d762f1a04191e1ed3eb5de5a1a463baa6` | 1 733 575 | `synodal-john`, `-luke`, `-mark`, `-matthew` |
| `engwebp_usfx.zip` | `5f761862c193fe78770348497a724e2b7bfe59168c328e5f38604b4213494626` | 3 316 001 | `engwebp-john` |
| `ukr1871_usfx.zip` | `638572215e8410f32df85d3c814dccac84525ea71dd23f142b08c9606ff44cad` | 1 818 137 | `ukr1871-john` |
| `s0502m.mul.xml` | `17bd8e40331d5a90384459f4c00f4f93c6df84c565f9a276f28c117f6f1f94e8` | 252 782 | `vri-dhammapada` |
| `pg2017.txt` | `f2d09ebf28af0bf87ae7be7635d485b142e6526cb2cc164ba01c74586ff547bb` | 88 619 | `muller-dhammapada` |
| `P66.txt` | `d01396091a5eb54ee6d89ccf31582d94f96388081ccd734ef9752951a49ed9f7` | 169 178 | `cntr-p66-john` |
| `01.txt` | `5d558b284e38c4f896f2d2198c1831066490a61e1e997287a8701aa208ae6c5a` | 1 595 386 | `cntr-01-john` |
| `03.txt` | `1c429a30439f1aab096d85eaf94eb82d05947c66f1fdf01fabcf9f5ad2c31829` | 1 404 585 | `cntr-03-john` |
| `05.txt` | `f9608c49058a2e5afa141aa8ebb35844a5d9869c126c51a7b431a39cd131d9ba` | 848 926 | `cntr-05-john` |

`russyn_usfx.zip` is live's own version 1, not the 30 Oct republication (Р3). `engwebp_usfx.zip` is the **19 Nov
republication**: in John, 35 verses differ from the earlier verified package only in Strong's `w s=` markup, and the
visible text of all 879 verses is identical. **Releasing this package is the owner's decision** (§5).

**Promote, do not rebuild.** No image is built during the rollout. Every gate checks image IDs, not tags.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m07def-<date>` | M07 `sha256:e2443647…` | **New**. If it exists it must already be M07; never re-pointed |
| `religiontexts-api:m08-<date>` | build 3 `sha256:2b0f4abf…` | **New** release tag |
| `religiontexts-api:local` | M07 → build 3 | Moved in step 3; moved back only by recovery |

## 2. Expected live changes

| | Migrations | Datasets / store files | Text versions / published revisions | Segments / attestations | References | Witness holdings / date claims | Authorizations approved / superseded |
|---|---|---|---|---|---|---|---|
| Before: `religiontexts` (M07) | 8 | 1 / 1 | 1 / 1 | 879 / 0 | 5 | — | 2 / 0 |
| After: `religiontexts` = the restored package | 14 | 9 / 9 | 12 / 12 | 9 681 / 3 516 | 9 | 12 / 6 | 18 / 1 |

- The M07 database becomes `religiontexts_m07_<date>`. Its content is unchanged (G-LIVE is checked on it after the rename).
  The M07 store `data/source-files` is not touched.
- New store folder `data/source-files-m08-<date>` with the 9 pinned files. `SOURCE_FILES_DIR` in `backend/.env` points to it.
- **`synodal-john` is unchanged:** the same package `32b2f254…` and digest `5d684d72…`.
- **The other 11 digests** are `8870db04…` (Luke), `5ec504ee…` (Mark), `4d455341…` (Matthew), `927e5c4a…` (engwebp John),
  `e5b5ded9…` (ukr1871 John), `92d025c6…` (VRI), `5bb25fca…` (Müller), `afbf2421…` (P66), `cf552a40…` (01), `b0b4bbc6…` (03)
  and `253e58f8…` (05).
- **The restored database holds the history of its verified upgrade:**
  - the eight acquisitions of 2026-11-20 with their URLs and times (`russyn` keeps its October record);
  - the import jobs and the release `m08-release-candidate`;
  - the `russyn` PrivateReading restatement (D-106: the 2026-10-26 authorization becomes `superseded`; every verdict
    outcome stays the same).

  These records truly describe how the restored bytes were obtained. The upgrade kept every M07 column's content (run 004,
  `checks/m07-columns-content.sql`).
- Identifiers and times differ from the preview `f_up`; the content is the same.

## 3. Steps

Conventions as in the earlier runbooks:
- Git Bash from the repository root, with `MSYS_NO_PATHCONV=1` and the native `curl -o NUL`.
- One subshell per block with `set -euC -o pipefail`, and a marker file per passed block.
- `dc` means `(cd backend && docker compose …)` with the live `.env`.
- Every `dc up` and `dc run` carries `--pull never`: nothing is downloaded, and a missing image stops the step instead of
  being pulled (rehearsal refinement, 2026-11-22).
- Attempts go in new folders `backups/m08-<date>-<n>/`. `restore.sh` gets `RESTORE_WORK_DIR=backups/m08-<date>-<n>/restore-work`.
  Without it, its work files go next to the new store, into `data/restore-work` (rehearsal refinement).
- A failed block is never rerun in the same attempt: read the state first (§4).

**The live target file** (`backups/m08-<date>-<n>/live-target.sh`) is used by `restore.sh` and `verify-restore.sh`. It
sets:
- `PG_CONTAINER=religiontexts-postgres-1`, `PG_DB=religiontexts`;
- `STORE_DIR=<repository>/data/source-files-m08-<date>`, which must not exist before step 6;
- `API_URL=http://127.0.0.1:8080`, `API_CONTAINER=religiontexts-api-1`;
- `rt_cli`, defined as `dc --profile tools run --rm --no-deps --no-TTY --pull never cli "$@" </dev/null`.

The model is run 004's `targets/restore-f_rst.sh`.

| Step | What | Gate | Live change |
|---|---|---|---|
| **0. Pre-flight** (read-only) | Live API and PostgreSQL identity; ready 200; exactly the 8 M07 migrations; **G-LIVE**; capture of every live API read (`/api/text-versions/synodal-john`, `…/reader?division=8` and the smoke routes) for R-SWITCH; build 3 present by ID; package: `sha256sum MANIFEST.json` = §1, `node scripts/backup/tree-check.js <package> <its sha256sum list>` (the exact set of paths and every SHA-256, independent of order and locale), then `bash scripts/backup/verify-backup.sh <package> --exact-store --target <a file setting PG_CONTAINER=religiontexts-postgres-1>` (the dump check reads only the backup) | All equal; `tree-check` and `verify-backup` PASS | None |
| **1. Backup of M07** (read-only; manual) | (a) `fingerprint.sql` on live in a read-only transaction → `pre/fingerprint-before.txt`; (b) `docker exec -e PGOPTIONS='-c default_transaction_read_only=on' religiontexts-postgres-1 pg_dump -Fc -U religiontexts -d religiontexts > pre/database.dump`; (c) the fingerprint again → `pre/fingerprint-after.txt`; (d) copy `data/source-files` to `pre/source-files/` and check every SHA-256 against its file name and the `source_file` rows; (e) `sha256sum` of every file into `pre/SHA256SUMS` | Before = after = G-LIVE; `pg_restore --list` reads the dump; store copy exact. Rehearsed as run 004 s5 | None |
| **2. Rehearsal** (isolated; required if the package, build 3 or the scripts changed after 2026-11-22) | In a new isolated project (own volume, subnet, loopback port): empty database; `restore.sh` of the package into it with a new store; an API on build 3 over them; `verify-restore.sh` | PASS. This is run 004's `f_rst` path, re-validated with build 3 in run 20261121-001; the whole runbook was rehearsed with build 3 on 2026-11-22 (§3.1) | None |
| **3. Tags** | Create the rollback and release tags; move `local` to build 3 | Tag list = expected; the M07 API still runs | Tags only |
| **4. Stop the API** (maintenance window starts) | `dc stop api`; then G-LIVE again; `pg_stat_activity` shows no session on `religiontexts` | `religiontexts-api-1` stopped; fingerprint = G-LIVE; no session | API stopped |
| **5. Rename and create** | In `religiontexts-postgres-1`, connected to `postgres`: `ALTER DATABASE religiontexts RENAME TO religiontexts_m07_<date>;` then `CREATE DATABASE religiontexts;` | `fingerprint.sql` on `religiontexts_m07_<date>` = G-LIVE (whole); the new `religiontexts` has no table | M07 database renamed; empty database created |
| **6. Restore** | `RESTORE_WORK_DIR=backups/m08-<date>-<n>/restore-work bash scripts/backup/restore.sh --target <live-target.sh> <package> --result backups/m08-<date>-<n>/restore.json` | PASS: the package verifies; the target is empty; `pg_restore` in one transaction with `--exit-on-error`; whole fingerprint and release facts = the package's; restored store exact | The M08 database and the new store folder |
| **7. Store setting** | Record the current `SOURCE_FILES_DIR` line of `backend/.env` (absent today); set `SOURCE_FILES_DIR=<repository>/data/source-files-m08-<date>` | `dc --profile tools config` (password redacted before it is shown): `api` and `cli` mount the new folder, `api` read-only; `migrate` mounts no store (corrected 2026-11-22: the earlier text named `migrate` too); the connection string names `religiontexts` | `.env` line |
| **8. Start the API** (window ends) | `dc up -d --no-deps --no-build --pull never --force-recreate --wait api` (the image has a health check; `--wait` waits for healthy) | Running image = build 3 ID; `/health/ready` 200; `__EFMigrationsHistory` (read-only) = the 14 migrations, the last `20261120201210_WitnessRecordsAndRestatements`; no `migrate` is run | API container recreated |
| **9. Verify the restore** | `bash scripts/backup/verify-restore.sh --target <live-target.sh> <package> backups/m08-<date>-<n>/verify-restore --result …` with `SMOKE_PS1=scripts/smoke.ps1`. `REFERENCE_API_URL` is not set: there is no API on the package with build 3 to compare against; step 10 compares with the preview | PASS (run 004: 33/33 on `f_rst`) | None |
| **10. Checks** (read-only) | `scripts/smoke.ps1` (run directly); the API against the preview `f_up` (`scripts/backup/api-compare.js`, then run 004's `checks/api-diff-normalized.js`); `/api/witnesses`: four witnesses with transcriptions, `identityBasis.asOf` = `Registration`, holdings and date claims, `extantCoverage` `NotRecorded`; the 12 versions by content against the package (`data/verification/20261122-001/checks/versions-content.js`); the owner's click-through (`data/verification/20261121-001/checks/owner-walkthrough.js`, 49 steps) | Smoke 66/66; every API difference is an identifier or time. The alignment `digest` differs: it hashes revision IDs (`ReferenceAlignment.cs`); 12/12 versions equal; UI 49/49 | None |
| **11. Backup after** (read-only) | `bash scripts/backup/backup.sh --target <live-target.sh plus API_IMAGE=religiontexts-api:local, COMPOSE_FILE=<repository>/backend/docker-compose.yml> backups/m08-<date>-<n>/post --result …/post.json`; then `verify-backup.sh` | PASS | None |

**Interruption.** The API is stopped from step 4 to step 8. In run 004 the restore of this package took 9 s. In the
rehearsal of 2026-11-22, the window from stop to ready took **24 s**, with the restore taking 11 s. With the gates done
by hand, allow 5 minutes.

### 3.1 Rehearsal record (2026-11-22, Bridge run 20261122-001; isolated, not live)

Every step 0–11, then R-SWITCH and R-DB, was run in order on disposable objects of that run. The live stack was not
stopped, renamed or switched; its fingerprint stayed G-LIVE throughout.

**Stand-ins.** All are prefixed so that the guards of `data/verification/20261122-001/lib.sh` refuse any other name:

| Live | Stand-in |
|---|---|
| `religiontexts` | `r20261122_live` in the PostgreSQL of the `rtm08h-final` stack, holding a restore of the M07 dump `c9c03ea1…` (whole fingerprint = G-LIVE) |
| `backend/.env` | `rehearsal/compose/rehearsal.env` |
| Compose project `religiontexts` | `rt20261122-rehearsal`: only `api` and one-off `cli`, its `postgres` disabled by profile, no volume, port 127.0.0.1:18640 |
| `religiontexts-api:*` | `rt20261122-rehearsal-api:*` |
| `data/source-files` | A copy, checked file by file |

The live `.env` has no `SOURCE_FILES_DIR` line. The stand-in had one from the start, so that the default could never
point at the live store; R-SWITCH restored the recorded line.

| Step | Result |
|---|---|
| 0 | Identity, 8 migrations, G-LIVE, capture of 73 API reads, build 3 by ID, MANIFEST; `verify-backup.sh --exact-store` 33/33 |
| 1 | Fingerprint before = after = G-LIVE; dump 206,740 B read by `pg_restore --list`; store copy exact; SHA256SUMS |
| 3 | Tags by ID as expected; the M07 API kept running |
| 4–5 | Stopped, no session; the renamed database = G-LIVE (whole); the new one empty |
| 6 | `restore.sh` 8/8 in 11 s |
| 7 | `api` and `cli` mount the new folder, `api` read-only; the connection names the new database |
| 8 | Build 3 by ID, ready, 14 migrations, no `migrate`. **Window 24 s** (12:17:08.075–12:17:32.357Z) |
| 9 | `verify-restore.sh` 32/32, including `import validate` 12/12 and smoke 66/66 |
| 10 | Smoke 66/66. API against the preview 18630: 228 of 259 reads byte-equal; the other 31 equal apart from identifiers and times, and the alignment `digest`, which hashes revision IDs. 12/12 versions by content (digests, sources, rights) equal to the package's and the preview's. UI 49/49 (one browser `favicon.ico` 404, as in run 20261121-001) |
| 11 | `backup.sh` 18/18, `verify-backup.sh` 33/33; the fingerprint = the package's |
| R-SWITCH | The M08 database renamed to `…_m08_attempt_…` and kept unchanged; M07 renamed back = G-LIVE; store line and `local` restored; the M07 image ready; **all 73 API reads equal to the step 0 capture** |
| R-DB | `pre/database.dump` into a new empty database: whole fingerprint = `pre/fingerprint-before.txt` = G-LIVE |

Evidence: `data/verification/20261122-001/run/s3-*.txt`, `run/s3/`, `checkpoints.md` C2. The objects are kept: the three
`r20261122_*` databases, the stand-in API on 18640 (M07) and the tags. Nothing was deleted.

**Why the API is stopped.** A database cannot be renamed while sessions use it, and the M07 API must never serve the M08
database. By code reading at `7bc6e2b` (not tested), its enum converter `EnumText.cs` throws on stored values it does
not define, such as `transcription` (TextVersionKind) or `superseded` (UsageAuthorizationStatus).

## 4. Recovery boundaries

**First, read the state** (read-only): which databases exist, with their fingerprints and migration counts; the
`SOURCE_FILES_DIR` line; the running API image; the `local` tag.

| Where it failed | What the state can be | Recovery |
|---|---|---|
| Steps 0–2 | Nothing live changed | Fix the cause; new attempt |
| Step 3 | Only tags changed | Move `local` back to `rollback-m07def-<date>` |
| Step 4 | API stopped, nothing else changed | Move `local` back; `dc up -d --no-deps --no-build --pull never --wait api` |
| Step 5 | Renamed, perhaps with a new empty `religiontexts` | **R-SWITCH** |
| Step 6 | `restore.sh` restores in one transaction: the new database is empty or complete; the new store folder may be partial | **R-SWITCH**. The partial folder is kept for analysis, never reused |
| Steps 7–10 | The M08 database is complete; a check fails | Stop `api`; read the state; fix and resume, or **R-SWITCH** |
| An integrity gate fails (fingerprints, identity, unexplained state) | Data integrity in question | *Contain*: stop only `api`, take snapshots, report |

**R-SWITCH: back to M07.** Only with the owner informed; nothing is dropped or deleted.
1. `dc stop api`. No CLI may be running; `pg_stat_activity` shows no session on either database.
2. Connected to `postgres`:
   - `ALTER DATABASE religiontexts RENAME TO religiontexts_m08_attempt_<date>;` (only if it exists; kept for analysis);
   - `ALTER DATABASE religiontexts_m07_<date> RENAME TO religiontexts;`.
3. `fingerprint.sql` on `religiontexts` = G-LIVE (whole).
4. Restore the recorded `SOURCE_FILES_DIR` line: today the line is absent, so remove it. Move `local` back to
   `rollback-m07def-<date>`. Run `dc up -d --no-deps --no-build --pull never --force-recreate --wait api`.
5. Checks: `/health/ready` 200 on 8080; the API reads `synodal-john` as before (`/api/text-versions/synodal-john` and
   `/api/text-versions/synodal-john/reader?division=8` equal to the step 0 capture); the fingerprint once more.
6. If the renamed M07 database cannot be used, use **R-DB** instead:
   - create a new, empty `religiontexts`;
   - restore `pre/database.dump` by the manual procedure: `sha256sum -c pre/SHA256SUMS`, then
     `pg_restore --exit-on-error --single-transaction --no-owner`;
   - check the whole fingerprint against `pre/fingerprint-before.txt`.

   `restore.sh` v1 cannot do this, because it compares M08 release facts.

*Rehearsed:*
- the restore of this package into an empty database and its verification (run 004);
- its validation with build 3 (run 20261121-001);
- the manual M07 dump and its restore with an equal whole fingerprint (run 004 s5);
- *(2026-11-22, run 20261122-001, on stand-ins, §3.1)* the whole sequence 0–11, the database renames, the switch of the
  store line, R-SWITCH with the M07 image on the renamed-back database (every API read equal to step 0) and R-DB.

*Not rehearsed:* the same commands on the live names, `backend/.env` and port 8080. The stand-ins differ in names only,
and the live store line is absent rather than present (R-SWITCH removes it).

**Never done:** `docker compose down` or `down -v`, `up` without `--no-deps`, `build`, `prune`, deleting a database, a
row or a stored file. After a successful rollout, `religiontexts_m07_<date>` and `data/source-files` stay as they are
until the owner decides.

## 5. Source drift

**The rollout downloads nothing.** It releases the nine packages of §1, as verified. Upstream changes after the
verification do not reach live. A newer package needs a new candidate: an isolated acquisition, a comparison (visible
text, markup, digest), a review and the owner's decision, and then a new package.

Known drift (the run-004 evidence `sources/engwebp-20261119-john-drift.json` shows the method):
- `engwebp`, republished on 17 and 19 Nov 2026. The pinned package is the 19 Nov one. The owner decides:
  - (a) release it as it is; or
  - (b) defer `engwebp-john`. This needs a new package without it, because the package cannot be partly restored.
- `russyn`, republished on 30 Oct. Live's version 1 is kept (Р3).

## 6. After the rollout

- The rollout accepts nothing. M08 acceptance is the owner's decision. *(2026-11-22)* The owner accepted M08
  ([D-113](DECISIONS.md#d-113)) and then instructed its release, commit and push ([D-114](DECISIONS.md#d-114)).
- `religiontexts_m07_20261122`, `data/source-files` and `backups/m08-20261122-1/` stay as they are until the owner
  decides.
- Back up on a schedule, and keep an off-host copy. Neither exists. A local backup on the same disk is not disaster
  recovery.
- Hosting sizing stays deferred.

## 7. Commit, push and portability

*(2026-11-22, run 20261122-002.)* Authorized by [D-114](DECISIONS.md#d-114). The M08 changes are committed on `main` in
the M08 release commit, which also adds this record, and pushed normally to `origin/main`. Before the commit, the source
files of the build 3 image were compared with the working tree; only documentation and verification scripts differ
(§8). Build 3 was not rebuilt. The text below is the state before the commit.

Commit and push need their own authorization. The M08 changes are uncommitted on `main` at `7bc6e2b` (M07), so the HEAD
alone cannot rebuild the candidate. The candidate exists in three exact forms:
- the local image build 3 (by ID; its file list is `data/verification/20261121-001/run/s2-build/app-files-build3.sha256`);
- the working tree (SHA-256 of every changed or new file: `data/verification/20261121-001/checks/worktree-sha256-final.txt`);
- the release package (§1).

To deploy from a commit: commit, rebuild, compare the image's app files with build 3's list, or run step 2 again. No
image export is made.

The proposed commit message is in `data/verification/20261121-001/task001-report.md`. The files a commit would contain,
re-checked on 2026-11-22, are listed in `data/verification/20261122-001/release-ready-ru.md`. Nothing is staged.

## 8. Execution record (2026-11-22, Bridge run 20261122-002)

Authorized by the owner on 2026-11-22 ([D-114](DECISIONS.md#d-114)). Executed by the worker (Claude Code) from frozen
blocks: `data/verification/20261122-002/s3-release.sh` with `lib-release.sh`, each phase run through `run-phase.sh`.
- `run-phase.sh` refuses to start if any of the 20 files listed in `frozen.sha256` changed: the blocks plus every tool
  they call.
- The blocks are the rehearsed phases of §3.1 with the live names. The diff and the inventory of every write were
  checked against this runbook before execution (`run/s1/`).
- Every write is limited to an allow-list:
  - four exact SQL statements, two of them only for R-SWITCH;
  - one `.env` line;
  - three tags;
  - `stop` and `up` of `api` only.

| Step (UTC) | Result |
|---|---|
| **Baseline** 13:13:39–13:13:52 | 23/23. Nothing else running: no `cli` or `migrate`, two idle sessions of the API. Names and folders free. Other stacks healthy 9/9; `f_*` and the 260 preview reads unchanged. HEAD = `origin/main` = `7bc6e2b` |
| **0. Pre-flight** 13:16:46–13:16:52 | M07 by ID, 8 migrations, G-LIVE; 73 API reads captured, **byte-equal to the rehearsal stand-in's capture**; build 3; MANIFEST; `tree-check` 21/21; `verify-backup` 33/33 |
| **1. Backup** 13:16:56–13:16:58 | `backups/m08-20261122-1/pre/database.dump`, 206,736 B; fingerprint before = after = G-LIVE; `pg_restore --list`; store copy = the `source_file` rows; SHA256SUMS |
| **3. Tags** 13:17:07–13:17:08 | `rollback-m07def-20261122` → M07, `m08-20261122` → build 3, `local` → build 3; M07 kept serving |
| **4. Stop** 13:17:08.879 | API stopped; G-LIVE; no session; PostgreSQL not restarted |
| **5. Rename** 13:17:10–13:17:12 | `religiontexts` → `religiontexts_m07_20261122` (= G-LIVE); new empty `religiontexts` |
| **6. Restore** 13:17:12–13:17:20 | `restore.sh` 8/8 in 7 s |
| **7. Store** 13:17:20–13:17:21 | `.env` equal to the baseline; `SOURCE_FILES_DIR=D:/Development/ReligionTexts/data/source-files-m08-20261122` added. `api` and `cli` mount it, `api` read-only; the old store not mounted |
| **8. Start** 13:17:21–13:17:29.085 | Build 3 by ID, ready; 14 migrations, no `migrate`; database `religiontexts`; new store read-only; PostgreSQL the same container and start. **API down 20.2 s** |
| **9. Verify** 13:17:34–13:18:14 | `verify-restore.sh` 32/32 (`import validate` 12/12, smoke 66/66) |
| **10. Checks** 13:18:14–13:20:00 | Smoke 66/66. Against the preview 18630: 228 of 259 reads byte-equal, 31 equal apart from identifiers and times; with digests kept, the only difference is the `digest` of the two alignments (it hashes revision IDs). Witnesses: 4, `asOf` `Registration`, 12 holdings, 6 date claims. 12/12 versions (digests, sources, rights) equal to the package's and the preview's. UI 49/49 (one `favicon.ico` 404 on a JSON page) |
| **11. Backup after** 13:20:19–13:20:32 | `backups/m08-20261122-1/post/`: `backup.sh` 18/18, `verify-backup.sh` 33/33; fingerprint = the package's; `religiontexts_m07_20261122` = G-LIVE |
| **After** 13:20:56 | Other containers and volumes as at the baseline, health 9/9, `f_*` and the preview's 260 reads unchanged, old store unchanged, package unchanged |

**Live now:**
- `religiontexts-api:local` = `m08-20261122` = build 3, `sha256:2b0f4abfbd6830ff7e23ad4d0e00b2182494049ebe4bf38911cee47cc1200fc2`;
- database `religiontexts`: 14 migrations, whole fingerprint = the package's;
- store `data/source-files-m08-20261122` (9 files), read-only in the API.

**Kept for rollback:**
- `religiontexts_m07_20261122` (= G-LIVE);
- `data/source-files`;
- the tag `rollback-m07def-20261122`;
- `backups/m08-20261122-1/pre/` (and `post/`).

R-SWITCH and R-DB were not needed and not run. Details: `data/verification/20261122-002/`.

*Until 2026-11-22 this section read: "Live: none. Not executed. The isolated rehearsal of 2026-11-22 (§3.1) is not a
live execution."*

## Appendix A. Revision history

| Date, run | Change |
|---|---|
| 2026-11-21, 20261120-004 | First version: in-place upgrade of live. Six migrations, the `russyn` restatement, eight acquisitions from the source URLs with a hash gate after each download, batch import and curated records. Candidate build 2. The text is kept verbatim at `data/verification/20261121-001/checks/docs-before/docs_M08_ROLLOUT_RUNBOOK.md` (gitignored) |
| 2026-11-21, 20261121-001 | Codex REVIEW-001: the packages are pinned and nothing is acquired again from mutable URLs. The rollout now restores the verified package of that in-place path, rehearsed on a copy of live (`f_neg` = `f_up` apart from identifiers and times), instead of repeating it on live. Recovery became R-SWITCH (rename back), with R-DB as the second line. The candidate is build 3 (REVIEW-001 finding 2) |
| 2026-11-22, 20261122-001 | After the owner's acceptance (D-113): the whole runbook, R-SWITCH and R-DB rehearsed on stand-ins (§3.1). Added `--pull never` and `RESTORE_WORK_DIR`; step 10 checks the 12 versions by content and runs the 49-step click-through. The text before this revision is kept at `data/verification/20261122-001/checks/docs-before/docs_M08_ROLLOUT_RUNBOOK.md` (gitignored) |
| 2026-11-22, 20261122-002 | Executed on live under D-114 (§8). `tree-check.js` moved into `scripts/backup/` and named in step 0. Status, §6 and §7 updated; the text before is kept at `data/verification/20261122-002/checks/docs-before/docs_M08_ROLLOUT_RUNBOOK.md` (gitignored) |
