# Christianity Variants — John 7:53–8:11 and Mark 16:9–20 (M02, Prompt 02B)

**Research date:** 2026-10-22 · **Status:** research findings for owner review. These are **not approved decisions**. Recommendations are marked **[R]**.
Related: [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) · [CHRISTIAN_WITNESSES.md](CHRISTIAN_WITNESSES.md) · [DECISIONS D-058, D-063, D-072](../DECISIONS.md) · [REQUIREMENTS TXH-02, TXH-03](../REQUIREMENTS.md)

## 1. Evidence rules applied

- An attestation status is assigned **only** from verifiable data: machine-readable transcriptions, page context or catalogue coverage (D-072). The five statuses follow D-063.
- **Two independent transcription sources** were used where available:
  - the INTF transcriptions via the NTVMR API (S-01, CC BY 4.0);
  - the CNTR transcriptions (S-03, CC BY-SA 4.0).
- **Nothing here claims that a passage was added, removed or modified, or why.** Differences in attestation are reported as observations. The oldest surviving witness is not assumed to preserve the original reading, and transmission is not assumed to be linear (TXH-03).
- Statements from scholarship that were **not** verified against data in this research are listed separately, marked **(RS / to verify)**. They are not platform evidence.
- NTVMR "no data" placeholders (one empty `<gap reason=""/>` per requested verse) mean **no published transcription**. They are never read as absence (CHRISTIAN_SOURCES S-01).

## 2. Case A: John 7:53–8:11

### 2.1 Witness evidence

| Witness | INTF date | Status for 7:53–8:11 | Verified observation | Retrieval |
|---|---|---|---|---|
| **P66** | III (A), 200–225 | **Absent where corresponding text survives** | NTVMR: 7:52 has text (22 words in the first-hand reading, plus one correction). It begins on page ID 470 and ends on the next page (page ID 480; `<pb n="52">` in the full-page view). **On that page, the end of 7:52 is followed directly by 8:12** (then 8:13–16). The verse containers for **7:53 and 8:1–8:11 exist but are empty**, with no lacuna markup. CNTR: lines `43007053`–`43008011` are coded `-` ("verse absent"); 7:52 and 8:12 have text. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10066&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true) · [full page](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10066&indexContent=John.8.12&fullPage=true&format=teiraw&joinParts=true) · [CNTR P66](https://github.com/Center-for-New-Testament-Restoration/transcriptions/blob/main/class%201/P66.txt) |
| **P75** | III (A), 200–225 | **Absent where corresponding text survives** | NTVMR: 7:52 and 8:12 have text (with some supplied letters); 7:53–8:11 are empty containers. CNTR: `-` for 7:53–8:11. The surrounding verses show damaged (`%`) and missing (`^`) characters but are present, and there is **no page-break code** between 7:52 and 8:12. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10075&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true) · [CNTR P75](https://github.com/Center-for-New-Testament-Restoration/transcriptions/blob/main/class%201/P75.txt) |
| **01 (ℵ)** | IV, 300–399 | **Absent where corresponding text survives** | NTVMR: 7:52 (21 words) and 8:12 (27 words in the first-hand reading, plus two corrections) are on the **same page (page ID 1050)**; 7:53–8:11 are empty containers. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20001&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true) |
| **03 (B)** | IV, 300–399 | **Absent where corresponding text survives** | NTVMR: 7:52 and 8:12 on the **same page (page ID 1300)**; 7:53–8:11 are empty containers. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20003&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true) |
| **05 (D)** | V, 400–499 | **Present in surviving text** | NTVMR: 7:53 and 8:1–8:11 have text (Greek pages, page IDs 2680–2700). For example, 7:53 reads `και επορευθησαν εκαστος εις τον οικον …`, whose wording differs from the SBLGNT text (`ἐπορεύθη`). | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20005&indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true) |
| **02 (A)** | V, 400–499 | **Physically missing or damaged** (for the location). Attestation of the passage: **insufficient evidence** | NTVMR: text ends at **John 6:50** (last verse on the page labelled 70v, page ID 531) and resumes at **8:52** (page ID 540). No text in between. Lost leaves are the codicological explanation reported in the literature; their content is not observable. | [6:50–6:51](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20002&indexContent=John.6.50-John.6.51&format=teiraw&joinParts=true) · [8:51–8:53](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20002&indexContent=John.8.51-John.8.53&format=teiraw&joinParts=true) |
| **04 (C)** | V, 400–499 | **Physically missing or damaged** (no transcribed text in this region). Attestation: **insufficient evidence** | NTVMR: text at 7:1–3 (page ID 1240); no data for 7:52–8:12; text resumes at **8:34** (page ID 1250). The exact start of the gap was not determined in this research. | [7:1–3](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20004&indexContent=John.7.1-John.7.3&format=teiraw&joinParts=true) · [8:33–35](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20004&indexContent=John.8.33-John.8.35&format=teiraw&joinParts=true) |
| **032 (W)**, **019 (L)** | V; VIII | **Insufficient evidence** (from verified machine-readable sources) | No published NTVMR transcription of John (control: John 9:1 also returns no data). IGNTP data is inaccessible. The CNTR `032.txt` file was not inspected for John. | — |

### 2.2 Editions and translations

| Text | Kind | Treatment (verified in the data files) |
|---|---|---|
| SBLGNT (S-06) | Critical edition | John 7:53–8:11 printed **inside double brackets ⟦ ⟧** (editorial sign). The apparatus entry at 7:52 notes "+ 7:53–8:11 RP" followed by the RP text. |
| Robinson–Pierpont 2018 (S-07) | Byzantine textform edition | Present, unbracketed (CSV `7,53,Καὶ ἐπορεύθη ἕκαστος εἰς τὸν οἶκον αὐτοῦ·`). |
| World English Bible (S-12) | Published translation (en) | Present, with the translator footnote "NU includes John 7:53–John 8:11, but puts brackets around it to indicate that the textual critics had less confidence that this was original". |
| Russian Synodal (S-12) | Published translation (ru) | Present (`53 И разошлись все по домам. … 8:1 Иисус же пошел на гору Елеонскую.`), no note. |
| Ukrainian Kulish/Puluj 1905 (S-12) | Published translation (uk) | Present (`53 І пійшов кожен до дому свого. … 8:1 Ісус же пійшов на гору Оливну.`), no note. |

Editorial signs (⟦ ⟧) and translator notes are **scholarly or translator judgments**. The platform shows them as attributed hypotheses or notes (D-058).

### 2.3 What can and cannot be established

- **Established from the data:**
  - In the witnesses examined that have published transcriptions and surviving text at this place, the passage is **absent where the corresponding text survives** in P66, P75 (III cent.), 01 and 03 (IV cent.).
  - It is **present** in 05 (V cent.).
  - 02 and 04 have **no surviving or transcribed text** at this location.
  - The wording within the passage varies between witnesses (05 against the SBLGNT text).
- **Not established by this data:**
  - when, where or why the passage entered or left any line of transmission;
  - whether the lost leaves of 02 and 04 contained it;
  - which form is "original".

  These questions require scholarly argument and must appear only as attributed hypotheses (TXH-03).

### 2.4 Reported in scholarship, not verified in this research (RS / to verify)
- Some manuscripts are reported to place the passage at other locations (for example after John 7:36, 7:44 or 21:25, or after Luke 21:38), or to mark it with signs. **Not verified** against data here.
- Arguments based on the space available on the missing leaves of 02 and 04 are **scholarly hypotheses**. They are not observations (D-072).
- Latin, Syriac and Coptic evidence was **not verified** (IGNTP inaccessible; see CHRISTIAN_WITNESSES §3).

## 3. Case B: Mark 16:9–20 and the other endings

### 3.1 Witness evidence

| Witness | INTF date | Status for 16:9–20 | Verified observation | Retrieval |
|---|---|---|---|---|
| **01 (ℵ)** | IV, 300–399 | **Absent where corresponding text survives** | NTVMR full page **228r** (four columns): Mark 16:2–8, then the **explicit (closing title) of Mark**, then the incipit and **Luke 1:1–18 on the same page**. CNTR: lines `41016009`–`41016020` are coded `-`; Luke 1:1 follows after a **column break** (`\|`). | [NTVMR full page](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20001&indexContent=Mark.16.8&fullPage=true&format=teiraw&joinParts=true) · [CNTR 01](https://github.com/Center-for-New-Testament-Restoration/transcriptions/blob/main/class%201/01.txt) |
| **03 (B)** | IV, 300–399 | **Absent where corresponding text survives** | NTVMR full page **1303**: Mark 15:43–16:8, then the **explicit**. The transcription records text in **columns 1–2 only**; Luke is not on this page. CNTR: `-` for 16:9–20; Luke 1:1 follows after a **page break** (`\`). The page layout can be checked in the [DigiVatLib images](https://digi.vatlib.it/view/MSS_Vat.gr.1209). | [NTVMR full page](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20003&indexContent=Mark.16.8&fullPage=true&format=teiraw&joinParts=true) · [CNTR 03](https://github.com/Center-for-New-Testament-Restoration/transcriptions/blob/main/class%201/03.txt) |
| **02 (A)** | V, 400–499 | **Present** | NTVMR: 16:9–20 have text (page IDs 250–251). | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20002&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **04 (C)** | V, 400–499 | **Present** (one illegible spot) | NTVMR: 16:9–20 have text (page IDs 800–810). 16:20 contains `<gap reason="illegible" unit="char" extent="6-9">`. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20004&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **05 (D)** | V, 400–499 | **Present** | NTVMR: 16:9–20 have text (Greek pages, page IDs 7070–7110). | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20005&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **032 (W)** | V, 400–499 | **Present, with additional text after 16:14** | NTVMR: verse 16:14 is transcribed with **107 words**, against about 19–23 in the other witnesses. The extra text includes `… ανομιας … πεπληρωται ο ορος των ετων της εξουσιας του σατανα …`. Scholarship calls this addition the "Freer Logion" (a naming convention). | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20032&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **019 (L)** | VIII, 700–799 | **Present, preceded by additional ending material** | NTVMR: verse 16:8 is transcribed with **55 words**. After `εφοβουντο γαρ` and a column break come the words `φερετε που και ταυτα`, then `παντα δε τα παρηγγελμενα … της αιωνιου σωτηριας`. This corresponds to the "shorter ending" that SBLGNT prints in ⟦ ⟧ at 16:8. Before 16:9 the transcription contains `εστην δε και ταυτα φερομενα μετα το εφοβουντο γαρ`, encoded as `<note type="editorial">`. Then 16:9–20 follow. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20019&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **044 (Ψ)** | IX/X, 800–999 | **Present, preceded by additional ending material** | NTVMR: 16:8 is transcribed with **60 words**: a form of the same shorter-ending text (with wording differences, e.g. `εφανη`, `μεχρι`) ending `… σωτηριας αμην`. It is followed by the words `εστιν και ταυτα φερομενα μετα το εφοβουντο γαρ`, transcribed in parentheses. Then 16:9–20. | [NTVMR](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=20044&indexContent=Mark.16.6-Mark.16.20&format=teiraw&joinParts=true) |
| **P45** | III, 200–299 | **Outside manuscript coverage** (the surviving leaves do not reach Mark 16; original extent unknown). Attestation: **insufficient evidence** | NTVMR has Mark text (e.g. 6:16–17) but **no data for Mark 16:1**. The INTF content list gives Mark only up to 12:28. That the codex originally contained Mark 16 is a reconstruction, not observable. | [6:16–17](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10045&indexContent=Mark.6.16-Mark.6.17&format=teiraw&joinParts=true) · [16:1](https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID=10045&indexContent=Mark.16.1&format=teiraw&joinParts=true) |

### 3.2 Editions and translations

| Text | Treatment (verified) |
|---|---|
| SBLGNT | The 16:8 line ends with the shorter ending in **⟦ ⟧**. 16:9–20 are printed in **⟦ ⟧**. |
| Robinson–Pierpont 2018 | 16:9–20 present (CSV `16,9,"¶Ἀναστὰς δὲ πρωῒ …"`). |
| World English Bible | Includes the shorter-ending text and 16:9–20. Translators' note: "NU includes the text of verses 9-20, but mentions in a footnote that a few manuscripts omitted it. The translators of the World English Bible regard Mark 16:9-20 as reliable …". This is a **translators' position** and must be shown as such. |
| Russian Synodal; Ukrainian Kulish/Puluj | 16:9–20 present, no note. The shorter ending was not observed in the retrieved HTML. |

### 3.3 What can and cannot be established

- **Established from the data:** the witnesses examined attest **different endings**:
  - text ending at 16:8 (01, 03);
  - 16:9–20 (02, 04, 05);
  - the shorter-ending material, intervening notes, then 16:9–20 (019, 044);
  - 16:9–20 with additional material after 16:14 (032).
- **Not established by this data:** the origin and sequence of these endings, or the "original" ending. The 4th-century date of 01 and 03 does not by itself make their form original (TXH-03).

### 3.4 Reported in scholarship, not verified in this research (RS / to verify)
- The Old Latin Codex Bobiensis (k) is reported to have only the shorter ending. The Sinaitic Syriac is reported to end at 16:8.
- Patristic testimony (for example Irenaeus and Eusebius) is commonly cited in discussions of the ending.

None of this was verified against machine-readable data here. Import it only with sources (IMP-09, D-072).

## 4. Machine-readable comparison opportunities available now

| Comparison | Data | License |
|---|---|---|
| Witness vs. witness, John 7:52–8:12 | P66, P75, 01, 03, 05 (NTVMR TEI). Cross-check P66 and P75 with CNTR. | CC BY 4.0 (+ CC BY-SA 4.0) |
| Witness vs. witness, Mark 16:6–20 | 01, 02, 03, 04, 05, 019, 032, 044 (NTVMR TEI). Cross-check 01 and 03 with CNTR. | CC BY 4.0 (+ CC BY-SA 4.0) |
| Witness vs. edition | Any of the above against SBLGNT (⟦ ⟧ signs) and RP2018 | CC BY 4.0 / public domain |
| Original vs. translation | SBLGNT or RP against WEB (en), Synodal (ru), Kulish (uk) | Public domain translations |
| Edition variants | STEPBible TAGNT (NA27/28, TR, SBL, THGNT, Byz, WH, Treg markers) | CC BY 4.0 (do not republish raw files) |

## 5. Recommended Christianity MVP Dataset

**[R]** This is a proposal for owner review, not an approved decision. It is the smallest dataset that exercises the evidence-first workflow from start to finish. The MVP is not Phase 1 completion (D-070).

### 5.1 Selection

| Role | Recommended data | Source | License | Availability |
|---|---|---|---|---|
| **Canonical Gospel** | **Gospel of John** | — | — | — |
| Witness transcriptions (Greek) | **P66, P75, 01, 03, 05**: John 7–8 at minimum; the whole Gospel after a coverage check (B-10) | S-01 NTVMR | **CC BY 4.0** | VD |
| Independent cross-check | The same witnesses in CNTR (`class 1/P66.txt`, `P75.txt`, `01.txt`, `03.txt`, `05.txt`) | S-03 CNTR | CC BY-SA 4.0 | VD |
| Witness catalogue data | Dates, holdings and contents of the five witnesses | S-02 | Not stated (B-12) | VD |
| Edition 1 | **SBLGNT John**: text and apparatus | S-06 | **CC BY 4.0** | VD |
| Edition 2 | **Robinson–Pierpont 2018 John** | S-07 | **Public domain** | VD |
| Documented variation | **John 7:53–8:11** (§2), plus the smaller variations in 7:52 and 8:12 (§5.4) | — | — | — |
| Translations | World English Bible `engwebp` (en), Russian Synodal `russyn` (ru), Ukrainian Kulish/Puluj `ukr1871` (uk) | S-12 | **Public domain** | VD |
| **Non-canonical Gospel** | **Gospel of Thomas**, Coptic, Nag Hammadi Codex II: prologue and 114 sayings | S-13 | **CC BY 4.0** | VD |
| Non-canonical translation | Mattison English translation of Thomas | S-14 | Public domain dedication | IW (HTML) |
| *Optional second variation* | Mark 16:6–20 in 01, 02, 03, 04, 05, 019, 032, 044 (§3), with SBLGNT and RP Mark 16 | S-01, S-06, S-07 | CC BY 4.0 / public domain | VD |

**Why John:**
- Two of the earliest extensive Gospel witnesses with published transcriptions, **P66 and P75** (INTF: 200–225), contain John. They can be compared with the 4th- and 5th-century codices 01, 03 and 05 under one license.
- John 7:53–8:11 has verified evidence for four of the five D-063 statuses (§2.1):
  - *present*: 05;
  - *absent where corresponding text survives*: P66, P75, 01, 03;
  - *physically missing or damaged*: 02, 04;
  - *insufficient evidence*: 032, 019.

  The optional Mark slice adds the fifth status, *outside manuscript coverage* (P45, §3.1).
- The two editions treat the passage differently (SBLGNT ⟦ ⟧ against RP unbracketed). So do the translations (WEB with a note; Synodal and Kulish without). This exercises the textual-history and translation-analysis displays without any AI interpretation.
- P52 (John 18:31–33, 37–38) is also John. It can be added, but its transcription is largely supplied text.

**Why Thomas:**
- It is the only non-canonical Gospel found with a **complete ancient-language text** in an openly licensed, structured edition: annotated TEI with lemmas and parts of speech, under CC BY 4.0.
- Its numbering is stable: TEI `div1 n="0"…"114"`. The Mattison translation has a "Prologue" heading and "Saying N" headings for all of 1–114 (V).
- Peter, Mary and Judas have no verified, openly licensed ancient-language data (CHRISTIAN_SOURCES §7).

**Languages:**
- Ancient-language texts:
  - Greek (grc) for John.
  - Coptic (cop) for Thomas. The Coptic text is the only complete ancient text of Thomas. It is not necessarily the language of composition. The earlier Greek fragments are not yet available as data (B-6).
- John translations in en, ru and uk.
- Thomas only in English. No uk/ru translation of Thomas with a verified license was found, so the MVP would show the English text with a clear language label.

### 5.2 Acquisition methods

These are reproducible steps for a future importer. Nothing was implemented in this task. All files are small. The largest is the WEB package `engwebp_usfx.zip` (3,315,721 bytes by HEAD on 2026-10-22; each eBible zip holds a whole Bible). Next is CNTR `01.txt` (about 1.5 MB). No large corpus is needed.

| Step | Source | Retrieval | Provenance to record (IMP-04) |
|---|---|---|---|
| A1 | NTVMR transcripts (S-01) | `GET https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/?docID={10066,10075,20001,20003,20005}&indexContent={John.7, John.8}&format=teiraw`. Chapter requests were verified for P66 (John 7: 52 verses with text; John 8: 48 verses with text, 8:12–59). Passage ranges with `&joinParts=true`; page context with `&fullPage=true`. | Request URL, UTC timestamp, raw bytes and SHA-256, the `(C)` and license lines from the TEI header, and the transcription version via the documented `versionHash`/`history` parameters (B-11) |
| A2 | NTVMR metadata (S-02) | `GET …/metadata/manuscript/get/?docID={id}&format=json&detail=3` | As for A1 |
| A3 | CNTR (S-03) | Raw files `class 1/{P66,P75,01,03,05}.txt` and `LICENSE.md` from `Center-for-New-Testament-Restoration/transcriptions` at a pinned commit | Commit SHA, file SHA-256 |
| A4 | SBLGNT (S-06) | `data/sblgnt/text/John.txt` (189,793 bytes), `data/sblgnt/xml/John.xml`, `data/sblgntapp/text/John.txt`, `LICENSE`, `About.md` from `Faithlife/SBLGNT` at a pinned commit | Commit SHA, file SHA-256 |
| A5 | RP2018 (S-07) | `csv-unicode/ccat/no-variants/JOH.csv` (186,333 bytes). Optionally `csv-unicode/ccat/with-variants/JOH.csv` or `tei-xml-unicode/no-accents/JOH.xml`. Plus `LICENSE.txt`, from `byztxt/byzantine-majority-text` at a pinned commit | Commit SHA, file SHA-256 |
| A6 | eBible (S-12) | `https://ebible.org/Scriptures/{engwebp,russyn,ukr1871}_usfx.zip` (or `_usfm.zip`), `https://ebible.org/{id}/copyright.htm`, and the matching row of `https://ebible.org/Scriptures/translations.csv` | Zip SHA-256, `Last-Modified`, catalogue `UpdateDate`, copyright text. The packages are rebuilt often (Last-Modified 2026-10-20 to 2026-10-22 for these three), so the hash is the only stable identifier |
| A7 | Coptic SCRIPTORIUM (S-13) | `thomas-gospel/thomas.gospel_TEI/thomas_gospel.xml` (387,827 bytes) from `CopticScriptorium/corpora` at a pinned commit | Commit SHA, TEI revision (6.2.0, dated 2025-11-25, current on 2026-10-22), SHA-256 |
| A8 | gospels.net (S-14) | `https://www.gospels.net/thomas`, saved as HTML | UTC timestamp, SHA-256 (the page has no version number), text of the public-domain statement |

For the optional Mark slice, A1 uses `indexContent=Mark.16.6-Mark.16.20` for docIDs 20001, 20002, 20003, 20004, 20005, 20019, 20032 and 20044 (the URLs are in §3.1). A4 and A5 then use the files `Mark.txt` and `MAR.csv`.

### 5.3 Alignment method

- **Canonical text:** the osisRef is the pivot. The mapping is in CHRISTIAN_SOURCES §6. Points observed in the data:
  - NTVMR uses **two verse-label conventions**, and both must be normalized to osisRef:
    - `B04K7V52` / `B02K16V9` (P66, P75, 05, 019, 032);
    - `John.7.52` / `Mark.16.9` (01, 03; and 02, 04, 044 in Mark).
  - RP CSV files give `chapter,verse` (for example `7,52`); the book comes from the file name (`JOH.csv`).
  - For the passages checked (John 7:52–8:12, Mark 16:6–20), all sources use the same verse numbers. Versification elsewhere was not checked.
- **Reading layers:** NTVMR TEI separates the first hand from later correctors (`<rdg type="orig" hand="firsthand">`, `<rdg type="corr" hand="corrector">`, `hand="corrector2"`, …). Every comparison must name the layer it uses (§5.4).
- **Supplied and unclear letters:** keep `<supplied>` (editorial restoration) and `<unclear>` distinct from clearly read letters. Supplied letters are not witness evidence. For example, in P75 John 8:12 the word `μοι` is transcribed as a supplied `μ` plus unclear `οι`.
- **Words:** compare the `<w>` token sequences of each verse with sequence alignment.
  - Preserve the raw transcription unchanged.
  - Normalization rules for comparison (case, accents, nomina sacra such as `ις`, spelling variation) are a later design question. They are not decided here.
- **Thomas:** TEI `div1 n="0"…"114"` ↔ Mattison "Prologue" / "Saying N". Saying numbers and Mattison's saying titles are **modern editorial conventions**, not features of the manuscript. Label them as such.
- **Attestation statuses** follow §1 and CHRISTIAN_SOURCES §6. AI output is never used as an observation (D-072).

### 5.4 Worked example: two witnesses from retrieval to alignment (verified 2026-10-22)

**Inputs:**
- **P66** (docID 10066) and **01** (docID 20001), with `indexContent=John.7.52-John.8.12&format=teiraw&joinParts=true` (S-01, CC BY 4.0 per each TEI header). URLs are in §2.1.
- 03 and the SBLGNT apparatus were added as a third witness and an edition check.

The responses were stored raw and parsed with a throwaway research script. That script is not application code and is not part of the repository.

1. **Verse inventory** (after label normalization):
   - Each response has 14 verse containers (7:52–8:12).
   - 7:52 and 8:12 have text in both. 7:53–8:11 are empty in both, with no lacuna markup.
   - Together with the page context in §2.1, the result in both witnesses is **absent where corresponding text survives**.
2. **Word-level comparison** of the verses that have text. P66, 01 and 03 have no supplied letters and no gaps in these two verses. "First hand" = original scribe; "corrector" = the later hand named in the TEI.

| Locus | P66 | 01 | 03 | Editions |
|---|---|---|---|---|
| 7:52, word order | First hand `εκ της γαλιλαιας ο προφητης`; corrector `προφητης εκ της γαλιλαιας` | `προφητης εκ της γαλιλαιας` | `εκ της γαλειλαιας προφητης` | SBLGNT apparatus: `ἐκ τῆς Γαλιλαίας προφήτης` WH Treg NA28 ] `προφήτης ἐκ τῆς Γαλιλαίας` RP |
| 7:52, other word forms | `ειπαν`, `ερευνησον`, `εγιρεται` | `ειπον`, `εραυνησον`, `εγειρεται` | `ειπαν`, `εραυνησον` (corrector2: `ερευνησον`), `εγειρεται`; `γαλειλαιας` corrected to `γαλιλαιας` | SBLGNT `εἶπαν`, `ἐραύνησον`, `ἐγείρεται`; RP `εἶπον`, `Ἐρεύνησον`, `ἐγήγερται` |
| 8:12, `εμοι` / `μοι` | `εμοι` | `εμοι` | `μοι` | SBLGNT apparatus: `ἐμοὶ` NA28 RP ] `μοι` WH Treg |
| 8:12, word order | `εγω ειμι το φως` | First hand `εγω φως ειμι`; corrector2 `εγω ειμι το φως` | `εγω ειμι το φως` | — |
| 8:12, `σκοτια` | First hand `κοτια`; corrector `σκοτια` | `σκοτια` | `σκοτια` | — |
| 8:12, `εξει` | `εξει` | First hand `εχει`; corrector2 `εξει` | `εξει` | — |

3. **Result:**
   - With first-hand readings, P66 and 01 differ at four places in 7:52 and three places in 8:12.
   - After the corrections recorded in both transcriptions are applied, 8:12 is identical (28 of 28 tokens), and 7:52 still differs at three word forms.
   - These are observations only. Nothing here identifies a cause or an "original" reading (TXH-03).
4. **What the example shows:**
   - Two authentic witnesses can be retrieved under CC BY 4.0 and aligned verse by verse and word by word.
   - Correction layers change the comparison result, so the layer must always be stated.
   - Some witness differences fall at the same points where the SBLGNT apparatus records differences between editions (7:52 word order; 8:12 `ἐμοὶ`/`μοι`). Witness readings can therefore be shown next to edition readings without any inference.

### 5.5 Known blockers and open items

| # | Blocker | Impact on the MVP | Mitigation **[R]** |
|---|---|---|---|
| B-1 | No NTVMR API terms page found; `getCopyright` returned an empty body | Expectations for automated retrieval are unclear. The license itself (CC BY 4.0 in each TEI header) is clear | Contact the INTF before automated retrieval. Throttle requests and keep the scope small |
| B-2 | CNTR is CC BY-SA 4.0 | Derived datasets that include CNTR text must stay CC BY-SA | Use CNTR as a cross-check, store it with its license tag, and attribute it wherever it is shown (LIB-13) |
| B-3 | TAGNT maintainers ask that the raw files not be redistributed | Raw files cannot be republished | Not part of the MVP. Later, link to the source |
| B-4 | Codex Sinaiticus XML is CC BY-NC-SA 3.0 | Non-commercial use only | Not needed: 01 is available through NTVMR under CC BY 4.0 |
| B-5 | IGNTP server unreachable | No W/L John, and no Latin or Coptic John manuscripts | The MVP does not depend on it. Check again later |
| B-6 | No openly licensed machine-readable text verified for the Greek fragments of Thomas (P.Oxy. 1, 654, 655) | Thomas has one witness in the MVP (NHC II), so no witness comparison for Thomas | Accept for the MVP. Research papyri.info/DCLP later |
| B-7 | No uk/ru translation of Thomas with a verified license | English text only, clearly labeled | Look for public-domain or openly licensed translations later |
| B-8 | No ancient Syriac text verified | No Syriac witness | Later research pass |
| B-9 | Ohienko (uk) license unverified | Not included | Kulish/Puluj (public domain) used instead |
| B-10 | Whole-Gospel coverage of the NTVMR transcriptions verified only for P66 John 7–8; for P75, 01, 03 and 05 only the passages were checked | The MVP slice stays limited to verified chapters until coverage is checked | Run a per-chapter coverage check before import |
| B-11 | The response format of NTVMR version information (`versionHash`, `history`) was not inspected | A reproducibility detail | Inspect before implementation |
| B-12 | No license is stated for NTVMR catalogue metadata | Display of dates and holdings | Attribute "INTF Liste via NTVMR" and ask the INTF |

### 5.6 Critical success criterion

**Met**, with the conditions below. A reproducible workflow exists for **two authentic machine-readable witnesses with legal permission**:

- **Witnesses:** P66 and Codex Sinaiticus (01), John 7:52–8:12. Both are INTF transcriptions of individual manuscripts, delivered as TEI through a documented public HTTP API, and both carry a CC BY 4.0 statement in their TEI headers.
- **Retrieval:** §5.2 step A1. Two GET requests; raw bytes, hashes and license lines are stored.
- **Alignment:** §5.3, demonstrated in §5.4. Verse-level attestation and word-level comparison, including correction layers.
- **Independent cross-check:** the CNTR transcriptions (CC BY-SA 4.0) agree on the absence coding:
  - for P66 and P75 at John 7:53–8:11;
  - for 01 and 03 at Mark 16:9–20.
- **Editions:** SBLGNT (CC BY 4.0) and RP2018 (public domain) align with the witnesses verse by verse.
- **Conditions:**
  - attribution under CC BY 4.0, with changes noted;
  - courtesy contact with the INTF before automated retrieval (B-1);
  - this is verified research evidence, not an implemented importer.

### 5.7 Deferred (not in the MVP dataset)

| Item | Reason |
|---|---|
| Codex Sinaiticus full XML (S-04) | Non-commercial share-alike license; 01 is already covered by S-01 |
| TAGNT (S-08) | Maintainers' redistribution request; useful later for edition variants and lexical data |
| Tischendorf data (S-10) | License of the digital data not stated |
| OpenGNT (S-11) | Mixed rights |
| CSNTM images (S-15) and other image archives | External links only (D-066) |
| IGNTP (S-05) | Inaccessible on the research date |
| Peter, Mary, Judas | Only English translations (HTML) and catalogue data verified |

## 6. Sources (accessed 2026-10-22)

- **NTVMR transcript API (S-01):** all request URLs are in the tables in §2.1 and §3.1. API documentation: <https://ntvmr.uni-muenster.de/community/vmr/api/transcript/get/>
- **NTVMR metadata API (S-02):** see CHRISTIAN_WITNESSES §6.
- **CNTR transcriptions (S-03):** <https://github.com/Center-for-New-Testament-Restoration/transcriptions> (`class 1/P66.txt`, `P75.txt`, `01.txt`, `03.txt`)
- **SBLGNT (S-06):** <https://github.com/Faithlife/SBLGNT>
  - `data/sblgnt/text/John.txt`, `Mark.txt`
  - `data/sblgntapp/text/John.txt`, `Mark.txt`
- **Robinson–Pierpont 2018 (S-07):** <https://github.com/byztxt/byzantine-majority-text> (`csv-unicode/ccat/no-variants/JOH.csv`, `MAR.csv`)
- **eBible (S-12):**
  - Chapter pages: `https://ebible.org/{engwebp,russyn,ukr1871}/{JHN07,JHN08,MRK16}.htm`
  - Copyright pages: `https://ebible.org/{id}/copyright.htm`
  - Catalogue: <https://ebible.org/Scriptures/translations.csv>
- **Coptic SCRIPTORIUM (S-13):** <https://github.com/CopticScriptorium/corpora/tree/master/thomas-gospel>
- **gospels.net (S-14):** <https://www.gospels.net/thomas>
- **Page images for manual verification (D-066, external links only):** <https://digi.vatlib.it/view/MSS_Vat.gr.1209> (03), <https://www.codexsinaiticus.org/en/manuscript.aspx> (01), <https://ntvmr.uni-muenster.de/manuscript-workspace?docID=10066> (P66)
