> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Recorded in the [final review](docs/M05_FINAL_REVIEW.md); its limits and owner exclusions remain explicit ([STATUS](docs/STATUS.md#3-m05-limits-that-stay-in-force)).

# ReligionTexts

ReligionTexts is a non-commercial, AI-assisted platform for comparative religious studies. It collects, preserves, explores, compares and analyzes religious texts from different traditions, historical periods and languages.

It is a **research tool, not a devotional application**, and it is **evidence-first**: **the application provides evidence, and users form their own conclusions** (D-058). It does not promote any religion or theological interpretation. AI never declares which religion is true and never tells users what to believe.

**Current state:** [docs/STATUS.md](docs/STATUS.md) says where each milestone stands, what is still open and which limits are in force. The plan is in [docs/ROADMAP.md](docs/ROADMAP.md), and M05's outcome in its [final review](docs/M05_FINAL_REVIEW.md).

**Running locally:** <http://127.0.0.1:8080>. Start with `docker compose up -d` and stop with `docker compose stop`, both in `backend/`. All commands, data locations and limits are in [blueprint §14](docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#14-real-text-slice-od-rt-d-102-d-103) and [backend/README.md](backend/README.md).

**Rights limits:** the texts are authorized only for local, non-commercial use on this computer, per source and per use: storage, private reading and local search, with narrow exceptions for analysis. Public display, redistribution, cloud transfer, model training and commercial use are **not authorized** for any source. The table in force: [rights and import](.claude/rules/rights-import.md).

## Repository

| | |
|---|---|
| **Official repository** | **https://github.com/serhii-pitenko-dev/ReligionTexts** (the only authoritative repository, D-048) |
| Clone URL | `https://github.com/serhii-pitenko-dev/ReligionTexts.git` |
| Default branch | `main` |
| Local development directory | `D:\Development\ReligionTexts` (earlier `D:\ReligionTexts`, the path recorded in D-048) |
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
| Backend | .NET, ASP.NET Core, modular monolith, Onion Architecture, CQRS, custom Mediator (**no MediatR**); **five production projects** (Domain, Application, Infrastructure, Api, Web) with logical modules as folders (D-085–D-088, D-090). **.NET 10** is the implementation baseline of the owner-approved [M04A blueprint](docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices) (§4) | No decision entry records the .NET version yet (OQ-01) |
| Frontend | Blazor, MudBlazor, separate from the backend; standard .NET localization (`.resx`, `IStringLocalizer`). **Standalone Blazor WebAssembly served by the Api** is the implementation baseline of the owner-approved M04A blueprint (§4–§5) | No decision entry records the hosting model yet (OQ-02) |
| Data | PostgreSQL (primary), PostgreSQL Full-Text Search, `pg_trgm`; **EF Core Code First with Npgsql**, migrations in Git, separate from text import (D-081, D-082); SQL or Dapper for reads (D-079); **one database, one DbContext** (D-089), **dedicated to ReligionTexts and not shared with another application** (D-098); `text` for ordinary segments, `jsonb` only for structured content (D-091). pgvector is the preferred vector solution (D-004) but **not required in the initial public database** (D-099) | Schema details (`public` schema baseline kept by D-098; rest of R-33); key types (OQ-48); storage of local AI processing (OQ-55) |
| AI | Local inference; providers replaceable behind application interfaces. AI preparation and analysis run as **local AI processing on the owner's computer**; prepared results are published to the public database (D-100) | Inference runtime and models (Ollama is an option, not a requirement); publication of results (OQ-56); explanation localization (OQ-31) |
| Infrastructure | Docker, Docker Compose; **application and PostgreSQL in separate containers and images**, persistent database volume, source files outside the database and the image, planned backups (D-083); one backend image that also runs the one-off `migrate` (D-092); **PostgreSQL deployment configuration under `backend/`** (D-098). Future public deployment: a **low-cost European VM** with no AI runtime, GPU, embeddings, vector indexes or pgvector (D-099) | Background job mechanism (recommended: R-37); PostgreSQL image and deployment files (OQ-54) |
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

[docs/README.md](docs/README.md) is the documentation map. It says where each kind of information is kept and what to read before a task, gives every Markdown file's responsibility, and explains how statuses and local IDs are read. [CLAUDE.md](CLAUDE.md) is the map for Claude Code; features are built with the [development workflow](.claude/skills/architect/SKILL.md#flow), one folder per feature in [specs/](specs/README.md).

### Status vocabulary used in all documents

- **Approved**: decided by the project owner. It can only change through a new entry in [DECISIONS.md](docs/DECISIONS.md).
- **Recommended**: a proposal made during documentation or architecture work. It is not binding until the owner approves it.
- **Open**: unresolved. Each open item is tracked in [OPEN_QUESTIONS.md](docs/OPEN_QUESTIONS.md).

A delegated default is none of these: it is in force within its delegated scope and is not an owner decision. [docs/README §3](docs/README.md#3-lifecycle-and-authority) defines every status used in the documents.

## Repository layout

The solution and its five projects exist since blueprint step 1. The Docker files were added under `backend/` in blueprint step 6 (D-098). The `data/` folder is gitignored.

```
D:\Development\ReligionTexts
├── README.md                 ← this file
├── CLAUDE.md                 ← map for Claude Code
├── .claude/                  ← policy, area rules, workflow skill, agents
├── specs/                    ← feature queue, one folder per feature
├── tests/                    ← unit tests, integration tests (need Docker)
├── engineering/              ← check-references.ps1
├── .gitignore                ← excludes secrets, models, corpora, generated data, volumes (D-048)
├── .gitattributes            ← line endings (LF for files run in containers)
├── docs/                     ← product, requirements and planning documents
│   ├── research/             ← M02 source and licensing research
│   └── architecture/         ← M03 domain model and architecture design, M04 blueprint
├── ReligionTexts.sln         ← exactly five production projects (D-085) and two test projects
├── Directory.Build.props     ← net10.0, nullable, implicit usings
├── Directory.Packages.props  ← central, pinned NuGet versions
├── nuget.config              ← restore from nuget.org only
├── .config/dotnet-tools.json ← dotnet-ef (pinned)
├── backend/                  ← own README.md
│   ├── ReligionTexts.Domain/
│   ├── ReligionTexts.Application/
│   ├── ReligionTexts.Infrastructure/
│   ├── ReligionTexts.Api/
│   ├── Dockerfile, Dockerfile.dockerignore ← backend image (Api hosting Web), build context = repository root
│   ├── docker-compose.yml, docker-compose.dev.yml ← project `religiontexts`: postgres, api, migrate, cli (D-098)
│   └── .env.example          ← template; the real backend/.env is gitignored
├── frontend/                 ← own README.md
│   └── ReligionTexts.Web/
├── scripts/smoke.ps1         ← smoke, coverage and source-fidelity checks of the running stack
└── data/                     ← gitignored: source-files/ (stored packages), sources/ (terms evidence), verification/
```

The folder split is recommended (R-31) and confirmed in M04. Business modules are folders inside these projects, not separate projects (D-086).

## Working principles (short form)

- No fabricated religious texts, quotations, translations, manuscript references, academic sources, dates or textual relationships.
- Every imported text keeps its provenance and licensing information. Redistribution rights are checked before ingestion.
- Authentic source text is never modified by normalization, indexing, embeddings or AI processing.
- AI-generated content is always labeled as such and traceable to its evidence, model and configuration.
- AI-generated translations are never presented as authentic published translations.
- Every change is built and tested. Unit tests cover code where an error damages data or trust (D-141); smoke checks and risk-based integration tests stay (D-050).
- Phase 1 is local-first and initially private. The architecture must not prevent later multi-user deployment (D-054). The intended public deployment is a low-cost European VM without an AI runtime. AI work runs locally and publishes prepared results (D-099, D-100).

## Licensing

Licenses for imported texts are recorded per source and per text version. A license for the project's own code has not been chosen yet (see OQ-34).
