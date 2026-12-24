# Domain Model — ReligionTexts (M03)

**Status:** design for owner review, revised after the owner decision "Simplify the Monolith" (D-085–D-097) · **Date:** 2026-10-23
Related: [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md) · [PROVENANCE_AND_RIGHTS](PROVENANCE_AND_RIGHTS.md) · [DOCKER_DEPLOYMENT](DOCKER_DEPLOYMENT.md) · [DOMAIN_GLOSSARY](../DOMAIN_GLOSSARY.md) · [research/DOMAIN_IMPLICATIONS](../research/DOMAIN_IMPLICATIONS.md) · [DECISIONS](../DECISIONS.md)

**Markers:** **[A]** approved (cites D-xxx) · **[R]** recommendation awaiting owner approval (cites R-xx) · **[O]** open (cites OQ-xx). Everything not marked [A] in this document is a design recommendation. Owner sign-off is M03 acceptance criterion 4 (ROADMAP).

*2026-11-14 (M07-D, Bridge run 20261114-001; implemented and verified in isolation, not yet reviewed or deployed):* `BibliographicReference` (§5.2) and the `Citation` value object are implemented in the Sources area, as the table in §3 places them; §5.1 lists `Citation` among the shared value objects of `Domain/Common`, but it is built from a recorded reference, so it stays with it. They use the verification levels V, VA and RS as the research defines them. Values are kept verbatim; a citation is a value of its owner and names a recorded reference. The implementation defaults are in [M07D_DESIGN_VERIFICATION §4](../M07D_DESIGN_VERIFICATION.md#4-implementation-defaults); this design is otherwise unchanged.

*2026-11-14 (M07-E, Bridge run 20261114-002; implemented and verified in isolation, not yet reviewed or deployed):* `HistoricalDate` (§5.1, §6.10; in `Domain/Common`), `DateClaim` and `DatingHypothesis` (§5.3; in the Library area) are implemented for **works** only, with the events *composition* and *textual formation*; the other subjects and events of §6.10 are not modelled yet and are refused for works. A point spans one unit of its precision, a range at least two; termini have one open end; *unknown* has no years. A status other than *unassessed* needs its own citations. The claim's verification level is its own, independent of the cited references' levels, and only V and VA claims are displayable (I-04). A `Citation` now carries its position in its owner's list. The implementation defaults are in [M07E_DESIGN_VERIFICATION §4](../M07E_DESIGN_VERIFICATION.md#4-implementation-defaults); this design is otherwise unchanged.

*2026-11-14 (M07-F, Bridge run 20261114-003; implemented and verified in isolation, not yet reviewed or deployed; no wording approved):* `EditorialText` (§3, §5.3) is implemented in the Library area for **traditions** only; collection and work subjects wait for a feature that needs them. Its review status is *draft* or *reviewed*, with the review evidence (reviewer, review date, approval reference distinct from the authorization to record the text) required exactly for *reviewed*; a draft becomes reviewed only with byte-identical content, and a new wording is a new revision. I-17 is enforced in the read query, which loads only reviewed texts. The implementation defaults are in [M07F_DESIGN_VERIFICATION §4](../M07F_DESIGN_VERIFICATION.md#4-implementation-defaults); this design is otherwise unchanged.

*2026-11-15 (M07, Bridge run 20261115-001; implemented and verified in isolation, not yet reviewed or deployed):* the publication's `DateClaim`s (§5.3, §6.3) are implemented as a `PublicationDateClaim` in the Corpus area: a keyed record of its own that references the publication and holds one `DateClaim`, instead of value objects inside the `Publication` aggregate, so the imported publication is never rewritten by curation. Events: *translation* (claim event type T; only for a translation edition), *publication* and *revision* (both E); *digital input* is not modelled yet. Evidence is citations and/or a `SourceMetadataEvidence` value (dataset, URL, locator, verbatim value, retrieval time, optional SHA-256) for a fact read in a dataset's own metadata that no bibliographic reference states; at least one item is required (INT-02), and a dataset is accepted only when the publication's text comes from it. The "at least one citation" rule (I-04) still applies to `DatingHypothesis`. The Synodal date of §6.3 (1876, RS) is the one production claim; it is stored and, being RS, not displayed (no read route). Implementation defaults: [M07_ACCEPTANCE_REPORT §3.1](../M07_ACCEPTANCE_REPORT.md#31-publication-date-claims-implementation-defaults-pd1pd11); this design is otherwise unchanged.

*2026-11-21 (M08, Bridge run 20261120-004; implemented and verified in isolation, not yet reviewed or deployed):* the manuscript facts of a `Witness` (§5.5, LIB-11) are implemented in the Textual History area as two records, curated in `Curation/Library/witnesses.json` and recorded by `cli witnesses record`. **`WitnessHolding`** is the §5.5 `Holding`: institution, place, shelfmark (null when the cited source gives none), extent (*whole*, *part* or *fragment*; a whole holding excludes parts for the same witness), the source's contents statement verbatim (never coverage, §6.5), its own verification level and at least one citation of a recorded bibliographic reference. **`WitnessDateClaim`** is a `DateClaim` (§6.10) with event type `W` (witness production) for one witness: several claims may stand side by side when sources differ (01 has two), none is preferred, and each needs a citation that states the date. It is kept apart from `DatingHypothesis`: a manuscript's date is never a date of the work it carries. The display rule of §6.10 applies to both records (RS stored, never displayed), and a recorded value is never changed by a later record: a differing curated value is refused. `Witness` itself (identity) is unchanged; its identity text is immutable by design. `WitnessIdentifier`, scribal hands, archive links and `WitnessCoverage` remain unimplemented.

*2026-12-24 (M12.1, Bridge run 20261224-001, task 001; implemented in source and tested on isolated synthetic databases, not reviewed, not applied to a live database):* the Analysis area of §5.6 is implemented for the M11 results as plain entities in `Domain/Processing`, `Domain/Embeddings` and `Domain/Semantics`, persisted in the functional schemas of D-127 ([UNIFIED_DATABASE_SCHEMA](UNIFIED_DATABASE_SCHEMA.md)). See §5.6.

Example records in this document use **only facts recorded in the M02 research** (cited per row). Keys such as `ntvmr-p66-john` are **illustrative key formats**, not final identifiers. Nothing here authorizes ingestion: the M02 corpus is the target MVP scope (D-097), and each dataset still needs its rights record and authorizations (OQ-40–OQ-44).

**The domain concepts are kept in full; the software is kept simple** (D-091). Areas such as *Library* or *Corpus* are folders inside the five projects (D-085, D-086), not separate assemblies. Aggregates, tables and services are built only when a feature needs them (D-093); §5.8 gives the order.

---

## 1. Scope

This document defines the conceptual and logical domain model: concepts, aggregates, entities, value objects, invariants and relationships. Physical tables and indexes are in [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) and [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md). The five-project structure, the logical areas and the use cases are in [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md).

It covers Phase 1 (Christianity and Buddhism, [D-059](../DECISIONS.md#d-059)) and keeps the Phase 2 and 3 foundations ([D-061](../DECISIONS.md#d-061), RA-10) without modelling them in detail.

## 2. Principles that shape the model

| Principle | Consequence in the model | Basis |
|---|---|---|
| Work ≠ manuscript ≠ transcription ≠ edition ≠ translation | Separate concepts with separate identities. A transcription points to its witness; it is never the witness | [A] [D-063](../DECISIONS.md#d-063), TXH-01 |
| Absence is not removal; older is not original; transmission is not linear | Five attestation statuses, each with evidence. No genealogy, no "original reading" field | [A] [D-063](../DECISIONS.md#d-063), [D-072](../DECISIONS.md#d-072), TXH-03 |
| Rights belong to concrete datasets and editions | Rights evaluations attach to datasets and dataset versions, never to works | [A] [D-084](../DECISIONS.md#d-084), LIB-21 |
| Authentic text is never changed | Authoritative segment content (plain `text`, or `markup` where the source is structured) is stored once; every rendering, index, count and embedding is derived and regenerable | [A] [D-027](ARCHITECTURE_DECISIONS.md#d-027), [D-091](ARCHITECTURE_DECISIONS.md#d-091), INT-08 |
| Evidence first | Every claim (date, attribution, attestation, parallel) carries citations or dataset provenance. AI output is a separate kind of data | [A] [D-058](../DECISIONS.md#d-058), [D-072](../DECISIONS.md#d-072), [D-029](../DECISIONS.md#d-029) |
| Small aggregates, built when needed | No aggregate contains a whole work's text. Segment content is written in batches and read by paging queries. No repository per aggregate | [A] [D-079](ARCHITECTURE_DECISIONS.md#d-079), [D-088](ARCHITECTURE_DECISIONS.md#d-088), [D-091](ARCHITECTURE_DECISIONS.md#d-091), [D-093](ARCHITECTURE_DECISIONS.md#d-093) |
| Many translations per language | No uniqueness on (work, language) | [A] LIB-21 |

## 3. Core concepts and how each is modelled

Not every concept becomes a table or an aggregate. The table below gives the classification and the reason.

| Concept | Modelled as | Area | Why |
|---|---|---|---|
| Religion / Tradition | `Tradition` aggregate root (AR), with `Community` (branch) entities | Library | Small, curated. A community exists only inside its tradition |
| Canon | `Canon` AR with `CanonEntry` entities (work, canonical status, order, citation) | Library | Canonical status is relative to a canon (D-025). It lives on the entry, never on the work (LIB-04) |
| Collection | `Collection` AR with ordered `CollectionMember` entities; nesting by reference to a parent collection | Library | Organisational grouping (Nikāya, Āgama, New Testament as a collection). No authority claim |
| Work | `Work` AR: titles, language claims, tradition associations, attributions, canonical reference scheme | Library | Language- and version-independent identity (LIB-02) |
| Person | `Person` AR; roles appear where the person is used (attribution, contributor) | Library | One person, many roles (glossary §4) |
| Manuscript witness | `Witness` AR: identifiers, holdings, scribal hands, archive links | Library | Physical artefact catalogued like a work. Transcriptions (Corpus) and attestations (Textual History) reference it |
| Textual tradition | `TextualTradition` AR with sourced membership claims | Library | A witness belongs to zero or more traditions. Membership is a cited claim, not a genealogy |
| Dating hypothesis | `DatingHypothesis` AR (subject: work, collection or witness); `DateClaim` value objects on publications | Library / Corpus | Competing scholarly claims need their own lifecycle. Edition dates are bibliographic facts |
| Text edition | `Publication` AR (edition kinds) plus one `TextVersion` per work it contains | Corpus | An edition is a bibliographic object that spans works. The readable unit is "work W in publication P" |
| Digital transcription | `TextVersion` of kind *Transcription*, linked to exactly one `Witness` | Corpus | NTVMR and CNTR transcriptions of P66 are two text versions of one witness |
| Translation | `Translation` AR: a lineage grouping of translation editions | Corpus | Groups the editions and revisions of one translation (LIB-21) |
| Translation edition | `Publication` of kind *TranslationEdition* (plus a `TextVersion` per work) with basis, intermediate language, dates and a revision-of link | Corpus | Each edition has its own dates, basis and rights (LIB-21) |
| Text Version revision | `TextVersionRevision` AR: one imported state of a text version | Corpus | Re-imports, upstream updates, reproducibility (IMP-06) |
| Text segment | `Division`, `Segment` and `SegmentLocator` rows of a revision. A segment has plain `text`; segments with structured source content also have `jsonb` markup (D-091). Written in batches, **never loaded as an aggregate collection** | Corpus | Volume, immutability after import, paging reads |
| Passage | Value object: `PassageRange` (version + segment keys) or `LocusRange` (work + scheme + loci) | `Domain/Common` | A selection or a citation, not a stored thing |
| Passage alignment | `Alignment` AR (one alignment set between two revisions) with `AlignmentLink` entities. **Reference-based alignment is computed, not stored** | Corpus | Manual and source-provided alignments are small, explicit sets. Verse alignment is derivable from shared loci |
| Textual variant | `VariationUnit` AR with `Reading` entities; `ApparatusSource` AR with `Siglum` entities and declared coverage | Textual History | Variants come from apparatus data or a labelled derivation (TXH-07) |
| Historical attestation | `Attestation` AR (witness × locus range) with `AttestationEvidence` entities; `WitnessCoverage` AR | Textual History | Five statuses, each backed by evidence (D-063, D-072) |
| Source-attested parallel | `TextualRelation` AR with one or more `RelationEvidence` entities | Textual History | Evidence-supported parallels without assumed identity (D-071) |
| Scholarly hypothesis | `ScholarlyHypothesis` AR: an attributed, undated interpretive claim | Textual History | Keeps hypotheses (for example on textual formation) apart from observations (D-058) |
| Source / bibliographic reference | `SourceRepository` AR; `Dataset` AR with `DatasetVersion` and `SourceFile` entities; `BibliographicReference` AR; `Citation` value object | Sources | Every other area cites them |
| Licence / usage policy | `RightsEvaluation` (nine `UsageDecision` value objects) and `UsageAuthorization` (owner decisions) as entities of the `Dataset` aggregate; `UsagePolicy` domain service; a small verdict table recomputed synchronously | Sources | Per dataset version, nine uses, unknown ≠ granted (D-084, D-093, D-094) |
| Localized metadata | `LocalizedText` value-object collections owned by the entity they describe | Library | Three content types stay separate (L10N-08) |
| Editorial content | `EditorialText` AR (subject, language, sources, review status) | Library | Distinguishable, sourced, reviewed (D-051, LIB-19) |
| AI results | Separate aggregates in the Analysis area (§5.6) | Analysis | Never mixed with source-attested data (D-029, D-072) |

## 4. Logical areas (summary)

Areas are folders and namespaces inside the five projects (D-085, D-086; [ONION_CQRS_MODULES §3](ONION_CQRS_MODULES.md), **[R] R-31**). The "Uses" column is guidance for keeping domain types free of cycles; it is checked in code review, not enforced by a framework. Read-only joins across areas are allowed (D-090).

| Area | Owns | Uses |
|---|---|---|
| **Sources** | Repositories, datasets (versions, files, rights evaluations, usage authorizations), exclusions, bibliographic references | — |
| **Library** | Traditions, communities, canons, collections, works, persons, attributions, witnesses, textual traditions, dating hypotheses, reference schemes, versification mappings, localized metadata, editorial texts | Sources |
| **Corpus** | Publications, translations, text versions, revisions, divisions, segments, locators, alignments | Library, Sources |
| **Textual History** | Witness coverage, attestations, apparatus sources, variation units, textual relations (parallels), scholarly hypotheses | Corpus, Library, Sources |
| **Ingestion** | Import runs, validation findings (adapters live in Infrastructure) | Sources, Library, Corpus, Textual History |
| **Search** (M10) | Derived normalized forms and lexical indexes | Corpus, Library, Sources. **Not Analysis** (D-093) |
| **Analysis** (M11–M12) | Embedding configurations, embeddings, candidates, AI relationship results, explanations | Corpus, Library, Sources; Textual History only if needed |

## 5. Aggregates, entities and value objects

### 5.1 Shared value objects (`ReligionTexts.Domain/Common`)

| Value object | Content | Notes |
|---|---|---|
| `LanguageTag` | Validated BCP 47 tag, including script subtags (`grc`, `cop`, `pli`, `lzh-Hant`, `sa-Deva`, `pgd-Khar`, `uk`, `ru`, `en`) | Distinct languages never compare equal (`uk` ≠ `ru`, `el` ≠ `grc`). L10N-12 |
| `LocalizedText` | Language, value, origin (*source-provided*, *editorial*, *machine-translated*), optional citation | Fallback is a read concern (L10N-09) |
| `HistoricalDate` | Kind (*point*, *range*, *terminus post quem*, *terminus ante quem*, *unknown*), earliest and latest **astronomical years** (1 BCE = 0), precision (*year*, *decade*, *century*, *millennium*), circa flag, verbatim source expression | §6.10. R-07, R-30. No `DateTime` (DATA-12) |
| `DateClaim` | Event type, `HistoricalDate`, claim type, basis, status, verification level, citations | Used by `DatingHypothesis` and `Publication` |
| `Citation` | `BibliographicReferenceId` + locator (page, note, table) + optional short quotation | Quotations stay short (LICENSING_ASSESSMENT B7) |
| `ProvenanceRef` | One of: dataset version (+ locator inside it), citation, editorial (project-authored, with review status), import run | Every claim carries one (INT-02) |
| `WorkLocus` / `LocusRange` | Work, reference scheme, locus path (`John.7.53`), ordinal sort key; a range is two loci | Version-independent location (glossary *Work Locus*) |
| `PassageRange` | Text version key, start and end segment keys, optional reading layer | What the reader selects and what AI results cite |
| `SourceLocator` | Scheme or source label + the identifier exactly as the source gives it (`B04K8V12`, `43008012`, `T01n0026_p0582b08`, `para 105`) | Kept verbatim (DOMAIN_IMPLICATIONS §3.6) |
| `PhysicalLocator` | Page or folio, side, column, line, as the source gives them | IMP-11 |
| `ReadingLayer` | `base`, `firsthand`, `final`, `hand:<id>`, `editorial:<resp>` | §6.4 |
| `ContentDigest` | SHA-256 | Files and revision content |
| `ArchiveLink` | URL, institution, link kind, retrieval date | External only (D-066) |

### 5.2 Sources (provenance and rights)

| Aggregate root | Entities / value objects | Purpose |
|---|---|---|
| `SourceRepository` | `AccessRule` VOs (robots.txt rules, contact required, crawl delay, required headers; *open* or *satisfied*), `MaintainerRequest` entities | Institution or site (INTF NTVMR, eBible, CBETA, VRI on GitHub, GRETIL). Keeps technical access restrictions and maintainer requests apart from licences |
| `Dataset` | Identity, description, layers covered (printed edition, digital input, file), verbatim licence statement; **`DatasetVersion` entities** (version anchor: commit SHA, API release `2026R2`, `Last-Modified`, package date; retrieval time; `SourceFile` entities with storage key, SHA-256, size, media type, original name, URL); **`RightsEvaluation` entities** (nine `UsageDecision` VOs, `LicenceCondition` set, classification VS/CS/RC/EX/NS/IE, verbatim terms, evidence URLs, evaluator, dates, review date, supersedes); **`UsageAuthorization` entities** (use, status *pending* / *approved* / *refused*, basis, decision reference, evaluation it approves) | A distributable dataset ("NTVMR transcriptions", "SBLGNT text and apparatus", "eBible `engwebp`", "CBETA XML P5"). One aggregate, because a verdict needs the current evaluation and the authorizations together **[R] R-35** |
| `BibliographicReference` | Authors, title, container, year, pages, identifiers (DOI, URL), verification level (V / VA / RS) | Secondary scholarship and catalogues cited as evidence (Anālayo 2011; INTF *Liste*; NASSCAL; Bingenheimer catalogue) |

**Source exclusions** (D-076 blocklist: SuttaCentral, Bilara, mirrors) are a plain table of patterns with the decision reference; they need no aggregate.

**Domain service** `UsagePolicy`: computes the verdict for a dataset, a use and the deployment profile from the evaluation, the authorizations, maintainer requests and exclusions. Verdicts are stored in a small table, recomputed in the same transaction as any change (D-093). Details: [PROVENANCE_AND_RIGHTS §5](PROVENANCE_AND_RIGHTS.md).

### 5.3 Library

| Aggregate root | Entities / value objects | Notes |
|---|---|---|
| `Tradition` | `Community` entities (name, parent community), localized names and descriptions | Christianity, Buddhism (D-059). New traditions are data (LIB-01) |
| `Canon` | Community, localized name, `CanonEntry` entities (work, status: *canonical*, *deuterocanonical*, *apocryphal*, *pseudepigraphal*, *non-canonical*, *disputed*; order; citation) | Populated only for the canons the corpus needs (OQ-08, R-23) |
| `Collection` | Parent collection (optional), kind label, localized titles, ordered `CollectionMember` entities (work or sub-collection, order, label such as "MN 10" or "T 26 no. 98") | Majjhima Nikāya; Madhyama-āgama (T 26); New Testament; Nag Hammadi Codex II as a corpus |
| `Work` | Key, localized titles (primary, original-language, alternates), `LanguageClaim` VOs (language of composition, earliest attested language; each may be *unknown* or *disputed*, with citations), `TraditionAssociation` VOs (tradition, role), `Attribution` entities (person or *anonymous*, type: traditional / scholarly / self-attributed / disputed, citations), canonical reference scheme, `WorkForm` (*composed work*, *ancient version*), identity basis note (§6.8) | No canonical flag on the work (LIB-04). *Anonymous* is a sourced claim; *not recorded* is the absence of a claim (LIB-09) |
| `Person` | Localized names, kind (individual, group, institution), life dates (`HistoricalDate`), identifiers | Authors, translators, editors, scribes where named |
| `Witness` | Identifiers (siglum, INTF docID, GA number, catalogue IDs), kind (*papyrus*, *codex*, *palm leaf*, *birch bark*, *inscription*, …), `Holding` entities (institution, shelfmark, part description, leaf count), languages, contents overview (verbatim from the catalogue, with provenance), `ScribalHand` entities (hand label as used by transcriptions, description, optional dating via `DatingHypothesis`), `ArchiveLink` VOs | P66 has three holdings (Cologny, Dublin, Köln: CHRISTIAN_WITNESSES §2). Hands let a correction be dated separately from the manuscript, where scholarship provides a date |
| `TextualTradition` | Work, localized name, description, `TraditionMembership` entities (witness, citation, status) | Example: the Coptic and the Greek forms of the Gospel of Thomas as two traditions of one work (§6.8) |
| `DatingHypothesis` | Subject (exactly one of: work, collection, witness, scribal hand), `DateClaim` | Several per subject and event type (LIB-10) |
| `ReferenceScheme` | Key, localized level names, locus syntax (parser identifier), ordinal rules | `nt-verse` (OSIS-style `John.8.12`), `thomas-saying`, `vri-paragraph`, `taisho-line`, `pts-page` (§6.11) |
| `VersificationMapping` | Two schemes, `MappingEntry` entities (locus ↔ locus or range, kind: *equal*, *split*, *merge*, *shifted*), citation | LIB-08. Needed for Phase 2 versification; trivial in the Phase 1 Gospels checked so far (SOURCE_FORMAT_ANALYSIS §5) |
| `EditorialText` | Subject (tradition, collection, work), language, text, factual-claim citations, review status (*draft*, *reviewed*), AI-assisted flag | D-051, LIB-19 |

### 5.4 Corpus

| Aggregate root | Entities / value objects | Notes |
|---|---|---|
| `Publication` | Key, kind (*critical edition*, *textform edition*, *canonical-collection edition*, *diplomatic edition*, *transcription set*, *translation edition*), title as published, language, `Contributor` VOs (person, role: editor, translator, reviser, transcriber, digitizer), publisher, edition statement, `DateClaim` VOs (publication, translation completed, revision, digital input), `PublicationRelation` VOs (*revision of*, *reprint of*, *digitization of*, *derived from*), bibliographic identifiers (DOI, ISBN, URL), translation lineage (optional), `TranslationBasis` (for translation editions), base-text statement (for digital editions), status (*catalogued only*, *active*) | "SBLGNT (ed. M. W. Holmes, 2010)"; "Taishō Tripiṭaka (1924–1934)" and "CBETA digital edition (release 2026R2)" linked by *digitization of*; "PTS Majjhima Nikāya vol. I (ed. Trenckner 1888)" as *catalogued only* (locators, OQ-40) |
| `Translation` | Localized title, principal translators, target language, `derived from` (another translation) | Lineage grouping: World English Bible *derived from* American Standard Version (T-X1, T-X2). Built when a second edition of the same translation is first imported; until then *revision of* links between publications carry the history (D-093) |
| `TextVersion` | Key, work, publication, kind (*Edition*, *Transcription*, *Translation*), language tag, witness (required for transcriptions), textual tradition (optional), reference schemes used, completeness (*whole work*, *partial* with declared extent), curated default for its language (tie-breaker, OQ-17), editorial-apparatus notes (for example "saying titles are the translator's additions"), current published revision, status | The unit the reader, the version selector and the fallback policy operate on. **No uniqueness on (work, language)** (LIB-21) |
| `TextVersionRevision` | Text version, contributing dataset versions, import run, content schema version, segmentation method + version, default reading layer, transcription coverage (§6.5), character count with its layer and counting method (D-096), content digest, status (*importing*, *validated*, *published*, *superseded*, *rejected*), key crosswalk from the previous revision (built when a re-import first changes keys) | Content (divisions, segments, locators) is **attached to the revision but not part of the aggregate object graph** (§6.2, TEXT_STORAGE_STRATEGY §2) |
| `Alignment` | Side A revision, side B revision, origin (*source-provided*, *reference-based (materialized)*, *algorithmic*, *manual*), granularity (*section*, *segment*, *token*), method + version, provenance, review status, `AlignmentLink` entities (A ranges, B ranges, kind: *corresponds*, *partially corresponds*, *no counterpart*; certainty: *certain*, *probable*, *uncertain*; note; citations; source locators as given) | Order is not monotonic. One side may be empty (*no corresponding section*). n:m through several ranges per side (§6.9) |

**Revision content (not aggregates):** `Division` (hierarchy node: level, label, ordinal, parent, first and last segment sequence), `Segment` (segment key, sequence, division, `text`, optional `markup` for structured source content, empty-container flag; TEXT_STORAGE_STRATEGY §3), `SegmentLocator` (scheme or source label, locator as given, normalized locus, sort key). Written in EF Core batches by the checkpointed import workflow; immutable once the revision is validated. Reading layers other than the default are computed from `markup` in code when needed.

**Later (data model in P1, functionality later, D-073):** `Token` (derived or source-provided tokenization per segment and layer), `TokenAlignmentLink`, `MorphAnnotation` (from a licensed dataset, for example Coptic SCRIPTORIUM lemma and part of speech), `LexicalEntry` (from a licensed lexicon). Never LLM-generated as authoritative data (LIB-16, CAI-16). A separate Lexicon area may be proposed when TRA-04 is planned.

### 5.5 Textual History

| Aggregate root | Entities / value objects | Notes |
|---|---|---|
| `WitnessCoverage` | Witness, work, extant ranges (`LocusRange` list), original extent (*known ranges* or *unknown*), basis (catalogue statement, derived from transcription), citations | What survives, as opposed to what a transcription covers (§6.5) |
| `Attestation` | Witness, target (`LocusRange`, or a variation unit), resolved status (five values), **review state** (*provisional*, *confirmed*, *rejected*; D-095), conflict flag, resolution note, `AttestationEvidence` entities (observed status, finding kind *observation* or *inferred*, basis, evidence pointer, reading layer, derivation method + version, review state, provenance) | §6.6. Never AI-derived (D-072) |
| `ApparatusSource` | Publication or dataset, `Siglum` entities (siglum as printed, kind: *manuscript*, *printed edition*, *edition group*, *corrector*, *unresolved*; optional link to a witness or a publication; description; citation), coverage declaration (loci covered, *selective* or *exhaustive*) | SBLGNT apparatus; Taishō apparatus (via CBETA); BJT footnotes; VRI notes (DOMAIN_IMPLICATIONS §3.9) |
| `VariationUnit` | Work, anchor locus, lemma as printed (if any), `Reading` entities (reading text exactly as recorded, or a described reading with citation where the text is not ingestible; support: sigla or witnesses, each with reading layer), source (apparatus entry, or derivation method + version) | TXH-07. No reading is marked "original" |
| `TextualRelation` | Kind (*full parallel*, *partial parallel*, *untyped catalogue parallel*, *cross-reference*, *quotation*, *mention*, *retelling*), two endpoints (work, `LocusRange` or `PassageRange`), no direction, `RelationEvidence` entities (kind: *editorial apparatus note*, *catalogue cluster*, *scholarly table*, *study*; citation; dataset provenance; asserted type, if the evidence asserts one), optional section alignment, status | §6.8. Never AI-originated |
| `ScholarlyHypothesis` | Subject (work, locus range, variation unit, textual relation), kind (*textual formation*, *origin or placement*, *relationship*, *language*), editorial summary (language, review status), proponents, citations, status label with its own citation | H-X1, H-X2, H1 in HISTORICAL_CHRONOLOGY. Shown only as attributed hypotheses |

**Domain services:** `AttestationDerivation` (rules that turn transcription and coverage evidence into evidence items; versioned) and `AttestationResolver` (precedence rules, §6.6).

**Read models:** *Witnesses for a passage*, *Witness comparison for a passage and a layer*, *Tradition timeline*, *Attestation timeline* (future, TL-10).

### 5.6 Analysis and Search (outline only; designed in M10–M12)

- **Analysis:** `EmbeddingConfiguration` AR (model ID and version, dimension, unit strategy, input reading layer, distance metric); embeddings as bulk rows linked to a revision and a passage range; `AnalysisRun` AR; candidate pairs as bulk rows; `AnalysisRelationship` AR (type from the provisional taxonomy, coarse confidence, method, evidence passages, provenance, rights snapshot, review state, superseded flag); `Explanation` and `LocalizedExplanation` entities (D-049); epistemic-category statements (INT-05, RA-10).
- **Why separate from `TextualRelation`:** the glossary (§4) suggested one shared relationship core. This model keeps two aggregates with shared value objects instead. Their invariants differ (scholarly evidence against model provenance), their lifecycles differ (reviewed records against superseded runs), and a shared table invites accidental mixing in queries (RDR-25, D-072). A read model shows both, each with its origin.
- **Implemented in M12.1 (2026-12-24, D-127; in source, not applied):** the outline above as it exists for the M11 results. Plain entities without behaviour (D-091), records written only by the transfer and read only by the reader:
  - *Processing:* `AnalysisInputRevision` (a revision admitted to analysis, with its content digest and segment count), `AnalysisInputAuthorization` (the approved usage authorization per use), `AnalysisUnit` (one canonical segment of an admitted revision; **the outline's "passage range" is not a unit but a `ContextSpan`**), `AnalysisRun` (kind, status, subject, counts, parameters), `AnalysisImport`.
  - *Embeddings:* `EncodingConfig` (the outline's `EmbeddingConfiguration`: model repository and revision, dimension, unit kind, input form, prompt, pooling, normalization, precision), `SegmentEmbedding` and `ContextEmbedding` (`float[]`, length = dimension), `RetrievalMethod`, `SimilarityCandidate` (the outline's candidate pairs), `SimilarityCandidateSource`, `SegmentNeighbor`, `SpanNeighborhood`.
  - *Semantics:* `ContextMethod`, `ContextSpan` and `ContextSpanMember` (ordered references to consecutive segments of one revision), `UnitContext`, `ClassifierConfig`, `PairJudgment` (NLI probabilities for a premise — the verse or its context span — and a hypothesis), `RelationMethod`, `ContextCandidate`, `PassageRelation` (similar or opposite, rank 1–3, evidence) and `RelationSource`.
  - **Not implemented:** the full `AnalysisRelationship` aggregate (taxonomy type, review state, superseding), `Explanation`/`LocalizedExplanation`, epistemic statements, speaker verification, B3 statements and citations (D-128–D-138, planned). `PassageRelation` is M11's AI suggestion, labelled as such by the reader; it is not a reviewed relationship.
  - **Invariants enforced by the database:** a unit is its segment's (`segment_id`, `revision_id`); a span's members belong to the span's revision; a vector has its configuration's dimension and unit kind and only finite elements; every result has a run of the matching kind; nothing that has analysis can be deleted (RESTRICT); no text copy, only input hashes.
- **Search:** derived normalized forms and lexical indexes built from segment text; search strategies behind application abstractions (SRCH-12). No authoritative data. **Lexical search does not depend on Analysis** (D-093).

### 5.7 Ingestion

`ImportRun` AR: dataset version, adapter ID and version, configuration, status, checkpoint, produced revisions, `ValidationFinding` entities (severity, code, location, message), timings. Adapters are Infrastructure code (one per source family, IMP-01). The checkpointed, idempotent import workflow is described in [TEXT_STORAGE_STRATEGY §9](TEXT_STORAGE_STRATEGY.md) and [ONION_CQRS_MODULES §7](ONION_CQRS_MODULES.md).

### 5.8 Implementation phasing [A] D-093

The model above is the target. Aggregates, tables and handlers are created when the first feature needs them:

| When | Built | Waits |
|---|---|---|
| **M07** (database foundation) and the first vertical slice | `Tradition`, `Collection`, `Work`, `ReferenceScheme`, `Publication`, `TextVersion`, `TextVersionRevision` with plain segments and locators; `Dataset` with rights evaluations, authorizations and verdicts; `BibliographicReference`; `DatingHypothesis` for works | Everything below |
| **M08** (imports) | `ImportRun` and the job table; `DatasetVersion` and files; segment `markup`; `Witness`; `WitnessCoverage`; `Attestation`; `TextualRelation` and `Alignment` (MN 10 ↔ MA 98); revision coverage | Apparatus, variants, hypotheses until their data is imported |
| **With the data that needs them** | `ApparatusSource`, `VariationUnit`, `TextualTradition`, `Translation` lineage, `Canon`, `ScholarlyHypothesis`, `VersificationMapping`, `EditorialText`, key crosswalks | — |
| **M10, M11–M12** | Search data; Analysis aggregates | — |

<a id="6-key-modelling-decisions-explained-1"></a>

## 6. Key modelling decisions explained

### 6.1 Work identity and granularity (OQ-07) — [R] R-23

- A **work** is the independently cited literary unit: a Gospel, a sutta, an Āgama sūtra, a Mahāyāna sūtra. Larger units (New Testament, Majjhima Nikāya, Madhyama-āgama T 26, Nag Hammadi Codex II) are **collections**. Collections nest.
- Psalms, the Dhammapada and Mishnah tractates (OQ-07 test cases) are works too. Their inner units (psalm, vagga, chapter) are divisions.
- A work never depends on a language or a version: MN 10 is one work with the VRI edition, a catalogued PTS edition and the Ṭhānissaro translation as its text versions or publications.
- **Ancient versions treated as their own work** (`WorkForm = ancient version`): MA 98 is a Chinese work translated from a lost Indic original transmitted by another school (BUDDHIST_PARALLELS §1). Its *earliest attested language* is Classical Chinese and its *language of composition* is recorded as *unknown (Indic source not extant)*. The translation event (T 26 translated 397–398 CE, HISTORICAL_CHRONOLOGY T1) is a `DatingHypothesis` of event type *Translation* on the **collection** T 26, not on MN 10 and not on any modern text version.

### 6.2 One `TextVersion` concept for editions, transcriptions and translations

- The reader, the version selector, the fallback policy (D-039), character counts and search all operate on "a readable text of a work". Three separate roots would triplicate that behaviour.
- Kind-specific rules are invariants: a *Transcription* must reference exactly one witness; a *Translation* must state a basis (which may be explicitly *unknown*); an *Edition* states its edition kind through its publication.
- The UI and the API always expose the kind, so a transcription is never shown as the manuscript and an edition never as a manuscript (TXH-01).
- **Content is not inside the aggregate.** A `TextVersionRevision` holds metadata and invariants. Its segments are written in EF Core batches by the checkpointed import workflow, and read through paging queries (D-091, D-093). The revision enforces content invariants at validation time (unique segment keys, contiguous sequences, every segment in a division, schema version known). After validation the content is immutable, so no in-memory aggregate has to guard it later.

### 6.3 Publications, translations and revision history (LIB-21)

```
Translation (lineage)  ──<  Publication (translation edition)  ──<  TextVersion (one per work)  ──<  TextVersionRevision (one per acquired state)
                                   │ revision of / derived from
                                   ▼
                              Publication (earlier edition)
```

| Level | Question it answers | Example (from M02) |
|---|---|---|
| `Translation` | Which intellectual translation is this? | "World English Bible", derived from "American Standard Version (1901)" (T-X1, T-X2) |
| `Publication` (translation edition) | Which published state, by whom, when, from which basis? | Ṭhānissaro MN 10: ©1995; Access to Insight edition ©2008, "last revised … 30 November 2013"; a possibly newer dhammatalks.org version (DOMAIN_IMPLICATIONS §2). **One publication per identified state**, linked by *revision of* |
| `TextVersion` | The text of one work in that publication | "WEB — John" |
| `TextVersionRevision` | Which acquired data state did we import? | eBible `engwebp_usfx.zip`, source files dated 2026-10-22, SHA-256 recorded |

**Rule [R]:** when the publisher identifies a new edition or revision (a new date or edition statement), register a new `Publication`. When only the digital package changes (eBible rebuilds), import a new `TextVersionRevision` of the same text version. The curator records the choice, with the upstream evidence.

**Translation basis** (`TranslationBasis` VO on the translation edition): basis kind (*publication or text version*, *textual tradition*, *another translation* (indirect), *unknown*), target reference, intermediate language for indirect translations, citation, certainty. The Russian "SV" MN 10 example (Pali → English by Ñāṇamoli & Bodhi → Russian) is representable as an indirect translation even though that source is excluded by D-076 (LIB-21 acceptance 2).

**Dates:** translation completed, publication and revision dates are `DateClaim` VOs on the publication, kept separate (LIB-21). Kulish/Puluj: translation completed 1905 (package metadata, V). Synodal: 1876, verification level RS, so not displayable until confirmed (§6.10).

### 6.4 Reading layers and corrections

- **Segment storage** (TEXT_STORAGE_STRATEGY §3, D-091, **[R] R-34**): ordinary segments store their authentic text in `text`. Segments whose source has inline structure also store `markup` (`jsonb`), which is then authoritative. Markup records text runs exactly as extracted, plus nodes for alternatives (`app` with readings per hand), gaps (reason, unit, extent), supplied text, unclear text, abbreviations (nomina sacra), milestones (page, column and line breaks), notes, editorial signs (SBLGNT `⟦ ⟧`) and editorial punctuation (CBETA). For these segments `text` is the deterministic rendering of the revision's default reading layer.
- **Reading layers** are views of that content:
  - `base`: the only layer of a single-layer source (most editions and translations);
  - `firsthand`: every alternative resolved to the original scribe's reading;
  - `final`: every alternative resolved to the last recorded correction;
  - `hand:<id>`: resolved up to a named hand (for example `corrector2`), computed when needed;
  - `editorial:<resp>`: editorial layers of digital editions, for example CBETA corrections 【CB】 against the Taishō base 【大】. These are **editorial corrections, not scribal ones**, and the layer kind says so.
- **Plain text of other layers** (supplied text excluded) is computed from `markup` in code when a comparison or a layer switch needs it. It is not stored until a measured need appears (D-093). Every comparison, count and AI input names its layer (TEXTUAL_VARIANTS_CASE_STUDIES §2.2). Character counts belong to a revision and a layer and include the displayed whitespace and punctuation (D-096).
- **Hands are dated separately.** A correction's date is never assumed to be the manuscript's production date. If scholarship dates a hand, the `ScribalHand` has its own `DatingHypothesis`; otherwise its date is *unknown*.

### 6.5 Coverage: three different things

The M02 data shows that "coverage" mixes three facts that must stay apart:

| Concept | Owner | Example | Effect on attestation |
|---|---|---|---|
| **Transcription coverage**: which loci the digital transcription covers | `TextVersionRevision` (Corpus) | NTVMR returns a "no data" placeholder (`<gap reason=""/>`) for loci without a published transcription (SOURCE_FORMAT_ANALYSIS §2). 032 (W) has no published NTVMR John transcription | Outside transcription coverage → *insufficient evidence*, never *absent* |
| **Extant coverage**: which parts of the work survive in the witness | `WitnessCoverage` (Textual History) | P45: INTF content list gives Mark only up to 12:28 (CHRISTIAN_VARIANTS §3.1) | Outside extant coverage → *outside manuscript coverage* |
| **Original extent**: what the witness is thought to have contained | `WitnessCoverage` | P45 originally containing Mark 16 is a reconstruction, not observable | Usually *unknown*; shown as "original extent unknown" (OQ-36) |

A "no data" placeholder is **never** stored as a segment. An empty verse container that the source does transcribe (P66 7:53) **is** stored as a segment with the empty-container flag, because it is evidence.

### 6.6 Attestation and precedence rules (OQ-36) — [R] R-25

**Granularity.** The standard target is a leaf locus of the work's canonical scheme (`John.7.53`), derived automatically for every witness with a transcription. A **range target** (`John.7.53–John.8.11`) is allowed when the evidence itself is range-level (a codicological citation, an apparatus entry). Range summaries for display are computed (§9 scenario F): if all loci share one status, that status is shown; otherwise the breakdown is shown. **No sixth status is ever invented.**

**Evidence items.** Each item records what one source shows: observed status, basis, pointer (revision + segment keys + layer; or dataset version + source locator, such as "NTVMR page ID 480"; or a citation), the derivation rule and its version, and a review state.

**Derivation rules (versioned):**

| Observed status | Required basis |
|---|---|
| *Present in surviving text* | A transcribed segment at the locus has witness text in the stated layer (supplied text does not count) |
| *Absent where corresponding text survives* | The transcription has the locus as an empty container, with no gap markup, **and** the neighbouring loci are on the same physical page or column with continuous text; **or** a source code that states absence (CNTR `-`); **or** a cited scholarly source |
| *Physically missing or damaged* | Gap markup with reason *lacuna* or *illegible* covering the locus; **or** a catalogue or cited codicological statement that material is lost at this place. Example: 02 has no text between John 6:50 and 8:52, and 04 none for 7:52–8:12; lost leaves are reported in the literature (CHRISTIAN_VARIANTS §2.1). A mere absence of transcribed text is not enough |
| *Outside manuscript coverage* | The locus lies outside the witness's extant coverage record |
| *Insufficient evidence* | Anything else, including "no data" placeholders, missing transcriptions and unresolved conflicts. This is the default |

**Resolution (precedence):**
1. AI output is never evidence. There is no AI basis in the type system (D-072, TXH-02).
2. If all evidence items agree, that is the resolved status.
3. If items disagree, the resolved status is *insufficient evidence* with a **conflict** flag, and every item stays visible. A curated resolution may override this only with a citation to scholarly evidence and a reviewer (D-072).
4. **Status and review state are separate** (D-095). An **inferred** finding (derived by a rule, for example absence from empty containers plus page context, or coverage derived from a transcription) is **provisional** until a reviewer confirms it (TEXTUAL_VARIANTS_CASE_STUDIES §2.4); it keeps its status and is labelled *provisional*. A direct source statement (transcribed text, lacuna markup, CNTR `-`, an NTVMR "no data" response, an apparatus entry) is an **observation** and is not provisional (**[R] R-38**). Rejected findings are hidden but kept. *Insufficient evidence* remains an evidence outcome, never a review state.
5. A witness without any attestation record shows "no attestation data" (*insufficient evidence*), never *absent*. An absent apparatus note is never agreement (D-072).

### 6.7 Variants, apparatus and sigla

- An apparatus is a sourced dataset with its own licence (`ApparatusSource`). Its sigla are defined per source: they may denote a manuscript (linked to a `Witness`), a printed edition (linked to a `Publication`, catalogued only if the edition is not ingestible, for example NA28), an edition group (Taishō 【宋】【元】【明】), or a corrector.
- **Edition sigla are not witnesses** (DOMAIN_IMPLICATIONS §3.2). BJT *syā*, *sī.1* and Taishō 【宋】 are `Siglum` records, not `Witness` records, unless a physical manuscript record is established and cited.
- **Coverage is declared per apparatus**: a selective apparatus never implies agreement through silence.
- Readings support both apparatus-sourced variants (SBLGNT at 8:12: "NA28 RP against WH Treg") and witness-level readings derived from aligned transcriptions with a named method and layer (TXH-07).
- Edition-level differences whose text cannot be ingested (MN 10 truths section short in PTS and BJT, expanded in VRI: E1) are recorded as a variation unit whose non-ingestible readings are **described with a citation** (Anālayo 2011, vol. 1: 90 n. 328), not quoted.

### 6.8 Parallels and work identity (OQ-35, D-071) — [R] R-24

- **Default:** corresponding discourses transmitted independently are **separate works** linked by a `TextualRelation`. MN 10 and MA 98 are two works (DOMAIN_IMPLICATIONS §3.1).
- **One work with several textual traditions** only where scholarship treats the texts as the same work. The Gospel of Thomas in Coptic (NHC II) and its Greek fragments (P.Oxy. 654 and others) are one work with two textual traditions (CHRISTIAN_WITNESSES §4). The `Work` records the basis of this identity decision with a citation.
- **Relation type comes from evidence.** Each evidence item may assert a type. For MN 10 ↔ MA 98: Anālayo & Bucknell assert *full*; the Bingenheimer cluster asserts membership without a type; the Taishō note "～M. 10." is an editorial apparatus note. The relation's displayed type is the type asserted by its evidence. Conflicting assertions are shown, not resolved silently.
- **No direction** is stored or implied. Neither text is derived from the other (D-071, TEXTUAL_VARIANTS_CASE_STUDIES §3.6).
- **Missing sections in parallels are not attestation statuses.** Attestation concerns a witness of the *same* work. A section of MN 10 without a counterpart in MA 98 is an alignment link of kind *no counterpart* (§6.9).
- Parallel clusters (Bingenheimer) are recorded as evidence on pairwise relations. A cluster is **not** turned into transitive relations, because members can be partial parallels (BUDDHIST_PARALLELS §1).

### 6.9 Alignment

| Situation | Mechanism | Stored? |
|---|---|---|
| Versions share the work's canonical scheme (Gospel witnesses, editions, eBible translations; Thomas by saying) | Join on normalized loci in `SegmentLocator`; versification mapping where schemes differ | **No.** Computed by indexed queries (TEXT_STORAGE_STRATEGY §6) |
| Section-level manual correspondence (MN 10 VRI ↔ MA 98 CBETA, BUDDHIST_PARALLELS §3.2) | `Alignment` (origin *manual*, granularity *section*, review status *draft*) | Yes |
| Translation with derived segmentation (Ṭhānissaro HTML ↔ VRI) | `Alignment` (origin *manual* or *algorithmic*, method recorded) | Yes |
| Source-provided alignment dataset | `Alignment` (origin *source-provided*, dataset provenance) | Yes |
| Token-level (TRA-03, later) | Token alignment sets | Yes (later) |

A version with neither shared loci nor an alignment is shown as *not aligned* (IMP-10, RDR-08).

### 6.10 Historical dates and hypotheses (OQ-10) — [R] R-07, R-30

- `HistoricalDate` stores astronomical years: 200 CE = 200; 1 BCE = 0; 100 BCE = −99. Display converts to BCE/CE with no year zero (TL-02).
- The **verbatim source expression** is kept ("III (A)", "fl. circa 450 BCE", "1960s–1970s", "BE 2537–2542"). The displayed date never claims more precision than the source.
- `DateClaim` = event type (*composition* C, *textual formation* H, *witness production* W, *translation* T, *edition or digital input* E, *canonization*), date, claim type (*traditional*, *scholarly*, *catalogue*, *bibliographic*), basis (*palaeographic*, *radiocarbon*, *colophon*, *internal evidence*, *citation by later authors*, *catalogue statement*, *traditional account*, *other*), status (*widely held*, *minority view*, *disputed*, *unassessed*, each label with its own citation), **verification level** (V, VA, RS from M02), citations.
- **Display eligibility:** claims at verification level RS are stored but **not displayed** until confirmed from a reference work (HISTORICAL_CHRONOLOGY §5 for the Gospel composition dates).
- Event types are validated against subjects: W only for witnesses and hands; C and H for works and collections; T for works or collections that are ancient versions, and for translation publications; E for publications.
- **Undated** subjects have no claim. The timeline lists them as *undated* (TL-01).

### 6.11 Identifiers (OQ-09) — [R] R-27

| Identifier | Format (illustrative) | Stability |
|---|---|---|
| Work key | `john`, `thomas`, `mn10`, `ma98` | Immutable |
| Text version key | `sblgnt-john`, `ntvmr-p66-john`, `cntr-p66-john`, `vri-mn10`, `cbeta-ma98`, `web-john` | Immutable |
| Segment key | Derived from the source locator: `John.8.12`; `saying.77`; `p105.1` (VRI paragraph 105, sentence 1 by a recorded segmentation method); `0582b08` (Taishō line) | Stable across re-imports of the same segmentation method |
| Stable segment identifier | `{versionKey}:{segmentKey}`, for example `sblgnt-john:John.8.12` | Public, used in URLs and citations |
| Work locus | `{workKey}:{scheme}:{path}`, for example `john:nt-verse:John.8.12` | Public, version-independent |
| Database keys | UUIDv7 for aggregates; `bigint` for high-volume rows **[O] OQ-48** | Never public (LIB-07) |

- **Source locators are kept verbatim** next to normalized loci (NTVMR uses both `B04K8V12` and `John.8.12`; CNTR `43008012`; USFX `JHN.8.12`).
- **Derived segmentation** (Pali and Chinese have no sentence-level IDs) records its method and version. Changing the method creates a new revision **with a key crosswalk**, so existing links resolve (LIB-07). The crosswalk is built when a re-import first changes keys (D-093). No SuttaCentral scheme is used (D-076).

## 7. Domain invariants (consolidated)

| # | Aggregate | Invariant |
|---|---|---|
| I-01 | Work | Key unique and immutable; at least one title; no canonical-status field; attributions have a type and a citation (except *anonymous* claims, which still cite a source) |
| I-02 | Canon | Each work appears at most once per canon; status ∈ the six LIB-04 values |
| I-03 | Witness | At least one identifier; holdings and contents carry provenance |
| I-04 | DatingHypothesis | Exactly one subject; earliest ≤ latest; event type valid for the subject kind; at least one citation; RS claims are not displayable |
| I-05 | TextVersion | Key unique and immutable; valid BCP 47 language; *Transcription* ⇒ exactly one witness; *Translation* ⇒ a basis (possibly *unknown*); no uniqueness on (work, language) |
| I-06 | TextVersion | Can be published only with a validated revision **and** a storage verdict of *allowed* for every contributing dataset; it is readable only where the reading verdict of the deployment profile is *allowed* (D-084, D-094, IMP-03) |
| I-07 | TextVersionRevision | At most one *published* revision per text version; content immutable after validation; segment keys unique; sequence contiguous; a key crosswalk exists whenever keys differ from the previous revision |
| I-08 | Segment content | Authentic text (`text` of plain segments, text runs in `markup`) is byte-identical to extraction (no Unicode normalization); the `text` of a structured segment is only ever regenerated from its markup; "no data" placeholders never become segments; supplied text is marked and excluded from evidence comparisons |
| I-09 | Attestation | Status ∈ five values; review state separate from status; inferred findings are *provisional* until reviewed (D-095); ≥ 1 evidence item; no AI basis; disagreeing items resolve to *insufficient evidence* unless a cited, reviewed resolution exists |
| I-10 | Attestation | *Absent* needs continuous-text or explicit-absence evidence; *physically missing* needs gap markup or a cited loss of material; *outside coverage* needs a coverage record |
| I-11 | VariationUnit | Every reading has a source (apparatus entry) or a labelled derivation method; support names a layer for witnesses with corrections; no "original" flag |
| I-12 | TextualRelation | Two distinct endpoints; unordered; ≥ 1 evidence item; never AI-originated; type taken from evidence or *untyped* |
| I-13 | Alignment | Both sides are revisions of existing text versions; link ranges resolve inside their revisions; a *no counterpart* link has exactly one empty side; origin and method recorded |
| I-14 | Dataset (rights evaluation) | All nine uses have an explicit decision (*unknown* is allowed, missing is not); verbatim terms with URL and date; immutable once superseded (D-084, D-094) |
| I-15 | Dataset (usage authorization) | *Approved* requires a basis and a decision reference; it is bound to the evaluation it approves; verdicts are recomputed in the same transaction (D-093) |
| I-16 | Dataset | A dataset matching a source exclusion cannot get an *approved* authorization for any use (D-076) |
| I-17 | EditorialText | Draft texts are never served as approved content; factual claims cite sources |

## 8. Conceptual ER diagrams

### 8.1 Library, Corpus and Sources

```mermaid
erDiagram
    TRADITION ||--o{ COMMUNITY : "has branches"
    COMMUNITY ||--o{ CANON : "recognizes"
    CANON ||--o{ CANON_ENTRY : "lists"
    WORK ||--o{ CANON_ENTRY : "status relative to canon"
    COLLECTION ||--o{ COLLECTION_MEMBER : "orders"
    WORK ||--o{ COLLECTION_MEMBER : "member of"
    WORK ||--o{ ATTRIBUTION : "claims about authorship"
    PERSON ||--o{ ATTRIBUTION : "claimed as author"
    WORK ||--o{ DATING_HYPOTHESIS : "dated by"
    WITNESS ||--o{ DATING_HYPOTHESIS : "dated by"
    WORK ||--o{ TEXTUAL_TRADITION : "transmitted in"
    TEXTUAL_TRADITION }o--o{ WITNESS : "membership claim"
    REFERENCE_SCHEME ||--o{ WORK : "canonical scheme of"
    WORK ||--o{ TEXT_VERSION : "realized as"
    PUBLICATION ||--o{ TEXT_VERSION : "contains"
    TRANSLATION |o--o{ PUBLICATION : "edition of"
    PUBLICATION |o--o{ PUBLICATION : "revision or digitization of"
    PERSON ||--o{ CONTRIBUTOR : "acts as"
    PUBLICATION ||--o{ CONTRIBUTOR : "credits"
    WITNESS |o--o{ TEXT_VERSION : "transcribed by"
    TEXT_VERSION ||--o{ REVISION : "imported as"
    REVISION ||--o{ DIVISION : "structured by"
    DIVISION ||--o{ SEGMENT : "contains"
    SEGMENT ||--o{ SEGMENT_LOCATOR : "cited as"
    REFERENCE_SCHEME ||--o{ SEGMENT_LOCATOR : "defines loci of"
    REVISION ||--o{ ALIGNMENT : "side A or B"
    ALIGNMENT ||--o{ ALIGNMENT_LINK : "maps"
    SOURCE_REPOSITORY ||--o{ DATASET : "publishes"
    DATASET ||--o{ DATASET_VERSION : "released as"
    DATASET_VERSION ||--o{ SOURCE_FILE : "stored as"
    DATASET_VERSION ||--o{ REVISION : "source of"
    DATASET ||--o{ RIGHTS_EVALUATION : "evaluated by"
    DATASET ||--o{ USAGE_AUTHORIZATION : "owner decision per use"
```

### 8.2 Textual History

```mermaid
erDiagram
    WITNESS ||--o{ WITNESS_COVERAGE : "extant coverage per work"
    WITNESS ||--o{ ATTESTATION : "attests"
    WORK ||--o{ ATTESTATION : "locus range of"
    ATTESTATION ||--|{ ATTESTATION_EVIDENCE : "supported by"
    REVISION ||--o{ ATTESTATION_EVIDENCE : "transcription evidence"
    BIBLIOGRAPHIC_REFERENCE ||--o{ ATTESTATION_EVIDENCE : "scholarly evidence"
    APPARATUS_SOURCE ||--o{ SIGLUM : "defines"
    SIGLUM }o--o| WITNESS : "may denote"
    SIGLUM }o--o| PUBLICATION : "may denote"
    APPARATUS_SOURCE ||--o{ VARIATION_UNIT : "records"
    WORK ||--o{ VARIATION_UNIT : "varies at"
    VARIATION_UNIT ||--|{ READING : "has"
    READING }o--o{ SIGLUM : "supported by (with layer)"
    WORK ||--o{ TEXTUAL_RELATION : "endpoint"
    TEXTUAL_RELATION ||--|{ RELATION_EVIDENCE : "supported by"
    BIBLIOGRAPHIC_REFERENCE ||--o{ RELATION_EVIDENCE : "cited in"
    TEXTUAL_RELATION |o--o| ALIGNMENT : "section correspondences"
    SCHOLARLY_HYPOTHESIS }o--o{ BIBLIOGRAPHIC_REFERENCE : "attributed to"
```

## 9. Validation against the M02 scenarios

### Scenario A — John 7:53–8:11 in P66, P75, 01, 03 and 05

**Records.**
- `Work john` (scheme `nt-verse`) in collection *New Testament*.
- `Witness` records P66 (INTF docID 10066), P75 (10075), 01 (20001), 03 (20003), 05 (20005), each with holdings and a `DatingHypothesis` of claim type *catalogue* (INTF *Liste*: P66 and P75 "III (A)", 200–225; 01 and 03 "IV", 300–399; 05 "V", 400–499; CHRISTIAN_WITNESSES §2). Their provenance is the NTVMR metadata dataset, which is RC (C2): only cited facts are recorded until the INTF clarifies (OQ-43).
- `TextVersion` per witness, kind *Transcription*: `ntvmr-p66-john` … `ntvmr-05-john`, plus `cntr-p66-john` and `cntr-p75-john` as independent cross-checks.
- `TextVersionRevision` per acquired NTVMR response (raw TEI and SHA-256 stored), with transcription coverage (verified for John 7:52–8:12 in all five; John 7–8 complete for P66, INITIAL_CORPUS IC-C1).

**Segments.** In `ntvmr-p66-john`, 7:52 has content (first hand plus one correction, Scenario B); 7:53 and 8:1–8:11 exist as **empty containers**; 8:12 has content. Locators keep the source label as given (`B04K8V12` or `John.8.12`) and the normalized locus.

**Attestations for the target `John.7.53–John.8.11`** (summarized per witness; stored per locus):

| Witness | Resolved status | Evidence items |
|---|---|---|
| P66 | *Absent where corresponding text survives* | (1) NTVMR: empty containers; the end of 7:52 and 8:12 are on the same page (page ID 480), no gap markup; rule `continuous-page-context v1`: an **inferred** finding, *provisional* until reviewed (D-095). (2) CNTR: lines `43007053`–`43008011` coded `-`: an **observation** stated by the source |
| P75 | *Absent where corresponding text survives* | (1) NTVMR: empty containers between 7:52 and 8:12 with text. (2) CNTR: `-`, no page-break code between 7:52 and 8:12 |
| 01 (ℵ) | *Absent where corresponding text survives* | NTVMR: 7:52 and 8:12 on the same page (page ID 1050), empty containers |
| 03 (B) | *Absent where corresponding text survives* | NTVMR: same page (page ID 1300), empty containers |
| 05 (D) | *Present in surviving text* | NTVMR: text at 7:53 and 8:1–8:11 (Greek pages 2680–2700); the reading differs from SBLGNT (`επορευθησαν` against `ἐπορεύθη`) |
| 02 (A), 04 (C) *(outside the five, shown for contrast)* | *Physically missing or damaged* | 02: text ends at 6:50 and resumes at 8:52. 04: no transcribed text for 7:52–8:12, text resumes at 8:34 (the exact start of the gap was not determined). Plus a cited codicological statement of lost material. The content of the lost leaves is not observable |
| 032 (W), 019 (L) | *Insufficient evidence* | No published NTVMR transcription of John (evidence: "no data" response) |
| P45 (Mark 16, for the fifth status) | *Outside manuscript coverage*, original extent unknown | `WitnessCoverage` from the INTF content list (Mark to 12:28) |

**Editions and translations are not witnesses.** SBLGNT prints the passage inside `⟦ ⟧`: an editorial sign in its content, shown as the editors' judgment. RP2018 prints it. WEB prints it with a translators' note; Synodal and Kulish/Puluj print it without a note (CHRISTIAN_VARIANTS §2.2). They appear in the *Original text* and *Translations* sections, not as attestations.

**Result:** all five statuses are representable with their evidence; absence is never recorded as removal; the evidence pointers resolve to stored transcription data or citations.

### Scenario B — Original-scribe reading and later correction

**P66, John 7:52** (CHRISTIAN_VARIANTS §5.4): the first hand reads `εκ της γαλιλαιας ο προφητης`; a corrector changed it to `προφητης εκ της γαλιλαιας`. The NTVMR `<app>` wraps several words and changes their order.

The segment is structured, so it has `markup` with one `app` node (structure illustrative, surrounding text elided); its `text` holds the default-layer rendering:

```json
[
  { "t": "text", "v": "…" },
  { "t": "app", "readings": [
      { "layer": "firsthand", "hand": "firsthand", "content": [ { "t": "text", "v": "εκ της γαλιλαιας ο προφητης" } ] },
      { "layer": "hand:corrector", "hand": "corrector", "content": [ { "t": "text", "v": "προφητης εκ της γαλιλαιας" } ] }
  ]},
  { "t": "text", "v": "…" }
]
```

- **Identifiability:** the original scribe's reading is the `firsthand` reading; the correction is identified by its hand label as the source gives it (`corrector`, `corrector2`). CNTR's `x{…}` (uncorrected original) maps to the same `firsthand` layer, so the two transcriptions can be compared layer by layer.
- **Layers:** `firsthand` and `final` plain texts are computed from the markup when a comparison needs them. Comparisons state the layer: with first-hand readings, P66 and 01 differ at three places in 8:12; with the recorded corrections applied they are identical (TEXTUAL_VARIANTS_CASE_STUDIES §2.2).
- **Variation unit** at John 7:52 (word order): readings `εκ της γαλιλαιας ο προφητης` (P66, layer *firsthand*), `προφητης εκ της γαλιλαιας` (P66, layer *corrector*; 01), `εκ της γαλειλαιας προφητης` (03). Source: derivation from aligned NTVMR transcriptions (method and version recorded); plus the SBLGNT apparatus entry, which lists editions (WH Treg NA28 against RP) through edition sigla.
- **Dating:** the `ScribalHand` *corrector* of P66 has no date unless scholarship provides one. The correction is never dated to 200–225 by default.
- **Editorial corrections** (CBETA 【CB】 against the Taishō 【大】) use an `editorial:CBETA` layer, so they are never confused with scribal corrections.

### Scenario C — Translation history (en, ru, uk)

| Record | English | Russian | Ukrainian |
|---|---|---|---|
| `Translation` (lineage) | World English Bible, *derived from* American Standard Version | Synodal translation | Kulish and Puluj (with Nechui-Levytsky) |
| `Publication` (edition) | eBible `engwebp` (public domain; the name is a trademark) | eBible `russyn` | eBible `ukr1871`; a second edition `ukrfb` ("Ukrainian Freedom Bible", a revision based on Kulish, catalogue only: IE) |
| Dates (`DateClaim`) | ASV 1901 (V); WEB ongoing, package 2026 (V) | 1876 (RS: stored, not displayed) | Completed 1905 (V) |
| Basis (`TranslationBasis`) | WEB NT "updated in places to conform to the Byzantine Majority Text" (V) | Not recorded → *unknown* | Not recorded → *unknown* |
| `TextVersion` | `web-john` | `synodal-john` | `kulish-john` |
| Rights | Per dataset `engwebp` | Per dataset `russyn` | Per dataset `ukr1871` |

- **More translations in the same language** are additional `Translation` and `Publication` records with their own text versions. Nothing constrains (work, language). For example a second Ukrainian translation would be `⟨translation B⟩ — John`, selectable and comparable on equal terms; the fallback tie-breakers pick a default (OQ-17), never by import order.
- **Editions and revisions:** the Ṭhānissaro MN 10 case (1995 → ATI 2008 → revised 2013 → dhammatalks.org) becomes one `Publication` per identified state (up to four), linked by *revision of*. Each has its own date, rights record and alignment. The curator decides from the upstream evidence which states count as separate editions (§6.3).
- **Indirect translation:** representable through `TranslationBasis` (*another translation*, intermediate language `en`), as LIB-21 acceptance 2 requires.
- **Alignment:** the eBible versions share `nt-verse` loci with the Greek editions, so their alignment is computed (§6.9). The Ṭhānissaro MN 10 translation needs a manual alignment set.

### Scenario D — MN 10 ↔ MA 98

**Records.**
- `Work mn10` (collection Majjhima Nikāya) and `Work ma98` (collection Madhyama-āgama T 26, `WorkForm = ancient version`): two works (§6.8).
- `TextVersion vri-mn10` (edition: Chaṭṭha Saṅgāyana, VRI digital; segments `p105`–`p138` with derived sentence keys) and `TextVersion cbeta-ma98` (edition: CBETA digital edition of the Taishō; Taishō line locators `T01n0026_p0582b08`–`p0584b28`; CBETA punctuation as an editorial layer).
- `TextualRelation` (kind from evidence: *full parallel*), endpoints `mn10` and `ma98`, no direction. Evidence:
  1. Taishō editors' note "～M. 10. Satipaṭṭhāna sutta., [No. 125(12.1)]" (kind *editorial apparatus note*; provenance: CBETA dataset version).
  2. Bingenheimer cluster `D22 · M010 · Zho098 · Ze12.01` (kind *catalogue cluster*; asserts no type).
  3. Anālayo & Bucknell, *JCBSSL* IV: 220 (kind *scholarly table*; asserts *full*).
  4. Anālayo 2011, vol. 1: 73 n. 232 (kind *study*).
- `Alignment` between the two revisions: origin *manual*, granularity *section*, status *draft* (BUDDHIST_PARALLELS §3.2). Example links:

| Section | A (VRI) | B (Taishō line) | Kind | Note |
|---|---|---|---|---|
| Setting | p105 | 582b08–b09 | corresponds | — |
| Tathāgatas of the three times | — | 582b11–b18 | no counterpart (A empty) | D3 |
| Body: breathing | p107 | 582c12 | corresponds | Different position: order is not monotonic |
| Body: elements | p111 | 583b17 | corresponds | Four against six elements (D2), citation Anālayo 2011: 80 |
| Dharmas: aggregates | p116 | — | no counterpart (B empty) | D1 |
| Dharmas: noble truths | p119 (expanded p120 ff.) | — | no counterpart (B empty) | D1, E1 |

- **Edition difference E1** (PTS and BJT short, VRI expanded) is a `VariationUnit` within MN 10 whose PTS and BJT readings are described with a citation, because those texts are not ingestible (OQ-40, OQ-41).
- **Other parallels** (EA 12.1, DN 22) can be recorded as works without text and as further relations with evidence. The SHT Sanskrit fragments are catalogued witnesses without text. Anālayo & Bucknell mark them partial, so they get *partial parallel* relations, and no passage-level attestation (insufficient evidence).
- **Scholarly views** on which dharma list is earliest (Bronkhorst, Schneider, Anālayo) are `ScholarlyHypothesis` records, never relation properties.

### Scenario E — Licensing: reading allowed, AI use unresolved

`vri-mn10` comes from the VRI dataset (`tipitaka-xml` at commit `05d5d3c`). Its `RightsEvaluation` (LICENSING_ASSESSMENT B2): storage, display, redistribution and text search **Y-NC**; embeddings, RAG/LLM and training **?**; commercial **N**.

The table shows the verdicts **after** the owner authorizes the dataset at import time. D-097 approves the corpus as a target scope only, so today every use is still *pending* and therefore denied.

| Use | Licence assessment | Owner authorization (at import) | Verdict (private, non-commercial profile) |
|---|---|---|---|
| Local storage | Y-NC | NC terms accepted | Allowed, conditions: non-commercial, attribute VRI |
| Private reading (D-094) | Y-NC (starts from the storage assessment, R-39) | NC terms accepted | Allowed, because storage is allowed too |
| Public display | Y-NC | Not needed in the private profile | Not used in the private profile |
| Lexical indexing | Y-NC | NC terms accepted | Allowed |
| Embeddings | ? | Pending (OQ-42) | **Denied: unknown permission** |
| RAG / LLM inference | ? | Pending (OQ-42) | **Denied** |
| Model training | ? | — | Denied (no feature uses it) |
| Commercial use | N | — | Denied |

- The verdicts live in a small table recomputed synchronously whenever the evaluation or an authorization changes (D-093). Embedding and analysis steps **select** only revisions whose datasets allow the use, **re-check** the verdict through the policy service before calling the AI port, and **record** the verdicts in each AI result (PROVENANCE_AND_RIGHTS §6). Unknown stays denied.
- MN 10 stays readable and lexically searchable. Its *Similar passages* and *AI analysis* sections show "AI processing not permitted for this text version (rights unresolved)", never "no relationships".
- A relationship analysis needing MN 10 **and** MA 98 is blocked as a whole; SBLGNT John (CC BY) and the eBible translations are unaffected.

### Scenario F — "When does John 7:53–8:11 first appear in surviving witnesses?"

1. Resolve the target: `john:nt-verse:John.7.53` to `John.8.11` (ordinal sort-key range).
2. Read the attestations that overlap the range for every witness, with their resolved status, review state, conflict flag and evidence. Provisional (inferred, unreviewed) findings are included only with their *provisional* label (D-095).
3. Join displayable dating hypotheses of each witness (and of correcting hands, where relevant).
4. Present the result as **attestations ordered by date range**, not as an event:

| Date range (INTF) | Witness | Status |
|---|---|---|
| 200–225 | P66, P75 | Absent where corresponding text survives |
| 300–399 | 01, 03 | Absent where corresponding text survives |
| 400–499 | 05 | **Present in surviving text** |
| 400–499 | 02, 04 | Physically missing or damaged |
| 400–499; 700–799 | 032; 019 | Insufficient evidence |

**The answer the application gives:** "Among the witnesses recorded in this corpus, the earliest witness in which the passage is present is 05 (D), dated by the INTF to 400–499." It adds: the dates are ranges; the result is limited to the witnesses with recorded data; absence where text survives is an observation, not evidence of removal; the lost leaves of 02 and 04 are not observable; and, where a status is still provisional, that it rests on an unreviewed inference.

**What it never does:** draw an insertion date between 225 and 499, or call any form "original". Scholarly views on the passage's origin (H-X2) appear only as attributed `ScholarlyHypothesis` records in a separate lane. Editions (SBLGNT 2010 with `⟦ ⟧`; RP2018) and translations are a separate lane with their own event types (D-065).

## 10. Worked sample: Gospel of Thomas (structure only)

| Record | Content | Source |
|---|---|---|
| `Work thomas` | Scheme `thomas-saying` (prologue = 0, sayings 1–114); identity basis: Coptic and Greek forms treated as one work (§6.8) | CHRISTIAN_WITNESSES §4 |
| `TextualTradition` | Coptic (NHC II); Greek (P.Oxy. 654 and others) | CHRISTIAN_WITNESSES §4 |
| `Witness` | NHC II (Cairo, Coptic Museum, Inv. 10544), 4th century (catalogue); P.Oxy. IV 654 (London, BL, Pap. 1531), ca. 200–250 (catalogue) | NASSCAL (V) |
| `TextVersion coptic-scriptorium-thomas` | Kind *Transcription* of NHC II (EpiDoc TEI, `div1 n` per saying, page and line breaks as milestones); lemma and part-of-speech annotations stored as source-provided `MorphAnnotation` later | IC-C9 |
| `TextVersion mattison-thomas` | Kind *Translation*, language `en`, basis *unknown* unless stated; saying titles are marked as the translator's editorial headings | IC-C10, DOMAIN_IMPLICATIONS §2 |
| Alignment | Computed by saying number through the shared `thomas-saying` scheme | SOURCE_FORMAT_ANALYSIS §5 |
| Dating | Composition: "no widespread agreement" recorded as a `ScholarlyHypothesis` with a citation, not as a date | HISTORICAL_CHRONOLOGY C-X3 |

## 11. Journey walkthrough (M03 verification)

| Journey | What the model must supply | Supplied by |
|---|---|---|
| J-02 Finding a work | Works per tradition and collection, localized titles, availability summary, typed dates | `Work`, `Collection`, `TextVersion` (published), `DatingHypothesis` |
| J-03 Reading passages | Paged divisions, segments, stable segment IDs, rendering of markup | Revision content, `Division`, segment content model |
| J-04 Searching | Reference resolution per scheme; derived normalized forms per layer | `ReferenceScheme`, `SegmentLocator`, Search data (M10) |
| J-05 Timeline | Typed dated events with uncertainty and sources | `DatingHypothesis`, `DateClaim`, eligibility rules |
| J-06 Comparing translations | All translations of a passage, any number per language, labelled | `TextVersion`, computed alignment, `Alignment` |
| J-07 Original-language text | Original-language versions, earliest attested language | `Work.LanguageClaim`, `TextVersion` kind and language |
| J-08 Related passages | AI results separate from source-attested relations, rights-gated | Analysis aggregates, `TextualRelation`, usage verdicts |
| J-14 No translation in the preferred language | Deterministic fallback with tie-breakers | `TextVersion` curated default, completeness, key |
| J-16 Direct link to a passage | Public stable IDs; version-independent work loci | Keys (§6.11), locus index |
| J-19 Importing a source | Rights gate, file hashes, validation report, idempotent re-import | Sources aggregates, `ImportRun`, revision digest and crosswalk |
| J-21 Tracing a passage across witnesses | Witnesses, statuses with evidence, layers, archive links | `Witness`, `Attestation`, segment content |
| J-22 Pali–Āgama parallels | Relations with evidence, section alignment, *no counterpart* rows | `TextualRelation`, `Alignment` |

## 12. Glossary coverage

Every term in [DOMAIN_GLOSSARY §3](../DOMAIN_GLOSSARY.md) is mapped:

| Glossary terms | Mapped to |
|---|---|
| Religious Tradition, Branch/Community, Tradition Association | `Tradition`, `Community`, `TraditionAssociation` VO on `Work` |
| Canon, Canonical Status, Collection | `Canon` + `CanonEntry`, `Collection` + `CollectionMember` |
| Work, Original Language, Earliest Attested Language, Autograph | `Work` + `LanguageClaim`. Autograph: **deliberately not modelled** (never assumed to exist) |
| Text Version, Text Version Revision, Edition, Critical Reconstruction, Translation, Ancient Version, Translation Basis, Indirect Translation, Published Translation | `TextVersion`, `TextVersionRevision`, `Publication` kinds, `Translation`, `WorkForm`, `TranslationBasis` |
| Manuscript, Textual Witness, Physical Manuscript Witness, Physical Locator, External Archive Link | `Witness`, `PhysicalLocator` VO (milestones), `ArchiveLink`. Non-manuscript witnesses (quotations by later authors) are **excluded for Phase 1** (D-060 excludes Church Fathers) but fit `Witness.kind` later |
| Recension / Textual Tradition, Non-linear Transmission | `TextualTradition` with cited membership; no genealogy model (deliberate) |
| Person, Attribution, Anonymous Work, Pseudepigraphy, Translator/Editor | `Person`, `Attribution` entity, `Contributor` VO |
| Structural Hierarchy, Text Segment, Reference Scheme, Versification Difference, Passage Reference, Stable Segment Identifier, Work Locus, Passage, Passage Range, Analysis Unit | `Division`, `Segment`, `ReferenceScheme`, `VersificationMapping`, `SegmentLocator`, keys (§6.11), `PassageRange`, Analysis unit strategy |
| Alignment, Parallel Passage, Cross-Reference, Parallel Discourses | `Alignment`, `TextualRelation` |
| Textual Variant, Variation Unit, Reading, Critical Apparatus | `VariationUnit`, `Reading`, `ApparatusSource`, `Siglum` |
| Historical Date, BCE/CE, Approximate Date, Termini, Dating Hypothesis, Textual Formation | `HistoricalDate`, `DateClaim`, `DatingHypothesis`, `ScholarlyHypothesis` |
| Source Repository, Source File, Import Run, Import Adapter, Provenance, License, Rights Evaluation | `SourceRepository`, `SourceFile`, `ImportRun`, adapters (Infrastructure), `ProvenanceRef`, `RightsEvaluation`, `UsageAuthorization` |
| Transcription, Fragmentary Transcription, Coverage, Lacuna, Attestation, Attestation Status, Earliest Attested Reading, Attestation Timeline | `TextVersion` (*Transcription*), transcription/extant coverage, gap nodes, `Attestation`, read models. *Earliest attested reading* is a computed read-model fact, never stored as "original" |
| Language, Script, Writing Direction, Transliteration | `LanguageTag` (script subtag); direction derived from script. Transliteration: a derived projection, labelled, never a translation |
| Token, Lemma, Lexical Entry, Morphological Annotation, Gloss | Later tables (§5.4), sourced only |
| Textual/Semantic Relationship, Possible Historical Influence, Relationship Type/Origin, Candidate, Similarity Score, Embedding, Embedding Configuration, AI Analysis Result, Explanation, Structured Analysis Result, Localized Explanation, Analysis Run, Evidence/Citation, Epistemic Category, Confidence | `TextualRelation` (source-attested) and Analysis aggregates (§5.6), `Citation` |
| Concept/Theme, Research Question, Research Answer | Phase 3. **Not modelled now**; RA-10 foundations are citations, epistemic categories, provenance and language metadata, which exist |
| UI Language, Content Language, Preferred Content Language, Default Text Version Selection, Fallback Notice, Reading Context, Manual Selection, UI Resource | Client and API concerns; the model supplies language tags, curated defaults and keys. **Not domain entities** |
| Localized Metadata, Editorial Content, Metadata Fallback, Localized vs Original Title | `LocalizedText` collections, `EditorialText` |
| Character Count | A count per revision and reading layer, including displayed whitespace and punctuation (§6.4; D-096) |

## 13. Weaknesses found during validation, and refinements made

| # | Weakness in a naive model | Refinement |
|---|---|---|
| W-01 | A single "coverage" field cannot distinguish "not transcribed" (032 John) from "not surviving" (P45 Mark 16) | Three concepts (§6.5) |
| W-02 | "Physically missing" for 02 and 04 could be inferred from a mere absence of transcribed text | Requires gap markup or a cited loss of material (§6.6) |
| W-03 | Passage-level attestation alone cannot answer "which witnesses have this verse", and verse-level alone cannot hold range-level citations | Per-locus records by default, range targets when evidence is range-level, computed summaries without a sixth status |
| W-04 | Apparatus sigla mistaken for manuscripts (Taishō 【宋】, BJT *syā*) | `Siglum` records with explicit kinds |
| W-05 | Edition dates and translation dates stored per text version would duplicate cross-work bibliographic facts | Dates on `Publication`; work-level translation events for ancient versions (§6.1) |
| W-06 | Supplied text counted as witness evidence | Evidence comparisons exclude supplied text; layers named everywhere |
| W-07 | Correction dates silently equal to manuscript dates | `ScribalHand` with its own dating, *unknown* by default |
| W-08 | Rights inherited from works, or mixed layers (CBETA text against the Taishō base) | Rights per dataset; a revision with several contributing datasets gets the most restrictive verdict |
| W-09 | RS-level composition dates displayed as facts | Verification level and display eligibility (§6.10) |
| W-10 | Materializing every verse alignment multiplies rows without adding information | Reference-based alignment computed from loci (§6.9) |
| W-11 | Parallel clusters turned into transitive "same text" groups | Clusters stay evidence on pairwise relations (§6.8) |
| W-12 | Segment-level IDs from one external scheme (the excluded SuttaCentral scheme) | Project-owned keys anchored to verbatim source locators (§6.11, D-076) |

## 14. Open points for the owner

- **Resolved by the owner:** [OQ-45](../OPEN_QUESTIONS.md#oq-45--which-use-governs-private-local-reading) (→ [D-094](../DECISIONS.md#d-094)), [OQ-46](../OPEN_QUESTIONS.md#oq-46--display-of-rule-derived-absent-where-text-survives-before-review) (→ [D-095](../DECISIONS.md#d-095)), [OQ-47](../OPEN_QUESTIONS.md#oq-47--character-count-for-transcriptions-with-several-reading-layers) (→ [D-096](../DECISIONS.md#d-096)), [OQ-13](../OPEN_QUESTIONS.md#oq-13--initial-corpus-selection) as target scope (→ [D-097](../DECISIONS.md#d-097)).
- **Still to sign off:** R-23 (work granularity), R-24 (parallels), R-25 (attestation rules, with D-095), R-27 (identifiers and alignment), R-30 (dates), and the mechanisms R-31–R-39 that replace R-20, R-21, R-22, R-26, R-28 and R-29 ([DECISIONS §2.1](../DECISIONS.md#21-provisional-recommendations-not-approved)).
- **Open:** [OQ-48](../OPEN_QUESTIONS.md#oq-48--database-key-types) (database key types; the M04A blueprint applies the recommended default). [OQ-53](../OPEN_QUESTIONS.md#oq-53--may-application-reference-the-provider-independent-ef-core-package) was answered by the owner in the M04A brief. Neither has a decision record; both are listed in [DECISIONS §4](../DECISIONS.md#4-choices-without-a-decision-record).
