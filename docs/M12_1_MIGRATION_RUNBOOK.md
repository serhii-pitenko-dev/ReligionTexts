# M12.1 runbook — moving the M11 results into the unified database

> **Do not execute this runbook as written (2026-12-24).** An external review found, and a check of the files confirmed:
> - **The order cannot pass.** `preflight.sh` requires the migration, the tables and the rights in stages 1 and 3; the migration comes in stage 6. The rehearsal of stage 5 restores a backup without the rights of stage 3. Stage 3 names the wrong image for new permissions: an image reads only the curated records published inside it.
> - **The API comparison can pass falsely.** `api-sweep.sh` accepts the same address twice, a short list and identical "unavailable" answers, and deletes the bodies that stage 8 needs.
> - The reviewer of stage 0 no longer exists.
>
> The corrected sequence is part of feature 0003: [known defects](../specs/0003-similar-passages-unified-database/spec.md#known-defects-of-the-runbook). The text below is unchanged, apart from the project name (0001). Its facts and criteria (§1 to §3) are the input of that feature.

**Status: prepared, NOT executed. It authorizes nothing.** Written in Bridge run 20261224-001, task 001 (2026-12-24).
No stage below has been run against a live container, database or deployment. Each stage that writes needs the owner's
separate approval after the coordinator's review (goal of run 20261224-001: «No live cutover until owner separately
approves after coordinator review»). The tooling was tested only on isolated synthetic databases
(`data/verification/20261224-001/task001/evidence/isolated-run/summary.tsv`, 89 of 89 checks).

Related: [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md) · [D-127](history/architecture/ARCHITECTURE_DECISIONS.md#d-127) ·
tooling `scripts/migration/m11-unify/` ([README](../scripts/migration/m11-unify/README.md)) · backups `scripts/backup/`

## 1. Inputs (observed read-only on 2026-12-24; re-read in stage 1)

| Item | Value |
|---|---|
| Source | `rt-m11-analysis-db-1`, database `rt_m11_analysis`, PostgreSQL 18.7, pgvector 0.8.7, dblink 1.2, schema version 3, system id 7716885870668607531, 634 MB (664,352,447 B), image `sha256:73832c22…1edda09`; read-only role `rt_m11_reader` (SELECT on 27/27 tables and 4/4 views, **not** on the 7 sequences); owner `rt_m11` |
| Not a source | `rt_m11_statecheck` in the same cluster (a state-check copy of run 20261208-001; 12 tables) |
| Stand target | `rt20261208-m11-postgres-1` / `religiontexts`, PostgreSQL 18.6 (no pgvector), system id 7716884935005020203, 38 MB; API `rt20261208-m11-api-1` image `sha256:5b6e37d1…f9a0ac` on 127.0.0.1:18730, reading the source through `ConnectionStrings__Analysis` |
| Main target | `religiontexts-postgres-1` / `religiontexts`, PostgreSQL 18.6 (no pgvector), system id 7700905535366242347, 41 MB; API `religiontexts-api-1` image `sha256:dbc3a911…10f` on 127.0.0.1:8080 (this image has **no** similar-passages route) |
| Migration | `20261224092632_UnifiedAnalysisSchemas` (additive; `public` DDL unchanged; Down drops the three schemas) |
| Identity | the source's 3,779 units equal the stand's and main's segments exactly (ids, revisions, keys, sequence, text SHA-256); the 4 revisions are published and current on both (evidence `inventory/ids-*.tsv`) |
| Rights | stand: D-121 embeddings authorization `01a2554b-7e79-7752-97fe-623e2ab04f8c`. Main: **no** embeddings authorization (verdict denied). `llm_inference` denied on both; **no NLI authorization anywhere** |
| Disk | C: 116.45 GiB free, D: 101.87 GiB free (one physical SSD); Docker disk `D:\Docker\DockerDesktopWSL` (grows, never shrinks by itself) |

## 2. Owner decisions needed before any stage that writes

| # | Decision | Why it blocks | Proposed options |
|---|---|---|---|
| N1 ([OQ-58](OPEN_QUESTIONS.md#oq-58--which-use-authorizes-the-m11-nli-results)) | Which approved use authorizes the 1,156,604 NLI judgments and the 10,557 relations derived from them | D-121 covers embeddings only; run 20261208-001 task 003 reported that NLI was run on that task's instruction and asked for a record. Gate G6 stops the load without it | (a) a new owner authorization recorded for `llm_inference` (local, non-commercial, these 4 revisions) in `Curation/ebible-russyn.json`, applied with `rights record ebible-russyn`; (b) the owner rules that D-121's embeddings authorization covers local NLI (`NLI_USE=embeddings`) |
| N2 (OQ-59) | Recording D-121 on the main database | main has no embeddings authorization, so gate G5 stops a main load and the reader would show nothing | `rights record ebible-russyn` on main with the new image (writes `public.usage_authorization`) |
| N3 | Approval of the release itself: building and deploying a new API image to the stand (and later main) | the cutover changes a deployment | per stage 7 / 9 |
| N4 (OQ-62) | When the separate M11 store and its reader configuration are retired | rollback path until then | not before stage 9 is accepted; separate approval; this runbook never deletes it |
| N5 (OQ-61) | A read-only database role for the unified reader | today the API uses the owner connection for everything; M11 used a read-only role for the separate store | optional hardening; not required for parity |

## 3. Quantified acceptance criteria

Expected row counts in the target after the load (from the source, read-only, 2026-12-24; stage 1 re-reads them):

| Table | Rows | | Table | Rows |
|---|---:|---|---|---:|
| `processing.input_revision` | 4 | | `semantics.context_method` | 1 |
| `processing.input_authorization` | 4 (N1 = embeddings) or 8 | | `semantics.context_span` | 1,717 |
| `processing.analysis_unit` | 3,779 | | `semantics.context_span_member` | 10,147 |
| `processing.analysis_run` | 48 (19 + 29) | | `semantics.unit_context` | 3,779 |
| `processing.analysis_import` | 1 | | `semantics.classifier_config` | 2 |
| `embeddings.encoding_config` | 6 | | `semantics.pair_judgment` | 1,156,604 |
| `embeddings.segment_embedding` | 11,337 (3 × 3,779) | | `semantics.relation_method` | 3 |
| `embeddings.context_embedding` | 5,151 (3 × 1,717) | | `semantics.context_candidate` | 1,020,330 |
| `embeddings.retrieval_method` | 1 | | `semantics.passage_relation` | 10,557 |
| `embeddings.similarity_candidate` | 340,110 | | `semantics.relation_source` | 11,337 |
| `embeddings.similarity_candidate_source` | 11,337 | | | |
| `embeddings.segment_neighbor` | 102,033 | | **21 digest tables** (all but `input_authorization` and `analysis_import`, which the load derives) | **2,693,434** |
| `embeddings.span_neighborhood` | 5,151 | | | |

Pass criteria (all must hold; any miss is a FAIL and a rollback):

1. **Counts and content:** the target's canonical digest equals the export manifest's digest in all 21 tables (count and
   SHA-256), recomputed inside the load transaction (gate *preservation*) and again by `verify.sh`.
2. **Exact vectors:** per vector `md5(array_send(embedding::real[]))` is part of the digest, so 11,337 + 5,151 vectors are
   bit-identical; spot check Matt.5.44: Harrier `8665255047c3b999445875fbccce4c92`, FRIDA `62213c0bec3cc41f0387c78c67fe4de4`,
   E5 `ac600f46d61caa4cf8969375eb17bbcf`.
3. **Exact judgments:** the three probabilities of 1,156,604 judgments enter the digest as `float4send`; scores as
   `float8send`.
4. **Source unchanged:** the source digest after the load equals the export's (`verify.sh`).
5. **Referential integrity:** every FK holds by construction; the 19 checks of `sql/verify-target.sql` report 0 violations.
6. **Semantic parity:** for `SAMPLE_KEYS` (Matt.5.44, Mark.12.31, Luke.6.27, John.13.34), the top-10 per other Gospel
   recomputed from the stored `real[]` vectors (true cosine, double precision) equals the source's pgvector cosine
   within 1e-5, with rank swaps only inside ties, and equals the stored candidates.
7. **API parity:** `api-sweep.sh` over **all 3,779 passages**: the stand image on the M11 reader vs the new image on the
   unified schemas, both HTTP 200 and byte-identical JSON (about 25 minutes at the measured 0.4 s per passage).
8. **Smoke:** `scripts/smoke.ps1` against the switched API passes; `/health/ready` 200.
9. **Import record:** exactly one `processing.analysis_import` with the export's manifest SHA-256.

## 4. Storage budget (estimate; stage 5 measures it)

| Where | Peak | Basis |
|---|---|---|
| Host, backups (`data/`) | ≈ 0.5–0.7 GB | M11 dump (vectors compress little; 634 MB database), main and stand dumps (≈ 10–15 MB each with their stores) |
| Host, export `WORK_DIR` | ≈ 0.4 GB, ≈ 0.8 GB while the stream file and sections coexist | 16,488 vectors × ≈ 981 values × ≈ 11 characters ≈ 180 MB; 1.16 M judgments ≈ 80 MB; 1.02 M pool rows ≈ 90 MB; the rest ≈ 50 MB |
| Target cluster (Docker disk on D:) | ≈ 2–2.5 GB transient, ≈ 0.8 GB after | staging temp tables ≈ data size (dropped at commit), final tables + 67 indexes ≈ 0.7–0.9 GB, WAL of one transaction ≈ data + indexes (max_wal_size 1 GB, recycled after the next checkpoint) |
| Rehearsal (stage 5) | the same again in a disposable container (tmpfs or a labelled volume, removed afterwards) | |

`preflight.sh` requires host free ≥ 2 × and target free ≥ 4 × the source size (≥ 1.3 GB and ≥ 2.6 GB): far below the
current 100+ GiB, but the Docker disk does not shrink after the temporary peak.

## 5. Stages

Configuration: copy `scripts/migration/m11-unify/config.example` to `data/m12.1-transfer/<UTC>/stand.conf`, set
`WORK_DIR` to a new folder next to it and `NLI_USE` to N1. Run every script from the repository root with Git Bash.
Each stage stores its console output and `--result` JSON under `data/m12.1-transfer/<UTC>/`.

| Stage | Writes | Action | Gate to continue |
|---|---|---|---|
| **0. Approval** | — | the coordinator reviews this runbook, the schema and the test evidence; the owner decides N1–N3 and approves stages 2–8 | written approval |
| **1. Read-only preflight** | — | record container image IDs (`docker inspect .Image`), system ids, `/health/ready` of 8080 and 18730, `git rev-parse HEAD` and the tooling's SHA-256; re-read the counts of §3 on the source; `preflight.sh --config stand.conf` | preflight PASS except G6 before N1 is recorded |
| **2. Fresh backups** | `data/` only | `scripts/backup/backup.sh --target <stand target file>` and the same for main (database + stored source files, fingerprint before and after); `backup-source.sh --out <dir>` for the M11 store (owner role, digest before/after); copy the Compose files, override files and the image IDs (no `.env` values) | all PASS |
| **2b. Independent restore checks** | disposable containers only | main and stand: `restore.sh` into a new empty database of an isolated Compose project, then `verify-restore.sh` with an API on it; M11 store: create a disposable container from `sha256:73832c22…` (tmpfs) and run `verify-source-backup.sh --out <dir>` | all PASS; disposable containers removed |
| **3. Rights records (N1, N2)** | `public.usage_authorization` of the stand (and main for N2) | the owner's authorization text added to `Curation/ebible-russyn.json`, applied with `rights record ebible-russyn` using the **current** image's CLI | `preflight.sh` PASS including G5 and G6 |
| **4. Export** | `WORK_DIR` | `export.sh --config stand.conf` (one read-only snapshot) | PASS; manifest SHA-256 recorded |
| **5. Rehearsal on a restored copy** | a disposable target only | restore the stage-2 stand backup into a new disposable PostgreSQL 18.6 container; apply the migration with the **new** image's `migrate`; run `preflight.sh`, `load.sh --rehearsal`, then `load.sh` and `verify.sh` against it (a copy of `stand.conf` naming the disposable container and its system id); start the new API on it and run `api-sweep.sh` against the live stand (A) | all PASS; record load time, peak disk of the disposable volume, WAL size |
| **6. Migrate the stand** | stand database: three empty schemas | `dotnet ReligiousTexts.Api.dll migrate` from the new image against the stand database; the running stand API (old image) stays ready (proved by test T20b) | `/health/ready` 200 on 18730; `public` fingerprint unchanged |
| **7. Load and verify the stand** | stand database: analysis schemas | `load.sh --config stand.conf`, then `verify.sh --config stand.conf` | load PASS (commit), verify PASS (§3 items 1–6, 9) |
| **8. Switch the stand reader** | stand deployment | deploy the new image to `rt20261208-m11-api-1` with `ConnectionStrings__Analysis` removed: in the stand's override use `environment: !override` with the full map minus that key (`!reset` on one entry does not remove it); keep the old override file for rollback | §3 items 7–8: sweep of 3,779 passages byte-identical against the stage-5 reference outputs, smoke PASS |
| **9. Main site** | main database and deployment | only after N2 and a separate approval of the main release: stages 2, 2b, 4–7 with a `main.conf` (target `religiontexts-postgres-1`), then the main release of the reader (a new image on 8080) | same criteria; the sweep compares against the stand |
| **10. Observation and retirement** | — | keep the M11 store running read-only and its backup; retirement (N4) is a separate decision | owner decision |

Notes on stages 5 and 8: the reference for the sweep in stage 8 is the stand before the switch, so run the stage-5 sweep
against the live stand and keep its outputs (`api-sweep.sh` keeps the passage list and verdicts; keep a copy of the A
bodies if the stand will be switched before the comparison).

## 6. Checkpoints, restart and interruption

- `load.sh` is **one transaction**: either every row and the import record are committed, or nothing is. Killing it at
  any point (test T10: backend terminated after every insert, just before commit) leaves the target unchanged; the same
  command then succeeds (T11).
- **Idempotent:** a second run with the same manifest finds the import record and returns PASS without writing (T13);
  an export with a different manifest on an imported target STOPs (T15b). A target with any analysis row but no import
  record STOPs (gate *empty-target*): a load is never merged into existing results.
- **Source preservation:** the source is only read, by a read-only role, in read-only transactions; `verify.sh`
  recomputes its digest after the load.
- **Fail closed:** every mismatch of revision, segment, work, authorization, context or content stops the whole load
  with the gate name (tests N01–N09). No record is dropped silently and no mapping is guessed: every id is mapped by a
  natural key that must match exactly one target row.

## 7. Rollback

| After | Rollback | Data effect | Tested |
|---|---|---|---|
| stage 3 (rights) | `rights revoke ebible-russyn <use> --reason …` | the authorization is marked revoked (kept for history) | existing CLI (M08) |
| stage 6 (migration) | nothing needed (old image works); or `dotnet ef database update 20261127102340_FullTextSearch` (Down) | drops the three empty schemas | T21, T21b, T22 |
| stage 7 (load) | Down as above, or keep the rows and leave the reader on the M11 store | Down drops the analysis rows; the M11 store still holds them | T21b |
| stage 8 (switch) | redeploy the previous stand image with the previous override (`ConnectionStrings__Analysis` set) | none | T20b |
| any stage, damage | `scripts/backup/restore.sh` of the stage-2 backup into a new database, then repoint; the M11 store's own backup with `pg_restore` | restores the stage-2 state | T26 (M11 store), M08 tests (backup scripts) |

## 8. Main site, stand and the public deployment

- The **stand** is the first target: it already serves these results, holds D-121 and has a reviewed reader.
- The **main site** gets the results only through stage 9 (N2 and a release approval). Its current image has no
  similar-passages route, so the migration alone changes nothing visible there.
- The **public deployment** (D-099) needs no GPU, no inference and no pgvector: vectors are `real[]`, and the reader
  uses only stored results. Whether a public copy carries vectors is part of OQ-56.

## 9. What this runbook never does

Re-embed, re-run NLI or any model; send texts to a cloud service; delete or alter the M11 store, its volume or its
container; modify Docker Desktop settings; touch other projects; commit or push.
