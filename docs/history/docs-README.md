# Documentation map — ReligionTexts

**Created:** 2026-11-06, in the documentation reorganization (run 20261106-002) · **Updated:** 2026-11-10; 2026-11-13 (§2.12); 2026-11-14 (§2.13, §2.14, §2.15, §2.16); 2026-11-15 (§2.16, run 20261115-002); 2026-11-15 (§2.16, §2.17, run 20261115-003); 2026-11-16 and 2026-11-17 (§2.18, runs 20261116-001 and 20261116-002, the latter's tasks 001 and 002); 2026-11-26 (§1, §2.19, §4: the M09 release runbook, run 20261124-002, task 006) · Related: [Project README](../README.md) · [Status](STATUS.md) · [Decision register](DECISIONS.md)

This page says where each kind of information is kept, what to read before a task, how to tell a document's lifecycle from the authority of what it says, and how local IDs are cited. It accounts for every Markdown file in the repository, 67 in all: the 60 existing files, the 4 added on 2026-11-06, the 1 added on 2026-11-08 (§2.8), the 1 added on 2026-11-09 (§2.9) and the 1 added on 2026-11-10 (§2.10). It makes no decision and changes no status. *2026-11-13:* §2.11 (run 20261112-001) and §2.12 (run 20261113-002) each add one file. *2026-11-14:* §2.13 (run 20261114-001) and §2.14 (run 20261114-002) each add one file, and §2.15 (run 20261114-003) adds two. §2.16 (run 20261114-004) adds two. *2026-11-15:* §2.17 (run 20261115-003) adds one. *2026-11-26:* §2.19 (run 20261124-002, task 006) adds one. The count above keeps its date and was not recounted.

> **Reorganization note (2026-11-07).** The documentation was reorganized on 2026-11-06 and 2026-11-07 (run 20261106-002) so that each kind of information has one home (§1) and the other documents link to it. Historical records gained only dated navigation notes. The implementation was independently reviewed and accepted as complete within the approved documentation-only scope on 2026-11-07. Known disagreements between documents, and superseded historical wording, are listed in [STATUS §5](STATUS.md#5-known-discrepancies-between-documents), and the decision register's process entry is in its [change log](DECISIONS.md#3-change-log).

## 1. Where each kind of information is kept

| To find… | Read | Note |
|---|---|---|
| What the owner decided, and why | [DECISIONS](DECISIONS.md): the index of all D-IDs and the full records of the non-architectural decisions. [ARCHITECTURE_DECISIONS](architecture/ARCHITECTURE_DECISIONS.md): the full records of the architectural decisions up to D-140. New architecture decisions: [adr/](adr/README.md); decisions about a feature: its spec in [specs/](../specs/README.md) (D-143) | IDs never change. Only the owner approves a decision |
| Recommendations (proposals; not owner decisions) | [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved) for the R-IDs. Unregistered [R] proposals stay where they are written | Not binding. A recommendation becomes a decision only when the owner approves it |
| Delegated defaults (not owner decisions) | [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions): one list, pointing to the record of each | In force within its delegated scope until the owner confirms or changes it. Never an owner decision |
| Choices that have no decision record | [DECISIONS §4](DECISIONS.md#4-choices-without-a-decision-record): one list, pointing to the source of each | Each keeps the standing its source gives it. Recording one as a decision is the owner's step |
| What is unresolved | [OPEN_QUESTIONS](OPEN_QUESTIONS.md): open questions OQ, and the tensions found in the brief (§4) | A question closes only on a recorded basis |
| What the product is for | [PRODUCT_VISION](PRODUCT_VISION.md) | |
| What the system must do, and how a result is judged | [REQUIREMENTS](REQUIREMENTS.md) and [USER_JOURNEYS](USER_JOURNEYS.md) | An approved requirement can carry proposed [R] details; the marker applies to the part |
| The plan: milestones, order, scope and criteria | [ROADMAP](ROADMAP.md) | |
| Where things stand now, and what is still open | [STATUS](STATUS.md) | No task history |
| Whether M05 was accepted | [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) | Outcome evidence of 2026-11-05 |
| What a domain concept means | [DOMAIN_GLOSSARY](DOMAIN_GLOSSARY.md) | English concepts only |
| How a UI term is rendered in en/uk/ru | [TERMINOLOGY](TERMINOLOGY.md) | Every term is provisional (D-075) |
| UI rules: design, typography, accessibility, behaviour, localization mechanics, date patterns | [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md) | |
| Technical constraints at a glance | [TECHNICAL_CONSTRAINTS](TECHNICAL_CONSTRAINTS.md) | A summary that points to D, R and OQ records |
| How the system is designed | The documents in [§2.3](#23-architecture-designs-9-files) | A design explains a decision; the decision itself is recorded in the registers |
| How the backend or frontend is built, run and checked now | [backend/README](../backend/README.md), [frontend/README](../frontend/README.md) | As built, with dated observations |
| Rules for an agent working in the repository | [CLAUDE.md](../CLAUDE.md) (map), [.claude/policy.md](../.claude/policy.md) (all roles), `.claude/rules/` (by area), [development workflow](../.claude/skills/architect/SKILL.md) | Rules give their decision IDs where one exists |
| The order of features and the open owner decisions | [specs/queue.md](../specs/queue.md) | The plan since 2026-12-24 |
| Critical errors found by external reviews | [review-log](review-log.md) | |
| Sources, rights and the target corpus | [SOURCE_CATALOG](research/SOURCE_CATALOG.md), [INITIAL_CORPUS](research/INITIAL_CORPUS.md), [RIGHTS_EVALUATION_TEMPLATE](research/RIGHTS_EVALUATION_TEMPLATE.md); the dated research behind them in [§2.4](#24-research-and-sources-15-files) | Findings keep their verification dates |
| A demonstration sample or a shipped font | Its [manifest](#25-demonstration-samples-fonts-and-a-source-copy-9-files), and [fonts/README](fonts/README.md) | Provenance, rights, checksums and limits |
| What was done and checked in M05 | The M05 history in [§2.6](#26-m05-history-5-files) | Dated; not rewritten |
| What M07's blocks built and how they were checked (from M07-A, 2026-11-09) | [M07_PROGRESS](M07_PROGRESS.md) | Written by the worker; accepts nothing. Each block is added with its own date |
| How the accepted block M07-A would be deployed to the local stack (proposal of 2026-11-10) | [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md) | For the owner's review; authorizes nothing. *2026-11-12:* executed in run 20261110-001 with its Windows erratum; now historical, and the results are in M07_PROGRESS |
| How blocks M07-B (collections) and M07-C (reference schemes and segment locators) are designed and were checked (2026-11-13) | [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md) | Written by the worker for the independent review; accepts nothing. Also holds the blocks' implementation defaults |
| How the accepted blocks M07-B and M07-C were deployed to the local stack (2026-11-13) | [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md) | Written and executed by the worker in run 20261113-002 under the owner's authorization; the results are in M07_PROGRESS §7 |
| How block M07-D (bibliographic references and citations) is designed and was checked (2026-11-14) | [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md) | Written by the worker for the independent review; accepts nothing. Also holds the block's implementation defaults |
| How block M07-E (historical dates and work dating hypotheses) is designed and was checked (2026-11-14) | [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md) | Written by the worker for the independent review; accepts nothing. Also holds the block's implementation defaults |
| How block M07-F (editorial texts of traditions) is designed and was checked (2026-11-14) | [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md) | Written by the worker for the independent review; accepts nothing. Also holds the block's implementation defaults and the M07 scope facts |
| The six draft tradition descriptions and what the owner is asked to decide about them (2026-11-14) | [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md) | Prepared by the worker; approves nothing. The owner's decision on the wording is recorded elsewhere when made |
| Whether M07 is ready for the owner's acceptance: the criteria, the M03 sample records, the limits and the owner's decisions (2026-11-14) | [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md) | Written by the worker; accepts nothing. Only the owner accepts M07 |
| How blocks M07-D, M07-E and M07-F would be deployed together to the local stack (prepared 2026-11-14) | [M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md) | For review; not executed; authorizes nothing. *2026-11-15:* executed under the owner's authorization D-105 (run 20261115-003); its §8 records the release |
| Where M07 ended and how to start M08's discussion: the release baseline, the preserved artifacts, the reading list, M08's scope and criteria, the open planning questions (2026-11-15) | [M08_HANDOFF](M08_HANDOFF.md) | Written by the worker after the M07 release; decides and authorizes nothing |
| M08's increments: the first corpus batch, durable and recoverable imports (2026-11-16); the first real batch, character counts and reference alignment (2026-11-17); the Dhammapada of D-107 and the research panel's alignment states (2026-11-17, task 002); their isolated verification, and the decisions asked of the owner | [M08_PROGRESS](M08_PROGRESS.md), [M08_FIRST_BATCH](M08_FIRST_BATCH.md), [M08_DESIGN_VERIFICATION](M08_DESIGN_VERIFICATION.md), [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md) (Russian) | Written by the worker in run 20261116-001 (task 001; reworked in task 002 after the independent review REVIEW-001) and updated in run 20261116-002 (the second increment, under D-106; task 002, under D-107); awaiting review; they decide and authorize nothing |
| What M08 delivered and how it was checked: the accepted candidate, each criterion with its verdict, the limits, the open items and the owner's decisions (2026-11-21; owner accepted 2026-11-22, [D-113](DECISIONS.md#d-113)) | [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md) | Written by the worker; the acceptance is recorded in D-113 |
| How M08 was deployed to the local stack and how it is rolled back (prepared 2026-11-21; rehearsed in isolation and executed on live on 2026-11-22, [D-114](DECISIONS.md#d-114)) | [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md) | Executed; the execution record is §8; authorizes nothing further |
| How M09 was released to the local stack and how it is rolled back (executed on live on 2026-11-26, [D-116](DECISIONS.md#d-116)) | [M09_RELEASE_RUNBOOK](M09_RELEASE_RUNBOOK.md) | Executed; the execution record is §6; authorizes nothing further |
| How the M11 results would move into the unified database, and what the owner must decide first (prepared 2026-12-24) | [M12_1_MIGRATION_RUNBOOK](M12_1_MIGRATION_RUNBOOK.md), [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md) | Prepared by the worker; not executed; authorizes nothing |
| What M06 delivered and how it was checked, for its review | [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md) | Written by the worker. Its §13 records the final independent review of 2026-11-08, which recommends acceptance. The owner's acceptance of 2026-11-09 is recorded in its dated opening note |
| Stored source and evidence files | `docs/demo-samples/*/source/` and `data/verification/` | Byte-frozen |

## 2. Every file and its responsibility

Paths are relative to the repository root. **Lifecycle** is defined in [§3](#3-lifecycle-and-authority). ★ marks the files added on 2026-11-06.

### 2.1 Entry points, process and the applications

| File | Responsibility | Lifecycle |
|---|---|---|
| [`README.md`](../README.md) | The project's purpose, a short entry point, and links to status, documentation and running the app | Current |
| [`CLAUDE.md`](../CLAUDE.md) | Map for the agent: workflow, stack, repository, invariants | Current |
| [`backend/README.md`](../backend/README.md) | The backend as built: projects, configuration, commands, Docker, and dated environment observations | Current |
| [`frontend/README.md`](../frontend/README.md) | The frontend as built: structure, behaviour, commands, editorial content and known gaps | Current |
| [`docs/adr/README.md`](adr/README.md), [`docs/adr/template.md`](adr/template.md) | Index and template of the architecture decision records | Current |
| [`docs/review-log.md`](review-log.md) | Critical findings of external reviews | Current |
| [`specs/README.md`](../specs/README.md), [`specs/queue.md`](../specs/queue.md) | Specs and the feature queue | Current |

### 2.2 Product, requirements and project records (12 files)

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/README.md`](README.md) ★ | This map: where information is kept, reading paths, lifecycle and authority, local IDs | Current |
| [`docs/STATUS.md`](STATUS.md) ★ | The short current state of milestones, open follow-ups and known discrepancies, with links; no task history | Current |
| [`docs/TERMINOLOGY.md`](TERMINOLOGY.md) ★ | The working register of UI terms in en/uk/ru: applied form, proposed forms, review status and open questions | Current |
| [`docs/PRODUCT_VISION.md`](PRODUCT_VISION.md) | The product's mission, audiences, pillars and boundaries | Current |
| [`docs/REQUIREMENTS.md`](REQUIREMENTS.md) | Requirements with permanent IDs, assumptions and acceptance criteria | Current; its review notes (§21–§27) are dated change history |
| [`docs/USER_JOURNEYS.md`](USER_JOURNEYS.md) | User journeys J-01–J-24 and the requirements they exercise | Current |
| [`docs/DOMAIN_GLOSSARY.md`](DOMAIN_GLOSSARY.md) | What the domain concepts mean and how they differ | Current; its §4 table of M03 recommendations is history |
| [`docs/UI_UX_GUIDELINES.md`](UI_UX_GUIDELINES.md) | UI rules: design, typography, accessibility, localization mechanics and date formats, behaviour | Current |
| [`docs/TECHNICAL_CONSTRAINTS.md`](TECHNICAL_CONSTRAINTS.md) | A short overview of technical constraints, pointing to decisions, recommendations and questions | Current |
| [`docs/DECISIONS.md`](DECISIONS.md) | The index of all D-IDs and the non-architectural decision records; the recommendations and the delegated defaults, kept apart and not owner decisions; the list of choices without a decision record; the change log | Current |
| [`docs/OPEN_QUESTIONS.md`](OPEN_QUESTIONS.md) | Open questions, the tensions in the brief, and the basis on which each was resolved | Current; the dated log in §1 and the planning lists in §2.1–§2.3 are history |
| [`docs/ROADMAP.md`](ROADMAP.md) | Milestones, dependencies, order, scope and completion criteria | Current; its dated milestone status entries are history, and the current state is in STATUS |

### 2.3 Architecture designs (9 files)

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/architecture/ARCHITECTURE_DECISIONS.md`](architecture/ARCHITECTURE_DECISIONS.md) ★ | The full records of the 37 architectural owner decisions, with their IDs, text, rationale, status and source | Current |
| [`docs/architecture/DOMAIN_MODEL.md`](architecture/DOMAIN_MODEL.md) | The domain model: entities, relationships and invariants | Current |
| [`docs/architecture/ONION_CQRS_MODULES.md`](architecture/ONION_CQRS_MODULES.md) | Projects, dependencies, logical areas, CQRS and the Mediator | Current; its account of the first M03 design is history |
| [`docs/architecture/PERSISTENCE_DESIGN.md`](architecture/PERSISTENCE_DESIGN.md) | How the model maps to PostgreSQL and EF Core: keys, migrations, data access | Current |
| [`docs/architecture/UNIFIED_DATABASE_SCHEMA.md`](architecture/UNIFIED_DATABASE_SCHEMA.md) | The unified database of D-127 (M12.1): schema ownership, ER diagram, tables, enforced invariants, vectors as `real[]`, the M11 mapping and the Matt.5.44 example. Implemented in source, not applied | Current (2026-12-24) |
| [`docs/architecture/TEXT_STORAGE_STRATEGY.md`](architecture/TEXT_STORAGE_STRATEGY.md) | Original text, structural markup, derived layers, segments, identifiers and reading | Current |
| [`docs/architecture/PROVENANCE_AND_RIGHTS.md`](architecture/PROVENANCE_AND_RIGHTS.md) | The provenance and rights model, how permissions are enforced, and the implemented `russyn` example (§10) | Current |
| [`docs/architecture/DOCKER_DEPLOYMENT.md`](architecture/DOCKER_DEPLOYMENT.md) | Deployment topology and design, storage and recovery; dated implementation notes. The current commands are in backend/README | Current design with dated history |
| [`docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md`](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) | The owner-approved M04 implementation baseline of the first vertical slice, and the history of its implementation | Historical narrative; the approval it records stands |

### 2.4 Research and sources (15 files)

Eleven files are **dated** research: findings as of their date, or in one case the M02 handoff. [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md) is a **dated assessment** too, but the class codes that its legend defines (§2) are the vocabulary still in use. Three are **current registers** that later work keeps up to date: the corpus target, the rights-evaluation procedure and the source catalogue. Listing a file here, or keeping a register current, does not re-verify its findings: each finding keeps its own verification date.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/research/INITIAL_CORPUS.md`](research/INITIAL_CORPUS.md) | The owner-approved MVP corpus target (D-097), the roles of its datasets and their readiness. Not an import authorization | Current register |
| [`docs/research/RIGHTS_EVALUATION_TEMPLATE.md`](research/RIGHTS_EVALUATION_TEMPLATE.md) | The procedure and checklist for evaluating a source's rights before ingestion | Current procedure |
| [`docs/research/SOURCE_CATALOG.md`](research/SOURCE_CATALOG.md) | The consolidated register of the sources considered, pointing to the detailed records; every row keeps its own verification date | Current register |
| [`docs/research/BUDDHIST_CHRONOLOGY.md`](research/BUDDHIST_CHRONOLOGY.md) | Dates of Buddhist works, witnesses, translations and editions, with event type and uncertainty | Dated research (2026-10-23) |
| [`docs/research/BUDDHIST_PARALLELS.md`](research/BUDDHIST_PARALLELS.md) | Sources of Buddhist parallels, the correspondences and differences of specific pairs, and the limits of comparison. Its recommended dataset is superseded as the target by INITIAL_CORPUS | Dated research (2026-10-23) |
| [`docs/research/BUDDHIST_SOURCES.md`](research/BUDDHIST_SOURCES.md) | Detailed records BS-xx of Buddhist sources: access, formats and limits. The detail behind SOURCE_CATALOG | Dated research (2026-10-23) |
| [`docs/research/CHRISTIAN_SOURCES.md`](research/CHRISTIAN_SOURCES.md) | Detailed records S-xx of Christian sources: access, formats and limits. The detail behind SOURCE_CATALOG | Dated research (2026-10-22) |
| [`docs/research/CHRISTIAN_VARIANTS.md`](research/CHRISTIAN_VARIANTS.md) | The evidence for the variants of John 7:53–8:11 and Mark 16:9–20, including witness readings. Its corpus plan does not replace INITIAL_CORPUS | Dated research (2026-10-22) |
| [`docs/research/CHRISTIAN_WITNESSES.md`](research/CHRISTIAN_WITNESSES.md) | The ancient Gospel witnesses and the availability of their transcriptions | Dated research (2026-10-22) |
| [`docs/research/DOMAIN_IMPLICATIONS.md`](research/DOMAIN_IMPLICATIONS.md) | The M02 findings handed to modelling: which distinctions the data requires. DOMAIN_MODEL and the decisions supersede it in force | Historical narrative (M02 handoff) |
| [`docs/research/HISTORICAL_CHRONOLOGY.md`](research/HISTORICAL_CHRONOLOGY.md) | The consolidated chronology of Christianity and Buddhism, with kinds of date and links to the detail | Dated research (2026-10-23) |
| [`docs/research/LANGUAGE_COVERAGE.md`](research/LANGUAGE_COVERAGE.md) | Which originals and published translations exist, by language, and the gaps. Not the content of the local database | Dated research (2026-10-23) |
| [`docs/research/LICENSING_ASSESSMENT.md`](research/LICENSING_ASSESSMENT.md) | The rights reading of specific datasets (the C/B matrix) and its open conditions; defines the class codes used elsewhere. Not an owner authorization or a legal determination | Dated assessment (2026-10-23); its class codes are current vocabulary |
| [`docs/research/SOURCE_FORMAT_ANALYSIS.md`](research/SOURCE_FORMAT_ANALYSIS.md) | Observed formats, encodings, markup, locators and conversion limits, for future adapters. Not an importer | Dated research (2026-10-23) |
| [`docs/research/TEXTUAL_VARIANTS_CASE_STUDIES.md`](research/TEXTUAL_VARIANTS_CASE_STUDIES.md) | Two consolidated case studies of text comparison and the limits of what they allow to be concluded, pointing to the detailed evidence | Dated research (2026-10-23) |

### 2.5 Demonstration samples, fonts and a source copy (9 files)

Each manifest is a provenance record of a stored source, a specification of a UI demonstration, or both. Five samples keep their unmodified source files in a `source/` folder with a `SHA256SUMS` file: classical-chinese, coptic, fragmentary-greek, hebrew and witness-attestation. gospel-parallel and timeline have no `source/` folder. The demonstrations are isolated from the catalogue and the reader, and labelled as demonstration data.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/demo-samples/classical-chinese/MANIFEST.md`](demo-samples/classical-chinese/MANIFEST.md) | Provenance and fidelity of the Chinese Wikisource sample, its script and character forms, its font, and the limits of the specimen | Current |
| [`docs/demo-samples/coptic/MANIFEST.md`](demo-samples/coptic/MANIFEST.md) | Provenance of the Coptic SCRIPTORIUM sample, its combining characters, its font, and the limits of the specimen | Current |
| [`docs/demo-samples/fragmentary-greek/MANIFEST.md`](demo-samples/fragmentary-greek/MANIFEST.md) | The Greek papyrus transcription and the evidential meaning of its lacunae, corrections and other markings | Current |
| [`docs/demo-samples/gospel-parallel/MANIFEST.md`](demo-samples/gospel-parallel/MANIFEST.md) | One cited pair of Gospel references and its isolated demonstration. A demonstration, not a corpus relationship | Current |
| [`docs/demo-samples/hebrew/MANIFEST.md`](demo-samples/hebrew/MANIFEST.md) | The exact bytes of the pointed Hebrew sample, character order, RTL, its font and its limits. Never Unicode-normalized | Current |
| [`docs/demo-samples/timeline/MANIFEST.md`](demo-samples/timeline/MANIFEST.md) | One dated object, the basis of its date, the year numbering, and the timeline demonstration. Its status lines predate the later reviews, and dated notes (2026-11-07) point to the acceptance evidence | Current |
| [`docs/demo-samples/witness-attestation/MANIFEST.md`](demo-samples/witness-attestation/MANIFEST.md) | One witness of its own text, the basis of its line statuses, and the comparisons it does not support | Current |
| [`docs/demo-samples/witness-attestation/source/idp.data-README.md`](demo-samples/witness-attestation/source/idp.data-README.md) | A stored external copy of the papyri/idp.data licence information | Byte-frozen evidence |
| [`docs/fonts/README.md`](fonts/README.md) | The register of shipped fonts: versions, origin, licences, checksums, use and limits. General typography rules stay in UI_UX_GUIDELINES | Current |

### 2.6 M05 history (5 files)

Read [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md) first: it records the outcome and supersedes earlier pending-review wording in the others.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M05_FINAL_REVIEW.md`](M05_FINAL_REVIEW.md) | The final acceptance of M05 within the approved scope, and its limits (2026-11-05) | Historical narrative; outcome evidence |
| [`docs/M05_ACCEPTANCE_REPORT.md`](M05_ACCEPTANCE_REPORT.md) | Each M05 criterion mapped to its checks and evidence at hand-over | Historical narrative |
| [`docs/M05_HANDOFF.md`](M05_HANDOFF.md) | The hand-over of M05's state, decisions and limits | Historical narrative |
| [`docs/M05_PROGRESS.md`](M05_PROGRESS.md) | M05 tasks and reviews, checks, editorial sources, findings and evidence | Historical narrative |
| [`docs/M05_TERMINOLOGY_REVIEW.md`](M05_TERMINOLOGY_REVIEW.md) | The snapshot of terms and audit results of M05 (tasks 049–050) | Historical narrative; the working register is TERMINOLOGY |

### 2.7 Local evidence (9 files)

All under `data/verification/20261027-001/`. The folder is gitignored, so it exists only in this working tree. Its files are byte-frozen copies kept as evidence and are never project instructions. Three of them hold relative links that do not resolve (8 links in all), which is part of the recorded baseline and is never repaired.

| File under the prefix | Content | Lifecycle |
|---|---|---|
| `task-010/sources/idp.data-README.md` | An external copy of the papyri/idp.data licence information | Byte-frozen evidence |
| `task-013/source-fetch/corpora-README.at-6fb5145.md` | An external copy of the Coptic SCRIPTORIUM description and licences, at that revision | Byte-frozen evidence |
| `task-015/font-source/google-fonts-upstream_info.md` | Stored external metadata of Noto Sans Coptic | Byte-frozen evidence |
| `task-019/font-source/gf-upstream_info.md` | Stored external metadata of Noto Serif TC | Byte-frozen evidence |
| `task-019/font-source/meta/Serif-README.md` | The external description of the Noto Serif CJK distributions | Byte-frozen evidence |
| `task-019/font-source/meta/Serif-NEWS.md` | The external release notes of the font | Byte-frozen evidence |
| `task-020/source-meta/pby-README.md` | Project Ben-Yehuda's stored statement on distributing its texts | Byte-frozen evidence |
| `task-021/checks/MANIFEST-before-task021.md` | A snapshot of the Hebrew manifest before its correction, for comparison | Byte-frozen evidence |
| `task-042/screenshots/OUTPUT_INDEX.md` | The index of the 90 screenshots of one build, with relative links | Byte-frozen evidence |

### 2.8 M06 acceptance review (1 file)

Added on 2026-11-08 (run 20261107-001, task 009). The worker who ran M06's checks wrote §1–§12 and §14, which accept nothing.

On 2026-11-09 (run 20261109-002) it gained two records, with no new file:
- §13, the independent reviewer's findings of 2026-11-08, attributed and rendered in English from the reviewer's own report outside the repository;
- the local deployment and its checks (§2, §10.4).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M06_ACCEPTANCE_REPORT.md`](M06_ACCEPTANCE_REPORT.md) | The consolidated evidence record for M06's final review:<ul><li>each acceptance criterion and scope item mapped to its implementation and evidence;</li><li>the tasks of run 20261107-001;</li><li>the tested source state and verification image;</li><li>the kinds of evidence;</li><li>limits, open items, owner questions and deployment status;</li><li>the record of the final independent review (§13) and of the 2026-11-09 closeout (§14).</li></ul> | Historical after the owner accepted M06 on 2026-11-09. Its dated opening note records that acceptance and supersedes the earlier pending wording; the review evidence and limitations are retained |

### 2.9 M07 progress (1 file)

Added on 2026-11-09 (run 20261109-004, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07_PROGRESS.md`](M07_PROGRESS.md) | M07's blocks: each block's approved scope, what it built, its isolated verification, its limits, and what M07 still needs. Starts with block M07-A (traditions and work associations) | Current while M07 is open; each block's section keeps the wording of its date |

### 2.10 M07-A deployment plan (1 file)

Added on 2026-11-10 (run 20261109-004, task 003).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07A_DEPLOYMENT_PLAN.md`](M07A_DEPLOYMENT_PLAN.md) | The runbook proposed for deploying the accepted block M07-A to the local stack. It covers the candidate image and its parity with the code, tags, backup and isolated restore check, applying only `CatalogueTraditions`, catalogue recording, the API switch, checks, failure gates and recovery, and the commit scope. It authorizes nothing | A proposal until the owner authorizes or declines it; after any execution, a historical plan whose results are recorded in M07_PROGRESS and STATUS |

### 2.11 M07-B and M07-C design and verification record (1 file)

Added on 2026-11-13 (run 20261112-001, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07BC_DESIGN_VERIFICATION.md`](M07BC_DESIGN_VERIFICATION.md) | Blocks M07-B and M07-C: scope, model, commands, APIs and UI, the implementation defaults (routine choices within the delegated scope), the isolated verification, the database deltas, the live comparison and the limits. It accepts and authorizes nothing | The record of its date for the independent review; later reviews, corrections or a deployment are added as dated notes or recorded in M07_PROGRESS and STATUS |

### 2.12 M07-B/C deployment runbook (1 file)

Added on 2026-11-13 (run 20261113-002, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07BC_DEPLOYMENT_RUNBOOK.md`](M07BC_DEPLOYMENT_RUNBOOK.md) | The runbook for deploying the accepted blocks M07-B and M07-C to the local stack: inputs and source-parity evidence, tags, expected deltas, backup and isolated restore check, the isolated upgrade and API-rollback rehearsal, applying only the two B/C migrations, the three catalogue commands, the API switch, checks, failure gates and recovery | Executed on 2026-11-13; now a historical runbook. The executed version is frozen with the run's evidence, and its results are in M07_PROGRESS §7 and STATUS |

### 2.13 M07-D design and verification record (1 file)

Added on 2026-11-14 (run 20261114-001, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07D_DESIGN_VERIFICATION.md`](M07D_DESIGN_VERIFICATION.md) | Block M07-D: scope, the verification levels as the research defines them, model, command, curated references, API and citation contract, the implementation defaults (routine choices within the delegated scope), the isolated verification, the database deltas, the live comparison and the limits. It accepts and authorizes nothing | The record of its date for the independent review; later reviews, corrections or a deployment are added as dated notes or recorded in M07_PROGRESS and STATUS |

### 2.14 M07-E design and verification record (1 file)

Added on 2026-11-14 (run 20261114-002, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07E_DESIGN_VERIFICATION.md`](M07E_DESIGN_VERIFICATION.md) | Block M07-E: scope and what the research allows, the `HistoricalDate`, `DateClaim` and `DatingHypothesis` model with its BCE/CE rule, the command and the empty production record, the read API and its RS exclusion, the implementation defaults (routine choices within the delegated scope), the isolated verification, the database deltas, the live comparison and the limits. It accepts and authorizes nothing | The record of its date for the independent review; later reviews, corrections or a deployment are added as dated notes or recorded in M07_PROGRESS and STATUS |

### 2.15 M07-F design and verification record and review packet (2 files)

Added on 2026-11-14 (run 20261114-003, task 001).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07F_DESIGN_VERIFICATION.md`](M07F_DESIGN_VERIFICATION.md) | Block M07-F: scope, the `EditorialText` model with its review evidence, the command and the draft-only production record, the read API that serves only reviewed texts, the UI, the implementation defaults (routine choices within the delegated scope), the isolated verification, the database deltas, the live comparison, the limits and the M07 scope facts. It accepts, approves and authorizes nothing | The record of its date for the independent review; later reviews, corrections or a deployment are added as dated notes or recorded in M07_PROGRESS and STATUS |
| [`docs/M07F_REVIEW_PACKET.md`](M07F_REVIEW_PACKET.md) | The six draft descriptions verbatim, their comparison with D-059, the open language and source questions, and how an approval is recorded. It approves nothing | Prepared for the owner's review; the owner's decision is recorded in DECISIONS and the curated record when made, and this packet keeps its date |

### 2.16 M07 acceptance report and D/E/F rollout runbook (2 files)

Added on 2026-11-14 (run 20261114-004, task 001). Both were updated on 2026-11-15 (run 20261115-001, task 001) for the stored publication date, the editorial UI states and the candidate H. The owner's Russian approval packet of that run is evidence, not documentation: `data/verification/20261115-001/M07_OWNER_PACKET_RU.md` (gitignored). *2026-11-15 (run 20261115-002, task 001):* both were updated again for the owner's acceptance of M07 and approval of the six descriptions (D-104) and for the candidate I; the report gained §4.1 and the decided notes of §6, and the runbook now carries candidate I.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M07_ACCEPTANCE_REPORT.md`](M07_ACCEPTANCE_REPORT.md) | M07's final integrated verification: what M07 built, each acceptance criterion with its verdict and evidence, the M03 sample records of the first vertical slice with their phasing basis, the implementation defaults of the publication dates (PD1–PD11) and of the editorial UI states (UI1–UI5), the limits examined (with the M07-F correction), and the owner's decisions. Updated by run 20261115-001, and by run 20261115-002 with the owner's acceptance (D-104) and candidate I (§4.1). It accepts, approves and authorizes nothing | Prepared for the owner's review; the owner's acceptance or decisions are added as dated notes when made |
| [`docs/M07DEF_ROLLOUT_RUNBOOK.md`](M07DEF_ROLLOUT_RUNBOOK.md) | *Executed on 2026-11-15 (run 20261115-003, §8).* The prepared plan for deploying M07-D/E/F together: inputs pinned by image ID, expected live changes, steps with gates, recovery boundaries, and commit and push kept separate | A plan for review, not executed; an authorized execution freezes it and records the run, as for M07-B/C |

### 2.17 M07 to M08 handoff (1 file)

Added on 2026-11-15 (run 20261115-003, task 001), after the M07 release. The same run updated both files of §2.16 for the release (the report's §4.2, the runbook's §8).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M08_HANDOFF.md`](M08_HANDOFF.md) | The end state of M07 (the release image, the commit, the schema and data snapshot, the preserved artifacts) and the start of M08's discussion: what to read, M08's scope and six acceptance criteria, and the open planning questions | Historical narrative once M08 planning starts; it decides, approves and authorizes nothing |

### 2.18 M08 first increment (4 files)

Added on 2026-11-16 (run 20261116-001, task 001). Implemented and tested in isolation; not deployed, not committed; awaiting review.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M08_PROGRESS.md`](M08_PROGRESS.md) | M08's increments: each increment's approved scope, what it built, how it was checked, its limits, and what M08 still needs | Current while M08 is open; each increment's section keeps the wording of its date |
| [`docs/M08_FIRST_BATCH.md`](M08_FIRST_BATCH.md) | The first corpus batch: its 20 entries (18 until run 20261116-002, task 002) with status (Authorized, Pending, Deferred, Blocked, Excluded) and basis, what each entry needs, the markup of the stored `russyn` books, and the changed upstream package. The machine-readable manifest is `backend/ReligionTexts.Api/Curation/Corpus/first-batch.json` | Current; it authorizes nothing. Statuses change only with owner decisions recorded elsewhere |
| [`docs/M08_DESIGN_VERIFICATION.md`](M08_DESIGN_VERIFICATION.md) | The design of durable import jobs (input and idempotency, tables, leases and fencing, attempt phases, held revisions and owner decisions, failure classes, acquisition of changed packages, commands) and the isolated verification of the first increment, with its limits; §5 the rework after REVIEW-001 (locators at publication, adapter version 2 and segment markup, `engwebp`/`ukr1871` preparation, lost commit response, hosted worker); §6 the second increment (run 20261116-002: the D-106 batch, adapter version 3, character counts, reference alignment, the blocked Buddhist corpus); §7 its task 002 (the Dhammapada of D-107: sources and rights, adapters `vri-cst` and `gutenberg-text`, division titles, verse locators, the research panel's alignment states, defects found and fixed) | Historical record of the increments as verified on 2026-11-16 (tasks 001 and 002) and 2026-11-17 (run 20261116-002, tasks 001 and 002) |
| [`docs/M08_OWNER_DECISIONS_RU.md`](M08_OWNER_DECISIONS_RU.md) | The decisions asked of the owner after the first increment, in Russian: review and deployment, the changed `russyn` package, further books and datasets, deferred and blocked entries, and the routine policies chosen by the worker; after run 20261116-002, Р8–Р12 (the Buddhist source, review and deployment, the `engwebp` package, alignment and notes in the reader, dates); after its task 002, Р8 closed by D-107 for local storage and private reading and Р11's panel text fixed | A request; it decides and authorizes nothing |
| [`docs/M08_ACCEPTANCE_REPORT.md`](M08_ACCEPTANCE_REPORT.md) | M08's final acceptance candidate (run 20261120-004; reworked after Codex REVIEW-001 in run 20261121-001, §7): what M08 built, each acceptance criterion with its verdict and evidence, the integrated verification, the rollout summary, the limitations and open items, and the owner's decisions | M08 accepted by the owner on 2026-11-22 ([D-113](DECISIONS.md#d-113)); the report itself accepts nothing |
| [`docs/M08_ROLLOUT_RUNBOOK.md`](M08_ROLLOUT_RUNBOOK.md) | The prepared plan for deploying M08 to the local stack: inputs pinned by image ID and package hash, expected live changes, steps with gates, recovery boundaries, the R-SWITCH and R-DB rollbacks, source drift, the isolated rehearsal record of 2026-11-22 and the live execution record of 2026-11-22 (§8) | Prepared 2026-11-21; rehearsed in isolation 2026-11-22; executed on live 2026-11-22 under [D-114](DECISIONS.md#d-114) |

### 2.19 M09 release runbook (1 file)

Added on 2026-11-26 (run 20261124-002, task 006), with the M09 release under [D-116](DECISIONS.md#d-116).

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M09_RELEASE_RUNBOOK.md`](M09_RELEASE_RUNBOOK.md) | The M09 release to the local stack: the accepted image pinned by ID, the binding of the commit to the image, the image-only steps with their gates, the rollback to M08 build 3 and the live execution record of 2026-11-26 (§6) | Executed on live 2026-11-26 under [D-116](DECISIONS.md#d-116); authorizes nothing further |

### 2.20 M12.1 migration runbook (1 file)

Added on 2026-12-24 (run 20261224-001, task 001), with the unified database of [D-127](architecture/ARCHITECTURE_DECISIONS.md#d-127). Prepared, not executed.

| File | Responsibility | Lifecycle |
|---|---|---|
| [`docs/M12_1_MIGRATION_RUNBOOK.md`](M12_1_MIGRATION_RUNBOOK.md) | *Prepared 2026-12-24 (run 20261224-001), not executed; authorizes nothing.* The staged plan for moving the M11 results into the unified database: inputs, owner decisions N1–N5, quantified criteria, storage budget, stages with gates, restart and rollback | Prepared |

## 3. Lifecycle and authority

These are two independent things. A document's **lifecycle** says how it is maintained. The **authority** of a statement says who decided it. A historical document can record a decision that still stands, and a current document can contain a proposal.

**Lifecycle** (of a document, or of a section where a document is mixed):
- **Current:** kept up to date and edited in place.
- **Historical narrative:** records what was done and checked at a time. The body is kept as written; only dated navigation notes are added. Superseded claims are not silently rewritten.
- **Byte-frozen evidence:** stored source or evidence files. Never edited, normalized or re-encoded, and checked by SHA-256.

**Authority** (of a statement or record):

| Authority | Meaning | Usual marker |
|---|---|---|
| Owner decision | Decided by the owner | A D-ID; "Approved" or [A] |
| Owner scope instruction | An owner instruction for one run or milestone, such as the exclusion of screen-reader validation from M05 on 2026-11-01 | The dated instruction in the run's records |
| Review-accepted | Accepted by an independent review within its stated scope. Not an owner approval | The review's record |
| Delegated default | A working choice that the owner delegated to the implementer within a stated scope. In force within that scope until the owner confirms or changes it. Not an owner decision | Listed in [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions), which points to the record that marks it [R] or "delegated" |
| Proposed | A recommendation. Not binding; it becomes an owner decision only when the owner approves it | An R-ID ([DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved)), or [R] |
| Open | Unresolved | An OQ-ID, or [O] |
| Superseded or withdrawn | Replaced or withdrawn; kept for the record | The superseding record |

- A review acceptance is never written as an approval, and a delegated default never as a decision.
- The [R] marker alone does not separate a proposal from a delegated default: the M05 records mark delegated defaults [R] too. [DECISIONS §2.2](DECISIONS.md#22-delegated-defaults-not-owner-decisions) lists the recorded delegations.
- Worker evidence (the implementer's own checks) and an independent review are reported separately.
- A finding in a current register keeps its verification date. Being current does not mean it was re-verified.
- The root README's status vocabulary maps onto this: *Approved* is an owner decision, *Recommended* is proposed, *Open* is open.

## 4. Reading paths

Read the general entry first, then the path for the task. Inspect the code before planning any change.

- **Every task:** [policy](../.claude/policy.md) and [CLAUDE.md](../CLAUDE.md); a feature: its folder in [specs/](../specs/README.md). The paths below are for looking things up, not required reading; open the section you need.
- **Scope or planning:** [ROADMAP](ROADMAP.md), [REQUIREMENTS](REQUIREMENTS.md), [USER_JOURNEYS](USER_JOURNEYS.md), [PRODUCT_VISION](PRODUCT_VISION.md), [DECISIONS](DECISIONS.md), [OPEN_QUESTIONS](OPEN_QUESTIONS.md).
- **Backend:** [backend/README](../backend/README.md) and the backend rules in `.claude/rules/`; [ARCHITECTURE_DECISIONS](architecture/ARCHITECTURE_DECISIONS.md); the [M04 blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) and the architecture designs that apply ([§2.3](#23-architecture-designs-9-files)).
- **Frontend or UI:** [frontend/README](../frontend/README.md) and the [frontend rule](../.claude/rules/frontend.md); [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md); [TERMINOLOGY](TERMINOLOGY.md) for any visible text.
- **Localization and terms:** [TERMINOLOGY](TERMINOLOGY.md), [UI_UX §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization), the L10N requirements in [REQUIREMENTS §16](REQUIREMENTS.md), and [DOMAIN_GLOSSARY](DOMAIN_GLOSSARY.md) for meanings.
- **Sources, rights or import:** [INITIAL_CORPUS](research/INITIAL_CORPUS.md), [SOURCE_CATALOG](research/SOURCE_CATALOG.md), [RIGHTS_EVALUATION_TEMPLATE](research/RIGHTS_EVALUATION_TEMPLATE.md), [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md), [PROVENANCE_AND_RIGHTS](architecture/PROVENANCE_AND_RIGHTS.md), then the dated research that applies.
- **A demonstration sample or a font:** that sample's manifest, [fonts/README](fonts/README.md) and [UI_UX §4](UI_UX_GUIDELINES.md#4-typography).
- **Starting M08:** [M08_HANDOFF](M08_HANDOFF.md), then the documents it lists.
- **M08 imports (from 2026-11-16):** [M08_PROGRESS](M08_PROGRESS.md), then [M08_DESIGN_VERIFICATION](M08_DESIGN_VERIFICATION.md), [M08_FIRST_BATCH](M08_FIRST_BATCH.md) and [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md); for acceptance, [M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md) and [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md).
- **The M09 release (2026-11-26):** [M09_RELEASE_RUNBOOK](M09_RELEASE_RUNBOOK.md), with M09's record in [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) and [D-115](DECISIONS.md#d-115) and [D-116](DECISIONS.md#d-116).
- **A question about M05:** [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md), then [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md), [M05_HANDOFF](M05_HANDOFF.md) and [M05_PROGRESS](M05_PROGRESS.md).
- **Documentation work:** this map, [STATUS](STATUS.md) and the [rules of the decision register](DECISIONS.md#rules).

## 5. IDs and how to cite them

**Project-wide IDs.** These are unique in the project and are cited as they are.

| IDs | What they are | Defined in |
|---|---|---|
| D-001–D-103 | Owner decisions | [DECISIONS](DECISIONS.md) (index); 37 records in [ARCHITECTURE_DECISIONS](architecture/ARCHITECTURE_DECISIONS.md) |
| R-01–R-39 | Recommendations, not owner decisions | [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved) |
| OQ-01–OQ-57 | Open questions | [OPEN_QUESTIONS §3](OPEN_QUESTIONS.md) |
| T-01–T-27 | Tensions found in the brief | [OPEN_QUESTIONS §4](OPEN_QUESTIONS.md#4-tensions-found-in-the-brief-and-how-the-documents-resolve-them) |
| INT, LIB, TXH, TRA, IMP, SRCH, TL, RDR, CAI, RA, INF, DATA, UX, L10N, CLP, SEC, USR (for example LIB-01) | Requirements, by area | [REQUIREMENTS](REQUIREMENTS.md) |
| A-01–A-09 | Assumptions | [REQUIREMENTS §2](REQUIREMENTS.md) |
| J-01–J-24 | User journeys | [USER_JOURNEYS](USER_JOURNEYS.md) |
| M01–M17 | Milestones | [ROADMAP](ROADMAP.md) |
| I-01–I-17, W-01–W-12 | Domain invariants; weaknesses found during validation | [DOMAIN_MODEL §7](architecture/DOMAIN_MODEL.md#7-domain-invariants-consolidated), [§13](architecture/DOMAIN_MODEL.md#13-weaknesses-found-during-validation-and-refinements-made) |
| S-01–S-19, BS-01–BS-33 | Christian and Buddhist source records | [CHRISTIAN_SOURCES](research/CHRISTIAN_SOURCES.md), [BUDDHIST_SOURCES](research/BUDDHIST_SOURCES.md), [SOURCE_CATALOG](research/SOURCE_CATALOG.md) |
| IC-* (for example IC-C1) | Initial-corpus dataset records | [INITIAL_CORPUS](research/INITIAL_CORPUS.md) |
| §n.n, P01A, P03A, OD-SC, OD-SM, OD-DB, OD-RT and the other codes in a decision's Source | Where a decision came from | [DECISIONS, Rules](DECISIONS.md#rules) |

**Local IDs.** These are numbered inside one document, and the same label can mean different things in different documents. Cited outside their document, they are qualified by it.

| Local IDs | Document | Cite as |
|---|---|---|
| B1, D1–D6, F1–F7, G1–G9, K1–K3, L1–L3, V1–V4 (with V3a, V3b), the I items (such as I1a, I1b), and the O and R items | M05 findings and scope questions ([M05_PROGRESS](M05_PROGRESS.md), [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md)) | "M05 §6.3 D2", "M05 B1" |
| T1–T10 | M05 terminology questions ([TERMINOLOGY §5](TERMINOLOGY.md#5-questions-and-inconsistencies-for-the-reviewer)) | "M05 terminology T3" |
| T1, T2 of task 045 | M05 findings on short passages and note markers ([M05_PROGRESS §2.41](M05_PROGRESS.md#241-short-passages-and-note-markers-run-20261027-001-task-045)) | "M05 §2.41 T1" |
| D1–D5 | Documented textual differences of a Buddhist pair ([BUDDHIST_PARALLELS](research/BUDDHIST_PARALLELS.md)) | "BUDDHIST_PARALLELS D3" |
| C and B rows (for example C7, B1); the class codes VS, CS, RC, EX, NS, IE | The dataset matrix and classes of [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md#3-summary-matrix) | "LICENSING_ASSESSMENT C7" |
| A1…, B-10–B-12 and similar row codes | Tables inside individual research documents | The document's name and the code |

Do not cite a bare local ID such as "T3", "D2" or "B1" outside its document: T3 could be a terminology question or a tension (T-03), D2 a scope question or a decision (D-002), and B1 an M05 blocker or a licensing row.

## 6. Keeping this map current

- A new Markdown file gets a row in §2 in the same change, with its responsibility and lifecycle.
- A file that moves or splits keeps its old path or leaves a pointer, because older task records and historical sections cite the old paths.
- One kind of information has one home (§1). Other documents link to it rather than repeat it.
