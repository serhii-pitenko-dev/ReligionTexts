# M08 acceptance report (owner accepted; released 2026-11-22)

**Prepared:** 2026-11-21 by the worker (Claude Code), Bridge run 20261120-004, task 001, under the owner's instruction «Хорошо, давай ему задание по завершению M08.» ([D-112](DECISIONS.md#d-112)).
**Revised:** 2026-11-21, Bridge run 20261121-001, task 001: the rework after Codex REVIEW-001 of run 004, under the owner's
instruction «Хорошо, отправим его на доработку, а после этого я хочу зайти в приложение, проклацать и посмотреть, что у
нас на данный момент есть. А также перед утверждением напиши мне краткую выдержку функционала, который был реализован в
целом». The changes are in §7; superseded statements are marked where they stood.

**Owner acceptance — 2026-11-22 ([D-113](DECISIONS.md#d-113)):** «Я утверджаю M08». M08 is accepted within the reviewed scope and documented limitations. Release/deployment and commit/push remain pending; this entry records acceptance only.

**Release — 2026-11-22, Bridge run 20261122-002, task 001 ([D-114](DECISIONS.md#d-114)):**
- The owner instructed the worker to finish M08 with its commit and push without the owner.
- The accepted candidate was released as it was: build 3 and the pinned 12-version package, `engwebp` included. The rehearsed runbook ran on live with every gate passing and no rollback ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)):
  - API down 20.2 s;
  - smoke 66/66;
  - 12/12 versions equal to the package and to the preview `f_up`;
  - UI 49/49;
  - the backup after the release verified 33/33.
- The M07 database is kept as `religiontexts_m07_20261122`.
- The set-based package check is now `scripts/backup/tree-check.js`.
- The M08 work is committed and pushed to `origin/main`.
- The corpus, the usage permissions and the limitations of §5 are unchanged. The 18631 restart policy was not changed.
- Evidence: `data/verification/20261122-002/` (gitignored).

**Independent review preceding acceptance:** Release build passed with 0 warnings/errors; smoke 66/66 (879 John verses identical to source); backup self-test on a special-character path 28/28; witness metadata contract fix confirmed; database fingerprints unchanged. All 21 release-package files passed individual hash verification. The aggregate recheck was 30/32: the auxiliary restored API on 18631 was stopped (exit 255), and its package-list comparison depended on sort order. Keep these as release follow-ups: restore the auxiliary verification service as appropriate, make comparison order-independent and rerun checks. No fresh restore or resolution of these two items is claimed here.

**Release follow-ups resolved — 2026-11-22, Bridge run 20261122-001, task 001 (for Codex review; isolated, not a release):**
- *Package-list comparison:* the old check compared two sorted lists made under different locales. A set-based check replaces it: exact paths, no extra or missing file, each SHA-256. It passes 17/17 fixtures (a different order passes; a changed, deleted or added file fails) and the real package 21/21. The corrected aggregate recheck passes 32/32 under `C` and `en_US.UTF-8`. The package is unchanged (MANIFEST `f9520075…`).
- *Auxiliary restored API 18631:* at both sleeps of the host, Docker Desktop logged `engine linux/wsl shutdown requested` about 3 s before Windows entered sleep (Docker and Windows logs). The containers were not stopped cleanly. When Docker Desktop was started again, the 17 `unless-stopped` containers came back; this one has policy `no` and was left at exit 255. Why Docker Desktop stops the engine at sleep, and what started it again, were not established. The same container (identity checked, build 2, `f_rst`) was started: ready, `verify-restore.sh` 32/32, `f_rst` unchanged. Proposed, not applied: `docker update --restart unless-stopped` on that one container.
- *Rollout rehearsal:* steps 0–11, R-SWITCH and R-DB on stand-ins ([M08_ROLLOUT_RUNBOOK §3.1](M08_ROLLOUT_RUNBOOK.md#31-rehearsal-record-2026-11-22-bridge-run-20261122-001-isolated-not-live)). The release itself is not executed.
- Evidence: `data/verification/20261122-001/` (gitignored).

The worker's dated findings below remain historical evidence; pre-acceptance wording is superseded only for the owner's acceptance status.
- Owner acceptance is now recorded above; the worker report did not itself grant acceptance or release authorization.
- **Verdict:**
  - acceptance criteria 1–6: **pass**, criterion 1 for the agreed scope;
  - scope items: four pass; physical locators and parallels are agreed deferrals (§2);
  - open items: OI-1 reported and kept limited; OI-2 resolved in run 20261121-001 (§5, §7).
- **The candidate (since run 20261121-001):** image `religiontexts-api:verify-m08h3-20261121`, ID `sha256:2b0f4abfbd6830ff7e23ad4d0e00b2182494049ebe4bf38911cee47cc1200fc2` (build 3), with PostgreSQL `postgres:18@sha256:edb0c08d…` 18.6. It replaces build 2 `religiontexts-api:verify-m08h2-20261120` (`sha256:1d137a7a…`), the candidate of run 004, only in the witness read contracts.
- **Preview for the owner:** **http://127.0.0.1:18630** (build 3 on `f_up`, the upgraded live copy). http://127.0.0.1:18631 is the restored backup on build 2, kept as restore evidence.
- **Evidence (gitignored):**
  - `data/verification/20261120-004/`: the Russian owner packet `acceptance-owner-ru.md`, the machine matrix `acceptance-matrix.json`, `final-image.json`, the report `task001-report.md` and the read-only check `verify-final.sh`;
  - `data/verification/20261121-001/`: the rework. It holds `findings-resolution.md`, `final-image.json`, `task001-report.md` and `verify-rework.sh`, plus the owner's `owner-walkthrough-ru.md` and `functionality-summary-ru.md`.

## 1. What M08 built

| Block | Content | Runs |
|---|---|---|
| Durable imports | Sources and file store with hashes; import jobs with leases, retries and recovery; held and published revisions; validation reports; the curated first batch with readiness | 20261116-001 |
| Adapters | `ebible-usfx` 1–3 (paragraph markup, Strong's attributes), `vri-cst` 1, `gutenberg-text` 1, `cntr-mes` 1 (MES witness transcriptions with lacunae and signs) | 20261116-001, -002; 20261120-001 |
| Derived data | Character counts `rt-chars` v1; reference alignment `rt-align-ref` v1 (computed on request); segment locators; division titles and closings | 20261116-002 |
| Witnesses | Witness transcriptions of P66, 01, 03 and 05 over John; 3 516 attestations; file and import coverage; the witness passage | 20261120-001, -002 |
| Manuscript records | Holdings and production date claims, cited, never a work's date; `witnesses record` and `witnesses show`; `/api/witnesses[/{key}]` | 20261120-004 |
| Rights | Restatement of an owner authorization with a new basis (`rights record`), the old row kept as `superseded` | 20261120-004 |
| Release scope | `m08-release-candidate` in `first-batch.json`: 12 versions | 20261120-003 (proposal), 20261120-004 |
| Backup and restore | `scripts/backup/` version 1 with PASS / FAIL / STOP outcomes | 20261120-003 (first run), 20261120-004 (scripts v1) |

**Corpus (5 works, 12 versions):**
- the Synodal Matthew, Mark, Luke and John (`russyn`);
- John in `engwebp` and `ukr1871`;
- the Dhammapada in VRI's Pali and in Müller's English (PG #2017);
- the CNTR transcriptions of P66, 01, 03 and 05 over John.

Rights are local storage and private reading only (D-102/D-103, D-106 to D-109). Exact digests, counts and sources are in [M08_DESIGN_VERIFICATION §11.2](M08_DESIGN_VERIFICATION.md#112-the-final-candidate).

**On live today:** only `synodal-john` (since M04), served by the M07 image. The other 11 versions are not on live. *Erratum:* run 003 stated that all 12 were absent from live; that was wrong for `synodal-john`.

## 2. Acceptance criteria

| # | Criterion (ROADMAP M08) | Verdict | Evidence (run 004 unless stated) |
|---|---|---|---|
| 1 | The initial corpus is imported end to end, with provenance and licenses | **Pass for the agreed scope** | 12 of 12 published on the upgrade, fresh and preview paths, with equal digests. Release complete; 12/12 `sameAsPublished`. Source files, dataset versions, licences and rights evaluations are recorded. The rest of INITIAL_CORPUS (O1–O8) is an **agreed limitation, deferred** (D-112 goal; D-111 for parallels) |
| 2 | A text without a rights evaluation is refused | **Pass** | All-Unknown rights: `acquire` refused before any download, and the import refused. A revoked PrivateReading hides the version or the transcription and is not re-approved. A revoked LocalStorage refuses import and validation |
| 3 | Re-importing is idempotent and identifiers stay stable | **Pass** | Every repeat `Unchanged` with the same revisions, on all four databases |
| 4 | A restart during an import is recovered | **Pass** | On this image: an unplanned reboot and a deliberate SIGKILL of PostgreSQL and both APIs. WAL recovery left every database's whole fingerprint unchanged; smoke 66/66. The mid-import kill with lease recovery comes from runs 001 and 002 on import code this run did not change; it was not repeated here |
| 5 | Stored file hashes verify | **Pass** | 8 acquisitions with the expected hashes; 12/12 validate; backup and restored-store copies verified; altered or missing files refused |
| 6 | Backup and restore have been run once | **Pass** (isolated) | `backup.sh` 18/18 → `restore.sh` 8/8 into a new empty database and store → `verify-restore.sh` 33/33 (259/259 API reads equal, smoke 66/66). Self-test 28/28; 11/11 negative cases. *Run 20261121-001:* the self-test failed on a path with spaces (REVIEW-001 finding 1); fixed, now 28/28 on such a path and on a plain one. The restored database validates 12/12 with build 3; the package verifies again 33/33 |

| Scope item | Verdict |
|---|---|
| IMP-11: lacunae, signs and coverage of witness transcriptions | **Pass** |
| IMP-11: physical locators | **Agreed limitation, deferred.** No reliable permitted source exists; INTF/NTVMR access stays restricted (OQ-43) |
| TXH-02: attestation data | **Pass** (4 × 879) |
| LIB-11: manuscript records | **Pass.** 12 holdings and 6 date claims, every one cited; 72 of 72 quotations checked |
| LIB-17: source-attested parallels | **Agreed limitation, deferred** to M11–M12 (D-111, with D-110's provenance rule) |
| DATA-09: backup and restore procedure | **Pass for M08 databases.** Open item OI-1 (§5) |
| Read APIs and UI | Smoke 66/66; UI 9/9 (en/uk/ru). The UI does not show witnesses or manuscript records yet: the reader's panel says that it does not show them, and their placement belongs to M09. They are served by the API. *Run 20261121-001, build 3:* smoke 66/66; a click-through in en/uk/ru 49/49; 252 of 260 API responses identical to build 2, and the 8 witness responses differ only by the fix |

## 3. Integrated verification

All on the final image, in the isolated project `rtm08h-final`. Details are in [M08_DESIGN_VERIFICATION §11.3](M08_DESIGN_VERIFICATION.md#113-verification-on-the-final-image).

- **Upgrade from live M07:** a read-only dump of live, restored into an empty database. Then 6 migrations, the `russyn` restatement, 8 real acquisitions and the curated sequence with repeats. The M07 content of all 40 tables was unchanged. The schema change is additive only: 11 tables and 12 nullable columns.
- **Fresh path:** an empty database with 14 migrations and a real first registration of `russyn`. The result equals the upgrade path.
- **Backup and restore** of the upgraded database into a new empty one, with an API on the restored data at 18631.
- **Negatives:** witness-fact conflicts, unknown rights, unsupported markup and revocations.
- **Recovery:** a host reboot and a deliberate kill.
- **UI:** 9 cases.
- **Protected stacks:** live, the previews on 18552–18620 and `auxilium` were only read, and are unchanged.

The **one defect** found here was on build 1: `/api/witnesses` listed no transcriptions. It was fixed, and build 2 became the candidate. Codex's REVIEW-001 then found two P2 defects; run 20261121-001 fixed them, and build 3 is the candidate (§7).

## 4. Rollout and rollback

*(2026-11-22, run 20261122-002.)* Executed on live under [D-114](DECISIONS.md#d-114), as described below, with no
rollback ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)). The
M08 source is committed and pushed. The text below keeps the wording of its date.

[M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md), prepared and **not executed**. Revised in run 20261121-001.
- **Before:**
  - a pre-rollout backup of live M07 (the manual procedure);
  - the gate G-LIVE: live still equals the dump the release package was upgraded from;
  - the package verifies.
- **Window:** the API stopped. The M07 database is renamed and kept; the verified release package `m08-final` (MANIFEST `f9520075…`, 9 pinned source packages) is restored by `restore.sh` into a new empty `religiontexts` and a new store folder; `SOURCE_FILES_DIR` points to it.
  - **No migration, acquisition or import runs on live, and nothing is downloaded** (REVIEW-001: no re-acquisition from mutable URLs).
- **After:** build 3, `verify-restore.sh`, the checks and a backup.
- **Rollback (R-SWITCH):** rename the databases back and restore the store setting. **R-DB** (the manual M07 backup into a fresh database) is the second line. Nothing is deleted.
- *Run 004's first version* used an in-place upgrade with 8 acquisitions gated after the download. It is superseded; the runbook's Appendix A records it.

Portability: HEAD `7bc6e2b` is M07, and the M08 source is uncommitted. Another host needs:
- either this exact image (by ID; not exported, not in a registry), or a rebuild from a snapshot of this working tree (SHA-256 list: `data/verification/20261121-001/checks/worktree-sha256-final.txt`);
- the pinned PostgreSQL digest;
- the release package.

## 5. Limitations and open items

| ID | Item | State |
|---|---|---|
| OI-1 | Backup scripts v1 do not support the M07 schema: `release-facts.sql` fails on live (`relation "witness" does not exist`, a read-only check) | **Reported, not fixed; explicitly limited.** It could not be verified without a fifth test database or new containers. The runbook uses the rehearsed manual procedure for M07; REVIEW-001 accepts this while that path is kept |
| OI-2 | The witnesses' `identityBasis` texts, recorded in run 001, still say that no date or holding is recorded. Run 004 served them as bare text next to the new records (REVIEW-001 finding 2) | **Resolved in run 20261121-001** without changing the schema or the immutable identity. The API serves `identityBasis: {asOf: "Registration", text}`. The current state comes only from the records, and the passage now carries `holdingsUnknown` and `undated` (§7) |
| OI-3 | The Docker VHD grew by 2.05 GiB against the 2 GiB budget (about 48 MiB over) | Owner decision (compaction or pruning). Run 20261121-001 had its own budget of 1 GiB and used 738 197 504 B (one build) |
| OI-4 | eBible republished `engwebp` on 19 Nov 2026: in John, Strong's markup changed in 35 verses and the text is identical. `russyn` was republished on 30 Oct (the Gospels' digests are equal) | Owner decision: release the pinned 19 Nov package or defer `engwebp-john` (runbook §5). The rollout no longer downloads anything |
| — | Backup self-test on paths with spaces (REVIEW-001 finding 1) | **Resolved in run 20261121-001**: `selftest.sh` quotes its generated assignments; 28/28 on a path with spaces and shell characters |
| — | Manuscript data gaps: no physical locators; the shelfmark of 01's Sinai leaves unknown; the INTF values come from the M02 research record (not re-read); the CUL date stored as 300–499 with the expression kept; 03 and 05 recorded "Whole" as the INTF states | Documented limitations |
| — | `acquire` registers the dataset and its rights evaluation before it refuses unknown or denied storage. No authorization, version or file is written | Documented behaviour |
| — | The recomputed LocalStorage reason of `russyn` loses a doubled final period | Documented side effect |
| — | Backup is manual, local and unencrypted, on the same disk; it is not off-site disaster recovery. Hosting sizing is deferred | Documented limitations |

## 6. Decisions for the owner

1. **Accept M08** as reported here, including the agreed deferrals (the rest of INITIAL_CORPUS, physical locators, parallels), or name what is missing. *Decided 2026-11-22: accepted ([D-113](DECISIONS.md#d-113)).*
2. **Rollout:** whether and when to run the runbook, which restores the pinned release package (a separate authorization). Commit and push need another one.
3. **`engwebp` package:** release the pinned 19 Nov republication (markup-only drift) as it is, or defer `engwebp-john` (this needs a new package without it).
4. **OI-1:** keep it as an explicit limitation (the manual M07 backup path), or fix it after acceptance. *OI-2 was resolved in run 20261121-001.*
5. **VHD:** whether to compact it or prune the evidence projects. Nothing was deleted.
6. **INTF (OQ-43):** whether to make the contact about physical locators and metadata. The worker does not contact external organizations.

## 7. Rework after Codex REVIEW-001 (Bridge run 20261121-001)

Codex reviewed the run-004 candidate (REVIEW-001) and found two P2 defects. The owner sent it back for rework and asked
for a preview to click through and a summary of the whole product before deciding. Details, with each finding, its fix
and its positive and negative evidence: `data/verification/20261121-001/findings-resolution.md`.

| Finding | Fix | Evidence |
|---|---|---|
| 1. `selftest.sh` wrote `STORE_DIR=<path>` unquoted; a path with a space broke case 10 and later | `printf %q` for every generated assignment; no path through `sed`. The other backup scripts are byte-identical, so run 004's real backup and restore stand | Before the fix, on a path with spaces and shell characters: STOP 10/16 (reproduced). After: PASS 28/28 on such a path and on a plain one |
| 2. The witness API served the registration-time `identityBasis` text, "no date or holding is recorded", as a bare string next to holdings and dates | `identityBasis: {asOf: "Registration", text}` (verbatim, immutable). Records gain `extantCoverage`; passage columns gain `holdingsUnknown` and `undated` from the records (same V/VA rule) and one note. No schema or data change. The CLI shows the same | API before/after on the same database: 252/260 identical, 8 witness routes equal once the fix is undone. Present: P66 3 holdings and 1 date. Absent: the synthetic witness of `f_neg`, both `true`. The text equals the stored one in 3 databases. Fingerprints unchanged |

**Candidate:** one build, build 3 (`sha256:2b0f4abf…`). Its context differs from build 2 only in the 5 changed code
files (and `backend/README.md`, not in the image).

**Checks with build 3:**
- the 12 digests, sources, rights and metadata of the preview are unchanged;
- `import validate` 12/12 on the preview and on the restored backup;
- smoke 66/66;
- the owner's click-through 49/49 in en/uk/ru, with every link staying on 18630.

The restored database `f_rst` was checked read-only with build 3, and no new restore was needed: the schema did not
change. The real backup and restore of run 004 are tied to build 2 and were not repeated.

**Rollout:** the runbook now restores the verified package with its 9 pinned source packages instead of acquiring from
URLs (§4).

**Not done:** acceptance, live deployment, commit and push.
