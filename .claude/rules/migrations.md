---
paths:
  - "backend/ReligiousTexts.Infrastructure/Persistence/Migrations/**"
  - "backend/ReligiousTexts.Infrastructure/Persistence/Configurations/**"
  - "scripts/migration/**"
---
# Migrations

- Created with the local `dotnet ef` tool (`dotnet tool restore`), project `ReligiousTexts.Infrastructure`; read the generated code; commit it with the snapshot. A migration is named in the plan.
- Never edit a migration that is in `main`. A correction is a new migration.
- Migrations hold schema only, never religious texts or curated data (D-082). Triggers and constraints that protect published text are part of the schema and may be written as SQL.
- Never drop or weaken a protective trigger, a RESTRICT foreign key or a check without the approved spec saying so.
- Applied explicitly with the `migrate` verb. The API never migrates on startup (D-092).
- Verify on an own PostgreSQL container: from empty and, when tables with data change, from the previous schema with rows. Never on the live site or a stand; that needs the owner.
- Row triggers do not see `TRUNCATE`: it can still delete published text (found 2026-12-24, see `specs/queue.md`). Do not use `TRUNCATE` in code or scripts.
