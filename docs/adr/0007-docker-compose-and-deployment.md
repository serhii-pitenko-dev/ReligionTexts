# ADR 0007: Docker Compose locally, a small public server later

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-022, D-035, D-054, D-083, D-092, D-099; also records OQ-54

## Context
The project is a personal research tool first, with the path to more users kept open (D-054). Application and data need independent lifecycles and a simple, safe local operation (D-083). Public serving must not depend on AI hardware or on the owner's computer (D-099).

## Decision
- Docker Compose provides the local environment. Phase 1 is local and private.
- Two images: one for the backend, which also serves the UI, and one for PostgreSQL. PostgreSQL is never packaged with the application.
- PostgreSQL data lives in a persistent volume. A volume is not a backup. Source archives stay out of the data directory and the application image.
- Configuration is environment-specific. No passwords in the repository; health checks, startup order, minimal exposed ports.
- Migrations run explicitly as a one-off process from the backend image, never at normal API startup.
- No Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector database, Kubernetes or microservices in the MVP without a documented, concrete requirement.
- The later public deployment is a low-cost virtual machine in Europe with the application, PostgreSQL and prepared results. It needs no AI runtime, GPU, embeddings, pgvector or connection to the owner's computer. No provider or date is set.
- **Image and files (OQ-54, confirmed by the owner on 2026-12-24):** the official `postgres:18` image, pinned by digest, and the deployment files in `backend/`.

## Rejected alternatives
- **A separate image for migrations**: the backend image can run them (D-092).
- **A PostgreSQL image with pgvector for the application database**: not needed since D-099.

## Consequences
- The API reports "not ready" while a migration is pending, instead of applying it.
- Backup and restore are steps of their own (`scripts/backup/`).
- `migrate` and `api` use the same database role. Separate roles stay open (OQ-50).
- How prepared results reach the public server is not decided (OQ-56).
