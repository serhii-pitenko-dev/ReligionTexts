---
paths:
  - "backend/ReligiousTexts.Domain/**"
  - "backend/ReligiousTexts.Application/**"
---
# Domain and Application

- **References (D-087):** Domain references nothing and has no packages. Application references Domain only. `engineering/check-references.ps1` checks this.
- **Application packages:** the provider-independent EF Core package and `Microsoft.Extensions.*` abstractions. Never Npgsql, Dapper, ASP.NET Core or an AI SDK. AI providers stay behind application interfaces.
- **Areas are folders and namespaces** (Sources, Library, Corpus, ...), not projects (D-086). Create a folder, feature, handler, table or job only when a feature needs it (D-093). No module contracts, no module-communication framework, no mandatory `InternalsVisibleTo`.
- **Data access (D-088):** handlers use `IAppDbContext`. No repository or unit of work per entity, no generic repository. Read-only joins across areas are allowed; restrictions are enforced by application policies (D-090).
- **Mediator (D-007, D-088):** the project's own one in `Common/Mediator`; one request, one handler. No pipelines, notifications or message bus; a handler does not send other requests. Never MediatR or another mediator library.
- **API records** in `Application/Contracts` use BCL types and other contract types only: Web compiles them as linked source files.
- **Time:** use the injected `TimeProvider` for new code.
- **Texts:** `text` for ordinary segments, structured content only where the source has it (D-091). Attestation keeps the five statuses, and lacuna and coverage markup is preserved (D-063).
- **Rights:** never relax `UsagePolicy` or a verdict check to make an import or a read pass. Rights of the sources: `.claude/rules/rights-import.md`.
- No single-user assumptions (D-054).
