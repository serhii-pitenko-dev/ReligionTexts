# Demonstration sample: pointed Hebrew (קַן צִפּוֹר, Project Ben-Yehuda public-domain dump)

**Status:** a research manifest from run 20261027-001, task 020 (2026-10-30), corrected in task 021. **Accepted** as source preparation for the isolated local RTL demonstration, with the recorded rights, platform and content limitations (§2, §5, §9).
- Tasks 020 and 021 prepared the source only: no page, provider, CSS, font, import or Docker change.
- Task 022 built the isolated specimen from it (§11), accepted as an isolated local RTL specimen with interim-font and coverage limits.
- Task 023 set the specimen in a self-hosted font (§12), accepted with the stated platform and coverage limits.

**History of the tasks:**
- **Task 020** (2026-10-30) chose, pinned and documented the sample.
- **First review of task 020: not accepted as delivered.** Review independently retrieved `txt/p89/m954.txt` and `LICENSE` from commit `5e4277fead7b565f32cc4b352abd3565023a77d8` with only the User-Agent `source-check/1.0`; both match the stored files by SHA-256 (482 and 488 bytes). It read the report, the manifest and the scoped list of changed files.
  - **Finding:** the manifest's §3 Text cells for file lines 7, 11, 15, 19, 25, 29 and 33 were not the stored strings: their combining marks had been reordered, and they equalled the source only after NFC. That contradicted the no-normalization rule and the range hashes beside them. Rows 1 and 37 matched, and the raw source was intact.
  - The release's public-domain statement is to be kept as the publisher's statement, not as a universal, independent legal conclusion (§2).
- **Task 021** (2026-10-30) corrected this manifest's Hebrew without retyping any of it:
  - the seven Text cells now hold the UTF-8 decoding of their byte ranges;
  - eight further Hebrew runs with the same reordering were replaced by their exact source forms: two in the §3 observations, one in §4, two in §6 and the three candidate titles in §7;
  - one line-wrap example in §6 is now described in words around exact quotations, instead of an invented "/" notation;
  - the source files and every hash are unchanged.
  - **Checked** by code-point and byte comparison (§3, "Quotation fidelity"). Evidence: `data/verification/20261027-001/task-021/` (local, not committed).
- **Review of task 021: accepted,** and with it the corrected task 020 preparation, for the isolated local RTL demonstration, with the recorded rights, platform and content limitations. Review read the report and the scoped list of two changed files. It compared all nine §3 table cells with the source file's lines and byte ranges by ordinal string comparison, and verified every range SHA-256: 9 of 9 exact. The raw source and the licence stay pinned, and the first review's independent fetch matched both upstream files. The broader audit of Hebrew runs across the documents remains Claude's reported evidence, not independently repeated.
- **Task 022** (2026-10-30) built the isolated specimen from this record and selection (§11). **Accepted** as an isolated local RTL specimen with interim-font and coverage limits; the review is recorded in §11. The source files and every hash are unchanged.
- **Task 023** (2026-10-30) replaced the interim font with the self-hosted Noto Serif Hebrew 2.004 Regular (§12). **Accepted** with the stated platform and coverage limits; the review is recorded in §12. The source files and every hash are unchanged.

Nothing here is an owner decision. The choices marked **[R]** are recommendations under delegated scope.

This record is **demonstration material only**. It is not catalogue data and it is not imported. This manifest is not an import authorization (D-097). The text is a short secular poem in pointed Hebrew:
- It is **not a religious text** and not an addition to any tradition's corpus. It does not anticipate the Phase 2 Hebrew corpus (D-061).
- It has **no relation** to John or to any other work in the project.

**Purpose.** It prepares one later, isolated M05 demonstration of right-to-left text inside the left-to-right UI:
- [ROADMAP](../../ROADMAP.md) M05 acceptance 5 (an RTL sample);
- [REQUIREMENTS](../../REQUIREMENTS.md):
  - L10N-11: pointed Hebrew (RTL) renders correctly, RTL passages render right to left inside the LTR UI "with correct punctuation and numerals", and text containers carry the correct `lang` and `dir`. RTL support is "verified with authentic RTL samples … or labeled samples in the prototype";
  - RDR-14: pointed Hebrew as a general capability;
- [UI_UX_GUIDELINES](../../UI_UX_GUIDELINES.md):
  - §4: `:lang(he)` selects the Hebrew stack, Ezra SIL or Noto Serif Hebrew;
  - §21: Hebrew containers use `dir="rtl"` and align to the start (right); inline mixed-direction fragments use `<bdi>` or `dir="auto"`; combining marks (niqqud) are verified in M05;
- INT-03: labelled, isolated demonstration data.

Progress: [M05_PROGRESS](../../M05_PROGRESS.md) §2.20. The [Classical Chinese manifest](../classical-chinese/MANIFEST.md) is the model for this one.

**Files in this folder:**
- `source/benyehuda-public_domain_dump-2026-03-txt-p89-m954.txt`: the release's file `txt/p89/m954.txt`, **unmodified**.
  - 482 bytes, UTF-8 without BOM. It has 45 LF line endings, no CR and no final newline.
  - Its Git blob id, computed here, equals the id GitHub lists for the file at the release tag (§1).
- `source/benyehuda-public_domain_dump-2026-03-LICENSE`: the release's `LICENSE` file, **unmodified** (488 bytes).
  - It is the rights statement relied on (§2).
  - It is kept because the statement is a separate file, not part of the record.
- `source/SHA256SUMS`: the SHA-256 of both files.
  - Record: `92dbfdaf904a4f0d2117b23b1bf01920b4ccfac9d2aa8229678ae22003258a34`.
  - Licence: `98b4300e4de3d5b4be845997578939077d1380db47e9f024db52fd8a0df7ec3e`.
- `source/.gitattributes`: turns off line-ending conversion, so a Git checkout keeps the bytes, and therefore the hashes, identical. It is the same file as the Coptic and Chinese samples'. This repository has `core.autocrlf=true`.

The two files were renamed on download only to say where they come from; their bytes are unchanged. Nothing else was kept in the repository. The other release's copy, the HTML and stripped versions, the catalogue, the work page and the API responses are evidence only, in `data/verification/20261027-001/task-020/` (local, not committed).

## 1. Identity, as attested

| Field | Value | Attested by |
|---|---|---|
| Project | Project Ben-Yehuda (פרויקט בן־יהודה, <https://benyehuda.org>). Its GitHub repository `projectbenyehuda/public_domain_dump` is described as "Dump of Project Ben-Yehuda's public domain texts". Its README: "a dump of over twenty thousand public domain works in Hebrew … in plaintext UTF-8 files, with and without diacritics (nikkud), and in HTML files" | GitHub API; README at the tag |
| **Pinned release** | **`2026-03`**, "10th release; March 2026", published 2026-03-07T04:35:17Z. Its `VERSION` file says `2026-03`.<br>• Annotated tag object `ae21f28c16834f67b646e47544392033964ba187`, tagged 2026-03-07T04:15:41Z, pointing to commit **`5e4277fead7b565f32cc4b352abd3565023a77d8`** ("10th release; 1500 new texts", 2026-03-07T03:52:34Z).<br>• On retrieval that commit was also the head of `master`, and `2026-03` was the latest of ten releases (2018-01 to 2026-03) | GitHub API |
| File | `txt/p89/m954.txt` at the tag, 482 bytes. GitHub lists Git blob `2054693c1e5a27447027c25b17860ddd4e551ed9`. **It equals `git hash-object` of the bytes retrieved** | GitHub API; computed here |
| File history | Commits touching the file: 2018-08-27 ("Second release; first file release into repo"), 2020-01-06, 2025-03-02, 2025-10-25 and 2026-03-07.<br>• The `2025-10` copy (488 bytes) has six more bytes at the start: three LF, a TAB, an LF and a TAB before the heading. After them it is byte-identical to the pinned file.<br>• Older copies were not compared. At the `2018-01` tag the path returns 404 | GitHub API; compared here |
| Catalogue row | `pseudocatalogue.csv` at the tag, ID 954:<br>• path `/p89/m954`, title `קַן צִפּוֹר`, authors `חיים נחמן ביאליק`, author_uris `https://wikidata.org/wiki/Q359705`;<br>• translators and original_language empty;<br>• genre `Translation missing: he.poetry`, an untranslated interface key, as stored;<br>• source_edition `תל אביב: דביר, תשל"ג` | Catalogue at the tag |
| Work page | <https://benyehuda.org/read/954>:<br>• the same title and author;<br>• "בתוך: שירים ופזמונות לילדים", the collection it is in;<br>• the label "נחלת הכלל" (public domain);<br>• genre שירה;<br>• "פרטי מהדורת מקור: תל אביב: דביר, תשל"ג";<br>• the tag "שיר מולחן".<br>The heading and all eight verse lines occur verbatim in the page | Work page |
| Author | Wikidata Q359705, item revision 2557836005. Labels: en "Hayim Nahman Bialik", uk "Хаїм-Нахман Бялик", ru "Хаим Нахман Бялик", he "חיים נחמן ביאליק". Date of death 1934-07-04 | Wikidata |
| Source edition | `תל אביב: דביר, תשל"ג`, as Project Ben-Yehuda records it: Tel Aviv, Dvir, Hebrew year תשל"ג (5733). Its Gregorian equivalent, 1972–73, is a calendar conversion by Claude. **The printed edition was not seen** | Catalogue; work page |
| Date of the poem | **The source records none, and none is given here** | — |
| Content | A poem (Project Ben-Yehuda's genre: poetry): a heading and eight lines in two stanzas of four. **Quoted for identification only:** no translation, interpretation or historical claim is added | Record |

**Source URLs** (all retrieved 2026-10-30; public and unauthenticated, with the generic User-Agent `source-check/1.0` only):
- **Record (the exact bytes):** <https://raw.githubusercontent.com/projectbenyehuda/public_domain_dump/2026-03/txt/p89/m954.txt>, served as `text/plain; charset=utf-8`.
- **Licence:** <https://raw.githubusercontent.com/projectbenyehuda/public_domain_dump/2026-03/LICENSE>.
  - The release asset <https://github.com/projectbenyehuda/public_domain_dump/releases/download/2026-03/LICENSE> is byte-identical.
  - Both have Git blob `0b6b3f09001af2403a3ac77ad611aa764bceed1d`, the id GitHub lists at the tag.
- **Release:** <https://github.com/projectbenyehuda/public_domain_dump/releases/tag/2026-03>. Its ZIP archives (for example `txt.zip`, 261,935,354 bytes) were **not** downloaded; only the files above, at the tag.
- **Work page:** <https://benyehuda.org/read/954>.
- **Author:** <https://www.wikidata.org/wiki/Q359705>.

## 2. Rights

This is a research assessment following [RIGHTS_EVALUATION_TEMPLATE](../../research/RIGHTS_EVALUATION_TEMPLATE.md), not a legal determination.

**Upstream statements, verbatim:**
1. **The release's `LICENSE`** (stored in `source/`):

   > Public domain
   >
   > The data files in this repository are in the public domain, so you are free to make any use of them, and do not need to ask for permission.
   >
   > If you would like to give credit, please credit "Project Ben-Yehuda volunteers", and include a link to the site. We'd also love to hear about the uses you've made of this dump, as it encourages us to keep producing the dump. …
2. **The release's README:**

   > All these works are in the public domain, so you are free to make any use of them, and do not need to ask for permission.

   > If you *would like* to give credit, please credit "Project Ben-Yehuda volunteers", and include [a link to the site](https://benyehuda.org).
3. **The work page** labels this work "נחלת הכלל" (public domain).
4. **The record's own last line** credits Project Ben-Yehuda's volunteers as the producers of the text and gives the work's address, `https://benyehuda.org/read/954`.

**Established here:**
- the bytes, SHA-256 hashes and Git blob ids of the record and the licence;
- that the licence and the README at the tag say what is quoted, and that the release asset `LICENSE` equals the tagged file;
- that the work page carries the label and the lines.

**Recorded from a third party, not established here:** Wikidata's date of death of the author (1934-07-04). It is context, not a legal conclusion.

**Not established:**
- **The legal status of the poem itself in any jurisdiction.** The project relies on statements 1–3. No copyright term was researched from primary legal sources.
- **The 1972–73 source edition.** Whether its vowel points, punctuation or line layout come from the author or from an editor of that edition, and whether that matters legally. Statement 1 covers "the data files", and statement 3 classifies the work as public domain. The printed edition was not seen.
- **Who transcribed and pointed the digital text.** Project Ben-Yehuda credits its volunteers collectively.

**Rights basis [R]:**
- **The basis:** an explicit public-domain statement by the publisher of the exact digital file, at a pinned release, and a work-specific public-domain label on its site.
- **Its standing:** these are the publisher's statements, recorded as such. They are not a universal or independent legal conclusion of this project.
- **Policy:** D-074 prioritizes public-domain sources.
- **Checked for conflicts:** the README, the catalogue row and the work page. Nothing contradicting the statements was found.
- **Not a blocker** for an isolated, labelled, local demonstration. The open points above are listed for review (§9).

**Attribution:**
- **Not required** by the statements.
- **Recommended [R]:**
  - the author as the source gives him, חיים נחמן ביאליק, with Wikidata's label in the interface language;
  - "Project Ben-Yehuda volunteers", with links to <https://benyehuda.org> and <https://benyehuda.org/read/954>;
  - the release `2026-03` and the file path;
  - a statement that the text is shown as stored.
- **Not done:** the optional e-mail to the project about this use was **not sent**. Sending it would be the owner's choice.

**Uses (D-084, D-094).**
- **Requested here:**
  - local storage in this repository;
  - display in one isolated local demonstration.
- **Not requested:** public display and redistribution (there is no public deployment), lexical indexing, embeddings, RAG/LLM inference, AI model training and commercial use.

## 3. The selection

**The selection is the whole poem:** the heading and the eight verse lines. Only the separators and the credit line are not used.

**Quotation fidelity (task 021).** Every Hebrew word or phrase in this manifest is its source's exact code-point sequence, with the marks in the stored order. Nothing is normalized or retyped.
- The Text cells below are the UTF-8 decoding of their byte ranges. Each cell's bytes equal its range, and each stated hash matches.
- The bare letters listed in §4 and the code-point lists are notation, not quotations.

**Used lines, by byte offset in the record** (0-based, end exclusive, line feeds excluded):

| Line in the file | Bytes | Role | Text | SHA-256 of the range |
|---|---|---|---|---|
| 1 | 0–21 | Heading | קַן צִפּוֹר | `3ba81b213a1dd47ef2c86a57f45f7e645ebe6601997298e320f8f3ce335c78fc` |
| 7 | 28–55 | Stanza 1, line 1 | קֵן לַצִּפּוֹר | `faf0bba727422c44ca8080eb986a13562e29b977cc08108346db333e797e269b` |
| 11 | 59–87 | Stanza 1, line 2 | בֵּין הָעֵצִים, | `a933c0e9e83be445280f1572195420334b9bcfaba300d9f9471d414f4effa672` |
| 15 | 91–116 | Stanza 1, line 3 | וּבַקֵּן לָהּ | `908ec011c6e368f9502ad5ff15e8b386f49c74bb1ae562153b3d92f89e230b3c` |
| 19 | 120–152 | Stanza 1, line 4 | שָׁלֹשׁ בֵּיצִים. | `dcc7c1f83775a1fee31b8255597165e39ace49354d32e2153c65d346470201a2` |
| 25 | 160–189 | Stanza 2, line 1 | וּבְכָל-בֵּיצָה | `de5222b454e20eb4372b805f44a7af650dadc3cbdb454f54c19ae4a469c9da70` |
| 29 | 193–232 | Stanza 2, line 2 | – הַס, פֶּן תָּעִיר – | `6fc837414b7c452f2377422a236924962bca3ef25f9e9c9dd44cdb29a58d6bf8` |
| 33 | 236–255 | Stanza 2, line 3 | יָשֵׁן לוֹ | `447129ca37f80f1f10a3cbc4e21bc545d128614a0e533b9bc8bc914e8041a2f3` |
| 37 | 259–291 | Stanza 2, line 4 | אֶפְרוֹחַ זָעִיר. | `1290265772c4f30afc75e7b279f9d886f834baf90fe11b39e5c5aea09a00b858` |

**Not used:**
- line 2, one TAB after the heading;
- the empty lines;
- line 22, two spaces (bytes 155–157), which mark the stanza break;
- line 38, one space (bytes 292–293), after the last verse line;
- line 46 (bytes 301–482, SHA-256 `866ce1cc47677764e8cbded99cf9393ee00f4c253081e1314a9064153c6ff0bb`): the source's credit line, used only for attribution (§2).

**Segmentation, as the source encodes it:**
- Four LF characters separate consecutive verse lines, so three empty lines lie between them.
- Between the stanzas lie LF ×3, two spaces and LF ×3.
- The release's HTML version of the item (evidence only) has one `<blockquote><p>` per line and a `<br>` between the stanzas. That confirms the eight lines and the two stanzas.
  - Its outer document declares `lang="he" dir="rtl"`.
  - An embedded inner document declares `lang="en"`. That is an upstream markup artifact and is not used.
- The source's `txt_stripped` version, without points, is evidence only and is not used.

**Observed, neither interpreted nor corrected:**
- The heading has קַן with patah; the first verse line has קֵן with tsere.
- The heading's צִפּוֹר has no dagesh in צ; line 1's לַצִּפּוֹר has one.
- Between וּבְכָל and בֵּיצָה the source has HYPHEN-MINUS U+002D, not the Hebrew maqaf U+05BE. The credit line does use the maqaf, in בן־יהודה.
- Line 6 begins and ends with EN DASH U+2013, each separated from the words by a space.

**Extraction rules [R]** (for the later provider):
1. Verify the record's SHA-256 before anything else.
2. Split on LF and accept only this shape:
   - 46 lines, with text only on lines 1, 7, 11, 15, 19, 25, 29, 33, 37 and 46;
   - line 2 is one TAB, line 22 is two spaces, line 38 is one space, and every other line is empty;
   - line 46 begins with `את הטקסט[ים] לעיל` and ends with `https://benyehuda.org/read/954`.

   Refuse anything else.
3. Take every line exactly as stored:
   - no NFC, NFD or NFKC normalization and no reordering of marks (§4);
   - no stripping of points;
   - no maqaf for the hyphen and no change of the dashes;
   - no trimming, no added punctuation, and no harmonizing of קַן and קֵן.
4. The separators are structure, not text to display.

## 4. Characters, normalization and direction

**Characters** (`checks/hebrew-analysis.json` in the evidence):
- **The selection:** 9 lines, 133 code points, 33 distinct. It has 83 grapheme clusters, 43 of them distinct. By script: Hebrew 115, Common 18 (spaces and punctuation).
- **Letters:** 19 distinct, 65 occurrences, all with bidi class R. They are listed as bare letters, which is notation, not a quotation:

  א ב ה ו ז ח י כ ל ם ן ס ע פ צ ק ר ש ת: U+05D0, U+05D1, U+05D4, U+05D5, U+05D6, U+05D7, U+05D9, U+05DB, U+05DC, U+05DD, U+05DF, U+05E1, U+05E2, U+05E4, U+05E6, U+05E7, U+05E8, U+05E9, U+05EA. The final forms ם and ן occur.
- **Combining marks:** 9 distinct, 50 occurrences, all general category Mn with bidi class NSM:

  | Code point | Name | Count | Canonical combining class |
  |---|---|---|---|
  | U+05B0 | HEBREW POINT SHEVA | 2 | 10 |
  | U+05B4 | HEBREW POINT HIRIQ | 6 | 14 |
  | U+05B5 | HEBREW POINT TSERE | 7 | 15 |
  | U+05B6 | HEBREW POINT SEGOL | 2 | 16 |
  | U+05B7 | HEBREW POINT PATAH | 5 | 17 |
  | U+05B8 | HEBREW POINT QAMATS | 8 | 18 |
  | U+05B9 | HEBREW POINT HOLAM | 5 | 19 |
  | U+05BC | HEBREW POINT DAGESH OR MAPIQ | 12 | 21 |
  | U+05C1 | HEBREW POINT SHIN DOT | 3 | 24 |
- **Spaces and punctuation:** U+0020 SPACE ×11 (bidi WS), U+002C COMMA ×2 (CS), U+002E FULL STOP ×2 (CS), U+002D HYPHEN-MINUS ×1 (ES), U+2013 EN DASH ×2 (ON).
- **Marks per letter:** at most two.
  - 42 clusters have no mark (this count includes the spaces and punctuation), 32 have one and 9 have two.
  - The pairs are dagesh with a vowel, or shin dot with a vowel.
  - Cases a font must draw: vav with dagesh (וּ), vav with holam (וֹ), holam on a consonant (לֹ in שָׁלֹשׁ), dagesh in a final he (לָהּ), patah under a final ח (אֶפְרוֹחַ), and the shin dot with and without a vowel.
- **Absent:**
  - cantillation (U+0591–U+05AF);
  - meteg U+05BD, maqaf U+05BE, rafe U+05BF, sin dot U+05C2 and qamats qatan U+05C7;
  - the hataf vowels U+05B1–U+05B3, qubuts U+05BB and holam haser for vav U+05BA;
  - geresh, gershayim and sof pasuq;
  - the presentation forms U+FB1D–U+FB4F;
  - digits, Latin letters and mirrored characters;
  - bidi control characters (LRM, RLM, embeddings, overrides, isolates).

**Normalization: do not normalize.**
- The heading and line 8 are unchanged by NFC, NFD and NFKC. The other seven lines are not.
- **Nine clusters, seven of them distinct,** store DAGESH (ccc 21) or SHIN DOT (ccc 24) before the vowel (ccc 14–18). Canonical ordering puts the vowel first. NFC, NFD and NFKC change them identically:

  | Stored | After NFC | Occurrences |
  |---|---|---|
  | U+05E6 U+05BC U+05B4 | U+05E6 U+05B4 U+05BC | 1 |
  | U+05D1 U+05BC U+05B5 | U+05D1 U+05B5 U+05BC | 3 |
  | U+05E7 U+05BC U+05B5 | U+05E7 U+05B5 U+05BC | 1 |
  | U+05E4 U+05BC U+05B6 | U+05E4 U+05B6 U+05BC | 1 |
  | U+05EA U+05BC U+05B8 | U+05EA U+05B8 U+05BC | 1 |
  | U+05E9 U+05C1 U+05B8 | U+05E9 U+05B8 U+05C1 | 1 |
  | U+05E9 U+05C1 U+05B5 | U+05E9 U+05B5 U+05C1 | 1 |
- **Why it matters:** the two orders are canonically equivalent, so a conformant renderer should draw them alike. But the code points, the UTF-8 bytes and the hashes differ.
  - Any normalization by the provider, a browser check or a later import would break the byte identity.
  - Comparisons must use the stored string. A check that normalizes both sides would hide such a change.

**Language tag [R]: `he`.** Evidence:
- **IANA Language Subtag Registry** (File-Date 2026-09-17):
  - `he`: "Hebrew", Suppress-Script `Hebr`, so no script subtag is added;
  - `hbo`: "Ancient Hebrew".
- **The source:** Project Ben-Yehuda's HTML for the item declares `lang="he"` on its outer document.
- **Why not `hbo`:** the author died in 1934 according to Wikidata, so this is not Ancient Hebrew. That is Claude's reading.
- **The project:** UI_UX_GUIDELINES §4 maps `:lang(he)`, `:lang(hbo)` and `:lang(arc)` to the Hebrew stack.

**Direction: `dir="rtl"`.**
- **Unicode:** in `UnicodeData.txt` (Last-Modified 2026-09-01):
  - the letters are R and the marks NSM;
  - spaces are WS, comma and full stop CS, hyphen-minus ES and en dash ON;
  - there are no L, EN, AN or AL characters.
- **The lines:**
  - Every line's first strong character is R.
  - Line 6 starts with a neutral, the en dash.
  - Lines 2, 4 and 8 end with a neutral: a comma, a full stop and a full stop.
  - Lines 3 and 7 end with a combining mark.
- **The guideline:** UI_UX_GUIDELINES §21 puts Hebrew in `dir="rtl"` containers aligned to the start (right).

## 5. Fonts: what the sample needs

**Needed:**
- the 28 Hebrew code points above (19 letters and 9 marks), plus space, comma, full stop, hyphen-minus and en dash;
- mark positioning through OpenType: GPOS `mark` for script `hebr`, and `mkmk` or equivalent anchors where two marks meet one letter;
- no precomposed presentation forms, because the text has none.

**What this machine has.** Read-only cmap and layout inspection (`checks/font-inspect-hebrew.json`). No font was changed or installed:

| Font (file) | Hebrew code points of the selection | GPOS `hebr` with `mark` and `mkmk` |
|---|---|---|
| Times New Roman 7.12 (`times.ttf`) | 28 of 28 | Yes |
| Segoe UI, Arial, Tahoma, Microsoft Sans Serif, Courier New | 28 of 28 each | Yes |
| Palatino Linotype 5.03 (`pala.ttf`), Georgia 5.59 (`georgia.ttf`) | 0 of 28 | No |
| The app's self-hosted Noto Sans Coptic 2.004 and Noto Serif CJK TC 2.003 | 0 of 28 | No |

- **Not installed:** Iowan Old Style, Book Antiqua, Noto Serif, the guideline's Ezra SIL and Noto Serif Hebrew, and David, FrankRuehl, Miriam or Narkisim. This was checked in the font folders and the font registry (`checks/installed-fonts.txt`).
- **Today's reading stack:** it is `"Iowan Old Style", "Palatino Linotype", Palatino, "Book Antiqua", Georgia, "Noto Serif", "Times New Roman", serif`.
  - On this machine it would reach Times New Roman for the Hebrew letters and marks.
  - That is an expectation from the stack and the cmaps, **not observed**: no page was built. Task 022 set the specimen in Times New Roman directly, with a scoped rule, and observed it (§11). Task 023 replaced it with the self-hosted Noto Serif Hebrew (§12).
  - Times New Roman is not one of the guideline's candidates, and it would apply only on Windows.
- **For the specimen task [R]:**
  - one self-hosted OFL Hebrew font from UI_UX_GUIDELINES §4 (Ezra SIL or Noto Serif Hebrew), with its licence, behind `:lang(he)`. The choice belongs to that task (UX-04, delegated);
  - check it for the 33 code points and for mark positioning;
  - check through CDP that every letter and mark is drawn by it. A mark drawn from a different font than its letter would be misplaced;
  - **line height:** UI_UX_GUIDELINES §4 asks for about 1.9–2.0, and a size factor of about 1.1–1.15×, for pointed Hebrew *with cantillation*. This sample has no cantillation, but its vowel points below and holam and shin dot above still need room. Tune it there.

## 6. Bidi risks inside the localized LTR UI

This is an analysis by UAX #9 (the Unicode Bidirectional Algorithm, revision 52) and, for line breaks, UAX #14 (revision 57). **It was not observed in a browser** when this manifest was written. Task 022 checked it (§11).

1. **A missing `dir="rtl"`.** Text that inherits the page's LTR direction:
   - Line 2's comma and the full stops of lines 4 and 8 take the paragraph direction and appear at the right end, visually before the first word (rules N1 and N2: neutrals between R and the end of the paragraph take the embedding direction).
   - The lines align left.
   - Line 6's dashes land at both ends either way, so that line would not show the error.

   **[R]** `lang="he" dir="rtl"` on the container, with `text-align: start`.
2. **Hebrew inside LTR interface strings.** In en, uk and ru alike (Latin and Cyrillic are both L), the heading may appear in a page heading, a breadcrumb, a caption or a source line.
   - Example: "קַן צִפּוֹר · 8 lines". A digit after Hebrew counts as R when neutrals are resolved (N1). The separator joins the RTL run, and "8" is displayed to the left of the heading.
   - **[R]** Isolate the heading with `<bdi>`, or an element with `dir="rtl"`; HTML gives elements with a `dir` attribute `unicode-bidi: isolate`.
3. **Plain-text contexts cannot hold `<bdi>`:** the document `<title>`, `aria-label`, `title` tooltips and the clipboard.
   - **[R]** Either keep the Hebrew out of them, or wrap it at display time in FIRST STRONG ISOLATE U+2068 … POP DIRECTIONAL ISOLATE U+2069.
   - Such characters must **never** be written into the stored text.
4. **The source's credit line,** if it were shown, mixes Hebrew with:
   - a colon followed directly by a URL;
   - digits (954);
   - brackets, which are mirrored (`[ים]`);
   - the maqaf and a double space.

   Without its own LTR isolate, the URL's parts and the colon can reorder. **[R]** Do not display the line verbatim. Give a localized credit, with the URL as a link marked `dir="ltr"`.
5. **Line numbers,** if the specimen shows any:
   - They belong on the start (right) side (UI_UX_GUIDELINES §21 [R]).
   - Each goes in its own element, outside the Hebrew text node, so that a digit cannot pull a neighbouring neutral into its run. Line 6 begins with an en dash.
6. **Physical CSS:** left/right padding, margins, borders, alignment and physical utility classes do not flip inside an RTL block on an LTR page. **[R]** Use logical properties, for example `padding-inline-start` and `text-align: start`.
7. **Line breaking at narrow widths** (UAX #14, revision 57, 2026-09-01):
   - **The hyphen:** rule LB21a forbids a break after the hyphen only in "Hebrew + Hyphen + non-Hebrew". Between two Hebrew words, as in וּבְכָל-בֵּיצָה, a break after the hyphen is allowed. At 360 px or large text sizes the line may therefore wrap after the hyphen, so that וּבְכָל- ends one line and בֵּיצָה starts the next. That is legitimate wrapping, not a change of the text.
   - **The en dashes:** UAX #14 notes that spaced en dashes "– like this –" set off parenthetical text. With ordinary spaces, line 6 may wrap so that a dash stands alone at a line edge. Look at it; do not "fix" it in the text.
   - **Marks:** no break may separate a mark from its letter.
8. **`dir="auto"`** would resolve every line here to RTL, because the first strong character is R. A fragment with only spaces or punctuation would resolve to LTR. **[R]** An explicit `dir="rtl"` on the container.
9. **Fonts and normalization:** see §5 and §4.

**Numerals.** L10N-11 asks for correct numerals in RTL passages. This sample has **no digits**, so it cannot show that. A later sample, or a numbered UI element beside RTL text, would be needed. That is recorded here, not manufactured.

## 7. How the sample was chosen

- **Why Hebrew:**
  - L10N-11 and RDR-14 name pointed Hebrew.
  - UI_UX_GUIDELINES §4 has a Hebrew stack, and §21 names Hebrew first among the RTL scripts.
  - T-25 mentions Syriac or Kharoṣṭhī witnesses only "if included". None is prepared in this project.
  - Pointed Hebrew also exercises combining marks, which §21 says are verified in M05.
- **Why not a biblical text:** a Hebrew Bible verse would bring Phase 2 religious content (D-061) and invite relationships to John, which this task excludes. A secular poem is a pure script demonstration, as the Chinese sample is.
- **Why Project Ben-Yehuda:**
  - an explicit public-domain statement for the data files;
  - tagged, dated releases whose files carry Git blob ids;
  - a small, self-contained file per work;
  - a public-domain label on the work's own page.
- **Why this item:**
  - It is fully pointed and short: a heading and eight lines.
  - It has final letters, dagesh, vav with dagesh, dagesh in a final he and the shin dot. It has holam on a vav and on a consonant.
  - It has a comma and full stops at line ends, a line that starts and ends with a dash, and a hyphen between words.
  - It has no Latin, digits or brackets, so any bidi effect comes from its punctuation alone.
- **Looked at, not chosen** (same release, same author; `candidates/` in the evidence):
  - m209 (צִפֹּרֶת): longer;
  - m1348 (חַרְגֹּל): it also has "!" and "…";
  - m1422 (טַוַּס זְהָבִי): quotation marks and dialogue dashes.

  Only these four items were fetched. No wider survey was made.
- **Excluded sources not used:** SuttaCentral and Bilara.

## 8. Implementation proposal (one later bounded task; not done now)

**Done in task 022** (§11) and, for the font, in task 023 (§12). Task 022 first set an interim installed serif, as it required.

- **Page:**
  - an isolated page `/demo/hebrew`, reached from *Settings › Demonstrations* and labelled *Demonstration data*;
  - a byte-identical copy of the record in `wwwroot/demo/hebrew/`;
  - a provider with the SHA-256 gate and the strict shape check of §3.
- **Markup:**
  - one container `lang="he" dir="rtl" translate="no"` with the heading and the two stanzas, one element per line;
  - labels in the interface language around it, with the heading isolated wherever it appears in LTR text (§6).
- **Credit and source:**
  - the author as the source gives him;
  - "Project Ben-Yehuda volunteers", with links;
  - the release and the path;
  - the public-domain statement, quoted;
  - a download of the unmodified record.
- **Font:** one self-hosted OFL Hebrew font (§5).
- **Checks:**
  - the exact DOM text against the stored lines, with no normalization;
  - which font draws each letter and mark (CDP);
  - on pixels, that the terminal punctuation sits at the left end, in en, uk and ru;
  - the isolation cases of §6;
  - 360 to 1920 px, 200% and 400% zoom, and both themes;
  - the John reader regression and the API and source smoke.

## 9. Open points for review

1. **Rights:** the basis is the release's explicit public-domain statement and the work's public-domain label (§2). The copyright term and the contributions of the 1972–73 edition were not researched. Review may accept this basis or ask for more.
2. **Language tag:** `he` [R], not `hbo` (§4).
3. **Numerals:** not covered by this sample (§6). Task 022 checked only the interface's numeric labels beside the poem (§11).
4. **Cantillation:** not covered. UI_UX_GUIDELINES §4 expects it for Phase 2; it would need another sample.
5. **Font:** task 022 used an interim installed serif, as that task required. Task 023 replaced it with the self-hosted Noto Serif Hebrew 2.004 (§12).
6. **Notice to the project:** the optional e-mail to Project Ben-Yehuda was not sent.

## 10. Evidence summary (task 020)

In `data/verification/20261027-001/task-020/` (local, not committed):
- **Fetching:** `checks/fetch-public.js`, task 019's helper with only its first comment line changed. It sends only the User-Agent `source-check/1.0`.
  - `fetch-log.jsonl` in `source-meta/` and in `candidates/` records each request's status, size and SHA-256.
  - `source-meta/m954-txt-2018-01.txt` holds a 14-byte 404 body: the file entered the repository in 2018-08.
- **`source-meta/`:**
  - GitHub metadata: the repository, releases, tags, the tag object, the `master` ref, the commit, the tree at the tag, and the file's commit history;
  - the release's files: `LICENSE`, `README.md` and `VERSION` at the tag and as release assets, and `pseudocatalogue.csv` at the tag;
  - the item in other forms: the `2025-10` copy, the HTML and stripped versions, and the work page;
  - reference data: Wikidata Q359705, the IANA subtag registry, `UnicodeData.txt`, `Scripts.txt`, and UAX #9 and UAX #14 as served on 2026-10-30 (both dated 2026-09-01).
- **`candidates/`:** the four items fetched.
- **Checks:**
  - `hebrew-analysis.js` and its output `hebrew-analysis.json`: segmentation, byte ranges and hashes, code points, normalization, clusters and direction;
  - `selection-codepoints.json`;
  - `font-inspect.js`, task 019's script with Hebrew counts in place of Han, and its output `font-inspect-hebrew.json`;
  - `installed-fonts.txt`;
  - `link-check.txt`: the relative links in the changed docs.
- **Inventory:** the baseline and after-state Git status and hashes, `changed-files.txt`, `limitations.txt`, the Docker state before and after, `privacy-check.txt` and `smoke.txt` (the API and source smoke, 29/29).

**Reproduce:**
- **Hashes:** `sha256sum -c SHA256SUMS` in `source/`.
- **Blob ids:** `git hash-object --no-filters <file>` gives `2054693c…` for the record and `0b6b3f09…` for the licence. Compare them with <https://api.github.com/repos/projectbenyehuda/public_domain_dump/contents/txt/p89?ref=2026-03> and `…/contents/?ref=2026-03`.
- **The analysis:** `node hebrew-analysis.js <record> UnicodeData.txt Scripts.txt`.

## 11. The specimen (task 022, accepted)

**Review: accepted** as an isolated local RTL specimen with interim-font and coverage limits. Review read HebrewSpecimen, the provider, the Razor markup and the scoped CSS, and inspected the live page screenshots, all eight lines included. It compared the heading's and all eight lines' DOM code-point arrays with the raw file's selected lines: all exact, the non-canonical marks included. It confirmed `he`/`rtl` and the intended computed font stack, and its own `scripts/smoke.ps1` passed 29/29, all 879 John verses identical. The full browser matrix and the CDP platform-font, failure-state and pixel-control checks remain Claude's reported evidence, not independently repeated. Its interim font was replaced in task 023 (§12).

Task 022 renders this selection in one isolated page, `/demo/hebrew`, reached only from *Settings › Demonstrations* and labelled *Demonstration data* ([M05_PROGRESS §2.21](../../M05_PROGRESS.md#221-rtl-script-specimen-pointed-hebrew-run-20261027-001-task-022)). It follows §3's extraction rules and §6's recommendations. It deviates from §5 and §8 in one point, as the task required: an interim installed font, scoped to the specimen's own classes, instead of a self-hosted one behind `:lang(he)`.

**Files and code:**
- `frontend/ReligionTexts.Web/wwwroot/demo/hebrew/benyehuda-public_domain_dump-2026-03-txt-p89-m954.txt`: a byte-identical copy of `source/benyehuda-public_domain_dump-2026-03-txt-p89-m954.txt`.
- `Demonstration/HebrewDemoSampleProvider.cs`: the static file only, the SHA-256 gate first, then strict UTF-8.
- `Demonstration/HebrewSpecimen.cs`: the 46-line shape of §3, exactly. It keeps the heading and the eight lines as stored and refuses anything else.
- `Pages/HebrewDemo.razor`.
- One scoped rule in `wwwroot/css/app.css`.

**What is shown:**
- The heading and the eight lines appear in two stanzas, each line one plain text node, `lang="he" dir="rtl"`, aligned to the start (right).
- The line numbers are the page's labels, on the start side, outside the text.
- Wherever interface text quotes the heading or the author's name in Hebrew, it is isolated in `<bdi>` (§6.2). The document title and attributes hold no Hebrew (§6.3).
- The credit line is not shown; a localized credit with links replaces it (§6.4).
- No digit, Latin letter, bidi control or other character is added to the poem.

**Font (interim; superseded by task 023, §12):**
- The specimen uses `"Times New Roman", serif`, scoped to its own classes. On this machine it is the only font of the reading stack that covers the selection (§5).
- Chrome 156 on Windows 11 draws every letter, point, space and punctuation mark of the selection with it: 113 glyphs for the 133 code points.
- 12 of the 31 distinct pointed clusters come out as fewer glyphs than code points, because the font draws a letter and one point as one glyph. They are U+05D5 U+05B9, U+05D5 U+05BC, U+05D4 U+05BC, U+05E4 U+05BC and U+05E9 U+05C1, one glyph each, and the seven clusters of a letter with two points, two glyphs each. Which code points share a glyph is not recorded; CDP gives only the counts.
- The seven non-canonical clusters of §4 render pixel-identical to their NFC order.
- **Not portable:**
  - Times New Roman is not one of the guideline's fonts, and it is not served by the app;
  - other systems may draw another font;
  - only Chrome on Windows 11 was checked.

  A self-hosted OFL Hebrew font remains the recommendation of §5, as a separate step.

**Observed in the browser** (the predictions of §6):
- Without `dir="rtl"`, line 2's comma is drawn at the right end (a control in the test page only). With the page's markup, the commas and full stops are drawn at the left end.
- Without isolation, "8" in "heading · 8 lines" is drawn left of the Hebrew (control). With `<bdi>` it stays to the right.
- No verse line wrapped at 360–1920 px, reading sizes 16 and 28, or 200 % and 400 % zoom. The wrap after the hyphen and at the en dashes (§6.7) was therefore not observed.

**Still not covered:** numerals inside RTL text, and cantillation (§9). Only the interface's numeric labels beside the poem were checked.

## 12. Self-hosted font (task 023, accepted)

**Review: accepted** with the stated platform and coverage limits. Review read the report, the font provenance entries and the CSS. It downloaded the official release archive anonymously and matched the shipped Regular TTF and `OFL.txt` to its entries by SHA-256: both identical. It inspected the live Hebrew specimen's screenshot and all nine DOM strings, `he`/`rtl` and the computed font family, and its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The full browser matrix and the CDP and pixel comparisons remain Claude's reported evidence, not independently repeated.

Task 023 replaces §11's interim font with **Noto Serif Hebrew 2.004 Regular**, one of the two candidates of §5 and UI_UX_GUIDELINES §4 ([font register](../../fonts/README.md#noto-serif-hebrew-2004-regular), [M05_PROGRESS §2.22](../../M05_PROGRESS.md#222-pointed-hebrew-serif-font-run-20261027-001-task-023)).
- **The file:** the release `NotoSerifHebrew-v2.004` of `notofonts/hebrew`, archive entry `googlefonts/ttf/NotoSerifHebrew-Regular.ttf`, 77,536 bytes, unchanged, with the release's `OFL.txt`. It is served from `wwwroot/fonts/noto-serif-hebrew/`.
- **Coverage (cmap and layout, read-only):** all 33 code points of §4's selection, and GPOS `mark` and `mkmk` for `hebr`. This is what §5 asked to check.
- **Applied** only to the specimen's heading and lines, through `--rt-font-hebrew: "RT Noto Serif Hebrew", serif`. There is no `local()` source and no general `:lang(he)` rule (a deviation from §5's proposal, so that Hebrew quoted in interface lines keeps the UI font).
- **Unchanged:** the source file, its download, the extraction, the DOM strings, the bidi isolation, the stanzas, the reading sizes and the line height.

**Observed in Chrome 156 on Windows 11** (Noto Serif Hebrew is not installed there):
- **Font used:** every letter, point, space and punctuation mark of the heading and the eight lines is drawn from the served file: 133 glyphs for 133 code points.
- **Mark order:** the seven non-canonical clusters of §4 render exactly like their NFC order.
- **Layout:** no point is clipped at any tested width, zoom or reading size. No verse line wrapped, so §6.7's wraps remain unobserved.
- **Fallback:** if the file cannot be loaded (a MOCKED 404), the text stays exact in the browser's serif, here Times New Roman.

**Still not covered:** other browsers and systems, numerals inside RTL text, and cantillation (§9). The font maps the cantillation marks, but this sample cannot show them.
