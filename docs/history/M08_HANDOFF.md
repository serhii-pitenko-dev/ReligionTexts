# M07 → M08 handoff

**Written:** 2026-11-15 by the worker (Claude Code), Bridge run 20261115-003, task 001, after the M07 release · Related: [STATUS](STATUS.md) · [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) · [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md) · [M07DEF_ROLLOUT_RUNBOOK §8](M07DEF_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-15-bridge-run-20261115-003) · [D-104](DECISIONS.md#d-104), [D-105](DECISIONS.md#d-105)

*2026-11-21:* this is the M07 → M08 handoff as written on 2026-11-15, kept unchanged below. M08's current state is in [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md) (final acceptance candidate; reworked in run 20261121-001, §7; first prepared in run 20261120-004) and [STATUS](STATUS.md).

**Status: M07 is complete; M08 work has not started.**
- **M07:** accepted by the owner ([D-104](DECISIONS.md#d-104)), deployed to the local stack, and committed and pushed ([D-105](DECISIONS.md#d-105)).
- **M08:** the owner asked to discuss it first, in separate Codex and Claude sessions. This page prepares that discussion. It decides nothing, authorizes nothing and starts no session.
- **Earlier groundwork:** STATUS lists M08 as "Started, not complete" because the M04 real-text slice already delivered one authorized dataset, one adapter and one imported book. Nothing has been added to that since.

## 1. Baseline at the end of M07

| Item | Value |
|---|---|
| **Code** | `main` on `origin` (`https://github.com/serhii-pitenko-dev/ReligionTexts.git`): the M07 release commit is the commit that adds this file. Find it with `git log -1 --format=%H -- docs/M08_HANDOFF.md`. Its hash is also in `data/verification/20261115-003/task001-report.md` and `DONE.json` (gitignored). Its parent is `8d33e2d` (M07-B/C) |
| **Running API** | `religiontexts-api:local` = `religiontexts-api:m07def-20261115` = `sha256:e24436477964d94124f0c984483162eaa3ab4496e3d44f941a948bc20a9b098b` (reviewed as `verify-m07i-20261115`), at `http://127.0.0.1:8080` since 2026-11-15T18:08:22Z. It was built from the pre-commit working tree, and its 292 build inputs are equal to the committed files in content: 262 of the 292 byte for byte, and 30 apart from line endings, which Git normalizes on commit (CRLF in the working tree, LF in the commit, as for files committed in earlier releases). It was not rebuilt from the commit |
| **Rollback image** | `religiontexts-api:rollback-m07bc-20261115` = M07-B/C `sha256:43f8ce6e…` (API only; the `api-rollback` block of the runbook) |
| **PostgreSQL** | `postgres:18@sha256:edb0c08d…`, server 18.6, container `religiontexts-postgres-1`, volume `religiontexts_pgdata`. Extensions installed: `plpgsql` only. `btree_gist` and `pg_trgm` are available, not installed (D-099); no migration enables them yet |
| **Migrations (8)** | `InitialSlice`, `CatalogueTraditions`, `CatalogueCollections`, `CatalogueReferenceSchemes`, `BibliographicReferences`, `WorkDatingHypotheses`, `TraditionEditorialTexts`, `PublicationDateClaims` |
| **Corpus** | One dataset, eBible `russyn`, authorized for local storage and private reading only (D-102, D-103). One work, the Gospel of John in the Synodal translation: 879 segments, 879 locators. One source file in `data/source-files` |
| **Curated records** | 2 traditions with their association; 1 collection; 1 reference scheme with 879 locators; 5 bibliographic references; 0 work datings (the research gives John's composition only at RS); 1 publication date claim (Synodal 1876, RS, stored, never served); 6 editorial descriptions, all reviewed (D-104) |
| **Snapshots after the release** | Original row fingerprints `ce56380a…` (unchanged since before M07-D); identifiers `7d576c96…`; schema objects `47d2cc50…` (920 lines). The queries are in `data/verification/20261115-003/sql/` |
| **Pre-release backup** | `backups/m07def-deployment/attempt-20261115t180041z/01-live-before-m07def.dump` (SHA-256 `767c8419bc4e7dc4f47e4c09405831ff0de03422f9bcb78ce0f7cfe1f1bc481c`), restored and rehearsed in isolation |
| **Known limits carried forward** | NU1903 on `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13 (an update is the owner's decision). A cosmetic repetition in some `dating publications` refusal messages. The approval reference is shown verbatim in English in the uk and ru UI. No native-speaker review of uk and ru. `Down` migrations were never run. The backend and frontend READMEs keep dated "not deployed" notes ([M07_PROGRESS §14](M07_PROGRESS.md#14-release-local-rollout-commit-and-push-run-20261115-003-2026-11-15)) |

## 2. Preserved artifacts (nothing was cleaned up)

Cleaning any of these up is the owner's decision.
- **Kept running:** the owner's preview `rtm07h-upgrade` (candidate H, `http://localhost:18552`), alongside the live stack.
- **Stopped and kept:** the isolated verification projects of M07 (`rtm07a-*` to `rtm07i-*`, `rtm07bc-*`, `rtm07def-rh-20261115t180041z`), with their volumes and networks. Many networks remain; the M07-D/E/F rehearsals used dedicated subnets (10.207.x.0/24) because the default address pools are nearly exhausted.
- **Image tags:** every `verify-m07*` tag, the release tags `m07a-20261110`, `m07bc-20261113` and `m07def-20261115`, and the rollback tags.
- **Evidence (gitignored):** `data/verification/<run>/` for every run, and the attempt folders in `backups/`.

## 3. Starting a session

**Read first:**
1. [CLAUDE.md](../CLAUDE.md), the [project README](../README.md), the [documentation map](README.md) and [STATUS](STATUS.md).
2. [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) and [REQUIREMENTS](REQUIREMENTS.md): IMP-01–IMP-11, LIB-03–LIB-17, LIB-20, TXH-02, TXH-04, TXH-07, INT-02, INT-08, DATA-05, DATA-09, SEC-01, SEC-05.
3. [DECISIONS](DECISIONS.md), especially:
   - D-082: no corpora in migrations;
   - D-084 and D-094: rights per dataset, nine uses, private reading;
   - D-097: the MVP corpus is a target, not an import authorization;
   - D-099: the extensions;
   - D-102 and D-103: the one authorized dataset.
4. [OPEN_QUESTIONS](OPEN_QUESTIONS.md) §2.1 (the M08 row) and the questions of §5 below.
5. The architecture: [TEXT_STORAGE_STRATEGY](architecture/TEXT_STORAGE_STRATEGY.md), [PROVENANCE_AND_RIGHTS](architecture/PROVENANCE_AND_RIGHTS.md), [PERSISTENCE_DESIGN](architecture/PERSISTENCE_DESIGN.md), [DOMAIN_MODEL](architecture/DOMAIN_MODEL.md) and [M04_IMPLEMENTATION_BLUEPRINT §14](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#14-real-text-slice-od-rt-d-102-d-103) (the real-text slice and its adapter).
6. The sources: [INITIAL_CORPUS](research/INITIAL_CORPUS.md), [SOURCE_CATALOG](research/SOURCE_CATALOG.md), [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md), [RIGHTS_EVALUATION_TEMPLATE](research/RIGHTS_EVALUATION_TEMPLATE.md) and [SOURCE_FORMAT_ANALYSIS](research/SOURCE_FORMAT_ANALYSIS.md).
7. The code as it is: [backend/README](../backend/README.md) (the `acquire` and `import` commands, the curation verbs, the package checks) and its [CLAUDE.md](../backend/CLAUDE.md).

**Then:**
- **Check the live state read-only:** the API image and readiness, as in §1.
- **Do not:** change live, acquire or import a dataset, or create a migration until the owner approves an M08 plan.

## 4. M08 scope and acceptance (from the roadmap)

**Scope:**
- the source registry and rights evaluations; a file store with hashes;
- the import adapter contract and adapters for the initial corpus;
- validation and reports; durable import jobs (retries, recovery);
- segmentation and reference schemes; reference-based alignment; character counts; curated metadata import;
- witness transcriptions with physical locators, lacunae and coverage (IMP-11); attestation data; source-attested parallels;
- a local-only admin CLI or endpoints; a backup and restore procedure.

**Acceptance criteria:**
1. The initial corpus is imported end to end, with provenance and licenses.
2. A text without a rights evaluation is refused.
3. Re-importing is idempotent and identifiers stay stable.
4. A restart during an import is recovered.
5. Stored file hashes verify.
6. Backup and restore have been run once.

## 5. Questions for the discussion (not decided)

1. **Which datasets, in what order.** Each one needs a recorded rights evaluation and the owner's authorization of each use before acquisition (D-084, D-094, D-097). Restricted sources stay blocked until their questions are settled: OQ-40 (PTS on GRETIL), OQ-41 (SLTP/BJT) and OQ-43 (INTF/NTVMR).
2. **What "the initial corpus" means for criterion 1:** the whole D-097 target scope, or a first owner-authorized subset with the rest later.
3. **Durable import jobs (criterion 4):** OQ-05 recommends a project-owned job table with leases, without new infrastructure (D-035). Is that the mechanism, and how is a mid-import restart tested?
4. **Alignment and parallels:** reference-based alignment first (OQ-12, R-27); how source-attested parallels and attestation data are stored.
5. **Witness transcriptions (IMP-11):** which witnesses and formats come first, and how lacunae and coverage markup are preserved (D-063).
6. **Backup and restore (criterion 6):** the host storage of source files and backups (OQ-49), and whether the M07 runbooks' read-only dump with an isolated restore check becomes the documented procedure.
7. **Verification:** which data-integrity risks justify integration tests, and where they live (D-050, OQ-52). Examples: idempotent re-import, stable identifiers, hashing, alignment.
8. **The `btree_gist` extension:** D-099 expects it from M08; which migration enables it, and for which constraint.
9. **Housekeeping, the owner's decisions:** cleaning up the retained verification stacks, images and networks; the NU1903 package update.
10. **Working split:** how the separate Codex and Claude sessions divide M08's planning, implementation and independent review, as in M07: implementation in isolation, independent review, the owner's approval, then a rollout runbook.
