# M08 first increment: design and verification

**Written:** 2026-11-16 by the worker (Claude Code), Bridge run 20261116-001, task 001; reworked in task 002 after the independent review REVIEW-001 (§5); the second increment (Bridge run 20261116-002, 2026-11-17) is §6; its task 002 (the Buddhist corpus under D-107 and the research panel) is §7; the witness transcription pilot under D-108 (Bridge run 20261120-001, task 001, 2026-11-20) is §8; its extension to all of John under D-109 (Bridge run 20261120-002, task 001, 2026-11-20) is §9; the proposed release scope, research gaps, backup and restore and the storage errata (Bridge run 20261120-003, task 001, 2026-11-20) are §10 · Related: [M08_FIRST_BATCH](M08_FIRST_BATCH.md) · [M08_PROGRESS](M08_PROGRESS.md) · [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md) · [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) · [M08_HANDOFF](M08_HANDOFF.md) · [backend/README](../backend/README.md#durable-imports-and-the-first-corpus-batch-m08-run-20261116-001)

**Status of the first increment: implemented and tested in isolation; reworked after REVIEW-001 (task 002, §5); awaiting independent review.** **Second increment (§6, run 20261116-002): the first real batch (4 works, 6 versions), character counts and reference alignment, verified in isolation on one final image; the Buddhist corpus blocked on an owner decision; awaiting the owner's review.** **Task 002 of that run (§7): the Buddhist corpus authorized by D-107 (the VRI Pali Dhammapada and Project Gutenberg eBook #2017, local storage and private reading only) and the research panel's alignment states, verified in isolation on one final image; awaiting the owner's review.** In §6, the Part B block (§6.5) and the first limit of §6.6 are superseded by §7. **Run 20261120-001, task 001 (§8): the witness transcription pilot authorized by D-108 (four CNTR transcriptions of John 7:52–8:12, local storage and private reading only), verified in isolation on one final image; awaiting the owner's review.** **Run 20261120-002 (§9): the same four witnesses over all of John under D-109, verified in isolation.** **Run 20261120-003 (§10): the release scope proposed to the owner (not approved), the research gaps listed, a backup and restore run once in isolation (PASS), and an errata to run 002's storage report; no code change.** M08 is not complete.
- Not deployed: the live stack (port 8080) and the owner's preview (port 18552) were only read.
- Not committed or pushed.
- The first increment adds no dataset authorization. Only the John import from eBible `russyn` is authorized ([D-102](DECISIONS.md#d-102), [D-103](DECISIONS.md#d-103)). *(Wording of 2026-11-16; D-106 to D-109 authorized more later, §10.1.)* The second increment works under [D-106](DECISIONS.md#d-106) (local storage and private reading of the named batch).

Evidence (gitignored): `data/verification/20261116-001/`. The Russian reports are `task001-report.md` and `task002/report.md` in that folder. The second increment's evidence is in `data/verification/20261116-002/` (§6).

## 1. Scope of the increment

**Goal (owner-approved goal of run 20261116-001):** choose a first corpus batch, prepare its imports, and make imports idempotent and recoverable.

**In this increment:**
- the first-batch manifest and its readiness report ([M08_FIRST_BATCH](M08_FIRST_BATCH.md));
- durable import jobs: a job table, leases with fencing, heartbeats, bounded retries, cancellation, time limits, checkpointed writing and recovery of interrupted attempts;
- idempotent re-import: one input means one revision, whatever the number of runs, workers or crashes;
- held revisions: a new input never replaces the published revision by itself. Only an explicit owner decision (`import publish` or `import reject`) does;
- changed source packages: recorded as a new dataset version, with the earlier version and its file kept;
- bounded retries of transient download failures;
- a dry run (`import validate`);
- *(task 002)* segment locators recorded with every publication, in the publication's transaction (§5.2);
- *(task 002)* adapter version 2 of `ebible-usfx`: paragraph starts inside chapters kept as segment markup, for Mark and Matthew (§5.2);
- *(task 002)* curated source records, rights evaluations and pending profiles for `engwebp` and `ukr1871`, without any authorization (§5.2).

**Not in this increment:**
- other adapters;
- witnesses and physical locators (IMP-11), attestation and parallels;
- alignment and character counts;
- M09 or later work, and AI;
- any new dataset authorization, and any live change.

**M08 acceptance criteria ([ROADMAP](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1)) after this increment:**

| # | Criterion | State |
|---|---|---|
| 1 | The initial corpus is imported end to end | **Not met.** Only John is authorized. The other entries of the first batch wait for owner decisions ([M08_FIRST_BATCH §3](M08_FIRST_BATCH.md#3-what-each-entry-needs)) |
| 2 | A text without a rights evaluation is refused | Unchanged from M04. Checked again: a revoked LocalStorage authorization refuses the import before writing, and also at publication after the content was written (§3.5, S10) |
| 3 | Re-importing is idempotent and identifiers stay stable | **Verified in isolation** (§3.2–§3.6) |
| 4 | A restart during an import is recovered | **Verified in isolation:** process kill, frozen worker, database crash, terminated session, time limit (§3.5); a lost commit response with the process alive, and the hosted worker as the Compose `api` service killed and restarted (§5.4) |
| 5 | Stored file hashes verify | **Verified in isolation:** a corrupted stored package is refused before anything is written (§3.5, S8) |
| 6 | Backup and restore have been run once | Not part of this increment. The read-only `pg_dump` of live and its restores into isolated copies served the verification only; they are not the backup procedure |

*This table is the state after the first increment (2026-11-16) and keeps that wording. The current state of the six criteria and of the scope items is in [§10.4](#104-m08-acceptance-matrix-after-run-20261120-003).*

## 2. Design

### 2.1 Input and idempotency

An import's input is the canonical configuration JSON of [`ImportInput.Configuration`](../backend/ReligionTexts.Application/Ingestion/ImportInput.cs). It names:
- the profile, the adapter and its version, and the content digest method;
- the book code and source book title, the work, the publication, the text version, the language and the segment key prefix;
- the dataset version and the stored file's SHA-256.

Fields and order are the M04 ones. The configuration stored with the published John revision therefore compares equal, and a repeat import of live John stays `Unchanged`. The scope authorization and the expected coverage are checks, not input.

The job's **idempotency key** is the SHA-256 of that JSON in compact form. A changed profile, adapter version, dataset version or file is a different input.

### 2.2 Tables (migration `20261116113613_ImportJobs`)

| Object | Purpose |
|---|---|
| `import_job` | One import request. It holds:<ul><li>status (`queued`, `running`, `succeeded`, `failed`, `cancelled`), outcome (`published`, `unchanged`, `held`) and phase (`queued` … `done`);</li><li>attempts and maximum attempts, and the time of the next attempt;</li><li>the lease (owner, token, expiry);</li><li>the cancel request, the progress (segments written of total) and the revision;</li><li>the last error and its kind;</li><li>the idempotency key, the configuration and who requested it.</li></ul>Check constraints tie the columns together; for example, a lease exists exactly while the job runs. A partial unique index allows **one active job per profile** |
| `import_job_event` | Append-only history:<ul><li>`enqueued`, `claimed`, `reclaimed`, `checkpoint`;</li><li>`partial_discarded`, `recovered`, `retry_scheduled`;</li><li>`cancel_requested`, `cancelled`, `lease_lost`;</li><li>`succeeded`, `failed`.</li></ul> |
| `import_run` | Gains `import_job_id` and `attempt` (unique together): one run per attempt |
| `text_version_revision` | Gains:<ul><li>the statuses `superseded` and `discarded`;</li><li>`superseded_at`;</li><li>`supersedes_revision_id`, with a composite foreign key to a revision of the same text version;</li><li>`publication_decision` and `discard_reason`.</li></ul>The checks are adjusted accordingly |
| Trigger function `ensure_revision_not_published` | Published, superseded and discarded revisions can neither change nor be deleted. The one exception is published → superseded, where only `status` and `superseded_at` may change (compared as `to_jsonb(NEW) - 'status' - 'superseded_at' = to_jsonb(OLD) - …`) |

Everything else is additive.

**`Down`:** restores the M04 trigger function and drops the new objects. It is valid only while no revision is superseded or discarded and no job exists; otherwise, restore the pre-upgrade backup. `Down` was not run.

### 2.3 Leases and fencing (`ImportJobLeases`)

- **Claim.** One statement with `FOR UPDATE SKIP LOCKED` on the database clock. It claims either a due queued job or a running job whose lease expired (`reclaimed`). Each attempt gets a new lease token.
  - At claim time, a job whose attempts are used up ends `failed`, and a job with a cancel request ends `cancelled`.
- **Heartbeat.** Runs every `HeartbeatSeconds` on its own connection and extends the lease. When the token is gone (the lease was taken over), the attempt is stopped as `lease_lost`. When a cancel was requested, it is stopped as `cancelled`.
- **Fencing.** Every write transaction of an attempt starts with `EnsureHeld`:
  - `SET LOCAL idle_in_transaction_session_timeout` to the lease;
  - then `SELECT … FOR UPDATE` on the job row with the attempt's token.

  A worker whose lease passed to another worker therefore cannot commit anything. Its token no longer matches, or the server ends its idle transaction after the lease (S2).
- **End.** `EndAttempt` changes the job only with the matching token. When no attempt is left, the job's own partial revisions are removed in a fenced transaction too, so a stale worker cannot remove a newer attempt's revision.

### 2.4 One attempt (`ImportAttempt`)

1. **Checks:**
   - the profile exists and its scope is `Authorized`;
   - the adapter exists;
   - the dataset's LocalStorage verdict is allowed;
   - the configuration equals the job's.
2. **Recovery:**
   - earlier unfinished runs of the profile are settled from the stored state (`abandoned`);
   - a partial `importing` revision has its divisions and segments deleted and is marked `discarded` (no digest; kept as a record);
   - events `partial_discarded` and `recovered`.
3. **Same input:**
   - a published or held revision of exactly this input: `Unchanged`, nothing written;
   - a revision of exactly this input that the owner rejected: refused;
   - a held revision of a different input that is still waiting: refused.
4. **Prepare:**
   - an import run is created in its own transaction;
   - the stored file's SHA-256 and size are verified;
   - the package is parsed and validated, including the profile's expected chapters and verses.
5. **Write:** batches of whole chapters, about `BatchSize` segments each. Each batch is one fenced transaction with a checkpoint (progress).
6. **Publish, in one transaction:**
   - the stored divisions and segments are read back and their digest is recomputed and compared with the parsed digest;
   - the LocalStorage verdict is checked again;
   - then the revision is **published** (when no revision is current) or **held** (validated; the published revision stays current);
   - at a first publication, the segment locators are derived and checked before the switch and stored after it, in the same transaction (§5.2);
   - and the job is completed.

The text is stored exactly as the adapter yields it, with no Unicode normalization (unchanged from M04).

### 2.5 Outcomes and owner decisions

| Outcome | Meaning |
|---|---|
| `Succeeded` | The revision is published; no revision was current |
| `Unchanged` | A published or held revision of exactly this input exists; nothing was written |
| `Held` | A new input was validated while another revision is published. Nothing served changes. The run's message says whether the content digest equals the published one |

- **`import publish <profile> <revision> --decision <text>`:**
  - the current revision becomes `superseded` and stays unchanged;
  - the held one becomes `published`, with `supersedes_revision_id` and `publication_decision`;
  - LocalStorage is checked again.

  The command takes an advisory lock per text version and is refused while a job of the profile is active.
- **`import reject <profile> <revision> --decision <text>`:**
  - the held revision becomes `discarded`, keeping its content and the reason;
  - importing exactly that input again is refused;
  - `batch readiness` shows `rejected`, and `batch run` skips the entry;
  - a new dataset version, adapter version or profile is a new input.
- **Segment locators belong to a revision.** *Task 001:* after `import publish`, `catalogue locators` had to be run again, and until then the locator endpoint answered 404 (REVIEW-001, finding 1). *Task 002:* `import publish` records them in its own transaction (§5.2).

### 2.6 Failures, retries and limits

| Kind | When | Retried |
|---|---|---|
| `permanent` | Domain rule or invariant, source format, XML or JSON error; SQLSTATE classes 22, 23 (except 23505), 42 and P0 | No |
| `retryable` | Transient database or network errors, `57P01` (terminated session), `23505` (unique violation: since run 20261116-002 task 002, because two profiles that share a new work can both try to create it; the loser finds it on its next attempt), anything unknown | Yes, while attempts remain |
| `timed_out` | The attempt exceeded `AttemptTimeoutSeconds` | Yes |
| `lease_lost` | The lease passed to another worker | Yes (the job continues under the new lease) |
| `cancelled` | `jobs cancel` | No |

- **Retry delay:** `RetryBaseSeconds · 2^(attempt−1)`, at most `RetryMaxSeconds`.
- **No attempt left:** the job ends `failed` and its partial revision is removed.
- **Defaults** (`ImportJobs:*`; validated at startup, with problems reported by setting name):

| Setting | Default |
|---|---|
| `LeaseSeconds` | 60 |
| `HeartbeatSeconds` | 15 |
| `AttemptTimeoutSeconds` | 1800 |
| `MaxAttempts` | 3 |
| `RetryBaseSeconds` | 10 |
| `RetryMaxSeconds` | 300 |
| `BatchSize` | 250 |
| `PollMilliseconds` | 1000 |
| `Worker:Enabled` | false |

The lease must be at least 5 s and at least twice the heartbeat interval.

### 2.7 Acquisition

- **The same bytes as a recorded version:** nothing new is recorded.
- **Different bytes at the curated URL:** a **new dataset version** with its own file. The earlier versions and files are kept.
- **Different bytes under the same `Last-Modified` anchor:** refused.
- **Terms:** re-checked on every run.
- **Transient failures** (no response, 408, 429, 5xx, timeout, broken transfer): retried twice, after 2 s and 8 s. Each retry is logged with the curated URL and the exception type only.

### 2.8 Commands and the worker

- **`import <profile>`:**
  - enqueues the job, or joins an active job with the same input;
  - refuses an active job with a different input;
  - runs the job in the foreground until it ends (at most 2 h), waiting for retries and for another worker's lease.
- **`jobs enqueue | work [--until-stopped] | status [<id>] | cancel <id> --reason <text>`:** queue, process, inspect and cancel jobs.
- **`import validate <profile>`:** a dry run that writes nothing and compares the digest with the published one.
- **`batch readiness`** (read-only) and **`batch run`:** for the manifest of [M08_FIRST_BATCH](M08_FIRST_BATCH.md).
- **Hosted worker (`ImportJobs:Worker:Enabled`):** off by default; the API runs no background work unless it is switched on. It lives in the Api project because putting it in Infrastructure would need a new package. *Task 002:* the shipped compose file mounts the source store read-only into `api`, so that the worker can run there.

There is no HTTP write endpoint.

## 3. Verification

### 3.1 Environment

| Item | Value |
|---|---|
| Candidate image | `religiontexts-api:verify-m08a-20261116`, final `sha256:d50ca3525c780edf1296abe75f161011bda35eb692c8754ee84a8ff7136d1d41`. It was rebuilt seven times during the run (§3.8); §3.6 repeats the key checks on the final image |
| Isolated projects | Each with its own Compose project, loopback port, volume, env file (random password, never printed), subnet and source-file copy:<ul><li>`rtm08-upgrade`: `10.208.101.0/24`, port 18561;</li><li>`rtm08-fresh`: `10.208.102.0/24`, port 18562;</li><li>`rtm08-faults`: `10.208.103.0/24`, port 18563.</li></ul> |
| Live copy | A read-only `pg_dump` of live (`dump/live-20261116.dump`). Its restore was identical to the live baseline in all four snapshots (row fingerprints, identifiers, schema objects, catalogue) |
| Fault fixtures | Delay-only triggers (`pg_sleep`) on segment inserts and on the commit of a job's success, installed only in `rtm08-faults` databases and removed afterwards. Synthetic curated profiles were mounted read-only into one-off containers. No synthetic text was imported |
| Build | `dotnet build ReligionTexts.sln`: succeeded, 0 errors. No unit tests (owner rule) |

### 3.2 Upgrade of a copy of live (`rtm08-upgrade`)

- **Migration:** applied (1 migration). The pre-M08 columns of `text_version_revision` and `import_run` were identical to live, and the new columns were all null.
- **M07 content:** the content, row and editorial checks of earlier runs (`i-content`, `i-rows`, `i-editorial-full`, `h-pd-content`) were identical to live.
- **Repeat import ×2:** `Unchanged`, revision `01a17789-6188-7a2a-a058-084f2f3523e7`, digest `5d684d72c1d06b382132de8b23c70772459a72219d2dc6f43f08e49bde285bad`. Only two `unchanged` runs were added.
- **Other commands:**
  - `import validate`: the same digest, `sameAsPublished: true`;
  - `batch readiness`: John `up-to-date`; 10 pending, 4 deferred, 2 blocked, 1 excluded;
  - Luke refused as not authorized; an unknown profile refused.
- **Smoke:** `scripts/smoke.ps1 -Import` against the isolated API: 70/70.

### 3.3 Empty database (`rtm08-fresh`)

- **Setup:** nine migrations, then only the live dataset's source and rights records (restored data-only).
- **`import`:** `Succeeded` through checkpointed batches, digest `5d684d72…`. The md5 over all 21 divisions and 879 segments (sequence, chapter, key, label, source locator, text) was identical to live.
- **Repeat:** `Unchanged`.

### 3.4 The real changed source package

The eBible `russyn` package changed upstream:
- `Last-Modified: Fri, 30 Oct 2026 05:56:39 GMT`;
- 1,733,574 bytes, SHA-256 `acd200046b4a4cb9bca8ca375544bc9d58ae10dc64f1862a2b7b73e225931a77`;
- live holds `32b2f254…`, 1,733,575 bytes.

In `rtm08-upgrade`:
1. `acquire ebible-russyn` recorded **dataset version 2**. The terms were re-checked ("Public Domain"), and version 1 and its file were kept.
2. `import validate`: John from version 2 has the **same content digest** (`5d684d72…`).
3. `import`: `Held`; the published revision was unchanged. A repeat gave `Unchanged` (held).
4. `import reject` with a synthetic decision text: `discarded`. A second reject was refused.
5. A new import gave a new held revision.
6. `import publish` with a synthetic decision text: the old revision became `superseded` (kept with 879 segments) and the new one `published`, with `supersedes_revision_id` and the decision.
7. `catalogue locators`: 879 locators, digest `0057dce8…`, equal to live.

The John content of the new revision is identical to live at row level. These were synthetic test decisions in an isolated copy, not owner decisions.

### 3.5 Fault scenarios (`rtm08-faults`)

Each scenario ran on its own database, cloned from a seed:
- the seed is a restore of the live dump, migrated;
- it holds dataset version 2, recorded by a real `acquire`;
- its fault fixtures were removed after the runs.

Test timings were lease 10 s, heartbeat 2 s and retry 2–4 s. Scripts: `faults/scenarios/`; outputs: `faults/run/`.

In every scenario:
- the published revision `01a17789…` stayed published and unchanged;
- at most one validated revision existed per input;
- every partial revision ended `discarded` with no divisions or segments.

| # | Fault | Result |
|---|---|---|
| S-net | `acquire` through an unreachable proxy | Two retries logged ("try 1 of 3 … retrying in 2 s", "try 2 of 3 … 8 s"), then exit 1. The database is unchanged, and no file or temporary file is left |
| S1 | `docker kill` of the worker after 284 committed segments | A second `import` joined the job, took it over after the lease expired (`reclaimed`, attempt 2), removed 284 segments and 6 divisions, settled run 1 as `abandoned`, and ended `Held` (digest `5d684d72…`) |
| S2 | Worker A frozen (`docker pause`) mid-write; worker B joins | B took over and discarded A's partial revision. A was unfrozen while B was writing: A's transaction had been ended by the server; A wrote nothing and changed nothing, and reported `LeaseLost … ended without effect` (rerun S2r with the final wording). One held revision |
| S3 | Two `import`s and a `jobs work` started at the same moment | One job; the other import joined it (`joinedExistingJob: true`); one claim; one held revision |
| S4 | Worker killed while the server held the publication commit (delayed 8 s) | The server completed the commit without the client: the job `succeeded` with attempt 1. A repeat gave `Unchanged` (the same revision); nothing was duplicated |
| S4b | The `rtm08-faults` PostgreSQL killed (`docker restart -t 0`) during the delayed commit | Nothing was committed: the job was left `running` / `validating` with 879 segments written but not published. The next import took over, removed the 879 segments and 21 divisions, and ended `Held` |
| S5 | `jobs cancel` mid-write | `cancelled`; the partial revision (536 segments) removed; the import exited 1 with the reason |
| S6 | Attempt time limit 8 s | Attempt 1 `timed_out`, a retry scheduled; attempt 2 recovered and ended `Held` |
| S7 | `pg_terminate_backend` on the writing session | `retryable` ("transient failure"), a retry scheduled; attempt 2 recovered and ended `Held` |
| S8 | One byte appended to the stored package copy (S8b) | `permanent` before anything was written: "does not match its recorded SHA-256". No revision. The copy was restored and checked, and made read-only again |
| S9 | Synthetic profile: expected 878 verses / an unknown adapter | Coverage: `permanent` "The source gives 879 verses; the curated profile expects 878". Adapter: refused before reading; readiness `inconsistent` with the finding. The normal profile then imported `Held` |
| S10 | Synthetic `rights revoke … LocalStorage` before / during an import | Before: refused, readiness `storage-not-allowed`. During: the publication check refused ("Local storage is no longer allowed"), the job `failed` (permanent), and 879 segments and 21 divisions were removed |
| S11 | Held revision rejected, then the same input imported | Refused ("was rejected"); readiness `rejected`; `batch run` skipped the entry and the pending ones |
| S12 | `jobs enqueue`, then a one-off API host with `ImportJobs:Worker:Enabled=true`, then `docker stop` | The job stayed `queued` until the host's worker ran it (`Held`); the host shut down gracefully (exit 0) |

### 3.6 Final image

On `sha256:d50ca352…`:
- **Empty database (`fresh_final`):** `Succeeded`; the division and segment md5 identical to live; repeat `Unchanged`; `import validate` `sameAsPublished`.
- **Upgrade (`upgrade_final`, a new restore of the live dump):**
  - the restore was identical to the live baseline (4 snapshots), then migrated;
  - pre-M08 columns and M07 content were identical to live;
  - repeat import `Unchanged` with revision `01a17789…`;
  - readiness: 1 up-to-date, 10 pending, 4 deferred, 2 blocked, 1 excluded.
- **Smoke:** the `rtm08-upgrade` API recreated on the final image: `smoke.ps1 -Import` 70/70.

### 3.7 Live and other stacks

Before and after (read-only queries with `default_transaction_read_only=on`; `docker inspect`):
- **Data:** row fingerprints `ce56380a…`, identifiers `7d576c96…`, schema objects `47d2cc50…` and the catalogue were identical, and so were the four content checks.
- **Containers and store:**
  - the live API container `62b966cf…` (image `sha256:e2443647…`) and PostgreSQL `fc71d374…` kept the same start time `2026-11-16T09:11:42Z` and 0 restarts;
  - the volume `religiontexts_pgdata` was the same;
  - the live store holds only `32b2f254…`.
- **Readiness:** 200 for live and for the preview on 18552. The preview `rtm07h-upgrade` and `auxilium-timescaledb` were untouched.
- **Own stacks:** `rtm08-upgrade`, `rtm08-fresh` and `rtm08-faults` are stopped, with their containers, volumes, networks and databases kept.

### 3.8 Slips during verification (all in the test harness; recorded for completeness)

- **Migration quoting.** My patch script wrote `$` instead of `$$` around the trigger body. The isolated migration failed (SQLSTATE 42601) and rolled back completely (all snapshots identical). Fixed, then re-applied.
- **First S1 attempt.** A helper dropped psql variables, and a misplaced `&` put the scenario's setup in the background. A normal (not slowed) import ran on database `s1` and ended `Held` (recorded in `faults/run/s1-botched-background-run.txt`). Two stray outputs landed in the repository root and were moved into the evidence folder. S1 was then run on `s1b`.
- **First S4 and S4b.** My "commit in progress" detection matched its own query text. S4 still killed the worker during the delayed commit (as the outcome shows). The first S4b crashed the database mid-write (536 segments) rather than during the commit. Both were rerun (S4r, S4br) with detection by `wait_event = 'PgSleep'`.
- **First S8.** The file store keeps package files read-only, so appending failed and the import ran normally. S8b lifted read-only on the test copy only.
- **Faults PostgreSQL stop.** Its container kept a stop timeout of 1 s after S4b's `docker restart -t 0`, so `compose stop` killed it during shutdown. It was started once (automatic recovery completed) and stopped cleanly with `docker stop -t 60`.
- **Code changes after the first upgrade and fresh runs**, each followed by an image rebuild:
  - a rejected input is refused and shown as `rejected`;
  - held messages say whether the content equals the published one;
  - `import publish` mentions `catalogue locators`;
  - downloader retries are logged;
  - a taken-over attempt is reported as `LeaseLost`;
  - readiness flags a missing adapter.

  §3.6 re-ran the key checks on the final image.

## 4. Limits and what remains

- **The initial corpus is not imported.** Every other entry of the first batch needs an owner decision ([M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md)).
- **Mark and Matthew** from the stored `russyn` package: *task 002* added adapter version 2 (§5.2). It was run end to end on John and on neutral fixtures, not on Mark or Matthew (their extraction is not authorized, D-102); see §5.6.
- **The live store still holds package version 1.** Acquiring version 2 on live would record a new dataset version, and a later John import would be held (with the same content) until the owner decides.
- **The lost commit response with the process alive** was not exercised in task 001 (S4 killed the process). *Task 002:* exercised (§5.4, L1).
- **After `import publish`,** locators of the new revision existed only after `catalogue locators` (task 001; the endpoint answered 404). *Task 002:* fixed (§5.2, §5.4).
- **A rejected input cannot be imported again;** there is no "un-reject". A new input is needed.
- **When the database disappears during an attempt (S4b),** the CLI ends with `Failed unexpectedly` (exit 1), because `EndAttempt` cannot reach the database. The job is recovered by the next run.
- **Job and event rows** are kept forever; there is no retention.
- **The hosted worker** was tested once, in a one-off host (S12), not as the Compose `api` service. *Task 002:* tested as the `api` service (§5.4, H2).
- **`Down`** of the new migration was not run.
- **Carried forward:** NU1903 (M08_HANDOFF §1).

## 5. Rework after the independent review (task 002)

**Written:** 2026-11-16 by the worker (Claude Code), Bridge run 20261116-001, task 002. The owner sent the increment back for rework ("Отправляй на доработку"); that is not an acceptance of M08 and not a deployment authorization. The review is REVIEW-001 (outside the repository). Evidence: `data/verification/20261116-001/task002/` (gitignored), with `report.md` (Russian) and `checkpoints.md`.

### 5.1 Findings and answers

| # | Finding of REVIEW-001 | Answer |
|---|---|---|
| 1 (high) | `DecideHeldRevision` switches the current revision without locators; the locator endpoint then answers 404 until `catalogue locators` | Locators are prepared before the switch and stored in the same transaction; a failure publishes nothing (§5.2, §5.4 U, P1–P3, F1, L1) |
| 2 | `engwebp` and `ukr1871` not prepared (checkpoint C2.5 skipped) | Curated source records with rights evaluations of 2026-11-16, pending profiles, manifest and readiness; acquisition refused before any request; no authorization invented (§5.2, §5.4 A2) |
| 3 | Mark and Matthew not technically ready | Adapter version 2 with paragraph markup, pinned per profile; coverage recounted from the stored package; run on John and on neutral fixtures (§5.2, §5.4 F1, X1) |
| 4 | Lost commit response and the hosted worker in a normal Compose `api` service untested | Both exercised in isolation (§5.4 L1, H2); the job scenarios repeated on the final image (§5.4) |

### 5.2 Design changes

**Locators at publication** ([`PublicationLocators`](../backend/ReligionTexts.Application/Library/Commands/PublicationLocators.cs)).
- `PrepareAsync`, before the switch:
  - takes the curated mappings of the text version (`Curation/Library/reference-schemes.json`);
  - keeps a mapping only when its scheme is already recorded as the work's canonical scheme; others are skipped and named in the message;
  - derives the locators with the M07-C rule and checks them: one per segment, unique loci and sort keys, a known method and rule version;
  - refuses when the current revision has locators in a scheme the new revision would not get.
- A refusal throws before anything changes: "… cannot be prepared … Nothing was published; the published revision and its locators are unchanged."
- `RecordAsync`, after the revision is marked published and in the same transaction: stores the sets and reads them back (stored = recorded count = segments).
- Used by `import publish` (`DecideHeldRevision`) and by the first publication of an import (step 6 of §2.4). A held revision gets its locators when it is published, not before.
- No scheme or mapping is invented: a text version without a curated mapping gets none, and `batch readiness` names the missing mapping as a technical step.

**Adapter version 2 and segment markup** (migration `20261116151720_SegmentMarkup`).
- `segment.markup` (`jsonb`, nullable, must be an object): `{"schema":1,"nodes":[…]}` with text nodes `{"t":"text","v":…}` and paragraph milestones `{"t":"milestone","kind":"paragraph","style":"p"|"m"}`. Canonical form: no empty or adjacent text nodes, at least one milestone; the text nodes concatenate exactly to the segment text (a domain invariant of `Segment`).
- `ebible-usfx` version 1 is unchanged (digest method `rt-content-v1`). Version 2 (`rt-content-v2`, which covers the markup):
  - keeps `p style="p"` and `p style="m"` starts anywhere after a chapter milestone, also inside a verse;
  - places a start between verses at the next verse's start;
  - keeps whitespace between paragraphs inside a verse in the text (no normalization);
  - refuses, as findings: text between paragraphs inside a verse, a verse ending outside a paragraph, a paragraph start after a chapter's last verse.
- Each curated profile pins `adapterVersion`: John and Luke `1`, Mark and Matthew `2`. A changed adapter version is a new input; existing revisions are never re-read.
- `expectedCoverage.paragraphs` (version 2): Mark 17, Matthew 2643, from an independent markup-only recount of both stored packages (`32b2f254…`, `acd20004…`; identical results):

| Book | Chapters / verses | Paragraph starts | Inside a verse |
|---|---|---|---|
| JHN | 21 / 879 | 21 | 0 |
| LUK | 24 / 1151 | 24 | 0 |
| MRK | 16 / 678 | 17 | 1 (7:4) |
| MAT | 28 / 1071 | 2643 | 2615 |

  The recount reads element structure only and prints no text; it found no unsupported pattern.
- The reader endpoint does not return the markup yet.

**`engwebp` and `ukr1871`.**
- `Curation/ebible-engwebp.json` and `Curation/ebible-ukr1871.json`: package URL, file name, media type, terms URL and statement; a rights evaluation of 2026-11-16 (`VerifiedSuitable`; nine uses assessed `Allowed`, with reasons; the trademark condition of "World English Bible"); the evidence (page hashes, `Last-Modified`, catalogue fields) in the notes; **no authorization**.
- Pending profiles `ebible-engwebp-john` and `ebible-ukr1871-john`: book `JHN`, text versions `engwebp-john` and `ukr1871-john`, the existing work `john`. What cannot be known before the package is acquired stays `null`: the adapter version, the source book title and the expected coverage. Such a profile is refused ("not complete").
- `batch readiness` lists `ownerDecisionsNeeded` (LocalStorage, PrivateReading, the import scope) apart from `technicalStepsNeeded` (acquire, establish the adapter version and the book title, record the coverage, add a curated locator mapping).

**Smaller changes.**
- `CuratedCatalogueRecordsException` and `CuratedSourceRecordsException` are permanent errors (not retried).
- A lost commit response reports the stored success message (with the locators), not only the run's message.
- The compose file mounts the source store read-only into `api` (hosted worker).

### 5.3 Environment

| Item | Value |
|---|---|
| Images | `religiontexts-api:verify-m08b-20261116`: first `sha256:3fb1f89a9b2bac04c3a2def20825e1afd03f03165fe9c4f793663a5e69ef465c` (15:27Z), **final `sha256:8a972b47db50cc0b7daadb64350d3ae0286b63f6782e3b7507c460167df32908`** (15:45Z; the only code change between them is the reconciled message of a lost commit response). Every scenario was repeated on the final image (§5.4) |
| Isolated projects | `rtm08b-upgrade` (`10.208.111.0/24`, 18571), `rtm08b-fresh` (`.112`, 18572), `rtm08b-faults` (`.113`, 18573), `rtm08b-hosted` (`.114`, 18574): own volumes, env files (random passwords, never printed), store copies. Task 001's `rtm08-*` stacks were not used |
| Live copy | A new read-only `pg_dump` of live (`task002/dump/live-task002.dump`); its restores were identical to the live baseline (4 snapshots) |
| Synthetic material | `task002/faults/`: curated overrides mounted read-only into one-off containers, a neutral USFX fixture (made-up English words), fault triggers on segment and locator inserts, and a one-shot commit-dropping TCP proxy (Perl of the pinned PostgreSQL image; no new image or package). Every synthetic authorization, scope and decision says "SYNTHETIC TEST … not an owner decision" |
| Build | `dotnet build ReligionTexts.sln`: succeeded, 0 compiler warnings. The image builds' package restore still reports the carried-forward NU1903 (package reference unchanged; see §4). No unit tests (owner rule) |

### 5.4 Results

On the final image unless noted (scenario names: `task002/faults/scenarios/`, outputs `task002/faults/run/`; the final-image databases carry the suffix `f`).

| # | Check | Result |
|---|---|---|
| U | Upgrade of a live copy (`rtm08b-upgrade`, first image; repeated as `upgrade_final` on the final image) | Restore = live (4 snapshots); 2 migrations applied; pre-M08 columns, the four M07 content checks, John's content and the locators = live; markup all null; repeat import `Unchanged` (`01a17789…`). Real `acquire`: dataset version 2 (`acd20004…`, as in task 001); import `Held` (same digest). **`import publish`** (synthetic decision): old revision `superseded`, new one current, "Segment locators recorded with the publication: … 879 locators … digest 0057dce8…"; reader and `/locators` consistent at once for all 21 divisions (879/879), without `catalogue locators`; the old revision keeps its set |
| Smoke | `smoke.ps1 -Import` against `rtm08b-upgrade` (API on the final image, after the publication) | **70/70** |
| Fresh | Empty database (`rtm08b-fresh`, final image): 10 migrations; source and rights records of live (data only) | Import `Succeeded`, digest `5d684d72…`, divisions/segments md5 = live, "No segment locators were derived: … the scheme is not recorded as the canonical scheme of the work in this database"; repeat `Unchanged`; validate `sameAsPublished`; `catalogue schemes`, `catalogue locators` → 879 locators, digest = live; repeat `Unchanged` |
| P1 | Publish while the locators cannot be derived (synthetic mapping with source book `MRK`) | Refused (exit 1) with the cause per segment; job/run/revision rows and locators unchanged; the retry with the shipped curation publishes with 879 locators |
| P2 | The database refuses a locator insert at chapter 10 (synthetic trigger), after chapters 1–9 were inserted | Exit 1 (PostgresException P0001); everything rolled back: no locator row of the held revision, state unchanged; retry publishes |
| P3 | The publishing process killed (`docker kill`) while it inserts locators (synthetic 100 ms delay per insert) | Nothing committed; state and locators unchanged; retry publishes |
| F1 | Synthetic profile: the authorized John (D-102) read with adapter version 2 into a new synthetic text version of the work `john`, with a synthetic mapping | First publication with 879 locators in the same transaction; text md5 over (sequence, key, label, source locator, text) = `synodal-john`; 21 paragraph milestones, all at verse starts; markup text = segment text; repeat `Unchanged`; through a one-off API host both versions consistent (879/879) |
| X1 | Neutral fixture package (book XXA: paragraph starts between verses and inside verse 1:4, styles `p` and `m`; book XXB: three structures version 2 must refuse) | XXA version 2: published, 6 segments, 5 milestones (1 inside a verse), as written; repeat `Unchanged`. XXA version 1: refused ("paragraph break inside it…"). XXB version 2: refused with the three findings. Nothing published by the refusals |
| A2 | `acquire ebible-engwebp`, `acquire ebible-ukr1871`, control `acquire ebible-russyn`, all behind an unreachable proxy | engwebp and ukr1871: "LocalStorage is not allowed … No owner authorization is recorded", **0 fetch attempts**; the dataset and its rights evaluation are registered, all nine verdicts `denied`, no version, no staged file. Control: 2 retries logged (the proxy is in effect) |
| R | `batch readiness` (shipped curation) | engwebp and ukr1871: 3 owner decisions and 5 technical steps each; Luke, Mark, Matthew: only the scope decision; counts 1 up-to-date, 10 pending, 4 deferred, 2 blocked, 1 excluded |
| L1 | Lost commit response, process alive: the synthetic proxy forwards the COMMIT of the transaction that publishes, records the locators and completes the job, withholds the server's `CommandComplete COMMIT` and closes the client connection | The worker got "Exception while reading from stream"; `EndAttempt` found the job `succeeded`; the import exited 0 with "… The commit reported an error (…), but the stored job and run show it committed."; one job (attempt 1), one run `succeeded`, one published revision, one locator set; repeat through a plain connection `Unchanged` |
| H2 | Hosted worker as the Compose `api` service (`ImportJobs__Worker__Enabled=true`, lease 10 s), fresh database, final image | `jobs enqueue` → the api's worker claimed it; `docker restart -t 0` of `api` after 284 committed segments; the restarted worker reclaimed the job after the lease (attempt 2), removed 284 segments and 6 divisions, settled run 1, published; content md5 = live. A second queued job → `Unchanged`. `docker stop` while idle: exit 0, "Application is shutting down…" |
| S1f–S10f | Task 001's job scenarios repeated on the final image, each on a clone of a fresh seed (10 migrations, the source and rights records of live; the real profile `ebible-russyn-john`, first publication; synthetic delay 20 ms per segment) | **S1f** CLI killed after 284 segments: the second import reclaimed (attempt 2), removed the partial revision, run 1 `abandoned`, published once. **S2f** worker A paused, B reclaimed and published; A, unpaused, reported `LeaseLost … ended without effect`. **S3f** two imports and `jobs work` at once: one job, one claim, one publication. **S5f** `jobs cancel` mid-write: `cancelled`, partial revision removed, nothing published. **S8f** one byte appended to the store copy: `permanent` before writing ("does not match"); copy restored. **S10f** synthetic revoke before: refused; during: publication check refused, job `failed`, partial removed. Summary: `faults/run/final-summary.txt` |

### 5.5 Slips during verification (test harness only)

- **H1, first attempt:** the scenario script stored the held revision in `R`, overwriting the library's repository path; every CLI call failed before starting a container, and the waits matched an older job. The api container was restarted by the script; no database change. Outputs kept in `hosted/slip-1/`.
- **H1, second attempt:** the design rejected the held revision and queued the same input again. Since task 001 a rejected input is refused (permanent), which the api's worker did correctly. Replaced by H2 (fresh database). Outputs in `hosted/slip-2/`.
- **Upgrade on the final image:** the console log could not be written by `tee` (the script creates its folder); the output was saved afterwards from the session.

### 5.6 Limits after task 002

- **M08 is not complete.** Only John is imported; every other entry waits for owner decisions ([M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md)).
- **Mark and Matthew:** adapter version 2 was not run on their text (extraction is limited to John, D-102). Their structure was recounted without extracting text, and every structure found is one that version 2 reads (fixtures X1); the end-to-end run waits for the scope decision.
- **Luke:** version 1 was not run on its text either; its structure (24 chapters, 1151 verses, one paragraph per chapter) matches version 1's rules.
- **`engwebp` and `ukr1871`:** not acquired, so the package structure, the adapter version, the book title and the coverage are unknown; a locator mapping is to be added before their import.
- **The reader does not show paragraph markup.** It is stored and covered by the digest only.
- **`Down` of `20261116151720_SegmentMarkup`** was not run; it would drop stored markup.
- **A first publication in a database where the work has no canonical scheme yet** records no locators (fresh install order: import, then `catalogue schemes`, then `catalogue locators`).

## 6. Second increment: the first real batch, counts and alignment (run 20261116-002)

**Written:** 2026-11-17 by the worker (Claude Code), Bridge run 20261116-002, task 001, under that run's owner-approved goal and [D-106](DECISIONS.md#d-106). Evidence (gitignored): `data/verification/20261116-002/` (`checkpoints.md`; the Russian report `task001-report.md`).

**Status: implemented and verified in isolation on one final image; Part B (Buddhist corpus) blocked on an owner decision; awaiting the owner's review.** Not deployed (live 8080 and preview 18552 were only read), not committed. M08 is not complete.

### 6.1 Scope

- **Part A:** the Christian batch authorized by D-106 for local storage and private reading only: Luke, Mark and Matthew from the stored `russyn` package; John from `engwebp` and from `ukr1871`. Target: 4 works, 6 versions.
- **Part B:** a minimal Buddhist corpus, only from sources with clear terms; otherwise prepared and reported as blocked with one concrete owner choice.
- **Part C:** reference-based passage alignment (IMP-10), sourced metadata, character counts (D-096, LIB-14).
- **Not in scope:** other books of these packages; the seven other uses; deployment, commit, push; Bridge; new packages or infrastructure; SuttaCentral/Bilara (D-076).

### 6.2 Design

| Area | Change |
|---|---|
| Authorization | D-106 recorded from the goal and prompt only. The three eBible source records carry LocalStorage and PrivateReading authorizations referencing D-106; `first-batch.json` marks the five entries `Authorized` with coverage and content digests |
| Adapter `ebible-usfx` 3 | `EbibleUsfxAdapter.Version3.cs`: paragraphs `p`/`m`/`nb`, poetic lines `q1`/`q2`, spans `w` (`s`) and `wj`, footnotes `f` (`fr`, `ft`), cross references `x` (`xo`, `xt`) with `ref tgt`. Kept as segment markup schema 2; notes are not verse text. Digest `rt-content-v3`. Anything else is a finding that refuses the import. Versions 1 and 2 and their digests are unchanged |
| Catalogue | Curated: works `matthew`, `mark`, `luke` associated with `christianity`; `new-testament` members 2–4; work schemes `nt-verse`; locator mappings `UsfxBcv` v1 for the five new versions |
| Character counts | Table `revision_character_count` (migration `20261116171512_CharacterCounts`): one derived row per revision, reading layer, method and method version, unique. Method `rt-chars` v1, layer `base`: each segment as displayed (a run of space, tab, LF, CR, FF is one space; none at the edges; nothing normalized), counted in extended grapheme clusters. Stored in the publication's transaction (first publication, or a held revision when validated). `counts record` stores missing counts, recomputes stored ones and refuses the whole run on any difference; it runs under the lock `character-counts` |
| Alignment | Rule `rt-align-ref` v1, computed on request, never stored: the readable versions of a work joined on the loci of their revisions' recorded locator sets in the work's canonical scheme. The result names the rule, version, scheme, basis, each version's revision and locator set (method, version, count, digest), the not-aligned versions with the reason, a summary and the rows of segment keys, with a SHA-256 digest. No versification mapping; a missing locus is reported, never filled. Pinned revisions (published or superseded, readable, at most one per version) reproduce an earlier alignment exactly |
| Contracts | `GET /api/works/{key}/alignment?scheme=&revision=`; `GET /api/text-versions/{key}/character-counts`; `characterCount` in version summaries; CLI `counts record` and `align <work> [--scheme] [--revision]`; the library card shows the count with its layer (en/uk/ru). Details: `backend/README.md` |
| Metadata | Only what the sources state: ru titles of the new works from the source (`SourceProvided`; the UI marks the fallback); no date claims, because the evidence conflicts (ukr1871: 1871 in the key, 1905 in the title; engwebp: 2023 and 2020 on its pages) |

### 6.3 Environment

Final image `religiontexts-api:verify-m08c-20261116` = `sha256:62cdbc1758b9ca244ab17323eaca696bc9c7b89e897a8d733b44f584caf9fe53` (build 5). Isolated Compose projects with their own volumes, env files, subnets and store copies: `rtm08c-upgrade` (18581), `rtm08c-fresh` (18582), `rtm08c-faults` (18583), `rtm08c-preview` (18580). External requests used the generic client id `source-check/1.0`.

### 6.4 Results

| Check | Result |
|---|---|
| Upgrade of a live copy | Restore = live; 3 migrations; M07 content, pre-M08 columns, John and locators = live. Imports `Succeeded`: Luke 24/1151, Mark 16/678, Matthew 28/1071, engwebp John 21/879, ukr1871 John 21/879; catalogue `Recorded`; counts stored for 5 at publication and for synodal John by `counts record`; every repeat `Unchanged` with the same ids and digests. `batch readiness`: up-to-date 6. Smoke `-Import` 70/70 |
| Independent references | A separate USFX extractor: 0 text and markup differences in all six versions. ICU `Intl.Segmenter` counts equal the stored counts (engwebp 95,697; synodal John 79,694; Luke 106,013; Mark 62,122; Matthew 99,251; ukr1871 76,712). Alignment of John recomputed independently: 879 loci, all shared 1:1, the same digest; Luke, Mark, Matthew not aligned (one version each). The reader API equals the database for all six versions |
| M07 regression | After the batch: the four M07 content checks = live; all 904 live row ids of the M04–M07 tables present in the final copy |
| Empty database | 11 migrations; `batch run` imported all six; repeat `Unchanged`; counts equal for all six; content = upgrade path for five versions. engwebp had been republished upstream on 17 Nov 2026: text identical, 38 verses differ in Strong's `w` markup only, and the import matches the new package exactly |
| Revision change (R1) | A new engwebp dataset version is held (its count stored at validation), then published (synthetic decision): the old revision is superseded and kept; the alignment pinned to it reproduces the earlier digest |
| Faults (C1, K1) | A failing count insert: job `Failed`, revision discarded, no count, the old revision stays current. A killed process during the count insert: nothing committed; the next attempt took over and recovered; one count |
| Concurrency (N1) | Two `counts record` at once: one `Recorded`, the other refused by the lock with nothing written; exactly one row. `counts record` during an import: both succeed |
| Adapter 3 fixtures (X3) | A neutral synthetic book with every v3 construct: published, 0 differences to the extractor, repeat `Unchanged`; read with version 2: refused. Six negative books (wj inside w, note inside note, unknown element or attribute, unsupported block style or q level, text between blocks, a non-UTF-8 charset): each refused with its finding, nothing stored |
| Rights (R2) | PrivateReading of engwebp revoked in a copy: the version leaves the catalogue; its counts answer 404 like an unknown version; the alignment omits it; pinning its revision answers 404 |
| Preview | `rtm08c-preview` on http://127.0.0.1:18580 from the verified upgrade state; smoke 66/66; library and reader checked in en/uk/ru |
| Live | Read only: data snapshots, the M07 checks, the store and container identities identical to the baseline (start times changed when the owner started Docker Desktop again; restarts 0); smoke 66/66 |

### 6.5 Part B: Buddhist corpus (blocked)

- No original-language source outside SuttaCentral/Bilara has clear public-domain, CC0 or CC BY terms: VRI and CBETA are non-commercial, PTS on GRETIL is [OQ-40](OPEN_QUESTIONS.md), BJT/SLTP is [OQ-41](OPEN_QUESTIONS.md).
- The translation candidate, Project Gutenberg eBook #2017 (expected: Max Müller's *Dhammapada*, SBE X, 1881), is distributed under the Project Gutenberg License, which states that reading or using the work accepts its terms. The goal forbids acquiring sources whose terms need separate acceptance without a specific decision. Its catalogue page answered 503 (maintenance) twice, so the edition's identity was not verified either.
- Nothing Buddhist was downloaded, stored or imported. The decision asked is in [M08_OWNER_DECISIONS_RU §Р8](M08_OWNER_DECISIONS_RU.md).

### 6.6 Limits after run 20261116-002

- **The reader does not use the alignment.** Its research panel for John still says that passages of different versions are not aligned; the alignment is available in the API and CLI only. Parallel reading is M09 UI work.
- **Stored notes are not displayed.** The footnotes and cross references of engwebp and ukr1871 are kept in segment markup and covered by the digest, but the reader shows them neither as notes nor as text.
- **The live store has the older `russyn` package and none of the new packages;** live is unchanged until a deployment is authorized. The preview uses the 16 Nov engwebp package; the upstream package of 17 Nov differs in markup only.
- **`Down` of `20261116171512_CharacterCounts`** was not run.
- **Dates of `ukr1871` and `engwebp`** stay unresolved (conflicting evidence); no date was recorded.

## 7. The Buddhist corpus and the research panel (run 20261116-002, task 002)

**Written:** 2026-11-17 by the worker (Claude Code), Bridge run 20261116-002, task 002, under the owner's authorization [D-107](DECISIONS.md#d-107). Evidence (gitignored): `data/verification/20261116-002/task002/` (`checkpoints.md`; the Russian report `report.md`).

**Status: implemented and verified in isolation on one final image; awaiting the owner's review.** Not deployed (live 8080 and the previews 18552 and 18580 were only read), not committed. M08 is not complete.

### 7.1 Scope

- **Authorized by D-107:** *LocalStorage* and *PrivateReading* only, of two files: VRI's Pali Dhammapada (`romn/s0502m.mul.xml` of `VipassanaTech/tipitaka-xml`) and Project Gutenberg eBook #2017 (F. Max Müller's English Dhammapada). Public display, redistribution, indexing, AI uses and commercial use are not authorized. Whether a site with donations would count as non-commercial is not decided. Other VRI or Project Gutenberg texts are not covered.
- **Built:** the work `dhammapada` (Buddhism) with a Pali edition and an English translation, 26 chapters and verses 1–423; verse locators; the reference alignment of the two; character counts.
- **Research panel:** it no longer says that passages of different versions are not aligned. "No alignment data" is now told apart from "not shown in this panel".
- **Not in scope:** the parallel reader (M09); other texts; deployment, commit, push; Bridge; new packages or infrastructure; SuttaCentral/Bilara (D-076).

### 7.2 Sources and rights

| | VRI Pali Dhammapada | Project Gutenberg eBook #2017 |
|---|---|---|
| File | `romn/s0502m.mul.xml`, read from a URL pinned to commit `d9d37750…` (UTF-16, 252,782 bytes, SHA-256 `17bd8e40…`) | `pg2017.txt` from the official mirror `gutenberg.pglaf.org` (www.gutenberg.org answered 503); UTF-8, CR LF, 88,619 bytes, SHA-256 `f2d09ebf…` |
| Terms, verbatim | README at the same commit: «These files are made freely available for non-commericial use. Please attribute Vipassana Research Institute when incorporating these files into your projects.» (spelling as in the source) | The eBook's own paragraph «This eBook is for the use of anyone anywhere in the United States…» and the Project Gutenberg License after the END marker (§1.D: outside the United States, local law governs) |
| What the terms are | VRI's terms for its digital files; the age of the Pali text is not a basis for any use | Project Gutenberg's terms govern the eBook file and the trademark. They are not a statement about the copyright of the translation outside the United States. The source names SBE X without a year, so no date is recorded |
| Rights evaluation | `ConditionallySuitable`: the five non-AI uses `AllowedNonCommercial`; the three AI uses `Unknown` (OQ-42); commercial use `NotAllowed` | `ConditionallySuitable`: local storage and private reading `Allowed`; the seven other uses `Unknown` |
| Owner authorization | D-107: LocalStorage, PrivateReading | D-107: LocalStorage, PrivateReading |

Nothing came from SuttaCentral or Bilara. External requests used only the generic client id `source-check/1.0`.

### 7.3 Design

| Area | Change |
|---|---|
| Adapter `vri-cst` 1 | `VriCstAdapter.cs`: safe XML (no DTD, no external resources); the book `kn2` with its vaggas (`id` `kn2_k`, head «k. name»), verses `p rend="hangnum"` and gāthā paragraphs. Gāthā starts are `paragraph` milestones; VRI's notes are `footnote` notes; page breaks `pb` are empty spans keeping `ed` and `n`. The chapter title and the closing line (`trailer`) are kept verbatim. Not imported but recorded: the homage line, the collection title, and the closing section after the last vagga (uddāna and end line). A recorded source discrepancy: vagga 9 has `n="kn2_2"`; the id and the head identify it. Anything else is a finding that refuses the import |
| Adapter `gutenberg-text` 1 | `GutenbergTextAdapter.cs`: UTF-8 without BOM, CR LF. The Project Gutenberg header and License are service metadata, recorded and not imported. The publisher's front matter (title block, source note, contents) is recorded and not imported; the contents only cross-check the headings. Chapter headings «Chapter {roman}. {title}» are read in canonical roman form only. A verse paragraph is «{n}. » or «{n}, {m}. » (consecutive numbers), giving the label `n` or `n-m`. Text is kept verbatim, line breaks included (CR LF), and has no markup. The source's contents line «Chapter 26 The Brahmana (Arhat)» lacks a colon; this is recorded, not repaired |
| Model | `Division` gains `Title` and `Closing` (verbatim; nullable). Content digest `rt-content-v4` = v3 plus each division's title and closing (v1–v3 refuse a division that has them; existing digests unchanged). Profiles state `publicationKind` (`CanonicalCollectionEdition` for VRI) and `verseNumbering` (`Continuous`). An adapter registry (`SourceAdapters`) selects the adapter by id. A curated package may pin a commit (`commitSha`): the URL must contain it, and the dataset version is anchored on it |
| Locators | Method `VerseNumber` v1. A segment labelled `n` or `first-last` stands at the locus of every number it covers (sort key `n × 1000`); loci must rise strictly; gaps are not filled. Migration `20261117110437_DivisionTextVerseLocators`: the two division columns, the method check now allows `verse_number`, and the (set, segment) index is no longer unique, because one Müller passage can carry two loci. Scheme `dhp-verse` (verse level), mappings for `vri-dhammapada` and `muller-dhammapada` |
| Alignment | `rt-align-ref` v1 unchanged in its rule. The summary gains `sharedSegmentLoci`: loci at which some version's segment also stands at another locus (merged verses). Each version gains `segmentsWithSeveralLoci`. Split verses were already counted as `multipleSegments`; absent loci are listed per version |
| Job failures | SQLSTATE `23505` (unique violation) is now `retryable` (§2.6). Two profiles that share a new work race to create it; the loser retries and finds the work |
| Stored markup | The `jsonb` column reorders object keys (shorter first). `SegmentMarkupConverter` now sorts span attributes ordinally on read. This was latent since M07: no earlier span had two attributes of different length |
| Research panel | `ResearchPanel.razor` reads `GET /api/works/{work}/alignment`. **Original text:** an aligned original-language edition is named with the keys of its passages at this reference; when the shown version is itself the edition, the section says so («Shown here»; no other edition). **Translations:** each other version says «At reference …: keys», with «(covers references 58, 59 as one passage)» for a merged passage, or «No passage at reference …», or «Not matched: no reference locators…» when a known alignment does not include it. «Checking», «could not be checked», «no alignment data» and «the shown version is not aligned» are single section-level states, and no per-version line is claimed for them. No text of another version is shown, and no new button is added. en/uk/ru |

### 7.4 Environment

Final image `religiontexts-api:verify-m08d-20261117` = `sha256:7d9652165f4d958e91007d9f4698205c31e260f363476159a77722df9d2daa8b` (build 5). Isolated Compose projects with their own volumes, env files, subnets and store copies: `rtm08d-upgrade` (10.208.131.0/24, 18591), `rtm08d-fresh` (…132, 18592), `rtm08d-faults` (…133, 18593), `rtm08d-preview` (…130, 18590).

### 7.5 Results on the final image

| Check | Result |
|---|---|
| Empty database | 12 migrations; all four acquisitions, repeats `AlreadyAcquired`; `batch run`: eight `Succeeded` (VRI 26/423, `92d025c6…`; Müller 26/414, `5bb25fca…`), repeat eight `Unchanged`; catalogue and counts `Recorded`, then `Unchanged` |
| Upgrade of task 001's verified state | One migration. The six existing versions keep the same content, revisions, digests, locator sets and count invariants. The M07 checks equal live; John's alignment digest equals task 001's (`23d9c15c…`). Dhammapada as on the empty database; repeats `Unchanged` with the same ids |
| Independent references | A separate regex extractor of both files: 0 differences in text, divisions (titles, closings) and VRI markup. `rt-chars` v1 equals ICU (VRI 41,710; Müller 62,119). Pali check: NFC as stored, no combining marks, no invisible or replacement characters, and a letter inventory equal to the source's verse paragraphs |
| Alignment | 423 loci, all shared, 405 one-to-one. 18 loci share a segment: Müller gives 9 passages as two verses each, such as «58, 59.». None is missing or split. Recomputed independently: 0 differences; a repeat gives identical JSON. **Absent and merged on synthetic data** (one clone; the two synthetic controls, verses 1–3 and 1, «2, 3», 4): locus 4 is reported absent from the first and loci 2 and 3 as sharing the second's passage. A split verse cannot come from these adapters: `VerseNumber` requires strictly rising loci. So `multipleSegments` stays 0, and that path was not exercised with data |
| Christian batch and M07 | The six versions: 0 differences to task 001's references. M07 checks equal live at the start and end of the upgrade |
| Faults (`rtm08d-faults`, synthetic, clones only) | **Upgrade chain:** run 002's read-only live dump takes all 4 pending migrations, and the M07 checks equal live. **Fixtures:** neutral invented XML and text, one control per adapter with every supported construct, published with 0 differences to their extractions; repeats `Unchanged`; a wrong expected coverage is refused. 14 one-defect files are each refused with their finding (verse gap, unsupported element, wrong vagga head, DTD, verse without gāthā, comment; LF line ends, END marker of another eBook, non-consecutive «2, 4.», non-canonical roman, another eBook number, BOM, unnumbered paragraph, gap). Nothing of them is stored. **Concurrency:** two imports of each profile at once; the VRI job lost the race for the new work (23505), retried and published; one revision per version; repeats `Unchanged`. **Rights:** with *PrivateReading* of the VRI version revoked (synthetic, one clone), it leaves the catalogue, its reader and counts answer 404, Müller stays readable, and the alignment lists only Müller as not aligned («the only readable version») and never names VRI |
| Reader and panel | Reader API equals the database for all 8 versions in en/uk/ru. Browser, 18 cases (John, Müller 58–59, VRI 58, a single version, a failed alignment request, a database without locators; each in en/uk/ru): all pass, with no «not aligned» claim and no per-version claim in unknown states |
| Preview | `rtm08d-preview` on http://127.0.0.1:18590 from the verified upgrade state; smoke 66/66 |
| Live | Read only. Data snapshots, the M07 checks, the store (one file, SHA-256 equal to its name, unchanged since 2026-10-26) and the container ids and images equal task 001's baseline; start times changed when Docker Desktop was restarted on 17 Nov before this task (restarts 0). Smoke 66/66 |

**Defects found and fixed in this task:** D1, the `jsonb` attribute order; D2, the contents line without a colon; D3, `23505` being permanent; D4, the panel saying «no original-language edition» while showing that edition; D5, a per-version «no locators» claim when the alignment was unknown. Each was found by these checks and verified after its fix.

### 7.6 Limits after task 002

- **The reader shows plain text.** Gāthā lines are joined in the reader, and VRI's notes and page breaks are stored but not displayed (as for engwebp/ukr1871). The panel's «Selected text» keeps the source's whitespace, which shows blank lines between VRI gāthā paragraphs.
- **The Translations section lists every other version,** including an original-language edition (existing design).
- **Language tags:** the new versions use `pi-Latn`; the existing manifest entry `vri-mn10` (not imported) uses `pli`.
- **No owner decision yet** on public display, AI uses or a donations site for either source; dates of the Müller edition unknown.
- **`Down` of `20261117110437_DivisionTextVerseLocators`** was not run.
- **The build context has no `.dockerignore`** (pre-existing). `Api.dll` differed between two builds whose only source change was in Web, so every path was run again on the final image.

## 8. Witness transcriptions: the CNTR pilot (run 20261120-001, task 001)

**Written:** 2026-11-20 by the worker (Claude Code), Bridge run 20261120-001, task 001, under the owner's authorization [D-108](DECISIONS.md#d-108). Evidence (gitignored): `data/verification/20261120-001/`, which holds:
- `checkpoints.md`;
- the Russian report `task001-report.md`;
- the storage report `storage-report-ru.md`.

**Status: implemented and verified in isolation on one final image; awaiting the owner's review.** It was not deployed: live 8080 and the previews 18552, 18580 and 18590 were only read. Nothing was committed. M08 is not complete, and the final witness selection is the owner's.

### 8.1 Scope

- **Authorized by D-108:** *LocalStorage* and *PrivateReading* only, of four CNTR Class 1 files: P66 (Papyrus Bodmer II), 01 (Codex Sinaiticus), 03 (Codex Vaticanus) and 05 (Codex Bezae), for this pilot.
- **Imported:** John 7:52–8:12 of each file (14 loci: John 7:52–53 and 8:1–12). The adapter reads the whole file to describe its coverage, and imports nothing else.
- **Built:**
  - witness transcriptions as text versions of a new kind, with structured layers;
  - attestation evidence per witness and locus, by a documented rule;
  - two coverage records per revision (the source file, and what was imported);
  - locators in the work's scheme;
  - a witness passage view (API and CLI), kept apart from the reader, the translations, the counts and the alignment.
- **Not in scope:**
  - images or scans; NTVMR/INTF;
  - AI transcription or reconstruction, and any judgement of legibility by the worker;
  - other books, passages or witnesses;
  - public display;
  - deployment, commit or push; Bridge;
  - new packages, projects or infrastructure.

### 8.2 Sources and rights

| | CNTR Class 1 transcriptions |
|---|---|
| Files | `class 1/{P66,01,03,05}.txt` of `Center-for-New-Testament-Restoration/transcriptions`, read from raw URLs pinned to commit `4e743a41a4b2ca010ece53229cd272aa59b1efe6` (2026-10-01). Sizes and SHA-256: P66 169,178 B `d0139609…`; 01 1,595,386 B `5d558b28…`; 03 1,404,585 B `1c429a30…`; 05 848,926 B `f9608c49…` (4,018,075 B together). Verse lines: 836, 7,959, 7,140 and 4,230 |
| Terms, verbatim | README at the same commit: «Copyright © 2020-2026 by Alan Bunning. All rights reserved. Released under the Creative Commons Attribution-ShareAlike 4.0 International License (CC BY-SA 4.0).», with its attribution and share-alike summary. LICENSE.md is the CC BY-SA 4.0 legal code |
| Recorded, not resolved | The README's licence heading and `class 1/README.txt` say «Creative Commons Attribution 4.0 International (CC BY-SA 4.0)». The statement, the abbreviation and LICENSE.md say Attribution-ShareAlike. «All rights reserved» stands beside the grant |
| Rights evaluation | `ConditionallySuitable`. Local storage and private reading are `Allowed`. Public display, redistribution, lexical indexing and commercial use are `AllowedShareAlike`, which is not authorized. The three AI uses are `Unknown` (OQ-42) |
| Owner authorization | D-108: LocalStorage and PrivateReading of these four files only, recorded in each curated record separately from the evaluation |
| Attribution and changes | Every witness passage response carries the distributor (Alan Bunning / CNTR), the licence with its credit line, the commit anchor, the terms and source URLs and the file's SHA-256. The changes are stated in each curated record's evaluation notes: the stored file is unchanged; John 7:52–8:12 is converted into structured markup with every code kept; nothing is added, normalized or corrected. The response does not repeat that statement |

External requests used only the generic client identity. No images were fetched. Nothing was sent to any organization.

### 8.3 Design

| Area | Change |
|---|---|
| Adapter `cntr-mes` 1 | `CntrMesAdapter.cs`. The grammar is the CNTR's `MES.g4`; the codes follow the CNTR Technical Reference §1.2.1. Every line of the file is checked. Lines outside the passage are counted for the file's coverage and never imported; a line there that does not parse, repeats a reference or follows a higher verse is reported with its line number. Inside the passage every line must parse and be supported, or nothing is imported. Each unsupported sign is refused with its line and position: `[ ] _`; verse lines `+`, `+~`, `-~`; words prefixed `-`; a supplied word with damaged but no missing letters. Markup `schema` 3 keeps each code as written: breaks with their skip digits; line and verse remnants; damaged and supplied letters; nomina sacra and numeric abbreviations; alternate verse divisions; corrections with every hand; whole-verse absence `-`. The first-hand text leaves out supplied letters and words |
| Attestation rule `cntr-mes-verse` v1 | One attestation per witness and locus, all `Observation`, none filled in: a line with text → `PresentInSurvivingText`; a line `-` → `AbsentWhereCorrespondingTextSurvives`; no line in the file → `InsufficientEvidence` |
| Coverage | Two records per revision. `source_file` gives the lines of the file per book (text and verse-status lines, runs of consecutive verses), and outside the passage the lines that do not parse, repeat a reference or follow a higher verse. These are lines in the file, not the manuscript's extant coverage. `imported` gives the loci, segments, source codes and the loci with no line. The manuscript's extant coverage is `NotRecorded` |
| Model | Migration `20261120115554_WitnessTranscriptions`. `TextVersionKind.Transcription` with a required witness (`ck_text_version_witness`); `PublicationKind.TranscriptionSet`; the entities `Witness`, `WitnessAttestation` and `RevisionCoverage` (domain `TextualHistory`). Locator method `MesReference` v1 (`{BB}{CCC}{VVV}` → `John.c.v`); four mappings in `reference-schemes.json`. Siglum system Gregory-Aland; witness keys `ga-p66`, `ga-01`, `ga-03`, `ga-05` |
| Separation | `ReadableTextVersions` leaves out transcriptions. The reader, version details, counts endpoint, catalogue lists, alignment and research panel never show a witness, and no witness is the basis of a translation. Witnesses are read only through `GET /api/works/{work}/witnesses?from=&to=` and the CLI `witnesses`, with one column per witness and, at each locus, the state, evidence, rule and source code. Rights are checked per witness: a witness without PrivateReading is left out |
| Research panel | The Witnesses section says «Not shown in this panel» and explains that witness transcriptions are read separately, by reference; it no longer says that the copy holds no witness data (en/uk/ru) |
| `catalogue locators` | A `MesReference` mapping whose text version is not in the database (pilot not imported) is listed under `notImportedHere` instead of refusing the run (§8.5, defect W2) |
| Build context | A root `.dockerignore` with the same allowlist as `backend/Dockerfile.dockerignore`, for builders that do not read the Dockerfile-specific file. Without it the context would have been about 1.55 GB, including `data/`, `.git` and `backend/.env` |

### 8.4 Environment

- **Final image:** `religiontexts-api:verify-m08e-20261120` = `sha256:20583eec5c840f243d50b69b3fd8012cf84ae980bc89eaa3ca96f0511ab1ac09` (build 3).
- **One isolated Compose project, `rtm08e-pilot`:**
  - 10.208.140.0/24, loopback port 18600;
  - its own volume, env file and store copy;
  - several test databases in one PostgreSQL 18.6 instance.
- **The databases:**
  - `seed`, restored from a read-only dump of rtm08d-preview's verified state;
  - the upgrade databases `upgrade`, `upgrade2` and `upgrade3`;
  - the fixture databases `fx*`;
  - the empty-database paths `fresh` and `fresh3`;
  - the fault clones.
- **Images 1 and 2** were superseded. Image 1 had defect W1 and had been built before the last edit of a curated file; image 2 had defect W2. Every stage was run again on image 3.

### 8.5 Results on the final image

| Check | Result |
|---|---|
| Independent reference | `reference/mes-reference.js` extracts the passage separately from the C# adapter. It uses whole-word regular expressions built from `MES.g4`, not a recursive-descent parser. For each witness it gives the size, SHA-256, file and book coverage, and the state, source code, text, signs and corrections at every locus. The CLI witness passage on the upgrade path, the CLI on the empty database and the API each pass **354 of 354** comparisons |
| Upgrade (`upgrade3`, from the verified state of run 20261116-002) | One migration. The change is additive: one migration row; three new empty tables; `text_version.witness_id` null on all 8 rows; four check constraints replaced. The pre-M08 columns and the four M07 content checks are identical. Database 18,454,207 → 18,675,391 B |
| Real imports | 4 acquisitions, each with SHA-256 and size equal to the reference and anchor `CommitSha: 4e743a41…`. 4 imports `Succeeded` with 2 divisions and 14 segments; locators were recorded with the publication (14 each, `MesReference` v1). Digests: P66 `07f89442…`, 01 `52596892…`, 03 `4e27e998…`, 05 `e3b39672…`. 4 repeats `Unchanged` with the same revision ids. `catalogue locators` and `counts record` give `Unchanged`. First-hand characters: P66 253, 01 250, 03 252, 05 1,223 |
| Content | P66, 01 and 03 have text at 7:52 and 8:12 and code 7:53 and 8:1–11 as `-` (`AbsentWhereCorrespondingTextSurvives`); 05 has text at all 14 loci. Nothing was filled in from another version |
| Coverage | Source-file summaries equal the reference: lines, books, book order, runs, and the lines outside the passage that are duplicates or out of order. 0 unparsed lines after the W1 fix. Imported coverage: 14 loci, source codes, first and last line. Extant coverage: `NotRecorded` |
| Synthetic fixtures | Invented neutral text, book 99, witness `SYNTHETIC TEST`. The control f0 covers every supported sign. f0 and f1 (a break-only word) pass 35 of 35 checks each. f0r (CR LF) gives the same digest. 21 one-defect files (n01–n21) are each refused with their exact finding, and the corpus is unchanged after each. A changed dataset version is `Held` and validated; on one clone it is rejected (discarded; the current revision is byte-identical), on another published (the first revision is `superseded` and kept unchanged) |
| Empty database (`fresh3`) | 13 migrations. Source and rights rows restored (data only) from a read-only dump of rtm08d-preview. `batch run` gives the eight versions; the CNTR entry stays `Pending` and is skipped. `catalogue locators` records the eight versions' sets and lists the four pilot mappings under `notImportedHere`. After the pilot imports, every exported row equals the upgrade path: segments of all 8 versions, and the witnesses' segments, attestations, coverage and digests. The alignments of John and the Dhammapada are equal apart from ids, times and the digest, which covers revision ids |
| Regression | The alignments of John (222,381 B) and the Dhammapada (86,055 B) are byte-identical before and after the pilot. John is aligned across `engwebp`, `synodal` and `ukr1871` only. Batch readiness entries are identical except the curated notes. The four M07 checks are identical |
| Concurrency (clone `c13`) | Two imports of each of the four profiles at once: one published revision per text version, all eight results `Succeeded` with equal digests, 56 attestations, 8 coverage rows |
| Crash and recovery (clone `k13`) | A SYNTHETIC `pg_sleep` trigger slows attestation inserts, and the CLI container is killed while they run. Afterwards the revision is `importing`, with 14 segments, 0 attestations and 0 coverage, and the witness passage is empty. After the lease expired, a new import discarded the partial revision ("Unfinished import found by attempt 2") and published the same digest. No attestation of a non-published revision remains |
| Rights (clone `r13`) | `rights revoke cntr-05 PrivateReading` (SYNTHETIC reason). The witness passage then shows P66, 01 and 03 only; 05's stored rows are kept; the John alignment is unchanged |
| API (preview on 18600, `upgrade3`) | Witness passage: 354/354, equal to the CLI. Reversed range, two books or a chapter-only locus → 400; unknown work → 404; John 3:16–17 → 4 witnesses and 0 rows; Dhammapada → no witnesses. Reader, details and counts of `cntr-p66-john` → 404. The version list has 8 versions and no transcription. Smoke 66/66 |
| Research panel | Headless Chrome with its own throw-away profile and no clipboard. 9 cases: John 8:3 (Synodal), John 3:16 (WEB) and Dhammapada 1 (Müller), each in en, uk and ru. All pass: «Not shown in this panel» and the explanation; no witness name, no CNTR, and not the old «no data» sentence |
| Live and previews | Read only. Container ids, images, start times, restarts, status and volumes of 8080, 18552, 18580, 18590 and auxilium are identical at the start and the end; each `/health` answers 200. rtm08d-preview's database `final` is unchanged (18,470,591 B) |

**Defects found and fixed in this task:**
- **W1, adapter.** A word made of breaks only (`x{/}`, `{\}`) is valid under `MES.g4` (`glyph: (LETTER condition?) | break`) but was refused. Lines outside the passage were counted as unparsed (6, 7, 2 and 5 lines). Found by the independent reference on image 1.
- **W2, `catalogue locators`.** It refused every mapping on a database without the pilot, which broke the documented fresh-install order. Found by the empty-database path on image 2.
- **A guard** for a transcription with no line in the passage, which raised an invariant failure: it now gets a validation finding (fixture n20).
- **The first image** had been built before the last edit of the curated batch manifest.

Each fix was verified on the next image, and every stage was repeated on image 3.

### 8.6 Limits after this task

- **Only 14 loci of one passage** are imported per witness. The rest of each file is counted, not imported.
- **Not recorded:**
  - physical locators (page, column, line) beyond the breaks kept in the markup;
  - the manuscripts' extant coverage, dates and holding institutions.
- **The attestation rule is per verse.** It says nothing below the verse, and it does not evaluate readings.
- **The witness passage is API and CLI only.** No reader UI shows it, and public display is not authorized.
- **Not supported inside the passage:** CNTR verse lines `+`, `+~` and `-~`, and words prefixed `-`. Such a line refuses the import.
- **Licence wording.** The difference in CNTR's README (Attribution vs Attribution-ShareAlike) is recorded, not resolved.
- **Network.** About 82.8 MB were downloaded, close to the run's 80 MiB stop line for acquisitions. Each test database re-acquired the files in full: the downloader does not request compression.
- **Storage** is in `storage-report-ru.md`: +0.41 MB of database for the four fragments; estimates for whole John and for 10, 50 and 100 witnesses; proposed reductions, not made. The repeated `basis` text of each attestation is the largest of them.
- **`Down` of `20261120115554_WitnessTranscriptions`** was not run.

## 9. Witness transcriptions: the four CNTR witnesses over all of John (run 20261120-002, task 001)

**Written:** 2026-11-20 by the worker (Claude Code), Bridge run 20261120-002, task 001, under the owner's extension [D-109](DECISIONS.md#d-109) of D-108. Evidence (gitignored): `data/verification/20261120-002/` (`task001-report.md`, `storage-report-ru.md`, `checkpoints.md`, `run/`, `reference/`, `fixtures/`, `storage/`). **Status: verified in isolation on one final image (`sha256:240855409cfc…`); awaiting Codex's review and the owner's decision. M08 stays open.**

### 9.1 Scope

- The same four CNTR Class 1 files (P66, 01, 03, 05) at commit `4e743a41…`, reused from the store (SHA-256 checked, nothing downloaded). Only book 43 is imported; the other books of 01, 03 and 05 are counted in the file coverage only.
- The curated passage of the four profiles `cntr-*-john-pilot` is John 1.1–21.25 (879 loci, the chapter ends of engwebp, synodal and ukr1871 and of CNTR 01 and 03). Expected coverage: P66 21/836, 01 21/879, 03 21/879, 05 19/713.
- D-109 is recorded in the profiles' scope and in each publication decision. The rights evaluation and the D-108 authorizations are unchanged; public display and other uses are not authorized.

### 9.2 Design: what changed

- **W3 — a verse written in by the original scribe.** CNTR codes it `x{} {…}`: the first-hand (uncorrected) reading is empty and the original scribe's corrected reading has the verse (Technical Reference §1.2.1.7). It occurs at P66 John 17:16 (line 703) and 01 John 19:20 and 21:25 (lines 3701, 3779). Adapter `cntr-mes` 1 already parsed it with every reading; the guard of `Transcriptions.Validate` refused a text line without first-hand text.
  - The guard now accepts such a line when a correction's reading by the original scribe (hand "") has letters.
  - A line whose text is only in a later hand's reading (`x{} {} a{…}`) is still refused, with its own finding: CNTR treats later correctors as separate witnesses (§1.1.2). A line with no text in any reading stays refused.
  - The stored segment keeps the empty first-hand text and the full correction; the attestation is `PresentInSurvivingText` (observation), as the rule's basis (letters on the manuscript, not supplied) states.
- Unchanged: adapter `cntr-mes` 1, rule `cntr-mes-verse` 1, markup schema 3, digest method, schema and migrations. `SegmentMarkup.TextOf` was added as a static helper (never serialized).
- **Range extension.** The passage is part of the import configuration, so the widened profile is a new input: it is held (validated) while the fragment revision stays published, then published by the owner's decision, which supersedes and keeps the fragment revision. A repeat is `Unchanged`; a rejected input is refused when imported again.

### 9.3 Results on the final image

| Witness | Lines in John | Text / `-` / no line | Segments | Digest (first 16) |
|---|---|---|---|---|
| P66 | 836 | 822 / 14 / 43 | 836 | `afbf24215004c4ab` |
| 01 | 879 | 863 / 16 / 0 | 879 | `cf552a40e6239ed6` |
| 03 | 879 | 866 / 13 / 0 | 879 | `b0b4bbc63e5390f8` |
| 05 | 713 | 709 / 4 / 166 | 713 | `253e58f8064a8905` |

- **Independent reference** (`reference/mes-john-reference.js`, regular expressions from MES.g4, separate from the C# code): 20 504 / 20 504 checks on the upgrade path, the fresh path and the API.
- **Upgrade path** (a copy of the verified pilot): each full revision is held, then published; the fragment revision is superseded with its digest, segments, attestations and coverage unchanged; the full revision's John 7:52–8:12 cells equal the pilot's.
- **Fresh path:** the same digests, segments, attestations and coverage.
- **Regression:** the eight versions, both alignments, readiness and M07 checks are unchanged.
- **Synthetic fixtures:** written-in verses pass the hand-written checks; refusals (later hand only, `[`, `x{} {}`) store nothing and keep the fragment current; extension held → published; a narrower passage held → rejected → refused.
- **Interrupted import:** a full-John import killed in the evidence step leaves nothing readable; after the lease it is held and published with the same digest.
- **Smoke:** 66/66 against the preview on 18610.

### 9.4 Storage (measured)

- Four witnesses × all of John: +7 675 904 B of database on a fresh database. On the upgrade path, fragment → full adds +7 757 824 B. The two figures measure the same text on different databases and are not added.
- The whole database (8 versions, 4 full witnesses, history) is 26 875 583 B; a `pg_dump -Fc` is 1 285 549 B.
- About 45 % of the row data is sign markup. 55 % of the attestation row data is the repeated `basis` text.
- The previous forecast was 7.5–13.8 MB; the result is at its lower end. The deviations are explained in `storage-report-ru.md` §5, which also has the hosting scenarios, the WAL risk, the selection filters, a retention proposal and a cleanup candidate list (nothing deleted).
- *Errata of 2026-11-20 (run 20261120-003, §10.5).* The report's comparison with Codex's 12–18 MB estimate used the database-only delta, although the estimate included the source files. The report's hosting total of "≈ 4.1–4.2 GB per server" is withdrawn. The measurements above stand.

### 9.5 Limits after this task

- Public display and other uses are not authorized; the CNTR licence wording difference is still unresolved (Р14).
- Extant coverage, folios, dates and physical locators are not recorded. A missing line means insufficient evidence, not absence.
- The witness passage is API and CLI only, at most 500 loci per request (John takes two).
- Three image builds were needed (W3, then a defect in its first fix). Docker VHD growth reached 1.969 GiB against the task's 2 GiB limit; the projection before the third build was not written down.
- The SYNTHETIC fault table and trigger stay in the test database `j_k`.

## 10. Release scope, research gaps, backup and restore, and storage errata (run 20261120-003, task 001)

**Basis.** The owner-approved goal of Bridge run 20261120-003. It covers M08 only and excludes:
- corpus expansion beyond approved sources, and new authorizations;
- original manuscript research or invented parallels;
- public use, external messages and scans;
- new packages, infrastructure or projects, and Bridge changes;
- destructive cleanup, deployment, commit and push.

The final release scope, its exceptions and M08 acceptance belong to the owner.

**State: done in isolation; nothing approved.**
- No code change, no image build, no import, no new dataset. The image `sha256:240855409cfc…` was reused.
- Live (8080), the previews (18552, 18580, 18590, 18600, 18610) and `auxilium` were only read.
- New: one Compose project `rtm08g-restore` (127.0.0.1:18620), with two test databases `r_main` and `r_neg`.
- Evidence (gitignored): `data/verification/20261120-003/`. The Russian reports are `task001-report.md`, `corpus-release-review-ru.md`, `research-gaps-ru.md` and `storage-correction-ru.md`.

### 10.1 Release scope (proposal, not approved)

**Proposed scope:** 5 works, 12 versions:
- 8 editions and translations: `synodal-matthew`, `-mark`, `-luke` and `-john`; `engwebp-john`; `ukr1871-john`; `vri-dhammapada`; `muller-dhammapada`;
- 4 witness transcriptions of John: `cntr-p66-john`, `cntr-01-john`, `cntr-03-john` and `cntr-05-john`. These are four transcriptions of one work, not new works or translations.

**Where the numbers come from.** The exact quantities, digests, coverage and source files were read only, from the candidate verified in run 002 (`scripts/release-facts.sql`). Nothing was re-downloaded or re-imported. They are in `corpus-release-review-ru.md` §1 and `release/m08-release-manifest-proposed.json`, which no code reads.

**Three separate fields.** Release inclusion, rights and technical readiness are kept apart:
- inclusion is *proposed*;
- rights are LocalStorage and PrivateReading only (D-102/D-103, D-106, D-107, D-108/D-109);
- technical readiness is *imported, published and verified in isolation, backed up and restored; not on live*. *Erratum (run 20261120-004): wrong for `synodal-john`, which has been on live since M04 (D-102, D-103) and is unchanged there; the other 11 versions are not on live. Run 003's `corpus-release-review-ru.md` §1 («на живом стеке отсутствует» for all 12) has the same error; that evidence file is kept unchanged.*

**Points the owner should know:**
- **`ukr1871`.** The package id is not an edition date. The package title says "1905", and no date is recorded.
- **Differences from INITIAL_CORPUS and the ROADMAP (O1–O8).** These are a proposal to the owner. They are: no P75, SBLGNT or RP2018, Thomas, or MN 10 ↔ MA 98; the Dhammapada in place of the Buddhist pair; no parallels; no physical locators or manuscript records.
- **The machine manifest.** `first-batch.json` is unchanged. `batch readiness` on the restored copy shows 8 `Authorized` entries and 12 `Pending`, `Deferred`, `Blocked` or `Excluded`. The witnesses come only through their own profiles; the `cntr-john-witnesses` entry stays `Pending`.
- **Finding, not changed.** The `russyn` PrivateReading authorization row still carries the first task's basis text ("read the imported Gospel of John privately"). D-106 acts through the profiles' import scope. This is decision Р22.

### 10.2 Research data gaps

The full table is in `research-gaps-ru.md`. It has requirement, source, available facts, rights or decision, state, effect on acceptance and a proposal.

**Gospel parallels: none in the authorized data.**
- The authorized packages have no `<r>` parallel references. `russyn` and `ukr1871` have no cross-references in the Gospels.
- `engwebp` John has 33 translator cross-references, mostly to Old Testament quotation sources. Three of them point into the corpus: 7:52 → Matthew 4:13–16; 15:20 → John 13:16; 18:9 → John 6:39. They are kept as segment markup (`crossref` notes with `tgt`); they are not parallels and not relations.
- No openly licensed machine-readable Eusebian canon dataset was found. The bombaxo compilation has no licence and is based on the later Nestle-Aland revision; Wallraff's edition could not be checked.
- Public-domain harmonies on Project Gutenberg were not verified, because the site was in maintenance.

**Dhammapada correspondences: none in the authorized files.**
- VRI's 191 notes are edition variants. PG #2017 omits its notes and index.
- Ānandajoti's *Comparative Edition* (4th ed., 2020) and *Parallels to the Dhammapada Verses* list parallels whose other ends are outside the corpus. The site's 2013 notice says CC BY-SA 3.0. Part of the 4th edition's additions came through Buddha Nexus, which relates to D-076. Deferred.

**Manuscript records (LIB-11): collected with citations, not modelled.**
- **01** (British Library catalogue, fetched 2026-11-20): Add MS 43725; John at ff 247r–260r (14 folios); dated 325–374. Other parts are in Leipzig UB, NLR St Petersburg and St Catherine's.
- **03, P66 and 05** (INTF data of 2026-10-22, `CHRISTIAN_WITNESSES` §2): Vat. gr. 1209; P. Bodmer II with Dublin and Köln parts; Cambridge UL Nn. 2.41.
- **Dates differ by source and are kept attributed.** For 01: BL 325–374, INTF IV.
- **Not obtained:** the holding catalogues of P66 and 05 (Pinakes timeout, CUDL 403).
- **No model fields.** The `witness` model has no holding, shelfmark or date fields.

**Extant coverage and physical locators.**
- Extant coverage is known only at book level. File and import coverage is not extant coverage.
- CNTR's page, column and line breaks are relative and kept as markup; no physical address is derived from them.
- The sources that map verses to folios and lines (NTVMR TEI, the Codex Sinaiticus XML) are not permitted (OQ-43; NC-SA, unauthorized).

**Process error, disclosed.** One DigiVatLib page under a robots-disallowed path (`/*/detail/*`) was fetched in the same batch as its `robots.txt`, before that file was read. Its content is not used.

### 10.3 Backup and restore (criterion 6, DATA-09)

Runbook `backup-restore-runbook.md`; results `backup-restore-results.json`: **PASS**.

| Step | Result |
|---|---|
| Backup of `rtm08f-john/j_up` (read-only) | Fingerprint equal before and after the dump. `pg_dump -Fc` 1 285 549 B in 497 ms. The 9 files the dump names, 11 226 887 B, copied and re-hashed. Non-secret configuration, image ids and curation (image = working tree, 17 files). `MANIFEST.json` covers 25 artifacts. 12 766 396 B in 8.4 s; verification 37/0 |
| Restore into a new empty target | Project `rtm08g-restore`, new random credential, empty `r_main` (0 tables), PostgreSQL 18.6 like the source. `pg_restore` took 820 ms; `migrate` reported no pending migrations. 22.7 s in all. The API mounts only the restored store, read-only |
| Checks | Health 200/200. Fingerprint identical. Release facts equal (12 versions, 16 revisions with 4 superseded, 9 737 segments, 3 572 attestations, rights and provenance). 12/12 `import validate` against the restored store, `sameAsPublished`. Fingerprint unchanged after them. 253/253 API responses equal to the source's. Witness passage 20 504/20 504. Smoke 66/66 |
| Negative | A missing file and an altered file (same size) are refused by `verify-backup.sh` and by `import validate`; the control passes. A second restore (`r_neg`) is identical; a real re-import of P66 there is `Unchanged`, with the same revision |

Two printed comparisons in the scripts were naive: "DIFFER", which was only the hash list format, and "false", which was only JSON key order. The normalized checks passed. Both lines were corrected after the run (runbook §2).

### 10.4 M08 acceptance matrix after run 20261120-003

| # | ROADMAP criterion | State |
|---|---|---|
| 1 | The initial corpus is imported end to end, with provenance and licenses | **Not met as specified.** The 12 proposed versions are imported with provenance and licences, in isolation only. The rest of INITIAL_CORPUS is not. Whether the proposed scope stands for M08 is the owner's decision (Р20, Р21). Nothing is on live *(erratum, run 004: except `synodal-john`, on live since M04)* |
| 2 | A text without a rights evaluation is refused | Verified in isolation (§3.5 S10; rights revocation again in §8) |
| 3 | Re-importing is idempotent and identifiers stay stable | Verified in isolation (§3, §6–§9). Again on the restored copy: P66 `Unchanged`, same revision |
| 4 | A restart during an import is recovered | Verified in isolation (§3.5, §5.4, §8, §9) |
| 5 | Stored file hashes verify | Verified in isolation. Again on the restored store: 12/12 validate, and an altered file is refused |
| 6 | Backup and restore have been run once | **Run once in isolation: PASS** (§10.3). Not on live, not scheduled |

| Scope item | State |
|---|---|
| Witness transcriptions with physical locators, lacunae and coverage (IMP-11) | **Partly.** Implemented: lacunae and signs as markup, file and import coverage, four witnesses. Unavailable: physical locators. Prepared at book level only: extant coverage |
| Attestation data (TXH-02) | Implemented for 4 witnesses × 879 loci |
| Source-attested parallels (LIB-17) | **Not implemented**: none in the authorized data (proposal Р23) |
| Manuscript records: holding, shelfmark, dates (LIB-11) | **Not implemented**: facts collected with citations; no model fields (proposal Р24) |
| Backup and restore procedure (DATA-09) | Documented and run once in isolation |

**M08 stays open.** Its acceptance belongs to the owner.

### 10.5 Storage errata (explicit, not a silent replacement)

`storage-correction-ru.md` corrects run 002's `storage-report-ru.md` (§1, §5, §6.2) and `task001-report.md` §6. Their files are unchanged.

**The forecast comparison.**
- The 7 675 904 B is the database delta of the four imports.
- With the four source files (4 018 075 B), the comparable figure is **11 693 979 B ≈ 11.7 MB**. That is 2.6 % below the lower end of Codex's 12–18 MB estimate, not "35–57 % below".
- The schema and fixed base (10 729 151 B), the source and rights registration, the eight versions, the repeats and the upgrade-path history are listed separately and not added.

**The hosting total.**
- "≈ 4.1–4.2 GB per server" is withdrawn, because image layers, service databases, upgrade overhead, the OS and Docker Engine were not reconciled.
- Hosting sizing is deferred by the owner. No new total or tariff was calculated.

**This run's measurements**, kept apart and not added:
- backup on the host: 12 766 396 B;
- restored cluster directory: 128 061 436 B, containing `r_main` 26 777 279 B, `r_neg` 26 818 239 B and 3 WAL segments;
- restored store: 11 226 887 B;
- negative copies: 22 284 596 B;
- Docker VHD growth: 33 554 432 B;
- new data: 0 B.

**Cleanup candidates** are a proposal only; nothing was deleted.

### 10.6 Limits after this run

- The proposed scope is not approved, and nothing is on live. The live stack still has one dataset and John only. *(Erratum, run 004: "nothing is on live" means none of the 11 other versions; `synodal-john` is on live.)*
- Parallels, manuscript records and physical locators are not implemented. Each needs an owner decision, and parallels and manuscript records also need code.
- The backup was run once, manually, on one host. There is no schedule, retention, off-host copy or encryption. Images are referenced by id, not exported.
- Project Gutenberg, Pinakes, CUDL, codexsinaiticus.org and De Gruyter could not be read in this run. The facts that depend on them are marked unverified.

## Planning update after run 20261120-003: D-111 (2026-11-20)

The owner approved a dedicated Text relationships block spanning M11–M12. Source-attested parallels are moved out of M08 acceptance into that block and remain **not implemented**. Earlier dated gap/acceptance tables and pending alternatives concerning parallels are superseded only on this scheduling point. M09 reviews placement/navigation and honest unavailable states, not the full relationship UI. Concept, scenarios, provisional types, evaluation and UI mockup require owner review before the block is implemented. This does not accept M08, approve its entire proposed corpus, waive manuscript metadata/physical locator decisions, authorize sources/AI use, or trigger deployment. See ROADMAP and DECISIONS D-110/D-111.

## 11. Final acceptance candidate (run 20261120-004, task 001)

**Goal** ([D-112](DECISIONS.md#d-112)): bring M08 to a fully verified, reviewable final acceptance candidate. Final acceptance and release stay the owner's. This section records what was built and verified. The acceptance report is [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md), and the rollout plan, not executed, is [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md). Evidence (gitignored): `data/verification/20261120-004/`, with checkpoints C0–C5 in `checkpoints.md`.

### 11.1 What changed

- **One source of truth for the release.** `Curation/Corpus/first-batch.json` names the release `m08-release-candidate` with its 12 entries. `cli batch readiness` reports the release complete only when all 12 are published and up to date.
- **Manuscript records (LIB-11).** These are the witness facts model (DOMAIN_MODEL note of 2026-11-21): `WitnessHolding` and `WitnessDateClaim`, migration `20261120201210_WitnessRecordsAndRestatements`, `cli witnesses record` and `witnesses show [<witness>]`, and `GET /api/witnesses[/{key}]`. The curated `Curation/Library/witnesses.json` holds 12 holdings and 6 production date claims of P66, 01, 03 and 05, each copied from a cited record, with 4 new bibliographic references. Every quotation was checked against the kept source pages: `checks/verify-quotes.txt`, 72 of 72. A manuscript's date is never a work's date.
- **The `russyn` PrivateReading basis under D-106.** `cli rights record ebible-russyn` restates the owner authorization of 2026-10-26 with the D-106 basis. The old row becomes `superseded` and is kept. Every verdict outcome is unchanged. This reflects D-106 and grants no new permission. *Side effect:* the recomputed LocalStorage reason text loses a doubled final period of live's M06 text.
- **Backup scripts version 1** (`scripts/backup/`). They are fixed scripts with exit codes 0 PASS, 1 FAIL and 2 STOP, and a JSON result. The scripts are `backup.sh`, `verify-backup.sh`, `restore.sh` and `verify-restore.sh`, with `selftest.sh`, `fingerprint.sql` and `release-facts.sql`. Run 003's evidence script printed some failures but exited 0; version 1 replaces it.
- **One defect, found and fixed in this run.** On build 1, `/api/witnesses` listed no transcriptions, because `ReadableTextVersions.Query` excludes them by design. `GetWitnessRecords` now applies the witness passage's rule. That one file is the only difference between the two builds.

### 11.2 The final candidate

| Item | Value |
|---|---|
| Image | `religiontexts-api:verify-m08h2-20261120`, ID `sha256:1d137a7a17c125269f4925e20cb4d18da1359d0b637c9e92cd1079525768c69b`, 179 050 960 B, built 2026-11-20T22:52Z from the uncommitted working tree on `7bc6e2b` (M07). Build 1 `sha256:c9eb405d…` is superseded (§11.1) |
| PostgreSQL | `postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6`, 18.6 |
| Isolated project | `rtm08h-final`: test databases `f_up`, `f_neg`, `f_fresh` and `f_rst` |
| Preview | http://127.0.0.1:18630 (`f_up`) and http://127.0.0.1:18631 (`f_rst`, the restored backup) |
| Migrations | 14: the 8 of M07 and 6 of M08 |
| Corpus | 5 works, 12 versions. 9 681 segments, 3 516 attestations, 9 source files (11 227 189 B), 9 bibliographic references, 12 holdings, 6 date claims, 18 approved authorizations and 1 superseded |

**The 12 versions** (all identical on the upgrade path `f_neg`, the fresh path `f_fresh` and the preview `f_up`):

| Version | Kind | Language | Adapter | Divisions / segments | Characters | Content digest | Source file (SHA-256) |
|---|---|---|---|---|---:|---|---|
| `synodal-matthew` | translation | ru | `ebible-usfx` 2 | 28 / 1071 | 99 251 | `4d455341…` | `32b2f254…` |
| `synodal-mark` | translation | ru | `ebible-usfx` 2 | 16 / 678 | 62 122 | `5ec504ee…` | `32b2f254…` |
| `synodal-luke` | translation | ru | `ebible-usfx` 1 | 24 / 1151 | 106 013 | `8870db04…` | `32b2f254…` |
| `synodal-john` | translation | ru | `ebible-usfx` 1 | 21 / 879 | 79 694 | `5d684d72…` | `32b2f254…` |
| `engwebp-john` | translation | en | `ebible-usfx` 3 | 21 / 879 | 95 697 | `927e5c4a…` | `5f761862…` |
| `ukr1871-john` | translation | uk | `ebible-usfx` 3 | 21 / 879 | 76 712 | `e5b5ded9…` | `63857221…` |
| `vri-dhammapada` | edition | pi-Latn | `vri-cst` 1 | 26 / 423 | 41 710 | `92d025c6…` | `17bd8e40…` |
| `muller-dhammapada` | translation | en | `gutenberg-text` 1 | 26 / 414 | 62 119 | `5bb25fca…` | `f2d09ebf…` |
| `cntr-p66-john` | transcription | grc | `cntr-mes` 1 | 21 / 836 | 66 381 (first hand) | `afbf2421…` | `d0139609…` |
| `cntr-01-john` | transcription | grc | `cntr-mes` 1 | 21 / 879 | 81 453 (first hand) | `cf552a40…` | `5d558b28…` |
| `cntr-03-john` | transcription | grc | `cntr-mes` 1 | 21 / 879 | 83 579 (first hand) | `b0b4bbc6…` | `1c429a30…` |
| `cntr-05-john` | transcription | grc | `cntr-mes` 1 | 19 / 713 | 68 193 (first hand) | `253e58f8…` | `f9608c49…` |

**Source drift.** eBible republished two packages after they were verified.
- **`engwebp` on 19 Nov 2026:** `5f761862…`, 3 316 001 B; it was `cb45e610…`. In John, 35 verses differ only in Strong's `w s=` markup, and the text of all 879 verses is identical (`sources/engwebp-20261119-john-drift.json`). Because the digest covers markup, `engwebp-john` is `927e5c4a…`; run 003 had `a8f3cbc5…`.
- **`russyn` on 30 Oct:** `acd20004…`. Live keeps `32b2f254…` (Р3). The four Gospels' digests are the same from both packages, as the fresh path shows.

### 11.3 Verification on the final image

| Path | What was run | Result |
|---|---|---|
| Upgrade from live M07 (`f_neg`) | Read-only dump of live → empty database; 6 migrations; restatement; 8 real acquisitions; the curated sequence with repeats; readiness; validate 12 | Restored fingerprint = live; every M07 column of all 40 tables = live after migrating; restatement `Recorded` then `Unchanged`, verdicts unchanged; acquisition hashes = `f_up`'s; all repeats `Unchanged`; release complete; 12/12 `sameAsPublished`; facts = `f_up` (0 differing fields); smoke 66/66 |
| Preview (`f_up`) | Upgraded on build 1, everything again on build 2 | All `Unchanged`; transcriptions listed; smoke 66/66; build-1 API vs run 003: 219 equal, 40 differ, all explained (`run/s3/api-diff-h1-vs-run003.json`) |
| Fresh (`f_fresh`) | 14 migrations; the 8 other datasets' source rows seeded; a real first `acquire ebible-russyn`; the sequence | `russyn` registered with the restatement at once; all 12 digests and both alignments = the upgrade path |
| Backup and restore (`f_neg` → `f_rst`) | `backup.sh` → `restore.sh` into a new empty database and store → an API on the restored data (18631) → `verify-restore.sh` | 18/18, 8/8, 33/33 (fingerprint, facts, 9 files, 12 validations, 259 of 259 API reads equal to `f_neg`'s, smoke 66/66); self-test 28/28; 11 of 11 negative cases as expected |
| Negatives (`f_neg`) | Witness facts: changed value, unknown reference, whole + part; unknown rights; unsupported markup; revocations | Refused with nothing written; an RS holding stored and not served; unknown rights refused before any download; two failed import jobs, corpus unchanged; a revoked use hides the version or the transcription and is not re-approved |
| Restart and recovery | An unplanned host reboot (2026-11-21T12:33Z) and a deliberate SIGKILL of PostgreSQL and both APIs | WAL recovery; all four databases' whole fingerprints unchanged; both APIs ready; smoke 66/66 on both |
| UI | Headless Chrome, 9 cases (John 8:3, John 3:16, Dhp 1:1 × en/uk/ru) | 9/9 |
| Protected stacks | Identity and health of live, the previews and `auxilium`, before, after the reboot and at the end | Unchanged; live fingerprint = C2 at every reading |

Criterion 4's restart *during* an import (job lease recovery) was not repeated on this image. Its evidence is from runs 001 and 002 (§3.5, §5.4, §8, §9). The import job and import command code is not among the files changed in this run (`checks/files-changed-in-run004.txt`).

### 11.4 M08 acceptance matrix (revised for this candidate)

| # | Criterion | State |
|---|---|---|
| 1 | Initial corpus end to end, with provenance and licences | **PASS for the agreed scope** (12 versions, D-112 goal). The rest of INITIAL_CORPUS (O1–O8) is an **agreed limitation, deferred** |
| 2 | A text without a rights evaluation is refused | **PASS** (§11.3 negatives) |
| 3 | Idempotent re-import, stable identifiers | **PASS** (every path; repeats `Unchanged`, same revisions) |
| 4 | Restart during an import recovered | **PASS**: crash recovery on this image; mid-import recovery from runs 001 and 002 on unchanged import code |
| 5 | Stored file hashes verify | **PASS** (acquisitions, validate 12/12, backup and restore copies, negatives) |
| 6 | Backup and restore run once | **PASS** in isolation on this image; not on live, not scheduled |
| IMP-11 | Transcriptions with physical locators, lacunae and coverage | Lacunae and coverage **PASS**; physical locators an **agreed limitation, deferred** (no permitted source) |
| TXH-02 | Attestation data | **PASS** (4 × 879) |
| LIB-11 | Manuscript records | **PASS** (12 holdings, 6 date claims, cited) |
| LIB-17 | Source-attested parallels | **Agreed limitation, deferred** to M11–M12 (D-111) |
| DATA-09 | Backup and restore procedure | **PASS** for M08 databases. Open item: version 1 does not support the M07 schema (§11.5) |

Machine form: `data/verification/20261120-004/acceptance-matrix.json`. **M08 is not accepted.** Its acceptance belongs to the owner. *(As of 2026-11-21. The owner accepted M08 on 2026-11-22, [D-113](DECISIONS.md#d-113).)*

### 11.5 Limits and open items after this run

- **Backup scripts and the M07 schema.** `release-facts.sql` reads M08 tables. On live it fails with `relation "witness" does not exist` (a read-only check). The runbook therefore backs up M07 and rolls back with the manual procedure rehearsed in this run.
- **`identityBasis` is outdated** (*resolved in run 20261121-001, §12: served as `{asOf: "Registration", text}`*). Each witness's identity text, recorded in run 001, says that no date or holding is recorded. It is immutable by design, so a correction needs a design decision. The UI does not show it; the API does.
- **Physical locators:** no folio, page or line is recorded, because no permitted source gives them.
- **Gaps in the manuscript data:**
  - the shelfmark of 01's leaves at St Catherine's is unknown (null): the British Library record gives none;
  - Pinakes timed out, and CUDL answered 403;
  - the INTF values come from the M02 research record and were not re-read (NTVMR access restricted; OQ-43);
  - P66's INTF entry abbreviates the Dublin institution as "CBL"; the full name "Chester Beatty Library" is cited from the same catalogue's P45 entry (P45 itself is not imported);
  - 03 and 05 are recorded as "Whole", as the INTF states;
  - the CUL date "Late 4th/early 5th Century C.E." is stored as 300–499 at century precision, with the expression kept.
- **Source drift** (§11.2): a rollout imports only packages whose hash was verified.
- **`acquire` before refusal.** It registers the dataset and its rights evaluation before it refuses an unknown or denied LocalStorage. No authorization, version or file is written.
- **Resources:** the Docker VHD grew by 2.05 GiB against a 2 GiB budget (about 48 MiB over). Compaction or pruning needs the owner.
- **Not done:** live deployment, commit and push. A local backup on the same disk is not off-site disaster recovery. Hosting sizing is deferred.

## 12. Rework after Codex REVIEW-001 (run 20261121-001, task 001)

**Design choice for finding 2.** The witness identity stays immutable: `Witness.HasIdentity` compares the identity basis,
so rewriting it would make re-imports refuse. Its text is a record of the registration, so the read contracts state
that. This is the minimal explicit contract the owner's prompt preferred:
- `identityBasis` is `WitnessIdentityBasisDto(AsOf = "Registration", Text = <stored text>)`;
- the current state is derived only from the displayable (V/VA) records, by one shared rule;
- a passage column gains `HoldingsUnknown` and `Undated`, and a witness record gains `ExtantCoverage` (`NotRecorded`).

Rejected options:
- a schema field for a "current" basis: it would need a migration and a curated value, with no source;
- substituting words in the text: fragile, and it alters a recorded statement.

**Verification.** See [M08_ACCEPTANCE_REPORT §7](M08_ACCEPTANCE_REPORT.md#7-rework-after-codex-review-001-bridge-run-20261121-001)
and `data/verification/20261121-001/findings-resolution.md`. In brief:
- API before/after on the same database: 252/260 identical, 8 witness routes equal once the fix is undone;
- present and absent cases checked;
- the text equals the stored one;
- fingerprints, release facts and `import validate` unchanged with build 3 (`sha256:2b0f4abf…`).

**Matrix (§11.4) after this run:**
- unchanged, except DATA-09: the self-test now also passes on a path with spaces (REVIEW-001 finding 1);
- the read APIs: the witness contracts now agree with the records;
- open items: OI-1 stays an explicit limitation, and OI-2 is resolved.

**M08 is not accepted.** *(As of 2026-11-21. The owner accepted M08 on 2026-11-22, [D-113](DECISIONS.md#d-113); see §13.)*

## 13. Release preparation after acceptance (run 20261122-001, task 001)

*2026-11-22, after [D-113](DECISIONS.md#d-113). Isolated; build 3 and the release package unchanged; no code change.*

**Follow-up 1: the release package check depended on order.**
- *Cause, reproduced:* run 20261121-001's recheck compared a `sort`ed list made under `en_US.UTF-8` with one made under
  `C`. The first entry is `./config/…` in one and `./MANIFEST.json` in the other, so the comparison said DIFFERENT. Every
  file still passed `sha256sum -c`.
- *Fix:* `data/verification/20261122-001/checks/tree-check.js` builds a map of path to SHA-256 and walks the tree. It
  reports missing, extra and changed files, and stops on a malformed or duplicate line, an unsafe path or a non-regular
  file.
- *Fixtures, on copies (17/17):*
  - a different order or locale passes, and so does an empty extra folder, which holds no file;
  - a changed, deleted, added or renamed file fails, and so does a file in an added subfolder;
  - a malformed, duplicate, empty or bad-hex list stops the check, and so does a missing folder.
- *Real package:* 21/21 against the run-001 list, a `C` list and an `en_US` list. The corrected recheck passes 32/32
  under both locales.

**Follow-up 2: the auxiliary restore API 18631 had stopped.**
- *Evidence:* its last log line is 15:08:45Z on 2026-11-21. Then:
  - 15:08:46.59Z: a power action from the Start menu (Windows event 1074);
  - 15:08:46.91Z: Docker Desktop logged `engine linux/wsl shutdown requested`, then `starting graceful shutdown`;
  - 15:08:49.60Z: Windows entered sleep.

  The Docker Desktop backend was silent until it started again at 20:23:01Z. The container finished at 20:23:09Z with
  exit 255: it had not been stopped cleanly.
- The 17 `unless-stopped` containers restarted at 20:23:13Z; it did not, because its policy is `no`. The next sleep
  repeated this: the shutdown request at 23:23:47.7Z, sleep at 23:23:50Z, the start at 11:06:06Z on 2026-11-22.
- PostgreSQL recovered from an unclean stop in both stacks, and every fingerprint was unchanged.
- Excerpts: `data/verification/20261122-001/run/s2/docker-desktop-log-excerpt.txt` and
  `run/s0/aux-restore-observed/`.
- *Not established:* why Docker Desktop stops its engine at sleep, and what started Docker Desktop again. Neither was
  investigated further.
- *Action:* the same container, its identity checked, was started with `docker start`. It answered ready in 3 s;
  `verify-restore.sh` passed 32/32; the `f_rst` fingerprint was unchanged.
- *Proposed, not applied:* `docker update --restart unless-stopped` on that container. The global Docker settings are
  not touched.

**Rollout rehearsal.** All of [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md), with R-SWITCH and R-DB, was run on
prefixed stand-ins. The record is §3.1 there.
- The window took 24 s; smoke 66/66.
- The 12 versions are equal by content to the package and to the preview.
- UI 49/49.
- R-SWITCH returned every API read to its step 0 capture. R-DB reproduced G-LIVE.

**Unchanged (`s4-final-checks.sh`, 17/17):**
- live G-LIVE, the protected containers and volumes, health 8/8;
- `f_up`, `f_fresh`, `f_rst` and `f_neg`;
- the 260 API reads of the preview and its smoke 66/66;
- the package's 21 files and MANIFEST, the live store, the earlier evidence;
- git HEAD, with nothing staged.

**Release still needs** the rollout authorization, the explicit `engwebp` choice (Р28), and commit and push.

## 14. Release on live, commit and push (run 20261122-002, task 001)

*2026-11-22, under the owner's instruction [D-114](DECISIONS.md#d-114). The record of each step is
[M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002).*

**How the commands were controlled.**
- The live blocks (`s3-release.sh` with `lib-release.sh`) are the rehearsed phases of §13 with the live names.
- Before anything ran, the diff against the rehearsal and an inventory of every write were checked against the runbook.
- 20 files were frozen by SHA-256: the blocks and every tool they call. A runner refused to start a phase if any of them
  had changed.
- Writes were limited by allow-lists:
  - four exact SQL statements;
  - one `.env` line;
  - three tags;
  - `stop` and `up` of `api` only.

**Results.**
- The step 0 capture of the 73 live API reads was byte-equal to the rehearsal stand-in's.
- The API was down 20.2 s.
- `restore.sh` 8/8; `verify-restore.sh` 32/32; smoke 66/66.
- Against the preview 18630:
  - 228 of 259 reads byte-equal;
  - the other 31 equal after normalizing identifiers and times;
  - with digests kept, only the `digest` of the two alignments differs, because it hashes revision IDs.
- 12/12 versions equal by content to the package and to `f_up`. Witnesses as accepted; UI 49/49.
- The backup after the release: 18/18, verified 33/33, its fingerprint equal to the package's.
- `religiontexts_m07_20261122` is unchanged (= G-LIVE). PostgreSQL is the same container with the same start time.

**Unchanged after the release (`s4-post-checks.sh`).**
- The other containers and volumes, health 9/9.
- `f_up`, `f_fresh`, `f_rst` and `f_neg`.
- The 260 preview reads.
- The package, the old store and the earlier evidence.

The first run of these checks failed one item. Codex had added `run/codex-independent/` to run 20261122-001's folder
during its review, so the folder's size had grown. The check now counts that folder apart, and every other file there is
unchanged.

**Order-independent package check.** It is now in the repository as `scripts/backup/tree-check.js`. Only its header and
recorded tool name differ from the verified copy. Rerun from the repository, it passes the 17 fixture cases and the
package 21/21.

**Commit.**
- Before committing, the source files in the working tree were compared with the files built into build 3. Only
  documentation and verification scripts differ. Build 3 was not rebuilt.
- The commit was pushed normally to `origin/main`.
- The hash and the remote check are in `data/verification/20261122-002/task001-report.md` (gitignored).
