# State: 0001-religious-texts

stage: spec-review     # spec | spec-review | preflight | plan | implement | test | review | done
status: waiting for user  # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
branch: feature/0001-religious-texts
from: main             # main (plus merged dependency branches)
base commit:           # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit:       # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 0          # max 6
review round: 0        # max 6
baseline:              # unit tests before the feature, e.g. "64 passed, all green"
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-25

## Next step
- The owner approves the spec or not. The yes includes the merge of this branch into `main` and the push. Then step 10 of `stages/spec-review.md`, then preflight in a new session.

## Findings
| Id | Round | Severity | Summary | Status (open/fixed/minor-left) |
|---|---|---|---|---|

## Manual checks
| AC | Steps | Status (pending/confirmed <date>/failed/waived <date>) |
|---|---|---|

## Blocker
- None / reason, stage, what the user must decide.

## Log
- 2026-12-24: created. Draft written on this branch, not on `main`, by the task order; the stage file expects drafts on `main`.
- 2026-12-24: occurrences counted on `main` at 4d4d1fa. Trial rename in a scratch clone: build without warning, 64 of 64 unit tests, reference checker passed, generated SQL and migration ids identical. Integration tests, image and browser not tried.
- 2026-12-24: review round 1 of the spec requested, commit under review 668e6785c597888e0e2b1311208ae2aed6137346. Drafts now stay on the feature branch by the changed workflow.
- 2026-12-24: round 1 answered with 10 findings, all checked and decided in `reports/spec-review.md` except SR-1, which needs the owner. Owner: migration files, names only; the running site gets the name with the next due release.
- 2026-12-24: the owner separated the repair of the restore check as feature 0011. No open questions left in the spec.
- 2026-12-24: review round 2 of the spec requested, commit under review 72c5ef720279fb7a7e13cb0e710648c253998609.
- 2026-12-25: round 2 answered with 7 findings, all confirmed, one in part, and applied. No third round, reason in `reports/spec-review.md`.
