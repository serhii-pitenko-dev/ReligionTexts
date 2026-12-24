# Solution Structure, Onion Architecture, CQRS and Mediator — ReligionTexts (M03)

**Status:** revised after the owner decision "Simplify the Monolith" (D-085–D-093); §2 and §10 noted for D-099–D-100 (2026-10-25) · **Date:** 2026-10-23
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [PROVENANCE_AND_RIGHTS](PROVENANCE_AND_RIGHTS.md) · [TECHNICAL_CONSTRAINTS §3](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx).

**ReligionTexts is a straightforward .NET modular monolith, not a microservice-style system packaged inside a monolith** (D-085). The first M03 design (separate projects per module, contracts via the Mediator only, published SQL views, schema per module) is superseded; §13 lists what changed.

## 1. Approved constraints

A summary only: each row is a short reminder, and the linked record is canonical, with its full wording, qualifications and rationale ([ARCHITECTURE_DECISIONS](ARCHITECTURE_DECISIONS.md) for architectural decisions, [DECISIONS](../DECISIONS.md) for the others). The sections below explain how this design applies them.

| Constraint | Decision |
|---|---|
| Modular monolith, Onion Architecture, CQRS, DI; no circular module dependencies; no microservices, distributed transactions or databases per module | [A] [D-006](ARCHITECTURE_DECISIONS.md#d-006), [D-077](ARCHITECTURE_DECISIONS.md#d-077) |
| **Exactly five production projects:** Domain, Application, Infrastructure, Api, Web. A sixth needs explicit owner approval and a demonstrated need | [A] [D-085](ARCHITECTURE_DECISIONS.md#d-085) |
| Business modules are **logical**: folders and namespaces inside the five projects, encapsulated with C# access modifiers | [A] [D-086](ARCHITECTURE_DECISIONS.md#d-086) |
| Onion dependencies between the projects; no EF Core, PostgreSQL, ASP.NET Core or AI SDK in Domain | [A] [D-078](ARCHITECTURE_DECISIONS.md#d-078), [D-087](ARCHITECTURE_DECISIONS.md#d-087) |
| CQRS with commands, queries, handlers and a lightweight custom Mediator; no MediatR; no repository or interface per entity; optimized SQL and Dapper allowed for complex reads | [A] [D-007](ARCHITECTURE_DECISIONS.md#d-007), [D-079](ARCHITECTURE_DECISIONS.md#d-079), [D-080](ARCHITECTURE_DECISIONS.md#d-080), [D-088](ARCHITECTURE_DECISIONS.md#d-088) |
| Direct application code between modules; the Mediator is not a message bus; read-only SQL joins across modules are allowed; restrictions are enforced by explicit application policies | [A] [D-090](ARCHITECTURE_DECISIONS.md#d-090) |
| Search does not depend on Analysis for lexical search; create features, handlers, tables and jobs only when needed | [A] [D-093](ARCHITECTURE_DECISIONS.md#d-093) |

## 2. The five projects (mandatory for the initial implementation)

### 2.1 Projects and responsibilities [A] D-085

| Project | Contains | Never contains |
|---|---|---|
| `ReligionTexts.Domain` | Entities, value objects, invariants, domain relationships, domain services where needed (`UsagePolicy`, `AttestationResolver`) | EF Core, Npgsql, ASP.NET Core, Blazor, AI SDKs, HTTP clients, file access |
| `ReligionTexts.Application` | Use cases: commands, queries and their handlers; the custom Mediator (`Common/Mediator`); application abstractions where they add value (§5.3); application policies and authorization orchestration | Database providers, PostgreSQL-specific SQL, ASP.NET Core, AI SDKs |
| `ReligionTexts.Infrastructure` | EF Core `AppDbContext`, Fluent API configurations and migrations; PostgreSQL-specific queries; source acquisition and import adapters (TEI, USFX, CSV, MES, HTML, CBETA JSON); file store; background processing; search implementations (M10); AI integrations (M11) | Endpoints, UI |
| `ReligionTexts.Api` | ASP.NET Core host and composition root: endpoints (controllers or Minimal APIs, decided in M04), DI registration, configuration, health checks, OpenAPI; local-only command-line verbs `migrate` and, from M08, `import` (R-13, D-092) | Business rules |
| `ReligionTexts.Web` | Blazor pages, MudBlazor components, presentation logic, `.resx` localization | Domain logic, database access (D-021) |

Separate projects for modules, contracts, the Mediator, migrations, importers, background workers or shared utilities are **not** created (D-085). Integration-test projects, if a risk justifies one (D-050), are not production projects; their handling is **[O] OQ-52**.

### 2.2 Project references and packages

| Project | References | Typical packages |
|---|---|---|
| Domain | — | None beyond the .NET base library |
| Application | Domain | `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Logging.Abstractions`; **`Microsoft.EntityFrameworkCore`** (provider-independent) for `IAppDbContext` (**[R] R-32**; allowed by the owner, OQ-53) |
| Infrastructure | Application, Domain | `Npgsql.EntityFrameworkCore.PostgreSQL`; `Microsoft.Extensions.Hosting.Abstractions` (background worker); `Dapper` only where used; pgvector and AI client packages from M11, for local AI processing (D-100, OQ-55) |
| Api | Application, Infrastructure | ASP.NET Core, OpenAPI, health checks; `Microsoft.EntityFrameworkCore.Design` (migration tooling) |
| Web | No backend project **[R]** (OQ-03) | Blazor, MudBlazor, localization |

The Web-to-API integration (standalone WebAssembly served by the Api or by its own container, DTO sharing) is decided in M04 **without adding projects** (D-087, OQ-02, OQ-03). The M04A choice: Web compiles the API contract records from `Application/Contracts` as linked source files, so the browser bundle never contains Domain or EF Core ([M04_IMPLEMENTATION_BLUEPRINT §5–§6](M04_IMPLEMENTATION_BLUEPRINT.md)).

### 2.3 Folder layout **[R] R-31** (confirmed in M04)

```
ReligionTexts.sln
backend/                        README.md
  ReligionTexts.Domain/
    Common/                     LanguageTag, HistoricalDate, DateClaim, Citation, LocusRange, …
    Sources/  Library/  Corpus/  TextualHistory/
  ReligionTexts.Application/
    Common/Mediator/            IRequest, IMediator, dispatcher, registration
    Common/                     IAppDbContext, IFileStore, policy services
    Sources/  Library/  Corpus/  TextualHistory/  Ingestion/        (Search/ from M10)
      <Feature>/                command or query + handler + DTOs together (R-03)
  ReligionTexts.Infrastructure/
    Persistence/                AppDbContext, Configurations/<Area>/, Migrations/
    Queries/                    PostgreSQL-specific read services (when needed)
    Ingestion/Adapters/         one adapter per source family
    Files/  Background/         (Search/ M10, Ai/ M11)
  ReligionTexts.Api/
    Endpoints/<Area>/  Configuration/  Program.cs
frontend/                       README.md
  ReligionTexts.Web/
    Pages/  Components/  Services/  Resources/
```

Folders are created when a feature needs them. Areas do not need the same folders in every project (D-086).

## 3. Logical business areas

### 3.1 Areas [A] D-086 / list [R] R-31

| Area | Responsibility | Main concepts (DOMAIN_MODEL §5) | First needed |
|---|---|---|---|
| **Sources** | Provenance and rights | `Dataset` (versions, files, rights evaluations, usage authorizations), source repositories, bibliographic references, exclusions | M07–M08 |
| **Library** | Catalogue: what exists and what is claimed about it | Traditions, collections, canons, works, persons, witnesses, textual traditions, dating hypotheses, reference schemes, editorial texts | M07 |
| **Corpus** | The texts | Publications, text versions, revisions, divisions, segments, locators, alignments | M07–M08 |
| **Textual History** | Attestation, variants and parallels | Coverage, attestations, apparatus, variation units, textual relations, scholarly hypotheses | M08 |
| **Ingestion** | Import workflow | Import runs, validation findings; adapters live in Infrastructure | M08 |
| **Search** | Lexical search | Derived normalized forms and indexes | M10 |
| **Analysis** | Embeddings and AI results | Embedding configurations, analysis runs, AI relationship results | M11–M12 |
| *Identity* | Accounts, roles, preference sync | — | P2 |
| *Research Assistant* | Question answering | — | P3 |

*Dated note (2026-12-24, M12.1, [D-127](ARCHITECTURE_DECISIONS.md#d-127); in source, not applied):* the **Analysis** area is implemented as the folders `Domain/Processing`, `Domain/Embeddings` and `Domain/Semantics`, one per functional schema, with their configurations in `Infrastructure/Persistence/Configurations/Analysis/`. Its one read path stays the PostgreSQL-specific query service `Infrastructure/SimilarPassages/` behind `ISimilarPassageResults` (§5.3). No new project, no new package.

### 3.2 Which areas use which (guidance, not machinery)

| Area | Uses |
|---|---|
| Sources | — |
| Library | Sources (citations, provenance) |
| Corpus | Library, Sources |
| Textual History | Corpus, Library, Sources |
| Ingestion | Sources, Library, Corpus, Textual History |
| Search | Corpus, Library, Sources. **Not Analysis** (D-093) |
| Analysis | Corpus, Library, Sources; Textual History only if an explanation needs attestation data |

The table keeps domain types free of cycles (for example, Library entities never reference Corpus entities). It is checked in code review. There is no enforcement framework (D-086). Semantic and hybrid query search (SRCH-13, SRCH-14) are *Future*; when they are planned, the API or the search handler combines lexical and Analysis results explicitly.

### 3.3 Encapsulation

- Entities keep their state behind private setters and change it through methods that enforce invariants. EF Core maps private setters and backing fields through Fluent API.
- Namespaces follow the area folders (`ReligionTexts.Domain.Corpus`). `internal` is used where it helps inside one project; `InternalsVisibleTo` is not required.
- Interfaces exist only where there are real alternative implementations or an infrastructure boundary (§5.3), not one per class.

## 4. Communication between areas [A] D-090

- **Use cases call domain types and application services directly.** A Corpus handler may read a `Work` through the DbContext; a Search query may join `segment`, `text_version` and `work` in one SQL statement.
- **The Mediator is the entry point for use cases** (from endpoints, command-line verbs and jobs). It is not used for calls between classes, and a handler does not send other requests.
- **Shared application logic lives in ordinary classes:** for example `UsagePolicyService` (rights verdicts), `DefaultVersionSelector` (D-039 algorithm), `AttestationDerivationService`. They get an interface only when an infrastructure dependency must be hidden.
- **Read-only SQL joins across areas are allowed.** Writes go through the owning aggregate's methods.
- **One business operation may update several areas in one transaction** (for example, publishing a revision and recording its import run). There is one database and one DbContext (D-089).
- **No in-process events or publish/subscribe.** Background work uses the job table when one is needed (§10).
- **Restrictions come from policies**, not from module boundaries: the rights policy decides what may be stored, read, indexed or sent to AI (PROVENANCE_AND_RIGHTS §5–§6).

## 5. CQRS

### 5.1 Commands (examples for the first milestones; not an API contract)

| Area | Command |
|---|---|
| Sources | `RegisterDataset`, `RecordDatasetVersion`, `RecordRightsEvaluation`, `DecideUsageAuthorization` |
| Library | `RegisterWork`, `RegisterCollection`, `RegisterWitness`, `RecordDatingHypothesis`, `RegisterReferenceScheme` |
| Corpus | `RegisterPublication`, `RegisterTextVersion`, `PublishRevision`, `ImportAlignment` |
| Textual History | `RecordWitnessCoverage`, `DeriveAttestations`, `ReviewAttestation`, `RegisterTextualRelation`, `ImportApparatus` |
| Ingestion | `StartImport`, `RetryImport` |

Curated catalogue and rights data enter as version-controlled data files imported through these commands (IMP-09). No admin UI is needed in Phase 1.

### 5.2 Queries (examples)

| Area | Query |
|---|---|
| Library | `GetTraditions`, `GetWorksPage`, `GetWorkDetails`, `GetWitnessDetails`, `GetTraditionTimeline` |
| Corpus | `GetTextVersionsOfWork`, `ResolveDefaultTextVersion`, `GetReaderPage`, `GetPassage`, `ResolveReference`, `GetTranslationsOfPassage`, `GetProvenance` |
| Textual History | `GetWitnessesForPassage`, `CompareWitnessReadings`, `GetParallels` |
| Search (M10) | `SearchTexts` |
| Analysis (M11+) | `GetSimilarPassages`, `GetRelationshipAnalysis` |

### 5.3 Data access in handlers **[R] R-32**

- **Commands:** the handler loads the aggregate through `IAppDbContext` (an interface over the Infrastructure `AppDbContext` exposing the needed `DbSet<T>`s and `SaveChangesAsync`), calls domain methods, and saves once. **No repositories, no generic repository, no Unit-of-Work wrapper** (D-088).
- **Ordinary queries:** LINQ projections with `AsNoTracking` through the same interface. Keyset paging of the reader works in LINQ.
- **PostgreSQL-specific reads** (range overlap, full-text and trigram search, pgvector, large SQL) live in **a few Infrastructure query services** behind task-specific interfaces (for example `IWitnessAttestationQueries`, `ITextSearch` in M10). They may use Dapper or `Database.SqlQuery<T>` (D-088). This keeps PostgreSQL SQL out of Application.
- **Other interfaces with concrete value:** `IFileStore` (file system now, object storage later, D-034), one `ISourceAdapter` per source family, the AI ports from M11. Time comes from .NET's `TimeProvider`, so no custom clock interface is needed.
- The owner allowed provider-independent EF Core types in Application through `IAppDbContext` (OQ-53, M04A brief). Domain stays persistence-independent.

## 6. Custom Mediator [A] D-007, D-080, D-088

| Does | Does not |
|---|---|
| Dispatch one command or query to exactly one handler resolved from DI (scoped) | Notifications, publish/subscribe, streaming |
| Pass the `CancellationToken` through | Pipelines, behaviours, pre/post processors |
| Let exceptions propagate unchanged | Wrap results or translate exceptions |

Shape (illustrative; implemented in `ReligionTexts.Application/Common/Mediator` in M06):

```csharp
public interface IRequest<TResponse> { }
public interface ICommand<TResponse> : IRequest<TResponse> { }
public interface IQuery<TResponse> : IRequest<TResponse> { }

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

public interface IMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
```

- **Dispatch:** a small cache per request type holds a typed invoker built once; later calls are a dictionary lookup and a direct generic call, so exceptions surface without `TargetInvocationException`.
- **Registration:** one helper registers every handler in the Application assembly. A startup check verifies that each request type has exactly one handler.
- **Errors:** domain rule violations, *not found* and *forbidden by policy* are distinct exception types, mapped by the Api to RFC 9457 Problem Details.
- **Cross-cutting concerns** (logging, correlation, timing) stay in ASP.NET Core middleware and the job runner.

## 7. Transaction boundaries

| Situation | Boundary |
|---|---|
| Ordinary command | One command, one `SaveChangesAsync`. Optimistic concurrency through PostgreSQL `xmin` |
| Business operation across areas | One transaction through the single DbContext (§4) |
| Import of a revision | **Checkpointed and idempotent** (D-093): the revision is created as *importing*; content is inserted in batches (EF Core batching), each batch committed with a checkpoint; validation; then **one short transaction publishes** it. Readers only see published revisions. A restart resumes from the checkpoint or discards the partial revision and retries (IMP-07) |
| Derived data (attestations, search data, embeddings) | Recomputed from the published revision by idempotent steps; never part of the authentic-content transaction |

## 8. Read models

- No separate read database (D-079, D-088). Read models are LINQ projections or SQL queries over the same tables.
- **No database views to simulate boundaries** (D-089). A view is used only if it makes a specific query simpler.
- Keyset paging by segment sequence for the reader.
- Rights-aware queries join the small usage-verdict table, so restricted versions never appear in lists, search results or AI candidate sets (PROVENANCE_AND_RIGHTS §6).
- No caches or materialized views until the INF-16 baseline shows a need.

## 9. Policies and authorization

- **Rights policy:** an application service (`UsagePolicyService`, using the domain `UsagePolicy`) is called before storing, reading, indexing, embedding, sending to an LLM or exporting text (PROVENANCE_AND_RIGHTS §5–§6). Unknown rights are denied (D-093).
- **Administrative exposure before Phase 2:** imports and curation run through the Api's local-only command-line verbs or a configuration-disabled admin surface (R-13, SEC-01). The public API is read-only.
- **Phase 2 authorization** (SEC-08) is added in handlers through a current-user service. No domain type assumes a single user (D-054).

## 10. Background processing

- Introduced when the first background use case exists: **M08 imports** (D-093). Until then nothing runs in the background.
- **[R] R-37:** a PostgreSQL job table (claimed with `FOR UPDATE SKIP LOCKED`, with a lease for crash recovery) and one hosted worker inside the Api process (Infrastructure `Background/`). The first job type is the checkpointed import (acquire → parse → validate → write → publish → derive). Further job types (embeddings in M11) are added when needed. A separate worker host would be a sixth project or a second deployable and needs a decision (D-085).
- **D-100 (2026-10-25):** embedding and analysis work runs as local AI processing on the owner's computer, as background or batch work. Its prepared results are published to the public database (D-099). How that processing is hosted, where its job state lives, and how many DbContexts it needs are open (OQ-55). The D-085 limit still applies.

## 11. Keeping the rules honest

- **Project references** enforce the Onion direction between the five projects; `engineering/check-references.ps1` checks them.
- **Unit tests** where an error damages data or trust ([D-141](../DECISIONS.md#d-141)).
- **A package check** in the verification script fails if Domain references EF Core, Npgsql, ASP.NET Core or an AI SDK; if Application references Npgsql, Dapper, ASP.NET Core or an AI SDK; or if MediatR appears anywhere (INF-04).
- **Code review** keeps the area guidance of §3.2.
- **Integration tests** where a risk justifies them (D-050): imports, attestation derivation, reference resolution, alignment and the rights policy. Each names its risk (OQ-52 for where they live).

## 12. Simplicity review (owner checklist)

| Question | Answer |
|---|---|
| 1. Can this be implemented with the five approved projects? | **Yes.** Areas are folders; migrations, adapters, jobs and the Mediator live in existing projects; the admin verbs live in the Api |
| 2. Can it run against one PostgreSQL database? | **Yes.** One database, one DbContext, one schema (R-33) |
| 3. Does it work without distributed infrastructure? | **Yes.** No broker, cache or extra service. An external AI runtime from M11 is a tool, not a business service (D-092) |
| 4. Are the abstractions justified? | **Yes:** `IAppDbContext` (allowed by the owner, OQ-53), PostgreSQL query services (keep provider SQL out of Application), `IFileStore` (D-034), source adapters (one per format, IMP-01). Nothing else is planned |
| 5. Can another experienced .NET developer understand it without studying a module framework? | **Yes.** It is a standard layered solution with feature folders, EF Core and a small Mediator |
| 6. Can one useful vertical slice be built without infrastructure for future features? | **Yes.** For example: one open-licence Greek edition and one translation of John, imported, stored and readable with the Translations section. That needs only Sources, Library and Corpus, plus one adapter. Textual History, jobs beyond the import, search and AI come later |

**Unavoidable constraints that remain:** the rights policy must exist before the first import (D-028, D-084, D-093), and witness transcriptions need structured `jsonb` content (D-091). Both are kept small.

## 13. What changed from the first M03 design

*Navigation note (2026-11-06):* this table is history. It records how the first M03 design changed after the owner decision "Simplify the Monolith" (D-085–D-093). The current design is §1–§12, and the decision records are canonical.

| First design (Claude recommendation) | Now | Basis |
|---|---|---|
| Three projects per module, contracts in each module's Application project | Five projects, areas as folders | D-085, D-086 (R-20 superseded) |
| Cross-module calls only through the Mediator | Direct code; the Mediator only for use cases | D-088, D-090 |
| Cross-module reads only through published views | Read-only joins across areas | D-089, D-090 |
| Foreign keys only from "downstream" to "upstream" modules | Foreign keys used normally | D-089 |
| One PostgreSQL schema per module; model contributors | One schema; `ApplyConfigurationsFromAssembly` | D-089, R-33 (R-21 superseded) |
| Repository port per aggregate plus `IUnitOfWork` | `IAppDbContext` and a few query services | D-088, R-32 |
| Separate Migrations and CLI projects; separate migrator image | Migrations in Infrastructure; `migrate` verb of the Api image | D-085, D-092 (R-29 superseded) |
| Chained job types; recompute-rights job | One checkpointed import job; rights recomputed synchronously | D-093, R-35, R-37 |
| Npgsql `COPY` for bulk content | EF Core batched inserts first | D-093 |
| Search depends on Analysis | Search independent of Analysis | D-093 |
