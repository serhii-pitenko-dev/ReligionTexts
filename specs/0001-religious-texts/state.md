# State: 0001-religious-texts

stage: review          # spec | spec-review | preflight | plan | implement | test | review | done
status: in progress    # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
branch: feature/0001-religious-texts
from: main             # main (plus merged dependency branches)
base commit: 88a9500dbd159738117c3cae1d2f214ea994ad1e  # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit:       # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 1          # max 6
review round: 1        # max 6
baseline: 64 passed, all green  # unit tests before the feature, e.g. "64 passed, all green"
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-25

## Next step
Stage preflight, in a new session (`/architect 0001`), on this existing branch: merge `main` (nothing new expected), run the preflight script, then write `base commit` and `baseline`.

Before the start:
- Docker must run. Visual Studio and other editors on this solution must be closed, or Windows can block the renaming of folders.
- Record the state of the running site for AC-14 first, read-only: containers, image ids, start times, database fingerprint, hashes of the source files.

Known, so that nobody has to find it again:
- A scripted trial rename of the code took a few minutes and passed build, unit tests, checker and all SQL comparisons (see the assumptions in `spec.md`). The replacements: `ReligionTexts` to `ReligiousTexts`; in `*.resx`, page titles and `index.html` to `Religious Texts`. Left out: `Curation/`, `wwwroot/demo/`, `wwwroot/fonts/`, folder paths. The trial also changed the one comment in the migration `UnifiedAnalysisSchemas`, which must stay. Documents were not tried.
- The trial left two clones in a temporary folder, old name and new name, with builds and SQL. Their paths are in the project memory of Claude. They can vanish; then make them again from 4d4d1fa.
- To read `/var/lib/...` paths in Docker commands from Git Bash, set `MSYS_NO_PATHCONV=1`.
- PostgreSQL for checks: own container with the image digest of `docker-compose.yml`, `--network none` or a loopback port, `--tmpfs /var/lib/postgresql`. Named volumes are a poor choice, because `docker volume rm` is forbidden by the permission rules.
- The trigger query in `docs/releases.md` section 3 was never run. Run it once on an own container.

Expected permission prompts: `git mv`, `docker build`, `docker run`, own scripts, the browser. `git push` and `docker compose up | run | stop | down` always ask.

## Findings
| Id | Round | Severity | Summary | Status (open/fixed/minor-left) |
|---|---|---|---|---|
| TD-1 | 1 | minor | Desktop window of 320 to 328 px: the scrollbar covers the empty edge of the theme button, its icon stays whole | minor-left |

## Manual checks
| AC | Steps | Status (pending/confirmed <date>/failed/waived <date>) |
|---|---|---|
| AC-15 | Look at the wordmark and the *About* text on the home page in en, uk and ru (three screenshots or an own address of the new image) | pending |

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
- 2026-12-25: spec approved by the owner (decision card, 10:10 UTC), with D-146, the workflow changes, the queue and releases.md. Merge into `main` and push covered by the same yes.
- 2026-12-25: preflight without FAIL or WARN (SDK 11.0.101, 64 of 64 unit tests, checker passed). Baseline of the running site for AC-14 recorded read-only in `data/verification/0001-religious-texts/site` (git-ignored).
- 2026-12-25: plan written. All feasibility checks confirmed on own containers with invented data. The owner's approval of the work through all stages (relayed brief, 2026-12-25) covers the plan; no question came up.
- 2026-12-25: T-1 to T-4 done (`reports/implement-1.md`). Architect: 422 exact renames, every changed line a plain replacement except one aligned drawing line in UI_UX_GUIDELINES; build without warning, checker passed, 64 of 64 unit tests. Test round 1 started.
- 2026-12-25: test round 1: no defect from the tester (OC-1 to OC-9, full run 64 + 16 tests); OC-10 and OC-11 passed, TD-1 minor. Review round 1 started.
