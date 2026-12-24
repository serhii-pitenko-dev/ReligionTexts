# Stage: plan

Goal: what to implement, test and review, so subagents do not guess.

1. Work on the feature branch created in preflight.
2. Run the feasibility checks the spec lists (documentation or a small experiment in a scratch folder outside the repository). A failed check is a blocker: the spec goes back to the user.
3. Write `specs/<feature>/plan.md` from `templates/plan.md`:
   - implementation tasks by layer and area (`T-1`...): files to change, existing files to read first (only what the task needs; for a long document the section), acceptance criteria served, dependencies;
   - verification per acceptance criterion by the method of the spec: `test` tasks for the tester, `one-off` checks with who runs them and the exact command or steps, `manual` checks with steps for the user;
   - the section of `backend/README.md` or `frontend/README.md` that must change with the behaviour;
   - which smoke checks (`scripts/smoke.ps1`) apply, on an own container stack, never on the running site;
   - every new package, project reference or migration, named explicitly;
   - every source of text the feature uses, with use and D-ID;
   - every integration (a call to a system this repository does not build, such as a model runtime) with protocol and contract;
   - review focus: risky areas, ADRs and D-IDs that apply.
4. A measurement of speed or memory: fix method, number of rounds and deciding rule before the first run. Release builds of both commits, same workload, warm-up, nothing else running, runs in turn. The tester owns it as a separate last step; the user is told before and after. A result that decides nothing is `undecided`, never a pass.
5. Keep the reading small: the implementer reads policy, spec, plan and area rules, together under 90,000 characters. More: split the tasks.
6. Review the plan with the user. A decision with long-term impact becomes an ADR proposal first.
7. Set `state.md` to `implement`, then commit.
