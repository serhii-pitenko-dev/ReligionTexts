# M07 progress — Database foundation

**Created:** 2026-11-09 (Bridge run 20261109-004, task 001) · **Updated:** 2026-11-10 (task 002, correction R1; task 003, owner acceptance and deployment plan); 2026-11-12 (run 20261110-001, task 002, local deployment) · Related: [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [Status](STATUS.md) · [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a) · [frontend/README](../frontend/README.md)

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
  - *2026-11-12:* deployed to the local stack under the owner's authorization of the local rollout (run 20261110-001, task 002; [record](#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12)). Not committed or pushed; that needs its own authorization (plan §7).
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
- tradition descriptions approved by the owner, seeded with *editorial* markers (acceptance 4, LIB-19);
- collections, classification schemes, bibliography and datings;
- references and the remaining DOMAIN_MODEL §5.8 tables, with the M03 sample records (acceptance 3);
- `pg_trgm` and `btree_gist`: the live and verification databases list both as available (1.6 and 1.8) but not installed, which matches acceptance 2. Each is enabled by the migration that first uses it;
- migration checks that build on each other: every later block applies on top of `CatalogueTraditions` and on an empty database (acceptance 1).

## Independent rollout review and publication authorization (2026-11-12)

Codex independently verified the deployed M07-A image: smoke 42/42 (all 879 verses identical to the source), browser journeys 70/70 in en/uk/ru, and the fingerprints of all 15 original tables unchanged. The backup SHA-256 matches the deployment record; the saved isolated-restore snapshots match the pre-change snapshots. The restore and API switch were not repeated during this review.

Bridge run 20261110-001 is closed. Task 002 was reconciled with outcome `blocked` solely because the original worker disconnected and its replacement could not publish the result under the old claim. The successful worker report remains in `data/verification/20261110-001/rev2/task002-report.md`; the rollout itself is complete and independently verified. No deployment was repeated to fix the task status.

After this review, the owner explicitly approved committing and pushing the reviewed M07-A changes, including the preserved M06 acceptance record, to `origin/main`. Earlier statements that publication still requires authorization are historical. This authorization does not complete M07 or authorize M07-B implementation. Publication is performed separately from deployment; the running image is not rebuilt.
