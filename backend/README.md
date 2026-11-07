# ReligionTexts — Backend

The backend is four of the five production projects of the ReligionTexts modular monolith (D-085). The fifth, `ReligionTexts.Web`, is in [`../frontend`](../frontend/README.md).

> **Status (2026-10-26):** M04 implementation blueprint **steps 1–8 of 8** are implemented. Steps 4–8 were built on the real-text scope of owner decision OD-RT (D-102, D-103): the Russian Synodal Gospel of John from eBible. The backend now has:
> - the domain types for sources, rights, import runs and the corpus;
> - the CQRS requests;
> - `AppDbContext` with the reviewed migration `InitialSlice`;
> - the eBible USFX adapter;
> - a read-only API;
> - local CLI verbs;
> - Docker Compose (this folder).
>
> The stack runs at <http://127.0.0.1:8080>. Details, verification results and limitations: [blueprint §12.1 and §14](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#14-real-text-slice-od-rt-d-102-d-103). The current project state: [STATUS](../docs/STATUS.md).

## Projects

| Project | Responsibility (D-085, [ONION_CQRS_MODULES §2](../docs/architecture/ONION_CQRS_MODULES.md)) | Project references | Packages |
|---|---|---|---|
| `ReligionTexts.Domain` | Entities, value objects, invariants | none | none |
| `ReligionTexts.Application` | Commands, queries, handlers, custom Mediator, `IAppDbContext`, API contract records | Domain | `Microsoft.EntityFrameworkCore` (provider-independent), `Microsoft.Extensions.DependencyInjection.Abstractions` |
| `ReligionTexts.Infrastructure` | `AppDbContext`, EF Core configurations and migrations, PostgreSQL-specific code | Application | `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions` |
| `ReligionTexts.Api` | ASP.NET Core host and composition root: read-only endpoints, Problem Details, DI, configuration, health checks, the curated source records (`Curation/`) and the local CLI verbs `migrate`, `acquire`, `import`, `rights revoke`, `probe` | Application, Infrastructure, Web (hosting only; `Aliases="web"` against CS0433) | `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.EntityFrameworkCore.Design` (private, tooling) |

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

<a id="pinned-package-versions"></a>

### Package versions

Every NuGet version is pinned in [`Directory.Packages.props`](../Directory.Packages.props), and the `dotnet-ef` tool in [`.config/dotnet-tools.json`](../.config/dotnet-tools.json). Those two files are the one record of the versions; the table above says which project uses which package. The constraints that hold for them:
- **Transitive pinning:** a pinned version also applies to transitive references, so the EF Core and ASP.NET Core families resolve to one servicing release. That is why `Microsoft.EntityFrameworkCore.Relational` is pinned although no project references it directly.
- **One servicing release:** the Microsoft packages and the `dotnet-ef` tool use one .NET 10 servicing release from nuget.org, 10.0.13 in both files on 2026-11-06. `Npgsql.EntityFrameworkCore.PostgreSQL` and `EFCore.NamingConventions` are not Microsoft packages and have their own versions.
- **`Microsoft.EntityFrameworkCore.Design`** is a private (tooling) asset of the Api only.

Frontend packages are listed in [`../frontend/README.md`](../frontend/README.md). To add or update a package, see [Package checks](#package-checks-sec-10-inf-03-inf-04). The SDK and Docker images observed are in [Development environment](#development-environment-dated-observations).

## Commands

Build, from the repository root:

```powershell
dotnet tool restore                      # installs the pinned dotnet-ef
dotnet restore
dotnet build ReligionTexts.sln
dotnet sln ReligionTexts.sln list        # must list exactly five projects
```

### Docker (this folder)

Compose project `religiontexts`. Run these commands in `backend/`. They need `backend/.env`, copied from [`.env.example`](.env.example), which is gitignored.

| Purpose | Command |
|---|---|
| Start (PostgreSQL and the API with the reader) | `docker compose up -d`, then open <http://127.0.0.1:8080> |
| Stop | `docker compose stop` (or `docker compose down`; the volume stays). **Never** `down -v` |
| Build after code changes | `docker compose build api`, then `docker compose up -d` |
| Apply migrations (never automatic) | `docker compose --profile tools run --rm migrate` |
| Acquire the eBible `russyn` package | `docker compose --profile tools run --rm cli acquire ebible-russyn` |
| Import John (repeatable; unchanged input imports nothing) | `docker compose --profile tools run --rm cli import ebible-russyn-john` |
| Revoke an owner authorization | `docker compose --profile tools run --rm cli rights revoke ebible-russyn PrivateReading --reason "…"` |
| Smoke and fidelity checks | `./scripts/smoke.ps1` from the repository root (`-Import` adds a repeat import) |

Where things are:
- **Database:** Docker volume `religiontexts_pgdata`. PostgreSQL has no host port; `docker-compose.dev.yml` publishes `127.0.0.1:55432` when needed.
- **Stored source packages:** `data/source-files/` (gitignored). It is mounted only into the `cli` service.
- **Terms evidence:** `data/sources/ebible-russyn/evidence/`.

The API reads `ConnectionStrings:Main` and `SourceFiles:Root`. Running it with `dotnet run` outside Docker needs `ConnectionStrings__Main` (for example, through the dev override's port) and was not verified on 2026-10-26.

### Rights limits

The imported text is authorized for **local storage and private reading only** (D-103). This is the owner authorization of this copy; the source's own terms are "Public Domain". Do not expose port 8080 beyond the loopback interface, and do not use the text for search indexing, embeddings, AI or redistribution without a new owner authorization.

### Package checks (SEC-10, INF-03, INF-04)

```powershell
dotnet list ReligionTexts.sln package --vulnerable --include-transitive   # must report no vulnerable packages
dotnet list ReligionTexts.sln package --include-transitive                # Domain: none; Application: no Npgsql, ASP.NET Core or AI SDK; no MediatR anywhere
```

To add or update a package, change `Directory.Packages.props` only, after checking that the package is stable, maintained and compatibly licensed, and that the vulnerability check stays clean. A project file holds `<PackageReference Include="…" />` without a version.

## Development environment (dated observations)

These are dated observations. On 2026-11-06 they were moved here, from the root CLAUDE.md, from this file's package section and from TECHNICAL_CONSTRAINTS §13, without being checked again, so the machine may differ today.

- **Host and project root:** Windows 11, with PowerShell and Git Bash. The project root is `D:\Development\ReligionTexts`, moved from `D:\ReligionTexts`, the path recorded in D-048.
- **Observed on 2026-10-22:** Windows 11 Pro, .NET SDK 10.0.302, Docker 29.2.1, Docker Compose v5.1.0, NVIDIA GeForce RTX 5070 Laptop GPU (8 GB VRAM), Intel Core i7-14650HX with about 32 GB RAM, Git 2.53 with Git Credential Manager. The repository was initialized on `main`, with `origin` = `https://github.com/serhii-pitenko-dev/ReligionTexts.git` (D-048). `gh` (GitHub CLI) was not installed.
- **Observed on 2026-10-26:** local SDK 10.0.402. The Docker build uses SDK 10.0.403 and runtime 10.0.14, both images pinned by digest in the `Dockerfile`.

The two local SDK versions are observations on different dates, not a contradiction.

## Further reading

- [M04_IMPLEMENTATION_BLUEPRINT](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): what was built, in which order, and how it was verified (§12.1, §14)
- [ONION_CQRS_MODULES](../docs/architecture/ONION_CQRS_MODULES.md): projects, areas, CQRS, Mediator
- [PERSISTENCE_DESIGN](../docs/architecture/PERSISTENCE_DESIGN.md), [DOCKER_DEPLOYMENT](../docs/architecture/DOCKER_DEPLOYMENT.md)
- [DECISIONS](../docs/DECISIONS.md): D-085–D-093 in particular
