# Text Storage Strategy — ReligionTexts (M03)

**Status:** revised after the owner decision "Simplify the Monolith" (D-091, D-093); §12 noted for D-099–D-100 (2026-10-25) · **Date:** 2026-10-23
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](PERSISTENCE_DESIGN.md) · [PROVENANCE_AND_RIGHTS](PROVENANCE_AND_RIGHTS.md) · [research/SOURCE_FORMAT_ANALYSIS](../research/SOURCE_FORMAT_ANALYSIS.md) · [research/TEXTUAL_VARIANTS_CASE_STUDIES](../research/TEXTUAL_VARIANTS_CASE_STUDIES.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx).

## 1. Constraints

A summary only: each row is a short reminder, and the linked record is canonical, with its full wording, qualifications and rationale ([ARCHITECTURE_DECISIONS](ARCHITECTURE_DECISIONS.md) for architectural decisions, [DECISIONS](../DECISIONS.md) for the others). The sections below explain how this design applies them.

| Constraint | Source |
|---|---|
| Authentic text is never modified by normalization, indexing, embeddings or AI; derived data can be regenerated | [A] [D-027](ARCHITECTURE_DECISIONS.md#d-027), INT-08 |
| Original files may live outside PostgreSQL, with identity, hash, import metadata, licence and links to records | [A] [D-034](ARCHITECTURE_DECISIONS.md#d-034), IMP-04 |
| Transcription markup (lacunae, uncertain and supplied text, corrections, physical locators) is structured data, never flattened | [A] [D-063](../DECISIONS.md#d-063), IMP-11 |
| Flexible hierarchies; no universal book–chapter–verse | [A] [D-026](../DECISIONS.md#d-026), LIB-06 |
| **`text` for ordinary segments; `jsonb` only where structured source content requires it**; no whole works loaded as aggregates | [A] [D-091](ARCHITECTURE_DECISIONS.md#d-091) |
| Schema migrations and text import are separate | [A] [D-082](ARCHITECTURE_DECISIONS.md#d-082) |
| EF Core batched inserts first; checkpointed, idempotent imports; build only what is needed | [A] [D-093](ARCHITECTURE_DECISIONS.md#d-093) |

## 2. Three storage layers

| Layer | Where | What | Authority |
|---|---|---|---|
| **1. Original source files** | File store on its own volume or host directory, outside the PostgreSQL data directory and the application image (DOCKER_DEPLOYMENT §4) | The exact bytes acquired | Ground truth of acquisition; SHA-256 in `source_file` |
| **2. Authentic relational content** | `division`, `segment`, `segment_locator` per revision | Text and, where the source has it, structured markup | **Authoritative text** of the platform, produced by a documented, versioned extraction (IMP-08) |
| **3. Derived data** | `segment.text` of structured segments, character counts, attestations, search data (M10), embeddings (M11) | Regenerable from layers 1 and 2 plus a method version | Never edited by hand; dropping it never touches layer 2 |

**Segments, not whole works.** The reader pages through divisions (RDR-02); deep links, citations, alignments and attestations all target segments or loci. The only complete copies of a work are the original files.

## 3. Segment storage **[A] D-091 / mechanism [R] R-34**

### 3.1 Plain and structured segments

| Segment kind | `segment.text` | `segment.markup` | Typical sources |
|---|---|---|---|
| **Plain** | **Authoritative** text, exactly as extracted | `null` | Most verses of editions and translations: RP2018 CSV, eBible verses without notes, Mattison sayings, most VRI and CBETA sentences without notes |
| **Structured** | Derived rendering of the revision's **default reading layer** (supplied text excluded); regenerated from the markup, never edited | **Authoritative** inline content tree, schema-versioned | Witness transcriptions (NTVMR, CNTR, Coptic SCRIPTORIUM), verses with notes or editorial signs (WEB notes, SBLGNT `⟦ ⟧`), CBETA lines with apparatus anchors |

- Every segment has `text`, so lists, snippets, counts and search work the same way for both kinds.
- Only segments that need structure carry `markup`. In the MVP corpus that is the witness transcriptions and a minority of edition and translation verses.
- The import adapter decides per segment. A plain segment never loses information, because the adapter uses it only when the source has no inline structure for that segment.

### 3.2 Markup node types (structured segments)

| Node `t` | Fields | Produced from (verified formats, SOURCE_FORMAT_ANALYSIS) |
|---|---|---|
| `text` | `v` (verbatim string) | All structured sources |
| `app` | `readings[]`: `layer`, `hand` (label as in source), `kind` (*original*, *correction*, *editorial correction*), `content[]` | NTVMR `<app><rdg type="orig" hand="firsthand">` / `<rdg type="corr" hand="corrector\|corrector2">`; CNTR `x{…}`; CBETA 【CB】 corrections against 【大】 |
| `gap` | `reason` (*lacuna*, *illegible*, as given), `unit`, `extent` (verbatim) | NTVMR `<gap>`; CNTR `^` |
| `unclear` | `content[]`, `reason` | NTVMR `<unclear>`; CNTR `%` |
| `supplied` | `content[]`, `resp`, `reason` | NTVMR `<supplied>`; CNTR `~`. **Never witness evidence** (RDR-24) |
| `abbr` | `type` (*nomen sacrum*, …), `content[]` | NTVMR `<abbr type="nomSac">`; CNTR `=` |
| `milestone` | `kind` (*page*, *column*, *line*), `n` (verbatim), `ed` | NTVMR `<pb>`, `<cb>`; CNTR `\` `\|` `/`; VRI `<pb ed="M\|V\|T">`; Coptic SCRIPTORIUM breaks; CBETA line IDs |
| `note` | `kind` (*translator*, *editorial*, *apparatus anchor*), `content[]` or `ref`, `resp` | eBible USFX footnotes; CBETA note anchors; VRI `<note>`; NTVMR `<note type="editorial">` |
| `sign` | `v` (`⟦`, `⟧`, `⸀`, `⸂`, `⸃`, `¶`), `meaning`, `resp` | SBLGNT, RP2018 |
| `punct` | `v`, `resp` | CBETA editorial punctuation (`resp` = CBETA) |
| `heading` | `content[]`, `resp` (*source*, *translator*, *editor*) | VRI subheads; Mattison saying titles (`resp` = translator) |
| `pe` | `v` (verbatim) | Pali repetition abbreviations, kept as written |

Unknown source markup is never dropped silently: the adapter maps it to a node or records a validation finding (IMP-05). New node types mean a new content schema version on the revision. The C# model of this tree is a Domain value object; JSON serialization lives in Infrastructure.

### 3.3 Examples (structure only; texts as recorded in M02)

- **Plain verse** (RP2018 John 7:53): `text` = the verse as in the CSV, `markup` = `null`.
- **Witness verse with a correction** (P66, John 7:52): `markup` holds an `app` node with the first-hand reading `εκ της γαλιλαιας ο προφητης` and the corrector's `προφητης εκ της γαλιλαιας` (DOMAIN_MODEL §9 scenario B). `text` holds the default-layer rendering.
- **Empty verse container** (P66, John 7:53): stored with `text` = empty and `is_empty_container = true`, because it is evidence.
- **"No data" placeholder** (NTVMR `<gap reason=""/>` without a published transcription): **not a segment**. It becomes a `revision_coverage` row of kind *no data*.
- **Chinese line inside a sentence** (MA 98, "觀身如身" across lines 582b19 and 582b20): `markup` with `text`, a line `milestone`, more `text`, and `punct` nodes for CBETA's punctuation.

### 3.4 Reading layers

| Layer | Rule |
|---|---|
| `base` | The only layer of a plain segment |
| `firsthand` | Each `app` resolved to its *original* reading |
| `final` | Each `app` resolved to its last recorded correction |
| `hand:<id>` | Resolved up to a named hand |
| `editorial:<resp>` | Editorial corrections of a digital edition applied (CBETA) |

- Layers other than the default are **computed in code from `markup` when needed** (witness comparison, a layer switch in the reader). They are not stored until a measured need appears (D-093).
- **Default layer per revision [R]:** `base` for single-layer sources; `firsthand` for witness transcriptions with corrections; the edition's corrected text (`editorial:CBETA`) for CBETA, with the Taishō base reading available from markup. Confirmed per source in M08.
- In evidence comparisons, supplied text is excluded and gaps never match anything (TECHNICAL_CONSTRAINTS §7.3). Every comparison, count and AI input names its layer.

### 3.5 Character counts [A] D-096

- Counts belong to a **text version revision and a reading layer**, and are always shown with both.
- The user-facing count covers the text of that layer **as displayed, including its whitespace and punctuation**.
- **[R] details (confirmed in M08):** count extended grapheme clusters with .NET's `StringInfo` while importing; exclude notes, reference numbers, markup and editorial additions (supplied text, translator-added headings); store `character_count`, `character_count_layer` and `counting_method` on the revision. Counts for other layers are computed on request. No separate counting infrastructure (D-096).

## 4. Hierarchy and segmentation **[R] R-27**

### 4.1 Divisions

`division` is a tree per revision: level name (from the reference scheme), label, ordinal, materialized path, and the first and last segment sequence numbers it covers. A reader page is one division, or a sub-page of a long one (OQ-25).

### 4.2 Segment granularity per source

| Text | Division levels | Segment | Segment key | Basis |
|---|---|---|---|---|
| Gospel editions, witnesses, eBible translations | chapter | verse | `John.8.12` | Source verse labels normalized to OSIS-style loci |
| Gospel of Thomas (Coptic SCRIPTORIUM, Mattison) | — | saying (prologue = 0) | `saying.77` | TEI `div1 n`; "Saying N" |
| MN 10 (VRI) | section (`subhead`) | sentence within a numbered paragraph | `p105.1` | VRI paragraph numbers are the anchor; the sentence split is **derived**, method recorded (IMP-08) |
| MA 98 (CBETA) | sūtra sections as needed | sentence | `0582b19.1` | Taishō line IDs are the anchor; the split follows **CBETA's editorial punctuation** |
| Ṭhānissaro MN 10 (HTML) | headings as published | paragraph | `para.12` | Derived from HTML; aligned manually to VRI |

- Derived segmentation is versioned. A method change creates a new revision; a key crosswalk is built when a re-import first changes keys (D-093).
- Source locators stay verbatim next to every derived key. *Pe* abbreviations are never expanded in authentic content.

## 5. Locators and numbering systems

- **Several locators per segment** (`segment_locator`): the source's own label (`B04K8V12` or `John.8.12` from NTVMR; `43008012` from CNTR; `JHN.8.12` from USFX; `7,52` from RP CSV; `para 105` from VRI; `T01n0026_p0582b08` from CBETA) and the normalized locus with its sort key. The six John 8:12 notations of SOURCE_FORMAT_ANALYSIS §5 all resolve to `john:nt-verse:John.8.12`.
- **Physical locators** (page, column, line) are `milestone` nodes inside markup, because a verse can span pages (P66 John 7:52 spans page IDs 470 and 480).
- **Locators of non-ingested editions** (PTS MN I 55–63; BJT p. 134) appear only in citations and in the verbatim locator fields of alignment links (LICENSING_ASSESSMENT §5.1).
- **Versification mappings** connect schemes where numbering differs; the Phase 1 Gospel passages checked so far map deterministically.

## 6. Alignment storage

| Kind | Storage | Query |
|---|---|---|
| **Reference-based** (shared loci or mapped schemes) | Nothing extra: the locator index is the alignment | Join the selected segments' loci to other published versions' locators (§7.3) |
| **Manual, source-provided, algorithmic** | `alignment` + `alignment_link` + `alignment_link_range` | Links whose side-A range overlaps the selected sequence range |

- Shapes: 1:1, 1:n, n:m, partial and *no counterpart* (one side empty). Example rows for MN 10 ↔ MA 98 are in DOMAIN_MODEL §9 scenario D.
- Order is not monotonic. Certainty and citations are stored per link. A draft manual alignment is visibly *draft*; algorithmic links are provisional until reviewed (D-095).
- When a new revision appears, links are re-pointed through the key crosswalk; links that cannot be mapped are flagged, never dropped silently.

## 7. Efficient read paths

Every read touches only the rows it returns plus index pages. No query loads a whole work. Sketches are illustrative.

### 7.1 Reader page

```sql
SELECT s.segment_key, s.seq, s.text, s.markup, s.is_empty_container
FROM segment s
JOIN text_version v ON v.current_revision_id = s.revision_id
WHERE v.id = @versionId
  AND s.division_id = @divisionId
  AND s.seq > @afterSeq
ORDER BY s.seq
LIMIT @pageSize;
```

The same query is expressible in LINQ (keyset paging). The reader renders `markup` when present, otherwise `text`.

### 7.2 Passage range

Resolve the two segment keys to sequence numbers through `(revision_id, segment_key)`, then read `seq BETWEEN @start AND @end`. Ranges across divisions work the same way.

### 7.3 Translations and originals of a passage

```sql
WITH selected AS (
  SELECT l.scheme_id, l.locus_sort_key
  FROM segment s
  JOIN segment_locator l ON l.segment_id = s.id
  WHERE s.revision_id = @revisionId AND s.seq BETWEEN @startSeq AND @endSeq
    AND l.scheme_id = @canonicalSchemeId
)
SELECT v.key, v.kind, v.language_tag, o.segment_key, o.text, o.markup
FROM selected sel
JOIN segment_locator l2 ON l2.scheme_id = sel.scheme_id AND l2.locus_sort_key = sel.locus_sort_key
JOIN segment o ON o.id = l2.segment_id
JOIN text_version v ON v.current_revision_id = o.revision_id
WHERE v.id <> @versionId
  AND NOT EXISTS (SELECT 1 FROM revision_source rs
                  JOIN dataset_version dv ON dv.id = rs.dataset_version_id
                  LEFT JOIN usage_verdict u ON u.dataset_id = dv.dataset_id
                       AND u.use = 'PrivateReading' AND u.profile = @profile
                  WHERE rs.revision_id = o.revision_id AND COALESCE(u.verdict, 'denied') <> 'allowed')
ORDER BY v.language_tag, v.key, o.seq;
```

The last condition keeps out any version whose datasets do not all allow reading in the current profile; a missing verdict counts as denied. In the public profile the same check also requires `PublicDisplay` (PROVENANCE_AND_RIGHTS §5). Versions without shared loci are answered from stored alignment links, or shown as *not aligned*. Preferred-language ordering is applied in the handler (UI_UX_GUIDELINES §20).

### 7.4 Witnesses for a passage

```sql
SELECT a.witness_id, a.resolved_status, a.review_state, a.conflict, a.start_key, a.end_key
FROM attestation a
WHERE a.work_id = @workId AND a.scheme_id = @schemeId
  AND a.key_range && int8range(@startKey, @endKey, '[]');
```

Served by the GiST index; runs in an Infrastructure query service (ONION_CQRS_MODULES §5.3). Witness details and displayable dating hypotheses are joined directly. Readings come from the witnesses' transcription segments at the same loci, in the requested layer.

### 7.5 Parallels of a passage

Relations of the work from `relation_endpoint (work_id)`, then the links of the relation's alignment whose side range overlaps the selected sequence range. *No counterpart* links are returned too, so the UI can say "no corresponding section".

### 7.6 Expected volumes (estimate, to be measured)

The MVP corpus (INITIAL_CORPUS) is on the order of tens of thousands of segments, well within EF Core batched inserts and indexed queries. Later Phase 1 growth reaches millions of rows. The INF-16 baseline is measured from M08.

## 8. Manuscript corrections and partial coverage

- **Corrections:** `app` nodes in markup, layers computed from them, layer-qualified support in variation readings, hands in the `Witness` record (DOMAIN_MODEL §6.4, scenario B).
- **Transcription coverage:** `revision_coverage` (*transcribed* and *no data* ranges).
- **Extant coverage and original extent:** `witness_coverage` and `coverage_range`.
- **Attestation derivation** reads these and the markup, never AI output (DOMAIN_MODEL §6.6). Inferred findings stay provisional until reviewed (D-095).

## 9. Import path (storage view) [A] D-093 / mechanism [R] R-37

```
acquire (access rules, exclusions) ─► store raw file (SHA-256) ─► record dataset version
  ─► rights policy: local storage allowed? ─(no)─► catalogue only, stop
  ─► adapter parses (streaming; safe XML: no DTD, no external entities) ─► validate (IMP-05)
  ─► create revision (importing) ─► insert divisions, segments, locators in EF Core batches, one checkpoint per batch
  ─► validate content ─► publish (one short transaction) ─► derive: counts, attestations (M08), later search data and embeddings
```

- **One import job per dataset version**, checkpointed and idempotent. The same dataset version, adapter version and configuration produce the same content digest; an identical re-import creates nothing new (IMP-06).
- **New upstream version:** a new revision; the old one is *superseded* but kept, because alignments and AI results reference it.
- **Recovery:** a restart leaves an *importing* revision that is resumed from its checkpoint or discarded and retried (IMP-07).
- **Bulk performance:** EF Core batching first; `COPY` only if measurements require it.

## 10. Original source file storage

- **Port:** `IFileStore` (Application) with a local implementation (Infrastructure); object storage can replace it later (D-034, DATA-07).
- **Layout:** content-addressed paths (`sha256/ab/cd/<full-hash>`); original name, URL, retrieval time and dataset version live in `source_file`.
- **Location:** a dedicated volume or host directory, separate from the PostgreSQL data directory and from the application image (D-083, D-092); never inside the Git working tree unless gitignored. Host location: **[O] OQ-49**.
- **Rights:** a file is stored only when the dataset's local-storage verdict allows it. Catalogue-only and reference-only sources (PTS, SLTP) have records and citations, but no stored text files (D-074).
- **Backups:** together with the database (DOCKER_DEPLOYMENT §8).

## 11. Search implications (M10)

- Search reads `segment.text` (and, where needed, other layers computed from markup) of **published** revisions whose datasets allow **lexical indexing** (PROVENANCE_AND_RIGHTS §6).
- Normalized forms are computed by versioned profiles per language (PERSISTENCE_DESIGN §11) and stored as derived data with `tsvector` and trigram indexes, designed in M10.
- Gaps never match; supplied text is excluded from witness evidence; witness hits show the siglum and kind *transcription* (SRCH-06). Preferred-language ranking is a boost, never a filter (SRCH-07). Versions excluded for rights reasons are reported, not hidden silently.
- Lexical search does not depend on Analysis (D-093).

## 12. Vector search implications (M11)

- **Analysis units** are ranges over segments of one revision (verse, saying, paragraph, window), defined by the embedding configuration (CAI-07). Each embedding row stores the revision, the sequence range, the layer and the configuration.
- **Separate from text** (D-027, CAI-04): dropping embeddings leaves the corpus untouched.
- **Rights-gated:** only revisions whose datasets allow **embeddings** are embedded; retrieval returns only units that are still allowed (DOMAIN_MODEL §9 scenario E).
- One embedding space per configuration; scores are never compared across configurations. Index type and dimensions are decided in M11.
- **Where embeddings live (D-099, D-100, 2026-10-25):** in the storage of future local AI processing on the owner's computer (technology open, OQ-55), not in the initial public database. The public database receives published, prepared results (OQ-56).
- *Dated note (2026-12-24, [D-127](ARCHITECTURE_DECISIONS.md#d-127); in source, not applied):* the M11 embeddings get a home in the application database (`embeddings` schema, `real[]`). An analysis unit is one segment of an admitted revision (`processing.analysis_unit`); a range is a context span with ordered members (`semantics.context_span_member`). No text is copied: inputs are kept as SHA-256 of the canonical text under the declared input form. [UNIFIED_DATABASE_SCHEMA](UNIFIED_DATABASE_SCHEMA.md).
