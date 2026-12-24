# Archive

Documents that describe a past state. They are **not** rules, plans or descriptions of today's system. Nobody reads them for a task; search them when a decision, a comment in the code or a report names one.

- The files are unchanged since they were moved on 2026-12-24. Links between archived files work, except in the three long READMEs of the root, backend and frontend. Links to living documents are as of the move and can be broken; the link check leaves this folder out.
- Statuses in them ("not yet accepted", "not deployed") are those of their dates.
- Where something went: [phase-2-map.md](phase-2-map.md) names the destination of every decision, requirement, criterion and question.

| Files | Content | Today in |
|---|---|---|
| `M05_*` to `M10_*` | Progress, designs, acceptance reports and release runbooks | [releases.md](../releases.md) |
| `ROADMAP.md`, `STATUS.md` | Milestones M01 to M17 and their state | [specs/queue.md](../../specs/queue.md), [releases.md](../releases.md) |
| `architecture/` | The designs of M03 and M04 and the full records of the architectural decisions | [overview.md](../architecture/overview.md), [adr/](../adr/README.md) |
| `DOMAIN_GLOSSARY.md` | The long glossary | [glossary.md](../architecture/glossary.md) |
| `OPEN_QUESTIONS.md` | All 62 questions with their history | [OPEN_QUESTIONS.md](../OPEN_QUESTIONS.md) |
| `root-README.md`, `backend-README.md`, `frontend-README.md`, `docs-README.md` | The long READMEs and the old documentation map | The READMEs at their places |

Comments in the code name documents without a path ("DOMAIN_MODEL §5.2"): they mean the files here, with their section numbers.

Two links were broken before the move: `M06_ACCEPTANCE_REPORT.md` points to the Git section of the old root `CLAUDE.md`, `M08_HANDOFF.md` to `backend/CLAUDE.md`. Both old texts are in Git at `53fe3d8`.
