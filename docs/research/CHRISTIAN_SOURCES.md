# Christianity Sources — Repository Catalogue (M02, Prompt 02B)

**Research date:** 2026-10-22 · **Status:** research findings for owner review. These are **not approved decisions**. Recommendations are marked **[R]**.
Related: [CHRISTIAN_WITNESSES.md](CHRISTIAN_WITNESSES.md) · [CHRISTIAN_VARIANTS.md](CHRISTIAN_VARIANTS.md) (contains the **Recommended Christianity MVP Dataset**) · [DECISIONS D-059, D-063, D-064, D-066, D-072, D-074](../DECISIONS.md)

## 1. Summary

- **A legally usable, machine-readable witness dataset exists.** The INTF's **NTVMR transcript API** returns TEI transcriptions of individual Greek manuscripts (for example P66, P75, Codex Sinaiticus 01, Vaticanus 03, Bezae 05). Each TEI header states **CC BY 4.0, © INTF**. The data was retrieved live and analyzed for this report.
- **An independent second transcription source exists.** The **CNTR transcriptions** on GitHub cover 130 early witnesses under **CC BY-SA 4.0**, in a plain-text encoding with explicit codes for "verse absent" and lacunae.
- **Openly licensed editions:** SBLGNT (**CC BY 4.0**), Robinson–Pierpont 2018 Byzantine text (**public domain**), STEPBible TAGNT (**CC BY 4.0**, with a maintainer request not to redistribute the raw files).
- **Public-domain translations in en/uk/ru:** World English Bible, Russian Synodal (1876), Ukrainian Kulish/Puluj (1905), all from eBible.org as USFM/USFX packages.
- **Non-canonical:** the **Gospel of Thomas** in Coptic (Nag Hammadi Codex II) is available as annotated TEI from Coptic SCRIPTORIUM (**CC BY 4.0**). Public-domain English translations of Thomas, Mary, Peter and Judas exist on gospels.net (HTML only).
- **Blockers:**
  - The IGNTP/ITSEE server (Birmingham) refused connections on 2026-10-22.
  - No general NTVMR API terms page was found.
  - No openly licensed, machine-readable Greek text was verified for the Thomas, Mary or Peter fragments, nor any Coptic text for Mary or Judas.
  - No ancient Syriac text was verified.

## 2. Legend

**Availability category** (per Prompt 02B §2):

| Code | Meaning |
|---|---|
| **VD** | Verified downloadable machine-readable text: retrieved, or the download was confirmed, on the research date |
| **IW** | Text available only in an interactive website or HTML pages (no structured bulk download) |
| **IMG** | Manuscript images without usable transcription |
| **META** | Bibliographic or catalogue metadata only |
| **UNV** | Unverified or inaccessible |

**Verification level:**

| Code | Meaning |
|---|---|
| **V** | Verified live on 2026-10-22 (pages, license files or data retrieved) |
| **VA** | Verified from an Internet Archive snapshot only; the live site was not reachable |
| **RS** | Reported in search results or secondary sources; not independently confirmed |

**D-074 license assessment:** four permissions are assessed separately.

| Permission | Meaning |
|---|---|
| **AI** | AI processing (embeddings, analysis, derived data) |
| **ST** | Local storage |
| **PD** | Public display (future multi-user deployment, D-054) |
| **RD** | Redistribution of the data or derived datasets |

Values: ✓ allowed · ✓* allowed with conditions · ✗ not allowed · ? unclear. This is research-level reading of license texts, not legal advice.

## 3. Catalogue overview

| ID | Source | Content | Lang. | Avail. | Format | License | D-074 class | Ingestion feasibility |
|---|---|---|---|---|---|---|---|---|
| S-01 | NTVMR transcript API (INTF Münster) | Transcriptions of individual Greek NT manuscripts | grc | **VD** (V) | TEI XML (`teiraw`), plaintext, HTML | **CC BY 4.0** (per TEI header) | Priority | **High** |
| S-02 | NTVMR metadata API (INTF) | Manuscript catalogue: dates, holdings, contents | — | **VD** (V) | JSON/XML | © INTF; reuse terms not stated | Catalogue data | High |
| S-03 | CNTR transcriptions (GitHub) | 130 early witnesses + 5 critical texts | grc | **VD** (V) | Plain text (MES) | **CC BY-SA 4.0** | Individual review | **High** |
| S-04 | Codex Sinaiticus Project | Full XML transcription of Codex Sinaiticus (OT+NT) | grc | **VD** (V, download confirmed by HEAD) | Custom XML (not fully TEI) | **CC BY-NC-SA 3.0** | Individual review | Medium |
| S-05 | IGNTP / ITSEE (Birmingham) | John transcriptions (Greek, Latin, Coptic) + apparatus | grc, lat, cop | **UNV** (live refused; VA) | TEI XML (zips) | CC BY 4.0 (VA); older deposits CC BY-NC-SA | Individual review | Unknown until reachable |
| S-06 | SBLGNT (Faithlife GitHub) | Critical edition (ed. M. W. Holmes) + apparatus | grc | **VD** (V) | TXT, XML per book | **CC BY 4.0** | Priority | **High** |
| S-07 | Robinson–Pierpont 2018 (byztxt GitHub) | Byzantine textform edition | grc | **VD** (V) | Beta code, CSV, TEI XML | **Public domain (Unlicense)** | Priority | **High** |
| S-08 | STEPBible-Data TAGNT | Amalgamated editions + variants + lexicons | grc, en | **VD** (V, partial range) | Tab-delimited TXT | **CC BY 4.0** + maintainer requests | Priority (honor requests) | Medium–High |
| S-09 | Nestle 1904 (biblicalhumanities) | 1904 edition + morphology | grc | **VD** (V) | XML, CSV | Text PD (RS); morphology **CC0** (V) | Priority | High |
| S-10 | Tischendorf 8th (morphgnt) | 1869–72 edition + morphology | grc | **VD** (V) | TXT, OSIS | Text PD by age; **digital data license not stated** | Unclear rights: catalogue only | — |
| S-11 | OpenGNT (eliranwong) | NA-equivalent base text + mixed resources | grc, en | VD (V) | CSV etc. | CC BY-SA 4.0 + third-party "All Rights Reserved" parts | Individual review: exclude by default | Low |
| S-12 | eBible.org | Translations and ancient versions (catalogue CSV + packages) | en, ru, uk, lat, cop, grc | **VD** (V) | USFM/USFX zips, HTML | Per translation (catalogue + copyright pages) | Mostly priority (PD) | **High** |
| S-13 | Coptic SCRIPTORIUM | Gospel of Thomas (NHC II), annotated | cop | **VD** (V) | TEI (EpiDoc), PAULA, ANNIS | **CC BY 4.0** (TEI header) | Priority | **High** |
| S-14 | gospels.net (Mark M. Mattison) | English translations of Thomas, Mary, Peter, Judas | en | **IW** (V) | HTML pages | **Public domain dedication** | Priority | Medium (HTML parsing) |
| S-15 | CSNTM | Manuscript images | — | **IMG** (V) | Images | Restrictive (permission needed) | External links only | — |
| S-16 | Image archives (DigiVatLib, Codex Sinaiticus viewer, NTVMR workspace) | Manuscript images | — | **IMG** (V, reachable) | Viewers | Per institution | External links only (D-066) | — |
| S-17 | NASSCAL e-Clavis / Manuscripta Apocryphorum | Catalogue of apocrypha and their manuscripts | — | **META** (V) | HTML | Website © | Metadata reference | — |
| S-18 | papyri.info (DCLP) | Literary papyri (possibly Gospel fragments) | grc | **UNV** | EpiDoc (in general) | Not checked | — | — |
| S-19 | NA28 / UBS5 / ECM (printed critical editions) | Standard critical text and apparatus | grc | **META** | Print / licensed software | Copyright, not openly licensed | Not ingestible | — |

## 4. Detailed entries

### S-01 · NTVMR transcript API (Institut für Neutestamentliche Textforschung, Münster)
- **URLs (V):**
  - API index: <https://ntvmr.uni-muenster.de/community/vmr/api/>
  - Endpoint documentation: <https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/>
- **Request pattern (V):** `GET https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID={docID}&indexContent={osisRef or range}&format=teiraw&joinParts=true`. Verse ranges such as `John.7.52-John.8.12` work. Example (P66): <https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10066&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true>
- **Documented parameters (V):**

| Parameter | Purpose |
|---|---|
| `docID` / `gaNum` | Manuscript, as INTF docID or Gregory–Aland number |
| `indexContent` | Passage, as an osisRef |
| `format` | `tei`, `teiraw`, `htmlfragment`, `html`, `plaintext`, `transtext[_nounclear][_nosupplied][_nopunct][_noaccents]`, `wce`, `chapterimp`, `download` |
| `userName` | Default `PUBLISHED` |
| `versionHash`, `history` | Reproducibility: retrieve a specific version, or the version history |
| `fullPage` | Return the whole page or pages containing the passage |
| `joinParts` | Merge fragments that span pages |
| `includeEmpty`, `filterNoise`, `getCopyright` | Further options (`getCopyright=true` returned an empty body on the research date) |

- **docID convention (V, by use):** papyri `1xxxx` (P66 = 10066), majuscules `2xxxx` (01 = 20001, 03 = 20003).
- **Data model observed (V):**
  - Verses are `<ab n="B04K8V12">` (John = book `04` in INTF numbering) or `<ab n="John.8.12">`. The `xml:id` carries a page ID (for example `John.8.12.P480.I1`).
  - Words are `<w>`; scribal corrections are `<app><rdg type="orig" hand="firsthand">…<rdg type="corr" hand="corrector">`.
  - Abbreviations, nomina sacra: `<abbr type="nomSac">`.
  - Lacunae and illegibility: `<gap reason="lacuna|illegible" unit="char" extent="…">`. Editorial restoration: `<supplied>`.
  - With `fullPage=true`: page and column breaks `<pb n="228r">` / `<cb n="1">`, and book end and start markers (`div type="explicit"` / `"incipit"`).
- **Important semantics (V):**
  - When a manuscript's transcription has **no data** for a requested verse, the response contains **one `<gap reason=""/>` placeholder per verse**. This means "no published transcription", **not** a lacuna.
  - Control test: W (032) and L (019) returned such placeholders even for John 9:1, which they physically contain. There is no published John transcription for them as of 2026-10-22.
- **License (V):** every retrieved TEI header contains `(C) 2026 Institut für Neutestamentliche Textforschung. This work is licensed under a Creative Commons Attribution 4.0 … License` (link to <https://creativecommons.org/licenses/by/4.0/>). **No general API terms-of-use page was found.**
- **Coverage verified (V):**

| Passage | Witnesses with published transcriptions |
|---|---|
| John 7:52–8:12 | P66, P75, 01, 03, 05 |
| Mark 16:6–20 | 01, 02, 03, 04, 05, 019, 032, 044 |
| John 18:31–33 | P52 |
| Mark 6:16–17 | P45 |

Not published for John: 019, 032. No data for John 7:52–8:12: 02, 04 (lacuna regions; see CHRISTIAN_VARIANTS).
- **D-074:** AI ✓* · ST ✓* · PD ✓* · RD ✓*. Each requires attribution to the INTF and the CC BY 4.0 notice, plus change notes. Before automated bulk retrieval, contact the INTF out of courtesy, because no API usage policy was found.
- **Correction (V, 2026-10-23, Prompt 02D):** <https://ntvmr.uni-muenster.de/robots.txt> sets `Disallow: /community/vmr/api/` and `Crawl-delay: 10` for all user agents. It explains: "The web-service API is not for search-engine crawling … Bulk data consumers: please contact the INTF, or use the documented exports rather than walking the API." Contacting the INTF before automated retrieval is therefore **requested by the site**, not just a courtesy. See [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) C1.
- **Feasibility: High.** Documented HTTP API, standard TEI, verse-level IDs, version hashes for reproducibility. **[R]** Throttle requests, store raw responses with their SHA-256, record `versionHash`, and keep the license text from each header.

### S-02 · NTVMR metadata API (INTF)
- **URLs (V):**
  - <https://ntvmr.uni-muenster.de/community/vmr/api/metadata/manuscript/get/>, e.g. `?docID=10066&format=json&detail=3`
  - Catalogue search: <https://ntvmr.uni-muenster.de/community/vmr/api/metadata/liste/search/>
- **Content (V):** primary name and GA number, `originYear` (century label plus `early`/`late` years), holding institution(s), shelf number, content overview, leaves, line counts, dimensions.
- **License:** not stated in the JSON response. **[R]** Store it as factual catalogue data with attribution "INTF Liste via NTVMR". Ask the INTF before republishing in bulk.

### S-03 · CNTR transcriptions (Center for New Testament Restoration, Alan Bunning)
- **URLs (V):**
  - Repository: <https://github.com/Center-for-New-Testament-Restoration/transcriptions> (branch `main`, pushed 2026-10-01)
  - License overview: <https://greekcntr.org/resources/>
- **Content (V):**
  - `class 1/`: 130 files, one per witness, including **P45, P52, P66, P75, 01, 02, 03, 04, 05, 032** and many papyri. File sizes range from 1 KB (P52) to 1.5 MB (01).
  - `class 2/`: 48 small files. `class 3/`: 13 files with other early texts (for example `Iren.txt`, a 3 KB papyrus fragment).
  - `critical texts/`: KJTR, RP, SR, ST and WH.
- **Format (V):** "Manuscript Encoding Specification" (MES), with an ANTLR grammar (`MES.g4`) in the repository.
  - One line per verse, starting with an 8-digit reference `BBCCCVVV` (`43008012` = John 8:12).
  - Codes: `\` page break, `|` column break, `/` line break, `%` damaged character, `^` missing character, `~` supplied word, `=` nomina sacra, `x{…}` uncorrected original, `[ ]` questionable text, **`+` verse present, `-` verse absent**, `&`/`*` remnants in lacuna.
- **License (V):** README: "Copyright © 2020-2026 by Alan Bunning. All rights reserved. Released under the Creative Commons Attribution-ShareAlike 4.0 International License (CC BY-SA 4.0)". `LICENSE.md` contains CC BY-SA 4.0. The CNTR's own Greek texts (SR, BHP, KJTR) are separate repositories under **CC BY 4.0** (V, greekcntr.org/resources; e.g. <https://github.com/Center-for-New-Testament-Restoration/SR>).
- **D-074:** AI ✓* · ST ✓ · PD ✓* (attribution to Alan Bunning and the CNTR, with changes indicated) · RD ✓* (adapted data must stay under CC BY-SA 4.0). Pull requests are not accepted, because the files are generated from the CNTR database.
- **Feasibility: High.** Simple line format. **[R]** Pin the Git commit SHA. Use the source as a **second, independent transcription** to cross-check S-01.

### S-04 · Codex Sinaiticus Project (British Library, Leipzig, St Catherine's, National Library of Russia)
- **URLs (V):**
  - Page: <https://www.codexsinaiticus.org/en/project/transcription_download.aspx>
  - File: <https://www.codexsinaiticus.org/download/FINAL_TRANSCRIPTION_version104.xml.zip>. HEAD on 2026-10-22: 200 OK, 4,631,660 bytes, Last-Modified 2016-10-17.
  - XML specification: <https://www.codexsinaiticus.org/download/XMLspecs_sinaiticus.pdf>
- **Content (V, page text):** the full electronic transcription of the codex, version 1.04 (25.3.2014). About 28 million characters (28.8 MB uncompressed). The page says the XML "is not fully TEI-compatible" (transcription wrapped in `<egXML>`).
- **License (V):** CC BY-NC-SA 3.0 Unported. The page adds: "may not be used for commercial purposes, attribution must be made…, any derivatives must also be made freely available under the same terms".
- **D-074:** AI ✓* (non-commercial, share-alike) · ST ✓ · PD ✓* (non-commercial only) · RD ✓* (non-commercial, same license). Usable for this non-commercial project with care. The NC clause blocks any future commercial use.
- **Feasibility: Medium** (custom XML; the file was not downloaded in this research). For the MVP, S-01 already covers Sinaiticus under CC BY 4.0.

### S-05 · IGNTP / ITSEE, University of Birmingham
- **Status (V):** `itseeweb.cal.bham.ac.uk` **refused connections** on 2026-10-22, over HTTPS and HTTP, from curl and from a separate web-fetch tool ("ECONNREFUSED 147.188.126.202:443").
- **Archived evidence (VA):**
  - <http://web.archive.org/web/20251209100234/https://itseeweb.cal.bham.ac.uk/igntp/transcriptions.html>: "Electronic transcriptions made by the IGNTP are available for download and reuse under a Creative Commons Attribution Licence (CC BY 4.0)".
  - <http://web.archive.org/web/20260417053116/https://itseeweb.cal.bham.ac.uk/iohannes/download.html> lists:
    - transcriptions of John: IGNTP Greek (12.3 MB zip), Byzantine (4.6 MB), Family 1 (1.2 MB), **Latin (1.6 MB)**, **Coptic (94 KB)**;
    - apparatus: majuscule (XML 3.1 MB), Byzantine (2.1 MB), Family 1 (530 KB);
    - Vetus Latina synopsis (12.4 MB).
  - The zip files themselves are **not archived** (Wayback 404).
- **Institutional repository (V):**
  - Individual deposits are reachable but carry **different licenses**: John in minuscules 357 and 544, CC BY-NC-SA 2.5 (<https://epapers.bham.ac.uk/id/eprint/1846/>, <https://epapers.bham.ac.uk/id/eprint/1840/>).
  - Codex Sinaiticus transcription: CC BY-NC-SA 3.0 (<https://epapers.bham.ac.uk/id/eprint/1886/>).
- **D-074:** **? (unclear)**. The license varies per file header, and the data was not accessible.
- **Value if it becomes accessible:** John transcriptions for majuscules missing from S-01 (for example W, L), plus **Latin and Coptic** John witnesses.

### S-06 · SBL Greek New Testament (SBLGNT): Society of Biblical Literature / Faithlife
- **URLs (V):**
  - <https://github.com/Faithlife/SBLGNT>. The former `LogosBible/SBLGNT` now redirects here. Pushed 2025-01-19.
  - `LICENSE` = **CC BY 4.0** full text. `About.md` names the editor, Michael W. Holmes.
- **Files (V):**
  - `data/sblgnt/text/{Book}.txt`: one verse per line, e.g. `John 8:12<TAB>…`.
  - `data/sblgnt/xml/{Book}.xml`.
  - Apparatus: `data/sblgntapp/text|xml/{Book}`. It compares readings with WH, Treg, NA28 and RP, for example: "• ἐγείρεται WH Treg NA28 ] ἐγηγέρται RP; + 7:53–8:11 RP: …".
- **Nature:** a **critical edition**, i.e. a reconstructed text, not a manuscript. It marks John 7:53–8:11 and Mark 16:9–20 (and the shorter ending after 16:8) with **double brackets ⟦ ⟧** (V). This is an **editorial judgment** and must be shown as such (D-058, D-063).
- **Caveats:**
  - `morphgnt/sblgnt` (morphology, CC BY-SA 3.0) still refers to the old "SBLGNT EULA" in its README.
  - eBible lists `grcsbl` with "Copyright © 2010 SBL and Logos".
  - The current license is the CC BY 4.0 `LICENSE` file in the Faithlife repository.
- **D-074:** AI ✓* · ST ✓ · PD ✓* · RD ✓* (attribution). **Feasibility: High.**

### S-07 · Robinson–Pierpont Byzantine Textform 2018
- **URL (V):** <https://github.com/byztxt/byzantine-majority-text> (pushed 2024-12-31)
- **License (V):** `LICENSE.txt` is the Unlicense. The README says "All the code and text contained in this folder is in the Public Domain."
- **Files (V):**
  - `source/CCAT`: Beta code, with an apparatus of Byzantine variants and NA/ECM divergences.
  - `csv-unicode/…`: CSV with `chapter,verse,text`.
  - `tei-xml-unicode/…`: TEI following the IGNTP guidelines. The README says it is "directly collatable … with the Münster INTF transcriptions".
- **Content check (V):** John 7:53 and Mark 16:9 are present (CSV).
- **D-074:** AI ✓ · ST ✓ · PD ✓ · RD ✓. **Feasibility: High.**

### S-08 · STEPBible-Data (Tyndale House Cambridge / STEPBible.org)
- **URL (V):** <https://github.com/STEPBible/STEPBible-Data> (pushed 2026-10-17)
- **Content:**
  - `Translators Amalgamated OT+NT/TAGNT Mat-Jhn …` and `TAGNT Act-Rev …`. The header (V) says these hold all words from NA27/28, TR, SBL, Tyndale House GNT, Byz, WH and Treg, with translations, grammar, sources, and variants that affect translation.
  - Also lexicons (TBESG, TFLSJ) and morphology codes.
- **License (V):** CC BY 4.0. The file header also asks users to:
  - change the data only with a visible note of changes;
  - "Refer others to github.com/STEPBible as the source of the data. Please do not redistribute it yourself."
- **D-074:** AI ✓* · ST ✓ · PD ✓* · RD ✓* by license, but **[R] honor the request**: do not republish raw TAGNT files; link to the source instead.
- **Feasibility: Medium–High** (large tab-delimited files; only the first 12 KB were inspected).
- **Use:** edition-level variant data, and lexical data for translation analysis (TRA-04, later).

### S-09 · Nestle 1904 (biblicalhumanities.org)
- **URL (V):** <https://github.com/biblicalhumanities/Nestle1904>
- **License:**
  - Components differ, per the README (V).
  - `morph/` is **CC0** (V).
  - The base text is described as public domain in the OpenGNT README (RS).
- **D-074:** AI ✓ · ST ✓ · PD ✓ · RD ✓ for the CC0 and public-domain parts. Check each component.
- **Feasibility: High.** Optional third edition.

### S-10 · Tischendorf 8th edition (morphgnt)
- **URLs (V):** <https://github.com/morphgnt/tischendorf>, with releases in <https://github.com/morphgnt/tischendorf-data>
- **License:**
  - The 19th-century text is in the public domain by age.
  - The **license of the digital data (morphology, lemmatization) is not stated** in either repository (V).
  - eBible lists `grc-tisch` as "public domain" (V).
- **D-074:** **unclear rights**. Catalogue only, unless clarified or taken from eBible.

### S-11 · OpenGNT
- **URL (V):** <https://github.com/eliranwong/OpenGNT>
- **License (V):** the main text is CC BY-SA 4.0. The README also lists third-party resources marked "Used by Permission. All Rights Reserved".
- **D-074:** **[R] exclude by default** (mixed rights). Low priority.

### S-12 · eBible.org (translations and ancient versions)
- **Catalogue (V):** <https://ebible.org/Scriptures/translations.csv>. Columns include `Redistributable`, `Copyright`, `UpdateDate`, `textDirection`.
- **Packages (V, HEAD 200):** `https://ebible.org/Scriptures/{id}_usfm.zip` and `…_usfx.zip`. Copyright pages: `https://ebible.org/{id}/copyright.htm`.
- **Relevant entries (V, catalogue plus copyright pages):**

| ID | Text | License / copyright | Note |
|---|---|---|---|
| `engwebp` | World English Bible (en) | **Public domain** ("World English Bible" is a trademark; modified text must not use the name) | Includes John 7:53–8:11 and Mark 16:9–20 with notes |
| `engbsb` | Berean Standard Bible (en) | Public domain (catalogue) | Not inspected further |
| `russyn` | Russian Synodal translation (ru) | **Public domain** | Catalogue marks `Certified=False` |
| `ukr1871` | Kulish / Puluj (Nechui-Levytsky), 1905 (uk) | **Public domain** | `Certified=False`; source files dated 2 Sep 2026 |
| `ukrfb` | "Freedom Bible", updated from Kulish (uk) | Public domain (catalogue) | Modern revision; not inspected |
| `ukr1996` | Ukrainian Bible, BJU 1996 | © Bob Jones University, restrictive | Not usable |
| `ukronpu` | Biblica Open New Ukrainian Translation 2022 | © Biblica | Not usable without permission |
| `grcmt` | Robinson–Pierpont 2018 (grc) | Public domain | Same text as S-07 |
| `grc-tisch`, `grctr`, `grcbyz` | Tischendorf, TR, 1904 Patriarchal (grc) | Public domain | Alternative editions |
| `latVUC` | Clementine Vulgate 1598 (lat) | Public domain | An **edition** of an ancient version, not a manuscript |
| `copbhc` / `copcnt` | Bohairic / Coptic NT | Public domain | Editions |
| `copshc` | Sahidica (Sahidic NT), J. Warren Wells | © 2000–2006 Wells. "Available free of charge for use in free electronic editions … as long as the full title and copyright information are included"; print needs permission | Special license, individual review |
| (Syriac) | None for ancient Syriac; only a modern Assyrian Neo-Aramaic NT (©) | — | Ancient Syriac **not found** |

- **D-074 (public-domain entries):** AI ✓ · ST ✓ · PD ✓ · RD ✓. Respect the WEB trademark note.
- **Feasibility: High** (USFM/USFX, verse-addressable).

### S-13 · Coptic SCRIPTORIUM: Gospel of Thomas (Nag Hammadi Codex II)
- **URLs (V):**
  - Page: <https://data.copticscriptorium.org/texts/thomasgospel/gospel-of-thomas/norm>
  - Data: <https://github.com/CopticScriptorium/corpora/tree/master/thomas-gospel>, with TEI, PAULA and ANNIS formats
  - TEI file: <https://raw.githubusercontent.com/CopticScriptorium/corpora/master/thomas-gospel/thomas.gospel_TEI/thomas_gospel.xml> (387,827 bytes)
- **Content (V, TEI header):**
  - Edition by Paul C. Dilley. Annotation by Dilley, Bremer-McCollum, Schroeder and Zeldes.
  - Manuscript NHAM.02, Coptic Museum Cairo, NH 10544, pages 32–51.
  - EpiDoc-compliant TEI. Prologue and sayings as `div1 n="0"…"114"`.
  - Page and line breaks; every word has a lemma and part-of-speech tag.
  - Revision 6.2.0 (2025-11-25). CTS URN `urn:cts:copticLit:nh.thomas.NHAM02:0-114`.
- **License (V):** `<licence target="https://creativecommons.org/licenses/by/4.0/">CC-BY 4.0</licence>`.
- **D-074:** AI ✓* · ST ✓ · PD ✓* · RD ✓* (attribution). **Feasibility: High.**

### S-14 · gospels.net: translations by Mark M. Mattison
- **URLs (V):**
  - <https://www.gospels.net/thomas> (from Coptic NHC II,2)
  - <https://www.gospels.net/mary> (from Coptic Papyrus Berolinensis 8502,1)
  - <https://www.gospels.net/peter> (from the Greek Akhmim fragment)
  - <https://www.gospels.net/judas> (from Coptic Codex Tchacos 3)
- **License (V):** each page says "The following translation has been committed to the public domain and may be freely copied and used, changed or unchanged, for any purpose."
- **Format:** HTML only (**IW**). Thomas has "Prologue" and "Saying N: ⟨title⟩" headings, which can be aligned with S-13 `div1 n`. The **saying titles are the translator's editorial additions**. Signs: `[ ]` gap, `( )` editorial insertion, `/ \` correction.
- **D-074:** AI ✓ · ST ✓ · PD ✓ · RD ✓. **Feasibility: Medium** (HTML parsing; the page structure may change). No uk/ru translations found.

### S-15 · CSNTM (Center for the Study of New Testament Manuscripts)
- **URL (V):** <https://www.csntm.org/terms-of-use-copyright/>
- **Finding (V):** CSNTM provides high-resolution **images**. No transcriptions were found. The terms state that images of manuscripts owned by other institutions require "permission both from the [owning] institution" and from CSNTM; other site content may not be copied.
- **D-074:** AI ✗ · ST ✗ · PD ✗ · RD ✗ without permission. **External links only** (D-066).

### S-16 · Image archives (external verification links only, D-066)
All reachable on 2026-10-22 (V, HTTP 200):
- Vaticanus: <https://digi.vatlib.it/view/MSS_Vat.gr.1209>
- P75: <https://digi.vatlib.it/view/MSS_Pap.Hanna.1(Mater.Verbi)>
- Sinaiticus viewer: <https://www.codexsinaiticus.org/en/manuscript.aspx>
- NTVMR manuscript workspace (e.g. P66): <https://ntvmr.uni-muenster.de/manuscript-workspace?docID=10066>

### S-17 · NASSCAL (North American Society for the Study of Christian Apocryphal Literature)
- **URLs (V):** e-Clavis entries and *Manuscripta Apocryphorum* pages (listed in CHRISTIAN_WITNESSES §4).
- **Use:** catalogue data (shelfmarks, dates, contents, bibliography) for non-canonical manuscripts. **META** only.

### S-18 · papyri.info / DCLP
- **Finding:** papyri.info's search interface needs JavaScript and returned no results to plain requests. A web search found no DCLP record for the Greek fragments of Thomas (P.Oxy. 1, 654, 655), Mary (P.Ryl. 463, P.Oxy. 3525) or Peter. **UNV.** **[R]** Check again in a later research pass.

### S-19 · NA28 / UBS5 / Editio Critica Maior
- Standard critical editions under publisher copyright. Not openly licensed and not ingestible. Reference only. Some edition differences appear indirectly, as facts, in S-06 and S-08.

## 5. D-074 summary

| Source | License | AI | ST | PD | RD | Notes |
|---|---|---|---|---|---|---|
| S-01 NTVMR transcriptions | CC BY 4.0 (per header) | ✓* | ✓* | ✓* | ✓* | Attribution to INTF. No API terms page found; courtesy contact recommended |
| S-03 CNTR transcriptions | CC BY-SA 4.0 | ✓* | ✓ | ✓* | ✓* (SA) | Derived datasets stay CC BY-SA |
| S-04 Codex Sinaiticus XML | CC BY-NC-SA 3.0 | ✓* (NC) | ✓ | ✓* (NC) | ✓* (NC, SA) | Non-commercial only |
| S-05 IGNTP | CC BY 4.0 (VA) / NC-SA (older) | ? | ? | ? | ? | Inaccessible; check per file |
| S-06 SBLGNT | CC BY 4.0 | ✓* | ✓ | ✓* | ✓* | Attribution |
| S-07 RP2018 | Public domain | ✓ | ✓ | ✓ | ✓ | — |
| S-08 TAGNT | CC BY 4.0 + requests | ✓* | ✓ | ✓* | ✓* (by license) / ✗ (by request) | Do not republish raw files |
| S-09 Nestle 1904 | PD text / CC0 morphology | ✓ | ✓ | ✓ | ✓ | Per component |
| S-10 Tischendorf data | Not stated | ? | ? | ? | ? | Catalogue only |
| S-12 WEB / Synodal / Kulish | Public domain | ✓ | ✓ | ✓ | ✓ | WEB name trademark |
| S-12 Sahidica | Special license | ✓* | ✓* | ✓* (free electronic editions, credited) | ? | Individual review |
| S-13 Coptic SCRIPTORIUM Thomas | CC BY 4.0 | ✓* | ✓ | ✓* | ✓* | Attribution |
| S-14 Mattison translations | Public domain dedication | ✓ | ✓ | ✓ | ✓ | Saying titles are editorial |
| S-15 CSNTM | Restrictive | ✗ | ✗ | ✗ | ✗ | Links only |

## 6. Technical notes for a future importer (no implementation in this task)

- **Reference mapping** (one work locus, five notations; all verified in data):

| Source | Notation for John 8:12 |
|---|---|
| osisRef (NTVMR `indexContent`) | `John.8.12` |
| NTVMR verse `ab@n` | `B04K8V12` (or `John.8.12`) |
| CNTR | `43008012` |
| USFM | `JHN 8:12` |
| SBLGNT text | `John 8:12` |

  Mark uses NTVMR book `02` and CNTR book `41`.
- **Attestation derivation must follow D-072 / TXH-02.** Examples from verified data:
  - Words present → *present*.
  - An empty verse container with the neighboring verses present on the same page → *absent where corresponding text survives*.
  - `<gap reason="lacuna">`, or documented lost leaves → *physically missing or damaged*.
  - Only empty-reason placeholders → **no data** → *insufficient evidence*. Never *absent*.
- **Reproducibility:** pin Git commit SHAs (S-03, S-06, S-07, S-13) and record NTVMR `versionHash`. Store raw responses with their SHA-256 and retrieval timestamps (IMP-04).
- **Supplied text:** the P52 and P45 transcriptions contain large amounts of editorially `<supplied>` text (V). Display it distinctly (RDR-24).

## 7. Open issues and blockers

1. **NTVMR API terms:** no terms-of-use page was found. However, the robots.txt asks bulk data consumers to contact the INTF and disallows the API path for crawlers (correction of 2026-10-23, see S-01). **[R]** Contact the INTF before automated retrieval, and confirm the attribution wording.
2. **IGNTP data inaccessible** (server down). Re-check later. It is needed for W/L John and for Latin and Coptic John witnesses.
3. **Greek fragments** of Thomas, Mary and Peter: no openly licensed machine-readable text was verified (S-18).
4. **Mary and Judas in Coptic:** no openly licensed machine-readable text was verified. Only public-domain English translations exist (S-14).
5. **Ancient Syriac** (Old Syriac, Peshitta) and **Old Latin manuscripts:** no verified source in this pass.
6. **Ukrainian modern translations:** only Kulish/Puluj (public domain) is cleared. Ohienko's status is unverified (RS: conflicting statements).
7. **Share-alike and non-commercial obligations:** S-03 and S-04 need license-aware storage and exposure (LIB-13, SEC-04).

## 8. Sources consulted (accessed 2026-10-22)

All URLs are listed inline above. Additional search-result pages consulted for orientation only (RS):
- [blog.greek-language.com](https://blog.greek-language.com/category/textual-criticism/)
- [digitalorientalist.com: NTVMR API](https://digitalorientalist.com/2025/04/29/exploring-the-new-testament-virtual-manuscript-room-api/)
- [Birmingham news: IGNTP releases open data (2017)](https://www.birmingham.ac.uk/news/2017/igntp-releases-open-data)
- [Accordance forum: CNTR transcriptions](https://forums.accordancebible.com/topic/31508-cntr-transcriptions/)
- [Logos forum on Sinaiticus licensing](https://community.logos.com/discussion/comment/409289)
- [dbs.org Kulish-Pulyuy](https://dbs.org/bibles/UKRPDB)
- [Bodleian blog: NTVMR images](https://blogs.bodleian.ox.ac.uk/theconveyor/bodleian-manuscripts-on-the-new-testament-virtual-manuscript-room/)
