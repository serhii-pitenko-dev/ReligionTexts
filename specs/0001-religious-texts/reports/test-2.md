# Test report 2: 0001-religious-texts

Result: no new defect in the tester's checks. AC-9 is open: the Architect runs it.

Commit under test: `629c231`; round 1: `db4a49d`; baseline: `88a9500`. Changed test files: none. No new test: the fixes are one CSS rule and one sentence in a document, which the repository's unit and integration tests cannot sensibly cover.
Scripts and output: `data/verification/0001-religious-texts/checks/round2` (git-ignored), below `round2/`.

## Changes since round 1
`git diff --raw db4a49d HEAD`, saved in `round2/changes-since-round1.txt`. Outside `specs/` exactly two files changed; the working tree was clean:
- `frontend/ReligiousTexts.Web/wwwroot/css/app.css`: 7 lines added (RV-1; a provisional choice by Claude, awaiting the owner);
- `docs/M12_1_MIGRATION_RUNBOOK.md`: line 8 (RV-4).

## Do the round 1 passes still count?

| Check | AC | Counts | Why |
|---|---|---|---|
| OC-1 | AC-1 | yes | Solution, projects and test files unchanged. Also repeated at HEAD: clean build in a fresh clone with 0 warnings, 64 + 16 tests passed. The comparison of test names was not repeated |
| OC-2 | AC-2 | yes | Checker and project files unchanged |
| OC-3 | AC-3 | yes | Migrations, model and backend code unchanged |
| OC-4 | AC-4 | yes | Backend code and Dockerfile unchanged; the database commands do not use the CSS |
| OC-5 | AC-5, AC-6, AC-7 | repeated | It compares every tracked file, so the round 1 pass does not cover HEAD |
| OC-6 | AC-8 | yes, for the image of `db4a49d` | Dockerfile, backend and entry point unchanged. An image of HEAD differs in its source by `app.css` only. I did not build or run one |
| OC-7 | AC-11 | yes | Lock code unchanged |
| OC-8 | AC-12 | yes | API code unchanged; the 69 requests go to `/api/` only, none to the CSS |
| OC-9 | AC-13 | yes | `scripts/` and backend unchanged |

## Coverage

| AC | Method | Check | Result |
|---|---|---|---|
| AC-1 | test | Full run and clean build at HEAD; names from round 1 | pass |
| AC-2, AC-3, AC-4, AC-8, AC-11, AC-12, AC-13 | one-off | Round 1, see above | pass, carried over |
| AC-5 | one-off | `oc5-round2.sh` at HEAD | pass |
| AC-6, AC-7 | one-off | `oc5-rest.js` of round 1 at HEAD, fresh clones | pass |
| AC-9 | one-off, browser | OC-10 | for the Architect |
| AC-10, AC-14 | one-off | OC-11, OC-12 | for the Architect |
| AC-15 | manual | see below | for the user |

## AC-5 at HEAD
`bash oc5-round2.sh <repo> 88a9500 HEAD <empty folder>`, exit 0. It uses the unchanged replacement rules of round 1 and prints each deviation in full.
- 625 baseline files, 630 in the result, 621 equal to the replacement.
- Three files outside this feature's folder deviate:

| File | Deviation | Since |
|---|---|---|
| `docs/UI_UX_GUIDELINES.md` | line 329, two spaces fewer in the drawing | round 1 |
| `docs/M12_1_MIGRATION_RUNBOOK.md` | line 8, the sentence of RV-4 | round 2 |
| `frontend/ReligiousTexts.Web/wwwroot/css/app.css` | 7 added lines, the rule of RV-1 | round 2 |

- The other six are this feature's own: `state.md` changed; `plan.md` and four reports new.
- I read the full diff first and then stored its hash as the accepted set. A repeat fails on any other deviation.
- The check can fail: it exits 1 on three altered copies (another value in the CSS rule, a changed volume name in `docker-compose.yml`, the old name back in `Program.cs`). Output: `round2/oc5-can-fail.txt`; the first try of the third copy had altered nothing and was repeated.

AC-6 and AC-7: the output equals round 1 in every line but one. `religiontexts` is now found 532 instead of 527 times; the number of lines with it is unchanged in every file outside this feature's folder.

## Full test run
At `629c231`, no changed test files: `dotnet test --solution ReligiousTexts.sln`, no filter, one run, exit code 0. Output: `round2/full-run.txt`.

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| ReligiousTexts.UnitTests | 64 | 0 | 0 |
| ReligiousTexts.IntegrationTests | 16 | 0 | 0 |

## Findings from earlier rounds
- RV-1: the rule is in the code as described. Whether it meets AC-9 at 320 px: for the Architect. The owner has not confirmed the choice.
- RV-4: fixed.
- RV-2, RV-3, RV-5: corrections by the Architect to report, browser check and `state.md`; not tested by me.

## New defects
None.

## Environment problems
None.

## Manual checks for the user

| AC | Steps | Expected |
|---|---|---|
| AC-15 | Look at the wordmark and the *About* text on the home page in en, uk and ru, on three screenshots or at an own address of the new image | the name looks right |

## Checks by the Architect

Image `rt0001-new:629c231`, built from a clean clone of 629c231, on own containers with invented data at 127.0.0.1:19083. Output in `checks/round2/`.

| Check | Result |
|---|---|
| OC-10 header (AC-9): seven widths, en, uk, ru, search closed and open below 960 px | pass, 33 of 33, no FAIL line (`header.txt`) |
| Focus ring of the theme button (RV-1): 320, 328, 335, 336, 360 px, desktop window and phone, en, uk, ru | pass, 30 of 30 on the real build ("as is" lines of `ring.txt`; its "trial" lines add the same rule a second time and prove nothing more) |
| OC-10 pages (AC-9): 16 pages and the disabled demo pages, three languages, two themes | pass, 102 of 102 (`pages.txt`) |
| Screenshots for AC-15 | taken again: `ac15/ac15-{en,uk,ru}.png`; at 320 px `header/header-{en,uk,ru}-320.png` |

- **Margin:** at 320 px in a desktop window the ring ends at 309.6 of 310 px. Another font or scrollbar width could cut it again.
- **OC-11 (AC-10):** the pass of round 1 counts. Only one CSS rule changed since then; no script, key or stored value.
- **RV-1 is a provisional choice by Claude,** awaiting the owner's confirmation with AC-15.
- **Seen, not part of this feature:** in Russian at 320 px the unfocused skip link wraps to two lines (68 px high, hidden by only 48 px), so it covers the top 20 px of the header. Neither its style nor its text was changed by this feature, and the baseline shows the same (`checks/skip.js`, `round2/skip/`).

### Corrections after review 2
- **RV-7, AC-5:** strictly read, AC-5 allows deviations only in reworded documents. The 7 added CSS lines of RV-1 are code, so AC-5 passes **except for this one deviation**, which the owner has to accept together with RV-1.
- **RV-8, focus ring:** the 30 measurements cover only the **right edge**. From 320 to 360 px the top of the ring is cut (5 px at the search and theme buttons, 3 px at the wordmark and the language button), with identical values in the baseline. Not caused by this feature, not changed here.
- **Skip link:** the picture of the baseline is `checks/ui-base/header-ru-320.png`.

**2026-12-25, 11:48 UTC:** the owner confirmed AC-15 and the size of 18 px below 336 px. RV-1 is no longer provisional, and the CSS rule is the accepted deviation from AC-5.
