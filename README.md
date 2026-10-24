# ReligionTexts

ReligionTexts is a non-commercial, AI-assisted platform for comparative religious studies. It collects, preserves, explores, compares and analyzes religious texts from different traditions, historical periods and languages.

It is a **research tool, not a devotional application**, and it is **evidence-first**: **the application provides evidence, and users form their own conclusions** (D-058). It does not promote any religion or theological interpretation. AI never declares which religion is true and never tells users what to believe.

> **Project status (2026-10-23):** Milestone **M01 — Product documentation** is **complete**. It was reconciled with the owner's decisions in Prompt 01A, and its product scope was updated in Prompt 02A (D-058–D-067). The project is connected to its official GitHub repository (see [Repository](#repository)).
>
> Milestone **M02 — Source repository and licensing research** is **complete as research**:
> - **02A** (scope reconciliation): completed.
> - **02B** (Christianity sources): completed.
> - **02C** (Buddhism sources): completed. Its SuttaCentral parts are superseded by D-076.
> - **02D** (licensing, translation coverage and data formats): completed.
> - **02E** (final synthesis): completed.
>
> The recommended MVP corpus is in [INITIAL_CORPUS](docs/research/INITIAL_CORPUS.md), and all sources are listed in [SOURCE_CATALOG](docs/research/SOURCE_CATALOG.md). **The corpus is approved as the target MVP scope (D-097), not as a blanket import authorization.** Each dataset still needs its rights record and authorizations, and permission decisions OQ-40–OQ-44 are open. No dataset is authorized for ingestion yet. The **Phase 1 corpus is not complete** (D-070).
>
> Milestone **M03 — Domain and data model design** is **complete**. The design is in [docs/architecture/](docs/architecture/DOMAIN_MODEL.md). The owner's architecture requirements are recorded as **D-077–D-084**. The owner then **simplified the architecture** ("Simplify the Monolith", **D-085–D-097**) and approved the resulting foundation: a straightforward modular monolith with **exactly five production projects**, logical modules, one PostgreSQL database and one DbContext.
>
> Milestone **M04 — Technical architecture** is **in progress**. M04A delivered the [implementation blueprint](docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md) for the first vertical slice: one demonstration work and edition, stored in PostgreSQL, served by a CQRS query and shown in a basic en/uk/ru reader. The owner approved the blueprint as the implementation baseline, and it is implemented one step at a time:
> - **Step 1** (solution foundation, Prompt 04B): completed. `ReligionTexts.sln` holds exactly five production projects with the approved references, central package management and the `dotnet-ef` tool manifest. See [backend/README.md](backend/README.md) and [frontend/README.md](frontend/README.md).
> - **Step 2** (custom Mediator, `AddApplication()`, application exception types): completed.
> - **Steps 3–8** (domain, persistence, use cases and API, Docker, Web, smoke script): not started.
>
> The projects are still empty shells: no domain model, use cases, database schema, migrations, Docker infrastructure or imported texts exist yet.

## Repository

| | |
|---|---|
| **Official repository** | **https://github.com/serhii-pitenko-dev/ReligionTexts** (the only authoritative repository, D-048) |
| Clone URL | `https://github.com/serhii-pitenko-dev/ReligionTexts.git` |
| Default branch | `main` |
| Local development directory | `D:\ReligionTexts` |
| Hosting / VCS | GitHub / Git |

```
git clone https://github.com/serhii-pitenko-dev/ReligionTexts.git
```

Never committed: secrets and credentials, local AI model files, downloaded religious text corpora, generated datasets, database files and Docker volumes. See [`.gitignore`](.gitignore) and DECISIONS D-048. Configuration templates (such as `.env.example`) and all documentation are version-controlled.

---

## Product objectives

The three product pillars are **equally important** (decision D-002). They will be delivered incrementally.

| Pillar | Purpose |
|---|---|
| **Digital Library** | Structured, provenance-tracked library of canonical and non-canonical texts, original-language editions, manuscript witnesses and transcriptions, and translations, with historical metadata and flexible textual structures. **Textual history** (how each passage is attested in surviving witnesses) and **translation analysis** (originals compared with published translations, never scored) are core capabilities (D-063, D-064). |
| **Comparative AI Analysis** | Local-AI-assisted discovery of semantic similarities, parallels, quotations, possible contradictions and conceptual relationships between passages, within and across traditions and languages. AI findings are never treated as established historical fact. |
| **AI Research Assistant** | Evidence-based answers to complex research questions. Every answer cites specific passages and separates primary sources, traditional interpretations, academic interpretations, AI analysis and uncertain hypotheses. |

**Phase 1 traditions: Christianity and Buddhism only** (D-059):
- **Christianity:** the four canonical Gospels, available non-canonical Gospels, ancient manuscript witnesses with machine-readable transcriptions, textual editions and published translations.
- **Buddhism:** the Pali Sutta Piṭaka (foundational discourses first), parallel Chinese Āgamas, Sanskrit and Gāndhārī witnesses, and selected Mahāyāna sūtras.

Commentaries, Church Fathers, council decisions, apostolic epistles and later treatises are excluded from the initial corpus (D-060). **Phase 2** adds Judaism (Torah/Tanakh), Christian Old Testament traditions, Qumran manuscripts, Jewish–Christian biblical comparisons, and Hinduism (D-061). There is no manuscript image viewer in Phases 1–3 (D-066).

The user interface is fully localized in **English, Ukrainian and Russian** from the first functional UI implementation, which includes the interactive prototype (D-055). The UI language and the preferred language of religious texts are separate settings.

## Core technologies

| Area | Approved | Still open (see [OPEN_QUESTIONS](docs/OPEN_QUESTIONS.md)) |
|---|---|---|
| Backend | .NET, ASP.NET Core, modular monolith, Onion Architecture, CQRS, custom Mediator (**no MediatR**); **five production projects** (Domain, Application, Infrastructure, Api, Web) with logical modules as folders (D-085–D-088, D-090) | Exact .NET version (M04A blueprint: .NET 10) |
| Frontend | Blazor, MudBlazor, separate from the backend; standard .NET localization (`.resx`, `IStringLocalizer`) | Blazor hosting model (recommended: standalone WebAssembly) |
| Data | PostgreSQL (primary), pgvector, PostgreSQL Full-Text Search, `pg_trgm`; **EF Core Code First with Npgsql**, migrations in Git, separate from text import (D-081, D-082); SQL or Dapper for reads (D-079); **one database, one DbContext** (D-089); `text` for ordinary segments, `jsonb` only for structured content (D-091) | Schema details (recommended: one schema, R-33); key types (OQ-48) |
| AI | Local inference; providers replaceable behind application interfaces | Inference runtime and models (Ollama is an option, not a requirement) |
| Infrastructure | Docker, Docker Compose; **application and PostgreSQL/pgvector in separate containers and images**, persistent database volume, source files outside the database and the image, planned backups (D-083); one backend image that also runs the one-off `migrate` (D-092) | Background job mechanism (recommended: R-37) |
| Version control | Git, hosted on GitHub ([official repository](https://github.com/serhii-pitenko-dev/ReligionTexts)) | n/a |

Approved decisions are listed in [docs/DECISIONS.md](docs/DECISIONS.md).

## Roadmap (summary)

The product phases are fixed. Milestones are recommendations. See [docs/ROADMAP.md](docs/ROADMAP.md) for details.

| Phase | Scope | Milestones |
|---|---|---|
| **Phase 1 — Library and Foundational Analysis** | Christianity and Buddhism; import pipeline; original texts, witness transcriptions with attestation statuses, and translations; source-attested parallels; historical metadata; timeline; Text Reader; search; local embeddings; similar passages; AI explanations of passage relationships; en/uk/ru UI; light and dark themes | M01–M12 |
| **Phase 2 — Expansion and User Features** | Judaism (Torah/Tanakh), Christian Old Testament traditions, Qumran manuscripts, Jewish–Christian biblical comparisons, Hinduism; authentication and authorization; personal accounts; optional preference sync; UI tests | M13–M15 |
| **Phase 3 — Advanced AI Research** | AI Research Assistant, thematic analysis, conceptual comparisons, advanced cross-religious comparison | M16–M17 |

## Documentation

| Document | Contents |
|---|---|
| [CLAUDE.md](CLAUDE.md) | Standing instructions for Claude Code (read before every task) |
| [docs/PRODUCT_VISION.md](docs/PRODUCT_VISION.md) | Mission, audiences, pillars, research philosophy, boundaries, success criteria |
| [docs/REQUIREMENTS.md](docs/REQUIREMENTS.md) | Functional and non-functional requirements with IDs, priorities, phases and acceptance criteria |
| [docs/USER_JOURNEYS.md](docs/USER_JOURNEYS.md) | Representative user journeys (MVP and later phases) |
| [docs/DOMAIN_GLOSSARY.md](docs/DOMAIN_GLOSSARY.md) | Domain terminology and concept boundaries |
| [docs/TECHNICAL_CONSTRAINTS.md](docs/TECHNICAL_CONSTRAINTS.md) | Approved technologies, architectural constraints, provisional recommendations |
| [docs/UI_UX_GUIDELINES.md](docs/UI_UX_GUIDELINES.md) | Modern Academic design specification, layouts, localization UX |
| [docs/ROADMAP.md](docs/ROADMAP.md) | Incremental milestones, dependencies, acceptance criteria |
| [docs/DECISIONS.md](docs/DECISIONS.md) | Decision register (approved vs provisional) |
| [docs/OPEN_QUESTIONS.md](docs/OPEN_QUESTIONS.md) | Unresolved questions with recommended defaults and deadlines |
| [docs/research/](docs/research/INITIAL_CORPUS.md) | M02 source, licensing, format and textual-history research |
| [docs/architecture/](docs/architecture/DOMAIN_MODEL.md) | M03 design: [domain model](docs/architecture/DOMAIN_MODEL.md), [modules, Onion, CQRS, Mediator](docs/architecture/ONION_CQRS_MODULES.md), [persistence](docs/architecture/PERSISTENCE_DESIGN.md), [text storage](docs/architecture/TEXT_STORAGE_STRATEGY.md), [provenance and rights](docs/architecture/PROVENANCE_AND_RIGHTS.md), [Docker deployment](docs/architecture/DOCKER_DEPLOYMENT.md); M04A [implementation blueprint](docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md) |

### Status vocabulary used in all documents

- **Approved**: decided by the project owner. It can only change through a new entry in [DECISIONS.md](docs/DECISIONS.md).
- **Recommended**: a proposal made during documentation or architecture work. It is not binding until the owner approves it.
- **Open**: unresolved. Each open item is tracked in [OPEN_QUESTIONS.md](docs/OPEN_QUESTIONS.md).

## Repository layout

The solution and its five projects exist since blueprint step 1. `docker-compose.yml` and the other Docker files are added in blueprint step 6 ([M04_IMPLEMENTATION_BLUEPRINT §2](docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md)).

```
D:\ReligionTexts
├── README.md                 ← this file
├── CLAUDE.md
├── .gitignore                ← excludes secrets, models, corpora, generated data, volumes (D-048)
├── .gitattributes            ← line endings (LF for files run in containers)
├── docs/                     ← product, requirements and planning documents
│   ├── research/             ← M02 source and licensing research
│   └── architecture/         ← M03 domain model and architecture design, M04 blueprint
├── ReligionTexts.sln         ← exactly five production projects (D-085)
├── Directory.Build.props     ← net10.0, nullable, implicit usings
├── Directory.Packages.props  ← central, pinned NuGet versions
├── nuget.config              ← restore from nuget.org only
├── .config/dotnet-tools.json ← dotnet-ef (pinned)
├── backend/                  ← own README.md + CLAUDE.md
│   ├── ReligionTexts.Domain/
│   ├── ReligionTexts.Application/
│   ├── ReligionTexts.Infrastructure/
│   └── ReligionTexts.Api/
├── frontend/                 ← own README.md + CLAUDE.md
│   └── ReligionTexts.Web/
└── docker-compose.yml        ← (step 6) PostgreSQL + pgvector, backend image
```

The folder split is recommended (R-31) and confirmed in M04. Business modules are folders inside these projects, not separate projects (D-086).

## Working principles (short form)

- No fabricated religious texts, quotations, translations, manuscript references, academic sources, dates or textual relationships.
- Every imported text keeps its provenance and licensing information. Redistribution rights are checked before ingestion.
- Authentic source text is never modified by normalization, indexing, embeddings or AI processing.
- AI-generated content is always labeled as such and traceable to its evidence, model and configuration.
- AI-generated translations are never presented as authentic published translations.
- Unit tests are excluded by owner decision (D-019). Every change is still built, started and verified with automated smoke checks. Integration tests are added where functionality or data-integrity risks justify them (D-050).
- Phase 1 is local-first and initially private. The architecture must not prevent later multi-user deployment (D-054).

## Licensing

Licenses for imported texts are recorded per source and per text version. A license for the project's own code has not been chosen yet (see OQ-34).
