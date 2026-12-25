# Test report 1: 0001-religious-texts

Result: no defect. OC-1 to OC-9 pass. OC-10 to OC-12 are for the Architect, AC-15 is for the user.

Code under test: `db4a49d`; baseline: `88a9500`. Changed test files of this round: none (the plan asks for no new permanent test, so there is also none to show failing).
Images: baseline `sha256:9566507c5cdc…`, new `sha256:6a516f4033c4…`. All data invented. Scripts and output: `data/verification/0001-religious-texts/checks/tester` (git-ignored).

## Coverage

| AC | Method | Check | Result |
|---|---|---|---|
| AC-1 | test | OC-1: both suites in both clones, full run in the repository | pass |
| AC-2 | one-off | OC-2 | pass |
| AC-3 | one-off | OC-3 | pass |
| AC-4 | one-off | OC-4 | pass |
| AC-5 | one-off | OC-5 | pass |
| AC-6 | one-off | OC-5 | pass |
| AC-7 | one-off | OC-5 | pass |
| AC-8 | one-off | OC-6 | pass |
| AC-9 | one-off, browser | OC-10 | for the Architect |
| AC-10 | one-off, browser | OC-11 | for the Architect |
| AC-11 | one-off | OC-7 | pass |
| AC-12 | one-off | OC-8 | pass |
| AC-13 | one-off | OC-9 | pass |
| AC-14 | one-off | OC-12 | for the Architect |
| AC-15 | manual | see below | for the user |

## Full test run
At `db4a49d`, no changed test files: `dotnet test --solution ReligiousTexts.sln`, exit code 0.

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| ReligiousTexts.UnitTests | 64 | 0 | 0 |
| ReligiousTexts.IntegrationTests | 16 | 0 | 0 |

## Evidence

**OC-1** (`oc1-build.sh`, `oc1-tests.sh`, `oc1-names.sh`)
- `dotnet build <solution> --no-incremental`: 0 warnings, 0 errors in both clones.
- 64 unit and 16 integration tests passed in each clone, none skipped. After mapping the name, namespaces, classes, methods and display names are equal.
- The solution has exactly the seven projects at the new paths. After mapping the name it equals the old one, project ids included.
- Deviation from the plan: no TRX report, because the test projects have no TRX extension. The JSON discovery list and the detailed run output were compared instead.

**OC-2** (`oc2.sh`, run with `pwsh`)

| Copy | Exit | Message |
|---|---|---|
| Result | 0 | none |
| Without Web | 1 | `ReligiousTexts.Web: required project is missing` |
| Domain references Application | 1 | `ReligiousTexts.Domain: unexpected reference to ReligiousTexts.Application` |
| Package in Domain | 1 | `ReligiousTexts.Domain: must have no packages, found Fixture.Package` |

**OC-3** (`oc3.sh`, `dotnet-ef` 10.0.16 in both clones, startup project Api)
- Byte-identical in both clones: from empty `e4f7c8f8…5ce0`, from M10 `a5336854…adcb`, back to M10 `9bbb9934…6ad5`.
- The same 17 migration ids in the same order. `has-pending-model-changes`: no changes, exit 0.

**OC-4** (`oc4.sh`)
- Empty database: `migrate` exit 0, 17 migrations, the last is `20261224092632_UnifiedAnalysisSchemas`.
- M10 database (made by the baseline build, invented rows): `migrate` exit 0. The first 16 history rows are unchanged. Of the 54 tables in `public`, only the history table has another fingerprint, by the one new row.
- A second `migrate` exits 0 in both; history and fingerprint of `public` stay the same.
- In both databases the change of the published segment `A.1.1` is refused ("its content is immutable") and its text is unchanged. A change of a work title works. The invented rows of the empty database were added after its migration.

**OC-5** (`oc5-compare.js`, `oc5-rest.js`; own script, the implementer's was not used)
- AC-5: 625 baseline files, 627 in the result, 623 equal to my replacement. The other files:
  - `docs/UI_UX_GUIDELINES.md` line 329: two spaces fewer, so that the frame of the drawing stays aligned;
  - this feature's `state.md` (changed), `plan.md` and `reports/implement-1.md` (new).
- AC-5, names that stay: the number of lines with `religiontexts` is the same in every file outside this feature's folder.
- AC-6: file sets and blobs are equal for `Curation/` (19), demonstration samples (4) and fonts (6) in `wwwroot/`, `docs/demo-samples/` (24), `docs/history/` (43), `docs/research/` (15). In the fresh clone, samples and fonts have the same SHA-256 as in the baseline and equal their blobs.
- AC-7: no file or folder name has the old name. Outside this feature's folder it is left only here:

| Where | Files | Occurrences |
|---|---|---|
| `docs/history/` | 36 | 250 |
| `docs/research/` | 3 | 11 |
| `docs/demo-samples/` | 5 | 10 |
| Curated records | 4 | 8 |
| `docs/DECISIONS.md` | 1 | 10 |
| Accepted ADRs 0001 and 0003 | 2 | 2 |
| Comment in the migration `UnifiedAnalysisSchemas` | 1 | 1 |
| Folder path and repository address: `README.md`, `OPEN_QUESTIONS.md`, `REQUIREMENTS.md`, `TECHNICAL_CONSTRAINTS.md`, `config.example` | 5 | 9 |

- AC-7, named paths: 221 path references in 91 scripts, rules, project files and instructions exist. Three are not tracked paths: `backend/.env` and `.claude/settings.local.json` are ignored on purpose, and `backend/README` in a comment of `scripts/smoke.ps1` means `backend/README.md`. All 18 patterns in the rules match at least one file.

**OC-6** (`oc6.sh`)
- Docker reports `healthy` after about 5 s; `/health/live` and `/health/ready` answer 200.
- `help`, `probe`, `migrate` and `jobs status` exit 0; `probe` of a closed port exits 1. `help` prints the same as the baseline.
- `religiontexts-api:local` is `sha256:dbc3a911…310f` before and after.

**OC-7** (`oc7.sh`, `oc7/Program.cs`; calls the lock class of both real builds and reads `pg_locks`)
- `search-data`: -1888596529231273089 in both; `catalogue`: -681478959834708144 in both.
- While the baseline build holds `search-data`, the new build is refused this lock; after the release it gets it.

**OC-8** (`oc8.sh`, `oc8.js`; both containers started by image id, each on its own copy of one database)
- 69 requests, most in the default language, uk and ru: status, content type and body are equal in all.
- Not empty where data exists: 12 full-text hits, 6 phrase hits, reader segments, similar passages `Analyzed`. Empty as expected: bibliography, character counts and the case-sensitive search for `placeholder`.
- Unknown keys: 404 with a `traceId` on both sides; only its value was left out of the comparison.
- For information: the title in `/openapi/v1.json` is now `ReligiousTexts.Api | v1`, from the assembly name.

**OC-9** (`oc9.sh`; baseline backup of a database that was restored once before)
- The renamed scripts verify it (16 of 16) and restore it (8 of 8), exit 0.
- One byte changed in the stored file of a copy: `verify-backup.sh` ends with FAIL, exit 1, and names `artifact store/fixture/none` and `stored source file fixture/none`. `restore.sh` into a new, empty target ends with FAIL, exit 1; the target stays empty.
- Backup by the renamed scripts: 10 of 10; `religiontexts-backup`, format version 2, as in the baseline. The baseline script verifies it, the renamed one restores it.
- `selftest.sh`: 28 of 28, exit 0.

## Open findings from earlier rounds
None; this is round 1.

## New defects
None.

## Environment problems
None that blocks a criterion.

## For the Architect
- OC-10 (AC-9), OC-11 (AC-10), OC-12 (AC-14).

## Manual checks for the user

| AC | Steps | Expected |
|---|---|---|
| AC-15 | Look at the wordmark and the *About* text on the home page in en, uk and ru, on three screenshots or at an own address of the new image | the name looks right |

## Cleanup
Containers `rt0001-t-run`, `rt0001-t-base`, `rt0001-t-new` and the nine databases `t_*` are removed. `rt0001-pg`, `rt0001-net` and the images are left, as asked.

## Checks by the Architect
Image `rt0001-new:db4a49d`, own container, network and port, invented data. Scripts and output: `data/verification/0001-religious-texts/checks` (git-ignored). Headless Chrome with a new profile per run.

| Check | AC | Steps | Observed | Result |
|---|---|---|---|---|
| OC-10 pages | AC-9 | Home, tradition, library, collection, reader, search with hits, witness, settings, the seven former demonstration addresses and an unknown address, in en, uk and ru, light and dark; every page is a full load | 102 of 102: expected content, `Religious Texts` in title, wordmark and accessible name, no old name in text or attributes, no console error; the demonstration addresses show the not-found page | pass |
| OC-10 header | AC-9 | Three languages at 320, 360, 768, 959, 960, 1280 and 1440 px, search closed and open | No overlap and no sideways scrolling; the wordmark is hidden while the search is open below 960 px. At 320 px the header ends at 318.6 px, as the spec says. See TD-1 | pass, with TD-1 |
| OC-11 | AC-10 | One profile, one address: baseline build with uk, dark, texts in ru, size 24; then the new build; then the language changed to ru in the header menu | All four values in effect, the saved reader address opens the same passage; after the change the page reloads in ru at the same passage, focus on the language control, other values unchanged, no console error | pass |
| OC-12 | AC-14 | Read-only record of the site before and after | See the final record in `state.md` | after the review |

**TD-1, minor, AC-9.** In a desktop window 320 to 328 px wide the 10 px scrollbar covers up to 9 px of the empty right edge of the theme button. Its icon stays whole (it ends at 306.6 of 310 px), and phones have no such scrollbar. The baseline has 5.6 px left there; the new wordmark is 14 px wider. The owner decides (spec, assumptions).

Seen, not part of this feature: at 320 px the Russian skip link shows its lower edge above the header; the baseline does the same.

### Corrections after review 1
- **OC-10 header, RV-1, RV-2:** the check was red, not passed. It ended with three FAIL lines (en, uk and ru at 320 px, "app bar scrolls 319>310"); I judged them by hand as TD-1 and did not look at the focus ring. With keyboard focus the ring of the theme button is cut at 320 px, so **AC-9 is not met at 320 px**. Output: `checks/ui-header-new.txt`, `checks/w320.txt`, `checks/ring.txt`.
- **Trial of a fix,** in the browser only, nothing in the repository: `.rt-wordmark { font-size: 1.125rem }` below 336 px. 30 of 30 measurements pass (three languages, five widths, desktop and phone); the ring ends at 309.6 of 310 px. From 336 px nothing changes.
- **OC-11, RV-3:** the first run wrote the values into the browser storage directly. Repeated with a new profile: all four values chosen through the language menu and the Settings page of the baseline build, then the new build at the same address. Same result, pass. Output: `checks/ui-ac10-controls.txt`.
