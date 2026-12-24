# Phase 2 map: where the content of the documents goes

State of the documents: commit 161b742, 2026-12-24. This file only maps. No row changes a decision.

**Carried out on 2026-12-24.** The rows below are as accepted before the move, so statuses such as "unclear" and the paths under *Today* are of that moment. What was settled since is in §4. UNIFIED_DATABASE_SCHEMA and the M12.1 runbook move after feature 0003.

**Reading the tables**
- *Status*: `in force`, `superseded`, `done`, `unclear`, for questions also `open`. For a requirement `in force` means that the requirement applies, not that it is built; whether each one is met was not checked.
- *Destination* **unclear** means that the plan names no place for the row. The reason stands beside it.
- Document names stand for the files in `docs/` and `docs/architecture/`.
- Criteria have no id in the ROADMAP. The ids here are milestone and number of the criterion.

## 1. Counts

| Kind | Rows | By status | By destination |
|---|---:|---|---|
| Decisions | 143 | in force 121, done 13, unclear 4, superseded 3, in force in part 2 | DECISIONS 103, ADR 40 |
| Requirements | 221 | in force 201, unclear 20 | REQUIREMENTS 221 |
| Criteria of open milestones | 23 | in force 21, unclear 2 | spec 0003 13, unclear 7, spec 0007 2, spec 0004 1 |
| Open questions | 62 | open 44, done 12, unclear 6 | OPEN_QUESTIONS 44, leaves OPEN_QUESTIONS 12, unclear 6 |
| **Total** | **449** | | |

**Completeness.** The ids were taken by script from the headings and table rows that define them, then compared with every `D-`, `OQ-` and requirement id mentioned anywhere in `docs/`: each defined id has exactly one row, and no mentioned id is missing. The criteria were listed by hand from the open milestones M03, M04 and M11 to M17 and from the runbook of M12.1; M13 has no criterion yet ("defined when the milestone is planned").

## 2. Proposed ADRs

Covers the 40 architecture decisions of ARCHITECTURE_DECISIONS that are not superseded. D-122 is superseded and gets none.

| No. | Title | Covers | The decision in one sentence |
|---|---|---|---|
| 0001 | Modular monolith of five projects with onion dependencies | D-006, D-021, D-077, D-078, D-085, D-086, D-087, D-090, D-093 | One backend with logical areas as folders in Domain, Application, Infrastructure and Api, plus the separate Web project; dependencies point inwards, contracts are explicit, a sixth production project needs the owner. |
| 0002 | CQRS with an own small Mediator and no repositories | D-007, D-079, D-080, D-088 | Commands and queries are separate and dispatched by an own Mediator, never MediatR; handlers use EF Core directly, reads may use SQL or Dapper. |
| 0003 | Blazor WebAssembly with MudBlazor and standard .NET localization | D-008, D-017 | The frontend uses Blazor with MudBlazor, and UI strings use `.resx` resources through the .NET localization API. Hosting in the Api and linked contract files are practice without a decision record (OQ-02, OQ-03). |
| 0004 | One PostgreSQL database with functional schemas, EF Core Code First | D-003, D-033, D-081, D-089, D-098, D-127 | Texts, relations and analysis results live in one PostgreSQL database with one DbContext and EF Core migrations; analysis tables point to the segments of an immutable revision and hold no copy of the text. |
| 0005 | Source text is preserved, import is separate from schema and derived data | D-027, D-034, D-082, D-091 | Original content is never replaced by derived data; importers load it with provenance and rights checks, migrations only change the schema, and large source files stay outside the database. |
| 0006 | Search inside PostgreSQL | D-004, D-005 | Lexical search uses Full-Text Search and `pg_trgm`; pgvector stays the preferred tool where vectors are searched, but the application database does without it. |
| 0007 | Docker Compose locally, a small public server later | D-022, D-035, D-054, D-083, D-092, D-099 | Application and PostgreSQL run in separate containers with explicit migrations and no further infrastructure; a later public server serves prepared results without an AI runtime or GPU. |
| 0008 | Local AI processing, separate from serving, with a resumable executor | D-018, D-030, D-031, D-032, D-100, D-135, D-136 | Analysis runs locally behind application interfaces and stores its results; paid cloud AI is never mandatory, and the planned executor stops the whole run at the first technical failure and resumes only on the owner's command. |

**For the owner to look at in this list**
- D-032 asks for retries of background work, D-136 forbids automatic retries for analysis runs. Proposal for ADR-0008: D-136 applies to analysis runs, D-032 to imports. This needs the owner's word.
- D-004 prefers pgvector, D-127 stores vectors without it. OQ-60 decides what remains of D-004.
- Eight choices are in use without a decision record (DECISIONS §4): OQ-01, OQ-02, OQ-03, OQ-48, OQ-52, OQ-53, OQ-54 and the order change of M04A. The first seven fit into ADR-0001, 0003, 0004 and 0007 if the owner confirms them.
- The full wording of the architecture decisions, with the owner's quotations, is only in ARCHITECTURE_DECISIONS. The ADRs summarize it, so that file has to stay readable in `docs/history/`.

## 3. Files

| File | Destination |
|---|---|
| ARCHITECTURE_DECISIONS | ADRs 0001–0008, then `docs/history/` |
| ONION_CQRS_MODULES, PERSISTENCE_DESIGN, DOCKER_DEPLOYMENT, UNIFIED_DATABASE_SCHEMA, TEXT_STORAGE_STRATEGY, PROVENANCE_AND_RIGHTS, DOMAIN_MODEL | `docs/architecture/overview.md`, then `docs/history/` |
| M04_IMPLEMENTATION_BLUEPRINT | `docs/history/`; what still holds goes to `overview.md` |
| DOMAIN_GLOSSARY | `docs/architecture/glossary.md` |
| DECISIONS, REQUIREMENTS, USER_JOURNEYS, UI_UX_GUIDELINES, TERMINOLOGY, `adr/`, `review-log.md`, `research/`, `demo-samples/`, `fonts/` | stay |
| ROADMAP | order to `specs/queue.md`, open criteria to specs, then `docs/history/` |
| STATUS | `docs/releases.md`, then `docs/history/` |
| OPEN_QUESTIONS | stays, cut to the open questions |
| M05 to M10 reports, progress files and runbooks | `docs/history/`; the recovery steps of M10_RELEASE_RUNBOOK §4 are linked from `docs/releases.md` |
| M12_1_MIGRATION_RUNBOOK | stays until feature 0003 is released, then `docs/history/` |
| README (documentation map) | rewritten at the end for the files that remain |
| TECHNICAL_CONSTRAINTS | **unclear**: the plan does not name it. Much of it repeats decisions; whether its recommendations marked [R] are all recorded elsewhere was not checked |
| PRODUCT_VISION | **unclear**: the plan does not name it. It is short and current, so staying is the natural choice |

## 4. Content outside the four kinds

It has no row above but lives in documents that are cut or archived, so it needs a place before the move.

| Content | Today | Destination |
|---|---|---|
| Tensions T-01 to T-27 | OPEN_QUESTIONS §4 | **unclear**: explanations, not questions; the plan does not name them |
| M05 limits that stay in force (8) | STATUS §3 | **unclear**: real limits of the UI, for example untested screen readers; `docs/releases.md` or a section of UI_UX_GUIDELINES |
| Open follow-ups (11) | STATUS §4 | **unclear**: each needs a feature, a question or a "done" |
| Design gate, scope and owner constraints of M11 and M12 | ROADMAP | specs 0003 to 0007; they are more than criteria |
| Recommendations R-01 to R-39 | DECISIONS §2.1 | stay; those of M03 still await the owner's sign-off |
| Assumptions A-01 to A-09, journeys J-01 to J-24 | REQUIREMENTS §2, USER_JOURNEYS | stay |

**Added on 2026-12-24, after the map was accepted**

| Content | Today | Destination |
|---|---|---|
| The owner's planning revision of 2026-11-27: after M12 come M13, M14, M15, M16, M17; M15 adds only Hinduism; Judaism and the biblical and Qumran expansion are deferred | Header of DECISIONS, ROADMAP §1; no D-ID | `specs/queue.md`, Later goals |
| D-144 (retries by kind of failure) and D-145 (features instead of milestones), added after the count of §1 | DECISIONS §1 | DECISIONS (stays) |
| OQ-01, OQ-02, OQ-03, OQ-48, OQ-52, OQ-53, OQ-54, confirmed by the owner | OPEN_QUESTIONS | ADRs 0001, 0002, 0003, 0004, 0007; they leave OPEN_QUESTIONS |

## 5. What limits a move: links from outside `docs/`

A move or a rename breaks these. Found with `git grep` over all tracked files outside `docs/`: 137 files, of them 125 source files.

**Real paths or links (must change in the same commit as the move)**

| File | Points to | Limit |
|---|---|---|
| `backend/ReligionTexts.Api/Curation/Library/editorial-texts.json` | `docs/M05_PROGRESS.md` §3, six times in `basis` | Curated record. **Blocks the move of M05_PROGRESS** unless a short file with this name stays at the old path; `RecordCuratedEditorialTexts` treats a changed `basis` as a conflict, so the path in the record cannot simply be edited |
| `frontend/README.md` | M05_PROGRESS (about 35 anchors), M05_ACCEPTANCE_REPORT, M05_FINAL_REVIEW, blueprint, ROADMAP, STATUS | Cut the README first, then most links disappear |
| `backend/README.md` | M06 to M08 records, blueprint, five design documents, STATUS, OPEN_QUESTIONS, M12.1 runbook | Same |
| `README.md` | ROADMAP, STATUS, OPEN_QUESTIONS, M05_FINAL_REVIEW, blueprint | Same |
| `CLAUDE.md`, `.claude/skills/architect/SKILL.md` | design documents, ARCHITECTURE_DECISIONS, DOMAIN_GLOSSARY | Repository map and glossary path, changed with the move |
| `specs/queue.md` | M12.1 runbook, OQ-58, OQ-59, OQ-61, OQ-62 | These targets stay |
| `scripts/migration/m11-unify/README.md`, `config.example` | M12.1 runbook, UNIFIED_DATABASE_SCHEMA | The transfer scripts belong to feature 0003: UNIFIED_DATABASE_SCHEMA moves only after its release |
| `backend/ReligionTexts.Infrastructure/Persistence/Configurations/Analysis/AnalysisSchemas.cs` | UNIFIED_DATABASE_SCHEMA | Same, one comment |

**Names without a path, mostly in code comments** ("DOMAIN_MODEL §5.2"). Nothing breaks when the file moves under the same name, but the section numbers are lost when a document is distilled. So the originals go to `docs/history/` unchanged, with their names. Applied migrations are never edited, also not in a comment.

| Document | Files | Where |
|---|---:|---|
| DOMAIN_MODEL | 49 | CLAUDE.md, backend/README.md, Api/Curation/Corpus/publication-dates.json, Application/Contracts/Library/AlignmentContracts.cs, Application/Contracts/Library/DatingContracts.cs, Application/Library/Queries/DatingQueries.cs, Application/Library/Queries/ReferenceAlignment.cs, Application/Sources/Curation/CuratedSource.cs, Application/TextualHistory/Queries/GetWitnessRecords.cs, Domain/Common/Guard.cs, Domain/Common/HistoricalDate.cs, Domain/Common/LanguageTag.cs, Domain/Common/LocalizedText.cs, Domain/Common/LocalizedTextOrigin.cs, Domain/Common/VerificationLevel.cs, Domain/Corpus/CharacterCount.cs, Domain/Corpus/Division.cs, Domain/Corpus/Publication.cs, Domain/Corpus/PublicationDateClaim.cs, Domain/Corpus/PublicationKind.cs, Domain/Corpus/RevisionCoverage.cs, Domain/Corpus/Segment.cs, Domain/Corpus/TextVersion.cs, Domain/Corpus/TextVersionKind.cs, Domain/Corpus/TextVersionRevision.cs, Domain/Corpus/TextVersionRevisionStatus.cs, Domain/Corpus/TranslationBasis.cs, Domain/Ingestion/ImportRun.cs, Domain/Library/Collection.cs, Domain/Library/CollectionMember.cs, Domain/Library/DateClaim.cs, Domain/Library/DatingHypothesis.cs, Domain/Library/EditorialText.cs, Domain/Library/ReferenceScheme.cs, Domain/Library/Tradition.cs, Domain/Library/Work.cs, Domain/Sources/BibliographicReference.cs, Domain/Sources/Citation.cs, Domain/Sources/Dataset.cs, Domain/Sources/DatasetVersion.cs, Domain/Sources/DatasetVersionAnchorKind.cs, Domain/Sources/SourceMetadataEvidence.cs, Domain/TextualHistory/Witness.cs, Domain/TextualHistory/WitnessAttestation.cs, Domain/TextualHistory/WitnessDateClaim.cs, Domain/TextualHistory/WitnessHolding.cs, Infrastructure/Persistence/…/TextualHistory/WitnessConfiguration.cs, Web/Demonstration/TimelineDemoProvider.cs, Web/Services/VersionSelection.cs |
| ROADMAP | 39 | README.md, Application/Contracts/SimilarPassages/SimilarPassagesContracts.cs, Domain/Library/EditorialText.cs, frontend/README.md, Web/Components/EditorialReviewedText.razor, Web/Components/ResearchPanel.razor, Web/Components/SimilarPassages.razor, Web/Components/WitnessCard.razor, Web/Components/WitnessDates.razor, Web/Components/WitnessLegend.razor, Web/Components/WitnessReading.cs, Web/Demonstration/ClassicalChineseDemoSampleProvider.cs, Web/Demonstration/CopticDemoSampleProvider.cs, Web/Demonstration/FragmentaryDemoSampleProvider.cs, Web/Demonstration/GospelParallelDemoProvider.cs, Web/Demonstration/HebrewDemoSampleProvider.cs, Web/Layout/MainLayout.razor, Web/Pages/ClassicalChineseDemo.razor, Web/Pages/Collection.razor, Web/Pages/CopticDemo.razor, Web/Pages/FragmentaryDemo.razor, Web/Pages/GospelParallelDemo.razor, Web/Pages/HebrewDemo.razor, Web/Pages/Library.razor, Web/Pages/Reader.razor, Web/Pages/Settings.razor, Web/Pages/TimelineDemo.razor, Web/Pages/Tradition.razor, Web/Pages/WitnessDemo.razor, Web/Pages/WitnessPage.razor, Web/Program.cs, Web/ReligionTexts.Web.csproj, Web/Services/Preferences.cs, Web/Services/ReaderApi.cs, Web/Services/ResearchData.cs, Web/Services/VersionSelection.cs, Web/Services/WitnessFormat.cs, Web/wwwroot/css/app.css, Web/wwwroot/js/reader.js |
| PERSISTENCE_DESIGN | 26 | CLAUDE.md, backend/README.md, Application/Corpus/Curation/CuratedPublicationDates.cs, Application/Ingestion/ContentDigest.cs, Application/Library/Curation/CuratedCatalogue.cs, Application/Library/Curation/CuratedCollections.cs, Application/Library/Curation/CuratedDatings.cs, Application/Library/Curation/CuratedEditorialTexts.cs, Application/Sources/Curation/CuratedBibliography.cs, Application/Sources/Curation/CuratedSource.cs, Application/TextualHistory/Curation/CuratedWitnessRecords.cs, Domain/Common/Guard.cs, Domain/Corpus/Division.cs, Domain/Corpus/TextVersionRevision.cs, Domain/Sources/BibliographicReference.cs, Domain/Sources/Citation.cs, Domain/Sources/DatasetVersion.cs, Infrastructure/Persistence/AppDbContext.cs, Infrastructure/Persistence/…/Corpus/CorpusConfiguration.cs, Infrastructure/Persistence/…/Corpus/PublicationDateClaimConfiguration.cs, Infrastructure/Persistence/…/EnumText.cs, Infrastructure/Persistence/…/Library/DatingHypothesisConfiguration.cs, Infrastructure/Persistence/…/Library/EditorialTextConfiguration.cs, Infrastructure/Persistence/…/Sources/BibliographicReferenceConfiguration.cs, Infrastructure/Persistence/…/TextualHistory/WitnessRecordConfiguration.cs, Infrastructure/Persistence/Migrations/20261026092328_InitialSlice.cs |
| PROVENANCE_AND_RIGHTS | 17 | CLAUDE.md, backend/README.md, Application/Corpus/Queries/ReadableTextVersions.cs, Application/Search/Commands/BuildSearchData.cs, Application/Search/Queries/SearchReference.cs, Application/Search/Queries/SearchText.cs, Application/Search/SearchableTextVersions.cs, Application/Sources/Commands/AcquireSourcePackage.cs, Application/Sources/Commands/RevokeUsageAuthorization.cs, Domain/Corpus/TextVersionRevision.cs, Domain/Search/SearchData.cs, Domain/Sources/DatasetVersion.cs, Domain/Sources/RightsEvaluation.cs, Domain/Sources/UsageAssessment.cs, Domain/Sources/UsageAuthorization.cs, Domain/Sources/UsagePolicy.cs, Domain/Sources/UsageType.cs |
| TEXT_STORAGE_STRATEGY | 15 | Application/Common/Files/IFileStore.cs, Application/Corpus/Queries/GetReaderPage.cs, Application/Ingestion/Jobs/ImportAttempt.cs, Application/Sources/Commands/AcquireSourcePackage.cs, Domain/Corpus/CharacterCount.cs, Domain/Corpus/Division.cs, Domain/Corpus/Segment.cs, Domain/Corpus/SegmentMarkup.cs, Domain/Search/LexicalForms.cs, Domain/Sources/SourceFile.cs, Infrastructure/Files/LocalFileStore.cs, Infrastructure/Ingestion/CntrMesAdapter.cs, Infrastructure/Persistence/…/SegmentMarkupConverter.cs, Infrastructure/Persistence/Migrations/20261026092328_InitialSlice.cs, Web/Pages/Reader.razor |
| ONION_CQRS_MODULES | 6 | CLAUDE.md, backend/README.md, Api/Background/ImportJobWorker.cs, Application/Common/Mediator/IMediator.cs, Application/Ingestion/Jobs/ImportAttempt.cs, Application/Sources/Curation/CuratedSource.cs |
| DOMAIN_GLOSSARY | 4 | .claude/skills/architect/SKILL.md, CLAUDE.md, Domain/Library/WorkTraditionAssociation.cs, Domain/Sources/Citation.cs |
| UNIFIED_DATABASE_SCHEMA | 4 | CLAUDE.md, backend/README.md, Infrastructure/Persistence/…/Analysis/AnalysisSchemas.cs, scripts/migration/m11-unify/README.md |
| OPEN_QUESTIONS | 4 | CLAUDE.md, README.md, backend/README.md, specs/queue.md |
| M12_1_MIGRATION_RUNBOOK | 4 | backend/README.md, scripts/migration/m11-unify/README.md, scripts/migration/m11-unify/config.example, specs/queue.md |
| ARCHITECTURE_DECISIONS | 3 | .claude/skills/architect/SKILL.md, CLAUDE.md, backend/README.md |
| STATUS | 3 | README.md, backend/README.md, frontend/README.md |
| M04_IMPLEMENTATION_BLUEPRINT | 3 | README.md, backend/README.md, frontend/README.md |
| DOCKER_DEPLOYMENT | 3 | backend/Dockerfile, backend/README.md, backend/docker-compose.yml |
| M05_FINAL_REVIEW | 2 | README.md, frontend/README.md |
| M06_ACCEPTANCE_REPORT | 2 | backend/README.md, specs/queue.md |
| M05_PROGRESS | 2 | Api/Curation/Library/editorial-texts.json, frontend/README.md |
| M07_PROGRESS | 1 | backend/README.md |
| M07BC_DEPLOYMENT_RUNBOOK | 1 | backend/README.md |
| M07BC_DESIGN_VERIFICATION | 1 | backend/README.md |
| M07D_DESIGN_VERIFICATION | 1 | backend/README.md |
| M07E_DESIGN_VERIFICATION | 1 | backend/README.md |
| M07F_REVIEW_PACKET | 1 | backend/README.md |
| M07F_DESIGN_VERIFICATION | 1 | backend/README.md |
| M07DEF_ROLLOUT_RUNBOOK | 1 | backend/README.md |
| M07_ACCEPTANCE_REPORT | 1 | backend/README.md |
| M08_DESIGN_VERIFICATION | 1 | backend/README.md |
| M08_FIRST_BATCH | 1 | backend/README.md |
| TECHNICAL_CONSTRAINTS | 1 | backend/README.md |
| M05_ACCEPTANCE_REPORT | 1 | frontend/README.md |
| PRODUCT_VISION | 1 | Web/Pages/Home.razor |
| M08_HANDOFF | 1 | specs/queue.md |

## 6. Decisions

| Id | Subject | Today | Status | Destination |
|---|---|---|---|---|
| D-001 | The project name is ReligionTexts | DECISIONS §1 | unclear: feature 0001 renames the project, no decision supersedes this one | DECISIONS (stays) |
| D-002 | The three product pillars (Digital Library, Comparative AI Analysis, AI Research Assistant) … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-003 | PostgreSQL is the primary database | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-004 | pgvector is the preferred initial vector search solution | ARCHITECTURE_DECISIONS, pointer in DECISIONS | unclear: the application database stores vectors without pgvector (D-127); OQ-60 decides whether pgvector is still wanted | ADR-0006; ID stays in DECISIONS |
| D-005 | PostgreSQL Full-Text Search and pg_trgm are the preferred lexical search solutions | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0006; ID stays in DECISIONS |
| D-006 | The backend is a modular monolith using Onion Architecture and CQRS, with dependency injection | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-007 | A custom Mediator is implemented: request/response dispatch and handler resolution through DI. … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0002; ID stays in DECISIONS |
| D-008 | The frontend uses Blazor and MudBlazor | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0003; ID stays in DECISIONS |
| D-009 | The visual direction is Modern Academic / Digital Humanities | DECISIONS §1 | in force | DECISIONS (stays) |
| D-010 | Starting light palette: Background #F7F6F2, Surface #FFFFFF, Primary #243C48, Accent #237C7A, … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-011 | Light and dark themes are required, with a theme switcher. The choice persists locally before … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-012 | English, Ukrainian and Russian UI localization is mandatory in Phase 1, from the first … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-013 | Users can change the UI language at any time using a selector in the main layout. The choice … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-014 | UI Language and Preferred Content Language are separate preferences | DECISIONS §1 | in force | DECISIONS (stays) |
| D-015 | The Preferred Content Language influences default translation selection and search relevance. … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-016 | All available translations remain accessible regardless of the UI language | DECISIONS §1 | in force | DECISIONS (stays) |
| D-017 | Standard .NET localization mechanisms (.resx, IStringLocalizer, CultureInfo) are the preferred … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0003; ID stays in DECISIONS |
| D-018 | The core application must support local AI. Paid cloud AI services must never be mandatory for … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-019 | Unit tests are explicitly excluded. Code quality and runtime verification remain mandatory | DECISIONS §1 | superseded by D-141 | DECISIONS (stays) |
| D-020 | UI tests are planned for Phase 2. Playwright is a candidate to evaluate | DECISIONS §1 | in force | DECISIONS (stays) |
| D-021 | Frontend and backend are separate applications that communicate through explicit API … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-022 | Docker and Docker Compose provide the local environment. All initial infrastructure should be … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-023 | Phase 1 traditions: Christianity, Judaism, Buddhism. Phase 2 adds Hinduism. More traditions … | DECISIONS §1 | superseded by D-059 and D-061 | DECISIONS (stays) |
| D-024 | The product phases (P1 Library and Foundational Analysis, P2 Expansion and User Features, P3 … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-025 | Canonical status is relative to a tradition or community. The same work may belong to several … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-026 | Flexible textual hierarchies with stable passage identifiers. There is no universal Book → … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-027 | Original source content is preserved independently of UI translations, normalization, search … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0005; ID stays in DECISIONS |
| D-028 | Provenance and licensing are recorded for every imported source. Redistribution rights are … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-029 | No fabricated content (texts, quotations, translations, manuscript references, academic … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-030 | AI capabilities sit behind application-level interfaces so providers and models can change … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-031 | Large-scale analysis runs asynchronously. Relationships and analysis results are persisted, … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-032 | Background processing starts inside the modular monolith. It supports progress, status, … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force; its "retries" conflict with D-136 for analysis runs | ADR-0008; ID stays in DECISIONS |
| D-033 | Relationships between texts, passages and concepts are stored in PostgreSQL. No graph database … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-034 | Large source files, manuscript images, PDFs and original import files may be stored outside … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0005; ID stays in DECISIONS |
| D-035 | No Redis, RabbitMQ, Elasticsearch, Neo4j, separate vector database, Kubernetes or … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-036 | Desktop-first responsive design. Tablets and phones remain usable: side panels become drawers, … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-037 | Sans-serif typography for the UI and serif for long religious texts, with Unicode fallbacks … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-038 | The UI never shows functioning-looking controls for unimplemented features | DECISIONS §1 | in force | DECISIONS (stays) |
| D-039 | Default text version order: (1) Preferred Content Language → (2) English → (3) deterministic … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-040 | The Preferred Content Language follows the UI language until the user sets it explicitly. … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-041 | The language selector shows native names (English, Українська, Русский). On a first visit the … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-042 | Before authentication, preferences (UI language, content language, theme) are preserved … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-043 | Claude Code is the primary implementation agent. It plans, implements, builds, runs, verifies, … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-044 | The root has README.md and CLAUDE.md. The backend and frontend projects each get their own … | DECISIONS §1 | in force in part, rest superseded by D-142 | DECISIONS (stays) |
| D-045 | Delivery happens in small, independently verifiable milestones, each with scope, dependencies, … | DECISIONS §1 | unclear: milestones give way to features with specs, no decision says so | DECISIONS (stays) |
| D-046 | Historical dates use BCE / CE notation. Dates may be approximate, ranges or disputed, and … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-047 | Color is never the only carrier of meaning. Specific religions get no arbitrary colors without … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-048 | Version control: Git is the version control system and GitHub is the approved hosting … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-049 | AI explanation localization: explanations do not have to be generated in en, uk and ru in … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-050 | Testing: unit tests remain excluded (D-019). Integration tests are allowed when functionality … | DECISIONS §1 | in force in part, rest superseded by D-141 | DECISIONS (stays) |
| D-051 | Editorial content: Claude may draft tradition descriptions and introductory text using … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-052 | Highlight colors: Secondary Highlight #B3925D is approved for decorative accents. A darker … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-053 | Milestone numbering M01–M17 (ROADMAP) is accepted, provided the original product phases, goals … | DECISIONS §1 | unclear: numbering M01–M17 loses its document when ROADMAP is archived | DECISIONS (stays) |
| D-054 | Deployment: Phase 1 is local-first and initially intended for private use. The architecture … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-055 | Multilingual support is mandatory from the first functional UI implementation. An interactive … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-056 | Phase 1 AI explanations concern relationships between religious passages. The general-purpose … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-057 | Decision authority: no new approved architectural decision is added without the owner's … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-058 | Evidence-first product philosophy: ReligionTexts is an evidence-first, academically grounded … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-059 | Phase 1 religious scope: Christianity and Buddhism only | DECISIONS §1 | in force | DECISIONS (stays) |
| D-060 | Initial corpus exclusions: theological commentaries, Church Fathers, council decisions, … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-061 | Phase 2 scope: Judaism (Torah/Tanakh), Christian Old Testament traditions, Qumran manuscripts, … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-062 | Phase 3 scope: the advanced AI Research Assistant, thematic analysis, conceptual comparisons … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-063 | Textual History is a core product capability. Users must eventually be able to compare ancient … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-064 | Translation analysis is a central capability: comparing original-language texts and published … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-065 | Timeline: distinguishes estimated composition or textual-formation dates, dates of physical … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-066 | No manuscript image viewer in Phases 1–3. Machine-readable transcriptions have priority. … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-067 | The Phase 1 homepage shows Christianity and Buddhism only (D-059). All other approved … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-068 | LIB-11 and LIB-17 stay Must requirements. Ancient textual witnesses and academically supported … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-069 | Right-to-left support stays mandatory in Phase 1 (L10N-11), even though Judaism moved to Phase … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-070 | The MVP and Phase 1 completion are different things. A minimal authentic corpus is enough for … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-071 | Parallels (OQ-35): distinct textual witnesses and textual traditions are preserved, linked by … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-072 | Attestation evidence (OQ-36): every attestation status must be supported by verifiable … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-073 | Word-level analysis (OQ-37): word-level translation analysis stays in the domain and … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-074 | Licensing research policy (OQ-14) | DECISIONS §1 | in force | DECISIONS (stays) |
| D-075 | Localization terminology: the proposed Ukrainian and Russian terms for textual criticism … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-076 | SuttaCentral and Bilara data sources are excluded from the ingested corpus | DECISIONS §1 | in force | DECISIONS (stays) |
| D-077 | Modular monolith boundaries: one logical backend application with clearly separated business … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-078 | Onion layers | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-079 | CQRS scope: commands and queries, and their handlers, are separate. CQRS does not require … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0002; ID stays in DECISIONS |
| D-080 | Custom Mediator scope: command dispatching, query dispatching, handler resolution through … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0002; ID stays in DECISIONS |
| D-081 | Persistence: EF Core Code First + PostgreSQL, with the official Npgsql EF Core provider | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-082 | Schema migrations are separate from religious-text ingestion. EF Core Migrations create and … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0005; ID stays in DECISIONS |
| D-083 | Docker deployment architecture | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-084 | Rights model: each text dataset preserves its provenance and licensing. Rights are never … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-085 | Five production projects. ReligionTexts is a straightforward .NET modular monolith, not a … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-086 | Business modules are logical, not physical assemblies. Functionality is organized by folders … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-087 | Onion dependencies between the projects: Domain has no dependencies on application … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-088 | CQRS and Mediator in practice: CQRS stays mandatory with commands, queries, handlers, a … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0002; ID stays in DECISIONS |
| D-089 | One PostgreSQL database: one PostgreSQL instance, one logical application database, one … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-090 | Simple module communication: cross-module calls are not required to go through the Mediator; … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-091 | Accurate domain without overengineering. Preserved: works and collections; manuscript … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0005; ID stays in DECISIONS |
| D-092 | Simple Docker deployment: one .NET application image for the backend (the Blazor hosting … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-093 | Final M03 review decisions | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0001; ID stays in DECISIONS |
| D-094 | Private reading (resolves OQ-45): PrivateReading is a usage type separate from PublicDisplay. … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-095 | Attestation review (resolves OQ-46): historical attestation status and review status are … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-096 | Character counts (resolves OQ-47): counts are specific to a text version and a reading layer. … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-097 | MVP corpus scope (resolves OQ-13): the corpus proposed in M02 (research/INITIAL_CORPUS) is … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-098 | Current ReligionTexts database: one dedicated PostgreSQL database | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-099 | Future public deployment: a low-cost European virtual machine | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0007; ID stays in DECISIONS |
| D-100 | Future local AI processing, separate from public serving | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-101 | Product phases and implementation order are unchanged by D-098–D-100 | DECISIONS §1 | in force | DECISIONS (stays) |
| D-102 | The M04 vertical slice uses a real text: the Russian Synodal Gospel of John from eBible | DECISIONS §1 | done | DECISIONS (stays) |
| D-103 | Rights authorized for the eBible russyn dataset: local storage and private reading only | DECISIONS §1 | in force | DECISIONS (stays) |
| D-104 | The owner accepts M07 and approves the six r1 tradition descriptions as written (2026-11-15) | DECISIONS §1 | done | DECISIONS (stays) |
| D-105 | The owner authorizes the M07 release: the local rollout of candidate I, then commit and push … | DECISIONS §1 | done | DECISIONS (stays) |
| D-106 | The owner authorizes M08's first real batch for local storage and private reading, and the … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-107 | The owner authorizes local storage and private reading of two Buddhist sources: the VRI Pali … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-108 | The owner authorizes local storage and private reading of four CNTR witness transcriptions for … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-109 | The owner extends the CNTR witness pilot of D-108 from John 7:52–8:12 to all of John, for the … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-110 | Mandatory provenance of parallels in the future UI (2026-11-20). Owner: в разделе параллели … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-111 | Dedicated Text relationships development block, retaining M11–M12 numbering (2026-11-20). … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-112 | The owner instructs the completion of M08 as a reviewable final acceptance candidate … | DECISIONS §1 | done | DECISIONS (stays) |
| D-113 | The owner accepts M08 within the reviewed scope (2026-11-22). Exact instruction: Я утверджаю … | DECISIONS §1 | done | DECISIONS (stays) |
| D-114 | The owner instructs the worker to complete M08 without the owner: release, commit and push … | DECISIONS §1 | done | DECISIONS (stays) |
| D-115 | M09 accepted in the verified scope on 2026-11-26. Owner: Принимаю M09 в проверенном объёме, … | DECISIONS §1 | in force (language policy); the acceptance is done | DECISIONS (stays) |
| D-116 | The owner authorizes the M09 release: deployment to the local stack, commit and normal push … | DECISIONS §1 | done | DECISIONS (stays) |
| D-117 | The owner authorizes local lexical search of every text of the initial corpus and confirms … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-118 | The owner requires search in manuscript witness transcriptions and the global search field in … | DECISIONS §1 | done | DECISIONS (stays) |
| D-119 | M10 accepted, including the header shown on the preview 18710 (2026-12-06). The stored task … | DECISIONS §1 | done | DECISIONS (stays) |
| D-120 | The owner authorizes the completion of M10: a pre-release backup, verification, the release to … | DECISIONS §1 | done | DECISIONS (stays) |
| D-121 | The owner authorizes local, non-commercial embeddings of the four Russian Synodal Gospel … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-122 | One local PostgreSQL analysis database with pgvector for M11 (2026-12-08) | ARCHITECTURE_DECISIONS, pointer in DECISIONS | superseded by D-127 | DECISIONS (stays) |
| D-123 | The owner approves the M11 reader design for model suggestions and its data path (2026-12-08). … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-124 | The owner authorizes a local, non-commercial M12 pilot of LLM inference on 40 verses of the … | DECISIONS §1 | done | DECISIONS (stays) |
| D-125 | The owner authorizes a local, non-commercial M12 follow-up experiment, variant B (focal verse … | DECISIONS §1 | done | DECISIONS (stays) |
| D-126 | The owner authorizes a local, non-commercial M12 experiment with Gemma 4 12B: combined context … | DECISIONS §1 | done | DECISIONS (stays) |
| D-127 | One local PostgreSQL database religiontexts with functional schemas; the original segments of … | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0004; ID stays in DECISIONS |
| D-128 | Speaker determination and its verification before B3 (2026-12-24). The owner's decision, item … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-129 | Two independent B3 pipelines, Gemma 4 12B and Qwen3.5-9B (2026-12-24). Item 3: Two independent … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-130 | No further 40-verse pilot; the intended scope is the whole 3,779-verse corpus (2026-12-24). … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-131 | Rights are checked per source and per use: local analysis, cloud transfer, publication … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-132 | Model reconciliation: algorithm, one cloud reviewer, then the owner (2026-12-24). Item 6: … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-133 | Normal and research modes of the site (2026-12-24). Item 7: Site has normal mode with … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-134 | Transparency of the research mode (2026-12-24). Item 8: Research-mode transparency: publish … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-135 | An autonomous local executor, independent of Codex, Claude and Bridge (2026-12-24) | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-136 | The executor stops the whole run on the first technical failure (2026-12-24) | ARCHITECTURE_DECISIONS, pointer in DECISIONS | in force | ADR-0008; ID stays in DECISIONS |
| D-137 | Analysis scope through catalogue relations (2026-12-24). Item 11: Analysis scope uses … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-138 | Citations are constrained, checked and stored as coordinates (2026-12-24). Item 12: Citations … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-139 | Inter-work relationships are a separate future research task (2026-12-24). Item 13: Inter-work … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-140 | No scheduled reproducibility reruns (2026-12-24). Item 14: No scheduled reproducibility … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-141 | Permanent unit tests are allowed (2026-12-24). The automated smoke checks and the risk-based … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-142 | Area rules replace the paired CLAUDE.md files in backend and frontend (2026-12-24). Supersedes … | DECISIONS §1 | in force | DECISIONS (stays) |
| D-143 | Role of this register (2026-12-24). New architecture decisions go to ADRs (docs/adr/), feature … | DECISIONS §1 | in force | DECISIONS (stays) |

## 7. Requirements

| Id | Subject | Today | Status | Destination |
|---|---|---|---|---|
| INT-01 | Religious neutrality | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-02 | Traceable provenance | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-03 | No fabricated content | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-04 | AI content labeling | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-05 | Epistemic categories | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-06 | Reproducibility metadata | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-07 | Uncertainty disclosure | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-08 | Source text integrity | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| INT-09 | Evidence first: users form their own conclusions | REQUIREMENTS §3 | in force | REQUIREMENTS (stays, P1) |
| LIB-01 | Religious traditions | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-02 | Work identity independent of language and version | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-03 | Multiple text versions per work | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-04 | Tradition-relative canonical status | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-05 | Membership in several traditions and collections | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-06 | Flexible textual hierarchies | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-07 | Stable passage identifiers | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-08 | References and passage ranges | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-09 | Authorship and attribution | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-10 | Historical dating hypotheses | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-11 | Manuscripts and textual witnesses | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-12 | Translation basis | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-13 | Licensing and rights metadata | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-14 | Character count per text version | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-15 | Availability summary | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-16 | Lexical and morphological data | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-17 | Source-attested cross-references and parallels | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-18 | Extensibility | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-19 | Editorial content | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-20 | Phase 1 corpus scope | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| LIB-21 | Translation editions and revision history | REQUIREMENTS §4 | in force | REQUIREMENTS (stays, P1) |
| TXH-01 | Distinct textual-history entities | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TXH-02 | Attestation status | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TXH-03 | No unwarranted inferences | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TXH-04 | Witness transcriptions | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TXH-05 | Comparing a passage across witnesses, editions and translations | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TXH-06 | Variant apparatus and visual comparison | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, Future) |
| TXH-07 | Textual variants with provenance | REQUIREMENTS §5 | in force | REQUIREMENTS (stays, P1) |
| TRA-01 | Comparing originals and published translations | REQUIREMENTS §6 | in force | REQUIREMENTS (stays, P1) |
| TRA-02 | No numerical accuracy rankings | REQUIREMENTS §6 | in force | REQUIREMENTS (stays, P1) |
| TRA-03 | Fine-grained translation alignment | REQUIREMENTS §6 | in force | REQUIREMENTS (stays, Future) |
| TRA-04 | Alternative word meanings | REQUIREMENTS §6 | in force | REQUIREMENTS (stays, Future) |
| IMP-01 | Automated import through source adapters | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-02 | Source-agnostic internal model | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-03 | Rights evaluation before ingestion | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-04 | Source file preservation and identity | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-05 | Validation and import report | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-06 | Re-import stability and revisions | REQUIREMENTS §7 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| IMP-07 | Imports as background jobs | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-08 | Transparent normalization and segmentation | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-09 | Metadata with sources | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| IMP-10 | Reference-based alignment | REQUIREMENTS §7 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| IMP-11 | Importing witness transcriptions | REQUIREMENTS §7 | in force | REQUIREMENTS (stays, P1) |
| SRCH-01 | Reference search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-02 | Exact text search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-03 | Phrase search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-04 | Language-aware full-text search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-05 | Navigation from results | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-06 | Result metadata | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-07 | Preferred-language ranking | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-08 | Language filter | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-09 | No silent query translation | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-10 | Search scope | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-11 | Server-side pagination of results | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-12 | Search strategy abstraction | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P1) |
| SRCH-13 | Multilingual semantic query search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, Future) |
| SRCH-14 | Hybrid search | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, Future) |
| SRCH-15 | Advanced filters | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, Future) |
| SRCH-16 | Concept-based retrieval | REQUIREMENTS §8 | in force | REQUIREMENTS (stays, P3) |
| TL-01 | Tradition timeline | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-02 | BCE/CE axis | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-03 | Approximate dates and ranges | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-04 | Distinct event types | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-05 | Disputed chronology | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-06 | Navigation to works | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-07 | Accessible list alternative | REQUIREMENTS §9 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| TL-08 | Scaling across long periods | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, P1) |
| TL-09 | Advanced timeline filtering and cross-tradition timeline | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, Future) |
| TL-10 | Attestation timeline for a passage or variant | REQUIREMENTS §9 | in force | REQUIREMENTS (stays, Future) |
| RDR-01 | Research-oriented reader layout | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-02 | Server-side pagination of passages | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-03 | Default passage selection | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-04 | Selection updates the research panel | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-05 | Direct links to passages | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-06 | Breadcrumb navigation | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-07 | Version selector and labeling | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-08 | Original text section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-09 | Translations section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-10 | Similar passages section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-11 | AI analysis section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-12 | Related concepts section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P3) |
| RDR-13 | Adjustable reading font size | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-14 | Reading typography | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-15 | Selected-passage highlighting | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-16 | Provenance and license display | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-17 | Work and version metadata | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-18 | Keyboard navigation | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-19 | Parallel reading | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, Future) |
| RDR-20 | Adjustable panel widths | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, Future) |
| RDR-21 | Word-level lexical and morphological view | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, Future) |
| RDR-22 | Reader on small screens | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-23 | Witnesses section | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-24 | Displaying fragmentary transcriptions | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| RDR-25 | Parallels section and visible relationship provenance | REQUIREMENTS §10 | in force | REQUIREMENTS (stays, P1) |
| CAI-01 | Local AI | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-02 | Provider independence | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-03 | Multilingual embeddings | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-04 | Embedding storage and versioning | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-05 | Multiple configurations and reindexing | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-06 | Similar passage retrieval | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-07 | Contextual analysis units | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-08 | Relationship classification | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-09 | Explanations with evidence | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-10 | Persisted relationships | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-11 | Asynchronous analysis | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-12 | Reanalysis after changes | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-13 | Historical influence needs sourced evidence | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-14 | Translation vs. original comparison | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, Future) |
| CAI-15 | Not-yet-analyzed state | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| CAI-16 | Lexically grounded word explanations | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, Future) |
| CAI-17 | Quality evaluation before exposure | REQUIREMENTS §11 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| CAI-18 | Structured results and explanation localization | REQUIREMENTS §11 | in force | REQUIREMENTS (stays, P1) |
| RA-01 | Research questions | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-02 | Evidence-based answers | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-03 | Separation of epistemic categories | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-04 | Uncertainty and insufficient evidence | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-05 | Citation verification | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-06 | Answer language | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-07 | Language tracking | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-08 | Labeling AI translations | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-09 | Traceability | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| RA-10 | Foundations in Phase 1 | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P1) |
| RA-11 | Conversational interface | REQUIREMENTS §12 | in force | REQUIREMENTS (stays, P3) |
| INF-01 | .NET / ASP.NET Core backend | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-02 | Separate Blazor + MudBlazor frontend | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-03 | Modular monolith with Onion Architecture and CQRS | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-04 | Custom Mediator | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-05 | Docker Compose environment | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-06 | Durable background processing | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-07 | Replaceable local AI runtime | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-08 | Infrastructure simplicity | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-09 | Configuration and secrets | REQUIREMENTS §13 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| INF-10 | Health checks | REQUIREMENTS §13 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| INF-11 | Structured logging | REQUIREMENTS §13 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| INF-12 | Verification strategy | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-13 | UI tests | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P2) |
| INF-14 | Project documentation | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-15 | Explicit API contracts | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-16 | Local performance baseline | REQUIREMENTS §13 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| INF-17 | Version control | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| INF-18 | Multi-user readiness | REQUIREMENTS §13 | in force | REQUIREMENTS (stays, P1) |
| DATA-01 | PostgreSQL as primary database | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-02 | pgvector for embeddings | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-03 | Full-text search and pg_trgm | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-04 | Relationships in PostgreSQL | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-05 | File storage outside the database | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-06 | Separation of authentic and derived data | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-07 | Path to object storage | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, Future) |
| DATA-08 | Versioned migrations | REQUIREMENTS §14 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| DATA-09 | Backup and restore | REQUIREMENTS §14 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| DATA-10 | Job metadata persistence | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| DATA-11 | Criteria for graph storage | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, Future) |
| DATA-12 | Historical date storage | REQUIREMENTS §14 | in force | REQUIREMENTS (stays, P1) |
| UX-01 | Modern Academic visual direction | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-02 | Centralized theme with the approved palette | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-03 | Light and dark themes | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-04 | Typography | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-05 | Home page layout | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-06 | Tradition cards | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-07 | Tradition page | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-08 | Works list metadata | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-09 | No misleading controls | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-10 | Responsive design | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-11 | Accessibility | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-12 | UI states | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-13 | Authentic vs. AI content | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-14 | Reusable components and design system | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-15 | Color usage rules | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-16 | Interactive UI prototype | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, P1) |
| UX-17 | Future UI capabilities | REQUIREMENTS §15 | in force | REQUIREMENTS (stays, Future) |
| L10N-01 | Three UI languages from the first functional UI implementation | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-02 | Complete UI coverage | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-03 | Standard .NET localization, no hardcoded strings | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-04 | Language selector | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-05 | Change at any time, persist everywhere | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-06 | First-visit detection | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-07 | Extensibility | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-08 | Separation of the three content types | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-09 | Localized metadata with documented fallback | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-10 | Locale-aware formatting | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-11 | Unicode, scripts and right-to-left text | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-12 | BCP 47 language tags | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-13 | Account sync of language preferences | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P2) |
| L10N-14 | Phase 1 localization acceptance criteria | REQUIREMENTS §16 | in force | REQUIREMENTS (stays, P1) |
| L10N-15 | Terminology consistency | REQUIREMENTS §16 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| CLP-01 | Preferred Content Language as a separate setting | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-02 | Follows the UI language by default | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-03 | Explicit preference is preserved | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-04 | Default text version selection | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-05 | The actual selection is always displayed | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-06 | Manual selection | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-07 | All translations accessible | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-08 | Original-language access | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-09 | Clear unavailability, no AI-generated originals | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-10 | Understandable settings | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| CLP-11 | Local persistence | REQUIREMENTS §17 | in force | REQUIREMENTS (stays, P1) |
| SEC-01 | Administrative operations protected before authentication | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-02 | Secrets management | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-03 | Input validation and injection safety | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-04 | License-aware exposure | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-05 | Safe processing of imported files | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-06 | AI prompt hygiene | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| SEC-07 | Authentication | REQUIREMENTS §18 | in force | REQUIREMENTS (stays, P2) |
| SEC-08 | Authorization | REQUIREMENTS §18 | in force | REQUIREMENTS (stays, P2) |
| SEC-09 | Personal data minimization | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P2) |
| SEC-10 | Dependency hygiene | REQUIREMENTS §18 | unclear: recommended, never approved | REQUIREMENTS (stays, P1) |
| USR-01 | Personal accounts | REQUIREMENTS §19 | in force | REQUIREMENTS (stays, P2) |
| USR-02 | Preference sync across devices | REQUIREMENTS §19 | in force | REQUIREMENTS (stays, P2) |
| USR-03 | Personal notes and saved research | REQUIREMENTS §19 | in force | REQUIREMENTS (stays, Future) |
| USR-04 | Research Workspace (several texts at once) | REQUIREMENTS §19 | in force | REQUIREMENTS (stays, Future) |
| USR-05 | Reading preferences synced with the account | REQUIREMENTS §19 | in force | REQUIREMENTS (stays, Future) |
| USR-06 | Bookmarks and saved searches | REQUIREMENTS §19 | unclear: recommended, never approved | REQUIREMENTS (stays, Future) |

## 8. Criteria of open milestones

| Id | Subject | Today | Status | Destination |
|---|---|---|---|---|
| M03-4 | Owner approval of the domain model | ROADMAP M03 | unclear: M03 is marked complete, approval still reads pending (STATUS §5) | **unclear**: only the owner can confirm it; no feature needs a spec for it |
| M04-1 | Every decision M05–M08 needs is recorded and approved | ROADMAP M04 | unclear: those milestones are done, eight choices have no decision record (DECISIONS §4) | **unclear**: confirming the eight choices would close it, a spec would not |
| M11-1 | CAI-01–CAI-07, CAI-10, CAI-11, CAI-15 and RDR-10 pass | ROADMAP M11 | in force | spec 0003 (draft) |
| M11-2 | Embeddings apart from the text, reindexing works | ROADMAP M11 | in force | spec 0003 (draft) |
| M11-3 | Library works while the AI runtime is down | ROADMAP M11 | in force | spec 0003 (draft) |
| M11-4 | Groups of similar and opposite meaning verified on desktop and mobile | ROADMAP M11 | in force | spec 0003 (draft) |
| M12.1-1 | Counts and content digests of 21 tables | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-2 | Vectors bit-identical | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-3 | Judgments exact | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-4 | Source store unchanged | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-5 | Referential integrity, 19 checks | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-6 | Similarity order recomputed equal | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-7 | API answers identical for all 3,779 passages | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-8 | Smoke check and readiness pass | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12.1-9 | Exactly one import record | M12_1_MIGRATION_RUNBOOK §3 | in force | spec 0003 (draft) |
| M12-1 | CAI-08, CAI-09, CAI-12, CAI-13, CAI-17, CAI-18, RDR-11, INT-04–INT-06 pass | ROADMAP M12 | in force | **unclear**: one criterion covers features 0005, 0006 and 0007 and must be split by requirement |
| M12-2 | No unlabelled AI output | ROADMAP M12 | in force | spec 0007 (later draft) |
| M12-3 | Owner has reviewed samples and the complete relationships UI | ROADMAP M12 | in force | spec 0007 (later draft) |
| M12-4 | Timed run, pause, interruption and reboot verified before bulk processing | ROADMAP M12 | in force | spec 0004 (later draft) |
| M14-1 | RA-01–RA-11 pass, research questions answered with verifiable citations | ROADMAP M14 | in force | **unclear**: the queue has no feature for it; the owner decides whether it gets one or stays in the backlog |
| M15-1 | Selected Hindu corpus browsable and readable | ROADMAP M15 | in force | **unclear**: the queue has no feature for it; the owner decides whether it gets one or stays in the backlog |
| M16-1 | SEC-07–SEC-09, USR-01, USR-02, L10N-13 and J-20 pass | ROADMAP M16 | in force | **unclear**: the queue has no feature for it; the owner decides whether it gets one or stays in the backlog |
| M17-1 | INF-13 passes, MVP journeys run as UI tests | ROADMAP M17 | in force | **unclear**: the queue has no feature for it; the owner decides whether it gets one or stays in the backlog |

## 9. Open questions

| Id | Subject | Today | Status | Destination |
|---|---|---|---|---|
| OQ-01 | Exact .NET version | OPEN_QUESTIONS §3 | open, built, no decision record | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-02 | Blazor hosting model | OPEN_QUESTIONS §3 | open, built, no decision record | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-03 | API contract sharing | OPEN_QUESTIONS §3 | open, built, no decision record | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-04 | Data access approach | OPEN_QUESTIONS §3 | done (D-081, D-079) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-05 | Background job mechanism | OPEN_QUESTIONS §3 | open, a worker exists, no decision record | OPEN_QUESTIONS (stays); needed by feature 0004 |
| OQ-06 | Database schema organization | OPEN_QUESTIONS §3 | done (D-089, D-127) | leaves OPEN_QUESTIONS; the answer is in the decisions |
| OQ-07 | Work granularity and collections | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-08 | Canon and community modeling scope | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-09 | Reference schemes, stable identifiers, versification | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-10 | Historical date representation | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-11 | Character count definition | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-12 | Text alignment strategy | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-13 | Initial corpus selection | OPEN_QUESTIONS §3 | done (D-097) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-14 | Licensing policy and deployment mode | OPEN_QUESTIONS §3 | done (D-054, D-074) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-15 | Editorial content: authorship and sourcing | OPEN_QUESTIONS §3 | done (D-051) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-16 | Localized bibliographic metadata | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-17 | Translation fallback details | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-18 | Options for the preferred content language | OPEN_QUESTIONS §3 | unclear | **unclear**: due by M09, which was accepted (D-115); no text says whether the question is answered |
| OQ-19 | Persistence and sync of preferences | OPEN_QUESTIONS §3 | open, built with local storage, stated open | OPEN_QUESTIONS (stays); needed by the owner's confirmation; account sync with M16 |
| OQ-20 | Ancient language processing | OPEN_QUESTIONS §3 | unclear | **unclear**: due by M10, which was accepted (D-119); no text says whether the question is answered |
| OQ-21 | Original-language script handling in the UI | OPEN_QUESTIONS §3 | open, delegated default | OPEN_QUESTIONS (stays); needed by the owner's confirmation of the M05 defaults |
| OQ-22 | Fonts and font licensing | OPEN_QUESTIONS §3 | open, delegated default | OPEN_QUESTIONS (stays); needed by the owner's confirmation of the M05 defaults |
| OQ-23 | Tradition symbols and presentation order | OPEN_QUESTIONS §3 | open, delegated default | OPEN_QUESTIONS (stays); needed by the owner's confirmation of the M05 defaults |
| OQ-24 | UI prototype scope and demonstration data | OPEN_QUESTIONS §3 | unclear | **unclear**: the prototype it asks about is finished; still listed as awaiting confirmation |
| OQ-25 | Reader pagination unit and URL scheme | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-26 | Search implementation details | OPEN_QUESTIONS §3 | unclear | **unclear**: due by M10, which was accepted (D-119); no text says whether the question is answered |
| OQ-27 | Multilingual search behavior | OPEN_QUESTIONS §3 | unclear | **unclear**: the lexical part was due by M10, the semantic part by M11; neither is recorded as answered |
| OQ-28 | Hardware profile and AI model selection | OPEN_QUESTIONS §3 | open, partly answered by D-100 | OPEN_QUESTIONS (stays); needed by features 0003 and 0006 (model choice) |
| OQ-29 | Local inference runtime | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by features 0003 and 0004 |
| OQ-30 | Relationship taxonomy and review workflow | OPEN_QUESTIONS §3 | open, model part awaits sign-off | OPEN_QUESTIONS (stays); needed by feature 0006 |
| OQ-31 | AI output and response language | OPEN_QUESTIONS §3 | open, in principle D-049, mechanism open | OPEN_QUESTIONS (stays); needed by feature 0007 |
| OQ-32 | Verification without unit tests | OPEN_QUESTIONS §3 | done (D-050, D-141) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-33 | Version control and repository hygiene | OPEN_QUESTIONS §3 | done (D-048) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-34 | Project code license and public availability | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by any public release |
| OQ-35 | Parallel discourses and textual traditions | OPEN_QUESTIONS §3 | open, in principle D-071, modelling awaits sign-off | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-36 | Attestation data sources and status rules | OPEN_QUESTIONS §3 | open, in principle D-072, rules await sign-off | OPEN_QUESTIONS (stays); needed by the owner's sign-off of the M03 recommendations |
| OQ-37 | Timing of word-level translation analysis | OPEN_QUESTIONS §3 | done (D-073) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-38 | Phase 1 completion criteria | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by Phase 1 completion, after the MVP |
| OQ-39 | Review of provisional uk/ru textual-criticism terminology | OPEN_QUESTIONS §3 | unclear | **unclear**: due before M09 sign-off; D-115 accepted the wording, STATUS §4 still calls every term provisional |
| OQ-40 | Pali Text Society edition on GRETIL | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by import of the affected dataset (PTS) |
| OQ-41 | Sri Lanka Tripitaka Project (BJT) text | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by import of the affected dataset (BJT) |
| OQ-42 | AI processing of non-commercial sources (VRI, CBETA, Bingenheimer, Ṭhānissaro, … | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by AI processing of Buddhist sources |
| OQ-43 | INTF contact for NTVMR retrieval | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by import of the affected dataset (NTVMR) |
| OQ-44 | Commercial outlook | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by a change of the business model or public deployment |
| OQ-45 | Which use governs private local reading | OPEN_QUESTIONS §3 | done (D-094) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-46 | Display of rule-derived absent where text survives before review | OPEN_QUESTIONS §3 | done (D-095) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-47 | Character count for transcriptions with several reading layers | OPEN_QUESTIONS §3 | done (D-096) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-48 | Database key types | OPEN_QUESTIONS §3 | open, built, no decision record | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-49 | Host storage locations for source files and backups | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by the next release or backup change |
| OQ-50 | Migration execution in local development; database roles | OPEN_QUESTIONS §3 | open, partly resolved by D-092 | OPEN_QUESTIONS (stays); needed by the next release; database roles with N5 of feature 0003 |
| OQ-51 | Backend solution granularity | OPEN_QUESTIONS §3 | done (D-085) | leaves OPEN_QUESTIONS; the answer is in the decision |
| OQ-52 | Where justified integration tests live | OPEN_QUESTIONS §3 | open, answered by the owner in the M04A brief, no D-ID | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-53 | May Application reference the provider-independent EF Core package? | OPEN_QUESTIONS §3 | open, answered by the owner in the M04A brief, no D-ID | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-54 | PostgreSQL image and deployment files of the application database | OPEN_QUESTIONS §3 | open, built, confirmation open | OPEN_QUESTIONS (stays); needed by the owner's check of the ADR list |
| OQ-55 | Storage and hosting of future local AI processing | OPEN_QUESTIONS §3 | open, partly resolved by D-127 | OPEN_QUESTIONS (stays); needed by features 0003 and 0004 |
| OQ-56 | Publication of prepared analysis results to the public database | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by feature 0003 for similar passages, public deployment for the rest |
| OQ-57 | Query-time AI features in a public deployment | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by planning of semantic search or the assistant (M13, M14) |
| OQ-58 | Which use authorizes the M11 NLI results | OPEN_QUESTIONS §3 | open, N1 | OPEN_QUESTIONS (stays); needed by feature 0003 |
| OQ-59 | Recording D-121 on the main database | OPEN_QUESTIONS §3 | open, N2 | OPEN_QUESTIONS (stays); needed by feature 0003 |
| OQ-60 | pgvector in the unified database | OPEN_QUESTIONS §3 | open | OPEN_QUESTIONS (stays); needed by feature 0004 (executor design) |
| OQ-61 | A read-only role for the analysis reader | OPEN_QUESTIONS §3 | open, N5 | OPEN_QUESTIONS (stays); needed by feature 0003 |
| OQ-62 | Retiring the separate M11 store | OPEN_QUESTIONS §3 | open, N4 | OPEN_QUESTIONS (stays); needed by feature 0003 |
