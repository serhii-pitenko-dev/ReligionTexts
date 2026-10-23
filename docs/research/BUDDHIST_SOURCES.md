# Buddhism Sources — Repository Catalogue (M02, Prompt 02C)

**Research date:** 2026-10-23 · **Status:** research findings for owner review. These are **not approved decisions**. Recommendations are marked **[R]**.
Related: [BUDDHIST_PARALLELS.md](BUDDHIST_PARALLELS.md) (contains the **Recommended Buddhism MVP Dataset**) · [BUDDHIST_CHRONOLOGY.md](BUDDHIST_CHRONOLOGY.md) · [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) (same legend) · [DECISIONS D-059, D-060, D-063, D-071, D-072, D-074, D-076](../DECISIONS.md) · [REQUIREMENTS LIB-13, LIB-16, LIB-17](../REQUIREMENTS.md)

> **Updated 2026-10-23 after owner decision D-076.** SuttaCentral and Bilara datasets are **excluded from acquisition**. That covers their root texts, the translations distributed through SuttaCentral, their parallel mappings and `sc-data`, and mirrors that redistribute these datasets. The SuttaCentral findings in §1–§7 are kept as **historical research findings only**. Current recommendations are in §0 and §9.

## 0. Current status after D-076

**Independent sources verified on 2026-10-23** (details in §9). None of them is a copy of SuttaCentral data.

| ID | Source | What it provides | Licence / terms (verified wording) | AI-use statement | Avail. |
|---|---|---|---|---|---|
| BS-20 | GRETIL: PTS edition of the Pali canon (input by the Dhammakaya Foundation, 1989–1996) | E.g. MN vol. I (ed. Trenckner 1888), SN vol. V (ed. Feer 1898), with PTS page layout | "(C) Copyright the Pali Text Society and the Dhammakaya Foundation, 2015. This work is licensed under a Creative Commons Attribution-ShareAlike 4.0 International License." The same notice says the files are provided "for scholarly purposes only" | None found | **VD** (HTML) |
| BS-21 | GRETIL: Buddha Jayanti (BJT) edition (input by the Sri Lanka Tripitaka Project) | BJT text with BJT and PTS page markers and variant footnotes | GRETIL: "for reference purposes only! Copyright and terms of usage as for source file". **Corrected 2026-10-23 (Prompt 02D):** the original distributor (Journal of Buddhist Ethics, "in association with the Sri Lanka Tripitaka Project") stated: "freely available for non-commercial purposes as public domain material under the terms of a GNU license" (VA, archived 2000 and 2007). That wording is internally inconsistent; see [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) §5.2 | None found | **VD** (HTML) |
| BS-22 | Access to Insight: SLTP files | The same SLTP text | "The Sri Lanka Tripitaka Project is a public domain electronic version of the Pali Canon" | None found | VD (HTML) |
| BS-23 | Ancient Buddhist Texts (Ānandajoti Bhikkhu) | Edited Pali texts with variant readings (e.g. DN 22 compared across BJT, Thai, PTS and Chaṭṭha Saṅgāyana) and translations | SLTP-derived Pali texts on a stated list: public domain. Everything else: CC BY-SA 3.0, attribution to Anandajoti Bhikkhu (notice of 26 May 2013) | None found | IW (HTML) |
| BS-06 | VRI tipitaka.org XML (see §4) | Chaṭṭha Saṅgāyana edition | "freely available for non-commericial [sic] use. Please attribute Vipassana Research Institute" | None found | **VD** |
| BS-04, BS-24 | CBETA XML P5 (§4) and the **CBETA API** run by DILA (§9) | Taishō text per fascicle, with line IDs and the Taishō apparatus. The apparatus includes the Taishō editors' Pali-parallel notes | CBETA: non-profit use only; CC BY-NC-SA 3.0 Taiwan; keep the statement and do not change the substance | None found | **VD** |
| BS-25 | Kanseki Repository `kanripo/KR6a0026` | T26 as plain text derived from CBETA, with one branch per edition | Derived from CBETA (its Readme names CBETA as source), so CBETA terms apply | — | VD |
| BS-26 | Bingenheimer, *A Digital Comparative Catalog of Āgama Literature*, version 3 | 4,091 parallel "clusters" from Anesaki (1908) and Akanuma (1929) | "Available for non-commercial use when distributed with this header intact, under the terms of the GNU General Public License" | None | **VD** (XML) |
| BS-27 | Anālayo & Bucknell, "Correspondence Table for Parallels to the Discourses of Majjhima Nikāya" (*JCBSSL* IV) | Full and partial (asterisked) parallels for every MN discourse | Author PDF; a scholarly reference, not a dataset | — | Reference |
| BS-28 | Ṭhānissaro Bhikkhu translations (Access to Insight; dhammatalks.org) | English MN 10 and SN 56.11 | **CC BY-NC 4.0** (page licence; site-wide statement on dhammatalks.org) | None found | IW (HTML) |
| BS-29 | Buddhist Publication Society translations on Access to Insight (Nyanasatta, Soma) | English MN 10 | Limited free-distribution terms ending "Otherwise, all rights reserved" | — | **Not ingestible** |
| BS-30 | BDK English Tripiṭaka, *The Madhyama Āgama*, vol. II (2020) | English MA 72–131, which includes MA 98 | Reported "© 2020 by Bukkyō Dendō Kyōkai and BDK America … all rights reserved" (RS; bdkamerica.org returned HTTP 403) | — | **UNV** |
| BS-32 | tipitaka.lk (Path Nirvana Foundation), `pathnirvana/tipitaka.lk` (added in Prompt 02D) | **Proofread** Buddha Jayanti Pali text in **Sinhala script**, with a Sinhala translation, as JSON (`public/static/text/mn-1.json`: MN 10 at BJT p. 134) | `LICENSE.md`: CC BY-ND 4.0 for "the Buddha Jayanthi Pali text"; "Modifications are not allowed"; keep in sync; attribute tipitaka.lk | None found | **VD** (JSON) |
| BS-31 | Mirrors and aggregators of SuttaCentral data | E.g. the dhammatalks.**net** copy of the 2016 SuttaCentral site (path `suttacentral/sc2016`, seen in search results). Not to be confused with dhammatalks.**org** (BS-28) | — | — | **Excluded (D-076)** |

**What changes:**
1. **Pali:** use the PTS edition (BS-20) and the VRI edition (BS-06), with BJT/SLTP (BS-21) as a third witness once its rights basis is accepted.
2. **Chinese:** use CBETA (BS-04 or BS-24) under its non-commercial terms.
3. **Parallels:** use independent scholarship: the Taishō apparatus notes (via CBETA), Akanuma and Anesaki via Bingenheimer (BS-26), Anālayo & Bucknell (BS-27) and Anālayo 2011.
4. **Segment IDs:** none of these sources provides sentence-level segment IDs comparable to Bilara. They offer PTS page and line numbers, VRI paragraph numbers, BJT page numbers and Taishō page-register-line IDs. **ReligionTexts would create its own segment IDs as derived, documented data** (IMP-08). This is an input for M03.

## 1. Summary (original findings; SuttaCentral items are historical under D-076)

- **SuttaCentral's `bilara-data` is the best source for Pali, and also for segmented Chinese.** It is a GitHub repository of one JSON file per text, where every key is a stable segment ID (for example `mn10:42.3`).
  - The root text, translations, HTML markup, edition references and variant readings are kept in parallel files that share the same keys.
  - It contains the Pali Sutta Piṭaka (Mahāsaṅgīti edition).
  - It also contains **segmented Classical Chinese texts** (`root/lzh/sct`: 15 MA, 70 SA, 1 EA and 140 minor texts), with English translations by Charles Patton.
  - Verified at commit `6a395ce`.
- **SuttaCentral's `sc-data` holds the Pali–Chinese parallels data.**
  - `relationship/parallels.json` has 8,230 relationship groups, typed as *parallels* (full or resembling `~`), *mentions* and *retells*.
  - The same repository has about 4,700 legacy Chinese HTML files taken from CBETA, and Gāndhārī and Sanskrit texts in HTML.
- **CBETA (`cbeta-org/xml-p5`)** has the full Taishō canon as TEI P5 XML. It is **non-commercial only** (CC BY-NC-SA 3.0 Taiwan). CBETA states that the publisher of the Taishō base edition holds rights in it.
- **Licensing is the main issue: requests about AI use.**
  - SuttaCentral's translations are CC0. However, 40 publication records whose licence statement is written in English add a translator's request: *"please do not use this work in AI training datasets, for the development of any AI model or algorithm, or in any AI-derived technologies"*. Most of these are English translations, including Sujato's and Patton's. The 40 also include the Pali root record `scpub38` (see BS-01).
  - 14 records with German or Tamil statements contain the same request.
  - SuttaCentral's licensing page separately asks that its content not be *"used in any way for the creation of datasets for generative AI or similar"*.
  - These are **requests, not licence conditions**, but they bear directly on ReligionTexts' AI features (§5).
- **Gāndhārī and Sanskrit:**
  - Scholarly corpora exist: gandhari.org, GRETIL and DSBC.
  - Only **GRETIL** offers openly downloadable TEI, under CC BY-NC-SA 4.0 with a "good faith" rights caveat.
  - gandhari.org is interactive only, with no stated licence or download.
  - The University of Washington's Early Buddhist Manuscripts Project (EBMP) publishes in print. Its old web address now points to a domain-sale page.
- **Translations:**
  - **English:** available for all candidate texts (CC0, with the AI request).
  - **Russian:** SuttaCentral `ru/sv` covers all 152 MN suttas, and `ru/o` covers 6 MN suttas plus large parts of SN and AN, both CC0. The `sv` translations were made from English (Ñāṇamoli & Bodhi), which raises a rights-chain question.
  - **Ukrainian:** none on SuttaCentral. One verified scholarly translation from Pali exists (SN 56.11, 2025, CC BY-NC 4.0, PDF only).

## 2. Legend

The availability codes (VD / IW / IMG / META / UNV) and verification levels (V / VA / RS) are the same as in [CHRISTIAN_SOURCES §2](CHRISTIAN_SOURCES.md).

**Rights assessment (D-074, extended as Prompt 02C §7 requires).** Seven uses are assessed separately:

| Code | Use |
|---|---|
| **ST** | Local storage |
| **RD** | Redistribution (of the data or derived datasets) |
| **PD** | Public display (future multi-user deployment, D-054) |
| **SI** | Search indexing (full-text, trigram) |
| **EM** | Embedding generation |
| **AA** | AI-assisted analysis (for example local-LLM relationship explanations, D-056) |
| **MT** | Model training (**not planned** by ReligionTexts; listed for completeness) |

D-074's single "AI processing" permission corresponds to EM + AA (+ MT).

Values:

| Value | Meaning |
|---|---|
| **A** | Allowed; no conditions found |
| **A\*** | Allowed under licence conditions (attribution, non-commercial, share-alike, keep the notice) |
| **Rq✗** | Legally allowed, but a maintainer or translator **request** asks that this not be done |
| **✗** | Not allowed by the licence |
| **?** | Unclear: no terms found, or an unresolved legal question |

This is a research-level reading of the published terms, not legal advice.

**[R]** Treat **Rq✗** as "do not do" unless the owner decides otherwise or written permission is obtained. That respects the evidence-first and good-faith posture of the project.

## 3. Catalogue overview

| ID | Source | Content | Lang. | Avail. | Format | Licence / terms (verified text) | Ingestion feasibility |
|---|---|---|---|---|---|---|---|
| BS-01 | SuttaCentral `bilara-data` (GitHub) | Pali Sutta Piṭaka root (Mahāsaṅgīti), segmented Chinese (SuttaCentral Taishō, `sct`), Patna Dharmapada, translations, markup, references, variants | pli, lzh, pra, san, en, ru, … | **VD** (V) | JSON, one file per text and layer | Per publication record: root texts Public Domain Mark; translations CC0, many with an **AI-use request** | **Excluded from acquisition (D-076)**; historical finding |
| BS-02 | SuttaCentral `sc-data` (GitHub) | Parallels data, edition metadata, legacy HTML (Chinese from CBETA, Gāndhārī, Sanskrit, Russian) | — / lzh / pgd / san | **VD** (V) | JSON, HTML | Repository has no licence file. The SuttaCentral licensing page says parallels data is "not an original creation" | **Excluded from acquisition (D-076)**; historical finding |
| BS-03 | SuttaCentral website and API (`suttacentral.net/api`) | Same data as BS-01 and BS-02 | — | **VD** (V, endpoints) | JSON | As BS-01 and BS-02, plus the site-level AI request | **Excluded from acquisition (D-076)**; historical finding |
| BS-04 | CBETA `cbeta-org/xml-p5` (GitHub) | Taishō Tripiṭaka and other canons, including T1, T26, T99, T100, T125 (Āgamas), T210 (Dharmapada), T235, T250, T251, T262–T264 | lzh | **VD** (V) | TEI P5 XML, one file per text (T26 = 6.9 MB) | "Available for non-commercial use when distributed with this header intact"; CC BY-NC-SA 3.0 TW; Taishō base © Daizō Shuppan (asserted) | Medium (non-commercial; large files) |
| BS-05 | SAT Daizōkyō Text Database (University of Tokyo) | Taishō text (the source of SuttaCentral's `sct`) | lzh | **IW** (V) | Web | Site footer: "© 1998-2012 All rights reserved" | Catalogue only |
| BS-06 | VRI `VipassanaTech/tipitaka-xml` (tipitaka.org) | Chaṭṭha Saṅgāyana Tipiṭaka in 15 scripts, including `romn` | pli | **VD** (V) | TEI.2-style XML (UTF-16) | README: "freely available for non-commericial [sic] use. Please attribute Vipassana Research Institute" | Medium (non-commercial; second Pali edition) |
| BS-07 | Digital Pāḷi Dictionary `digitalpalidictionary/dpd-db` | Pali lexicon and morphology | pli, en | **VD** (V, licence) | DB, exports | **CC BY-NC-SA 4.0**, © Bodhirasa Bhikkhu | Later (LIB-16) |
| BS-08 | GRETIL (SUB Göttingen) | Sanskrit Buddhist texts, including the Heart Sūtra (short and long), the Vajracchedikā (standard, Gilgit, fragment) and the Saddharmapuṇḍarīka | sa | **VD** (V, TEI headers) | TEI XML, HTML, TXT | **CC BY-NC-SA 4.0**, plus "provided … in good faith that no copyright rights have been infringed" | Medium |
| BS-09 | Digital Sanskrit Buddhist Canon (DSBC, Nagarjuna Institute / University of the West) | Sanskrit Buddhist texts (mostly Vaidya editions) | sa | **IW** (V) | Web | "©COPYRIGHT 2016, DIGITAL SANSKRIT BUDDHIST CANON" | Catalogue only (GRETIL has copies "with kind permission") |
| BS-10 | gandhari.org (S. Baums & A. Glass) | Corpus (2,863 items, 120,699 tokens, as stated on the site), catalogue, dictionary and bibliography of Gāndhārī texts | pgd | **IW** (V) | Dynamic web pages; no documented download or API | No licence statement found | Catalogue only |
| BS-11 | SuttaCentral legacy Gāndhārī texts (in BS-02 `html_text/pgd`) | Khotan Dharmapada (Brough 1962), British Library Fragment 16 Dharmapada (Lenz 2003), British Library Fragment 5B Rhinoceros Sūtra (Salomon 2000) | pgd | VD (V) | HTML with `gap`, `unclear` and `supplied` markup | No licence in the files; derived from copyrighted scholarly editions | **Excluded from acquisition (D-076)**; historical finding |
| BS-12 | University of Washington Early Buddhist Manuscripts Project (EBMP) | Project information; editions published by University of Washington Press (*Gandhāran Buddhist Texts*) | — | **META** (V) | Web, print | © University of Washington | — |
| BS-13 | University of Sydney Gāndhārī projects (Senior collection, Islamabad collection) | Dating and collection information | — | **META** (V) | Web | — | — |
| BS-14 | SHT (*Sanskrithandschriften aus den Turfanfunden*) | Sanskrit fragments, e.g. "SHT Sutta 11" = SHT 614, 862, 1180 A1, 3039 (parallel to MN 10) | sa | **META** (V, via SuttaCentral) | Print catalogue | — | — |
| BS-15 | Skhidnyi Svit (*Східний світ*), Institute of Oriental Studies, Kyiv | Ukrainian translation of SN 56.11 from Pali (M. O. Barkovskyi, 2025) | uk | **VD** (V) | PDF | **CC BY-NC 4.0**, © 2025 M. O. Barkovskyi | Medium (manual segmentation) |
| BS-16 | theravada.ru (translator "SV") | Russian translations, also published on SuttaCentral as `ru/sv` | ru | IW (V) | HTML (windows-1251) | "© theravada.ru – при копировании материалов просьба ставить прямую ссылку"; MN 10 "Перевод с английского … Nyanamoli & Bodhi" | See §5 (rights chain) |
| BS-17 | dhammatalks.org (Ṭhānissaro Bhikkhu) | English translations | en | IW (V, reachable) | HTML | No licence text found (copyright page returned 404) | **UNV** |
| BS-18 | Anālayo, comparative studies (University of Hamburg PDFs) | *A Comparative Study of the Majjhima-nikāya* (2011, 2 vols); *JOCBS* articles | en | Reference (V) | PDF | © Dharma Drum Publishing (2011); free author copies | **Scholarly references, not corpus** |
| BS-19 | British Library IDP / Diamond Sūtra print (Or.8210/P.2) | Images and catalogue record | lzh | **IMG** (RS: record returned HTTP 403) | Web | — | External link only (D-066) |

## 4. Detailed entries

### BS-01 · SuttaCentral `bilara-data`
- **Status: excluded from acquisition by D-076.** This entry is a historical research finding.
- **URL (V):** <https://github.com/suttacentral/bilara-data>
  - Default branch `published` ("used for any form of publishing"). Branch `unpublished` holds work in progress.
  - Verified commit `6a395ceb6f28549111d7d96859f7f6f6610afc01` (2026-10-22).
  - The repository is about 1 GB. A tree-only clone listed **44,084 files**.
- **Layout (V).** One file per text per layer: `{layer}/{lang}/{edition-or-translator}/{division}/…/{uid}_{layer-suffix}.json`. For example:
  - `root/pli/ms/sutta/mn/mn10_root-pli-ms.json`
  - `translation/en/sujato/sutta/mn/mn10_translation-en-sujato.json`
  - `html/pli/ms/sutta/mn/mn10_html.json`
  - `reference/pli/ms/sutta/mn/mn10_reference.json`
  - `variant/pli/ms/sutta/mn/mn10_variant-pli-ms.json`
  - `comment/en/sujato/sutta/mn/mn10_comment-en-sujato.json`
- **JSON structure (V).** A flat object: `{"mn10:1.1": "Evaṁ me sutaṁ—", …}`.
  - All cognate files of one text share the same key set. Verified for MN 10: root, html, reference, variant and the en, ru/sv and ru/o translations all have **235 identical keys**. MA 98 has **306**.
  - Segment order is the key order in the file. The API also returns an explicit `keys_order` array.
- **Segment ID grammar (V, observed):**
  - The general form is `{uid}:{section}.{segment}`.
  - Headings use `.0` or `.0.n`, for example `mn10:4.0.1`.
  - Range sections exist, for example `mn10:18-23.1` and `mn10:26-28.1`.
  - Chinese texts use the same scheme, for example `ma98:41.0`.
  - The README states segment IDs "should remain immutable".
- **Layers (V, README and data):**
  - `html`: markup templates with a `{}` placeholder, for example `<p><span class='evam'>{}</span>`.
  - `reference`: comma-separated edition references, for example `pts-vp-pli1.56` (PTS volume and page) and `ms9M_302`. Chinese uses Taishō text, page, register and line, for example `t26.582b8`.
  - `variant`: written `lemma → variant (editions)`. Multiple variants for one lemma are separated by semicolons, and multiple lemmas by a pipe. For example, `mn10:10.3`: `putoḷi → mūtoḷī (bj, sya-all); mutoḷī (pts1ed)`.
  - `comment`: translator notes.
- **Coverage (V, file counts at `6a395ce`):**

| Material | Files |
|---|---|
| `root/pli/ms/sutta`: DN, MN, SN, AN, KN | 34, 152, 1,819, 1,408, 2,351 (KN includes Dhp 26, Snp 73) |
| `root/lzh/sct/sutta`: MA, SA, EA | 15, 70, 1 (plus 140 "lzh-minor") |
| `root/pra/pts/sutta/pdhp` (Patna Dharmapada) | 22 |
| `root/san/sutta/sf` | 2 |
| `translation/en/sujato` | 4,291 (all 152 MN) |
| `translation/en/patton` (MA, SA) | 15, 60 |
| `translation/ru/sv` (MN, SN, AN) | 152, 485, 583 |
| `translation/ru/o` (MN, SN) | 6, 453 |
| `translation/uk/*` | **0** |

- **Editions behind the root texts (V, `_publication-v2.json`):**
  - **Pali `ms`:** "Mahāsaṅgīti Tipiṭaka Buddhavasse 2500". It was prepared by the M.L. Maniratana Bunnag Dhamma Society Fund from the VRI Chaṭṭha Saṅgāyana CD-ROM and proofread against the 1958 Chaṭṭha Saṅgāyana and 18 other editions. SuttaCentral reports "no changes to the text itself", only to numbering and punctuation.
  - **Chinese `sct`:** "SuttaCentral Taishō". It derives from the "SAT 2018 source texts … corrected and re-punctuated. Most CBETA corrections have been adopted and documented". Variant readings come from the Taishō, CBETA and Yinshun's edition of the Saṃyuktāgama.
- **Licence findings (V; detail in §5):**
  - `LICENSE.md`: "All translations created in Bilara and supported by SuttaCentral are dedicated to the Public Domain by means of the … (CC0) license".
  - Of 143 publication records, 138 are CC0, 4 are "Public Domain" and 1 is CC BY-SA 3.0. The CC BY-SA 3.0 record is `scpub69`, the Patna Dharmapada English translation by Ānandajoti.
  - **Conflicting records for the Pali root text `root/pli/ms`:**
    - `scpub64`: Public Domain Mark, with no AI wording.
    - `scpub38`: CC0, with the translator AI-request text, apparently reused from translation records.
  - **Open question:** which record governs? **[R]** Ask SuttaCentral.
- **D-074:** see §5. **Feasibility: High.** **[R]** Pin the commit SHA, store files with SHA-256, and import the cognate layers together.

### BS-02 · SuttaCentral `sc-data`
- **Status: excluded from acquisition by D-076**, including its parallel mappings. This entry is a historical research finding.
- **URL (V):** <https://github.com/suttacentral/sc-data>. Verified commit `2d9ca8da858f94302ed6783e2717bf73d651881b` (2026-10-17). 114,925 files. No licence file (GitHub reports none).
- **Parallels (V):**
  - `relationship/parallels.json` (1.5 MB) is an array of 8,230 groups: `parallels` 5,655, `mentions` 2,512, `retells` 63.
  - Notation, defined in SuttaCentral's wiki ([Parallels information](https://github.com/suttacentral/suttacentral/wiki/Parallels-information)):
    - unmarked IDs are **full** parallels, "different versions of the same text", and the relation is reversible;
    - `~` marks **resembling** parallels, "comparable texts (similar text but with different wording) or texts which are partially the same", and the relation is not automatically reversed;
    - `mentions`: the first item is quoted or mentioned by the others;
    - `retells`: a story or event retold elsewhere;
    - `#` anchors restrict a relation to a section or verse, for example `mn10#44.1`.
  - `relationship/new_parallels.json` (24.5 MB) is a per-text expanded form with keys `full`, `resembling`, `mentions`, `retells` and `sections`.
  - **Neither file records which scholarly publication supports each relation.** Provenance is "SuttaCentral". Occasional remarks appear in the API, for example "Identified in SHT vii p. 286".
- **Other (V):**
  - `misc/root_edition.json` and `misc/pali_reference_edition.json` give the full names and dates of the editions cited in references and variants (bj, cck, csp1ed, dr, km, mr, ms, ndp, pts-…, si, sya-all, vri).
  - `misc/lzh_reference_edition.json` gives `t` = "The Taishō Tripiṭaka".
- **Legacy HTML (V):** 70,588 files in total.
  - About 4,700 Chinese files in `html_text/lzh`, for example `sa` 1,362, `ea` 471, `ma` 222 and `da` 30. Each has Taishō line anchors (`t0582b08`) and a footer such as: "The text is from CBETA, which is based on the Taishō edition".
  - 34 Gāndhārī files (BS-11).
  - About 800 Sanskrit files.
  - 3,811 Russian files.
  - These files are **not segmented** in the bilara sense.

### BS-03 · SuttaCentral API (V, live 2026-10-23)
- **Status: excluded from acquisition by D-076.** This entry is a historical research finding.

| Endpoint | Returns |
|---|---|
| `GET https://suttacentral.net/api/parallels/mn10` | Typed parallels (`type: full/mention`, `resembling: true/false`) with volume/page and remarks |
| `GET https://suttacentral.net/api/bilarasuttas/mn10/sujato?lang=en` | `root_text`, `translation_text`, `html_text`, `reference_text`, `variant_text`, `comment_text`, `keys_order` |
| `GET https://suttacentral.net/api/bilarasuttas/ma98/patton?lang=en` | Same fields (no comment) |

**[R]** Use the API only to verify data. Acquire from the GitHub repositories at pinned commits, because the licensing page politely asks that content not be scraped (§5).

### BS-04 · CBETA XML P5
- **URL (V):** <https://github.com/cbeta-org/xml-p5>.
  - Verified commit `dbdea41071e1e260ad84b72faefd4587333cf76d`, "CBETA 2026.R2", 2026-09-05.
  - Paths: `T/T01/T01n0026.xml` (中阿含經, 6,909,438 bytes), `T/T02/T02n0099.xml` (雜阿含經), `T/T02/T02n0125.xml`, and so on.
- **TEI header (V, T26):**
  - Title "Taishō Tripiṭaka, Electronic version, No. 26 中阿含經".
  - `<author>東晉 瞿曇僧伽提婆譯</author>`.
  - `<availability>`: "Available for non-commercial use when distributed with this header intact."
  - Witness sigla for the apparatus, for example `【大】` (Taishō base), `【宋】`, `【聖】` and `【CB】`.
- **Copyright page (V, <https://www.cbeta.org/copyright.php>):**
  - The base texts include the Taishō, "大藏出版株式會社 ©". CBETA obtained authorization from the rights holders.
  - Use is limited to non-profit purposes by individuals or groups. Commercial use needs the consent of CBETA **and** the base-text rights holder.
  - Redistribution and reprocessing must keep the substantive content unchanged and must attach the statement and version information.
  - Otherwise CC BY-NC-SA 3.0 Taiwan applies.
- **D-074:** ST A\* · RD A\* (non-commercial, share-alike, statement attached) · PD A\* (non-commercial) · SI A\* · EM ? · AA A\* · MT ?
  - Whether embeddings are "adapted material" under share-alike is an open question.
  - ReligionTexts is non-commercial, so the NC clause is compatible today. It blocks any future commercial use.

### BS-05 · SAT Daizōkyō Text Database
- **URL (V):** <https://21dzk.l.u-tokyo.ac.jp/SAT/>, footer "© 1998-2012 All rights reserved".
- **Use:** catalogue and reference only.
- **Note:** SuttaCentral's `sct` root text is derived from "SAT 2018 source texts" and published by SuttaCentral as public domain. CBETA, for the same underlying Taishō text, asserts non-commercial terms and third-party copyright in the Taishō edition.
- **Unresolved legal question:** the copyright status of the digital Taishō text, and of derived corrected editions, across jurisdictions. **[R]** Owner review. For this non-commercial project both routes are usable. Record both positions.

### BS-06 · VRI Tipiṭaka XML
- **URL (V):** <https://github.com/VipassanaTech/tipitaka-xml>, verified commit `05d5d3c7cede65195bebf7e99b1943db80057cc5` (2026-09-16).
  - Scripts include `romn`. MN is in `romn/s0201m.mul.xml` (1,786,586 bytes, UTF-16).
  - Page breaks are marked for the Myanmar, VRI and Thai editions (`<pb ed="M" …/>`).
  - Inline notes give variant readings.
- **Terms (V, README):** free for non-commercial use, with attribution to VRI.
- **Finding (V):** VRI's MN 10 is titled **"Mahāsatipaṭṭhānasuttaṃ"**. Its truths section expands each of the four truths (subheads *Dukkhasaccaniddeso* … *Maggasaccaniddeso*). SuttaCentral's Mahāsaṅgīti MN 10 has the short form. See BUDDHIST_PARALLELS §4.
- **Value:** a second Pali edition for edition-level comparison (D-063 "critical edition" entity).

### BS-07 · Digital Pāḷi Dictionary
- **URL (V):** <https://github.com/digitalpalidictionary/dpd-db>, `LICENSE`: "Copyright (c) Bodhirasa Bhikkhu · SPDX-License-Identifier: CC-BY-NC-SA-4.0".
- **Use:** later lexical and morphological data (LIB-16, TRA-04).
- **D-074:** A\* for every use (non-commercial, share-alike), except MT ?.

### BS-08 · GRETIL
- **URL (V):** <https://gretil.sub.uni-goettingen.de/gretil.html>.
- **TEI files (V, headers read):**

| File | Size | Source edition |
|---|---|---|
| `sa_prajJApAramitAhRdayasUtrasaMkSiptamAtRkA.xml` (Heart Sūtra, short) | 12,191 bytes | Vaidya, *Mahāyāna-sūtra-saṃgraha* I, 1961 |
| `sa_prajJApAramitAhRdayasUtravistaramAtRkA.xml` (Heart Sūtra, long) | — | — |
| `sa_vajracchedikA-prajJApAramitA-gilgit.xml` | 31,599 bytes | G. Schopen, "The Manuscript of the Vajracchedikā Found at Gilgit", 1989 |
| `sa_saddharmapuNDarIkasUtra.xml` | 654,100 bytes | Vaidya 1960 |

- **Licence (V):** every header says "Distributed under a Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International License". It adds that the e-text "was provided to GRETIL in good faith that no copyright rights have been infringed". The underlying editions' rights are therefore not cleared by GRETIL itself.
- **D-074:** A\* for ST, RD, PD, SI and AA (non-commercial, share-alike, attribution) · EM ? · MT ?. The underlying edition rights are ?.

### BS-10 / BS-11 / BS-12 · Gāndhārī
- **gandhari.org (V):** "a digital corpus of all published Gāndhārī texts". It currently lists 391 manuscripts and fragments, 1,234 inscriptions, 901 administrative documents and 337 coin legends. Changes to published texts are documented in footnotes.
  - Catalogue pages are rendered dynamically.
  - **No download, documented API or licence was found.**
  - **[R]** Do not scrape. Contact the editors if Gāndhārī text is needed.
- **SuttaCentral legacy Gāndhārī HTML (V; excluded from acquisition by D-076 as part of `sc-data`):**

| File | Edition (per footer) |
|---|---|
| `gdhp*.html` (Khotan Dharmapada) | Brough 1962, Baums 2014 |
| `g2dhp1-61.html` (British Library Fragment 16) | Lenz 2003 |
| `gf5b.html` (Rhinoceros Sūtra, British Library Fragment 5B) | Salomon 2000 |

  - Each file is "Prepared for SuttaCentral by Ayya Vimala" and links to the gandhari.org catalogue.
  - The markup distinguishes `gap`, `unclear` and `supplied` (compatible with RDR-24).
  - **No licence statement**, and the texts reproduce copyrighted scholarly editions. **Not ingestible** until rights are clarified.
- **EBMP (V):**
  - The project page <https://asian.washington.edu/early-buddhist-manuscripts-project> says the manuscripts "date from the first century BCE to the third century CE" and that results are published by University of Washington Press.
  - **The former address `depts.washington.edu/ebmp` now redirects to `ebmp.org`, a domain-sale page (2026-10-23).**
  - No downloadable transcriptions were found.

### BS-15 · Ukrainian SN 56.11 (Skhidnyi Svit)
- **URL (V):** <https://oriental-world.org.ua/journal/article/view/792>.
- **Citation:** Barkovskyi, M. O. "Дгаммачаккаппаваттана-сутта / Переклад з палі, вступна стаття та коментарі М. О. Барковського". *Skhidnyi Svit* 2025, no. 3 (128): 201–211. DOI [10.15407/orientw2025.03.201](https://doi.org/10.15407/orientw2025.03.201).
- **Licence (V):** DC.Rights "Авторське право (c) 2025 М. О. Барковський" + <https://creativecommons.org/licenses/by-nc/4.0>.
- **Format:** PDF. It has to be segmented manually against ReligionTexts' own segment IDs for SN 56.11 (derived from the PTS or VRI text; see §0).
- **D-074:** A\* for ST, RD, PD, SI, EM and AA (non-commercial, attribution) · MT ?.

## 5. Rights assessment summary

Rows marked *(excluded, D-076)* are historical findings. The independent sources added after D-076 are at the end of the table.

| Source / layer | Licence or statement | Requests (not obligations) | ST | RD | PD | SI | EM | AA | MT |
|---|---|---|---|---|---|---|---|---|---|
| bilara Pali root `ms` *(excluded, D-076)* | Public Domain Mark (`scpub64`) — **but** `scpub38` says CC0 with an AI request | "used in accordance with the values of the Buddhist tradition"; site-level AI request | A | A | A | A | ? | ? | Rq✗ |
| bilara Chinese root `sct` *(excluded, D-076)* | Public Domain Mark (`scpub39`) | Values request; site-level AI request; CBETA/Taishō position (BS-05) | A | A | A | A | ? | ? | Rq✗ |
| bilara translations with the AI clause (en Sujato, en Patton, de Sabbamitta, …; 40 English-worded and 14 de/ta records) *(excluded, D-076)* | CC0 | "**please do not use this work in AI training datasets, for the development of any AI model or algorithm, or in any AI-derived technologies**" | A | A | A | A | **Rq✗** | **Rq✗** | **Rq✗** |
| bilara `ru/sv`, `ru/o` *(excluded, D-076)* | CC0 (Russian statement, no AI clause) | Values request; site-level AI request; `sv` rights chain (below) | A (`sv` ?) | A (`sv` ?) | A (`sv` ?) | A | ? | ? | Rq✗ |
| sc-data parallels *(excluded, D-076)* | Licensing page: "not an 'original creation' … does not fall within the scope of copyright" | Site-level AI request | A | A | A | A | ? | ? | Rq✗ |
| sc-data legacy Chinese HTML (from CBETA) *(excluded, D-076)* | Site: "original texts … are in the public domain"; source CBETA is non-commercial | — | A\* | A\* | A\* | A\* | ? | A\* | ? |
| CBETA XML (BS-04) | CC BY-NC-SA 3.0 TW + non-commercial statement | Keep header and statement intact | A\* | A\* | A\* | A\* | ? | A\* | ? |
| VRI XML (BS-06) | Non-commercial + attribution | — | A\* | A\* | A\* | A\* | ? | ? | ? |
| DPD (BS-07) | CC BY-NC-SA 4.0 | — | A\* | A\* | A\* | A\* | A\* | A\* | ? |
| GRETIL (BS-08) | CC BY-NC-SA 4.0 + good-faith clause | — | A\* | A\* | A\* | A\* | ? | A\* | ? |
| Ukrainian SN 56.11 (BS-15) | CC BY-NC 4.0 | — | A\* | A\* | A\* | A\* | A\* | A\* | ? |
| gandhari.org, SuttaCentral Gāndhārī HTML *(excluded, D-076)*, DSBC, SAT | None found, or "All rights reserved" | — | ? | ? | ? | ? | ? | ? | ? |
| GRETIL PTS edition (BS-20) | CC BY-SA 4.0, © PTS and Dhammakaya Foundation 2015 | Notice also says "for scholarly purposes only" (conflicts with the licence; see §7) | A\* | A\* | A\* | A\* | A\* (?) | A\* | ? |
| GRETIL BJT / SLTP (BS-21, BS-22) | No licence from the SLTP; public domain asserted by Access to Insight and Ānandajoti | GRETIL: "copyright and terms of usage as for source file" | ? | ? | ? | ? | ? | ? | ? |
| Ancient Buddhist Texts (BS-23) | Listed SLTP-derived Pali texts: public domain (per notice); everything else: CC BY-SA 3.0 | Notify the author when the material is used | A\* | A\* | A\* | A\* | A\* (?) | A\* | ? |
| CBETA API (BS-24) | As CBETA (BS-04) | Send a `Referer` header | A\* | A\* | A\* | A\* | ? | A\* | ? |
| Bingenheimer catalogue (BS-26) | "non-commercial use … with this header intact, under the terms of the GNU General Public License" | — | A\* | A\* | A\* | A\* | A\* | A\* | ? |
| Ṭhānissaro translations (BS-28) | CC BY-NC 4.0 | dhammatalks.org treats any sale as commercial | A\* | A\* | A\* | A\* | A\* | A\* | ? |
| BPS translations on Access to Insight (BS-29) | Limited free-distribution licence, "otherwise, all rights reserved" | — | ? | ✗ | ? | ? | ✗ | ✗ | ✗ |

**Site-level request (V, SuttaCentral licensing page, `bilara-data/root/en/site/licensing_root-en-site.json`, item `licensing:27`):**

> "SuttaCentral does not make use of artifically-generated data. We politely request that our content not be scraped or used in any way for the creation of datasets for generative AI or similar. This request applies to those who create applications directly, and those who build apps downstream of AI models that have scraped SuttaCentral's data."

The same page (`licensing:6–11`) says that original SuttaCentral material is CC0, and asks users to provide attribution and "maintain the spirit of the Buddhist tradition". `licensing:24–25` say the original-language texts and the parallels data are outside copyright.

**Three different kinds of finding** (Prompt 02C §7):
1. **Licence obligations:**
   - CBETA, GRETIL, DPD and Skhidnyi Svit: non-commercial and/or share-alike, with attribution.
   - CBETA: keep the header and statement, and do not change the substantive content.
2. **Maintainer or translator requests:**
   - The translator AI clause.
   - The SuttaCentral site-level AI request.
   - "Values of the Buddhist tradition".
   - VRI's attribution request.
   - theravada.ru's link request.
   - The `dpcv`/`bj` requests not to alter or "correct" the text.
3. **Unresolved legal questions:**
   - Taishō digital-text copyright (BS-05).
   - The conflicting Pali root records `scpub38` / `scpub64`.
   - The `ru/sv` rights chain: translated from the copyrighted Ñāṇamoli & Bodhi English, then released by SuttaCentral as CC0.
   - Rights in scholarly Gāndhārī and Sanskrit editions reproduced in SuttaCentral HTML and GRETIL.
   - Whether embeddings count as "adapted material" under share-alike licences.

**Impact on ReligionTexts:**
- Embeddings and the Phase 1 AI relationship explanations (D-056) use AI on passage text.
- For SuttaCentral translations with the AI clause, the request clearly covers this ("any AI-derived technologies").
- For root texts and parallels data, the site-level wording ("datasets for generative AI or similar") is ambiguous for local, non-training use.

**Resolved by D-076 (2026-10-23).** The owner excluded all SuttaCentral and Bilara datasets from acquisition, and SuttaCentral is not contacted. The question raised here in the original 02C findings is therefore closed.

**For the independent sources:** none of them states an AI-specific restriction (§0). Their licence conditions still apply to AI use:
- **non-commercial** terms: CBETA, VRI, Bingenheimer, Ṭhānissaro, GRETIL Sanskrit, DPD;
- **share-alike** terms: PTS/GRETIL, CBETA, Ancient Buddhist Texts.

Whether embeddings count as "adapted material" under share-alike licences remains an open legal question (§7).

## 6. Coverage by D-059 Buddhism category (after D-076)

| D-059 category | Machine-readable original language | Translations (en / uk / ru) | Best independent source | Gap |
|---|---|---|---|---|
| Pali Sutta Piṭaka (DN, MN, SN, AN; KN Dhp, Snp) | **VD**: PTS edition (BS-20, CC BY-SA 4.0 with "scholarly purposes" note); VRI (BS-06, non-commercial); BJT/SLTP (BS-21, rights basis unclear) | en: Ṭhānissaro, selected suttas (BS-28, CC BY-NC 4.0); Ancient Buddhist Texts, selected texts (BS-23, CC BY-SA 3.0) · uk: SN 56.11 only (BS-15) · ru: **none verified** independent of SuttaCentral | BS-20 + BS-06 | No sentence-level segment IDs; uk/ru gaps |
| Parallel Chinese Āgamas | **VD**: CBETA XML or API (BS-04, BS-24, non-commercial), with Taishō line IDs | en: **none verified** with an open licence (BDK © reported, BS-30) · uk/ru: **none** | BS-24 | Open translations |
| Pali–Āgama parallels data | **VD**: Bingenheimer catalogue (BS-26, untyped clusters); Taishō apparatus notes (via BS-24). Reference: Anālayo & Bucknell (BS-27, full/partial) for MN | — | BS-26 + BS-27 + Taishō notes | Relationship type only from scholarship |
| Sanskrit witnesses | Turfan (SHT) fragments: **META** (identifiers via BS-27). Mahāyāna Sanskrit: **VD** (GRETIL, non-commercial) | — | BS-08 | Āgama-parallel Sanskrit text not obtained |
| Gāndhārī witnesses | IW only (gandhari.org). The SuttaCentral HTML is excluded (D-076) | — | — | **No ingestible Gāndhārī text** |
| Selected Mahāyāna sūtras (Heart, Diamond, Lotus) | Chinese **VD** (CBETA, non-commercial); Sanskrit **VD** (GRETIL, non-commercial) | Not researched in depth · uk/ru: none verified | BS-04, BS-08 | Openly licensed translations; manuscript transcriptions |

## 7. Open issues

*Items 1–4 and 6 of the original list concerned SuttaCentral data. They are closed by D-076 and kept below only as a record.*

**Current open issues (independent sources):**
1. **PTS digital edition (BS-20):** the GRETIL notice says CC BY-SA 4.0, but also "for scholarly purposes only". The Pali Text Society's own copyright page uses CC BY-NC terms for its translations. **[R]** Owner review of which statement governs, or a clarification from the Pali Text Society (contacting the PTS is not excluded by D-076). The PTS contact is info@palitextsociety.org (V). See [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) §5.1.
2. **SLTP/BJT (BS-21, BS-22):**
   - No licence was ever stated by the project.
   - Public domain is asserted only by third parties (Access to Insight; Ānandajoti, who writes that the intended licence "seems to have never been stated").
   - GRETIL defers to "the source file".
   - Under D-074 this is **unclear rights**: catalogue it, and ingest only if the owner accepts the public-domain basis.
3. **Non-commercial and share-alike terms:** VRI, CBETA, Bingenheimer, Ṭhānissaro, GRETIL Sanskrit and DPD are non-commercial. PTS/GRETIL, CBETA and Ancient Buddhist Texts are share-alike. These are compatible with the current non-commercial project, but they limit future use. Whether embeddings are "adapted material" under share-alike remains open.
4. **Taishō digital-text rights:** CBETA asserts the Taishō publisher's copyright in its base text and limits use to non-profit purposes.
5. **Bingenheimer catalogue licence wording** combines "non-commercial" with the GNU GPL, which itself has no non-commercial clause. Its clusters do not say how the texts are related.
6. **No sentence-level segment IDs** in any independent Pali or Chinese source. ReligionTexts must derive and document its own segmentation (IMP-08; input for M03).
7. **Translations:**
   - There is no verified openly licensed English translation of MA 98 (BDK reported © — UNV).
   - There is no Russian translation independent of SuttaCentral for MN 10 or MA 98.
   - The only Ukrainian translation is SN 56.11 (BS-15).
8. **Gāndhārī:** no ingestible machine-readable text. The EBMP's former web address is lost. gandhari.org has no stated terms.
9. **Not checked in this pass:**
   - tipitaka.lk (Buddha Jayanti);
   - BUDSIR;
   - 84000 (Tibetan);
   - Sanskrit Āgama fragment editions;
   - older public-domain English translations (for example Lord Chalmers' 1926 Majjhima translation).

**Record of the closed SuttaCentral items:**
- AI-use requests;
- the `scpub38` / `scpub64` conflict;
- the `ru/sv` rights chain (for theravada.ru as well);
- SuttaCentral parallels lacking per-relation citations.

## 8. Sources consulted (accessed 2026-10-23)

All URLs are inline above. Additional pages consulted for orientation only (RS):
- [SuttaCentral wiki: Parallels information](https://github.com/suttacentral/suttacentral/wiki/Parallels-information) (V)
- [CBETA copyright statement](https://www.cbeta.org/copyright.php) (V)
- [SuttaCentral forum: the original Alu Vihara manuscript](https://discourse.suttacentral.net/t/the-original-alu-vihara-manuscript-does-not-exist/13026)
- [Indology list: Anālayo's Comparative Study online (2015)](https://list.indology.info/pipermail/indology/2015-March/040803.html)

## 9. Independent alternatives verified after D-076 (2026-10-23)

### BS-20 · GRETIL: Pali Text Society edition (input by the Dhammakaya Foundation)
- **URLs (V):** index <https://gretil.sub.uni-goettingen.de/gretil.html> (section "Pali"). Files:
  - `gretil/2_pali/1_tipit/2_sut/2_majjh/majjn1ou.htm`: MN vol. I in PTS layout; 1,329,664 bytes; Last-Modified 2016-11-04; SHA-256 `ca14551ad7620b4d812f703913c81589db25793e14e8b6923cae5620a7fcada9`.
  - `…/majjn1pu.htm`: plain floating text.
  - `…/3_samyu/samyu5ou.htm`: SN vol. V.
- **Provenance (V, file header):**
  - MN: "Based on Vol. I, ed. by V. Trenckner, London : Pali Text Society 1888 (Reprinted 1948, 1964, 1979). Input by the Dhammakaya Foundation, Thailand, 1989-1996".
  - SN V: "Based on the edition by L. Feer, London : Pali Text Society 1898".
  - The PTS announced the GRETIL release in 2014 ([INDOLOGY list, R. Gethin](https://list.indology.info/pipermail/indology/2014-October/040062.html)): "made available by the Pali Text Society for scholarly purposes only … the files include the page numbers and line breaks of the printed edition".
- **Licence (V, file header):** "This file is (C) Copyright the Pali Text Society and the Dhammakaya Foundation, 2015. This work is licensed under a Creative Commons Attribution-ShareAlike 4.0 International License. These files are provided by courtesy of the Pali Text Society for scholarly purposes only." GRETIL adds: "THIS GRETIL TEXT FILE IS FOR REFERENCE PURPOSES ONLY! COPYRIGHT AND TERMS OF USAGE AS FOR SOURCE FILE." **The two statements conflict** (§7 item 1).
- **Format (V):** HTML in PTS page layout with `[page 056]` markers and line breaks. The PTS abbreviates repetitions (for example "dh. dh.", "…pe…"). Trenckner's "Various Readings" are **not** included.
- **MN 10 (V):** "10." begins on MN I 55 and ends "SATIPAṬṬHĀNASUTTAṂ DASAMAṂ" on p. 63. The noble-truths section is the **short** form (`catusu ariyasaccesu` on p. 62, no expansion).

### BS-21 · GRETIL: Buddha Jayanti (BJT) edition (input by the Sri Lanka Tripitaka Project)
- **URL (V):** `gretil/2_pali/1_tipit/2_sut/2_majjh/majjhi1u.htm` (MN part 1, suttas 1–76): 1,733,018 bytes; Last-Modified 2016-04-04; SHA-256 `68de54a6826264edfb17c0ec090a054427f7a9d85538272038924eb9bbc37392`.
- **Header (V):** "Input by the Sri Lanka Tripitaka Project", with BJT and PTS volume and page markers (`[BJT Page 134]`, `[PTS Page 055]`) and numbered variant footnotes. The footnotes cite *syā*, *PTS*, *sī.1*, *sī.2* and *machasaṃ*.
- **MN 10 (V):** "1.1.10 Satipaṭṭhānasuttaṃ", BJT pp. 134–154. The noble-truths section is the **short** form. A footnote records that the *machasaṃ* edition (Chaṭṭha Saṅgāyana) titles it **"Mahāsatipaṭṭhānasuttaṃ"**.
- **Licence:** GRETIL: "for reference purposes only … copyright and terms of usage as for source file". No licence document by the SLTP itself was found.
  - **Added 2026-10-23 (Prompt 02D, VA):** the original distributor, the Journal of Buddhist Ethics, "in association with the Sri Lanka Tripitaka Project", stated: "It is freely available for non-commercial purposes as public domain material under the terms of a GNU license" (archived pages of 2000 and 2007). Analysis: [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) §5.2.
  - Access to Insight (BS-22) calls it "a public domain electronic version of the Pali Canon" (V).
  - Ānandajoti (BS-23) writes that the SLTP databases "were released under the terms of the GNU licence, and remain in the public domain (which licence was originally intended is not clear, as it seems to have never been stated …)" (V).
  - **D-074: unclear rights.**

### BS-22 · Access to Insight: SLTP files
- **URL (V):** <https://www.accesstoinsight.org/tipitaka/sltp/>.
- **Content:** the SLTP text "in its raw, unformatted form", with HTML anchors added at PTS page numbers. The page warns that "the SLTP edition is known to contain transcription errors". It is no longer distributed by the Journal of Buddhist Ethics (statement of 2011).
- **Licence (V):** the page text is "free of known copyright restrictions" and calls SLTP "a public domain electronic version". This is a third-party statement.

### BS-23 · Ancient Buddhist Texts (Ānandajoti Bhikkhu)
- **URLs (V):**
  - <https://ancient-buddhist-texts.net/>
  - copyright notice <https://ancient-buddhist-texts.net/Miscellaneous/Copyright-Notice.htm>
- **Licence (V, notice of 26 May 2013):**
  - Pali texts "originally prepared by the Sri Lanka Tripitaka Project" on a stated list (for example BJT Dhammapada, Udāna, Itivuttaka, and the Pali sections of Dhammacakkappavattanasutta and Mahārāhulovādasutta) are treated as public domain.
  - "Everything except for those works … including the introductions, translations, studies, and notes" is under **CC BY-SA 3.0 Unported**, with "attribution … to Anandajoti Bhikkhu" and a request to notify him.
  - Some third-party editions on the site are © the Pali Text Society or others, "used by permission". These are **not** covered by the CC licence.
- **Relevant content (V):**
  - *Mahāsatipaṭṭhānasuttaṁ* (DN 22): an edition with variant readings from BJT, a Thai edition, PTS (Rhys Davids & Carpenter 1903) and a Chaṭṭha Saṅgāyana edition (VRI, Igatpuri 1993), with evaluative comments on each.
  - Dhammacakkappavattanasuttaṁ.
  - **No MN 10** edition was found.
- **Format:** HTML pages (IW).

### BS-24 · CBETA API (Dharma Drum Institute of Liberal Arts)
- **URL (V):** <https://cbdata.dila.edu.tw/stable/>: "CBETA API 4.6.7 · 資料版本: 2026R2". The page asks callers to set an HTTP `Referer` header. The developer repository is <https://github.com/DILA-edu/cbeta-api>.
- **Verified requests:**
  - `GET https://cbdata.dila.edu.tw/stable/works?work=T0026` → `"title":"中阿含經","juan":60`.
  - `GET https://cbdata.dila.edu.tw/stable/juans?work=T0026&juan=24` → JSON `{"num_found":1,…,"results":["<html>…"]}`. That is 185,932 bytes (SHA-256 at retrieval `b2a3e236787ffd42e3fbc4729d363862fd7007563536b240fb5e1b0c32259fdc`), with:
    - Taishō line IDs as `<span class="lb" id="T01n0026_p0582b08">`;
    - punctuation in `<span class="pc">`;
    - note anchors;
    - a back section holding the **Taishō apparatus**: variant readings with sigla 【大】【宋】【元】【明】…, Pali equivalents, and the Taishō editors' notes on Pali parallels.
- **MA 98 (V):** lines `T01n0026_p0582b08`–`p0584b28`. The apparatus note at the start of MA 98 reads **"～M. 10. Satipaṭṭhāna sutta., [No. 125(12.1)]"**.
- **SA 379 (V):** `T0099` fascicle 15, starting at `T02n0099_p0103c13`. Its heading note reads **"S. 56. 11-12. Tathāgatena vuttā."**
- **Terms:** CBETA's (BS-04). The response includes the CBETA statement 【經文資訊】…【其他事項】詳細說明請參閱【財團法人佛教電子佛典基金會資料庫版權宣告】. No AI-specific statement was found.

### BS-25 · Kanseki Repository `KR6a0026`
- **URL (V):** <https://github.com/kanripo/KR6a0026>: 60 files `KR6a0026_001.txt` … `_060.txt` plus `Readme.org`. The Readme lists CBETA and edition branches `T@SONG`, `T@YUAN`, `T@MING`, `T@SHENG` and others.
- **Assessment:** a reformatting of CBETA data. CBETA terms apply. It offers no rights advantage over BS-24.

### BS-26 · Bingenheimer, *A Digital Comparative Catalog of Āgama Literature*, version 3
- **URLs (V):**
  - <https://mbingenheimer.net/tools/comcat/indexComcat.html>
  - download `comcatV3.zip` (49,790 bytes; SHA-256 `a5b7bd76c2386a1935a4d2e1161961bb7066676f6c8913ff3a41a528858e1256`), containing `comcatV3.xml` (418,890 bytes).
- **Provenance (V, page and TEI header):**
  - "mainly a digital reworking" of Anesaki (1908) and Akanuma (1929).
  - The page says Version 3 (2006); the XML title says "Version 3.0 (2003)".
  - Akanuma's addenda are "not yet fully encoded".
- **Licence (V):** "Available for non-commercial use when distributed with this header intact, under the terms of the GNU General Public License."
- **Data model (V):**
  - 4,091 `<cluster>` elements of `<text>` IDs, for example `M010 (Satipaṭṭhānasutta)`, `Zho098 (念處經)`, `Ze12.01`, `Za15.07`, `S56.11`.
  - Relationships are **not typed**. In the page's words, the relation "ranges between complete parallelism, to having only a few lines or even only the topic in common".
- **Clusters used (V):**
  - `D22 · M010 · Zho098 · Ze12.01`;
  - `S56.11 · S56.12 · Za15.07 · Ze19.02 · Tn0109 · Tn0110 · Tn1421-F · Tn1428-G · San010 · Mvg-I`.

### BS-27 · Anālayo & Bucknell, correspondence table for the Majjhima Nikāya
- **URL (V):** <https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/correspondence-table.pdf> (434,500 bytes).
- **Citation:** Anālayo & Roderick S. Bucknell. "Correspondence Table for Parallels to the Discourses of Majjhima Nikāya: Toward a Revision of Akanuma's Comparative Catalogue". *Journal of the Centre for Buddhist Studies, Sri Lanka* (JCBSSL) IV, from p. 215. The year is not verified here.
- **Method (V):** partial parallels are marked with an asterisk, and the distinction "involves some degree of subjectivity".
- **MN 10 row (V, p. 220):**
  - full parallels: MĀ 98 (T I 582b), EĀ 12.1 (T II 568a), DN 22;
  - partial: MN 119; Sanskrit fragments SHT I 614, SHT III 862, SHT V 1180 A1, SHT IV 3039 (footnote 20 also notes an unpublished Hoernle fragment and a Schøyen fragment).

### BS-28 · Ṭhānissaro Bhikkhu translations
- **URLs (V):**
  - MN 10: <https://www.accesstoinsight.org/tipitaka/mn/mn.010.than.html> ("©1995 Thanissaro Bhikkhu … licensed under a Creative Commons Attribution-NonCommercial 4.0 International License").
  - SN 56.11: <https://www.accesstoinsight.org/tipitaka/sn/sn56/sn56.011.than.html> (©1993, CC BY-NC 4.0).
  - Site-wide statement (V, <https://www.dhammatalks.org/>): all content "is meant to be released under the Creative Commons Attribution-NonCommercial 4.0 Unported License". "The author and copyright holder … considers any sale, including by non-profit entities for non-profit purposes, to be 'Commercial'".
- **Notes:**
  - The MN 10 translation notes that the noble-truths expansion is in DN 22, so it follows the short form.
  - It is a translation of the Pali; the base edition is not stated on the page.
  - No AI-specific statement was found.

### BS-29 to BS-31 · Not usable
- **BS-29**, Nyanasatta (BPS Wheel 19, 1993) and Soma (BPS 1981) on Access to Insight: "Copyright © … Buddhist Publication Society. Used with permission." The licence allows limited free copies and ends "Otherwise, all rights reserved."
- **BS-30**, BDK *Madhyama Āgama* vol. II (2020): rights reported as fully reserved (RS). Volume III's digital edition reportedly carries CC BY-SA 4.0 (RS). The official site returned HTTP 403.
- **BS-31**, mirrors of SuttaCentral data, for example the dhammatalks.net copy of SuttaCentral 2016: excluded by D-076. Translations first published elsewhere but distributed through SuttaCentral are treated as excluded as well, including the `ru/sv` and `ru/o` translations. **[R]** Check the provenance of any aggregator before use.
