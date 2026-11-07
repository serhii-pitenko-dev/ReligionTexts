# Demonstration proposal: one dated papyrus on an isolated timeline (P.Cair. Zen. 3 59450)

> **Navigation note (2026-11-07).** This manifest is kept as written in tasks 028 to 032: the specification and build record of the isolated timeline demonstration. Its source and provenance (§1) are unchanged. Its status lines predate the later reviews; the dated notes under the status line and in §6 point to them. M05, this demonstration included, was accepted within the approved prototype scope by the [final review](../../M05_FINAL_REVIEW.md) of 2026-11-05, and the limits in force are in [STATUS](../../STATUS.md#3-m05-limits-that-stay-in-force).

**Status:** a source and display specification from run 20261027-001, task 028 (2026-10-31), **accepted with qualifications** (§5). The qualifications are applied in this text. **Implemented in task 029** (2026-10-31, §6), **awaiting review**.

> *Dated note (2026-11-07):* "awaiting review" above is superseded. The review of task 029 checked the desktop page and left narrow-screen verification to the audit ([M05_PROGRESS §1.1](../../M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps), row 029); the note in §6 gives that evidence. The clarity revision of task 032 was accepted (§6.1), and the final review accepted M05 as complete within the approved prototype scope.

- **What it is:** the specification of the isolated, labelled populated timeline demonstration of step 5b ([M05_PROGRESS](../../M05_PROGRESS.md) §2.27, §2.28, §6.2), under UI_UX_GUIDELINES §10 and TL-01–TL-08, and a record of how it was built (§6).
- **What it is not:**
  - not tradition chronology: the papyrus is a documentary business letter, it is not assigned to a tradition in this library, and no tradition page shows it;
  - not catalogue data, and not an import (D-097);
  - not a date of John, of Christianity, of Buddhism or of any work in the library, and no relation to any of them is claimed.
- **Changes:** task 028 was documentation only. Task 029 added the page, its provider, styles and strings (§6); no data file, font, backend or Docker configuration.
- **Status of the choices:** those marked **[R]** are recommendations under delegated scope, not owner decisions. The task 028 review accepted them within that scope (§5).

## 1. Source and the fields it supports

It reuses only the HGV record already accepted in tasks 010, 026 and 027. It is pinned at idp.data commit `d9387868bbe30de24f4674805b28ae1070029e1b`, path `HGV_meta_EpiDoc/HGV2/1089.xml`. The file has 3,674 bytes and SHA-256 `74c43f365a14407a0c4ef6606ae4ab31f68b8991baa286809827ee3cfc58276c`, both in [`../witness-attestation/source/hgv-1089.xml`](../witness-attestation/source/hgv-1089.xml) and in the task 010 evidence. No other object was researched.

The record holds `<origDate notBefore="-0275" notAfter="-0226" precision="low">Mitte III v.Chr.</origDate>` and the general note "Datierung nach dem Rahmen des Zenon - Archivs."

| Field | In the record | Used for |
|---|---|---|
| Date as written | "Mitte III v.Chr." | **The primary display**, verbatim with `lang="de"`, and the gloss *middle of the 3rd century BCE*: task 027's `Wd.Date.Gloss` words, en/uk/ru, held since task 032 as `Tl.Date.Gloss` with no-break spaces (§6.1) |
| Lower bound | `notBefore="-0275"` | The band's start: **275 BCE** (§2) |
| Upper bound | `notAfter="-0226"` | The band's end: **226 BCE** (§2) |
| Precision | `precision="low"` | Text and dashed band ends: the bounds are approximate, not firm limits |
| Basis | HGV's note on the Zenon archive | Quoted verbatim, with task 027's gloss *dated by the context of the Zenon archive* |
| Exact date (`when`), certainty (`cert`), evidence category (`evidence`), calendar (`datingMethod`, `calendar`) | **Absent** | Nothing. No exact year, probability or distribution is shown or derived |
| Other datings, a hypothesis type (*traditional*, *scholarly*) or a dispute | **Absent** | Nothing. No second event or competing hypothesis is created |

**What the bounds are.** They are the **bounds recorded by HGV** for this papyrus, with the phrase and `precision="low"`. All 14 neighbouring records that read "Mitte III v.Chr." (TM 1080–1099, same commit) record the same `-0275`, `-0226` and `precision="low"`. That consistency suggests that HGV gives this phrase fixed bounds, but it is only an inference: HGV's rule for the phrase was not sourced (§2, *Limits*). The bounds are **not** evidence for this papyrus at 275 or at 226 BCE, nor for any year between them. The page says so, and keeps the verbatim phrase first.

## 2. The numeric year convention

**Finding:** HGV's signed years use **historical numbering with no year 0**. `-0275` is 275 BCE, and `-0226` is 226 BCE.

**Sources** (saved, hashed and quoted verbatim in `checks/year-convention.txt`):

1. **TEI P5, version 4.12.0, [att.datable.w3c](https://tei-c.org/release/doc/tei-p5-doc/en/html/ref-att.datable.w3c.html).** This class supplies `@notBefore` and `@notAfter`. Its values conform to "W3C XML Schema Part 2: Datatypes Second Edition" (2004). Its note says: "Note that this format does not currently permit use of the value 0000 to represent the year 1 BCE; instead the value -0001 should be used."
2. **[W3C XML Schema 1.0 Part 2, Second Edition](https://www.w3.org/TR/2004/REC-xmlschema-2-20041028/), §3.2.7.** It says: "There is no year 0, and '0000' is not a valid lexical representation. '-0001' is the lexical representation of the year 1 Before Common Era (1 BCE, sometimes written "1 BC")."
   - **Caution:** [XML Schema 1.1](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) reversed this and adopted astronomical numbering, with '0000' as 1 BCE and '-0001' as 2 BCE. So the bare format is version-dependent, and source 1 settles which version TEI uses.
3. **The schema the record declares:** EpiDoc 8.13 (`tei-epidoc.rng`, TEI 2.1.0). It types `notBefore` and `notAfter` as `tei_data.temporal.w3c`: the XSD types `date`, `gYear` and the others, from the datatype library `http://www.w3.org/2001/XMLSchema-datatypes`.
4. **EpiDoc Guidelines 9.8.**
   - The [HGV appendix](https://epidoc.stoa.org/gl/latest/app-papy-hgv.html) maps HGV's *Datierung* to [Date of origin](https://epidoc.stoa.org/gl/latest/supp-historigdate.html).
   - That page says: "B.C.E./B.C. dates should be recorded as negative numbers (i.e. preceded by "-"); NB there is no year "0"". Its example `-0355` reads "Circa 355 B.C.E."
   - It states this for the `-custom` attributes it recommends. HGV uses the plain TEI attributes of source 1, which state the same numbering.
5. **HGV's own practice, as a check only.** Four neighbouring records state explicit years:
   - 1081: "17. Okt. 251 v.Chr." is `when="-0251-10-17"`;
   - 1087: "257 - 256 v.Chr." is `-0257`/`-0256`;
   - 1094: "vor 248 - 247 v.Chr." is `-0248`/`-0247`;
   - 1099: "nach 242 - 241 v.Chr." is `-0242`/`-0241`.

   All 4 fit historical numbering, and none fits astronomical numbering. These records were fetched only for this check, and none of their dates is used.

**Conversion for the domain model.** DOMAIN_MODEL §6.10 stores astronomical years (1 BCE = 0).

| HGV value | Year | Astronomical | If misread as astronomical |
|---|---|---|---|
| `-0275` | 275 BCE | −274 | 276 BCE (one year off) |
| `-0226` | 226 BCE | −225 | 227 BCE (one year off) |

The band covers 50 calendar years inclusive, from the start of 275 BCE to the end of 226 BCE.

**Limits:**
- The record declares no calendar. TEI assumes Gregorian for these attributes, while EpiDoc recommends Julian through other attributes. That affects only days, so only years are shown.
- HGV's own rule for normalizing "Mitte" was not consulted, so the bounds are used as recorded, not derived from the phrase.
- Records 1094 and 1099 show that numeric attributes can drop a qualifier ("vor", "nach"), which is one more reason the verbatim phrase always stays visible.

## 3. Minimal accessible timeline mapping [R]

**The page:** `/demo/timeline`, reached only from *Settings › Demonstrations*, after the Witnesses demonstration.
- **Labelling:** *Demonstration data*.
- **What it says:**
  - the papyrus is a documentary letter, and it is not assigned to a tradition in this library;
  - the page claims no connection between it and any tradition or work;
  - the tradition pages still state that this copy holds no dating data, and are unchanged.
- **Data:** one static record in its own demonstration provider, with no request, like the Parallels one (INT-03).
  - The provider copies the record's attribute strings verbatim and converts them in one documented function that cites §2.
  - The implementation's browser check compares these values with the pinned file.

**One entry:**
- **Lane label:** the designation *P.Cair. Zen. 3 59450* and HGV's description "Fragment of letter from Iason to Zenon" (`lang="en"`).
- **Event type:** *date of a surviving witness (the papyrus)*, DOMAIN_MODEL event type W, with the §10 diamond as its marker. It is never labelled a composition date (TL-04).
- **Claim type:** *catalogue dating (HGV)*, DOMAIN_MODEL claim type *catalogue*. It is neither *traditional* nor *scholarly*. Its basis is *catalogue statement*, with HGV's note quoted.
- **Mark:** a solid band from 275 to 226 BCE with **dashed ends** (§10 *uncertain extent*), and a visible text label. Uncertainty is shown by shape and by text, never by colour alone (TL-03).
- **Date text,** in this order:
  1. "Mitte III v.Chr.", then the gloss;
  2. HGV's numeric range in the §17 year-range pattern: en *between 275 and 226 BCE*, uk *між 275 і 226 рр. до н. е.*, ru *между 275 и 226 гг. до н. э.*, followed by *approximate*.

**Axis:**
- linear, with no compressed section and no year 0 (TL-02, D-046);
- a window of 50 years either side of the band, 325–176 BCE, with ticks every 25 years;
- localized era labels (*BCE*, *до н. е.*, *до н. э.*);
- at 360 px, fewer tick labels if they would collide.

**Legend:** only what is drawn: the range band, the dashed uncertain extent and the witness diamond. One line adds that this demonstration has no composition, redaction, translation or edition entries.

**List alternative (TL-07):** a table, always shown below the graphic.
- Its columns are those of §10: Object | Event | Date | Claim type | Source.
- Its one row carries the same information as the graphic.
- With one entry, a *Timeline | List* toggle would add nothing, so none is offered.

**Accessibility:**
- **The graphic:** an inline SVG in a `figure`, with `role="img"`, named by a visible caption that states the window and the single entry. *Built (§6):* the figure is named by that caption, and the SVG by its own `title`, which describes the window, the entry, the phrase and the bounds.
- **The entry's control:** an HTML button on the lane label, with `aria-expanded` and `aria-controls`. Enter or Space opens the details, and a click on the band does the same. *Built (§6), as the review preferred one clear keyboard control:* a native `details`/`summary` below the graphic. The band is not clickable, and nothing in the graphic takes focus.
- **Targets and focus:** targets of at least 44 px, and the existing focus ring.
- **Contrast:** text at least 4.5:1; the band, its outline and the dashes at least 3:1, in both themes.
- **No hover-only information.**

**The only interaction:** activating the entry opens or closes its details. They hold:
- the verbatim date with its gloss;
- the numeric range, with "HGV writes years BCE as negative numbers, with no year 0";
- the precision;
- the basis;
- the event and claim types;
- the HGV attribution (CC BY 3.0, as task 027 shows it), with an external link to the pinned record (new tab, `noopener noreferrer`);
- a link to the existing Witnesses demonstration.

**Not offered:**
- zoom, pan or filters;
- event-type toggles;
- a *Disputed* indicator;
- a link to a work, as there is none (TL-06).

## 4. What one object covers, and what it cannot

| Criterion | Covered by the task 029 page, if review accepts it? |
|---|---|
| TL-01 tradition timeline; UX-07's timeline on tradition pages | **No.** The object is not assigned to a tradition in this library. The tradition pages keep their accepted no-data state (task 009) |
| TL-02 BCE/CE axis | **Partly:** no year 0, and era labels in en/uk/ru (acceptance 2). An entry crossing BCE/CE (acceptance 1) cannot be shown |
| TL-03 ranges, approximate dates, termini | **Partly:** one range band, with its uncertainty shown by shape and text (acceptance 2). There is no point entry or terminus to contrast with it (acceptance 1) |
| TL-04 event types | **Partly:** one type with its own marker and label, and a witness date never labelled as composition (acceptances 1 and 3, for one type). There are no other types and no show/hide (acceptance 2) |
| TL-05 disputed chronology | **No.** One catalogue dating; no competing dating is recorded in this source, and none is invented. That does not mean that no other dating exists |
| TL-06 navigation to works | **No.** There is no work. The entry opens its details instead |
| TL-07 list alternative | **Yes,** for one entry |
| TL-08 long spans, zoom, non-linear marking | **No.** The axis spans 150 years (325–176 BCE) and the band 50; nothing is long enough to need compression, zoom or non-linear marking |
| TL-10 attestation timeline | Not M05 (future), and not attempted |
| L10N-10 historical dates and era labels | **Partly:** one BCE range in en/uk/ru through the §17 pattern. The patterns and wording are provisional (L10N-15) |
| UX-16 / INT-03 isolated, labelled demonstration | **Yes,** following the existing pattern |
| Acceptance 4 and 7: widths, keyboard, contrast | For this page only: checked at 360/768/1280/1920, in en/uk/ru and in light and dark (§6). Not for M05 as a whole |

**Still missing after it,** with sourced dating data for works (M07/M09) or a later demonstration: the tradition timeline itself, several entries and event types, points and termini, disputed hypotheses, navigation to works, and long-span scaling. Inventing entries to fill these is excluded.

## 5. Points put to review, and the task 028 review's decisions

1. **Numeric bounds.** Task 027's acceptance showed the date "without numeric bounds", pending this check.
   - **Recommended [R]:** show them on this page only, after the verbatim phrase, as the approximate bounds recorded by HGV. The Witnesses demonstration stays unchanged.
   - **Truthful minimal alternative:** keep the date as text only, as a one-row list with no axis. That would not populate a timeline.
   - **Decided:** the original phrase first, then HGV's recorded approximate bounds, 275–226 BCE, with no exact date or probability. The Witnesses demonstration stays unchanged.
2. **A separate page** rather than a section of the Witnesses demonstration. §10 describes a tradition-level timeline, and TL-10 is not MVP. **Decided:** a separate isolated page.
3. **Classification:** event type W, claim type *catalogue*, and basis *catalogue statement*. **Decided** as proposed.
4. **The window, ticks and always-visible table** proposed in §3. **Decided** as proposed.
5. **Rights:** the precision and the numeric bounds are further fields of the same HGV record. **Decided:** these already licensed HGV fields may be shown, with attribution.

**Further conditions of that review:** the diamond denotes the event type only and is not placed at a midpoint that would imply a known year; no year 0 and no calendar is invented; the raw values are preserved and any conversion is documented; source links and isolation stay visible; one entry does not satisfy all timeline or M05 criteria. Its wording corrections are applied above: "bounds recorded by HGV" (§1), no "undisputed" (§4), "not assigned to a tradition in this library" (header, §3, §4), and the 150-year axis (§4).

**Evidence:** `data/verification/20261027-001/task-028/` (local, not committed).
- `checks/year-convention.js` reads the saved pages and records and writes `checks/year-convention.txt`. That file holds the hashes, all 14 quotations, found verbatim, the 18 neighbouring dates and the mapping.
- `sources/` holds the pages fetched with only the User-Agent `source-check/1.0`.

## 6. Implementation (run 20261027-001, task 029)

**Delivered 2026-10-31. Implemented and desktop-reviewed; narrow-screen verification pending in the audit** ([M05_PROGRESS §1.1, row 029](../../M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps)). Task 030 re-checked it at 360 px, which is Claude's evidence, for review. It found no overflow and correct values, and three clarity issues for step 8b: the axis-end labels, the tick labels inside the named image, and the uk/ru era-label wrapping ([M05_PROGRESS §2.28](../../M05_PROGRESS.md#228-timeline-demonstration-one-dated-papyrus-run-20261027-001-task-029)). The page `/demo/timeline`, as specified in §3 and decided in §5, with the deviations listed below. No further historical research and no external request was made.

> *Dated note (2026-11-07):* the narrow-screen verification that this paragraph calls pending was done as reviewed worker evidence, not as an independent mobile run: the 360 px check of task 030, whose screenshots the review inspected ([M05_PROGRESS §1.1](../../M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps), row 030); the uk dark 360 px screenshot of task 032, which its review accepted as worker evidence (§6.1 below); and the audit of every route at 320 to 1920 px in task 042, accepted as a report-only audit ([M05_PROGRESS §2.39](../../M05_PROGRESS.md#239-responsive-and-layout-audit-run-20261027-001-task-042)). The final review accepted M05 on that evidence, with Chrome on Windows and emulated sizes only.

**Files** (all in `frontend/ReligionTexts.Web/`):
- `Demonstration/TimelineDemoProvider.cs` (new): the one static record and the axis window. It copies `-0275`, `-0226` and `low` as written, and takes the phrase and basis from the constants the Witnesses demonstration already uses (`HgvWitnessRecord`, unchanged). `HgvYear` reads a signed year by the §2 convention: it refuses `0`, and converts to astronomical years (DOMAIN_MODEL §6.10) only for the axis geometry. The provider has no file and makes no request (INT-03).
- `Pages/TimelineDemo.razor` (new), `Program.cs` (registration), `Pages/Settings.razor` (the link, after the Witnesses one), `wwwroot/css/app.css` (`.rt-tl*` rules).
- `Resources/DemoText.resx`, `.uk.resx`, `.ru.resx`: 51 `Tl.*` strings each. `Resources/SettingsText.resx`, `.uk.resx`, `.ru.resx`: `Settings.Demonstrations.Timeline`. The date gloss, basis gloss, HGV attribution and licence link reuse task 027's strings.

**The page,** in order:
1. *Demonstration data* label, breadcrumb Home › Settings › Timeline, heading, and the isolation text: not data of this copy, not assigned to a tradition in this library, no connection claimed to any tradition or work, tradition pages unchanged. A short line says the dating is HGV's, and that no exact year, probability, other event or other dating is shown.
2. **Legend:** the three marks drawn (solid band, dashed ends, diamond), each with a text that says what it means. The diamond's text says it marks the type of event, not a year. One line names the types and date forms this demonstration does not have.
3. **The figure,** named by its visible caption (window, tick step, "each tick marks the start of its year", one entry):
   - the lane label: the diamond, the designation and the event type;
   - the date: **"Mitte III v.Chr." first** (`lang="de"`) with its gloss, then "Bounds recorded by HGV: between 275 and 226 BCE, approximate";
   - the SVG (`role="img"`, named by its own `title`): the axis, 7 ticks at the starts of 325, 300 … 175 BCE with localized era labels, and the band from the start of 275 BCE (33.333 %) to the end of 226 BCE (66.667 %) with a dashed cap at each end. **No diamond and no other mark sits on the band**, so nothing reads as a year inside it.
4. **The details** (`details`/`summary`, closed at first): the phrase, the bounds with "not an exact date, and no probability", the raw attribute values in code with the conversion note, the basis, the event and claim types, the source with HGV attribution, CC BY 3.0 and the pinned record link, and a link to the Witnesses demonstration.
5. **The table** (TL-07), always shown: Object | Event | Date | Kind of dating | Source, one row, the same information as the graphic. The HGV record link is repeated in its Source cell, so the source stays visible with the details closed.
6. *About this demonstration*: scope, years and scale (150 years, linear, no year 0), what is not part of it, sources and rights. Then *Back to Settings*.

**Deviations from §3:**
- **The control:** the native disclosure below the graphic, not a button on the lane label, and the band is not clickable. This follows the review's preference for one clear keyboard control over SVG controls; nothing in the graphic takes focus.
- **The SVG's name** is its own `title`, with the full description; the figure keeps the visible caption as its name.
- **The lane label** has the designation and event type. HGV's description "Fragment of letter from Iason to Zenon" is in the table's Object cell, not the label.
- **Narrow widths:** in a section 40rem wide or less, the tick labels of 325, 275, 225 and 175 BCE are hidden (their ticks stay), and the table shows each cell as a labelled stack. Its column headers stay in the accessibility tree, and its explicit roles keep it a table.

**Checks** (evidence in `data/verification/20261027-001/task-029/`, local, not committed):
- `dotnet build`: 0 warnings, 0 errors. Only the project's `api` image was rebuilt and its container recreated; the database container and the volumes were not touched.
- A real headless-Chrome check, `checks/browser-check-task029.js`: 54 of 54 passed (`browser-checks.txt`). It reads the pinned record independently of the app (its SHA-256, `origDate` and basis), converts the years itself, and compares the page with them: text, raw values, the band's and caps' pixel positions, the ticks and the table. It also covers the keyboard journey from Settings, the Tab order, the details with Enter and Space and their state in Chrome's accessibility tree, the image's and table's roles and names at 1280 and 360 px, language switching with reloads, en/uk/ru × light/dark × 360/768/1280/1920 (overflow, 44 px targets, text ≥ 4.5:1, band, caps and axis ≥ 3:1), reflow at 640 and 320 px, the system theme, the Witnesses demonstration's unchanged dating, separation from every other page, and requests. Its 26 full-page screenshots, and element shots of the legend, figure and table at 360 px (`checks/figure-shots-task029.js`), are in `screenshots/`.
- The project's API smoke, `scripts/smoke.ps1`: 29 of 29, all 879 John verses identical to the source.

**Limits:**
- One entry, so the coverage of §4 is unchanged: this page does not satisfy TL-01, TL-05, TL-06, TL-08, the other parts of TL-02–TL-04, or any M05 criterion as a whole.
- Headless Chrome on Windows 11 only. No screen reader, no axe scan (the final audit) and no other browser.
- The uk and ru wording is provisional and goes on the terminology review list (L10N-15).

### 6.1 Clarity revision (run 20261027-001, task 032)

**Delivered 2026-10-31; accepted for G3 by the review** ([M05_PROGRESS §2.30](../../M05_PROGRESS.md#230-timeline-clarity-run-20261027-001-task-032)). Step 8b answers the three task 030 findings in wording and markup only.

**Unchanged:** the record, the raw values, the 275–226 BCE bounds, the phrase, the basis, the window (325–176 BCE, 150 years) and every position on the axis.

**Changed:**
- **The caption, the About text and the image name** give the window by its edge instants, as its edge ticks are labelled: "from the start of 325 to the start of 175 BCE". The end of 176 BCE is the start of 175 BCE (§2).
- **Two band labels,** "Start of 275 BCE" and "End of 226 BCE", name HGV's recorded years at the band's dashed caps. This is why the band's right end stands on the 225 BCE tick. No tick is relabelled.
- **The drawing** is in one `aria-hidden` group, so the image is announced by its name only, and its tick labels are not read a second time.
- **Era abbreviations** in the timeline's strings use no-break spaces. The gloss is now `Tl.Date.Gloss`, with the words of `Wd.Date.Gloss`, so the Witnesses demonstration is unchanged.
