# Project status — ReligionTexts

**Updated:** 2026-11-07 (created on 2026-11-06 in the documentation reorganization, Bridge run 20261106-002) · Related: [Roadmap](ROADMAP.md) · [Decision register](DECISIONS.md) · [Open questions](OPEN_QUESTIONS.md) · [Documentation map](README.md)

This page is the short current overview: where each milestone stands, what is still open, and where documents disagree. It holds no task history and makes no decision or approval. Every line links to the record it rests on. If this page and that record differ, the record wins, and this page is corrected.

- **Not established here:** the current state of the running application, the database or the containers. The records below give that state as of their own dates; it was not re-checked for this page.
- **The documentation reorganization** (Bridge run 20261106-002, 2026-11-06 to 2026-11-07) was independently reviewed and accepted as complete within the approved documentation-only scope on 2026-11-07. It changed Markdown documentation only, with no code, configuration, data or runtime change, and like the M05 work it is uncommitted. The [documentation map](README.md) says where each kind of information is kept, and the decision register's process entry is in its [change log](DECISIONS.md#3-change-log).

## 1. Milestones

The plan, scope and acceptance criteria of each milestone are in the [roadmap](ROADMAP.md#2-status-overview). **MVP and Phase 1 completion are separate (D-070).** M01–M12 deliver the MVP; Phase 1 completion has its own criteria ([OQ-38](OPEN_QUESTIONS.md#oq-38--phase-1-completion-criteria)).

| Milestone | Status | Basis |
|---|---|---|
| M01 Product documentation | Complete | [ROADMAP M01](ROADMAP.md#m01--product-documentation--foundation--complete) |
| M02 Source repository and licensing research | Complete (research, 2026-10-23). The permission questions OQ-40–OQ-44 are open and block ingestion of the affected datasets only | [ROADMAP M02](ROADMAP.md#m02--source-repository-and-licensing-research--p1), [OQ-40](OPEN_QUESTIONS.md#oq-40--pali-text-society-edition-on-gretil) |
| M03 Domain and data model design | Marked complete (2026-10-23) in the roadmap overview. Whether the owner's approval also signed off its recommendations is unconfirmed: see discrepancy 1 | [ROADMAP M03](ROADMAP.md#m03--domain-and-data-model-design--p1) |
| M04 Technical architecture | In progress. The M04A blueprint is the owner-approved implementation baseline. Blueprint steps 1–8 are implemented (2026-10-23 to 2026-10-26) on a real text by owner decision OD-RT (D-102, D-103). The remaining M04 topics are open | [ROADMAP M04](ROADMAP.md#m04--technical-architecture--p1), [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) |
| M05 UI prototype | **Accepted as complete within the approved prototype scope** by the final independent review of 2026-11-05. No known mandatory M05 blocker remains. This is not Phase 1 completion; the limits in §3 stay in force | [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) |
| M06 Project bootstrap | Not complete. Its bootstrap scope is delivered through the first vertical slice. Configuration validation beyond required settings, and structured logging, are not done. The owner has not accepted M06 | [ROADMAP M06](ROADMAP.md#m06--project-bootstrap--p1) |
| M07 Database foundation | Started, not complete. Only the slice's tables exist | [ROADMAP M07](ROADMAP.md#m07--database-foundation--p1) |
| M08 Text import pipeline and initial corpus | Started, not complete. One owner-authorized dataset (eBible `russyn`, D-103), one adapter and one imported book (John); the initial corpus is not imported | [ROADMAP M08](ROADMAP.md#m08--text-import-pipeline-and-initial-corpus--p1) |
| M09 Initial multilingual library UI | Started, not complete. A basic Library and chapter/verse Reader on the real text in en/uk/ru | [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) |
| M10–M17 | Not started | [ROADMAP §2](ROADMAP.md#2-status-overview) |

**Next work: not scoped yet.** Completing M05 authorizes no further implementation; the next milestone is to be scoped separately ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)).

## 2. Repository and application, as last recorded

- **Uncommitted work.** All M05 work is uncommitted in the working tree, with no push or deploy ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)). Commits are made only when the owner asks (D-048).
- **The application, on 2026-11-05.** The final review recorded the app at `http://127.0.0.1:8080/read/synodal-john/1` and the worker's final smoke test at 29/29, with all 879 verses of John identical to the source. Not re-checked for this page. Starting and stopping: [backend/README](../backend/README.md#commands).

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
| **F3**, four unused resource keys | Left as hygiene | [frontend/README, Known gaps](../frontend/README.md#known-gaps); evidence: [ACCEPTANCE_REPORT §6](M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria) |
| **Delegated defaults** for OQ-21–OQ-24 | Answered for M05 by delegated defaults, not owner approvals (M05 D4). In force within that scope until the owner confirms or changes them | [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), which points to their records; the questions: [OQ-21](OPEN_QUESTIONS.md#oq-21--original-language-script-handling-in-the-ui), [OQ-22](OPEN_QUESTIONS.md#oq-22--fonts-and-font-licensing), [OQ-23](OPEN_QUESTIONS.md#oq-23--tradition-symbols-and-presentation-order), [OQ-24](OPEN_QUESTIONS.md#oq-24--ui-prototype-scope-and-demonstration-data) |
| **Future-script coverage** | Devanagari and its fallback, and RTL numerals, when such content arrives (§3) | [L10N-11](REQUIREMENTS.md#l10n-11--unicode-scripts-and-right-to-left-text), [UX-04](REQUIREMENTS.md#ux-04--typography) |
| **Choices without a D-ID** | Evidenced, but not in the register: OQ-01, OQ-02, OQ-03, OQ-48, OQ-52, OQ-53 and OQ-54, and the M04A order change. Recording any of them as a decision is the owner's step | [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record), the one list |

## 5. Known discrepancies between documents

Recorded here, not resolved by this page. Item 1 is for the owner to confirm.

- **1. M03 sign-off.** The roadmap overview marks M03 complete, because the owner approved the simplified foundation in the M04A brief. M03's acceptance criterion 4 still reads "owner approval: pending", DOMAIN_MODEL's header still says "design for owner review", and the M03 recommendations are still unapproved in [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved). The roadmap's reconciliation note (2026-10-25) leaves it to the owner to confirm whether that approval also signs them off, and its navigation note of 2026-11-06 points here ([ROADMAP M03](ROADMAP.md#m03--domain-and-data-model-design--p1)).

Of the other items recorded here during the documentation reorganization, 2–4 and 6–10 were resolved in the documents concerned, each by an edit or a dated navigation note there. None of them changed a decision, a requirement or a milestone's status. Item 5 is superseded historical wording, described next.

**Superseded historical wording, not a discrepancy.** Historical records keep the wording of their date ([documentation map §3](README.md#3-lifecycle-and-authority)). So M05_ACCEPTANCE_REPORT, M05_HANDOFF and M05_PROGRESS still call task 053's correction of B1 "pending final independent review", and the timeline manifest still says "awaiting review" and "narrow-screen verification pending". Each of these files carries the 2026-11-05 banner or dated navigation notes of 2026-11-07 that point to the later record, and [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) supersedes that wording. The limits that stay in force are in §3.
