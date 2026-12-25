# Feature queue

The plan: order of features and their dependencies. This table is the only place where dependencies are recorded. It changes only when the plan changes. Workflow: [SKILL.md](../.claude/skills/architect/SKILL.md#flow).

- Order in the table is the order of work. A feature starts only when its spec is approved and the features in "Depends on" are `done`.
- No status here, except `proposed` for a feature whose place the owner has not confirmed. Status is derived: no `specs/<feature>/` folder means planned; otherwise `status` in `spec.md`, `stage` and `status` in `state.md`.
- Order of the owner (2026-12-25): 0002, then 0011, then the project folder and the GitHub repository are renamed (a step of the owner, not a feature), all before the next release.

| Id | Name | Depends on | Open owner decisions |
|---|---|---|---|
| 0001 | Rename to Religious Texts in the code: solution, projects, namespaces, UI texts, current documents. Database, role, volume and Compose project keep their names. Pilot of the workflow | | Folder and GitHub repository are renamed by the owner |
| 0002 | Test foundation: wider unit and integration tests, useful checks from `data/verification` ported, analyzers | 0001 | |
| 0011 | Restore check accepts the known parentheses difference: an M10 backup restores completely, but the scripts report a failure | 0001, 0002 | |
| 0008 | Block TRUNCATE on published text: `TRUNCATE ... CASCADE` on `segment` or `text_version_revision` bypasses the row triggers. **Proposed**, order to be confirmed | 0002 | O-1 |
| 0010 | Import retries follow D-144: an unknown error stops the import instead of being retried. **Proposed**, order to be confirmed | 0002 | |
| 0009 | Move to .NET 11. **Proposed**, place to be confirmed | 0002 | |
| 0012 | Header focus and skip link on narrow screens: two small older defects. **Proposed**, order to be confirmed | 0002 | |
| 0013 | Two small input checks: search refuses a NUL character (U+0000) with a validation answer instead of a database error; a return address with dot segments is dropped. **Proposed**, order to be confirmed | 0002 | |
| 0014 | Gaps of three approved requirements (INF-09, INF-10, INF-11): optional settings documented, one full check for secrets, AI availability reported, job number in the error log of the import worker. **Proposed**, order to be confirmed | 0002 | |
| 0003 | Similar passages (M11) and the unified database (M12.1): acceptance, transfer, release. [Draft spec](0003-similar-passages-unified-database/spec.md); the [runbook](../docs/M12_1_MIGRATION_RUNBOOK.md) must not be executed as written | 0002, 0011 | N1, N2, N3, N4, N5; OQ-56 |
| 0004 | Local executor for long analysis runs (D-135, D-136) | 0003 | O-3 |
| 0005 | Speaker determination and its verification (D-128) | 0004 | O-2 |
| 0006 | Context analysis with two models, and reconciliation (D-129, D-132) | 0005 | O-2, O-3 |
| 0007 | Normal and research modes of the site (D-133, D-134) | 0006 | |

## Open owner decisions

Until one is decided the strict reading applies: no use without a recorded permission. Do not resolve them in a spec or in code.

| Id | Blocks | What the owner must decide |
|---|---|---|
| O-1 | 0008 | Whether TRUNCATE protection comes directly after 0002 |
| O-2 | 0005, 0006 | D-128 and D-132 give a cloud model a fixed step, but D-131 needs a cloud permission per source and none exists, and D-018 says paid cloud AI is never mandatory: which sources may be sent to which service, and what happens without the cloud step |
| O-3 | 0004 (real runs), 0006 | D-129 and D-130 aim at all 3,779 verses, but LLM inference is permitted only for the finished pilots (D-124, D-125, D-126) and D-130 authorizes no computation: permission for the full corpus, by model and use |
| N1 | 0003 | D-121 covers embeddings only: which permission covers the NLI judgments of M11 ([OQ-58](../docs/OPEN_QUESTIONS.md#oq-58--which-use-authorizes-the-m11-nli-results)) |
| N2 | 0003 (main site) | D-121 is recorded on the stand but not in the main database: whether and when to record it there ([OQ-59](../docs/OPEN_QUESTIONS.md#oq-59--recording-d-121-on-the-main-database)) |
| N3 | 0003 | Approval of the release itself: the new image on the stand, later on the main site |
| N4 | 0003 | When the separate M11 store is retired (D-122, D-127; [OQ-62](../docs/OPEN_QUESTIONS.md#oq-62--retiring-the-separate-m11-store)) |
| N5 | 0003 | D-123 approved a read-only role for reading analysis results, the unified reader uses the normal connection: whether that is accepted or a read-only role is added ([OQ-61](../docs/OPEN_QUESTIONS.md#oq-61--a-read-only-role-for-the-analysis-reader)) |

## Notes for the specs

Scope and criteria that the old roadmap held for 0004 to 0007 and the later goals: [material.md](material.md).

- **D-004** (pgvector preferred) is unclear since D-127 stores vectors without it: [OQ-60](../docs/OPEN_QUESTIONS.md#oq-60--pgvector-in-the-unified-database), needed by 0004.
- **0009:** the owner decided the move on 2026-12-24 (ADR 0001). Checked that day: .NET 11.0.1 is current; .NET 10 (LTS) and .NET 11 (STS) both end support on 2028-11-14 (dotnet/core `releases-index.json`). Stable on nuget.org: Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0, EFCore.NamingConventions 11.0.0, EF Core 11.0.1. MudBlazor is at 9.17.0; whether it fits .NET 11 is not checked. The spec has to cover the breaking changes of EF Core 11, unchanged migration SQL and model snapshot, the Docker images, and the rule of one servicing release in `backend/README.md`.
- **0004:** the number of retries and the exact error classes of [D-144](../docs/DECISIONS.md#d-144) are open and belong into this spec.
- **0010** (seen in the code on 2026-12-24, not changed): `backend/ReligiousTexts.Application/Ingestion/Jobs/ImportJobFailure.cs` treats an unknown exception as retryable (line 36), and an unknown database error too (line 57). D-144 treats both as systemic. The retry of a unique violation (line 51) is deliberate: two imports can create the same work. The spec decides whether it stays.
  - Found by the review of 0002, for the same spec to decide: a repeated import answers "unchanged" without checking the stored file (`ImportAttempt.cs`, `FindSameInputAsync` runs before `VerifyStoredFileAsync`); the parts an adapter leaves out are written to the message of the job, while the contract in `IUsfxSourceAdapter.cs` names the message of the import run.
- **0011** (the owner separated it from 0001 on 2026-12-24; findings SR-1 and SR-2 of the [review of 0001](0001-religious-texts/reports/spec-review.md)):
  - `scripts/backup/restore.sh` fails first, `verify-restore.sh` makes the same comparison twice more; all three need the same rule.
  - Exactly one difference is known, a pair of hashes in one line of the fingerprint: [releases.md §3](../docs/releases.md#known-failure-message-for-post). Everything else must still fail, also next to the known difference.
  - It can be reproduced and tested without corpus data: migrate an empty database to M10, dump and restore it.
  - From 0002 it uses the test support: a database at a named migration, an SQL script inside the container, container id, role and database name for the backup scripts, and a second empty database.
  - Also found by the reviews of 0001: the fingerprint does not see a disabled trigger, and there is no tried procedure for switching the site to a restored database.
  - Open for its spec: whether it may be tried on the real backup, and whether the switch procedure belongs to it.
- **0012** (seen in the browser checks of 0001 on 2026-12-25, both older than the rename, [review 2](0001-religious-texts/reports/review-2.md)), `frontend/ReligiousTexts.Web/wwwroot/css/app.css`:
  - In Russian at 320 px the skip link wraps to two lines (68 px high) and is hidden by only 48 px, so without focus it covers the top 20 px of the header.
  - From 320 to 360 px the top of the focus ring in the header is cut: 5 px at the search and theme buttons, 3 px at the wordmark and the language button. At 768 px it is whole; the widths between were not measured.
- **0013** (tried on 2026-12-25 for 0002, below the HTTP layer): exact search with U+0000 in the query, and the `tradition` filter with it (tried in exact mode), end in PostgreSQL error 22021. Over HTTP this would be status 500, not tried. Phrase and full-text search answer normally. No text is damaged or shown. A lone surrogate in exact search fails too, in the encoder; whether HTTP can deliver one, and the `work` filter and the reference search, were not checked. Return address (found by the review of 0002, read in the code): `WitnessFormat.SafeBack` accepts `read/../1`, which the browser resolves to an address of this site outside the reader. It cannot lead to another site. It is the known gap of SEC-03, approved on 2026-12-25.
- **0014** (seen in the code on 2026-12-25; the requirements were approved that day, [REQUIREMENTS §29](../docs/REQUIREMENTS.md#29-review-notes-four-requirements-approved-2026-12-25)):
  - INF-09: `backend/.env.example` does not name the optional settings of the app: `ConnectionStrings:Analysis`, `SourceFiles:Root` and the section `ImportJobs` with `Worker:Enabled`. The Compose file does not pass them on from `.env`, so the spec decides where they are documented.
  - INF-09: no record of a check that all files and the whole history are free of secrets. One such check, its result recorded without the values found.
  - INF-10: `/health/ready` covers the database only; nothing reports whether an AI runtime can be reached. The site needs none, so the spec decides what is reported while no feature uses one.
  - INF-11: the entry `ImportWorkerError` in `backend/ReligiousTexts.Api/Background/ImportJobWorker.cs` has only the type of the error, not the job, also when a job was already claimed.

## Later goals

The owner's order after M12 (planning revision of 2026-11-27). These are names of goals, not features; each becomes one or more features when it is planned (D-145). Scope and criteria: [material.md](material.md#later-goals).

1. M13 comparative research
2. M14 AI Research Assistant
3. M15 Hindu corpus expansion, Hinduism only
4. M16 accounts and preference sync
5. M17 UI test automation

Deferred: Judaism, and the biblical and Qumran expansion that was grouped with it.
