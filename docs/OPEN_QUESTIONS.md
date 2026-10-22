# Open Questions — ReligionTexts

**Status:** v1.1 (reconciled in Prompt 01A) · **Last updated:** 2026-10-22
Related: [DECISIONS](DECISIONS.md) · [ROADMAP](ROADMAP.md) · [REQUIREMENTS §2 Assumptions](REQUIREMENTS.md)

## 1. How to use this document

- Each question lists a **description**, **why it matters**, **alternatives**, a **recommended default** and **when** a decision is needed.
- Recommended defaults are **not decisions**. When the owner decides, record the outcome in [DECISIONS.md](DECISIONS.md) and mark the question *Resolved → D-xxx*.
- **Prompt 01A resolved** OQ-15 (→ D-051), OQ-31 in principle (→ D-049), OQ-32 (→ D-050), OQ-33 (→ D-048), and the deployment part of OQ-14 (→ D-054).
- What blocks M02 and the early architecture work, and the near-term shortlist, are in §2.1–§2.3.

## 2. Summary

| ID | Topic | Decide by |
|---|---|---|
| OQ-01 | Exact .NET version | M04 |
| OQ-02 | Blazor hosting model | M04 |
| OQ-03 | API contract sharing | M04 |
| OQ-04 | Data access approach | M04 |
| OQ-05 | Background job mechanism | M04 |
| OQ-06 | Database schema organization | M03/M04 |
| OQ-07 | Work granularity and collections | M03 |
| OQ-08 | Canon and community modeling scope | M03 |
| OQ-09 | Reference schemes, stable IDs, versification | M03 |
| OQ-10 | Historical date representation | M03 |
| OQ-11 | Character count definition | M03 |
| OQ-12 | Text alignment strategy | M03 (model), M08 |
| OQ-13 | Initial corpus selection | M02 |
| OQ-14 | Licensing policy and deployment mode (deployment part **resolved → D-054**) | M02 (licensing policy), before any public deployment |
| OQ-15 | Editorial content: authorship and sourcing (**resolved → D-051**) | Done |
| OQ-16 | Localized bibliographic metadata | M03/M07 |
| OQ-17 | Translation fallback details | M03/M09 |
| OQ-18 | Options for the preferred content language | M05/M09 |
| OQ-19 | Persistence and sync of preferences | M04 (P1), M14 (P2) |
| OQ-20 | Ancient language processing | M02 (data), M10 |
| OQ-21 | Original-language script handling in the UI | M05 |
| OQ-22 | Fonts and font licensing | M05 |
| OQ-23 | Tradition symbols and presentation order | M05 |
| OQ-24 | UI prototype scope and demonstration data | Before M05 |
| OQ-25 | Reader pagination unit and URL scheme | M03/M04 |
| OQ-26 | Search implementation details | M10 |
| OQ-27 | Multilingual search behavior | M10/M11 |
| OQ-28 | Hardware profile and AI model selection | M04 (hardware), M11/M12 (models) |
| OQ-29 | Local inference runtime | M04 (topology), M11 |
| OQ-30 | Relationship taxonomy and review workflow | M03 (model), M12 |
| OQ-31 | AI output and response language (**resolved in principle → D-049**; mechanism still open) | M12 (mechanism), M17 (assistant) |
| OQ-32 | Verification without unit tests (**resolved → D-050**) | Done |
| OQ-33 | Version control and repository hygiene (**resolved → D-048**) | Done |
| OQ-34 | Project code license and public availability | Before any public release |

### 2.1 What blocks M02 and early architecture work

| Next work | Blocking questions | What the owner needs to provide |
|---|---|---|
| **M02**: source and licensing research | **OQ-14** (licensing acceptance policy) | Which license categories are acceptable for local, private Phase 1 use. For example: public domain, CC0, CC BY, CC BY-SA, CC BY-NC, no-derivatives, "personal use only". Also: may texts that cannot be redistributed still be stored privately? This filters the sources M02 shortlists. |
| M02 (scope) | OQ-13 (corpus priorities), OQ-20 (ancient-language data) | Optional: must-have works or translations, and whether M02 should also inventory lexical and morphological datasets (recommended: yes). Without input, M02 proceeds with the recommended defaults. |
| **M03**: domain model | OQ-07, OQ-08, OQ-09, OQ-10, OQ-11, OQ-12, OQ-16, OQ-17 | Nothing in advance. M03 resolves them and asks for sign-off at the end. |
| **M04/M05**: architecture and prototype | OQ-01, OQ-02, OQ-19, OQ-24 (and OQ-21–OQ-23 for M05) | Approval of the M04 proposals. The hosting model (OQ-02) and preference persistence (OQ-19) shape the M05 prototype. |

Only OQ-14 needs an owner answer **before** M02 can filter sources reliably. M02 can still start, recording every license it finds and applying the decision when it arrives.

### 2.2 Questions not blocking yet, grouped by when they are needed

| Needed by | Questions |
|---|---|
| M04 (architecture) | OQ-03, OQ-04, OQ-05, OQ-06, OQ-25, OQ-28 (target hardware), OQ-29 (topology) |
| M05 (prototype) | OQ-18, OQ-21, OQ-22, OQ-23 |
| M10 (search) | OQ-26, OQ-27 |
| M11–M12 (AI) | OQ-28 (models), OQ-29 (runtime), OQ-30, OQ-31 (localization mechanism) |
| M17 (assistant) | OQ-31 (answer language) |
| Before any public or multi-user deployment | OQ-14 (exposure rules), OQ-34 |

### 2.3 Near-term shortlist (priority order)

1. **OQ-14**: licensing acceptance policy. Needed at the start of M02.
2. **OQ-13**: owner priorities for the initial corpus (M02).
3. **OQ-20**: should M02 also inventory lexical and morphological datasets?
4. **OQ-07**: what counts as a "work" (M03).
5. **OQ-09**: reference schemes and stable identifiers (M03).
6. **OQ-10**: historical date model (M03).
7. **OQ-16**: localized metadata sources and machine-translation policy (M03).
8. **OQ-02**: Blazor hosting model. It determines how the M05 prototype is built (M04).
9. **OQ-19**: preference persistence mechanism, needed by the M05 prototype (M04).
10. **OQ-28**: target hardware for local AI. Is the RTX 5070 laptop the target, given D-054's multi-user future? (M04)

## 3. Questions

### Platform and architecture

#### OQ-01 · Exact .NET version
- **Why it matters:** sets the support lifetime, the available Blazor and ASP.NET Core features, and package compatibility (MudBlazor, Npgsql).
- **Alternatives:**
  - .NET 10 (LTS, released November 2025, three-year support);
  - .NET 11 (expected in November 2026; standard-term support).
- **Recommended default:** **.NET 10 LTS** (R-01). SDK 10.0.302 is already installed. Re-evaluate at the next LTS.
- **Decide by:** M04.

#### OQ-02 · Blazor hosting model
- **Why it matters:** affects how strictly the API boundary holds, first-load time, how culture switching and local-storage preferences work, theme flicker, and hosting in Compose.
- **Alternatives:** standalone Blazor WebAssembly; Blazor Web App with Interactive Server; Blazor Web App with WebAssembly or Auto plus prerendering (see TECHNICAL_CONSTRAINTS §4).
- **Recommended default:** **standalone WebAssembly** (R-02). A culture change reloads the app and the URL keeps the reading context.
- **Decide by:** M04, before the M05 prototype, so the prototype is not throwaway.

#### OQ-03 · API contract sharing
- **Why it matters:** keeps the frontend and backend contracts in sync without leaking domain logic into the frontend.
- **Alternatives:**
  - a shared `Contracts` assembly (DTOs only);
  - a client generated from OpenAPI (for example NSwag or Kiota);
  - hand-written client models.
- **Recommended default:** a shared DTO-only contracts assembly, plus an OpenAPI document as the published contract (R-16).
- **Decide by:** M04.

#### OQ-04 · Data access approach
- **Why it matters:** migrations, productivity and efficient search or vector SQL.
- **Alternatives:** EF Core with Npgsql only; EF Core plus hand-written SQL for search and vectors; Dapper or plain Npgsql only.
- **Recommended default:** **EF Core with Npgsql** for the domain model and migrations. Parameterized hand-written SQL for full-text, trigram and vector queries. Verify the pgvector integration package for EF Core at bootstrap (R-04).
- **Decide by:** M04.

#### OQ-05 · Background job mechanism
- **Why it matters:** imports, embeddings and analysis need durability, retries and recovery (D-032) without new infrastructure (D-035).
- **Alternatives:**
  - a project-owned PostgreSQL job table with `BackgroundService` workers;
  - Hangfire with PostgreSQL storage;
  - Quartz.NET with a persistent store;
  - a separate worker host from the same codebase.
- **Recommended default:** a **project-owned job table** claimed with `FOR UPDATE SKIP LOCKED`, leases or heartbeats for crash recovery, and hosted workers in the API process (R-05). Consider a separate worker host only if load demands it, with a decision record.
- **Decide by:** M04. Needed by M08.

#### OQ-06 · Database schema organization
- **Why it matters:** module boundaries in a modular monolith and the clarity of migrations.
- **Alternatives:** one PostgreSQL schema per module; a single schema with table prefixes; a single schema without prefixes.
- **Recommended default:** **one schema per module** (for example `catalog`, `texts`, `ingestion`, `search`, `analysis`, `jobs`), with snake_case naming and cross-module references by identifier only.
- **Decide by:** M03/M04.

### Domain and data

#### OQ-07 · Work granularity and collections
- **Why it matters:** decides what a "work" is in lists, timelines, counts and links. Is the Bible a work? Are the Majjhima Nikāya's suttas works?
- **Alternatives:**
  - (a) a work is the independently cited literary unit (book, sutta, tractate), grouped by nested collections;
  - (b) a work is the large corpus (Bible, Nikāya), with deep internal hierarchies;
  - (c) a mixture, decided case by case.
- **Recommended default:** **(a)** with nested collections and canons for grouping. Test it against Psalms, the Dhammapada, Majjhima Nikāya suttas and Mishnah tractates.
- **Decide by:** M03.

#### OQ-08 · Canon and community modeling scope
- **Why it matters:** canonical status is relative (D-025), but modeling every historical canon is unbounded work.
- **Alternatives:** model all major canons from the start; model only the canons the initial corpus needs; record canonical status as free text.
- **Recommended default:** a full **tradition → branch/community → canon** model, populated only for the canons the initial corpus needs (for example the Tanakh, the relevant Christian canons, the Pali Tipiṭaka). Expand as the corpus grows.
- **Decide by:** M03.

#### OQ-09 · Reference schemes, stable identifiers, versification
- **Why it matters:** deep links, search by reference, alignment and AI evidence all depend on it (LIB-07, LIB-08).
- **Alternatives:** use schemes and identifiers from source repositories directly; define a project-owned scheme per work with mappings; a hybrid.
- **Recommended default:** a **project-owned scheme per work**, reusing established conventions where their licenses allow (for example OSIS-style book codes, or sutta identifiers in common scholarly use; to verify in M02). Stable segment ID = version key + structural path. Versification mapping tables between schemes.
- **Decide by:** M03.

#### OQ-10 · Historical date representation
- **Why it matters:** BCE dates, ranges, precision and disputed hypotheses (LIB-10, TL-*). `DateTime` cannot represent BCE years.
- **Alternatives:**
  - astronomical year integers plus precision, qualifiers and range;
  - EDTF strings (ISO 8601-2) stored and parsed;
  - separate year and era fields.
- **Recommended default:** **astronomical year integers** (1 BCE = 0) for earliest and latest bounds, plus precision (year, decade, century, millennium), qualifiers (circa, before, after) and the display text derived from them. Consider EDTF for import and export (R-07).
- **Decide by:** M03.

#### OQ-11 · Character count definition
- **Why it matters:** counts must be comparable and honest across scripts and versions (LIB-14).
- **Alternatives:** UTF-16 code units (.NET `string.Length`); Unicode code points; extended grapheme clusters; letters only (no spaces or punctuation).
- **Recommended default:** **extended grapheme clusters** of the authentic leaf-segment text, including spaces and punctuation, excluding markup, notes and reference labels. Counted per text version and shown with its version (R-08).
- **Decide by:** M03.

#### OQ-12 · Text alignment strategy
- **Why it matters:** *Original text*, *Translations* and future parallel reading all need alignment (RDR-08, RDR-09, RDR-19).
- **Alternatives:** reference-based alignment (shared scheme plus versification mapping); source-provided alignment datasets; algorithmic (embedding or statistical) alignment; manual curation.
- **Recommended default:** **reference-based first** (IMP-10, M08), then source-provided datasets where licensed. Algorithmic alignment comes later (M16), always labeled by origin.
- **Decide by:** M03 (model), M08 (first implementation).

### Sources and content

#### OQ-13 · Initial corpus selection
- **Why it matters:** the corpus validates the domain model and the import pipeline (D-023, A-09). It must be authentic, licensed and structurally diverse.
- **Candidates for M02 to evaluate.** None has been verified in M01, and every license is unconfirmed:

| Candidate | Tradition | Structure tested | Why |
|---|---|---|---|
| Genesis: Hebrew text (a digital edition of the Leningrad Codex) plus English, Russian and Ukrainian translations whose rights permit use | Judaism **and** Christianity | Book → chapter → verse; versification differences | One work in two traditions; RTL; original plus several translations |
| A Gospel (for example Mark): a freely licensed Greek text plus translations | Christianity | Book → chapter → verse | Polytonic Greek; an original that is a critical reconstruction |
| Didache: Greek plus a public-domain translation | Christianity (non-canonical) | Chapter → section | Non-canonical early Christian literature |
| Pirkei Avot (a Mishnah tractate) | Judaism | Tractate → chapter → mishnah | Rabbinic structure |
| Dhammapada (Pali) plus translations | Buddhism | Collection → vagga → verse | Verse collection; romanized Pali |
| A Pali sutta with segment-level structure (for example SN 22.59, on non-self) | Buddhism | Collection → sutta → segment | Segment-based IDs; relevant to the example research questions |

- **Recommended default:** choose 4–6 works covering at least three structural patterns, at least two source formats, at least one shared work, RTL and polytonic Greek. Accept that uk/ru translations may be missing for some works; that also exercises the fallback policy.
- **Decide by:** M02.

#### OQ-14 · Licensing policy and deployment mode
- **Status:** deployment part **resolved → D-054**. Phase 1 is local-first and initially private, and the architecture must not prevent multi-user deployment. The **licensing acceptance policy is still open** and needed at the start of M02 (§2.1).
- **Why it matters:** non-commercial status does not grant redistribution rights (D-028). Whether the site is public determines what may be displayed.
- **Alternatives:**
  - (a) private, local research use only;
  - (b) a public website;
  - (c) local now, public later with license-aware exposure.
- **Recommended default:** **(c)**.
  - Phase 1 is local and private (A-01).
  - Ingest only sources that are public domain (with a recorded justification) or that have explicit licenses.
  - Record exposure permissions per version (SEC-04).
  - Respect repository terms of use: no scraping where it is forbidden.
  - Revisit before any public deployment.
- **Decide by:** M02 (policy). Before any public deployment (exposure rules).

#### OQ-15 · Editorial content: authorship and sourcing
- **Status: Resolved → D-051** (Prompt 01A). Claude may draft tradition descriptions and introductory text from verifiable sources. The text stays distinguishable from primary texts, contains no fabricated references or facts, and is reviewed before it is treated as authoritative (LIB-19). The analysis below is kept for context.
- **Why it matters:** the home page and tradition pages need introductions and descriptions. The right panel is reserved for facts and quotations. This text is not imported source material, but it must still be neutral and must not be fabricated (INT-01, INT-03, A-08).
- **Alternatives:**
  - (a) the owner writes or approves every editorial text;
  - (b) Claude drafts, the owner reviews, and the text is published as editorial with *AI-assisted* recorded in provenance;
  - (c) descriptions imported from licensed reference sources.
- **Recommended default:** **(a) or (b)**.
  - Mark texts as *editorial*, and give sources for factual claims.
  - AI-assisted drafts are never published without owner review. Whether the UI shows an *AI-assisted* marker is the owner's call; the strict reading of D-029 suggests it should.
  - Right-panel quotations come only from authentic corpus passages, linked to the reader.
  - Facts come only with sources.
- **Decide by:** before M05 (demo wording), M07 (seed data).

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

#### OQ-20 · Ancient language processing
- **Why it matters:** search and comparison for Ancient Greek, Biblical Hebrew, Aramaic, Pali, Sanskrit and Classical Chinese need normalization, tokenization and lemmas that PostgreSQL does not provide (TECHNICAL_CONSTRAINTS §7.3).
- **Alternatives:**
  - normalization rules only (diacritics, points, final forms);
  - plus lemma search from licensed morphological datasets;
  - plus external NLP tools run at import time.
- **Recommended default:** derived normalization per script from P1 (M10). Lemma-based search only where licensed morphological data exists (identified in M02). Character n-grams or trigrams for Classical Chinese. **LLMs never generate lemmas or morphology** (CAI-16).
- **Decide by:** M02 (data availability), M10 (implementation).

#### OQ-21 · Original-language script handling in the UI
- **Why it matters:** RTL layout, combining marks, passage number placement, optional diacritic display toggles and transliteration display.
- **Recommended default:** show text exactly as stored; RTL as in UI_UX_GUIDELINES §21; diacritic toggles and transliteration postponed (Future), and when built they are computed for display only.
- **Decide by:** M05.

#### OQ-22 · Fonts and font licensing
- **Why it matters:** readability, script coverage and legal redistribution (D-037).
- **Alternatives:** the candidates in UI_UX_GUIDELINES §4 (Inter or IBM Plex Sans; Literata or Noto Serif; Gentium Plus; Ezra SIL or Noto Serif Hebrew; Noto Serif Devanagari); system font stacks only; a hosted font CDN.
- **Recommended default:** **self-hosted OFL fonts** from that candidate list, with the license files committed. Choose by testing real passages in M05 (R-10).
- **Decide by:** M05.

#### OQ-23 · Tradition symbols and presentation order
- **Why it matters:** cards need "an appropriate symbol or icon" (UX-06), but the platform must stay neutral and avoid heavy religious iconography (INT-01). Order can also suggest a ranking.
- **Alternatives:**
  - symbols: widely recognized symbols (for example a cross, a Star of David or menorah, a Dharma wheel) drawn in one consistent monochrome line style; building-type icons from the Material icon set (availability in MudBlazor to verify); abstract monograms;
  - order: alphabetical by localized name, or the fixed order from the brief.
- **Recommended default:** **simple, generic, widely recognized symbols** in one monochrome style with identical size and weight. Avoid denomination-specific variants (for example a particular cross form) unless the owner chooses one deliberately. Order alphabetically by localized name.
- **Decide by:** M05.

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
- **Decide by:** M04 (topology), M11 (selection).

#### OQ-30 · Relationship taxonomy and review workflow
- **Why it matters:** relationship types and their meaning drive what users believe (CAI-08, CAI-13). Owner review adds trust.
- **Recommended default:**
  - Start from the provisional taxonomy in [DOMAIN_GLOSSARY §3.8](DOMAIN_GLOSSARY.md), with written definitions and examples.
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
- **Decide by:** M12 (explanations), M17 (assistant).

### Process and repository

#### OQ-32 · Verification without unit tests
- **Status: Resolved → D-050** (Prompt 01A). Unit tests remain excluded. Integration tests are allowed when functionality or data-integrity risks justify them. Automated smoke checks are used for technical verification, and UI end-to-end tests follow in Phase 2 (INF-12).
- **Why it matters:** unit tests are excluded (D-019), yet verification is mandatory. Whether automated *integration* tests count as excluded is unclear.
- **Alternatives:**
  - (a) manual checks plus scripted smoke checks (`.http` files, PowerShell or `curl` scripts, health checks), with no test projects;
  - (b) also allow integration test projects (API plus a real PostgreSQL in Docker);
  - (c) automated tests only from Phase 2 (UI tests).
- **Recommended default:** **(a)** until the owner decides otherwise. Ask the owner whether (b) is acceptable before M08, when import pipelines get complex.
- **Decide by:** M04/M06.

#### OQ-33 · Version control and repository hygiene
- **Status: Resolved → D-048** (Prompt 01A). The official repository is `https://github.com/serhii-pitenko-dev/ReligionTexts.git` on GitHub.
- **Configuration verified on 2026-10-22:**
  - Before setup, the remote was reachable with the owner's stored credentials, **empty** (no refs) and private (not visible anonymously).
  - `D:\ReligionTexts` was not yet a repository. It was initialized on branch `main` without changing any existing file.
  - `origin` points to the official URL.
  - A `.gitignore` covering the D-048 categories was added.
  - The result of the initial push is reported in the Prompt 01A task report.
- **Why it matters:** `D:\ReligionTexts` is **not a Git repository**. Documentation and decisions have no history, and later milestones need safe rollback.
- **Alternatives:**
  - a local Git repository only;
  - plus a private remote (for example GitHub);
  - plus a public remote later.
- **Recommended default:**
  - **Initialize local Git now** (R-15).
  - Ignore rules for source files, model weights, Docker volumes, build output and secrets (`.env`).
  - Add a private remote at the owner's discretion.
  - Claude commits only when asked.
- **Decide by:** now (before M02).

#### OQ-34 · Project code license and public availability
- **Why it matters:** this governs whether and how the code can be shared. It is independent of the content licenses, which are recorded per source.
- **Alternatives:** private (no license); a permissive license (MIT, Apache-2.0); a copyleft license (GPL-3.0, AGPL-3.0).
- **Recommended default:** keep the code private until a public release is considered, then decide. Content licensing always follows each source.
- **Decide by:** before any public release.

## 4. Tensions found in the brief and how the documents resolve them

| # | Tension | Resolution in the documentation |
|---|---|---|
| T-01 | "Three equally important pillars", yet the AI Research Assistant only arrives in Phase 3 | Equal importance applies to **design**: the Phase 1 data model must support citations, epistemic categories and provenance (RA-10). Delivery stays phased (D-002, D-024). |
| T-02 | "All available translations" vs. copyright limits | Long-term goal, subject to rights evaluation before ingestion (D-028, IMP-03). |
| T-03 | "No unit tests" vs. mandatory verification and Phase 2 UI tests | **Resolved → D-050.** Unit tests are excluded. Integration tests are allowed when risks justify them, smoke checks are automated, and UI end-to-end tests come in Phase 2. |
| T-04 | Preferred content language "follows UI language", but useful content languages include non-UI languages | The preference can be any corpus language, defaulting to *follow UI* (A-04, OQ-18). |
| T-05 | Phase 1 AI explanations must be persisted, but users read in three languages | **Resolved → D-049.** Structured results stay language-independent. Explanations are localized on demand with persistent caching (to be considered, R-18), or pre-generated as an optional optimization. |
| T-06 | Right panel "reserved for future content" vs. "no misleading controls" | Static, non-interactive panel in P1; quotations only from authentic, sourced passages later (UI_UX_GUIDELINES §8, OQ-15). |
| T-07 | Tradition introductions and descriptions are needed, but nothing may be fabricated | **Resolved → D-051.** Claude drafts from verifiable sources. The text is marked as editorial and reviewed before it becomes authoritative (LIB-19). |
| T-08 | Each tradition "should have a symbol" vs. neutrality and "avoid excessive iconography" | Generic, monochrome, equal-weight symbols (OQ-23, INT-01). |
| T-09 | "Character count" listed per work, but counts differ by version | Counts are per text version and always shown with their version (LIB-14, OQ-11). |
| T-10 | "Prioritize the preferred content language" vs. "don't exclude other languages" in search | A ranking boost, not a filter; the language filter is explicit and visible (SRCH-07, SRCH-08). |
| T-11 | Normalization for search vs. preserving authentic text | Normalized forms are derived data only. No destructive Unicode normalization of authoritative text (INT-08, TECHNICAL_CONSTRAINTS §7.6). |
| T-12 | "Change the UI language at any time" vs. WebAssembly culture switching that needs a reload | The URL carries the reading context, so a reload loses nothing (R-12, OQ-02). |
| T-13 | BCE dates required, but .NET date types cannot represent them | Custom historical date model (OQ-10, DATA-12). |
| T-14 | "Translation fallback" vs. a work whose original language does not survive | Labels for *earliest attested language*. Never call a translation "original" (CLP-09). |
| T-15 | No authentication in Phase 1, but import and admin operations exist | Admin operations are local-only, CLI or disabled by configuration until Phase 2 (SEC-01, R-13). |
| T-16 | Approved Secondary Highlight `#B3925D` vs. accessible contrast | **Resolved → D-052.** `#B3925D` is decorative (measured 2.3–2.9:1). `#8A6A35` serves functional non-text elements (at least 3.96:1 on all light backgrounds and states). Gold text uses `#7E6030` (R-19). See UI_UX_GUIDELINES §2.4. |
| T-17 | "Do not import texts yet" vs. a prototype that needs sample content | Neutral placeholders and only authentic, provenance-recorded excerpts (OQ-24). |
| T-18 | "A UI language change must not replace a manual selection", but what about a default selection on an open work? | Recommended: an open reading context keeps its version; a notice offers to switch (OQ-17, UI_UX_GUIDELINES §18). |
| T-19 | Phase 1 is local-first and private, yet the architecture must not prevent multi-user deployment | **Resolved → D-054.** Multi-user readiness criteria (INF-18) and license-aware exposure (SEC-04). Authentication remains Phase 2. |
| T-20 | Localization is mandatory from the first functional UI (the M05 prototype), but some L10N-14 criteria need real data | **Resolved → D-055.** M05 demonstrates every criterion that applies with labeled demonstration data. All ten are verified on real data from M09 (L10N-14). |
