# CLAUDE.md — ReligionTexts

Standing instructions for Claude Code. Claude is the primary implementation agent. The owner (an experienced .NET backend developer) sets requirements, reviews results and makes architectural and product decisions.

## Before any task

1. Read [README.md](README.md), then [docs/README.md](docs/README.md), the documentation map, and [docs/STATUS.md](docs/STATUS.md), the current state. Then read the documents that apply to the task:
   - Scope and acceptance: [docs/REQUIREMENTS.md](docs/REQUIREMENTS.md), [docs/ROADMAP.md](docs/ROADMAP.md)
   - Approved decisions: [docs/DECISIONS.md](docs/DECISIONS.md) (authoritative; the index of all D-IDs), [docs/architecture/ARCHITECTURE_DECISIONS.md](docs/architecture/ARCHITECTURE_DECISIONS.md) (the full records of the architectural decisions), [docs/TECHNICAL_CONSTRAINTS.md](docs/TECHNICAL_CONSTRAINTS.md)
   - Domain terms: [docs/DOMAIN_GLOSSARY.md](docs/DOMAIN_GLOSSARY.md)
   - Domain model and architecture (M03): [docs/architecture/](docs/architecture/DOMAIN_MODEL.md) — domain model, modules/Onion/CQRS/Mediator, persistence, text storage, provenance and rights, Docker deployment
   - Any UI work: [docs/UI_UX_GUIDELINES.md](docs/UI_UX_GUIDELINES.md); for any visible text, [docs/TERMINOLOGY.md](docs/TERMINOLOGY.md) (the en/uk/ru UI terms, all provisional)
   - Unresolved items: [docs/OPEN_QUESTIONS.md](docs/OPEN_QUESTIONS.md)
2. In `backend/` or `frontend/`, also read that project's own `README.md` and `CLAUDE.md` first.
3. Inspect the existing code before planning. Do not assume structure.

## Non-negotiable rules

- **Approved decisions are binding.** Never silently change an approved technology, architecture, scope or phase. If a change seems necessary, explain why and propose a new entry in `docs/DECISIONS.md` (status: Proposed). Wait for owner approval. **Never add a new approved decision yourself** (Rule 22, D-057). Your own ideas are recommendations or open questions.
- **Stack:** .NET / ASP.NET Core backend as a **straightforward modular monolith** (Onion Architecture, CQRS, DI). Blazor + MudBlazor frontend as a separate application. PostgreSQL with Full-Text Search and `pg_trgm`, accessed through **EF Core Code First with the official Npgsql provider** (D-081); SQL or Dapper are allowed for complex reads. Schema migrations never contain religious corpora (D-082). Docker Compose, with one backend image and a separate PostgreSQL image and container (D-083, D-092).
- **Database and deployment (D-098–D-101):** one PostgreSQL database **dedicated to ReligionTexts**, never shared with AI Collaboration Bridge; `public` schema for the catalogue and texts (plus the analysis schemas of D-127); one application DbContext. Its deployment configuration lives **under `backend/`**, and persistence code and migrations stay in `ReligionTexts.Infrastructure`. PostgreSQL never runs inside the API process or the application container. The initial public deployment (a low-cost European VM) needs **no AI runtime, GPU, embeddings, vector indexes or pgvector**. AI work runs later as local processing on the owner's computer and publishes prepared results. Do not create a local AI database or vector storage beyond what an owner decision allows (D-100). For M11, D-122 allowed one local PostgreSQL analysis database with pgvector, separate from the application database; D-123 lets the API read it with a read-only role. **D-127 (2026-12-24) supersedes D-122:** one database `religiontexts` with the functional schemas `processing`, `embeddings` and `semantics` (`public` unchanged); analysis rows reference canonical segments by foreign key (RESTRICT) and hold no text copy, only input hashes; vectors are `real[]` with their configuration's dimension enforced, so the application database needs no pgvector ([UNIFIED_DATABASE_SCHEMA](docs/architecture/UNIFIED_DATABASE_SCHEMA.md)). The schema exists in source (migration `UnifiedAnalysisSchemas`); **it is not applied to any live database and the M11 results are not transferred** until the owner approves [M12_1_MIGRATION_RUNBOOK](docs/M12_1_MIGRATION_RUNBOOK.md). Until then the separate M11 store keeps running and the API reads it when `ConnectionStrings:Analysis` is set. No publication: OQ-56 stays open.
- **Five production projects** (D-085): `ReligionTexts.Domain`, `.Application`, `.Infrastructure`, `.Api`, `.Web`. **Never add a sixth production project without explicit owner approval.** Business modules are folders and namespaces, not projects (D-086). No contracts assemblies, no mandatory `InternalsVisibleTo`, no module-communication framework. One database and one initial DbContext; no schema, view or DbContext per module (D-089). Read-only joins across modules are allowed; restrictions are enforced by application policies (D-090).
- **Keep it simple** (D-088, D-091, D-093): no repository or interface for every entity (EF Core is the persistence abstraction); `text` for ordinary segments, `jsonb` only for structured source content; create features, handlers, tables and jobs only when a feature needs them.
- **Mediator:** use the project's own lightweight custom Mediator (request/response dispatch, handler resolution through DI) for CQRS use cases; it is not a message bus between classes (D-088). **Never add MediatR** or any other third-party mediator library. Do not rebuild MediatR's full feature set.
- **No new infrastructure without a decision record.** That includes Redis, RabbitMQ, Elasticsearch, Neo4j, RavenDB, MongoDB, separate vector databases, Kubernetes, Helm, distributed caches, cloud-specific infrastructure, microservices and AI orchestration frameworks.
- **No unit tests** (D-019). Do not create unit-test projects. "No unit tests" does **not** mean "no automated testing" (D-050). Use automated smoke checks for technical verification. Write integration tests where functionality or data-integrity risks justify them, and name the risk each one covers. UI end-to-end tests come in Phase 2.
- **Source integrity:** never modify authentic source text through normalization, indexing, embeddings or AI. Derived data is stored separately.
- **Provenance and licensing:** every imported text records its source repository, file identity or hash, retrieval date, version and license. Do not ingest a source until its rights status has been evaluated and recorded. Rights are per dataset and edition, never per work, with nine separate usage decisions (including private reading, D-094); an unknown permission is never granted (D-084). The approved MVP corpus is a target scope, not an import authorization (D-097).
- **No fabrication:** never invent religious texts, quotations, translations, manuscript references, academic sources, dates, authorship claims or textual relationships. This applies to code, seed data, documentation and demo data. Demonstration data must be clearly labeled. Use only authentic excerpts with recorded provenance, or neutral placeholders.
- **AI output is always labeled** as AI-generated and is traceable: source passages, text versions, model ID and version, configuration, prompt or method version, and date. A similarity score is never presented as equivalence, contradiction or historical influence. **AI-generated translations are never presented as authentic published translations** (Rule 21).
- **Local AI first:** core features must work with local inference. Paid cloud AI must never be mandatory.
- **Phase 1 AI scope:** explanations of relationships between passages (D-056). The conversational Research Assistant is Phase 3. Keep structured results language-independent and localize explanation text separately. Generating every language up front is not required (D-049). On-demand localization is unresolved, because the public server has no AI runtime (OQ-31, D-101).
- **Evidence first** (D-058): never write code, prompts or text that declares which religion is true, tells users what to believe, or states an unsupported conclusion as a fact.
- **Textual history** (D-063): absence is not removal, older is not original, and transmission is not linear. Use the five attestation statuses and preserve lacuna and coverage markup.
- **No translation accuracy scores** (D-064). **No manuscript image viewer** in Phases 1–3 (D-066).
- **Phase 1 corpus:** Christianity and Buddhism only, within D-059. Respect the D-060 exclusions.
- **Editorial content** (tradition descriptions, introductions) may be drafted **from verifiable sources only**. Mark it as editorial, never fabricate facts or references, and treat drafts as unapproved until the owner reviews them (D-051).
- **Local-first, multi-user-ready:** Phase 1 is private and local, but make no single-user assumptions in the architecture (D-054).

## Localization and UI rules

- UI languages are **en, uk, ru**. All three are mandatory from the first functional UI implementation, including the interactive prototype (D-055). Never hardcode user-facing strings in components. Use `.resx` resources, `IStringLocalizer` and `CultureInfo`.
- UI localization, localized bibliographic metadata and religious text translations are three separate things. Never mix them.
- UI Language and Preferred Content Language are separate settings. Changing the UI language never overrides an explicitly chosen content language or a manually selected translation.
- Never hide translations because of the UI language. Always show the actual language and text version on screen. Never pass off a fallback as the preferred language.
- Follow the Modern Academic guidelines. Theme colors come only from the centralized MudBlazor theme, with no ad-hoc colors. Support light and dark themes. Never use color as the only signal. Do not assign colors to specific religions.
- Never show working-looking controls for features that are not implemented.
- Support Unicode, right-to-left text inside the left-to-right UI (`dir`/`lang` attributes), and the original-language scripts listed in the UI guidelines.

## Verification (mandatory for every code change)

Do as much of this as the task allows, and report what was actually run:

1. Restore dependencies and build every affected project with no errors. Review new warnings.
2. Validate configuration. Apply and verify database migrations where relevant.
3. Start the affected components: `docker compose up` and/or `dotnet run`. Check health endpoints.
4. Run the automated smoke checks for the changed behavior: API calls (`curl` / `.http` files), page loads and health checks. For UI changes, check language switching and translated UI.
5. Where functionality or data-integrity risks justify it, add or run integration tests, for example on imports, migrations, alignment or reference resolution.
6. Investigate and fix failures. Never report unverified work as done. State clearly what could not be verified and why.

## Working style

- One milestone or task at a time. **Do not proceed to the next milestone automatically.**
- Prefer small, explicit, maintainable code over speculative abstraction.
- Update documentation when behavior, decisions or status change: requirements, decisions, open questions, and the current state in [docs/STATUS.md](docs/STATUS.md), which the README and the roadmap link to.
- When a new backend or frontend project is created, give it its own `README.md` and `CLAUDE.md`. That `CLAUDE.md` must tell Claude to read the matching `README.md` before implementation.
- Ask before destructive or sensitive operations, such as deleting data or volumes, force operations, or anything outside `D:\Development\ReligionTexts`.
- Finish each task with a concise report: what changed, what was verified (with results), open issues, and the suggested next step.

## Git (D-048)

- The only repository is the official one: `https://github.com/serhii-pitenko-dev/ReligionTexts.git` (remote `origin`, branch `main`). Do not create other repositories or remotes.
- Commit and push only when the task asks for it. Before committing, review the staged files for secrets and large files, and keep `.gitignore` current.
- Never commit secrets, credentials, `.env` files, local AI models, downloaded corpora, generated datasets, database files or Docker volumes. Commit templates such as `.env.example` instead.
- Never force-push, hard-reset shared history or rewrite published history. If authentication or permissions block a push, report it. Never work around security.

## Environment notes

The host, the shells, the project root and the dated tool observations (.NET SDK, Docker, GPU) are kept in [backend/README.md](backend/README.md#development-environment-dated-observations), the one home of the development environment.
