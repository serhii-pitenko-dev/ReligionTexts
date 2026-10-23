# Rights Evaluation Template (M02 deliverable)

**Purpose:** a reusable checklist for evaluating any source **before ingestion** (IMP-03, LIB-13, D-074). It produces one record per **dataset version or text edition**. Rights are never inherited from the ancient work or from another edition.
**Use:** copy §2 for each source, fill every field, and attach evidence (URL, retrieval date, and the verbatim quoted text). Unknown values stay explicit ("not stated", "unclear"). This template records a **research assessment, not a legal determination.**
Related: [LICENSING_ASSESSMENT](LICENSING_ASSESSMENT.md) (worked examples) · [SOURCE_CATALOG](SOURCE_CATALOG.md) · [DECISIONS D-074, D-076](../DECISIONS.md) · [REQUIREMENTS LIB-13, IMP-03, IMP-04, SEC-04](../REQUIREMENTS.md)

## 1. Before you start

1. **Is the source excluded by an owner decision?** For example, D-076 excludes SuttaCentral, Bilara and their mirrors, including translations distributed through SuttaCentral. If yes, record **EX** and stop.
2. **Is the copy authoritative?** Prefer the institution's own release (repository, API, file header) over aggregators and mirrors. Record the provenance chain.
3. **Separate the layers:**
   - ancient work;
   - printed edition;
   - digital input or transcription;
   - the file actually acquired.

   Evaluate the rights of the layers that are actually being used.

## 2. Record

```
Rights evaluation — <short name>                         Evaluated: <YYYY-MM-DD> by <who>

A. Identity
  Source institution / maintainer:
  Dataset or edition (exact title, version, date):
  Layers used (work / printed edition / digital input / file):
  Underlying printed edition (editor, publisher, year), if any:
  Digital input (who, when), if any:
  Source URL(s) (exact files or API requests):
  Acquired version (commit SHA / API data release / Last-Modified / package date):
  Checksum(s) (SHA-256) of the acquired file(s):
  Mirror or aggregator? (yes/no; if yes, the original source):

B. Terms (quote verbatim; give the URL and retrieval date for each)
  Licence identifier (e.g. CC BY 4.0, Unlicense, none):
  Licence or terms URL:
  Verbatim licence statement(s) from the file or page:
  Copyright holder(s) as stated:
  Additional statements or requests by the maintainer (not licence conditions):
  Conflicts between statements? (describe; do not resolve silently):
  Third-party statements (label as third-party; not sufficient alone):

C. Conditions
  Attribution required (exact attribution string to display):
  NonCommercial? (yes/no; note the maintainer's definition of "commercial", if stated):
  ShareAlike? (yes/no; what triggers it):
  NoDerivatives / verbatim only? (yes/no):
  Keep-notice / keep-header / no-substantive-change requirements:
  Synchronisation or update obligations:
  Trademark or name restrictions:

D. Uses (Y / Y-NC / Y-SA / Y-NC-SA / Y-V / ? / N, each with a one-line reason)
  Local storage:
  Private reading (display to the local operator only; separate use since D-094):
  Public display (future multi-user, D-054):
  Redistribution of text or derived datasets:
  Standard text search (full-text, trigram):
  Vector embeddings:
  RAG / non-training LLM analysis (local inference):
  Model training or fine-tuning:
  Commercial use:
  (Silence on AI is recorded as "?", never as permission or prohibition.)

E. Acquisition
  Method (Git clone at pinned commit / raw file / API / manual download):
  robots.txt and rate rules (URL, relevant lines):
  Contact required before automated or bulk retrieval? (yes/no; whom):
  Headers or etiquette (e.g. Referer for the CBETA API):
  Integrity checks available (signatures, hashes):

F. Outcome
  Classification: VS / CS / RC / EX / NS / IE
  Permissions or clarifications still needed (who, what):
  Owner decision status: pending / approved / refused   (date, reference)
  Ingestion allowed now? (yes / no; reason)
  AI processing allowed now? (yes / no / uncertain; reason)
  Commercial-deployment suitability: suitable / not suitable / unclear
  Notes for importer (format, encoding, markup that must be preserved):
  Review date (re-check terms before each re-import):
```

## 3. Decision rules (summary of D-074 and M02 practice)

| Situation | Rule |
|---|---|
| Public domain, CC0, CC BY | Prioritize. Apply the attribution and notice conditions |
| CC BY-SA, CC BY-NC, ND, special terms | Evaluate individually. Record every condition per use |
| Unclear or conflicting terms | **Catalogue only.** Do not ingest without a sufficient legal basis (example: PTS on GRETIL) |
| Only third parties assert public domain | Not sufficient on its own (example: SLTP) |
| Terms silent on AI | Record AI uses as "?" (examples: VRI, CBETA). Decide with the owner, or ask the rights holder |
| Maintainer requests (not licence conditions) | Record separately. Honour them by default (example: the SuttaCentral requests that led to D-076) |
| robots.txt or a "contact us" notice for automated access | Follow it. Do not bypass access restrictions (example: NTVMR) |
| Permission pending | Blocks **ingestion** of that dataset only. It does not block modelling or research |
