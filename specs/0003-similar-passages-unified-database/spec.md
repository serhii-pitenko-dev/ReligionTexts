---
id: 0003-similar-passages-unified-database    # dependencies live only in specs/queue.md
status: draft          # draft | approved
approved:              # date, set by the architect only after the user's explicit approval
---
# Similar passages (M11) and the unified database (M12.1): acceptance, transfer, release

> Draft of 2026-12-24. It only collects requirements, criteria and known defects that existed before, each with its source. Nothing here is new, nothing is approved. Work starts with `/architect 0003` after feature 0002.

## Problem
M11 computed similar passages for the four Gospels of the Russian Synodal text and shows them on a review stand. They are not accepted and not on the site. Their results lie in a separate database, while the owner decided on one database (D-127). The new schemas and the transfer tools exist in `main` and were tested only on synthetic databases. The runbook for the transfer cannot be executed as written (see *Known defects*).

## Scope
- In scope: acceptance of M11; the transfer of its results into the application database on the stand; the reader on the unified schemas; the correction of the runbook; later the release on the main site.
- Out of scope: the local executor (0004), speaker determination (0005), classification and explanations by two models (0006), normal and research modes (0007), publication for a public server (OQ-56), new computation of any model (D-140).

## Requirements
Copied from [REQUIREMENTS](../../docs/REQUIREMENTS.md); all approved unless marked.

| Id | Requirement | Acceptance in REQUIREMENTS |
|---|---|---|
| CAI-01 | Phase 1 AI features run on local inference (D-018) | Works with no cloud AI |
| CAI-02 | AI sits behind application interfaces (D-030) | Replacing the runtime or model changes only infrastructure and configuration |
| CAI-03 | Embeddings come from a multilingual model for the analysis units of published versions | All units of the configured versions have them; generation is a background job with progress |
| CAI-04 | Embeddings are stored apart from text with their configuration | Every vector names configuration and revision; deleting all embeddings leaves the texts untouched |
| CAI-05 | Several configurations, reindexing (Should) | New beside old; switching never mixes embedding spaces; a reindex job exists |
| CAI-06 | Candidates within a work, across works, traditions and languages | Retrieval in each scope where data exists; scores compared only inside one configuration |
| CAI-07 | Analysis units can be ranges or context windows (D-026) | The strategy is configurable and results map back to passages |
| CAI-10 | Relationships are stored | Opening a passage reads stored results and never starts inference (D-031) |
| CAI-11 | Analysis runs in the background | Status, progress, retries and recovery after a restart (D-032, now D-144) |
| CAI-15 | A passage without analysis says so | An empty list never implies "no relationships exist" |
| RDR-10 | Section *Similar passages* | Each item shows work, reference, tradition, language, basis and an AI label; opens its passage; passages without analysis are marked |
| INF-07 | The local AI runtime is replaceable | Endpoint and models come from configuration. Recommended: without the runtime the library works and AI features show *unavailable* |

**The owner's request of 2026-12-14, text similarity.** In each model tab two groups replace the single ranked list, apart from parallels attested by sources:
1. *Similar meaning*: the three strongest passages that express the same idea. Shared wording alone is not enough.
2. *Opposite meaning*: the three strongest passages with a directly opposing claim about the same subject under comparable conditions. Context, speaker and negation are checked. A low score or an unrelated topic is not opposition.

The groups are ranked independently and share no passage. Each result links to its passage and is labelled as a suggestion of AI. With fewer than three credible candidates only those are shown, with the shortfall. "No credible matches" and "not analysed yet" are different states.

**Owner decisions on the design:** D-123 (reader design, raw score, FRIDA as default, three models selectable), D-110 (published research and AI proposals stay distinguishable), D-127 (one database, functional schemas).

**Design gate, D-111.** Before the complete text relationships experience is built, the owner sees the concept, scenarios, provisional relationship types, evaluation approach and mockup. D-123 approved the reader design for model suggestions only. Whether the rest of the gate belongs to this feature or to 0007 is an open question below.

## Rights and provenance

| Source | Use (storage, reading, index, embeddings, LLM, cloud, display) | Permission (D-ID) | Conditions |
|---|---|---|---|
| `ebible-russyn`, four Synodal Gospels, 3,779 verses | embeddings | D-121 | Local, non-commercial, these revisions, the three named models. Recorded on the stand only |

- Judgments of language inference for the same texts: **no permission recorded** (N1).
- D-121 excludes LLM inference, publication and a release to the main site.
- AI output of this feature: labelled as suggestions of a model; every row names run, configuration, model revision and input hash.

## Acceptance criteria
From ROADMAP M11 and M12.1 and from [runbook §3](../../docs/M12_1_MIGRATION_RUNBOOK.md#3-quantified-acceptance-criteria), with the ids of the [phase 2 map](../../docs/history/phase-2-map.md#8-criteria-of-open-milestones). The methods in brackets are proposals. Before approval each one gets the form given / when / then, one behaviour each.

- M11-1 [one-off]: CAI-01 to CAI-07, CAI-10, CAI-11, CAI-15 and RDR-10 pass.
- M11-2 [test]: Embeddings are stored apart from the text, and reindexing works.
- M11-3 [test]: Library features keep working when the AI runtime is down (INF-07).
- M11-4 [manual]: Both groups are verified on desktop and mobile: three matches plus three opposites, sparse or empty groups, and unrelated or merely similar-sounding passages that must be excluded.
- M12.1-1 [one-off]: The canonical digest of the target equals the export manifest in all 21 tables, by count and SHA-256, 2,693,434 rows, inside the load transaction and again by `verify.sh`. Expected rows per table: runbook §3.
- M12.1-2 [one-off]: 11,337 segment vectors and 5,151 context vectors are bit-identical.
- M12.1-3 [one-off]: The three probabilities of all 1,156,604 judgments and the scores are exact.
- M12.1-4 [one-off]: The digest of the source after the load equals the digest at export.
- M12.1-5 [one-off]: The 19 checks of `sql/verify-target.sql` report 0 violations.
- M12.1-6 [one-off]: For Matt.5.44, Mark.12.31, Luke.6.27 and John.13.34 the top 10 per other Gospel, recomputed from the stored vectors, equals the source within 1e-5, with changes of rank only inside ties, and equals the stored candidates.
- M12.1-7 [one-off]: For all 3,779 passages the old reader and the reader on the unified schemas both answer 200 with byte-identical JSON.
- M12.1-8 [one-off]: `scripts/smoke.ps1` passes against the switched API and `/health/ready` answers 200.
- M12.1-9 [one-off]: Exactly one `processing.analysis_import` exists, with the manifest SHA-256 of the export.

## Known defects of the runbook
Findings AP-13 (blocker) and AP-14 (major) of the external review of 2026-12-24, checked against the files. The spec and plan stages have to solve them; the solutions named are proposals of the review.

**AP-13: the sequence cannot pass as written.**

| Defect | Checked in |
|---|---|
| Stages 1 and 3 expect `preflight.sh` to pass, but it already requires the migration, the analysis tables and the rights, and the migration comes in stage 6 | `preflight.sh:40-49`, `:63-82` |
| The rehearsal of stage 5 restores the backup of stage 2, taken before the rights of stage 3. If N1 needs a new permission, the copy lacks it | runbook §5 |
| Stage 3 applies new permissions with the CLI of the "current" image, N2 says the "new" image. A running image reads the curated files published inside it, not edited files on the host. The M10 tree has no D-121 entry | `Program.cs`, the `Curation` items of the Api project file, `git show m10-released` |
| `scripts/smoke.ps1` accepts three exact sets of permitted uses. None has LLM inference, one possible result of N1 | `scripts/smoke.ps1:109-113` |
| The independent review named in stage 0 belonged to a coordinator that no longer exists | runbook, header and §5 |

*Proposed by the review:* name a reviewer the owner accepts; split the read-only inventory from the readiness check after the migration; rehearse the complete sequence including the rights with a pinned CLI that contains the exact records; test the exact expected rights of the chosen N1 case; keep acceptance of M11, writes on the stand, the main release and the retirement of the old store apart; keep the rollback until the main site is accepted.

**AP-14: the API comparison can pass falsely.**

| Defect | Checked in |
|---|---|
| `api-sweep.sh` compares two addresses without checking that they are different readers. The same address twice passes | `api-sweep.sh:17`, `:32-37` |
| It accepts any passage list longer than zero; 3,779 is not required | `api-sweep.sh:26` |
| Two identical "unavailable" answers count as equal. The number of analysed passages is only noted | `api-sweep.sh:37`, `:47` |
| Bodies of equal answers are deleted, so the stored reference that stage 8 needs does not exist | `api-sweep.sh:43` |

*Proposed by the review:* pin the identity of both readers; check the complete ordered list of keys and the distribution of states; keep a hash per passage from the known reader, or a verified independent reference API; fail on missing keys or an unexpected fallback.

## Constraints and assumptions
- Constraints: no new computation of any model (D-140); the source store is only read; the load is one transaction; no texts to a cloud service (D-131); a stage that writes needs the owner's own approval.
- Decisions that apply: D-018, D-026, D-030, D-031, D-110, D-111, D-121, D-123, D-127, D-131, D-140, D-144; ADR 0004, 0008.
- Trial build (only for architecture changes): to be decided at the spec stage.
- Assumptions that can change the design: the row counts, sizes and image ids of the runbook are of 2026-12-24 and are read again before use (`verified` on that day).
- Feasibility checks for the plan stage: load time, peak disk and WAL size, which the runbook only estimates.

## Release
Changes: a new API image, the migration `20261224092632_UnifiedAnalysisSchemas`, permissions and analysis rows. Stand first, main site later, each with its own approval (N3). Backup and rollback: runbook §5 to §7, after correction. The main site has no way to show similar passages before that release: its image has no such route.

## Open questions
- N1, [OQ-58](../../docs/OPEN_QUESTIONS.md#oq-58--which-use-authorizes-the-m11-nli-results): which permission covers the inference judgments.
- N2, [OQ-59](../../docs/OPEN_QUESTIONS.md#oq-59--recording-d-121-on-the-main-database): recording D-121 on the main database.
- N3: approval of the release.
- N4, [OQ-62](../../docs/OPEN_QUESTIONS.md#oq-62--retiring-the-separate-m11-store): when the separate store is retired.
- N5, [OQ-61](../../docs/OPEN_QUESTIONS.md#oq-61--a-read-only-role-for-the-analysis-reader): a read-only role for the reader.
- [OQ-56](../../docs/OPEN_QUESTIONS.md#oq-56--publication-of-prepared-analysis-results-to-the-public-database): publication of similar passages. Stays open; the feature publishes nothing.
- OQ-28, OQ-29 and OQ-55: what M11 had to answer about model, runtime and storage, and what stays open.
- Which part of the design gate D-111 belongs here.
- CAI-06 names scopes across traditions and languages, CAI-11 a background job with retries, CAI-05 a reindex job. M11 has results for one text and ran as local scripts. Whether these are accepted as they are, or move to 0004, is for the owner.
