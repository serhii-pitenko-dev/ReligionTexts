# ReligionTexts — Backend

The backend is four of the five production projects of the ReligionTexts modular monolith (D-085). The fifth, `ReligionTexts.Web`, is in [`../frontend`](../frontend/README.md).

> **Status (2026-10-24):** M04 implementation blueprint **step 2 of 8**. Done: the solution foundation (step 1) and the custom Mediator with `AddApplication()` and the `NotFoundException` / `DomainRuleException` types (step 2). There are no domain types, use cases, `DbContext`, migrations or endpoints yet. The Api is the template host plus `AddApplication()` (OpenAPI document in Development only). The plan for the next steps is in [M04_IMPLEMENTATION_BLUEPRINT §12](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#12-implementation-sequence).

## Projects

| Project | Responsibility (D-085, [ONION_CQRS_MODULES §2](../docs/architecture/ONION_CQRS_MODULES.md)) | Project references | Packages |
|---|---|---|---|
| `ReligionTexts.Domain` | Entities, value objects, invariants | none | none |
| `ReligionTexts.Application` | Commands, queries, handlers, custom Mediator, `IAppDbContext`, API contract records | Domain | `Microsoft.EntityFrameworkCore` (provider-independent), `Microsoft.Extensions.DependencyInjection.Abstractions` |
| `ReligionTexts.Infrastructure` | `AppDbContext`, EF Core configurations and migrations, PostgreSQL-specific code | Application | `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions` |
| `ReligionTexts.Api` | ASP.NET Core host and composition root: endpoints, DI, configuration, health checks, `migrate` and `seed-demo` verbs | Application, Infrastructure, Web (hosting only) | `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.EntityFrameworkCore.Design` (private, tooling) |

The Api references Web only so that it can serve Web's compiled static files (blueprint §5). Api code never uses Web types. Web references no backend project.

```
Domain  <-  Application  <-  Infrastructure
               ^                  ^
               +------ Api -------+  --(static files only)-->  frontend/ReligionTexts.Web
```

Business areas (Sources, Library, Corpus, …) are folders and namespaces inside these projects, not projects (D-086). Folders are created only when a feature needs them (D-093).

## Solution-wide configuration (repository root)

| File | Purpose |
|---|---|
| `ReligionTexts.sln` | The solution (classic `.sln` format; .NET 10 defaults to `.slnx`) |
| `Directory.Build.props` | `net10.0`, nullable reference types and implicit usings for every project |
| `Directory.Packages.props` | Central package management: every NuGet version is pinned there, with transitive pinning |
| `nuget.config` | Restores from nuget.org only, independent of machine-level package sources |
| `.config/dotnet-tools.json` | Local tool manifest: `dotnet-ef` |

### Pinned package versions

| Package | Version | Used by |
|---|---|---|
| Microsoft.EntityFrameworkCore | 10.0.13 | Application |
| Microsoft.EntityFrameworkCore.Relational | 10.0.13 | transitive only (pinned so the EF Core family stays on one release) |
| Microsoft.EntityFrameworkCore.Design | 10.0.13 | Api (private asset) |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | Infrastructure |
| EFCore.NamingConventions | 10.0.1 | Infrastructure |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.13 | Application |
| Microsoft.AspNetCore.OpenApi | 10.0.13 | Api |
| Microsoft.AspNetCore.Components.WebAssembly.Server | 10.0.13 | Api |
| dotnet-ef (tool) | 10.0.13 | local tool manifest |

Frontend packages are listed in [`../frontend/README.md`](../frontend/README.md).

The Microsoft packages use the latest .NET 10 servicing release on nuget.org (10.0.13). The installed SDK 10.0.302 bundles runtime 10.0.10. This works (the solution builds with no warnings and the WebAssembly app boots), but updating the local .NET 10 SDK to the latest servicing release is recommended.

## Commands

Run from the repository root.

```powershell
dotnet tool restore                      # installs the pinned dotnet-ef
dotnet restore
dotnet build ReligionTexts.sln
dotnet sln ReligionTexts.sln list        # must list exactly five projects
dotnet run --project backend/ReligionTexts.Api --launch-profile http   # http://localhost:5059, /openapi/v1.json in Development
```

### Package checks (SEC-10, INF-03, INF-04)

```powershell
dotnet list ReligionTexts.sln package --vulnerable --include-transitive   # must report no vulnerable packages
dotnet list ReligionTexts.sln package --include-transitive                # Domain: none; Application: no Npgsql, ASP.NET Core or AI SDK; no MediatR anywhere
```

To add or update a package, change `Directory.Packages.props` only, after checking that the package is stable, maintained and compatibly licensed, and that the vulnerability check stays clean. A project file holds `<PackageReference Include="…" />` without a version.

## Further reading

- [M04_IMPLEMENTATION_BLUEPRINT](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): what is built next and in which order
- [ONION_CQRS_MODULES](../docs/architecture/ONION_CQRS_MODULES.md): projects, areas, CQRS, Mediator
- [PERSISTENCE_DESIGN](../docs/architecture/PERSISTENCE_DESIGN.md), [DOCKER_DEPLOYMENT](../docs/architecture/DOCKER_DEPLOYMENT.md)
- [DECISIONS](../docs/DECISIONS.md): D-085–D-093 in particular
