# Provenance and Rights — ReligionTexts (M03, Prompt 03A)

**Status:** design proposal for owner review · **Date:** 2026-10-23
Related: [DOMAIN_MODEL §5.2](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN §7.1](PERSISTENCE_DESIGN.md) · [research/LICENSING_ASSESSMENT](../research/LICENSING_ASSESSMENT.md) · [research/RIGHTS_EVALUATION_TEMPLATE](../research/RIGHTS_EVALUATION_TEMPLATE.md) · [research/INITIAL_CORPUS §6](../research/INITIAL_CORPUS.md) · [DECISIONS D-028, D-074, D-076, D-084](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx). The policy algorithm and enforcement design are **[R] R-28**. **This design records research assessments and owner decisions; it makes no legal determination.**

## 1. Approved constraints

| Constraint | Decision |
|---|---|
| Provenance and licensing are recorded for every imported source; rights are evaluated **before** ingestion | [A] D-028, IMP-03 |
| Public domain, CC0, CC BY first; CC BY-SA, CC BY-NC and special terms individually; unclear rights catalogued, not ingested; uses assessed separately | [A] D-074 |
| SuttaCentral and Bilara datasets, their parallel mappings and mirrors are excluded from acquisition and from every use | [A] D-076 |
| **Rights are recorded per dataset version and edition, never only at the work level. Separate decisions for local storage, public display, redistribution, lexical indexing, embeddings, RAG/LLM inference, AI model training and commercial use. Unknown permission never means permission granted. Licence conditions, maintainer requests, technical access restrictions and owner-approved ingestion decisions are kept distinct. The model supports today's non-commercial operation and future differently licensed sources** | [A] D-084 |
| Translation editions, textual editions and transcriptions each carry their own rights and provenance | [A] LIB-21 |

## 2. Provenance chain

```
SourceRepository ─► Dataset ─► DatasetVersion ─► SourceFile (SHA-256)
                                    │
                                    ▼
                                ImportRun (adapter + version + configuration, validation report)
                                    │
                                    ▼
                         TextVersionRevision ─► divisions, segments, locators
                                    │
                                    ▼
                derived data (projections, attestations, search, embeddings, AI results)
                each with method/version and the revision it came from
```

- **Text:** every segment belongs to a revision; every revision lists its contributing dataset versions and the import run that produced it (INT-02 acceptance 3: no text version without a source record).
- **Claims** (dates, attributions, witness facts, canonical status, parallels, attestations) carry a `ProvenanceRef`: a dataset version with a locator, a citation to a `BibliographicReference`, or *editorial* (project-authored, with review status).
- **AI results** carry the analysis run, model and version, configuration, prompt or method version, inputs (revision + passage range + layer) and a **rights snapshot** (§6.3).
- **Witness metadata from the NTVMR metadata API** is RC (LICENSING_ASSESSMENT C2). Until the INTF clarifies (OQ-43), witness records are entered as **cited facts** (citation to the INTF *Liste* as a bibliographic reference), not as a bulk import of that dataset.

## 3. Dataset versions and checksums

| Anchor | Sources (SOURCE_FORMAT_ANALYSIS §8) | Recorded as |
|---|---|---|
| Git commit SHA | CNTR, SBLGNT, RP2018, Coptic SCRIPTORIUM, VRI (`05d5d3c`), CBETA XML (`dbdea41`) | `dataset_version.anchor_kind = commit` |
| API data release | CBETA API `2026R2`; NTVMR `versionHash` (format still to inspect) | `api_release` |
| HTTP `Last-Modified` | GRETIL files, eBible zips | `last_modified` |
| Package metadata and signatures | eBible `signature.txt.asc` + `keys.asc` | `package_date`; signature verified at acquisition where available |

- Every acquired file gets a **SHA-256**; identical bytes are detected (IMP-04).
- **Terms are re-checked before each re-import** (`rights_evaluation.review_on`). Changed terms create a new evaluation that supersedes the old one; the old one stays for traceability.

## 4. Licence model

### 4.1 `RightsEvaluation`

One evaluation per dataset (optionally scoped to one dataset version when terms changed between versions). It mirrors the RIGHTS_EVALUATION_TEMPLATE:

| Part | Content |
|---|---|
| Identity | Dataset, layers evaluated (printed edition, digital input, acquired file), underlying printed edition, digital input |
| Terms | Licence identifier (SPDX where it exists), terms URL, **verbatim statements** with retrieval dates, copyright holders as stated, conflicts between statements (described, never resolved silently), third-party statements (labelled) |
| Conditions | Attribution string to display; non-commercial (with the maintainer's definition of commercial, if any, for example dhammatalks.org); share-alike and its trigger; no-derivatives / verbatim only; keep notice or header; no substantive change (CBETA); sync obligations (VRI, tipitaka.lk); trademark rules (WEB) |
| **Eight usage decisions** | One `UsageDecision` per use with an assessment and a one-line reason |
| Outcome | Classification (VS, CS, RC, EX, NS, IE), evaluator, date, review date |

**Assessment codes** (LICENSING_ASSESSMENT §2): `Y`, `Y-NC`, `Y-SA`, `Y-NC-SA`, `Y-V`, `?` (unknown), `N`, `EX`.

**The eight uses** (D-084): `LocalStorage`, `PublicDisplay`, `Redistribution`, `LexicalIndexing`, `Embeddings`, `LlmInference` (RAG and non-training analysis), `ModelTraining`, `CommercialUse`. They refine the four permissions of D-074 (storage, public display, redistribution, AI processing): AI processing is split into embeddings, LLM inference and training, and lexical indexing and commercial use get their own decisions.

### 4.2 Four kinds of rights-related facts, kept apart (D-084)

| Kind | Example from M02 | Stored as | Effect |
|---|---|---|---|
| **Licence conditions** (legal terms) | CBETA CC BY-NC-SA 3.0 TW + statement; Ṭhānissaro CC BY-NC 4.0; SBLGNT CC BY 4.0 | `RightsEvaluation` usage decisions and conditions | Determine what is permissible at all |
| **Maintainer requests** (not licence conditions) | VRI asks users to keep in sync with corrections; STEPBible asks not to redistribute raw files; SuttaCentral's AI requests | `MaintainerRequest` on the repository or dataset, with the uses it concerns | **Honoured by default**: the affected uses are denied unless an authorization explicitly acknowledges the request with a reason. SuttaCentral's requests led to the exclusion D-076 |
| **Technical access restrictions** | NTVMR robots.txt disallows `/community/vmr/api/` and asks bulk consumers to contact the INTF; CBETA API asks for a `Referer` header; crawl delays | `AccessRule` on the repository, each *open* or *satisfied* with evidence (for example the INTF contact record) | Govern **acquisition** only. The acquisition command refuses while a required rule is open (OQ-43) |
| **Owner decisions** | Corpus approval (OQ-13); acceptance of non-commercial terms; the AI-processing decision for VRI and CBETA (OQ-42) | `UsageAuthorization` per dataset and use: *pending*, *approved*, *refused*, with basis and decision reference | Required for every use (§5) |

## 5. Usage policy (deny by default) — [R] R-28

`UsagePolicy` is a pure domain service in Sources. It computes a verdict for (dataset, use, deployment profile).

```
Verdict(dataset, use, profile):
  if dataset matches a SourceExclusion                     → Denied("excluded", D-076)
  evaluation := current RightsEvaluation(dataset)
  if evaluation is none                                     → Denied("no rights evaluation")      (IMP-03)
  decision := evaluation.Decision(use)
  if decision.Assessment in {N, EX}                         → Denied("not permitted by terms")
  if profile.Commercial and decision forbids commercial use → Denied("non-commercial terms")
  if an open MaintainerRequest concerns this use and is not acknowledged → Denied("maintainer request")
  authorization := UsageAuthorization(dataset, use, evaluation)
  if authorization is not Approved                          → Denied("owner decision pending" | "refused")
  if decision.Assessment = ?  and authorization.Basis is not
       (RightsHolderConfirmation | OwnerAcceptanceWithRationale) → Denied("unknown permission")
  → Allowed(conditions = evaluation.Conditions ∪ authorization.Conditions)
```

- **Unknown never means granted.** A `?` assessment is allowed only with an explicit, reasoned owner authorization or a written confirmation from the rights holder (D-084, OQ-42).
- **Every use needs an owner authorization.** For a fully open dataset (R1 in INITIAL_CORPUS) the owner's corpus approval creates the authorizations for all permitted uses at once. No dataset is authorized today (OQ-13).
- **Deployment profile.** Phase 1 runs as `PrivateLocal, NonCommercial` (D-054). Reading is not a ninth use: in this profile it is private research use and checks `LocalStorage`; a future `Public` profile checks `PublicDisplay` as well. Whether private reading should also require `PublicDisplay` is **[O] OQ-45**. Changing the profile recomputes every verdict.
- **Several contributing datasets** (for example a text and an annotation layer): the verdict for a revision is the **most restrictive** verdict over its datasets, and conditions are combined.

## 6. Enforcement

### 6.1 Where the gate applies

| Use | Enforcement point | Mechanism |
|---|---|---|
| Acquisition | `RecordDatasetVersion`, acquisition jobs | `SourceExclusion` and open `AccessRule`s block it |
| `LocalStorage` | Ingestion: storing raw files and content; `PublishRevision` (I-06) | Gate in the command; without it the dataset stays catalogue-only |
| Reading (private) | Reader and library queries | Queries join `corpus.v_version_usage`; restricted versions are absent from selectors and availability counts (LIB-15) |
| `PublicDisplay` | Public deployment profile | Same join with the public reading rule (SEC-04) |
| `LexicalIndexing` | Search projection jobs; search queries | Jobs select only allowed revisions; queries filter again |
| `Embeddings` | Embedding jobs; candidate retrieval | Jobs select allowed revisions; retrieval filters units whose verdict is still allowed |
| `LlmInference` | Analysis runs; explanation localization; Phase 3 RAG retrieval | Gate checks **every input passage**; a run needing a denied input does not start for that pair |
| `ModelTraining` | No feature exists | Denied for all datasets; recorded for completeness |
| `Redistribution` | Export features (future), public dataset dumps | Gate in the export command |
| `CommercialUse` | Deployment profile | A commercial profile denies every NC dataset (LICENSING_ASSESSMENT §6) |

### 6.2 Defence in depth

1. **Selection:** jobs and queries read `sources.v_effective_usage` (per dataset) or `corpus.v_version_usage` (per text version), so denied material is never selected.
2. **Execution check:** right before calling an AI port, an indexer or an exporter, `IUsageGate.Ensure(revisionIds, use)` re-checks the verdict and throws *forbidden by rights* with the reason.
3. **Snapshot:** every derived artefact (search projection batch, embedding, AI result) records the evaluation and authorization IDs it was produced under.

### 6.3 Conditions travel with outputs

- **Attribution:** the reader's *About this text* shows the required attribution string; AI results that quote or rely on a passage list the attribution of its dataset (CC guidance, LICENSING_ASSESSMENT §1).
- **Share-alike:** AI results derived from SA datasets (CNTR, CBETA) carry an SA flag, which matters once outputs are shared publicly.
- **Keep notice / no substantive change:** the CBETA statement and version information stay attached to any redistributed CBETA text.
- **Trademark:** the WEB name is used only for the unchanged text. Authentic content is never changed, so the label stays correct; derived projections are never labelled as "World English Bible" text.

### 6.4 When rights change

A stricter new evaluation, a refused authorization or a new exclusion triggers a *recompute effective usage* job. Then:
- derived data for newly denied uses is **purged** (embeddings, search projections) or **withdrawn** (AI results marked *withdrawn: rights*, hidden but kept for audit);
- a text version whose storage is denied is **withdrawn from reading**. Deleting stored content is a destructive operation that needs the owner's explicit confirmation (CLAUDE.md).

## 7. Unknown, restricted and excluded sources

| Situation (example) | Records kept | Text stored? | UI |
|---|---|---|---|
| Conflicting terms (PTS on GRETIL, OQ-40) | Repository, dataset, evaluation (RC), `Publication` *catalogued only*, citations, page locators | **No** | Cited as a locator in alignments and citations |
| Unclear basis (SLTP/BJT, OQ-41) | As above (RC) | No | Catalogue only |
| Licence permits reading, AI terms silent (VRI, OQ-42) | Full evaluation; reading and indexing authorizable; embeddings and LLM *pending* | Yes, once authorized | Readable; AI sections show "AI processing not permitted for this text version (rights unresolved)" |
| Acquisition needs contact (NTVMR, OQ-43) | Evaluation (CS); `AccessRule` *open* | Not until the rule is satisfied | — |
| Excluded by owner decision (SuttaCentral, Bilara, mirrors: D-076) | `SourceExclusion` with patterns and decision reference | **Never** | — |
| Image archives (D-066) | `ArchiveLink` on witnesses | No | External links only |

## 8. MVP datasets (research assessments, LICENSING_ASSESSMENT §3)

Assessments are taken from M02. **Authorizations are all pending** until the owner approves the corpus (OQ-13) and the permissions in OQ-40–OQ-43.

| Dataset | Store | Disp. | Redist. | Lex. | Emb. | LLM | Train | Com. | Authorization needed besides corpus approval |
|---|---|---|---|---|---|---|---|---|---|
| NTVMR transcriptions (C1) | Y | Y | Y | Y | Y | Y | Y | Y | INTF contact (access rule, OQ-43) |
| CNTR (C3) | Y | Y-SA | Y-SA | Y | Y-SA | Y-SA | Y-SA | Y-SA | — |
| SBLGNT (C4), RP2018 (C5) | Y | Y | Y | Y | Y | Y | Y | Y | — |
| WEB, Synodal, Kulish/Puluj (C6–C8) | Y | Y | Y | Y | Y | Y | Y | Y | — (WEB trademark condition) |
| Coptic SCRIPTORIUM Thomas (C9), Mattison (C10) | Y | Y | Y | Y | Y | Y | Y | Y | — |
| VRI (B2) | Y-NC | Y-NC | Y-NC | Y-NC | ? | ? | ? | N | Acceptance of NC terms; **AI decision (OQ-42)** |
| CBETA (B5) | Y-NC | Y-NC | Y-NC-SA | Y-NC | Y-NC (?) | Y-NC-SA (?) | ? | N | Acceptance of NC and SA terms; AI handling recorded (OQ-42) |
| Bingenheimer catalogue (B6) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | ? | N | Acceptance of NC terms |
| Ṭhānissaro (B8) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | N | Acceptance of NC terms |
| PTS on GRETIL (B1) | ? | ? | ? | ? | ? | ? | ? | ? | PTS clarification (OQ-40); until then reference only |

A cell "Y-NC (?)" from the research is stored as the conservative assessment plus the uncertainty note, and needs an explicit authorization like any `?`.

## 9. Future operation

- **Public deployment:** switch the profile to `Public`; verdicts are recomputed; versions without `PublicDisplay` disappear from public views; attribution and SA conditions become visible obligations (SEC-04, OQ-34).
- **Commercial use:** switch the profile to `Commercial`; NC datasets are denied. Per LICENSING_ASSESSMENT §6 the Christianity MVP sources allow commercial use; the Buddhism MVP sources do not (OQ-44).
- **Differently licensed sources** need no model change: a new evaluation with its own eight decisions and conditions.
