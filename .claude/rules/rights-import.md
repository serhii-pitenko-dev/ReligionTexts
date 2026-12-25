---
paths:
  - "backend/ReligiousTexts.Api/Curation/**"
  - "backend/ReligiousTexts.Domain/Sources/**"
  - "backend/ReligiousTexts.Application/Sources/**"
  - "backend/ReligiousTexts.Application/Ingestion/**"
  - "backend/ReligiousTexts.Infrastructure/Sources/**"
  - "backend/ReligiousTexts.Infrastructure/Ingestion/**"
  - "scripts/migration/**"
---
# Rights and import

**Strict reading: a use without a recorded permission is forbidden.** A use needs both a rights evaluation that permits it and an owner authorization for that source and use (D-084, D-094, D-097). Rights belong to a dataset or edition, never to a work. Unknown is not permitted.

## Permissions in force (D-102 to D-131, state 2026-12-24)

| Source (`Curation/<key>.json`) | Scope | Local storage, private reading | Local lexical index | Embeddings | LLM inference |
|---|---|---|---|---|---|
| `ebible-russyn` | John, Matthew, Mark, Luke | D-102, D-103, D-106 | D-117 | D-121: only the requested local M11 analysis | Only the finished pilots on 40 verses: D-124, D-125, D-126 |
| `ebible-engwebp` | John | D-106 | D-117 | no | no |
| `ebible-ukr1871` | John | D-106 | D-117 | no | no |
| `vri-dhammapada` | Dhammapada | D-107 | D-117 | no | no |
| `gutenberg-2017` | Dhammapada (Müller) | D-107 | D-117 | no | no |
| `cntr-p66`, `cntr-01`, `cntr-03`, `cntr-05` | John | D-108, D-109 | D-117 | no | no |

- All of it is local and non-commercial (D-117, D-121, D-131).
- **For no source:** cloud transfer (D-131), public display, redistribution, model training, commercial use.
- **No new computation:** D-130 authorizes none, and pilot permissions do not extend to mass processing (D-131).
- **Excluded:** SuttaCentral and Bilara, also through mirrors (D-076). Datasets of OQ-40 to OQ-44 wait for their answers (D-097). Corpus scope: Christianity and Buddhism (D-059) without the kinds of text in D-060.
- Unclear cases are open owner questions, listed in `specs/queue.md`. Do not decide them.

A new permission is an owner decision recorded in `docs/DECISIONS.md`; update this table in the same change.

## Import
- At ingestion check local analysis, cloud transfer and publication separately (D-131), and record source, file hash, retrieval date, version and licence. Conditions such as attribution travel with the text.
- Keep the rights evaluation (what the terms say) apart from the authorization (what the owner allows).
- Curated records are evidence: never rewrite a past evaluation, authorization or quoted source; add a new one that supersedes it.
- A changed input is held for the owner's decision. Never relax `UsagePolicy`, a verdict check or a database trigger to make an import pass.
- Never commit downloaded packages (`data/` is git-ignored).
