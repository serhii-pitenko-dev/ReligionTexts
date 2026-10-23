# Textual Variants — Case Studies (M02 final, Prompt 02E)

**Date:** 2026-10-23 · **Status:** consolidated research findings for owner review. The detailed evidence is in [CHRISTIAN_VARIANTS](CHRISTIAN_VARIANTS.md) and [BUDDHIST_PARALLELS](BUDDHIST_PARALLELS.md); this document does not repeat it all.
Related: [INITIAL_CORPUS](INITIAL_CORPUS.md) · [SOURCE_FORMAT_ANALYSIS](SOURCE_FORMAT_ANALYSIS.md) · [DECISIONS D-063, D-071, D-072](../DECISIONS.md) · [REQUIREMENTS TXH-02, TXH-03, TXH-05](../REQUIREMENTS.md)

## 1. Shared rules (D-063, D-072, TXH-03)

**Allowed:**
- Report what is **observable in identified sources**: presence or absence of text where it survives, physical gaps, and wording.
- Report attributed scholarly interpretations as hypotheses.

**Not allowed:**
- Inferring deliberate addition or removal.
- Treating the oldest surviving witness as the "original".
- Assuming linear transmission.
- Treating a missing apparatus entry as agreement.
- Treating AI similarity as a parallel.

## 2. Case study A: a Gospel manuscript comparison (John 7:52–8:12)

### 2.1 Witnesses and editions

| Witness / edition | Date (INTF) | Source (identifier) | Result for John 7:53–8:11 |
|---|---|---|---|
| P66 | III (A), 200–225 | NTVMR `docID=10066` | Absent where corresponding text survives (7:52 ends and 8:12 follows on the same page) |
| P75 | III (A), 200–225 | NTVMR `10075` | Absent where corresponding text survives |
| 01 (ℵ) | IV, 300–399 | NTVMR `20001` | Absent where corresponding text survives (same page) |
| 03 (B) | IV, 300–399 | NTVMR `20003` | Absent where corresponding text survives (same page) |
| 05 (D) | V, 400–499 | NTVMR `20005` | Present (wording differs from SBLGNT) |
| 02 (A), 04 (C) | V | NTVMR `20002`, `20004` | Physically missing or damaged. Attestation: insufficient evidence |
| 032 (W), 019 (L) | V; VIII | — | Insufficient evidence (no published John transcription) |
| SBLGNT | Edition | `John.txt` + apparatus | Printed in `⟦ ⟧` (editorial judgment) |
| RP2018 | Edition | `JOH.csv` | Present |

**Cross-check:** the CNTR transcriptions (`-` = verse absent) agree for P66 and P75.

### 2.2 Observable differences, including correction layers

**At passage level:** the presence or absence of 7:53–8:11, as in §2.1.

**At word level** (P66 against 01, with 03 and the editions; verified in CHRISTIAN_VARIANTS §5.4):

| Locus | P66 | 01 | 03 | Edition evidence |
|---|---|---|---|---|
| 7:52 word order | First hand `εκ της γαλιλαιας ο προφητης` → corrector `προφητης εκ της γαλιλαιας` | `προφητης εκ της γαλιλαιας` | `εκ της γαλειλαιας προφητης` | SBLGNT apparatus: WH Treg NA28 against RP |
| 8:12 `εμοι` / `μοι` | `εμοι` | `εμοι` | `μοι` | SBLGNT apparatus: NA28 RP against WH Treg |
| 8:12 word order | `εγω ειμι το φως` | First hand `εγω φως ειμι` → corrector2 `εγω ειμι το φως` | `εγω ειμι το φως` | — |
| 8:12 `σκοτια` | First hand `κοτια` → corrector `σκοτια` | `σκοτια` | `σκοτια` | — |
| 8:12 `εξει` | `εξει` | First hand `εχει` → corrector2 `εξει` | `εξει` | — |

**Result:** with first-hand readings, 8:12 differs at three places. With the recorded corrections applied, the two witnesses are identical. **The reading layer must always be named.**

### 2.3 What can be compared automatically

| Comparison | How |
|---|---|
| Verse inventory per witness | Text present / empty container / gap reason / "no data" placeholder |
| Verse alignment across witnesses, editions and translations | Through the reference crosswalk (`B04K8V12` / `John.8.12` / `43008012` / `JHN.8.12` / `John 8:12` / `8,12`) |
| Token-level alignment within a verse | Sequence alignment, once a **reading layer** (first hand or corrected) is chosen and supplied letters are excluded or flagged |
| Edition variants | Taken from the SBLGNT apparatus (as published) |

### 2.4 What needs manual or scholarly work

- Whether an empty container means *absent where text survives*. This depends on **page context**: the neighbouring verses must be on the same page and there must be no lacuna markup. Automatic rules can propose it; a reviewer confirms (D-072).
- Spelling and orthographic differences against meaningful variants. Classification is a scholarly judgment; the MVP shows the differences without classifying them.
- Physical loss of leaves (02, 04). What the lost leaves contained is **not observable**. Space-based arguments are hypotheses.

### 2.5 What must not be inferred

- That John 7:53–8:11 was added or removed, or when or why.
- That the P66/P75 form is "original" because it is older.
- That 02 or 04 lacked the passage.

### 2.6 Second example (optional): Mark 16:9–20

- **Text ends at 16:8:** 01, 03.
- **16:9–20 present:** 02, 04, 05.
- **Shorter-ending material plus notes:** 019, 044.
- **Additional text after 16:14:** 032.
- **P45:** outside manuscript coverage.

Evidence: CHRISTIAN_VARIANTS §3.

## 3. Case study B: a Pali–Chinese discourse comparison (MN 10 ↔ MA 98)

### 3.1 Texts and editions (independent sources, D-076)

| Text | Edition and source | Locator |
|---|---|---|
| MN 10 (Pali) | VRI Chaṭṭha Saṅgāyana (`romn/s0201m.mul.xml`) | paragraphs 105–138 |
| MN 10 (Pali) | PTS (Trenckner 1888) | MN I 55–63 (locators only) |
| MN 10 (Pali) | BJT/SLTP | BJT pp. 134–154 (catalogue) |
| MA 98 (Chinese) | CBETA, Taishō T 26 | `T01n0026_p0582b08`–`p0584b28` |
| Parallel relation | Taishō note "～M. 10. Satipaṭṭhāna sutta., [No. 125(12.1)]"; Bingenheimer cluster; Anālayo & Bucknell (**full**); Anālayo 2011 | — |

### 3.2 Corresponding sections

**Section level only, and manual.** The full table is in BUDDHIST_PARALLELS §3.2. In summary:
- The setting, the four satipaṭṭhānas, feelings, mind and the prediction correspond.
- The body section corresponds partly; some exercises appear in MA 98 only.
- The contemplation of dharmas corresponds partly (D1).

### 3.3 Observable differences

| # | Observation | Evidence |
|---|---|---|
| D1 | Dharmas: MN 10 has hindrances, aggregates, sense fields, awakening factors and truths. MA 98 has sense spheres, hindrances and awakening factors | PTS MN I 60–62 / VRI 115–119; CBETA 584a14–584b14. Anālayo 2011: 90 |
| D2 | Four elements against six | PTS MN I 57; CBETA 583b17–b21. Anālayo 2011: 80 |
| D3 | MA 98 opening on Tathāgatas of the three times | CBETA 582b11–b18. Anālayo 2011: 93 n. 337 |
| D4 | Prediction: down to seven days against a single morning or evening | PTS MN I 62; CBETA 584b16–b27. Anālayo 2011: 96 |
| D5 | Body exercises: inventory and order differ | VRI 107–112; CBETA 582b19–583c23. Anālayo 2011: 80 |
| E1 | Pali editions: short truths section (PTS, BJT) against expanded (VRI). The titles differ the same way | Three editions compared (V). Anālayo 2011: 90 n. 328 |

**Within-tradition variants:**
- **Chinese:** the Taishō apparatus (【大】 against 【宋】【元】【明】…), e.g. at 582b19.
- **Pali:** BJT footnotes and VRI notes.

### 3.4 What can be compared automatically

- **Within one tradition:** edition against edition. VRI and PTS can be aligned by paragraph or sentence after derived segmentation; differences such as E1 are detectable.
- **Within CBETA:** base text against the apparatus readings, by line and note.
- **Section presence or absence**, once the manual section mapping exists.

### 3.5 What needs manual or scholarly work

- **The cross-language section alignment itself** (Pali ↔ Classical Chinese). No source supplies it.
- Judging partial correspondence (for example the body exercises), and whether a Chinese passage renders a Pali one.
- Relationship type (full or partial). This is taken from scholarship (Anālayo & Bucknell), not computed.

### 3.6 What must not be inferred

- That MA 98 is a translation of MN 10, or the reverse. They are independently transmitted (D-071).
- That MA 98's shorter list of dharmas is older or more original. That is a **scholarly hypothesis** (Bronkhorst; Schneider; Anālayo, as reported in Anālayo 2011) and must be shown as one.
- That a missing section was deliberately removed.
- That AI semantic similarity establishes a parallel.

### 3.7 Limitations

- MA 98 has no reusable translation in en, uk or ru.
- MN 10 has a reusable translation in en only (Ṭhānissaro, CC BY-NC).
- Licences are non-commercial (VRI, CBETA).
- The PTS text is usable only as locators until clarified.

## 4. What these cases require from M03

- **Reading layers:** first hand, correctors, CBETA corrections.
- **Attestation statuses with evidence links** (TXH-02).
- **Edition variants with sigla.**
- **Section-level alignments with origin `manual`.**
- **Parallel relations with multiple evidence records** (D-071).

Details: [DOMAIN_IMPLICATIONS](DOMAIN_IMPLICATIONS.md).
