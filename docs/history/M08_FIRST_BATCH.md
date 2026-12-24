# M08 first corpus batch

**Written:** 2026-11-16 by the worker (Claude Code), Bridge run 20261116-001, task 001; updated in task 002 (rework after REVIEW-001: `engwebp`, `ukr1871`, Mark, Matthew); updated 2026-11-17 in Bridge run 20261116-002 (five entries authorized by D-106 and imported in isolation, §3.4; task 002: two Dhammapada entries authorized by D-107, §3.5); updated 2026-11-20 in Bridge run 20261120-003 (stale wording marked, the CNTR witnesses noted, a release scope proposed, §3.6) · Related: [M08_DESIGN_VERIFICATION](M08_DESIGN_VERIFICATION.md) · [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md) · [INITIAL_CORPUS](research/INITIAL_CORPUS.md) · [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md) · [D-097](DECISIONS.md#d-097), [D-102](DECISIONS.md#d-102), [D-103](DECISIONS.md#d-103), [D-106](DECISIONS.md#d-106)

**Status (2026-11-21, run 20261120-004):** the release `m08-release-candidate` (§1) names the 12 versions of the agreed scope (D-112 goal). All 12 are imported, published and verified on the final candidate in isolation. They are not accepted and not on live, except `synodal-john` (on live since M04). The other 12 entries keep their reasons (Pending, Deferred, Blocked, Excluded). **Source drift** (§3.7): eBible republished `engwebp` on 19 Nov 2026, with markup-only changes in John.

*Status on 2026-11-20:* the eight batch entries below are authorized and imported in isolation, as on 2026-11-17.
- **The CNTR witnesses.** Four CNTR witness files (P66, 01, 03, 05) are authorized for local storage and private reading by [D-108](DECISIONS.md#d-108) and [D-109](DECISIONS.md#d-109), over all of John. They are imported in isolation through their own profiles `cntr-*-john-pilot`, not through this batch. The `cntr-john-witnesses` entry stays `Pending` for the dataset as a whole, and `first-batch.json` is unchanged.
- **A release scope is proposed (§3.6).** It has 12 versions of 5 works and is **not approved**.
- **Nothing is on live** beyond John from `russyn`.

*Status on 2026-11-17:* eight entries authorized (John since D-102/D-103; Luke, Mark, Matthew, engwebp John and ukr1871 John by D-106; the VRI Pali and Müller's English Dhammapada by D-107; all for local storage and private reading only); all eight imported and verified in isolation (run 20261116-002, tasks 001 and 002), not on live.** The run 20261116-001 selection below is unchanged otherwise.
- The selection is a routine design choice that the owner-approved goal of run 20261116-001 delegates. **It authorizes nothing.**
- D-097 makes the MVP corpus a target, not an import authorization. Every dataset needs the owner's authorization per dataset and per use (D-084, D-094).

## 1. The manifest

The machine-readable manifest is [`backend/ReligionTexts.Api/Curation/Corpus/first-batch.json`](../backend/ReligionTexts.Api/Curation/Corpus/first-batch.json) (key `m08-first-batch`, 20 entries; 18 until task 002 of run 20261116-002). It is read strictly: unknown, missing or wrongly typed properties are refused.

**Statuses:**

| Status | Meaning |
|---|---|
| `Authorized` | May be imported, through its curated import profile, whose own scope must also say `Authorized` (both are checked) |
| `Pending` | Listed or prepared; it needs an owner decision before anything is read or imported |
| `Deferred` | It needs the owner's acceptance of the source's terms first. No adapter work until then |
| `Blocked` | An open question blocks retrieval |
| `Excluded` | An approved decision excludes it |

**Commands:**
- `batch readiness` shows every entry's state against the curated profiles and the database. It is read-only.
- `batch run` imports the `Authorized` entries and skips the others, with their reasons.

## 2. Entries

| Key | Candidate | Dataset | Profile | Status | Basis |
|---|---|---|---|---|---|
| `russyn-john` | IC-C7 | `ebible-russyn` | `ebible-russyn-john` | **Authorized** | D-102, D-103 (OD-RT, run 20261026-001). Imported since M04; in this run only re-imported in isolation (`Unchanged`) |
| `russyn-luke` | IC-C7 | `ebible-russyn` | `ebible-russyn-luke` | **Authorized** | D-106 (run 20261116-002) widens D-102's import scope to Luke, Mark and Matthew; D-103 covers the package's storage and private reading. Adapter 1; imported in isolation (§3.4) |
| `russyn-mark` | IC-C7 | `ebible-russyn` | `ebible-russyn-mark` | **Authorized** | Like Luke. Adapter version 2 |
| `russyn-matthew` | IC-C7 | `ebible-russyn` | `ebible-russyn-matthew` | **Authorized** | Like Luke. Adapter version 2 |
| `engwebp-john` | IC-C6 | `ebible-engwebp` | `ebible-engwebp-john` | **Authorized** | D-106: LocalStorage and PrivateReading of the package, John only. Adapter version 3 (run 20261116-002); imported in isolation (§3.4) |
| `ukr1871-john` | IC-C8 | `ebible-ukr1871` | `ebible-ukr1871-john` | **Authorized** | Like engwebp John (D-106, adapter version 3) |
| `sblgnt-john` | IC-C4 | `sblgnt` | none | Pending | Needs the dataset's authorization (LocalStorage, PrivateReading) and the import scope |
| `rp2018-john` | IC-C5 | `rp2018` | none | Pending | As above |
| `cntr-john-witnesses` | IC-C3 | `cntr` | none | Pending | As above; share-alike applies to shared adaptations. Witness data is IMP-11, a later increment. *Since 2026-11-20:* four named files (P66, 01, 03, 05) are authorized by D-108 and D-109 and imported through their own profiles outside this entry (§3.6); the entry stays `Pending` for other CNTR files, for example P75 |
| `ntvmr-john-witnesses` | IC-C1, IC-C2, IC-C11 | `ntvmr` | none | Blocked | [OQ-43](OPEN_QUESTIONS.md): contact the INTF before retrieval |
| `thomas-coptic` | IC-C9 | `coptic-scriptorium-thomas` | none | Pending | Needs the dataset's authorization |
| `thomas-mattison` | IC-C10 | `mattison-thomas` | none | Pending | As above |
| `vri-dhammapada` | IC-B (Р8, option Б) | `vri-dhammapada` | `vri-dhammapada-pali` | **Authorized** | D-107 (run 20261116-002, task 002): LocalStorage and PrivateReading of VRI's `romn/s0502m.mul.xml` only, pinned to commit `d9d37750…`. Adapter `vri-cst` 1; imported in isolation (§3.5) |
| `muller-dhammapada` | IC-B (Р8, option А) | `gutenberg-2017` | `gutenberg-2017-dhammapada` | **Authorized** | D-107: LocalStorage and PrivateReading of Project Gutenberg eBook #2017 only. Adapter `gutenberg-text` 1; imported in isolation (§3.5) |
| `vri-mn10` | IC-B1 | `vri-tipitaka` | none | Deferred | Non-commercial terms; AI processing ([OQ-42](OPEN_QUESTIONS.md)) |
| `cbeta-ma98` | IC-B3 | `cbeta` | none | Deferred | CC BY-NC-SA 3.0 TW; OQ-42 |
| `bingenheimer-parallels` | IC-B4 | `bingenheimer-comcat` | none | Deferred | Non-commercial terms |
| `thanissaro-mn10` | IC-B6 | `thanissaro-mn10` | none | Deferred | CC BY-NC 4.0 |
| `pts-mn10` | IC-B2 | `pts-gretil` | none | Blocked | [OQ-40](OPEN_QUESTIONS.md): conflicting terms; locators only until clarified |
| `suttacentral` | D-076 | `suttacentral` | none | Excluded | D-076: SuttaCentral and Bilara data (and their mirrors) are excluded from the ingested corpus |

**Why this shape.** Only John is authorized. *(Wording of 2026-11-16. By 2026-11-20, D-106 and D-107 had authorized seven more entries, and D-108 and D-109 four CNTR witness files; see the status line.)* The batch therefore has two parts:
- **The authorized core:** what can run end to end now.
- **The prepared next steps:** each needs exactly one owner decision.
  - Luke needs no code: its profile exists and adapter 1 reads it.
  - Mark and Matthew need no further code: adapter version 2 (task 002) reads their paragraph structure.
  - The other Christian datasets come next. They are R1 (VS) in [LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md) and are eBible or open packages.
  - The Buddhist datasets wait for the owner's acceptance of their terms; none is free of non-commercial or share-alike conditions or open questions. *Since task 002 of run 20261116-002:* D-107 authorizes two single files (the VRI Pali Dhammapada and Project Gutenberg #2017) for local storage and private reading; the other Buddhist entries stay as listed.

## 3. What each entry needs

### 3.1 Luke, Mark and Matthew from the stored `russyn` package

The curated profiles exist in [`Curation/ebible-russyn.json`](../backend/ReligionTexts.Api/Curation/ebible-russyn.json) with scope `Pending`. The import refuses them before reading anything ("prepared but not authorized"). Their titles are the package's own `ru` book headers (`SourceProvided`); no other title was added.

The markup was read from the stored package (version 1, `32b2f254…`) on 2026-11-16:

| Book | Chapters | Verses | Paragraph markers | Adapter `ebible-usfx` 1 |
|---|---|---|---|---|
| JHN | 21 | 879 | one per chapter | reads it (imported) |
| LUK | 24 | 1151 | one per chapter | reads it |
| MRK | 16 | 678 | chapter 7 has two | refuses it |
| MAT | 28 | 1071 | 2,615 `p.m` markers | refuses it |

- **Luke** needs only an owner decision that extends D-102, and private reading of Luke.
- **Mark and Matthew** *(task 002)*: their profiles pin adapter version 2, which keeps paragraph starts inside chapters as segment markup ([M08_DESIGN_VERIFICATION §5.2](M08_DESIGN_VERIFICATION.md#52-design-changes)). An independent markup-only recount of both stored packages (`32b2f254…`, `acd20004…`; identical) gave Mark 16 chapters, 678 verses, 17 paragraph starts (one inside verse 7:4) and Matthew 28, 1071, 2643 (2615 inside verses); these are the profiles' expected coverage. Like Luke, they need only the owner's decision. Version 2 was run end to end on John and on neutral fixtures, not on Mark or Matthew (D-102 limits extraction to John).

### 3.2 `engwebp` and `ukr1871` (prepared in task 002)

Nothing was acquired. The terms were re-read on 2026-11-16 at 11:12Z and 15:19Z (read-only GETs with a generic client identity; identical):
- `engwebp`: "The World English Bible is in the Public Domain", with the condition that a changed text must not be called the World English Bible (trademark of eBible.org); page `Last-Modified` 13 Nov 2026; catalogue Certified True;
- `ukr1871`: "Public Domain"; "translated by P. Kulish and I. Pulyu in 1905"; page dated 2025-01-31; catalogue Certified False. The dataset id says 1871 while the title says 1905; nothing is inferred from that.

**Prepared (configuration, not authorization):**
- curated source records [`Curation/ebible-engwebp.json`](../backend/ReligionTexts.Api/Curation/ebible-engwebp.json) and [`Curation/ebible-ukr1871.json`](../backend/ReligionTexts.Api/Curation/ebible-ukr1871.json): package URL, file name, format (USFX in a zip), terms URL and statement; a rights evaluation of 2026-11-16 with the nine uses assessed (all `Allowed`, with reasons) and the evidence; **no authorization**;
- pending profiles `ebible-engwebp-john` and `ebible-ukr1871-john`: book `JHN`, text versions `engwebp-john` and `ukr1871-john` of the existing work `john`, languages `en` and `uk`;
- the manifest entries name these datasets and profiles.

**Not known until the package is acquired** (left `null`, not guessed): the adapter version that reads the package, the book title it gives, and the expected chapters and verses (the catalogue gives only whole-NT totals). A profile with such a gap is refused.

`acquire` refuses both before any request ("LocalStorage is not allowed … No owner authorization is recorded"); it registers the dataset and its rights evaluation, with all nine verdicts `denied`.

**What makes each profile work:**
1. *Owner decisions:* LocalStorage and PrivateReading for the dataset; the import scope of the John profile.
2. *Technical steps, after LocalStorage:* acquire the package; profile its structure without the text; set the adapter version, the book title and the expected coverage from an independent recount; add a curated locator mapping in `nt-verse` so that the first publication records the locators.

`batch readiness` lists both groups per entry (`ownerDecisionsNeeded`, `technicalStepsNeeded`).

The other pending datasets need, before an import:
1. a curated source record with its rights evaluation;
2. the owner's LocalStorage and PrivateReading authorization;
3. an authorized import profile.

The deferred and blocked entries need the decisions named in §2 first.

### 3.3 The `russyn` package itself

The package changed upstream:
- `Last-Modified: Fri, 30 Oct 2026 05:56:39 GMT`;
- 1,733,574 bytes, SHA-256 `acd20004…`;
- live holds `32b2f254…`, 1,733,575 bytes.

In isolation, John from the new package has exactly the same content digest as the published revision. Acquiring it on live would add dataset version 2. A John import would then be **held**, with the same content, until the owner publishes or rejects it ([M08_DESIGN_VERIFICATION §3.4](M08_DESIGN_VERIFICATION.md#34-the-real-changed-source-package)). Nothing was acquired on live.

### 3.4 The D-106 batch, imported in isolation (run 20261116-002)

| Entry | Adapter | Chapters / verses | Content digest | Characters (`rt-chars` v1, base) |
|---|---|---|---|---|
| `russyn-luke` | 1 | 24 / 1151 | `8870db04…` (`rt-content-v1`) | 106,013 |
| `russyn-mark` | 2 | 16 / 678 | `5ec504ee…` (`rt-content-v2`) | 62,122 |
| `russyn-matthew` | 2 | 28 / 1071 | `4d455341…` (`rt-content-v2`) | 99,251 |
| `engwebp-john` | 3 | 21 / 879 | `a8f3cbc5…` (`rt-content-v3`; package `cb45e610…` of 16 Nov 2026) | 95,697 |
| `ukr1871-john` | 3 | 21 / 879 | `e5b5ded9…` (`rt-content-v3`; package `63857221…`) | 76,712 |

`russyn-john` (79,694 characters) is unchanged. `engwebp` was republished upstream on 17 Nov 2026 (`ec268c7a…`): the text is identical and 38 verses differ in Strong's `w` markup only; an acquisition from now on records it as a new dataset version. Verification: [M08_DESIGN_VERIFICATION §6](M08_DESIGN_VERIFICATION.md#6-second-increment-the-first-real-batch-counts-and-alignment-run-20261116-002). The Buddhist part of D-106 was blocked on an owner decision ([M08_OWNER_DECISIONS_RU §Р8](M08_OWNER_DECISIONS_RU.md)); D-107 resolved it for local storage and private reading (§3.5).

### 3.5 The Dhammapada of D-107, imported in isolation (run 20261116-002, task 002)

| Entry | Adapter | Chapters / verses | Content digest | Characters (`rt-chars` v1, base) |
|---|---|---|---|---|
| `vri-dhammapada` (pi-Latn, edition) | `vri-cst` 1 | 26 / 423 (423 segments; 888 gāthā paragraphs as markup, 187 notes, 232 page breaks) | `92d025c6…` (`rt-content-v4`; file `17bd8e40…`) | 41,710 |
| `muller-dhammapada` (en, translation) | `gutenberg-text` 1 | 26 / 423 (414 segments; nine passages carry two verse numbers) | `5bb25fca…` (`rt-content-v4`; file `f2d09ebf…`) | 62,119 |

Not imported, and recorded in each import's message: VRI's homage line, collection title and closing section (uddāna and end line); Project Gutenberg's header, front matter (title block, source note, contents) and licence. Two source discrepancies are recorded, not repaired: VRI vagga 9 has `n="kn2_2"`, and PG's contents line «Chapter 26 The Brahmana (Arhat)» lacks its colon. The edition year of Müller's SBE volume is not stated in the file, so no date is recorded. Verification: [M08_DESIGN_VERIFICATION §7](M08_DESIGN_VERIFICATION.md#7-the-buddhist-corpus-and-the-research-panel-run-20261116-002-task-002).

### 3.6 Proposed release scope (run 20261120-003, not approved)

The worker proposes to the owner, for local storage and private reading only, the 12 versions already imported and verified in isolation:
- **4 works from the batch:** the four Synodal Gospels (`russyn-*`), John from `engwebp` and `ukr1871`;
- **the Dhammapada:** `vri-dhammapada`, `muller-dhammapada`;
- **four witness transcriptions of John:** `cntr-p66-john`, `cntr-01-john`, `cntr-03-john`, `cntr-05-john`.

Together: **5 works, 8 editions and translations plus 4 witness transcriptions.**

**Exact quantities, digests and files** are in `data/verification/20261120-003/corpus-release-review-ru.md` §1 (Russian) and `release/m08-release-manifest-proposed.json` there. That manifest is a review document: no code reads it, and it launches no import.

**Separate from the batch.** Release inclusion is separate from the batch status (authorization) and from technical readiness. The other 12 entries of §2 stay as listed, with their reasons and backlog.

**For the owner to accept or reject, each separately:**
- the differences from [INITIAL_CORPUS](research/INITIAL_CORPUS.md) (no P75, SBLGNT, RP2018, Thomas or MN 10 ↔ MA 98; the Dhammapada as the Buddhist part; no parallels or physical locators);
- the scope itself.

The owner's decisions are Р20–Р22 in [M08_OWNER_DECISIONS_RU](M08_OWNER_DECISIONS_RU.md).

### 3.7 The release and the second `engwebp` republication (run 20261120-004)

- **The release in the manifest.** `first-batch.json` now has a `release` named `m08-release-candidate` with the 12 entries of the agreed scope. `cli batch readiness` reports the release complete only when each of them is published and up to date. `batch run` imports nothing outside the authorized entries, as before.
- **`engwebp`, republished again on 19 Nov 2026.**
  - The package is now `5f761862…` (3 316 001 B); it was `cb45e610…` (3 315 699 B).
  - In John, 35 verses differ only in Strong's `w s=` attributes. The text of all 879 verses is identical (`data/verification/20261120-004/sources/engwebp-20261119-john-drift.json`).
  - The content digest covers markup, so `engwebp-john` is now `927e5c4a…`; it was `a8f3cbc5…`.
  - The final candidate was verified with the new package.
- **`russyn`** was republished on 30 Oct (§3.3). The four Gospels' digests are the same from both packages. A rollout does not acquire `russyn` again.
- **Rule for a rollout** ([M08_ROLLOUT_RUNBOOK §5](M08_ROLLOUT_RUNBOOK.md#5-source-drift)): only packages whose SHA-256 was verified are imported. A different hash stops the rollout before any import.

## 4. Evidence

`data/verification/20261116-001/sources/` (gitignored) holds:
- the copyright pages and their headers for `russyn`, `engwebp` and `ukr1871`;
- the eBible translations catalogue;
- the USFX package heads;
- the book headers and the markup profile of the stored package;
- the retrieval time.

`data/verification/20261116-001/task002/sources/` and `task002/checks/usfx-recount.*` (gitignored) hold the re-read terms of `engwebp` and `ukr1871` and the recount of task 002.

`data/verification/20261120-003/release/` (gitignored) holds the proposed release manifest and the candidate's facts, read-only (§3.6).

`data/verification/20261116-002/task002/sources/` (gitignored) holds, for the Dhammapada of D-107: VRI's repository metadata, README at the pinned commit, the file's commit history and the file itself (`vri/`); Project Gutenberg's mirror listing, robots files, the eBook file and its licence text, and the translator's dates as context only (`pg/`); with their retrieval times.
