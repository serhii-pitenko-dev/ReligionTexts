---
id: 0001-religious-texts    # <feature>: folder name; dependencies live only in specs/queue.md
status: draft          # draft | approved
approved:              # date, set by the architect only after the user's explicit approval
---
# Rename to Religious Texts in the code

## Problem
The owner renames the project from ReligionTexts to Religious Texts. The old name stands in 435 tracked files and 422 paths. As long as it does, every new feature adds to it. The feature is also the pilot of the development workflow: it touches many files and must change no behaviour.

## Scope
- In scope: solution, seven projects, namespaces, type names in migration files, Dockerfile, scripts, page titles and UI texts, HTTP user agent, current instructions and documents; one repair in the backup check (requirement 9).
- Out of scope:
  - the folder `D:\Development\ReligionTexts` and the GitHub repository: a separate step with its own approval (phase 3a of the plan);
  - every operational name listed in requirement 4;
  - a release to the running site;
  - package updates, refactoring, other wording changes.

## Requirements
1. **Two spellings.** Identifiers, folders, files and the user agent use `ReligiousTexts`. Text that people read uses `Religious Texts`.
2. **Code.** `ReligiousTexts.sln`; the projects `ReligiousTexts.Domain`, `.Application`, `.Infrastructure`, `.Api`, `.Web`, `.UnitTests`, `.IntegrationTests` in folders of the same names under `backend/`, `frontend/` and `tests/`; all namespaces; all paths to them, among them `Dockerfile`, `.gitattributes`, `engineering/check-references.ps1`, `scripts/` and `.claude/rules/`. The project ids in the solution stay.
3. **Visible text.** Page titles, the wordmark and all texts in en, uk and ru show `Religious Texts`, untranslated. The user agent becomes `ReligiousTexts/0.1` with the same rest.
4. **These names stay as they are:**
   - migration ids, and every `Up` and `Down` body;
   - database, role, volume and Compose project `religiontexts`; image name `religiontexts-api`; `religiontexts_design` of the design-time factory;
   - the prefix `religiontexts:` that the advisory lock keys are computed from: with another prefix an old and a new process would not exclude each other;
   - the backup format name `religiontexts-backup`;
   - the browser storage keys `rt.*`;
   - the address of the repository and the folder path, until phase 3a.
5. **These files stay byte-identical:** curated records in `Curation/`, demonstration samples and fonts in `wwwroot/`, `docs/demo-samples/`, `docs/history/`, `docs/research/`. Curated records are compared with stored rows, so a changed text there would refuse the import of the record.
6. **Decisions are not rewritten.** Existing entries of DECISIONS and the accepted ADRs keep their wording. The new decision under *Decision for approval* says how the old name in them is read.
7. **Migration files.** In the 17 migrations in `main` (16 are applied on the running site), their Designer files and the model snapshot only namespaces, `using` lines, type names and one comment change. This is an exception to the rule "never edit a migration that is in `main`" and needs the owner's approval (question 1).
8. **Every other occurrence** of the old name is classified. After the change a script finds no occurrence outside the kept classes and this feature's own folder in `specs/`.
9. **Backup check.** `scripts/backup/verify-restore.sh` accepts a restored database whose check constraints differ from the backup only in redundant parentheses, and still fails for a constraint with another meaning, also when only the grouping of AND and OR changed. The output of `fingerprint.sql` stays the same: the rollback script of the running site compares its hash.

### Occurrences on `main` at 4d4d1fa
Counted by script: 3,813 of `ReligionTexts`, 506 of `religiontexts`, no other spelling.

| Class | Files | Occurrences |
|---|---|---|
| Change: code, project files, scripts, comments | 292 | 1,019 |
| Change: migration files, namespaces and type names only | 35 | 2,351 |
| Change: page titles | 19 | 29 |
| Change: UI texts in en, uk, ru | 13 | 28 |
| Change: current documents, rules, instructions | 26 | 88 |
| Keep: archive, research, sample manifests, review log | 44 | 271 |
| Keep: curated records | 4 | 8 |
| Keep: entries of DECISIONS | 1 | 8 |
| Keep: folder path and repository address, until phase 3a | 5 | 9 |
| Investigate: accepted ADRs | 2 | 2 |
| Keep: `religiontexts` (operational names, and records that quote them) | 53 | 506 |

A file can be in more than one class. The script is written again as a one-off check in the plan stage.

The two accepted ADRs are 0001 (project names) and 0003 (path of the contracts); requirement 6 covers them. Nothing else is left to investigate.

### Decision for approval
To be recorded in DECISIONS as the next free id when this spec is approved:

> **The project name is Religious Texts.** Supersedes D-001. In code the name is `ReligiousTexts`. Older decisions, accepted ADRs, curated records, research and archived documents keep the old name; `ReligionTexts.*` in them means the project of the same ending under `ReligiousTexts.*`. Database, role, volume, Compose project, image name, lock keys, backup format and browser keys keep `religiontexts` or `rt`. The repository address and the local folder of D-048 stay valid until the owner renames them.

## Rights and provenance
Not affected: no source, text, permission or use changes. The curated records keep their bytes. The restore check (AC-12) restores an existing local backup into isolated containers on this computer, within local storage and private reading; no text leaves it.

- AI output of this feature: none.

## Acceptance criteria
The baseline is `main` at the feature's base commit. "Isolated" means own containers, project name, image tag, ports and volumes, removed by name afterwards.

- AC-1 [test]: Given the renamed solution, when it is built and all unit and integration tests run, then the build has no error or new warning, at least as many tests pass as before, and `check-references.ps1` accepts exactly the five production and two test projects.
- AC-2 [one-off]: Given the reference checker, when a scratch copy lacks one project, has a forbidden reference, or has a package in Domain, then the checker fails in each case.
- AC-3 [one-off]: Given the baseline SQL for an empty database and for an upgrade from M10 (`20261127102340_FullTextSearch`), when both are generated again with the same tool, then they are byte-identical, the 17 migration ids are the same in the same order, and EF Core reports no pending model change.
- AC-4 [one-off]: Given an isolated empty database and an isolated database at the M10 migration with invented rows, when the new image runs `migrate`, then both reach the last migration, the rows are unchanged and the triggers still refuse a change of a published segment.
- AC-5 [one-off]: Given the diff of the migration files, when it is read by script, then every changed line is of a kind that requirement 7 allows.
- AC-6 [one-off]: Given SHA-256 lists of the files of requirement 5 taken before the change, when they are compared after a fresh checkout, then all are equal.
- AC-7 [one-off]: Given the count script, when it runs on the result, then the old name is found only in the kept classes and in `specs/0001-religious-texts/`, and in no file or folder name.
- AC-8 [one-off]: Given an image under its own tag, when it runs isolated, then `/health/live` and `/health/ready` answer 200, `help`, `probe`, `migrate` and one read-only command work, and the image id of `religiontexts-api:local` is the same as before.
- AC-9 [one-off, browser]: Given a fresh browser profile, when home, a tradition, library, reader, search, a witness and settings are opened in en, uk and ru, light and dark, then every page starts without a console error, shows `Religious Texts` in title and wordmark, and shows the old name nowhere. The header fits without overlap at 360, 768, 1280 and 1440 px.
- AC-10 [one-off, browser]: Given a profile that used the baseline build at the same address and stored language, preferred language of texts, theme and text size, when the new build is opened there, then all four are kept and a saved reader address opens the same passage.
- AC-11 [one-off]: Given the lock key of a name computed by the baseline, when the new build computes it, then it is the same number.
- AC-12 [one-off]: Given the M10 backup `backups/m10-20261206-1/post` restored isolated with the renamed scripts and read by the M10 image, when `verify-restore.sh` runs, then it passes. When the new image then migrates this database, `/health/ready` answers 200 and the API reads equal those before the migration.
- AC-13 [one-off]: Given an isolated restored database, when a check constraint is replaced by one with another limit, or by one with other grouping of AND and OR, then `verify-restore.sh` fails. The output of `fingerprint.sql` on an unchanged database is byte-identical to the baseline script's output.
- AC-14 [one-off]: Given the running site before and after the whole feature, when containers, image ids, start times and the database fingerprint are compared, then nothing changed.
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
  - Generated SQL, migration ids and model do not depend on the project name: `verified` in the trial. SHA-256 of the SQL from empty `e4f7c8f8…5ce0`, from M10 `a5336854…dcb` in both clones; `has-pending-model-changes` reports none.
  - Build and unit tests need nothing but the replacement: `verified` in the trial, no warning, 64 of 64 unit tests in both clones. Integration tests, image and browser were not tried.
  - Curated records are compared with stored rows, so they must not change: `verified` in the code (`RecordCuratedBibliography`: any difference is a conflict and nothing is written).
  - Browser storage depends on the address and the `rt.*` keys, not on the name: `verified` in `preferences.js`; AC-10 checks it.
  - PostgreSQL prints one check constraint with other parentheses after a restore: `verified` on 2026-12-24 with an M10 backup (`ck_work_reference_name_value`).
- Feasibility checks for the plan stage:
  - How requirement 9 compares constraints without a false pass. The old backup holds only a hash of the constraints, but its dump contains the definitions.
  - Whether file moves and text changes go into two commits, so that `git log --follow` keeps working.

## Release
Not part of this feature. The running site keeps the old name until the next release (question 2). A release would change the image only; the feature itself adds no migration and no data. `main` already holds the migration of M12.1, so any image from `main` needs feature 0003 or its own release decision first.

## Open questions
1. **May the migration files in `main` be changed in namespaces and type names only?** Recommendation: yes. Their `using` lines must change in any case, or the code does not compile, and the type names in the snapshot must match the renamed model. The generated SQL was identical in the trial. The alternative changes only what is needed for that and leaves a mixture of both names in these files for good.
2. **When does the running site get the new name?** Recommendation: with the next release that is due anyway, not by a release of its own.
