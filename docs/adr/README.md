# Architecture decision records

New architecture decisions are recorded here, one file per decision: `NNNN-short-name.md`, numbered from 0001, written from [template.md](template.md) (D-143).

- Only the owner approves a decision. Claude writes the ADR with `Status: proposed`; it becomes `accepted` on the owner's explicit approval.
- An accepted ADR is not rewritten. A change is a new ADR; the old file gets `Status: superseded by NNNN` and leaves the index in the same change.
- An ADR that replaces an older D-ID names it, and [DECISIONS](../DECISIONS.md) gets the entry that marks the D-ID superseded.
- Behaviour of one feature belongs into its spec, rights authorizations belong into DECISIONS, not here.

**Earlier architecture decisions stay in force** in [ARCHITECTURE_DECISIONS](../history/architecture/ARCHITECTURE_DECISIONS.md) until an ADR covers them.

## Index

Active decisions, and proposed ones that wait for the owner. ADR 0001 to 0008 were accepted by the owner on 2026-12-24.

| ADR | Decision | Status |
|---|---|---|
| [0001](0001-modular-monolith-five-projects.md) | Modular monolith of five projects with onion dependencies | accepted |
| [0002](0002-cqrs-own-mediator.md) | CQRS with an own small Mediator and no repositories | accepted |
| [0003](0003-blazor-webassembly-mudblazor.md) | Blazor WebAssembly with MudBlazor and standard .NET localization | accepted |
| [0004](0004-one-postgresql-database.md) | One PostgreSQL database with functional schemas, EF Core Code First | accepted |
| [0005](0005-source-text-preserved.md) | Source text is preserved, import is separate from schema and derived data | accepted |
| [0006](0006-search-inside-postgresql.md) | Search inside PostgreSQL | accepted |
| [0007](0007-docker-compose-and-deployment.md) | Docker Compose locally, a small public server later | accepted |
| [0008](0008-local-ai-processing.md) | Local AI processing, separate from serving, with a resumable executor | accepted |
