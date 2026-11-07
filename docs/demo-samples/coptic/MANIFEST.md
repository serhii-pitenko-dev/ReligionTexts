# Demonstration sample: Coptic script (CPR 4 16, "Honey Delivery", Coptic SCRIPTORIUM)

**Status:** a research manifest from run 20261027-001.
- **Task 013** (2026-10-29) prepared the source. It was **accepted on review as source preparation only**. The review independently downloaded the pinned record, matched its size, SHA-256 and excerpt range hash, inspected its CC BY 4.0 and `cop` declarations, fetched the pinned DDbDP licence notice and read the CC BY 4.0 and 3.0 terms.
- **Task 014** (2026-10-29) implemented the isolated specimen proposed in §8 (§10). It was **accepted on review for the bounded local Windows specimen, with portability explicitly still open**.
  - **What the review inspected:** the `CopticSpecimen` and provider source; the live page, its labels and source links; all three DOM lines and the combining examples (single text nodes, `cop`/`ltr`, the intended font stack); a screenshot; and the page's cancellation logic.
  - **Its own smoke:** the API and source smoke passed 29/29, with all 879 verses unchanged.
  - The full font-pixel and responsive matrix is Claude's reported evidence, not rerun by review.
- **Task 015** (2026-10-30) replaced the dependence on the Windows-only Sans Serif Collection with one self-hosted OFL font, Noto Sans Coptic 2.004 (§11). It was **accepted on review, with cross-browser and cross-platform verification limits kept**.
  - **What the review inspected:** the CSS and the font register; Google Fonts' official font and OFL copies, which it downloaded and whose hashes it matched to the shipped files; the line-9 close-up; the live page notice; the three exact DOM lines (single text nodes) and the declared font stack.
  - **Its own smoke:** the API and source smoke passed 29/29, with all 879 verses unchanged.
  - The full pixel matrix and the CDP platform-font results are Claude's reported evidence, not rerun by review.
  - Task 016 corrected the font register's count of the specimen's code points: 28, not 23.

Nothing here is an owner decision. The choices marked **[R]** are recommendations under delegated scope.

This record is **demonstration material only**. It is not catalogue data and it is not imported. This manifest is not an import authorization (D-097).

**Purpose.** It prepares one later, isolated M05 typography demonstration of Coptic script:
- [ROADMAP](../../ROADMAP.md) M05 acceptance 5;
- [REQUIREMENTS](../../REQUIREMENTS.md) L10N-11 and RDR-14;
- [UI_UX_GUIDELINES](../../UI_UX_GUIDELINES.md) §4 (`:lang(cop)`);
- INT-03 (labelled, isolated demonstration data).

Progress: [M05_PROGRESS](../../M05_PROGRESS.md) §2.14. The Greek sample's manifest, [fragmentary-greek](../fragmentary-greek/MANIFEST.md), is the model for this one.

**Files in this folder:**
- `source/cpr.4.16.xml`: the Coptic SCRIPTORIUM TEI record, **unmodified**. It is 11,590 bytes, UTF-8 without BOM, with LF line endings.
- `source/SHA256SUMS`: its SHA-256.
- `source/.gitattributes`: turns off line-ending conversion, so a Git checkout keeps the bytes, and therefore the hash, identical. This repository has `core.autocrlf=true`.

**Why the whole record is kept.** The licence allows it (§2). The record is the smallest unit whose hash can be checked against the source, and it carries the licence statement. The repository itself was not downloaded.

## 1. Identity, as attested

| Field | Value | Attested by |
|---|---|---|
| Project and corpus | Coptic SCRIPTORIUM, corpus `doc.papyri` (documentary papyri, three documents) | Record `<authority>`; `meta.json` |
| Document | `cpr.4.16`, title "Honey Delivery". CTS URN `urn:cts:copticDoc:papyri_info.tm82149.cpr_4_16` | Record `<title ref>`; `meta.json` |
| Version | `<change n="1.2.0" when="2015-07-15">` | Record `<revisionDesc>` |
| Annotation | "Caroline T. Schroeder, Amir Zeldes" | Record `<respStmt>` |
| Source named by the record | `http://papyri.info/ddbdp/cpr;4;16` (`<resp>source</resp>`): the Duke Databank of Documentary Papyri (DDbDP) | Record `<respStmt>` |
| Printed edition | "CPR 4 16" (`<bibl>`). The current DDbDP record lists "CPR 4 16" (1958) and "CPR 36 62" (2022) | Record; DDbDP record `<head>` |
| Editor of the printed edition | **Not named** in the inspected files; not verified | — |
| Object and holding | "papyrus"; "Österreichische Nationalbibliothek", "Papyrussammlung", `K 04902`; country "Egypt"; place "unknown". **Not verified** with the holding institution | Record `<msDesc>` |
| Trismegistos | `82149` | `meta.json`, `.tt` file; DDbDP `<idno type="TM">` |
| Author field | "Philotheos son of Phoibammon". It is the source's metadata; **not shown** in the demonstration | Record `<author>` |
| Date | The record's `<origDate>` is **empty**. `meta.json` and the `.tt` file give "between 600 and 699 C.E.". Quoted for identification only: **the demonstration shows no date or place**, and the date is not evaluated here | Record; `meta.json` |
| Language | `<language ident="cop">Sahidic Coptic</language>`; `meta.json` "Sahidic Coptic" | Record `<langUsage>` |
| Coverage | The recto only, lines 1–13 (`<locus from="1" to="1">`). The DDbDP record also has a Greek verso (lines 14–18). It is **not** in this record and not used | Record; DDbDP record |
| Translation in the file | English sentence translations in `<s style="...">` attributes ("translation: Alain Delattre, Caroline T. Schroeder, Amir Zeldes"). **Not used and not reproduced** (§3) | Record |

**Source URLs** (all retrieved 2026-10-29):
- **Record, pinned:** <https://raw.githubusercontent.com/CopticScriptorium/corpora/6fb51458e7156dd5387c2b2dca207aac1692e4d0/doc-papyri/doc.papyri_TEI/cpr.4.16.xml>
  - Repository path: `doc-papyri/doc.papyri_TEI/cpr.4.16.xml` in <https://github.com/CopticScriptorium/corpora>. The record page at that commit is <https://github.com/CopticScriptorium/corpora/blob/6fb51458e7156dd5387c2b2dca207aac1692e4d0/doc-papyri/doc.papyri_TEI/cpr.4.16.xml>.
  - **Pinned commit:** `6fb51458e7156dd5387c2b2dca207aac1692e4d0` (2026-10-26T20:53:17Z, "Merge pull request #162 from CopticScriptorium/dev"). It is tag **v6.3.1** and was `master` on the retrieval date.
  - **Last commit touching the file:** `51323f1d39dee5099f272626c31b6f0e67c5e90e` (2024-11-01T17:08:33Z, "V6.0.0 - updated works"). The file is byte-identical there, at the pinned commit and on `master`.
  - **Release archive:** Zenodo DOI [10.5281/zenodo.23676032](https://doi.org/10.5281/zenodo.23676032), "CopticScriptorium/corpora: Bug fix release", version v6.3.1, published 2026-10-26, licence `cc-by-4.0` in the Zenodo metadata. The README cites the concept DOI [10.5281/zenodo.17917497](https://doi.org/10.5281/zenodo.17917497). The archive itself was not downloaded.
- **The same document in other formats at the same commit**, used for checks only and not kept here:
  - `doc-papyri/doc.papyri_TT/cpr.4.16.tt` (34,254 bytes);
  - the `meta.json` entry for `cpr.4.16`.
- **Upstream DDbDP transcription**, for provenance and comparison only and not kept here:
  - Record: <https://raw.githubusercontent.com/papyri/idp.data/dee87017771592efe38a1057d642917e7a22dc19/DDbDP/82/82149.xml>, at `papyri/idp.data` commit `dee87017771592efe38a1057d642917e7a22dc19`. It is 10,109 bytes, SHA-256 `7976e37e4cdba5d98f849eef6a428ce116ad5eadf3dc6b28c28c81ebf233d5c4`.
  - Its identifiers: `<title>cpr.36.62</title>`, ddb-hybrid `cpr;36;62`, TM `82149`. Its history records "Rename to cpr;36;62" (2023), and its last change is from 2026-02-26.
  - The URL the record names, `http://papyri.info/ddbdp/cpr;4;16`, redirects to <https://papyri.info/editions/cpr/4/16>. That page was opened once in headless Chrome because of its bot check. Its title is "cpr/4/16 = HGV CPR 36 62 = Trismegistos 82149", and it shows the DDbDP CC BY 3.0 notice.

**Integrity:**
- SHA-256 `67c70fe61f0d619e0eb371b5d4ccf2c8c645534ec4b049dee68aeba73eeee534`, 11,590 bytes.
- Git blob `23572ad4cab41aaef14e84ef23e0c426fbc33c86`. It equals the blob GitHub lists for `master`.

## 2. Rights

This is a research assessment following [RIGHTS_EVALUATION_TEMPLATE](../../research/RIGHTS_EVALUATION_TEMPLATE.md), not a legal determination.

**Layers.**
- **Evaluated, used:** the Coptic SCRIPTORIUM digital annotated edition in this file. Its licence is stated by the record itself.
- **Evaluated, underlying:** the DDbDP digital transcription that the record names as its source. Its licence is stated by DDbDP.
- **Not evaluated:** the papyrus and the printed editions (CPR 4 16, 1958; CPR 36 62, 2022). They are not used directly. **Nothing is inferred from the age of the document.**

**Statements, verbatim:**
1. **Record**, in `<publicationStmt>` (after `<authority>Coptic SCRIPTORIUM</authority>`):

   `<availability><licence target="https://creativecommons.org/licenses/by/4.0/">CC-BY 4.0</licence></availability>`

   Whitespace is shortened here; it is verbatim in the file.
2. **The same document's `.tt` file**, same commit: `license="<a href='https://creativecommons.org/licenses/by/4.0/'>CC-BY 4.0</a>"`. In the file it is written with `&lt;` and `&gt;` entities.
3. **`meta.json`**, same commit, entry `cpr.4.16`: `"license": "CC-BY 4.0"`.
4. **Repository README**, same commit, § "Sources and licenses":

   > All the documents are licensed CC-BY 3.0 (https://creativecommons.org/licenses/by/3.0/us/) or 4.0 (https://creativecommons.org/licenses/by/4.0/) unless otherwise indicated.

   Its listed "Major exceptions" are the Sahidica New Testament, the Canons of Apa Johannes and the Sahidic Old Testament. None of them is `doc.papyri`. It ends: "Individual files also contain licensing information."
5. **Zenodo release v6.3.1:** licence `cc-by-4.0` (metadata of the whole release).
6. **Upstream DDbDP record and its papyri.info page:** "© Duke Databank of Documentary Papyri. This work is licensed under a Creative Commons Attribution 3.0 License." (`target="http://creativecommons.org/licenses/by/3.0/"`).

**Licences:**
- **Coptic SCRIPTORIUM record:** CC BY 4.0 International, <https://creativecommons.org/licenses/by/4.0/>; legal code <https://creativecommons.org/licenses/by/4.0/legalcode>.
- **Underlying DDbDP transcription:** CC BY 3.0 Unported, <https://creativecommons.org/licenses/by/3.0/>.

**Checks:**
- **Conflicts:** none. The record, the `.tt` file and `meta.json` agree, and the README exceptions do not apply. Both licences permit the use proposed here, with attribution.
- **Access:** no account, agreement, payment or gated material. Everything came from public GitHub raw files, the unauthenticated GitHub API, one Zenodo API call and one papyri.info page view. Nothing was accessed in bulk.

**Conditions:**
- **CC BY 4.0 §3(a):**
  - Keep the identification of the creators and of the attribution parties. No copyright or disclaimer notice is given in the record.
  - Give the licence notice with a link and a URI to the material.
  - Indicate any modification. Showing an excerpt and laying it out as lines is one (§3).
- **CC BY 3.0 §4(b)** for the underlying DDbDP text: credit DDbDP and keep its copyright notice.

There is no NonCommercial, ShareAlike or NoDerivatives condition.

**Proposed attribution [R]:**
> Coptic text: Coptic SCRIPTORIUM, "Honey Delivery" (CPR 4 16), corpus doc.papyri, document cpr.4.16; annotation by Caroline T. Schroeder and Amir Zeldes; <https://github.com/CopticScriptorium/corpora/blob/6fb51458e7156dd5387c2b2dca207aac1692e4d0/doc-papyri/doc.papyri_TEI/cpr.4.16.xml>; licensed under CC BY 4.0, <https://creativecommons.org/licenses/by/4.0/>. Its source: Duke Databank of Documentary Papyri, <https://papyri.info/ddbdp/cpr;4;16>, © Duke Databank of Documentary Papyri, licensed under CC BY 3.0, <https://creativecommons.org/licenses/by/3.0/>. Lines 8–10 are shown from the unmodified TEI XML; the line layout and the spaces between bound groups are ReligionTexts' presentation.

The labels around it would be localized; the notices themselves are shown as given.

**Licence assessment (D-084, D-094), not an authorization.** Read against the two licences alone, all nine uses would be **Y**, subject to the attribution above:
- local storage;
- private reading;
- public display;
- redistribution;
- standard text search;
- embeddings;
- RAG/LLM inference;
- model training;
- commercial use.

That is what the licences would permit. It is **not permission to perform any of these uses**, as with the project's other CC BY datasets ([LICENSING_ASSESSMENT](../../research/LICENSING_ASSESSMENT.md)).

**Actually done or proposed, within this run's delegated scope:**
- **Done (task 013):** local storage of this one record, under the run's authorization for routine sample selection.
- **Done (task 014, accepted for the local Windows specimen):** private local display of lines 8–10 to the local operator, with the attribution and licence notices, as isolated demonstration data (§10). This is within the already authorized M05 demonstration scope. It is not owner editorial approval, and not a dataset, import or public-use authorization.
- **Not authorized:** commits, redistribution, public display or deployment, indexing or search, any AI use, commercial use, import, and any catalogue, API or database entry.
- **No owner decision.** No dataset-level authorization for Coptic SCRIPTORIUM or DDbDP is recorded (D-084, D-094, compare D-103). Any wider use needs one.
- **Suitability.** Coptic SCRIPTORIUM titles it "Honey Delivery", a documentary papyrus. It is suitable **only** as an isolated demonstration of Coptic script, never as a witness or parallel of John or of any other work.

**Classification:** **VS** (verified suitable under stated conditions), for this record and this use.

## 3. The excerpt

**Boundaries in the stored file:**
- **Lines 8–10 of the recto**, by the record's own line-break milestones. The excerpt runs from `<lb n="8"/>` (inclusive) to `<lb n="11"/>` (exclusive). Each milestone occurs once in the file.
- **Byte range:** `[7064, 9247)`, 2,183 bytes.
- **File lines:** 401–542. Line 401 is `<lb n="8"/>`; line 543 is `<lb n="11"/>`.
- **SHA-256 of the range:** `6a4073121c71f9303091d91999279feebb119d2e8ae83a44b2b1bda03a25b6a1`.

**Markup inside the range:** only `lb`, `s`, `phr` (bound group), `w` (word), `m` (morpheme) and the `</p><p>` boundary. There is no `hi`, `gap`, `note` or other element.

**What is not part of the excerpt's text:**
- **Translations.** The three `<s style="...">` attributes hold the source's English translations. They are not part of the specimen and are not reproduced here.
- **Annotation attributes:** `lemma`, `type`, and `xml:lang="Greek"` on six Greek-origin loanwords. These loanwords are written in Coptic script, so the tag is not used as a `lang` attribute (§4).

**How the source encodes tokens.** Every word or morpheme is a text node with one LF before and after it, for example the first bound group of line 9, verbatim:

```xml
<phr>
<w type="IMOD" lemma="ⲧⲏⲣ">
ⲧⲏⲣ︤
</w>
<w type="PPERO" lemma="ⲛⲧⲟⲥ">
ⲥ︥
</w>
</phr>
```

The supralinear stroke over `ⲣⲥ` is split across two `<w>` elements: U+FE24 (left half) after `ⲣ`, and U+FE25 (right half) after `ⲥ`.

**Extraction rule [R].** No character is changed, added or normalized:
1. Take the text nodes of `w` and `m` in file order, and remove exactly the one LF before and the one LF after each.
2. Concatenate the tokens of each `<phr>`.
3. Join the `<phr>` groups with one U+0020 SPACE.
4. Start a new line at each `<lb/>`.

The spaces and line breaks are the only inserted characters. The TEI text inside the excerpt has no spaces. The `.tt` version of the same document gives each bound group as an `orig_group` attribute, and each extracted line equals those values joined by spaces (checked).

**The extracted text** (line numbers as in the source):

```text
 8  ⲡⲣⲟⲥⲑⲉ ⲛ̄ⲧⲁⲓϣⲏⲣ︤ⲡ︥ⲥϩⲁⲓ ⲉⲣⲉⲧⲁϩⲩⲡⲟⲥⲧⲁⲥⲓ̣ⲥ̣
 9  ⲧⲏⲣ︤ⲥ︥ ⲕ[ⲓⲛⲇ]ⲩ̣ⲛⲉⲩⲉ ⲛⲏⲧⲛ̄ ⲉⲩⲱⲣ︤ϫ︥ ⲟⲩⲛ ⲛⲏⲧ[ⲛ]
10  ⲁⲓⲥⲙⲛ̄ⲧⲓϩⲟⲙⲟⲗⲟⲅⲉⲓⲁ ⲉⲥⲟ ⲛⲉⲅⲅⲩⲏ ⲛⲏⲧⲛ
```

**Comparison with the current DDbDP edition** (`DDbDP/82/82149.xml` at `dee8701`). These differences are observed, recorded and **not corrected**. The specimen would show the Coptic SCRIPTORIUM text as published.

| Line | DDbDP (markup paraphrased) | This record |
|---|---|---|
| 8, 10 | `<hi rend="diaeresis">ⲓ</hi>` in `ⲧⲁⲓϣⲏⲣⲡ` and `ⲁⲓⲥⲙⲛ` | `ⲓ` without a diaeresis |
| 8–10 | Strokes as `<hi rend="supraline">` over `ⲣⲡ`, `ⲣⲥ`, `ⲣϫ`, and over single `ⲛ` | U+FE24 + U+FE25 over two letters; U+0304 over one `ⲛ` |
| 8, 9 | `<unclear>` and `<supplied reason="lost">` elements | U+0323 below each uncertain letter; the supplied letters in `[ ]` |
| 9 end | `ⲛⲏⲧ` with a supralinear stroke over the last `ⲛ` | `ⲛⲏⲧ[ⲛ]` |
| 10 end | `ⲛⲏⲧ` with the last `ⲛ` supplied as lost | `ⲛⲏⲧⲛ` |
| All | Words separated by spaces, and Greek regularized forms (`<reg xml:lang="grc">`) beside the written forms | Bound groups; written forms only |

The DDbDP record has changed since this record's version 1.2.0 (2015): its history shows edits in 2023 and 2026. Whether each difference comes from a later DDbDP edit or from the conversion is **not determined** here.

**No translation** is made here, and none from the file is used.

## 4. Characters, combining marks, language and direction

**Inventory of the extracted text:**

- **Letters:** 92 in all, every one a small letter (general category Ll, bidi class L).
  - **Coptic block** (U+2C80–U+2CFF), 18 letters: `ⲁ` U+2C81 ×6, `ⲅ` U+2C85 ×3, `ⲇ` U+2C87 ×1, `ⲉ` U+2C89 ×9, `ⲏ` U+2C8F ×6, `ⲑ` U+2C91 ×1, `ⲓ` U+2C93 ×7, `ⲕ` U+2C95 ×1, `ⲗ` U+2C97 ×1, `ⲙ` U+2C99 ×2, `ⲛ` U+2C9B ×12, `ⲟ` U+2C9F ×7, `ⲡ` U+2CA1 ×3, `ⲣ` U+2CA3 ×5, `ⲥ` U+2CA5 ×8, `ⲧ` U+2CA7 ×8, `ⲩ` U+2CA9 ×6, `ⲱ` U+2CB1 ×1.
  - **Greek and Coptic block, Coptic letters** (U+03E2–U+03EF): `ϣ` U+03E3 ×1, `ϩ` U+03E9 ×3, `ϫ` U+03EB ×1.
- **Marks, punctuation and spaces:**

| Code point | Character | Name (Unicode 16.0.0) | Count | Category | Combining class | Bidi |
|---|---|---|---|---|---|---|
| U+0020 | (space) | SPACE | 10 | Zs | 0 | WS |
| U+005B | `[` | LEFT SQUARE BRACKET | 2 | Ps | 0 | ON |
| U+005D | `]` | RIGHT SQUARE BRACKET | 2 | Pe | 0 | ON |
| U+0304 | ◌̄ | COMBINING MACRON | 3 | Mn | 230 | NSM |
| U+0323 | ◌̣ | COMBINING DOT BELOW | 3 | Mn | 220 | NSM |
| U+FE24 | ◌︤ | COMBINING MACRON LEFT HALF | 3 | Mn | 230 | NSM |
| U+FE25 | ◌︥ | COMBINING MACRON RIGHT HALF | 3 | Mn | 230 | NSM |

In all, 108 characters other than spaces (92 letters, 12 marks, 4 brackets), 10 spaces and 2 line breaks.

**Combining sequences, as stored:** 12, each a base letter followed by one mark:
- `ⲛ` + U+0304, three times;
- `ⲣ` + U+FE24, three times. Each is closed by a U+FE25 on the next letter: `ⲡ`, `ⲥ` and `ϫ`.
- `ⲓ`, `ⲥ` and `ⲩ`, each + U+0323.

The text is unchanged by NFC and by NFD (checked).

**Preservation rules** for any later use:
1. **Bytes.** Keep the record byte-identical, and check its SHA-256 before use.
2. **No normalization.** No NFC, NFD or NFKC, no case mapping (no CSS `text-transform`), no removal and no reordering of marks. NFC or NFD leaves this excerpt unchanged, but the rule stays. Other lines could have both U+0323 (combining class 220) and U+0304 (230) on one letter, which normalization would reorder.
3. **Marks stay with their bases.** Keep every mark directly after its base, and keep each U+FE24 and U+FE25 pair. Render each line as **one text node**, so no element boundary, font change or style change falls between a base and its mark, or between the two halves of a stroke.
4. **Typography.** No letter-spacing or justification that pulls marks off their bases or separates the two halves. No font subsetting that drops marks (UI_UX_GUIDELINES §4).
5. **Brackets and dots below stay characters.** They are not turned into markup and not removed. The current DDbDP edition encodes the corresponding letters as supplied (lost) and unclear. This record encodes them only as characters, so the specimen asserts no further meaning.
6. **Plain text only.** The text is shown as plain text nodes, never as markup. Only the extracted characters, spaces and line breaks are shown.

**Language tag [R]: `lang="cop"`.**
- **Source evidence:**
  - `<language ident="cop">Sahidic Coptic</language>` in the record;
  - "Sahidic Coptic" in `meta.json` and the `.tt` file;
  - `xml:lang="cop"` on the DDbDP edition's recto.
- **IANA registry** (File-Date 2026-09-17): `cop` "Coptic" (added 2005-10-16), and a variant `sahidic`, "Sahidic dialect of Coptic", with prefix `cop` (added 2025-07-14).
- **Recommendation.** Use the source's own `cop`, which the guidelines' `:lang(cop)` font selector matches. `cop-sahidic` would also be valid and more precise, and `:lang(cop)` would match it too. That choice is left for review.
- **No script subtag** is needed: every letter has the Unicode Script property Coptic.
- **Loanwords.** The six tokens tagged `xml:lang="Greek"` are Greek-origin loanwords written in Coptic script. They stay inside the `cop` container, not in a `grc` one.

**Direction: `dir="ltr"`.**
- Every letter has bidi class L, the marks are NSM, and the brackets are ON (Unicode 16.0.0 `UnicodeData.txt`).
- The source carries no direction markup.
- An explicit `dir="ltr"` on the container resolves the brackets left to right.

## 5. What this sample supports, and what still needs a later sample

**Supports:**
- **M05 acceptance 5 and L10N-11, Coptic** (one of the four scripts): lowercase letters from the Coptic block, and three Coptic letters from the Greek and Coptic block (`ϣ ϩ ϫ`).
- **Combining marks:**
  - a single-letter supralinear stroke (U+0304);
  - a two-letter stroke made of macron halves (U+FE24 with U+FE25);
  - dots below (U+0323).
- **`lang`/`dir` on a Coptic container** (L10N-11), and the `:lang(cop)` font stack (RDR-14, UI_UX_GUIDELINES §4).

**Does not support.** These are **not manufactured**; each needs another sample if it is wanted:
- **U+FE26** (combining conjoining macron), the middle of a three-letter stroke. It occurs only at line 13 of this record (`ⲛ︤ⲧ︦ⲣ︥`), outside the excerpt.
- **Capitals, Bohairic letters** (for example `ϧ`), **jinkim** and other Coptic punctuation.
- **Coptic in the reader** or with witness data, and **fragmentary markings in Coptic.** The specimen would show brackets and dots as characters, not as the §12.9 treatments.
- **A literary or religious Coptic text.** This is a documentary record. The planned Coptic catalogue text, the Gospel of Thomas (IC-C9), was deliberately not used (§7).

## 6. Keeping the demonstration separate from real data

**Implemented in task 014 (§10),** following the accepted Greek pattern (task 011):
- **Separate asset and provider.**
  - A byte-identical copy goes to `frontend/ReligionTexts.Web/wwwroot/demo/coptic/cpr.4.16.xml`. The existing root `.gitattributes` rule already turns off line-ending conversion for `wwwroot/demo/`.
  - A demonstration provider reads only that static file. It shows the record only if the SHA-256 of the received bytes is the one above.
  - No database, API, import or catalogue entry.
- **Separate screen.**
  - **Placement:** reached only from **Settings › Demonstrations**, beside the Greek demonstration, with a way back.
  - **Labels:** labelled *Demonstration data*. It says the record is a documentary papyrus used only to show Coptic script.
  - **What it shows:** the attribution and licence notices (§2), the source identity, and the local unmodified XML with its SHA-256.
- **Not shown:** in the library, the tradition pages, the works lists, any reader version, search or the timeline.
- **Not linked:** from the John reader or its research panel, including Witnesses and Parallels.
- **No relationship.** No alignment, reference mapping, witness, parallel or historical relation to John or any other work is shown or stored.
- **Nothing added:** no translation, date, place, author or interpretation of the content.

## 7. How the record was chosen

1. **Source.** Coptic SCRIPTORIUM is the established open corpus of Coptic. It is already evaluated in this project's research for Thomas (S-13, CC BY 4.0). It publishes per-document licences and pinned release tags, with Zenodo archives.
2. **Licence first.** The repository README and the `meta.json` licence of every candidate document were read before any text.
3. **Corpora not used:**
   - **`thomas-gospel`.** It is licensed CC BY 4.0, but it is an approved MVP target (IC-C9). A demonstration copy would blur demonstration data with future catalogue data. Thomas is also often studied beside John, which this task must not suggest.
   - **Biblical corpora** (`sahidica.*`, `sahidic.*`, `bohairic.*`) were not used for the same separation reason. Some also have their own licences (the README exceptions).
   - **Monastic and patristic literature** (Shenoute, Apophthegmata, saints' lives, homilies) was not used, to avoid suggesting a change to the D-060 corpus scope. These corpora were not checked one by one.
4. **`doc.papyri`.** Its three documents all have `"license": "CC-BY 4.0"`. Their TEI files were downloaded to a temporary folder outside the repository and inventoried:
   - **`cpr.4.16` was chosen.** It is the only one with two-letter supralinear strokes encoded as combining characters (U+FE24, U+FE25, U+FE26). It also has 18 U+0304 strokes and 22 dots below.
   - **`cpr.2.237`** ("Letter of Zaleh") has three U+0304 strokes and U+2CFF, but no macron halves.
   - **`cpr.31.14`** ("Letter about wheat") has no supralinear strokes. Its CTS URN names `tm82149` while its Trismegistos field gives `140873`.
5. **Lines 8–10.** They hold all three two-letter strokes of lines 1–12, single strokes and dots below. They contain no `<hi>` markup (superscript and subscript appear in lines 4 and 12) and no Greek-script text (line 11).
6. **DDbDP itself** has the same document. It encodes the strokes as `<hi rend="supraline">` markup rather than combining characters, so it would test markup rendering, which the Greek demonstration already covers, rather than Coptic combining marks.

## 8. Implementation proposal (task 013; implemented in task 014, §10)

**One bounded task: a Coptic script specimen from this record.** It shows lines 8–10 in an isolated, labelled demonstration (§6), in en/uk/ru, light and dark.

**Step 1, first: check glyphs and combining marks with the current system fonts.** No font is downloaded or added.
- Add only a `:lang(cop)` font stack of locally installed fonts, then generic fallbacks.
  - On this Windows machine, `C:\Windows\Fonts\seguihis.ttf` (Segoe UI Historic) exists. Its coverage of these code points had **not** been checked in task 013. Task 014 checked it: every glyph is present, but the marks are misplaced (§10).
  - Fonts that are not installed are not fetched. No `@font-face` and no CDN.
- In real Chrome, for each line, record which platform fonts rendered it (CDP `CSS.getPlatformFontsForNode`, as in task 011) and check that no glyph fell back to a font without Coptic.
- Check each of the 12 combining sequences in zoomed screenshots (200% and 400%):
  - the U+0304 stroke sits over its `ⲛ`;
  - each U+FE24 and U+FE25 pair forms one continuous stroke over its two letters;
  - the dots sit below their letters.
- Check that the text read back from the page equals the extracted lines (§3) exactly, with no normalization.
- Run at 320/360/768/1280/1920, at reading sizes 16 and 28, at 200% zoom, with keyboard focus, in en/uk/ru and light/dark.
- Also run the API smoke and confirm the John reader is unchanged.

**Step 2: the specimen,** only if step 1 passes:
- the asset, a provider with the SHA-256 check, and a parser that accepts only `lb s phr w m p` in lines 8–10 and refuses anything else;
- one page reached from Settings › Demonstrations;
- the three lines in a `lang="cop" dir="ltr"` container, each line one text node, with the source line numbers;
- a visible list of the combining marks with their code points, as a text alternative for checking;
- the §2 notices, with localized labels and no translation.

**Decision point** (corrected in task 014). If a system font fails a check, for example halves that do not join or a missing glyph, the task reports it with screenshots. It does not work around it. It proposes the smallest remedy for a later reviewed task: a self-hosted OFL font, for example Noto Sans Coptic (R-10, OQ-22), with its licence file confirmed. No font download happens in that task.
- An ordinary, verified, self-hosted OFL font is a **delegated** choice ([M05_PROGRESS](../../M05_PROGRESS.md) UX-04).
- Only a non-OFL or paid font, or a font CDN, is a separate **owner decision** (rights, an external dependency).
- An earlier version of this paragraph said the font choice itself went to the owner. That was broader than UX-04.

**Not in it:** the reader, the catalogue or API, other scripts, Bohairic, the markings of §12.9 in Coptic, and any interpretation, translation or date.

## 9. Open points for review

1. **Rights scope.** Local storage of this one record was done within the run's routine sample selection (task 013, accepted). Private local display was implemented in task 014 (accepted). Wider uses need an owner authorization (D-084, D-094).
2. **Layered attribution [R].** The proposed attribution credits both Coptic SCRIPTORIUM (CC BY 4.0) and DDbDP (CC BY 3.0). The papyrus and the printed editions are not evaluated.
3. **Differences from the current DDbDP edition** (§3) are recorded, not resolved. A reviewer may prefer to show the DDbDP text instead. Its strokes are markup, so it would no longer test Coptic combining characters.
4. **Brackets and dots below.** They are shown as the characters they are, with no explanation of their editorial meaning [R].
5. **Language tag [R].** `cop`, the source's `ident`, or `cop-sahidic`, the registered variant.
6. **Fonts.** Tested in task 014 (§10). On this machine, the installed Sans Serif Collection renders every mark correctly; Segoe UI Historic and the reading stack do not.
   - Task 015 (§11, accepted) added the delegated remedy proposed in §10: one self-hosted OFL font, Noto Sans Coptic 2.004, with its licence file (UX-04).
   - Only a non-OFL or paid font, or a font CDN, would be an owner decision (OQ-22).
   - This corrects the task 013 wording, which said every font choice stayed with the owner.
7. **Committing.** Whether to commit `source/` and this manifest is the owner's choice. The licences would allow redistribution with the notices kept; it is not authorized.

## 10. Implementation (task 014, accepted)

**Review (2026-10-30):** accepted for the bounded local Windows specimen, with portability explicitly still open. Review inspected the `CopticSpecimen` and provider source, the live page, labels and source links, all three DOM lines and the combining examples (single text nodes, `cop`/`ltr`, the intended font stack), a screenshot and the page's cancellation logic. Its own API and source smoke passed 29/29, all 879 verses unchanged. The full font-pixel and responsive matrix below is Claude's reported evidence, not rerun by review.

**Superseded in task 015 (§11):** the font stack. The rest of this section is unchanged and still describes the page.

**Files:**
- **Asset:** `frontend/ReligionTexts.Web/wwwroot/demo/coptic/cpr.4.16.xml`, a byte-identical copy of `source/cpr.4.16.xml` (same SHA-256). The root `.gitattributes` rule `frontend/ReligionTexts.Web/wwwroot/demo/** -text` keeps its bytes.
- **Provider:** `Demonstration/CopticDemoSampleProvider.cs`.
  - It reads only the static asset, over HTTP, from the Web app itself. It never calls the API.
  - It checks the SHA-256 of the received bytes **before** any decoding or parsing. Decoding is strict UTF-8.
  - Outcomes: unreachable, failed (HTTP status), integrity mismatch, unsupported markup, or the specimen.
- **Parser:** `Demonstration/CopticSpecimen.cs`.
  - XML is read with DTD processing prohibited and no resolver, so nothing external is fetched. Whitespace is preserved.
  - It reads the header fields it shows: title and URN, authority, annotation and source names, the printed edition, the revision, the language and the licence. It refuses the record if any is missing, or if the language `ident` is not `cop`.
  - It requires `<lb n="8"/>` and `<lb n="11"/>` exactly once each. Between them it accepts only `lb s p phr w m`, each with only the attributes this range uses: `lb@n`, `s@style`, `w@type @lemma @xml:lang`, `m@xml:lang`.
  - It requires `w` inside `phr` and `m` inside `w`, never `lb` or `phr` inside a `phr`, `w` or `m`, and no `w` with both its own text and `m` children.
  - **It reads text nodes only, never an element's whole value**, so the text of an `m` is never taken a second time through its `w`. A text node must be LF-only, or LF + characters without white space + LF inside a `w` or `m`.
  - It applies the §3 rule and requires exactly the lines 8, 9 and 10. Anything else is reported as unsupported, and the page then shows an error instead of text. No character is normalized.
  - It lists the combining marks as substrings of the lines: U+0304 and U+0323 after a letter, and U+FE24 after a letter with U+FE25 after the next letter. Any other mark is refused.
- **Page:** `Pages/CopticDemo.razor`, route `/demo/coptic-script`.
  - Reached only from **Settings › Demonstrations**, listed beside the Greek demonstration. It has a breadcrumb Home › Settings › the demonstration and a "Back to Settings" link. It is labelled *Demonstration data*.
  - **Each source line is one plain text node** in `<span class="rt-cop-text" lang="cop" dir="ltr">`. The language comes from the file's `ident`. The line number and its "Line n" label are a separate element in the UI language, outside that node.
  - A list of the three kinds of mark, with code points and Unicode names, serves as a visible text alternative. Each example is a substring of the lines, in its own `cop` text node.
  - **Source and licence:**
    - the edition, document, URN, the record's revision (1.2.0, 2015-07-15), the annotators and the language, as the file gives them;
    - the file's licence notice, quoted ("CC-BY 4.0"), with the CC BY 4.0 link;
    - the transcription the file names (DDbDP), its notice quoted from the DDbDP record, with the CC BY 3.0 link;
    - an attribution sentence naming both layers;
    - the record page and the raw file at the pinned commit, the release tag and the retrieval date;
    - the unmodified local copy, with the SHA-256 checked in the browser.
  - **Changes it states:** only lines 8–10 are shown; bound-group parts are joined, one space separates bound groups and each source line starts a new line; no letter or mark is changed, added, removed or reordered; the file's English translations are not shown; the later DDbDP edition differs and is not harmonized.
  - It adds no translation, date, place, author, relationship or interpretation. The square brackets are described only as the edition's own signs.
- **Styles** (`wwwroot/css/app.css`):
  - `--rt-font-coptic: "Sans Serif Collection", sans-serif`, applied by `:lang(cop)`.
  - On `.rt-cop-text`: no letter or word spacing, `text-align: start`, no `text-transform`, no synthetic style, normal weight, and `overflow-wrap: normal` and `word-break: normal`, so a line breaks only at the spaces between bound groups.
  - The line number moves above its line when the column is narrower than 13 times the text size (a container query). The longest bound group then still fits whole, with nothing scrolling sideways.
- **Resources:** `DemoText` `Coptic.*` keys and `Settings.Demonstrations.Coptic`, in en, uk and ru. Notices and names are quoted unlocalized and marked `lang="en"`.

**Fonts on this machine** (Windows 11 Pro 10.0.26200, Chrome; no font downloaded or added):
- **Installed fonts with all 21 letters** of the excerpt (glyph-map survey of `C:\Windows\Fonts`):
  - Segoe UI Historic (`seguihis.ttf`) and Sans Serif Collection (`SansSerifCollection.ttf`), both with all four marks;
  - Segoe UI Symbol (`seguisym.ttf`), without U+0323.
  - Other installed fonts have at most 3 of the 21 letters.
- **Rendering in Chrome, checked on pixels** (screenshots at device scale 4 decoded and split into connected ink components, letter by letter):
  - **Sans Serif Collection: correct.** Chrome draws every glyph of every Coptic node in it, with no fallback.
    - Each macron is centred above its ⲛ (offset at most 4 % of the letter's advance).
    - Each dot is below its letter. It is offset at most 2 % from the ink centre for ⲓ and ⲩ. For the C-shaped ⲥ it is about 20 %, because that letter's ink centre lies left of the glyph's centre. Visually the dot is centred under the glyph.
    - Each two-letter stroke is **one continuous stroke** crossing the letter boundary. It runs from about 35–37 % of the first letter's width to 41–61 % of the second's, as the font designs the halves.
  - **Segoe UI Historic: fails** (control). The halves do not join (two pieces about 65 px apart at device scale 4), the macron is not above its ⲛ, and no dot is below its letter.
  - **The reading stack: fails** (control). It mixes Segoe UI Symbol, Palatino Linotype and Times New Roman. The halves do not join, and the dots are not below their letters.
  - So the Coptic stack lists only Sans Serif Collection, then the generic `sans-serif`.

**Limits:**
- **Portability.** Sans Serif Collection is a Windows 11 font. On other systems, or on Windows without it, the stack falls back to the system's `sans-serif` font fallback. That fallback is **not verified**, and it may misplace the marks. The page says so: if a stroke or dot looks detached, the device has no suitable font.
- **Smallest proposed remedy [R], for a later reviewed task:** self-host one OFL font with Coptic, for example Noto Sans Coptic, with its licence file. Then check it with the same pixel checks before listing it after Sans Serif Collection, or instead of it.
  - This is a delegated choice under UX-04. No font was downloaded or added in task 014.
  - A non-OFL or paid font, or a font CDN, would need the owner.
- **Unsupported-markup state.** It cannot be reached in a browser with the shipped file: any change to the file fails the integrity check first. It is reviewed in the code only.
- **Coverage.** No other Coptic feature is covered: U+FE26, capitals, Bohairic letters, punctuation, the reader, and fragmentary markings in Coptic (§5). This is one script of acceptance 5, not all of it.

**Evidence:** `data/verification/20261027-001/task-014/` (local, not committed). It holds the browser checks, ink measurements, close-ups of all 12 combining sequences, the platform fonts, the accessibility trees and the smoke results.

## 11. Self-hosted font (task 015, accepted)

**Review:** accepted, with the cross-browser and cross-platform limits below kept. What the review inspected is listed in the status at the top. The pixel matrix and the platform-font results below are Claude's evidence, not rerun by review.

**What changed.** The specimen no longer depends on Sans Serif Collection, a Windows 11 font. Its Coptic text is drawn in **one self-hosted OFL font**: Noto Sans Coptic 2.004, the official `notofonts/coptic` release file, unchanged, with its `OFL.txt`. This is a delegated choice under UX-04.
- **Provenance:** source URL, release, archive and file hashes, the second official copy (Google Fonts) and the licence check are in the [font register](../../fonts/README.md).
- **Not changed:** the source text, its extraction, the DOM (one text node per line), the parser, the provider and every other part of §10. No mark was added, moved, drawn or normalized.

**Styles** (`wwwroot/css/app.css`):
- **`@font-face`:** family `"RT Noto Sans Coptic"`; source `../fonts/noto-sans-coptic/NotoSansCoptic-Regular.ttf` only, with **no `local()`**, so an installed copy cannot stand in; weight 400, `font-display: block`.
- **Stack:** `--rt-font-coptic: "RT Noto Sans Coptic", "Sans Serif Collection", sans-serif`, still applied only by `:lang(cop)`. The installed fonts after the first are used only if the file cannot be loaded.
- **Loading:** the browser fetches the file only on a page that shows `lang="cop"` text; today, only this specimen. The Greek demonstration, the reader and every other page are unchanged and fetch no font.
- **Container query:** 13em is kept. The longest bound group measures 8.83em in Noto Sans Coptic and, measured the same way, in the Sans Serif Collection fallback. With 3em for the line number that is 11.83em. Width sweeps in both fonts confirm the threshold. Task 014 had estimated the group at about 9.6em; that figure is corrected.

**Page.** The font notice now states:
- the font and its version;
- that the site serves it itself under the SIL Open Font License 1.1, so the text does not depend on installed fonts;
- that its display was checked only in Chrome on Windows;
- that if the file cannot be loaded, the device's fonts are used and a mark may then look detached.

A link opens the licence and copyright notice (`OFL.txt`). The notice and link are in en, uk and ru.

**Verification** (Chrome 156 headless, Windows 11 Pro 10.0.26200 only):
- **The font in use is the download:**
  - CDP reports every glyph of every Coptic node in "Noto Sans Coptic" as a web font (PostScript `NotoSansCoptic-Regular`).
  - The browser received the file from the app with HTTP 200 and the release SHA-256.
  - No Noto or Coptic font is installed on this machine.
  - CONTROL: with the request blocked in the test browser, Chrome draws in the installed Sans Serif Collection instead.
- **Pixels:** all 12 marks pass, with the same method as §10: 3 macrons above ⲛ, 3 dots below ⲓ ⲥ ⲩ, and 3 U+FE24/U+FE25 strokes, each one continuous over ⲣⲡ, ⲣⲥ and ⲣϫ.
  - Checked at reading sizes 16 and 28, light and dark, device scale 4, and at 200% and 400% zoom.
  - Close-ups are in the evidence. The Segoe UI Historic and reading-stack controls still fail.
- **Text and layout:**
  - The exact DOM text equals the independent extraction.
  - The matrix: en/uk/ru × light/dark × 360/768/1280/1920, and sizes 16 and 28 at each width and at both zooms.
  - The Greek demonstration and the real John reader are unchanged.
- Details: [M05_PROGRESS §2.16](../../M05_PROGRESS.md) and §5.

**Limits:**
- **Portability is improved, not proven.** The same font file now reaches every browser. But rendering was checked only in headless Chrome on this Windows 11 machine. Firefox, Safari, Edge, mobile browsers, macOS, Linux, Android and iOS are untested, and other engines may position the marks differently.
- **Coverage:** still only the features of §5. U+FE26, capitals, Bohairic, punctuation, the reader and fragmentary markings in Coptic are not covered.

**Evidence:** `data/verification/20261027-001/task-015/` (local, not committed).
