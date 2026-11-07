# CLAUDE.md — ReligionTexts backend

**Read [backend/README.md](README.md) before any backend implementation** (D-044). The root [CLAUDE.md](../CLAUDE.md) also applies in full; this file adds backend-specific rules.

## Before a backend task

1. Read [README.md](README.md) (the backend as built: projects, references, package rules, commands and the dated development environment).
2. Read [M04_IMPLEMENTATION_BLUEPRINT](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md), the architectural decision records in [ARCHITECTURE_DECISIONS](../docs/architecture/ARCHITECTURE_DECISIONS.md), and the architecture documents that apply ([ONION_CQRS_MODULES](../docs/architecture/ONION_CQRS_MODULES.md), [PERSISTENCE_DESIGN](../docs/architecture/PERSISTENCE_DESIGN.md), [TEXT_STORAGE_STRATEGY](../docs/architecture/TEXT_STORAGE_STRATEGY.md), [PROVENANCE_AND_RIGHTS](../docs/architecture/PROVENANCE_AND_RIGHTS.md), [DOCKER_DEPLOYMENT](../docs/architecture/DOCKER_DEPLOYMENT.md)).
3. Inspect the existing code. Implement only the blueprint step you were asked for.

## Rules

- **Projects:** exactly five production projects in the solution (D-085). Never add a project here (no contracts, shared, migrations, worker or per-module project) without explicit owner approval.
- **References (D-087):** Domain → nothing; Application → Domain; Infrastructure → Application; Api → Application, Infrastructure and Web (hosting only). Api code never uses Web types.
- **Packages:** versions live only in the root `Directory.Packages.props`. Domain has no packages. Application may use only the provider-independent EF Core package and `Microsoft.Extensions.*` abstractions; never Npgsql, Dapper, ASP.NET Core or an AI SDK. **Never add MediatR** or another third-party mediator (D-007, D-088). Run the package checks in the README after any package change.
- **Areas are folders:** Sources, Library, Corpus, … are folders and namespaces (D-086). Create a folder, feature, handler, table or job only when a feature needs it (D-093).
- **Data access (D-088, R-32):** handlers use `IAppDbContext` (EF Core `DbSet<T>` and `SaveChangesAsync`). No repository or Unit-of-Work per entity, no generic repository. PostgreSQL-specific SQL stays in Infrastructure.
- **Mediator:** the project's own small Mediator in `Application/Common/Mediator` dispatches one request to one handler. No pipelines, notifications or message bus; a handler does not send other requests. `IMediator` and the handlers are scoped: endpoints use the HTTP request scope; command-line verbs and jobs create a scope first and resolve `IMediator` from it, never from the root provider.
- **Contracts:** API records in `Application/Contracts` use BCL types and other contract types only. Web compiles them as linked source files (blueprint §6).
- **Migrations:** created with the local `dotnet ef` tool, reviewed, committed with the snapshot, applied explicitly (`migrate` verb). The API never migrates on startup (D-092). Migrations never contain religious corpora (D-082).
- **Data guardrails:** acquire or import only a dataset that has a recorded rights evaluation **and** the owner authorizations for the uses involved (D-084, D-094, D-097). Today that is only eBible `russyn`, for local storage and private reading (D-102, D-103; blueprint §14). Its other uses, and every other dataset, need a new owner decision. Never relax `UsagePolicy`, the verdict checks or the database triggers to make an import or a read pass. Demonstration data, if ever added, is project-authored placeholders only, never religious text, and is flagged as demonstration.
- **Testing:** no unit-test projects (D-019). Verify with build, startup and automated smoke checks; add integration tests only for named data-integrity risks (D-050).

## Verification for backend changes

Run and report: `dotnet restore`, `dotnet build ReligionTexts.sln` (0 errors; review every warning), the package checks, and the smoke checks for the changed behaviour (Api startup, health and API calls; migrations where relevant).
