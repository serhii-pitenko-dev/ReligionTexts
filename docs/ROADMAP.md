> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Recorded in the [final review](M05_FINAL_REVIEW.md); its limits and owner exclusions remain explicit ([STATUS](STATUS.md#3-m05-limits-that-stay-in-force)).

# Roadmap — ReligionTexts

**Status:** v1.25 (2026-12-24: M12.1, the unified database of D-127, added under M12 as implemented in source and not applied; the owner's decisions D-128–D-140 recorded as M12 constraints). Before that v1.24. This roadmap is the plan: the milestones, their order, scope and acceptance criteria. Where each milestone stands now, with the open follow-ups, the limits in force and the known discrepancies, is kept in [STATUS](STATUS.md); M05's outcome is recorded in [M05_FINAL_REVIEW](M05_FINAL_REVIEW.md). The 2026-11-27 owner revision below sets the delivery order after M12. · **Last updated:** 2026-12-06 (M10 accepted, D-119, and released, D-120); 2026-11-26 (M09 accepted, D-115, and released, D-116); 2026-11-22 (M08 accepted, D-113, and released, D-114); 2026-11-20 (D-111: Text relationships block and M08/M09 boundaries)
Related: [REQUIREMENTS](REQUIREMENTS.md) · [DECISIONS](DECISIONS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md)

## 1. Principles

- The **product phases are fixed** (D-024). Milestones are **recommendations** that break the phases into small, independently verifiable steps (D-045).
- Each milestone has a scope, dependencies, outputs, acceptance criteria and verification steps. It is usually started by one owner prompt. **Claude never starts the next milestone automatically.**
- **Verification is mandatory**: build, startup, migrations and **automated smoke checks**, plus **integration tests where functionality or data-integrity risks justify them** (D-050). **Unit tests are excluded** (D-019). UI end-to-end tests come in Phase 2 (M17).
- All work happens in the official GitHub repository `serhii-pitenko-dev/ReligionTexts`, branch `main` (D-048).
- **MVP ≠ Phase 1 completion** (D-070). See the note under §2.
- **Evidence first** (D-058) applies to every milestone. So do the rules on textual history (D-063) and translation comparison (D-064): no inference from absence, no "oldest = original", and no translation accuracy scores.
- **Phase contents** (Prompt 02A):
  - Phase 1: Christianity and Buddhism (D-059, D-060).
  - Phase 2: Hindu corpus, plus accounts and UI tests (D-061).
  - Phase 3: advanced AI research (D-062).
- Owner revision (2026-11-27): deliver comparative research (M13) and the AI Research Assistant (M14) immediately after M12, then Hindu corpus expansion (M15), accounts (M16) and UI automation (M17). Phase labels identify the existing feature groups. Judaism is deferred.

## 2. Status overview

This table summarizes the plan's milestones. Their current state, with its basis, is kept in [STATUS §1](STATUS.md#1-milestones). The dated status entries in the milestone sections below (M02–M04) are history as of their dates.

| ID | Milestone | Phase | Status |
|---|---|---|---|
| M01 | Product documentation | Foundation | **Complete** (reconciled in Prompt 01A; scope updated in Prompt 02A) |
| M02 | Source repository and licensing research | P1 | **Complete (research, 2026-10-23).** 02A–02E completed. OQ-13 is resolved by D-097: the corpus is the target MVP scope, not an import authorization. Permission decisions OQ-40–OQ-44 are open and block ingestion of the affected datasets only. When M02 was completed, no dataset was authorized for ingestion. Since 2026-10-26 one is, within limits: eBible `russyn`, for local storage and private reading only (D-103) |
| M03 | Domain and data model design | P1 | **Complete (2026-10-23).** Simplified five-project foundation approved by the owner (M04A brief). Whether that approval also signs off the M03 recommendations is for the owner to confirm ([STATUS §5](STATUS.md#5-known-discrepancies-between-documents), item 1) |
| M04 | Technical architecture | P1 | **In progress.** M04A: [implementation blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) for the first vertical slice delivered 2026-10-23 and approved by the owner as the implementation baseline. M04B: **blueprint steps 1–8 implemented** (steps 1–3 on 2026-10-23 to 2026-10-25; steps 4–8 on 2026-10-26, Bridge run 20261026-001), on a real text by owner decision OD-RT (D-102, D-103): the Russian Synodal Gospel of John from eBible, running at `http://127.0.0.1:8080`. The remaining M04 topics are open |
| M05 | UI prototype (Modern Academic, en/uk/ru) | P1 | **Accepted as complete within the approved prototype scope** by the final independent review of 2026-11-05 ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)). The limits that stay in force and the follow-ups: [STATUS](STATUS.md#3-m05-limits-that-stay-in-force). Stages and tasks: [M05_PROGRESS §1](M05_PROGRESS.md#1-staged-plan-bridge-run-20261026-002) and [§1.1](M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps) |
| M06 | Project bootstrap | P1 | **Accepted as complete by the owner on 2026-11-09 within the reviewed local-prototype scope.** Its bootstrap scope is delivered through the first vertical slice of the M04A blueprint (§3 order change). The five-project solution, the Mediator with real requests, OpenAPI, health checks, the `migrate` verb, Docker Compose under `backend/` and `.env.example` exist and were verified on 2026-10-26. Configuration validation and structured logging were added in Bridge run 20261107-001 (2026-11-07 to 2026-11-08), and the four acceptance criteria were checked on isolated verification images. The final independent review of 2026-11-08 found no mandatory technical blocker and recommended acceptance as a local prototype. The changes were deployed to the local stack on 2026-11-09 ([M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md); current state in [STATUS](STATUS.md)) |
| M07 | Database foundation | P1 | **Complete: accepted on 2026-11-15 ([D-104](DECISIONS.md#d-104)) and released the same day ([D-105](DECISIONS.md#d-105)): deployed to the local stack, committed and pushed.** *Until the release: accepted, not yet deployed or committed; before the acceptance: started, not complete.* The slice's tables exist (`InitialSlice`: sources, rights, import runs, works, publications, text versions, revisions, divisions, segments). Block M07-A (2026-11-09, Bridge run 20261109-004) adds traditions with their names, work–tradition associations and their read APIs (`CatalogueTraditions`), verified in isolation; its review is pending and it is not deployed ([M07_PROGRESS](M07_PROGRESS.md)). *2026-11-10:* reviewed and accepted by the owner as a block. It is not deployed or committed ([deployment plan for review](M07A_DEPLOYMENT_PLAN.md)). *2026-11-12:* deployed to the local stack (run 20261110-001); not committed. References, dating, collections, approved editorial descriptions and the related read APIs do not exist yet. *2026-11-13:* M07-A is committed and pushed (`d5625650`; correction of "not committed"). Blocks M07-B (collections, `CatalogueCollections`) and M07-C (reference schemes and segment locators, `CatalogueReferenceSchemes`) with their read APIs are implemented and verified in isolation (run 20261112-001), ready for independent review, and not deployed or committed ([record](M07BC_DESIGN_VERIFICATION.md)). *Later on 2026-11-13:* accepted by the owner and deployed to the local stack (run 20261113-002), not committed ([M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002)). Dating, classification schemes, bibliography and approved editorial descriptions do not exist yet. *2026-11-14:* block M07-D (bibliographic references and citations, `BibliographicReferences`) with its read API is implemented and verified in isolation (run 20261114-001), ready for independent review, and not deployed or committed ([record](M07D_DESIGN_VERIFICATION.md)). *Later on 2026-11-14:* M07-D was independently reviewed without blocking findings (not accepted or deployed), and block M07-E (historical dates and work dating hypotheses with their citations, `WorkDatingHypotheses`) with its read API is implemented on top of it and verified in isolation (run 20261114-002), ready for independent review, and not deployed or committed ([record](M07E_DESIGN_VERIFICATION.md)); no production dating is recorded, because the research gives John only an RS date. Classification schemes and approved editorial descriptions do not exist yet. *Later on 2026-11-14:* M07-E was independently reviewed without blocking findings (not accepted), and block M07-F (editorial texts of traditions with review evidence, `TraditionEditorialTexts`) with its read API is implemented and verified in isolation (run 20261114-003), ready for independent review, and not deployed or committed ([record](M07F_DESIGN_VERIFICATION.md)). **No description is approved:** six drafts await the owner ([review packet](M07F_REVIEW_PACKET.md)). *Correction:* neither M07's scope nor DOMAIN_MODEL §5.8 names classification schemes; they came from the M07-A goal's exclusion list, and classification is M12. *Final verification (run 20261114-004):* M07-F was independently reviewed without blocking findings; the final integrated verification corrected one M07-F defect (the higher-revision rule) in the candidate `verify-m07g-20261114` and prepared the owner's acceptance ([report](M07_ACCEPTANCE_REPORT.md)): acceptance 1 and 2 pass, 4 passes technically, 3 has one gap (the Synodal publication date), and the owner-approved descriptions are pending. *Remaining work (run 20261115-001, not reviewed or deployed):* the Synodal publication date is stored (RS, never displayed) and the editorial UI shows a reviewed text, a labelled draft or an error state; acceptance 1, 2 and 3 pass and 4 passes technically in the candidate `verify-m07h-20261115`; the owner-approved descriptions are still pending. **M07 is not accepted.** *Owner acceptance (2026-11-15, run 20261115-002):* M07 accepted and the six r1 descriptions approved as written (D-104); recorded as reviewed in the candidate `verify-m07i-20261115`, verified in isolation; deployment, commit and push pending |
| M08 | Text import pipeline and initial corpus | P1 | **Complete: accepted by the owner on 2026-11-22** within the reviewed scope and limitations ([D-113](DECISIONS.md#d-113)) **and released the same day** ([D-114](DECISIONS.md#d-114)): deployed to the local stack, committed and pushed ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)). *Until the release:* release pending. |
| M09 | Initial multilingual library UI (first UI release on real data) | P1 | **Complete: accepted in the verified scope (2026-11-26, [D-115](DECISIONS.md#d-115)) and released to the local stack the same day ([D-116](DECISIONS.md#d-116)).** |
| M10 | Search | P1 | **Complete: accepted including the header shown on the preview 18710 (2026-12-06, [D-119](DECISIONS.md#d-119)) and released to the local stack the same day ([D-120](DECISIONS.md#d-120)).** *Before the acceptance:* **Started (2026-11-26):** the first increment (SRCH-01–SRCH-03), the second (SRCH-04 full text, 2026-11-27) and the third (SRCH-07, SRCH-08, SRCH-10, 2026-11-27) are implemented and verified in isolation, not accepted. **2026-11-29:** the final acceptance candidate (D-117, D-118: whole-corpus search with witness transcriptions, the app-bar search field) is verified in isolation and awaits the owner's acceptance ([STATUS](STATUS.md)) |
| M11 | Local embeddings and similar passages | P1 | **In progress (2026-12-08):** the first analysis run (the four Russian Synodal Gospels with Harrier, FRIDA and multilingual-E5-small, [D-121](DECISIONS.md#d-121), [D-122](DECISIONS.md#d-122)) and its results in the reader ([D-123](DECISIONS.md#d-123)) are verified on an isolated stand, not accepted ([STATUS](STATUS.md)) |
| M12 | Semantic analysis (classification and explanations) | P1 | Not started. *M12.1 (2026-12-24):* the unified database schema ([D-127](DECISIONS.md#d-127)) is implemented in source and tested on isolated synthetic databases, and the transfer of the M11 results is prepared ([runbook](M12_1_MIGRATION_RUNBOOK.md)); **not applied to any live database, not released, not accepted** ([STATUS](STATUS.md)) |
| M13 | Advanced comparative features | P3 | Not started |
| M14 | AI Research Assistant | P3 | Not started |
| M15 | Corpus expansion: Hinduism | P2 | Not started |
| M16 | Authentication, authorization, accounts, preference sync | P2 | Not started |
| M17 | UI test automation | P2 | Not started |

**MVP and Phase 1 completion are separate (D-070).** M01–M12 deliver the **MVP**: the core Phase 1 capabilities on a minimal authentic corpus. **Phase 1 completion** has its own criteria, defined after M02 shows what corpus is realistically available (OQ-38). More Phase 1 corpus work may follow M12. A documented research gap never counts as an implemented work.

## 3. Dependencies

```
M01 ─► M02 ─► M03 ─► M04 ─► M05 ─► M06 ─► M07 ─► M08 ─► M09 ─► M10
                      │              ▲                    │
                      └──────────────┘ (M06 needs M04)    └─► M11 ─► M12  ══ MVP complete (Phase 1 completion: OQ-38)
Phase 3:  M13 (needs M12) ─► M14 (needs M12, builds on M13)
Phase 2:  M15 (needs M08, M09) · M16 (needs M09) · M17 (needs M09; best after M12)
```

**Order change (owner, M04A brief, 2026-10-23):** after M04A, the first implementation task is the **first vertical slice** of the [blueprint](architecture/M04_IMPLEMENTATION_BLUEPRINT.md). It covers the M06 bootstrap scope plus a thin part of M07 (the first tables) and M09 (a basic reader in en/uk/ru) on demonstration data. M05's full prototype then continues on the same `ReligionTexts.Web` project. The phase order is unchanged (D-024).

**Scope change (owner, OD-RT, 2026-10-26, D-102, D-103):** the slice uses a real text instead of demonstration data: the Russian Synodal Gospel of John from eBible, with the minimum acquisition, import, provenance, translation modelling and rights enforcement it needs. It therefore also touches a thin part of M08 (one dataset, one adapter, one book). M05, M07, M08 and M09 are not complete, and the phase order is unchanged.

**Database and deployment direction (owner, 2026-10-25, D-098–D-101):** no milestone is added, moved or renumbered, and the blueprint order (step 3, then step 4, then step 6) is unchanged.
- The application uses one dedicated PostgreSQL database, configured under `backend/` (D-098).
- A future public deployment on a low-cost European VM needs no AI runtime, GPU, embeddings, vector indexes or pgvector (D-099).
- M11 and M12 stay in Phase 1. Their computation runs as local AI processing on the owner's computer, and prepared results are published to the public database (D-100, D-101).
- No milestone is set for the public deployment.

Planning inputs from [OPEN_QUESTIONS](OPEN_QUESTIONS.md) are listed per milestone as "Resolves".

## 4. Milestones

### M01 — Product documentation · Foundation · *Complete*
- **Scope:** vision, requirements, journeys, glossary, constraints, UI/UX guidelines, roadmap, decisions, open questions; root `README.md` and `CLAUDE.md`. Prompt 01A added owner decisions D-048–D-057, the recovered Rules 21–22, `.gitignore`, and the connection to the official GitHub repository. Prompt 02A updated the product philosophy and scope (D-058–D-067).
- **Outputs:** `README.md`, `CLAUDE.md`, `.gitignore`, `docs/*.md`.
- **Acceptance (brief §16 checklist):**
  - all required files exist;
  - the three pillars are equally important;
  - every original requirement is represented;
  - PostgreSQL, pgvector, Full-Text Search, Modern Academic and its palette are documented;
  - the Text Reader is identified as a core UI component;
  - Onion Architecture, CQRS and the custom Mediator are preserved;
  - unit tests remain excluded;
  - en/uk/ru localization is mandatory in Phase 1;
  - UI language and preferred content language are independent;
  - fallback behavior and original-language access are documented;
  - search accounts for multilingual content;
  - the documents are consistent;
  - decisions, recommendations and open questions are kept apart.
- **Verification:** automated cross-checks of IDs, ranges, links and section references, plus a check that every requirement has a phase, priority and acceptance criterion (run in M01 and again in Prompt 01A).

### M02 — Source repository and licensing research · P1
- **Scope:** the Phase 1 scope only (D-059):
  - **Christianity:** the four canonical Gospels, available non-canonical Gospels, ancient manuscript witnesses and machine-readable transcriptions (including their markup conventions), textual editions and published translations.
  - **Buddhism:** the Pali Sutta Piṭaka (foundational discourses first), parallel Chinese Āgamas, Sanskrit and Gāndhārī witnesses, and selected foundational Mahāyāna sūtras.

  The excluded categories (D-060) and the Phase 2 corpus (D-061) are out of scope. For every candidate:
  - identify candidate repositories, datasets and APIs;
  - **actually verify** access methods, formats, structure and reference schemes;
  - verify license texts and redistribution terms;
  - verify original-language availability, and en/uk/ru translation availability;
  - identify lexical and morphological datasets;
  - identify **attestation data** (witness coverage, lacuna markup, critical apparatus datasets) and **parallels data** (Pali–Āgama, Gospel parallels) (OQ-36).

  Then propose the initial corpus (OQ-13) and a rights evaluation template. Apply the **licensing research policy (D-074)**:
  - public domain, CC0 and CC BY first, under their conditions;
  - CC BY-SA, CC BY-NC and special licenses evaluated individually;
  - sources with unclear rights catalogued but not ingested without a sufficient legal basis;
  - AI processing, storage, public display and redistribution assessed separately.

  Phase 1 is local-first and private (D-054). Record each source's terms for later multi-user exposure.
- **Dependencies:** M01.
- **Outputs:** `docs/SOURCES.md` (inventory with URLs and verification dates; delivered as `research/SOURCE_CATALOG.md`, see the table below), licensing matrix, initial corpus proposal, rights evaluation template, proposed updates to DECISIONS and OPEN_QUESTIONS.
- **Acceptance:**
  1. Every recommended source has a recorded verification date and URL, plus a located license text. Anything not verified is labeled *unverified*.
  2. The proposed corpus covers both Phase 1 traditions and at least three structural patterns. Each D-059 category has a candidate, or its availability gap is documented.
  3. Gaps in uk/ru translations are documented honestly.
  4. Nothing is ingested. Format inspection uses small samples only, and only with owner approval.
  5. Every candidate is assigned to a D-059 category. Nothing from the D-060 excluded categories is proposed.
  6. For every source, the four permissions (AI processing, storage, public display, redistribution) are assessed separately. Sources with unclear rights are catalogued and marked *not ingestible* (D-074).
  7. Realistic availability is reported for each D-059 category, as the basis for the Phase 1 completion criteria (OQ-38). Gaps are documented, and never counted as implemented (D-070).
- **Verification:** links rechecked, owner review.
- **Resolves:** OQ-13, OQ-20 (data sources), OQ-36 (data sources). Provides the input for OQ-38. OQ-14 was already resolved by D-074, before M02.
- **Requirements:** IMP-02, IMP-03, LIB-13, LIB-20, INT-03.
- **Source constraint (D-076, 2026-10-23):** SuttaCentral and Bilara datasets, their parallel mappings and their mirrors are excluded from acquisition. The Buddhism corpus uses independent sources.
- **M02 status (2026-10-23): complete as research.** Owner decisions on permissions remain open, and they block the ingestion of the affected datasets only.

  | Step | Status | Outputs |
  |---|---|---|
  | 02A: scope reconciliation (before research) | Completed | D-058–D-067; updated documentation |
  | 02B: Christianity sources | Completed | [CHRISTIAN_SOURCES](research/CHRISTIAN_SOURCES.md), [CHRISTIAN_WITNESSES](research/CHRISTIAN_WITNESSES.md), [CHRISTIAN_VARIANTS](research/CHRISTIAN_VARIANTS.md) |
  | 02C: Buddhism sources | Completed; SuttaCentral parts superseded by D-076 | [BUDDHIST_SOURCES](research/BUDDHIST_SOURCES.md), [BUDDHIST_PARALLELS](research/BUDDHIST_PARALLELS.md), [BUDDHIST_CHRONOLOGY](research/BUDDHIST_CHRONOLOGY.md) |
  | 02D: licensing, translations, formats | Completed | [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md), [LANGUAGE_COVERAGE](research/LANGUAGE_COVERAGE.md), [SOURCE_FORMAT_ANALYSIS](research/SOURCE_FORMAT_ANALYSIS.md) |
  | 02E: final synthesis | Completed | [SOURCE_CATALOG](research/SOURCE_CATALOG.md), [INITIAL_CORPUS](research/INITIAL_CORPUS.md), [HISTORICAL_CHRONOLOGY](research/HISTORICAL_CHRONOLOGY.md), [TEXTUAL_VARIANTS_CASE_STUDIES](research/TEXTUAL_VARIANTS_CASE_STUDIES.md), [DOMAIN_IMPLICATIONS](research/DOMAIN_IMPLICATIONS.md), [RIGHTS_EVALUATION_TEMPLATE](research/RIGHTS_EVALUATION_TEMPLATE.md) |

  **Planned outputs and where they ended up:**

  | Planned output | Delivered as |
  |---|---|
  | `docs/SOURCES.md` | `research/SOURCE_CATALOG.md` |
  | Licensing matrix | `research/LICENSING_ASSESSMENT.md` |
  | Initial corpus proposal | `research/INITIAL_CORPUS.md` (OQ-13; later approved as the target MVP scope by D-097, not as an import authorization) |
  | Rights evaluation template | `research/RIGHTS_EVALUATION_TEMPLATE.md` |
  | Proposed updates to DECISIONS and OPEN_QUESTIONS | D-076 (owner) recorded; OQ-40–OQ-44 added; OQ-13, OQ-20, OQ-36 and OQ-38 annotated; LIB-21 added (owner requirement) |

  **Completion check (Prompt 02E §8):**
  1. MVP corpus for both religions: met.
  2. Sources and acquisition methods: met.
  3. Licensing blockers explicit: met.
  4. Translation availability and gaps: met.
  5. Evidence-based chronology: met. Gospel composition dates are labelled as reported and need a reference work before display.
  6. Reproducible comparison examples: met.
  7. Enough for M03: met.
  8. Legal issues separated from architectural blockers: met.

  **Not complete:**
  - the Phase 1 corpus (D-070);
  - Gāndhārī, Sanskrit-Āgama and Mahāyāna coverage beyond the inventory;
  - owner decisions OQ-40–OQ-44 (OQ-13 was resolved afterwards by D-097, as the target MVP scope only; each dataset still needs its rights record and authorizations before import).

### M03 — Domain and data model design · P1
- **Scope:** the conceptual and logical domain model:
  - traditions, branches, canons, collections, works;
  - text versions and revisions, witnesses;
  - persons and attributions, dating hypotheses and the historical date model;
  - reference schemes, segments, stable identifiers, work loci, ranges, versification mapping, alignment;
  - provenance and rights;
  - localized metadata;
  - relationships, evidence, epistemic categories, AI results;
  - **textual history** (D-063): physical witnesses, transcriptions with physical locators and coverage, textual traditions, variation units and variants, and attestations with the five statuses, each backed by verifiable evidence (D-072);
  - parallel discourses, modeled from the actual source formats without assuming shared or separate Work identity (D-071, OQ-35), and token-level alignment links (TRA-03, D-073);
  - embedding configurations, jobs;
  - module ownership.
- **Dependencies:** M01, M02 (samples and structures of the proposed corpus).
- **Outputs:** `docs/DOMAIN_MODEL.md` (aggregates, entities, value objects, invariants, identifier formats, conceptual ER diagram; delivered as `architecture/DOMAIN_MODEL.md` with five companion designs, see the M03 status below) and worked sample records for each initial work.
- **Acceptance:**
  1. Every structural pattern in the corpus can be expressed.
  2. The Phase 3 foundations (RA-10) are present.
  3. Every glossary concept is mapped or deliberately excluded.
  4. The owner approves.
- **Verification:** a walkthrough of journeys J-02–J-08, J-14, J-16, J-19, J-21 and J-22 against the model.
- **Resolves:** OQ-06–OQ-12, OQ-16, OQ-17, OQ-25 (model part), OQ-30 (model part), OQ-35, OQ-36 (model part).
- **Requirements:** TXH-01, TXH-02, TXH-07, TRA-03 and TRA-04 (model), LIB-16 (model), LIB-20, RA-10.
- **M03 status (2026-10-23): Prompt 03A delivered; revised after the owner decision "Simplify the Monolith"; final sign-off pending.**
  - **Outputs** (in `docs/architecture/`, replacing the planned single `docs/DOMAIN_MODEL.md`): [DOMAIN_MODEL](architecture/DOMAIN_MODEL.md) (concepts, aggregates, invariants, ER diagrams, scenarios A–F, worked samples, journey walkthrough, glossary coverage), [ONION_CQRS_MODULES](architecture/ONION_CQRS_MODULES.md), [PERSISTENCE_DESIGN](architecture/PERSISTENCE_DESIGN.md), [TEXT_STORAGE_STRATEGY](architecture/TEXT_STORAGE_STRATEGY.md), [PROVENANCE_AND_RIGHTS](architecture/PROVENANCE_AND_RIGHTS.md), [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md).
  - **Owner decisions recorded:** D-077–D-084 (module rules, Onion layers, CQRS and Mediator scope, EF Core Code First with Npgsql, migrations separate from ingestion, Docker deployment, rights model).
  - **Owner simplification (D-085–D-097):** five production projects, logical modules, one database and one DbContext, simple module communication, text for ordinary segments, simple Docker, final review decisions; OQ-13, OQ-45, OQ-46 and OQ-47 resolved. R-20, R-21, R-22, R-26, R-28 and R-29 superseded.
  - **Recommendations awaiting sign-off:** R-23, R-24, R-25 (with D-095), R-27, R-30, R-31–R-39. **Open:** OQ-48–OQ-50, OQ-52, OQ-53.
  - **Acceptance check:** (1) the Gospel verse, saying, Pali paragraph and Taishō line structures are expressible (DOMAIN_MODEL §9–§10); (2) RA-10 foundations are present (citations, epistemic categories, provenance, language metadata); (3) every glossary concept is mapped or deliberately excluded (DOMAIN_MODEL §12); (4) **owner approval: pending**.
  - **Verification run:** the journey walkthrough (DOMAIN_MODEL §11) and the six M02 scenarios (§9). No code, migrations, databases, importers or containers were created.
  - **Reconciliation note (2026-10-25):** the status overview (§2) and the README mark M03 complete, because the owner approved the simplified foundation in the M04A brief. The recommendations listed above are still unapproved in [DECISIONS §2](DECISIONS.md#2-provisional-recommendations-not-approved), and acceptance criterion 4 above still reads *pending*. Whether that approval also signs off those recommendations is for the owner to confirm.
  - **Navigation note (2026-11-06):** the M03 sign-off question above is listed as discrepancy 1 in [STATUS §5](STATUS.md#5-known-discrepancies-between-documents). The root README no longer restates milestone status. This note approves nothing: acceptance criterion 4 and the recommendations listed above stay as recorded, and the recommendations remain unapproved in [DECISIONS §2.1](DECISIONS.md#21-provisional-recommendations-not-approved).

### M04 — Technical architecture · P1
- **Scope:**
  - .NET version, Blazor hosting model, solution and module layout, layer rules, custom Mediator design;
  - API conventions and contract sharing, data access and migrations, background job mechanism, file store abstraction;
  - search strategy abstractions, AI ports and runtime topology;
  - localization and culture persistence, configuration and secrets, Docker Compose topology (including GPU);
  - security baseline (admin exposure), logging and health checks, URL scheme, verification approach;
  - architectural provisions for word-level translation analysis (TRA-03, TRA-04). The functionality itself is built later (D-073).
- **Already settled by the owner:** EF Core Code First with Npgsql (D-081, adopting R-04), the migration principles (D-082, D-083), the Mediator scope (D-080), and the simplified architecture of "Simplify the Monolith": **exactly five production projects** (D-085), logical modules (D-086), Onion between the projects (D-087), CQRS without per-entity repositories (D-088), one database and one DbContext (D-089), simple module communication (D-090), simple Docker with migrations from the backend image (D-092) and the final review decisions (D-093). M04 builds on the documents in `docs/architecture/` instead of repeating them, and adds no projects.
- **Dependencies:** M03 (may overlap).
- **M04A (2026-10-23): delivered.** [M04_IMPLEMENTATION_BLUEPRINT](architecture/M04_IMPLEMENTATION_BLUEPRINT.md) covers the solution layout, project references, Blazor WebAssembly served by the Api, contracts shared as linked source files, DI and Mediator, `AppDbContext` and the migration workflow, Compose services, the first vertical slice and its acceptance criteria. Choices made there: .NET 10 (R-01), hosting (OQ-02), contracts (OQ-03), key types (OQ-48 default). The owner answered OQ-52 and OQ-53 in the M04A brief.
- **M04B (blueprint implementation, one step at a time; the owner approved the blueprint as the implementation baseline):**
  - **Step 1 (2026-10-23, Prompt 04B): delivered.** `ReligionTexts.sln` with exactly five production projects and the §3 references, `Directory.Build.props`, central package management with pinned versions, the `dotnet-ef` tool manifest, `.gitattributes`, `nuget.config`, and backend and frontend `README.md` + `CLAUDE.md`. Verified: restore, build (0 warnings), package and vulnerability checks, Api startup, WebAssembly boot.
  - **Step 2 (2026-10-24): delivered.** Custom Mediator in `Application/Common/Mediator` (scoped, one handler per request, cached typed invokers), `AddApplication()` with the startup handler check, `NotFoundException` and `DomainRuleException`; registered in the Api. Verified: build (0 warnings), Api startup, and a throwaway dispatch harness outside the repository.
  - **Step 3 (2026-10-25): delivered.** The domain subset of blueprint §10 in `ReligionTexts.Domain` (`Common`, `Sources`, `Library`, `Corpus`), with factories, private setters, UUIDv7 keys for aggregate roots and `bigint` keys assigned on save for divisions and segments, the revision lifecycle (*importing* → *validated* → *published*) and `DomainInvariantException`. Verified: Domain and solution builds (0 warnings), no project or package references in Domain, package and vulnerability checks, and a static review of the invariants. No unit tests (D-019); runtime behaviour is first exercised in steps 5 and 8. Guarantees that need the database or the publication workflow, and the step 4–5 follow-ups, are listed in [blueprint §12.1](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#121-implementation-notes).
  - **Steps 4–8 (2026-10-26, Bridge run 20261026-001, real-text scope of OD-RT): delivered.**
    - `AppDbContext` and the reviewed migration `InitialSlice`: 15 tables, with database triggers and keys for publication and immutability.
    - Sources, rights (R-35) and import-run records.
    - The `acquire`, `import`, `rights revoke` and `migrate` CLI verbs.
    - A read-only API with Problem Details, health and readiness.
    - Docker Compose under `backend/` (`postgres:18` pinned, loopback only).
    - The Blazor/MudBlazor Library and Reader in en/uk/ru.
    - `scripts/smoke.ps1`.

    Verified:
    - build;
    - migration on a fresh disposable database;
    - import, repeat import, failure, lock and tamper handling;
    - database constraint and rights-denial checks;
    - restart persistence;
    - character-for-character fidelity of all 879 verses against the acquired file;
    - 44 real-browser checks.

    Details and limits are in [blueprint §12.1 and §14](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#14-real-text-slice-od-rt-d-102-d-103). This does not complete M04 or start another milestone.
  - **Database and deployment decisions (2026-10-25): recorded, documentation only.** D-098–D-101 are in [DECISIONS](DECISIONS.md). The step-6 follow-ups (files under `backend/`, PostgreSQL image, OQ-54) are listed in [blueprint §12.1](architecture/M04_IMPLEMENTATION_BLUEPRINT.md#121-implementation-notes). No database, container or file was created.
- **Outputs:** `docs/ARCHITECTURE.md` (not created under that name: the architecture records and designs are in `docs/architecture/`; see the [documentation map](README.md#23-architecture-designs-9-files)) and decision entries that approve or reject R-01–R-03, R-05, R-12, R-13, R-16 and R-31–R-37; answers to OQ-02, OQ-03, OQ-48, OQ-50, OQ-52 (approach) and OQ-53. *The M04A blueprint covers the first slice; the remaining M04 topics (background jobs, file store, search and AI ports, security baseline) are completed when the milestones that need them begin (D-093).* Optional throwaway spikes, only with owner approval, for risky points: culture switching in WebAssembly, pgvector image on Docker Desktop, GPU passthrough.
- **Acceptance:** every decision M05–M08 needs is recorded and approved.
- **Verification:** owner review; spike results recorded, if any were run.
- **Resolves:** OQ-01–OQ-06, OQ-19, OQ-25, OQ-28 (target hardware), OQ-29 (topology). Also defines how multi-user readiness is achieved (INF-18, D-054).

### M05 — UI prototype (Modern Academic, multilingual) · P1
- **Scope:** the frontend project `ReligionTexts.Web` (one of the five projects, D-085) in its final structure (from M04), with its own `README.md` and `CLAUDE.md`. It covers the theme (light and dark tokens), fonts, shell, home, tradition page, reader layout with research panel, settings, state panels, responsive layouts, and **en/uk/ru** with a selector, persistence and browser detection. Demonstration data is isolated in a clearly named demo provider, labeled in the UI, and disabled in M09 (INT-03). **This is the first functional UI implementation, so language switching and localized UI elements are mandatory here and are not postponed to M09 (D-055).** Editorial drafts may appear, visibly marked as drafts (D-051).
- **Dependencies:** M04; [UI_UX_GUIDELINES](UI_UX_GUIDELINES.md).
- **Outputs:** a runnable prototype; screenshots (3 languages × 2 themes × 3 widths); terminology review list; decisions on fonts, icons and script handling.
- **Acceptance:**
  1. The review checklist in UI_UX_GUIDELINES §1 passes.
  2. No hardcoded UI strings remain.
  3. Language and theme persist across refreshes and sessions.
  4. Layouts work at 360, 768, 1280 and 1920 px.
  5. Polytonic Greek, Coptic, Classical Chinese and an RTL sample, for example pointed Hebrew, render correctly. Only authentic excerpts with recorded provenance are used.
  6. The home page shows Christianity and Buddhism (D-067). The reader layout includes the *Witnesses* and *Parallels* sections and the fragmentary transcription markings (§12.7–§12.9 of the UI guidelines), with labeled demonstration data.
  7. The keyboard and contrast checks pass.

  *Numbering note (2026-11-09):* until this date the list had two items numbered 6. The M05 records cite the first item 6 as **6a** (the home page) and **6b** (the reader layout and markings), and this item as **7**. The renumbering only removes the duplicate; the criteria are unchanged.
- **Verification:** build and run; journeys J-01, J-03 (layout), J-11, J-15, J-18; automated accessibility scan.
- **Resolves:** OQ-21–OQ-24.
- **Requirements:** UX-01–UX-16, L10N-01–L10N-07, L10N-10, L10N-11.
- **Status:** accepted as complete within the approved prototype scope on 2026-11-05 ([M05_FINAL_REVIEW](M05_FINAL_REVIEW.md)); the limits and follow-ups that remain are in [STATUS](STATUS.md#3-m05-limits-that-stay-in-force). The record of each stage and task is [M05_PROGRESS](M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps).

### M06 — Project bootstrap · P1
- **Scope:**
  - **Backend:** the **five-project solution** (D-085): `ReligionTexts.Domain`, `.Application`, `.Infrastructure` and `.Api`, next to `ReligionTexts.Web` from M05. Area folders only where the first slice needs them (D-086, D-093); the custom Mediator in Application; DI, API host, OpenAPI, health checks, configuration validation, logging; the Api's local-only `migrate` verb. Backend `README.md` and `CLAUDE.md`.
  - **Environment:** Docker Compose (`postgres` holding the dedicated ReligionTexts database, D-098, with its image chosen in OQ-54; the backend image as `api` and as the one-off `migrate`; web as decided in M04), `.env.example`, frontend↔API wiring (D-092). The Compose configuration lives under `backend/` (D-098).
  - **Repository:** work in the official repository (D-048, already set up in Prompt 01A). Extend `.gitignore` as needed. **[Recommended]** Add `.gitattributes` to normalize line endings, since container scripts need LF.
- **Dependencies:** M04, M05.
- **Outputs:** a running stack; backend docs; the current state updated in [STATUS](STATUS.md), which the root README links to.
- **Acceptance:**
  1. After the explicit migration step (D-092, OQ-50), `docker compose up` brings all services up healthy, and readiness includes the database and pending migrations.
  2. A sample query is dispatched end to end through the custom Mediator.
  3. Exactly five production projects (D-085); no MediatR; no unit-test projects.
  4. The frontend loads in all three languages.
- **Verification:** build, compose up, health endpoints, HTTP smoke calls, frontend load.
- **Requirements:** INF-01–INF-12, INF-14, INF-15, INF-17, INF-18, SEC-02.
- **Status:** accepted as complete by the owner on 2026-11-09 within the reviewed local-prototype scope. The acceptance is recorded at the top of [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md); its limits remain in force.
  - The implementation and its isolated verification were delivered on 2026-11-08 (Bridge run 20261107-001).
  - The final independent review of 2026-11-08 found no mandatory technical blocker and recommended accepting M06 as a local prototype, with limits.
  - The changes were deployed to the local stack and checked there on 2026-11-09 (Bridge run 20261109-002).
  - Evidence and open items: [M06_ACCEPTANCE_REPORT](M06_ACCEPTANCE_REPORT.md).
  - The current state: [STATUS](STATUS.md#1-milestones).

### M07 — Database foundation · P1
- **Scope:** migrations for the tables the first vertical slice needs (DOMAIN_MODEL §5.8, D-093): catalogue, text versions and segments, references, provenance and rights, dating, localized metadata. The job table arrives with the M08 imports. Extensions are enabled by the migration that first uses them (`pg_trgm` in M10); their availability in the image is checked in M06. The application database does not need `vector` (D-099); embeddings belong to local AI processing (D-100, OQ-55). Seed the traditions with owner-approved editorial descriptions, labeled *editorial*; read APIs for traditions and works.
- **Dependencies:** M03, M06.
- **Acceptance:**
  1. Migrations apply to an empty database and on top of the previous version.
  2. `pg_trgm` and `btree_gist` are confirmed available in the database image. Each is enabled by the migration that first uses it, so DATA-03 is completed in M10 (D-093). *Revised 2026-10-25:* `vector` was dropped from this check because the application database does not need it (D-099). DATA-02 belongs to the storage of local AI processing (OQ-55, M11).
  3. The M03 sample records of the first vertical slice can be stored.
  4. The seed data carries provenance or *editorial* markers.
- **Verification:** apply migrations, inspect the schema, API smoke checks.
- **Requirements:** DATA-01–DATA-08, DATA-10, DATA-12, LIB-01, LIB-02, LIB-19 (seeded editorial content is reviewed and marked).
- **Progress (2026-11-09):** block M07-A, approved by the owner on 2026-11-09 (Bridge run 20261109-004), is implemented and verified in isolation: traditions, their names and work–tradition associations, recorded from a curated file with *editorial* origin and the owner approval as decision reference; `GET /api/traditions`, `GET /api/traditions/{key}`, `GET /api/works/{key}`; the UI reads them instead of its mapping. Its independent review is pending, and it is neither deployed nor committed. It does not complete M07: the tradition descriptions are not seeded (the introductions stay unapproved UI drafts, D-051), and collections, classification schemes, bibliography, datings and references remain. Record: [M07_PROGRESS](M07_PROGRESS.md).
- **Progress (2026-11-10):**
  - The independent review found one defect (R1), which task 002 corrected. The re-review closed it and recommended acceptance.
  - **The owner accepted block M07-A on 2026-11-10.** That accepts the reviewed implementation block, not the milestone: acceptance criteria 1, 3 and 4 above still need the remaining M07 work.
  - M07-A is not deployed and not committed. A deployment runbook for the owner's review is in [M07A_DEPLOYMENT_PLAN](M07A_DEPLOYMENT_PLAN.md), corrected in task 004. Running it needs the owner's authorization, which the acceptance does not give; the plan proposes one combined authorization for the local rollout, without any database restore, with commit and push selectable separately.
- **Progress (2026-11-12):** the owner authorized the local rollout (run 20261110-001). After a one-argument Windows erratum to the plan, task 002 ran it:
  - M07-A is deployed to the local stack: the migration `CatalogueTraditions`, 2 traditions with 6 names, 1 association, and the M07-A image.
  - The original data is unchanged. The worker's checks passed: smoke 42/42 and the browser in en, uk and ru.
  - Not committed or pushed. M07 is not complete.
  - Record: [M07_PROGRESS](M07_PROGRESS.md#authorized-rollout-run-20261110-001-task-002-deployed-2026-11-12).
- **Progress (2026-11-13):**
  - *Correction:* after the owner's publication authorization of 2026-11-12, M07-A was committed and pushed as `d5625650` on `main`. The "not committed" lines above keep the wording of their dates.
  - Blocks **M07-B** (collections) and **M07-C** (reference schemes and segment locators), approved by the owner on 2026-11-12 (Bridge run 20261112-001), are implemented and verified in isolation, ready for independent review. Not reviewed, deployed or committed.
  - Toward acceptance 1, their migrations `CatalogueCollections` and `CatalogueReferenceSchemes` apply to an empty database, to a restored copy of the M07-A database, and in two steps through the intermediate state.
  - M07 is not complete: dating, classification schemes, bibliography, approved descriptions and the remaining DOMAIN_MODEL §5.8 tables remain. Record: [M07BC_DESIGN_VERIFICATION](M07BC_DESIGN_VERIFICATION.md).
  - *Later on 2026-11-13 (run 20261113-002):* after the independent review, the owner accepted M07-B and M07-C, and they were deployed to the local stack from [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md). On the live database, `CatalogueCollections` and `CatalogueReferenceSchemes` apply on top of `CatalogueTraditions` (acceptance 1). They are not committed; publication follows the coordinator's rollout review. M07-D onward are not started. Record: [M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002).
- **Progress (2026-11-14):**
  - M07-A, M07-B and M07-C are published (`8d33e2d4` on `main`).
  - Block **M07-D** (bibliographic references, their verification levels V, VA and RS, and citations to places in them), approved by the owner on 2026-11-14 (Bridge run 20261114-001), is implemented and verified in isolation, ready for independent review. Not reviewed, deployed or committed.
  - Toward acceptance 1, its migration `BibliographicReferences` applies to an empty database and on top of a restored copy of the live M07-B/C database.
  - M07-D was independently reviewed on 2026-11-14 without blocking findings; that review is not an acceptance.
  - Block **M07-E** (historical dates in astronomical years with precision, circa and the source's expression; work dating hypotheses with their own verification level and ordered citations; only V and VA claims served), approved by the owner on 2026-11-14 (Bridge run 20261114-002), is implemented on top of M07-D and verified in isolation, ready for independent review. Not reviewed, deployed or committed. Its curated record is empty: the research gives John's composition only at level RS, without a citable reference.
  - Toward acceptance 1, its migration `WorkDatingHypotheses` applies to an empty database and on top of a restored copy of the live M07-B/C database upgraded to M07-D.
  - M07 is not complete: approved editorial texts (M07-F), dating subjects other than works (collections, witnesses, publications), classification schemes and the remaining DOMAIN_MODEL §5.8 tables remain. Records: [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md), [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md).
  - *Correction (run 20261114-003):* the line above overstated what remains. DOMAIN_MODEL §5.8 gives M07 `DatingHypothesis` for works only (witnesses are M08), and "classification schemes" come only from the M07-A goal's exclusion list, not from this milestone's scope or §5.8 (classification is M12). The facts for M07's final verification are in [M07F_DESIGN_VERIFICATION §6](M07F_DESIGN_VERIFICATION.md#6-limits-and-what-remains).
  - M07-E was independently reviewed on 2026-11-14 without blocking findings; that review is not an acceptance.
  - Block **M07-F** (editorial texts of traditions: drafts and reviewed texts with review evidence, revisions, AI flag, basis and ordered citations; a read route that serves only reviewed texts, with an honest language fallback), approved by the owner on 2026-11-14 as an implementation, not as a wording (Bridge run 20261114-003), is implemented on top of M07-D/E and verified in isolation, ready for independent review. Not reviewed, deployed or committed. **No description is approved:** the curated record holds the six M05 introductions as drafts, and their review is prepared for the owner in [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md). Acceptance 4 depends on that decision.
  - Toward acceptance 1, its migration `TraditionEditorialTexts` applies to an empty database and on top of a restored copy of the live M07-B/C database upgraded through M07-D and M07-E.
  - M07 is not complete. Its final integrated verification and the owner's acceptance remain. Open points: the owner's decisions on the drafts, acceptance 3 (the M03 samples), and whether M07's acceptance needs any table that PERSISTENCE_DESIGN marks "M07" beyond §5.8. Record: [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md).
  - *Correction (run 20261114-004):* "Acceptance 4 depends on that decision" above joins two things. Acceptance 4 (provenance or *editorial* markers) is checked technically and passes without any wording approval; the owner-approved descriptions are a separate obligation of M07's scope ("Seed the traditions with owner-approved editorial descriptions"), pending the owner.
  - M07-F was independently reviewed on 2026-11-14 without blocking findings; that review is not an acceptance.
  - **Final integrated verification (run 20261114-004), ready for the owner's review:** a combined D/E/F upgrade of a restored live copy and the empty-database path pass with the corrected candidate `verify-m07g-20261114` (the F command now enforces the documented higher-revision rule). Acceptance 1 and 2 pass; 4 passes technically; 3 has one gap: the M03 sample date of the Synodal translation (1876, RS) cannot be stored, because no table holds publication dates. The owner decides whether a small M07 addition stores it or it is deferred under D-093, decides on the six drafts, and accepts M07 or not. A combined rollout runbook is prepared, not executed ([M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md)). **M07 is not accepted or complete.** Record: [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md).
  - **Remaining work (run 20261115-001, 2026-11-15), ready for the owner's review:** the M03 sample date of the Synodal translation (1876, RS) is stored as a publication date claim whose evidence is the eBible catalogue's own metadata (`swordName` `russyn1876eb`); being RS, it is never displayed, and no route reads it. The home cards and the tradition page show a reviewed description, a labelled draft only when the API says none is reviewed, or an error with *Retry* when the request fails. With the candidate `verify-m07h-20261115`, acceptance 1, 2 and 3 pass and 4 passes technically; no M07 technical gap is known to remain. The owner-approved descriptions are pending: the six drafts are unapproved, and the owner's Russian packet lists the exact decisions. **M07 is not accepted**; nothing was deployed or committed. Records: [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md), [M07DEF_ROLLOUT_RUNBOOK](M07DEF_ROLLOUT_RUNBOOK.md), [M07_PROGRESS §12](M07_PROGRESS.md#12-m07-remaining-work-and-owner-packet-run-20261115-001-2026-11-15).
  - **Accepted by the owner (2026-11-15, [D-104](DECISIONS.md#d-104)):** after the preview of the final candidate, the owner wrote «Окей, я всё подтверждаю и утверждаю, что дальше?», accepting M07 and approving the six r1 descriptions as written (en/uk/ru). With that, the scope item "Seed the traditions with owner-approved editorial descriptions, labeled *editorial*" is met. Run 20261115-002 recorded the approval: the six texts are reviewed in the curated file, wording unchanged. It also verified the new candidate `verify-m07i-20261115` in isolation. Deployment, commit and push are pending, each with its own authorization. Record: [M07_ACCEPTANCE_REPORT §4.1](M07_ACCEPTANCE_REPORT.md#41-approved-descriptions-candidate-i-run-20261115-002), [M07_PROGRESS §13](M07_PROGRESS.md#13-owner-acceptance-and-approved-descriptions-run-20261115-002-2026-11-15).
  - **Released (2026-11-15, [D-105](DECISIONS.md#d-105)):** on the owner's instruction «Всё, отлично. Завершаем 07, выпускай, делай commit push и после этого переходим к M08.», run 20261115-003 deployed candidate I to the local stack from the runbook: a fresh backup with an isolated rehearsal, then the four migrations, the curated records with the six descriptions as reviewed, and recreating only the API (readiness unavailable for at most 2.54 s; PostgreSQL not restarted). It then committed and pushed the M07 work to `origin/main`. Live checks: smoke 66/66, bibliography 30/30, dates 46/46, descriptions 61/61, browser 241/241 and introductions 280/280; the 879 verses and locators unchanged. Record: [M07_ACCEPTANCE_REPORT §4.2](M07_ACCEPTANCE_REPORT.md#42-release-local-rollout-commit-and-push-run-20261115-003), [M07DEF_ROLLOUT_RUNBOOK §8](M07DEF_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-15-bridge-run-20261115-003), [M07_PROGRESS §14](M07_PROGRESS.md#14-release-local-rollout-commit-and-push-run-20261115-003-2026-11-15). **M07 is complete.** M08 is next, after a discussion in separate sessions ([M08_HANDOFF](M08_HANDOFF.md)).

### M08 — Text import pipeline and initial corpus · P1
- **Acceptance:** owner accepted on 2026-11-22 ([D-113](DECISIONS.md#d-113)); reviewed scope and deferrals preserved. Released on 2026-11-22 ([D-114](DECISIONS.md#d-114)); until then, release pending.
- **D-111 scope update (2026-11-20):** source-attested parallels are deferred to the dedicated M11–M12 block, not counted as implemented and no longer a blocker for M08. Earlier dated status/acceptance entries describe the earlier scope. Other corpus, manuscript metadata/physical locator, backup and release decisions remain unchanged.
- **Scope:** source registry and rights evaluations; file store with hashes; the import adapter contract and adapters for the initial corpus; validation and reports; durable import jobs (retries, recovery); segmentation and reference schemes; reference-based alignment; character counts; curated metadata import; **witness transcriptions with physical locators, lacunae and coverage (IMP-11)**; **attestation data**; passage references and provenance for the later Text relationships block (source-attested parallels move to M11–M12 under D-111); a local-only admin CLI or endpoints; a backup and restore procedure.
- **Dependencies:** M02, M07.
- **Acceptance:**
  1. The initial corpus is imported end to end, with provenance and licenses.
  2. A text without a rights evaluation is refused.
  3. Re-importing is idempotent and identifiers stay stable.
  4. A restart during an import is recovered.
  5. Stored file hashes verify.
  6. Backup and restore have been run once.
- **Verification:** run the imports; restart mid-import; re-import; SQL spot checks; automated API smoke checks of works, versions and segments. Integration tests where data-integrity risk justifies them (D-050), for example idempotent re-import, stable identifiers, hashing, alignment, and preserved lacuna and coverage markup.
- **Requirements:** IMP-01–IMP-11, LIB-03–LIB-17, LIB-20, TXH-02, TXH-04, TXH-07, INT-02, INT-08, DATA-05, DATA-09, SEC-01, SEC-05.
- **Progress:**
  - **First increment implemented and tested in isolation, awaiting review (2026-11-16, Bridge run 20261116-001):** the first corpus batch ([M08_FIRST_BATCH](M08_FIRST_BATCH.md)) and durable, idempotent, recoverable imports with held revisions ([M08_DESIGN_VERIFICATION](M08_DESIGN_VERIFICATION.md)). Criteria 3 (idempotent re-import, stable identifiers), 4 (restart during an import recovered) and 5 (stored file hashes verify) were verified in isolation; criterion 1 waits for the owner's dataset authorizations ([M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md)); criterion 6 is not part of this increment. Not deployed, not committed.
  - **Reworked after the independent review REVIEW-001 (2026-11-16, task 002), awaiting independent review:** locators recorded in the publication's transaction; adapter `ebible-usfx` version 2 (paragraph starts as segment markup, migration `20261116151720_SegmentMarkup`) for Mark and Matthew; curated records and pending profiles for `engwebp` and `ukr1871` without authorization; the lost commit response and the hosted worker as the Compose `api` service verified in isolation ([M08_DESIGN_VERIFICATION §5](M08_DESIGN_VERIFICATION.md#5-rework-after-the-independent-review-task-002)). Not deployed, not committed.
  - **Second increment implemented and verified in isolation, awaiting the owner's review (2026-11-17, Bridge run 20261116-002, D-106):** the first real batch (4 works, 6 versions) imported end to end in isolated copies, with adapter `ebible-usfx` 3, character counts (`rt-chars` v1) and reference-based alignment (`rt-align-ref` v1) ([M08_PROGRESS §2](M08_PROGRESS.md#2-second-increment-the-first-real-batch-counts-and-alignment-run-20261116-002)). Criterion 1 is met for the D-106 Christian batch in isolation only; the Buddhist corpus waits for the owner's choice of source; criterion 6 is not addressed.
  - **Task 002 of that run, implemented and verified in isolation, awaiting the owner's review (2026-11-17, D-107):** the Dhammapada from VRI's Pali XML and Project Gutenberg eBook #2017 (local storage and private reading only), with adapters `vri-cst` 1 and `gutenberg-text` 1, division titles and closing lines, locator method `VerseNumber` and the research panel's alignment states ([M08_PROGRESS §2.4](M08_PROGRESS.md#24-task-002-the-buddhist-corpus-and-the-research-panel-2026-11-17), [M08_DESIGN_VERIFICATION §7](M08_DESIGN_VERIFICATION.md#7-the-buddhist-corpus-and-the-research-panel-run-20261116-002-task-002)). For criterion 1, the eight entries authorized by D-106 and D-107 are imported in isolation; the rest of the initial corpus waits for owner decisions, and nothing is on live. Not deployed, not committed.
  - **Released (2026-11-22, Bridge run 20261122-002, [D-114](DECISIONS.md#d-114)):** under the owner's instruction to finish M08 with its commit and push, the rehearsed runbook was executed on live from frozen command blocks. Build 3 now serves the restored 12-version package. The API was down 20.2 s. Every gate passed: smoke 66/66, 12/12 versions equal to the package and the accepted preview, UI 49/49, and the backup after the release verified. The M07 database is kept as `religiontexts_m07_20261122` for rollback. The M08 work is committed and pushed to `origin/main` ([M08_ROLLOUT_RUNBOOK §8](M08_ROLLOUT_RUNBOOK.md#8-execution-record-2026-11-22-bridge-run-20261122-002)).
  - **Release prepared after the owner's acceptance, not executed (2026-11-22, Bridge run 20261122-001):** the two operational follow-ups resolved in isolation (an order- and locale-independent release package check; the auxiliary restore API 18631 started and verified); the whole runbook, R-SWITCH and R-DB rehearsed on stand-ins ([M08_ROLLOUT_RUNBOOK §3.1](M08_ROLLOUT_RUNBOOK.md#31-rehearsal-record-2026-11-22-bridge-run-20261122-001-isolated-not-live)). The rollout, and commit and push, each need their own authorization.
  - **Reworked after Codex REVIEW-001, ready for review, not accepted (2026-11-21, Bridge run 20261121-001):** both review findings fixed (backup self-test quoting; the witness API's identity basis attributed to the registration), build 3 on the owner preview http://127.0.0.1:18630, and a runbook that restores a pinned release package without downloading ([M08_ACCEPTANCE_REPORT §7](M08_ACCEPTANCE_REPORT.md#7-rework-after-codex-review-001-bridge-run-20261121-001)).
  - **Final acceptance candidate, ready for review, not accepted (2026-11-21, Bridge run 20261120-004, [D-112](DECISIONS.md#d-112)):** the 12-version release scope as one source of truth; manuscript records (holdings and production date claims, cited; LIB-11); the `russyn` PrivateReading restatement under D-106; backup scripts version 1; one final image verified on the upgrade from live M07, the fresh path, a real backup and restore, negatives, recovery and the UI. Criteria 1–6 pass (1 for the agreed scope); physical locators and parallels (D-111) are agreed deferrals ([M08_ACCEPTANCE_REPORT](M08_ACCEPTANCE_REPORT.md), [M08_ROLLOUT_RUNBOOK](M08_ROLLOUT_RUNBOOK.md), not executed). Acceptance, rollout, commit and push are the owner's.
  - **Release scope proposed; backup and restore run once (2026-11-20, Bridge run 20261120-003):** after the witness transcriptions of runs 20261120-001 and 20261120-002 (D-108, D-109; [M08_PROGRESS §3](M08_PROGRESS.md#3-third-increment-witness-transcriptions-the-cntr-pilot-run-20261120-001)), 12 versions of 5 works (8 editions and translations, 4 witness transcriptions of John) are proposed to the owner as the release scope, not approved. Criterion 6 was run once in isolation: a backup of the candidate, restored into a new empty target and verified (PASS). Criterion 1 stays not met as specified: the rest of the initial corpus, source-attested parallels, manuscript records and physical locators are not implemented, each with a proposal ([M08_DESIGN_VERIFICATION §10.4](M08_DESIGN_VERIFICATION.md#104-m08-acceptance-matrix-after-run-20261120-003)). No code change; not deployed, not committed.

### M09 — Initial multilingual library UI (first UI release on real data) · P1
#### Owner's reader and language requirements (2026-11-22; planned, not implemented)

These requirements belong to M09 and do not expand M08 acceptance or start implementation. Source: the owner's four-point request in the review chat on 2026-11-22.

1. **Initial language selection.** The owner requests an automatic initial language and asks whether IP-based selection is possible. Evaluate IP-derived country as a hint, including VPNs, multilingual countries, unsupported languages and localhost/private addresses. The final precedence is still a proposal: saved explicit choice > supported browser language > optional IP-derived hint > default language. Do not record this proposed precedence or a geolocation provider as owner-approved. Manual language switching must remain available and a saved choice must not be overwritten by automatic detection. Verify first visit, returning visit, unsupported language and unavailable location. Keep UI language and preferred text language distinct.
2. **Preferred-language versions first.** On tradition pages (including `/traditions/christianity`), show text versions in the selected language before other versions; with Russian selected, Synodal versions precede English/Ukrainian versions. Retain access to other languages and a stable order within each group. Apply within each work where the catalogue groups versions by work. Proposed resolution of the existing two language settings: explicitly selected preferred text language takes precedence, otherwise use UI language; confirm this detail in M09 UI review. Verify Russian, Ukrainian and English and the no-matching-version case.
3. **Reader selection cursor.** Hovering a selectable verse/text target shows a pointer indicating selection, rather than an I-beam. Clicking selects the passage and opens/updates Research; the text remains read-only. Preserve text selection/copying and keyboard access, and do not override the cursor of actual editable controls or unrelated links.
4. **Research panel order and initial expansion.** Show sections in this exact order: **Parallels → Translations → Textual witnesses → Original text**. All four are expanded by default, including when a new passage is opened; no exclusive accordion that closes other sections. Missing data gets an explicit unavailable state inside the expanded section. This approves the section order/default expansion only: actual parallel discovery and the detailed relationships experience remain in M11–M12 under D-110/D-111. It does not approve the entire UI design.

**Version order (owner decision, 2026-11-25; settles item 2).** Within each work, editions in the preferred language of texts come first: the explicitly selected one, otherwise the UI language. The remaining editions follow grouped by language in exactly the order of the interface language selector, read from the one ordered list that selector uses, so a later reordering of that list changes both; no second hard-coded list and no special English priority. Within a language the existing stable order is kept. Languages the selector does not list follow the listed ones in a stable order, unless explicitly preferred. Every available edition stays accessible. The same order applies to the reader's version selector. The selector's current visible order (English, Українська, Русский) is unchanged.

**Translations panel (owner requirement, 2026-11-25).** For every available reference-aligned translation, display the source (the translation or edition name), the full text of the corresponding verse in a smaller, readable font, and a separate link labeled `Link` that opens that exact verse in the corresponding version. Display the text inline, without requiring link activation. Give the source, verse text and link visibly distinct styles. Verify that the verse is complete, the three elements are distinguishable, and the link opens the target version with the correct verse selected.

**M09 acceptance addition:** demonstrate all four items on real data; review the initial-language policy and the two language settings with the owner; verify section order and expansion in en/uk/ru, mouse and keyboard selection, copyability, and empty states. IP detection must not be presented as reliable language identification or as already implemented.
- **Accepted and released (2026-11-26):**
  - **Accepted** in the verified scope ([D-115](DECISIONS.md#d-115)): the five stages, the reviewed ru/uk wording and the initial UI language policy (a saved explicit choice, then the first supported browser language, then English; no IP lookup). The preferred language of texts stays a separate setting.
  - **Released** under the owner's authorization ([D-116](DECISIONS.md#d-116)), Bridge run 20261124-002, task 006: the exact accepted image `sha256:bd1c6013…` promoted by ID (`religiontexts-api:m09-20261126` = `local`), image only: no migration, database, store or configuration change; the live database fingerprint is unchanged. Committed and pushed normally to `origin/main`. Procedure, gates and rollback: [M09_RELEASE_RUNBOOK](M09_RELEASE_RUNBOOK.md).
  - The stage entries below keep the state each stage had when it was delivered ("not accepted", "not committed or deployed" and "not decided" are their state at that time).
- **Stage 1, implemented, ready for review, not accepted (2026-11-25, Bridge run 20261124-002, task 002):** items 3 and 4 above, in the working tree; not committed or deployed.
  - **Item 3:** pointer cursor; click, tap, Enter or Space selects and opens or updates Research, including the sheet below 1280 px. Text selection and copying are left intact.
  - **Item 4:** the section order and expansion as specified, with a provisional Parallels empty state in en/uk/ru.
  - **Verification:** on an isolated candidate with the restored M08 package (`data/verification/20261124-002/task002/report.md`, gitignored).
  - Items 1–2 were not part of stage 1.
- **Stage 2, implemented, ready for review, not accepted (2026-11-25, Bridge run 20261124-002, task 003):** item 2 with the version-order decision above, and the reader's version selector (RDR-07), in the working tree; not committed or deployed.
  - **Item 2:** tradition, collection and Library lists, the reader's version selector and Translations follow the version order; the interface language selector's list (`Preferences.Cultures`) is its only language order.
  - **Version selector:** in the reader's header, keyboard-accessible, each option with its edition, language and kind. A choice, or a Translations link of a version aligned at this reference, opens the passage the reference alignment gives, with its full deep link. Without one, the reader stays on the passage and says why, in en/uk/ru. An interface language change does not change the opened version.
  - **Verification:** on an isolated candidate with the restored M08 package (`data/verification/20261124-002/task003/report.md`, gitignored).
  - Item 1 is not started. The inline translation text and the styled `Link` of the Translations panel requirement are planned for stage 3.
- **Stages 3 and 4, implemented, ready for review, not accepted (2026-11-25, Bridge run 20261124-002, task 004):** the Translations panel requirement above, Original text, and Textual witnesses on the real CNTR transcriptions, in the working tree on top of stage 2; not committed or deployed.
  - **Translations:** each other reference-aligned version in the stage 2 order, with its title and language, its source and licence (a "Source and licence" disclosure holds the dataset, distributor, terms as published and the terms page), and every mapped passage in full: the verse text exactly as stored in the reading font at a smaller size, then a separate `Link` that opens that exact verse in its version. Each `Link` has an accessible name with the version and reference. A one-to-many mapping shows each mapped passage with its own text and link. Loading, failure with a retry, not found, no alignment and no other version are separate states; an answer for an earlier passage is never shown for the current one.
  - **Original text:** an original-language edition (the catalogue kind Edition) matched by reference is shown the same way, with its source; today only the Dhammapada's VRI Pali edition. Nothing is shown for John: no edition is held, and the manuscript transcriptions are said not to be an edition.
  - **Textual witnesses:** a compact card per witness from `GET /api/works/{work}/witnesses`: siglum, designation, every catalogue dating of the manuscript with its source (different dates are disclosed), the state of the selected passage with an icon and its name, the reading with its marks, and links to the witness details and to the chapter transcription at that verse. A marks legend and the CNTR attribution and licence follow the cards.
  - **Witness pages:** `/witnesses/{key}` gives identity, manuscript dates with citations and verification, the work's dating apart, holdings with shelfmarks as the sources give them, and the transcription's source, licence, anchor, SHA-256 and coverage; `/witnesses/{key}/{work}/{chapter}` gives every verse of a chapter with its state and reading, opening at the selected verse. No physical locator (folio, page, line) is shown: none is recorded.
  - **API:** additive only; the witness passage gives each witness's transcription language.
  - **Verification:** on an isolated candidate with the restored M08 package (`data/verification/20261124-002/task004/report.md`, gitignored).
  - Item 1, search (M10), relationship discovery and AI (M11–M12) and stage 5 are not started.
- **UI review changes and stage 5, implemented, ready for review, not accepted (2026-11-26, Bridge run 20261124-002, task 005):** the owner's four UI review changes of 2026-11-26 and stage 5, in the working tree on top of stages 1–4; not committed or deployed.
  - **Reader width:** the reader page is at most 1600 px wide, with no minimum. From 1280 px the reading column keeps its measure (70 characters of the reading font) and Research, at least 340 px, takes the rest, so most extra width goes to Research.
  - **Navigation:** from 1280 px the main navigation (Home, the traditions, Collections, Library) is in the header right after the wordmark, with the same destinations, order, current state and keyboard access; no column is reserved beside the content and the reader's rail is gone. Below 1280 px the drawer is unchanged.
  - **Explanations:** the paragraphs on method and interpretation moved from the Research sections into popovers opened by a link-styled question beside each section title (for example *How are verses matched?* / *Как сопоставлены стихи?*): hover, keyboard focus, click or tap, Escape (which does not close the research sheet). They never toggle the section; short state messages stay in the section.
  - **Translations actions:** under each inline verse the `Link`, then right after it the *Source and licence* button that expands that translation's details, in one row that wraps on phones.
  - **Item 1 (initial language), as built:** a saved explicit choice, then a supported browser language, then English; never stored automatically; no IP address or location service. The owner's language policy (including any IP hint) is not decided.
  - **Stage 5:** en/uk/ru resources complete (865 keys in 12 sets, none missing or empty; a uk or ru value equal to the English only where listed with a reason, such as licence names); the language of the approval reference is marked (recorded in English) and Pali is labelled *Pali, Latin script*; the version list's accessibility finding (axe `region` while a MudBlazor list is open) is resolved by placing the popover provider inside `<main>`. The seven demonstrations are disabled: no route, no Settings entry, no provider registration, no served sample file; their code stays until the owner decides.
  - **Verification:** on an isolated candidate with the restored M08 package (`data/verification/20261124-002/task005/report.md`, gitignored): the ten L10N-14 criteria, the journeys as smoke scripts (J-05 timeline and J-22 parallels unavailable on the real data), axe in 3 languages × 2 themes, stage 1–4 regressions, comparable screenshots. Provisional uk/ru terms are listed for the owner's review (TERMINOLOGY §3). M09 acceptance item 4 (owner review of uk/ru wording) and the owner's UI approval remain open.
- **D-111 boundary:** library and reading on actual data; review placement/navigation for the future Text relationships area and honest unavailable states. Detailed relationship types, results, explanations, comparison views and interactions are designed and accepted in the dedicated M11–M12 block. M09 does not require completed parallels or AI results; existing alignment between versions remains available. The owner's UI approval is still required.
- **Scope:** the UI on real data:
  - home with **Christianity and Buddhism** (D-067);
  - tradition pages (description, timeline, works list);
  - reader (pagination, selection, deep links, version selector with fallback, Original text, Translations, **Witnesses** and a planned **Text relationships** entry/area (D-111), fragmentary transcription display, About this text, font size);
  - settings (UI language, preferred language of texts, theme);
  - localized metadata with fallback;
  - every state.

  The demo provider is removed or disabled.
- **Dependencies:** M05, M08.
- **Acceptance:**
  1. **All ten L10N-14 criteria pass.**
  2. Journeys J-01–J-03, J-05–J-07, J-11–J-18, J-21 and J-22 pass as smoke scripts.
  3. The P1 requirements in TL, RDR (except RDR-10, RDR-11 and the detailed relationships UI of RDR-25, assigned to M11–M12 by D-111), CLP and L10N pass.
  4. The owner has reviewed the uk/ru wording.
- **Verification:** run the stack; manual journeys; accessibility scan; screenshots in 3 languages × 2 themes.
- **Requirements:** UX-05–UX-15, TL-01–TL-08, RDR-01–RDR-09, RDR-13–RDR-18, RDR-22–RDR-25, TXH-03–TXH-05, TRA-01, TRA-02, L10N-01–L10N-12, L10N-14, L10N-15, CLP-01–CLP-11, INT-07, INT-09.

### M10 — Search · P1
- **Scope:** reference parsing per scheme (with localized names where available); exact, phrase and full-text search with language-aware configurations and derived normalization; preferred-language ranking; language filter; scopes; pagination; the search UI (app bar, tradition page, results page).
- **Dependencies:** M08, M09.
- **Acceptance:** SRCH-01–SRCH-12 pass on the initial corpus. Limitations are documented for languages without stemming. INF-16 performance baseline is met.
- **Verification:** scripted queries per language; journey J-04.
- **Progress (2026-11-26, Bridge run 20261126-002, task 001):** the owner-requested first increment: SRCH-01 reference search, SRCH-02 exact text and SRCH-03 phrase search, with the result metadata and version-specific reader navigation they need, and an inventory of the M08 sources' text search indexing permissions. Implemented in the working tree and verified in isolation; **not accepted, not committed, not deployed.** Text search covers only datasets whose LexicalIndexing permission is Allowed: none of the M08 corpus today, so it was verified on synthetic fixtures. Not in this increment: full-text search with stemming and relevance (SRCH-04 onward), semantic search, filters and scopes, `pg_trgm`. Record: `data/verification/20261126-002/task001/report.md` (gitignored).
- **Progress (2026-11-27, Bridge run 20261127-001, task 001):** the second increment, SRCH-04 full-text search, in the existing API and `/search`: PostgreSQL built-in configurations per language (`english` and `russian` stem; every other language, Ukrainian included, falls back to `simple` whole words, documented in the backend README as the limitation for languages without stemming), relevance ranking with a stable order and database paging, highlighting of every matched form and navigation to the actual version and passage. Implemented in the working tree and verified in isolation; **not accepted, not committed, not deployed.** Like the other text modes it covers no dataset of the real corpus (LexicalIndexing denied), so it was verified on synthetic fixtures. INF-16 was measured only on synthetic volume sets (p95 18.6 ms at the corpus's searchable size, 51.1 ms at five times), not on the initial corpus. Not in this increment: filters, scopes, preferred-language ranking, semantic search. Record: `data/verification/20261127-001/task001/report.md` (gitignored).
- **Progress (2026-11-27, Bridge run 20261127-002, task 001):** the third increment: SRCH-07 (the preferred language of texts in the order: in full text, relevance × 1.25 for its passages, so they come first at comparable relevance; in exact and phrase, its passages first; nothing left out), SRCH-08 (one or several content languages, or all, always shown) and SRCH-10 (the whole library, one tradition or one work; a search section on each tradition page with that tradition selected and changeable), all applied before counting and database paging, with additive API changes only. Also J-04, a SRCH-01–SRCH-12 matrix with evidence, a dataset-level inventory of the LexicalIndexing and PrivateReading evidence with the decisions that would widen coverage, and INF-16: reader pages on an isolated restore of the initial corpus (warm p95 5.6 ms) and lexical search on synthetic volume sets only (warm p95 51.1 ms; real-corpus lexical INF-16 blocked: no dataset allows LexicalIndexing). Implemented in the working tree and verified in isolation; **not accepted, not committed, not deployed.** Not in this increment: the app-bar global search field (UI_UX_GUIDELINES §7), search in witness transcriptions, semantic search. Record: `data/verification/20261127-002/task001/report.md` (gitignored).
- **Progress (2026-11-29, Bridge run 20261129-001, task 001): the final M10 acceptance candidate.**
  - **Owner decisions:** [D-117](DECISIONS.md#d-117) authorizes LexicalIndexing of the nine datasets of the initial corpus for the local index only, for local non-commercial use. The authorization is recorded apart from each dataset's rights assessment; the Project Gutenberg assessment was re-checked and superseded for LexicalIndexing. [D-118](DECISIONS.md#d-118) requires witness-transcription search and the app-bar global search field now.
  - **Implemented:**
    - transcriptions in every text mode, scope, language filter, ranking, count and page;
    - witness navigation from hits and from reference results, with a way back to the search;
    - the witnesses of a reference with their attestation states;
    - the sources and licences of each result page;
    - the global search field in en/uk/ru;
    - the curated `supersedes` rule for rights evaluations.
  - **Acceptance criteria:**
    - SRCH-01–SRCH-12 pass on the initial corpus (matrix in the record). The limitation for languages without stemming is documented in the backend README.
    - INF-16 is met on the initial corpus: reader page warm p95 5.8 ms, lexical warm p95 21.1 ms, and also in `smoke.ps1 -Performance`.
    - J-04 was run on real data.
  - Verified in isolation; **not accepted, not committed, not deployed.** Record: `data/verification/20261129-001/task001/report.md` (gitignored).
- **Header (2026-11-29, Bridge run 20261129-002, task 001):** the owner-approved header layout (the wordmark as the home link, a *Menu* button with Collections, Library and Search, Christianity and Buddhism as direct links, the unchanged quick-search field, a navigation row under the app bar below 1280 px), verified on the preview 127.0.0.1:18710. Record: `data/verification/20261129-002/task001/report.md` (gitignored).
- **Accepted and released (2026-12-06, Bridge run 20261206-001, task 001).** The owner accepted M10 including the header shown on 18710 ([D-119](DECISIONS.md#d-119)) and authorized its completion ([D-120](DECISIONS.md#d-120)). Live 8080 runs the accepted integrated image `religiontexts-api:m10-20261206` (`sha256:dbc3a911…310f`) with the two M10 migrations, the curated reference names, the D-117 rights records and the local search data of all 12 versions, the four CNTR transcriptions included, applied with the application's own commands after a verified pre-release backup and a rehearsed release and rollback. On live: SRCH coverage of the 12 versions through the API, smoke `-Performance` 69/69, INF-16 reader page warm p95 6.1 ms and lexical 21.0 ms, every search and read equal to the accepted candidate. Committed and pushed to `origin/main`. Record: [M10_RELEASE_RUNBOOK §6](M10_RELEASE_RUNBOOK.md#6-execution-record-2026-12-06-bridge-run-20261206-001-task-001). The limits recorded in D-119 stay.

### Dedicated block: Text relationships (M11–M12, D-111)

**Purpose:** discover and explain relationships between passages, including Gospel–Buddhist comparisons and similar statements that are not corresponding narrative episodes. Keep relation type separate from origin: published research, AI proposal, or another explicitly identified source. Preserve all supporting study citations and AI provenance (D-110); do not imply scholarly confirmation merely because a model found similarity.

**Design gate before implementation:** present a coherent concept, within-work/within-tradition/cross-tradition scenarios, provisional types and uncertainty states, an evaluation plan, and a UI mockup for owner approval. Corresponding episodes, similar statements, shared topics and differences within a topic are examples for discussion, not a frozen taxonomy. Review original/translation context, missing data, false positives and the separation of semantic similarity from historical claims. No UI layout is accepted by this planning decision.

**Published data workstream:** carry forward the M08 research gap matrix and candidate sources. Check and import suitable published relationships with source-specific permission and provenance; do not infer a right to ingest new datasets. Separate unavailable data from implemented capabilities. Published comparisons can inform evaluation, with evaluation examples kept distinct from examples used to tune the system.

**Delivery:** M11 supplies candidate retrieval and an initial results experience; M12 supplies reviewed classification, explanation, source attribution and the complete relationships experience. Both use local computation; only prepared results need go to a public server. The block includes quality checks for both useful connections and misleading matches. It does not move the advanced concept-level comparative research of M13 into Phase 1.
### M11 — Local embeddings and similar passages · P1
- **Scope:**
  - inference runtime and embedding model selection (with an evaluation for ancient languages);
  - Compose integration, GPU passthrough checked;
  - embedding configurations and versioning, analysis-unit strategy, embedding jobs, pgvector indexes;
  - scoped candidate retrieval within a work, between works of one tradition and across Christianity and Buddhism, subject to dataset AI permissions (D-111);
  - initial candidate results in the owner-reviewed Text relationships experience, labeled as AI suggestions, with not-yet-analyzed states (RDR-10, D-110, D-111).
- **Deployment direction (D-099–D-101, 2026-10-25):** M11 stays in Phase 1. The runtime, embeddings, vector indexes and candidate retrieval run as **local AI processing** on the owner's computer. Use one local PostgreSQL analysis database with pgvector for all three models from the first Gospel run (owner direction, 2026-12-08). Record the schema and remaining storage details under OQ-55.
  - *Superseded for storage (2026-12-24, [D-127](DECISIONS.md#d-127)):* the M11 results move into the application database (M12.1 under M12). The separate analysis database stays in operation, unchanged, until the owner approves the cutover.
- **First analysis run (Russian Synodal Gospels).**
  1. Reuse the prepared runtime and model weights. Read the 3,779 verses of Matthew, Mark, Luke and John from the identified corpus revisions. Verify coverage and record local Embeddings authorization for those revisions before processing.
  2. Run Harrier, FRIDA and multilingual-E5-small sequentially on the same verses. Write vectors directly to PostgreSQL in batches. Store the segment and revision identifiers, language, model revision, encoding configuration and run provenance. Use the correct dimension for each model and keep similarity queries within one model and configuration. No intermediate vector files or file-import stage.
  3. Retrieve ranked matches in the other three Gospels for each verse using cosine similarity in pgvector. Persist the candidate pairs, rank, score and run in the analysis database. Provide a DBeaver query to inspect both references and texts alongside model and score.
  4. Verify 3,779 distinct verse vectors per model (11,337 total), restart without duplicates, and inspect examples of useful and misleading matches. Compare cross-Gospel retrieval quality, runtime and memory before choosing a model. A later multilingual evaluation must test each intended language pair separately.
- **Text similarity (owner request, 2026-12-14).** Replace the single ranked list in each model tab with two visible groups in this order, separate from source-attested parallels.
  1. **Similar meaning** — show the three strongest passages expressing the same idea as the selected passage. Shared wording alone is insufficient.
  2. **Opposite meaning** — show the three strongest passages expressing a directly opposing claim about the same subject under comparable conditions. Check the surrounding context, speaker and negation. Low cosine similarity or an unrelated topic cannot establish opposition.
  - Rank the groups independently and keep them disjoint. Each result links to its passage and is labeled as an AI suggestion. When fewer than three credible candidates exist, show only those found and indicate the shortfall. Distinguish no credible matches from analysis not yet performed.
- **Publication.** The public deployment shows prepared results published from it (OQ-56) and needs no AI runtime, GPU or pgvector.
- **Dependencies:** M08, M09.
- **Acceptance:**
  1. CAI-01–CAI-07, CAI-10, CAI-11, CAI-15 and RDR-10 pass.
  2. Embeddings are stored apart from text, and reindexing works.
  3. Library features keep working when the AI runtime is down (INF-07).
  4. Verify both groups on desktop and mobile, including three matches plus three opposites, sparse or empty groups, and unrelated or merely similar-sounding passages that must be excluded.
- **Verification:** job runs, vector query checks, journey J-08 (similarity part).
- **Resolves:** OQ-28 (embedding model), OQ-29, OQ-55; OQ-56 for similar passages.

### M12 — Semantic analysis · P1
- **M12.1 — one database for texts and analysis ([D-127](DECISIONS.md#d-127), 2026-12-24).** *State: implemented in source code and tested on isolated synthetic databases (Bridge run 20261224-001, task 001); not applied, not released, not accepted.*
  - Done in source: the functional schemas `processing`, `embeddings` and `semantics` (migration `UnifiedAnalysisSchemas`, additive); the reader on the unified schemas; the transfer tooling `scripts/migration/m11-unify` with backup and restore checks; [UNIFIED_DATABASE_SCHEMA](architecture/UNIFIED_DATABASE_SCHEMA.md).
  - Next, each step only with the owner's approval after review: decisions N1–N5 ([runbook §2](M12_1_MIGRATION_RUNBOOK.md#2-owner-decisions-needed-before-any-stage-that-writes)), then the staged transfer into the stand and later the main site.
  - Acceptance: the quantified criteria of [runbook §3](M12_1_MIGRATION_RUNBOOK.md#3-quantified-acceptance-criteria) on live, after the stand's switch.
- **Owner constraints for the rest of M12 (2026-12-24, D-128–D-140):** speaker determination with cloud verification before B3 (D-128); two independent B3 pipelines, Gemma 4 12B and Qwen3.5-9B (D-129); **no further 40-verse pilot**, the intended scope is the 3,779-verse corpus, which is not an authorization to compute (D-130); rights per source and use (D-131); reconciliation by algorithm, one cloud reviewer and the owner (D-132); normal and research modes (D-133) with full transparency (D-134); the local executor (D-135) that **stops the whole run at the first technical failure** — the "allow retrying failed items separately" line of the owner-controlled local runs below is read under D-136: no automatic retry or skip, manual resume after the correction; catalogue-based scope (D-137); constrained citations with coordinates (D-138); inter-work relationships as separate research (D-139); no scheduled reruns (D-140). All planned; none implemented.
- **Scope:**
  - candidate classification with local models;
  - explanations of **relationships between passages** (D-056), with evidence and provenance;
  - **structured, language-independent results with explanation localization** (D-049, CAI-18; recommended mechanism: on demand with persistent caching, R-18). *That mechanism must be reconciled with a public server without an AI runtime (D-101, OQ-31). Local pre-generation is a candidate, not a decision;*
  - reanalysis and superseding;
  - the complete Text relationships experience: relation type, attributed published research, AI proposals, contextual explanations, uncertainty and How was this generated? (RDR-25, D-110, D-111);
  - quality evaluation (CAI-17) and the final relationship taxonomy.
- **Owner-controlled local runs:**
  - Provide a standalone local Docker worker and controls the owner can use without Claude, Codex, Bridge or external API keys. Start or resume for a duration (e.g. two hours), until a local deadline or until completion. Show progress by model and stage, remaining work and failures. Allow retrying failed items separately.
  - On manual pause, finish the current unit and stop. At the time limit, stop taking work and safely interrupt any unfinished unit. Release GPU resources on stop. After a laptop reboot or Docker restart, wait for the owner to resume with a new time budget.
  - Persist progress in PostgreSQL on durable storage by input revision, analysis configuration, model, stage and unit. Track B3 context spans and verse extractions independently for Gemma and Qwen, then compare their outputs and record disagreements.
  - Commit each result and its completion marker together. Recover interrupted units after a crash or power loss. Skip completed units on resume and prevent duplicate results.
- **Dependencies:** M11.
- **Acceptance:**
  1. CAI-08, CAI-09, CAI-12, CAI-13, CAI-17, CAI-18, RDR-11 and INT-04–INT-06 pass. The CAI-17 evaluation checks the outputs against INT-09, TXH-03 and TRA-02.
  2. No unlabeled AI output exists.
  3. The owner has reviewed sample outputs and the complete relationships UI; published claims and AI proposals are distinguishable, including items supported by both (RDR-25, D-110, D-111).
  4. Before bulk processing, verify a short timed run, manual pause and resume, forced interruption and laptop reboot with both assistants closed. Confirm the worker stays idle until explicitly resumed, releases the GPU on stop and completes the sample without missing, repeating or duplicating completed work.
- **Verification:** analysis job runs, output spot checks, journey J-08 in full.
- **Deployment direction (D-099–D-101):** M12 stays in Phase 1. Classification and explanation run as local AI processing; the results are published to the public database (OQ-56).
- **Resolves:** OQ-28 (generation model), OQ-30, OQ-31 (mechanism), OQ-56 for analysis results. **The MVP is complete after M12**, on a minimal authentic corpus. Phase 1 completion is a separate gate, with criteria defined after M02 (D-070, OQ-38).

### M13 — Advanced comparative features · P3
- **Scope** (D-062):
  - thematic analysis and conceptual comparisons (for example cosmology, ethics, afterlife, meaning of life);
  - advanced concept-level cross-religious comparisons and the *Related concepts* section; passage-level cross-tradition retrieval/explanations remain in M11–M12 (D-111);
  - translation-versus-original comparisons;
  - semantic and hybrid search;
  - candidate future features as scoped by the owner: parallel reading, the variant apparatus (TXH-06), word-level alignment and alternative word meanings (TRA-03, TRA-04). Their full implementation comes after the foundational witness and translation comparison capabilities. An earlier, limited version happens only if later planning justifies it (D-073), the attestation timeline (TL-10), lexical and morphological views, relationship graphs.
- **Dependencies:** M12.
- **Acceptance:** defined when the milestone is planned. Requirements: SRCH-13, SRCH-14, SRCH-16, CAI-14, CAI-16, RDR-12, RDR-19–RDR-21, TXH-06, TRA-03, TRA-04, TL-10, UX-17 (selected).
- **Open:** semantic and hybrid query search need inference at query time. How a public deployment offers them is OQ-57.

### M14 — AI Research Assistant · P3
- **Scope:** question answering over the corpus with retrieval, evidence citations, epistemic categories, citation verification and language handling.
- **Dependencies:** M12 (builds on M13).
- **Acceptance:** RA-01–RA-11 pass. The example research questions in the brief are answered with verifiable citations, or with an explicit statement that the evidence is insufficient. No answer declares which religion is true or tells users what to believe (INT-09, D-058).
- **Phase unchanged (D-101):** the conversational assistant stays in Phase 3. How a public deployment offers query-time AI is OQ-57.

### M15 — Hindu corpus expansion · P2
- **Scope:** select Hindu texts and editions, research sources and licensing, define reference schemes, support Devanagari or IAST as appropriate, implement imports and populate the Hinduism tradition page and home card.
- **Dependencies:** M08, M09.
- **Acceptance:** the selected Hindu corpus is browsable and readable, including original-language texts, witnesses and translations where licensed. Verify rendering on imported passages and validate LIB-18 against the existing core model.

### M16 — Authentication, authorization, accounts and preference sync · P2
- **Scope:** decision on the authentication mechanism, roles, accounts, opt-in preference sync, admin operations behind an admin role, and a personal-data policy.
- **Dependencies:** M09.
- **Acceptance:** SEC-07–SEC-09, USR-01, USR-02, L10N-13 and journey J-20 pass. Anonymous local use keeps working.

### M17 — UI test automation · P2
- **Scope:** evaluate Playwright (.NET) against alternatives, automate the MVP journeys, and document how to run the tests locally.
- **Dependencies:** M09 (best after M12).
- **Acceptance:** INF-13 passes. The MVP journeys (J-01–J-07, J-11–J-18, J-21, J-22) run as automated UI tests.

## 5. Cross-cutting, at any time with owner approval

- ~~Initialize Git~~ **Done** in Prompt 01A: the repository is connected to the official GitHub repository (D-048). Commit and push as each task requires; never force-push.
- Keep the documentation current: the current state in [STATUS](STATUS.md), decisions, open questions.
- Expand the corpus incrementally after M08, once the pipeline and domain model are validated.
