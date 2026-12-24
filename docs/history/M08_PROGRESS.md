# M08 progress — Text import pipeline and initial corpus

**Created:** 2026-11-16 (Bridge run 20261116-001, task 001) · **Updated:** 2026-11-22 (Bridge run 20261122-002, task 001: the M08 release, commit and push under D-114, §3.6; §4 closed); 2026-11-21 (Bridge run 20261120-004, task 001: the final acceptance candidate, §3.3); 2026-11-20 (Bridge run 20261120-003, task 001: the proposed release scope, research gaps, backup and restore, and the storage errata, §3.2; §4 brought up to date); 2026-11-20 (Bridge run 20261120-002, task 001: the four witnesses over all of John under D-109, §3.1); 2026-11-20 (Bridge run 20261120-001, task 001: the witness transcription pilot under D-108, §3); 2026-11-17 (Bridge run 20261116-002, task 002: the Buddhist corpus under D-107 and the research panel, §2.4); 2026-11-17 (Bridge run 20261116-002: the first real batch, counts and alignment, §2); 2026-11-16 (task 002: rework after the independent review REVIEW-001, §1.5)

This is the worker's record of M08's increments: what each one built, how it was checked, and what remains. It accepts nothing and makes no decision. The current state of M08 is in [STATUS](STATUS.md).

## 0. Before this record

The M04 real-text slice (OD-RT, D-102, D-103, Bridge run 20261026-001) already delivered a thin part of M08:
- one owner-authorized dataset (eBible `russyn`);
- one adapter (`ebible-usfx` 1);
- one imported book (John, 879 verses), through the local CLI.

The handoff after M07 is [M08_HANDOFF](M08_HANDOFF.md).

## 1. First increment: first batch, durable and recoverable imports (run 20261116-001)

**Approved scope.** From the owner-approved goal of run 20261116-001: choose a first corpus batch, prepare its imports, and make imports idempotent and recoverable.
- **Baseline:** `main` `7bc6e2bde084154f43d2585c4194338295c1c387` (the M07 release).
- **The goal grants no new dataset authorization.** It excludes:
  - live changes, deployment, commit and push;
  - Bridge changes;
  - new infrastructure or packages without an approved need;
  - manuscript, attestation and parallel engines;
  - M09 or later work, and AI.

**State on 2026-11-16: implemented and tested in isolation (task 001), reworked after REVIEW-001 (task 002); awaiting independent review.** Not deployed, not committed. M08 is not complete.

### 1.1 What was built

| Area | Change |
|---|---|
| First batch | [M08_FIRST_BATCH](M08_FIRST_BATCH.md) and `Curation/Corpus/first-batch.json`:<ul><li>18 entries: John authorized, 10 pending, 4 deferred, 2 blocked, 1 excluded;</li><li>curated import profiles get a `scope` (Authorized or Pending, with its reference) and an `expectedCoverage` (chapters, verses);</li><li>pending profiles for Luke, Mark and Matthew from the stored `russyn` package.</li></ul> |
| Jobs | Tables `import_job` and `import_job_event`; a job link and attempt number on `import_run`. Each job has:<ul><li>a lease with a fencing token, a heartbeat, bounded retries and backoff;</li><li>cancellation and an attempt time limit;</li><li>checkpointed writing in batches of whole chapters;</li><li>recovery of interrupted attempts.</li></ul> |
| Revisions | The statuses `superseded` and `discarded`. A new input is **held** until the owner decides (`import publish` or `import reject`, with a decision text). The immutability trigger allows only published → superseded |
| Acquisition | Changed bytes become a new dataset version (the old one is kept). Transient download failures are retried twice and logged |
| CLI | The verbs:<ul><li>`import <profile>` (now a durable job, in the foreground);</li><li>`import validate`, `import publish`, `import reject`;</li><li>`jobs enqueue`, `jobs work`, `jobs status`, `jobs cancel`;</li><li>`batch readiness`, `batch run`.</li></ul>`ImportJobs:*` settings; an optional hosted worker, off by default |
| Migration | `20261116113613_ImportJobs`, with reviewed SQL for the same-version foreign key and the trigger function |

The design is in [M08_DESIGN_VERIFICATION §2](M08_DESIGN_VERIFICATION.md#2-design).

### 1.2 How it was checked

All checks ran in isolated Compose projects (`rtm08-upgrade`, `rtm08-fresh`, `rtm08-faults`); the live stack was only read. Details: [M08_DESIGN_VERIFICATION §3](M08_DESIGN_VERIFICATION.md#3-verification).

- **Upgrade of a live copy.** The migration preserved every M07 row and column. A repeat import of John gave `Unchanged`, with the same revision `01a17789…` and digest `5d684d72…`. `smoke.ps1 -Import` passed 70/70.
- **Empty database.** The import was `Succeeded`, and the content was identical to live at row level. A repeat gave `Unchanged`.
- **The real changed `russyn` package** (upstream 30 Oct 2026) became dataset version 2:
  - John from it has the same digest, and its import was held;
  - reject, then publish, worked with synthetic decision texts in isolation;
  - the old revision was superseded and kept, and locators were re-derived.
- **Fault scenarios**, each recovered with no duplicate and no partial revision left:
  - the worker killed mid-write;
  - a frozen worker whose lease was taken over;
  - concurrent imports;
  - the worker killed during commit, and the database killed during commit;
  - cancellation, a time limit and a terminated session;
  - a corrupted stored file, a synthetic coverage mismatch and a missing adapter;
  - rights revoked before and during an import;
  - an imported input that the owner rejected;
  - the hosted worker.
- **The final image** repeated the fresh, upgrade and smoke checks.
- **Live** was identical before and after (data snapshots, containers, start times, restarts).

### 1.3 Limits and open points

These are in [M08_DESIGN_VERIFICATION §4](M08_DESIGN_VERIFICATION.md#4-limits-and-what-remains). The main ones:
- the initial corpus is not imported, because only John is authorized *(wording of 2026-11-16; D-106 to D-109 authorized more later; the current state is in §4)*;
- Mark and Matthew need a later adapter version;
- the live store holds the older package version;
- locators must be re-derived after a publish decision (fixed in task 002, §1.5);
- `Down` was not run.

### 1.4 Decisions the owner is asked for

[M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md) (in Russian): the review and deployment of this increment; the scope of the next imports; the changed `russyn` package; and the policy choices made here as routine design.

### 1.5 Rework after the independent review (task 002, 2026-11-16)

The owner sent the increment back for rework ("Отправляй на доработку"); this is not an acceptance and not a deployment authorization. Answers to the four findings of REVIEW-001, with the checks: [M08_DESIGN_VERIFICATION §5](M08_DESIGN_VERIFICATION.md#5-rework-after-the-independent-review-task-002).

| Finding | What changed | Checked (isolated, final image `sha256:8a972b47…`) |
|---|---|---|
| 1. A publish decision switched the revision without locators (404) | Locators are prepared before the switch and stored in the publication's transaction (`import publish` and a first publication) | Publish on a live copy: reader and locator API consistent at once (879/879); preparation refused, database error mid-insert and killed process: nothing changed, retry publishes; first publication with a mapping records locators |
| 2. `engwebp`, `ukr1871` not prepared | Curated source records with rights evaluations (2026-11-16), pending profiles, manifest and readiness; no authorization | Acquisition refused before any request (0 fetch attempts; control fetch attempted); readiness separates 3 owner decisions from 5 technical steps |
| 3. Mark, Matthew not ready | Adapter version 2 (paragraph starts kept as `segment.markup`, migration `20261116151720_SegmentMarkup`), pinned per profile; coverage recounted (Mark 16/678/17, Matthew 28/1071/2643) | John read with version 2 = version 1 text, 21 milestones; neutral fixtures: version 2 reads and refuses as designed, version 1 refuses; Mark and Matthew themselves not run (D-102) |
| 4. Lost commit response, hosted worker in Compose untested | The reconciled result reports the stored success message | Lost commit response with the process alive: reconciled, one publication, repeat `Unchanged`; the `api` service's worker killed and restarted mid-write: taken over, published once; job scenarios repeated on the final image; upgrade, fresh and smoke 70/70 |

Remaining limits: [M08_DESIGN_VERIFICATION §5.6](M08_DESIGN_VERIFICATION.md#56-limits-after-task-002).

## 2. Second increment: the first real batch, counts and alignment (run 20261116-002)

**Approved scope.** From the owner-approved goal of run 20261116-002 and [D-106](DECISIONS.md#d-106) (local storage and private reading only):
- **A:** Luke, Mark and Matthew from the stored `russyn` package; John from `engwebp` and `ukr1871` (4 works, 6 versions);
- **B:** a minimal Buddhist corpus from sources with clear terms, otherwise prepared and reported as blocked with one owner choice;
- **C:** reference-based passage alignment (IMP-10), sourced metadata and character counts (D-096).

**State on 2026-11-17: A and C implemented and verified in isolation on one final image; B blocked on an owner decision; awaiting the owner's review.** *Later on 2026-11-17 (task 002):* B was implemented under D-107 and verified in isolation (§2.4). Not deployed, not committed. M08 is not complete.

### 2.1 What was built

| Area | Change |
|---|---|
| Batch | Five entries of [M08_FIRST_BATCH](M08_FIRST_BATCH.md) `Authorized` (D-106), with coverage and content digests; source records with D-106 authorizations |
| Adapter | `ebible-usfx` 3: paragraphs, poetic lines, `w`/`wj` spans, footnotes and cross references kept as markup schema 2 (digest `rt-content-v3`); versions 1 and 2 unchanged |
| Catalogue | Works `matthew`, `mark`, `luke` (Christianity), `new-testament` members 2–4, `nt-verse` schemes and locator mappings |
| Counts | Table `revision_character_count` (migration `20261116171512_CharacterCounts`), method `rt-chars` v1, layer `base` (extended grapheme clusters of the displayed text, no normalization); stored with each publication; `counts record`; `GET /api/text-versions/{key}/character-counts`; the library card shows the count |
| Alignment | Rule `rt-align-ref` v1, computed from the recorded locator sets, never stored, with revision pinning and a digest; `GET /api/works/{key}/alignment`, CLI `align` |

Design: [M08_DESIGN_VERIFICATION §6.2](M08_DESIGN_VERIFICATION.md#62-design).

### 2.2 How it was checked

All in isolated Compose projects (`rtm08c-*`); live was only read. Details: [M08_DESIGN_VERIFICATION §6.4](M08_DESIGN_VERIFICATION.md#64-results).
- **Upgrade of a live copy:** all five imports `Succeeded`, repeats `Unchanged` with the same ids; M07 content and every live row id kept; smoke `-Import` 70/70.
- **Independent references:** 0 text and markup differences in all six versions; counts equal ICU; the John alignment (879 loci, all 1:1) recomputed with the same digest.
- **Empty database:** `batch run` imported all six; counts equal; engwebp's upstream republication of 17 Nov (markup only) imported exactly.
- **Scenarios:** a revision change keeps a pinned alignment reproducible; a failing or killed count insert leaves nothing half-written; concurrent `counts record` runs write one row; adapter 3 refuses six unsupported constructs on neutral fixtures; revoked rights hide the version from counts and alignment.
- **Preview** on http://127.0.0.1:18580 (smoke 66/66); **live** unchanged (smoke 66/66).

### 2.3 Limits and decisions

- **Part B was blocked:** no original-language source with clear terms outside SuttaCentral; the Project Gutenberg translation needs its license accepted. The decision asked: [M08_OWNER_DECISIONS_RU §Р8](M08_OWNER_DECISIONS_RU.md). *Resolved by D-107 for local storage and private reading (§2.4).*
- **The reader does not use the alignment yet** and does not display stored notes (M09 UI work).
- Other limits: [M08_DESIGN_VERIFICATION §6.6](M08_DESIGN_VERIFICATION.md#66-limits-after-run-20261116-002).

### 2.4 Task 002: the Buddhist corpus and the research panel (2026-11-17)

**Basis.** The owner's authorization [D-107](DECISIONS.md#d-107) («Нормально будем использовать. Разрешаю оба источника для локального хранения и личного чтения.»): *LocalStorage* and *PrivateReading* only, of the VRI Pali Dhammapada file and Project Gutenberg eBook #2017 (Müller's English Dhammapada). It resolves Р8 for these two uses only.

**State: implemented and verified in isolation on one final image (`sha256:7d965216…`); awaiting the owner's review.** Not deployed, not committed. M08 is not complete.

| Area | Change |
|---|---|
| Sources | VRI `romn/s0502m.mul.xml` pinned to commit `d9d37750…` (SHA-256 `17bd8e40…`); `pg2017.txt` from the official mirror (SHA-256 `f2d09ebf…`). Terms quoted verbatim in the curated records; Project Gutenberg's terms are kept apart from the translation's copyright |
| Adapters | `vri-cst` 1 (VRI XML) and `gutenberg-text` 1 (Project Gutenberg plain text). Narrow: anything unsupported refuses the import. Front matter, service header and licence, homage line and closing section are recorded as not imported. Nothing is normalized |
| Corpus | Work `dhammapada` (Buddhism): the Pali edition `vri-dhammapada` (26 vaggas, 423 verses) and the English translation `muller-dhammapada` (26 chapters, 414 passages for verses 1–423); two new entries of the first batch, `Authorized` |
| Model | Division title and closing line; digest `rt-content-v4`; locator method `VerseNumber` v1 (a passage «58, 59.» stands at both loci); migration `20261117110437_DivisionTextVerseLocators` |
| Alignment | 423 loci, 405 one-to-one, 18 loci shared by 9 merged Müller passages; none missing or split. The summary now counts merged verses (`sharedSegmentLoci`) |
| Research panel | Uses the alignment. An edition shown is no longer called absent. Each other version is named with its passage keys at this reference. "Checking", "could not be checked" and "no data" are told apart, with no per-version claim. No text of another version, and no new buttons (en/uk/ru) |
| Defects fixed | D1 `jsonb` reordered span attributes (latent since M07); D2 a contents line without a colon; D3 a race for a new work was permanent (23505 now retryable); D4 and D5 in the panel |

**Checked** in isolated Compose projects (`rtm08d-*`), with live only read. An empty database and an upgrade of task 001's verified state: 0 differences against an independent extraction; counts equal ICU; the Pali check is clean. The Christian six and M07 are unchanged. 16 synthetic negative fixtures were refused; concurrent imports recovered; revoking rights hides the version. The browser checks of the panel passed 18 of 18. Preview http://127.0.0.1:18590, smoke 66/66; live smoke 66/66. Details: [M08_DESIGN_VERIFICATION §7](M08_DESIGN_VERIFICATION.md#7-the-buddhist-corpus-and-the-research-panel-run-20261116-002-task-002).

## 3. Third increment: witness transcriptions, the CNTR pilot (run 20261120-001)

**Basis.** The owner's authorization [D-108](DECISIONS.md#d-108): *LocalStorage* and *PrivateReading* only, of four CNTR Class 1 files: P66, 01, 03 and 05, at commit `4e743a41…`, under CC BY-SA 4.0, for this pilot. The pilot passage is John 7:52–8:12.

**State: implemented and verified in isolation on one final image (`sha256:20583eec…`); awaiting the owner's review.** Not deployed, not committed. M08 is not complete, and the final witness selection is the owner's.

| Area | Change |
|---|---|
| Sources | Four MES files, 4,018,075 B together, stored unchanged; the attribution to Alan Bunning / CNTR, the licence and the commit are kept. The README's "Attribution 4.0" headings beside the "Attribution-ShareAlike" statement are recorded, not resolved. No images, no NTVMR/INTF |
| Adapter | `cntr-mes` 1 on the CNTR grammar `MES.g4`. Breaks, remnants, damaged and supplied letters, nomina sacra, numeric abbreviations, alternate verse divisions and corrections by hand are kept as markup. A sign it does not support refuses the import with its line and position. Lines outside the passage are counted and never imported |
| Model | Migration `20261120115554_WitnessTranscriptions`: transcriptions as a kind of text version with a witness; attestations per witness and locus by rule `cntr-mes-verse` v1; two coverage records per revision (the file, and what was imported); locator method `MesReference` v1 |
| Reading | Only `GET /api/works/{work}/witnesses?from=&to=` and the CLI `witnesses`. The reader, translations, counts endpoint, alignment and research panel never show a witness. The panel says the witnesses are not shown there |
| Result | 14 loci per witness. P66, 01 and 03 have text at 7:52 and 8:12 and code 7:53 and 8:1–11 `-` (absent where the corresponding text survives); 05 has text at all 14. The absence of the pericope is a result, not an error, and nothing was filled in from another version |
| Defects fixed | W1: a word made of breaks only (`x{/}`) was refused although `MES.g4` allows it (found by the independent reference). W2: `catalogue locators` refused a whole database where the pilot is not imported (found by the empty-database path). A guard was added for a transcription with no line in the passage |

**Checked** in one isolated Compose project (`rtm08e-pilot`), with live and the previews only read:
- the stored witness passage against an independent regex extraction: 354 of 354 checks pass, on the upgrade path, the empty-database path and the API;
- synthetic fixtures: a control and a variant pass 35/35 each, and 21 one-defect files are refused with their exact findings;
- repeats are `Unchanged`; a new revision is held, then rejected or published;
- concurrent imports, a kill during evidence writing (nothing visible, then the same digest), and revoked rights (the column disappears);
- the eight versions, both alignments, counts and M07 are unchanged;
- the research panel passes 9 of 9 in en/uk/ru.

Storage: the four fragments add about 0.4 MB to the database; estimates for whole John and for 10, 50 and 100 witnesses are in the run's `storage-report-ru.md`. Details: [M08_DESIGN_VERIFICATION §8](M08_DESIGN_VERIFICATION.md#8-witness-transcriptions-the-cntr-pilot-run-20261120-001-task-001).

### 3.1 Extension to all of John (run 20261120-002)

**Basis.** The owner's extension [D-109](DECISIONS.md#d-109) of D-108: the same four files, all of John, LocalStorage and PrivateReading only.

**State: verified in isolation on one final image (`sha256:240855409cfc…`); awaiting Codex's review and the owner's decision.** Not deployed, not committed. M08 stays open.

| Area | Change |
|---|---|
| Curation | The four profiles name John 1.1–21.25 (879 loci); expected coverage P66 21/836, 01 21/879, 03 21/879, 05 19/713; scope D-109. Rights evaluation and authorizations unchanged |
| Defect fixed | W3: a verse the original scribe left out and then wrote in (CNTR `x{} {…}`: P66 John 17:16, 01 John 19:20 and 21:25) was refused by the import guard although the adapter read it fully. Accepted now when the original scribe's reading has letters; text only in a later hand's reading is still refused |
| Unchanged | Adapter `cntr-mes` 1, rule `cntr-mes-verse` 1, markup schema 3, digest method, schema |
| Result | Full John for all four: 3 516 attestations (3 260 present, 47 absent where the text survives, 209 insufficient evidence), 3 307 segments. The pilot revisions are superseded and kept |

**Checked:**
- 20 504 / 20 504 against an independent reference on the upgrade path, the fresh path and the API;
- extension held → published, with the fragment kept; repeats `Unchanged`;
- synthetic refusals store nothing; an interrupted full import recovers to the same digest;
- the eight versions, alignments and M07 checks unchanged; smoke 66/66.

**Storage:** +7.68 MB of database for the four full witnesses (fresh path); the whole database is 26.9 MB. Hosting scenarios, WAL, retention and cleanup candidates are in the run's `storage-report-ru.md`. Details: [M08_DESIGN_VERIFICATION §9](M08_DESIGN_VERIFICATION.md#9-witness-transcriptions-the-four-cntr-witnesses-over-all-of-john-run-20261120-002-task-001). *Errata (run 20261120-003, §3.2):* the report compared this database-only delta with a forecast that included the source files, and its hosting total is withdrawn.

### 3.2 Release scope, research gaps, backup and restore (run 20261120-003)

**Basis.** The owner-approved goal of run 20261120-003:
- M08 only;
- no corpus expansion beyond approved sources and no new authorization;
- no public use, scans, contacts or new packages;
- no deployment, commit or push.

The final release scope, its exceptions and M08 acceptance are the owner's.

**State: done in isolation; nothing approved.** No code change, no image build, no import. The image `sha256:240855409cfc…` was reused. Evidence (gitignored): `data/verification/20261120-003/`.

| Block | Result | Record |
|---|---|---|
| Release scope | **Proposed:** 5 works, 8 editions and translations, and 4 witness transcriptions of John, with exact quantities, digests and files from the verified candidate. Release inclusion, rights and technical readiness are kept apart. The differences from INITIAL_CORPUS (O1–O8) are a proposal. `first-batch.json` is unchanged and launches only its 8 authorized entries | `corpus-release-review-ru.md`, `release/m08-release-manifest-proposed.json` |
| Research gaps | No source-attested parallels or correspondences exist in the authorized data. Manuscript holdings, shelfmarks and dates were collected with citations, but there are no model fields for them. Physical locators are unavailable under the current permissions. Each gap has a proposal; none is counted as implemented | `research-gaps-ru.md` |
| Backup and restore | **PASS, run once in isolation:** dump, files and configuration (12 766 396 B) restored into a new empty project with a new credential. Fingerprint identical; 12/12 `import validate`; 253/253 API responses; 20 504/20 504; smoke 66/66. Missing and altered files are refused | `backup-restore-runbook.md`, `backup-restore-results.json` |
| Storage errata | The database delta plus the source files is 11 693 979 B ≈ 11.7 MB, not "35–57 % below" the 12–18 MB forecast. The "≈ 4.1–4.2 GB per server" total is withdrawn, and hosting sizing is deferred by the owner | `storage-correction-ru.md` |

Details: [M08_DESIGN_VERIFICATION §10](M08_DESIGN_VERIFICATION.md#10-release-scope-research-gaps-backup-and-restore-and-storage-errata-run-20261120-003-task-001); decisions Р20–Р25 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md).

### 3.3 Final acceptance candidate (run 20261120-004)

*Task 001, 2026-11-20 to 2026-11-21, under the owner's instruction «Хорошо, давай ему задание по завершению M08.» ([D-112](DECISIONS.md#d-112)). Ready for Codex's review and the owner's decision; M08 is not accepted.* *(Wording of 2026-11-21. The owner accepted M08 on 2026-11-22, [D-113](DECISIONS.md#d-113).)*

**Built:**
- **The release as one source of truth:** `m08-release-candidate` in `first-batch.json`, with 12 entries. `batch readiness` reports it complete.
- **Manuscript records (LIB-11):** holdings and production date claims (`witnesses record`, `witnesses show`, `/api/witnesses`). The curated file holds 12 holdings and 6 date claims of P66, 01, 03 and 05, all cited from catalogue records, with 4 new references. 72 of 72 quotations were checked. A manuscript's date is never a work's.
- **The `russyn` PrivateReading basis restated under D-106** (`rights record`). The old row is kept as `superseded`, and the verdicts are unchanged.
- **Backup scripts version 1** with PASS / FAIL / STOP outcomes.

**Checked on the final image** (`sha256:1d137a7a…`, project `rtm08h-final`):
- the upgrade from a read-only dump of live M07 (M07 content unchanged, 6 additive migrations);
- the fresh path;
- 8 real acquisitions;
- every repeat `Unchanged`;
- 12/12 validations;
- backup and restore: 18/18, 8/8, 33/33, and 11 negative cases;
- negatives for rights, markup and witness facts;
- a host reboot and a deliberate kill;
- the UI, 9/9;
- live and every protected stack unchanged.

One defect, found on build 1 and fixed in build 2: `/api/witnesses` listed no transcriptions.

**Open, reported:**
- the backup scripts do not support the M07 schema;
- the witnesses' `identityBasis` text is outdated and immutable (*resolved in run 20261121-001, §3.4*);
- the Docker VHD is about 48 MiB over its 2 GiB budget;
- `engwebp` was republished on 19 Nov (markup only).

Details: [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md), [M08_DESIGN_VERIFICATION §11](M08_DESIGN_VERIFICATION.md#11-final-acceptance-candidate-run-20261120-004-task-001), [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md) (not executed).

### 3.4 Rework after Codex REVIEW-001 (run 20261121-001)

The owner sent the run-004 candidate back for rework, asked for a preview to click through and asked for a summary of the
whole product before the decision: «Хорошо, отправим его на доработку, а после этого я хочу зайти в приложение,
проклацать и посмотреть, что у нас на данный момент есть. А также перед утверждением напиши мне краткую выдержку
функционала, который был реализован в целом».
- **Finding 1, the backup self-test on paths with spaces:** fixed in `scripts/backup/selftest.sh` (`printf %q`, no path
  through `sed`). Before the fix it stopped (10/16) on a path with spaces and shell characters; after it, 28/28 on that
  path and on a plain one. The operational backup scripts are unchanged.
- **Finding 2, the witness API contradicted itself:** `identityBasis` is now `{asOf: "Registration", text}`, the stored
  text verbatim. The current state comes only from the records: `extantCoverage` on the records, and `holdingsUnknown` and
  `undated` on the passage columns. There is no schema or data change. The fix is checked on present (P66) and absent
  (the synthetic witness of `f_neg`) data; the API is identical to build 2 apart from this.
- **Candidate:** build 3 `sha256:2b0f4abf…`, one build. The preview http://127.0.0.1:18630 runs it on `f_up`.
- **Checks:**
  - the 12 digests and the release facts are unchanged;
  - `import validate` 12/12 on the preview and on the restored backup;
  - smoke 66/66;
  - a browser click-through 49/49 in en/uk/ru.
- **Runbook:** the rollout restores the verified release package with its 9 pinned source packages instead of acquiring
  from URLs.
- **For the owner:** `data/verification/20261121-001/owner-walkthrough-ru.md` (the click route) and
  `functionality-summary-ru.md` (what the product does, in three parts).
- Not accepted, deployed or committed. Details: [M08_ACCEPTANCE_REPORT §7](M08_ACCEPTANCE_REPORT.md#7-rework-after-codex-review-001-bridge-run-20261121-001). *(As of 2026-11-21. Accepted 2026-11-22, [D-113](DECISIONS.md#d-113).)*

### 3.5 Release preparation after acceptance (run 20261122-001)

*Task 001, 2026-11-22, after the owner's acceptance ([D-113](DECISIONS.md#d-113)). Isolated; no live change, no code
change, no commit.*
- **Release package check:** the run-001 recheck compared two sorted lists made under different locales (30/32). It is
  replaced by a set-based check of the exact paths and each SHA-256: fixtures 17/17, the real package 21/21, the corrected
  recheck 32/32 under `C` and `en_US.UTF-8`.
- **Auxiliary restore API 18631:** Docker Desktop stopped its engine as the host went to sleep. On the next start only
  the `unless-stopped` containers came back; this one, with policy `no`, stayed at exit 255. The same container was
  started; `verify-restore.sh` 32/32.
- **Rollout rehearsal:** steps 0–11, R-SWITCH and R-DB of [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md) on stand-ins
  (§3.1 there). The window took 24 s; smoke 66/66; 12/12 versions equal to the package; UI 49/49; after R-SWITCH every
  API read equals the pre-switch capture.
- Live, the preview 18630, the test databases and the package are unchanged.
- Evidence: `data/verification/20261122-001/` (gitignored).

### 3.6 Release, commit and push (run 20261122-002)

*Task 001, 2026-11-22, under the owner's instruction [D-114](DECISIONS.md#d-114) to finish M08 with its commit and
push.*
- **Live release:** the rehearsed runbook was executed from frozen command blocks, compared with the rehearsed ones
  before execution ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)).
  - The API was down 20.2 s.
  - `restore.sh` 8/8, `verify-restore.sh` 32/32, smoke 66/66.
  - 12/12 versions equal to the package and to the preview `f_up`.
  - The API equals the preview 18630 apart from identifiers and times.
  - UI 49/49.
  - The backup after the release: 18/18, verified 33/33.
  - No rollback was needed.
- **Kept:** the M07 database `religiontexts_m07_20261122`, the old store, the rollback tag and the pre-release dump.
  PostgreSQL, the other stacks, the previews, the test databases and the package are unchanged.
- **Repository:** the set-based package check of §3.5 moved to `scripts/backup/tree-check.js` (17/17 fixtures again);
  the documents updated; the Release build checked; the M08 work committed and pushed normally to `origin/main`.
- Evidence and the commit hash: `data/verification/20261122-002/` (gitignored).

## 4. What M08 still needs

*Updated 2026-11-22 (run 20261122-002):* nothing. M08 is accepted ([D-113](DECISIONS.md#d-113)) and released, committed
and pushed ([D-114](DECISIONS.md#d-114)); D-114 closed Р27 and Р28. The limitations recorded for acceptance stay in
force, among them OI-1 (a manual procedure for M07).

*Updated 2026-11-22 (run 20261122-001):* M08 is accepted ([D-113](DECISIONS.md#d-113)). Still needed:
- the explicit `engwebp` package choice (Р28 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md));
- the rollout authorization (the runbook is rehearsed in isolation);
- commit and push, with their own authorization.

*Updated 2026-11-21 (run 20261121-001):*
- the owner's acceptance;
- the `engwebp` package decision;
- the rollout, which now restores the pinned package, and the commit, each with its own authorization.

OI-2 (the witness identity note) is resolved, and OI-1 stays an explicit limitation.

*Updated 2026-11-21 (run 20261120-004). The revised acceptance matrix is in [M08_DESIGN_VERIFICATION §11.4](M08_DESIGN_VERIFICATION.md#114-m08-acceptance-matrix-revised-for-this-candidate).*

- **The owner's acceptance** of the candidate, including the agreed deferrals: the rest of INITIAL_CORPUS, physical locators and parallels (D-111).
- **A rollout to live**, with its own authorization ([M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md)), and separately a commit and push. Today live serves only `synodal-john`.
- **Open items, if the owner wants them before acceptance:**
  - backup-script support for the M07 schema;
  - a correctable witness identity note;
  - the `engwebp` package choice.

*As of run 20261120-003 (kept):*

*Updated 2026-11-20 (run 20261120-003). The acceptance matrix is in [M08_DESIGN_VERIFICATION §10.4](M08_DESIGN_VERIFICATION.md#104-m08-acceptance-matrix-after-run-20261120-003).*

From the [roadmap](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1):
- **The initial corpus, imported end to end.** The 12 versions authorized by D-102/D-103 and D-106 to D-109 are imported in isolation only (§2, §2.4, §3, §3.1). *(Erratum, run 004: `synodal-john` has been on live since M04.)* The rest of INITIAL_CORPUS is not. Whether the proposed release scope (§3.2) is accepted for M08 is the owner's decision, and nothing is on live.
- **Adapters for the other formats:** SBLGNT, RP2018, EpiDoc and HTML wait for authorizations.
- **Witness transcriptions with physical locators, lacunae and coverage (IMP-11):**
  - present: lacunae and signs as markup, plus file and import coverage;
  - missing: physical locators (no permitted source has them) and extant coverage (only book level, from cited sources);
  - missing: manuscript records (holding, shelfmark, dates; LIB-11).
- **Attestation data:** done for the four witnesses.
- **Source-attested parallels:** none implemented; moved to the dedicated M11–M12 Text relationships block by owner decision D-111 (2026-11-20), no longer an M08 blocker. Preserve the research inventory for that block.
- **A backup and restore procedure run once:** done in isolation (§3.2), not on live.

Reference-based alignment and character counts were built in §2 (alignment at verse level within a work; no versification mapping). The research panel uses the alignment since §2.4; M09 covers library/reader placement; the detailed relationships comparison experience is designed with M11–M12 under D-111.
