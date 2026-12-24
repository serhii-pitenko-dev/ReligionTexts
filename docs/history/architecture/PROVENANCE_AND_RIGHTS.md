# Provenance and Rights — ReligionTexts (M03)

**Status:** revised after the owner decisions D-090, D-093, D-094 and D-097 · first authorized dataset and implementation notes in §10 (D-102, D-103, 2026-10-26) · **Date:** 2026-10-23
Related: [DOMAIN_MODEL §5.2](DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN §7.1](PERSISTENCE_DESIGN.md) · [research/LICENSING_ASSESSMENT](../research/LICENSING_ASSESSMENT.md) · [research/RIGHTS_EVALUATION_TEMPLATE](../research/RIGHTS_EVALUATION_TEMPLATE.md) · [research/INITIAL_CORPUS §6](../research/INITIAL_CORPUS.md) · [DECISIONS D-028, D-074, D-076, D-084, D-094, D-097](../DECISIONS.md)

**Markers:** **[A]** approved (D-xxx) · **[R]** recommendation (R-xx) · **[O]** open (OQ-xx). The enforcement mechanism is **[R] R-35**. **This design records research assessments and owner decisions; it makes no legal determination.**

## 1. Approved constraints

A summary only: each row is a short reminder, and the linked record is canonical, with its full wording, qualifications and rationale ([ARCHITECTURE_DECISIONS](ARCHITECTURE_DECISIONS.md) for architectural decisions, [DECISIONS](../DECISIONS.md) for the others). The sections below explain how this design applies them.

| Constraint | Decision |
|---|---|
| Provenance and licensing recorded for every imported source; rights evaluated **before** ingestion | [A] [D-028](../DECISIONS.md#d-028), IMP-03 |
| Public domain, CC0, CC BY first; other terms individually; unclear rights catalogued, not ingested | [A] [D-074](../DECISIONS.md#d-074) |
| SuttaCentral and Bilara datasets, their parallel mappings and mirrors are excluded from acquisition and every use | [A] [D-076](../DECISIONS.md#d-076) |
| Rights per dataset version and edition, never only per work. **Unknown permission never means permission granted.** The kinds of rights-related facts are kept apart (§4.3) | [A] [D-084](../DECISIONS.md#d-084) |
| **PrivateReading is a usage type separate from PublicDisplay**; it requires the appropriate storage and private-reading rights | [A] [D-094](../DECISIONS.md#d-094) |
| Restrictions are enforced through **explicit application policies**, not module boundaries | [A] [D-090](ARCHITECTURE_DECISIONS.md#d-090) |
| Permissions are recomputed synchronously when practical; unknown rights stay denied by default | [A] [D-093](ARCHITECTURE_DECISIONS.md#d-093) |
| The M02 corpus is the **target MVP scope**, not a blanket authorization to import every dataset | [A] [D-097](../DECISIONS.md#d-097) |
| Each translation edition, textual edition and transcription carries its own rights and provenance | [A] LIB-21 |

## 2. Provenance chain

```
SourceRepository ─► Dataset ─► DatasetVersion ─► SourceFile (SHA-256)
                                    │
                                    ▼
                                ImportRun (adapter + version + configuration, validation findings)
                                    │
                                    ▼
                         TextVersionRevision ─► divisions, segments, locators
                                    │
                                    ▼
                derived data (counts, attestations, search data, embeddings, AI results)
                each with its method/version and the revision it came from
```

- **Text:** every segment belongs to a revision; every revision lists its contributing dataset versions and its import run (INT-02: no text version without a source record).
- **Claims** (dates, attributions, witness facts, canonical status, parallels, attestations) carry a provenance reference: a dataset version with a locator, a citation to a bibliographic reference, or *editorial* (project-authored, with review status).
- **AI results** (M11+) carry the analysis run, model and version, configuration, prompt or method version, inputs (revision + passage range + layer) and the usage verdicts they were produced under.
- **Witness metadata from the NTVMR metadata API** is RC (LICENSING_ASSESSMENT C2). Until the INTF clarifies (OQ-43), witness records are entered as **cited facts** (citation to the INTF *Liste*), not as a bulk import of that dataset.

## 3. Dataset versions and checksums

| Anchor | Sources (SOURCE_FORMAT_ANALYSIS §8) | Recorded as |
|---|---|---|
| Git commit SHA | CNTR, SBLGNT, RP2018, Coptic SCRIPTORIUM, VRI (`05d5d3c`), CBETA XML (`dbdea41`) | `anchor_kind = commit` |
| API data release | CBETA API `2026R2`; NTVMR `versionHash` (format still to inspect) | `api_release` |
| HTTP `Last-Modified` | GRETIL files, eBible zips | `last_modified` |
| Package metadata and signatures | eBible `signature.txt.asc` + `keys.asc` | `package_date`; signature checked at acquisition where available |

Every acquired file gets a SHA-256. Terms are re-checked before each re-import; changed terms create a new evaluation that supersedes the old one, which is kept.

## 4. Licence model

### 4.1 Aggregates **[R] R-35**

- **`Dataset`** is the aggregate root for its **versions** (with files), its **rights evaluations** and its **usage authorizations**. The verdict for a use needs the current evaluation and the authorizations together, so they change in one place and one transaction.
- **`SourceRepository`** holds access rules and maintainer requests.
- **`source_exclusion`** is a plain table of patterns with the decision reference (D-076). It needs no aggregate.
- **`BibliographicReference`** holds cited scholarship and catalogues.

### 4.2 Rights evaluation

One evaluation per dataset (optionally per dataset version when terms changed). It mirrors the RIGHTS_EVALUATION_TEMPLATE:

| Part | Content |
|---|---|
| Identity | Dataset; layers evaluated (printed edition, digital input, acquired file) |
| Terms | Licence identifier (SPDX where it exists), terms URL, **verbatim statements** with retrieval dates, holders as stated, conflicts described (never resolved silently), third-party statements labelled |
| Conditions | Attribution string; non-commercial (with the maintainer's definition of commercial, if any); share-alike and its trigger; no-derivatives / verbatim only; keep notice; no substantive change (CBETA); sync obligations (VRI, tipitaka.lk); trademark rules (WEB) |
| **Nine usage decisions** | One per use, with assessment and a one-line reason |
| Outcome | Classification (VS, CS, RC, EX, NS, IE), evaluator, date, review date |

**Assessment codes** (LICENSING_ASSESSMENT §2): `Y`, `Y-NC`, `Y-SA`, `Y-NC-SA`, `Y-V`, `?` (unknown), `N`, `EX`.

**The nine uses** (D-084, D-094): `LocalStorage`, `PrivateReading`, `PublicDisplay`, `Redistribution`, `LexicalIndexing`, `Embeddings`, `LlmInference` (RAG and non-training analysis), `ModelTraining`, `CommercialUse`.

**Private reading [R] R-39:** *private* means display to the local operator only. Any display to other people, including a small invited group in a later multi-user deployment, counts as public display until the owner decides otherwise. M02 did not assess private reading separately; for existing datasets it starts from the storage assessment and is reviewed when each dataset's rights record is created.

### 4.3 Four kinds of rights-related facts, kept apart (D-084)

| Kind | Example from M02 | Stored as | Effect |
|---|---|---|---|
| **Licence conditions** | CBETA CC BY-NC-SA 3.0 TW + statement; Ṭhānissaro CC BY-NC 4.0; SBLGNT CC BY 4.0 | Rights evaluation: usage decisions and conditions | What is permissible at all |
| **Maintainer requests** (not licence conditions) | VRI asks users to keep in sync; STEPBible asks not to redistribute raw files; SuttaCentral's AI requests | `maintainer_request`, with the uses it concerns | **Honoured by default:** the affected uses are denied unless an authorization acknowledges the request with a reason. SuttaCentral's requests led to D-076 |
| **Technical access restrictions** | NTVMR robots.txt and INTF contact; CBETA `Referer`; crawl delays | `source_access_rule`, *open* or *satisfied* with evidence | Govern **acquisition** only; acquisition refuses while a required rule is open (OQ-43) |
| **Owner decisions** | Target corpus (D-097); acceptance of non-commercial terms; AI decisions for VRI and CBETA (OQ-42) | `usage_authorization` per dataset and use: *pending*, *approved*, *refused*, with basis and decision reference | Required for every use (§5) |

## 5. Usage policy (deny by default)

`UsagePolicy` is a domain service. `UsagePolicyService` (Application) applies it and stores the results.

```
Verdict(dataset, use, profile):
  if dataset matches a source exclusion                    → Denied("excluded", D-076)
  evaluation := current rights evaluation of the dataset
  if evaluation is none                                     → Denied("no rights evaluation")      (IMP-03)
  decision := evaluation.Decision(use)
  if decision.Assessment in {N, EX}                         → Denied("not permitted by terms")
  if use = PrivateReading and Verdict(dataset, LocalStorage, profile) is not Allowed
                                                            → Denied("storage not allowed")       (D-094)
  if profile.Commercial and decision forbids commercial use → Denied("non-commercial terms")
  if an open maintainer request concerns this use and is not acknowledged → Denied("maintainer request")
  authorization := authorization(dataset, use, evaluation)
  if authorization is not Approved                          → Denied("owner decision pending" | "refused")
  if decision.Assessment = ?  and authorization.Basis is not
       (RightsHolderConfirmation | OwnerAcceptanceWithRationale) → Denied("unknown permission")
  → Allowed(conditions = evaluation.Conditions ∪ authorization.Conditions)
```

- **Unknown never means granted** (D-084, D-093).
- **Every use needs an owner authorization.** D-097 approves the corpus as a target scope only: authorizations are recorded dataset by dataset when each one is imported (M08). For fully open datasets one owner step can approve all their permitted uses at once. **No dataset is authorized today.**
  - *Navigation note (2026-11-06):* "today" in the sentence above is the time this section was written, before D-103. On 2026-10-26 the owner authorized one dataset, eBible `russyn`, for local storage and private reading only: see [§10](#10-first-authorized-dataset-2026-10-26) and [D-103](../DECISIONS.md#d-103). This note authorizes nothing further.
- **Reading depends on the deployment profile:**

  | Profile | Reading requires |
  |---|---|
  | `PrivateLocal` (Phase 1, D-054) | `PrivateReading` (which itself requires `LocalStorage`) |
  | `Public` (later) | `PublicDisplay` and `LocalStorage` |
- **Several contributing datasets:** a revision gets the most restrictive verdict over its datasets, with their conditions combined.

## 6. Enforcement

### 6.1 Where the policy applies

| Use | Enforcement point |
|---|---|
| Acquisition | Recording a dataset version; open access rules and exclusions block it |
| `LocalStorage` | Import: storing raw files and content; `PublishRevision` (I-06). Without it the dataset stays catalogue-only |
| `PrivateReading` / `PublicDisplay` | Reader, library and availability queries join `usage_verdict`; restricted versions are absent from selectors and counts (LIB-15) |
| `LexicalIndexing` | Building search data (M10); search queries filter again |
| `Embeddings` | Embedding generation and candidate retrieval (M11). *M12.1 (2026-12-24, D-127, D-131; in source):* the transfer admits a revision only when exactly one approved embeddings authorization with an allowed verdict matches, and records it in `processing.input_authorization`; the NLI results need an approved authorization of the use the owner names (OQ-58) |
| `LlmInference` | Analysis runs, explanation localization (M12), Phase 3 retrieval. **Every input passage** is checked |
| `ModelTraining` | No feature exists; denied for all datasets |
| `Redistribution` | Export features (future) |
| `CommercialUse` | The deployment profile; a commercial profile denies every NC dataset |

### 6.2 Mechanism **[R] R-35**

1. **Synchronous verdicts** (D-093): the commands that record an evaluation, decide an authorization, add an exclusion or change the profile recompute the affected rows of `usage_verdict` in the same transaction. The data is tiny (datasets × nine uses), so no job is needed.
2. **Selection:** queries and import or derivation steps join `usage_verdict`, so denied material is never selected. A missing row counts as denied.
3. **Check before use:** right before calling an indexer, an AI port or an exporter, `UsagePolicyService.Ensure(revisionIds, use)` re-checks and throws *forbidden by policy* with the reason.
4. **Record:** AI results (M11+) record the verdicts they were produced under.

### 6.3 Conditions travel with outputs

- **Attribution:** *About this text* shows the required attribution; AI results that rely on a passage list its dataset's attribution.
- **Share-alike:** AI results derived from SA datasets (CNTR, CBETA) carry an SA flag, which matters once outputs are shared publicly.
- **Keep notice / no substantive change:** the CBETA statement and version information stay with any redistributed CBETA text.
- **Trademark:** the WEB name is used only for the unchanged text. Authentic content is never changed, so the label stays correct.

### 6.4 When rights change

A stricter evaluation, a refused authorization or a new exclusion updates the verdicts immediately. Then:
- derived data for newly denied uses is removed (search data, embeddings) or **withdrawn** (AI results hidden but kept for audit);
- a text version whose storage is denied is **withdrawn from reading**. Deleting stored content is destructive and needs the owner's explicit confirmation ([policy](../../.claude/policy.md)).

## 7. Unknown, restricted and excluded sources

| Situation (example) | Records kept | Text stored? | UI |
|---|---|---|---|
| Conflicting terms (PTS on GRETIL, OQ-40) | Repository, dataset, evaluation (RC), publication *catalogued only*, citations, page locators | **No** | Cited as locators |
| Unclear basis (SLTP/BJT, OQ-41) | As above (RC) | No | Catalogue only |
| Reading allowed, AI terms silent (VRI, OQ-42) | Full evaluation; storage, private reading and indexing authorizable; embeddings and LLM *pending* | Yes, once authorized | Readable; AI sections say "AI processing not permitted for this text version (rights unresolved)" |
| Acquisition needs contact (NTVMR, OQ-43) | Evaluation (CS); access rule *open* | Not until satisfied | — |
| Excluded by owner decision (SuttaCentral, Bilara, mirrors: D-076) | Exclusion pattern with decision reference | **Never** | — |
| Image archives (D-066) | Archive links on witnesses | No | External links only |

## 8. MVP datasets (research assessments, LICENSING_ASSESSMENT §3)

Assessments come from M02. **All authorizations are pending**; D-097 fixes the target scope only (OQ-40–OQ-43 still apply).

*Note (2026-11-09):* that sentence describes the M02 assessments. Since 2026-10-26 one exception exists: for the eBible Russian Synodal package `russyn` (C7) the owner authorized only *local storage* and *private reading* (D-103, §10). Every other use of that dataset and every authorization for the other datasets is still pending.

| Dataset | Store | Private read.* | Disp. | Redist. | Lex. | Emb. | LLM | Train | Com. | Needed besides authorization |
|---|---|---|---|---|---|---|---|---|---|---|
| NTVMR transcriptions (C1) | Y | Y | Y | Y | Y | Y | Y | Y | Y | INTF contact (OQ-43) |
| CNTR (C3) | Y | Y | Y-SA | Y-SA | Y | Y-SA | Y-SA | Y-SA | Y-SA | — |
| SBLGNT (C4), RP2018 (C5) | Y | Y | Y | Y | Y | Y | Y | Y | Y | — |
| WEB, Synodal, Kulish/Puluj (C6–C8) | Y | Y | Y | Y | Y | Y | Y | Y | Y | WEB trademark condition |
| Coptic SCRIPTORIUM Thomas (C9), Mattison (C10) | Y | Y | Y | Y | Y | Y | Y | Y | Y | — |
| VRI (B2) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | ? | ? | ? | N | NC terms; **AI decision (OQ-42)** |
| CBETA (B5) | Y-NC | Y-NC | Y-NC | Y-NC-SA | Y-NC | Y-NC (?) | Y-NC-SA (?) | ? | N | NC and SA terms; AI handling (OQ-42) |
| Bingenheimer catalogue (B6) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | ? | N | NC terms |
| Ṭhānissaro (B8) | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | Y-NC | N | NC terms |
| PTS on GRETIL (B1) | ? | ? | ? | ? | ? | ? | ? | ? | ? | PTS clarification (OQ-40); reference only until then |

\* *Private reading was not assessed separately in M02. The column repeats the storage assessment as a starting point (R-39); it is reviewed when each dataset's rights record is created.* A research cell "Y-NC (?)" is stored as the conservative assessment with its uncertainty note and needs an explicit authorization like any `?`.

## 9. Future operation

- **Public deployment:** switch the profile to `Public`; verdicts are recomputed at once; versions without `PublicDisplay` disappear from public views; attribution and SA conditions become visible obligations (SEC-04, OQ-34).
- **Commercial use:** a `Commercial` profile denies NC datasets. The Christianity MVP sources allow commercial use; the Buddhism MVP sources do not (LICENSING_ASSESSMENT §6, OQ-44).
- **Differently licensed sources** need no model change: a new evaluation with its own nine decisions and conditions.

## 10. First authorized dataset (2026-10-26)

The owner authorized one dataset in run 20261026-001 (OD-RT, D-102, D-103): the eBible.org Russian Synodal package `russyn` (C7 in §8), from which only the Gospel of John is imported. The rights model of §4–§6 is implemented for it as follows; the details are in [M04_IMPLEMENTATION_BLUEPRINT §14.2](M04_IMPLEMENTATION_BLUEPRINT.md#142-rights-and-provenance).

- **Rights evaluation** (by Claude Code, a recheck of LICENSING_ASSESSMENT C7, 2026-10-26; it is not an owner decision):
  - classification *verified suitable*;
  - terms quoted exactly as "Public Domain" from `https://ebible.org/russyn/copyright.htm`, rechecked at 08:53:36 UTC and again by the `acquire` command;
  - all nine usage assessments *allowed*;
  - the notes record the catalogue's `Certified=False` and two unresolved package-metadata fields (script "Latin" for a Cyrillic text; an empty completion date).
- **Owner authorizations:** only *local storage* and *private reading* (D-103). Verdicts: those two are *allowed*; the other seven are *denied* with "No owner authorization is recorded".
- **Provenance per text:** the dataset version records the `Last-Modified` anchor; the source file records its URL, name, size, SHA-256, retrieval time and storage key; the revision records the import run, adapter (`ebible-usfx` 1), configuration and content digest. The original package is kept unchanged in the content-addressed store.
- **Enforcement observed:**
  - Acquisition requires *local storage*.
  - Publication re-checks it, in the handler and with a deferred database trigger.
  - Reads require *private reading*.
  - Revoking *private reading* removed the text from the API and the UI; a missing verdict row also denied access.
  - A second revocation of the same use was refused.
- **In the UI** (task 002):
  - the reader shows a one-sentence local-profile notice ("This local copy is set up for private reading."), not a prohibition;
  - "About this text" shows the source's terms as published separately from the uses authorized and not authorized in this copy, and says that "not authorized" means not enabled here, not forbidden by the source.
  - Enforcement is unchanged.
- **Evidence:** `data/sources/ebible-russyn/evidence/` (gitignored): the copyright page and headers, retrieval times, robots.txt, the eBible catalogue, and the package hash.
