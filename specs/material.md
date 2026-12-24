# Material for later specs

What the archived roadmap held for features that have no spec yet. Collected on 2026-12-24, nothing added. When a spec is written, its part moves there and is deleted here. Decisions are only named; their wording is in [DECISIONS](../docs/DECISIONS.md).

Criteria ids are those of the [phase 2 map](../docs/history/phase-2-map.md#8-criteria-of-open-milestones).

## Shared by 0005, 0006 and 0007 (M12, semantic analysis)

- **M12-1, not divided yet:** CAI-08, CAI-09, CAI-12, CAI-13, CAI-17, CAI-18, RDR-11 and INT-04 to INT-06 pass. The CAI-17 evaluation checks the outputs against INT-09, TXH-03 and TRA-02. One criterion covers three features; each of the three specs takes its requirements from it.
- Scope of M12: classification of candidates with local models; explanations of relationships between passages with evidence and provenance (D-056); structured results independent of language and localized explanations (D-049, CAI-18, R-18; to be reconciled with a public server without AI, D-101, OQ-31); reanalysis and superseding; evaluation of quality and the final taxonomy (OQ-30).
- No further pilot with 40 verses; the intended scope is all 3,779 verses, which permits no computation (D-130). Rights per source and use (D-131). Scope by catalogue relations (D-137). Citations from an allowed set, with coordinates (D-138). Relationships between works are separate research (D-139). No scheduled reruns (D-140).
- Questions to answer: OQ-28 (generation model), OQ-30, OQ-31, OQ-56 for analysis results.

## 0004: local executor (D-135, D-136, D-144)

- **M12-4:** before bulk processing, verify a short timed run, manual pause and resume, forced interruption and a laptop reboot with both assistants closed. The worker stays idle until it is resumed, releases the GPU on stop and completes the sample without missing, repeating or duplicating work.
- The owner's constraints for local runs:
  - A local Docker worker with controls the owner can use without Claude, Codex or external API keys. Start or resume for a duration, until a local deadline or until completion. Progress by model and stage, remaining work and failures.
  - On a manual pause, finish the current unit and stop. At the time limit, take no new work and safely interrupt the unfinished unit. Release the GPU on stop. After a reboot or Docker restart, wait for the owner with a new time budget.
  - Progress is stored in PostgreSQL by input revision, configuration, model, stage and unit. Context spans and verse extractions are tracked separately for Gemma and Qwen; then their outputs are compared and disagreements recorded.
  - A result and its completion marker are committed together. Interrupted units are recovered. Completed units are skipped on resume; no duplicates.
- The roadmap's "allow retrying failed items separately" was read under D-136: no skipping, manual resume after the correction. Since D-144 a transient failure is retried first.
- OQ-05, OQ-29, OQ-55 and OQ-60 are answered here. O-3 blocks real runs.

## 0005: speaker determination (D-128)

- Speakers from preceding context, changes of participants and nested quotations. Before the context analysis one cloud model verifies all passages in batches with progress. First and verified result, reviewer, reasons and uncertainty are kept. Verification of unchanged input is reused.
- O-2 blocks it: no permission for a cloud model exists.

## 0006: context analysis with two models, and reconciliation (D-129, D-132)

- Two independent pipelines, Gemma 4 12B and Qwen3.5-9B, share only the verified speakers. Each builds its own analysis of the passage and extracts zero or more statements of the types instruction, idea and event. A missing output differs from an empty result.
- Reconciliation: an algorithm finds clear agreement, one cloud model reviews doubts, the owner decides the rest. Overlapping citations alone are not agreement.
- O-2 and O-3 block it. The pilots D-124 to D-126 give no permission for the whole text.

## 0007: normal and research modes (D-133, D-134)

- **M12-2:** no unlabelled AI output exists.
- **M12-3:** the owner has reviewed sample outputs and the complete relationships UI. Published claims and AI proposals are distinguishable, also where both support an item (RDR-25, D-110, D-111).
- The complete experience of text relationships: type, attributed published research, AI proposals, explanations in context, uncertainty and "How was this generated?" (RDR-25). The design gate D-111 comes before the implementation: concept, scenarios, provisional types, evaluation approach and mockup.
- Permissions for published parallels are checked per source (D-110, D-111).

## Later goals

No feature exists for them. The owner decides whether and when each becomes one.

| Goal | Scope in the roadmap | Criterion |
|---|---|---|
| M13 comparative research | Thematic and conceptual comparison, *Related concepts*, translation against original, semantic and hybrid search; candidates: parallel reading, variant apparatus, word alignment, attestation timeline, lexical views, relationship graphs. SRCH-13, SRCH-14, SRCH-16, CAI-14, CAI-16, RDR-12, RDR-19 to RDR-21, TXH-06, TRA-03, TRA-04, TL-10, UX-17. Search at query time: OQ-57 | Defined when it is planned |
| M14 AI Research Assistant | Questions over the corpus with citations, epistemic categories, verification of citations. OQ-57 | **M14-1:** RA-01 to RA-11 pass. The example questions are answered with verifiable citations or with the statement that the evidence is insufficient. No answer says which religion is true or what to believe (INT-09, D-058) |
| M15 Hindu corpus | Select texts and editions, sources and licences, reference schemes, Devanagari or IAST, import, tradition page | **M15-1:** the selected corpus is browsable and readable, with original-language texts, witnesses and translations where licensed; rendering verified on imported passages; LIB-18 holds against the existing model |
| M16 accounts and preference sync | Authentication, roles, opt-in sync, admin operations, personal-data policy | **M16-1:** SEC-07 to SEC-09, USR-01, USR-02, L10N-13 and J-20 pass. Anonymous local use keeps working |
| M17 UI test automation | Evaluate Playwright for .NET, automate the MVP journeys, document local runs | **M17-1:** INF-13 passes. J-01 to J-07, J-11 to J-18, J-21 and J-22 run as automated UI tests |

**Phase 1 completion** is separate from the MVP (M01 to M12) and has no criteria yet (D-070, OQ-38). A documented gap in research never counts as an implemented work.
