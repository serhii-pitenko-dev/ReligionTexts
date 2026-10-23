# Initial Corpus — Recommended MVP Corpus (M02 final, Prompt 02E)

**Date:** 2026-10-23 · **Status:** **approved by the owner as the target MVP scope (D-097, resolving OQ-13).** It is **not** a blanket import authorization: **no dataset is authorized for ingestion by this document.** Each dataset is imported only after its rights evaluation and usage authorizations are recorded, and OQ-40–OQ-44 still block the affected datasets. Recommendations are marked **[R]**.
Related: [SOURCE_CATALOG](SOURCE_CATALOG.md) · [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) · [LANGUAGE_COVERAGE](LANGUAGE_COVERAGE.md) · [TEXTUAL_VARIANTS_CASE_STUDIES](TEXTUAL_VARIANTS_CASE_STUDIES.md) · [SOURCE_FORMAT_ANALYSIS](SOURCE_FORMAT_ANALYSIS.md) · [DOMAIN_IMPLICATIONS](DOMAIN_IMPLICATIONS.md) · [DECISIONS D-059, D-070, D-074, D-076](../DECISIONS.md)

## 1. Planning assumptions (from Prompt 02E §1; not approved decisions)

- **PTS on GRETIL:** references only (page numbers as locators) until its conflicting terms are clarified.
- **SLTP:** catalogue only until the rights in the edition are verified.
- **VRI:** conditional non-commercial candidate. AI-processing rights need further clarification.
- **CBETA:** conditional non-commercial candidate, subject to its exact terms, attribution and ShareAlike.
- **NTVMR:** contact the INTF before any automated or bulk retrieval. Access restrictions are not bypassed.
- **D-076:** no SuttaCentral or Bilara data, and no mirrors of it.
- **Commercial rights** are not needed for the non-commercial MVP. The constraints are stated, not hidden.

These assumptions are **not** permission to ingest. **The MVP is not Phase 1 completion** (D-070).

## 2. Readiness levels

| Level | Meaning |
|---|---|
| **R1 Ingestion-ready once the owner authorizes the dataset** | Licence verified; only the owner's per-dataset authorization at import is needed (D-097) |
| **R2 Research-ready; ingestion needs a permission or an owner decision** | Usable in principle; a named condition is open |
| **R3 Reference only** | Cited as evidence or locators; text not ingested |
| **R4 Catalogue only** | Recorded; not ingested |
| **EX** | Excluded by D-076 |

**No dataset is authorized for actual ingestion until its own rights record and usage authorizations are recorded** (D-097: the corpus is approved as a target scope only) and the permissions listed in §6 are in place for R2 items.

## 3. Christianity

### 3.1 Overview

| Role | Recommended | Level |
|---|---|---|
| Canonical Gospel | **Gospel of John**: chapters 7–8 in witnesses; the whole Gospel in editions and translations | — |
| Original-language witnesses (≥ 2) | **P66, P75, 01 (ℵ), 03 (B), 05 (D)**: NTVMR transcriptions | R2 (INTF contact) |
| Independent cross-check | CNTR transcriptions of the same witnesses | R1 (share-alike) |
| Editions | SBLGNT; Robinson–Pierpont 2018 | R1 |
| Real textual variant | **John 7:53–8:11** (present / absent / physically missing), plus the smaller variants in 7:52 and 8:12, including correction layers | — |
| Translations | WEB (en), Synodal (ru), Kulish/Puluj 1905 (uk) | R1 |
| Non-canonical Gospel | **Gospel of Thomas**: Coptic NHC II (Coptic SCRIPTORIUM); English: Mattison | R1 |
| Optional second variation | Mark 16:6–20 in 01, 02, 03, 04, 05, 019, 032, 044 | R2 (INTF contact) |

### 3.2 Dataset records

| ID | Work · edition | Source · acquisition | Lang. | Coverage | Licence · provenance | AI processing | Permissions needed | Import complexity | Why needed |
|---|---|---|---|---|---|---|---|---|---|
| IC-C1 | John: INTF transcriptions of P66 (10066), P75 (10075), 01 (20001), 03 (20003), 05 (20005) | NTVMR API, `transcript/get/?docID=…&indexContent=John.7` (and `John.8`) `&format=teiraw`. Store raw TEI and SHA-256 | grc | Verified for John 7:52–8:12 in all five; John 7–8 complete for P66. Wider coverage to be checked per chapter | CC BY 4.0 (TEI header), © INTF | **Eligible** (CC BY; attribute per output) | **Contact the INTF** before automated retrieval (robots.txt) | **High**: TEI, two verse-label conventions, correction layers, "no data" placeholders, supplied/unclear text | Two or more authentic witnesses; the core of textual history |
| IC-C2 | Manuscript metadata for the five witnesses (dates, holdings, contents) | NTVMR metadata API (`format=json&detail=3`) | — | 5 records | No licence stated | Factual metadata | Clarify with the INTF before bulk reuse. **[R]** Record the few facts as cited metadata | Low | Witness dates and holdings (LIB-11) |
| IC-C3 | CNTR transcriptions of P66, P75, 01, 03, 05 | GitHub raw `class 1/{siglum}.txt` at a pinned commit | grc | Whole witnesses (130 files available) | CC BY-SA 4.0 (Alan Bunning) | Eligible; share-alike on shared adaptations | None | Medium (MES codes) | Independent cross-check of attestation |
| IC-C4 | John, SBLGNT (ed. M. W. Holmes) + apparatus | GitHub `Faithlife/SBLGNT` `data/sblgnt/text/John.txt`, `data/sblgntapp/text/John.txt` at a pinned commit | grc | Whole book | CC BY 4.0 | Eligible | None | Low–Medium (`⟦ ⟧`, apparatus markers) | Critical edition; edition-level variants |
| IC-C5 | John, Robinson–Pierpont 2018 | GitHub `byztxt/byzantine-majority-text` `csv-unicode/ccat/no-variants/JOH.csv` | grc | Whole book | Public domain (Unlicense) | Eligible | None | Low | Second edition (Byzantine) |
| IC-C6 | John, World English Bible (`engwebp`) | `https://ebible.org/Scriptures/engwebp_usfx.zip` (+ copyright page) | en | Whole Bible | Public domain; the name is a trademark | Eligible | None (do not call changed text "WEB") | Low (USFX) | English translation; translator notes on John 7:53–8:11 |
| IC-C7 | John, Russian Synodal (`russyn`) | `…/russyn_usfx.zip` | ru | Whole Bible | Public domain (eBible) | Eligible | None | Low | Russian translation |
| IC-C8 | John, Kulish/Puluj 1905 (`ukr1871`) | `…/ukr1871_usfx.zip` (structure verified) | uk | Whole Bible without deuterocanon | Public domain (package metadata) | Eligible | None | Low | Ukrainian translation |
| IC-C9 | Gospel of Thomas, Coptic SCRIPTORIUM (ed. Dilley et al.), NHC II | GitHub raw `thomas-gospel/thomas.gospel_TEI/thomas_gospel.xml` | cop | Prologue + 114 sayings | CC BY 4.0 | Eligible | None | Medium (EpiDoc, lemma/POS) | Non-canonical Gospel, original-language (Coptic) witness |
| IC-C10 | Gospel of Thomas, Mattison (English) | `https://www.gospels.net/thomas` (HTML) | en | Prologue + 114 sayings | Public-domain dedication | Eligible | None | Medium (HTML parsing; titles are editorial) | Translation of the non-canonical Gospel |
| IC-C11 *(optional)* | Mark 16:6–20 in 01, 02, 03, 04, 05, 019, 032, 044 + SBLGNT, RP, eBible | As IC-C1 and IC-C4 to IC-C8 | grc, en, ru, uk | Mark 16 | As above | As above | INTF contact | High | Second documented variation (endings of Mark) |

## 4. Buddhism

### 4.1 Preferred pair: MN 10 Satipaṭṭhānasutta ↔ MA 98 念處經

| Role | Recommended | Level |
|---|---|---|
| Pali discourse | **MN 10**, VRI Chaṭṭha Saṅgāyana text | R2 |
| Pali locators and a second edition for comparison | PTS edition on GRETIL (MN I 55–63) for **page references only**; BJT/SLTP **catalogue only** | R3 / R4 |
| Chinese parallel | **MA 98**, CBETA (Taishō T 26, `T01n0026_p0582b08`–`p0584b28`) with apparatus | R2 |
| Academic support for the parallel | Taishō editors' note "～M. 10." (in the CBETA data); Akanuma/Anesaki via Bingenheimer; Anālayo & Bucknell (full parallel); Anālayo 2011 | R2 (catalogue) / R3 (citations) |
| Documented differences | D1 contemplation of dharmas; D2 four against six elements; D3 opening on past/future/present Tathāgatas; D4 prediction; D5 body exercises; E1 Pali edition difference | — |
| Translations | MN 10 en: Ṭhānissaro (CC BY-NC). **No reusable translation of MA 98 in any MVP language.** uk/ru: gap | R2 |

### 4.2 Dataset records

| ID | Work · edition | Source · acquisition | Lang. | Coverage | Licence · provenance | AI processing | Permissions needed | Import complexity | Why needed |
|---|---|---|---|---|---|---|---|---|---|
| IC-B1 | MN 10, VRI Chaṭṭha Saṅgāyana ("Mahāsatipaṭṭhānasuttaṃ") | GitHub raw `VipassanaTech/tipitaka-xml` `romn/s0201m.mul.xml` at `05d5d3c` (UTF-16); paragraphs 105–138 | pli | Whole sutta (with the expanded truths section) | VRI README: non-commercial, attribute VRI | **Uncertain**: terms are silent on AI | Owner accepts the non-commercial terms; **decide on AI processing** (or obtain VRI confirmation) | Medium (TEI.2, UTF-16, derived segmentation) | Pali original from an independent source |
| IC-B2 | MN 10, PTS edition (Trenckner 1888) | GRETIL `majjn1ou.htm` | pli | MN I 55–63 | CC BY-SA 4.0 **and** "scholarly purposes only" (© PTS & Dhammakaya 2015) | Not assessed until clarified | **PTS clarification** before any ingestion | Medium (page layout) | Locators (PTS pages) now; possibly a second edition later |
| IC-B3 | MA 98, CBETA (Taishō T 26, fascicle 24) + Taishō apparatus | CBETA API `juans?work=T0026&juan=24` (with `Referer`) or XML `T/T01/T01n0026.xml` at `dbdea41` | lzh | Whole sūtra + notes | CC BY-NC-SA 3.0 TW; CBETA statement; Taishō base © asserted | **Eligible for non-commercial use** under the CC grant (conservative ShareAlike on public outputs). No AI-specific statement | Owner accepts non-commercial and share-alike terms; optionally CBETA confirmation | Medium–High (HTML/TEI, line IDs, notes, editorial punctuation) | Chinese parallel from an independent source |
| IC-B4 | Parallel evidence: Bingenheimer, *Digital Comparative Catalog* v3 | `comcatV3.zip` | — | Cluster `D22 · M010 · Zho098 · Ze12.01` | Non-commercial + GPL wording | Eligible for non-commercial use | Owner accepts the non-commercial terms | Low | Independently sourced parallels data (Akanuma/Anesaki) |
| IC-B5 | Parallel evidence: scholarly citations (Anālayo & Bucknell, *JCBSSL* IV: 220; Anālayo 2011 vol. 1: 73 n. 232, 80–96) | Bibliographic records + short quotations | en | — | Citation | — | None | Low | Relationship type (full) and documented differences |
| IC-B6 | MN 10, English, Ṭhānissaro | Access to Insight `mn.010.than.html` | en | Complete | CC BY-NC 4.0 (no sale of any kind) | Eligible for non-commercial use | Owner accepts the non-commercial terms | Medium (HTML → derived segmentation, manual alignment) | Published translation |

### 4.3 Fallback pair: SN 56.11 Dhammacakkappavattanasutta ↔ SA 379

- **When to use it:** if MN 10 ↔ MA 98 proves impractical, for example because of alignment effort or the missing MA 98 translation. SN 56.11 ↔ SA 379 is shorter and has better translation coverage.
- **Evidence:**
  - Taishō note at SA 379: "S. 56. 11-12. Tathāgatena vuttā".
  - Bingenheimer cluster `S56.11 · S56.12 · Za15.07 · …`.
  - Anālayo 2012 (*JOCBS* 3).
  - Verified difference: SA 379 has no two-extremes/middle-way passage and no explanation of the truths.
- **Data:**
  - **Pali:** VRI (SN volume file not yet inspected); PTS SN V 420 ff. as locator.
  - **Chinese:** CBETA `T0099` fascicle 15 from `T02n0099_p0103c13` (verified).
  - **Translations:** en Ṭhānissaro (CC BY-NC); **uk Barkovskyi 2025** (CC BY-NC, PDF); ru not reusable; SA 379: none reusable.
- **Limits:** this is a fallback for content, not for licensing. It depends on the **same** VRI and CBETA terms.

### 4.4 If VRI or CBETA terms are not accepted

| Component | Alternative | Consequence |
|---|---|---|
| Pali text | PTS edition, after clarification (IC-B2) | Depends on the PTS's answer |
| Pali text | tipitaka.lk (CC BY-ND, Sinhala script, verbatim only) | No Roman script without permission |
| Pali text | BJT/SLTP | Only if its rights are verified |
| Chinese text | **None found.** SAT is "all rights reserved"; the Kanseki Repository is derived from CBETA | **The Buddhism text pair would be blocked.** Report as a gap (D-070) |

### 4.5 Phase 1 expansion candidates (not MVP)

- **Mahāyāna sūtras** (Heart, Diamond, Lotus): Chinese via CBETA (T 250/251, T 235, T 262/263/264), and Sanskrit via GRETIL (Vaidya; Schopen's Gilgit Vajracchedikā). All non-commercial (BUDDHIST_SOURCES §6).
- **Gāndhārī and Sanskrit Āgama witnesses:** no ingestible text yet.

## 5. Why this corpus satisfies the MVP brief

| Requirement (Prompt 02E §2) | Christianity | Buddhism |
|---|---|---|
| Canonical / Pali work | John | MN 10 |
| ≥ 2 comparable original-language witnesses or editions | P66, P75, 01, 03, 05 + SBLGNT, RP | VRI (+ PTS locators); MA 98 as the parallel |
| Real or documented difference | John 7:53–8:11; 7:52 and 8:12 variants and corrections | D1–D5, E1 |
| Non-canonical / parallel work | Gospel of Thomas | MA 98 (independent tradition) |
| Translations where legally usable | en, ru, uk | en (MN 10) |
| Independent of SuttaCentral | n/a | Yes |

## 6. Permissions required before importing (summary)

| Dataset | What is needed |
|---|---|
| NTVMR transcriptions (IC-C1, IC-C11) | INTF contact, and agreement on the retrieval method |
| NTVMR metadata (IC-C2) | INTF clarification, or record only cited facts |
| VRI (IC-B1) | Owner acceptance of the non-commercial terms, **and** a decision on AI processing (or VRI confirmation) |
| CBETA (IC-B3) | Owner acceptance of the non-commercial and share-alike terms (CBETA confirmation optional) |
| Bingenheimer (IC-B4), Ṭhānissaro (IC-B6), Barkovskyi (fallback) | Owner acceptance of the non-commercial terms |
| PTS (IC-B2) | PTS clarification. Until then, locators only |
| R1 datasets | Only the owner's per-dataset authorization at import (the corpus scope is approved by D-097) |

## 7. Not complete

This corpus covers **one Gospel, one non-canonical Gospel and one Pali–Chinese pair**. It is **not** the Phase 1 corpus (D-070). Phase 1 completion criteria remain open (OQ-38).
