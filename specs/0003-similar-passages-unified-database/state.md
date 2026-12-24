# State: 0003-similar-passages-unified-database

stage: spec            # spec | spec-review | preflight | plan | implement | test | review | done
status: blocked          # waits for feature 0002
branch:
from: main             # main (plus merged dependency branches)
base commit:           # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit:       # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 0          # max 6
review round: 0        # max 6
baseline:              # unit tests before the feature, e.g. "64 passed, all green"
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-24

## Next step
- After 0002 is done: `/architect 0003`. Continue the draft with the owner, one question at a time.

## Findings
| Id | Round | Severity | Summary | Status (open/fixed/minor-left) |
|---|---|---|---|---|

## Manual checks
| AC | Steps | Status (pending/confirmed <date>/failed/waived <date>) |
|---|---|---|

## Blocker
- Feature 0002 is not done, and N1 to N5 are open.

## Log
- 2026-12-24: draft created in phase 2 from existing criteria and the known defects of the runbook. No discussion with the owner yet.
