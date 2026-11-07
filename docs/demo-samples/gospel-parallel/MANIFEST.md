# Demonstration proposal: one source-attested Gospel parallel (feeding of the five thousand)

**Status:** a data and source specification from run 20261027-001, task 024 (2026-10-30), **accepted as preparation**. Review read the report and the manifest's UI mapping and checked Robertson's Gutenberg HTML: section 72 explicitly groups Mark 6:30-44 and John 6:1-13, and section 73 starts John at 6:14. The one-pair scope and the reference-only approach match the owner's clarification; no further source survey is needed. The demonstration built from it in task 025 is accepted as one isolated populated Parallels demonstration, not full Acceptance 6b or M05 (§7).
- **What task 024 delivered:** this specification only, for the isolated, labelled Parallels demonstration (M05_PROGRESS §6.2, 6e).
- **What task 024 did not do:**
  - No UI, page, provider, data file, CSS, font or Docker change was made.
  - Nothing was imported.
  - The local Synodal John is unchanged.
- **Status of its contents:**
  - The choices marked **[R]** are recommendations under delegated scope, not owner decisions.
  - This is not an import authorization (D-097), and the pair is not a corpus relationship (LIB-17).

**Scope, as set by the owner** (relayed in the task 023 and 024 prompts):
- ONE familiar, standard Gospel parallel, the feeding of the five thousand.
- John is the anchor, and ONE other Gospel passage is the counterpart.
- Verified references, with one cited synopsis.
- No search for further parallels, no literature survey and no bespoke research.

One suitable source was found and checked, and the search stopped there.

## 1. The pair

| Role | Reference | In this library | Navigation [R] |
|---|---|---|---|
| **Anchor** | **John 6:1–13** | Yes. Synodal John (`synodal-john`), passages `John.6.1` to `John.6.13` of chapter 6 (71 passages) | **Real, local.** `/read/synodal-john/6?passage=John.6.1` opens the reader at the range's first passage. Checked live (§6). |
| **Counterpart** | **Mark 6:30–44** | No. The API serves one text version, `synodal-john`, and holds no Mark | **External only.** Link to the cited section of the source. No reader link: there is no Mark to open. |

**Why Mark [R]:** it is the first passage the source lists in its section, other than John. That is an ordering rule, not a ranking: no priority, dependency or preference is implied.
- The same section also lists Matthew 14:13–21 and Luke 9:10–17.
- They are left out on purpose, because the owner asked for one counterpart.

**Relationship wording [R]:** *accounts of the same episode*, as grouped by the cited source. The demonstration states nothing else about the two passages:
- no textual dependency or priority;
- no historical conclusion;
- no similarity score;
- no AI-proposed link.

**The anchor ends at John 6:13, not 6:15.** These are the source's bounds: it places John 6:14–15 in its next section, §73 (§2).

**What §72 covers.** The section's heading covers the Twelve's return, the retirement beyond the lake and the feeding. Mark 6:30–31, the Twelve's return, is therefore inside the source's section. Other synopses may divide the passages differently. This proposal uses only the bounds of the cited source.

## 2. Source and observed support

**The work.** A. T. Robertson, *A Harmony of the Gospels for Students of the Life of Christ, Based on the Broadus Harmony in the Revised Version*. The title page reads: Harper & Brothers, New York and London; copyright 1922 by Harper & Brothers.

**The locator: section 72.** The digital edition has no printed page numbers, so the section is the exact locator. It is the work's own numbering.
- **Heading** (verbatim, capitals as in the source): "§ 72. THE FIRST RETIREMENT. THE TWELVE RETURN, AND JESUS RETIRES WITH THEM BEYOND THE LAKE TO REST. FEEDING OF THE FIVE THOUSAND".
- **Reference line in the table of contents** (verbatim): "Mark 6:30-44; Matt. 14:13-21; Luke 9:10-17; John 6:1-13."

**Accessed through Project Gutenberg**, eBook #36264, retrieved 2026-10-30:
- **Landing page:** https://www.gutenberg.org/ebooks/36264
  - It names A. T. Robertson (1863–1934) and John Albert Broadus (1827–1895) as authors.
  - Release date May 29, 2011; last update Jan 7, 2021.
  - Copyright: "Public domain in the USA."
- **Section:** https://www.gutenberg.org/cache/epub/36264/pg36264-images.html#section72
  - The retrieved file is 1,461,176 bytes, SHA-256 `deb37c00705ad0139c2569249c86bbf0a76f0e7927cf3c6eafcf476afdcfedd9`.
  - The server's `Last-Modified` is 15 Oct 2026. Gutenberg may regenerate its files, so the hash identifies this retrieval only.

**Observed support** (read from the retrieved HTML by a read-only script, §6):
- **Explicit pairing:** the body of §72 is one table whose four columns are headed "Mark 6:30-44", "Matt. 14:13-21", "Luke 9:10-17" and "John 6:1-13". The source prints the accounts side by side as one section.
- **The two columns used here:**
  - the Mark column prints verse numbers 30 to 44 without a gap;
  - the John column prints 1 to 13 without a gap.
- **The John bound:** the next section, §73, is headed with "Mark 6:45-46; Matt. 14:22-23; John 6:14-15", and its John column starts at verse 14. So the source ends the episode at John 6:13.
- **The source's text** is the English Revised Version, as its title says.

**Versification against the local John.** The local John is the Russian Synodal translation; the source prints the Revised Version. The two were read side by side at the range's edges:
- **6:1, the range's first verse:** in both, Jesus crosses to the other side of the Sea of Galilee (Tiberias).
- **6:13, its last verse:** in both, twelve baskets are filled with the fragments of the five barley loaves.
- **6:14, the next section's first verse:** in both, the people respond to the sign.

The verse numbers fall in the same places at these points, so `John.6.1`–`John.6.13` of the local version is the source's John 6:1–13. Mark's versification cannot be checked here, because the library holds no Mark.

## 3. Rights and attribution

- **Copied into this proposal:** only the references, the section number and the section's heading and reference line, quoted as a citation.
  - No Gospel text, translation, commentary or other content of the book is copied.
  - Nothing from the eBook is stored in the repository or served by the app. The retrieved HTML stays in the local evidence folder (§6).
- **Rights statements,** recorded as stated, not as independent legal conclusions (no legal research was made or wanted):
  - Project Gutenberg's statement: "Public domain in the USA."
  - The book's own copyright notice: 1922, Harper & Brothers.
- **Attribution the demonstration should show:** the author, the short title, the publisher, the year and "§72", with a link to the section in Project Gutenberg's edition as the place it was read.
- **Copying the eBook:** the demonstration would show a citation, not copy the eBook or any of its text. Any later wish to copy text from it (§5) would be reviewed separately.

## 4. Minimal demonstration data [R]

One static record, held by the demonstration's own provider like the other demonstrations (§2.12 of M05_PROGRESS). It is never served by the catalogue API.
- **Flag:** `demonstration: true`.
- **Episode:** a localized label, "Feeding of the five thousand" (uk "Нагодування п’яти тисяч", ru "Насыщение пяти тысяч"), shown as the demonstration's title. These translations are [R] terminology items.
- **Relationship:** `same-episode`, labelled "Accounts of the same episode, as grouped by the cited source".
- **Anchor:**
  - work: the catalogue's Gospel of John;
  - reference: book John, chapter 6, verses 1–13;
  - local version: `synodal-john`;
  - local passage keys: first `John.6.1`, last `John.6.13`.
- **Counterpart:**
  - work: Gospel of Mark;
  - reference: book Mark, chapter 6, verses 30–44;
  - `inLibrary: false`;
  - no local version and no local key.
- **Tradition:** the catalogue's tradition of John, Christianity, for both passages.
- **Source:**
  - author, title, publisher, year 1922;
  - section `72`;
  - the heading and the reference line, both verbatim;
  - the section URL;
  - "accessed through Project Gutenberg eBook #36264", retrieved 2026-10-30.

No text excerpt is needed:
- **§12.8 does not ask for one.** Its items show work, reference, language, tradition and source, unlike the snippets of *Similar passages* (§12.4).
- **The anchor's own text is already in the library.** If a later layout wants the anchor's text, it can be read through the existing reader API from the unchanged Synodal John. Nothing is copied.
- **The counterpart gets no text**, so no modern translation is introduced.

## 5. Proposed UI mapping [R]

Implemented in task 025, with the differences listed in §7.

**Placement.** A separate demonstration page reached from Settings, like the other demonstrations, labelled *Demonstration data*.
- It shows one *Parallels* section in the layout of UI_UX_GUIDELINES §12.8, for one selected passage range.
- It is a stand-alone copy of the section's layout, **not** the real reader's panel.
- The real reader keeps "Not available in this copy" in its Parallels section for every passage, John 6:1–13 included (checked live, §6). Demonstration relationships therefore never appear as corpus relationships.

**Selected passage:** "John 6:1–13 · Синодальный перевод (ru)", with *Open in the reader*. That is a real local link to `/read/synodal-john/6?passage=John.6.1`. The reader selects single passages, so the link opens the range at its first verse, and the label says so.

**The one parallel item** (RDR-25 acceptance 1):

| Field | Shown |
|---|---|
| Work | Gospel of Mark |
| Reference | Mark 6:30–44 |
| Language | "No version of this work in this library", plus a note that the source prints the passages in the English Revised Version |
| Tradition | Christianity |
| Relationship | "Account of the same episode", as text. No AI label, no similarity chip, no score (RDR-25 acceptance 2) |
| Source | "A. T. Robertson, *A Harmony of the Gospels* (1922), §72", with *View in the source*: an external link to the section URL. It opens outside the app and is marked as external. The citation stays in English with `lang="en"` |

**Actions:**
- **No *Open parallel* for Mark.** There is nothing to open, and a reader link to an absent book would not work (UX-09, D-038). A short state says instead: "This work is not in this library."
- **No *Compare*.** Side-by-side parallel reading is post-MVP (A-07).

**Localization and accessibility.**
- Strings for en, uk and ru: the episode label, the relationship label, the not-in-library state, "Gospel of Mark" (uk "Євангеліє від Марка", ru "Евангелие от Марка") and the link labels. The new terms go on the terminology review list (L10N-15).
- The item is a list item, the external link's name says that it opens outside the app, and the demonstration label is visible at every width.

## 6. What this example covers, and what is still missing

**It would cover**, once implemented and reviewed:
- RDR-25 acceptance 1 for one demonstration item: work, reference, a truthful language state, tradition and the attesting source;
- acceptance 2: no AI label;
- the visual distinction of §12.8;
- the difference between real local navigation (John) and external navigation (the source).

**Still missing:**
- **Real relationships:** imported, source-attested relationships (LIB-17), a later milestone. This record is demonstration data only.
- **Content not included on purpose:**
  - more than one parallel item, and the list's ordering;
  - the other accounts that §72 lists (Matthew, Luke);
  - any other pair;
  - Pali–Āgama parallels.
- **Interactions:**
  - *Open parallel* to a counterpart that is in the library: no second Gospel is in the library;
  - *Compare* and parallel reading (A-07);
  - selecting a passage range in the reader;
  - a populated Parallels section inside the real reader, which would mix demonstration data with corpus relationships.
- **Unchecked:** Mark's versification in any edition other than the one the source prints.
- **Other work:** RDR-25 acceptance 3 (AI candidates only under *Similar passages*, M11), witnesses and the timeline. These are outside this task.

**Evidence:** `data/verification/20261027-001/task-024/` (local, not committed):
- the retrieved landing page and HTML, with the fetch log (User-Agent `source-check/1.0` only);
- `checks/section72-columns.json`: the headings and the verse numbers of every column;
- `checks/john-bounds.json`: the source's John 6:1, 6:13 and 6:14 beside the local verses;
- `checks/anchor-links.txt` and screenshots: the live reader links for `John.6.1` and `John.6.13`, with a control.

## 7. Implementation (task 025, accepted)

Task 025 built the demonstration from this specification: `/demo/gospel-parallel`, reached only from *Settings › Demonstrations* and labelled *Demonstration data* ([M05_PROGRESS §2.24](../../M05_PROGRESS.md#224-parallels-demonstration-one-source-attested-gospel-parallel-run-20261027-001-task-025)).
- **The record:** `GospelParallelDemoProvider` holds §4's record as static data. It has no file and calls no API, and the page made no request at all in the browser check.
- **Shown as specified in §5:**
  - one Parallels item for the selected John 6:1–13: work, reference, tradition, the language state and the relationship text;
  - the citation, with an external link to §72;
  - the anchor's real reader link at `John.6.1`, with the first-verse note;
  - for Mark, a statement in place of any action.
  - The real reader's Parallels section is unchanged.
- **Not copied:** no Gospel text, translation, commentary or excerpt; nothing was imported.

**Differences from §4 and §5 [R]:**
- **Selected passage:** it shows the work, reference, episode and tradition, but not the Synodal version's title or language. The page makes no API request, and catalogue metadata is not copied into interface strings; the reader shows the version once the link is followed.
- **Citation:** as the task 025 prompt asked, it gives the author, full title, publisher, year and section, without §2's long heading or reference line.
- **Ukrainian apostrophe:** the Ukrainian strings use the typographic apostrophe (U+2019), as the app's other Ukrainian resources do: "Нагодування п’яти тисяч".
- **Settings intro:** it now says each demonstration uses authentic "material" (no longer "a sample"), because this one uses verified references, not a source sample.
- **"This copy", not "this library":** the states follow the reader's existing wording ("This local copy holds no data on parallels…"):
  - the language: "No version of this work is in this copy, so no language of a local text can be shown.";
  - the Mark state: "This work is not in this copy, so it cannot be opened here."
- **Labels:**
  - The title is "A parallel attested by a cited source". The episode, "The feeding of the five thousand", is a row of the selected passage.
  - The references are localized ("Chapter 6, verses 30–44") under the work's name.
  - The relationship is one sentence: "An account of the same episode: the cited source groups the two passages as one episode. Nothing else about them is stated."
  - The anchor link reads "Read from chapter 6, verse 1".
  - The source link reads "§ 72 on gutenberg.org (external site, opens in a new tab)", with an icon.
- **No flags in the record:** `demonstration: true` and `inLibrary: false` are not fields.
  - The record is demonstration data because only the isolated provider holds it.
  - The parallel's type has no version or passage key, so it cannot offer a reader link.

**Checked:** 55 of 55 real-browser checks, in en, uk and ru, light and dark, at 360, 768, 1280 and 1920 px. They cover the keyboard journey to the reader, the external link's destination, separation from the real data, and regressions. Evidence: `data/verification/20261027-001/task-025/` (local, not committed).
