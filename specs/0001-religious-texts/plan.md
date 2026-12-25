# Plan: 0001-religious-texts

Spec: `spec.md` (approved 2026-12-25). Branch: `feature/0001-religious-texts` from `main`, merged dependencies: none.

## Decisions
- **Two commits for the code:** first the file moves with unchanged content, then the text changes. Every move is then an exact rename for Git, so `git log --follow` works for all files, also `_Imports.razor`. The first commit alone does not build; its message says so. The implementer leaves the moves staged and the text changes unstaged; the Architect makes both commits.
- **Only tracked files are moved, one by one, not the folders.** `bin`, `obj` and `*.csproj.user` stay in the old folders (spec, constraints), so no old build output reaches the new ones.
- **Spelling in code files:** every `ReligionTexts` becomes `ReligiousTexts`, comments included. `Religious Texts` only in `*.resx` values, page titles (`<PageTitle>`, the title expression in `Reader.razor`) and `<title>` in `index.html`.
- **Spelling in Markdown:** a project, namespace, file or path name becomes `ReligiousTexts`; the product name in prose, headings and quoted UI text becomes `Religious Texts`.
- **AC-5 is an independent check:** the tester writes the replacement script again from the spec and this plan and does not use the implementer's script.
- Decisions that apply: D-146, D-048, D-082, D-085, D-092, D-098, D-104, D-141; ADR 0001, 0003, 0004, 0007.

## New packages, project references, migrations
- None. The allowed table of `engineering/check-references.ps1` gets the new names, no new entry.

## Sources of text
- None. Checks use the synthetic fixture `scripts/migration/m11-unify/test/fixture-texts.sql` and `fixture-target.sql`, invented rows and curated catalogue records.

## Feasibility checks
Work folder of the checks (git-ignored): `data/verification/0001-religious-texts/checks`, below `<checks>`.

| Check (from the spec) | How | Result |
|---|---|---|
| Invented database for AC-4, AC-12, AC-13 | Repository fixture, then `<checks>/seed-public.sql` (fits M10), `<checks>/seed-analysis.sql` (needs the last migration), then `search index`. Stored file: `<checks>/store/fixture/none`, 12 bytes, its hash is the one in the fixture. Tried with the baseline image `rt0001-base:88a9500` | confirmed: catalogue, collection, reader, full-text search (12 hits), similar passages (`Analyzed`), witness and 404 answer as expected; on M10 the trigger refuses a change of a published segment |
| Backup and restore of it (AC-13) | Dump and restore once, then `backup.sh` and `restore.sh` of the baseline | confirmed: 10 of 10 and 8 of 8 checks, no known difference |
| Trigger query of `docs/releases.md` section 3 | Run on the invented M10 database | confirmed: runs, no row |
| Moves and text in two commits | See Decisions | confirmed by design: the moved files have the same blobs |

## Integrations
None.

## Implementation tasks (implementer)
| Id | Layer / area | Task | Files | Read first | Serves | Depends on |
|---|---|---|---|---|---|---|
| T-1 | all | Move every tracked file of the seven project folders to the folder with the new name, the seven `.csproj` and the solution to their new names. Content unchanged. Stage exactly these moves, then stage nothing more | `backend/`, `frontend/`, `tests/`, `ReligionTexts.sln` | spec requirements 1, 2, 5 | AC-1, AC-5, AC-6 | - |
| T-2 | code | Text replacement by script, by the rules under Decisions: all tracked files in `backend/` (without `README.md`), `frontend/` (without `README.md`), `tests/`, `engineering/`, `scripts/`, the solution, `.gitattributes`, `.gitignore`. Keep line endings, BOM and encoding of each file. **Leave out:** `Curation/`, `wwwroot/demo/`, `wwwroot/fonts/`; the folder path `D:/Development/ReligionTexts` in `scripts/migration/m11-unify/config.example`; the one comment in `20261224092632_UnifiedAnalysisSchemas.cs`; every lower-case `religiontexts` | as named | spec requirements 1 to 5, 7 | AC-1 to AC-5, AC-8, AC-11 | T-1 |
| T-3 | documents | Current documents and instructions: root `README.md`, `CLAUDE.md`, `backend/README.md`, `frontend/README.md`, `scripts/**/README.md`, `.claude/agents/`, `.claude/rules/`, `.claude/skills/`, `specs/queue.md` (path in the note on 0010), and in `docs/`: title and line 25 of `DECISIONS.md`, `M12_1_MIGRATION_RUNBOOK.md`, `OPEN_QUESTIONS.md`, `PRODUCT_VISION.md`, `REQUIREMENTS.md`, `TECHNICAL_CONSTRAINTS.md`, `TERMINOLOGY.md`, `UI_UX_GUIDELINES.md`, `USER_JOURNEYS.md`, `architecture/overview.md`, `fonts/README.md`. **Keep:** repository address, `D:\...ReligionTexts...` paths, table rows of `DECISIONS.md`, accepted ADRs, `docs/history/`, `docs/research/`, `docs/demo-samples/`, `docs/review-log.md`, `specs/0001-religious-texts/` | as named | spec requirements 1, 4, 5, 6, 8 | AC-5, AC-7 | T-1 |
| T-4 | check | `dotnet build ReligiousTexts.sln`, unit tests, checker; list what is left of the old name by file and reason, and every document line that is more than a plain replacement | - | - | AC-1, AC-7 | T-2, T-3 |

If `.claude/` cannot be written, the implementer says so and the Architect makes these edits.

## Test tasks (tester)
No new permanent test: the feature changes no behaviour, and the existing suites are the check.

## One-off checks
Baseline: a clone at the base commit. Result: a clone of the feature branch, not the working folder. Own resources only, all named `rt0001-*`: network `rt0001-net`, PostgreSQL `rt0001-pg` (tmpfs, 127.0.0.1:19432), images `rt0001-base:88a9500` and `rt0001-new:<commit>`, ports 19080 to 19089. Before the start `docker ps`, `docker volume ls` and `docker images` show that none of the targets belongs to the site or the stand. Evidence and scripts: `<checks>`. In Git Bash set `MSYS_NO_PATHCONV=1` for Docker.

| Id | Covers | Run by | Command or steps | Expected |
|---|---|---|---|---|
| OC-1 | AC-1 | tester | In both clones: `dotnet build` of the solution, both test projects with a TRX report; compare test names after mapping `ReligionTexts` to `ReligiousTexts`, and the project ids in both solutions | same tests, all passed, none skipped, no warning, ids equal |
| OC-2 | AC-2 | tester | Checker on the result, then on three scratch copies: without Web; Domain referencing Application; a package in Domain | 0; then 1 each, message names the project |
| OC-3 | AC-3 | tester | `dotnet ef migrations script` from 0, from M10, and M10 as target from the last, in both clones; `migrations list`; `has-pending-model-changes` | three files byte-identical, 17 same ids, no pending change |
| OC-4 | AC-4 | tester | New image: `migrate` on an empty database and on one brought to M10 by the baseline `dotnet ef database update` and filled with the fixture and `seed-public.sql`; `migrate` again; then as SQL a change of segment `A.1.1`, and an allowed change of another row | as AC-4 |
| OC-5 | AC-5, AC-6, AC-7 | tester | Own replacement script on the baseline clone, compare all blobs with the result; `git ls-tree` of the files of requirement 5 in both, SHA-256 of demo and fonts after the fresh clone; count script on the result; existence of named paths, a match for every pattern in `.claude/rules/` | equal except the listed documents; nothing outside the kept classes |
| OC-6 | AC-8 | tester | Build `rt0001-new`, run it on a seeded database; health status, `help`, `probe`, `migrate`, `jobs status`; id of `religiontexts-api:local` before and after | as AC-8, id `sha256:dbc3a911…310f` |
| OC-7 | AC-11 | tester | Small program outside the repository that calls the key computation of both builds for `search-data` and one more name, or both processes against one database and `pg_locks` | equal numbers |
| OC-8 | AC-12 | tester | Two copies of one seeded database, both images by image id; the requests of the feasibility check plus `lang=uk`, `lang=ru`; compare status and body | equal and not empty; only `traceId` differs |
| OC-9 | AC-13 | tester | Steps of the feasibility check with the baseline backup and the renamed scripts; then one byte changed in the stored file of a copy; backup by the renamed scripts; `selftest.sh` | as AC-13 |
| OC-10 | AC-9 | Architect | New image on the seeded database, headless Chrome with a new profile: routes `/`, tradition, library, collection, reader, search, witness, settings, one disabled demonstration page; three languages, two themes; header at the seven widths, with the search open and closed | as AC-9 |
| OC-11 | AC-10 | Architect | One profile, one address: baseline container, store the four values and a reader address, stop it, start the new container on the same port, open again, then change the language | as AC-10 |
| OC-12 | AC-14 | Architect | At the start (done, `data/verification/0001-religious-texts/site`) and at the end: containers, image ids, start times, `fingerprint.sql` read-only, hashes of the source files | equal |

`scripts/smoke.ps1` does not apply: it compares with a stored corpus package. OC-6, OC-8 and OC-10 take its place.

## Manual checks (user)
| Covers | Steps | Expected |
|---|---|---|
| AC-15 | Look at the wordmark and the *About* text on the home page in en, uk and ru, on three screenshots or at an own address of the new image | the name looks right |

## Review focus (reviewer)
- Requirement 4: no operational name changed, above all the lock prefix, backup format name, `rt.*` keys, `docker-compose.yml`.
- Migration files: only namespaces, `using` lines and type names; no `Up`/`Down` body, no id.
- Requirement 5 files and the table rows of `DECISIONS.md` untouched; no text change beyond the name.
- Use of the two spellings; the same name in all three languages.

## Risks
- A lock by an editor or a build server can stop a move: stop and report, no process is ended.
- The branch of any other work on the old paths would conflict; there is none now.
