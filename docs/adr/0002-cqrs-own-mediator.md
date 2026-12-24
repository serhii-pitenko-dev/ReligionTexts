# ADR 0002: CQRS with an own small Mediator and no repositories

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-007, D-079, D-080, D-088; also records OQ-53

## Context
Use cases are to be separated in code without extra infrastructure, and reads over a large corpus have to be efficient (D-079). The owner decided on an own Mediator to keep dispatch explicit, minimal and free of dependencies (D-007).

## Decision
- Commands and queries, and their handlers, are separate. Both use the same PostgreSQL database.
- An own Mediator dispatches one request to one handler resolved from dependency injection, passes the cancellation token and lets exceptions propagate. Nothing more.
- The Mediator handles use cases. It is not a message bus between classes; ordinary C# services are used where needed.
- EF Core is the persistence abstraction. No repository or interface per entity; a specialized interface only where it has concrete value.
- Complex reads do not load full aggregates. Optimized read models, direct SQL and Dapper are permitted.
- **EF Core in Application (OQ-53, answered by the owner on 2026-10-23, confirmed on 2026-12-24):** Application may use provider-independent EF Core types through `IAppDbContext`. Domain stays independent of persistence.

## Rejected alternatives
- **MediatR or another third-party mediator**: would not be an own implementation (D-007).
- **Event sourcing, message brokers, service buses, separate read and write databases**: CQRS does not need them (D-079, D-088).
- **Repositories for every entity**: only satisfy a pattern, since EF Core already is the abstraction (D-088).

## Consequences
- Less code around EF Core; handlers are readable from top to bottom.
- Application depends on the EF Core package, but not on a database provider. PostgreSQL-specific SQL lives in Infrastructure behind task-specific interfaces such as `IFullTextSearch`.
- Dapper is permitted but not referenced today: raw SQL uses Npgsql and EF Core.
- Logging, timing and similar concerns stay in ASP.NET Core middleware and the job runner, because the Mediator has no pipeline.
