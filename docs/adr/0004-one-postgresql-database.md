# ADR 0004: One PostgreSQL database with functional schemas, EF Core Code First

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-003, D-033, D-081, D-089, D-098, D-127; also records OQ-48

## Context
One mature database for relational data, search and relationships keeps the project simple (D-003). M11 stored its analysis in a separate database with copies of the text (D-122). D-127 replaced this, so that texts and their analysis have one source of truth and integrity rests on foreign keys instead of digests between databases.

## Decision
- One PostgreSQL database, `religiontexts`, dedicated to this project, in its own container with a persistent volume.
- EF Core Code First with the Npgsql provider and one `AppDbContext`. The domain model carries no persistence attributes; configuration uses the Fluent API in Infrastructure. EF Core migrations are versioned, reviewed before use and may contain PostgreSQL SQL.
- Foreign keys and joins are used normally. No database or DbContext per module, no views that imitate service boundaries.
- `public` holds catalogue, texts and rights. Functional schemas hold analysis: `processing`, `embeddings`, `semantics`. `verification` is a working name and is created only when a table needs it.
- The original segments of an immutable revision are the single source of truth. Analysis refers to them and holds no copy of the text. A new revision gets its own analysis; the old analysis stays with its revision.
- Deleting a source with dependent data is denied by default. Only a separate, confirmed operation may remove an edition together with its analysis.
- Relationships between texts, passages and concepts are stored in PostgreSQL.
- Vectors are stored as `real[]`, so the database needs no pgvector.
- **Keys (OQ-48, confirmed by the owner on 2026-12-24):** UUIDv7 for aggregate roots, `bigint` identity for high-volume rows such as segments and divisions.

## Rejected alternatives
- **A separate analysis database**: superseded by D-127.
- **Database First, or a database or schema per module**: no reason beyond imitating service boundaries (D-081, D-089).
- **A graph database, RavenDB, Elasticsearch, MongoDB or a separate vector database**: not without a demonstrated requirement (D-033, D-081).

## Consequences
- **The M11 results are not in this database yet.** They remain in their own database until feature 0003 is released. The schemas and the transfer scripts exist in the source; the transfer has not been run on the main site or the stand.
- Until then the reader can use either store: `ConnectionStrings:Analysis` selects the separate one.
- The deletion operation, the citation tables for analysis results and `verification` do not exist.
- Row triggers protect published text, but `TRUNCATE ... CASCADE` bypasses them (feature 0008).
- Database roles stay open (OQ-50), as does the future of pgvector (OQ-60).
