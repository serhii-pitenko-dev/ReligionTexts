# Docker Deployment Architecture — ReligionTexts (M03, Prompt 03A)

**Status:** design proposal for owner review · **Date:** 2026-10-23
Related: [PERSISTENCE_DESIGN §6](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY §10](TEXT_STORAGE_STRATEGY.md) · [TECHNICAL_CONSTRAINTS §9](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS D-022, D-034, D-035, D-048, D-083](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-29) · **[O]** open (OQ-xx). **No Dockerfile or Compose file is created in M03.** They are created in M06 from this design.

## 1. Approved constraints

| Constraint | Decision |
|---|---|
| Docker and Docker Compose provide the local environment; practical to run locally | [A] D-022 |
| **PostgreSQL runs in its own container from a separate PostgreSQL + pgvector image.** It is never packaged with the .NET application. The application container (ASP.NET Core modular monolith with EF Core) is separate | [A] D-083 |
| The application reaches PostgreSQL over the Compose network **by service name**; `localhost` inside the application container is not the database | [A] D-083 |
| A **dedicated persistent volume** holds the PostgreSQL data and survives container rebuilds. Original source archives are kept **apart from the PostgreSQL data directory** and **never inside the application image** | [A] D-083, D-034 |
| Environment-specific configuration; connection strings from environment variables or secret mechanisms; no hardcoded passwords; no secrets in Git | [A] D-083, D-048 |
| PostgreSQL health checks, startup ordering, internal networking, minimal exposed ports | [A] D-083 |
| **A volume is not a backup.** Backups and recovery are planned | [A] D-083 |
| Controlled migrations; production prefers reviewed deployment-time migrations to unconditional schema changes at API startup | [A] D-083 |
| No Kubernetes, Helm, message brokers, distributed caches, microservices or cloud-specific infrastructure without an approved requirement | [A] D-083, D-035 |
| Serving the Blazor frontend from the backend or separately stays an M04 question | [O] OQ-02 |

## 2. Service topology **[R] R-29**

```mermaid
flowchart LR
    Browser["Browser"]
    subgraph Host["Developer machine (Windows 11, Docker Desktop / WSL 2)"]
        subgraph Net["Compose network: internal"]
            Web["web<br/>Blazor frontend<br/>(OQ-02)"]
            Api["api<br/>ASP.NET Core modular monolith<br/>+ background workers"]
            Mig["migrator<br/>one-off: EF Core migration bundle"]
            Db[("postgres<br/>PostgreSQL + pgvector")]
            Ai["ai-runtime (M11, optional profile)"]
        end
        PgVol[("volume: pgdata")]
        SrcVol[("volume or host dir: source-files")]
        Bak[("host dir: backups")]
    end
    Browser -->|127.0.0.1 only| Web
    Browser -->|127.0.0.1 only| Api
    Web -->|HTTP API| Api
    Api -->|"Host=postgres:5432"| Db
    Mig -->|"Host=postgres:5432"| Db
    Api -->|HTTP| Ai
    Db --- PgVol
    Api --- SrcVol
    Bak -.-|pg_dump / restore| Db
```

| Service | Image | Role | Ports |
|---|---|---|---|
| `postgres` | An image that bundles pgvector for the chosen PostgreSQL major version (for example the `pgvector/pgvector` images). **Exact tag and digest pinned in M06** after verifying that `vector`, `pg_trgm` and `btree_gist` are available | Primary database | **Not published** by default. A development override may publish `127.0.0.1:5432` for database tools |
| `migrator` | Built from the backend source: the EF Core migration bundle (`efbundle`) | Runs pending migrations once, then exits | None |
| `api` | Built from the backend source with a multi-stage Dockerfile (SDK image to build, ASP.NET Core runtime image to run) | API, hosted job workers, health endpoints | `127.0.0.1:<port>` |
| `web` | Static file host for a standalone WebAssembly build, or none if the API serves the frontend (OQ-02) | Frontend | `127.0.0.1:<port>` |
| `ai-runtime` | Chosen in M11 (OQ-29) | Local inference | Internal only |

The application image contains **only built application code**. Corpora, source files, model weights and secrets are never copied into any image.

## 3. Images

- **Separate images** for the database and the application (D-083). The database image is used as published; no custom database image is built unless an extension requires one (that would need a decision record, PERSISTENCE_DESIGN §11).
- **Application image:** multi-stage build; the runtime stage runs as a non-root user; `.dockerignore` excludes `bin/`, `obj/`, `.env*`, `data/`, `corpora/` and other ignored folders (D-048).
- **Migrator image:** the same build pipeline, producing a self-contained migration bundle. Keeping it separate from the API means the API image needs no EF tooling and no DDL rights.
- **Pinning:** base images by exact tag (and digest where practical); upgrades are deliberate changes with a verification run.

## 4. Volumes and storage

| Data | Storage | Notes |
|---|---|---|
| PostgreSQL data directory | **Named volume `pgdata`** mounted at the image's data directory | Survives `docker compose down` and image rebuilds. **Do not bind-mount the data directory onto NTFS**: performance and file-permission semantics are poor through the Windows file-sharing layer |
| Original source files (file store) | Separate volume `source-files`, or a host directory outside the repository (for example under `D:\ReligionTexts-data\`) mounted into `api` | Content-addressed layout (TEXT_STORAGE_STRATEGY §10). Choice: **[O] OQ-49** |
| Backups | Host directory outside every Docker volume and outside the Git working tree (or the gitignored `/backups/`) | §8 |
| AI model cache (M11) | Named volume used by `ai-runtime` | Never in Git (D-048) |

- `docker compose down` keeps named volumes. **`docker compose down -v` deletes them**; it is a destructive operation that needs the owner's explicit confirmation (CLAUDE.md).
- PostgreSQL major-version upgrades need a dump and restore (or `pg_upgrade`); the major version is pinned and changed only deliberately.

## 5. Networking

- One user-defined Compose network. Services address each other by **service name**: the API's connection string uses `Host=postgres;Port=5432`.
- The database port is not published. Only the API (and `web`, if separate) are published, and only on `127.0.0.1`, which fits the private Phase 1 deployment (D-054) and keeps admin surfaces local (R-13).
- No reverse proxy in Phase 1 unless same-origin hosting needs one (TECHNICAL_CONSTRAINTS §9; decided in M04).

## 6. Startup ordering and health

| Step | Mechanism |
|---|---|
| 1. `postgres` becomes healthy | Health check `pg_isready -U $POSTGRES_USER -d $POSTGRES_DB` with interval, timeout, retries and a start period |
| 2. `migrator` applies migrations | `depends_on: postgres: condition: service_healthy`; exits 0 on success |
| 3. `api` starts | `depends_on: postgres: service_healthy` **and** `migrator: service_completed_successfully` |
| 4. `api` reports readiness | `/health/live` (process) and `/health/ready` (database reachable, no pending migrations; AI runtime reported separately, INF-07, INF-10) |
| 5. `web` starts | After `api` is healthy (if a separate service) |

The API image needs a way to run its own health check (for example a small probe command); the method depends on the chosen runtime image and is settled in M06.

**Illustrative excerpt** (documentation only, not a file; names and values are placeholders):

```yaml
services:
  postgres:
    image: <pgvector image pinned in M06>
    environment:
      POSTGRES_DB: religiontexts
      POSTGRES_USER: religiontexts_owner
      POSTGRES_PASSWORD_FILE: /run/secrets/pg_owner_password
    secrets: [pg_owner_password]
    volumes: [pgdata:/var/lib/postgresql/data]
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U religiontexts_owner -d religiontexts"]
  migrator:
    build: { context: ./backend, target: migrator }
    depends_on: { postgres: { condition: service_healthy } }
  api:
    build: { context: ./backend, target: api }
    depends_on:
      postgres: { condition: service_healthy }
      migrator: { condition: service_completed_successfully }
    ports: ["127.0.0.1:8080:8080"]
volumes: { pgdata: {} }
secrets: { pg_owner_password: { file: ./secrets/pg_owner_password.txt } }
```

## 7. Configuration and secrets

- **Configuration sources:** `appsettings.json` (no secrets) → `appsettings.{Environment}.json` → environment variables → secret files. ASP.NET Core binds `ConnectionStrings__Main` or builds the connection string from parts (`Database__Host`, `Database__Name`, `Database__User`, password from a file).
- **Secrets:** passwords come from **Compose secrets** (files mounted at `/run/secrets/…`; the PostgreSQL image supports `POSTGRES_PASSWORD_FILE`) or from a gitignored `.env` file. `secrets/` and `.env` are already gitignored; a committed `.env.example` documents every variable (INF-09). For running the API from the IDE, .NET user secrets are used.
- **Validation at startup:** missing or invalid configuration stops startup with a clear message (INF-09).
- **Database roles [O] OQ-50:** recommended an owner role used only by `migrator` (DDL) and an application role used by `api` (DML on module schemas, no DDL).

## 8. Backups and recovery

| Item | Plan |
|---|---|
| Database | Logical backups with `pg_dump --format=custom` (run with `docker compose exec postgres …` or a one-off backup service), written to the backup directory, named with timestamp and migration ID |
| Source files | Copy of the file-store directory or volume (content-addressed, so incremental copies are simple) |
| When | Before every migration in a shared deployment, before and after each import batch in M08, and on demand. Automated scheduling can follow later |
| Restore | `pg_restore` into a fresh database, then verify: migrations history matches, row counts, revision content digests and file hashes (INT-08) |
| Drill | A full backup-and-restore run is part of M08 acceptance (DATA-09) |
| Not planned for Phase 1 | WAL archiving and point-in-time recovery (no multi-user write load yet) |

A persistent volume protects against container recreation, **not** against deletion, corruption, a bad migration or disk loss. Only tested backups do.

## 9. Local development workflow

- `docker compose up` starts `postgres`, runs `migrator`, then starts `api` (and `web`) (INF-05).
- Developing the API in the IDE: start only `postgres` (with the development override that publishes `127.0.0.1:5432`), run migrations explicitly, and run the API with user secrets.
- Resetting the database (dropping volumes) is destructive and needs the owner's explicit approval.
- GPU access for `ai-runtime` through WSL 2 is verified in M11 (TECHNICAL_CONSTRAINTS §6.4).

## 10. Future deployment implications

- **Same images, different configuration.** A multi-user deployment (D-054) keeps the separation: the application container plus a PostgreSQL service (self-hosted from the same image, or a managed PostgreSQL that offers pgvector, verified at that time).
- **Migrations** become a reviewed release step (idempotent script or bundle) after a backup, run with the owner role (PERSISTENCE_DESIGN §6.3).
- **TLS and a reverse proxy** are added for any non-local exposure. The deployment profile switches to `Public`, which changes rights verdicts (PROVENANCE_AND_RIGHTS §9).
- **Scaling:** a separate worker host from the same image and database is the first step if inference load hurts API responsiveness; it needs a decision record (TECHNICAL_CONSTRAINTS §8). Kubernetes, Helm, brokers and distributed caches remain excluded (D-083).
