# m11-unify — transfer of the M11 analysis results into the unified database (M12.1)

Version 1 (Bridge run 20261224-001, task 001). **Prepared and tested only on isolated synthetic databases. Never run
against a live store.** The order of use, the owner decisions it needs and the rollback are in
[docs/M12_1_MIGRATION_RUNBOOK.md](../../../docs/M12_1_MIGRATION_RUNBOOK.md); the target schema is
[docs/architecture/UNIFIED_DATABASE_SCHEMA.md](../../../docs/architecture/UNIFIED_DATABASE_SCHEMA.md).

## Contract

- Every script: `--config <file>` (see `config.example`; names only, never a password), optional `--result <file>`
  (JSON). Exit **0 PASS**, **1 FAIL** (every failed check listed), **2 STOP** (a precondition failed; nothing was done).
- Every database is reached with `docker exec <container> psql` over the container's local socket; no credential
  passes through the scripts, their logs or their results.
- The source is only ever read: its role must be read-only by default (`default_transaction_read_only = on`), every
  source query runs in a `REPEATABLE READ READ ONLY` transaction, and both clusters are pinned by system identifier.
- Requires bash (Git Bash on Windows), docker, sha256sum, awk, curl and node (`compare-parity.js`).

## Scripts

| Script | Writes | What it does |
|---|---|---|
| `preflight.sh` | nothing | containers, pinned clusters, source read-only and schema version 3, pgvector present, no running job or other session on the source, target PostgreSQL ≥ 18, migration `20261224092632_UnifiedAnalysisSchemas` applied, target empty or already imported, every source revision present on the target with the same digest, count, version and work, the embeddings authorization found by natural key, the NLI authorization for `NLI_USE`, free space (host ≥ 2×, target ≥ 4× the source database size) |
| `backup-source.sh --out <dir>` | a new `<dir>` | canonical digest, `pg_dump -Fc` (as `SRC_DUMP_ROLE`), digest again (must be equal), table of contents, `BACKUP.tsv` |
| `verify-source-backup.sh --out <dir>` | the empty `RESTORE_DB` of another cluster | dump hash, single-transaction restore, versions, extensions, schema version, and the 21-table digest equal to the backup's and to the export's |
| `export.sh` | a new `WORK_DIR` | one read-only snapshot: 24 sections (`sections/*.tsv`), the canonical digest, `manifest.tsv` and its SHA-256. Hashes of texts only, never a text |
| `load.sh [--rehearsal] [--pause-seconds n]` | the target's three analysis schemas, in **one transaction** | checks the export against its manifest, then streams it into temporary staging tables and runs the gates (below); maps every id by natural key; inserts; recomputes the digest on the target and requires it equal to the export's; writes the import record; commits (or rolls back in rehearsal) |
| `verify.sh [--skip-source]` | nothing | target digest = manifest; source digest still = manifest; 19 integrity checks with 0 violations; import record names the manifest; semantic parity on `SAMPLE_KEYS` |
| `api-sweep.sh --out <dir>` | a new `<dir>` | GET `/similar` for every analysis unit on `SWEEP_A_URL` and `SWEEP_B_URL`; both 200 and byte-identical |
| `test/run-isolated-tests.sh <evidence-dir>` | its own labelled containers (tmpfs, removed at the end) | the whole test suite on synthetic data (89 checks, run 20261224-001) |

## Gates of the load (`RT-GATE <name>`; any failure rolls the whole transaction back)

| Gate | Fails when |
|---|---|
| schema, idempotency, empty-target | the migration is missing; the target already has another import or analysis rows (a load is never merged) |
| format, source-schema, completeness | the export's format or source schema version differs; a staged section's row count differs from the digest |
| revision-identity (G2) | a source revision is missing on the target, not published/superseded, or differs in digest, version, work, dataset version or segment count |
| segment-identity (G3) | a unit has no target segment with the same revision and key, or its sequence, stored-text hash or input hash differs |
| reference | a result refers to a unit or span that the export does not contain |
| work-identity (G4) | a target work cannot be resolved by key, or differs from the target unit's work |
| authorization (G5) | not exactly one approved embeddings authorization with an allowed verdict matches the source's reference |
| nli-authorization (G6) | `NLI_USE` is empty (owner decision N1) or no approved authorization of that use exists per dataset |
| context-identity | a span's members are not its range, or their joined canonical inputs do not hash to its `input_sha256` |
| preservation | the digest recomputed on the target after the inserts differs from the export's digest in any table |

Re-running the load with the same manifest is a PASS without changes; a different manifest on an imported target
STOPs. An interrupted load leaves the target unchanged (the transaction is never committed) and can simply be run again.

## Canonical digest

`sql/source-digest.sql` and `sql/target-digest.sql` produce, for the 21 transferred tables, the row count and a SHA-256
over the sorted (`COLLATE "C"`) MD5s of one canonical text form per row. The form uses natural keys instead of numeric
ids (`revision:segment_key` for a unit, `revision:first:last` for a span, SHA-256 for configurations and methods), the
binary send form of every float (`float4send`, `float8send`), `md5(array_send(v::real[]))` for vectors, epoch
microseconds for times and jsonb text. Equal digests mean the same rows with the same bits, whatever the ids.

## What is not transferred

Text copies (`analysis_unit.stored_text`, `input_text`, `context_span.input_text`: only their SHA-256 are kept; the
canonical segments are the text), the source's `pair_judgment.judgment_id` (judgments are identified by classifier,
premise form, premise and hypothesis), `schema_version`, and the four reporting views. The separate database
`rt_m11_statecheck` is not a source.

## Tests (`test/`)

`run-isolated-tests.sh` refuses to start if any `rt-m121-test-*` resource or its ports (15491, 15492, 18791, 18792)
exist. It creates a target from the live Religious Texts PostgreSQL image, a source and a restore container from the M11
pgvector image, the live API images for backward compatibility and the new build on the host, all labelled
`rt.test=m12.1-20261224-001`, with tmpfs data directories; it removes them at the end. Synthetic texts and results come
from `fixture-texts.sql`, `fixture-target.sql` (catalogue; variables for each negative case) and `fixture-source.sql`
(an M11 store on the M11 schema-only dump, set by `M11_SCHEMA_DUMP`).
