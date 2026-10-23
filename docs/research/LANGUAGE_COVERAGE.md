# Language Coverage — Originals and Published Translations for the MVP Candidates (M02, Prompt 02D)

**Research date:** 2026-10-23 (some items verified 2026-10-22 in Prompt 02B). **Status:** research findings for owner review. Recommendations are marked **[R]**.
Related: [LICENSING_ASSESSMENT.md](LICENSING_ASSESSMENT.md) (classes VS / CS / RC / EX / NS / IE) · [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) · [BUDDHIST_SOURCES.md](BUDDHIST_SOURCES.md) · [DECISIONS D-064, D-070, D-076](../DECISIONS.md) · [REQUIREMENTS LIB-12, LIB-15, TRA-01](../REQUIREMENTS.md)

## 1. Rules

- Only **authentic published translations** are listed. **No AI-generated translation is proposed as a substitute** (Rule 21, D-064).
- **Three statuses** are kept apart:

| Status | Meaning |
|---|---|
| **Available** | Exists, and a usable licence was verified (class VS or CS in the licensing assessment) |
| **Exists, not reusable** | A published translation exists, but its licence, copyright or D-076 prevents reuse now (RC, NS, EX or IE) |
| **Missing** | No published translation was found in this research |

- **Translation basis (LIB-12):** recorded only where the publisher states it. Otherwise it is recorded as *not stated*.
- **AI considerations** follow the licence (LICENSING_ASSESSMENT §5.3). They are summarized here.

## 2. Matrix

| Work | Original language (machine-readable) | en | uk | ru |
|---|---|---|---|---|
| **Gospel of John** (canonical MVP) | **Available**: Greek witnesses (NTVMR, CC BY); editions SBLGNT (CC BY), RP2018 (public domain) | **Available**: WEB | **Available**: Kulish/Puluj 1905 · Exists, not reusable: BJU 1996, Biblica 2022 | **Available**: Synodal |
| Mark 16 (optional second variation) | **Available** (as John) | **Available**: WEB | **Available**: Kulish/Puluj | **Available**: Synodal |
| **Gospel of Thomas** (non-canonical MVP) | **Available**: Coptic NHC II (Coptic SCRIPTORIUM, CC BY). Greek fragments: **Missing** as data | **Available**: Mattison (public domain) | **Missing** (none found) | **Exists, not reusable** (scholarly publications, RS) |
| **MN 10** (Pali MVP) | **Available, conditional**: VRI (CS); PTS (RC); BJT/SLTP (RC); tipitaka.lk (CS, Sinhala script, verbatim only) | **Available**: Ṭhānissaro (CC BY-NC) · Exists, not reusable: BPS (Nyanasatta, Soma), Ñāṇamoli & Bodhi (RS), Sujato (EX) · Unverified: Chalmers 1926 (IE) | **Missing** | **Exists, not reusable**: SV (theravada.ru) and "o" (Dhamma.gift), both EX under D-076; SV is also made from English |
| **MA 98** (Chinese MVP) | **Available, conditional**: CBETA (CS) | **Exists, not reusable**: BDK vol. II (IE, reported all rights reserved), Patton (EX), Anālayo 2013 (©, RS) | **Missing** | **Missing** |
| SN 56.11 (secondary) | **Available, conditional**: VRI (CS); PTS SN V (RC) | **Available**: Ṭhānissaro (CC BY-NC) | **Available**: Barkovskyi 2025 (CC BY-NC 4.0, PDF) | **Exists, not reusable**: SV, "o" (EX) |
| SA 379 (secondary) | **Available, conditional**: CBETA (CS) | **Exists, not reusable**: Patton (EX); Anālayo 2012 *JOCBS* includes a translation (licence not checked) | **Missing** | **Missing** |

## 3. Translation records

### 3.1 Christianity

| Work / language | Translator · edition | Source language and basis | Date | Coverage | Machine-readable | Licence | AI considerations |
|---|---|---|---|---|---|---|---|
| John, Mark (en) | **World English Bible** (`engwebp`), eBible.org | Update of the ASV (1901). "The New Testament was updated in places to conform to the Byzantine Majority Text reconstruction" (V, eBible preface) | Ongoing; package from source files dated 22 Oct 2026 | Whole Bible (66-book protocanon). John 7:53–8:11 and Mark 16:9–20 included **with notes** | **USFX/USFM zip**, HTML | Public domain. The name is a trademark (no "WEB" name on changed text) | None |
| John, Mark (ru) | **Synodal translation** (`russyn`), eBible.org | Not stated by eBible | Commonly dated 1876 (eBible SWORD name `russyn1876eb`, RS) | Whole Bible. Both passages included, **no notes** | USFX/USFM zip, HTML | Public domain (catalogue `Certified=False`) | None |
| John, Mark (uk) | **P. Kulish and I. Puluj** (`ukr1871`); contributor I. Nechui-Levytsky | Not stated by eBible | `dateCompleted` 1905 (package metadata) | Whole Bible without deuterocanon. Both passages included, **no notes** | USFX/USFM zip (verified structure), HTML | Public domain (package metadata) | None. Orthography is historical (e.g. "Вранцї") and is kept as published |
| John (uk), exists, not reusable | BJU 1996 (`ukr1996`); Biblica *New Ukrainian Translation* 2022 (`ukronpu`, NT+Psalms) | — | 1996; 2022 | — | On eBible | "© 1996 Bob Jones University"; "© 2022 Biblica, Inc." | Not reusable without permission |
| John (uk), unverified | `ukrfb` "Ukrainian Freedom Bible" (public domain per eBible catalogue; revision of Kulish); Ohienko translation (status reported inconsistently, RS) | — | — | — | eBible (`ukrfb`) | `ukrfb`: public domain (catalogue only, not inspected) | — |
| Thomas (en) | **Mark M. Mattison** (gospels.net) | "From Coptic NHC II,2" (page) | Not stated on the page | Prologue + sayings 1–114 (V). Saying titles are the translator's | **HTML only** | Public-domain dedication | None |
| Thomas (ru), exists, not reusable | Translations in Russian scholarly publications (for example in M. K. Trofimova's 1979 collection of Gnostic texts; studies by I. Yu. Miroshnikov) | Coptic (scholarly) | 1979 and later | — | Not checked | Copyrighted publications (RS) | Not reusable without permission |
| Thomas (uk) | **None found.** The Ukrainian "Євангеліє від Томи" hits concern the different *Infancy Gospel of Thomas* | — | — | — | — | — | **Missing** |

### 3.2 Buddhism

| Work / language | Translator · edition | Source language and basis | Date | Coverage | Machine-readable | Licence | AI considerations |
|---|---|---|---|---|---|---|---|
| MN 10 (en) | **Ṭhānissaro Bhikkhu**, "Satipatthana Sutta: Frames of Reference" (Access to Insight; dhammatalks.org) | Pali; base edition not stated. Follows the short noble-truths form ("For an elaboration … see DN 22") | ©1995; Access to Insight edition 2008, revised 2013 | Complete sutta | HTML | **CC BY-NC 4.0** | Non-commercial only. The author treats any sale as commercial |
| MN 10 (en), unverified | **Lord Chalmers**, *Further Dialogues of the Buddha* vol. 1 (Sacred Books of the Buddhists) | Pali (PTS edition, RS) | 1926 | MN 1–76 | archive.org scan + OCR text + EPUB (`in.gov.ignca.9135`) | Likely public domain by age (author's death reported as 1938, RS). No rights metadata | Check the OCR quality and rights before use |
| MN 10 (en), exists, not reusable | Nyanasatta Thera (BPS Wheel 19, 1993); Soma Thera (BPS 1981); Ñāṇamoli & Bodhi (Wisdom, RS); Sujato (SuttaCentral) | Pali | Various | — | HTML (Access to Insight) | BPS "otherwise, all rights reserved"; Wisdom © (RS); Sujato **EX** (D-076) | — |
| MN 10 (ru), exists, not reusable | "SV" (theravada.ru); "o" (Dhamma.gift) | **SV: from English** ("Перевод с английского … Nyanamoli & Bodhi"); o: from Pali (per SuttaCentral metadata) | 2024 revision (SV) | — | HTML | Distributed through SuttaCentral → **EX** (D-076). SV also has an unclear rights chain | — |
| MN 10 (uk) | **None found** | — | — | — | — | — | **Missing** |
| MA 98 (en), exists, not reusable | BDK *The Madhyama Āgama* vol. II (eds. Anālayo & Bucknell, 2020); Anālayo, *Perspectives on Satipaṭṭhāna* (2013, RS); Patton (SuttaCentral) | Classical Chinese (T 26) | 2013–2020 | MA 98 | PDF (BDK, RS) | BDK: reported all rights reserved (IE); Windhorse ©; Patton **EX** | — |
| MA 98 (uk, ru) | **None found** | — | — | — | — | — | **Missing** |
| SN 56.11 (en) | **Ṭhānissaro**, "Setting the Wheel of Dhamma in Motion" | Pali | ©1993 | Complete | HTML | **CC BY-NC 4.0** | As MN 10 |
| SN 56.11 (uk) | **M. O. Barkovskyi**, "Дгаммачаккаппаваттана-сутта / Переклад з палі …" | **Pali** (title) | 2025 (*Skhidnyi Svit* no. 3 (128): 201–211) | Complete, with introduction and commentary | **PDF** | **CC BY-NC 4.0** | Non-commercial. Manual segmentation needed |
| SN 56.11 (ru), exists, not reusable | SV; o | As MN 10 | — | — | — | **EX** (D-076) | — |
| SA 379 (en), exists, licence unknown | Anālayo 2012 (*JOCBS* 3: 12–46) translates SA 379 inside the article | Classical Chinese | 2012 | SA 379 | PDF | Not checked | — |

## 4. Original-language availability (summary)

| Language | MVP texts | Best available | Limitation |
|---|---|---|---|
| Koine Greek | John 7–8 (and Mark 16) in witnesses and editions | NTVMR (CC BY), SBLGNT (CC BY), RP2018 (PD) | Automated NTVMR retrieval needs INTF contact |
| Coptic (Sahidic) | Gospel of Thomas, NHC II | Coptic SCRIPTORIUM TEI (CC BY) | Greek fragments not available as data |
| Pali | MN 10, SN 56.11 | VRI (non-commercial); PTS (RC); BJT/SLTP (RC); tipitaka.lk (ND, Sinhala script) | No candidate is both openly licensed and in Roman script |
| Classical Chinese | MA 98, SA 379 | CBETA (non-commercial) | No open (BY/PD) digital Taishō text found |

## 5. Gaps that count as gaps (D-070)

- **Ukrainian:** Thomas, MN 10, MA 98, SA 379.
- **Russian:** MA 98 and SA 379 (none). Thomas, MN 10 and SN 56.11 exist but are not reusable now.
- **English:** MA 98 and SA 379 have no reusable translation.
- **[R]** The UI shows the original text plus whatever reusable translation exists, clearly labelled with its language. It never substitutes a machine translation (Rule 21).

## 6. Sources (verification dates)

- **eBible:**
  - Copyright pages and catalogue `translations.csv` (2026-10-22).
  - `ukr1871_usfx.zip` metadata (2026-10-23).
  - WEB preface <https://ebible.org/engwebp/FRT01.htm> (2026-10-23).
- **Access to Insight pages** `mn.010.than`, `mn.010.nysa`, `mn.010.soma`, `sn56.011.than` (2026-10-23).
- **dhammatalks.org** home page (2026-10-23).
- **theravada.ru** MN 10 page (2026-10-23).
- **Skhidnyi Svit**, article 792 (2026-10-23).
- **archive.org** metadata for `in.gov.ignca.9135` and `Chalmers-MN` (2026-10-23).
- **gospels.net**, Thomas page (2026-10-22).
- **Reported (RS):** Russian Thomas publications (search results only); BDK vol. II rights; Synodal date.
