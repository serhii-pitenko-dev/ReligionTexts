# State: 0001-religious-texts

stage: spec            # spec | spec-review | preflight | plan | implement | test | review | done
status: waiting for user  # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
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
- The owner answers the open questions of the draft one at a time. Then stage spec-review: request to Codex by `stages/spec-review.md`.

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
