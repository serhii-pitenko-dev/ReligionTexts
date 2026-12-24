# Domain Implications — Handoff from M02 to M03 (Prompt 02E)

**Date:** 2026-10-23 · **Status:** requirements derived from M02 evidence, for M03 domain modelling. **No tables, schemas or code are designed here** (M03/M04). Recommendations are marked **[R]**.
Related: [INITIAL_CORPUS](INITIAL_CORPUS.md) · [SOURCE_FORMAT_ANALYSIS](SOURCE_FORMAT_ANALYSIS.md) · [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) · [TEXTUAL_VARIANTS_CASE_STUDIES](TEXTUAL_VARIANTS_CASE_STUDIES.md) · [HISTORICAL_CHRONOLOGY](HISTORICAL_CHRONOLOGY.md) · [DOMAIN_GLOSSARY](../history/DOMAIN_GLOSSARY.md) · [REQUIREMENTS LIB, TXH, TRA, IMP, CAI](../REQUIREMENTS.md) · [DECISIONS D-063, D-065, D-071, D-072, D-074, D-076](../DECISIONS.md)

## 1. The four layers every text has

Every text that M02 found has up to four layers. Each layer has its own **rights and provenance**, so the model must not collapse them:

| Layer | Example (Christianity) | Example (Buddhism) | Rights relevance |
|---|---|---|---|
| Ancient work | Gospel of John | MN 10 Satipaṭṭhānasutta; MA 98 念處經 | Not in copyright |
| Physical witness or printed edition | P66 (papyrus); SBLGNT 2010 | Taishō 1924–1934; PTS MN I (1888); BJT (1960s–70s) | Editions may be protected |
| Digital transcription or input | INTF transcription of P66 (TEI) | Dhammakaya input of PTS (1989–1996); SLTP input (1991–1994); CBETA digital Taishō | Licence of the digital work |
| File or version actually acquired | NTVMR response (2026, SHA-256) | GRETIL file (Last-Modified 2016); CBETA release 2026R2; VRI commit `05d5d3c` | Version, checksum, licence text at retrieval |

## 2. Translation history (mandatory, Prompt 02E §5)

**Owner requirement:** one work may have **many translations into the same language**, by different translators in different periods. One translation may have **several revised editions**. Translations are **never one record per language**. This is added to the requirements as **LIB-21** (see REQUIREMENTS).

**Each identifiable translation edition records:**
- translator(s);
- language;
- translation date and publication date (separately);
- edition and revision history;
- source textual edition, when known;
- **intermediate language**, when applicable;
- source provenance;
- attribution and licence;
- passage alignment.

**Evidence from M02:**

| Case | What it shows |
|---|---|
| **WEB** | A revision of the ASV (1901). Its NT was "updated in places to conform to the Byzantine Majority Text". eBible rebuilds the package continuously (source files dated 22 Oct 2026). → revision chain, base-text change, edition dates |
| **Kulish/Puluj** | Completed 1905, with contributor Nechui-Levytsky. eBible lists a separate **"Ukrainian Freedom Bible"** (`ukrfb`), a revision based on Kulish. → one translation, several derived editions |
| **Ṭhānissaro MN 10** | ©1995; Access to Insight edition ©2008; "last revised for Access to Insight on 30 November 2013"; dhammatalks.org carries a possibly newer version ("The updated version is freely available at …"). → one translation, several revisions in different places |
| **Russian "SV" MN 10** | "Перевод с английского … Nyanamoli & Bodhi". → an **indirect translation**: Pali → English (Ñāṇamoli & Bodhi) → Russian. Excluded by D-076 here, but the chain must be representable (LIB-12) |
| **Mattison, Thomas** | Saying titles are the translator's additions. → editorial apparatus inside a translation must be distinguishable |
| **Barkovskyi SN 56.11** | Translation with introduction and commentary in a journal (DOI, issue, pages). → bibliographic identity of a translation edition |

## 3. Domain requirements by area

### 3.1 Works and collections
- A work has an identity independent of language and version (LIB-02).
- Collections are tradition-relative: Gospel of John in the New Testament; MN 10 in the *Majjhima Nikāya*; MA 98 in the *Madhyama-āgama* and in the Taishō canon as T 26 (LIB-04, LIB-05).
- **Parallel works stay separate works** (MN 10 and MA 98), linked by a parallel relation (D-071, §3.8).

### 3.2 Manuscript witnesses
- **Identifiers:** siglum (P66, 01), INTF `docID` (10066), GA number, holding institution and shelfmark.
- **Data:** contents overview, dating hypotheses (LIB-10), coverage, and external image links (D-066).
- **Kinds of witness:** physical manuscripts (Greek papyri and codices; NHC II), and **edition sigla that stand for witnesses** (Taishō 【宋】【元】【明】【聖】, BJT *syā*, *sī.1*). The second kind are not physical-manuscript records.

### 3.3 Editions and transcriptions
These are **distinct kinds of text version** (TXH-01):
- critical editions (SBLGNT);
- textform editions (RP2018);
- canonical-collection editions (PTS, BJT, Chaṭṭha Saṅgāyana/VRI, Taishō/CBETA);
- transcriptions of one witness (NTVMR, CNTR);
- translations.

**Edition-level differences are data** (MN 10 truths section: PTS/BJT short, VRI expanded). Each edition is therefore its own text version.

### 3.4 Corrections and reading layers
Corrections and readings must be represented as **layers**, not flattened:
- first hand, corrector, corrector2 (NTVMR `<app>` that can span several words and change word order);
- CNTR `x{…}` uncorrected original;
- CBETA corrections 【CB】 against the Taishō base 【大】;
- supplied text, unclear text, gaps (reason and extent);
- the NTVMR "no data" placeholder, which is distinct from absence.

Every comparison result must state its reading layer (TEXTUAL_VARIANTS_CASE_STUDIES §2.2).

### 3.5 Translation editions and revision history
As §2 above (LIB-03, LIB-12, LIB-21).

### 3.6 Segments and passage identifiers
- **Source locators are kept as they are:**
  - verse (John 8:12 in six notations);
  - page and line (PTS MN I 57; BJT p. 134);
  - paragraph (VRI 111);
  - Taishō line (`T01n0026_p0583b17`);
  - saying (Thomas 77).
- **ReligionTexts' own segment IDs** are a separate, derived layer anchored to those locators. They must stay stable across re-imports (LIB-07, IMP-06, IMP-08). They must not depend on any SuttaCentral scheme (D-076).
- **Multiple reference schemes per text version** (OQ-09).
- **Range sections** occur (Pali "pe" abbreviations, grouped sections).

### 3.7 Cross-language and cross-version alignment
- **Kinds and origins** (DOMAIN_GLOSSARY: source-provided, reference-based, algorithmic, manual):
  - verse-level, reference-based (Gospels, eBible translations);
  - token-level within a verse, algorithmic, with a reading layer;
  - **section-level, manual** (MN 10 ↔ MA 98);
  - saying-level (Thomas, Coptic ↔ English).
- **Allowed shapes:** one-to-many, partial, and **"no corresponding section"** records.
- **Order is not monotonic:** breathing comes first in MN 10 and later in MA 98.

### 3.8 Parallel but non-identical works
- **Relation type:** full or partial (from scholarship), mention, retelling.
- **Evidence:** each relation carries **several evidence records**, for example:
  - the Taishō editors' note ("～M. 10.");
  - a catalogue cluster (Bingenheimer; untyped);
  - a scholarly table (Anālayo & Bucknell: full);
  - a study (Anālayo 2011).
- **Direction:** none implied; neither text is derived from the other (D-071).
- **AI-suggested relations** stay a separate kind (CAI; D-072).

### 3.9 Textual variants
- **Edition-apparatus variants:** lemma, readings and sigla (Taishō notes, SBLGNT apparatus, BJT footnotes, VRI notes).
- **Witness-level variant units:** the reading of each witness per locus and per layer.
- **Coverage is a property of each variant source.** An absent note is not agreement (D-072).

### 3.10 Historical dating evidence
- Several hypotheses per subject (work, witness, translation, edition), each with: event type (C/H/W/T/E), range, basis, source and status (V / RS / VA) (LIB-10, TL-04, TL-05).
- **Translator attributions can be disputed** (Ekottarika-āgama).

### 3.11 Licences and usage restrictions per dataset and edition
- **Recorded per text version and per acquired dataset version, never inherited automatically from the work:**
  - licence identifier;
  - verbatim licence text and URL;
  - attribution string;
  - conditions (NC / SA / ND / keep statement / no substantive change / verbatim only);
  - **seven uses separately**: storage, display, redistribution, text search, embeddings, RAG/LLM analysis, training (LIB-13, SEC-04, D-074);
  - commercial status;
  - acquisition restrictions (robots.txt, contact required);
  - **owner-decision status** (pending, approved, refused).
- **Excluded sources (D-076)** are recorded so that they can be rejected.
- **Pending permissions block ingestion of restricted datasets** (Prompt 02E §8).

### 3.12 AI results and their provenance
- AI pipelines (embeddings, explanations) **may only read text versions whose AI permission is granted** (a gate based on §3.11).
- AI results record source passages, text versions, licence conditions that affect output (attribution; ShareAlike on public outputs), model and prompt version, and date (CAI requirements).
- AI results never become attestation evidence (D-072).

### 3.13 Future attestation timelines
Witness dating hypotheses, attestation records (status, evidence pointer, reading layer) and edition and translation events are needed. HISTORICAL_CHRONOLOGY §4 shows how. The MVP only needs to **store** them consistently.

## 4. Implications for PostgreSQL (not a design)

- **Authoritative text is stored unchanged.** Normalized and segmented forms are derived and stored separately (source-integrity rule).
- **Scripts and collation:** Greek, Coptic, Roman Pali with diacritics, Sinhala, Han characters (including CBETA-declared characters). Full-text search configurations do not exist for Pali, Coptic or Classical Chinese. Trigram and character n-gram search (`pg_trgm`) and derived normalized columns are the realistic path (OQ-20, OQ-26).
- **pgvector:** embeddings only for AI-eligible text versions, with the licence conditions linked.
- **Licence and permission data must be queryable** (filter by permission, by commercial status, by pending decision) for license-aware exposure (SEC-04).
- **Raw files:** large source files (CBETA T26 XML 6.9 MB; GRETIL HTML 1–2 MB; NTVMR TEI responses) are kept as preserved files with checksums (IMP-04, D-034).
- **Historical dates need a custom representation** (R-07; BCE/CE, ranges, qualifiers).

## 5. Implications for future .NET importers (not a design)

- **One adapter per source family** (IMP-01): NTVMR TEI, CNTR MES, SBLGNT TXT, RP CSV, eBible USFX, Coptic SCRIPTORIUM TEI, VRI TEI.2, GRETIL HTML, CBETA API/TEI, catalogue XML.
- **A rights gate before ingestion** (IMP-03). Restricted datasets stay blocked until the owner's permission status is "approved".
- **Raw preservation** and SHA-256 (IMP-04). **Pinned versions:** commit SHAs, API data releases, `Last-Modified`, eBible PGP signatures (IMP-06).
- **Encodings:** UTF-8 with and without BOM, UTF-16 (VRI). Streaming XML parsing for large files.
- **Acquisition etiquette:** CBETA `Referer`; NTVMR robots.txt and INTF contact; throttling; no scraping of interactive-only sites; D-076 blocklist.
- **Versioned segmentation methods** (IMP-08), and an import report listing warnings such as "no data" placeholders, supplied text and unparsed notes (IMP-05).

## 6. Legal and acquisition issues against architectural blockers

| Type | Items | Blocks M03? |
|---|---|---|
| **Legal / permission** | PTS clarification; SLTP rights; VRI and CBETA AI processing; INTF contact; NTVMR metadata licence; commercial outlook | **No.** They block **ingestion** of the affected datasets (M08), not domain modelling |
| **Acquisition / technical** | Derived segmentation for Pali and Chinese; manual section alignment; HTML/PDF translations | **No.** M03 must model them (§3.6, §3.7) |
| **Architectural** | None found that blocks M03. M03 resolves OQ-07, OQ-09, OQ-10, OQ-12, OQ-35 (modelling) and OQ-36 (rules) | — |
