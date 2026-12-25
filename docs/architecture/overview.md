# Architecture overview

How the system is built today and where it is heading. Reasons and rejected alternatives are in the [ADRs](../adr/README.md); terms are in the [glossary](glossary.md). A sentence marked **planned** describes something that is not built.

## 1. The system in short

Religious Texts is a digital library for comparing religious texts. It keeps source texts unchanged, records where each one comes from and what may be done with it, and shows results of analysis separately from the sources.

```mermaid
flowchart LR
    B[Browser: Blazor WebAssembly] -->|HTTP, loopback only| A[Api container]
    A --> P[(PostgreSQL container)]
    C[One-off commands: migrate, acquire, import, ...] --> P
    C --> F[Source files on disk]
    M[(Separate M11 analysis database)] -.->|only if configured| A
```

- One backend image serves the API and the UI. The same image runs the commands.
- The public API only reads. Everything that writes is a local command.
- Analysis models run outside the application, on the owner's computer. The site needs no AI runtime.

## 2. Projects and layers ([ADR 0001](../adr/0001-modular-monolith-five-projects.md))

| Project | Holds | May reference |
|---|---|---|
| `Domain` | entities, value objects, invariants, rights policy | nothing |
| `Application` | commands, queries, handlers, the Mediator, contracts, interfaces to infrastructure | Domain |
| `Infrastructure` | EF Core, migrations, PostgreSQL queries, source adapters, file store | Application, Domain |
| `Api` | endpoints, commands, configuration, health, the optional import worker, curated records (`Curation/`) | Application, Infrastructure, Web (static files only) |
| `Web` | pages, components, UI texts, preferences | nothing; compiles `Application/Contracts` as linked files |

`engineering/check-references.ps1` checks the references. Tests: one unit test project, one integration test project with PostgreSQL in a container.

## 3. Business areas

Areas are folders with the same name in the layers that need them.

| Area | Responsibility | Uses |
|---|---|---|
| Sources | datasets, versions, files, rights, bibliography | |
| Library | traditions, collections, works, reference schemes, datings, editorial texts | Sources |
| Corpus | publications, text versions, revisions, divisions, segments, locators, character counts | Library, Sources |
| TextualHistory | witnesses, holdings, attestations | Corpus, Library, Sources |
| Ingestion | import runs and jobs | Sources, Library, Corpus, TextualHistory |
| Search | lexical search data and queries | Corpus, Library, Sources; never analysis |
| Processing, Embeddings, Semantics | inputs and runs, vectors and candidates, contexts and relations | Corpus, Library, Sources |
| SimilarPassages | reads the prepared analysis results for the reader | the analysis schemas or the separate store |

Domain types have no cycles between areas; review keeps this. Reads may join tables of several areas. Writes go through the entity that owns the data.

## 4. A request ([ADR 0002](../adr/0002-cqrs-own-mediator.md))

1. An endpoint or a command sends one command or query through the Mediator.
2. The Mediator finds the one handler in the current scope. The application does not start if a request has no handler or more than one.
3. The handler uses `IAppDbContext`. A command loads what it changes, calls domain methods and saves once. A query projects to contract records without tracking.
4. PostgreSQL-specific SQL sits in Infrastructure behind an interface for that task: `IFullTextSearch`, `ISimilarPassageResults`, `IImportJobLeases`, `IExclusiveLock`.
5. Errors become Problem Details in the Api. Known errors have their own exception types; an unexpected one is logged by type and SQLSTATE only.

There are no pipelines, notifications or in-process events.

## 5. Database ([ADR 0004](../adr/0004-one-postgresql-database.md))

| Schema | Owns |
|---|---|
| `public` | catalogue, texts, rights, imports, search data |
| `processing` | which revisions and segments are admitted to analysis, under which permission; the runs that produced each result |
| `embeddings` | model configurations, vectors, retrieval candidates and neighbours |
| `semantics` | contexts, pair judgments, relations between passages |

- One `AppDbContext`, snake_case names, Fluent API, migrations in `Infrastructure/Persistence/Migrations`.
- UUIDv7 for main objects, `bigint` for mass rows. Public addresses use stable keys such as `John.8.12`, never a database id.
- `text` for ordinary text without a length limit, `jsonb` for structured source content, `real[]` for vectors.
- Every foreign key from analysis is `ON DELETE RESTRICT`. Every result names its run.
- Analysis stores no text, only the SHA-256 of its input.
- The API never migrates. `/health/ready` fails while a migration is pending.

**State of the analysis schemas:** built in the source, not applied to the main site or the stand. The M11 results are still in their own database until feature 0003 is released.

## 6. Texts ([ADR 0005](../adr/0005-source-text-preserved.md))

```
Work ─< Text version ─< Revision ─< Division ─< Segment ─< Locator
             │              └── import run, source files, content digest
             └── Publication; Witness for a transcription
```

- A **work** is independent of language and edition. A **text version** is one readable form: edition, translation or transcription.
- A **revision** is one imported state. Life cycle: importing, validated, published, superseded; or discarded before publication.
- Three layers: the source files as acquired, the authentic text in `segment`, and derived data that can be rebuilt.
- Segment text is stored exactly as the source gives it: no trimming and no Unicode normalization. For structured sources `markup` keeps words, notes, gaps and corrections, and `text` is its plain reading.
- Triggers allow changes to divisions and segments only while the revision is importing. A published revision can only become superseded. `TRUNCATE` is not covered (feature 0008).
- Passages of different versions are matched through shared locators of a reference scheme. This is computed, not stored.
- Attestations use five statuses that keep absence, damage and missing coverage apart. An inferred finding is provisional until reviewed.

## 7. Import

1. `acquire` downloads a source package within the rules of its curated record and stores the files with SHA-256.
2. `import` runs an adapter for the format and writes a new revision in batches.
3. Validation, then one short transaction publishes. A change to an already published text is held for the owner's decision.
4. Import jobs run one at a time under a lease. A stopped worker loses its lease and another one continues.
5. Search data and character counts are built from the published revision by their own commands.

Curated records (sources, rights, catalogue, datings, editorial texts) are JSON files in Git, loaded by commands.

## 8. Rights

- Nine uses are decided separately per dataset: local storage, private reading, public display, redistribution, lexical indexing, embeddings, LLM inference, model training, commercial use.
- A use is allowed only if the terms permit it **and** the owner authorized it. Unknown means denied. Reading also requires local storage.
- The verdicts are stored and recomputed in the same transaction as any change to an evaluation or authorization. Queries join them, so denied texts never appear.
- Licence terms, requests of a maintainer, technical access rules and decisions of the owner are different facts. Source exclusions, maintainer requests and a commercial profile have no records in the code yet; no dataset with such facts is imported.
- The site is bound to the loopback interface: reading there is private reading, not public display.

## 9. Search ([ADR 0006](../adr/0006-search-inside-postgresql.md))

- By reference: normalized names of works and the syntax of the reference scheme.
- By exact text or phrase: compared with the stored or folded text, without wildcards.
- By words: PostgreSQL Full-Text Search, with stemming for English and Russian, whole words for other languages.
- Only versions whose dataset allows lexical indexing are searched.

## 10. Analysis and AI ([ADR 0008](../adr/0008-local-ai-processing.md))

- M11 computed similar passages for the four Gospels of the Russian Synodal text with three embedding models and language inference classifiers. The site shows them as suggestions of a model, apart from relations attested by sources.
- Scores are comparable only within one model configuration.
- **Planned:** the local executor (feature 0004), speaker determination (0005), context analysis with two models (0006), the research mode (0007). A failure is retried or stopped by its kind (D-144).

## 11. Frontend ([ADR 0003](../adr/0003-blazor-webassembly-mudblazor.md))

- Blazor WebAssembly, MudBlazor, UI in English, Ukrainian and Russian. Changing the language reloads the page.
- `ReaderApi` is the only client of the API. Shared state is small: preferences, the list of traditions, research data of the open passage.
- Three kinds of text stay apart: UI strings (`.resx`), localized catalogue data (database), religious texts (never translated by the UI).

## 12. Deployment ([ADR 0007](../adr/0007-docker-compose-and-deployment.md))

- Compose project `religiontexts`: `postgres` without a published port, `api` on `127.0.0.1:8080`, and one-off services `migrate` and `cli`.
- Data in the volume `pgdata`; source files in `data/source-files`, outside Git. Backup and restore: `scripts/backup/`.
- One database role for everything. Separate roles are open (OQ-50).
- What runs now is in [releases.md](../releases.md).
- **Planned:** a small public server in Europe with prepared results only.
