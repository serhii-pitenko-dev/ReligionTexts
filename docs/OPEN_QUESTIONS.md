# Open Questions — ReligionTexts

**Status:** v1.10 (M03, owner decision "Simplify the Monolith"; M04A blueprint baseline reconciled; database and deployment decisions D-098–D-101; OQ-48 noted for blueprint step 3) · **Last updated:** 2026-12-24, OQ-58–OQ-62 added and a dated note on OQ-55 (D-127, M12.1; OQ-55 partly resolved for the M11 results). Before that: 2026-12-08, dated notes on OQ-55 and OQ-56 (D-122, D-123; no question resolved). Before that: 2026-11-07, navigation only (documentation reorganization: register pointers of 2026-11-06 and dated notes of 2026-11-07; no question added, resolved or answered). The v1.10 summary is of 2026-10-25; two later entry notes are dated 2026-10-26 (OQ-54) and 2026-10-30 (OQ-22)
Related: [DECISIONS](DECISIONS.md) · [ROADMAP](ROADMAP.md) · [REQUIREMENTS §2 Assumptions](REQUIREMENTS.md)

## 1. How to use this document

- Each question lists a **description**, **why it matters**, **alternatives**, a **recommended default** and **when** a decision is needed.
- Recommended defaults are **not decisions**. When the owner decides, record the outcome in [DECISIONS.md](DECISIONS.md) and mark the question *Resolved → D-xxx*.
- *Dated note (2026-11-07):* a **recommended default** in a question is a proposal. A **delegated default** is a working choice that the owner delegated for a stated scope, such as the M05 defaults for OQ-21–OQ-24; it is in force within that scope until the owner confirms or changes it, and it is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions). Neither is an owner decision, and neither resolves a question. The bullets below, from Prompt 01A to the decisions of 2026-10-25, are this register's change history, each as of its date.
- **Prompt 01A resolved** OQ-15 (→ D-051), OQ-31 in principle (→ D-049), OQ-32 (→ D-050), OQ-33 (→ D-048), and the deployment part of OQ-14 (→ D-054).
- **Prompt 02A changed the scope** (D-058–D-067). It added OQ-35–OQ-37, revised OQ-08, OQ-13, OQ-20, OQ-21 and OQ-23, and added tensions T-21–T-26.
- **The final clarifications before M02** (D-068–D-075) resolved:
  - OQ-14 (licensing research policy → D-074);
  - OQ-35 in principle (→ D-071; modeling in M03);
  - OQ-36 in principle (→ D-072; data in M02, rules in M03);
  - OQ-37 (→ D-073).

  They also added OQ-38 (Phase 1 completion criteria) and OQ-39 (terminology review).
- **The owner decision of 2026-10-23** (D-076) excludes SuttaCentral and Bilara datasets. OQ-13 now carries this source constraint.
- **The end of M02 (Prompt 02E, 2026-10-23):**
  - OQ-13 has a recommendation awaiting approval.
  - OQ-20 and OQ-36 have their data findings recorded.
  - OQ-38 has its availability input.
  - The licensing and acquisition decisions are OQ-40–OQ-44.
- **M03, Prompt 03A (2026-10-23):**
  - OQ-04 is resolved by the owner's architecture requirements (D-081, D-079).
  - Model recommendations are ready for OQ-06–OQ-12, OQ-16, OQ-17, OQ-25, OQ-30, OQ-35 and OQ-36 (R-20–R-30, [docs/architecture/](architecture/DOMAIN_MODEL.md)). They are **not decided** until the owner signs off M03.
  - OQ-45–OQ-51 were added.
- **Owner decision "Simplify the Monolith" (2026-10-23, D-085–D-097):**
  - Resolved: OQ-13 (→ D-097, target MVP scope only), OQ-45 (→ D-094), OQ-46 (→ D-095), OQ-47 (→ D-096), OQ-51 (→ D-085); OQ-06 in principle (→ D-089).
  - Partly resolved: OQ-50 (→ D-092: migrations from the application image, never at API startup).
  - Added: OQ-52 (integration-test project) and OQ-53 (EF Core in Application).
- **Documentation reconciliation (2026-10-25):** the owner approved the [M04A blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) as the implementation baseline (Prompt 04B), and blueprint steps 1–2 are implemented on it. OQ-01, OQ-02, OQ-03 and OQ-48 were to become final with that acceptance, so their blueprint choices are now the implementation baseline. **No decision entry records them yet.** Recording them in DECISIONS.md is the owner's step; until then they are not marked *Resolved → D-xxx*.
- **Owner decision on the database and deployment (2026-10-25, D-098–D-101):**
  - Annotated: OQ-05, OQ-06, OQ-14, OQ-29 and OQ-31. OQ-28 is partly answered: AI processing runs on the owner's local computer (D-100). OQ-31 needs its localization mechanism reconciled with a public server that has no AI runtime (D-101).
  - Added: OQ-54 (PostgreSQL image and deployment files, step 6), OQ-55 (storage of local AI processing), OQ-56 (publication of prepared results), OQ-57 (query-time AI in a public deployment).
  - No question is marked resolved by these decisions.
- What blocks the next work, and the near-term shortlist, are in §2.1–§2.3.

## 2. Summary

| ID | Topic | Decide by |
|---|---|---|
| OQ-01 | Exact .NET version (M04A blueprint baseline: .NET 10) | **Resolved → ADR 0001** |
| OQ-02 | Blazor hosting model (M04A blueprint baseline: WebAssembly served by the Api) | **Resolved → ADR 0003** |
| OQ-03 | API contract sharing (M04A blueprint baseline: linked contract source files, no extra project) | **Resolved → ADR 0003** |
| OQ-04 | Data access approach (**resolved → D-081, D-079**) | Done |
| OQ-05 | Background job mechanism (recommendation: R-37) | M04 |
| OQ-06 | Database schema organization (**resolved in principle → D-089**; recommendation R-33) | M04 (confirm) |
| OQ-07 | Work granularity and collections (**M03 recommendation: R-23**) | M03 sign-off |
| OQ-08 | Canon and community modeling scope (**M03 recommendation: R-23**) | M03 sign-off |
| OQ-09 | Reference schemes, stable IDs, versification (**M03 recommendation: R-27**) | M03 sign-off |
| OQ-10 | Historical date representation (**M03 recommendation: R-07, R-30**) | M03 sign-off |
| OQ-11 | Character count definition (R-08; per projection, see OQ-47) | M03 sign-off |
| OQ-12 | Text alignment strategy (**M03 model recommendation: R-27**) | M03 sign-off (model), M08 |
| OQ-13 | Initial corpus selection (**resolved → D-097**: target MVP scope, not a blanket import authorization) | Done; per-dataset authorization at import (M08) |
| OQ-14 | Licensing policy and deployment mode (**resolved → D-054, D-074**) | Done. Exposure rules are applied before any public deployment. |
| OQ-15 | Editorial content: authorship and sourcing (**resolved → D-051**) | Done |
| OQ-16 | Localized bibliographic metadata (model in DOMAIN_MODEL §5.1) | M03 sign-off (model), M07 |
| OQ-17 | Translation fallback details (model in DOMAIN_MODEL §5.4) | M03 sign-off (model), M09 |
| OQ-18 | Options for the preferred content language | M05/M09 |
| OQ-19 | Persistence and sync of preferences | M04 (P1), M14 (P2) |
| OQ-20 | Ancient language processing (**data inventory done in M02**) | M10 |
| OQ-21 | Original-language script handling in the UI | M05 |
| OQ-22 | Fonts and font licensing | M05 |
| OQ-23 | Tradition symbols and presentation order | M05 |
| OQ-24 | UI prototype scope and demonstration data | Before M05 |
| OQ-25 | Reader pagination unit and URL scheme (model in TEXT_STORAGE_STRATEGY §4, §7) | M03 sign-off (model), M04 |
| OQ-26 | Search implementation details | M10 |
| OQ-27 | Multilingual search behavior | M10/M11 |
| OQ-28 | Hardware profile and AI model selection (AI host: the owner's local computer, D-100) | M04 (hardware), M11/M12 (models) |
| OQ-29 | Local inference runtime (local AI processing only, never the public deployment: D-099, D-100) | M04 (topology), M11 |
| OQ-30 | Relationship taxonomy and review workflow (model in DOMAIN_MODEL §5.6) | M03 sign-off (model), M12 |
| OQ-31 | AI output and response language (**resolved in principle → D-049**; mechanism still open and must be reconciled with a public server without an AI runtime, D-101) | M12 (mechanism), M17 (assistant) |
| OQ-32 | Verification without unit tests (**resolved → D-050**, unit tests allowed since D-141) | Done |
| OQ-33 | Version control and repository hygiene (**resolved → D-048**) | Done |
| OQ-34 | Project code license and public availability | Before any public release |
| OQ-35 | Parallel discourses and textual traditions (**resolved in principle → D-071**; **M03 modelling recommendation: R-24**) | M03 sign-off |
| OQ-36 | Attestation data sources and status rules (**resolved in principle → D-072**; sources identified in M02; **M03 rules recommendation: R-25**) | M03 sign-off |
| OQ-37 | Timing of word-level translation analysis (**resolved → D-073**) | Done |
| OQ-38 | Phase 1 completion criteria (M02 availability report ready) | Owner, after M02 |
| OQ-39 | Review of provisional uk/ru textual-criticism terminology | Before M09 sign-off |
| OQ-40 | PTS edition on GRETIL: conflicting terms | Before importing PTS text (M08) |
| OQ-41 | SLTP / BJT text: rights basis | Before importing BJT text |
| OQ-42 | AI processing of non-commercial sources (VRI, CBETA, …) | Before Buddhist AI processing (M11) |
| OQ-43 | INTF contact for NTVMR retrieval | Before M08 imports |
| OQ-44 | Commercial outlook | Before any business-model change or public deployment |
| OQ-45 | Which use governs private local reading (**resolved → D-094**) | Done |
| OQ-46 | Display of rule-derived *absent where text survives* before review (**resolved → D-095**) | Done |
| OQ-47 | Character count for transcriptions with several reading layers (**resolved → D-096**) | Done |
| OQ-48 | Database key types (M04A blueprint baseline: the recommended default) | **Resolved → ADR 0004** |
| OQ-49 | Host storage locations for source files and backups | M06 |
| OQ-50 | Migration execution in local development; database roles (**partly resolved → D-092**) | M04 / M06 |
| OQ-51 | Backend solution granularity (**resolved → D-085**: five production projects) | Done |
| OQ-52 | Where justified integration tests live (**answered by the owner, M04A**: one optional test project, outside the five) | **Resolved → ADR 0001** |
| OQ-53 | May Application reference the provider-independent EF Core package? (**answered by the owner, M04A**: yes, through `IAppDbContext`) | **Resolved → ADR 0002** |
| OQ-54 | PostgreSQL image and deployment files of the application database under `backend/` (D-098, D-099). *2026-10-26 note:* the deployment files exist under `backend/`. As the OD-RT task prompt specified, blueprint step 6 uses the official `postgres:18` image pinned by digest (PostgreSQL 18.6; `pg_trgm` 1.6 and `btree_gist` 1.8 available, `vector` absent). No decision entry records the image yet, so the owner's confirmation keeps this question open ([DOCKER_DEPLOYMENT §12](architecture/DOCKER_DEPLOYMENT.md)) | **Resolved → ADR 0007** |
| OQ-55 | Storage and hosting of future local AI processing (D-100) | M11 |
| OQ-56 | Publication of prepared analysis results to the public database (D-099, D-100) | M11 (similar passages), M12 (analysis) |
| OQ-57 | Query-time AI features in a public deployment (semantic search, AI Research Assistant) | When M16 and M17 are planned |
| OQ-58 | Which use authorizes the M11 NLI results (D-121, D-131) | Before the M12.1 transfer |
| OQ-59 | Recording D-121 on the main database | Before the main-site stage of the M12.1 runbook |
| OQ-60 | pgvector in the unified database for future local computation (D-127, D-135) | With the executor design |
| OQ-61 | A read-only role for the analysis reader | Optional, M12.1 cutover |
| OQ-62 | Retiring the separate M11 store | After the stand's switch is accepted |

### 2.1 What blocks the next work (updated at the end of M02, 2026-10-23)

> *Dated note (2026-11-07):* §2.1–§2.3 are planning lists as of the end of M02 (2026-10-23), with later reconciliation edits (2026-10-25), kept as written. They are not the current state: since then, M05 was accepted within its approved prototype scope on 2026-11-05 ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)). The current state, the open follow-ups and the known discrepancies are in [STATUS](STATUS.md); a question's standing is its entry in §3 and its row in §2. This note resolves, answers or approves nothing. The M03 sign-off named in §2.1 and §2.3 is still unconfirmed ([STATUS §5](STATUS.md#5-known-discrepancies-between-documents), item 1); OQ-21–OQ-24 have M05 delegated defaults, which are not owner decisions ([DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions)); and the blueprint-baseline choices without a decision record, OQ-01–OQ-03 and OQ-48 among them, are listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record).

| Next work | Blocking questions | What the owner needs to provide |
|---|---|---|
| ~~M02: source and licensing research~~ | **Completed** (Prompts 02A–02E) | — |
| **M03**: domain model | **Design delivered and simplified** (D-085–D-097, [docs/architecture/](architecture/DOMAIN_MODEL.md)). OQ-45–OQ-47 resolved. Remaining recommendations: R-23, R-24, R-25 (with D-095), R-27, R-30, R-31–R-39 | **Final owner sign-off** of those recommendations (M03 acceptance criterion 4). **Licensing questions do not block M03** |
| **M04/M05**: architecture and prototype | OQ-19, OQ-24 (and OQ-21–OQ-23 for M05). OQ-01–OQ-03 follow the accepted blueprint baseline; OQ-53 is answered (reconciled 2026-10-25) | Approval of the remaining M04 proposals; decision entries for the blueprint baseline (OQ-01–OQ-03, OQ-48) |
| **M08**: imports of the initial corpus | Corpus scope fixed by **D-097**; per-dataset rights records and authorizations; for restricted datasets **OQ-40, OQ-41, OQ-42, OQ-43** | Authorization of each dataset when it is imported. Restricted datasets stay blocked until their questions are settled |

**M02 is complete as research.** Unresolved permissions are recorded and block only the ingestion of the affected datasets (Prompt 02E §8).

### 2.2 Questions not blocking yet, grouped by when they are needed

| Needed by | Questions |
|---|---|
| M04 (architecture) | OQ-03, OQ-05, OQ-06 (confirm), OQ-25, OQ-28 (target hardware), OQ-29 (topology), OQ-48, OQ-50, OQ-53 |
| M06 (bootstrap; blueprint step 6) | OQ-49, OQ-50 (roles), OQ-52, OQ-54 |
| M05 (prototype) | OQ-18, OQ-21, OQ-22, OQ-23 |
| M10 (search) | OQ-26, OQ-27 |
| M11–M12 (AI) | OQ-28 (models), OQ-29 (runtime), OQ-30, OQ-31 (localization mechanism), OQ-55, OQ-56 |
| M16–M17 (Phase 3) | OQ-57 |
| After M02 (data availability now known) | OQ-38 (Phase 1 completion criteria), OQ-44 (commercial outlook) |
| Before M09 sign-off | OQ-39 (terminology review) |
| M17 (assistant) | OQ-31 (answer language) |
| Before any public or multi-user deployment | OQ-34. Applying the exposure rules (D-074, SEC-04) is a deployment task, not an open question. |

### 2.3 Near-term shortlist (priority order)

1. **M03 sign-off:** R-23, R-24, R-25, R-27, R-30 and R-31–R-39 (covering OQ-07, OQ-09, OQ-10, OQ-12, OQ-35, OQ-36).
2. ~~**OQ-53**: EF Core in Application (M04).~~ Answered by the owner in M04A.
3. **OQ-02, OQ-03**: Web hosting and API contracts within the five projects (M04). The blueprint baseline is accepted; only the decision entries are pending.
4. **OQ-42**: AI processing of VRI and CBETA texts (decide, or ask the rights holders).
5. **OQ-43**: contact the INTF before NTVMR retrieval.
6. **OQ-40**: PTS clarification (or locators only).
7. **OQ-38**: Phase 1 completion criteria, based on the M02 availability report.
8. **OQ-48, OQ-50, OQ-52**: keys, database roles, integration-test project (M04–M06).

Next in line: OQ-41 (SLTP), OQ-44 (commercial outlook), OQ-19 (M04), OQ-16 (localized metadata), OQ-39 (terminology review), OQ-49 (host paths).

## 3. Questions

### Platform and architecture

#### OQ-01 · Exact .NET version
- **Resolved → [ADR 0001](adr/0001-modular-monolith-five-projects.md)** (confirmed by the owner on 2026-12-24): .NET 10 as in use; the move to .NET 11 is feature 0009. The text below is history.
- **M04A blueprint (2026-10-23):** .NET 10 (R-01), SDK 10.0.302. The owner accepted the [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) as the implementation baseline (Prompt 04B), and the solution targets `net10.0`. No decision entry records this yet.
- **Why it matters:** sets the support lifetime, the available Blazor and ASP.NET Core features, and package compatibility (MudBlazor, Npgsql).
- **Alternatives:**
  - .NET 10 (LTS, released November 2025, three-year support);
  - .NET 11 (expected in November 2026; standard-term support).
- **Recommended default:** **.NET 10 LTS** (R-01). SDK 10.0.302 is already installed. Re-evaluate at the next LTS.
- **Decide by:** M04.
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-02 · Blazor hosting model
- **Resolved → [ADR 0003](adr/0003-blazor-webassembly-mudblazor.md)** (confirmed by the owner on 2026-12-24): WebAssembly served by the Api. The text below is history.
- **M04A blueprint (2026-10-23):** standalone Blazor WebAssembly served by the Api from the same origin (one backend image, D-092); fallback: a small static-file container. The owner accepted the [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) as the implementation baseline (Prompt 04B); the hosting calls are confirmed in blueprint step 7. No decision entry records this yet.
- **Why it matters:** affects how strictly the API boundary holds, first-load time, how culture switching and local-storage preferences work, theme flicker, and hosting in Compose.
- **Alternatives:** standalone Blazor WebAssembly; Blazor Web App with Interactive Server; Blazor Web App with WebAssembly or Auto plus prerendering (see TECHNICAL_CONSTRAINTS §4).
- **Recommended default:** **standalone WebAssembly** (R-02). A culture change reloads the app and the URL keeps the reading context.
- **Decide by:** M04, before the M05 prototype, so the prototype is not throwaway.
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-03 · API contract sharing
- **Resolved → [ADR 0003](adr/0003-blazor-webassembly-mudblazor.md)** (confirmed by the owner on 2026-12-24): linked contract files. The text below is history.
- **Current choice: M04A blueprint baseline (2026-10-23).** Contract records live in `ReligionTexts.Application/Contracts` and are compiled into Web as linked source files (BCL types only, enforced by the Web build). This replaces the earlier "models inside Web" recommendation. The owner accepted the [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) as the implementation baseline (Prompt 04B), and contracts are introduced in blueprint step 5. No decision entry records this yet. The two recommendations below predate this baseline and are kept for context only.
- **Constraint (D-085, D-087):** a shared `Contracts` assembly would be a sixth production project and needs owner approval. Before M04A, the remaining options were request and response models inside Web (hand-written, or generated from the Api's OpenAPI document), or Web referencing Application, which would put Domain types and EF Core into the browser bundle. **Pre-blueprint recommendation (M03), superseded by the M04A baseline above:** models inside Web, checked against the OpenAPI document ([ONION_CQRS_MODULES §2.2](architecture/ONION_CQRS_MODULES.md)).
- **Why it matters:** keeps the frontend and backend contracts in sync without leaking domain logic into the frontend.
- **Alternatives (as compared before M04A):**
  - a shared `Contracts` assembly (DTOs only);
  - a client generated from OpenAPI (for example NSwag or Kiota);
  - hand-written client models.
- **Original recommended default (M01), superseded:** a shared DTO-only contracts assembly, plus an OpenAPI document as the published contract (R-16). The M04A baseline above replaces the contracts assembly, which D-085 would also require the owner to approve as a sixth project. The OpenAPI document (R-16) remains part of the blueprint (§4).
- **Decide by:** M04. The blueprint baseline is accepted; only the decision entry is pending (owner).
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-04 · Data access approach
- **Status: Resolved → D-081** (EF Core Code First with the official Npgsql provider, migrations in Git) **and D-079** (optimized read models, direct SQL or Dapper for reads). Owner requirements in Prompt 03A. The analysis below is kept for context.
- **Why it matters:** migrations, productivity and efficient search or vector SQL.
- **Alternatives:** EF Core with Npgsql only; EF Core plus hand-written SQL for search and vectors; Dapper or plain Npgsql only.
- **Recommended default:** **EF Core with Npgsql** for the domain model and migrations. Parameterized hand-written SQL for full-text, trigram and vector queries. Verify the pgvector integration package for EF Core at bootstrap (R-04).
- **Decide by:** M04.

#### OQ-05 · Background job mechanism
- **Why it matters:** imports, embeddings and analysis need durability, retries and recovery (D-032) without new infrastructure (D-035).
- **Alternatives:**
  - a project-owned PostgreSQL job table with `BackgroundService` workers;
  - Hangfire with PostgreSQL storage;
  - Quartz.NET with a persistent store;
  - a separate worker host from the same codebase.
- **Recommended default:** a **project-owned job table** claimed with `FOR UPDATE SKIP LOCKED`, leases or heartbeats for crash recovery, and hosted workers in the API process (R-05). Consider a separate worker host only if load demands it, with a decision record.
- **Note (D-100, 2026-10-25):** embedding and analysis work runs later as local AI processing on the owner's computer. Its job state may live in that processing's own storage (OQ-55). This question still covers the application's own background work, starting with the M08 imports.
- **Decide by:** M04. Needed by M08.

#### OQ-06 · Database schema organization
- **Status: Resolved in principle → D-089.** One database and one initial DbContext; schemas only when useful, never one per module by rule; no views or cross-schema indirection to simulate boundaries. **Recommended (R-33):** a single `public` schema. The earlier recommendations below (schema per module, R-21) are superseded and kept for context. **D-098 (2026-10-25)** keeps the `public` schema baseline for the dedicated ReligionTexts database and rules out `religiontexts` and `aibridge` schemas for a shared database.
- **Why it matters:** module boundaries in a modular monolith and the clarity of migrations.
- **Alternatives:** one PostgreSQL schema per module; a single schema with table prefixes; a single schema without prefixes.
- **Recommended default:** **one schema per module** (for example `catalog`, `texts`, `ingestion`, `search`, `analysis`, `jobs`), with snake_case naming and cross-module references by identifier only.
- **M03 recommendation (Prompt 03A, R-21):** one application DbContext; schemas `sources`, `library`, `corpus`, `history`, `ingestion`, `search`, `analysis`, `platform`; foreign keys only from downstream to upstream modules; cross-module reads through published views ([PERSISTENCE_DESIGN §3–§4](architecture/PERSISTENCE_DESIGN.md)).
- **Decide by:** M03 sign-off; confirm in M04.

### Domain and data

#### OQ-07 · Work granularity and collections
- **Why it matters:** decides what a "work" is in lists, timelines, counts and links. Is the Bible a work? Are the Majjhima Nikāya's suttas works?
- **Alternatives:**
  - (a) a work is the independently cited literary unit (book, sutta, tractate), grouped by nested collections;
  - (b) a work is the large corpus (Bible, Nikāya), with deep internal hierarchies;
  - (c) a mixture, decided case by case.
- **Recommended default:** **(a)** with nested collections and canons for grouping. Test it against Psalms, the Dhammapada, Majjhima Nikāya suttas and Mishnah tractates.
- **M03 recommendation (Prompt 03A, R-23):** (a). Ancient versions that scholarship treats as independent texts (MA 98) are works of their own; their translation events are dated on the work or collection ([DOMAIN_MODEL §6.1](architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-08 · Canon and community modeling scope
- **Why it matters:** canonical status is relative (D-025), but modeling every historical canon is unbounded work.
- **Alternatives:** model all major canons from the start; model only the canons the initial corpus needs; record canonical status as free text.
- **Recommended default:** a full **tradition → branch/community → canon** model, populated only for the canons the initial corpus needs. In Phase 1 these are the Christian New Testament canon or canons needed to classify canonical and non-canonical Gospels, the Pali Tipiṭaka, and the Chinese Buddhist canon for the Āgamas and Mahāyāna sūtras. The Tanakh and the Christian Old Testament canons follow in Phase 2 (D-061). Expand as the corpus grows.
- **M03 recommendation (Prompt 03A, R-23):** as above: `Tradition` → `Community` → `Canon` with `CanonEntry` statuses ([DOMAIN_MODEL §5.3](architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-09 · Reference schemes, stable identifiers, versification
- **Why it matters:** deep links, search by reference, alignment and AI evidence all depend on it (LIB-07, LIB-08).
- **Alternatives:** use schemes and identifiers from source repositories directly; define a project-owned scheme per work with mappings; a hybrid.
- **Recommended default:** a **project-owned scheme per work**, reusing established conventions where their licenses allow. Examples: OSIS-style book codes, sutta identifiers in common scholarly use, and canon numbering for Chinese texts, all to verify in M02. Stable segment ID = version key + structural path. Versification mapping tables between schemes. Witness transcriptions also keep **physical locators** (folio or page, column, line), mapped to the work's scheme (IMP-11).
- **M03 recommendation (Prompt 03A, R-27):** project-owned keys `{versionKey}:{segmentKey}` and work loci `{work}:{scheme}:{path}`; source locators kept verbatim; derived segmentation for Pali (VRI paragraph → sentence) and Chinese (Taishō line anchor, CBETA punctuation) with method versions and key crosswalks; physical locators as milestones inside content ([DOMAIN_MODEL §6.11](architecture/DOMAIN_MODEL.md), [TEXT_STORAGE_STRATEGY §4–§5](architecture/TEXT_STORAGE_STRATEGY.md)).
- **Decide by:** M03 sign-off.

#### OQ-10 · Historical date representation
- **Why it matters:** BCE dates, ranges, precision and disputed hypotheses (LIB-10, TL-*). `DateTime` cannot represent BCE years.
- **Alternatives:**
  - astronomical year integers plus precision, qualifiers and range;
  - EDTF strings (ISO 8601-2) stored and parsed;
  - separate year and era fields.
- **Recommended default:** **astronomical year integers** (1 BCE = 0) for earliest and latest bounds, plus precision (year, decade, century, millennium), qualifiers (circa, before, after) and the display text derived from them. Consider EDTF for import and export (R-07).
- **M03 recommendation (Prompt 03A, R-30):** R-07 plus the verbatim source expression, `DateClaim` (event type, claim type, basis, status, verification level), and a display rule that keeps RS-level claims hidden until confirmed ([DOMAIN_MODEL §6.10](architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-11 · Character count definition
- **Why it matters:** counts must be comparable and honest across scripts and versions (LIB-14).
- **Alternatives:** UTF-16 code units (.NET `string.Length`); Unicode code points; extended grapheme clusters; letters only (no spaces or punctuation).
- **Recommended default:** **extended grapheme clusters** of the authentic leaf-segment text, including spaces and punctuation, excluding markup, notes and reference labels. Counted per text version and shown with its version (R-08).
- **M03 note (Prompt 03A):** counts are stored per revision and per projection. Which projection is shown for multi-layer transcriptions is OQ-47.
- **Decide by:** M03 sign-off.

#### OQ-12 · Text alignment strategy
- **Why it matters:** *Original text*, *Translations* and future parallel reading all need alignment (RDR-08, RDR-09, RDR-19).
- **Alternatives:** reference-based alignment (shared scheme plus versification mapping); source-provided alignment datasets; algorithmic (embedding or statistical) alignment; manual curation.
- **Recommended default:** **reference-based first** (IMP-10, M08), then source-provided datasets where licensed. Algorithmic alignment comes later (M16), always labeled by origin.
- **M03 recommendation (Prompt 03A, R-27):** reference-based alignment is **computed** from shared loci (not stored); manual, source-provided and algorithmic alignments are stored sets with n:m, partial, *no counterpart*, non-monotonic links, certainty and citations ([DOMAIN_MODEL §6.9](architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off (model), M08 (first implementation).

### Sources and content

#### OQ-13 · Initial corpus selection
- **Status: Resolved → D-097.** The M02 corpus is approved as the **target MVP scope**, not as a blanket authorization to import every dataset. Each dataset is imported only after its rights evaluation and usage authorizations are recorded; OQ-40–OQ-44 still block the affected datasets; D-076 stays in force.
- **M02 outcome (2026-10-23): recommendation ready, awaiting owner approval.** See [research/INITIAL_CORPUS.md](research/INITIAL_CORPUS.md).
  - Christianity: Gospel of John (P66, P75, 01, 03, 05; SBLGNT; RP2018; WEB, Synodal, Kulish/Puluj) and Gospel of Thomas (Coptic SCRIPTORIUM; Mattison).
  - Buddhism: MN 10 (VRI) ↔ MA 98 (CBETA), with SN 56.11 ↔ SA 379 as the fallback.
  - The candidate table below is the pre-M02 list, kept for the record. No dataset is authorized for ingestion until the owner approves the corpus and the permissions in OQ-40–OQ-43 are settled for the restricted datasets.
- **Why it matters:** the corpus validates the domain model and the import pipeline (A-09). It must be authentic, licensed and structurally diverse, and it must stay **within the Phase 1 scope (D-059) and outside the excluded categories (D-060)**. *Revised in Prompt 02A:* the earlier candidates Genesis and Pirkei Avot move to Phase 2 (D-061), and the Didache is out of the initial scope (D-060).
- **Candidates for M02 to evaluate.** None has been verified. Every license and every data availability is unconfirmed:

| Candidate | D-059 category | Structure tested | Why |
|---|---|---|---|
| Gospel of Mark: a freely licensed Greek critical text, machine-readable witness transcriptions, and published translations (en/uk/ru where rights permit) | Canonical Gospel; witnesses and transcriptions; editions; translations | Book → chapter → verse; physical locators in transcriptions | Polytonic Greek; critical reconstruction versus witnesses; a well-known textual-history case (its ending) |
| Gospel of Thomas: the Coptic text plus the Greek papyrus fragments, with a translation | Non-canonical Gospel; fragmentary witnesses | Numbered sayings; fragmentary witnesses in two languages | Coptic script; fragmentary transcriptions; one work across two textual traditions |
| Synoptic parallel data for the canonical Gospels, from a sourced dataset | Parallels (LIB-17) | Passage ↔ passage | Exercises the *Parallels* section (RDR-25) |
| A foundational Pali discourse with segment-level structure (for example one on non-self), its Chinese Āgama parallel or parallels, and Sanskrit or Gāndhārī witnesses where they exist | Pali Sutta Piṭaka; Chinese Āgamas; Sanskrit and Gāndhārī witnesses | Collection → sutta → segment; canon numbering for Chinese texts | Romanized Pali; Classical Chinese; parallels across transmissions (OQ-35) |
| Dhammapada (Pali), with the Gāndhārī Dharmapada and other parallel collections where available | Sutta Piṭaka (Khuddaka Nikāya); Gāndhārī witness | Collection → vagga → verse | A verse collection; Gāndhārī in romanized or Kharoṣṭhī form |
| A short foundational Mahāyāna sūtra in Sanskrit and Chinese (for example the Heart Sutra), after the first slice works | Selected Mahāyāna sūtra (introduced incrementally) | Short text; several ancient versions | Sanskrit and Chinese versions side by side |

- **Source constraint (D-076, 2026-10-23):** SuttaCentral and Bilara datasets are excluded. This covers their root texts, the translations they distribute, their parallel mappings and `sc-data`, and mirrors of these datasets. Pali, Āgama and parallels data for these candidates must come from independent sources with verified provenance, licence and AI-use permissions. Parallels must be supported by independent scholarly references.
- **Sub-questions for the owner:**
  - Which non-canonical Gospels count as "Gospels" and are "available"? For example: sayings and narrative gospels, infancy gospels, Nag Hammadi texts titled "Gospel", fragmentary unknown gospels. **Recommended:** texts that are traditionally titled or scholarly classified as gospels, with the classification source recorded.
  - Which witnesses come first? **Recommended:** those with machine-readable transcriptions under usable licenses, starting with witnesses relevant to the chosen passages.
  - Which Mahāyāna sūtras, and when? **Recommended:** one short sūtra once the Pali–Āgama slice works.
- **Recommended default:**
  - **First slice:** one canonical Gospel with witnesses, one non-canonical Gospel, one or two Pali discourses with their Āgama parallels, and the Dhammapada. Expand category by category after that.
  - ~~Phase 1 counts as complete when each D-059 category has at least one authentic representative, or a documented availability gap.~~ **Rejected by D-070.** A minimal authentic corpus is enough for the MVP. A documented gap never counts as implemented. The Phase 1 completion criteria are decided after M02 (OQ-38).
  - uk/ru translations may be missing for some works. That also exercises the fallback policy.
- **Decide by:** M02.

#### OQ-14 · Licensing policy and deployment mode
- **Status: Resolved.**
  - Deployment → **D-054**: Phase 1 is local-first and initially private, and the architecture must not prevent multi-user deployment.
  - Licensing research policy → **D-074**:
    - public domain, CC0 and CC BY have priority, under their conditions;
    - CC BY-SA, CC BY-NC and special licenses are evaluated individually;
    - sources with unclear rights may be catalogued but are not ingested without a sufficient legal basis;
    - AI processing, storage, public display and redistribution are assessed separately.
  - Future public deployment direction → **D-099** (2026-10-25): a low-cost European VM without an AI runtime. The exposure rules still apply before it.

  The analysis below is kept for context.
- **Why it matters:** non-commercial status does not grant redistribution rights (D-028). Whether the site is public determines what may be displayed.
- **Alternatives:**
  - (a) private, local research use only;
  - (b) a public website;
  - (c) local now, public later with license-aware exposure.
- **Recommended default:** **(c)**.
  - Phase 1 is local and private (A-01).
  - Ingest only sources that are public domain (with a recorded justification) or that have explicit licenses.
  - Record exposure permissions per version (SEC-04).
  - Respect repository terms of use: no scraping where it is forbidden.
  - Revisit before any public deployment.
- **Decide by:** M02 (policy). Before any public deployment (exposure rules).

#### OQ-15 · Editorial content: authorship and sourcing
- **Status: Resolved → D-051** (Prompt 01A). Claude may draft tradition descriptions and introductory text from verifiable sources. The text stays distinguishable from primary texts, contains no fabricated references or facts, and is reviewed before it is treated as authoritative (LIB-19). The analysis below is kept for context.
- **Why it matters:** the home page and tradition pages need introductions and descriptions. The right panel is reserved for facts and quotations. This text is not imported source material, but it must still be neutral and must not be fabricated (INT-01, INT-03, A-08).
- **Alternatives:**
  - (a) the owner writes or approves every editorial text;
  - (b) Claude drafts, the owner reviews, and the text is published as editorial with *AI-assisted* recorded in provenance;
  - (c) descriptions imported from licensed reference sources.
- **Recommended default:** **(a) or (b)**.
  - Mark texts as *editorial*, and give sources for factual claims.
  - AI-assisted drafts are never published without owner review. Whether the UI shows an *AI-assisted* marker is the owner's call; the strict reading of D-029 suggests it should.
  - Right-panel quotations come only from authentic corpus passages, linked to the reader.
  - Facts come only with sources.
- **Decide by:** before M05 (demo wording), M07 (seed data).

#### OQ-16 · Localized bibliographic metadata
- **Why it matters:** titles, descriptions and names in en, uk and ru (L10N-09) must come from somewhere legitimate and be labeled honestly.
- **Alternatives:**
  - source-provided localized titles;
  - established conventional titles with a reference (for example traditional book names in Ukrainian and Russian Bible translations);
  - owner-written editorial translations;
  - machine translation, labeled as such.
- **Recommended default:**
  - Titles from established usage or sources.
  - Descriptions as editorial translations reviewed by the owner.
  - **No unlabeled machine translation.** Machine translation is allowed only if the owner approves it, and only with a *machine-translated* marker.
  - Fallback order: UI language → English → original or any available language, with a language marker.
- **Decide by:** M03 (model), M07 (data).

#### OQ-17 · Translation fallback details
- **Why it matters:** the order is approved (D-039), but tie-breakers and edge cases decide what users actually see.
- **Open details:**
  - tie-breakers within a language;
  - whether an original-language edition counts in step 2 (A-05);
  - language matching rules;
  - what happens to an open work when the UI language changes while the content language follows the UI.
- **Recommended default:** the algorithm in [UI_UX_GUIDELINES §20](UI_UX_GUIDELINES.md):
  - tie-breakers: curated default, then completeness, then key order;
  - BCP 47 primary-subtag matching, never equating distinct languages;
  - an open work keeps its version, and a notice offers to switch.
- **Decide by:** M03 (model), M09 (behavior).

### Localization and UX

#### OQ-18 · Options for the preferred content language
- **Why it matters:** the preferred language may be a language that is not a UI language, such as Ancient Greek (A-04).
- **Alternatives:** only en/uk/ru; en/uk/ru plus every language present in the corpus; any BCP 47 language.
- **Recommended default:** *Same as interface language*, then the UI languages, then every language that has at least one publishable text version, with localized display names.
- **Decide by:** M05 (presentation), M09 (behavior).

#### OQ-19 · Persistence and sync of preferences
- **Status:** open. D-042 approves local preservation before authentication and permits browser local storage. The mechanism is decided in M04 (recommended: R-17).
- **Why it matters:** UI language, content language, theme and reader settings must survive refreshes and sessions (L10N-05, CLP-11, UX-03). Later they sync with accounts (D-042).
- **Alternatives:** local storage; cookies (needed for culture with server-side rendering); account storage (P2).
- **Recommended default:**
  - **Local storage** with the keys listed in UI_UX_GUIDELINES §18, read before app start in WebAssembly.
  - P2 sync is opt-in. On conflict, the most recent explicit change wins.
  - Every storage access tolerates storage being unavailable.
- **Decide by:** M04 (P1 mechanism), M14 (sync).
- **As built (note of 2026-11-09):** the M05 frontend keeps the UI language, theme, preferred content language and reading text size in browser `localStorage` (`wwwroot/js/preferences.js`, keys `rt.ui-culture`, `rt.theme`, `rt.content-language` and `rt.reader.font-size`). Every access tolerates storage being unavailable. This records the implementation, which follows the recommended default. **The question stays open:** no decision entry records the mechanism.

#### OQ-20 · Ancient language processing
- **Why it matters:** search, comparison and translation analysis (D-064) for the Phase 1 originals need normalization, tokenization and lemmas that PostgreSQL does not provide (TECHNICAL_CONSTRAINTS §7.3). Phase 1 originals: Koine Greek, Coptic, Pali, Classical Chinese, Sanskrit, Gāndhārī. Phase 2: Biblical Hebrew, Aramaic.
- **Alternatives:**
  - normalization rules only (diacritics, points, final forms);
  - plus lemma search from licensed morphological datasets;
  - plus external NLP tools run at import time.
- **Recommended default:** derived normalization per script from P1 (M10). Lemma-based search only where licensed morphological data exists (identified in M02). Character n-grams or trigrams for Classical Chinese. **LLMs never generate lemmas or morphology** (CAI-16).
- **Decide by:** M02 (data availability), M10 (implementation).
- **M02 outcome (2026-10-23): data availability recorded.**
  - Coptic SCRIPTORIUM: lemma and part of speech per word (CC BY).
  - Digital Pāḷi Dictionary (CC BY-NC-SA).
  - STEPBible TAGNT (CC BY, no redistribution of raw files).
  - Nestle 1904 morphology (CC0).
  - No openly licensed Classical Chinese lemmatization was evaluated.
  - See [research/SOURCE_CATALOG.md](research/SOURCE_CATALOG.md). The implementation choice remains for M10.

#### OQ-21 · Original-language script handling in the UI
- **Why it matters:** the Phase 1 scripts need specific handling: Greek, Coptic, Han, Devanagari and possibly Kharoṣṭhī (RTL). So do lacuna and uncertainty markings in transcriptions, combining marks, passage number placement, optional diacritic display toggles and transliteration display. Hebrew RTL follows in Phase 2.
- **Recommended default:** show text exactly as stored. Mark transcriptions as in UI_UX_GUIDELINES §12.9, and handle RTL as in §21. Diacritic toggles and transliteration are postponed (Future); when built, they are computed for display only.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-22 · Fonts and font licensing
- **Why it matters:** readability, script coverage and legal redistribution (D-037).
- **Alternatives:**
  - the candidates in UI_UX_GUIDELINES §4: Inter or IBM Plex Sans; Literata or Noto Serif; Gentium Plus; Noto Sans Coptic; Noto Serif TC; Noto Serif Devanagari; Noto Sans Kharoshthi; and for Phase 2, Ezra SIL or Noto Serif Hebrew;
  - system font stacks only;
  - a hosted font CDN.
- **Recommended default:** **self-hosted OFL fonts** from that candidate list, with the license files committed. Choose by testing real passages in M05 (R-10).
- **M05 status (2026-10-30, run 20261027-001 task 015, accepted; cross-browser and cross-platform verification still open):** two candidates are applied, each for one script only, as delegated UI choices (UX-04). For Coptic: Noto Sans Coptic 2.004, self-hosted with its `OFL.txt`. It was tested on the Coptic demonstration in Chrome on Windows 11 ([font register](fonts/README.md)). This is not an owner decision, and the files are not committed. The question stays open for the UI and reading fonts and the other scripts. For Classical Chinese (task 019, accepted with explicit size and platform limits): Noto Serif CJK TC 2.003 Regular, the official full-coverage Taiwan build of the guideline's Noto Serif TC, self-hosted with its licence file ([font register](fonts/README.md#noto-serif-cjk-tc-2003-regular)). The Noto Serif TC subset build lacks a character the specimen shows (爲). The file is 24.5 MB and loads only for `lang="lzh…"` text. It was tested on the Classical Chinese demonstration in Chrome on Windows 11 only. For pointed Hebrew (task 023, accepted with the stated platform and coverage limits): Noto Serif Hebrew 2.004 Regular, one of the guideline's two candidates, self-hosted with its licence file ([font register](fonts/README.md#noto-serif-hebrew-2004-regular)). It is 77.5 KB, applies only to the Hebrew demonstration's specimen, and was tested in Chrome on Windows 11 only.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-23 · Tradition symbols and presentation order
- **Why it matters:** cards need "an appropriate symbol or icon" (UX-06), but the platform must stay neutral and avoid heavy religious iconography (INT-01). Order can also suggest a ranking.
- **Alternatives:**
  - symbols: widely recognized symbols drawn in one consistent monochrome line style. Phase 1 needs only two: a cross and a Dharma wheel. A Star of David or menorah, and a Hindu symbol, come in Phase 2. Other options: building-type icons from the Material icon set (availability in MudBlazor to verify), or abstract monograms;
  - order: alphabetical by localized name, which gives Buddhism, Christianity in en, uk and ru; or the order of the owner's scope decision (Christianity, Buddhism).
- **Recommended default:** **simple, generic, widely recognized symbols** in one monochrome style with identical size and weight. Avoid denomination-specific variants (for example a particular cross form) unless the owner chooses one deliberately. Order alphabetically by localized name.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-24 · UI prototype scope and demonstration data
- **Constraints from Prompt 01A:**
  - The prototype is a functional UI implementation, so language switching and localized UI elements are mandatory in it (D-055).
  - Editorial drafts may appear, visibly marked as drafts (D-051).
- **Why it matters:** the prototype must validate layout, themes and three languages without fabricating religious content (INT-03).
- **Recommended default:**
  - Scope as in UI_UX_GUIDELINES §22.
  - Demonstration metadata uses **neutral placeholders**, visibly marked (for example "Demonstration work A").
  - Script-rendering checks use only **short authentic excerpts with recorded provenance** from public-domain sources, or none at all.
  - A visible *Demonstration data* banner.
  - No invented dates, attributions or quotations.
- **Decide by:** before M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-25 · Reader pagination unit and URL scheme
- **Why it matters:** server-side pagination (RDR-02), deep links (RDR-05), default selection and reload-safe culture switching all depend on it.
- **Alternatives:** paging by structural division (chapter, vagga); a fixed number of segments per page; cursor-based infinite scrolling.
- **Recommended default:**
  - One page per **structural division**, with sub-pages for very long divisions.
  - Culture-neutral URLs that contain the work key, version key, division and selected reference (R-12).
  - A selection change replaces the history entry; a page change pushes one.
- **Decide by:** M03 (model), M04 (routing).

### Search

#### OQ-26 · Search implementation details
- **Why it matters:** relevance, performance and honest behavior for every language (SRCH-*).
- **Open details:**
  - FTS configuration per language (Ukrainian dictionary options);
  - index strategy;
  - ranking formula and preferred-language boost;
  - trigram thresholds;
  - cost of snippet highlighting;
  - reference parser design (localized book names and abbreviations).
- **Recommended default:**
  - Per-language generated `tsvector` columns with GIN indexes.
  - A trigram GIN index on normalized text.
  - Relevance ranking with an additive boost for the preferred language.
  - Reference parsing per scheme in the application layer, with localized name tables taken from sources.
- **Decide by:** M10.

#### OQ-27 · Multilingual search behavior
- **Why it matters:** results must favor the preferred language without hiding others (D-015, SRCH-07–SRCH-09).
- **Recommended default:**
  - Default scope: all languages, preferred language boosted.
  - The language filter is always visible.
  - Cross-language retrieval only through an explicitly labeled semantic mode (M11+).
  - **Queries are never translated silently.**
  - Transliteration-insensitive matching is a later option.
- **Decide by:** M10 (lexical), M11 (semantic).

### AI

#### OQ-28 · Hardware profile and AI model selection
- **Why it matters:** local AI must run acceptably on the owner's hardware (D-018).
- **Observed (2026-10-22):** RTX 5070 Laptop GPU with 8 GB VRAM, Core i7-14650HX, about 32 GB RAM, Windows 11.
- **Alternatives:**
  - Embeddings: multilingual models such as the BGE-M3 or multilingual-E5 families (candidates, unverified for ancient languages).
  - Generation: quantized instruct models of about 7–9B parameters from open-weight families (for example Qwen, Llama, Gemma, Mistral), sized to fit 8 GB VRAM.
- **Recommended default:**
  - Choose by a **documented evaluation** on corpus samples: retrieval quality, including originals; faithfulness of explanations; uk/ru output quality.
  - Record the results in docs (CAI-17).
  - Confirm whether production use will run on this machine.
- **Partly answered (D-099, D-100, 2026-10-25):** AI preparation and analysis run on the owner's local computer as background or batch work. The public deployment needs no GPU. The model evaluation stays in M11 and M12.
- **Decide by:** M04 (hardware assumptions), M11 (embeddings), M12 (generation).

#### OQ-29 · Local inference runtime
- **Why it matters:** deployment in Compose, GPU access from Docker on Windows (WSL 2), and the API surface behind the AI ports (D-030).
- **Alternatives:**
  - Ollama;
  - llama.cpp server;
  - Hugging Face Text Embeddings Inference (embeddings only);
  - ONNX Runtime in-process (embeddings);
  - vLLM (heavier, Linux and GPU oriented).
- **Recommended default:** one containerized runtime serving embeddings and generation over HTTP, if the quality of both is acceptable. Ollama or the llama.cpp server are the simplest candidates. Keep in-process ONNX as the fallback for embeddings. Adapters may use `Microsoft.Extensions.AI` abstractions; application ports remain project-owned.
- **Topology (D-099, D-100, 2026-10-25):** the runtime belongs to local AI processing on the owner's computer. It is never part of the initial public deployment. How local processing is hosted is OQ-55.
- **Decide by:** M04 (topology), M11 (selection).

#### OQ-30 · Relationship taxonomy and review workflow
- **Why it matters:** relationship types and their meaning drive what users believe (CAI-08, CAI-13). Owner review adds trust.
- **Recommended default:**
  - Start from the provisional taxonomy in [DOMAIN_GLOSSARY §3.8](DOMAIN_GLOSSARY.md), with written definitions and examples.
  - Coarse confidence levels.
  - A review status: *unreviewed* by default, *owner-reviewed*, or *rejected* (hidden but retained).
- **Decide by:** M03 (model), M12 (final taxonomy).

#### OQ-31 · AI output and response language
- **Status: Resolved in principle → D-049** (Prompt 01A). Explanations do **not** have to be generated in en, uk and ru in every analysis job. Structured results, evidence references, explanations and their localized versions are kept apart where practical. On-demand localization with persistent caching should be considered (R-18). Pre-generation is an optional optimization. **Still open:** the concrete mechanism (M12) and the assistant's answer language (M17). Alternative (a) below is no longer the recommended default.
- **Why it matters:**
  - **Phase 1:** AI explanations are persisted (D-031), but users read in three UI languages.
  - **Phase 3:** the answer language must be the UI language by default, unless the user explicitly requests another (RA-06).
- **Alternatives for Phase 1 explanations:**
  - (a) generate them in en, uk and ru during the analysis job;
  - (b) generate in English only and show a language marker;
  - (c) generate on demand per language and cache the result. This triggers inference on page views, which conflicts with CAI-10 unless it runs as a queued job.
- **Recommended default:**
  - **(a)** while the corpus is small. Each stored explanation carries its language tag, and missing languages fall back with a marker. Check uk/ru quality during the evaluation (OQ-28).
  - For the assistant: the UI language by default, plus a one-click *answer in ⟨question language⟩* option when the question's language differs.
- **Reconciliation needed (D-099, D-101, 2026-10-25):** the initial public deployment has no AI runtime, so it cannot localize explanations on demand. Alternative (c) and R-18 assume a runtime next to the serving application. **Candidate, not an approved decision:** pre-generate the explanations during local processing (alternative (a)) and publish them with the prepared results (OQ-56); a missing language falls back with a marker. The answer language of the assistant (M17) also depends on OQ-57.
- **Decide by:** M12 (explanations), M17 (assistant).

### Process and repository

#### OQ-32 · Verification without unit tests
- **Status: Resolved → D-050** (Prompt 01A), changed by [D-141](DECISIONS.md#d-141) on 2026-12-24: unit tests are allowed. The rest of this entry is the history of the question. Integration tests are allowed when functionality or data-integrity risks justify them. Automated smoke checks are used for technical verification, and UI end-to-end tests follow in Phase 2 (INF-12).
- **Why it matters:** unit tests are excluded (D-019), yet verification is mandatory. Whether automated *integration* tests count as excluded is unclear.
- **Alternatives:**
  - (a) manual checks plus scripted smoke checks (`.http` files, PowerShell or `curl` scripts, health checks), with no test projects;
  - (b) also allow integration test projects (API plus a real PostgreSQL in Docker);
  - (c) automated tests only from Phase 2 (UI tests).
- **Recommended default:** **(a)** until the owner decides otherwise. Ask the owner whether (b) is acceptable before M08, when import pipelines get complex.
- **Decide by:** M04/M06.

#### OQ-33 · Version control and repository hygiene
- **Status: Resolved → D-048** (Prompt 01A). The official repository is `https://github.com/serhii-pitenko-dev/ReligionTexts.git` on GitHub.
- **Configuration verified on 2026-10-22:**
  - Before setup, the remote was reachable with the owner's stored credentials, **empty** (no refs) and private (not visible anonymously).
  - `D:\ReligionTexts` was not yet a repository. It was initialized on branch `main` without changing any existing file.
  - `origin` points to the official URL.
  - A `.gitignore` covering the D-048 categories was added.
  - The result of the initial push is reported in the Prompt 01A task report.
- **Why it matters:** `D:\ReligionTexts` is **not a Git repository**. Documentation and decisions have no history, and later milestones need safe rollback.
- **Alternatives:**
  - a local Git repository only;
  - plus a private remote (for example GitHub);
  - plus a public remote later.
- **Recommended default:**
  - **Initialize local Git now** (R-15).
  - Ignore rules for source files, model weights, Docker volumes, build output and secrets (`.env`).
  - Add a private remote at the owner's discretion.
  - Claude commits only when asked.
- **Decide by:** now (before M02).

#### OQ-34 · Project code license and public availability
- **Why it matters:** this governs whether and how the code can be shared. It is independent of the content licenses, which are recorded per source.
- **Alternatives:** private (no license); a permissive license (MIT, Apache-2.0); a copyleft license (GPL-3.0, AGPL-3.0).
- **Recommended default:** keep the code private until a public release is considered, then decide. Content licensing always follows each source.
- **Decide by:** before any public release.

### Textual history and translation analysis (added in Prompt 02A)

#### OQ-35 · Parallel discourses and textual traditions
- **Status: Resolved in principle → D-071.** Distinct textual witnesses and textual traditions are preserved and linked by **evidence-supported** parallel relationships. It is **not** decided in advance that corresponding discourses always share one Work identity, or are always separate Works. **Still open:** the physical domain modeling, decided in M03 from the actual source formats. Alternative (c) below is **no longer a default**. The examples (Thomas, Pali/Āgama) are left for M03 to decide case by case.
- **Why it matters:** a Pali sutta and its Chinese Āgama parallels (and Sanskrit or Gāndhārī versions) are versions of a discourse transmitted by different early schools. How they are modeled affects work identity, lists, character counts, timelines and the "same work in several traditions" logic. The same question arises elsewhere: the Coptic and Greek forms of the Gospel of Thomas, and several Chinese translations of one Mahāyāna sūtra.
- **Alternatives:**
  - (a) one work per discourse, with each transmission as a textual tradition;
  - (b) separate works linked by source-attested parallel relations;
  - (c) a hybrid: separate works by default, optionally grouped into a *parallel cluster* that asserts no identity, and one work with several textual traditions only where scholarship treats them as the same text.
- **Recommended default:** **(c)**. It avoids asserting identity where scholarship sees independent transmissions (D-058, D-063). Coptic and Greek Thomas would be one work with two textual traditions. Pali and Āgama discourses would be separate works linked as parallels.
- **M03 recommendation (Prompt 03A, R-24):** separate works linked by an undirected `TextualRelation` whose type comes from its evidence (Taishō note, catalogue cluster, Anālayo & Bucknell, Anālayo 2011 for MN 10 ↔ MA 98); one work with several textual traditions only with a cited scholarly basis (Thomas); catalogue clusters stay evidence, never transitive groups; section correspondences as a manual alignment with *no counterpart* links ([DOMAIN_MODEL §6.8, §9 D](architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-36 · Attestation data sources and status rules
- **Status: Resolved in principle → D-072.**
  - Every status must be supported by verifiable manuscript coverage, transcription data or scholarly evidence.
  - AI-generated hypotheses are never represented as verified manuscript observations.
  - Unknown and incomplete evidence is always represented explicitly.

  **Still open:** which data exists (M02) and the exact precedence rules (M03). Under D-072, a "curated assessment" below is acceptable only when it cites scholarly evidence.
- **Why it matters:** the five attestation statuses (D-063) must be derived honestly, and the possible sources differ: transcriptions with lacuna and coverage markup, critical apparatus datasets, or curated assessments. Telling *physically missing or damaged* apart from *outside manuscript coverage* requires knowing a witness's original extent, which is often unknown.
- **Alternatives:**
  - (a) derive statuses only from transcriptions, alignment and coverage;
  - (b) import them from apparatus datasets;
  - (c) curate them manually;
  - (d) combine the three, with precedence rules and provenance per status.
- **Recommended default:** **(d)**.
  - Apparatus data, or curated assessments that cite scholarly evidence (D-072), are used where available, each with its source.
  - Otherwise statuses are derived from aligned transcriptions.
  - Any uncertainty gives *insufficient evidence*.
  - When a witness's original extent is unknown, passages beyond its surviving text are *outside manuscript coverage*, with the note "original extent unknown". They are never *physically missing* and never *absent*.
- **Decide by:** M02 (which data exists), M03 (rules and model).
- **M02 outcome (2026-10-23):** the data sources are identified.
  - Christianity: NTVMR transcriptions (lacuna, supplied text, correction layers and "no data" semantics); CNTR presence/absence codes; the SBLGNT apparatus.
  - Buddhism: edition apparatus (Taishō notes via CBETA; BJT footnotes; VRI notes).
  - See [research/SOURCE_FORMAT_ANALYSIS.md](research/SOURCE_FORMAT_ANALYSIS.md) and [research/TEXTUAL_VARIANTS_CASE_STUDIES.md](research/TEXTUAL_VARIANTS_CASE_STUDIES.md).
  - The precedence rules remain for M03.
- **M03 recommendation (Prompt 03A, R-25):** default (d), made concrete: per-locus attestation records with evidence items; derivation rules per status (for example *physically missing* needs gap markup or a cited loss of material, not just missing transcription); disagreeing evidence resolves to *insufficient evidence* with a conflict flag unless a cited, reviewed resolution exists; three coverage concepts (transcription coverage, extant coverage, original extent) ([DOMAIN_MODEL §6.5–§6.6](architecture/DOMAIN_MODEL.md)). Display of unreviewed rule-derived absence: OQ-46.

#### OQ-37 · Timing of word-level translation analysis
- **Status: Resolved → D-073.** Word-level translation analysis stays in the domain and architectural requirements (M03, M04). The full functionality is built **after** the foundational witness and translation comparison capabilities. An earlier, limited version happens only if later planning justifies it. The analysis below is kept for context.
- **Why it matters:** D-064 makes translation analysis central and asks to *plan* linguistic analysis, translation alignment and alternative word meanings (TRA-03, TRA-04). Building them needs licensed lexical, morphological and alignment data. The timing also affects how large the MVP is.
- **Alternatives:**
  - (a) late Phase 1, after M10;
  - (b) Phase 2, alongside the M13 expansion;
  - (c) Phase 3, in M16.
- **Recommended default:** model it in M03. Decide the timing once M02 has reported what data is available. The earliest candidate is right after M12, as a Phase 1 extension; the latest is M16.
- **Decide by:** after M02.

### Added before M02 (final clarifications)

#### OQ-38 · Phase 1 completion criteria
- **Why it matters:** the MVP and Phase 1 completion are different (D-070). A minimal authentic corpus is enough for the MVP. Completing Phase 1 needs criteria that fit the realistic availability of the D-059 corpus. A documented research gap never counts as an implemented work.
- **Alternatives:**
  - (a) minimum counts of works per D-059 category;
  - (b) a named list of must-have works and witnesses;
  - (c) capability-based criteria plus corpus thresholds;
  - (d) a combination.
- **Recommended default:** do not decide before M02. Base the criteria on the M02 availability report (per category, with licenses). Keep documented gaps visible as gaps.
- **Decide by:** after M02, before planning any post-MVP Phase 1 work.
- **M02 outcome (2026-10-23):** the availability report per D-059 category is in [research/SOURCE_CATALOG.md](research/SOURCE_CATALOG.md) §4 and [research/LANGUAGE_COVERAGE.md](research/LANGUAGE_COVERAGE.md). The owner can now decide the criteria.

#### OQ-39 · Review of provisional uk/ru textual-criticism terminology
- **Why it matters:** the Ukrainian and Russian terms for textual criticism in UI_UX_GUIDELINES §17 are proposals, for example the words for witness, variant, lacuna and the five attestation statuses. They must stay reviewable and must not be presented as final (D-075).
- **Alternatives:**
  - (a) owner review only;
  - (b) owner review plus a native-speaker specialist in textual criticism;
  - (c) adopt terms from established Ukrainian and Russian scholarly literature, with references.
- **Recommended default:** (b), using (c) where references exist. Record the chosen term and its basis, and keep the provisional marker until the review is recorded (L10N-15).
- **Decide by:** before M09 sign-off. The M05 prototype may show the terms as provisional.
- **Register (2026-11-06):** the terms are kept in [TERMINOLOGY.md](TERMINOLOGY.md), which took over UI_UX §17's term table. A review outcome is recorded there and here.

### Added at the end of M02 (Prompt 02E): licensing and acquisition decisions

These come from [research/LICENSING_ASSESSMENT.md](research/LICENSING_ASSESSMENT.md) §7. They block the **ingestion** of the affected datasets, not M03 domain modelling.

#### OQ-40 · Pali Text Society edition on GRETIL
- **Why it matters:** the PTS MN file states both "licensed under … CC BY-SA 4.0" and "provided … for scholarly purposes only". Neither statement is treated as overriding the other.
- **Alternatives:**
  - (a) ask the PTS (info@palitextsociety.org) which statement governs, and whether storage, display, indexing, embeddings and non-training LLM analysis count as scholarly use;
  - (b) use PTS page numbers as locators only.
- **Recommended default:** (b) now; (a) in parallel. VRI is the primary Pali text meanwhile.
- **Decide by:** before importing any PTS text (M08).

#### OQ-41 · Sri Lanka Tripitaka Project (BJT) text
- **Why it matters:** the distributor's archived statement mixes "non-commercial", "public domain" and an unspecified "GNU license". The rights in the printed edition were not determined.
- **Recommended default:** catalogue only. Consider tipitaka.lk (CC BY-ND 4.0, Sinhala script, verbatim only) if a BJT witness is needed.
- **Decide by:** before importing any BJT text.

#### OQ-42 · AI processing of non-commercial sources (VRI, CBETA, Bingenheimer, Ṭhānissaro, Barkovskyi)
- **Why it matters:** VRI's terms and CBETA's statement are silent on AI.
  - CBETA's CC BY-NC-SA licence covers non-commercial processing under a conservative reading (ShareAlike applies to publicly shared adapted outputs).
  - VRI's one-line terms leave embeddings and LLM analysis **uncertain**.
- **Alternatives:**
  - (a) accept the conservative reading for CBETA, and decide on VRI;
  - (b) ask VRI and CBETA for written confirmation;
  - (c) exclude these texts from AI processing.
- **Recommended default:** (b) for VRI before AI processing. (a) for CBETA, with the ShareAlike handling recorded.
- **Decide by:** before any embeddings or AI analysis of Buddhist texts (M11).

#### OQ-43 · INTF contact for NTVMR retrieval
- **Why it matters:** the NTVMR robots.txt disallows the API path for crawlers and asks bulk data consumers to contact the INTF.
- **Recommended default:** contact the INTF before automated retrieval, and agree the method (API with throttling, or documented exports).
- **Decide by:** before M08 imports.

#### OQ-44 · Commercial outlook
- **Why it matters:** the Christianity MVP sources allow commercial use. **No verified source of Chinese Āgama text does**, and the Pali options are non-commercial, unresolved or verbatim-only.
- **Recommended default:** confirm that non-commercial terms are acceptable for the foreseeable project. Keep commercial suitability recorded per dataset (LICENSING_ASSESSMENT §6).
- **Decide by:** before any change of business model or public deployment (D-054).

### Added in M03 (Prompt 03A): domain, persistence and deployment details

#### OQ-45 · Which use governs private local reading
- **Status: Resolved → D-094.** *PrivateReading* is a usage type separate from *PublicDisplay* and requires the appropriate storage and private-reading rights. D-084 now has nine uses. The scope of "private" is recommended in R-39 (the local operator only). The analysis below is kept for context.
- **Why it matters:** D-084 lists eight uses but no separate "private reading". In the Phase 1 profile (local, private, D-054), reading a stored text is private research use. If it also required *public display*, datasets whose display terms are unclear could not even be read locally.
- **Alternatives:**
  - (a) private reading requires *local storage* only; *public display* applies only to a public or multi-user profile;
  - (b) private reading requires both *local storage* and *public display*.
- **Recommended default:** (a) ([PROVENANCE_AND_RIGHTS §5](architecture/PROVENANCE_AND_RIGHTS.md)).
- **Decide by:** M03 sign-off; needed by M07.

#### OQ-46 · Display of rule-derived *absent where text survives* before review
- **Status: Resolved → D-095.** Attestation status and review status are separate; unreviewed inferred findings are labelled **provisional**; *insufficient evidence* stays an evidence outcome. This replaces the earlier recommendation (b) below. The definition of "inferred" against direct observations is recommended in R-38.
- **Why it matters:** M02 found that an empty verse container means *absent where corresponding text survives* only if the page context supports it, and that "automatic rules can propose it; a reviewer confirms" (TEXTUAL_VARIANTS_CASE_STUDIES §2.4, D-072).
- **Alternatives:**
  - (a) show the proposed status with a visible *derived, not yet reviewed* marker and its evidence;
  - (b) show *insufficient evidence (review pending)* until a reviewer confirms;
  - (c) show nothing until review.
- **Recommended default:** (b) for *absent where text survives*, because it is the status most easily over-read as removal. *Present* and lacuna-based *physically missing or damaged* are shown when derived.
- **Decide by:** M03 sign-off; needed by M08.

#### OQ-47 · Character count for transcriptions with several reading layers
- **Status: Resolved → D-096.** Counts are specific to a text version and a reading layer; user-facing counts include displayed whitespace and punctuation; no complex counting infrastructure. Mechanism: TEXT_STORAGE_STRATEGY §3.5. The default layer per source is confirmed in M08.
- **Why it matters:** a witness with corrections has more than one text (first hand, corrected). LIB-14 shows one count per text version.
- **Alternatives:** the first-hand projection; the final (corrected) projection; both.
- **Recommended default:** show the **first-hand** count (supplied text excluded), labelled with its layer, and offer the corrected count on request. Single-layer versions show their `base` count.
- **Decide by:** M03 sign-off; needed by M08.

#### OQ-48 · Database key types
- **Resolved → [ADR 0004](adr/0004-one-postgresql-database.md)** (confirmed by the owner on 2026-12-24): UUIDv7 for aggregate roots, `bigint` for high-volume rows. The text below is history.
- **M04A blueprint (2026-10-23):** applies the recommended default (UUIDv7 for aggregate roots, `bigint` for segments and divisions). The owner accepted the blueprint as the implementation baseline (Prompt 04B). Since blueprint step 3 (2026-10-25) the domain types use it: UUIDv7 assigned in the domain factories for aggregate roots (and for `DatasetVersion`), `long` keys for divisions and segments, assigned by the database from step 4. No decision entry records this yet.
- **Alternatives:** UUIDv7 everywhere; `bigint` identity everywhere; UUIDv7 for aggregates plus `bigint` for high-volume rows inside a revision.
- **Recommended default:** the mixed option ([PERSISTENCE_DESIGN §5](architecture/PERSISTENCE_DESIGN.md)). Public identifiers are stable keys in every case (LIB-07).
- **Decide by:** M04; needed by M07.
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-49 · Host storage locations for source files and backups
- **Why it matters:** D-083 requires source archives to stay apart from the PostgreSQL data directory and out of the application image. On Windows, a named volume is fast but less visible from the host; a host directory is easy to inspect and back up but slower through Docker's file sharing.
- **Recommended default:** a host directory outside the repository (for example under `D:\ReligionTexts-data\`) for source files and backups, mounted into the API container; a named volume for PostgreSQL data ([DOCKER_DEPLOYMENT §4](architecture/DOCKER_DEPLOYMENT.md)). Paths outside `D:\Development\ReligionTexts` (the repository; earlier `D:\ReligionTexts`) need the owner's approval.
- **Decide by:** M06.

#### OQ-50 · Migration execution in local development; database roles
- **Status: Partly resolved → D-092.** A one-off migration process may use the backend image (no separate project or image), and migrations are never applied during normal API startup. **Still open:** whether the local `docker compose up` runs `migrate` automatically before `api` or migrations stay a separate explicit command, and the database roles.
- **Alternatives (execution):** explicit `docker compose run --rm migrate` before `up`; `migrate` as a dependency of `api` in local Compose (`service_completed_successfully`); manual `dotnet ef database update` for IDE work.
- **Recommended default:** the explicit command, plus manual updates for IDE work, so local practice matches deployment ([DOCKER_DEPLOYMENT §6](architecture/DOCKER_DEPLOYMENT.md), R-36).
- **Roles:** an owner role for migrations (DDL) and an application role for the API (DML only).
- **Decide by:** M04; implemented in M06.

#### OQ-51 · Backend solution granularity
- **Status: Resolved → D-085.** Exactly five production projects (Domain, Application, Infrastructure, Api, Web); modules are folders (D-086). The analysis below is kept for context.
- **Alternatives:** Domain, Application and Infrastructure projects per module (compiler-enforced Onion rules); one project per module with folders (fewer projects, rules enforced only by review and scripts); a separate Contracts project per module in addition.
- **Recommended default (superseded by D-085):** three projects per module, contracts as the public namespace of Application.
- **Decide by:** done.

### Added with the owner decision "Simplify the Monolith" (2026-10-23)

#### OQ-52 · Where justified integration tests live
- **Resolved → [ADR 0001](adr/0001-modular-monolith-five-projects.md)** (confirmed by the owner on 2026-12-24): one integration test project. The text below is history.
- **Status: Answered by the owner in the M04A brief (2026-10-23).** A single optional integration-test project does not count toward the five-production-project limit. It is created only when a risk justifies it (D-050).
- **Why it matters:** D-085 allows exactly five **production** projects. D-050 allows integration tests where a functionality or data-integrity risk justifies them (for example imports, attestation derivation, the rights policy). An integration test needs code that runs against a real PostgreSQL. Unit-test projects were excluded then (D-019, superseded by D-141).
- **Alternatives:**
  - (a) one non-production integration-test project, created only when the first justified test is written;
  - (b) integration checks as scripts against the running stack (`.http` files, PowerShell), with no test project;
  - (c) test commands inside the Api host (not recommended: test code in production).
- **Recommended default:** (b) until a risk needs assertions that scripts cannot express well; then (a), with the owner's approval and with every test naming the risk it covers (INF-12).
- **Decide by:** M06 (approach), M08 (first data-integrity risks).
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-53 · May Application reference the provider-independent EF Core package?
- **Resolved → [ADR 0002](adr/0002-cqrs-own-mediator.md)** (confirmed by the owner on 2026-12-24): EF Core types through `IAppDbContext`. The text below is history.
- **Status: Answered by the owner in the M04A brief (2026-10-23).** Yes: provider-independent EF Core types may be used in Application through `IAppDbContext` where this avoids unnecessary abstraction; Domain stays persistence-independent. INF-03 acceptance updated accordingly.
- **Why it matters:** D-088 says that EF Core is already an appropriate persistence abstraction and that there should be no repository per entity, and the handlers live in Application (D-085). The simplest way to satisfy both is an `IAppDbContext` interface in Application exposing `DbSet<T>`, which needs the `Microsoft.EntityFrameworkCore` package in Application. D-078 says that Application stays independent of infrastructure **implementations**. The provider (Npgsql), PostgreSQL SQL and Dapper would stay in Infrastructure. INF-03's acceptance criterion says "Domain and Application projects reference no infrastructure or web packages", and its wording would need an update.
- **Alternatives:**
  - (a) Application references `Microsoft.EntityFrameworkCore` only; handlers use `IAppDbContext` (R-32);
  - (b) Application defines a few task-specific persistence interfaces, implemented with EF Core in Infrastructure; no EF Core package in Application;
  - (c) command and query handlers that touch the database live in Infrastructure (conflicts with D-085's placement of handlers in Application).
- **Recommended default:** (a), the least code for the first slice. If (a) is chosen, INF-03's acceptance wording is updated to "Domain references no infrastructure, web or AI packages; Application references no database provider, web framework or AI SDK".
- **Decide by:** M04.
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

### Added with the owner decision on the database and deployment (2026-10-25)

#### OQ-54 · PostgreSQL image and deployment files of the application database
- **Resolved → [ADR 0007](adr/0007-docker-compose-and-deployment.md)** (confirmed by the owner on 2026-12-24): the official `postgres:18` image by digest and the files in `backend/`; database roles stay OQ-50. The text below is history.
- **Context (D-098, D-099):** the application database is a dedicated PostgreSQL database in its own container, with its deployment configuration under `backend/`, and the initial public deployment does not need pgvector. The blueprint baseline ([§2, §4, §9](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices)) uses PostgreSQL 18 from a `pgvector/pgvector` image, checks `vector`, `pg_trgm` and `btree_gist`, and places `docker-compose.yml`, `docker-compose.dev.yml` and `.env.example` at the repository root.
- **Open:**
  - the image: keep a pgvector-bundled image or use a PostgreSQL image without pgvector; the tag and digest. The extension check no longer has to include `vector`; `pg_trgm` (M10) and `btree_gist` (from M08) are still needed;
  - the exact file names and paths under `backend/`, and the path changes listed in [blueprint §12.1](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#121-implementation-notes) for step 6;
  - the database name, role, ports and credentials handling: the blueprint values (`religiontexts`, `127.0.0.1` bindings, password from `.env`) are the implementation baseline, not decisions. D-098 does not approve them. Database roles stay OQ-50.
- **Why it matters:** step 6 creates these files. The image determines which extensions are available to the application database.
- **Recommended default:** none yet. It is chosen in step 6 after the extension check. PostgreSQL 18 stays the baseline major version (blueprint §4).
- **Current observation (2026-11-09):** the local stack runs the official `postgres:18` image pinned by digest (`sha256:edb0c08d…`, PostgreSQL 18.6), as the §2 note of 2026-10-26 and [M06_ACCEPTANCE_REPORT §10.3](M06_ACCEPTANCE_REPORT.md#103-owner-questions) record. This is the as-built state only. The choice of image and deployment files above stays open.
- **Decide by:** blueprint step 6.
- **Register (2026-11-06):** listed in [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record. It has no D-ID.

#### OQ-55 · Storage and hosting of future local AI processing
- **Context (D-100):** AI preparation and analysis run on the owner's local computer as background or batch work, and may eventually use their own storage for embeddings, intermediate results, job state and model metadata. Nothing of it is created at the current stage.
- **Open:**
  - the storage technology and structure. PostgreSQL with pgvector stays the preferred vector solution (D-004). Any other store needs its own decision record (D-035, D-081);
  - how local processing is hosted and started, and how many DbContexts it needs. D-085 still forbids a sixth production project without owner approval;
  - where the inference runtime (OQ-29) and its model cache live;
  - how local processing reads the texts it analyses. Only datasets whose usage verdicts allow embeddings or RAG/LLM inference may be processed (D-084, D-094).
- **Constraints already in force:** derived data stays separate from authentic text (D-027, CAI-04); every vector records its configuration (CAI-04); results are labelled and traceable (INT-06).
- **Recommended default:** none yet. Designed in M11.
- **Decide by:** M11.
- *Dated note (2026-12-08, [D-122](DECISIONS.md#d-122), [D-123](DECISIONS.md#d-123); not a resolution):* the storage technology for M11 is decided: one local PostgreSQL analysis database with pgvector (D-122). As built in run 20261208-001, task 001 (an isolated container, PostgreSQL 18.7 with pgvector 0.8.7, database `rt_m11_analysis`, about 161 MB): the analysis units with their segment, revision and language (`analysis_unit`, `input_revision`); the model and encoding configurations (`encoding_config`: model repository and revision, prompt, pooling, precision, dimension, token limit); one vector table per dimension (`embedding_384`, `embedding_1024`, `embedding_1536`), each keyed by segment and configuration; the retrieval method and its parameters (`retrieval_method`); the candidates with rank and score (`candidate`) and the per-source record that a source was retrieved, even with no candidates (`candidate_source`); runs with their timings and memory (`analysis_run`); and a reference to the recorded usage authorization (`usage_authorization_ref`, [D-121](DECISIONS.md#d-121)). An owner role writes; a read-only role (`default_transaction_read_only`, SELECT only) serves DBeaver and the reader API (D-123). The models ran as local batch jobs, outside the five production projects; no sixth project was created. **Still open:** hosting and starting of local processing beyond these scripts, the inference runtime's place (OQ-29), backups and retention of the analysis database, and its schema beyond M11.
- *Dated note (2026-12-24, [D-127](DECISIONS.md#d-127); partly resolved for the M11 results):* the storage of the M11 results is decided: the application database `religiontexts`, schemas `processing`, `embeddings` and `semantics`, vectors as `real[]` (implemented in source, not applied; [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md)). Still open: hosting and starting of local processing (D-135), the inference runtime's place, and whether a database that computes similarity locally gets pgvector (OQ-60).

#### OQ-56 · Publication of prepared analysis results to the public database
- **Context (D-099, D-100):** prepared results are eventually published from local processing to the public ReligionTexts database. The protocol, synchronization and format are not designed. The public deployment has no embeddings or vector indexes and needs no connection to the owner's computer.
- **Open:**
  - what is published: for example similar-passage results per scope (CAI-06, RDR-10), classifications and explanations with their localized versions (CAI-08, CAI-18, RDR-11), and their provenance (model, configuration, input revisions, INT-06);
  - how it is transferred, and how published results refer to text-version revisions that exist in both places;
  - superseding and withdrawal of published results (CAI-12);
  - the rights check under the *Public* deployment profile before publication ([PROVENANCE_AND_RIGHTS §9](architecture/PROVENANCE_AND_RIGHTS.md#9-future-operation)).
- **Related, also not decided by D-098–D-101:** how imported texts and their metadata reach the public database.
- **Why it matters:** in the public deployment, the *Similar passages* and *AI analysis* sections can only show published results.
- **Recommended default:** none yet.
- **Decide by:** M11 (similar passages) and M12 (analysis results), before a public deployment shows them.
- *Dated note (2026-12-08, [D-123](DECISIONS.md#d-123); not a resolution):* for the local M11 stand the owner chose that the reader API reads the local analysis database directly with its read-only role, so nothing is published or copied. This question stays open for the public deployment.

#### OQ-57 · Query-time AI features in a public deployment
- **Context:** D-099 constrains the **initial** public deployment. Some later features need inference when a user asks: semantic and hybrid query search (SRCH-13, SRCH-14, *Future*, M16) and the AI Research Assistant (RA-01–RA-11, Phase 3, M17). Prepared results cannot answer new free-text questions.
- **Open:** how these features are offered once they are planned. Phases stay unchanged (D-101).
- **Recommended default:** none yet.
- **Decide by:** when M16 and M17 are planned.

### Added with M12.1 (the owner's 14 decisions, 2026-12-24)

#### OQ-58 · Which use authorizes the M11 NLI results
- **Context:** D-121 authorizes embeddings only. Run 20261208-001 task 003 ran the NLI classifiers on that task's instruction and asked the owner to record the permission (`data/verification/20261208-001/task003/report.ru.md`). No NLI authorization exists in any database; `llm_inference` is denied.
- **Open:** a new local, non-commercial `llm_inference` authorization for the four revisions, or a ruling that D-121's embeddings authorization covers local NLI (`NLI_USE=embeddings`).
- **Why it matters:** the transfer's gate G6 stops without it (runbook decision N1); D-131 requires an explicit check per use.
- **Decide by:** before stage 3 of [M12_1_MIGRATION_RUNBOOK](M12_1_MIGRATION_RUNBOOK.md).

#### OQ-59 · Recording D-121 on the main database
- **Context:** the stand records D-121's embeddings authorization; the main database (8080) does not, and its embeddings verdict is denied.
- **Open:** whether and when to apply `rights record ebible-russyn` on main (runbook decision N2).
- **Decide by:** before stage 9 of the runbook (main site).

#### OQ-60 · pgvector in the unified database
- **Context:** D-127 puts vectors in the application database as `real[]`, which needs no extension; the site reads only precomputed results (D-099 unchanged). New similarity computation inside `religiontexts` (a future re-embedding or new model) would need vector search there, which needs pgvector and so a different PostgreSQL image for that database.
- **Open:** whether future local computation runs in the application database (image with pgvector) or in a processing environment that writes results back.
- **Recommended default:** decide with the executor design (D-135); nothing needs it now.

#### OQ-61 · A read-only role for the analysis reader
- **Context:** M11's reader used a read-only role on the separate store; on the unified schemas the API uses its normal connection inside a read-only transaction.
- **Open:** whether to add a dedicated read-only role for the reader (runbook N5). Optional hardening; parity does not depend on it.

#### OQ-62 · Retiring the separate M11 store
- **Context:** the M11 store `rt_m11_analysis` stays running and unchanged; it is the rollback path during the cutover.
- **Open:** when to stop it, and how long to keep its backup (runbook N4). Never before the stand's switch is accepted.

## 4. Tensions found in the brief and how the documents resolve them

| # | Tension | Resolution in the documentation |
|---|---|---|
| T-01 | "Three equally important pillars", yet the AI Research Assistant only arrives in Phase 3 | Equal importance applies to **design**: the Phase 1 data model must support citations, epistemic categories and provenance (RA-10). Delivery stays phased (D-002, D-024). |
| T-02 | "All available translations" vs. copyright limits | Long-term goal, subject to rights evaluation before ingestion (D-028, IMP-03). |
| T-03 | "No unit tests" vs. mandatory verification and Phase 2 UI tests | **Resolved → D-050 and D-141.** Unit tests are allowed since 2026-12-24. Integration tests are allowed when risks justify them, smoke checks are automated, and UI end-to-end tests come in Phase 2. |
| T-04 | Preferred content language "follows UI language", but useful content languages include non-UI languages | The preference can be any corpus language, defaulting to *follow UI* (A-04, OQ-18). |
| T-05 | Phase 1 AI explanations must be persisted, but users read in three languages | **Resolved → D-049.** Structured results stay language-independent. Explanations are localized on demand with persistent caching (to be considered, R-18), or pre-generated as an optional optimization. *Reopened in part by D-099 and D-101: a public server without an AI runtime cannot localize on demand (OQ-31).* |
| T-06 | Right panel "reserved for future content" vs. "no misleading controls" | Static, non-interactive panel in P1; quotations only from authentic, sourced passages later (UI_UX_GUIDELINES §8, OQ-15). |
| T-07 | Tradition introductions and descriptions are needed, but nothing may be fabricated | **Resolved → D-051.** Claude drafts from verifiable sources. The text is marked as editorial and reviewed before it becomes authoritative (LIB-19). |
| T-08 | Each tradition "should have a symbol" vs. neutrality and "avoid excessive iconography" | Generic, monochrome, equal-weight symbols (OQ-23, INT-01). |
| T-09 | "Character count" listed per work, but counts differ by version | Counts are per text version and always shown with their version (LIB-14, OQ-11). |
| T-10 | "Prioritize the preferred content language" vs. "don't exclude other languages" in search | A ranking boost, not a filter; the language filter is explicit and visible (SRCH-07, SRCH-08). |
| T-11 | Normalization for search vs. preserving authentic text | Normalized forms are derived data only. No destructive Unicode normalization of authoritative text (INT-08, TECHNICAL_CONSTRAINTS §7.6). |
| T-12 | "Change the UI language at any time" vs. WebAssembly culture switching that needs a reload | The URL carries the reading context, so a reload loses nothing (R-12, OQ-02). |
| T-13 | BCE dates required, but .NET date types cannot represent them | Custom historical date model (OQ-10, DATA-12). |
| T-14 | "Translation fallback" vs. a work whose original language does not survive | Labels for *earliest attested language*. Never call a translation "original" (CLP-09). |
| T-15 | No authentication in Phase 1, but import and admin operations exist | Admin operations are local-only, CLI or disabled by configuration until Phase 2 (SEC-01, R-13). |
| T-16 | Approved Secondary Highlight `#B3925D` vs. accessible contrast | **Resolved → D-052.** `#B3925D` is decorative (measured 2.3–2.9:1). `#8A6A35` serves functional non-text elements (at least 3.96:1 on all light backgrounds and states). Gold text uses `#7E6030` (R-19). See UI_UX_GUIDELINES §2.4. |
| T-17 | "Do not import texts yet" vs. a prototype that needs sample content | Neutral placeholders and only authentic, provenance-recorded excerpts (OQ-24). |
| T-18 | "A UI language change must not replace a manual selection", but what about a default selection on an open work? | Recommended: an open reading context keeps its version; a notice offers to switch (OQ-17, UI_UX_GUIDELINES §18). |
| T-19 | Phase 1 is local-first and private, yet the architecture must not prevent multi-user deployment | **Resolved → D-054.** Multi-user readiness criteria (INF-18) and license-aware exposure (SEC-04). Authentication remains Phase 2. |
| T-20 | Localization is mandatory from the first functional UI (the M05 prototype), but some L10N-14 criteria need real data | **Resolved → D-055.** M05 demonstrates every criterion that applies with labeled demonstration data. All ten are verified on real data from M09 (L10N-14). |
| T-21 | The original brief put Judaism in Phase 1; Prompt 02A moves it to Phase 2 | **Resolved → D-059, D-061.** D-023 is marked *Superseded* rather than deleted. Requirements, journeys, UI and roadmap were updated (UX-06 shows two traditions in Phase 1). |
| T-22 | "Ancient manuscript witnesses" are in Phase 1, but there is no manuscript image viewer in Phases 1–3 | **Resolved → D-066.** Machine-readable transcriptions plus external archive links for verification (TXH-04, LIB-11). |
| T-23 | AI explanations of textual differences could suggest removal, addition or originality | **Resolved → D-063.** TXH-03 applies to the UI, the API and AI (CAI-09, CAI-17 evaluation). |
| T-24 | Translation comparison is central, but numerical accuracy rankings are forbidden | **Resolved → D-064.** Differences are described with evidence (TRA-01, TRA-02). AI never rules which translation is correct. |
| T-25 | RTL support is a mandatory Phase 1 capability (L10N-11), but Hebrew content moves to Phase 2 | **Confirmed by the owner (D-069).** RTL stays mandatory in Phase 1. It is verified with authentic RTL samples, for example Syriac or Kharoṣṭhī witnesses if included, or labeled prototype samples. Full verification with Hebrew content comes in M13. |
| T-26 | The Phase 1 scope gained textual depth (witnesses, Āgamas, Sanskrit, Gāndhārī, Mahāyāna sūtras), which risks a larger MVP | **Resolved → D-070.** The MVP runs on a minimal authentic corpus. Phase 1 completion has separate criteria, set after M02 (OQ-38), and documented gaps never count as implemented. Categories are introduced incrementally (A-09, D-059). The first slice is small (OQ-13). The variant apparatus, the attestation timeline and word-level analysis stay Future (TXH-06, TL-10, OQ-37). |
| T-27 | Phase 1 includes local embeddings, similar passages and AI explanations (M11, M12), but the initial public deployment has no AI runtime, GPU, embeddings, vector indexes or pgvector (D-099) | **Direction set → D-100, D-101.** Computation runs as local AI processing on the owner's computer, and prepared results are published to the public database. The phases are unchanged. Open details: OQ-55 (local storage), OQ-56 (publication), OQ-31 (explanation localization), OQ-57 (query-time AI in later phases). |
