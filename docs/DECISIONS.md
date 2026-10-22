# Decision Register — ReligionTexts

**Last updated:** 2026-10-22
Related: [TECHNICAL_CONSTRAINTS](TECHNICAL_CONSTRAINTS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md)

This register is the **authoritative list of approved decisions**. Approved decisions are binding for all implementation work.

## Rules

- **Statuses:**
  - **Approved**: decided by the owner.
  - **Proposed**: awaiting the owner.
  - **Superseded**: replaced by a later decision.
  - **Rejected**: considered and declined.
- Decisions are never edited silently. To change one, add a new decision that supersedes it, give the rationale, and set the old entry to *Superseded by D-xxx*.
- Provisional recommendations (section 2) are **not** decisions. They become decisions only when the owner approves them.
- **Only the owner approves decisions** (brief §15, Rule 22). Claude never adds an approved architectural decision on its own. It proposes one as *Proposed* in this register or as a recommendation (R-xx), then waits for the owner.
- The "Source" column refers to the owner's initial brief ("Prompt 01", given as §x) or to the follow-up decisions of **Prompt 01A** ("P01A").
- D-001–D-020 follow the numbering of the brief's required decisions. D-021–D-047 record further statements from the same brief. In the Prompt 01A review, each of them was re-checked against the brief's wording, and the corrections are listed in §3. D-048 onward record owner decisions from Prompt 01A.
- The Rationale column explains a decision. Where the brief gives no reason, it is a neutral summary and adds no requirements.

## 1. Approved decisions

| ID | Decision | Category | Rationale | Status | Source |
|---|---|---|---|---|---|
| D-001 | The project name is **ReligionTexts**. | Product | Owner decision | Approved | P01 intro |
| D-002 | The three product pillars (Digital Library, Comparative AI Analysis, AI Research Assistant) are **equally important**. Delivery is incremental. | Product | The value comes from combining reliable sources with AI analysis and evidence-based answers. Early design must serve all three pillars. | Approved | §1 |
| D-003 | **PostgreSQL** is the primary database. | Architecture | One mature database for relational data, full-text search, vectors and relationships keeps the MVP simple. | Approved | §7.1 |
| D-004 | **pgvector** is the preferred initial vector search solution. | Architecture | Avoids a separate vector database. Embeddings stay transactional next to their metadata. | Approved | §7.2 |
| D-005 | **PostgreSQL Full-Text Search and `pg_trgm`** are the preferred lexical search solutions. | Architecture | Built in, no extra infrastructure. Limits for ancient languages are handled by normalization and morphological data. | Approved | §7.3 |
| D-006 | The backend is a **modular monolith** using **Onion Architecture** and **CQRS**, with dependency injection. | Architecture | Clear boundaries without distributed-system cost. Suits a personal research project. | Approved | §6.2 |
| D-007 | A **custom Mediator** is implemented: request/response dispatch and handler resolution through DI. **MediatR is not used.** A third-party mediator library would not be a custom implementation. | Architecture | Owner decision. Keeps dispatch explicit, minimal and dependency-free. Only basic request/response dispatch and DI-based handler resolution are required. | Approved | §6.2 |
| D-008 | The frontend uses **Blazor** and **MudBlazor**. | Architecture | One .NET stack across frontend and backend. MudBlazor provides theming and a component library. | Approved | §6.1, §6.3 |
| D-009 | The visual direction is **Modern Academic / Digital Humanities**. | UI/UX | Conveys credibility, neutrality and readability. Avoids both devotional and enterprise-dashboard aesthetics. | Approved | §8.1 |
| D-010 | Starting light palette: Background `#F7F6F2`, Surface `#FFFFFF`, Primary `#243C48`, Accent `#237C7A`, Secondary Highlight `#B3925D`. | UI/UX | Calm, neutral, scholarly. Other colors are derived with accessible contrast (see UI_UX_GUIDELINES §2). | Approved | §8.3 |
| D-011 | **Light and dark themes** are required, with a theme switcher. The choice persists locally before authentication exists. | UI/UX | Long reading and research sessions need both. | Approved | §8.4 |
| D-012 | **English, Ukrainian and Russian** UI localization is mandatory in **Phase 1**, from the first functional UI release. D-055 confirms that this includes the interactive prototype. | Localization | The intended audience reads these languages. Localization must not be retrofitted. | Approved | §10 |
| D-013 | Users can **change the UI language at any time** using a selector in the main layout. The choice persists across navigation, refreshes and sessions. | Localization | Core usability requirement | Approved | §10.2 |
| D-014 | **UI Language** and **Preferred Content Language** are separate preferences. | Localization | Reading a text in one language with the interface in another is a normal research scenario. | Approved | §10, §10.3 |
| D-015 | The Preferred Content Language influences **default translation selection** and **search relevance**. It never restricts access. | Localization | Sensible defaults without hiding material | Approved | §10.3, §10.4, §10.8 |
| D-016 | **All available translations remain accessible** regardless of the UI language. | Localization | The library must not shrink to the UI language. | Approved | §10.4 |
| D-017 | **Standard .NET localization mechanisms** (`.resx`, `IStringLocalizer`, `CultureInfo`) are the preferred initial approach for UI strings. | Localization | Well supported, no extra dependencies, extensible to more languages | Approved | §10.1 |
| D-018 | The core application must support **local AI**. Paid cloud AI services must never be mandatory for basic functionality. | Architecture | Cost, privacy and independence for a non-commercial project | Approved | §5 |
| D-019 | **Unit tests are explicitly excluded.** Code quality and runtime verification remain mandatory. | Process | Owner preference. Verification relies on builds, startup and smoke checks. | Approved (clarified by D-050) | §13.2 |
| D-020 | **UI tests are planned for Phase 2.** Playwright is a candidate to evaluate. | Process | Automated UI verification once the UI stabilizes | Approved | §13.2, §12.2 |
| D-021 | Frontend and backend are **separate applications** that communicate through **explicit API contracts**. Domain logic does not live in UI components. | Architecture | Clean boundaries and independent evolution | Approved | §6.3 |
| D-022 | **Docker and Docker Compose** provide the local environment. All initial infrastructure should be practical to run locally through Docker Compose. | Infrastructure | Reproducible local setup | Approved | §6.1, §7.6 |
| D-023 | Phase 1 traditions: **Christianity, Judaism, Buddhism**. Phase 2 adds **Hinduism**. More traditions must be addable without substantial redesign. | Product | Structural diversity first, then expansion | Approved | §3 |
| D-024 | The product phases (P1 Library and Foundational Analysis, P2 Expansion and User Features, P3 Advanced AI Research) are preserved. Milestones may refine them but never redefine them. | Product | Stable scope framework | Approved | §12 |
| D-025 | **Canonical status is relative** to a tradition or community. The same work may belong to several traditions. | Domain | Canons differ between and within traditions. | Approved | §3.3 |
| D-026 | **Flexible textual hierarchies** with stable passage identifiers. There is no universal Book → Chapter → Verse model, and a biblical verse is not the universal unit. | Domain | Buddhist, rabbinic, Hindu and other structures differ. | Approved | §4, §4.3 |
| D-027 | **Original source content is preserved independently** of UI translations, normalization, search indexes, embeddings and AI output. | Domain / Data | Integrity and reproducibility | Approved | §4.5, §7.2 |
| D-028 | **Provenance and licensing** are recorded for every imported source. Redistribution rights are evaluated **before** ingestion. | Product / Data | Legal safety and traceability | Approved | §2.3, §2.5, §3.4 |
| D-029 | **No fabricated content** (texts, quotations, translations, manuscript references, academic sources, dates, relationships). AI output is always labeled and distinguishable from primary sources. **AI-generated translations are never presented as authentic published translations** (Rule 21, recovered in Prompt 01A). | Product | Core research integrity | Approved | §2.3, §5.5, §10.9, §15 Rule 21 |
| D-030 | AI capabilities sit behind **application-level interfaces** so providers and models can change without touching domain logic. No AI orchestration frameworks without justification. **Ollama is optional**, not mandatory. | Architecture | Provider independence and simplicity | Approved | §5.6 |
| D-031 | Large-scale analysis runs **asynchronously**. Relationships and analysis results are **persisted**, not recomputed when a page opens. | Architecture | Performance and reproducibility | Approved | §5.3 |
| D-032 | **Background processing** starts inside the modular monolith. It supports progress, status, retries, failure reporting and recovery after restarts. | Architecture | Avoids premature infrastructure | Approved | §5.4 |
| D-033 | Relationships between texts, passages and concepts are stored in **PostgreSQL**. No graph database in the MVP. | Architecture | Sufficient for MVP scale. Criteria for revisiting are in TECHNICAL_CONSTRAINTS §7.4. | Approved | §7.4 |
| D-034 | Large source files, manuscript images, PDFs and original import files **may be stored outside PostgreSQL**, preferably in simple local file storage or Docker volumes. Their identity, origin, content hash (where appropriate), import metadata, licensing and links to database records are preserved. The architecture allows later migration to object storage. | Data | Simplicity with a migration path | Approved | §7.5 |
| D-035 | **No Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector database, Kubernetes or microservices** in the MVP without a documented, concrete requirement. | Infrastructure | Infrastructure simplicity | Approved | §6.2, §7.6 |
| D-036 | **Desktop-first** responsive design. Tablets and phones remain usable: side panels become drawers, tabs or stacked sections. | UI/UX | Comparative research benefits from multiple panels. | Approved | §8.6 |
| D-037 | **Sans-serif** typography for the UI and **serif** for long religious texts, with Unicode fallbacks for all supported scripts. Only fonts confirmed as legally distributable are used. | UI/UX | Readability, script coverage, legal safety | Approved | §8.5 |
| D-038 | The UI **never shows functioning-looking controls for unimplemented features**. | UI/UX | Honesty and clarity | Approved | §9.1, §9.4 |
| D-039 | Default text version order: **(1) Preferred Content Language → (2) English → (3) deterministic fallback**. The actual language, translation and edition are **always displayed**, and a fallback is never passed off as the preferred language. | Localization | Predictable, honest defaults. Tie-breakers are recommended in UI_UX_GUIDELINES §20 (OQ-17). | Approved | §10.4 |
| D-040 | The Preferred Content Language **follows the UI language until the user sets it explicitly**. Changing the UI language never overrides an explicit content language or a manual translation selection in the current reading context. | Localization | Respects explicit user intent | Approved | §10.3, §10.4 |
| D-041 | The language selector shows native names (**English, Українська, Русский**). On a first visit the browser language is used if supported, otherwise English. | Localization | Recognizable, predictable | Approved | §10.2 |
| D-042 | Before authentication, preferences (UI language, content language, theme) are **preserved locally on the client** and persist across navigation, refreshes and sessions. Browser local storage is permitted. The exact mechanism is chosen during frontend architecture design (OQ-19, R-17). After Phase 2 authentication, preferences may optionally sync with the user account. | Localization | Works without accounts. Sync arrives later. | Approved | §8.4, §10.2 |
| D-043 | **Claude Code is the primary implementation agent.** It plans, implements, builds, runs, verifies, fixes and documents. The owner sets requirements, reviews and decides. | Process | Owner's chosen workflow | Approved | §13, §13.1 |
| D-044 | The root has `README.md` and `CLAUDE.md`. The backend and frontend projects each get their own pair. Every `CLAUDE.md` requires reading its `README.md` first. Documentation is the source of truth for approved decisions. | Process | Durable context for agent-driven development | Approved | §13.3 |
| D-045 | Delivery happens in **small, independently verifiable milestones**, each with scope, dependencies, outputs, acceptance criteria and verification steps. The owner recommends a dedicated UI prototype milestone (M05) before extensive implementation. | Process | Risk reduction | Approved | §13.4 |
| D-046 | Historical dates use **BCE / CE** notation. Dates may be approximate, ranges or disputed, and multiple hypotheses are supported. | Domain / UI | Neutral, standard academic notation | Approved | §2.2, §4.4, §9.3 |
| D-047 | Color is never the only carrier of meaning. Specific religions get no arbitrary colors without a clear design rationale. | UI/UX | Accessibility and neutrality | Approved | §8.3 |
| D-048 | **Version control:** **Git** is the version control system and **GitHub** is the approved hosting platform. The official repository is `https://github.com/serhii-pitenko-dev/ReligionTexts.git`, with default branch `main`. The local development directory is `D:\ReligionTexts`. Future development work uses this repository. The repository excludes secrets and credentials, local AI model files, generated outputs, downloaded corpora, database files and Docker volumes, and other unsuitable large or sensitive files (enforced by `.gitignore`). | Process / Infrastructure | One authoritative history for agent-driven development | Approved | P01A §2 (OQ-33), §3 |
| D-049 | **AI explanation localization:** explanations do **not** have to be generated in en, uk and ru in every analysis job. Where practical, analysis keeps four things apart: (1) language-independent structured results (type, confidence, method); (2) evidence and source-passage references; (3) human-readable explanations; (4) localized representations of those explanations. **On-demand localization with persistent caching** should be considered. Pre-generating several languages is an optional optimization, not an architectural requirement. AI explanations and translations always stay distinguishable from authentic source material. | AI / Localization | Avoids multiplying analysis cost while explanations stay available in the UI language | Approved | P01A §2 (OQ-31) |
| D-050 | **Testing:** unit tests remain excluded (D-019). **Integration tests are allowed** when functionality or data-integrity risks justify them. **Automated smoke checks** are used for technical verification. UI end-to-end tests remain planned for Phase 2 (D-020). "No unit tests" never means "no automated testing". | Process | Risk-based automation without unit-test overhead | Approved | P01A §2 (OQ-32) |
| D-051 | **Editorial content:** Claude may draft tradition descriptions and introductory text **using verifiable sources**. Editorial content is always distinguishable from primary religious texts, contains no fabricated references or historical facts, and is **reviewed before it is treated as authoritative or approved**. | Product / Content | Neutral introductions without fabrication | Approved | P01A §2 (OQ-15) |
| D-052 | **Highlight colors:** Secondary Highlight `#B3925D` is approved for **decorative accents**. A darker derived color such as `#8A6A35` may be used for **functional elements** when it meets accessibility contrast requirements, verified against the actual backgrounds and component states (UI_UX_GUIDELINES §2.4). The approved palette (D-010) remains the foundation. | UI/UX | `#B3925D` measures 2.3–2.9:1 on light backgrounds, below text and non-text minimums | Approved | P01A §2 |
| D-053 | **Milestone numbering M01–M17** ([ROADMAP](ROADMAP.md)) is accepted, provided the original product phases, goals and dependencies are preserved. | Process | Phase 2 milestones come before Phase 3 ones | Approved | P01A §2 |
| D-054 | **Deployment:** Phase 1 is **local-first** and initially intended for **private use**. The architecture must **not prevent future deployment for multiple users**. | Product / Architecture | Personal research tool first, with the growth path kept open | Approved | P01A §2 |
| D-055 | **Multilingual support is mandatory from the first functional UI implementation.** An interactive UI prototype demonstrates language switching and localized interface elements where applicable. Localization is not postponed to M09. | Localization | Localization is a foundation, not a retrofit | Approved | P01A §2 |
| D-056 | **Phase 1 AI explanations concern relationships between religious passages.** The general-purpose conversational AI Research Assistant remains a Phase 3 feature. | Product / AI | Clear Phase 1 AI scope | Approved | P01A §2 |
| D-057 | **Decision authority:** no new approved architectural decision is added without the owner's authorization. Claude records proposals as *Proposed* decisions, recommendations or open questions. | Process | Keeps this register authoritative | Approved | §15 Rule 22 (recovered in P01A) |

## 2. Provisional recommendations (not approved)

These are proposals from M01. Each links to the open question where the owner decides.

| ID | Recommendation | Decide in | Related |
|---|---|---|---|
| R-01 | Use **.NET 10 (LTS)** for all projects. SDK 10.0.302 is already installed. | M04 | OQ-01 |
| R-02 | Use **standalone Blazor WebAssembly** for the frontend, served as static files and calling the backend API. | M04 | OQ-02 |
| R-03 | Organize application features as **vertical slices inside the Onion layers** (feature folders), keeping dependency rules intact. The owner described this as "a recommendation, not yet approved". | M04 | TECHNICAL_CONSTRAINTS §3 |
| R-04 | Use **EF Core with Npgsql** for persistence and migrations. Use hand-written SQL where search or vector queries need it. | M04 | OQ-04 |
| R-05 | Build a **PostgreSQL-backed job table** processed by in-process hosted workers, with no external job infrastructure. | M04 | OQ-05 |
| R-06 | Use **"Text Version"** as the umbrella term for any concrete stored text of a work (original-language edition, manuscript transcription or translation). | M03 | DOMAIN_GLOSSARY |
| R-07 | Represent historical dates internally with **astronomical year numbering**, precision and qualifiers. Display them in BCE/CE without year zero. Consider EDTF (ISO 8601-2) for interchange. | M03 | OQ-10 |
| R-08 | Define **character count** per text version as Unicode extended grapheme clusters of the authentic segment text, excluding markup and reference labels. | M03 | OQ-11 |
| R-09 | Adopt the **derived color tokens** in UI_UX_GUIDELINES §2–3, which keep the approved base palette and add accessible variants. *Partly adopted by D-052* (`#8A6A35` for functional elements). The verified contrast table is in UI_UX_GUIDELINES §2.4. | M05 | UI_UX §2 |
| R-10 | Font candidates under the SIL Open Font License: Inter or IBM Plex Sans for the UI; Literata or Noto Serif for reading; Gentium Plus for Greek; Noto Serif Hebrew or Ezra SIL for Hebrew; Noto Serif Devanagari for Sanskrit. Self-host them. | M05 | OQ-22 |
| R-11 | Target **WCAG 2.2 level AA**. | M05 | REQUIREMENTS UX-11 |
| R-12 | Make the **URL the source of truth for the reading context** (work, text version, passage). | M04 | OQ-25 |
| R-13 | **Do not expose administrative and import operations publicly** before Phase 2 authentication exists. Use a local-only binding, a CLI, or a configuration-disabled admin surface. | M04 | SEC-01, OQ-14 |
| R-14 | Use the structurally diverse **initial corpus candidates** listed in OQ-13, subject to M02 licensing research. | M02 | OQ-13 |
| R-15 | **Initialize a Git repository** now, with ignore rules for source files, model weights and volumes. **Adopted → D-048.** The local repository was initialized on `main` and connected to the official GitHub repository on 2026-10-22. | Done | OQ-33 |
| R-16 | Publish an **OpenAPI document** from the backend as the explicit API contract. | M04 | OQ-03 |
| R-17 | Use **browser local storage** for pre-authentication preferences, read before the app starts (WebAssembly). The brief permits this (D-042). | M04 | OQ-19 |
| R-18 | Localize explanations **on demand with persistent caching**. Keep structured results language-independent, and pre-generate other languages only as an optimization (D-049). | M12 | OQ-31 |
| R-19 | Gold text token `highlight-text` `#7E6030` for gold-colored text on any light background (≥ 4.6:1). `#8A6A35` for non-text markers. Links inside tinted containers use `primary` instead of the accent color. | M05 | D-052, UI_UX §2.4 |

## 3. Change log

| Date | Change | Reason |
|---|---|---|
| 2026-10-22 | Register created: D-001–D-047, R-01–R-16 | Prompt 01 |
| 2026-10-22 | D-001–D-047 re-checked against the brief. All are directly supported by it. Wording corrected where an entry was stronger than the brief: D-007 (custom implementation made explicit), D-022 ("should be practical to run locally"), D-034 ("may be stored outside PostgreSQL"; hash "where appropriate"), D-042 (approved part: preserved locally; local storage moved to R-17) | Prompt 01A §3 review |
| 2026-10-22 | D-029 now cites Rule 21. D-019 is clarified by D-050. D-012 cross-references D-055. | Recovered truncated rules; OQ-32 decision; first-functional-UI clarification |
| 2026-10-22 | D-048–D-057 added. R-15 adopted. R-09 partly adopted. R-17–R-19 added. | Prompt 01A owner decisions |
