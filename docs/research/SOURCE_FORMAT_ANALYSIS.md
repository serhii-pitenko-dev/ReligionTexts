# Source Format Analysis — Formats, Acquisition and Import Implications (M02, Prompt 02D)

**Research date:** 2026-10-23 (format facts verified in Prompts 02B, 02C and 02D on 2026-10-22/23 from actual files or API responses). **Status:** research findings for owner review. **No importer or domain model is designed here** (M03 and later). Recommendations are marked **[R]**.
Related: [LICENSING_ASSESSMENT.md](LICENSING_ASSESSMENT.md) · [LANGUAGE_COVERAGE.md](LANGUAGE_COVERAGE.md) · [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) · [BUDDHIST_PARALLELS.md](BUDDHIST_PARALLELS.md) · [REQUIREMENTS IMP-01, IMP-04, IMP-08, IMP-10, IMP-11, TXH-02, RDR-24](../REQUIREMENTS.md)

## 1. Overview of MVP source formats

| Source | Format and encoding | Unit of retrieval | Locator / passage ID | Edition or witness ID | Version and checksum anchors |
|---|---|---|---|---|---|
| NTVMR transcriptions (C1) | TEI XML (`teiraw`), UTF-8 | HTTP GET per witness and passage range | `ab@n` = `B04K8V12` **or** `John.8.12` (both seen); `xml:id` `John.8.12.P480.I1` (page ID) | `docID` (P66 = 10066, 01 = 20001) and GA number | `versionHash` / `history` parameters (format not yet inspected); SHA-256 of the response |
| NTVMR metadata (C2) | JSON | Per `docID` | — | `docID`, GA number, `primaryName` | SHA-256 |
| CNTR (C3) | Plain text "MES", one verse per line | File per witness (`class 1/P66.txt`) | `BBCCCVVV` (`43008012` = John 8:12) | File name = witness siglum | Git commit SHA |
| SBLGNT (C4) | TXT (`John 8:12<TAB>text`) and XML per book; apparatus TXT/XML | File per book | `John 8:12` | Edition = SBLGNT | Git commit SHA |
| RP2018 (C5) | CSV (`chapter,verse,text`), TEI XML, Beta code | File per book (`JOH.csv`) | `7,52` (+ book from file name) | Edition = RP2018 | Git commit SHA |
| eBible (C6–C8) | **USFX XML** (schema `https://eBible.org/usfx.xsd`), USFM; UTF-8 with BOM | Zip per translation | Milestones `<c id="8"/>`, `<v id="52" bcv="JHN.7.52"/>` … `<ve/>` | `translationId` (`ukr1871`) | Zip SHA-256, `Last-Modified`, catalogue `UpdateDate`; **PGP `signature.txt.asc` + `keys.asc` in the package** |
| Coptic SCRIPTORIUM Thomas (C9) | TEI XML (EpiDoc), UTF-8 | One file | `div1 n="0"…"114"` (prologue, sayings) with page and line breaks | Manuscript NHAM.02 (NHC II), CTS URN `urn:cts:copticLit:nh.thomas.NHAM02:0-114` | TEI revision (6.2.0), Git commit SHA |
| Mattison Thomas (C10) | HTML | One page | Headings "Prologue", "Saying N: ⟨title⟩" | — | SHA-256 + timestamp (no version) |
| VRI (B2) | TEI.2-style XML, **UTF-16** | File per book (`romn/s0201m.mul.xml` = MN 1–50) | `<p rend="bodytext" n="105">` paragraph numbers; page breaks `<pb ed="M" n="1.0070"/>` (also `ed="V"`, `ed="T"`) | Edition = Chaṭṭha Saṅgāyana (VRI); page breaks for the Myanmar, VRI and Thai editions | Git commit SHA |
| PTS on GRETIL (B1) | HTML, UTF-8 | File per volume part (`majjn1ou.htm`) | `[page 056]` markers + printed line breaks | Edition = PTS (ed. Trenckner 1888) | `Last-Modified`, SHA-256 |
| BJT/SLTP on GRETIL (B3) | HTML, UTF-8 | File per volume part (`majjhi1u.htm`) | `[BJT Page 134]`, `[PTS Page 055]`, numbered paragraphs | Edition = Buddha Jayanti (SLTP input) | `Last-Modified`, SHA-256 |
| tipitaka.lk (B4) | JSON; Pali in **Sinhala script** | File per book part (`mn-1.json`) | `pages[].pageNum` (BJT page), `entries[]` `{type, text, level}`, `footnotes[]` | Edition = BJT (proofread by tipitaka.lk) | Git commit SHA |
| CBETA (B5) | TEI P5 XML (`T/T01/T01n0026.xml`, 6.9 MB, UTF-8) **or** API JSON with an HTML string per fascicle | File per text, or API call per fascicle (`juans?work=T0026&juan=24`) | Taishō line IDs `T01n0026_p0582b08` (canon, volume, text no., page, register a–c, line) | Edition sigla 【大】 (Taishō base), 【宋】【元】【明】【聖】【CB】 … | Git commit SHA (XML) or API data version `2026R2` (API); SHA-256 |
| Bingenheimer catalogue (B6) | XML (`<comcat>` + TEI header) | One zip | `<cluster>` of `<text>` IDs (`M010`, `Zho098`, `Ze12.01`) | Catalogue version 3.0 | Zip SHA-256 `a5b7bd76…` |

## 2. Witness markup and corrections (Christianity)

**NTVMR TEI** (verified on P66, P75, 01, 02, 03, 04, 05, 019, 032, 044):
- **Words:** `<w>`. Nomina sacra are marked `<abbr type="nomSac">`.
- **Scribal corrections:**
  - `<app><rdg type="orig" hand="firsthand">…</rdg><rdg type="corr" hand="corrector|corrector2">…</rdg></app>`.
  - An `app` can wrap **several words**. It can also change word order: P66 John 7:52 changes "εκ της γαλιλαιας ο προφητης" to "προφητης εκ της γαλιλαιας".
  - Word counts and comparisons must state the **reading layer**: first hand or corrected (CHRISTIAN_VARIANTS §5.4).
- **Damage:** `<gap reason="lacuna|illegible" unit="char" extent="…">`.
- **Editorial restoration:** `<supplied>`, which is **not** witness evidence (RDR-24). `<unclear>` also occurs.
- **"No data" semantics:** one empty `<gap reason=""/>` per requested verse means no published transcription. It is **not** absence.
- **Empty verse containers** (`<ab n="…"/>`) with the neighbouring verses on the same page support *absent where corresponding text survives* (TXH-02).
- **Full-page view** (`fullPage=true`): `<pb n="228r">`, `<cb n="1">`, and `div type="incipit"` / `"explicit"` for book ends.

**CNTR MES codes:**

| Code | Meaning |
|---|---|
| `+` / `-` | Verse present / absent |
| `\` `\|` `/` | Page, column and line break |
| `%` | Damaged character |
| `^` | Missing character |
| `~` | Supplied word |
| `=` | Nomina sacra |
| `x{…}` | Uncorrected original |

**Editions:**
- SBLGNT marks doubtful passages with `⟦ ⟧`, and apparatus positions with `⸀ ⸂ ⸃`. These are editorial signs.
- RP2018 marks paragraphs with `¶`.

## 3. Pali sources (Buddhism)

| Aspect | VRI | PTS (GRETIL) | BJT/SLTP (GRETIL) | tipitaka.lk |
|---|---|---|---|---|
| Script | Roman (the `romn` folder; 15 scripts available) | Roman | Roman | **Sinhala** |
| Structure | `<p rend="subhead">` sections (e.g. *Dhammānupassanā saccapabbaṃ*), `<p rend="bodytext" n>` paragraphs, `<hi rend="paranum">` | Printed layout, page markers, line breaks; the "pu" variant is plain floating text | Headings ("1.1.10 Satipaṭṭhānasuttaṃ"), numbered paragraphs, BJT/PTS page markers | `entries` typed `heading`, `paragraph`, `gatha`, `centered`, `unindented` |
| Variants | Inline `<note>` | Not in the MN file ("Various Readings … not included"). SN V includes manuscript notes (S1–3, B1–2) | Numbered footnotes with sigla *syā*, PTS, *sī.1*, *sī.2*, *machasaṃ* | `footnotes[]` with sigla (Sinhala) |
| Abbreviation of repeats | Full in places; *pe* elsewhere | Heavy PTS abbreviation ("…pe…", "dh. dh.") | *pe* | *pe* |
| MN 10 locator | Paragraphs 105–138 | MN I 55–63 | BJT pp. 134–154 | Page 134 ff. in `mn-1.json` |
| MN 10 truths section | **Expanded** | Short | Short | Not checked |

**Import implications:**
- **There are no sentence-level IDs.** A derived segmentation is needed: paragraph → sentence, anchored to the edition locator. Record the method version (IMP-08).
- **Do not "expand" *pe* abbreviations in the source text.** Any expansion is derived data, kept separately.
- **Edition differences are real data** (E1), so each edition is stored as its own text version.
- **Sinhala-script text** (tipitaka.lk) would need transliteration for Roman-script readers. That is derived data, and the source's NoDerivatives terms restrict sharing it (LICENSING_ASSESSMENT B4).

## 4. Chinese sources (Buddhism)

**CBETA TEI P5** (`T01n0026.xml`):
- The header declares witnesses for the apparatus (`<witness xml:id="wit1">【宋】</witness>` …), character declarations (`<char xml:id="CB00006">` …) and punctuation responsibility (`<punctuation resp="#resp1">新式標點`).
- `availability`: "Available for non-commercial use when distributed with this header intact."

**CBETA API HTML (fascicle 24):**
- **Lines:** `<span class="lb" id="T01n0026_p0582b08">`.
- **Text runs:** `<span class="t" l="0582b08" w="1">`.
- **CBETA punctuation:** `<span class="pc">`.
- **Notes:** `<a class="noteAnchor" href="#n0584001">` linked to `div class='footnote'` entries in the `id='back'` section.
- **The Taishō apparatus** includes variant readings (e.g. `調【大】，掉【元】【明】`), Pali equivalents (`拘樓瘦【大】，～Kurūsu.`) and the Taishō editors' parallel notes (`～M. 10. Satipaṭṭhāna sutta., [No. 125(12.1)]`).
- No CBETA private-character markup appeared in fascicle 24. The XML declares CBETA characters, so other texts may need gaiji handling.

**Import implications:**
- **Taishō lines are physical lines.** Sentences cross line boundaries (e.g. "觀身如身" split across 582b19/20).
- Keep line IDs as locators. Derive sentence segments from CBETA's punctuation, recorded as **CBETA's editorial punctuation**, not part of the Taishō text.
- Store apparatus notes as **edition-variant records** with sigla. Store the Pali-parallel notes as **scholarly evidence for parallels**.
- Keep the CBETA statement and version information with any redistributed text.

## 5. Passage identifiers and crosswalks

| Text | Identifiers seen | Crosswalk |
|---|---|---|
| John 8:12 | osisRef `John.8.12`; NTVMR `B04K8V12` / `John.8.12`; CNTR `43008012`; USFM/USFX `JHN 8:12` / `JHN.8.12`; SBLGNT `John 8:12`; RP `8,12` in `JOH.csv` | Deterministic mapping table (verified on 7:52–8:12 and Mark 16:6–20). Versification beyond these passages not checked |
| Thomas, saying 77 | TEI `div1 n="77"`; Mattison "Saying 77" | Number-based; prologue = 0 |
| MN 10 | PTS MN I 55–63; VRI para 105–138; BJT p. 134 ff.; tipitaka.lk page 134 | **No common segment scheme.** Section-level manual alignment (BUDDHIST_PARALLELS §3.2) |
| MA 98 | Taishō `T01n0026_p0582b08`–`p0584b28`; heading "（九八）念處經"; catalogue `Zho098` | Within-Chinese: deterministic by Taishō line |
| MN 10 ↔ MA 98 | Taishō note "～M. 10."; catalogue cluster; Anālayo & Bucknell | Relation at **text level**. Section correspondences are **manual** |

## 6. Alignment limitations

- **Verse-level** (Gospels): reliable across witnesses, editions and translations for the checked passages. Empty verse containers and "no data" placeholders need the distinct handling described in §2.
- **Section-level only** (Pali ↔ Chinese): no source aligns sentences. Some sections exist in only one version (MA 98's extra body exercises; MN 10's aggregates and truths). They are recorded as *no corresponding section*, never as omissions (TXH-03).
- **Order differences:** breathing comes first in MN 10 but later in MA 98. Alignment must not assume monotonic order.
- **Translations:**
  - eBible texts align by verse.
  - Ṭhānissaro (HTML) and Barkovskyi (PDF) need manual or semi-automatic segmentation. The result is recorded as *manual*, with its method.
  - The Mattison translation aligns by saying.

## 7. Historical coverage metadata

- **Christianity:** the NTVMR metadata API gives INTF dates (century labels with year ranges), holdings, contents and leaf counts (JSON). Coverage per passage is inferred from transcriptions (§2).
- **Buddhism:**
  - No machine-readable manuscript coverage was found for the Pali or Chinese witnesses used.
  - Edition headers give edition and digitization dates: Trenckner 1888; Dhammakaya input 1989–1996; SLTP input 1991–1994; CBETA release 2026R2.
  - Manuscript-level data (Gāndhārī, SHT) is catalogue-only (BUDDHIST_SOURCES).

## 8. Provenance and versioning

| Mechanism | Sources |
|---|---|
| Git commit SHA | CNTR, SBLGNT, RP2018, Coptic SCRIPTORIUM, VRI (`05d5d3c`), tipitaka.lk (`4fe56eb`), CBETA XML (`dbdea41`) |
| API version or data release | NTVMR `versionHash`/`history` (to inspect); CBETA API `2026R2` |
| HTTP `Last-Modified` | GRETIL files, eBible zips (rebuilt often) |
| Embedded signatures | eBible `signature.txt.asc` + `keys.asc` |
| Header licence text | NTVMR, CBETA, GRETIL, Coptic SCRIPTORIUM, Bingenheimer |
| SHA-256 values recorded in research | MN 10 PTS `ca14551a…`; BJT `68de54a6…`; tipitaka.lk `mn-1.json` `2626908e…`; CBETA API fasc. 24 `b2a3e236…`; catalogue zip `a5b7bd76…`; `ukr1871_usfx.zip` `682da4ea…` |

## 9. What a future .NET importer must handle (requirements, not a design)

1. **Formats:**
   - TEI XML (NTVMR, CBETA, Coptic SCRIPTORIUM, VRI TEI.2);
   - USFX/USFM;
   - CSV;
   - plain-text MES;
   - JSON (CBETA API, tipitaka.lk);
   - HTML (GRETIL, Access to Insight, gospels.net);
   - PDF only through manual preparation.
2. **Encodings:**
   - UTF-8 with and without BOM;
   - **UTF-16** (VRI);
   - legacy encodings on excluded sites (windows-1251 on theravada.ru).
   - Normalize nothing in the stored source text (source integrity). Unicode normalization is applied only to derived search data.
3. **Scripts:** Greek (with combining marks), Coptic, Roman Pali with diacritics, **Sinhala**, Han characters (including CBETA-declared characters).
4. **Reading layers and editorial markup:**
   - first hand against corrections;
   - supplied and unclear text;
   - gaps with reason and extent;
   - "no data" placeholders;
   - editorial signs (`⟦ ⟧`);
   - editorial punctuation (CBETA);
   - editorial titles (Mattison sayings).
5. **Identifiers:**
   - multiple verse-label conventions in one source (NTVMR);
   - physical locators (page, line, register);
   - derived segment IDs for Pali and Chinese.
6. **Variants:** per-edition apparatus with sigla (Taishō, BJT, VRI notes, SBLGNT apparatus). Variant **coverage differs by dataset**, so an absent note is not agreement (D-072).
7. **Acquisition etiquette:**
   - send a `Referer` to the CBETA API;
   - respect NTVMR's robots.txt and contact the INTF;
   - throttle;
   - store raw responses and their hashes (IMP-04);
   - pin commits.
8. **Rights metadata per text version:** the four D-074 permissions, plus the conditions in LICENSING_ASSESSMENT (attribution strings, non-commercial, share-alike, verbatim-only, CBETA statement) (LIB-13, SEC-04).
9. **Excluded sources (D-076):** the importer configuration should reject SuttaCentral/Bilara URLs and known mirrors.
