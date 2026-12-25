# Open questions

What is not decided. A recommended default is a proposal, not a decision. A delegated default is in force only within its scope until the owner confirms it ([DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions)). Only the owner closes a question: the answer goes into an [ADR](adr/README.md), the spec of the feature or, for rights, into [DECISIONS](DECISIONS.md), and the question moves to §3.

The order of features and the decisions that block them are in the [queue](../specs/queue.md#open-owner-decisions).

<a id="1-how-to-use-this-document"></a><a id="2-summary"></a>

## 1. Summary

| Id | Question | Needed by |
|---|---|---|
| [OQ-05](#oq-05--background-job-mechanism) | Background job mechanism | feature 0004 |
| [OQ-07](#oq-07--work-granularity-and-collections) | Work granularity and collections | the owner's sign-off of the M03 recommendations |
| [OQ-08](#oq-08--canon-and-community-modeling-scope) | Canon and community modeling scope | the owner's sign-off of the M03 recommendations |
| [OQ-09](#oq-09--reference-schemes-stable-identifiers-versification) | Reference schemes, stable identifiers, versification | the owner's sign-off of the M03 recommendations |
| [OQ-10](#oq-10--historical-date-representation) | Historical date representation | the owner's sign-off of the M03 recommendations |
| [OQ-11](#oq-11--character-count-definition) | Character count definition | the owner's sign-off of the M03 recommendations |
| [OQ-12](#oq-12--text-alignment-strategy) | Text alignment strategy | the owner's sign-off of the M03 recommendations |
| [OQ-16](#oq-16--localized-bibliographic-metadata) | Localized bibliographic metadata | the owner's sign-off of the M03 recommendations |
| [OQ-17](#oq-17--translation-fallback-details) | Translation fallback details | the owner's sign-off of the M03 recommendations |
| [OQ-19](#oq-19--persistence-and-sync-of-preferences) | Persistence and sync of preferences | the owner's confirmation; account sync with M16 |
| [OQ-21](#oq-21--original-language-script-handling-in-the-ui) | Original-language script handling in the UI | the owner's confirmation of the M05 defaults |
| [OQ-22](#oq-22--fonts-and-font-licensing) | Fonts and font licensing | the owner's confirmation of the M05 defaults |
| [OQ-23](#oq-23--tradition-symbols-and-presentation-order) | Tradition symbols and presentation order | the owner's confirmation of the M05 defaults |
| [OQ-25](#oq-25--reader-pagination-unit-and-url-scheme) | Reader pagination unit and URL scheme | the owner's sign-off of the M03 recommendations |
| [OQ-28](#oq-28--hardware-profile-and-ai-model-selection) | Hardware profile and AI model selection | features 0003 and 0006 (model choice) |
| [OQ-29](#oq-29--local-inference-runtime) | Local inference runtime | features 0003 and 0004 |
| [OQ-30](#oq-30--relationship-taxonomy-and-review-workflow) | Relationship taxonomy and review workflow | feature 0006 |
| [OQ-31](#oq-31--ai-output-and-response-language) | AI output and response language | feature 0007 |
| [OQ-34](#oq-34--project-code-license-and-public-availability) | Project code license and public availability | any public release |
| [OQ-35](#oq-35--parallel-discourses-and-textual-traditions) | Parallel discourses and textual traditions | the owner's sign-off of the M03 recommendations |
| [OQ-36](#oq-36--attestation-data-sources-and-status-rules) | Attestation data sources and status rules | the owner's sign-off of the M03 recommendations |
| [OQ-38](#oq-38--phase-1-completion-criteria) | Phase 1 completion criteria | Phase 1 completion, after the MVP |
| [OQ-40](#oq-40--pali-text-society-edition-on-gretil) | Pali Text Society edition on GRETIL | import of the affected dataset (PTS) |
| [OQ-41](#oq-41--sri-lanka-tripitaka-project-bjt-text) | Sri Lanka Tripitaka Project (BJT) text | import of the affected dataset (BJT) |
| [OQ-42](#oq-42--ai-processing-of-non-commercial-sources-vri-cbeta-bingenheimer-ṭhānissaro-barkovskyi) | AI processing of non-commercial sources (VRI, CBETA, Bingenheimer, Ṭhānissaro, … | AI processing of Buddhist sources |
| [OQ-43](#oq-43--intf-contact-for-ntvmr-retrieval) | INTF contact for NTVMR retrieval | import of the affected dataset (NTVMR) |
| [OQ-44](#oq-44--commercial-outlook) | Commercial outlook | a change of the business model or public deployment |
| [OQ-49](#oq-49--host-storage-locations-for-source-files-and-backups) | Host storage locations for source files and backups | the next release or backup change |
| [OQ-50](#oq-50--migration-execution-in-local-development-database-roles) | Migration execution in local development; database roles | the next release; database roles with N5 of feature 0003 |
| [OQ-55](#oq-55--storage-and-hosting-of-future-local-ai-processing) | Storage and hosting of future local AI processing | features 0003 and 0004 |
| [OQ-56](#oq-56--publication-of-prepared-analysis-results-to-the-public-database) | Publication of prepared analysis results to the public database | feature 0003 for similar passages, public deployment for the rest |
| [OQ-57](#oq-57--query-time-ai-features-in-a-public-deployment) | Query-time AI features in a public deployment | planning of semantic search or the assistant (M13, M14) |
| [OQ-58](#oq-58--which-use-authorizes-the-m11-nli-results) | Which use authorizes the M11 NLI results | feature 0003 |
| [OQ-59](#oq-59--recording-d-121-on-the-main-database) | Recording D-121 on the main database | feature 0003 |
| [OQ-60](#oq-60--pgvector-in-the-unified-database) | pgvector in the unified database | feature 0004 (executor design) |
| [OQ-61](#oq-61--a-read-only-role-for-the-analysis-reader) | A read-only role for the analysis reader | feature 0003 |
| [OQ-62](#oq-62--retiring-the-separate-m11-store) | Retiring the separate M11 store | feature 0003 |

**State not clear.** These six were due, their milestone was accepted, and no text says whether they are answered. They stay open.

| Id | Question | What is not clear | Needed by |
|---|---|---|---|
| [OQ-18](#oq-18--options-for-the-preferred-content-language) | Options for the preferred content language | due by M09, which was accepted (D-115); no text says whether it is answered | no feature in the queue; the next change of the language preference |
| [OQ-20](#oq-20--ancient-language-processing) | Ancient language processing | due by M10, which was accepted (D-119); no text says whether it is answered | no feature in the queue; the first analysis of an ancient text |
| [OQ-24](#oq-24--ui-prototype-scope-and-demonstration-data) | UI prototype scope and demonstration data | the prototype it asks about is finished; still listed as awaiting confirmation | no feature; the owner's confirmation of the M05 defaults |
| [OQ-26](#oq-26--search-implementation-details) | Search implementation details | due by M10, which was accepted (D-119); no text says whether it is answered | no feature in the queue; the next change of search |
| [OQ-27](#oq-27--multilingual-search-behavior) | Multilingual search behavior | the lexical part was due by M10, the semantic part by M11; neither is recorded as answered | no feature in the queue; semantic search is planned with M13 |
| [OQ-39](#oq-39--review-of-provisional-ukru-textual-criticism-terminology) | Review of provisional uk/ru textual-criticism terminology | due before M09 sign-off; D-115 accepted the wording, every term is still provisional | 0003 and 0007, the next features with new UI wording |

The dates under "Decide by" in §2 are the old plan by milestones (D-145).

## 2. Questions

The wording is unchanged.

### Platform and architecture

#### OQ-05 · Background job mechanism
- **Why it matters:** imports, embeddings and analysis need durability, retries and recovery (D-032) without new infrastructure (D-035).
- **Alternatives:**
  - a project-owned PostgreSQL job table with `BackgroundService` workers;
  - Hangfire with PostgreSQL storage;
  - Quartz.NET with a persistent store;
  - a separate worker host from the same codebase.
- **Recommended default:** a **project-owned job table** claimed with `FOR UPDATE SKIP LOCKED`, leases or heartbeats for crash recovery, and hosted workers in the API process (R-05). Consider a separate worker host only if load demands it, with a decision record.
- **Note (D-100, 2026-10-25):** embedding and analysis work runs later as local AI processing on the owner's computer. Its job state may live in that processing's own storage (OQ-55). This question still covers the application's own background work, starting with the M08 imports.
- **Decide by:** M04. Needed by M08.

### Domain and data

#### OQ-07 · Work granularity and collections
- **Why it matters:** decides what a "work" is in lists, timelines, counts and links. Is the Bible a work? Are the Majjhima Nikāya's suttas works?
- **Alternatives:**
  - (a) a work is the independently cited literary unit (book, sutta, tractate), grouped by nested collections;
  - (b) a work is the large corpus (Bible, Nikāya), with deep internal hierarchies;
  - (c) a mixture, decided case by case.
- **Recommended default:** **(a)** with nested collections and canons for grouping. Test it against Psalms, the Dhammapada, Majjhima Nikāya suttas and Mishnah tractates.
- **M03 recommendation (Prompt 03A, R-23):** (a). Ancient versions that scholarship treats as independent texts (MA 98) are works of their own; their translation events are dated on the work or collection ([DOMAIN_MODEL §6.1](history/architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-08 · Canon and community modeling scope
- **Why it matters:** canonical status is relative (D-025), but modeling every historical canon is unbounded work.
- **Alternatives:** model all major canons from the start; model only the canons the initial corpus needs; record canonical status as free text.
- **Recommended default:** a full **tradition → branch/community → canon** model, populated only for the canons the initial corpus needs. In Phase 1 these are the Christian New Testament canon or canons needed to classify canonical and non-canonical Gospels, the Pali Tipiṭaka, and the Chinese Buddhist canon for the Āgamas and Mahāyāna sūtras. The Tanakh and the Christian Old Testament canons follow in Phase 2 (D-061). Expand as the corpus grows.
- **M03 recommendation (Prompt 03A, R-23):** as above: `Tradition` → `Community` → `Canon` with `CanonEntry` statuses ([DOMAIN_MODEL §5.3](history/architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-09 · Reference schemes, stable identifiers, versification
- **Why it matters:** deep links, search by reference, alignment and AI evidence all depend on it (LIB-07, LIB-08).
- **Alternatives:** use schemes and identifiers from source repositories directly; define a project-owned scheme per work with mappings; a hybrid.
- **Recommended default:** a **project-owned scheme per work**, reusing established conventions where their licenses allow. Examples: OSIS-style book codes, sutta identifiers in common scholarly use, and canon numbering for Chinese texts, all to verify in M02. Stable segment ID = version key + structural path. Versification mapping tables between schemes. Witness transcriptions also keep **physical locators** (folio or page, column, line), mapped to the work's scheme (IMP-11).
- **M03 recommendation (Prompt 03A, R-27):** project-owned keys `{versionKey}:{segmentKey}` and work loci `{work}:{scheme}:{path}`; source locators kept verbatim; derived segmentation for Pali (VRI paragraph → sentence) and Chinese (Taishō line anchor, CBETA punctuation) with method versions and key crosswalks; physical locators as milestones inside content ([DOMAIN_MODEL §6.11](history/architecture/DOMAIN_MODEL.md), [TEXT_STORAGE_STRATEGY §4–§5](history/architecture/TEXT_STORAGE_STRATEGY.md)).
- **Decide by:** M03 sign-off.

#### OQ-10 · Historical date representation
- **Why it matters:** BCE dates, ranges, precision and disputed hypotheses (LIB-10, TL-*). `DateTime` cannot represent BCE years.
- **Alternatives:**
  - astronomical year integers plus precision, qualifiers and range;
  - EDTF strings (ISO 8601-2) stored and parsed;
  - separate year and era fields.
- **Recommended default:** **astronomical year integers** (1 BCE = 0) for earliest and latest bounds, plus precision (year, decade, century, millennium), qualifiers (circa, before, after) and the display text derived from them. Consider EDTF for import and export (R-07).
- **M03 recommendation (Prompt 03A, R-30):** R-07 plus the verbatim source expression, `DateClaim` (event type, claim type, basis, status, verification level), and a display rule that keeps RS-level claims hidden until confirmed ([DOMAIN_MODEL §6.10](history/architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-11 · Character count definition
- **Why it matters:** counts must be comparable and honest across scripts and versions (LIB-14).
- **Alternatives:** UTF-16 code units (.NET `string.Length`); Unicode code points; extended grapheme clusters; letters only (no spaces or punctuation).
- **Recommended default:** **extended grapheme clusters** of the authentic leaf-segment text, including spaces and punctuation, excluding markup, notes and reference labels. Counted per text version and shown with its version (R-08).
- **M03 note (Prompt 03A):** counts are stored per revision and per projection. Which projection is shown for multi-layer transcriptions is OQ-47.
- **Decide by:** M03 sign-off.

#### OQ-12 · Text alignment strategy
- **Why it matters:** *Original text*, *Translations* and future parallel reading all need alignment (RDR-08, RDR-09, RDR-19).
- **Alternatives:** reference-based alignment (shared scheme plus versification mapping); source-provided alignment datasets; algorithmic (embedding or statistical) alignment; manual curation.
- **Recommended default:** **reference-based first** (IMP-10, M08), then source-provided datasets where licensed. Algorithmic alignment comes later (M16), always labeled by origin.
- **M03 recommendation (Prompt 03A, R-27):** reference-based alignment is **computed** from shared loci (not stored); manual, source-provided and algorithmic alignments are stored sets with n:m, partial, *no counterpart*, non-monotonic links, certainty and citations ([DOMAIN_MODEL §6.9](history/architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off (model), M08 (first implementation).

### Sources and content

#### OQ-16 · Localized bibliographic metadata
- **Why it matters:** titles, descriptions and names in en, uk and ru (L10N-09) must come from somewhere legitimate and be labeled honestly.
- **Alternatives:**
  - source-provided localized titles;
  - established conventional titles with a reference (for example traditional book names in Ukrainian and Russian Bible translations);
  - owner-written editorial translations;
  - machine translation, labeled as such.
- **Recommended default:**
  - Titles from established usage or sources.
  - Descriptions as editorial translations reviewed by the owner.
  - **No unlabeled machine translation.** Machine translation is allowed only if the owner approves it, and only with a *machine-translated* marker.
  - Fallback order: UI language → English → original or any available language, with a language marker.
- **Decide by:** M03 (model), M07 (data).

#### OQ-17 · Translation fallback details
- **Why it matters:** the order is approved (D-039), but tie-breakers and edge cases decide what users actually see.
- **Open details:**
  - tie-breakers within a language;
  - whether an original-language edition counts in step 2 (A-05);
  - language matching rules;
  - what happens to an open work when the UI language changes while the content language follows the UI.
- **Recommended default:** the algorithm in [UI_UX_GUIDELINES §20](UI_UX_GUIDELINES.md):
  - tie-breakers: curated default, then completeness, then key order;
  - BCP 47 primary-subtag matching, never equating distinct languages;
  - an open work keeps its version, and a notice offers to switch.
- **Decide by:** M03 (model), M09 (behavior).

### Localization and UX

#### OQ-18 · Options for the preferred content language
- **Why it matters:** the preferred language may be a language that is not a UI language, such as Ancient Greek (A-04).
- **Alternatives:** only en/uk/ru; en/uk/ru plus every language present in the corpus; any BCP 47 language.
- **Recommended default:** *Same as interface language*, then the UI languages, then every language that has at least one publishable text version, with localized display names.
- **Decide by:** M05 (presentation), M09 (behavior).

#### OQ-19 · Persistence and sync of preferences
- **Status:** open. D-042 approves local preservation before authentication and permits browser local storage. The mechanism is decided in M04 (recommended: R-17).
- **Why it matters:** UI language, content language, theme and reader settings must survive refreshes and sessions (L10N-05, CLP-11, UX-03). Later they sync with accounts (D-042).
- **Alternatives:** local storage; cookies (needed for culture with server-side rendering); account storage (P2).
- **Recommended default:**
  - **Local storage** with the keys listed in UI_UX_GUIDELINES §18, read before app start in WebAssembly.
  - P2 sync is opt-in. On conflict, the most recent explicit change wins.
  - Every storage access tolerates storage being unavailable.
- **Decide by:** M04 (P1 mechanism), M14 (sync).
- **As built (note of 2026-11-09):** the M05 frontend keeps the UI language, theme, preferred content language and reading text size in browser `localStorage` (`wwwroot/js/preferences.js`, keys `rt.ui-culture`, `rt.theme`, `rt.content-language` and `rt.reader.font-size`). Every access tolerates storage being unavailable. This records the implementation, which follows the recommended default. **The question stays open:** no decision entry records the mechanism.

#### OQ-20 · Ancient language processing
- **Why it matters:** search, comparison and translation analysis (D-064) for the Phase 1 originals need normalization, tokenization and lemmas that PostgreSQL does not provide (TECHNICAL_CONSTRAINTS §7.3). Phase 1 originals: Koine Greek, Coptic, Pali, Classical Chinese, Sanskrit, Gāndhārī. Phase 2: Biblical Hebrew, Aramaic.
- **Alternatives:**
  - normalization rules only (diacritics, points, final forms);
  - plus lemma search from licensed morphological datasets;
  - plus external NLP tools run at import time.
- **Recommended default:** derived normalization per script from P1 (M10). Lemma-based search only where licensed morphological data exists (identified in M02). Character n-grams or trigrams for Classical Chinese. **LLMs never generate lemmas or morphology** (CAI-16).
- **Decide by:** M02 (data availability), M10 (implementation).
- **M02 outcome (2026-10-23): data availability recorded.**
  - Coptic SCRIPTORIUM: lemma and part of speech per word (CC BY).
  - Digital Pāḷi Dictionary (CC BY-NC-SA).
  - STEPBible TAGNT (CC BY, no redistribution of raw files).
  - Nestle 1904 morphology (CC0).
  - No openly licensed Classical Chinese lemmatization was evaluated.
  - See [research/SOURCE_CATALOG.md](research/SOURCE_CATALOG.md). The implementation choice remains for M10.

#### OQ-21 · Original-language script handling in the UI
- **Why it matters:** the Phase 1 scripts need specific handling: Greek, Coptic, Han, Devanagari and possibly Kharoṣṭhī (RTL). So do lacuna and uncertainty markings in transcriptions, combining marks, passage number placement, optional diacritic display toggles and transliteration display. Hebrew RTL follows in Phase 2.
- **Recommended default:** show text exactly as stored. Mark transcriptions as in UI_UX_GUIDELINES §12.9, and handle RTL as in §21. Diacritic toggles and transliteration are postponed (Future); when built, they are computed for display only.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-22 · Fonts and font licensing
- **Why it matters:** readability, script coverage and legal redistribution (D-037).
- **Alternatives:**
  - the candidates in UI_UX_GUIDELINES §4: Inter or IBM Plex Sans; Literata or Noto Serif; Gentium Plus; Noto Sans Coptic; Noto Serif TC; Noto Serif Devanagari; Noto Sans Kharoshthi; and for Phase 2, Ezra SIL or Noto Serif Hebrew;
  - system font stacks only;
  - a hosted font CDN.
- **Recommended default:** **self-hosted OFL fonts** from that candidate list, with the license files committed. Choose by testing real passages in M05 (R-10).
- **M05 status (2026-10-30, run 20261027-001 task 015, accepted; cross-browser and cross-platform verification still open):** two candidates are applied, each for one script only, as delegated UI choices (UX-04). For Coptic: Noto Sans Coptic 2.004, self-hosted with its `OFL.txt`. It was tested on the Coptic demonstration in Chrome on Windows 11 ([font register](fonts/README.md)). This is not an owner decision, and the files are not committed. The question stays open for the UI and reading fonts and the other scripts. For Classical Chinese (task 019, accepted with explicit size and platform limits): Noto Serif CJK TC 2.003 Regular, the official full-coverage Taiwan build of the guideline's Noto Serif TC, self-hosted with its licence file ([font register](fonts/README.md#noto-serif-cjk-tc-2003-regular)). The Noto Serif TC subset build lacks a character the specimen shows (爲). The file is 24.5 MB and loads only for `lang="lzh…"` text. It was tested on the Classical Chinese demonstration in Chrome on Windows 11 only. For pointed Hebrew (task 023, accepted with the stated platform and coverage limits): Noto Serif Hebrew 2.004 Regular, one of the guideline's two candidates, self-hosted with its licence file ([font register](fonts/README.md#noto-serif-hebrew-2004-regular)). It is 77.5 KB, applies only to the Hebrew demonstration's specimen, and was tested in Chrome on Windows 11 only.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-23 · Tradition symbols and presentation order
- **Why it matters:** cards need "an appropriate symbol or icon" (UX-06), but the platform must stay neutral and avoid heavy religious iconography (INT-01). Order can also suggest a ranking.
- **Alternatives:**
  - symbols: widely recognized symbols drawn in one consistent monochrome line style. Phase 1 needs only two: a cross and a Dharma wheel. A Star of David or menorah, and a Hindu symbol, come in Phase 2. Other options: building-type icons from the Material icon set (availability in MudBlazor to verify), or abstract monograms;
  - order: alphabetical by localized name, which gives Buddhism, Christianity in en, uk and ru; or the order of the owner's scope decision (Christianity, Buddhism).
- **Recommended default:** **simple, generic, widely recognized symbols** in one monochrome style with identical size and weight. Avoid denomination-specific variants (for example a particular cross form) unless the owner chooses one deliberately. Order alphabetically by localized name.
- **Decide by:** M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-24 · UI prototype scope and demonstration data
- **Constraints from Prompt 01A:**
  - The prototype is a functional UI implementation, so language switching and localized UI elements are mandatory in it (D-055).
  - Editorial drafts may appear, visibly marked as drafts (D-051).
- **Why it matters:** the prototype must validate layout, themes and three languages without fabricating religious content (INT-03).
- **Recommended default:**
  - Scope as in UI_UX_GUIDELINES §22.
  - Demonstration metadata uses **neutral placeholders**, visibly marked (for example "Demonstration work A").
  - Script-rendering checks use only **short authentic excerpts with recorded provenance** from public-domain sources, or none at all.
  - A visible *Demonstration data* banner.
  - No invented dates, attributions or quotations.
- **Decide by:** before M05.
- **Register (2026-11-06):** the default delegated for M05 is listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), with its records. It is not an owner decision, and this question is not marked resolved.

#### OQ-25 · Reader pagination unit and URL scheme
- **Why it matters:** server-side pagination (RDR-02), deep links (RDR-05), default selection and reload-safe culture switching all depend on it.
- **Alternatives:** paging by structural division (chapter, vagga); a fixed number of segments per page; cursor-based infinite scrolling.
- **Recommended default:**
  - One page per **structural division**, with sub-pages for very long divisions.
  - Culture-neutral URLs that contain the work key, version key, division and selected reference (R-12).
  - A selection change replaces the history entry; a page change pushes one.
- **Decide by:** M03 (model), M04 (routing).

### Search

#### OQ-26 · Search implementation details
- **Why it matters:** relevance, performance and honest behavior for every language (SRCH-*).
- **Open details:**
  - FTS configuration per language (Ukrainian dictionary options);
  - index strategy;
  - ranking formula and preferred-language boost;
  - trigram thresholds;
  - cost of snippet highlighting;
  - reference parser design (localized book names and abbreviations).
- **Recommended default:**
  - Per-language generated `tsvector` columns with GIN indexes.
  - A trigram GIN index on normalized text.
  - Relevance ranking with an additive boost for the preferred language.
  - Reference parsing per scheme in the application layer, with localized name tables taken from sources.
- **Decide by:** M10.

#### OQ-27 · Multilingual search behavior
- **Why it matters:** results must favor the preferred language without hiding others (D-015, SRCH-07–SRCH-09).
- **Recommended default:**
  - Default scope: all languages, preferred language boosted.
  - The language filter is always visible.
  - Cross-language retrieval only through an explicitly labeled semantic mode (M11+).
  - **Queries are never translated silently.**
  - Transliteration-insensitive matching is a later option.
- **Decide by:** M10 (lexical), M11 (semantic).

### AI

#### OQ-28 · Hardware profile and AI model selection
- **Why it matters:** local AI must run acceptably on the owner's hardware (D-018).
- **Observed (2026-10-22):** RTX 5070 Laptop GPU with 8 GB VRAM, Core i7-14650HX, about 32 GB RAM, Windows 11.
- **Alternatives:**
  - Embeddings: multilingual models such as the BGE-M3 or multilingual-E5 families (candidates, unverified for ancient languages).
  - Generation: quantized instruct models of about 7–9B parameters from open-weight families (for example Qwen, Llama, Gemma, Mistral), sized to fit 8 GB VRAM.
- **Recommended default:**
  - Choose by a **documented evaluation** on corpus samples: retrieval quality, including originals; faithfulness of explanations; uk/ru output quality.
  - Record the results in docs (CAI-17).
  - Confirm whether production use will run on this machine.
- **Partly answered (D-099, D-100, 2026-10-25):** AI preparation and analysis run on the owner's local computer as background or batch work. The public deployment needs no GPU. The model evaluation stays in M11 and M12.
- **Decide by:** M04 (hardware assumptions), M11 (embeddings), M12 (generation).

#### OQ-29 · Local inference runtime
- **Why it matters:** deployment in Compose, GPU access from Docker on Windows (WSL 2), and the API surface behind the AI ports (D-030).
- **Alternatives:**
  - Ollama;
  - llama.cpp server;
  - Hugging Face Text Embeddings Inference (embeddings only);
  - ONNX Runtime in-process (embeddings);
  - vLLM (heavier, Linux and GPU oriented).
- **Recommended default:** one containerized runtime serving embeddings and generation over HTTP, if the quality of both is acceptable. Ollama or the llama.cpp server are the simplest candidates. Keep in-process ONNX as the fallback for embeddings. Adapters may use `Microsoft.Extensions.AI` abstractions; application ports remain project-owned.
- **Topology (D-099, D-100, 2026-10-25):** the runtime belongs to local AI processing on the owner's computer. It is never part of the initial public deployment. How local processing is hosted is OQ-55.
- **Decide by:** M04 (topology), M11 (selection).

#### OQ-30 · Relationship taxonomy and review workflow
- **Why it matters:** relationship types and their meaning drive what users believe (CAI-08, CAI-13). Owner review adds trust.
- **Recommended default:**
  - Start from the provisional taxonomy in [DOMAIN_GLOSSARY §3.8](history/DOMAIN_GLOSSARY.md), with written definitions and examples.
  - Coarse confidence levels.
  - A review status: *unreviewed* by default, *owner-reviewed*, or *rejected* (hidden but retained).
- **Decide by:** M03 (model), M12 (final taxonomy).

#### OQ-31 · AI output and response language
- **Status: Resolved in principle → D-049** (Prompt 01A). Explanations do **not** have to be generated in en, uk and ru in every analysis job. Structured results, evidence references, explanations and their localized versions are kept apart where practical. On-demand localization with persistent caching should be considered (R-18). Pre-generation is an optional optimization. **Still open:** the concrete mechanism (M12) and the assistant's answer language (M17). Alternative (a) below is no longer the recommended default.
- **Why it matters:**
  - **Phase 1:** AI explanations are persisted (D-031), but users read in three UI languages.
  - **Phase 3:** the answer language must be the UI language by default, unless the user explicitly requests another (RA-06).
- **Alternatives for Phase 1 explanations:**
  - (a) generate them in en, uk and ru during the analysis job;
  - (b) generate in English only and show a language marker;
  - (c) generate on demand per language and cache the result. This triggers inference on page views, which conflicts with CAI-10 unless it runs as a queued job.
- **Recommended default:**
  - **(a)** while the corpus is small. Each stored explanation carries its language tag, and missing languages fall back with a marker. Check uk/ru quality during the evaluation (OQ-28).
  - For the assistant: the UI language by default, plus a one-click *answer in ⟨question language⟩* option when the question's language differs.
- **Reconciliation needed (D-099, D-101, 2026-10-25):** the initial public deployment has no AI runtime, so it cannot localize explanations on demand. Alternative (c) and R-18 assume a runtime next to the serving application. **Candidate, not an approved decision:** pre-generate the explanations during local processing (alternative (a)) and publish them with the prepared results (OQ-56); a missing language falls back with a marker. The answer language of the assistant (M17) also depends on OQ-57.
- **Decide by:** M12 (explanations), M17 (assistant).

### Process and repository

#### OQ-34 · Project code license and public availability
- **Why it matters:** this governs whether and how the code can be shared. It is independent of the content licenses, which are recorded per source.
- **Alternatives:** private (no license); a permissive license (MIT, Apache-2.0); a copyleft license (GPL-3.0, AGPL-3.0).
- **Recommended default:** keep the code private until a public release is considered, then decide. Content licensing always follows each source.
- **Decide by:** before any public release.

### Textual history and translation analysis (added in Prompt 02A)

#### OQ-35 · Parallel discourses and textual traditions
- **Status: Resolved in principle → D-071.** Distinct textual witnesses and textual traditions are preserved and linked by **evidence-supported** parallel relationships. It is **not** decided in advance that corresponding discourses always share one Work identity, or are always separate Works. **Still open:** the physical domain modeling, decided in M03 from the actual source formats. Alternative (c) below is **no longer a default**. The examples (Thomas, Pali/Āgama) are left for M03 to decide case by case.
- **Why it matters:** a Pali sutta and its Chinese Āgama parallels (and Sanskrit or Gāndhārī versions) are versions of a discourse transmitted by different early schools. How they are modeled affects work identity, lists, character counts, timelines and the "same work in several traditions" logic. The same question arises elsewhere: the Coptic and Greek forms of the Gospel of Thomas, and several Chinese translations of one Mahāyāna sūtra.
- **Alternatives:**
  - (a) one work per discourse, with each transmission as a textual tradition;
  - (b) separate works linked by source-attested parallel relations;
  - (c) a hybrid: separate works by default, optionally grouped into a *parallel cluster* that asserts no identity, and one work with several textual traditions only where scholarship treats them as the same text.
- **Recommended default:** **(c)**. It avoids asserting identity where scholarship sees independent transmissions (D-058, D-063). Coptic and Greek Thomas would be one work with two textual traditions. Pali and Āgama discourses would be separate works linked as parallels.
- **M03 recommendation (Prompt 03A, R-24):** separate works linked by an undirected `TextualRelation` whose type comes from its evidence (Taishō note, catalogue cluster, Anālayo & Bucknell, Anālayo 2011 for MN 10 ↔ MA 98); one work with several textual traditions only with a cited scholarly basis (Thomas); catalogue clusters stay evidence, never transitive groups; section correspondences as a manual alignment with *no counterpart* links ([DOMAIN_MODEL §6.8, §9 D](history/architecture/DOMAIN_MODEL.md)).
- **Decide by:** M03 sign-off.

#### OQ-36 · Attestation data sources and status rules
- **Status: Resolved in principle → D-072.**
  - Every status must be supported by verifiable manuscript coverage, transcription data or scholarly evidence.
  - AI-generated hypotheses are never represented as verified manuscript observations.
  - Unknown and incomplete evidence is always represented explicitly.

  **Still open:** which data exists (M02) and the exact precedence rules (M03). Under D-072, a "curated assessment" below is acceptable only when it cites scholarly evidence.
- **Why it matters:** the five attestation statuses (D-063) must be derived honestly, and the possible sources differ: transcriptions with lacuna and coverage markup, critical apparatus datasets, or curated assessments. Telling *physically missing or damaged* apart from *outside manuscript coverage* requires knowing a witness's original extent, which is often unknown.
- **Alternatives:**
  - (a) derive statuses only from transcriptions, alignment and coverage;
  - (b) import them from apparatus datasets;
  - (c) curate them manually;
  - (d) combine the three, with precedence rules and provenance per status.
- **Recommended default:** **(d)**.
  - Apparatus data, or curated assessments that cite scholarly evidence (D-072), are used where available, each with its source.
  - Otherwise statuses are derived from aligned transcriptions.
  - Any uncertainty gives *insufficient evidence*.
  - When a witness's original extent is unknown, passages beyond its surviving text are *outside manuscript coverage*, with the note "original extent unknown". They are never *physically missing* and never *absent*.
- **Decide by:** M02 (which data exists), M03 (rules and model).
- **M02 outcome (2026-10-23):** the data sources are identified.
  - Christianity: NTVMR transcriptions (lacuna, supplied text, correction layers and "no data" semantics); CNTR presence/absence codes; the SBLGNT apparatus.
  - Buddhism: edition apparatus (Taishō notes via CBETA; BJT footnotes; VRI notes).
  - See [research/SOURCE_FORMAT_ANALYSIS.md](research/SOURCE_FORMAT_ANALYSIS.md) and [research/TEXTUAL_VARIANTS_CASE_STUDIES.md](research/TEXTUAL_VARIANTS_CASE_STUDIES.md).
  - The precedence rules remain for M03.
- **M03 recommendation (Prompt 03A, R-25):** default (d), made concrete: per-locus attestation records with evidence items; derivation rules per status (for example *physically missing* needs gap markup or a cited loss of material, not just missing transcription); disagreeing evidence resolves to *insufficient evidence* with a conflict flag unless a cited, reviewed resolution exists; three coverage concepts (transcription coverage, extant coverage, original extent) ([DOMAIN_MODEL §6.5–§6.6](history/architecture/DOMAIN_MODEL.md)). Display of unreviewed rule-derived absence: OQ-46.

### Added before M02 (final clarifications)

#### OQ-38 · Phase 1 completion criteria
- **Why it matters:** the MVP and Phase 1 completion are different (D-070). A minimal authentic corpus is enough for the MVP. Completing Phase 1 needs criteria that fit the realistic availability of the D-059 corpus. A documented research gap never counts as an implemented work.
- **Alternatives:**
  - (a) minimum counts of works per D-059 category;
  - (b) a named list of must-have works and witnesses;
  - (c) capability-based criteria plus corpus thresholds;
  - (d) a combination.
- **Recommended default:** do not decide before M02. Base the criteria on the M02 availability report (per category, with licenses). Keep documented gaps visible as gaps.
- **Decide by:** after M02, before planning any post-MVP Phase 1 work.
- **M02 outcome (2026-10-23):** the availability report per D-059 category is in [research/SOURCE_CATALOG.md](research/SOURCE_CATALOG.md) §4 and [research/LANGUAGE_COVERAGE.md](research/LANGUAGE_COVERAGE.md). The owner can now decide the criteria.

#### OQ-39 · Review of provisional uk/ru textual-criticism terminology
- **Why it matters:** the Ukrainian and Russian terms for textual criticism in UI_UX_GUIDELINES §17 are proposals, for example the words for witness, variant, lacuna and the five attestation statuses. They must stay reviewable and must not be presented as final (D-075).
- **Alternatives:**
  - (a) owner review only;
  - (b) owner review plus a native-speaker specialist in textual criticism;
  - (c) adopt terms from established Ukrainian and Russian scholarly literature, with references.
- **Recommended default:** (b), using (c) where references exist. Record the chosen term and its basis, and keep the provisional marker until the review is recorded (L10N-15).
- **Decide by:** before M09 sign-off. The M05 prototype may show the terms as provisional.
- **Register (2026-11-06):** the terms are kept in [TERMINOLOGY.md](TERMINOLOGY.md), which took over UI_UX §17's term table. A review outcome is recorded there and here.

### Added at the end of M02 (Prompt 02E): licensing and acquisition decisions

These come from [research/LICENSING_ASSESSMENT.md](research/LICENSING_ASSESSMENT.md) §7. They block the **ingestion** of the affected datasets, not M03 domain modelling.

#### OQ-40 · Pali Text Society edition on GRETIL
- **Why it matters:** the PTS MN file states both "licensed under … CC BY-SA 4.0" and "provided … for scholarly purposes only". Neither statement is treated as overriding the other.
- **Alternatives:**
  - (a) ask the PTS (info@palitextsociety.org) which statement governs, and whether storage, display, indexing, embeddings and non-training LLM analysis count as scholarly use;
  - (b) use PTS page numbers as locators only.
- **Recommended default:** (b) now; (a) in parallel. VRI is the primary Pali text meanwhile.
- **Decide by:** before importing any PTS text (M08).

#### OQ-41 · Sri Lanka Tripitaka Project (BJT) text
- **Why it matters:** the distributor's archived statement mixes "non-commercial", "public domain" and an unspecified "GNU license". The rights in the printed edition were not determined.
- **Recommended default:** catalogue only. Consider tipitaka.lk (CC BY-ND 4.0, Sinhala script, verbatim only) if a BJT witness is needed.
- **Decide by:** before importing any BJT text.

#### OQ-42 · AI processing of non-commercial sources (VRI, CBETA, Bingenheimer, Ṭhānissaro, Barkovskyi)
- **Why it matters:** VRI's terms and CBETA's statement are silent on AI.
  - CBETA's CC BY-NC-SA licence covers non-commercial processing under a conservative reading (ShareAlike applies to publicly shared adapted outputs).
  - VRI's one-line terms leave embeddings and LLM analysis **uncertain**.
- **Alternatives:**
  - (a) accept the conservative reading for CBETA, and decide on VRI;
  - (b) ask VRI and CBETA for written confirmation;
  - (c) exclude these texts from AI processing.
- **Recommended default:** (b) for VRI before AI processing. (a) for CBETA, with the ShareAlike handling recorded.
- **Decide by:** before any embeddings or AI analysis of Buddhist texts (M11).

#### OQ-43 · INTF contact for NTVMR retrieval
- **Why it matters:** the NTVMR robots.txt disallows the API path for crawlers and asks bulk data consumers to contact the INTF.
- **Recommended default:** contact the INTF before automated retrieval, and agree the method (API with throttling, or documented exports).
- **Decide by:** before M08 imports.

#### OQ-44 · Commercial outlook
- **Why it matters:** the Christianity MVP sources allow commercial use. **No verified source of Chinese Āgama text does**, and the Pali options are non-commercial, unresolved or verbatim-only.
- **Recommended default:** confirm that non-commercial terms are acceptable for the foreseeable project. Keep commercial suitability recorded per dataset (LICENSING_ASSESSMENT §6).
- **Decide by:** before any change of business model or public deployment (D-054).

### Added in M03 (Prompt 03A): domain, persistence and deployment details

#### OQ-49 · Host storage locations for source files and backups
- **Why it matters:** D-083 requires source archives to stay apart from the PostgreSQL data directory and out of the application image. On Windows, a named volume is fast but less visible from the host; a host directory is easy to inspect and back up but slower through Docker's file sharing.
- **Recommended default:** a host directory outside the repository (for example under `D:\ReligionTexts-data\`) for source files and backups, mounted into the API container; a named volume for PostgreSQL data ([DOCKER_DEPLOYMENT §4](history/architecture/DOCKER_DEPLOYMENT.md)). Paths outside `D:\Development\ReligionTexts` (the repository; earlier `D:\ReligionTexts`) need the owner's approval.
- **Decide by:** M06.

#### OQ-50 · Migration execution in local development; database roles
- **Status: Partly resolved → D-092.** A one-off migration process may use the backend image (no separate project or image), and migrations are never applied during normal API startup. **Still open:** whether the local `docker compose up` runs `migrate` automatically before `api` or migrations stay a separate explicit command, and the database roles.
- **Alternatives (execution):** explicit `docker compose run --rm migrate` before `up`; `migrate` as a dependency of `api` in local Compose (`service_completed_successfully`); manual `dotnet ef database update` for IDE work.
- **Recommended default:** the explicit command, plus manual updates for IDE work, so local practice matches deployment ([DOCKER_DEPLOYMENT §6](history/architecture/DOCKER_DEPLOYMENT.md), R-36).
- **Roles:** an owner role for migrations (DDL) and an application role for the API (DML only).
- **Decide by:** M04; implemented in M06.

### Added with the owner decision on the database and deployment (2026-10-25)

#### OQ-55 · Storage and hosting of future local AI processing
- **Context (D-100):** AI preparation and analysis run on the owner's local computer as background or batch work, and may eventually use their own storage for embeddings, intermediate results, job state and model metadata. Nothing of it is created at the current stage.
- **Open:**
  - the storage technology and structure. PostgreSQL with pgvector stays the preferred vector solution (D-004). Any other store needs its own decision record (D-035, D-081);
  - how local processing is hosted and started, and how many DbContexts it needs. D-085 still forbids a sixth production project without owner approval;
  - where the inference runtime (OQ-29) and its model cache live;
  - how local processing reads the texts it analyses. Only datasets whose usage verdicts allow embeddings or RAG/LLM inference may be processed (D-084, D-094).
- **Constraints already in force:** derived data stays separate from authentic text (D-027, CAI-04); every vector records its configuration (CAI-04); results are labelled and traceable (INT-06).
- **Recommended default:** none yet. Designed in M11.
- **Decide by:** M11.
- *Dated note (2026-12-08, [D-122](DECISIONS.md#d-122), [D-123](DECISIONS.md#d-123); not a resolution):* the storage technology for M11 is decided: one local PostgreSQL analysis database with pgvector (D-122). As built in run 20261208-001, task 001 (an isolated container, PostgreSQL 18.7 with pgvector 0.8.7, database `rt_m11_analysis`, about 161 MB): the analysis units with their segment, revision and language (`analysis_unit`, `input_revision`); the model and encoding configurations (`encoding_config`: model repository and revision, prompt, pooling, precision, dimension, token limit); one vector table per dimension (`embedding_384`, `embedding_1024`, `embedding_1536`), each keyed by segment and configuration; the retrieval method and its parameters (`retrieval_method`); the candidates with rank and score (`candidate`) and the per-source record that a source was retrieved, even with no candidates (`candidate_source`); runs with their timings and memory (`analysis_run`); and a reference to the recorded usage authorization (`usage_authorization_ref`, [D-121](DECISIONS.md#d-121)). An owner role writes; a read-only role (`default_transaction_read_only`, SELECT only) serves DBeaver and the reader API (D-123). The models ran as local batch jobs, outside the five production projects; no sixth project was created. **Still open:** hosting and starting of local processing beyond these scripts, the inference runtime's place (OQ-29), backups and retention of the analysis database, and its schema beyond M11.
- *Dated note (2026-12-24, [D-127](DECISIONS.md#d-127); partly resolved for the M11 results):* the storage of the M11 results is decided: the application database `religiontexts`, schemas `processing`, `embeddings` and `semantics`, vectors as `real[]` (implemented in source, not applied; [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md)). Still open: hosting and starting of local processing (D-135), the inference runtime's place, and whether a database that computes similarity locally gets pgvector (OQ-60).

#### OQ-56 · Publication of prepared analysis results to the public database
- **Context (D-099, D-100):** prepared results are eventually published from local processing to the public Religious Texts database. The protocol, synchronization and format are not designed. The public deployment has no embeddings or vector indexes and needs no connection to the owner's computer.
- **Open:**
  - what is published: for example similar-passage results per scope (CAI-06, RDR-10), classifications and explanations with their localized versions (CAI-08, CAI-18, RDR-11), and their provenance (model, configuration, input revisions, INT-06);
  - how it is transferred, and how published results refer to text-version revisions that exist in both places;
  - superseding and withdrawal of published results (CAI-12);
  - the rights check under the *Public* deployment profile before publication ([PROVENANCE_AND_RIGHTS §9](history/architecture/PROVENANCE_AND_RIGHTS.md#9-future-operation)).
- **Related, also not decided by D-098–D-101:** how imported texts and their metadata reach the public database.
- **Why it matters:** in the public deployment, the *Similar passages* and *AI analysis* sections can only show published results.
- **Recommended default:** none yet.
- **Decide by:** M11 (similar passages) and M12 (analysis results), before a public deployment shows them.
- *Dated note (2026-12-08, [D-123](DECISIONS.md#d-123); not a resolution):* for the local M11 stand the owner chose that the reader API reads the local analysis database directly with its read-only role, so nothing is published or copied. This question stays open for the public deployment.

#### OQ-57 · Query-time AI features in a public deployment
- **Context:** D-099 constrains the **initial** public deployment. Some later features need inference when a user asks: semantic and hybrid query search (SRCH-13, SRCH-14, *Future*, M16) and the AI Research Assistant (RA-01–RA-11, Phase 3, M17). Prepared results cannot answer new free-text questions.
- **Open:** how these features are offered once they are planned. Phases stay unchanged (D-101).
- **Recommended default:** none yet.
- **Decide by:** when M16 and M17 are planned.

### Added with M12.1 (the owner's 14 decisions, 2026-12-24)

#### OQ-58 · Which use authorizes the M11 NLI results
- **Context:** D-121 authorizes embeddings only. Run 20261208-001 task 003 ran the NLI classifiers on that task's instruction and asked the owner to record the permission (`data/verification/20261208-001/task003/report.ru.md`). No NLI authorization exists in any database; `llm_inference` is denied.
- **Open:** a new local, non-commercial `llm_inference` authorization for the four revisions, or a ruling that D-121's embeddings authorization covers local NLI (`NLI_USE=embeddings`).
- **Why it matters:** the transfer's gate G6 stops without it (runbook decision N1); D-131 requires an explicit check per use.
- **Decide by:** before stage 3 of [M12_1_MIGRATION_RUNBOOK](M12_1_MIGRATION_RUNBOOK.md).

#### OQ-59 · Recording D-121 on the main database
- **Context:** the stand records D-121's embeddings authorization; the main database (8080) does not, and its embeddings verdict is denied.
- **Open:** whether and when to apply `rights record ebible-russyn` on main (runbook decision N2).
- **Decide by:** before stage 9 of the runbook (main site).

#### OQ-60 · pgvector in the unified database
- **Context:** D-127 puts vectors in the application database as `real[]`, which needs no extension; the site reads only precomputed results (D-099 unchanged). New similarity computation inside `religiontexts` (a future re-embedding or new model) would need vector search there, which needs pgvector and so a different PostgreSQL image for that database.
- **Open:** whether future local computation runs in the application database (image with pgvector) or in a processing environment that writes results back.
- **Recommended default:** decide with the executor design (D-135); nothing needs it now.

#### OQ-61 · A read-only role for the analysis reader
- **Context:** M11's reader used a read-only role on the separate store; on the unified schemas the API uses its normal connection inside a read-only transaction.
- **Open:** whether to add a dedicated read-only role for the reader (runbook N5). Optional hardening; parity does not depend on it.

#### OQ-62 · Retiring the separate M11 store
- **Context:** the M11 store `rt_m11_analysis` stays running and unchanged; it is the rollback path during the cutover.
- **Open:** when to stop it, and how long to keep its backup (runbook N4). Never before the stand's switch is accepted.

## 3. Answered

The old text of each question, with alternatives and notes, is in the [archived register](history/OPEN_QUESTIONS.md).

| Id | Question | Answer |
|---|---|---|
| <a id="oq-01--exact-net-version"></a>OQ-01 | Exact .NET version | [ADR 0001](adr/0001-modular-monolith-five-projects.md); the move to .NET 11 is feature 0009 |
| <a id="oq-02--blazor-hosting-model"></a>OQ-02 | Blazor hosting model | [ADR 0003](adr/0003-blazor-webassembly-mudblazor.md) |
| <a id="oq-03--api-contract-sharing"></a>OQ-03 | API contract sharing | [ADR 0003](adr/0003-blazor-webassembly-mudblazor.md) |
| <a id="oq-04--data-access-approach"></a>OQ-04 | Data access approach | [D-081](DECISIONS.md#d-081), [D-079](DECISIONS.md#d-079) |
| <a id="oq-06--database-schema-organization"></a>OQ-06 | Database schema organization | [D-089](DECISIONS.md#d-089), [D-127](DECISIONS.md#d-127) |
| <a id="oq-13--initial-corpus-selection"></a>OQ-13 | Initial corpus selection | [D-097](DECISIONS.md#d-097) |
| <a id="oq-14--licensing-policy-and-deployment-mode"></a>OQ-14 | Licensing policy and deployment mode | [D-054](DECISIONS.md#d-054), [D-074](DECISIONS.md#d-074) |
| <a id="oq-15--editorial-content-authorship-and-sourcing"></a>OQ-15 | Editorial content: authorship and sourcing | [D-051](DECISIONS.md#d-051) |
| <a id="oq-32--verification-without-unit-tests"></a>OQ-32 | Verification without unit tests | [D-050](DECISIONS.md#d-050), [D-141](DECISIONS.md#d-141) |
| <a id="oq-33--version-control-and-repository-hygiene"></a>OQ-33 | Version control and repository hygiene | [D-048](DECISIONS.md#d-048) |
| <a id="oq-37--timing-of-word-level-translation-analysis"></a>OQ-37 | Timing of word-level translation analysis | [D-073](DECISIONS.md#d-073) |
| <a id="oq-45--which-use-governs-private-local-reading"></a>OQ-45 | Which use governs private local reading | [D-094](DECISIONS.md#d-094) |
| <a id="oq-46--display-of-rule-derived-absent-where-text-survives-before-review"></a>OQ-46 | Display of rule-derived absent where text survives before review | [D-095](DECISIONS.md#d-095) |
| <a id="oq-47--character-count-for-transcriptions-with-several-reading-layers"></a>OQ-47 | Character count for transcriptions with several reading layers | [D-096](DECISIONS.md#d-096) |
| <a id="oq-48--database-key-types"></a>OQ-48 | Database key types | [ADR 0004](adr/0004-one-postgresql-database.md) |
| <a id="oq-51--backend-solution-granularity"></a>OQ-51 | Backend solution granularity | [D-085](DECISIONS.md#d-085) |
| <a id="oq-52--where-justified-integration-tests-live"></a>OQ-52 | Where justified integration tests live | [ADR 0001](adr/0001-modular-monolith-five-projects.md) |
| <a id="oq-53--may-application-reference-the-provider-independent-ef-core-package"></a>OQ-53 | May Application reference the provider-independent EF Core package? | [ADR 0002](adr/0002-cqrs-own-mediator.md) |
| <a id="oq-54--postgresql-image-and-deployment-files-of-the-application-database"></a>OQ-54 | PostgreSQL image and deployment files of the application database | [ADR 0007](adr/0007-docker-compose-and-deployment.md) |

<a id="4-tensions-found-in-the-brief-and-how-the-documents-resolve-them"></a>

## 4. Tensions of the brief

T-01 to T-27 explain how contradictions of the first brief were resolved. They are no questions and stay in the [archived register, §4](history/OPEN_QUESTIONS.md#4-tensions-found-in-the-brief-and-how-the-documents-resolve-them). Two point to questions that are still open: T-25 (right-to-left text, [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text)) and T-27 (local analysis and a public server without AI: OQ-31, OQ-55 to OQ-57).
