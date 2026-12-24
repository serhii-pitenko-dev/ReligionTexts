# Glossary

The shared words for specs, design, code and UI. They are concepts, not tables or classes. UI wording in English, Ukrainian and Russian: [TERMINOLOGY](../TERMINOLOGY.md). Structure of the data: [overview §6](overview.md#6-texts-adr-0005). The longer definitions with examples, and the reasons of M03, are in the [original glossary](../history/DOMAIN_GLOSSARY.md).

**(proposed)** marks a name the owner has not confirmed (R-06). **(not built)** marks a concept without a model in the code.

## 1. Traditions and collections

| Term | Meaning |
|---|---|
| Religious tradition | A broad tradition such as Christianity or Buddhism; the top entry of the library. New ones are added as data |
| Branch, community | A historically identifiable part of a tradition. Canons usually belong to it, not to the whole tradition **(not built)** |
| Canon | An authoritative list of works, recognized by a certain community, possibly at a certain time **(not built)** |
| Canonical status | Canonical, deuterocanonical, apocryphal, pseudepigraphal, non-canonical or disputed. Always relative to a canon or community (D-025), never a property of a work **(not built)** |
| Collection | A grouping of works that claims no authority. Collections can nest |
| Tradition association | The link between a work and a tradition. A work can have several. Roles are not built |

## 2. Works and texts

| Term | Meaning |
|---|---|
| Work | The identity of a text, independent of language, edition, manuscript and translation. Not duplicated per language |
| Text version **(proposed)** | One concrete readable text of a work in one language: an original-language edition, a manuscript transcription or a translation |
| Text version revision **(proposed)** | One imported state of a text version. Analysis and alignment name the revision they used |
| Publication **(proposed)** | An edition or translation as a whole, which can contain many works. A text version is "work W in publication P" |
| Translation (lineage) **(proposed)** | The intellectual translation behind several published editions and revisions **(not built)** |
| Critical edition | A text reconstructed by editors from many witnesses. Equal to no surviving manuscript and not an autograph |
| Diplomatic edition | Reproduces one witness |
| Autograph | The author's own manuscript. Never assumed to exist |
| Recension, textual tradition | A recognizable form of a work's text that circulated with substantial differences **(not built)** |
| Ancient version | An ancient translation, for example the Septuagint. Both a translation and a witness |
| Published translation | A translation by identifiable translators or publishers. An AI rendering is never shown as one (D-029) |
| Translation basis | What a translation was made from: an edition, a manuscript tradition, another translation, or unknown |
| Indirect translation | A translation of a translation |
| Original language | The language a work is believed to be composed in; can be uncertain, disputed or mixed |
| Earliest attested language **(proposed)** | The language of the oldest surviving text. A translation is never labelled "the original" (CLP-09) |

## 3. People and attribution

| Term | Meaning |
|---|---|
| Person **(proposed)** | An individual or group: author, translator, editor, scribe. These are roles of one concept **(not built)** |
| Attribution **(not built)** | A claim that someone produced a work: traditional, scholarly, self-attributed or disputed, with sources. Several can conflict |
| Anonymous work | No known or claimed author. A positive statement, different from "attribution not recorded yet" |
| Pseudepigraphy | A work attributed to a figure who did not write it according to scholarship; itself a claim that needs a source |

## 4. Passages and references

| Term | Meaning |
|---|---|
| Structural hierarchy | The tree of divisions of a text version. Depth and labels differ by work (D-026) |
| Text segment | A leaf of that tree with the actual text. A verse is one kind of segment, not the universal unit |
| Reference scheme **(proposed)** | The convention for citing places in a work: levels, numbering, syntax |
| Passage reference | A readable place in a scheme, such as John 3:16. Can be ambiguous |
| Stable segment identifier | A key of a segment that survives a new import. Never a database id |
| Work locus **(proposed)** | A place in a work independent of the version, resolved through scheme and versification |
| Versification difference | Two versions number the same text differently |
| Passage, passage range | One or more consecutive segments; a range can cross a chapter |
| Alignment | A mapping between passages of two versions, 1:1 to n:m, with its origin: source, reference, algorithm or manual |
| Parallel passage | A passage elsewhere that corresponds in text or theme. From scholarship: a textual relationship; from a model: a candidate |
| Cross-reference | A curated link from a published apparatus or dataset, with its source |
| Physical locator **(proposed)** | A position on the witness itself: folio, side, column, line |

## 5. Dates (D-046, D-065)

| Term | Meaning |
|---|---|
| Historical date | A year or range on the BCE/CE scale with precision, qualifiers and uncertainty. `DateTime` cannot hold it |
| BCE / CE | The notation used. There is no year zero. Astronomical numbering (1 BCE = 0) is internal only (R-07) |
| Terminus post quem / ante quem | The earliest / latest possible date |
| Dating hypothesis | A dating claim for one event of one subject: date, type (traditional or scholarly), basis, sources, status. Several can coexist |
| Dated events | Composition and redaction (work); manuscript production (witness); publication (edition); translation; optionally canonization. The earliest surviving manuscript is not the date of composition |
| Textual formation | How a text took shape over time; dated apart from its witnesses |

## 6. Witnesses and attestation (D-063)

| Term | Meaning |
|---|---|
| Textual witness | Any source that attests a text: a manuscript, an early print, a quotation, an ancient version |
| Physical manuscript witness | A surviving object with its own identity, holding institution and dates. Not the same as its transcription or edition |
| Transcription | A text version that records what one witness shows, with gaps, uncertain letters and corrections |
| Siglum **(proposed)** | A label in an apparatus. The siglum of an edition is not a manuscript |
| Lacuna | Text lost or illegible through damage. Never "absent" |
| Coverage | Three ideas kept apart: *transcription coverage* (what the digital file covers), *extant coverage* (what survives), *original extent* (what the witness is thought to have held) |
| Reading | The text a witness or edition has at a place |
| Reading layer **(proposed)** | One view of a segment: `base`, `firsthand`, `final`, a named hand or an editorial layer. Every count and comparison names its layer |
| Projection **(proposed)** | Derived plain text of a segment in one layer. Never authoritative |
| Variation unit **(proposed)**, textual variant | A place where witnesses differ, and the difference. Never invented (TXH-07) **(not built)** |
| Critical apparatus | The scholarly record of variants. A dataset with its own licence |
| Earliest attested reading | The reading of the oldest dated witness. A fact about evidence, not about originality |
| Non-linear transmission | Copying, correcting and translating ran along many paths. History is not modelled as one line |
| Parallel discourses | Versions of a Buddhist discourse from different schools and languages (OQ-35) |
| Provisional finding **(proposed)** | An attestation inferred by a rule and not yet reviewed. Labelled so (D-095) |
| External archive link | A link for verification. The site shows no manuscript images (D-066) |

**Attestation status.** The five are never merged:

| Status | Meaning |
|---|---|
| Present in surviving text | The witness has the passage, possibly with another reading |
| Absent where corresponding text survives | The surrounding text survives and the passage is not there. An observation, not evidence of removal |
| Physically missing or damaged | The material at this place is lost or illegible |
| Outside manuscript coverage | The passage lies outside what the witness contains or is known to have contained |
| Insufficient evidence | None of the above can be determined. The default when unclear |

## 7. Sources and rights

| Term | Meaning |
|---|---|
| Source repository | An external origin of texts or metadata. "Verified" only after a real check |
| Source file | One exact retrieved file with SHA-256, time, version, size and place |
| Import adapter | Code that turns one source format into the platform's model |
| Import run | One execution of an adapter, with inputs, configuration, checks and result |
| Provenance | The chain from repository to file, import run, revision and segment; for AI results also model, configuration, method and date |
| Licence, rights statement | The legal terms: identifier, required attribution, restrictions, permissions, evidence |
| Rights evaluation | The documented assessment before import (D-028). Classes VS, CS, RC, EX, NS, IE: [LICENSING_ASSESSMENT §2](../research/LICENSING_ASSESSMENT.md#2-legend) |
| Usage decision **(proposed)** | The assessment of one of the nine uses of a dataset (D-084, D-094). Unknown never means allowed |
| Usage authorization **(proposed)** | The owner's decision for one dataset and one use: pending, approved or refused. Kept apart from the licence |
| Effective usage **(proposed)** | The computed verdict that queries and jobs obey |

## 8. Language and script

| Term | Meaning |
|---|---|
| Language tag | BCP 47. Related languages are never treated as equal: `he` is not `hbo`, `el` is not `grc`, `uk` is not `ru` |
| Script, writing direction | The writing system (`sa-Deva`, `sa-Latn`) and its direction. One language can have several scripts |
| Transliteration | The text in another script. Not a translation |
| Token, lemma | A word occurrence; the dictionary form |
| Lexical entry **(not built)** | A headword from a named, licensed source. Never invented by a model (CAI-16) |
| Morphological annotation, gloss **(not built)** | Grammatical analysis of a token; a short meaning. Both with provenance; an AI gloss is labelled |
| Normalized form | A derived form for search and comparison. Never replaces the text (D-027) |

## 9. Relationships and AI

| Term | Meaning |
|---|---|
| Textual relationship | Rests on textual evidence: quotation, allusion, parallel, dependence |
| Semantic relationship | Rests on meaning: equivalent, similar, related, potential contradiction. No historical claim |
| Possible historical influence | A hypothesis that needs sourced scholarship. AI may point to it, never assert it (CAI-13) |
| Relationship type | Equivalent, similar, related, potential contradiction; quotation, textual parallel; possible historical influence. Provisional (OQ-30) |
| Relationship origin | Source-attested, AI-generated or curated. Always shown |
| Candidate | A pair found by a method and not classified yet |
| Similarity score | A closeness value inside one configuration. Not comparable across models and never proof |
| Embedding | A vector of an analysis unit. Derived data, stored apart from the text |
| AI analysis result | Any output of a model, labelled as AI-generated, with provenance and status |
| Explanation | A generated justification that cites its passages. The *structured result* (type, confidence, evidence) is stored apart from its *localized* texts (D-049) |
| Evidence, citation | A precise reference to a passage that exists in the corpus |
| Confidence | A coarse level of support from a model or method. Never a probability of historical truth |
| Concept, theme | A philosophical or theological subject used to connect passages **(not built)** |
| Research question, research answer | A question to the assistant; an answer made of statements with epistemic category, citations and limits of the evidence **(not built)** |

**Epistemic category (proposed)** of a statement: 1 primary source statement; 2 traditional interpretation; 3 academic or historical interpretation; 4 AI-generated analysis; 5 unsupported or uncertain hypothesis.

## 10. Analysis storage (D-127)

| Term | Meaning |
|---|---|
| Functional schema | A PostgreSQL schema that owns one kind of data: [overview §5](overview.md#5-database-adr-0004) |
| Analysis input revision | A revision admitted to analysis, with its digest and segment count at that moment |
| Analysis unit | Exactly one segment of an admitted revision |
| Context span | An ordered list of consecutive segments used as context. Holds no text, only the SHA-256 of the input |
| Context method | The rule that chooses the span of a unit |
| Input form | How the model's input is made from the text, named in the configuration (*rt-chars v1* in M11) |
| Encoding configuration | Model, revision, dimension, unit, input form and all other parameters, identified by their SHA-256. Vectors of different configurations are never compared |
| Pair judgment | Probabilities of entailment, neutral and contradiction for a premise and a hypothesis. Evidence for a relation, not a relation |
| Analysis run | One execution with a fixed configuration. Every result row names its run |
| Analysis import | The record of a transfer of results from another store |
| Canonical digest | Row count and SHA-256 per table over a text form with natural keys. Equal digests mean equal rows |

## 11. Languages of the UI and of the texts

| Term | Meaning |
|---|---|
| UI language | The language of menus, labels and messages: `en`, `uk`, `ru` (D-012) |
| Content language | The language of the shown text |
| Preferred content language | The user's language for texts: follows the UI, or chosen explicitly and then kept (D-015, D-040) |
| Default text version selection | Explicit choice, preferred content language, English, fixed fallback (D-039) |
| Manual selection | A version the user chose. Never replaced automatically |
| Fallback notice **(proposed)** | The message that the shown text is not in the preferred language |
| Translation availability | The versions that really exist for a work, by language and kind |
| Reading context | Work, version and passage, as far as possible in the URL (R-12) |
| Localized metadata | Names, titles and descriptions in UI languages, with their origin: source, editorial or machine-translated |
| Editorial content | Descriptive text written for the platform. Marked, sourced, reviewed before it counts (D-051) |
| Metadata fallback | Another language's value with a visible language mark |
| UI resource | A string in `.resx` (D-017) |
| Character count | The size of one text version in one layer, in grapheme clusters without markup, notes and labels (R-08, OQ-11) |

## 12. Words to use with care

| Avoid | Use | Why |
|---|---|---|
| "The Bible" as one work | Canon or collection; the books are works | Canons differ |
| "Verse" as the general unit | Segment, passage, range | Many texts have no verses |
| "Original text" | Original-language edition, reconstruction, transcription, earliest attested language | Autographs rarely survive |
| "Original reading" for the oldest one | Earliest attested reading | Older is not original |
| "Translation" of the UI | Localization | Translation is for religious texts |
| "Similar" as "same" | A score, or a classified relationship | A score is not equivalence |
| "Date of the text" | Composition, redaction, witness, edition or translation date | Different events |
| "Removed", "omitted", "added" | The five attestation statuses | Absence is not evidence of removal |
| "The manuscript" for a transcription or edition | Witness, transcription, edition | Different things |
| "Translation accuracy score" | Differences described with evidence | No rankings (D-064) |
| "AI translation" | AI-generated rendering, labelled | Not a published translation |
| "Canonical" alone | Canonical in a named canon | Status is relative |
