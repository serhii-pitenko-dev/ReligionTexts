# Spec review: 0001-religious-texts

## Round 1

Review id: 0001-spec-r1, round 1
Reviewed commit: 668e6785c597888e0e2b1311208ae2aed6137346

**Not ready for approval.** Separate the restore repair from the rename. The proposed repair misses the first failing comparison, and the proposed verification can report parity without testing the renamed application.

Both requested Git checks passed. The only later change through `2dba229` was the feature state file. I inspected the pinned sources and prior review. I did not run builds, tests, restores or site commands. The scratch trial and the reported M10 parenthesis difference are supplied observations, not independently reproduced results. Line numbers for requirements and ACs refer to `specs/0001-religious-texts/spec.md`.

### SR-1 — blocker — Scope, R9 and AC-12 (12, 34, 81, 107–109)

**Problem and evidence.** The documented path runs `restore.sh` before `verify-restore.sh` (`docs/releases.md:57–64`). Under `scripts/backup/`, `restore.sh:45–56` finishes the database restore, then does a strict file comparison and returns failure on a difference. `verify-restore.sh:36–37,69` repeats that comparison twice.

**Impact.** On the reported M10 difference, recovery fails before the proposed fix is reached. Ignoring the exit would leave a populated target with an unverified restore. Retrying in place is refused by `restore.sh:20–28`.

**Change.** Give restore compatibility its own feature and permanent regression tests. Cover all three comparisons with the same rule, require success at each documented step, retain the original backup unchanged and quarantine failed targets. Schedule that work first if the real post-release restore remains mandatory for 0001. Otherwise use a verified synthetic pre-rename backup for 0001 and explicitly keep real M10 recovery open before release.

**Decision: accepted** (owner, 2026-12-24: a feature of its own, 0011, before the next release). Confirmed. `restore.sh:55` makes the same strict comparison before `verify-restore.sh` runs, so the planned repair would never have been reached. The approved plan puts the repair into this feature, so the owner was asked. Old requirement 9 and the criteria that needed the real M10 backup are out. AC-13 uses an invented backup that does not show the difference.

### SR-2 — blocker — R9 and AC-13 (34, 82, 107–109)

**Problem and evidence.** `scripts/backup/fingerprint.sql:16–34` aggregates all public constraints, including non-CHECK constraints, by relation, name and reconstructed definition. There is no per-constraint source list in that output. [PostgreSQL documents reconstruction](https://www.postgresql.org/docs/18/functions-info.html#FUNCTIONS-INFO-CATALOG-TABLE), so a second restore can reproduce the same reformatted expression. It does not explain the original aggregate mismatch. The specific check at `backend/ReligionTexts.Infrastructure/Persistence/Migrations/20261126192906_LexicalSearchAndReferenceNames.cs:63` uses BETWEEN and AND, with no OR.

**Impact.** Discarding the aggregate or stripping parentheses can hide real changes. An implementation that rejects every mismatch also passes both negative examples if AC-12 never exercises the mismatch. A failed ALTER, unrelated health failure or missing target proves nothing about detection.

**Change.** Define the trusted reference and supported cases. For the legacy case, require a verified dump and an independently reproducible source inventory matching the stored aggregate, for example from the pinned M10 schema if it matches. Accept only the reviewed rendering pair for the named check with all other entries identical, or require PostgreSQL-aware structural comparison retaining grouping, literals, casts and flags. Stop on missing evidence, unsupported differences or query failure. Keep the existing fingerprint and strict before/after dump comparison (`backup.sh:28–41`). Avoid a general SQL equivalence requirement.

Require a proven raw mismatch that passes the fallback, an exact match, and independent mutations on fresh synthetic copies. Use a separate fixture with `(A OR B) AND C` versus `A OR (B AND C)` and a distinguishing input. Confirm each mutation took effect, then require exit 1 and a constraint-specific diagnostic. Include a missing check, a changed foreign key and an unrelated changed fingerprint row alongside the accepted difference. Keep the backup input fixed. The existing mock suite checks generic failure propagation only (`selftest.sh:123–137`).

**Decision: accepted (partly).** Confirmed that a digest alone does not name the cause and that the old AC-13 could pass without exercising the fallback. Refuted that a trusted reference is hard to get. Experiment on 2026-12-24 with an own container: an empty database at M10 has the same constraint hash as the backup (`4a7cca62…`); after one dump and restore the hash is `44fd1c77…`, only `ck_work_reference_name_value` differs of 656 constraints, and a second restore changes nothing. The exact pair of hashes is therefore reproducible without corpus data. Goes as input to feature 0011; nothing of it stays in this spec.

### SR-3 — major — Rights, AC-9 through AC-13 (63, 78–82)

**Problem and evidence.** The spec invokes private reading for AC-12 but does not reconcile using a real corpus backup as test data with `.claude/policy.md:13–17,35–38` and `.claude/rules/tests.md:9–10`. Verification copies stored packages, parses every published profile and can fetch entire reader pages (`scripts/backup/restore.sh:35–38`, `verify-restore.sh:60–74`, `api-compare.js:43–57`). Browser data is unspecified.

**Impact.** The boundary between local recovery verification and development fixtures is unclear. Browser captures, diagnostic output and review reports could expose protected text. No cloud transfer is listed for these sources.

**Change.** Define a distinct local recovery exercise and cite the source/use matrix in `.claude/rules/rights-import.md:13–28` (D-102/103, D-106–109 and D-117 for existing local search). Obtain explicit owner resolution if using that backup for tests would exceed policy. Use neutral fixtures for browser automation, mutations and permanent tests. Keep real text, dumps and screenshots local and outside reports. Report only counts, hashes and outcomes. No new acquisition, analysis or rights writes.

**Decision: accepted.** Confirmed: `.claude/policy.md` allows only invented or committed samples as test data, and the old AC-12 used a backup with corpus text. The spec now excludes the corpus and backups of the running site from every check. Whether the repair may be tried on the real backup is a question for that feature.

### SR-4 — major — Isolation and AC-8, AC-12, AC-14 (68, 77, 81, 83, 87–95)

**Problem and evidence.** `backend/docker-compose.yml:37–48,54–70` shares a tag across three services. The CLI has a writable host bind. An isolated project and named volume can still inherit a live store. `scripts/backup/common.sh:144–153` extracts only the database name and delegates CLI targeting. `docs/releases.md:16–24` records protected resources. The actual volume is `religiontexts_pgdata`, with logical key `pgdata`, not the R4 shorthand.

**Impact.** A wrong store or wrong CLI can escape isolation. End-state checks cannot prevent a transient retag, and a database fingerprint says nothing about source files. A direct HTTP probe can also pass with an invalid Docker health command (`backend/Dockerfile:33–35`).

**Change.** Before running anything, verify effective targets without logging secrets. Require a fresh environment, unique project/network, loopback ports, private store and credentials, distinct cluster identity, explicit image IDs for API, CLI and migrator, and no protected mounts or tags. Require Docker's own healthy state. Refuse collisions, remove only run-owned resources on every exit and verify source-store hashes and protected identities afterward. Leave the folder, live stack and stand untouched.

**Decision: accepted.** Confirmed: three services share the tag and the CLI has a writable store folder (`docker-compose.yml:41,56,67`); the Docker volume is `religiontexts_pgdata`. The definition of "isolated", requirement 4, AC-8 (Docker reports healthy) and AC-14 (hashes of source files) are extended. The detailed clean-up procedure belongs to the plan.

### SR-5 — major — AC-8 and AC-12 (77, 81, 91, 113)

**Problem and evidence.** AC-12 never requires switching the reader to the renamed image. `scripts/backup/verify-restore.sh:71–84` permits both comparison and smoke to be skipped. `api-compare.js:20–28,33–62` compares two simultaneous endpoints, accepts matching errors, discovers coverage from one side and omits search and similarity. M10 lacks the similarity route (`specs/0003-similar-passages-unified-database/spec.md:106`). The branch exposes it (`backend/ReligionTexts.Api/Endpoints/TextVersionEndpoints.cs:34–37`).

**Impact.** An M10 reader left running, two URLs reaching the same database after migration or matching empty/error results can all look equal. Comparing every route to M10 would also reject intentional M11 changes.

**Change.** Separate recovery from rename parity. Pin a pre-migration capture or independent unchanged reference. Start and identify the renamed API and CLI after migration. Compare M10’s defined shared reads and expected statuses, version counts, rights, search hits and passage identities. Compare branch-specific behavior to the pre-rename branch on equivalent fixtures, including denied or absent analysis. Require functional smoke and language switching (`docs/TECHNICAL_CONSTRAINTS.md:257–259`). Pass the isolated source root explicitly since `scripts/smoke.ps1:42–46` defaults elsewhere. Keep rollback comparison output compatible.

**Decision: accepted.** Confirmed: `api-compare.js` counts equal errors as equal, takes the versions from one side, and has no search or similar passages; the old AC-12 did not say which image answers. AC-12 now compares the baseline image and the new image of the same branch state, each on its own copy, with expected and not empty answers. A comparison with M10 is not needed for the rename.

### SR-6 — major — R4, R7, Q1 and AC-3 through AC-5 (24, 32, 72–74, 116)

**Problem and evidence.** Q1 omits the using directives and one comment allowed in R7. `.claude/rules/migrations.md:9–14` forbids edits without an exception. Under `backend/ReligionTexts.Infrastructure/Persistence/Migrations/`, `20261224092632_UnifiedAnalysisSchemas.Designer.cs:13–30` separates the ID from CLR names, `AppDbContextModelSnapshot.cs:27` embeds names as strings, and `20261224092632_UnifiedAnalysisSchemas.cs:10,16–18` identifies the comment and destructive Down. [EF Core tracks applied migrations in the history table](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/history-table).

**Impact.** A line classified as a type-name change can also alter another token. Forward SQL alone leaves historical model metadata and rollback unchecked. On an empty path a rejected update without a published fixture is ambiguous.

**Change.** Ask for one precisely bounded exception covering the 35 files. Compare each mapped file against the exact permitted prefix substitutions and specified comment. Require byte-identical Up/Down bodies, attributes containing the same IDs and unchanged relational names. Pin toolchain and line endings. On a synthetic database made by the old build, verify the first 16 history rows remain intact, only ID 17 is added and a second migrate is a no-op. Check the expected trigger error against a known row and a writable control on both paths. Compare reverse SQL to M10 or rehearse reversal on disposable synthetic data only. No live rollback or history edits.

**Decision: accepted (partly).** Confirmed for the comment, the way back and the history rows. The owner allowed names only, so the comment keeps the old name (requirement 7). AC-3 also covers the SQL back to M10, which was identical in the trial; AC-4 covers the 16 history rows, a second run and a control row; AC-5 compares every file with the exact replacements. Not taken: a rehearsal of the way back, because identical SQL shows the same.

### SR-7 — major — R2 and AC-1/2 (21, 70–71)

**Problem and evidence.** `engineering/check-references.ps1:12–28,33–35,44–62` allows seven names, requires five and checks basenames independently of the solution. Preflight records only unit counts (`.claude/skills/architect/stages/preflight.md:20`).

**Impact.** Removing either test project can escape the checker. A duplicate basename or missing solution entry can pass too. Total passes can mask lost integration coverage. An absent project is not a sufficiently specific negative case.

**Change.** Require the exact seven paths and original project GUID mapping in the solution and on disk. Check removal of each, duplicates and a solution-only omission. Require a zero exit and the same discovered cases in each suite after mapping namespaces, with no new skips or failures. Verify the hosting alias and linked contracts at `backend/ReligionTexts.Api/ReligionTexts.Api.csproj:4–10` and `frontend/ReligionTexts.Web/ReligionTexts.Web.csproj:10–20`.

**Decision: accepted (partly).** Confirmed: `check-references.ps1:21-27` requires five projects and does not read the solution. Partly refuted: without a unit test project the preflight and the build hook fail; only the integration tests could vanish unnoticed. AC-1 now demands the seven projects at their paths with their ids and the same tests by name. The checker itself is not extended here.

### SR-8 — major — R1–5, R8 and AC-6/7/11 (20–30, 33, 36–55, 75–76, 80)

**Problem and evidence.** An absence scan cannot prove the replacement or continued presence of a protected value. `backend/ReligionTexts.Infrastructure/DependencyInjection.cs:170` sets the full user agent. `scripts/backup/write-manifest.js:23` writes the format marker. Reading an old backup never exercises that writer. `scripts/migration/m11-unify/test/run-isolated-tests.sh:21,105–106` needs new DLL and project paths while `config.example:29` retains the old root. `.gitattributes:114–120` protects moved demo and font bytes. At `4d4d1fa` I confirmed 3,813 and 506 occurrences and 422 paths. The 435 files count only mixed-case matches. The union is 446.

**Impact.** A deleted header, incorrect but new path, broken rule glob or changed format marker passes AC-7. Broad file exemptions hide changes to mixed-purpose files. A fresh checkout with different line-ending settings can also misreport evidence changes.

**Change.** Compare a baseline-to-result occurrence map by context, including required kept values, with separate tracked-path and content checks. Verify exact user agent locally without downloading, new synthetic manifest marker/version, lock derivation at `Persistence/PostgresAdvisoryLock.cs:18–23`, executable path resolution and rule matches. Compare full protected file sets by mapped relative path and Git blob, then verify raw demo/font bytes and attributes in a fresh checkout. Preserve current repository paths even where only a nested project path changes.

**Decision: accepted.** Confirmed: 446 files, counted again. A scan for the old name does not see a deleted or wrong value. AC-5 now compares the whole tree with the scripted replacements, which covers user agent, format name and kept values; AC-6 compares Git blobs; AC-7 checks that named paths exist.

### SR-9 — major — R3 and AC-9/10/15 (22, 78–79, 84)

**Problem and evidence.** `docs/UI_UX_GUIDELINES.md:291–294,635` requires reflow at 320 CSS px. Under `frontend/ReligionTexts.Web/`, `wwwroot/css/app.css:224–234,2876–2904` forbids wordmark wrapping and hides it during narrow-screen search. `Layout/MainLayout.razor:15–21` adds a localized accessible name. `wwwroot/js/preferences.js:11–21` includes a session focus key outside the four saved choices.

**Impact.** The longer wordmark can clip below 360 px without overlap. An error page can still show the correct shell. “Old name nowhere” is ambiguous for immutable historical attributions. Preserved preferences do not demonstrate working language switching.

**Change.** Add 320 px and the 960 px transition. Check no clipping or horizontal overflow, expected content on each route, localized accessible home link, search open/close and focus after language change. Preserve the deliberate hidden state. Check nondefault preferences across reload with different UI and content languages. Limit branding assertions to application-owned UI and verify exact replacements in all affected resources, including unreachable-server and disabled demo strings, without exposing demo assets.

**Decision: accepted.** Confirmed: `UI_UX_GUIDELINES.md:635` requires 320 px. Measured in the trial build in English: 143 instead of 128 px, the header ends 1 px before the edge at 320 px without clipping. AC-9 and AC-10 are extended. The wrong width range was a gap of the draft; the disabled demonstration texts are covered by AC-5.

### SR-10 — minor — R6, decision text and release (31, 57–60, 113)

**Problem and evidence.** `docs/DECISIONS.md:21–22,53,100` requires marking a superseded decision and records the former path `D:\ReligionTexts`. `docs/TECHNICAL_CONSTRAINTS.md:300` identifies the actual root as `D:\Development\ReligionTexts`. `specs/queue.md:40` still calls D-001 pending replacement. `docs/releases.md:18–24` distinguishes the M10 schema from unreleased main.

**Impact.** The proposed decision validates a stale path and may leave two apparently active names. “A release would change the image only” is ambiguous for a build containing the extra migration.

**Change.** Preserve D-001’s wording and update only its status and successor link on approval. Close the queue note, identify the actual unchanged folder and keep the repository URL. Describe the rename as adding no schema delta to its base. Leave the eventual deployment contents and migration approval to the separate release decision.

**Decision: accepted.** Confirmed: D-048 names `D:\ReligionTexts`, while the folder is `D:\Development\ReligionTexts`. The decision text names the actual folder, requirement 6 allows the status change of D-001, and the release section no longer says what a release contains. The note in `specs/queue.md` is closed at approval.

### Answers to the six questions

1. **Missing breakpoints and paths** include the first restore comparison, test-project discovery, shared Compose binds, packaged reader and CLI identity, migration harness paths and 320 px header (SR-1, SR-4–9).
2. **Keep/change** is broadly correct. Scope exceptions to occurrences, preserve operational values, records and real root, update nested paths and allow the D-001 status change (SR-6, SR-8, SR-10).
3. **R9 is testable only with a bounded reference and demonstrated controls.** A digest difference alone cannot identify the cause. Fail closed if the source cannot be established (SR-1–2).
4. **Yes.** Missing projects, an old API, identical error responses, an unexercised fallback and unnoticed deletions are concrete false passes (SR-2, SR-4–9).
5. **Q1 is conditionally safe for already applied migrations** with explicit owner approval, preserved IDs, operations and history, and the compatibility checks in SR-6. Q2 should wait for the next independently authorized release (SR-10).
6. **Separate R9.** It changes recovery behavior independently of branding and needs its own failure tests. Keep a compatibility check in 0001 and make the dependency explicit (SR-1–3).

### Summary of round 1
No finding was rejected as a whole. The owner's answers of 2026-12-24: in the migration files only names change; the running site gets the new name with the next release that is due anyway. Rows for `docs/review-log.md` are written at approval.

## Round 2

Review id: 0001-spec-r2, round 2
Reviewed commit: 72c5ef720279fb7a7e13cb0e710648c253998609

### SR-11 — blocker — Recovery after the known difference, docs/releases.md §3

**Problem.** The instructions for switching to a verified restore point to a different database. This affects even an operator who identifies the known constraint difference correctly.

**Evidence.** `docs/releases.md:59–64` restores to a new database and sends both backups to §2 steps 3–6. Those steps at lines 50–53 promote the retained `religiontexts_m09_20261206` database, expect 14 migrations, retag M09 and compare against a pre-release capture. The recorded M10 target has 16 migrations (lines 16–19). The instruction to select the matching image leaves the database, migration count and comparison baseline wrong.

**Why it matters.** An operator could rename the current database and promote the M09 rollback copy while leaving the newly checked M10 restore unused. The identity error precedes the final checks.

**Change.** Remove the generic jump to §2. Distinguish M09 rollback from recovery of either backup. Before any switch, require the exact verified restore target and matching store, image, migration count and reference evidence for the selected backup. Until the recovery path is unambiguous, stop after isolated verification and retain the target for an owner-approved recovery decision.

**Decision: accepted.** Confirmed: step 4 of section 3 sent both backups to steps that rename the kept M09 copy and expect 14 migrations. The error is older than this branch, but the new warning led more readers to it. Section 3 now stops after the check and asks the owner, with image and number of migrations per backup. A switch procedure is named as an open point of feature 0011. The spec is not affected.

### SR-12 — major — Meaning of the fingerprint warning, docs/releases.md §3 and queue 0011

**Problem.** The exact pair of constraint hashes explains one difference. It cannot certify that protections are active or that the failing checks completed normally.

**Evidence.** `docs/releases.md:64–80` describes a harmless failure and names three expected failed checks. `scripts/backup/restore.sh:50–52` and `verify-restore.sh:36–37,69` combine SQL execution, file checks and comparison under each failure label. `fingerprint.sql:28–30` records trigger definitions but omits their enabled state. PostgreSQL 18 stores that state in [pg_trigger.tgenabled](https://www.postgresql.org/docs/18/catalog-pg-trigger.html) and [pg_dump handles it separately](https://github.com/postgres/postgres/blob/REL_18_STABLE/src/bin/pg_dump/pg_dump.c#L18120-L18141). The published-segment guard is defined in `backend/ReligionTexts.Infrastructure/Persistence/Migrations/20261026092328_InitialSlice.cs:748–750`.

**Why it matters.** A restored database with that guard disabled could show the exact documented difference and unchanged rows. Read-only import validation would not exercise the guard. This is a counterexample, not an observation about the running database. The reported empty-M10 experiment in `specs/0001-religious-texts/reports/spec-review.md:32` supports a reproducible reference for SR-2 but does not rule out a simultaneous fault.

**Change.** Describe the pair as a diagnostic for the constraint line only. Require fresh, successfully completed fingerprint queries for the same verified target, the exact three comparisons and no other errors. Confirm the protective triggers are enabled against the known M10 schema before promotion. If these conditions cannot be established, stop. Keep the script repair in 0011.

**Decision: accepted (partly).** Confirmed: `fingerprint.sql` takes the trigger definitions, which do not contain the enabled state. The warning now has a query for it, says that the pair explains only one line, and treats missing lines and `psql` errors as real failures. Not shared: that an aborted query could look like the harmless case, because its output would lack lines, so the comparison would show more than one. A restore does not switch a trigger off by itself; the case needs a trigger that was already off when the backup was made. The query was not run, Docker was off.

### SR-13 — major — AC-9 requires an unavailable route

**Problem and evidence.** `specs/0001-religious-texts/spec.md:81` requires opening a demonstration page in a browser. `frontend/README.md:22` says all seven have no route. See also `frontend/ReligionTexts.Web/Pages/WitnessDemo.razor:1–3` and `ReligionTexts.Web.csproj:16–20` in the Web project. The round 1 disposition at `reports/spec-review.md:102` assigns disabled text to AC-5.

**Why it matters.** The production build cannot display the required demo content. Accepting the fallback page would test the wrong screen. Enabling a demo would change behavior outside scope.

**Change.** Use a routed page such as `Pages/WitnessPage.razor:1–2` with neutral data for the positive case. Keep demo text under AC-5 and check that disabled routes remain unavailable.

**Decision: accepted.** Confirmed: the seven demonstration pages have no `@page` line. AC-9 opens a witness page instead and checks that the old addresses stay unavailable.

### SR-14 — major — AC-10 conflates persistence with a deliberate change

**Problem and evidence.** `spec.md:82` includes UI language among the saved values, changes language and then requires the stored values to be kept. `frontend/ReligionTexts.Web/Services/Preferences.cs:86–106` and `wwwroot/js/preferences.js:56–67` write the new culture before reloading.

**Why it matters.** The correct implementation changes one of the four values. Checking only after the switch can also hide a lost initial language because the switch writes it again.

**Change.** First verify all four nondefault choices on initial load of the renamed app. Then select a different UI language and require the new value and translated UI after reload, the other three choices unchanged, restored focus and the same passage.

**Decision: accepted.** Confirmed in `Preferences.cs`: changing the language stores the new value. AC-10 checks the four values first and the change afterwards.

### SR-15 — major — AC-12 requires equality of request-specific data

**Problem and evidence.** `spec.md:84` requires equal response bodies for an unknown key. `backend/ReligionTexts.Application/Library/Queries/CatalogueQueries.cs:50` throws for a missing tradition. `backend/ReligionTexts.Api/Errors/ProblemDetailsExceptionHandler.cs:32–37` maps that to 404 and `Program.cs:98–101` includes the request-specific `traceId`. `scripts/backup/api-compare.js:7–16` already accounts for this difference.

**Why it matters.** Two correct images can return different error bodies. A comparison that drops the entire error body would miss a changed error contract.

**Change.** Require the expected 404 and a present, valid trace ID on each response. Exclude only the request-specific ID value from equality and compare all remaining expected fields. Preserve full equality for deterministic responses.

**Decision: accepted.** Confirmed: `Program.cs` adds a `traceId` per request. AC-12 allows only this value to differ.

### SR-16 — major — AC-7 contradicts required absent output paths

**Problem and evidence.** `spec.md:79` requires every path named by a script, rule or project file to exist. `scripts/backup/backup.sh:17–25` rejects an existing output directory. `scripts/backup/restore.sh:19–24` rejects an existing target store. `scripts/migration/m11-unify/config.example:29` names a future export directory.

**Why it matters.** The literal criterion conflicts with safe backup and restore preconditions. Creating those paths to satisfy the check prevents the scripts from running.

**Change.** Require existing tracked inputs and references to resolve after the rename, including glob matches where applicable. For generated outputs, runtime arguments and example placeholders, require the script’s own preconditions, including absence where specified.

**Decision: accepted.** Confirmed: `backup.sh` and `restore.sh` demand that their output does not exist yet. AC-7 is limited to tracked files and to patterns in rules.

### SR-17 — major — AC-13 can pass without detecting corruption

**Problem and evidence.** `spec.md:85` requires failure with a changed stored file but does not distinguish an integrity failure from a refused rerun. `scripts/backup/restore.sh:21,27–33` stops on an existing store or populated database before verifying any backup artifact. `scripts/backup/common.sh:73–84` distinguishes FAIL from STOP, and `selftest.sh:123–128` tests them separately.

**Why it matters.** Repeating the successful restore against its original target produces a nonzero result even with an intact backup. That result cannot show the changed file was detected.

**Change.** Require the intact control to pass and the mutated copy to fail specifically on the altered file’s integrity check with exit 1. An unrelated error or STOP does not count. Use a fresh eligible restore target for the negative case.

**Decision: accepted.** Confirmed: a second restore into the same target ends with STOP before any check of the files. AC-13 demands FAIL, the named check and a new target.

### Verdict of round 2
Not ready for the owner's approval because the recovery instructions can promote the wrong database and several revised criteria cannot distinguish correct behavior from failure.

### Summary of round 2
All findings confirmed, one in part. No third round: the blocker concerned `docs/releases.md`, not the spec; the scope is unchanged, and the five criteria were corrected as the reviewer proposed.
