# Project status — ReligionTexts

**Updated:** 2026-11-12 (created on 2026-11-06 in the documentation reorganization, Bridge run 20261106-002) · Related: [Roadmap](ROADMAP.md) · [Decision register](DECISIONS.md) · [Open questions](OPEN_QUESTIONS.md) · [Documentation map](README.md)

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
| M07 Database foundation | Started, not complete. Block **M07-A** (traditions, their names and work–tradition associations, from the database through the API to the UI) was implemented and verified in isolation on 2026-11-09 (Bridge run 20261109-004). On 2026-11-10 the independent review found one defect (R1: the shared tradition list could stay in its loading state). It was corrected and verified in task 002, and the re-review closed it. **The owner accepted block M07-A on 2026-11-10.** That accepts the reviewed implementation block only, not all of M07. **Deployed to the local stack on 2026-11-12** (run 20261110-001, task 002) under the owner's authorization of the local rollout, from [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) with its Windows erratum, and checked there by the worker (§2). Not committed or pushed. Collections, classification schemes, bibliography, datings and approved descriptions are still to do | [ROADMAP M07](ROADMAP.md#m07--database-foundation--p1), [M07_PROGRESS](M07_PROGRESS.md) |
| M08 Text import pipeline and initial corpus | Started, not complete. One owner-authorized dataset (eBible `russyn`, D-103), one adapter and one imported book (John); the initial corpus is not imported | [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) |
| M09 Initial multilingual library UI | Started, not complete. A basic Library and chapter/verse Reader on the real text in en/uk/ru | [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) |
| M10–M17 | Not started | [ROADMAP §2](ROADMAP.md#2-status-overview) |

**Current work:** M07, block M07-A. The owner approved this first expanded M07 block on 2026-11-09 (Bridge run 20261109-004): traditions and works from the database through the API to the existing UI, with isolated verification and an independent review before any live deployment. Its implementation and isolated verification are recorded in [M07_PROGRESS](M07_PROGRESS.md); the review, any deployment, and any commit are later steps for the owner to authorize. The owner accepted M06 on 2026-11-09 (dated acceptance note in [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md)). The M06 and cleanup closeout is finished; Bridge runs 20261107-001, 20261108-002 and 20261109-002 are closed.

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

**Earlier runs that the closeout builds on:**
- Run 20261107-001 delivered M06 in tasks 001–010, with the [acceptance review package](M06_ACCEPTANCE_REPORT.md). Its final independent review is recorded in that report's §13.
- The localization cleanup of run 20261109-001 was independently reviewed and accepted within its own scope.

Apart from block M07-A, no work on M07–M12 is authorized.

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
- **The live application** runs `religiontexts-api:local` at `http://127.0.0.1:8080`.
  - **Since 2026-11-12** it is the M07-A image `religiontexts-api:m07a-20261110` (`sha256:dcfb0963e84cfead28feaaa2753cd6755c9d55c9705b8d424ca8a5189af81bf7`). It is the image reviewed as `verify-m07a-r1-20261110`, promoted by ID, not rebuilt. Run 20261110-001, task 002 deployed it:
    - It applied only the migration `CatalogueTraditions` and recorded the curated traditions and association.
    - It recreated only `api`. The `postgres` container kept its ID and its start time of 2026-11-12T19:55:01Z (after a Docker restart outside the run), and `religiontexts_pgdata` and the source store were not touched.
    - A pre-change dump with an isolated restore check is in the attempt folder `backups/m07a-deployment/attempt-20261112t200103z` (gitignored).
  - **The worker's checks afterwards:** readiness 200; the original tables' fingerprints unchanged; smoke without `-Import` 42/42, with all 879 verses identical to the source; the browser in en, uk and ru, 70/70; no API log record at Error or Critical level. The readiness interruption during the switch was at most about 2.1 s ([M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12)).
  - **Rollback to M06** (API only; the catalogue tables and rows stay, and M06 ignores them): the plan's *api-rollback* block, which tags `religiontexts-api:rollback-m06-20261109` as `local` and recreates only `api` ([M07A_DEPLOYMENT_PLAN §6](M07A_DEPLOYMENT_PLAN.md#6-failure-states-and-recovery)).
  - **From 2026-11-09 to 2026-11-12** it was the image `religiontexts-api:m06-20261109` (`sha256:d73fccf6dca713d29bd0f5c331639f7cf51c0a286729fd983acbed4eb261e174`), built from the M06 changes and the localization cleanup. Run 20261109-002 deployed it by recreating only `api`. PostgreSQL, its volume and the source store were not touched.
  - **The worker's checks after that M06 deployment:** readiness 200; smoke 29/29, with all 879 verses of John identical to the source; the database unchanged; the browser in en, uk and ru; JSON logs with request correlation ([M06_ACCEPTANCE_REPORT §10.4](M06_ACCEPTANCE_REPORT.md#104-deployment-status)).
  - **The previous image** (M05's image of 2026-11-05) is kept as `religiontexts-api:rollback-m05-20261105`. The rollback steps are in the same section.
  - Starting and stopping: [backend/README](../backend/README.md#commands).
- **The M06 verification images** are separate from the live image. The last of them is `religiontexts-api:verify-t006-20261108-final`. They were built from `92a7080` plus the M06 changes, and they ran only in disposable Compose projects ([M06_ACCEPTANCE_REPORT §10.4](M06_ACCEPTANCE_REPORT.md#104-deployment-status)).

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
| **Editorial introductions** of the tradition pages | Drafts, visibly unapproved. The owner's approval of their sources and text is pending (D-051) | [D-051](DECISIONS.md#d-051) in DECISIONS; basis and sources in [M05_PROGRESS §3](M05_PROGRESS.md#3-editorial-introductions-basis-and-sources-lib-19) |
| **uk/ru terminology** | Every term provisional. M05 terminology T3–T10 open. Review due before M09 sign-off (OQ-39, D-075) | [TERMINOLOGY](TERMINOLOGY.md), [OQ-39](OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology) |
| **Tradition mapping** | Replaced in the source by M07-A (2026-11-09): the traditions and the work associations come from the database through the catalogue API, and the frontend's mapping file is deleted. Not yet reviewed, deployed or committed; the running application still has the mapping. *2026-11-10:* reviewed and accepted by the owner; still not deployed or committed, so the running application still has the mapping. *2026-11-12:* deployed to the local stack (run 20261110-001, task 002). The running application now reads the traditions and the association from the catalogue API and no longer has the mapping. Not committed | [M07_PROGRESS](M07_PROGRESS.md); as built: [backend/README](../backend/README.md#catalogue-traditions-and-work-associations-m07-a), [frontend/README](../frontend/README.md#structure) |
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

The independent rollout review passed: smoke 42/42, browser 70/70 in three languages, all 879 verses identical to the source, and all original table fingerprints unchanged. Bridge run 20261110-001 is closed after reconciling a report-delivery failure; the deployed application was not changed. The owner has now explicitly approved commit and push of the reviewed M07-A changes and preserved M06 acceptance record to `origin/main`. This supersedes the earlier pending-authorization wording above; it does not accept all of M07 or authorize the next implementation block. See [M07_PROGRESS](M07_PROGRESS.md#independent-rollout-review-and-publication-authorization-2026-11-12).
