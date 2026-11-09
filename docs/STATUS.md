# Project status — ReligionTexts

**Updated:** 2026-11-09 (created on 2026-11-06 in the documentation reorganization, Bridge run 20261106-002) · Related: [Roadmap](ROADMAP.md) · [Decision register](DECISIONS.md) · [Open questions](OPEN_QUESTIONS.md) · [Documentation map](README.md)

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
| M06 Project bootstrap | **Technical completion recommended by the final independent review of 2026-11-08; the owner's acceptance is not recorded.**<ul><li>The bootstrap scope came with the first vertical slice.</li><li>Configuration validation (INF-09) and structured logging with request and command correlation (INF-11) were added in Bridge run 20261107-001 (2026-11-07 to 2026-11-08).</li><li>The review found no mandatory technical blocker and recommended accepting the implementation as a local prototype, with limits.</li><li>Deployed to the local stack on 2026-11-09 and checked there by the worker (§2).</li></ul> | [ROADMAP M06](ROADMAP.md#m06--project-bootstrap--p1), [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md) (the review: §13) |
| M07 Database foundation | Started, not complete. Only the slice's tables exist | [ROADMAP M07](ROADMAP.md#m07--database-foundation--p1) |
| M08 Text import pipeline and initial corpus | Started, not complete. One owner-authorized dataset (eBible `russyn`, D-103), one adapter and one imported book (John); the initial corpus is not imported | [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) |
| M09 Initial multilingual library UI | Started, not complete. A basic Library and chapter/verse Reader on the real text in en/uk/ru | [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) |
| M10–M17 | Not started | [ROADMAP §2](ROADMAP.md#2-status-overview) |

**Current authorized work: the M06 and cleanup closeout** in Bridge run 20261109-002 (2026-11-09). Its owner-approved goal, "ReligionTexts agreed M06 and cleanup closeout", covers:
- bounded corrections of current documents;
- M06's technical closeout;
- the local API deployment and its verification;
- one commit and push of the reviewed M06 and cleanup work, after the closeout's independent review.

**Earlier runs that the closeout builds on:**
- Run 20261107-001 delivered M06 in tasks 001–010, with the [acceptance review package](M06_ACCEPTANCE_REPORT.md). Its final independent review is recorded in that report's §13.
- The localization cleanup of run 20261109-001 was independently reviewed and accepted within its own scope.

No work on M07–M12 is authorized.

## 2. Repository and application, as last recorded

- **Committed baseline.** `92a7080` on `main` ("feat: complete real-text reader and M05 prototype; reorganize documentation", 2026-11-07) holds the M05 work and the documentation reorganization.
  - The local remote-tracking ref records its push to `origin/main` on 2026-11-07. On 2026-11-09, `git fetch origin main` showed GitHub's `main` still at `92a7080`.
  - Commit and push happen only when a task asks for it. That rule is in the Git section of the root [CLAUDE.md](../CLAUDE.md#git-d-048) and is [OQ-33](OPEN_QUESTIONS.md#oq-33--version-control-and-repository-hygiene)'s recommendation. D-048 itself records the official repository.
- **Uncommitted work, as of 2026-11-09:**
  - the 16 changed `backend/` paths of run 20261107-001, tasks 002–006, listed in [M06_ACCEPTANCE_REPORT §2](M06_ACCEPTANCE_REPORT.md#2-tested-source-state-and-images);
  - the documentation of tasks 009 and 010;
  - the localization cleanup of run 20261109-001: five `.resx` files and the F3 notes;
  - the documentation of the closeout, run 20261109-002.

  **Their commit and push are authorized** by the owner's closeout request (run 20261109-002). They are to be made once, after the closeout's independent review, and the result is recorded in that run.
- **The live application** runs `religiontexts-api:local` at `http://127.0.0.1:8080`.
  - **Since 2026-11-09** it is the image `religiontexts-api:m06-20261109` (`sha256:d73fccf6…`), built from the M06 changes and the localization cleanup. Run 20261109-002 deployed it by recreating only `api`. PostgreSQL, its volume and the source store were not touched.
  - **The worker's checks afterwards:** readiness 200; smoke 29/29, with all 879 verses of John identical to the source; the database unchanged; the browser in en, uk and ru; JSON logs with request correlation ([M06_ACCEPTANCE_REPORT §10.4](M06_ACCEPTANCE_REPORT.md#104-deployment-status)).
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
| **Tradition mapping** | The frontend's temporary explicit mapping of API work keys to traditions, to be replaced by tradition data from the API (M07) | [ROADMAP M07](ROADMAP.md#m07--database-foundation--p1); as built: [frontend/README](../frontend/README.md#structure) |
| **MudBlazor 9.11 workarounds** | To recheck on a MudBlazor upgrade | [frontend/README, Known gaps](../frontend/README.md#known-gaps) |
| **F3**, four unused resource keys | **Removed from the source** on 2026-11-09 (Bridge run 20261109-001, task 001), together with the eight never-selected uk/ru `.Other` plural forms. The solution build succeeded. Deployed to the local stack with the M06 image on 2026-11-09. Its commit is authorized with the closeout (§2) | [frontend/README, Known gaps](../frontend/README.md#known-gaps); the original finding: [ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria) |
| **Delegated defaults** for OQ-21–OQ-24 | Answered for M05 by delegated defaults, not owner approvals (M05 D4). In force within that scope until the owner confirms or changes them | [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), which points to their records; the questions: [OQ-21](OPEN_QUESTIONS.md#oq-21--original-language-script-handling-in-the-ui), [OQ-22](OPEN_QUESTIONS.md#oq-22--fonts-and-font-licensing), [OQ-23](OPEN_QUESTIONS.md#oq-23--tradition-symbols-and-presentation-order), [OQ-24](OPEN_QUESTIONS.md#oq-24--ui-prototype-scope-and-demonstration-data) |
| **Future-script coverage** | Devanagari and its fallback, and RTL numerals, when such content arrives (§3) | [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text), [UX-04](REQUIREMENTS.md#ux-04--typography) |
| **M06 review and follow-ups** | Done:<ul><li>the final independent review (2026-11-08), which recommends acceptance;</li><li>the local deployment (2026-11-09).</li></ul>Open:<ul><li>the owner's acceptance, which is not recorded;</li><li>the owner questions OQ-49, OQ-50 and OQ-54;</li><li>the commit and push, authorized to follow the closeout's review (§2);</li><li>cleaning up the verification resources;</li><li>the optional follow-ups, including the isolation and JSON parsing of `scripts/smoke.ps1`.</li></ul> | [M06_ACCEPTANCE_REPORT §10](M06_ACCEPTANCE_REPORT.md#10-open-items) |
| **Choices without a D-ID** | Evidenced, but not in the register: OQ-01, OQ-02, OQ-03, OQ-48, OQ-52, OQ-53 and OQ-54, and the M04A order change. Recording any of them as a decision is the owner's step | [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list |

## 5. Known discrepancies between documents

Recorded here, not resolved by this page. Item 1 is for the owner to confirm.

- **1. M03 sign-off.** The roadmap overview marks M03 complete, because the owner approved the simplified foundation in the M04A brief. M03's acceptance criterion 4 still reads "owner approval: pending", DOMAIN_MODEL's header still says "design for owner review", and the M03 recommendations are still unapproved in [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved). The roadmap's reconciliation note (2026-10-25) leaves it to the owner to confirm whether that approval also signs them off, and its navigation note of 2026-11-06 points here ([ROADMAP M03](ROADMAP.md#m03--domain-and-data-model-design--p1)).

Of the other items recorded here during the documentation reorganization, 2–4 and 6–10 were resolved in the documents concerned, each by an edit or a dated navigation note there. None of them changed a decision, a requirement or a milestone's status. Item 5 is superseded historical wording, described next.

**Superseded historical wording, not a discrepancy.** Historical records keep the wording of their date ([documentation map §3](README.md#3-lifecycle-and-authority)). So M05_ACCEPTANCE_REPORT, M05_HANDOFF and M05_PROGRESS still call task 053's correction of B1 "pending final independent review", and the timeline manifest still says "awaiting review" and "narrow-screen verification pending". Each of these files carries the 2026-11-05 banner or dated navigation notes of 2026-11-07 that point to the later record, and [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) supersedes that wording. The limits that stay in force are in §3.
