# Technical Constraints — Religious Texts

**Status:** v1.7: a derived digest since 2026-11-06; each item links its record, and the environment observations moved to backend/README · v1.6 (owner decisions [D-077](history/architecture/ARCHITECTURE_DECISIONS.md#d-077)–[D-084](DECISIONS.md#d-084) and "Simplify the Monolith" [D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085)–[D-097](DECISIONS.md#d-097) recorded; M03 design in [architecture/](history/architecture/DOMAIN_MODEL.md); M04A blueprint baseline and local path noted; database and deployment decisions [D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098)–[D-101](DECISIONS.md#d-101) recorded) · **Last updated:** 2026-11-06
Related: [DECISIONS](DECISIONS.md) · [ARCHITECTURE_DECISIONS](history/architecture/ARCHITECTURE_DECISIONS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md) · [REQUIREMENTS](REQUIREMENTS.md) · [Documentation map](README.md)

## 1. Purpose and legend

This document is a **derived digest**: short reminders of the approved technologies and architectural constraints that bind all implementation, each linked to its record. The records are canonical, with their full wording, qualifications and rationale: [ARCHITECTURE_DECISIONS](history/architecture/ARCHITECTURE_DECISIONS.md) for the 37 architectural decisions, [DECISIONS](DECISIONS.md) for the others. Provisional recommendations ([DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved)), choices without a decision record ([DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)) and open questions ([OPEN_QUESTIONS](OPEN_QUESTIONS.md)) are kept clearly apart from approved items. It contains **no concrete schemas, class designs or project layouts**; those belong to M03 (domain and data model) and M04 (technical architecture). The M03 design is in [docs/architecture/](history/architecture/DOMAIN_MODEL.md): DOMAIN_MODEL, ONION_CQRS_MODULES, PERSISTENCE_DESIGN, TEXT_STORAGE_STRATEGY, PROVENANCE_AND_RIGHTS and DOCKER_DEPLOYMENT. Dated environment observations are in [backend/README](history/backend-README.md#development-environment-dated-observations).

| Marker | Meaning |
|---|---|
| **[A]** | Approved: binding. The linked D-xxx record is canonical |
| **[R]** | Recommended: a proposal that needs owner approval. It cites its R-xx or OQ-xx, or a requirement ID, or it is labelled *unregistered* (below) |
| **[O]** | Open: to be decided. It cites its OQ-xx, or it is labelled *unregistered* |

A section heading marked **[A]** means its core constraint is approved. Mechanisms inside it that Claude proposed are marked **[R]**. Only the owner approves decisions ([D-057](DECISIONS.md#d-057)). This document was reviewed against the brief in Prompt 01A.

**Unnumbered items.** An [R] or [O] item with no R-ID or OQ-ID keeps its place and wording and is marked *(unregistered proposal)* or *(unregistered open point)*: it is recorded only here. Where it repeats a requirement marked *Recommended* in [REQUIREMENTS](REQUIREMENTS.md), that requirement's ID is given instead (for example SEC-05). No ID was created, and a label approves nothing.

## 2. Technology stack

| Technology | Status | Notes |
|---|---|---|
| .NET | **[A]** [D-006](history/architecture/ARCHITECTURE_DECISIONS.md#d-006) | Version **[O]** [OQ-01](OPEN_QUESTIONS.md#oq-01--exact-net-version). Recommendation: **.NET 10 LTS** ([R-01](DECISIONS.md#21-provisional-recommendations-not-approved)). The owner-approved [M04A blueprint](history/architecture/M04_IMPLEMENTATION_BLUEPRINT.md) (§4) uses .NET 10 as the implementation baseline, and the solution targets `net10.0`; no decision entry records it yet ([DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)). Installed SDKs: [backend/README](history/backend-README.md#development-environment-dated-observations). |
| ASP.NET Core (backend API) | **[A]** [D-006](history/architecture/ARCHITECTURE_DECISIONS.md#d-006) | Web API (REST/JSON). Minimal APIs or controllers: **[O]** *(unregistered open point)*, decided in M04; the M04A blueprint (§4) uses Minimal APIs. |
| Blazor (frontend) | **[A]** [D-008](history/architecture/ARCHITECTURE_DECISIONS.md#d-008) | Hosting model **[O]** [OQ-02](OPEN_QUESTIONS.md#oq-02--blazor-hosting-model). Recommendation: standalone WebAssembly ([R-02](DECISIONS.md#21-provisional-recommendations-not-approved)). The owner-approved M04A blueprint (§4–§5) uses standalone WebAssembly **served by the Api** as the implementation baseline; no decision entry records it yet ([DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)). |
| MudBlazor | **[A]** [D-008](history/architecture/ARCHITECTURE_DECISIONS.md#d-008) | Use the latest stable release compatible with the chosen .NET version (verify at bootstrap). Theme is centralized. |
| PostgreSQL | **[A]** [D-003](history/architecture/ARCHITECTURE_DECISIONS.md#d-003), [D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098) | One database dedicated to Religious Texts, not shared with another application ([D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098)). Major version **[O]**, decided at bootstrap; the M04A blueprint baseline is 18. Compatibility with a pgvector release matters only where pgvector is used ([OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing)). |
| pgvector | **[A]** [D-004](history/architecture/ARCHITECTURE_DECISIONS.md#d-004) | Preferred vector solution. **Not required in the initial public database** ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)). Whether the storage of future local AI processing uses it is **[O]** [OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing) ([D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)). |
| PostgreSQL Full-Text Search + `pg_trgm` | **[A]** [D-005](history/architecture/ARCHITECTURE_DECISIONS.md#d-005) | Lexical search, fuzzy and substring matching |
| Docker + Docker Compose | **[A]** [D-022](history/architecture/ARCHITECTURE_DECISIONS.md#d-022) | Local environment. Installed versions: [backend/README](history/backend-README.md#development-environment-dated-observations). |
| Local AI inference | **[A]** [D-018](history/architecture/ARCHITECTURE_DECISIONS.md#d-018) | Runtime **[O]** [OQ-29](OPEN_QUESTIONS.md#oq-29--local-inference-runtime). Models **[O]** [OQ-28](OPEN_QUESTIONS.md#oq-28--hardware-profile-and-ai-model-selection). Ollama is optional ([D-030](history/architecture/ARCHITECTURE_DECISIONS.md#d-030)). Runs as local AI processing on the owner's computer ([D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)); the initial public deployment needs no AI runtime or GPU ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)). |
| Custom Mediator | **[A]** [D-007](history/architecture/ARCHITECTURE_DECISIONS.md#d-007), [D-088](history/architecture/ARCHITECTURE_DECISIONS.md#d-088) | In-house, lightweight, inside `ReligiousTexts.Application`. No MediatR, no other mediator libraries. |
| .NET solution structure | **[A]** [D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085) | Exactly five production projects: Domain, Application, Infrastructure, Api, Web. A sixth needs owner approval. |
| EF Core Code First + Npgsql | **[A]** [D-081](history/architecture/ARCHITECTURE_DECISIONS.md#d-081) | Official Npgsql provider; Fluent API configurations in Infrastructure; EF Core Migrations in Git, reviewed before they are applied; no Database First. Adopts [R-04](DECISIONS.md#21-provisional-recommendations-not-approved). |
| Direct SQL / Dapper for reads | **[A]** [D-079](history/architecture/ARCHITECTURE_DECISIONS.md#d-079) | Permitted for optimized read models. Dapper is added only where it is used (package review, SEC-10). |
| Playwright | Candidate for Phase 2 ([D-020](DECISIONS.md#d-020)) | Evaluate in M15 |

## 3. Backend architecture

### 3.1 Modular monolith **[A]**
- **A straightforward .NET modular monolith, not a microservice-style system packaged inside a monolith** ([D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085)). One deployable backend. No microservices without an explicit, documented requirement ([D-035](history/architecture/ARCHITECTURE_DECISIONS.md#d-035)).
- **[A]** [D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085): **exactly five production projects**: `ReligiousTexts.Domain`, `ReligiousTexts.Application`, `ReligiousTexts.Infrastructure`, `ReligiousTexts.Api`, `ReligiousTexts.Web`. A sixth needs explicit owner approval and a demonstrated need.
- **[A]** [D-077](history/architecture/ARCHITECTURE_DECISIONS.md#d-077), [D-086](history/architecture/ARCHITECTURE_DECISIONS.md#d-086): modules have explicit responsibilities and no circular dependencies, but they are **logical**: folders and namespaces inside the five projects, encapsulated with C# access modifiers and kept clean by code review.
- **[A]** [D-090](history/architecture/ARCHITECTURE_DECISIONS.md#d-090): cross-module calls need not go through the Mediator; cross-module reads need not use views; read-only SQL joins across modules are allowed; restrictions are enforced by explicit application policies.
- *Superseded:* the M03 rules of [R-20](DECISIONS.md#21-provisional-recommendations-not-approved) (contracts via the Mediator only, foreign keys only "downstream to upstream", reads only through published views).
- **Logical areas [R] [R-31](DECISIONS.md#21-provisional-recommendations-not-approved):** Sources, Library, Corpus, Textual History, Ingestion, Search (M10), Analysis (M11) ([ONION_CQRS_MODULES §3](history/architecture/ONION_CQRS_MODULES.md)). They replace the M01 candidate list below, which is kept for the record.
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
- Dependencies point inward only. Domain and Application never reference Infrastructure or ASP.NET Core types. **[A]** [D-078](history/architecture/ARCHITECTURE_DECISIONS.md#d-078): the Domain layer depends on none of EF Core, PostgreSQL, ASP.NET Core, Blazor, Docker, AI SDKs or external data repositories; the Application layer is independent of infrastructure implementations.
- External systems (database, AI runtimes, source repositories, file system) are reached through interfaces defined in Application and implemented in Infrastructure, where an interface adds concrete value ([D-088](history/architecture/ARCHITECTURE_DECISIONS.md#d-088)).
- **[A]** [D-087](history/architecture/ARCHITECTURE_DECISIONS.md#d-087): the layers are the projects. Api is the composition root and Web a presentation project. Onion does not require separate assemblies per feature. The owner allowed provider-independent EF Core types in Application through `IAppDbContext` ([OQ-53](OPEN_QUESTIONS.md#oq-53--may-application-reference-the-provider-independent-ef-core-package), M04A brief; no decision record: [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)).

### 3.3 CQRS **[A]**
- Commands (state changes) and queries (reads) are separate request types with separate handlers.
- **[A]** [D-079](history/architecture/ARCHITECTURE_DECISIONS.md#d-079): queries may use optimized read models, direct SQL or Dapper; complex read-only queries do not load full aggregates. **[R]** *(unregistered proposal)* Commands go through the domain model.
- One primary database is used ([D-003](history/architecture/ARCHITECTURE_DECISIONS.md#d-003)). **[A]** [D-079](history/architecture/ARCHITECTURE_DECISIONS.md#d-079): CQRS here means a separation in code, not separate read/write databases, event sourcing, message brokers or microservices.
- **[A]** [D-088](history/architecture/ARCHITECTURE_DECISIONS.md#d-088): no repositories or interfaces for every entity merely to satisfy a pattern; EF Core is the persistence abstraction; specialized interfaces only where they add concrete value.

### 3.4 Custom Mediator **[A]**
- Required capabilities: request/response dispatch (commands and queries), and handler resolution through the .NET DI container (`IServiceProvider`). **[A]** [D-080](history/architecture/ARCHITECTURE_DECISIONS.md#d-080) adds: cancellation tokens and predictable exception propagation; no unnecessary middleware, reflection frameworks or abstractions. Design: [ONION_CQRS_MODULES §6](history/architecture/ONION_CQRS_MODULES.md).
- Optional, only when a concrete need appears: a small pipeline for cross-cutting behaviors (for example validation or logging), and handler registration helpers (assembly scanning or explicit registration).
- Out of scope unless justified: notifications and publish/subscribe, streaming requests, pre/post processors, and anything else from MediatR's broader feature set.
- **[A]** [D-088](history/architecture/ARCHITECTURE_DECISIONS.md#d-088): the Mediator handles CQRS use cases. It is not a mandatory message bus between classes; ordinary C# service interfaces are used when needed. It lives in `ReligiousTexts.Application` ([D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085)).
- **Forbidden:** MediatR and any other third-party mediator package.

### 3.5 Feature organization **[R]** (R-03)
Use vertical slices (feature folders such as `Works/GetWorkDetails`, `Search/SearchByReference`) **within** the Onion layers, so each use case's command or query, handler, validator and DTOs sit together. Onion dependency rules still apply. The owner has marked this as a recommendation, not an approved requirement. Since [D-086](history/architecture/ARCHITECTURE_DECISIONS.md#d-086) the feature folders sit inside the area folders of the five projects ([ONION_CQRS_MODULES §2.3](history/architecture/ONION_CQRS_MODULES.md)).

### 3.6 API conventions **[R]**, finalized in M04

Two of these bullets are registered: [R-16](DECISIONS.md#21-provisional-recommendations-not-approved) (the OpenAPI document) and [OQ-03](OPEN_QUESTIONS.md#oq-03--api-contract-sharing) (contract sharing). The other three have neither and are *unregistered proposals*; server-side pagination of passages is also requirement RDR-02, and keeping database keys out of public identifiers is also LIB-07.

- REST/JSON over HTTP, with an OpenAPI document as the explicit contract ([R-16](DECISIONS.md#21-provisional-recommendations-not-approved)).
- Errors as RFC 9457 Problem Details.
- Server-side pagination for passages, work lists and search results.
- Stable, human-readable keys in URLs for works, text versions and passages. Database surrogate keys are not part of public URLs.
- Contract sharing between backend and Blazor (shared DTO assembly or generated client) is **[O]** [OQ-03](OPEN_QUESTIONS.md#oq-03--api-contract-sharing).

## 4. Frontend architecture

- **[A]** Separate application from the backend ([D-021](history/architecture/ARCHITECTURE_DECISIONS.md#d-021)). It talks to the backend **only** through the API contracts. No direct database access, no backend domain logic in components.
- **[A]** Blazor + MudBlazor with a **centralized design system**: one theme definition (palette, typography, spacing) and reusable components for recurring UI (passage view, metadata panel, language badge, state panels, AI-content container).
- **[A]** Localization from the first functional UI implementation (see §5).
- **[A]** Before authentication, theme and language preferences are preserved locally and persist across navigation, refreshes and sessions ([D-042](DECISIONS.md#d-042)). **[R]** Use browser local storage ([R-17](DECISIONS.md#21-provisional-recommendations-not-approved)). The mechanism is decided in M04 ([OQ-19](OPEN_QUESTIONS.md#oq-19--persistence-and-sync-of-preferences)). *As built (note of 2026-11-09):* the M05 frontend uses `localStorage` (`wwwroot/js/preferences.js`). OQ-19 stays open, so this is the implementation, not a recorded decision.
- **[A]** Localization is mandatory from the first functional UI implementation, including the interactive M05 prototype ([D-055](DECISIONS.md#d-055)).
- **[R]** The reading context (work, text version, selected passage) is URL-addressable ([R-12](DECISIONS.md#21-provisional-recommendations-not-approved)), so deep links work and a culture-change reload (if the hosting model needs one) keeps the context.
- **[O]** Hosting model ([OQ-02](OPEN_QUESTIONS.md#oq-02--blazor-hosting-model)). Implementation baseline: standalone WebAssembly served by the Api ([M04A blueprint §5](history/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#5-blazor-hosting-and-api-integration)). The options as compared before M04:

| Option | Pros | Cons |
|---|---|---|
| **Standalone Blazor WebAssembly** (recommended) | Strict API boundary; static hosting; direct access to local storage at startup (no theme or language flicker); no server state per user | Larger first download; changing culture needs an app reload (standard .NET pattern) |
| Blazor Web App, Interactive Server | Fast first render; easy debugging | Server memory and a SignalR circuit per user; latency-sensitive; the frontend server could be tempted to bypass the API |
| Blazor Web App, WebAssembly or Auto with prerendering | Fast first paint plus client interactivity | Highest complexity; local-storage preferences are not available during prerender, so theme and language can flicker |

## 5. Localization constraints **[A]**

- UI cultures: `en`, `uk`, `ru` ([D-012](DECISIONS.md#d-012)). Adding a culture must only require adding resources and registering the culture.
- Standard .NET mechanisms: `.resx` resource files, `IStringLocalizer<T>`, `CultureInfo` ([D-017](history/architecture/ARCHITECTURE_DECISIONS.md#d-017)). No hardcoded user-facing strings in components.
- Resource keys are semantic (for example `Reader.SelectVersion`), not English sentences. Resources are centralized and grouped by feature area, plus a shared resource for common terms **[R]** *(unregistered proposal)*.
- **Three separate content types:**

| Type | Storage | Mechanism |
|---|---|---|
| UI strings | Frontend `.resx` | `IStringLocalizer` |
| Localized bibliographic metadata (tradition names, work titles, descriptions, timeline labels) | Database, per language, with origin and fallback information | Domain and API |
| Religious text translations | Database as separate text versions with provenance and license | Library domain |

- Language tags use **BCP 47** (for example `en`, `uk`, `ru`, `grc`, `hbo`, `pi`, `sa-Deva`). Script subtags are used where the script matters.
- Culture-sensitive formatting (numbers, modern dates) uses the UI culture. **Historical dates must not use `DateTime`/`DateOnly`**, which cannot represent BCE years. A custom historical date model is required ([OQ-10](OPEN_QUESTIONS.md#oq-10--historical-date-representation), [R-07](DECISIONS.md#21-provisional-recommendations-not-approved)).
- Mixed-direction text: every text container carries `lang` and `dir` (`rtl` for Hebrew, Aramaic, Syriac and similar), or `dir="auto"` where the content is mixed, inside the LTR UI.
- How culture persists and is applied depends on the hosting model ([OQ-19](OPEN_QUESTIONS.md#oq-19--persistence-and-sync-of-preferences)). For WebAssembly: read local storage before the app starts, set `CultureInfo.DefaultThreadCurrentCulture`/`DefaultThreadCurrentUICulture`, and reload on change while keeping the URL. *As built (note of 2026-11-09):* the standalone WebAssembly frontend does this with `localStorage` key `rt.ui-culture`; OQ-19 stays open.

## 6. AI constraints

### 6.1 Principles **[A]**
- Core features run with **local inference**. Paid cloud AI is never mandatory ([D-018](history/architecture/ARCHITECTURE_DECISIONS.md#d-018)). *Note:* the brief does not prohibit optional cloud providers. None are planned, and adding one needs owner approval ([D-057](DECISIONS.md#d-057)).
- **Phase 1 AI scope:** explanations of **relationships between passages** ([D-056](DECISIONS.md#d-056)). The conversational Research Assistant is Phase 3.
- **Explanation localization ([D-049](DECISIONS.md#d-049)):** where practical, keep apart language-independent structured results, evidence references, human-readable explanations and their localized representations. Explanations do not have to be generated in every UI language during analysis. **[R]** Localize on demand with persistent caching ([R-18](DECISIONS.md#21-provisional-recommendations-not-approved)). **[O]** That recommendation must be reconciled with a public server that has no AI runtime ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099), [D-101](DECISIONS.md#d-101), [OQ-31](OPEN_QUESTIONS.md#oq-31--ai-output-and-response-language)). Pre-generating explanations locally is a candidate, not a decision.
- AI-generated translations are never presented as authentic published translations ([D-029](DECISIONS.md#d-029), Rule 21).
- **Evidence first** ([D-058](DECISIONS.md#d-058)): prompts and output checks make sure AI never declares which religion is true, never tells users what to believe, and never states unsupported conclusions as facts (INT-09). In textual comparisons, AI follows TXH-03: absence is not removal, older is not original, and transmission is not linear. AI never scores translation accuracy (TRA-02).
- AI sits behind **application-level interfaces** ([D-030](history/architecture/ARCHITECTURE_DECISIONS.md#d-030)). Conceptual ports: *embedding generation*, *semantic candidate retrieval*, *passage relationship analysis*, *research answer generation*. Concrete interfaces are designed in M04 and M11.
- No AI orchestration frameworks (for example Semantic Kernel or LangChain-style stacks) without a documented need. A thin abstraction such as `Microsoft.Extensions.AI` may be evaluated for **infrastructure adapters only** **[O]** ([OQ-29](OPEN_QUESTIONS.md#oq-29--local-inference-runtime)). Application ports remain project-owned.
- AI never writes to authentic source text. AI output is stored as **derived, labeled, versioned data** with provenance (model ID and version, configuration, prompt or method version, input passages and text versions, timestamp, run ID).

### 6.2 Analysis pipeline **[A]** (conceptual)
Import and validate → normalize and segment (originals preserved) → generate embeddings → index in pgvector → retrieve candidates → evaluate and classify → explain → persist results with provenance → expose through the API.
Large-scale steps run as **background jobs** (§8). Results are persisted and re-run when models or configurations change. **[R]** *(unregistered proposal)* Old results are marked as superseded, not overwritten.
**[A] Where the steps run ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099), [D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)):** embedding generation, vector indexing, candidate retrieval, classification and explanation run as **local AI processing** on the owner's computer. Its own storage may hold the embeddings and intermediate results; the storage technology is open ([OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing)), with pgvector as the preferred vector solution ([D-004](history/architecture/ARCHITECTURE_DECISIONS.md#d-004)). The prepared results are then **published** to the public Religious Texts database ([OQ-56](OPEN_QUESTIONS.md#oq-56--publication-of-prepared-analysis-results-to-the-public-database)), which exposes them through the API without embeddings, vector indexes or an AI runtime.

### 6.3 Embeddings **[A]** / details **[R]**
- **[A]** Multilingual embeddings. Model identifier and version are stored with every vector. Reindexing after a model change is supported. Multiple embedding configurations are allowed where justified.
- **[R]** *(unregistered proposal)* An *embedding configuration* = model, version, dimension, input preparation (text version, analysis-unit strategy, normalization) and distance metric. Vectors from different configurations are never compared.
- **[R]** *(unregistered proposal)* Analysis units can be **passage ranges or context windows**, not only single verses ([D-026](DECISIONS.md#d-026)). The unit strategy is part of the configuration.
- **[R]** *(unregistered proposal)* pgvector index type (HNSW or IVFFlat) and storage type are chosen in M11. Check pgvector's index dimension limits against the chosen model at that time.
- Constraint to keep in mind: most multilingual embedding models have **limited or untested quality for ancient languages**. That covers the Phase 1 originals (Koine Greek, Coptic, Pali, Classical Chinese, Sanskrit, Gāndhārī) and, in Phase 2, Biblical Hebrew and Aramaic. M11 must evaluate this before relying on cross-language similarity for originals, for example between Pali discourses and Chinese Āgamas.

### 6.4 Hardware context (observed 2026-10-22)
NVIDIA GeForce RTX 5070 Laptop GPU (8 GB VRAM), Intel Core i7-14650HX, about 32 GB RAM, Windows 11. This allows GPU-accelerated multilingual embedding models and, as an estimate to validate in M11/M12, quantized generation models of about 7–9B parameters fully on the GPU. Larger models would partly offload to the CPU and run much slower. GPU access from Docker on Windows needs WSL 2 GPU support, which is verified in M06 or M11. AI processing runs on the owner's local computer ([D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)); the public deployment needs no GPU ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)).

## 7. Data and storage constraints

### 7.1 PostgreSQL **[A]**
- One primary database for the MVP. It holds traditions, canons, collections, works, text versions, segments, references, historical metadata, provenance, licensing, textual and semantic relationships, AI results and their metadata, job records, and later accounts and preferences.
- **[A]** [D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098): **one PostgreSQL database dedicated to Religious Texts**, not shared with another application, in its own container; its deployment configuration belongs under `backend/`.
- **[A]** [D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099), [D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100): the AI results it holds are the **published, prepared results**; the data of future local AI processing may live in that processing's own storage ([OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing)).
- Versioned, reviewable schema migrations, verified against a fresh database and against an upgraded one **[R]** *(unregistered proposal)*.
- **[A]** [D-089](history/architecture/ARCHITECTURE_DECISIONS.md#d-089): **one PostgreSQL instance, one logical database, one initial EF Core DbContext.** No database, DbContext or schema per module by rule. **[R]** [R-33](DECISIONS.md#21-provisional-recommendations-not-approved): a single `public` schema ([PERSISTENCE_DESIGN §3–§4](history/architecture/PERSISTENCE_DESIGN.md)). *Superseded:* [R-21](DECISIONS.md#21-provisional-recommendations-not-approved)'s schema per module.
- **[A]** [D-091](history/architecture/ARCHITECTURE_DECISIONS.md#d-091): `text` for ordinary segments; `jsonb` only where structured source content requires it.
- **[A]** [D-082](history/architecture/ARCHITECTURE_DECISIONS.md#d-082): schema migrations are separate from religious-text ingestion; corpora are never embedded in migrations.
- Required extensions: `pg_trgm` ([D-005](history/architecture/ARCHITECTURE_DECISIONS.md#d-005)). `vector` (pgvector) is **not required in the initial public database** ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)); it is needed only where vectors are stored ([OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing)). `unaccent` or custom normalization functions are **[R]** *(unregistered proposal)* for diacritic-insensitive search.

### 7.2 Vector search **[A]**
- pgvector is the preferred vector solution ([D-004](history/architecture/ARCHITECTURE_DECISIONS.md#d-004)). **It is not part of the initial public database** ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)): embeddings and vector indexes belong to future local AI processing ([D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)), whose storage technology and structure are **[O]** [OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing). Nothing of it is created at the current stage.
- Embedding storage stays **logically separate** from authentic text content ([D-027](history/architecture/ARCHITECTURE_DECISIONS.md#d-027)). **[R]** *(unregistered proposal)* Use dedicated tables. Each embedding links to the analysis unit (segment or passage range in a specific text version revision) and to its embedding configuration.
- A separate vector database requires a documented, measured need: pgvector shown to be insufficient at the actual corpus size after proper indexing ([D-035](history/architecture/ARCHITECTURE_DECISIONS.md#d-035), [D-081](history/architecture/ARCHITECTURE_DECISIONS.md#d-081)).

### 7.3 Full-text and trigram search **[A]**
- PostgreSQL FTS (`tsvector`/`tsquery`) uses language-specific configurations where PostgreSQL provides them. Elsewhere it uses the `simple` configuration plus custom normalization. `pg_trgm` covers fuzzy, substring and partial matches.
- Known limitations, to verify in M10:
  - Built-in stemmers cover many modern languages, including English and Russian. A **Ukrainian** configuration is not believed to be built in and may need an additional dictionary (verify).
  - Ancient languages have **no built-in stemming**. Phase 1: Koine Greek, Coptic, Pali, Sanskrit, Gāndhārī, Classical Chinese. Phase 2: Biblical Hebrew, Aramaic.
  - Classical Chinese has no word separators, so tokenization needs special handling.
  - Witness transcriptions contain scribal abbreviations, uncertain letters and lacunae. Search must run on derived forms and must never treat a lacuna as a match or a non-match.
- Normalized forms are **derived** columns or indexes and never replace authentic text. Examples: case folding; removing Greek accents and breathings; final-sigma folding; removing Coptic supralinear strokes; romanization-insensitive Pali and Sanskrit matching; removing Hebrew vowel points and cantillation (Phase 2); Unicode normalization.
- Lemma-based search for original languages relies on morphological datasets where available ([OQ-20](OPEN_QUESTIONS.md#oq-20--ancient-language-processing)).
- Search strategies (reference, exact, phrase, language-aware lexical, semantic, hybrid) sit behind application-level abstractions **[A]**.

### 7.4 Graph relationships **[A]**
- Relationships are stored as relational data (adjacency tables). Recursive CTEs handle path queries ([D-033](history/architecture/ARCHITECTURE_DECISIONS.md#d-033)).
- Criteria for reconsidering specialized graph storage (documented, not planned):
  - interactive multi-hop traversals (three or more hops) over large relationship sets that PostgreSQL cannot serve fast enough after indexing;
  - interactive graph algorithms (centrality, community detection, influence paths) becoming a core feature, such as in Phase 3 concept networks;
  - a relationship volume in the tens of millions with traversal-heavy UI.
- Even then, evaluate the alternatives first: precomputed results, in-process graph computation on extracted subgraphs, or a PostgreSQL graph extension (for example Apache AGE). A separate graph database needs a decision record.

### 7.5 File storage **[A]**
- Large source files, manuscript images, PDFs and original import files **may be stored outside PostgreSQL**, preferably in local file storage or a Docker volume ([D-034](history/architecture/ARCHITECTURE_DECISIONS.md#d-034)).
- **There is no manuscript image viewer in Phases 1–3** ([D-066](DECISIONS.md#d-066)). Manuscript images are not an import target. Witness records hold **external archive links** for verification, and machine-readable transcriptions have priority.
- Each stored file keeps its identity, origin, content hash (where appropriate), import metadata, licensing information and links to database records ([D-034](history/architecture/ARCHITECTURE_DECISIONS.md#d-034)). **[R]** *(unregistered proposal)* The record holds the storage path, original file name, source repository, URL, retrieval timestamp, source version or commit, **SHA-256 hash**, size, media type, license reference, import job and linked text versions.
- The architecture allows later migration to object storage ([D-034](history/architecture/ARCHITECTURE_DECISIONS.md#d-034)). **[R]** *(unregistered proposal)* File access goes through an application-level file store port, so S3-compatible storage can replace local storage.
- AI model weights live in the inference runtime's own volume. Source files, model weights, corpora, database files and volumes are never committed to Git ([D-048](DECISIONS.md#d-048)).

### 7.6 Source integrity and derived data **[A]**
- The original import file is kept unchanged (§7.5). Extracting text from it (XML/TEI/JSON/HTML parsing, segmentation) is a **documented, versioned transformation**.
- The authentic segment text is stored as extracted, without destructive changes. In particular, **Unicode normalization is not applied to authoritative text**, because normalization can reorder combining marks (for example in pointed Hebrew). NFC/NFD and other forms are derived data.
- **Witness transcription markup** is preserved as structured data ([D-063](DECISIONS.md#d-063), IMP-11). That covers lacunae, damaged or uncertain letters, editorial supplements, scribal corrections and physical locators (folio or page, column, line). It is never flattened into plain text, because attestation statuses depend on it. **[R]** The concrete representation is decided in M03 (its proposal: [R-34](DECISIONS.md#21-provisional-recommendations-not-approved)).
- Derived data can always be regenerated from authentic text plus configuration: normalized forms, search vectors, trigram indexes, embeddings, AI results, character counts, derived attestation statuses.
- **[R]** (IMP-06) Re-importing a newer upstream version creates a new **text version revision**. Stable identifiers keep their meaning. AI results reference the exact revision they were computed from.

## 8. Background processing **[A]**

- Background work starts **inside the modular monolith** ([D-032](history/architecture/ARCHITECTURE_DECISIONS.md#d-032)). **[R]** ([R-05](DECISIONS.md#21-provisional-recommendations-not-approved), [R-37](DECISIONS.md#21-provisional-recommendations-not-approved)) Implement it as hosted services.
- Required properties:
  - durable job records in PostgreSQL;
  - states (queued, running, succeeded, failed, cancelled) and progress reporting;
  - retries with backoff and error details for failures;
  - **recovery after restart**. **[R]** *(unregistered proposal)* Jobs left "running" by a stopped process are found through lease or heartbeat expiry and re-queued;
  - idempotent steps where possible.
- Job types: text import, embedding generation, semantic analysis, reindexing, reanalysis after model changes. **[A]** [D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100): embedding generation, semantic analysis, reindexing and reanalysis run as **local AI processing** on the owner's computer, as background or batch work. Their job state may live in that processing's own storage ([OQ-55](OPEN_QUESTIONS.md#oq-55--storage-and-hosting-of-future-local-ai-processing)). How local processing is hosted is not decided; [D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085) and [D-092](history/architecture/ARCHITECTURE_DECISIONS.md#d-092) still apply.
- Mechanism **[O]** [OQ-05](OPEN_QUESTIONS.md#oq-05--background-job-mechanism). Recommendation ([R-05](DECISIONS.md#21-provisional-recommendations-not-approved)): a project-owned job table, claimed with `SELECT … FOR UPDATE SKIP LOCKED` and processed by `BackgroundService` workers. A third-party job library is a new dependency that needs a decision record.
- If background load hurts API responsiveness, the same backend image may run a second time in a worker mode sharing the database. (Inference and analysis do not run on the public server, [D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099), [D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100).) That is still a modular monolith, and it needs a decision record. A separate worker **project** would be a sixth production project and needs owner approval ([D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085)).
- **[A]** [D-093](history/architecture/ARCHITECTURE_DECISIONS.md#d-093): background jobs are created only when needed; the first is the checkpointed, idempotent import in M08 (**[R]** [R-37](DECISIONS.md#21-provisional-recommendations-not-approved)).

## 9. Infrastructure and Docker Compose **[A]**

**[A]** [D-083](history/architecture/ARCHITECTURE_DECISIONS.md#d-083): the application and PostgreSQL run in **separate containers from separate images**; the application reaches the database by Compose service name; a dedicated persistent volume holds the database, and a volume is not a backup. Design: [DOCKER_DEPLOYMENT](history/architecture/DOCKER_DEPLOYMENT.md).

**[A]** [D-092](history/architecture/ARCHITECTURE_DECISIONS.md#d-092): one backend application image and one PostgreSQL/pgvector image with one data volume; a one-off migration process may use the backend image; no automatic migration at normal API startup.

**[A]** [D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098), [D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099) (2026-10-25): the PostgreSQL container holds **one database dedicated to Religious Texts** (§7.1), and the **PostgreSQL deployment configuration belongs under `backend/`**. The initial public deployment does **not require pgvector**, so the "PostgreSQL/pgvector image" of [D-083](history/architecture/ARCHITECTURE_DECISIONS.md#d-083) and [D-092](history/architecture/ARCHITECTURE_DECISIONS.md#d-092) is no longer a pgvector requirement; the image is **[O]** [OQ-54](OPEN_QUESTIONS.md#oq-54--postgresql-image-and-deployment-files-of-the-application-database).

**[A]** [D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099): the intended future public deployment is a **low-cost European virtual machine** that requires no AI inference runtime, GPU, embeddings, vector indexes or pgvector. No hosting provider is selected. Details: [DOCKER_DEPLOYMENT §10–§11](history/architecture/DOCKER_DEPLOYMENT.md#10-future-public-deployment-a-d-099).

**[R]** Planned services ([R-36](DECISIONS.md#21-provisional-recommendations-not-approved)):

| Service (planned) | Purpose | Notes |
|---|---|---|
| `postgres` | The dedicated Religious Texts database ([D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098)), with `pg_trgm` | A separate PostgreSQL image and a dedicated persistent volume **[A]** [D-083](history/architecture/ARCHITECTURE_DECISIONS.md#d-083); image **[O]** [OQ-54](OPEN_QUESTIONS.md#oq-54--postgresql-image-and-deployment-files-of-the-application-database); exact tag pinned in blueprint step 6 |
| `migrate` | One-off run of the backend image's `migrate` command | **[A]** [D-092](history/architecture/ARCHITECTURE_DECISIONS.md#d-092): no separate project or image; exits after applying migrations |
| `api` | ASP.NET Core backend, including background workers | Health endpoints |
| `web` | Blazor frontend | Static file hosting if standalone WebAssembly ([R-02](DECISIONS.md#21-provisional-recommendations-not-approved)) |
| `ai-runtime` | Local inference runtime (embeddings and generation) | Introduced in M11, possibly as an optional Compose profile. GPU passthrough to be verified. Runtime **[O]** [OQ-29](OPEN_QUESTIONS.md#oq-29--local-inference-runtime). **Local AI processing only** ([D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100)); never part of the initial public deployment ([D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099)) |

- Volumes: database data, source files, model cache (local AI processing only).
- **[R]** (INF-09) Configuration through `appsettings` plus environment variables, with a committed `.env.example` that documents every variable. Secrets are never committed ([D-048](DECISIONS.md#d-048)).
- Same-origin hosting (reverse proxy) or CORS between `web` and `api` is **[O]** *(unregistered open point)*, decided in M04; the M04A blueprint baseline serves the app from the same origin, with no CORS ([OQ-02](OPEN_QUESTIONS.md#oq-02--blazor-hosting-model), [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record)). A reverse proxy is only added if needed.
- Excluded from the MVP ([D-035](history/architecture/ARCHITECTURE_DECISIONS.md#d-035)): Redis, RabbitMQ, Elasticsearch/OpenSearch, Neo4j, separate vector databases, Kubernetes, microservices.

## 10. Security constraints

- **[A]** Phase 1 is local-first and initially private. The architecture must **not prevent future deployment for multiple users** ([D-054](history/architecture/ARCHITECTURE_DECISIONS.md#d-054)). **[R]** The criteria are in INF-18: no single-user assumptions, user-scoped state, and authentication that can be added without redesign.
- **[A]** Authentication and authorization arrive in Phase 2. Until then:
  - **[R]** ([R-13](DECISIONS.md#21-provisional-recommendations-not-approved)) the public API surface is read-only. Import and administrative operations are **not exposed publicly**: local-only binding, CLI, or disabled by configuration (SEC-01).
  - **[R]** (SEC-05) imported files are untrusted input: size limits, XML parsing without DTD or external-entity resolution, archive extraction protected against path traversal, nothing executed.
  - **[R]** (SEC-03) SQL is always parameterized, including hand-written search SQL.
  - **[R]** (SEC-02) secrets come from environment variables or user secrets.
  - **[R]** (SEC-04) license-aware exposure: texts whose license forbids public redistribution are flagged, and a public deployment mode can exclude them ([OQ-14](OPEN_QUESTIONS.md#oq-14--licensing-policy-and-deployment-mode)).
  - **[R]** (SEC-06) AI prompt hygiene: source texts and retrieved passages go into prompts as clearly delimited data. Model output is untrusted and rendered as text, never as raw HTML.
- **[A]** Phase 2: authentication, authorization and personal accounts. **[R]** at least two roles, reader and curator/administrator (SEC-08), and personal-data minimization (SEC-09).

## 11. Testing and verification constraints

- **[A]** Permanent unit tests are allowed ([D-141](DECISIONS.md#d-141)).
- **[A]** Mandatory verification per change: dependency restore, compilation, configuration validation, Docker startup, migration verification, API smoke checks, application startup, functional smoke checks, and language-switching checks for UI work.
- **[A]** Technical verification uses **automated smoke checks**. **Integration tests are allowed** where functionality or data-integrity risks justify them ([D-050](DECISIONS.md#d-050)).
- **[R]** Smoke checks run as scripts or `.http` files plus health checks. Integration tests run against a real PostgreSQL in Docker, and each one names the risk it covers (INF-12). Candidates: the import pipeline, migrations, alignment, reference resolution.
- **[A]** UI end-to-end tests come in Phase 2 ([D-020](DECISIONS.md#d-020)). Playwright is evaluated in M15.

## 12. Documentation constraints **[A]**

- Root `README.md` and `CLAUDE.md`; backend and frontend each have a `README.md`. Agent rules are in `.claude/policy.md` and `.claude/rules/` ([D-142](DECISIONS.md#d-142)).
- New architecture decisions are recorded in [adr/](adr/README.md), feature decisions in `specs/` ([D-143](DECISIONS.md#d-143)).
- These documents are the source of truth. Approved decisions change only through [DECISIONS.md](DECISIONS.md).
- The additional documents planned here earlier: `docs/SOURCES.md` (M02) was delivered as `docs/research/SOURCE_CATALOG.md`, and `docs/DOMAIN_MODEL.md` (M03) as `docs/architecture/DOMAIN_MODEL.md` with five companion architecture documents. `docs/ARCHITECTURE.md` (M04) does not exist; the architecture records and designs are in `docs/architecture/`, including [ARCHITECTURE_DECISIONS](history/architecture/ARCHITECTURE_DECISIONS.md) and the [M04 blueprint](history/architecture/M04_IMPLEMENTATION_BLUEPRINT.md). The [documentation map](README.md) gives every Markdown file's responsibility.
- The official GitHub repository (§15, [D-048](DECISIONS.md#d-048)) holds the authoritative version of every document.

## 13. Development environment (observed 2026-10-22)

Moved on 2026-11-06, unchanged and not checked again, to [backend/README](history/backend-README.md#development-environment-dated-observations), the one home of the dated environment observations. §6.4 keeps the hardware facts that bound local AI processing.

## 14. Summary of exclusions

| Excluded | Reference |
|---|---|
| MediatR and other third-party mediator libraries | [D-007](history/architecture/ARCHITECTURE_DECISIONS.md#d-007) |
| Mandatory paid cloud AI | [D-018](history/architecture/ARCHITECTURE_DECISIONS.md#d-018) |
| Microservices, Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector databases, Kubernetes (MVP) | [D-035](history/architecture/ARCHITECTURE_DECISIONS.md#d-035) |
| RavenDB, MongoDB; Database First; entities generated from a schema | [D-081](history/architecture/ARCHITECTURE_DECISIONS.md#d-081) |
| Helm, message brokers, distributed caches, cloud-specific infrastructure; PostgreSQL and the application in one image or container | [D-083](history/architecture/ARCHITECTURE_DECISIONS.md#d-083) |
| Religious corpora inside migrations or inside the application image | [D-082](history/architecture/ARCHITECTURE_DECISIONS.md#d-082), [D-083](history/architecture/ARCHITECTURE_DECISIONS.md#d-083) |
| More than five production projects without owner approval; separate projects for modules, contracts, the mediator, migrations, importers, workers or shared utilities | [D-085](history/architecture/ARCHITECTURE_DECISIONS.md#d-085) |
| A repository or interface for every entity merely to satisfy a pattern | [D-088](history/architecture/ARCHITECTURE_DECISIONS.md#d-088) |
| A database or DbContext per module; views or schemas only to simulate service boundaries; distributed-consistency mechanisms | [D-089](history/architecture/ARCHITECTURE_DECISIONS.md#d-089) |
| A dedicated migrator image or project; automatic migration at normal API startup | [D-092](history/architecture/ARCHITECTURE_DECISIONS.md#d-092) |
| A database shared with another application; `religiontexts` or `aibridge` schemas for a shared database; PostgreSQL inside the API process or the application container; a separate infrastructure repository | [D-098](history/architecture/ARCHITECTURE_DECISIONS.md#d-098) |
| An AI inference runtime, GPU, embeddings, vector indexes, pgvector or a continuous connection to the owner's home computer as requirements of the initial public deployment | [D-099](history/architecture/ARCHITECTURE_DECISIONS.md#d-099) |
| Creating the local AI database or any vector storage at the current implementation stage | [D-100](history/architecture/ARCHITECTURE_DECISIONS.md#d-100) |
| AI orchestration frameworks without documented need | [D-030](history/architecture/ARCHITECTURE_DECISIONS.md#d-030) |
| Fonts without confirmed redistribution rights | [D-037](DECISIONS.md#d-037) |
| `DateTime`/`DateOnly` for historical (BCE-capable) dates | §5 |
| Destructive normalization of authentic text | [D-027](history/architecture/ARCHITECTURE_DECISIONS.md#d-027), §7.6 |
| Secrets, credentials, local AI models, downloaded corpora, generated datasets, database files and Docker volumes in Git | [D-048](DECISIONS.md#d-048), §15 |

## 15. Version control **[A]** (D-048)

- **Git** with **GitHub** hosting. The official repository is `https://github.com/serhii-pitenko-dev/ReligionTexts.git`, default branch `main`, and the local directory is `D:\Development\ReligionTexts` ([D-048](DECISIONS.md#d-048) records the earlier path, `D:\ReligionTexts`). All future work uses this repository. It is the authoritative history.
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
- **[R]** *(unregistered proposal)* Before every commit, review the staged files for secrets and large files.
- **[R]** *(unregistered proposal)* Standing rules, taken from the Prompt 01A setup rules: no `git push --force`, no destructive resets, no history rewriting of shared branches. Never overwrite remote commits. Report authentication or permission problems instead of bypassing them.
- **[R]** *(unregistered proposal)* Claude commits and pushes when a task asks for it. Git LFS is not planned, because large files do not belong in the repository.
