# Buddhism Parallels — Pali Discourses and Chinese Āgamas (M02, Prompts 02C and 02D)

**Research date:** 2026-10-23 · **Status:** research findings for owner review. These are **not approved decisions**. Recommendations are marked **[R]**.
Related: [BUDDHIST_SOURCES.md](BUDDHIST_SOURCES.md) (source IDs BS-xx, rights codes) · [BUDDHIST_CHRONOLOGY.md](BUDDHIST_CHRONOLOGY.md) · [CHRISTIAN_VARIANTS.md](CHRISTIAN_VARIANTS.md) · [DECISIONS D-063, D-071, D-072, D-074, D-076](../DECISIONS.md) · [REQUIREMENTS LIB-17, TXH-02, TXH-03, IMP-08](../REQUIREMENTS.md)

> **Updated 2026-10-23 after owner decision D-076.** SuttaCentral and Bilara data are excluded from acquisition.
> - This document now uses **independent sources only**. The texts come from the PTS, VRI and BJT editions (Pali) and CBETA (Chinese). The parallel is supported by independent scholarship.
> - The earlier SuttaCentral-based findings are summarized in Appendix A as historical findings. The full earlier version is preserved in Git (commit `4f860bd`).

## 1. Evidence rules and distinctions

- **A Chinese Āgama discourse is not a translation of a surviving Pali text.**
  - The Āgamas were translated into Chinese from Indic originals transmitted by other schools.
  - CBETA attributes the *Madhyama-āgama* (T 26) to 東晉 瞿曇僧伽提婆 (Gautama Saṅghadeva, Eastern Jin) (V, TEI header). For dates and school attribution see BUDDHIST_CHRONOLOGY A1.
  - A Pali discourse and its Āgama parallel are therefore **independently transmitted versions**. Neither is presented as the source of the other, and neither as the "original" (TXH-03, D-071).
- **Three kinds of relationship are kept apart (Prompt 02C §2):**

| Kind | Example (verified) | Independent evidence |
|---|---|---|
| **Independently transmitted parallel discourses** | MN 10 (Pali) ↔ MA 98 (Chinese) ↔ EA 12.1 (Chinese) ↔ DN 22 (Pali) | Taishō editors' apparatus note on MA 98; Akanuma/Anesaki clusters (BS-26); Anālayo & Bucknell list them as **full** parallels (BS-27) |
| **Different editions of the same textual tradition** | MN 10 in the PTS, BJT and VRI (Chaṭṭha Saṅgāyana) editions; MA 98 in the Taishō base text against the Song, Yuan and Ming readings | Comparison of edition files (BS-20, BS-21, BS-06); Taishō apparatus (BS-24) |
| **Similar subject matter, or partial overlap, without full textual parallelism** | MN 10 and MN 119 (body mindfulness); MN 10 and the SHT fragments | Anālayo & Bucknell mark these **partial** (asterisk). Bingenheimer's clusters do **not** distinguish full from partial. AI-detected similarity is never a parallel (D-072) |

- **Observations against hypotheses.**
  - What is verified in the texts (presence or absence of a section, wording) is reported as an observation.
  - Explanations of *why* versions differ, or *which is earlier*, are attributed scholarly hypotheses.
  - Anālayo (2011, vol. 2: 875–877) treats many differences as "accidents of transmission … attributed to the very nature of oral transmission and to the limitations of human memory". He is "not intending to rule out that some differences have been consciously introduced". **Neither deliberate editing nor its absence is assumed.**
- **Relationship strength comes from scholarship, not from AI.**
  - The Bingenheimer catalogue clusters texts "between complete parallelism, to having only a few lines or even only the topic in common". It gives membership, not type.
  - The type (full or partial) is taken from Anālayo & Bucknell, or from a study of the specific pair.

## 2. Independent data structures verified

| Source | Locator scheme (verified) | Example |
|---|---|---|
| PTS edition on GRETIL (BS-20) | PTS volume and page markers `[page 056]` plus printed line breaks; no paragraph or sentence IDs | MN 10 = MN I 55–63 |
| BJT edition on GRETIL (BS-21) | `[BJT Page 134]` and `[PTS Page 055]` markers; numbered paragraphs within each sutta; variant footnotes | MN 10 = BJT pp. 134–154 |
| VRI XML (BS-06) | `<p rend="bodytext" n="105">` paragraph numbers, unique within the book file; `<pb ed="M" n="…"/>` page breaks (editions M, V, T: Myanmar, VRI, Thai); subheads | MN 10 = paragraphs 105–138 of `s0201m.mul.xml` |
| CBETA API / XML (BS-24, BS-04) | Taishō line IDs `T01n0026_p0582b08` (volume, text number, page, register, line); apparatus notes with sigla | MA 98 = `T01n0026_p0582b08`–`p0584b28` |
| Bingenheimer catalogue (BS-26) | `<cluster>` of `<text>` IDs, e.g. `M010`, `Zho098`, `Ze12.01`, `D22` | — |

**There is no sentence-level segmentation in any of these sources.** A ReligionTexts importer would create its own segment IDs, for example per paragraph and sentence. It would anchor them to the source locators above and record the segmentation method as derived data (IMP-08; decision in M03).

## 3. Primary candidate: MN 10 Satipaṭṭhānasutta ↔ MA 98 念處經

### 3.1 Identity and independent data

| | MN 10 | MA 98 |
|---|---|---|
| Collection | *Majjhima Nikāya*, Pali (Theravāda transmission) | *Madhyama-āgama* 中阿含經, Taishō no. 26, sūtra 98 (fascicle 24) |
| Title | PTS and BJT: *Satipaṭṭhānasuttaṃ*. VRI: *Mahāsatipaṭṭhānasuttaṃ*. The BJT footnote records the *machasaṃ* (Chaṭṭha Saṅgāyana) title as "Mahāsatipaṭṭhānasuttaṃ" | （九八）念處經 |
| Primary text sources | **PTS** (BS-20): MN I 55–63, `majjn1ou.htm`, CC BY-SA 4.0 notice. **VRI** (BS-06): paragraphs 105–138, non-commercial. **BJT/SLTP** (BS-21): pp. 134–154, rights unclear | **CBETA** (BS-24 / BS-04): `T01n0026_p0582b08`–`p0584b28`, non-commercial |
| Edition variants available | BJT footnotes (*syā*, PTS, *sī.1*, *sī.2*, *machasaṃ*); VRI inline notes | Taishō apparatus (【大】 against 【宋】【元】【明】 …) in the CBETA back notes |
| Translations (independent of SuttaCentral) | **en**: Ṭhānissaro (BS-28, CC BY-NC 4.0) · **uk / ru**: none verified | **en**: none verified with an open licence (BDK © reported, BS-30) · **uk / ru**: none |
| Parallel: independent support (V) | **Taishō apparatus**, note at the start of MA 98 (via CBETA): "～M. 10. Satipaṭṭhāna sutta., [No. 125(12.1)]" · **Akanuma 1929 / Anesaki 1908** via Bingenheimer cluster `D22 · M010 (Satipaṭṭhānasutta) · Zho098 (念處經) · Ze12.01` · **Anālayo & Bucknell**, *JCBSSL* IV: 220: MĀ 98 a **full** parallel of MN 10 · **Anālayo 2011**, vol. 1: 73 n. 232: "the Chinese parallels are MĀ 98 at T I 582b-584b and EĀ 12.1 at T II 568a-569b" | same |

Other witnesses of this discourse:

| Witness | Data | Evidence status |
|---|---|---|
| **DN 22** Mahāsatipaṭṭhānasutta (Pali) | PTS on GRETIL; VRI; Ancient Buddhist Texts edition with variants (BS-23, CC BY-SA 3.0) | Full parallel (Anālayo & Bucknell) |
| **EA 12.1** (*Ekottarika-āgama*, T II 568a–569b) | CBETA `T0125` (not retrieved in this pass) | Full parallel (Anālayo & Bucknell) |
| **Sanskrit fragments** SHT I 614, III 862, V 1180 A1, IV 3039 | **No text obtained**; identifiers only (BS-27) | Partial (asterisked) in Anālayo & Bucknell. **Insufficient evidence** for any passage-level statement here |

### 3.2 Section-level correspondence (manual alignment, independent locators)

Built in this research from the PTS, VRI and CBETA texts and from Anālayo 2011, Tables 1.11–1.14 (vol. 1: 80–90). Alignment origin: *manual* (DOMAIN_GLOSSARY §3.4). Status: draft for owner review. MN 10 locators are given as PTS page / VRI paragraph; MA 98 locators as the Taishō line where the section starts.

| Section | MN 10 (PTS MN I page / VRI para) | MA 98 (Taishō line) | Note |
|---|---|---|---|
| Setting, "direct path" statement | 55 / 105 | 582b08, 582b09 | — |
| Past, future and present Tathāgatas abandon the five hindrances and develop the satipaṭṭhānas and the awakening factors | — | 582b11–b18 | MA 98 only (D3) |
| Summary of the four satipaṭṭhānas | 55–56 / 106 (*Uddeso*) | 582b18 | — |
| Body: breathing | 56 / 107 | 582c12 | Different position |
| Body: postures | 56 / 108 | 582b19 | — |
| Body: clear comprehension of activities | 57 / 109 | 582b25 | — |
| Body: countering unwholesome thoughts; forceful mind control | — | 582c01; 582c07 | MA 98 only |
| Body: four absorption similes; perception of light; reviewing sign | — | 582c20–583a21; 583a22; 583a29 | MA 98 only |
| Body: anatomical parts | 57 / 110 | 583b04 | — |
| Body: elements | 57 / 111 (**four** elements) | 583b17 (**six** elements) | D2 |
| Body: corpse in decay | 58 / 112 | 583b23 | — |
| Feelings | 59 / 113 | 583c24 | MA adds bodily/mental and sensual/non-sensual (Anālayo Table 1.12) |
| Mind | 59 / 114 | 584a05 | Lists differ (Anālayo Table 1.13) |
| Dharmas: hindrances | 60 / 115 | 584a24 (… 謂五蓋也 584b03) | D1 |
| Dharmas: aggregates | 61 / 116 | — | D1 |
| Dharmas: sense fields | 61 / 117 | 584a14 (… 謂內六處 584a23–24) | D1; order differs |
| Dharmas: awakening factors | 61 / 118 | 584b03 (… 謂七覺支 584b14) | D1 |
| Dharmas: noble truths | 62 / 119 (PTS and BJT short; **VRI 120 ff. expanded**) | — | D1, E1 |
| Prediction of results | 62 / 137 | 584b16–b27 | D4 |
| Conclusion | 63 / 138 | 584b27–b28 | — |

## 4. Documented textual differences (re-verified from independent sources)

**Differences between the parallel discourses** (observations verified in the PTS/VRI and CBETA texts; documented in the scholarship):

| # | Observation | Evidence in independent texts | Scholarly documentation |
|---|---|---|---|
| **D1** | Contemplation of dharmas. **MN 10:** hindrances, aggregates, sense fields, awakening factors, noble truths. **MA 98:** internal six sense spheres, five hindrances, seven awakening factors. **No aggregates, no noble truths** | PTS MN I 60–62 (`pañcasu nīvaraṇesu`, `pañcasu upādānakkhandhesu`, `chasu ajjhattikabāhiresu āyatanesu`, `sattasu bojjhaṅgesu`, `catusu ariyasaccesu`). CBETA 584a23–24 "謂內六處", 584b03 "謂五蓋也", 584b14 "謂七覺支" | Anālayo 2011, vol. 1: 90, Table 1.14 (V) |
| **D2** | Elements: four in MN 10, six in MA 98 | PTS MN I 57 (`dhātuso paccavekkhati`); CBETA 583b18–b21 "地界、水界、火界、風界、空界、識界" | Anālayo 2011, vol. 1: 80, Table 1.11 and n. 272 (V) |
| **D3** | MA 98 opens with Tathāgatas of the past, future and present. MN 10 has no counterpart | CBETA 582b11–b18 | Anālayo 2011, vol. 1: 93 n. 337 (V) |
| **D4** | Prediction. MN 10 counts down to seven days; MA 98 continues to "少少須臾頃 … 朝行如是，暮必得昇進" | PTS MN I 62 (`sattāhaṃ`); CBETA 584b25–b27 | Anālayo 2011, vol. 1: 96 (V) |
| **D5** | Body contemplation. MA 98 has additional exercises and a different order | §3.2 | Anālayo 2011, vol. 1: 80, Table 1.11 (V) |

**Differences between editions of the same tradition:**

| # | Observation | Evidence | Documentation |
|---|---|---|---|
| **E1** | MN 10 noble-truths section: **short** in the PTS (MN I 62) and BJT (BJT p. 152) editions. **Expanded** in the VRI Chaṭṭha Saṅgāyana text (subheads *Dukkhasaccaniddeso* … *Maggasaccaniddeso*, paragraphs 120 ff.). The titles differ the same way (*Satipaṭṭhāna-* against *Mahāsatipaṭṭhāna-*), and the BJT footnote records the *machasaṃ* title | BS-20, BS-21, BS-06 (all V) | Anālayo 2011, vol. 1: 90 n. 328: the PTS and Ceylonese editions are short; the Burmese and Siamese are elaborate (V) |
| **E2** | Pali readings differ between editions; for example, the BJT footnotes cite *syā*, PTS, *sī.1*, *sī.2* and *machasaṃ* | BJT file (BS-21) | Edition sigla as printed in the BJT footnotes; their full expansion is to be confirmed from the BJT front matter (RS) |
| **E3** | Chinese readings differ between editions; for example, at 582b19 "如是觀覺心法" (大) against "如是覺心觀法" (宋, 元) | CBETA apparatus (BS-24) | Sigla per CBETA. 【聖】 conventionally = Shōgozō manuscripts (RS) |

**Interpretations shown only as attributed hypotheses** (reported in Anālayo 2011, vol. 1: 90 n. 326, 93; not verified by ReligionTexts):
- Bronkhorst (1985): the awakening factors may be the most ancient form of contemplation of dharmas.
- Schneider (1980/1992): the noble truths were the nucleus.
- Anālayo: hindrances and awakening factors are central, and the detailed exposition is a later development.

## 5. Secondary candidate: SN 56.11 Dhammacakkappavattanasutta ↔ SA 379

- **Independent support (V):**
  - **Taishō apparatus** note at the heading of SA 379 (`T02n0099_p0103c13`): "S. 56. 11-12. Tathāgatena vuttā." The Taishō editors relate SA 379 to SN 56.11 *and* 56.12.
  - **Bingenheimer cluster:** `S56.11 · S56.12 · Za15.07 · Ze19.02 · Tn0109 · Tn0110 · Tn1421-F · Tn1428-G · San010 · Mvg-I`.
  - **Anālayo**, "The Chinese Parallels to the Dhammacakkappavattana-sutta (1)", *JOCBS* 3 (2012): 12–46, which translates and studies SA 379 as a parallel.
  - Note the shared numbering. The Taishō note pairs SA 379 with *both* SN 56.11 and 56.12. Whether it is better called a full or a partial parallel of SN 56.11 should be taken from the scholarly study, not assumed.
- **Texts:**
  - SN 56.11: PTS SN V 420 ff. (`samyu5ou.htm`, SHA-256 `61a0752ddd6802b18021578aa69d99f4dc1c284552a1ef6a50569327f39e12f8`, includes the Feer edition's manuscript variants) and VRI.
  - SA 379: CBETA `T0099` fascicle 15 from `T02n0099_p0103c13`.
- **Verified difference:**
  - SA 379 has the four truths in "三轉十二行" and the Kauṇḍinya episode (憍陳如; the apparatus gives "Koṇḍañña").
  - It has **no counterpart** to SN 56.11's two extremes and middle way (PTS SN V 421).
  - It also has no explanation of each truth.
  - Anālayo 2012, "Study" section: "the absence of any mention in the Saṃyukta-āgama version of the two extremes" and "the lack of any explanation regarding the nature of the four noble truths" (V).
- **Translations (independent):**
  - en: Ṭhānissaro SN 56.11 (BS-28, CC BY-NC 4.0).
  - **uk: Barkovskyi 2025** (BS-15, CC BY-NC 4.0, PDF).
  - ru: none verified.
  - SA 379: no open translation verified.

## 6. Finding further pairs independently

- **[R] Method for new pairs:**
  1. Start from a Bingenheimer cluster (BS-26), which encodes Akanuma and Anesaki.
  2. Confirm the relationship type in Anālayo & Bucknell (BS-27, Majjhima only) or in a pair-specific study.
  3. Record the Taishō apparatus note where one exists (it is visible in the CBETA API back notes).
  4. Only then treat the pair as a sourced parallel (LIB-17, D-071).
- **Coverage note:** the Taishō editors' notes give Pali references for many Āgama discourses. The CBETA API exposes them per fascicle, which makes them a citable, independent cross-check.
- **Limitations:**
  - Bingenheimer clusters do not distinguish full from partial parallels.
  - Anālayo & Bucknell covers only the Majjhima Nikāya.
  - No source gives below-section alignment.
  - No Sanskrit or Gāndhārī **text** was obtained for any pair.

## 7. Recommended Buddhism MVP Dataset

**[R]** A proposal for owner review, not an approved decision. It respects D-076: there are **no SuttaCentral or Bilara data, and no mirrors of them**. The MVP is not Phase 1 completion (D-070).

### 7.1 Selection

| Role | Data | Source and acquisition | Rights posture **[R]** |
|---|---|---|---|
| **Pali discourse** (primary edition) | **MN 10**, PTS edition, MN I 55–63 | BS-20: `GET https://gretil.sub.uni-goettingen.de/gretil/2_pali/1_tipit/2_sut/2_majjh/majjn1ou.htm` (layout file with page markers; also `majjn1pu.htm`) | CC BY-SA 4.0 per notice, **plus the "scholarly purposes only" clause** (§7.4 BK-1). Attribute the PTS and the Dhammakaya Foundation. Share-alike for derived text |
| **Second Pali edition** (for E1) | **MN 10**, VRI Chaṭṭha Saṅgāyana, paragraphs 105–138 | BS-06: `GET https://raw.githubusercontent.com/VipassanaTech/tipitaka-xml/05d5d3c7cede65195bebf7e99b1943db80057cc5/romn/s0201m.mul.xml` (UTF-16) | Non-commercial; attribute VRI |
| Third Pali edition (optional) | MN 10, BJT/SLTP, pp. 134–154 | BS-21: `…/2_majjh/majjhi1u.htm` | **Unclear rights.** Catalogue only, unless the owner accepts the public-domain basis |
| **Chinese parallel** | **MA 98**, `T01n0026_p0582b08`–`p0584b28`, with the apparatus | BS-24: `GET https://cbdata.dila.edu.tw/stable/juans?work=T0026&juan=24` with a `Referer` header. Alternative: BS-04 `T/T01/T01n0026.xml` at commit `dbdea41` | CBETA: non-profit use; CC BY-NC-SA 3.0 TW; keep the statement; no substantive change |
| **Parallel relation and its evidence** | MN 10 ↔ MA 98 (full), with three independent citations | Taishō note (BS-24); Bingenheimer cluster (BS-26: `comcatV3.zip`, SHA-256 `a5b7bd76…`); Anālayo & Bucknell p. 220 (BS-27); Anālayo 2011 | Catalogue: non-commercial + GPL wording. The citations themselves are bibliographic facts |
| **Section alignment** | §3.2 table | Editorial, manual, draft (LIB-19) | Own work |
| **English translation** | MN 10: Ṭhānissaro | BS-28: `GET https://www.accesstoinsight.org/tipitaka/mn/mn.010.than.html` | CC BY-NC 4.0 (no sale) |
| **Ukrainian / Russian** | **Gap** for MN 10 and MA 98 | — | Documented gap (D-070) |
| **Secondary pair** (optional) | SN 56.11 (PTS SN V 420 ff.) ↔ SA 379 (CBETA T0099 fasc. 15) + Ṭhānissaro (en) + **Barkovskyi (uk)** | BS-20, BS-24, BS-28, BS-15 | As above; uk CC BY-NC 4.0 |

### 7.2 Acquisition and connection (for a future .NET importer — nothing implemented here)

1. **Retrieve and preserve** each file over HTTPS. Store the raw bytes, SHA-256, URL, UTC timestamp, the HTTP `Last-Modified` header (GRETIL), the commit SHA (VRI, CBETA XML) or the API data version (`2026R2`), and the licence wording from the file header (IMP-04, LIB-13).
2. **PTS (HTML):**
   - Strip markup while keeping `[page NNN]` markers and line breaks as locators.
   - Locate MN 10 between the line "10." after "SAMMĀDIṬṬHISUTTAṂ NAVAMAṂ" and "SATIPAṬṬHĀNASUTTAṂ DASAMAṂ".
   - Keep the PTS abbreviation marks (for example "…pe…", "dh. dh.") unchanged; they are part of the edition.
3. **VRI (XML, UTF-16):**
   - Select the `<p rend="subhead">10. Mahāsatipaṭṭhānasuttaṃ</p>` section up to "Mahāsatipaṭṭhānasuttaṃ niṭṭhitaṃ".
   - Use `n` paragraph numbers as locators.
   - Keep `<note>` variants as edition variants.
4. **CBETA (API JSON → HTML):**
   - Split on `<span class="lb" id="…">` to obtain Taishō lines.
   - Keep `<span class="pc">` punctuation as CBETA's editorial punctuation, distinct from the text.
   - Map note anchors to the back-section notes, and store them as apparatus records with sigla.
   - Store the Taishō Pali-parallel note as a **scholarly evidence record** for the relation.
5. **Segmentation (derived):** create ReligionTexts segment IDs. For example, `mn10.pts:55.1` anchored to page and line, or one segment per VRI paragraph; and one segment per Taishō line or sentence for MA 98. Record the method version (IMP-08, M03).
6. **Parallel relation:**
   - One relation MN 10 ↔ MA 98, type "full" from Anālayo & Bucknell.
   - Evidence: the Taishō note, the Bingenheimer cluster (marked "untyped cluster") and Anālayo 2011.
   - It is shown in *Parallels* with all three sources (LIB-17, D-071).
7. **Section alignment:** import the §3.2 table as a *manual* alignment. Rows without a counterpart become explicit "no corresponding section" records, not omissions or additions (TXH-03).

### 7.3 Licensing posture for the MVP

| Use | PTS / GRETIL | VRI | CBETA | Bingenheimer | Ṭhānissaro (en) | Barkovskyi (uk) |
|---|---|---|---|---|---|---|
| Storage, display, full-text and trigram search | Yes, with attribution (pending BK-1) | Yes (non-commercial) | Yes (non-commercial, statement kept) | Yes (non-commercial, header kept) | Yes (non-commercial) | Yes (non-commercial) |
| Redistribution | Share-alike (pending BK-1) | Non-commercial | Non-commercial, share-alike | Non-commercial, GPL | Non-commercial | Non-commercial |
| Embeddings / AI analysis | No AI restriction stated. Share-alike question open | No restriction stated | No restriction stated. Share-alike question open | No restriction stated | No restriction stated | No restriction stated |
| Model training | Not planned | Not planned | Not planned | Not planned | Not planned | Not planned |

### 7.4 Blockers and open items

| # | Item | Impact | Mitigation **[R]** |
|---|---|---|---|
| BK-1 | PTS GRETIL notice: CC BY-SA 4.0 **and** "for scholarly purposes only" | Unclear whether display and AI processing count as scholarly use | Owner review; optionally ask the Pali Text Society. Meanwhile VRI can be the primary Pali text |
| BK-2 | SLTP/BJT has no stated licence | Third witness not ingestible | Catalogue only (D-074) unless the owner accepts the public-domain basis |
| BK-3 | Non-commercial terms (VRI, CBETA, Bingenheimer, Ṭhānissaro, Barkovskyi) | Blocks any future commercial use | Record per source (LIB-13); acceptable for the non-commercial project |
| BK-4 | No sentence-level segment IDs in any independent source | Derived segmentation needed | Define in M03 (IMP-08) |
| BK-5 | No open English translation of MA 98; no uk/ru for MN 10 or MA 98 | Translation display incomplete | Document the gap; secondary pair has uk |
| BK-6 | Taishō digital-text rights (CBETA asserts the publisher's copyright) | Future redistribution | Keep the CBETA statement; non-commercial only |
| BK-7 | Sanskrit and Gāndhārī witnesses unavailable as text | No third-language witness | Later research |
| BK-8 | Edition apparatus coverage differs (BJT footnotes, VRI notes, Taishō notes) | "No variant recorded" is not agreement | Record variant-source coverage (D-072) |

### 7.5 Critical Buddhist MVP feasibility criterion (Prompt 02C §6), re-assessed under D-076

| # | Requirement | Result with independent sources |
|---|---|---|
| 1 | Authentic Pali discourse | **Met.** MN 10 in the PTS (1888) and VRI editions; BJT as a third |
| 2 | Academically supported Chinese Āgama parallel | **Met.** MA 98: Taishō editors' note; Akanuma/Anesaki (via Bingenheimer); Anālayo & Bucknell (full parallel); Anālayo 2011 |
| 3 | Machine-readable original-language text for both | **Met.** GRETIL HTML and VRI XML (Pali); CBETA API JSON or TEI XML (Chinese) |
| 4 | Identifiable corresponding sections | **Met at section level** (§3.2, from the PTS, VRI and CBETA locators) |
| 5 | Documented textual difference | **Met.** D1–D5 between the parallels; E1 between Pali editions (three editions compared) |
| 6 | Suitable licences or identified permission requirements | **Met with conditions:** non-commercial (VRI, CBETA, Bingenheimer, translations); share-alike; the PTS "scholarly purposes" clause (BK-1); no AI-specific restrictions found |

**Overall: MET with conditions, without any SuttaCentral data.**
- Compared with the SuttaCentral route (Appendix A), the costs are:
  - derived segmentation (BK-4);
  - non-commercial terms on most sources;
  - no open English MA 98;
  - no Russian translation.
- The Ukrainian translation exists only for the secondary pair.

## 8. Sources (accessed 2026-10-23)

**Texts:** GRETIL PTS and BJT files (BS-20, BS-21); VRI XML (BS-06); CBETA API and XML P5 (BS-24, BS-04).

**Parallel references:**
- Taishō apparatus via CBETA.
- Bingenheimer, [Digital Comparative Catalog](https://mbingenheimer.net/tools/comcat/indexComcat.html).
- Anālayo & Bucknell, [correspondence table](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/correspondence-table.pdf).
- Anālayo, *A Comparative Study of the Majjhima-nikāya* (2011): [vol. 1](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/compstudyvol1.pdf), [vol. 2](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/compstudyvol2.pdf).
- Anālayo 2012, [*JOCBS* 3](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/dhammacakka1.pdf).

**Translations:** Ṭhānissaro, [MN 10](https://www.accesstoinsight.org/tipitaka/mn/mn.010.than.html) and [SN 56.11](https://www.accesstoinsight.org/tipitaka/sn/sn56/sn56.011.than.html); [Barkovskyi 2025](https://oriental-world.org.ua/journal/article/view/792).

## Appendix A. Historical SuttaCentral-based findings (excluded from acquisition by D-076)

Recorded on 2026-10-23 in Prompt 02C. The full text is in Git commit `4f860bd`.

- **Data:**
  - `bilara-data@6a395ce` provided segmented MN 10 (`mn10_root-pli-ms.json`, 235 segments) and MA 98 (`ma98_root-lzh-sct.json`, 306 segments), with shared segment IDs across root, translations, markup, references and variants.
  - `sc-data@2d9ca8d` `relationship/parallels.json` classified MN 10 ↔ MA 98 as *full*, and SN 56.11 ↔ SA 379 as *resembling*, with SA 379 *full* to SN 56.12.
- **Rights:**
  - Translations were CC0, but carried translator requests not to use them in "any AI-derived technologies".
  - SuttaCentral's licensing page politely asks that content not be used "for the creation of datasets for generative AI or similar".
  - Two conflicting publication records exist for the Pali root text.
- **Findings that remain valid:** the textual differences D1–D5 and E1 were first observed in those files. They have been **re-verified above from independent sources**.
