# Feature queue

The plan: order of features and their dependencies. This table is the only place where dependencies are recorded. It changes only when the plan changes. Workflow: [SKILL.md](../.claude/skills/architect/SKILL.md#flow).

- Order in the table is the order of work. A feature starts only when its spec is approved and the features in "Depends on" are `done`.
- No status here, except `proposed` for a feature whose place the owner has not confirmed. Status is derived: no `specs/<feature>/` folder means planned; otherwise `status` in `spec.md`, `stage` and `status` in `state.md`.

| Id | Name | Depends on | Open owner decisions |
|---|---|---|---|
| 0001 | Rename to Religious Texts in the code: solution, projects, namespaces, UI texts, current documents. Database, role, volume and Compose project keep their names. Pilot of the workflow | | Folder and GitHub repository are renamed by the owner |
| 0002 | Test foundation: wider unit and integration tests, useful checks from `data/verification` ported, analyzers | 0001 | |
| 0008 | Block TRUNCATE on published text: `TRUNCATE ... CASCADE` on `segment` or `text_version_revision` bypasses the row triggers. **Proposed**, order to be confirmed | 0002 | O-1 |
| 0003 | Similar passages (M11) and the unified database (M12.1): acceptance, transfer, release. Input: [M12_1_MIGRATION_RUNBOOK](../docs/M12_1_MIGRATION_RUNBOOK.md) | 0002 | N1, N2, N3, N4, N5; OQ-56 |
| 0004 | Local executor for long analysis runs (D-135, D-136) | 0003 | O-3 |
| 0005 | Speaker determination and its verification (D-128) | 0004 | O-2 |
| 0006 | Context analysis with two models, and reconciliation (D-129, D-132) | 0005 | O-2, O-3 |
| 0007 | Normal and research modes of the site (D-133, D-134) | 0006 | |

## Open owner decisions

Until one is decided the strict reading applies: no use without a recorded permission. Do not resolve them in a spec or in code.

| Id | Blocks | What the owner must decide |
|---|---|---|
| O-1 | 0008 | Whether TRUNCATE protection comes directly after 0002 |
| O-2 | 0005, 0006 | D-128 and D-132 give a cloud model a fixed step, but D-131 needs a cloud permission per source and none exists, and D-018 says paid cloud AI is never mandatory: which sources may be sent to which service, and what happens without the cloud step |
| O-3 | 0004 (real runs), 0006 | D-129 and D-130 aim at all 3,779 verses, but LLM inference is permitted only for the finished pilots (D-124, D-125, D-126) and D-130 authorizes no computation: permission for the full corpus, by model and use |
| N1 | 0003 | D-121 covers embeddings only: which permission covers the NLI judgments of M11 ([OQ-58](../docs/OPEN_QUESTIONS.md#oq-58--which-use-authorizes-the-m11-nli-results)) |
| N2 | 0003 (main site) | D-121 is recorded on the stand but not in the main database: whether and when to record it there ([OQ-59](../docs/OPEN_QUESTIONS.md#oq-59--recording-d-121-on-the-main-database)) |
| N3 | 0003 | Approval of the release itself: the new image on the stand, later on the main site |
| N4 | 0003 | When the separate M11 store is retired (D-122, D-127; [OQ-62](../docs/OPEN_QUESTIONS.md#oq-62--retiring-the-separate-m11-store)) |
| N5 | 0003 | D-123 approved a read-only role for reading analysis results, the unified reader uses the normal connection: whether that is accepted or a read-only role is added ([OQ-61](../docs/OPEN_QUESTIONS.md#oq-61--a-read-only-role-for-the-analysis-reader)) |

## Notes for phase 2 (documentation)

- Two links in dated reports point to removed instruction files. The reports stay unchanged until the history is archived: `docs/M06_ACCEPTANCE_REPORT.md` (to the Git section of the old root `CLAUDE.md`) and `docs/M08_HANDOFF.md` (to `backend/CLAUDE.md`). The old texts are in Git at `53fe3d8`.
