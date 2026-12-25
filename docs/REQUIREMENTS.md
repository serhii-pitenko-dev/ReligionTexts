# Requirements — Religious Texts

**Status:** v1.7 (M03: LIB-13 and IMP-03 aligned with D-084 and D-094; LIB-14 with D-096; TXH-02 with D-095; DATA-01, DATA-02, INF-05, CAI-06 and CAI-18 annotated for D-098–D-101) · **Last updated:** 2026-12-25: SEC-03, INF-09, INF-10 and INF-11 approved with their texts unchanged (§29). The v1.7 summary above is of 2026-10-25
Related: [PRODUCT_VISION](PRODUCT_VISION.md) · [USER_JOURNEYS](USER_JOURNEYS.md) · [DOMAIN_GLOSSARY](history/DOMAIN_GLOSSARY.md) · [DECISIONS](DECISIONS.md) · [ROADMAP](history/ROADMAP.md)

> **Reading this document** *(dated note, 2026-11-07)*. §3–§19 are the current requirements, with the conventions in §1 and the assumptions in §2; §20 counts them. §21–§29 are dated review notes: the change history of this document, each recorded at its review and kept as written. They say what changed then and why, and they add no requirement. Where a review note and a requirement now read differently, the requirement in §3–§19 is the current text. The decisions they cite are in [DECISIONS](DECISIONS.md), and the project's current state is in [STATUS](history/STATUS.md).

## 1. Conventions

Each requirement has a stable ID (`GROUP-NN`), a short title, a meta line and acceptance criteria.

**Meta line format:** `Type · Priority · Phase · Status`

| Field | Values |
|---|---|
| Type | `F` functional · `NF` non-functional |
| Priority | **Must** (required for the phase) · **Should** (expected; may slip within the phase with owner consent) · **Could** (desirable) |
| Phase | **P1** Library and Foundational Analysis · **P2** Expansion and User Features · **P3** Advanced AI Research · **Future** (not yet scheduled) |
| Status | **Approved**: stated or directly required by the owner's brief · **Recommended**: proposed in M01, needs owner approval |

- IDs are never reused. Removed requirements are marked *Withdrawn*.
- Which milestone delivers which requirement is listed in [ROADMAP.md](history/ROADMAP.md).
- A phase in a requirement means "must be available by the end of that phase", not "built in one milestone".
- **Priority and acceptance criteria are Claude's proposals**, derived from the brief and open to owner adjustment.
- *Status* says where the requirement itself comes from:
  - **Approved**: the owner's brief (Prompt 01) or the owner's decisions in Prompts 01A and 02A.
  - **Recommended**: proposed by Claude.
- Inside an approved requirement, details that Claude added are tagged **[Recommended]**.

**Groups:**
- §3 Research Integrity (`INT`, cross-cutting)
- §4 Digital Library (`LIB`)
- §5 Textual History (`TXH`), added in Prompt 02A
- §6 Translation Analysis (`TRA`), added in Prompt 02A
- §7 Text Import (`IMP`)
- §8 Search (`SRCH`)
- §9 Historical Timeline (`TL`)
- §10 Text Reader (`RDR`)
- §11 Comparative AI (`CAI`)
- §12 AI Research Assistant (`RA`)
- §13 Infrastructure (`INF`)
- §14 Data Storage (`DATA`)
- §15 UI/UX (`UX`)
- §16 Localization (`L10N`)
- §17 Content Language Preferences (`CLP`)
- §18 Security (`SEC`)
- §19 Future User Features (`USR`)

Requirement IDs are stable. The section numbers shifted by two in Prompt 02A, when the TXH and TRA groups were inserted.

### Recommended and never approved

These 16 were proposed in M01 and the owner has not decided on them, although some are built. They stay *Recommended* until the feature that touches them asks the owner (added 2026-12-24; four approved on 2026-12-25, §29).

| Id | Requirement | Needed by |
|---|---|---|
| IMP-06 | Re-import stability and revisions | the next change of the import; built in M08 |
| IMP-10 | Reference-based alignment | the next import of a version with another scheme; built in M08 |
| TL-07 | Accessible list alternative | the first real timeline; no feature in the queue |
| CAI-17 | Quality evaluation before exposure | 0006, 0007 |
| INF-16 | Local performance baseline | the next release; measured for M10 |
| DATA-08 | Versioned migrations | 0008, 0009; in use |
| DATA-09 | Backup and restore | the next release; scripts exist, no copy outside the computer (OQ-49) |
| L10N-15 | Terminology consistency | 0003, 0007 (OQ-39) |
| SEC-01 | Administrative operations protected before authentication | a public server; today everything that writes is a local command |
| SEC-02 | Secrets management | a public server |
| SEC-04 | License-aware exposure | a public server |
| SEC-05 | Safe processing of imported files | the next new source format |
| SEC-06 | AI prompt hygiene | 0005, 0006 |
| SEC-09 | Personal data minimization | M16 |
| SEC-10 | Dependency hygiene | 0009 |
| USR-06 | Bookmarks and saved searches | no feature in the queue |

## 2. Assumptions

These assumptions are reasonable and reversible. Each is open to owner correction. Prompt 01A confirmed or replaced A-01, A-02, A-03 and A-08. Prompt 02A updated A-07 and A-09.

| ID | Assumption | Affects |
|---|---|---|
| A-01 | **Confirmed → D-054.** Phase 1 is local-first and initially private. The architecture must not prevent future multi-user deployment (INF-18). Before any public or multi-user deployment, revisit SEC-01, SEC-04 and OQ-14. | Security, licensing |
| A-02 | **Replaced by D-055 and D-070.** The **MVP** is the set of core Phase 1 capabilities delivered by M05–M12, running on a **minimal authentic corpus**. It is **not** the same as Phase 1 completion. Phase 1 completion criteria are defined after M02 (OQ-38), and a documented research gap never counts as implemented. Multilingual support is mandatory from the **first functional UI implementation**, which is the interactive M05 prototype. M09 is the **first UI release on real imported data**. There all ten L10N-14 criteria are verified; the M05 prototype demonstrates those that apply to it. | Planning |
| A-03 | **Confirmed → D-056.** Phase 1 AI explanations are **explanations of relationships between passages**. The conversational AI Research Assistant is Phase 3. | CAI, RA |
| A-04 | The Preferred Content Language can be **any language present in the corpus**, not only en/uk/ru. It defaults to the UI language (OQ-18). | CLP |
| A-05 | The "English" fallback step accepts **any English text version** (translation or English-language original). | CLP-04 |
| A-06 | Lexical and morphological **display** is not scheduled in Phase 1 unless the owner pulls it forward. The data model supports it from P1. | LIB-16, RDR-21 |
| A-07 | Synchronized side-by-side parallel reading is post-MVP. In the MVP, users compare by switching versions and through the research panel's *Original text*, *Translations*, *Witnesses* and *Parallels* sections. | RDR-09, RDR-19, RDR-23, RDR-25 |
| A-08 | **Replaced by D-051.** Claude may draft editorial content (tradition introductions, work descriptions, timeline labels) from verifiable sources. It is marked as editorial, contains no fabricated facts or references, and is reviewed before it is treated as authoritative (LIB-19). | UX, INT-01 |
| A-09 | The initial corpus is small, structurally diverse, and chosen after licensing research (M02, OQ-13). It stays **within the Phase 1 scope** (D-059: Christianity and Buddhism; D-060 exclusions), and its categories are introduced incrementally. | IMP, LIB |

## 3. Research Integrity (cross-cutting) — `INT`

#### INT-01 · Religious neutrality
`NF` · Must · P1 · Approved
The platform promotes no religion or interpretation. Every tradition gets equal structural and visual treatment. Descriptions use neutral, descriptive language. Conflicting interpretations are presented side by side, each with attribution.
**Acceptance:** (1) Tradition cards and pages use the same layout, icon style and color treatment for every tradition. (2) Editorial descriptions contain no devotional or evaluative language, and drafts are reviewed before they are treated as approved (D-051, LIB-19). (3) Where interpretations conflict, each is attributed and none is presented as the platform's position.

#### INT-02 · Traceable provenance
`F` · Must · P1 · Approved
Every text version, segment, metadata claim and relationship can be traced to its origin: source repository, source file and version, and import run; or a cited publication; or an AI analysis run.
**Acceptance:** (1) For any displayed passage, the UI can show the source repository, text version, upstream version or revision, and license. (2) The API exposes provenance for text versions and AI results. (3) No text version exists without a source record.

#### INT-03 · No fabricated content
`NF` · Must · P1 (all phases) · Approved
Nobody, Claude included, fabricates religious texts, quotations, translations, manuscript references, academic sources, dates, attributions or relationships. This covers stored data, seed scripts, documentation and demonstration data.
**Acceptance:** (1) Every stored text comes from an import run with a recorded source. (2) Prototype or demo data is labeled *Demonstration data* in the UI and uses only authentic excerpts with recorded provenance, or neutral placeholders. (3) Seed metadata (such as dates and attributions) has a source, or is visibly marked *editorial* or *unsourced*.

#### INT-04 · AI content labeling
`F` · Must · P1 · Approved
AI-generated content is visually and semantically distinct from authentic text in both the UI and the API. **AI-generated translations are never presented as authentic published translations** (D-029, brief Rule 21).
**Acceptance:** (1) Every AI output in the UI carries an *AI-generated* label, an icon and a distinct container, not color alone. (2) API responses carry an explicit origin field. (3) AI renderings of passages never appear in the version selector or as text versions.

#### INT-05 · Epistemic categories
`F` · Must · P1 (model) / P3 (assistant) · Approved
AI analysis and the Research Assistant classify statements into five categories (see [glossary](history/DOMAIN_GLOSSARY.md) §3.8):
- primary source (primary evidence);
- traditional interpretation;
- academic interpretation (scholarly hypothesis);
- AI-generated analysis;
- uncertain hypothesis.

These keep primary evidence, scholarly hypotheses, traditional interpretations and AI explanations apart (D-058).
**Acceptance:** (1) From P1, the data model can store a category and citations per statement. (2) P3 answers show the categories distinctly. (3) A statement without a category is treated as *AI-generated analysis*, never as a primary source.

#### INT-06 · Reproducibility metadata
`F` · Must · P1 · Approved
Every AI result stores:
- input passages (text version revision and range);
- model ID and version;
- embedding or analysis configuration;
- prompt or method version;
- processing timestamp;
- run ID.

**Acceptance:** (1) Every stored AI result has all of these fields populated. (2) The UI can show these details on request. (3) The recorded data is enough to re-run the same configuration on the same inputs.

#### INT-07 · Uncertainty disclosure
`NF` · Must · P1 · Approved
Uncertain, approximate or disputed information (dates, authorship, relationships, AI confidence) is shown as such. Insufficient evidence is acknowledged, never filled in.
**Acceptance:** (1) Approximate dates show qualifiers or ranges. (2) Disputed attributions and dates show several hypotheses or a *disputed* marker. (3) Missing data shows *unknown* or *not recorded*, never an invented value.

#### INT-08 · Source text integrity
`NF` · Must · P1 · Approved
Normalization, indexing, embeddings, AI processing and UI localization never modify authentic source text or original import files.
**Acceptance:** (1) Derived data is stored separately and can be dropped and regenerated without touching authentic text. (2) Re-hashing stored source files matches the recorded hashes. (3) After reindexing or reanalysis, authentic segment text is byte-identical.

#### INT-09 · Evidence first: users form their own conclusions
`NF` · Must · P1 (all phases) · Approved (D-058)
The application provides evidence, and users form their own conclusions. No feature, interface text or AI output declares which religion is true, tells users what to believe, or presents an unsupported theological or historical conclusion as a fact.
**Acceptance:**
1. AI prompts for explanations and answers include this rule, and the CAI-17 evaluation checks outputs against it.
2. Interface text and editorial content contain no verdicts on religious truth.
3. A conclusion that goes beyond the evidence appears only as an attributed scholarly hypothesis or traditional interpretation, or as a labeled AI explanation. It never appears as a fact.

## 4. Digital Library — `LIB`

#### LIB-01 · Religious traditions
`F` · Must · P1 · Approved
Traditions are first-class, extensible entities with localized names and descriptions. Phase 1: **Christianity and Buddhism** (D-059). Phase 2: **Judaism** and **Hinduism** (D-061).
**Acceptance:** (1) The two Phase 1 traditions can be listed and opened. (2) Adding a tradition needs data only, not a schema redesign. (3) Branches and communities can be recorded under a tradition.

#### LIB-02 · Work identity independent of language and version
`F` · Must · P1 · Approved
A work exists once, however many languages and text versions it has.
**Acceptance:** (1) A work with versions in several languages appears once in lists. (2) All of its versions can be reached from the work. (3) A work with a single version is fully supported.

#### LIB-03 · Multiple text versions per work
`F` · Must · P1 · Approved
A work can have original-language editions, manuscript transcriptions and translations, including several in the same language. Each has its own metadata: title, language, translators or editors, dates, basis and license.
**Acceptance:** (1) A work can hold two or more translations in the same language, and the UI tells them apart. (2) Each version shows its kind and language. (3) Adding a version does not affect existing ones.

#### LIB-04 · Tradition-relative canonical status
`F` · Must · P1 · Approved
Canonical status is recorded per work per canon or community. Values: canonical, deuterocanonical, apocryphal, pseudepigraphal, non-canonical, disputed.
**Acceptance:** (1) One work can have different statuses in different canons. (2) The UI shows each status together with its canon or community. (3) No absolute "canonical" flag exists on works.

#### LIB-05 · Membership in several traditions and collections
`F` · Must · P1 · Approved
A work can be associated with several traditions (each with a role) and can belong to several collections (each with an order).
**Acceptance:** (1) A work associated with several traditions appears on each of their tradition pages, with tradition-appropriate naming and context where available. Phase 1 proves this with M03 sample records. Real data follows in Phase 2, for example Genesis in Judaism and Christianity (D-061). (2) Lists respect collection order.

#### LIB-06 · Flexible textual hierarchies
`F` · Must · P1 · Approved
Structural hierarchies can have any depth, with level names defined per work or scheme. There is no built-in Book → Chapter → Verse assumption.
**Acceptance:** (1) The initial corpus contains at least three different structural patterns, stored without special cases in the core model. (2) The reader renders each with the right level labels.

#### LIB-07 · Stable passage identifiers
`F` · Must · P1 · Approved
Each segment has an identifier that stays the same across re-imports of the same text version and is independent of database keys.
**Acceptance:** (1) Re-importing the same source version produces identical identifiers. (2) Deep links and stored relationships still resolve after a re-import. (3) Identifiers never expose database surrogate keys.

#### LIB-08 · References and passage ranges
`F` · Must · P1 · Approved
Each work has its reference scheme(s). The system supports human-readable passage references, ranges (including across structural boundaries) and mappings between versification schemes.
**Acceptance:** (1) References in each initial work's scheme resolve to segments. (2) Ranges such as `Gen 1:1–2:3` resolve. (3) A versification mapping can be recorded between text versions that use different schemes.

#### LIB-09 · Authorship and attribution
`F` · Must · P1 · Approved
The library records known authors, anonymous works, traditional and scholarly attributions, and disputed authorship, each with sources.
**Acceptance:** (1) A work can carry several attributions, each with a type and a source. (2) The UI tells traditional and scholarly attribution apart. (3) *Anonymous* is distinct from *not recorded*.

#### LIB-10 · Historical dating hypotheses
`F` · Must · P1 · Approved
Each subject can have several dating hypotheses per event type: composition or textual formation, redaction, surviving witness, edition, translation (D-065). Each hypothesis supports BCE/CE ranges, precision, qualifiers, a dating basis and sources.
**Acceptance:** (1) BCE dates, ranges and centuries are stored and displayed correctly, with no year zero. (2) Several hypotheses can coexist and be told apart. (3) Wherever a single date is shown, it states its event type and uncertainty.

#### LIB-11 · Manuscripts and textual witnesses
`F` · Must · P1 · Approved (Must confirmed by D-068)
The library records manuscripts and witnesses: identifier or siglum, holding institution, dating hypotheses, contents and coverage. It distinguishes a surviving manuscript, a critical reconstruction and a translation. An ancient version can be both a translation and a witness. Phase 1 includes ancient manuscript witnesses and machine-readable transcriptions (D-059). Witness records may carry **external archive links** for source verification. There is **no in-app manuscript image viewer** in Phases 1–3 (D-066).
**Acceptance:** (1) A text version can be linked to the witnesses it is based on or transcribes. (2) The UI labels a critical reconstruction differently from a manuscript transcription and from a translation. (3) External archive links open outside the app, clearly marked as external.

#### LIB-12 · Translation basis
`F` · Must · P1 · Approved
The library records what each translation was made from: an edition, a witness tradition, another translation (indirect translation), or unknown.
**Acceptance:** (1) The basis can be explicitly *unknown*. (2) Chains of indirect translation can be recorded. (3) The reader's metadata shows the basis when it is known.

#### LIB-13 · Licensing and rights metadata
`F` · Must · P1 · Approved
Each source and each text version records a license identifier, attribution text, restrictions and the evidence (license URL and date). Following D-074 as refined by **D-084** and **D-094**, it records **nine usage decisions separately**: local storage, private reading, public display, redistribution, lexical indexing, embeddings, RAG/LLM inference, AI model training and commercial use. Unknown permission is never treated as granted.
**Acceptance:** (1) Every text version shows its license and required attribution. (2) A text version cannot be published to the UI without a recorded rights evaluation outcome. (3) Restrictions can be queried, which license-aware exposure needs (SEC-04). (4) Each of the nine usage decisions is recorded and queried separately. No permission is inferred from another, and an unknown permission counts as not granted (D-084, D-094).

#### LIB-14 · Character count per text version
`F` · Must · P1 · Approved
Character counts are computed per text version **and reading layer** (D-096; definition: R-08) and always shown with the version and layer they describe. User-facing counts include displayed whitespace and punctuation.
**Acceptance:** (1) Counts are computed at import time and stored as derived data. (2) The works list shows each count next to its version label. (3) Counts for the other versions are available on request.

#### LIB-15 · Availability summary
`F` · Must · P1 · Approved
Each work shows which kinds of text versions exist, and in which languages: translations, original-language material, witness transcriptions.
**Acceptance:** (1) The works list shows whether original-language material and witness transcriptions exist, and which translation languages are available. (2) Availability counts only stored, publishable versions.

#### LIB-16 · Lexical and morphological data
`F` · Should · P1 (data model) / Future (display) · Approved (capability) / Recommended (phase placement)
The model can hold token-level morphological annotations and lexical entries from reliable, licensed sources, kept separate from the text. It covers the Phase 1 original languages (Koine Greek, Coptic, Pali, Classical Chinese, Sanskrit, Gāndhārī) wherever licensed data exists, and it supports translation analysis (D-064, TRA-04).
**Acceptance:** (1) The data model accommodates tokens, lemmas, morphology and lexical entries with provenance. (2) No LLM-generated lexical or morphological data is ever stored as authoritative.

#### LIB-17 · Source-attested cross-references and parallels
`F` · Must · P1 · Approved (Must confirmed by D-068)
**Scheduling update (D-111, 2026-11-20):** implementation/import of published relationships is assigned to the dedicated M11–M12 Text relationships block; not required for M08 acceptance. M08 retains source integrity and stable passage references. The requirement remains in Phase 1 and is not marked implemented.

Cross-references and **academically supported** parallel-passage lists from sourced datasets are imported as textual relationships with provenance. In Phase 1 this covers parallels between Pali discourses and Chinese Āgamas (and Sanskrit or Gāndhārī witnesses), and parallels between Gospels, wherever sourced data exists. Corresponding discourses keep their distinct witnesses and textual traditions. Whether they share a Work identity is not assumed in either direction; it is settled in M03 from the actual source formats (D-071).
**Acceptance:** (1) Imported relationships show their source. (2) They can be told apart from AI-generated relationships. (3) They appear in the research panel's *Parallels* section (RDR-25).

#### LIB-18 · Extensibility
`NF` · Must · P1 · Approved
Adding traditions, languages, reference schemes and import adapters does not require redesigning the core model.
**Acceptance:** (1) The Phase 2 imports (the Judaism-related corpus and Hinduism, D-061) need only new data, reference schemes and adapters (validated in M13). (2) Documented extension points exist for reference schemes and import adapters.

#### LIB-19 · Editorial content
`F` · Must · P1 · Approved (D-051)
Tradition descriptions, introductions and other editorial text may be drafted by Claude using **verifiable sources**. They are always distinguishable from primary religious texts, contain no fabricated references or historical facts, and are reviewed before they are treated as authoritative or approved.
**Acceptance:**
1. Every editorial text records its sources for factual claims and its review status (*draft* or *reviewed*). **[Recommended]** It also records whether it was AI-assisted.
2. The UI labels editorial text as editorial and never styles it like a primary source text.
3. Unreviewed drafts are visibly marked *draft* wherever they appear (for example in the M05 prototype), and are not used as approved content.

#### LIB-20 · Phase 1 corpus scope
`F` · Must · P1 · Approved (D-059, D-060)
The Phase 1 corpus stays within the approved scope:
- **Christianity:** the four canonical Gospels; available non-canonical Gospels; ancient manuscript witnesses and machine-readable transcriptions; relevant textual editions and published translations.
- **Buddhism:** the Pali Sutta Piṭaka, foundational discourses first; parallel Chinese Āgamas; relevant Sanskrit and Gāndhārī witnesses; selected foundational Mahāyāna sūtras, added incrementally.
- **Excluded from the initial corpus:** theological commentaries, Church Fathers, council decisions, apostolic epistles, Buddhist commentaries, later philosophical treatises.

**Acceptance:**
1. Every Phase 1 work is classified into one of the approved categories.
2. No work from an excluded category is imported in Phase 1 without an owner decision.
3. M02 reports, for each category, which sources are available, or documents the gap.
4. A documented availability gap **never counts as an implemented work or category** (D-070). The Phase 1 completion criteria are defined after M02 (OQ-38).

#### LIB-21 · Translation editions and revision history
`F` · Must · P1 · Approved (owner, Prompt 02E §5)
A work can have **many translations into the same language**, made by different translators in different periods, and one translation can have **several revised editions**. Translations are never modelled as one record per language. Each identifiable translation edition records:
- translator or translators;
- language;
- translation date and publication date (separately);
- edition and revision history;
- source textual edition, when known;
- intermediate translation language, when applicable;
- source provenance;
- attribution and licence;
- passage alignment.

Different textual editions, manuscript transcriptions and translation editions each carry their **own rights and provenance metadata** (LIB-13). This extends LIB-03 and LIB-12.

**Acceptance:**
1. Two translations of one work into the same language by different translators, and two revised editions of one translation, can be stored and are shown as distinct, with their dates and revision relationship.
2. An indirect translation records its intermediate language and the translation it was made from (for example Pali → English → Russian).
3. Rights, attribution and provenance are recorded per translation edition, never inherited from the work.
4. Passage alignments are recorded per translation edition.

## 5. Textual History — `TXH`

Textual History is a **core product capability** (D-063). The terms are defined in the [glossary](history/DOMAIN_GLOSSARY.md) §3.12.

#### TXH-01 · Distinct textual-history entities
`F` · Must · P1 · Approved (D-063)
The model distinguishes work, physical manuscript witness, transcription, textual tradition, critical edition, published translation and textual variant.
**Acceptance:** (1) Each concept is represented separately in the M03 domain model and in API responses. (2) The UI labels each by its kind. A transcription is never presented as the manuscript itself, a critical edition never as a manuscript, and a published translation never as an original.

#### TXH-02 · Attestation status
`F` · Must · P1 · Approved (D-063)
For a passage (or variation unit) and a witness, the system records one of five statuses:
- *present in surviving text*;
- *absent where corresponding text survives*;
- *physically missing or damaged*;
- *outside manuscript coverage*;
- *insufficient evidence*.

**Acceptance:**
1. Every attestation status is supported by **verifiable manuscript coverage, transcription data or scholarly evidence** (D-072), and its basis and provenance are recorded.
2. Statuses are shown with text and an icon, never with color alone.
3. Unknown or incomplete evidence is represented explicitly: *insufficient evidence*, or *outside manuscript coverage* with "original extent unknown". It is never recorded as *absent*.
4. **AI-generated hypotheses are never stored or shown as attestation statuses or verified manuscript observations.** They can appear only as labeled AI explanations (INT-04).
5. The attestation status and its review status are separate. Unreviewed inferred findings are labelled *provisional* (D-095).

#### TXH-03 · No unwarranted inferences
`NF` · Must · P1 (all phases) · Approved (D-063, D-058)
Absence is never presented as removal, presence never as addition, and age never as originality. Textual transmission is not assumed to follow one linear sequence.
**Acceptance:**
1. Interface text, API fields and AI explanations use attestation vocabulary, not "removed", "added" or "original reading". The exception is a cited scholarly source that makes such a claim, and then the claim is attributed as a scholarly hypothesis.
2. No feature arranges witnesses into a single genealogy without a cited source.
3. The CAI-17 evaluation checks AI outputs about textual differences against these rules.

#### TXH-04 · Witness transcriptions
`F` · Must · P1 · Approved (D-059, D-063, D-066)
Machine-readable transcriptions of ancient witnesses, including fragmentary ones, can be read like other text versions. Each is linked to its physical witness and records the witness's coverage of the work. Lacunae, damaged or uncertain text and editorial supplements are preserved as the source marks them.
**Acceptance:**
1. A transcription opens in the reader with the witness identity (siglum, holding institution where known), dating hypotheses and provenance.
2. Lacunae and uncertain or supplied text are visibly marked and never silently filled (RDR-24).
3. Witness records may carry external archive links. There is no in-app image viewer (D-066).

#### TXH-05 · Comparing a passage across witnesses, editions and translations
`F` · Must · P1 (basic comparison) · Approved (capability, D-063) / Recommended (extent in Phase 1)
For a selected passage, users can see the corresponding text in each available witness transcription, critical edition and published translation, each with its attestation status.
**Acceptance:**
1. The *Witnesses* section (RDR-23) lists every witness that covers the passage, with its status and reading.
2. Editions and translations of the same passage are reachable from the same place (RDR-08, RDR-09).
3. No ranking and no "best text" verdict is shown.

#### TXH-06 · Variant apparatus and visual comparison
`F` · Could · Future · Approved (capability, D-063)
A variant-level view showing variation units, the reading of each witness, and side-by-side visual differences.
**Acceptance:** Readings are grouped by variation unit, with their witnesses and sources. Variants come from scholarly apparatus data or from labeled alignment, never invented. TXH-03 applies.

#### TXH-07 · Textual variants with provenance
`F` · Must · P1 (data model) · Approved (D-063)
Textual variants are recorded from sourced apparatus data, or derived from aligned transcriptions with the derivation method labeled.
**Acceptance:** Every variant has a source (dataset or edition) or a labeled derivation method. No variant is generated by AI.

## 6. Translation Analysis — `TRA`

Comparing original-language texts and published translations is a **central capability** (D-064). en/uk/ru UI localization, independent UI and content language settings, and access to every original-language witness and translation all stay unchanged (§16, §17).

#### TRA-01 · Comparing originals and published translations
`F` · Must · P1 · Approved (D-064)
In Phase 1, users compare original-language texts and published translations in the reader: by switching versions, and through the *Original text*, *Translations* and *Witnesses* sections. Side-by-side reading follows later (RDR-19).
**Acceptance:** For any aligned passage, the original-language text(s) and all available published translations can be viewed together, each labeled. Unaligned cases show an explicit state.

#### TRA-02 · No numerical accuracy rankings
`NF` · Must · P1 (all phases) · Approved (D-064)
The system never assigns arbitrary numerical scores or rankings of translation accuracy or quality.
**Acceptance:** No accuracy score exists in the data model, the API or the UI. Differences are described with evidence (base text, lexical range, alignment). AI explanations of differences carry the AI label and never rule which translation is "correct".

#### TRA-03 · Fine-grained translation alignment
`F` · Should · Future (data model in P1) · Approved (planning, D-064)
Passage-level alignment exists from Phase 1 (IMP-10). Phrase-level and word-level alignment between originals and translations is planned.
**Acceptance:** The M03 domain model and the M04 architecture support token-level alignment links with their origin (source-provided, algorithmic or manual). The full functionality is built **after** the foundational witness and translation comparison capabilities (TXH-04, TXH-05, TRA-01). An earlier, limited implementation happens only if later planning justifies it (D-073).

#### TRA-04 · Alternative word meanings
`F` · Should · Future (data model in P1) · Approved (planning, D-064)
Explains alternative meanings of original-language words. It shows dictionary senses, the grammatical analysis, how published translations render the word, and an AI explanation, each labeled (LIB-16, CAI-16, RDR-21).
**Acceptance:** Dictionary meanings come from licensed lexical sources. Renderings come from aligned published translations. AI explanations are labeled and never invent meanings (CAI-16). The domain and architecture support it from M03/M04. The full functionality follows the foundational capabilities, as for TRA-03 (D-073).

## 7. Text Import — `IMP`

#### IMP-01 · Automated import through source adapters
`F` · Must · P1 · Approved
Texts are imported by automated, repeatable adapters, one per repository or format. Over time the platform supports adapters for many external repositories. **[Recommended]** Text content is not ingested by manual copy-and-paste, so that every text has an import record.
**Acceptance:** (1) The initial sources of each Phase 1 tradition are imported end-to-end by adapters. (2) An import can be re-run from its recorded inputs. (3) A new adapter can be added without changing the core model.

#### IMP-02 · Source-agnostic internal model
`NF` · Must · P1 · Approved
The internal model does not depend on any single repository's format. Repository-specific logic stays inside adapters.
**Acceptance:** (1) Adapters map each repository format to the same internal model. **[Recommended]** Where licensing allows, the initial corpus uses at least two different repositories or formats to prove this. (2) Core domain concepts have no repository-specific fields; extension metadata is allowed.

#### IMP-03 · Rights evaluation before ingestion
`F` · Must · P1 · Approved
An import cannot publish text unless the source has a recorded rights evaluation (D-028). Rights are evaluated under the licensing research policy (D-074):
- public domain, CC0 and CC BY have priority, under their conditions;
- CC BY-SA, CC BY-NC and special licenses are evaluated individually;
- the nine uses of D-084 and D-094 are assessed separately (local storage, private reading, public display, redistribution, lexical indexing, embeddings, RAG/LLM inference, AI model training, commercial use).

**Acceptance:** (1) Importing a source without a rights evaluation fails with a clear message. (2) The evaluation is stored: outcome, license, evidence URL, date and evaluator, with the nine usage decisions (D-084, D-094) recorded separately. (3) A source with **unclear rights** may be catalogued in the source registry, but its ingestion is refused until a sufficient legal basis is recorded.

#### IMP-04 · Source file preservation and identity
`F` · Must · P1 · Approved (D-034) / Recommended (mechanism)
Original import files are preserved together with their identity, origin, content hash (where appropriate), import metadata, licensing information and links to the records created from them. They may be stored outside PostgreSQL, preferably in local file storage or Docker volumes. **[Recommended]** Store them unchanged, with a SHA-256 hash, retrieval date and upstream version.
**Acceptance:** (1) Each import run references the source files it used. (2) **[Recommended]** An unchanged upstream file is detected by its hash. (3) File storage sits behind an abstraction, so it can later move to object storage.

#### IMP-05 · Validation and import report
`F` · Must · P1 · Approved
Imports validate:
- encoding (UTF-8) and language tags;
- structure: hierarchy integrity, reference continuity, duplicate identifiers, empty segments;
- expected counts.

Every import produces a persisted report.
**Acceptance:** (1) Each import run has a report with counts, warnings and errors. (2) Structural errors block publication of the text version. (3) Warnings can be reviewed.

#### IMP-06 · Re-import stability and revisions
`F` · Must · P1 · Recommended
Re-importing the same upstream version is idempotent. A new upstream version creates a new text version revision. Existing AI results stay linked to the revision they used.
**Acceptance:** (1) An identical re-import creates no duplicate data and keeps identifiers identical. (2) A new revision never silently changes existing analysis results; they stay marked as referring to the older revision.

#### IMP-07 · Imports as background jobs
`F` · Must · P1 · Approved
Imports run asynchronously with status, progress, retries, failure reporting and recovery after restart (D-032).
**Acceptance:** (1) Progress is visible through the API and through an admin surface or CLI. (2) If the application restarts during an import, the job ends in a recoverable state: resumed, or cleanly failed and retryable.

#### IMP-08 · Transparent normalization and segmentation
`F` · Must · P1 · Approved
Every transformation (parsing, segmentation, whitespace handling, derivation of normalized forms) is documented and versioned per adapter. The original text is preserved (INT-08).
**Acceptance:** (1) Each import run records the adapter and transformation version. (2) Authentic text and derived forms are clearly distinguishable in storage and in the API.

#### IMP-09 · Metadata with sources
`F` · Should · P1 · Approved
Authorship, dating, canonical status and bibliographic metadata are imported or curated together with sources. Editorial entries are marked as editorial.
**Acceptance:** (1) Each metadata claim has a source or is marked *editorial* or *unsourced*. (2) **[Recommended mechanism]** Curated metadata lives in version-controlled data files (for example YAML or JSON) that are imported like any other source.

#### IMP-10 · Reference-based alignment
`F` · Must · P1 · Recommended
When text versions of a work share a reference scheme, or a versification mapping exists between them, segment alignment is derived automatically at import. Other alignments are imported from sourced datasets.
**Acceptance:** (1) The original-language edition and the translations of a biblical book in the initial corpus are aligned verse by verse, including mapped versification differences. (2) Versions without any alignment are explicitly marked *not aligned*.

#### IMP-11 · Importing witness transcriptions
`F` · Must · P1 · Approved (D-063) / Recommended (mechanism)
Witness transcriptions are imported with their structure intact:
- physical locators (folio or page, side, column, line) where the source provides them;
- the mapping from physical locators to the work's reference scheme;
- lacunae and damaged, uncertain, supplied or corrected text, as marked by the source;
- the witness's coverage of the work.

**Acceptance:**
1. Source markup for gaps, uncertainty, supplements and corrections becomes structured data and is never flattened into plain text (INT-08).
2. Coverage is recorded, so that *outside manuscript coverage* can be told apart from *physically missing or damaged* (TXH-02).
3. **[Recommended]** Integration tests cover this import path (D-050).

## 8. Search — `SRCH`

#### SRCH-01 · Reference search
`F` · Must · P1 · Approved
Users can search by passage number or reference in the work's own scheme, for example `John 3:16`, `Dhp 183`, `SN 22.59` or `Avot 1:1`. **[Recommended]** Localized book names and abbreviations are accepted where available.
**Acceptance:** (1) A valid reference in any initial work's scheme navigates to the passage. (2) Ranges are accepted. (3) An ambiguous reference lists the candidates. (4) An invalid reference shows a clear, localized message.

#### SRCH-02 · Exact text search
`F` · Must · P1 · Approved
Find segments that contain an exact string of the stored text. An option ignores case and diacritics by using normalized forms.
**Acceptance:** (1) Exact substring matches are found in any language. (2) **[Recommended]** In diacritic-insensitive mode, pointed and unpointed Hebrew match each other, and so do accented and unaccented Greek, wherever a normalization is defined.

#### SRCH-03 · Phrase search
`F` · Must · P1 · Approved
Search for an ordered word sequence, entered as a quoted phrase.
**Acceptance:** A quoted phrase returns only segments that contain those words adjacent and in order, using language-appropriate tokenization.

#### SRCH-04 · Language-aware full-text search
`F` · Must · P1 · Approved
Lexical search uses language-specific configurations (stemming where available) and ranks results by relevance.
**Acceptance:** (1) English and Russian queries match inflected forms. (2) Languages without built-in support fall back to documented simple or normalized matching. (3) Results are ranked by relevance.

#### SRCH-05 · Navigation from results
`F` · Must · P1 · Approved
Choosing a result opens the reader at that passage, in that text version, with the passage selected.
**Acceptance:** Activating a result loads the page that contains the passage (server-side pagination) and highlights the passage.

#### SRCH-06 · Result metadata
`F` · Must · P1 · Approved
Every result shows the tradition, work, reference, text version and language, plus a snippet with the match highlighted.
**Acceptance:** Every result displays its actual language and version label. A result from a witness transcription also shows the witness siglum and the kind *transcription*. The match is highlighted with more than color alone.

#### SRCH-07 · Preferred-language ranking
`F` · Must · P1 · Approved
By default, results in the Preferred Content Language rank higher. Results in other languages are not excluded (D-015).
**Acceptance:** (1) With Ukrainian preferred, Ukrainian results appear before other-language results of comparable relevance. (2) Results in other languages still appear unless a filter excludes them.

#### SRCH-08 · Language filter
`F` · Must · P1 · Approved
Users can filter by one or more content languages, or explicitly search all languages.
**Acceptance:** (1) The language filter restricts results. (2) "All languages" and specific languages can both be chosen. (3) The active filter is always visible.

#### SRCH-09 · No silent query translation
`NF` · Must · P1 · Approved
Queries are searched exactly as entered. A UI language change never translates a query. Any future query translation must be opt-in, documented and labeled.
**Acceptance:** (1) No hidden translation or rewriting of query text happens beyond documented normalization. (2) The search UI documents any normalization it applies.

#### SRCH-10 · Search scope
`F` · Must · P1 · Approved (search interface on the tradition page, §9.2) / Recommended (scoping rules)
Search can be global, scoped to one tradition (the tradition page's search interface), or scoped to one work.
**Acceptance:** Search from a tradition page defaults to that tradition. The scope is visible and can be changed.

#### SRCH-11 · Server-side pagination of results
`NF` · Must · P1 · Approved
**Acceptance:** Results are paginated on the server, ordering is stable, and the total count (or a "more results" indicator) is shown.

#### SRCH-12 · Search strategy abstraction
`NF` · Must · P1 · Approved
Reference, exact, phrase, lexical, semantic and hybrid strategies sit behind application-level abstractions (D-005).
**Acceptance:** Adding semantic search (M11+) changes existing API contracts only additively.

#### SRCH-13 · Multilingual semantic query search
`F` · Could · Future · Approved (capability)
A free-text query retrieves semantically related passages across languages and traditions.
**Acceptance:** Results are labeled *semantic match* with their embedding configuration, are never mixed unlabeled with lexical matches, and the query itself is never translated silently.

#### SRCH-14 · Hybrid search
`F` · Could · Future · Approved (capability)
**Acceptance:** The combined lexical and semantic ranking method is documented. Each result shows why it matched.

#### SRCH-15 · Advanced filters
`F` · Could · Future · Approved (capability)
Filters by tradition, collection, work, text version kind, historical period and canonical status.
**Acceptance:** Each filter narrows results on the server and combines with the language filter. Active filters are always visible and can be removed individually.

#### SRCH-16 · Concept-based retrieval
`F` · Could · P3 · Approved
Retrieval by concept or theme, using Phase 3 classification.
**Acceptance:** Selecting a concept returns passages classified under it across traditions. Each passage shows the origin of its classification (AI-generated or curated) and its confidence level.

## 9. Historical Timeline — `TL`

#### TL-01 · Tradition timeline
`F` · Must · P1 · Approved
Each tradition page shows a timeline of the dated events of its works.
**Acceptance:** Every work with at least one dating hypothesis appears. Undated works are listed separately as *undated*, never placed arbitrarily.

#### TL-02 · BCE/CE axis
`F` · Must · P1 · Approved
The axis spans BCE and CE, has no year zero, and uses localized era labels: en *BCE / CE*, uk *до н. е. / н. е.*, ru *до н. э. / н. э.* (D-046).
**Acceptance:** (1) Entries that cross the BCE/CE boundary render correctly. (2) The labels follow the UI language.

#### TL-03 · Approximate dates and ranges
`F` · Must · P1 · Approved
Ranges render as bands, approximate dates as points with a *c.* marker and soft extent, and termini as open-ended markers.
**Acceptance:** (1) Range entries and point entries look clearly different. (2) Uncertainty is conveyed by shape or pattern plus text, never by color alone.

#### TL-04 · Distinct event types
`F` · Must · P1 · Approved
These are separate entry types, each explained in a legend (D-065):
- estimated composition or textual-formation dates, including redaction stages;
- dates of physical surviving witnesses;
- translation dates and edition dates.

**Acceptance:** (1) Each type has its own marker shape and a text label. (2) **[Should]** Users can show or hide types. (3) A witness date is never labeled as a composition date.

#### TL-05 · Disputed chronology
`F` · Must · P1 · Approved
When an event has several hypotheses, all of them are shown (stacked, or behind an expandable *disputed* indicator), each with its type (traditional or scholarly) and its evidence references (D-065).
**Acceptance:** (1) A work with two composition hypotheses shows both, or a *disputed* indicator that expands to both. (2) Each hypothesis shows its sources and evidence references on request.

#### TL-06 · Navigation to works
`F` · Must · P1 · Approved
**Acceptance:** Activating an entry by mouse, touch or keyboard opens the corresponding work.

#### TL-07 · Accessible list alternative
`NF` · Must · P1 · Recommended
The same timeline data is also available as a list or table sorted by date, for screen readers and small screens.
**Acceptance:** Every entry is available in list form with the same information as the graphical view.

#### TL-08 · Scaling across long periods
`NF` · Should · P1 · Approved
The timeline stays meaningful for different traditions and periods. Spans from the first millennium BCE (or earlier) to modern translations must stay readable, for example through zoom or segmented axes.
**Acceptance:** A tradition whose entries span more than 2,500 years remains readable. Any non-linear scaling is visibly indicated.

#### TL-09 · Advanced timeline filtering and cross-tradition timeline
`F` · Could · Future · Approved (capability)
**Acceptance:** Users can filter entries by event type, period, collection and hypothesis type, and can view several traditions on one shared axis. Uncertainty markers and the list alternative (TL-07) are kept.

#### TL-10 · Attestation timeline for a passage or variant
`F` · Could · Future · Approved (D-065). Not part of the MVP.
Selecting a passage or a textual variant shows its historical attestations on a dedicated timeline: dated witnesses, editions and translations.
**Acceptance:**
1. Each point is a dated attestation, with its witness, attestation status (TXH-02) and dating hypothesis.
2. The timeline never infers a precise date of insertion, deletion or editorial modification without sufficient cited evidence. Gaps are shown as gaps.
3. TXH-03 applies.

## 10. Text Reader — `RDR`

#### RDR-01 · Research-oriented reader layout
`F` · Must · P1 · Approved
On desktop, the main reading panel is on the left and the contextual research panel on the right. A header holds the breadcrumb, work title, version selector and language label.
**Acceptance:** At widths of 1280 px and above, both panels sit side by side, with the reading panel wider (**[Recommended]** default ratio about 60/40). The research panel always reflects the selected passage.

#### RDR-02 · Server-side pagination of passages
`F` · Must · P1 · Approved
Passages load from the server page by page. The pagination unit (structural division or fixed segment count) is decided in OQ-25.
**Acceptance:** (1) Works of any size open without loading the whole text. (2) Users can go to the next or previous page and jump to a division. (3) The current position is reflected in the URL.

#### RDR-03 · Default passage selection
`F` · Must · P1 · Approved
Opening a work without a passage reference selects the first visible passage.
**Acceptance:** When a work opens, the first passage on the page is selected and the research panel shows it.

#### RDR-04 · Selection updates the research panel
`F` · Must · P1 · Approved
Selecting any passage (click, tap or keyboard) updates the research panel without a full page navigation. The URL is updated for deep linking.
**Acceptance:** (1) Selecting a passage never reloads the page. (2) The research panel content matches the selection. (3) **[Recommended]** A selection change replaces the current browser history entry; a page change adds a new one.

#### RDR-05 · Direct links to passages
`F` · Must · P1 · Approved
Every passage has a shareable URL. The URL opens it in a specific text version, or in the default version for version-independent (work locus) links.
**Acceptance:** (1) A passage URL loads the correct page and selects the passage. (2) A link without a version applies the default selection policy and shows the fallback notice when one applies.

#### RDR-06 · Breadcrumb navigation
`F` · Should · P1 · Approved
The breadcrumb reads Tradition › (Collection) › Work › Division.
**Acceptance:** The breadcrumb reflects the current position, every element is navigable, and every label is localized.

#### RDR-07 · Version selector and labeling
`F` · Must · P1 · Approved
Users can select any available text version: translations, original-language editions or transcriptions. The active version's language, title, translator or editor, and kind are always visible.
**Acceptance:** (1) The selector lists all publishable versions grouped by language, with original-language versions marked. (2) Switching versions keeps the current passage (through alignment or reference) where possible; otherwise it tells the user. (3) A manual selection persists in the reading context (CLP-06).

#### RDR-08 · Original text section
`F` · Must · P1 · Approved
The research panel shows the aligned original-language passage for the selected passage, when one exists.
**Acceptance:** (1) The aligned original is shown with correct `lang`/`dir` and font. (2) If the work has no original-language version, the panel shows *Original-language text not available*. (3) If one exists but is not aligned, the panel shows *Not aligned* with a link that opens the original version.

#### RDR-09 · Translations section
`F` · Should · P1 · Approved
Shows the selected passage in the other available text versions (aligned), each labeled with its language and version.
**Acceptance:** Aligned passages from other versions are listed, and the user can switch the main reader to any of them.

#### RDR-10 · Similar passages section
`F` · Must · P1 · Approved (delivered from M11)
Shows the stored similar passages for the selected passage: within the work, across works, across traditions and across languages.
**Acceptance:** (1) Each item shows the work, reference, tradition, language, basis of similarity and an AI label. (2) Passages without analysis show a *not yet analyzed* state. (3) Each item opens its passage.

#### RDR-11 · AI analysis section
`F` · Must · P1 · Approved (delivered from M12)
Shows the AI-generated classifications and explanations for the selected passage's relationships, clearly labeled, with evidence and provenance.
**Acceptance:** (1) Uses the AI container, label and icon (INT-04). (2) Cited passages are links. (3) Provenance (model, date, configuration) is available on request. (4) Unanalyzed passages show a *not yet analyzed* state.

#### RDR-12 · Related concepts section
`F` · Could · P3 · Approved
Not rendered until concept classification exists (D-038).
**Acceptance:** The section does not appear in the Phase 1 UI.

#### RDR-13 · Adjustable reading font size
`F` · Should · P1 · Approved
**Acceptance:** At least five size steps, applied to the reading text and research-panel text excerpts. The setting persists locally.

#### RDR-14 · Reading typography
`NF` · Must · P1 · Approved
Reading text uses a serif font, comfortable line height, limited line length, and fonts and sizes suited to each script (see UI_UX_GUIDELINES §4).
**Acceptance:** The Phase 1 scripts render without missing glyphs, using the reading typography tokens: Greek (including polytonic), Coptic, Han (Classical Chinese), Devanagari, diacritic-rich romanized Pali, Sanskrit or Gāndhārī, and Kharoṣṭhī if used. Pointed Hebrew is also covered, as a general capability needed in Phase 2.

#### RDR-15 · Selected-passage highlighting
`F` · Must · P1 · Approved
**Acceptance:** The selected passage has a background tint, a side marker meeting the 3:1 non-text contrast ratio, and a programmatic state for assistive technology.

#### RDR-16 · Provenance and license display
`F` · Must · P1 · Approved (traceable provenance, licensing) / Recommended (placement in the reader)
The reader shows the source, license, attribution text and revision of the active text version.
**Acceptance:** An *About this text* panel is reachable from the reader header. Any attribution the license requires is visible wherever the license demands it.

#### RDR-17 · Work and version metadata
`F` · Must · P1 · Approved
Shows the work title (localized and original), attribution, typed dates, language, translator or editor, and translation basis.
**Acceptance:** The metadata panel shows these fields together with their uncertainty markers (INT-07).

#### RDR-18 · Keyboard navigation
`NF` · Should · P1 · Approved (keyboard access, §9.8) / Recommended (specific interactions)
**Acceptance:** The whole reader works without a mouse. Users can move the selection between passages, change pages, open the version selector and reach the research panel by keyboard, with visible focus at every step.

#### RDR-19 · Parallel reading
`F` · Could · Future · Approved (capability)
Side-by-side display of several text versions, works or traditions, optionally with synchronized scrolling.
**Acceptance:** Not part of the MVP. The alignment model and the reading context must not prevent it.

#### RDR-20 · Adjustable panel widths
`F` · Could · Future · Approved (capability)
**Acceptance:** Users can resize the reading and research panels, by mouse or keyboard, within minimum widths. The layout persists locally.

#### RDR-21 · Word-level lexical and morphological view
`F` · Could · Future · Approved (capability)
Selecting a word in an original-language text shows its lemma, morphology and dictionary meanings from licensed sources.
**Acceptance:** Dictionary meaning, grammatical analysis, contextual interpretation, published translation and AI explanation appear as visually distinct, labeled categories.

#### RDR-22 · Reader on small screens
`F` · Must · P1 · Approved
On tablets and phones the research panel becomes a tab, drawer or bottom sheet. Reading and selection stay fully functional.
**Acceptance:** At a width of 360 px the user can read, select a passage, open the research panel and change the version.

#### RDR-23 · Witnesses section
`F` · Must · P1 · Approved (D-063)
The research panel lists the manuscript witnesses relevant to the selected passage. Each shows its attestation status (TXH-02), its reading where present, its dating hypothesis and a link that opens the transcription.
**Acceptance:**
1. Witnesses that cover the passage appear with status and reading. Witnesses that do not cover it can be shown as *outside manuscript coverage* on request.
2. A passage with no witness data shows an explicit state.
3. External archive links open outside the app (D-066).

#### RDR-24 · Displaying fragmentary transcriptions
`F` · Must · P1 · Approved (D-063)
Lacunae, damaged or uncertain letters and editorial supplements in transcriptions are visibly and accessibly marked, and never silently filled.
**Acceptance:** Each kind of marking has its own visual treatment plus a text alternative for screen readers. Supplied text can be told apart from what the witness actually shows.

#### RDR-25 · Parallels section and visible relationship provenance
`F` · Must · P1 · Approved (D-059, LIB-17; refined by D-110 on 2026-11-20)
Shows relationships of the selected passage with their origin explicit: published-research parallels and AI-proposed candidates remain distinguishable even when presented within a shared Parallels area. AI similarity alone is not an established textual relationship. Exact layout and wording await the owner's UI review; D-110 is not design acceptance.
**Acceptance:**
1. Each item shows the work, reference, language and tradition, with a visible origin label.
2. Research-based items name the supporting author/publication and provide an accessible precise citation/link. If several studies support an item, preserve each attribution rather than a generic “research says”.
3. AI-proposed items carry an explicit AI label and accessible generation provenance (model/version, method and source passages under existing CAI requirements). Never present an AI proposal as a published scholarly conclusion.
4. Research support and AI discovery are separate provenance facts; an item supported by both retains both. Other origins, if introduced, must also be explicit, never silently classified as research or AI.
5. Under D-111, M09 reviews only placement/navigation and unavailable states. The dedicated M11–M12 block reviews the complete concept and UI mockup before implementation, including grouping relative to RDR-10 and en/uk/ru wording. No AI runtime or new import is authorized by this UI requirement.
## 11. Comparative AI — `CAI`

#### CAI-01 · Local AI
`NF` · Must · P1 · Approved
All Phase 1 AI features run on local inference (D-018).
**Acceptance:** With no cloud AI available, embeddings, similarity, classification and explanations all work.

#### CAI-02 · Provider independence
`NF` · Must · P1 · Approved
AI sits behind application interfaces for embedding generation, candidate retrieval, passage analysis and research answer generation (D-030).
**Acceptance:** Replacing the runtime or model changes only infrastructure adapters and configuration.

#### CAI-03 · Multilingual embeddings
`F` · Must · P1 · Approved
Embeddings are generated with a multilingual model for the analysis units of published text versions.
**Acceptance:** All analysis units of the configured versions get embeddings. Generation runs as a background job with visible progress.

#### CAI-04 · Embedding storage and versioning
`F` · Must · P1 · Approved
Embeddings are stored apart from text, together with their configuration (model ID and version, dimension, unit strategy).
**Acceptance:** Every vector references its configuration and its text version revision. Deleting all embeddings leaves the texts untouched.

#### CAI-05 · Multiple configurations and reindexing
`F` · Should · P1 · Approved
**Acceptance:** A new configuration can be computed alongside an old one. Switching the active configuration never mixes embedding spaces. A reindex job is available.

#### CAI-06 · Similar passage retrieval
`F` · Must · P1 · Approved
Candidates are retrieved within the same work, across works, across traditions and across languages.
**Acceptance:** For a selected passage, candidates can be retrieved in each scope (where data exists) using scope filters. Scores are only ever compared within one configuration.
*Deployment note (D-099, D-100, 2026-10-25):* retrieval runs in local AI processing. The initial public deployment has no embeddings or vector indexes, so it shows prepared results published from local processing (RDR-10). What is published is open (OQ-56).

#### CAI-07 · Contextual analysis units
`F` · Must · P1 · Approved
Analysis units can be passage ranges or context windows, not only single verses (D-026).
**Acceptance:** The unit strategy can be configured per work or reference scheme, and results map back to displayable passages.

#### CAI-08 · Relationship classification
`F` · Must · P1 · Approved
Additional models or methods evaluate candidates and classify them using the provisional taxonomy ([glossary](history/DOMAIN_GLOSSARY.md) §3.8). Similarity alone never produces *equivalent*, *contradiction* or *influence*.
**Acceptance:** (1) Each classified relationship stores its type, confidence level, explanation, method and provenance. (2) Unclassified candidates are shown as *similar by embedding only*, never as a typed relationship.

#### CAI-09 · Explanations with evidence
`F` · Must · P1 · Approved
Each AI explanation cites the passages it relies on and notes linguistic or historical limits.
**Acceptance:** (1) Explanations reference both passages by version and reference. (2) When the comparison was made on translations rather than originals, the explanation says so. (3) Explanations involving textual differences follow TXH-03 and INT-09.

#### CAI-10 · Persisted relationships
`F` · Must · P1 · Approved
**Acceptance:** Opening a passage reads stored results. Ordinary page views never trigger inference (D-031).

#### CAI-11 · Asynchronous analysis
`F` · Must · P1 · Approved
**Acceptance:** Analysis jobs run in the background with status, progress, retries and recovery after restart (D-032).

#### CAI-12 · Reanalysis after changes
`F` · Should · P1 · Approved
When a model, prompt or configuration changes, results can be recomputed. Earlier results are marked *superseded* and kept for traceability.
**Acceptance:** Superseded results are hidden by default but can be retrieved.

#### CAI-13 · Historical influence needs sourced evidence
`NF` · Must · P1 · Approved
AI may flag *possible historical influence* only as a hypothesis worth investigating. Claiming influence requires source-attested evidence.
**Acceptance:** (1) No AI result is labeled as established influence. (2) UI wording for AI-flagged influence always says "possible".

#### CAI-14 · Translation vs. original comparison
`F` · Could · Future · Approved (capability)
Compares how translations render a passage relative to the original-language text.
**Acceptance:** Results are labeled as AI-generated and grounded in aligned passages.

#### CAI-15 · Not-yet-analyzed state
`F` · Must · P1 · Approved
**Acceptance:** A passage without analysis shows an explicit state. An empty list must never imply "no relationships exist".

#### CAI-16 · Lexically grounded word explanations
`F` · Should · Future · Approved
Word-level explanations rely on lexical and morphological data. LLM explanations are clearly separated, and an LLM never invents ancient word meanings or grammar (§5.5 of the brief).
**Acceptance:** Where no lexical data exists, the UI says so instead of showing meanings an LLM produced.

#### CAI-17 · Quality evaluation before exposure
`NF` · Should · P1 · Recommended
Before classifications and explanations appear in the UI, model quality is checked on a small, owner-reviewed sample, and the limitations are documented.
**Acceptance:** Evaluation notes (model, sample, observed failure modes) are recorded in the docs before M12 is signed off.

#### CAI-18 · Structured results and explanation localization
`F` · Must · P1 · Approved (D-049, D-056) / Recommended (mechanism, R-18)
Phase 1 explanations describe relationships between passages (D-056). Where practical, analysis keeps four things apart:
- language-independent structured results: type, confidence, method;
- evidence and source-passage references;
- human-readable explanations;
- localized representations of those explanations.

Explanations do **not** have to be generated in every UI language during analysis. On-demand localization with persistent caching should be considered (R-18). Pre-generating languages is an optional optimization.
**Acceptance:**
1. Relationship type, confidence and evidence references are stored independently of any language.
2. Each explanation text records its language, provenance and AI label. A localized version also records the explanation it was derived from.
3. If no explanation exists in the UI language, the UI shows one in another language with a language marker, or produces a localization if that is implemented. It never shows a mix of languages silently.
4. AI-localized explanations are labeled as AI-generated, and AI translations are never presented as published translations (INT-04).

*Reconciliation needed (D-101, 2026-10-25):* the initial public deployment has no AI runtime (D-099), so it cannot localize on demand. The mechanism (R-18) must be reconciled in OQ-31. Pre-generating explanations during local processing is a candidate, not a decision. The acceptance criteria above are unchanged.

## 12. AI Research Assistant — `RA`

#### RA-01 · Research questions
`F` · Must · P3 · Approved
Users ask complex natural-language questions, such as the examples in [PRODUCT_VISION](PRODUCT_VISION.md).
**Acceptance:** The assistant accepts questions in en, uk and ru, and returns structured answers.

#### RA-02 · Evidence-based answers
`F` · Must · P3 · Approved
Answers cite specific passages from the corpus, identified by text version and reference.
**Acceptance:** Every primary-source statement has at least one citation that opens the reader.

#### RA-03 · Separation of epistemic categories
`F` · Must · P3 · Approved
Statements are categorized (INT-05) and visually separated. Traditional and academic interpretations are attributed to sources. The assistant never declares which religion is true and never tells users what to believe (INT-09).
**Acceptance:** Every statement shows its category. Every interpretation shows its source. No answer contains a truth verdict on a religion.

#### RA-04 · Uncertainty and insufficient evidence
`F` · Must · P3 · Approved
**Acceptance:** When the corpus lacks evidence, the answer says so explicitly. Sources are never invented.

#### RA-05 · Citation verification
`F` · Must · P3 · Approved
Every citation is checked against the corpus before display.
**Acceptance:** Every displayed citation resolves. Citations that cannot be verified are removed or visibly flagged.

#### RA-06 · Answer language
`F` · Must · P3 · Approved
Answers use the UI language by default. An explicit user request for another language overrides it.
**Acceptance:** A new question asked after a UI language change is answered in the new language by default. An explicit request for another language is honored.

#### RA-07 · Language tracking
`F` · Must · P3 · Approved
The assistant records the question language, answer language, languages of the retrieved passages and original languages of the works.
**Acceptance:** Answer metadata lists these. Evidence passages appear in their actual language, with labels.

#### RA-08 · Labeling AI translations
`F` · Must · P3 · Approved
**Acceptance:** AI renderings of passages inside answers are labeled *AI-generated* and are never presented as published translations. Published translations appear with their identity.

#### RA-09 · Traceability
`F` · Must · P3 · Approved
**Acceptance:** Each answer records the model and version, prompt or method version, retrieval parameters, retrieved passages and timestamp (INT-06).

#### RA-10 · Foundations in Phase 1
`NF` · Must · P1 · Approved
The Phase 1 data model already supports the citations, epistemic categories, provenance and language metadata that the assistant needs (D-002).
**Acceptance:** The M03 domain model review confirms this support. No Phase 3 feature requires redesigning Phase 1 identifiers.

#### RA-11 · Conversational interface
`F` · Could · P3 · Approved (capability)
**Acceptance:** Follow-up questions keep the conversation context, and every answer meets RA-02 to RA-09.

## 13. Infrastructure — `INF`

#### INF-01 · .NET / ASP.NET Core backend
`NF` · Must · P1 · Approved
**Acceptance:** The backend is an ASP.NET Core application on the chosen .NET version (OQ-01).

#### INF-02 · Separate Blazor + MudBlazor frontend
`NF` · Must · P1 · Approved
**Acceptance:** The frontend is its own project and deployable unit, and talks to the backend only through API contracts (D-021).

#### INF-03 · Modular monolith with Onion Architecture and CQRS
`NF` · Must · P1 · Approved
**Acceptance:** M04 documents the module boundaries and layer rules, and the solution structure follows them. Domain references no infrastructure, web or AI packages. Application references no database provider, web framework or AI SDK; it may use the provider-independent EF Core package through `IAppDbContext` (owner answer to OQ-53, M04A). Commands and queries are separate.

#### INF-04 · Custom Mediator
`NF` · Must · P1 · Approved
**Acceptance:** Request/response dispatch with handler resolution through DI. No MediatR or other third-party mediator package appears in any project (checked against package references).

#### INF-05 · Docker Compose environment
`NF` · Must · P1 · Approved
**Acceptance:** With the documented prerequisites, `docker compose up` starts the database, API and frontend (and the AI runtime once introduced) on a clean machine.
*Note (D-098–D-100, 2026-10-25):* the Compose configuration lives under `backend/` (D-098). The AI runtime belongs to local AI processing on the owner's computer (D-100) and is not part of the initial public deployment (D-099).

#### INF-06 · Durable background processing
`NF` · Must · P1 · Approved
**Acceptance:** Jobs survive application restarts. Status, progress, retries and errors can be queried (D-032).

#### INF-07 · Replaceable local AI runtime
`NF` · Must · P1 · Approved
**Acceptance:** The runtime endpoint and models come from configuration, never hardcoded. **[Recommended]** When the AI runtime is down, the application still starts and serves library features, and AI features show an *unavailable* state.

#### INF-08 · Infrastructure simplicity
`NF` · Must · P1 · Approved
**Acceptance:** No excluded component (D-035) is present without a decision record.

#### INF-09 · Configuration and secrets
`NF` · Must · P1 · Approved (owner, 2026-12-25; §29)
**Acceptance:** `.env.example` documents every variable. The repository contains no secrets. Configuration is validated at startup, and failures stop startup with clear messages.

#### INF-10 · Health checks
`NF` · Should · P1 · Approved (owner, 2026-12-25; §29)
**Acceptance:** The API exposes liveness and readiness endpoints, with readiness covering database connectivity. AI runtime reachability is reported separately.

#### INF-11 · Structured logging
`NF` · Should · P1 · Approved (owner, 2026-12-25; §29)
**Acceptance:** Logs are structured and correlated per request and per job. No secrets or personal data are logged.

#### INF-12 · Verification strategy
`NF` · Must · P1 · Approved (D-050, D-141)
Permanent unit tests are allowed (D-141, 2026-12-24). Automated smoke checks are used for technical verification. Integration tests are written where functionality or data-integrity risks justify them, for example the import pipeline, migrations, alignment and reference resolution. UI end-to-end tests follow in Phase 2 (INF-13).
**Acceptance:**
1. The unit tests run without Docker and pass before a change is reported as done.
2. Each milestone has automated smoke checks for its technical behavior, such as health, API and startup checks.
3. Every integration test states the risk it covers.
4. Every implementation report lists the verification actually performed, with results.

#### INF-13 · UI tests
`NF` · Must · P2 · Approved
**Acceptance:** A UI testing tool, with Playwright as the candidate, is evaluated and adopted, and automated tests cover the main MVP journeys (M15, D-020).

#### INF-14 · Project documentation
`NF` · Must · P1 · Approved
**Acceptance:** The backend and frontend projects each contain a `README.md`. The rules for agents are in `.claude/policy.md` and `.claude/rules/`, and the root `CLAUDE.md` points to them (D-142).

#### INF-15 · Explicit API contracts
`NF` · Must · P1 · Approved (explicit contracts) / Recommended (OpenAPI, R-16)
**Acceptance:** The API is described by an OpenAPI document, and the frontend uses only documented endpoints.

#### INF-16 · Local performance baseline
`NF` · Should · P1 · Recommended
**Acceptance:** On the development machine with the initial corpus: a reader page request returns in under about 500 ms at p95, and a lexical search in under about 1.5 s at p95, both excluding cold start. Measured during smoke checks.

#### INF-17 · Version control
`NF` · Must · P1 · Approved (D-048)
All work uses Git and the official GitHub repository `https://github.com/serhii-pitenko-dev/ReligionTexts.git`, with default branch `main`.
**Acceptance:**
1. `origin` points to the official repository.
2. `.gitignore` excludes build outputs, IDE state, environment files, secrets, local AI models, downloaded corpora, generated datasets, database files and Docker volumes.
3. Staged changes are checked for secrets and large files before every commit.
4. No force pushes and no history rewriting of shared branches.

#### INF-18 · Multi-user readiness
`NF` · Must · P1 · Approved (D-054) / Recommended (criteria)
Phase 1 is local-first and private, but nothing in the architecture may prevent a later deployment for multiple users.
**Acceptance:** **[Recommended]**
1. Per-user state (preferences, future notes) is scoped by a user or anonymous identity, never by global singletons.
2. The API keeps no per-user state on the server between requests, unless that state is documented.
3. No address or "single user" assumption is hardcoded in the core.
4. Phase 2 authentication can be added without redesigning the domain model.

## 14. Data Storage — `DATA`

#### DATA-01 · PostgreSQL as primary database
`NF` · Must · P1 · Approved
**Acceptance:** All structured data lives in a single PostgreSQL database (D-003).
*Scope (D-127, 2026-12-24):* the analysis results also live in this database, in the functional schemas `processing`, `embeddings` and `semantics` (implemented in source, not applied; [§28](#28-review-notes-the-owners-14-decisions-m121-2026-12-24)). *Scope (D-098, D-100, 2026-10-25):* this is the one PostgreSQL database dedicated to Religious Texts, not shared with another application. Future local AI processing may keep its embeddings, intermediate results, job state and model metadata in its own storage (OQ-55). The prepared results it publishes live in this database.

#### DATA-02 · pgvector for embeddings
`NF` · Must · P1 · Approved
**Acceptance:** The `vector` extension is enabled, and similarity queries are served by pgvector (D-004).
*Scope (D-127, 2026-12-24):* the application database stores vectors as `real[]` without pgvector, because the site reads only precomputed results; a local database with pgvector can index the same column by an expression. *Scope (D-099, D-100, 2026-10-25):* this applies where embeddings are stored and queried, which is future local AI processing. The initial public database does not need the `vector` extension (D-099). Whether the local storage uses PostgreSQL with pgvector is open (OQ-55); another technology would need its own decision record (D-035, D-081).

#### DATA-03 · Full-text search and `pg_trgm`
`NF` · Must · P1 · Approved
**Acceptance:** Lexical search uses PostgreSQL FTS and trigram indexes. No external search engine exists (D-005).

#### DATA-04 · Relationships in PostgreSQL
`NF` · Must · P1 · Approved
**Acceptance:** Relationships between passages, works and concepts are stored relationally, with no graph database (D-033).

#### DATA-05 · File storage outside the database
`NF` · Must · P1 · Approved
**Acceptance:** Large source files, images, PDFs and original import files can be stored outside PostgreSQL (there is no manuscript image viewer in Phases 1–3, D-066), preferably in local file storage or Docker volumes. Each has a metadata record: identity, origin, content hash (where appropriate), import metadata, license and links to database records (D-034).

#### DATA-06 · Separation of authentic and derived data
`NF` · Must · P1 · Approved
**Acceptance:** Derived data (normalized forms, indexes, embeddings, AI results, counts) is stored separately from authentic text and can be regenerated (D-027).

#### DATA-07 · Path to object storage
`NF` · Could · Future · Approved
**Acceptance:** All file access goes through a file-store abstraction.

#### DATA-08 · Versioned migrations
`NF` · Must · P1 · Recommended
**Acceptance:** Schema changes happen only through migrations. Verification applies them successfully both to an empty database and on top of the previous schema version.

#### DATA-09 · Backup and restore
`NF` · Should · P1 · Recommended
**Acceptance:** A documented procedure backs up and restores the database volume and the source files, and it has been run successfully at least once (M08).

#### DATA-10 · Job metadata persistence
`NF` · Must · P1 · Approved
**Acceptance:** Job records keep their status history and error details for troubleshooting.

#### DATA-11 · Criteria for graph storage
`NF` · Should · Future · Approved
**Acceptance:** The criteria are documented (TECHNICAL_CONSTRAINTS §7.4) and revisited during Phase 3 planning.

#### DATA-12 · Historical date storage
`NF` · Must · P1 · Approved
**Acceptance:** Historical dates use a BCE-capable representation with precision and qualifiers. `DateTime` is never used for them (TECHNICAL_CONSTRAINTS §5).

## 15. UI/UX — `UX`

#### UX-01 · Modern Academic visual direction
`NF` · Must · P1 · Approved
**Acceptance:** Screens pass the review checklist in UI_UX_GUIDELINES §1: content first; no devotional imagery, heavy gradients or heavy animation; not a dense dashboard (D-009).

#### UX-02 · Centralized theme with the approved palette
`NF` · Must · P1 · Approved
**Acceptance:** Every color comes from the MudBlazor theme or design tokens. The base colors match D-010 exactly. No component hardcodes a color.

#### UX-03 · Light and dark themes
`F` · Must · P1 · Approved
**Acceptance:** A theme switcher sits in the main layout and the choice persists locally (D-011). **[Recommended]** With no stored choice, the theme follows the OS preference, and the page never flashes the wrong theme on load.

#### UX-04 · Typography
`NF` · Must · P1 · Approved
**Acceptance:** The UI uses a sans-serif font and reading text a serif font. Every font is licensed for redistribution, with its license file included. Fallbacks cover Latin (including diacritics), Cyrillic, Greek, Hebrew and Devanagari (D-037).

#### UX-05 · Home page layout
`F` · Must · P1 · Approved
**Acceptance:** Three areas: left navigation, a wide central traditions area, and a right panel about as wide as the left one. In the first iteration only the center is functional, and the reserved right panel shows no interactive controls.

#### UX-06 · Tradition cards
`F` · Must · P1 · Approved
**Acceptance:** In Phase 1 the home page shows **Christianity and Buddhism only** (D-067). Each has a symbol or icon, a short introduction and a clickable element leading to the tradition page, all with equal visual treatment (INT-01). Judaism and Hinduism cards are added in Phase 2 (D-061).

#### UX-07 · Tradition page
`F` · Must · P1 · Approved
**Acceptance:** Shows the tradition's name, description, search interface, historical timeline and list of works.

#### UX-08 · Works list metadata
`F` · Must · P1 · Approved
**Acceptance:** Each work shows its title, author or attribution, typed date or range, character count (with its version), original language where known, and the availability of translations and original-language material. Long lists are paginated on the server.

#### UX-09 · No misleading controls
`NF` · Must · P1 · Approved
**Acceptance:** No enabled-looking control exists for an unimplemented feature. Reserved areas are non-interactive (D-038).

#### UX-10 · Responsive design
`NF` · Must · P1 · Approved
**Acceptance:** Layouts work on desktop, tablet and phone, with side panels becoming tabs, drawers or stacked sections on small screens (D-036). **[Recommended]** Breakpoints: desktop 1280 px and wider, tablet 600–1279 px, phone under 600 px. The page never scrolls horizontally at 360 px.

#### UX-11 · Accessibility
`NF` · Must · P1 · Approved (accessibility) / Recommended (WCAG 2.2 AA target, R-11)
**Acceptance:**
- Full keyboard operation with visible focus indicators.
- Accessible names for all controls.
- Contrast of at least 4.5:1 for text and 3:1 for non-text elements.
- `lang` and `dir` set on mixed-language content.
- Checked with an automated tool plus a manual keyboard pass for each new screen.

#### UX-12 · UI states
`F` · Must · P1 · Approved
**Acceptance:** Every data-driven view has designed, localized states for loading, empty, error, no results, unavailable translation, unavailable original and not yet analyzed (UI_UX_GUIDELINES §16).

#### UX-13 · Authentic vs. AI content
`F` · Must · P1 · Approved
**Acceptance:** AI content always uses the same container, label and icon. Authentic text never appears inside an AI container, and AI text never appears outside one (INT-04).

#### UX-14 · Reusable components and design system
`NF` · Must · P1 · Approved
**Acceptance:** Recurring elements are each implemented once and reused: passage view, language badge, metadata list, state panels, AI container, historical date display.

#### UX-15 · Color usage rules
`NF` · Must · P1 · Approved
**Acceptance:** No information is conveyed by color alone. No religion gets its own color without a recorded rationale (D-047).

#### UX-16 · Interactive UI prototype
`NF` · Should · P1 · Approved (prototype content: brief §13.4, D-055). The milestone itself (M05) is recommended by the owner.
The interactive prototype is a functional UI implementation, so multilingual support applies to it in full (D-055).
**Acceptance:** The prototype shows the Modern Academic design, light and dark themes, responsive behavior, en/uk/ru language switching and localized interface elements, using clearly labeled demonstration data (INT-03).

#### UX-17 · Future UI capabilities
`F` · Could · Future · Approved (capability)
These are deliberately not implemented early: Research Workspace, resizable panels, interactive relationship graphs, advanced timeline filtering, the passage or variant attestation timeline (TL-10), AI conversational interface, personal notes and saved research, reading preferences synced with accounts, AI-assisted thematic exploration. A **manuscript image viewer is not planned for Phases 1–3** (D-066).
**Acceptance:** None of these appear in the UI before they are scheduled (UX-09). Each one gets its own requirements and acceptance criteria when it is planned.

## 16. Localization — `L10N`

All requirements in this group are **mandatory Phase 1** requirements. None may be deferred (D-012).

#### L10N-01 · Three UI languages from the first functional UI implementation
`F` · Must · P1 · Approved
**Acceptance:** English (`en`), Ukrainian (`uk`) and Russian (`ru`) are fully available from the **first functional UI implementation**, the interactive M05 prototype, and in every later UI (D-055). A release never ships a partially translated screen; a missing resource key fails verification.

#### L10N-02 · Complete UI coverage
`F` · Must · P1 · Approved
**Acceptance:** All of the following are localized:
- navigation and menus;
- buttons and forms;
- page titles and section headings;
- search controls and filters;
- historical timeline labels;
- reader controls;
- metadata labels;
- validation messages;
- loading, empty and error states;
- AI analysis labels;
- settings and language selection;
- general application messages.

#### L10N-03 · Standard .NET localization, no hardcoded strings
`NF` · Must · P1 · Approved
**Acceptance:** User-facing strings come only through `IStringLocalizer` and `.resx` resources (D-017). **[Recommended]** A key-completeness check confirms that every key exists in `en`, `uk` and `ru`.

#### L10N-04 · Language selector
`F` · Must · P1 · Approved
**Acceptance:** The selector sits in the main layout on every page and lists **English, Українська, Русский** in their native forms. It shows the current language and is keyboard accessible (D-041). **[Recommended]** It uses no national flags.

#### L10N-05 · Change at any time, persist everywhere
`F` · Must · P1 · Approved
**Acceptance:** Switching applies to the whole UI and keeps the current route and reading context. The choice persists across navigation, page refreshes and new browser sessions (D-013).

#### L10N-06 · First-visit detection
`F` · Must · P1 · Approved
**Acceptance:** With no stored preference, the browser's preferred languages are checked in order, and the first supported one (matched by primary language subtag) is used. Otherwise English is used. **[Recommended]** One supported language is never inferred from a different, unsupported locale.

#### L10N-07 · Extensibility
`NF` · Must · P1 · Approved
**Acceptance:** Adding a UI language needs only new resource files, culture registration and a selector entry.

#### L10N-08 · Separation of the three content types
`NF` · Must · P1 · Approved
**Acceptance:** UI resources (`.resx`), localized bibliographic metadata (database) and religious text translations (text versions) are stored and handled separately. No religious text lives in `.resx`, and no UI strings live in metadata.

#### L10N-09 · Localized metadata with documented fallback
`F` · Must · P1 · Approved
**Acceptance:** The fallback order for missing localized metadata is documented. Recommended order: UI language → English → original or any available language. A fallback value shows a visible language marker. Machine-translated values, if ever allowed (OQ-16), are labeled. A fallback is never presented as a professional translation.

#### L10N-10 · Locale-aware formatting
`F` · Must · P1 · Approved
**Acceptance:** Numbers such as character counts and modern dates such as import dates use UI-culture formatting. Historical dates use localized era terms and qualifiers (*c.* / *бл.* / *ок.*).

#### L10N-11 · Unicode, scripts and right-to-left text
`NF` · Must · P1 · Approved (RTL confirmed as mandatory by D-069)
**Acceptance:** Latin (with diacritics), Cyrillic, Greek (including polytonic), Coptic, Han (Classical Chinese), Devanagari and pointed Hebrew (RTL) render correctly. RTL passages render right-to-left inside the LTR UI, with correct punctuation and numerals. Text containers carry the correct `lang` and `dir`. RTL support stays a Phase 1 capability even though Hebrew content arrives in Phase 2 (D-061). It is verified with authentic RTL samples, for example Syriac or Kharoṣṭhī witnesses if included, or labeled samples in the prototype.

#### L10N-12 · BCP 47 language tags
`NF` · Must · P1 · Approved
**Acceptance:** Every text version and every localized metadata value carries a valid BCP 47 tag. Language display names are localized into the UI languages.

#### L10N-13 · Account sync of language preferences
`F` · Should · P2 · Approved (optional)
**Acceptance:** After signing in, the user can opt in to syncing UI language, content language and theme. Local preferences keep working without an account (D-042).

#### L10N-14 · Phase 1 localization acceptance criteria
`F` · Must · P1 · Approved
Multilingual support is mandatory from the first functional UI implementation (D-055). Every UI milestone, from the M05 prototype onward, must let a user:
1. Open Religious Texts.
2. Switch the interface between English, Ukrainian and Russian.
3. See navigation and other implemented UI elements translated.
4. Open a religious tradition.
5. Open a work.
6. Automatically receive an available translation in the preferred content language.
7. Manually select another available translation.
8. Access original-language text independently of the UI language.
9. Change the UI language without losing an explicitly selected content language preference.
10. Refresh the page without losing language settings.

**Acceptance:**
- **M05 prototype:** criteria 1–5, 9 and 10 are demonstrated, along with 6–8 where the labeled demonstration data allows it.
- **M09**, the first UI release on real imported data, **and every later UI milestone:** all ten criteria are verified on real data and reported.

These criteria are mandatory, not optional enhancements.

#### L10N-15 · Terminology consistency
`NF` · Should · P1 · Recommended (provisional status of terms: Approved, D-075)
**Acceptance:** A terminology table is maintained ([TERMINOLOGY](TERMINOLOGY.md), which took over the term table of UI_UX_GUIDELINES §17), and domain terms are translated consistently. The owner reviews the `uk` and `ru` wording before M09 sign-off. Proposed Ukrainian and Russian **textual-criticism terms stay provisional and reviewable** (D-075, OQ-39). Documentation never presents them as final, approved terminology until the review is recorded.

## 17. Content Language Preferences — `CLP`

#### CLP-01 · Preferred Content Language as a separate setting
`F` · Must · P1 · Approved
**Acceptance:** Settings offer two separate controls: *Interface language* and *Preferred language of texts* (D-014).

#### CLP-02 · Follows the UI language by default
`F` · Must · P1 · Approved
**Acceptance:** Without an explicit choice, the preferred content language equals the UI language and changes with it. The setting shows *Same as interface language* (D-040).

#### CLP-03 · Explicit preference is preserved
`F` · Must · P1 · Approved
**Acceptance:** A user with an English UI who explicitly chooses Russian texts, then switches the UI to Ukrainian, still gets Russian texts. The user can return to *Same as interface language* at any time.

#### CLP-04 · Default text version selection
`F` · Must · P1 · Approved (order) / Recommended (tie-breakers)
**Acceptance:** The order is: explicit selection in the reading context → Preferred Content Language → English → deterministic fallback (D-039). The same inputs always give the same result. Tie-breakers follow UI_UX_GUIDELINES §20.

#### CLP-05 · The actual selection is always displayed
`F` · Must · P1 · Approved
**Acceptance:** The reader header always shows the language and version name. When the version is not in the preferred content language, a fallback notice explains why. A fallback is never presented silently as the preferred language.

#### CLP-06 · Manual selection
`F` · Must · P1 · Approved
**Acceptance:** Any available version, translation or original, can be selected. The choice stays active for the reading context (encoded in the URL), including across UI language changes and page refreshes.

#### CLP-07 · All translations accessible
`F` · Must · P1 · Approved
**Acceptance:** The version selector and the availability summaries list every publishable version, including original-language witnesses and transcriptions, whatever the UI and preferred languages are (D-016, D-064).

#### CLP-08 · Original-language access
`F` · Must · P1 · Approved
**Acceptance:** Original-language versions and witness transcriptions can be opened in the reader and shown in the research panel whatever the UI and preferred languages are (D-064). They are never auto-translated.

#### CLP-09 · Clear unavailability, no AI-generated originals
`F` · Must · P1 · Approved
**Acceptance:**
- When no original-language text exists, the reader shows an explicit state.
- A translation is never labeled as the original.
- When the original is lost, the *earliest attested language* is labeled as such.
- AI never generates an "original".

#### CLP-10 · Understandable settings
`F` · Must · P1 · Approved
**Acceptance:** The settings use plain-language labels plus helper text that explains the difference between interface language and text language (UI_UX_GUIDELINES §19). They are understandable without knowing the domain terminology.

#### CLP-11 · Local persistence
`F` · Must · P1 · Approved
**Acceptance:** The preferred content language, including the *same as interface* state, is preserved locally and survives navigation, refreshes and new sessions (D-042). **[Recommended]** It is stored in browser local storage (R-17).

## 18. Security — `SEC`

#### SEC-01 · Administrative operations protected before authentication
`NF` · Must · P1 · Recommended
**Acceptance:** Import and administrative operations cannot be reached through the public HTTP surface. They use a local-only binding, a CLI, or a configuration switch that disables them, and the mechanism is documented (R-13).

#### SEC-02 · Secrets management
`NF` · Must · P1 · Recommended
**Acceptance:** The repository contains no secrets. Secrets come from environment variables or user secrets.

#### SEC-03 · Input validation and injection safety
`NF` · Must · P1 · Approved (owner, 2026-12-25; §29)
**Acceptance:** The API validates inputs (reference strings, pagination parameters, filters). SQL is always parameterized. Source and AI text is never rendered as raw, unsanitized HTML.

#### SEC-04 · License-aware exposure
`F` · Should · P1 · Recommended
**Acceptance:** Text versions carry exposure permissions taken from their rights evaluation. A configuration switch hides restricted versions in a public deployment mode (OQ-14).

#### SEC-05 · Safe processing of imported files
`NF` · Must · P1 · Recommended
**Acceptance:**
- File size limits are enforced.
- XML is parsed without DTD or external-entity resolution.
- Archive extraction is protected against path traversal.
- Imported content is never executed.

#### SEC-06 · AI prompt hygiene
`NF` · Should · P1 · Recommended
**Acceptance:** Source and retrieved texts enter prompts as delimited data. AI output is rendered as sanitized text. Prompts are versioned.

#### SEC-07 · Authentication
`F` · Must · P2 · Approved
**Acceptance:** Users can sign in. The mechanism is decided during Phase 2 planning.

#### SEC-08 · Authorization
`F` · Must · P2 · Approved
**Acceptance:** Administrative operations require an administrative role. **[Recommended]** At least two roles: reader and curator/administrator.

#### SEC-09 · Personal data minimization
`NF` · Must · P2 · Recommended
**Acceptance:** Only the data needed for accounts and preferences is stored, and that data is documented.

#### SEC-10 · Dependency hygiene
`NF` · Should · P1 · Recommended
**Acceptance:** Only stable, maintained packages with compatible licenses are used. A known-vulnerability check (`dotnet list package --vulnerable`) is part of verification.

## 19. Future User Features — `USR`

#### USR-01 · Personal accounts
`F` · Must · P2 · Approved
**Acceptance:** Users can create an account, sign in and out, and delete the account together with its personal data (SEC-09).

#### USR-02 · Preference sync across devices
`F` · Should · P2 · Approved (optional)
**Acceptance:** See L10N-13. Theme and reading preferences may also be synced.

#### USR-03 · Personal notes and saved research
`F` · Could · Future · Approved (capability)
**Acceptance:** Users can attach private notes to passages and find them again. Notes are visibly the user's own content and never alter source texts.

#### USR-04 · Research Workspace (several texts at once)
`F` · Could · Future · Approved (capability)
**Acceptance:** Users can open several texts side by side in a named workspace, save it, and restore it later (UI_UX_GUIDELINES §23).

#### USR-05 · Reading preferences synced with the account
`F` · Could · Future · Approved (capability)
Covers font size, panel layout and theme.
**Acceptance:** These preferences follow a signed-in user across devices.

#### USR-06 · Bookmarks and saved searches
`F` · Could · Future · Recommended
**Acceptance:** Users can bookmark passages, save searches, and re-run a saved search with its filters.

## 20. Requirement count by group

| Group | Count | Group | Count |
|---|---|---|---|
| INT | 9 | RA | 11 |
| LIB | 21 | INF | 18 |
| TXH | 7 | DATA | 12 |
| TRA | 4 | UX | 17 |
| IMP | 11 | L10N | 15 |
| SRCH | 16 | CLP | 11 |
| TL | 10 | SEC | 10 |
| RDR | 25 | USR | 6 |
| CAI | 18 | **Total** | **221** |

## 21. Review notes (Prompt 01A)

> *Dated note (2026-11-07):* §21–§27 are history: the review notes of each revision of this document, kept as written. The current requirements are §3–§19.

- **Added** (4): LIB-19 (D-051), CAI-18 (D-049, D-056), INF-17 (D-048), INF-18 (D-054). No valid requirement was removed.
- **Changed by owner decisions:** INF-12 (D-050), UX-16, L10N-01 and L10N-14 (D-055), INT-04 (Rule 21), IMP-04 and DATA-05 (aligned with the brief's wording, D-034), CLP-11 (D-042), and assumptions A-01, A-02, A-03, A-08.
- **Prescriptive details downgraded to [Recommended]:**
  - IMP-01 (no manual copy-and-paste)
  - IMP-02 (two source formats)
  - IMP-04 (SHA-256, unchanged storage)
  - SRCH-01 (localized book names)
  - SRCH-02 (diacritic-insensitive mode)
  - SRCH-10 (scoping rules)
  - RDR-01 (60/40 ratio)
  - RDR-16 (placement)
  - RDR-18 (specific keys)
  - INF-07 (degraded mode)
  - UX-10 (breakpoints)
  - CLP-11 (local storage)
- **Acceptance criteria added** where missing: SRCH-15, SRCH-16, TL-09, RDR-20, RA-11, UX-17, USR-01, USR-03–USR-06. Every requirement now has a phase, a priority and an acceptance criterion.
- **Intentional overlaps** stay, because each requirement covers a different angle:
  - INT-04 (principle and API) → UX-13 (UI container) → CAI-18 and RA-08 (specific contexts)
  - INT-06 → RA-09 (traceability)
  - INF-06 (general durability) → IMP-07 and CAI-11 (job-specific)
  - DATA-01–DATA-04 make D-003–D-005 and D-033 testable
  - L10N-13 ↔ USR-02 (USR-02 points to L10N-13)
- **Contradictions:** none remain inside this document. Remaining tensions with the brief are tracked in [OPEN_QUESTIONS §4](OPEN_QUESTIONS.md).

## 22. Review notes (Prompt 02A)

- **Scope changes** (D-058–D-067): Phase 1 covers Christianity and Buddhism only; Judaism and Hinduism move to Phase 2. The text of LIB-01, LIB-05, LIB-10, LIB-18, UX-06 and UX-17 was updated. No requirement was withdrawn, and every ID is unchanged.
- **Added** (18):
  - INT-09 (evidence first)
  - LIB-20 (Phase 1 corpus scope)
  - TXH-01–TXH-07 (new Textual History group)
  - TRA-01–TRA-04 (new Translation Analysis group)
  - IMP-11 (witness transcription import)
  - TL-10 (future attestation timeline)
  - RDR-23–RDR-25 (Witnesses section, fragmentary transcriptions, Parallels section)
- **Priority raised:** LIB-11 (manuscripts and witnesses) and LIB-17 (source-attested parallels), from Should to Must, because Phase 1 now includes witnesses and Āgama parallels (D-059, D-063).
- **Clarified:**
  - INT-05: epistemic categories mapped to D-058 terms.
  - TL-04 and TL-05: formation, witness, translation and edition dates, plus evidence references (D-065).
  - RDR-14 and L10N-11: Phase 1 scripts.
  - CLP-07 and CLP-08: access to witnesses.
  - CAI-09 and RA-03: TXH-03 and INT-09.
- **Kept on purpose:** RTL support (L10N-11) stays a Phase 1 capability, although Hebrew content arrives in Phase 2 (OPEN_QUESTIONS T-25).

## 23. Review notes (final clarifications before M02)

- **No IDs added or removed** (still 220).
- **Confirmed:** LIB-11 and LIB-17 stay Must (D-068). L10N-11 RTL support stays mandatory (D-069).
- **Changed:**
  - A-02: the MVP is not Phase 1 completion (D-070).
  - LIB-20: a documented gap never counts as implemented.
  - LIB-13 and IMP-03: licensing research policy, four separate permissions, unclear rights catalogued but not ingested (D-074).
  - LIB-17: evidence-supported parallels, with Work identity decided in M03 (D-071).
  - TXH-02: evidence basis, and AI hypotheses never shown as observations (D-072).
  - TRA-03 and TRA-04: word-level analysis stays in the domain and architecture, and is built after the foundational capabilities (D-073).
  - L10N-15: textual-criticism terms are provisional (D-075).

## 24. Review notes (Prompt 02E, end of M02)

- **Added (1):** LIB-21, translation editions and revision history. It was stated by the owner as a mandatory domain requirement in Prompt 02E §5. The total is now 221.
- **No other requirement changed.** The M02 handoff to M03 is in [research/DOMAIN_IMPLICATIONS.md](research/DOMAIN_IMPLICATIONS.md).

## 25. Review notes (Prompt 03A, M03)

- **No IDs added or removed** (still 221).
- **Changed by owner decision D-084:** LIB-13 and IMP-03 now record **eight usage decisions** (local storage, public display, redistribution, lexical indexing, embeddings, RAG/LLM inference, AI model training, commercial use) instead of four permissions, and state that an unknown permission is never granted. This refines D-074; it does not relax it.
- The other Prompt 03A decisions (D-077–D-083) concern architecture, persistence and deployment. They match INF-03, INF-04, INF-05, DATA-01–DATA-09 and SEC-02 without changing their wording. The M03 domain model is in [architecture/DOMAIN_MODEL.md](history/architecture/DOMAIN_MODEL.md).

## 26. Review notes (owner decision "Simplify the Monolith", M03)

- **No IDs added or removed** (still 221).
- **Changed by owner decisions:**
  - LIB-13 and IMP-03: nine usage decisions, adding *private reading* (D-094).
  - LIB-14: counts per text version **and reading layer**, including displayed whitespace and punctuation (D-096).
  - TXH-02: acceptance 5, status and review status separate; unreviewed inferred findings are *provisional* (D-095).
- **Not changed, flagged:** INF-03 acceptance says "Domain and Application projects reference no infrastructure or web packages". If the owner confirms that Application may reference the provider-independent EF Core package (OQ-53, R-32), this wording is updated as proposed in OQ-53.
- The five-project structure (D-085) is consistent with INF-02 (separate frontend project), INF-03 (modular monolith, Onion, CQRS) and INF-14 (backend and frontend documentation).
- **Update (M04A, 2026-10-23):** the owner answered OQ-53, so the INF-03 acceptance wording is updated: Domain references no infrastructure, web or AI packages; Application references no database provider, web framework or AI SDK and may use the provider-independent EF Core package through `IAppDbContext`.

## 27. Review notes (owner decision on the database and deployment, 2026-10-25)

- **No IDs added or removed** (still 221). No priority, phase or acceptance criterion changed.
- **Annotated with scope notes:**
  - DATA-01: the single database is the one dedicated to Religious Texts (D-098). Future local AI processing may have its own storage (D-100).
  - DATA-02: pgvector applies where embeddings are stored, in local AI processing. It is not required in the initial public database (D-099, OQ-55).
  - INF-05: the Compose configuration lives under `backend/`. The AI runtime belongs to local processing (D-098–D-100).
  - CAI-06: the public deployment shows published, prepared results (OQ-56).
  - CAI-18: on-demand localization must be reconciled with a public server that has no AI runtime (D-101, OQ-31).
- **Checked and consistent without change:**
  - CAI-01 and CAI-02 (local inference, provider independence);
  - CAI-10, CAI-11 and RDR-10 (stored results, asynchronous analysis);
  - INF-07 and INF-10 (degraded mode and separate AI health in local use);
  - INF-18 and A-01 (multi-user readiness; checks before a public deployment).
- **Phases unchanged (D-101).** M11 and M12 stay in Phase 1, Phase 2 keeps accounts and corpus expansion, and the RA group stays Phase 3. SRCH-13 and SRCH-14 (*Future*) and the RA group need query-time inference; how a public deployment serves them is OQ-57.

## 28. Review notes (the owner's 14 decisions, M12.1, 2026-12-24)

- **No IDs added or removed** (still 221). No priority or acceptance criterion changed. DATA-01 and DATA-02 get dated scope notes.
- **Trace.** *Implemented* = in source code and tested on isolated synthetic databases (run 20261224-001, task 001); nothing is applied to a live database or released. *Planned* = recorded as a constraint for later work.

| Owner decision | D-ID | Requirements | State (2026-12-24) | Where |
|---|---|---|---|---|
| 1. One database with functional schemas; canonical segments as the source of truth; analysis per revision; ordered contexts; citations as coordinates; RESTRICT deletion; migrate M11 without recomputation | D-127 | DATA-01, DATA-02, DATA-04, DATA-06, DATA-08, DATA-09, INT-02, INT-06, INT-08, CAI-04, CAI-05, CAI-07, CAI-10, CAI-12 | **Implemented:** schemas, keys, RESTRICT, ordered context spans, vector rules, reader on the unified schemas, migration tooling with backup and restore checks. **Prepared, not executed:** the transfer (runbook). **Planned:** `verification` schema, citation coordinates, the confirmed deletion of an edition with its analysis | [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md), [M12_1_MIGRATION_RUNBOOK](M12_1_MIGRATION_RUNBOOK.md) |
| 2. Speaker determination and cloud verification before B3 | D-128 | INT-04, INT-07, CAI-07 | Planned | — |
| 3. Two independent B3 pipelines (Gemma, Qwen); typed statements; missing ≠ empty | D-129 | CAI-08, CAI-09, INT-05 | Planned | — |
| 4. No further 40-verse pilot; full corpus once ready; not an authorization to compute | D-130 | CAI-17 | Constraint; the M12.1 tests are engineering tests on synthetic data | — |
| 5. Rights per source and use (local analysis, cloud transfer, publication) | D-131 | IMP-03, INT-02 | **Partly implemented:** the transfer admits a revision only with an approved embeddings authorization and an approved authorization for the NLI use (gates G5, G6). Planned: cloud-transfer and publication checks at ingestion. Open: N1 | runbook §2 |
| 6. Model reconciliation (algorithm, cloud reviewer, owner) | D-132 | CAI-08, CAI-17, INT-07 | Planned | — |
| 7. Normal and research modes | D-133 | RDR-11, RDR-25, INT-04 | Planned | — |
| 8. Research-mode transparency | D-134 | INT-06, INT-04 | Data kept (configurations, methods, runs); display planned | UNIFIED_DATABASE_SCHEMA §2 |
| 9. Autonomous local executor | D-135 | INF-06, CAI-11, DATA-10 | Planned; `processing.analysis_run` is its provenance anchor | — |
| 10. Stop on the first technical failure; manual resume | D-136 | INF-06, INF-11 | Planned for the executor; **applied** in the transfer (any gate stops and rolls back the whole load) | m11-unify README |
| 11. Analysis scope through catalogue relations | D-137 | LIB-01, LIB-02, LIB-03 | Catalogue exists (M07, M08); explicit admission of revisions implemented; scope selection planned | — |
| 12. Constrained, checked citations with coordinates | D-138 | INT-03, INT-09, CAI-09 | Planned; anchor (`analysis_unit`) implemented | — |
| 13. Inter-work relationships as separate research | D-139 | CAI-08, CAI-13 | Planned research | — |
| 14. No scheduled reproducibility reruns | D-140 | INT-06, CAI-12 | **Applied in the transfer design** (not executed): the tooling copies the M11 results with their provenance and recomputes nothing | runbook §6 |

## 29. Review notes (four requirements approved, 2026-12-25)

- **Owner decision (2026-12-25):** SEC-03, INF-09, INF-10 and INF-11 are approved as written; what is still missing goes into the queue. They were proposed in M01 and built in M06.
- **No IDs added or removed** (still 221). No text, priority or phase changed, only the status.
- **Known gaps:** of INF-09, INF-10 and INF-11 in feature 0014, of SEC-03 (the NUL character in search) in feature 0013, both in the [queue](../specs/queue.md).
