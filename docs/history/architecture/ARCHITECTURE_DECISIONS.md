# Architecture Decisions — ReligionTexts

**Created:** 2026-11-06, in the documentation migration (Bridge run 20261106-002, step 1; updated in step 2) · Related: [Decision register](../DECISIONS.md) · [Open questions](../OPEN_QUESTIONS.md) · [Documentation map](../README.md)

This file holds the full records of the **37 owner decisions that are architectural**: they fix the system structure, a technology or library mechanism, persistence or storage, the deployment topology, an integration boundary or a cross-cutting technical quality. The other 66 decisions keep their full records in [DECISIONS.md](../DECISIONS.md), which remains the index of all 103 D-IDs. Grouping the records in one file does not merge their approvals: each record keeps its own status and source.

*Count update (2026-12-24):* the file now holds **41** architectural records: the 37 above, D-122 (2026-12-08), and D-127, D-135 and D-136 (2026-12-24). The register indexes 140 D-IDs.

These records follow the [rules of the decision register](../DECISIONS.md#rules). Only the owner approves decisions. A decision is never edited silently: a change is a new decision that supersedes the old one.

> **Migration note (2026-11-06).** Step 1 of the migration copied these 37 records from DECISIONS.md, field by field. Step 2 replaced their rows in DECISIONS.md with index entries that point here and repeat no field. These are now the only full records of the 37 decisions.

## How the records were made

Each record was extracted by a script from its row in [DECISIONS.md §1](../DECISIONS.md#1-approved-decisions) as the register stood before the migration (its snapshot of 2026-11-06), not retyped. That row is now an index entry that points here.

| DECISIONS.md §1 column | Record field |
|---|---|
| Decision | **Decision** |
| Category | **Category** |
| Rationale | **Rationale** |
| Status | **Status** |
| Source | **Source** |

- **Bold fields are the register text.** Each is the table cell with its surrounding spaces removed. Apart from the one link mapping below, nothing else is changed: the same characters, the same Markdown and inline HTML (such as `<br>•`), and no Unicode normalization. The fields keep the column order.
- **One declared mechanical mapping:** a relative link target inside a field is rebased from `docs/` to `docs/architecture/`, so that it points to the same file and section. Its link text is unchanged. This affects one link, in D-098 (`architecture/M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices` becomes `M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices`). The comparison with the register applies the same mapping.
- **Italic fields are navigation,** computed from the register and adding no authority:
  - *Recorded in the register:* the first entry of the [change log](../DECISIONS.md#3-change-log) that names the ID. It is the date the entry was recorded, not an approval date.
  - *Later change-log entries:* the other change-log entries that name the ID, by date and reason.
  - *Owner decision date:* given only where the register's Rules state the date of the record's source (OD-SC, OD-SM, OD-DB, OD-RT). Otherwise it is "not stated in the register".
  - *Decisions named in this record* and *Named by:* D-IDs that appear in the record's own text, and the records whose text names it. These are mentions, not relations. A relation such as "refined by" or "supersedes" exists only where the record's text says so, usually in its Status.
- The Source codes (for example "§7.1" for the brief, "P03A", "OD-SM §8") are explained in the register's [Rules](../DECISIONS.md#rules).

**Architecture choices without a D-ID.** Some architecture choices are evidenced in other documents but have no entry in the register, so they have no record here. They are listed, with their sources, in [DECISIONS.md §4](../DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. No D-ID is created for them here.

## Index

| Group | Decisions |
|---|---|
| [1. Technology and mechanisms](#1-technology-and-mechanisms) (6) | [D-003](#d-003), [D-004](#d-004), [D-005](#d-005), [D-007](#d-007), [D-008](#d-008), [D-017](#d-017) |
| [2. Structure](#2-structure) (13) | [D-006](#d-006), [D-021](#d-021), [D-077](#d-077), [D-078](#d-078), [D-079](#d-079), [D-080](#d-080), [D-085](#d-085), [D-086](#d-086), [D-087](#d-087), [D-088](#d-088), [D-090](#d-090), [D-091](#d-091), [D-093](#d-093) |
| [3. Persistence and storage](#3-persistence-and-storage) (8) | [D-027](#d-027), [D-033](#d-033), [D-034](#d-034), [D-081](#d-081), [D-082](#d-082), [D-089](#d-089), [D-098](#d-098), [D-127](#d-127) |
| [4. AI integration and processing](#4-ai-integration-and-processing) (8) | [D-018](#d-018), [D-030](#d-030), [D-031](#d-031), [D-032](#d-032), [D-100](#d-100), [D-122](#d-122), [D-135](#d-135), [D-136](#d-136) |
| [5. Infrastructure and deployment](#5-infrastructure-and-deployment) (6) | [D-022](#d-022), [D-035](#d-035), [D-054](#d-054), [D-083](#d-083), [D-092](#d-092), [D-099](#d-099) |

## 1. Technology and mechanisms

<a id="d-003"></a>

### Decision D-003

- **Decision:** **PostgreSQL** is the primary database.
- **Category:** Architecture
- **Rationale:** One mature database for relational data, full-text search, vectors and relationships keeps the MVP simple.
- **Status:** Approved (scope refined by D-098, D-099, D-100: vectors are not part of the initial public database)
- **Source:** §7.1
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review); 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-098](#d-098), [D-099](#d-099), [D-100](#d-100).
- *Named by:* [D-089](#d-089), [D-099](#d-099).

<a id="d-004"></a>

### Decision D-004

- **Decision:** **pgvector** is the preferred initial vector search solution.
- **Category:** Architecture
- **Rationale:** Avoids a separate vector database. Embeddings stay transactional next to their metadata.
- **Status:** Approved (scope narrowed by D-099 and D-100: not required in the initial public database; where local AI processing stores vectors is open, OQ-55)
- **Source:** §7.2
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review); 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-099](#d-099), [D-100](#d-100).
- *Named by:* [D-099](#d-099).

<a id="d-005"></a>

### Decision D-005

- **Decision:** **PostgreSQL Full-Text Search and `pg_trgm`** are the preferred lexical search solutions.
- **Category:** Architecture
- **Rationale:** Built in, no extra infrastructure. Limits for ancient languages are handled by normalization and morphological data.
- **Status:** Approved
- **Source:** §7.3
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-007"></a>

### Decision D-007

- **Decision:** A **custom Mediator** is implemented: request/response dispatch and handler resolution through DI. **MediatR is not used.** A third-party mediator library would not be a custom implementation.
- **Category:** Architecture
- **Rationale:** Owner decision. Keeps dispatch explicit, minimal and dependency-free. Only basic request/response dispatch and DI-based handler resolution are required.
- **Status:** Approved (refined by D-080)
- **Source:** §6.2
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-080](#d-080).
- *Named by:* [D-080](#d-080).

<a id="d-008"></a>

### Decision D-008

- **Decision:** The frontend uses **Blazor** and **MudBlazor**.
- **Category:** Architecture
- **Rationale:** One .NET stack across frontend and backend. MudBlazor provides theming and a component library.
- **Status:** Approved
- **Source:** §6.1, §6.3
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-017"></a>

### Decision D-017

- **Decision:** **Standard .NET localization mechanisms** (`.resx`, `IStringLocalizer`, `CultureInfo`) are the preferred initial approach for UI strings.
- **Category:** Localization
- **Rationale:** Well supported, no extra dependencies, extensible to more languages
- **Status:** Approved
- **Source:** §10.1
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

## 2. Structure

<a id="d-006"></a>

### Decision D-006

- **Decision:** The backend is a **modular monolith** using **Onion Architecture** and **CQRS**, with dependency injection.
- **Category:** Architecture
- **Rationale:** Clear boundaries without distributed-system cost. Suits a personal research project.
- **Status:** Approved (refined by D-077–D-079)
- **Source:** §6.2
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-077](#d-077), [D-079](#d-079).
- *Named by:* [D-077](#d-077), [D-078](#d-078), [D-079](#d-079).

<a id="d-021"></a>

### Decision D-021

- **Decision:** Frontend and backend are **separate applications** that communicate through **explicit API contracts**. Domain logic does not live in UI components.
- **Category:** Architecture
- **Rationale:** Clean boundaries and independent evolution
- **Status:** Approved
- **Source:** §6.3
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-077"></a>

### Decision D-077

- **Decision:** **Modular monolith boundaries:** one logical backend application with clearly separated business modules, each with explicit responsibilities and ownership. Dependencies between modules are minimal and **never circular**, so that modules can evolve independently. **No microservices, distributed transactions or separate databases per module** without demonstrated necessity. A smaller number of cohesive modules is preferred to fragmentation. Module boundaries are proposed from the actual domain model (M03: R-20). Refines D-006.
- **Category:** Architecture
- **Rationale:** Keeps the monolith maintainable and modules evolvable without distributed-system cost
- **Status:** Approved (refined by D-085, D-086, D-090)
- **Source:** P03A §2.1
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-006](#d-006), [D-085](#d-085), [D-086](#d-086), [D-090](#d-090).
- *Named by:* [D-006](#d-006), [D-086](#d-086).

<a id="d-078"></a>

### Decision D-078

- **Decision:** **Onion layers:**<br>• **Domain:** entities, value objects, aggregates, invariants, domain rules, domain services where genuinely necessary.<br>• **Application:** use cases, commands and queries and their handlers, custom Mediator abstractions, application interfaces, transaction orchestration, permission enforcement.<br>• **Infrastructure:** EF Core, PostgreSQL, external source acquisition, file storage, search implementations, AI provider integrations, background job infrastructure.<br>• **Presentation:** ASP.NET Core API; Blazor/MudBlazor frontend.<br>Dependencies point inward. **The Domain layer depends on none of: EF Core, PostgreSQL, ASP.NET Core, Blazor, Docker, AI SDKs, external data repositories.** The Application layer is independent of infrastructure implementations. Domain entities carry no infrastructure concerns. Refines D-006.
- **Category:** Architecture
- **Rationale:** A domain model that survives changes of database, framework, AI provider and data source
- **Status:** Approved (refined by D-087)
- **Source:** P03A §2.2
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-006](#d-006), [D-087](#d-087).
- *Named by:* [D-087](#d-087).

<a id="d-079"></a>

### Decision D-079

- **Decision:** **CQRS scope:** commands and queries, and their handlers, are separate. CQRS does **not** require separate read and write databases, event sourcing, message brokers or microservices; both sides use the same PostgreSQL database. **Optimized read models, direct SQL or Dapper are permitted** where beneficial. Complex read-only queries do not load full domain aggregates. Refines D-006; resolves the read-side part of OQ-04.
- **Category:** Architecture
- **Rationale:** Separation of use cases in code without extra infrastructure; efficient reads over a large corpus
- **Status:** Approved (refined by D-088)
- **Source:** P03A §2.3
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-006](#d-006), [D-088](#d-088).
- *Named by:* [D-006](#d-006), [D-088](#d-088).

<a id="d-080"></a>

### Decision D-080

- **Decision:** **Custom Mediator scope:** command dispatching, query dispatching, handler resolution through dependency injection, cancellation tokens and predictable exception propagation. The implementation stays simple and maintainable, with no unnecessary middleware, reflection frameworks or abstractions. It is implemented in M06, not in M03. Refines D-007 (MediatR and other third-party mediators stay excluded).
- **Category:** Architecture
- **Rationale:** Explicit, dependency-free dispatch
- **Status:** Approved (refined by D-088)
- **Source:** P03A §2.4
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-007](#d-007), [D-088](#d-088).
- *Named by:* [D-007](#d-007), [D-088](#d-088).

<a id="d-085"></a>

### Decision D-085

- **Decision:** **Five production projects.** ReligionTexts is a straightforward .NET modular monolith, not a microservice-style system packaged inside a monolith. The initial solution contains exactly five production projects:<br>• `ReligionTexts.Domain`: domain entities, value objects, invariants, domain services where needed, domain relationships.<br>• `ReligionTexts.Application`: use cases, CQRS commands and queries, handlers, the custom Mediator, application abstractions, authorization orchestration.<br>• `ReligionTexts.Infrastructure`: EF Core, PostgreSQL persistence, external text acquisition, file storage, AI integrations, background processing, search implementations.<br>• `ReligionTexts.Api`: ASP.NET Core API, controllers or Minimal API endpoints, dependency injection and hosting, configuration.<br>• `ReligionTexts.Web`: Blazor UI, MudBlazor components, pages and presentation logic.<br>**A sixth production project requires explicit owner approval and a demonstrated need.** No separate projects by default for modules, contracts, the mediator, migrations, importers, background workers or shared utilities. Supersedes R-20 and R-21 where they conflict; resolves OQ-51.
- **Category:** Architecture
- **Rationale:** Simplify before implementation; one solution any .NET developer can read
- **Status:** Approved
- **Source:** OD-SM §1–§2
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Named by:* [D-077](#d-077), [D-100](#d-100).

<a id="d-086"></a>

### Decision D-086

- **Decision:** **Business modules are logical, not physical assemblies.** Functionality is organized by folders and namespaces inside the five projects; modules need not have identical folder structures in every layer; only what actual features need is added. Encapsulation uses namespaces and appropriate C# access modifiers. `InternalsVisibleTo`, separate contracts assemblies and a public interface for every class are **not** mandated. No elaborate module-communication framework. Circular dependencies and accidental coupling are avoided through straightforward code organization and code review. Refines D-077.
- **Category:** Architecture
- **Rationale:** Module clarity without assembly overhead
- **Status:** Approved
- **Source:** OD-SM §3
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-077](#d-077).
- *Named by:* [D-077](#d-077).

<a id="d-087"></a>

### Decision D-087

- **Decision:** **Onion dependencies between the projects:** Domain has no dependencies on application infrastructure; Application depends on Domain; Infrastructure depends on Application and Domain; Api is the composition root; Web remains a presentation project. **No EF Core, PostgreSQL, ASP.NET Core or AI-specific SDK dependencies inside Domain.** Onion Architecture does not require separate Domain/Application/Infrastructure assemblies for each business feature. The simplest Web-to-API integration is determined in M04 without adding projects (OQ-02, OQ-03). Refines D-078.
- **Category:** Architecture
- **Rationale:** Onion rules enforced by five project references
- **Status:** Approved
- **Source:** OD-SM §4
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-078](#d-078).
- *Named by:* [D-078](#d-078).

<a id="d-088"></a>

### Decision D-088

- **Decision:** **CQRS and Mediator in practice:** CQRS stays mandatory with commands, queries, handlers, a lightweight custom Mediator and dependency injection. No MediatR, event sourcing, distributed messaging, service buses or separate read/write databases. **No repositories or interfaces for every entity** merely to satisfy a pattern: EF Core is already an appropriate persistence abstraction, and specialized interfaces are used only where they provide concrete value. Optimized SQL and Dapper are permitted for complex reads. The Mediator handles CQRS use cases; it is not a mandatory message bus for all interactions between classes. Ordinary C# service interfaces are used when needed. Refines D-079 and D-080.
- **Category:** Architecture
- **Rationale:** Less ceremony around EF Core
- **Status:** Approved
- **Source:** OD-SM §5, §7
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-079](#d-079), [D-080](#d-080).
- *Named by:* [D-079](#d-079), [D-080](#d-080).

<a id="d-090"></a>

### Decision D-090

- **Decision:** **Simple module communication:** cross-module calls are not required to go through the Mediator; cross-module reads are not required to use published SQL views; no module-specific contracts projects; no separate persistence adapter for every use case; no complicated dependency graphs imitating microservices. Direct, understandable application code is preferred, with ordinary C# service interfaces when needed. **Read-only SQL joins across logical modules are allowed.** Licensing, publication and authorization restrictions are enforced through **explicit application policies**, not module boundaries. Supersedes the communication rules of R-20.
- **Category:** Architecture
- **Rationale:** Restrictions belong in policies, not in artificial boundaries
- **Status:** Approved
- **Source:** OD-SM §7
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Named by:* [D-077](#d-077).

<a id="d-091"></a>

### Decision D-091

- **Decision:** **Accurate domain without overengineering.** Preserved: works and collections; manuscript witnesses; text editions and transcriptions; translation editions and revision histories; text segments; scribal correction layers; textual variants and historical attestations; Buddhist textual parallels; historical dating uncertainty; source provenance; per-edition and per-translation licensing. The historical accuracy of the data is not simplified away. Avoided: dozens of aggregate roots before they are needed; one repository per aggregate root; generic abstractions without a real use case; loading entire religious works as aggregates. **PostgreSQL `text` for ordinary textual segments; `jsonb` where genuinely structured source content requires it.** Imports stay separate from schema migrations (D-082). Domain functionality is implemented incrementally. Supersedes R-22 and R-26 where they conflict.
- **Category:** Domain / Data
- **Rationale:** Research accuracy with simple storage
- **Status:** Approved
- **Source:** OD-SM §8
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-082](#d-082).

<a id="d-093"></a>

### Decision D-093

- **Decision:** **Final M03 review decisions:**<br>• Search does not depend on Analysis for ordinary lexical search.<br>• Simple application contracts and documented cross-module queries where appropriate.<br>• Domain types properly encapsulated without mandatory `InternalsVisibleTo`.<br>• Small aggregate boundaries are preserved.<br>• `text` for simple segments and structured data where necessary.<br>• Permissions are recomputed synchronously when practical.<br>• **Unknown rights remain denied by default.**<br>• EF Core batched inserts initially; optimization only when measurements justify it.<br>• A simple, checkpointed, idempotent import workflow first.<br>• Features, handlers, tables and jobs are created only when needed.
- **Category:** Architecture
- **Rationale:** Build the first vertical slice without infrastructure for later features
- **Status:** Approved
- **Source:** OD-SM §10
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").

## 3. Persistence and storage

<a id="d-027"></a>

### Decision D-027

- **Decision:** **Original source content is preserved independently** of UI translations, normalization, search indexes, embeddings and AI output.
- **Category:** Domain / Data
- **Rationale:** Integrity and reproducibility
- **Status:** Approved
- **Source:** §4.5, §7.2
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-033"></a>

### Decision D-033

- **Decision:** Relationships between texts, passages and concepts are stored in **PostgreSQL**. No graph database in the MVP.
- **Category:** Architecture
- **Rationale:** Sufficient for MVP scale. Criteria for revisiting are in TECHNICAL_CONSTRAINTS §7.4.
- **Status:** Approved
- **Source:** §7.4
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-034"></a>

### Decision D-034

- **Decision:** Large source files, manuscript images, PDFs and original import files **may be stored outside PostgreSQL**, preferably in simple local file storage or Docker volumes. Their identity, origin, content hash (where appropriate), import metadata, licensing and links to database records are preserved. The architecture allows later migration to object storage. *Manuscript images: there is no image viewer in Phases 1–3 (D-066).*
- **Category:** Data
- **Rationale:** Simplicity with a migration path
- **Status:** Approved
- **Source:** §7.5
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review); 2026-10-22 (Prompt 02A owner decisions).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-066](../DECISIONS.md#d-066).

<a id="d-081"></a>

### Decision D-081

- **Decision:** **Persistence: EF Core Code First + PostgreSQL**, with the official **Npgsql** EF Core provider.<br>• The domain model is defined in C# independently of EF Core. DbContext and persistence configurations live in Infrastructure. Fluent API and `IEntityTypeConfiguration<T>` are preferred; domain entities carry no persistence attributes.<br>• **EF Core Migrations** are the primary schema-evolution mechanism. They are versioned in Git and reviewed before they are applied. PostgreSQL-specific SQL is allowed in migrations.<br>• **No Database First**; no domain entities generated from an existing schema.<br>• A single application DbContext is acceptable if module boundaries stay clear. Several DbContexts need a concrete justification. No DbContext or database per module merely to imitate microservices.<br>• PostgreSQL provides relational tables, `text`, `jsonb` for appropriate flexible metadata, foreign keys and integrity constraints, B-tree and GIN indexes, Full-Text Search, `pg_trgm` and pgvector. **No RavenDB, Elasticsearch, MongoDB or separate vector database** without a concrete, demonstrated requirement.<br>• Ancient Greek, Coptic, Pali, Chinese, Sanskrit, Ukrainian, Russian and other languages are preserved correctly. PostgreSQL's default full-text tokenization is not assumed sufficient for ancient languages; the need for language-specific tokenization and normalization is documented.<br>**Adopts R-04 and resolves OQ-04.**
- **Category:** Architecture / Data
- **Rationale:** One mature, well-supported persistence stack with reviewable schema history
- **Status:** Approved (refined by D-089; pgvector scope: D-099, D-100)
- **Source:** P03A §3.1–§3.3
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)); 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-089](#d-089), [D-099](#d-099), [D-100](#d-100).
- *Named by:* [D-089](#d-089), [D-099](#d-099), [D-100](#d-100).

<a id="d-082"></a>

### Decision D-082

- **Decision:** **Schema migrations are separate from religious-text ingestion.** EF Core Migrations create and modify tables, define indexes and constraints, and configure PostgreSQL extensions. **Text importers** acquire source files, validate provenance and permissions, parse XML, TEI, JSON and other supported formats, normalize structured data without destroying original readings, store works, editions, passages and metadata, and record acquisition versions and checksums. **Entire religious corpora are never embedded in migrations.** Importers are not implemented in M03.
- **Category:** Data
- **Rationale:** Reproducible schemas; rights-gated, provenance-tracked content
- **Status:** Approved
- **Source:** P03A §3.4
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)).
- *Owner decision date:* not stated in the register.
- *Named by:* [D-091](#d-091).

<a id="d-089"></a>

### Decision D-089

- **Decision:** **One PostgreSQL database:** one PostgreSQL instance, one logical application database, **one initial EF Core DbContext**, Code First, Fluent API configurations, EF Core Migrations, the Npgsql provider, and pgvector, `pg_trgm` and full-text search where appropriate. No database per module and no DbContext per module. PostgreSQL schemas may organize tables when useful, but **a schema per module is not mandatory**; the simplest practical organization is chosen. No cross-schema indirection or database views merely to simulate service boundaries. Foreign keys and relational joins are used normally where appropriate. Data ownership rules, integrity and licensing constraints are preserved. No distributed-data consistency mechanisms inside the single database. Refines D-003 and D-081; resolves OQ-06 in principle.
- **Category:** Architecture / Data
- **Rationale:** One database, used as a relational database
- **Status:** Approved (refined by D-098, D-100)
- **Source:** OD-SM §6
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Later change-log entries:* 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-003](#d-003), [D-081](#d-081), [D-098](#d-098), [D-100](#d-100).
- *Named by:* [D-081](#d-081), [D-098](#d-098), [D-100](#d-100).
- *Refined by* [D-127](#d-127) *(2026-12-24), as that record states:* the analysis tables live in three functional schemas (`processing`, `embeddings`, `semantics`) of the one database, because they separate ownership; one DbContext stays.

<a id="d-098"></a>

### Decision D-098

- **Decision:** **Current ReligionTexts database: one dedicated PostgreSQL database.**<br>• At this stage ReligionTexts uses **one PostgreSQL database dedicated to ReligionTexts**. It is **not shared with AI Collaboration Bridge**.<br>• PostgreSQL runs in **its own Docker container**, alongside the application. Its data persists in a **Docker volume**, outside Git and outside the container's writable layer.<br>• **Ownership:** the PostgreSQL deployment configuration belongs to the ReligionTexts repository, **under `backend/`**. The EF Core persistence implementation and the application migrations stay in `ReligionTexts.Infrastructure`. No separate infrastructure repository and no additional production .NET project are needed.<br>• "Database in the backend" means repository ownership of its configuration and persistence code. It does **not** mean embedding PostgreSQL in the API process or in the application container (D-083 stays in force).<br>• The documented `public` schema baseline is kept (R-33, [blueprint §4](M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices)). No `religiontexts` or `aibridge` schemas for a shared database are introduced. The current implementation keeps one application DbContext (D-089).<br>• **Not decided here:** database name, credentials, ports, image and version, and the final deployment file layout. Existing compatible blueprint choices stay the implementation baseline; the open details are OQ-50 and OQ-54.<br>Refines D-083, D-089 and D-092.
- **Category:** Architecture / Infrastructure
- **Rationale:** The application's data and configuration stay independent of other projects, owned where the persistence code already lives
- **Status:** Approved
- **Source:** OD-DB §1
- *Recorded in the register:* 2026-10-25 (change-log reason: Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* 2026-10-25, the date the register's Rules give for source "OD-DB" (the owner decision on the ReligionTexts database and deployment).
- *Decisions named in this record:* [D-083](#d-083), [D-089](#d-089), [D-092](#d-092).
- *Named by:* [D-003](#d-003), [D-083](#d-083), [D-089](#d-089), [D-092](#d-092), [D-101](../DECISIONS.md#d-101).
- *Refined by* [D-127](#d-127) *(2026-12-24), as that record states:* the `public` baseline is kept unchanged; three functional schemas are added for analysis.


<a id="d-127"></a>

### Decision D-127

- **Decision:** **One local PostgreSQL database `religiontexts` with functional schemas; the original segments of an immutable revision are the single source of truth (2026-12-24).**<br>• **The owner's decision**, item 1 of the 14 decisions in the stored task prompt of Bridge run 20261224-001, task 001: «One local PostgreSQL database religiontexts with functional schemas. public, embeddings, semantics, verification, processing are working names. The single source of truth is original segments of an immutable edition/revision. A new revision gets its own analysis, old analysis remains attached to its own revision. Store ordered context references, citations as segment and position coordinates. Deny source deletion with dependencies by default; only a separate confirmed operation may remove an edition together with dependent analysis. Migrate M11 without blind recalculation.»<br>• **Implemented in M12.1 (source code, 2026-12-24):** the schemas `processing`, `embeddings` and `semantics` in the application DbContext (migration `20261224092632_UnifiedAnalysisSchemas`, additive, `public` unchanged); analysis units bound to `public.segment (id, revision_id)`; context spans as ordered segment references; no text copy (input SHA-256 only); every foreign key `ON DELETE RESTRICT`; vectors as `real[]` with the dimension and unit kind of their configuration enforced; provenance in `processing.analysis_run`; the reader reads these schemas when no separate analysis connection is configured. Design: [UNIFIED_DATABASE_SCHEMA](UNIFIED_DATABASE_SCHEMA.md).<br>• **Prepared, not executed:** the transfer of the M11 results without recomputation ([M12_1_MIGRATION_RUNBOOK](../M12_1_MIGRATION_RUNBOOK.md)). The separate M11 store keeps running, unchanged, until an owner-approved cutover.<br>• **Not created:** the `verification` schema (no approved table needs it yet), citation tables, and the separate confirmed deletion operation; they come with the work that needs them.<br>• **Vectors:** `real[]` rather than pgvector keeps the application database and the public deployment free of pgvector (D-099 unchanged); a local database with pgvector can index the same column by an expression (UNIFIED_DATABASE_SCHEMA §6).
- **Category:** Architecture / Persistence
- **Rationale:** One source of truth for texts and their analysis; integrity by foreign keys instead of digests between databases; no duplicated text
- **Status:** Approved
- **Source:** Stored task prompt of Bridge run 20261224-001, task 001 (2026-12-24), item 1; recorded by the worker in that task
- *Recorded in the register:* 2026-12-24 (change-log reason: Owner decisions, Bridge run 20261224-001, task 001).
- *Owner decision date:* 2026-12-24, the date of the stored task prompt.
- *Decisions named in this record:* [D-089](#d-089), [D-098](#d-098), [D-099](#d-099), [D-100](#d-100), [D-122](#d-122), [D-138](../DECISIONS.md#d-138).
- *Supersedes* [D-122](#d-122) *(the separate M11 analysis database with pgvector).* *Refines* [D-089](#d-089) (schemas are used here because they separate ownership), [D-098](#d-098) (the `public` baseline is kept; three functional schemas are added) and [D-100](#d-100) (local processing stores its results in the application database; the publication protocol, OQ-56, stays open).

## 4. AI integration and processing

<a id="d-018"></a>

### Decision D-018

- **Decision:** The core application must support **local AI**. Paid cloud AI services must never be mandatory for basic functionality.
- **Category:** Architecture
- **Rationale:** Cost, privacy and independence for a non-commercial project
- **Status:** Approved
- **Source:** §5
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-030"></a>

### Decision D-030

- **Decision:** AI capabilities sit behind **application-level interfaces** so providers and models can change without touching domain logic. No AI orchestration frameworks without justification. **Ollama is optional**, not mandatory.
- **Category:** Architecture
- **Rationale:** Provider independence and simplicity
- **Status:** Approved
- **Source:** §5.6
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-031"></a>

### Decision D-031

- **Decision:** Large-scale analysis runs **asynchronously**. Relationships and analysis results are **persisted**, not recomputed when a page opens.
- **Category:** Architecture
- **Rationale:** Performance and reproducibility
- **Status:** Approved (refined by D-100: analysis runs as local processing; prepared results are published, D-099)
- **Source:** §5.3
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review); 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-099](#d-099), [D-100](#d-100).
- *Named by:* [D-100](#d-100).

<a id="d-032"></a>

### Decision D-032

- **Decision:** **Background processing** starts inside the modular monolith. It supports progress, status, retries, failure reporting and recovery after restarts.
- **Category:** Architecture
- **Rationale:** Avoids premature infrastructure
- **Status:** Approved
- **Source:** §5.4
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-100"></a>

### Decision D-100

- **Decision:** **Future local AI processing, separate from public serving.**<br>• AI preparation and analysis run **separately on the owner's local computer**, as background or batch work.<br>• Local processing **may eventually use its own storage** for embeddings, intermediate results, job state and model metadata. The technology and detailed structure of that storage are **not decided** (OQ-55).<br>• Prepared results are **eventually published to the public ReligionTexts database** (D-099). The publication protocol is **not decided** (OQ-56).<br>• **Not designed or implemented by this entry:** the publication protocol, a synchronization system, the local AI database, a worker framework or additional services.<br>• **Not created at the current implementation stage:** neither the local AI database nor any vector storage.<br>• This entry sets a direction only. It does not decide how many DbContexts a future local analysis component needs, and it adds no project, service or infrastructure. D-035, D-081 (no separate vector database without a demonstrated requirement), D-085 and D-092 still govern any later choice, which needs its own decision record.<br>Refines D-031 (where analysis runs) and the AI-runtime clause of D-092. Narrows D-089: the one application database does not have to hold the data of future local AI processing.
- **Category:** Architecture / AI
- **Rationale:** Separates local computation from public serving
- **Status:** Approved
- **Source:** OD-DB §3
- *Recorded in the register:* 2026-10-25 (change-log reason: Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* 2026-10-25, the date the register's Rules give for source "OD-DB" (the owner decision on the ReligionTexts database and deployment).
- *Decisions named in this record:* [D-031](#d-031), [D-035](#d-035), [D-081](#d-081), [D-085](#d-085), [D-089](#d-089), [D-092](#d-092), [D-099](#d-099).
- *Named by:* [D-003](#d-003), [D-004](#d-004), [D-031](#d-031), [D-081](#d-081), [D-089](#d-089), [D-092](#d-092), [D-101](../DECISIONS.md#d-101), [D-122](#d-122).
- *Refined by* [D-122](#d-122) *(2026-12-08), as that record states:* for M11 the local analysis database exists, as one PostgreSQL database with pgvector.
- *Refined by* [D-127](#d-127) *(2026-12-24), as that record states:* local processing stores its results in the application database; the publication protocol (OQ-56) stays open.

<a id="d-122"></a>

### Decision D-122

- **Decision:** **One local PostgreSQL analysis database with pgvector for M11 (2026-12-08).**<br>• **The owner's direction**, as stated in the M11 entry of the ROADMAP of 2026-12-08 («Use one local PostgreSQL analysis database with pgvector for all three models from the first Gospel run (owner direction, 2026-12-08). Record the schema and remaining storage details under OQ-55.») and in the owner-approved goal of Bridge run 20261208-001, task 001: «Persist vectors directly in one local PostgreSQL analysis database with pgvector, keyed by segment/revision, model revision and encoding configuration. Keep dimensions separate, preserve language and run provenance, resume without duplicates. No intermediate vector files or import stage.»<br>• **Covered:** the storage of local AI processing ([D-100](#d-100)) on the owner's computer for M11: one PostgreSQL database with the pgvector extension ([D-004](#d-004)), separate from the application database ([D-098](#d-098)), holding the analysis units, their vectors, the encoding configurations, the runs and the candidate results. This answers the storage-technology part of OQ-55 for M11; the schema and the remaining storage details are recorded under OQ-55. It refines the D-100 clause «Not created at the current implementation stage: neither the local AI database nor any vector storage», which no longer applies to M11.<br>• **Unchanged:** the application database needs no pgvector ([D-099](#d-099)); the public deployment needs no AI runtime, GPU or pgvector ([D-101](../DECISIONS.md#d-101)); the publication of prepared results (OQ-56) is not decided here; no sixth production project ([D-085](#d-085)); no separate vector database ([D-035](#d-035)).
- **Category:** Architecture / AI
- **Rationale:** The owner's direction for the first M11 analysis run
- **Status:** Superseded by [D-127](#d-127) (2026-12-24)
- **Source:** Stored task prompt and owner-approved goal of Bridge run 20261208-001, task 001 (2026-12-08); recorded by the worker in that task. No verbatim owner quote beyond them was given to the worker
- *Recorded in the register:* 2026-12-08 (change-log reason: Owner authorization of embeddings and M11 analysis storage, Bridge run 20261208-001, task 001).
- *Owner decision date:* 2026-12-08, the date of the ROADMAP direction and of the owner-approved goal.
- *Decisions named in this record:* [D-004](#d-004), [D-035](#d-035), [D-085](#d-085), [D-098](#d-098), [D-099](#d-099), [D-100](#d-100), [D-101](../DECISIONS.md#d-101).
- *Refined by* [D-123](../DECISIONS.md#d-123) *(2026-12-08), as that record states:* the reader API reads the local analysis database with its read-only role; it writes nothing there and holds no vectors. OQ-56 (publication to the public database) stays open.
- *Superseded by* [D-127](#d-127) *(2026-12-24), as that record states:* one local database `religiontexts` with functional schemas replaces the separate analysis database. The separate M11 store stays in operation, unchanged, until an owner-approved cutover ([M12_1_MIGRATION_RUNBOOK](../M12_1_MIGRATION_RUNBOOK.md)).


<a id="d-135"></a>

### Decision D-135

- **Decision:** **An autonomous local executor, independent of Codex, Claude and Bridge (2026-12-24).**<br>• **The owner's decision**, item 9 of the 14 decisions in the stored task prompt of Bridge run 20261224-001, task 001: «Autonomous local executor independent of Codex, Claude and Bridge. Modes: fixed active duration without sleep, until local clock time, until completion, or manual stop. Pause finishes current work unit; stop/deadline safely interrupt incomplete unit. Atomically persist progress/results, prevent duplicates and late writes. Resume after reboot only by owner's command. Progress and remaining estimate; release GPU.»<br>• **State (2026-12-24):** planned; not implemented. M12.1 provides `processing.analysis_run` (kinds, statuses including `interrupted`, planned and written rows) for its provenance; the executor's own state tables come with its design. Refines the owner-controlled local runs of ROADMAP M12.
- **Category:** Architecture / AI
- **Rationale:** Long local runs must not depend on an assistant session and must be safe to stop
- **Status:** Approved
- **Source:** Stored task prompt of Bridge run 20261224-001, task 001 (2026-12-24), item 9; recorded by the worker in that task
- *Recorded in the register:* 2026-12-24 (change-log reason: Owner decisions, Bridge run 20261224-001, task 001).
- *Owner decision date:* 2026-12-24, the date of the stored task prompt.
- *Decisions named in this record:* [D-136](#d-136).

<a id="d-136"></a>

### Decision D-136

- **Decision:** **The executor stops the whole run on the first technical failure (2026-12-24).**<br>• **The owner's decision**, item 10: «Stop entire current run on first technical failure: preflight resources; on exception, hang, OOM, DB error, malformed output or integrity failure, no automatic retry, skip or switch models. Preserve completed work, release resources. Local diagnostics even when DB unavailable, including context, stack, parameters, memory, GPU, disk, logs without secrets. Manual resume after correction. Content uncertainty goes to review; pause/deadline are normal.»<br>• **State (2026-12-24):** planned; not implemented. It replaces the "allow retrying failed items separately" reading of ROADMAP M12: a run has no list of failed items to retry, because it stops at the first one; the owner resumes it after the correction. The M12.1 transfer follows the same rule: any gate failure stops and rolls back the whole load.
- **Category:** Architecture / AI
- **Rationale:** A silent retry, skip or model switch would make results incomparable and hide faults
- **Status:** Approved; its ban on automatic retries, and the stop at the first failure where that failure is transient, are **superseded by [D-144](../DECISIONS.md#d-144)** (2026-12-24)
- **Source:** Stored task prompt of Bridge run 20261224-001, task 001 (2026-12-24), item 10; recorded by the worker in that task
- *Recorded in the register:* 2026-12-24 (change-log reason: Owner decisions, Bridge run 20261224-001, task 001).
- *Owner decision date:* 2026-12-24, the date of the stored task prompt.
- *Decisions named in this record:* [D-135](#d-135).

## 5. Infrastructure and deployment

<a id="d-022"></a>

### Decision D-022

- **Decision:** **Docker and Docker Compose** provide the local environment. All initial infrastructure should be practical to run locally through Docker Compose.
- **Category:** Infrastructure
- **Rationale:** Reproducible local setup
- **Status:** Approved
- **Source:** §6.1, §7.6
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.

<a id="d-035"></a>

### Decision D-035

- **Decision:** **No Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector database, Kubernetes or microservices** in the MVP without a documented, concrete requirement.
- **Category:** Infrastructure
- **Rationale:** Infrastructure simplicity
- **Status:** Approved
- **Source:** §6.2, §7.6
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01).
- *Later change-log entries:* 2026-10-22 (Prompt 01A §3 review).
- *Owner decision date:* not stated in the register.
- *Named by:* [D-100](#d-100).

<a id="d-054"></a>

### Decision D-054

- **Decision:** **Deployment:** Phase 1 is **local-first** and initially intended for **private use**. The architecture must **not prevent future deployment for multiple users**.
- **Category:** Product / Architecture
- **Rationale:** Personal research tool first, with the growth path kept open
- **Status:** Approved (future public deployment direction: D-099)
- **Source:** P01A §2
- *Recorded in the register:* 2026-10-22 (change-log reason: Prompt 01A owner decisions).
- *Later change-log entries:* 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-099](#d-099).
- *Named by:* [D-099](#d-099).

<a id="d-083"></a>

### Decision D-083

- **Decision:** **Docker deployment architecture:**<br>• The application container (ASP.NET Core modular monolith, Onion, CQRS, EF Core, APIs) and the **PostgreSQL container** (PostgreSQL with pgvector, persistent storage) are **separate containers from separate images**. PostgreSQL uses a separate PostgreSQL/pgvector image and is never packaged with the .NET monolith.<br>• Docker Compose orchestrates the local services. The application reaches PostgreSQL over the Docker network **by service name**; `localhost` inside the application container is not assumed to be the database.<br>• A **dedicated persistent Docker volume** holds PostgreSQL data and survives ordinary application rebuilds and recreation. Optional original source archives are kept apart from PostgreSQL's data directory (local directory or separate volume, subject to licensing) and are **never stored in the application image**.<br>• Environment-specific configuration; connection strings through environment variables or appropriate secret mechanisms; no hardcoded passwords; no secrets in Git; PostgreSQL health checks; proper startup ordering; internal networking; minimal exposed ports.<br>• Database backups and recovery are planned. **A persistent volume is not a backup strategy.**<br>• Migrations are controlled. For production, **reviewed deployment-time migrations** are preferred to unconditional schema modification on every API startup.<br>• The MVP stays easy to run locally: **no Kubernetes, Helm, message brokers, distributed caches, separate microservices or cloud-specific infrastructure** without a future approved requirement.<br>• Serving Blazor through the backend or deploying it separately remains an M04 question (OQ-02). No Dockerfiles or Compose files are created in M03.
- **Category:** Infrastructure
- **Rationale:** Independent lifecycles for application and data; simple, safe local operation
- **Status:** Approved (refined by D-092, D-098, D-099)
- **Source:** P03A §4
- *Recorded in the register:* 2026-10-23 (change-log reason: Prompt 03A (M03) owner requirements and design).
- *Later change-log entries:* 2026-10-23 (Owner decision "Simplify the Monolith" (OD-SM)); 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* not stated in the register.
- *Decisions named in this record:* [D-092](#d-092), [D-098](#d-098), [D-099](#d-099).
- *Named by:* [D-092](#d-092), [D-098](#d-098), [D-099](#d-099).

<a id="d-092"></a>

### Decision D-092

- **Decision:** **Simple Docker deployment:** one .NET application image for the backend (the Blazor hosting arrangement is decided in M04); one separate PostgreSQL/pgvector image with one PostgreSQL data volume; Docker Compose. **A one-off migration process may use the existing application image**; it needs no separate .NET project or dedicated Docker image. Migrations are not applied automatically during normal API startup. Importers and background tasks initially run inside the monolith unless a real requirement justifies separation. External AI model runtimes may be used when technically necessary; they are not separate ReligionTexts business services. No Kubernetes, message brokers, distributed caches or unnecessary infrastructure. Refines D-083; supersedes the separate migrator image of R-29.
- **Category:** Infrastructure
- **Rationale:** Two images, one volume, explicit migrations
- **Status:** Approved (refined by D-098, D-099, D-100)
- **Source:** OD-SM §9
- *Recorded in the register:* 2026-10-23 (change-log reason: Owner decision "Simplify the Monolith" (OD-SM)).
- *Later change-log entries:* 2026-10-25 (Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* 2026-10-23, the date the register's Rules give for source "OD-SM" (the owner decision "Simplify the Monolith").
- *Decisions named in this record:* [D-083](#d-083), [D-098](#d-098), [D-099](#d-099), [D-100](#d-100).
- *Named by:* [D-083](#d-083), [D-098](#d-098), [D-099](#d-099), [D-100](#d-100).

<a id="d-099"></a>

### Decision D-099

- **Decision:** **Future public deployment: a low-cost European virtual machine.**<br>• The intended future public deployment is a **low-cost virtual machine in Europe**. No hosting provider is selected.<br>• **It contains:** the ReligionTexts application; PostgreSQL with the published texts and their metadata; provenance, licensing, references and text-version information; published, prepared analysis results once those features are implemented; user data once its planned phase is reached (Phase 2).<br>• **The initial public deployment does not require:** an AI inference runtime or a GPU; embeddings or vector indexes; **pgvector**; a continuously available connection to the owner's home computer.<br>• The "PostgreSQL/pgvector image" wording of D-083 and D-092 therefore no longer implies that the application database needs pgvector; the image is settled in blueprint step 6 (OQ-54).<br>• D-054 stays in force: Phase 1 is local-first and initially private. This entry sets the direction for the later public deployment; it sets no milestone or date.<br>Refines D-054, D-083 and D-092; narrows D-003, D-004 and D-081 (pgvector) for the public database.
- **Category:** Infrastructure / Product
- **Rationale:** Public serving that depends neither on AI hardware nor on the owner's computer
- **Status:** Approved
- **Source:** OD-DB §2
- *Recorded in the register:* 2026-10-25 (change-log reason: Owner decision on the database and deployment (OD-DB), Bridge run 20261025-003).
- *Owner decision date:* 2026-10-25, the date the register's Rules give for source "OD-DB" (the owner decision on the ReligionTexts database and deployment).
- *Decisions named in this record:* [D-003](#d-003), [D-004](#d-004), [D-054](#d-054), [D-081](#d-081), [D-083](#d-083), [D-092](#d-092).
- *Named by:* [D-003](#d-003), [D-004](#d-004), [D-031](#d-031), [D-049](../DECISIONS.md#d-049), [D-054](#d-054), [D-081](#d-081), [D-083](#d-083), [D-092](#d-092), [D-100](#d-100).
