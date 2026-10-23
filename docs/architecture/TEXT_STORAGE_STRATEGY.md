# Text Storage Strategy — ReligionTexts (M03, Prompt 03A)

**Status:** design proposal for owner review · **Date:** 2026-10-23
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [PROVENANCE_AND_RIGHTS](PROVENANCE_AND_RIGHTS.md) · [research/SOURCE_FORMAT_ANALYSIS](../research/SOURCE_FORMAT_ANALYSIS.md) · [research/TEXTUAL_VARIANTS_CASE_STUDIES](../research/TEXTUAL_VARIANTS_CASE_STUDIES.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx). The content model and segmentation rules are **[R] R-26 and R-27**.

## 1. Constraints

| Constraint | Source |
|---|---|
| Authentic text is never modified by normalization, indexing, embeddings or AI. Derived data is stored separately and can be regenerated | [A] D-027, INT-08 |
| Original files may live outside PostgreSQL, with identity, hash, import metadata, licence and links to records | [A] D-034, IMP-04 |
| Transcription markup (lacunae, uncertain and supplied text, corrections, physical locators) is structured data, never flattened | [A] D-063, IMP-11, TECHNICAL_CONSTRAINTS §7.6 |
| Flexible hierarchies; no universal book–chapter–verse | [A] D-026, LIB-06 |
| Schema migrations and text import are separate; corpora are not in migrations or in the application image | [A] D-082, D-083 |
| A hybrid of relational data, limited `jsonb` and original files on disk; no "everything in JSON" | Prompt 03A §8 |

## 2. Three storage layers

| Layer | Where | What | Authority |
|---|---|---|---|
| **1. Original source files** | File store on a dedicated volume, outside the PostgreSQL data directory and outside the application image (DOCKER_DEPLOYMENT §4) | Exact bytes acquired: TEI, USFX zip, CSV, MES text, HTML, CBETA API JSON | **Ground truth of acquisition.** SHA-256 recorded in `sources.source_file` |
| **2. Authentic relational content** | `corpus` schema | Per revision: divisions, segments with their **inline content model**, locators | **Authoritative text** of the platform, produced by a documented, versioned extraction (IMP-08) |
| **3. Derived data** | `corpus.segment_projection`, revision stats, `history.attestation*`, `search.*`, `analysis.*` | Plain-text projections per reading layer, counts, attestations derived from transcriptions, normalized forms, `tsvector`, trigram indexes, embeddings | Regenerable from layers 1 and 2 plus a method version. Deleting it never touches layer 2 |

**Why segments and not whole works.** The reader pages through divisions (RDR-02), every deep link and citation targets a segment (LIB-07), alignment and attestation are per locus, and AI evidence cites passage ranges. Whole-work blobs would force loading and parsing a complete work for each page. The only complete copies are the original files in layer 1.

**Why not more normalized than this.** Inline markup (a gap inside a word, a correction spanning three words and changing their order, a supplied letter) is a small tree inside one segment. Storing every word or mark as a relational row would turn each reader page into hundreds of joins and gain nothing for Phase 1 queries. Tokens become rows only when token-level alignment and morphology arrive (TRA-03, LIB-16, D-073).

## 3. Segment content model **[R] R-26**

Each segment stores its authoritative content as a **schema-versioned inline tree** in `segment.content` (`jsonb`). In C# it is a value object (`SegmentContent`) with a closed set of node types; serialization lives in Infrastructure. Text values are stored **exactly as extracted**.

### 3.1 Node types

| Node `t` | Fields | Produced from (verified formats, SOURCE_FORMAT_ANALYSIS) |
|---|---|---|
| `text` | `v` (verbatim string) | All sources |
| `app` | `readings[]`: `layer`, `hand` (label as in source), `kind` (*original*, *correction*, *editorial correction*), `content[]` | NTVMR `<app><rdg type="orig" hand="firsthand">` / `<rdg type="corr" hand="corrector\|corrector2">`; CNTR `x{…}`; CBETA 【CB】 corrections against 【大】 (editorial layer) |
| `gap` | `reason` (*lacuna*, *illegible*, as given), `unit`, `extent` (verbatim), `source` attributes | NTVMR `<gap reason="lacuna\|illegible" unit="char" extent="…">`; CNTR `^` (missing character) |
| `unclear` | `content[]`, `reason` (for example *damaged*) | NTVMR `<unclear>`; CNTR `%` (damaged character) |
| `supplied` | `content[]`, `resp`, `reason` | NTVMR `<supplied>`; CNTR `~` (supplied word). **Never witness evidence** (RDR-24) |
| `abbr` | `type` (*nomen sacrum*, …), `content[]` | NTVMR `<abbr type="nomSac">`; CNTR `=` |
| `milestone` | `kind` (*page*, *column*, *line*), `n` (verbatim), `ed` (edition siglum, if any) | NTVMR `<pb>`, `<cb>`; CNTR `\` `\|` `/`; VRI `<pb ed="M\|V\|T" n="…">`; Coptic SCRIPTORIUM page and line breaks; CBETA line IDs `T01n0026_p0582b08` |
| `note` | `kind` (*translator*, *editorial*, *apparatus anchor*), `content[]` or `ref`, `resp` | eBible USFX footnotes (WEB translators' notes); CBETA `noteAnchor` → apparatus entry; VRI `<note>`; NTVMR `<note type="editorial">` (019, Mark 16) |
| `sign` | `v` (`⟦`, `⟧`, `⸀`, `⸂`, `⸃`, `¶`), `meaning`, `resp` | SBLGNT doubtful-passage brackets and apparatus markers; RP2018 paragraph marks |
| `punct` | `v`, `resp` | CBETA editorial punctuation `<span class="pc">` (`resp` = CBETA, not Taishō) |
| `heading` | `content[]`, `resp` (*source*, *translator*, *editor*) | VRI `<p rend="subhead">` within a division; Mattison saying titles (`resp` = translator: editorial additions, DOMAIN_IMPLICATIONS §2) |
| `pe` | `v` (verbatim, for example `…pe…`) | Pali repetition abbreviations. Kept as written; any expansion is derived and separate (SOURCE_FORMAT_ANALYSIS §3) |

Unknown source markup is **never dropped silently**: the adapter either maps it to a node or records a validation finding (IMP-05). The schema version is stored on the revision; a new node type means a new schema version.

### 3.2 Examples (structure only; texts as recorded in M02)

**A translation verse (single layer):** `[{"t":"text","v":"…"}]`. Most editions and translations have only `text`, `note` and `sign` nodes.

**A witness with a correction** (P66, John 7:52): see DOMAIN_MODEL §9 scenario B. The `app` node holds the first-hand reading `εκ της γαλιλαιας ο προφητης` and the corrector's `προφητης εκ της γαλιλαιας` side by side.

**An empty verse container** (P66, John 7:53): `content = []`, `is_empty_container = true`. Stored, because it is evidence (DOMAIN_MODEL §6.5).

**A "no data" placeholder** (NTVMR `<gap reason=""/>` for a requested verse with no published transcription): **not a segment**. It becomes a `revision_coverage` row of kind *no data* and an import report entry.

**A Chinese line milestone inside a sentence segment** (MA 98): the sentence "觀身如身" is split across lines 582b19 and 582b20 in the Taishō (SOURCE_FORMAT_ANALYSIS §4). The segment holds `text`, a `milestone` (`kind` line, `n` `T01n0026_p0582b20`), more `text`, and `punct` nodes for CBETA's punctuation.

### 3.3 Reading layers and projections

Projections are derived plain texts per segment and layer (`corpus.segment_projection`):

| Layer | Rule | Used for |
|---|---|---|
| `base` | Concatenate `text` (and `punct`, `pe`) nodes; ignore notes and signs | Single-layer sources |
| `firsthand` | Resolve each `app` to the reading whose kind is *original* | Witness comparison, first-hand counts |
| `final` | Resolve each `app` to its last recorded correction | Witness comparison after correction |
| `hand:<id>` | Resolve up to the named hand | On demand |
| `editorial:<resp>` | Apply editorial corrections of a digital edition | CBETA corrected text against the Taishō base |

In every **evidence projection**, `supplied` content is excluded and `gap` becomes a gap marker that never matches anything in search or comparison (TECHNICAL_CONSTRAINTS §7.3). `unclear` content is kept and flagged. Every comparison, count, search hit and AI input records the layer and the projection version.

## 4. Hierarchy and segmentation **[R] R-27**

### 4.1 Divisions

`corpus.division` is a tree per revision: level name (from the reference scheme), label, ordinal, materialized path, and the first and last segment sequence numbers it covers. A page of the reader is one division, or a sub-page of a long one (OQ-25).

### 4.2 Segment granularity per source

| Text | Division levels | Segment (leaf) | Segment key | Basis |
|---|---|---|---|---|
| Gospel editions, witnesses, eBible translations | chapter | verse | `John.8.12` | Source verse labels (NTVMR, CNTR, SBLGNT, RP, USFX) normalized to OSIS-style loci |
| Gospel of Thomas (Coptic SCRIPTORIUM, Mattison) | — | saying (prologue = 0) | `saying.77` | TEI `div1 n`; Mattison "Saying N" |
| MN 10 (VRI) | section (`subhead`) | sentence within a numbered paragraph | `p105.1`, `p105.2` | VRI paragraph numbers are the anchor; sentence split is **derived**, method recorded (IMP-08) |
| MA 98 (CBETA) | sūtra sections as needed | sentence | `0582b19.1` (line where the sentence starts + ordinal) | Taishō line IDs are the anchor; sentence split follows **CBETA's editorial punctuation**, recorded as such (SOURCE_FORMAT_ANALYSIS §4) |
| Ṭhānissaro MN 10 (HTML) | headings as published | paragraph | `para.12` | Derived from HTML structure; aligned manually to VRI |

- **Derived segmentation is versioned.** A method change produces a new revision with a key crosswalk (DOMAIN_MODEL §6.11).
- **Source locators stay verbatim** next to every derived key.
- **Range sections** (for example grouped sections or *pe* abbreviations) are stored as the source gives them; nothing is expanded into the authentic layer.

## 5. Locators and numbering systems

- **Several locators per segment** (`corpus.segment_locator`): the source's own label (`B04K8V12` or `John.8.12` from NTVMR; `43008012` from CNTR; `JHN.8.12` from USFX; `7,52` from RP CSV; `para 105` from VRI; `T01n0026_p0582b08` from CBETA) and the normalized locus in the work's canonical scheme with its sort key. The six John 8:12 notations of SOURCE_FORMAT_ANALYSIS §5 all resolve to `john:nt-verse:John.8.12`.
- **Physical locators** (page, column, line) are `milestone` nodes inside the content, because a verse can start on one page and end on the next (P66 John 7:52 spans page IDs 470 and 480). A derived table can map segments to the pages they touch when a query needs it.
- **Printed-edition locators of non-ingested editions** (PTS MN I 55–63; BJT p. 134) are not attached to segments of other editions. They appear in citations and in the verbatim locator fields of alignment links (BUDDHIST_PARALLELS §3.2), because only page numbers are cited (LICENSING_ASSESSMENT §5.1).
- **Versification mappings** (Library) connect schemes where numbering differs; the Phase 1 Gospel passages checked so far map deterministically (SOURCE_FORMAT_ANALYSIS §5).

## 6. Alignment storage

| Kind | Storage | Query |
|---|---|---|
| **Reference-based** (shared loci or mapped schemes) | Nothing extra: the locator index is the alignment | Join the selected segments' loci to other published versions' locators (§7.3) |
| **Manual, source-provided, algorithmic** | `corpus.alignment` + `alignment_link` + `alignment_link_range` | Find links whose side-A range overlaps the selected sequence range (GiST) |

- **Shapes:** 1:1, 1:n, n:m (several ranges per side), partial (*partially corresponds*), and *no counterpart* (one side empty). Example rows for MN 10 ↔ MA 98 are in DOMAIN_MODEL §9 scenario D.
- **Order is not monotonic.** Links are independent rows; nothing assumes that side-B ranges increase with side-A ranges (breathing comes first in MN 10 and later in MA 98).
- **Certainty and citations** are stored per link. A draft manual alignment is visibly *draft* (LIB-19).
- **Alignment targets revisions.** When a new revision appears, links are re-pointed through the key crosswalk; links that cannot be mapped are flagged for review, never dropped silently.

## 7. Efficient read paths

Every read path below touches only the rows it returns plus index pages. **No query loads a whole work or corpus into memory.** Sketches are illustrative SQL, not final code.

### 7.1 Reader page

```sql
-- Published revision of one version; one division; keyset paging by sequence
SELECT s.segment_key, s.seq, s.content, s.is_empty_container
FROM corpus.v_published_segment AS s
WHERE s.text_version_id = @versionId
  AND s.division_id   = @divisionId
  AND s.seq > @afterSeq
ORDER BY s.seq
LIMIT @pageSize;
```

Served by `segment (division_id, seq)`. The version label, rights display data and the division header come from small lookups.

### 7.2 Passage range (deep link, citation)

Resolve the two segment keys to sequence numbers through `(revision_id, segment_key)`, then read `seq BETWEEN @start AND @end`. Ranges across divisions (`Gen 1:1–2:3`) work the same way.

### 7.3 Translations and originals of a passage

```sql
WITH selected AS (
  SELECT l.scheme_id, l.locus_sort_key
  FROM corpus.v_published_segment s
  JOIN corpus.segment_locator l ON l.segment_id = s.segment_id
  WHERE s.text_version_id = @versionId AND s.seq BETWEEN @startSeq AND @endSeq
    AND l.scheme_id = @canonicalSchemeId
)
SELECT v.key, v.kind, v.language_tag, o.segment_key, o.content
FROM selected sel
JOIN corpus.segment_locator l2 ON l2.scheme_id = sel.scheme_id AND l2.locus_sort_key = sel.locus_sort_key
JOIN corpus.v_published_segment o ON o.segment_id = l2.segment_id
JOIN corpus.v_text_version_summary v ON v.id = o.text_version_id
JOIN corpus.v_version_usage u ON u.text_version_id = v.id AND u.use = @readingUse AND u.verdict = 'allowed'
WHERE o.text_version_id <> @versionId
ORDER BY v.language_tag, v.key, o.seq;
```

Served by `segment_locator (scheme_id, locus_sort_key)`. `corpus.v_version_usage` is a Corpus-owned view that joins each version's published revision to `sources.v_effective_usage` (most restrictive verdict over its datasets, PROVENANCE_AND_RIGHTS §6). Versions without shared loci are answered from stored alignment links instead, or reported as *not aligned*. Ordering by preferred language is applied in the query handler (UI_UX_GUIDELINES §20).

### 7.4 Witnesses for a passage

```sql
SELECT a.witness_id, a.resolved_status, a.conflict, a.start_key, a.end_key
FROM history.attestation a
WHERE a.work_id = @workId AND a.scheme_id = @schemeId
  AND a.key_range && int8range(@startKey, @endKey, '[]');
```

Served by the GiST index on `(work_id, scheme_id, key_range)`. Witness summaries and displayable dating hypotheses are joined from Library's published views. Readings come from the witnesses' transcription segments at the same loci (§7.3 pattern), using the requested layer's projection.

### 7.5 Parallels of a passage

Relations of the work from `history.relation_endpoint (work_id)`, then the alignment links of the relation's alignment whose side range overlaps the selected sequence range. *No counterpart* links are returned too, so the UI can say "no corresponding section" explicitly.

### 7.6 Expected volumes (estimate, to be measured)

The MVP corpus (INITIAL_CORPUS) is one Gospel in a few editions, five witnesses (two transcriptions for some), three translations, the Gospel of Thomas in two versions, and one Pali–Chinese pair. That is on the order of tens of thousands of segments. Later Phase 1 growth (more Gospels, Nikāyas, Āgamas) reaches millions of rows, which PostgreSQL serves with the indexes in PERSISTENCE_DESIGN §9. The INF-16 baseline is measured in M08–M10.

## 8. Manuscript corrections and partial coverage

- **Corrections:** `app` nodes in the content, layers in projections, layer-qualified support in variation readings, hands in the `Witness` record (DOMAIN_MODEL §6.4, scenario B).
- **Transcription coverage:** `corpus.revision_coverage` (*transcribed* and *no data* ranges per revision).
- **Extant coverage and original extent:** `history.witness_coverage` and `coverage_range`.
- **Attestation derivation** reads these three plus the content model, never AI output (DOMAIN_MODEL §6.6).

## 9. Import path (storage view)

```
acquire (respect access rules, exclusions) ─► store raw file (content-addressed, SHA-256) ─► record dataset version
   ─► rights gate: local storage allowed? ─(no)─► catalogue only, stop
   ─► adapter parses (streaming, safe XML: no DTD, no external entities) ─► validate (IMP-05)
   ─► create revision (importing) ─► COPY divisions, segments, locators in batches ─► validate content invariants
   ─► publish (one short transaction) ─► enqueue jobs: projections, counts, attestation derivation, search, embeddings (rights-gated)
```

- **Idempotence:** the same dataset version, adapter version and configuration produce the same content digest. A re-import with an identical digest creates nothing new (IMP-06).
- **New upstream version:** a new revision, a key crosswalk, the old revision *superseded* but kept, because AI results and alignments reference it.
- **Recovery:** a restart during COPY leaves an *importing* revision that is either resumed from its checkpoint or discarded and retried (IMP-07).

## 10. Original source file storage

- **Port:** `IFileStore` (Application) with a local implementation (Infrastructure). An S3-compatible implementation can replace it later (D-034, DATA-07).
- **Layout:** content-addressed paths (`sha256/ab/cd/<full-hash>`), so identical files are stored once and integrity checks are trivial. The original file name, URL, retrieval time and dataset version live in `sources.source_file`.
- **Location:** a dedicated volume or host directory, **separate from the PostgreSQL data directory and from the application image** (D-083), never inside the Git working tree unless gitignored (`/data/`, `/corpora/` and `/sources-raw/` already are, D-048). Host location: **[O] OQ-49**.
- **Rights:** a file is stored only when the dataset's effective *local storage* verdict allows it. Catalogue-only and reference-only sources (PTS, SLTP) have records and citations but no stored text files (D-074).
- **Backups:** the file store is backed up together with the database (DOCKER_DEPLOYMENT §8).

## 11. Search implications (M10)

- Search reads **projections** (layer + projection version) of **published** revisions whose datasets allow **lexical indexing** (PROVENANCE_AND_RIGHTS §6).
- Normalized forms are computed by versioned profiles per language and script (PERSISTENCE_DESIGN §11) and stored in `search.*` with `tsvector` (built-in configuration where one exists, `simple` otherwise) and trigram indexes.
- Gaps never match; supplied text is excluded from witness evidence projections; witness hits show the siglum and kind *transcription* (SRCH-06).
- Preferred-language ranking is a boost, never a filter (SRCH-07). Excluded versions are reported ("N versions are not searchable because of their rights status"), not hidden silently.

## 12. Vector search implications (M11)

- **Analysis units** are ranges over segments of one revision (a verse, a saying, a VRI paragraph, a window), defined by the embedding configuration's unit strategy (CAI-07). The embedding row stores the revision, the sequence range, the layer and projection version, and the configuration.
- **Separate from text** (D-027, CAI-04): embeddings live in `analysis.*`; dropping them leaves the corpus untouched.
- **Rights-gated:** only revisions whose datasets allow **embeddings** are embedded; candidate retrieval only returns units that are still allowed (Scenario E).
- **One embedding space per configuration;** scores are never compared across configurations. Index type and dimension handling are decided in M11 (TECHNICAL_CONSTRAINTS §6.3).
- **Reindexing** after a model change creates a new configuration; old vectors are retired, never mixed.
