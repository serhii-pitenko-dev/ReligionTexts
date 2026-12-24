# Persistence Design — EF Core Code First on PostgreSQL (M03)

**Status:** revised after the owner decision "Simplify the Monolith" (D-085–D-093); reconciled with the database and deployment decisions D-098–D-101 (2026-10-25) · **Date:** 2026-10-23 · **M12.1 (2026-12-24):** §4 and §7.6 describe the analysis schemas of D-127 (in source, not applied)
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md) · [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md) · [DOCKER_DEPLOYMENT](DOCKER_DEPLOYMENT.md) · [TECHNICAL_CONSTRAINTS §7](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx). Table lists are **logical** designs. Tables are created by reviewed migrations **only when a feature needs them** (D-093); the "First needed" column says when.

*2026-11-13 (M07-B and M07-C, Bridge run 20261112-001; implemented and verified in isolation, not yet reviewed or deployed; later that day reviewed, accepted and deployed to the local stack, run 20261113-002):* the collection, reference-scheme and segment-locator tables were built with three departures from the logical lists below:
- collections have no `parent_id`; membership rows are the only hierarchy;
- a work's canonical scheme is the table `work_canonical_scheme`, not the column `work.canonical_scheme_id`;
- `segment_locator` belongs to a versioned `segment_locator_set` per revision and scheme, and carries `set_id`, `revision_id` and `sort_key`.

`scheme_level` is named `reference_scheme_level`. These are implementation defaults, with their reasons, in [M07BC_DESIGN_VERIFICATION §4](../M07BC_DESIGN_VERIFICATION.md#4-implementation-defaults).

*2026-11-14 (M07-D, Bridge run 20261114-001; implemented and verified in isolation, not yet reviewed or deployed):* `bibliographic_reference` was built with the logical columns, except that:
- authors and links are the ordered tables `bibliographic_reference_author` and `bibliographic_reference_link`, instead of `authors` and a single `url` column;
- pages are `page_start` and `page_end`, and the table adds `volume`, `edition`, `title_language`, `checked_on`, `verification_basis` and `decision_reference`.

Citations follow the `*_citation` tables of §7.2: each owner maps its own table with `CitationMapping.OwnsCitations` (reference foreign key `ON DELETE RESTRICT`); no generic citation table exists, and none is created before an owner exists. These are implementation defaults, with their reasons, in [M07D_DESIGN_VERIFICATION §4](../M07D_DESIGN_VERIFICATION.md#4-implementation-defaults).

*2026-11-14 (M07-E, Bridge run 20261114-002; implemented and verified in isolation, not yet reviewed or deployed):* `dating_hypothesis` was built for work subjects only: `work_id` is required (`ON DELETE RESTRICT`) and the `collection_id`, `witness_id` and `scribal_hand_id` columns and their exactly-one check are left to the blocks that add those subjects. `HistoricalDate` maps to `earliest_year`, `latest_year` (`integer`, astronomical), `date_kind`, `precision`, `circa` and `source_expression`, as §2 plans; checks repeat each date kind's shape and span, the year bounds and the events a work may date. Citations are in `dating_citation` and, for the evidence of a status other than *unassessed*, `dating_status_citation`; every citation table now has a `position` column (unique per owner) for the stored order. The index on `(work_id)` is plain, not partial. Defaults and reasons: [M07E_DESIGN_VERIFICATION §4](../M07E_DESIGN_VERIFICATION.md#4-implementation-defaults).

*2026-11-14 (M07-F, Bridge run 20261114-003; implemented and verified in isolation, not yet reviewed or deployed):* `editorial_text` was built for tradition subjects only: `tradition_id` is required (`ON DELETE RESTRICT`), and no collection or work subject columns exist yet. `review_status` is `state` (`draft`, `reviewed`) with the review columns `reviewer`, `reviewed_on`, `approval_reference` and `review_recorded_at`, which a check requires exactly for a reviewed text; `revision` is unique per tradition and language. The citation table is named `editorial_text_citation` (the logical list says `editorial_citation`), with the shared `position` column. Defaults and reasons: [M07F_DESIGN_VERIFICATION §4](../M07F_DESIGN_VERIFICATION.md#4-implementation-defaults).

*2026-11-15 (M07, Bridge run 20261115-001; implemented and verified in isolation, not yet reviewed or deployed):* `publication_date_claim` (§7.3) was built with the date and claim columns of `dating_hypothesis` (the same date-shape, bounds and enum checks), plus `publication_id` (`ON DELETE RESTRICT`), `event` (`translation`, `publication`, `revision`) checked against `event_type`, `decision_reference` and `recorded_at`. Its citations are in `publication_date_citation` and `publication_date_status_citation`; values read in a dataset's own metadata are in `publication_date_source_evidence` (`dataset_id` `RESTRICT`, http(s) `source_url`, `locator`, verbatim `value` of at most 300 characters, `retrieved_at`, optional lower-case `sha256`, `position`), a table §7 does not list. Migration `20261115114934_PublicationDateClaims` adds only these four tables. Details: [M07_ACCEPTANCE_REPORT §3.1](../M07_ACCEPTANCE_REPORT.md#31-publication-date-claims-implementation-defaults-pd1pd11).

*2026-11-21 (M08, Bridge run 20261120-004; implemented and verified in isolation, not yet reviewed or deployed):* migration `20261120201210_WitnessRecordsAndRestatements` adds `witness_holding` with `witness_holding_citation`, and `witness_date_claim` with `witness_date_citation` and `witness_date_status_citation` (the dating columns and checks of `dating_hypothesis`, with `event_type` fixed to `witness_production`). Holdings are not a separate institution table; `witness_identifier`, `scribal_hand` and `witness_archive_link` are not created. On `usage_authorization` it adds the nullable `restates_id` and `superseded_at`, the status `superseded` and a check that `superseded_at` is set exactly for that status: an owner authorization can be restated with a new basis while the old row is kept (the `russyn` PrivateReading basis under D-106). Additive only; the SQL is in `data/verification/20261120-004/checks/` (gitignored).

## 1. Approved constraints

A summary only: each row is a short reminder, and the linked record is canonical, with its full wording, qualifications and rationale ([ARCHITECTURE_DECISIONS](ARCHITECTURE_DECISIONS.md) for architectural decisions, [DECISIONS](../DECISIONS.md) for the others). The sections below explain how this design applies them.

| Constraint | Decision |
|---|---|
| PostgreSQL is the primary database; pgvector is the preferred vector solution (scope narrowed by D-099 and D-100, below); FTS and `pg_trgm` | [A] [D-003](ARCHITECTURE_DECISIONS.md#d-003), [D-004](ARCHITECTURE_DECISIONS.md#d-004), [D-005](ARCHITECTURE_DECISIONS.md#d-005) |
| **One PostgreSQL database dedicated to ReligionTexts**, not shared with AI Collaboration Bridge; EF Core persistence and migrations in `ReligionTexts.Infrastructure`; deployment configuration under `backend/` | [A] [D-098](ARCHITECTURE_DECISIONS.md#d-098) |
| **pgvector is not required in the initial public database.** Embeddings and vector indexes belong to future local AI processing, which may have its own storage (technology open, OQ-55). Prepared results are published to this database (OQ-56) | [A] [D-099](ARCHITECTURE_DECISIONS.md#d-099), [D-100](ARCHITECTURE_DECISIONS.md#d-100) |
| EF Core Code First with the official Npgsql provider and Fluent API; EF Core Migrations in Git, reviewed before they are applied; no Database First | [A] [D-081](ARCHITECTURE_DECISIONS.md#d-081) |
| **One PostgreSQL instance, one logical database, one initial DbContext**; **no schema per module requirement**; foreign keys and joins used normally | [A] [D-089](ARCHITECTURE_DECISIONS.md#d-089) |
| `text` for ordinary segments; `jsonb` only where structured source content requires it | [A] [D-091](ARCHITECTURE_DECISIONS.md#d-091) |
| Schema migrations separate from text ingestion; corpora never in migrations | [A] [D-082](ARCHITECTURE_DECISIONS.md#d-082) |
| No automatic migration during normal API startup; a one-off migration process may use the application image | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083), [D-092](ARCHITECTURE_DECISIONS.md#d-092) |
| No repository per entity; EF Core is the persistence abstraction; SQL and Dapper allowed for complex reads | [A] [D-088](ARCHITECTURE_DECISIONS.md#d-088) |
| EF Core batched inserts first; optimize only when measured | [A] [D-093](ARCHITECTURE_DECISIONS.md#d-093) |

## 2. Code First principles

- **Domain types are plain C#**, with private setters and a private parameterless constructor for EF Core. No `[Key]`, `[Table]` or EF types in Domain.
- **Strongly typed IDs** (`readonly record struct WorkId(Guid Value)`) where they prevent mix-ups; mapped with value converters in Infrastructure.
- **Value objects** map as EF Core complex or owned types (single-valued) or owned collections in their own tables (titles, citations, contributors). `HistoricalDate` maps to explicit columns (`earliest_year`, `latest_year`, `date_kind`, `precision`, `circa`, `source_expression`), never `date` or `timestamp` (DATA-12).
- **Enums are stored as text** with a check constraint. No lookup tables for closed vocabularies.
- **Ranges** (locus ranges) are two `bigint` columns in the mapping plus, where overlap queries need it, a stored generated `int8range` column with a GiST index. Domain types never see Npgsql range types.
- **Navigation properties** are used where the domain relationship is real (a text version's work, a revision's text version). Large collections (segments of a revision) have no navigation property that could load them all.

## 3. DbContext [A] D-089

- **One `AppDbContext`** in `ReligionTexts.Infrastructure/Persistence`.
- Entity configurations live in `Persistence/Configurations/<Area>/` and are applied with `modelBuilder.ApplyConfigurationsFromAssembly(...)`. No contributor or plug-in mechanism.
- Application handlers use it through `IAppDbContext` (**[R] R-32**; allowed by the owner, OQ-53): `DbSet<T>` properties for the aggregates the use cases need, plus `SaveChangesAsync`. No repositories and no Unit-of-Work wrapper (D-088).
- PostgreSQL-specific queries run in Infrastructure query services on the same context or its connection (ONION_CQRS_MODULES §5.3).
- A second DbContext would need a concrete justification and an owner decision (D-081, D-089).
- **D-098 (2026-10-25)** keeps this one application DbContext for the current implementation. How many DbContexts a future local analysis component needs is not decided (D-100, OQ-55).

## 4. Schema organization and naming **[R] R-33**

- **One schema** (`public`) for all application tables. The logical areas are visible in table names and in the configuration folders, not in schemas. Revisit only if the number of tables makes the database hard to navigate. **D-098** keeps this baseline: the database is not shared, so no `religiontexts` or `aibridge` schemas are introduced.
- **M12.1 (D-127, 2026-12-24):** the analysis tables are organized in three functional schemas, `processing`, `embeddings` and `semantics`, because they separate ownership (inputs and provenance, vectors and retrieval, contexts, NLI and relations). `public` is unchanged. The constants live in `Persistence/Configurations/Analysis/AnalysisSchemas.cs`; the design is [UNIFIED_DATABASE_SCHEMA](UNIFIED_DATABASE_SCHEMA.md). *Implemented in source; not applied to a live database.*
- **snake_case** names for tables, columns, constraints and indexes. Use the `EFCore.NamingConventions` package or explicit names in configurations; the package is a dependency to confirm in M06 (SEC-10).
- **Foreign keys are used normally**, in whatever direction the domain relationship has (D-089). Cross-area foreign keys use `ON DELETE RESTRICT`; nothing cascades into authentic content or provenance.
- **No views to simulate boundaries** (D-089). A view is created only when it simplifies a specific query.

## 5. Keys, concurrency and audit columns

- **Database keys [O] OQ-48.** Recommended: UUIDv7 (`Guid.CreateVersion7()`) for aggregate roots; `bigint` identity for high-volume rows (divisions, segments, locators), which are addressed by `(revision_id, seq)` or `(revision_id, segment_key)`. Public identifiers are the stable keys of DOMAIN_MODEL §6.11, never database keys (LIB-07).
  - *Navigation note (2026-11-06):* the owner approved the M04A blueprint, which applies this recommended default, as the implementation baseline ([blueprint §4](M04_IMPLEMENTATION_BLUEPRINT.md#4-key-technical-choices)), and the domain types use it since blueprint step 3 (2026-10-25). That approval is not a decision record: OQ-48 has no D-ID and is listed in [DECISIONS §4](../DECISIONS.md#4-choices-without-a-decision-record), the one list of choices without a decision record.
- **Optimistic concurrency** with PostgreSQL's `xmin` on aggregate roots. Authentic content is immutable after validation and needs none.
- **Audit:** `created_at` / `updated_at` as `timestamptz` (UTC) on curated records; actor and decision reference on owner decisions and reviews.

## 6. Migrations

### 6.1 Workflow

1. Change the domain model and its configuration.
2. `dotnet ef migrations add <Name> --project ReligionTexts.Infrastructure --startup-project ReligionTexts.Api`. Migrations live in `Infrastructure/Persistence/Migrations`.
3. **Review** the generated code and the SQL (`dotnet ef migrations script`): no unintended drops or renames; types, constraints and indexes as intended; PostgreSQL-specific parts present.
4. Verify on an **empty database** and on the **previous migration** (DATA-08), and on a restored copy of real data once M08 data exists.
5. Commit the migration, its snapshot and a short review note together.

### 6.2 What migrations contain

| Included | Examples |
|---|---|
| Tables, columns, constraints, indexes | §7, §9 |
| Extensions | `pg_trgm`, `btree_gist` through `HasPostgresExtension`, added when first used. `vector` is not required in the application database (D-099); it is needed only if local analysis storage uses pgvector (OQ-55) |
| PostgreSQL-specific SQL | Check constraints EF cannot express; GiST indexes on generated ranges; text search configurations (M10); pgvector indexes only where vectors are stored (local analysis, OQ-55) |

| Excluded (D-082) | Where it goes |
|---|---|
| Religious texts, transcriptions, translations, apparatus, alignments | Import workflow |
| Rights evaluations, owner decisions, source records | Curated data files imported like a source (IMP-09) |
| Editorial texts | Reviewed curated data (D-051) |
| Search data, embeddings, derived attestations | Derivation steps and jobs |

### 6.3 Applying migrations [A] D-092 / mechanism [R] R-36

- **The Api has a `migrate` command-line verb** that applies pending migrations with `Database.MigrateAsync()` and exits. It runs as a one-off process from the **same backend image** (DOCKER_DEPLOYMENT §6), or from the developer's machine. No separate project or image.
- **Normal API startup never migrates.** If migrations are pending, readiness fails with a clear message (INF-10).
- **Production or shared deployments:** a reviewed idempotent script (`dotnet ef migrations script --idempotent`) or the same `migrate` verb, after a backup.
- **Rollback:** forward fixes; the pre-migration backup is the safety net (DATA-09).
- **Database roles [O] OQ-50:** recommended an owner role (DDL) used only by `migrate`, and an application role (DML) used by the API.

## 7. Logical tables

One schema; "→" marks a foreign key; owned collections are separate tables.

### 7.1 Sources (provenance and rights)

| Table | Key columns | First needed |
|---|---|---|
| `source_repository`, `source_access_rule`, `maintainer_request` | repository: id, key, name, url; rule: kind, detail, status (*open*, *satisfied*), evidence; request: text, url, uses concerned | M07 |
| `dataset` | id, key, repository_id →, title, layers, licence_statement_verbatim | M07 |
| `dataset_version`, `source_file` | version: dataset_id →, anchor_kind, anchor_value, retrieved_at; file: storage_key, sha256, size, media_type, original_name, source_url | M08 |
| `rights_evaluation`, `usage_decision`, `licence_condition` | evaluation: dataset_id →, classification, licence_id, terms_verbatim, evaluated_on, review_on, supersedes_id →, status; decision: **nine rows per evaluation** (D-084, D-094); condition: kind, detail | M07 |
| `usage_authorization` | dataset_id →, use, status, basis, decision_ref, decided_on, evaluation_id → | M07 |
| `usage_verdict` *(derived, recomputed synchronously)* | (dataset_id →, use, profile) PK, verdict, conditions, evaluation_id →, computed_at | M07 |
| `source_exclusion` | pattern, reason, decision_ref | M07 |
| `bibliographic_reference` | key, authors, title, container, year, pages, doi, url, verification_level | M07 |

### 7.2 Library

| Table | Key columns | First needed |
|---|---|---|
| `tradition`, `tradition_name`, `community` | key; localized names; community: tradition_id →, parent_id → | M07 |
| `collection`, `collection_member` | key, parent_id →; member: work_id → or child_collection_id →, ordinal, label | M07 |
| `canon`, `canon_entry` | community_id →; entry: work_id →, status, ordinal, citation | When canonical status is shown |
| `work`, `work_title`, `work_language_claim`, `work_tradition_association`, `attribution` | work: key, canonical_scheme_id →, work_form, identity_basis_note | M07 (attribution when needed) |
| `person`, `person_name` | key, kind, life-date columns | With contributors (M07–M08) |
| `witness`, `witness_identifier`, `witness_holding`, `scribal_hand`, `witness_archive_link` | witness: key, kind, contents_verbatim; identifier (witness_id, scheme, value) unique | M08 |
| `textual_tradition`, `tradition_membership` | work_id →; membership: witness_id →, citation | When a second tradition is recorded (Thomas) |
| `dating_hypothesis`, `dating_citation` | subject columns `work_id`, `collection_id`, `witness_id`, `scribal_hand_id` with a check that exactly one is set; event type, date columns, claim type, basis, status, verification level | M07–M08 |
| `reference_scheme`, `scheme_level`, `versification_mapping`, `mapping_entry` | scheme: key, locus_syntax; mappings when schemes differ | M07 (mappings when needed) |
| `editorial_text`, `editorial_citation` | subject columns, language, text, review_status, ai_assisted | With tradition pages |

### 7.3 Corpus

| Table | Key columns | First needed |
|---|---|---|
| `publication` + `publication_contributor`, `publication_date_claim`, `publication_relation`, `publication_identifier` | key, kind, title_as_published, language, publisher, edition_statement, basis columns, status | M07 |
| `translation` | key, target_language, derived_from_id → | When a second edition of one translation is imported |
| `text_version` | key (unique), work_id →, publication_id →, kind, language_tag, witness_id → (required for transcriptions: check), textual_tradition_id →, completeness, curated_default, current_revision_id →, status | M07 |
| `text_version_revision` | text_version_id →, import_run_id →, content_schema_version, segmentation_method, segmentation_version, default_layer, **character_count, character_count_layer, counting_method** (D-096), status, content_digest, published_at, superseded_by_id → | M07 |
| `revision_source` | (revision_id →, dataset_version_id →) PK | M08 |
| `revision_coverage` | revision_id →, scheme_id →, start_key, end_key, kind (*transcribed*, *no data*) | M08 (transcriptions) |
| `division` | id (bigint), revision_id →, parent_id →, level, label, ordinal, path, first_seq, last_seq | M07 |
| `segment` | id (bigint), revision_id →, division_id →, seq, segment_key, **`text` (text, not null)**, **`markup` (jsonb, null)**, is_empty_container | M07 (`markup` from M08) |
| `segment_locator` | segment_id →, scheme_id → (null for purely source labels), source_label, locator_verbatim, locus_path, locus_sort_key | M07 |
| `key_crosswalk` | revision_id →, previous_revision_id →, old_key, new_key | When a re-import first changes keys |
| `alignment`, `alignment_link`, `alignment_link_range` | alignment: side_a_revision_id →, side_b_revision_id →, origin, granularity, method, method_version, review_status; link: kind, certainty, note, locators_verbatim, citation; range: side, start_seq, end_seq | M08 (MN 10 ↔ MA 98) |

### 7.4 Textual History

| Table | Key columns | First needed |
|---|---|---|
| `witness_coverage`, `coverage_range` | witness_id →, work_id →, original_extent, basis; range: scheme_id →, start_key, end_key, kind (*extant*, *original*) | M08 |
| `attestation` | witness_id →, work_id →, scheme_id →, start_key, end_key, generated `key_range`, variation_unit_id →, resolved_status, **review_state** (D-095), conflict, resolution_note | M08 |
| `attestation_evidence` | attestation_id →, observed_status, basis, **finding_kind** (*observation*, *inferred*), revision_id →, segment_keys, layer, dataset_version_id →, source_locator, citation columns, rule, rule_version, review_state, reviewed_by, reviewed_at | M08 |
| `apparatus_source`, `siglum`, `apparatus_coverage` | source: publication_id → or dataset_id →, selective; siglum: siglum_text, kind, witness_id →, publication_id → | When the first apparatus is imported |
| `variation_unit`, `reading`, `reading_support` | unit: work_id →, anchor locus, lemma_verbatim, source_id →, derivation; reading: text_verbatim or described_with_citation; support: siglum_id → or witness_id →, layer | With the apparatus |
| `textual_relation`, `relation_endpoint`, `relation_evidence` | relation: kind, alignment_id →, status; endpoint: two rows (work_id → plus optional range); evidence: kind, asserted_type, citation columns, dataset_version_id → | M08 (MN 10 ↔ MA 98) |
| `scholarly_hypothesis`, `hypothesis_citation` | subject columns, kind, summary, language, review_status, status_label | When first displayed |

### 7.5 Ingestion and background work

| Table | Key columns | First needed |
|---|---|---|
| `import_run` | dataset_version_id →, adapter_id, adapter_version, configuration (`jsonb`), status, checkpoint, started_at, finished_at | M08 |
| `validation_finding` | import_run_id →, severity, code, location, message, detail (`jsonb`) | M08 |
| `job` | type, payload (`jsonb`), status, lease_until, attempts, progress, idempotency_key, last_error | M08 (R-37) |

Search (M10) and Analysis (M11–M12) tables are designed in those milestones. In this database, Analysis tables hold the **published, prepared results** (D-099). Embeddings, intermediate results, job state and model metadata of local AI processing may live in its own storage (D-100, OQ-55). Neither that storage nor any vector storage is created at the current stage.

### 7.6 Analysis (M12.1, D-127) — implemented in source, not applied

| Schema | Tables | First needed |
|---|---|---|
| `processing` | `input_revision`, `input_authorization`, `analysis_unit`, `analysis_run`, `analysis_import` | M12.1 |
| `embeddings` | `encoding_config`, `segment_embedding`, `context_embedding`, `retrieval_method`, `similarity_candidate`, `similarity_candidate_source`, `segment_neighbor`, `span_neighborhood` | M12.1 |
| `semantics` | `context_method`, `context_span`, `context_span_member`, `unit_context`, `classifier_config`, `pair_judgment`, `relation_method`, `context_candidate`, `passage_relation`, `relation_source` | M12.1 |

Every analysis row refers to a canonical segment through `processing.analysis_unit`, whose composite foreign key to `segment (id, revision_id)` uses the existing alternate key `ak_segment_id_revision_id` (now named explicitly in `SegmentConfiguration` so the model keeps that name). Vectors are `real[]` with a CHECK on length, NULL and non-finite elements and a composite foreign key (`encoding_config_id`, `dimension`, `unit_kind`) to the configuration; no pgvector. Columns, keys and the M11 mapping: [UNIFIED_DATABASE_SCHEMA](UNIFIED_DATABASE_SCHEMA.md). This supersedes the paragraph above for analysis storage (D-127 supersedes D-122).

## 8. PostgreSQL features and where they are used

| Feature | Use | Limit |
|---|---|---|
| `text` | Segment text, titles, verbatim terms and every other authentic string (D-091) | No length limits that could truncate source text |
| `jsonb` | **Only** for: segment `markup` of structured sources (TEXT_STORAGE_STRATEGY §3); import configuration and validation detail; job payloads | Not for catalogue data, rights, attestations or anything filtered or joined on |
| Foreign keys, check constraints, partial unique indexes | Exactly-one subject; transcription ⇒ witness; at most one published revision per text version (`UNIQUE (text_version_id) WHERE status = 'published'`) | — |
| Range types + GiST (`btree_gist`) | Which attestations, coverage ranges or alignment links overlap a passage | From M08 |
| FTS (`tsvector`, GIN) and `pg_trgm` | Lexical search (M10) | §11 |
| pgvector | Embeddings (M11), **only if local analysis storage uses it** (D-100, OQ-55). Not in the initial public database (D-099) | Index type and dimensions chosen in M11 |
| ICU collations | Sorting titles per UI language | Keys compare ordinally |

## 9. Recommended indexes

| Table | Index | Serves |
|---|---|---|
| `text_version` | unique `(key)`; `(work_id, language_tag)` **non-unique** (LIB-21) | Version lookup, availability |
| `segment` | unique `(revision_id, seq)`; unique `(revision_id, segment_key)`; `(division_id, seq)` | Reader paging, deep links |
| `division` | `(revision_id, parent_id, ordinal)` | Navigation |
| `segment_locator` | `(scheme_id, locus_sort_key) INCLUDE (segment_id)`; `(segment_id)` | Reference resolution; computed alignment |
| `attestation` | GiST `(work_id, scheme_id, key_range)`; `(witness_id)` | Witnesses for a passage; timelines |
| `alignment_link_range` | `(link_id)`; `(side, start_seq, end_seq)` | Parallel sections of a passage |
| `dating_hypothesis` | partial `(work_id)`, `(witness_id)`, `(collection_id)` | Timelines, works list |
| `usage_verdict` | PK; partial `WHERE verdict = 'allowed'` | Rights-aware selection |
| All foreign keys | B-tree on the referencing column | PostgreSQL does not index foreign keys automatically |
| `segment.markup` | **No GIN by default** | Markup is interpreted in code, not searched in SQL |

## 10. Original text preservation in the database

- **Encoding:** UTF-8 database and clients. Text is stored exactly as extracted: no NFC/NFD, no whitespace changes beyond the adapter's documented extraction rules (IMP-08). PostgreSQL cannot store U+0000; such input is rejected with a validation finding.
- **Which column is authoritative:** for a single-layer segment, `segment.text`. For a segment with `markup`, the markup; its `text` is the deterministic rendering of the revision's default reading layer and is regenerated, never edited (TEXT_STORAGE_STRATEGY §3, R-34).
- **Content digest:** each revision stores a SHA-256 over its segments' authoritative content. Re-computation verifies INT-08; source files are re-hashed against `source_file.sha256`.
- **Locus sort keys:** each reference scheme maps a locus path to a `bigint` with gaps for insertions; the verbatim locator is always kept next to it. Verse and saying schemes come first; Pali and Taishō schemes when those texts are imported.
- **Private-use characters** (CBETA-declared characters) are stored as the source encodes them; their declarations are kept with the revision.

## 11. Language-specific tokenization and normalization

PostgreSQL's default tokenization is not sufficient for the Phase 1 originals (D-081). Normalization is computed in .NET by versioned profiles and stored only in Search data (M10, OQ-20, OQ-26).

| Language | Built-in FTS | Planned approach (to verify in M10) |
|---|---|---|
| English (`en`) | `english` | Built-in |
| Russian (`ru`) | `russian` | Built-in |
| Ukrainian (`uk`) | Not built in | `simple` on normalized text; a Hunspell dictionary would add files to the database image (needs a decision) |
| Koine Greek (`grc`) | None | `simple` on derived forms (case, accents and breathings folded, final sigma); lemmas only from licensed morphology |
| Coptic (`cop`) | None | `simple` on derived forms without supralinear strokes; licensed lemmas where available |
| Pali, Sanskrit, Gāndhārī | None | `simple` with optional diacritic folding; script-specific handling for Devanagari and Kharoṣṭhī |
| Classical Chinese (`lzh`) | None; no word separators | `pg_trgm` on punctuation-stripped text, or derived character bigrams; an extra extension needs a decision |

## 12. Data access patterns and packages

| Purpose | Mechanism |
|---|---|
| Commands | EF Core with change tracking through `IAppDbContext`; one `SaveChangesAsync` per command |
| Ordinary queries | LINQ projections with `AsNoTracking` |
| PostgreSQL-specific reads | Infrastructure query services using SQL (`Database.SqlQuery<T>`) or Dapper (D-088) |
| Revision content | **EF Core batched inserts** in batches per checkpoint. Npgsql `COPY` only if INF-16 measurements show a need (D-093) |
| Vector queries (M11) | In local AI processing (D-100): SQL with pgvector operators, or the pgvector EF Core plugin, if its storage uses pgvector (OQ-55). The public database serves published results without vector queries (D-099) |

**Packages (pinned at M06, reviewed under SEC-10):** `Npgsql.EntityFrameworkCore.PostgreSQL` (Infrastructure); `Microsoft.EntityFrameworkCore` (Application, allowed by the owner: OQ-53); `Microsoft.EntityFrameworkCore.Design` (Api, tooling); `Dapper` only where used; `EFCore.NamingConventions` optional; `Pgvector.EntityFrameworkCore` from M11, only if local analysis storage uses pgvector (OQ-55).
