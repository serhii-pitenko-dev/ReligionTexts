# M07-F — editorial texts of traditions: design and verification record

**Created:** 2026-11-14 (Bridge run 20261114-003, task 001) · Related: [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md) · [M07_PROGRESS](M07_PROGRESS.md#10-block-m07-f-implemented-and-verified-in-isolation-2026-11-14) · [Status](STATUS.md) · [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [backend/README](../backend/README.md#editorial-texts-of-traditions-m07-f) · [M07E_DESIGN_VERIFICATION](M07E_DESIGN_VERIFICATION.md) · [DOMAIN_MODEL](architecture/DOMAIN_MODEL.md) · [PERSISTENCE_DESIGN](architecture/PERSISTENCE_DESIGN.md)

**State on 2026-11-14: implemented and verified in isolation, ready for independent review.**
- Not reviewed, not accepted, not deployed, not committed. Deployment, commit and push are not authorized by this run.
- **No editorial text is approved.** The production record holds six drafts; the owner's review of their wording is prepared in [M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md). Reviewed texts exist only as synthetic fixtures in an isolated database.
- It is built on the uncommitted M07-D/E working tree. M07-E was independently reviewed on 2026-11-14 without blocking findings; neither is deployed.
- The live stack was only read. It still runs the M07-B/C image `sha256:43f8ce6e…` (§5.4).
- M07-F does not complete M07, and this record does not prepare M07's acceptance (§6).

This is the worker's record. It decides and accepts nothing. The choices in §4 are implementation defaults within the delegated scope ("Routine engineering choices are delegated; any content approval remains owner's"), not owner decisions.

> **Later on 2026-11-14 (run 20261114-004, final M07 verification):**
> - F was independently reviewed without blocking findings.
> - The final verification found that FD3's rule, "a new wording is a new key and a higher revision", was documented but not enforced. Since the read query serves the highest reviewed revision, a later wording with a lower number would never be served. The command now refuses such a file.
> - The corrected candidate is `religiontexts-api:verify-m07g-20261114` (`sha256:6e9b97c6…`). The F image above is kept and superseded for deployment.
> - The home-page and request-failure labels of §6 were examined; they become a required change only once a wording is approved as is.
> - Record: [M07_ACCEPTANCE_REPORT §5](M07_ACCEPTANCE_REPORT.md#5-limitations-examined). The text below keeps its wording of run 003.

## 1. Scope

The owner-approved goal of run 20261114-003 (2026-11-14): "Implement M07-F editorial tradition descriptions foundation and prepare descriptions for owner review, strictly within M07." The owner "approved implementation, NOT wording". It requires that drafts cannot be served as approved, that reviewed content needs an explicit reviewer and approval reference, that synthetic approvals exist only in isolated fixtures, and that ordered citations and the language fallback keep the actual language and review state.

The basis in the repository: ROADMAP M07 ("Seed the traditions with owner-approved editorial descriptions, labeled *editorial*"; acceptance 4; LIB-19), D-051 (verifiable sources, review before approval), LIB-19 (sources for factual claims, review status, AI flag; editorial text labelled and never styled as a primary source; drafts never used as approved content), DOMAIN_MODEL `EditorialText` and invariant I-17, PERSISTENCE_DESIGN §7.2 (`editorial_text`, `editorial_citation`, "with tradition pages"), L10N-09 (fallback UI language → English → any, visibly marked).

Excluded by the goal: any approval of wording, work beyond M07 (M08+), new sources or corpus acquisition, import, rights changes, packages or new projects, live changes, deployment, staging, commit and push.

## 2. Model

**`EditorialText`** (aggregate root, `Domain/Library`):

| Value | Rule |
|---|---|
| `Key` | Required, no whitespace or control characters; unique |
| Tradition | Required; the only subject today (§4, FD1) |
| `Language` | A BCP 47 `LanguageTag`, written in its canonical case in the curated file |
| `Revision` | ≥ 1; one text per tradition, language and revision |
| `Body` | Verbatim: no trimming, no Unicode normalization. Not empty, no leading or trailing whitespace, no control characters except line feeds, which separate paragraphs. At most 4,000 Unicode scalar values |
| `Basis` | Required, verbatim: what the text rests on (a decision, sources) |
| `AiAssisted` | Required flag (LIB-19) |
| `Origin` | Always `Editorial` |
| `Citations` | The existing `Citation` value object, in order (stored `position` from 1). May be empty when the text makes no factual claim beyond what its basis names |
| `State` | `Draft` or `Reviewed` |
| Review | `Reviewer`, `ReviewedOn`, `ApprovalReference` and `ReviewRecordedAt`: all null for a draft, all set for a reviewed text. The approval reference must differ from the curation reference: authorization to *record* a text is not approval of its wording |
| `CurationReference` | Required: what authorized recording the text |
| `RecordedAt` | When it was recorded |

Rules (domain, command and database):
- **A draft is never served.** The read query filters `state = reviewed` in the database; the mapping throws if anything else reaches the read contract (I-17).
- **Reviewed only with evidence.** `MarkReviewed` (and `Create` with a review) requires a reviewer, a review date not later than the recording date and an approval reference other than the curation reference. The database's `ck_editorial_text_review` repeats the state–evidence rule.
- **Reviewed only as written.** A recorded draft becomes reviewed only when the curated file lists exactly the same text (wording, language, revision, basis, AI flag, citations in order, curation reference) as `Reviewed`. Only the state and the review columns are written.
- **Never rewritten.** A reviewed text is never changed or returned to draft; a recorded draft's wording is never changed either. A new wording is a new key with a higher revision.

**Tables** (migration `20261114191452_TraditionEditorialTexts`, additive only): `editorial_text` (checks on state, origin, revision, body, basis, curation reference and the review evidence; unique `key`; unique `(tradition_id, language, revision)`; `RESTRICT` to the tradition) and `editorial_text_citation` (position ≥ 1 and unique per text; locator not empty; quotation 1–300 characters or null; `CASCADE` from the text, `RESTRICT` to the reference). The SQL is kept in `data/verification/20261114-003/build/migration-f.sql`.

## 3. Command, curated record, API and UI

**`editorial record`** reads `Curation/Library/editorial-texts.json` strictly. It checks the whole file through the domain first, then takes the non-waiting lock `editorial`, requires every tradition and every cited reference, compares each text with the recorded one of the same key and writes in one save. Outcomes: `Recorded` (with `recorded` and `reviewed` keys) or `Unchanged`; `notInCuratedFile` reports recorded texts the file omits, which are kept. Any conflict refuses the whole file and writes nothing.

**Production record:** six texts, `{buddhism,christianity}-description-{en,uk,ru}-r1`, state `Draft`, AI-assisted, no citations, byte for byte the M05 UI introductions, basis D-059, curation reference this run. Their review is the owner's ([M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md)).

**`GET /api/traditions/{key}/description?lang=`** returns `traditionKey`, `traditionName` (as the tradition route chooses it), `available` and, when a reviewed text exists, `description`: key, revision, the text's actual `language`, `isFallback` (its language differs from the requested one, or from English when none is requested), `body`, `origin` (`Editorial`), `aiAssisted`, `basis`, `review` (state, reviewer, review date, approval reference) and `citations` in stored order with the cited reference's identifying values. Choice: the latest reviewed revision in the requested language; else in English; else the first language by ordinal tag order, latest revision. Unknown tradition: 404; invalid `lang` or key: 400. There is no list route and no route by text key.

**UI.** The tradition page requests the tradition and its description together and renders when both have answered. With a reviewed description, `EditorialReviewedText` shows its paragraphs in the editorial style (never the reader's primary-text style), each with its `lang`, then "Editorial text, reviewed on ‹date›", "Approval: ‹reference›", "Drafted with AI assistance." when it applies, a language badge when the text is not in the UI language, and its sources in order. Without one (no reviewed text, or a failed request) the page keeps the M05 draft introduction with "Editorial draft, not yet reviewed" and its basis note. Four new UI strings exist in en, uk and ru. The home page is unchanged.

## 4. Implementation defaults

Routine choices within the delegated scope. None approves any wording; each can be revisited by a later decision.

| # | Default | Why |
|---|---|---|
| FD1 | Editorial texts have a tradition as their only subject; no collection or work subject columns yet | ROADMAP M07 asks for tradition descriptions; D-093 builds tables when a feature needs them. Departs from PERSISTENCE_DESIGN's "subject columns" and DOMAIN_MODEL's "tradition, collection, work" |
| FD2 | States `Draft` and `Reviewed`; review evidence (reviewer, review date, approval reference) exactly for `Reviewed`, in the domain and by a database check; approval reference ≠ curation reference | D-051, LIB-19, I-17 and the goal's "explicit reviewer/approval reference" |
| FD3 | A draft becomes reviewed only with byte-identical content; nothing recorded is rewritten; a new wording is a new key and a higher revision | The review evidence belongs to one exact wording; the never-overwrite rule of the other curated records |
| FD4 | `Revision` ≥ 1, unique per tradition and language; the API serves the latest reviewed revision of a language | Keeps old wordings and their reviews traceable |
| FD5 | Verbatim bodies with line feeds as paragraph breaks, no other control characters, no outer whitespace, at most 4,000 Unicode scalar values (the database counts characters) | A description, not a corpus text; no normalization, as in M07-D/E |
| FD6 | `Basis` and `AiAssisted` required; `Origin` fixed to `Editorial` with a check | LIB-19 (its AI flag is recommended; required here so it is never silently missing) |
| FD7 | Citations reuse `Citation` with a stored `position` in `editorial_text_citation`; zero citations allowed, with the basis saying why | The M07-D/E citation pattern; table named after its owner like `dating_citation` (departs from the logical name `editorial_citation`) |
| FD8 | Language fallback requested → English → first by tag (ordinal), as `LocalizedValues.Choose`; the actual language and `isFallback` are always returned, and the UI badges it | L10N-09 |
| FD9 | Drafts filtered in the database query; one read route; no list or key route; a guard in the mapping | I-17; no route can serve a draft |
| FD10 | Command `editorial record`, file `Curation/Library/editorial-texts.json`, lock `editorial`; all or nothing; `notInCuratedFile` reported, never deleted | Same behaviour as the other curated records |
| FD11 | The production record holds the six M05 introductions as drafts, byte for byte, with basis D-059 and no citation; no new wording was written | No wording approval exists; the goal forbids fabricating sources and asks for drafts for owner review |
| FD12 | The tradition page waits for both requests and shows a reviewed description with its labels, else the existing draft introduction; the home page is unchanged | A draft never flashes as, or is styled as, reviewed; smallest UI change |
| FD13 | The review date is a date (`yyyy-MM-dd`) not later than the recording date; the time the review was recorded is stored separately | Evidence that cannot be post-dated by mistake |
| FD14 | Enum names in the file and the API (`Draft`, `Reviewed`, `Editorial`); snake_case text in the database | The conventions of M07-A to M07-E |
| FD15 | The owner's review is prepared as a document ([M07F_REVIEW_PACKET](M07F_REVIEW_PACKET.md)) with the exact steps to record an approval | The goal asks for a ready review packet; approval stays the owner's |

## 5. Verification (2026-11-14)

### 5.1 Environment

- **Image,** built with `docker build -f backend/Dockerfile` from the working tree: `religiontexts-api:verify-m07f-20261114` = `sha256:dff94839d9bd7ff041ce628c115445fab7ecae42d94566a964749dc9715f2da1`. It is the only tag added. The SHA-256 of all 283 build inputs is recorded; after the build, only `backend/README.md` and `frontend/README.md` changed among them (documentation; `final/build-inputs-changed-after-build.txt`).
- **Isolated Compose projects,** each with its own volume, a loopback port, an env file with a random password and a copy of the source store; their resolved configuration was checked before any write: `rtm07f-fresh` 18521, `rtm07f-upgrade` 18522, `rtm07f-fixtures` 18523. Docker's default address pools were exhausted by the retained networks of earlier runs (none was removed), so each project's override file also gives its default network its own subnet, `10.207.71–73.0/24`; no host route uses 10.x.
- **Live baseline:** read-only snapshots and a `pg_dump` in a read-only transaction (SHA-256 `48b328f9…`), with snapshots before and after it equal to the baseline. The upgrade path used the reviewed M07-D image (`sha256:9cac3b60…`) and the M07-E candidate (`sha256:8888ad9a…`).
- **Browser:** Chrome 157 headless through playwright-core 1.56.1; read-only page loads, no request interception, no clipboard.
- **Evidence:** `data/verification/20261114-003/` (gitignored): `f-*.sh`, `lib.sh`, `gen-f-fixtures.js`, `f-api-checks.js`, `f-browser.js`, `f-routes.json`, `sql/f-constraints.sql`, `checkpoints.md` and `task001-report.md`.

### 5.2 Results

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln -c Release`: 0 warnings, 0 errors, five projects; `dotnet ef migrations has-pending-model-changes`: none. No package changed |
| Migration SQL | `TraditionEditorialTexts` creates 2 tables and 4 indexes and inserts its history row; it alters and drops nothing |
| Production drafts | The six bodies are byte-identical to the `Tradition.{key}.Intro` resources in en, uk and ru, all NFC (`build/drafts-vs-resx.txt`) |
| Fresh database (`rtm07f-fresh`) | All 7 migrations apply to an empty database. `editorial record` before any tradition exists: refused ("… tradition(s) 'buddhism', 'christianity' that are not recorded. Nothing was changed."), the four snapshots identical. After `catalogue traditions`, `bibliography record` and `dating record` (empty file, `Unchanged`): `editorial record` `Recorded` the 6 drafts, then `Unchanged` with identical snapshots; rows 6 texts, 6 drafts, 6 AI-assisted, 0 citations. Description API **53/53**: `available: false` for both traditions in every language, 404 for an unknown tradition, no list or key route, 400 for `lang=EN`, `lang=de` and a 201-character key, and no draft body or key in 88 responses (22 routes × no `lang`, en, uk, ru). Dates API 21/21, bibliography API 30/30. API log: all `Information` |
| Cumulative upgrade (`rtm07f-upgrade`) | The restored copy equals the live baseline. M07-B/C image: smoke **66/66**. M07-D image: `migrate`, `bibliography record` `Recorded`. M07-E image: `migrate`, `dating record` `Unchanged`; smoke **66/66**, bibliography **30/30**, dates **46/46**; the description route answers 404 there. Candidate `migrate` applied only `TraditionEditorialTexts` while the M07-E API kept serving (ready 200; fingerprints identical). `editorial record` `Recorded` 6 drafts, then `Unchanged`; `bibliography record`, `dating record` and the five catalogue verbs `Unchanged`; all snapshots identical. The M07-E API on the M07-F database: smoke **66/66**, bibliography **30/30**, dates **46/46** |
| Candidate API on the upgraded copy | Smoke without `-Import` **66/66**; bibliography **30/30**; dates **46/46**; description **53/53** (no reviewed text, so `available: false`; no draft in 88 responses); 45 existing endpoint responses (en, uk, ru, including bibliography and dates) **byte-identical** to the M07-E API's on the same data; browser journeys **241/241**; the tradition pages **31/31** after a harness correction (§5.3): in en, uk and ru, each page shows the draft introduction with "Editorial draft, not yet reviewed" and its basis, and no "reviewed" label. API log: 2,266 lines, all `Information` |
| Fixture base (`rtm07f-fixtures`) | A dump of the upgraded copy restored with all four snapshots identical; the mounted fixture file verified by SHA-256 inside the container. Two synthetic references (`fixture-f-ref-a` V, `fixture-f-ref-b` RS) recorded with a fixture bibliography file, in this isolated database only. The production file: `Unchanged`. **The six production drafts were never marked reviewed, not even here** |
| Refusals (36 files) | Each ends with its expected error and leaves the four snapshots identical: an unknown property; a missing basis; a null body; a missing tradition; a missing reference in the middle of the file; an empty body; a leading space; CRLF and a tab in the body; a 4,001-character body (non-BMP characters, UTF-16 length over 4,001); an empty language, `EN` and `en_US`; `Reviewed` without review; `Draft` with a review; the approval reference equal to the curation reference; an empty approval reference; a future (`2027-01-01`), malformed (`14.11.2026`) and default (`0001-01-01`) review date; an empty reviewer; a duplicate key; two texts with the same tradition, language and revision; a revision that collides with a recorded production draft; revision 0; the states `reviewed`, `2` and `Approved`; a key with a space; a null citation; an empty locator; a 301-character quotation; a control character in the basis; the AI flag as a string; `texts: null`; malformed JSON |
| Synthetic texts (`s01`, 8 texts) | `Recorded` 8 (4 citations), then `Unchanged` with identical snapshots. Christianity: reviewed en revisions 2 (two paragraphs, two citations in the order B, A, a Unicode quotation) and 3, a newer en **draft** revision 4, a uk **draft**. Buddhism: reviewed `de` (NFD with a non-BMP character, no citation) and `fr`, a `cy` **draft** (first by tag) and a 4,000-character `la` **draft**. Description API **61/61** with the expected responses computed from the files by the script: en, uk and ru Christianity get en revision 3 (`isFallback` true for uk and ru), never the draft revision 4; Buddhism gets `de` in every language (`isFallback` true), never the `cy` draft; citations in stored order and byte for byte; no draft body or key in 88 responses |
| Draft → reviewed (`s02`) | The same file with the uk text as `Reviewed` and a synthetic review: `Recorded`, `reviewed: ["fixture-f-christianity-uk-r2"]`; only that row's state and four review columns changed (row dump before and after). A repeat: `Unchanged`, identical snapshots. API **61/61** (uk now gets its own text, `isFallback` false); after restarting the API **61/61** again, rows unchanged |
| Browser on the fixtures | **61/61** in en, uk and ru: the reviewed paragraphs with their `lang`, "Editorial text, reviewed on …", the approval caption, the AI note exactly when flagged, a language badge exactly when the text is not in the UI language (en text on the ru page, `de` on every page), the sources in order, no draft label and no draft introduction, no raw resource key, no console or HTTP problem |
| Conflicts (12 files) | Each refused whole, snapshots identical: a reviewed text listed as a draft; a changed reviewed wording; other review evidence; citation order swapped; the NFD body given in NFC; a new text together with a changed basis (the new one is not written either); a changed draft wording; a changed curation reference; a flipped AI flag; a draft listed as reviewed with the curation reference as approval; a draft listed as reviewed with a future review date; a changed language |
| Subset and production after `s02` | `Unchanged`; `notInCuratedFile` lists the texts the file omits (13 for the subset, 8 fixtures for the production file); nothing deleted; snapshots identical |
| Concurrency | The same file twice at once: one `Recorded`, the other "Another editorial curation is running. Nothing was changed."; three different files at once: one `Recorded`, two refused by the lock. Serial reruns: `Recorded`, `Recorded`, `Unchanged`. Every stored citation list has positions 1, 2 |
| Database rules (`sql/f-constraints.sql`, one rolled-back transaction) | 36 statements. 30 refused as expected: the invalid states `Draft` and `approved` (reported by the review check, whose `ELSE false` also rejects any state other than `draft` and `reviewed`), origin, revision, body (empty, 4,001 characters), basis, curation reference; the review check for a draft with a reviewer or an approval reference and for a reviewed text without or with an empty reviewer, review date, recording time or approval reference, or with the approval equal to the curation reference; the unique key and the unique tradition–language–revision; a missing tradition (foreign key); a null language (NOT NULL); citation position 0 and a duplicate position; an empty locator; empty and 301-character quotations; a missing reference or text; deleting a tradition that has a text or a reference cited only by a text (`RESTRICT`, SQLSTATE 23001). 6 controls accepted: a valid draft, a valid reviewed text, a 4,000-character non-BMP body, a valid citation, deleting a tradition without texts, and deleting a text, which removed its 2 citations (`CASCADE`). Snapshots identical afterwards |
| Final API (`rtm07f-fixtures`) | Description API over everything recorded (production drafts, `s02`, the concurrency drafts): **61/61**; bibliography with the seven references: **38/38**. API log: 999 lines, all `Information` |

### 5.3 Script corrections (failed runs kept)

- **First `rtm07f-fresh` attempt** (`f-fresh-attempt1-no-network/`): Compose could not create the project network ("all predefined address pools have been fully subnetted"), so no container, volume or network was created and every later step failed. The snapshot comparison of that attempt counted two empty files as identical; `same4` now reports an empty snapshot instead. After giving the projects their own subnets (§5.1), the same script passed.
- **Tradition-page checks on the upgraded copy, first run 19/31** (`f-upgrade/30-f-browser.txt`): the script read the first `<header>` of the page, which is the app bar, so it found no introduction. The application was not changed. With the selector limited to the page header, the stopped stack was started again, its four snapshots were identical to the run's final ones before and after, and the checks passed **31/31** (`f-upgrade/rerun-browser.txt`).

### 5.4 Database deltas and live comparison

**Upgraded copy against the live baseline** (after M07-D, M07-E and M07-F, all verbs, the API and the browser):
- The fingerprints of every original table are identical (879 segments; the 879 locators unchanged in the catalogue rows).
- The identifiers gain exactly three migration rows: `BibliographicReferences`, `WorkDatingHypotheses` and `TraditionEditorialTexts`.
- The schema objects lose nothing. M07-F's migration alone adds 65 lines, all of the two editorial tables: 22 columns, 32 constraints, 6 indexes and 5 continuation lines of the review check.
- The catalogue gains the bibliography, dating and editorial tables: the five curated references, no dating rows, the six editorial drafts and no editorial citation.

**Live stack** (read-only; `final/`, 2026-11-14T19:44:45Z, against `baseline/`, 18:17:33Z):
- The API container `f5c75aee…` (image `sha256:43f8ce6e…`, M07-B/C) and the PostgreSQL container `fc71d374…`: identical identity, start time (17:19:52Z), 0 restarts, healthy; `/health/ready` 200. The volume `religiontexts_pgdata` is unchanged (created 2026-10-26).
- The fingerprints, identifiers, schema objects and catalogue are byte-identical to the baseline, which equals M07-E's final live snapshots. The live database has no M07-D, M07-E or M07-F table.
- The source store is identical (one file).
- Tags: only `verify-m07f-20261114` was added.
- Containers, volumes and networks: the six `rtm07f-*` containers are stopped, and their three volumes and three networks are kept. No other container or volume was added, changed or removed, and every other container kept its state.
- The working tree: the 44 M07-D/E entries are preserved. M07-F extended 18 of their files (10 code and configuration files that register the new command, endpoint, table and curated file, among them the model snapshot; 8 documents); of the 404 lines the M07-D/E diff added, 20 were edited in place (extended, or, for STATUS's current-work heading, turned into an earlier-work heading) and none was dropped (`final/de-lines-check.txt`). M07-F added 18 entries. `git diff --check` is clean.

## 6. Limits and what remains

- Not reviewed, deployed or committed. M07-D, M07-E and M07-F are uncommitted and undeployed.
- **No wording is approved.** The six production texts are drafts. A reviewed text was exercised only with synthetic fixtures in an isolated database. The owner's decisions are listed in [M07F_REVIEW_PACKET §1](M07F_REVIEW_PACKET.md#1-what-is-asked-of-the-owner).
- The drafts restate the collection scope (D-059), not the traditions; general descriptions need the owner's choice of sources (pending since 2026-10-26, M05_PROGRESS §3). This run acquired no source and cites none.
- The uk and ru drafts have had no native-speaker review (L10N-15).
- Only traditions are subjects; collection and work descriptions wait for a feature that needs them.
- The home page still shows the UI introductions with the draft label, also after a text is approved, until it is changed to read the API; it never shows a draft as reviewed.
- Quotations of citations are stored and served, but the UI shows only the reference and the locator. In the fixture screenshots the numbers of the sources list sit slightly left of the text column (the list's default marker position); this is cosmetic and was left as is.
- The migration's `Down` method was not executed.
- The `Microsoft.AspNetCore.Components.WebAssembly.Server` 10.0.13 advisory (NU1903) is unchanged and stays a separate item.

**M07 scope, as the repository states it** (facts for the coordinator's final M07 verification and the owner's acceptance; this run decides none of them):
- The approved phasing, DOMAIN_MODEL §5.8 (D-093), lists for M07: `Tradition`, `Collection`, `Work`, `ReferenceScheme`, `Publication`, `TextVersion`, `TextVersionRevision` with plain segments and locators, `Dataset` with rights evaluations, authorizations and verdicts, `BibliographicReference` and `DatingHypothesis` **for works**. With M07-D/E in the working tree, each of these has its tables. `EditorialText` is listed under "With the data that needs them".
- *Correction:* the M07-E records listed "dating subjects other than works (collections, witnesses, publications)" as remaining M07 work (ROADMAP progress of 2026-11-14, STATUS, M07_PROGRESS §5 and §9, M07E_DESIGN_VERIFICATION §6). §5.8 gives M07 only `DatingHypothesis` for works; witnesses are M08, and PERSISTENCE_DESIGN gives `dating_hypothesis` "M07–M08". Those records now say so.
- "Classification schemes" appear in M07 documents only through the M07-A goal's exclusion list (M07_PROGRESS §1) and the progress notes that repeated it; neither ROADMAP M07's scope nor §5.8 names them, and classification is M12.
- PERSISTENCE_DESIGN §7 marks further logical tables "M07" that do not exist: `source_repository`, `source_access_rule`, `maintainer_request`, `licence_condition`, `source_exclusion`, `community`, `work_language_claim`, `publication_contributor`, `publication_date_claim`, `publication_relation` and `publication_identifier`; and "when needed" or "M07–M08" ones (`attribution`, `person`, `versification_mapping`, `mapping_entry`). Its header says tables are created "only when a feature needs them" (D-093). Whether M07's acceptance needs any of them is for the owner.
- Acceptance 3 ("The M03 sample records of the first vertical slice can be stored") was not checked by this run; the M03 samples are the scenarios and worked samples of DOMAIN_MODEL §9–§10.
- Acceptance 4 ("The seed data carries provenance or *editorial* markers") depends on the owner's decision on the drafts' wording.
