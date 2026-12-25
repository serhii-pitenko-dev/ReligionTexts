# State: 0001-religious-texts

stage: review          # spec | spec-review | preflight | plan | implement | test | review | done
status: waiting for user # in progress | waiting for user | waiting for external review | failed | blocked | complete (only with stage done)
branch: feature/0001-religious-texts
from: main             # main (plus merged dependency branches)
base commit: 88a9500dbd159738117c3cae1d2f214ea994ad1e  # HEAD after the dependency merges; the reviewer diffs against it
reviewed commit: a69d814b9051ad3149e2c1f9c740ef3c98de1688  # commit of the last complete review; empty before round 1 and after a reopened spec
test round: 2          # max 6
review round: 2        # max 6
baseline: 64 passed, all green  # unit tests before the feature, e.g. "64 passed, all green"
accepted:              # <date> of the user's yes to the merge; not a release approval
updated: 2026-12-25

## Next step
Implement, test and review are finished (two rounds, verdict: approve). Open:
1. The owner: AC-15 together with RV-1 (see *Manual checks*). On a no to RV-1: revert 1c46861, repeat the header check, short review.
2. Then *Done* in the stage file `review.md`. Merge, push and release each on the owner's own word.

The own containers, network, images and temporary clones are removed. To look at the site again, build an image from a clean clone and use the seed files in the evidence folder (`checks/`).

Known, so that nobody has to find it again:
- A scripted trial rename of the code took a few minutes and passed build, unit tests, checker and all SQL comparisons (see the assumptions in `spec.md`). The replacements: `ReligionTexts` to `ReligiousTexts`; in `*.resx`, page titles and `index.html` to `Religious Texts`. Left out: `Curation/`, `wwwroot/demo/`, `wwwroot/fonts/`, folder paths. The trial also changed the one comment in the migration `UnifiedAnalysisSchemas`, which must stay. Documents were not tried.
- The trial left two clones in a temporary folder, old name and new name, with builds and SQL. Their paths are in the project memory of Claude. They can vanish; then make them again from 4d4d1fa.
- To read `/var/lib/...` paths in Docker commands from Git Bash, set `MSYS_NO_PATHCONV=1`.
- PostgreSQL for checks: own container with the image digest of `docker-compose.yml`, `--network none` or a loopback port, `--tmpfs /var/lib/postgresql`. Named volumes are a poor choice, because `docker volume rm` is forbidden by the permission rules.
- The trigger query in `docs/releases.md` section 3 was run on an own container (2026-12-25): it works and returned no rows.

Expected permission prompts: `git mv`, `docker build`, `docker run`, own scripts, the browser. `git push` and `docker compose up | run | stop | down` always ask.

## Findings
| Id | Round | Severity | Summary | Status (open/fixed/minor-left) |
|---|---|---|---|---|
| TD-1 | 1 | minor | Desktop window of 320 to 328 px: the scrollbar covers the empty edge of the theme button, its icon stays whole | replaced by RV-1 |
| RV-1 | 1 | major | AC-9: at 320 px the focus ring of the theme button is cut (13.6 px in a desktop window, 3.6 px on a phone) | fixed provisionally, awaiting the owner |
| RV-2 | 1 | minor | Test report did not name the three FAIL lines at 320 px | fixed |
| RV-3 | 1 | minor | AC-10 values were not set through the controls | fixed |
| RV-4 | 1 | minor | M12.1 runbook line 8: "unchanged" is no longer exact | fixed |
| RV-5 | 1 | minor | "Next step" was out of date | fixed |
| RV-6 | 2 | minor | "Next step" and the list of own resources out of date | fixed |
| RV-7 | 2 | minor | AC-15 row did not show the provisional size and the deviation from AC-5 | fixed |
| RV-8 | 2 | minor | Ring check covers only the right edge; the top is cut from 320 to 360 px, also in the baseline | report fixed; older defect left |

## Manual checks
| AC | Steps | Status (pending/confirmed <date>/failed/waived <date>) |
|---|---|---|
| AC-15 | Look at the wordmark and the *About* text on the home page in en, uk and ru (three screenshots or an own address of the new image). Pictures in the evidence folder: `checks/round2/ac15/ac15-{en,uk,ru}.png` | pending |
| AC-15, RV-1 | Look at the header at 320 px: old name `checks/ui-base/header-uk-320.png`, new name at 20 px `checks/ui-new/header-uk-320.png`, new name at 18 px `checks/round2/header/header-uk-320.png`. A yes confirms the provisional size below 336 px and accepts this one CSS rule as a deviation from AC-5 | pending |

## Blocker
- None that stops the work. Open for the owner, RV-1: the spec leaves the header at 320 px to them. **Provisional, awaiting the owner's confirmation with AC-15:** wordmark 18 px instead of 20 px below 336 px. Chosen by Claude (relayed note of the coordinating session, 2026-12-25), not by the owner. To undo it, revert its own commit.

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
- 2026-12-25: review round 1: changes required, RV-1 major, RV-2 to RV-5 minor (`reports/review-1.md`). RV-2, RV-3 and RV-5 fixed. Waiting for the owner on RV-1.
- 2026-12-25: no answer of the owner on RV-1 yet. Implement round 2 started with a provisional choice by Claude: wordmark 18 px below 336 px. Not an owner decision.
- 2026-12-25: implement round 2 done (`reports/implement-2.md`); Architect: build without warning, checker passed, 64 of 64 unit tests. Test round 2 started.
- 2026-12-25: test round 2 passed (`reports/test-2.md`): full run 64 + 16 tests, AC-5 with the listed deviations, header 33 of 33, focus ring 30 of 30, pages 102 of 102. Review round 2 started.
- 2026-12-25: review round 2: approve, RV-6 to RV-8 minor (`reports/review-2.md`), records corrected. Older points seen, outside this feature: the Russian skip link covers the top of the header at 320 px; the top of the focus ring is cut from 320 to 360 px. Waiting for the owner on AC-15 with RV-1.
- 2026-12-25: final AC-14 record after the cleanup: fingerprint, containers, images, volumes and source files equal to the record before the work.
