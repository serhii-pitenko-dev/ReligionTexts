---
id: 0002-test-foundation
status: draft          # draft | approved
approved:              # date, set by the architect only after the user's explicit approval
---
# Test foundation

## Problem
80 automated tests exist: 64 unit tests (usage rights, locator mapping) and 16 integration tests (migrations, protection of source text). Nothing permanent checks the import, the rights gates, the search or the similar passages. The checks that were once made for them are scripts of single runs in `data/verification`, which is not in Git. An error there could change a text, show or index it without permission, or hide it from search, and nobody would notice. The features after this one (0011, 0010, 0008, 0009) change exactly these parts.

## Scope
Chosen by one question: which error would damage texts, rights, provenance or search results without being noticed?

- In scope:
  - Unit tests: search forms, segment markup, the four source adapters, frontend services that decide what the reader sees or where a link leads.
  - Integration tests: rights gates, import, search, upgrade of a database with data, similar passages.
  - Test support for these tests, and for the restore check of 0011.
  - Code analyzers, as a separate last step.
- Out of scope, deliberately not tested here:

| Not tested | Reason |
|---|---|
| UI end to end, Razor markup, layout | D-020: later, M17 |
| HTTP endpoints, health checks, configuration, logging | `scripts/smoke.ps1` covers the running site; an error there is seen at once |
| Retry of unknown import errors | The code contradicts D-144; feature 0010 changes and tests it |
| `TRUNCATE` on published text | Known gap; feature 0008 |
| Backup and restore | Feature 0011 |
| The M11 transfer scripts and the separate M11 store | They have their own isolated test (`scripts/migration/m11-unify/test/`) and are used once, by 0003 |
| Two imports at the same time, a crash during an import | Checked once by hand in M08; a permanent test is slow and depends on timing. 0010 decides again |
| The real corpus, speed, ranking quality | Needs the downloaded texts or a measurement; smoke script and one-off checks |

No production code changes. If a test shows wrong behaviour, the implementer stops at that point and reports it; the test is not adapted to the error.

## Requirements
1. The tests cover the groups A to I below. Each integration test names the risk it covers.
2. Existing requirements that the tests check, as approved in [REQUIREMENTS.md](../../docs/REQUIREMENTS.md): IMP-03, IMP-05, SRCH-02, SRCH-03, SRCH-04, SRCH-07, SRCH-08, SRCH-09. IMP-06 (same input imported again) is only recommended there; the tests check it as built in M08.
3. Old checks are reused first, rewritten in C#:

| Old check | Used for |
|---|---|
| `data/verification`: generated VRI, Gutenberg, USFX and MES files, each with one defect | Group C, and F for defects only the whole import finds |
| `data/verification`: search sentences and the rights matrix of the search run | Groups A, E, G |
| `scripts/migration/m11-unify/test/fixture-texts.sql` | Group H, run from its place, not copied |
| `data/verification`: seed for analysis results | Group I |

4. Test data is invented, neutral and marked as such ("Placeholder ...", "The green lantern hangs."). Words in Hebrew, Greek, Russian and Ukrainian are everyday words. The old Pali-looking and Greek test files are rewritten where they could be taken for a source. Nothing comes from the downloaded corpus.
5. Test support in the integration project: the application with all handlers, a fake download without network, a file store of its own that is removed afterwards, a database at a named migration, an SQL script run inside the container. 0011 needs the last two, and the name of the container for the backup scripts.
6. One unit and one integration test project stay (ADR 0001). The unit test project may also reference Infrastructure (source adapters) and Web (frontend services). `engineering/check-references.ps1` and `.claude/rules/tests.md` are changed for this. The unit tests still need no Docker, database, browser or network.
7. No new package.
8. Analyzers: `AnalysisMode` `Recommended` for all projects, analyzer warnings are errors, and the rules in the table below are off. No code is changed for them. This is the last step, with a commit of its own.

### Inventory
Analyzer warnings at b1ad7f4, whole solution, each place counted once:

| Setting | Warnings | Of these |
|---|---|---|
| `Recommended` | 102 | 76 in generated migrations, 2 in tests, 24 in other code |
| `All` | 1,344 | 698 are CA2007 (`ConfigureAwait`), which has no use in an ASP.NET Core application |

| Rule in `Recommended` | Count | Proposal |
|---|---|---|
| CA1861 constant arrays | 78 | off: 76 in generated migrations |
| CA1859 concrete types; CA1873, CA1848 logging; CA1826, CA1845, CA1822 small speed gains | 9; 5, 1; 2, 1, 1 | off: speed without a measured need |
| CA1711, CA1716, CA1720 names | 3, 1, 1 | off: a rename for style only |
| All other rules of `Recommended` | 0 | **on, as errors** |

Later, each on its own merit, not in this feature: CA2100 (SQL text, 10), CA1849 (blocking calls, 15), CA2000, CA2025 and CA1508 (4 together). `All` is not planned.

## Rights and provenance
Not affected. No source is acquired, read or shipped. All test texts, sources, licences and permissions are invented and exist only in the test database.

- AI output of this feature: none. The analysis results in group I are invented numbers.

## Acceptance criteria
**A. Search forms** (unit)
- AC-1 [test]: Given word pairs that differ only in case, accents, Hebrew points, final sigma, or ё/е, й/и, ї/і, when both are folded for exact search, then they are equal; a pair that differs in a base letter stays different.
- AC-2 [test]: Given a text whose length changes by folding, when a match is found in the folded text, then its position points to the same characters in the unchanged original.
- AC-3 [test]: Given texts with apostrophes, hyphens, maqaf, joiners and Han or Thai characters, when they are split into words, then the words are those of the documented rules.
- AC-4 [test]: Given language tags with and without a region, when the full-text configuration is chosen, then English and Russian get their own and every other language gets `simple`.

**B. Markup** (unit)
- AC-5 [test]: Given a segment whose text differs from its markup in one character, when it is created, then it is refused; note text does not count as segment text.
- AC-6 [test]: Given markup that breaks one rule of its schema (1, 2 or 3), when it is created, then it is refused; valid markup of each schema is accepted.

**C. Source adapters** (unit)
- AC-7 [test]: Given one valid invented file per format (`ebible-usfx`, `vri-cst`, `gutenberg-text`, `cntr-mes`), when it is read, then keys, order and text are exactly the expected ones, including double spaces and line breaks.
- AC-8 [test]: Given files with one defect each (unsupported element, wrong number, broken encoding, external entity, unknown sign), when they are read, then each is refused with a finding that names the defect; nothing is skipped or guessed.

**D. Frontend services** (unit)
- AC-9 [test]: Given a catalogue, when a work is opened without a version, then the choice is the preferred language, else English, else the first by language and key, with the matching reason; Ukrainian never matches Russian.
- AC-10 [test]: Given return addresses, when one leads outside the reader and search pages of this site, then it is dropped.
- AC-11 [test]: Given a search filter, when it is written to an address and read back, then scope and languages are the same.
- AC-12 [test]: Given the numbers 0, 1, 2, 5, 11, 21, 22 and 25, when a counted text is shown in en, uk and ru, then the plural form is the right one.

**E. Rights gates** (integration)
- AC-13 [test]: Given a source without a rights evaluation or without permission for local storage, when it is acquired or imported, then this is refused and no text is stored.
- AC-14 [test]: Given permission for local storage and private reading only, when the search index is built, then the text is not indexed and not found.
- AC-15 [test]: Given a searchable text, when its permission for lexical indexing is revoked, then search stops showing it at once, before any rebuild, and the next index run removes its rows.

**F. Import** (integration)
- AC-16 [test]: Given an invented package, when it is acquired and imported, then the stored text and markup equal the source exactly, and file hash, adapter version and import report are stored.
- AC-17 [test]: Given an imported text, when the same package is imported again, then nothing is added and the identifiers stay.
- AC-18 [test]: Given an imported text, when a changed package is imported, then the new revision is held and the published text stays the one that is read and searched.
- AC-19 [test]: Given a package with a gap in the numbering or an empty passage, or a stored file that was changed after the download, when it is imported, then the import fails with a report and publishes nothing.

**G. Search** (integration)
- AC-20 [test]: Given indexed texts in several languages, when they are searched, then exact search finds a part of a word and takes `%` and `_` literally, phrase search finds only adjacent words in order, and full-text search finds inflected forms in English and Russian.
- AC-21 [test]: Given equally relevant hits in two languages, when one language is preferred, then its hits come first and the others stay; a language filter leaves only the chosen languages.
- AC-22 [test]: Given an empty or too long query, a malformed language tag or a page out of range, when it is searched, then the answer is a validation error or the documented "problem" result, not a database error.

**H. Upgrade** (integration)
- AC-23 [test]: Given a database at the migration of M10 with the fixture texts, when it is migrated to the newest version, then every segment is unchanged by count and checksum.

**I. Similar passages** (integration)
- AC-24 [test]: Given invented analysis results, when similar passages are read, then the results belong to the analyzed revision; for another revision the state says that it is not analyzed.
- AC-25 [test]: Given results between two sources, when embeddings are not allowed for the source of the passage, then nothing is shown; when they are not allowed for the other source, then its results are left out and counted as withheld.

**The whole feature**
- AC-26 [one-off]: Given a scratch copy, when one rule is broken on purpose in each of the groups A to I, then at least one test of that group fails; the report names rule and test.
- AC-27 [one-off]: Given the solution with the analyzers on, when it is built, also with the SDK image of `backend/Dockerfile`, then there are no warnings or errors; one deliberate violation of an active rule fails the build.
- AC-28 [one-off]: Given the finished branch, when it is compared with the base, then `backend/` and `frontend/` are unchanged and there is no new package.
- AC-29 [one-off]: Given no Docker, when the unit tests run, then all pass in less than 10 seconds of test time.

## Constraints and assumptions
- Constraints: integration tests share one container, one database per test, and run in parallel. All tests together stay under about 2 minutes on the owner's computer (today 14 seconds); this is a guide, not a criterion.
- Decisions that apply: D-020, D-050 (integration tests by risk), D-141, D-144; [ADR 0001](../../docs/adr/0001-modular-monolith-five-projects.md) (one integration test project).
- Size: one implementation round, in this order: support and unit tests, integration tests, analyzers. If the first round shows that this is too much, the line for a split is after group D: the unit tests are useful alone.
- Trial build: not needed, no change of the architecture. A trial in a scratch copy was made for feasibility, see below.
- Assumptions that can change the design:
  - Unit tests can reference Infrastructure and Web without Docker, a new package or a change of production code: `verified` 2026-12-25. Web needs the alias `web`, because it compiles the contracts of Application a second time.
  - Acquire, import, index, search, revoke and a changed package work in the test container with a fake download: `verified` 2026-12-25.
  - Upgrade from M10 with the fixture texts keeps all 12 segments: `verified` 2026-12-25.
  - Old one-defect files are refused by the adapters as documented: `verified` for VRI, Gutenberg and MES; the USFX files were not run.
  - The proposed analyzer setting builds without a warning, and a deliberate violation (CA2200) fails: `verified` 2026-12-25 with the local SDK 11.0.101.
- Feasibility checks for the plan stage:
  - The analyzer setting with the .NET 10 SDK of the Docker image, which can report other rules. If it does, the setting is adapted before the step starts.
  - AC-25: the fixture has one source; a second one is needed. Not tried.

## Release
Not needed. No image, migration or data changes. The next image is built with the analyzers on; they do not change the compiled code.

## Open questions
1. **Search with a NUL character (U+0000).** Exact search with it in the query, and the tradition filter with it, end in a database error instead of a validation answer (tried 2026-12-25 below the HTTP layer; over HTTP this would be status 500, not tried). No text is damaged or shown. It is not in a criterion. Recommendation: a small feature of its own after 0002; a fix here would break "no production code changes".
2. **SEC-03, INF-09, INF-10, INF-11** (input validation, configuration, health checks, logging) were built in M06 but never approved; the backlog names 0002 as the place to decide. Recommendation: approve them as written. 0002 then checks only the search inputs of SEC-03 (AC-22).
