# ADR 0001: Modular monolith of five projects with onion dependencies

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-006, D-021, D-077, D-078, D-085, D-086, D-087, D-090, D-093; also records OQ-01, OQ-52

## Context
A personal research project needs clear boundaries without the cost of a distributed system (D-006). The first design of M03 had more assemblies and communication rules; the owner simplified it before implementation, so that any .NET developer can read one solution (D-085).

## Decision
- One backend application, a modular monolith with Onion Architecture. No microservices, distributed transactions or databases per module without demonstrated necessity.
- Exactly five production projects: `Domain`, `Application`, `Infrastructure`, `Api`, `Web`, each named `ReligionTexts.*`. A sixth needs the owner's approval and a demonstrated need.
- Dependencies point inwards. Domain has no dependency on EF Core, PostgreSQL, ASP.NET Core, Blazor, Docker, AI SDKs or external data repositories. Application depends on Domain, Infrastructure on both, Api is the composition root.
- Web and the backend communicate through explicit API contracts. No domain logic in UI components.
- Business areas are folders and namespaces, not assemblies. Areas have no circular dependencies; code review keeps this. `InternalsVisibleTo`, contract assemblies and an interface per class are not required.
- Areas may call each other directly and read each other's tables with SQL joins. Rights, publication and authorization limits are explicit application policies, not module boundaries.
- Unknown rights are denied. Permissions are recomputed synchronously when practical. Lexical search does not depend on analysis.
- Imports start as a simple, checkpointed, idempotent workflow with EF Core batches; optimization only after a measurement.
- Features, handlers, tables and jobs are created only when needed.
- **Platform (OQ-01, confirmed by the owner on 2026-12-24):** .NET 10 today. The project moves to .NET 11 in a feature of its own ([queue](../../specs/queue.md)).
- **Integration tests (OQ-52, confirmed by the owner on 2026-12-24):** one integration test project, which does not count towards the five.

## Rejected alternatives
- **Separate projects for modules, contracts, the mediator, migrations, importers, workers or shared utilities**: not by default; simplify before implementation (D-085).
- **All cross-area calls through the Mediator, or reads through published SQL views**: restrictions belong in policies, not in artificial boundaries (D-090).

## Consequences
- Project references enforce the layer direction; `engineering/check-references.ps1` checks them.
- Area boundaries are not enforced by a tool. A cycle between areas is found only in review.
- Background work and importers run inside the monolith (ADR 0007, ADR 0008).
- The reason for the move to .NET 11: reason not recorded.
