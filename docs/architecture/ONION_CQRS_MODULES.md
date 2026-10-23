# Modular Monolith, Onion Architecture, CQRS and Mediator — ReligionTexts (M03, Prompt 03A)

**Status:** design proposal for owner review · **Date:** 2026-10-23
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [PROVENANCE_AND_RIGHTS](PROVENANCE_AND_RIGHTS.md) · [TECHNICAL_CONSTRAINTS §3](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx).

## 1. Approved constraints this design follows

| Constraint | Decision |
|---|---|
| One logical backend application, a modular monolith, Onion Architecture, CQRS, DI | [A] D-006 |
| Explicit module responsibilities; no circular module dependencies; no microservices, distributed transactions or database-per-module without demonstrated necessity; prefer few cohesive modules | [A] D-077 |
| Dependencies point inward. Domain has no dependency on EF Core, PostgreSQL, ASP.NET Core, Blazor, Docker, AI SDKs or external repositories. Application is independent of infrastructure implementations | [A] D-078 |
| Commands and queries are separate. No separate read/write databases, event sourcing, brokers or microservices. Optimized read models, direct SQL or Dapper are allowed. Complex reads do not load full aggregates | [A] D-079 |
| Custom Mediator: command and query dispatch, DI handler resolution, cancellation tokens, predictable exception propagation. No MediatR, no third-party mediator, no unnecessary middleware or reflection frameworks | [A] D-007, D-080 |
| Background work inside the monolith, durable, recoverable | [A] D-031, D-032 |

Everything else in this document is **[R] R-20** unless marked otherwise. Solution layout and project names are decided in M04.

## 2. Module structure

### 2.1 Modules and responsibilities

| Module | Responsibility | Owns (aggregates, see DOMAIN_MODEL §5) | Phase |
|---|---|---|---|
| **Sources** | Source provenance and licensing: what was acquired, from where, under which terms, and what the owner approved | `SourceRepository`, `Dataset`, `DatasetVersion`, `RightsEvaluation`, `UsageAuthorization`, `SourceExclusion`, `BibliographicReference`; `UsagePolicy` service; `EffectiveUsage` projection | M07 |
| **Library** | The catalogue: what exists and what is claimed about it | `Tradition`, `Canon`, `Collection`, `Work`, `Person`, `Witness`, `TextualTradition`, `DatingHypothesis`, `ReferenceScheme`, `VersificationMapping`, `EditorialText` | M07 |
| **Corpus** | The texts: editions, transcriptions, translations, their revisions, structure, content and alignments | `Publication`, `Translation`, `TextVersion`, `TextVersionRevision` (+ content store), `Alignment` | M07–M08 |
| **Textual History** | How passages are attested and vary across witnesses, and source-attested relations between texts | `WitnessCoverage`, `Attestation`, `ApparatusSource`, `VariationUnit`, `TextualRelation`, `ScholarlyHypothesis`; timeline and witness read models | M08 |
| **Ingestion** | Import orchestration: runs, adapters, validation, publication workflow | `ImportRun`; adapter registry | M08 |
| **Search** | Derived lexical data and search strategies | Search projections (derived only) | M10 |
| **Analysis** | Embeddings, candidates, AI classifications and explanations, with provenance | `EmbeddingConfiguration`, `AnalysisRun`, `AnalysisRelationship`, explanations | M11–M12 |
| *Identity* | Accounts, roles, preference sync | — | P2 (M14) |
| *Research Assistant* | Question answering over the corpus | Extends Analysis, or a module of its own when planned | P3 (M17) |

**Platform building blocks** (technical, not business modules): Mediator, durable job runner, file store port and implementation, clock, shared kernel value objects, persistence host (DbContext, see PERSISTENCE_DESIGN §3).

### 2.2 Why these boundaries, and the merges considered

| Option considered | Verdict | Reason |
|---|---|---|
| Separate "Translations and Alignments" module | **Merged into Corpus** | A translation edition is a text version. Splitting it from editions would duplicate the reader, fallback and alignment logic |
| Separate "Historical Evidence" module | **Split by subject**: dating hypotheses in Library (works, collections, witnesses); bibliographic dates on publications in Corpus; scholarly hypotheses and timelines in Textual History | A separate module would have to reference subjects in three modules and sit downstream of all of them, while the works list (Library) needs the dates. See DOMAIN_MODEL §6.10 |
| Merge Library and Corpus | **Kept separate** | Different scale (curated catalogue against bulk text), different lifecycle and invariants. The catalogue is useful without text (catalogue-only sources, OQ-40, OQ-41) |
| Merge Textual History into Corpus | **Kept separate** | Its rules (D-063, D-072, precedence) are a core capability and deserve one visible owner. It depends on Corpus, not the reverse |
| Put Ingestion inside Sources | **Rejected** | Ingestion writes into Library, Corpus and Textual History, which depend on Sources. That would create a cycle |
| Put witnesses in Textual History | **Rejected** | Transcriptions (Corpus) must reference their witness, and Textual History depends on Corpus. Witnesses therefore live upstream, in Library |
| Merge Search into Corpus | **Kept separate** | Search owns only derived, regenerable data. Keeping it outside Corpus makes "derived data never touches authentic text" structural (D-027) |
| One module per aggregate | **Rejected** | Excessive fragmentation (D-077) |

### 2.3 Dependency graph (acyclic)

```mermaid
flowchart BT
    Sources["Sources<br/>provenance and rights"]
    Library["Library<br/>catalogue"]
    Corpus["Corpus<br/>texts and alignments"]
    History["Textual History<br/>attestation, variants, parallels"]
    Analysis["Analysis (M11+)<br/>AI results"]
    Search["Search (M10)<br/>derived lexical data"]
    Ingestion["Ingestion<br/>import orchestration"]
    Library --> Sources
    Corpus --> Library
    Corpus --> Sources
    History --> Corpus
    History --> Library
    History --> Sources
    Analysis --> Corpus
    Analysis --> History
    Analysis --> Library
    Analysis --> Sources
    Search --> Corpus
    Search --> Analysis
    Search --> Library
    Search --> Sources
    Ingestion --> Sources
    Ingestion --> Library
    Ingestion --> Corpus
    Ingestion --> History
```

Arrows mean "depends on". Sources depends on nothing; Library depends only on Sources. **Nothing depends on Ingestion**, and only Search depends on Analysis. A module may use only the modules it points to. From most upstream to most downstream, the order is: Sources, Library, Corpus, Textual History, Analysis, Search. Ingestion sits at the top beside Analysis and Search.

## 3. Onion Architecture

### 3.1 Layers

```mermaid
flowchart TB
    subgraph Presentation
        Api["ASP.NET Core API host<br/>endpoints, composition root"]
        Cli["Admin CLI (R-13)"]
        Web["Blazor + MudBlazor frontend<br/>(separate application, D-021)"]
    end
    subgraph Infrastructure
        Ef["EF Core + Npgsql<br/>configurations, repositories, read stores"]
        Files["File store, adapters,<br/>AI providers, job runner"]
    end
    subgraph Application
        Uc["Commands, queries, handlers<br/>ports, contracts, gates"]
    end
    subgraph Domain
        Dm["Entities, value objects,<br/>aggregates, invariants, domain services"]
    end
    Api --> Uc
    Cli --> Uc
    Web -.->|HTTP API only| Api
    Ef --> Uc
    Files --> Uc
    Uc --> Dm
    Ef --> Dm
```

| Layer | Contains | May reference | Must not reference |
|---|---|---|---|
| **Domain** | Aggregates, entities, value objects, invariants, domain services (`UsagePolicy`, `AttestationResolver`, `AttestationDerivation`) | Shared kernel only | EF Core, Npgsql, ASP.NET Core, Blazor, Docker, AI SDKs, `System.Net.Http`, any source repository client (D-078) |
| **Application** | Commands, queries, handlers, ports (repositories per aggregate, read stores, file store, job scheduler, AI ports, `IUsageGate`), module contracts, transaction orchestration, permission enforcement | Own Domain, shared kernel, Mediator abstractions, **contracts** of upstream modules | Infrastructure implementations, EF Core, other modules' Domain or internals |
| **Infrastructure** | EF Core configurations (`IEntityTypeConfiguration<T>`), repositories, read stores (EF projections, SQL, Dapper), import adapters (TEI, USFX, CSV, MES, HTML, CBETA JSON), file store, AI provider adapters, job workers | Own Application and Domain, platform persistence, NuGet infrastructure packages | Presentation |
| **Presentation** | API endpoints (thin: map HTTP to commands and queries), Problem Details mapping, OpenAPI, health checks; admin CLI; the separate Blazor frontend | Application contracts; composition root references everything for DI only | Domain logic in endpoints or UI components (D-021) |

### 3.2 Proposed solution layout **[R]** (decided in M04, OQ-51)

```
backend/src/
  BuildingBlocks/
    ReligionTexts.SharedKernel/              value objects, strongly typed IDs, no dependencies
    ReligionTexts.Mediator/                  custom mediator (abstractions + dispatcher)
    ReligionTexts.Platform/                  ports: clock, job scheduler, file store
    ReligionTexts.Platform.Infrastructure/   DbContext host, job runner, local file store
  Modules/
    Sources/   ReligionTexts.Sources.Domain | .Application | .Infrastructure
    Library/   ReligionTexts.Library.Domain | .Application | .Infrastructure
    Corpus/    ReligionTexts.Corpus.Domain  | .Application | .Infrastructure
    TextualHistory/ …Domain | …Application | …Infrastructure
    Ingestion/ …Application | …Infrastructure   (little or no domain)
    Search/ (M10)   Analysis/ (M11)
  Hosts/
    ReligionTexts.Api/           ASP.NET Core host and composition root (includes hosted job workers)
    ReligionTexts.Migrations/    EF Core migrations assembly (PERSISTENCE_DESIGN §6)
    ReligionTexts.Cli/           local-only admin CLI for imports (R-13)
```

- Three projects per module make the Onion rules **compiler-enforced**: a Domain project without an EF Core package reference cannot use EF Core.
- A module's public surface is the `Contracts` namespace of its Application project (request types, DTOs, IDs). Everything else is `internal`. If this proves too loose, a separate `.Contracts` project per module can be added without changing the design.
- Use-case code is organized as vertical feature folders inside each layer (R-03).

### 3.3 Shared kernel

Kept deliberately small: `LanguageTag`, `HistoricalDate`, `DateClaim`, `LocalizedText`, `Citation`, `ProvenanceRef`, locus and passage value objects, `ContentDigest`, strongly typed ID types and a domain exception base type. Nothing with behaviour specific to one module.

## 4. Cross-module communication

### 4.1 Rules **[R]**

1. **Synchronous, in-process, through contracts.** A module calls another module by sending a request type from that module's contracts through the Mediator. It never uses another module's repositories, entities or DbSets.
2. **Write ownership.** A module writes only its own tables.
3. **References by ID.** Aggregates reference other modules' aggregates by strongly typed ID. There are no navigation properties across modules.
4. **Foreign keys follow the dependency direction.** A database foreign key may point from a downstream module's table to an upstream module's aggregate-root key (for example `corpus.text_version.work_id → library.work.id`), never the other way. This keeps referential integrity, which matters for provenance and evidence, and keeps the graph acyclic. Extracting a module later would mean dropping these constraints; that cost is accepted (PERSISTENCE_DESIGN §4).
5. **No in-process events or publish/subscribe in Phase 1.** Follow-up work is scheduled as **durable jobs** (D-032): after a revision is published, Ingestion enqueues *derive attestations*, *build search projections* and later *generate embeddings*. Jobs are idempotent and retried. The Mediator stays request/response only (TECHNICAL_CONSTRAINTS §3.4).
6. **No distributed transactions** (D-077). There is one database.

### 4.2 Reads across modules

- **Read models may join across module schemas only along the dependency direction, and only through views that the upstream module publishes** (for example `corpus.v_published_segment`, `sources.v_effective_usage`). Base tables stay private to their module. A published view is a versioned read contract, changed only with a migration that the owning module reviews.
- **Composition in the API** is used when a page needs data from modules that do not depend on each other: the endpoint sends two queries and combines the DTOs.

## 5. CQRS

### 5.1 Commands (examples, not an API contract)

| Module | Command | Notes |
|---|---|---|
| Sources | `RegisterSourceRepository`, `RegisterDataset`, `RecordDatasetVersion` (acquisition with file hashes) | Acquisition respects `AccessRule`s and `SourceExclusion`s |
| Sources | `RecordRightsEvaluation`, `SupersedeRightsEvaluation`, `DecideUsageAuthorization` | Owner decisions are explicit commands with a decision reference |
| Library | `RegisterWork`, `RecordAttribution`, `RegisterWitness`, `RecordDatingHypothesis`, `RegisterCanon`, `SetCanonicalStatus`, `RegisterCollection`, `RegisterReferenceScheme`, `DraftEditorialText`, `ReviewEditorialText` | — |
| Corpus | `RegisterPublication` (edition or translation edition), `RegisterTranslation`, `RegisterTextVersion` | Translation editions are publications of kind *TranslationEdition* |
| Corpus | `CreateRevision`, `StoreRevisionContent` (bulk, internal to the import pipeline), `ValidateRevision`, `PublishRevision`, `SupersedeRevision` | Publication passes the rights gate (I-06) |
| Corpus | `ImportAlignment` (manual or source-provided), `ReviewAlignment` | — |
| Textual History | `RecordWitnessCoverage`, `DeriveAttestations` (job), `RecordAttestationEvidence`, `ReviewAttestation`, `ImportApparatus`, `RegisterVariationUnit`, `RegisterTextualRelation`, `AddRelationEvidence`, `RecordScholarlyHypothesis` | No AI basis exists for any of them |
| Ingestion | `StartImport` (*import a textual edition*, *import a manuscript transcription*, *import a translation edition* are adapter choices of one command), `RetryImport`, `CancelImport` | Orchestrates the module commands above |
| Analysis (M11+) | `CreateEmbeddingConfiguration`, `StartAnalysisRun`, `ReviewAnalysisRelationship`, `SupersedeAnalysisRun` | Rights-gated (PROVENANCE_AND_RIGHTS §6) |

### 5.2 Queries (examples)

| Module | Query | Read strategy |
|---|---|---|
| Library | `GetTraditions`, `GetTradition`, `GetWorksPage` (tradition or collection, sort, page), `GetWorkDetails`, `GetWitnessDetails` | EF Core `AsNoTracking` projections |
| Corpus | `GetTextVersionsOfWork` (availability), `ResolveDefaultTextVersion` (D-039 algorithm), `GetReaderPage` (version, division, page), `GetPassage` (range), `ResolveReference`, `GetTranslationsOfPassage`, `GetOriginalOfPassage`, `GetProvenance` (*About this text*) | SQL / Dapper over segment tables with keyset paging (TEXT_STORAGE_STRATEGY §7) |
| Textual History | `GetWitnessesForPassage`, `CompareWitnessReadings` (passage, layer), `GetAttestationTimeline` (future), `GetTraditionTimeline`, `GetParallels`, `GetParallelSections` | SQL over attestation and alignment tables plus published Corpus and Library views |
| Search (M10) | `SearchTexts` (reference, exact, phrase, lexical; later semantic and hybrid) | Search projections, PostgreSQL FTS and `pg_trgm` |
| Analysis (M11+) | `GetSimilarPassages`, `GetRelationshipAnalysis`, `GetAnalysisProvenance` | pgvector and result tables |

### 5.3 Where handlers live and how they read

- **Command handlers** (Application) load **one aggregate** through an aggregate-specific repository port, call domain behaviour, and save through a minimal `IUnitOfWork` port with one method, `SaveChangesAsync(CancellationToken)`. The port exists only because Application must not reference EF Core (D-078). The DbContext implements it directly. There is **no generic repository and no Unit-of-Work wrapper** around EF Core.
- **Query handlers** (Application) apply policy (rights filtering, fallback, language rules) and call **read-store ports** whose implementations (Infrastructure) use EF projections, raw SQL or Dapper (D-079). Query handlers never load aggregates.

## 6. Custom Mediator

### 6.1 Responsibilities

| Required (D-007, D-080) | Excluded unless a concrete need is documented |
|---|---|
| Dispatch a command or query to exactly one handler | Notifications, publish/subscribe, streaming requests |
| Resolve the handler from the DI container (`IServiceProvider`, scoped) | Pre/post processors, behaviour pipelines |
| Pass the `CancellationToken` through unchanged | Assembly-scanning frameworks, source generators, reflection libraries |
| Let handler exceptions propagate unchanged | Result-wrapping, exception translation inside the mediator |

### 6.2 Shape (illustrative; implemented in M06)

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

- **Dispatch:** the dispatcher keeps a small cache keyed by request type. On first use it builds a typed invoker (`RequestInvoker<TRequest, TResponse>`) once; later calls are a dictionary lookup plus a direct generic call. There is no `MethodInfo.Invoke`, so exceptions surface without `TargetInvocationException`.
- **Registration:** explicit per module (`services.AddRequestHandler<GetWorkDetails, WorkDetailsDto, GetWorkDetailsHandler>()`), or one small helper that registers the handlers of an assembly. A startup check enumerates the request types of every module's contracts and verifies that exactly one handler is registered for each; `ValidateOnBuild` additionally verifies that the handlers can be constructed. Missing handlers therefore fail at startup, not at the first request.
- **Exceptions:** domain rule violations, *not found* and *forbidden by rights* are distinct exception types. The API maps them to RFC 9457 Problem Details. The Mediator never catches.
- **Cross-cutting concerns** (logging, request correlation, timing) live in ASP.NET Core middleware and job-runner code. If one concern later needs to wrap every command (for example transactions), it is added as a single, explicitly registered decorator with a documented reason (TECHNICAL_CONSTRAINTS §3.4).

## 7. Transaction boundaries

| Situation | Boundary |
|---|---|
| Ordinary command | **One command = one transaction = (normally) one aggregate.** `SaveChangesAsync` once. Optimistic concurrency through PostgreSQL `xmin` (PERSISTENCE_DESIGN §5) |
| Command that mixes EF Core and raw SQL | One explicit database transaction opened by the command handler through a port; committed once |
| Bulk revision import | **Staged.** (1) Create the revision (*importing*). (2) Write content in batches, each batch its own transaction, with a checkpoint. (3) Validate. (4) Publish in one short transaction that flips the status, sets the text version's current revision and supersedes the old one. Readers only ever see *published* revisions, so partial imports are invisible. A restart resumes from the checkpoint or discards the partial content and retries (IMP-07) |
| Cross-module workflow (import, derivation) | A sequence of module commands, each idempotent, driven by Ingestion or a job. If a step fails, the job retries from the last completed step |
| Exception: atomic visibility across modules | Allowed only for publication steps that must appear together. Several module commands then run inside one explicit transaction on the shared connection (single database, PERSISTENCE_DESIGN §3). Rare and documented per use |
| Derived data (projections, attestations, search, embeddings) | Rebuilt by idempotent jobs keyed by revision and method version. Never part of the authentic-content transaction |

## 8. Read-model strategy

- **No separate read database** (D-079). Read models are queries, views and a few derived tables in the same PostgreSQL database.
- **Derived tables kept up to date by jobs:** `EffectiveUsage` (Sources), segment projections (Corpus), attestation records (Textual History), search projections (Search), embeddings (Analysis). All are regenerable.
- **No materialized views or caches** until the INF-16 baseline shows a need.
- **Keyset pagination** by segment sequence for reading, never `OFFSET` over large tables.
- **Rights-aware queries:** read models that return text join the effective-usage view, so a restricted version never leaks into a list, a search result or an AI candidate set (PROVENANCE_AND_RIGHTS §6).
- **Example — reader page:** one query returns the division header and the page of segments (key, sequence, content JSON, locators) for the published revision of one text version, plus the version label and rights display data. No aggregate is loaded (TEXT_STORAGE_STRATEGY §7).

## 9. Permission enforcement (Application layer)

- **Rights gate:** `IUsageGate.Ensure(revisionIds, use)` is called by every handler or job that stores, displays publicly, indexes, embeds, sends to an LLM or exports text. It reads `EffectiveUsage` and throws a *forbidden by rights* exception with the reason (PROVENANCE_AND_RIGHTS §6).
- **Administrative exposure before Phase 2:** import and administrative commands are reachable only through the local-only CLI or a configuration-disabled admin surface (R-13, SEC-01). The public API is read-only.
- **Phase 2 authorization** (SEC-08) is added as an `ICurrentPrincipal` port checked in command handlers. No domain redesign is needed because no domain type assumes a single user (D-054, INF-18).

## 10. Background work

The platform job runner (R-05: PostgreSQL job table, `FOR UPDATE SKIP LOCKED`, leases, hosted workers in the API process) executes module-defined job types. Each job handler is an Application-layer use case:

| Job type | Owning module |
|---|---|
| Acquire dataset version; run import | Ingestion |
| Build segment projections; compute character counts | Corpus |
| Derive attestations | Textual History |
| Recompute effective usage | Sources |
| Build search projections | Search |
| Generate embeddings; run analysis | Analysis |

## 11. Keeping the boundaries honest (no unit tests, D-019)

- **Project references** enforce layers and the module graph at compile time.
- An **automated dependency check** (a script run in verification, M06) lists project and package references and fails if a Domain project references EF Core, ASP.NET Core or an AI SDK, if MediatR appears anywhere (INF-04), or if a module references a module that is not upstream of it.
- **Integration tests where risk justifies them** (D-050): the import pipeline, attestation derivation, reference resolution, alignment and the rights gate. Each names the risk it covers.

## 12. Trade-offs

| Choice | Benefit | Cost |
|---|---|---|
| Seven business modules (two arrive later) | Clear owners for the core rules (rights, attestation) | More projects; mitigated by three projects per module and a small shared kernel |
| Foreign keys across schemas in the dependency direction | Referential integrity of evidence and provenance | Module extraction would need these constraints dropped |
| Published views for cross-module reads | Efficient joins without exposing base tables | Views are contracts that need migrations and review |
| Durable jobs instead of in-process events | Recovery after restart, retries, no hidden coupling | Follow-up data is eventually consistent; the UI shows *pending* states |
| Minimal `IUnitOfWork` port | Keeps EF Core out of Application (D-078) | One thin interface |
