# Docker Deployment Architecture — ReligionTexts (M03)

**Status:** revised after the owner decision "Simplify the Monolith" (D-092) · **Date:** 2026-10-23
Related: [PERSISTENCE_DESIGN §6](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY §10](TEXT_STORAGE_STRATEGY.md) · [TECHNICAL_CONSTRAINTS §9](../TECHNICAL_CONSTRAINTS.md) · [DECISIONS D-022, D-034, D-035, D-048, D-083, D-092](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-36) · **[O]** open (OQ-xx). **No Dockerfile or Compose file is created in M03.** They are created in M06 from this design.

## 1. Approved constraints

| Constraint | Decision |
|---|---|
| Docker and Docker Compose for the local environment | [A] D-022 |
| **One .NET application image for the backend.** The Blazor hosting arrangement is decided in M04 | [A] D-092 |
| **One separate PostgreSQL/pgvector image with one data volume.** PostgreSQL is never packaged with the application | [A] D-083, D-092 |
| The application reaches PostgreSQL by Compose service name, never `localhost` | [A] D-083 |
| Source archives apart from the PostgreSQL data directory and never in the application image | [A] D-083, D-034 |
| Configuration from environment variables or secret files; no secrets in Git; health checks; startup ordering; internal network; minimal exposed ports | [A] D-083, D-048 |
| A volume is not a backup; backups and recovery are planned | [A] D-083 |
| **A one-off migration process may use the existing application image**; no separate project or image. **No automatic migration during normal API startup** | [A] D-092 |
| Importers and background tasks run inside the monolith. External AI runtimes are tools, not ReligionTexts business services | [A] D-092 |
| No Kubernetes, Helm, message brokers, distributed caches or unnecessary infrastructure | [A] D-083, D-092, D-035 |

## 2. Service topology **[R] R-36**

```mermaid
flowchart LR
    Browser["Browser"]
    subgraph Host["Developer machine (Windows 11, Docker Desktop / WSL 2)"]
        subgraph Net["Compose network"]
            Api["api<br/>backend image: ASP.NET Core monolith<br/>+ background worker (from M08)"]
            Mig["migrate (one-off)<br/>same backend image, command: migrate"]
            Db[("postgres<br/>PostgreSQL + pgvector")]
            Ai["ai-runtime (M11, optional)"]
        end
        PgVol[("volume: pgdata")]
        SrcDir[("source files")]
        Bak[("backups")]
    end
    Browser -->|127.0.0.1 only| Api
    Api -->|"Host=postgres:5432"| Db
    Mig -->|"Host=postgres:5432"| Db
    Api -->|HTTP| Ai
    Db --- PgVol
    Api --- SrcDir
    Bak -.-|pg_dump / restore| Db
```

| Service | Image | Role | Ports |
|---|---|---|---|
| `postgres` | An image that bundles pgvector for the chosen PostgreSQL major version (for example `pgvector/pgvector`). **Tag and digest pinned in M06** after checking that `vector`, `pg_trgm` and `btree_gist` are available | The one application database | Not published by default; a development override may publish `127.0.0.1:5432` |
| `api` | **The backend image**, built from the four backend projects with a multi-stage Dockerfile | API, background worker (from M08), health endpoints | `127.0.0.1:<port>` |
| `migrate` | **The same backend image**, started with the `migrate` command | Applies pending migrations, then exits | None |
| Web | Decided in M04 (OQ-02): served as static files by `api`, or by a small static-file container | Frontend | `127.0.0.1:<port>` if separate |
| `ai-runtime` | Chosen in M11 (OQ-29) | Local inference, internal only | None |

The backend image contains only built application code. Corpora, source files, model weights and secrets are never copied into an image.

## 3. Images

- **Two images in Phase 1:** the published PostgreSQL/pgvector image (used as is) and the backend image. A web image only if M04 chooses separate static hosting; an AI runtime image only from M11.
- **Backend image:** multi-stage build (SDK to build, ASP.NET Core runtime to run), non-root user, `.dockerignore` excluding `bin/`, `obj/`, `.env*`, `data/`, `corpora/` and other ignored folders (D-048).
- **Pinning:** base images by exact tag, and digest where practical. Upgrades are deliberate changes followed by a verification run.

## 4. Volumes and storage

| Data | Storage | Notes |
|---|---|---|
| PostgreSQL data directory | **Named volume `pgdata`** | Survives rebuilds and `docker compose down`. Not bind-mounted onto NTFS (performance and permission problems through the Windows file-sharing layer) |
| Original source files | A host directory outside the repository, or a separate volume, mounted into `api` | Content-addressed layout (TEXT_STORAGE_STRATEGY §10). Choice: **[O] OQ-49** |
| Backups | Host directory outside every volume and outside the Git working tree (or the gitignored `/backups/`) | §8 |
| AI model cache (M11) | Named volume of `ai-runtime` | Never in Git |

`docker compose down -v` deletes volumes. It is destructive and needs the owner's explicit confirmation (CLAUDE.md). PostgreSQL major-version upgrades need a dump and restore; the major version is pinned.

## 5. Networking

- One Compose network; services use service names (`Host=postgres;Port=5432`).
- Only the API (and a separate web container, if any) is published, and only on `127.0.0.1`. This fits the private Phase 1 deployment (D-054) and keeps local-only admin verbs local (R-13).
- No reverse proxy in Phase 1 unless same-origin hosting needs one (decided in M04).

## 6. Migrations and startup

| Step | Mechanism |
|---|---|
| `postgres` becomes healthy | Health check `pg_isready -U $POSTGRES_USER -d $POSTGRES_DB` with interval, retries and start period |
| Migrations are applied **explicitly** | `docker compose run --rm migrate` (the backend image's `migrate` command, with the owner credentials). Runs after `postgres` is healthy; exits when done |
| `api` starts | `depends_on: postgres: condition: service_healthy`. **The API never migrates at startup** (D-092) |
| `api` reports readiness | `/health/live`; `/health/ready` checks the database **and fails with a clear message if migrations are pending** (INF-10) |

- **Local convenience [O] OQ-50:** the explicit two-step start (`migrate`, then `up`) is recommended because it matches every other environment. If you prefer a single `docker compose up` locally, `migrate` can run as a dependency of `api` (`service_completed_successfully`). That is still a separate, visible step, not API startup.
- **Shared or production deployments:** a reviewed idempotent script or the same `migrate` command, after a backup (PERSISTENCE_DESIGN §6.3).

**Illustrative excerpt** (documentation only; names and values are placeholders):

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
  migrate:
    image: religiontexts-backend:local
    command: ["migrate"]
    depends_on: { postgres: { condition: service_healthy } }
    profiles: ["tools"]
  api:
    build: { context: ., dockerfile: backend/Dockerfile }
    image: religiontexts-backend:local
    depends_on: { postgres: { condition: service_healthy } }
    ports: ["127.0.0.1:8080:8080"]
volumes: { pgdata: {} }
secrets: { pg_owner_password: { file: ./secrets/pg_owner_password.txt } }
```

## 7. Configuration and secrets

- **Sources:** `appsettings.json` (no secrets) → `appsettings.{Environment}.json` → environment variables → secret files. The connection string is built from parts (`Database__Host`, `Database__Name`, `Database__User`, password from a file).
- **Secrets:** Compose secrets (files under `/run/secrets/`; the PostgreSQL image supports `POSTGRES_PASSWORD_FILE`) or a gitignored `.env`. `secrets/` and `.env` are already gitignored; a committed `.env.example` documents every variable (INF-09). .NET user secrets when running the API from the IDE.
- **Validation:** missing or invalid configuration stops startup with a clear message (INF-09).
- **Database roles [O] OQ-50:** recommended an owner role (DDL) used only by `migrate`, and an application role (DML) used by `api`.

## 8. Backups and recovery

| Item | Plan |
|---|---|
| Database | `pg_dump --format=custom` (via `docker compose exec postgres …`), written to the backup directory with timestamp and migration ID |
| Source files | Copy of the file-store directory (content-addressed, so incremental copies are simple) |
| When | Before every migration in a shared deployment, around import batches in M08, and on demand |
| Restore | `pg_restore` into a fresh database, then check the migration history, row counts, revision content digests and file hashes (INT-08) |
| Drill | One full backup-and-restore run is part of M08 acceptance (DATA-09) |
| Not in Phase 1 | WAL archiving and point-in-time recovery |

A volume protects against container recreation, not against deletion, corruption, a bad migration or disk loss. Only tested backups do.

## 9. Local development workflow

- First run: `docker compose build`, `docker compose up -d postgres`, `docker compose run --rm migrate`, `docker compose up -d`.
- IDE work: run `postgres` with the development override (`127.0.0.1:5432`), apply migrations with `dotnet run --project ReligionTexts.Api -- migrate` or `dotnet ef database update`, then run the API from the IDE with user secrets.
- Resetting the database (dropping volumes) is destructive and needs the owner's explicit approval.
- GPU access for an AI runtime through WSL 2 is checked in M11.

## 10. Future deployment implications

- **Same images, different configuration.** A multi-user deployment (D-054) keeps the backend image and a PostgreSQL service (self-hosted from the same image, or a managed PostgreSQL that offers pgvector, verified then).
- **Migrations** are a reviewed release step after a backup.
- **TLS and a reverse proxy** are added for any non-local exposure. The deployment profile switches to `Public`, which changes rights verdicts (PROVENANCE_AND_RIGHTS §9).
- **Scaling:** if background or AI work hurts API responsiveness, the first step is running the same backend image a second time in a worker mode against the same database. That is a deployment change, not a new project, and it needs a decision record. Kubernetes, Helm, brokers and distributed caches stay excluded (D-092).
