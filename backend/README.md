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
| `ReligionTexts.Api` | ASP.NET Core host and composition root: read-only endpoints, Problem Details, DI, configuration, health checks, the curated source records (`Curation/`), the curated catalogue record (`Curation/Library/catalogue.json`, M07-A) and the local CLI verbs `migrate`, `acquire`, `import`, `catalogue`, `rights revoke`, `probe` | Application, Infrastructure, Web (hosting only; `Aliases="web"` against CS0433) | `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.EntityFrameworkCore.Design` (private, tooling) |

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
- **One servicing release:** the Microsoft packages and the `dotnet-ef` tool use one .NET 10 servicing release from nuget.org, 10.0.13 in both files on 2026-11-06. `Npgsql.EntityFrameworkCore.PostgreSQL` and `EFCore.NamingConventions` are not Microsoft packages and have their own versions.
- **`Microsoft.EntityFrameworkCore.Design`** is a private (tooling) asset of the Api only.

Frontend packages are listed in [`../frontend/README.md`](../frontend/README.md). To add or update a package, see [Package checks](#package-checks-sec-10-inf-03-inf-04). The SDK and Docker images observed are in [Development environment](#development-environment-dated-observations).

## Commands

Build, from the repository root:

```powershell
dotnet tool restore                      # installs the pinned dotnet-ef
dotnet restore
dotnet build ReligionTexts.sln
dotnet sln ReligionTexts.sln list        # must list exactly five projects
```

### Docker (this folder)

Compose project `religiontexts`. Run these commands in `backend/`. They need `backend/.env`, copied from [`.env.example`](.env.example), which is gitignored.

| Purpose | Command |
|---|---|
| Start (PostgreSQL and the API with the reader) | `docker compose up -d`, then open <http://127.0.0.1:8080> |
| Stop | `docker compose stop` (or `docker compose down`; the volume stays). **Never** `down -v` |
| Build after code changes | `docker compose build api`, then `docker compose up -d` |
| Apply migrations (never automatic) | `docker compose --profile tools run --rm migrate` |
| Acquire the eBible `russyn` package | `docker compose --profile tools run --rm cli acquire ebible-russyn` |
| Import John (repeatable; unchanged input imports nothing) | `docker compose --profile tools run --rm cli import ebible-russyn-john` |
| Record the curated traditions (repeatable; needs no work) | `docker compose --profile tools run --rm cli catalogue traditions` |
| Record the curated work associations (repeatable; after the import) | `docker compose --profile tools run --rm cli catalogue associations` |
| Record the curated collections (repeatable; after the import; M07-B) | `docker compose --profile tools run --rm cli catalogue collections` |
| Record the curated reference schemes and canonical schemes (repeatable; after the import; M07-C) | `docker compose --profile tools run --rm cli catalogue schemes` |
| Derive and record the segment locators (repeatable; after `catalogue schemes`; M07-C) | `docker compose --profile tools run --rm cli catalogue locators` |
| Revoke an owner authorization | `docker compose --profile tools run --rm cli rights revoke ebible-russyn PrivateReading --reason "…"` |
| Smoke and fidelity checks | `./scripts/smoke.ps1` from the repository root (`-Import` adds a repeat import) |

Where things are:
- **Database:** Docker volume `religiontexts_pgdata`. PostgreSQL has no host port; `docker-compose.dev.yml` publishes `127.0.0.1:55432` when needed.
- **Stored source packages:** `data/source-files/` (gitignored). It is mounted only into the `cli` service.
- **Terms evidence:** `data/sources/ebible-russyn/evidence/`.

### Configuration and its validation

Settings come from `appsettings.json`, `appsettings.{Environment}.json` and environment variables (`ConnectionStrings__Main`, `SourceFiles__Root`). The API also reads command-line arguments; the commands do not. In Docker, Compose sets `ConnectionStrings__Main` from `backend/.env`, and the image sets `SourceFiles__Root=/data/source-files`.

Before anything is composed, `ReligionTexts.Api/Configuration/StartupConfiguration.cs` checks what the mode needs (INF-09):

| Mode | Settings it needs | Checks |
|---|---|---|
| API (no verb) | `ConnectionStrings:Main` | Set, not empty, and accepted by Npgsql: syntax, keywords, value types and required parts such as `Host`. The check uses Npgsql's own parser and data-source validation and adds no rules |
| `migrate`, `rights revoke`, `catalogue traditions`, `catalogue associations`, `catalogue collections`, `catalogue schemes`, `catalogue locators` | `ConnectionStrings:Main` | As for the API |
| `acquire <source>` | `ConnectionStrings:Main`, `SourceFiles:Root` | As for the API. `SourceFiles:Root` is set, not empty, a valid path and not a file. A folder that does not exist yet is allowed: the store creates it when it saves a file |
| `import <profile>` | `ConnectionStrings:Main`, `SourceFiles:Root` | As for `acquire`, and the folder must exist |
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
- **Checked on 2026-11-07** (Bridge run 20261107-001, tasks 002 and 003). The published Api ran on Windows outside Docker (`dotnet ReligionTexts.Api.dll`), with dummy settings and canary values; task 002 also used a disposable PostgreSQL project on a loopback port. The evidence is kept outside the repository. `dotnet run` itself was not run.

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
- **Output streams.** Every log entry goes to standard error. Standard output carries only the command's result: JSON for `acquire`, `import`, `catalogue` and `rights revoke`, text for `migrate`, the usage text for `help`.
- **Scopes.** Each command that builds the host gets two scopes, on every entry including EF Core's:
  - `Command`: the fixed name `migrate`, `acquire`, `import`, `catalogue traditions`, `catalogue associations`, `catalogue collections`, `catalogue schemes`, `catalogue locators` or `rights revoke`;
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
- **Checked on 2026-11-08** (Bridge run 20261107-001, tasks 004 to 006).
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
- **Later checks, 2026-11-08** (Bridge run 20261107-001, tasks 007 and 008). The block above records what tasks 004 to 006 checked, and is kept as written. Later checks ran on the isolated verification image `religiontexts-api:verify-t006-20261108-final`:
  - tasks 007 and 008 verified the actual frontend in a browser, in en, uk and ru;
  - task 008 also verified the John import, with all 879 verses identical to the source, and the repeat import (`Unchanged`, with the same revision).

  These are still not checked:
  - `dotnet run`;
  - the import path where an error arrives after a successful commit.

  On 2026-11-08 the running stack was still not redeployed. Its current deployment state is recorded in [STATUS §2](../docs/STATUS.md#2-repository-and-application-as-last-recorded). Details are in the [M06 acceptance report](../docs/M06_ACCEPTANCE_REPORT.md).

### Catalogue: traditions and work associations (M07-A)

The first block of M07, approved by the owner on 2026-11-09 (Bridge run 20261109-004). It moves the traditions, their names and the assignment of works to traditions from the frontend into the database and the API. It holds no collections, classification schemes, bibliography, datings or approved descriptions; those remain M07 work ([M07_PROGRESS](../docs/M07_PROGRESS.md)).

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

**Checked on 2026-11-09** (Bridge run 20261109-004) on the verification image `religiontexts-api:verify-m07a-20261109`, in disposable Compose projects with their own volumes, loopback ports and dummy passwords: a fresh database, an upgrade of a restored copy of the live database, and a revocation. The running stack was not changed. Results: [M07_PROGRESS](../docs/M07_PROGRESS.md). *2026-11-12:* deployed to the local stack in the order above for an existing database (Bridge run 20261110-001). The deployment state is recorded in [STATUS §2](../docs/STATUS.md#2-repository-and-application-as-last-recorded).

### Catalogue: collections (M07-B)

Approved by the owner on 2026-11-12 (Bridge run 20261112-001). **Implemented and verified in isolation on 2026-11-13; not reviewed, deployed or committed.** *Later on 2026-11-13:* independently reviewed, accepted by the owner and **deployed to the local stack** (run 20261113-002, [runbook](../docs/M07BC_DEPLOYMENT_RUNBOOK.md), [record](../docs/M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002)); not committed. The design, the implementation defaults and the checks are in [M07BC_DESIGN_VERIFICATION](../docs/M07BC_DESIGN_VERIFICATION.md).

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
- `catalogue locators` derives the locators of each mapped version's current published revision. Every source locator must be `{BOOK}.{chapter}.{verse}` in the mapping's book and agree with the division and segment labels. The locus is `{prefix}.{chapter}.{verse}`, and the sort key is `chapter × 1,000,000 + verse × 1,000`. Any segment the rule cannot address, an unknown method or rule version, or a recorded set with another digest or decision refuses the run. A recorded set is never recalculated in place.

**Order.** After the import: `catalogue schemes`, then `catalogue locators`. Locators belong to a revision: after an import that publishes a new revision, run `catalogue locators` again.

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

### Rights limits

The imported text is authorized for **local storage and private reading only** (D-103). This is the owner authorization of this copy; the source's own terms are "Public Domain". Do not expose port 8080 beyond the loopback interface, and do not use the text for search indexing, embeddings, AI or redistribution without a new owner authorization.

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

The two local SDK versions are observations on different dates, not a contradiction.

## Further reading

- [M04_IMPLEMENTATION_BLUEPRINT](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): what was built, in which order, and how it was verified (§12.1, §14)
- [ONION_CQRS_MODULES](../docs/architecture/ONION_CQRS_MODULES.md): projects, areas, CQRS, Mediator
- [PERSISTENCE_DESIGN](../docs/architecture/PERSISTENCE_DESIGN.md), [DOCKER_DEPLOYMENT](../docs/architecture/DOCKER_DEPLOYMENT.md)
- [DECISIONS](../docs/DECISIONS.md): D-085–D-093 in particular
