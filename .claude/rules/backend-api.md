---
paths:
  - "backend/ReligiousTexts.Api/**"
  - "backend/Dockerfile"
  - "backend/docker-compose*.yml"
---
# Api, host and deployment

- Composition root: endpoints, Problem Details, DI, configuration, health checks, command-line verbs. References Application, Infrastructure and Web; Web only to serve its static files, Api code uses no Web type (D-087).
- Endpoints send requests through `IMediator` in the HTTP request scope. Verbs and jobs create a scope first, never the root provider.
- The API is bound to the loopback interface: serving a text is private reading, not public display (D-094, D-103).
- The API never migrates on startup (D-092) and needs no AI runtime or GPU (D-099).
- **Containers (D-083, D-092):** one backend image, PostgreSQL in its own container, deployment files under `backend/` (D-098). The Compose project `religiontexts` is the running site: do not start, stop, rebuild or migrate it. A trial uses its own project name, image tag and ports.
- Configuration errors name the setting, never its value. No secret or personal data in logs.
- `Curation/` holds rights and source records: read `.claude/rules/rights-import.md` before changing it.
- Packages: versions only in `Directory.Packages.props`; a new package is named in the plan and passes the package checks in `backend/README.md`.
