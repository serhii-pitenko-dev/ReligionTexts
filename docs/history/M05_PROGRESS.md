> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Earlier pending-review wording below is historical and superseded by [Final review](M05_FINAL_REVIEW.md). Limits and owner exclusions remain explicit.

# M05 progress — UI prototype

**Status:** working notes, last updated 2026-11-05 (run 20261027-001, task 053: B1 corrected, the mixed-language dataset title marked `lang=""`, pending final independent review, §2.47. No other mandatory blocker identified. M05 is not declared complete. Task 052: the final acceptance reconciliation, accepted as the report for review, in [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md), with the handoff [M05_HANDOFF](M05_HANDOFF.md). Tasks 050–051: the localization cleanup F1, F2, F4–F7, T1 and T2. Task 050 was interrupted before its report, and task 051 recovered it without replaying it. Accepted as the recovery and the scoped delivery, §2.46. The owner excluded screen-reader validation from M05 on 2026-11-01: owner-excluded scope, not a pass. Task 049: the report-only localization and terminology audit, the rest of 8f and the list of 8g, accepted as the audit and terminology-list deliverable, §2.45 and [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md); task 048, accepted for the O1 scoped fix: a tap that closes the chapter list no longer acts on the page, §2.44; task 047, accepted for L3 and the popups' placement and pointer presses: §2.43; task 046, accepted for its scope: the reader's start on phones, R1 and the reader part of L2, §2.42; task 045, accepted for T1 and T2: the short passages and note markers, §2.41; tasks 043–044: the 44 px touch-target fix L1, reviewed for its scope, §2.40; task 042, accepted: the report-only responsive and layout audit, the first part of 8f, §2.39; task 041, accepted: focus after a keyboard page change goes to the page line at the start of the text, in view, §2.38; task 040 began K3, §2.37; K1 and K2 are §2.36, task 039; the 8e audit itself is §2.35, tasks 037–038; the fixes from the accessibility scan are §2.32–§2.34, the scan itself is §2.31; the acceptance-gap audit is §6.3). **Nothing in this document is an approved decision.** Approved decisions are only in [DECISIONS](DECISIONS.md). Implementation choices made here are delegated defaults ([R]), not product decisions. Open items stay open in [OPEN_QUESTIONS](OPEN_QUESTIONS.md).
Related: [ROADMAP M05](ROADMAP.md#m05--ui-prototype-modern-academic-multilingual--p1) · [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md) · [USER_JOURNEYS J-01](USER_JOURNEYS.md#j-01--browsing-religious-traditions) · [frontend README](../frontend/README.md)

## 1. Staged plan (Bridge run 20261026-002)

On 2026-10-26 the owner authorized the first M05 UI package: home cards, usable tradition pages, and continued access to the John reader. UI details are delegated. It runs as **three sequential stages**. Each stage is one task, followed by a report, a ChatGPT review and corrections. No stage starts before the previous one is reviewed.

| Stage | Scope | Status |
|---|---|---|
| 1 | Home, shell navigation, equal Christianity and Buddhism cards, minimal working tradition pages | **Delivered and reviewed** (task 001). The reviewer inspected the source and screenshots, ran `smoke.ps1` (29/29) and opened the live pages |
| 2 | Tradition pages: works lists from the catalogue API, honest empty, error and loading states, editorial drafts, paths to the library | **Delivered and reviewed** (task 002). The reviewer checked the loading and cancellation logic, the mapping, the shared card and the docs, followed Christianity → Read in the live browser, and ran `smoke.ps1` (29/29) |
| 3 | Cross-screen localization, accessibility, responsive and reader regression review, with fixes | **Delivered and reviewed** (task 003). Accepted and closed. ChatGPT reviewed the source, checked independently in the live app that one Escape closes each menu and returns focus, and ran the API and source smoke (29/29). Findings and fixes in §4.1 |

Run 20261026-002 is closed. It did **not** complete M05. Later work:
- **M05:** continued in run 20261027-001 (§1.1); what remains is in §6.
- **M07:** tradition data in the database and API.
- **M09:** the full works lists with dating, attribution and canon context.
- **M10:** search.

### 1.1 Run 20261027-001: completing M05 in small reviewed steps

On 2026-10-27 the owner authorized completing M05: one small task at a time, each followed by a ChatGPT review before the next is sent. UI choices are delegated and stay recommendations ([R]), not owner approvals.

| Task | Scope | Status |
|---|---|---|
| 001 | Settings foundation: interface language and theme (light, dark, system), shared with the app bar, persistent, tolerant of unavailable or corrupt storage (§2.2). Also this run's checklist (§6) and the stage 3 reconciliation | **Delivered and reviewed.** Accepted after ChatGPT reviewed the source of Settings, `Preferences` and the JS persistence and theme integration, checked live that Dark survives a reload and that System can be restored, ran the read-only `smoke.ps1` (29/29, all 879 verses identical), and read the build (0/0) and browser (409/409) evidence. Its documented limitations stand (§5) |
| 002 | Preferred language of texts and truthful version selection and fallback when a work is opened (§2.3) | **Delivered and reviewed.** Accepted after ChatGPT reviewed the source of `VersionSelection`, `ReadWork` and the reader's automatic-choice check. Live, `/works/john/read` selected the Russian John with an accurate English-preference fallback notice, and a direct `/read/synodal-john/1` showed no automatic-choice notice. ChatGPT also ran its own API and source smoke (29/29, all 879 verses identical). Its limits stand: multiple versions were only mocked, and nothing is assumed about curator defaults or completeness (§2.3). The reader-focus issue stays tracked for the shell and accessibility step (§6) |
| 003 | Reading text size, split from the proposed step 2 (§2.4) | **Delivered and reviewed.** Accepted after ChatGPT reviewed the report and the size preference, the JS and the reader code, and read the build (0/0) and browser (259/259) evidence. Independently, it opened the live reader, went from 18 to 20 px, saw a computed verse size of 20 px and kept 20 px after a reload. Its API and source smoke passed 29/29, with all 879 verses unchanged. The limits in §2.4 stand |
| 004 | Responsive shell and navigation, the UX-05 home areas, and focus on the reader's heading after it loads (§2.5) | **Delivered and reviewed.** Accepted after ChatGPT reviewed the source of the shell, the home page, `HeadingFocus` and `shell.js`. Independently, it reviewed a live screenshot and the accessibility tree of the home page, and checked the reader rail with focus correctly on the loaded H1. Its smoke passed 29/29 with all 879 verses identical, and it read the build (0/0) and browser (581/581) evidence. The limits in §2.5 stand |
| 005 | Passage selection and version-specific passage links, the first part of the research-panel step (§2.6) | **Delivered and reviewed.** Accepted after independent browser verification: the direct link to John.6.65 resolved to page 3, and ArrowDown selected John.6.66 with the URL and `aria-current` updated. ChatGPT's own API smoke passed 29/29, with all 879 verse texts identical to the source. The limits in §2.6 stand |
| 006 | The research-panel container and the selected passage's context, the second part of the research-panel step (§2.7). No panel sections yet | **Delivered and reviewed.** Accepted after an independent code review, live desktop passage updates and ChatGPT's own API smoke (29/29, all 879 verses identical). The mobile evidence was inspected, not independently rerun. The limits in §2.7 stand |
| 007 | The research panel's Original text and Translations sections, with truthful unavailable states (§2.8). No witnesses, parallels or fragmentary markings yet | **Delivered and reviewed.** Accepted for the current real corpus after a code review, ChatGPT's own browser checks of the disclosures and keyboard, and its API smoke (29/29, all 879 verses identical to the source). The multi-version scenarios were only mocked, so they are not independent evidence of how real data behaves; that limitation stands (§2.8) |
| 008 | The research panel's Witnesses and source-attested Parallels sections, with truthful no-data states (§2.9). No fragmentary markings, timeline, fonts, script samples or demonstrations | **Delivered and reviewed.** Accepted for the real no-data states after a code review, ChatGPT's own live browser checks of the disclosures, Tab order and Enter, and its API smoke (29/29, all 879 verses identical to the source). The populated witness and parallel prototypes and the fragmentary markings remain explicitly open (§2.9, §6) |
| 009 | The tradition pages' timeline area with a truthful no-dating-data state (§2.10). No populated timeline, axis, dates, events or controls | **Delivered and reviewed.** Accepted after a code review and ChatGPT's own live inspection of both tradition pages: correct no-data states, catalogue states preserved. API smoke 29/29, all 879 verses identical to the source. The populated timeline remains (§6.2, 5b) |
| 010 | Preparation for the fragmentary-transcription demonstration: a source-verified manifest for one Greek sample (§2.11). Documentation and one unmodified source record only; no UI, provider, fonts or rendering | **Delivered and reviewed.** Accepted as preparation. Review downloaded the pinned source, confirmed its SHA-256, and inspected the embedded CC BY 3.0 notice, the licence conditions and the EpiDoc documentation of ancient corrections. Within delegated scope, it decided two things. The record is suitable only as an isolated demonstration of script and markings, never as a witness or parallel of John. The run goal covers its local storage and private display with attribution (manifest §2). By itself it fulfils no UI acceptance |
| 011 | The isolated fragmentary Greek transcription demonstration built from the task-010 sample (§2.12). One labelled page reached from Settings, an isolated static-file provider, and the six lines with their source markings, notes, legend, source and licence | **Delivered and reviewed.** Accepted for its bounded, isolated Greek demonstration. Review inspected the provider, parser and rendering source, the live six-line content and the accessible labels. It also clicked correction note 1 and checked that Enter on "Back to line 2" returns focus to its marker. Its own API and source smoke passed 29/29, all 879 verses unchanged. The wider responsive, glyph and language checks are Claude's reported evidence, not rerun by review. Other scripts, populated research and timeline demonstrations and the final audit remain |
| 012 | The reader breadcrumb (RDR-06, §2.13): Home › Tradition › Work › Chapter, from the catalogue metadata of the version and the explicit tradition mapping. No new route, version picker or other feature | **Delivered and reviewed.** Accepted for the bounded reader breadcrumb. Review inspected `Reader.razor` and `TraditionCatalog.ForWork` and opened the real John.6.40 deep link. It checked that Chapter 6 → Next → Chapter 7 updates the breadcrumb, and that Enter on its Christianity link opens the right tradition page. Its own API and source smoke passed 29/29, all 879 verses unchanged. The work stays plain text and the Collection level absent, for the documented metadata and route reasons. The wider browser matrix is Claude's reported evidence, not rerun by review. The shared breadcrumb 44 px target issue is tracked for the final accessibility audit (§6.2, step 8) |
| 013 | Preparation for a Coptic script demonstration: a source-verified manifest for one Coptic sample (§2.14). Documentation and one unmodified source record only; no UI, provider, fonts or rendering | **Delivered and reviewed.** Accepted as source preparation only. Review independently downloaded the pinned Coptic SCRIPTORIUM record and matched its 11,590 bytes and SHA-256 to the local file. It inspected the embedded CC BY 4.0 and `cop` language declarations, inspected the excerpt byte range and matched its hash, fetched the pinned DDbDP upstream licence notice, and read the official CC BY 4.0 and 3.0 terms. No rendering acceptance |
| 014 | The isolated Coptic typography specimen from the task 013 record (§2.15): one labelled page reached from Settings, its own static-file provider with an integrity check, lines 8–10 as plain text nodes in `cop`/`ltr`, a list of the marks, source and licence. Installed system fonts only, checked on pixels | **Delivered and reviewed.** Accepted for the bounded local Windows specimen, with portability explicitly still open. Review inspected the `CopticSpecimen` and provider source, the live page, its labels and source links, all three DOM lines and the combining examples (single text nodes, `cop`/`ltr`, the intended font stack), a screenshot and the page's cancellation logic. Its own API and source smoke passed 29/29, all 879 verses unchanged. The full font-pixel and responsive matrix is Claude's reported evidence, not rerun by review |
| 015 | The Coptic specimen's font (§2.16): one verified, self-hosted OFL font, Noto Sans Coptic 2.004, with its licence file, instead of the dependence on the Windows-only Sans Serif Collection. No other script, page or feature | **Delivered and reviewed.** Accepted with its cross-browser and cross-platform verification limits kept. Review inspected the CSS and the font register, downloaded Google Fonts' official font and OFL copies and matched their hashes to the shipped files, inspected the line-9 close-up, and checked the live page notice, the three exact DOM lines (single text nodes) and the declared font stack. Its own API and source smoke passed 29/29, all 879 verses unchanged. The full pixel matrix and the CDP platform-font results are Claude's reported evidence, not rerun by review. Task 016 corrected the font register's count of the specimen's code points (28, not 23) |
| 016 | Preparation for a Classical Chinese typography demonstration: a source-verified manifest for one sample (§2.17). Documentation and one unmodified source record only; no UI, provider, fonts, rendering, imports or Docker rebuild. Also the task 015 status reconciliation and the font register's code-point count | **Delivered and reviewed.** After task 017's corrections, accepted as source preparation for the narrowly isolated local specimen, with its recorded limits: not an expert collation, not a broader dataset rights decision. Review independently fetched revision 2125439 through the public Wikisource API with a generic User-Agent and matched its 602 bytes to the stored SHA-256. The API metadata confirmed parent 2034850, the timestamp and contributor Ikan. Review also fetched Terms of Use revision 98524 and read the original CC BY-SA 3.0/GFDL grant and its attribution and modification clauses |
| 017 | Corrections to task 016 (§2.17): containment of one request whose User-Agent carried the owner's personal data; a sourced licence basis for the pinned revision (originally granted CC BY-SA 3.0, and its later versions); the Commons tag described as evidence; a reproducible evidence summary (manifest §10). No UI, fonts, provider, Docker or new source search | **Delivered and reviewed.** Accepted with task 016 (above). Review inspected the corrected anonymous fetch helper. The reconstruction of the User-Agent incident remains Claude's reported evidence, not independently proven. The owner was informed |
| 018 | The isolated Classical Chinese specimen from the pinned record (§2.18): a check of the page footer and discussion page before display, one labelled page reached from Settings, its own static-file provider with an integrity check and a narrow parser, and the heading and the 168 characters in `lzh-Hant`/`ltr`. Installed fonts only. No other M05 feature | **Delivered and reviewed: accepted** for the isolated specimen, with serif typography and platform portability still open. Review read `ClassicalChineseSpecimen` and its provider, inspected the page's plain-text `lang`/`dir`/`translate` markup, opened the live page, and inspected its screenshot and DOM (168 body characters, one text node, `lzh-Hant`/`ltr`). Its own API and source smoke passed 29/29, all 879 verses unchanged. The broader matrix, the font CDP checks and the rights-footer check remain Claude's reported evidence, not independently rerun |
| 019 | The specimen's self-hosted OFL Traditional Chinese serif (§2.19): Noto Serif CJK TC 2.003 Regular, the official release file unchanged with its licence, applied only by `:lang(lzh)`. No other script or corpus | **Delivered and reviewed: accepted** with explicit size and platform limits. Review read the report, the font register, the CSS and the Razor markup. It fetched the official Serif2.003 raw font and LICENSE with the anonymous `source-check/1.0` User-Agent and compared their bytes with the shipped files by SHA-256: both identical (font 24,541,904 bytes, LICENSE 4,301 bytes). Its live browser screenshot shows the serif sample, and the DOM holds the exact 168-character text, `lzh-Hant`/`ltr`, with the intended CSS family. Its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The CDP, regional-form, responsive and no-fetch matrix remains Claude's reported evidence, not independently repeated. The 24.5 MB on-demand asset is accepted for this isolated local prototype; cross-browser and cross-platform rendering and any later packaging optimization remain limitations |
| 020 | Preparation for an RTL script demonstration (§2.20): one authentic pointed Hebrew source sample, the poem קַן צִפּוֹר from Project Ben-Yehuda's public-domain dump (release `2026-03`), stored unmodified with the release's licence file, hashes and a source-verified manifest. Documentation and source files only; no UI, CSS, fonts, provider, import or Docker rebuild. Also the task 019 status reconciliation | **Delivered and reviewed: accepted** after task 021's correction, as source preparation for the isolated local RTL demonstration, with the recorded rights, platform and content limitations. The first review independently retrieved `txt/p89/m954.txt` and `LICENSE` from commit `5e4277fead7b565f32cc4b352abd3565023a77d8` with only the User-Agent `source-check/1.0`; both match the stored files by SHA-256 (482 and 488 bytes). It read the report, the manifest and the scoped list of changed files. Finding: the manifest's §3 Text cells for file lines 7, 11, 15, 19, 25, 29 and 33 were not the stored strings: their combining marks had been reordered, and they equalled the source only after NFC. That contradicted the no-normalization rule and the range hashes beside them. Rows 1 and 37 matched, and the raw source was intact. The public-domain statement stays the publisher's statement, not an independent legal conclusion. Corrected in task 021 (below) |
| 021 | Correction of task 020's manifest after review (§2.20): the §3 table's Text cells for file lines 7, 11, 15, 19, 25, 29 and 33 replaced by the exact UTF-8 decoding of their byte ranges, and eight further Hebrew runs with reordered marks replaced by their exact source forms. Verified by code-point and byte comparison. Source files and hashes unchanged; no UI, CSS, fonts, provider, fetch or Docker rebuild | **Delivered and reviewed: accepted.** Review read the report and the scoped list of two changed files. It compared all nine §3 table cells with the source file's lines and byte ranges by ordinal string comparison, and verified every range SHA-256: 9 of 9 exact. The raw source and the licence stay pinned, and the first review's independent fetch matched both upstream files. The broader audit of Hebrew runs across the documents remains Claude's reported evidence, not independently repeated |
| 022 | The isolated pointed Hebrew RTL specimen (§2.21): one labelled page reached from Settings, built only from the accepted record and selection. A static copy with a SHA-256 gate, strict UTF-8 and a strict shape parser; the heading and eight lines in two stanzas, `lang="he"` and `dir="rtl"`, exactly as stored; Hebrew isolated in interface text. An interim installed serif, Times New Roman, scoped to the specimen; no font installed or fetched. Also the task 020–021 status reconciliation | **Delivered and reviewed: accepted as an isolated local RTL specimen with interim-font and coverage limits.** Review read HebrewSpecimen, the provider, the Razor markup and the scoped CSS, and inspected the live page screenshots, all eight lines included. It compared the heading's and all eight lines' DOM code-point arrays with the raw file's selected lines: all exact, the non-canonical marks included. It confirmed `he`/`rtl` and the intended computed font stack, and its own `scripts/smoke.ps1` passed 29/29, all 879 John verses identical. The full browser matrix and the CDP platform-font, failure-state and pixel-control checks remain Claude's reported evidence, not independently repeated |
| 023 | The Hebrew specimen's self-hosted OFL serif (§2.22): Noto Serif Hebrew 2.004 Regular, the official release file unchanged with its licence, applied only to the specimen's heading and lines, and the en/uk/ru font note. No other script, corpus or UI change. Also the task 022 status reconciliation and the owner's scope clarification for the later parallels demonstration (§6.2, 6e) | **Delivered and reviewed: accepted with the stated platform and coverage limits.** Review read the report, the font provenance entries and the CSS. It downloaded the official release archive anonymously and matched the shipped Regular TTF and `OFL.txt` to its entries by SHA-256: both identical. It inspected the live Hebrew specimen's screenshot and all nine DOM strings, `he`/`rtl` and the computed font family, and its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The full browser matrix and the CDP and pixel comparisons remain Claude's reported evidence, not independently repeated |
| 024 | Source and data specification for one Gospel parallel, the feeding of the five thousand (§2.23): John 6:1–13 (in the local Synodal John) and Mark 6:30–44 (not in the library), as grouped by A. T. Robertson's *Harmony of the Gospels* (1922), §72, with a proposed UI mapping. A manifest only: no UI, provider, data file, import or Docker change. Also the task 023 status reconciliation | **Delivered and reviewed: accepted as preparation.** Review read the report and the manifest's UI mapping and checked Robertson's Gutenberg HTML: section 72 explicitly groups Mark 6:30-44 and John 6:1-13, and section 73 starts John at 6:14. The one-pair scope and the reference-only approach match the owner's clarification; no further source survey is needed |
| 025 | The one isolated, populated Parallels demonstration (§2.24): `/demo/gospel-parallel`, reached only from Settings, showing John 6:1–13 with one source-attested parallel, Mark 6:30–44, cited to A. T. Robertson's *Harmony of the Gospels* (1922), §72, in en/uk/ru. A static provider, no API, no import; the reader's own Parallels section unchanged. Also the task 024 status reconciliation | **Delivered and reviewed: accepted as one isolated populated Parallels demonstration, not full Acceptance 6b or M05.** Independent review read the report, the provider and the Razor code, inspected the live page, its accessibility tree, a screenshot and the exact source-link destination, clicked the local anchor to John.6.1 and observed the correct research context and the unchanged no-data state of the real reader's Parallels section. The existing API/source smoke passed 29/29, all 879 verses identical. The responsive, localization and keyboard matrix remains reported evidence, not independently repeated |
| 026 | Source and data specification, with no UI, for one witness and attestation example (§2.25): the accepted Greek papyrus P.Cair. Zen. 3 59450 as the single witness of its own documentary text, edition lines 1–6, with *present in surviving text* and *physically missing or damaged* directly supported and the other three statuses unsupported; not a witness of John. Also the task 025 status reconciliation | **Delivered and reviewed: accepted as preparation, with the implementation decisions recorded in §2.25.** Independent review read the report and the proposal, and inspected the actual pinned DDbDP XML, lines 1–6, and the HGV XML identity, material, origDate and unknown fields. The reported statuses correspond to the markup. This is source-reported evidence, not an examination of the papyrus. No full M05 claim |
| 027 | The isolated Witnesses demonstration (§2.26): `/demo/witness-attestation`, reached only from Settings. The accepted Greek transcription in a reader-style layout, with one witness, the papyrus itself, as the one witness of its own text in the research panel's Witnesses section. Selecting an edition line shows its source-reported status, or a breakdown for lines 4 and 5. HGV metadata with attribution; the pinned HGV record kept as a source. Also the task 025/026 status reconciliation | **Delivered and reviewed: accepted as the isolated one-witness reader-layout demonstration, with its stated coverage and platform limits.** Review resumed on 2026-10-31. Independent review read the report, `LineEvidence` with its source mapping, and the shared `reader.js` change for closed details. It inspected the live page and a desktop screenshot. It selected line 5, then pressed End to select line 6: the breakdown was correct, followed by the unknown-extent loss wording. At 768 px it opened the research sheet. It checked that Shift+Tab reaches *Witness details* inside the sheet with the details closed, and that Escape closes the sheet and returns focus to its opener. The existing smoke passed 29/29, with all 879 John verses identical. The full matrix, the notes and the refactor comparison remain Claude's reported evidence, not independently repeated |
| 028 | Source and display specification, with no UI, for the isolated populated timeline demonstration (§2.27): the pinned HGV dating of P.Cair. Zen. 3 59450, with its signed-year convention verified against TEI, W3C XML Schema and EpiDoc documentation, a minimal accessible timeline mapping, and the M05 criteria one object covers. Also the task 027 status reconciliation | **Delivered and reviewed: accepted as preparation, with qualifications.** Documentation only, so there was no runtime behaviour to accept; M05 remains incomplete. Within delegated scope the review decided: a separate isolated page; catalogue dating and witness event W; the proposed linear window and table; the already licensed HGV fields may be shown with attribution; the original phrase first, then HGV's recorded approximate bounds, 275–226 BCE, with no exact date or probability; the diamond for the event type only, never at a midpoint that implies a year; the Witnesses demonstration unchanged. It required wording corrections (the bounds as "recorded by HGV", with neighbour consistency only an inference; no "undisputed"; "not assigned to a tradition in this library"; the 150-year axis, not "one century") and the reconciliation of stale wording about the fragmentary markings. Both are applied in task 029 |
| 029 | The isolated timeline demonstration (§2.28): `/demo/timeline`, reached only from Settings. One entry, HGV's dating of P.Cair. Zen. 3 59450: the phrase first, then the recorded bounds as an approximate band on a localized linear axis, a visible legend, keyboard-operable native details and an always-visible table, in en/uk/ru. A static provider, no request. Also the task 028 corrections and the fragmentary-markings status reconciliation | **Implemented and desktop-reviewed; narrow-screen verification pending in the audit.** Independent review read `TimelineDemoProvider.cs` and `TimelineDemo.razor` and inspected the live desktop page. It checked that Enter opens and Space closes the native disclosure, and that its source fields match the reported values. Its own `scripts/smoke.ps1` passed 29/29, all 879 John verses identical. The desktop screenshot was legible. The review's narrow-viewport screenshot was inconclusive (an abnormally scaled capture), so there is no independent mobile acceptance. The 54/54 matrix remains Claude's reported evidence. Task 030 re-checked 360 px (§2.28, §6.3); that is also Claude's evidence, for review |
| 030 | Acceptance-gap audit and documentation reconciliation, no code (§6.3): the M05 acceptance and the requirements it cites mapped to implemented, missing or unverified, and later-milestone items; one focused 360 px browser check of task 029; stale status wording in this file, the READMEs and ROADMAP corrected | **Delivered and reviewed: accepted as a gap audit, not final M05 sign-off.** Independent review read the complete result and §6.3. It compared ROADMAP M05's scope and acceptance, and the UI_UX_GUIDELINES target-size rules, with the current breadcrumb CSS. It inspected Claude's 360 px English figure and Ukrainian dark stacked-table screenshots: legible, no abnormal scaling, and the broken era abbreviation visible. These are reviewed worker screenshots, not an independently repeated mobile runtime. Review direction:<br>• G3 is real clarity work.<br>• The SVG children exposed inside the image are an accessibility finding pending verification, not an established WCAG violation.<br>• D1 and D6 are review decisions. The D4 defaults were delegated in this run, so they are not an owner blocker.<br>• L10N-11 coverage and screen-reader validation stay unresolved requirements for the final review |
| 031 | Step 8a, gap G2 (§2.29): every breadcrumb link at least 44 × 44 CSS px, through one shared CSS rule, on the reader, the tradition pages and the seven demonstrations. No other audit item | **Delivered and reviewed: accepted for G2.** The review measured the live reader breadcrumb (Home 44 × 44, Christianity 70.9 × 44 CSS px). Enter on Christianity opened the tradition page, and Back returned to the exact John 6, page 2, passage 40 URL. It repeated the smoke: 29/29, 879 verses identical. The full matrix and the mobile checks stay Claude's evidence, not independently repeated. The extra breadcrumb height is accepted within the delegated UI choices |
| 032 | Step 8b, gap G3 (§2.30): timeline clarity. The caption and About text name the window by its edge ticks, the band gets "Start of 275 BCE" and "End of 226 BCE" labels at its caps, the drawing inside the named image is hidden from assistive technology, and the timeline's era abbreviations use no-break spaces. No data, date, geometry or other demonstration changed | **Delivered and reviewed: accepted for G3.** The review read the report, the provider conversion and the SVG markup. It inspected the live desktop figure, the caption, the end labels and the unchanged raw HGV values, and Enter and Space still open and close the details. It accepted the uk dark 360 px screenshot as reviewed worker evidence, not an independent mobile run. It repeated the smoke: 29/29, 879 verses identical. No screen-reader pass and no M05 sign-off are claimed. The uk/ru double full stop in the raw-value note goes to later localization cleanup (8g) |
| 033 | Step 8c, gap G1 (§2.31): the automated accessibility scan, report only. axe-core 4.14.0, 158 scans of every route and the main expanded states, en/uk/ru, light and dark, 360 and 1280 px. Five root causes of violations and one incomplete result treated as a finding, with a prioritized small-fix queue for 8d. No code changed | **Delivered and reviewed: accepted as the report-only automated audit** with its stated coverage and manual-check limits. The review read the report, the grouped findings and the scan script and options, confirmed no rule suppression, real local routes and states and the source evidence for V1 and V2; it did not rerun the scans. G1's scan is run; accessibility is not signed off |
| 034 | Step 8d, the first two items of the §2.31 queue (§2.32): V1, the fragmentary demonstration's scrolling raw XML is now a focusable region named by its summary; V2, the compact language button's name starts with the visible code ("EN, interface language: English"). Checked before and after in real Chrome, en/uk/ru, light and dark, 360 and 1280 px; axe rerun on 59 affected states, both rules now pass; smoke 29/29 | **Delivered and reviewed: accepted for V1 and V2.** The review read the report and source, checked the live fragmentary page (Enter opens the raw XML, Tab focuses the named region, PageDown scrolls it with the focus ring, Tab leaves) and the compact button's name, and passed its own smoke (29/29, 879 identical); the localized matrix and the axe rerun were not repeated |
| 035 | Step 8d, I1a and V4 of the §2.31 queue (§2.33): the reader's verse number is read from visually hidden "Verse N" text with the visible digits hidden from assistive technology, instead of an `aria-label` on a generic span; the bottom chapter navigation is named "Chapter navigation after the text". Checked before and after in real Chrome, en/uk/ru, light and dark, 360 and 1280 px; axe rerun on 32 reader states; smoke 29/29 | **Delivered and reviewed: accepted for I1a and V4.** The review read the report and the reader markup, checked the live reader (distinct navigation names, no `aria-label` on the number span, localized hidden label with `aria-hidden` digits, ArrowDown selects John 6:41 and updates the URL) and passed its own smoke (29/29, 879 exact); the matrix, copy and axe evidence were not repeated. Later checks must not overwrite the user's clipboard |
| 036 | Step 8d, V3a and I1b of the §2.31 queue (§2.34): the shell notice is now in a `footer`, the page's one contentinfo landmark, and the language chip has no `aria-label`, so its visible text is read. Checked before and after in real Chrome on Home, Library, the reader and a demonstration, en/uk/ru, light and dark, 360 and 1280 px; axe before and after on 60 states; smoke 29/29 | **Delivered and reviewed: accepted for V3a and I1b.** Independent review read the report and both source changes. The live reader exposes exactly one contentinfo landmark, which holds the unchanged local-copy notice, and the language chips keep their visible text, for example "Russian (ru)", with no `aria-label`. Its own API and source smoke passed 29/29, all 879 verses exact. The full matrix and the axe evidence are reviewed worker evidence, not independently repeated. No screen-reader pass and no M05 sign-off. V3b stays pending manual review |
| 037 | Step 8e: the consolidated keyboard and focus, contrast and journeys audit, report only (§2.35) | **Interrupted.** The worker ran the checks on 2026-10-31 and disconnected before reporting. The Bridge reconciled the task as blocked, with execution uncertain. It changed no project file. Its evidence is kept; task 038 completed it instead of replaying it |
| 038 | Recovery of task 037 (§2.35): its evidence compared with its baseline; reliable, superseded and failed checks separated; only the missing parts completed (one contrast state, the J-11 text discrepancy, axe's undetermined open-list results); the consolidated findings with a small-fix queue (K1–K3). Report only. Also the task 036 status reconciliation | **Delivered and reviewed: accepted as the recovery and report-only audit, not as final acceptance.** Review read the report, the relevant existing CSS and the uk dark 360 px chapter-list screenshot. The evidence is worker-produced; the full audit was not independently rerun. K3, V3b and D2, D3 and D5 stay open |
| 039 | K1 and K2 of the §2.35 queue (§2.36): the shared accent ring around a focused select; in open select lists, an accent ring on the keyboard position and a leading marker with semibold text on the current value. CSS only, for the chapter select and both Settings selects. Checked before and after in real Chrome, en/uk/ru, light and dark, 360 and 1280 px; axe on 18 open lists before and after; smoke 29/29 | **Delivered and reviewed: accepted** after review of the code and the report and an independent live keyboard check of the chapter select. In that check, the selected Chapter 1 kept its inset marker while ArrowDown gave Chapter 2 its separate outline. Escape kept Chapter 1, closed the list and returned visible focus to the field. The wider matrix, build and API results are worker evidence, not an independently repeated audit. The unnamed popup list, V3b and D2, D3 and D5 stay open |
| 040 | K3 of the §2.35 queue (§2.37): focus after a page change. After a page change within a chapter (page buttons, Back or Forward), focus in the page buttons goes to the current page's button; Previous and Next keep it while enabled. `Reader.razor` and `reader.js`. Checked before and after in real Chrome, en/uk/ru, light and dark, 360 and 1280 px, keyboard, history and pointer; smoke 29/29 | **Reviewed: acknowledged as a partial improvement, not final pagination accessibility acceptance.** Review read `Reader.razor` and `reader.js` and tested Enter on "Page 2" in the live John 6 reader. The URL became `?page=2` and focus was correctly on "Current page 2", but that button's top was at y = 2978.8 in a 720 px window once the page had scrolled to its top. This confirmed the reported out-of-view focus, which needed a fix (task 041). The wider checks, build and smoke (29/29, 879 verses) remain worker evidence, not a repeated independent matrix |
| 041 | Focus in view after a keyboard page change (§2.38). Focus goes to the page line ("Page 2 of 3") at the start of the text, and the view starts at the chapter heading; Tab continues to the selected passage. Pointer page changes still show the page from its top. `Reader.razor`, `reader.js`, `app.css`. Checked before and after in real Chrome: en/uk/ru, light and dark, 360 and 1280 px, keyboard, history, pointer and no-steal; smoke 29/29 | **Accepted for the scoped keyboard pagination fix.** Review read the source and checked John 6 live: Enter on "Page 2" put focus on "Page 2 of 3" at y = 106.9–127.2 in a 720 px window, with a visible ring, and Tab reached verse 31 in view. The wider matrix, build, API and source checks remain worker evidence. The unrelated history and passage limits and the screen-reader limits stay explicit (§2.38) |
| 042 | Responsive and layout audit, the first part of 8f (§2.39). A report only, no application change: every route at 320/360/768/1280/1920 px and at 200% zoom, the open states, reduced motion, touch targets, §1 items 1, 2 and 9, and the M05 output screenshots (90) | **Delivered 2026-11-01. Accepted as a report-only audit** (review of task 042) |
| 043–051 | The fixes from task 042's audit, the localization audit and its cleanup: §2.40–§2.46 | Accepted, each within its stated scope. The exceptions are the interrupted 043 and 050, reconciled as blocked; their deliverables were reviewed through the recovery tasks 044 and 051 |
| 052 | The final acceptance reconciliation and the handoff draft, documentation only: [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md), [M05_HANDOFF](M05_HANDOFF.md) | **Accepted** as the final reconciliation report, with B1 open |
| 053 | B1: the dataset title marked as of unknown language (§2.47) | **Delivered 2026-11-05, pending final independent review** |

> *Dated note (2026-11-07):* row 053's "pending final independent review" is superseded. The final independent review of 2026-11-05 accepted task 053 (B1) and M05 as complete within the approved prototype scope ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)). The rows above are kept as the running record.

## 2. What the UI does now

> *Dated note (2026-11-07):* the route table below and §2.1–§2.47 record the UI as each task left it, and some rows keep the review state of their time. For example, `/demo/timeline` reads "implemented and desktop-reviewed"; the review of task 032 later accepted its clarity revision (§2.30), and its narrow-screen evidence is reviewed worker evidence (tasks 030 and 032) and the audit of every route in task 042 (§2.39), not an independent mobile run. The UI as built now is described in [frontend/README](../frontend/README.md), and M05's outcome is in [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md).

| Route | Content |
|---|---|
| Every page | The navigation panel: Home, Traditions (Buddhism, Christianity), Library, and Settings on phones. It is docked from 1280 px, a rail in the reader, and a temporary drawer below 1280 px (task 004, §2.5) |
| `/` | H1 "Religious traditions", one sentence about the platform, and **exactly two cards**, Buddhism and Christianity. The cards share the same size, structure, typography, theme colours and symbol style, and each is one link (stage 1). From 1280 px a right panel holds a short static note, *About ReligionTexts* (task 004, §2.5) |
| `/traditions/{buddhism,christianity}` | Breadcrumb, symbol and H1. The editorial draft introduction with its label and basis. **"Historical timeline"** with its no-dating-data state (task 009, §2.10). **"Texts in this collection"**, then one of four states (stage 2); each work now also has a **Read this work** entry (task 002, §2.3) above its version cards. The library sentence, and links to the library and to all traditions |
| `/traditions/{other}` | A localized not-found state. No API call is made and no text is shown |
| `/library` | Every readable text the catalogue returns, including works that no tradition page lists |
| `/read/...` | The John reader. Stage 3 fixes 3–5 and 7 (§4.1) changed its controls: accessible names, the current-page fill, "About this text" and the chapter select's keys. Task 002 adds the explanation of an automatic choice (`?auto=`, §2.3). Task 003 adds the text size control (§2.4). Task 005 adds passage selection and passage links (`?passage=`, §2.6). Task 006 adds the research panel with the selected passage's context: beside the text from 1280 px, a sheet below that (§2.7). Task 007 adds its Original text and Translations sections (§2.8), and task 008 its Witnesses and Parallels sections (§2.9). Task 012 adds the breadcrumb Home › Tradition › Work › Chapter (§2.13). Its text and data are unchanged |
| `/works/{workKey}/read` | Opens a work in the version chosen for the preferred language of texts (task 002, §2.3), then replaces itself with that version's `/read/...` URL. Shows an error or "no version" state instead when needed |
| `/settings` | Interface language, preferred language of texts, theme and reading text size (run 20261027-001 tasks 001–003, §2.2–§2.4). A *Demonstrations* section with the only links to the seven demonstrations below |
| `/demo/fragmentary-transcription` | The isolated fragmentary Greek transcription demonstration, labelled *Demonstration data* (task 011, accepted, §2.12). Not linked from any catalogue, tradition or reader page |
| `/demo/coptic-script` | The isolated Coptic script specimen, labelled *Demonstration data* (task 014, accepted, §2.15). Its Coptic text uses the self-hosted Noto Sans Coptic 2.004 (task 015, accepted, §2.16). Not linked from any catalogue, tradition or reader page |
| `/demo/classical-chinese` | The isolated Classical Chinese specimen (task 018, accepted, §2.18), in the self-hosted Noto Serif CJK TC 2.003 (task 019, accepted, §2.19). Labelled and isolated the same way |
| `/demo/hebrew` | The isolated pointed Hebrew RTL specimen (task 022, accepted, §2.21), in the self-hosted Noto Serif Hebrew 2.004 (task 023, accepted, §2.22). Labelled and isolated the same way |
| `/demo/gospel-parallel` | The isolated Parallels demonstration: one source-attested parallel (task 025, accepted, §2.24). Labelled and isolated the same way |
| `/demo/witness-attestation` | The isolated Witnesses demonstration: one witness of its own text, beside the fragmentary markings in a reader-style layout (task 027, accepted, §2.26). Labelled and isolated the same way |
| `/demo/timeline` | The isolated timeline demonstration: one dated papyrus (task 029, implemented and desktop-reviewed, §2.28). Labelled and isolated the same way |

**The four states of "Texts in this collection" (stage 2)** come from `GET /api/text-versions`, the catalogue, which is already rights-filtered:
- **Loading:** a skeleton with `aria-busy`.
- **Failure:** the error state, with Retry and technical details. A server error and an unreachable server are worded differently. A failure is **never** shown as "no texts".
- **Empty:** "No texts are available for reading in this collection." It appears when none of the page's mapped works is in the catalogue.
- **List:**
  - A count line ("1 work · 1 text version", with CLDR plurals).
  - Per work: an H3 with the API work title and the editorial-title marker when the title's origin is `Editorial`.
  - Per version: a card with the publication title as published (marked with its `lang`), the language badge, kind, the API's chapter and verse counts, source and published terms, and a **Read** link. The link is named "Read ⟨work⟩: ⟨publication⟩", so several versions can be told apart.

**Behaviour:**
- **No stale data.** One component instance serves all `/traditions/{key}` routes. A change of key cancels the pending request and clears the previous list, so one tradition's list never appears under another tradition or an unknown key. This was verified with a delayed response (§5).
- **Withdrawn texts disappear.** A withdrawn or unauthorized text disappears at the next load, because nothing is cached and no rows are synthesized from the mapping.
- **Shared card component.** `TextVersionCard` is the library card, extracted. The library shows the work title on each card; a tradition page shows it once as the group heading.

**Delegated implementation defaults [R].** These are not approved product decisions. OQ-23 stays open:
- Card order is alphabetical by localized name in the UI culture. That gives Buddhism, Christianity in en, uk and ru.
- The symbols are a plain Latin cross and an eight-spoked wheel: local SVG line drawings in one style, `currentColor` in the theme's Primary, and `aria-hidden`.

### 2.1 Temporary presentation mapping

`frontend/ReligionTexts.Web/Traditions/TraditionCatalog.cs` lists, for each tradition page, the API **work keys** it presents:

| Page | Work keys |
|---|---|
| `christianity` | `john` |
| `buddhism` | *(none)* |

- **It is not a domain classification.** It is maintained by hand and infers nothing from titles or text-version names. The backend knows nothing about it.
- **A tradition page shows only what both sources agree on:** the catalogue returned it *and* the mapping lists its work key.
- **Unlisted works are not classified.** A work missing from the mapping stays reachable in `/library` and is not shown on any tradition page.
- **Planned replacement:** tradition data from the API (M07, D-059 scope), once it is **separately approved**. Until then, each newly imported work needs a deliberate, reviewed entry here.

### 2.2 Settings: interface language and theme (run 20261027-001, task 001)

**Where it is:** `/settings`.
- At 600 px and wider, a gear icon link is the last item in the app bar (UI_UX_GUIDELINES §7, item 6).
- On phones, Settings is the third item of the navigation menu, after Home and Library. That keeps the app bar within 360 px. Since task 004 it is the last item of the navigation drawer, after Library (§2.5).
- When Settings is the current page, the link has `aria-current="page"`, a filled icon and the Primary bar. It does not rely on colour alone.

**One shared state.** The app bar and Settings use the same `Preferences` service, so a change in one shows at once in the other. Nothing else on the page changes.

| Setting | Behaviour |
|---|---|
| Interface language | A select listing English, Українська and Русский, each option marked with its own `lang`. Only Enter or a click chooses; arrow keys only move the highlight, because a choice reloads the page (WCAG 3.2.2). The reload stays on the same URL and **replaces** the history entry, so Back still leads to the previous page, for example the same reader chapter and page. After the reload, focus returns to the control that made the change: the select, or the app bar language button. The choice is stored in `rt.ui-culture`. The theme is not affected |
| Theme | Three radio options: *Light theme*, *Dark theme*, *Use system setting*. A choice applies at once and is stored in `rt.theme` (`light`, `dark` or `system`). With no stored choice, the system setting applies. A sentence under the options says whether the system setting is light or dark now |
| System setting | While it is selected, a change of the OS or browser light/dark setting applies at once, on every page. The page never shows the wrong theme on load, because `preferences.js` sets it before the app starts |
| App bar theme button | Switches to the opposite of the theme on screen and stores that as an explicit `light` or `dark`, which ends *Use system setting*. Settings says so next to the options. Choosing *Use system setting* again restores it |

**Unavailable or corrupt storage:**
- An unrecognized stored value (for example `rt.theme = purple`) counts as no choice: the browser language and the system setting apply, and the next choice overwrites the value.
- If the browser does not keep values (blocked site data, or a full storage), Settings shows a warning. The theme still applies for the current page session.
- The language select is then disabled. A language change needs a reload, and a reload would lose a choice that cannot be stored.
- An app bar language choice in that state does not reload the page. A localized notice (`role="alert"`) says the language could not be saved. It clears on the next navigation.

**Delegated defaults [R]:** the select (§19's sketch) rather than radio buttons for the language, the radio options for the theme, the gear icon, and the phone menu placement. None of these is an approved decision.

### 2.3 Preferred language of texts and opening a work (run 20261027-001, task 002)

Implements D-039 and D-040 with UI_UX_GUIDELINES §19–§20, using only the existing catalogue API (`GET /api/text-versions`, rights-filtered). No backend, API or data change.

**The setting.** Settings → Languages → *Preferred language of texts*, a select next to the interface language and independent of it:

| Aspect | Behaviour |
|---|---|
| Options | *Same as interface language (⟨interface language⟩)*, the default. Then English, Ukrainian and Russian, with localized names and their tags, for example "Ukrainian (uk)". Then every other language the catalogue returns, ordered by tag. The app has localized names only for en/uk/ru, so other languages are shown by their tag alone; no name is guessed. A tag with the same primary subtag as a listed language (for example `uk-UA`) is not listed again |
| Choosing | Applies at once, with no reload. Arrow keys only move the highlight; Enter or a click chooses. Stored in `rt.content-language` as `follow` or the tag (§18) |
| Independence (D-040) | Only this control writes the value. Changing the interface language, in Settings or in the app bar, never changes an explicit choice. *Same as interface language* follows each later interface language |
| An explicit choice without texts | Stays chosen and listed, also when the catalogue no longer returns that language, so it is never replaced silently. A note says truthfully that no text in that language is available and what opens instead. With English preferred, the note leaves out the English step |
| Catalogue loading or failure | Stated as such, with Retry, and never as "no texts". The options are then only the interface languages |
| Storage | An unrecognized stored value counts as *Same as interface language*. When the browser does not keep values, the Settings warning (now worded for all choices) appears, and the choice applies for the current session |

**Opening a work: `/works/{workKey}/read`**, a frontend route:
- **Choosing a version.** It loads the catalogue, takes the versions of that work, and chooses by D-039: preferred language, then English, then a deterministic fallback. It then replaces its own history entry with `/read/{version}/1?auto={preferred}`, so Back returns to the page the work was opened from.
- **Language matching** uses the primary subtag (`uk-UA` matches `uk`; `uk` never matches `ru`). Any version in that language counts, translation or edition (A-05).
- **Tie-breakers.** The API has no curator-designated default and no completeness, so of the §20 tie-breakers only the ordinal order of version keys applies. The fallback is the first version by (language tag, version key). Nothing missing from the API is assumed.
- **States.** A failed request shows the error state with Retry; a server error and an unreachable server are worded differently. A work with no version in the catalogue shows "No version of this work is available for reading" with a library link.
- **The entry point** is on the tradition pages. Each work group has a *Read this work* button. Its accessible name is "Read this work: ⟨work⟩", and it is described by a sentence that names the current preferred language and the rule. A link to Settings follows. Every version card with its explicit **Read** link stays; nothing is hidden by the UI or the preferred language. The library is unchanged and lists every version explicitly.

**The reading context in the URL is authoritative.** `/read/{version}/{chapter}?page=…` is never redirected or re-chosen. Since task 005 (§2.6) the reader may correct the address in place, but never the version: it adds a missing chapter (1), and it moves a linked passage to the page that holds it.
- A change of the preferred language of texts affects only works opened afterwards.
- A change of the interface language reloads the same URL. The version, chapter, page and source text stay.

**Explaining an automatic choice.** `auto={tag}` in a reader URL records that the version was chosen automatically, and for which preferred language.
- **It survives navigation and reload.** The reader keeps it on its chapter and page links. There is no storage and no backend.
- **The claim is confirmed first.** Before saying anything, the reader applies the rule again to the current catalogue. Only when the rule still gives this version for that language, and not as a preferred-language match, does it show a notice. The notice is an info alert (icon and text, `role="note"`) naming the preferred language and the actual one, with *Choose another version in the library*.
- **Otherwise, no claim.** That covers an explicit link, an invalid marker, a changed catalogue, a failed catalogue request and a preferred-language match. The language badge always shows the actual language.
- **With the real catalogue** (one version of John, the Russian Synodal translation):
  - UI en: "Opened automatically for your preferred language of texts: English (en). No version of this work in that language is available, so a version in another language is shown: Russian (ru)."
  - UI uk: the same, with the English step named.
  - UI ru, or an explicit Russian preference: no notice.

**Delegated defaults [R], not owner approvals:**
- the work-level route, the button and its wording;
- the `auto` marker;
- the library as the "choose another version" target, because the reader has no version picker yet;
- the option order;
- tag-only names for other languages;
- keeping a stale explicit choice;
- no dismiss control on the notice (§20 allows dismissing it for the session).

**Limitations:**
- **§20 step 1, an unavailable version named in the URL** ("show a notice, continue at 2"). A removed or restricted version's URL shows the not-found state with a library link and does not continue automatically. The API answers 404 without the work, and continuing would redirect an established reading context.
- **`auto` is provenance in the URL, not a protected record.** A hand-edited marker that the rule confirms is explained like an automatic choice. It never changes which text is shown.
- **Focus after opening the reader (pre-existing, not changed here).** After an explicit Read link and after the work entry alike, focus stays on the page body. The reader heading renders only after its data loads, so `FocusOnNavigate` finds no `h1`. Proposed fix, for the responsive-shell and accessibility step: focus the reader heading once its first load completes. **Fixed in task 004 (§2.5).**
- **`IsDemonstration` is not shown anywhere in the UI yet (pre-existing).** It matters for step 6.

### 2.4 Reading text size (run 20261027-001, task 003)

Implements RDR-13 and J-18 step 2 with the UI_UX_GUIDELINES §4 steps: **16 · 18 (default) · 20 · 22 · 24 · 28 px**.

| Aspect | Behaviour |
|---|---|
| Reader | Under the publication line: "Text size", an **A−** button, the current size (for example "20 px") and an **A+** button (§11's "A− A+"). Each press moves one step and applies at once: no navigation, no reload. The value is announced politely (`aria-live`). At 16 and 28 px the button at the bound stays focusable and is marked `aria-disabled`, so keyboard focus is not lost and a press does nothing. The buttons are 48 × 48 px |
| Settings | A new section, *Reading*, with a radio group *Reading text size* listing the six sizes, "18 px (default)" included. A choice applies at once, and arrow keys may choose, as for the theme, because nothing else changes. A help line says it changes only the text you read, that the same control is on the reading page, and that the sizes refer to the browser's standard text size. A sample sentence in the reading font shows the chosen size |
| One preference | Both controls use `Preferences.ReadingSize`, so they always agree. Stored in `rt.reader.font-size` as the number of px, for example `22`. `preferences.js` applies it in `<head>` before the first paint, as the CSS variable `--rt-reading-size` on `<html>` |
| What it changes | Only `.rt-reading`: the verses, and the sample in Settings. The line height stays 1.7 and the measure stays 70 ch, both relative to the text, so each line keeps about 70 characters. Verse spacing and verse numbers scale with it; numbers stay small UI text and never go under 12 px. The H1, headings, app bar, buttons, "About this text" and notices keep their sizes |
| What it never changes | The URL (version, chapter, page and the `auto` marker), the source text, the UI language, the preferred language of texts and the theme |
| Phones | The former phone-only rule (17 px below 600 px) is removed, so the chosen size applies at every width. That rule was a delegated default; the default is now 18 px everywhere, as §4 gives it |
| Browser text size and zoom | The steps are set in rem (18 px = 1.125rem), so a larger browser text size enlarges them too. Browser zoom is not restricted: the viewport meta has no `maximum-scale` or `user-scalable` |
| Storage | A missing, malformed or out-of-range value (`19`, `40`, `18px`, `20.0`, `abc` and so on) counts as no choice, so 18 px applies, and the next choice overwrites it. When the browser does not keep the value, the size still applies for the session. The reader then says it applies only until the page is reloaded, and Settings says so at the control and in its storage warning |

**Reusable for research excerpts.** `--rt-reading-size` in CSS and `Preferences.ReadingSize` in C# are the one source of the size. The research panel (step 4) was to use them for its excerpts; since task 006 its excerpt uses `--rt-reading-size` (§2.7).

**Delegated defaults [R], not owner approvals:**
- placing the control under the publication line;
- the A− A+ icons and the visible value;
- `aria-disabled` at the bounds;
- the radio group in a new *Reading* section of Settings;
- the sample sentence;
- rem units;
- removing the 17 px phone rule.

**Limitations:**
- **Browser text size was simulated.** The check sets a 20 px root size instead of 16 px; Chrome's own font-size setting was not changed.
- **Script-specific sizes** (§4: about 1.1–1.15× for pointed Hebrew, line height 1.8 for Devanagari) come with the script samples (step 6).
- **The reader-focus issue (§2.3) is unchanged:** focus stays on the page body after opening the reader. Fixed in task 004 (§2.5).

### 2.5 Responsive shell, home areas and focus after navigation (run 20261027-001, task 004)

Implements UI_UX_GUIDELINES §7, §8 and §14 and UX-05, and fixes the reader-focus defect (§2.3).

| Width | Navigation |
|---|---|
| 1280 px and wider | **Docked** at the left under the app bar, 272 px wide. In the reader, and in the work entry that opens it, it is a **104 px rail** by default, with each icon above its full label. A toggle at the top of the rail widens it to 272 px and back. Its name is *Expand navigation* or *Collapse navigation*, with `aria-expanded`. The choice holds in the reader for the visit and is not stored. Other pages have no toggle |
| Below 1280 px | A **temporary drawer** under the app bar, 272 px wide, over a backdrop. It is opened by the menu button at the start of the app bar (*Navigation menu*, with `aria-expanded` and `aria-controls`). When closed it is hidden (`visibility: hidden`), so its links are neither in the tab order nor in the accessibility tree. Below 600 px it also lists Settings |

**Destinations.** Only implemented ones (D-038), with culture-neutral URLs:
- Home;
- Traditions: Buddhism and Christianity, ordered alphabetically by localized name, like the cards;
- Library;
- Settings, in the drawer only below 600 px.

There is no Search or Sources entry.

**Current item.** It is marked by `aria-current` (`page`, or `true` for Library while reading), a 4 px Primary bar, a bold weight and the Primary colour, not colour alone.

**App bar.** It keeps the wordmark, the language menu, the theme toggle and Settings (from 600 px). Its former Home and Library links and the phone navigation menu are gone, so no control is shown twice.

**The drawer, by keyboard and mouse:**
- Opening it, by a click or with Enter or Space, moves focus to its first link.
- Escape in the drawer or on the menu button closes it. So do a click on the backdrop and a second click on the button. Focus returns to the menu button.
- Tab past the last link, or Shift+Tab before the first, leaves the drawer and closes it, so there is no trap.
- Choosing a destination closes it, and the new page's heading gets focus. Choosing the current page focuses its heading instead of the now hidden link.
- Widening the window to 1280 px while it is open docks the navigation and clears the open state.

**Home (UX-05, §8).** From 1280 px there are three areas:
- the navigation, 272 px;
- the wide centre, with the H1, the introduction and the two equal cards;
- a right panel of the same 272 px.

Below 1280 px the panel follows the cards, and on phones the cards stack. The panel is a complementary landmark headed *About ReligionTexts*. Its three sentences state the product's purpose (PRODUCT_VISION §1, D-058), its neutrality (INT-01) and its provenance (INT-02). They make no claim about any tradition or text, and the panel has no controls, links or quotations. **The wording is a delegated draft, not owner-approved copy.**

**Focus after navigation.** `Components/HeadingFocus.razor` replaces `FocusOnNavigate`:
- **When it reacts.** On the same changes as before: another page or other route values. A query change such as `?page=` is not one, so paging keeps focus on its control, as before.
- **What it does.** `js/shell.js` focuses `main h1` at once when it exists. Otherwise it waits for the heading, up to 15 s, and focuses it only if focus has not moved since the navigation. Focus counts as not moved while it is still on the element that had it, on the body, or on an element that was removed or hidden.
- **When the wait ends.** A new navigation or the component's disposal cancels it.
- **Not navigations.** The text size, the theme, *About this text* and other re-renders move nothing.
- **Language reload.** The focus restore after a language reload (§2.2) still wins, on the reader too.

**Why not MudDrawer.** These points come from reading MudBlazor 9.11's stylesheet and script, not from a running test:
- Its stylesheet only moves a closed temporary drawer off-screen (`left: -width`), with no `visibility` or `inert`, so its links would stay in the tab order.
- It neither moves focus into the drawer nor handles Escape.
- Its mini variant keeps a rail below its breakpoint, which is not wanted on phones.
- Switching variants needs the viewport width in C#, which is unknown at the first render.

The shell therefore switches at 1280 px in CSS. It still uses MudBlazor's layout, app bar, main content, icon buttons, icons and theme variables (drawer background, overlay, z-index).

**Delegated defaults [R], not owner approvals:**
- **A temporary drawer at 600–1279 px.** The task allows a rail or a drawer; §14 lists a rail for 960–1279 px.
- **Widths:** 272 and 104 px.
- **Rail labels:** a visible label under each icon.
- **Rail state:** kept for the visit, not stored.
- **Settings in the drawer:** on phones only.
- **The *About ReligionTexts* wording.**
- **Library as the current section while reading:** `aria-current="true"`, as before.
- **Drawer closing:** at once, with no slide-out, so its links leave the tab order immediately.

**Limitations:**
- **Verification.** Headless Chrome only; no screen reader and no automated rule scan (axe-core is not installed).
- **Slow loading** was produced with Chrome's network emulation: 1.5 s of added latency on the real responses.
- **Breadcrumbs are unchanged.** Only tradition pages have one (Home › tradition). A reader breadcrumb (RDR-06, Should) would read Tradition › Work › Division. It would have no Collection level, because no collection metadata exists and none may be invented. It is not built. *(Task 012 builds it, §2.13.)*
- **App bar border.** Its 1 px bottom border overlaps the first pixel of the navigation, as it does for MudBlazor's main content.

### 2.6 Passage selection and passage links (run 20261027-001, task 005)

Implements the selection and URL parts of UI_UX_GUIDELINES §11 and of RDR-03, RDR-04, RDR-05 and RDR-18, as the foundation for the research panel. This task did not build the panel: RDR-03 and RDR-04 also need the panel to show the selection and follow it, which task 006 adds (§2.7).

**Selecting:**
- **How it looks.** The selected passage has:
  - the highlight tint;
  - a 3 px highlight-strong marker on its leading edge (`border-inline-start`, so it moves to the right in right-to-left text);
  - `aria-current="true"`.

  The tokens are `--rt-highlight-tint`, `--rt-highlight-strong`, `--rt-selected-hover` and `--rt-passage-hover`, in `app.css`, for light and dark (§2.2, §3.1).
- **Focus.** Keyboard focus adds the accent focus ring, so focus and selection always look different. A mouse click selects without a ring.
- **Mouse and touch.** A click or tap selects.
- **Keyboard,** while a passage has focus:
  - ArrowDown and ArrowUp move focus and the selection to the next or previous passage of the page;
  - Home and End move them to the first or last passage of the page;
  - Enter and Space select the focused passage;
  - at the first or last passage an arrow key does not change the selection (the page scrolls as usual), and selection never changes the page;
  - keys with Alt, Ctrl, Meta or Shift are left to the browser.
- **One Tab stop.** Only the selected passage is in the Tab order (roving tabindex).
- **Still text.** Passages stay paragraphs of the source text, with no button, option or listbox role, so screen readers read them as text. The text's `lang` and `dir` are unchanged.
- **Copying.** The text and its whitespace are unchanged, and the verse numbers stay unselectable, as before. A drag selects text as before, and a selection change does not clear it.
- **Default.** With no passage in the URL, the first passage of the page is selected (RDR-03), also after a page or chapter change.

**URL.** The form is `/read/{version}/{chapter}?page={n}&auto={tag}&passage={segment key}`, for example `/read/synodal-john/6?page=3&passage=John.6.65`:
- **The value.** `passage` is the segment key from the API (`SegmentDto.Key`), the version's stable segment identifier (DOMAIN_MODEL §6.11). The link is version-specific: it names a passage of that version, in that chapter.
- **History.** A selection replaces the history entry. A page or chapter change adds one, without a passage, so the new page selects its first passage.
- **Restoring.** Reload, Back and Forward restore the page and the selection. They scroll the selected passage into view without taking focus; the heading keeps it (§2.5).
- **Kept.** `auto` and the fallback notice stay, and so do the theme, the language and the text size. A language change reloads the same URL, passage included.
- **Chapter.** A reader URL without a chapter is replaced, in place, by the same URL with chapter 1, so every passage link names its chapter.

**A linked passage on another page.** The passage may not be on the page the URL names: the page may be missing, wrong or impossible. The reader then looks for it in that chapter only:
- It reads the chapter in the API's largest pages (100 segments): at most ⌈segments / 100⌉ requests, one for every chapter of John.
- It replaces the URL with the page that holds the passage. That page is computed from the division's first sequence number and the segment's sequence number.
- The page is shown only once its passage is known.
- No other chapter is read, nothing reads the whole text, and no backend change was needed.

**Invalid links.** A passage that is not in the chapter is not selected. That covers a verse past the chapter's end, another chapter, the wrong case, markup or any other value:
- A notice quotes it as given, cut to 64 characters, and says it is not in this chapter.
- The URL drops it, so the URL names only what is selected. The first passage keeps the default selection.
- Choosing a passage removes the notice.
- With an impossible page as well, the page-not-found state shows with the notice, and nothing is selected.
- An unknown chapter or version shows its own not-found state.
- An empty `passage=` counts as no passage.
- A failed lookup shows the error state with Retry, not a "not found" claim.

**Ready for the panel.** `Reader.SelectedPassage`, the selected segment of the page, is the single selection state. Task 006's panel reads it (§2.7).

**Delegated defaults [R], not owner approvals:**
- **The parameter:** the name `passage`, with the segment key as its value.
- **The selected state:** `aria-current="true"` with no widget role, rather than a listbox, so the text stays readable as text.
- **The keys:**
  - only ArrowUp and ArrowDown, not Left and Right;
  - no wrap-around, and no page change at either end;
  - Home and End within the page.
- **The default selection** writes nothing to the URL; only a selection by the user adds `passage`.
- **Conflicting links:** a linked passage wins over the page number, and a URL without a chapter becomes chapter 1.
- **Invalid links:** an invalid passage is dropped from the URL, with the notice.
- **Hover backgrounds:** Primary at 4 % (light) or 6 % (dark), and `selected-hover` for the selected passage.
- **Scrolling:** on load, the selected passage is scrolled to the centre.

**Limitations:**
- **Research panel not built** in this task. Task 006 (§2.7) adds the panel that shows and follows the selection.
- **No version-independent links.** Work-locus links (J-16 step 3, RDR-05 acceptance 2) need work loci and cross-version alignment (M09). The work entry `/works/{work}/read` ignores a `passage` parameter.
- **No ranges.** A passage of several segments cannot be selected; one segment is one passage.
- **No version selector** in the reader (RDR-18, "open the version selector"): John has one version here.
- **One chapter searched.** A passage of another chapter is reported as not in the linked chapter; the reader does not search other chapters.
- **Verification:** headless Chrome only; no screen reader and no axe scan.
- **Source text, not changed.** John 6:16 ends "…сошли к мор" in the stored text. The source package (`russyn_usfx.xml`, eBible) has the same text, so it is shown exactly as given.

### 2.7 Research-panel container and the selected passage's context (run 20261027-001, task 006)

Implements the container of UI_UX_GUIDELINES §11 and §14 (RDR-01, RDR-22), its accessibility (§15), and the panel half of RDR-03 and RDR-04. **This is the panel's foundation only.** It holds no sections: Original, Translations, Witnesses, Parallels, fragmentary markings, a timeline or demonstration data are later tasks (§6.2, 4c). There is no AI or search tab, and no control that does nothing.

**One source of selection.** The panel reads `Reader.SelectedPassage` (§2.6), nothing else. It has no state of its own, so it changes with the selection in the same render: by click, tap, keyboard, page, chapter, direct link, Back or Forward. Nothing reloads, and focus stays where the user put it.

**What it shows** (`Components/ResearchPanel.razor`):
- the heading *Research*;
- the reference, from the API's chapter and verse labels: *Chapter 6, verse 40*;
- the version: its publication title (in its own `lang`), the language badge and its kind, as in the reader's header;
- the passage key, the value of `?passage=`;
- *Selected text*: the passage exactly as stored and shown, in its `lang` and `dir`, in the reading font at the reading size (`--rt-reading-size`), with `white-space: pre-wrap` so whitespace is kept. It is marked with the selection's tint and marker;
- one line saying that the panel shows only the selected passage of this version for now. It does not suggest that any textual analysis exists.

**States.** The panel never shows the previous passage as the current one:
- **Loading:** while a page loads nothing is selected, so the panel says it is loading the passage, with a skeleton;
- **Error:** the page could not be loaded, so no passage is selected; the reader's Retry stays in the text column;
- **None:** no passage is selected (an empty chapter, or a page or chapter that does not exist).

The reference and the landmark's name are cleared in these states.

**Layout** (§14):
- **From 1280 px:** the text column and the panel side by side, about 60/40 (`3fr` and `minmax(340px, 2fr)`). The header (title, text size, notices) and *About this text* keep the full width above both. The panel sticks below the app bar while the text scrolls, and scrolls on its own when it is taller than the window. With the navigation expanded to 272 px it stays at least 340 px wide and the text column stays the wider one.
- **600–1279 px (tablets):** the text takes the full width. A bar at the bottom of the window names the selected passage and opens the panel as a sheet from the right (at most 28 rem, and never the full width).
- **Below 600 px (phones):** the same bar, *⟨reference⟩ · Research ›*, opens a full-screen sheet.
- The bar's button is at least 48 px high. While the bar is shown, `scroll-padding-bottom` keeps focused passages above it.
- Nothing overflows at 320 or 360 px, also at 28 px.

**Accessibility** (§15):
- **From 1280 px:** an `aside` (a complementary landmark) named *Research panel: Chapter 6, verse 40*. It is not modal and never takes or holds focus. It is one Tab stop after the reader's controls, with the accent ring, so it can be reached and scrolled by keyboard, and the next Tab leaves it. A visually hidden polite status line announces *Research panel: ⟨reference⟩* when the selection changes. Below 1280 px the panel is not displayed, so the line announces nothing.
- **Below 1280 px:** a native `<dialog>` opened with `showModal()`, named like the panel. The button that opens it has `aria-haspopup="dialog"`, `aria-expanded` and `aria-controls`:
  - the browser makes the rest of the page inert and keeps it out of the accessibility tree; the page behind does not scroll;
  - focus moves to the sheet's heading; Tab and Shift+Tab stay in the sheet;
  - its *Close research panel* button (48 px), Escape or a click on the backdrop close it, and focus returns to the bar's button.
- **Never opened by itself.** Selecting a passage only updates the bar.
- **Breakpoint changes:**
  - widening to 1280 px with the sheet open closes it and moves focus to the panel beside the text;
  - narrowing below 1280 px with focus in the panel moves focus to the bar's button.
- **History.** Back or Forward within the reader with the sheet open updates it to the restored passage. Leaving the reader removes it and its listeners.

**Rights.** The panel shows the segment the reader already shows on this private page (PrivateReading, LocalStorage only). Nothing more is requested, stored, exported or offered for copying.

**Code:**
- `Components/ResearchPanel.razor` holds the content and the states.
- `Pages/Reader.razor` places it twice, in the `aside` and in the sheet, with distinct ids, and adds the bar.
- `js/reader.js` (`watchResearch`, `openResearch`, `closeResearch`) adds the backdrop close, the Tab wrap, the 1280 px listener and the focus return.
- `app.css` holds the grid, the panel, the bar and the sheet, with the existing theme tokens.
- `ReaderText` has 14 new strings in en/uk/ru (`Research.*`).

**Delegated defaults [R], not owner approvals:**
- **Labels:** the wording, and *Chapter {0}, verse {1}* as the reference. It names chapter and verse because both versions' labels come from the API; a version-neutral form waits for work loci (M09).
- **The context list:** reference, version and passage key. The passage key is shown because it is what a passage link names.
- **The split:** `3fr`/`2fr` with a 340 px minimum, rather than a fixed 40 %.
- **The sheet:** 28 rem wide on tablets; a native `<dialog>` rather than MudBlazor's drawer, for its built-in modality.
- **Focus:** on opening, focus goes to the heading, not the Close button.
- **The desktop panel** is one Tab stop, so it can be scrolled by keyboard.
- **Scope:** no resizing (RDR-20 is a future requirement), and no tabs on phones until there are sections to switch between (§14).

**Limitations:**
- **No sections yet.** RDR-01's sections, §12.7–§12.9 and Acceptance 6b remain (4c). Task 007 adds Original text and Translations (§2.8), task 008 Witnesses and Parallels with their no-data states (§2.9); fragmentary markings remain.
- **One version.** John has one version here, so the panel cannot show translations or the original. Task 007 states this in the sections (§2.8).
- **Live region:** checked only for its content, with no screen reader.
- **Verification:** headless Chrome only; no screen reader, no axe scan and no other browser. The dark-theme backdrop is subtle; the sheet is set apart by its border.

### 2.8 Research panel: Original text and Translations (run 20261027-001, task 007)

Implements UI_UX_GUIDELINES §12.1 and §12.2 inside the panel of §2.7, with the §16 states *unavailable original*, *unavailable translation* and *not aligned* (UX-12), for RDR-01. **Only these two sections.** Witnesses, Parallels, fragmentary markings, a timeline, script samples and demonstration data are later tasks (§6.2, 4c); task 008 adds Witnesses and Parallels (§2.9). There is no AI or search section.

**What the data allows.** The panel claims only what the API can support:
- **No alignment exists.** The backend has no alignment of passages between versions (alignment is M09 work), and the API serves none. So no passage of another version is ever shown as aligned. Nothing is inferred from verse numbers, chapter numbers or segment keys.
- **No original language is recorded.** The catalogue gives a version's kind (`Edition` or `Translation`) and language, but not which language is the work's original. So no version is ever labelled as the original, and an `Edition` is not presented as one.
- **The real catalogue** has one version of John: `synodal-john`, the Russian Synodal translation (kind `Translation`).

**Original text** (§12.1). Its button reads *Original text · Not available in this copy*. The content:
- "No original-language text aligned with this passage is available in this local copy."
- "This local copy has no alignment of passages between versions. This describes only what this copy holds: it does not mean that no original-language text exists or that none has survived." This follows D-063: absence is not removal.
- When the shown version's kind is `Translation`: "The version shown is a translation, not an original-language text. Language of the translation: Russian (ru)." So the current translation is never relabelled as the original.

The state is the same for every passage, because no alignment exists for any of them.

**Translations** (§12.2, §16). The section uses the rights-filtered catalogue, `GET /api/text-versions`. It is an existing read-only endpoint whose documented purpose is listing the readable versions, and it is the one the reader already uses to confirm an automatic choice (§2.3). The section takes the other versions of the same work (same `workKey`, another key):
- **Loading.** The button says *Checking…*, the content has `aria-busy` and a sentence saying which versions are being checked. The text and the selection stay usable meanwhile (§11).
- **Failed.** *Could not be checked*. One sentence says why: the server returned an error, or the server could not be reached. A **Check again** button requests only the catalogue again and moves focus to the section's button, because it disappears while the request runs. A failure is never shown as "no other version".
- **No other version** (the real John). *Not available in this copy*: "This local copy has no other version of this work, so this passage cannot be shown in another translation. This describes only what this copy holds, not whether other translations exist."
- **Other versions exist** (seen only with TEST RESPONSE mocks):
  - *Not aligned*, with "This local copy has ⟨n⟩ other versions of this work, but passages are not aligned between versions here, so this passage cannot be shown in them", with CLDR plurals.
  - A list named *Other versions of this work in this local copy*, in the §12.2 order: the preferred language of texts first, then English, then the rest by (language tag, version key).
  - Each entry shows its publication title in its own `lang`, its language badge and its kind, and a real link, **Read from the beginning**, to chapter 1 of that version. The link is named "Read from the beginning: ⟨title⟩".
  - There is no passage-level *Read in this version*, no *Compare* and no *Show all*. Without an alignment, no passage of the other version can be named.

**Requests.** The catalogue is requested once per version and shared:
- by the Translations section;
- by the automatic-choice check (§2.3), which now awaits the same request instead of making its own.

A selection, page change or chapter change requests nothing new. The reader's own Retry (a failed page) and the section's *Check again* request it again. No new endpoint, no backend change, and no text of another version is requested.

**Disclosure controls** (§11: stacked and collapsible):
- **Markup.** Each section is an H3 holding a native `<button type="button">` with `aria-expanded` and `aria-controls`. The content is a `div` with `hidden` while closed.
- **Name.** The button names the section and its state, for example "Original text, Not available in this copy", so a closed section still says what it holds. The name is set by a localized format, `Research.SectionButton` ("⟨section⟩, ⟨state⟩"), so it matches the visible text.
- **Icon.** It turns with `aria-expanded`, so the state is not shown by colour.
- **Keys.** Enter and Space toggle; focus stays on the button.
- **Size.** The button is at least 48 px high and the full width of the panel. It has the 3 px accent focus ring and the passage hover tint.
- **Both open by default.**
- **One state.** The reader holds it, so the side panel and the sheet always agree. It is kept for the visit across passages, pages, chapters, Back and Forward, and through breakpoint changes. It is not stored (see the delegated defaults).
- **Tab order.**
  - From 1280 px: the panel (one Tab stop, §2.7), then *Original text*, then *Translations*, then any link or button in an open section, then out of the panel.
  - In the sheet: Close, *Original text*, *Translations*, then back to Close.
  - Task 008 adds *Witnesses* and *Parallels* after *Translations* in both orders (§2.9).

**Unchanged from §2.7.**
- **Context.** The selected passage's reference, version, key and exact excerpt.
- **States.** The panel's loading, error and no-passage states show no sections, so no section ever describes a previous passage.
- **Rights.** The excerpt remains the only passage text in the panel. Nothing is exported.
- **Behaviour.** The sticky panel, the sheets, focus handling, the bar and `scroll-padding`.

**Reading size.** The section texts are UI text and keep their size; only the excerpt follows `--rt-reading-size`. At 28 px and 320 px the sheet does not overflow.

**Code:**
- `Components/ResearchPanel.razor` holds the two sections and their states.
- `Pages/Reader.razor`:
  - the shared catalogue request (`CatalogueAsync`) and the other versions;
  - the section state (`_originalOpen`, `_translationsOpen`; one set of closed sections since task 008, §2.9) and the retry.
- `Services/VersionSelection.cs` has `OrderForPreference`, the §12.2 order.
- `app.css` has the section styles, with the existing theme tokens only.
- `ReaderText` has 21 new strings in en and 22 in uk and ru (three plural forms instead of two), and the reworded `Research.Scope`.

**Delegated defaults [R], not owner approvals:**
- **Wording.** All the new strings, including the terms *aligned* / *зіставлений* / *сопоставленный*, *original-language text* / *текст мовою оригіналу* / *текст на языке оригинала*, and *local copy*. They are added to the terminology review list (L10N-15, OQ-39).
- **Controls.** Disclosure buttons rather than tabs, also on phones. §14 sketches phone tabs (Original · Translations · Similar · AI); with two short sections and nothing else implemented, tabs would mostly switch between two notices. Kept in task 008 with four sections (§2.9).
- **Open state.** Both sections are open by default, and the state is kept for the visit, not stored. §11 recommends remembering it locally [R]. Storing it would need a new preference key, its storage-failure handling and the (rare) case of a corrupt value. This is left for a later task if wanted.
- **Status in the button.** The status is shown in the button instead of the count in §11's sketch (*Translations (n)*): with no alignment, a count of aligned translations would always be 0, and "(0)" could read as "none exist".
- **Other versions.**
  - Listed with their kind, including editions.
  - Linked to their beginning, with no passage.
  - Listed in full, with no *Show all*, because the catalogue is small.
- **The translation note** in Original text, shown only for `Translation` versions.
- **The Retry focus move** to the section button.

**Limitations:**
- **Real data.** John has one version, so only the *not available* states are seen with real data. The *not aligned* list, its order, the plurals, the slow, failed and unreachable catalogue were checked only with browser-only TEST RESPONSE mocks (§5), never with stored data. The review of task 007 keeps this limitation: the mocked multi-version scenarios are not independent evidence of how real data behaves.
- **Earliest attested language** (CLP-09, §12.1) and *original lost* (§16) are not shown: no such data exists in the API.
- **`IsDemonstration` is still not shown** (pre-existing, §2.3). A demonstration version in the catalogue would be listed like any other; step 6 addresses labelling.
- **Verification:** headless Chrome only; no screen reader, no axe scan and no other browser.

### 2.9 Research panel: Witnesses and Parallels (run 20261027-001, task 008)

Implements the no-data states of UI_UX_GUIDELINES §12.7 and §12.8 (§16 *no witness data*, *no parallels recorded*) inside the panel of §2.7, after the sections of §2.8. This covers RDR-23 acceptance 2 (an explicit state for a passage with no witness data) and the RDR-25 section. **Only these two sections, and only their no-data state.** What is still to come:
- **Populated sections.** Listing witnesses (siglum, dating, attestation status, reading, transcription link) or source-attested parallels (work, reference, language, tradition, source) needs data this copy does not hold.
- **Other tasks:** fragmentary transcription markings (§12.9, RDR-24), the timeline, fonts, script samples and isolated demonstrations (§6.2).

There is no AI or *Similar passages* section.

**What the data allows.**
- **No such data or endpoint.** The backend holds no witness, transcription, attestation or source-attested relationship data, and no endpoint serves any. The domain has no *transcription* kind yet: `TextVersionKind.cs` and `PublicationKind.cs` note that it comes with its witness rule. The version details from the API carry no such field (checked in §5).
- **Same state everywhere.** The two sections make no request and show the same state for every passage. Their wording says what this copy holds; it does not claim that anything was looked up.

**Witnesses** (§12.7, §16 *No witness data*). Its button reads *Witnesses · Not available in this copy*. The content:
- "This local copy holds no data on manuscript witnesses or on how passages are attested in them, so no witness can be shown for this passage."
- "This describes only this copy. It does not mean that no manuscript attests this passage, and it says nothing about whether the passage is present, absent, damaged or outside a manuscript's coverage."

Missing app data is never shown as:
- an attestation status (TXH-02 acceptance 3);
- a lacuna, damage or a coverage limit (§12.9);
- "unattested" (§16).

No witness, siglum, date, status chip, reading or link appears, and there is no *Show witnesses not covering this passage*, *Open transcription*, *Witness details* or *External archive*. The wording follows TXH-03: no "removed", "added", "original" or "corrupted".

**Parallels** (§12.8, §16 *No parallels recorded*). Its button reads *Parallels · Not available in this copy*:
- "This local copy holds no data on parallels attested by a cited source, so no parallel can be shown for this passage."
- "This describes only this copy. It does not mean that this passage has no parallels."

No parallel, source or relationship is shown or inferred, and there is no *Open parallel* or *Compare*. The section carries no AI label and no similarity content (RDR-25 acceptance 2 and 3): AI candidates belong under *Similar passages* (M11).

**Controls and state.** As in §2.8, now from one shared component, `ResearchSection`:
- **Markup and name.** The H3 holds a native button with `aria-expanded` and `aria-controls`, named "⟨section⟩, ⟨state⟩".
- **Look and keys.** The icon turns with the state; Enter and Space toggle; the button is at least 48 px high, with the accent ring.
- **All four sections are open by default.** The reader holds one set of closed sections, shared by the side panel and the sheet. It is kept for the visit and not stored.
- **Tab order.**
  - From 1280 px: the panel, *Original text*, *Translations* (and any link or button in it), *Witnesses*, *Parallels*, then out of the panel.
  - In the sheet: Close, *Original text*, *Translations*, *Witnesses*, *Parallels*, then back to Close.

**Unchanged.**
- **Panel content.** The context and exact excerpt, the Original text and Translations content and states (§2.8), and the requests: nothing new.
- **States.** The panel's loading, error and no-passage states still show no sections, so no section describes a previous passage.
- **Rights and reading size.** Rights are unchanged. The section texts keep their UI size at every reading size.

**Code:**
- `Components/ResearchSection.razor` (new): one collapsible section. The panel uses it for all four sections, so Original text and Translations keep the same markup, names and ids.
- `Components/ResearchPanel.razor`:
  - the Witnesses and Parallels sections;
  - `Section` gains `Witnesses` and `Parallels`;
  - `ClosedSections` replaces `OriginalOpen` and `TranslationsOpen`;
  - *Check again* moves focus to the Translations button through the component.
- `Pages/Reader.razor`: `_closedSections` replaces the two booleans.
- `ReaderText`: six new strings in each of en, uk and ru, and `Research.Scope` reworded to "The sections below say what else this local copy holds for this passage." No CSS change.

**Delegated defaults [R], not owner approvals:**
- **Wording.** All the new strings, including the terms added to the terminology review list (L10N-15, OQ-39):
  - *witness* (свідок тексту / свидетель текста);
  - *attested* (засвідчений / засвидетельствованный);
  - *parallel attested by a cited source* (паралель, підтверджена вказаним джерелом / параллель, подтверждённая указанным источником).
- **State text.** The same *Not available in this copy* as in §2.8, instead of §16's examples ("No manuscript witness data is available for this passage", "No parallels are recorded for this passage"). That way the state names this copy, not the world.
- **Controls.** Disclosure buttons, not the phone tabs of the §14 sketch.
- **Open state.** All sections open by default; the state is not stored, as in §2.8.

**Limitations:**
- **No populated sections.** No witness or parallel data exists here, so only the no-data state is implemented and seen. Not built:
  - the §12.7 layout: a list sorted by dating, attestation chips, readings, and the actions;
  - the §12.8 layout: items with their source, *Open parallel* and *Compare*.

  These need real imported data (LIB-11, LIB-17, TXH-01–TXH-05: later milestones) or M05's isolated, labelled demonstrations (step 6). **M05 Acceptance 6b is therefore still partial.**
- **Fragmentary markings** (§12.9, RDR-24) are a separate task (4c-3).
- **Verification:** headless Chrome only; no screen reader, no axe scan and no other browser.

### 2.10 Tradition timeline area: no dating data (run 20261027-001, task 009)

Implements the timeline area of the tradition page (UI_UX_GUIDELINES §9; UX-07), in its no-data case. **Only this state.** A populated timeline (§10, TL-01–TL-08) is a later reviewed task (§6.2, 5b).

**What the data allows.**
- **No dating data anywhere.** No API returns any dating data:
  - the catalogue and the version details have no date, era, composition or dating field (asserted as a precondition in §5);
  - the database schema (`InitialSlice`) has no dating table;
  - the backend has no dating type.
- **So nothing is drawn.** No work can be placed on a timeline. Nothing is guessed or taken from outside sources, and no dataset was added.

**The area.** Both tradition pages show it between the introduction and *Texts in this collection*:
- **Heading.** An H2, *Historical timeline* (uk *Історична хронологія*, ru *Историческая хронология*), in a `section` labelled by it.
- **The state.** The no-data state in the shared `StatePanel` (§16), with:
  - "No timeline can be shown: this local copy holds no dating data for the works of this collection."
  - "This describes only this copy. It does not mean that the works of this tradition cannot be dated, or that historical evidence about them is lacking."
- **The undated note** (TL-01: undated works are listed separately, never placed arbitrarily). It is shown only once the catalogue has loaded and the collection has works here, as on Christianity: "The texts listed below have no dating data in this copy, so none of them is placed on a timeline." Buddhism has no work in this copy, so it shows no such note. While the works load or after a failure there is no note either, so nothing is said about works not yet listed.
- **Nothing else.**
  - No axis, era labels, marks, legend, list or table.
  - No date, range, attribution or event.
  - No zoom, filter, layer or *Timeline | List* toggle, and no link.
  - The area adds no Tab stop and no request.

**Unchanged.** The editorial introductions keep their draft label and basis. The works list keeps its four states, the *Read this work* entry, the version cards and their Read links, so the John reader stays one Tab away from the heading. Buddhism keeps its truthful empty state. A change of key still cancels and clears, and the undated note never carries over from Christianity to Buddhism.

**Code:**
- `Pages/Tradition.razor`: the timeline section.
- `Components/StatePanel.razor`: an optional `Detail` line under the message of an empty or not-found state.
- `app.css`: `.rt-state-detail`, aligned with the message, using existing tokens only.
- `TraditionText`: four new strings in each of en, uk and ru.

**Delegated defaults [R], not owner approvals:**
- **Wording.** All new strings. The title follows §9 (*Historical timeline*) and the §17 glossary (*Хронологія / Хронология*). New terms for the terminology list: *historical timeline*, *dating data* (дані про датування / данные о датировке).
- **The empty-state icon.** The generic one of `StatePanel`.
- **Which works the undated note covers.** It refers to the works list below rather than repeating the titles.

**What this fulfils, and what remains:**
- **Fulfilled for the current data.**
  - UX-07's timeline area exists, with an explicit no-data state (§16).
  - TL-01 for a collection with no dating hypothesis: no work is placed, and the listed works are said to be undated in this copy.
  - TL-06 does not apply, since there is no entry.
- **Remaining (5b).**
  - TL-01 with dated works.
  - TL-02 axis and era labels; TL-03 ranges and approximate dates; TL-04 event types and legend; TL-05 disputed chronology.
  - TL-06 navigation from entries; TL-07 list view (the phone default, §14); TL-08 scaling.
  - L10N-10 historical dates.

  These need sourced dating hypotheses with provenance (D-065; data in M07/M09), or an isolated, clearly labelled M05 demonstration that invents no dates or chronology.

**Limitations:**
- **Verification:** headless Chrome only; no screen reader, no axe scan and no other browser.

### 2.11 Fragmentary-transcription demonstration: source-verified sample (run 20261027-001, task 010)

**A preparatory research step only**, accepted by review as preparation (2026-10-29). It changes no code, and it fulfils **no** UI acceptance by itself. The demonstration it prepared is §2.12 (task 011, accepted).

**Delivered:** [demo-samples/fragmentary-greek/MANIFEST.md](demo-samples/fragmentary-greek/MANIFEST.md), with the unmodified source record and its SHA-256 in `source/`.

**The sample: P.Cair. Zen. 3 59450.**
- **Source:** the Duke Databank of Documentary Papyri (DDbDP), record `p.cair.zen.3.59450` (TM 1089, HGV 1089), from `papyri/idp.data` at commit `d9387868…`, retrieved 2026-10-29.
- **What it is:** six lines of polytonic Greek, which HGV describes as "Fragment of letter from Iason to Zenon".
- **Licence:** CC BY 3.0. It is stated in the record itself, on its papyri.info page and in the repository README, and is quoted verbatim in the manifest. The manifest also gives a research rights assessment and the attribution to show.

**Markings it holds, as encoded by the source:**
- lost characters with a known count;
- one illegible character;
- lost lines of unknown number;
- text supplied by the editor;
- uncertain letters;
- a scribal correction where both texts are read, with an addition above the line and an erasure;
- two regularized spellings;
- words divided across lines.

Each meaning is quoted from the EpiDoc Guidelines 9.8.

**The manifest also gives:**
- a proposed rendering and an English text alternative for every marking [R];
- the plan for keeping the demonstration apart from the real John and the catalogue: its own screen, a demonstration provider, and no alignment, witness, parallel, date or translation.

**Not covered by this sample**, and not manufactured:
- **Corrector's siglum.** The record names no hand.
- **Other kinds of marking:** uncertain restorations, omitted text supplied, abbreviations, and lacunae of unknown size in characters.
- **Witness features:** witness identity, folio locators and coverage. The record is a documentary letter, not a witness of any catalogue work.
- **Other scripts:** Coptic, Classical Chinese and an RTL sample.

**Review outcome (2026-10-29), within delegated scope:**
- **Rights.** The run goal covers local storage and private display of this one record with attribution. That is not a dataset-wide or owner authorization: commits, redistribution, public display, AI use and import remain unauthorized. The manifest's §2 separates the licence assessment from this authorization.
- **Suitability.** The non-religious documentary papyrus is suitable only as an isolated demonstration of script and markings, never as a witness or parallel of John.
- **Rendering.** The delegated choices went to task 011.

### 2.12 Fragmentary-transcription demonstration: one isolated Greek sample (run 20261027-001, task 011)

**Accepted by review** (2026-10-29) for this bounded, isolated demonstration (the review is summarized in the task table, §1). It is one isolated, labelled demonstration of the RDR-24 markings, built from the task-010 sample (§2.11, [manifest](demo-samples/fragmentary-greek/MANIFEST.md)). It is not catalogue data and not part of the reader.

**Where:**
- `/demo/fragmentary-transcription`, reached only from **Settings › Demonstrations**, with a link back to Settings.
- Nothing links to it from the library, the tradition pages, the works lists, the timeline area, the reader or its research panel.

**How it stays isolated (INT-03):**
- **The file.** The record is a byte-identical static copy in `wwwroot/demo/fragmentary-greek/`.
- **The provider.** `Demonstration/FragmentaryDemoSampleProvider` reads only that file, and shows it only if its SHA-256 is the reviewed one. It never calls the API. Nothing is in the database or the catalogue.
- **The page.** It is labelled *Demonstration data* and says what the record is: a documentary letter used only to demonstrate rendering, not a religious text, a witness or a parallel. It adds no translation, date, place, corrector or reading.

**What it shows:**
- **The six source lines,** with the source's line numbers, `lang="grc"`, left to right, at the reading size.
- **Each marking with its own sign,** plus a screen-reader label in the interface language:
  - lacuna: `[...]`, one dot per lost character;
  - illegible character: a dotted box;
  - lost lines of unknown number: a row of dashes;
  - supplied text: square brackets, in the secondary colour;
  - uncertain reading: a dotted underline;
  - addition above the line: raised, between `\ /`;
  - word divided across lines: a hyphen.
- **Alternative readings:** the correction (line 2) and the two regularizations (lines 3 and 4).
  - The line shows one reading: the corrected text, or the spelling as written.
  - A numbered note gives both readings, each with its markings. The erasure `⟦τος⟧` appears only in the note.
  - The note markers in the lines are buttons that move focus to their note, and each note leads back to its line.
- **A legend** of the kinds present, with examples from the record.
- **Source and licence:**
  - the record id and identifiers, and the printed edition;
  - the DDbDP and HGV links;
  - the licence notice from the file, with the CC BY 3.0 link;
  - the pinned source file, and the local copy with its SHA-256;
  - which parts are the site's rendering;
  - the unmodified XML, in a disclosure.

**Limits:**
- **Supported markup.** The renderer supports only the kinds in this record (manifest §6). Anything else is refused with an error, never shown as plain text.
- **Not covered:**
  - the corrector's siglum (the source names no hand);
  - other EpiDoc kinds;
  - other scripts (Coptic, Classical Chinese, RTL). Since shown in their own isolated specimens, tasks 014–023 (§2.15–§2.22);
  - fragmentary markings inside the reader, with real witness data. The markings were since shown in a reader-style layout, with demonstration data, by task 027 (§2.26); the real reader still holds no transcription data.

**Delegated choices, for review [R]:**
- **Treatments** for the kinds §12.9 does not cover (above).
- **No tooltips.** §12.9 suggests one for uncertain letters. Here the always-visible legend and the screen-reader labels explain every marking, and nothing needs a hover (§14).
- **Supplied text** is in the secondary colour rather than a lighter weight, which the system reading fonts do not offer.
- **Labels** in start and end pairs.
- **Note markers** as buttons, each with a 44 px hit area.

**Fonts.** The existing system font stacks render all 35 distinct non-ASCII characters of the lines and notes. In the check, Chrome on this machine used Palatino Linotype, with Cambria Math for `⟦ ⟧` as the system fallback. No font was added (UX-04).

### 2.13 Reader breadcrumb (run 20261027-001, task 012)

**Accepted by review** (2026-10-29) for this bounded breadcrumb (the review is summarized in the task table, §1). The reader now has a breadcrumb above its H1 (RDR-06; UI_UX_GUIDELINES §7, §11): **Home › Tradition › Work › Chapter**, for example *Home › Christianity › Gospel of John › Chapter 6*.

**Where the items come from:**
- **Home:** a link to `/`. The tradition pages' breadcrumb already starts there.
- **Tradition:** found through the explicit, hand-made mapping `TraditionCatalog`, which lists the work's API key (`john` → `christianity`). It links to its tradition page.
  - The new lookup `TraditionCatalog.ForWork` returns a tradition only when exactly one page lists the work.
  - A work that no page lists, or that more than one lists, has no tradition item. Nothing is inferred or chosen.
- **Work:** the localized work title of the version's catalogue metadata (`GET /api/text-versions/{key}`, already loaded by the reader), with its `lang`. It is **text, not a link** (below).
- **Chapter:** the current page (`aria-current="page"`), not a link, with the reader's own chapter label ("Chapter 6").
  - It comes from the route and the loaded divisions, so it changes with the chapter and is never left over from the previous one.
  - A chapter that does not exist is left out, and its not-found state stays as before.
  - The page within a chapter is not part of the breadcrumb.

**Delegated choices [R], with reasons:**
- **The work is not a link.**
  - Its only existing route, `/works/{work}/read`, chooses a version by the preferred language. A breadcrumb that switched versions that way would override the version the reader shows.
  - The tradition page, which lists the work and its versions, is already the previous item.
  - Chapter 1 of the shown version was also considered. It would treat one version as the work, and on chapter 1 it would point to the page itself.
  - A work page would make this item a link. None exists, and none is added here.
- **No Collection level.** No collection metadata exists (RDR-06's "(Collection)" is optional).
- **Home first,** as on the tradition pages and the demonstration page.
- **Built on the existing pattern:** the shared `.rt-breadcrumb` style (wrapping list, decorative "›" separators hidden from screen readers), `Shell.Breadcrumb` as the landmark name, and existing resources only. No new string or style was needed.

**What stays as it was:**
- the reader's text, controls, version, `?auto=` marker, page, selected passage and deep links;
- its loading, error and not-found states (no breadcrumb while the version is loading or missing);
- heading focus and the research panel.

The breadcrumb makes no API request of its own. The tradition and demonstration breadcrumbs are unchanged.

**Limits:**
- **Link targets.** The breadcrumb links were about 19 px high, as on the tradition pages. They met WCAG 2.2 2.5.8 through spacing, but not the 44 px of §14. The review of task 012 tracked this for the final audit. Task 031 makes every breadcrumb link at least 44 × 44 px (§2.29, accepted).
- **Editorial titles.** An editorial work title shows no editorial note in the breadcrumb. The H1 directly below shows the note.

### 2.14 Coptic script sample: preparation (run 20261027-001, task 013)

**Accepted as source preparation only** (review of task 013, see §1): a source-verified manifest for one Coptic sample, [demo-samples/coptic/MANIFEST.md](demo-samples/coptic/MANIFEST.md), and the unmodified record.
- **Nothing else changed in task 013:** no UI, provider, font, reader or API change, and nothing rendered.
- **No acceptance by itself.** The specimen built from it is task 014 (§2.15), accepted for the local Windows specimen.

**The sample: CPR 4 16, "Honey Delivery".**
- **Source:** Coptic SCRIPTORIUM, corpus `doc.papyri`, TEI record `cpr.4.16` (version 1.2.0).
  - From `CopticScriptorium/corpora` at commit `6fb5145…` (tag v6.3.1), retrieved 2026-10-29.
  - Its own source is the DDbDP transcription on papyri.info (now `cpr;36;62`, TM 82149).
- **What it is:** a Sahidic Coptic documentary papyrus. The specimen would show lines 8–10 of its recto: three lines, 108 characters other than spaces.
- **Licence:**
  - CC BY 4.0 in the record, its `.tt` file, `meta.json` and the release.
  - The underlying DDbDP transcription is CC BY 3.0.
  - The manifest quotes them verbatim and proposes an attribution that credits both.
- **Characters:**
  - Coptic letters from both Unicode blocks;
  - supralinear strokes over one letter (U+0304) and over two letters (U+FE24 with U+FE25);
  - dots below (U+0323).

  The text is unchanged by NFC and NFD. `lang="cop"` and `dir="ltr"` are recommended, from the source and the Unicode properties.

**Delegated choices [R], with reasons:**
- **A documentary record, not Thomas.** The planned Coptic catalogue text, the Gospel of Thomas (IC-C9), would blur demonstration data with future catalogue data. It is also often studied beside John. Biblical and patristic corpora were avoided for the same reasons (D-060).
- **Coptic SCRIPTORIUM rather than DDbDP.** It encodes the strokes as Unicode combining characters, which a Coptic typography check needs. DDbDP encodes them as markup.
- **Lines 8–10.** They hold all three two-letter strokes of lines 1–12, with no `<hi>` markup and no Greek-script text.
- **Extraction.** The source's characters stay unchanged. Spaces are added only between bound groups, which matches the source's own `.tt` bound groups.

**Recorded, not resolved:**
- the differences between this record and the current DDbDP edition (diaeresis, the last `ⲛ` of lines 9 and 10, word division);
- the record's empty `<origDate>`;
- the English translations in the file, which are not used.

**Next:** implemented in task 014 (§2.15). Task 014 also corrects the manifest's font wording: an ordinary, verified, self-hosted OFL font is delegated (UX-04), and only a non-OFL or paid font, or a font CDN, goes to the owner.

### 2.15 Coptic script specimen (run 20261027-001, task 014)

**Accepted** for the bounded local Windows specimen, with portability explicitly still open (review details in §1.1, task 014). The full font-pixel and responsive matrix below is Claude's reported evidence, not rerun by review. Task 015 (§2.16) replaced its font stack. One isolated, labelled demonstration page, `/demo/coptic-script`, shows lines 8–10 of the task 013 record as a Coptic typography specimen ([manifest §10](demo-samples/coptic/MANIFEST.md#10-implementation-task-014-accepted)).
- **Where:** reached only from *Settings › Demonstrations*, beside the Greek demonstration, with a breadcrumb and a link back. It is labelled *Demonstration data*.
- **Scope:** its private local display with attribution is within the authorized M05 demonstration scope. It is not owner editorial approval, and not a dataset, import or public-use authorization.

**What it does:**
- **Isolation:** a separate static asset, byte-identical to the reviewed record, and its own provider. Nothing in the catalogue, the API, the database, the tradition pages, the reader or the research panel uses or links to it.
- **Integrity and safe parsing:**
  - The SHA-256 of the received bytes is checked before anything is decoded or extracted.
  - The XML is read with no DTD and no external resolution.
  - A narrow parser accepts only the markup of this range. It reads text nodes only, so no text of a nested `w` or `m` is taken twice, and it refuses anything else.
- **Text:** each source line is one plain text node with `lang="cop"` (the file's own `ident`) and `dir="ltr"`.
  - The characters are exactly the source's, in file order, with no normalization. Bound-group parts are joined, with one space between bound groups.
  - Line numbers and labels are outside the Coptic node, in the interface language.
  - A list of the marks with their code points is a visible text alternative.
- **Source and licence:**
  - attribution of both layers (Coptic SCRIPTORIUM, CC BY 4.0; DDbDP, CC BY 3.0), with both notices quoted as given;
  - the source and licence links, the pinned record, and the unmodified local copy with its checksum;
  - a note of the excerpt and layout changes.
  - The edition is shown as published and not harmonized with the later DDbDP edition.
- **Nothing added:** no translation (the file's English translations are not shown), date, place, author, relationship or interpretation. Labels are in en, uk and ru.

**Fonts [R] (UX-04), as delivered in task 014; superseded by §2.16:** installed fonts only; nothing is downloaded or added. `:lang(cop)` uses `"Sans Serif Collection", sans-serif`.
- **On this machine:** real Chrome draws every glyph in Sans Serif Collection, a Windows 11 font. Pixel checks at device scale 4 confirm all 12 combining sequences, at reading sizes 16 and 28, light and dark, and at 200% and 400% zoom:
  - each macron sits above its ⲛ;
  - each dot sits below its letter;
  - each of the three two-letter strokes is one continuous stroke across the letter boundary.
- **Controls:** Segoe UI Historic, which has every glyph, and the reading stack fail the same checks. Neither is listed.
- **Limit:** other systems fall back to an unverified `sans-serif`.
  - **Smallest remedy [R]**, for a later reviewed task: one self-hosted OFL font with Coptic, for example Noto Sans Coptic, with its licence file, checked with the same pixel checks.
  - That choice is delegated (UX-04). Only a non-OFL or paid font, or a font CDN, needs the owner.
  - The task 013 manifest said every font choice stayed with the owner; that is corrected.

**Layout:** on narrow screens at large reading sizes, the line number moves above its line. A bound group never breaks, and nothing scrolls sideways.

**Not covered:**
- U+FE26, capitals, Bohairic letters, Coptic punctuation;
- Coptic in the reader, and fragmentary markings in Coptic;
- the Classical Chinese and RTL samples.

This does not complete acceptance 5, L10N-11 or M05.

### 2.16 Coptic specimen font: self-hosted Noto Sans Coptic (run 20261027-001, task 015)

**Accepted,** with cross-browser and cross-platform verification limits kept (review details in §1.1, task 015). The pixel matrix and the CDP platform-font results below are Claude's reported evidence, not rerun by review. The Coptic specimen (§2.15) no longer depends on Sans Serif Collection, a Windows 11 font. Its Coptic text is drawn in one self-hosted OFL font ([font register](fonts/README.md), [manifest §11](demo-samples/coptic/MANIFEST.md#11-self-hosted-font-task-015-accepted)).

**The font [R] (UX-04, delegated):** Noto Sans Coptic 2.004, from the official `notofonts/coptic` release `NotoSansCoptic-v2.004`.
- **Files:** the release archive's `googlefonts/ttf` file and its `OFL.txt`, both unchanged, in `wwwroot/fonts/noto-sans-coptic/`.
  - The font is 92,512 bytes, SHA-256 `51990af1…`.
  - Google Fonts' own copy (`google/fonts`, `ofl/notosanscoptic`) is byte-identical.
- **Licence:** SIL Open Font License 1.1, with the release's copyright line and no Reserved Font Name. The licence text matches the SIL publication. `fsType` 0.
- **Not done:** no subsetting, conversion, CDN, paid or non-OFL font, system installation, or copy of Microsoft's fonts.

**How it is used:**
- **`@font-face`:** `"RT Noto Sans Coptic"`, from the self-hosted file only (no `local()`), `font-display: block`.
- **Stack:** `:lang(cop)` alone applies `"RT Noto Sans Coptic", "Sans Serif Collection", sans-serif`. The installed fonts are only a fallback if the file cannot be loaded.
- **Loading:** the file is fetched only where `lang="cop"` text is shown.
- **Unchanged:** the Greek demonstration, the reader, the research panel, the theme and the source text, its single text nodes and its marks.
- **Container query:** 13em is kept. The longest bound group measures 8.83em in both Noto Sans Coptic and the fallback; with the line number it needs 11.83em. Task 014's estimate of about 9.6em is corrected.
- **Notice:** the page names the font and its version and says the site serves it under the OFL 1.1, so the text does not depend on installed fonts. It says its display was checked only in Chrome on Windows, and what a detached mark means if the file cannot load. It links `OFL.txt`. In en, uk and ru.

**Verified** in Chrome 156 (headless, playwright-core) on Windows 11 Pro 10.0.26200 only (§5):
- **The download draws the text:**
  - CDP reports every glyph of every Coptic node in "Noto Sans Coptic" as a web font.
  - The browser received the file from the app with HTTP 200 and the release hash.
  - No Noto or Coptic font is installed here.
  - With the request blocked (CONTROL), Chrome falls back to Sans Serif Collection.
- **Pixels:** all 12 marks pass at reading sizes 16 and 28, light and dark, device scale 4, and at 200% and 400% zoom:
  - 3 macrons above ⲛ;
  - 3 dots below ⲓ ⲥ ⲩ;
  - 3 U+FE24/U+FE25 strokes, each one continuous over its two letters.
  - The controls still fail (Segoe UI Historic, the reading stack).
- **Text and layout:**
  - The exact DOM text, one text node per line.
  - The matrix: en/uk/ru × light/dark × 360/768/1280/1920, and sizes 16 and 28 at each width and at both zooms, with no sideways scroll or split group.
  - Width sweeps of the container threshold, for Noto Sans Coptic and for the fallback.
  - Settings access and the *Demonstration data* label.
  - The Greek demonstration and the real John reader (verses equal to the API) unchanged.
  - API and source smoke 29/29.

**Limits:**
- **Not tested:** other browsers and systems (Firefox, Safari, Edge, mobile, macOS, Linux). Bundling makes the same font available, but other engines' mark positioning is unverified.
- **Not covered:** the Coptic features listed in §2.15 and the other scripts of acceptance 5.

This does not complete acceptance 5, L10N-11 or M05.

### 2.17 Classical Chinese script sample: preparation (run 20261027-001, task 016)

**Accepted as source preparation,** for the narrowly isolated local specimen and with its recorded limits: not an expert collation, not a broader dataset rights decision (§1.1, tasks 016–017). Task 016 delivered it on 2026-10-30, and task 017 corrected it (below): a source-verified manifest for one Classical Chinese sample, [demo-samples/classical-chinese/MANIFEST.md](demo-samples/classical-chinese/MANIFEST.md), and the unmodified record.
- **Nothing else changed in task 016:** no UI, provider, font, reader, API, import or Docker change, and nothing rendered. Two documentation fixes only:
  - the task 015 status is reconciled;
  - the font register's count of the Coptic specimen's code points is corrected: 28, not 23.
- **No acceptance by itself.**

**The sample: 四明人鑑, page 10 (a preface, 序).**
- **Source:** a validated (quality 4, 已核对) Chinese Wikisource transcription of a scanned printing, `Page:CADAL01060126 四明叢書·四明人鑑.djvu/10`.
  - Revision 2125439 (2022-04-22), retrieved 2026-10-30.
  - Proofread by Stevenliuyi, validated by Ikan.
  - 602 bytes. Their SHA-1 equals the revision SHA-1 that the wiki publishes.
- **What it is:** a secular preface to a local biographical compilation. It comes from the 四明叢書 printing reproduced in a Commons scan tagged public domain (recorded as evidence, not independently established).
  - Commons dates the printing 1937; the Wikisource index dates the work 1880. Neither date is verified or shown.
  - It is not a religious text and has no relation to John or to the Buddhist corpus.
- **Licence:** originally granted under CC BY-SA 3.0 Unported (or the GFDL), by the Wikimedia Terms of Use in force when both revisions were made (the 2014–2023 version). CC BY-SA 4.0 is available as a later version. The specimen follows 3.0 conservatively, with attribution and ShareAlike (task 017).
  - The manifest quotes the terms and proposes an attribution naming both contributors.
  - Classification: **VS**, for this record and this use.
- **Excerpt:** the page's whole text, with no punctuation:
  - the heading 序 (bytes 70–73);
  - one run of 168 characters (bytes 75–579).

  It ends in mid-phrase. The preface continues on the next page, which is not used.
- **Characters:** 124 distinct, all in CJK Unified Ideographs, unchanged by NFC and NFKC.
  - Claude compared them with the scan. The print's 爲 is transcribed 為 twice: a normalization in the digital edition, kept as transcribed.
  - No other difference was found.
- **`lang="lzh-Hant"` and `dir="ltr"` recommended** [R], from the IANA registry, the guideline's `:lang(lzh)` and the bidi class L. The page is printed vertically; it would be displayed horizontally, as the guidelines ask.

**Delegated choices [R], with reasons:**
- **A secular, validated transcription, not CBETA.** CBETA's texts are the Phase 1 Buddhist corpus, so a specimen from it would suggest a corpus addition.
- **Not the Kanseki Repository.** Its licence is stated only in the GitHub organization description, and its files name base editions taken from other databases. The exact edition's rights could not be verified.
- **Not a collated or unproofread Wikisource text** (桃花源記, 箋註陶淵明集): they have no single edition, or are not proofread.

**Does not cover:**
- modern editorial punctuation and its labelling;
- line-start and line-end rules for punctuation;
- characters outside the BMP, and CBETA gaiji;
- interlinear notes and vertical layout;
- Classical Chinese in the reader.

**Specimen task** (manifest §8): carried out in task 018 (§2.18). The plan was:
- **Installed fonts here:** the only Traditional Chinese font installed on this machine is Microsoft JhengHei, a sans-serif. MingLiU, PMingLiU and DFKai-SB are absent.
- **What it would check:**
  - coverage of the 124 code points;
  - the fonts Chrome actually uses, never the Japanese, Simplified or Korean fonts;
  - glyph forms;
  - the exact DOM text;
  - line breaks at every width.
- **Fallback remedy:** a self-hosted OFL Noto Serif TC would be a later, reviewed step only if the installed fonts fail.

**Task 017 corrections (2026-10-30, accepted with task 016):**
- **Licence basis:**
  - originally granted: CC BY-SA 3.0 Unported and the GFDL;
  - later version: CC BY-SA 4.0, available under the licence's §4(b)(ii) and per Wikimedia's legal note on the 2023 upgrade;
  - the specimen follows 3.0 conservatively.

  No legal determination is made about which operations make an Adaptation.
- **The Commons `{{PD-old}}` tag** is described as the file page's own statement, recorded as evidence. The rights in the printed work are not independently established.
- **Evidence summary:** a reproducible summary (manifest §10) of the revision metadata, the 602-byte file's hashes, the byte ranges with commands, and the policy texts with revision IDs and hashes. It says what review has not fetched itself.
- **Request handling:** one task 016 request carried the owner's personal data in its User-Agent: one request, to the zh.wikisource API, with no redirect. It is contained and documented without reproducing the data. No saved file contains it. New requests send only an anonymous generic identifier.

This does not complete acceptance 5, L10N-11 or M05.

### 2.18 Classical Chinese script specimen (run 20261027-001, task 018)

**Accepted** for the isolated specimen, with serif typography and platform portability still open (review in the task table above). Task 019 replaced its font (§2.19). One isolated, labelled demonstration of Classical Chinese in Traditional characters, built from the record of §2.17 ([manifest §11](demo-samples/classical-chinese/MANIFEST.md)).
- **No other M05 feature** was touched.
- **Not touched:** the backend, the database, imports, the API or the reader.

**Rights check before display:**
- **Page footer:** only Wikisource's site-wide notice (CC BY-SA 4.0, the Terms of Use, and moral rights including attribution).
- **Discussion pages:** none exists, neither for the page nor for its index.
- **Rights template on the revision:** none.
- **Result:** no conflicting restriction was found, so the specimen is shown under the originally granted CC BY-SA 3.0, with attribution and ShareAlike.
- **Requests:** public and anonymous, with the generic User-Agent `source-check/1.0`.

**The page:** `/demo/classical-chinese`, reached only from *Settings › Demonstrations*, after the Greek and Coptic demonstrations.
- It is labelled *Demonstration data*.
- Its own static-file provider checks the SHA-256 before extraction.
- **The parser** accepts only the record's shape: header at level 4, heading, empty line, one line of text, footer, and only U+4E00–U+9FFF. It refuses anything else.
- **The text:**
  - It shows the heading 序 and the 168 characters exactly, each as one text node.
  - Each has `lang="lzh-Hant" dir="ltr" translate="no"`, set horizontally at the reading size.
  - Lines break where the width requires; the printed columns are not imitated.
- **Notes:** the text continues in the source; 爲 (printed) and 為 (transcribed, kept); the font in use and the serif limitation.
- **Source and licence:** the transcription, the revision and its quality, the contributors and the history link, the licence with the later-version note, the attribution, the scan, described as the source's own public-domain statement, and the language tag, described as this project's.
- **The unchanged file:** offered as a 602-byte download. The app serves the `.wikitext` type as `application/octet-stream`.
- **Languages and themes:** en/uk/ru, light and dark, with the reading-size preference.

**Font [R] (UX-04, delegated), as delivered in task 018; superseded by task 019 (§2.19):** installed fonts only, no download.
- **The stack:** `:lang(lzh)` uses `"Microsoft JhengHei", serif`.
- **Coverage:** JhengHei, the only Traditional Chinese font installed here, maps all 124 characters. Chrome draws all 169 characters of the specimen with it.
- **The serif reading face (RDR-14) is not met.** This is an **unresolved typography limitation**. A verified self-hosted OFL Noto Serif TC would be a later, small, reviewed task.
- **Unchanged:** the other scripts' stacks.

**Verified** in Chrome 156.0.8078.76 (headless, playwright-core) on Windows 11 Pro 10.0.26200 only (§5): `browser-checks.txt`, 56/56.
- **Files:**
  - the shipped and served copy equals the reviewed bytes;
  - an extraction by byte range, independent of the app's parser, matches the manifest's range hashes.
- **DOM:** the heading and the text are single text nodes equal to that extraction, with the right `lang`, `dir`, `translate` and computed styles.
- **CDP:** JhengHei only, with no fallback, and no font request.
- **Notes and source:** the notes, the source details and the links. The download's bytes equal the record.
- **Accessibility and navigation:** the accessibility tree, and the Tab order with focus rings. Settings › Demonstrations, the back link and the breadcrumb.
- **Matrix:**
  - en/uk/ru × light/dark, with contrast of at least 4.5:1;
  - 360/768/1280/1920 at reading sizes 16 and 28;
  - 200% and 400% zoom.

  Every character stays whole on its line, the lines rejoin to the exact text, and nothing scrolls sideways.
- **CONTROL:** the glyph-form comparison sheet; and what Chrome picks without the stack (JhengHei here too).
- **MOCKED:** loading, the integrity mismatch, HTTP 500 then Retry; and offline, then Retry.
- **Isolation:** the API, home, library, tradition pages, reader and research panel.
- **Regression:**
  - the John reader, with verses equal to the API;
  - the Greek demonstration;
  - the Coptic demonstration, with its lines equal to task 015's extraction, in its web font.
- **Console:** no console errors.
- **API and source smoke:** 29/29.

**Limits:**
- **Not tested:** other browsers and systems. Elsewhere the stack falls back to the browser's serif for the language, which is unverified.
- **Not exercised in the browser:** the parser's refusal path. The SHA-256 check comes first, so the real app cannot reach it with changed bytes, and no unit-test harness was written.
- **Not covered:** the features the sample cannot cover (§2.17): punctuation, non-BMP characters, vertical layout, the reader.

This does not complete acceptance 5, L10N-11, RDR-14 or M05.

### 2.19 Classical Chinese serif font (run 20261027-001, task 019)

**Accepted** with explicit size and platform limits (review in the task table above): the 24.5 MB on-demand font is accepted for this isolated local prototype; cross-browser and cross-platform rendering and any later packaging optimization remain limitations. The Classical Chinese specimen (§2.18) no longer depends on the installed sans-serif Microsoft JhengHei. One self-hosted OFL Traditional Chinese serif face now draws it ([font register](fonts/README.md#noto-serif-cjk-tc-2003-regular), [manifest §12](demo-samples/classical-chinese/MANIFEST.md#12-self-hosted-serif-font-task-019-accepted)).
- **Not touched:** other scripts or corpora, the backend, the database, the API and the reader.

**Choice [R] (UX-04, delegated):**
- **Why not the subset build:** the guideline names Noto Serif TC (UI_UX_GUIDELINES §4). Its official Taiwan subset build (`SubsetOTF/TC`, 7.9 MB) **does not map 爲 U+7232**, the printed form in the page's forms note. Nor does the Hong Kong subset. Chrome would have drawn that character from another font.
- **Shipped:** the official language-specific build of the same design, **Noto Serif CJK TC 2.003 Regular**:
  - `NotoSerifCJKtc-Regular.otf` from release `Serif2.003`, with Taiwan default forms and full character coverage;
  - one weight, one file, unchanged, 24,541,904 bytes;
  - it maps all 125 code points of the heading, the text and the note;
  - its wider coverage (6,592 Extension A code points against the subset's 574) also leaves room for later Chinese texts.
- **Not chosen:** the multi-language collections (OTC, Super OTC), the variable and multi-weight builds, and Google Fonts' variable Noto Serif TC.
- **Provenance:** the release archive, the file at the tagged commit and the shipped file are byte-identical. Hashes and licence: [font register](fonts/README.md#noto-serif-cjk-tc-2003-regular).

**In the app:**
- **Files:** `wwwroot/fonts/noto-serif-cjk-tc/` holds the font and the release's `LICENSE`. The licence is served as `LICENSE.txt` (same bytes) so that browsers show it as text.
- **`app.css`:**
  - `@font-face` "RT Noto Serif CJK TC", with one `url()` source and no `local()`;
  - `--rt-font-han-traditional: "RT Noto Serif CJK TC", serif`, applied only by `:lang(lzh)`;
  - the UI, reading, Greek and Coptic stacks are unchanged.
- **The page's font note** (en/uk/ru) gives:
  - the font, its version, the Taiwan build, the OFL, its size, and that it loads only on this page;
  - that the shapes are the font's Taiwan forms, not the printed page's;
  - that the display was checked only in Chrome on Windows, and what happens if the font cannot load;
  - the copyright notice from the font file, with a link to the licence.
- **Size:**
  - 24.5 MB on disk. The app's static-asset pipeline serves it precompressed: 16,719,836 bytes with brotli, 20,162,745 with gzip. Chrome received 16,720,172 bytes on the wire.
  - The browser fetches it only when text marked `lang="lzh…"` is displayed. Today that is only `/demo/classical-chinese`.
  - The api image grows by about 61 MB: the file and its two compressed copies.

**Verified** in Chrome 156.0.8078.76 (headless) on Windows 11 Pro only: `browser-checks.txt`, 59/59 (§5).
- **Files:** the release archive, the tagged file, the shipped file, the served file and the bytes Chrome received are identical (SHA-256 `23430103…`). The same holds for the licence.
  - **Font tables:** name, revision 2.003, `fsType` 0, the OFL description, and 125 of 125 code points mapped.
  - **Installed fonts:** no Noto font is installed on this machine.
- **Text:**
  - The heading and the text are single text nodes, equal to the independent byte-range extraction.
  - 為 occurs twice and 爲 never; no punctuation or spaces are added.
  - `lzh-Hant`, `ltr`, `translate="no"`, weight 400, no synthesis.
- **Fonts actually used (CDP):** all 169 characters, and both characters of the forms note (爲, 為), are drawn by the web font `NotoSerifCJKtc-Regular` and no other font. This holds in every language, theme, width, size and zoom checked.
  - The FontFace status is "loaded".
  - There is one font request, from this app.
- **Regional forms (CONTROL):**
  - In the same font, the `lzh-Hant` sample is pixel-identical to `zh-Hant-TW`. It differs from `zh-Hans`, `ja`, `ko` and `zh-Hant-HK`. So Chrome picks the Taiwan Traditional forms.
  - The serif forms are visible beside the old sans-serif in `screenshots/CONTROL-serif-vs-sans-dsf2.png`, inspected by Claude.
- **Matrix:**
  - en/uk/ru × light/dark, with contrast of at least 4.5:1;
  - 360/768/1280/1920 at 16 and 28 px;
  - 200% and 400% zoom.

  Every character stays whole, the lines rejoin exactly, and nothing scrolls sideways.
- **On demand:** these pages never fetch the font, and its FontFace stays "unloaded":
  - Settings, home and the library;
  - both tradition pages;
  - the reader and its panel;
  - the Greek demonstration.

  The Coptic demonstration fetches only its own font.
- **MOCKED:**
  - **Font request aborted:** the exact text stays, drawn by the fallback. On this machine Chrome chose JhengHei.
  - **Integrity mismatch:** no text, and no font fetch.
  - **Other states:** HTTP 500 with Retry; the slow file; offline with Retry.
- **Regression:** the John reader's verses equal the API, and the Greek and Coptic demonstrations are unchanged.
- **API and source smoke:** 29/29, all 879 verses identical.

**Limits:**
- **Not tested:** other browsers and systems. Bundling makes the same file available everywhere; it does not prove how other engines render it.
- **Size:** 24.5 MB (16.7 MB compressed) is heavy for one page. A smaller delivery, for example WOFF2 of the same font, would need its own reviewed task.
- **Glyph shapes:** they are the font's Taiwan standard forms, not those of the printed page.
- **Comparison sheets:** they are evidence for review, not an expert typographic judgement.

This meets RDR-14's serif reading face for this specimen only, in Chrome on Windows 11. It does not complete acceptance 5, L10N-11, RDR-14 for the other Phase 1 scripts, or M05.

### 2.20 RTL script sample: preparation (run 20261027-001, task 020)

**Delivered 2026-10-30. Accepted** after task 021's correction, as source preparation for the isolated local RTL demonstration, with the recorded rights, platform and content limitations. The first review of task 020 found that seven Text cells of the manifest's §3 table quoted the verse lines with their combining marks reordered (NFC), not as stored. Task 021 corrected them, and eight further Hebrew runs with the same fault, from the exact source code points. The review of task 021 compared all nine table cells with the source's lines and byte ranges by ordinal comparison and verified every range SHA-256: 9 of 9 exact. The broader audit of Hebrew runs remains reported evidence ([manifest history](demo-samples/hebrew/MANIFEST.md)). One authentic, pointed Hebrew source sample for the RTL part of acceptance 5 and L10N-11 ([manifest](demo-samples/hebrew/MANIFEST.md)).
- **Delivered:** source preparation only.
- **Not touched:** pages, providers, CSS, fonts, the backend, the database, the API and the reader. There was no Docker rebuild.

**The sample:**
- **Source:** Project Ben-Yehuda's public-domain dump, release `2026-03` (annotated tag → commit `5e4277fe…`), file `txt/p89/m954.txt`: the poem קַן צִפּוֹר, credited to חיים נחמן ביאליק.
- **The selection:** the whole poem, a heading and eight lines in two stanzas.
- **Kept unmodified in `docs/demo-samples/hebrew/source/`:**
  - the record, 482 bytes;
  - the release's `LICENSE`;
  - their SHA-256 hashes.
- **Integrity:** the Git blob ids computed here equal those GitHub lists at the tag.
- **Isolation:** a secular text, deliberately. It is not part of any corpus, not the Phase 2 Hebrew corpus, and has no relation to John.

**Rights (manifest §2):**
- **Upstream statements:**
  - the release's licence: "The data files in this repository are in the public domain, so you are free to make any use of them, and do not need to ask for permission";
  - the work page's label "נחלת הכלל" (public domain).
- **Attribution:** not required. Recommended [R]: "Project Ben-Yehuda volunteers", with a link.
- **Not established:** the poem's legal status in any jurisdiction, and the contributions of the 1972–73 source edition. They are listed for review.

**Documented** in the manifest:
- **Bounded selection:** byte ranges with SHA-256 hashes, and strict extraction rules.
- **Characters:** 19 letters (bidi R) and 9 niqqud marks (NSM, at most two per letter), with comma, full stop, hyphen-minus and en dash.
- **Normalization:** in nine clusters the stored mark order is not canonical, so NFC, NFD and NFKC would change the bytes. The text must not be normalized.
- **Language and direction:** `lang="he"` [R], `dir="rtl"`.
- **Font needs:**
  - On this machine Times New Roman, Segoe UI and Arial cover every code point. Palatino Linotype, Georgia and the two self-hosted fonts cover none.
  - The guideline's Ezra SIL or Noto Serif Hebrew is left to the specimen task.
- **Concrete bidi risks in the en/uk/ru LTR UI:** analysed by UAX #9 and UAX #14, not yet observed in a browser.
- **Not covered by this sample:** cantillation and numerals.

**Checked:**
- the hashes and blob ids;
- the release, tag and licence metadata;
- the text's presence on the live work page;
- a read-only cmap and layout inspection of installed and shipped fonts.

No browser or UI check was run, because nothing was rendered. This prepares the RTL sample only. It does not complete acceptance 5, L10N-11, RDR-14 or M05. Its specimen followed in task 022 (§2.21).

### 2.21 RTL script specimen: pointed Hebrew (run 20261027-001, task 022)

**Delivered 2026-10-30. Accepted** as an isolated local RTL specimen with interim-font and coverage limits (review in §1, row 022). Its interim font was replaced in task 023 (§2.22). The isolated specimen of the sample accepted in §2.20, built only from that record and the selection in its [manifest](demo-samples/hebrew/MANIFEST.md) (§11 there). It covers the RTL part of acceptance 5 and L10N-11 for this one sample only. It does not complete acceptance 5, L10N-11, RDR-14 or M05.

**The page:** `/demo/hebrew`.
- It is reached only from *Settings › Demonstrations*, after the Classical Chinese one. It is labelled *Demonstration data* and has a breadcrumb and a link back.
- No catalogue, tradition, reader or research-panel page links to it, and it links to none of their texts. Nothing in the catalogue, the database or the API refers to it.

**The data path:**
- `wwwroot/demo/hebrew/benyehuda-public_domain_dump-2026-03-txt-p89-m954.txt` is a byte-identical copy of the record: 482 bytes, SHA-256 `92dbfdaf…`. The root `.gitattributes` already turns off line-ending conversion for `wwwroot/demo/`.
- `HebrewDemoSampleProvider` reads only that file, never the API.
  - It checks the SHA-256 before anything else.
  - It then decodes strict UTF-8: invalid bytes throw, and there is no BOM handling to strip anything.
- `HebrewSpecimen` accepts only the record's shape (manifest §3):
  - 46 LF lines and no CR;
  - text only on the heading line, the eight verse lines and the credit line;
  - the TAB, two-space and one-space lines exactly as stored, and every other line empty;
  - the credit line's opening words and its end, the poem's address.

  The heading and the verse lines may hold only Hebrew letters and points, space, comma, full stop, hyphen-minus and en dash, each point after a letter or another point. Nothing is normalized, trimmed or reordered. Anything else is refused, and the page shows an error instead of the text.
- No Hebrew character is typed in the code. The parser's and the provider's Hebrew strings are written as `\u` escapes. Everything shown from the poem comes from the file.

**The markup [R]:**
- One container, `lang="he" dir="rtl" translate="no"`, holds the heading and two ordered lists, one per stanza. The lists are named "Stanza 1" and "Stanza 2" in the interface language.
- The heading and each line are one plain text node, each in its own element with `lang="he" dir="rtl"`.
- The line numbers 1–8 are this page's labels, not the source's.
  - They sit in separate elements, in the interface language.
  - The line grid puts them on the start (right) side.
- Alignment and spacing are logical (`text-align: start`, `padding-inline-start`). The page around the specimen stays `ltr`.
- Interface text that quotes Hebrew isolates it in `<bdi lang="he" dir="rtl">`. This covers the poem's heading in the summary line ("… · 8 lines, 2 stanzas") and in the source list, and the author's name in Hebrew. The document title and every attribute hold no Hebrew.
- A line too long for its column would continue on the next row with a hanging indent. At the tested widths and sizes no line wrapped.

**Source and rights on the page:**
- the poem's page, and the author: Wikidata's label in the interface language, and the name in Hebrew as Project Ben-Yehuda gives it;
- that the source gives no date, and the page gives none;
- the publisher and release: `2026-03`, commit `5e4277fe…`, file `txt/p89/m954.txt`, with the release page;
- the publisher's public-domain statement, quoted verbatim from the release's `LICENSE` (linked at the tag) and described as the publisher's statement. The page says the project has not independently established the poem's legal status in any country;
- the credit the same file requests, quoted, and the credit given;
- the language tag and direction, the raw file at the tag and the retrieval date;
- a download of the unmodified file with its checksum, and what the page changes.

**The interim font [R], as this step's prompt required:**
- The rule is `.rt-he-heading, .rt-he-text { font-family: "Times New Roman", serif; }`, scoped to the specimen only.
  - There is no general `:lang(he)` rule, and no other stack changed.
  - Times New Roman is installed with Windows. The app does not serve it, and no font was installed or fetched.
  - It is not a guideline font (UI_UX_GUIDELINES §4: Ezra SIL or Noto Serif Hebrew).
- The lines keep the reading size from Settings, with line-height 2 for the points above and below. The heading is 1.25 times that size.

**Observed rendering** (Chrome 156 on Windows 11, through CDP and pixels):
- Chrome draws the heading and all eight lines with the installed Times New Roman (PostScript `TimesNewRomanPSMT`) and no other font. That covers letters, points, spaces and punctuation: 113 glyphs for 133 code points.
- 12 of the 31 distinct pointed clusters are drawn with fewer glyphs than code points, so the font draws the letter and one point as a single glyph. Examples: vav with holam, vav with dagesh, shin with shin dot, he with dagesh, pe with dagesh.
- The 7 clusters stored with dagesh or shin dot before the vowel render pixel-identical to their NFC order: both orders are drawn the same, and the page keeps the stored order.
- The points are not clipped:
  - no ancestor clips;
  - the ink of every row, measured with the browser's canvas metrics in the same font, lies inside its line's box.
- The interface lines draw the Hebrew they quote in the interface font (Segoe UI here).
- Close-ups of every line at 3× are in the evidence for visual review. No typographic review by a reader of Hebrew was made.

**Checked in a real browser:** 68 of 68 checks; evidence in §5.

**Limits:**
- **The font** is interim and Windows-only.
  - It is not portable and not a guideline font. Other browsers and systems are untested.
  - It is not presented as meeting cross-platform typography.
  - A portable, verified, self-hosted OFL Hebrew font was the next, separate step (§6.2, 6d-3), delivered in task 023 (§2.22).
- **Numerals:** the poem has no digits. Only the interface's own numeric labels beside RTL text were checked: the line numbers and the summary's line and stanza counts. Numerals embedded in RTL source text remain uncovered for L10N-11, and so does cantillation.
- **Line wrapping** inside the poem's lines did not occur at any tested width or size, so it was not observed. That covers the wrap after the hyphen and at the en dashes (manifest §6.7).
- **The unsupported-shape error** cannot be reached in a browser. The SHA-256 gate runs first, so any changed file ends in the integrity error.

### 2.22 Pointed Hebrew serif font (run 20261027-001, task 023)

**Delivered 2026-10-30. Accepted** with the stated platform and coverage limits (review in §1, row 023). It replaces the specimen's installed Times New Roman (§2.21) with one verified, self-hosted OFL reading font from the guideline's candidates. It covers this one specimen only. It does not complete acceptance 5, L10N-11, RDR-14 or M05.

**Choice [R] (UX-04, delegated):** Noto Serif Hebrew 2.004 Regular, one of UI_UX_GUIDELINES §4's two candidates (Ezra SIL or Noto Serif Hebrew). It was chosen without a wider survey because:
- it comes from a pinned GitHub release of the official `notofonts/hebrew` repository, the same provenance as the shipped Noto Sans Coptic (§2.16);
- one static Regular file is enough: 77,536 bytes;
- it maps all 33 code points of the specimen and positions Hebrew points (GPOS `mark` and `mkmk` for `hebr`).

Ezra SIL was not inspected. Source, hashes, licence and the build choice are in the [font register](fonts/README.md#noto-serif-hebrew-2004-regular).

**Files:** `wwwroot/fonts/noto-serif-hebrew/NotoSerifHebrew-Regular.ttf` and its `OFL.txt`, byte for byte the release archive's `googlefonts/ttf` entry and licence. Nothing was subsetted, converted or installed on the system, and no CDN is used.

**How the app uses it:**
- `@font-face` `"RT Noto Serif Hebrew"` has one `url()` source, no `local()`, and `font-display: block`.
- `--rt-font-hebrew: "RT Noto Serif Hebrew", serif` replaces `"Times New Roman", serif` in the specimen's rule (`.rt-he-heading`, `.rt-he-text`) and is used nowhere else.
- There is no general `:lang(he)` rule [R]. Hebrew quoted in interface lines keeps the UI font, and no other stack changed. Making the stack general is left until Hebrew content arrives (Phase 2).
- The reading sizes, line-height 2, the heading's 1.25×, the source text, the DOM strings, the bidi isolation and the stanza structure are unchanged.

**The page:** the font note now says, in en, uk and ru:
- the font and version;
- that the site serves the file itself (77.5 KB, loaded only on this page) under the OFL;
- that its rendering was checked only in Chrome on Windows 11, that other browsers and systems were not tested and may place the points differently, and what happens if the file cannot be loaded;
- the font's copyright notice, with a link to `OFL.txt`.

The source and rights labels and the original download are unchanged.

**Observed** (Chrome 156 on Windows 11, through CDP and pixels; Noto Serif Hebrew is not installed there):
- **Bytes:** the page requests exactly one font file. The bytes Chrome received are the shipped file (SHA-256 `cca370cd…`).
- **Font used:** CDP reports the heading and all eight lines drawn only with this web font: 133 glyphs for 133 code points. No cluster is drawn as one composed glyph, unlike Times New Roman (§2.21).
- **Mark order:** the seven clusters stored in non-canonical mark order render exactly like their NFC order (0 of 255 difference).
  - The control compares decoded pixels with an anti-aliasing tolerance of 8/255. Repeated captures of one cluster differed by at most 2/255, at the edge of a qamats.
  - Every line differs clearly from the same line with its points removed.
- **Layout:** no clipping; the points' ink stays inside the line boxes at 360, 768, 1280 and 1920 px, at 200 % and 400 % zoom, and at reading sizes 16 and 28. No verse line wrapped at those settings.
- **Fallback (MOCKED 404 for the file):** the text stays exact and right to left in the browser's serif, here Times New Roman.
- **Elsewhere:** the Hebrew in interface lines stays in Segoe UI. Ten other pages fetch neither the font nor its licence. The John reader and the Greek, Coptic and Chinese demonstrations behave as before.

**Checked in a real browser:** 74 of 74 checks; evidence in §5.

**Limits:**
- Rendering was checked only in Chrome on Windows 11. Bundling makes the same file available everywhere, but other engines and systems are untested and may place the points differently. This is not presented as all-platform rendering.
- **Coverage:** the sample has no cantillation and no digits. Only the interface's numeric labels beside the poem were checked. Numerals and cantillation inside Hebrew text remain uncovered for L10N-11, although the font maps the cantillation marks.
- No typographic review by a reader of Hebrew was made. The guideline's size factor for pointed Hebrew with cantillation (about 1.1–1.15×) was not applied, because the Settings sizes are kept as they are.

### 2.23 Source specification for one Gospel parallel (run 20261027-001, task 024)

**Delivered 2026-10-30. Accepted as preparation** (review in §1, row 024); the demonstration built from it is §2.24. This is preparation only, under the owner's scope clarification for the Parallels demonstration (§6.2, 6e): one familiar, standard Gospel parallel, the feeding of the five thousand, with verified references and one cited synopsis, and no search for further parallels or research survey.
- **Not made:** UI, page, provider, data file, CSS, font, import or Docker change.
- **Unchanged:** the Synodal John.
- **Recorded in:** [demo-samples/gospel-parallel/MANIFEST.md](demo-samples/gospel-parallel/MANIFEST.md).

**The pair:**
- **Anchor:** John 6:1–13. It is in the library: Synodal John, passages `John.6.1`–`John.6.13`.
- **Counterpart:** Mark 6:30–44. It is not in the library: the API serves `synodal-john` only.
- **Wording:** the relationship is worded neutrally, as accounts of the same episode as grouped by the source. It implies no dependency, priority or historical conclusion, and it is not AI-proposed.
- **Why Mark:** it is the first passage the source lists other than John [R]. Matthew and Luke, listed in the same section, are left out on purpose.

**Source:** A. T. Robertson, *A Harmony of the Gospels for Students of the Life of Christ* (Harper & Brothers, 1922), **§72**. It is read in Project Gutenberg eBook #36264, at https://www.gutenberg.org/cache/epub/36264/pg36264-images.html#section72, retrieved 2026-10-30. Project Gutenberg states "Public domain in the USA".
- **Observed:**
  - §72's reference line reads "Mark 6:30-44; Matt. 14:13-21; Luke 9:10-17; John 6:1-13." Its four printed columns carry those heads.
  - The Mark column prints verses 30–44 and the John column 1–13, both without gaps.
  - §73 continues with John 6:14–15, so the source ends the anchor at 6:13.
- **Against the local John:** at 6:1, 6:13 and 6:14, the local Synodal verses carry the same content as the source's Revised Version verses, so the local keys match the source's numbering.
- **Copied:** only references, the section number, and the heading and reference line as a citation. No Gospel text, translation or commentary was copied, and no excerpt is needed.

**Proposed UI mapping [R], not implemented:**
- **Placement:** a separate demonstration page, labelled *Demonstration data*. It shows one Parallels item in the §12.8 layout: work, reference, a truthful language state ("No version of this work in this library"), tradition, the neutral relationship text and the cited source.
- **Navigation:**
  - The anchor gets a real local *Open in the reader* link to `/read/synodal-john/6?passage=John.6.1`.
  - The source gets an external *View in the source* link.
  - Mark gets no *Open parallel*, because there is no Mark to open; there is no *Compare* (A-07).
- **The real reader keeps** "Not available in this copy" in its Parallels section, so demonstration data never appears as a corpus relationship.

**Checked:**
- **The source:** a read-only script extracted §72's headings and the verse numbers in each column, and the John bound from §73. The boundary verses 6:1, 6:13 and 6:14 were set beside the local API's verses and read.
- **The reader links (real browser, 11/11):**
  - `/read/synodal-john/6?passage=John.6.1` and `…John.6.13` each select exactly that passage, with no linked-passage notice.
  - The control link `John.6.72` does show the notice.
  - The real Parallels section still states that this copy holds no parallel data.
  - No request goes to another origin.

**Limits:**
- **One item:** this is one demonstration item. It does not import a relationship (LIB-17).
- **Bounds:** they are those of one synopsis. Others may divide the passages differently.
- **Not checkable here:** Mark's versification, because the library holds no Mark.
- **The reader selects single passages,** so the anchor link opens the range at its first verse.
- **Not covered:** RDR-25 acceptance 3 (M11), *Compare*, an in-library *Open parallel*, and any other pair.

### 2.24 Parallels demonstration: one source-attested Gospel parallel (run 20261027-001, task 025)

**Delivered 2026-10-30. Accepted** as one isolated populated Parallels demonstration, not full Acceptance 6b or M05 (review in §1, row 025). It implements the one isolated, populated Parallels demonstration specified in §2.23 and the [manifest](demo-samples/gospel-parallel/MANIFEST.md) (UI_UX_GUIDELINES §12.8; RDR-25, LIB-17, INT-03). **It is one populated demonstration only.** It does not complete Acceptance 6b, RDR-25, any reader-layout or witness criterion, or M05.

**The page:** `/demo/gospel-parallel`, reached only from *Settings › Demonstrations*.
- **Labelling:** it is labelled *Demonstration data*. It says that the record is not data of this copy and that the reader's own Parallels section is unchanged.
- **Content:** it shows references and a citation only. No Gospel text, translation or commentary appears, and nothing was imported.
- **Layout:** it reuses the research panel's look: the context list, and `ResearchSection` for the *Parallels* disclosure button and section.
- **Selected passage:** Gospel of John, chapter 6, verses 1–13, with the episode and the tradition.
  - Its action is the real local link `read/synodal-john/6?passage=John.6.1`, "Read from chapter 6, verse 1".
  - A note says that one verse is selected at a time, so the link opens the passage at its first verse.
- **The one parallel (RDR-25 acceptance 1):** Gospel of Mark, chapter 6, verses 30–44.
  - **Tradition:** Christianity.
  - **Language:** the state "No version of this work is in this copy". A note says the source prints the passage in English, in the Revised Version, which is not in this copy and is not the original-language text.
  - **Relationship:** "An account of the same episode: the cited source groups the two passages as one episode. Nothing else about them is stated."
  - **Source:** the citation "A. T. Robertson, *A Harmony of the Gospels for Students of the Life of Christ* (Harper & Brothers, 1922), § 72", in English with `lang="en"`. It has an external link to §72 in Project Gutenberg's edition: it says "external site, opens in a new tab", carries an icon, and uses `rel="noopener noreferrer"`.
  - **No action for Mark:** the state "This work is not in this copy, so it cannot be opened here." There is no reader link, disabled control, *Compare*, AI label or score.
- **About this demonstration:** the scope (one pair; the source's further accounts not shown), the bounds (the source's own, John ending at 6:13), the edition read with Project Gutenberg's rights statement, and what is not part of the demonstration.

**Code:**
- `Demonstration/GospelParallelDemoProvider.cs` (new): the static record and the citation constants. It has no file and calls no API. It is registered as a singleton.
- `Pages/GospelParallelDemo.razor` (new): the page.
- `Pages/Settings.razor`: the fifth demonstration link.
- **Resources:**
  - `DemoText`: 40 `Gp.*` strings in en and 41 in uk and ru (plural forms).
  - `SettingsText`: the link's label in all three languages. The intro now says each demonstration uses authentic "material", not "a sample".
- `css/app.css`: `.rt-gp-*`, the panel look at every width.
- `Program.cs`: the registration.
- **Not changed:** the reader, the research panel, the API, the database and the other demonstrations.

**Differences from the manifest's proposal [R]:**
- The selected passage does not name the Synodal version or its language. The page makes no API request, and the catalogue's bibliographic metadata is not copied into interface strings; the reader shows the version once the link is followed.
- As the task 025 prompt asked, the citation gives the author, the full title, the publisher, the year and the section, without the source's long heading or reference list.

**Checked in a real browser:** 55 of 55 (Chrome 156 on Windows 11, headless), evidence in §5.
- **The journey:** by keyboard, from Settings to the page, then to the anchor link and the real reader, which selects exactly `John.6.1` with no linked-passage notice. Back and *Back to Settings* work.
- **The external link:** it opens a new tab whose navigation goes to Gutenberg's eBook #36264 HTML (aborted, so nothing left the machine). The link resolves to `#section72`, which exists once in the copy retrieved in task 024.
- **Every label and value** checked in en, uk and ru, light and dark, at 360, 768, 1280 and 1920 px:
  - no sideways scroll or overflow;
  - targets of at least 44 px (the section button at least 48 px);
  - every text at least 4.5:1 (lowest 4.58 light, 6.28 dark);
  - no untranslated string.
- **Theme and reflow:** the system theme follows the operating system. The page reflows at 640 and 320 CSS px.
- **Keyboard:**
  - Tab order: anchor link, section button, source link, *Back to Settings*, each with a 3 px ring.
  - Enter and Space close and reopen the section.
  - Language switching through the app bar keeps the URL and survives a reload.
- **Separation:**
  - The page makes no request at all.
  - The catalogue API serves only `synodal-john`.
  - No page except Settings links to the demonstration, and none mentions it.
  - The real reader's Parallels section still states that this copy holds no parallel data, also at John 6:13.
  - No local verse of John 6:1–13 and no Revised Version text appears on the page. A control shows that the detector finds them on the reader page.
- **Regressions:** the John reader, the four other demonstrations, home, library, traditions and Settings load without errors.

**Limits:**
- **One demonstration item:** not imported data (LIB-17) and not the reader's own panel.
- **Not shown:** *Open parallel* to a counterpart in this copy, *Compare*, more than one item or its ordering, and RDR-25 acceptance 3 (M11).
- **Not checked:** headless Chrome on Windows 11 only. No screen reader, no axe scan (the final audit, step 8) and no other browser.
- **Wording:** the uk and ru wording is provisional and goes on the terminology review list (L10N-15).

### 2.25 Witness and attestation example: source specification (run 20261027-001, task 026)

**Delivered 2026-10-30. Accepted as preparation** (review in §1, row 026), with the decisions listed at the end of this section. Preparation only, with no UI: the [manifest](demo-samples/witness-attestation/MANIFEST.md). It specifies one minimal, authentic witness and attestation example for an isolated *Witnesses* demonstration (UI_UX_GUIDELINES §12.7; RDR-23, TXH-01, TXH-02) in a reader-style layout beside the fragmentary markings (§12.9).

**Source.** It reuses the accepted Greek record of tasks 010–011, P.Cair. Zen. 3 59450 (DDbDP, HGV and TM 1089), with its accepted bytes and rights. The hashes were checked again, and nothing was downloaded.

**Identity:**
- **What the records state:** a papyrus fragment, "Fragment of letter from Iason to Zenon" (HGV), designated by its edition.
- **Stated as unknown:**
  - the siglum;
  - the holding institution and inventory number (HGV gives only the settlement "unbekannt");
  - the place of origin;
  - hands;
  - the 1928 editor.
- **What it is presented as:** the single witness of its own documentary text. It is never presented as a witness of John or of a catalogue work. Nothing is said about whether it is the letter as sent, a draft or a copy.

**Selection:** edition lines 1–6, the only reference scheme the records give.

**Statuses directly supported.** These are observations under DOMAIN_MODEL §6.6, not provisional:
- *present in surviving text*: lines 1–3, and parts of lines 4 and 5;
- *physically missing or damaged*: line 6 onward (number of lines unknown), and the 4 characters of line 5 under gap markup.

Lines 4 and 5 hold both and are shown as a breakdown. Whether `supplied reason="lost"` counts as loss is an open modelling point.

**Not supported, so not shown:** *absent where corresponding text survives*, *outside manuscript coverage* and *insufficient evidence*.

**Dating, recorded for later only:**
- HGV gives "Mitte III v.Chr." (notBefore −0275, notAfter −0226, precision low), based on the Zenon archive.
- The year convention is unchecked.
- No timeline work was done.

**Rights:**
- **DDbDP:** CC BY 3.0, as accepted.
- **HGV metadata:** CC BY 3.0 under the idp.data README, with a proposed HGV attribution.
- **Needs review:** showing more HGV fields than task 011 does.

**Cannot cover:**
- several witnesses, and sorting them by date;
- witnesses not covering the passage;
- the three other statuses;
- a siglum and a holding institution;
- a corrector's siglum;
- a mapping to a work's reference scheme;
- the real reader.

**Open points for review:** manifest §8.

**Checked:**
- `checks/line-evidence.js` writes `checks/line-evidence.txt`. It covers:
  - the SHA-256 of every reused copy (all match);
  - the markup of each line;
  - the quoted HGV fields;
  - that no hand, editor, siglum or licence element is present.
- No build, rebuild or browser check was run, because no code changed.

**Decisions at acceptance [R]** (task 027 prompt). These are delegated, scoped choices, not owner approvals. They settle the open points of manifest §8:
- **Reuse:** this documentary papyrus is ONE displayed witness to its own text. It is never a witness of John, and nothing claims that no other copies exist.
- **Label:** *Designation*, with no invented siglum.
- **Lines 4 and 5:** a descriptive breakdown with no single resolved status. It separates:
  - surviving and uncertain text;
  - text supplied by the editor where the papyrus is lost;
  - explicitly lost gaps;
  - illegible gaps.

  Illegibility is not equated with a physical cause. The DOMAIN_MODEL rules are unchanged.
- **Line 6:** an unknown extent of loss begins here; it is not one lost line.
- **Chips:** the source-reported *present* and *loss* chips for lines 1–3 and 6 may be shown with their basis.
- **HGV metadata:** authorized within the already approved isolated local scope, with attribution and source links. The date "Mitte III v.Chr." and a localized gloss are shown as HGV's dating, not as an independently established fact or numeric bounds.
- **Unknown fields:** the repository, holding institution and place read "not recorded in this source", not "unknown" in general.

### 2.26 Witnesses demonstration: one witness of its own text (run 20261027-001, task 027)

**Delivered 2026-10-30. Accepted as the isolated one-witness reader-layout demonstration, with its stated coverage and platform limits** (review in §1, row 027). It implements the isolated *Witnesses* demonstration specified in §2.25 and the [manifest](demo-samples/witness-attestation/MANIFEST.md) (§9 there), under the decisions taken at acceptance (UI_UX_GUIDELINES §12.7 and §12.9; RDR-23, RDR-24, TXH-01, TXH-02, INT-03). **It is one witness of one documentary text only.** It does not complete Acceptance 6b, RDR-23, TXH-01–TXH-05 or M05.

**The page:** `/demo/witness-attestation`, reached only from *Settings › Demonstrations*, after the Parallels one.
- **Labelling:** it is labelled *Demonstration data*. It says:
  - the record is not data of this copy;
  - the papyrus is not a witness of John or of any work in the library;
  - nothing is said about other copies of its text;
  - the reader's own Witnesses section is unchanged.

  Every status is described as reported by the source (DDbDP), not as an examination of the papyrus.
- **Layout:** the reader's. The transcription is the main column. From 1280 px the research panel sits beside it; below that, a bar opens the reader's modal sheet. The same `rtReader` hooks handle the keys, the sheet, its focus and its closing.
- **The text:** the accepted Greek record, through the same SHA-checked asset, provider, parser and renderer as the transcription demonstration. Its lines, notes and legend are the same markup (checked in the browser). The notes keep the corrections and regularizations with both readings; nothing is flattened into one text.
- **Selection:** each edition line is selectable like a reader passage:
  - one Tab stop, with `aria-current` on the selected line;
  - a click, the arrow keys, Home, End, Enter and Space.

  Line 1 is selected first. The selection is not kept in the URL.
- **Line references:** "Edition line N", with a note that the numbers are the edition's, not chapter or verse numbers.
- **The panel** for the selected line:
  - **Context:** the reference, the document (HGV's description, quoted in English) and the transcription (DDbDP).
  - **The *Witnesses* section** (`ResearchSection`): "1 witness". A note says that no other witnesses, and no witnesses that do not cover the line, are listed, and that the page does not say whether any exist.
  - **One entry:**
    - the designation *P.Cair. Zen. 3 59450*;
    - the description;
    - HGV's dating "Mitte III v.Chr." in German, with a localized gloss. It is attributed to HGV with its stated basis, the Zenon archive. No numeric years are shown.
    - the status at the line, with its basis;
    - the reading at the line, by the same renderer, with numbered signs that point to the notes.
- **Status at each line,** read from the markup of the line as shown (the corrected text and the spelling as written):

| Line | Shown |
|---|---|
| 1–3 | The chip *Present in surviving text* (filled circle and text): nothing at the line is marked lost, illegible or supplied |
| 4 | No single status. The breakdown: surviving text with the uncertain φ and ον; text supplied by the editor where the papyrus is lost, ς and ὀ. A note says what was counted: the regularized form's own supplied ὀ is in the notes |
| 5 | No single status. The breakdown: surviving text with the uncertain τ; the supplied ἐν; 3 characters marked lost and not restored; 1 character marked illegible, with "the source gives no cause" |
| 6 | The chip *Physically missing or damaged* (broken circle and text): a loss whose extent the source does not record begins here, so an unknown number of lines is lost from here, not exactly one line. No reading |

- **Actions:**
  - *Open transcription* (the transcription demonstration);
  - *Witness details* (a native disclosure);
  - *External archive: papyri.info* (new tab, `noopener noreferrer`).
- **Witness details:**
  - the designation (no siglum recorded) and the identifiers;
  - the material: Papyrus (HGV);
  - the holding institution and inventory number, and the place of origin: "Not recorded in this source";
  - the scribal hands: not recorded, and no correction is assigned to a hand;
  - the coverage, computed from the lines;
  - other copies: "this source does not say";
  - the transcription, with the file's own licence notice;
  - the HGV attribution, with a link to the pinned record.
- **About this demonstration:** the scope, the two statuses shown and the three not shown, what is not part of it, and the sources and rights.

**Code:**
- `Pages/WitnessDemo.razor` (new): the page.
- `Demonstration/WitnessAttestation.cs` (new):
  - `HgvWitnessRecord`: the HGV wording, verbatim;
  - `LineEvidence`: reads a line's markup into its status or breakdown.
- `Demonstration/TranscriptionIndex.cs`, `Components/TranscriptionNotes.razor` and `Components/TranscriptionLegend.razor` (new): the note numbering, the notes and the legend, moved out of `FragmentaryDemo.razor` so both pages share them.
  - That page renders the same content. Its DOM was recorded before and after in en, uk and ru.
  - The bytes differ, but only by Blazor's component-boundary comments and source-indentation whitespace between tags. With those two set aside, the DOM is identical.
- `wwwroot/js/reader.js`: the sheet's Tab wrapping now skips the content of a closed `<details>`.
  - Current Chrome keeps boxes for that content. A hidden link was therefore taken for the last stop, and Tab left the sheet from *Witness details*.
  - The reader's own sheet has no `<details>` and behaves as before (checked).
- `Pages/Settings.razor`: the sixth demonstration link.
- **Resources:**
  - `DemoText`: 77 `Wd.*` strings in en and 81 in uk and ru (plural forms);
  - `SettingsText`: the link's label.
- `css/app.css`: `.rt-wd-*`: the neutral, outlined chip with `text-primary`, the breakdown, the reading, and the panel's fields stacked.
- **Source kept for reproducibility:** `docs/demo-samples/witness-attestation/source/`:
  - the pinned HGV record, `hgv-1089.xml`;
  - the idp.data README with its licence statement.

  Both are byte-identical to the task 010 evidence copies, with `SHA256SUMS` and `.gitattributes` (`-text`). No existing source byte changed.
- **Not changed:** the reader page, the research panel, the API, the database, the other demonstrations and DOMAIN_MODEL.

**Differences from the manifest's proposal [R]:** the chips show the §17 status names in full rather than §12.7's short chip texts (*Present*, *Lacuna / damaged*), which have no uk or ru glossary entries.

**Checked in a real browser:** 69 of 69 (Chrome 156 on Windows 11, headless), evidence in §5.
- **Source fidelity:**
  - the shipped asset, the pinned source copy and the file the app serves have the provider's SHA-256;
  - the HGV wording on the page is the record's, verbatim;
  - the persisted HGV sources match their SHA-256 values;
  - an independent reading of the XML gives the task 026 findings. The page matches it line by line, for the status, the breakdown and the reading.
- **The journey:** by keyboard, from Settings to the page. Its only request is the local asset.
- **Selection:**
  - by mouse and by keyboard, for lines 1–6;
  - the panel and its announcement follow each selection;
  - the Tab order is checked;
  - the *Witnesses* section and *Witness details* work by keyboard.
- **Notes:** from a marker to its note and back, by mouse and by keyboard.
- **Actions:** the external link opens a new tab to the papyri.info record (aborted, so nothing left the machine). *Open transcription* opens the transcription demonstration, and Back returns.
- **Below 1280 px, at 768 and 360:**
  - the bar opens the sheet with focus on its heading;
  - Tab and Shift+Tab stay inside it, with *Witness details* closed and open;
  - Escape and the close button return focus to the bar;
  - a new selection updates the bar without opening the sheet;
  - widening the window closes the sheet.
- **The real reader's sheet** after the `reader.js` change: Tab and Shift+Tab stay inside, and Escape returns focus.
- **Every label and value** checked in en, uk and ru, light and dark, at 360, 768, 1280 and 1920 px, with line 5 selected (the sheet open below 1280 px):
  - no sideways scroll, overflow or clipping;
  - targets of at least 44 px (the section button and the bar at least 48 px);
  - every text at least 4.5:1 (lowest 4.58 light, 5.15 dark);
  - no untranslated string.
- **Chips, in both themes:** the primary text colour on the neutral page background, with an icon and text; text at least 4.5:1, and a solid outline at least 3:1.
- **Reading sizes, zoom and themes:**
  - reading sizes 16 and 28 px (the panel's reading follows);
  - 200% and 400% zoom, with the sheet open;
  - the system theme follows the operating system;
  - language switching through the app bar survives a reload.
- **Separation:**
  - the catalogue API serves only `synodal-john`;
  - no page except Settings links to the demonstration;
  - Zenon appears only on it and on the transcription demonstration;
  - the real reader's Witnesses section still states that this copy holds no witness data.
- **Regressions:** home, library, traditions, the reader and the five other demonstrations load without errors. No request left the machine except the deliberate, aborted tab, and there was no JavaScript error.

**Limits:**
- **One witness of one documentary text:** not imported data, not the reader's own panel, and not a catalogue work.
- **Unmet multi-witness capabilities, not implemented** (later: LIB-11, TXH-01–TXH-05):
  - several witnesses, and their ordering by dating hypothesis;
  - *Show witnesses not covering this passage*;
  - *absent where corresponding text survives*, *outside manuscript coverage* and *insufficient evidence*;
  - sigla, hands and corrector sigla;
  - images;
  - relationships between witnesses;
  - a timeline;
  - a mapping to a work's reference scheme;
  - witness data in the real reader.
- **The date:** HGV's text only. Its numeric bounds are not shown. Task 028 has since checked their year convention for a separate timeline demonstration (§2.27), and task 029 shows them only there (§2.28); this page is unchanged.
- **Marker clicks:** a click on a note marker also selects that marker's line, because the click reaches the line.
- **Not checked:** headless Chrome on Windows 11 only. No screen reader, no axe scan (the final audit, step 8) and no other browser.
- **Wording:** the uk and ru wording is provisional and goes on the terminology review list (L10N-15).

### 2.27 Timeline demonstration: source and display specification (run 20261027-001, task 028)

**Delivered 2026-10-31. Accepted as preparation, with qualifications** (review in §1, row 028). The required wording corrections were applied to the manifest and to this section in task 029. A proposal with no UI: the [manifest](demo-samples/timeline/MANIFEST.md). It specifies the isolated populated timeline demonstration of step 5b (UI_UX_GUIDELINES §10; TL-01–TL-08) from one already accepted source. **It is not tradition chronology.** It was built in task 029 (§2.28).

**Source.** Only the pinned HGV record 1089 of P.Cair. Zen. 3 59450 (tasks 010, 026 and 027), re-hashed and unchanged. No other object was researched.
- **Supported:**
  - the verbatim "Mitte III v.Chr.";
  - `notBefore="-0275"` and `notAfter="-0226"`;
  - `precision="low"`;
  - HGV's basis note on the Zenon archive.
- **Absent:** an exact date, a certainty, an evidence category, a calendar, other datings, a hypothesis type and a dispute. None is derived or invented.
- **What the bounds are:** the bounds recorded by HGV. All 14 neighbouring records that read "Mitte III v.Chr." record the same ones; that suggests a fixed practice for the phrase, but it is only an inference, since HGV's rule was not sourced. They are not evidence of any particular year for this papyrus.

**Year convention, verified.** HGV's signed years are historical numbering with no year 0: `-0275` is 275 BCE and `-0226` is 226 BCE. In DOMAIN_MODEL §6.10's astronomical years they are −274 and −225. Misreading them as astronomical would shift each by one year.
- **TEI P5 4.12.0 (`att.datable.w3c`):** "-0001 should be used" for 1 BCE, under XML Schema Part 2, Second Edition (2004), which says "There is no year 0".
- **XML Schema 1.1:** it reverses this, so the bare format is version-dependent. TEI settles it.
- **The record's declared EpiDoc 8.13 schema:** it types the attributes as XSD dates.
- **EpiDoc Guidelines 9.8, *Date of origin*** (where EpiDoc's HGV appendix maps HGV's *Datierung*): BCE dates are negative numbers, "NB there is no year "0"".
- **HGV's practice, as a check only:** four neighbouring records with explicit years match historical numbering 4 of 4, and astronomical numbering 0 of 4.
- **Limits:** no calendar is declared, but only years are shown. HGV's rule for normalizing "Mitte" was not consulted.

**Proposed mapping [R]:**
- **The page:** `/demo/timeline`, reached only from Settings and labelled *Demonstration data*.
- **One entry:** a band from 275 to 226 BCE with dashed ends.
  - **Event type:** the date of a surviving witness, with a diamond; never a composition date.
  - **Claim type:** a catalogue dating by HGV.
  - **Date text:** the verbatim phrase and its gloss first, then the localized range, marked approximate.
- **Axis:** linear, 325–176 BCE, with localized era labels.
- **Legend:** only what is drawn.
- **List:** a table, always shown.
- **Interaction:** one keyboard-operable button opens the entry's details. There is no zoom, filter, toggle, *Disputed* indicator or link to a work. (Built in task 029 as a native disclosure below the graphic, with no clickable band: §2.28.)

**It would cover:**
- TL-07 for one entry;
- UX-16;
- parts of TL-02, TL-03, TL-04 and L10N-10.

**It cannot cover:**
- TL-01 and the tradition pages, which keep their no-data state;
- an entry crossing BCE/CE;
- the contrast between points, termini and ranges;
- other event types;
- TL-05, TL-06 and TL-08.

**Points put to review** (manifest §5), all decided as proposed (§1, row 028):
- showing the numeric bounds at all, given the text-only alternative;
- a separate page;
- the classification;
- the window, ticks and table;
- the rights scope for the two further HGV fields.

**Checked:** `checks/year-convention.js` writes `checks/year-convention.txt`, with all 14 quotations found verbatim, the hashes and the 18 neighbouring dates. No build, rebuild or browser check was run, because no code changed. The read-only `scripts/smoke.ps1` passed 29/29, with all 879 verses identical.

### 2.28 Timeline demonstration: one dated papyrus (run 20261027-001, task 029)

**Delivered 2026-10-31. Implemented and desktop-reviewed; narrow-screen verification pending in the audit** (review in §1, row 029). It implements the specification of §2.27 under the decisions of the task 028 review ([manifest](demo-samples/timeline/MANIFEST.md) §3, §5; the build record is manifest §6). UI_UX_GUIDELINES §10; TL-02, TL-03, TL-04, TL-07; UX-16, INT-03. **One entry, not a tradition timeline.** It does not complete TL-01–TL-08, UX-07 or M05.

**The page:** `/demo/timeline`, reached only from *Settings › Demonstrations*, after the Witnesses one.
- **Labelling:** *Demonstration data*. It says the record is not data of this copy, the papyrus is not assigned to a tradition in this library, no connection to any tradition or work is claimed, and the tradition pages are unchanged. The dating is HGV's, not established by this project; no exact year, probability, other event or other dating is shown.
- **Data:** `TimelineDemoProvider`, one static record with no file and no request. It copies `-0275`, `-0226` and `low` as written, and the phrase and basis through the Witnesses demonstration's unchanged `HgvWitnessRecord` constants. `HgvYear` reads the signed years by the verified convention (no year 0) and converts to astronomical years only for the geometry.
- **Legend:** the solid band, the dashed ends and the diamond, each with its meaning in text; the diamond "marks the type of event, not a year". One line names the event types and date forms that are absent.
- **The entry:** the diamond, *P.Cair. Zen. 3 59450* and its event type, *date of a surviving witness: the papyrus*. Then **"Mitte III v.Chr."** (`lang="de"`) with its gloss, and only after it "Bounds recorded by HGV: between 275 and 226 BCE, approximate" (§17 pattern, en/uk/ru).
- **The axis:** an SVG image named by its own description. A linear window 325–176 BCE (150 years), ticks at the start of every 25th year with localized era labels (*BCE*, *до н. е.*, *до н. э.*), and the band from the start of 275 BCE to the end of 226 BCE with a dashed cap at each end. **No diamond and no other mark is placed on the band.** Narrow sections label only every 50 years.
- **Details:** a native `details`/`summary`, the entry's only control: the phrase, the bounds (not an exact date, no probability), the raw attribute values with the conversion note, the basis, event and claim types, HGV attribution with CC BY 3.0 and the pinned record link, and a link to the Witnesses demonstration. The band is not clickable and nothing in the graphic takes focus.
- **Table** (TL-07), always shown: Object, Event, Date, Kind of dating, Source; one row with the same information, including the HGV record link. On narrow screens each cell becomes a labelled stack; explicit roles keep the table semantics.

**Checked** (§5, task 029):
- `dotnet build`: 0 warnings, 0 errors. Only the project's `api` image was rebuilt and its container recreated.
- Real headless Chrome, 54/54. The pinned record was read independently of the app, and the page's text, raw values, band, caps, ticks and table were compared with it. Also: the keyboard journey and Tab order; Enter and Space on the summary and its expanded state in Chrome's accessibility tree; the image's and table's roles and names at 1280 and 360 px; language switching with reloads; en/uk/ru × light/dark × 360/768/1280/1920 (no sideways scroll or overflow, targets ≥ 44 px, text ≥ 4.5:1, band, caps and axis ≥ 3:1); reflow at 640 and 320 px; the system theme; the Witnesses demonstration's unchanged dating; separation (no other page links to it or shows it, the tradition pages keep their no-data state, the catalogue API still serves only `synodal-john`); and no request leaving the machine except the deliberately opened, aborted HGV tab.
- `scripts/smoke.ps1`: 29/29, all 879 verses identical.

**Deviations from the specification** (manifest §6): the native disclosure instead of a button on the lane label and a clickable band; the SVG named by its own title; HGV's description in the table's Object cell rather than the lane label; fewer tick labels on narrow screens.

**Limits:**
- **One entry.** It covers TL-07 for one entry and parts of TL-02 (no year 0, localized era labels), TL-03 (one range with approximate ends, by shape and text) and TL-04 (one event type with its own marker, never a composition date). It does not cover TL-01, TL-05, TL-06, TL-08, an entry crossing BCE/CE, points and termini, other event types or show/hide.
- **Not checked:** headless Chrome on Windows 11 only. No screen reader, no axe scan (the final audit, step 8) and no other browser.
- **Wording:** the uk and ru wording is provisional and goes on the terminology review list (L10N-15).

**Narrow-screen re-check (task 030, Claude's evidence, for review).** This was a new script, not the task 029 one. It ran in headless Chrome 156 at 360 × 800 CSS px with phone emulation (the viewport meta applies) and DPR 2, so each screenshot is 720 px wide for 360 CSS px. Result: 30 of 31 checks passed (§5).
- **Viewport:** the layout viewport is 360 px at scale 1, so the page does not shrink to fit. `scrollWidth` is 360. No element of `<main>` crosses the viewport, the SVG tick labels included, with the details closed or open. A plain 360 px window without phone emulation gives the same result. The longer uk and ru strings were checked for overflow in the dark theme at 360 px only.
- **Values:** the phrase is "Mitte III v.Chr." (`lang="de"`), shown before "Bounds recorded by HGV: between 275 and 226 BCE, approximate." The raw values `-0275`, `-0226` and `low` match the pinned record, and so does the table's Date cell.
- **Geometry:** the band runs from 33.333 % to 66.667 % of the axis. In pixels it starts on the 275 BCE tick and ends on the 225 BCE tick, with a dashed cap on each end. The seven ticks are evenly spaced. At 360 px only the 300, 250 and 200 BCE labels show, each inside the figure. No point mark is drawn.
- **Keyboard:** the heading has focus after load, and the next Tab reaches the summary. Nothing in the graphic takes focus. The summary has a 3 px focus ring and is 72 px high. Chrome reports it as a disclosure: Enter sets it to expanded and Space to collapsed, and focus stays on the summary.
- **Table:** at 360 px the table is drawn as labelled stacks (`display: block`, cells `grid`). Chrome still exposes a table named by its caption, with 2 rows, 5 named column headers, 1 row header and 4 cells. The visible cell labels are `aria-hidden`, so nothing is announced twice.
- **Findings, not fixed here** (§6.3, step 8b). Task 032 addresses all three, accepted (§2.30).
  - **The one failed check, an accessibility finding pending verification (not an established WCAG violation, per the task 030 review):** Chrome's accessibility tree keeps the visible tick labels (at 360 px, "300 BCE", "250 BCE" and "200 BCE") as text inside the `role="img"` graphic. ARIA treats an image's children as presentational, so screen readers may announce only its name, but no screen reader was used to confirm that.
  - **uk text wrap:** at 360 px the era label breaks inside "до н. е." in the table. The resources use ordinary spaces in the uk and ru era labels.
- **The axis ends, explained.** Positions are on a continuous scale, and each tick marks the start of its year. The window runs from the start of 325 BCE to the end of 176 BCE. In BCE numbering 175 BCE follows 176 BCE, so the end of 176 BCE is the same instant as the start of 175 BCE. That is the tick at the right edge, and it is labelled "175 BCE". In the same way, the band covers HGV's years 275 to 226 inclusive, from the start of 275 BCE to the end of 226 BCE. Its right end is therefore the tick labelled "225 BCE".

  The geometry is consistent, and the caption ("each tick marks the start of its year") and the legend ("to the end of the last") state the rule. **A reader may still misread it, though:** where every tick label shows (wider than 40rem, for example 1280 px; `checks/axis-labels-1280.txt`), the band ends visibly at "225 BCE" while all its text says 226 BCE, and the axis ends at "175 BCE" while the caption says "to 176 BCE". At 360 px those three labels are hidden.

  No source date is involved. Reading the year bounds as whole years, through the end of 226 BCE, is the page's stated display convention. HGV states no day or month.

### 2.29 Breadcrumb link targets (run 20261027-001, task 031)

**Delivered 2026-10-31; accepted for G2 by the review of task 031** (§1.1, row 031). Step 8a, gap G2 (§6.3): UI_UX_GUIDELINES §14, "Touch targets at least 44 px". Before this task every breadcrumb link was 19 px high, and "Home" was 38 px wide in English.

**The change:** one shared rule in `wwwroot/css/app.css`, for the reader, both tradition pages and the seven demonstrations.
- `.rt-breadcrumb a` is `inline-flex` with `min-width` and `min-height` of 44 px, its text centred. This is the same pattern as the research panel's version links.
- `.rt-breadcrumb ol` gains `align-items: center`, so the separators, the plain work title and the current page line up with the link text.
- **Unchanged:** the markup, the link semantics, colours and underline, the font size, the separators, the current-page style, the wrapping and the focus ring.

**Effect:**
- **The breadcrumb grows** from 21 px to 44 px high. The content below moves down by about 23 px.
- **English "Home"** sits about 3 px in from the content edge, because its 38 px text is centred in a 44 px box. Wider labels keep their width; for example "Christianity" stays 70.9 px.
- **On narrow screens** the breadcrumb still wraps; the uk and ru reader breadcrumbs take two lines at 360 px. As before, a wrapped line starts with its "›".

**Checked** (§5, task 031). This is Claude's evidence, for review.
- `dotnet build`: 0 warnings, 0 errors. Only the `api` image was rebuilt and its container recreated (`--no-deps`).
- **Real headless Chrome, 240 pages:** 10 routes × en/uk/ru × light/dark × 360/768/1280/1920, with phone emulation at 360 px. The results:
  - every link is at least 44 × 44 CSS px;
  - no link box overlaps another link, a list item or any other focusable element;
  - the links stay `<a href>` with their underline;
  - a "›" separator comes before every later item;
  - exactly one current page, the last item, as text;
  - no horizontal overflow, and the list wraps;
  - each link focused by keyboard shows the 3 px ring, inside the viewport, below the app bar and clipped by no ancestor;
  - the link and separator styles at 1280 px match the record taken before the change.
- **Keyboard and navigation** (en/uk/ru at 1280 and 360 px), 26/26:
  - in the reader, Tab reaches the tradition link with a visible ring. Enter opens `/traditions/christianity` and focuses its H1. Back returns to `/read/synodal-john/6?page=2&passage=John.6.40` with John.6.40 selected;
  - Enter on Home opens `/`, and Enter on Settings in the timeline demonstration opens `/settings`;
  - a click, or a tap at 360 px, 3 px above the Home link's lower edge, below its text, opens `/`.
- **The first matrix run:** its keyboard part failed 6 of 24 checks, because the check opened the reader at `?page=3`. John.6.40 is on page 2 (6.31–6.60), and the reader corrects such a link in place (task 005, `checks/reader-url-probe.txt`). The keyboard part was rerun with the reader's own URL.
- `scripts/smoke.ps1`: 29/29, all 879 verses identical.

**Limits:**
- Headless Chrome on Windows 11 only.
- No screen reader and no automated scan (step 8c).
- uk and ru were measured, but their wording was not reviewed.

### 2.30 Timeline clarity (run 20261027-001, task 032)

**Delivered 2026-10-31; accepted for G3 by the review of task 032** (§1.1, row 032). Step 8b, gap G3 (§6.3): the three task 030 findings on the timeline demonstration (§2.28).

**Unchanged:**
- the source data, the raw HGV values and the approximate 275–226 BCE bounds;
- the date phrase and the provenance;
- the band's and ticks' geometry;
- the routing and the other demonstrations.

**What a reader saw, and what changed:**
- **The axis ends.**
  - Before: the caption said "from 325 BCE to 176 BCE", while the tick at the right edge reads "175 BCE". Both were right, because the end of 176 BCE is the start of 175 BCE, but they looked contradictory.
  - Now the caption and the About text name the window by the same instants as its edge ticks: "from the start of 325 to the start of 175 BCE".
  - The window itself is unchanged: 150 years, and `WindowEnd` stays 176 BCE. The provider only gains `WindowEdge`, the year that starts where the window ends.
- **The band's ends.**
  - Before: the band ended on the "225 BCE" tick, while all its text says 226.
  - Now it has two labels. "Start of 275 BCE" begins at its left dashed cap, and "End of 226 BCE" ends at its right one. They name HGV's recorded years; no tick is relabelled and no date is moved.
  - The labels take a row each, so they never meet. At 360 px each is longer than the band, so they overhang it, but each still begins or ends at its cap. At that width the 275 and 225 tick labels are hidden, so these are the only labels at the band's ends.
  - The graphic is 28 px taller.
- **The image's accessibility.**
  - Before: Chrome's tree exposed all seven tick labels as text inside the `role="img"` graphic. Task 030 found this, and this task repeated it before the change.
  - Now the drawing is in one `aria-hidden` group. The image's own name says what it shows: "Timeline from the start of 325 to the start of 175 BCE … drawn as a band from the start of 275 to the end of 226 BCE with dashed ends for approximate bounds". In Chrome's tree the image now has no child.
  - No screen reader was used, so this is not a screen-reader pass.
- **Era abbreviations.**
  - Before: at 360 px, five uk and five ru era tokens broke across lines (`checks/record-before.json`).
  - Now the timeline's own strings bind each era with no-break spaces, and to its number: "226 BCE", "226 рр. до н. е.", "226 гг. до н. э.". This also covers "до н. е. і н. е." in the About text.
  - The gloss of the date phrase came from the Witnesses demonstration's `Wd.Date.Gloss`, and it broke too ("до / н. е."). The timeline now has its own `Tl.Date.Gloss`, with the same words and no-break spaces, so the Witnesses demonstration stays byte-identical.
  - Source quotations ("Mitte III v.Chr.", the basis) are untouched.

**Files** (in `frontend/ReligionTexts.Web/`):
- `Pages/TimelineDemo.razor`;
- `Demonstration/TimelineDemoProvider.cs`: `HgvYear.FromAstronomical`, which the ticks now use too, and `WindowEdge`;
- `wwwroot/css/app.css`: `.rt-tl-end-label`, in the theme's text colour;
- `Resources/DemoText.resx`, `.uk.resx` and `.ru.resx`:
  - five `Tl.*` strings changed: the caption, the range, the axis year, the image name and the About convention;
  - three added: `Tl.Date.Gloss`, `Tl.Band.Start` and `Tl.Band.End`;
  - also `Tl.About.NotShownValue` in uk and ru.

**Checked** (§5, task 032). This is Claude's evidence, for review.
- `dotnet build`: 0 warnings, 0 errors. Only the `api` image was rebuilt and its container recreated.
- **Before the change:** the caption, the image name and its exposed children, and the era wraps at 360 px. The visible text of the other six demonstrations was also recorded.
- **Real headless Chrome, 24 pages** (en/uk/ru × light/dark × 360/768/1280/1920, phone emulation at 360), 16/16:
  - the phrase, raw values, band data and pixel geometry, date line, table and raw note agree with each other and with the record taken before the change. The band still runs from the 275 BCE tick to the 225 BCE tick, and "176" appears nowhere on the page;
  - the band labels read the recorded bounds and line up with their caps within 3 px (0.0–0.3 px where printed). They sit above the caps at 13 px, with at least 4.5:1 contrast in both themes;
  - no label of the graphic overlaps another or leaves the figure or the viewport, and nothing scrolls sideways. There are 7 tick labels from 768 px and 3 at 360 px;
  - all 280 era tokens outside the graphic use no-break spaces, and none is split across lines;
  - the image is named by its title, exposes no child and holds nothing focusable. The figure is named by its caption, and the table keeps 1 header row, 5 column headers, 1 row header and 4 cells;
  - the visible text of the other six demonstrations is identical in en/uk/ru;
  - keyboard, in en/uk/ru at 1280 and 360 px: the H1 has focus, and Tab reaches the summary with a visible focus. Enter expands and Space collapses it, as Chrome's tree also reports, and focus stays on the summary;
  - no request left the machine, and there was no page error.
- **The first run after the change:** 8/16. All eight failures were the check's own, as a probe on the live page showed:
  - its table comparison counted the missing space before the cell's note block;
  - it spelled two role names in the wrong case;
  - it read the expanded state from Playwright's snapshot, which does not print it.
- `scripts/smoke.ps1`: 29/29, all 879 verses identical.

**Limits:**
- Headless Chrome on Windows 11 only. No screen reader, and no automated scan (step 8c).
- **For review:** at 360 px the two band labels overhang the band. Their edges and their words say which end is which.
- The labels do not repeat "approximate". The dashed caps, the legend and the date line carry it.
- The uk and ru wording stays provisional (L10N-15).
- **Seen, not changed:** the uk and ru raw-value note ends "226 до н. е..", where the era's point meets the sentence's. This was there before the task. The review of task 032 put it on the later localization cleanup (8g).
- `Tl.Date.Gloss` repeats the words of `Wd.Date.Gloss`. They could be merged if the Witnesses demonstration is changed later.

### 2.31 Automated accessibility scan (run 20261027-001, task 033)

**Delivered 2026-10-31; accepted by the review of task 033 as the report-only automated audit, with its stated coverage and manual-check limits. A report only: no code, resource or style changed.**
- The review read the report, the grouped findings, and the scan script and its options. It confirmed that no rule was suppressed, that the routes and states were real and local, and the source evidence for V1 and V2. It did not rerun the 158 scans.
- G1's scan has been run. Accessibility is not signed off, and neither is M05.
- Step 8c, gap G1 (§6.3).
- UI_UX_GUIDELINES §15 sets the target, WCAG 2.2 AA [R], and asks for "an automated checker (axe-based browser tool)" on every screen.
- A clean automated scan is not WCAG conformance. "What it does not show" below lists what remains for the keyboard pass, the screen reader and the reviews.

**The tool:**
- **Version:** axe-core 4.14.0 (MPL-2.0), the npm registry's `latest`, published 2026-10-05.
- **Source:** fetched from registry.npmjs.org with curl and the constant user agent `source-check/1.0`. No npm client was used, and no install script ran. The tarball's sha512 matched the registry's integrity value (`axe-acquisition.txt`).
- **Kept outside the project:** unpacked in the session's scratchpad. The check script injects `axe.min.js` into each page. No project, package file or lock file references it.
- **Runtime:** real headless Chrome 156 on Windows 11, against the running local app and its real catalogue API. Nothing was mocked.

**Rules:**
- axe's `runOnly` tags: `wcag2a`, `wcag2aa`, `wcag21a`, `wcag21aa`, `wcag22aa` and `best-practice`, which gave 91 rules.
- AAA and experimental rules are not included.
- No rule was disabled, and no result was suppressed.

**Matrix: 158 scans, with no scan error.**
- **17 targets:**
  - the 14 `@page` routes: Home, Library, the two tradition pages, the work entry `/works/john/read`, the reader at chapter 1 and with John.6.40 selected, Settings, the seven demonstrations and `/not-found`;
  - plus the reader's missing-version state.
- **en:** every target, light and dark, at 360 and 1280 px (68 scans).
- **uk and ru:**
  - every target at 360 px light (34);
  - Home, Library, the reader with a passage, Settings and the timeline also at 360 px dark and at 1280 px light and dark (30).
- **Expanded states (26 scans):**
  - the drawer open at 360 px (en ×2, uk, ru);
  - the research sheet open at 360 px (en ×2, uk, ru);
  - the language menu open: wide at 1280 px and compact at 360 px, on Home (en ×2) and Settings (uk, ru);
  - the reader's rail widened at 1280 px (en ×2);
  - every `details` opened: on the fragmentary, witness and timeline demonstrations, the reader and the missing-version page, in en light 1280 and en dark 360, plus timeline uk and witness ru.
  - The missing-version page has no disclosure, so its two "details" scans equal its default.
  - With the sheet open, axe scopes the scan to the modal dialog, so those four scans cover the sheet's contents.
- **Readiness:** every scan waited for the page's `lang`, its content (an H1, or the reader's verses), network idle and `document.fonts.ready`. Screenshots confirm each expanded state (`screenshots/`).
- **Shared components:** the app bar, drawer, breadcrumb, footer and language menu are in every route's scans. The research panel's content is scanned both docked (1280 px) and in the sheet (360 px). The other languages change text length and `lang`. So uk and ru cover every route at the narrowest layout, and the five key routes in every theme and width.

**Results.** No violation of `color-contrast`, `target-size`, `html-has-lang` or `valid-lang` anywhere. The violations come from five root causes.

| # | Rule (axe impact; tags) | What and where | Assessment |
|---|---|---|---|
| V1 | `scrollable-region-focusable` (serious; WCAG 2.1.1, 2.1.3, A) | The fragmentary demonstration's raw-XML `<pre data-raw="xml">`, inside its disclosure. It scrolls vertically (1,443 px of content in 448 px at 1280), and it has no `tabindex` and nothing focusable inside. Found in 2 scans, only with the disclosure open | **True.** Chrome 156 lets Tab reach it on its own (`checks/probe-task033.txt`); browsers without keyboard-focusable scrollers may not |
| V2 | `label-content-name-mismatch` (serious; WCAG 2.5.3, A) | The compact language button below 600 px shows "EN", "UK" or "RU", and its name is, for example, "Interface language: English (EN)". On every route at 360 px, in 91 scans | **True by axe 4.14**, which drops parenthesised text before comparing (checked in its source), so "(EN)" does not count. The code is in the name, so WCAG conformance is arguable. Still, a speech-input user who says "EN" depends on it, and the fix is small. The wide button ("English") passes |
| V3 | `region` (moderate; best-practice) | (a) The footer container ("A private local copy on this computer …") is outside every landmark, in 154 scans: all except the open sheet. (b) The open language menu's items, which MudBlazor's popover provider renders at the end of `body`, in 4 scans | (a) **True.** (b) The framework's portal for a short-lived menu; not a WCAG requirement |
| V4 | `landmark-unique` (moderate; best-practice) | The reader has two `nav` landmarks named "Chapter navigation", above and below the text, in 28 scans | **True,** as best practice; not a WCAG failure |

**Incomplete results** (axe could not decide), checked by inspection (`checks/probe-task033.txt`, `checks/probe2-task033.txt`):
- **I1, `aria-prohibited-attr`** (axe: serious; 4.1.2):
  - (a) **The verse number:** the span carries `aria-label` ("Verse 40", "Стих 40", "Вірш 40"), on 840 nodes in 28 reader scans. ARIA 1.2 does not allow a name on a generic element. Chrome still exposes it (`generic "Verse 40"`), but screen readers often ignore such a name while reading, so "Verse" may not be announced. **Treated as a finding.**
  - (b) **The language chip** (`LanguageBadge`, a MudChip `div`): its `aria-label` equals its visible text, "Russian (ru)". This is redundant, with no effect on users.
- **I2, `aria-valid-attr-value` ("controlsWithinPopup")**, for the research button → `#research-sheet` and the language menu → `#menu-list…`. Every referenced id exists in the DOM, and the open menu's list carries it. **No defect.**
- **I3, `aria-allowed-role`:** MudSelect's `<input type="hidden" role="combobox">` in the reader's chapter select. It is not in Chrome's accessibility tree; the visible combobox is named "Chapter". This is framework markup. **No defect.**
- **I4, `color-contrast` undetermined:** the probe's own WCAG computation on the computed colours, light / dark:
  - the timeline's SVG text: tick labels 5.88 / 7.21:1, band labels 15.5 / 12.24:1;
  - the timeline table's HGV link: 4.58 / 6.94:1. Just above 4.5:1 in light;
  - the select values in the reader and Settings: 14.33 / 13.55:1;
  - the reader rail's labels: 10.7–14.33 / 7.78–13.55:1;
  - with the language menu open, the text under the popover, which is an overlay artefact.
  - **All are at least 4.5:1.**

**The small-fix queue for 8d, in priority order, for review.** One task each or grouped as the review decides. No wording or markup in this queue is decided.
1. **V1:** make the raw-XML block reachable by keyboard in every browser: `tabindex="0"` with `role="region"` and a localized name. One element and three strings. **Fixed in task 034 (§2.32), accepted.**
2. **V2:** give the compact language button a name with the visible code outside parentheses, preferably first. The wording is a delegated UI choice (`MainLayout`, Shell resources). **Fixed in task 034 (§2.32), accepted.**
3. **I1a:** replace the verse number's `aria-label` with visually hidden text, so "Verse 40" is announced reliably. The visible number, the layout and the verse text stay unchanged, and the smoke must still find 879 identical verses. The review of task 033 called it a valid semantic finding, for a later reader-only fix. **Fixed in task 035 (§2.33), accepted.**
4. **V3a:** a `footer` landmark around the shell footer. **Fixed in task 036 (§2.34), accepted.**
5. **V4:** distinct names for the two chapter navigations, in en/uk/ru. **Fixed in task 035 (§2.33), accepted.**
6. **I1b:** remove `LanguageBadge`'s redundant `aria-label`. **Fixed in task 036 (§2.34), accepted.**
- **Not proposed:** V3b, MudBlazor's popover outside the landmarks. After the review of task 033 it stays a **documented limitation of the framework's portal, for manual review**. It is neither dismissed nor called compliant. I2–I4 found no defect.

**What the scan does not show:**
- keyboard operation and focus order (8e);
- screen-reader behaviour (D3);
- the contrast of focus rings, non-text marks and states beyond axe's text check;
- 200% zoom and reflow, and reduced motion;
- other browsers (D5) and L10N-11 coverage (D2);
- the name of the native `dialog`: axe's `aria-dialog-name` applies only to explicit roles. Earlier tasks checked the sheet's name in Chrome's accessibility tree.

**Limits:**
- One axe version, in headless Chrome on Windows 11.
- The expanded states were opened by script.
- uk and ru were scanned dark and at 1280 px on five routes only.
- This report is Claude's evidence, for review.

### 2.32 Keyboard-reachable raw XML and the compact language button's name (run 20261027-001, task 034)

**Delivered 2026-10-31; accepted for V1 and V2 by the review of task 034.**
- The review read the report and the source markup, and checked the live pages:
  - on the fragmentary page, Enter opens the raw XML;
  - Tab focuses the `pre`, a region named by `demo-raw-title`;
  - PageDown scrolls it from 0 to 392 with the focus ring visible;
  - Tab leaves to "Back to Settings";
  - the compact button's DOM name is "EN, interface language: English".
- Its own smoke passed 29/29, with all 879 verses identical.
- The localized and mobile matrix and the axe rerun remain Claude's evidence; the review did not repeat them. No screen reader was used, and nothing is signed off.
- Step 8d, the first two items of the §2.31 queue: V1 and V2.
- The rest of the queue (I1a, V3a, V4, I1b) is untouched, and V3b stays a documented limitation.

**V1: the fragmentary demonstration's raw XML** (`FragmentaryDemo.razor`). The scrolling `<pre>` inside the "Unmodified source XML" disclosure now has:
- `tabindex="0"`;
- `role="region"`;
- `aria-labelledby` pointing to the summary's own text (`id="demo-raw-title"`). So its name is the visible, already localized heading, and no new string was added.

What did not change:
- the text, the class, the styling and the disclosure;
- while the disclosure is closed, its content is not rendered, so the block takes no focus.

**V2: the compact language button** (`MainLayout.razor`, below 600 px). Its name now starts with the code it shows, followed by a localized description. It comes from a new format string, `Shell.Language.CompactLabel`, in en/uk/ru:
- en: "EN, interface language: English" (was "Interface language: English (EN)");
- uk: "UK, мова інтерфейсу: Українська";
- ru: "RU, язык интерфейса: Русский".

Unchanged:
- the visible label, the icon and the title;
- the wide button, still "Interface language: English";
- the menu.

The wording is a delegated UI choice; the uk and ru wording stays provisional (L10N-15).

**Before and after, real Chrome** (`checks/v1v2-task034.js`): the same script before the change and after it, in en/uk/ru × light/dark × 360/1280 (12 combinations each).

V1:
- **Before:** Chrome 156 already let Tab reach the block, but as an unnamed generic element with only Chrome's own 1 px focus outline.
- **After, 12/12:**
  - Tab from the summary reaches the open block, which Chrome exposes as `region` named by the summary, for example "Незмінений XML джерела";
  - it shows the app's 3 px accent focus ring;
  - ArrowDown, PageDown, End and Home scroll it (0 → 40 → 80 → 120 → 512 → end → 0 at 360 px) while focus stays on it;
  - Tab leaves to "Back to Settings", Shift+Tab returns to it, then to the summary;
  - closed, Tab goes from the summary to "Back to Settings", and the block is not in the accessibility tree;
  - the shown text equals the published copy the page links to, character for character (3,964 characters, same SHA-256 before and after).

V2:
- **Before:** the compact name kept the code only in parentheses, in 6 of 6 combinations.
- **After:** it starts with the visible code in 6/6. In Chrome's accessibility tree it is a `button` with exactly that name. After a keyboard language change and a reload, the new name also starts with the new code.
- **In all 12 combinations, unchanged from before:**
  - the wide button's name;
  - the menu (`aria-haspopup="menu"`, three `menuitemradio` items, exactly one `aria-checked="true"`);
  - Escape closes the menu and returns focus to the button;
  - a keyboard choice applies the language, stores it and keeps it after a reload.

**Pictures:** the 12 unfocused pictures of the open disclosure and the 12 app-bar pictures are byte-identical before and after. Only the focused pictures differ, by the focus ring (`screenshots/`).

**axe rerun:** the same axe-core 4.14.0 file, tags, options and state openers as task 033, on the affected states only. It ran 59 scans, with no error and no request leaving the machine (`checks/axe-rescan-task034.js`, `raw/`, `axe-compare.txt`).
- **Fragmentary demonstration:**
  - all six task 033 combinations;
  - with the disclosure open: the two task 033 combinations, plus uk and ru.
- **Every route** in en at 360 px light.
- **The key routes** at 360 px in en dark and in uk and ru, light and dark.
- **Open menus and drawer:** the open compact and wide menus, and the drawer open.
- **Wide default:** two at 1280 px.

**axe results:**
- `label-content-name-mismatch`: 50 → 0 among the compared scans; it now passes in all 59.
- `scrollable-region-focusable`: 2 → 0; it passes in the four open-disclosure scans.
- Every other rule's affected-element count, violations and incomplete results alike, is the same as in task 033's scan of the same id.
- The remaining findings stay as recorded: V3a and V3b (`region`), V4 (`landmark-unique`) and I1a (`aria-prohibited-attr`). No rule was suppressed and nothing was hidden.

**Not shown:**
- No screen reader was used. Chrome's accessibility tree and axe show the names and roles, not what NVDA or another reader announces (D3).
- Only Chrome 156 on Windows 11; no other browser (D5).
- The uk and ru wording is provisional.

### 2.33 The reader's verse numbers and chapter navigations (run 20261027-001, task 035)

**Delivered 2026-10-31; accepted for I1a and V4 by the review of task 035.**
- The review read the report and the reader markup, and checked the live reader:
  - the two navigation names are distinct;
  - the generic number span has no `aria-label`;
  - the hidden label is localized and the visible digits are `aria-hidden`;
  - ArrowDown selects John 6:41 and updates the URL.
- Its own smoke passed 29/29, with all 879 verses exact.
- The full matrix, the copy checks and the axe rerun remain Claude's evidence. No screen reader was used, and nothing is signed off.
- The review asked that later checks not overwrite the user's clipboard: they must use an isolated clipboard, or save and restore it without recording its contents. The hidden text matched by find in page stays a known limitation.
- Step 8d: I1a and V4 of the §2.31 queue, both in `Reader.razor`.
- V3a (footer), I1b (language chip) and V3b (menu portal) are untouched and stay queued as recorded.

**I1a: the verse number.**
- **Before:** `<span class="rt-verse-number" aria-label="Verse 40" lang="en">40</span>`, a name on a generic element, which ARIA 1.2 does not allow. In Chrome's accessibility tree the paragraph's text began with "40". "Verse 40" was only the name of a generic node, which screen readers often ignore.
- **Now:** `<span class="rt-verse-number" lang="en"><span class="rt-visually-hidden">Verse 40</span><span aria-hidden="true">40</span></span>`.
  - The label is real text in the interface language, from the existing `Reader.Verse` string ("Verse 40", "Вірш 40", "Стих 40"), hidden only visually by the app's `rt-visually-hidden` class.
  - The visible digits are hidden from assistive technology, so the accessible reading has the number once.
- No new role, no tab stop and no new string.
- The number span keeps its `user-select: none`. Both of its parts inherit it, so copying still takes the verse text only.

**V4: the two chapter navigations.**
- The top one keeps "Chapter navigation". It holds the previous and next buttons, the chapter select and "Chapter N of M".
- The bottom one, after the text, is now "Chapter navigation after the text" / "Навігація розділами після тексту" / "Навигация по главам после текста", a new string `Reader.ChapterNavigationAfter`.
- Links and targets are unchanged.
- The wording is a delegated UI choice. The uk and ru wording stays provisional (L10N-15).

**Before and after, real Chrome** (`checks/reader-task035.js`, run before and after the change):
- **Setup:** `/read/synodal-john/6?page=2&passage=John.6.40`, in en/uk/ru × light/dark × 360/1280. That is 12 combinations, each with 30 verses (John 6:31–60).

All 12 combinations pass after the change.
- **Semantics:**
  - No verse number has an `aria-label`.
  - In Chrome's accessibility tree each paragraph reads "Verse N" (in the interface language), then the verse text. The bare number is not there, and the paragraph contains no named generic node.
  - The hidden label equals the old `aria-label` word for word.
  - The navigation landmarks are "Breadcrumb", "Chapter navigation", "Chapter navigation after the text" and "Pages of this chapter" (and their uk and ru forms).
- **Unchanged from before:**
  - The text matches the API's page: every verse's text, number and key, with the text equal character for character.
  - Ids, passage keys, visible numbers, and the box of every verse and every visible number.
  - Selection state: `aria-current="true"` and the single Tab stop on John 6:40.
  - Keyboard selection: ArrowDown, End, Home, ArrowDown and Enter move the selection and focus, and replace the URL without adding history.
  - Clicking a verse selects it.
  - The research panel at 1280 px shows the selected verse.
  - At 360 px, the research sheet opens by keyboard with focus inside; Escape closes it and returns focus to its button.
  - Next chapter (bottom) and previous chapter (top) lead to chapters 7 and 5, and Back returns to chapter 6, page 2, with John 6:40 selected.
  - Copying, both a triple click on John 6:40 and a selection over John 6:40–41 followed by Ctrl+C, gives the same clipboard text: the verse text without numbers.
- **Pictures:** 36 before/after pairs are byte-identical: the reading area and both chapter navigations, in all 12 combinations.

**axe rerun:**
- **Setup:** the same axe-core 4.14.0 file, tags, options and state openers, on every reader scan of task 033. That is 32 scans:
  - the selected-passage page in all its 12 combinations;
  - the chapter-1 page and the work entry in six each;
  - the research sheet open at 360 px in four;
  - the open disclosure and the widened rail in two each.
- 0 errors, and no request left the machine (`checks/axe-rescan-task035.js`, `raw/`, `axe-compare.txt`).
- Each scan is compared with task 034's result of the same id where task 034 scanned it, otherwise with task 033's.

**axe results:**
- `landmark-unique` went from 1 to 0 in 28 scans and passes in all 32.
- The `aria-prohibited-attr` incomplete result went from 31 to 1 at 360 px and from 32 to 2 at 1280 px. The 30 verse numbers on the page are gone. The remaining nodes, 45 in all, are the language chip `LanguageBadge` (I1b), still queued.
- Where the comparison is with task 033, `label-content-name-mismatch` also went from 1 to 0 in 7 scans: that is task 034's V2 fix.
- Every other rule's affected-element count is unchanged, including `region` (V3a), `aria-allowed-role`, `aria-valid-attr-value` and `color-contrast` (incomplete). No rule was suppressed and no verse content was hidden.

**Not shown:**
- No screen reader was used. The accessibility tree shows "Verse 40" as text before the verse, but not how NVDA or another reader speaks it, or whether it pauses between the label and the verse (D3).
- Only Chrome 156 on Windows 11 (D5).
- Find in page now also matches the hidden "Verse N" text.
- The copy checks went through headless Chrome's clipboard, which on Windows may be the system clipboard, so they may have replaced its contents. Later checks avoid this (see the review note above).

### 2.34 The footer landmark and the language chip (run 20261027-001, task 036)

**Delivered 2026-10-31; accepted for V3a and I1b** (review in §1.1).
- Step 8d: V3a and I1b, the last two items of the §2.31 queue.
- V3b, the open language menu's items outside the landmarks, stays **pending manual review**. Its `region` result is not taken as a WCAG failure, nor its absence elsewhere as compliance.

**V3a: the footer** (`MainLayout.razor`).
- **Before:** the notice "A private local copy on this computer …" sat in a plain container after `main`, outside every landmark.
- **Now:** the same container is wrapped in a `footer`. It stays in the same place, outside `main` and outside every sectioning element, so it is the page's one `contentinfo` landmark.
- No style targets the wrapper. The text, divider, spacing and colours are unchanged.

**I1b: the language chip** (`LanguageBadge.razor`).
- **Before:** MudChip's generic `div` had an `aria-label` equal to its visible text, for example "Russian (ru)". ARIA 1.2 does not allow that.
- **Now:** the `aria-label` is removed. Assistive technology reads the visible text, the localized language name with its BCP 47 tag. The chip's icon stays `aria-hidden`.
- Unchanged: the chip's `tabindex` (MudBlazor's `-1`, not a Tab stop), its colours and its box.
- Where it appears: the reader's header, the research panel and sheet, and the text cards on the Library and tradition pages.

**Before and after, real Chrome** (`checks/shell-task036.js`, run before and after the change, never touching the clipboard):
- **Pages:** Home, Library, the reader at John 6:40, and the fragmentary demonstration.
- **Combinations:** en/uk/ru × light/dark × 360/1280, which is 48 page loads.
- **Results:** 11 checks, each 48/48 after the change:
  - **Footer landmark:** one `footer` and one `contentinfo` in Chrome's accessibility tree, after `main` and outside every sectioning element. Its text equals the notice. Before: none.
  - **Chips:** no chip carries `aria-label`. In the accessibility tree each displayed chip is an unnamed generic whose text is the visible text, for example "Російська (ru)". Before: named generics.
  - **No overflow:** no horizontal overflow.
  - **Unchanged from before:**
    - the boxes of `main`, the footer container, its notice and its divider, and the page height;
    - the notice's text, colour, background and font;
    - every chip's text, `tabindex`, language, icon state, box and colours;
    - the first 45 Tab stops of each page;
    - every other landmark.
- **Pictures:** 72 before/after pairs are byte-identical: the footer on every page load, and the first chip where one is shown.

**axe, before and after:**
- **Setup:** the same axe-core 4.14.0 file, tags and options. The same 60 scans were run just before the change (`axe-before/`) and after it (`axe-after/`):
  - every route in en at 1280 px light and 360 px dark;
  - Library, the Christianity page and the three reader pages in uk and ru;
  - the research sheet, the drawer, the compact and wide language menus, the widened rail, and two open disclosures.
- 0 errors, and no request left the machine.
- **Results:**
  - `region` went from 1 to 0 in 52 scans. In the four open-menu scans it went from 4 to 3: the footer is fixed, and the three menu items remain (V3b).
  - The `aria-prohibited-attr` incomplete result went to 0 in all 29 scans that had it. No node is left.
  - `landmark-contentinfo-is-top-level` and `landmark-no-duplicate-contentinfo` pass wherever they apply (56 scans; the four open-sheet scans are scoped to the dialog).
  - No other rule's count changed.
  - In these 60 scans, the only violation left is V3b's `region` in the four open-menu scans. The incomplete results recorded in §2.31 (I2–I4) remain as they were.
  - No rule was suppressed and no content was hidden.

**The §2.31 queue now:**
- V1, V2, I1a and V4 are fixed and accepted.
- V3a and I1b are fixed in this task, accepted.
- V3b is pending manual review.
- No other automated finding is queued.

**Not shown:**
- No screen reader was used (D3).
- Only Chrome 156 on Windows 11 (D5).
- The keyboard and journey audit (8e, now §2.35) and the responsive audit (8f) were not part of this task.

### 2.35 Keyboard, focus, contrast and journeys audit (run 20261027-001, tasks 037 and 038)

**Delivered 2026-11-01; accepted as the recovery and report-only audit, not as final acceptance** (review in §1.1). Step 8e, report only: no application code, build, image or service changed.
- Task 037 ran the checks on 2026-10-31. Its worker disconnected before reporting, and the Bridge reconciled the task as blocked, with execution uncertain.
- Task 038 inspected that evidence, kept all of it, and completed only the missing parts. Nothing was replayed blindly, and none of task 037's work counts as reviewed.
- Task 037 changed no project file. On 2026-11-01 all 262 baseline hashes and the git status matched its baseline, and no file outside `data/` was newer. The api container was the same as during task 037: container `96f6a2927af0`, image `b3a88df45e15` (task 038 first gave the container ID as the image's; corrected in task 039).

**Task 037's evidence** (`data/verification/20261027-001/task-037/checks/`):

| Evidence | Status |
|---|---|
| `sweep.txt`/`.json`, final run | Complete, used. 64 Tab sweeps: 16 routes × en light 360 and 1280, uk dark 360, ru dark 1280; 973 stops |
| `contrast.txt`/`.json` | Complete and used, except one state that ended in ERROR; task 038 measured it |
| `journeys.txt`/`.json`, final run | Complete, used. 38 runs, 180 scripted checks, all passed, with the key sequences, outcomes and 28 screenshots |
| `axe-open-lists/` | Complete, used: 6 scans of open select lists. Task 038 settled the results axe left undetermined |
| `sweep.run1.*`, `run1/`, `reverse-debug.*` | Superseded first runs, not used. The first sweep compared the Shift+Tab order wrongly and missed indicators drawn on pseudo-elements and outlined borders; `reverse-debug.txt` is the diagnosis. The first journeys run stopped on script errors (timeouts, a type error) and recorded one false failure, explained below |

**Completed by task 038** (`data/verification/20261027-001/task-038/checks/`). All read only, in real headless Chrome 156 against the running app; no request left the machine and the clipboard was not used.
1. **J-11 text fidelity.** The superseded run recorded "FAIL the religious text is unchanged (2834 characters compared)", the final run "PASS (2624)".
   - `j11-text.txt` shows that the 210 characters are the visually hidden verse labels ("Вірш 31"…). They are interface text since task 035 (§2.33) and follow the UI language.
   - Without them, the 30 verses of John 6:31–60 are identical in en, uk and ru, and each verse's text equals the API text: 30/30 in each language. Not a defect.
2. **The Witnesses demonstration with "Witness details" open**, where task 037's click had timed out: measured in light and dark at 1280 px (`contrast-witness.txt`). No text below its threshold, none undecided. The click worked this time, so the cause of the earlier timeout is unknown.
3. **A method limit** (`witness-details.txt`): Chrome 156 gives the text inside a closed `details` element layout boxes. So task 037's contrast filter already measured disclosure content while it was closed, with the same colours. Its "disclosures open" rows repeat the closed rows rather than adding coverage. `checkVisibility` confirms that the content is painted only when open.
4. **axe's undetermined results on the open lists** (`combobox-ax.txt`):
   - Every `aria-controls` and `aria-activedescendant` target exists, closed and open: the chapter select, both Settings selects and the research-sheet button.
   - The chapter select's second `role="combobox"` is MudSelect's `input type="hidden"`, which is absent from the accessibility tree. The tree has one combobox per select.
   - The `color-contrast` results are covered by the measured open lists (below).
   - The `target-size` result (Settings, ru dark 360) is the second select partly covered by the open list, not a target defect.

**Coverage:**
- Every route and demonstration, in en/uk/ru, light and dark, at 360 and 1280 px, and at 768 for the drawer, J-03 and the chapter list.
- Real key presses throughout. Programmatic focus is never counted as a keyboard pass.
- **Tab sweeps (64):**
  - Every cycle closes, so there is no trap.
  - Shift+Tab reverses the order exactly where it was checked (32/32, en).
  - After load, focus is on the page's H1.
  - Every Tab stop shows a visible indicator.
- **Journeys:**
  - J-01 (three runs).
  - J-03 layout (en light 1280, uk dark 360, ru light 768).
  - J-11.
  - J-15: uk-UA, de-DE, pl-PL and ru-RU, with the locale and colour scheme emulated by the browser, not changed in the OS.
  - J-18 (two runs).
  - The skip link.
  - The navigation drawer at 360 and 768 px: Enter opens it with focus inside, Escape closes it and returns focus, and Tab past its end closes it.
  - The rail toggle, the compact and wide language menus (V3b), the Settings selects and radios, and the chapter select.
  - The research sheet (Tab and Shift+Tab stay inside, Escape returns focus to its button) and the section disclosures.
  - "About this text", the raw-XML region, and the note jumps on two demonstrations.
  - Every control in `main` on the other demonstrations, the missing-version page and Not found.
- **Contrast:**
  - 64 states (task 037) and 4 (task 038), with 4,228 and 812 text elements: **no text below 4.5:1 (3:1 for large text), and none undecided.**
  - The focus ring: 4.31–4.96:1 in light, 6.28–6.94:1 in dark.
  - The required non-text marks pass: the input boundaries (3.47:1 light, 3.69:1 dark), the selected-passage marker (4.63 and 7.78:1), the icons of icon-only buttons (at least 5.44:1), the timeline axis and ticks (at least 5.88:1), and the radio marks, the current page and the current navigation item (at least 7.78:1).

**Findings**

A measured failure against §15:
- **K1, the keyboard position in open select lists (P1).** This affects the chapter list and both Settings lists.
  - Focus stays on the combobox (`aria-activedescendant`). The option reached by the arrow keys is marked only by a background tint of 1.11:1 in both themes (light `#F2F3F4` on `#FFFFFF`, dark `#252D31` on `#1E2428`).
  - That is below §15's 3:1 for focus indicators and non-text marks, so a sighted keyboard user can hardly see the position.
  - Once the highlight moves, the current value's option has no visible mark; the field still shows the value.
  - Evidence: the "select list open" rows of `contrast.txt`, and `j-settings-language-list-*.png` and `j-chapter-list-*.png`.

A measured deviation from §15 that still meets WCAG AA:
- **K2, focused selects (P2).** On focus, the three MudSelects show MudBlazor's outlined border (1 px becomes 2 px, darker) instead of the accent outline that every other control shows (3 px here). This accounts for all 12 sweeps with findings.
  - The settled border is clearly visible: 10.7:1 (light) and 7.78:1 (dark) against the page.
  - It differs from the resting border by only 3.09:1 and 2.11:1.
  - The colours in the sweep vary because the border animates; the settled values are in `contrast.txt`.

Keyboard observations:
- **K3, the page buttons (P3).** Enter on "Page 2" opens page 2, but focus stays on the same element, which is now "Page 1"; a second Enter returns to page 1. Focus is not lost (J-03 at 1280 and 360 px).
- **The language menu, the keyboard part of V3b: works as expected.**
  - The button is a menu button whose name contains its visible text (the compact name starts with the code).
  - Enter or Space opens the menu with focus on the first item. It has three `menuitemradio` items in their native names, exactly one checked, and the arrow keys wrap.
  - Enter on an item changes the language, keeps the route, stores the choice and puts focus back on the button after the reload. Escape closes the menu and returns focus.
  - Two differences from the ARIA menu pattern are recorded, not proposed for change. Home does not move to the first item (the pattern requires Home and End only when the arrows do not wrap). Tab with the menu open closes it and leaves focus on the button instead of moving on; there is no trap.
- **By design, not findings:**
  - Headings and `main` show no ring when they receive programmatic focus (after navigation, when the sheet opens, from the skip link). The next Tab continues from there.
  - Escape does not collapse the docked rail, which is not a drawer.

The framework's portal (best practice, not WCAG failures):
- **V3b:** axe's `region` result covers the language menu and also the open listbox of every select (all 6 open-list scans). MudBlazor's popover provider renders them at the end of `body`, outside the landmarks. The root cause is the same. V3b stays **pending manual review**, neither dismissed nor called compliant.
- The open listboxes have no accessible name in Chrome's accessibility tree. What a screen reader announces is not known (D3).

Non-text marks below 3:1 that §15 does not require, because text or another mark also carries the state:
- the tradition-card borders (1.23:1 light, 1.52:1 dark);
- the outlined-button and page-button borders (1.31, 1.42:1);
- the selected passage's tint (1.10, 1.38:1); its marker passes;
- the menu item's focus background (1.08, 1.12:1); the item also has the accent ring.

**Proposed small-fix queue, in priority order.** These are recommendations for the review to accept, reorder or reject. No wording, markup or CSS is decided, and none needs an owner decision. V3b stays for manual review.
1. **K1:** make the keyboard position in open select lists meet 3:1, for example with the accent outline inset on the highlighted option, and keep the current value visibly marked. Theme CSS only. **Fixed in task 039 (§2.36), accepted.**
2. **K2:** give focused selects the shared accent outline, or document the framework border as a delegated exception. **Fixed in task 039 (§2.36), accepted.**
3. **K3:** after a page change, put focus on the current-page button. **Task 040 (§2.37) did so, reviewed as a partial improvement: that button is out of view. Task 041 (§2.38, accepted for the scoped fix) moves focus to the page line at the start of the text instead.**

**Not shown:**
- No screen reader was used (D3).
- Only Chrome 156 on Windows 11 (D5).
- Devanagari and RTL numerals are not covered (D2).
- 1920 px and the full responsive review belong to 8f.
- Zoom, reflow and reduced motion were not part of 8e.
- Task 037's evidence is a worker's evidence, inspected and completed by task 038. It has not been independently reviewed.

### 2.36 Select focus and list marks (run 20261027-001, task 039)

**Delivered 2026-11-01; accepted** (review in §1.1).
- K1 and K2 of the §2.35 queue, for the reader's chapter select and the two Settings selects.
- K3 (focus after a page change, fixed in task 040, §2.37) and V3b stay open.

**The change** (`wwwroot/css/app.css` only; no Razor, resource, ARIA or behaviour change). These are delegated UI choices [R], not owner decisions.
- **K2, the focused select:**
  - MudBlazor sets `outline: 0` on the focused input slot, which outranked the shared focus ring.
  - The shared accent ring (3 px, offset 2 px) is now drawn around the whole outlined field while its input has keyboard focus (`:has(.mud-input-slot:focus-visible)`). MudBlazor's thicker border stays.
  - Focus stays on the select while its list is open, so the ring stays too.
- **K1, the open list:**
  - MudBlazor marks the keyboard position (`aria-activedescendant`) with `.mud-selected-item` and a 1.11:1 tint. That option now also gets a 2 px accent ring inside its edge.
  - The current value (`aria-selected="true"`) had no mark once the position moved. It now gets a 3 px primary marker on its leading edge and semibold text, like a selected passage (§2.6).
  - The two marks differ in shape and weight, not only in colour, and both show when they fall on the same option.
- **Scope:** options in popovers (`.mud-popover .mud-list-item[role="option"]`). The three selects are the app's only listboxes. The language menu's items are `menuitemradio` and are unchanged.

**The listbox's name** (noted in §2.35): MudSelect 9.11 has no supported parameter that names its popup listbox, only `PopoverClass` and `ListClass`. So it stays unnamed in Chrome's accessibility tree; no script workaround was added. What a screen reader announces is unknown (D3).

**Checked before and after, real Chrome 156** (`checks/selects-task039.js`, keyboard only, fresh browser contexts, no clipboard use, no external request):
- **Matrix:** 3 selects × 6 combinations (en light 1280, en dark 360, uk light 360, uk dark 1280, ru light 1280, ru dark 360), so 18 runs in each phase, with 0 errors.
- **Keys:** Tab to the select; Enter opens the list; ArrowDown twice (ArrowUp at the end of a list); Escape; then Enter, an arrow and Enter to choose.
- **After the change** (before it in brackets):
  - The ring around the focused field: 18/18, 4.58–6.94:1 against the page (no outline in 18/18).
  - The keyboard position: a 2 px accent ring, at least 4.47:1 against the option and 4.96:1 against the list (only the tint, 1.11:1).
  - The current value once the position has moved: the leading marker, at least 7.03:1 against the option, and semibold text (no mark in 18/18). On the same option as the position: at least 6.31:1.
  - Unchanged in 18/18:
    - Escape closes the list, keeps focus on the select and leaves the value and the URL as they were.
    - The keyboard choice selects the same option with the same result: the chapter route; the reload with the stored interface language; the stored language of texts. Focus ends in the same place.
    - Chrome's accessibility tree shows the same listbox, the same options and one selected option.
- `checks/marks-task039.js`: the current value's text is semibold (600), the others 400. Its screenshots show both marks together (`after-marks-*.png`).
- **Screenshots:** `before-` and `after-*-focus.png` and `*-list.png` for all 18 runs.
- **axe** (4.14.0, task 033's tags, no suppression) on every open list after the arrow keys, before and after: identical in 18/18. Still reported: `region` (V3b, the popover portal), and the undetermined `aria-allowed-role`, `aria-valid-attr-value` and `color-contrast` results that §2.35 settled by inspection and measurement.
- **Build:** 0 warnings, 0 errors. The api image was rebuilt and only its container recreated.
- **Smoke:** 29/29, all 879 verses identical.

**Not shown:**
- No screen reader was used (D3).
- Only Chrome 156 on Windows 11 (D5).
- Pointer and touch use of the lists was not rechecked.
- 768 and 1920 px belong to 8f.

### 2.37 Focus after a page change (run 20261027-001, task 040)

**Delivered 2026-11-01; reviewed as a partial improvement, not final acceptance** (review in §1.1). Its focus destination, the current page's button, is replaced by task 041 (§2.38); the trigger and the no-steal rule below stay.
- K3 of the §2.35 queue: the reader's page buttons.
- Still open: V3b, the unnamed select list (§2.36) and D2, D3 and D5.

**The cause.** MudPagination keeps its buttons while the page changes and reuses them:
- **Pressed page button:** it then stands for another page. Enter on "Page 2" left focus on a button named "Page 1", and a second Enter returned to page 1.
- **Current page's button:** it is replaced whenever the page changes. Focus on it drops to the body, for example on Back once focus is there.
- **Previous and Next:** they are disabled at the first or last page, which also dropped focus to the body (6/6 before the fix, for both).

**The change** (`Pages/Reader.razor`, `wwwroot/js/reader.js`). No CSS, resource, ARIA or visible markup changed; the pager's `<nav>` only gets Blazor's element reference. These are delegated UI choices [R].
- **The current page's button:**
  - Applies after a page change within a chapter, from the page buttons, Back or Forward, once the buttons show the new page.
  - Focus that is in the page buttons, or was dropped from them, goes to the current page's button (`aria-current="page"`).
  - That button is named "Current page 2", "Поточна сторінка 2" or "Текущая страница 2".
- **Previous and Next** keep focus after their own press while they stay enabled (MudPagination's `ControlButtonClicked`), so they can be pressed again.
- **Focus elsewhere is left alone.** The browser drops focus from a replaced or disabled button without a focus event, so `reader.js` notes whether the last focus or press was in the page buttons.
- **No scrolling:** focus moves without scrolling. The new page is still shown from its top, as before.

**Checked before and after, real Chrome 156:**
- **Script:** `checks/pager-task040.js`; comparison `checks/compare-task040.js` → `compare.txt`.
- **Setup:** John 6, which has three pages. Six combinations: en light 1280, en dark 360, uk light 360, uk dark 1280, ru light 1280 and ru dark 360. Fresh contexts, no clipboard use, no external request.
- **Page buttons, by keyboard:**
  - Enter on "Page 2": before, focus was on the reused button for page 1. After, it is on "Current page 2" with the accent ring (4.58:1 light, 6.94:1 dark), 6/6.
  - A second Enter: before, it returned to page 1. After, it stays on page 2, 6/6.
- **Previous and Next:** while still enabled, they keep focus, before and after. At the last or first page, focus was on the body before; after, it is on the current page's button with the ring, 6/6.
- **Tab order:** Tab ×3 and then Shift+Tab ×3 return to the same button, 6/6. The stops are the remaining page buttons, then the chapter navigation after the text. No trap and no extra stop; disabled Previous or Next is skipped, as before.
- **Back and Forward:**
  - URL, page, selection and history are as before.
  - With focus in the page buttons: before, focus was on a reused button for another page. After, it is on the current page's button, 6/6.
  - With focus on a passage: Back replaces the passage and the browser puts focus on the body. It is not moved into the page buttons, 6/6. This step is in the after run only; it was added to the script after the before run.
- **Not a page change:** ArrowDown on the selected passage after a page change keeps focus with the passages, 6/6.
- **Pointer** (mouse at 1280 px, touch at 360 px): URL, selection and the scroll to the top are unchanged. Focus is on the current page's button without the keyboard ring (`:focus-visible` false), 6/6.
- **Unchanged:** in all 90 compared steps, the URL, the page, the selected and first passage, the scroll position and the history entries per flow.
- **Build:** 0 warnings, 0 errors.
- **Image:** the api image was rebuilt twice, the second time with Back and Forward included. Only its container was recreated. The final checks ran on the second image.
- **Smoke:** 29/29, all 879 verses identical.

**Limits:**
- **Focus out of view:** after a page change by keyboard, the view is at the top of the new page, so the focused button below the text is out of view. Tab or Shift+Tab brings the next stop into view, uncovered (6/6). This was already the case before the fix. Whether keyboard use should scroll differently is a review choice.
- **Not checked:**
  - no screen reader was used (D3);
  - only Chrome 156 was used (D5);
  - axe was not rerun, because no markup or ARIA changed;
  - 768 and 1920 px belong to 8f.

### 2.38 Focus in view after a page change (run 20261027-001, task 041)

**Delivered 2026-11-01; accepted for the scoped keyboard pagination fix** (review in §1.1, row 041).
- **The problem** (task 040's review): after a keyboard page change, focus was on the current page's button. The page had scrolled to its top, so that button was 1,300–4,300 px below the window. At 360 × 640 px even the first verse was out of view at the top of the page.

**The change** (`Pages/Reader.razor`, `wwwroot/js/reader.js`, `wwwroot/css/app.css`). These are delegated UI choices [R].
- **The page line takes focus.** The line "Page 2 of 3" / "Сторінка 2 з 3" / "Страница 2 из 3" at the start of the text is focusable by script (`id="reader-page-line"`, `tabindex="-1"`; not a Tab stop).
  - It names the page reached, in the interface language.
  - Tab continues from it to the selected passage, the first of the new page.
- **When:** after a page change within a chapter (page buttons, Back or Forward). The text must be shown and the page scrolled to its top. Focus must be in the page buttons, dropped from them, or on the page line. This keeps task 040's trigger; Previous and Next no longer keep focus, because they are below the text too.
- **The view after a key:**
  - The view starts at the chapter heading (`#chapter-heading`, `scroll-margin-top` clears the fixed app bar), so the focused line and the start of the text are in view at every width.
  - The line shows the shared accent ring and is only as wide as its text. Unlike a heading after a navigation (§2.5), it shows the ring, since it replaces the page button that was just used and Tab continues from it.
- **After a pointer:** the page stays at its top, as before. Focus is still put on the line, without a ring, so a later Tab also continues to the text. `reader.js` tells keys from pointers by the last `keydown` or `pointerdown`; it only listens.
- **Focus anywhere else is left alone.**

**Checked before and after, real Chrome 156:**
- **Script:** `checks/reading-start-task041.js`; comparison `checks/compare-task041.js` → `compare.txt`.
- **Setup:** John 6. Four combinations: en light 1280 × 720, uk dark 360 × 740, ru light 360 × 640 and ru dark 1280 × 720. Every state is recorded once rendering and scrolling have settled.
- **Keyboard page changes**, 9 per combination: Enter on "Page 2"; Next to page 2 and to the last page; Previous to page 2 and to the first page; Back and Forward with focus in the page buttons; Back with focus on the page line.
  - Before, focus was fully in view in 0/36.
  - After, in 36/36: focus is on the page line at 99–127 px, below the app bar (57 or 65 px), not covered, with the ring (4.58:1 light, 6.94:1 dark), and the first verse is in view.
- **Reading on**, 4/4 each:
  - Tab goes to the selected passage, in view.
  - ArrowDown then selects the next passage.
  - Shift+Tab ×2 then Tab ×2 return to it, so there is no trap.
  - After Next to the last page and Previous to the first, Tab also goes to the passage.
- **No steal:** Forward with focus on a passage does not move focus to the line or the page buttons, 4/4. The replaced passage still drops focus to the body, as before.
- **Pointer** (mouse at 1280 px, tap at 360 px): the page stays at its top and no ring is shown, 4/4.
- **Unchanged:** URL, page, selected and first passage, history entries and pointer scroll, 60/60 page changes.
- **Screenshots:** `screenshots/before-` and `after-{numeric,next-last,pointer}-*.png`.
- **Build:** 0 warnings, 0 errors. The api image was rebuilt and only its container recreated.
- **Smoke:** 29/29, all 879 verses identical.

**Limits:**
- **Pointer view:** after a pointer page change on a phone, the focused line (no ring) is at the bottom of the first screen. At 360 × 740 px it is under the research bar; at 360 × 640 px it is below the window. This keeps the page-from-top behaviour that pointer use must preserve.
- **Pressing Next again** takes several Tabs from the line, through the passage and the page buttons.
- **Not checked:**
  - no screen reader was used (D3);
  - only Chrome 156 was used (D5);
  - axe was not rerun: the line only gains `id` and `tabindex="-1"`;
  - 768 and 1920 px belong to 8f.

### 2.39 Responsive and layout audit (run 20261027-001, task 042)

**Delivered 2026-11-01. Accepted** as the report-only audit, not final acceptance; L1 was taken as a required design fix (task 043, §2.40), L2, L3 and 8f/8g stay open. Task 046 (§2.42, accepted for its scope) takes the real reader's part of L2 on phones; the demonstrations' introductions stay separate. Task 047 (§2.43, accepted for L3 and the popups' placement and pointer presses) takes L3. The first part of step 8f (§6.2): a report only, with no application change. Left for the following steps: the string scan, the §1 items 3–8, the API and source smoke (8f), then the terminology and the acceptance report (8g).

**What was checked.** Real headless Chrome 156 against the running app (image `21a2a6550e96`, unchanged since task 041), with phone emulation below 768 px. No request left the machine, and there were no page errors.
- **Every route:** the 15 `@page` routes, with the reader on John 6 page 2 (verse 40 selected) and the work entry `/works/john/read`. 21 combinations, 315 page loads:
  - 360 × 740 px in en/uk/ru, light and dark;
  - 768 × 1024, 1280 × 720 and 1920 × 1080 px in en light, uk dark and ru light;
  - 320 × 640 px (reflow, WCAG 1.4.10) and 640 × 360 px (a 1280 × 720 window at 200% zoom, §15) in the same three.
- **Per load:** horizontal page scroll; visible elements past the window's edges outside a clipping box; inner horizontal scroll regions; lines of text cut by a clipping box; the navigation mode; the home areas; the reader's panel, bar and split; where the source text starts.
- **Open states, 25:**
  - at 360 px (en dark, ru light) and 768 px (uk dark): the navigation drawer, the research sheet (reader and witness demonstration), the language menu, the chapter list, the timeline's details and the reader's *About this text*;
  - the research panel beside the text at 1280 px (uk light) and 1920 px (ru dark).
- **Reduced motion:** the computed transitions, with and without `prefers-reduced-motion: reduce`.
- **Touch targets** at 360 px (en light, ru dark) and 320 px (uk light). Each target's effective extent is hit-tested through its centre, which counts `::after` hit areas.
- **Equal treatment** of the home cards at 360/768/1280/1920 px in en/uk/ru.
- **Hover-only affordances:** every `:hover` rule in `app.css` and the components.

| Check | Result |
|---|---|
| Horizontal page scroll, elements past the edge, cut text, inner scroll | None in 315/315 loads, including 320 px (45/45) and 200% zoom (45/45) |
| Open states | 25/25 within the window, with no page scroll or cut text. The sheet is full width at 360 px and 447 px wide from the right at 768 px |
| Navigation (§14, task 004's delegated modes) | 315/315 as designed: a temporary drawer with the menu button below 1280 px; docked at 272 px from 1280 px, with a 104 px rail in the reader |
| Home (UX-05, §14) | 18/18. At 1280 and 1920 px, three areas, with the right panel beside at 272 px, as wide as the navigation. Below 1280 px, the right panel is below. Cards are in two columns from 640 px and in one at 320 and 360 px |
| Reader and witness demonstration (§14) | From 1280 px, the panel is beside the text at 60/40, 6/6. Below 1280 px, the research bar and the sheet, 12/12 |
| §1 item 2, no tradition privileged | 12/12: the same width, symbol (48 px), heading size, background and border, and the same height side by side |
| Hover-only affordances (§14) | None: hover rules only change a background or an underline |
| Reduced motion (§15) | Pass. With reduce, the drawer and the content shift have no transition; the sheet has none in either case. The menus' opacity fade stays (L3; removed with reduced motion in task 047, §2.43) |
| Target size, WCAG 2.5.8 (§15) | Pass: every target is at least 24 px, except links that wrap inside a sentence (22 px line height, the inline exception) |
| Target size, 44 px (§14) | **Fail:** 56–57 of about 180 targets per combination (L1) |
| §1 item 1, text first | 233/315 loads show the source text (or, on pages without one, the main heading) in the first screen (L2) |
| §1 item 9, the layout part | Pass: all 15 routes at 360 px in en/uk/ru, light and dark, without overflow or cut text. Contrast and keyboard were not rerun (tasks 037–038) |

**Findings.** None is fixed here.
- **L1, medium. §14 "Touch targets at least 44 px"** (§15: "The design uses 44 px for touch").
  - This is not a WCAG 2.5.8 failure. Task 031 (G2) covered the breadcrumbs only.
  - Hit extents under 44 px at 320 and 360 px:
    - on every route, the wordmark (the home link), 30 px high, and the language button, 38 px;
    - MudBlazor's standard buttons and button links, 37–38 px: *Read this work*, *Read*, *Open the library*, *All religious traditions*, the reader's *Previous chapter* and *Next chapter*;
    - the chapter selector, 40 px; the page buttons with Previous and Next page, 32 × 32 px;
    - the witness demonstration's transcription lines, 29–35 px;
    - *Go to the home page* on the not-found page, 24 px.
  - Repro: `checks/targets-task042.js` → `checks/targets.txt`.
- **L2, low: a design judgement for review. §1 item 1,** "Is the text, not the chrome, the first thing the eye lands on?"
  - **A chapter opened at its start shows no verse in the first screen on phones.** In the work entry `/works/john/read` at 360 × 740 px, the first verse is at 756–952 px, under the research bar (675 px). Above it are the title and its editorial note, the version, the language chips, the text size control, the fallback notice, the private-copy notice and *About this text*.
  - **John 6 page 2 from its top:** the first verse is at 740–756 px in uk and ru, and in view in en. With a passage link, the reader scrolls to the passage, which is then in view (`audit-reader-page2-ru-light-320x640.png`).
  - **Demonstrations:** the samples start at 788–1354 px at 320–360 px, and the witness demonstration's at 775–840 px at 1280 × 720 px in uk and ru. Above them are the demonstration label and the explanation, which are content, not chrome.
  - **At 640 × 360 px (200% zoom),** the app bar and the research bar take 130 of 360 px. No content is lost; it scrolls.
- **L3, low. §5 "Keep transitions short (≤150 ms)" [R].** The drawer and the content shift take 225 ms (`app.css` and MudBlazor), the menus' fade 251 ms (MudBlazor). With reduced motion the slides stop; the fade remains, which is not motion. Task 047 (§2.43, accepted): all four at most 150 ms, and no fade with reduced motion.
- **Recorded, not new:**
  - §14 lists a navigation rail at 960–1279 px; the shell uses the temporary drawer there, task 004's delegated and accepted choice (§2.5).
  - §14's timeline modes on the tradition page (zoomable below 1280 px, a list toggle, a list by default on phones) belong to the full timeline, which is deferred. The tradition pages show its no-data area and pass the width checks.

**Output screenshots** (the M05 outputs): 90 viewport screenshots, indexed in `screenshots/OUTPUT_INDEX.md`. That is 5 screens × en/uk/ru × light/dark × 360/768/1280 px: home, a tradition page, the library, the reader with the research panel or bar, and Settings. They were taken anew rather than reused, because the earlier per-task screenshots show older builds and other states.

**Not checked:**
- real phones and touch; browser zoom other than by window size; landscape phones;
- browsers other than Chrome 156 (D5); screen readers (D3);
- 768 and 1920 px in three combinations each only; the reader at 28 px (tasks 005–006 cover it);
- the string scan and the wording items (the next steps).

### 2.40 Touch targets of 44 px (run 20261027-001, task 043)

**Delivered 2026-11-01. Reviewed** for the scoped fixes (task 044 accepted as the recovery report), not as whole L1 or M05 acceptance. T1 and T2 are fixed in task 045 (§2.41, accepted for T1 and T2); R1 and the reader part of L2 on phones are task 046 (§2.42, accepted for its scope); L3 and O1 are task 047 (§2.43, accepted for L3, placement and pointer presses) and task 048 (§2.44, the touch tap, in review); the D items stay open. The fix for L1 (§2.39, §14 "Touch targets at least 44 px"). Task 043's worker disconnected before it reported, and the Bridge reconciled the task as blocked. Recovery task 044 changed no application file. It checked 043's changes against 043's baseline, confirmed that the running app is 043's build, and ran only the checks 043 had not finished.

**What task 043 changed** (`wwwroot/css/app.css`, `Pages/Reader.razor`, `Components/StatePanel.razor`, plus the `frontend/README.md` status). Small CSS and markup changes, with no redesign:
- the wordmark and MudBlazor's ordinary buttons (the language button, the action buttons, the button links): at least 44 px high, text centred;
- the chapter selector's field is 44 px high, and its list uses MudBlazor's standard 48 px items. The page buttons are 44 × 44 px: five fit in one row at 320 px, and more wrap;
- the witness demonstration's selectable lines: at least 44 px high, with a gap so that the note markers' 44 px hit areas no longer overlap;
- the action link of the empty, error and not-found states: 44 px.
Links inside sentences and the source texts are unchanged.

**Checked.** Headless Chrome 156 (playwright-core), with phone emulation below 768 px. No request left the machine, there were no page errors and the clipboard was not used.

| Check | Result | Evidence |
|---|---|---|
| Build after the last edit | 0 errors, 0 warnings | 043 `build.txt` |
| api image rebuilt and recreated | `4c178a4cb56e`; the served `app.css` is byte-identical to the source (task 044) | 043 `api-rebuild.txt` |
| API and source smoke | 29/29, all 879 verses identical | 043 `smoke.txt` |
| Hit-tested targets at 360 (en light, uk dark), 320 (ru light) and 768 (en dark, ru light): 15 routes and the open states | The 8 changed kinds: 0 of 387 under 44 px, against 339 before. Smallest owned disc 45 px, against 25–41 before | 044 `checks/compare-targets.txt` |
| Overlaps of 2 px or more | 2, O1 below | same |
| Keyboard focus on the changed controls, 360 en light and 1280 uk dark | 56/56 have `:focus-visible` and a 3 px ring inside the window | 043 `checks/focus.txt` |
| Task 041's reading start (focus after a page change), 4 combinations | 120/120 unchanged from task 041, with the same page-line boxes and rings | 044 `checks/compare-reading-start.txt` |
| Layout against task 042, 7 combinations including 1280, 1920 and 200% zoom (105 loads) | 105/105: no page scroll, nothing past the edge, no cut text, no inner scroll; navigation, home and reader split unchanged. Open states 25/25; reduced motion unchanged. First screen 104/105 (R1) | 044 `checks/compare-layout.txt`, from 043 `checks/layout-audit.json` |

**Remaining, not fixed** (for review):
- **R1 (low, a regression that bears on L2):** the taller controls push the reader's text down 11–19 px at 320 and 360 px, and 4 px from 768 px. At 360 × 740 in en light, John 6 page 2 opened at its top now has its first verse at 678 px, behind the research bar (675 px). Before, it was at 667 px and in view. Passage links still scroll to the passage.
- **T1 (medium, §14; not in L1's list, unchanged):** a reader verse that fits on one line is a 34.2 px selectable line, owning a 35 px disc. 46 of the 300 verses measured. Verses that wrap pass.
- **T2 (low):** on the fragmentary transcription demonstration, the note markers (*corr.*, *reg.*) inside the source lines own 35–37 px, because their 44 px hit areas overlap on lines 35 px apart. Task 043 spaced the witness demonstration's lines only. Whether the markers fall under the inline exception or get the same spacing is for review.
- **O1 (low, observation):** in the open chapter list, 5–6 px of the box of the option at the list's lower edge are answered by the verse behind the list (360 en light, 768 en dark). The option still owns a 49 px disc. The before run counted overlaps another way, so it is not known whether this is new. Task 047 (§2.43) diagnosed it: the 5–6 px are the clipped, invisible part of a partly scrolled option outside the list, and presses outside the open list reached the page. Task 048 (§2.44, in review) stops the tap that closes the list from acting on the page.
- **Kept as inline exceptions** (WCAG 2.5.8): *Change the preferred language of texts* and *Choose another version in the library*, links inside sentences (21 px lines).
- L2, L3, the rest of 8f, 8g and the D items stay open.

**Not checked:** real phones, touch and real browser zoom; other browsers (D5); screen readers (D3). axe was not rerun. Targets were not hit-tested at 1280 or 1920 px (layout only there), and 768 px was hit-tested in two combinations only.

### 2.41 Short passages and note markers (run 20261027-001, task 045)

**Delivered 2026-11-01. Accepted for T1 and T2** after review of the report and the CSS and an independent live measurement (John 6:20 is 44 px high, min-height 44 px, source text unchanged in the passage inspected). The broader hit ownership, marker navigation and the 879-verse fidelity remain the worker's evidence. It fixes T1 and T2 from §2.40, in `wwwroot/css/app.css` only:
- **T1:** `.rt-verse` has `min-height: 44px` and `align-content: center`. A reader passage that fits on one line is now a 44 px row target with its text centred. Longer passages are taller already and do not change. The existing 0.55em margin keeps neighbouring passages apart. The witness lines already had the same minimum.
- **T2:** in the fragmentary transcription (`.rt-tx .rt-tx-line`), every line gets the same gap, `max(0.25em, 48px − 1lh)`: 17.4 px at the default 18 px reading size, instead of 4.5 px. A line's last row and the next line's first row are then at least 48 px apart at any reading size, so the 44 px hit areas of markers on consecutive lines no longer overlap. The gap is even, so it suggests no break in the papyrus. The text, markers, line breaks, line order and keyboard behaviour are unchanged. The witness demonstration keeps its own spacing (its later rule wins), and the Coptic and Hebrew specimens are not affected.

**Checked.** Headless Chrome 156, with phone emulation below 768 px. No request left the machine, there were no page errors and the clipboard was not used.

| Check | Result | Evidence |
|---|---|---|
| Build | 0 errors, 0 warnings | `build.txt` |
| api image rebuilt and recreated | `94ac0094cfe4`; the served `app.css` is byte-identical to the source | `api-rebuild.txt` |
| API and source smoke | 29/29, all 879 verses identical | `smoke.txt` |
| Hit ownership at 320 (ru light, en dark), 360 (en light, uk dark) and 768 (ru dark, uk light): the work entry, John 6 pages 1 and 2, and both demonstrations with markers | 1,118 targets: 0 under 44 px, 0 overlaps. Reader passages 540, smallest owned disc 45 px; 6:20 is 44 px high (one line) at 768 px. Note markers 18 + 18, smallest 45 px. The 4 links inside sentences stay the inline exception | `checks/targets-after.txt`, `checks/compare-targets-markers.txt` |
| Geometry before and after, 8 combinations (adds 1280 px in en light and ru dark) | Text identical (verses and lines). Verses of 2+ lines keep their height, 394/394. Single-line verses 34.2 → 44 px, text centred, 86/86. Reading typography (size, line height, margin, padding) identical. Fragmentary marker pitch 35.1 → 48 px, overlaps 2 → 0 everywhere. Witness unchanged. No page scroll, 32/32 | `checks/compare-probe.txt` |
| Keyboard and pointer, 360 en light, 768 ru dark, 1280 en light | 78/78. ArrowDown selects and focuses 6:20 with the ring, in view, 44 px. Marker → note → *Back to line N* → the same marker, in both demonstrations. Witness line selection works. Clicks 2 px inside 6:20's edges select it, and clicks 18 px above or below each marker open its note | `checks/probe-after.txt` |
| Task 041's paging focus, 4 combinations | 120/120 unchanged from task 041 | `checks/compare-reading-start.txt` |

**Effect on the page:** the first passage of every page measured starts where it did (16/16). Each single-line passage adds 9.8 px, so the text below it moves down. The last passage of a 30-verse page moves 0–19.6 px on phones, and 78.5 px (John 6 page 1, 8 single-line passages) or 117.8 px (John 1, 12) from 768 px, where more verses fit on one line. R1 (§2.40) is not addressed here.

**Not checked:** real phones, touch and real zoom; reading sizes other than the default (the rules are size-independent by construction, but only 18 px was measured); other browsers (D5); screen readers (D3); axe was not rerun. R1, O1, L2, L3 and the D items stay open.

### 2.42 The reader's start on phones (run 20261027-001, task 046)

**Delivered 2026-11-01. Accepted for its scope,** the real reader's R1 and L2 on phones, after an independent review of the CSS and markup and of the en light 360 × 640 page 2 screenshot (the text above the research bar, the title, version and chapter controls intact). The run matrix, build and source smoke remain the worker's evidence. The fallback entry's notice before the text on short phones is accepted as a documented context-first exception: CLP-05 is not hidden or shortened only to bring the text above the fold. It addresses R1 (§2.40) and the real reader's part of L2 (§2.39), §1 item 1 "Is the text, not the chrome, the first thing the eye lands on?". On phones, a chapter or page opened at its start had its first passage below the first screen or behind the research bar. The change applies below 600 px only, in `Pages/Reader.razor` (classes and MudBlazor's `-sm-` spacing classes) and `wwwroot/css/app.css` (one phone block). From 600 px nothing changes. The demonstrations' introductions are not part of it.

**Below 600 px:**
- **Top chapter navigation on one line.** *Previous chapter* and *Next chapter* show only their arrows, 44 × 44 px; their labels stay as their names. The chapter list takes the rest of the line; its field margins are removed, so the line is 44 px high. "Chapter X of N" is visually hidden there but stays in the accessibility tree; the list shows the current chapter and holds all of them. The buttons after the text keep their labels.
- **The chapter heading and the page line share a line.**
- **The private-copy notice** ("This local copy is set up for private reading.") is not shown. *About this text* lists the same: "Authorized in this copy: Local storage, Private reading", the uses not authorized, and the note that keeps them apart from the source's terms (D-103). From 600 px the notice shows as before.
- **The fallback notice (CLP-05)** keeps its whole text and its library link, in body small type (0.875 rem, a type-scale token) with less padding.
- **Smaller gaps:** below the breadcrumb, the header and *About this text*; above the text size control and the fallback notice; between the version row's lines. *About this text*'s summary and the A−/A+ buttons are 44 px (48 px before).
- **Kept:** the breadcrumb, the H1 at the type scale's 2 rem, the editorial-title note, the version with its language badge and kind, the text size control with its label, any fallback notice, *About this text* with the full provenance, the reading text's size and typography, the research bar, deep links and the paging focus of task 041.

**Checked.** Headless Chrome 156, with phone emulation below 768 px. No request left the machine, there were no page errors and the clipboard was not used.

| Check | Result | Evidence |
|---|---|---|
| Build | 0 errors, 0 warnings | `build.txt` |
| api image rebuilt and recreated | `f2221b6a1c07`; the served `app.css` is byte-identical to the source | `api-rebuild.txt` |
| API and source smoke | 29/29, all 879 verses identical | `smoke.txt` |
| Reader start: the work entry, John 1, John 6 and John 6 page 2 from their tops, in 17 combinations: 360 × 640 and 360 × 740 in en/uk/ru; 320 × 640 in en/uk/ru; 16 px (360 × 640) and 28 px (360 × 640, 320 × 640); 768 × 1024 in en/uk/ru (ru at 28 px); 1280 × 720 in en and ru; light and dark | **Phones: the first line of the first passage is wholly between the app bar and the research bar in 42/48 loads** (0/48 before). Chapter and page routes 36/36, including 320 px and 16 and 28 px; the least room left is 14.9 px (uk, 320 × 640). Work entry without a fallback notice (ru) 4/4; with one (en, uk) 2/8: in view at 360 × 740 (28.1 px to spare in en, 3.1 px in uk), not at 360 × 640 (71–113 px short) or 320 × 640 (117–157 px short). 768 and 1280 px: every block above the text and the first line in the same place, 20/20. No page scroll 68/68, no overlapping blocks 68/68. H1, language badge, version, *About this text* and fallback texts identical, 68/68. Deep link to John 6:40: the passage in view, 17/17 | `checks/compare-header.txt`, from `checks/header-before/after.txt` |
| Hit ownership, 320 (ru light, en dark), 360 × 640 (uk light), 360 × 740 (en light, uk dark), 768 (ru dark, en light), the four reader routes | 1,350 targets: 0 under 44 px, 0 overlaps. The arrow buttons and the chapter list own 45 px discs, *About this text* 45 px, reader passages (840) and page buttons (105) at least 45 px. The A−/A+ buttons, round and now 44 × 44 px, own 43.2–43.7 px discs: a pass within the script's 1 px grid (43); 47.7 px at 768 px, where they stay 48 px. The fallback notice's library link stays the inline exception (5) | `checks/targets-after.txt` |
| Names, Tab order and *About this text*: 360 × 640 in en and uk, 320 × 640 in ru, 768 and 1280 px | The arrow buttons are named *Previous chapter* and *Next chapter* (uk and ru localized); "Chapter 6 of 21" is in the accessibility tree. Tab reaches the text size buttons, *About this text*, both arrows and the list, then the first passage, each in view. *About this text*, opened by a tap, lists the authorizations and the D-103 note in en, uk and ru. From 768 px the labels, "Chapter X of N" and the private-copy notice show | `checks/header-a11y-after.txt` |
| Task 041's paging focus (keyboard and pointer), 4 combinations | 120/120 unchanged from task 041. On phones the focused page line, now beside the chapter heading, is at 73–93 px (99–119 px before), fully in view below the app bar | `checks/compare-reading-start.txt` |

**Remaining:**
- **The work entry with a fallback notice at 640 px high (en, uk), accepted as a context-first exception.** The CLP-05 notice, 5–7 lines in body small type, comes before the text, and the first line stays 71–157 px below the first screen. At 360 × 740 it is in view, in uk by only 3.1 px. The notice is not hidden or shortened to force the text above the fold.
- **"Chapter X of N" is visible only from 600 px;** on phones it is for screen readers only.
- The demonstrations' introductions (L2) and the D items stay open. L3 and O1 are tasks 047 and 048 (§2.43, §2.44).

**Not checked:** real phones, touch and real zoom; landscape phones; widths from 600 to 767 px (only 768 px was measured; the change does not apply there); other browsers (D5); screen readers (D3); axe was not rerun.

### 2.43 Transitions and presses outside the menus (run 20261027-001, task 047)

**Delivered 2026-11-01. Accepted for L3 and the popups' placement and pointer presses only,** after an independent read of the four changed files and a live check of the chapter list at 1280 px (inside the window at x 307.7–499.7, a 0.15 s transition, Escape closes it and returns focus to the field). The touch, motion, build and source evidence remain the worker's. The touch tap that still selected a passage stayed open and is task 048 (§2.44). It addresses L3 (§2.39) and O1 (§2.40).

**Diagnosis of O1.** The 5–6 px task 043 measured are the clipped part of a partly scrolled option, below the list's visible edge. Nothing of the option is drawn there, so it is not part of the visible list. Every visible option area answers as its option, apart from 1 px rows shared with the neighbouring option. The real problem was around the list: MudBlazor's overlay for an open list or menu is non-modal (`pointer-events: none`), so a press outside reached the page. That includes the list's 6 px rounded corners and the clipped parts of options. A click on a passage outside the open chapter list or language menu closed it *and* selected the passage (`?passage=` added). At 360 px the chapter list also ran past the right edge (x 180–404): it opened at the field's centre (`AnchorOrigin` BottomCenter with MudBlazor's default top-left origin), and task 046 made the field wider. The page then widened to 405 px, and after the list closed a tap could land on the research bar.

**What changed:**
- `Program.cs`: MudBlazor's popover duration is 150 ms (`PopoverOptions.Duration`), for every menu and select list.
- `wwwroot/css/app.css`: the drawer slides in 150 ms (225 before), and the content follows the rail in 150 ms (MudBlazor's 225). With reduced motion, menus and select lists appear without a fade. The drawer and the content already did not slide.
- `Pages/Reader.razor`: the chapter list is `Modal` and opens under its field (`BottomLeft`/`TopLeft`, as in Settings), at every width.
- `Layout/MainLayout.razor`: both language menus are `Modal`.
- Unchanged: names, Enter, arrows, Escape and focus return, task 039's marks, 48 px items, and the backdrop beside the drawer.

**Checked.** Headless Chrome 156; phone emulation at 360 px; reduced motion by Playwright's emulation only. No request left the machine, there were no page errors and the clipboard was not used.

| Check | Result | Evidence |
|---|---|---|
| Build | 0 errors, 0 warnings | `build.txt` |
| api image rebuilt and recreated | `cf9626bebf3e`; the served `app.css` is byte-identical to the source | `api-rebuild.txt` |
| API and source smoke | 29/29, all 879 verses identical | `smoke.txt` |
| Transitions, 360 × 740 (en light, uk dark) and 1280 × 720 (ru dark, en light), normal and reduced motion | Normal: drawer 225 → 150 ms declared (162–167 ms measured from the first frame), content shift 225 → 150 ms (146), language menu 251 → 150 ms (150–171), chapter list 251 → 150 ms (150–163). Reduced: all four 0 ms; before, both popups still faded for 246–321 ms. The app bar's own 225 ms transition never runs: it does not move when the rail toggles | `checks/compare-motion.txt` |
| Presses outside, the same 8 runs | Language menu: before 8/8 presses on a passage closed the menu and selected the passage; after 0/8, the menu only closes. Chapter list at 1280 px: before 4/4 selected, after 0/4. Corners, clipped option parts and 2 px outside: the overlay answers (before: page elements and passages) | same |
| Chapter list placement | In the window 8/8 (4/8 before) and no sideways scroll 8/8 (4/8): at 360 px x 68–292 (was 180–404); at 1280 px under the field | same |
| Keyboard | Drawer: Enter opens, Escape closes, focus back on the menu button, 4/4. Language menu and chapter list: Enter opens, ArrowDown moves, Escape closes, focus back, 8/8 each. Chapter list marks after ArrowDown: ring on the keyboard position, marker on the current value, 8/8 | same |
| Settings selects, 360 uk dark and 1280 en light | Both open by a press and by Enter, show 3 and 4 options, fade in 150 ms; Escape closes with focus back; preferences unchanged | `checks/settings-popovers-after.txt` |

**Remaining:**
- **A tap outside the open chapter list on a phone still selected the passage under it** (4/4 at 360 px). MudSelect's modal overlay closes on `pointerdown`. The `click` that follows a tap is hit-tested after the overlay has gone, so it reaches the passage. The language menu closes on `click` and contains taps (4/4). No MudSelect setting changes this. Fixed in task 048 (§2.44) with a reader-side guard.
- **V3b and the open listbox:** the open list is still in MudBlazor's portal at the end of `body`, and the listbox has no accessible name in Chrome's tree. Both stay pending manual review (D3). Nothing was added to the DOM or ARIA, and no screen-reader claim is made.
- MudBlazor's colour transitions for hover and focus (buttons 250 ms, chips 300 ms, icons and field outlines 200 ms) are not motion and are outside L3. They are unchanged.

**Not checked:** real phones and touch; the menus and the drawer at 768 and 1920 px; other browsers (D5); screen readers (D3); axe was not rerun.

### 2.44 The tap that closes the chapter list (run 20261027-001, task 048)

**Delivered 2026-11-01. Accepted for the O1 scoped fix,** after an independent review of the guard's source and a live keyboard check (Enter, ArrowDown and Escape: the list closed, chapter 6 unchanged, focus back on the field). The touch and CDP matrix and the build and source smoke remain the worker's evidence. Real devices and activation by assistive technology stay unverified, as listed below. It addresses the rest of O1 (§2.43). MudSelect closes the open chapter list at the press on its overlay (`pointerdown`). On a touch screen the tap's mouse events and click come only after the finger lifts, by when the overlay has gone. So they reached whatever had been under it: a passage was selected and focused, or the research sheet opened. Tapping the field itself closed the list and opened it again at once.

**What changed:**
- `wwwroot/js/reader.js`: a guard for that one press only. A press on the overlay while the chapter list is expanded is remembered by its pointer id. Only that press's `mousedown`, `mouseup` and `click` are dropped. It ends with:
  - the press's click;
  - for a mouse or pen, the end of the release;
  - a scroll (`pointercancel`) or a long press (`contextmenu`);
  - any new press or key.

  It never drops a click from a key or assistive technology (`detail` 0), a click from another pointer, or a script's click. It adds no timer longer than the release, no touch listener and no change to scrolling. Other menus, the passages' keys and links are not touched.
- `Pages/Reader.razor`: the comment no longer says `Modal` alone keeps the page from being selected.

**Checked.** Headless Chrome 156, `checks/tap-guard-task048.js`, on the build before and after. Touch is CDP touch input with phone emulation at 360 × 740 (en light, uk dark) and 360 × 640 (ru light, where the list opens above the field). Pointer is a mouse at 1280 × 720 (ru dark, en light). No request left the machine, there were no page errors and the clipboard was not used.

| Check | Before | After | Evidence |
|---|---|---|---|
| Build, image, smoke | — | 0 errors, 0 warnings; `4903ee3089e0`, the served `reader.js` byte-identical to the source; smoke 29/29, all 879 verses identical | `build.txt`, `api-rebuild.txt`, `smoke.txt` |
| Tap over a passage outside the open list | 3/3 selected it (`?passage=` added), focus on the passage | 0/3: the list closes; selection and URL unchanged; focus stays on the field | `checks/tap-guard-before/after.txt` |
| The next tap on the same passage 100 ms later, or back to back | selects | selects, 3/3 and back to back | same; `checks/long-press-after.txt` |
| Tap over the research bar outside the open list | 3/3 opened the sheet | 0/3; a second tap opens it, 3/3 | same |
| Tap on the field while the list is open | 3/3 reopened the list | closes it, 3/3 | same |
| Mouse at 1280 px: press outside, then on the passage | no selection, focus to the page body; the next press selects | no selection, focus stays on the field; the next press selects, 2/2 | same |
| A press on the next chapter's option | opens chapter 7, 5/5 | 5/5 | same |
| A drag from outside the open list; a drag on the text | scrolls 267–274 px, nothing selected; a tap afterwards selects | 268–280 px, nothing selected; a tap afterwards selects, 6/6 | same |
| Long press (1.2 s) outside the open list | — | the list closes, nothing selected (no `contextmenu` in headless Chrome); the next tap selects | `checks/long-press-after.txt` |
| Keys | Enter opens, ArrowDown moves, Escape closes with focus back, Enter opens chapter 7, 5/5; after a dismissal, ArrowDown selects the next passage | same, 5/5 | `checks/tap-guard-before/after.txt` |
| Language menu (touch); deep link to John 6:40 | menu: a tap outside only closes it, the next tap selects; deep link selected and in view | same, 3/3; 5/5 | same |

**Remaining:** none known for O1. V3b and the unnamed open listbox stay pending manual review (D3), as in §2.43.

**Not checked:** real phones, real touch and pens (CDP input with phone emulation only, so a real device's gesture timing is not proven); other browsers (D5), where a click may not carry its pointer id (the guard then drops only a click with `detail` above 0 during the press); screen readers and their activation (D3); axe was not rerun.

### 2.45 Localization and terminology audit (run 20261027-001, task 049)

**Delivered 2026-11-01. Accepted** as the localization audit and terminology-list deliverable (review of task 049, relayed with task 050), not as native-speaker approval or final M05 acceptance; the live scans remain worker evidence. **Report-only:** no application, resource, sample or data file changed. It is the rest of 8f (the string scan and the §1 items 3–8) and the list of 8g. The fixes it finds are queued below for a later small task. The terminology list is [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md). It is provisional, and no owner, native speaker or specialist has reviewed it (L10N-15, D-075, OQ-39).

**Checked.** Headless Chrome 156 against the running app, image `4903ee3089e0`. The app is unchanged since task 048: when this task began, the 262 hashed files matched task 048's after-state, and afterwards only four documents differ, with one new one (`after-sha256-diff.txt`). The served `reader.js` and `app.css` are byte-identical to the source, and both health checks answer 200. No request left the machine, there were no page errors and the clipboard was not used. Nothing was rebuilt. The resource and source scans only read files.

| Check | Result | Evidence |
|---|---|---|
| Key completeness, 10 resource groups × en/uk/ru | 652 keys, 0 empty. The 56 absences are all by design: 48 plural forms a language never asks for (en has no *Few*/*Many*, uk and ru have no *Other*; `Localization/PluralForms.cs`), and 8 culture-invariant ShellText values (`App.Name` and the native language names, L10N-04) | `checks/l10n-scan.txt` §1 |
| Format placeholders | 115 keys with placeholders, 0 mismatches between the languages | same, §2 |
| Keys in code | 506 literal keys, none missing from its resource. 32 computed keys read by hand; no key name shows on any route (below). 4 keys are never used (F3) | same, §4 |
| Hardcoded candidates | 128 found by the scan and read by hand. None is translatable text in a reachable state. They are comments, source metadata quoted with its own `lang`, font stacks and HTML meta, developer exception messages, the brand in each `PageTitle` (F6) and the specimens' markup diagnostics (F5) | same, §5 |
| Typography | In uk and ru: no doubled stop, stray space, "...", spaced hyphen or straight quote; uk ’ and «» and ru «» used consistently; no Ukrainian letters in ru or Russian letters in uk. One straight apostrophe in en (F7) | same, §3 |
| Rendered strings, 15 routes × en/uk/ru at 1280 px, with every *details* and research section open and the Settings lists open | No key name and no unformatted `{n}` anywhere. A doubled stop only in the uk and ru timeline (F1). The Latin words in uk and ru text are names, codes, identifiers, the HTTP header name *Last-Modified*, key names, XML element names, or source quotations with their own `lang` | `checks/strings-live.txt` |
| Era tokens in the Witnesses demonstration's date gloss, 320–1280 px, research sheet open | uk and ru split across lines at 320 px (F2); whole at 360 px and wider | `checks/era-wrap.txt` |
| Controls, 15 routes in en | Every shown control listed by name. The 27 internal link targets open: 20 pages, none of them the not-found page, and 7 files (HTTP 200). The disabled controls are *Previous chapter* and *Previous page* at the start. External links (9 hosts) were listed, not opened | `checks/controls.txt` |
| Language and version, the reader and 7 demonstrations × en/uk/ru | The reader states the version, its language and kind ("Синодальный перевод · Russian (ru) · Translation"), and its text is `lang="ru"`. Each demonstration names its source and language, and marks its sample `grc`, `cop`, `lzh-Hant`, or `he` with `dir="rtl"`; HGV's phrase is `de`. The parallel demonstration shows no text of its source, only references, and states that source's language | `checks/version-language.txt` |
| Wording for the §1 items 7 and 8, all 1,900 resource values | 43 and 106 matches read by hand, none a finding (below) | `checks/wording.txt` |
| Terminology | Each §17 and §6.1 term counted in every resource value | `checks/terms.txt`; the review list |
| API and source smoke | Not rerun: task 048's 29/29 stands, because the app is unchanged | task 048 `smoke.txt`; `vs-task048-baseline.txt` |

**The §1 items 3–8 on all 15 routes** (Acceptance 1, UX-01). Items 1, 2 and 9 are tasks 042 and 046 (§2.39, §2.42).

| Item | Result | Basis |
|---|---|---|
| 3. Nothing relies on colour alone | Pass, by reading the code and the legends | Links are underlined. A selected passage has a tint, a bar at its start edge and `aria-current`. The current navigation item has a bar, bold weight and `aria-current`. Task 039's keyboard marks are a ring, a marker and semibold weight. Witness statuses are an icon and words. Uncertain readings have a dotted underline, supplied text brackets and erasures ⟦ ⟧, as the legend says. The timeline band has its shape and its labels. Contrast was measured in tasks 037–038 (§2.35) |
| 4. Every AI output labelled and contained | Pass: not applicable | No AI output exists. *AI analysis* (ШІ-аналіз / ИИ-анализ) appears only as the name of a rights use in *About this text* |
| 5. The language and version of every displayed text stated | Pass, with F4 | The table above. F4 lists interface lines that quote another language without its own `lang` |
| 6. Nothing clickable that does not work yet (D-038) | Pass | The table above. There is no search, filter, AI or placeholder control. Research sections without data open to an explicit state ("Not available in this copy") instead of looking functional. The buttons were exercised by earlier tasks, not again here. The error bar's *Dismiss* is Blazor's own link and shows only after an unhandled error; it was not exercised |
| 7. No wording tells users what to believe, declares a religion true or scores a translation | Pass | The matches are negations ("no similarity score", "не наукова гіпотеза, оцінена цим проєктом"), checks and the rights evaluation (*перевірити*, *оцінка прав*), "exactly as the source encodes them" (*точно так*), "authentic material" for the demonstrations' real sources, and an error title |
| 8. No "removed" or "added" where the evidence only shows absence or damage | Pass | The matches describe what the source records in the papyrus (*lost*, *erased*, *added above the line*), what this app does not do ("no letter is changed, added, removed"; the editorial title "added for this application's catalogue"), or what a display leaves out (*Пропущено* / *Опущено*) |

**Findings and the queue for a later small fix.** None needs an owner decision. The terminology points T1–T10 are in the review list, §5.

| # | Kind | Finding | Where | Criterion | Proposed fix |
|---|---|---|---|---|---|
| F1 | Defect | The uk and ru raw-value note of the timeline ends a clause with the era's own full stop and then the sentence's: "«-0226» — 226 до н. е.. Це умовність TEI…" and "226 до н. э.. Это соглашение…". The en text has no full stop there | `Tl.Details.RawNote` (uk, ru); `Pages/TimelineDemo.razor:115` | L10N-10; §17's date patterns | Reword the uk and ru sentence so `{3}` does not end it, or drop the stop after it. No code change |
| F2 | Defect, minor | The Witnesses demonstration's date gloss, "середина III ст. до н. е." / "середина III в. до н. э.", has ordinary spaces. At 320 px the era token breaks across lines in uk and ru. Task 032 fixed only the timeline's copy (§2.30) | `Wd.Date.Gloss` (en, uk, ru) | L10N-10; reflow at 320 px (UI_UX_GUIDELINES §14, WCAG 1.4.10) | No-break spaces as in `Tl.Date.Gloss`, or one shared key, as §2.30 suggested |
| F3 | Cleanup | Four keys are never used: `Reader.VerseRange`, `Reader.TextLanguage`, `About.Licence`, `About.Import`. No effect on users | ReaderText, all three languages | L10N-03 (hygiene) | Remove them, unless a planned screen needs them |
| F4 | Minor | Text in another language inside an interface line, without its own `lang`: the evaluator in *About this text* ("Claude Code, Bridge run …") in uk and ru; the Hebrew font's copyright notice ("Copyright 2022 The Noto Project Authors …") in the uk and ru font line; the source's dataset title from the curation record ("eBible.org russyn: Синодальный перевод (USFX package)"), which mixes English and Russian. A link name on the Christianity page joins the interface language and the Russian title ("Read Gospel of John: Синодальный перевод"). An attribute cannot carry a second `lang`, so how a screen reader speaks it belongs to D3 | `About.EvaluatedBy`; `Pages/HebrewDemo.razor:91`; `Components/AboutText.razor:33`; the tradition page's work link | L10N-11 | Wrap the quoted evaluator and font notice in `<span lang="en">`. The mixed dataset title and the link name need no change before D3 |
| F5 | Minor, dormant | The specimens' "unsupported markup" alert lists English parser diagnostics ("teiHeader: missing …", "`<lb n=…>` occurs 2 times") under a localized heading, with no `lang="en"`. Only a file with the reviewed SHA-256 that then fails to parse reaches it, and the reviewed files parse | `Pages/CopticDemo.razor:52–57`, the same in the Fragmentary, Classical Chinese and Hebrew pages; `Demonstration/*Specimen.cs`, `FragmentaryTranscription.cs` | L10N-03; L10N-02 (error states) | Mark the list `lang="en"` as technical output (`rt-mono` already sets it apart) |
| F6 | Cosmetic | The not-found page's title, "Page not found" (localized), has no " · ReligionTexts", unlike every other page. The brand is a literal in each `PageTitle` although `App.Name` exists | `Pages/NotFound.razor:5`; each page's `PageTitle` | Consistency (L10N-02 passes: the title is localized) | Add the suffix; optionally take it from `App.Name` |
| F7 | Cosmetic | The en `Settings.ReadingSize.Help` has two straight apostrophes ("browser's"); the other 55 en apostrophes are ’ | SettingsText | Typography | ’ |
| T1, T2 | Terminology, after review | *Research panel* has two uk and ru forms; one value uses *часова шкала / временная шкала* against §17's *Хронологія / Хронология* | [Review list §5](M05_TERMINOLOGY_REVIEW.md#5-questions-and-inconsistencies-for-the-reviewer) | L10N-15 | Apply once the review settles them; T3–T10 are questions only |

**By design, not defects:**
- the plural and culture-invariant absences above;
- the uk and ru author transliterations in `HebrewDemoSampleProvider`, which are localized bibliographic metadata of an isolated demonstration (L10N-08, L10N-09);
- modern dates in the UI culture ("26.10.2026 09:27 UTC");
- 14 uk and ru values identical to en: licence names, DDbDP, SHA-256 and *Last-Modified*;
- the native language names in the language menu, the only Cyrillic in en.

**Criteria after this audit:**

| Criterion | Result | Remaining |
|---|---|---|
| Acceptance 1, UX-01: the §1 checklist on every screen | All nine items now mapped on all 15 routes: items 3–8 pass here, items 1, 2 and 9 in tasks 042 and 046 | F4 for item 5; item 1's open demonstrations (§2.42); review of this task |
| Acceptance 2, L10N-03: no hardcoded strings, every key in en/uk/ru | Pass for every reachable state; the key check is done | F5 (dormant); F3; review |
| L10N-01, L10N-04 | Pass: the 15 routes render in en, uk and ru, and the selector shows native names | — |
| L10N-02 | Pass for what M05 has: navigation, buttons, titles, headings, timeline labels, reader controls, metadata labels, loading, empty and error states, and settings. Search, filters, validation messages and AI labels do not exist yet | Later milestones |
| L10N-10 | Fail until F1 and F2 are fixed. Numbers and modern dates follow the UI culture; the BCE patterns follow §17 | F1, F2; general HistoricalDate formatting is later (§6.1) |
| L10N-11 | Partial: every text sample has its `lang` and `dir`; F4's quoted parts do not | F4; D2 (Devanagari, RTL numerals); D3 |
| L10N-15 | Unverified: the list exists and is counted; T1 and T2 are real inconsistencies; no review has taken place | OQ-39, before M09 sign-off; it does not block M05 |

**Kept for the final reconciliation, unchanged by this task:** D1, D2, D3 and D5 (§6.3); V3b and the unnamed open listbox, pending manual review under D3 (§2.43); real devices and assistive-technology activation (§2.44). M05 is not complete.

**Not checked:** a native speaker's reading of the uk and ru wording (OQ-39); screen readers (D3), so how mixed-language names are spoken is unknown; other browsers (D5); real devices; the string scan in the dark theme and at 768 and 1920 px (the strings do not depend on the theme, and task 042 checked layout at those widths); the targets of external links, which were not opened.

### 2.46 Localization cleanup and its recovery (run 20261027-001, tasks 050 and 051)

**Task 050 (2026-11-01) applied the cleanup of §2.45:** F1, F2, F4, F5, F6 and F7, plus T1 and T2, which the review of task 049 delegated as consistency choices. Its worker disconnected before reporting. The Bridge reconciled the task as blocked, with execution uncertain.

**Task 051 (2026-11-05) is the recovery, not a replay.** It:
- compared the files with task 050's baseline;
- checked that the running app is task 050's build;
- completed only the missing verification.

No application or resource file changed in task 051. **Accepted** as the recovery and the scoped task 050 delivery, after an independent review of `LocalizedParts.cs`, its two call sites and the ru 320 px witness screenshot; the broader live checks, build and smoke remain worker evidence. The split helper is reviewed for the exactly-once simple placeholders it is used with; no general format guarantee is claimed. Nothing here is a native-speaker or owner approval, and this is not M05 acceptance.

**What task 050 changed** (established by task 051):
- **Inventory.** Against task 050's `baseline-sha256.txt` (263 files), 12 application files and `docs/M05_TERMINOLOGY_REVIEW.md` differ. One file is new: `Localization/LocalizedParts.cs`. Git status differs from task 050's baseline only by that file. Every application edit is timestamped 22:05:39–22:06:25, before task 050's build (22:06:49) and image rebuild (22:08:11). No sample, data, backend or other file changed.
- **Resources** (exact; compared with the compiled resources of the Release build of 20:47 that day, before task 050). 13 values changed and no key was added or removed:

| # | Key | Change |
|---|---|---|
| F1 | `Tl.Details.RawNote` (uk, ru) | "… — {3}. Це/Это …" became "… — {3}; це/это …", so there is no doubled stop after the era |
| F2 | `Wd.Date.Gloss` (en, uk, ru) | No-break spaces. The same characters as the timeline's `Tl.Date.Gloss` |
| F7 | en `About.Evidence`, `Settings.ReadingSize.Help` | "Curator’s note", "browser’s" (typographic apostrophes) |
| T1 | `Gp.Intro`, `Wd.Intro` (uk, ru) | *дослідницької панелі / исследовательской панели* became *панелі дослідження / панели исследования* |
| T2 | `Wd.About.NotShownValue` (uk, ru) | *часова шкала / временная шкала* became *хронологія / хронология* |

- **Markup:**
  - **F4.** The evaluator in *About this text* (`Components/AboutText.razor`) and the Hebrew font's copyright notice (`Pages/HebrewDemo.razor`) each render in their own `<span lang="en">`. They go through a new helper that splits a localized format around one argument (`T.Around`, `Localization/LocalizedParts.cs`). As the task said, the mixed dataset title and the tradition page's link name are unchanged.
  - **F5.** The unsupported-markup diagnostic list is `lang="en"` on the Classical Chinese, Coptic, Fragmentary and Hebrew pages, with a comment that it is not localized. These are all four such lists.
  - **F6.** The titles of `/not-found` and of an unknown tradition's page end with " · ReligionTexts".
  - **F3** (unused keys) is left, as the task said.

**Checks.** Headless Chrome 156 against the running app. No request left the machine, there were no page errors and the clipboard was not used.

| Check | Task | Result | Evidence |
|---|---|---|---|
| Build | 050 | Succeeded, 0 warnings, 0 errors. The command line was not recorded. Not rerun in 051: the sources are unchanged since, and the image build compiled the same sources | task-050 `build.txt` |
| Image | 050 | Rebuilt and recreated | task-050 `api-rebuild.txt` |
| Running app | 051 | The container runs that image (manifest list `sha256:8e9e6970…`). It was restarted on 2026-11-05 with the same image. Both health checks answer 200 | task-051 `docker-image.txt`, `health.txt` |
| API and source smoke | 050; rerun in 051 | 29/29 both times, all 879 verses of John identical to the source | task-050 and task-051 `smoke.txt` |
| Resource scan (task 049's script) | 050 | 652 keys, 0 empty, the same 56 absences by design. 115 placeholder keys, 0 mismatches. 504 literal keys, none missing. en straight apostrophes went from 2 to 0. The count of 506 fell to 504 because two keys now go through `T.Around`, which the scan's `T["…"]` pattern does not see | task-050 `checks/l10n-scan.txt` |
| The `T.Around` keys | 051 | `About.EvaluatedBy` and `He.Font` are in en, uk and ru, each with its split placeholder (`{2}`, `{3}`) exactly once | task-051 `checks/around-keys.txt` |
| Resource diff | 051 | The 13 values above, nothing else | task-051 `checks/resource-diff-vs-pre050-build.txt` |
| Changed screens, en/uk/ru, 1280 px: the timeline note, the Witnesses gloss, intros and not-shown list, the parallel intro, the Hebrew font line, the evaluator line, the Settings help and both not-found titles | 050; rerun in 051 | 50 ok, 0 failed. Task 051's output is identical except its header (Chrome 156.0.8078.80) | task-050 and task-051 `checks/l10n-fixes.txt` |
| Era wrapping, the Witnesses demonstration, 320–1280 px, en/uk/ru | 050 | 0 era tokens split. The file's header says "task 049" because task 049's script was reused | task-050 `checks/era-wrap.txt` |
| Screenshots | 050; viewed in 051 | uk and ru at 320 px: "III ст. до н. е." / "III в. до н. э." on one line. uk and ru at 1280 px: the timeline note without a doubled stop | task-050 `screenshots/after-*` |

**Criteria after task 050, pending review:**
- **L10N-10:** F1 and F2 are fixed. The BCE patterns follow §17.
- **L10N-11:** F4's evaluator and font notice are marked. The rest of F4 is open (below), and D2 is open.
- **L10N-03:** F5 is applied. It is checked in the source only, because no reviewed file reaches that state and none was forced. F3 is unchanged.
- **L10N-15:** T1 and T2 are applied as delegated consistency choices, which the review may change. T3–T10 stay open, and no native-speaker review has taken place (OQ-39).

**Owner scope decision, 2026-11-01:** the owner excluded screen-reader validation from M05 (D3, §6.3). This is recorded as **owner-excluded scope, not as a pass**: no screen reader was installed or used. Keyboard, focus, semantic-markup and the other accessibility requirements stay in scope. Three items that §2.43–§2.45 kept "under D3" now need assessment against their own requirements in the final reconciliation. None of them is passed here:
- V3b: MudBlazor's popover outside the landmarks, axe `region`.
- The open select listbox, which has no accessible name in Chrome's tree (§2.36, §2.43).
- The rest of F4 (L10N-11):
  - the mixed English and Russian dataset title in *About this text*;
  - the tradition page's link name "Read Gospel of John: Синодальный перевод", whose Russian part has no `lang` of its own.

**Not checked, and limits:**
- Task 050 kept no copy of the files before its changes. The markup changes are established from the current source and the live pages; the resource changes from the 20:47 compiled resources.
- F5's alert and the en *Curator’s note* label are not reached by the current data, so they were not seen live.
- There was no full 15-route string scan after the change, only the targeted checks above.
- Chrome on Windows 11 only (D5). No real devices.

### 2.47 The dataset title's language, B1 (run 20261027-001, task 053)

**Delivered 2026-11-05, pending final independent review.** This is the one correction left by the final reconciliation ([M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) §4, B1). No other mandatory blocker is identified there, and M05 is not declared complete.

**The finding.** *About this text* shows the source's dataset title as recorded: "eBible.org russyn: Синодальный перевод (USFX package)". It is English and Russian in one value, and the catalogue records no language for it (`/api/text-versions/synodal-john`). It was rendered in a plain `<dd>`, so it took the interface language. UX-11 and L10N-11 / UI_UX_GUIDELINES §15 ask for `lang` on mixed-language content.

**The change** (frontend only):
- **`Components/AboutText.razor`.** The value's `<dd>` carries `lang=""`, HTML's "language unknown". The string is shown exactly as recorded: not parsed, split or changed.
- **`Components/TextVersionCard.razor`.** The library card shows the distributor ("eBible.org") as before. Its fallback for a record without a distributor is dormant, because every current record has one. That fallback now puts the dataset title in its own `<span lang="">` inside the localized "Source: {0}", using `T.Around` (§2.46).

The unknown tag only stops the value claiming the interface language. **It is no per-part annotation.** Tagging the English and Russian parts needs language-tagged metadata (L10N-12, M07/M08). Nothing in the API, data or schema changed.

**Checked:**
- `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors.
- Only the API image was rebuilt and recreated (`sha256:18b5a0e1…`); postgres was untouched. Both health checks answer 200.
- Smoke: 29/29, all 879 verses of John identical to the source.
- `checks/dataset-title-task053.js` ran before and after, in headless Chrome 156 at en/uk/ru, 1280 × 720 and 360 × 740. No request left the machine, there were no page errors and the clipboard was not used:
  - before: `<dd>` with no `lang`, inheriting en, uk or ru;
  - after: `<dd lang="">`;
  - in every state the text equals the API value exactly;
  - box size, line count, font, size, line height, the list's height and the library card's line are identical before and after (`checks/compare.txt`), and the About screenshots are byte-identical;
  - the dormant card fallback was read in the source, not seen live.

**Not checked:** how a screen reader voices an unknown-language value (owner-excluded); other browsers (D5).

## 3. Editorial introductions: basis and sources (LIB-19)

| Item | Record |
|---|---|
| Texts | `TraditionText` resources `Tradition.{buddhism,christianity}.Intro` in en, uk and ru |
| Basis | **The approved Phase 1 collection scope, D-059**, restated as "The planned collection covers …". It describes this project's planned collection, not the tradition. These are not encyclopedic definitions. No dates, historical claims, comparisons or quotations. This fallback was authorized for this run. |
| Review status | **Draft, not reviewed.** The UI marks it "Editorial draft, not yet reviewed" in all three languages; the tradition page adds "Based on the collection scope approved for this project." |
| AI-assisted | Yes. Drafted and translated by Claude (Claude Code), 2026-10-26. The uk and ru wording needs a native-speaker review (L10N-15). |

On 2026-10-26, task 001 tried to find tradition definitions that could be verified for both traditions:
- Britannica and Merriam-Webster returned HTTP 403.
- The Harvard Religious Literacy Project host did not resolve.
- SEP "Buddha" (Siderits, substantive revision 2023-03-06) was opened and verified. It was not used, because no equivalent source for Christianity was available.

The authorized fallback above is therefore used for both traditions.

## 4. Stage 3 review and open points

### 4.1 Stage 3: what the review found and what changed

The review covered the running app: 7 screens × en/uk/ru × light/dark × 360/768/1280/1920 px, the app bar menus, preferences, keyboard paths, focus, headings, accessible names, contrast and reader regressions. Each defect below was shown in the browser first, then fixed in the frontend only:

| # | Finding (before) | Fix |
|---|---|---|
| 1 | A menu opened with the mouse needed **two** Escape presses: focus stayed on the trigger, where MudBlazor 9.11 does not handle Escape, so the first press only moved focus into the menu | `MainLayout` handles Escape on the trigger and calls MudBlazor's public `CloseAllMenusAsync`, which closes the menu and focuses the trigger. The handler is non-rendering (`EventUtil.AsNonRenderingEventHandler`). It adds no global key handler and no new dependency |
| 2 | The language selector, a MudBlazor custom activator, was exposed as **a button inside a button**. The focusable inner button had no `aria-haspopup` or `aria-expanded`, and after Escape focus fell to the page body | Two instances of the built-in menu button: native name on wider screens, icon and code on phones (§18). Only one is displayed. The focusable button now carries the menu semantics and gets focus back on close. On phones the name also includes the visible code, e.g. "Interface language: English (EN)" |
| 3 | Reader pagination buttons kept MudBlazor's **English** names in uk/ru ("Previous page", "Page 2", "Current page 1") | New `MudBlazorText` resources (en/uk/ru, MudBlazor's own keys) passed to MudBlazor through its supported `MudLocalizer` extension point (`Localization/MudBlazorLocalizer.cs`) |
| 4 | The current pagination page differed only by a 6 % tint: **1.11:1** against the page (WCAG 1.4.11 asks 3:1) | The current page is filled with Primary: 10.70:1 (light), 7.78:1 (dark) |
| 5 | The "About this text" header (MudExpansionPanel) was a focusable `div` with **no button role and no expanded state** | A native `<details>`/`<summary>`, which Chrome exposes as a disclosure control with `expanded` true or false. It has the same outlined look and the standard focus ring |
| 6 | The skip link changed the URL to `#main-content` but **did not move focus**; the next Tab went to the wordmark | The link moves focus to `<main>` itself. The `href` stays; the URL no longer changes |
| 7 | In the chapter select, **each arrow key loaded a chapter** (a change of context on input, WCAG 3.2.2) | `SelectionOnEnter`: arrow keys only highlight; Enter or a click opens the chapter; Escape cancels |

**Measured and passing, no change needed:**
- All text and required control and state colours meet AA in both themes. The narrowest is the light breadcrumb link at 4.58:1.
- Focus outlines are 3px in the accent colour: at least 4.58:1 (light) and 6.28:1 (dark) on every tab stop of every screen. The chapter select instead shows focus with a 2px Primary border.
- Headings: one H1 per screen and no skipped levels.
- Every control has an accessible name in Chrome's accessibility tree, and no English component strings remain in uk/ru.
- No horizontal overflow or clipping at any width.
- Preferences persist across reloads, client navigation and deep links.
- Reader pages are verse-for-verse identical to the API: chapter 1 pages 1 and 2, chapter 6 page 3 (including after reload), and chapter 21.
- The not-found states for an unknown chapter, page and text are correct.
- The source text is marked `lang="ru"`. The title-origin and rights wording are correct in all three languages.

### 4.2 Open points

**Limitations of this review:**
- **Not checked:** screen readers (no NVDA or other pass), browsers other than Chrome (only headless Chrome via playwright-core), and an automated rule scan. axe-core is not installed, it was not added, and this Chrome build has no CDP contrast audit.
- **What the measurements are:** contrast is computed by the check script from computed colours. Names and roles come from Chrome's own accessibility tree.
- **No certification:** this is not an accessibility certification.
- **Borders below 3:1 (informational):** the card and "About this text" borders measure 1.23:1 (light) and 1.52:1 (dark). The components are identified by their text, so WCAG 1.4.11 does not require these borders to reach 3:1. Unchanged.
- **Workarounds to recheck:** fixes 1, 2, 4 and 5 work around MudBlazor 9.11 behaviour. Recheck them when MudBlazor is upgraded.
- **Native-speaker review:** the uk and ru wording still needs one (L10N-15), including the new pagination names.
- **Source data in English:** some stored provenance text appears in English in every UI language, because it is source data shown verbatim: the curator's note and the evaluator line in "About this text".

**Later, outside run 20261026-002** (tracked in §6 since 2026-10-27):
- The UX-05 three-area home layout (left navigation panel, right panel): delivered in run 20261027-001, task 004 (§2.5).
- The timeline (M05 prototype) and tradition search (M10). The pages show no placeholder for them yet.
- The research panel.
- Moving the mapping (§2.1) to tradition data from the API, once separately approved.

## 5. Verification evidence

All evidence is in `data/verification/20261026-002/`, which is gitignored.

**Stage 1 (task 001):**
- `build.txt`, `docker-*.txt`
- `smoke-8080.txt` (29/29)
- `browser-checks.txt` (119/119), `checks/browser-check-stage1.js`
- `screenshots/` (37)
- `menu-probe.txt`, a probe run before the phone menu's Home item became a link

**Stage 2 (task 002), in `task-002/`:**
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL and its volume were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged, 29/29.
- `browser-checks.txt`, `checks/browser-check-stage2.js`: headless Chrome via playwright-core, 83/83. The checks cover:
  - Home → Christianity → John reader, by mouse and keyboard;
  - Buddhism empty;
  - library;
  - direct links and reloads;
  - client-side navigation between traditions and to an unknown key;
  - a delayed response followed by navigation, with no stale cards;
  - loading, failure (500, network) and retry;
  - en/uk/ru, light/dark, and 360/768/1280/1920 px.
- **Browser mocks of `GET /api/text-versions`, each labelled TEST RESPONSE, never production data.** The database was not changed:
  - an empty catalogue, standing in for withdrawn or unauthorized texts;
  - a 500 and an aborted request;
  - an extended catalogue with a second John version and an unmapped work.
- `screenshots/`: 29 screenshots, including the mock states.

**Stage 3 (task 003), in `task-003/`:**
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-state.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, the `religiontexts_pgdata` volume and the unrelated containers and volumes are unchanged.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged, 29/29.
- `browser-checks.txt`, `checks/browser-check-stage3.js`: headless Chrome via playwright-core, 1,331/1,331. Expected strings are read from the `.resx` files. The run covers:
  - 168 screen audits: 7 screens × 3 languages × 2 themes × 4 widths. Each checks headings, overflow and clipping, `html lang` and theme, the absence of unimplemented inputs, untranslated keys, accessible names from Chrome's accessibility tree, and English component strings. On the home page it also checks that the two cards are equal.
  - Contrast and focus indicators.
  - Menus.
  - Preferences.
  - Keyboard paths.
  - Reader regressions.
  - Two stage-2 states repeated with TEST RESPONSE mocks.
- `contrast.txt`: every measured colour pair, with its category and ratio, plus every focus stop.
- `screenshots/`: 92 screenshots.
  - Every screen in en at all widths in both themes.
  - uk (light) and ru (dark) at 360 and 1280 px.
  - Open menus, focus examples (card, skip link, "About this text"), and "About this text" opened in all three languages.

**Run 20261027-001, task 001 (Settings),** in `data/verification/20261027-001/task-001/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`: the uncommitted files before this task, used for `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29.
- `browser-checks.txt`, `checks/browser-check-task001.js`: headless Chrome via playwright-core, 409/409. No network mocks. "Storage unavailable" and "storage full" are simulated in the page only. The run covers:
  - Settings in 3 languages × 2 themes × 4 widths: headings, overflow, `lang` and theme, texts, accessible names, the exact controls, the stacked layout and the current Settings link;
  - contrast of the new texts and controls;
  - the navigation entry on desktop, on phones and by keyboard;
  - the language select by keyboard (arrow keys only highlight; Escape) and by mouse, then persistence, focus return and history;
  - app bar consistency in both directions;
  - the reader's URL, verses and text `lang` kept across language changes, including Settings and then Back;
  - the theme: options, the app bar toggle, persistence, OS changes in system mode on Settings and on other pages, no flash on load;
  - keyboard paths on Settings;
  - corrupt, unavailable and full storage;
  - first-visit detection (uk-UA, de-DE);
  - resource-key completeness;
  - the home → Christianity → reader path and the library in en/uk/ru.
- `screenshots/`: 32 screenshots. All 24 Settings combinations, plus the open select, focus, the phone menu, the system-dark case, the storage warning, the not-saved notice and the reader after a language change.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 002 (preferred language of texts),** in `data/verification/20261027-001/task-002/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched; the volume list is identical.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task002.js`: headless Chrome via playwright-core, 248/248, plus one recorded pre-existing issue (focus after opening the reader, §2.3) that is not counted as a pass. The run covers:
  - resources: every new key in en/uk/ru, translated, without "content language" jargon;
  - Settings with the real catalogue in en/uk/ru: options, default, notes, accessible names;
  - choosing by keyboard (arrow keys only highlight) and by mouse, with no reload, persistence and `follow`;
  - independence from the interface language, from Settings and from the app bar, in both directions;
  - the work entry on the real catalogue in en/uk/ru: the URL, the notice and its wording, the badge, the exact source text, history replacement and Back;
  - the `auto` marker across page, chapter and reload; explicit deep links not redirected and not claimed; invalid markers;
  - a preference change and a UI language change while reading: same version, chapter, page and text;
  - corrupt, stale, unavailable and full storage;
  - **browser-only TEST RESPONSE mocks** of a separate test work, never production data: multiple versions with a tie, the English fallback, the other-language fallback, `uk-UA` matching, a version removed by rights filtering, a catalogue change that invalidates a claim, a server error, an unreachable server and recovery;
  - keyboard paths and the focus ring of the work entry;
  - layouts: Settings, Christianity and the reader with a notice × 3 languages × 2 themes × 4 widths, with notice contrast;
  - regression: home → Christianity → explicit Read, library, theme.
- `screenshots/`: 43 screenshots. Every mocked page carries a visible TEST RESPONSE banner.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 003 (reading text size),** in `data/verification/20261027-001/task-003/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task003.js`: headless Chrome via playwright-core, 259/259, with no network mocks. The run covers:
  - resources in en/uk/ru; the viewport meta allows zoom;
  - the default in en/uk/ru: 18 px / 1.7, nothing stored, named group and buttons in Chrome's accessibility tree, `aria-live`, 48 px targets, exact text, Settings' six options with the default checked;
  - every size from the reader: the computed size, line height, stored value and shown value; verse numbers; chrome sizes unchanged; the 70 ch measure; URL, history, text, UI language, theme and preferred language of texts unchanged;
  - the bounds by keyboard: `aria-disabled`, focus kept, Enter and Space doing nothing; the focus ring in light and dark; the Tab order;
  - Settings and the reader in agreement both ways; arrow keys in Settings;
  - persistence across page, chapter, reload, a new tab and a UI language change; the value set in `<head>` at DOMContentLoaded;
  - 13 corrupt or out-of-range stored values; unavailable storage on a phone; full storage;
  - a larger (simulated) browser text size;
  - 28 px layouts: the reader (two pages) and Settings × 3 languages × 2 themes × 4 widths, with no overflow, clipping or mobile override; 16 px on a phone;
  - regression: the work entry and its notice, the `auto` marker, page navigation, an explicit link with exact text, the theme toggle, home, library and the last chapter.
- `screenshots/`: 32 screenshots.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 004 (responsive shell, home areas, focus after navigation),** in `data/verification/20261027-001/task-004/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task004.js`: headless Chrome via playwright-core, 581/581, with no network mocks. Slow loading uses Chrome's network emulation. The run covers:
  - resources in en/uk/ru;
  - the shell × 3 languages × 2 themes × 4 widths:
    - docked or closed drawer, the menu button's state;
    - the exact destinations and culture-neutral links;
    - the landmark and the named traditions list, unclipped labels and 44 px items;
    - language, theme and Settings shown once each;
    - no overflow;
    - panel contrast for items, the current item and the group name;
  - the current item on six routes at 1280 and 360 px in both themes: `aria-current`, bar, weight and colour, and the app bar Settings mark;
  - heading focus:
    - direct links and reloads of every route, plus not-found pages;
    - navigation, Back and Forward;
    - the reader loaded slowly;
    - Tab or a theme click during loading not overridden;
    - rapid navigation away;
    - the work entry with its notice;
    - no focus moved by A+, *About this text* or the theme;
    - chapter and page navigation;
    - language reloads on home and in the reader;
  - the drawer at 768, 360 and 1100 px:
    - closed links not tabbable;
    - opening by keyboard and by mouse;
    - Escape, the backdrop and a second click;
    - Tab out at both ends;
    - destination and current-page links;
    - Settings on phones;
    - the reader;
    - widening while open;
  - the reader rail at 1280 and 1920 px at 28 px:
    - width, labels on one line, the toggle's name and state;
    - Tab order and focus rings;
    - widening and collapsing;
    - the state across chapters, other pages and Back;
  - the home areas × 3 languages × 2 themes × 4 widths:
    - equal cards and three areas with equal side widths;
    - the panel below on tablets and phones;
    - the localized note with no controls or quotations;
    - the landmark and contrast;
  - layouts of seven pages × 3 languages × 2 themes × 4 widths, with the reader at 28 px;
  - regression:
    - the work entry with `auto` and its notice;
    - paging, an explicit link and exact text;
    - the text size across navigation;
    - Settings, the theme and the last chapter.
- `screenshots/`: 64 screenshots.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 005 (passage selection and passage links),** in `data/verification/20261027-001/task-005/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task005.js`: headless Chrome via playwright-core on the real John, 258/258, with no network mocks. Slow loading uses Chrome's network emulation. The run covers:
  - **Default selection** on five pages: the first passage, the only one selected and the only Tab stop; exact text, plain paragraphs in ru/ltr; focus on the heading.
  - **Accessibility tree:** no widget named by verse text.
  - **Styles:** tint and 3 px marker; no text shift.
  - **Mouse:** click selection in place (no reload, no new history entry, no focus ring); a text drag and copy that keep the exact text; Ctrl+C not intercepted.
  - **Touch:** a tap at 360 px.
  - **Keyboard:**
    - one Tab stop, and Shift+Tab back to it;
    - arrows, Home and End, with the passage clear of the app bar;
    - the bounds, Enter and Space (Space does not scroll), Shift+Arrow left alone;
    - 15 rapid presses;
    - the focus ring and the selection together.
  - **History:** selection replaces and paging pushes; Back, Forward and reload restore; a language change keeps the passage and returns focus.
  - **Links:**
    - first, middle and last verses of chapters 1, 6, 8, 11 and 21, on pages 1–3;
    - only the linked chapter is read, with at most one 100-segment lookup;
    - wrong and impossible pages corrected;
    - a URL without a chapter.
  - **Invalid links:** past the end, another chapter, wrong case, verse 0, markup (shown as text, with no dialog), 200 characters (cut and wrapped), empty, plus an impossible page, an unknown chapter and an unknown version; notices in uk and ru at 360 px.
  - **Rapid and slow changes:** quick chapter and page changes, and leaving a link while its lookup runs (no late jump).
  - **Preferences:**
    - `auto` and its notice kept across selection, reload and paging;
    - 28 and 18 px;
    - A−, the theme and *About this text* keep their focus and the selection;
    - the hover colour.
  - **Matrix:** 3 languages × 2 themes × 4 widths × 18 and 28 px. In each: the selection in view, exact text, no overflow, theme tokens, the 3 px accent ring, and contrast on the tint (text and verse numbers ≥ 4.5, marker and ring ≥ 3).
- `regression-task004/`: the task-004 check rerun unchanged, 581/581, with its screenshots.
- `screenshots/`: 19 screenshots.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 006 (research-panel container and the selected passage's context),** in `data/verification/20261027-001/task-006/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task006.js`: headless Chrome via playwright-core on the real John, 142/142, with no network mocks. Slow loading and the offline error use Chrome's network emulation. The run covers:
  - **Resources:** the 14 new strings in en/uk/ru, translated.
  - **Desktop (1280 px):**
    - side by side at about 60/40, the panel at least 340 px, no bar;
    - the exact context: reference, version, language, kind, key, and the excerpt identical to the API text, ru/ltr, reading serif, `pre-wrap`;
    - no controls in the panel; a complementary landmark named for the passage; focus left on the heading;
    - contrast in the panel and on the excerpt;
    - updates by click and by ArrowDown with no reload, focus left on the passage, and the status line;
    - one Tab stop with a 3 px ring and no trap;
    - loading during a slow page change with no stale passage;
    - page and chapter changes, a direct link to another page, an invalid link, a missing page and chapter;
    - offline error with no stale passage, then Retry;
    - 28 px with the navigation expanded.
  - **Tablet** (768 en light, 1100 uk dark):
    - the bar and its button (≥ 44 px, `aria-haspopup`, `aria-expanded`);
    - selection does not open the sheet;
    - Enter opens the right sheet, full height, with the exact context; the page behind does not scroll;
    - focus on its heading; Tab and Shift+Tab stay in it;
    - the accessibility tree: a modal dialog, with the banner, navigation and main out of the tree; the backdrop over the text;
    - Escape, Close and the backdrop close it, with focus back on the button and nothing selected behind;
    - a passage reached by keys stays above the bar;
    - widening to 1300 px closes it with focus on the panel; narrowing moves focus to the bar.
  - **History:** Back with the sheet open updates it; leaving the reader removes it; Forward works again.
  - **Phone** (360 uk dark 18 px, 320 ru light 28 px, 360 en dark 28 px): the bar; a tap selects without opening; the full-screen sheet with the exact context at the reading size, nothing overflowing, a 48 px Close; focus on the heading; Close by tap; Space and Escape; paging.
  - **Matrix:** 3 languages × 2 themes × 18 and 28 px × 320/360/768/1280/1920. Each has the exact localized context, the surface and tint tokens and no overflow; ≥ 1280 has the 60/40 split, narrower widths the sheet.
  - **Regression:** home, tradition, library and Settings have no panel or bar; library → reader.
  - no console or page errors.
- `regression-task005/` (258/258) and `regression-task004/` (581/581): the earlier checks rerun unchanged, with their screenshots.
- `screenshots/`: 34 screenshots.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 007 (the research panel's Original text and Translations),** in `data/verification/20261027-001/task-007/` (gitignored):
- `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt`, `after-sha256.txt`: the uncommitted files before and after this task, the basis of `changed-files.txt`.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- `docker-build-api.txt`, `docker-up-api.txt`, `docker-*-before.txt`, `docker-*-after.txt`: only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task007.js`: headless Chrome via playwright-core, 157/157. Real John data, except in part 3. The run covers:
  - **Resources:** the new and changed strings in en/uk/ru, translated, with the en One/Other and uk/ru One/Few/Many plural forms; the toggle name format.
  - **Desktop (1280 px, real catalogue):**
    - the context unchanged;
    - two H3 disclosure buttons with `aria-expanded` and `aria-controls`, both open, named "Original text, Not available in this copy" and "Translations, Not available in this copy" in Chrome's accessibility tree;
    - the exact Original text and Translations wording, including "the version shown is a translation … Russian (ru)";
    - no links, and no buttons other than the two toggles;
    - only the existing GET requests, the catalogue exactly once;
    - focus left on the heading; 48 px toggles; contrast ≥ 4.5 on the surface;
    - mouse and keyboard toggling (Enter, Space without scrolling), focus kept, the 3 px ring at ≥ 3:1;
    - the Tab order: panel, Original text, Translations, out;
    - the state kept across click and ArrowDown selection, a slow page change (loading state with no sections and no stale passage), a chapter change and Back, with no new catalogue request;
    - offline, then Retry;
    - a direct link to another page, a missing page;
    - 28 px with the navigation expanded: only the excerpt grows.
  - **Work entry** (`/works/john/read`, UI en, dark): the fallback notice and both sections; two catalogue requests in all (the work entry, then one shared by the reader's check and the panel).
  - **Browser-only TEST RESPONSE mocks of `GET /api/text-versions`.** Entries are titled "TEST RESPONSE …", never production data; nothing is stored:
    - a 4 s delay (*Checking…*, `aria-busy`, the reader usable meanwhile);
    - a 500 and an aborted request (*Could not be checked*, the two wordings, never "no other version");
    - *Check again*: one new request only, and focus on the Translations button;
    - four other John versions plus another work: *Not aligned*, the plural, only the other John versions, the §12.2 order (en first; uk first with an explicit preference), lang, badge and kind (Edition included), real links to chapter 1 named with their titles, ≥ 44 px, and no request for their text;
    - plurals for 1, 3, 5, 11 and 21 in uk and ru, and 1 in en.
  - **Tablet sheets** (768 en light, 1100 uk dark):
    - the sections in the sheet;
    - Tab cycles Close → Original text → Translations → Close, and Shift+Tab reverses it;
    - Enter and Space toggle inside the sheet;
    - Escape returns focus to the bar;
    - the state is shared with the side panel across 1300 px and back, and focus moves from a panel toggle to the bar when the panel goes away.
  - **Phones** (360 uk dark 18 px; 320 ru light, 360 en dark and 320 uk light at 28 px): tap selection; the full-screen sheet with both sections; full-width toggles ≥ 44 px; no horizontal overflow; tap toggling; Close; paging.
  - **Matrix:** 3 languages × 2 themes × 18 and 28 px × 320/360/768/1280/1920, with the panel or the sheet. Each has the localized sections in their real states, the excerpt size, the theme surface, contrast ≥ 4.5 and no overflow.
  - **Regression:** home, both traditions, library and Settings have no panel or section; library → reader; a UI language change from the app bar keeps the URL and passage, shows the sections in Russian and leaves the preferred language of texts and the reading size unstored.
  - no unexpected console or page errors.
- `checks/screenshots-task007-list.js`: screenshots only, of the TEST RESPONSE version list at 1280 en light and 360 uk dark, with the banner.
- `regression-task005/` (258/258) and `regression-task004/` (581/581): the earlier checks rerun unchanged, with their screenshots.
- `regression-task006/` (139/142, see its `NOTE.txt`): the task-006 check rerun unchanged. Its three failures are assertions that this task supersedes by design, not regressions:
  - "the panel has no buttons or other controls": it now has the two section buttons;
  - twice, "Tab stays on the sheet's Close button": the sheet now cycles Close → Original text → Translations → Close, still inside the modal sheet, which the task-007 check asserts.

  The other 139 pass.
- `screenshots/`: 58 screenshots. Every screenshot of a mocked failure or of TEST RESPONSE versions carries a visible TEST RESPONSE banner. One has none: `mock-slow-catalogue-checking.png`, where the mock only delays the real catalogue; its file name says so.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 008 (the research panel's Witnesses and Parallels),** in `data/verification/20261027-001/task-008/` (gitignored):
- **Baseline and after-state.**
  - `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt` and `after-sha256.txt` hold the uncommitted files before and after this task; `changed-files.txt` is computed from them.
  - The baseline equals task 007's after-state. `Components/ResearchSection.razor` had been created a few seconds before the baseline was taken, so it is left out of it (`baseline-note.txt`).
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- **Docker** (`docker-build-api.txt`, `docker-up-api.txt`, `docker-image-before-capture.txt`, `docker-*-before.txt`, `docker-*-after.txt`): only the `api` image was rebuilt and its container recreated. PostgreSQL, its volume and the unrelated containers were not touched.
  - The first rebuild (image `5c7e69…`) had today's code.
  - The logged rebuild (`db38dc…`) differs only in `frontend/README.md`, edited in between: only the `COPY frontend/` step missed the cache.
  - The final browser check and smoke ran on `db38dc…`, the regressions on `5c7e69…`. Both images were built from the same app sources.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source), on the final image.
- `browser-checks.txt`, `checks/browser-check-task008.js`: headless Chrome via playwright-core, 163/163, on the final image. Real John data and the real API, except part 2. The run covers:
  - **Preconditions:** the real catalogue has only `synodal-john`, and its version details carry no witness, attestation, parallel, siglum or manuscript field.
  - **Resources:** the six new strings and the reworded scope note in en, uk and ru, translated. The Witnesses and Parallels wording uses:
    - no "removed", "added", "original" or "corrupted" (TXH-03, §12.7);
    - no lacuna or "unattested", and no AI or similarity wording;
    - no number, date or link.
  - **Desktop (1280 px):**
    - the context is unchanged;
    - four H3 disclosure buttons in order (Original text, Translations, Witnesses, Parallels), named "⟨section⟩, Not available in this copy" in Chrome's accessibility tree, all expanded;
    - the exact Witnesses and Parallels sentences, and nothing else in those sections: no digit, list, link or button;
    - no Open, Compare, Show witnesses, filter, AI or *Similar passages* control or label; the panel's only buttons are the four toggles;
    - only the existing GET requests, with the catalogue exactly once, and nothing for witnesses or parallels during the whole visit;
    - toggles at least 44 px high (48 px in the CSS); contrast ≥ 4.5;
    - mouse and keyboard toggling (Enter, Space without scrolling), focus kept, the 3 px ring at ≥ 3:1;
    - Tab order: panel → the four toggles → out;
    - the closed-section state kept across click and ArrowDown selection, a slow page change (loading state with no sections and no stale passage), a chapter change and Back;
    - offline, then Retry;
    - a direct link, a missing page;
    - 28 px with the navigation expanded: only the excerpt grows.
  - **TEST RESPONSE, browser only** (the screenshots carry a banner; nothing is stored):
    - With the real catalogue delayed by 4 s, Witnesses and Parallels are already complete and not busy while Translations is checking.
    - With a 500, they are unchanged while Translations has failed.
    - *Check again* makes one new request and moves focus to the Translations button, through the refactored component.
  - **Tablet sheets** (768 en light, 1100 uk dark, 900 ru dark):
    - Tab cycles Close → Original text → Translations → Witnesses → Parallels → Close, and Shift+Tab reverses it;
    - Enter and Space toggle Witnesses and Parallels in the sheet;
    - Escape returns focus to the bar;
    - the state is shared with the side panel across 1300 px and back, and focus moves from a hidden panel toggle to the bar.
  - **Phones** (360 uk dark 18 px; 320 ru light, 360 en dark and 320 uk light at 28 px):
    - tap selection;
    - the full-screen sheet with the four sections, full-width toggles ≥ 44 px and no overflow;
    - tap toggling of Witnesses and Parallels;
    - Close returns focus;
    - paging keeps the state.
  - **Matrix:** 3 languages × 2 themes × 18 and 28 px × 320/360/768/1280/1920. Each cell has the four localized sections in their real states, the excerpt size, the theme surface, contrast ≥ 4.5 and no overflow.
  - **Regression:** home, both traditions, library and Settings have no panel or section; library → reader works; a UI language change keeps the URL, passage and text, and shows the four sections in Russian.
  - no unexpected console or page errors.
- `regression-task005/` (258/258) and `regression-task004/` (581/581): the earlier checks rerun unchanged.
- `regression-task006/` (139/142) and `regression-task007/` (63/157), each with a `NOTE.txt`: the earlier checks rerun unchanged. Every failure is an assertion that task 007 or 008 supersedes by design:
  - **"Exactly two sections"** (90 of the 94 task-007 failures);
  - **"Only two buttons"**, or none in task 006;
  - **The old Tab sequences.**

  All the other assertions still pass, among them 13 of the 14 task-007 TEST RESPONSE checks: the list of other versions, its order, links and kinds, the plurals, *Checking…*, the 500 and the aborted request. The 14th, the slow catalogue once it arrives, asserts two sections.
- `screenshots/`: 55 screenshots, most scrolled to show Witnesses and Parallels. The two mock screenshots carry a TEST RESPONSE banner.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 009 (the tradition timeline area),** in `data/verification/20261027-001/task-009/` (gitignored):
- **Baseline and after-state.** `baseline-git-status.txt`, `baseline-sha256.txt`, `after-git-status.txt` and `after-sha256.txt` hold the uncommitted files before and after this task; `changed-files.txt` is computed from them. The baseline equals task 008's after-state.
- `build.txt`: `dotnet build ReligionTexts.sln --no-incremental`, 0 warnings, 0 errors.
- **Docker** (`docker-build-api.txt`, `docker-up-api.txt`, `docker-api-image-*.txt`, `docker-*-before.txt`, `docker-*-after.txt`): only the `api` image was rebuilt and its container recreated, after all frontend edits, so the checks ran on the final image. PostgreSQL, its volume and the unrelated containers were not touched.
- `smoke-8080.txt`: `scripts/smoke.ps1`, unchanged and read-only, 29/29 (all 879 verses identical to the source).
- `browser-checks.txt`, `checks/browser-check-task009.js`: headless Chrome via playwright-core, 99/99, against the real app and API. **No response is mocked**; the slow and offline cases use Chrome's network emulation. The run covers:
  - **Preconditions:** the real catalogue has one version (work `john`), and no catalogue or version-details field carries a date, dating, era or composition value.
  - **Resources:** the four strings in en, uk and ru, translated. They contain no number, date, era label, century or *c.* marker. The title uses the §17 glossary term, and the second sentence limits the statement to this copy.
  - **Christianity journey (1280 px, en light):**
    - home → the Christianity card opens the page, with the H2 section between the header and the works;
    - the headings run H1, H2, H2, H3 with no skipped level;
    - the exact text of the area, and inside it no control, graphic, list or date-like text;
    - the editorial draft label is kept;
    - the works list is unchanged: count line, *Read this work* (`works/john/read`), Settings link, version card (`read/synodal-john/1`);
    - opening the page requests only the catalogue, once;
    - contrast ≥ 4.5.
  - **Keyboard:** from the H1, the next Tab stop is *Read this work: Gospel of John*, so the area has no Tab stop. Enter opens `/read/synodal-john/1?auto=en`, where John.1.1 equals the API text character for character. Back returns to the same page, and the version card's Read opens the version.
  - **Buddhism journey:** home → the Buddhism card shows the same state without the undated note, and the empty catalogue state, the H1/H2/H2 headings and the draft label are kept. Switching Buddhism → Christianity → Buddhism through the navigation shows no stale note.
  - **Network (uk dark):**
    - With 2.5 s latency, the area is already shown, with no undated note, while the works load; the note appears once they are listed.
    - Offline, the works section shows its error with Retry and the area shows no undated note.
    - Back online, Retry brings the note back.
  - **Matrix:** 2 traditions × 3 languages × 2 themes × 320/360/768/1280/1920. Each cell has the localized area, `html lang`, the theme, contrast ≥ 4.5, no horizontal overflow, the draft label, and either the John entry (Christianity) or the empty state (Buddhism).
  - **System theme:** with an OS dark preference the page is dark and passes contrast.
  - **UI language change:** switching to Українська from the app bar keeps the URL and shows the area in Ukrainian.
  - **Regression:** home, library, Settings, an unknown tradition and the reader have no timeline area.
  - no unexpected console or page errors.
- `screenshots/`: 42 full-page screenshots, all real responses, so none carries a banner:
  - the journeys and the reader;
  - loading and offline;
  - the system theme with a language change;
  - matrix cells: every language and theme at 360 and 1280, plus 320/768/1920 for en light and ru dark.
- **Earlier task checks were not rerun**, as the task asked for verification focused on this change. Their tradition-page assertions predate the timeline area. The journeys home → traditions → work → reader, the navigation and the other pages are exercised above.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 010 (the fragmentary-sample manifest; documentation only),** in `data/verification/20261027-001/task-010/` (gitignored):
- **Baseline and after-state.** `baseline-*.txt` and `after-*.txt` hold the git status and SHA-256 of the uncommitted files; `changed-files.txt` is computed from them. The baseline equals task 009's after-state.
- **`sources/`**, the inspected primary sources as retrieved on 2026-10-29, with `SHA256SUMS.txt`:
  - the DDbDP record at the pinned commit (`ddb1089-pinned.xml`), the HGV metadata record (`hgv1089-pinned.xml`), the idp.data README, and the GitHub commit response that pins them;
  - the papyri.info page of the record, captured in headless Chrome: page text, edition DOM with code points, and a screenshot;
  - the ten EpiDoc Guidelines 9.8 pages quoted in the manifest, as HTML and extracted text;
  - the CC BY 3.0 legal code;
  - `ddbdp-scan-1001-1099.txt`, the selection scan.
- **Text checks on the manifest** (`manifest-checks.txt`; node scripts; no build or runtime check was needed for documentation):
  - the quoted edition markup is byte-identical to the record;
  - each of the 42 Greek strings in the manifest occurs in the record, the HGV record or the captured page;
  - of 49 double-quoted strings, the 33 that are quotations all occur in the saved sources. The other 16 are the manifest's own proposed labels (3) or regex spans across table cells and XML attributes (13).
- **The saved record:** `docs/demo-samples/fragmentary-greek/source/` passes `sha256sum -c`, and its Git blob equals the one upstream.
- `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 011 (the isolated fragmentary Greek demonstration),** in `data/verification/20261027-001/task-011/` (gitignored):
- **Baseline and after-state.** As in task 010. The baseline equals task 010's after-state.
- **Build.** `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors.
- **Docker.** Only the project api image was rebuilt and the api container recreated (`docker-build-api-*.txt`). PostgreSQL and the volumes are untouched (`docker-*-before.txt`, `docker-*-after.txt`).
- **Browser checks:** `checks/browser-check-task011.js`, run in the installed Chrome via playwright-core against the real app; 91/91 in `browser-checks.txt`.
  - **The file.** The served file has the reviewed SHA-256 and equals both copies.
  - **The text.** The browser derives each line from the served XML (DOMParser), independently of the app's parser. For every line, the markings, their nesting, their extents and the source text equal that derivation. Line numbers and word continuation match.
  - **The readings.** The other reading of each correction or regularization never appears in the line. Each note's two readings equal the XML.
  - **Accessibility.** No source letter is hidden from screen readers. Chrome's accessibility tree is saved for en, uk and ru.
  - **Keyboard.** From Settings by Tab and Enter; the Tab order through the page; the note markers and "Back to line" buttons; the raw-XML disclosure.
  - **Texts.** Every label and text matches the resources in en, uk and ru.
  - **Matrix.** 5 widths × 2 themes × 3 languages, checked for: contrast ≥ 4.5:1, a non-colour cue for every marking, targets ≥ 44 px, and no horizontal scroll.
  - **Size and zoom.** Reading sizes 16 and 28, and 200 % zoom.
  - **Glyphs.** No missing glyph.
  - **Failure states.** Offline, then Retry (Chrome network emulation). An altered file shows the integrity error, and an HTTP 500 shows the error state; both were rewritten in the test browser only.
  - **Isolation.** No demonstration link or text on the home page, the library, both tradition pages, the John reader or the research panel. The catalogue API is byte-for-byte unchanged.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **Other files:**
  - `screenshots/`;
  - `checks/`: the XML comparison, the accessibility snapshots, the Tab order and the fonts;
  - `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 012 (the reader breadcrumb),** in `data/verification/20261027-001/task-012/` (gitignored):
- **Baseline and after-state.** As before. The baseline equals task 011's after-state.
- **Build.** `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors.
- **Docker.** Only the project api image was rebuilt and its container recreated. PostgreSQL and the volumes are untouched.
- **Browser checks:** `checks/browser-check-task012.js`, in the installed Chrome via playwright-core against the real app; 55/55 in `browser-checks.txt`.
  - **Real corpus.** Expected titles and chapter labels come from the API; the UI strings from the resources.
    - **Journeys:** Home → Christianity → Read, and the work entry `/works/john/read` (automatic version). No breadcrumb link leads to `/works/` or another version.
    - **Chapters:** Next and Previous, 1 → 4 → 3. In every recorded DOM state, the current item equals the chapter heading and the URL. The chapter select also checked, to Chapter 21.
    - **Deep links:** with a page, without a page (corrected in place), a passage of another chapter (its notice), a missing chapter (no current item), `?auto=`, and an unknown version (no breadcrumb).
    - **Destinations and keyboard:** Shift+Tab from the heading reaches the two links with the focus ring. Enter opens the tradition page. Back restores the URL, page and passage. Home opens `/`. John.1.1 and the reader's controls are unchanged.
    - **Research sheet** at 360 and 768: open, then Escape.
    - **Matrix:** en/uk/ru × light/dark × 360/768/1280/1920, checked for texts, link targets, `aria-current`, `lang`, contrast ≥ 4.5:1 and no horizontal scroll. Also 320 px at reading size 28 (wrapping; link spacing per WCAG 2.5.8).
    - **Language change** in the reader; offline, then Retry.
    - **Other breadcrumbs** unchanged; the catalogue API byte for byte the same.
  - **MOCKED** (one response rewritten in the test browser, labelled so in the file):
    - an unmapped work key, which gets no tradition item;
    - a 113-character title at 320 px, which wraps;
    - an unavailable catalogue list, which leaves the breadcrumb unchanged.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **Other files:** `screenshots/`, `changed-files.txt`, `limitations.txt`.

**Run 20261027-001, task 013 (the Coptic sample, preparation only),** in `data/verification/20261027-001/task-013/` (gitignored):
- **Baseline and after-state.** As before. The baseline equals task 012's after-state.
- **Source check:** `checks/source-check-task013.js` (Node, read-only); 26/26 in `source-checks.txt`. It checks:
  - **integrity:** the stored record is byte-identical to the downloads at the pinned commit and at the last commit touching it. Its SHA-256 matches `SHA256SUMS`, and its git blob equals GitHub's listing;
  - **licences:** the statements in the record, the `.tt` file, `meta.json` and the README;
  - **the excerpt:**
    - its boundaries, byte range, range hash and markup;
    - the extraction rule (no character changed) and its cross-check with the `.tt` bound groups;
    - NFC and NFD, scripts, Unicode 16.0.0 properties and combining sequences;
  - **DDbDP:** the record's licence and the markup the manifest compares;
  - **the manifest:** its quoted lines, markup, hashes and range, and that it reproduces no translation.
- **Fetched evidence** (`source-fetch/`):
  - the pinned record copies, the `.tt` file, the README and the `meta.json` entry;
  - the DDbDP record;
  - the Zenodo and GitHub metadata;
  - the papyri.info page view and the IANA subtag entries.
- **Excerpt outputs:** `excerpt-lines-8-10.txt`, `excerpt-range-bytes.xml`, `excerpt-codepoints.tsv`, `excerpt-combining-sequences.txt`.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **No build and no Docker action:** documentation and source only.
- **Other files:** `changed-files.txt`, `limitations.txt`, and the Docker state before and after (unchanged).

**Run 20261027-001, task 014 (the Coptic script specimen),** in `data/verification/20261027-001/task-014/` (gitignored):
- **Baseline and after-state.** The baseline is task 013's recorded after-state. Every file this task did not touch has the same hash (`checks/baseline-reconciliation-*`).
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors. Only the api image was rebuilt and its container recreated. PostgreSQL and the volumes were not touched.
- **Browser check:** `checks/browser-check-task014.js` (real Chrome via playwright-core); 83/83 in `browser-checks.txt`. It checks:
  - **Files:** the shipped and served file against the reviewed bytes and the range hash. An extraction written for the check, independent of the app's parser, is compared with task 013's.
  - **Text:** each line is one text node equal to that extraction, with its `lang`/`dir`, styles and platform fonts (CDP).
  - **Pixels:** all 12 combining sequences at reading sizes 16 and 28, light and dark, device scale 4, and at 200% and 400% zoom.
    - Measurements are in `checks/ink-analysis.json`, and close-ups in `screenshots/closeup-*`.
    - **CONTROL**, with the font overridden in the test browser only: the same checks flag Segoe UI Historic (9 of 9 sequences) and the reading stack (6 of 9).
  - **Matrix:** en/uk/ru × light/dark × 360/768/1280/1920, and reading sizes 16 and 28 at each width and at 200% and 400% zoom. It checks exact lines, localized labels, verbatim notices, no sideways scroll, no stroke or bound group split, and contrast.
  - **Accessibility:** the accessibility tree in en, uk and ru, and the keyboard order with focus rings.
  - **Navigation:** the Settings links, the breadcrumb and the back link, and a language switch in the open page.
  - **MOCKED:** a slow file (loading), a changed byte (integrity), and HTTP 500 then Retry. Also offline, then Retry.
  - **Isolation:** the API, home, library, tradition pages, reader and research panel. The Greek demonstration still works.
  - **Console:** no console errors.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **Other files:** `changed-files.txt`, `limitations.txt`, and the Docker state before and after.

**Run 20261027-001, task 015 (the Coptic specimen's self-hosted font),** in `data/verification/20261027-001/task-015/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 014's recorded after-state (183 files).
- **Font source** (`font-source/`):
  - the release archive `NotoSansCoptic-v2.004.zip` and the release listing;
  - Google Fonts' `METADATA.pb`, `upstream_info.md`, font and `OFL.txt`;
  - the OFL text from openfontlicense.org.
- **Font inspection** (`checks/font-inspect.js`, read-only, no dependencies):
  - the name, OS/2, cmap and layout tables of the four builds in the archive, and of the shipped file;
  - `checks/ofl-vs-openfontlicense.diff.txt`;
  - `checks/installed-fonts-noto-coptic.txt` (no Noto or Coptic font installed).
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors.
  - Only the api image was rebuilt and its container recreated. PostgreSQL and the volumes were not touched.
  - `checks/image-files-sha256.txt` lists the files of the image checked.
- **Browser check:** `checks/browser-check-task015.js`, adapted from task 014's; 104/104 in `browser-checks.txt`, on the final image. It checks:
  - **Font files:** the shipped files against the release archive (read entry by entry) and against Google Fonts' copy; the licence text; the served bytes; the `@font-face` rule and its scope.
  - **The font in use:**
    - CDP platform fonts: web font or installed;
    - the font's network response and its hash;
    - `document.fonts` and the CSSOM;
    - a stack reduced to the web font alone;
    - CONTROL with the request blocked.
  - **Pixels:** all 12 marks, the same configurations as task 014, with close-ups. CONTROL: Segoe UI Historic and the reading stack.
  - **Matrix and threshold:**
    - the matrix of task 014, plus web-font-only platform fonts on every page and the localized font notice and link;
    - width sweeps of the container threshold (`checks/container-sweep.json`), for the web font and for the fallback.
  - **As in task 014:** navigation, accessibility tree and keyboard (now 8 stops), the MOCKED states, and isolation, with no font request on the other pages.
  - **Regression:** the Greek demonstration and the real John reader, with fonts and verse text.
  - **Superseded runs:** the two earlier runs are kept in `run1-superseded/` and `run2-superseded/` (see `limitations.txt`).
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical, on the final image.
- **Other files:** `changed-files.txt`, `limitations.txt`, the after-state hashes and the Docker state before and after.

**Run 20261027-001, task 016 (Classical Chinese source preparation),** in `data/verification/20261027-001/task-016/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 015's recorded after-state (186 files).
- **Source** (`source-fetch/simingrenjian-p10/`):
  - `pinned-revision.raw`, the stored record, 602 bytes; and `first-revision-2034850.raw`;
  - `provenance.json`: the HTTP headers, the SHA-1 match, the page history with proofreading status, the licence messages and the Commons file metadata;
  - both versions of the Wikimedia Terms of Use: the current one (revision 598588) and the 2014–2023 one (`oldid` 98524);
  - the scan's page 10 (JPEG, 1,920 px) and enlarged crops: 爲 in columns 2 and 8, 冊 in column 3.
- **Not used** (`source-fetch/probe/`): the candidates compared while choosing. `page.wikitext` there is a Wikimedia 404 page, from a request whose title the shell garbled.
- **Checks** (`checks/`):
  - read-only fetch helpers: `ws-api.js`, `ws-pin.js`, `fetch-scan-and-terms.js`;
  - `excerpt-analysis.js` and `excerpt-analysis.json`: byte offsets, range hashes and characters;
  - `iana-registry-extract.txt`;
  - `UnicodeData.txt`, with its lines for the ideograph range in `unicodedata-cjk-urO.txt`.
- **No build, browser matrix or image rebuild:** documentation and one source record only, as the task allows.
  - The API and source smoke was run once on the unchanged app (`smoke.txt`).
  - Docker state before and after: no container was recreated.
- **Other files:** `changed-files.txt`, `limitations.txt` and the after-state hashes.

**Run 20261027-001, task 017 (corrections to task 016),** in `data/verification/20261027-001/task-017/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 016's recorded after-state (190 files).
- **Incident containment:**
  - `incident-user-agent.txt`: redacted facts, root cause and preventive change;
  - `checks/privacy-grep.txt`: the search of task 016's and 017's evidence and this session's scratchpad for email-like strings. The only matches are the Creative Commons page's own contact domain.
- **Policy texts** (`policy/`):
  - the Meta-Wiki legal note on CC BY-SA 4.0 (revision 29883327) and its parent consultation page;
  - the CC BY-SA 3.0 Unported legal code as served, with a text extraction;
  - `fetch-log.jsonl`: status, final URL and SHA-256 per request.
- **Helper:** `checks/fetch-public.js`, read-only, which sends only the anonymous identifier `source-check/1.0`.
- **No build, browser run or image rebuild:** documentation only. The API and source smoke was run once on the unchanged app (`smoke.txt`). Docker state before and after.
- **Other files:** `changed-files.txt` and the after-state hashes.

**Run 20261027-001, task 018 (the Classical Chinese script specimen),** in `data/verification/20261027-001/task-018/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 017's recorded after-state (190 files).
- **Rights check before display:**
  - `checks/rights-check.js`: read-only, sends only `source-check/1.0`;
  - `rights/`: the responses, `fetch-log.jsonl`, `rights-summary.txt` and `findings.txt`.
- **Fonts:**
  - `checks/font-cmap.js`: a read-only cmap reader for `.ttf` and `.ttc`;
  - `checks/font-cmap-installed.json`: coverage of the 124 code points in the installed Han candidates;
  - `checks/installed-han-candidates.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
  - Only the api image was rebuilt and its container recreated (`docker-build.txt`).
  - PostgreSQL and the volumes were not touched.
- **Browser check:** `checks/browser-check-task018.js` (real Chrome via playwright-core); 56/56 in `browser-checks.txt`.
  - **Facts:** `checks/dom-facts-1280-en-light.json`, `platform-fonts-1280-en-light.json`, `line-breaks.json`, `glyph-forms-fonts.json`, `independent-extraction.json`, `aria-snapshot-main-en.txt`, `tab-order-en.txt`; screenshots in `screenshots/`.
  - **Superseded first run:** in `run1-superseded/` (see `limitations.txt`). It failed only because Chrome names the installed JhengHei by its localized family name, 微軟正黑體.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **Other files:** `changed-files.txt`, `limitations.txt`, the after-state hashes and the Docker state before and after.

**Run 20261027-001, task 019 (the Classical Chinese serif font),** in `data/verification/20261027-001/task-019/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 018's recorded after-state (194 files).
- **Font sources** (`font-source/`): public, unauthenticated downloads with the generic User-Agent `source-check/1.0`, through `checks/fetch-public.js`.
  - `meta/`: the release and tag metadata, the repository trees, the Serif README and NEWS;
  - `tag-raw/`: the tagged repository files;
  - `release-zip/` and `release-zip-cjktc/`: the release archives;
  - `release-extract*/`: their extracted entries;
  - `extracted-hashes.txt`, plus `fetch-log.jsonl` in each folder.
- **Font facts:**
  - `checks/font-inspect.js`: read-only, adapted from task 015;
  - `font-inspect-release.json`, `font-inspect-candidates.json` and `font-inspect-shipped.json`;
  - `checks/specimen-codepoints.json`: the 125 code points;
  - `checks/license-vs-openfontlicense.*`: the licence compared with the canonical OFL text.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
  - Only the api image was rebuilt and its container recreated (`docker-build.txt`).
  - PostgreSQL and the volumes were not touched.
- **Browser check:** `checks/browser-check-task019.js` (real Chrome via playwright-core); 59/59 in `browser-checks.txt`.
  - **Facts:** `checks/dom-facts-1280-en-light.json`, `platform-fonts-1280-en-light.json`, `font-transfer-1280-en-light.json`, `line-breaks.json`, `glyph-forms-fonts.json`, `independent-extraction.json`, `aria-snapshot-main-en.txt`, `tab-order-en.txt`; screenshots in `screenshots/`.
  - **Superseded first run:** in `run1-superseded/` (see `limitations.txt`). It stopped at 17/20 on three defects of the check script:
    - a CSS pattern that matched "local()" in a comment;
    - Blazor's comment marker counted as a node;
    - the default CDP buffer, too small for the 24.5 MB body.

    No app change was made between the runs.
- **API smoke** (`smoke.txt`): 29/29, all 879 verses identical.
- **Other files:** `changed-files.txt`, `limitations.txt`, the after-state hashes and the Docker state before and after.

**Run 20261027-001, task 020 (the RTL source sample),** in `data/verification/20261027-001/task-020/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 019's recorded after-state (196 files).
- **Sources:** public, unauthenticated requests with the generic User-Agent `source-check/1.0` only, through `checks/fetch-public.js` (task 019's helper).
  - `source-meta/`: the GitHub repository, release, tag and tree metadata, the licence, README, VERSION and catalogue at the tag, the item's history and other versions, the work page, Wikidata, the IANA registry, `UnicodeData.txt`, `Scripts.txt`, UAX #9 and UAX #14;
  - `candidates/`: the four items looked at;
  - `fetch-log.jsonl` in each folder.
- **Checks:**
  - `checks/hebrew-analysis.js` and `hebrew-analysis.json`: segmentation, byte ranges, hashes, code points, normalization and direction;
  - `checks/font-inspect.js`, task 019's script with Hebrew counts, and `font-inspect-hebrew.json`;
  - `checks/installed-fonts.txt`;
  - `checks/link-check.txt`: the relative links in the changed docs, 187 checked, none broken;
  - `privacy-check.txt`: the request headers and hosts, and no personal data in the new files.
- **Not run:** no build, browser check or Docker change, because no app file changed. The API and source smoke was run (`smoke.txt`).
- **Other files:** `changed-files.txt`, `limitations.txt`, the after-state hashes and the Docker state before and after.

**Run 20261027-001, task 021 (correction of the Hebrew manifest's quotations),** in `data/verification/20261027-001/task-021/` (gitignored):
- **Baseline:** captured before the first edit. It equals task 020's recorded after-state (201 files).
- **The correction:**
  - `checks/MANIFEST-before-task021.md`: the manifest as task 020 delivered it;
  - `checks/manifest-corrections.json`: each changed line and column, with the old and new runs.
- **Source-data inspection** (one-off scripts in the session scratchpad, not a reusable harness):
  - `checks/hebrew-audit-before.json` and `hebrew-audit-after.json`: every Hebrew run in the manifest, this document, README and ROADMAP, compared with the sources code point by code point;
  - `checks/hebrew-variant-check.txt`: words that have more than one spelling across the sources;
  - `checks/hebrew-phrase-check.txt`: multi-word phrases as exact substrings;
  - `checks/table-verification.txt`: each §3 cell's UTF-8 bytes against its byte range, and each stated range hash.
- **Not run:** no network request, build, browser check or Docker change.
- **API and source smoke:** `smoke.txt`.
- **Other files:** `changed-files.txt`, `limitations.txt`, the after-state hashes and the Docker state before and after.

**Run 20261027-001, task 022 (the pointed Hebrew specimen),** in `data/verification/20261027-001/task-022/` (gitignored):
- **Inventory:**
  - the baseline, captured before the first edit (201 files, equal to task 021's after-state);
  - the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Docker:** only the api image was rebuilt and its container recreated (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). PostgreSQL, the volumes and other containers were untouched (`docker-ps-*`, `docker-volumes-*`).
- **Real browser:** `checks/browser-check-task022.js`, driving the installed Chrome 156 headless through playwright-core, and its output `browser-checks.txt` (68/68). The `checks/` folder also holds:
  - the independent byte-range extraction;
  - DOM facts and CDP fonts;
  - the mark-order control and line wraps;
  - the accessibility snapshot and the tab order.
- **Screenshots:** `screenshots/`. They cover en/uk/ru in both themes, every width and size, 3× close-ups of each line, the controls, and the error states.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`. No external request was made. `checks/request-origins.txt` records every request of Settings and the Hebrew page in en, uk and ru: all go to the local app.

**Run 20261027-001, task 023 (the Hebrew specimen's self-hosted font),** in `data/verification/20261027-001/task-023/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (205 files, equal to task 022's after-state), the after-state and `changed-files.txt`.
- **Source of the font:**
  - `download/`: the release list, the tag and repository metadata, the release archive, Google Fonts' listing and `METADATA.pb`, each fetched with the User-Agent `source-check/1.0` (`download/fetch-log.jsonl`);
  - `download/extracted/`: the Regular builds and licence files of the archive.
- **Inspection:**
  - `checks/font-inspect-release.json`: the name, OS/2, cmap and layout facts of the five Regular builds;
  - `checks/archive-entries-sha256.txt`;
  - `checks/google-fonts-blob-comparison.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Docker:** only the api image was rebuilt and its container recreated (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). PostgreSQL, the volumes and other containers were untouched (`docker-ps-*`, `docker-volumes-*`).
- **Real browser:** `checks/browser-check-task023.js` (task 022's check with the font expectations changed and the font checks added) and its output `browser-checks.txt` (74/74). The `checks/` folder also holds:
  - the font transfer and CDP fonts;
  - the mark-order control with pixel differences;
  - line wraps, the accessibility snapshot and the tab order;
  - `checks/probe-shin/`, the probe that showed anti-aliasing jitter in repeated captures.
- **Screenshots:** `screenshots/`. They cover en/uk/ru in both themes, every width and size, 3× close-ups of each line, the controls, the font fallback and the error states.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`, with `checks/request-origins.txt`.

**Run 20261027-001, task 024 (source specification for one Gospel parallel),** in `data/verification/20261027-001/task-024/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (207 files, equal to task 023's after-state), the after-state and `changed-files.txt`.
- **Source:** `source/`:
  - Project Gutenberg's landing page and HTML for eBook #36264, fetched with the User-Agent `source-check/1.0` only;
  - the Internet Archive catalogue search that pointed to it;
  - `source/fetch-log.jsonl`.
- **Read-only checks:**
  - `checks/section72-columns.js` → `.json`: §72's heading, the table-of-contents lines of §72 and §73, and the verse numbers printed in each column;
  - `checks/john-bounds.js` → `.json`: the source's John 6:1, 6:13 and 6:14 beside the local API's verses with the same keys.
- **Real browser:** `checks/anchor-links.js` → `checks/anchor-links.txt` (11/11, including a control) and two screenshots in `screenshots/`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Docker:** `docker-ps-*` and `docker-volumes-*`, unchanged; no image was rebuilt.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 025 (the Parallels demonstration),** in `data/verification/20261027-001/task-025/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (208 files, equal to task 024's after-state), the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Docker:** only the api image was rebuilt and its container recreated (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). PostgreSQL, the volumes and other containers were untouched (`docker-ps-*`, `docker-volumes-*`).
- **Real browser:** `checks/browser-check-task025.js` and its output `browser-checks.txt` (55/55, including three controls). The `checks/` folder also holds:
  - `demo-requests.txt`: the demonstration's requests (none);
  - `tab-order-en.txt`;
  - `aria-snapshot-main-en.txt`.
- **Screenshots:** `screenshots/`. They cover every language, theme and width, the reflow widths, the focus ring on the section button, and the reader reached from the anchor link.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 026 (witness and attestation source specification),** in `data/verification/20261027-001/task-026/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (210 files, equal to task 025's after-state), the after-state and `changed-files.txt`.
- **Source evidence:** `checks/line-evidence.js` and its output, `checks/line-evidence.txt`. They hold:
  - the SHA-256 of the reused files (all match);
  - the markup of each edition line;
  - the HGV fields quoted in the manifest.

  The script reads local files only.
- **Docker:** unchanged, and no image was built (`docker-ps-*`, `docker-volumes-*`).
- **Other files:** `limitations.txt` and `privacy-check.txt` (no external request).

**Run 20261027-001, task 027 (the Witnesses demonstration),** in `data/verification/20261027-001/task-027/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (211 files, equal to task 026's after-state), the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Docker:** only the api image was rebuilt and its container recreated (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). PostgreSQL, the volumes and other containers were untouched (`docker-ps-*`, `docker-volumes-*`).
- **Real browser:** `checks/browser-check-task027.js` and its output `browser-checks.txt` (69/69, including controls). The `checks/` folder also holds:
  - `demo-requests.txt`: the page's requests (the local asset only);
  - `tab-order-en.txt`;
  - `aria-snapshot-panel-line{1,4,5,6}-en.txt`;
  - `sheet-tab-before-fix.txt`: the Tab escape observed before the `reader.js` change.
- **The transcription demonstration after the refactor:**
  - `checks/fragmentary-dom.js` recorded its DOM before and after (`before-` and `after-fragmentary-dom-{en,uk,ru}.html`).
  - `checks/dom-compare.js` writes `checks/fragmentary-dom-compare.txt`. The bytes differ only by component-boundary comments and indentation whitespace, and are identical once those are set aside.
- **Screenshots:** `screenshots/`. They cover:
  - every language, theme and width, with line 5 selected (the sheet open below 1280 px);
  - the panel at lines 4, 5 and 6, and the open details;
  - the chips in both themes;
  - the reading sizes and the reflow widths.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 028 (timeline source and display specification),** in `data/verification/20261027-001/task-028/` (gitignored):
- **Inventory:** the baseline, captured before the first edit, the after-state and `changed-files.txt`.
  - This time the baseline lists every tracked and untracked file (259).
  - Its 220 files of task 027's after-state are byte-identical to it.
- **Sources:** `sources/`, fetched with only the User-Agent `source-check/1.0`:
  - the TEI `att.datable.w3c` and `teidata.temporal.w3c` pages;
  - W3C XML Schema Part 2, 1.0 Second Edition and 1.1;
  - the EpiDoc 8.13 schema;
  - the EpiDoc *Date of origin* page and HGV appendix;
  - 18 neighbouring HGV records at the pinned commit (`hgv-neighbours.SHA256SUMS`).
- **Source evidence:** `checks/year-convention.js` writes `checks/year-convention.txt`. It reads local files only. It holds:
  - the hashes of the reused HGV record (both copies match);
  - all 14 quotations, found verbatim;
  - the neighbouring dates;
  - the mapping.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Docker:** unchanged, and no image was built (`docker-ps-*`, `docker-volumes-*`).
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 029 (timeline demonstration),** in `data/verification/20261027-001/task-029/` (gitignored):
- **Inventory:** the baseline, captured before the first edit (260 files, identical to task 028's after-state), the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Runtime:** only the project's `api` image was rebuilt and its container recreated (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). The database container and every volume are unchanged (`docker-ps-*`, `docker-volumes-*`).
- **Browser:** `checks/browser-check-task029.js` writes `browser-checks.txt`: 54/54 in headless Chrome. It also writes the requests made on entering the page (none), the Tab order, the keyboard disclosure record and accessibility snapshots, and 26 full-page screenshots in `screenshots/`. `checks/figure-shots-task029.js` adds element shots of the legend, figure and table at 360 px.
- **Strings:** `checks/tl-strings.json`, inserted by `checks/insert-strings.js`, which keeps each file's BOM and line endings and refuses duplicates.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 030 (acceptance-gap audit),** in `data/verification/20261027-001/task-030/` (gitignored):
- **Inventory:** the baseline before the first edit (262 files, identical to task 029's after-state), the after-state and `changed-files.txt`. Only documentation changed.
- **Browser:** `checks/browser-check-task030.js` writes `browser-checks.txt`: 30/31 in headless Chrome 156 at 360 px (§2.28). The one failure is the finding about the tick labels inside the image.
  - **First run** (`browser-checks-run1.txt`): 25/30. All five failures came from the check itself. Four counted, as clipped content, the table header that is deliberately hidden at 1 px for screen readers. One used a pattern that missed the YAML quote in the accessibility snapshot. Both checks were corrected, and the img check was added, before the second run.
  - **Other output:** `checks/aria-snapshot-timeline-en-360.txt` and `checks/requests-task030.txt` (no request to another origin). The screenshots are in `screenshots/`: the figure, the legend, the table, the opened details, the viewport and the full page at 360 px in en/light, and the figure and table in uk/dark and ru/dark.
  - **The axis ends:** `checks/axis-labels-1280-task030.js` writes `checks/axis-labels-1280.txt` and `screenshots/timeline-plot-en-light-1280.png`.
- **API and source smoke:** `smoke.txt`.
- **Docker:** unchanged, and nothing was built or rebuilt (`docker-ps-*`, `docker-volumes-*`).
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 031 (breadcrumb link targets),** in `data/verification/20261027-001/task-031/` (gitignored):
- **Inventory:** the baseline before the first edit (262 files, identical to task 030's after-state), the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Runtime:** only the `api` image was rebuilt and its container recreated with `--no-deps` (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). The database container, the volumes and the unrelated containers are unchanged (`docker-*-before/after.txt`).
- **Browser:** `checks/browser-check-task031.js` has three modes.
  - **`before`** writes `browser-checks-before.txt` (2/2): the link boxes before the change (19 px high; "Home" 38.2 px wide) and `checks/styles-before.json`.
  - **`after`** writes `browser-checks-after.txt` (31/37). The 240-page matrix passed 11/11. The six failures are the keyboard checks that opened the reader at the wrong page (§2.29).
  - **`keyboard`** writes `browser-checks-keyboard.txt` (26/26): the keyboard part again, with the reader's own URL.
  - **Also:** `checks/reader-url-probe-task031.js` writes `checks/reader-url-probe.txt`, and `checks/focus-shots-task031.js` takes the focus-ring screenshots with a margin.
- **Screenshots:** `screenshots/`:
  - before and after, the reader breadcrumb at 1280 and 360 px;
  - after, the reader in ru/dark/360 and uk/dark/768, the tradition page in uk/light/768, the timeline demonstration in en/dark/1920, the Hebrew demonstration in ru/light/360;
  - two focus rings: the reader in en/light/360 and the timeline in en/dark/1280.
  - `after-reader-focus-ring-en-light-360.png` is an element shot cropped at the nav's edges, so it cuts the ring off. The margin shots replace it.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 032 (timeline clarity),** in `data/verification/20261027-001/task-032/` (gitignored):
- **Inventory:** the baseline before the first edit (262 files, identical to task 031's after-state), the after-state and `changed-files.txt`.
- **Build:** `checks/dotnet-build.txt`: 0 warnings, 0 errors.
- **Runtime:** only the `api` image was rebuilt and its container recreated with `--no-deps` (`checks/docker-build-api.txt`, `checks/docker-up-api.txt`). The database container, the volumes and the unrelated containers are unchanged (`docker-*-before/after.txt`).
- **Browser:** `checks/browser-check-task032.js` has two modes.
  - **`before`** writes `browser-checks-before.txt` and `checks/record-before.json`: texts, the image's accessibility children, geometry, era wraps, and the other demonstrations' visible text.
  - **`after`** writes `browser-checks-after.txt` (16/16) and `checks/ax-snapshot-{en,uk,ru}-1280.txt`.
  - **Run 1:** `browser-checks-after-run1.txt` (8/16, the check's own errors), diagnosed by `checks/probe-task032.js` → `checks/probe-task032.txt`.
- **Screenshots:** `screenshots/`:
  - before: the figure in en/light/1280, the figure and table in uk and ru dark at 360 px;
  - after: the figure in en/light and ru/light at 1280, en/dark at 1920, uk/light and ru/dark at 768, and en/light, uk/dark and ru/dark at 360. Also the uk and ru tables at 360, and the open details in uk/dark at 360. In that last element shot the sticky app bar covers its top.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 033 (automated accessibility scan, report only),** in `data/verification/20261027-001/task-033/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 032's after-state), the after-state and `changed-files.txt`. Documents only.
- **Tool:** `axe-acquisition.txt` gives the source, version, publish date, integrity check and the request headers sent.
- **Scan:** `checks/axe-scan-task033.js`, with its output in `checks/scan-console.txt`, `scan-log.txt` (one line per scan) and `checks/scan-summary.json`.
- **Raw results:** `raw/*.json`, 158 files, one per scan. Each holds axe's full `violations` and `incomplete` objects, the ids of the rules that passed or did not apply, the engine, the runner and environment, the options, the URL and the state.
- **Grouping:** `checks/aggregate-task033.js` writes `axe-aggregate.txt`: by rule and element, by root cause, and coverage per route.
- **Inspection:** `checks/probe-task033.js` writes `checks/probe-task033.txt`, and `checks/probe2-task033.js` writes `checks/probe2-task033.txt`.
- **Screenshots** of every scanned expanded state in en: `screenshots/`.
- **No build, no smoke and no service change:** a report-only task; no new runtime problem was seen.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 034 (V1 and V2 fixed),** in `data/verification/20261027-001/task-034/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 033's after-state), the after-state and `changed-files.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt and its container recreated (`api-rebuild.txt`). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Behaviour:** `checks/v1v2-task034.js`, run before and after the change. Its output is `checks/v1v2-before.txt`/`.json` and `checks/v1v2-after.txt`/`.json`, with screenshots in `screenshots/`.
- **axe rerun:** `checks/axe-rescan-task034.js`, with `scan-log.txt`, `checks/scan-console.txt`, `checks/scan-summary.json`, 59 raw results in `raw/` and the comparison with task 033 in `axe-compare.txt`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 035 (I1a and V4 fixed in the reader),** in `data/verification/20261027-001/task-035/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 034's after-state), the after-state and `changed-files.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt and its container recreated (`api-rebuild.txt`). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Behaviour:** `checks/reader-task035.js`, run before and after the change. Its output is `checks/reader-before.txt`/`.json` and `checks/reader-after.txt`/`.json`, with screenshots in `screenshots/`.
- **axe rerun:** `checks/axe-rescan-task035.js`, with `scan-log.txt`, `checks/scan-console.txt`, `checks/scan-summary.json`, 32 raw results in `raw/` and the comparison in `axe-compare.txt`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 036 (V3a and I1b fixed),** in `data/verification/20261027-001/task-036/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 035's after-state), the after-state and `changed-files.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt and its container recreated (`api-rebuild.txt`). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Behaviour:** `checks/shell-task036.js`, run before and after the change. Its output is `checks/shell-before.txt`/`.json` and `checks/shell-after.txt`/`.json`, with screenshots in `screenshots/`.
- **axe before and after:** `checks/axe-rescan-task036.js`.
  - `axe-before/` holds the 60 scans run before the change: `raw/`, `scan-log.txt` and `checks/`.
  - `axe-after/` holds the 60 scans after it, plus `axe-compare.txt`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.
- **Other files:** `limitations.txt` and `privacy-check.txt`.

**Run 20261027-001, task 037 (step 8e, interrupted),** in `data/verification/20261027-001/task-037/` (gitignored), kept unchanged:
- **Inventory:** the baseline (262 files) and `docker-*-before.txt`. There is no after-state: the worker disconnected before reporting.
- **Used by §2.35:**
  - `checks/sweep-task037.js` with `checks/sweep.txt`/`.json`;
  - `checks/contrast-task037.js` with `checks/contrast.txt`/`.json`;
  - `checks/journeys-task037.js` with `checks/journeys.txt`/`.json` and `checks/axe-open-lists/` (6 scans);
  - 44 screenshots in `screenshots/` (28 from the journeys, 16 from the sweep).
  - The `*-console.txt` files are byte-identical copies of the `.txt` files.
- **Superseded, not used:** `checks/sweep-task037.run1.js` with `checks/sweep.run1.*`, `checks/run1/`, and `checks/reverse-debug*` (the diagnosis of the first sweep's reverse comparison).

**Run 20261027-001, task 038 (task 037 inspected and completed),** in `data/verification/20261027-001/task-038/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 037's), the after-state, `changed-files.txt` and `docker-*-before.txt`.
- **Checks:**
  - `checks/j11-text-task038.js` → `checks/j11-text.txt`;
  - `checks/contrast-witness-task038.js`, derived from task 037's script → `checks/contrast-witness.txt`/`.json`;
  - `checks/witness-details-task038.js` → `checks/witness-details.txt` and two screenshots;
  - `checks/combobox-ax-task038.js` → `checks/combobox-ax.txt`.
- No build, no image or container change and no API smoke: nothing at runtime changed. The J-11 check compared 30 verses with the API in each language.

**Run 20261027-001, task 039 (K1 and K2 fixed),** in `data/verification/20261027-001/task-039/` (gitignored):
- **Inventory:** the baseline (262 files, identical to task 038's after-state), the after-state and `changed-files.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt and its container recreated (`api-rebuild.txt`). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Behaviour:** `checks/selects-task039.js`, run before and after the change. Its output is `checks/selects-before.txt`/`.json` and `checks/selects-after.txt`/`.json`, the comparison is `checks/compare.txt`, and the axe results are in `checks/axe-before/` and `checks/axe-after/`. `checks/marks-task039.js` → `checks/marks-after.txt`. Screenshots are in `screenshots/`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.

**Run 20261027-001, task 040 (K3 fixed),** in `data/verification/20261027-001/task-040/` (gitignored):
- **Inventory:** the baseline (identical to task 039's after-state), the after-state and `changed-files.txt`.
- **Build:** `dotnet build ReligionTexts.sln`, 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt (twice) and its container recreated (`api-rebuild.txt`, with the image IDs). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Structure probe:** `checks/pager-probe-task040.js` → `checks/pager-probe.txt`.
- **Behaviour:**
  - Script: `checks/pager-task040.js`, run before and after the change.
  - Output: `checks/pager-before.txt`/`.json` and `checks/pager-after.txt`/`.json`.
  - Comparison: `checks/compare.txt`, from `checks/compare-task040.js`.
  - Screenshots in `screenshots/`: the view and the pager after Enter on "Page 2" and after Next to the last page, in each combination.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.

**Run 20261027-001, task 041 (focus in view after a page change),** in `data/verification/20261027-001/task-041/` (gitignored):
- **Inventory:** the baseline (identical to task 040's after-state), the after-state and `changed-files.txt`.
- **Build:** 0 warnings, 0 errors (`build.txt`).
- **API image:** only the api image was rebuilt and its container recreated (`api-rebuild.txt`). PostgreSQL, the volumes and other containers were not touched (`docker-*-before/after.txt`).
- **Position probe:** `checks/page-line-probe-task041.js` → `checks/page-line-probe.txt`.
- **Behaviour:**
  - Script: `checks/reading-start-task041.js`, run before and after.
  - Output: `checks/reading-start-before.txt`/`.json` and `checks/reading-start-after.txt`/`.json`.
  - Comparison: `checks/compare.txt`, from `checks/compare-task041.js`.
  - Screenshots in `screenshots/`.
- **API and source smoke:** `smoke.txt`: 29/29, all 879 verses identical.

**Run 20261027-001, task 042 (responsive and layout audit, report only),** in `data/verification/20261027-001/task-042/` (gitignored):
- **Inventory:** the baseline (identical to task 041's after-state), the after-state and `docker-ps-before/after.txt`. No application file, image, container or volume was changed.
- **Layout:** `checks/layout-task042.js`, in three modes:
  - `audit` → `checks/layout-audit.txt`/`.json`, every route;
  - `states` → `checks/layout-states.txt`/`.json`, the open states and reduced motion;
  - `output` → `screenshots/output/` and `screenshots/OUTPUT_INDEX.md`.
- **Targets:** `checks/targets-task042.js` → `checks/targets.txt`/`.json`.
- **Home cards:** `checks/cards-task042.js` → `checks/cards.txt`.
- **Screenshots:** `screenshots/audit-*` (one first screen per route and width) and `screenshots/state-*`.

**Run 20261027-001, task 043 (44 px touch targets, L1; partial, the worker disconnected),** in `data/verification/20261027-001/task-043/` (gitignored):
- **Inventory:** `baseline-sha256.txt`, `baseline-git-status.txt` and `docker-*-before.txt`. Against this baseline, only the four files in §2.40 changed. No after-state was recorded.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt`.
- **Probes:** `checks/dom-probe-task043.js` and `checks/geometry-probe-task043.js` → `checks/dom-probe.txt` and `checks/geometry-before/after.txt`.
- **Targets:** `checks/targets-task043.js` → `checks/targets-before.txt`/`.json`. The after run stopped at 768 px (`checks/targets-after-console.txt` only); task 044 reran it.
- **Focus:** `checks/focus-task043.js` → `checks/focus.txt`, 56/56.
- **Layout:** `checks/layout-task043.js` → `checks/layout-audit.txt`/`.json` and `checks/layout-states.txt`/`.json`.
- **Task 041's reading start:** stopped in the second combination (`checks/reading-start-after-console.txt` only); task 044 reran it.
- **Comparison scripts:** `checks/compare-*-task043.js`. 043 did not run them; task 044 did.
- **Screenshots:** `screenshots/` (`before-*`, `after-*`, `audit-*`, `focus-*`, `state-*`).

**Run 20261027-001, task 044 (recovery of task 043, verification only),** in `data/verification/20261027-001/task-044/` (gitignored):
- **Inventory:** the baseline and the after-state, plus `docker-ps-before.txt` and `docker-image-before.txt`. Only documentation changed: `README.md`, `docs/ROADMAP.md` and this file.
- **Targets:** task 043's `targets-task043.js`, unchanged, on the current build → `checks/targets-after.txt`/`.json`. Compared by `checks/compare-targets-task044.js` (043's script, reading the before run from task 043) → `checks/compare-targets.txt`.
- **Reading start:** task 041's `reading-start-task041.js`, unchanged → `checks/reading-start-after.txt`/`.json`. Compared by `checks/compare-reading-start-task044.js` → `checks/compare-reading-start.txt`.
- **Layout:** 043's `compare-layout-task043.js`, run on 043's own records → `checks/compare-layout.txt`.
- **Screenshots:** `screenshots/after-*`, kept apart from task 043's so that none of its files is overwritten.

**Run 20261027-001, task 045 (short passages and note markers, T1 and T2),** in `data/verification/20261027-001/task-045/` (gitignored):
- **Inventory:** the baseline (identical to task 044's after-state), the after-state and `docker-*-before/after.txt`.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt`.
- **Probe:** `checks/probe-task045.js` → `checks/probe-before/after.txt`/`.json`. Compared by `checks/compare-probe-task045.js` → `checks/compare-probe.txt`.
- **Hit ownership:** `checks/targets-task045.js` (task 043's script, with fewer routes and combinations and no open states) → `checks/targets-after.txt`/`.json`; the marker summary is `checks/compare-targets-markers.txt`.
- **Task 041's paging focus:** `reading-start-task041.js` rerun → `checks/reading-start-after.txt`/`.json`. Compared by `checks/compare-reading-start-task045.js` → `checks/compare-reading-start.txt`.
- **Screenshots:** `screenshots/before-*` and `after-*`: the reader around 6:20 at 360 and 1280 px, the focused 6:20, and the transcription lines.

**Run 20261027-001, task 046 (the reader's start on phones, R1 and the reader part of L2),** in `data/verification/20261027-001/task-046/` (gitignored):
- **Inventory:** the baseline (identical to task 045's after-state), the after-state and `docker-*-before/after.txt`.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt` (the last build and image).
- **Reader start:** `checks/header-task046.js` → `checks/header-before/after.txt`/`.json`. Compared by `checks/compare-header-task046.js` → `checks/compare-header.txt`. The version row is measured only in the after run; the before selector missed it.
- **Hit ownership:** `checks/targets-task046.js` (task 045's copy of task 043's script, with the reader routes and 7 combinations) → `checks/targets-after.txt`/`.json`.
- **Names, Tab order and *About this text*:** `checks/header-a11y-task046.js` → `checks/header-a11y-after.txt`/`.json`.
- **Task 041's paging focus:** `reading-start-task041.js` rerun → `checks/reading-start-after.txt`/`.json`. Compared by `checks/compare-reading-start-task046.js` → `checks/compare-reading-start.txt`.
- **Screenshots:** `screenshots/before-*` and `after-*` (the reader's first screen at 320 and 360 px, deep links, *About this text* open, 768 and 1280 px), `targets-after-*`, and task 041's `after-numeric/next-last/pointer-*`.

**Run 20261027-001, task 047 (transitions and presses outside the menus, L3 and O1),** in `data/verification/20261027-001/task-047/` (gitignored):
- **Inventory:** the baseline (identical to task 046's after-state), the after-state and `docker-*-before/after.txt`.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt` (the last build and image).
- **Drawer, menu and list:** `checks/motion-task047.js` → `checks/motion-before/after.txt`/`.json`. Compared by `checks/compare-motion-task047.js` → `checks/compare-motion.txt`. After the before run, only the search for a passage outside the popup changed: it looks through the element stack, because the modal overlay is now on top.
- **Settings selects:** `checks/settings-popovers-task047.js` → `checks/settings-popovers-after.txt`.
- **Screenshots:** `screenshots/before-*` and `after-*`: the open drawer, language menu and chapter list at 360 and 1280 px.

**Run 20261027-001, task 048 (the tap that closes the chapter list, O1),** in `data/verification/20261027-001/task-048/` (gitignored):
- **Inventory:** the baseline (identical to task 047's after-state), the after-state and `docker-*-before/after.txt`.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt`.
- **Dismissal, scroll, keys:** `checks/tap-guard-task048.js` → `checks/tap-guard-before/after.txt`/`.json`, the same script on both builds. Long press and back-to-back taps: `checks/long-press-task048.js` → `checks/long-press-after.txt`.
- **Screenshots:** `screenshots/before-dismissal-*` and `after-dismissal-*`: the page after the press outside the open list and the deliberate press that follows.

**Run 20261027-001, task 049 (the localization and terminology audit, report-only),** in `data/verification/20261027-001/task-049/` (gitignored):
- **Inventory:** `baseline-sha256.txt`, `vs-task048-baseline.txt` (identical to task 048's after-state), `after-sha256-diff.txt`, `baseline/after-git-status.txt`, `docker-*-before/after.txt` and `health-after.txt` (both health checks, and the served `reader.js` and `app.css` against the source). No build, no image and no smoke: the app is unchanged, so task 048's `smoke.txt` stands.
- **Resources and source:** `checks/l10n-scan-task049.js` → `checks/l10n-scan.txt`/`.json` (keys, placeholders, typography, code usage, hardcoded candidates). `checks/terms-task049.js` → `checks/terms.txt`/`.json`. `checks/wording-task049.js` → `checks/wording.txt`.
- **Live:** `checks/strings-live-task049.js` → `checks/strings-live.txt`/`.json`. `checks/controls-task049.js` → `checks/controls.txt`. `checks/version-language-task049.js` → `checks/version-language.txt`. `checks/era-wrap-task049.js` → `checks/era-wrap.txt`.

**Run 20261027-001, task 050 (the localization cleanup; interrupted, partial evidence kept as found),** in `data/verification/20261027-001/task-050/` (gitignored):
- **Inventory:** `baseline-sha256.txt`, `baseline-git-status.txt`, `vs-task049-baseline.txt`, `docker-*-before.txt`. There is no after-state; task 051's baseline serves as one.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt`.
- **Checks:** task 049's scan rerun → `checks/l10n-scan.txt`/`.json`. `checks/l10n-fixes-task050.js` → `checks/l10n-fixes.txt`. Era wrapping → `checks/era-wrap.txt` (task 049's script; its header says task 049). `checks/screenshots-task050.js` → `screenshots/after-*` (uk and ru, 320 px gloss and 1280 px timeline note).

**Run 20261027-001, task 051 (the recovery of task 050, report-only),** in `data/verification/20261027-001/task-051/` (gitignored):
- **Inventory:** `baseline-sha256.txt` (264 files: task 050's list plus `LocalizedParts.cs`), `baseline-git-status.txt`, `vs-task050-baseline.txt`, `docker-ps.txt`, `docker-image.txt` (the running image against task 050's rebuild) and `health.txt`.
- **Smoke:** `smoke.txt`.
- **Checks:**
  - `checks/l10n-fixes.txt`: task 050's script, rerun unchanged.
  - `checks/around-keys.txt`.
  - `checks/resource-diff-vs-pre050-build.txt`.

**Run 20261027-001, task 052 (the final acceptance reconciliation, documentation only),** in `data/verification/20261027-001/task-052/` (gitignored). The result is [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) and [M05_HANDOFF](M05_HANDOFF.md).
- **Inventory:**
  - `vs-task051-baseline.txt` and `after-vs-task051-baseline.txt`: since task 051, only documents differ;
  - `baseline-git-status.txt`, `after-git-status.txt` and their diff: the two new documents;
  - `docker-image.txt`: still task 050's image;
  - `health.txt`.
- **No smoke rerun.** The sources and image are unchanged, so task 051's `smoke.txt` applies.
- **Read-only checks in this task:**
  - the saved axe results and listbox tree of task 039;
  - axe-core 4.14.0's rule metadata (`region` is `best-practice`, and combobox popups are exempt from `aria-input-field-name`);
  - the catalogue API's fields for the dataset title.

**Run 20261027-001, task 053 (B1, the dataset title's language),** in `data/verification/20261027-001/task-053/` (gitignored):
- **Inventory:** `baseline-sha256.txt` and `after-sha256.txt` (the two changed components), `vs-task051-baseline.txt`, `baseline/after-git-status.txt` and their diff, `docker-before.txt`, `docker-after.txt` and `health.txt`.
- **Build, image and smoke:** `build.txt`, `api-rebuild.txt` and `smoke.txt`.
- **Checks:** `checks/dataset-title-task053.js` → `checks/dataset-title-before/after.txt`/`.json` and `screenshots/before-*`/`after-*`. `checks/compare-task053.js` → `checks/compare.txt`.

## 6. Remaining-M05 acceptance checklist

> *Dated note (2026-11-07):* the status sentence below and the pending wording in §6.1–§6.3 are superseded. The final independent review of 2026-11-05 accepted M05 as complete within the approved prototype scope, including task 053's correction of B1 ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)). Where this section shows an older status, the final review applies; the limits and follow-ups that remain are in [STATUS](STATUS.md#3-m05-limits-that-stay-in-force). The checklist is kept as the running record, and no new M05 work follows from it.

**The current acceptance status is [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) (tasks 052–053): no open blocker known. B1 was corrected in task 053 and is pending final review.** The rows below are the running record. Where a row shows an older status, the report applies.

A plan for future tasks, not an implementation. Each row maps an M05 requirement from [ROADMAP M05](ROADMAP.md#m05--ui-prototype-modern-academic-multilingual--p1) or the [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md) to its state.

Statuses:
- **Done:** delivered and reviewed.
- **Done, in review:** delivered, review pending.
- **Partial:** part delivered; the rest is planned.
- **Planned (n):** the task in §6.2.
- **Owner decision:** a product, rights or architecture decision that only the owner can make. Each such row says why, and whether it blocks M05. An open-question label alone does not make a row an owner decision.
- **Delegated [R]:** a UI implementation choice delegated to the implementer. The guideline's recommended default applies; it is documented as a recommendation, never as an owner approval, and the owner may change it at any time. It does not block M05.
- **Later milestone:** depends on later backend milestones.

### 6.1 Requirements

> *Dated note (2026-11-07):* in the Acceptance 2 row below, "Queued: F3 (four unused keys) and F5 (English parser diagnostics in a dormant error state)" is superseded. F5 was applied in task 050 and, after that task was interrupted, recovered and reviewed through task 051 ([§2.46](#246-localization-cleanup-and-its-recovery-run-20261027-001-tasks-050-and-051); §6.3 G7). Only F3, the four unused keys, remains, as hygiene ([M05_ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria)).

| Requirement | Status | State or plan |
|---|---|---|
| Acceptance 1: §1 review checklist on every screen | Partial | Run on the then-current screens in stage 3 and per task since. Task 042 (§2.39, accepted as a report-only audit) mapped the layout items on every route: item 2 passes, item 9's layout part passes at 360 px in en/uk/ru, light and dark, and item 1 has finding L2. Task 046 (§2.42, accepted for its scope) takes item 1 for the real reader on phones; the work entry with a fallback notice at 640 px high is an accepted context-first exception, and the demonstrations stay open. Task 049 (§2.45, accepted, report-only) maps items 3–8 on all 15 routes: all pass, item 4 as not applicable, item 5 with F4 (quoted text without its own `lang`) |
| Acceptance 2: no hardcoded UI strings (L10N-03) | Partial | Current screens checked (stage 3; task 001 adds key completeness). Task 049 (§2.45, accepted) is the final scan: 652 keys in en/uk/ru, the 56 absences all by design, 0 placeholder mismatches, 0 missing keys in code, and no key name or `{n}` on 15 routes in three languages. Queued: F3 (four unused keys) and F5 (English parser diagnostics in a dormant error state). Recheck each new screen |
| Acceptance 3: language and theme persist (UX-03, L10N-05, D-042) | Done | Stage 3, plus task 001 (accepted): Settings, the system mode followed live, unavailable or corrupt storage. The preferred language of texts (task 002, accepted) and the reading text size (task 003, accepted) persist too |
| Acceptance 4: layouts at 360/768/1280/1920 (UX-10) | Partial | The shell is delivered (task 004, accepted, §2.5): docked navigation, the reader rail and the temporary drawer. Every current page passes at the four widths in en/uk/ru, light and dark, with the reader at 28 px. Passage selection passes at the four widths at 18 and 28 px (task 005, accepted). The research panel passes at 320/360/768/1280/1920 in en/uk/ru, light and dark, at 18 and 28 px: side by side from 1280 px, a sheet below (task 006, accepted, §2.7). Its Original text and Translations sections pass the same matrix (task 007, accepted, §2.8), and so do Witnesses and Parallels (task 008, accepted, §2.9). The tradition pages with their timeline area pass at 320/360/768/1280/1920 in en/uk/ru, light and dark (task 009, accepted, §2.10). The Coptic demonstration passes at 360/768/1280/1920 in en/uk/ru, light and dark, at 16, 18 and 28 px, and at 200% and 400% zoom (task 014, accepted, §2.15), and again with the self-hosted Noto Sans Coptic (task 015, accepted, §2.16). The Classical Chinese specimen passes at 360/768/1280/1920 at 16 and 28 px and at 200% and 400% zoom, and in en/uk/ru, light and dark (task 018, accepted, §2.18), and again in the self-hosted Noto Serif CJK TC (task 019, accepted with explicit size and platform limits, §2.19). The timeline demonstration passes at 360/768/1280/1920 in en/uk/ru, light and dark, and reflows at 640 and 320 px, in Claude's matrix (task 029, desktop-reviewed, §2.28). Task 030 re-checked it at 360 px with phone emulation: no overflow, all values correct, the table's semantics kept (Claude's evidence, for review). Most per-screen width evidence is Claude's, with review spot checks. Task 042 (§2.39, accepted as a report-only audit) ran the final responsive regression over all 15 routes at 320/360/768/1280/1920 px and at 200% zoom: no overflow or cut text in 315 loads and 25 open states. Its one failure, the 44 px touch targets (L1), is fixed for the reported controls (tasks 043–044, §2.40, reviewed for its scope). Single-line reader verses (T1) and the fragmentary demonstration's markers (T2) are fixed in task 045 (§2.41, accepted for T1 and T2). The reader's start on phones (R1, the reader part of L2) is task 046 (§2.42, accepted for its scope); the chapter list no longer runs past a phone's edge (task 047, §2.43, accepted for its scope) |
| Acceptance 5: polytonic Greek, Coptic, Classical Chinese, an RTL sample (L10N-11, §21) | Done for the four listed scripts, in Chrome on Windows 11 only | **Audit (task 030, §6.3):** each of the four has one authentic sample with recorded provenance, shown in an accepted isolated specimen. Two parts of L10N-11 are covered by no sample: Devanagari (also UX-04's fallbacks), and numerals inside RTL text. Acceptance 5 does not list them, so whether M05 needs them is an open scope decision (D2), not done. Polytonic Greek: one sample (P.Cair. Zen. 3 59450, DDbDP, CC BY 3.0; task 010, accepted as preparation, §2.11). It is rendered in an isolated demonstration with `lang="grc"` and no missing glyph (task 011, accepted, §2.12). Coptic: one sample (CPR 4 16, Coptic SCRIPTORIUM, CC BY 4.0, based on DDbDP, CC BY 3.0; task 013, accepted as preparation, §2.14). Its lines 8–10 are rendered in an isolated specimen with `lang="cop"` (task 014, accepted for the local Windows specimen, §2.15). Since task 015 (accepted, §2.16) they are drawn in the self-hosted OFL font Noto Sans Coptic 2.004, which renders every letter and mark correctly, checked on pixels in Chrome on Windows 11 only. Other browsers and systems are untested. Classical Chinese: one sample (四明人鑑, page 10, a validated Chinese Wikisource transcription, originally granted under CC BY-SA 3.0; tasks 016–017, accepted as source preparation, §2.17). Its heading and text are rendered in an isolated specimen with `lang="lzh-Hant"` and no missing glyph (task 018, accepted with serif typography and platform portability open, §2.18). Since task 019 (accepted with explicit size and platform limits, §2.19) they and the forms note are drawn in the self-hosted OFL serif Noto Serif CJK TC 2.003, Taiwan build, checked in Chrome on Windows 11 only. Other browsers and systems are untested. RTL: one pointed Hebrew source sample is prepared, the poem קַן צִפּוֹר from Project Ben-Yehuda's public-domain dump, release `2026-03` (task 020, corrected in task 021; both accepted as source preparation for the isolated local demonstration, §2.20). Its heading and eight lines are rendered in an isolated specimen with `lang="he"` and `dir="rtl"`, exactly as stored (task 022, accepted as an isolated local RTL specimen with interim-font and coverage limits, §2.21). Since task 023 (accepted with the stated platform and coverage limits, §2.22) they are drawn in the self-hosted OFL serif Noto Serif Hebrew 2.004, checked in Chrome on Windows 11 only. Other browsers and systems are untested. Numerals inside RTL text and cantillation are not covered by this sample. Only authentic, legally usable excerpts with recorded provenance; no SuttaCentral or Bilara. **Owner decision only if** a chosen sample lacks a full rights record: whether a short display sample may be shown with less than that (rights, D-084, D-097). Such a case would block only that sample, and will come with a concrete proposal. Fonts: see UX-04 |
| Acceptance 6a: home shows Christianity and Buddhism (UX-06, D-067) | Done | Stage 1 |
| Acceptance 6b: reader layout with Witnesses, Parallels and fragmentary markings (§12.7–§12.9) | Shown in isolated demonstrations; the reading needs review (D1) | Delivered: the panel container and the selected passage's context (task 006, accepted, §2.7); Original text and Translations (task 007, accepted, §2.8); the Witnesses and Parallels sections with their truthful no-data states (task 008, accepted, §2.9). Fragmentary markings: one isolated Greek demonstration renders the RDR-24 markings (task 011, accepted, §2.12), and the Witnesses demonstration shows the same markings **inside a reader-style layout**, with labelled demonstration data, beside the research panel (task 027, accepted, §2.26). The one §12.9 item not demonstrated is the corrector's siglum: the record names no hand (no `hand` or `handShift`, rechecked in task 029; [fragmentary-greek manifest](demo-samples/fragmentary-greek/MANIFEST.md) §5), so it waits for a source that records one. The real reader holds no transcription data, so it shows no markings. The populated §12.8 layout now has one isolated, labelled demonstration: one parallel with its attesting source (task 025, accepted, §2.24). So does the populated §12.7 layout (task 027, accepted, §2.26, on the specification accepted in task 026, §2.25). It shows one witness of its own documentary text beside the Greek markings, in a reader-style layout. It has status chips, readings, *Open transcription*, *Witness details* and *External archive*. With one witness it shows two of the five statuses and no *Show witnesses not covering this passage*. **Audit reading (task 030, §6.3, D1):** every part named by acceptance 6b is now shown with labelled demonstration data. 6b can therefore be met by the isolated demonstrations. The rest of §12.7–§12.9 needs real witness data, or a source that records it, which is M09 work (§22). This reading needs the review's confirmation. This copy holds no such data. Any demonstration is isolated and labelled: neutral placeholders or authentic sourced samples, never invented witnesses, dates, readings or relationships |
| Acceptance 7: keyboard and contrast (UX-11) | Partial | Current screens and Settings pass, and so does the text size control (task 003). Recheck new screens; a full pass comes in the final audit (8). Task 004 (accepted, §2.5) fixes the known reader-focus issue: the heading gets focus once it loads. The navigation drawer is keyboard operable with no trap, and the panel passes contrast in both themes. Task 005 (accepted, §2.6): passages are selected by keyboard with one Tab stop and a visible ring distinct from the selection; the tint, marker, ring and text pass contrast in both themes. Task 006 (accepted, §2.7): the panel is reachable without a trap; the sheets open and close by keyboard, keep focus inside while modal and return it; the panel passes contrast in both themes. Task 007 (accepted, §2.8): the section buttons are in the Tab order of the panel and the sheet, toggle with Enter and Space, keep focus, show the accent ring and pass contrast in both themes. Task 008 (accepted, §2.9): the same for Witnesses and Parallels; the sheet cycles through Close and the four section buttons. Task 029 (desktop-reviewed, §2.28): the timeline demonstration's one control, a native disclosure, opens with Enter and closes with Space, reports its state, and shows the focus ring; nothing in the graphic takes focus; text ≥ 4.5:1 and the band, caps and axis ≥ 3:1 in both themes (contrast is Claude's evidence). Task 030 confirmed the keyboard part at 360 px. Step 8e, the consolidated pass over every route, is accepted as the report-only audit (tasks 037–038, §2.35): no keyboard trap, a visible indicator at every Tab stop, journeys J-01, J-03 (layout), J-11, J-15 and J-18 as specified, and no text below its contrast threshold. Task 039 (§2.36, accepted) fixes K1 and K2: the focused select has the accent ring, and in open select lists the keyboard position has an accent ring (at least 4.47:1, was 1.11:1) and the current value a leading marker with semibold text. Task 040 (§2.37, a partial improvement) and task 041 (§2.38, accepted for the scoped fix) fix K3. After a page change, focus in the page buttons goes to the page line at the start of the text, and after keyboard use the view starts there, so focus and text are in view. **Still to do:** the responsive and regression passes (8f–8g). Contrast is Claude's computed evidence, not an independent check |
| Verification: J-01 browsing | Done | Stages 1–2 |
| Verification: J-03 reading layout | Partial | Paging, chapters and the text size (task 003, accepted) work. The reader rail keeps the reading width (task 004, accepted). Passage selection works (task 005, accepted, §2.6). The research panel shows the selection beside the text or in a sheet (task 006, accepted, §2.7). Original text and Translations state what this copy holds (task 007, accepted, §2.8), and so do Witnesses and Parallels (task 008, accepted, §2.9). Fragmentary markings are shown in a reader-style layout by the Witnesses demonstration (task 027, accepted, §2.26); the real reader holds no transcription data |
| Verification: J-16 direct link to a passage (an M09 journey) | Partial | Version-specific links open the right page and select the passage (task 005, accepted, §2.6), and the research panel shows it (task 006, accepted). Version-independent links (work loci) are a later milestone (M09) |
| RDR-01 reading and research panels side by side (~60/40 from 1280 px) | Partial | The container is delivered (task 006, accepted, §2.7): side by side from 1280 px, about 60/40, the panel at least 340 px; it always shows the selection. Original text and Translations are delivered (task 007, accepted, §2.8), with truthful states: no alignment exists, so no aligned passage is shown. Witnesses and Parallels are delivered with their no-data states (task 008, accepted, §2.9). Resizing (RDR-20) is a future requirement |
| RDR-03 default passage selection | Done | The first passage of the page is selected when the URL names none (task 005, accepted), and the research panel shows it (task 006, accepted, §2.7) |
| RDR-04 selection updates the research panel | Done | Selection by click, tap or keyboard, with no reload; the URL is replaced, and page changes add history entries (task 005, accepted). The panel follows it at once, with no reload and no focus change, and never shows a previous passage while a page loads (task 006, accepted, §2.7). Its sections follow the selection too (task 007, accepted; task 008, accepted) |
| RDR-22 mobile reading (360 px: read, select, open the research panel) | Done | Reading and selecting at 320 and 360 px (tasks 004–005), and a bottom bar that opens the panel as a full-screen sheet (task 006, accepted, §2.7) |
| RDR-23 Witnesses section | Partial | Acceptance 2 (an explicit state when a passage has no witness data) is delivered for every passage (task 008, accepted, §2.9): this copy holds no witness or attestation data, and the state never implies that the passage is unattested. Acceptance 1 and 3 (witnesses with status and reading, *outside manuscript coverage* on request, external archive links) need witness data: a later milestone (LIB-11, TXH-01–TXH-05), or a labelled demonstration in M05 (step 6). The source specification of one witness example is accepted (task 026, §2.25), and so is its isolated demonstration (task 027, accepted with its stated coverage and platform limits, §2.26): the accepted documentary papyrus P.Cair. Zen. 3 59450 as the single witness of its own text, with *present in surviving text* and *physically missing or damaged* shown with their basis, and lines 4 and 5 as a breakdown. It is not a witness of John. It shows acceptance 1 for one witness only, from demonstration data; several witnesses, *outside manuscript coverage* on request (acceptance 3) and the other two statuses remain unmet |
| RDR-25 Parallels section (source-attested) | Partial | The section exists, with no AI label and no similarity content, and it states that this copy holds no source-attested parallel data (task 008, accepted, §2.9). Acceptance 1 (work, reference, language, tradition and the attesting source of each parallel) needs imported parallels: a later milestone (LIB-17), or a labelled demonstration in M05 (step 6). The owner limited that demonstration to one standard Gospel parallel, with verified references and a cited source for the comparison (§6.2, 6e). Its source and data specification was accepted as preparation (task 024, §2.23), and the demonstration itself is accepted as one isolated populated demonstration (task 025, §2.24): one item, Mark 6:30–44 beside the selected John 6:1–13, with work, reference, a truthful no-local-version language state, tradition, the neutral relationship and the citation of A. T. Robertson's *Harmony of the Gospels* (1922), §72, linked to the source's section. It is a demonstration, not imported data. Acceptance 3 (AI candidates only under *Similar passages*) is M11 |
| RDR-05 direct links to passages | Partial | Version-specific links with `?passage={segment key}` (task 005, accepted). Links without a version (work loci, the default selection policy) need loci and cross-version alignment: later milestone (M09) |
| RDR-18 keyboard navigation | Partial | Moving the selection, changing pages and visible focus work (task 005, accepted). The research panel is reached by Tab from 1280 px, and by the bar's button below that (task 006, accepted); its section buttons follow in the Tab order (task 007, accepted; task 008, accepted, adds Witnesses and Parallels). There is no version selector to open (one version of John) |
| Verification: J-11 switching the UI language | Done | The route, chapter and page are kept (task 001, accepted). Task 002 (accepted) adds: an explicitly opened version and an automatic choice's marker stay in the URL across the change, and an explicit preferred language of texts is not overwritten. The reader has no version picker yet |
| Verification: J-15 first visit | Done | uk-UA → uk; de-DE → en; nothing stored; the theme follows the OS (task 001). Task 002: nothing is stored for the preferred language of texts before a choice |
| Verification: J-18 theme and reading comfort | Done | Theme done (task 001). The reading text size is in the reader and Settings, persists locally and applies before the first paint (task 003, accepted, §2.4) |
| Verification: automated accessibility scan | Run (8c, task 033, accepted as the report-only audit, §2.31); V1 and V2 fixed (task 034, accepted, §2.32); I1a and V4 fixed (task 035, accepted, §2.33); V3a and I1b fixed (task 036, accepted, §2.34) | axe-core 4.14.0, a verification-only tool outside the app, ran 158 scans: every route and the main expanded states, in en/uk/ru, light and dark, at 360 and 1280 px. **No contrast or target-size violation.** Five root causes: the raw-XML block not focusable (WCAG 2.1.1), the compact language button's name (2.5.3), the footer outside landmarks, two identical chapter-navigation names, and the open menu's portal. One incomplete result is treated as a finding: the verse number's `aria-label` on a generic span. The fixes are queued for 8d (§2.31). Task 034 fixed V1 and V2 and task 035 fixed I1a and V4 (both accepted); task 036 fixed V3a and I1b (accepted). axe reruns on the affected states show those rules passing and every other result unchanged; in task 036's 60 scans the only violation left is V3b, the open language menu's items outside the landmarks, which stays pending manual review (not called a WCAG failure or compliant). The incomplete results I2–I4 found no defect. The manual keyboard pass (8e) is accepted as the report-only audit (§2.35); it finds the same `region` result on the open select lists, added to V3b. A screen reader (D3) remains |
| Settings: preferred language of texts, fallback (§19, §20, D-039, D-040) | Done | Task 002 (accepted), §2.3. Delegated parts are marked [R] there. Not done: a session dismiss for the notice, and a reader version picker; the library is the "choose another version" target |
| Settings: reading font size (`rt.reader.font-size`, RDR-13) | Done | Task 003 (accepted), §2.4: six steps, the reader's A− A+ and Settings. The research panel's excerpt uses `--rt-reading-size` (task 006, accepted) |
| UX-01 Modern Academic | Partial | The §1 checklist pass over every route, step 8f (§6.3) |
| UX-02 centralized theme; UX-15 colour rules | Done | Stage 3; task 001 adds no colours |
| UX-04 typography and licensed fonts (OQ-22) | Delegated [R] | UI and reading text: system font stacks. They render every character of the polytonic Greek demonstration (task 011, §2.12). **For Coptic, one font file ships** (task 015, accepted, §2.16): Noto Sans Coptic 2.004, the official release file unchanged, SIL OFL 1.1, with its `OFL.txt`. Source, version and hashes are in the [font register](fonts/README.md). `:lang(cop)` uses it first, with no `local()` source; Sans Serif Collection (task 014, §2.15) remains only as the fallback if the file cannot be loaded. It passes the pixel checks of every combining mark in Chrome on Windows 11; other browsers and systems are untested. For Classical Chinese, **a second font file ships** (task 019, accepted with explicit size and platform limits, §2.19): Noto Serif CJK TC 2.003 Regular, the official release file unchanged, SIL OFL 1.1, with its licence. `:lang(lzh)` uses it first, with no `local()` source, then the browser's `serif`. It is the full-coverage Taiwan build of the guideline's Noto Serif TC: the Noto Serif TC subset build lacks 爲, which the forms note shows. It is 24.5 MB (16.7 MB with brotli) and loads only on the Classical Chinese page. Task 018's installed sans-serif JhengHei (accepted, §2.18) is no longer named. Checked in Chrome on Windows 11 only; other browsers and systems are untested. The recommended default stays self-hosted OFL fonts from the §4 candidates with their licence files (D-037), proposed when a script sample (6) needs one. An ordinary verified OFL choice is delegated. It becomes an **owner decision** only for a non-OFL or paid font or a font CDN (rights, an external dependency). For pointed Hebrew, **a third font file ships** (task 023, accepted with the stated platform and coverage limits, §2.22): Noto Serif Hebrew 2.004 Regular, one of §4's two candidates, the official release file unchanged, SIL OFL 1.1, with its `OFL.txt` ([font register](fonts/README.md#noto-serif-hebrew-2004-regular)). It replaces the installed Times New Roman that the specimen used as an interim (task 022, accepted, §2.21). It is applied only to the Hebrew demonstration's heading and lines, with no `local()` source and no general `:lang(he)` rule [R], then the browser's `serif`. It is 77.5 KB and loads only on that page. Checked in Chrome on Windows 11 only; other browsers and systems are untested |
| UX-05 home three areas | Done | Task 004 (accepted), §2.5. From 1280 px: the navigation, the wide centre and a right panel of the same width. Below that, the panel follows the cards. It holds a static *About ReligionTexts* note (delegated wording) with no controls |
| Shell navigation (UI_UX_GUIDELINES §7, §14) | Done | Task 004 (accepted), §2.5: docked 272 px from 1280 px, a rail in the reader, a temporary drawer below 1280 px, and only implemented destinations. The 600–1279 px drawer is a delegated choice (§14 suggests a rail at 960–1279 px) |
| RDR-06 breadcrumbs | Partial | Tradition pages have Home › tradition. The reader has Home › Tradition › Work › Chapter (task 012, accepted, §2.13). It reflects the current position, and every label is localized; the work title comes from the API. Two gaps remain. **No Collection level:** no collection metadata exists, and none may be invented. **The work is text, not a link:** its only route, `/works/{work}/read`, chooses a version, and no work page exists. So "every element is navigable" is met except for the work, which needs a work page (not in this task). **Link targets:** every breadcrumb link, here, on the tradition pages and on the demonstrations, is now at least 44 × 44 px (task 031, step 8a, accepted, §2.29). It was about 19 px high before |
| UX-07 tradition page: description, timeline, works | Partial | The description (an editorial draft) and the works are delivered. The timeline area is delivered with its explicit no-data state (task 009, accepted, §2.10): no API holds dating data, so no timeline can be shown. A populated timeline needs sourced dating data (M07/M09) or an isolated, labelled demonstration (5b). That demonstration is specified (task 028, accepted with qualifications, §2.27) and built (task 029, implemented and desktop-reviewed, §2.28): one dated papyrus on an isolated page, never on a tradition page, so the tradition pages keep their no-data state (rechecked in task 029). Search is M10 and not shown |
| TL-01 tradition timeline (undated works listed separately) | Partial | For the current data (no dating hypothesis for any work): the timeline area states this, no work is placed on it, and when the collection has works a note says the listed texts are undated in this copy (task 009, accepted, §2.10). Showing every work with a dating hypothesis needs dating data: later milestone, or a labelled demonstration (5b). The timeline demonstration (specified in task 028, §2.27; built in task 029, implemented and desktop-reviewed, §2.28) does not meet TL-01: its one object is not assigned to a tradition in this library |
| TL-02–TL-08 axis, approximate dates and ranges, event types, disputed chronology, navigation, list view, scaling | Partial (one isolated entry) / Later milestone | The tradition pages draw nothing without dating data: no axis, marks, legend, list view, zoom or filters (task 009). One isolated, labelled demonstration is built (task 029, implemented and desktop-reviewed, §2.28, on the task 028 specification, accepted with qualifications, §2.27): HGV's dating of one papyrus, its signed years read as historical numbering (−0275 = 275 BCE). For that one entry it covers TL-07 (an always-visible table) and parts of TL-02 (a linear axis with no year 0 and localized era labels), TL-03 (one range with approximate ends, shown by shape and text) and TL-04 (one event type with its own marker, never a composition date). It does not cover BCE/CE crossing, points or termini, other event types or show/hide, TL-05 (no competing dating is recorded in its source), TL-06 (no work) or TL-08 (a 150-year axis needs no scaling) (manifest §4). Task 032 (step 8b, accepted, §2.30) names the axis window by its edge ticks, labels the band's ends with the recorded years and hides the drawing inside the named image. The rest needs sourced dating hypotheses with provenance (D-065) |
| UX-08 works list metadata (attribution, dates, counts, original language) | Later milestone | The catalogue has no attribution or dating yet (M07/M09). Nothing may be invented |
| UX-09 / D-038 no misleading controls | Partial | Checked per task. Task 007 (accepted): the panel's only controls are the working section buttons, a real *Check again* after a failure, and real links to other versions when they exist; no *Open original*, *Compare* or passage-level *Read in this version* without an alignment. Task 008 (accepted): Witnesses and Parallels add only their section buttons; no *Open transcription*, *Witness details*, *External archive*, *Show witnesses not covering this passage*, *Open parallel*, *Compare* or filter |
| UX-12 states (unavailable translation or original, not yet analyzed) | Partial | Loading, empty, error and not-found are done. An unavailable translation is explained when a work is opened (task 002, accepted). A linked passage that is not in its chapter is explained (task 005, accepted). The research panel has loading, error and no-passage states that never keep a previous passage (task 006, accepted). Original text and Translations have their *not available*, *not aligned*, checking and failure states (task 007, accepted, §2.8). Witnesses and Parallels have their no-data states, worded for this copy (task 008, accepted, §2.9). The tradition timeline has its no-dating-data state, in the shared `StatePanel` (task 009, accepted, §2.10) |
| UX-13 AI container | Later milestone | No AI output exists (M11/M12). It is not shown before then |
| UX-14 shared components | Partial | StatePanel and LanguageBadge exist; task 009 gives StatePanel an optional `Detail` line for empty states. Task 002 adds the version-selection rule (`Services/VersionSelection.cs`), not a component. Others are built when a task needs them |
| UX-16 / INT-03 labelled demonstration data in an isolated provider | Partial (4–6) | The first isolated demonstration (task 011, accepted, §2.12) is labelled *Demonstration data* and has its own page and static-file provider, reached only from Settings. It is checked absent from the catalogue API, the library, the tradition pages, the reader and the research panel. The Coptic specimen (task 014, accepted) and the Classical Chinese specimen (task 018, accepted) follow the same pattern and are checked absent the same way. The pointed Hebrew specimen (task 022, accepted) and the Parallels demonstration (task 025, accepted, §2.24) follow it too; the Parallels one holds a static record and makes no request at all. The Witnesses demonstration (specified in task 026, accepted, §2.25; delivered in task 027, accepted, §2.26) follows it too and loads the same SHA-checked asset as the transcription demonstration. The timeline demonstration (specified in task 028, accepted with qualifications, §2.27; built in task 029, implemented and desktop-reviewed, §2.28) follows it too: a static record with no request, checked absent from every other page, the tradition pages and the catalogue API |
| L10N-01, L10N-02, L10N-04 | Partial | All current screens in en/uk/ru, including Settings. Task 049 (§2.45) rendered all 15 routes in the three languages and found every M05 category of L10N-02 localized; search, filters, validation messages and AI labels do not exist yet. New screens follow |
| L10N-06 first-visit detection | Done | Task 001 recheck (accepted) |
| L10N-07 extensibility | Partial | A new language needs resources, `Preferences.Cultures` and the list in `preferences.js` (two code lists), and a selector entry |
| L10N-10 locale formatting | Partial | Numbers done. Historical dates (HistoricalDate) and era labels come with a populated timeline (5b); task 009 needs none, as it shows no date. One BCE year range in the §17 pattern and BCE era labels on an axis, in en/uk/ru, after the verbatim source phrase: specified in task 028 (accepted with qualifications, §2.27) and shown on the isolated timeline demonstration (task 029, implemented and desktop-reviewed, §2.28). The uk and ru era labels used ordinary spaces, so "до н. е." could break across lines (seen in task 030). Task 032 (step 8b, accepted, §2.30) writes the timeline's era abbreviations with no-break spaces in en/uk/ru, bound to their numbers. There is still no general HistoricalDate formatting: no CE, crossing, single approximate year or terminus. Task 049 (§2.45) queues F1, the uk/ru double full stop "226 до н. е.." in the timeline's raw-value note, and F2: the Witnesses demonstration's `Wd.Date.Gloss` still has ordinary spaces, and its uk/ru era token breaks at 320 px |
| L10N-11 `lang`/`dir` on text | Partial | Reader text done. The Greek demonstration is `lang="grc"`, `dir="ltr"`, with its labels in the interface language (task 011, accepted). Coptic: the specimen is `lang="cop"` (the file's own `ident`) and `dir="ltr"`, one text node per line, with its labels in the interface language (task 014, accepted, §2.15). Classical Chinese: the specimen's heading and text are `lang="lzh-Hant"` and `dir="ltr"`, single text nodes, with labels in the interface language (task 018, accepted, §2.18). RTL: one pointed Hebrew source sample is prepared, with its language tag (`he` [R]), direction (`dir="rtl"`), marks and bidi risks documented (task 020, corrected in task 021; both accepted as source preparation, §2.20). Its specimen (task 022, accepted, §2.21; its self-hosted font, task 023, accepted, §2.22) has `lang="he"` and `dir="rtl"` on the container, the heading and every line, one text node per line, start-aligned with logical spacing, inside the LTR page. Hebrew quoted in interface lines is isolated with `<bdi>`; the interface's numeric labels beside it were checked in en, uk and ru. Numerals inside RTL source text are not covered: this sample has none. Task 049 (§2.45) queues F4: the evaluator and the Hebrew font's English copyright notice sit in uk/ru interface lines without `lang="en"` |
| Outputs: screenshots 3 languages × 2 themes × widths | Done, accepted as historical output | 90 screenshots: 5 screens × en/uk/ru × light/dark × 360/768/1280 px (task 042, §2.39), of task 042's build (2026-11-01). Later changes (tasks 043–053) are covered by those tasks' own evidence and screenshots, so not all 90 show the final build. They are indexed in `data/verification/20261027-001/task-042/screenshots/OUTPUT_INDEX.md`, in the gitignored evidence folder |
| Outputs: terminology review list (L10N-15, OQ-39) | Done, in review (list); terms provisional | Task 049 gathers the list into one document, [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md): the §17 terms, the terms below and those the UI uses without a list, each counted for consistency in the resources, with ten questions for the reviewer (T1–T10). T1 (two forms of *research panel*) and T2 (*часова шкала / временная шкала* once, against §17's *Хронологія / Хронология*) are real inconsistencies, to be applied after the review. No review has taken place. The list itself is an implementer output. Task 007 adds *aligned* (зіставлений / сопоставленный), *original-language text* (текст мовою оригіналу / текст на языке оригинала) and *local copy* to it. Task 009 adds *historical timeline* (історична хронологія / историческая хронология, after the §17 glossary's *Хронологія / Хронология*) and *dating data* (дані про датування / данные о датировке). Task 008 adds *witness* (свідок тексту / свидетель текста), *attested* (засвідчений / засвидетельствованный) and *parallel attested by a cited source* (паралель, підтверджена вказаним джерелом / параллель, подтверждённая указанным источником). Task 011 adds the transcription terms: *lacuna* (лакуна), *supplied by the editor* (доповнено редактором / восполнено издателем), *uncertain reading* (непевне прочитання / неуверенное прочтение), *illegible character* (нерозбірливий знак / неразборчивый знак), *added above the line* (додано над рядком / добавлено над строкой), *erased* (стерто / стёрто), *spelling as written* (написання як є / написание как есть), *regularized form* (нормалізована / нормализованная форма) and the markers *corr.* (випр. / испр.) and *reg.* (норм.). The native-speaker review it asks for is the owner's to arrange (OQ-39 recommends owner plus a specialist). Task 025 adds *account of the same episode* (розповідь про той самий епізод / рассказ о том же эпизоде), *harmony of the Gospels* (гармонія Євангелій / гармония Евангелий), *episode* (епізод / эпизод) and *the feeding of the five thousand* (нагодування п’яти тисяч / насыщение пяти тысяч). Task 027 adds *edition line* (рядок видання / строка издания), *designation* (позначення / обозначение), *not recorded in this source* (не зазначено в цьому джерелі / не указано в этом источнике), *scribal hands* (почерки писарів / почерки писцов), *attestation status* (статус засвідчення / статус засвидетельствования) and *witness details* (відомості про свідка тексту / сведения о свидетеле текста). Task 029 adds *bounds recorded by HGV* (межі, зафіксовані HGV / границы, зафиксированные HGV), *approximate bounds* (приблизні межі / приблизительные границы), *catalogue dating* (каталожне датування / каталожная датировка), *kind of dating* (вид датування / вид датировки), *date of a surviving witness* (датування збереженого свідка тексту / датировка сохранившегося свидетеля текста), *solid band* (суцільна смуга / сплошная полоса) and *tick* (поділка / деление). OQ-39 is due before M09 sign-off, and M05 may show the terms as provisional, so it does not block M05 |
| OQ-21 script handling | Delegated [R] | Recommended default: text exactly as stored, transcription markings per §12.9, RTL per §21; diacritic toggles and transliteration postponed. The markings of the Greek sample are implemented (task 011, accepted, §2.12); the rest comes with the samples (6) |
| OQ-22 fonts | Delegated [R] | See UX-04 |
| OQ-23 symbols and order | Delegated [R] | The recommended defaults are implemented: generic line symbols in one style, alphabetical order by localized name (§2). The owner may choose otherwise |
| OQ-24 demonstration data | Delegated [R] | The recommended default and this run's goal set the rules: neutral, visibly labelled placeholders isolated from the catalogue, authentic sourced excerpts only, no invented dates, attributions or relationships. Applied in (4–6) |
| Editorial introductions (D-051) | Owner decision, not blocking M05 | Drafts, visibly marked as unreviewed. Choosing the verifiable sources and approving the texts is a content decision for the owner (D-051). OQ-24 lets M05 show visibly marked drafts, so this blocks treating the texts as approved, not M05. A concrete source proposal will come when it is taken up |

### 6.2 Proposed task sequence (split further where useful)

1. **Done:** Settings foundation (task 001).
2. Split into:
   - 2a. **Done:** preferred language of texts with truthful version selection and fallback (task 002).
   - 2b. **Done:** reading text size (task 003).
3. **Done:** responsive shell (navigation drawer and rail), the UX-05 home areas, and the reader-focus fix (task 004).
4. Split into:
   - 4a. **Done:** passage selection and version-specific passage links (task 005).
   - 4b. **Done:** the research-panel container (side by side from 1280 px, sheets below) and the selected passage's context (task 006).
   - 4c. The panel's sections, split into:
     - 4c-1. **Done:** Original text and Translations, with truthful unavailable states (task 007).
     - 4c-2. **Done:** Witnesses and source-attested Parallels, with truthful no-data states (task 008). Their populated layouts need data or a labelled demonstration (6).
     - 4c-3. Fragmentary transcription markings (§12.9, RDR-24), split into:
       - 4c-3a. **Done:** a source-verified sample manifest for one isolated Greek demonstration (task 010, accepted as preparation).
       - 4c-3b. **Done:** the isolated, labelled demonstration that renders those markings, with text alternatives, in en/uk/ru, both themes and all widths (task 011, accepted). Separate tasks remain:
         - Coptic (sample accepted, task 013; specimen accepted, task 014; self-hosted font accepted, task 015), Classical Chinese (sample accepted, tasks 016–017; specimen accepted, task 018; serif font accepted, task 019) and RTL (source sample accepted, tasks 020–021; specimen accepted, task 022; self-hosted font accepted, task 023);
         - the markings inside a reader-style layout: **done** by the Witnesses demonstration (task 027, accepted, §2.26). Only the corrector's siglum remains undemonstrated, because the record names no hand (manifest §5 of the fragmentary-greek sample);
         - populated witnesses, parallels and timeline (parallels: one isolated demonstration accepted, task 025, §2.24; witnesses: the source specification of one example accepted, task 026, §2.25, and its isolated demonstration accepted, task 027, §2.26; timeline: the source and display specification accepted with qualifications, task 028, §2.27, and its isolated demonstration implemented and desktop-reviewed, task 029, §2.28);
         - the final audit (8, §6.3).
   - 4d. **Done:** the reader breadcrumb (RDR-06, task 012, accepted, §2.13).
5. Tradition timeline, split into:
   - 5a. **Done:** the timeline area with its explicit no-dating-data state (task 009).
   - 5b. A populated timeline prototype: from sourced dating data with provenance, or as an isolated, clearly labelled demonstration (with step 6) that invents no dates, ranges or chronology. Split into:
     - 5b-1. **Done:** the source and display specification for one dated object, the pinned HGV dating of P.Cair. Zen. 3 59450, with its year convention verified; no UI (task 028, accepted with qualifications, §2.27, [manifest](demo-samples/timeline/MANIFEST.md)).
     - 5b-2. **Done (implemented and desktop-reviewed; narrow-screen verification pending in the audit):** the isolated timeline demonstration itself, `/demo/timeline` (task 029, §2.28). One entry: it is not a tradition timeline and does not complete TL-01–TL-08, UX-07 or M05.
6. Isolated, labelled demonstrations where M05 needs them, and authentic script samples with provenance.
   - 6a. **Done:** a source-verified manifest for one Coptic sample (task 013, accepted as preparation, §2.14).
   - 6b. **Done:** its isolated specimen, with the installed fonts checked on pixels (task 014, accepted for the local Windows specimen, §2.15).
   - 6b-2. **Done:** the specimen's self-hosted OFL font, Noto Sans Coptic 2.004, checked on pixels (task 015, accepted with cross-browser and cross-platform limits kept, §2.16, delegated under UX-04).
   - 6c. Classical Chinese:
     - 6c-1. **Done:** a source-verified manifest for one sample (task 016, corrected in task 017, accepted as source preparation, §2.17).
     - 6c-2. **Done:** its isolated specimen, installed fonts first (task 018, accepted with serif typography and platform portability open, §2.18).
     - 6c-3. **Done:** its self-hosted OFL serif, Noto Serif CJK TC 2.003 Regular (task 019, accepted with explicit size and platform limits, §2.19).
   - 6d. RTL, with pointed Hebrew:
     - 6d-1. **Done:** a source-verified manifest for one sample (task 020, corrected in task 021; accepted as source preparation for the isolated local demonstration, with its recorded limitations, §2.20).
     - 6d-2. **Done:** its isolated specimen, first in an interim installed serif (task 022, accepted as an isolated local RTL specimen with interim-font and coverage limits, §2.21).
     - 6d-3. **Done:** its self-hosted OFL serif, Noto Serif Hebrew 2.004 Regular (task 023, accepted with the stated platform and coverage limits, §2.22, delegated under UX-04).
   - 6e. The populated demonstrations of 4c and 5b, all delivered (6e-1 to 6e-4 below; the timeline in 5b-2).
     - **Parallels, scope clarified by the owner** (relayed in the task 023 prompt, 2026-10-30): the later parallels task uses ONE standard Gospel parallel, for example the feeding of the five thousand, as a labelled UI demonstration. Its exact passage references are verified, and a source is cited for the comparison. No exhaustive search for parallels, broad literature survey or bespoke research is wanted.
       - 6e-1. **Done:** the source and data specification for that one pair, John 6:1–13 and Mark 6:30–44, as grouped by A. T. Robertson's *Harmony of the Gospels* (1922), §72, with a proposed UI mapping; no UI (task 024, accepted as preparation, §2.23).
       - 6e-2. **Done:** the isolated, labelled Parallels demonstration itself, `/demo/gospel-parallel` (task 025, accepted, §2.24). One populated demonstration only: it does not complete Acceptance 6b or RDR-25.
     - **Witnesses** (task 026 prompt): one minimal, authentic witness and attestation example, reusing the accepted Greek papyrus, never a witness of John.
       - 6e-3. **Done:** its source and data specification, with no UI (task 026, accepted as preparation with implementation decisions, §2.25, [manifest](demo-samples/witness-attestation/MANIFEST.md)).
       - 6e-4. **Done:** the isolated Witnesses demonstration in a reader-style layout beside the fragmentary markings, `/demo/witness-attestation` (task 027, §2.26). One witness only: it does not complete Acceptance 6b or RDR-23.
7. *(Reserved for splits of 4–6.)*
8. Final M05 acceptance audit. Task 030 ran the gap audit and reconciled the documents (§6.3). What remains is seven small steps, one task each, in this order:
   - 8a. **Done and accepted (task 031, §2.29):** breadcrumb link targets of at least 44 px (§14) on every breadcrumb: the reader, the tradition pages and the seven demonstrations (shared `.rt-breadcrumb`). CSS only; checked at 360/768/1280/1920 in en/uk/ru, light and dark. Tracked since the review of task 012.
   - 8b. **Done and accepted (task 032, §2.30):** timeline clarity (task 030 findings, §2.28), in wording and markup only, with no new data or date:
     - the axis ends: make the caption, the About text or the end labels say the same thing as the "175 BCE" and "225 BCE" ticks;
     - `aria-hidden` on the tick labels inside the named image;
     - non-breaking spaces in the uk and ru era labels.
   - 8c. **Done and accepted (task 033, §2.31):** the automated accessibility scan: axe-core, as a verification-only tool outside the app, on every screen (the 14 `@page` routes) at 360 and 1280 px, light and dark, in en, with uk and ru on the reader and Settings. A report only, no fixes.
   - 8d. Fixes for the scan's findings, split by finding: the queue in §2.31 (V1, V2, I1a, V3a, V4, I1b), in the order and grouping the review decides. **Queue worked through:** V1 and V2 (task 034, §2.32) and I1a and V4 (task 035, §2.33) fixed and accepted; V3a and I1b fixed (task 036, §2.34) and accepted; V3b pending manual review.
   - 8e. One keyboard and contrast pass over every route at 360 and 1280 px: Tab order, visible focus, Escape, no trap. Also journeys J-01, J-03 (layout), J-11, J-15 and J-18 on the build current then (2026-10-31; later changes were checked by their own tasks, not by a journey rerun on the final image). **Accepted as the report-only audit** (task 037 interrupted, completed by task 038, §2.35). Its queue: K1 and K2 fixed in task 039 (§2.36, accepted); K3 begun in task 040 (§2.37, a partial improvement) and completed in task 041 (§2.38, accepted for the scoped fix).
   - 8f. Responsive and regression review of every route at 360/768/1280/1920, the §1 checklist per route (Acceptance 1, UX-01), a key-completeness and hardcoded-string scan (Acceptance 2, L10N-03), the API and source smoke, and the output screenshots (3 languages × 2 themes × 3 widths). **First part delivered** (task 042, §2.39, accepted as a report-only audit): the responsive and layout review, the §1 items 1, 2 and 9, and the output screenshots. **Second part delivered** (task 049, §2.45, accepted, report-only): the string scan and the §1 items 3–8; the API and source smoke is task 048's, as the app is unchanged. Its findings: F1, F2 and F4–F7 fixed in task 050 (recovered in task 051, accepted, §2.46); F3 left.
   - 8g. The terminology review list as one document, with the localization cleanup noted by reviews (the uk/ru double full stop "226 до н. е.." in the timeline's raw-value note, task 032 review), then a final reconciliation and the acceptance report. **The list is delivered** (task 049, [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md), accepted as a deliverable; the terms stay provisional), and the double full stop F1 is fixed (task 050, §2.46). **The final reconciliation and the acceptance report:** task 052, [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md), accepted with B1 open. B1 corrected in task 053 (§2.47), pending final review. That report claims M05 only if every mandatory row is done and reviewed, or the owner has decided otherwise.

M05 is complete only when every row above is Done, or Delegated with its recommended default implemented and documented, or accepted by the owner as deferred. The remaining owner decisions are listed in §6.3. None blocks steps 8a–8f.

### 6.3 Acceptance-gap audit (run 20261027-001, task 030)

**Basis:** ROADMAP M05: its scope, its seven acceptance items (two are numbered 6, so they are cited here as 6a, 6b and 7), its verification and its outputs. Also the requirements it cites (UX-01–UX-16, L10N-01–L10N-07, L10N-10, L10N-11), and UI_UX_GUIDELINES §1, §12.7–§12.9, §14, §15 and §22. TL, RDR and TXH requirements count only where an M05 item depends on them: UX-07 needs a historical timeline, and 6b names §12.7–§12.9. They are not M05 acceptance in full.

Status words:
- **Reviewed:** an independent review accepted it.
- **Claude's evidence:** it was checked only by Claude's own scripts.
- **Unverified:** nobody has checked it.

**1. Mandatory M05 behaviour, implemented and reviewed:**
- **Settings, persisted:** the interface language, the theme (light, dark, system), the preferred language of texts and the reading text size, independent of each other. Acceptance 3, UX-03, L10N-04–L10N-06. Tasks 001–003, reviewed live.
- **Home and tradition pages:**
  - two equal cards on home (6a, UX-06) and the three-area home (UX-05);
  - tradition pages with the description (an editorial draft), the works and the timeline area's no-dating-data state (UX-07 without search, which is M10).
  - Stages 1–2 and tasks 004 and 009.
- **The shell:** docked navigation, the reader rail and the drawer (UX-10 shell). Task 004.
- **The reader:**
  - passage selection and links (RDR-03, RDR-04, RDR-22);
  - the research panel beside the text, or as a sheet;
  - its four sections with truthful no-data states (6b, the real-reader part);
  - the breadcrumb.
  - Tasks 005–008 and 012.
- **Labelled, isolated demonstrations** (UX-16, INT-03):
  - the fragmentary Greek markings, in their own page (011) and in a reader-style layout (027);
  - one witness (027);
  - one source-attested parallel (025; the owner allowed only this one);
  - the Coptic, Classical Chinese and pointed Hebrew specimens, with self-hosted OFL fonts (014–015, 018–019, 022–023).
  - Polytonic Greek is in 011. Acceptance 5 for the four listed scripts is met in Chrome on Windows 11 only.
- **The timeline demonstration (029):** implemented and desktop-reviewed. Its 360 px behaviour was re-checked by task 030 (§2.28), which is Claude's evidence and awaits review.
- **Per screen:** localization in en/uk/ru, no misleading controls (UX-09) and the UX-12 states for the current data, per task.

**2. Mandatory behaviour still missing or unverified.** Each gap has its requirement and one follow-up:

| # | Requirement | Gap | Follow-up |
|---|---|---|---|
| G1 | M05 verification "automated accessibility scan"; UX-11 "Checked with an automated tool plus a manual keyboard pass for each new screen" | Never run on any route. Task 033 ran it, accepted as the report-only audit (§2.31): no contrast or target-size violation; five root causes and one finding from the incomplete results, queued for 8d. Task 034 fixed V1 and V2 (accepted, §2.32), task 035 I1a and V4 (accepted, §2.33), task 036 V3a and I1b (accepted, §2.34); V3b pending manual review | 8c (done, accepted), then 8d (V1, V2, I1a, V4, V3a, I1b accepted; V3b manual review) |
| G2 | §14 "Touch targets at least 44 px" | Every breadcrumb link was about 19 px high. That met WCAG 2.5.8 through spacing, but not §14. Task 031 makes them at least 44 × 44 px on all 10 breadcrumb routes (§2.29), accepted | 8a |
| G3 | TL-02/TL-03 honesty of dates; Acceptance 1 "Explicit honesty" | The timeline's band ends at the "225 BCE" tick and the axis at "175 BCE", while the text says 226 and "to 176" (§2.28). The tick labels are exposed inside the named image, an accessibility finding pending verification rather than an established WCAG violation. The uk "до н. е." wraps. Task 032 addresses all three, accepted (§2.30): the caption and About text say "from the start of 325 to the start of 175 BCE", the band's ends are labelled "Start of 275 BCE" and "End of 226 BCE" at their caps, the drawing is `aria-hidden` (no child in Chrome's tree; no screen reader used), and the era abbreviations use no-break spaces | 8b |
| G4 | Acceptance 7, UX-11: full keyboard operation, visible focus, contrast 4.5:1 and 3:1 | Checked per task, mostly by Claude's scripts, with review spot checks. The consolidated pass over every screen ran on the build current then (2026-10-31; tasks 037–038, §2.35, accepted as the report-only audit): no trap, a visible indicator at every Tab stop, no text below its threshold; three findings queued: K1 and K2 fixed (task 039, §2.36, accepted), K3 (tasks 040–041, §2.37–§2.38, accepted for the scoped fix) | 8e (accepted), K3 (accepted) |
| G5 | Acceptance 4, UX-10: 360/768/1280/1920, no sideways scroll at 360 | Per task, mostly Claude's evidence. Review has no independent narrow-screen acceptance of 029. Task 042 ran the final regression of all routes (§2.39, accepted as a report-only audit): no overflow at 320–1920 px or at 200% zoom. The 44 px fix (L1) is reviewed for its scope (tasks 043–044, §2.40); T1 and T2 are accepted (task 045, §2.41); R1 is taken on phones in task 046 (§2.42, accepted for its scope); L3 and O1 are task 047 (§2.43, accepted for L3, placement and pointer presses) and task 048 (§2.44, the touch tap, accepted for the scoped fix) | 8f (accepted) |
| G6 | Acceptance 1, UX-01: the §1 checklist on every screen | Not formally run on every screen since stage 3's seven; Settings and the seven demonstrations came later. Task 042 mapped items 1, 2 and 9 on all 15 routes (§2.39, accepted as a report-only audit); task 046 (§2.42, accepted for its scope) takes item 1 for the real reader on phones; task 049 (§2.45, accepted) maps items 3–8 on all 15 routes, all passing; F4 partly fixed in task 050, its rest assessed in the acceptance report (B1) | 8f (accepted) |
| G7 | Acceptance 2, L10N-01, L10N-03: no hardcoded strings, every key in en/uk/ru | Final scan in task 049 (§2.45, accepted): complete for every reachable state. F5 applied in task 050 (§2.46, recovered in task 051, accepted); F3 left (hygiene) | 8f (accepted) |
| G8 | M05 verification: journeys J-01, J-03 (layout), J-11, J-15, J-18 | Passed per task; rerun in 8e on the build current then (2026-10-31; tasks 037–038, §2.35, accepted as worker evidence; later changes were checked by their own tasks, not by a journey rerun on the final image): every scripted check passed, and the one false failure of J-11 in a superseded run is explained | 8e (accepted) |
| G9 | M05 outputs: screenshots 3 languages × 2 themes × 3 widths; the terminology review list | Screenshots in task 042. The list is one document since task 049 ([M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md), accepted as a deliverable); its terms stay provisional until the OQ-39 review | 8f (screenshots), 8g (list) (accepted) |

**3. Outside M05: data, backend or later milestones.** Each item is named so that nothing is deferred silently:
- **UX-07:**
  - the tradition page's search interface: M10. UX-09 forbids a control that does not work.
  - a populated tradition timeline (TL-01, TL-05, TL-06, TL-08, termini, BCE/CE crossing): dating hypotheses with provenance, D-065, in M07/M09.
- **UX-08:** the works list's attribution, typed date and counts: M07/M09.
- **UX-12** *no results* (M10) and *not yet analyzed* (M11/M12); **UX-13**, the AI container (M11/M12).
- **RDR-23 and RDR-25 in full:** several witnesses sorted by dating, the other three attestation statuses, *Show witnesses not covering this passage*, several parallels, *Open parallel* and *Compare*. These need witness and parallel data (M09, LIB-11, LIB-17); *Compare* needs parallel reading, which is not in the MVP. See D1.
- **RDR-05, RDR-06 and others:** version-independent links (M09), a version selector (M09), the breadcrumb's Collection level and a work page.
- **The tradition mapping:** tradition data from the API replaces it (M07).
- **UX-14's shared historical-date display:** it comes with HistoricalDate data (M07/M09). Today two demonstrations share the HGV constants and strings. One more component now would be speculative (D-088).
- **Not M05 criteria, still limits:**
  - the native-speaker terminology review (L10N-15, OQ-39, due before M09 sign-off);
  - the owner's approval of the editorial introductions (D-051);
  - other browsers and systems.

**Explicit limits kept:**
- **No corrector's siglum** in the Greek sample: the record names no hand. §12.9 applies only "where the source records it".
- **Provisional uk/ru terminology.**
- **No invented dates, readings or relationships.**
- **No native-language review** has been done.
- **No cross-browser or cross-platform testing:** Chrome on Windows 11 only.
- **No screen-reader pass** has been done. The owner excluded it from M05 on 2026-11-01 (D3 below). That is owner-excluded scope, not a pass.

**Decisions for the owner or the review** (none blocks 8a–8f):
- **D1 (review):** can 6b be met by the isolated demonstrations, as §6.1 reads it, with the rest of §12.7–§12.9 left to M09 real data? If not, the only addition that invents nothing is a neutral, labelled key to the three statuses not shown, with no witness. It is not proposed unless asked. **Settled in task 052** ([M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) §5, for review): 6b asks that the layout *includes* the sections and markings with labelled demonstration data, and UI_UX_GUIDELINES §22 gives the populated sections on real data to M09. Met.
- **D2 (owner):** L10N-11 also names Devanagari, and RTL numerals and punctuation, and UX-04's fallbacks name Devanagari. No M05 sample covers them, and acceptance 5 does not list them. Are they M05 acceptance, or verified when such content arrives? A sample would need new source research, which this run does not do without the owner's word. **Settled in task 052 as outside M05 acceptance** ([M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) §5, for review). Acceptance 5 names four scripts. M05's *Requirements* line also names requirements finished later, such as UX-07's search in M10. L10N-11 and UX-04's Devanagari fallback stay mandatory in Phase 1 (D-012, D-069), to verify when such content arrives. This is a reading of the wording, not an owner deferral. **The review of task 052 accepted D2 only as unverified future-script coverage** outside the explicit four-script sample acceptance. The Phase 1 obligations stay, and L10N-11 is not claimed complete.
- **D3 (owner):** UI_UX_GUIDELINES §15 recommends an NVDA spot check [R], and the selected-passage state "validated with a screen reader in M05". No screen reader is installed or used. Should one be run, by installing NVDA or by the owner? **Owner decision, 2026-11-01: not needed for M05** ("Эта часть не нужна."). Screen-reader validation is owner-excluded scope. It is not tested, not passed, and it does not block M05. The selected-passage state's screen-reader validation is excluded with it. Keyboard, focus, semantic markup and the other accessibility requirements stay in scope. V3b, the unnamed open listbox and the rest of F4 are assessed against their own requirements in the final reconciliation (§2.46), not under this exclusion.
- **D4 (not a blocker, per the task 030 review):** OQ-21–OQ-24 are answered for M05 by the defaults delegated in this run and documented in §6.1 as [R]. Their provenance stays "delegated in run 20261027-001", never an owner approval. The owner may confirm or change them at any time.
- **D5 (owner):** is Chrome on Windows 11 enough for M05, or is another browser wanted before acceptance? **Task 052:** no M05 criterion names a browser or device, so this is a stated limit, not a blocker. The owner may still ask for more ([M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md) §5).
- **D6 (review, delegated), settled by the review of task 031:** keep the whole-year geometry, name the start and end boundaries, and add band end labels tied to the recorded range. Task 032 does both the wording and the labels (§2.30), accepted.
