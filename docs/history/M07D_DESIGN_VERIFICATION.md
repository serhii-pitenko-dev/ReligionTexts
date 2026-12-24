# M07-D — bibliography and citations: design and verification record

**Created:** 2026-11-14 (Bridge run 20261114-001, task 001) · Related: [M07_PROGRESS](M07_PROGRESS.md#8-block-m07-d-implemented-and-verified-in-isolation-2026-11-14) · [Status](STATUS.md) · [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [backend/README](../backend/README.md#bibliography-and-citations-m07-d) · [DOMAIN_MODEL](architecture/DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](architecture/PERSISTENCE_DESIGN.md)

**State on 2026-11-14: implemented and verified in isolation, ready for independent review.**
- Not reviewed, not accepted, not deployed, not committed. Deployment, commit and push are not authorized by this run.
- The live stack was only read. It still runs the M07-B/C image `sha256:43f8ce6e…` without this block (§5.4).
- M07-D does not complete M07. M07-E, M07-F and the full M07 acceptance remain.

This is the worker's record. It decides and accepts nothing. The choices in §4 are implementation defaults within the delegated scope, not owner decisions.

## 1. Scope

The owner-approved goal of run 20261114-001 (2026-11-14) covers M07-D: bibliographic records and citations to specific places in them, curated loading, read APIs, isolated verification and documentation, ready for independent review.

Excluded: M07-E/F (datings, editorial texts), a universal claim engine, canon or classification systems, search, any new UI, source acquisition or corpus expansion, automatic fetching of URLs or identifiers, write endpoints, full-text uploads, an editor, and any live change.

**Verification levels**, as the research defines them (CHRISTIAN_SOURCES §2 legend; the headers of HISTORICAL_CHRONOLOGY and BUDDHIST_CHRONOLOGY):
- **V:** verified live, read in the cited source.
- **VA:** verified from an Internet Archive snapshot only; the live site was unreachable.
- **RS:** reported in search results or secondary sources, not independently confirmed.

DOMAIN_MODEL §6.10 keeps RS *claims* stored but not displayed. That rule belongs to the claims of later owners (for example M07-E datings). The bibliography API returns every reference with its own level code and never upgrades it.

## 2. Model

**Domain** (area Sources):
- `VerificationLevel`: `Verified` (V), `VerifiedFromArchive` (VA), `ReportedNotConfirmed` (RS). The file and the API use exactly the codes `V`, `VA` and `RS`; the database stores `verified`, `verified_from_archive` and `reported_not_confirmed`.
- `BibliographicReference` (aggregate root): `Key`; ordered `Authors`; `Title` with its `TitleLanguage` (BCP 47); optional `Container`, `Volume`, `Edition`, `Year`, `PageStart`, `PageEnd` and `Doi`; ordered `Links` (URL, optional label); `VerificationLevel`, `CheckedOn`, `VerificationBasis`; `DecisionReference`; `RecordedAt`.
  - Every string is kept exactly as given: not empty, no leading or trailing whitespace, no control characters, no Unicode normalization.
  - The key has no whitespace. `Year` must contain a digit. `PageEnd` needs `PageStart`. `Doi` has the form `10.<registrant>/<suffix>`, without a resolver URL. A link is an absolute `http` or `https` URL, listed once. `CheckedOn` is not later than the recording date.
- `Citation` (value object): `BibliographicReferenceId`, `Locator` (exactly as given) and an optional `Quotation` (exactly as given, at most 300 Unicode characters). `Citation.Create` takes a loaded reference, so a citation always names a recorded one.

**Migration `20261114152458_BibliographicReferences`** (additive only; no existing table, trigger or row changes):
- `bibliographic_reference`: the columns above; unique `key`; checks on the level, on `page_end` needing `page_start`, and on the DOI form.
- `bibliographic_reference_author` and `bibliographic_reference_link`: `position` from 1, unique per reference; links also unique by URL per reference. They are deleted with their reference.

**Citations are stored by their owners.** No generic citation table exists. `CitationMapping.OwnsCitations` maps an owner's citations to the owner's own table, as PERSISTENCE_DESIGN plans (`dating_citation`, `editorial_citation`):
- an identity key and the owner's foreign key (deleted with the owner);
- `bibliographic_reference_id` with `ON DELETE RESTRICT`, so a cited reference cannot be deleted and a citation of a missing reference is refused;
- checks for a non-empty locator and a quotation of 1 to 300 characters.

M07-D has no production owner of citations, so its migration creates no citation table. The mapping was verified with a verification-only owner in an isolated database (§5.2). This follows the approved value-object model; no design conflict was found.

## 3. Command, curated record and API

**Curated record:** `ReligionTexts.Api/Curation/Sources/bibliography.json`, copied next to the application, outside the folder that `acquire` and `import` scan. It is read strictly: an unknown, missing, null or wrongly typed property, or malformed JSON, ends with `CuratedSourceRecordsException`, with the line and byte position and without the parser's message.

**Command `bibliography record`:**
- It checks the whole file (null entries, duplicate keys, every value through the domain) before it takes the lock.
- It runs under its own non-waiting advisory lock `bibliography`. A concurrent run ends with "Another bibliography curation is running. Nothing was changed."
- It records what is missing and leaves what is equal, in one save. The outcome is `Recorded` or `Unchanged`, with `recorded`, `unchanged` and `notInCuratedFile` (recorded, no longer in the file; never deleted).
- A recorded reference is never changed. Any difference, including a different verification level in either direction ("recorded V, file RS"), refuses the whole run with `DomainRuleException`, and nothing is written.
- It never fetches a URL or resolves an identifier.

**API** (read-only; `?lang=en|uk|ru` is validated as elsewhere, but bibliographic metadata is never localized):

| Route | Answer |
|---|---|
| `GET /api/bibliography` | Every recorded reference, ordered by key (ordinal) |
| `GET /api/bibliography/{key}` | One reference; an unknown key answers 404, a blank or overlong key 400 |

Each item holds `key`, `authors`, `title`, `titleLanguage`, `container`, `volume`, `edition`, `year`, `pageStart`, `pageEnd`, `doi`, `links` (`url`, `label`), `verification` (`level`, `checkedOn`, `basis`) and `decisionReference`. There is no rights or access field: a reference is metadata, not corpus, and a link grants no access to a restricted corpus.

**Read contract of citations,** for owners from M07-E onward: `CitationDto` = `reference` (`key`, `authors`, `title`, `titleLanguage`, `year`, `verificationLevel`), `locator`, `quotation`. `CitationValues.ResolveAsync` turns curated citations (reference key, locator, quotation) into values and refuses the whole list when any key is not recorded; `CitationValues.ToDtosAsync` builds the contract.

**Curated references** (all level V, as the M02 research records them; every string copied from `docs/research`):

| Key | Research basis | Notes |
|---|---|---|
| `analayo-2011-comparative-study-majjhima-nikaya` | BUDDHIST_SOURCES BS-18; BUDDHIST_PARALLELS | Year 2011; links to the author's PDFs of volumes 1 and 2; no publisher recorded |
| `analayo-bucknell-correspondence-table-majjhima-nikaya` | BS-27 | Journal of the Centre for Buddhist Studies, Sri Lanka, IV, from p. 215. **No year:** the research says it is not verified |
| `analayo-2012-chinese-parallels-dhammacakkappavattana-sutta-1` | BUDDHIST_PARALLELS §5; LANGUAGE_COVERAGE | *JOCBS* 3 (2012): 12–46. The container is the abbreviation the research gives |
| `bingenheimer-digital-comparative-catalog-agama-literature-v3` | BS-26 | Edition "Version 3". **No year:** the page says 2006 and the XML title 2003. The author is the surname the research gives. The reference is not the dataset and acquires nothing |
| `nasscal-e-clavis-gospel-of-thomas` | HISTORICAL_CHRONOLOGY C-X3; CHRISTIAN_WITNESSES §6 | NASSCAL e-Clavis, created October 2019, checked 2026-10-22. **No author** recorded in the research |

Each record's `basis` names its research record, and its decision reference says that the worker selected it as an implementation default under this run's scope, pending review.

## 4. Implementation defaults

Routine choices within the delegated scope ("Implementation defaults within scope may be decided and documented without repeated approval"). Each can be revisited by a later decision.

| # | Default | Why |
|---|---|---|
| BD1 | The reference and the citation are in the Sources area (Domain, Application, endpoints, `Curation/Sources/`) | DOMAIN_MODEL §3 places both in Sources. Its §5.1 also lists `Citation` among the shared value objects of `Domain/Common`, but a citation is built from a recorded reference, and `Common` does not depend on an area |
| BD2 | The level is an enum with the research codes V, VA and RS; the command never changes a stored level, up or down | No silent upgrade or overwrite; a correction needs a later design |
| BD3 | Values are verbatim: no trimming and no Unicode normalization; NFC and NFD forms are different values | Exact preservation; a normalization-only difference is reported, not hidden |
| BD4 | `Year` is an optional verbatim string with at least one digit, not a `HistoricalDate` | A publication year is a bibliographic label; historical dates are M07-E's |
| BD5 | Pages are optional verbatim strings (roman numerals allowed); the last page needs the first | The research records "from p. 215" without a last page |
| BD6 | Authors are an ordered list of name strings, possibly empty; no `Person` link | The research gives names only; persons come later |
| BD7 | A list of links (URL, label) replaces PERSISTENCE_DESIGN's single `url`; DOI is the only other identifier, in its bare form | Anālayo 2011 has one PDF per volume; no other identifier is recorded in the research |
| BD8 | No publisher field; `container`, `volume` and `edition` are optional | Not in DOMAIN_MODEL and not recorded in the research |
| BD9 | Each check records its date (not after recording), its basis and a decision reference | The evidence for the level stays visible |
| BD10 | Citations live in owner tables through `CitationMapping.OwnsCitations`; no generic citation table; none is migrated before an owner exists | DOMAIN_MODEL's value object and PERSISTENCE_DESIGN's `*_citation` tables |
| BD11 | A quotation has at most 300 Unicode characters, checked in the domain and in the database | LICENSING_ASSESSMENT B7 asks for short quotations without a number |
| BD12 | Resolving citations refuses the whole list when any reference is missing and never creates one | No invented reference |
| BD13 | The command follows the catalogue commands' rules, with its own lock `bibliography` | Same behaviour; bibliography and catalogue runs do not block each other |
| BD14 | The API is not filtered by rights, returns every level with its code, and ignores the language for its values | Metadata, not corpus; levels are never upgraded |
| BD15 | Five references from the M02 research, all V, are the curated record | The references the research uses for MN 10, SN 56.11 and the Gospel of Thomas |
| BD16 | `CuratedJsonFile.Load` gained an overload that reports failures with the caller's exception type; the catalogue keeps `CuratedCatalogueRecordsException` | One strict reader; each area reports its own errors |

## 5. Verification (2026-11-14)

### 5.1 Environment

- **Image,** built with `docker build -f backend/Dockerfile` from the working tree: `religiontexts-api:verify-m07d-20261114` = `sha256:9cac3b601ea1a76e57d2205e8ec8acc124540f27683d07198019650800d240bc`. It is the only tag added. The SHA-256 of all 262 build inputs is recorded.
- **Isolated Compose projects,** each with its own volume, a loopback port, an env file with a random password and a read-only copy of the source store. Their resolved configuration was checked before any write:
  - `rtm07d-fresh` 18501, `rtm07d-upgrade` 18502, `rtm07d-fixtures` 18503;
  - `rtm07d-citations` and `rtm07d-citations-2` (PostgreSQL only; the harness ran on their Compose networks).
- **Live baseline:** read-only snapshots and a `pg_dump` in a read-only transaction (SHA-256 `23112724…`), with snapshots before and after it equal to the baseline.
- **Evidence:** `data/verification/20261114-001/` (gitignored): `d-*.sh`, `gen-d-fixtures.js`, `d-api-checks.js`, `citation-harness/` and `checkpoints.md`.

### 5.2 Results

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln -c Release`: 0 warnings, 0 errors. Five projects; no package or package reference changed. `has-pending-model-changes`: none. No test project |
| Migration | Generated by `dotnet ef` 10.0.13. Its SQL creates 3 tables and 4 indexes and adds its history row, nothing else |
| Empty database (`rtm07d-fresh`) | `migrate` applied all 5 migrations. `bibliography record`: `Recorded` 5 (5 authors, 6 links); the repeat was `Unchanged`, with all four snapshots identical. `catalogue traditions` still worked. API checks 30/30 |
| Live copy (`rtm07d-upgrade`) | The restored dump equalled the live baseline. The M07-B/C API passed smoke 66/66. With it still serving, the candidate's `migrate` applied only `BibliographicReferences`; then `Recorded` 5, `Unchanged`. All five catalogue verbs gave `Unchanged`, with identical snapshots. The M07-B/C API, not recreated, passed smoke 66/66 on the upgraded database (`/api/bibliography` 404). The candidate API: smoke 66/66, API checks 30/30, 33 existing responses in en, uk and ru byte-identical to M07-B/C's, browser 241/241, 1,649 log entries, all Information |
| Refusals (`rtm07d-fixtures`) | 32 refusal fixtures (33 runs: V→RS ran before and after the synthetic records) refused with exit 1, a message and all four snapshots identical: duplicate key; conflicting title with a new record; level `v`, `X`, ` V`; DOI as a resolver URL; last page without first; year without a digit; trailing space; blank, null or missing authors; a tab; bad or future check date; unknown property; missing verification; malformed JSON; language tags `en_GB` and empty; duplicate link; `ftp` link; key with a space; swapped authors; NFD instead of NFC; removed year; changed check date; null reference; V→RS, RS→V, VA→V; NFC instead of a stored NFD. The fixture `english` was accepted (§5.3) |
| Synthetic VA, RS and Unicode records | `Recorded` 3, then `Unchanged`. Greek, Cyrillic, CJK, Hebrew, astral and decomposed names are stored byte for byte, in order, and returned so by the API. A file without them: `Unchanged`, 4 keys in `notInCuratedFile`, nothing deleted. API checks against every record of that database: 70/70 |
| Concurrency | The same file twice at once: one `Recorded`, one refused by the lock. Three files at once: one `Unchanged`, two refused by the lock. Every key was recorded whole, once; the refused files recorded on rerun |
| Database constraints | Refused directly: duplicate key, unknown level, DOI as a URL, last page without first, author position 0, duplicate author position, duplicate link URL, author of a missing reference. A valid row was accepted (rolled back). Deleting a reference deletes its own authors and links |
| Citations (harness) | `rtm07d-citations-2`: **38/38**. The model's DDL for the three tables equals the migration's. Five citations from the research (`vol. 1: 90 n. 328`, `vol. 1: 96`, `vol. 2: 875–877` with its quotation and ellipsis, `p. 220`, `"Study" section` with its quotation) were saved and reloaded in order, byte for byte; their contract carries the reference's stored values and level V; VA and RS citations keep their levels. Refused: missing references (named, nothing written), a blank key, a null citation, empty, padded or tab locators, empty or padded quotations, 301 characters. 300 astral characters are accepted by the domain and by PostgreSQL. In SQL: a missing reference 23503, an empty locator and bad quotations 23514, deleting a cited reference 23001 (`RESTRICT`), through EF Core as well, with its authors and links kept. One save with a valid owner and an owner citing an unsaved reference wrote neither. Deleting an owner deletes its citations, not the references |
| Live (§5.4) | Unchanged |

### 5.3 Harness corrections (failed runs kept)

Neither was an application defect.
- **Fixture r17** (`titleLanguage` `english`) expected a refusal. `english` is well-formed under the existing syntax-only `LanguageTag` rule (RFC 5646 allows a 5–8 letter language subtag), so it was accepted and recorded in the fixture database. Two malformed tags, `en_GB` and an empty one, were then refused.
- **Citation harness, first run** (`rtm07d-citations`): 36/38. It expected SQLSTATE 23503 for deleting a cited reference, but PostgreSQL reports `ON DELETE RESTRICT` as 23001 `restrict_violation`, from the expected constraint. With the expectation corrected, the second run on the same dump passed 38/38. The first run's source is kept.

### 5.4 Database deltas and live comparison

- **Isolated, after the upgrade path:** 3 new tables with the curated rows (`bibliographic_reference` 5, `_author` 5, `_link` 6); 59 added schema-object lines, all about these tables, none removed; one migration row added. The 15 original tables' fingerprints and every catalogue row are unchanged.
- **Live:** nothing changed. The final read-only comparison of 2026-11-14T15:49:44Z equals the baseline of 15:14:36Z:
  - container IDs, images, start times, 0 restarts, the volume and the postmaster start;
  - all four snapshot sets and the source store;
  - the tags, apart from the new `verify-m07d-20261114`;
  - readiness 200; `HEAD` = `origin/main` = `8d33e2d4`.
- **Task resources:** stopped, not removed: the five projects and their volumes, the verification tag, and the dumps inside the evidence folder. Removing them is the owner's call.

## 6. Limits

- Not reviewed, deployed or committed. M07-E, M07-F and the full M07 acceptance remain.
- No research record with level VA or RS has enough metadata for a reference, so those levels were tested with synthetic fixtures only.
- The 2012 article's container is the abbreviation *JOCBS*, and the Bingenheimer catalogue's author is a surname only, as the research gives them. Two references have no year, because the research does not verify one or its sources disagree.
- `titleLanguage` is checked for syntax only, like every `LanguageTag` (§5.3).
- Citations keep their order in the harness, but no column records it; an owner that needs a guaranteed order should add a position (M07-E/F design).
- No production table owns citations yet; the mapping is proven with a verification-only owner.
- *2026-11-14 (M07-E, Bridge run 20261114-002):* the independent review of M07-D (no blocking findings, not an acceptance) required a persisted order in the first real owner. M07-E's dating tables are that owner: `OwnsCitations` now maps a `position` column (from 1, unique per owner) and accepts owned-type owners; `Citation.Create` is unchanged. The verification-only harness owner above predates the position column and is kept as this block's evidence, not rebuilt. See [M07E_DESIGN_VERIFICATION §2](M07E_DESIGN_VERIFICATION.md#2-model).
- The migration's `Down` method was not executed.
- There is no bibliography UI; the browser run is a regression check of the existing UI.
- The `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13 advisory is unchanged and stays a separate item.
