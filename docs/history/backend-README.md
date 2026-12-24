# ReligionTexts — Backend

The backend is four of the five production projects of the ReligionTexts modular monolith (D-085). The fifth, `ReligionTexts.Web`, is in [`../frontend`](../frontend/README.md).

> **Status (2026-10-26):** M04 implementation blueprint **steps 1–8 of 8** are implemented. Steps 4–8 were built on the real-text scope of owner decision OD-RT (D-102, D-103): the Russian Synodal Gospel of John from eBible. The backend now has:
> - the domain types for sources, rights, import runs and the corpus;
> - the CQRS requests;
> - `AppDbContext` with the reviewed migration `InitialSlice`;
> - the eBible USFX adapter;
> - a read-only API;
> - local CLI verbs;
> - Docker Compose (this folder).
>
> The stack runs at <http://127.0.0.1:8080>. Details, verification results and limitations: [blueprint §12.1 and §14](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#14-real-text-slice-od-rt-d-102-d-103). The current project state: [STATUS](../docs/STATUS.md).

## Projects

| Project | Responsibility (D-085, [ONION_CQRS_MODULES §2](../docs/architecture/ONION_CQRS_MODULES.md)) | Project references | Packages |
|---|---|---|---|
| `ReligionTexts.Domain` | Entities, value objects, invariants | none | none |
| `ReligionTexts.Application` | Commands, queries, handlers, custom Mediator, `IAppDbContext`, API contract records | Domain | `Microsoft.EntityFrameworkCore` (provider-independent), `Microsoft.Extensions.DependencyInjection.Abstractions` |
| `ReligionTexts.Infrastructure` | `AppDbContext`, EF Core configurations and migrations, PostgreSQL-specific code | Application | `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions` |
| `ReligionTexts.Api` | ASP.NET Core host and composition root: read-only endpoints, Problem Details, DI, configuration, health checks, the curated source records (`Curation/`), the curated catalogue record (`Curation/Library/catalogue.json`, M07-A), the curated bibliography record (`Curation/Sources/bibliography.json`, M07-D), the curated dating record (`Curation/Library/datings.json`, M07-E), the curated editorial-text record (`Curation/Library/editorial-texts.json`, M07-F), the curated publication date record (`Curation/Corpus/publication-dates.json`, M07, run 20261115-001) the first corpus batch manifest (`Curation/Corpus/first-batch.json`, M08), the optional hosted import worker (`Background/ImportJobWorker.cs`, off by default) and the local CLI verbs `migrate`, `acquire`, `import` (with `validate`, `publish`, `reject`), `jobs`, `batch`, `catalogue`, `bibliography record`, `dating record`, `dating publications`, `editorial record`, `rights revoke`, `probe` | Application, Infrastructure, Web (hosting only; `Aliases="web"` against CS0433) | `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.EntityFrameworkCore.Design` (private, tooling) |

The Api references Web only so that it can serve Web's compiled static files (blueprint §5). Api code never uses Web types. Web references no backend project.

```
Domain  <-  Application  <-  Infrastructure
               ^                  ^
               +------ Api -------+  --(static files only)-->  frontend/ReligionTexts.Web
```

Business areas (Sources, Library, Corpus, …) are folders and namespaces inside these projects, not projects (D-086). Folders are created only when a feature needs them (D-093).

## Solution-wide configuration (repository root)

| File | Purpose |
|---|---|
| `ReligionTexts.sln` | The solution (classic `.sln` format; .NET 10 defaults to `.slnx`) |
| `Directory.Build.props` | `net10.0`, nullable reference types and implicit usings for every project |
| `Directory.Packages.props` | Central package management: every NuGet version is pinned there, with transitive pinning |
| `nuget.config` | Restores from nuget.org only, independent of machine-level package sources |
| `.config/dotnet-tools.json` | Local tool manifest: `dotnet-ef` |

<a id="pinned-package-versions"></a>

### Package versions

Every NuGet version is pinned in [`Directory.Packages.props`](../Directory.Packages.props), and the `dotnet-ef` tool in [`.config/dotnet-tools.json`](../.config/dotnet-tools.json). Those two files are the one record of the versions; the table above says which project uses which package. The constraints that hold for them:
- **Transitive pinning:** a pinned version also applies to transitive references, so the EF Core and ASP.NET Core families resolve to one servicing release. That is why `Microsoft.EntityFrameworkCore.Relational` is pinned although no project references it directly.
- **One servicing release:** the Microsoft packages and the `dotnet-ef` tool use one .NET 10 servicing release from nuget.org, 10.0.16 in both files since 2026-12-24. `Npgsql.EntityFrameworkCore.PostgreSQL` and `EFCore.NamingConventions` are not Microsoft packages and have their own versions.
- **`Microsoft.EntityFrameworkCore.Design`** is a private (tooling) asset of the Api only.

Frontend packages are listed in [`../frontend/README.md`](../frontend/README.md). To add or update a package, see [Package checks](#package-checks-sec-10-inf-03-inf-04). The SDK and Docker images observed are in [Development environment](#development-environment-dated-observations).

## Commands

Build, from the repository root:

```powershell
dotnet tool restore                      # installs the pinned dotnet-ef
dotnet restore
dotnet build ReligionTexts.sln
dotnet sln ReligionTexts.sln list        # five production projects and two test projects
```

Test, from the repository root:

```powershell
dotnet test --project tests/ReligionTexts.UnitTests          # no Docker needed
dotnet test --solution ReligionTexts.sln                     # all tests; the integration tests start their own PostgreSQL, need Docker
dotnet test --project tests/ReligionTexts.UnitTests --filter "ClassName~UsageRightsTests"   # one class
pwsh -NoProfile -File engineering/check-references.ps1       # allowed project references; no output when correct
```

Failing tests exit with code 2; no matching or discovered test exits with 8. `Properties/launchSettings.json` of both test projects sets `TESTINGPLATFORM_TELEMETRY_OPTOUT=1`, the [documented switch](https://learn.microsoft.com/en-us/dotnet/core/testing/microsoft-testing-platform-telemetry) for the telemetry of the test platform; `--no-launch-profile` would turn the telemetry on again. Test rules: [.claude/rules/tests.md](../.claude/rules/tests.md).

### Docker (this folder)

Compose project `religiontexts`. Run these commands in `backend/`. They need `backend/.env`, copied from [`.env.example`](.env.example), which is gitignored.

| Purpose | Command |
|---|---|
| Start (PostgreSQL and the API with the reader) | `docker compose up -d`, then open <http://127.0.0.1:8080> |
| Stop | `docker compose stop` (or `docker compose down`; the volume stays). **Never** `down -v` |
| Build after code changes | `docker compose build api`, then `docker compose up -d` |
| Apply migrations (never automatic) | `docker compose --profile tools run --rm migrate` |
| Acquire the eBible `russyn` package | `docker compose --profile tools run --rm cli acquire ebible-russyn` |
| Import John (repeatable; unchanged input imports nothing; a new input is held for an owner decision, M08) | `docker compose --profile tools run --rm cli import ebible-russyn-john` |
| Import jobs and the first batch (M08) | `cli jobs status`, `cli batch readiness`: see [Durable imports and the first corpus batch](#durable-imports-and-the-first-corpus-batch-m08-run-20261116-001) |
| Record the curated traditions (repeatable; needs no work) | `docker compose --profile tools run --rm cli catalogue traditions` |
| Record the curated work associations (repeatable; after the import) | `docker compose --profile tools run --rm cli catalogue associations` |
| Record the curated collections (repeatable; after the import; M07-B) | `docker compose --profile tools run --rm cli catalogue collections` |
| Record the curated reference schemes and canonical schemes (repeatable; after the import; M07-C) | `docker compose --profile tools run --rm cli catalogue schemes` |
| Derive and record the segment locators (repeatable; after `catalogue schemes`; M07-C) | `docker compose --profile tools run --rm cli catalogue locators` |
| Record the curated bibliographic references (repeatable; needs no work; M07-D) | `docker compose --profile tools run --rm cli bibliography record` |
| Record the curated dating hypotheses of works (repeatable; every work and cited reference must exist; M07-E) | `docker compose --profile tools run --rm cli dating record` |
| Record the curated publication date claims (repeatable; every publication, cited reference and evidence dataset must exist; stored, never displayed; M07, run 20261115-001) | `docker compose --profile tools run --rm cli dating publications` |
| Record the curated editorial texts of traditions (repeatable; every tradition and cited reference must exist; drafts until the owner approves a wording; M07-F) | `docker compose --profile tools run --rm cli editorial record` |
| Store the base-layer character count of every complete revision that has none (repeatable; never replaces a count; M08, run 20261116-002) | `docker compose --profile tools run --rm cli counts record` |
| Record the curated reference names and abbreviations of works (repeatable; every work must exist; never changes a recorded name; M10) | `docker compose --profile tools run --rm cli catalogue reference-names` |
| Build, keep or remove the lexical search data (repeatable; only for datasets whose LexicalIndexing and reading verdicts are Allowed; M10) | `docker compose --profile tools run --rm cli search index` |
| The reference-based alignment of a work's readable versions (read-only; `--scheme <key>`, `--revision <id>` repeatable; M08) | `docker compose --profile tools run --rm cli align john` |
| Revoke an owner authorization | `docker compose --profile tools run --rm cli rights revoke ebible-russyn PrivateReading --reason "…"` |
| Smoke and fidelity checks | `./scripts/smoke.ps1` from the repository root (`-Import` adds a repeat import) |

Where things are:
- **Database:** Docker volume `religiontexts_pgdata`. PostgreSQL has no host port; `docker-compose.dev.yml` publishes `127.0.0.1:55432` when needed.
- **Stored source packages:** `data/source-files/` (gitignored). It is mounted only into the `cli` service.
- **Terms evidence:** `data/sources/ebible-russyn/evidence/`.

### Configuration and its validation

Settings come from `appsettings.json`, `appsettings.{Environment}.json` and environment variables (`ConnectionStrings__Main`, `SourceFiles__Root` and, optionally, `ConnectionStrings__Analysis`). The API also reads command-line arguments; the commands do not. In Docker, Compose sets `ConnectionStrings__Main` from `backend/.env`, and the image sets `SourceFiles__Root=/data/source-files`.

Before anything is composed, `ReligionTexts.Api/Configuration/StartupConfiguration.cs` checks what the mode needs (INF-09):

| Mode | Settings it needs | Checks |
|---|---|---|
| API (no verb) | `ConnectionStrings:Main` | Set, not empty, and accepted by Npgsql: syntax, keywords, value types and required parts such as `Host`. The check uses Npgsql's own parser and data-source validation and adds no rules |
| API (no verb), optional (M11, run 20261208-001) | `ConnectionStrings:Analysis` | Not set is valid: the reader then says that model suggestions are not available in this copy. Set, it must not be empty and must pass the same Npgsql check as `ConnectionStrings:Main`; the message never quotes the value. It is the read-only connection to the local M11 analysis database ([D-122](../docs/architecture/ARCHITECTURE_DECISIONS.md#d-122), [D-123](../docs/DECISIONS.md#d-123)); the commands do not read it. *M12.1 (D-127, 2026-12-24):* not set, the reader reads the analysis schemas of the application database instead (an empty analysis scope still answers *NotConfigured*) |
| `migrate`, `rights revoke`, `catalogue traditions`, `catalogue associations`, `catalogue collections`, `catalogue schemes`, `catalogue locators`, `catalogue reference-names`, `bibliography record`, `dating record`, `dating publications`, `editorial record`, `counts record`, `search index`, `align` | `ConnectionStrings:Main` | As for the API |
| `acquire <source>` | `ConnectionStrings:Main`, `SourceFiles:Root` | As for the API. `SourceFiles:Root` is set, not empty, a valid path and not a file. A folder that does not exist yet is allowed: the store creates it when it saves a file |
| `import <profile>`, `import validate <profile>`, `jobs work`, `batch readiness`, `batch run` (M08) | `ConnectionStrings:Main`, `SourceFiles:Root` | As for `acquire`, and the folder must exist |
| `import publish`, `import reject`, `jobs enqueue`, `jobs status`, `jobs cancel` (M08) | `ConnectionStrings:Main` | As for the API |
| Every mode (M08) | `ImportJobs:*` (optional) | Seconds from 0 to 86400 and integers where set; the lease at least 5 s and at least twice the heartbeat; an attempt time limit above zero; 1–10 attempts; a batch of 1–10,000; the retry maximum not below its base; `Worker:Enabled` true or false. Problems are listed by setting name |
| `probe [url]`, `help` | None | None |

- **On a problem:** exit code 1. Standard error lists every problem by setting name, never by value: `Configuration error: the API cannot start. Nothing was changed.` (or `the 'import' command cannot run`), then one line per problem. An `appsettings` file that is not valid JSON is reported the same way, by the file's path, without the parser's details.
- **Not part of the check:** whether the database is reachable and accepts the credentials, and whether the store folder is writable. The check never connects to the database, creates a folder or writes a file. `/health/ready` answers 503 until the database is reachable and migrated.
- **Unexpected runtime failures**, such as a command that cannot reach the database, end with exit code 1 and one controlled line that names the exception types and an execution ID, without the exception's message or stack trace. See [Logging and correlation](#logging-and-correlation).
- **Malformed command lines** are usage errors (exit code 2), reported before any configuration is read. Only the verb is echoed. An unknown use in `rights revoke` is reported by the argument's name (`<use>`) and the list of supported uses, not by the value given.
- **Curated source records** (`Curation/*.json`, next to the application) are used only by `acquire` and `import`. Both look them up before they take a lock, read the database or download. A problem ends the command with exit code 1 and `CuratedSourceRecordsException: …`, without a stack trace. The message names the folder, or the record by its number in file-name order (`Curated record 2 of 3`), and the category:
  - the folder does not exist or cannot be read;
  - a record cannot be read;
  - a record is not well-formed JSON, or does not match the record format (an unknown, missing, null or wrongly typed property), with the line and byte position;
  - a record's source key differs from its file name;
  - an import profile key is defined more than once.

  It never quotes file names, keys, JSON property names or paths, or the parser's message. The commands' own checks are separate: an unknown source or profile is reported as `NotFoundException` and names the requested key.
- **ASP.NET Core's own settings** (ports and URLs, logging, `AllowedHosts`) are not part of this check; the framework checks them when it uses them.
- **Checked on 2026-11-07** (run 20261107-001, tasks 002 and 003). The published Api ran on Windows outside Docker (`dotnet ReligionTexts.Api.dll`), with dummy settings and canary values; task 002 also used a disposable PostgreSQL project on a loopback port. The evidence is kept outside the repository. `dotnet run` itself was not run.

### Logging and correlation

Logs go to the console (INF-11). On Windows host runs, ASP.NET Core's default EventLog provider also writes `Warning` and above to the Windows Application log; the Linux image has no such provider. The format is set in the `Logging` section of `appsettings.json`. The rest is in `ReligionTexts.Api/Program.cs`, `Diagnostics/` and `Errors/UnexpectedExceptionHandler.cs`, and for EF Core in `ReligionTexts.Infrastructure/DependencyInjection.cs`. No logging package is used.

**Format:**
- **Production**, which covers the image and any run without `ASPNETCORE_ENVIRONMENT`, uses the built-in JSON console formatter: one JSON object per line. Each object has these fields:
  - `Timestamp`: UTC, round-trip format, ending in `+00:00` (the JSON escapes the plus sign as `\u002B`);
  - `EventId`, `LogLevel`, `Category` and `Message`;
  - `State`: the entry's structured fields;
  - `Scopes`.
- **Development** (`appsettings.Development.json`, which `dotnet run` uses) uses the simple formatter: one readable line per entry, with a UTC timestamp ending in `Z` and the scopes after `=>`. The fields and the correlation are the same; only the layout differs.
- **Levels:** `Information` by default, and `Warning` for `Microsoft.AspNetCore` and `Microsoft.EntityFrameworkCore`. Two EF Core events are never logged (see **Failures** below).

**HTTP requests.** `RequestLogging` runs first in the pipeline. It writes one `RequestCompleted` entry per request:
- Category `ReligionTexts.Api.Diagnostics.RequestLogging`, event 1.
- Level `Information`, or `Error` for status 500 and above.
- Fields `Method`, `Route`, `StatusCode` and `ElapsedMilliseconds`.

What the fields contain:
- **`Route`** is the template of the endpoint that routing matched, never the path itself. Examples: `/api/text-versions/{key}`, `/api/{**path}`, `{*path:nonfile}` for the reader's pages, `css/app.css` for a static file. A request that matches no endpoint gets `(unmatched)`.
- **`Method`** names the standard methods. Any other method is logged as `OTHER`.
- **`RequestId`** is a scope on every entry written during the request, including the framework's. It is `HttpContext.TraceIdentifier`, which Kestrel generates (for example `0HNPTG4LG4K2D:00000001`).
- **Problem Details** return the same value as `traceId`. To find the log entries of a failed request, search for its `traceId`.

Never logged: the path or route values, the query string, headers, cookies and the body.

**ASP.NET Core's hosting logger is off.** `Program.cs` switches off `Microsoft.AspNetCore.Hosting.Diagnostics` for every provider. That logger writes request entries with the full URL and query string. It also opens a request scope, `RequestPath`, which holds the raw path. Once any one provider enables the logger, that scope reaches the entries of every provider. Two providers have their own rules that would otherwise win, so each gets its own filter:
- the EventSource provider, which a diagnostics session such as dotnet-trace or dotnet-monitor enables;
- Windows' EventLog provider.

**Activities and client trace context.** ASP.NET Core starts an Activity per request only when something listens for Activities, such as a tracing agent. The logger then adds the Activity's `TraceId`, `SpanId` and `ParentId` as a scope on every entry. `Diagnostics/IgnoreClientTraceContext.cs` is the propagator ASP.NET Core uses for incoming requests. It ignores the trace context and baggage a client sends: `traceparent`, `tracestate`, `baggage`, `Request-Id` and `Correlation-Context`. So a request's Activity starts a new trace:
- its `TraceId` is generated by the server;
- its `ParentId` is `0000000000000000`;
- no client value enters a scope.

Outgoing HTTP requests are not affected. Problem Details' `traceId` stays the `RequestId`, with or without an Activity. Ignoring incoming trace context is the current local implementation choice (see **Trace continuation** under **Remaining limits**).

**Local commands:**
- **Output streams.** Every log entry goes to standard error. Standard output carries only the command's result: JSON for `acquire`, `import` (and `import validate`, `import publish`, `import reject`), `jobs`, `batch`, `catalogue`, `bibliography record`, `dating record`, `dating publications`, `editorial record`, `counts record`, `search index`, `align`, `witnesses`, `witnesses record`, `witnesses show`, `rights record` and `rights revoke`, text for `migrate`, the usage text for `help`.
- **Scopes.** Each command that builds the host gets two scopes, on every entry including EF Core's:
  - `Command`: the fixed name `migrate`, `acquire`, `import`, `import validate`, `import publish`, `import reject`, `jobs enqueue`, `jobs work`, `jobs status`, `jobs cancel`, `batch readiness`, `batch run`, `catalogue traditions`, `catalogue associations`, `catalogue collections`, `catalogue schemes`, `catalogue locators`, `catalogue reference-names`, `bibliography record`, `dating record`, `dating publications`, `editorial record`, `counts record`, `search index`, `align`, `witnesses`, `witnesses record`, `witnesses show`, `rights record` or `rights revoke`;
  - `ExecutionId`: a new GUID of 32 hex digits.

  Arguments are never logged.
- **Entries** (category `ReligionTexts.Api.Tools.CommandLine`):
  - `CommandStarted` (10);
  - `CommandCompleted` (11), with `ExitCode` and `ElapsedMilliseconds`;
  - `CommandFailed` (12, `Warning`), a known failure, with `ErrorType`;
  - `CommandFailedUnexpectedly` (13, `Error`), with `ExceptionTypes` and `SqlState`.
- **Commands without a host.** `help`, `probe`, usage errors (exit code 2) and configuration errors (exit code 1) run before the host exists. They write no log entries and have no execution ID; their output is unchanged.
- **Flushing.** The host is disposed when a command ends, so the log is flushed before the process exits.

**Failures.** The log entry for an unexpected failure names only:
- the exception types, outermost first;
- PostgreSQL's `SQLSTATE`, when there is one and it has the five-character form (`Diagnostics/ExceptionSummary.cs`).

It never holds the exception's messages, its stack trace or other exception data. Those come from Npgsql and PostgreSQL. They can name the database user (`28P01`), or quote input and stored values (a trigger's or a constraint's message).

- **API.** `UnexpectedExceptionHandler` is the last exception handler. It takes every exception that `ProblemDetailsExceptionHandler` does not map and logs `RequestFailedUnexpectedly`:
  - category `ReligionTexts.Api.Errors.UnexpectedExceptionHandler`, event 2, `Error`;
  - fields `Method`, `Route`, `StatusCode`, `ExceptionTypes` and `SqlState`;
  - in the request's `RequestId` scope.

  It then answers with a 500 Problem Details without `detail`, as before. In .NET 10 the exception handler middleware writes its own entry, with the whole exception, only when no handler service handles the exception. Here one always does, so that entry is never written.
- **Clients that accept no JSON.** When the client's `Accept` header allows no JSON, both handlers keep their status and the response is empty. Before, a known 404 sent with `Accept: text/html` became a 500, and the middleware and Kestrel logged the whole exception, including the requested key.
- **Commands.** An unexpected failure logs `CommandFailedUnexpectedly`, exits with code 1, and prints one line instead of the full exception:

  `Failed unexpectedly: <exception types, outermost first> (SQLSTATE <code>). Execution ID <id>; …`

  Known failures still print `Type: message`, as before; their entry names only the type.
- **EF Core.** `QueryIterationFailed` (10100) and `SaveChangesFailed` (10000) hold the whole exception and only repeat it, so they are ignored (`ConfigureWarnings` in `DependencyInjection.cs`). They are not logged at any level, nor in an EventSource session at `Verbose`. The exception still propagates. Where it ends:
  - the API's `UnexpectedExceptionHandler` logs `RequestFailedUnexpectedly`;
  - a command logs `CommandFailedUnexpectedly`.

  Two paths handle a database exception themselves. Neither logs the exception:
  - **Readiness.** EF Core's `CanConnectAsync` returns false when the connection fails (wrong credentials, server unreachable), and the check reports `The database is not reachable.` It reports any other exception as `The database check failed: <type name>.` The health check service's entry (event 103, in the request's `RequestId` scope) holds only that description.
  - **Import.** It catches the exception, records the failed run in the database with the error's message, and rethrows it, so the command's failure entry follows. When the stored run shows that the commit succeeded, the import returns success instead, with a note that quotes the error's message in its result. No log entry records that error.

  EF Core's other error entries stay at `Error`. None of them holds an exception, also with EF Core logging at `Trace`:
  - `ConnectionError` (20004) names the configured database and server.
  - `CommandError` (20102) gives the SQL with parameter placeholders; values show as `'?'`. This includes the harmless entry that `migrate` logs for a missing history table.
  - `TransactionError` (20205) says only that a transaction failed.
- **Npgsql** writes no log entries: its data source is built without a logger factory.

**Where database error texts still appear.** These guarantees cover the application's diagnostic logs: the entries the Api writes through .NET logging to the console (which `docker compose logs api` shows), to Windows' Event Log on host runs, and to EventSource sessions. The full error texts still reach places that are not those logs:
- **PostgreSQL's own server log** (`docker compose logs postgres`). The server logs each failed statement with its error message, detail and hint, which can quote input and stored values, and each failed login with the user name.
- **Command results**: see **Command output is not a log** below.
- **The database**: a failed import keeps the error's message in its import run.
- **EF Core's DiagnosticListener**: see **Remaining limits**.

**Command output is not a log.** Standard output and the fixed lines a command writes to standard error are the command's result, not log entries. The fixed lines are:
- `Failed unexpectedly: …`;
- `Type: message`;
- `Configuration error: …` and its problem lines;
- the usage text.

Some of them quote what the operator typed, as before:
- `rights revoke`'s JSON includes the revocation reason in the verdict reason;
- `NotFoundException` and `DomainInvariantException` name the dataset key.

**Remaining limits:**
- **Debug and diagnostics sessions are explicit opt-ins.** The two EF Core events stay absent with EF Core logging at `Debug` or `Trace`, and in an EventSource session at `Verbose`. Such a session still receives the entries of every category at its own level:
  - at `Debug`, ASP.NET Core's routing entries quote the raw request path;
  - at `Information`, EF Core's executed commands appear, with parameter placeholders.

  EF Core's `OptimisticConcurrencyException` event (10006, `Debug`) still holds EF Core's own concurrency exception, which carries no database text. This was not exercised.
- **EF Core's DiagnosticListener.** Ignoring applies to logging only: EF Core still raises both events, with the exception, on its DiagnosticListener. They reach an in-process subscriber, or a diagnostics session that asks the DiagnosticSource bridge (`Microsoft-Diagnostics-DiagnosticSource`) for them. A bridge session that asked for `SaveChangesFailed` received the database's error text.
- **Escaped exceptions.** Kestrel logs the whole exception when an exception escapes both handlers. That happens when the response has already started or a handler itself fails. No endpoint writes its response before its database calls finish.
- **Imports.**
  - A failed import still stores the error's message in its import run in the database, as before.
  - An error can arrive after the commit succeeded. The import then reports success with a note that quotes the error's message, and no log entry records that error. This path was not exercised.
- **Problem Details echo some input to the client, as before.** The `detail` of a 400 (a value that cannot be bound) and of a 404 (an unknown key) contains the client's own value. It is not logged.
- **Requests that Kestrel rejects** before the application runs, such as a malformed header line or an unsupported HTTP version, get no entry. Kestrel logs them only at `Debug`, which is off.
- **Trace continuation.** A request never continues the trace of a client or a proxy. This is the current local implementation choice for a loopback-only deployment, not a policy. Whether a deployment behind a trusted reverse proxy should continue that proxy's trace is not decided; it would need a different propagator.
- **Checked on 2026-11-08** (run 20261107-001, tasks 004 to 006).
  - **Windows host.** The published Api ran outside Docker, against disposable PostgreSQL databases. The checks covered:
    - query, connection and write failures, including write failures whose database messages quote the input;
    - EF Core logging at `Trace`;
    - EventSource sessions at `Informational` and `Verbose`, and a DiagnosticSource bridge session;
    - the Windows Event Log;
    - an external Activity listener (a startup hook outside the repository);
    - one successful `rights revoke` on synthetic rights metadata.
  - **Linux container** (task 006). An image was built from the working tree under its own tag and run in its own Compose project, with its own volume and port and a dummy password. The checks covered:
    - readiness reporting the pending migration before `migrate`, healthy after it, and nothing to apply on a second run;
    - OpenAPI, and 400, 404 and database-related 500 responses;
    - JSON logs, request correlation and the separation of command output from log entries;
    - one successful `rights revoke` on synthetic rights metadata;
    - readiness with the database stopped, and persistence across a restart of the stack;
    - configuration errors (absent and empty values, a malformed connection string, the store folder), and `help` and `probe` without configuration.

  Not checked: `dotnet run`, the browser load in en, uk and ru, and the import path where an error arrives after a successful commit. The running stack was not redeployed, so it does not have this code yet.
- **Later checks, 2026-11-08** (run 20261107-001, tasks 007 and 008). The block above records what tasks 004 to 006 checked, and is kept as written. Later checks ran on the isolated verification image `religiontexts-api:verify-t006-20261108-final`:
  - tasks 007 and 008 verified the actual frontend in a browser, in en, uk and ru;
  - task 008 also verified the John import, with all 879 verses identical to the source, and the repeat import (`Unchanged`, with the same revision).

  These are still not checked:
  - `dotnet run`;
  - the import path where an error arrives after a successful commit.

  On 2026-11-08 the running stack was still not redeployed. Its current deployment state is recorded in [STATUS §2](../docs/STATUS.md#2-repository-and-application-as-last-recorded). Details are in the [M06 acceptance report](../docs/M06_ACCEPTANCE_REPORT.md).

### Catalogue: traditions and work associations (M07-A)

The first block of M07, approved by the owner on 2026-11-09 (run 20261109-004). It moves the traditions, their names and the assignment of works to traditions from the frontend into the database and the API. It holds no collections, classification schemes, bibliography, datings or approved descriptions; those remain M07 work ([M07_PROGRESS](../docs/M07_PROGRESS.md)).

**Model.** Migration `20261109220020_CatalogueTraditions` is additive only: three tables and three indexes. It changes no existing table, trigger, function or extension.
- `tradition`: `id` (UUIDv7), `key` (unique), `decision_reference`, `recorded_at`.
- `tradition_name`: at most one name per language (unique `(tradition_id, language)`), with its `origin` (only `editorial` exists).
- `work_tradition_association`: primary key `(work_id, tradition_id)`, `origin` (`editorial`), `decision_reference`, `recorded_at`. Its foreign keys restrict deletes. It has no role: it says only that the project lists the work under the tradition.

**Curated record.** `ReligionTexts.Api/Curation/Library/catalogue.json`, copied next to the application, outside the folder that `acquire` and `import` read. It holds the tradition keys `buddhism` and `christianity` with their en, uk and ru names, and the association `john` → `christianity`, each with the decision reference of the owner's approval. It is read strictly: an unknown, missing, null or wrongly typed property is refused.

**Commands.** `catalogue traditions` and `catalogue associations` each run under one advisory lock and print JSON:
- They record what is missing and leave what is equal. The outcome is `Recorded` when something was written, else `Unchanged`; the keys are listed in `recorded`, `unchanged` and `notInCuratedFile` (recorded, but no longer in the file; never deleted).
- Recorded rows are never overwritten. A tradition whose names or decision reference differ from the file, or an association whose origin or decision reference differs, is refused with `DomainRuleException` and exit code 1, and nothing of that run is written, not even the file's new entries.
- `catalogue associations` never creates a work or a tradition. If a work has not been imported or a tradition is not recorded, it names the keys and writes nothing.
- A file that is not well-formed JSON or does not match the format ends with `CuratedCatalogueRecordsException`, with the line and byte position and without the parser's message. A duplicate key, or two names in one language, is refused before anything is written.

**Order.**
- New database: `migrate`, then `catalogue traditions` (it needs no work), then the source registration and `import ebible-russyn-john`, then `catalogue associations`.
- Existing database (the M06 state): `migrate` (adds the three tables), `catalogue traditions`, `catalogue associations`.

Every step can be repeated. Until `catalogue associations` has run, John stays readable in the library and the reader but is listed under no tradition, and the reader shows no tradition in its breadcrumb.

**API.** Read-only, with `?lang=en|uk|ru` (default `en`; any other value answers 400). A name or title is the one in the requested language, else English, else the first by language tag, and it carries its language and origin.

| Route | Answer |
|---|---|
| `GET /api/traditions` | Every recorded tradition, ordered by key: its key and name |
| `GET /api/traditions/{key}` | The tradition, its decision reference, and its associated works that have a readable text version: each with its title, its association (origin, decision reference) and its readable versions. An unknown key answers 404 |
| `GET /api/works/{key}` | The work's title, its traditions with their associations, and its readable versions. A work that is unknown or has no readable version answers 404 |

"Readable" is the same rights filter as `GET /api/text-versions`. After `rights revoke ebible-russyn PrivateReading`, the tradition lists no work and `GET /api/works/john` answers 404; the catalogue rows stay.

**Checked on 2026-11-09** (run 20261109-004) on the verification image `religiontexts-api:verify-m07a-20261109`, in disposable Compose projects with their own volumes, loopback ports and dummy passwords: a fresh database, an upgrade of a restored copy of the live database, and a revocation. The running stack was not changed. Results: [M07_PROGRESS](../docs/M07_PROGRESS.md). *2026-11-12:* deployed to the local stack in the order above for an existing database (run 20261110-001). The deployment state is recorded in [STATUS §2](../docs/STATUS.md#2-repository-and-application-as-last-recorded).

### Catalogue: collections (M07-B)

Approved by the owner on 2026-11-12 (run 20261112-001). **Implemented and verified in isolation on 2026-11-13; not reviewed, deployed or committed.** *Later on 2026-11-13:* independently reviewed, accepted by the owner and **deployed to the local stack** (run 20261113-002, [runbook](../docs/M07BC_DEPLOYMENT_RUNBOOK.md), [record](../docs/M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002)); not committed. The design, the implementation defaults and the checks are in [M07BC_DESIGN_VERIFICATION](../docs/M07BC_DESIGN_VERIFICATION.md).

**Model.** Migration `20261112212207_CatalogueCollections` adds three tables, their indexes, and the trigger `trg_collection_member_no_cycle` with its function. It changes no existing table.
- `collection`: `key` (unique), `contents` (`partial_selection` or `complete`), `decision_reference`, `recorded_at`.
- `collection_name`: at most one name per language.
- `collection_member`: `position` from 1 (unique in its collection), exactly one of `work_id` or `child_collection_id`, an optional `label`, and `origin` (`editorial`), `decision_reference` and `recorded_at`.

Membership rows are the only hierarchy: a collection has at most one parent, is never its own member, and never contains itself (the trigger). A work may be in several collections. Deletes are restricted.

**Curated record and command.** The record is `Curation/Library/collections.json`, read strictly. Today it holds `new-testament` (`PartialSelection`, names in en, uk and ru), with the one member `john`. `catalogue collections` follows the M07-A rules:
- It validates the whole file against the whole resulting tree before writing, under the catalogue lock, in one transaction.
- It never creates a work.
- It never changes, moves or deletes a recorded collection or member. Any difference refuses the whole run.
- It appends members at new positions.
- It reports recorded entries the file no longer lists in `notInCuratedFile`.

**API** (`?lang=en|uk|ru`):

| Route | Answer |
|---|---|
| `GET /api/collections` | Every collection, ordered by key: name, `parentKey` and `position` (null at the top), `contents`, and `readableWorkCount` (distinct readable works in it and its nested collections) |
| `GET /api/collections/{key}` | Name, `contents`, decision reference, `ancestors` (top down), the direct `members` in order (a work only with a readable version and only its readable versions, so positions can have gaps; a child collection always), and `nestedWorks`: readable works of nested collections that are not direct members, each once, with `via`. An unknown key answers 404 |
| `GET /api/works/{key}` | Also `collections`: the collections the work is a direct member of, with position, label and membership. None of them is a canonical parent |

**Order.** After the import: `catalogue collections`. On an M07-A database, `migrate` adds the tables first.

### Reference schemes and segment locators (M07-C)

Approved with M07-B; same state: **implemented and verified in isolation on 2026-11-13; not reviewed, deployed or committed**; *later on 2026-11-13:* reviewed, accepted and deployed to the local stack with M07-B (run 20261113-002), not committed ([record](../docs/M07BC_DESIGN_VERIFICATION.md#3-m07-c-reference-schemes-and-segment-locators)).

**Model.** Migration `20261113094610_CatalogueReferenceSchemes` adds six tables. On an existing table it adds only the unique key `ak_segment_id_revision_id` on `segment (id, revision_id)`, which the composite foreign key below needs; no row changes.
- `reference_scheme` (`key`, `syntax` `book_chapter_verse` or `number`), `reference_scheme_level` (depth and key, unique per scheme) and `reference_scheme_level_name` (one per language). The syntax fixes the number of levels: 3 or 1.
- `work_canonical_scheme`: one per work, with the `locus_prefix` (required, without `.`, for book–chapter–verse) and the editorial origin and decision. No `work` row is changed.
- `segment_locator_set`: one per revision and scheme, with `method` (`usfx_bcv`), `method_version`, `locator_count` and the `digest`.
- `segment_locator`: per segment, the `source_label`, the verbatim source locator, the normalized `locus_path` and the `sort_key`. Segment, locus and sort key are each unique per set. Foreign keys on `(set_id, revision_id)` and `(segment_id, revision_id)` keep every locator on its set's revision.

**Curated record:** `Curation/Library/reference-schemes.json`, read strictly. It holds the scheme `nt-verse` (levels book, chapter and verse, named in en, uk and ru), the assignment `john` → `nt-verse` with the prefix `John`, and the mapping `synodal-john` → `nt-verse` by `UsfxBcv` rule version 1 for the book `JHN`.

**Commands,** both under the catalogue lock, in one transaction, all or nothing, and repeatable (`Unchanged`):
- `catalogue schemes` records the schemes and the canonical-scheme assignments. Every work must exist. A recorded scheme or assignment that differs from the file refuses the run.
- `catalogue locators` derives the locators of each mapped version's current published revision. Every source locator must be `{BOOK}.{chapter}.{verse}` in the mapping's book and agree with the division and segment labels. The locus is `{prefix}.{chapter}.{verse}`, and the sort key is `chapter × 1,000,000 + verse × 1,000`. Any segment the rule cannot address, an unknown method or rule version, or a recorded set with another digest or decision refuses the run. A recorded set is never recalculated in place. A `MesReference` mapping (a witness transcription, M08) whose text version is not in the database is not a refusal: a transcription is imported only by its own profile under an owner decision, never by the batch, and its locators are recorded with its publication; the result lists it under `notImportedHere` (run 20261120-001, task 001).

**Order.** After the import: `catalogue schemes`, then `catalogue locators`. Locators belong to a revision. Since M08 (run 20261116-001, task 002) `import publish` and a first publication record them with the publication when the mapping's scheme is already the work's canonical scheme; `catalogue locators` remains for revisions published before that, and reports recorded sets as unchanged.

**API:**

| Route | Answer |
|---|---|
| `GET /api/reference-schemes?lang=` | Every scheme, ordered by key: syntax, decision reference and levels (depth, key, name with the M07-A fallback). Not filtered by rights |
| `GET /api/reference-schemes/{key}?lang=` | One scheme; unknown key 404 |
| `GET /api/text-versions/{key}/locators?scheme=&division=` | The current revision's locators in the work's canonical scheme, or in `scheme`: scheme, method, version, count, digest and per segment `segmentKey`, `division`, `sequence`, `sourceLabel`, `sourceLocator`, `locus`, `sortKey`, in sort-key order. Never text. Rights as the reader: an unreadable version answers 404. A blank `scheme` or `division` below 1 answers 400; an unknown scheme, division or set 404 |
| `GET /api/works/{key}` | Also `canonicalScheme`: key, syntax, prefix and assignment, or null |

**Checked on 2026-11-12 and 2026-11-13** on `religiontexts-api:verify-m07b-20261112` and `religiontexts-api:verify-m07c-20261113`, in isolated Compose projects only:
- an empty database;
- a restored copy of the live M07-A database, through M07-B to M07-C and in one step;
- synthetic fixtures, an isolated revocation, `scripts/smoke.ps1 -Import` (70/70) and the browser.

The live stack was only read. Results: [M07BC_DESIGN_VERIFICATION §5](../docs/M07BC_DESIGN_VERIFICATION.md#5-verification-2026-11-12-to-2026-11-13). *2026-11-13 (run 20261113-002):* the live stack now runs this image. The live database has both migrations and the curated collection, scheme and 879 locators. The checks after the rollout (smoke without `-Import` 66/66, browser 241/241) are in [M07_PROGRESS §7](../docs/M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002).

### Bibliography and citations (M07-D)

Approved by the owner on 2026-11-14 (run 20261114-001). **Implemented and verified in isolation on 2026-11-14; not reviewed, deployed or committed.** The design, the implementation defaults and the checks are in [M07D_DESIGN_VERIFICATION](../docs/M07D_DESIGN_VERIFICATION.md).

**Model.** Migration `20261114152458_BibliographicReferences` adds three tables and changes no existing one.
- `bibliographic_reference`: `key` (unique), `title`, `title_language`, optional `container`, `volume`, `edition`, `year`, `page_start`, `page_end` and `doi`, `verification_level` (`verified`, `verified_from_archive` or `reported_not_confirmed`: the research codes V, VA and RS), `checked_on`, `verification_basis`, `decision_reference`, `recorded_at`. Checks: the level, `page_end` needs `page_start`, and the DOI form `10.<registrant>/<suffix>`.
- `bibliographic_reference_author` and `bibliographic_reference_link`: ordered from position 1; a link's URL once per reference.

Every value is stored exactly as the curated file gives it: no trimming and no Unicode normalization. A citation is a value of the record that owns it (a dating hypothesis or an editorial text, later): the reference, the locator exactly as given and an optional quotation of at most 300 characters. `CitationMapping.OwnsCitations` maps it to the owner's own table, with `ON DELETE RESTRICT` towards the reference. No owner exists yet, so no citation table is migrated.

**Curated record and command.** The record is `Curation/Sources/bibliography.json`, read strictly; a format problem ends with `CuratedSourceRecordsException`. Today it holds five references from the M02 research, all level V. `bibliography record`:
- checks the whole file before it writes, under its own non-waiting lock `bibliography`, in one save;
- records what is missing and reports `Recorded` or `Unchanged`, with `recorded`, `unchanged` and `notInCuratedFile` (never deleted);
- never changes a recorded reference: any difference, including a different verification level, refuses the whole run with `DomainRuleException`, and nothing is written;
- never fetches a URL or resolves an identifier. It needs no work or import.

**API** (read-only; `?lang=en|uk|ru` is validated, but the metadata is never localized):

| Route | Answer |
|---|---|
| `GET /api/bibliography` | Every reference, ordered by key: authors in order, title and its language, container, volume, edition, year, pages, DOI, links, `verification` (`level` V, VA or RS, `checkedOn`, `basis`) and `decisionReference` |
| `GET /api/bibliography/{key}` | One reference; an unknown key answers 404, a blank or overlong key 400 |

References are metadata, not corpus: they are not filtered by rights, and a link grants no access to any text.

**Checked on 2026-11-14** on `religiontexts-api:verify-m07d-20261114`, in isolated Compose projects only: an empty database, a restored copy of the live M07-B/C database (smoke without `-Import` 66/66, browser 241/241), synthetic fixtures and a verification-only citation owner. The live stack was only read. Results: [M07D_DESIGN_VERIFICATION §5](../docs/M07D_DESIGN_VERIFICATION.md#5-verification-2026-11-14).

*2026-11-14 (M07-E):* every citation table now stores the citation's `position` (from 1, unique per owner), and `OwnsCitations` also maps owners that are owned types. The first owners are the dating tables below.

### Dating hypotheses (M07-E)

Approved by the owner on 2026-11-14 (run 20261114-002), on top of the uncommitted M07-D tree. **Implemented and verified in isolation on 2026-11-14; not reviewed, deployed or committed.** The design, the implementation defaults and the checks are in [M07E_DESIGN_VERIFICATION](../docs/M07E_DESIGN_VERIFICATION.md).

**Model.** Migration `20261114174132_WorkDatingHypotheses` adds three tables and changes no existing one.
- `dating_hypothesis`: `key` (unique), `work_id` (`RESTRICT`), `event_type` (`composition` or `textual_formation` for a work), the date as `date_kind`, `earliest_year` and `latest_year` (**astronomical** `integer` years: 1 BCE = 0, 100 BCE = −99), `precision`, `circa` and `source_expression` (verbatim), then `claim_type`, `basis`, `status`, the claim's own `verification_level`, `checked_on` and `verification_basis`, `decision_reference`, `recorded_at`. Checks cover every enum, the events a work may date, the shape and span of each date kind, and the year bounds −9999..9999.
- `dating_citation` (the date's citations) and `dating_status_citation` (the evidence for a status other than `unassessed`): ordered by `position`, deleted with their hypothesis, `RESTRICT` towards the reference.

**Curated record and command.** The record is `Curation/Library/datings.json`, read strictly (`CuratedCatalogueRecordsException`). Years are written `100 BCE` or `90 CE`; there is no year 0. **It is empty today:** the only work, `john`, has only an RS composition date in the research, without a recorded reference to cite, so nothing is recorded and the work is undated. `dating record`:
- checks the whole file first, then, under its own non-waiting lock `dating`, requires every work and every cited reference to exist, and writes in one save;
- records what is missing and reports `Recorded` or `Unchanged`, with `recorded`, `unchanged` and `notInCuratedFile` (never deleted);
- never changes a recorded hypothesis: any difference, including its status, verification level or citation order, refuses the whole run, and nothing is written.

**API** (read-only; `?lang=en|uk|ru` is validated; only the work title is localized). Only V and VA claims are served; RS claims are filtered out in the database query.

| Route | Answer |
|---|---|
| `GET /api/works/{key}/dates` | `workKey`, `workTitle`, `undated` and the displayable `hypotheses` (date with astronomical and BCE/CE years, claim type, basis, status with its citations, verification, citations in order). A work without a readable text version answers 404 like an unknown one |
| `GET /api/dating-hypotheses/{key}` | One displayable hypothesis; RS, unknown and unreadable-work keys answer the same 404. There is no list route |

**Checked on 2026-11-14** on `religiontexts-api:verify-m07e-20261114`, in isolated Compose projects only: an empty database, a restored copy of the live M07-B/C database upgraded through M07-D to M07-E (smoke without `-Import` 66/66, browser 241/241), and synthetic fixtures. The live stack was only read. Results: [M07E_DESIGN_VERIFICATION §5](../docs/M07E_DESIGN_VERIFICATION.md#5-verification-2026-11-14).

### Editorial texts of traditions (M07-F)

Approved by the owner on 2026-11-14 (run 20261114-003) as an implementation, **not as a wording**, on top of the uncommitted M07-D/E tree. **Implemented and verified in isolation on 2026-11-14; not reviewed, deployed or committed.** No editorial text is approved: the production record holds six drafts for the owner's review ([M07F_REVIEW_PACKET](../docs/M07F_REVIEW_PACKET.md)). Design and checks: [M07F_DESIGN_VERIFICATION](../docs/M07F_DESIGN_VERIFICATION.md).

*2026-11-15 (run 20261115-002):* the owner accepted M07 and approved the six r1 texts as written ([D-104](../docs/DECISIONS.md#d-104)). The production record now lists them as `Reviewed`, with the reviewer, the review date 2026-11-15 and the approval reference D-104; their wording and every other value are unchanged. This record is in the candidate `religiontexts-api:verify-m07i-20261115`; it is not deployed or committed, and the live database has no editorial text yet ([M07DEF_ROLLOUT_RUNBOOK](../docs/M07DEF_ROLLOUT_RUNBOOK.md)).

**Model.** Migration `20261114191452_TraditionEditorialTexts` adds two tables and changes no existing one.
- `editorial_text`: `key` (unique), `tradition_id` (`RESTRICT`), `language`, `revision` (≥ 1; unique per tradition and language), `body` (verbatim; line feeds separate paragraphs; at most 4,000 characters), `basis`, `ai_assisted`, `origin` (always `editorial`), `state` (`draft` or `reviewed`), the review evidence `reviewer`, `reviewed_on`, `approval_reference` and `review_recorded_at`, `curation_reference`, `recorded_at`. A check requires all four review columns to be null for a draft and set for a reviewed text, with an approval reference that differs from the curation reference.
- `editorial_text_citation`: ordered by `position`, deleted with its text, `RESTRICT` towards the reference.

**Curated record and command.** The record is `Curation/Library/editorial-texts.json`, read strictly (`CuratedCatalogueRecordsException`). A text's `state` is `Draft` or `Reviewed`; `Reviewed` needs `review` (`reviewer`, `reviewedOn` as `yyyy-MM-dd`, `approvalReference`), and `Draft` must not have one. `editorial record`:
- checks the whole file through the domain first, then, under its own non-waiting lock `editorial`, requires every tradition and every cited reference to exist, and writes in one save;
- records new texts; leaves identical ones (`unchanged`); marks a recorded **draft** as reviewed when the file lists the same text, byte for byte, as `Reviewed` with its review (`reviewed`); reports recorded texts the file omits (`notInCuratedFile`, never deleted);
- refuses the whole file, writing nothing, for any other difference: a changed wording, language, revision, basis, AI flag, citation or curation reference; a reviewed text listed as a draft; other review evidence for a reviewed text. A new wording is a new key with a higher revision: a new key whose revision is not higher than every recorded text of its tradition and language (drafts included) also refuses the whole file (run 20261114-004; gaps are allowed).

**API** (read-only; `?lang=en|uk|ru` is validated).

| Route | Answer |
|---|---|
| `GET /api/traditions/{key}/description` | `traditionKey`, `traditionName`, `available` and the chosen **reviewed** `description` (key, revision, actual `language`, `isFallback`, `body`, `origin`, `aiAssisted`, `basis`, `review`, `citations` in order), or `available: false` and `description: null`. Drafts are filtered out in the database query. Choice: the latest reviewed revision in the requested language, else in English, else the first language by tag. Unknown tradition: 404. There is no list or key route |

The home page's cards and the tradition page both request this route for every tradition (run 20261115-001). They show a reviewed description with its labels; the unapproved UI introduction, labelled as a draft, only when the route answers `available: false`; and, when the request fails, an error with a retry instead of either text, because whether a reviewed text exists is then unknown.

**Checked on 2026-11-14** on `religiontexts-api:verify-m07f-20261114`, in isolated Compose projects only: an empty database, a restored copy of the live M07-B/C database upgraded through M07-D and M07-E to M07-F (smoke without `-Import` 66/66, browser 241/241), and synthetic fixtures. The live stack was only read. Results: [M07F_DESIGN_VERIFICATION §5](../docs/M07F_DESIGN_VERIFICATION.md#5-verification-2026-11-14).

### Publication dates (M07, run 20261115-001)

Authorized by the owner-approved goal of run 20261115-001 (2026-11-15) to close the M07 gap of the M03 sample records ([M07_ACCEPTANCE_REPORT §3](../docs/M07_ACCEPTANCE_REPORT.md#3-m03-sample-records-of-the-first-vertical-slice-acceptance-3)), on top of the uncommitted M07-D/E/F tree. **Implemented and verified in isolation on 2026-11-15; not reviewed, deployed or committed.** There is no read route: the one production claim is RS and is stored, never displayed (I-04).

**Model.** Migration `20261115114934_PublicationDateClaims` adds four tables and changes no existing one.
- `publication_date_claim`: `key` (unique), `publication_id` (`RESTRICT`), `event` (`translation`, `publication` or `revision`) with the matching `event_type` (`translation`, or `edition_or_digital_input` for the other two; a check), then the same date and claim columns as `dating_hypothesis`, with the same checks, and `decision_reference`, `recorded_at`.
- `publication_date_citation` and `publication_date_status_citation`: as for dating hypotheses.
- `publication_date_source_evidence`: a value read in a dataset's own metadata, for facts that no bibliographic reference states: `dataset_id` (`RESTRICT`), `source_url` (http or https), `locator`, `value` (verbatim, at most 300 characters), `retrieved_at`, an optional `sha256` of the file read, ordered by `position`, deleted with its claim.

**Rules (domain and command).** A translation date only for a translation edition. At least one citation or one source metadata value (INT-02); the "at least one citation" rule of work datings (I-04) is unchanged and now lives in `DatingHypothesis`. Evidence only from a dataset that is a source of the publication's text (a revision of one of its text versions comes from a version of that dataset). The check date and the retrieval time are not later than the recording time.

**Curated record and command.** The record is `Curation/Corpus/publication-dates.json`, read strictly (`CuratedCatalogueRecordsException`); years as in the dating record. It holds one claim: `ebible-russyn-translation-1876`, the Synodal translation of the complete Bible, `Translation`, point 1876 at year precision, `Catalogue`, `Other`, `Unassessed`, level **RS**, with one source metadata value: the eBible catalogue row of `russyn` (`https://ebible.org/Scriptures/translations.csv`, column `swordName`, value `russyn1876eb`, retrieved 2026-10-26T08:53:36Z, with its SHA-256). No citation: no recorded reference states the date. `dating publications`:
- checks the whole file first, then, under its own non-waiting lock `publication-dates`, requires every publication, cited reference and evidence dataset to exist, and writes in one save;
- records new claims and reports `Recorded` or `Unchanged`, with `recorded`, `unchanged` and `notInCuratedFile` (never deleted);
- never changes a recorded claim: any difference, including its verification level, refuses the whole run, and nothing is written. An RS claim is therefore never promoted to V or VA by this command.

Rollout order: after `bibliography record` (citations need recorded references) and on a database that holds the publication. On an empty database without the imported corpus the command refuses and writes nothing.

**Checked on 2026-11-15** on `religiontexts-api:verify-m07h-20261115`, in isolated Compose projects only: an empty database, a restored copy of the live M07-B/C database upgraded with the D, E, F and publication date migrations together, and synthetic fixtures. The live stack was only read. Results: [M07_ACCEPTANCE_REPORT §4](../docs/M07_ACCEPTANCE_REPORT.md#4-integrated-verification-this-run).

### Durable imports and the first corpus batch (M08, run 20261116-001)

**Status (2026-11-16):** implemented and tested in isolation (task 001), reworked after the independent review REVIEW-001 (task 002); awaiting independent review. Not deployed to the local stack, not committed. Design and checks: [M08_DESIGN_VERIFICATION](../docs/M08_DESIGN_VERIFICATION.md) (rework: §5); the batch: [M08_FIRST_BATCH](../docs/M08_FIRST_BATCH.md).

**Migration.** `20261116113613_ImportJobs`:
- adds `import_job` and `import_job_event`;
- links `import_run` to its job and attempt;
- adds the revision statuses `superseded` and `discarded`, with `superseded_at`, `supersedes_revision_id` (same text version), `publication_decision` and `discard_reason`;
- replaces the immutability trigger function: only published → superseded is allowed, with only `status` and `superseded_at` changing.

`Down` is valid only before any job, superseded or discarded revision exists; otherwise restore the pre-upgrade backup.

**Migration.** `20261116151720_SegmentMarkup` (task 002) adds the nullable column `segment.markup` (`jsonb`, check `ck_segment_markup`: null or a JSON object). Existing rows stay null; segments are still written only while their revision is `importing`. Its `Down` drops the column with any markup stored in it; it was not run.

**Import as a job.** `import <profile>` enqueues a job and runs it in the foreground:
- it joins an active job with the same input, and refuses an active job with a different input;
- one active job per profile;
- the input (profile, adapter version, dataset version and file hash) is the job's idempotency key.

An attempt:
1. checks the profile's scope, the adapter and the LocalStorage verdict;
2. settles interrupted earlier attempts and removes their partial revision;
3. verifies the stored file, then parses and validates it against the expected coverage;
4. writes in fenced, checkpointed batches of whole chapters;
5. publishes or holds in one transaction: the stored content's digest is read back, and rights are checked again. A first publication also records the segment locators (below).

**Outcomes:** `Succeeded` (published), `Unchanged`, or `Held`. Held means a new input was validated while another revision is published; nothing served changes until the owner decides:

| Task | Command (from `backend/`, with `docker compose --profile tools run --rm`) |
|---|---|
| Dry run: verify, parse and validate the newest dataset version; writes nothing | `cli import validate ebible-russyn-john` |
| Publish a held revision (the current one becomes `superseded`, kept unchanged); its segment locators are recorded in the same transaction | `cli import publish ebible-russyn-john <revision-id> --decision "<owner decision>"` |
| Reject a held revision (`discarded`; the same input is then refused) | `cli import reject ebible-russyn-john <revision-id> --decision "<owner decision>"` |
| Queue a job without running it | `cli jobs enqueue <profile>` |
| Run queued jobs until none is active (or `--until-stopped`) | `cli jobs work` |
| Jobs with progress, attempts, events and runs | `cli jobs status [<job-id>]` |
| Cancel a queued job, or stop a running one at its next heartbeat | `cli jobs cancel <job-id> --reason "<text>"` |
| The first batch: each entry's state; read-only | `cli batch readiness` |
| Import the batch's authorized entries; skips the others with their reasons | `cli batch run` |

**Recovery.**
- **A crashed or frozen worker:** its lease expires (`ImportJobs:LeaseSeconds`, default 60 s). The next `import`, `jobs work` or the hosted worker takes the job over as the next attempt.
- **A stale worker:** it cannot write. Every write transaction re-checks the lease token under `FOR UPDATE`, and an idle transaction ends after the lease.
- **Retries:** transient errors and time limits are retried (3 attempts, 10 s doubling to at most 5 min); rule, format and data errors are not.
- **The last attempt failed:** the job's partial revision is removed.
- **A lost commit response:** when the commit reaches the server but its reply does not reach the worker, the worker reads the stored job; when it is `succeeded`, the attempt reports the stored result and says that the commit reported an error.

**Locators at publication (task 002).** `import publish` and the first publication of a text version derive the segment locators of the revision for every curated mapping (`Curation/Library/reference-schemes.json`) whose scheme is already recorded as the work's canonical scheme, check them (one per segment, unique loci and sort keys, a known method and rule version), and store them in the same transaction as the publication. When they cannot be derived, or the current revision has locators in a scheme the new revision would not get, nothing is published and the current revision and its locators stay as they are. A mapping whose scheme is not yet the work's canonical scheme is skipped and named in the message; `catalogue schemes`, then `catalogue locators`, record those later (repeatable; sets already recorded are reported unchanged).

**Adapter versions (task 002).** `ebible-usfx` has two versions; each curated profile pins one in `adapterVersion`:
- **1** (John, Luke): the M04 rules, unchanged: exactly one paragraph per chapter, directly after the chapter milestone; content digest `rt-content-v1`.
- **2** (Mark, Matthew): paragraph starts (`p style="p"` and `p style="m"`) anywhere after a chapter milestone, also inside a verse, are kept as `segment.markup`: `{"schema":1,"nodes":[{"t":"text","v":…},{"t":"milestone","kind":"paragraph","style":"p"}]}`. A start between verses is placed at the next verse's start. The text nodes concatenate to the segment text exactly; whitespace between paragraphs inside a verse stays in the text. Refused as findings: text between paragraphs inside a verse, a verse that ends outside a paragraph, a paragraph start after a chapter's last verse. Content digest `rt-content-v2` covers the markup.

The reader endpoint does not return the markup yet; it shows the text as before.

**Settings** (`ImportJobs:*`, environment `ImportJobs__*`):

| Setting | Default |
|---|---|
| `LeaseSeconds` | 60 |
| `HeartbeatSeconds` | 15 |
| `AttemptTimeoutSeconds` | 1800 |
| `MaxAttempts` | 3 |
| `RetryBaseSeconds` | 10 |
| `RetryMaxSeconds` | 300 |
| `BatchSize` | 250 |
| `PollMilliseconds` | 1000 |
| `Worker:Enabled` | `false`: the API runs no background work unless it is switched on |

**Acquisition.**
- **Changed bytes at the curated URL:** a new dataset version; earlier versions and files are kept.
- **Different bytes under the same `Last-Modified`:** refused.
- **Transient download failures:** retried twice (2 s, 8 s) and logged with the URL and the exception type only.

**First batch.** `Curation/Corpus/first-batch.json` lists 20 entries. Since run 20261116-002 eight are `Authorized`: `russyn-john` (D-102, D-103); by the owner authorization D-106, Luke, Mark and Matthew of the stored `russyn` package and John of `engwebp` and `ukr1871`; by D-107 (task 002), `vri-dhammapada` and `muller-dhammapada` (all for local storage and private reading only). Curated import profiles carry:
- a `scope` (`Authorized` or `Pending`, with its reference): a pending profile is refused before anything is read;
- the `adapterVersion` and the `sourceBookTitle`; `null` means not yet established, and such a profile is refused;
- an `expectedCoverage` (chapters, verses, and for adapter version 2 the paragraph starts), checked at validation.

`Curation/ebible-engwebp.json` and `Curation/ebible-ukr1871.json` (task 002) hold the rights evaluations of 2026-11-16 and **no authorization**: `acquire` refuses them before any request. `batch readiness` lists per entry the owner decisions still needed (`ownerDecisionsNeeded`) apart from the technical steps (`technicalStepsNeeded`).

**Adapter version 3 (run 20261116-002).** `ebible-usfx` 3 reads the USFX of `engwebp` and `ukr1871` John: paragraphs `p`/`m`/`nb`, poetic lines `q1`/`q2`, spans `w` (attribute `s`) and `wj`, footnotes `f` (`fr`, `ft`) and cross references `x` (`xo`, `xt`) with `ref tgt`. They are kept in segment markup schema 2 (spans with the source's element name and attributes; notes of kind `footnote` or `crossref` whose text is not verse text); the segment `text` is the verse text without the notes, as the parser reports it. Anything else is a finding and refuses the import. Content digest `rt-content-v3`; versions 1 and 2 and their digests are unchanged.

**Adapters `vri-cst` 1 and `gutenberg-text` 1 (run 20261116-002, task 002).** A profile names its adapter (`adapterId`); the registry `SourceAdapters` selects it.
- `vri-cst` 1 reads one book of VRI's Tipiṭaka XML (UTF-16, safe XML) whose book is a verse collection in vaggas: here `Curation/vri-dhammapada.json`, the file pinned to a commit (`package.commitSha`; the URL must contain it, and the dataset version is anchored on the commit).
- `gutenberg-text` 1 reads a Project Gutenberg plain-text eBook (UTF-8, CR LF) with numbered chapters and numbered verse paragraphs: here `Curation/gutenberg-2017.json`.
- Both keep chapter titles and closing lines on the division, and both use content digest `rt-content-v4`. They record what they do not import (service header and licence, front matter, homage line, closing section) and refuse anything else.
- Profiles add `publicationKind` and `verseNumbering`. Locators use method `VerseNumber` v1 (migration `DivisionTextVerseLocators`; a passage numbered «58, 59.» stands at both loci) in the scheme `dhp-verse`.
- Since task 002, an import that loses a race to create a new work (SQLSTATE 23505) is retried rather than failed.

### Character counts and reference alignment (M08, run 20261116-002)

**Character counts (D-096, R-08, LIB-14).** Table `revision_character_count` (migration `CharacterCounts`): one derived row per revision, reading layer, method and method version, unique, never edited. Method `rt-chars` v1, layer `base` (the segment `text`): each segment as the reader displays it (CSS `white-space: normal`: a run of space, tab, LF, CR or FF is one space; none at the segment's edges; every other character, including no-break spaces, as stored), counted in extended grapheme clusters (`StringInfo`); verse numbers, titles, notes and markup are not counted; nothing is normalized. Bytes, UTF-16 units and code points are never reported as this count. A publication (first publication, or a held revision when validated) stores its count in the same transaction; `counts record` stores the counts of revisions validated before the table existed, recomputes the stored ones and refuses the whole run on any difference.

**Alignment (IMP-10).** Rule `rt-align-ref` v1, computed on request and never stored (DOMAIN_MODEL §6.9): the readable versions of a work are joined on the normalized loci of their revisions' recorded locator sets in the work's canonical scheme (or `scheme`). The result names the rule, version, scheme, basis, each version's revision and locator set (method, version, count, digest), the not-aligned versions with the reason (no locators, or the only version with them), a summary (loci, shared by all, partial, 1:1, several segments at one locus) and the rows with each version's segment keys, plus a SHA-256 digest. A shared locus is a reference correspondence only; no versification mapping is applied (none is recorded); a missing locus is reported, never filled. `--revision` / `revision=` pins published or superseded revisions: locator sets are never replaced, so an earlier alignment is reproduced exactly after a version gets a new revision. The segment text is never read.

| Endpoint | Returns |
|---|---|
| `GET /api/works/{key}/alignment?scheme=&revision=` | The alignment above; 404 for an unknown work, scheme or pinned revision; only readable versions take part |
| `GET /api/text-versions/{key}/character-counts` | The stored counts of the published revision, with layer, method and version; 404 when the version is not readable |

`GET /api/text-versions` and the version summaries also carry `characterCount` (layer `base`, `rt-chars` v1, or null), and the library card shows it next to the verse count with its layer (en/uk/ru).

**Hosted worker in Compose.** The shipped compose file mounts the source store read-only into `api`, so that `ImportJobs__Worker__Enabled=true` on the `api` service can run jobs; the API itself never opens the store.

### Witness transcriptions and manuscript records (M08, runs 20261120-001, 20261120-002 and 20261120-004)

**Transcriptions.** A text version of kind `Transcription` belongs to exactly one recorded witness (adapter `cntr-mes` 1; profiles `cntr-*-john-pilot`). The witness passage answers only from transcriptions whose current revision is published and whose dataset's PrivateReading verdict is Allowed (D-094). `GET /api/text-versions` and the other reader lists exclude transcriptions by design.

**Manuscript records (LIB-11).** `Curation/Library/witnesses.json` holds the holdings and production date claims of recorded witnesses, each copied from a cited catalogue record (DOMAIN_MODEL, note of 2026-11-21). `cli witnesses record` records them in one transaction:
- every witness and every cited reference must already be recorded (run `bibliography record` first);
- a recorded value is never changed: a curated value that differs, a whole holding next to a part holding of the same witness, or an unknown reference refuses the whole file, and nothing is written;
- a repeat is `Unchanged`, and a recorded record missing from the file is reported in `notInCuratedFile`, never deleted.

A production date is the witness's, never the date of the work it carries. RS records are stored and never served.

| Command | What it does |
|---|---|
| `cli witnesses <work> --from <locus> --to <locus>` | The passage in the work's witnesses (read-only) |
| `cli witnesses record` | Records the curated holdings and date claims (JSON: `recordedHoldings`, `unchangedHoldings`, `recordedDateClaims`, `unchangedDateClaims`, `notInCuratedFile`) |
| `cli witnesses show [<witness>]` | The recorded witnesses with their displayable holdings and date claims (read-only) |
| `cli rights record <dataset>` | Applies the curated rights record of a registered dataset without downloading. Used for the auditable restatement of the `russyn` PrivateReading basis under D-106: the old authorization becomes `superseded`, the restatement is `approved`, and a revoked use is never re-approved. *Since run 20261129-001:* a curated evaluation that differs from the recorded one is applied only when it names that evaluation under `supersedes` (below) |

**Superseding a rights evaluation (M10, run 20261129-001).** A recorded rights evaluation is never edited. A curated evaluation that differs from it replaces it only under a `supersedes` entry (`evaluatedOn`, `evaluator`, `changedUses`, `decisionReference`) that meets every rule below. Otherwise the whole record is refused and nothing changes.
- `supersedes` names the recorded current evaluation: the same `evaluatedOn` and `evaluator`.
- The new evaluation is dated later.
- `changedUses` lists exactly the uses whose assessment differs.

What changes and what does not:
- The old evaluation stays stored, marked superseded.
- An authorization stays bound to the evaluation it was decided under.
- A refused or revoked decision is never revived.
- For a changed use, a decision dated before the new evaluation is not carried over.

Used once so far: the Project Gutenberg evaluation of 2026-11-17 was superseded on 2026-11-29 for LexicalIndexing (D-117).

| Endpoint | Returns |
|---|---|
| `GET /api/works/{key}/witnesses?from=&to=` | Per locus and witness: attestation status, evidence and first-hand text. Each witness column also carries `identityBasis` (`{asOf, text}`, see below), `extantCoverage` (`NotRecorded`) and, from the witness records, `holdingsUnknown` and `undated` |
| `GET /api/witnesses` | `witnesses`: key, siglum, designation, `identityBasis` (`{asOf, text}`), readable `transcriptions`, `holdingsUnknown`, `holdings` (institution, place, shelfmark, extent, contents, verification, citations), `undated`, `dateClaims` (date with its source expression, claim type, basis, status, verification, citations) and `extantCoverage` (`NotRecorded`) |
| `GET /api/witnesses/{key}` | The same for one witness, as a one-element `witnesses` list; 404 when it is not recorded |

**Identity basis: a record of the registration (run 20261121-001).** Each witness's identity basis was recorded at its first import (run 20261120-001). It is part of the immutable witness identity (`Witness.HasIdentity`): changing the curated text would make every re-import refuse. Its text still says that no date or holding is recorded, which was true at registration. The read contracts therefore serve it as `identityBasis: { "asOf": "Registration", "text": "…" }`, the stored text verbatim, and never as a current statement. The current state comes only from the records: `holdingsUnknown`, `holdings`, `undated`, `dateClaims` and `extantCoverage` in the witness records, and `holdingsUnknown` and `undated` in each passage column (the same V/VA display rule). This was a breaking change of the two read contracts; until run 20261120-004 `identityBasis` was a bare string, which contradicted the records (Codex REVIEW-001, finding 2). No schema or data changed.

### Search: references, exact text, phrases and full text (M10, runs 20261126-002, 20261127-001, 20261127-002 and 20261129-001, not yet accepted)

**Reference search (SRCH-01).** `GET /api/search/reference?q=&lang=` reads a reference such as `John 3:16`, `Ин 3:16`, `Ів 3:16`, `John 3:16–18`, `John 3` or `Dhp 183` against each work's canonical reference scheme and the recorded segment locators of the readable versions (D-094: PrivateReading). It needs reading rights only and reads no segment text and no search data.
- Grammar: `[name] first [- last]`, where `first` is `chapter[:verse]` or `chapter.verse` and `last` is `verse`, `chapter:verse` or `chapter`; every dash (U+2010–U+2015, U+2212) is a hyphen; at most 100 characters; ASCII digits, numbers 1–999. A bare number is a chapter in a chapter-and-verse scheme and a verse number in a numbered scheme.
- Names are compared folded (`rt-lexical` v1, below), with a final full stop ignored, against the work's titles, its locus prefix and the curated names of `Curation/Library/reference-names.json` (table `work_reference_name`; each name has a language, kind and basis: the eBible `BookNames.xml` of the engwebp, russyn and ukr1871 packages, or the owner's examples `Ин`, `Ів`, `Dhp`). A whole name wins; otherwise a name that begins with the input (two characters or more). Several works give `Ambiguous` with the candidates; none gives `Invalid`/`UnknownName`. Without a name, every work that has the passage is a candidate.
- A range covers the loci between its ends by sort key, at most 200 loci. A segment that stands at several loci (for example Müller's Dhp 58–59) is listed once with all of them. A missing end is reported in `missing`; a version's gaps in `missingLoci`.
- Outcomes: `Resolved`, `Ambiguous`, `NotFound` (`NoSuchPassage`, `NotInScope`), `Invalid` (`TooLong`, `Syntax`, `UnknownName`, `NumberTooLarge`, `ReversedRange`, `RangeTooLong`, `FormNotInScheme`, `UnknownScope`), `Empty`.

**Text search (SRCH-02, SRCH-03).** `GET /api/search/text?q=&mode=exact|phrase&fold=&page=&size=&lang=` (size 1–50, default 20). `exact` finds the query as a literal substring of a segment's stored text (UTF-16 code units compared exactly; neither side is normalized); `phrase` finds the query's tokens as adjacent tokens, in order, inside one segment (one pair of surrounding quotation marks `"…"`, `“…”`, `„…“`, `„…”`, `”…”` or `«…»` is removed). With `fold=true` both compare folded forms. Every character is literal: `%`, `_`, `*`, `?` and `\` are ordinary characters. Results are segments ordered by text version key, then position; no stemming and no relevance ranking. Each hit carries the work, its traditions, the locus, version, language, kind, witness (null for an edition or translation; for a manuscript witness transcription, below, its key, siglum, siglum system and designation) and a snippet of the stored text with match offsets (UTF-16; a marked span never separates a letter from its combining marks).

**Full-text search (SRCH-04, run 20261127-001).** `GET /api/search/text?q=&mode=fulltext&page=&size=&lang=` finds the segments that contain **every** word of the query, in any order and any position, in any grammatical form where the segment's language has stemming. It uses PostgreSQL's built-in text search only (`to_tsvector`, `plainto_tsquery`, `@@`, `ts_rank_cd`; no extension), behind the Application port `IFullTextSearch` (`Infrastructure/Persistence/PostgresFullTextSearch.cs`). `fold` does not apply (the response reports `ignoreCaseAndDiacritics: false`). There are no operators, wildcards, phrase or prefix queries: every character that is not part of a word separates words. At most 32 words (`Invalid`/`TooManyWords`); a query without a word is `Invalid`/`NoWords`. The query is returned exactly as typed.
- **Configuration per segment, by the version's primary language subtag** (`Domain/Search/FullTextForms.cs`): `en` → PostgreSQL `english` (Snowball English stemmer and stop words); `ru` → `russian` (Snowball Russian stemmer and stop words; Latin-script words inside Russian text go through the English stemmer, as PostgreSQL defines it); **every other language → `simple`**: no stemming and no stop words, so a word matches only the same word, ignoring case and diacritics. This is the documented fallback for Ukrainian (PostgreSQL has no Ukrainian dictionary), Greek (PostgreSQL's `greek` is for Modern Greek and is not applied to ancient or Koine text), Hebrew, Pāli, Chinese and every other language. The `simple`, `english` and `russian` configurations are those of the database image (PostgreSQL 18).
- **What the configuration reads** (column `segment_search_data.full_text_input`, built by `search index` from the stored text): for `english` and `simple`, the `rt-lexical` tokens folded as for `fold=true` (so `Café` = `cafe`, `ї` = `і`, pointed Hebrew = unpointed, Han one character per word); for `russian`, the tokens in NFC with only the U+0300–036F marks removed (stress marks), because the Russian stemmer expects real Cyrillic letters; PostgreSQL then lowercases and maps `ё` to `е`. The vector `full_text` is a stored generated column (`CASE text_search_config …`, GIN index `ix_segment_search_data_full_text`), so it is computed only when `search index` writes a row under the verdicts of that moment. The query is analysed with the same rule for each configuration present among the searchable versions; a configuration whose query words are all stop words (`the of` in English) searches nothing in its languages.
- **Known limits of the stemmers**, as PostgreSQL ships them: irregular forms are not joined (`swim` does not find `swam`), a noun and a verb may share a stem (`rose` the flower and `rose` the verb), and a stop word alone is never found in English or Russian text. Ukrainian, Greek and the other `simple` languages match whole word forms only (`річка` does not find `річки`).
- **Relevance and order:** `ts_rank_cd(full_text, query)` (cover density, normalization 0: more occurrences and words closer together rank higher), then text version key, then position, so equal scores keep the reader's order and pages are stable. Paging is done in the database (`OFFSET`/`LIMIT` after the ordering; the total is `count(*) OVER ()`, or a separate count for a page after the last). Each hit carries `relevance`; the response carries `fullText`: the query words as typed and, per configuration, whether it stems, its languages and the terms it searches for, which the Search page shows.
- **Highlighting:** each word of the shown passage is run through its configuration (`to_tsvector`) and marked whole when one of its terms is a query term of that configuration; a mark never separates a letter from its combining marks (`река́` is marked with its stress mark). The snippet is the stored text, unchanged, as in the other modes.

**Scope, content languages and the preferred language (SRCH-07, SRCH-08, SRCH-10, run 20261127-002, task 001).** Both endpoints take, additively, `tradition=<key>` **or** `work=<key>` (both → 400 `scope`; a key over 200 characters → 400) and `languages=<tag>[,<tag>…]` (BCP 47 tags, at most 16; `all` or absent = every language; `all` mixed with tags or a malformed tag → 400 `languages`). `/api/search/text` also takes `prefer=<tag>`, the reader's preferred content language (a malformed tag → 400 `prefer`). `lang` stays the UI language: it only localizes names and never changes what is found or its order.
- **Constraints narrow the rights selection, never widen it** (`Application/Search/SearchConstraints.cs`): the searchable versions are chosen by rights first (above), then kept only if their work is in the scope (a tradition's works through `work_tradition_association`, so a work listed under two traditions is in both) and their language matches a requested tag by RFC 4647 basic filtering (`uk` matches `uk` and `uk-UA`; `uk-UA` only `uk-UA`; case is ignored). The total, the database paging and the coverage counts (`readableVersions`, `lexicalIndexingAllowed`, `searchableVersions`) are all taken inside the scope and languages; with no searchable version there the answer is `Unavailable` with those counts. An unknown tradition or work is `Invalid`/`UnknownScope` (after `Empty` and `TooLong`). In reference search, a name of a work outside the scope is `NotFound`/`NotInScope`; a reference without a name (`3:16` with `work=john`) is read in the scope's works; the language filter keeps only the readable versions in those languages, so `John 3:16` with `languages=de` is `NotFound`/`NoSuchPassage` with an empty version list.
- **Preferred language in the order (SRCH-07, D-015):** a version is in the preferred language when its primary language subtag equals the preference's (`uk-UA` counts for `uk`, as when a work is opened). It never removes a result; only an explicit `languages` filter does. *Full text:* the order key is `ts_rank_cd` × 1.25 for a passage in the preferred language and `ts_rank_cd` otherwise, descending; ties: preferred first, then text version key, then position. So a preferred passage comes first at equal relevance and overtakes another language's passage that is at most 25% more relevant ("comparable relevance"); a passage more than 25% more relevant stays above it. `relevance` in each hit stays the unboosted value. *Exact and phrase* have no relevance: passages in the preferred language come first, then the others, each group in text version key, then position order. Without `prefer` the SQL and the order are exactly as before. The response adds `scope` (kind, key, localized name or null), `languages` (the tags applied), `ranking` (`order` relevance|position, `preferredLanguage`, `preferredVersions` = searched versions in it, `preferredBoost` 1.25 or null) and, per hit, `inPreferredLanguage` (null without `prefer`).

**Manuscript witness transcriptions, witnesses of a reference and the sources of a page (D-118, run 20261129-001, task 001).**
- **Transcriptions in text search.** `search index` and every text mode also cover the current published revision of a manuscript witness transcription (kind `Transcription`, of a recorded witness). The rule is exactly that of editions and translations: the dataset's stored LexicalIndexing **and** PrivateReading verdicts are Allowed and agree with the policy recomputed now (`Application/Search/SearchableTextVersions.cs`).
  - **What is indexed:** the stored segment text, the first-hand text that the witness passage shows. A verse that the transcription records as absent has no text and gives no hit.
  - **Language:** `grc`, the CNTR witnesses of John, uses `simple` in full-text search, like every language without stemming.
  - **Like any version:** transcriptions take part in scopes, the language filter, the preferred-language order, counts and paging. The reader and library lists still never list a transcription.
  - **Coverage:** the response adds `readableTranscriptions` and `searchableTranscriptions`. Transcriptions are also counted in `readableVersions`, `lexicalIndexingAllowed` and `searchableVersions`.
  - **Navigation:** a hit's `witness` names the witness. The Search page links the hit to the witness page at that verse, with a way back to the results.
- **Witnesses of a reference.** Each `Resolved` target of `/api/search/reference` adds `witnesses`: the work's readable transcriptions in the requested content languages, in the witness passage's order.
  - Each entry carries `witnessKey`, `siglum`, `siglumSystem`, `designation`, `textVersionKey`, `language` and `publicationTitle`.
  - `loci` gives, per locus of the target, that witness's recorded attestation status (`PresentInSurvivingText`, `AbsentWhereCorrespondingTextSurvives`, …), or `OutsideImportedScope` when the transcription records nothing there.
  - It reads attestations only: no segment text and no search data. It is filled only for a range of at most 200 loci.
- **Sources (`sources`).** Every text-search answer lists the datasets of the passages on the page, each once: `datasetKey`, `title`, `distributor`, `licence` and `termsUrl` of the evaluation the version was acquired under. So the attribution the sources ask for is shown wherever their text is (VRI, eBible, Project Gutenberg, CNTR; D-117).

**Method `rt-lexical` v2** (`Domain/Search/LexicalForms.cs`, `FullTextForms.cs`): version 1 below, plus the full-text configuration and input of each segment. The migration `FullTextSearch` deletes every v1 row before it adds the generated column, so no vector is ever computed from data that `search index` did not write under the current verdicts; `search index` then rebuilds v2 where allowed. Version 1, folding, per code point: canonical decomposition (Hangul syllables kept whole); removal of the non-spacing marks in U+0300–036F, U+0483–0487, U+0591–05C7, U+1AB0–1AFF, U+1DC0–1DFF, U+20D0–20FF and U+FE20–FE2F; invariant lowercase; `ς` → `σ`. So `ё` = `е`, `й` = `и`, `ї` = `і`, pointed Hebrew = unpointed, accented Greek = unaccented. Tokens: maximal runs of letters, marks and numbers; an apostrophe (U+0027, U+2019, U+02BC), geresh, gershayim, ZWNJ or ZWJ between a token character and a letter stays in the token; a hyphen or maqaf separates. Fallback for Han, Hiragana, Katakana, Thai, Lao, Khmer and Myanmar: one token per character with its marks (no dictionary segmentation).

**Rights (PROVENANCE_AND_RIGHTS §6).** Tables `revision_search_data` and `segment_search_data` (migration `LexicalSearchAndReferenceNames`) hold derived search data. `search index` builds it only for the current published revision of an edition, a translation or (since run 20261129-001) a manuscript witness transcription whose dataset's stored LexicalIndexing **and** PrivateReading verdicts are Allowed and agree with the policy recomputed now; `Dataset.EnsureAllowed` is checked right before the segment texts are read, and the text of any other revision is never read. It removes the data of a dataset that no longer allows it and of a revision that is no longer current. Every text query first selects the searchable versions (both verdicts Allowed and search data of the current method), scans only their search data joined to their segments, takes the selection again before answering and drops anything no longer searchable. With no searchable version the answer is `Unavailable` with coverage counts, and nothing is scanned. **No M08 dataset had an Allowed LexicalIndexing verdict until 2026-11-27, so `search index` built nothing for the real corpus.** Exact, phrase and full-text search were then verified only on synthetic fixtures with test-only authorizations in isolated stacks.

*2026-11-29 (D-117, run 20261129-001):* the owner authorized LexicalIndexing of all nine datasets of the initial corpus for the local index only.
- The curated records (`Curation/*.json`) carry that authorization, separate from each dataset's own rights assessment. `rights record <dataset>` records it.
- On an isolated restore of the corpus this changed exactly the nine LexicalIndexing verdicts. `search index` then built the search data of all 12 versions, the four CNTR transcriptions included.
- The live stack is unchanged until a release records the authorizations. Full-text queries pass the selected revisions as `$1`, every statement that reads search data filters `revision_id = ANY($1)`, and the passages of a page are read through the search data of those revisions.

| Command | What it does |
|---|---|
| `cli catalogue reference-names` | Records `Curation/Library/reference-names.json` (JSON: `recorded`, `unchanged`, `notInCuratedFile`); a recorded name that differs refuses the whole file |
| `cli search index` | JSON: `outcome`, `method`, `built`, `unchanged`, `removed` and `notBuilt`, each with the text version, revision, dataset and reason |

### Model suggestions: prepared similarity results (M11, run 20261208-001, not yet accepted)

`GET /api/text-versions/{key}/similar?segment=&lang=` answers, for one passage of a readable version, the candidates that the local M11 analysis prepared ([D-122](../docs/architecture/ARCHITECTURE_DECISIONS.md#d-122), [D-123](../docs/DECISIONS.md#d-123)). No model runs: the API reads the analysis database with its read-only role (`ConnectionStrings:Analysis`, above) and needs no GPU, inference or vectors.
- **Answer** (`SimilarPassagesDto`): `state` `Analyzed` (at least one model has a result for this revision), `NotAnalyzed` or `Unavailable` with `reason` `NotConfigured` (no analysis connection), `Unreachable` or `Failed` (the analysis database cannot be read; the reader offers *Check again*) or `NotAuthorized` (the source dataset has no Allowed Embeddings verdict). Per model: repository, revision, dimension, prompt, pooling, precision, token limit, method, run and time, its own `state` (`Analyzed` or `NotAnalyzed`) and up to 10 candidates with the overall rank, the rank within the other work, the raw cosine score, and the target version, work, division and segment as the reader shows them. `defaultModel` is `frida` (D-123). A candidate whose version is not readable or not authorized for Embeddings is withheld and counted in `withheld`.
- **Errors:** `segment` missing or over 200 characters, or an unknown `lang`: 400; an unknown version or a segment not in its current revision: 404 (Problem Details).
- **Code:** `Application/SimilarPassages/Queries/GetSimilarPassages.cs` (the handler, rights and states), `Application/SimilarPassages/ISimilarPassageResults.cs` (the port), `Infrastructure/SimilarPassages/PostgresSimilarPassageResults.cs` (Npgsql, its own data source, one repeatable-read transaction; failures are logged as event 50 with exception types and SQLSTATE only) and `NoSimilarPassageResults` when the connection is not set (removed in M12.1, below). M11 left the application database unchanged: no migration (M12.1 adds one, below).
- **The analysis itself** (vectors, candidates, runs) lives outside this solution, in the local analysis database of [OQ-55](../docs/OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing); its scripts and DBeaver queries are kept with the run's verification data (`data/verification/20261208-001/task001/analysis/`, gitignored).

### Unified analysis schemas (M12.1, run 20261224-001; implemented in source, not applied to a live database)

[D-127](../docs/architecture/ARCHITECTURE_DECISIONS.md#d-127) supersedes the separate analysis database of D-122: the M11 results get a home in the application database. Design: [UNIFIED_DATABASE_SCHEMA](../docs/architecture/UNIFIED_DATABASE_SCHEMA.md).
- **Migration `20261224092632_UnifiedAnalysisSchemas`** (additive): creates the schemas `processing`, `embeddings` and `semantics` and 23 empty tables; `public` is unchanged (its `pg_dump -s` is byte-identical with and without it). `Down` drops the tables and the three schemas. An API image built before it reports no pending migration on a migrated database and keeps working, so the application can be rolled back alone. `SegmentConfiguration` now names the existing alternate key `ak_segment_id_revision_id` explicitly, which the new composite foreign keys use (no schema change).
- **Model:** `Domain/Processing`, `Domain/Embeddings`, `Domain/Semantics` (plain entities); configurations in `Infrastructure/Persistence/Configurations/Analysis/` (`AnalysisSchemas.cs` holds the schema names and the SHA-256 and vector checks). Vectors are `real[]` (`float[]`), length = the configuration's dimension; no pgvector.
- **Reader:** `PostgresSimilarPassageResults` now takes a `SimilarResultsStore` (`Infrastructure/SimilarPassages/SimilarResultsStore.cs`): `M11AnalysisDatabase` when `ConnectionStrings:Analysis` is set (the separate M11 store, unchanged SQL), `AnalysisSchemas` otherwise (the same questions over the new schemas, on the application connection). Both run in one `REPEATABLE READ` transaction set `READ ONLY`. On the analysis schemas an empty admitted scope answers `Unavailable`/`NotConfigured`, as a copy without results did before. `NoSimilarPassageResults` is removed. Event 50 now reads "The similarity results ({Store}) could not be read ({Availability}): {ExceptionTypes}; SQLSTATE {SqlState}".
- **Data:** none is loaded by the migration. The M11 results are transferred only by `scripts/migration/m11-unify` under the owner-approved [M12_1_MIGRATION_RUNBOOK](../docs/M12_1_MIGRATION_RUNBOOK.md).

### Rights limits

The imported text is authorized for **local storage and private reading only** (D-103). This is the owner authorization of this copy; the source's own terms are "Public Domain". Do not expose port 8080 beyond the loopback interface, and do not use the text for search indexing, embeddings, AI or redistribution without a new owner authorization. `search index` enforces this for lexical search: it builds nothing for a dataset without an Allowed LexicalIndexing verdict (M10). *2026-11-29:* D-117 authorizes lexical indexing of the nine datasets of the initial corpus, for the local index only and the owner's local non-commercial use. It grants no embeddings, AI processing, public redistribution or deployment. *2026-12-08:* [D-121](../docs/DECISIONS.md#d-121) authorizes Embeddings of the four Russian Synodal Gospel revisions of `ebible-russyn` for the requested local M11 analysis only; it is recorded in the curated rights record and applied on the isolated M11 stand, not on live. It grants no other dataset, no AI processing beyond these embeddings, no public display or redistribution and no deployment.

### Package checks (SEC-10, INF-03, INF-04)

```powershell
dotnet list ReligionTexts.sln package --vulnerable --include-transitive   # must report no vulnerable packages
dotnet list ReligionTexts.sln package --include-transitive                # Domain: none; Application: no Npgsql, ASP.NET Core or AI SDK; no MediatR anywhere
```

To add or update a package, change `Directory.Packages.props` only, after checking that the package is stable, maintained and compatibly licensed, and that the vulnerability check stays clean. A project file holds `<PackageReference Include="…" />` without a version.

## Development environment (dated observations)

These are dated observations. On 2026-11-06 they were moved here, from the root CLAUDE.md, from this file's package section and from TECHNICAL_CONSTRAINTS §13, without being checked again, so the machine may differ today.

- **Host and project root:** Windows 11, with PowerShell and Git Bash. The project root is `D:\Development\ReligionTexts`, moved from `D:\ReligionTexts`, the path recorded in D-048.
- **Observed on 2026-10-22:** Windows 11 Pro, .NET SDK 10.0.302, Docker 29.2.1, Docker Compose v5.1.0, NVIDIA GeForce RTX 5070 Laptop GPU (8 GB VRAM), Intel Core i7-14650HX with about 32 GB RAM, Git 2.53 with Git Credential Manager. The repository was initialized on `main`, with `origin` = `https://github.com/serhii-pitenko-dev/ReligionTexts.git` (D-048). `gh` (GitHub CLI) was not installed.
- **Observed on 2026-10-26:** local SDK 10.0.402. The Docker build uses SDK 10.0.403 and runtime 10.0.14, both images pinned by digest in the `Dockerfile`.
- **Observed on 2026-12-24:** local SDK 11.0.101 with the .NET 10.0.16 runtimes. The Docker build uses SDK 10.0.405 and runtime 10.0.16, both images pinned by digest in the `Dockerfile`.

The local SDK versions are observations on different dates, not a contradiction.

## Further reading

- [M04_IMPLEMENTATION_BLUEPRINT](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): what was built, in which order, and how it was verified (§12.1, §14)
- [ONION_CQRS_MODULES](../docs/architecture/ONION_CQRS_MODULES.md): projects, areas, CQRS, Mediator
- [PERSISTENCE_DESIGN](../docs/architecture/PERSISTENCE_DESIGN.md), [DOCKER_DEPLOYMENT](../docs/architecture/DOCKER_DEPLOYMENT.md)
- [DECISIONS](../docs/DECISIONS.md): D-085–D-093 in particular
