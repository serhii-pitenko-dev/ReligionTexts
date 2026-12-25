# Stage: spec

Goal: a spec the user agrees with, ready for external review.

1. Per feature: take its `<id>` from `specs/queue.md`, with the open owner decisions listed there; a new feature gets the next free id. Create the feature branch from `main` (see Git in SKILL.md), then `specs/<feature>/reports/` and copy `templates/state.md` to `specs/<feature>/state.md`; fill in `branch`.
2. Discuss with the user: problem, scope, out of scope, constraints, dependencies. Ask, do not guess; one question at a time, with options and a recommendation.
3. Requirements that already exist: search `docs/REQUIREMENTS.md` and `docs/DECISIONS.md` for the topic. Copy what the feature takes into the spec with its id; from approval the spec is the source of truth.
4. Write `specs/<feature>/spec.md` from `templates/spec.md`, `status: draft`. Dependencies go only into `specs/queue.md`. Leave out the optional sections the feature does not need. From the glossary read only the sections for the terms you use.
5. Fill in *Rights and provenance* for every feature that touches texts: each source, each use, the permission by D-ID from `.claude/rules/rights-import.md`. No permission: an open question for the user, never an assumption.
6. Acceptance criteria are testable: given / when / then, one behaviour each, `AC-1`, `AC-2`..., each with its verification method: `test` (a permanent automated test), `one-off` (checked once by the tester, or by the Architect in a browser for UI; recorded in the test report) or `manual` (checked by the user; only what needs their judgment).
   A limit on speed or memory is what the user accepts. Before approval try the measuring method on two identical builds; not precise enough: change the method or agree on another check.
7. Assumptions that can change the design are verified before approval (documentation or a small experiment); label each `documented (link)` / `verified` / `assumption`. Checks that need the feature's code go to the plan stage.
8. Trial build, only when the spec changes the architecture (package, framework version, new service): before approval build empty projects with the same settings in a scratch folder outside the repository. Do not install tools; ask the user. Record the result in the spec and delete the folder.
9. Commit the spec folder on the feature branch whenever you pause or hand the spec to review (`Draft spec <id>`).
10. Iterate until the user agrees. Add a new feature to `specs/queue.md` at its place. Set `state.md` to `spec-review`, then commit.
