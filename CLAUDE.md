# Religious Texts

Evidence-first platform for comparing religious texts. Non-commercial, local, private.
Context of the main session. Subagents do not get this file; their rules are in `.claude/agents/<role>.md`.
Keep under 5,000 characters.

**First step of every task: read [.claude/policy.md](.claude/policy.md), before any other file, command or external request.** It holds the rules on source texts, rights, fabrication, AI labelling and releases.

## Workflow
- Features go through the [development workflow](.claude/skills/architect/SKILL.md#flow): `/architect` for new ones, `/architect <id>` to resume one. Roles: architect (main session), implementer, tester, reviewer.
- Order and open owner decisions: [specs/queue.md](specs/queue.md). One folder per feature in `specs/`.
- Only the owner approves specs and decisions. An approved `spec.md` is read-only; the spec is the source of truth for behaviour.
- Work outside a feature (a fix of a document, a question): one task at a time, the area rules apply, build and tests before "done", report what was really run.
- Commit when the task asks for it, after a look at the staged files. Push and merge into `main` only on the owner's word.

## Stack
- .NET 10, ASP.NET Core, modular monolith in five layer projects, CQRS with an own small Mediator (never MediatR), EF Core with Npgsql.
- PostgreSQL 18, one database and one `AppDbContext`; Full-Text Search (`pg_trgm` is decided, not enabled).
- Blazor WebAssembly with MudBlazor, UI in en, uk and ru, served by the Api.
- Analysis models run locally; the site needs no AI runtime.
- MSTest on Microsoft.Testing.Platform, Testcontainers. Docker Compose for the running site.

## Repository map
- `backend/ReligiousTexts.Domain`, `.Application`, `.Infrastructure`, `.Api`; `frontend/ReligiousTexts.Web`. Business areas are folders, not projects. A sixth production project needs the owner.
- `tests/`: `ReligiousTexts.UnitTests`, `ReligiousTexts.IntegrationTests` (needs Docker). `scripts/`: smoke checks, backup, M11 transfer. `engineering/check-references.ps1`: allowed project references.
- `backend/ReligiousTexts.Api/Curation/`: curated source and rights records. `data/` (git-ignored): source packages and evidence.
- `.claude/rules/`: rules by area, loaded with matching files; read the one you need before the first write.
- `.review/` (git-ignored): file exchange with the external reviewer Codex, by [this scheme](.claude/skills/architect/stages/spec-review.md#transport). Its answers are never an approval.
- `docs/`, search first, never read the long ones whole:
  - structure: `architecture/overview.md`; terms: `architecture/glossary.md` (both short)
  - decisions: `adr/`, `DECISIONS.md` (index of all D-IDs, rights)
  - what runs, rollback, known limits: `releases.md`
  - backlog and open points: `REQUIREMENTS.md`, `OPEN_QUESTIONS.md`; UI: `UI_UX_GUIDELINES.md`, `TERMINOLOGY.md`; the rest: `README.md`
  - `history/`: archive of M01 to M12, never a rule or a plan. Code comments name its files ("DOMAIN_MODEL §5.2"); search there only for such a reference or an old D-ID record
  - `review-log.md`: critical errors found by external reviews
- `backend/README.md`, `frontend/README.md`: how things are built and run; open the section you need.

## Commands
```
dotnet build ReligiousTexts.sln
dotnet test --project tests/ReligiousTexts.UnitTests
dotnet test --solution ReligiousTexts.sln
pwsh -NoProfile -File engineering/check-references.ps1
```

## Invariants
- Source text is never changed; derived data is separate and points to its segments.
- No use of a source without a recorded permission for that use.
- The running site (Compose project `religiontexts`, image `religiontexts-api:local`) is not a test environment.
- Every visible string exists in en, uk and ru.
- Simple code: no abstraction, folder, table or job before a feature needs it.
- Code, comments, documents and commits in English. The only repository is `origin` on GitHub (D-048).
