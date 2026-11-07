# M04 Implementation Blueprint — First Vertical Slice (M04A)

**Status:** approved by the owner as the implementation baseline (Prompt 04B) · steps 1–8 of 8 implemented (§12.1; steps 4–8 on 2026-10-26, Bridge run 20261026-001; review corrections of task 002 in §14.3, §14.5 and §14.7a) · database and deployment decisions D-098–D-101 noted in §2, §4, §9 and §12.1 (2026-10-25) · **scope changed by the owner to a real text (OD-RT, D-102, D-103): §14 replaces the demonstration-only parts of §1, §9–§11 and §13** (2026-10-26) · **Date:** 2026-10-23
Related: [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md) · [DOCKER_DEPLOYMENT](DOCKER_DEPLOYMENT.md) · [DOMAIN_MODEL §5.8](DOMAIN_MODEL.md) · [DECISIONS D-085–D-103](../DECISIONS.md)

This document turns the approved M03 architecture into the first running application. It adds no new architecture. Where M03 left a choice to M04, the choice is made here (§4).

> **Navigation note (2026-11-06).** This blueprint is a dated record. The approval it records stands: the owner approved it as the implementation baseline (Prompt 04B), with §14 replacing the demonstration-only parts, and its text is not rewritten. Newer information is kept elsewhere:
> - **Current state, including M05:** [STATUS](../STATUS.md). The interface has changed since §14.5; for example, the Library page moved from `/` to `/library`. [frontend/README](../../frontend/README.md) describes the frontend as built now.
> - **Commands:** [backend/README](../../backend/README.md#commands) keeps the commands to use; §14.6 lists them as of 2026-10-26.
> - **Choices without a decision record:** the choices of §4 whose basis is a recommendation or an open question rather than a D-ID (the .NET version, the hosting model, DTO sharing, the database keys and the PostgreSQL image) are listed in [DECISIONS §4](../DECISIONS.md#4-choices-without-a-decision-record). The owner's approval of this blueprint made them the implementation baseline; it created no decision record.

## 1. Scope of the first vertical slice

1. Register one work and one edition (text version) through CQRS commands.
2. Persist a few passages (segments) in PostgreSQL.
3. Retrieve them through a CQRS query and the HTTP API.
4. Display them in a basic Blazor/MudBlazor reader, in English, Ukrainian and Russian UI (D-055).

**Data:** neutral **demonstration placeholders only** (§10), never religious text. **Out of scope:** real dataset acquisition and import, the rights policy, witnesses, markup, locators, search, background jobs, AI, the full M05 prototype.

> **Scope change (2026-10-26, owner decision OD-RT, D-102, D-103):** the slice was built on a **real text** instead: the complete Gospel of John in the Russian Synodal translation from eBible (`russyn`), with the minimum real-source acquisition and import, provenance, translation modelling and rights enforcement it needs. No demonstration data exists. The "Data" and "Out of scope" lines above are superseded for acquisition, import, locators and the rights policy; witnesses, markup, search, background jobs, AI and the full M05 prototype stay out of scope. What was built is described in [§14](#14-real-text-slice-od-rt-d-102-d-103).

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

**Revised location direction (D-098, 2026-10-25):** the PostgreSQL deployment configuration belongs to this repository **under `backend/`**. The tree above still shows `docker-compose.yml`, `docker-compose.dev.yml` and `.env.example` at the repository root, as approved in M04A. In step 6 they are placed under `backend/`, next to `backend/Dockerfile`. The exact file names and paths are settled in step 6 (OQ-54); the follow-ups are listed in §12.1. Nothing else in this layout changes, and no project is added.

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
| PostgreSQL | Version 18 from a `pgvector/pgvector` image tag, pinned by digest in step 6 after an extension check (`vector`, `pg_trgm`, `btree_gist`); version 17 if that check fails. **Revised scope (D-099, 2026-10-25):** the application database of the initial public deployment does not require pgvector, so `vector` is no longer a required part of the check. Whether step 6 keeps a `pgvector/pgvector` image or uses an image without pgvector is open (OQ-54). PostgreSQL 18 stays the baseline major version | D-083, D-098, D-099 |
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
- **Errors:** handlers throw `NotFoundException` (404) or `DomainRuleException` (422). The Api maps them to Problem Details. The Mediator never catches. Domain types throw their own `DomainInvariantException` (step 3), which the Api also maps to 422 (§12.1).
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
| `postgres` | `pgvector/pgvector` (§4; baseline, image open in OQ-54), pinned by digest | Named volume `pgdata`; health check `pg_isready`; port not published (only via `docker-compose.dev.yml`, `127.0.0.1:5432`) |
| `api` | Backend image from `backend/Dockerfile` (build context: repository root; publishes Api with Web's static files) | `depends_on: postgres (service_healthy)`; `127.0.0.1:8080:8080`; `ConnectionStrings__Main=Host=postgres;Database=religiontexts;Username=religiontexts;Password=${POSTGRES_PASSWORD}` |
| `migrate` | Same backend image, `command: ["migrate"]`, Compose profile `tools` | Run explicitly: `docker compose run --rm migrate` |

- **D-098 (2026-10-25):** `postgres` holds the one PostgreSQL database dedicated to ReligionTexts. It is not shared with AI Collaboration Bridge. It runs in its own container, never inside `api`, and keeps its data in the named volume. The database name, role, port bindings and image in this table are the blueprint baseline, not decisions; D-098 does not approve them (OQ-54). The Compose files move under `backend/` (§2), which changes the relative paths of this section (§12.1).
- `POSTGRES_PASSWORD` comes from the gitignored `.env`; `.env.example` documents it. The slice uses one database role; separate DDL and DML roles follow with OQ-50.
- No source-file volume, worker, web container or AI runtime in the slice (D-093).
- **First run:** `docker compose build` → `docker compose up -d postgres` → `docker compose run --rm migrate` → `docker compose run --rm api seed-demo` → `docker compose up -d api` → open `http://127.0.0.1:8080`.

> **As built (step 6, 2026-10-26):** the files are under `backend/`; the PostgreSQL image is the official `postgres:18`, pinned by digest (OQ-54 annotated, not closed); a third service, `cli`, runs the local `acquire`, `import` and `rights` verbs and mounts the gitignored `data/source-files/` folder. There is no `seed-demo` verb. The commands, volumes and URL are in [§14.6](#146-docker-commands-and-locations) and [DOCKER_DEPLOYMENT §12](DOCKER_DEPLOYMENT.md).

## 10. The vertical slice in detail

> *Superseded in part by OD-RT (2026-10-26):* the use cases, the `seed-demo` verb, the demonstration flag and banner, and the demonstration data below were not built. The domain subset was extended for sources, rights, import runs and translations. See [§14](#14-real-text-slice-od-rt-d-102-d-103). The text below is kept as the original baseline.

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

> *Superseded by OD-RT (2026-10-26):* the slice now has one acquisition and import path, for one owner-authorized dataset, and the rights policy (R-35) is enforced instead of the demonstration-only filter. The guardrails that replace this section are in [§14.2](#142-rights-and-provenance).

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
| 6 | `backend/Dockerfile`, `docker-compose.yml`, `docker-compose.dev.yml`, `.env.example` (all under `backend/`, D-098); pin the PostgreSQL image after the extension check (OQ-54) | The first-run sequence in §9 works |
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

**Step 3 (2026-10-25): done.** `ReligionTexts.Domain` holds the domain subset of §10 with its local invariants. The solution builds with 0 warnings and 0 errors; Domain has no project or package references. The invariants were reviewed statically, without unit tests (D-019). A build does not prove them at run time: the step 5 commands (`seed-demo`) and the step 8 smoke checks exercise them first.

- **Types** (folders as in §2):
  - `Common`: `LanguageTag`, `LocalizedText` with `LocalizedTextOrigin`, `DomainInvariantException`, and an internal `Guard` for the shared checks;
  - `Sources`: `Dataset` with `DatasetKind` (*demonstration*, *source*); `DatasetVersion` with `DatasetVersionAnchorKind`, an entity of the `Dataset` aggregate, created by `Dataset.AddVersion`;
  - `Library`: `Work`;
  - `Corpus`: `Publication` with `PublicationKind`, `TextVersion` with `TextVersionKind`, `TextVersionRevision` with `TextVersionRevisionStatus`, `Division`, `Segment`.
- **Fields resolved from §10:** a division has its revision, an ordinal from 1 (the reader's `division` parameter) and an optional label. It has no key, because §8 constrains no division key, and no level, parent, path or segment range, because the slice has one level. A segment has its revision, division, sequence, key, optional label and text. Work titles have no roles (primary, alternate). `DatasetVersion.RecordedAt` is when the version was recorded.
- **Only the implemented paths exist:**
  - `TextVersionKind` has only *edition*, created by `TextVersion.CreateEdition`. `PublicationKind` has the four edition kinds. Transcriptions, translations, transcription sets and translation editions wait for their rules: a witness, a translation basis (I-05).
  - `TextVersionRevisionStatus` has *importing*, *validated* and *published*. *Superseded* and *rejected* wait for re-imports and validation failures.
  - `LocalizedTextOrigin` has *source-provided* and *editorial*. *Machine-translated* is left out while OQ-16 is open.
  - Enum members start at 1, so an unset value is undefined and rejected.
- **Identity:** the factories assign UUIDv7 keys (`Guid.CreateVersion7()`) to the five aggregate roots and to `DatasetVersion`. `DatasetVersion` is a low-volume entity, and another aggregate refers to it, so it does not get a `bigint` (PERSISTENCE_DESIGN §5). `Division.Id` and `Segment.Id` are `long` and stay 0 until the database assigns them (step 4). Aggregates refer to each other by ID. The one navigation is `Segment.Division`, so a new segment can refer to a new division before either row has a key.
- **Encapsulation:** every entity has private setters and a private parameterless constructor, without attributes (§8), and is created by a factory method. Collections are exposed read-only (`Work.Titles`, `Dataset.Versions`). `Division` and `Segment` have no methods that change them.
- **Enforced locally** (`DomainInvariantException`; a null argument throws `ArgumentNullException`):
  - Keys must not be empty and must not contain whitespace or control characters. They are kept as given, compared ordinally and cannot be changed. No other key format is imposed, because the R-27 formats are illustrative.
  - Titles and anchor values are required and must not be blank. Labels are absent or not blank. All of them are kept exactly as given. Segment text is kept exactly as given and may be empty: no trimming, normalization, case or whitespace changes (I-08).
  - A work has at least one title. Enum values must be defined. Ordinals and sequence numbers start at 1. Timestamps are required and stored in UTC.
  - **Lifecycle:** `TextVersionRevision.Create` (*importing*) → `MarkValidated()` → `TextVersion.Publish(revision, publishedAt)`. `Publish` checks that the revision belongs to the text version and is *validated*, and that the text version has no current revision yet; superseding is not implemented. It then sets the revision's status and `PublishedAt` and the text version's `CurrentRevisionId` together. The revision's own publish method is internal, so no other path publishes, and no public setter assigns the current revision.
  - Divisions and segments can be created only while their revision is *importing*. A segment's division must belong to the same revision.
- **`LanguageTag`** checks syntax only: RFC 5646 well-formedness and at most 64 characters. It does not check the IANA registry and does not use `CultureInfo`. It stores the RFC-recommended letter case (`lzh-Hant`) and compares case-insensitively, so distinct tags (`uk`/`ru`, `el`/`grc`) stay distinct. Static review of the grammar shows that the DOMAIN_MODEL §5.1 examples (`en`, `uk`, `ru`, `grc`, `cop`, `pli`, `lzh-Hant`, `sa-Deva`, `pgd-Khar`) are accepted.
- **Not guaranteed by the domain types:** an isolated object cannot check other rows.
  - **Step 4, database:** unique keys; foreign keys that exist; at most one *published* revision per text version (partial unique index, §8), which also makes concurrent publication safe; unique `(revision_id, seq)` and `(revision_id, segment_key)`; the `bigint` keys.
  - **Step 5, `PublishRevision` in one transaction, before `MarkValidated()`:** unique segment keys; a contiguous sequence; unique division ordinals; consistent division membership across rows, for example that each division's segments form one sequence range. Text that PostgreSQL cannot store (U+0000, PERSISTENCE_DESIGN §10) is rejected before saving.
  - **Rights:** no rights policy exists, so I-06 (storage verdicts) is not enforced. A dataset of kind *source* authorizes nothing. As §11 requires, the step 5 reader queries serve only demonstration datasets. Choosing a title for the UI language and the fallback (L10N-09) are query concerns.

**Carried forward:**

- **Step 3 → step 5:** map `DomainInvariantException` explicitly to HTTP 422 Problem Details, next to `DomainRuleException`. Do not map `ArgumentException`, `ArgumentNullException` or `InvalidOperationException` to 422: from the domain they signal programming errors. Domain does not use the Application exception types.
- **Step 4:**
  - map `Division.Id` and `Segment.Id` as `bigint` identity columns generated on insert. EF Core treats 0 as unset, and is expected to fill `Segment.DivisionId` from `Segment.Division` in the same `SaveChanges`; verify both;
  - map `LanguageTag`, for example with a value converter that reads through `LanguageTag.Parse`. Map `Work.Titles` (`work_title`) and `Dataset.Versions` through their backing fields `_titles` and `_versions`. `Segment.Sequence` is the `seq` column of §8;
  - the foreign keys `text_version.current_revision_id` and `text_version_revision.text_version_id` form a cycle. The slice saves a text version before its revisions; check that EF Core orders the inserts and the update;
  - candidate check constraints: enum values stored as text (PERSISTENCE_DESIGN §2), and `published_at` set exactly when the status is *published*;
  - title order is not stored. If the reader query needs a deterministic choice among several titles in one language, map an ordinal.
- **Step 5, owner decision for `seed-demo`:** none of the four edition kinds describes the project-authored demonstration edition. Either add a demonstration publication kind, or use an existing kind and rely on the dataset's demonstration flag. Step 3 adds neither.

- **Step 5:** once `Application/Contracts` is linked into Web, the Api will see each contract type in two assemblies, Application and Web. That causes CS0433 if Api code names a contract type. A candidate fix is an `Aliases` attribute on the Api → Web reference; check it when contracts are introduced. `AddDbContextCheck` (§7) also needs the `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` package, which §3 does not list.
- **Step 6:** the template's `UseHttpsRedirection` logs "Failed to determine the https port" under the HTTP profile. Decide on it together with the HTTP-only Compose binding (§9).
- **Step 6, deployment files under `backend/` (D-098, D-099, recorded 2026-10-25):** apply these path changes when the files are created. They are follow-ups, not decisions on the final layout:
  - place `docker-compose.yml`, `docker-compose.dev.yml` and `.env.example` under `backend/` instead of the repository root (§2), and settle their exact names;
  - adjust the `api` build context and Dockerfile path. The image is built from `backend/` and `frontend/` (Api serves Web's static files, §5), so the context must still reach both folders;
  - Compose reads `.env` from its project directory, which is the folder of the Compose file by default. Decide where the gitignored `.env` and `secrets/` live, and confirm they stay ignored. `.env`, `.env.*` and `secrets/` match at any depth in `.gitignore`; `/backups/`, `/data/` and `/volumes/` match only at the root;
  - update the commands in §9 (first run), §8 (`docker compose run --rm migrate`), §13, DOCKER_DEPLOYMENT §6 and §9, and the README files to the new location (for example, run from `backend/` or pass `-f`);
  - `scripts/smoke.ps1` (step 8) calls Compose and must use the same location;
  - choose the PostgreSQL image (OQ-54) and run the extension check for `pg_trgm` and `btree_gist`. `vector` is no longer required (D-099).

**Steps 4–8 (2026-10-26, Bridge run 20261026-001): done, on the real-text scope of OD-RT (§14).** The "done when" column of §12 for steps 5, 7 and 8 refers to the demonstration data; its real-text equivalents are §14.7. Implementation notes:

- **Step 4, persistence:** one `AppDbContext` (`public` schema, snake_case names through `EFCore.NamingConventions`, `text` as the default string type), configurations per area, `AddInfrastructure`, and the reviewed migration `20261026092328_InitialSlice`.
  - **Tables (15, not the nine of §12):** `dataset`, `dataset_version`, `source_file`, `rights_evaluation`, `usage_decision`, `usage_authorization`, `usage_verdict`, `work`, `work_title`, `publication`, `text_version`, `text_version_revision`, `division`, `segment`, `import_run`. The sources, rights and import-run tables come from OD-RT. Enum values are stored as snake_case text with check constraints.
  - **Database guarantees added as raw SQL in the migration**, with matching drops in `Down`:
    - composite foreign keys keep the current revision inside its own text version and every segment inside a division of its own revision;
    - a deferred constraint trigger requires the current revision to be *published* and its dataset to have an allowed *local storage* verdict;
    - triggers allow division and segment writes only while their revision is *importing*, and forbid updating or deleting a *published* revision.
  - **Partial unique indexes:** one *published* and one in-progress revision per text version, one running import per profile, one current rights evaluation per dataset, one approved authorization per dataset, evaluation and use.
  - **Carried-forward checks, verified by the real import:** `bigint` identity keys, `Segment.DivisionId` filled from the navigation in the same `SaveChanges`, the backing fields, the `LanguageTag` converter, and the insert and update order of the `text_version` ↔ revision cycle.
  - **Design-time factory:** points at `127.0.0.1:1`, so `dotnet ef` cannot reach a real server by accident. Before that change, one `dotnet ef migrations remove` tried `localhost:5432`, which belongs to an unrelated container; it failed authentication and changed nothing.
  - **Domain additions for OD-RT:** `TextVersionKind.Translation`, `PublicationKind.TranslationEdition` with a required `TranslationBasis` (only *unknown* is implemented), `SourceFile`, `RightsEvaluation`, `UsageDecision`, `UsageAuthorization`, `UsageVerdict`, `UsagePolicy` (R-35) and `ImportRun`.
- **Step 5, use cases and API:**
  - **Requests (custom Mediator):**
    - queries `GetTextVersions`, `GetTextVersion` (details, provenance, verdicts, translation basis, divisions) and `GetReaderPage` (keyset paging, size 1–100, default 50);
    - commands `AcquireSourcePackage`, `ImportTextVersion` and `RevokeUsageAuthorization`.
  - **HTTP errors (Problem Details):**
    - 400 for invalid input;
    - 404 for unknown or unreadable text versions and divisions, and for unmatched `/api/*` paths;
    - 422 for `DomainRuleException` and `DomainInvariantException`;
    - nothing else is mapped.
  - **Health and OpenAPI:** OpenAPI at `/openapi/v1.json`. `/health/live` and `/health/ready` (database reachable, no pending migrations; it uses `to_regclass`, because Npgsql's history repository always reports the table as existing). `AddDbContextCheck` and its extra package were not needed.
  - **Local CLI verbs** (Api `Tools/`, never over HTTP): `migrate`, `acquire`, `import`, `rights revoke`, `probe` and `help`. They print JSON and exit 0 on success, 1 on refusal or failure, 2 on wrong usage.
  - **CS0433:** solved with `Aliases="web"` on the Api → Web reference.
- **Step 6, Docker:** see §14.6.
  - `UseHttpsRedirection` was removed: HTTP only, bound to `127.0.0.1`.
  - The image runs as the non-root `$APP_UID` user, with a `probe` health check.
  - The connection string sets `GssEncryptionMode=Disable`: the server offers no GSS encryption, and the runtime image has no Kerberos library.
- **Step 7, Web:** Blazor WebAssembly is hosted by the Api through `MapStaticAssets()` and `MapFallbackToFile("index.html")`.
  - `UseBlazorFrameworkFiles()` is not used: in .NET 10 its separate `_framework` branch made `blazor.webassembly.js` fail with 500 next to the static-asset endpoints.
  - `index.html` has no build-time placeholders, because the Api serves the raw file.
  - The rest is described in §14.5.
- **Step 8, verification:** `scripts/smoke.ps1` and real-browser checks (§14.7).

**Carried-forward items, resolved:**
- `DomainInvariantException` → 422: done.
- `seed-demo` owner decision: moot. OD-RT replaced the demonstration data, and no demonstration publication kind was added.
- CS0433: `Aliases`.
- `UseHttpsRedirection`: removed.
- Step 6 paths: all deployment files are under `backend/`.
- The PostgreSQL image: `postgres:18`, pinned by digest, as the OD-RT prompt (§5) specified. OQ-54 is annotated, not closed.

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

> **Status on 2026-10-26 (OD-RT):**
> - **Passed:** 1, 2, 3, 7 and 8.
> - **Replaced by their real-text equivalents in §14.7:** 4, 5, 6 and 9. Criterion 4 became the idempotent import; 5 and 6 have no demonstration flag or banner; 9 is superseded by D-102.
> - **Criterion 10, as done:**
>   - `scripts/smoke.ps1` automates the health, readiness, app-shell, API, coverage, fidelity and repeat-import checks.
>   - The fresh-database migration, restart persistence, failure, lock, tamper, constraint and rights checks were run as recorded command sequences.
>   - The browser checks (6, 7 and the Reader) were run by a throwaway script outside the repository that drove the installed Chrome. That is verification, not committed UI test automation (D-020, M15).

## 14. Real-text slice (OD-RT, D-102, D-103)

Built in Bridge run 20261026-001 (2026-10-26). D-102 and D-103 hold the owner decision. Everything else in this section is an implementation choice made within it, not an approved decision.

### 14.1 Source, model and text

- **Dataset `ebible-russyn`:**
  - title "eBible.org russyn: Синодальный перевод (USFX package)", distributor eBible.org;
  - package `russyn_usfx.zip` from `https://ebible.org/Scriptures/russyn_usfx.zip`: 1,733,575 bytes, SHA-256 `32b2f25461bba5d45ac333bc4140009d762f1a04191e1ed3eb5de5a1a463baa6`;
  - version anchor `Last-Modified: Tue, 20 Oct 2026 23:49:49 GMT`, recorded by the `acquire` command at 2026-10-26 09:27 UTC.
- **Curated record:** [`backend/ReligionTexts.Api/Curation/ebible-russyn.json`](../../backend/ReligionTexts.Api/Curation/ebible-russyn.json) holds the source, the rights evaluation, the two owner authorizations and the import profile `ebible-russyn-john`.
- **Model:**
  - Work `john`. Titles: ru "Евангелие от Иоанна", as in the source; en "Gospel of John" and uk "Євангеліє від Івана", stored with origin *editorial*.
  - Publication `ebible-russyn` "Синодальный перевод", kind *translation edition*.
  - Translation basis *unknown*, with the evidence "Not stated by the source: the eBible copyright page, catalogue entry and package metadata (rechecked 2026-10-26) name no source text or edition. No basis is inferred."
  - Text version `synodal-john`: kind *translation*, language `ru`.
  - Content: 21 divisions (chapters) and 879 segments (verses). Segment keys are `John.{chapter}.{verse}`; source locators are `JHN.{chapter}.{verse}`.
- **Text fidelity:**
  - A verse is the exact character data between `<v …/>` and `<ve/>` in the USFX file, trailing newline included. There is no trimming or normalization: for example, John 6:65 begins with a space in the source and in the database.
  - The import's content digest (`rt-content-v1`, SHA-256 over length-prefixed fields) is `5d684d72c1d06b382132de8b23c70772459a72219d2dc6f43f08e49bde285bad`. A clean-database import reproduced it.

### 14.2 Rights and provenance

- **Rights evaluation:**
  - Made on 2026-10-26 by Claude Code, as a recheck of LICENSING_ASSESSMENT C7. It is a curator's assessment, not an owner decision.
  - Classification *verified suitable*; terms quoted exactly as "Public Domain".
  - All nine usage assessments are *allowed* by those terms.
  - The notes record the catalogue's `Certified=False`, the package metadata's script "Latin" for a Cyrillic text, an empty `dateCompleted`, and robots.txt.
- **Owner authorizations (D-103), the only ones:** *local storage* and *private reading*, both decided at 2026-10-26T08:52:20Z, the time the Bridge task was claimed. The verdicts are therefore two *allowed* and seven *denied* ("No owner authorization is recorded for this use").
- **Enforcement:**
  - **Acquisition:** requires the *local storage* verdict, and re-reads the terms page, which must still contain "Public Domain".
  - **Publication:** re-checks *local storage* in the handler, and the deferred database trigger checks it again.
  - **Anonymous reads:** require a *published* current revision and an allowed *private reading* verdict. A missing verdict denies.
  - **Revocation:** `rights revoke` removes the text from the API and the UI.
  - There is no global allow-all flag.
- **Evidence (gitignored):**
  - `data/sources/ebible-russyn/evidence/`: the copyright page, response headers, retrieval times, robots.txt, the eBible catalogue (`translations.csv`) and the package hash.
  - `data/sources/ebible-russyn/russyn_usfx.zip`: a byte-identical copy fetched for inspection before the `acquire` command existed. The package was therefore downloaded twice in this run.

### 14.3 Import

- **`acquire ebible-russyn`:**
  - Registers the dataset and records the curated evaluation and the two authorizations once. A later mismatch with the stored record is refused, never re-approved.
  - Checks the *local storage* verdict and re-reads the terms.
  - Downloads over HTTPS (at most 200 MB, hashed while written) into the content-addressed, read-only store `data/source-files/sha256/<2>/<sha256>.zip`.
  - The same bytes give `AlreadyAcquired`. Different bytes for a recorded version are refused.
- **`import ebible-russyn-john`:**
  1. Takes a PostgreSQL advisory lock per profile.
  2. Settles earlier runs of the profile from the stored state (corrected in task 002):
     - A *running* run is marked *abandoned* only after checking that no revision of it was published. The message says what was checked.
     - A run whose revision is published but that is not recorded *succeeded* is reconciled to *succeeded*. Such runs could exist before task 002: *running*, *failed*, or *abandoned* with the false message "nothing of this run was stored". The run takes its revision, the stored counts and the publication time, and its earlier status and message are kept in the new message.
  3. Verifies the stored file's SHA-256 and size.
  4. Parses with adapter `ebible-usfx` 1, using a safe `XmlReader`: DTDs prohibited, no resolver. Only the expected USFX structure is accepted; anything else is reported as a finding.
  5. Validates the title, contiguous numbering, locators, non-empty verses and the absence of U+0000.
  6. Writes the work, publication, text version, revision, divisions and segments, and publishes them in **one transaction, together with the run's *succeeded* status, revision link and counts** (task 002). The `import_run` row is first committed, in its own transaction, as *running*.
  - **After an error, the stored run decides the outcome, not the error:**
    - If it is still *running*, the transaction rolled back, and the run is marked *failed* with the reason.
    - If it is *succeeded*, the commit reached the database although its response did not, and the import is reported as succeeded with a note.
    - If the run cannot be read back, the CLI says so. The run stays *running*, and step 2 of the next import settles it.
  - **Status guard:** the run's status is an EF Core concurrency token, so every status update is `… WHERE id = @id AND status = @read_status`. A failure recorded while the commit is still in flight waits for that transaction's row lock and then matches no row. No schema change; `has-pending-model-changes` reports none.
  - **Repeat imports:** the same dataset version, adapter version and configuration give *unchanged*. Different input for a text version that is already published is refused, because superseding is not implemented.

### 14.4 API (read-only)

- `GET /api/text-versions?lang=en|uk|ru`: the readable text versions.
- `GET /api/text-versions/{key}?lang=`: details, provenance, verdicts, translation basis and divisions.
- `GET /api/text-versions/{key}/reader?division=&after=&size=&lang=`: one page of a division, keyset-paged by sequence.
- Errors as in §12.1, step 5. There are no write endpoints.

### 14.5 Web

*Navigation note (2026-11-06):* this is the Web part as built and corrected on 2026-10-26. The interface has changed since; for example, the Library page is now at `/library`. [frontend/README](../../frontend/README.md) describes it as built now.

- **Pages:**
  - **Library (`/`):** one card per readable text version. Each card shows:
    - the work title, with the marker "Editorial title, not from the source" when its origin is *editorial* (task 002);
    - the publication title (`lang="ru"`), a language badge and the kind;
    - chapter and verse counts with CLDR plural forms;
    - the source and its terms.
  - **Reader (`/read/{key}/{chapter}?page=n`):**
    - the work title, with the same editorial marker;
    - a chapter selector and previous and next buttons;
    - pagination at 30 verses per page;
    - verses in a `lang="ru" dir="ltr"` container with their source verse numbers;
    - a one-sentence local-profile notice, "This local copy is set up for private reading." (task 002). It states no prohibition, because the source's terms are "Public Domain" and only this copy's authorizations are limited.
  - **"About this text" panel (task 002):**
    - the work title and its origin: editorial and "not taken from the source", or "as given in the source";
    - the source, distributor and *source terms, as published*;
    - the rights evaluation;
    - the uses *authorized in this copy* and *not authorized in this copy*, with a note that these authorizations belong to this local copy, separate from the source's terms, and that "not authorized" means a use is not enabled here, not that the source forbids it;
    - the translation basis and evidence;
    - the file, hash and anchor;
    - the adapter, revision, digest and publication time.
  - The footer says texts are shown "only for the uses authorized in this copy".
  - **States:** loading, empty, error with retry and technical details, and not found for an unknown text, chapter, page or route.
- **Localization:**
  - 115 keys in five resx sets (shell, library, reader, states, shared) in en, uk and ru, after task 002 added five.
  - Native language names appear only in the neutral file.
  - The culture is stored in `localStorage` (`rt.ui-culture`) and applied before start. On first visit the browser language is used when supported.
  - Switching the language reloads the same URL.
- **Theme:** one MudBlazor theme with the D-010 light palette and the UI_UX_GUIDELINES dark palette. The choice is stored in `rt.theme`. System fonts only.
- **Not built:** no demonstration banner and no controls for unimplemented features.

### 14.6 Docker, commands and locations

*Navigation note (2026-11-06):* these are the commands as of 2026-10-26. [backend/README](../../backend/README.md#commands) keeps the commands to use.

- **URL:** <http://127.0.0.1:8080> (the API and the reader).
- **Compose:**
  - project `religiontexts`, file `backend/docker-compose.yml`, image `religiontexts-api:local`;
  - `postgres`: `postgres:18` pinned by digest (PostgreSQL 18.6). Named volume `religiontexts_pgdata`; no host port (the optional `docker-compose.dev.yml` publishes `127.0.0.1:55432`). `pg_trgm` 1.6 and `btree_gist` 1.8 are available and not installed; `vector` is absent.
  - `api`: `127.0.0.1:${API_PORT:-8080}`.
  - `migrate` and `cli`: profile `tools`. `cli` mounts `data/source-files/` and is the only service that does.
- **Secrets:** `backend/.env` (gitignored): `POSTGRES_PASSWORD`, optionally `API_PORT`. The template is `backend/.env.example`.
- **Commands** (run in `backend/`):

| Purpose | Command |
|---|---|
| Start, or recreate after a build | `docker compose up -d` |
| Stop (containers stay) | `docker compose stop` |
| Stop and remove containers (the volume stays) | `docker compose down` — **never** `down -v` |
| Build the image | `docker compose build api` |
| Apply migrations | `docker compose --profile tools run --rm migrate` |
| Acquire the package | `docker compose --profile tools run --rm cli acquire ebible-russyn` |
| Import John (repeatable) | `docker compose --profile tools run --rm cli import ebible-russyn-john` |
| Revoke a use | `docker compose --profile tools run --rm cli rights revoke ebible-russyn PrivateReading --reason "…"` |
| Smoke checks (repository root) | `./scripts/smoke.ps1` (add `-Import` for the repeat import) |

### 14.7 Verification on 2026-10-26 (observed)

- **Build:**
  - `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors.
  - Exactly five production projects and no test projects.
  - Domain has no project or package references.
  - Npgsql appears only in Infrastructure; MediatR nowhere.
- **Fresh database** (disposable Compose project `religiontexts-verify`, removed afterwards):
  - Readiness returned 503 with "1 migration(s) pending", and the API did not migrate.
  - `migrate` applied `InitialSlice` (16 tables, including the history table); a second run reported nothing pending; readiness returned 200.
  - The acquisition and rights rows were copied from the main database, to avoid downloading again. `acquire` itself had run once on the then-empty main database.
- **Failure handling** (disposable project):
  - A byte flipped in the stored package: the import was refused (hash mismatch), and nothing was written.
  - A trigger injected to fail at verse 500: the run ended *failed*; no revision, division, segment, text version, publication or work remained; the catalogue was empty and the reader returned 404.
  - After the trigger was removed, the import *succeeded* with the same digest, and a repeat gave *unchanged*.
  - With the advisory lock held by another session, the import was refused ("Another import … is running") and no run stayed *running*.
- **Constraints** (disposable project), with the content fingerprint unchanged afterwards:
  - Direct SQL updates and deletes of published verses, chapters and the published revision were rejected.
  - Pointing the text version at an *importing* revision was rejected at commit.
  - Removing the *local storage* verdict was rejected at commit.
- **Rights** (disposable project):
  - With the *private reading* verdict row removed, the catalogue was empty and details and reader returned 404. Restoring the row restored access.
  - `rights revoke ebible-russyn PrivateReading` gave the same result, in the API and in Chrome: an empty library and "not available" on a direct link. *Local storage* stayed allowed, and a repeat import stayed *unchanged*.
  - A second revocation was refused.
- **Main stack:**
  - `scripts/smoke.ps1 -Import` passed 29 of 29 checks before the three web checks were added (32 with them, as rerun in task 002):
    - health, readiness and the web shell;
    - the catalogue, rights exposure and translation basis;
    - seven error responses;
    - the package hash and size;
    - full coverage: 21 chapters, 879 verses, labels and per-chapter counts;
    - all 879 verse texts identical, character for character, to an independent XML DOM extraction from the stored package;
    - the repeat import *unchanged* with the same revision.
  - The data survived `docker compose down` and `up`: the same volume, 879 verses.
- **Browser:** 44 of 44 checks, with headless Chrome 155 driven by playwright-core 1.56.1 from outside the repository:
  - Home, the Read button, pages 1 and 2 of chapter 1;
  - next chapter, the chapter selector, and the last-chapter limit;
  - a direct link to chapter 6, page 3, and a refresh;
  - en → uk → ru with the URL, the culture in `localStorage` and the Russian text kept;
  - the "About this text" panel;
  - the dark theme kept after a reload;
  - plural forms;
  - unknown text, chapter, page and route;
  - an unreachable API with Retry (simulated by aborting requests) and an empty library (simulated response);
  - the skip link;
  - 390 px mobile width with no horizontal overflow.
  - No unexpected JavaScript errors.
  - Screenshots and logs are in `data/verification/20261026-001/` (gitignored).
  - **Missing evidence files:** the task 001 smoke result files there (`smoke-main-8080.txt`, `smoke-isolated-18080.txt`) are empty. Those results were observed in the session output only. The task 002 smoke outputs are saved.

### 14.7a Task 002 corrections, verified on 2026-10-26 (observed)

ChatGPT's review of task 001 asked for three corrections; task 002 made them. The evidence is in `data/verification/20261026-001/task-002/` (gitignored).

Every database check below ran in disposable Compose projects `religiontexts-t2v1` … `t2v8`, each with its own volume. They were seeded with the source and rights rows of the main database (pg_dump), so nothing was downloaded. All were removed afterwards, each volume after a check of its project label. Test triggers were named `t2_*` and dropped after use.

- **The defect, reproduced with the task 001 image (`f4a5e60f`):**
  - **V1 and V3:** a trigger rejected every update of a *running* run. The import published 21 chapters and 879 verses, and the run stayed *running*.
  - **V2:** a trigger rejected the transition to *succeeded*. The run was *failed* while the text was published and readable through the API (catalogue 21/879, reader 200).
  - **V3:** a later import by the old code marked the run *abandoned* with "nothing of this run was stored", although its revision was published.
- **Historical states, settled by the corrected image (`83eb9648`):**
  - V1 (*running*), V2 (*failed*) and V3 (*abandoned*) each became *succeeded*: linked to the published revision, counts 21/879, finish time equal to the publication time, and the earlier status and message kept.
  - The import then gave *unchanged*.
- **Process killed mid-transaction (V4):**
  - A trigger delayed the insert of verse 500, and the CLI container was killed during the delay.
  - Result: the run *running*; no revision, division, segment, text version, work or publication.
  - The next import marked it *abandoned* with "Checked: no revision of this run is stored, so nothing of it was published".
- **Injected failure at success-state persistence:** a trigger rejected the transition to *succeeded*. It ran in V4 on `83eb9648`, V6 on `4b2d0d57`, V7 on `84970115`, and V8 on the deployed image `57824896`. In each:
  - exit 1, the run *failed* with the trigger's message;
  - no revision, division, segment, text version, work or publication;
  - (V4) catalogue `[]`, details 404, reader 404.
  - After the trigger was removed, the retry *succeeded* (21/879, digest `5d684d72…285bad`). The run was linked to the current revision, its counts equalled the stored rows, and its finish time equalled the publication time. A repeat gave *unchanged*.
- **The SQL actually issued:**
  - EF's command log (V4, V6) shows the success update in the same batch as the text-version and revision updates, with `WHERE id = @p6 AND status = @p7`.
  - PostgreSQL's statement log (V7) shows the failure update after the rollback, with parameters `status = 'failed'` and `$5 = 'running'`.
  - The CLI's EF log did not show the failure path's two statements. The database state and the server log show they ran; the cause was not determined.
- **Commit uncertainty, through the app (V5):**
  - A temporary trigger made only the publication transaction wait at `COMMIT` for a synchronous standby that does not exist. Meanwhile, other sessions saw the run *running*, no content, and an empty catalogue.
  - `pg_terminate_backend` ended the wait. PostgreSQL logged "The transaction has already committed locally", and the client received `NpgsqlException: Exception while reading from stream`.
  - The import read the run back as *succeeded*, reported `Succeeded` with a note, and exited 0. The run was not marked *failed*. Catalogue 21/879; a repeat gave *unchanged*.
  - The test configuration (`synchronous_standby_names`, the database's `synchronous_commit`, the trigger) was reset.
- **Status guard at SQL level (V5):**
  - A dummy run (profile `t2-guard-demo`, deleted afterwards) was set to *succeeded* in a transaction whose `COMMIT` waited in SyncRep.
  - The failure update in EF's statement shape (`… WHERE id = … AND status = 'running'`) waited on `Lock/transactionid`.
  - After the first transaction's commit completed, the update changed 0 rows, and the status stayed *succeeded*. EF turns 0 rows into `DbUpdateConcurrencyException`, which the handler answers by reading the run again. That last step was not forced through the app.
- **Main stack, after deploying image `57824896`:**
  - `scripts/smoke.ps1 -Import` passed 32 of 32, including all 879 verse texts identical to the source and a repeat import *unchanged* with revision `01a17789-6188-…`.
  - The main database's runs: one *succeeded*, linked to the published revision with 21/879, and four *unchanged*. Nothing needed settling.
- **Browser (Chrome 155, headless):**
  - The task 002 check passed 103 of 103, in en, uk and ru at 1280 px and 390 px:
    - the notice text and that it states no prohibition;
    - the editorial marker directly under the title in en and uk, and no marker for the source-provided ru title;
    - the About panel's work-title row, source terms "Public Domain", authorized and not-authorized uses, and the separating note;
    - the footer;
    - no horizontal overflow;
    - no JavaScript errors.
  - The task 001 check passed 44 of 44.
  - On mobile the notice is 42–66 px high (one or two lines).

### 14.8 Limitations and unverified behaviour

- Superseding a published revision is not implemented; new bytes or a new version are refused. There is one adapter and one book, and no M08 job table or worker.
- The database itself does not require that a published revision's run is *succeeded*; the import handler guarantees it. A deferred constraint would enforce it, but would need a migration and was not added.
- `migrate` on an empty database logs one EF Core "Failed executing DbCommand" for the history-table probe. Npgsql catches it by design; the migration succeeds.
- **Library heading focus outline:** after the first load, the "Library" heading shows a focus outline. Task 001's `h1:focus` rule removes it on the reader. This predates task 002 and was not changed.
- **Not checked:**
  - browsers other than Chrome, screen readers, and measured colour contrast;
  - HTTPS (the app is bound to the loopback interface only);
  - multiple users.
- The rights evaluation is Claude Code's recheck; only the two authorizations are owner decisions.
