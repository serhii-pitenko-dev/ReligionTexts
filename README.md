# ReligionTexts

ReligionTexts is a non-commercial, AI-assisted platform for comparative religious studies. It collects, preserves, explores, compares and analyzes religious texts from different traditions, historical periods and languages.

It is a **research tool, not a devotional application**. It does not promote any religion or theological interpretation.

> **Project status (2026-10-22):** Milestone **M01 — Product documentation** is **complete**. It was reconciled with the owner's decisions in Prompt 01A, and the project is connected to its official GitHub repository (see [Repository](#repository)).
> No application code, database schema, Docker infrastructure or imported texts exist yet.
> The next recommended milestone is **M02 — Source repository and licensing research**. It starts only when the owner explicitly asks for it.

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
| **Digital Library** | Structured, provenance-tracked library of canonical and non-canonical texts, original-language editions, manuscript witnesses and translations, with historical metadata and flexible textual structures. |
| **Comparative AI Analysis** | Local-AI-assisted discovery of semantic similarities, parallels, quotations, possible contradictions and conceptual relationships between passages, within and across traditions and languages. AI findings are never treated as established historical fact. |
| **AI Research Assistant** | Evidence-based answers to complex research questions. Every answer cites specific passages and separates primary sources, traditional interpretations, academic interpretations, AI analysis and uncertain hypotheses. |

Initial traditions: **Christianity, Judaism, Buddhism** (Phase 1). **Hinduism** follows in Phase 2.

The user interface is fully localized in **English, Ukrainian and Russian** from the first functional UI implementation, which includes the interactive prototype (D-055). The UI language and the preferred language of religious texts are separate settings.

## Core technologies

| Area | Approved | Still open (see [OPEN_QUESTIONS](docs/OPEN_QUESTIONS.md)) |
|---|---|---|
| Backend | .NET, ASP.NET Core, modular monolith, Onion Architecture, CQRS, custom Mediator (**no MediatR**) | Exact .NET version (recommended: .NET 10 LTS) |
| Frontend | Blazor, MudBlazor, separate from the backend; standard .NET localization (`.resx`, `IStringLocalizer`) | Blazor hosting model (recommended: standalone WebAssembly) |
| Data | PostgreSQL (primary), pgvector, PostgreSQL Full-Text Search, `pg_trgm` | Schema design, data-access library |
| AI | Local inference; providers replaceable behind application interfaces | Inference runtime and models (Ollama is an option, not a requirement) |
| Infrastructure | Docker, Docker Compose, local file storage / Docker volumes (preferred for large files) | Background job mechanism |
| Version control | Git, hosted on GitHub ([official repository](https://github.com/serhii-pitenko-dev/ReligionTexts)) | n/a |

Approved decisions are listed in [docs/DECISIONS.md](docs/DECISIONS.md).

## Roadmap (summary)

The product phases are fixed. Milestones are recommendations. See [docs/ROADMAP.md](docs/ROADMAP.md) for details.

| Phase | Scope | Milestones |
|---|---|---|
| **Phase 1 — Library and Foundational Analysis** | Christianity, Judaism and Buddhism; import pipeline; original texts and translations; historical metadata; timeline; Text Reader; search; local embeddings; similar passages; AI explanations; en/uk/ru UI; light and dark themes | M01–M12 |
| **Phase 2 — Expansion and User Features** | Hinduism; authentication and authorization; personal accounts; optional preference sync; UI tests | M13–M15 |
| **Phase 3 — Advanced AI Research** | Thematic analysis, advanced cross-religious comparison, AI Research Assistant | M16–M17 |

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

### Status vocabulary used in all documents

- **Approved**: decided by the project owner. It can only change through a new entry in [DECISIONS.md](docs/DECISIONS.md).
- **Recommended**: a proposal made during documentation or architecture work. It is not binding until the owner approves it.
- **Open**: unresolved. Each open item is tracked in [OPEN_QUESTIONS.md](docs/OPEN_QUESTIONS.md).

## Planned repository layout

Today the repository contains only the documentation and `.gitignore`. The `backend/` and `frontend/` folders and `docker-compose.yml` are created in M05 and M06, after the architecture decisions in M04.

```
D:\ReligionTexts
├── README.md            ← this file
├── CLAUDE.md
├── .gitignore           ← excludes secrets, models, corpora, generated data, volumes (D-048)
├── docs/                ← product, requirements, architecture and planning documents
├── backend/             ← ASP.NET Core modular monolith (own README.md + CLAUDE.md)
├── frontend/            ← Blazor + MudBlazor application (own README.md + CLAUDE.md)
└── docker-compose.yml   ← local environment (PostgreSQL + pgvector, API, frontend, local AI runtime)
```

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
