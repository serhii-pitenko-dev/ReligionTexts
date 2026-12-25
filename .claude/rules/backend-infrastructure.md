---
paths:
  - "backend/ReligiousTexts.Infrastructure/**"
---
# Infrastructure

- References Application (and through it Domain) only (D-087). PostgreSQL-specific code and SQL live here; EF Core Code First with Npgsql, SQL or Dapper only for complex reads (D-079, D-081).
- **One database, one `AppDbContext`** (D-089), dedicated to this application (D-098). Schemas: `public` for catalogue and texts; `processing`, `embeddings`, `semantics` for analysis (D-127). No schema or context per area.
- **Analysis rows (D-127):** they reference canonical segments by foreign key with RESTRICT and hold input hashes, never a copy of the text. Vectors are `real[]` with the dimension of their configuration enforced; no pgvector in the application database.
- The separate M11 analysis store and its read-only reader (D-123) stay until the owner approves the cutover (D-127). Do not change that store.
- Analysis results are not published anywhere: OQ-56 is open.
- Import adapters keep the source text exactly as it is; a derived form is a separate value.
- Configuration of tables and migrations: also read `.claude/rules/migrations.md`. Import adapters: also `.claude/rules/rights-import.md`.
- No new infrastructure (cache, broker, search engine, vector or graph database, orchestration framework) without an owner decision (D-035, D-083).
