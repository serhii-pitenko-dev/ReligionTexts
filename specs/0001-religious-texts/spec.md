---
id: 0001-religious-texts    # <feature>: folder name; dependencies live only in specs/queue.md
status: approved       # draft | approved
approved: 2026-12-25   # date, set by the architect only after the user's explicit approval
---
# Rename to Religious Texts in the code

## Problem
The owner renames the project from ReligionTexts to Religious Texts. The old name stands in 446 tracked files and 422 paths. As long as it does, every new feature adds to it. The feature is also the pilot of the development workflow: it touches many files and must change no behaviour.

## Scope
- In scope: solution, seven projects, namespaces, type names in migration files, Dockerfile, scripts, page titles and UI texts, HTTP user agent, current instructions and documents.
- Out of scope:
  - the folder `D:\Development\ReligionTexts` and the GitHub repository: a separate step with its own approval (phase 3a of the plan);
  - every operational name listed in requirement 4;
  - a release to the running site;
  - the repair of the restore check, which is feature 0011 (owner, 2026-12-24);
  - package updates, refactoring, other wording changes.

## Requirements
1. **Two spellings.** Identifiers, folders, files and the user agent use `ReligiousTexts`. Text that people read uses `Religious Texts`.
2. **Code.** `ReligiousTexts.sln`; the projects `ReligiousTexts.Domain`, `.Application`, `.Infrastructure`, `.Api`, `.Web`, `.UnitTests`, `.IntegrationTests` in folders of the same names under `backend/`, `frontend/` and `tests/`; all namespaces; all paths to them, among them `Dockerfile`, `.gitattributes`, `engineering/check-references.ps1`, `scripts/` and `.claude/rules/`. The project ids in the solution stay.
3. **Visible text.** Page titles, the wordmark and all texts in en, uk and ru show `Religious Texts`, untranslated. The user agent becomes `ReligiousTexts/0.1` with the same rest.
4. **These names stay as they are:**
   - migration ids, and every `Up` and `Down` body;
   - database, role and Compose project `religiontexts`, volume `pgdata` (in Docker `religiontexts_pgdata`); image name `religiontexts-api`; `religiontexts_design` of the design-time factory;
   - the prefix `religiontexts:` that the advisory lock keys are computed from: with another prefix an old and a new process would not exclude each other;
   - the backup format name `religiontexts-backup`;
   - the browser storage keys `rt.*`;
   - the address of the repository and the folder path, until phase 3a.
5. **These files stay byte-identical:** curated records in `Curation/`, demonstration samples and fonts in `wwwroot/`, `docs/demo-samples/`, `docs/history/`, `docs/research/`. Curated records are compared with stored rows, so a changed text there would refuse the import of the record.
6. **Decisions are not rewritten.** Existing entries of DECISIONS and the accepted ADRs keep their wording; only the status of D-001 changes to superseded. The new decision under *Decision for approval* says how the old name in them is read.
7. **Migration files.** In the 35 migration files (17 migrations in `main`, 16 of them applied on the running site; their Designer files; the snapshot) only namespaces, `using` lines and type names change, approved by the owner on 2026-12-24 as an exception to the rule "never edit a migration that is in `main`". One comment in `20261224092632_UnifiedAnalysisSchemas.cs` keeps the old name.
8. **Every other occurrence** of the old name is classified. After the change a script finds no occurrence outside the kept classes and this feature's own folder in `specs/`.

### Occurrences on `main` at 4d4d1fa
Counted by script: 3,813 of `ReligionTexts` in 435 files, 506 of `religiontexts` in 53 files, together 446 files; no other spelling.

| Class | Files | Occurrences |
|---|---|---|
| Change: code, project files, scripts, comments | 292 | 1,019 |
| Change: migration files, namespaces and type names only | 35 | 2,350 |
| Change: page titles | 19 | 29 |
| Change: UI texts in en, uk, ru | 13 | 28 |
| Change: current documents, rules, instructions | 26 | 88 |
| Keep: archive, research, sample manifests, review log | 44 | 271 |
| Keep: comment in a migration | 1 | 1 |
| Keep: curated records | 4 | 8 |
| Keep: entries of DECISIONS | 1 | 8 |
| Keep: folder path and repository address, until phase 3a | 5 | 9 |
| Investigate: accepted ADRs | 2 | 2 |
| Keep: `religiontexts` (operational names, and records that quote them) | 53 | 506 |

A file can be in more than one class. The script is written again as a one-off check in the plan stage.

The two accepted ADRs are 0001 (project names) and 0003 (path of the contracts); requirement 6 covers them. Nothing else is left to investigate.

### Decision for approval
To be recorded in DECISIONS as the next free id when this spec is approved:

> **The project name is Religious Texts.** Supersedes D-001. In code the name is `ReligiousTexts`. Older decisions, accepted ADRs, curated records, research and archived documents keep the old name; `ReligionTexts.*` in them means the project of the same ending under `ReligiousTexts.*`. Database, role, volume, Compose project, image name, lock keys, backup format and browser keys keep `religiontexts` or `rt`. The repository address of D-048 and the local folder `D:\Development\ReligionTexts` stay until the owner renames them.

## Rights and provenance
Not affected: no source, text, permission or use changes. The curated records keep their bytes. No check uses text from the downloaded corpus or a backup of the running site.

- AI output of this feature: none.

## Acceptance criteria
The baseline is `main` at the feature's base commit.
"Isolated" means own containers, network, project name, image tag, loopback ports, volumes and store folder. Before the start the resolved targets are checked: no volume, folder, database or tag of the running site or the stand. Everything is removed by name afterwards.
Data: invented neutral rows and the curated catalogue records.

- AC-1 [test]: Given the renamed solution, when it is built and both test projects run, then it contains exactly the seven projects at their new paths with their old ids, the build has no error or new warning, and each suite runs the same tests as the baseline after mapping the names, all passed, none skipped.
- AC-2 [one-off]: Given the reference checker, when a scratch copy lacks a production project, has a forbidden reference, or has a package in Domain, then the checker fails with a message that names this project. On the result it passes.
- AC-3 [one-off]: Given the baseline SQL for an empty database, for an upgrade from M10 (`20261127102340_FullTextSearch`) and back to M10, when it is generated again with the same tool, then all three are byte-identical, the 17 migration ids are the same in the same order, and EF Core reports no pending model change.
- AC-4 [one-off]: Given an isolated empty database, and one that the baseline build brought to M10 with invented rows, when the new image runs `migrate`, then both reach the last migration, in the second the first 16 history rows and the data are unchanged, a second `migrate` changes nothing, and in both a change of a known published segment is refused by the trigger while an allowed change of another row works.
- AC-5 [one-off]: Given the baseline files with the replacements of requirements 1 to 7 applied by script, when they are compared with the result, then every tracked file is equal, apart from a listed set of documents that were also reworded. The comparison covers the names that must stay.
- AC-6 [one-off]: Given the files of requirement 5, when baseline and result are compared by relative path, then the sets of files and their Git blobs are equal, and after a fresh checkout the demonstration samples and fonts have the same bytes.
- AC-7 [one-off]: Given the count script, when it runs on the result, then the old name is found only in the kept classes and in `specs/0001-religious-texts/`, and in no file or folder name. Every tracked file or folder that a script, rule or project file names exists, and every pattern in a rule matches at least one file. Paths of outputs, arguments and examples are not meant.
- AC-8 [one-off]: Given an image under its own tag, when it runs isolated, then Docker reports the container healthy, `/health/live` and `/health/ready` answer 200, `help`, `probe`, `migrate` and one read-only command work, and the image id of `religiontexts-api:local` is the same as before.
- AC-9 [one-off, browser]: Given a fresh browser profile, when home, a tradition, library, reader, search, a witness and settings are opened in en, uk and ru, light and dark, then each page shows its expected content without a console error, `Religious Texts` in title, wordmark and the accessible name of the home link, and no old name in text of the application. At 320, 360, 768, 959, 960, 1280 and 1440 px nothing in the header overlaps, is clipped or scrolls sideways; the wordmark is still hidden while the search is open below 960 px. The addresses of the disabled demonstration pages still show the not-found page.
- AC-10 [one-off, browser]: Given a profile that used the baseline build at the same address and stored values other than the defaults for language, preferred language of texts, theme and text size, when the new build is opened there, then all four values are in effect and a saved reader address opens the same passage. When the language is then changed, the page reloads in the new language at the same passage with the focus on the language control, and the other three values are unchanged.
- AC-11 [one-off]: Given the lock key of a name computed by the baseline, when the new build computes it, then it is the same number.
- AC-12 [one-off]: Given the baseline image and the new image, each identified by its image id and running on its own copy of the same database, when the same requests are sent to both (catalogue, reader, a search with hits, similar passages, an unknown key), then status and body are equal and are the expected ones, not empty. The unknown key gives 404 with a `traceId` on both sides; only the value of `traceId` may differ.
- AC-13 [one-off]: Given a backup of an invented database written by the baseline scripts, when the renamed scripts verify and restore it, then they pass. When one stored file in a copy of the backup is changed, both end with FAIL (exit 1, not STOP) and `verify-backup.sh` names the check of this file; the restore uses a new, empty target. A backup written by the renamed scripts has the same format name and version, and `selftest.sh` passes. The database is one that was restored once before, so that the known difference of feature 0011 does not occur.
- AC-14 [one-off]: Given the running site before and after the whole feature, when containers, image ids, start times, the database fingerprint and the hashes of its source files are compared, then nothing changed, apart from start times after a restart of the computer.
- AC-15 [manual]: The owner looks at the wordmark and the *About* text in the three languages.

## Constraints and assumptions
- **Nothing breaks on the running M10 site before a release:**
  - The site runs from its image and its containers, not from the source folder. Entry point and health check are stored inside the image with the old file names.
  - `docker-compose.yml` changes only in its first comment. Services, image name, commands, mounts, database and volume stay, so it fits the M10 image and the new one. `backend/.env` stays where it is.
  - `religiontexts-api:local` must keep pointing to the M10 image. `docker compose build` or `up --build` in `backend/` would replace it with an image that also expects the migration of M12.1. Neither is run before a release.
  - `rollback.sh` of the M10 release uses `scripts/backup/fingerprint.sql` and `api-compare.js`. Both keep their place and output.
  - The stand on port 18730 has its own images and is not touched.
- **Outside Git and files Claude may not edit** (read on 2026-12-24):
  - `.claude/settings.json`, `.claude/settings.local.json` and `.claude/hooks/` do not contain the old name. The hooks find the solution and the unit test projects by pattern. The owner has nothing to change there.
  - `backend/.env` holds the folder path in `SOURCE_FILES_DIR`; the containers of the running site carry the folder path in their mount and Compose labels; the Claude and Codex project entries are bound to the folder path. All of this belongs to phase 3a and stays now.
  - The projects have no user secrets id. The launch profiles are tracked files and are renamed with the code.
  - Visual Studio keeps its window layout under `.vs/ReligionTexts`; a renamed solution starts with a new layout.
- Old build outputs (`bin`, `obj`, `*.csproj.user`) stay in the old project folders, because Git ignores them. They are listed for the owner and deleted only after a yes.
- Git finds the history of a moved file by similarity. In the trial it recognized every moved file except `_Imports.razor` of the Web project.
- Decisions that apply: D-001 (superseded with this spec), D-048, D-082, D-085, D-087, D-092, D-098, D-104, D-141; ADR 0001, 0003, 0004, 0007.
- Trial build: not needed for the architecture. A trial rename was made instead on 2026-12-24 in a scratch clone of 4d4d1fa, by script, code only, without documents.
- Assumptions that can change the design:
  - Generated SQL, migration ids and model do not depend on the project name: `verified` in the trial. SHA-256 of the SQL from empty `e4f7c8f8…5ce0`, from M10 `a5336854…dcb` in both clones; `has-pending-model-changes` reports none. The SQL back to M10 and from there to empty is identical too.
  - Build and unit tests need nothing but the replacement: `verified` in the trial, no warning, 64 of 64 unit tests in both clones. Integration tests and image were not tried, the browser only for the width of the header.
  - Curated records are compared with stored rows, so they must not change: `verified` in the code (`RecordCuratedBibliography`: any difference is a conflict and nothing is written).
  - Browser storage depends on the address and the `rt.*` keys, not on the name: `verified` in `preferences.js`; AC-10 checks it.
  - After a restore PostgreSQL prints one check constraint (`ck_work_reference_name_value`) with other parentheses, so both restore scripts report a difference for an M10 backup: `verified` on 2026-12-24, also with an empty database migrated to M10. A second restore changes nothing more. The repair is feature 0011; until then [releases.md §3](../../docs/releases.md#known-failure-message-for-post) says how to read the message.
  - The longer wordmark fits: `verified` in the trial build in English. It is 143 instead of 128 px wide; at 320 px the header ends 1 px before the edge, without clipping. Ukrainian and Russian are checked by AC-9. If it does not fit there, the owner decides.
- Feasibility checks for the plan stage:
  - How the invented database gets published texts, search data and a stored file for AC-4, AC-12 and AC-13 without corpus text.
  - Whether file moves and text changes go into two commits, so that `git log --follow` keeps working.

## Release
Not part of this feature. The running site keeps the old name until the next release that is due anyway (owner, 2026-12-24). The rename adds no migration and no data to that release; what else it contains and its migrations are decided there.

## Open questions
None.
