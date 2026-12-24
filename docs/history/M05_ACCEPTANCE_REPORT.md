> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Earlier pending-review wording below is historical and superseded by [Final review](M05_FINAL_REVIEW.md). Limits and owner exclusions remain explicit.

# M05 acceptance report: for review

**Status:**
- **Task 052** (2026-11-05) drafted this reconciliation. The review accepted it as the final reconciliation report, with B1 still open.
- **Task 053** (2026-11-05) corrected B1. That correction is **pending final independent review.**

This is not run closure and not an owner sign-off.

**Result: no other mandatory blocker is identified.** B1 is corrected (§4), pending review. Every other applicable criterion is either met, owner-excluded, or later. Declaring M05 complete is for the final review and the owner; this report does not claim it.

**Basis:**
- [ROADMAP M05](ROADMAP.md#m05--ui-prototype-modern-academic-multilingual--p1): scope, the seven acceptance items, verification, outputs and *Resolves*. Two items are numbered 6, so they are cited here as 6a, 6b and 7.
- The requirements M05 cites: UX-01–UX-16, L10N-01–L10N-07, L10N-10 and L10N-11 ([REQUIREMENTS §15–§16](REQUIREMENTS.md)).
- [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md) §1, §12.7–§12.9, §14, §15, §21 and §22.
- The run's goal, including the owner's scope decision of 2026-11-01.

Details and history are in [M05_PROGRESS](M05_PROGRESS.md). Evidence is in `data/verification/20261027-001/task-NNN/` (gitignored).

**The current build** (task 053, [§2.47](M05_PROGRESS.md#247-the-dataset-titles-language-b1-run-20261027-001-task-053)):
- **Build:** `dotnet build ReligionTexts.sln` with 0 warnings and 0 errors.
- **Image:** `sha256:18b5a0e1…`, running and healthy. Only the API container was recreated.
- **Smoke:** 29/29, all 879 verses of John identical to the source.

**Evidence on earlier builds.** Many checks below ran on the build current at their own time. Later changes are covered by the later tasks' own checks, not by rerunning every earlier matrix on the final image. In particular:
- the journeys (step 8e) ran on the build of 2026-10-31;
- the 90 output screenshots are task 042's build of 2026-11-01.

**Status words:**
- **Reviewed:** implemented, and an independent review accepted it. Reviews spot-checked; the broad matrices behind them are worker evidence.
- **Worker evidence:** checked only by Claude's scripts, with no review of this claim.
- **Owner-excluded:** removed from M05 by the owner. Not tested and not passed.
- **Later:** belongs to a later milestone, or does not apply to M05's content.
- **Blocker:** a mandatory, non-excluded criterion that is not met.

**Interrupted tasks.** Tasks 037, 043 and 050 disconnected before reporting, and the Bridge reconciled them as blocked. They are not counted as successful. Their deliverables were checked, completed and reviewed through the recovery tasks 038, 044 and 051.

## 1. Acceptance

| # | Criterion | Status | Basis |
|---|---|---|---|
| 1 | UI_UX_GUIDELINES §1 checklist passes (UX-01) | Reviewed | Items 1, 2 and 9 on all 15 routes: task 042 ([§2.39](M05_PROGRESS.md#239-responsive-and-layout-audit-run-20261027-001-task-042)). The real reader on phones: task 046 (§2.42); the fallback entry's notice before the text is an accepted context-first exception. On the demonstration pages, what precedes the sample is the required demonstration label and explanation (INT-03), which is content, not chrome. Items 3–8: task 049 ([§2.45](M05_PROGRESS.md#245-localization-and-terminology-audit-run-20261027-001-task-049)): all pass, and item 4 does not apply because no AI output exists |
| 2 | No hardcoded UI strings (L10N-03) | Reviewed | Task 049's scan: 652 keys, 0 missing, 0 placeholder mismatches, no user-facing hardcoded string in a reachable state. F5 was applied in the interrupted task 050, recovered and reviewed through task 051 ([§2.46](M05_PROGRESS.md#246-localization-cleanup-and-its-recovery-run-20261027-001-tasks-050-and-051)). F3 (four unused keys) is hygiene, not this criterion |
| 3 | Language and theme persist across refreshes and sessions | Reviewed | Tasks 001–003 (§2.2–§2.4); the preferred language of texts and the text size persist too |
| 4 | Layouts at 360, 768, 1280 and 1920 px | Reviewed | Task 042: no overflow or cut text at 320–1920 px or at 200% zoom, on its build. Its fixes are accepted: L1 (the interrupted task 043, reviewed through 044, for its scope), T1 and T2 (045), R1 and the reader's L2 (046), L3 (047) and O1 (048). No real devices were used (§5, D5) |
| 5 | Polytonic Greek, Coptic, Classical Chinese and an RTL sample render correctly; only authentic excerpts with provenance | Reviewed, in Chrome on Windows 11 | Tasks 010–011, 013–015, 016–019 and 020–023 (§2.11–§2.22). Manifests are in [demo-samples](demo-samples/), fonts in the [font register](fonts/README.md) |
| 6a | Home shows Christianity and Buddhism (D-067) | Reviewed | Stage 1; task 004 for the three areas (UX-05) |
| 6b | The reader layout has *Witnesses*, *Parallels* and the fragmentary markings (§12.7–§12.9), with labelled demonstration data | Reviewed (D1 accepted for this prototype, §5) | The real reader's sections with truthful no-data states: tasks 006–008. Labelled, isolated demonstrations: the markings (011); the markings in a reader-style layout with one witness (027); one source-attested parallel (025). §12.9's corrector's siglum applies "where the source records it", and this record names no hand |
| 7 | Keyboard and contrast checks pass (UX-11) | Reviewed; contrast values are worker-computed | Step 8e (the interrupted task 037, completed and reviewed through task 038, [§2.35](M05_PROGRESS.md#235-keyboard-focus-contrast-and-journeys-audit-run-20261027-001-tasks-037-and-038)): no trap and a visible indicator at every Tab stop, on the build of that day. K1 and K2 fixed (039), K3 fixed (040–041). The contrast ratios were computed by Claude's scripts, and reviews spot-checked them |

## 2. Verification and outputs

| Item | Status | Basis |
|---|---|---|
| Build and run | Worker evidence (task 053), pending review | Build with 0 warnings and 0 errors; image `18b5a0e1…` running and healthy; smoke 29/29 with 879 exact verses (task 053) |
| Journeys J-01, J-03 (layout), J-11, J-15, J-18 | Reviewed (accepted as worker evidence) | Run in step 8e (§2.35) on the build of 2026-10-31. Later changes were checked by their own tasks, not by a journey rerun on the final image |
| Automated accessibility scan | Reviewed | axe-core 4.14.0, 158 scans (task 033, §2.31). V1, V2, I1a, V4, V3a and I1b were fixed and accepted (tasks 034–036). V3b is advisory (§4) |
| Output: runnable prototype | Worker evidence (task 053), pending review | <http://127.0.0.1:8080> |
| Output: screenshots, 3 languages × 2 themes × 3 widths | Reviewed, as historical output | 90 screenshots of task 042's build (2026-11-01), indexed in `task-042/screenshots/OUTPUT_INDEX.md`. Later changes (tasks 043–053) are covered by those tasks' own evidence and screenshots, so not all 90 show the final build |
| Output: terminology review list | Reviewed as a deliverable; terms provisional | [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md) (task 049). T1 and T2 applied as delegated consistency choices (050/051). T3–T10 stay open. The specialist review (OQ-39) is due before M09 sign-off and is not an M05 criterion |
| Output: decisions on fonts, icons and script handling; *Resolves* OQ-21–OQ-24 | Delegated [R], documented | The defaults delegated in this run, §6.1 and the font register. They are not owner approvals and the owner may change them (D4, not a blocker per the review of task 030) |

## 3. The requirements M05 cites

| Requirement | Status | Note |
|---|---|---|
| UX-01 | Reviewed | As acceptance 1 |
| UX-02, UX-03, UX-15 | Reviewed | The central theme, light, dark and system modes, no colour-only meaning (task 049, item 3) |
| UX-04 | Reviewed in part; the Devanagari fallback is unverified (D2) | Sans-serif UI and serif reading text. Three self-hosted OFL fonts ship with their licence files |
| UX-05, UX-06 | Reviewed | Task 004; stage 1 |
| UX-07 | Reviewed for M05; search is Later (M10, §22) | Description (an editorial draft), the timeline area with its no-data state, the works list. The isolated timeline demonstration is task 029 |
| UX-08 | Later (M07/M09) | Attribution, typed dates and counts need catalogue data. Nothing is invented |
| UX-09 | Reviewed | §1 item 6 (task 049) |
| UX-10 | Reviewed | As acceptance 4 |
| UX-11 | Reviewed; B1 corrected in task 053, pending review | Keyboard, focus, contrast, the automated scan and the manual pass: reviewed (8c–8e). Accessible names: every control is named (stage 3, tasks 033–036); the unnamed popup listbox is advisory (§4). `lang`/`dir` on mixed-language content: B1 (§4) |
| UX-12 | Reviewed for M05's data; Later for the rest | Loading, empty, error, not found, unavailable translation and unavailable original. *No results* is M10 and *not yet analyzed* M11/M12 |
| UX-13 | Later: does not apply | No AI output exists (M11/M12) |
| UX-14 | Worker evidence for M05's recurring elements; Later for the rest | StatePanel and LanguageBadge exist once and are reused. The AI container and a general historical-date display come with their data; the task 030 audit recorded that a component now would be speculative (D-088) |
| UX-16 | Reviewed | Design, themes, responsive layout, en/uk/ru, labelled demonstration data |
| L10N-01, L10N-02, L10N-04 | Reviewed | Task 049: 15 routes in three languages. L10N-02's search, filters, validation messages and AI labels do not exist yet |
| L10N-03 | Reviewed | As acceptance 2 |
| L10N-05, L10N-06 | Reviewed | Tasks 001–002 |
| L10N-07 | Worker evidence | A new language needs: resources; culture registration (`Preferences.Cultures` and `preferences.js`); a selector name key; and a CLDR plural rule in `PluralForms.cs` if its plural categories differ from en/uk/ru. No component changes. Not reviewed on its own |
| L10N-10 | Reviewed for M05's content; Later for the rest | Numbers and modern dates follow the UI culture. The BCE patterns follow §17, with F1 and F2 fixed (050/051). General HistoricalDate formatting (CE, crossing the era boundary, qualifiers) comes with dating data |
| L10N-11 | **Not complete as a requirement.** Met for M05's explicit sample acceptance | Reviewed: the reader and the four acceptance-5 samples carry `lang` and `dir`; RTL inside the LTR UI uses `<bdi>`; quoted English is marked (050/051); B1 corrected (053, pending review). **Unverified:** Devanagari, and numerals inside RTL text. These remain Phase 1 obligations outside M05's explicit four-script acceptance (D2) |

## 4. Items assessed against their own criteria

| Item | Finding | Classification |
|---|---|---|
| **B1: the dataset title** in *About this text*, "eBible.org russyn: Синодальный перевод (USFX package)" | English and Russian in one value, with no language recorded by the catalogue. It inherited the UI language, and UX-11 and L10N-11 / §15 require `lang` on mixed-language content. **Task 053:**<br>• **About this text.** `<dd lang="">` in `Components/AboutText.razor`: the value is marked as of unknown language, unchanged and unparsed.<br>• **Library card.** The dormant fallback in `Components/TextVersionCard.razor`, used when a record has no distributor, gets the same treatment with `<span lang="">`.<br>• **Live check.** en/uk/ru at 1280 and 360 px: the text is identical to the API value, and the box, lines, font and screenshots are identical before and after. The library card is unchanged | **Corrected, pending final review.** The unknown tag stops the value claiming the interface language. It is no per-part annotation: that needs language-tagged metadata (L10N-12, M07/M08) |
| **V3b:** axe `region` on the open language menu and select lists | MudBlazor renders popovers at the end of `body`, outside the landmarks. In axe-core 4.14.0's own metadata the rule is tagged `best-practice`, not WCAG. The menu and lists work by keyboard and return focus (§2.35, §2.36) | **Advisory**, accepted by the review on the existing evidence, not on screen-reader validation |
| **Unnamed open listbox** of the three selects | Chrome's tree shows `listbox ""`. Focus stays on the combobox, which is named and reports `expanded=true`, with `aria-activedescendant` on named options that carry their selected state (task 039). axe 4.14.0 exempts combobox popups from `aria-input-field-name`. ARIA 1.2 does ask for a listbox name, and MudSelect 9.11 offers no parameter for one | **Advisory:** a framework deviation from ARIA authoring. Accepted by the review on the existing evidence, not on screen-reader validation |
| **Mixed-language accessible names:** "Read this work: …" and "Read …: Синодальный перевод" | They come from `aria-label`. An attribute cannot carry a second `lang`, and the titles carry `lang` where they are shown. WCAG 3.1.2 excepts proper names | **Not a defect:** a platform limit |

## 5. Scope questions, as accepted by the review of task 052

- **D1, accepted for this prototype.** Acceptance 6b asks that the reader layout *includes* the sections and markings *with labelled demonstration data*, and §22 gives the populated sections on real data to M09. Several witnesses, the other statuses, *Show witnesses not covering this passage*, *Open parallel* and *Compare* need data. They belong to M09; *Compare* is not in the MVP.
- **D2, accepted only as unverified future-script coverage.** It is outside the explicit four-script sample acceptance of M05. Devanagari, UX-04's Devanagari fallback and numerals inside RTL text remain unverified Phase 1 obligations (D-012, D-069). L10N-11 is not claimed complete. This is not an owner deferral.
- **D3, owner-excluded (2026-11-01).** Screen-reader validation is excluded, including §15's NVDA spot check [R] and the selected passage's validation "with a screen reader in M05". Not tested and not passed. The `aria-current` state itself is implemented (task 005).
- **D4, not a blocker.** OQ-21–OQ-24 are answered by delegated defaults, not owner approvals.
- **D5, an explicit platform limit.** No M05 criterion names a browser or a device. All evidence is Chrome 156 on Windows 11, at desktop and emulated phone widths. The owner may ask for more.
- **D6:** settled by the review of task 031.

## 6. Limits kept, not M05 criteria

- **Unchanged items:**
  - F3, four unused keys;
  - T3–T10, provisional terms;
  - OQ-39, the specialist review, due before M09 sign-off.
- **Editorial drafts.** The tradition introductions are drafts, visibly unapproved (D-051).
- **The sample and the timeline:**
  - no corrector's siglum in the Greek sample;
  - no populated tradition timeline, witness, parallel or alignment data (M07/M09).
- **Not tested:**
  - Chrome on Windows 11 only, no real devices;
  - no screen reader (owner-excluded);
  - no native-speaker reading of uk and ru.
- **Not committed.** All M05 work is uncommitted in the working tree; the run allows no commits.

**Blockers: 0 open known.** B1 is corrected in task 053 and pending final independent review. No other mandatory blocker is identified.
