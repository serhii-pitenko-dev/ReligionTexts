# Unified database schema (M12.1)

**Status (2026-12-24, run 20261224-001, task 001).** Implemented **in source code only**: EF Core configurations
and the migration `20261224092632_UnifiedAnalysisSchemas`, tested on isolated, disposable, synthetic databases. **The
migration has not been applied to any existing database, no data has been transferred, and no deployment uses this
schema.** The transfer of the M11 results is prepared, not executed: [M12_1_MIGRATION_RUNBOOK](../M12_1_MIGRATION_RUNBOOK.md).
The decision behind it is [D-127](../history/architecture/ARCHITECTURE_DECISIONS.md#d-127).

Related: [PERSISTENCE_DESIGN](../history/architecture/PERSISTENCE_DESIGN.md) · [DOMAIN_MODEL](../history/architecture/DOMAIN_MODEL.md) ·
[ARCHITECTURE_DECISIONS](../history/architecture/ARCHITECTURE_DECISIONS.md) · tooling: `scripts/migration/m11-unify/README.md`

## 1. What changes and what does not

| | Before (M11, D-122) | After M12.1 (D-127) |
|---|---|---|
| Databases | `religiontexts` (catalogue, texts) **and** a separate local `rt_m11_analysis` (pgvector) | one `religiontexts` |
| Schemas | `public` | `public` (unchanged), `processing`, `embeddings`, `semantics` |
| Text of a verse | `public.segment` and two copies in the analysis store (`stored_text`, `input_text`, `context_span.input_text`) | `public.segment` only; the analysis keeps SHA-256 of its inputs |
| Identity of a verse in the analysis | the analysis store's own copy of segment ids, checked by a digest | a foreign key to `public.segment (id, revision_id)` |
| Vectors | pgvector `vector(n)`, one table per dimension | `real[]`, one table per unit kind, dimension enforced per configuration |
| Reader | `ConnectionStrings:Analysis` to the separate store | the application's own connection, unless `ConnectionStrings:Analysis` is still set |
| `public` schema DDL | — | **byte-identical** (test T03: `pg_dump -s -n public` with and without the migration) |

The migration is **additive**: it creates three schemas and 23 empty tables and alters nothing in `public`. An API image
built before it keeps working on a migrated database (tests T20, T20b), so the application can be rolled back without
rolling back the database.

The `verification` schema named in the owner's decision is **not created**: no approved table needs it yet (verification
workflows are planned, D-128/D-132, not implemented). Creating an empty schema would be a speculative artifact.

## 2. Ownership

| Schema | Owns | Does not own |
|---|---|---|
| `public` | the canonical catalogue and texts: works, versions, revisions, segments, rights, usage authorizations | anything model-dependent |
| `processing` | which revisions and segments are admitted to analysis (`input_revision`, `analysis_unit`), under which authorization (`input_authorization`); the provenance of every computed row (`analysis_run`); transfers into the database (`analysis_import`) | results |
| `embeddings` | encoding configurations, vectors, and the vector-derived results: retrieval candidates, nearest neighbours, span neighbourhoods | NLI and relations |
| `semantics` | context methods and spans (ordered segment references), the NLI classifiers and **all pair judgments (NLI)**, relation methods, the relation candidate pools and the final passage relations | vectors |

Provenance has one owner, `processing.analysis_run`: every result row carries a `run_id`, and the run names the
configuration and method it ran (check `ck_analysis_run_subject`: an `encode` run names exactly an encoding
configuration, a `retrieve` run a configuration and a retrieval method, a `judge` run only its relation method (the
method names the classifier), and a `retrieve_context`, `relate` or `neighbors` run a
configuration and a relation method). The configuration records hold the model repository, revision, prompt, pooling,
precision and parameters (`config` jsonb) with a SHA-256 over them.

## 3. Entity relationships

```mermaid
erDiagram
  TEXT_VERSION_REVISION ||--o{ SEGMENT : "public"
  TEXT_VERSION_REVISION ||--o| INPUT_REVISION : "admitted (RESTRICT)"
  USAGE_AUTHORIZATION ||--o{ INPUT_AUTHORIZATION : "public"
  INPUT_REVISION ||--|{ INPUT_AUTHORIZATION : "per use"
  INPUT_REVISION ||--|{ ANALYSIS_UNIT : ""
  SEGMENT ||--o| ANALYSIS_UNIT : "(id, revision_id) RESTRICT"
  INPUT_REVISION ||--o{ CONTEXT_SPAN : ""
  CONTEXT_SPAN ||--|{ CONTEXT_SPAN_MEMBER : "ordinal 1..n"
  ANALYSIS_UNIT ||--o{ CONTEXT_SPAN_MEMBER : "(segment, revision)"
  CONTEXT_METHOD ||--o{ UNIT_CONTEXT : ""
  ANALYSIS_UNIT ||--o{ UNIT_CONTEXT : ""
  CONTEXT_SPAN ||--o{ UNIT_CONTEXT : "(span, revision)"
  ENCODING_CONFIG ||--o{ SEGMENT_EMBEDDING : "(id, dimension, unit_kind)"
  ENCODING_CONFIG ||--o{ CONTEXT_EMBEDDING : "(id, dimension, unit_kind)"
  ANALYSIS_UNIT ||--o{ SEGMENT_EMBEDDING : ""
  CONTEXT_SPAN ||--o{ CONTEXT_EMBEDDING : ""
  RETRIEVAL_METHOD ||--o{ SIMILARITY_CANDIDATE : ""
  ANALYSIS_UNIT ||--o{ SIMILARITY_CANDIDATE : "source, target"
  WORK ||--o{ SIMILARITY_CANDIDATE : "target work"
  ENCODING_CONFIG ||--o{ SEGMENT_NEIGHBOR : ""
  ENCODING_CONFIG ||--o{ SPAN_NEIGHBORHOOD : "context config"
  CLASSIFIER_CONFIG ||--o{ PAIR_JUDGMENT : ""
  CONTEXT_METHOD |o--o{ PAIR_JUDGMENT : "premise form (null = verse)"
  ANALYSIS_UNIT ||--o{ PAIR_JUDGMENT : "premise, hypothesis"
  CONTEXT_METHOD ||--o{ RELATION_METHOD : ""
  CLASSIFIER_CONFIG |o--o{ RELATION_METHOD : ""
  RELATION_METHOD ||--o{ CONTEXT_CANDIDATE : ""
  RELATION_METHOD ||--o{ PASSAGE_RELATION : ""
  RELATION_METHOD ||--o{ RELATION_SOURCE : ""
  ANALYSIS_RUN ||--o{ SEGMENT_EMBEDDING : "run_id (every result table)"
  ENCODING_CONFIG |o--o{ ANALYSIS_RUN : "subject"
  ANALYSIS_IMPORT {
    uuid id
    text source_key "unique"
    text manifest_sha256
  }
```

Every result table (`segment_embedding`, `context_embedding`, `similarity_candidate`, `similarity_candidate_source`,
`segment_neighbor`, `span_neighborhood`, `pair_judgment`, `context_candidate`, `passage_relation`, `relation_source`)
has a `run_id` foreign key to `processing.analysis_run`; the diagram shows one for readability. Every foreign key is
`ON DELETE RESTRICT`.

## 4. Tables

| Table | Key | Main rules (constraint names) |
|---|---|---|
| `processing.input_revision` | `revision_id` → `public.text_version_revision` | admitted digest and segment count (`ck_input_revision_*`); `scope_order` |
| `processing.input_authorization` | (`revision_id`, `use`) | `use` ∈ `embeddings`, `llm_inference` (`ck_input_authorization_use`); → `public.usage_authorization` |
| `processing.analysis_unit` | `segment_id`; AK (`segment_id`, `revision_id`) | composite FK to `public.segment (id, revision_id)` (`fk_analysis_unit_segment`): a unit cannot claim another revision than its segment's |
| `processing.analysis_run` | `id` (UUID) | kind and status enums; subject per kind (`ck_analysis_run_subject`); `finished_at ≥ started_at`; `rows_written ≥ 0`; `details` is an object; `external_reference` keeps the source system's run id |
| `processing.analysis_import` | `id`; unique `source_key` | manifest SHA-256, row counts, id maps, digests (`details`) |
| `embeddings.encoding_config` | `id` (smallint identity); AK (`id`, `dimension`, `unit_kind`); unique `config_sha256` | dimension 1…16000; `unit_kind` ∈ `segment`, `context_span`; model revision ≥ 7 characters |
| `embeddings.segment_embedding` | (`encoding_config_id`, `segment_id`) | `real[]` of exactly `dimension` finite, non-null elements (`ck_segment_embedding_vector`); FK (`encoding_config_id`, `dimension`, `unit_kind`) to the configuration's AK; `unit_kind = 'segment'`; `input_sha256` |
| `embeddings.context_embedding` | (`encoding_config_id`, `context_span_id`) | the same, with `unit_kind = 'context_span'` |
| `embeddings.retrieval_method` | `id`; unique `name`, `method_sha256` | |
| `embeddings.similarity_candidate` | (config, method, source, target) | unique rank per target work and (partial) overall rank; source ≠ target; `target_work_id` → `public.work` |
| `embeddings.similarity_candidate_source` | (config, method, source) | how many candidates each source received |
| `embeddings.segment_neighbor` | (config, source, target work, rank 1…3) | unique (config, source, target) |
| `embeddings.span_neighborhood` | (context config, context method, span) | `k ≥ 1`, mean score |
| `semantics.context_method` | `id`; unique `name`, `method_sha256` | |
| `semantics.context_span` | `id` (bigint identity); AK (`id`, `revision_id`); unique (`revision_id`, `first_sequence`, `last_sequence`) | `member_count = last − first + 1`; `input_sha256` of the joined member inputs |
| `semantics.context_span_member` | (`context_span_id`, `ordinal`) | composite FKs to the span's and the unit's (`segment_id`, `revision_id`): **a span's members are segments of the span's own revision**; unique (span, segment) |
| `semantics.unit_context` | (`context_method_id`, `segment_id`) | the span that is the unit's context, with the units before and after it |
| `semantics.classifier_config` | `id`; unique `config_sha256`, `model_key` | label set (≥ 2 labels), licence, precision |
| `semantics.pair_judgment` | `id` (bigint identity); unique (classifier, premise form, premise, hypothesis) `NULLS NOT DISTINCT` | probabilities in [0, 1]; premise ≠ hypothesis; premise form NULL = the verse, otherwise the unit's context span of that method |
| `semantics.relation_method` | `id`; unique `name`, `method_sha256` | → context method, → classifier (nullable), `params` |
| `semantics.context_candidate` | (config, method, source, target) | unique pool rank; fused, verse and context scores |
| `semantics.passage_relation` | (config, method, source, target) | `kind` ∈ `similar`, `opposite`; rank 1…3; unique (config, method, source, kind, rank); `evidence` object |
| `semantics.relation_source` | (config, method, source) | similar/opposite counts 0…3 and pool sizes examined |

Indexes besides the primary and alternate keys: 67 (the unique rules above, and one index per foreign key whose columns
are not the leading columns of a key). No vector index: see §6.

## 5. Invariants the database enforces

| Requirement | How it is enforced | Tested |
|---|---|---|
| Canonical source identity: an analysed verse **is** a canonical segment of one revision | `fk_analysis_unit_segment` (`segment_id`, `revision_id`) → `public.segment (id, revision_id)`; spans and contexts refer to units through (`segment_id`, `revision_id`) | C06, C11, C13 |
| A new revision gets its own analysis; old analysis stays with its revision | analysis rows refer to a unit, a unit to exactly one revision; nothing is keyed by work or verse label | C07 |
| No model-dependent text copy as source of truth | no text column anywhere in the three schemas; inputs are kept as SHA-256 (`input_sha256`) of the canonical text under the declared input form | export check T08d (no text in any section) |
| Source deletion with dependencies is denied | every FK `ON DELETE RESTRICT`; published revisions are also guarded by `trg_text_version_revision_published_immutable` | C08, C08b, C14 |
| Model-specific dimensions | vector length = configuration's `dimension` (`ck_*_vector`) and FK on (`id`, `dimension`, `unit_kind`) | C01, C04 |
| Vectors of different models or unit kinds are not interchangeable | `unit_kind` fixed per table and part of the FK; results reference one `encoding_config_id` | C05; integrity check "results compare only segment configurations" |
| Finite vectors | no NULL, NaN or ±Infinity element (`ck_*_vector`) | C02, C03 |
| Provenance of every result | NOT NULL `run_id` FK; the run's kind and subject must match the table (checked by verify-target.sql, one check per result table) | T12 (19 integrity checks) |
| One judgment per classifier, premise form and pair | `ux_pair_judgment_pair NULLS NOT DISTINCT` | C09 |
| Rights at admission | `input_authorization` → an approved `usage_authorization` of the revision's dataset; the load requires it (gates G5, G6) | N04–N07, C12 |

## 6. Vectors: `real[]`, not pgvector, in the application database

**Problem.** The application database runs on the stock `postgres:18` image without pgvector, and D-099 keeps the
public deployment free of pgvector, embeddings and inference. M11's vectors must still be stored exactly.

**Choice.** `real[]` (float4, the same element type pgvector stores), with a CHECK that the array is one-dimensional,
has exactly `dimension` elements and contains no NULL, NaN or infinity.

| | `real[]` (chosen) | pgvector `vector(n)` |
|---|---|---|
| Needs an extension | no: runs on the current image, main and stand alike | yes: a new image for main and stand, and for any public copy |
| Exact transfer from M11 | yes: `vector::real[]` is lossless; text with `extra_float_digits = 1` round-trips; verified by `md5(array_send(v))` | yes |
| Per-row dimension rule | CHECK + composite FK | type modifier per column (one table per dimension, as in M11) |
| Similarity search in SQL | full scan with array arithmetic (fine for the stored, precomputed results the site reads) | operators and HNSW/IVF indexes |
| Storage | 4 bytes/element + array header (≈ 24 B) | 4 bytes/element + 8 B |

**Consequence.** The site never searches vectors: it reads precomputed candidates and relations. Where a local
processing database has pgvector, the same column is indexable without a copy:
`CREATE INDEX … USING hnsw ((embedding::vector(384)) vector_cosine_ops) WHERE encoding_config_id = 3` (one partial index
per configuration, because pgvector indexes need a fixed dimension). Test T23 shows the planner uses such an index and
that the `real[] ↔ vector` cast is exact. No such index is created by the migration: no current query needs it, and the
application image has no pgvector. Note that Harrier's stored vectors are not unit length (Matt.5.44: norm 1.003871),
so similarity is computed as true cosine, never as a dot product.

## 7. Mapping from the M11 analysis store

Identity is carried by natural keys, never by numeric ids, because the numbers of two databases need not agree
(the load maps every id and records the maps in `processing.analysis_import.details.id_maps`).

| M11 table(s) | Target | Natural key used to map | Transformation |
|---|---|---|---|
| `input_revision` | `processing.input_revision` | revision UUID; digest, segment count, version, work and dataset version must equal the target's (gate G2) | — |
| `usage_authorization_ref` | `processing.input_authorization` (`embeddings`) | dataset key + use + basis + decision reference → exactly one approved target authorization with an allowed verdict (G5) | — |
| (none) | `processing.input_authorization` (NLI use) | owner decision N1 (`NLI_USE`) → exactly one approved authorization per dataset (G6) | — |
| `analysis_unit` | `processing.analysis_unit` | revision UUID + `segment_key`; sequence, stored-text SHA-256 and input SHA-256 must equal the target segment's (G3) | text columns not transferred |
| `encoding_config` | `embeddings.encoding_config` | `config_sha256` | `unit_strategy` verse→`segment`, context-span→`context_span` |
| `retrieval_method`, `context_method`, `relation_method` | same names | `method_sha256` | — |
| `classifier_config` | `semantics.classifier_config` | `config_sha256` | — |
| `analysis_run`, `relation_run` | `processing.analysis_run` | run UUID | merged, same UUID; `retrieve-context` → `retrieve_context`; the Bridge run id kept in `external_reference` |
| `embedding_1024/1536/384` | `embeddings.segment_embedding` | config + unit | `vector::real[]`; `input_sha256` from the unit |
| `context_embedding_1024/1536/384` | `embeddings.context_embedding` | config + span | `vector::real[]` |
| `context_span` | `semantics.context_span` + `context_span_member` | revision + first and last sequence | members derived from the sequence range; their joined inputs must hash to the span's `input_sha256` (gate context-identity) |
| `unit_context` | `semantics.unit_context` | method + unit | — |
| `candidate`, `candidate_source` | `embeddings.similarity_candidate`, `…_source` | config + method + source + target | target work = the target unit's work (G4) |
| `verse_neighbor`, `span_neighborhood` | `embeddings.segment_neighbor`, `span_neighborhood` | as keyed | — |
| `pair_judgment` | `semantics.pair_judgment` | classifier + premise form + premise + hypothesis | new identity; the old `judgment_id` is not kept |
| `context_candidate`, `relation`, `relation_source` | `semantics.*` | config + method + source (+ target) | `relation` → `passage_relation` |
| `schema_version`, 4 views | not transferred | — | the load requires schema version 3 |

Row counts measured read-only on 2026-12-24: the 27 source tables hold 2,683,291 rows; the 21 target tables will hold
**2,693,434** (−3 `schema_version`, −1 `usage_authorization_ref`, +10,147 `context_span_member`), plus 4 or 8
`input_authorization` rows depending on N1. Per table: [runbook §3](../M12_1_MIGRATION_RUNBOOK.md#3-quantified-acceptance-criteria).

## 8. Worked example: Matt.5.44

Values read from the live M11 store and the stand on 2026-12-24 (read-only; evidence
`data/verification/20261224-001/task001/evidence/matt5-44/`).

| Layer | Source (M11 store) | Target (after an approved load) |
|---|---|---|
| Canonical text | `public.segment` id 2842, revision `01a1fb2d-f95f-7d53-87af-303c2aeeaa40` (Matthew, Synodal), `segment_key` Matt.5.44, seq 134 | unchanged: the only copy of the text |
| Admission | `input_revision` Matthew: digest `4d455341…`, 1,071 segments | `processing.input_revision` same revision, same digest and count; `input_authorization` (`embeddings` → D-121's authorization `01a2554b-…`) and the N1 use |
| Unit | `analysis_unit` 2842, stored 143 characters, input 141 characters (whitespace normalized), input SHA-256 `7a4d321b…` | `processing.analysis_unit` (2842 or the target's id for that revision and key, revision); input hash checked against the canonical segment |
| Context | `unit_context` method 1 → span 60 = seq 133–135, 1 before and 1 after, `input_sha256 c9b44bfd…` | `semantics.context_span` (new id, revision, 133, 135, 3, `c9b44bfd…`) with members 1: Matt.5.43, 2: Matt.5.44, 3: Matt.5.45; `unit_context` (method, unit, span, 1, 1) |
| Vectors | Harrier 1024 d (config 1, norm 1.003871, md5 `8665255047c3b999445875fbccce4c92`), FRIDA 1536 d (`62213c0b…`), E5-small 384 d (`ac600f46…`); context vectors for span 60 under configs 11–13 | three `segment_embedding` rows, each under its own configuration (FK on id, dimension, kind), byte-identical `md5(array_send(embedding))`; three `context_embedding` rows |
| Retrieval | 30 candidates per model (10 per other Gospel); top 3 for all models Luke.6.27, Luke.6.28, Luke.6.35 (Harrier 0.941741, FRIDA 0.936733, E5 0.959326) | `similarity_candidate`, same scores bit for bit (float8 send form in the digest); same ranks |
| NLI | as premise: classifier 1 → 108 verse + 102 context judgments; classifier 6 → 108 + 103 | `semantics.pair_judgment`, same probabilities, premise form NULL (verse) or the context method |
| Relations | method 3: similar 1–3 = Luke.6.27, 6.28, 6.35 with checks, 0 opposite; `relation_source` 3/0 of 10/30 | `semantics.passage_relation` and `relation_source`, same values and `evidence` |
| What the reader shows | stand `/api/text-versions/{synodal}/similar?segment=Matt.5.44` | the same JSON (test T17 proves byte-identical JSON on the synthetic fixture) |

## 9. How the deployments use it

- **Stand (18730) and main site (8080):** the API reads the analysis schemas over its normal connection when
  `ConnectionStrings:Analysis` is not set (`SimilarResultsStore.AnalysisSchemas`). When it is set, it reads the separate
  M11 store as before (`SimilarResultsStore.M11AnalysisDatabase`), which is the rollback path during the cutover. An
  application database whose analysis schemas are empty answers *NotConfigured*, as a copy without results does today
  (test T18). The reader runs in a read-only, repeatable-read transaction.
- **Main site specifics:** the main database has **no embeddings authorization** today (its embeddings verdict is
  denied), so the load stops at gate G5 until the owner records one (OQ-59, runbook decision N2). The site shows results only
  when the text version is readable and the embeddings verdict allows it, exactly as the stand's reader does.
- **Public deployment (D-099):** no GPU, no inference and no pgvector: the vectors are plain `real[]` and the reader
  needs only the result tables. Whether a public copy carries the vectors at all is part of the publication protocol
  (OQ-56, open).

## 10. Extensibility (planned, not implemented)

| Future need | Where it fits | Decision |
|---|---|---|
| Speaker verification (initial and verified result, reviewer, reasons, uncertainty; reuse for unchanged input) | a `verification` schema, keyed by `analysis_unit` and an input hash, with runs in `processing.analysis_run` (new kinds) | D-128 |
| B3 passage analysis and statements (zero or more, typed instruction/idea/event; missing ≠ empty) | `semantics`, keyed by unit/context span and run; an explicit "empty result" row | D-129 |
| Citations as segment + character coordinates, constrained to an allowed set | a citation table referencing `analysis_unit` with start/end offsets into the canonical text | D-127, D-138 |
| Reconciliation and review queue | `verification`, referencing both models' statements | D-132 |
| Executor state (units, attempts, pause/stop, diagnostics) | `processing` | D-135, D-136 |
| A separate, confirmed deletion of an edition with its analysis | an explicit operation that deletes dependents in order; RESTRICT stays the default | D-127 |

None of these tables exists. Each needs its own approved design.
