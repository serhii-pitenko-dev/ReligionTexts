# Releases and the running site

What runs, how to get the previous version back, and what limits are known. Accepted, merged and released are three different facts (D-145): the owner's yes to a merge accepts a feature, a release needs the owner's own approval.

**Checked read-only on 2026-12-24** against Docker, the databases and Git. Whoever changes the running site updates this file in the same task.

## 1. What runs now

| Item | Value |
|---|---|
| Site | <http://127.0.0.1:8080>, loopback only, Compose project `religiontexts` |
| Version | M10, search |
| Accepted | 2026-12-06, [D-119](DECISIONS.md#d-119) |
| Committed | `1161106`, tag `m10-released`, 2026-12-06 |
| Released | 2026-12-06, 15:07 UTC, [D-120](DECISIONS.md#d-120) |
| Image | `religiontexts-api:local` = `religiontexts-api:m10-20261206` = `sha256:dbc3a911fdd164d41a53a1bb0ef8350189fc192278d7ae24beb7bf880fc2310f` |
| Containers | `religiontexts-api-1`, `religiontexts-postgres-1` (`postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6`) |
| Database | `religiontexts`, 39 MB, 16 migrations, last `20261127102340_FullTextSearch`, in the volume `religiontexts_pgdata` |
| Fingerprint of the database | `98a23eb44c7dc2fad47b743f0da038d1f75cfc959f6175c3b40e9a901b22ab67`, the same as right after the release |
| Source files | `data/source-files-m08-20261122`, mounted read-only, set by `SOURCE_FILES_DIR` in `backend/.env` |

**In `main` but not released:** the similar passages of M11 and the unified analysis schemas of M12.1 (feature 0003; not accepted), and the security updates to 10.0.16. The running image still has the older packages, among them the ones named in [GHSA-g27p-qf6j-c96c](https://github.com/advisories/GHSA-g27p-qf6j-c96c) and [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53).

**A separate stand** shows M11 for review: <http://127.0.0.1:18730>, container `rt20261208-m11-api-1`, image `rt20261208-m11-api:c7`, with its own database and the analysis database `rt-m11-analysis-db-1`. It is not the site.

## 2. Going back to M09

Kept for it, all present on 2026-12-24:

| Asset | Value |
|---|---|
| Image | `religiontexts-api:rollback-m09-20261206` = `religiontexts-api:m09-20261126` = `sha256:bd1c6013b5772b3e5d8349c4b82c6afea056909f0c0045bd139080ff59e02ada` |
| Database copy | `religiontexts_m09_20261206` in the same server, 25 MB, 14 migrations, fingerprint `ae92aec1068a9e9be3634279b64b03bdb0d36e88999f6e1816802ce51d556190`, the same as before the release |
| Backup before the release | `backups/m10-20261206-1/pre` |
| Backup after the release | `backups/m10-20261206-1/post` |
| Script | `data/verification/20261206-001/task001/rollback.sh` |

**What is lost:** only what M10 added: search data, reference names of works and the nine permissions for the local index. They stay in the renamed database. The database has not changed since the release.

**Only on the owner's word.** The script was rehearsed on a stand in about 10 seconds; it was never run on the site. From the repository root in Git Bash:

```bash
bash data/verification/20261206-001/task001/rollback.sh live
```

It does the following, and the steps can be done by hand in this order:

1. Check that the rollback tag names M09. Stop only `api`. Check that no session is left on either database.
2. Check the fingerprint of `religiontexts_m09_20261206`. If it differs, stop and use the backup (§3).
3. Rename `religiontexts` to `religiontexts_m10_attempt_20261206`, then `religiontexts_m09_20261206` to `religiontexts`. Nothing is dropped.
4. Check the fingerprint and the 14 migrations.
5. Tag the M09 image as `religiontexts-api:local`. In `backend/`: `docker compose up -d --no-deps --no-build --pull never --force-recreate --wait api`.
6. Check that the container runs the M09 image by id, that `/health/ready` answers 200 and that every API read equals the capture taken before the release.

Full record: [M10_RELEASE_RUNBOOK §4](history/M10_RELEASE_RUNBOOK.md#4-rollback). The text of the tag `m10-released` names this file by its path at that commit.

## 3. If the database is damaged

1. `scripts/backup/verify-backup.sh <backup folder>` checks the backup.
2. `scripts/backup/restore.sh --target <target file> <backup folder>` restores into a **new, empty** database. It never overwrites one.
3. `scripts/backup/verify-restore.sh --target <target file> <backup folder> <output folder>` compares the result.
4. **Stop here and ask the owner.** There is no tried procedure for switching the site to a restored database. Section 2 is not one: it brings back the kept copy `religiontexts_m09_20261206`, not the restored database. Keep the restored database and its store folder.

What belongs together for the decision:

| Backup | Image | Migrations |
|---|---|---|
| `pre` | M09, `religiontexts-api:m09-20261126` | 14 |
| `post` | M10, `religiontexts-api:m10-20261206` | 16 |

The restore of `pre` was checked on an isolated stand (33 of 33 checks). `post` was restored in isolation on 2026-12-24 with `restore.sh`: 7 checks passed, 1 failed, for the harmless reason below. `verify-restore.sh` was not run on it.

### Known failure message for `post`

**A restore of `post` ends with FAIL although the data are complete.** After a restore PostgreSQL prints one check constraint (`ck_work_reference_name_value`) with one pair of parentheses fewer, with the same meaning. The scripts compare the text. Expected failures:

- `restore.sh`: only "the restored database's fingerprint equals the backup's";
- `verify-restore.sh` (from its code, not tried): only "the database fingerprint equals the backup's" and "the fingerprint is unchanged after the validations".

**Check that it is this case.** Compare the backup's `db/fingerprint-before-dump.txt` with the restored one: `restore-work/fingerprint-restored.txt` next to the new store folder, and for `verify-restore.sh` both `fingerprint.txt` and `fingerprint-after-validate.txt` in its output folder. `diff --strip-trailing-cr` must show exactly this one line:

```
< schema|constraints|656|4a7cca62808f616946e74903c84df0c9
> schema|constraints|656|44fd1c77e1e8fba4c34236d69d502d5d
```

The other lines hold the row count and a hash of the content of every table, so their equality shows that the data are complete. The pair of hashes explains only the constraint line. The fingerprint does not say whether the protective triggers are switched on, so check that too; this query on the restored database must return no row:

```sql
SELECT tgrelid::regclass, tgname, tgenabled FROM pg_trigger WHERE NOT tgisinternal AND tgenabled <> 'O';
```

 **Anything else is a real failure:** another line, a missing line, another hash, an error message of `psql`, a switched-off trigger, or another failed check. Then stop and keep the restored database for analysis. `restore.sh` stops before a repeat, because the database is no longer empty. The repair of the scripts is feature 0011 in [specs/queue.md](../specs/queue.md).

**There is no copy outside this computer.** All backups lie on the same disk as the site, so a loss of the disk loses everything that is not in Git ([OQ-49](OPEN_QUESTIONS.md#oq-49--host-storage-locations-for-source-files-and-backups)).

**Never:** `docker compose down -v`, `prune`, `build` or `up` without `--no-deps` on the site, dropping a database, deleting a kept image, a backup or a stored source file.

## 4. History

| Version | Accepted | Released | Commit | Image | Record |
|---|---|---|---|---|---|
| M10 search | 2026-12-06, D-119 | 2026-12-06, D-120 | `1161106` | `m10-20261206` | [runbook](history/M10_RELEASE_RUNBOOK.md) |
| M09 multilingual library | 2026-11-26, D-115 | 2026-11-26, D-116 | `9a8a8cb` | `m09-20261126` | [runbook](history/M09_RELEASE_RUNBOOK.md) |
| M08 import and first corpus | 2026-11-22, D-113 | 2026-11-22, D-114 | `3aec313` | `m08-20261122`, not on this computer | [runbook](history/M08_ROLLOUT_RUNBOOK.md) |
| M07 database foundation | 2026-11-15, D-104 | 2026-11-15, D-105 | `7bc6e2b` | `m07def-20261115`, not on this computer | [runbook](history/M07DEF_ROLLOUT_RUNBOOK.md) |
| M06 bootstrap | 2026-11-09 | 2026-11-09 | `59bd98b` | `m06-20261109`, not on this computer | [report](history/M06_ACCEPTANCE_REPORT.md) |

Two older records promise things that are gone: the image `religiontexts-api:rollback-m08-20261126`, which the M09 and M10 runbooks call kept, is not in Docker, and neither are the M06 to M08 images. A way back beyond M09 would need a build from Git. The database `religiontexts_m07_20261122` and the backups `m08-20261122-1` and `m09-20261126-1` still exist. M05 was accepted on 2026-11-05 as a prototype and was never a release of its own.

Earlier steps, checks and times: [STATUS §2](history/STATUS.md#2-repository-and-application-as-last-recorded).

## 5. Known limits of the interface

From the acceptance of M05, still in force. Details: [M05_ACCEPTANCE_REPORT §5 and §6](history/M05_ACCEPTANCE_REPORT.md#5-scope-questions-as-accepted-by-the-review-of-task-052).

| Limit | State |
|---|---|
| Screen readers | Not tested. Excluded by the owner on 2026-11-01 |
| Platforms | Checked only in Chrome on Windows 11, with emulated phone widths. No real device, no other browser |
| Scripts | Devanagari with its fallback font and numerals inside right-to-left text are not verified; [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text) is not complete |
| Script samples | Each sample shows only itself: the Hebrew one has no cantillation, the Greek one no corrector's hand |
| Demonstration pages | Parallels, fragment markings and the one-entry timeline are labelled demonstrations. Real witnesses came with M08 |
| Accessibility notes | axe `region` on MudBlazor popovers and the unnamed popup list of selects: accepted as advisory |
| Title of a dataset | Marked as of unknown language, not tagged per part ([L10N-12](REQUIREMENTS.md#l10n-12--bcp-47-language-tags)) |
| Evidence of M05 | Browser matrices, contrast and the final smoke are Claude's own evidence, reviewed by samples and not repeated in full |

## 6. Open follow-ups

Rows of the old status page that are still open. Closed there: editorial introductions (D-104, D-105), tradition mapping, unused resource keys, the choices without a D-ID except the M04A order change ([DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)).

| Follow-up | Needed by |
|---|---|
| Terminology in Ukrainian and Russian is provisional ([OQ-39](OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology)) | the owner's or a specialist's review |
| Transfer of the M11 results | feature 0003 |
| Release of the security updates | the next release |
| Workarounds for MudBlazor 9.11 ([frontend/README](../frontend/README.md#known-gaps)) | the next MudBlazor update; feature 0009 checks the version |
| Defaults for OQ-21 to OQ-24, delegated and not confirmed ([DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions)) | the owner's confirmation |
| Devanagari and right-to-left numerals | the first content that uses them |
| Storage places and database roles ([OQ-49](OPEN_QUESTIONS.md#oq-49--host-storage-locations-for-source-files-and-backups), [OQ-50](OPEN_QUESTIONS.md#oq-50--migration-execution-in-local-development-database-roles)); cleaning up old verification resources; isolation and JSON parsing of `scripts/smoke.ps1` | the next release; the owner for the clean-up; feature 0002 for the script |

**Sign-off not recorded:** the owner's approval of the M03 recommendations (R-23, R-24, R-25, R-27, R-30 to R-39) and the completion of M04. The roadmap marks M03 complete and its own criterion 4 pending (map rows M03-4 and M04-1). Only the owner can close this.
