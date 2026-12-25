# Review 2: 0001-religious-texts

Report of the reviewer, saved by the Architect in a slightly shortened form. Reviewed commit: `a69d814b9051ad3149e2c1f9c740ef3c98de1688`, range from `e3beabce0528f5b22aab4afe3f240162faefdf5c` and what it affects. Complete: every mechanical check ran.

**Verdict: approve.** No blocker, no major. RV-1 is fixed in the code and AC-9 is met at the measured widths. Three new minor findings. The approval does not replace the owner's answer: RV-1 (provisional) and AC-15 must be answered, and the final AC-14 record taken, before the feature is done.

## Mechanical checks
Reference checker exit 0 in the repository and in a fresh clone. No package, project file, backend file, `.razor`, `.resx` or migration changed in this range. No corpus text, secret or session id in the diff. Spec equal to `main`. Own build in a clone: 0 warnings, 0 errors, 64 of 64 unit tests. Outside `specs/` exactly two files changed: `app.css` (+7 lines) and `docs/M12_1_MIGRATION_RUNBOOK.md` (line 8).

## Earlier findings
| Id | Status |
|---|---|
| RV-1 major | fixed at the measured widths; provisional until the owner confirms |
| RV-2, RV-3, RV-4 minor | fixed |
| RV-5 minor | preflight text gone, but the section is out of date again: RV-6 |

## Commit 1c46861 (RV-1)
- Selector and cascade correct; no effect from 336 px (18 px at 320 and 335, 20 px at 336, 360 and 768). No conflict with `UI_UX_GUIDELINES.md`.
- Measured again by the reviewer on both builds: at 320 px in a desktop window the right edge of the ring is at 309.6 of 310 px in en, uk and ru.
- The 0.4 px margin is acceptable: the baseline ends at 309.4 px. With other fonts the new size also gives the old width (Georgia 324.5, baseline 324.8; Times New Roman 299.1, baseline 299.2). Georgia is cut at 320 px in both builds.
- Recorded everywhere as provisional; no place presents it as an owner decision.

## Evidence
The claims of `test-2.md` are backed by stored output, and the reasons why earlier checks still count are sound. Without stored output: the build and id of the image `rt0001-new:629c231`, and the figures 68 and 48 px of the skip link; neither changes a result. The skip link overlap is older than this feature (`checks/ui-base/header-ru-320.png`).

## New findings
- **RV-6, minor.** `state.md`, "Next step": still listed the finished rounds; the list of own resources was incomplete.
- **RV-7, minor, AC-5 and AC-15.** The AC-15 row did not show the owner what is provisional (its pictures are 1280 px wide), nor that the CSS rule departs from the wording of AC-5, which allows deviations only in reworded documents.
- **RV-8, minor, AC-9, not caused by this feature.** The ring check measures only the right edge. From 320 to 360 px the top of the ring is cut in both builds: it starts 5 px above the window at the search and theme buttons, 3 px at the wordmark and the language button. At 768 px it is whole. The words "is whole" in review 1 hold only for the right edge.

## Not verified
Integration tests, `dotnet ef`, images and the API were not run again; stored output read. The reviewer's own measurement had no API data and covered 320, 335, 336, 360 and 768 px with the search closed. Browsers other than Chrome and real phones. The final AC-14 record. AC-15 and the owner's answer on RV-1.
