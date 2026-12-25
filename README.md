# Religious Texts

A non-commercial platform for comparing religious texts. It is a **research tool, not a devotional application**, and **evidence-first**: it provides evidence, users form their own conclusions (D-058). It promotes no religion. AI never says which religion is true or what to believe.

| Look for | Read |
|---|---|
| What runs, rollback, known limits | [docs/releases.md](docs/releases.md) |
| Plan and open owner decisions | [specs/queue.md](specs/queue.md) |
| How the system is built | [docs/architecture/overview.md](docs/architecture/overview.md) |
| Everything else | [docs/README.md](docs/README.md) |
| Rules for Claude Code | [CLAUDE.md](CLAUDE.md) |

## Run

In `backend/`: `docker compose up -d`, then <http://127.0.0.1:8080>; stop with `docker compose stop`. Commands: [backend](backend/README.md#commands), [frontend](frontend/README.md#commands).

## Rights

The texts may be used only locally and non-commercially on this computer, per source and use: storage, private reading and local search, with narrow exceptions for analysis. Public display, redistribution, cloud transfer, training and commercial use are **not permitted** for any source. Table: [rights and import](.claude/rules/rights-import.md). The project's own code has no licence yet ([OQ-34](docs/OPEN_QUESTIONS.md#oq-34--project-code-license-and-public-availability)).

## Product

Three pillars of equal weight (D-002), delivered step by step: a **digital library** with provenance, textual history and comparison of translations; **comparative analysis** with local AI, never shown as established fact; an **AI research assistant** that cites passages, a later goal. Phase 1 covers Christianity and Buddhism (D-059). UI in English, Ukrainian and Russian. More: [PRODUCT_VISION](docs/PRODUCT_VISION.md).

## Repository

The only repository is <https://github.com/serhii-pitenko-dev/ReligionTexts> (D-048). Never committed: secrets, models, corpora, generated data, database files.

```
backend/      Domain, Application, Infrastructure, Api; Docker files
frontend/     ReligiousTexts.Web
tests/        unit and integration tests
scripts/      smoke check, backup, transfer of M11 results
engineering/  check of project references
specs/        feature queue, one folder per feature
docs/         decisions, architecture, requirements, archive
.claude/      policy, area rules, workflow, agents
data/         source packages and evidence, not in Git
```
