# Docker Deployment Architecture — ReligionTexts (M03)

**Status:** revised after the owner decision "Simplify the Monolith" (D-092); reconciled with the owner decision on the database and deployment (D-098–D-101, 2026-10-25) · implementation notes in §12 (M04 blueprint step 6, 2026-10-26) and §13 (M06, 2026-11-08) · **Date:** 2026-10-23 (reconciled 2026-10-25; configuration as built marked on 2026-11-08)
Related: [PERSISTENCE_DESIGN §6](PERSISTENCE_DESIGN.md) · [TEXT_STORAGE_STRATEGY §10](TEXT_STORAGE_STRATEGY.md) · [TECHNICAL_CONSTRAINTS §9](../TECHNICAL_CONSTRAINTS.md) · [M04_IMPLEMENTATION_BLUEPRINT §9](M04_IMPLEMENTATION_BLUEPRINT.md#9-docker-compose) · [DECISIONS D-022, D-034, D-035, D-048, D-083, D-092, D-098–D-101](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-36) · **[O]** open (OQ-xx). **No Dockerfile or Compose file is created in M03.** They are created in blueprint step 6 (M06 scope) from this design, under `backend/` (D-098).

> **Navigation note (2026-11-06).** §1–§11 are the design, reconciled with D-098–D-101 on 2026-10-25. §12 is the dated record of what blueprint step 6 built (2026-10-26), and in places it differs from the design: for example, the backend image is `religiontexts-api:local`, and a `cli` service was added. The commands to use are kept in [backend/README](../../backend/README.md#commands).

> **Navigation note (2026-11-08).** §6, §7 and §9 now mark where the configuration as built differs from the design:
> - the connection string is one setting;
> - no secret files and no .NET user secrets are used.
>
> §13 records the M06 changes. They were deployed to the local stack on 2026-11-09 (§13). The approved constraints (§1) and the open questions OQ-49, OQ-50 and OQ-54 are unchanged.

## 1. Approved constraints

A summary only: each row is a short reminder, and the linked record is canonical, with its full wording, qualifications and rationale ([ARCHITECTURE_DECISIONS](ARCHITECTURE_DECISIONS.md) for architectural decisions, [DECISIONS](../DECISIONS.md) for the others). The sections below explain how this design applies them.

| Constraint | Decision |
|---|---|
| Docker and Docker Compose for the local environment | [A] [D-022](ARCHITECTURE_DECISIONS.md#d-022) |
| **One .NET application image for the backend.** The Blazor hosting arrangement is decided in M04 | [A] [D-092](ARCHITECTURE_DECISIONS.md#d-092) |
| **One separate PostgreSQL image with one data volume.** PostgreSQL is never packaged with the application | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083), [D-092](ARCHITECTURE_DECISIONS.md#d-092) |
| **One PostgreSQL database dedicated to ReligionTexts**, in its own container, with its data in a Docker volume | [A] [D-098](ARCHITECTURE_DECISIONS.md#d-098) |
| **The PostgreSQL deployment configuration belongs under `backend/`**; persistence code and migrations stay in `ReligionTexts.Infrastructure` | [A] [D-098](ARCHITECTURE_DECISIONS.md#d-098) |
| **pgvector is not required** by the application database of the initial public deployment. Which image is used is open | [A] [D-099](ARCHITECTURE_DECISIONS.md#d-099) · [O] [OQ-54](../OPEN_QUESTIONS.md#oq-54--postgresql-image-and-deployment-files-of-the-application-database) |
| The AI runtime and any vector storage belong to future **local AI processing** on the owner's computer, never to the initial public deployment | [A] [D-099](ARCHITECTURE_DECISIONS.md#d-099), [D-100](ARCHITECTURE_DECISIONS.md#d-100) |
| The application reaches PostgreSQL by Compose service name, never `localhost` | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083) |
| Source archives apart from the PostgreSQL data directory and never in the application image | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083), [D-034](ARCHITECTURE_DECISIONS.md#d-034) |
| Configuration from environment variables or secret files; no secrets in Git; health checks; startup ordering; internal network; minimal exposed ports | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083), [D-048](../DECISIONS.md#d-048) |
| A volume is not a backup; backups and recovery are planned | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083) |
| **A one-off migration process may use the existing application image**; no separate project or image. **No automatic migration during normal API startup** | [A] [D-092](ARCHITECTURE_DECISIONS.md#d-092) |
| Importers and background tasks run inside the monolith. External AI runtimes are tools, not ReligionTexts business services | [A] [D-092](ARCHITECTURE_DECISIONS.md#d-092) |
| No Kubernetes, Helm, message brokers, distributed caches or unnecessary infrastructure | [A] [D-083](ARCHITECTURE_DECISIONS.md#d-083), [D-092](ARCHITECTURE_DECISIONS.md#d-092), [D-035](ARCHITECTURE_DECISIONS.md#d-035) |

## 2. Service topology **[R] R-36**

```mermaid
flowchart LR
    Browser["Browser"]
    subgraph Host["Developer machine (Windows 11, Docker Desktop / WSL 2)"]
        subgraph Net["Compose network"]
            Api["api<br/>backend image: ASP.NET Core monolith<br/>+ background worker (from M08)"]
            Mig["migrate (one-off)<br/>same backend image, command: migrate"]
            Db[("postgres<br/>dedicated ReligionTexts database")]
            Ai["ai-runtime (M11, optional)<br/>local AI processing only"]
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
| `postgres` | A PostgreSQL image for the chosen major version. **Open (OQ-54):** a pgvector-bundled image (for example `pgvector/pgvector`, the blueprint baseline) or one without pgvector, since the application database does not need `vector` (D-099). **Tag and digest pinned in step 6** after checking that `pg_trgm` and `btree_gist` are available | The one application database, dedicated to ReligionTexts (D-098) | Not published by default; a development override may publish `127.0.0.1:5432` |
| `api` | **The backend image**, built from the four backend projects with a multi-stage Dockerfile | API, background worker (from M08), health endpoints | `127.0.0.1:<port>` |
| `migrate` | **The same backend image**, started with the `migrate` command | Applies pending migrations, then exits | None |
| Web | Decided in M04 (OQ-02): served as static files by `api`, or by a small static-file container. The owner-approved [M04A blueprint](M04_IMPLEMENTATION_BLUEPRINT.md) (§4–§5) uses `api` as the implementation baseline, with the static-file container as fallback | Frontend | `127.0.0.1:<port>` if separate |
| `ai-runtime` | Chosen in M11 (OQ-29) | Local inference for local AI processing on the owner's computer (D-100), internal only. Never part of the initial public deployment (D-099). How local processing is hosted is open (OQ-55) | None |

The diagram shows the local developer machine. `ai-runtime` appears there only as part of future local AI processing on the owner's computer (§11). The public deployment is described in §10.

The backend image contains only built application code. Corpora, source files, model weights and secrets are never copied into an image.

## 3. Images

- **Two images in Phase 1:** the published PostgreSQL image (used as is; which one is OQ-54) and the backend image. A web image only if M04 chooses separate static hosting; an AI runtime image only from M11, and only for local AI processing (D-100).
- **Backend image:** multi-stage build (SDK to build, ASP.NET Core runtime to run), non-root user, `.dockerignore` excluding `bin/`, `obj/`, `.env*`, `data/`, `corpora/` and other ignored folders (D-048).
- **Pinning:** base images by exact tag, and digest where practical. Upgrades are deliberate changes followed by a verification run.

## 4. Volumes and storage

| Data | Storage | Notes |
|---|---|---|
| PostgreSQL data directory | **Named volume `pgdata`** | Survives rebuilds and `docker compose down`. Not bind-mounted onto NTFS (performance and permission problems through the Windows file-sharing layer) |
| Original source files | A host directory outside the repository, or a separate volume, mounted into `api` | Content-addressed layout (TEXT_STORAGE_STRATEGY §10). Choice: **[O] OQ-49**. *As built (note of 2026-11-09; §12):* the gitignored folder `data/source-files` inside the repository (override `SOURCE_FILES_DIR`), mounted only into `cli`, not into `api`. This records the implementation; OQ-49 stays open |
| Backups | Host directory outside every volume and outside the Git working tree (or the gitignored `/backups/`) | §8 |
| AI model cache (M11) | Named volume of `ai-runtime` | Never in Git. Local AI processing only (D-100) |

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
- **As built (2026-11-08):** the steps above are implemented, with two differences:
  - the command is `docker compose --profile tools run --rm migrate` ([backend/README](../../backend/README.md#commands));
  - `migrate` and `api` use the same database role, because the owner and application roles of §7 are not built (OQ-50).

**Illustrative excerpt** (documentation only; names and values are placeholders). Since D-098 the Compose file lives under `backend/`, so its relative paths (build context, Dockerfile, secrets, `.env`) change. The exact file layout is set in blueprint step 6 ([§12.1](M04_IMPLEMENTATION_BLUEPRINT.md#121-implementation-notes)). The excerpt shows the design. The Compose file as built uses no Compose secrets and no `POSTGRES_PASSWORD_FILE` (§7, §12).

```yaml
services:
  postgres:
    image: <PostgreSQL image pinned in step 6 (OQ-54)>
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

The approved constraint is D-083's "configuration from environment variables or secret files" (§1). The first list below is the design. The second states what is built, which uses environment variables.

**Design [R] R-36.** Parts of it were not built; each item says which.
- **Sources:** `appsettings.json` (no secrets) → `appsettings.{Environment}.json` → environment variables → secret files. The design builds the connection string from parts (`Database__Host`, `Database__Name`, `Database__User`, password from a file). *Not built:* the secret files and the connection string from parts.
- **Secrets:** Compose secrets (files under `/run/secrets/`; the PostgreSQL image supports `POSTGRES_PASSWORD_FILE`) or a gitignored `.env`. `secrets/` and `.env` are already gitignored; a committed `.env.example` documents every variable (INF-09). .NET user secrets when running the API from the IDE. *Built:* only the gitignored `.env` and `.env.example`.
- **Validation:** missing or invalid configuration stops startup with a clear message (INF-09). *Built in M06* (below, and §13).
- **Database roles [O] OQ-50:** recommended an owner role (DDL) used only by `migrate`, and an application role (DML) used by `api`. *Not built.*

**As built (code as of 2026-11-08).** The full validation rules are in [backend/README](../../backend/README.md#configuration-and-its-validation).
- **Sources:** `appsettings.json`, `appsettings.{Environment}.json` and environment variables. The API also reads command-line arguments.
  - No secret-file source is used, and the Compose file uses no Compose secrets and no `*_FILE` variables.
  - No project has a user-secrets ID, so .NET user secrets are not read.
- **Connection string:** one setting, `ConnectionStrings:Main` (the environment variable `ConnectionStrings__Main`), which holds a complete Npgsql connection string.
  - In Docker, `backend/docker-compose.yml` sets it with `Host=postgres`, the database and role `religiontexts`, and the password from `POSTGRES_PASSWORD`.
  - Compose reads `POSTGRES_PASSWORD` from the gitignored `backend/.env`. The same variable sets the role's password when the PostgreSQL volume is first initialized.
  - `.env.example` lists the variables.
  - The store root is a separate setting, `SourceFiles:Root`, which the image sets to `/data/source-files`.
- **Validation (INF-09):** each mode checks the settings it needs before anything is composed, and reports problems by setting name, never by value. It was added in Bridge run 20261107-001 (tasks 002 and 003); on 2026-11-08 it is uncommitted and not deployed (§13).
- **Database roles:** one role, `religiontexts`, used by both `migrate` and `api`. OQ-50 stays open.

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

*Navigation note (2026-11-06):* these are the design-time steps. The commands to use, as built, are kept in [backend/README](../../backend/README.md#commands).

- First run: `docker compose build`, `docker compose up -d postgres`, `docker compose run --rm migrate`, `docker compose up -d`.
- IDE work: run `postgres` with the development override (`127.0.0.1:5432`), apply migrations with `dotnet run --project ReligionTexts.Api -- migrate` or `dotnet ef database update`, then run the API from the IDE with user secrets.
- Resetting the database (dropping volumes) is destructive and needs the owner's explicit approval.
- GPU access for an AI runtime through WSL 2 is checked in M11. It concerns local AI processing only (§11).

*As built (2026-11-08):*
- `docker-compose.dev.yml` publishes PostgreSQL on `127.0.0.1:${POSTGRES_DEV_PORT:-55432}`, not 5432.
- The API reads no .NET user secrets (§7). A host run needs `ConnectionStrings__Main` set through the sources of §7, normally an environment variable; `acquire` and `import` also need `SourceFiles__Root`.
- `dotnet run` has not been verified ([backend/README](../../backend/README.md#configuration-and-its-validation)).

## 10. Future public deployment **[A] D-099**

- **Target:** a **low-cost virtual machine in Europe**. No hosting provider is selected. No milestone or date is set; Phase 1 stays local-first and initially private (D-054).
- **It contains:** the ReligionTexts application; PostgreSQL with the published texts and their metadata; provenance, licensing, references and text-version information; published, prepared analysis results once those features exist; user data once Phase 2 accounts exist.
- **The initial public deployment does not require:** an AI inference runtime or a GPU; embeddings or vector indexes; pgvector; a continuously available connection to the owner's home computer. So `ai-runtime` and the AI model cache (§2, §4) are not part of it.
- **Same images, different configuration.** It keeps the backend image and a PostgreSQL service in its own container with a data volume (D-083, D-098). The earlier note about a managed PostgreSQL "that offers pgvector" no longer applies, because pgvector is not required. Which PostgreSQL image is used is OQ-54.
- **Migrations** are a reviewed release step after a backup.
- **TLS and a reverse proxy** are added for any non-local exposure. The deployment profile switches to `Public`, which changes rights verdicts (PROVENANCE_AND_RIGHTS §9).
- **Scaling:** if background work hurts API responsiveness, the first step is running the same backend image a second time in a worker mode against the same database. That is a deployment change, not a new project, and it needs a decision record. AI work does not run on the public server (D-100). Kubernetes, Helm, brokers and distributed caches stay excluded (D-092).

## 11. Future local AI processing **[A] D-100** (direction only)

- AI preparation and analysis run **separately on the owner's local computer**, as background or batch work. That is where `ai-runtime`, the model cache and GPU access (§9) belong.
- Local processing may eventually use **its own storage** for embeddings, intermediate results, job state and model metadata. The technology, the structure and how local processing is hosted are **open (OQ-55)**.
- Prepared results are eventually **published to the public ReligionTexts database**. The publication protocol is **open (OQ-56)**.
- **Not designed here, and not created at the current stage:** a publication protocol, a synchronization system, a local AI database, vector storage, a worker framework or additional services. Any later choice needs its own decision record (D-035, D-081, D-085, D-092).
- *Dated note (2026-12-24, [D-127](ARCHITECTURE_DECISIONS.md#d-127); implemented in source, not applied):* the M11 results get their storage in the application database (schemas `processing`, `embeddings`, `semantics`; vectors as `real[]`, so the `postgres:18` image without pgvector stays sufficient). No container, image or Compose service is added. The stand and later the main site switch their reader by configuration only (`ConnectionStrings__Analysis` removed), under [M12_1_MIGRATION_RUNBOOK](../M12_1_MIGRATION_RUNBOOK.md); the separate M11 analysis container keeps running until then.

## 12. As implemented in M04 (2026-10-26)

Blueprint step 6 was built in Bridge run 20261026-001. Details are in [M04_IMPLEMENTATION_BLUEPRINT §14.6](M04_IMPLEMENTATION_BLUEPRINT.md#146-docker-commands-and-locations). This section records how the implementation applies R-36; it adds no decision.

- **Files under `backend/` (D-098):**
  - `docker-compose.yml`: project name `religiontexts`;
  - `docker-compose.dev.yml`: PostgreSQL on `127.0.0.1:${POSTGRES_DEV_PORT:-55432}`;
  - `Dockerfile` and `Dockerfile.dockerignore`: build context is the repository root, with an allowlist of `backend/`, `frontend/`, `nuget.config` and the root props files;
  - `.env.example`. The real `backend/.env` is gitignored.
- **Services:**
  - `postgres`: the official `postgres:18` image, pinned by digest (PostgreSQL 18.6; OQ-54 annotated). Volume `pgdata` (`religiontexts_pgdata`) at `/var/lib/postgresql`; `pg_isready` health check; no host port. `pg_trgm` 1.6 and `btree_gist` 1.8 are available and not installed; `vector` is absent (D-099).
  - `api`: the backend image (`religiontexts-api:local`), which serves the API and the Blazor app on `127.0.0.1:${API_PORT:-8080}`. It runs as a non-root user and has a health check through the image's `probe` verb.
  - `migrate` and `cli`: the same image under profile `tools`. Only `cli` mounts the original-file store (`${SOURCE_FILES_DIR:-../data/source-files}` → `/data/source-files`).
- **Migrations:** applied only by `docker compose --profile tools run --rm migrate`. The API never migrates. `/health/ready` answers 503 with the pending migrations until they are applied. This was observed on a fresh disposable database.
- **Verified on 2026-10-26:**
  - services healthy;
  - data kept across `docker compose down` and `up` (without `-v`);
  - a fresh-database migration in a disposable Compose project (`religiontexts-verify`), removed afterwards.
- **Not built:** backups and a restore drill (§8), separate DDL and DML roles (OQ-50), HTTPS. None of them is needed for local, loopback-only use.

## 13. M06 changes (2026-11-08; deployed locally on 2026-11-09)

Bridge run 20261107-001 added configuration validation and structured logging to the backend. It changed no Compose file, Dockerfile, image name, service, port or volume. This section records what was built and checked; it adds no decision. Details and evidence: [M06_ACCEPTANCE_REPORT](../M06_ACCEPTANCE_REPORT.md).

- **At run time, once deployed:**
  - each mode validates its configuration before it starts (§7);
  - in the image (Production), the Api's log records on the console are JSON, one object per line, with request and command correlation ([backend/README](../../backend/README.md#logging-and-correlation)).
- **Reading those records through Docker.**
  - `docker compose logs api` adds Docker Compose's own presentation: a prefix naming the container on every line, and possibly colour.
  - To read the records as JSON lines, use `docker compose logs --no-color --no-log-prefix api`.
  - Not every line of the container's output is an application JSON record. For example, the plain-text `Configuration error: …` lines are written to standard error before logging starts.
- **Verified on separate images** built from the same source ([M06_ACCEPTANCE_REPORT §2](../M06_ACCEPTANCE_REPORT.md#2-tested-source-state-and-images)), in disposable Compose projects:
  - `religiontexts-api:verify-t006-20261108` in `religiontexts-t006v`;
  - `religiontexts-api:verify-t006-20261108-final` in `religiontexts-t007v`.

  Both used the shipped `backend/docker-compose.yml`, with an override outside the repository for the image tag, the port and a dummy password. The checks:
  - **In both projects:** readiness answered 503 for the pending migration; `migrate` ran; readiness answered 200; a second `migrate` had nothing to apply.
  - **In `religiontexts-t006v`:** readiness 503 with the database stopped, and persistence across a restart.
- **Until 2026-11-08 not deployed.** On that date the live stack (`religiontexts`) still ran the image `religiontexts-api:local` of 2026-11-05.
- **Local deployment, 2026-11-09** (Bridge run 20261109-002, task 002, under the owner's request in that run to complete the closeout). Details and evidence are in [M06_ACCEPTANCE_REPORT §10.4](../M06_ACCEPTANCE_REPORT.md#104-deployment-status).
  - The image was rebuilt with `docker compose build api` from the M06 changes plus the localization cleanup of Bridge run 20261109-001. It used the pinned base images and no `--pull`. Its package inputs equal the verification image's, and the restore step came from the build cache. It is tagged `religiontexts-api:local` and `religiontexts-api:m06-20261109`.
  - Only `api` was recreated, with `docker compose up -d --no-deps --no-build api` and the same Compose file. The `postgres` container, its volume `religiontexts_pgdata` and the source store were not touched, and no migration, import, acquisition or rights command ran.
  - Worker checks on the live stack afterwards:
    - liveness and readiness 200, with all migrations applied;
    - `scripts/smoke.ps1` without `-Import`: 29/29, all 879 verses identical to the source;
    - the database fingerprints unchanged, with no new import run;
    - the browser in en, uk and ru;
    - JSON log lines, with the `traceId` of a 400 and of a 404 each matching one request record.
  - The previous image is kept as `religiontexts-api:rollback-m05-20261105`. To roll back: `docker tag religiontexts-api:rollback-m05-20261105 religiontexts-api:local`, then `docker compose up -d --no-deps --no-build --force-recreate api` in `backend/`.
- **M07-A, deployed locally on 2026-11-12** (Bridge run 20261110-001, task 002, under the owner's authorization of the local rollout). It is recorded here because the [deployment plan](../M07A_DEPLOYMENT_PLAN.md)'s step 8 asks for it. It changed no Compose file, Dockerfile, `.env`, service, port or volume. Details and evidence: [M07_PROGRESS](../M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12).
  - **Image.** The reviewed image `sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7` was promoted by ID, not rebuilt. It is tagged `religiontexts-api:local`, `religiontexts-api:m07a-20261110` and `religiontexts-api:verify-m07a-r1-20261110`.
  - **Rollback tag.** M06 (`sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`) is kept as `religiontexts-api:rollback-m06-20261109`, and `m06-20261109` is unchanged.
  - **Order.** `migrate` applied only `CatalogueTraditions`, then `catalogue traditions` and `catalogue associations` ran, then only `api` was recreated with `up -d --no-deps --no-build --force-recreate --wait api`.
  - **PostgreSQL.** The `postgres` container, its volume `religiontexts_pgdata` and the source store were not touched. No `down`, `build`, import, acquisition or rights command ran.
  - **Backup.** Before the change, a `pg_dump` of the live database was restored in a disposable project and compared there. This one-off backup is not the backup procedure and restore drill of §8, which stay unbuilt.
  - **Worker checks on the live stack afterwards:**
    - readiness 200, with all migrations applied;
    - the original tables' fingerprints unchanged;
    - `scripts/smoke.ps1` without `-Import`: 42/42;
    - the browser in en, uk and ru: 70/70;
    - no API log record at Error or Critical level.
  - **To roll back to M06 (API only).** Run the plan's *api-rollback* block ([M07A_DEPLOYMENT_PLAN §6](../M07A_DEPLOYMENT_PLAN.md#6-failure-states-and-recovery)). In short: `docker tag religiontexts-api:rollback-m06-20261109 religiontexts-api:local`, then `docker compose up -d --no-deps --no-build --force-recreate --wait api` in `backend/`. The new tables and rows stay, and M06 ignores them. A database restore is not part of any rollback and would need its own decision.
- **M07-B and M07-C, deployed locally on 2026-11-13** (Bridge run 20261113-002, task 001, under the owner's authorization of the closeout), from [M07BC_DEPLOYMENT_RUNBOOK](../M07BC_DEPLOYMENT_RUNBOOK.md). It changed no Compose file, Dockerfile, `.env`, service, port or volume. Details and evidence: [M07_PROGRESS §7](../M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002).
  - **Image.** The reviewed image `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4` was promoted by ID, not rebuilt. It is tagged `religiontexts-api:local`, `religiontexts-api:m07bc-20261113` and `religiontexts-api:verify-m07c-20261113`.
  - **Rollback tag.** M07-A (`sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`) is kept as `religiontexts-api:rollback-m07a-20261113`, and `m07a-20261110` is unchanged.
  - **Order.** `migrate` applied only `CatalogueCollections` and `CatalogueReferenceSchemes`. Then `catalogue collections`, `catalogue schemes` and `catalogue locators` ran. Then only `api` was recreated, with `up -d --no-deps --no-build --force-recreate --wait api`.
  - **PostgreSQL.** The `postgres` container, its volume `religiontexts_pgdata` and the source store were not touched. No `down`, `build`, import, acquisition or rights command ran.
  - **Backup.** Before the change, a `pg_dump` of the live database was restored in a disposable project and compared there. The same dump was then upgraded in a second disposable project, which rehearsed the live order and the API-only rollback. This one-off backup is not the backup procedure and restore drill of §8, which stay unbuilt.
  - **Worker checks on the live stack afterwards:**
    - readiness 200;
    - the original tables' fingerprints and the M07-A rows unchanged;
    - `scripts/smoke.ps1` without `-Import`: 66/66;
    - the browser in en, uk and ru: 241/241;
    - no API log record at Warning, Error or Critical level.
  - **To roll back to M07-A (API only).** Run the runbook's *api-rollback* block ([M07BC_DEPLOYMENT_RUNBOOK §6](../M07BC_DEPLOYMENT_RUNBOOK.md#6-failure-states-and-recovery)). In short: `docker tag religiontexts-api:rollback-m07a-20261113 religiontexts-api:local`, then `docker compose up -d --no-deps --no-build --force-recreate --wait api` in `backend/`. The B/C tables and rows stay, and M07-A ignores them. A database restore is not part of any rollback.
- **Still not built:** secret files (§7), separate DDL and DML roles (OQ-50), backups and a restore drill (§8), and HTTPS. OQ-49 and OQ-54 stay open.
