# Backend

How the backend is built, configured and run. Structure and reasons: [architecture overview](../docs/architecture/overview.md) and the [ADRs](../docs/adr/README.md). What runs now: [releases.md](../docs/releases.md). Rules for changes: `.claude/rules/`.

The longer page with data model, commands and checks per block (M07 to M12.1) is in the [archive](../docs/history/backend-README.md). It describes the state of 2026-12-24; code and this page win.

## Projects

`Domain`, `Application`, `Infrastructure`, `Api`; the UI is in [frontend](../frontend/README.md). The Api references Web only to serve its static files. `engineering/check-references.ps1` checks the references.

| File in the root | Purpose |
|---|---|
| `ReligiousTexts.sln` | Five production and two test projects |
| `Directory.Build.props` | Target framework, nullable, implicit usings |
| `Directory.Packages.props` | Every NuGet version, with transitive pinning |
| `nuget.config` | nuget.org only |
| `.config/dotnet-tools.json` | `dotnet-ef` |

### Package versions

- The two files above are the only record of versions. Microsoft packages and `dotnet-ef` stay on **one servicing release**, 10.0.16 since 2026-12-24.
- `Microsoft.EntityFrameworkCore.Relational` is pinned without a direct reference, so that the family resolves to one release.
- `Microsoft.EntityFrameworkCore.Design` is a private asset of the Api.

## Commands

From the repository root:

```powershell
dotnet tool restore
dotnet build ReligiousTexts.sln
dotnet test --project tests/ReligiousTexts.UnitTests          # no Docker
dotnet test --solution ReligiousTexts.sln                     # integration tests start their own PostgreSQL
dotnet test --project tests/ReligiousTexts.UnitTests --filter "ClassName~UsageRightsTests"
pwsh -NoProfile -File engineering/check-references.ps1       # no output when correct
```

Failing tests exit with 2, no matching test with 8. The launch profiles of the test projects switch the telemetry of the test platform off; do not use `--no-launch-profile`.

### Docker

> The Compose project `religiontexts` is the **running site**. Build, migrate, import or restart it only for a release the owner approved ([releases.md](../docs/releases.md)). Trials use another project name, image tag and port.

In `backend/`, with `backend/.env` copied from [`.env.example`](.env.example):

| Purpose | Command |
|---|---|
| Start | `docker compose up -d`, then <http://127.0.0.1:8080> |
| Stop | `docker compose stop`. **Never** `down -v` |
| Migrations, never automatic | `docker compose --profile tools run --rm migrate` |
| Any command below | `docker compose --profile tools run --rm cli <command>` |

PostgreSQL has no port on the host; `docker-compose.dev.yml` publishes `127.0.0.1:55432`. The database is in the volume `religiontexts_pgdata`, source packages in the folder of `SOURCE_FILES_DIR` (default `data/source-files`), evidence of terms in `data/sources/`.

### Application commands

Commands that record curated data can be repeated. They write what is missing, never change or delete a recorded row and refuse the whole file when one differs.

| Command | Does |
|---|---|
| `acquire <source>` | Downloads and stores a source package within its curated record; needs the permission for local storage |
| `import <profile>`, `import validate <profile>` | Imports as a job in the foreground; validates without writing |
| `import publish\|reject <profile> <revision-id> --decision "…"` | Decides a held revision |
| `jobs enqueue\|work\|status\|cancel`, `batch readiness\|run` | Import queue; first corpus batch |
| `catalogue traditions\|associations\|collections\|schemes\|locators\|reference-names` | Curated catalogue |
| `bibliography record`, `dating record`, `dating publications`, `editorial record`, `witnesses record` | Curated references, dates, introductions, manuscript records |
| `counts record`, `search index` | Character counts; lexical search data for permitted datasets only |
| `rights record <dataset>`, `rights revoke <dataset> <use> --reason "…"` | Applies the curated rights record; revokes a permission |
| `align <work>`, `witnesses`, `witnesses show` | Read-only queries |
| `probe [url]`, `help` | Health probe; usage |

**Order on a new database:** `migrate`, `catalogue traditions`, `acquire`, `import`, `bibliography record`, then the other catalogue commands with `schemes` before `locators`, `counts record`, `search index`.

`scripts/smoke.ps1` checks a running stack against the stored source, read-only without `-Import`. Backup and restore: `scripts/backup/`.

## Configuration

From `appsettings*.json` and environment variables. `StartupConfiguration.cs` checks what the mode needs before anything starts. An error names the setting, never its value; exit code 1. A wrong command line exits with 2.

| Setting | Meaning |
|---|---|
| `ConnectionStrings:Main` | Required, except for `probe` and `help` |
| `ConnectionStrings:Analysis` | Optional: the separate M11 database, read-only. Not set: the reader uses the analysis schemas of the main database |
| `SourceFiles:Root` | For `acquire`, `import`, `jobs work`, `batch`. Must exist, except for `acquire` |
| `ImportJobs:*` | `LeaseSeconds` 60, `HeartbeatSeconds` 15, `AttemptTimeoutSeconds` 1800, `MaxAttempts` 3, `RetryBaseSeconds` 10, `RetryMaxSeconds` 300, `BatchSize` 250, `PollMilliseconds` 1000, `Worker:Enabled` false |

Whether the database answers and is migrated is not checked at start: `/health/ready` answers 503 until it is; `/health/live` only says that the process runs.

## API

Read-only, under `/api`. `?lang=en|uk|ru` chooses names, never texts. Names fall back to English, then to the first recorded language, and carry their language. An unreadable version answers 404 like an unknown one. Errors are Problem Details with `traceId`.

| Routes | Content |
|---|---|
| `/text-versions`, `/{key}`, `/{key}/reader`, `/locators`, `/character-counts`, `/similar` | Versions, text pages, locators, counts, prepared similar passages |
| `/works/{key}`, `/alignment`, `/witnesses`, `/dates` | A work, passages of its versions side by side, witnesses of a passage, datings |
| `/traditions`, `/{key}`, `/{key}/description` | Traditions; only a reviewed description is served |
| `/collections`, `/reference-schemes`, `/bibliography`, `/witnesses`, each with `/{key}`; `/dating-hypotheses/{key}` | Catalogue and evidence. Claims of level RS are never served |
| `/search/reference`, `/search/text` | Search |

## Import

- One job at a time per profile. A lease with a fenced token guards every write; a crashed worker is replaced after the lease.
- Outcomes: `Succeeded`, `Unchanged`, or `Held` when another revision is already published. Then nothing changes until the owner decides.
- Retried today: transient errors, time limits **and unknown errors**. [D-144](../docs/DECISIONS.md#d-144) says that unknown errors stop; this is not implemented yet.
- Adapters: `ebible-usfx` 1 to 3, `vri-cst` 1, `gutenberg-text` 1, `cntr-mes` 1. A profile pins adapter, version, expected coverage and scope; a pending scope is refused.
- A recorded rights evaluation is never edited. A new one replaces it only through a complete `supersedes` entry.

## Search

- *Reference:* names of `reference-names.json` and the syntax of the scheme; at most 200 places.
- *Text:* `exact`, `phrase` or `fulltext`. Full text stems English and Russian. Every other language matches whole words without case and diacritics.
- The preferred language gets a factor of 1.25 and never hides results. Only datasets that allow lexical indexing **and** private reading take part.

## Logging and correlation

- JSON lines in production, one `RequestCompleted` per request with the route template. Never logged: path, query, headers, body, arguments of commands.
- An unexpected failure is logged by exception types and SQLSTATE only, because messages of the database can quote data. The answer has the same `traceId` as the log entry; a command prints its execution id.
- Log entries of commands go to standard error, results as JSON to standard output.
- Client trace headers are ignored. The request logger of ASP.NET Core is off because it logs full addresses.
- Database messages still reach PostgreSQL's own log and the failed import run.

## Rights limits

Uses are permitted per source and use: [rights and import](../.claude/rules/rights-import.md). Do not expose port 8080 beyond the loopback interface.

## Package checks (SEC-10, INF-03, INF-04)

```powershell
dotnet list ReligiousTexts.sln package --vulnerable --include-transitive   # none
dotnet list ReligiousTexts.sln package --include-transitive                # Domain: none; Application: no Npgsql, ASP.NET Core or AI SDK; no MediatR
```

A package is changed only in `Directory.Packages.props`, after a check that it is stable, maintained and compatibly licensed.

## Development environment

Observed on 2026-12-24: Windows 11, SDK 11.0.101 with the .NET 10.0.16 runtimes. The Docker build uses SDK 10.0.405 and runtime 10.0.16, pinned by digest in the `Dockerfile`. Hardware of the first plan (2026-10-22): RTX 5070 Laptop with 8 GB, i7-14650HX, 32 GB RAM. Earlier observations: archive.
