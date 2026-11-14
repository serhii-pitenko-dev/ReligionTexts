# M07-B and M07-C — design and verification record

**Created:** 2026-11-13 (Bridge run 20261112-001, task 001; continued in run 20261113-001, task 001, after run 20261112-001 was closed as superseded, see §5.4) · Related: [M07_PROGRESS](M07_PROGRESS.md#6-blocks-m07-b-and-m07-c-implemented-and-verified-in-isolation-2026-11-13) · [Status](STATUS.md) · [Roadmap M07](ROADMAP.md#m07--database-foundation--p1) · [backend/README](../backend/README.md#catalogue-collections-m07-b) · [frontend/README](../frontend/README.md#structure)

**State on 2026-11-13: implemented and verified in isolation, ready for independent review.**
- Not reviewed, not accepted, not deployed, not committed.
- The live stack was only read: it still runs the M07-A image with the migrations `InitialSlice` and `CatalogueTraditions` (§5.4).
- These blocks do not complete M07.

**Later on 2026-11-13: reviewed, accepted and deployed locally; not committed.**
- The independent review of run 20261113-001 (REVIEW-001) recommended accepting the implementation, and the owner accepted M07-B and M07-C.
- Run 20261113-002 deployed them to the local stack from [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md) (§7).
- Commit and push are reserved for the coordinator after an independent review of the rollout. M07 is not complete, and M07-D onward are not started.
- The rest of this record keeps the wording of its date, apart from the dated correction in §5.4.

This is the worker's record. It decides and accepts nothing. The choices in §4 are implementation defaults within the delegated scope, not owner decisions.

## 1. Scope

The owner-approved goal of run 20261112-001 (2026-11-12) covers two blocks:
- **M07-B, collections:** identity, localized names, ordered members (existing works or child collections), member labels and the editorial decision basis. One hierarchy, read APIs with the rights filter, a minimal UI in en, uk and ru, and the curated New Testament collection with `john` as an explicitly partial selection.
- **M07-C, reference schemes and segment locators:** schemes with localized level names and a locus syntax, a work's canonical scheme, and segment locators. Each locator keeps the source's verbatim locator next to a normalized locus and a sort key. The rule is a deterministic, versioned mapping for John in `nt-verse`, with a read API.

Excluded: M07-D onward, generic classification or canon systems, search, corpus expansion, the M10 reference parser, versification mappings, and any live change. A second scheme (numbered sayings) exists only as an isolated synthetic fixture.

## 2. M07-B: collections

**Model** (migration `20261112212207_CatalogueCollections`):
- `collection`: `id` (UUIDv7), `key` (unique), `contents` (`partial_selection` or `complete`), `decision_reference`, `recorded_at`.
- `collection_name`: at most one name per language, with its origin.
- `collection_member`: `collection_id`, `position` (from 1, unique in the collection), exactly one of `work_id` or `child_collection_id`, an optional `label`, `origin` (`editorial`), `decision_reference`, `recorded_at`.

**One hierarchy.** Membership rows are the only representation; there is no `parent_id` column. A collection's parent is the collection that lists it as a member. The database enforces a tree:
- a unique index on `child_collection_id` (at most one parent);
- a check against self-membership;
- the trigger `trg_collection_member_no_cycle` (function `collection_member_no_cycle`), which refuses a cycle through recorded rows or within one statement;
- `(collection_id, position)` and `(collection_id, work_id)` unique;
- deletes are restricted.

The same work can be a member of several collections through its one work ID. No collection is a work's canonical parent.

**Command** `catalogue collections` reads `Curation/Library/collections.json` strictly:
- It validates the whole file against the whole resulting hierarchy (recorded plus file) before writing.
- It runs under the catalogue lock, in one transaction.
- A missing work is named and never created.
- A recorded collection or member is never changed, moved or deleted. Any difference refuses the whole run. A new member at a new position is added. Recorded entries missing from the file are listed in `notInCuratedFile` and kept.

**API** (`?lang=en|uk|ru`):
- `GET /api/collections`: every collection, with its parent, position, `contents` and the number of distinct readable works in its subtree.
- `GET /api/collections/{key}`: ancestors, direct members in order and `nestedWorks`. A work in nested collections is listed once, with `via` naming the collections that hold it.
- Work members appear only with a readable version and only their readable versions. Collections are metadata and are always listed.
- `GET /api/works/{key}` gains `collections`, the direct memberships.

**UI:** `/collections` and `/collections/{key}`, plus a *Collections* navigation entry. Loading, empty, not-found, and error with retry are all covered, along with the ancestor breadcrumb, the partial-selection and editorial notes, and a nested-works section. The reader's breadcrumb keeps the tradition and never shows a collection.

**Curated record:** `new-testament` (en *New Testament*, uk *Новий Заповіт*, ru *Новый Завет*), `PartialSelection`, one member `john` at position 1, without a label. The decision reference cites the run's owner-approved goal.

## 3. M07-C: reference schemes and segment locators

**Model** (migration `20261113094610_CatalogueReferenceSchemes`):
- `reference_scheme`: `key` (unique), `syntax` (`book_chapter_verse` or `number`), `decision_reference`, `recorded_at`. The syntax fixes the level count: 3 for book–chapter–verse, 1 for number.
- `reference_scheme_level`: `depth` and `key`, unique per scheme. `reference_scheme_level_name`: at most one name per language.
- `work_canonical_scheme`: the work is the primary key (one scheme per work), plus `scheme_id`, `locus_prefix`, `origin` (`editorial`) and `decision_reference`. The prefix is required, without `.`, for book–chapter–verse, and absent for number.
- `segment_locator_set`: one per `(revision_id, scheme_id)`, with `method` (`usfx_bcv`), `method_version`, `locator_count`, `digest` and `decision_reference`.
- `segment_locator`: `set_id`, `revision_id`, `segment_id`, `source_label`, `locator_verbatim`, `locus_path` and `sort_key`. Within a set, the segment, the locus and the sort key are each unique.
  - Two composite foreign keys tie the locator to its set's revision: `(set_id, revision_id)` → `segment_locator_set (id, revision_id)` and `(segment_id, revision_id)` → `segment (id, revision_id)`. A locator therefore never points at a segment of another revision.
- **The only change to an existing table:** the unique constraint `ak_segment_id_revision_id` on `segment (id, revision_id)` (with its index), the target of the second foreign key. The primary key `id` already implies it. No row changes.

**Mapping `UsfxBcv`, rule version 1** (`SegmentLocatorMapping.UsfxBcv`). Each segment's stored source locator must:
- match `^([A-Z0-9]{3})\.([1-9][0-9]*)\.([1-9][0-9]*)$`;
- name the mapping's `sourceBookCode` (`JHN`);
- agree with its division label (chapter) and segment label (verse).

The segment key must equal `{prefix}.{chapter}.{verse}`, and the loci must be unique. The locus is `John.{chapter}.{verse}`, and the sort key is `chapter × 1,000,000 + verse × 1,000`, leaving gaps for insertions. Any problem refuses the whole set, and the first 10 problems are named. An unknown method or rule version is refused.

The digest is the SHA-256 of the UTF-8 listing `segmentKey⇥sourceLabel⇥locatorVerbatim⇥locusPath⇥sortKey⏎`, in sort-key order. It holds no database ID, so equal derivations give equal digests in every database.

**Commands** (`Curation/Library/reference-schemes.json`, read strictly), each under the catalogue lock, in one transaction:
- `catalogue schemes` records the schemes and canonical-scheme assignments. Every work must exist; no `work` row is touched. A recorded scheme or assignment is never changed; any difference refuses everything.
- `catalogue locators` derives the locators of each mapped text version's current published revision. It needs `catalogue schemes` first, and the scheme must be the work's canonical scheme. A recorded set is compared by method, version, count, digest and decision, and is never recalculated in place. Any difference refuses everything.

**API:**
- `GET /api/reference-schemes` and `GET /api/reference-schemes/{key}` (`?lang`): level names use the same fallback as M07-A. Schemes are metadata and are not filtered by rights.
- `GET /api/text-versions/{key}/locators?scheme=&division=`: the current revision's locators, in the work's canonical scheme unless `scheme` is given. It returns the scheme, method, version, count and digest, and per segment its key, division, sequence, source label, source locator, locus and sort key; never text. It goes through the reader's readable selection, so an unreadable version answers 404. A blank or overlong `scheme` or a division below 1 answers 400. An unknown scheme, version, division or set answers 404.
- `GET /api/works/{key}` gains `canonicalScheme` (key, syntax, prefix, assignment).

There is no C user interface in this block. Reader URLs, segment keys and the reader's labels are unchanged.

**Curated record:** `nt-verse`, book–chapter–verse, with levels `book`, `chapter` and `verse` (en Book, Chapter, Verse; uk Книга, Розділ, Вірш; ru Книга, Глава, Стих); `john` → `nt-verse` with the prefix `John`; and the mapping `synodal-john` → `nt-verse`, `UsfxBcv` v1, book `JHN`. The decision references cite the run's goal.

## 4. Implementation defaults

Routine choices made within the delegated scope ("Implementation choices within this scope do not need repeated owner approval"). Each can be revisited by a later decision.

| # | Default | Why |
|---|---|---|
| B1 | Membership rows are the only hierarchy representation; PERSISTENCE_DESIGN's `collection.parent_id` is not used | The task asked for one representation; one source of truth for order, label and decision basis |
| B2 | A collection has at most one parent (a tree), enforced by a unique index and the cycle trigger; a work may be in many collections | Deterministic breadcrumbs and counts without a canonical parent for works |
| B3 | `contents` (`PartialSelection` or `Complete`) belongs to the collection | The New Testament record had to state partiality explicitly |
| B4 | Appending a member at a new position is allowed; changing, reordering or removing a recorded member is a conflict | No silent overwrite or deletion; corrections need a later design |
| B5 | Unreadable work members are left out (positions may show gaps); counts are distinct readable works in the subtree; collections are always listed | The rights filter of M07-A applied to members, not to catalogue metadata |
| B6 | Nested works are listed once, in tree order, with `via`; a direct member is never repeated there | Direct and nested membership explicit, without duplicates |
| B7 | uk *Збірки* / ru *Собрания* for *Collections* | Provisional terms (TERMINOLOGY §3), not reviewed |
| C1 | The canonical scheme is the table `work_canonical_scheme`, not the column `work.canonical_scheme_id` | No existing row changes; the assignment carries origin and decision basis like the other catalogue rows |
| C2 | Locators are grouped in a set per revision and scheme with method, rule version, count and digest; PERSISTENCE_DESIGN's `segment_locator(segment_id, scheme_id, …)` gained `set_id` and `revision_id` | The method is versioned and a repeat is compared, never recalculated |
| C3 | Composite foreign keys tie a locator's segment to its set's revision (adds `ak_segment_id_revision_id`) | Database-level guarantee instead of application checks only |
| C4 | The locus is `{prefix}.{chapter}.{verse}`, equal to the existing segment key for John; the sort key is `c × 1,000,000 + v × 1,000` | Stable addresses that do not depend on database IDs; gaps as PERSISTENCE_DESIGN's locus sort keys foresee |
| C5 | Locators are derived by a command per curated mapping; an import does not create them. A new revision needs `catalogue locators` again; the earlier set stays with its revision | Separation of migration, import and curated or derived recording |
| C6 | No user interface for schemes or locators in this block | Not required; the API exposes them |
| X1 | Language, fallback and error conventions are M07-A's (`lang` en, uk, ru, otherwise 400; Problem Details) | Consistency |
| X2 | The existing catalogue lock does not wait: a concurrent catalogue command ends with "Another catalogue curation is running. Nothing was changed." | M07-A behaviour, kept; the command can simply be rerun |

## 5. Verification (2026-11-12 to 2026-11-13)

### 5.1 Environment

- **Images,** built with `docker build -f backend/Dockerfile` from the working tree:
  - `religiontexts-api:verify-m07b-20261112` = `sha256:51da92d6b1a48f26b86e51afb2d481eee52bbcced662df352188e56e55124b9c`;
  - `religiontexts-api:verify-m07c-20261113` = `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4`.

  These are the only tags added. No other tag was changed.
- **Isolated Compose projects,** each with its own volume, a loopback port, an env file with a random password, and a copy of the source package:
  - `rtm07b-fresh` 18481, `rtm07b-upgrade` 18482, `rtm07b-fixtures` 18483;
  - `rtm07c-fresh` 18484, `rtm07c-upgrade` 18485, `rtm07c-fixtures` 18486, `rtm07c-browser` 18487.

  The resolved configuration of each was checked (secrets redacted) before any write.
- **Live baseline:** a read-only baseline and a `pg_dump` of the live database, taken in read-only transactions.
- **Evidence:** `data/verification/20261112-001/` (gitignored), with scripts `b-*.sh`, `c-*.sh`, `gen-*-fixtures.js`, `*-api-checks.js` and `*-browser.js`.

### 5.2 Results

| Check | Result |
|---|---|
| Build | `dotnet build ReligionTexts.sln`: 0 warnings, 0 errors. Five projects, no package changed. `dotnet ef migrations has-pending-model-changes`: none. No test project |
| Migrations | `CatalogueCollections`, then `CatalogueReferenceSchemes`, each from `dotnet ef` 10.0.13. Schema diff, removed lines: 0. On an existing table only `ak_segment_id_revision_id` was added |
| Empty database (`rtm07b-fresh`, `rtm07c-fresh`) | Readiness 503 before `migrate`; all migrations applied (3, then 4). On the empty database `catalogue collections`, `catalogue schemes` and `catalogue locators` were refused, naming the missing work or version, with 0 rows. `catalogue locators` before `catalogue schemes` was also refused. After registration and import (879 verses, digest `5d684d72…`): collections, schemes and 879 locators were recorded. Every command repeated was `Unchanged`, with all four snapshots identical. The locator run left the original tables' fingerprints identical |
| M07-A copy → B → C (`rtm07b-upgrade`, then the C image on the same volume) | The restored live dump equalled the live baseline. B: `migrate` applied only `CatalogueCollections`, then collections were recorded, smoke passed. **Intermediate state** → C: `migrate` applied only `CatalogueReferenceSchemes`; schemes and locators were recorded, the repeat was `Unchanged`, and the original tables were identical from start to end. The B state differed from B's last snapshot only by the one import run of B's smoke |
| M07-A copy → B + C in one `migrate` (`rtm07c-upgrade`) | Equal to the live baseline after restore; 2 migrations applied; fingerprints identical after migrate, the commands and their repeat |
| Locator digest | `0057dce809be5e0600ac8693f2fd4fc2a90065b0824b940dd46cf9dc75794e76` in all three C databases (fresh, intermediate, dump) |
| B fixtures (`rtm07b-fixtures`) | A valid nested multi-membership tree was `Recorded`, then `Unchanged`. All 24 refusal fixtures were refused with a message and an identical database: self-membership, a cycle in the file and through stored rows, a second parent, both or no target, a missing work together with valid entries, a missing collection, conflicting label, name or contents, reordering, duplicates, unknown or numeric contents, malformed JSON, an unknown property, a null decision, a blank label, an invalid key, a duplicate language. A file without the synthetic collections reported them in `notInCuratedFile` and deleted nothing. An appended member was recorded alone |
| C fixtures (`rtm07c-fixtures`) | All 14 scheme refusals and 7 locator refusals were refused with an identical database: a new scheme plus a missing work, a second canonical scheme for `john`, a wrong level count, an unknown syntax, a missing work or scheme, a changed level name, a missing or dotted prefix, a prefix for a number scheme, duplicates, an unknown property; rule version 2, an unknown method, the wrong book (879 problems), a missing text version, `UsfxBcv` on the number scheme, a duplicate mapping, a valid mapping plus a missing version. The synthetic `numbered-sayings` scheme was `Recorded`, then `Unchanged`, and reported in `notInCuratedFile` by the curated file. After recording, a changed decision and rule version 2 were refused |
| Concurrency | Two simultaneous runs (B: collections; C: locators): one recorded, the other ended with the lock message; exactly one set of rows |
| Database constraints | Probed directly in rolled-back transactions. B: one target, self-membership, position, second parent, cycles (stored and within one statement), duplicate position or work, unknown origin, restricted deletes. C: both composite foreign keys, unique segment, locus and sort key per set, sort key ≥ 1, method and digest checks, one set per revision and scheme, one canonical scheme per work, unique level depth, syntax check, the restricted scheme delete; deleting a segment is stopped by the existing immutability trigger |
| API | B: 23/23 on the synthetic tree; 22/22 after an isolated `rights revoke ebible-russyn PrivateReading` (work members leave, collections stay). C: 14/14, and 14/14 revoked: schemes stay, `GET /api/works/john`, the locators and the reader answer 404, the locator rows stay. Fallback: the synthetic scheme's English level name in uk and ru |
| Smoke (`scripts/smoke.ps1 -Import`) | B image: 55/55 on fresh and upgrade. C image: **70/70** on fresh, intermediate and dump→B+C, including the C checks: level names in en, uk and ru; `canonicalScheme`; 879 locators whose source locator, locus and order equal an independent parse of the USFX source (round trip); explicit scheme; division 3; six error cases; locators unchanged after the repeat import. Each repeat import added exactly one `Unchanged` import run (fresh 1→2, upgrade 7→8, intermediate 8→9) and kept all 879 verses identical |
| Browser (Chrome 157 headless, playwright-core 1.56.1, outside the repository; no clipboard) | B image: 153/153 and 8/8 revoked. C image (same harness, pointed at `rtm07c-fresh` and `rtm07c-browser`): **153/153** and **8/8** revoked. Covered: en, uk, ru at 1440×900 light and 360×780 dark; navigation; collections list and page; breadcrumb; partial and editorial notes; collection → reader, whose breadcrumb keeps the tradition (it reads `GET /api/works/{key}` with the new fields); deep links and refresh; unknown key; empty, loading, failure and retry states with intercepted answers; the synthetic nested tree; no console, page or network problem |
| Live (§5.4) | Unchanged |

### 5.3 Harness corrections (failed runs kept)

None of these was an application defect.
- **B browser run 1:** the chip is inside `.mud-chip-container`, and an un-memoised route matcher stopped `unroute`. Fixed in run 2 (`b-browser/harness-run1-to-run2.diff`).
- **B constraints:** in the first probe set, two probes hit the one-parent index and the child foreign key first. They were rerun with free rows (`06b-constraints-corrected.txt`).
- **C constraints:** the first probe of the set's foreign key hit the unique `(set_id, segment_id)` index first. It was rerun with that locator removed inside the rolled-back transaction (`05b-constraints-corrected.txt`).
- **C API harness:** Node 24 on Windows asserted at `process.exit` after 14/14 had passed (exit 127). It now sets `process.exitCode` and was rerun: 14/14, exit 0.

### 5.4 Database deltas and live comparison

- **Isolated, after B and C:** 9 new tables, with these rows from the curated files:
  - `collection` 1, `collection_name` 3, `collection_member` 1;
  - `reference_scheme` 1, `reference_scheme_level` 3, `reference_scheme_level_name` 9, `work_canonical_scheme` 1;
  - `segment_locator_set` 1, `segment_locator` 879.

  The original tables are unchanged, except one `import_run` row for each smoke repeat import.
- **Live:** nothing changed. The final read-only snapshot equals the baseline of 2026-11-12T21:16Z:
  - all four snapshot sets (fingerprints, identifiers, schema objects, catalogue);
  - container IDs, images and 0 restarts;
  - the volume, readiness 200, `git` HEAD `d5625650` and the source package's SHA-256;
  - the live tags (`local` = `m07a-20261110` = `sha256:dcfb0963…`).

  The only start-time difference is a Docker engine restart at 2026-11-13T09:13:58Z, during the owner's pause, when the task ran no command. It restarted every container, live and isolated, at the same instant, with unchanged IDs, images and volume. The host did not reboot.
- **Re-check in the continuation run 20261113-001 (2026-11-13, read-only):** the live stack is still equal to the baseline, in the same items as above, and equal to the final comparison of run 20261112-001. The working tree is unchanged apart from this documentation, and only documentation files are newer than `verify-m07c-20261113`. *Corrected 2026-11-13 (run 20261113-002), after the independent review:* this item first concluded from those file times that the verified image contains the current code. File times support that, but do not prove it. Compiled code cannot be compared with the working tree by hash. The deployment therefore pinned the reviewed image ID and recorded the build-input evidence that is available (§7). Evidence: `data/verification/20261113-001/religiontexts/live-now/`.
- **Task resources:** stopped, not removed:
  - the seven projects and their volumes;
  - both verification tags;
  - the base dumps inside the evidence folder.

  Removing them is the owner's call.

## 6. Limits

- On the record's date: not independently reviewed, not deployed, not committed. *Later on 2026-11-13:* reviewed, accepted and deployed locally (§7); still not committed. M07 is not complete: classification schemes, bibliography, datings, approved descriptions and the remaining DOMAIN_MODEL §5.8 tables remain.
- Locators exist for `synodal-john` only. A changed revision after a future re-import needs `catalogue locators` again. Nothing derives them automatically.
- The composite foreign key against a segment of *another* revision is shown by its definition and by a nonexistent pair: every test database has one revision.
- The `Down` methods of both migrations were not executed.
- Refusals raised by a domain invariant (for example a wrong level count) say what is wrong, but not "Nothing was changed.", although nothing is written.
- The uk and ru names and terms have had no native-speaker review (L10N-15, OQ-39).
- Browser evidence is Chrome on Windows only.
- The `Microsoft.AspNetCore.Components.WebAssembly.Server` advisory is unchanged and stays a separate item.

## 7. Local deployment (2026-11-13, run 20261113-002)

The full record is [M07_PROGRESS §7](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002); the procedure is [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md). In short:

- **Image.** The reviewed image `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4` was promoted by ID, not rebuilt. Its tags are `local`, `m07bc-20261113` and `verify-m07c-20261113`.
  - Rollback tag: `rollback-m07a-20261113` → M07-A `sha256:dcfb0963…`.
  - Build-input evidence: no non-Markdown build input is newer than the image, and the 18 files that the image carries verbatim have equal SHA-256 in the image and the working tree. This is evidence, not proof.
- **Gates before any live change:**
  - a read-only backup, SHA-256 `484d8976…`, restored in isolation and equal to the live baseline;
  - an isolated rehearsal of the live order on that copy:
    - M07-A kept serving while the candidate migrated and recorded;
    - the candidate API's smoke passed 66/66;
    - after an API-only rollback, M07-A's published smoke passed 42/42.
- **Live.**
  - `migrate` applied exactly `CatalogueCollections` and `CatalogueReferenceSchemes`.
  - `catalogue collections`, `schemes` and `locators` recorded the curated rows; their counts are in §5.4, and the digest is `0057dce8…`. The ID-free content equals the reviewed isolated copy.
  - Only `api` was recreated. Readiness was unavailable for at most about 2.1 s.
  - PostgreSQL, its volume and the source store were untouched.
  - The original tables, the identifiers and the M07-A rows are unchanged.
- **Checks on live:**
  - smoke without `-Import` 66/66;
  - browser 241/241 in en, uk and ru, at desktop and narrow sizes;
  - no API log record at Warning, Error or Critical level.
- **Not done:** commit and push, which are reserved for the coordinator after its rollout review; any cleanup.
