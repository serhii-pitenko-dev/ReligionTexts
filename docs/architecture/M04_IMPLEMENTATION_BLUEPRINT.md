# M04 Implementation Blueprint — First Vertical Slice (M04A)

**Status:** approved by the owner as the implementation baseline (Prompt 04B) · steps 1–2 of 8 implemented (§12.1) · **Date:** 2026-10-23
Related: [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md) · [DOCKER_DEPLOYMENT](DOCKER_DEPLOYMENT.md) · [DOMAIN_MODEL §5.8](DOMAIN_MODEL.md) · [DECISIONS D-085–D-097](../DECISIONS.md)

This document turns the approved M03 architecture into the first running application. It adds no new architecture. Where M03 left a choice to M04, the choice is made here (§4).

## 1. Scope of the first vertical slice

1. Register one work and one edition (text version) through CQRS commands.
2. Persist a few passages (segments) in PostgreSQL.
3. Retrieve them through a CQRS query and the HTTP API.
4. Display them in a basic Blazor/MudBlazor reader, in English, Ukrainian and Russian UI (D-055).

**Data:** neutral **demonstration placeholders only** (§10), never religious text. **Out of scope:** real dataset acquisition and import, the rights policy, witnesses, markup, locators, search, background jobs, AI, the full M05 prototype.

## 2. Solution layout

```
ReligionTexts.sln
Directory.Build.props            net10.0, nullable, implicit usings
Directory.Packages.props         central package versions (pinned)
.config/dotnet-tools.json        dotnet-ef (pinned)
.gitattributes                   LF for Dockerfile and shell scripts
docker-compose.yml               postgres, api, migrate
docker-compose.dev.yml           optional: publishes PostgreSQL on 127.0.0.1 for IDE work
.env.example                     documents every variable; .env stays gitignored
scripts/smoke.ps1                automated smoke checks (§12)
backend/
  README.md  CLAUDE.md  Dockerfile
  ReligionTexts.Domain/
    Common/          LanguageTag, LocalizedText
    Sources/         Dataset, DatasetVersion
    Library/         Work
    Corpus/          Publication, TextVersion, TextVersionRevision, Division, Segment
  ReligionTexts.Application/
    Common/Mediator/        IRequest, ICommand, IQuery, IRequestHandler, IMediator, Mediator
    Common/Persistence/     IAppDbContext
    Common/Exceptions/      NotFoundException, DomainRuleException
    Contracts/              API request/response records (BCL types only; linked into Web, §6)
    Sources/Commands/RegisterDataset/
    Library/Commands/RegisterWork/
    Corpus/Commands/RegisterTextVersion/  Corpus/Commands/PublishRevision/
    Corpus/Queries/GetTextVersions/       Corpus/Queries/GetReaderPage/
    DependencyInjection.cs  (AddApplication)
  ReligionTexts.Infrastructure/
    Persistence/AppDbContext.cs  Persistence/Configurations/{Sources,Library,Corpus}/  Persistence/Migrations/
    DependencyInjection.cs  (AddInfrastructure)
  ReligionTexts.Api/
    Program.cs  Endpoints/  Tools/ (migrate, seed-demo)  appsettings.json
frontend/
  README.md  CLAUDE.md
  ReligionTexts.Web/
    Program.cs  App.razor  Layout/  Pages/ (Home, Reader)  Services/ (ApiClient, CultureService)
    Resources/ (Strings.resx, Strings.uk.resx, Strings.ru.resx)  Theme/  wwwroot/
```

Folders are created only for what the slice uses (D-086, D-093). No integration-test project in the slice; the optional single test project (outside the five-project count) is added only when a data-integrity risk justifies it (D-050).

## 3. Project references

| Project | Project references | Packages |
|---|---|---|
| `ReligionTexts.Domain` | — | None |
| `ReligionTexts.Application` | Domain | `Microsoft.EntityFrameworkCore` (provider-independent, for `IAppDbContext`), `Microsoft.Extensions.DependencyInjection.Abstractions` |
| `ReligionTexts.Infrastructure` | Application (and Domain through it) | `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions` |
| `ReligionTexts.Api` | Application, Infrastructure, **Web (hosting only)** | `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.AspNetCore.OpenApi`, `Microsoft.EntityFrameworkCore.Design` (tooling, private asset) |
| `ReligionTexts.Web` | — (contracts are linked source files, §6) | `Microsoft.AspNetCore.Components.WebAssembly`, `MudBlazor`, `Microsoft.Extensions.Localization` |

```mermaid
flowchart BT
    Domain["ReligionTexts.Domain"]
    Application["ReligionTexts.Application"]
    Infrastructure["ReligionTexts.Infrastructure"]
    Api["ReligionTexts.Api<br/>composition root + host"]
    Web["ReligionTexts.Web<br/>Blazor WebAssembly"]
    Application --> Domain
    Infrastructure --> Application
    Api --> Application
    Api --> Infrastructure
    Api -.->|serves static files| Web
    Web -.->|HTTP /api| Api
```

Solid arrows are project references (Onion direction, D-087). Api references Web only to serve its compiled static files. Web calls the API over HTTP and never references a backend project. Domain stays persistence-independent: no EF Core, Npgsql, ASP.NET Core or AI package.

## 4. Key technical choices

| Topic | Choice | Basis |
|---|---|---|
| .NET | .NET 10 (SDK 10.0.302 installed) | R-01 |
| Web hosting | **Blazor WebAssembly served by the Api** from the same origin: one backend image, no CORS, a strict HTTP boundary, local-storage preferences readable before startup | D-092, R-02, OQ-02 |
| API style | Minimal APIs grouped per area under `/api`; RFC 9457 Problem Details; built-in OpenAPI document | R-16 |
| DTO sharing | Contract records in `Application/Contracts`, compiled into Web as linked source files (§6) | OQ-03, D-085 |
| Data access | Handlers use `IAppDbContext` (EF Core `DbSet<T>` + `SaveChangesAsync`); no repositories, no Unit-of-Work wrapper | D-088, owner M04A |
| Naming | snake_case through `EFCore.NamingConventions`; one schema (`public`) | R-33 |
| Database keys | UUIDv7 for aggregate roots; `bigint` identity for segments and divisions | OQ-48 (default applied) |
| Package versions | Central package management; every package pinned and reviewed (SEC-10) | — |
| PostgreSQL | Version 18 from a `pgvector/pgvector` image tag, pinned by digest in step 6 after an extension check (`vector`, `pg_trgm`, `btree_gist`); version 17 if that check fails | D-083 |
| Fonts | System font stacks in the slice; no font CDN (font choice is M05, OQ-22) | D-037 |

## 5. Blazor hosting and API integration

- Web is a standalone Blazor WebAssembly project. Api serves its files (`UseBlazorFrameworkFiles` / static assets, `MapFallbackToFile("index.html")`). The exact hosting calls are confirmed against .NET 10 in step 7; if they no longer work, Web is served as static files by a small separate container instead (D-092 allows the arrangement to be chosen in M04).
- API routes live under `/api/...`. Health endpoints are `/health/live` and `/health/ready`. Every other path falls back to the Blazor app.
- Web's `HttpClient` uses the page's base address, so no URL configuration is needed.

## 6. Sharing request/response DTOs without another project

- API-facing records live in `ReligionTexts.Application/Contracts/<Area>/`, for example `ReaderPageDto`, `SegmentDto`, `TextVersionSummaryDto`. Query handlers return them directly.
- `ReligionTexts.Web.csproj` compiles the same files: `<Compile Include="..\..\backend\ReligionTexts.Application\Contracts\**\*.cs" LinkBase="Contracts" />`.
- **Rule:** contract files use only BCL types and other contract types. Because Web references no backend project, a contract that touches a Domain or EF Core type fails Web's build. The rule is enforced by the compiler.
- JSON uses the System.Text.Json web defaults (camelCase) on both sides.

## 7. Dependency injection and the custom Mediator

```csharp
// Program.cs (Api) — composition root
builder.Services.AddApplication();                         // Mediator + all handlers in the Application assembly
builder.Services.AddInfrastructure(builder.Configuration); // AppDbContext (Npgsql), IAppDbContext
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
```

- **Mediator** (`Application/Common/Mediator`, about 100 lines): `IMediator.Send<TResponse>(IRequest<TResponse>, CancellationToken)`. One handler per request type, resolved from the request's DI scope. A per-request-type invoker is cached after first use. No pipelines, no notifications, no MediatR (D-007, D-080, D-088).
- **Registration:** `AddApplication()` scans the Application assembly once for `IRequestHandler<,>` implementations and registers them as scoped. At startup, a check fails fast if a request type has zero or several handlers.
- **Errors:** handlers throw `NotFoundException` (404) or `DomainRuleException` (422). The Api maps them to Problem Details. The Mediator never catches.
- **Endpoints** stay thin, for example `group.MapGet("/text-versions/{key}/reader", (string key, int? division, int? after, string? lang, IMediator m, CancellationToken ct) => m.Send(new GetReaderPage(key, division ?? 1, after ?? 0, lang), ct));`.

## 8. AppDbContext and migrations

- `AppDbContext : DbContext, IAppDbContext` in `Infrastructure/Persistence`. Configurations are applied with `ApplyConfigurationsFromAssembly`, and `UseSnakeCaseNamingConvention()` sets the naming. The context exposes `DbSet`s for the slice's aggregates: `Datasets`, `Works`, `Publications`, `TextVersions`, `Revisions`, plus `Divisions` and `Segments` for paging queries.
- Domain entities have private setters and a private parameterless constructor; there are no attributes. Value objects (`LanguageTag`, localized titles) are mapped as owned or complex types.
- **Workflow:**
  1. `dotnet ef migrations add <Name> --project backend/ReligionTexts.Infrastructure --startup-project backend/ReligionTexts.Api --output-dir Persistence/Migrations`
  2. Review the generated code and `dotnet ef migrations script`.
  3. Apply explicitly: `docker compose run --rm migrate`, or `dotnet run --project backend/ReligionTexts.Api -- migrate` against the development database.
  4. Commit the migration with its snapshot.
- **The API never migrates on startup** (D-092). `/health/ready` reports *not ready* while migrations are pending.
- **First migration** `InitialSlice` creates nine tables: `dataset`, `dataset_version`, `work`, `work_title`, `publication`, `text_version`, `text_version_revision`, `division`, `segment` (`text` column, D-091). Constraints: unique keys; one published revision per text version (partial unique index); unique `(revision_id, seq)` and `(revision_id, segment_key)`. No extensions yet; each is enabled by the migration that first needs it (D-093).

## 9. Docker Compose

| Service | Image | Notes |
|---|---|---|
| `postgres` | `pgvector/pgvector` (§4), pinned by digest | Named volume `pgdata`; health check `pg_isready`; port not published (only via `docker-compose.dev.yml`, `127.0.0.1:5432`) |
| `api` | Backend image from `backend/Dockerfile` (build context: repository root; publishes Api with Web's static files) | `depends_on: postgres (service_healthy)`; `127.0.0.1:8080:8080`; `ConnectionStrings__Main=Host=postgres;Database=religiontexts;Username=religiontexts;Password=${POSTGRES_PASSWORD}` |
| `migrate` | Same backend image, `command: ["migrate"]`, Compose profile `tools` | Run explicitly: `docker compose run --rm migrate` |

- `POSTGRES_PASSWORD` comes from the gitignored `.env`; `.env.example` documents it. The slice uses one database role; separate DDL and DML roles follow with OQ-50.
- No source-file volume, worker, web container or AI runtime in the slice (D-093).
- **First run:** `docker compose build` → `docker compose up -d postgres` → `docker compose run --rm migrate` → `docker compose run --rm api seed-demo` → `docker compose up -d api` → open `http://127.0.0.1:8080`.

## 10. The vertical slice in detail

**Domain (minimal subset of DOMAIN_MODEL §5):**

| Entity | Slice fields |
|---|---|
| `Dataset` | Key, title, kind (*demonstration* or *source*) |
| `DatasetVersion` | Dataset, anchor kind, anchor value, recorded at |
| `Work` | Key, localized titles (language, value, origin) |
| `Publication` | Key, kind (edition kinds), title as published |
| `TextVersion` | Key, work, publication, kind (*edition*), language tag, current revision |
| `TextVersionRevision` | Text version, dataset version, status, published at |
| `Division`, `Segment` | Revision, ordinal or sequence, key, label; segment `text` |

**Use cases:**

| Kind | Name | Behaviour |
|---|---|---|
| Command | `RegisterDataset` | Creates a dataset and its first version |
| Command | `RegisterWork` | Creates a work with localized titles |
| Command | `RegisterTextVersion` | Creates the publication (edition) and the text version |
| Command | `PublishRevision` | Validates (unique keys, contiguous sequence), stores divisions and segments with EF Core batched inserts, and publishes in one transaction |
| Query | `GetTextVersions` | Readable text versions with work title, version title, language and demonstration flag |
| Query | `GetReaderPage` | One division of the published revision, keyset-paged by sequence; the work title in the requested UI language, falling back to English or any language with a language marker (L10N-09) |

**API (read-only, R-13):** `GET /api/text-versions` and `GET /api/text-versions/{key}/reader?division=&after=&size=&lang=`. There are **no write endpoints**. Commands run only through the local `seed-demo` verb.

**Web:**
- **Layout:** MudBlazor with one central theme using the D-010 palette, an app bar and a language selector (English, Українська, Русский).
- **Home:** lists the readable text versions.
- **Reader:** work title and version label, a language badge, a **Demonstration data** banner, numbered passages inside a container with `lang` and `dir` attributes, and paging controls only when there is more than one page.
- **Strings:** every user-facing string comes from `.resx` in `en`, `uk` and `ru` through `IStringLocalizer`.
- **Culture:** stored in local storage, applied before the app starts (all globalization data loaded), changed by reloading the page on the same URL; on first visit the browser language is used if supported, otherwise English (D-041, D-042).

**Demonstration data (`seed-demo` verb in Api `Tools/`):**
- **Records created:** one dataset of kind *demonstration* ("ReligionTexts demonstration data", project-authored, not a religious text), one work ("Demonstration work A", with uk/ru placeholder titles), one edition and three to five neutral English sentences such as "Demonstration passage 1."
- **Never used:** religious text, quotations, dates or attributions (INT-03).
- **Idempotent:** a second run changes nothing.
- **Flagged:** every response and screen built on this dataset carries the demonstration flag.

## 11. Data and rights guardrails

- The slice has **no acquisition or import path**: no source adapters, no HTTP clients for repositories, no import command. Real datasets stay blocked until their individual rights records and authorizations exist (D-084, D-094, D-097).
- Until the rights policy is built (before the first real import, M08), the reader queries return **only text versions whose dataset kind is *demonstration***. Deny-by-default therefore holds from the start (D-093).
- Demonstration rows are never mixed into the real corpus. They can be removed with one delete of the demonstration dataset, which is done only with the owner's confirmation.

## 12. Implementation sequence

| Step | Work | Done when |
|---|---|---|
| 1 | Solution, five projects, references (§3), `Directory.Build.props`, central packages, tool manifest, `.gitattributes`; backend and frontend `README.md` + `CLAUDE.md` | `dotnet build` succeeds with five production projects |
| 2 | Mediator, `AddApplication`, exception types | The startup handler check runs |
| 3 | Domain subset (§10) with its invariants | Builds with no package references in Domain |
| 4 | `AppDbContext`, configurations, `AddInfrastructure`, migration `InitialSlice` (reviewed) | The script contains the nine tables and constraints |
| 5 | Commands, queries, contracts, endpoints, Problem Details, OpenAPI, health checks, `migrate` and `seed-demo` verbs | API smoke calls return expected JSON |
| 6 | `backend/Dockerfile`, `docker-compose.yml`, `docker-compose.dev.yml`, `.env.example`; pin the PostgreSQL image after the extension check | The first-run sequence in §9 works |
| 7 | Web: hosting in Api, theme, layout, localization, Home and Reader pages, API client | The reader shows the demonstration passages in all three UI languages |
| 8 | `scripts/smoke.ps1`; root README status line | Every criterion in §13 passes and is reported |

### 12.1 Implementation notes

**Step 1 (2026-10-23, Prompt 04B): done.** The solution builds with five production projects, 0 warnings and 0 errors. Pinned versions are in the root `Directory.Packages.props` and listed in [backend/README.md](../../backend/README.md) and [frontend/README.md](../../frontend/README.md). Findings that refine §2–§4 without changing the architecture:

- **Solution format:** .NET 10 creates `.slnx` by default; `ReligionTexts.sln` was created with `--format sln`.
- **Tool manifest:** the .NET 10 `tool-manifest` template writes `dotnet-tools.json` to the current directory; it was moved to `.config/dotnet-tools.json` as in §2. The SDK finds it in either place.
- **Package versions:** the Microsoft packages use the latest .NET 10 servicing release (10.0.13), newer than the runtime bundled with the installed SDK 10.0.302 (10.0.10). The SDK's implicit WebAssembly packages stay at 10.0.10. The build is clean and the WebAssembly app boots with this combination. Transitive pinning keeps the EF Core family on 10.0.13; without it, `Microsoft.EntityFrameworkCore.Relational` resolved to Npgsql's lower bound, 10.0.4.
- **`nuget.config`** (not in §2): restore uses nuget.org only. The development machine has additional user-level package sources.
- **Api → Web reference:** a plain project reference is required. With `ReferenceOutputAssembly="false"`, Web's own files are still served, but its package assets (`_content/MudBlazor/…`) are not.

**Step 2 (2026-10-24): done.** The Mediator, `AddApplication()` and the two exception types are as described in §7. `AddApplication()` registers handlers as scoped and throws at startup if a request type in the Application assembly has no handler or more than one. At dispatch, a missing handler or several registered handlers (for example, one added outside `AddApplication()`) cause a clear `InvalidOperationException`. No production request exists yet. Dispatch, scoping, exception propagation and the registration checks were verified with a throwaway harness outside the repository.

**Carried forward:**

- **Step 3:** Domain must not use the Application exception types. Decide how domain invariant violations reach the Api's 422 mapping, for example by handlers checking rules and throwing `DomainRuleException`, or by a small Domain exception type that the Api also maps.

- **Step 5:** once `Application/Contracts` is linked into Web, the Api will see each contract type in two assemblies, Application and Web. That causes CS0433 if Api code names a contract type. A candidate fix is an `Aliases` attribute on the Api → Web reference; check it when contracts are introduced. `AddDbContextCheck` (§7) also needs the `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` package, which §3 does not list.
- **Step 6:** the template's `UseHttpsRedirection` logs "Failed to determine the https port" under the HTTP profile. Decide on it together with the HTTP-only Compose binding (§9).

## 13. Acceptance criteria for the first running application

1. The solution builds with **exactly five production projects** and no errors; new warnings are reviewed.
2. Package check: Domain has no package references; Application references only provider-independent EF Core and DI abstractions; Npgsql appears only in Infrastructure (and Api through it); **no MediatR anywhere**.
3. `docker compose run --rm migrate` creates the schema on an empty database. Before that, `/health/ready` reports pending migrations; afterwards it reports ready. The API never migrates by itself.
4. `seed-demo` creates the demonstration dataset, work, edition and passages; a second run creates no duplicates.
5. `GET /api/text-versions/{key}/reader` returns the passages in sequence order with the demonstration flag; an unknown key returns 404 Problem Details.
6. `http://127.0.0.1:8080` shows the reader with the MudBlazor layout, the **Demonstration data** banner, the version label, a language badge and the passages.
7. Switching the UI between English, Українська and Русский changes every UI string, survives a page refresh, and keeps the current URL; no hardcoded UI strings remain (L10N-14 criteria 1–3 and 10).
8. Data survives `docker compose down` and `up` (named volume); PostgreSQL is reachable only inside the Compose network unless the dev override is used.
9. No acquisition or import code exists, and the database contains only the demonstration dataset.
10. `scripts/smoke.ps1` automates checks 3, 4, 5 and 8, and confirms that the app shell and its `_framework` files are served. Checks 6 and 7 are done manually in a browser, because UI test automation is a Phase 2 item (D-020). All results are listed in the task report.
