# Documentation map

Read what the task needs, search the rest. Files marked *search* are long.

| To find | Read |
|---|---|
| What runs now, rollback, known limits | [releases.md](releases.md) |
| What comes next, open owner decisions | [specs/queue.md](../specs/queue.md), [specs/material.md](../specs/material.md) |
| How the system is built | [architecture/overview.md](architecture/overview.md) |
| What a term means | [architecture/glossary.md](architecture/glossary.md) |
| Architecture decisions and their reasons | [adr/](adr/README.md) |
| All decisions by D-ID, rights authorizations, recommendations, delegated defaults | [DECISIONS](DECISIONS.md), *search* |
| What the owner still has to answer | [OPEN_QUESTIONS](OPEN_QUESTIONS.md), *search* |
| Backlog of requirements; user journeys | [REQUIREMENTS](REQUIREMENTS.md), [USER_JOURNEYS](USER_JOURNEYS.md), *search* |
| What the product is for | [PRODUCT_VISION](PRODUCT_VISION.md) |
| Rules of the interface; UI terms in en, uk and ru | [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md), [TERMINOLOGY](TERMINOLOGY.md), *search* |
| Technical constraints with their D-IDs | [TECHNICAL_CONSTRAINTS](TECHNICAL_CONSTRAINTS.md), *search*. Derived; the ADRs win |
| Schema and transfer of the M11 results, until feature 0003 is released | [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md); [runbook](M12_1_MIGRATION_RUNBOOK.md), **not to be executed as written** |
| Sources and their rights | [SOURCE_CATALOG](research/SOURCE_CATALOG.md), [INITIAL_CORPUS](research/INITIAL_CORPUS.md), [RIGHTS_EVALUATION_TEMPLATE](research/RIGHTS_EVALUATION_TEMPLATE.md); dated research in `research/` |
| Demonstration samples and fonts | `demo-samples/*/MANIFEST.md`, [fonts/README](fonts/README.md) |
| Critical errors found by external reviews | [review-log](review-log.md) |
| How to build and run | [backend](../backend/README.md), [frontend](../frontend/README.md) |
| Rules for agents | [CLAUDE.md](../CLAUDE.md), `.claude/policy.md`, `.claude/rules/`, [workflow](../.claude/skills/architect/SKILL.md) |
| Anything about M01 to M12 as it was | [history/](history/README.md) |

`M05_PROGRESS.md`, `M05_FINAL_REVIEW.md`, `ROADMAP.md` and `STATUS.md` are short pages that keep a path alive.

## Which text wins

1. The owner's newest recorded decision: an accepted ADR, DECISIONS, an approved spec.
2. For what the system does today: the code and the running site.
3. Everything else describes. A document that contradicts these is wrong: say so, do not follow it.

## Statuses

| Word | Meaning |
|---|---|
| Approved, accepted | Decided by the owner. Changed only by a new decision |
| Proposed, recommended, [R] | Not binding until the owner decides |
| Delegated default | In force within its delegated scope, not an owner decision ([list](DECISIONS.md#22-delegated-defaults-not-owner-decisions)) |
| Open, [O] | Not decided |

## Rules

- One place per fact; other documents link to it.
- IDs (D, OQ, R, LIB, L10N, …) are never reused or renumbered.
- A finished report goes to `history/` unchanged. Nothing there is updated.
- A new document needs a row here.
