# State: 0002-test-foundation

stage: preflight       # spec | spec-review | preflight | plan | implement | test | review | done
status: in progress # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
branch: feature/0002-test-foundation
from: main             # main (plus merged dependency branches)
base commit:           # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit:       # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 0          # max 6
review round: 0        # max 6
baseline: 64 passed, all green  # unit tests before the feature
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-25

## Next step
- A new session: `/architect 0002`, stage preflight.
- Still open and not blocking: the owner decides separately on SEC-03, INF-09, INF-10 and INF-11.

Known, so that nobody has to find it again (tried in a scratch copy on 2026-12-25):
- A test project that references both Application and Web needs `Aliases="web"` on the reference and `extern alias web;`, as the Api does.
- The adapters are internal, but `AddInfrastructure` gives `IUsfxSourceAdapter` and `ITranscriptionSourceAdapter` without opening a connection.
- An import needs a reference scheme file; an empty one is `{"schemes":[],"workSchemes":[],"locatorMappings":[]}`.
- Files in the store are read-only; on Windows a test must clear this before it deletes its folder.
- `fixture-texts.sql` needs the psql variable `id_offset`; the migration of M10 is `20261127102340_FullTextSearch`.
- The adapters alone accept a numbering gap, an empty passage and a wrong expected coverage; only the whole import refuses them.

## Findings
| Id | Round | Severity | Summary | Status (open/fixed/minor-left) |
|---|---|---|---|---|

## Manual checks
| AC | Steps | Status (pending/confirmed <date>/failed/waived <date>) |
|---|---|---|

## Blocker
- None.

## Log
- 2026-12-25: created, draft of the spec
- 2026-12-25: the NUL character error moved from the open questions to the queue as 0013
- 2026-12-25: review round 1 requested for 688e95ea84691983a1c68cff049fdd89e4764bcf, in a new Codex session started with `codex exec` at the wish of the owner
- 2026-12-25: review round 1 answered, 15 findings (13 major, 2 minor), none rejected as a whole; spec changed, round 2 requested because the criteria changed a lot
- 2026-12-25: rules for Codex sessions changed in `stages/spec-review.md` (owner, same day)
- 2026-12-25: review round 2 requested for d9c1454eb1f9f48ab3a8273d02aa00dd7b36ad17, in the Codex session of round 1
- 2026-12-25: review round 2 answered, 10 findings (8 major, 2 minor), all accepted; no round 3, the changes are exact corrections of single criteria
- 2026-12-25: spec approved by the owner, with the merge into `main` and the push
