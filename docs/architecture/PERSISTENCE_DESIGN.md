# Persistence Design — EF Core Code First on PostgreSQL (M03, Prompt 03A)

**Status:** design proposal for owner review · **Date:** 2026-10-23
Related: [DOMAIN_MODEL](DOMAIN_MODEL.md) · [TEXT_STORAGE_STRATEGY](TEXT_STORAGE_STRATEGY.md) · [ONION_CQRS_MODULES](ONION_CQRS_MODULES.md) · [DOCKER_DEPLOYMENT](DOCKER_DEPLOYMENT.md) · [TECHNICAL_CONSTRAINTS §7](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx). Table and column lists here are **logical** designs for review. The real schema is created by reviewed EF Core migrations in M07.

## 1. Approved constraints

| Constraint | Decision |
|---|---|
| PostgreSQL is the primary database; pgvector; FTS and `pg_trgm` | [A] D-003, D-004, D-005 |
| **EF Core Code First with the official Npgsql provider.** The domain model is defined in C# independently of EF Core. DbContext and configurations live in Infrastructure. Fluent API and `IEntityTypeConfiguration<T>`; no persistence attributes in domain entities. EF Core Migrations are the primary schema-evolution mechanism, versioned in Git and reviewed before they are applied. PostgreSQL-specific SQL is allowed in migrations. **No Database First** and no entities generated from a schema | [A] D-081 |
| PostgreSQL features: relational tables, `text`, limited `jsonb`, foreign keys and integrity constraints, B-tree and GIN indexes, FTS, `pg_trgm`, pgvector. No RavenDB, Elasticsearch, MongoDB or separate vector database without a demonstrated requirement. Default FTS tokenization is not assumed sufficient for ancient languages | [A] D-081, D-035 |
| Schema migrations are separate from religious-text ingestion. Corpora are never embedded in migrations | [A] D-082 |
| Controlled migrations. Production prefers reviewed deployment-time migrations over unconditional schema changes at API startup | [A] D-083 |
| Optimized read models, direct SQL or Dapper are allowed for reads | [A] D-079 |

## 2. Code First principles

- **Domain types are plain C#.** No `[Key]`, `[Table]`, `[Column]` or EF types in Domain projects. Entities have private setters and a private parameterless constructor for EF materialization.
- **Strongly typed IDs** (`readonly record struct WorkId(Guid Value)`) are mapped with value converters configured in Infrastructure.
- **Value objects** are mapped as EF Core complex types or owned types (single-valued) and as owned collections in their own tables (multi-valued: titles, citations, contributors). `HistoricalDate` maps to explicit columns (`earliest_year`, `latest_year`, `date_kind`, `precision`, `circa`, `source_expression`), never to `date` or `timestamp` (DATA-12).
- **Enums are stored as text** (`HasConversion<string>()`) with a check constraint listing the allowed values. Text values survive reordering of C# enums and are readable in SQL and backups. Lookup tables are not needed for closed vocabularies.
- **Ranges** (locus ranges, sequence ranges) are two `bigint` or `integer` columns in the domain mapping, plus a **stored generated** `int8range`/`int4range` column for GiST indexing (`HasComputedColumnSql(…, stored: true)`). The Domain never sees Npgsql range types.
- **Navigation properties only inside an aggregate or a module.** Across modules there are ID properties and database foreign keys (§4).
- **Bulk content rows** (segments, locators, projections, attestation evidence derived in bulk, embeddings) are mapped in the model so that migrations create and evolve them. They are **written with Npgsql binary `COPY`** and **read with SQL/Dapper**, not through change tracking (TEXT_STORAGE_STRATEGY §2).

## 3. DbContext strategy **[R] R-21**

**Recommendation: one application DbContext, one PostgreSQL schema per module, configurations contributed by each module, one migrations assembly.**

| Option | Benefits | Costs | Verdict |
|---|---|---|---|
| **Single DbContext, schema per module** | One migration history in one order; cross-module foreign keys expressible in the model; one connection and one transaction when a publication step must be atomic; simplest tooling | Every module's entity types share one model, so discipline is needed not to query other modules' tables | **Recommended** |
| One DbContext per module, same database | Stronger isolation in code; per-module migration histories | Cross-module foreign keys only through raw SQL; migrations of several contexts must be ordered by hand; atomic multi-module steps need a shared connection and transaction | Not justified for Phase 1 |
| Database or server per module | Independent scaling | Distributed transactions, no foreign keys, more infrastructure | Excluded (D-077) |

**How module isolation is kept with one DbContext:**
- `ReligionTexts.Platform.Infrastructure` defines `ReligionTextsDbContext`. It does **not** reference any module. In `OnModelCreating` it applies every registered `IModelContributor`.
- Each module's Infrastructure project registers one contributor that applies its own `IEntityTypeConfiguration<T>` classes and sets its schema.
- Module code reaches the DbContext only through its own repositories and read stores. Those classes use only the module's own entity types. The dependency check script (ONION_CQRS_MODULES §11) flags any `Set<T>()` of another module's type.
- **Reconsider** per-module contexts only if a module must be deployed or versioned independently, or if model build time becomes a measured problem.

## 4. Schemas, naming and cross-module keys

| Schema | Module | Notes |
|---|---|---|
| `sources` | Sources | Rights data must be queryable (LIB-13) |
| `library` | Library | — |
| `corpus` | Corpus | Largest tables |
| `history` | Textual History | — |
| `ingestion` | Ingestion | — |
| `search` | Search (M10) | Derived only |
| `analysis` | Analysis (M11+) | Derived and AI results |
| `platform` | Jobs, migration history | `__ef_migrations_history` lives here |

- **Naming:** snake_case for tables, columns, constraints and indexes. **[R]** Use the `EFCore.NamingConventions` package, or explicit names in the configurations. The package is a new dependency for owner review in M04/M06 (SEC-10).
- **Foreign keys across schemas** point only from downstream to upstream aggregate-root keys (ONION_CQRS_MODULES §4.1). Example: `corpus.text_version.work_id → library.work(id)`; `history.attestation_evidence.revision_id → corpus.text_version_revision(id)`. A link that would point upstream→downstream is stored in the downstream module instead: the import-run-to-revision link lives in `ingestion.import_run_revision`, not in `corpus`.
- **Published views** (`corpus.v_published_segment`, `corpus.v_text_version_summary`, `corpus.v_version_usage`, `sources.v_effective_usage`, `library.v_work_summary`, `library.v_witness_summary`) are the only cross-module read surface. A view lives in the schema of the module that may read everything it joins: `corpus.v_version_usage` joins Corpus revisions to Sources verdicts, so it belongs to Corpus, not to Sources (ONION_CQRS_MODULES §4.2). They are created and changed in migrations with `migrationBuilder.Sql`.

## 5. Keys, concurrency and audit columns

- **Database keys [O] OQ-48.** Recommended: UUIDv7 (`Guid.CreateVersion7()`) for aggregate roots and their entities, so IDs exist before insert and sort by creation time; `bigint` identity for high-volume rows inside a revision (divisions, segments, locators, projections), which are referenced mostly by `(revision_id, seq)` or `(revision_id, segment_key)`. Public identifiers are the stable keys of DOMAIN_MODEL §6.11, never database keys (LIB-07).
- **Optimistic concurrency:** PostgreSQL's `xmin` system column as the concurrency token on aggregate roots (Npgsql supports it). Bulk content is immutable, so it needs none.
- **Audit:** `created_at` and `updated_at` as `timestamptz` (UTC) on curated records; actor and decision reference on owner decisions, reviews and authorizations. Historical dates never use these types.

## 6. Migration strategy

### 6.1 Workflow

1. Change the domain model and the EF configuration.
2. `dotnet ef migrations add <Name>` in `ReligionTexts.Migrations`, with a descriptive name (for example `AddAttestationEvidenceReviewState`).
3. **Review** the generated C# and the SQL from `dotnet ef migrations script`: no unintended drops or renames, correct types, constraints and indexes, PostgreSQL-specific parts present.
4. Verify on an **empty database** and on a database at the **previous migration** (DATA-08), including a restored copy of real data once M08 data exists.
5. Commit the migration, its model snapshot and the review note together.

### 6.2 What migrations contain

| Included | Examples |
|---|---|
| Tables, columns, constraints, indexes | Everything in §7 and §9 |
| Extensions | `vector`, `pg_trgm`, `btree_gist` via `HasPostgresExtension` |
| PostgreSQL-specific SQL | Published views; check constraints that EF cannot express; partial and expression indexes where Fluent API is not enough; GiST indexes on generated ranges; text search configurations (M10); pgvector HNSW indexes (M11) |
| Invariant reference data, only if a table needs it | Usually none, because closed vocabularies are text enums with check constraints |

| Excluded (D-082) | Where it goes instead |
|---|---|
| Religious texts, translations, transcriptions, apparatus, alignments | Import pipeline (Ingestion) |
| Source registry entries, rights evaluations, owner decisions | Curated data files imported like a source (IMP-09), or admin commands |
| Editorial texts, tradition descriptions | Curated, reviewed data import (D-051) |
| Embeddings, search projections, attestation derivations | Jobs |

### 6.3 Applying migrations [A] D-083 / mechanism [R] R-29

- **Local development:** an explicit step: a one-off `migrator` service in Docker Compose that runs an EF Core **migration bundle** before the API starts (DOCKER_DEPLOYMENT §6). `dotnet ef database update` remains available to the developer. The API does not migrate by itself. **[O] OQ-50** asks whether a Development-only opt-in flag is wanted as well.
- **Production and any shared deployment:** a reviewed, idempotent SQL script (`dotnet ef migrations script --idempotent`) or the same bundle, run as a deployment step by a role with DDL rights, after a backup.
- **API startup check:** the API compares applied and known migrations. If migrations are pending, readiness fails with a clear message (INF-10) and the API does not modify the schema.
- **Rollback:** forward fixes. Down migrations are generated and reviewed but not relied on for data; the pre-migration backup is the safety net (DATA-09).
- **Database roles [O] OQ-50:** recommended a migration (owner) role with DDL rights and an application role with DML rights only.

## 7. Logical tables per module

Key columns only. "→" marks a foreign key. Owned collections are separate tables.

### 7.1 `sources`

| Table | Key columns |
|---|---|
| `source_repository` | id, key, name, url; `access_rule` (repository_id →, kind, detail, verified_on); `maintainer_request` (repository_id →, text, url, recorded_on) |
| `dataset` | id, key, repository_id →, title, layers, licence_statement_verbatim |
| `dataset_version` | id, dataset_id →, anchor_kind (commit, api_release, last_modified, package_date), anchor_value, retrieved_at |
| `source_file` | id, dataset_version_id →, storage_key, sha256, size_bytes, media_type, original_name, source_url, retrieved_at |
| `rights_evaluation` | id, dataset_id →, dataset_version_id → (nullable), classification, licence_id, terms_verbatim, evaluated_on, evaluator, review_on, supersedes_id →, status |
| `usage_decision` | (evaluation_id →, use) PK, assessment, rationale. **Eight rows per evaluation** (I-14) |
| `licence_condition` | evaluation_id →, kind (attribution, non_commercial, share_alike, no_derivatives, keep_notice, no_substantive_change, sync_obligation, trademark), detail |
| `usage_authorization` | id, dataset_id →, use, status, basis, decision_ref, decided_on, evaluation_id → |
| `source_exclusion` | id, pattern, reason, decision_ref |
| `bibliographic_reference` | id, key, authors, title, container, year, pages, doi, url, verification_level, verified_on |
| `effective_usage` *(projection)* | (dataset_id →, use) PK, verdict, conditions, evaluation_id →, profile, computed_at |

### 7.2 `library`

| Table | Key columns |
|---|---|
| `tradition`, `tradition_name`, `community` | id, key; localized names; community: tradition_id →, parent_id → |
| `canon`, `canon_entry` | canon: id, community_id →; entry: canon_id →, work_id →, status, ordinal, citation |
| `collection`, `collection_member` | collection: id, key, parent_id →, kind; member: collection_id →, work_id → or child_collection_id →, ordinal, label |
| `work`, `work_title`, `work_language_claim`, `work_tradition_association`, `attribution`, `attribution_citation` | work: id, key, canonical_scheme_id →, work_form, identity_basis_note |
| `person`, `person_name` | id, key, kind, life-date columns |
| `witness`, `witness_identifier`, `witness_holding`, `scribal_hand`, `witness_archive_link` | witness: id, key, kind, contents_verbatim, provenance; identifier: (witness_id, scheme, value) unique |
| `textual_tradition`, `tradition_membership` | tradition: id, work_id →; membership: tradition_id →, witness_id →, citation |
| `dating_hypothesis`, `dating_citation` | id; subject columns `work_id`, `collection_id`, `witness_id`, `scribal_hand_id` with a check that **exactly one** is set; event_type, date columns, claim_type, basis, status, verification_level |
| `reference_scheme`, `scheme_level`, `versification_mapping`, `mapping_entry` | scheme: id, key, locus_syntax; mapping entries with source and target loci |
| `editorial_text`, `editorial_citation` | id, subject columns, language, text, review_status, ai_assisted |

### 7.3 `corpus`

| Table | Key columns |
|---|---|
| `publication`, `publication_contributor`, `publication_date_claim`, `publication_relation`, `publication_identifier` | publication: id, key, kind, title_as_published, language, publisher, edition_statement, translation_id →, basis columns, status |
| `translation` | id, key, target_language, derived_from_id → |
| `text_version` | id, key (unique), work_id → `library.work`, publication_id →, kind, language_tag, witness_id → `library.witness` (check: required when kind = transcription), textual_tradition_id →, completeness, curated_default, current_revision_id →, status |
| `text_version_revision` | id, text_version_id →, content_schema_version, segmentation_method, segmentation_version, status, content_digest, published_at, superseded_by_id → |
| `revision_source` | (revision_id →, dataset_version_id → `sources.dataset_version`) PK |
| `revision_coverage` | revision_id →, scheme_id →, start_key, end_key, generated `key_range`, kind (*transcribed*, *no_data*) |
| `revision_stats` | (revision_id →, projection) PK, segment_count, grapheme_count |
| `key_crosswalk` | revision_id →, previous_revision_id →, old_key, new_key |
| `division` | id (bigint), revision_id →, parent_id →, level, label, ordinal, path, first_seq, last_seq |
| `segment` | id (bigint), revision_id →, division_id →, seq, segment_key, content (`jsonb`), is_empty_container |
| `segment_locator` | segment_id →, scheme_id → (nullable for purely source labels), source_label, locator_verbatim, locus_path, locus_sort_key, is_physical |
| `segment_projection` *(derived)* | (segment_id →, layer, projection_version) PK, text |
| `alignment`, `alignment_link`, `alignment_link_range` | alignment: id, side_a_revision_id →, side_b_revision_id →, origin, granularity, method, method_version, review_status; link: id, alignment_id →, kind, certainty, note, locators_verbatim, citation; range: link_id →, side, start_seq, end_seq |

### 7.4 `history`

| Table | Key columns |
|---|---|
| `witness_coverage`, `coverage_range` | coverage: id, witness_id →, work_id →, original_extent (*known*, *unknown*), basis; range: coverage_id →, scheme_id →, start_key, end_key, generated `key_range`, kind (*extant*, *original*) |
| `attestation` | id, witness_id →, work_id →, scheme_id →, start_key, end_key, generated `key_range`, variation_unit_id →, resolved_status, conflict, resolution_note |
| `attestation_evidence` | id, attestation_id →, observed_status, basis, revision_id → `corpus.text_version_revision`, segment_keys, layer, dataset_version_id → `sources.dataset_version`, source_locator, citation columns, rule, rule_version, review_state, reviewed_by, reviewed_at |
| `apparatus_source`, `siglum`, `apparatus_coverage` | source: id, publication_id → or dataset_id →, selective; siglum: source_id →, siglum_text, kind, witness_id →, publication_id → |
| `variation_unit`, `reading`, `reading_support` | unit: id, work_id →, anchor locus, lemma_verbatim, source_id →, derivation; reading: unit_id →, text_verbatim or described_with_citation; support: reading_id →, siglum_id → or witness_id →, layer |
| `textual_relation`, `relation_endpoint`, `relation_evidence` | relation: id, kind, alignment_id → `corpus.alignment`, status; endpoint: two rows, work_id → plus optional locus or passage range; evidence: relation_id →, kind, asserted_type, citation columns, dataset_version_id → |
| `scholarly_hypothesis`, `hypothesis_citation` | id, subject columns, kind, summary, language, review_status, status_label |

### 7.5 `ingestion` and `platform`

| Table | Key columns |
|---|---|
| `ingestion.import_run` | id, dataset_version_id → `sources.dataset_version`, adapter_id, adapter_version, configuration (`jsonb`), status, started_at, finished_at |
| `ingestion.import_run_revision` | (import_run_id →, revision_id → `corpus.text_version_revision`) PK |
| `ingestion.validation_finding` | import_run_id →, severity, code, location, message, detail (`jsonb`) |
| `platform.job`, `platform.job_attempt` | job: id, type, payload (`jsonb`), status, lease_until, attempts, progress, idempotency_key; attempt: error details (DATA-10) |

Search (M10) and Analysis (M11–M12) tables are designed in those milestones: per-projection normalized text and `tsvector` columns with GIN indexes; trigram GIN indexes; embedding tables with a pgvector column per configuration dimension.

## 8. PostgreSQL features and where they are used

| Feature | Use | Limit |
|---|---|---|
| `text` | All authentic strings inside content, titles, verbatim terms | No length limits that could truncate source text |
| `jsonb` | **Only** for: segment inline content (a schema-versioned tree, TEXT_STORAGE_STRATEGY §3); import configuration and validation detail; job payloads | Not for catalogue data, rights, attestations or anything that is filtered or joined on. No "metadata bag" columns |
| Foreign keys, check constraints, partial unique indexes | Integrity and invariants: exactly-one subject; transcription ⇒ witness; at most one published revision per text version (`UNIQUE (text_version_id) WHERE status = 'published'`); eight usage decisions per evaluation (checked at write time by the aggregate, verified by an integration test) | — |
| Range types + GiST (`btree_gist`) | Locus-range overlap: "which attestations, coverage ranges or alignment links touch this verse" | Ranges come from scheme sort keys (§10) |
| FTS (`tsvector`, GIN) | Lexical search on derived projections (M10) | See §11 for languages without built-in support |
| `pg_trgm` (GIN) | Fuzzy and substring search on normalized projections | Quality for Classical Chinese is to be measured (§11) |
| pgvector (HNSW or IVFFlat) | Embeddings (M11) | Index type and dimension limits chosen in M11 (TECHNICAL_CONSTRAINTS §6.3) |
| ICU collations | Display ordering of titles per UI language (`COLLATE "uk-x-icu"`) | Keys and identifiers compare ordinally (`C` collation) |

## 9. Recommended indexes

| Table | Index | Serves |
|---|---|---|
| `corpus.text_version` | unique `(key)`; `(work_id, language_tag)` **non-unique**; partial on `status = 'published'` | Version lookup, availability, selector |
| `corpus.segment` | unique `(revision_id, seq)`; unique `(revision_id, segment_key)`; `(division_id, seq)` | Reader paging, deep links |
| `corpus.division` | `(revision_id, parent_id, ordinal)`; `(revision_id, path)` | Navigation, division picker |
| `corpus.segment_locator` | `(scheme_id, locus_sort_key) INCLUDE (segment_id)`; `(segment_id)` | Reference resolution; computed alignment between versions |
| `corpus.alignment_link_range` | `(link_id)`; GiST on `(side, int4range(start_seq, end_seq))` per alignment | Parallel sections of a selected passage |
| `history.attestation` | GiST `(work_id, scheme_id, key_range)`; `(witness_id)` | Witnesses for a passage; timelines |
| `history.attestation_evidence` | `(attestation_id)`; `(revision_id)` | Evidence display; rederivation after a new revision |
| `history.coverage_range` | GiST `(scheme_id, key_range)` | Outside-coverage checks |
| `history.relation_endpoint` | `(work_id)` | Parallels of a work |
| `library.dating_hypothesis` | `(work_id)`, `(witness_id)`, `(collection_id)` (partial, non-null) | Timelines, works list dates |
| `library.work_title` | `(work_id, language)`; expression index with ICU collation for sorting if measured necessary | Works list |
| `sources.effective_usage` | PK `(dataset_id, use)`; partial `WHERE verdict = 'allowed'` | Rights-aware selection in jobs and queries |
| All foreign keys | B-tree on the referencing column | PostgreSQL does not index foreign keys automatically |
| `segment.content` | **No GIN by default** | Markup is interpreted at import and in projections, not searched in SQL |

## 10. Original text preservation in the database

- **Encoding:** the database is created with `UTF8`. Clients use UTF-8. Authentic strings are stored exactly as extracted: **no NFC/NFD**, no whitespace collapsing beyond the documented extraction rules of the adapter (IMP-08). PostgreSQL `text` and `jsonb` strings preserve code points. They cannot hold U+0000; a source containing it is rejected by validation with a finding.
- **Content digest:** each revision stores a SHA-256 over a canonical serialization of its segments (defined by the content schema version). A verification job recomputes it (INT-08 acceptance 3). Source files are re-hashed against `source_file.sha256` (INT-08 acceptance 2).
- **Sort keys for loci:** each reference scheme defines an ordinalizer that maps a locus path to a `bigint` with gaps for insertions (for example `John.8.12` → book × 10⁹ + chapter × 10⁵ + verse × 10; Taishō lines by volume, page, register a–c and line). Range queries use the keys; the verbatim locator is always kept beside them.
- **Private-use characters** (CBETA-declared characters) are stored as the source encodes them, with the source's character declarations kept as revision metadata for rendering. Any substitution for display is derived.

## 11. Language-specific tokenization and normalization

PostgreSQL's default tokenization is **not** sufficient for the Phase 1 originals (D-081, TECHNICAL_CONSTRAINTS §7.3). Normalization is computed in .NET by versioned **normalization profiles** and stored only in Search projections. Search details are decided in M10 (OQ-20, OQ-26).

| Language | Built-in FTS | Planned approach (to verify in M10) |
|---|---|---|
| English (`en`) | `english` | Built-in configuration |
| Russian (`ru`) | `russian` | Built-in configuration |
| Ukrainian (`uk`) | Not built in | `simple` on normalized text; a Hunspell dictionary is an option that adds files to the database image (infrastructure decision) |
| Koine Greek (`grc`) | None | `simple` on derived forms: case folding, accents and breathings removed, final sigma folded; lemma search only from licensed morphology |
| Coptic (`cop`) | None | `simple` on derived forms without supralinear strokes and combining marks; Coptic SCRIPTORIUM lemmas where licensed |
| Pali (`pli`), Sanskrit (`sa`), Gāndhārī (`pgd`) | None | `simple` with optional diacritic folding for romanized text; script-specific handling for Devanagari or Kharoṣṭhī |
| Classical Chinese (`lzh`) | None; no word separators | `pg_trgm` on punctuation-stripped text, or derived character-bigram tokens in an indexed array. An extra extension (for example `pg_bigm`) would change the database image and needs a decision record |

## 12. Data access patterns in code

| Purpose | Mechanism |
|---|---|
| Commands on aggregates | EF Core with change tracking, one `SaveChangesAsync` per command |
| Reads of catalogue data | EF Core `AsNoTracking` projections to DTOs |
| Reader pages, witnesses, search, timelines | Parameterized SQL through Dapper or `DbConnection` (D-079, SEC-03) |
| Bulk revision content | Npgsql binary `COPY` into `segment`, `segment_locator`, `division`, `segment_projection` |
| Vector queries (M11) | SQL with pgvector operators, or the pgvector EF Core plugin where it helps |

**Packages (to confirm and pin at M06; each is reviewed under SEC-10):** `Npgsql.EntityFrameworkCore.PostgreSQL` (official provider, D-081); `Microsoft.EntityFrameworkCore.Design` (tooling); `Dapper` (allowed by D-079, added only where used); `EFCore.NamingConventions` (optional, §4); `Pgvector.EntityFrameworkCore` (M11).
