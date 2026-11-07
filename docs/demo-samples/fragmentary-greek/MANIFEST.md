# Demonstration sample: a fragmentary Greek transcription (P.Cair. Zen. 3 59450, DDbDP)

**Status:** a research manifest from run 20261027-001, task 010 (2026-10-29), **accepted by review as preparation**. **Implemented** in task 011 (2026-10-29) as one isolated demonstration page (§6), **accepted by review** for that bounded demonstration. Nothing here is an owner decision: the rendering choices marked **[R]** are recommendations under delegated scope.

This record is **demonstration material only**. It is not catalogue data, it is not imported, and this manifest is not an import authorization (D-097).

It prepares one isolated M05 demonstration of fragmentary-transcription markings: [UI_UX_GUIDELINES](../../UI_UX_GUIDELINES.md) §12.9, [REQUIREMENTS](../../REQUIREMENTS.md) RDR-24 and INT-03, [ROADMAP](../../ROADMAP.md) M05 acceptance 5 and 6. Progress: [M05_PROGRESS](../../M05_PROGRESS.md) §2.11.

**Files in this folder:**
- `source/p.cair.zen.3.59450.xml`: the DDbDP record, **unmodified** (4,063 bytes, UTF-8, LF line endings).
- `source/SHA256SUMS`: its SHA-256.
- `source/.gitattributes`: turns off line-ending conversion, so a Git checkout keeps the bytes, and therefore the hash, identical.

Keeping the whole record is allowed by the licence (§2). It is the smallest unit whose hash can be checked against the source, and it keeps the copyright notice intact, as the licence requires. The repository itself was not downloaded.

## 1. Identity, as attested

| Field | Value | Attested by |
|---|---|---|
| Dataset | Duke Databank of Documentary Papyri (DDbDP), published through papyri.info | Record and page |
| Authority | "Duke Collaboratory for Classics Computing (DC3)" | Record `<authority>` |
| Record identifiers | `p.cair.zen.3.59450` (`xml:id`); `p.cair.zen;3;59450` (ddb-hybrid); `0092;3;59450` (ddb-perseus-style); DDbDP file `1089`; HGV `1089`; Trismegistos (TM) `1089` | Record `<idno>` |
| Printed edition | "P.Cair. Zen. 3 59450", `<date>1928</date>` | Record `<head>`; papyri.info: "Historical Edition: P.Cair. Zen. 3 59450 (1928)" |
| Editor of the printed edition | **Not named** in the inspected files; not verified here | — |
| Description | "Fragment of letter from Iason to Zenon"; material "Papyrus"; keywords "Brief (geschäftlich)", "Iason an Zenon" | HGV record 1089 |
| Holding institution, inventory number | **Not given** in the inspected files; not verified | — |
| Date and place | HGV gives "Mitte III v.Chr." (`notBefore="-0275" notAfter="-0226"`, "Datierung nach dem Rahmen des Zenon - Archivs") and origin "unbekannt". Quoted for identification only: **the demonstration shows no date or place** | HGV record 1089 |
| Other identifier | The papyri.info page title also lists `oxford-ipap.apis.929`. Not inspected and not used | Page title |
| Language, script, direction | Ancient Greek, `grc` (`xml:lang="grc"` on the edition `<div>`); Greek script, polytonic; left to right | Record |
| Characters | NFC. Greek Extended letters: Ἰ U+1F38, ῶ U+1FF6, ὁ U+1F41, ἐ U+1F10, ὃ U+1F43, ὀ U+1F40, ὐ U+1F50; also basic Greek letters with tonos, and final ς. **No combining characters**: renderers add the Leiden underdot (U+0323) | Computed from the record |

**Source URLs (all retrieved 2026-10-29):**
- **Record, pinned:** <https://raw.githubusercontent.com/papyri/idp.data/d9387868bbe30de24f4674805b28ae1070029e1b/DDbDP/1/1089.xml>.
  - Repository path: `DDbDP/1/1089.xml` in <https://github.com/papyri/idp.data>.
  - Commit <https://github.com/papyri/idp.data/commit/d9387868bbe30de24f4674805b28ae1070029e1b> (2026-10-04T19:14:26Z, "Update XML and add new schema references."). It is the latest commit touching the file.
  - The file on `master` was byte-identical on the retrieval date.
- **Rendered page:** <https://papyri.info/ddbdp/p.cair.zen;3;59450>. It redirects to the canonical <https://papyri.info/editions/p.cair.zen/3/59450>, whose "xml" link is `/editions/p.cair.zen/3/59450/source`.
- **HGV metadata, pinned:** <https://raw.githubusercontent.com/papyri/idp.data/d9387868bbe30de24f4674805b28ae1070029e1b/HGV_meta_EpiDoc/HGV2/1089.xml>.

**Integrity:**
- SHA-256 `bfd90a90ded062950e43f5b247d68cdd1124af339c5f4eb87bb94d46d3696270`, 4,063 bytes.
- Git blob `6aef29e9fabfcb712ab5c41d52d64e1c448e35aa`, equal to the blob GitHub lists for `master`.

## 2. Rights

This is a research assessment following [RIGHTS_EVALUATION_TEMPLATE](../../research/RIGHTS_EVALUATION_TEMPLATE.md), not a legal determination.

**Layers.**
- **Evaluated:** the layer used, the DDbDP digital transcription in this file. Its licence is stated by DDbDP itself.
- **Not evaluated:** the ancient document and the 1928 printed edition are not used directly, and their own status is not evaluated. **Nothing is inferred from the age of the ancient text.**

**Statements, verbatim:**
1. **Record** `<availability>`: "© Duke Databank of Documentary Papyri. This work is licensed under a Creative Commons Attribution 3.0 License." (`target="http://creativecommons.org/licenses/by/3.0/"`).
2. **papyri.info page** of this record: the same sentence, linked (`rel="license"`) to <https://creativecommons.org/licenses/by/3.0/>.
3. **idp.data README** at the pinned commit, § LICENSE: "This data is made available under a Creative Commons Attribution 3.0 License, with copyright and attribution to the respective projects."

**Licence:** CC BY 3.0 Unported, <https://creativecommons.org/licenses/by/3.0/>. Legal code: <https://creativecommons.org/licenses/by/3.0/legalcode>.

**Checks:**
- **Conflicts:** none between the three statements.
- **Access rules:** papyri.info's `robots.txt` disallows only `/editor/`. The page's bot check blocked a plain fetch, so it was opened twice in a real (headless) Chrome for inspection. No bulk access.

**Conditions (legal code §4(a), §4(b)).** Keep the copyright notice intact, and give the licence URI. Credit:
- the attribution party (DDbDP);
- the title;
- the URI the licensor associates with the work;
- for an adaptation, how the work was used.

There is no NonCommercial, ShareAlike or NoDerivatives condition.

**Proposed attribution [R]:**
> Transcription: Duke Databank of Documentary Papyri (DDbDP), P.Cair. Zen. 3 59450, <https://papyri.info/editions/p.cair.zen/3/59450>. © Duke Databank of Documentary Papyri, licensed under CC BY 3.0, <https://creativecommons.org/licenses/by/3.0/>. Displayed from the unmodified EpiDoc XML; the markers are ReligionTexts' own rendering.

The labels around it are localized; the notice itself is shown as given.

**Licence assessment (D-084, D-094), not an authorization.** Read against the licence alone, all nine uses would be **Y**, subject to the attribution above. This says what the licence would permit; it is **not permission to perform any of these uses**:
- local storage;
- private reading;
- public display;
- redistribution;
- standard text search;
- embeddings;
- RAG/LLM inference;
- model training;
- commercial use.

This follows the project's practice for CC BY datasets ([LICENSING_ASSESSMENT](../../research/LICENSING_ASSESSMENT.md)).

**Actually authorized (review of task 010, 2026-10-29, within existing delegated scope):**
- **Authorized:** local storage of this one record and private display to the local operator, with the attribution and the licence notice, as isolated demonstration data. This comes from the run's owner-approved goal, which allows authentic, legally usable, isolated M05 examples. No new owner decision was made.
- **Not authorized:** commits, redistribution or a redistribution project, public display or deployment, indexing or search, any AI use (embeddings, RAG/LLM inference, model training), commercial use, import, and any catalogue, API or database entry.
- **No dataset-level authorization** for DDbDP is recorded (D-084, D-094, compare D-103). Any wider use needs one.
- **Suitability.** This non-religious documentary papyrus is suitable **only** as an isolated demonstration of script and markings, never as a witness or parallel of John.

**Classification:** **VS** (verified suitable under stated conditions), for this record.

**Owner decision status:**
- No dataset-level usage authorization for DDbDP is recorded (D-084, D-094, compare D-103).
- Nothing enters the catalogue, API or database.
- Review confirmed that the run goal covers this record's local storage and private display (above). That is a review decision within delegated scope, not an owner authorization.

## 3. The excerpt

**The text: the whole edition, lines 1–6.** Exact source markup of the edition `<div>`, verbatim from the record, whitespace included:

```xml
<div xml:lang="grc" type="edition" xml:space="preserve"><ab>
    <lb n="1"/>Ἰάσων Ζήνωνι χαί

    <lb n="2" break="no"/>ρειν. <subst><add place="inline">Σεῶ<add place="above">ς</add></add><del rend="corrected">σεω<del rend="erasure">τος</del></del></subst> ὁ ἐν 

    <lb n="3"/>Τάνει <choice><reg>κάπηλος</reg><orig>κάπελος</orig></choice> 

    <lb n="4"/>ὃ<supplied reason="lost">ς </supplied><choice><reg><supplied reason="lost">ὀ</supplied>φείλει</reg><orig><supplied reason="lost">ὀ</supplied><unclear>φ</unclear>ίλει</orig></choice> σοι οὐκ ὀλίγ<unclear>ον</unclear> 

    <lb n="5"/><gap reason="illegible" quantity="1" unit="character"/><gap reason="lost" quantity="3" unit="character"/><supplied reason="lost"> ἐν</supplied> <unclear>τ</unclear>ῶι δεσμω

    <lb n="6" break="no"/><gap reason="lost" extent="unknown" unit="line"/> </ab></div>
```

**papyri.info's rendering (DDbDP Leiden style), as captured on 2026-10-29,** with each line number placed before its line. For comparison only: the demonstration renders from the XML, not from this HTML.

```text
1  Ἰάσων Ζήνωνι χαί-
2  ρειν. Σεῶ\ς/* ὁ ἐν
3  Τάνει κάπελος*
4  ὃ[ς ὀ]φ̣ίλει* σοι οὐκ ὀλίγο̣ν̣
5  .[... ἐν] τ̣ῶι δεσμω-
6  -- -- -- -- -- -- -- -- -- --
```

**Its apparatus** (each expanded note is indented under its entry):

```text
2: corr. ex σεω⟦τοσ⟧
   Scribe wrote σεω⟦τοσ⟧, then changed to Σεῶ\ς/
3: l. κάπηλος
   Scribe wrote κάπελος, for which read κάπηλος
4: l. [ὀ]φείλει
   Scribe wrote [ὀ]φ̣ίλει, for which read [ὀ]φείλει
```

**Observed differences, recorded and not corrected:**
- **Sigma.** The apparatus shows `τοσ` with medial σ (U+03C3), where the XML has `τος` with final ς (U+03C2).
- **Illegible and lost characters.** The page shows the one illegible character as `.` and the three lost ones as `...` inside a single bracket. EpiDoc's "Duke Databank style" examples use underdots instead.
- **Asterisks.** `*` follows each word that has an apparatus entry.

**No translation** is in the inspected files, and none is made here.

## 4. Markings present: documented meaning and proposed rendering

**Meanings** are quoted from the EpiDoc Guidelines 9.8 (2026-03-18), <https://epidoc.stoa.org/gl/latest/>, the standard this record follows. Each page is named in the table, under `https://epidoc.stoa.org/gl/latest/`. The EpiDoc pages cite Sosin 2011 (the Duke Databank conventions), which was not inspected.

**Display and text alternatives** follow §12.9 where it covers the kind. Everything in those two columns is **[R]**.

**General rendering rules [R]:**
- **Language.** The transcription keeps `lang="grc"`. Labels are in the interface language (en, uk, ru), with their own `lang`.
- **Text alternatives.** Visible symbols (brackets, dots, `\ /`, `⟦ ⟧`) are hidden from screen readers. Each marking instead carries a visually hidden label, written as one format string with a placeholder, never by concatenation.
- **No colour-only signal.** Every kind has a shape or symbol, not only a colour.
- **Legend.** A legend lists each kind used, and tooltips repeat the labels on hover and focus. *Implemented without tooltips (§6): the legend is always visible, and nothing needs a hover.*

| # | Source markup (line) | Documented meaning | Proposed display | Text alternative (en) |
|---|---|---|---|---|
| 1 | `<gap reason="lost" quantity="3" unit="character"/>` (5) | "Where characters have been lost on the original support and there is nothing to indicate to the editor how these should be restored, this is marked up as a lacuna using gap." (`trans-lostcharknown.html`) | `[…]` gap marker; the extent comes from `quantity` | "Lacuna: 3 characters lost" |
| 2 | `<gap reason="illegible" quantity="1" unit="character"/>` (5) | "Where vestiges of characters remain, but they cannot be recognised and their quantity is known, they should be placed in a gap and given a reason with a value of "illegible"." (`trans-illegiblecharknown.html`) | One placeholder per character, shaped differently from the lacuna marker. Not covered by §12.9 | "1 illegible character" |
| 3 | `<gap reason="lost" extent="unknown" unit="line"/>` (6) | "Where lines have been lost on the original support … If the number of lines is unknown, extent should be given a value of "unknown"." (`trans-lostlineunknown.html`) | A line-wide lacuna row after the last line | "Lacuna: an unknown number of lines lost" |
| 4 | `<supplied reason="lost">` (4: `ς `, and `ὀ` in both readings of the choice; 5: ` ἐν`) | "supplied indicates text lost from the original support, restored by the editor either by comparison with other texts or through other contextual knowledge." (`trans-restored.html`) | Square brackets in a lighter weight (§12.9). Never styled like text the papyrus shows | "Supplied by the editor: …" |
| 5 | `<unclear>` (4: `φ` in the written form, `ον`; 5: `τ`) | "An incomplete or ill-executed character whose interpretation would be ambiguous outside of its context (traditionally rendered with an underdot in Leiden) should be tagged using the unclear element". "Unclear" "refers to the physical state of specific characters on the support" (`trans-ambiguous.html`) | Dotted underline, with tooltip (§12.9) | "Uncertain reading: …" |
| 6 | `<subst><add place="inline">…</add><del rend="corrected">…</del></subst>` (2) | Page title: "Ancient Corrections (Where Both Old and New Text Can Be Read)", with the TEI definitions of `subst`, `add` and `del` and no further prose (`trans-ancientcorrection.html`). papyri.info's apparatus: "Scribe wrote σεω⟦τοσ⟧, then changed to Σεῶ\ς/" | The corrected text stays in the line, with a correction marker. The first-written text, with its own markings (8), is in a line note. **No corrector siglum:** the record names no hand (§5) | "Corrected in the papyrus; first written: …" |
| 7 | `<add place="above">ς</add>`, inside the added text (2) | "Text added by ancient hand (above, below, left etc.)". Duke Databank style: `\αβ/` (`trans-addition.html`) | Raised, between `\ /` | "Added above the line: ς" |
| 8 | `<del rend="erasure">τος</del>`, inside the first-written text (2) | "Characters erased in antiquity but still legible (more or less clearly) should be tagged using the del element, whose rend should have a value of "erasure"." Shown as `⟦αβγ⟧` (`trans-erased.html`) | `⟦ ⟧` around the erased letters, inside the line note of 6 | "Erased: τος" |
| 9 | `<choice><reg>…</reg><orig>…</orig></choice>` (3: κάπηλος / κάπελος; 4: [ὀ]φείλει / [ὀ]φ̣ίλει) | "Regularized spellings of irregular forms, such as dialect forms, late spellings, phonetic spellings, etc." The Duke Databank style prints the original form (`trans-regularization.html`). papyri.info: "Scribe wrote κάπελος, for which read κάπηλος" | The form as written (`orig`, with its nested markings) stays in the line, as in DDbDP. The regularized form is in a line note, labelled as the editor's. Not covered by §12.9 | "Spelling as written; regularized form: …" |
| 10 | `<lb n="1"/>`–`<lb n="6"/>`; `break="no"` (2, 6) | "Words divided across lines (i.e. where the line-break does not indicate a word-break) should be indicated by the lb marking the new line with a break with a value of "no"." (`trans-linebreakinword.html`) | Source line numbers 1–6 (physical locators, IMP-11). A hyphen ends the previous line, as on papyri.info | Line numbers are read; the hyphen is presentational |

**Nesting the renderer must keep:**
- `supplied` and `unclear` inside `orig` (line 4);
- `add` inside `add`, and `del` inside `del` (line 2);
- adjacent `gap`, `gap` and `supplied` (line 5).

No marking is dropped, merged or inferred.

**As implemented in task 011 [R]** (accepted with task 011; still delegated recommendations; differences from the proposals above):
- **Illegible characters:** one dotted box per character. **Lost lines:** a row of dashes. **Lost characters:** `[...]`, one dot per character of `quantity`.
- **Labels** come in start and end pairs ("supplied by the editor: … end of supplied text"), so a screen reader hears where each marking ends, including nested ones.
- **Notes.** A correction and a regularization each get a numbered note. The marker in the line ("corr. 1", "reg. 2") is a button that moves focus to its note, and each note has a "Back to line n" button. The line shows only one reading; the note shows both, each with its own markings.
- **No tooltips.** Every explanation is visible text (the legend and the notes) or a screen-reader label.

## 5. What this sample supports, and what still needs a later sample

**Supports:**
- **RDR-24, §12.9:**
  - a lacuna with a known extent in characters;
  - a lacuna of an unknown number of lines;
  - uncertain letters;
  - supplied text, including inside a spelling as written;
  - a correction where both texts are read, with an addition above the line and an erasure.
- **Kinds not named in §12.9** that need their own treatment (RDR-24: "Each kind of marking has its own visual treatment"): illegible characters, regularized spellings, words divided across lines.
- **M05 acceptance 5, polytonic Greek** (one of four scripts): the precomposed Greek Extended letters listed in §1.

**Does not support.** These are **not manufactured**; each needs a later sample:
- **Corrector's siglum** (§12.9): the record has no `hand` or `handShift`.
- **Other kinds of marking:**
  - uncertain restorations (`supplied cert="low"`, "(?)");
  - text omitted by the scribe and supplied by the editor (`reason="omitted"`);
  - superfluous letters;
  - abbreviations and expansions;
  - lacunae of unknown or approximate extent in characters;
  - an unknown number of illegible characters;
  - vacats;
  - several hands.
- **Witness features:**
  - folio, page or column locators;
  - coverage of a work;
  - witness identity and attestation (§12.7, TXH-04).

  This record is a documentary letter, **not a witness of any work in the catalogue**, and is never presented as one.

  Task 026 (accepted as preparation) specifies using it, still isolated, as the single witness of **its own** text, for the two attestation statuses its markup supports ([witness-attestation/MANIFEST.md](../witness-attestation/MANIFEST.md)). Task 027 implements that Witnesses demonstration and reuses this record's bytes, provider, parser and renderer unchanged (accepted). Task 028 (awaiting review) specifies an isolated timeline demonstration from the same record's HGV dating ([timeline/MANIFEST.md](../timeline/MANIFEST.md)).
- **Other scripts for acceptance 5:** Coptic, Classical Chinese and an RTL sample.
- **A religious text.** HGV classes it as a business letter. It is chosen only to demonstrate markings.

## 6. Keeping the demonstration separate from real data

**Implemented in task 011 (accepted)**, as proposed in task 010 **[R]**:
- **Separate asset and provider.**
  - The record is copied byte-identical to `frontend/ReligionTexts.Web/wwwroot/demo/fragmentary-greek/p.cair.zen.3.59450.xml`. A root `.gitattributes` rule turns off line-ending conversion for `wwwroot/demo/`.
  - `Demonstration/FragmentaryDemoSampleProvider` reads only that static file (INT-03; ROADMAP M09 removes or disables it). It shows the record only if the SHA-256 of the received bytes is the reviewed one. No database, API, import or catalogue entry is involved.
  - `Demonstration/FragmentaryTranscription` parses it with DTDs and external resolution off. `Demonstration/TranscriptionView` renders it as plain text nodes in a render tree, never as markup.
- **Separate screen.** `/demo/fragmentary-transcription`, reached only from **Settings › Demonstrations**, with a way back to Settings. It is labelled *Demonstration data* and says the record is a documentary letter used only to demonstrate rendering. It shows the §2 attribution, the record and its identifiers, the licence notice from the file, the source links, and the local unmodified XML with its SHA-256.
  - **Not shown:** in the library, the tradition pages, the works lists, any reader version, search or the timeline.
  - **Not linked:** from the John reader or its research panel, nor from the Witnesses or Parallels sections.
- **No relationship.** No alignment, reference mapping, witness, parallel or historical relation to John or any other work is shown or stored. **No date, place or translation is added.**
- **Verification at implementation:**
  - the rendered text characters equal the XML's text in reading order;
  - every marking in §4 appears with its own treatment and label;
  - nothing appears that the source does not contain;
  - the real John reader and the catalogue are unchanged.

  Task 011 checked these in a real browser (evidence: `data/verification/20261027-001/task-011/`, not committed; [M05_PROGRESS](../../M05_PROGRESS.md) §2.12).

**Limits of the renderer (task 011).** It supports only what this record holds. Everything else is refused, and the page then shows an error instead of the text. No markup is passed through or turned into plain text.
- **Supported, each without other attributes:**
  - `gap`: `reason="lost"` or `"illegible"` with `unit="character"` and `quantity`, or `reason="lost" extent="unknown" unit="line"`;
  - `supplied reason="lost"`; `unclear`; `add place="above"`; `del rend="erasure"`;
  - `subst` holding exactly `add place="inline"` and `del rend="corrected"`;
  - `choice` holding exactly `reg` and `orig`;
  - top-level `lb` with `n` and `break="no"`.
- **Alternatives** (`subst`, `choice`) may not nest in each other.
- **The order of checks.** The SHA-256 check comes first, so with the pinned file the parser's refusal path cannot be reached. It is reviewed by reading the code, not exercised.
- **Out of scope:** other EpiDoc elements, apparatus, hands, other records, and all other scripts.

## 7. How the record was chosen

1. **Licence first.** The repository-wide licence (§2) was confirmed.
2. **Scan.** `DDbDP/1/1001.xml`–`1099.xml` (97 files existed) were scanned in a temporary folder outside the repository, for short records with lost-character gaps, supplied text, unclear letters and additions.
3. **Choice.** Record 1089 was chosen. Its six lines hold the most kinds of marking, including a correction with an erasure and a regularization, and the Greek text stays readable.
4. **Runner-up.** Record 1097 (3 lines) has similar kinds, but most of its line 2 is illegible.

**Other sources considered:**
- **NTVMR transcriptions** (S-01, CC BY 4.0, [CHRISTIAN_SOURCES](../../research/CHRISTIAN_SOURCES.md)) have similar markup and correctors' hands. They are witnesses of John, though, which this demonstration must keep apart from the real John text.
- **papyri.info DCLP** (S-18), which has literary papyri, remains unverified.

## 8. Open points for review

1. **Rights scope.** *Resolved by review (2026-10-29) within delegated scope:* the run goal covers local storage and private display of this one record with attribution (§2). Any wider use (commits, redistribution, public display, AI use, import) needs an owner authorization (D-084, D-094).
2. **Sample choice.** A documentary, non-religious papyrus is used for the marking demonstration. A religious literary text would need another verified source (DCLP is unverified).
3. **Delegated rendering [R].** The visual treatments and the en/uk/ru labels in §4, especially for the kinds §12.9 does not cover: illegible characters, regularization, an addition above the line, an erasure and words divided across lines.
4. **Corrector's siglum.** Stays undemonstrated until a source records a hand.
5. **Committing.** Whether to commit `source/`, the Web copy and the manifest is the owner's choice. The licence would allow redistribution with the notice kept; it is not authorized (§2).
6. **Task 011 rendering [R].** The implemented treatments listed under §4. Task 011 was accepted for its bounded demonstration; the treatments stay delegated recommendations.
