# Project status — ReligionTexts

**Current release update (2026-11-22):** **M08 is complete: accepted ([D-113](DECISIONS.md#d-113)) and released to the local stack under the owner's instruction [D-114](DECISIONS.md#d-114)** (Bridge run 20261122-002, task 001). Live 8080 runs build 3 with the accepted 12-version package; every gate of the rehearsed runbook passed and no rollback was needed ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)). The M08 changes are committed on `main` and pushed normally to `origin/main` (§2). The corpus and the usage permissions are unchanged; M09 UI improvements stay planned, with no implementation started.

**Earlier updates:** 2026-11-22 (M08 accepted by the owner, D-113; release preparation, Bridge run 20261122-001, task 001: both operational follow-ups resolved in isolation and the runbook, R-SWITCH and R-DB rehearsed on stand-ins, with the release not executed); 2026-11-21 (M08, Bridge run 20261121-001, task 001: the rework after Codex REVIEW-001 (both P2 findings fixed, build 3), the owner preview on 18630, a functionality summary and a revised runbook that restores a pinned package; ready for review, not accepted); 2026-11-21 (M08, Bridge run 20261120-004, task 001: the final acceptance candidate, with manuscript records, the `russyn` restatement, backup scripts v1, a real backup and restore, the acceptance report and a rollout runbook that was not executed; ready for review, not accepted); 2026-11-20 (M08, Bridge run 20261120-003, task 001: the proposed release scope, the research data gaps, a verified backup and real restore of the candidate, and the storage errata; documentation and evidence only); 2026-11-20 (M08, Bridge run 20261120-002, task 001: the four CNTR witnesses over all of John under D-109, verified in isolation); 2026-11-20 (M08, Bridge run 20261120-001, task 001: the witness transcription pilot of D-108, four CNTR transcriptions of John 7:52–8:12, verified in isolation); 2026-11-17 (M08, task 002 of Bridge run 20261116-002: the Buddhist corpus of D-107, the VRI Pali and Müller's English Dhammapada, and the research panel's alignment states, verified in isolation); 2026-11-17 (M08 second increment: the first real batch of D-106, character counts and reference alignment, verified in isolation; the Buddhist corpus blocked on an owner decision; Bridge run 20261116-002); 2026-11-16 (M08 first increment reworked after the independent review REVIEW-001, awaiting independent review again; Bridge run 20261116-001, task 002); 2026-11-16 (M08 first increment: the first corpus batch and durable, recoverable imports, implemented and tested in isolation, awaiting review; Bridge run 20261116-001); 2026-11-15 (the M07 release: D-105, local rollout of candidate I, commit and push; Bridge run 20261115-003); 2026-11-15 (the owner's acceptance of M07 and approval of the six descriptions, D-104; candidate I; Bridge run 20261115-002); 2026-11-15 (M07 remaining work and owner packet, Bridge run 20261115-001); 2026-11-14 (final M07 verification, Bridge run 20261114-004); 2026-11-14 (M07-F, Bridge run 20261114-003); 2026-11-14 (M07-E, Bridge run 20261114-002); 2026-11-14 (M07-D, Bridge run 20261114-001); 2026-11-13 (created on 2026-11-06 in the documentation reorganization, Bridge run 20261106-002) · Related: [Roadmap](ROADMAP.md) · [Decision register](DECISIONS.md) · [Open questions](OPEN_QUESTIONS.md) · [Documentation map](README.md)

This page is the short current overview: where each milestone stands, what is still open, and where documents disagree. It holds no task history and makes no decision or approval. Every line links to the record it rests on. If this page and that record differ, the record wins, and this page is corrected.

- **Not established here:** the current state of the running application, the database or the containers. The records below give that state as of their own dates; it was not re-checked for this page.
- **The documentation reorganization** (Bridge run 20261106-002, 2026-11-06 to 2026-11-07) was independently reviewed and accepted as complete within the approved documentation-only scope on 2026-11-07. It changed Markdown documentation only, with no code, configuration, data or runtime change. It was committed together with the M05 work in `92a7080` (§2). The [documentation map](README.md) says where each kind of information is kept, and the decision register's process entry is in its [change log](DECISIONS.md#3-change-log).

## 1. Milestones

The plan, scope and acceptance criteria of each milestone are in the [roadmap](ROADMAP.md#2-status-overview). **MVP and Phase 1 completion are separate (D-070).** M01–M12 deliver the MVP; Phase 1 completion has its own criteria ([OQ-38](OPEN_QUESTIONS.md#oq-38--phase-1-completion-criteria)).

| Milestone | Status | Basis |
|---|---|---|
| M01 Product documentation | Complete | [ROADMAP M01](ROADMAP.md#m01--product-documentation--foundation--complete) |
| M02 Source repository and licensing research | Complete (research, 2026-10-23). The permission questions OQ-40–OQ-44 are open and block ingestion of the affected datasets only | [ROADMAP M02](ROADMAP.md#m02--source-repository-and-licensing-research--p1), [OQ-40](OPEN_QUESTIONS.md#oq-40--pali-text-society-edition-on-gretil) |
| M03 Domain and data model design | Marked complete (2026-10-23) in the roadmap overview. Whether the owner's approval also signed off its recommendations is unconfirmed: see discrepancy 1 | [ROADMAP M03](ROADMAP.md#m03--domain-and-data-model-design--p1) |
| M04 Technical architecture | In progress. The M04A blueprint is the owner-approved implementation baseline. Blueprint steps 1–8 are implemented (2026-10-23 to 2026-10-26) on a real text by owner decision OD-RT (D-102, D-103). The remaining M04 topics are open | [ROADMAP M04](ROADMAP.md#m04--technical-architecture--p1), [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) |
| M05 UI prototype | **Accepted as complete within the approved prototype scope** by the final independent review of 2026-11-05. No known mandatory M05 blocker remains. This is not Phase 1 completion; the limits in §3 stay in force | [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) |
| M06 Project bootstrap | **Accepted as complete by the owner on 2026-11-09 within the reviewed local-prototype scope.**<ul><li>The bootstrap scope came with the first vertical slice.</li><li>Configuration validation (INF-09) and structured logging with request and command correlation (INF-11) were added in Bridge run 20261107-001 (2026-11-07 to 2026-11-08).</li><li>The review found no mandatory technical blocker and recommended accepting the implementation as a local prototype, with limits.</li><li>Deployed to the local stack on 2026-11-09 and checked there by the worker (§2).</li></ul> | [ROADMAP M06](ROADMAP.md#m06--project-bootstrap--p1), [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md) (the review: §13) |
| M07 Database foundation | **Complete: accepted by the owner on 2026-11-15 ([D-104](DECISIONS.md#d-104)) and released the same day ([D-105](DECISIONS.md#d-105)).** The local stack runs the M07 release image `religiontexts-api:m07def-20261115` (`sha256:e2443647…`), with the six r1 descriptions served as reviewed. The M07 work is committed and pushed to `origin/main` ([M07_ACCEPTANCE_REPORT §4.2](M07_ACCEPTANCE_REPORT.md#42-release-local-rollout-commit-and-push-run-20261115-003)). *Until the release (run 20261115-002):* accepted, with M07-D/E/F, the publication dates and the approved descriptions not deployed or committed. *The history below keeps the wording of its dates; until 2026-11-15 it read "Started, not complete."* Block **M07-A** (traditions, their names and work–tradition associations, from the database through the API to the UI) was implemented and verified in isolation on 2026-11-09 (Bridge run 20261109-004). On 2026-11-10 the independent review found one defect (R1: the shared tradition list could stay in its loading state). It was corrected and verified in task 002, and the re-review closed it. **The owner accepted block M07-A on 2026-11-10.** That accepts the reviewed implementation block only, not all of M07. **Deployed to the local stack on 2026-11-12** (run 20261110-001, task 002) under the owner's authorization of the local rollout, from [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) with its Windows erratum, and checked there by the worker (§2). Not committed or pushed. *Corrected 2026-11-13:* committed and pushed as `d5625650` on `main` after the owner's publication authorization of 2026-11-12 (§2). *2026-11-13:* blocks **M07-B** (collections) and **M07-C** (reference schemes and segment locators), approved by the owner on 2026-11-12 (Bridge run 20261112-001), are implemented and verified in isolation and ready for independent review. They are not reviewed, deployed or committed. *Later on 2026-11-13:* after the independent review (run 20261113-001), **the owner accepted blocks M07-B and M07-C**, again for these blocks only, not all of M07. They were **deployed to the local stack on 2026-11-13** (run 20261113-002) from [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md) and checked there by the worker (§2). Not committed: commit and push are reserved for the coordinator after an independent review of the rollout. Classification schemes, bibliography, datings and approved descriptions are still to do; M07-D onward are not started. *2026-11-14:* M07-A/B/C are published (`8d33e2d4`). Block **M07-D** (bibliographic references and citations), approved by the owner on 2026-11-14 (Bridge run 20261114-001), is implemented and verified in isolation and ready for independent review. It is not reviewed, deployed or committed, and the live stack was only read. M07-E, M07-F and the full M07 acceptance remain. *Later on 2026-11-14:* M07-D was independently reviewed without blocking findings (not an acceptance). Block **M07-E** (historical dates and work dating hypotheses with ordered citations; only V and VA claims served), approved by the owner on 2026-11-14 (Bridge run 20261114-002), is implemented on top of M07-D and verified in isolation, ready for independent review; not reviewed, deployed or committed. Its curated record is empty, because the research gives John's composition only at level RS. *Later on 2026-11-14:* M07-E was independently reviewed without blocking findings (not an acceptance). Block **M07-F** (editorial texts of traditions with review evidence; only reviewed texts served), approved by the owner on 2026-11-14 as an implementation, not as a wording (Bridge run 20261114-003), is implemented on top of M07-D/E and verified in isolation, ready for independent review; not reviewed, deployed or committed. **No description is approved:** six drafts await the owner's review. *Later on 2026-11-14:* M07-F was independently reviewed without blocking findings; the **final integrated verification** (run 20261114-004) corrected one M07-F defect in the candidate `verify-m07g-20261114` and found acceptance 1 and 2 passed, 4 passed technically and 3 with one gap (the Synodal publication date cannot be stored). *2026-11-15 (run 20261115-001, not reviewed or deployed):* the publication date is stored (RS, never displayed) and the editorial UI shows a reviewed text, a labelled draft or an error state; acceptance 1, 2 and 3 pass and 4 passes technically, in the candidate `verify-m07h-20261115`. **Ready for the owner's review; M07 is not accepted.** *Later on 2026-11-15 (run 20261115-002):* after the preview of that candidate the owner wrote «Окей, я всё подтверждаю и утверждаю, что дальше?»: **M07 accepted, the six r1 descriptions approved as written (D-104).** They are recorded as reviewed in the curated file and carried by the new candidate `verify-m07i-20261115`, which was verified in isolation and is not deployed | [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md), [M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md), [ROADMAP M07](ROADMAP.md#m07--database-foundation--p1), [M07_PROGRESS](M07_PROGRESS.md), [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md), [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md), [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md), [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md), [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md), [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md) |
| M08 Text import pipeline and initial corpus | **Complete: accepted by the owner on 2026-11-22 ([D-113](DECISIONS.md#d-113)) and released the same day ([D-114](DECISIONS.md#d-114)).** Within the reviewed 5-work, 12-version scope and documented limitations. The local stack runs build 3, `religiontexts-api:m08-20261122` (`sha256:2b0f4abf…0fc2`), on the restored release package: 14 migrations, 12 versions, 4 witnesses. The M07 database is kept as `religiontexts_m07_20261122` for rollback. The M08 work is committed and pushed to `origin/main` (§2). *Until the release (run 20261122-002):* accepted, with release/deployment and commit/push pending; *2026-11-22, run 20261122-001:* both operational follow-ups resolved in isolation; the release rehearsed on stand-ins, not executed. | [M08 acceptance](M08_ACCEPTANCE_REPORT.md), [M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002), [D-113](DECISIONS.md#d-113), [D-114](DECISIONS.md#d-114) |
| M09 Initial multilingual library UI | Started, not complete. A basic Library and chapter/verse Reader on the real text in en/uk/ru | [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) |
| M10–M17 | Not started | [ROADMAP §2](ROADMAP.md#2-status-overview) |

**Current work (2026-11-22):** task 001 of Bridge run 20261122-002: the M08 release, commit and push under the owner's instruction [D-114](DECISIONS.md#d-114). No M09 work; no change to the corpus or usage permissions.
- **Released on live (8080)** from frozen command blocks, compared with the rehearsed ones before execution. The API was down for **20.2 s** (13:17:08.879–13:17:29.085Z).
- **Checks on live:**
  - `restore.sh` 8/8, `verify-restore.sh` 32/32, smoke 66/66;
  - 12/12 versions equal to the package and to the accepted preview;
  - the API equal to the preview 18630 apart from identifiers and times;
  - witnesses as accepted; UI 49/49;
  - the backup after the release, `backup.sh` 18/18 and `verify-backup.sh` 33/33.
- **Kept for rollback:**
  - the database `religiontexts_m07_20261122` (= G-LIVE);
  - the store `data/source-files`;
  - the tag `religiontexts-api:rollback-m07def-20261122`;
  - the dump `backups/m08-20261122-1/pre/` (gitignored).
- **Unchanged:** PostgreSQL (the same container, never restarted), the other stacks and their health, the previews, the test databases, the package and the earlier evidence.
- **Repository:** `scripts/backup/tree-check.js` added (the order-independent package check, 17/17 fixtures); the documents updated; committed and pushed (§2).
- **Details:** `data/verification/20261122-002/task001-report.md` (gitignored).

*Earlier current work (2026-11-22):* task 001 of Bridge run 20261122-001: preparing the accepted M08 ([D-113](DECISIONS.md#d-113)) for release. No M09 work, live change, commit or push.
- **Follow-up 1 resolved (release package check):** the run-001 verifier compared sorted lists, and the order depended on the locale. A set-based check (exact paths, no extra or missing file, each SHA-256) passes 17/17 fixtures and the real package 21/21 under both locales; the corrected verifier passes 32/32. The package is unchanged.
- **Follow-up 2 resolved (auxiliary restore API 18631):** Docker Desktop stopped its engine as the host went to sleep, and its containers were not shut down cleanly. On the next start only the `unless-stopped` containers came back; this one has policy `no` and was left at exit 255. Why Docker Desktop stops the engine at sleep was not established. The same container, identity checked, was started: `verify-restore.sh` 32/32. Proposed, not applied: give it `unless-stopped`.
- **Rehearsal (isolated, not live):** steps 0–11, R-SWITCH and R-DB of the [runbook](M08_ROLLOUT_RUNBOOK.md) on prefixed stand-ins. Window 24 s; smoke 66/66; 12/12 versions equal to the package; UI 49/49; after R-SWITCH every API read equals the pre-switch capture.
- **Unchanged:** live = G-LIVE; the preview 18630 (260 API reads, smoke 66/66); `f_up`, `f_fresh`, `f_rst`, `f_neg`; the package; the protected stacks.
- **Details:** `data/verification/20261122-001/task001-report.md` and `release-ready-ru.md` (gitignored).

*Earlier current work (2026-11-21):* task 001 of Bridge run 20261121-001, under the owner's instruction «Хорошо, отправим его на доработку, а после этого я хочу зайти в приложение, проклацать и посмотреть, что у нас на данный момент есть. А также перед утверждением напиши мне краткую выдержку функционала, который был реализован в целом»: the rework of the run-004 candidate after Codex REVIEW-001.
- **Candidate:** build 3, `religiontexts-api:verify-m08h3-20261121` (`sha256:2b0f4abf…0fc2`). It differs from build 2 only in the witness read contracts.
- **Finding 1 fixed:** `scripts/backup/selftest.sh` quotes the shell assignments it generates. The self-test passes 28/28 on a path with spaces and shell characters, where it had stopped before.
- **Finding 2 fixed:** the witness API serves the identity basis as `{asOf: "Registration", text}`, and the current state comes only from the holdings and date records. No schema or data change.
- **Preview for the owner:** http://127.0.0.1:18630 (build 3 on the upgraded live copy `f_up`):
  - a click-through in en/uk/ru, 49/49;
  - 252 of 260 API responses identical to build 2;
  - the 12 digests unchanged.

  Owner documents: `data/verification/20261121-001/owner-walkthrough-ru.md` and `functionality-summary-ru.md`.
- **Runbook revised:** the rollout restores the verified release package with 9 pinned source packages and downloads nothing ([M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md)).
- **Not done:** acceptance, live deployment, commit and push. Live, the previews 18552–18620, 18631 and `auxilium` were only read.
- **Details:** [M08_ACCEPTANCE_REPORT §7](M08_ACCEPTANCE_REPORT.md#7-rework-after-codex-review-001-bridge-run-20261121-001).

*Earlier current work (2026-11-21):* task 001 of Bridge run 20261120-004, under the owner's instruction «Хорошо, давай ему задание по завершению M08.» ([D-112](DECISIONS.md#d-112)): the M08 final acceptance candidate.
- **Candidate:** `religiontexts-api:verify-m08h2-20261120` (`sha256:1d137a7a…c69b`), verified in the isolated project `rtm08h-final`. It was checked on the upgrade from live M07, on the fresh path, by a real backup and restore, on negatives (rights, markup, witness facts), on a host reboot and a deliberate kill, and on the UI (9/9). Preview: http://127.0.0.1:18630 (upgraded) and http://127.0.0.1:18631 (restored).
- **Added:**
  - manuscript records: 12 holdings and 6 date claims of P66, 01, 03 and 05, all cited, served by `/api/witnesses`;
  - the release scope as one source of truth;
  - the `russyn` PrivateReading restatement under D-106 (no new permission);
  - backup scripts version 1 with PASS / FAIL / STOP.
- **Open, reported:**
  - the backup scripts do not support the M07 schema, so the runbook uses the rehearsed manual procedure;
  - the witnesses' `identityBasis` text is outdated and immutable by design (*resolved in run 20261121-001:* the API now serves it attributed to the registration);
  - the Docker VHD grew 2.05 GiB against a 2 GiB budget;
  - `engwebp` was republished on 19 Nov (Strong's markup only).
- **Erratum:** run 003 said that all 12 versions are absent from live. `synodal-john` has been on live since M04.
- **Not done:** live deployment, commit and push. The rollout runbook [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md) was prepared and not executed. Live, the previews and `auxilium` were only read.
- **Details:** [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md), [M08_DESIGN_VERIFICATION §11](M08_DESIGN_VERIFICATION.md#11-final-acceptance-candidate-run-20261120-004-task-001), [M08_PROGRESS §3.3](M08_PROGRESS.md#33-final-acceptance-candidate-run-20261120-004); evidence in `data/verification/20261120-004/` (gitignored), with the Russian owner packet `acceptance-owner-ru.md`.

*Earlier current work (2026-11-20):* task 001 of Bridge run 20261120-003: the M08 release scope, the research data gaps, a backup and a real restore of the candidate, and an errata to run 002's storage report. Documentation, evidence and verification only: no new dataset, no import, no code change and no image build (the image `sha256:240855409cfc…` was reused).
- **Release scope proposed, not approved:** 12 versions of 5 works, counted as 8 editions and translations plus 4 witness transcriptions:
  - the four Synodal Gospels;
  - John in `engwebp` and `ukr1871` (the package id is not an edition date, and none is recorded);
  - the Dhammapada in VRI's Pali and Müller's English (PG #2017);
  - the P66, 01, 03 and 05 transcriptions of all available John.

  Rights stay local storage and private reading only. The differences from INITIAL_CORPUS and the ROADMAP are an explicit proposal to the owner, not an approved exception. They are: no SBLGNT, RP2018, Thomas, P75 or MN 10 ↔ MA 98; no parallels; no physical locators or manuscript records.
- **Backup and restore: PASS, in isolation, run once.**
  - **Backed up:** a consistent `pg_dump` of the candidate `rtm08f-john/j_up` with its 9 content-addressed source files and non-secret configuration, 12 766 396 B, no secrets.
  - **Restored** with a new credential into a new empty project `rtm08g-restore` (http://127.0.0.1:18620).
  - **Checks:** fingerprint identical; 12 of 12 profiles validate against the restored store; 253 of 253 API responses equal the source's; 20 504 of 20 504 witness checks; smoke 66/66.
  - **Negative checks:** a missing and an altered file are refused.
  - Not scheduled; not on live.
- **Research gaps:** each has a concrete proposal, and none is counted as implemented.
  - The authorized data holds no source-attested Gospel parallels or Dhammapada correspondences.
  - Manuscript holdings, shelfmarks and dates are known from cited sources, but the model has no place for them.
  - Physical locators are unavailable under the current permissions.
- **Storage errata:** run 002 compared a database-only delta (7 675 904 B) with Codex's forecast, which included the source files. With the four files (4 018 075 B) the comparable figure is 11 693 979 B ≈ 11.7 MB, near the lower end of 12–18 MB and not 35–57 % below it. The total of "≈ 4.1–4.2 GB per server" is withdrawn, and hosting sizing is deferred by the owner.
- **M08 stays open.** Live (8080), the previews (18552, 18580, 18590, 18600, 18610) and `auxilium` were only read. Nothing was deleted, deployed or committed.
- **Details:**
  - [M08_PROGRESS §3.2](M08_PROGRESS.md#32-release-scope-research-gaps-backup-and-restore-run-20261120-003);
  - [M08_DESIGN_VERIFICATION §10](M08_DESIGN_VERIFICATION.md#10-release-scope-research-gaps-backup-and-restore-and-storage-errata-run-20261120-003-task-001), with the acceptance matrix in §10.4;
  - decisions Р20–Р25 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md);
  - evidence in `data/verification/20261120-003/` (gitignored).

*Earlier current work (2026-11-20):* task 001 of Bridge run 20261120-002, under the owner's extension [D-109](DECISIONS.md#d-109) of D-108: the same four CNTR witness transcriptions (P66, 01, 03, 05) over all of John, local storage and private reading only, with a measured storage and hosting budget. *Errata of 2026-11-20 (run 20261120-003):* the budget's hosting total is withdrawn and its comparison with the forecast is corrected (above).
- **Verified in isolation on one final image (`sha256:240855409cfc…`); awaiting Codex's review and the owner's decision.** Not deployed: live and the previews on 18552, 18580, 18590 and 18600 were only read and are unchanged. Not committed. M08 stays open.
- **Result:** all four imported over John 1:1–21:25 (879 loci each), held and then published; the pilot revisions superseded and kept. An independent reference and the stored passage agree on 20 504 of 20 504 checks.
- **Fixed on the way:** W3, a verse the original scribe wrote in as a correction (CNTR `x{} {…}`, 3 lines), was refused by the import guard. Adapter, rule and schema are unchanged.
- **Storage:** +7.68 MB of database for the four full witnesses; the whole database is 26.9 MB. Scenarios, WAL, retention and cleanup candidates are in the run's `storage-report-ru.md`. Nothing was deleted. *Errata (run 20261120-003, `storage-correction-ru.md`):* this +7.68 MB excludes the four source files; database plus files is 11.7 MB. The report's hosting total is withdrawn.
- **Preview:** http://127.0.0.1:18610 (`rtm08f-john`).
- **Details:** [M08_PROGRESS §3.1](M08_PROGRESS.md#31-extension-to-all-of-john-run-20261120-002), [M08_DESIGN_VERIFICATION §9](M08_DESIGN_VERIFICATION.md#9-witness-transcriptions-the-four-cntr-witnesses-over-all-of-john-run-20261120-002-task-001); decisions Р17–Р19 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md).

*Earlier current work (2026-11-20):* task 001 of Bridge run 20261120-001, under the owner's authorization [D-108](DECISIONS.md#d-108): local storage and private reading of four CNTR witness transcriptions (P66, 01, 03, 05) for a pilot of John 7:52–8:12.
- **Implemented and verified in isolation on one final image; awaiting the owner's review.** Not deployed: live and the previews on 18552, 18580 and 18590 were only read, and are unchanged. Not committed. M08 is not complete, and the final witness selection is the owner's.
- **Built:**
  - adapter `cntr-mes` 1 on the CNTR grammar `MES.g4`; every sign is kept as markup, and an unsupported one refuses the import;
  - transcriptions as text versions with a witness;
  - attestations per witness and locus by rule `cntr-mes-verse` v1;
  - two coverage records (the file, and what was imported);
  - locator method `MesReference` v1 and migration `20261120115554_WitnessTranscriptions`;
  - the witness passage at `/api/works/{work}/witnesses` and the CLI `witnesses`, kept apart from the reader, counts and alignment;
  - details in [M08_PROGRESS §3](M08_PROGRESS.md#3-third-increment-witness-transcriptions-the-cntr-pilot-run-20261120-001) and [M08_DESIGN_VERIFICATION §8](M08_DESIGN_VERIFICATION.md#8-witness-transcriptions-the-cntr-pilot-run-20261120-001-task-001).
- **Result:** P66, 01 and 03 code John 7:53–8:11 as absent where the corresponding text survives; 05 has text at all 14 loci. The independent reference and the stored passage agree on 354 of 354 checks.
- **Fixed on the way:**
  - a break-only word that the parser refused although the grammar allows it;
  - `catalogue locators` refusing a database where the pilot is not imported.
- **Storage:** the four fragments add 0.41 MB to the database. Estimates for whole John and for 10, 50 and 100 witnesses are in the run's `storage-report-ru.md`.
- **Preview:** http://127.0.0.1:18600 (`rtm08e-pilot`).
- **Next:** the owner's review; then Р13–Р16 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md).

*Earlier current work (2026-11-17):* task 002 of Bridge run 20261116-002, under the owner's authorization [D-107](DECISIONS.md#d-107): local storage and private reading of two Buddhist sources, the VRI Pali Dhammapada and Project Gutenberg eBook #2017 (Müller's English Dhammapada); and the research panel's alignment states.
- **Implemented and verified in isolation on one final image; awaiting the owner's review.** Not deployed (live and the previews on 18552 and 18580 were only read; live unchanged, smoke 66/66), not committed. M08 is not complete.
- **Built:**
  - the work `dhammapada` (Buddhism) with a Pali edition (26 vaggas, 423 verses) and an English translation (26 chapters, 414 passages);
  - adapters `vri-cst` 1 and `gutenberg-text` 1;
  - division titles and closing lines (digest `rt-content-v4`);
  - locator method `VerseNumber` v1 and migration `20261117110437_DivisionTextVerseLocators`;
  - the alignment's count of merged verses;
  - the research panel naming the passages at the same reference, with "no data" told apart from "not shown";
  - details in [M08_PROGRESS §2.4](M08_PROGRESS.md#24-task-002-the-buddhist-corpus-and-the-research-panel-2026-11-17) and [M08_DESIGN_VERIFICATION §7](M08_DESIGN_VERIFICATION.md#7-the-buddhist-corpus-and-the-research-panel-run-20261116-002-task-002).
- **Fixed on the way:**
  - stored markup attributes reordered by `jsonb` (latent since M07);
  - a contents line without a colon;
  - a race for a new work that failed permanently (SQLSTATE 23505 is now retryable);
  - two panel statements that were false.
- **Preview:** http://127.0.0.1:18590 (`rtm08d-preview`).
- **Next:** the owner's review. Then the decisions still open in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md): review and deployment (Р9), the `engwebp` package (Р10), dates (Р12).

*Earlier current work (2026-11-17):* M08's second increment (Bridge run 20261116-002, under the owner's authorization [D-106](DECISIONS.md#d-106): local storage and private reading of the named Christian batch, and the choice of a small Buddhist corpus).
- **Implemented and verified in isolation on one final image; awaiting the owner's review.** Not deployed (live and the preview on 18552 were only read; live unchanged, smoke 66/66), not committed. M08 is not complete.
- **Built:** the batch of 4 works and 6 versions (Luke, Mark, Matthew from `russyn`; John from `engwebp` and `ukr1871`); adapter `ebible-usfx` 3 (spans, footnotes and cross references kept as markup); character counts (`rt-chars` v1, stored with each publication); reference-based alignment (`rt-align-ref` v1, computed, with revision pinning); their API and CLI ([M08_PROGRESS §2](M08_PROGRESS.md#2-second-increment-the-first-real-batch-counts-and-alignment-run-20261116-002), [M08_DESIGN_VERIFICATION §6](M08_DESIGN_VERIFICATION.md#6-second-increment-the-first-real-batch-counts-and-alignment-run-20261116-002)).
- **Blocked:** the Buddhist corpus. No original-language source outside SuttaCentral has clear terms, and the Project Gutenberg translation needs its license accepted.
- **Preview:** http://127.0.0.1:18580 (`rtm08c-preview`).
- **Next (then):** the owner's decisions Р8–Р12 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md): the Buddhist source, review and deployment, the `engwebp` package, alignment and notes in the reader, dates.

*Earlier current work (2026-11-16):* the rework of M08's first increment after the independent review REVIEW-001 (Bridge run 20261116-001, task 002). The owner sent the increment back («Отправляй на доработку»); that is not an acceptance of M08 and not a deployment authorization.
- **Reworked and tested in isolation; awaiting independent review.** Not deployed (live and the preview were only read), not committed. M08 is not complete.
- **Changes:** segment locators are recorded in the publication's transaction (a publish decision no longer leaves the locator endpoint at 404); adapter version 2 keeps paragraph starts inside chapters as segment markup (migration `20261116151720_SegmentMarkup`), for Mark and Matthew; `engwebp` and `ukr1871` have curated source records, rights evaluations and pending profiles, with no authorization; the lost commit response and the hosted worker as the Compose `api` service were exercised ([M08_DESIGN_VERIFICATION §5](M08_DESIGN_VERIFICATION.md#5-rework-after-the-independent-review-task-002), [M08_PROGRESS §1.5](M08_PROGRESS.md#15-rework-after-the-independent-review-task-002-2026-11-16)).
- **Next:** the independent review of the rework; then the owner's decisions in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md).

*Earlier current work (2026-11-16):* M08's first increment (Bridge run 20261116-001, task 001, under the owner-approved goal of that run: choose a first corpus batch, prepare its imports, make imports idempotent and recoverable; no new dataset authorization).
- **Implemented and tested in isolation; awaiting review.** Not deployed (live and the preview were only read, and were identical before and after), not committed.
- **Built:** the first-batch manifest ([M08_FIRST_BATCH](M08_FIRST_BATCH.md)); import jobs with leases, fencing, retries, cancellation, time limits, checkpointed writing and recovery; held revisions published or rejected only by an owner decision; changed source packages recorded as new dataset versions; migration `20261116113613_ImportJobs` ([M08_DESIGN_VERIFICATION §2](M08_DESIGN_VERIFICATION.md#2-design)).
- **Checked in isolated Compose projects:** an upgrade of a live copy (every M07 row kept; John re-import `Unchanged` with the same revision; smoke 70/70), an empty database (content identical to live), the real changed `russyn` package (same John digest; held, rejected, published, superseded), and 14 fault scenarios, all recovered ([§3](M08_DESIGN_VERIFICATION.md#3-verification)).
- **Next:** the owner's decisions in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md): review and deployment of the increment, the changed package, further books and datasets.

*Earlier current work (2026-11-15):* the M07 release (Bridge run 20261115-003, under the owner's authorization [D-105](DECISIONS.md#d-105): «Всё, отлично. Завершаем 07, выпускай, делай commit push и после этого переходим к M08.»).
- **Deployed to the local stack** from [M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md) ([§8](M07DEF_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-15-bridge-run-20261115-003)):
  - a new backup (`767c8419…`), restored and rehearsed in isolation first;
  - the four migrations and the curated records: 5 references, 1 RS publication date claim and the six approved descriptions as reviewed;
  - only `api` recreated. Readiness was unavailable for at most 2.54 s. PostgreSQL was not restarted or recreated.
- **Checked on live:**
  - smoke 66/66, bibliography 30/30, dates 46/46, descriptions 61/61;
  - browser journeys 241/241 and introductions 280/280;
  - the 879 verses and locators and the source store unchanged;
  - the publication date in no response.
- **Committed and pushed** to `origin/main`. The commit hash is in the run's release report and in [M08_HANDOFF](M08_HANDOFF.md). The owner's preview on port 18552 still runs, unchanged.
- **Next:** M08, to be discussed first in separate sessions ([M08_HANDOFF](M08_HANDOFF.md)). No M08 work has started.

*Earlier current work (2026-11-15):* recording the owner's acceptance of M07 and approval of the six descriptions, and preparing the release candidate (Bridge run 20261115-002); superseded by the release (run 20261115-003).
- **M07 is accepted by the owner** ([D-104](DECISIONS.md#d-104)). The owner's statement after the preview of the final candidate at `http://localhost:18552`, 2026-11-15: «Окей, я всё подтверждаю и утверждаю, что дальше?».
- **The six r1 descriptions** (Christianity and Buddhism, en/uk/ru; the planned collection scope, D-059) are approved as written. The curated file lists them as reviewed: reviewer "Serhii (project owner)", 2026-11-15, approval reference D-104. Their wording is byte-identical to the drafts. The optional r2 suggestions are not approved. This is the owner's own review, not a native-speaker review.
- **Release candidate:** `religiontexts-api:verify-m07i-20261115` (`sha256:e2443647…`): H's code plus the approved curated file. Verified in isolation ([M07_ACCEPTANCE_REPORT §4.1](M07_ACCEPTANCE_REPORT.md#41-approved-descriptions-candidate-i-run-20261115-002)):
  - the upgrade of a live copy records the six texts as reviewed;
  - they are served and shown as reviewed on the home and tradition pages in en/uk/ru, and a failed request shows an error with *Retry*;
  - a recorded draft becomes reviewed with only the review columns changed;
  - bibliography, dates and the RS publication date behave as before, and the 879 verses and locators are unchanged.
- **Rollout runbook** updated for candidate I and not executed ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)).
- **Still pending, each needing its own authorization:** the rollout to the local stack, deployment, commit and push (*done in run 20261115-003, D-105*). The live stack still runs the M07-B/C image and was only read; the owner's preview on port 18552 was only read.

*Earlier current work (2026-11-15):* M07's remaining implementation and verification work and the owner's final approval packet (Bridge run 20261115-001); superseded by the owner's acceptance (run 20261115-002).
- Ready for the owner's review ([M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md)). Acceptance 1, 2 and 3 pass; 4 passes technically. No M07 technical gap is known to remain. The owner-approved descriptions of M07's scope are pending: the six drafts are unapproved, and the owner's Russian packet lists them with the exact decisions asked for (in the run's gitignored evidence folder).
- **Publication date stored:** the M03 sample date of the Synodal translation (1876, RS) is now a `PublicationDateClaim` with source-metadata evidence (the eBible catalogue's `swordName` `russyn1876eb`). Being RS, it is stored and never displayed: there is no read route.
- **Editorial UI completed:** the home cards and the tradition page show a reviewed text, a labelled draft only when the API says none is reviewed, or an error with *Retry* when the request fails (never the draft in place of an unknown answer). This closes run 004's §5.2.
- The rollout candidate is now `religiontexts-api:verify-m07h-20261115` (`sha256:dfab91a5…`); the combined runbook is updated for it and not executed ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)).
- **M07 is not accepted or complete**; D/E/F and the publication dates are not reviewed, deployed or committed. The live stack still runs the M07-B/C image and was only read.

*Earlier current work (2026-11-14):* M07's final integrated verification and the owner's acceptance packet (Bridge run 20261114-004; not a feature phase); superseded by run 20261115-001.
- Ready for the owner's review ([M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md)). Acceptance 1 and 2 pass; 4 passes technically; 3 had one gap: the M03 sample date of the Synodal translation (1876, RS) could not be stored, because no table held publication dates (closed in run 20261115-001). The owner-approved descriptions of M07's scope are pending: the six drafts are unapproved.
- One M07-F defect was corrected: the documented higher-revision rule is now enforced. The candidate for the D/E/F rollout is `religiontexts-api:verify-m07g-20261114` (`sha256:6e9b97c6…`); a combined rollout runbook is prepared and not executed ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)).
- **M07 is not accepted or complete**; D/E/F are not deployed or committed. The live stack still runs the M07-B/C image and was only read.

*Earlier current work (2026-11-14):* block M07-F, editorial texts of traditions (Bridge run 20261114-003); independently reviewed on 2026-11-14 without blocking findings, not accepted or deployed; corrected in run 20261114-004.
- Implemented on top of the uncommitted M07-D/E tree and verified in isolated projects, ready for independent review ([M07_PROGRESS §10](M07_PROGRESS.md#10-block-m07-f-implemented-and-verified-in-isolation-2026-11-14), [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md)).
- **No description is approved.** The curated record holds the six M05 introductions as drafts; the API serves only reviewed texts, so the pages still show the labelled drafts. The owner's review of the wording is prepared in [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md). Reviewed texts were exercised with synthetic records in an isolated database only.
- Not reviewed, deployed or committed; this run authorizes none of that. The live stack still runs the M07-B/C image and was only read.
- M07's final integrated verification and the owner's M07 acceptance remain; the scope facts for them are in [M07F_DESIGN_VERIFICATION §6](M07F_DESIGN_VERIFICATION.md#6-limits-and-what-remains).

*Earlier current work (2026-11-14):* block M07-E, historical dates and work dating hypotheses (Bridge run 20261114-002); independently reviewed on 2026-11-14 without blocking findings, not accepted or deployed.
- Implemented on top of the uncommitted, independently reviewed M07-D tree and verified in isolated projects, ready for independent review ([M07_PROGRESS §9](M07_PROGRESS.md#9-block-m07-e-implemented-and-verified-in-isolation-2026-11-14), [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md)).
- No production dating is recorded: the research gives John's composition only at level RS, without a citable reference, so the work is shown as undated. V, VA and RS were exercised with synthetic records in an isolated database only.
- Not reviewed, deployed or committed; this run authorizes none of that. The live stack still runs the M07-B/C image and was only read.
- M07-F, the other dating subjects and the full M07 acceptance remain. *Correction (run 20261114-003):* DOMAIN_MODEL §5.8 lists only the dating of works for M07 (witnesses are M08), so "the other dating subjects" overstated what remains ([M07F_DESIGN_VERIFICATION §6](M07F_DESIGN_VERIFICATION.md#6-limits-and-what-remains)).

*Earlier current work (2026-11-14):* block M07-D, bibliographic references and citations (Bridge run 20261114-001); independently reviewed on 2026-11-14 without blocking findings, not accepted or deployed.
- Implemented and verified in isolated projects, ready for independent review ([M07_PROGRESS §8](M07_PROGRESS.md#8-block-m07-d-implemented-and-verified-in-isolation-2026-11-14), [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md)).
- Not reviewed, deployed or committed; this run authorizes none of that. The live stack still runs the M07-B/C image and was only read.
- M07-E, M07-F and the full M07 acceptance remain.

*Earlier current work (2026-11-13):* the closeout of blocks M07-B and M07-C.
- They are deployed to the local stack.
- Next come the coordinator's independent review of the rollout, then publication. See the last dated update below.
- M07-D onward are not started.

*Earlier current work:* M07, block M07-A. The owner approved this first expanded M07 block on 2026-11-09 (Bridge run 20261109-004): traditions and works from the database through the API to the existing UI, with isolated verification and an independent review before any live deployment. Its implementation and isolated verification are recorded in [M07_PROGRESS](M07_PROGRESS.md); the review, any deployment, and any commit are later steps for the owner to authorize. The owner accepted M06 on 2026-11-09 (dated acceptance note in [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md)). The M06 and cleanup closeout is finished; Bridge runs 20261107-001, 20261108-002 and 20261109-002 are closed.

*Update of 2026-11-10 (run 20261109-004, task 003):*
- The independent re-review closed finding R1, and the owner accepted M07-A. That accepts the reviewed block only, not all of M07.
- [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) is a runbook for the owner's review. It has not been executed.
- Running it needs the owner's authorization; the acceptance is not that authorization. *Corrected in task 004 (2026-11-10):* the plan proposes one combined authorization for the local rollout (the isolated rollback rehearsal, the backup and its restore check, the deployment, the checks, and API-only rollback or containment if a gate fails). It excludes any database restore; commit and push can be authorized separately. The live changes need a run whose goal includes deployment.
- Task 004 corrected the plan's shell failure handling, backup immutability, failure states and hash pins. It tested the plan's blocks against mocks only; nothing was executed ([M07_PROGRESS](M07_PROGRESS.md#deployment-plan-corrected-task-004-2026-11-10)).
- *Later on 2026-11-10 (run 20261110-001):* the owner authorized the local rollout without commit or push.
  - It stopped at the read-only pre-flight because of a plan defect: with `MSYS_NO_PATHCONV=1`, the readiness helper passes `/dev/null` to the native `curl.exe`, which fails.
  - Nothing live changed. **M07-A is still not deployed**, and the live application still runs M06.
  - A one-argument fix awaits the owner's review ([M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-stopped-at-the-pre-flight-2026-11-10)).
- *2026-11-12 (run 20261110-001, task 002):* after the owner's «Продолжай», the fix was applied as an erratum to the plan, and the plan ran.
  - **M07-A is deployed to the local stack.** The live database has the migration `CatalogueTraditions`, 2 traditions with 6 names and 1 association. The original data is unchanged, and PostgreSQL was not restarted.
  - Not committed or pushed. That needs its own authorization (plan §7).
  - Record: [M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12).
- *2026-11-13 (run 20261112-001, task 001):*
  - **Correction:** M07-A was committed and pushed as `d5625650` after the owner's publication authorization of 2026-11-12 (§2). The "not committed or pushed" lines above keep the wording of their dates.
  - **The current work is blocks M07-B and M07-C,** approved by the owner on 2026-11-12. They are implemented and verified in isolated projects and ready for independent review, but not deployed or committed. The live stack was only read and is unchanged ([M07_PROGRESS §6](M07_PROGRESS.md#6-blocks-m07-b-and-m07-c-implemented-and-verified-in-isolation-2026-11-13), [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md)).
- *2026-11-13 (run 20261113-001, task 001):* run 20261112-001 was closed as superseded after its worker session restarted; its result was not accepted. The owner-authorized continuation resumed from the actual state and compared the live stack again (unchanged). Blocks M07-B and M07-C are in the same state: implemented and verified in isolation, not reviewed, deployed or committed ([M07_PROGRESS §6](M07_PROGRESS.md#6-blocks-m07-b-and-m07-c-implemented-and-verified-in-isolation-2026-11-13)).
- *2026-11-13 (run 20261113-002, task 001):* this is now the current state.
  - The independent review REVIEW-001 found no mandatory correction and recommended acceptance. **The owner accepted M07-B and M07-C** and approved the five closeout steps: Bridge activation (done by the coordinator), a verified backup with an isolated restore, the rollout, the checks, and publication after an independent rollout review.
  - **M07-B and M07-C are deployed to the local stack.** The live database has the migrations `CatalogueCollections` and `CatalogueReferenceSchemes`, the curated New Testament collection, the `nt-verse` scheme and 879 locators. The original data, the M07-A rows and the identifiers are unchanged, and PostgreSQL was not restarted.
  - **Not committed or pushed.** That is reserved for the coordinator (Codex) after its independent review of the rollout.
  - Record: [M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002).

**Earlier runs that the closeout builds on:**
- Run 20261107-001 delivered M06 in tasks 001–010, with the [acceptance review package](M06_ACCEPTANCE_REPORT.md). Its final independent review is recorded in that report's §13.
- The localization cleanup of run 20261109-001 was independently reviewed and accepted within its own scope.

Apart from block M07-A, no work on M07–M12 is authorized. *2026-11-12:* the owner also approved blocks M07-B and M07-C (run 20261112-001, continued in run 20261113-001 on 2026-11-13); nothing else in M07–M12. *2026-11-13 (run 20261113-002):* the owner accepted M07-B and M07-C and authorized their local rollout and, after an independent rollout review, their publication. M07-D onward are not started and not authorized. *2026-11-14 (run 20261114-001):* the owner approved block M07-D for implementation and isolated verification, ready for independent review; its deployment, commit and push are not authorized. M07-E onward are not authorized. *Later on 2026-11-14 (run 20261114-002):* the owner approved block M07-E for implementation and isolated verification on top of M07-D; its deployment, commit and push are not authorized. M07-F onward are not authorized.

## 2. Repository and application, as last recorded

- **Committed baseline.** `92a7080` on `main` ("feat: complete real-text reader and M05 prototype; reorganize documentation", 2026-11-07) holds the M05 work and the documentation reorganization.
  - The local remote-tracking ref records its push to `origin/main` on 2026-11-07. On 2026-11-09, `git fetch origin main` showed GitHub's `main` still at `92a7080`.
  - Commit and push happen only when a task asks for it. That rule is in the Git section of the root [CLAUDE.md](../CLAUDE.md#git-d-048) and is [OQ-33](OPEN_QUESTIONS.md#oq-33--version-control-and-repository-hygiene)'s recommendation. D-048 itself records the official repository.
- **Closeout changes committed and pushed as 59bd98b on 2026-11-09:**
  - the 16 changed `backend/` paths of run 20261107-001, tasks 002–006, listed in [M06_ACCEPTANCE_REPORT §2](M06_ACCEPTANCE_REPORT.md#2-tested-source-state-and-images);
  - the documentation of tasks 009 and 010;
  - the localization cleanup of run 20261109-001: five `.resx` files and the F3 notes;
  - the documentation of the closeout, run 20261109-002.

  **Commit and push completed:** 59bd98ba2665b0bb012224ec24f27b13ce8edf1e on main. An independent remote read confirmed origin/main equals HEAD, with a clean working tree at closeout. The later owner-acceptance documentation update is separate from that commit.
- **M07-A committed and pushed as `d5625650bc2902364ff5b6d526a09e671564238b` on `main`** ("feat: catalogue traditions and work associations from the database (M07-A)", 2026-11-12), after the owner's publication authorization of 2026-11-12 ([closeout update](#m07-a-closeout-update-2026-11-12)). *Recorded 2026-11-13:* the local `origin/main` ref equals it (read without a fetch). The M07-B and M07-C changes are uncommitted changes in the working tree. That is still so after their local deployment (run 20261113-002): commit and push are reserved for the coordinator after its rollout review.
- **M07 committed and pushed on 2026-11-15** (run 20261115-003, [D-105](DECISIONS.md#d-105)): the M07-D/E/F code and migrations, the curated files with the approved descriptions, and the documents, on top of `8d33e2d4`. The commit hash is recorded in the run's release report and in [M08_HANDOFF](M08_HANDOFF.md), not here, because a commit cannot contain its own hash.
- **M08 committed and pushed on 2026-11-22** (run 20261122-002, [D-114](DECISIONS.md#d-114)): the M08 code, migrations, curated files, backup scripts, `scripts/backup/tree-check.js` and the documents, on top of `7bc6e2b`. Pushed normally to `origin/main`, without force. The commit hash and the remote check are recorded in `data/verification/20261122-002/task001-report.md` (gitignored), not here, because a commit cannot contain its own hash. Before the commit, the working tree's source files were compared with the files built into build 3: only documentation and verification scripts differ ([M08_ROLLOUT_RUNBOOK §7](M08_ROLLOUT_RUNBOOK.md#7-commit-push-and-portability)).
- **The live application** runs `religiontexts-api:local` at `http://127.0.0.1:8080`.
  - **Since 2026-11-22T13:17:29Z** it is the M08 release, build 3: `religiontexts-api:m08-20261122` (`sha256:2b0f4abfbd6830ff7e23ad4d0e00b2182494049ebe4bf38911cee47cc1200fc2`), the image reviewed as `verify-m08h3-20261121`, promoted by ID, not rebuilt. Run 20261122-002 deployed it from [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md) (§8):
    - It restored the accepted release package (MANIFEST `f9520075…`) into a new database `religiontexts`: 14 migrations, its whole fingerprint equal to the package's. The source files are in `data/source-files-m08-20261122`, mounted read-only through `SOURCE_FILES_DIR` in `backend/.env`.
    - It recreated only `api`. The `postgres` container kept its ID and start time.
    - The M07 database was renamed to `religiontexts_m07_20261122` and is unchanged (= G-LIVE). `data/source-files` was not touched. The dump before the release is in `backups/m08-20261122-1/pre/`, and the backup after it in `backups/m08-20261122-1/post/` (gitignored).
    - **Rollback to M07** is R-SWITCH of the runbook, rehearsed on stand-ins: rename the databases back, remove the `SOURCE_FILES_DIR` line, tag `religiontexts-api:rollback-m07def-20261122` as `local` and recreate only `api`.
  - **From 2026-11-15T18:08:22Z to 2026-11-22T13:17:08Z** it was the M07 release image described below.
  - **Since 2026-11-15T18:08:22Z** it is the M07 release image `religiontexts-api:m07def-20261115` (`sha256:e24436477964d94124f0c984483162eaa3ab4496e3d44f941a948bc20a9b098b`), the image reviewed as `verify-m07i-20261115`, promoted by ID, not rebuilt. Run 20261115-003 deployed it from [M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md):
    - It applied only the four M07-D/E/F and publication date migrations, then recorded 5 bibliographic references, 1 RS publication date claim (stored, never served) and the six approved descriptions as reviewed (D-104).
    - It recreated only `api` (container `62b966cf…`). The `postgres` container kept its ID `fc71d37474ce…`, its start time of 2026-11-15T11:31:58Z and 0 restarts. `religiontexts_pgdata` keeps its identity; its schema and rows changed only by the additive migrations and records. The source store was not touched.
    - A pre-change dump (SHA-256 `767c8419…`), restored and rehearsed in isolation, is in `backups/m07def-deployment/attempt-20261115t180041z` (gitignored).
    - The worker's checks afterwards: readiness 200; smoke 66/66 with all 879 verses identical to the source; bibliography 30/30, dates 46/46, descriptions 61/61; browser journeys 241/241, introductions 280/280; original fingerprints unchanged; no API log record at Warning, Error or Critical level. Readiness was unavailable for at most 2.54 s.
    - **Rollback to M07-B/C** (API only; the new tables and rows stay, and B/C ignores them, as rehearsed): the runbook's `api-rollback` block, which tags `religiontexts-api:rollback-m07bc-20261115` as `local` and recreates only `api`.
  - **From 2026-11-13T17:38Z to 2026-11-15T18:08Z** it was the M07-B/C image described below.
  - **Since 2026-11-13T17:38Z** it is the M07-B/C image `religiontexts-api:m07bc-20261113` (`sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4`). It is the image reviewed as `verify-m07c-20261113`, promoted by ID, not rebuilt. Run 20261113-002, task 001 deployed it from [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md):
    - It applied only the migrations `CatalogueCollections` and `CatalogueReferenceSchemes`, then recorded the curated collection, the scheme and 879 segment locators (digest `0057dce8…`).
    - It recreated only `api` (container `f5c75aee3c58…`). The `postgres` container kept its ID `fc71d37474ce…`, its start time of 2026-11-13T09:13:58Z (the Docker engine restart of that morning) and 0 restarts. `religiontexts_pgdata` and the source store were not touched.
    - A pre-change dump (SHA-256 `484d8976…`), restored and compared in isolation, is in the attempt folder `backups/m07bc-deployment/attempt-20261113t173341z` (gitignored).
  - **The worker's checks afterwards:**
    - readiness 200;
    - the original tables' fingerprints, the identifiers and the M07-A rows unchanged;
    - smoke without `-Import` 66/66, with all 879 verses identical to the source and every locator matching the source;
    - the browser in en, uk and ru, at desktop and narrow sizes, 241/241;
    - no API log record at Warning, Error or Critical level.

    The readiness interruption during the switch was at most about 2.1 s ([M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002)).
  - **Rollback to M07-A** (API only; the B/C tables and rows stay, and M07-A ignores them, as the isolated rehearsal showed): the runbook's *api-rollback* block. It tags `religiontexts-api:rollback-m07a-20261113` as `local` and recreates only `api` ([M07BC_DEPLOYMENT_RUNBOOK §6](M07BC_DEPLOYMENT_RUNBOOK.md#6-failure-states-and-recovery)).
  - **From 2026-11-12 to 2026-11-13** it was the M07-A image `religiontexts-api:m07a-20261110` (`sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`). It is the image reviewed as `verify-m07a-r1-20261110`, promoted by ID, not rebuilt. Run 20261110-001, task 002 deployed it:
    - It applied only the migration `CatalogueTraditions` and recorded the curated traditions and association.
    - It recreated only `api`. The `postgres` container kept its ID and its start time of 2026-11-12T19:55:01Z (after a Docker restart outside the run), and `religiontexts_pgdata` and the source store were not touched.
    - A pre-change dump with an isolated restore check is in the attempt folder `backups/m07a-deployment/attempt-20261112t200103z` (gitignored).
  - **The worker's checks after that M07-A deployment:** readiness 200; the original tables' fingerprints unchanged; smoke without `-Import` 42/42, with all 879 verses identical to the source; the browser in en, uk and ru, 70/70; no API log record at Error or Critical level. The readiness interruption during the switch was at most about 2.1 s ([M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12)).
  - **Rollback to M06**, the step before M07-A (API only; the catalogue tables and rows stay, and M06 ignores them): the plan's *api-rollback* block, which tags `religiontexts-api:rollback-m06-20261109` as `local` and recreates only `api` ([M07A_DEPLOYMENT_PLAN §6](M07A_DEPLOYMENT_PLAN.md#6-failure-states-and-recovery)).
  - **From 2026-11-09 to 2026-11-12** it was the image `religiontexts-api:m06-20261109` (`sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`), built from the M06 changes and the localization cleanup. Run 20261109-002 deployed it by recreating only `api`. PostgreSQL, its volume and the source store were not touched.
  - **The worker's checks after that M06 deployment:** readiness 200; smoke 29/29, with all 879 verses of John identical to the source; the database unchanged; the browser in en, uk and ru; JSON logs with request correlation ([M06_ACCEPTANCE_REPORT §10.4](M06_ACCEPTANCE_REPORT.md#104-deployment-status)).
  - **The previous image** (M05's image of 2026-11-05) is kept as `religiontexts-api:rollback-m05-20261105`. The rollback steps are in the same section.
  - Starting and stopping: [backend/README](../backend/README.md#commands).
- **The M06 verification images** are separate from the live image. The last of them is `religiontexts-api:verify-t006-20261108-final`. They were built from `92a7080` plus the M06 changes, and they ran only in disposable Compose projects ([M06_ACCEPTANCE_REPORT §10.4](M06_ACCEPTANCE_REPORT.md#104-deployment-status)).
- **The M07-B and M07-C verification images** `religiontexts-api:verify-m07b-20261112` (`sha256:51da92d6…`) and `religiontexts-api:verify-m07c-20261113` (`sha256:43f8ce6e…`) are separate from the live image. They ran only in the isolated projects `rtm07b-*` and `rtm07c-*`, now stopped ([M07BC_DESIGN_VERIFICATION §5](M07BC_DESIGN_VERIFICATION.md#5-verification-2026-11-12-to-2026-11-13)). *2026-11-13 (run 20261113-002):* `verify-m07c-20261113` is now also the live image, tagged `local` and `m07bc-20261113`. The rollout's disposable projects `rtm07bc-dc-20261113t173341z` and `rtm07bc-rh-20261113t173341z` are stopped and kept.
- **The M07-D verification image** `religiontexts-api:verify-m07d-20261114` (`sha256:9cac3b60…`) is separate from the live image. It ran only in the isolated projects `rtm07d-*`, now stopped and kept ([M07D_DESIGN_VERIFICATION §5](M07D_DESIGN_VERIFICATION.md#5-verification-2026-11-14)).
- **The M07-E verification image** `religiontexts-api:verify-m07e-20261114` (`sha256:8888ad9a…`) is separate from the live image. It ran only in the isolated projects `rtm07e-*`, now stopped and kept ([M07E_DESIGN_VERIFICATION §5](M07E_DESIGN_VERIFICATION.md#5-verification-2026-11-14)).

## 3. M05 limits that stay in force

| Limit | Kind | Record |
|---|---|---|
| **Screen readers.** Screen-reader validation was excluded from M05 on 2026-11-01. It is not tested and not passed | Owner scope instruction | [ACCEPTANCE_REPORT §5, D3](M05_ACCEPTANCE_REPORT.md#5-scope-questions-as-accepted-by-the-review-of-task-052) |
| **Platform.** All evidence is from Chrome on Windows 11, at desktop and emulated phone widths. No real device or other browser; no cross-browser guarantee | Stated limit (M05 D5); the owner may ask for more | [ACCEPTANCE_REPORT §5, D5](M05_ACCEPTANCE_REPORT.md#5-scope-questions-as-accepted-by-the-review-of-task-052) |
| **Future scripts.** Devanagari with UX-04's Devanagari fallback, and numerals inside RTL text, are unverified. [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text) is not complete | Phase 1 obligations (D-012, D-069), outside M05's four-script sample (M05 D2) | [ACCEPTANCE_REPORT §5, D2](M05_ACCEPTANCE_REPORT.md#5-scope-questions-as-accepted-by-the-review-of-task-052) |
| **Sample coverage.** Each script specimen covers only its own sample. For example, the Hebrew sample has no cantillation, and the Greek sample records no corrector's hand, so no siglum is demonstrated | Limitations of the samples, not new obligations | [Hebrew manifest](demo-samples/hebrew/MANIFEST.md), [ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria) |
| **Demonstration data.** Populated Witnesses, Parallels, fragmentary markings and a one-entry timeline exist only as isolated, labelled demonstrations. The real catalogue holds no witness, parallel, dating or alignment data | Later work (M07/M09) | [ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria) |
| **Advisory accessibility notes.** V3b (axe `region` on MudBlazor's popovers, a best-practice rule) and the unnamed popup listbox of the selects | Accepted by the review as advisory, not on screen-reader validation | [ACCEPTANCE_REPORT §4](M05_ACCEPTANCE_REPORT.md#4-items-assessed-against-their-own-criteria) |
| **The dataset title's language (B1).** Marked as of unknown language (`lang=""`), not tagged per part. Per-part tags need language-tagged metadata ([L10N-12](REQUIREMENTS.md#l10n-12--bcp-47-language-tags)) | Accepted correction (task 053) | [ACCEPTANCE_REPORT §4](M05_ACCEPTANCE_REPORT.md#4-items-assessed-against-their-own-criteria) |
| **Evidence.** The broad browser matrices, contrast measurements, final build and smoke are Claude's evidence, reviewed with targeted independent checks and not rerun in full. The journeys ran on the build of 2026-10-31 and the 90 output screenshots on that of 2026-11-01 | Worker evidence, review-checked | [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md), [HANDOFF](M05_HANDOFF.md#limitations) |

## 4. Open follow-ups

Each follow-up has one home, linked here. None is an M05 blocker.

| Follow-up | State | Home |
|---|---|---|
| **Editorial introductions** of the tradition pages | Drafts, visibly unapproved. The owner's approval of their sources and text is pending (D-051). *2026-11-14 (M07-F, not deployed):* recorded as six drafts in the curated editorial record, with a review packet for the owner ([M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md)). *Run 20261114-004:* once a wording is approved as is, the home page and the tradition page's request-failure fallback must stop labelling it "not yet reviewed". *Run 20261115-001 (not deployed):* done; a reviewed text replaces the draft on both pages, and a failed request shows an error instead of the draft ([M07_ACCEPTANCE_REPORT §5.2](M07_ACCEPTANCE_REPORT.md#52-home-page-and-request-failure-resolved)). The six texts and the decisions asked for are in the owner's Russian packet of run 20261115-001. *2026-11-15 (run 20261115-002):* **approved as written by the owner ([D-104](DECISIONS.md#d-104))** and recorded as reviewed in candidate `verify-m07i-20261115`. Open: only their rollout to the local stack, which needs its own authorization; the live pages still show the labelled drafts until then. *2026-11-15 (run 20261115-003):* **deployed** (D-105); the live home and tradition pages show the six texts as reviewed. Closed | [D-051](DECISIONS.md#d-051), [D-104](DECISIONS.md#d-104) in DECISIONS; basis and sources in [M05_PROGRESS §3](M05_PROGRESS.md#3-editorial-introductions-basis-and-sources-lib-19) |
| **uk/ru terminology** | Every term provisional. M05 terminology T3–T10 open. Review due before M09 sign-off (OQ-39, D-075) | [TERMINOLOGY](TERMINOLOGY.md), [OQ-39](OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology) |
| **Tradition mapping** | Replaced in the source by M07-A (2026-11-09): the traditions and the work associations come from the database through the catalogue API, and the frontend's mapping file is deleted. Not yet reviewed, deployed or committed; the running application still has the mapping. *2026-11-10:* reviewed and accepted by the owner; still not deployed or committed, so the running application still has the mapping. *2026-11-12:* deployed to the local stack (run 20261110-001, task 002). The running application now reads the traditions and the association from the catalogue API and no longer has the mapping. Not committed. *Corrected 2026-11-13:* committed and pushed in `d5625650` (§2) | [M07_PROGRESS](M07_PROGRESS.md); as built: [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a), [frontend/README](../frontend/README.md#structure) |
| **Vulnerable package (found 2026-11-09)** | `dotnet list package --vulnerable` reports `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13, a top-level package of the Api, as High ([GHSA-g27p-qf6j-c96c](https://github.com/advisories/GHSA-g27p-qf6j-c96c)). M07-A changed no package; the running image has the same version. A servicing update is the owner's decision. *2026-11-10:*<ul><li>The independent review describes the advisory as a Blazor debugger scenario, with 10.0.14 named as fixed. It is not an established failure of the reader.</li><li>The update stays a separate package change. It is not part of M07-A or of its deployment plan.</li></ul>*2026-11-12:* the deployed M07-A image has the same version, so the exposure is unchanged. | [M07_PROGRESS §4](M07_PROGRESS.md#4-limits-and-open-points), [backend/README, Package checks](../backend/README.md#package-checks-sec-10-inf-03-inf-04) |
| **MudBlazor 9.11 workarounds** | To recheck on a MudBlazor upgrade | [frontend/README, Known gaps](../frontend/README.md#known-gaps) |
| **F3**, four unused resource keys | **Removed from the source** on 2026-11-09 (Bridge run 20261109-001, task 001), together with the eight never-selected uk/ru `.Other` plural forms. The solution build succeeded. Deployed to the local stack with the M06 image on 2026-11-09. Committed and pushed with the closeout in 59bd98b (§2) | [frontend/README, Known gaps](../frontend/README.md#known-gaps); the original finding: [ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria) |
| **Delegated defaults** for OQ-21–OQ-24 | Answered for M05 by delegated defaults, not owner approvals (M05 D4). In force within that scope until the owner confirms or changes them | [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), which points to their records; the questions: [OQ-21](OPEN_QUESTIONS.md#oq-21--original-language-script-handling-in-the-ui), [OQ-22](OPEN_QUESTIONS.md#oq-22--fonts-and-font-licensing), [OQ-23](OPEN_QUESTIONS.md#oq-23--tradition-symbols-and-presentation-order), [OQ-24](OPEN_QUESTIONS.md#oq-24--ui-prototype-scope-and-demonstration-data) |
| **Future-script coverage** | Devanagari and its fallback, and RTL numerals, when such content arrives (§3) | [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text), [UX-04](REQUIREMENTS.md#ux-04--typography) |
| **M06 review and follow-ups** | Done:<ul><li>the final independent review (2026-11-08), which recommends acceptance;</li><li>the local deployment (2026-11-09);</li><li>the owner's acceptance (2026-11-09);</li><li>commit and push, 59bd98b.</li></ul>Open:<ul><li>the owner questions OQ-49, OQ-50 and OQ-54;</li><li>cleaning up the verification resources;</li><li>the optional follow-ups, including the isolation and JSON parsing of `scripts/smoke.ps1`.</li></ul> | [M06_ACCEPTANCE_REPORT §10](M06_ACCEPTANCE_REPORT.md#10-open-items) |
| **Choices without a D-ID** | Evidenced, but not in the register: OQ-01, OQ-02, OQ-03, OQ-48, OQ-52, OQ-53 and OQ-54, and the M04A order change. Recording any of them as a decision is the owner's step | [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list |

## 5. Known discrepancies between documents

Recorded here, not resolved by this page. Item 1 is for the owner to confirm.

- **1. M03 sign-off.** The roadmap overview marks M03 complete, because the owner approved the simplified foundation in the M04A brief. M03's acceptance criterion 4 still reads "owner approval: pending", DOMAIN_MODEL's header still says "design for owner review", and the M03 recommendations are still unapproved in [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved). The roadmap's reconciliation note (2026-10-25) leaves it to the owner to confirm whether that approval also signs them off, and its navigation note of 2026-11-06 points here ([ROADMAP M03](ROADMAP.md#m03--domain-and-data-model-design--p1)).

Of the other items recorded here during the documentation reorganization, 2–4 and 6–10 were resolved in the documents concerned, each by an edit or a dated navigation note there. None of them changed a decision, a requirement or a milestone's status. Item 5 is superseded historical wording, described next.

**Superseded historical wording, not a discrepancy.** Historical records keep the wording of their date ([documentation map §3](README.md#3-lifecycle-and-authority)). So M05_ACCEPTANCE_REPORT, M05_HANDOFF and M05_PROGRESS still call task 053's correction of B1 "pending final independent review", and the timeline manifest still says "awaiting review" and "narrow-screen verification pending". Each of these files carries the 2026-11-05 banner or dated navigation notes of 2026-11-07 that point to the later record, and [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) supersedes that wording. The limits that stay in force are in §3.

## M07-A closeout update (2026-11-12)

The independent rollout review passed: smoke 42/42, browser 70/70 in three languages, all 879 verses identical to the source, and all original table fingerprints unchanged. Bridge run 20261110-001 is closed after reconciling a report-delivery failure; the deployed application was not changed. The owner has now explicitly approved commit and push of the reviewed M07-A changes and preserved M06 acceptance record to `origin/main`. This supersedes the earlier pending-authorization wording above; it does not accept all of M07 or authorize the next implementation block. See [M07_PROGRESS](M07_PROGRESS.md#independent-rollout-review-and-publication-authorization-2026-11-12). *2026-11-13:* the commit and push are done: `d5625650` on `main` (§2).

*2026-11-14 independent closeout check:* live M07-B/C passed smoke 66/66; all original data and expected added metadata match the rollout snapshots. Commit/push are already authorized. See [M07_PROGRESS](M07_PROGRESS.md#independent-rollout-verification-2026-11-14).

## Planning update after run 20261120-003: D-111 (2026-11-20)

The owner approved a dedicated Text relationships block spanning M11–M12. Source-attested parallels are moved out of M08 acceptance into that block and remain **not implemented**. Earlier dated gap/acceptance tables and pending alternatives concerning parallels are superseded only on this scheduling point. M09 reviews placement/navigation and honest unavailable states, not the full relationship UI. Concept, scenarios, provisional types, evaluation and UI mockup require owner review before the block is implemented. This does not accept M08, approve its entire proposed corpus, waive manuscript metadata/physical locator decisions, authorize sources/AI use, or trigger deployment. See ROADMAP and DECISIONS D-110/D-111.