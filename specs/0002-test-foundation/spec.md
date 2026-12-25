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
| Search with a NUL character (U+0000); a return address with dot segments (`read/../1`) | Known errors, both harmless for the texts; feature 0013 |
| A stored file damaged after its import, when the same import is repeated | The repeat answers "unchanged" without reading the file. Whether it should is a decision for 0010 |
| Visibility of filters, explanations on the search page | UI: D-020 |
| The M11 transfer scripts and the separate M11 store | They have their own isolated test (`scripts/migration/m11-unify/test/`) and are used once, by 0003 |
| Two imports at the same time, a crash during an import | Checked once by hand in M08; a permanent test is slow and depends on timing. 0010 decides again |
| The real corpus, speed, ranking quality | Needs the downloaded texts or a measurement; smoke script and one-off checks |

No production code changes. If a test shows wrong behaviour, the implementer stops at that point and reports it; the test is not adapted to the error.

## Requirements
1. The tests cover the groups A to I below. Each integration test names the risk it covers.
2. Existing requirements that the tests check, as approved in [REQUIREMENTS.md](../../docs/REQUIREMENTS.md): IMP-03, IMP-05, SRCH-02, SRCH-03, SRCH-04, SRCH-07, SRCH-08, SRCH-09. IMP-06 (same input imported again) is only recommended there; the tests check it as built in M08. The coverage is partial: of IMP-03 the refusals and the stored evaluation, not the evaluation policy itself (`UsageRightsTests` exist); of IMP-05 the encoding, structure and expected counts; of SRCH-08 and SRCH-09 not the parts that are only visible in the UI.
3. Old checks are reused first. Only their scenarios are taken from `data/verification`, never its files; every test file is new, committed, and works without that folder:

| Old check | Used for |
|---|---|
| `data/verification`: generated VRI, Gutenberg, USFX and MES files, each with one defect | Group C, and F for defects only the whole import finds |
| `data/verification`: search sentences and the rights matrix of the search run | Groups A, E, G |
| `scripts/migration/m11-unify/test/`: `fixture-texts.sql` and `fixture-target.sql` | Groups H and I, run together from their place, not copied |
| `data/verification`: seed for analysis results | Group I |

4. Test data is invented, neutral and marked as such ("Placeholder ...", "The green lantern hangs."). Words in Hebrew, Greek, Russian and Ukrainian are everyday words. The old Pali-looking and Greek test files are replaced. Nothing comes from the downloaded corpus. A `README.md` beside the test files lists each one: what it is for, and that text, names, licences, permissions and analysis results in it are invented. The reviewer reads them all.
5. Test support in the integration project: the application with all handlers, a fake download without network, a file store of its own that is removed afterwards, a database at a named migration, and an SQL script run inside the container.
   For 0011 the support also gives: the id of the container, the real role and database name (never the password), a second empty database, and a script run that takes input and arguments and returns output, error text and exit code. Group H uses all of this. Dump, restore and the files that the full backup scripts need belong to 0011.
   Tests in parallel use folders of their own, which are removed also after a failure.
6. One unit and one integration test project stay (ADR 0001). The unit test project may also reference Infrastructure (source adapters) and Web (frontend services). `engineering/check-references.ps1` and `.claude/rules/tests.md` are changed for this. The unit tests still need no Docker, database, browser or network.
7. No new package.
8. Analyzers, set in `Directory.Build.props`, which the image build also reads: `AnalysisLevel` 10.0, `AnalysisMode` `Recommended`, analyzer warnings are errors, and exactly the ten rules in the table below are off. No code is changed for them. This is the last step, with a commit of its own that can be reverted alone.

### Inventory
Analyzer warnings at b1ad7f4, whole solution, each place counted once:

| Setting | Warnings | Of these |
|---|---|---|
| `Recommended` | 102 | 76 in generated migrations, 2 in tests, 24 in other code |
| `All` | 1,344 | 698 are CA2007 (`ConfigureAwait`), which has no use in an ASP.NET Core application |

| Rule in `Recommended` | Count | Proposal |
|---|---|---|
| CA1861 constant arrays | 78 | off everywhere: 76 in generated migrations, and it is a speed rule like the next row |
| CA1859 concrete types; CA1873, CA1848 logging; CA1826, CA1845, CA1822 small speed gains | 9; 5, 1; 2, 1, 1 | off: speed without a measured need |
| CA1711, CA1716, CA1720 names | 3, 1, 1 | off: a rename for style only |
| All other rules of `Recommended` | 0 | **on, as errors** |

Later, each on its own merit, not in this feature: CA2100 (SQL text, 10), CA1849 (blocking calls, 15), CA2000, CA2025 and CA1508 (4 together). `All` is not planned.

## Rights and provenance
Not affected. No source is acquired, read or shipped. All test texts, sources, licences and permissions are invented and exist only in the test database.

- AI output of this feature: none. The analysis results in group I are invented numbers.

## Acceptance criteria
Every test asserts the specific refusal or result, not only that something failed. Where a rule removes something, a second text that must stay visible is checked in the same test.

**A. Search forms** (unit)
- AC-1 [test]: Given word pairs that differ only in case, accents, Hebrew points, final sigma, or ё/е, й/и, ї/і, when both are folded for exact search, then they are equal; a pair that differs in a base letter stays different.
- AC-2 [test]: Given a text whose length changes by folding, when a match is found in the folded text, then its position points to the same characters in the unchanged original.
- AC-3 [test]: Given texts with apostrophes, hyphens, maqaf, joiners and Han or Thai characters, when they are split into words, then the words are those of the documented rules.
- AC-4 [test]: Given language tags with and without a region, when the full-text configuration is chosen, then English and Russian get their own and every other language gets `simple`.

**B. Markup** (unit)
- AC-5 [test]: Given a segment whose text differs from its markup in one character, when it is created, then it is refused; note text does not count as segment text.
- AC-6 [test]: Given valid markup of each schema (1, 2, 3) and, per schema, markup that breaks one named rule, when it is created, then the valid one is accepted and the other refused.
- AC-7 [test]: Given a witness text with damaged, supplied and corrected letters, when its strings are read, then the first hand and the final reading are the expected, different ones, and supplied letters are in neither.

**C. Source adapters** (unit)
- AC-8 [test]: Given one valid invented file for `ebible-usfx` 1, 2 and 3, `vri-cst`, `gutenberg-text` and `cntr-mes`, when it is read, then labels, locators, order, text, markup nodes and the list of parts left out equal values written by hand, including double spaces and line breaks.
- AC-9 [test]: Given a table of format, defect and expected failure (at least per format: an unsupported element or sign and a broken encoding; a wrong number where the adapter itself checks numbers, for USFX instead a verse without its number; for both XML formats a DTD without any outside address), when each file is read, then it is refused with that failure.

**D. Frontend services** (unit)
- AC-10 [test]: Given a catalogue, when a work is opened without a version, then the choice is the preferred language, else English, else the first by language and key, with the matching reason; Ukrainian never matches Russian.
- AC-11 [test]: Given return addresses, when they are checked, then valid reader and search addresses stay unchanged, and addresses with a scheme, a host, a leading slash or another page are dropped.
- AC-12 [test]: Given a search filter, when it is written to an address and read back, then scope and languages are the same.
- AC-13 [test]: Given the numbers 0, 1, 2, 5, 11, 12, 14, 21, 22, 24 and 25, when a counted text is shown in en, uk and ru, then the plural form is the right one.
- AC-14 [test]: Given a query and a fixed preferred language, when it is sent with the UI in en, uk and ru, then the request carries the query unchanged each time (SRCH-09).

**E. Rights gates** (integration)
- AC-15 [test]: Given an otherwise valid source, when local storage is unknown, or permitted by the evaluation but not authorized by the owner, then acquiring is refused before any download and no file, version or job is recorded.
- AC-16 [test]: Given a registered dataset without a rights evaluation, or a profile outside the authorized scope, when an import is requested, then it is refused with that reason and no job is created.
- AC-17 [test]: Given a terms page that no longer contains the evaluated statement, when the source is acquired, then the package is not downloaded.
- AC-18 [test]: Given a revoked permission, when the same source is acquired again, then the permission stays revoked.
- AC-19 [test]: Given two texts of different sources that are both found by the same query, by reference and as similar passages of a third text, when private reading alone is revoked for one, then before any rebuild it is gone from the reader, reference search, all three text searches with their totals and sources, and similar passages with their context, and the other stays; the next index run removes its search data. The test first asserts that both are shown in each place, and that the other permissions stay in force.
- AC-20 [test]: Given the same start, when lexical indexing alone is revoked for one text, then all three text searches with their totals and sources stop showing it before any rebuild, the reader and reference search still show it, and the next index run removes its search data.

**F. Import** (integration)
- AC-21 [test]: Given an invented package with nested markup, when it is acquired and imported, then the text and markup read back equal values written by hand.
- AC-22 [test]: Given that import, when its provenance is followed from the revision to the run, the dataset version, the file and the evaluation, then the file hash computed by the test, address, retrieval time, version anchor, adapter and its version, licence and the nine decisions are the expected ones, and the parts left out are named in the job record.
- AC-23 [test]: Given an imported and indexed text, when its evaluation is superseded by one with another licence and terms address, then without new permissions the text is not found; after storage, reading and indexing are permitted again under the new evaluation, a hit names the licence and address at the time of the acquisition.
- AC-24 [test]: Given an imported or a held text, when the same package is imported again, then no content is added, the identifiers and the original provenance stay, and a new run says "unchanged".
- AC-25 [test]: Given an imported and indexed text, when a changed package with a new version anchor is imported, then the new revision is held; reading and search, also after an index run, still use the old one, which keeps its search data, and no search data of the held revision is stored.
- AC-26 [test]: Given changed bytes under the same version anchor, when the source is acquired, then this is refused and nothing is stored.
- AC-27 [test]: Given a package with a wrong chapter or verse number, a locator that does not match, an empty verse in an ordinary edition, a duplicate locator, or fewer verses than the profile expects, or a newly acquired file changed at the same length before its first import, when it is imported, then the run fails with the matching reason and nothing is published.
- AC-28 [test]: Given an imported text and a changed package of two chapters written in two batches, when local storage is revoked after the first batch is stored, then the import ends with that reason, its partial content is removed and the published text stays current.
- AC-29 [test]: Given an invented witness with a line of text, a verse marked absent and a verse without a line, when it is imported and indexed, then they are stored as "present in surviving text", "absent where corresponding text survives" and "insufficient evidence", in this order; the first two point to their segment and the third has none; a first-hand word is found with the witness named, and words that are only supplied or only a later correction are not found.

**G. Search** (integration)
- AC-30 [test]: Given indexed texts with near misses, when exact search is used, then it finds a part of a word, takes `%`, `_` and `\` literally, tells literal from folded search apart, and marks the match at the right place of the original text.
- AC-31 [test]: Given the same texts, when a phrase is searched, then only adjacent words in order are found, not reversed or separated ones.
- AC-32 [test]: Given the same texts, when full-text search is used, then English and Russian find inflected forms, another language finds whole words only, every word that is not a stop word of the language is required, a query of stop words only finds nothing in that language, and the more relevant passage comes first.
- AC-33 [test]: Given hits in two languages, when one is preferred, then its hit comes first at equal relevance and also when the other hit is up to 25% more relevant, which without the preference comes first; a clearly more relevant hit in the other language still comes before it, and nothing is left out; the total is the same on every page.
- AC-34 [test]: Given texts in three languages, when one, two or all languages are chosen, then exactly those are searched.
- AC-35 [test]: Given one wrong input at a time, when it is searched, then the answer is the documented one: blank query `Empty`, more than 200 characters `Invalid/TooLong`, page or size out of range and a malformed language tag a validation error on that field; the limits themselves and a page after the last hit are valid.

**H. Upgrade** (integration)
- AC-36 [test]: Given a database at the migration of M10 with the 12 segments of the three fixture revisions, and the next migration pending, when it is migrated to the newest version, then identifiers, order, keys, exact text and provenance links are the same, the analysis tables exist and no migration is pending.
- AC-37 [test]: Given the support for 0011, when a script with input and arguments runs in the container against a second empty database, then output, error text and exit code come back, a failing statement gives an error code, and the first database is unchanged.

**I. Similar passages** (integration)
- AC-38 [test]: Given invented analysis results in the database, when similar passages are read, then candidate, rank, context, model and run are the stored ones.
- AC-39 [test]: Given these results, when a new revision with the same passage keys is published, then the state is "not analyzed", no old candidate is shown and the old results stay linked to the old revision.
- AC-40 [test]: Given candidates from two other sources, when embeddings are not allowed for one of them, then it is left out and counted as withheld per model and the other stays; when they are not allowed for the source of the passage, then the answer is "not authorized".

**The whole feature**
- AC-41 [one-off]: Given a scratch copy in which all tests pass, when one rule is broken on purpose per group A to I, chosen where the damage would be worst, then a test of that group fails with its own assertion. A build error, a broken fixture or a timeout does not count. The report names rule, change and test.
- AC-42 [one-off]: Given the finished tests and the analyzers on, when the solution is built with the local SDK and with the SDK of `backend/Dockerfile`, and the image build publishes the Api, then there are no warnings or errors; a deliberate violation fails by its rule id with both SDKs.
- AC-43 [one-off]: Given the finished branch, when it is compared with the base, then `backend/` and `frontend/` are unchanged and there is no new package.
- AC-44 [one-off]: Given no Docker, when the unit tests run, then all pass in less than 10 seconds of test time.

## Constraints and assumptions
- Constraints: integration tests share one container, own their databases alone (one per test, two in AC-37), and run in parallel. All tests together stay under about 2 minutes on the owner's computer (today 14 seconds); this is a guide, not a criterion.
- Decisions that apply: D-020, D-050 (integration tests by risk), D-141, D-144; [ADR 0001](../../docs/adr/0001-modular-monolith-five-projects.md) (one integration test project).
- Size: more than one round, because the review added cases. One feature in three steps, each built, tested and committed before the next: (1) unit tests A to D, (2) integration support and E to I, (3) analyzers. Not split into two features: step 1 alone does not give 0011 what it needs, and a second spec and review would cost more than it saves.
- Trial build: not needed, no change of the architecture. A trial in a scratch copy was made for feasibility, see below.
- Assumptions that can change the design:
  - Unit tests can reference Infrastructure and Web without Docker, a new package or a change of production code: `verified` 2026-12-25. Web needs the alias `web`, because it compiles the contracts of Application a second time.
  - Acquire, import, index, search, revoke and a changed package work in the test container with a fake download: `verified` 2026-12-25.
  - Upgrade from M10 with the fixture texts keeps all 12 segments: `verified` 2026-12-25.
  - Old one-defect files are refused by the adapters as documented: `verified` for VRI, Gutenberg and MES; the USFX files were not run.
  - The analyzer setting builds the solution without a warning with the local SDK 11.0.101 and with the SDK image of the Dockerfile (10.0.405), the image build publishes with it, and a deliberate violation (CA2200) fails with both: `verified` 2026-12-25, before the new tests exist.
- Feasibility checks for the plan stage:
  - AC-28: revoking the permission between two batches without a change of production code, for example with a wrapper around the public `IImportJobLeases` in the test registration. Not tried.
  - AC-39 and AC-40: a new revision on top of the fixture, and two more sources. Not tried.
  - AC-29: an invented witness through the whole import. Not tried.
  - The USFX defect files were never run; their expected failures are fixed from the documented rules of the adapter.

## Release
Not needed. No image, migration or data changes. The next image is built with the analyzers on; they do not change the compiled code.

## Open questions
- **SEC-03, INF-09, INF-10, INF-11** (input validation, configuration, health checks, logging) were built in M06 but never approved; the backlog names 0002 as the place to decide. Recommendation: approve them as written. 0002 then checks only the search inputs of SEC-03 (AC-35).
