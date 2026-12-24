# M07-E — historical dates and work dating hypotheses: design and verification record

**Created:** 2026-11-14 (Bridge run 20261114-002, task 001) · Related: [M07_PROGRESS](M07_PROGRESS.md#9-block-m07-e-implemented-and-verified-in-isolation-2026-11-14) · [Status](STATUS.md) · [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [backend/README](../backend/README.md#dating-hypotheses-m07-e) · [M07D_DESIGN_VERIFICATION](M07D_DESIGN_VERIFICATION.md) · [DOMAIN_MODEL §6.10](architecture/DOMAIN_MODEL.md#610-historical-dates-and-hypotheses-oq-10--r-r-07-r-30) · [PERSISTENCE_DESIGN](architecture/PERSISTENCE_DESIGN.md) · [HISTORICAL_CHRONOLOGY](research/HISTORICAL_CHRONOLOGY.md)

**State on 2026-11-14: implemented and verified in isolation, ready for independent review.**
- Not reviewed, not accepted, not deployed, not committed. Deployment, commit and push are not authorized by this run.
- It is built on the uncommitted M07-D working tree, which was independently reviewed on 2026-11-14 without blocking findings and is also not deployed.
- The live stack was only read. It still runs the M07-B/C image `sha256:43f8ce6e…` without M07-D or M07-E (§5.4).
- M07-E does not complete M07 (§6).

This is the worker's record. It decides and accepts nothing. The choices in §4 are implementation defaults within the delegated scope ("Routine implementation choices are delegated"), not owner decisions.

## 1. Scope

The owner-approved goal of run 20261114-002 (2026-11-14) covers M07-E: historical dates and work dating hypotheses with bibliographic evidence — `HistoricalDate`, the work `DateClaim`/`DatingHypothesis`, persistent owned citations, a schema migration, atomic and idempotent curated recording, a read-only API that serves only displayable dates, documentation and isolated verification.

Excluded: M07-F and later blocks, manuscripts and witnesses, publications' dates, a universal subject or claim engine, a timeline UI, search, AI, new production works, corpus acquisition or import, rights changes and any live change.

**What the research allows.** The only work in this library is `john`. HISTORICAL_CHRONOLOGY C-X2 gives its composition as "commonly given as about 90–100 CE", a minority earlier, older scholarship later, all at level **RS** from "secondary summaries (search results)", and says it "needs a reference work before display". No bibliographic reference for that claim is recorded in the research or in M07-D's bibliography. The Gospel of Thomas statement (C-X3, V) is about a work this library does not hold. Therefore the production record has **no hypothesis**, and `john` is shown as undated (§3, ED14). V, VA and RS, competing claims and the date shapes were exercised with clearly synthetic records in an isolated database only (§5).

## 2. Model

**`HistoricalDate`** (value object, `Domain/Common`; DOMAIN_MODEL §5.1, §6.10; R-07, R-30; DATA-12):

| Value | Meaning |
|---|---|
| `Kind` | `Point`, `Range`, `TerminusPostQuem`, `TerminusAnteQuem` or `Unknown` |
| `EarliestYear`, `LatestYear` | **Astronomical** years: 1 CE = 1, 1 BCE = 0, 100 BCE = −99. Null for an open end or an unknown date. Never `DateTime` |
| `Precision` | `Year`, `Decade`, `Century` or `Millennium`; null only for `Unknown` |
| `Circa` | The source qualifies the date as approximate |
| `SourceExpression` | The date exactly as the source states it ("III (A)", "about 90–100 CE"); required; no trimming inside and no Unicode normalization |

Rules (domain and database):
- **Point:** both years; one unit of its precision. At year precision the years are equal; otherwise the span is exactly 10, 100 or 1000 years. Both century conventions are accepted (INTF's "III" = 200–299, or 201–300); the bounds keep the source's.
- **Range:** both years, earliest before latest. At year precision at least two years (a one-year range is a point); otherwise a whole number of units, at least two.
- **Terminus post quem:** only the earliest year. **Terminus ante quem:** only the latest year. The year is the one the source names; whether the source means it inclusively ("by 70") or exclusively ("before 70") stays in the expression, and no year is added or subtracted.
- **Unknown:** no years, no precision, no circa flag.
- Years from −9999 to 9999 (10000 BCE to 9999 CE).
- No numerical precision is manufactured: "late 4th century" is a century-precision point with that expression, not a guessed year range. No calendar conversion (Buddhist Era, regnal years) is inferred: such a date keeps its expression and gets years only where the source states the CE/BCE equivalent.

**BCE/CE conversion** (`HistoricalYears`): an astronomical year `y ≥ 1` is `y CE`; `y ≤ 0` is `(1 − y) BCE`. So 0 is 1 BCE, −99 is 100 BCE, and 1 BCE is directly followed by 1 CE. Display never shows a year 0 (TL-02). The curated file writes years as `100 BCE` or `90 CE` and refuses `0 CE`, `0 BCE`, signs, leading zeros, lower-case eras and other forms.

**`DateClaim`** (value object, `Domain/Library`; §6.10):
- `EventType`: `Composition` (C) or `TextualFormation` (H) for works; `WitnessProduction`, `Translation`, `EditionOrDigitalInput` and `Canonization` exist in the enum and are refused for works (§4 ED7).
- `Date` (`HistoricalDate`), `ClaimType` (`Traditional`, `Scholarly`, `Catalogue`, `Bibliographic`), `Basis` (`Palaeographic`, `Radiocarbon`, `Colophon`, `InternalEvidence`, `CitationByLaterAuthors`, `CatalogueStatement`, `TraditionalAccount`, `Other`).
- `Status`: `Unassessed` (default; takes no status citation), or `WidelyHeld`, `MinorityView`, `Disputed`, each needing at least one **status citation** of its own, separate from the date's citations. Consensus is never assumed.
- Its **own verification**: `VerificationLevel` (V, VA, RS), `CheckedOn` (not later than the recording date), `VerificationBasis`. It is independent of the cited references' levels: citing a reference with V metadata never makes a claim V, and nothing derives one level from the other.
- `Citations`: at least one (I-04), in order. `IsDisplayable` is true only for V and VA.

**`DatingHypothesis`** (aggregate root, `Domain/Library`; §5.3, LIB-10, I-04): `Key` (stable, unique), `WorkId`, `Claim`, `DecisionReference`, `RecordedAt`. Several hypotheses may exist for the same work and event; none is preferred, merged or replaced.

**`Citation` (M07-D, extended compatibly):** it now has a `Position` (1, 2, 3, … per owner list). `Citation.Create` is unchanged and leaves the position 0; the owner places its citations (`Citation.InOrder`) when it takes them. `Citation.SameAs` compares reference, locator, quotation (ordinal) and position.

**Migration `20261114174132_WorkDatingHypotheses`** (additive only; its SQL creates 3 tables and 6 indexes and adds its history row, nothing else):
- `dating_hypothesis`: `id`, unique `key`, `work_id` (`ON DELETE RESTRICT`), `event_type`, `date_kind`, `earliest_year`, `latest_year` (`integer`), `precision`, `circa`, `source_expression`, `claim_type`, `basis`, `status`, `verification_level`, `checked_on` (`date`), `verification_basis`, `decision_reference`, `recorded_at`. Checks: every enum; `event_type` is `composition` or `textual_formation` (the subject is a work); the shape and span of each date kind; the year bounds; a non-empty expression. Index on `work_id`.
- `dating_citation` (the date's citations) and `dating_status_citation` (the status's citations), both mapped by M07-D's `CitationMapping.OwnsCitations`: identity key; `dating_hypothesis_id` (`ON DELETE CASCADE`: citations are values of their hypothesis); `position` (≥ 1, unique per hypothesis: the stored order); `bibliographic_reference_id` (`ON DELETE RESTRICT`); `locator` (non-empty) and `quotation` (1–300 characters).
- Rules that span rows (at least one date citation; status citations exactly when the status is not unassessed) are the domain's, applied by the recording command; a row check cannot express them.

**Change to M07-D's shared mapping** (compatible): `OwnsCitations` now maps the `position` column with its check and unique index, sets the owner's foreign key explicitly (by default `{owner type}Id`, the name EF Core used before), and has an overload for an owner that is an owned type (the date claim, stored in its hypothesis's row). M07-D migrated no citation table, so no existing table changes. M07-D's verification-only harness owner predates the position column; that harness is kept as M07-D evidence and is not part of this build.

## 3. Command, curated record and API

**Curated record:** `ReligionTexts.Api/Curation/Library/datings.json`, copied next to the application, outside the folder that `acquire` and `import` scan. It is read with the catalogue's strict reader: an unknown, missing, null or wrongly typed property, or malformed JSON, ends with `CuratedCatalogueRecordsException`, with the line and byte position. Shape of one entry:

```json
{
  "key": "…", "work": "john", "eventType": "Composition",
  "date": { "kind": "Range", "sourceExpression": "…", "circa": true, "earliest": "90 CE", "latest": "100 CE", "precision": "Year" },
  "claimType": "Scholarly", "basis": "Other", "status": "Unassessed",
  "verification": { "level": "RS", "checkedOn": "2026-10-23", "basis": "…" },
  "citations": [ { "reference": "<bibliography key>", "locator": "p. 12", "quotation": "…" } ],
  "statusCitations": [],
  "decisionReference": "…"
}
```

**The production record is empty** (`{ "hypotheses": [] }`, ED14): the evidence does not permit a displayable date, and the RS claim C-X2 has no recorded bibliographic reference to cite (I-04 needs a citation; a reference for unnamed "search results" would be invented metadata).

**Command `dating record`:**
- It checks the whole file first: null entries or citations, duplicate keys, and every value that needs no database (names of enums, exact years, date shape, verification level and date) through the domain. Messages name the hypothesis.
- It runs under its own non-waiting advisory lock `dating`. A concurrent run ends with "Another dating curation is running. Nothing was changed."
- Every named work must exist, and every cited reference must be recorded; all citations of the file are resolved in one query, and one missing key refuses the whole file. A citation never creates a reference.
- It records what is missing and leaves what is equal, in one save (one transaction): `Recorded` or `Unchanged`, with `recorded`, `unchanged` and `notInCuratedFile` (recorded, no longer in the file; never deleted).
- A recorded hypothesis is never changed. Any difference — work, event, any part of the date, claim type, basis, **status**, status citations, **verification level** (either direction), check date, basis, citations or their order, decision reference — refuses the whole run, and nothing is written. Repeating the command with the same file writes nothing, so no row or timestamp changes.

**API** (read-only; `?lang=en|uk|ru` validated as elsewhere; only the work title is localized):

| Route | Answer |
|---|---|
| `GET /api/works/{key}/dates` | `workKey`, `workTitle`, `undated`, `hypotheses`: the work's **V and VA** hypotheses, ordered by event type and key (no preference). `undated: true` and `[]` when it has none. A work without a readable text version answers 404, exactly like an unknown work (as `GET /api/works/{key}`) |
| `GET /api/dating-hypotheses/{key}` | One V or VA hypothesis. An RS hypothesis, an unknown key and a hypothesis of a work without a readable version all answer the same 404 |
| `GET /api/dating-hypotheses` | No such route: 404 through the API fallback, so no unfiltered list exists |

The RS exclusion is in the database query of both routes (`verification_level IN (verified, verified_from_archive)` by name, so a future level is excluded until the rule names it). The mapping to the contract also refuses a non-displayable claim, as a guard against a future caller.

Each hypothesis holds `key`, `workKey`, `workTitle`, `eventType`, `date` (`kind`, `earliest` and `latest` as `{astronomical, year, era}` with `era` `BCE` or `CE`, `precision`, `circa`, `sourceExpression`), `claimType`, `basis`, `status` (`value`, `citations`), `verification` (`level`, `checkedOn`, `basis`), `citations` (M07-D's `CitationDto`, in stored order) and `decisionReference`. The era labels are localized by a future UI (TL-02). There is no timeline UI in this block.

## 4. Implementation defaults

Routine choices within the delegated scope. Each can be revisited by a later decision.

| # | Default | Why |
|---|---|---|
| ED1 | `HistoricalDate` is in `Domain/Common`; `DateClaim` and `DatingHypothesis` in the Library area; `Citation` stays in Sources | §5.1 lists `HistoricalDate` among the shared value objects; §3 places dating hypotheses in Library |
| ED2 | Astronomical years are `int`/`integer`, bounded to −9999..9999 | R-07; the bound only catches typing errors |
| ED3 | Point = one unit of its precision, convention-agnostic; range = at least two units; termini have one bound, the year the source names, with no ±1 arithmetic | Honest bounds without imposing a century convention or inventing exclusivity |
| ED4 | One precision per date; a date stated with mixed precision is recorded at the coarser precision with its expression | No manufactured precision |
| ED5 | Curated years are written `<n> BCE` / `<n> CE`; storage is astronomical; the API returns both, with the era as a code | Year-zero mistakes are refused where they are typed; display needs no conversion; labels are UI text |
| ED6 | The source expression is required for every kind, verbatim | §6.10 keeps the verbatim expression |
| ED7 | Only works are subjects; only `Composition` and `TextualFormation`; other events are refused in the domain and by a check. Translation needs an ancient-version work form, which is not modelled; the subjects of canonization are undefined | §6.10 event–subject rules; no polymorphic subject or future columns before they are needed |
| ED8 | Status defaults to `Unassessed`; any other status needs its own citations, stored in `dating_status_citation` | §6.10 ("each label with its own citation"); the task forbids assuming consensus |
| ED9 | The claim has its own level, check date and basis; displayable = V or VA, named positively; the command never changes a stored level | §6.10 display eligibility; M07-D BD2 |
| ED10 | Citation order is stored as `position` in every citation table; M07-D's mapping is extended compatibly | REVIEW-001 requires persisted order in the first owner |
| ED11 | Competing hypotheses have no preferred flag and no uniqueness beyond the key; the API orders them by event type and key | LIB-10, TL-05: all hypotheses stay distinguishable; no silent winner |
| ED12 | Command `dating record`, file `Curation/Library/datings.json`, lock `dating`; the M07-D command's rules (all or nothing, never overwrite, report what the file no longer lists) | Same behaviour as the other curated records |
| ED13 | Dates of a work are served only when the work has a readable text version; RS and unknown keys share one 404; no list route | The catalogue never describes an unreadable work; no route can serve RS as a date |
| ED14 | The production record is empty: John stays undated | C-X2 is RS and cites only search results; no traceable reference exists; Thomas is not a work here |
| ED15 | Enum names in the file and the API (`TerminusPostQuem`), snake_case text in the database | The catalogue's conventions (`BookChapterVerse`) and PERSISTENCE_DESIGN §2 |
| ED16 | `Citation.Create` keeps its M07-D signature; positions are assigned by the owner | M07-D callers keep compiling; a citation's place belongs to its owner's list |

## 5. Verification (2026-11-14)

### 5.1 Environment

- **Image,** built with `docker build -f backend/Dockerfile` from the working tree: `religiontexts-api:verify-m07e-20261114` = `sha256:8888ad9a495ed26dfe32251dec2dc1b8bfca5bb064d70cace046590de1abeed9`. It is the only tag added. The SHA-256 of all 274 build inputs is recorded.
- **Isolated Compose projects,** each with its own volume, a loopback port, an env file with a random password and a copy of the source store; their resolved configuration was checked before any write: `rtm07e-fresh` 18511, `rtm07e-upgrade` 18512, `rtm07e-fixtures` 18513.
- **Live baseline:** read-only snapshots and a `pg_dump` in a read-only transaction (SHA-256 `9836a109…`), with snapshots before and after it equal to the baseline. The upgrade path used the reviewed M07-D image (`sha256:9cac3b60…`) for the D step.
- **Evidence:** `data/verification/20261114-002/` (gitignored): `e-*.sh`, `gen-e-fixtures.js`, `e-api-checks.js`, `sql/e-constraints.sql`, `checkpoints.md` and `task001-report.md`.

### 5.2 Results

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln -c Release`: 0 warnings, 0 errors, five projects; `dotnet ef migrations has-pending-model-changes`: none. No package changed |
| Migration SQL | `WorkDatingHypotheses` creates 3 tables and 6 indexes and inserts its history row; it alters and drops nothing |
| Fresh database (`rtm07e-fresh`) | All 6 migrations apply to an empty database. `bibliography record` `Recorded` 5. `dating record` with the production file: `Unchanged` twice, the four snapshots identical, 0 dating rows. Dates API checks **21/21** (no works: every work route answers 404, no list route, validation 400); bibliography API **30/30** |
| Cumulative upgrade (`rtm07e-upgrade`) | The restored copy equals the live baseline. On the M07-B/C image: smoke **66/66**. M07-D image: `migrate`, `bibliography record` `Recorded` 5, smoke **66/66**, bibliography **30/30**. Candidate `migrate` applied only `WorkDatingHypotheses` while the M07-D API kept serving. `dating record` `Unchanged` twice; `bibliography record` and the five catalogue verbs `Unchanged`; all snapshots identical. The M07-D API on the M07-E database: smoke **66/66**, bibliography **30/30** |
| Candidate API on the upgraded copy | Smoke without `-Import` **66/66**; bibliography **30/30**; 42 existing endpoint responses (en, uk, ru, including bibliography) **byte-identical** to the M07-D API's on the same data; browser journeys **241/241**; dates checks **46/46** after a script correction (§5.3). `john`: `200`, `undated: true`, `hypotheses: []`. API log: 1,679 lines, all `Information` |
| Fixture base (`rtm07e-fixtures`) | A dump of the upgraded copy restored with all four snapshots identical; the mounted fixture file verified by SHA-256 inside the container. Three synthetic references (`fixture-e-ref-v`, `-va`, `-rs`) recorded with a fixture bibliography file, and one synthetic work without a text version inserted by SQL, in this isolated database only. The production file: `Unchanged` |
| Refusals (54 files) | Each ends with its expected error and leaves the four snapshots identical: duplicate key; missing work; a missing reference in the middle of the file; the events witness production, translation, canonization and edition for a work; reversed, one-year, one-century and 16-year-decade ranges; a century point spanning 99 years; a year point spanning two; the years `0 CE`, `0 BCE`, `-5 CE`, `05 CE`, `100 bce`, `100BCE` and `AD 100`; years beyond ±9999; unknown with a year, a precision or circa; termini with the wrong bound or no precision; a point without precision; a range without its latest year; an assessed status without status citations; an unassessed status with one; no citations; the levels `v` and `X`; a malformed (`14.11.2026`) or future check date; an unknown or a missing property; enum names in lower case, as a number or combined; an empty, padded or control-character expression; malformed JSON; a 301-character quotation; an empty locator; a null citation; a key with a space; an unknown status name; a null or missing `hypotheses` |
| RS only (`s00`) | One RS hypothesis of `john`, citing the reference with **V** metadata: `Recorded`. Dates API **62/62**: `john` is `undated: true` with `[]`, the RS key's detail answers 404, and neither its key nor its expression appears in any response |
| All shapes (`s01`, 11 hypotheses) | `Recorded` 11 (14 date citations, 4 status citations), then `Unchanged` with identical snapshots. Competing V and VA hypotheses for `john`'s composition and textual formation, every kind (point, range, both termini, unknown), every precision, BCE years, ranges across the era, `1 BCE` (astronomical 0) and `1 CE`, the statuses unassessed, widely held, minority view and disputed with their own citations, the RS hypothesis, and a V hypothesis of the unreadable work. Dates API **75/75**: exact DTOs computed from the file by the script's own BCE/CE rule, citations in stored order and byte for byte, event-then-key order, RS absent, the unreadable work and its hypothesis 404, no list route, validation 400, `en`/`uk`/`ru` equal except the work title. After restarting the API: **75/75** again, rows unchanged |
| Conflicts (10 files) | Each refused whole, snapshots identical: status change; RS→V; V→RS; citation order swapped; changed locator; quotation removed; expression in Unicode NFD; a new hypothesis together with a changed date (the new one is not written either); changed check date; added status citation |
| Subset and production after `s01` | `Unchanged`; `notInCuratedFile` lists the hypotheses the file omits (11 for the production file); nothing deleted; snapshots identical |
| Concurrency | The same file twice at once: one `Recorded`, the other "Another dating curation is running. Nothing was changed."; three different files at once: one `Recorded`, two refused by the lock. Serial reruns: `Unchanged`, `Recorded`, `Recorded`. Every stored citation list has positions 1, 2 |
| Database rules (`sql/e-constraints.sql`, one rolled-back transaction) | 52 statements. 41 refused as expected: the work-event check (witness production, translation); every enum check; the date-shape check for 14 malformed shapes; the year bounds; the empty expression; a level written as a code; the missing work (foreign key); the duplicate key (unique index); a null expression (NOT NULL); citation position 0 and a duplicate position; a missing reference or hypothesis; an empty locator; empty and 301-character quotations; position 0 and a missing reference for status citations; deleting a cited reference or a dated work (`ON DELETE RESTRICT`, SQLSTATE 23001); repointing a citation to a missing reference. 11 valid controls accepted, among them a two-century range across the era, an INTF-convention century, a BCE millennium, a terminus at 1 BCE and a 300-character quotation; deleting a hypothesis removed its citations. Snapshots identical afterwards |
| Final API (`rtm07e-fixtures`) | Dates API over everything recorded: **80/80**; bibliography with the eight references: **42/42**. API log: 241 lines, all `Information` |

### 5.3 Script corrections (failed runs kept)

- **Dates checks on the upgraded copy, first run 42/46** (`e-upgrade/run.txt`). The four failures were the check script's own: it compared each response's `workTitle` with a `workTitle` property of `GET /api/works/{key}`, which that endpoint calls `title`. The API was not changed. After correcting the script, the same stack and data passed **46/46**, with all four snapshots equal to the run's final ones (`e-upgrade/rerun.txt`). The first run is kept.
- No other run failed. On the empty database, the first snapshot queries report that the tables do not exist yet; that is expected before `migrate`.

### 5.4 Database deltas and live comparison

**Upgraded copy against the live baseline** (after M07-D and M07-E, all verbs, the API and the browser):
- The fingerprints of every original table are identical.
- The identifiers gain exactly two migration rows, `20261114152458_BibliographicReferences` and `20261114174132_WorkDatingHypotheses`.
- The schema objects lose nothing and gain 177 lines, all of the six bibliography and dating tables: 55 columns, 77 constraints (checks, keys and foreign keys), 16 indexes, and 29 continuation lines of the multi-line date-shape check.
- The catalogue gains the six new tables: the bibliography tables with the five curated references, the dating tables empty.

**Live stack** (read-only; `final/`, 2026-11-14T18:05:01Z, against `baseline/`, 17:36:24Z):
- The API container `f5c75aee…` (image `sha256:43f8ce6e…`, M07-B/C) and the PostgreSQL container `fc71d374…`: identical identity, start time (17:19:52Z), 0 restarts, healthy; `/health/ready` 200. The volume `religiontexts_pgdata` is unchanged (created 2026-10-26).
- The fingerprints, identifiers, schema objects and catalogue are byte-identical to the baseline, which itself equals M07-D's final live snapshots. The live database has no M07-D or M07-E table.
- The source store is identical (one file; its hash equals its name).
- Tags: only `verify-m07e-20261114` was added. `local` still points to `sha256:43f8ce6e…`, and `verify-m07d-20261114` to `sha256:9cac3b60…`.
- Containers and volumes: the six `rtm07e-*` containers are stopped, and their three volumes are kept. No other container or volume was added, changed or removed.
- *Observation:* both live containers had been restarted at 17:19:52Z, before this run's baseline (between 15:56Z and 17:19Z, after M07-D's run ended), with the same container IDs and 0 restarts. This run did not cause it; it is probably a Docker daemon restart.

## 6. Limits and what remains

- Not reviewed, deployed or committed. M07-D and M07-E are both uncommitted and undeployed.
- **No production dating exists.** John's composition date remains RS in the research and needs a reference work before it can be recorded as displayable; finding one is a research task outside this run. V, VA and RS were exercised only with synthetic records in an isolated database.
- Only works are subjects, and only composition and textual formation. Still to do for the full dating model: collections; witnesses and scribal hands (M08); translation dates of ancient versions (needs a work form); publications' edition and translation `DateClaim`s; persons' life dates; EDTF interchange; the timeline (TL-01–TL-06), which is UI work.
- The rules that span rows (at least one date citation; status citations exactly when the status is assessed) are enforced by the domain and the command, not by the database.
- Both century conventions are accepted as recorded, so stored bounds may follow either; nothing normalizes them.
- The migration's `Down` method was not executed.
- There is no dating UI; the browser run is a regression check of the existing UI.
- The task's wording names M07-F/G; the repository's documents define M07-F (approved editorial texts) and list classification schemes and the remaining DOMAIN_MODEL §5.8 tables as further M07 work. All of that, and the full M07 acceptance, remain.
  - *Correction of 2026-11-14 (run 20261114-003):* this record's wording overstated M07's remaining scope. DOMAIN_MODEL §5.8 lists for M07 only the dating of works, which this block built; the other subjects in the bullet above belong to the full dating model, not necessarily to M07 (witnesses are M08). Classification schemes are named neither in ROADMAP M07's scope nor in §5.8; they came from the M07-A goal's exclusion list. M07-F is now built ([M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md), which also lists the M07 scope facts).
- The `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13 advisory (NU1903) is unchanged and stays a separate item.
