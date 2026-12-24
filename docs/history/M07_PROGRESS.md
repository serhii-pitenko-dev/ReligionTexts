# M07 progress — Database foundation

**Created:** 2026-11-09 (Bridge run 20261109-004, task 001) · **Updated:** 2026-11-10 (task 002, correction R1; task 003, owner acceptance and deployment plan); 2026-11-12 (run 20261110-001, task 002, local deployment); 2026-11-13 (run 20261112-001, task 001: blocks M07-B and M07-C, and the publication correction; run 20261113-001, task 001: continuation after that run was superseded; run 20261113-002, task 001: the owner's acceptance of M07-B and M07-C and their local rollout); 2026-11-14 (run 20261114-001, task 001: block M07-D, §8); 2026-11-14 (run 20261114-002, task 001: block M07-E, §9); 2026-11-14 (run 20261114-003, task 001: block M07-F, §10, and the scope correction in §5); 2026-11-14 (run 20261114-004, task 001: final integrated verification, §11); 2026-11-15 (run 20261115-001, task 001: the remaining M07 work and the owner packet, §12); 2026-11-15 (run 20261115-002, task 001: the owner's acceptance and the approved descriptions, §13); 2026-11-15 (run 20261115-003, task 001: the release, §14) · Related: [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [Status](STATUS.md) · [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a) · [frontend/README](../frontend/README.md)

This is the worker's record of M07's blocks: what each one built, how it was checked, and what remains. It accepts nothing and makes no decision. The current state of M07 is in [STATUS](STATUS.md).

## 1. Block M07-A: traditions and works

**Approved scope.** The owner approved this first expanded M07 block on 2026-11-09 (Bridge run 20261109-004): traditions and works from the database through the API to the existing UI, with isolated verification and an independent review before any live deployment. Excluded from it:
- collections, classification schemes, bibliography, datings and approved descriptions;
- any change to the live database, containers, volume, image tags or source store;
- deployment, commit and push;
- new sources and corpus expansion.

**State on 2026-11-09:** implemented and verified in isolation. The independent review is pending. It is not deployed, so the running application still uses the frontend's M05 mapping, and it is not committed.

**State on 2026-11-10:** the independent review of task 001 found one defect, R1: the shared tradition list could stay in its loading state after a timeout or a malformed answer. Task 002 corrected and verified it ([Correction R1](#correction-r1-task-002-2026-11-10)). The re-review is pending. Still not deployed and not committed.

**Owner acceptance, 2026-11-10.** The independent re-review (REVIEW-002) closed R1 and recommended acceptance ([its checks](#independent-re-review-2026-11-10)). On the same day the owner accepted block M07-A in the project conversation: «Принял, продолжаем.» The acceptance covers the reviewed implementation block only:
- it does not complete M07 (§5);
- it authorizes no deployment, live migration or seed, and no commit or push;
- M07-A is not deployed (the running application still uses the M05 mapping) and not committed.

A deployment runbook for the owner's review is in [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md). It has not been executed.

**State on 2026-11-12:** deployed to the local stack by run 20261110-001, task 002, under the owner's authorization of the local rollout. The running application now reads the traditions and the work association from the catalogue API. Not committed or pushed ([record](#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12)).

*Correction of 2026-11-13 (run 20261112-001):* M07-A has since been committed and pushed, after the owner's publication authorization of 2026-11-12 ([last section](#independent-rollout-review-and-publication-authorization-2026-11-12)). It is commit `d5625650bc2902364ff5b6d526a09e671564238b` on `main` ("feat: catalogue traditions and work associations from the database (M07-A)", 2026-11-12), and the local `origin/main` ref equals it (read on 2026-11-13 without a fetch). The statements in this file that M07-A is "not committed" or "not committed or pushed" describe the state of their own dates and are kept as written.

## 2. What was built

| Layer | Change |
|---|---|
| Domain | `Library/Tradition.cs`: a key, at least one name with at most one per language, a decision reference and a record time. `Library/WorkTraditionAssociation.cs`: a work, a tradition, the origin `Editorial`, a decision reference and a record time, with no role |
| Infrastructure | `TraditionConfiguration.cs` and the migration `20261109220020_CatalogueTraditions`: the tables `tradition`, `tradition_name` and `work_tradition_association`, and three indexes. It is additive only. `JsonCuratedCatalogueSource.cs` reads the curated record strictly |
| Application | `RecordCuratedTraditions` and `RecordCuratedWorkAssociations` record the curated file: they add what is missing, never overwrite, and write nothing on any conflict or missing key. The queries `GetTraditions`, `GetTradition` and `GetWork` apply the existing rights filter. `LocalizedValues` holds the language fallback that the work titles already used |
| Api | `GET /api/traditions`, `GET /api/traditions/{key}`, `GET /api/works/{key}`; the CLI verb `catalogue traditions` / `catalogue associations`; `Curation/Library/catalogue.json` |
| Web | The home page, the navigation, the tradition page and the reader's breadcrumb read the API. `TraditionCatalog.cs` (the M05 mapping) is deleted. `TraditionPresentation.cs` keeps only symbols, order and URLs, and the new `TraditionDirectory` shares one tradition request. Four new UI strings in en, uk and ru cover the loading, empty and failure states and the editorial-assignment note |
| Scripts | `scripts/smoke.ps1` checks the catalogue routes. It also takes `-ComposeFile`, `-EnvFile`, `-WorkKey` and `-TraditionKey`, so that `-Import` runs in the project under test |

The behaviour, the routes and the command order are in [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a). The UI is described in [frontend/README](../frontend/README.md).

**The curated content.** The record holds `buddhism` and `christianity` with their en, uk and ru names, and the association `john` → `christianity`. All of it has the origin `Editorial`, and its decision reference cites the owner's approval of this block. The names are the M05 UI names, carried over unchanged. The association is the one the M05 mapping made. The tradition introductions stay unapproved UI drafts (D-051); the catalogue holds no description.

## 3. Verification (2026-11-09)

**Environment.**
- The image `religiontexts-api:verify-m07a-20261109` (`sha256:7e82c8d0c8e563c09e70a6be2054c5226d6df3865fb09794cd5b7c00a2df6b03`) was built with `docker build -f backend/Dockerfile` from the working tree. It ran only in the Compose projects `rtm07a-fresh`, `rtm07a-upgrade` and `rtm07a-revoke`.
- Each project had its own volume, a loopback port (18471–18473), a dummy password and a copy of the source package. They used the repository's Compose file unchanged, with an override file (the image tag) and an env file kept in the evidence folder.
- The resolved Compose configuration of each project was checked before start, with secrets redacted. It referenced no live volume, image tag, port or store.
- The live database was only read: fingerprints of its 15 tables, its schema objects and identifiers, and a `pg_dump`, all in read-only transactions.
- The evidence is kept in `data/verification/20261109-004/` (gitignored, local only).

**Results.**

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors. `dotnet sln list` shows exactly five projects. No package changed |
| Migration SQL | Only `CREATE TABLE` ×3, `CREATE INDEX` ×3 and the history row. No `ALTER` or `DROP` of an existing object, no extension, trigger or function. `has-pending-model-changes`: none |
| Fresh database | Readiness 503 with both migrations pending, `migrate` applied both, readiness 200, and a second `migrate` had nothing to do. `catalogue associations` before anything existed named the missing work and tradition and wrote nothing. `catalogue traditions` recorded 2 traditions and 6 names without any work; repeated, it was `Unchanged` |
| Refusals, each with nothing written (row checksums unchanged) | A changed name together with a new tradition in one file; a changed decision reference; a malformed file; two names in one language; a changed association; an unknown work; a valid new association together with an unknown work. The last case shows that a refused batch writes none of its valid entries either |
| Import on the fresh database | The registration rows were copied from the live database's data-only dump; the 7 tables' fingerprints matched live. Import result: `Succeeded`, 21 chapters, 879 verses, the expected content digest. Before `catalogue associations`, Christianity listed no work and John had no tradition; after it, `john → christianity`, and the repeat was `Unchanged` |
| Upgrade from a copy of the live database | The restored copy equalled the live baseline (fingerprints, identifiers, schema objects). Readiness 503 with one pending migration. After `migrate` and after `catalogue traditions` and `catalogue associations`, all 15 original tables were identical to live. The schema gained only the three new tables, and every trigger and function definition was unchanged |
| Smoke | 45/45 on the fresh and on the upgraded copy, with `-Import`: all 879 verses identical to the source, and the repeat import `Unchanged` with the same revision. On the upgraded copy the only change to the original tables was one `unchanged` import run |
| Revocation (`rtm07a-revoke`) | `rights revoke ebible-russyn PrivateReading` on a separate migrated, seeded copy. Christianity then listed no work, `GET /api/works/john` and the version answered 404, `GET /api/text-versions` returned an empty list, and the catalogue rows stayed. In the browser the tradition showed its empty state and the reader and `/works/john/read` showed that no text is available |
| Browser | Run 3: 243/243. Chrome 157 (headless), playwright-core 1.56.1 from a tools folder outside the repository, each case in a new context. Covered: home → tradition → reader in en, uk and ru at 1440×900 (light) and 360×780 (dark); names and order from the API; draft markers; Buddhism's empty state; deep links and reload; switching the language in the reader; the breadcrumb link; unknown key; rendered verses equal to the API (keys and counts only were reported); the revoked copy; and, with intercepted answers, the loading, empty, failure-and-retry and fallback-name states and the breadcrumb without exactly one tradition. No console, page or network problem |
| Logs | All lines of the three APIs were JSON with no exception field. The only Error entries were the expected 503 readiness answers before `migrate` |
| Live resources | Unchanged after all checks: the same two containers (IDs, image, start time, 0 restarts), the image tags `local`, `m06-20261109` and `rollback-m05-20261105`, the volume `religiontexts_pgdata`, all 15 table fingerprints, the schema objects, the migration history (`InitialSlice` only) and the source files' SHA-256. The live `/api/traditions` answers 404, as it should without M07-A |

**Harness corrections, with the failed runs kept.**
- Four conflict runs never started: the shell rewrote the env file path. Fixed and rerun.
- Browser run 1 (109/122):
  - the `header` selector matched the app bar;
  - the read button's URL pattern omitted `/1?auto=…`;
  - `unroute` received a new matcher, so the failure route stayed.
- Browser run 2 (214/222):
  - the language menu items are `menuitemradio`;
  - the empty-catalogue check ran before the app had rendered.
- One run 3 screenshot caught the narrow drawer mid-transition. A settled screenshot showed it in place.

None of these was an application defect.

### Correction R1 (task 002, 2026-11-10)

**The finding.** The independent review of task 001 (REVIEW-001, 2026-11-10) found this by reading the code; it did not run it. The shared tradition list could stay in its loading state for good.
- `ReaderApi` turned only `HttpRequestException` into a result. Two other outcomes escaped as exceptions: HttpClient's timeout (a `TaskCanceledException` that the caller did not request) and a success response whose body is not the expected JSON (`JsonException`).
- `TraditionDirectory.LoadAsync` set `Current` to null before the request and published nothing when it threw.
- The home page and the navigation start the request without awaiting it.
- `GetAsync` decided by `Current`, which was still null, so it returned the same faulted task again. Neither view offered Retry.

**The fix: two files, nothing else.**
- `Services/ReaderApi.cs` changes two cases:
  - An `OperationCanceledException` is caught only when the caller's token was not cancelled. It becomes *unreachable*, like a refused connection.
  - A `JsonException` while reading a success body becomes *failure* with the status code, as a `null` body already did.

  The caller's own cancellation still propagates, so a page that changes route or is left drops its request without an error state, as before. No other exception is caught. Error statuses, Problem Details trace IDs and the default 100 s timeout are unchanged.
- `Services/TraditionDirectory.cs`: `GetAsync` decides by the request itself. It reuses a request in progress or one that delivered the list. After any other end, including a request that threw, it starts a new one.

The other pages that use `ReaderApi` (library, work entry, reader, tradition page) now also show their existing *unreachable* or *failure* state for a timeout or a malformed success body. Before the fix, the exception reached the page and was not handled.

**Checks.**

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors. `dotnet sln list`: the same five projects. No package changed |
| Offline harness | A temporary console program, kept outside the solution and using no packages. It compiles `ReaderApi.cs`, `TraditionDirectory.cs` and the contract sources from the repository and sends their requests to a scripted `HttpMessageHandler`. Only the harness uses a 250 ms timeout. Its 20 checks cover:<br>• each outcome of one request: timeout, truncated JSON, an HTML page, JSON of the wrong shape, a valid list, `null`, 404 and 500 Problem Details, 503 with plain text, a refused connection, and caller cancellation during and before the request;<br>• the shared directory with two views: timeout → error in both → Retry → the list in both; a later view requests again after a failure; the list stays shared after success; malformed JSON → error → Retry; an unexpected exception propagates and its task is not reused; leaving one view does not cancel the request for the other.<br>Against a copy of the pre-fix files it passed 12/20 and failed exactly the R1 cases (A1–A4, B1, B4, B5, B7). With the fix it passed 20/20 |
| Browser, before the fix | Image `religiontexts-api:verify-m07a-20261109` (task 001) in `rtm07a-upgrade`: 13/16, which reproduces R1. Two cases left the home page and the navigation in loading:<br>• `/api/traditions` left unanswered: still loading after 130 s, although the browser showed that HttpClient had aborted the request;<br>• a 200 answer with an HTML page or truncated JSON |
| Browser, after the fix | The new verification image `religiontexts-api:verify-m07a-r1-20261110` (`sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`), built from the working tree and run in the same project: 31/31.<br>• Unanswered request: after 100.5 s the home page showed "Cannot reach the ReligionTexts server." and the navigation "Could not load the traditions.", each with Retry. Retry in the navigation filled both.<br>• A 200 HTML page (en) or truncated JSON (uk): the failure state in both views. Retry on the home page, or in the navigation, filled both.<br>• A 500 (ru): still the failure state with Retry.<br>• Leaving a tradition page while its request was pending, for another tradition or for Home: the browser aborted that request and no error appeared.<br>No console, page or network problems |
| Smoke | `scripts/smoke.ps1 -BaseUrl http://127.0.0.1:18472`, without `-Import` (read-only): 42/42, with all 879 verses identical to the source |
| API log | 490 lines, all Information, with no exception field |
| Live resources | Unchanged between the snapshots before and after: the two live containers kept their IDs, images, start time and 0 restarts. The image tags `local`, `m06-20261109` and `rollback-m05-20261105` and the volume `religiontexts_pgdata` are also unchanged. Live `/api/traditions` still answers 404. Docker, with the live containers, had started at 11:04 UTC, before this task began; the task did not start, stop or change them |

**Isolation and evidence.**
- Before the start, the resolved configuration (secrets redacted) was checked. It named the project `rtm07a-upgrade`, the volume `rtm07a-upgrade_pgdata`, the port 127.0.0.1:18472 and verification image tags only.
- The stack was started with `--no-build` and ran only `postgres` and `api`. The tools profile was not used, so nothing was migrated, seeded or imported.
- The evidence is in `data/verification/20261109-004/task002/` (gitignored, local only): the harness sources and logs, the browser script with its results and screenshots, the compose override and redacted configurations, the image build log, the API log, and the live snapshots before and after.
- To rerun the offline harness without Docker: `dotnet run --project data/verification/20261109-004/task002/harness/R1Harness.csproj`.

**Changes to the test resources.**
- New image tag: `religiontexts-api:verify-m07a-r1-20261110`.
- In `rtm07a-upgrade`, the `api` container was recreated on that image. Both of its containers are stopped again. Its database only received GET requests.
- `rtm07a-fresh` and `rtm07a-revoke` were not touched.

**Limits of the correction.**
- An exception that is not an HTTP outcome (a defect) is deliberately not turned into an error state. The views then stay in loading until another page asks for the list or the app reloads. The failed request is no longer reused.
- In the browser, only the R1 states and the tradition page's cancellation were checked. The other pages' timeout and malformed-body states were checked only at the client level, in the harness.
- Task 001's 243-check browser matrix was not rerun, and neither were the fresh and revoked stacks.

### Independent re-review (2026-11-10)

The reviewer's own checks after task 002, as recorded in REVIEW-002 (kept outside the repository). The reviewer found no remaining mandatory finding and recommended accepting M07-A.

| Check | Reviewer's result |
|---|---|
| Build | `dotnet build ReligionTexts.sln --no-restore`: 0 errors, 0 warnings |
| Offline harness | Task 002's saved harness, rerun: 20/20. A first attempt with `--no-restore` did not start, because the temporary project had no `project.assets.json`; a plain `dotnet run` restored it. No product dependency changed |
| Smoke | `scripts/smoke.ps1` against `rtm07a-upgrade` (image `verify-m07a-r1-20261110`), without `-Import`: 42/42. It covered the tradition routes in en, uk and ru, John, the empty Buddhism, errors, provenance and rights, the source package's SHA-256, and all 879 verses identical to the source |
| Browser | Task 002's R1 script, run and assessed by the reviewer: 31/31 in Chrome 157. The real application timeout ended after 100.5 s; both views left loading, and Retry restored both |
| Data | A current comparison of the live database and the test copy, with `default_transaction_read_only=on`: 14 of the 15 original tables identical. The only difference is `import_run`, with 7 rows live and 8 in the copy: the expected log row of task 001's repeat import. No text or rights differ |
| Schema | No line of an existing object removed or changed. The 42 added lines all belong to the three catalogue tables and their constraints and indexes. The existing functions and triggers are unchanged |
| Live and repository | Live `/api/traditions` answers 404 (not deployed). `M06_ACCEPTANCE_REPORT.md` kept its SHA-256 `ADD8D500…`. `git status` showed 47 entries, as before |

The reviewer's limits:
- Task 001's 243-check browser matrix, the fresh database and the first application of the migrations were not repeated; REVIEW-001 had checked their evidence and code.
- The browser script was the worker's, run and assessed independently.
- Unexpected exceptions are deliberately not hidden by a general catch, and the reviewer does not count this as a remaining defect.

### Read-only checks for the deployment plan (task 003, 2026-11-10)

Task 003 recorded the acceptance and prepared [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md). It changed no code, image tag, container, volume or database. Its checks, all read-only:

| Check | Result |
|---|---|
| Image identities | `verify-m07a-r1-20261110` = `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`, created 2026-11-10T11:14:52Z. `local` = `m06-20261109` = `sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`. `rollback-m05-20261105` = `sha256:18b5a0e1f4d1b3cbc18074a1bc5741a1459cb14aa375ec0bd79c18aacd011203` |
| Commands in the images | `help`, run in throwaway containers without a network: the candidate lists `catalogue traditions` and `catalogue associations`; the live `local` (M06) does not |
| Source parity | Only `frontend/README.md` changed among the build inputs after the candidate was created. `Curation/Library/catalogue.json` has the same SHA-256 in the repository and the image. *Task 004:* this is evidence of parity, not proof; the plan therefore pins the image ID |
| Live Compose configuration | Resolved with secrets redacted: `api`, `migrate` and `cli` use `religiontexts-api:local`, and `postgres` is pinned by digest on `religiontexts_pgdata`. `backend/.env` holds `POSTGRES_PASSWORD` and `API_PORT` (values not read) |
| Live database | Read in a read-only transaction: fingerprints, identifiers and schema objects equal task 001's baseline of 2026-11-09. Only `InitialSlice` is applied. Readiness is 200, and `/api/traditions` answers 404 |
| Dump listing | `pg_restore --list` of task 001's live dump, in a throwaway container without a network: 117 entries, 16 of them table data (the 15 tables and the migration history). The plan's step 2 uses the same check |
| Compose features | Compose v5.1.0 supports every flag the plan uses (`config --images`, `up --wait --no-deps --no-build --force-recreate`, `run --rm --no-deps`) |

The evidence is in `data/verification/20261109-004/task003/` (gitignored).

### Deployment plan corrected (task 004, 2026-11-10)

The review of task 003 asked for corrections to [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) before any execution. Task 004 changed documentation only. It ran no deployment step, and it built, tagged, started, migrated, recorded and committed nothing.

| Correction | What the plan does now |
|---|---|
| Failure status | Each step is one block run with `set -euC -o pipefail`. Every mutation goes through `logrun` or `capture`, which log the real exit status (`exit=N`) and return it. Nothing is piped through `tee`. Expected differences are compared exactly, and zero matches of a pattern is a result, not an error. `catalogue traditions` and `catalogue associations` run in separate blocks: the second needs the first's marker, and the first's marker needs the database state it should produce |
| Blocks run inside `if`, `!`, `&&` or `\|\|` | Found while testing: there bash ignores `set -e`, so a failed command would not stop the block. Each block now starts with `errexit_guard`, which detects this and stops |
| Backup | A new attempt folder for each run, refused if it exists; files never overwritten (noclobber). The dump is taken only in the pre-change state and is checked for size, hash, listing and an isolated restore before the first live change. It is then made read-only. A resumed run keeps the first attempt's backup as its baseline and refuses a new dump |
| Failure states | Each catalogue command is atomic; the pair is not. A non-zero exit can follow a commit, so the state is read before any retry. Committed rows stay and are never deleted automatically. An unexpected fingerprint change leads to containment and a report, never to an automatic restore |
| Authorization | One combined authorization is proposed for the local rollout: the rehearsal, the backup and its restore check, the deployment, the checks, and API-only rollback or containment if a gate fails. It excludes any database restore. Commit and push can be authorized separately |
| Claims | Full image and SQL hashes. Parity is stated as evidence, not proof. The staged diff must be read in full; a search for secrets is no proof. The proposed commit message has no model-authorship trailer |

**What was tested.** A shell harness extracted the plan's 14 code blocks verbatim and ran them against mocks of `docker`, `curl`, `powershell.exe` and `git`. Shims on `PATH` would have blocked any real call, and none was reached. The mocks used the rehearsal's real snapshots before and after the migration. 147 of 147 checks passed, in 25 scenarios:
- all blocks passing, and a repeat of a passed block refused in the same attempt;
- the old patterns (`| tee`, `; echo`) hiding a failure, and the new ones not;
- `pg_dump` failing, an empty dump, a failed listing, a failed restore, a backup changed after verification, an existing restore volume, an existing attempt folder, a release tag that already points elsewhere;
- `migrate`, `catalogue traditions` and `catalogue associations`, each failing before and after its commit, with a resumed run completing from the original backup;
- a fingerprint change (containment, no restore), containment that cannot stop the API (the block fails but still records the state), a failed API switch, a failed smoke and an API error log (API-only rollback);
- a database not in its pre-change state on a first attempt, an unknown state on a resumed one, and the rehearsal's isolation and readiness gates;
- blocks run inside `if`, `!` and `&&`, stopped by `errexit_guard`.

Separately, the guard was run in 16 calling contexts, in non-interactive and interactive bash 5.2. In all 14 with a failing command, the block never reached its marker (10 stopped by the guard, 4 by `set -e`), and the 2 correct blocks ran normally.

This tests the plan's shell logic only. It does not show that a real deployment would succeed: no real backup, restore, container, tag, migration, catalogue command or smoke ran. The evidence is in `data/verification/20261109-004/task004/` (gitignored): the harness, mocks and runs (the last run, `run-20261110T132209Z`, is the one reported; the earlier ones show the `set -e` finding), the guard's context checks, and the Compose image list.

### Authorized rollout, run 20261110-001: stopped at the pre-flight (2026-11-10)

On 2026-11-10 the owner authorized the combined local rollout ("Выполняй."), without commit or push. Bridge run 20261110-001 started it from the reviewed plan, SHA-256 `70593f1fa4571f41bc878f2b3a7f9f3abe8855cb6399bb5dce90ab06c7811643`. A read-only copy of that plan is kept with the evidence.

**What happened.**
- A read-only baseline matched task 003's: only `InitialSlice` applied, no catalogue tables, `/api/traditions` 404.
- The attempt folder `backups/m07a-deployment/attempt-20261110t141934z` was created.
- Step 0, the read-only pre-flight, stopped at its readiness check (`STOP: curl failed: http://127.0.0.1:8080/health/ready`), although the API answered 200.
- **Cause: a defect in the plan.** The prelude exports `MSYS_NO_PATHCONV=1`, so `http_is` passes the literal path `/dev/null` to the native Windows `curl.exe`. curl cannot write there and exits 23. Every later block uses `http_is`, so none could pass. The mock harness replaces curl, so it could not catch this.
- A fix of one argument (`-o NUL`) was checked read-only against the readiness endpoint and works. It changes the approved, hash-pinned plan, so it was **not applied**. It awaits the owner's review.

**Not run.** The rollback rehearsal, the backup and its restore check, the tags, the migration, the catalogue commands, the API switch and the checks after it.

**State afterwards** (compared with the baseline): nothing live changed.
- The live containers keep their IDs, start time (2026-11-10T11:04:43Z) and 0 restarts. `religiontexts_pgdata` is unchanged.
- No image tag was added or moved. `local` is still M06, `sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`.
- The fingerprints, identifiers, schema objects, migration and catalogue state and the source-file hashes equal the baseline. `git status` is unchanged.
- The failed attempt folder stays as it is: the approved plan copy and `00-compose-images.txt`, with no backup.

The evidence is in `data/verification/20261110-001/` (gitignored): the baseline, the block runs, the diagnosis, the proposed fix, and the state after the stop.

*2026-11-12:* the fix was applied as an erratum to the plan, and task 002 completed the rollout (next subsection). The text above keeps the wording of 2026-11-10.

### Authorized rollout, run 20261110-001, task 002: deployed (2026-11-12)

The owner told the reviewer «Продолжай» after it explained that it would check the one-argument fix independently and continue without asking for approval again (task 002's prompt). Task 002 applied the fix as an erratum to the plan and ran the plan under the same authorization. **Block M07-A is deployed to the local stack. It is not committed or pushed.**

**The plan version executed** has SHA-256 `219d6b297137fa464e796c28ff9ec909f9ea46a8b43ffe47b49f60685c712de4`. It is the reviewed plan (`70593f1fa4571f41bc878f2b3a7f9f3abe8855cb6399bb5dce90ab06c7811643`) with the erratum:
- In `http_is`, `-o /dev/null` became `-o NUL`, and the plan gained the erratum paragraph. Nothing else differs.
- Of the plan's 14 shell blocks, only line 37 of the prelude differs.
- A read-only copy is `data/verification/20261110-001/rev2/M07A_DEPLOYMENT_PLAN.erratum.md`. The lifecycle note added to the plan after the run changes the repository file's hash, so that frozen copy is the version that ran.

**Docker restart before the run.** Docker and the host restarted at 2026-11-12T19:55:01Z, outside this task.
- Both live containers kept their IDs and are healthy with 0 restarts. Their start time moved from 2026-11-10T11:04:43Z to 2026-11-12T19:55:01Z.
- A new read-only baseline equalled task 001's in the fingerprints, identifiers, schema objects, migration and catalogue state, source-file hashes, volume, tags and `git status`.
- So 19:55:01Z is the reference for "PostgreSQL was not restarted" below.

**Steps.** The attempt folder is `backups/m07a-deployment/attempt-20261112t200103z` (gitignored). Every block ended with exit code 0, and every gate passed.

| Step | Time (UTC) | Result |
|---|---|---|
| 0 Pre-flight | 20:01:08–20:02:12 | The state before the change: only `InitialSlice` applied, no catalogue tables, `/api/traditions` 404 |
| 1 Rollback rehearsal | 20:02:18–20:02:32 | In `rtm07a-upgrade` (its own volume, loopback port 18472), the M06 image on the migrated copy answered readiness 200, text versions 200, reader 200 and `/api/traditions` 404. Both containers were stopped afterwards |
| 2 Backup | 20:02:39–20:02:41 | `01-live-before-m07a.dump`: 102,632 bytes, SHA-256 `9bb8c6bc364dfc649feb3ed66f032919a8ab15dff52677beadee402f6414f484`, read-only. It lists 113 objects (16 of them table data), the same objects as the dump of 2026-11-09 |
| 2 Restore check | 20:02:57–20:03:05 | Restored in one transaction into the disposable project `rtm07a-dc-20261112t200103z` (no published port, dummy password). Its fingerprints, identifiers and schema objects are identical to the live pre-change snapshot. The project was stopped |
| 3 Tags | 20:03:17–20:03:19 | `rollback-m06-20261109` → M06 and `m07a-20261110` → candidate were created, and `local` was moved to the candidate. The live `api` was still M06 |
| 4 Migrate | 20:03:32–20:03:34 | "Applying 1 migration(s): 20261109220020_CatalogueTraditions". The identifiers gained exactly one line, the migration row. The schema gained 42 lines, all for the catalogue tables |
| 5a Traditions | 20:03:47–20:03:49 | `Recorded`: `buddhism`, `christianity` (2 traditions, 6 names) |
| 5b Associations | 20:04:02–20:04:05 | `Recorded`: `john → christianity` |
| 6 API switch | 20:10:09–20:10:16 | Only `api` was recreated, on the candidate. It became healthy |
| 7 Checks | 20:10:32–20:10:36 | All gates passed, including the smoke |

The gap between steps 5b and 6 comes from a worker error, described below.

**State afterwards** (compared with the pre-change snapshot):
- **Migration and catalogue.** Before: 0 catalogue migrations, no catalogue tables, no rows. After: `migration|1`, `catalogue_tables|3`, `tradition|2`, `tradition_name|6`, `association|1`.
- **Original data.** The fingerprints of the 15 original tables are identical after steps 4, 5a, 5b and 7, and at the final read. The identifiers differ by the migration row only. The source-file hashes are unchanged.
- **Containers.** `api` is now container `202158bc89d22671c76560193b1dbc4b0d1c1e066538c59f17fe2b54275e03d4` on the candidate image `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`.
  - `postgres` keeps container `fc71d37474ceb57b3c4948a1ddc1cb38695749b1ca8698d1ad39aaa7e70cf01b`, its image and its start time 2026-11-12T19:55:01.057Z, with 0 restarts.
  - The volume `religiontexts_pgdata` (created 2026-10-26T09:26:32Z) is unchanged.
- **Tags.**
  - `local` = `m07a-20261110` = `verify-m07a-r1-20261110` = the candidate.
  - `rollback-m06-20261109` = `m06-20261109` = M06 (`sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`).
  - `rollback-m05-20261105` and `verify-m07a-20261109` are unchanged.
- **Logs.** The API logged no record at Error or Critical level. At the final read it had 581 lines, with no warnings either.

**Interruption during the switch.** A read-only poller requested `/health/ready` back to back, every 60–90 ms, while step 6 ran.
- No request got an error status.
- Four requests, started from 20:10:10.413 to 20:10:10.623Z, got no response.
- The next request, started at 20:10:10.757Z, got 200 after about 1.7 s.
- So readiness was unavailable or delayed for at most about 2.1 s, between the request starts at 20:10:10.326Z and 20:10:12.466Z. The poll cannot resolve it more finely.

**Checks after the switch (the worker's).**
- **Step 7.** Liveness and readiness answered 200. The 12 catalogue routes (the tradition list, Christianity, Buddhism and John, each in en, uk and ru) answered and were saved. The snapshot, source hashes and log gates passed.
  - `scripts/smoke.ps1` without `-Import`: **42/42**, with all 879 verses of John identical to the source.
- **Browser.** Installed Chrome 157 ran headless, through playwright-core, at `http://127.0.0.1:8080` in en, uk and ru: **70/70 checks**. The clipboard was not used. Each language covered:
  - home: two tradition cards and the navigation with the catalogue's names;
  - home → Christianity: John listed with its title, the editorial note, the breadcrumb;
  - John, chapter 1: the breadcrumb *Home › Christianity › Gospel of John › Chapter 1* with a link to the tradition, and verse 1 of the source;
  - the same after a refresh, and from a deep link to `/read/synodal-john/1`;
  - Buddhism: its empty state, also after a refresh;
  - no console error or warning, page error, failed request or HTTP error.

**Worker error during step 6, with no effect.** The first launch of the poller wrapper, at about 20:04:24Z, was a one-line command whose trailing `&` sent the whole command chain to the background, its variable assignments included.
- The foreground wait loop then read an empty path and never ended, so the step-6 block was never called; `runs.log` has no step-6 entry before 20:10:09Z.
- The background poller recorded 4,719 answers, all 200, until the command was stopped at about 20:09:35Z. `api` was still M06 afterwards.
- Its files are kept with the suffix `ABORTED-harness-bug`. Step 6 then ran once, through a corrected wrapper script.

**Resources afterwards.** Nothing was removed, and no `down` ran.
- Added by this task, all stopped: the project `rtm07a-dc-20261112t200103z`, with its container, volume and network, and the tags `rollback-m06-20261109` and `m07a-20261110`.
- The rehearsal recreated the stopped `rtm07a-upgrade` `api` container on `religiontexts-api:m06-20261109`, then stopped the project again.
- The failed attempt folder of 2026-11-10 stays as it is.

**Not done.** No commit, push, staging, package update, rebuild, import, acquisition, rights change, cleanup or restore. The `WebAssembly.Server` advisory stays a separate item (§4). M07 is not complete (§5).

The evidence is in `data/verification/20261110-001/rev2/` (gitignored):
- the baseline, the frozen plan and blocks, `runs.log`, the poll and its reading;
- the note on the aborted wrapper, the step-7 console, the browser script, results and screenshots;
- the final state and resource inventory.

The step outputs, the dump and its listing are in the attempt folder.

## 4. Limits and open points

- **Review and deployment.** The independent review has not happened. The live database is not migrated or seeded, and the running image is unchanged. Deploying would need `migrate`, `catalogue traditions`, `catalogue associations` and a new image, each authorized separately (superseded by the task-004 note below). *2026-11-10:* the review asked for correction R1, made in task 002. The re-review is pending. Nothing is deployed. *2026-11-10, later (task 003):*
  - The re-review closed R1, and the owner accepted M07-A.
  - The deployment is prepared in [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) but not executed.
  - *Corrected in task 004:* the owner's authorization is still needed, but not one per step. The plan proposes one combined authorization for the local rollout: the isolated rollback rehearsal, the backup and its restore check, the deployment, the checks, and API-only rollback or containment if a gate fails. It excludes any database restore. Commit and push can be authorized with it or separately. The acceptance is not that authorization. The rehearsal and the backup change no live resource; the live changes need a run whose goal includes deployment.
  - *2026-11-12:* deployed to the local stack under the owner's authorization of the local rollout (run 20261110-001, task 002; [record](#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12)). Not committed or pushed; that needs its own authorization (plan §7). *2026-11-13:* committed and pushed as `d5625650` after the authorization of 2026-11-12 ([correction](#1-block-m07-a-traditions-and-works)).
- **Vulnerable package (found during this block).** On 2026-11-09, `dotnet list package --vulnerable` reported `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13, a top-level package of the Api, as High ([GHSA-g27p-qf6j-c96c](https://github.com/advisories/GHSA-g27p-qf6j-c96c)). The image build printed it as NU1903. M07-A changed no package, and the running M06 image has the same version. Whether and when to take a servicing update is the owner's decision. *2026-11-10, a separate note:*
  - The review cites Microsoft's updated advisory ([dotnet/aspnetcore GHSA-g27p-qf6j-c96c](https://github.com/dotnet/aspnetcore/security/advisories/GHSA-g27p-qf6j-c96c), clarified on 2026-10-25). It names 10.0.14 as the fixed version and describes a Blazor debugger scenario. The worker did not check the advisory independently.
  - The image build for task 002 again printed NU1903.
  - Task 002 changed no package.
  - As the review describes it, the advisory concerns the Blazor debugger, not an established failure of the reader. Deploying the candidate would not change this exposure, because the live M06 image has the same version. Task 003 changed no package.
  - *2026-11-12:* the deployed candidate has the same version, so the exposure is unchanged. Run 20261110-001 changed no package; the update stays a separate item.
- **The data model is deliberately small.** An association has no role (LIB-04 roles are not modelled). Recorded rows cannot be changed or removed by any command, so a correction needs a later decision and design. `notInCuratedFile` only reports such rows.
- **Language review.** The uk and ru names have had no native-speaker review (L10N-15).
- **Delegated default.** The UI orders traditions by localized name (OQ-23); the API orders them by key.
- **Verification resources left in place.** The stopped projects `rtm07a-fresh`, `rtm07a-upgrade` and `rtm07a-revoke`, their volumes and networks, and the image `religiontexts-api:verify-m07a-20261109`. Removing them is the owner's call. *2026-11-10:* also the image `religiontexts-api:verify-m07a-r1-20261110`. The stopped `rtm07a-upgrade` `api` container now uses that image. *2026-11-12 (run 20261110-001, task 002):* the rollback rehearsal recreated that container on `religiontexts-api:m06-20261109` and stopped it again. Added and stopped: the project `rtm07a-dc-20261112t200103z` with its container, volume and network. The failed attempt folder `backups/m07a-deployment/attempt-20261110t141934z` and the attempt folder of the rollout are also kept.

## 5. What M07 still needs

M07-A does not complete M07. Still to do, each only when separately approved:

*2026-11-13:* collections (M07-B) and reference schemes with segment locators (M07-C) are now implemented and verified in isolation, not yet reviewed or deployed (§6). For them, acceptance 1 was checked in isolation: their migrations apply on an empty database, on a restored copy of the M07-A database, and in two steps through the intermediate M07-B state. The other items below remain.

*Later on 2026-11-13 (run 20261113-002):* M07-B and M07-C were independently reviewed, accepted by the owner and deployed to the local stack (§7). Their migrations were applied on top of `CatalogueTraditions` on the live database. They are not committed. M07 is still not complete: classification schemes, bibliography, datings, approved descriptions and the remaining DOMAIN_MODEL §5.8 tables remain, and M07-D onward are not started.

*2026-11-14:* bibliography and citations (M07-D, §8) and work dating hypotheses (M07-E, §9) are implemented and verified in isolation, not accepted or deployed; M07-D was independently reviewed without blocking findings. Dating of collections, witnesses and publications, classification schemes, the remaining §5.8 tables and the editorial descriptions (M07-F) remain.

*Correction of 2026-11-14 (run 20261114-003):* the note above overstated what remains. DOMAIN_MODEL §5.8 (D-093) gives M07 `DatingHypothesis` for works only; witnesses and hands are M08, and PERSISTENCE_DESIGN gives `dating_hypothesis` "M07–M08". "Classification schemes" entered this list from the M07-A goal's exclusion list (§1); neither ROADMAP M07's scope nor §5.8 names them, and classification is M12. The M07 tables §5.8 lists all exist in the working tree with M07-D and M07-E. The editorial descriptions (M07-F) are built (§10), but no wording is approved. The facts for M07's final verification, including the tables PERSISTENCE_DESIGN marks "M07" beyond §5.8 and acceptance 3, are in [M07F_DESIGN_VERIFICATION §6](M07F_DESIGN_VERIFICATION.md#6-limits-and-what-remains); the owner decides M07's acceptance.

- tradition descriptions approved by the owner, seeded with *editorial* markers (acceptance 4, LIB-19);
- collections, classification schemes, bibliography and datings;
- references and the remaining DOMAIN_MODEL §5.8 tables, with the M03 sample records (acceptance 3);
- `pg_trgm` and `btree_gist`: the live and verification databases list both as available (1.6 and 1.8) but not installed, which matches acceptance 2. Each is enabled by the migration that first uses it;
- migration checks that build on each other: every later block applies on top of `CatalogueTraditions` and on an empty database (acceptance 1).

## Independent rollout review and publication authorization (2026-11-12)

Codex independently verified the deployed M07-A image: smoke 42/42 (all 879 verses identical to the source), browser journeys 70/70 in en/uk/ru, and the fingerprints of all 15 original tables unchanged. The backup SHA-256 matches the deployment record; the saved isolated-restore snapshots match the pre-change snapshots. The restore and API switch were not repeated during this review.

Bridge run 20261110-001 is closed. Task 002 was reconciled with outcome `blocked` solely because the original worker disconnected and its replacement could not publish the result under the old claim. The successful worker report remains in `data/verification/20261110-001/rev2/task002-report.md`; the rollout itself is complete and independently verified. No deployment was repeated to fix the task status.

After this review, the owner explicitly approved committing and pushing the reviewed M07-A changes, including the preserved M06 acceptance record, to `origin/main`. Earlier statements that publication still requires authorization are historical. This authorization does not complete M07 or authorize M07-B implementation. Publication is performed separately from deployment; the running image is not rebuilt.

## 6. Blocks M07-B and M07-C: implemented and verified in isolation (2026-11-13)

**Approved scope.** The owner-approved goal of Bridge run 20261112-001 (2026-11-12) covers M07-B (collections) and M07-C (reference schemes and segment locators), ready for independent review. It excludes M07-D onward, generic classification or canon systems, search, corpus expansion and any live change, and it authorizes no deployment, staging, commit or push.

**State on 2026-11-13:** implemented in the working tree and verified in isolated Compose projects. Not reviewed, not accepted, not deployed, not committed. The live stack still runs M07-A, and its database was only read; the final read-only snapshot equals the baseline.

*Later on 2026-11-13:* independently reviewed, accepted by the owner, and deployed to the local stack in run 20261113-002 (§7). Not committed. The paragraphs of this section keep the wording of their date.

**What was built.**

| Block | Change |
|---|---|
| M07-B | Migration `20261112212207_CatalogueCollections`: `collection`, `collection_name`, `collection_member`, and a cycle trigger. Command `catalogue collections` with `Curation/Library/collections.json` (`new-testament`, a partial selection holding `john`). `GET /api/collections`, `GET /api/collections/{key}`, and `collections` in `GET /api/works/{key}`. Pages `/collections` and `/collections/{key}`, a navigation entry and the `CollectionText` resources in en, uk and ru |
| M07-C | Migration `20261113094610_CatalogueReferenceSchemes`: `reference_scheme`, `reference_scheme_level`, `reference_scheme_level_name`, `work_canonical_scheme`, `segment_locator_set`, `segment_locator`, and the unique key `(id, revision_id)` on `segment`. Commands `catalogue schemes` and `catalogue locators` with `Curation/Library/reference-schemes.json` (`nt-verse`, `john` → `nt-verse` with the prefix `John`, and the `UsfxBcv` v1 mapping for `synodal-john`). `GET /api/reference-schemes`, `GET /api/reference-schemes/{key}`, `GET /api/text-versions/{key}/locators`, and `canonicalScheme` in `GET /api/works/{key}`. No new UI |
| Both | `scripts/smoke.ps1` gained the collection, scheme and locator checks and the parameters `-CollectionKey` and `-SchemeKey`; its isolation parameters are unchanged |

**Checks, in short.**
- Build: 0 warnings, 0 errors; five projects; no package changed; no pending model changes.
- Migrations apply on an empty database, on a restored copy of the live M07-A database, and through the intermediate M07-B state. The original tables' fingerprints are unchanged throughout.
- 24 B and 21 C refusal fixtures each left the database identical. Idempotent repeats, concurrency under the catalogue lock, and direct constraint probes passed.
- Smoke 70/70 on the C image on all three C paths: 879 locators equal an independent parse of the source, and every repeat import added one `Unchanged` import run.
- API checks passed, including the isolated rights revocation.
- Browser checks in en, uk and ru: 153/153 and 8/8 revoked, on both images.

The design, the implementation defaults, every result, the database deltas, the live comparison and the limits are in [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md). The evidence is in `data/verification/20261112-001/` (gitignored).

**Docker restart during the owner's pause.** At 2026-11-13T09:13:58Z all containers, live and isolated, restarted at the same instant, with unchanged container IDs, images and volume. The task ran no command then, and the host did not reboot. It is recorded in the evidence folder (`baseline/after-pause-live-containers.txt`).

**Not done.** No deployment, live migration, seed, import, rights change, rebuild of a live tag, staging, commit, push or cleanup. The task's isolated projects, volumes and two verification tags are stopped and kept.

*Note of 2026-11-13 (run 20261113-001, task 001):*
- **Run 20261112-001 was closed as superseded.** Its worker session restarted while it held the task. The Bridge then closed the task by reconciliation as `blocked`, and its result was not accepted. The worker's finished report was refused by the Bridge and kept in the evidence folder (`data/verification/20261112-001/task001-report.md`).
- **The owner-authorized continuation, run 20261113-001, resumed from the actual state without redoing the work.** It re-checked the working tree: only documentation files are newer than the image `verify-m07c-20261113`. *Corrected 2026-11-13 (run 20261113-002), after the independent review:* this note first concluded from those file times that the image contains the current code. File times support that, but do not prove it. The rollout therefore relied on the reviewed image ID, together with the build-input evidence that is available (§7). It also compared the live stack with the baseline again, read-only, and found it unchanged.
- **The state is unchanged:** implemented and verified in isolation, not reviewed, not deployed, not committed. Evidence: `data/verification/20261113-001/` (gitignored).

## 7. M07-B/C local rollout (run 20261113-002)

**Independent review (2026-11-13, run 20261113-001, REVIEW-001).** The review found no mandatory correction in the scenarios it checked and recommended accepting the B/C implementation. This was not an acceptance of M07 as a whole, and not a deployment authorization. Its own checks:
- the Release build of the solution: 0 warnings, 0 errors;
- the candidate `verify-m07c-20261113` on the existing isolated `rtm07c-fresh`: smoke without `-Import` 66/66, including all 879 verses and locators against the source;
- the browser, 103/103, in en, uk and ru, at 1440×900 light and 360×780 dark, without the synthetic tree or intercepted errors;
- the live M07-A stack: the smoke published in `d5625650`, 42/42, and fingerprints, identifiers and schema objects equal to the baseline;
- `git diff --check`.

Its remarks:
- The wording "only documentation changed after the build, so the image contains the current code" was stronger than the evidence, and the deployment had to pin the reviewed image ID. Corrected in §6 and in [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md#54-database-deltas-and-live-comparison).
- The SQL-level tree guarantees are shown by the saved fixtures, and the commands' concurrency by the catalogue lock. Arbitrary concurrent direct SQL writes outside the commands were not tested.
- The fixtures, concurrency runs, repeat imports and revoked-API checks rest on the worker's saved evidence and were not all rerun.

**Owner acceptance and authorization (2026-11-13).** After the review, the owner accepted blocks M07-B and M07-C and explicitly approved the five proposed closeout steps:
- activating the Bridge fix, which the coordinator did;
- a verified backup with an isolated restore;
- the local rollout;
- the checks;
- publication of the reviewed ReligionTexts changes to `origin/main` after an independent review of the rollout.

Run 20261113-002's owner-approved goal covers the rollout. Commit and push are reserved for the coordinator (Codex) after that review, so this task made none. No database restore, `Down` migration or destructive reversal was authorized, and none was run. This accepts the two blocks, not M07: M07-D onward are not started.

**Runbook.** [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md), written in this task and run as written. It follows the executed M07-A runbook's conventions with its Windows erratum. The executed version has SHA-256 `6ea18e9dee027446b165cac209dbfed0a8c079bc177ff566bd02d0ec7bd7e754`. Its blocks, the content query and the runners were extracted before the run and frozen read-only in `data/verification/20261113-002/runbook/` (`frozen.sha256`). After the run, only the runbook's status paragraph changed, so its current hash differs.

**Inputs.**
- **Candidate:** `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4` (`verify-m07c-20261113`), promoted by ID and not rebuilt.
- **Source parity, as evidence and not proof:**
  - no non-Markdown build input is newer than the image (only `backend/README.md` and `frontend/README.md` are);
  - the 18 files that the image carries verbatim (3 curated JSON files and 15 static `wwwroot` files) have equal SHA-256 in the image and the working tree.

  Compiled code cannot be compared this way.

**Attempt** `backups/m07bc-deployment/attempt-20261113t173341z` (gitignored). Every block passed on its first run, and none was repeated. The times below are UTC, from `runs.log`.

| Step | Result |
|---|---|
| 0 Pre-flight 17:33:45 | Pinned queries and the expected content hash verified; build-input evidence (above); M07-A and candidate IDs; `local` and the running `api` were M07-A; PostgreSQL healthy on its pinned image; Compose images; readiness 200; state `PRE` (2 migrations, no B/C table) |
| 1 Backup 17:33:57 | `pg_dump --format=custom` in a read-only transaction: `01-live-before-m07bc.dump`, 109,716 bytes, SHA-256 `484d8976d6a1d1ba35d8752224998d8947ee9149c017612b4d55bf75e44ce2e5`. The `pg_restore --list` shows 19 table-data entries. The four snapshots (fingerprints, identifiers, schema objects, catalogue) were equal before and after the dump. The files were made read-only |
| 2 Restore check 17:34:06 | Disposable project `rtm07bc-dc-20261113t173341z` (port 18491, own volume, empty source store, configuration checked first): `pg_restore --single-transaction --exit-on-error`, then all four snapshot sets equal to the baseline; stopped |
| 3 Rehearsal 17:34:20 | Disposable project `rtm07bc-rh-20261113t173341z` (port 18492), restored from the same dump, following the live order. **M07-A serving** throughout these steps:<ul><li>`migrate` printed exactly `Applying 2 migration(s): 20261112212207_CatalogueCollections, 20261113094610_CatalogueReferenceSchemes`;</li><li>schema: 177 lines added, all for the B/C objects, nothing removed;</li><li>collections, schemes and locators `Recorded`, a repeat `Unchanged`;</li><li>the content equals the reviewed copy `rtm07c-upgrade`;</li><li>M07-A stayed ready.</li></ul>**Candidate API:** smoke 66/66. **API-only rollback to M07-A:** readiness 200, `/api/collections` 404, the M07-A smoke published in `d5625650` 42/42. The snapshots did not change; the project was stopped |
| 4 Tags 17:37:21 | New `rollback-m07a-20261113` → M07-A and `m07bc-20261113` → candidate; `local` → candidate. Every other tag unchanged (the tag list differs from the pre-flight in exactly those three lines) |
| 5 Migrate 17:37:34 | `migrate` (`--no-deps`) applied exactly the two migrations. Identifiers, schema objects and catalogue equal the rehearsal's after `migrate`. Original fingerprints and M07-A rows unchanged; M07-A stayed ready |
| 6 Catalogue 17:37:48–17:38:06 | `catalogue collections`, `schemes`, `locators`: each `Recorded`, each gated by the state and the ID-free content (below) |
| 7 API switch 17:38:18–17:38:26 | Only `api`, `up -d --no-deps --no-build --force-recreate --wait`: container `202158bc…` (M07-A) → `f5c75aee3c58…` (candidate, started 17:38:19.84). Gate: the running image ID |
| 8 Checks 17:38:36 | Liveness and readiness 200; `scripts/smoke.ps1` without `-Import` **66/66** (all 879 verses equal to the source character for character, every locator against an independent parse of the source); API answers for collections, schemes, works and traditions in en, uk and ru, and the locators with the digest; deep links `/`, `/collections`, `/collections/new-testament`, `/traditions/christianity`, `/traditions/buddhism`, `/read/synodal-john/1`, `/read/synodal-john/21`, all 200; the source store's hashes; snapshots unchanged by the smoke |
| 8b Browser 17:38:48 | **241/241** on live in Chrome 157 headless: en, uk and ru, each at 1440×900 light and 360×780 dark. Home and the navigation's two traditions → Christianity → John → chapter 1, with the breadcrumb keeping the tradition; refresh; the deep link; Buddhism's empty state. Navigation → Collections → New Testament (partial-selection and editorial notes, the member work) → reader; deep links and refresh; an unknown collection. No interception, fixture, clipboard use or verse text in output |
| 9 Final 17:39:47 | Snapshots and content unchanged since step 8; state `FINAL`; tags unchanged since step 4; API log: 1,742 records, all at Information, none at Warning, Error or Critical |

**Live database after the rollout.** Expected, and found at every gate:
- **Migrations:** `InitialSlice`, `CatalogueTraditions`, `CatalogueCollections`, `CatalogueReferenceSchemes`.
- **The nine new tables:** collection 1, collection_name 3, collection_member 1, reference_scheme 1, reference_scheme_level 3, reference_scheme_level_name 9, work_canonical_scheme 1, segment_locator_set 1, segment_locator 879.
- **Locator digest:** `0057dce809be5e0600ac8693f2fd4fc2a90065b0824b940dd46cf9dc75794e76`. An independent SQL hash of the same listing equals it.
- **Locator integrity:** every locator's segment belongs to the set's revision, which is `synodal-john`'s current revision (content digest `5d684d72…`), and no segment of it lacks a locator.
- **Content:** the rows projected without IDs or times equal the reviewed isolated copy `rtm07c-upgrade`.
- **Existing table `segment`:** it gained only the unique constraint `ak_segment_id_revision_id` and its index.
- **Unchanged:**
  - the 15 original tables (dataset, source, rights, import runs, works, publications, versions, revisions, divisions, segments): fingerprints equal the backup baseline;
  - the identifiers, apart from the two new migration-history lines;
  - the M07-A rows (tradition 2, tradition_name 6, work_tradition_association 1).

**PostgreSQL and the source store, unchanged throughout:**
- container `fc71d37474ce…`, image `edb0c08d…`;
- started 2026-11-13T09:13:58.09Z, at the Docker engine restart of that morning, with 0 restarts; server start 09:13:58.60Z;
- volume `religiontexts_pgdata`, created 2026-10-26;
- the source store's SHA-256.

**Interruption.** `with-poll.sh` sent `GET /health/ready` back to back during step 7 and recorded 150 samples. It had first been tested against live readiness with a harmless command, and on the rehearsal stack around the same switch. Readiness was unavailable or delayed for at most about 2.1 s:
- 17:38:19.264: the last answer (200) before the switch;
- 17:38:19.328 to 17:38:19.539: four requests without an HTTP response;
- 17:38:19.712: a request answered 200 about 1.6 s later;
- from 17:38:21.349: normal answers.

No request received an error status.

**Rollback.** API-only rollback to M07-A is the runbook's *api-rollback* block, rehearsed in step 3. It tags `rollback-m07a-20261113` as `local`, then recreates only `api`. The B/C migrations, tables and rows stay, and M07-A ignores them. A database restore or `Down` migration is not part of any rollback.

**Retained resources** (nothing was removed; removal is the owner's call):
- the attempt folder, with the read-only dump and its hash;
- the stopped projects `rtm07bc-dc-20261113t173341z` and `rtm07bc-rh-20261113t173341z`, with their containers, volumes and networks;
- the tags `m07bc-20261113` and `rollback-m07a-20261113`, beside every earlier tag;
- the earlier `rtm07b-*` and `rtm07c-*` projects. The postgres of `rtm07c-upgrade` was started once at 17:25:40Z for a read-only test of the content query, then stopped again;
- the evidence in `data/verification/20261113-002/` (gitignored).

**Not done.** No commit or push, which are reserved for the coordinator after its rollout review. No image build, `down`, import, acquisition, rights command, restore, `Down` migration, cleanup or package change. No change to `.env`, the Compose file or the source store.

**Limits.**
- Source parity of compiled code is not proven; the image ID is what was reviewed and deployed.
- The browser evidence is from Chrome on Windows only.
- The uk and ru names have had no native-speaker review.
- The `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13 advisory is unchanged, because the candidate has the same version.
- The Bridge was not used for anything beyond this task.

## Independent rollout verification (2026-11-14)

Codex independently checked the live M07-B/C rollout before the already-authorized publication. Smoke without import passed 66/66, including all 879 source-identical verses and their locators. Current original-table fingerprints equal the pre-rollout snapshot; identifiers and schema objects equal the final rollout snapshot. B/C content equals the frozen expected output. The pre-change dump SHA-256 is 484d8976d6a1d1ba35d8752224998d8947ee9149c017612b4d55bf75e44ce2e5; the saved isolated-restore fingerprints, identifiers, schema and catalogue equal the pre-change snapshots. Restoration and API rollback were not repeated during this review.

The running API image is sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4. On this later inspection, the API and PostgreSQL report start times around 2026-11-14T14:15:58Z, after the rollout report was completed; their container IDs are unchanged, both RestartCount values are zero, and both are healthy. This review did not restart them. The deployment record's start times describe the earlier observation.

The owner authorized commit and push on 2026-11-13 after the independent rollout review. Historical pending-publication wording above records the state before this closeout. M07 as a whole remains incomplete; M07-D onward have not started.

The independent live browser rerun also passed 241/241 checks in en/uk/ru at desktop/light and narrow/dark layouts. No unexpected browser errors were reported. The publication commit contains the reviewed B/C implementation and this closeout record; ignored evidence, backups and local settings are excluded.

## 8. Block M07-D: implemented and verified in isolation (2026-11-14)

**Approved scope.** The owner-approved goal of Bridge run 20261114-001 (2026-11-14) covers M07-D: bibliographic records and citations to specific places in them, curated loading, read APIs, isolated verification and documentation, ready for independent review. It excludes M07-E/F, a universal claim engine, canon or classification systems, search, new UI, source acquisition and any live change. The goal records that M07-A/B/C are accepted, deployed and published, with `main` = `origin/main` = `8d33e2d4`.

**State on 2026-11-14:** implemented in the working tree and verified in isolated Compose projects. Not reviewed, not accepted, not deployed, not committed; this run does not authorize deployment, commit or push. The live stack still runs the M07-B/C image, and its database was only read: the final read-only comparison equals the run's baseline. M07 is not complete: M07-E, M07-F and the full acceptance remain.

**What was built.**

| Part | Change |
|---|---|
| Model | `BibliographicReference` (verbatim metadata, ordered authors and links, DOI, verification level V, VA or RS with check date and basis, decision reference) and the `Citation` value object (reference, verbatim locator, optional quotation of at most 300 characters), in the Sources area |
| Migration | `20261114152458_BibliographicReferences`: `bibliographic_reference`, `bibliographic_reference_author`, `bibliographic_reference_link`; additive only |
| Citations | `CitationMapping.OwnsCitations` maps an owner's citations to its own table (reference foreign key `RESTRICT`); no owner exists yet, so no citation table is migrated. `CitationValues` resolves curated citations and builds their read contract |
| Command | `bibliography record` with `Curation/Sources/bibliography.json`: five references from the M02 research, all V. It never overwrites a recorded reference or changes its level |
| API | `GET /api/bibliography`, `GET /api/bibliography/{key}`; read-only, no rights fields |

**Checks, in short.**
- Build: 0 warnings, 0 errors; five projects; no package changed; no pending model changes.
- The migration applies on an empty database and on a restored copy of the live M07-B/C database; the original tables' fingerprints and catalogue rows stay identical.
- The M07-B/C API keeps working on the upgraded database (smoke 66/66). The candidate passed smoke 66/66 without `-Import`, API checks 30/30 and 70/70, and the browser 241/241; existing endpoints answer byte-identically.
- 32 refusal fixtures left the database identical, including every level change (V→RS, RS→V, VA→V) and Unicode normalization differences. Concurrent runs were serialized by the lock.
- A verification-only citation owner passed 38/38: research locators and quotations stored byte for byte, missing references refused, a cited reference cannot be deleted, saves are all or nothing.
- Two harness expectations were wrong, not the code: the title language `english` is a well-formed tag under the existing syntax-only rule, and `ON DELETE RESTRICT` reports SQLSTATE 23001. The first runs are kept.

The design, the implementation defaults, every result and the limits are in [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md). The evidence is in `data/verification/20261114-001/` (gitignored).

**Not done.** No deployment, live migration, record, import, rights change, live tag change, staging, commit, push or cleanup. The candidate image `religiontexts-api:verify-m07d-20261114` (`sha256:9cac3b60…`) and the five stopped isolated projects with their volumes are kept.

## Independent review of M07-D (2026-11-14)

The coordinator's independent review of block M07-D (run 20261114-001) found no blocking findings and called the working tree a suitable foundation for M07-E. It is not an acceptance, a deployment or a publication. It required a deterministic persisted citation order in the first real owner, and that the verification of bibliographic metadata stay distinct from the verification and display eligibility of date claims. Both are met by §9.

## 9. Block M07-E: implemented and verified in isolation (2026-11-14)

**Approved scope.** The owner-approved goal of Bridge run 20261114-002 (2026-11-14) covers M07-E: historical dates and work dating hypotheses with bibliographic evidence, on the reviewed, uncommitted M07-D working tree, with isolated verification and documentation.

**State on 2026-11-14:** implemented in the working tree and verified in isolated Compose projects. Not reviewed, not accepted, not deployed, not committed; this run does not authorize deployment, commit or push. The live stack still runs the M07-B/C image, and it was only read.

**What was built.**

| Part | Change |
|---|---|
| Model | `HistoricalDate` (kind point, range, terminus post quem, terminus ante quem or unknown; astronomical years; precision; circa; the source's verbatim expression) with the BCE/CE rule (1 BCE = 0, no year 0). `DateClaim` (event, date, claim type, basis, status with its own citations, its own verification level, check date and basis, ordered citations) and the `DatingHypothesis` aggregate, for works only and only for composition and textual formation |
| Citations | `Citation` gained a stored `Position`; `CitationMapping.OwnsCitations` maps it (from 1, unique per owner) and accepts owned-type owners. `Citation.Create` is unchanged |
| Migration | `20261114174132_WorkDatingHypotheses`: `dating_hypothesis`, `dating_citation`, `dating_status_citation`; additive only |
| Command | `dating record` with `Curation/Library/datings.json`, lock `dating`. The production record is empty: the research gives John's composition only at level RS from search results, without a recorded reference to cite. It never overwrites a recorded hypothesis or changes its status or level |
| API | `GET /api/works/{key}/dates`, `GET /api/dating-hypotheses/{key}`; only V and VA claims, filtered in the database query; no list route |

**Checks, in short.**
- Build: 0 warnings, 0 errors; five projects; no package changed; no pending model changes.
- The migration applies on an empty database and on a restored copy of the live M07-B/C database after M07-D; only `WorkDatingHypotheses` is added, and the existing tables, rows and catalogue stay identical.
- The M07-D API keeps working on the M07-E database (smoke 66/66, bibliography 30/30). The candidate passed smoke 66/66 without `-Import`, bibliography 30/30, the browser 241/241, and 42 existing endpoint responses were byte-identical to the M07-D API's. John answers `undated: true`.
- 54 refusal fixtures (year 0, malformed years, date shapes, bounds, events, status evidence, levels, check dates, strict format) and 10 conflicts with recorded hypotheses (status, RS→V, V→RS, citation order, locator, quotation, Unicode normalization, check date, status citations) left the database identical.
- With 11 synthetic hypotheses (V, VA and one RS, competing claims for the same event, every kind and precision, BCE, across the era, 1 BCE and 1 CE): the dates API passed 75/75 before and after an API restart, the RS claim was never served, citations came back in stored order and byte for byte; a repeat and a subset file wrote nothing.
- Concurrent runs were refused by the lock with nothing written; serial reruns completed. Of 52 direct database statements in one rolled-back transaction, 41 were refused by the expected check, foreign key, unique index or NOT NULL rule and 11 valid controls were accepted.
- One run of the dates checks failed 42/46 because the check script read a property name that `/api/works` does not have; after correcting the script, the same stack passed 46/46. The first run is kept.

The design, the implementation defaults, every result and the limits are in [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md). The evidence is in `data/verification/20261114-002/` (gitignored).

**Not done.** No deployment, live migration, record, import, rights change, live tag change, staging, commit, push or cleanup. No production dating. The candidate image `religiontexts-api:verify-m07e-20261114` (`sha256:8888ad9a…`) and the three stopped isolated projects with their volumes are kept. Still open for dating: collections, witnesses and hands (M08), translations of ancient versions, publications, persons, EDTF and the timeline UI. M07-F and the full M07 acceptance remain.

## Independent review of M07-E (2026-11-14)

The coordinator's independent review of block M07-E (run 20261114-002, REVIEW-001) found no blocking findings in the inspected code; it reports a build with 0 warnings and 0 errors, the dates API 80/80, smoke 66/66 and unchanged live fingerprints. It is not an acceptance, a deployment or a publication.

## 10. Block M07-F: implemented and verified in isolation (2026-11-14)

**Approved scope.** The owner-approved goal of Bridge run 20261114-003 (2026-11-14): implement the M07-F editorial tradition descriptions foundation and prepare descriptions for owner review, strictly within M07. The owner "approved implementation, NOT wording"; final M07 acceptance stays with the owner.

**State on 2026-11-14:** implemented in the working tree on top of the uncommitted M07-D/E tree and verified in isolated Compose projects. Not reviewed, not accepted, not deployed, not committed. **No editorial text is approved:** the production record holds six drafts, and their review is prepared in [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md). The live stack still runs the M07-B/C image, and it was only read.

**What was built.**

| Part | Change |
|---|---|
| Model | `EditorialText` (tradition, language, revision, verbatim body with paragraphs, basis, AI flag, origin *editorial*, ordered citations, state *draft* or *reviewed*, review evidence: reviewer, review date, approval reference distinct from the curation reference). A draft becomes reviewed only with byte-identical content; nothing recorded is rewritten |
| Migration | `20261114191452_TraditionEditorialTexts`: `editorial_text`, `editorial_text_citation`; additive only. A check ties the review columns to the state |
| Command | `editorial record` with `Curation/Library/editorial-texts.json`, lock `editorial`. The production record holds the six M05 introductions (Christianity and Buddhism in en, uk and ru) as AI-assisted drafts with basis D-059 and no citation |
| API | `GET /api/traditions/{key}/description`: only reviewed texts, filtered in the database query; the latest revision in the requested language, else English, else the first by tag, with the actual language and `isFallback`; no list route |
| UI | The tradition page shows a reviewed description with its review, approval, AI note, language badge and sources; otherwise the existing draft introduction with its draft label. The home page is unchanged |

**Checks, in short.**
- Build: 0 warnings, 0 errors; five projects; no package changed; no pending model changes.
- The migration applies on an empty database and on a restored copy of the live M07-B/C database upgraded through M07-D and M07-E; only `TraditionEditorialTexts` is added, and the existing tables, rows and catalogue stay identical.
- The M07-E API keeps working on the M07-F database (smoke 66/66, bibliography 30/30, dates 46/46). The candidate passed smoke 66/66 without `-Import`, bibliography 30/30, dates 46/46, descriptions 53/53 (no reviewed text, so none is served), the browser 241/241, the tradition pages 31/31 (drafts labelled as drafts in en, uk and ru), and 45 existing endpoint responses were byte-identical to the M07-E API's.
- 36 refusal fixtures and 12 conflicts left the database identical. With synthetic reviewed texts and drafts in an isolated database only, the API passed 61/61 before and after the draft-to-reviewed transition and after an API restart (latest reviewed revision chosen, newer drafts never served, honest fallback, citations in order and byte for byte), and the browser 61/61. Concurrent runs were refused by the lock; of 36 direct database statements, 30 were refused by the expected rule and 6 valid controls accepted.
- Two harness runs failed and are kept: the first fresh attempt could not create a network (Docker's address pools were exhausted by retained stacks; the projects now get their own subnets), and the first tradition-page check read the app bar's header (31/31 after the fix).

The design, the implementation defaults, every result, the M07 scope facts and the limits are in [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md). The evidence is in `data/verification/20261114-003/` (gitignored).

**Not done.** No approval of any wording, deployment, live migration, record, import, rights change, live tag change, staging, commit, push or cleanup. The candidate image `religiontexts-api:verify-m07f-20261114` (`sha256:dff94839…`) and the three stopped isolated projects with their volumes and networks are kept. The owner's decisions on the drafts ([M07F_REVIEW_PACKET §1](M07F_REVIEW_PACKET.md#1-what-is-asked-of-the-owner)), M07's final integrated verification and the owner's M07 acceptance remain.

## Independent review of M07-F (2026-11-14)

The independent reviewer found no blocking findings in the inspected domain, command, mapping, API and UI of M07-F (review of run 20261114-003, REVIEW-001). It listed four limitations for the final M07 review: the drafts describe the collection scope and are unapproved; the home page keeps a separately labelled draft; a failed description request falls back to the labelled draft; and the command enforces unique positive revisions but not the documented "higher than the current" rule. That review is not an acceptance.

## 11. Final integrated M07 verification (run 20261114-004, 2026-11-14)

**Scope.** The coordinator's "M07-G": final integrated verification and the owner's acceptance packet, not a feature phase. The owner reserves M07's acceptance and any wording approval.

**Result: ready for the owner's review; M07 is not accepted or complete** ([M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md)).
- Acceptance 1 (migrations on an empty database and on the previous version) and 2 (`pg_trgm`, `btree_gist` available, not installed) pass.
- Acceptance 4 (provenance or *editorial* markers) passes technically: 19 marker checks over 18 tables, none missing. The owner-approved descriptions of M07's scope are a separate obligation and pending: the six drafts are unapproved.
- Acceptance 3 has one gap: the M03 sample date of the Synodal translation (1876, RS, "stored, not displayed") cannot be stored, because no table holds publication dates. Every other slice sample record that DOMAIN_MODEL §5.8 places in M07 is stored; the later-phase samples are listed with their basis.

**Correction.** The documented rule "a new wording is a new key with a higher revision" was not enforced, while the read query serves the highest reviewed revision. `editorial record` now refuses a new key whose revision is not higher than the recorded texts of its tradition and language. New candidate: `religiontexts-api:verify-m07g-20261114` (`sha256:6e9b97c6de8d9f05ffb488b2dc3e58e906b0242458599816723274688260cba9`); the F image is kept.

**Verification** (isolated projects `rtm07g-*`, subnets 10.207.81–84.0/24):
- A read-only dump of live B/C was restored and verified. One `migrate` with the candidate applied the D, E and F migrations while the B/C API served. The B/C API kept working on the migrated and on the curated database (smoke 66/66; its 33 existing responses byte-identical).
- Curation in order (bibliography, dating, editorial) and every verb repeated `Unchanged`. The candidate API: smoke 66/66, bibliography 30/30, dates 46/46, description 53/53, browser 241/241, tradition pages 31/31. The schema equals run 003's stepwise upgrade and the empty-database path; the original data is unchanged.
- Empty database: 7 migrations, description 53/53, dates 21/21, bibliography 30/30.
- Run 003's fixture suite on the candidate: all results as in run 003 (refusals 36/36, conflicts 12/12, API 61/61, browser 61/61, SQL rules identical). New revision-rule fixtures pass, and the F image reproduces the defect.
- Two harness errors are kept and explained in the report (a wrong dataset key in the first sample query; a French request the API refuses).

**Prepared, not executed.** A combined D/E/F rollout runbook ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)) with its expected deltas and recovery boundaries. The evidence is in `data/verification/20261114-004/` (gitignored).

**Not done.** No acceptance, wording approval, deployment, live migration or record, live restart or tag change, staging, commit, push, M08 work or cleanup. The live stack was only read and is unchanged.

## 12. M07 remaining work and owner packet (run 20261115-001, 2026-11-15)

**Scope.** The owner-approved goal: finish all remaining M07 implementation and verification work and prepare a concrete final owner approval packet. Strictly M07; the owner reserves every wording, M07's acceptance, the rollout and publication.

**Result: ready for the owner's review; M07 is not accepted or complete** ([M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md)). Acceptance 1, 2 and 3 pass; 4 passes technically; no M07 technical gap is known to remain. The owner-approved descriptions of M07's scope are pending: the six drafts are unapproved.

**Built.**
- **Publication date claims** (acceptance 3): `PublicationDateClaim` with a `DateClaim` and evidence as citations and/or `SourceMetadataEvidence`; command `dating publications` with its own curated record and lock; migration `20261115114934_PublicationDateClaims` (four tables). The one production claim is the Synodal translation date, 1876, **RS**, with the eBible catalogue's `swordName` `russyn1876eb` as evidence. No read route: it is stored and never displayed. The work datings' "at least one citation" rule moved unchanged to `DatingHypothesis`. Defaults PD1–PD11 ([report §3.1](M07_ACCEPTANCE_REPORT.md#31-publication-date-claims-implementation-defaults-pd1pd11)).
- **Editorial UI states** (run 004's §5.2): one component, `TraditionIntroduction`, on the home cards and the tradition page shows a loading placeholder, a reviewed description, the labelled draft only when the API says none is reviewed, or an error with *Retry* (never the draft) when the request fails. Defaults UI1–UI5 ([report §5.2](M07_ACCEPTANCE_REPORT.md#52-home-page-and-request-failure-resolved)).
- New candidate `religiontexts-api:verify-m07h-20261115` (`sha256:dfab91a5…f408`).

**Verification** (isolated projects `rtm07h-*`, subnets 10.207.91–96.0/24 except 93):
- A read-only dump of live B/C was restored and verified; one `migrate` applied the four D/E/F and publication date migrations while the B/C API served (smoke 66/66, existing responses identical). Curation in order: bibliography, dating, dating publications, editorial; every verb repeated `Unchanged`.
- The candidate API: smoke 66/66, bibliography 30/30, dates 46/46, description 53/53; its 45 responses byte-identical to run 004's; the publication date in none of them. Browser 241/241, introductions 202/202 (with provoked failures). Content of the curated records equal to the files.
- Empty database: 8 migrations; `dating publications` refuses without the publication and writes nothing.
- Publication date fixtures (synthetic): 42 refusals, 5 claims recorded and repeated, 9 conflicts (among them RS → V and RS → VA) refused, concurrency, 32 SQL rule statements. Run 002's work dating suite on H: refusals and conflicts byte-identical to run 002.
- Editorial UI with synthetic reviewed texts, including the as-is path: reviewed texts shown on both pages, a newer draft never shown, no draft key served.
- The live stack was only read; its identity, data, schema and source store equal the run's baseline at the end.

**Prepared, not executed.** The rollout runbook, updated for candidate H ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)), and the owner's Russian packet with the six texts and the exact decisions asked for (`data/verification/20261115-001/M07_OWNER_PACKET_RU.md`). The evidence is in `data/verification/20261115-001/` (gitignored).

**Not done.** No acceptance, wording approval, level change, deployment, live migration or record, live restart, staging, commit, push, package change, M08 work or cleanup. Known and recorded: a cosmetic repetition in some refusal messages of `dating publications` (report §5.4).

## 13. Owner acceptance and approved descriptions (run 20261115-002, 2026-11-15)

**Scope.** The owner-approved goal: record the owner's explicit acceptance of M07 and approval of the six existing r1 descriptions, then prepare and verify the release candidate with the approved content. No change of wording, no deployment, live write, commit, push, M08 work or cleanup.

**The owner's decision** ([D-104](DECISIONS.md#d-104)). After viewing the final candidate H in the preview at `http://localhost:18552`, the owner wrote on 2026-11-15: «Окей, я всё подтверждаю и утверждаю, что дальше?». The coordinator had proposed «Утверждаю M07 и все шесть описаний r1».
- **M07 is accepted.**
- **The six r1 descriptions are approved as written**, in en, uk and ru.
- **Not approved:** the optional r2 suggestions of run 20261115-001's owner packet.
- **Kind of review:** the owner's own review; it is not a separate professional or native-speaker review.

**Recorded.**
- **DECISIONS:** D-104 (source OA-M07), with the quoted statement. The register now indexes 104 D-IDs, 67 of them full records.
- **Curated file:** `editorial-texts.json`: each of the six texts is now `Reviewed`, with reviewer "Serhii (project owner)", review date 2026-11-15 and approval reference "D-104 (docs/DECISIONS.md): the owner's approval of 2026-11-15". The change was made by a script that refuses any other input. Each body is byte-identical to the draft, to its UI resource and to the review packet (43/43 checks); the key, basis, AI flag, citations and curation reference are unchanged.
- **Documents:** STATUS, ROADMAP, M07_ACCEPTANCE_REPORT (status, scope row, §4.1, §6), M07F_REVIEW_PACKET (dated notes), M07DEF_ROLLOUT_RUNBOOK (candidate I), and the backend and frontend READMEs (dated notes, written before the image build).

**Candidate.** `religiontexts-api:verify-m07i-20261115` (`sha256:e2443647…098b`).
- Only this tag was added; earlier tags are unchanged.
- The build inputs equal H's except the curated file and the two READMEs.
- In `/app`, only the curated file and the static web assets manifest's `Last-Modified` values differ from H, so H's evidence for unchanged code is reused explicitly ([report §4.1](M07_ACCEPTANCE_REPORT.md#41-approved-descriptions-candidate-i-run-20261115-002)).
- `dotnet build -c Release` 0/0; no pending model changes.

**Verification** (isolated projects `rtm07i-upgrade` and `rtm07i-review`, subnets 10.207.101–102.0/24, ports 18561–18562):
- **Upgrade of a live copy** (run 001's read-only dump reused after checking that live is unchanged):
  - one `migrate` with the same result as run 001;
  - curation in order, with editorial recording the six texts directly as reviewed, and every repeat `Unchanged`;
  - content including the review evidence equal to the files;
  - B/C API on the curated database unchanged;
  - candidate I: smoke 66/66, bibliography 30/30, dates 46/46, descriptions 61/61; the 45 endpoint responses are byte-identical to H's; the RS publication date appears in no response.
- **Browser:** journeys 241/241; introductions 280/280. The six approved texts are shown as reviewed on the home cards and the tradition pages in en, uk and ru, with no draft label. Nine provoked failures show the error state, and *Retry* restores the reviewed text.
- **Draft → Reviewed on the production texts** (run 001's curated database, the preview's state): only `state`, `reviewer`, `reviewed_on`, `approval_reference` and `review_recorded_at` change; IDs, bodies and record times are unchanged. The repeat is `Unchanged`. H's draft file is refused against the reviewed rows, with nothing written. Introductions 115/115.
- **Original data:** 879 segments and locators, fingerprints equal to live.
- **Live and the owner's preview** were only read. Their identity, snapshots and public answers are identical at the start and the end.

**Prepared, not executed.** The rollout runbook for candidate I ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)). The evidence is in `data/verification/20261115-002/` (gitignored), with `checkpoints.md` and `task001-report.md`. Run 20261115-001's evidence, including its owner packet, is unchanged.

**Not done.** No rollout, deployment, live write, restart or tag change of existing tags, staging, commit, push, package change, import, rights change, M08 work or cleanup. The cosmetic refusal-message repetition of `dating publications` is still in the code (report §5.4). The approval reference is shown verbatim in English also in the uk and ru UI (report §4.1).

## 14. Release: local rollout, commit and push (run 20261115-003, 2026-11-15)

**Authorization.** On 2026-11-15 the owner wrote «Всё, отлично. Завершаем 07, выпускай, делай commit push и после этого переходим к M08.». This is the owner's release authorization, recorded as [D-105](DECISIONS.md#d-105) (source OR-M07).
- **What it authorizes:** the runbook with candidate I, then commit and push.
- **What it does not authorize:** a live database restore, recreating or restarting PostgreSQL, deletion, force push, or M08 work.
- D-104 stays the approval of M07 and of the six descriptions.

**Execution.** The blocks were adapted from the executed B/C blocks and frozen by hash. The block runner refuses to run if any of them changes. Every block ended with exit code 0, and no recovery block was needed. Record: [M07DEF_ROLLOUT_RUNBOOK §8](M07DEF_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-15-bridge-run-20261115-003). Evidence (gitignored): `data/verification/20261115-003/` and `backups/m07def-deployment/attempt-20261115t180041z/`.
- **Pre-flight** (read-only), against the runbook's pins and run 002's baseline:
  - the candidate's ID, creation time, 292 build inputs and 8 curated files;
  - exactly four pending migrations;
  - state `PRE` and the live snapshots;
  - the 33 B/C answers;
  - HEAD = remote `main` = `8d33e2d`.
- **Backup:** 151,650 bytes, SHA-256 `767c8419…481c`, 28 tables. Live was unchanged during the dump.
- **Isolated rehearsal** (`rtm07def-rh-20261115t180041z`, port 18572, subnet 10.207.112.0/24, so that the retained networks would not exhaust the default address pools):
  - restore = live;
  - the full rollout with the results of run 002, and the B/C API on the curated copy;
  - candidate checks 66/30/46/61, browser 241 and 280;
  - an API-only rollback to B/C, 66/66.
- **Live:**
  - tags: rollback `rollback-m07bc-20261115` and release `m07def-20261115` added; `local` → I;
  - exactly the four migrations, schema +390/−0 (equal to the rehearsal);
  - curation: bibliography `Recorded` [5], dating `Unchanged`, publications `Recorded` [1, RS], editorial `Recorded` [the six r1 keys, reviewed];
  - only `api` recreated, with readiness unavailable for at most 2.54 s. PostgreSQL's container, volume, start time and version are unchanged.
- **Live checks:**
  - smoke 66/66, bibliography 30/30, dates 46/46, descriptions 61/61;
  - 33 existing answers byte-identical, and the 45 answers equal to the rehearsal's;
  - the publication date in none of 53 responses;
  - journeys 241/241; introductions 280/280, with the approved r1 shown as reviewed in en, uk and ru;
  - content 11/11 and 2/2; original fingerprints and the source store unchanged; 0 warnings or errors in the API log.
- **The owner's preview** (`rtm07h-upgrade`, 18552) is unchanged and still running.

**Publication.** The reviewed M07 changes were committed and pushed to `origin/main` normally. The commit hash is in the run's report and in [M08_HANDOFF](M08_HANDOFF.md). The deployed image was built before the commit, from the reviewed working tree, and its 292 build inputs are equal to the committed files in content: 262 of the 292 byte for byte, and 30 apart from line endings, which Git normalizes on commit (CRLF in the working tree, LF in the commit, as for files committed in earlier releases). So it matches the commit, but it was not rebuilt from it.

**Not done.** No database restore, no PostgreSQL restart, no deletion or cleanup, no new package or feature, and no source text or rights change. The isolated rehearsal stack is stopped and kept. No M08 work: [M08_HANDOFF](M08_HANDOFF.md) prepares its discussion.

**Kept limits:**
- NU1903 (`Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13);
- the cosmetic repetition in some `dating publications` refusal messages;
- the approval reference shown verbatim in English in the uk and ru UI;
- no native-speaker review of uk and ru;
- `Down` migrations not run.

The README notes of the backend and frontend keep their dated wording (for example "not deployed" as of 2026-11-15, run 20261115-002). They were left unchanged so that every build input of the deployed image equals the committed file. The current state is in [STATUS](STATUS.md).
