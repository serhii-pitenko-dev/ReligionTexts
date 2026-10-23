# Licensing Assessment — Proposed MVP Datasets (M02, Prompt 02D)

**Research date:** 2026-10-23 (some licence texts were verified on 2026-10-22 in Prompt 02B; that date is noted where it applies).
**Status:** consolidated research findings for owner review. **This is a research-level reading of published terms, not a legal determination.** Recommendations are marked **[R]**.
Related: [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) (S-xx) · [BUDDHIST_SOURCES.md](BUDDHIST_SOURCES.md) (BS-xx) · [LANGUAGE_COVERAGE.md](LANGUAGE_COVERAGE.md) · [SOURCE_FORMAT_ANALYSIS.md](SOURCE_FORMAT_ANALYSIS.md) · [DECISIONS D-054, D-074, D-076](../DECISIONS.md) · [REQUIREMENTS LIB-13, IMP-03, SEC-04](../REQUIREMENTS.md)

## 1. Scope and method

- **What is covered:** every dataset proposed for the Christianity MVP ([CHRISTIAN_VARIANTS §5](CHRISTIAN_VARIANTS.md)) and the Buddhism MVP ([BUDDHIST_PARALLELS §7](BUDDHIST_PARALLELS.md)), plus the main alternatives that were considered.
- **How it was assessed:**
  - Terms were read from the **official licence statements**: file headers, licence files, terms pages and the institutions' own websites.
  - Each use listed in Prompt 02D was assessed separately, following D-074 and LIB-13.
- **Interpreting licences for AI use:**
  - Creative Commons licences grant the right to reproduce, adapt and share. They contain no AI-specific clause.
  - Creative Commons' own guidance ("Using CC-licensed Works for AI Training", 2025, CC BY 4.0, [PDF](https://creativecommons.org/using-cc-licensed-works-for-ai-training/), V) takes a conservative approach. Under it, attribution should be tied to RAG outputs where possible. ShareAlike applies when adapted outputs or models are **shared publicly**. NonCommercial "applies to all uses requiring permission under copyright".
  - This assessment follows that conservative reading.
  - **Where terms are not a CC licence and say nothing about AI** (VRI, the SLTP), silence is recorded as **uncertain**. It is never read as either permission or prohibition (Prompt 02D §2).
- **Ancient work and modern edition are separate questions.** The ancient texts themselves are not in copyright. The rights questions concern the **modern printed editions, digital inputs, corrections, markup and translations**.

## 2. Legend

**Use cells:**

| Code | Meaning |
|---|---|
| **Y** | Allowed by the stated terms, subject to the attribution and notice conditions in §4 |
| **Y-NC** | Allowed only for non-commercial purposes |
| **Y-SA** | Allowed. ShareAlike applies if adapted material (including public outputs, conservatively) is shared |
| **Y-NC-SA** | Both of the above |
| **Y-V** | Allowed only verbatim. No adaptations may be shared (NoDerivatives and similar) |
| **?** | Terms are silent or ambiguous. Not explicitly authorized and not explicitly prohibited |
| **N** | Not allowed without permission |
| **EX** | Excluded by owner decision (D-076) |
| **—** | Not applicable |

**Eligibility classes** (Prompt 02D §3):
- **VS** — Verified suitable under stated conditions
- **CS** — Conditionally suitable
- **RC** — Requires clarification or permission
- **EX** — Excluded by owner decision
- **NS** — Not suitable
- **IE** — Insufficient evidence

## 3. Summary matrix

Columns: **St** storage · **Disp** public display · **Redist** redistribution · **Srch** standard text search · **Emb** vector embeddings · **RAG** RAG and non-training LLM analysis · **Train** model training or fine-tuning · **Com** commercial use · **Auto** automated-download restrictions.

### 3.1 Christianity MVP

| # | Dataset | St | Disp | Redist | Srch | Emb | RAG | Train | Com | Auto | Class |
|---|---|---|---|---|---|---|---|---|---|---|---|
| C1 | NTVMR transcriptions (INTF): P66, P75, 01, 03, 05 (John 7–8); optional 01–05, 019, 032, 044 (Mark 16) | Y | Y | Y | Y | Y | Y | Y | Y | **robots.txt disallows `/community/vmr/api/`; bulk users must contact the INTF** | **CS** |
| C2 | NTVMR manuscript metadata (INTF Liste) | ? | ? | ? | ? | ? | ? | ? | ? | As C1 | **RC** |
| C3 | CNTR transcriptions (cross-check) | Y | Y-SA | Y-SA | Y | Y-SA | Y-SA | Y-SA | Y-SA | None found (GitHub) | **VS** |
| C4 | SBLGNT text and apparatus | Y | Y | Y | Y | Y | Y | Y | Y | None found (GitHub) | **VS** |
| C5 | Robinson–Pierpont 2018 | Y | Y | Y | Y | Y | Y | Y | Y | None found (GitHub) | **VS** |
| C6 | World English Bible `engwebp` | Y | Y | Y | Y | Y | Y | Y | Y | None for general agents | **VS** (name is a trademark) |
| C7 | Russian Synodal `russyn` | Y | Y | Y | Y | Y | Y | Y | Y | As C6 | **VS** |
| C8 | Ukrainian Kulish/Puluj `ukr1871` | Y | Y | Y | Y | Y | Y | Y | Y | As C6 | **VS** |
| C9 | Coptic SCRIPTORIUM, Gospel of Thomas (TEI) | Y | Y | Y | Y | Y | Y | Y | Y | None found (GitHub raw) | **VS** |
| C10 | Mattison, Gospel of Thomas (English) | Y | Y | Y | Y | Y | Y | Y | Y | Standard Squarespace rules; content pages allowed | **VS** |

### 3.2 Buddhism MVP and alternatives

| # | Dataset | St | Disp | Redist | Srch | Emb | RAG | Train | Com | Auto | Class |
|---|---|---|---|---|---|---|---|---|---|---|---|
| B1 | PTS edition on GRETIL: MN vol. I (and SN vol. V) | ? | ? | ? | ? | ? | ? | ? | ? | No robots.txt | **RC** |
| B2 | VRI Chaṭṭha Saṅgāyana XML (`tipitaka-xml`) | Y-NC | Y-NC | Y-NC | Y-NC | ? | ? | ? | N | robots.txt allows all (tipitaka.org); GitHub | **CS** |
| B3 | SLTP / BJT text (GRETIL, Access to Insight) | ? (Y-NC per distributor) | ? | ? | ? | ? | ? | ? | ? | No robots.txt | **RC** |
| B4 | tipitaka.lk proofread BJT (JSON, Sinhala script) | Y | Y-V | Y-V | Y | ? | ? | N (conservative) | Y-V | GitHub | **CS** (verbatim only) |
| B5 | CBETA XML P5 / CBETA API: T 26 (MA 98), T 99 (SA 379), apparatus | Y-NC | Y-NC | Y-NC-SA | Y-NC | Y-NC (?) | Y-NC-SA (?) | ? | N | API asks for a `Referer` header; robots none | **CS** |
| B6 | Bingenheimer, *Digital Comparative Catalog* v3 | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | ? | N | robots allows all | **CS** |
| B7 | Scholarly references: Anālayo 2011; Anālayo & Bucknell; Anālayo 2012; Taishō notes | Citation | Citation | — | — | — | Citation | — | — | — | **VS** (citation only; full texts not ingested) |
| B8 | Ṭhānissaro: MN 10, SN 56.11 (English) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | N | No restrictions for general agents | **CS** |
| B9 | Barkovskyi 2025: SN 56.11 (Ukrainian, PDF) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | N | robots allows content | **CS** |
| B10 | Chalmers 1926, *Further Dialogues* vol. 1 (archive.org scan and OCR) | ? | ? | ? | ? | ? | ? | ? | ? | archive.org terms (not reviewed) | **IE** |
| B11 | BDK *Madhyama Āgama* vol. II (English, includes MA 98) | N (reported) | N | N | N | N | N | N | N | bdkamerica.org returned HTTP 403 | **IE** |
| B12 | Buddhist Publication Society translations on Access to Insight (Nyanasatta, Soma) | ? | N | N | ? | N | N | N | N | — | **NS** |
| B13 | SuttaCentral / Bilara: root texts, translations, `sc-data` parallels, API, mirrors, SuttaCentral-distributed translations (e.g. `ru/sv`, `ru/o`) | EX | EX | EX | EX | EX | EX | EX | EX | — | **EX** |

### 3.3 Other sources considered (not in the MVP)

| Dataset | Terms (short) | Class |
|---|---|---|
| Codex Sinaiticus XML (S-04) | CC BY-NC-SA 3.0 | CS (non-commercial); not needed |
| STEPBible TAGNT (S-08) | CC BY 4.0 + "please do not redistribute" request | CS (do not republish raw files) |
| IGNTP transcriptions (S-05) | CC BY 4.0 (archived statement); server unreachable | IE |
| SAT Daizōkyō database (BS-05) | "© 1998-2012 All rights reserved" | NS (catalogue only) |
| GRETIL Sanskrit Mahāyāna texts (BS-08) | CC BY-NC-SA 4.0 + "good faith" clause | CS (later phase) |
| Digital Pāḷi Dictionary (BS-07) | CC BY-NC-SA 4.0 | CS (later phase) |
| gandhari.org (BS-10) | No terms found | IE |
| Kanseki Repository `KR6a0026` (BS-25) | Derived from CBETA | As B5 |
| CSNTM images (S-15) | Permission required | NS |

## 4. Dataset records

### 4.1 Christianity

**C1 · NTVMR transcriptions**
- **Institution:** Institut für Neutestamentliche Textforschung (INTF), Münster.
- **Dataset:** INTF transcriptions, TEI `teiraw`, per witness and passage.
- **Source URL:** `https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=…&indexContent=…&format=teiraw&joinParts=true`.
- **Terms:** each TEI header states "(C) 2026 Institut für Neutestamentliche Textforschung. This work is licensed under a Creative Commons Attribution 4.0 … License" → <https://creativecommons.org/licenses/by/4.0/> (V 2026-10-22).
- **Copyright holder:** INTF.
- **Restrictions:** none beyond CC BY.
- **Attribution:** INTF, licence, and a note of changes.
- **Automated download (V 2026-10-23, <https://ntvmr.uni-muenster.de/robots.txt>):**
  - The file says: "The web-service API is not for search-engine crawling … Bulk data consumers: please contact the INTF, or use the documented exports rather than walking the API". It sets `Disallow: /community/vmr/api/` and `Crawl-delay: 10`.
  - **[R]** Contact the INTF before any automated retrieval. Keep MVP requests few and spaced.
- **Classification:** CS (the licence is verified; the acquisition route needs INTF agreement).

**C2 · NTVMR metadata**
- `…/metadata/manuscript/get/?docID=…&format=json&detail=3`.
- No licence is stated in the JSON. INTF catalogue data.
- **[R]** Store it as factual metadata with attribution, and ask the INTF before republishing it in bulk.
- **Classification:** RC.

**C3 · CNTR**
- **Institution:** Center for New Testament Restoration (Alan Bunning).
- **Source:** <https://github.com/Center-for-New-Testament-Restoration/transcriptions>.
- **Terms:** `LICENSE.md` = CC BY-SA 4.0 (V 2026-10-22). Holder: Alan Bunning.
- **Attribution:** author and CNTR, with changes indicated. Adapted data must stay under CC BY-SA 4.0.
- **Classification:** VS.

**C4 · SBLGNT**
- **Institution:** Society of Biblical Literature / Faithlife.
- **Source:** <https://github.com/Faithlife/SBLGNT> (`data/sblgnt`, `data/sblgntapp`).
- **Terms:** `LICENSE` = CC BY 4.0 (V 2026-10-22). Editor: M. W. Holmes.
- **Classification:** VS.

**C5 · Robinson–Pierpont 2018**
- **Source:** <https://github.com/byztxt/byzantine-majority-text>.
- **Terms:** `LICENSE.txt` = Unlicense ("Public Domain") (V 2026-10-22).
- **Classification:** VS.

**C6–C8 · eBible.org translations**
- **Sources:** `https://ebible.org/Scriptures/{engwebp,russyn,ukr1871}_usfx.zip`; terms `https://ebible.org/{id}/copyright.htm` (V 2026-10-22/23).
- **C6 WEB:**
  - "in the Public Domain".
  - "'World English Bible' is a Trademark of eBible.org". If the text is changed, it must not be called the World English Bible.
- **C7 Synodal:** public domain per the eBible catalogue and copyright page. Catalogue `Certified=False`.
- **C8 Kulish/Puluj:** package metadata: "translated by P. Kulish and I. Pulyu in 1905", `dateCompleted` 1905, copyright "Public Domain".
- **Automated download:** ebible.org `robots.txt` restricts only Baiduspider.
- **Integrity:** packages ship `signature.txt.asc` and `keys.asc` (V, `ukr1871_usfx.zip`).
- **Classification:** VS.

**C9 · Coptic SCRIPTORIUM, Gospel of Thomas**
- **Source:** `https://raw.githubusercontent.com/CopticScriptorium/corpora/master/thomas-gospel/thomas.gospel_TEI/thomas_gospel.xml`.
- **Terms:** TEI `<licence target="https://creativecommons.org/licenses/by/4.0/">` (V 2026-10-22). Editors: Dilley et al.
- **Classification:** VS.

**C10 · gospels.net (Mattison)**
- **Source:** <https://www.gospels.net/thomas>.
- **Terms:** "committed to the public domain and may be freely copied and used, changed or unchanged, for any purpose" (V 2026-10-22).
- **Automated download (V 2026-10-23):** AI crawler names are listed in the **same group** as `User-agent: *`, so they get the same narrow rules as everyone else (`/config`, `/search`, `/api/`, …). Content pages are not blocked.
- **Classification:** VS.

### 4.2 Buddhism

**B1 · PTS edition on GRETIL** — see §5.1.

**B2 · VRI Tipiṭaka XML**
- **Institution:** Vipassana Research Institute.
- **Dataset:** Chaṭṭha Saṅgāyana digital text (the CSCD lineage), `romn/s0201m.mul.xml` etc., at commit `05d5d3c`.
- **Source:** <https://github.com/VipassanaTech/tipitaka-xml>.
- **Terms (V):** README: "These files are made freely available for non-commericial use. Please attribute Vipassana Research Institute when incorporating these files into your projects." No `LICENSE` file. tipitaka.org shows no separate terms (its `/about` and `/copyright` paths return 404).
- **Copyright holder:** VRI (implied; not formally stated).
- **Restrictions:** non-commercial. The README also asks users to keep in sync with corrections.
- **AI analysis:** see §5.3.
- **Classification:** CS.

**B3 · SLTP / BJT** — see §5.2.

**B4 · tipitaka.lk**
- **Institution:** Path Nirvana Foundation (tipitaka.lk).
- **Dataset:** proofread Buddha Jayanti Tripiṭaka, Pali in **Sinhala script**, with a Sinhala translation, as JSON (`public/static/text/mn-1.json` contains MN 10 at BJT p. 134; commit `4fe56eb`).
- **Source:** <https://github.com/pathnirvana/tipitaka.lk>.
- **Terms (V, `LICENSE.md`):**
  - "Creative Commons Attribution-NoDerivatives 4.0 … only covers the Buddha Jayanthi Pali text";
  - "Modifications are not allowed";
  - "You should have an automated script … to keep the text in sync";
  - "Attribution should be given to tipitaka.lk".
- **Implications:**
  - Roman-script display would need **transliteration**, which is an adaptation. Sharing it publicly is not permitted without permission.
  - Embeddings and AI analysis are not addressed. Creative Commons' conservative guidance excludes ND works from training.
- **Classification:** CS for verbatim Sinhala-script storage and display only. RC for transliteration or AI use.

**B5 · CBETA** — see §5.3.
- **Copyright holder:** CBETA Foundation (財團法人佛教電子佛典基金會) for the digital edition. CBETA names Daizō Shuppan (大藏出版株式會社 ©) for the Taishō base text.
- **Contact:** service@cbeta.org (TEI `<distributor>`).

**B6 · Bingenheimer catalogue**
- **Source:** <https://mbingenheimer.net/tools/comcat/comcatV3.zip>.
- **Terms (V, TEI header):** "Available for non-commercial use when distributed with this header intact, under the terms of the GNU General Public License". The GPL itself has no non-commercial clause, so the wording is internally inconsistent.
- **Holder:** M. Bingenheimer (digital version). The underlying catalogues are Anesaki 1908 and Akanuma 1929.
- **Classification:** CS.

**B7 · Scholarly references**
- Anālayo 2011 (© Dharma Drum; free author PDFs); Anālayo & Bucknell (*JCBSSL* IV); Anālayo 2012 (*JOCBS* 3); Taishō apparatus notes via CBETA.
- Use as **bibliographic evidence and short quotations**, not as ingested text.
- **Classification:** VS (citation only).

**B8 · Ṭhānissaro Bhikkhu**
- **Sources:** Access to Insight pages `mn.010.than`, `sn56.011.than`; dhammatalks.org.
- **Terms (V):** "licensed under a Creative Commons Attribution-NonCommercial 4.0 International License"; ©1995 (MN 10), ©1993 (SN 56.11).
- **Site-wide statement (dhammatalks.org):** "considers any sale, including by non-profit entities for non-profit purposes, to be 'Commercial'".
- **Classification:** CS.

**B9 · Barkovskyi 2025**
- *Skhidnyi Svit* 2025 no. 3, DOI 10.15407/orientw2025.03.201.
- "Авторське право (c) 2025 М. О. Барковський" + CC BY-NC 4.0 (V).
- **Classification:** CS.

**B10 · Chalmers 1926**
- archive.org items `in.gov.ignca.9135` (vol. 1, 1926; scan, OCR text, EPUB) and `Chalmers-MN`. No rights metadata on either.
- Public-domain status depends on the author's death date (reported as 1938; RS) and on jurisdiction. The OCR quality has not been checked.
- **Classification:** IE.

**B11 · BDK *Madhyama Āgama* vol. II** — "© 2020 by Bukkyō Dendō Kyōkai and BDK America … all rights reserved" (RS, third-party copy). **Classification:** IE.

**B12 · BPS translations** — "Copyright © … Buddhist Publication Society … Otherwise, all rights reserved" (V 2026-10-23). **Classification:** NS.

**B13 · SuttaCentral / Bilara** — excluded by D-076 (§5.4).

## 5. Owner-directed analyses

### 5.1 PTS / GRETIL: licensing ambiguity (B1)

- **Dataset:** `gretil/2_pali/1_tipit/2_sut/2_majjh/majjn1ou.htm`: MN vol. I, "Based on Vol. I, ed. by V. Trenckner, London : Pali Text Society 1888 (Reprinted 1948, 1964, 1979). Input by the Dhammakaya Foundation, Thailand, 1989-1996".
- **Statements in the same file header (V):**
  1. "This file is (C) Copyright the Pali Text Society and the Dhammakaya Foundation, 2015."
  2. "This work is licensed under a Creative Commons Attribution-ShareAlike 4.0 International License."
  3. "These files are provided by courtesy of the Pali Text Society for scholarly purposes only."
  4. GRETIL: "THIS GRETIL TEXT FILE IS FOR REFERENCE PURPOSES ONLY! COPYRIGHT AND TERMS OF USAGE AS FOR SOURCE FILE."
- **Context (V):**
  - The PTS's 2014 announcement (R. Gethin, [INDOLOGY](https://list.indology.info/pipermail/indology/2014-October/040062.html)) says the files are "made available by the Pali Text Society for scholarly purposes only".
  - The PTS copyright page (<https://palitextsociety.org/copyright-information/>) lists **other** PTS works under CC BY-NC 3.0 and 4.0. It does not mention the GRETIL files.
- **Assessment:** statements 2 and 3 conflict. Neither is treated as overriding the other (owner instruction). **Classification: RC.** The file is **not** marked approved for production ingestion.
- **Rights holders:**
  - The Pali Text Society (registered charity no. 262216) and the Dhammakaya Foundation, Thailand, for the 2015 digital file.
  - The underlying printed edition is Trenckner's 1888 PTS edition. Whether that edition is still protected anywhere was not determined.
  - The ancient text itself is not in copyright.
- **Is clarification possible?** Yes.
  - The PTS publishes a contact address (V): **info@palitextsociety.org**, postal address c/o Gravita Oxford LLP, 40–41 Park End Street, Oxford OX1 1JD.
  - GRETIL publishes **gretil(at)sub(dot)uni-goettingen(dot)de** for rights questions (BS-08 headers).
  - D-076 forbids contacting only SuttaCentral. **[R]** The owner decides whether to ask the PTS which statement governs, and whether storage, display, indexing, embeddings and non-training LLM analysis count as "scholarly purposes".
- **Meanwhile:** use VRI (B2) as the primary Pali text for the MVP, and keep PTS page references as **locators** (citing a page number does not require a licence).

### 5.2 Sri Lanka Tripitaka Project (B3)

- **Three layers, kept distinct:**

| Layer | Facts |
|---|---|
| Ancient work | Not in copyright |
| Printed edition | Buddha Jayanti Tripiṭaka Series, 58 volumes, "published under the patronage of the government of Sri Lanka (Ceylon) during the 1960s and 1970s" |
| Digital input (SLTP) | Keyed 1991–1994 at the Sri Vajiragnana Dharmayatanaya, Maharagama, "under the auspices of Venerable Madihe Paññâsîha Mahâ Nâyaka Thera … with financial sponsorship from the Chandraratne family" |

  Later copies: a Unicode HTML conversion of 2005 (Nobumi Iyanaga), GRETIL's copy (Last-Modified 2016-04-04) and Access to Insight's copy (revised 2013). All facts in this table are VA from the archived JBE pages (2000, 2007).
- **The primary distributor's statement (VA):** the Journal of Buddhist Ethics, "in association with the Sri Lanka Tripitaka Project", said: "It is freely available for non-commercial purposes as public domain material under the terms of a GNU license."
  - Sources: <http://web.archive.org/web/20001211142300/http://www.jbe.gold.ac.uk:80/palicanon.html> and <http://web.archive.org/web/20070213111029/http://www.buddhistethics.org:80/palicanon.html>.
  - The same pages say the data was "semi-proof-read".
- **Assessment:**
  - The statement mixes "public domain", "non-commercial" and an unspecified "GNU license". It does not establish a clear grant.
  - The third-party statements add nothing beyond it: Access to Insight says "public domain electronic version"; Ānandajoti says "which licence was originally intended is not clear".
  - The rights in the printed BJT edition (Sri Lankan government patronage) were not determined.
- **Classification: RC.** Keep it as a candidate. Do not treat it as public domain.
  - **[R]** If needed, clarification could come from the successors of the SLTP or the IBRIC (Colombo; contacts listed only in archived pages, not verified as current).
  - tipitaka.lk (B4) is the actively maintained, **proofread** BJT text under an explicit licence (CC BY-ND 4.0).

### 5.3 VRI and CBETA: local processing and AI (B2, B5)

| Use | VRI (README terms) | CBETA (CC BY-NC-SA 3.0 TW + CBETA statement) |
|---|---|---|
| Local storage and copying for a non-commercial project | Covered by "freely available for non-commercial use" | Covered by the CC grant (NC) |
| Full-text and trigram indexing | Plain reading: a non-commercial *use*. Not specifically addressed | Covered by the CC grant (NC). Indexes are derived data kept locally |
| Vector embeddings (local, not distributed) | **Not addressed.** Plausibly within "use", but not explicitly authorized → **?** | CC grant covers reproduction and adaptation. ShareAlike applies only if adapted material is **shared**. Conservatively **Y-NC**, with a note that whether embeddings are adaptations is unsettled |
| RAG / non-training LLM analysis (local inference) | **?** Not addressed | **Y-NC**. If outputs that quote or adapt the text are shown publicly, attribution and (conservatively) ShareAlike apply. CBETA also asks that redistributed or reprocessed text keep its "實質內容" (substantive content) unchanged and carry the CBETA statement |
| Model training or fine-tuning | **?** (not planned) | **?** (not planned). The NC condition would apply in any case |
| Redistribution | Non-commercial, with VRI attribution | Non-commercial, share-alike, with the CBETA statement and version information; no substantive change |
| Commercial use | **Not permitted** | Requires consent of CBETA **and** the base-text rights holder |

- **Uncertainty kept explicit:** neither source states anything about AI. This report does not treat that silence as permission (Prompt 02D §8).
- **[R]** For an unambiguous basis, the owner may ask VRI and CBETA (service@cbeta.org) to confirm that local indexing, embeddings and non-training LLM analysis in a non-commercial research tool are acceptable.

### 5.4 SuttaCentral and Bilara (B13): excluded by D-076

- Not acquired for any purpose.
- Previous findings are kept only as historical notes ([BUDDHIST_SOURCES](BUDDHIST_SOURCES.md) BS-01 to BS-03, BS-11; [BUDDHIST_PARALLELS](BUDDHIST_PARALLELS.md) Appendix A).
- Translations first published elsewhere but distributed through SuttaCentral (e.g. Russian `sv` from theravada.ru, `o` from Dhamma.gift) are treated as excluded. They are not acquired from the original sites either.
- SuttaCentral is not contacted.

## 6. Suitability for a future commercial deployment

| Status | Datasets |
|---|---|
| **Usable commercially under their conditions** | NTVMR transcriptions (CC BY; INTF contact for acquisition), SBLGNT (CC BY), RP2018 (public domain), WEB / Synodal / Kulish (public domain; WEB trademark rule), Coptic SCRIPTORIUM Thomas (CC BY), Mattison Thomas (public domain), CNTR (CC BY-SA: commercial use allowed, share-alike applies), tipitaka.lk (CC BY-ND: commercial use allowed, verbatim only) |
| **Not usable commercially without permission** | VRI (non-commercial), CBETA (non-commercial; base-text holder consent), Bingenheimer catalogue (non-commercial wording), Ṭhānissaro (CC BY-NC), Barkovskyi (CC BY-NC), Codex Sinaiticus XML (NC-SA), GRETIL Sanskrit (NC-SA), DPD (NC-SA) |
| **Unresolved** | PTS/GRETIL (B1), SLTP (B3), NTVMR metadata (C2), Chalmers 1926 (B10) |

**Consequence:** the **Christianity MVP** can be built entirely from sources that also permit commercial use. The **Buddhism MVP** cannot, today. No verified source of the Chinese Āgama text permits commercial use, and the Pali options are non-commercial (VRI), unresolved (PTS, SLTP) or verbatim-only in Sinhala script (tipitaka.lk). This matters only if the owner's future plans include commercial use (D-054 concerns deployment, not business model).

## 7. Decisions for the owner before implementation

1. **PTS (B1):** ask the Pali Text Society, or keep PTS as locator-only and use VRI as the primary Pali text? **[R]** The latter for the MVP, with a PTS inquiry in parallel.
2. **SLTP (B3):** keep as a catalogue-only candidate? **[R]** Yes. Consider tipitaka.lk if Sinhala-script verbatim display is acceptable.
3. **AI processing of non-commercial sources (VRI, CBETA, Bingenheimer, Ṭhānissaro, Barkovskyi):** accept the conservative reading in §5.3, or require written confirmation from VRI and CBETA first?
4. **NTVMR:** contact the INTF before automated retrieval, as its robots.txt asks? **[R]** Yes.
5. **Commercial outlook:** confirm that non-commercial terms are acceptable for the foreseeable project lifetime (§6).

## 8. Sources (verification dates)

- **Licence statements:** in each dataset's header or licence file, as cited in §4 (2026-10-22/23).
- **robots.txt files (2026-10-23):**
  - <https://ntvmr.uni-muenster.de/robots.txt>
  - <https://www.gospels.net/robots.txt>
  - <https://www.dhammatalks.org/robots.txt>
  - <https://ebible.org/robots.txt>
  - <https://tipitaka.org/robots.txt>
  - <https://cbdata.dila.edu.tw/robots.txt>
  - <https://www.cbeta.org/robots.txt>
  - <https://mbingenheimer.net/robots.txt>
  - <https://oriental-world.org.ua/robots.txt>
  - No robots.txt at gretil.sub.uni-goettingen.de or accesstoinsight.org.
- **Interpretation:**
  - Creative Commons, "Using CC-licensed Works for AI Training" (2025), <https://creativecommons.org/using-cc-licensed-works-for-ai-training/>.
  - CBETA copyright statement <https://www.cbeta.org/copyright.php>.
  - CBETA distribution rules <https://www.cbeta.org/cd/distribute.php>.
- **Contacts:** <https://palitextsociety.org/contact/> (V).
