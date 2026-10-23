# Technical Constraints — ReligionTexts

**Status:** v1.4 (owner decisions D-077–D-084 and "Simplify the Monolith" D-085–D-097 recorded; M03 design in [architecture/](architecture/DOMAIN_MODEL.md)) · **Last updated:** 2026-10-23
Related: [DECISIONS](DECISIONS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md) · [REQUIREMENTS](REQUIREMENTS.md)

## 1. Purpose and legend

This document lists the approved technologies and architectural constraints that bind all implementation. It also records provisional recommendations, kept clearly apart. It deliberately contains **no concrete schemas, class designs or project layouts**. Those belong to milestones M03 (domain and data model) and M04 (technical architecture). The M03 design is in [docs/architecture/](architecture/DOMAIN_MODEL.md): DOMAIN_MODEL, ONION_CQRS_MODULES, PERSISTENCE_DESIGN, TEXT_STORAGE_STRATEGY, PROVENANCE_AND_RIGHTS and DOCKER_DEPLOYMENT.

| Marker | Meaning |
|---|---|
| **[A]** | Approved: binding (see the D-xxx entry in DECISIONS.md) |
| **[R]** | Recommended: a proposal that needs owner approval (see R-xx / OQ-xx) |
| **[O]** | Open: to be decided (see OQ-xx) |

A section heading marked **[A]** means its core constraint is approved. Mechanisms inside it that Claude proposed are marked **[R]**. Only the owner approves decisions (D-057). This document was reviewed against the brief in Prompt 01A.

## 2. Technology stack

| Technology | Status | Notes |
|---|---|---|
| .NET | **[A]** D-006 | Version **[O]** OQ-01. Recommendation: **.NET 10 LTS** (R-01). SDK 10.0.302 is installed on the development machine. |
| ASP.NET Core (backend API) | **[A]** D-006 | Web API (REST/JSON). Minimal APIs or controllers: **[O]**, decided in M04. |
| Blazor (frontend) | **[A]** D-008 | Hosting model **[O]** OQ-02. Recommendation: standalone WebAssembly (R-02). |
| MudBlazor | **[A]** D-008 | Use the latest stable release compatible with the chosen .NET version (verify at bootstrap). Theme is centralized. |
| PostgreSQL | **[A]** D-003 | Major version **[O]**, decided at bootstrap. It must be compatible with the pgvector release used. |
| pgvector | **[A]** D-004 | Extension inside the primary database |
| PostgreSQL Full-Text Search + `pg_trgm` | **[A]** D-005 | Lexical search, fuzzy and substring matching |
| Docker + Docker Compose | **[A]** D-022 | Local environment. Docker 29.2.1 and Compose v5.1.0 are installed. |
| Local AI inference | **[A]** D-018 | Runtime **[O]** OQ-29. Models **[O]** OQ-28. Ollama is optional (D-030). |
| Custom Mediator | **[A]** D-007, D-088 | In-house, lightweight, inside `ReligionTexts.Application`. No MediatR, no other mediator libraries. |
| .NET solution structure | **[A]** D-085 | Exactly five production projects: Domain, Application, Infrastructure, Api, Web. A sixth needs owner approval. |
| EF Core Code First + Npgsql | **[A]** D-081 | Official Npgsql provider; Fluent API configurations in Infrastructure; EF Core Migrations in Git, reviewed before they are applied; no Database First. Adopts R-04. |
| Direct SQL / Dapper for reads | **[A]** D-079 | Permitted for optimized read models. Dapper is added only where it is used (package review, SEC-10). |
| Playwright | Candidate for Phase 2 (D-020) | Evaluate in M15 |

## 3. Backend architecture

### 3.1 Modular monolith **[A]**
- **A straightforward .NET modular monolith, not a microservice-style system packaged inside a monolith** (D-085). One deployable backend. No microservices without an explicit, documented requirement (D-035).
- **[A]** D-085: **exactly five production projects**: `ReligionTexts.Domain`, `ReligionTexts.Application`, `ReligionTexts.Infrastructure`, `ReligionTexts.Api`, `ReligionTexts.Web`. A sixth needs explicit owner approval and a demonstrated need. No separate projects for modules, contracts, the mediator, migrations, importers, background workers or shared utilities.
- **[A]** D-077, D-086: modules have explicit responsibilities and no circular dependencies, but they are **logical**: folders and namespaces inside the five projects, encapsulated with C# access modifiers and kept clean by code review. No mandatory `InternalsVisibleTo`, contracts assemblies or module-communication framework.
- **[A]** D-090: cross-module calls need not go through the Mediator; cross-module reads need not use views; read-only SQL joins across modules are allowed; restrictions are enforced by explicit application policies.
- *Superseded:* the M03 rules of R-20 (contracts via the Mediator only, foreign keys only "downstream to upstream", reads only through published views).
- **Logical areas [R] R-31:** Sources, Library, Corpus, Textual History, Ingestion, Search (M10), Analysis (M11) ([ONION_CQRS_MODULES §3](architecture/ONION_CQRS_MODULES.md)). They replace the M01 candidate list below, which is kept for the record.
- Candidate modules (M01 list, superseded by the logical areas):

| Module (candidate) | Responsibility |
|---|---|
| Catalog / Library | Traditions, canons, collections, works, text versions, persons, attributions, dating hypotheses, localized metadata |
| Texts | Segments, reference schemes, passage resolution, alignments, pagination for reading |
| Ingestion | Source registry, licensing records, import adapters, validation, raw file storage |
| Search | Reference, exact, phrase and full-text search. Later: semantic and hybrid search |
| Analysis | Embeddings, candidate retrieval, relationship classification, explanations, provenance of AI results |
| Research Assistant (Phase 3) | Question answering over the corpus with evidence |
| Jobs | Durable background job records, scheduling, retries, progress |
| Identity (Phase 2) | Accounts, authentication, authorization, preference sync |

### 3.2 Onion Architecture **[A]**
- Layers: **Domain** (entities, value objects, domain rules; no dependencies on frameworks or infrastructure) ← **Application** (use cases, commands and queries, handler contracts, ports/interfaces) ← **Infrastructure** (PostgreSQL, file storage, AI runtimes, external repositories) and **API** (HTTP endpoints, composition root).
- Dependencies point inward only. Domain and Application never reference Infrastructure or ASP.NET Core types. **[A]** D-078: the Domain layer depends on none of EF Core, PostgreSQL, ASP.NET Core, Blazor, Docker, AI SDKs or external data repositories; the Application layer is independent of infrastructure implementations.
- External systems (database, AI runtimes, source repositories, file system) are reached through interfaces defined in Application and implemented in Infrastructure, where an interface adds concrete value (D-088).
- **[A]** D-087: the layers are the projects. Domain has no dependencies on application infrastructure; Application depends on Domain; Infrastructure depends on Application and Domain; Api is the composition root; Web is a presentation project. Onion does not require separate assemblies per feature. The owner allowed provider-independent EF Core types in Application through `IAppDbContext` (OQ-53, M04A brief).

### 3.3 CQRS **[A]**
- Commands (state changes) and queries (reads) are separate request types with separate handlers.
- **[A]** D-079: queries may use optimized read models, direct SQL or Dapper; complex read-only queries do not load full aggregates. **[R]** Commands go through the domain model.
- One primary database is used (D-003). **[A]** D-079: CQRS here means a separation in code, not separate read/write databases, event sourcing, message brokers or microservices.
- **[A]** D-088: no repositories or interfaces for every entity merely to satisfy a pattern; EF Core is the persistence abstraction; specialized interfaces only where they add concrete value.

### 3.4 Custom Mediator **[A]**
- Required capabilities: request/response dispatch (commands and queries), and handler resolution through the .NET DI container (`IServiceProvider`). **[A]** D-080 adds: cancellation tokens and predictable exception propagation; no unnecessary middleware, reflection frameworks or abstractions. Design: [ONION_CQRS_MODULES §6](architecture/ONION_CQRS_MODULES.md).
- Optional, only when a concrete need appears: a small pipeline for cross-cutting behaviors (for example validation or logging), and handler registration helpers (assembly scanning or explicit registration).
- Out of scope unless justified: notifications and publish/subscribe, streaming requests, pre/post processors, and anything else from MediatR's broader feature set.
- **[A]** D-088: the Mediator handles CQRS use cases. It is not a mandatory message bus between classes; ordinary C# service interfaces are used when needed. It lives in `ReligionTexts.Application` (D-085).
- **Forbidden:** MediatR and any other third-party mediator package.

### 3.5 Feature organization **[R]** (R-03)
Use vertical slices (feature folders such as `Works/GetWorkDetails`, `Search/SearchByReference`) **within** the Onion layers, so each use case's command or query, handler, validator and DTOs sit together. Onion dependency rules still apply. The owner has marked this as a recommendation, not an approved requirement. Since D-086 the feature folders sit inside the area folders of the five projects ([ONION_CQRS_MODULES §2.3](architecture/ONION_CQRS_MODULES.md)).

### 3.6 API conventions **[R]**, finalized in M04
- REST/JSON over HTTP, with an OpenAPI document as the explicit contract (R-16).
- Errors as RFC 9457 Problem Details.
- Server-side pagination for passages, work lists and search results.
- Stable, human-readable keys in URLs for works, text versions and passages. Database surrogate keys are not part of public URLs.
- Contract sharing between backend and Blazor (shared DTO assembly or generated client) is **[O]** OQ-03.

## 4. Frontend architecture

- **[A]** Separate application from the backend (D-021). It talks to the backend **only** through the API contracts. No direct database access, no backend domain logic in components.
- **[A]** Blazor + MudBlazor with a **centralized design system**: one theme definition (palette, typography, spacing) and reusable components for recurring UI (passage view, metadata panel, language badge, state panels, AI-content container).
- **[A]** Localization from the first functional UI implementation (see §5).
- **[A]** Before authentication, theme and language preferences are preserved locally and persist across navigation, refreshes and sessions (D-042). **[R]** Use browser local storage (R-17). The mechanism is decided in M04 (OQ-19).
- **[A]** Localization is mandatory from the first functional UI implementation, including the interactive M05 prototype (D-055).
- **[R]** The reading context (work, text version, selected passage) is URL-addressable (R-12), so deep links work and a culture-change reload (if the hosting model needs one) keeps the context.
- **[O]** Hosting model (OQ-02):

| Option | Pros | Cons |
|---|---|---|
| **Standalone Blazor WebAssembly** (recommended) | Strict API boundary; static hosting; direct access to local storage at startup (no theme or language flicker); no server state per user | Larger first download; changing culture needs an app reload (standard .NET pattern) |
| Blazor Web App, Interactive Server | Fast first render; easy debugging | Server memory and a SignalR circuit per user; latency-sensitive; the frontend server could be tempted to bypass the API |
| Blazor Web App, WebAssembly or Auto with prerendering | Fast first paint plus client interactivity | Highest complexity; local-storage preferences are not available during prerender, so theme and language can flicker |

## 5. Localization constraints **[A]**

- UI cultures: `en`, `uk`, `ru` (D-012). Adding a culture must only require adding resources and registering the culture.
- Standard .NET mechanisms: `.resx` resource files, `IStringLocalizer<T>`, `CultureInfo` (D-017). No hardcoded user-facing strings in components.
- Resource keys are semantic (for example `Reader.SelectVersion`), not English sentences. Resources are centralized and grouped by feature area, plus a shared resource for common terms **[R]**.
- **Three separate content types:**

| Type | Storage | Mechanism |
|---|---|---|
| UI strings | Frontend `.resx` | `IStringLocalizer` |
| Localized bibliographic metadata (tradition names, work titles, descriptions, timeline labels) | Database, per language, with origin and fallback information | Domain and API |
| Religious text translations | Database as separate text versions with provenance and license | Library domain |

- Language tags use **BCP 47** (for example `en`, `uk`, `ru`, `grc`, `hbo`, `pi`, `sa-Deva`). Script subtags are used where the script matters.
- Culture-sensitive formatting (numbers, modern dates) uses the UI culture. **Historical dates must not use `DateTime`/`DateOnly`**, which cannot represent BCE years. A custom historical date model is required (OQ-10, R-07).
- Mixed-direction text: every text container carries `lang` and `dir` (`rtl` for Hebrew, Aramaic, Syriac and similar), or `dir="auto"` where the content is mixed, inside the LTR UI.
- How culture persists and is applied depends on the hosting model (OQ-19). For WebAssembly: read local storage before the app starts, set `CultureInfo.DefaultThreadCurrentCulture`/`DefaultThreadCurrentUICulture`, and reload on change while keeping the URL.

## 6. AI constraints

### 6.1 Principles **[A]**
- Core features run with **local inference**. Paid cloud AI is never mandatory (D-018). *Note:* the brief does not prohibit optional cloud providers. None are planned, and adding one needs owner approval (D-057).
- **Phase 1 AI scope:** explanations of **relationships between passages** (D-056). The conversational Research Assistant is Phase 3.
- **Explanation localization (D-049):** where practical, keep apart language-independent structured results, evidence references, human-readable explanations and their localized representations. Explanations do not have to be generated in every UI language during analysis. **[R]** Localize on demand with persistent caching (R-18).
- AI-generated translations are never presented as authentic published translations (D-029, Rule 21).
- **Evidence first** (D-058): prompts and output checks make sure AI never declares which religion is true, never tells users what to believe, and never states unsupported conclusions as facts (INT-09). In textual comparisons, AI follows TXH-03: absence is not removal, older is not original, and transmission is not linear. AI never scores translation accuracy (TRA-02).
- AI sits behind **application-level interfaces** (D-030). Conceptual ports: *embedding generation*, *semantic candidate retrieval*, *passage relationship analysis*, *research answer generation*. Concrete interfaces are designed in M04 and M11.
- No AI orchestration frameworks (for example Semantic Kernel or LangChain-style stacks) without a documented need. A thin abstraction such as `Microsoft.Extensions.AI` may be evaluated for **infrastructure adapters only** **[O]** (OQ-29). Application ports remain project-owned.
- AI never writes to authentic source text. AI output is stored as **derived, labeled, versioned data** with provenance (model ID and version, configuration, prompt or method version, input passages and text versions, timestamp, run ID).

### 6.2 Analysis pipeline **[A]** (conceptual)
Import and validate → normalize and segment (originals preserved) → generate embeddings → index in pgvector → retrieve candidates → evaluate and classify → explain → persist results with provenance → expose through the API.
Large-scale steps run as **background jobs** (§8). Results are persisted and re-run when models or configurations change. **[R]** Old results are marked as superseded, not overwritten.

### 6.3 Embeddings **[A]** / details **[R]**
- **[A]** Multilingual embeddings. Model identifier and version are stored with every vector. Reindexing after a model change is supported. Multiple embedding configurations are allowed where justified.
- **[R]** An *embedding configuration* = model, version, dimension, input preparation (text version, analysis-unit strategy, normalization) and distance metric. Vectors from different configurations are never compared.
- **[R]** Analysis units can be **passage ranges or context windows**, not only single verses (D-026). The unit strategy is part of the configuration.
- **[R]** pgvector index type (HNSW or IVFFlat) and storage type are chosen in M11. Check pgvector's index dimension limits against the chosen model at that time.
- Constraint to keep in mind: most multilingual embedding models have **limited or untested quality for ancient languages**. That covers the Phase 1 originals (Koine Greek, Coptic, Pali, Classical Chinese, Sanskrit, Gāndhārī) and, in Phase 2, Biblical Hebrew and Aramaic. M11 must evaluate this before relying on cross-language similarity for originals, for example between Pali discourses and Chinese Āgamas.

### 6.4 Hardware context (observed 2026-10-22)
NVIDIA GeForce RTX 5070 Laptop GPU (8 GB VRAM), Intel Core i7-14650HX, about 32 GB RAM, Windows 11. This allows GPU-accelerated multilingual embedding models and, as an estimate to validate in M11/M12, quantized generation models of about 7–9B parameters fully on the GPU. Larger models would partly offload to the CPU and run much slower. GPU access from Docker on Windows needs WSL 2 GPU support, which is verified in M06 or M11.

## 7. Data and storage constraints

### 7.1 PostgreSQL **[A]**
- One primary database for the MVP. It holds traditions, canons, collections, works, text versions, segments, references, historical metadata, provenance, licensing, textual and semantic relationships, AI results and their metadata, job records, and later accounts and preferences.
- Versioned, reviewable schema migrations, verified against a fresh database and against an upgraded one **[R]**.
- **[A]** D-089: **one PostgreSQL instance, one logical database, one initial EF Core DbContext.** No database or DbContext per module. Schemas only where useful, never one per module by rule; no views or cross-schema indirection to simulate boundaries; foreign keys and joins used normally. **[R]** R-33: a single `public` schema ([PERSISTENCE_DESIGN §3–§4](architecture/PERSISTENCE_DESIGN.md)). *Superseded:* R-21's schema per module.
- **[A]** D-091: `text` for ordinary segments; `jsonb` only where structured source content requires it.
- **[A]** D-082: schema migrations are separate from religious-text ingestion; corpora are never embedded in migrations.
- Required extensions: `vector` (pgvector) and `pg_trgm`. `unaccent` or custom normalization functions are **[R]** for diacritic-insensitive search.

### 7.2 Vector search **[A]**
- pgvector, inside the primary database. Embedding storage stays **logically separate** from authentic text content (D-027). **[R]** Use dedicated tables. Each embedding links to the analysis unit (segment or passage range in a specific text version revision) and to its embedding configuration.
- A separate vector database requires a documented, measured need: pgvector shown to be insufficient at the actual corpus size after proper indexing.

### 7.3 Full-text and trigram search **[A]**
- PostgreSQL FTS (`tsvector`/`tsquery`) uses language-specific configurations where PostgreSQL provides them. Elsewhere it uses the `simple` configuration plus custom normalization. `pg_trgm` covers fuzzy, substring and partial matches.
- Known limitations, to verify in M10:
  - Built-in stemmers cover many modern languages, including English and Russian. A **Ukrainian** configuration is not believed to be built in and may need an additional dictionary (verify).
  - Ancient languages have **no built-in stemming**. Phase 1: Koine Greek, Coptic, Pali, Sanskrit, Gāndhārī, Classical Chinese. Phase 2: Biblical Hebrew, Aramaic.
  - Classical Chinese has no word separators, so tokenization needs special handling.
  - Witness transcriptions contain scribal abbreviations, uncertain letters and lacunae. Search must run on derived forms and must never treat a lacuna as a match or a non-match.
- Normalized forms are **derived** columns or indexes and never replace authentic text. Examples: case folding; removing Greek accents and breathings; final-sigma folding; removing Coptic supralinear strokes; romanization-insensitive Pali and Sanskrit matching; removing Hebrew vowel points and cantillation (Phase 2); Unicode normalization.
- Lemma-based search for original languages relies on morphological datasets where available (OQ-20).
- Search strategies (reference, exact, phrase, language-aware lexical, semantic, hybrid) sit behind application-level abstractions **[A]**.

### 7.4 Graph relationships **[A]**
- Relationships are stored as relational data (adjacency tables). Recursive CTEs handle path queries (D-033).
- Criteria for reconsidering specialized graph storage (documented, not planned):
  - interactive multi-hop traversals (three or more hops) over large relationship sets that PostgreSQL cannot serve fast enough after indexing;
  - interactive graph algorithms (centrality, community detection, influence paths) becoming a core feature, such as in Phase 3 concept networks;
  - a relationship volume in the tens of millions with traversal-heavy UI.
- Even then, evaluate the alternatives first: precomputed results, in-process graph computation on extracted subgraphs, or a PostgreSQL graph extension (for example Apache AGE). A separate graph database needs a decision record.

### 7.5 File storage **[A]**
- Large source files, manuscript images, PDFs and original import files **may be stored outside PostgreSQL**, preferably in local file storage or a Docker volume (D-034).
- **There is no manuscript image viewer in Phases 1–3** (D-066). Manuscript images are not an import target. Witness records hold **external archive links** for verification, and machine-readable transcriptions have priority.
- Each stored file keeps its identity, origin, content hash (where appropriate), import metadata, licensing information and links to database records (D-034). **[R]** The record holds the storage path, original file name, source repository, URL, retrieval timestamp, source version or commit, **SHA-256 hash**, size, media type, license reference, import job and linked text versions.
- The architecture allows later migration to object storage (D-034). **[R]** File access goes through an application-level file store port, so S3-compatible storage can replace local storage.
- AI model weights live in the inference runtime's own volume. Source files, model weights, corpora, database files and volumes are never committed to Git (D-048).

### 7.6 Source integrity and derived data **[A]**
- The original import file is kept unchanged (§7.5). Extracting text from it (XML/TEI/JSON/HTML parsing, segmentation) is a **documented, versioned transformation**.
- The authentic segment text is stored as extracted, without destructive changes. In particular, **Unicode normalization is not applied to authoritative text**, because normalization can reorder combining marks (for example in pointed Hebrew). NFC/NFD and other forms are derived data.
- **Witness transcription markup** is preserved as structured data (D-063, IMP-11). That covers lacunae, damaged or uncertain letters, editorial supplements, scribal corrections and physical locators (folio or page, column, line). It is never flattened into plain text, because attestation statuses depend on it. **[R]** The concrete representation is decided in M03.
- Derived data can always be regenerated from authentic text plus configuration: normalized forms, search vectors, trigram indexes, embeddings, AI results, character counts, derived attestation statuses.
- **[R]** Re-importing a newer upstream version creates a new **text version revision**. Stable identifiers keep their meaning. AI results reference the exact revision they were computed from.

## 8. Background processing **[A]**

- Background work starts **inside the modular monolith** (D-032). **[R]** Implement it as hosted services.
- Required properties:
  - durable job records in PostgreSQL;
  - states (queued, running, succeeded, failed, cancelled) and progress reporting;
  - retries with backoff and error details for failures;
  - **recovery after restart**. **[R]** Jobs left "running" by a stopped process are found through lease or heartbeat expiry and re-queued;
  - idempotent steps where possible.
- Job types: text import, embedding generation, semantic analysis, reindexing, reanalysis after model changes.
- Mechanism **[O]** OQ-05. Recommendation (R-05): a project-owned job table, claimed with `SELECT … FOR UPDATE SKIP LOCKED` and processed by `BackgroundService` workers. A third-party job library is a new dependency that needs a decision record.
- If inference or analysis load hurts API responsiveness, the same backend image may run a second time in a worker mode sharing the database. That is still a modular monolith, and it needs a decision record. A separate worker **project** would be a sixth production project and needs owner approval (D-085).
- **[A]** D-093: background jobs are created only when needed; the first is the checkpointed, idempotent import in M08 (**[R]** R-37).

## 9. Infrastructure and Docker Compose **[A]**

**[A]** D-083: the application and PostgreSQL run in **separate containers from separate images** (PostgreSQL from a PostgreSQL/pgvector image); the application reaches the database by Compose service name; a dedicated persistent volume holds the database; source archives stay apart from the database data directory and out of the application image; configuration from environment variables or secrets; health checks, startup ordering, internal networking and minimal exposed ports; planned backups (a volume is not a backup); controlled, reviewed migrations rather than unconditional schema changes at API startup. Design: [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md).

**[A]** D-092: one backend application image and one PostgreSQL/pgvector image with one data volume; a one-off migration process may use the backend image; no automatic migration at normal API startup; importers and background tasks inside the monolith.

**[R]** Planned services (R-36):

| Service (planned) | Purpose | Notes |
|---|---|---|
| `postgres` | PostgreSQL with pgvector and `pg_trgm` | A separate PostgreSQL/pgvector image and a dedicated persistent volume **[A]** D-083; exact tag pinned in M06 |
| `migrate` | One-off run of the backend image's `migrate` command | **[A]** D-092: no separate project or image; exits after applying migrations |
| `api` | ASP.NET Core backend, including background workers | Health endpoints |
| `web` | Blazor frontend | Static file hosting if standalone WebAssembly (R-02) |
| `ai-runtime` | Local inference runtime (embeddings and generation) | Introduced in M11, possibly as an optional Compose profile. GPU passthrough to be verified. Runtime **[O]** OQ-29 |

- Volumes: database data, source files, model cache.
- **[R]** Configuration through `appsettings` plus environment variables, with a committed `.env.example` that documents every variable. Secrets are never committed (D-048).
- Same-origin hosting (reverse proxy) or CORS between `web` and `api` is **[O]**, decided in M04. A reverse proxy is only added if needed.
- Excluded from the MVP (D-035): Redis, RabbitMQ, Elasticsearch/OpenSearch, Neo4j, separate vector databases, Kubernetes, microservices.

## 10. Security constraints

- **[A]** Phase 1 is local-first and initially private. The architecture must **not prevent future deployment for multiple users** (D-054). **[R]** The criteria are in INF-18: no single-user assumptions, user-scoped state, and authentication that can be added without redesign.
- **[A]** Authentication and authorization arrive in Phase 2. Until then:
  - **[R]** (R-13) the public API surface is read-only. Import and administrative operations are **not exposed publicly**: local-only binding, CLI, or disabled by configuration (SEC-01).
  - **[R]** imported files are untrusted input: size limits, XML parsing without DTD or external-entity resolution, archive extraction protected against path traversal, nothing executed.
  - **[R]** SQL is always parameterized, including hand-written search SQL.
  - **[R]** secrets come from environment variables or user secrets.
  - **[R]** license-aware exposure: texts whose license forbids public redistribution are flagged, and a public deployment mode can exclude them (OQ-14).
  - **[R]** AI prompt hygiene: source texts and retrieved passages go into prompts as clearly delimited data. Model output is untrusted and rendered as text, never as raw HTML.
- **[A]** Phase 2: authentication, authorization and personal accounts. **[R]** at least two roles (reader, curator/administrator) and personal-data minimization.

## 11. Testing and verification constraints

- **[A]** No unit tests and no unit-test projects (D-019).
- **[A]** Mandatory verification per change: dependency restore, compilation, configuration validation, Docker startup, migration verification, API smoke checks, application startup, functional smoke checks, and language-switching checks for UI work.
- **[A]** Technical verification uses **automated smoke checks**. **Integration tests are allowed** where functionality or data-integrity risks justify them (D-050). "No unit tests" never means "no automated testing".
- **[R]** Smoke checks run as scripts or `.http` files plus health checks. Integration tests run against a real PostgreSQL in Docker, and each one names the risk it covers (INF-12). Candidates: the import pipeline, migrations, alignment, reference resolution.
- **[A]** UI end-to-end tests come in Phase 2 (D-020). Playwright is evaluated in M15.

## 12. Documentation constraints **[A]**

- Root `README.md` and `CLAUDE.md`. Each project (backend, frontend) gets its own pair, and each `CLAUDE.md` requires reading the matching `README.md` first (D-044).
- These documents are the source of truth. Approved decisions change only through [DECISIONS.md](DECISIONS.md).
- Planned additional documents: `docs/SOURCES.md` (M02, delivered as `docs/research/SOURCE_CATALOG.md`), `docs/DOMAIN_MODEL.md` (M03, delivered as `docs/architecture/DOMAIN_MODEL.md` with five companion architecture documents), `docs/ARCHITECTURE.md` (M04).
- The official GitHub repository (§15, D-048) holds the authoritative version of every document.

## 13. Development environment (observed 2026-10-22)

| Item | Observed |
|---|---|
| OS | Windows 11 Pro |
| .NET SDK | 10.0.302 |
| Docker / Compose | 29.2.1 / v5.1.0 |
| Git | 2.53. Repository initialized on `main`; `origin` = `https://github.com/serhii-pitenko-dev/ReligionTexts.git` (D-048). Credential helper: Git Credential Manager. |
| GPU | NVIDIA GeForce RTX 5070 Laptop GPU, 8 GB VRAM |
| CPU / RAM | Intel Core i7-14650HX / about 32 GB |

## 14. Summary of exclusions

| Excluded | Reference |
|---|---|
| MediatR and other third-party mediator libraries | D-007 |
| Unit tests and unit-test projects | D-019 |
| Mandatory paid cloud AI | D-018 |
| Microservices, Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector databases, Kubernetes (MVP) | D-035 |
| RavenDB, MongoDB; Database First; entities generated from a schema | D-081 |
| Helm, message brokers, distributed caches, cloud-specific infrastructure; PostgreSQL and the application in one image or container | D-083 |
| Religious corpora inside migrations or inside the application image | D-082, D-083 |
| More than five production projects without owner approval; separate projects for modules, contracts, the mediator, migrations, importers, workers or shared utilities | D-085 |
| A repository or interface for every entity merely to satisfy a pattern | D-088 |
| A database or DbContext per module; views or schemas only to simulate service boundaries; distributed-consistency mechanisms | D-089 |
| A dedicated migrator image or project; automatic migration at normal API startup | D-092 |
| AI orchestration frameworks without documented need | D-030 |
| Fonts without confirmed redistribution rights | D-037 |
| `DateTime`/`DateOnly` for historical (BCE-capable) dates | §5 |
| Destructive normalization of authentic text | D-027, §7.6 |
| Secrets, credentials, local AI models, downloaded corpora, generated datasets, database files and Docker volumes in Git | D-048, §15 |

## 15. Version control **[A]** (D-048)

- **Git** with **GitHub** hosting. The official repository is `https://github.com/serhii-pitenko-dev/ReligionTexts.git`, default branch `main`, and the local directory is `D:\ReligionTexts`. All future work uses this repository. It is the authoritative history.
- `.gitignore` excludes:
  - .NET build outputs;
  - Visual Studio, VS Code and Rider state;
  - environment-specific configuration (`.env`, local `appsettings`);
  - secrets and credentials (keys, certificates, secrets files);
  - temporary files and caches;
  - local AI model files;
  - downloaded corpora and large generated data;
  - local database storage, dumps and Docker volumes.

  Templates such as `.env.example` and all documentation stay version-controlled.
- **[R]** Before every commit, review the staged files for secrets and large files.
- **[R]** Standing rules, taken from the Prompt 01A setup rules: no `git push --force`, no destructive resets, no history rewriting of shared branches. Never overwrite remote commits. Report authentication or permission problems instead of bypassing them.
- **[R]** Claude commits and pushes when a task asks for it. Git LFS is not planned, because large files do not belong in the repository.
