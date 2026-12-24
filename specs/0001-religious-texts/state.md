# State: 0001-religious-texts

stage: spec-review     # spec | spec-review | preflight | plan | implement | test | review | done
status: waiting for external review  # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
branch: feature/0001-religious-texts
from: main             # main (plus merged dependency branches)
base commit:           # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit:       # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 0          # max 6
review round: 0        # max 6
baseline:              # unit tests before the feature, e.g. "64 passed, all green"
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-24

## Next step
- Read the answer of Codex (round 1), then decide every finding. The two open questions of the spec are with the owner; they do not wait for the review.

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
