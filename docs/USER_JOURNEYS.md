# User Journeys — Religious Texts

**Status:** v1.2 (scope updated in Prompt 02A; J-08 localization note for D-101, 2026-10-25) · **Last updated:** 2026-10-25
Related: [REQUIREMENTS](REQUIREMENTS.md) · [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md) · [ROADMAP](history/ROADMAP.md)

## 1. Purpose

These journeys describe how representative users move through Religious Texts. They guide UI design, smoke checks and, in Phase 2, UI tests. Work names are examples of real works used to illustrate structure. They are **not** a commitment to import those works. Availability statements such as "assume no Ukrainian translation exists" are **hypothetical** scenarios.

**Personas** (see [PRODUCT_VISION §3](PRODUCT_VISION.md)):
- **R**: independent researcher
- **S**: academic scholar or student
- **G**: general reader
- **C**: curator / operator

**Phase labels:**
- **MVP**: Phase 1, available on real data from the first UI release on real data (M09) unless another milestone is named. The interactive M05 prototype is the first functional UI implementation. It already demonstrates layout and localization with labeled demonstration data (D-055).
- **P1-late**: Phase 1, delivered by M10–M12.
- **P2 / P3**: later phases.

## 2. Overview

| ID | Journey | Persona | Phase | Milestone |
|---|---|---|---|---|
| J-01 | Browsing religious traditions | G, R | MVP | M05 (prototype), M09 |
| J-02 | Finding a particular work | R, S | MVP | M09 |
| J-03 | Reading passages | All | MVP | M09 |
| J-04 | Searching for a passage | R, S | P1-late | M10 |
| J-05 | Exploring a historical timeline | G, S | MVP | M09 |
| J-06 | Comparing translations | R, S | MVP (side-by-side: Future) | M09 |
| J-07 | Exploring original-language text | S | MVP | M09 |
| J-08 | Finding related passages | R | P1-late | M11–M12 |
| J-09 | Researching differences between traditions | R, S | P3 (partial in P1-late) | M12, M16–M17 |
| J-10 | Asking AI research questions | R, G | P3 | M17 |
| J-11 | Switching the UI language | All | MVP | M05, M09 |
| J-12 | Configuring a preferred content language | R, G | MVP | M09 |
| J-13 | Reading a translation in a language different from the UI | R, S | MVP | M09 |
| J-14 | Opening a work without a translation in the preferred language | G | MVP | M09 |
| J-15 | First visit and browser language detection | G | MVP | M05, M09 |
| J-16 | Following a direct link to a passage | All | MVP | M09 |
| J-17 | Checking provenance and license of a text | S | MVP | M09 |
| J-18 | Adjusting theme and reading comfort | All | MVP | M05, M09 |
| J-19 | Importing a new source | C | Phase 1 | M08 |
| J-20 | Signing in and syncing preferences | R | P2 | M14 |
| J-21 | Tracing a passage across manuscript witnesses | S, R | MVP | M08 (data), M09 |
| J-22 | Exploring Pali–Āgama parallels | R, S | MVP | M08 (data), M09 |
| J-23 | Comparing how translations render an original-language word | S | Future (planned, OQ-37) | M16 candidate |
| J-24 | Viewing the attestation timeline of a passage | S, R | Future (not MVP) | M16 candidate |

## 3. Journeys

### J-01 · Browsing religious traditions
**Persona:** G, R · **Phase:** MVP · **Related:** UX-05, UX-06, UX-07, LIB-01, INT-01

**Goal:** Get an overview and choose a tradition.

**Steps:**
1. The user opens the home page.
2. The center area shows **Christianity and Buddhism** as cards of equal weight, the Phase 1 traditions (D-067). Each card has a symbol, a short neutral introduction and a link to the tradition. Judaism and Hinduism cards come in Phase 2.
3. The user activates the Buddhism card, by mouse or keyboard.
4. The tradition page opens with its name, description, search box, timeline and works list.

**Expected outcome:** The user reaches the tradition page in one step. No tradition is visually privileged. The introductions are visibly editorial text, not primary sources (D-051).

**States and edge cases:** Loading skeletons while data loads. Error state with a retry option if the API is unreachable. The right panel is reserved and non-interactive (UX-09).

### J-02 · Finding a particular work
**Persona:** R, S · **Phase:** MVP · **Related:** UX-08, LIB-04, LIB-05, LIB-14, LIB-15

**Goal:** Locate a known work (for example, the Gospel of Mark) and see its basic facts before opening it.

**Steps:**
1. On the Christianity tradition page, the user scans the works list: the canonical Gospels and the available non-canonical Gospels. Each Gospel's canonical status is stated relative to a named canon (LIB-04). Each entry shows title, attribution, typed date, character count with its version, original language, available languages, and whether witness transcriptions exist.
2. *(Phase 2)* A work shared by several traditions, such as Genesis in Judaism and Christianity, appears on each tradition page with its tradition-specific context (LIB-05).
3. The user opens the work.

**Expected outcome:** The user identifies the work and understands which versions exist before opening it.

**States and edge cases:**
- Disputed dating shows a *disputed* marker.
- Unknown authorship shows *unknown* or *anonymous*, which mean different things.
- Long lists are paginated on the server.
- An empty list shows a no-works state.

### J-03 · Reading passages
**Persona:** All · **Phase:** MVP · **Related:** RDR-01–05, RDR-07, RDR-13–17, CLP-04, CLP-05

**Goal:** Read a work comfortably and inspect individual passages.

**Steps:**
1. The user opens a work without a passage reference.
2. The reader picks the default text version (CLP-04) and shows its language and version in the header. The first visible passage is selected and its details appear in the research panel.
3. The user selects another passage. It is highlighted, the research panel updates without a page reload, and the URL updates.
4. The user moves to the next page or jumps to a division (for example, a chapter or vagga) through server-side pagination.
5. The user increases the reading font size.

**Expected outcome:** Smooth reading. The selection always matches the research panel. The position is always reflected in the URL.

**States and edge cases:**
- Loading of the next page.
- Error while fetching a page.
- A work whose versions use different structures shows the labels of the active version.

### J-04 · Searching for a passage
**Persona:** R, S · **Phase:** P1-late (M10) · **Related:** SRCH-01–11

**Goal:** Find a passage by reference or by text.

**Steps:**
1. On the Christianity tradition page, the user enters `John 3:16`. The reference resolves and the reader opens there with the passage selected.
2. Next, the user searches for a phrase in quotes. Results show tradition, work, reference, version and language, with the match highlighted. Results in the preferred content language rank first, and results in other languages are still listed.
3. The user filters to Russian only, then activates a result. The reader opens at that passage in that version.

**Expected outcome:** Precise navigation, with the language of every result made explicit.

**States and edge cases:**
- An ambiguous reference lists the candidates.
- An invalid reference shows a localized explanation.
- No results gives suggestions such as removing filters or checking the spelling.
- The query is never silently translated (SRCH-09).

### J-05 · Exploring a historical timeline
**Persona:** G, S · **Phase:** MVP · **Related:** TL-01–08, INT-07

**Goal:** Understand when the works of a tradition were composed, copied and translated.

**Steps:**
1. On a tradition page, the user views the timeline.
2. Composition ranges appear as bands, approximate dates carry a *c.* marker, and manuscript and translation dates use different marker shapes explained in the legend.
3. A work with competing composition hypotheses shows a *disputed* indicator. Expanding it shows each hypothesis, its type (traditional or scholarly) and its source.
4. The user activates an entry and the work opens.

**Expected outcome:** The user sees the chronology together with its uncertainty, never as false precision.

**States and edge cases:**
- Undated works are listed separately.
- The list view is available for screen readers and on phones.
- Era labels follow the UI language.

### J-06 · Comparing translations
**Persona:** R, S · **Phase:** MVP; side-by-side reading is Future (RDR-19) · **Related:** RDR-07, RDR-09, CLP-06, IMP-10

**Goal:** See how different translations render the same passage.

**Steps:**
1. In the reader, the user selects a passage.
2. The research panel's *Translations* section lists the aligned passage in the other available versions, each labeled with language, translator and year.
3. The user switches the main reader to another translation. The selected passage is kept through alignment.
4. *(Future)* The user opens a side-by-side parallel view of two or more versions.

**Expected outcome:** Translations are easy to compare, and every version's identity is always clear.

**States and edge cases:**
- *Not aligned* is shown when no alignment exists.
- A single available version shows *no other translations available*.
- The manual selection is kept when the UI language changes.

### J-07 · Exploring original-language text
**Persona:** S · **Phase:** MVP · **Related:** RDR-08, CLP-08, CLP-09, L10N-11

**Goal:** Inspect the original-language text behind a translation.

**Steps:**
1. With an English translation of the Gospel of Mark open, the user selects a passage.
2. The *Original text* section shows the aligned Greek passage from a critical edition, with the correct font and a language label. It is not translated into the UI language. The *Witnesses* section shows how manuscript witnesses attest it (J-21).
3. The user opens the Greek edition as the main text. Other original-language material, such as a Coptic text, a Classical Chinese Āgama or, in Phase 2, a right-to-left Hebrew text, opens the same way, with script-appropriate rendering, while the UI stays LTR.
4. *(Future, RDR-21 and TRA-04)* The user selects a word and sees its lemma and morphology from a licensed dataset (J-23).

**Expected outcome:** The original-language text is accessible whatever the UI and content languages are.

**States and edge cases:**
- *Original-language text not available* for works without one.
- *Earliest attested language* labeling when the original is lost.
- *Not aligned* when alignment is missing.

### J-08 · Finding related passages
**Persona:** R · **Phase:** P1-late (M11–M12) · **Related:** CAI-06–10, CAI-13, CAI-15, RDR-10, RDR-11, INT-04, INT-06

**Goal:** Discover passages related to the selected one, within and across works, traditions and languages.

**Steps:**
1. The user selects a passage. The *Similar passages* section lists stored results, filterable by scope: same work, other works, other traditions.
2. Each item shows work, reference, tradition and language, together with an *AI-generated* label and the basis of the relationship (embedding similarity, or a classified relationship type).
3. The *AI analysis* section explains a classified relationship, cites both passages, and notes limitations such as "compared via translations". Provenance (model, date, configuration) is available on request.
4. The user opens a related passage in its own work.

**Expected outcome:** Related passages are useful leads that are never mistaken for established facts.

**States and edge cases:**
- *Not yet analyzed*.
- AI runtime unavailable: stored results still display, but new analysis cannot be requested.
- *Possible historical influence* is always phrased as a possibility.
- Explanation not available in the UI language: it is shown in its available language with a marker, or localized on demand and cached. AI-localized text is labeled as such (D-049, CAI-18). On-demand localization is not available on a public server without an AI runtime; the mechanism is reconciled in OQ-31 (D-101).

### J-09 · Researching differences between traditions
**Persona:** R, S · **Phase:** P3; partly possible in P1-late · **Related:** CAI-06, CAI-08, SRCH-16, RA-01–05

**Goal:** Compare how traditions treat a theme, for example the Buddhist teaching of non-self alongside Christian self-denial.

**Steps (P1-late):**
1. The user opens a relevant Buddhist passage.
2. The user filters similar passages to *other traditions*.
3. The user reviews the AI-labeled candidates and their explanations.

**Steps (P3):**
1. The user explores the concept *self / non-self* and sees classified passages per tradition.
2. The user asks the assistant a comparative question (J-10).

**Expected outcome:** Similarities and differences are surfaced with evidence. Interpretive claims are attributed. AI synthesis is labeled.

**States and edge cases:**
- Sparse cross-tradition coverage is stated explicitly.
- Cross-language comparisons of originals show their limits (CAI-09).

### J-10 · Asking AI research questions
**Persona:** R, G · **Phase:** P3 (M17) · **Related:** RA-01–09, INT-05

**Goal:** Get an evidence-based answer to a research question, for example "How did the concept of bodily resurrection develop in Judaism and Christianity?".

**Steps:**
1. The user asks the question in Ukrainian. The answer is in Ukrainian by default, because that is the UI language.
2. The answer is structured as statements, each tagged *primary source*, *traditional interpretation*, *academic interpretation*, *AI analysis* or *uncertain hypothesis*.
3. Citations open the exact passages in the reader. Evidence passages are shown in their actual languages and versions.
4. The answer states where the corpus offers insufficient evidence.

**Expected outcome:** An answer the user can trust because every claim can be checked.

**States and edge cases:**
- Unverifiable citations are removed or flagged (RA-05).
- If the user explicitly requests another answer language, it is honored (RA-06).
- AI-rendered translations of passages are labeled (RA-08).

### J-11 · Switching the UI language
**Persona:** All · **Phase:** MVP (already in the M05 prototype) · **Related:** L10N-02, L10N-04, L10N-05, L10N-09, L10N-10, CLP-03, CLP-06

**Goal:** Use the interface in another language without losing work.

**Steps:**
1. The UI is in English. The user is in the reader and has manually selected a Russian translation.
2. The user opens the language selector in the app bar. It shows English, Українська and Русский in native forms, with the current language marked.
3. The user chooses *Українська*. All UI text switches to Ukrainian: navigation, labels, states, timeline era labels, number formatting.
4. The route and the selected passage are kept. If the hosting model reloads the app, the URL restores the context.
5. The religious text does not change. The manually selected Russian translation stays active.
6. The user refreshes the page and the UI is still in Ukrainian.

**Expected outcome:** The language changes instantly (or after a quick reload) and nothing else changes.

**States and edge cases:** Localized metadata that is missing in Ukrainian, such as a work description, falls back to another language with a visible language marker (L10N-09).

### J-12 · Configuring a preferred content language
**Persona:** R, G · **Phase:** MVP · **Related:** CLP-01–04, CLP-10, CLP-11, SRCH-07

**Goal:** Read texts in Russian by default while keeping the English interface.

**Steps:**
1. The user opens Settings. It shows *Interface language: English* and *Preferred language of texts: Same as interface language (English)*, with helper text explaining the difference.
2. The user chooses *Русский* explicitly.
3. The user opens a work. The Russian translation opens by default if one exists. Otherwise the fallback applies, with a notice (J-14).
4. Search results now rank Russian results first. Other languages are not excluded.
5. Later, the user switches the UI to Ukrainian. Texts stay in Russian (D-040).
6. The user resets the setting to *Same as interface language*.

**Expected outcome:** The two settings are clearly independent, and the user's explicit intent is respected.

**States and edge cases:** Which languages the list offers is open (OQ-18). Recommended default: languages present in the corpus, with the UI languages listed first.

### J-13 · Reading a translation in a language different from the UI
**Persona:** R, S · **Phase:** MVP · **Related:** CLP-05–07, RDR-07, L10N-11

**Goal:** Read an English translation while the UI is in Ukrainian.

**Steps:**
1. The UI language and the preferred content language are both Ukrainian.
2. The user manually selects an English translation in the version selector. The selector lists every version, grouped by language.
3. The text appears in English with `lang="en"`. The header labels are in Ukrainian and state that the text language is English.
4. The selection persists across pages, refreshes and UI language changes within this reading context.
5. When the user opens another work, the default selection policy applies again.

**Expected outcome:** Mixing languages is natural and always clearly labeled.

### J-14 · Opening a work without a translation in the preferred language
**Persona:** G · **Phase:** MVP · **Related:** CLP-04, CLP-05, D-039

**Goal:** Understand what is shown when the preferred language is unavailable.

**Steps:**
1. The preferred content language is Ukrainian. *Hypothetical:* the Dhammapada has no Ukrainian translation in the corpus.
2. The user opens the work, and the English translation is selected (fallback step 2).
3. A fallback notice appears, for example: "No Ukrainian translation is available. Showing: English — ⟨translation title⟩." It includes a link to the version selector.
4. If no English version existed either, the deterministic fallback would select the work's designated primary version (for example the Pali edition), and the notice would say so.
5. The user can pick any other available version.

**Expected outcome:** The user is never misled about the language of the text.

**States and edge cases:**
- The notice can be dismissed for the session, but the language label in the header always stays.
- The works list already showed the available languages beforehand (LIB-15).

### J-15 · First visit and browser language detection
**Persona:** G · **Phase:** MVP · **Related:** L10N-06, CLP-02, UX-03

**Goal:** See the site in a sensible language and theme without configuring anything.

**Steps:**
1. A new visitor's browser prefers `uk-UA`, then `en-US`. The UI opens in Ukrainian, and the preferred content language follows it.
2. The theme follows the OS light or dark preference (recommended) until the user chooses one.
3. Once the user picks a language or theme explicitly, the choice is stored locally.

**Expected outcome:** A sensible first impression, without prompts.

**States and edge cases:**
- A browser preferring `de` gets English.
- A browser preferring a locale that is not supported gets English. No supported language is inferred from it (L10N-06).
- **[Recommended]** An automatically detected language is not stored as an explicit choice.

### J-16 · Following a direct link to a passage
**Persona:** All · **Phase:** MVP · **Related:** RDR-05, RDR-02, CLP-04

**Goal:** Open a shared reference directly.

**Steps:**
1. The user opens a passage link.
2. If the link names a specific version, the reader opens that version (treated as a manual selection), loads the page containing the passage, then selects and scrolls to it.
3. If the link is version-independent (a work locus), the default selection policy applies, with a fallback notice if needed.

**Expected outcome:** Links are precise and durable across re-imports (LIB-07).

**States and edge cases:**
- If the version is unavailable or restricted, the reader explains this and falls back.
- An invalid reference shows a not-found state with a link to the work.

### J-17 · Checking provenance and license of a text
**Persona:** S · **Phase:** MVP · **Related:** INT-02, INT-06, LIB-13, RDR-16

**Goal:** Verify where a text came from and how it may be used.

**Steps:**
1. In the reader, the user opens *About this text*. It shows the source repository, upstream version or revision, import date, license with a link, required attribution, translator or editor, translation basis and rights evaluation outcome.
2. For an AI result, the user opens *How was this generated?*. It shows the model, version, configuration, date and the input passages and versions.

**Expected outcome:** Every displayed item can be traced to its origin.

### J-18 · Adjusting theme and reading comfort
**Persona:** All · **Phase:** MVP · **Related:** UX-03, RDR-13, RDR-14

**Steps:**
1. The user switches to the dark theme from the app bar. It applies immediately and persists.
2. In the reader, the user increases the reading font size. The setting persists locally.

**Expected outcome:** Comfortable long reading sessions in either theme, with no flash of the wrong theme on load.

### J-19 · Importing a new source
**Persona:** C · **Phase:** Phase 1 (M08) · **Related:** IMP-01–10, SEC-01, SEC-05, LIB-13

**Goal:** Add a new, legally usable text version to the library.

**Steps:**
1. Using the local-only admin surface or CLI, the curator registers the source: repository, URL, license evidence and rights evaluation.
2. The curator starts an import job and watches its progress.
3. The curator reviews the validation report (counts, warnings, errors).
4. The text version is published only when the rights evaluation permits it and no blocking errors remain.
5. The new version appears in availability summaries and in the version selector. From M11, embedding and analysis jobs are queued for it.

**Expected outcome:** Every new text arrives with full provenance, validation and rights records.

**States and edge cases:**
- A source without a rights evaluation is refused.
- If the application restarts mid-import, the job is recovered, or fails cleanly and can be retried.
- An identical re-import creates no duplicates and keeps identifiers unchanged (IMP-06).

### J-20 · Signing in and syncing preferences
**Persona:** R · **Phase:** P2 (M14) · **Related:** SEC-07, USR-01, USR-02, L10N-13

**Steps:**
1. The user signs in and is offered the option to sync the current local preferences (UI language, content language, theme) to the account.
2. On another device, after signing in, the synced preferences apply.

**Expected outcome:** Preferences follow the user across devices. Anonymous local use keeps working.

### J-21 · Tracing a passage across manuscript witnesses
**Persona:** S, R · **Phase:** MVP (data from M08, UI from M09) · **Related:** TXH-01–TXH-05, RDR-23, RDR-24, LIB-11, INT-09

**Goal:** See how a passage is attested in the surviving witnesses. An example is the ending of the Gospel of Mark, whose attestation differs between major manuscripts.

**Steps:**
1. In the Gospel of Mark, the user selects a passage near the end of the Gospel.
2. The *Witnesses* section lists each relevant witness with its siglum, dating hypothesis and attestation status: *present in surviving text*, *absent where corresponding text survives*, *physically missing or damaged*, *outside manuscript coverage* or *insufficient evidence*. The statuses come from the imported transcriptions and sourced apparatus data.
3. The user opens one witness transcription. Lacunae and uncertain letters are visibly marked, and nothing is filled in silently.
4. The user follows an external archive link to check a reading at the holding institution's site. The link opens outside the app; there is no in-app image viewer (D-066).

**Expected outcome:** The user sees the evidence witness by witness and draws their own conclusions. The app never says the passage was "added" or "removed", and never treats the oldest witness as the original (TXH-03).

**States and edge cases:**
- No witness data shows an explicit state.
- Witnesses that do not cover the passage appear only on request, as *outside manuscript coverage*.
- Scholarly views on the passage's history appear only as attributed scholarly hypotheses.

### J-22 · Exploring Pali–Āgama parallels
**Persona:** R, S · **Phase:** MVP (data from M08, UI from M09) · **Related:** LIB-17, RDR-25, RDR-08, CLP-08, LIB-20

**Goal:** Compare a foundational Pali discourse with its parallels from other early Buddhist transmissions.

**Steps:**
1. The user opens a foundational Pali discourse, for example one on non-self, in an available translation.
2. The *Parallels* section lists the source-attested parallels: a Chinese Āgama sūtra and, where available, a Sanskrit or Gāndhārī witness. Each shows its language, collection and the source that attests the parallel.
3. The user opens the Chinese parallel. It appears in Classical Chinese with a language label. If a translation exists in another language, it is offered. If none exists, a clear *no translation available* state is shown.
4. Where alignment exists, the user compares the two discourses section by section.

**Expected outcome:** Parallels are evidence from scholarship, clearly separated from AI-found similarities (RDR-10). They carry no AI label.

**States and edge cases:** No parallels recorded; a parallel without any translation; missing alignment.

### J-23 · Comparing how translations render an original-language word
**Persona:** S · **Phase:** Future (planned; timing in OQ-37) · **Related:** TRA-02–TRA-04, LIB-16, CAI-16, RDR-21

**Steps:**
1. In the Greek text of a Gospel passage, the user selects a word.
2. The panel shows, each labeled by kind:
   - dictionary senses, from a licensed lexicon;
   - the grammatical analysis, from a licensed morphological dataset;
   - how each available published translation renders the word, through word-level alignment;
   - an optional AI explanation.
3. No translation is scored as "accurate" or "inaccurate" (TRA-02).

**Expected outcome:** The user sees the word's range of meaning and the choices translators made, and judges for themselves.

### J-24 · Viewing the attestation timeline of a passage
**Persona:** S, R · **Phase:** Future, not in the MVP (TL-10, D-065) · **Related:** TL-10, TXH-02, TXH-03

**Steps:**
1. The user selects a passage or a textual variant and opens its *Attestation timeline*.
2. The timeline shows the dated witnesses, editions and translations that bear on it. Each has its attestation status and dating hypothesis, shown as ranges where uncertain.
3. Gaps stay gaps. The timeline never marks a date of insertion or deletion. A cited scholarly hypothesis about such a date is shown only as an attributed hypothesis.

**Expected outcome:** The chronology of the evidence, without invented events.

## 4. Using journeys for verification

- From M09 on, **MVP journeys J-01–J-03, J-05–J-07, J-11–J-18, J-21 and J-22** serve as manual smoke-check scripts for UI milestones. J-11 to J-14 together cover the ten localization acceptance criteria (L10N-14).
- J-04 joins at M10, J-08 at M11–M12, and J-19 at M08 (operator flow).
- In Phase 2 (M15), these journeys become the first automated UI test scenarios (INF-13).
