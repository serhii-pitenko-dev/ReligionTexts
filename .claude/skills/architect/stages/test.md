# Stage: test

Goal: every acceptance criterion verified by the method the spec gives it (`test`, `one-off`, `manual`).

1. Increase `test round` in `state.md`. Round 7: blocker.
2. Delegate to the `tester` subagent: feature folder, round, verification tasks from the plan, open finding ids.
   - Round 1: everything the plan names.
   - Later rounds: the fixed findings, new tests only where a fix is not covered, and the full test run. A one-off check counts from an earlier round only with a pass, its report and the reason why no change since then affects it. In doubt repeat it.
3. Read its report `reports/test-<round>.md`. Its full test run counts when the report proves it (command without a filter, both test projects, numbers, exit code, on the final code and tests) and you commit exactly the tests it ran on. Otherwise the round is not finished.
4. One-off checks with `Run by` Architect: run them yourself. UI checks in a browser on a locally started copy with its own containers, ports and test data, never on the running site: every changed screen in English, Ukrainian and Russian, in the light and the dark theme, with language switching and a refresh. Add steps, observed result and pass/fail to the test report. A failure is at least major. No browser is an environment problem.
5. Record defects in `state.md` with ids `TD-<n>`. A repeated finding: see SKILL.md.
6. Route what the report contains:
   - blocker or major defects in production code: back to `implement` with those ids;
   - a defect in the tests themselves: back to the tester in the same round;
   - environment problems: a blocker for the user, never an implement round;
   - an `undecided` measurement: the user decides; the decision goes into the `Log`.
   Only minor defects or none: set `state.md` to `review`, then commit.
7. `manual` criteria: copy them with their steps into `state.md` and ask the user to run them, one at a time. Record `confirmed <date>`, `failed` (a defect) or `waived <date>` (only on the user's explicit word).
