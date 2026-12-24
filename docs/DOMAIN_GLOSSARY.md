# Domain Glossary — ReligionTexts

**Status:** v1.5 (2026-11-07, documentation reorganization: the §3.13 heading, dated notes in §3.13 and §4, a cross-reference in §3.6 to the eligibility classes, and the UI wording pointed to TERMINOLOGY; no definition changed) · v1.4 (M03 terms added; updated for "Simplify the Monolith"; 2026-10-23) · **Last updated:** 2026-11-07
Related: [REQUIREMENTS](REQUIREMENTS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md) · [DECISIONS](DECISIONS.md)

## 1. Purpose and conventions

This glossary defines the shared vocabulary for requirements, design, code and UI. The terms are **conceptual**. They are **not** database tables or C# classes. The concrete model is designed in milestone M03: [architecture/DOMAIN_MODEL.md](architecture/DOMAIN_MODEL.md) (its §12 maps every term below). Terms introduced by M03 are in §3.13.

- *(Proposed term)* marks vocabulary introduced in M01 for clarity. It needs owner confirmation (R-06).
- Examples illustrate concepts only. They are not a commitment to import any particular source. Some examples come from traditions scheduled for Phase 2 (Judaism, Hinduism; D-061). The Phase 1 corpus is Christianity and Buddhism (D-059).
- UI wording for these terms in English, Ukrainian and Russian is in [TERMINOLOGY](TERMINOLOGY.md), the working register, in which no term is approved yet. The localization mechanics are in [UI_UX_GUIDELINES §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization).

## 2. Concept map (simplified)

```
Religious Tradition ──< Branch / Community ──< Canon ──< Canonical Status >── Work
        │                                                                     │
        └──────────── Tradition association (role) ───────────────────────────┤
Collection ──< (membership, order) >──────────────────────────────────────────┤
                                                                              │
Person ──< Attribution (traditional / scholarly / disputed) >─────────────────┤
Dating Hypothesis (composition, redaction, …) ────────────────────────────────┤
                                                                              │
Work ──< Text Version (original-language edition | manuscript transcription | translation)
             │  language (BCP 47), provenance, license, revision, character count
             ├──< Text Segment (hierarchy, per Reference Scheme) ──< Token ── Morphological Annotation ── Lexical Entry
             ├── Translation Basis ──> another Text Version / Witness / unknown
             └── Witness link ──> Manuscript / Textual Witness ── Dating Hypothesis (manuscript date)

Physical Manuscript Witness ──< Transcription (a Text Version: physical locators, lacunae, coverage)
        │                           └── External archive link (verification only, no in-app images)
        └── belongs to Textual Tradition(s)
Passage / Variation Unit ──< Attestation (status: present | absent where text survives |
                                          physically missing/damaged | outside coverage |
                                          insufficient evidence; reading; basis; provenance) >── Witness

Passage (Range) ──< Alignment >── Passage (Range)               (between text versions)
Passage (Range) ──< Relationship (textual | semantic | historical) >── Passage (Range)
                       └── origin: source-attested | AI-generated | curated;  evidence;  provenance
Analysis Unit ── Embedding (per Embedding Configuration)          (derived, separate from text)
```

## 3. Terms

### 3.1 Traditions, communities, canons and collections

**Religious Tradition.** A broad religious or philosophical tradition, such as Christianity, Judaism, Buddhism or Hinduism. It is the top-level browsing entry. New traditions are added as data, without redesign.

**Branch / Community.** A historically identifiable sub-tradition, denomination, school or community within a tradition. Examples: Eastern Orthodox, Roman Catholic, Protestant; Rabbinic Judaism; Theravāda, Mahāyāna. Canons and interpretations are usually tied to a branch or community, not to the tradition as a whole.

**Canon.** An authoritative list of works recognized by a specific tradition or community, possibly at a specific time, often with a defined order. A tradition can have several canons (for example the different Christian Old Testament canons). Examples: the Tanakh; the Pali Tipiṭaka; the Ethiopian Orthodox biblical canon.

**Canonical Status.** The relationship between a work and a canon: *canonical*, *deuterocanonical*, *apocryphal*, *pseudepigraphal*, *non-canonical* or *disputed*. It is **always relative to a canon or community** (D-025), never an absolute property of a work. One work can be canonical in one canon and apocryphal in another.

**Collection.** An organizational grouping of works that does not necessarily claim authority. Examples: the Apostolic Fathers; the Nag Hammadi codices as a corpus; a Nikāya such as the Majjhima Nikāya; the Mishnah's orders and tractates. Collections may nest. A canon can be presented as a structured collection with statuses.

**Tradition Association.** The link between a work and a tradition, with a role: *scripture within canon X*, *non-canonical literature*, *commentary*, *liturgical text* and so on. A work may be associated with several traditions. Genesis, for example, belongs to Judaism and to Christianity, with different names, orderings and canonical contexts.

### 3.2 Works and their textual forms

**Work.** The conceptual identity of a text, independent of language, edition, manuscript or translation. Examples: Genesis, the Gospel of Mark, the Dhammapada, Pirkei Avot, the Didache. A work is **not duplicated** because it exists in several languages. Granularity (book, sutta, tractate, or a whole collection) is an open modeling question (OQ-07).

**Text Version** *(Proposed term)*. Any **concrete, stored, readable text of a work** in one language, with its own provenance, license, structure and segments. Kinds:
- *original-language edition*: an edition of the text in the language of composition, or in the earliest surviving language;
- *manuscript transcription*: a diplomatic transcription of a single witness;
- *translation*: a rendering into another language.

A work may have many text versions, including several in the same language. The reader, the fallback policy and character counts operate on text versions.

**Text Version Revision** *(Proposed term)*. A specific imported state of a text version: an upstream release or commit, or a corrected re-import. AI results and alignments reference the revision they used.

**Edition (Textual Edition).** A published, scholarly form of a text:
- *Critical edition*: a reconstruction that compares many witnesses, usually with an apparatus of variants.
- *Diplomatic edition*: reproduces a single witness.
- *Digital edition*: a machine-readable edition, possibly derived from either of the above.

An edition has editors, a publication date and its own license.

**Critical Reconstruction.** A text established by editors from multiple witnesses. It is **not identical to any surviving manuscript**, and it is not the author's autograph. The platform never presents a reconstruction as a manuscript, or the reverse.

**Manuscript.** A physical handwritten artifact (codex, scroll, papyrus, palm-leaf manuscript) or an inscription. It has a holding institution, an identifier or siglum, a material, a date estimate and a content extent (often fragmentary).

**Textual Witness.** Any source that attests a text: a manuscript, an early printed edition, a quotation in another author, or an **ancient version** (see below). Witnesses are evidence for reconstructing a work's text.

**Autograph.** The author's original manuscript. For ancient religious works it almost never survives. The platform **never assumes** an autograph exists.

**Recension / Textual Tradition.** A distinct form of a work's text that circulated as a recognizable variant, often with substantial differences. Examples: the Masoretic and Septuagint forms of Jeremiah; the short and long recensions of the Ignatian letters. Relationships between textual traditions are part of the library's scope.

**Translation.** A text version rendering a work into another language. It is attributed to translators, dated, licensed, and tied (if known) to its **translation basis**.

**Ancient Version.** An ancient translation, such as the Septuagint, the Vulgate, the Peshitta, the Chinese Āgamas, or Tibetan Kangyur translations. It is **both a translation and a textual witness**. For some works it is the only surviving form.

**Translation Basis.** What a translation was made from: a specific edition, a manuscript tradition, another translation, or unknown. The basis can be uncertain, and it is recorded as such.

**Indirect Translation.** A translation of a translation. Examples: an English translation of a Chinese translation of an Indic text; Church Slavonic renderings of Greek texts that were later translated again.

**Original Language.** The language in which a work is believed to have been composed. It may be uncertain, disputed or mixed: Daniel, for example, is partly Hebrew and partly Aramaic.

**Earliest Attested Language** *(Proposed term)*. The language of the oldest surviving text of a work. It can differ from the original language. Some works survive complete only in translation, and the UI must then **not label a translation as "the original"** (CLP-09).

### 3.3 People and attribution

**Person (Agent)** *(Proposed term)*. A historical or modern individual or group: an author, attributed author, translator, editor, scribe or community. Author and translator are **roles** of a person, not separate concepts (see §4).

**Attribution.** A claim that a person authored or produced a work. Each claim has a **type** (*traditional*, *scholarly*, *self-attributed*, *disputed*), supporting sources and, where relevant, a period. A work can carry several conflicting attributions at once. Example: a traditional attribution of the Pentateuch to Moses next to modern scholarly hypotheses of composite authorship.

**Anonymous Work.** A work with no known or claimed author. "Anonymous" is a positive statement, distinct from "attribution not yet recorded".

**Pseudepigraphy.** A work attributed to a figure who, according to scholarly assessment, did not write it. Labeling a work pseudepigraphal is itself a sourced, scholarly attribution claim.

**Translator / Editor.** The person roles responsible for a translation or an edition. They are recorded per text version.

### 3.4 Structure, passages and references

**Structural Hierarchy.** The tree of divisions in a text version. Examples: book → chapter → verse; collection → vagga → verse; tractate → chapter → mishnah; folio → side (*daf / amud*). Depth and labels vary by work and text version (D-026).

**Text Segment.** A node in a structural hierarchy.
- A *structural division* (such as a chapter) may carry a heading.
- A *leaf segment* carries the actual text.

A verse is one kind of leaf segment, **not** the universal unit.

**Reference Scheme (Citation Scheme)** *(Proposed term)*. The convention used to cite locations in a work: level names, numbering and syntax. Examples: `Gen 1:1`; `Dhp 183`; `SN 22.59`; `m. Avot 1:1`; `Berakhot 2a`. Different text versions of one work may use **different schemes**.

**Versification Difference.** Two text versions that number the same text differently. Examples: Psalm superscriptions counted as verse 1 in Hebrew but not in many English Bibles; Malachi 3:19–24 in Hebrew versus Malachi 4:1–6 in English. Alignment needs mapping tables.

**Passage Reference.** A human-readable location in the work's reference scheme, such as `John 3:16`. It is parsed per scheme, may be ambiguous, and resolves to one or more segments.

**Stable Segment Identifier.** A machine identifier for a segment within a text version. It is **stable across re-imports**, derived from the text version and the segment's structural path, and **never** a database row ID. Example (illustrative only): `wlc:gen.1.1`.

**Work Locus** *(Proposed term)*. A version-independent location in a work, such as `genesis:1.1`. It resolves to segments in any text version through the reference scheme and versification mappings. Used for alignment and for language-neutral deep links.

**Passage.** One or more contiguous segments presented or analyzed as a unit.

**Passage Range.** A contiguous span from a start segment to an end segment. It may cross structural boundaries; `Gen 1:1–2:3`, for example, crosses a chapter boundary.

**Analysis Unit** *(Proposed term; implemented in M12.1 as one canonical segment, see §3.14)*. The passage or context window used as input for embeddings or AI analysis. It may differ from display segments. A semantic unit is often larger than a verse (D-026).

**Alignment.** An explicit mapping between passages of two text versions. Examples: translation ↔ source edition; translation ↔ translation; manuscript ↔ edition. Cardinality may be 1:1, 1:n, n:m or partial. Its origin is recorded as *source-provided*, *reference-based*, *algorithmic* or *manual*.

**Parallel Passage.** A passage in another work or location with substantial textual or thematic correspondence. Examples: Synoptic Gospel parallels; Samuel–Kings / Chronicles; Pali suttas and their Chinese Āgama parallels. When attested by scholarship it is a *textual relationship*. When proposed by AI it is a *candidate*.

**Cross-Reference.** A curated link from one passage to another, usually taken from a published apparatus or dataset. Its source is recorded.

**Textual Variant (Variant Reading).** A difference between witnesses at a specific location, typically documented in a critical apparatus.

### 3.5 Historical dating

**Historical Date** *(Proposed concept)*. A year-level point or range on the BCE/CE scale with:
- *precision*: year, decade, century or millennium;
- *qualifiers*: circa, before, after, between;
- *uncertainty*.

Standard date types (such as `DateTime`) are unsuitable because they cannot represent BCE years (TECHNICAL_CONSTRAINTS §5).

**BCE / CE.** "Before Common Era" and "Common Era", the neutral academic notation (D-046). **There is no year zero**: 1 BCE is followed by 1 CE. Internal arithmetic may use astronomical year numbering, where 1 BCE = 0 (R-07).

**Approximate Date / Date Range.** "c. 70 CE" is an approximate date. "between 50 and 60 CE" and "2nd–1st century BCE" are ranges. The UI shows precision honestly and never prints a false single year.

**Terminus post quem / ante quem.** The earliest possible or latest possible date for an event, often all that can be established.

**Dating Hypothesis.** A claim dating one **event type** of one **subject**. It has:
- a date (point, range or terminus);
- a type: *traditional* or *scholarly*;
- a basis: paleographic, radiocarbon, internal evidence, citation by later authors, and so on;
- proponents or sources;
- a status: *widely held*, *minority view* or *disputed*. Such labels need their own sources.

Several hypotheses can coexist for the same subject and event (D-046).

**Dated event types:**

| Event | Subject | Example of meaning |
|---|---|---|
| Composition | Work | When the work (or its core) was composed |
| Redaction | Work | A later editing or compilation stage; there may be several |
| Manuscript production | Manuscript / witness | When a surviving copy was made |
| Edition publication | Edition (text version) | When a modern or historical edition appeared |
| Translation | Translation (text version) | When a translation was produced or published |
| Canonization (optional) | Work within a canon | When a community recognized the work, where documented |

Earliest surviving manuscript ≠ composition date. The timeline keeps the two visually and semantically apart (TL-04).

### 3.6 Sources, provenance and rights

**Source Repository.** An external origin of texts or metadata: a digital library, dataset, API, publisher or archive. It has an identity, a URL, an access method and terms of use. A repository is only "verified" after it has actually been checked (M02).

**Source File.** An exact file or payload retrieved from a repository. It has a SHA-256 hash, retrieval timestamp, upstream version or commit, media type, size and storage location (D-034).

**Import Run** *(Proposed term)*. One execution of an import adapter. It records inputs (source files), configuration, adapter version, validation results, produced text version revisions and status.

**Import Adapter.** Repository-specific code that turns a source format into the platform's source-agnostic internal model. There is one adapter per format or repository. The platform is never designed around one repository's format.

**Provenance.** The traceable chain of origin: repository → source file (hash, version) → import run and transformations → text version revision → segments. For AI results, provenance extends to model, configuration, prompt or method version, inputs and date.

**License / Rights Statement.** The legal terms attached to a source, edition or translation. It records:
- a license identifier (SPDX where applicable, such as `CC-BY-4.0` or `CC0-1.0`, or public domain with a justification);
- the required attribution text;
- restrictions: non-commercial, no-derivatives, share-alike;
- **redistribution and display permissions**;
- the evidence: the URL and date of the license text.

**Rights Evaluation.** The documented assessment, made **before ingestion** (D-028), of whether a source may be stored, displayed, redistributed, or used for derived data such as embeddings. Possible outcomes: *permitted*, *permitted with conditions*, *private research use only*, *not permitted*.

> *Cross-reference (2026-11-07):* recorded evaluations classify a source with the eligibility classes of [LICENSING_ASSESSMENT §2](research/LICENSING_ASSESSMENT.md#2-legend): **VS** verified suitable under stated conditions, **CS** conditionally suitable, **RC** requires clarification or permission, **EX** excluded by owner decision, **NS** not suitable and **IE** insufficient evidence. The outcome part of the [rights evaluation template](research/RIGHTS_EVALUATION_TEMPLATE.md#2-record) and the Class column of the [source catalogue](research/SOURCE_CATALOG.md) use the same codes. The four outcome words above are not mapped one to one onto these classes, and this note defines no such mapping.

### 3.7 Language, script and linguistic analysis

**Language (language tag).** Identified by a **BCP 47** tag. Examples:
- Phase 1 originals: `grc` (Ancient Greek, including Koine), `cop` (Coptic), `pi` (Pali), `lzh` (Literary Chinese), `sa` (Sanskrit), `pgd` (Gāndhārī), `syc` (Classical Syriac, if ancient versions are included).
- Phase 2: `hbo` (Ancient Hebrew), `arc` (Aramaic).
- Others: `en`, `uk`, `ru`, `bo` (Tibetan), `cu` (Church Slavonic), `la` (Latin). Distinct languages are never treated as equivalent: `he` ≠ `hbo`, `el` ≠ `grc`, `uk` ≠ `ru`. Tags are confirmed per source in M02/M03.

**Script.** The writing system of a text, such as Latin, Cyrillic, Greek, Coptic, Hebrew, Devanagari, Kharoṣṭhī or Han. It can be expressed as a BCP 47 script subtag: `sa-Deva`, `sa-Latn`, `pgd-Khar`, `lzh-Hant`. One language can appear in several scripts. Pali, for example, is commonly published in romanized form.

**Writing Direction.** Left-to-right or right-to-left (Hebrew, Aramaic, Syriac, Arabic, Kharoṣṭhī). It is rendered correctly inside the left-to-right UI (L10N-11).

**Transliteration / Romanization.** A representation of a text in another script (IAST for Sanskrit, for example). It is **not a translation** and is labeled as a transliteration.

**Token.** A word occurrence in a segment, as defined by a tokenizer or a source dataset.

**Lemma.** The dictionary form of a word.

**Lexical Entry.** A headword in a lexicon or dictionary resource, with definitions, glosses and senses. It comes from a **named source** with a license. It is **never invented by an LLM** (CAI-16).

**Morphological Annotation.** Token-level grammatical analysis: lemma, part of speech, and features such as case, number, gender, tense, voice, mood, person and verbal stem. It comes from a source dataset or tool, and its provenance is recorded.

**Gloss.** A short meaning given for a token or lemma. Glosses can come from a lexicon, a dataset or AI. AI-generated glosses are labeled as such.

**Normalized Form.** A derived representation used for search and comparison. Examples: case-folded; diacritics, vowel points or cantillation removed; final forms unified; Unicode-normalized. It never replaces authentic text (D-027).

### 3.8 Relationships, evidence and AI

**Textual Relationship.** A relationship between passages that rests on **textual evidence**: quotation, allusion, textual parallel, cross-reference, alignment, or literary dependence. It may be source-attested (from scholarship or a curated dataset) or an AI-proposed candidate.

**Semantic Relationship.** A relationship based on **meaning**: similar, related, conceptually equivalent, or potentially contradictory. It is derived by analysis and carries no historical claim by itself.

**Possible Historical Influence.** A hypothesis that one text or tradition influenced another. Only sourced scholarship can support it. AI may flag it as a *possibility* for investigation, but never asserts it (CAI-13).

**Relationship Type** *(provisional; final taxonomy decided in OQ-30)*:

| Type | Group | Note |
|---|---|---|
| Equivalent | Semantic | Same proposition or meaning in context. Rare and strict. |
| Similar | Semantic | Notably close meaning or wording |
| Related | Semantic | Shared topic or concept, different content |
| Potential Contradiction | Semantic | Statements that appear incompatible in context. Always "potential". |
| Quotation | Textual | Verbatim or near-verbatim reuse, typically marked as a quotation |
| Textual Parallel | Textual | Shared wording or structure without an explicit quotation |
| Possible Historical Influence | Historical | A hypothesis that requires sourced evidence |

**Relationship Origin.** *Source-attested* (imported from a cited dataset or publication), *AI-generated*, or *curated* (asserted by the curator, with justification). The origin is always displayed.

**Candidate Relationship.** A pair of passages retrieved as potentially related, typically by vector similarity, that has not yet been classified.

**Similarity Score.** A numeric closeness measure under one embedding configuration. It is **meaningful only within that configuration**, is not comparable across models, and is **never proof** of equivalence, contradiction or influence.

**Embedding.** A vector representation of an analysis unit. It is derived data, stored separately from text (D-027).

**Embedding Configuration** *(Proposed term)*. Model ID and version, dimension, analysis-unit strategy, input preparation and distance metric. Changing any of these produces a new embedding space. Old vectors are kept or retired, never mixed with new ones.

**AI Analysis Result.** Any AI output (classification, explanation, gloss, summary, research answer). It is labeled *AI-generated* and carries its provenance and status (*current* or *superseded*).

**Explanation.** An AI-generated natural-language justification of a relationship or classification. It cites the passages it relies on. In Phase 1, explanations concern relationships between passages (D-056).

**Structured Analysis Result** *(Proposed term)*. The language-independent part of an analysis: relationship type, confidence, method and evidence references. It is stored apart from any explanation text (D-049).

**Localized Explanation** *(Proposed term)*. A language-specific representation of an explanation. It may be generated on demand and cached. An AI-localized version is labeled as such and records the explanation it was derived from (D-049).

**Analysis Run.** One execution of an analysis job with a fixed configuration. Used to reproduce or compare results.

**Evidence / Citation.** A precise reference to the passage(s) supporting a statement, identified by text version revision and passage range. A citation must resolve to text that actually exists in the corpus.

**Epistemic Category** *(Proposed term)*. The classification of each statement in an answer or analysis:
1. *Primary source statement*: what a text says, with citation.
2. *Traditional interpretation*: an interpretation held within a religious tradition, with its source.
3. *Academic / historical interpretation*: a scholarly view, with its source.
4. *AI-generated analysis*: the model's own reasoning or synthesis.
5. *Unsupported or uncertain hypothesis*: speculative, or with insufficient evidence.

**Confidence.** A model- or method-produced indicator of how strongly a classification is supported. It is shown as a coarse level, not as false precision, and is never presented as a probability of historical truth.

### 3.9 Concepts and research (Phase 3 foundations)

**Concept / Theme.** A philosophical, ethical or theological subject, such as resurrection, non-self, afterlife, cosmology or the meaning of life. It is used to classify passages and connect traditions. A concept can be curated or AI-proposed, and it has localized labels.

**Research Question.** A natural-language question to the AI Research Assistant. Recorded attributes: the question language, the requested answer language and the scope.

**Research Answer.** A structured response made of statements, each with an epistemic category and citations, plus an explicit statement of evidence limits.

### 3.10 Language preferences and localization

**UI Language.** The language of the application interface: menus, labels, messages. Supported: `en`, `uk`, `ru` (D-012).

**Content Language.** The language of a text version, meaning the actual language of the religious text shown.

**Preferred Content Language.** The user's preferred language for religious texts. It drives default text version selection and search ranking (D-015). States: *follow UI language* (the default), or *explicit* (a language the user chose). An explicit preference survives UI language changes (D-040).

**Translation Availability.** The set of text versions that exist for a work, by language and kind, as shown in the works list and the version selector. Languages are never presented as available when they are not.

**Default Text Version Selection.** The policy for choosing which text version opens:
1. explicit selection in the current reading context;
2. preferred content language;
3. English;
4. deterministic fallback.

Approved order D-039. Tie-breakers are recommended in [UI_UX_GUIDELINES §20](UI_UX_GUIDELINES.md).

**Fallback Notice** *(Proposed term)*. A visible message stating that the shown text version is not in the preferred content language, and which version is shown instead.

**Reading Context.** The current work, selected text version and selected passage, ideally fully encoded in the URL (R-12).

**Manual Selection.** A text version chosen explicitly by the user for the current reading context. It is never replaced by default selection, and never by a UI language change.

**Localized Metadata.** Bibliographic and descriptive data in UI languages: tradition names, collection names, work titles, descriptions, timeline labels, person names, language names. It is stored separately from UI resources and from text versions (L10N-08). Each localized value records its origin: *source-provided*, *editorial*, or *machine-translated*. Machine-translated values are labeled.

**Editorial Content.** Descriptive text written for the platform, such as tradition descriptions, introductions and timeline labels. It is not a primary religious text. Claude may draft it from **verifiable sources**. It is marked as editorial, contains no fabricated facts or references, and is reviewed before it is treated as authoritative (D-051, LIB-19).

**Metadata Fallback.** When localized metadata is missing in the UI language, another language's value is shown with a visible language marker. It is never presented as a professional translation (L10N-09).

**Localized Title vs. Original Title.** Titles in UI languages (Genesis / Буття / Бытие) versus the original title (בְּרֵאשִׁית, *Bereshit*). Both may be shown.

**UI Resource.** A localized interface string stored in `.resx` and accessed with `IStringLocalizer` (D-017).

### 3.11 Measures

**Character Count.** The size of a **specific text version**, not of a work. Recommended definition (R-08, OQ-11): the number of Unicode extended grapheme clusters in the authentic text of all leaf segments, excluding markup, notes and reference labels. Pointed Hebrew letters with their marks count as single characters. Always displayed together with the text version it describes.

### 3.12 Textual history and attestation (D-063)

Textual History is a core capability. These terms refine §3.2 and §3.4. The model keeps seven entities distinct: **work, physical manuscript witness, transcription, textual tradition, critical edition, published translation and textual variant**.

**Physical Manuscript Witness.** A surviving physical artifact that carries text of a work: a codex leaf, papyrus, scroll, birch-bark scroll, palm-leaf manuscript or inscription. It has its own identity (siglum, holding institution), dating hypotheses and physical description. It is distinct from every transcription or edition of it. See also *Manuscript* and *Textual Witness* (§3.2).

**Transcription** (machine-readable). A text version that records what one witness shows. Markup usually marks lacunae, uncertain letters, corrections and editorial supplements. A transcription represents the witness. It is not the witness itself.

**Fragmentary Transcription.** A transcription of a witness that preserves only parts of a work, because of damage or limited extent.

**Physical Locator** *(Proposed term)*. A position on the witness itself: folio or page, side (recto or verso), column, line. A transcription keeps its physical locators together with a mapping to the work's reference scheme.

**Coverage** *(Proposed refinement)*. Two separate ideas:
- *Extant coverage*: the parts of the work that survive in the witness.
- *Original extent*: the parts the witness is thought to have contained. This may be unknown.

Both are expressed in the work's reference scheme. How they map to statuses is part of OQ-36.

**Lacuna.** A place where a witness's text is lost or illegible because of physical damage. A lacuna is *physically missing or damaged*, never *absent*.

**Attestation.** How one witness bears on one passage or variation unit: its status, its reading if present, the basis of that judgment, and provenance.

**Attestation Status** (D-063):

| Status | Meaning | Typical basis |
|---|---|---|
| Present in surviving text | The witness contains the passage, possibly with a variant reading. | Transcription aligned to the passage |
| Absent where corresponding text survives | The surrounding text survives in the witness, but the passage is not there. This is an observation, not evidence of removal. | Continuous transcription across the place |
| Physically missing or damaged | The witness's material at this place is lost or illegible. | Lacuna markup |
| Outside manuscript coverage | The passage lies outside the part of the work the witness contains or is known to have contained. | Coverage record |
| Insufficient evidence | The data does not allow any of the statuses above to be determined. | The default when unclear |

**Variation Unit** *(Proposed term)*. A place where witnesses differ. Readings are compared at this unit.

**Reading.** The text that a particular witness or edition has at a variation unit.

**Critical Apparatus.** The scholarly record of variant readings and their witnesses that accompanies a critical edition. Apparatus data used by the platform is a sourced dataset with its own license.

**Textual Variant.** See §3.4. A variant is recorded from apparatus data, or derived from aligned transcriptions with a labeled method. It is never invented (TXH-07).

**Published Translation.** A translation published by identifiable translators or publishers, with bibliographic data. An AI rendering is something else and is never presented as a published translation (D-029).

**Non-linear Transmission.** Texts were copied, corrected, compared and translated along many paths at once, including mixing of readings between lines of transmission (contamination). The platform does not model a text's history as one linear sequence. It does not assume that the oldest surviving witness preserves the original reading (D-063).

**Earliest Attested Reading.** The reading found in the oldest dated witness that contains a passage. This is a fact about the evidence, not a claim of originality.

**Textual Formation.** How a text took shape over time: oral composition, compilation, redaction. It is dated with ranges and hypotheses, separately from the dates of surviving witnesses (D-065).

**Parallel Discourses.** Versions of a Buddhist discourse transmitted by different early schools and in different languages, for example a Pali sutta and its Chinese Āgama parallel, linked as parallels. Whether they are one work with several textual traditions, or separate works linked as parallels, is open (OQ-35).

**Attestation Timeline** (future, TL-10). A timeline of the attestations of one passage or variant. It never infers dates of insertion, deletion or editorial modification without sufficient evidence (D-065).

**External Archive Link.** A link from a witness record to an external archive's page, for verification. The app itself shows no manuscript images in Phases 1–3 (D-066).

<a id="313-terms-introduced-in-m03-proposed-r-20r-30"></a><a id="313-terms-introduced-in-m03-proposed-r-20%E2%80%93r-30"></a>

### 3.13 Terms introduced in M03

> *Dated note (2026-11-07).* Until then this heading read "Terms introduced in M03 *(proposed, R-20–R-30)*"; its old link targets are kept above. That label no longer fits every term below, because several of the concepts now rest on owner decisions. The definitions are unchanged, and each term keeps its *(Proposed term)* marker, which concerns its name (§1). Of R-20–R-30, owner decisions superseded R-20, R-21, R-22, R-26, R-28 and R-29; R-23, R-24, R-25, R-27 and R-30 are still recommendations ([DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved)).
>
> - **Resting on owner decisions:** the nine uses that a *Usage Decision* assesses (D-084, D-094); *provisional* as the label of unreviewed inferred findings (D-095); counts per text version and *reading layer* (D-096); business modules as folders and namespaces inside the five projects, which a *Logical Area* names (D-085, D-086); `text` for ordinary segments and `jsonb` where structured source content requires it, the storage behind a *Projection* (D-091); owner-approved decisions kept apart from licence conditions, as a *Usage Authorization* records them (D-084); and rights enforced by explicit application policies, permissions recomputed synchronously when practical and unknown rights denied, which *Effective Usage* computes (D-090, D-093).
> - **Still proposed** (M03 recommendations, not owner decisions): the list of logical areas (R-31); the review states of inferred findings (R-38); a segment's `text` as the rendering of the default reading layer (R-34); the three coverage concepts, *Transcription Coverage* among them (R-25); the rights entities and the table of verdicts (R-35); and date claims on publications (R-30). *Publication*, *Translation (lineage)* and *Siglum* are terms of the M03 domain design ([DOMAIN_MODEL](architecture/DOMAIN_MODEL.md)); no decision adopts them, although D-091 keeps translation editions and their revision histories in the domain.
> - Whether the owner's approval of the simplified M03 foundation also signed off these recommendations is unconfirmed ([STATUS §5](STATUS.md#5-known-discrepancies-between-documents), item 1).

**Publication** *(Proposed term)*. A bibliographic edition or translation edition as a whole, which may contain many works: SBLGNT (2010), the CBETA digital edition of the Taishō, an eBible translation package. A text version is "work W in publication P". Publications are linked by *revision of*, *reprint of*, *digitization of* and *derived from*.

**Translation (lineage)** *(Proposed term)*. The intellectual translation that groups its published editions and revisions (LIB-21), for example the World English Bible, derived from the American Standard Version.

**Reading Layer** *(Proposed term)*. A view of a segment's content: `base` (single-layer sources), `firsthand` (original scribe), `final` (last recorded correction), a named hand, or an editorial layer of a digital edition. Every comparison and count names its layer.

**Projection** *(Proposed term)*. Derived plain text of a segment in one reading layer, with supplied text excluded where it is used as witness evidence. Never authoritative. For structured segments, `segment.text` holds the projection of the default layer; other layers are computed when needed (D-091, R-34).

**Transcription Coverage** *(Proposed term)*. The loci a digital transcription covers. Distinct from *extant coverage* (what survives in the witness) and *original extent* (what the witness is thought to have contained). A locus outside transcription coverage gives *insufficient evidence*, never *absent*.

**Siglum** *(Proposed term)*. A label used by an apparatus for a manuscript, a printed edition, a group of editions or a corrector. An edition siglum (Taishō 【宋】, BJT *syā*) is not a manuscript witness.

**Usage Decision** *(Proposed term)*. The assessment of one of the nine uses of D-084 and D-094 for a dataset: local storage, private reading, public display, redistribution, lexical indexing, embeddings, RAG/LLM inference, AI model training, commercial use. *Unknown* is a valid value and never means permission.

**Usage Authorization** *(Proposed term)*. The owner's decision (*pending*, *approved*, *refused*) for one dataset and one use, with its basis. Kept apart from the licence assessment.

**Provisional (finding)** *(Proposed term)*. An inferred finding, derived by a rule rather than stated by the source (for example *absent where text survives* inferred from empty verse containers and page context), that no reviewer has confirmed yet. Its attestation status is kept and labelled *provisional*; the review state is separate from the status (D-095, R-38).

**Logical Area (module)** *(Proposed term)*. A business area such as Library or Corpus, organized as folders and namespaces inside the five production projects. It is not a separate assembly (D-085, D-086).

**Effective Usage** *(Proposed term)*. The computed verdict for a dataset, a use and the deployment profile. Jobs and queries use it to keep restricted material out of storage, search, embeddings and AI analysis.

### 3.14 Terms introduced in M12.1 (D-127, 2026-12-24)

*Implemented in source and tested on isolated synthetic databases; not applied to a live database.* Design: [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md).

**Functional Schema.** A PostgreSQL schema of the one application database that owns one kind of data: `public` (catalogue and texts), `processing` (inputs, rights at admission, provenance, transfers), `embeddings` (vectors and vector-derived results), `semantics` (contexts, NLI, relations). A *working name* list of the owner's decision also names `verification`; it is not created until a table needs it.

**Analysis Input Revision.** A text-version revision admitted to analysis, recorded with the content digest and segment count it had when admitted. Analysis belongs to that revision; a new revision gets its own analysis (D-127).

**Analysis Unit** *(refines §3.4)*. In M12.1: exactly one canonical segment of an admitted revision, referenced by (`segment_id`, `revision_id`). Larger inputs are *Context Spans*.

**Context Span.** An ordered reference to consecutive segments of one revision (its members, ordinal 1…n), used as the context of a unit under a *Context Method*. It holds no text: its input is the members' canonical texts, joined, and only their SHA-256 is stored.

**Input Form.** How a model's input is derived from canonical text, named in the configuration. M11 used *rt-chars v1*: whitespace runs collapsed to one space and the ends trimmed; a span joins its members' inputs with one space.

**Encoding Configuration.** The implemented *Embedding Configuration* (§3.8): model repository and revision, dimension, unit kind (segment or context span), input form, prompt, pooling, normalization, precision and the remaining parameters, identified by their SHA-256. Vectors of different configurations are never compared.

**Pair Judgment.** The NLI classifier's probabilities (entailment, neutral, contradiction) for one premise — a unit or its context span — and one hypothesis unit, under one classifier configuration. It is evidence for a relation, not a relation.

**Analysis Run.** The provenance of computed rows: kind (encode, retrieve, retrieve context, judge, relate, neighbors), status, subject configuration or method, parameters, times and counts. Every result row names its run.

**Analysis Import.** The record of a transfer of results into the database from another store: source, manifest SHA-256, row counts, id maps and digests. One per source.

**Canonical Digest.** Per table, a row count and a SHA-256 over one canonical text form per row that uses natural keys instead of numeric ids and the exact binary form of every number. Equal digests in two databases mean the same rows with the same bits.

## 4. Which concepts remain independent (recommendations for M03)

> *Dated note (2026-11-07):* this section is history: the recommendations made for M03 before its design, with the outcome note below. The current model is [DOMAIN_MODEL](architecture/DOMAIN_MODEL.md), with the decisions and recommendations it links; the outcome note names the two rows that the M03 design changed.

*M03 outcome (Prompt 03A):* the recommendations below are adopted in the M03 design, with two refinements: parallel discourses are modelled as separate works linked by evidence-backed relations (R-24), and source-attested relations and AI relationship results are **separate aggregates** that share value objects, instead of one shared relationship core ([DOMAIN_MODEL §5.6](architecture/DOMAIN_MODEL.md)).

| Concept | Recommendation | Reasoning |
|---|---|---|
| Work vs. Text Version | **Independent** (required) | One identity, many concrete forms (D-016, LIB-02) |
| Edition vs. Translation | **Kinds of Text Version** with shared behavior and kind-specific metadata | The reader, search, fallback and counts treat them uniformly. Differences are attributes (basis, translators). |
| Manuscript / Witness vs. Text Version | **Independent** | A witness is a physical artifact with its own dating. A transcription of it is a text version linked to it. Ancient versions are both translation and witness. |
| Author / Translator / Editor | **One Person concept with roles** | The same person can hold several roles. Attribution needs claim metadata. |
| Canon vs. Collection | **Independent** | A canon is normative and community-specific. A collection is organizational. |
| Canonical Status | **Relationship** (Work ↔ Canon) | Status is relative (D-025). |
| Tradition vs. Branch / Community | Hierarchical tradition model (tradition → branch) | Canons and interpretations depend on the community. |
| Dating Hypothesis | **Independent**, many per subject and event | Disputed and multiple dates (D-046) |
| Reference Scheme | **Independent** of segments | Several schemes per work; versification mapping |
| Alignment | **Independent** relationship between passages of text versions | n:m mappings with origin |
| Textual vs. Semantic vs. Historical relationship | Shared relationship core (passages, type, origin, evidence, provenance) with **separate type groups** | Prevents similarity from being read as history |
| Lexical Entry vs. Morphological Annotation | **Independent** | Dictionary knowledge vs. token analysis; different sources and licenses |
| Embedding | **Independent, derived** | Replaceable models; text integrity (D-027) |
| Localized Metadata vs. UI Resources vs. Text Versions | **Three independent content types** | Approved separation (L10N-08) |
| Attestation | **Independent relationship** (passage or variation unit × witness) with status, reading, basis and provenance | Absence, damage and non-coverage must never collapse into one value (D-063). |
| Physical locator vs. reference scheme | **Both kept** for transcriptions, with a mapping between them | The physical position on a witness differs from the logical citation. |
| Witness vs. Textual Tradition | **Independent**; a witness belongs to zero or more traditions | Transmission is not linear (D-063). |
| Parallel discourses (Pali ↔ Āgama) | **Open** (OQ-35): one work with several textual traditions, or separate works linked as parallels | Affects work identity, lists, counts and timelines |

## 5. Disambiguation: terms to use carefully

| Avoid / ambiguous | Use instead | Why |
|---|---|---|
| "The Bible" as one work | Canon or collection (several canons); the individual books are works | Canons differ between traditions and communities. |
| "Verse" as a universal unit | Segment, passage, passage range | Many traditions are not verse-based (D-026). |
| "Original text" for any non-translation | Original-language edition / critical reconstruction / manuscript transcription / earliest attested language | Autographs rarely survive. |
| "Translation" for UI localization | *Localization* (UI) vs. *translation* (religious texts) | Approved separation |
| "Similar = same" | Similar (score) vs. classified relationship | A score is not equivalence. |
| "Date of the text" | Composition or textual formation / redaction / surviving-witness / edition / translation date | Different events (D-065) |
| "Removed", "omitted", "added" for differences between witnesses | The five attestation statuses. Use "removed" only when quoting an attributed scholarly hypothesis. | Absence is not evidence of removal (D-063). |
| "Original reading" for the oldest surviving reading | *Earliest attested reading* | Older ≠ original (D-063) |
| "The manuscript" for a transcription or edition | Witness / transcription / critical edition | Different entities (TXH-01) |
| "Translation accuracy score" | Differences described with evidence | No numerical rankings (D-064) |
| "AI translation" shown as a translation | *AI-generated rendering* (labeled) | Never presented as a published translation (D-029) |
| "Canonical" without context | "Canonical in [canon / community]" | Status is relative. |
