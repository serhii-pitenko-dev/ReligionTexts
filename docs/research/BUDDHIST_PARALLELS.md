# Buddhism Parallels — Pali Discourses and Chinese Āgamas (M02, Prompt 02C)

**Research date:** 2026-10-23 · **Status:** research findings for owner review. These are **not approved decisions**. Recommendations are marked **[R]**.
Related: [BUDDHIST_SOURCES.md](BUDDHIST_SOURCES.md) (source IDs BS-xx, rights codes) · [BUDDHIST_CHRONOLOGY.md](BUDDHIST_CHRONOLOGY.md) · [CHRISTIAN_VARIANTS.md](CHRISTIAN_VARIANTS.md) · [DECISIONS D-063, D-071, D-072, D-074](../DECISIONS.md) · [REQUIREMENTS LIB-17, TXH-02, TXH-03](../REQUIREMENTS.md)

## 1. Evidence rules and distinctions

- **A Chinese Āgama discourse is not a translation of a surviving Pali text.**
  - The Āgamas were translated into Chinese from Indic originals transmitted by other schools.
  - For example, the *Madhyama-āgama* was "translated in the Eastern Jin dynasty in 397–398 CE by Gautama Saṁghadeva … and a team including Saṅgharakṣa as reciter" (SuttaCentral `ma98.html` footer, V). It is usually attributed to the Sarvāstivāda school (same footer; RS for the scholarly debate).
  - A Pali discourse and its Āgama parallel are therefore **independently transmitted versions**. Neither is presented as the source of the other, and neither as the "original" (TXH-03, D-071).
- **Three kinds of relationship are kept apart (Prompt 02C §2):**

| Kind | Example (verified) | How it appears in the data |
|---|---|---|
| **Independently transmitted parallel discourses** | MN 10 (Pali) ↔ MA 98 (Chinese) ↔ EA 12.1 (Chinese) ↔ SHT Sutta 11 (Sanskrit fragments) | SuttaCentral *full* parallels (unmarked IDs in `parallels.json`) |
| **Different editions of the same textual tradition** | MN 10 in the Mahāsaṅgīti (`ms`) against the VRI Chaṭṭha Saṅgāyana, Buddhajayanti, Thai and PTS editions; MA 98 in the SuttaCentral Taishō text against the Song, Yuan and Ming readings | `variant/` layer (`lemma → variant (editions)`), and second editions (BS-06, BS-04) |
| **Similar subject matter without established textual parallelism** | MN 10 and MN 119 / MA 81 (body-mindfulness discourses) are *resembling*, not full, parallels. AI-detected thematic similarity is never a parallel | SuttaCentral `~` (resembling), `mentions`, `retells`. AI similarity is stored separately and labelled (D-072) |

- **Observations against hypotheses.**
  - What is verified in the data (presence or absence of a section, wording) is reported as an observation.
  - Explanations of *why* versions differ, or *which is earlier*, are scholarly hypotheses. They are attributed, never stated as fact.
  - Anālayo (2011, vol. 2: 875–877) warns that many differences "appear to be simply accidents of transmission … attributed to the very nature of oral transmission and to the limitations of human memory". He adds that he is "not intending to rule out that some differences have been consciously introduced". **Neither deliberate editing nor its absence is assumed.**
- **SuttaCentral parallel types** (V, [SuttaCentral wiki](https://github.com/suttacentral/suttacentral/wiki/Parallels-information)):
  - *full*: "different versions of the same text", reversible;
  - *resembling* (`~`): "similar text but with different wording" or "partially the same", not automatically reversed;
  - *mention*: one text quotes or names another;
  - *retelling*: a story told again elsewhere.
  - **SuttaCentral does not cite a publication per relation**, so the MVP adds an editorial citation (§7).

## 2. Data structures verified

| Item | Value (verified 2026-10-23) |
|---|---|
| Text files | `bilara-data@6a395ce`, one JSON object per text per layer (BUDDHIST_SOURCES BS-01) |
| Segment IDs | `{uid}:{section}.{segment}`, e.g. `mn10:42.3`, `ma98:47.6`. Headings use `.0` / `.0.n`. Range sections such as `mn10:18-23.1` |
| Shared keys | Root, translations, `html`, `reference` and `variant` of one text have identical key sets (MN 10: 235; MA 98: 306) |
| Edition references | MN 10: `pts-vp-pli1.56` (PTS MN I 56), `ms9M_302`, `vri12.71`, … MA 98: `t26.582b8` (Taishō no. 26, p. 582, register b, line 8) |
| Parallels | `sc-data@2d9ca8d`, `relationship/parallels.json`: groups of UIDs, with `~` for resembling and `#` for section anchors. Section-level example: `["dn22#17.1", "mn10#44.1", "mn9#14-18.1"]` |
| API (verification only) | `/api/parallels/{uid}`, `/api/bilarasuttas/{uid}/{translator}?lang=en` |

## 3. Primary candidate: MN 10 Satipaṭṭhānasutta ↔ MA 98 念處經

### 3.1 Identity and data

| | MN 10 | MA 98 |
|---|---|---|
| Title in data | `mn10:0.2` "Satipaṭṭhānasutta" (Mahāsaṅgīti). VRI XML: "Mahāsatipaṭṭhānasuttaṃ" | `ma98:0.2` 念處經 |
| Collection | *Majjhima Nikāya*, Pali (Theravāda transmission) | *Madhyama-āgama* 中阿含經, Taishō no. 26, sūtra 98 |
| Location in printed editions | PTS MN I 55 ff. (Anālayo 2011: 73); SuttaCentral reference `pts-vp-pli1.56` at `mn10:2.1` | T I 582b07–584b28 (SuttaCentral API `volpages` "T i 582b07"; reference layer `t26.582b8` … `t26.584b28`) |
| Root file | `root/pli/ms/sutta/mn/mn10_root-pli-ms.json`: 235 segments, 31,162 bytes, SHA-256 `34c9a49a84a76d70fc366529973cfe8d1627728f38057de9117e67328fea745b` | `root/lzh/sct/sutta/ma/ma98_root-lzh-sct.json`: 306 segments, 16,704 bytes, SHA-256 `9964866f00da14acc4930c957eb9e78fe13f857bc28505a837aa4f12f10f8613` |
| Edition | Mahāsaṅgīti Tipiṭaka (2005). Second edition available: VRI `romn/s0201m.mul.xml` (non-commercial) | SuttaCentral Taishō (from SAT 2018, with CBETA corrections). Cross-check: CBETA `T/T01/T01n0026.xml` (non-commercial) |
| Variant layer | 9 non-empty entries (sigla bj, sya-all, pts1ed, mr, si) | 21 non-empty entries (sigla 宋, 元, 明, 聖, 大) |
| Translations | **en** Sujato (CC0 + AI request) · **ru** `sv` (CC0; made from English, BS-16) · **ru** `o` (CC0; from Pali) · also de, it, lt, pl, sr, gu, hi · **uk: none found** | **en** Patton (CC0 + AI request) · **ru/uk: none found** |
| Relationship | SuttaCentral: **full** parallel of MA 98, DN 22, EA 12.1 and SHT Sutta 11. *Resembling*: MA 31, MA 81, MN 119, T 32 | SuttaCentral: **full** parallel of MN 10, DN 22, EA 12.1 and SHT Sutta 11 |
| Scholarly identification | Anālayo 2011, vol. 1: 73 n. 232: "the Chinese parallels are MĀ 98 at T I 582b-584b and EĀ 12.1 at T II 568a-569b" (V) | Same |

Other witnesses of this discourse:

| Witness | Data available | Evidence status |
|---|---|---|
| **DN 22** Mahāsatipaṭṭhānasutta (Pali) | Segmented in bilara | — |
| **EA 12.1** (*Ekottarika-āgama*, T II 568a01–569b13) | Legacy HTML only (`sc-data/html_text/lzh/sutta/ea/ea12/ea12.1.html`), no segment IDs | — |
| **SHT Sutta 11** (Sanskrit fragments "SHT 614, 862, 1180 A1, 3039", "Identified in SHT vii p. 286" per SuttaCentral API) | **No text found** | **Insufficient evidence** for any passage-level statement about these fragments in this research |

### 3.2 Section-level correspondence (manual alignment)

SuttaCentral provides **no segment-to-segment crosswalk** between MN 10 and MA 98; the relation is at text level. The table below is a **manual, section-level alignment** made in this research from the two texts and from Anālayo's Tables 1.11–1.14 (2011, vol. 1: 80–90). Its alignment origin is *manual* (DOMAIN_GLOSSARY §3.4). Status: draft, for owner review.

| Section | MN 10 segments | MA 98 segments | Note |
|---|---|---|---|
| Setting | `1.1`–`1.6` (Kurus, Kammāsadhamma) | `1.1`–`1.2` (拘樓瘦 … 劍磨瑟曇) | — |
| "Direct path" statement | `2.1` | `2.1`–`2.4` | — |
| Past, future and present Tathāgatas abandon the five hindrances and develop the satipaṭṭhānas and the seven awakening factors | — | `3.1`–`3.7` | MA 98 only (D3) |
| Summary of the four satipaṭṭhānas | `3.1`–`3.6` | `4.1`–`4.2` | — |
| Body: breathing | `4.0.1`–`5.5` | `13.1`–`14.3` | Different position |
| Body: postures | `6.0`–`7.5` | `5.0`–`6.3` | — |
| Body: clear comprehension of activities | `8.0`–`9.3` | `7.1`–`8.3` | — |
| Body: countering unwholesome thoughts; forceful mind control | — | `9.1`–`12.3` | MA 98 only |
| Body: four absorption similes; perception of light; reviewing sign | — | `15.1`–`26.3` | MA 98 only |
| Body: anatomical parts | `10.0`–`11.3` | `27.1`–`28.3` | — |
| Body: elements | `12.0`–`13.3` (**four** elements) | `29.1`–`30.3` (**six** elements) | D2 |
| Body: corpse in decay | `14.0`–`31.6` | `31.1`–`40.4` | — |
| Feelings | `32.0`–`33.5` | `41.0`–`42.4` | MA adds bodily/mental and sensual/non-sensual (Anālayo Table 1.12) |
| Mind | `34.0`–`35.5` | `43.0`–`44.4` | Lists differ (Anālayo Table 1.13) |
| Dharmas: hindrances | `36.0.1`–`37.5` | `47.1`–`48.3` (五蓋) | D1 |
| Dharmas: aggregates | `38.0`–`39.5` | — | D1 |
| Dharmas: sense fields | `40.0`–`41.5` | `45.1`–`46.3` (內六處) | D1; order differs |
| Dharmas: awakening factors | `42.0`–`43.5` | `49.1`–`50.4` (七覺支) | D1 |
| Dharmas: noble truths | `44.0`–`45.6` (short form, see E1) | — | D1 |
| Prediction of results | `46.1`–`46.23` (seven years → seven days) | `51.1`–`54.2` (seven years → … → "少少須臾頃" a short moment) | D4 |
| Conclusion | `47.1`–`47.6` | `55.1`–`55.2` | — |
| Chapter summary verse (*uddāna*) | `48.0`–`48.4` | — | Belongs to the edition's chapter (vagga) structure, not to the discourse |

## 4. Documented textual differences

**Differences between the parallel discourses** (observations verified in the data; documented in the scholarship):

| # | Observation | Data evidence | Scholarly documentation |
|---|---|---|---|
| **D1** | Contemplation of dharmas. **MN 10:** hindrances, aggregates, sense fields, awakening factors, four noble truths. **MA 98:** internal six sense spheres, five hindrances, seven awakening factors. **No aggregates, no noble truths** | MN 10 headings `36.0.2`, `38.0`, `40.0`, `42.0`, `44.0`. MA 98 closing phrases `46.3` "謂内六處", `48.3` "謂五蓋也", `50.3` "謂七覺支". No 五陰 or 四聖諦 section in `45`–`50` | Anālayo 2011, vol. 1: 90, Table 1.14: "Contemplation of the aggregates and contemplation of the four noble truths are not found in either of the two Chinese parallels" (V) |
| **D2** | Elements: **four** in MN 10 against **six** in MA 98 | `mn10:12.2` "pathavīdhātu āpodhātu tejodhātu vāyodhātū". `ma98:29.3` "地界水界火界風界空界識界" | Anālayo 2011, vol. 1: 80, Table 1.11 and n. 272 (V) |
| **D3** | MA 98 opens with a statement about Tathāgatas of the past, future and present. MN 10 has no counterpart | `ma98:3.1`–`3.7` | Anālayo 2011, vol. 1: 93 n. 337 ("MĀ 98 at T I 582b12") (V) |
| **D4** | Prediction. MN 10 counts down from seven years to seven days. MA 98 continues down to a single morning or evening | `mn10:46.22` (sattāhaṁ). `ma98:54.1`–`54.2` (朝行如是暮必得昇進) | Anālayo 2011, vol. 1: 96 (V) |
| **D5** | Body contemplation inventory. MA 98 has additional exercises (`9`, `11`, `15`–`26`) and a different order | See §3.2 | Anālayo 2011, vol. 1: 80, Table 1.11 (V) |

**Differences between editions of the same tradition:**

| # | Observation | Data evidence | Documentation |
|---|---|---|---|
| **E1** | MN 10 noble-truths section. The **Mahāsaṅgīti** text on SuttaCentral has the **short** form. The **VRI** text (Chaṭṭha Saṅgāyana digital edition), titled *Mahāsatipaṭṭhānasuttaṃ*, **expands every truth** (*Dukkhasaccaniddeso* … *Maggasaccaniddeso*) | `mn10:44.1`–`44.3`, and SuttaCentral's comment at `44.3` says DN 22 expands at this point. VRI `romn/s0201m.mul.xml` (V). **SuttaCentral's variant layer has no entry here** | Anālayo 2011, vol. 1: 90 n. 328: the PTS and Ceylonese editions have the short version; the Burmese and Siamese editions have the elaborate one (V) |
| **E2** | Pali edition variants, e.g. the bone list in `mn10:24.1` differs in sya-all, pts1ed and si; `mn10:10.3` putoḷi / mūtoḷī / mutoḷī | `variant/pli/ms/…/mn10_variant-pli-ms.json` (9 entries) | Editions identified in `sc-data/misc/root_edition.json` |
| **E3** | Chinese edition variants, e.g. `ma98:4.2` 如是觀覺心法 → 如是覺心觀法 (宋, 元); `ma98:47.8` 調 → 掉 (元, 明); `ma98:49.6` 法 → 擇法 (宋, 元, 明) | `variant/lzh/sct/…/ma98_variant-lzh-sct.json` (21 entries) | CBETA witness list in the T26 TEI header (【宋】, 【聖】, 【大】 …). Expanding each siglum (e.g. 聖 conventionally = the Shōgozō manuscripts) is **RS** |

**Data-quality lesson (E1).** An empty variant entry **does not mean** that all editions agree. Variant coverage has to be recorded as a property of each variant dataset (D-072: unknown stays explicit).

**Interpretations to show only as attributed hypotheses** (reported in Anālayo 2011, vol. 1: 90 n. 326, 93; not verified by ReligionTexts):
- Bronkhorst (1985): the seven awakening factors may be the most ancient form of contemplation of dharmas.
- Schneider (1980/1992): the four noble truths were the original nucleus.
- Anālayo: hindrances and awakening factors are "central topics", and the detailed exposition is a later development.

## 5. Secondary candidate: SN 56.11 Dhammacakkappavattanasutta ↔ SA 379 (轉法輪)

- **Relationship (V, SuttaCentral):** SA 379 is a **full** parallel of **SN 56.12**. For **SN 56.11** it is only *resembling*.
- **The full parallels of SN 56.11** (names from the SuttaCentral API, V) are discourse versions in other languages plus Vinaya and biographical narratives:
  - discourse versions: D 31 (Tibetan, *Dharma-cakra-pravartana-sūtra*) and T 109 佛說轉法輪 (Chinese);
  - biography: Lal 26 (Sanskrit *Lalitavistara*, *Dharmacakrapravartanaparivarta*);
  - Vinaya: San Mu Kd 17 (Sanskrit *Saṅghabhedavastu*), Kd 1 (Pali *Mahākhandhaka*), T 1450.6 (Chinese 根本說一切有部毘奈耶:破僧事), and the Chinese Vinaya chapters Lzh Dg Kd 1 and Lzh Mi Kd 1.
- **Data (V):**
  - `root/pli/ms/sutta/sn/sn56/sn56.11_root-pli-ms.json`: 60 segments, SHA-256 `c733b9ad6007f88b95bedd8904599f76d9b7fa999be2d56b9cd87c5acb4550d7`.
  - `root/lzh/sct/sutta/sa/sa301-400/sa379_root-lzh-sct.json`: 65 segments, SHA-256 `dbd692ea6afe4a1f0c64cc50b6f31bdcfcae253d44cdcd537c9f349dca807d33`.
- **Verified difference:**
  - SA 379 has **no counterpart** to SN 56.11's teaching on the two extremes and the middle way, or to the noble eightfold path (`sn56.11:2.1`–`3.4`).
  - It also lacks the explanation of each truth (`4.1`–`4.10`).
  - It begins directly with the truths in "three turnings, twelve aspects" (三轉十二行).
  - Both texts have the episode in which Kauṇḍinya (憍陳如 / Koṇḍañña) understands (`sn56.11:11.1`; SA 379).
- **Scholarly documentation (V):** Anālayo, "The Chinese Parallels to the Dhammacakkappavattana-sutta (1)", *Journal of the Oxford Centre for Buddhist Studies* 3 (2012): 12–46, section "Study". He notes "the absence of any mention in the Saṃyukta-āgama version of the two extremes" and "the lack of any explanation regarding the nature of the four noble truths".
- **Why it is useful:**
  - It has the **widest translation coverage**: en (Sujato; Patton for SA 379), ru (`sv`, `o`), and the **only verified Ukrainian translation** found (Barkovskyi 2025, CC BY-NC 4.0, PDF; BS-15).
  - Its relationship status (*resembling*) shows the full/resembling distinction in the UI.

## 6. Further comparison opportunities and limitations

**More pairs where both sides are segmented** (SuttaCentral full parallels, V):

| Chinese | Pali |
|---|---|
| MA 9 | MN 24 |
| MA 10 | MN 2, AN 6.58 |
| MA 31 | MN 141 |
| MA 81 | MN 119 |
| MA 200 | MN 22 |
| MA 2, 3, 4, 5, 6, 8 | AN 7.69, 7.67, 7.15, 7.72, 7.55, 7.66 |
| MA 16 | AN 3.65 |
| EA 19.1 | SN 6.1, MN 26 (sections) |
| SA 1–36, 139, 154–163, 259, 723–810, 1198–1207 | Segmented; parallels not individually checked |

**Verse-level multi-tradition parallels (expansion):**
- Example: Dhp 183, with full parallels in the Udānavarga (Sanskrit, `uv28#uv28.1`), the Patna Dharmapada (`pdhp342-357#pdhp357`), T 210, T 212, T 213 (Chinese), DN 14, and several Sanskrit Prātimokṣa texts.
- The Pali and Patna texts are segmented in bilara. The Patna Dharmapada English translation is CC BY-SA 3.0 (`scpub69`); the licence of its root text was not separately checked.
- The Gāndhārī Dharmapada exists only as HTML with unclear rights (BS-11).

**Limitations:**
1. Parallels data asserts *that* texts correspond, not *where*. Below text level, alignment is manual, except for some `#` section anchors.
2. Most Āgama texts (for example 207 of the 222 MA discourses) have **no segment IDs**. Their legacy HTML from CBETA offers only Taishō line anchors (`t0582b08`).
3. No Sanskrit or Gāndhārī **text** was obtained for any Pali–Āgama pair. SHT fragments are metadata only.
4. Chinese translation of Indic originals adds a layer: a difference may come from the Indic source, the translation team, or later Chinese transmission (E3). The data alone cannot decide which (D-072).

## 7. Recommended Buddhism MVP Dataset

**[R]** This is a proposal for owner review, not an approved decision. It is the smallest dataset that exercises parallels, witness and edition comparison, and translation display for Buddhism. The MVP is not Phase 1 completion (D-070).

### 7.1 Selection

| Role | Data | Source and file (at pinned commit) | Rights posture **[R]** |
|---|---|---|---|
| **Pali discourse** | **MN 10**: root, `html`, `reference`, `variant` | BS-01: `root/pli/ms/sutta/mn/mn10_root-pli-ms.json`, `html/pli/ms/sutta/mn/mn10_html.json`, `reference/pli/ms/sutta/mn/mn10_reference.json`, `variant/pli/ms/sutta/mn/mn10_variant-pli-ms.json` | Public Domain Mark (`scpub64`). **Record the conflicting `scpub38`.** No AI processing until the owner decides (BUDDHIST_SOURCES §5) |
| **Chinese parallel** | **MA 98**: root, `html`, `reference`, `variant` | BS-01: `root/lzh/sct/sutta/ma/ma98_root-lzh-sct.json` (+ cognates) | Public Domain Mark (`scpub39`). Record the CBETA/Taishō position. No AI processing until decided |
| **Parallel relation** | MN 10 ↔ MA 98 *full* (+ DN 22, EA 12.1, SHT Sutta 11), with the SuttaCentral source | BS-02: `relationship/parallels.json` (group containing `"mn10"` and `"ma98"`) | Outside copyright per SuttaCentral; cite SuttaCentral |
| **Scholarly citation and section alignment** | Anālayo 2011 identification + the §3.2 table | Editorial layer (LIB-19, *draft*), alignment origin *manual* | Own work, with references |
| **Second Pali edition** (optional, for E1) | VRI MN 10 | BS-06: `romn/s0201m.mul.xml` (extract MN 10) | Non-commercial, attribution |
| **Translations** | en: Sujato (MN 10), Patton (MA 98) · ru: `o` (MN 10; from Pali) · ru `sv` only after the rights-chain check · uk: **gap** | BS-01 `translation/…` | CC0. Honour the AI request: **store, display and full-text index only; no embeddings or AI analysis** |
| **Secondary pair** (optional) | SN 56.11 ↔ SA 379 (*resembling*) + Ukrainian SN 56.11 | BS-01 files (§5) + BS-15 PDF | uk: CC BY-NC 4.0, manual segmentation |
| **Witness metadata** | EA 12.1 (legacy HTML), SHT Sutta 11 (metadata) | BS-02, API | Catalogue only. Attestation for SHT: *insufficient evidence* |

### 7.2 Acquisition (for a future .NET importer — nothing implemented here)

1. **Pin commits** and record them:
   - `bilara-data` `6a395ceb6f28549111d7d96859f7f6f6610afc01`;
   - `sc-data` `2d9ca8da858f94302ed6783e2717bf73d651881b`;
   - optional VRI `05d5d3c7cede65195bebf7e99b1943db80057cc5`.
2. **Retrieve files over HTTPS from `raw.githubusercontent.com`**, for example `GET https://raw.githubusercontent.com/suttacentral/bilara-data/6a395ceb6f28549111d7d96859f7f6f6610afc01/root/pli/ms/sutta/mn/mn10_root-pli-ms.json`.
   - Total size for the MVP pair: under 300 KB without the parallels file. `parallels.json` is 1.5 MB. The VRI MN file is 1.8 MB.
   - Store the raw bytes, SHA-256, URL, retrieval timestamp and commit (IMP-04).
   - Store the publication record from `_publication-v2.json` and the licensing page item `licensing:27` as rights evidence (LIB-13).
3. **Parse each JSON layer as an ordered key/value object.**
   - Use document order, for example `System.Text.Json` `JsonDocument` property enumeration.
   - Check that all cognate layers have the same key set (verified: 235 / 306).
   - Keep the `html` templates separate from the text (source integrity).
4. **Normalize references:**
   - Taishō `t26.582b8` → CBETA line ID `T01n0026_p0582b08` (Taishō volume 1, from CBETA's path `T/T01/`);
   - PTS `pts-vp-pli1.56` → "PTS MN I 56".
5. **Parallels:** read the group from `parallels.json`.
   - Unmarked = full; `~` = resembling.
   - Keep `#` anchors as section-level relations.
   - Record provenance "SuttaCentral sc-data @2d9ca8d" and attach the editorial citation (Anālayo 2011) as a separate evidence record (D-071, LIB-17).
6. **Variants:** parse `lemma → variant (sigla)`.
   - Separators are `;` for multiple variants of one lemma and the pipe character for multiple lemmas.
   - `()` marks a passage absent from the Mahāsaṅgīti.
   - Store parsed variants as edition-level textual-variant records with the sigla resolved from `misc/root_edition.json`. Keep the raw string as well.
7. **Section alignment:** import the §3.2 table as a *manual* alignment. Rows without a counterpart become explicit "no corresponding section" records. They are **not** treated as omissions or additions (TXH-03).

### 7.3 Licensing posture for the MVP

| Use | Root texts (Pali `ms`, Chinese `sct`) | SuttaCentral translations with AI clause | `ru/o` | Parallels data |
|---|---|---|---|---|
| Storage, display, full-text and trigram search | Yes | Yes | Yes | Yes |
| Redistribution | Yes (attribute SuttaCentral; "values" request) | Yes (CC0; attribute) | Yes | Yes |
| Embeddings / AI analysis | **Pending owner decision and SuttaCentral contact** | **No** (honour the request) | Pending (site-level request) | Pending |
| Model training | No (request; not planned) | No | No | No |

### 7.4 Blockers and open items

| # | Item | Impact | Mitigation **[R]** |
|---|---|---|---|
| BK-1 | AI-use requests (translator clause and SuttaCentral site-level) | Comparative AI features for Buddhism cannot use SuttaCentral texts without a decision | Owner decision; contact SuttaCentral; MVP uses non-AI comparison |
| BK-2 | Conflicting publication records for the Pali root (`scpub38` / `scpub64`) | Rights metadata ambiguous | Record both; ask SuttaCentral |
| BK-3 | Taishō digital-text rights (SuttaCentral public domain against CBETA non-commercial and Daizō Shuppan) | Future commercial or open redistribution | Record both positions; non-commercial use OK |
| BK-4 | No Ukrainian translation of MN 10 or MA 98; no Russian translation of MA 98 | Localization of the text pair | Document the gap; uk for SN 56.11 only |
| BK-5 | `ru/sv` made from the copyrighted Ñāṇamoli & Bodhi English | Rights chain unclear | Use `ru/o` (from Pali) for the MVP |
| BK-6 | No section-level crosswalk in the source data | Manual alignment needed | §3.2 table as an editorial draft |
| BK-7 | Sanskrit (SHT) and Gāndhārī witnesses not available as text | No third-language witness in the MVP | Later research; contact gandhari.org editors |
| BK-8 | Variant layers incomplete (E1) | Risk of reading "no variant" as agreement | Record variant-dataset coverage; add the VRI edition |

### 7.5 Critical Buddhist MVP feasibility criterion (Prompt 02C §6)

| # | Requirement | Result |
|---|---|---|
| 1 | Authentic Pali discourse | **Met.** MN 10, Mahāsaṅgīti root text (BS-01) |
| 2 | Academically supported Chinese Āgama parallel | **Met.** MA 98: SuttaCentral *full* parallel, and identified by Anālayo 2011, vol. 1: 73 n. 232 |
| 3 | Machine-readable original-language text for both | **Met.** Segmented JSON for both (BS-01), plus CBETA and VRI as second sources |
| 4 | Identifiable corresponding passages or sections | **Met at section level** (§3.2, manual). Segment-level correspondence is not provided by any source |
| 5 | At least one documented textual difference | **Met.** D1–D5 verified in data and documented by Anālayo; E1 is an edition-level difference |
| 6 | Suitable licences or clearly identified permission requirements | **Met with conditions.** Root texts and parallels are public domain or outside copyright per SuttaCentral. Translations are CC0. AI processing is subject to the requests listed (BK-1, BK-2) |

**Overall: MET, with conditions.**
- The workflow for display, comparison and parallels is reproducible from pinned public data.
- AI processing of these texts must wait for the owner's decision on the SuttaCentral requests.
- Ukrainian is missing for the primary pair.

## 8. Sources (accessed 2026-10-23)

- SuttaCentral `bilara-data`, `sc-data` and API: see BUDDHIST_SOURCES BS-01 to BS-03.
- Anālayo. *A Comparative Study of the Majjhima-nikāya.* 2 vols. Taipei: Dharma Drum, 2011. Author's PDFs:
  - [vol. 1](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/compstudyvol1.pdf), MN 10 at pp. 73–97;
  - [vol. 2](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/compstudyvol2.pdf), Conclusion pp. 875–877.
- Anālayo. "The Chinese Parallels to the Dhammacakkappavattana-sutta (1)." *JOCBS* 3 (2012): 12–46. [Author's PDF](https://www.buddhismuskunde.uni-hamburg.de/pdf/5-personen/analayo/dhammacakka1.pdf).
- VRI Tipiṭaka XML: <https://github.com/VipassanaTech/tipitaka-xml> (`romn/s0201m.mul.xml`).
- CBETA XML P5: <https://github.com/cbeta-org/xml-p5> (`T/T01/T01n0026.xml` header).
- Barkovskyi 2025 (Ukrainian SN 56.11): <https://oriental-world.org.ua/journal/article/view/792>.
