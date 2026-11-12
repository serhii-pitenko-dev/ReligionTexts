# M06 acceptance report

> **Owner acceptance — 2026-11-09:** M06 is accepted as complete within the reviewed local-prototype scope. The owner explicitly stated in the project conversation: «Да, я принимаю М06». This dated record supersedes the earlier pending-acceptance wording below. The existing evidence, exclusions and open questions remain in force; this does not accept later milestones or declare MVP/Phase 1 complete. The report below is retained as the historical pre-acceptance record. Closeout changes were committed and pushed as 59bd98ba2665b0bb012224ec24f27b13ce8edf1e; the local API was deployed and independently checked.

**Prepared:** 2026-11-08 by the worker (Claude Code), Bridge run 20261107-001, task 009; corrected in task 010; updated on 2026-11-09 in Bridge run 20261109-002, task 002 (the independent review record in §13, the local deployment in §10.4) · Related: [ROADMAP M06](ROADMAP.md#m06--project-bootstrap--p1) · [STATUS](STATUS.md#1-milestones) · [backend/README](../backend/README.md) · [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md)

**Status:**
- **Technical completion recommended; owner acceptance not recorded.**
  - The final independent review of 2026-11-08 found no mandatory technical blocker. It recommends accepting the M06 implementation as a local prototype, with its limits (§13).
  - That is a reviewer's recommendation, not the owner's acceptance. This report records no owner acceptance of M06.
- **Authorship.** §1–§12 and §14 are the worker's (Claude Code) and accept nothing. §13 records the independent reviewer's findings in English, from the reviewer's own report. No owner question is resolved here.
- **Deployed locally on 2026-11-09** in Bridge run 20261109-002, together with the localization cleanup of Bridge run 20261109-001. The worker checked the live stack afterwards (§10.4).
- **Commit.** Until 2026-11-09 the M06 changes were uncommitted. The owner's closeout request (Bridge run 20261109-002) authorizes one commit and push of the reviewed M06, cleanup and closeout changes, made only after the independent review of the closeout. Its result is recorded in that run.

## 1. Basis and evidence

**Basis:**
- [ROADMAP M06](ROADMAP.md#m06--project-bootstrap--p1): the scope, the four acceptance criteria, the verification and the outputs. The cited requirements are INF-01–INF-12, INF-14, INF-15, INF-17, INF-18 and SEC-02.
- The run's owner-approved goal, "M06 bootstrap audit and reviewed completion". Its constraints are:
  - no expansion into M07–M12;
  - no new architecture approvals or dependencies;
  - no commit or push unless asked;
  - existing data, source bytes and the running app are preserved;
  - one bounded task at a time;
  - completion is never claimed from the initial audit.

**Evidence, all outside the repository:**
- **The run's records.** The Bridge keeps each task's prompt and result (`task-NNN.prompt.md`, `task-NNN.result.md`) in the run folder `20261107-001`.
- **Evidence folders.** These are in the owner's ChatGPT workspace for this project, under `ReligionTexts 2/m06/`. Each task's result gives the full local path. Each folder has a `README.md` index and the commands to reproduce its checks.

| Folder | Task |
|---|---|
| `configuration-validation` | 002 |
| `diagnostic-output-correction` | 003 |
| `structured-logging` | 004 |
| `logging-gaps` | 005 |
| `linux-verification` | 006 (with `m06-checklist.md`) |
| `ui-and-reader-verification` | 007 |
| `real-text-verification` | 008 |

Task 001's audit exists only as its result. No raw dump, credential or screenshot from these folders is copied into the repository.

## 2. Tested source state and images

**Committed baseline:** `92a7080` on `main`, "feat: complete real-text reader and M05 prototype; reorganize documentation" (2026-11-07). This was the clean starting point of tasks 001 and 002.

**Tested source state:** `92a7080` plus the uncommitted changes of tasks 002–006, all in `backend/`.

**Modified (9 files):**
- `README.md`;
- `ReligionTexts.Api/Program.cs`, `Tools/CommandLine.cs`, `Errors/ProblemDetailsExceptionHandler.cs`, `appsettings.json` and `appsettings.Development.json`;
- `ReligionTexts.Application/Sources/Curation/CuratedSource.cs`, which changed only in a comment;
- `ReligionTexts.Infrastructure/DependencyInjection.cs` and `Sources/JsonCuratedSourceCatalog.cs`.

**New (7 files):**
- `ReligionTexts.Api/Configuration/StartupConfiguration.cs`;
- `ReligionTexts.Api/Diagnostics/RequestLogging.cs`, `ExceptionSummary.cs` and `IgnoreClientTraceContext.cs`;
- `ReligionTexts.Api/Errors/UnexpectedExceptionHandler.cs`;
- `ReligionTexts.Application/Sources/Curation/CuratedSourceRecordsException.cs`;
- `ReligionTexts.Infrastructure/Persistence/ConnectionStringCheck.cs`.

**What did not change:**
- Tasks 007 and 008 changed no repository file.
- Task 009 changed documentation in `docs/` only, which is outside the image's build context.
- Task 010 changed documentation only: files in `docs/`, and a dated note in `backend/README.md`, which is one of the image's build inputs (see below).
- No project, package, Compose file, Dockerfile, migration or frontend file changed.

**Verification image:** `religiontexts-api:verify-t006-20261108-final`, image ID `sha256:01b974572df63af2aceed6654e3d1e8fa11a2ddf76f4d61e56da2420c94b05c0`.
- It was built on 2026-11-08 with `backend/Dockerfile`, from the tested source state.
- Its build context has 205 files.
- Tasks 007 and 008 ran on it.
- It ran only in disposable Compose projects. It is not the live image.

**Task 006's container checks** ran on `religiontexts-api:verify-t006-20261108` (`sha256:8de0f1f1231d2f892da534d4a27474926036f6c9fcd97b41339b80da46f1b71f`).
- It was built before task 006's last README edit.
- Task 006 compared the two images' `/app` folders. They differ in one file only, `ReligionTexts.Api.staticwebassets.endpoints.json`, and only in 734 Last-Modified build times.

**The image's inputs and the current tree.** The final image's recorded input manifest lists 205 build-context files with their hashes. Task 008 keeps a copy of it in its evidence (`preflight/context-sha256.txt`).
- Tasks 007 and 008 found all 205 files byte-identical to the current tree. Task 009 repeated that comparison before its edits, with the same result.
- **Task 010 then edited `backend/README.md`**, one of the 205, by adding a dated note after the checks of tasks 004–006. Since then **that file differs from the image's input**. It is the only difference.
- **The other 204 files are byte-identical to the manifest**, checked after the edit. They include:
  - all source code: 109 `.cs` and 30 `.razor`;
  - the 30 `.resx` resources;
  - the 5 project files and the 2 `.props` files;
  - the configuration and `appsettings` files;
  - `backend/Dockerfile`, its `.dockerignore` and the two Compose files.
- **The README is not part of the image's application output.** The Dockerfile copies `backend/` into the build stage only, and task 006's list of the image's `/app` files contains no README.
- The image was not rebuilt and no runtime check was rerun for this documentation-only difference. The image ID above and the 205-file manifest stay the record of what was tested.

**The deployed image (2026-11-09).** `religiontexts-api:m06-20261109`, also tagged `religiontexts-api:local`, image ID `sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`. Bridge run 20261109-002 built it with `docker compose build api`, using the pinned base images and no `--pull`. Its package inputs equal the verification image's, and the restore step came from the build cache. The build had 0 warnings and 0 errors.
- **Its source.** The working tree: `92a7080` plus the M06 changes above, the localization cleanup of Bridge run 20261109-001 (20 removed resource entries in five `.resx` files) and the closeout's README edits.
- **Its build context** has the same 205 files as the verification image's. 7 differ from that image's raw input manifest:
  - `backend/README.md` and `frontend/README.md`, which are documentation;
  - the five cleaned `.resx` files.
- **Its `/app`** has 284 files, as the verification image's does. They differ only where the cleanup acts:
  - `ReligionTexts.Web.dll` and the `uk` and `ru` resource assemblies, with their fingerprinted `.wasm` copies;
  - `dotnet.js`, which names those fingerprints;
  - the static-asset endpoint list.
  - No Api, Application, Infrastructure or Domain assembly differs.
- **Line endings.** Hashes of the build context are of the working-tree bytes. Two cleaned files, `SharedText.uk.resx` and `SharedText.ru.resx`, have mixed CRLF/LF line endings in the working tree; this predates the cleanup. Git stores them LF-normalized, so their Git blobs differ from the working-tree bytes. The resource values are single-line, so the compiled resources do not depend on these line endings.

**Host runs (tasks 002–006).** In each task, the Api was published (Release) from that task's working tree and run outside Docker on Windows (`dotnet ReligionTexts.Api.dll`), against disposable PostgreSQL databases. The final build of each task had 0 warnings and 0 errors.

## 3. Kinds of evidence

| Kind | Meaning in this report | Where it applies |
|---|---|---|
| **Worker evidence** | Checks that the worker (Claude Code) designed, ran and reported, kept in the evidence folders. When a later task reran an earlier task's checks on a later build, that is still worker evidence | Every check in §4–§8. The one repeated check below is the only exception |
| **Targeted review (ChatGPT)** | ChatGPT read a task's result, and in places a named evidence file, before the next prompt was written. By the run's rules it reads only on the owner's command. The next task's prompt is the only record of the review in the run | The findings and corrections listed in §6 |
| **Final independent review (2026-11-08)** | ChatGPT/Codex, separate from the worker, reviewed the final package and reran a set of checks on the verification image and its disposable database. Its findings are in §13 | The conclusion, the reruns and the per-criterion assessment listed in §13 |
| **Independently rerun** | A check rerun by someone other than the worker | **Before the final review, one evidence-file parse and nothing else** (below). The final review's reruns are listed in §13. During ChatGPT's review of task 008, ChatGPT ran task 008's existing `parse-whole-json.js` on the saved `import-2.stdout.json`, the output of the repeat import. It parsed the entire 572-byte file as one JSON document, with no BOM and no prefix stripped, and the result showed `Unchanged`.<ul><li>This repeated the parsing check of a saved evidence file only. It did not rerun the import, the database checks, `smoke.ps1` or the browser tests.</li><li>The run's records show no other check that ChatGPT or the owner reran.</li><li>Source: the reviewer's record, given in task 010's prompt.</li></ul> |
| **Owner decision** | A choice made by the owner | The run goal; the authorization of each task through its prompt; the registration fixture of task 008 (§7). No decision record (D-ID) and no open question changed |

Under [the documentation map's authority rules](README.md#3-lifecycle-and-authority), the reviewer's assessment in §13 decides how far the worker evidence in §4–§8 is relied on. The reviewer recommends acceptance; the owner's acceptance is not recorded.

## 4. Acceptance criteria

All four have current **worker evidence** from the two verification images of §2 and the host runs. The final independent review assessed each of them (§13). None is accepted by the owner.

| # | Criterion (ROADMAP M06) | Implementation | Evidence (worker) |
|---|---|---|---|
| A1 | After the explicit migration step, `docker compose up` brings all services up healthy; readiness covers the database and pending migrations | `backend/docker-compose.yml`, built in M04 step 6 (2026-10-26) and unchanged since:<ul><li>`postgres`, digest-pinned with a `pg_isready` health check;</li><li>`api`, with a `probe` health check;</li><li>`migrate` and `cli` under the `tools` profile.</li></ul>`/health/ready` checks the database and the pending migrations, and the API never migrates | **Task 006**, project `religiontexts-t006v`: before migrating, both services were healthy and readiness answered 503 "1 migration(s) pending". `migrate` exited 0, then readiness answered 200 Healthy, and a second `migrate` had nothing to apply. With the database stopped, readiness answered 503 "The database is not reachable." and liveness 200. Data persisted across a restart of the stack.<br>**Task 007**, project `religiontexts-t007v`: the same migration sequence on the final image. Both projects used the shipped Compose file with an override for the image, port and dummy password only |
| A2 | A sample query is dispatched end to end through the custom Mediator | The endpoints in [`TextVersionEndpoints.cs`](../backend/ReligionTexts.Api/Endpoints/TextVersionEndpoints.cs) only call `IMediator.Send`; the handlers are in `ReligionTexts.Application/Corpus/Queries` | **Task 006:** `GET /api/text-versions?lang=en` answered 200. With the database stopped it answered 500 from the query, and an unknown key gave 404 from the handler.<br>**Task 007:** the Library's catalogue query and the reader's details query, both from the real frontend.<br>**Task 008:** the populated Library and the John reader on the imported text, and `smoke.ps1` 29/29.<br>These are checked at request level. The dispatch through the Mediator is shown by the code (task 001); the Mediator itself is not traced |
| A3 | Exactly five production projects; no MediatR; no unit-test projects | `ReligionTexts.sln`; `Directory.Packages.props` | **Task 006:** `dotnet sln list` shows 5 projects, and `dotnet list package --include-transitive` has no MediatR or test-framework package. Builds had 0 warnings and 0 errors. No project or package file changed in tasks 002–010 |
| A4 | The frontend loads in all three languages | `ReligionTexts.Web` (M05), served by the Api. Unchanged in this run | **Task 007:** 114/114. **Task 008:** 122/122. Both in Chrome, in en, uk and ru, at two widths (§8). Not claimed: screen readers, the full M05 accessibility matrix, other browsers and real devices |

## 5. Scope items and requirements

| Scope item (ROADMAP M06) | As built | Evidence |
|---|---|---|
| Five-project solution, area folders, custom Mediator, dependency injection | M04 steps 1–8, unchanged | A3 and A2. The onion references and area folders were checked statically (task 001) |
| API host and errors | Problem Details for 400, 404 and 500, with `traceId` equal to the log's `RequestId` | Tasks 004–006; Linux in task 006 |
| OpenAPI | `/openapi/v1.json` | Task 006: 200, OpenAPI 3.1.1, 3 paths |
| Health checks; the local-only `migrate` verb | As in A1 | A1 |
| **Configuration validation** ([INF-09](REQUIREMENTS.md#inf-09--configuration-and-secrets)) | **New in tasks 002–003.** Each mode checks the settings it needs before anything is composed, and reports problems by setting name, never by value. Usage errors are reported before any configuration is read, and curated-record errors get controlled messages. Details: [backend/README](../backend/README.md#configuration-and-its-validation) | Host: task 002, 50 PASS; task 003, 51 PASS.<br>Linux (task 006):<ul><li>absent, empty and malformed connection strings, with a password canary;</li><li>an empty store root and a missing store folder;</li><li>usage errors;</li><li>`help` and `probe` without configuration.</li></ul> |
| **Logging** ([INF-11](REQUIREMENTS.md#inf-11--structured-logging)) | **New in tasks 004–006.**<ul><li>JSON console lines with UTC timestamps and scopes;</li><li>one `RequestCompleted` entry per request, under a `RequestId` scope;</li><li>commands log to stderr under an `ExecutionId`, and their results stay on stdout;</li><li>safe correlated failure records;</li><li>client trace context is ignored;</li><li>EF Core's two duplicate failure events are not logged.</li></ul>Details: [backend/README](../backend/README.md#logging-and-correlation) | Task 004's HTTP and command runs.<br>Task 005: run 2 gave 400 PASS, 0 FAIL, 9 INFO. Its run 1 (396/4) had found a gap through EventSource sessions, which was then fixed.<br>Task 006: host 96 PASS, 0 FAIL, 1 INFO; Linux 76 PASS, 0 FAIL.<br>Log analyses in tasks 007 and 008: every line JSON, with no exception fields. The per-job part of INF-11 belongs to M08 |
| Backend `README.md` and `CLAUDE.md` | The README was updated in tasks 002–006. `CLAUDE.md` is unchanged | — |
| Compose under `backend/`: `postgres`, the backend image as `api`, `migrate` and `cli`, the web app served by the Api, `.env.example` | M04 step 6 (2026-10-26), unchanged in this run. The PostgreSQL image is `postgres:18` pinned by digest (OQ-54) | Tasks 006–008 used the shipped files with an override outside the repository |
| Frontend↔API wiring | Unchanged | Task 008's browser check, on the populated catalogue |
| Repository: `.gitignore`; `.gitattributes` [Recommended] | Both exist. All 16 changed paths use LF line endings (task 006) | Static |

**Requirements M06 cites:**
- **Current worker evidence:**
  - INF-01, INF-03, INF-04, INF-05, INF-08 (no package was added);
  - INF-09, INF-10;
  - INF-11, without the per-job part;
  - INF-12: builds, `smoke.ps1` 29/29, no unit tests;
  - INF-15;
  - SEC-02: the password only through the environment and a gitignored `.env`; a dummy was used in the checks and never printed;
  - INF-02, through the browser checks.
- **Static:**
  - INF-14: the backend and frontend `README.md` and `CLAUDE.md` files exist;
  - INF-17: the baseline is committed and pushed (§10.4); the M06 changes are not committed;
  - INF-18.
- **Later milestones:** INF-06 (M08) and INF-07 (M11/M12).

## 6. The tasks of run 20261107-001

Each task was one bounded Bridge task. Dates are local (Europe/Madrid).

| Task | Completed | Outcome | Work | Review findings in the next prompt, and corrections |
|---|---|---|---|---|
| 001 | 2026-11-07 | Succeeded | **Read-only audit.** It mapped each criterion and requirement and found two gaps: configuration validation (G1) and structured logging (G2). It also listed verification gaps and flagged stale STATUS wording. It changed nothing | Task 002's prompt took the audit "as useful evidence", but not its implementation details as owner requirements. It set five review corrections:<ul><li>`help` and `probe` stay before host creation;</li><li>validation is per mode, with no new source-folder requirement for the API or `migrate`, and no arbitrary Npgsql rules;</li><li>no database reachability in validation;</li><li>the catalogue's own validation is reused;</li><li>errors stay safe, without claiming that every runtime path is safe.</li></ul> |
| 002 | 2026-11-07 | Succeeded | **Configuration validation (INF-09).** 9 files. Usage errors are now reported before configuration is read, and curated-record load failures are mapped to one exception type | Its first run gave 48 PASS and 2 FAIL. The two failures were a harness defect (an empty expected text); the exit codes were correct. Run 2 gave 50 PASS.<br>Task 003's prompt found that the usage and catalogue errors still echoed arbitrary input: the invalid use of `rights revoke`, raw JSON parser messages, and source and profile keys |
| 003 | 2026-11-07 | Succeeded | **Controlled diagnostics** for usage and catalogue errors. 4 files. A record is named by its number, never by file name, key or parser text | 51 PASS, 2 INFO, 0 FAIL |
| 004 | 2026-11-08 | Succeeded | **Structured logging and correlation (INF-11).** 6 files. It found that Problem Details `traceId` was the Activity ID and that a client's `traceparent` was adopted. Correlation now uses the server's `RequestId` | A Windows-only warning (CA1416) was fixed.<br>One exploratory run without the Event Log override wrote 1 entry to the Windows Application log; it holds no canary.<br>Task 005's prompt raised three findings:<ul><li>raw exceptions in EF Core and exception-handler framework entries, with a canary user name in three records of `framework-events.tsv`;</li><li>no successful JSON command had been exercised;</li><li>an external Activity listener had not been tested.</li></ul> |
| 005 | 2026-11-08 | Succeeded | **Logging gaps closed.** 9 files.<ul><li>EF Core's raw failure events were lowered to Debug;</li><li>a safe handler for unexpected API failures;</li><li>a shared exception summary (type chain, validated SQLSTATE);</li><li>client trace context ignored;</li><li>a 404 or 500 requested without JSON no longer turns into a logged 500.</li></ul> | Run 1 (396/4) found that an EventSource session brought the hosting logger back, with the raw path. A provider-specific filter fixed it, and run 2 gave 400/0.<br>Its host runs wrote 20 Windows Application log entries. 8 of them, from run 1, carry a `RequestPath` scope, and 3 of those hold a dummy route canary.<br>Task 006's prompt found that the Debug level still exposed the raw exception when Debug or a Verbose session was enabled |
| 006 | 2026-11-08 | Succeeded | **EF Core boundary finalized:** the two duplicate events are ignored, and the README states the guarantee and its limits. **Linux verification** in an isolated Compose project. 2 files | Host 96/0/1; Linux 76/0.<br>A comment-only edit changed a DLL, so the host matrix was rerun on the final code.<br>A README edit led to the `-final` image rebuild, and the two images' `/app` were compared (§2) |
| 007 | 2026-11-08 | **Blocked**, for its real-text part | **Multilingual UI** on the final image: 114/114 on an empty catalogue. The John import could not be set up: `acquire` always fetches the terms page and the package over HTTPS, so no offline registration path exists. It proposed two setup options | Harness run 0 stopped before the browser started (a wrong expectation about resource fallback); fixed.<br>It found that `smoke.ps1 -Import` is not isolated by `-ComposeProject`, and that the script's JSON parse tolerates prefixes (§10.2) |
| 008 | 2026-11-08 | Succeeded | **Real text and reader**, using the owner-authorized registration fixture (§7): the import, smoke 29/29 with all 879 verses identical, the repeat import, and the browser 122/122. It resolves the part of task 007 that was blocked | Harness corrections, with the failed runs kept:<ul><li>a label in the dump checker;</li><li>a wrong column name in a count query;</li><li>browser run 1 (116/122) expected the wrong resource key for the Library's read link. The app was correct.</li></ul> |

## 7. Real-text verification (task 008)

**The registration fixture.** The owner authorized this method in task 008's prompt, as the smaller of the two options that task 007 proposed.
- **Scope check.** A read-only transaction on the live database showed that every row of the seven registration tables belongs to `ebible-russyn`:
  - 1 dataset, 1 rights evaluation, 9 usage decisions, 2 owner authorizations, 9 verdicts, 1 dataset version and 1 source file.
- **Export.** Because every row belongs to that source, the authorized whole-table export was used: `pg_dump --data-only` of the seven tables (7,694 bytes, no credentials). The dump checker passed 9/9.
- **Restore.** One transaction with error checking (exit 0) into the disposable `religiontexts-t007v` database, which held no content before. Afterwards the copy matched live in row fingerprints and counts, with 0 orphan rows; the rights and the package hash matched too.
- **Not copied:** works, texts, publications, revisions, divisions, segments and import runs. The import created its own content.
- **What it is not.** It is a registration copied from the existing acquisition. It is **not a fresh acquisition**:
  - the publisher's terms page and package were not fetched again;
  - **the publisher's current terms were not verified**;
  - the rights records are those of the original evaluation, which allows local storage and private reading only (D-103).
- **The package.** A byte-identical copy of the stored package: SHA-256 `32b2f25461bba5d45ac333bc4140009d762f1a04191e1ed3eb5de5a1a463baa6`, 1,733,575 bytes. It equals the provenance record. The original was not modified.

**Results** (all on the verification image):

| Check | Result |
|---|---|
| Unchanged `import ebible-russyn-john` | Exit 0, `Succeeded`, revision `01a1bb33-c63d-73df-a198-544c0f54beee`, 21 chapters, 879 verses, content digest `5d684d72c1d06b382132de8b23c70772459a72219d2dc6f43f08e49bde285bad` |
| Its standard output | The whole stdout (474 bytes) parses as one JSON document: no BOM, nothing before `{`, only a final newline after. Stderr held only JSON log lines |
| `scripts/smoke.ps1`, read-only, against the verification API and the copied store | **29/29.** **All 879 verses are identical** to the script's own extraction from the source package |
| Repeat import, run with the verification Compose files and env file | Exit 0, **`Unchanged`**, the same revision and digest. Its whole stdout (572 bytes) parses as JSON; ChatGPT later repeated this parse on the saved file (§3). The content tables are unchanged: 1 revision, 879 segments, 879 distinct keys |
| Live side | The live database got 0 new import runs. Its registration fingerprints and the original package files are unchanged |

## 8. Multilingual browser coverage

- **Browser:** Chrome 156.0.8078.80, headless, driven by playwright-core 1.56.1 from a tools folder outside the repository. No UI test project.
- **Target:** the verification API.
- **Cases:** en, uk and ru at 1440×900 and 360×780, each in a fresh browser profile.
- **Expected texts:** taken from the app's resource files, with the app's own fallback.

| Covered | Task 007 (empty catalogue), 114/114 | Task 008 (John imported), 122/122 |
|---|---|---|
| Start and language choice | The app starts in the language detected from the browser. The chosen language sets `html lang`, the stored preference, the document title and the language button | Reload keeps the language |
| Navigation and pages | Home, Library and Settings, with localized labels, in the wide menu and the narrow drawer | The populated Library: localized title and read link; the publication is marked `ru` |
| Persistence | A reload and a new tab keep the language | Switching the UI language inside the reader keeps the 30 verse texts identical, still marked `ru` |
| Reader | The not-found state for `/read/synodal-john/1`, never the error banner | <ul><li>Localized controls;</li><li>verse texts equal the API's source text, with `lang="ru"`;</li><li>paging to page 2;</li><li>next and previous chapter;</li><li>the chapter list to chapter 21, where *next* is disabled.</li></ul> |
| Errors and layout | <ul><li>0 unexpected console, page or network problems; the only exception is the expected 404;</li><li>no horizontal overflow.</li></ul> | 0 console, page or network problems |
| Screenshots | 24 | 30 |

Both tasks checked the server log too. Every line was JSON, with 0 exception fields and 0 raw EF Core failure events (10000, 10100).

## 9. Diagnostic and logging limits

These limits were established in tasks 005 and 006 and stay in force. The full text is in [backend/README, Logging and correlation](../backend/README.md#logging-and-correlation).

**What the guarantee covers.** It covers the application's diagnostic logs: the Api's .NET logging to the console, to the Windows Event Log on host runs, and to EventSource sessions. Database error texts still reach these places:
- **PostgreSQL's server log.** It records failed statements with their message, detail and hint, and failed logins with the user name.
- **Command results.** Stdout and the fixed stderr lines are results, not logs. Some quote what the operator typed, such as a revocation reason or a dataset key.
- **The database.** A failed import stores the error message in `import_run.message`.
- **EF Core's DiagnosticListener.** Ignoring the two events applies to logging only. EF Core still raises them with the exception, and a DiagnosticSource bridge session that asked for `SaveChangesFailed` received the database text.

**Opt-in sessions:**
- At Debug, routing entries quote the raw request path.
- At Information, EF Core's executed commands appear, with parameter placeholders.

**Paths reasoned about but not exercised:**
- an exception that escapes both handlers, which Kestrel would log whole;
- an import error that arrives after a successful commit: the import reports success with a note quoting the message, and no log entry records the error;
- the readiness check's own catch block;
- EF Core's concurrency event (10006) at Debug.

**Other limits:**
- **Problem Details** for 400 and 404 echo the client's own value back to the client. That value is not logged.
- **Requests that Kestrel rejects** before the application runs get no log entry.
- **Inbound trace context** is ignored. That is the current local implementation choice for a loopback-only deployment, not a policy. Whether a deployment behind a trusted reverse proxy should continue the proxy's trace is undecided.
- **EventSource sessions and the external Activity listener** were tested on the Windows host only, not inside the Linux container.

## 10. Open items

### 10.1 Mandatory before acceptance
1. **The final independent review** of tasks 002–010, including this report. **Done on 2026-11-08** by ChatGPT/Codex: no mandatory technical blocker, and acceptance as a local prototype recommended, with limits (§13).
2. **The owner's acceptance of M06.** It is not recorded in this report.

No implementation gap is known in M06's scope. Tasks 002–008 found none open, and task 009 found none while reconciling the documentation.

### 10.2 Optional follow-ups

None of these is an M06 criterion. Each would be a separate bounded task.
- **`scripts/smoke.ps1`.** It was not changed in this run.
  - `-Import` is not isolated by `-ComposeProject`. It would use the live image tag, `backend/.env` and, by default, the live source store.
  - Its JSON check merges stderr into the output and parses from the first `{`, so it tolerates prefixes.
  - Task 008 ran the script read-only, and parsed the repeat import's stdout whole, in its own step.
- **`dotnet run`** (Development, on the host) was not run in this run.
- **The paths and environments not exercised** (§9).

### 10.3 Owner questions

This report resolves none of them. The deployment and commit questions below were answered by the owner's closeout request of 2026-11-09 (Bridge run 20261109-002), as noted with each.
- **[OQ-49](OPEN_QUESTIONS.md#oq-49--host-storage-locations-for-source-files-and-backups): host storage for source files and backups.** As built, source files are in `data/source-files` inside the repository (gitignored), with a `SOURCE_FILES_DIR` override. Backups are not built.
- **[OQ-50](OPEN_QUESTIONS.md#oq-50--migration-execution-in-local-development-database-roles), its remaining parts.** As built, migrations run only through the explicit `migrate` command, and one database role serves both `migrate` and `api`.
- **[OQ-54](OPEN_QUESTIONS.md#oq-54--postgresql-image-and-deployment-files-of-the-application-database): the PostgreSQL image and deployment files.** As built: `postgres:18`, pinned by digest (PostgreSQL 18.6), with the files under `backend/`.
- **Deployment.** Should the live image be rebuilt and the live `api` container recreated with the M06 changes, and when? Does M06's acceptance require it? The roadmap's outputs include "a running stack".
  - *2026-11-09:* the owner's closeout request asked for the local deployment, which was done on that date (§10.4). Whether acceptance requires it remains the owner's assessment.
- **Commit.** Should the M06 changes and this documentation be committed and pushed, and when? Commit and push happen only when a task asks for it. That rule is in the Git section of the root [CLAUDE.md](../CLAUDE.md#git-d-048) and is [OQ-33](OPEN_QUESTIONS.md#oq-33--version-control-and-repository-hygiene)'s recommendation; D-048 itself records the official repository.
  - *2026-11-09:* the owner's closeout request asks for one commit and push to `origin/main`, made after the independent review of the closeout. The result is recorded in Bridge run 20261109-002.
- **Cleanup** of the verification resources (§11).
- **Windows Application log.** Task 004 left 1 test entry and task 005 left 20. Tasks 006–008 left none, and tasks 002–003 did not check. Single entries cannot be removed, only the whole log can be cleared.
- **Trace continuation behind a trusted reverse proxy.** This concerns a future public deployment, not M06.

### 10.4 Deployment status

- **Live application.** Compose project `religiontexts`, serving `http://127.0.0.1:8080` with the volume `religiontexts_pgdata`.
  - **Until 2026-11-09**, `religiontexts-api-1` ran `religiontexts-api:local`, image `sha256:18b5a0e1f4d1b3cbc18074a1bc5741a1459cb14aa375ec0bd79c18aacd011203`, created 2026-11-05. This was M05's final image, with **none of the M06 changes**.
    - Run 20261107-001 did not redeploy it.
    - Task 008 found it identical before and after its checks.
    - Task 009 observed both live containers up and healthy, using `docker ps` (read-only).
- **Deployment of 2026-11-09** (Bridge run 20261109-002, task 002; worker evidence, outside the repository in the owner's ChatGPT workspace under `ReligionTexts 2/closeout/20261109-002/`).
  - **Before.** Docker Desktop was started at the beginning of the task (`docker desktop start`). Its restart policy then brought both live containers up, healthy, with the 2026-11-05 image; their start times are those of that moment. That restart came from starting Docker, not from the deployment. The deployment's baseline was taken after it.
  - **Compose files.** Read-only inspection showed that the live containers were created from `backend/docker-compose.yml` alone, in project `religiontexts`. The deployment used the same file.
  - **Schema.** The database had one applied migration, `20261026092328_InitialSlice`. The source has the same single migration, and no migration file changed, so none was pending.
  - **Rollback image kept.** `religiontexts-api:rollback-m05-20261105` = `sha256:18b5a0e1…`.
  - **Built** `religiontexts-api:local` = `religiontexts-api:m06-20261109`, `sha256:d73fccf6…` (§2).
  - **Recreated** only `api`, with `docker compose up -d --no-deps --no-build api`.
  - **PostgreSQL untouched:** the `postgres` container kept the same ID, image, start time and restart count (0), the same volume and the same Compose configuration. No migration, import, acquisition or rights command ran, and nothing was deleted.
- **Worker checks on the live stack after the deployment:**
  - `/health/live` 200; `/health/ready` 200, "The database is reachable and all migrations are applied."
  - `scripts/smoke.ps1`, run directly without `-Import`, against `http://127.0.0.1:8080` and `data/source-files`: **29/29**, and **all 879 verses identical** to the source package.
  - Read-only database fingerprints before and after: every content and registration table is identical. There are still 7 import runs, the newest from 2026-10-26, so none was added. The current revision is unchanged.
  - **Browser: 131/131.** Chrome 156, headless, playwright-core 1.56.1, a new browser context with empty storage for each case, at 1440×900 and 360×780, in en, uk and ru. The checks covered:
    - the Library, the Christianity tradition page, the John reader and Settings;
    - choosing the language, switching it inside the reader, and keeping it across a reload and across navigation;
    - verse texts equal to the API, marked `ru`;
    - no raw resource key on any of these pages;
    - the actual counts with their plural forms from each language's own resources: "21 chapters · 879 verses", "21 розділ · 879 віршів" and "21 глава · 879 стихов"; and "1 work · 1 text version", "1 твір · 1 версія тексту" and "1 произведение · 1 версия текста";
    - 0 console, page or network problems.
  - **Logs.** All 52 lines of the new container's output were JSON, with no exception field and no raw EF Core failure event. The `traceId` of a 400 and of a 404 each matched exactly one request record with that status. The test values in the two requests do not appear in the log.
  - **Not rerun:** the isolated fault checks (database outage, configuration errors). The independent review's runs on the verification image stand for them (§13), with their limits. The code they cover is unchanged. The deployed image differs from the verification image only in the frontend assemblies that carry the cleaned resources, and in the files that list their fingerprints (§2).
- **Rollback**, if ever needed: `docker tag religiontexts-api:rollback-m05-20261105 religiontexts-api:local`, then, in `backend/`, `docker compose up -d --no-deps --no-build --force-recreate api`. It changes no data.
- **Verification images.** `religiontexts-api:verify-t006-20261108` and `-final` (§2). They ran only in the disposable projects, which are stopped.
- **Repository.** `92a7080` is committed. On 2026-11-09, `git fetch origin main` showed GitHub's `main` at `92a7080`, equal to the local `main`. The M06, cleanup and closeout changes are uncommitted at the time of writing. Their commit and push are authorized to follow the closeout's independent review, and the result is recorded in Bridge run 20261109-002.

## 11. Resources left in place

Nothing was removed. Task 009 observed these with read-only Docker listings. All containers are stopped. On 2026-11-09 (Bridge run 20261109-002) read-only listings showed the same containers, volumes, networks and images still present. The deployment added two image tags: `religiontexts-api:m06-20261109` (the deployed image) and `religiontexts-api:rollback-m05-20261105` (the previous live image).
- **Containers:**
  - `religiontexts-t007v-api-1` and `religiontexts-t007v-postgres-1`;
  - `religiontexts-t006v-api-1`, `religiontexts-t006v-postgres-1` and `religiontexts-t006v-negative-api`;
  - `religiontexts-cv-postgres-1`.
- **Volumes:**
  - `religiontexts-t007v_pgdata`, which holds the registration fixture, the imported John and two import runs;
  - `religiontexts-t006v_pgdata`;
  - `religiontexts-cv_cvdata`.
- **Networks:** `religiontexts-t007v_default`, `religiontexts-t006v_default` and `religiontexts-cv_default`.
- **Images:** `religiontexts-api:verify-t006-20261108` and `religiontexts-api:verify-t006-20261108-final`.
- **Files outside the repository:**
  - the evidence folders (§1), including task 008's registration export, which holds rights metadata and no credentials;
  - the package copy in a worker scratch folder.

## 12. Documentation reconciled in tasks 009 and 010

**Task 009:**
- **[STATUS](STATUS.md):**
  - the M06 row, the current work, and the repository and application state;
  - the documentation reorganization's commit;
  - a follow-up row for M06.
- **[ROADMAP](ROADMAP.md):** the M06 row of the status overview, and a status line in the M06 section. Its scope and acceptance criteria are unchanged.
- **[DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md):**
  - §6, §7 and §9 now separate the design from the current behaviour, for the connection string, secret files and user secrets;
  - the new §13 records the M06 changes.
- **[The documentation map](README.md):** this report's row and the file count.
- **Unchanged:**
  - application code, configuration, data, decisions, open questions and acceptance criteria;
  - `backend/README.md`, which task 010 later changed;
  - historical M05 records and frozen evidence.

**Task 010** corrected three precision issues found in review:
- **DOCKER_DEPLOYMENT §13.** It now separates the Api's JSON console records from Docker Compose's presentation of them. It gives `docker compose logs --no-color --no-log-prefix api` for reading JSON lines, and it notes that not every output line is an application record.
- **This report, §3 and related wording.** They now record the one evidence-file parse that ChatGPT repeated, and claim no broader independent check.
- **`backend/README.md`.** A dated note now follows the block that records tasks 004–006's checks. It points to the later browser, import, fidelity and repeat-import checks of tasks 007 and 008, and keeps the earlier block as written. Because the file is a build input, §2 records it as the only difference from the image's inputs.
- **STATUS.** The list of uncommitted work now includes task 010's documentation.

## 13. Independent review of 2026-11-08 (ChatGPT/Codex)

**Source and authorship.**
- The reviewer is Codex/ChatGPT, working separately from Claude Code, which implemented the changes. The review was done on 2026-11-08 (Europe/Madrid), with the owner's consent to a final review and an additional Markdown and cleanup audit.
- Its report is `FINAL-REVIEW.md`, written in Russian and kept outside the repository with its materials, in the owner's ChatGPT workspace under `ReligionTexts 2/m06/independent-review/`. The materials are the runtime results, the API log, the smoke output, the configuration results, the live stack's state before and after, the file and style audits, and the executable check scripts.
- This section renders the reviewer's findings and limits in English. It was recorded on 2026-11-09 in Bridge run 20261109-002. **The reviewer's own text is authoritative.**
- The review deleted nothing and did not edit the repository.

**Conclusion.**
- Within the reviewed scope, no mandatory technical blocker was found in M06. The reviewer recommends accepting the M06 implementation as a local prototype, with the limits below. This is the reviewer's recommendation. It is not the owner's acceptance, and it does not authorize deployment, commit, push or the next milestone.
- At the time, the running Docker stack still used the M05 image. The new code was checked technically on a separate image and a separate database. The reviewer noted that if the owner made updating the running application part of M06's completion, deployment remained a separate necessary step. (It was done on 2026-11-09: §10.4.)
- The review did not change the milestone's status in the repository.

**What the reviewer checked independently:**
- **Code.** It read the final changes to the configuration, the command line, the error handlers, `RequestLogging`, `ExceptionSummary`, `IgnoreClientTraceContext`, the JSON catalogue and the Infrastructure registration. It checked the chain endpoint → `IMediator` → handler, the solution's composition and the central dependencies.
- **Build manifest.** It compared the 205 files of the historical build manifest: 204 match. Only `backend/README.md` differs, after the documentation correction of task 010. There was no rebuild in the review.
- **Runtime assertions.** 30 successful assertions on `religiontexts-t007v`, port `127.0.0.1:18217`, image `sha256:01b974572df63af2aceed6654e3d1e8fa11a2ddf76f4d61e56da2420c94b05c0`.
- **Smoke.** It ran `scripts/smoke.ps1` directly, without `-Import`, with the test URL and the existing copy of the source: 29/29, with all 879 verses identical character for character to an independent extraction from the USFX.
- **Health and errors.**
  - It checked health live and ready, the catalogue, OpenAPI, 400 and 404.
  - With only the test database stopped: live 200, ready 503, and a catalogue request 500 without exception details. After the test database started again, readiness returned to 200.
- **Correlation.**
  - For 400, 404 and 500, the response's `traceId` matched exactly one request-completion record with the right status. For the 500 there is a safe failure record.
  - All saved API records parse as JSON. They contain no `Exception` field and none of the check values placed in the path or query.
- **Configuration.** Four extra runs of the existing image, without network or volumes:
  - `help` without configuration;
  - a missing connection string;
  - a malformed connection string with a check value;
  - a wrong `rights` argument, before configuration is read.

  The exit codes were 0, 1, 1 and 2, as expected. The check value was not printed.
- **Live stack untouched.** The working containers had the same IDs, image, start time and restart count before and after the review. The test containers were stopped again, the one-off configuration containers ran with `--rm`, and no volume was deleted.
- **Docker availability.** Docker was unavailable at first. The review continued after the owner reported starting it, so the live containers' start times differ from older reports because of that start, not because of the reviewer. The before-and-after comparison of the live stack covers only the review's own checks.

**The criteria, as the reviewer assessed them:**

| Criterion | Reviewer's assessment |
|---|---|
| A1: explicit migration, a healthy stack, readiness of the database and migrations | Enough evidence for technical acceptance. The existing migrated database, health, the database failure and the recovery were checked independently. The fresh-migration and pending-migration sequence rests on the worker's checked materials from tasks 006–007 and was not rerun |
| A2: a request through the custom Mediator | The dispatch code was reviewed; the real API and reader were checked independently by the smoke run |
| A3: five production projects, without MediatR or unit-test projects | Confirmed statically from the solution and the package declarations. The build and the full transitive-package check are the worker's evidence (task 006) and were not repeated |
| A4: the frontend in en, uk and ru | The worker's browser materials from tasks 007–008 (scenarios, results and selected screenshots) were accepted. The browser was not rerun independently. This does not mean a full accessibility check or other browsers |

**Limits the reviewer kept.**
- The diagnostic limits of §9 stay: the Debug level and the DiagnosticListener, PostgreSQL's server log, the command results and `import_run` messages, the rare paths not exercised, and the tracing checks done on Windows only.
- There is no claim that every possible diagnostic channel is safe.
- OQ-49, OQ-50 and OQ-54 are not closed by the review.

**In the same review, also outside M06's criteria:**
- **A Markdown audit.**
  - There are 65 Markdown files on disk: 55 tracked by Git, this report (then untracked), and 9 in the ignored `data/verification`. So the map's "65 in the repository" means the local project tree, not a Git clone.
  - All 65 are accounted for in the [documentation map](README.md) with a stated purpose, and the structure is coherent. Documents that overlap in facts, such as the M05 records, or TERMINOLOGY and M05_TERMINOLOGY_REVIEW, have different purposes. Removing them would break the acceptance trail and the Bridge links.
  - The reviewer's own check of 1,451 Markdown links and anchors found 7 missing paths, all inside frozen evidence files, and 0 unresolved anchors in its scope. These are a subset of the worker's known 8. It does not claim a full GitHub-rendering check or a check of external URLs.
  - The audit covers structure and purpose. It does not re-check the research, scholarly or legal claims in those documents.
- **Cleanup candidates**, with nothing deleted:
  - the `bin`/`obj` folders of the five projects, the main candidate for a separate cleanup;
  - `data/verification`, which is historical evidence and must not be deleted as logs or rubbish;
  - the four F3 resource keys. They were later removed in Bridge run 20261109-001 ([frontend/README, Known gaps](../frontend/README.md#known-gaps)).

**The reviewer's proposed next steps:**
1. The owner accepts or refines the conclusion, including whether deployment is needed for M06's completion.
2. A documentation task records this conclusion in the project and links it from STATUS, keeping the independent authorship and, if acceptance is not yet given, the owner's acceptance as pending. This section and the STATUS update of 2026-11-09 do that.
3. A separate small cleanup task: an explicit list of `bin`/`obj` folders and, optionally, F3. It should not be mixed with deployment or with deleting evidence, and nothing is deleted until a concrete list is approved.

**Later disposition (2026-11-09).** The cleanup proposal above is historical and was superseded by the file-necessity audit in Bridge run 20261108-002 and its independent review. Routine deletion of generated bin/obj folders is not planned. That audit justified no whole-file or CSS removal. The approved localization cleanup (20 resource entries) was completed and independently reviewed in run 20261109-001. No further file deletion is authorized by this historical proposal.

## 14. Closeout of 2026-11-09 (Bridge run 20261109-002)

The owner asked for M06's closeout to be completed in one round: bounded documentation corrections, the local deployment and verification, then one commit and push after an independent review. This report records what the worker did and observed; it records no owner acceptance.
- **Deployment and its checks:** §2 (the deployed image) and §10.4.
- **Documentation corrections** in current documents only. Historical records, decision records and the status of every open question are unchanged.
  - STATUS and this report §10.3 now cite the commit rule from the root CLAUDE.md and OQ-33, not D-048.
  - OPEN_QUESTIONS (OQ-19) and TECHNICAL_CONSTRAINTS record the as-built browser storage. OQ-19 stays open.
  - OQ-54 records the current PostgreSQL image as an observation; the question stays open.
  - The ROADMAP's duplicate M05 item number is fixed, with a note mapping 6a, 6b and 7.
  - PROVENANCE_AND_RIGHTS §8 points to the two limited authorizations of D-103.
  - DOCKER_DEPLOYMENT §4 marks the as-built source store; OQ-49 stays open. §13 records the deployment.
  - frontend/README points to the add-a-language steps and states the plural keys per language.
  - The deployment-state sentences in backend/README and frontend/README now point to STATUS.
- **The README edits came before the build.** Both READMEs are in the build context, so the deployed image's inputs equal the files as they stand after this closeout.
