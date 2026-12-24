# M07-D/E/F and publication dates: combined local rollout runbook (executed on 2026-11-15)

**Prepared:** 2026-11-14 by the worker (Claude Code), Bridge run 20261114-004, task 001; **updated** 2026-11-15, Bridge run 20261115-001, task 001 (candidate H: the stored publication date and the editorial UI states); **updated** 2026-11-15, Bridge run 20261115-002, task 001 (candidate I: the six descriptions approved by the owner, [D-104](DECISIONS.md#d-104)); **executed** 2026-11-15, Bridge run 20261115-003, task 001, under the owner's release authorization [D-105](DECISIONS.md#d-105) (§8) · Related: [M07_ACCEPTANCE_REPORT](M07_ACCEPTANCE_REPORT.md) · [M07BC_DEPLOYMENT_RUNBOOK](M07BC_DEPLOYMENT_RUNBOOK.md) (the executed precedent) · [M07D](M07D_DESIGN_VERIFICATION.md), [M07E](M07E_DESIGN_VERIFICATION.md) and [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md) · [DOCKER_DEPLOYMENT](architecture/DOCKER_DEPLOYMENT.md)

**Status: executed on the local stack on 2026-11-15 (run 20261115-003, §8), with every gate passed.** The live API runs candidate I; no recovery block was used. *Until then:* a plan for review, never run on the live stack.
- Running it needs the owner's explicit authorization of the rollout. Accepting M07, or approving the editorial wording, is not that authorization. *2026-11-15:* the owner accepted M07 and approved the six descriptions ([D-104](DECISIONS.md#d-104)); the rollout is still not authorized. *Later on 2026-11-15:* authorized by the owner ([D-105](DECISIONS.md#d-105)) and executed (§8).
- Commit and push are a separate, later authorization (§7). *2026-11-15:* authorized together with the rollout (D-105) and done after it (§8).
- Before it runs, the independent reviewer should review this runbook. Its steps are then frozen as executable blocks, as was done for M07-B/C. *2026-11-15:* the independent review of candidate I (run 20261115-002) found no blocking issue; run 20261115-003 froze the blocks in `data/verification/20261115-003/runbook/blocks` (gitignored, hashed in `frozen.sha256`) and ran them (§8).
- The isolated rehearsal of steps 1–8 was run again on 2026-11-15 in run 20261115-002 with candidate I (`data/verification/20261115-002/i-upgrade/`, gitignored). Every expected value below comes from that rehearsal or from the live read-only baseline of the same run, which equals run 20261115-001's. The rehearsal reused run 20261115-001's read-only live dump, after checking its hash and that the live snapshots still equal those taken when it was dumped. Run 20261115-001's rehearsal of candidate H (`h-upgrade/`) and run 004's rehearsal of G are superseded.

It deploys, in one rollout, blocks M07-D (bibliographic references), M07-E (work dating hypotheses), M07-F (editorial texts of traditions) and the M07 publication date claims of run 20261115-001 to the local stack (`religiontexts`), with the six descriptions the owner approved:
1. pin the candidate by image ID;
2. apply exactly the four D/E/F and publication date migrations;
3. record the curated bibliography, work datings, publication dates and editorial texts;
4. recreate only `api`.

PostgreSQL's container and volume are not recreated or restarted, so its identity is preserved; its data and schema do change (the four additive migrations and the recorded rows). The six editorial texts are recorded directly as **reviewed**, with the owner's review evidence that the curated file carries (D-104), and are served. The rollout approves nothing itself. The one publication date claim is RS: it is stored and never served.

*Until run 20261115-002* the candidate was H, whose curated file held the six texts as drafts: that rollout would have recorded them as drafts, not served them, and left the labelled draft on the pages.

## 1. Inputs

| Item | Value (verified 2026-11-15, run 20261115-002; the live values equal run 20261115-001's) |
|---|---|
| **Live now (M07-B/C)** | API image `sha256:43f8ce6e0a44b7fc025b6cbb9d8d04299aeece59cef58eed56cdc911e102f4d4`, tagged `local`, `m07bc-20261113` and `verify-m07c-20261113`. Migrations (4): `20261026092328_InitialSlice`, `20261109220020_CatalogueTraditions`, `20261112212207_CatalogueCollections`, `20261113094610_CatalogueReferenceSchemes`. HEAD `8d33e2d`. The live containers (same IDs, 0 restarts) were last started at 2026-11-15T11:31:58Z, with the host's other containers: a host or Docker restart before run 20261115-001, not caused by it |
| **PostgreSQL** | `postgres:18@sha256:edb0c08dc33befd0262ab3b5cf1c4f3f8cfd8b09e88c05b45adee29d6761ddb6`, server 18.6, container `religiontexts-postgres-1`, volume `religiontexts_pgdata`. Never restarted or recreated by this runbook |
| **Candidate image** | `religiontexts-api:verify-m07i-20261115`, ID `sha256:e24436477964d94124f0c984483162eaa3ab4496e3d44f941a948bc20a9b098b`, created 2026-11-15T17:18:51Z by `docker build -f backend/Dockerfile .` on the working tree: `8d33e2d` plus the uncommitted M07-D/E/F changes, run 004's revision rule, run 20261115-001's publication dates and editorial UI states, and run 20261115-002's approval in the curated editorial file. 292 build-input hashes are recorded (`data/verification/20261115-002/images/build-inputs.sha256`); against H's inputs only `editorial-texts.json` and the two READMEs differ. Its `/app` (291 files) differs from H's only in `Curation/Library/editorial-texts.json` and in the `Last-Modified` values of `ReligionTexts.Api.staticwebassets.endpoints.json`: the compiled code is H's |
| **Superseded candidates** | `verify-m07h-20261115` (`sha256:dfab91a5…`) holds the six texts as drafts; `verify-m07g-20261114` (`sha256:6e9b97c6…`) also lacks the publication dates and the editorial UI states; `verify-m07f-20261114` (`sha256:dff94839…`) also lacks the revision rule. All are kept and must not be deployed. A first H build (`sha256:3e84fc97…`, untagged) was replaced before any test |
| **Migrations to apply** | Exactly `20261114152458_BibliographicReferences`, `20261114174132_WorkDatingHypotheses`, `20261114191452_TraditionEditorialTexts` and `20261115114934_PublicationDateClaims`. Any other pending migration stops the run |
| **Curated files in the image** | SHA-256 in the image equals the working tree (`data/verification/20261115-002/images/candidate-curated-files.sha256`). `Curation/Sources/bibliography.json` `e4b3fad8…4622` (5 references). `Curation/Library/datings.json` `4839581d…60af4`: **empty**, so no work dating is recorded. `Curation/Corpus/publication-dates.json` `85ecc989…5d7f` (1 claim, RS). `Curation/Library/editorial-texts.json` `16ceb43b…f401` (6 texts, all `Reviewed`: reviewer "Serhii (project owner)", 2026-11-15, approval reference "D-104 (docs/DECISIONS.md): the owner's approval of 2026-11-15"; until run 20261115-002 `3fe5ff47…dd8c`, the same six as drafts) |
| **Snapshot queries** | `fingerprints.sql` `70721341…5399`, `identifiers.sql` `62624b1f…f8ec`, `schema-objects.sql` `6cd1ec2b…df46f`, `catalogue.sql` `684feebb…0925`, the same files as the B/C runbook and run 004. Content: `i-content.sql` `d9759adf…3044` with `i-content-check.js` (run 001's `g-content.sql` plus each editorial text's review evidence), and `h-pd-content.sql` `9a6380ca…3975` with `pd-content-check.js` for the publication date. All are in `data/verification/20261115-002/` |

**Promote, do not rebuild.** No image is built during the rollout; every gate checks image IDs, not tags.

**When the candidate changes.** Any change to code or to a curated file needs a new candidate, a new isolated rehearsal and a new review. Two examples:
- **An owner wording approval:** the curated file is in the image, so it changes the image. This happened on 2026-11-15: the approval D-104 made candidate I.
- **A commit before the rollout:** if the owner wants the image built from a commit, it is rebuilt from that commit.

| Tag | Points to | Change |
|---|---|---|
| `religiontexts-api:rollback-m07bc-<date>` | B/C `sha256:43f8ce6e…` | **New**, from `m07bc-20261113`. If it exists it must already be B/C; never re-pointed |
| `religiontexts-api:m07def-<date>` | candidate `sha256:e2443647…` | **New** release tag. If it exists it must already be the candidate |
| `religiontexts-api:local` | B/C → candidate | **Moved** in step 3; moved back only by the recovery blocks |
| every other tag | unchanged | Step 3 checks that only these lines changed |

## 2. Expected live changes

| Stage | Migrations | New tables | references / authors / links | work datings | publication date claims / evidence | editorial texts (draft / reviewed) / citations |
|---|---|---|---|---|---|---|
| Before (`PRE`) | 4 | 0 | — | — | — | — |
| After `migrate` (`MIGRATED`) | 8 | 12 | 0 / 0 / 0 | 0 | 0 / 0 | 0 |
| After `bibliography record` | 8 | 12 | 5 / 5 / 6 | 0 | 0 / 0 | 0 |
| After `dating record` (`Unchanged`: the file is empty) | 8 | 12 | 5 / 5 / 6 | 0 | 0 / 0 | 0 |
| After `dating publications` | 8 | 12 | 5 / 5 / 6 | 0 | 1 / 1 | 0 |
| After `editorial record` (`FINAL`) | 8 | 12 | 5 / 5 / 6 | 0 | 1 / 1 | 6 (0 / 6) / 0 |

*Until run 20261115-002 (candidate H) the last row read 6 (6 / 0): the texts were drafts.*

- **Schema:** nothing removed or changed; 390 lines are added to the schema-object listing. The new tables are `bibliographic_reference`, `bibliographic_reference_author`, `bibliographic_reference_link`, `dating_hypothesis`, `dating_citation`, `dating_status_citation`, `editorial_text`, `editorial_text_citation`, `publication_date_claim`, `publication_date_citation`, `publication_date_status_citation` and `publication_date_source_evidence`. After `migrate`, the listing must equal the rehearsal's (`i-upgrade/05-migrated-schema-objects.txt`, SHA-256 `47d2cc50…64f9`, 920 lines; identical to run 20261115-001's `h-upgrade/` listing). It also equals the empty-database path, and against run 004's G listing it adds only the four publication date tables' objects.
- **Unchanged:**
  - the original tables' row fingerprints (879 segments; live fingerprint listing `ce56380a…4485`);
  - the identifiers, except four added migration-history lines (final listing `7d576c96…e1d1`);
  - the A/B/C catalogue rows: 879 locators;
  - the source store;
  - PostgreSQL's identity.
- **Content:** `i-content.sql` projected on live must match the curated files, including each text's state and review evidence (`i-content-check.js`: 11 records, 0 differences in the rehearsal). `h-pd-content.sql` must match `publication-dates.json` (`pd-content-check.js`: 2 lines, 0 differences). Row hashes in `catalogue.sql` are not compared for the new tables, because they include generated IDs and record times.
- **API:** the routes `/api/bibliography`, `/api/bibliography/{key}`, `/api/works/{key}/dates` and `/api/traditions/{key}/description` appear. **No route serves publication dates.**
  - `works/john/dates` answers with no displayable dating.
  - `description` answers `available: true` for both traditions with the r1 text of the requested language (`en`, `uk` or `ru`; English without `lang`), never as a fallback, with `review` state `Reviewed`, reviewer "Serhii (project owner)", `reviewedOn` 2026-11-15 and the D-104 approval reference. *With candidate H it answered `available: false`.*
  - The 33 existing responses stay byte-identical; all 45 responses equal run 20261115-001's H API (and so run 004's G API).
  - The publication date key, the value `russyn1876eb`, the year 1876, `translations.csv` and `reported_not_confirmed` appear in no response (53 responses in the rehearsal).
- **UI:** the home page's cards and the tradition pages show the six approved descriptions as **reviewed** texts in en, uk and ru: the text, "Editorial text, reviewed on ‹date›", "Approval: ‹reference›" and the AI note, with no draft label. If the description request fails, they show an error with *Retry*, never the draft or the reviewed text. *With candidate H the introductions stayed labelled "Editorial draft, not yet reviewed".*

## 3. Steps

Use the conventions of the B/C runbook §3: Git Bash from the repository root, `MSYS_NO_PATHCONV=1`, the native `curl` with `-o NUL`, one subshell per block with `set -euC -o pipefail`, and a marker file per passed block. Attempts go in new folders, `backups/m07def-deployment/attempt-<UTC>` (gitignored). The executed B/C prelude (`data/verification/20261113-002/runbook/`) is the starting point for the blocks. Its constants are replaced only by the values in §1; nothing else is carried over unchecked. `dc` means `(cd backend && docker compose …)` on the live project.

| Step | What | Gate | Live change |
|---|---|---|---|
| **0. Pre-flight** (read-only) | Snapshot queries' hashes; live API and PostgreSQL identity, ready 200; live snapshots equal to the run 20261115-002 baseline (= run 20261115-001's), or a recorded explanation; exactly the four B/C migrations; candidate ID; curated-file hashes inside the candidate; no non-Markdown build input newer than the candidate image | Any mismatch stops the run | None |
| **1. Backup** (read-only) | `docker exec -e PGOPTIONS='-c default_transaction_read_only=on' religiontexts-postgres-1 pg_dump -U religiontexts -d religiontexts -Fc` into the attempt folder; SHA-256; `pg_restore --list` (the rehearsal's dump has 28 table-data entries); live snapshots before and after are identical | Dump and list exit 0, snapshots unchanged | None |
| **2. Restore check and rehearsal** (isolated) | Restore the backup into a new isolated project (own volume, subnet and loopback port), compare the four snapshots with live, then repeat the run 20261115-002 rehearsal (`i-upgrade.sh` steps 2–12) on it | All pass: restore = live; B/C smoke 66/66 before and after the migrate and after the curation; candidate smoke 66/66, bibliography 30/30, dates 46/46, description 61/61, browser 241/241, introductions 280/280 (`i-browser.js --failures --expect-reviewed-r1`); schema = §2 | None (isolated) |
| **3. Tags** | Create the rollback and release tags; move `local` to the candidate | Tag list = expected; the API still runs B/C | Tags only |
| **4. Migrate** | `dc --profile tools run --rm --no-deps migrate` | The log names exactly the four migrations; state `MIGRATED`; schema = rehearsal; fingerprints unchanged; B/C API ready 200 | Twelve tables added (additive) |
| **5a. Bibliography** | `dc --profile tools run --rm --no-deps cli bibliography record` | Outcome `Recorded`; state as §2; content check passes | 16 rows |
| **5b. Work dating** | `… cli dating record` | Outcome `Unchanged`; state unchanged | None |
| **5c. Publication dates** | `… cli dating publications` | Outcome `Recorded` with exactly `ebible-russyn-translation-1876`; 1 claim, 1 evidence row, level `reported_not_confirmed`; `pd-content-check.js` passes | 2 rows |
| **5d. Editorial** | `… cli editorial record` | Outcome `Recorded` with the six keys in `recorded` (recorded directly as reviewed; `reviewed` empty); all `reviewed` with the D-104 evidence; `i-content-check.js` passes | 6 rows |
| **6. Switch the API** (the only interruption) | `dc up -d --no-deps --no-build --force-recreate --wait api` under a readiness poll | Running image = candidate ID; ready 200 | API container recreated |
| **7. Checks** (read-only) | `scripts/smoke.ps1` (run directly); `d-api-checks.js`, `e-api-checks.js`, `f-api-checks.js`; the endpoint comparison against the step 0 capture (`json-compare.js`: 33 identical, 12 new routes); the publication date absent from every response; `browser-journeys.js` and `i-browser.js --failures --expect-reviewed-r1` (its failures are provoked inside the browser only) | 66/66, 30/30, 46/46, 61/61, 33 identical, 0 occurrences, 241/241, 280/280 | None |
| **8. Final record** (read-only) | Live snapshots vs §2; PostgreSQL identity; tags | As expected | None |

A failed block is never rerun in the same attempt: read the state first (§4).

## 4. Recovery boundaries

**First, read the state.** A command can commit and then fail while reporting. Read-only: the migration list, the row counts of §2, the running API image and the `local` tag.

| Where it failed | What the state can be | Recovery | Reversible? |
|---|---|---|---|
| Steps 0–2 | Nothing live changed | Fix the cause; start a new attempt | — |
| Step 3 | Only tags changed | Move `local` back to the rollback tag | Yes |
| Step 4 | `PRE`, a partial state (one to three of the four migrations), or `MIGRATED` | Resume, or move `local` back and stop with B/C serving | The schema change is not reversed by this runbook. B/C serves correctly on it: in the rehearsal, smoke 66/66 and 33 responses byte-identical |
| Steps 5a–5d | Each command is atomic and may have committed | Resume; repeats are `Unchanged`. Or move `local` back and stop with B/C serving | Recorded rows stay; **never delete them**. B/C ignores them (rehearsed on the curated database, with the six texts reviewed, in run 20261115-002). Never run an older candidate's `editorial record` after 5d: H's draft file is refused whole against reviewed rows, writing nothing (rehearsed in `i-review`) |
| Step 6, or a step 7–8 check fails, with the original fingerprints unchanged | Candidate or uncertain API | *API rollback*: `local` back to B/C, recreate only `api` | Yes for the API. The migrations and rows stay, and no `Down` migration runs |
| A gate on the original fingerprints, the identifiers, the A/B/C catalogue rows or PostgreSQL's identity, or an unexplained state | Data integrity is in question | *Contain*: stop only `api`, take snapshots, report | A database restore from the step 1 backup is **not** part of this runbook: it replaces the live database and needs its own owner decision. The restore procedure itself is rehearsed in step 2 |

**Not reversible within this runbook:** the four migrations and the recorded rows (both additive; `Down` was not tested). **Reversible:** the tags and the API image. **Never done:** `docker compose down` or `down -v`, `up` without `--no-deps`, `build`, `acquire`, `import`, `rights …`, `smoke.ps1 -Import`, a restore, a `Down` migration, or deleting rows, tables, images, tags, containers or volumes. No `.env`, Compose file, source file or package changes.

## 5. Interruption

- Steps 0–2 change nothing live.
- Steps 3–5 change tags and the database while B/C keeps serving.
- Step 6 is the only service interruption. In the B/C rollout, readiness was unavailable for at most about 2.1 s ([M07_PROGRESS](M07_PROGRESS.md#7-m07-bc-local-rollout-run-20261113-002)).

## 6. After the rollout

- With candidate I the rollout records the six descriptions as **reviewed** (D-104), so no separate approval rollout follows. A later change of wording is a new key with a higher revision in the curated file: a new candidate, a rehearsal and a short rollout of `editorial record` and the API switch ([M07F_REVIEW_PACKET §5](M07F_REVIEW_PACKET.md#5-how-an-approval-is-recorded)).
- If the six texts are already recorded as drafts when 5d runs (for example on a database where candidate H's file was recorded), candidate I marks the same drafts reviewed. Only the state and the review columns change, and a repeat is `Unchanged`. This was rehearsed on the production texts in run 20261115-002 (`i-review`).
- The publication date stays RS and undisplayed. Raising its level needs a confirming source and a new claim decision; `dating publications` never changes a recorded level.
- The owner accepted M07 on 2026-11-15 (D-104). The rollout is a separate step and accepts nothing.

*As written for candidate H (run 20261115-001), superseded:* "The rollout records the six descriptions as drafts. An approval of wording is a separate step: change the curated file, build a new candidate, rehearse it, run a short rollout of `editorial record` and the API switch." Run 20261115-002 did the first three of these before the rollout. Since candidate H, a reviewed text replaces the draft on the home page and on the tradition page, and a failed request shows an error, never the draft.

## 7. Commit and push (separate, optional, later)

They need their own authorization, after the rollout or independently of it. The changes are uncommitted on `main` at `8d33e2d`: the M07-D/E/F code, migrations, curated files, documents, run 004's correction, run 20261115-001's publication dates and editorial UI states, and run 20261115-002's approval record (D-104, the reviewed curated file, the documents). `data/verification/` and `backups/` stay ignored.

Commits are made only from a reviewed working tree. Neither the rollout nor this runbook commits or pushes. If the owner wants the deployed image built from a commit, rebuild and rehearse first (§1).

*2026-11-15:* the owner authorized commit and push together with the rollout ([D-105](DECISIONS.md#d-105)). Run 20261115-003 committed the reviewed working tree after the rollout and pushed `main` (§8). The image was not rebuilt: it was built before the commit, from a working tree whose 292 build inputs are equal to the committed files in content: 262 of the 292 byte for byte, and 30 apart from line endings, which Git normalizes on commit (CRLF in the working tree, LF in the commit, as for files committed in earlier releases).

## 8. Execution record (2026-11-15, Bridge run 20261115-003)

Authorized by the owner on 2026-11-15 ([D-105](DECISIONS.md#d-105)). Executed by the worker (Claude Code) from frozen blocks adapted from the executed B/C blocks: `data/verification/20261115-003/runbook/blocks`, hashed in `frozen.sha256`. The block runner refuses to run if any frozen file has changed. Attempt folder: `backups/m07def-deployment/attempt-20261115t180041z`. Both locations are gitignored. Every block ended with exit code 0. No recovery block (`api-rollback`, `contain`, `recover-tags`) was needed.

| Step (UTC) | Result |
|---|---|
| **0. Pre-flight** 18:00:45–18:01:11 | Harness and query hashes as §1. Candidate ID and creation time as §1; its 292 build inputs equal the working tree; its 8 curated files equal the working tree. The pending migrations are exactly the four. Images and tags as §1; PostgreSQL healthy on the pinned image; ready 200. State `PRE`. Live snapshots, extensions and source store equal run 20261115-002's baseline. The 33 live B/C answers are byte-identical to the rehearsal's. HEAD = `origin/main` = the remote's `main` = `8d33e2d` |
| **1. Backup** 18:01:17–18:01:20 | `01-live-before-m07def.dump`: 151,650 bytes, SHA-256 `767c8419bc4e7dc4f47e4c09405831ff0de03422f9bcb78ce0f7cfe1f1bc481c`, 28 table-data entries. Snapshots and PostgreSQL identity identical before and after |
| **2. Restore and rehearsal** 18:01:25–18:04:36 | Isolated project `rtm07def-rh-20261115t180041z` (own volume, port 18572, subnet 10.207.112.0/24, source copy). Restore = live. B/C smoke 66/66. The migrate applied exactly the four migrations (schema +390/−0, equal to run 002's); a repeat was a no-op. Curation results: bibliography `Recorded` [5]; dating `Unchanged`; publications `Recorded` [1]; editorial `Recorded` [the six r1 keys, directly as reviewed]. Every repeat was `Unchanged`, as were the earlier catalogue verbs. Content checks: 11/11 and 2/2. B/C on the curated copy: smoke 66/66, its 33 answers unchanged. Candidate: smoke 66/66, bibliography 30/30, dates 46/46, descriptions 61/61. The 45 answers are byte-identical to run 002's rehearsal. The publication date appears in no response. Browser journeys 241/241; introductions 280/280. The API-only rollback to B/C passed smoke 66/66 |
| **3. Tags** 18:07:20–18:07:23 | New: `rollback-m07bc-20261115` → B/C and `m07def-20261115` → I. Moved: `local` → I. No other tag changed |
| **4. Migrate** 18:07:31–18:07:37 | "Applying 4 migration(s): …" with exactly the four. State `MIGRATED`. Schema +390/−0, equal to the rehearsal (`47d2cc50…`, 920 lines). Original fingerprints unchanged. B/C stayed ready |
| **5a–5d. Curation** 18:07:47–18:08:08 | bibliography `Recorded` [5]; dating `Unchanged`; publications `Recorded` [`ebible-russyn-translation-1876`], RS (2/2); editorial `Recorded` [the six r1 keys], all reviewed with the D-104 evidence (11/11). State `FINAL`. B/C served throughout |
| **6. API switch** 18:08:20–18:08:29 | Only `api` was recreated: container `f5c75aee…` (B/C) → `62b966cf…` (I, started 18:08:22Z, healthy). Readiness got no answer for 5 of 149 samples; the last 200 before the switch was at 18:08:21.398 and the next at 18:08:23.941, **at most 2.54 s**. PostgreSQL was not restarted or recreated: same container `fc71d374…`, volume `religiontexts_pgdata`, server start 11:31:58Z, version 18.6 |
| **7. Checks** 18:08:37–18:10:10 | Smoke 66/66 (879 verses equal to the source). Bibliography 30/30; dates 46/46; descriptions 61/61 (each language's r1, reviewed, never a fallback). B/C → I: 33 answers identical, the 12 new routes changed. All 45 answers and the 8 descriptions equal the rehearsal's. The publication date appears in none of 53 responses, and its 7 candidate paths answer 404. Seven UI pages answer 200. Browser journeys 241/241; introductions 280/280 (the approved r1 shown as reviewed in en, uk and ru; failures provoked in the browser only). API log: 0 Warning, Error or Critical |
| **8. Final record** 18:10:13–18:10:20 | Original fingerprints unchanged (879 segments, 879 locators); identifiers = before + the 4 migration lines (`7d576c96…`). Content 11/11 and 2/2. Source store unchanged. Markers and extensions as rehearsed. Tags as step 3. The owner's preview `rtm07h-upgrade` (port 18552) is unchanged |

**Live now:** `religiontexts-api:local` = `m07def-20261115` = `sha256:e24436477964d94124f0c984483162eaa3ab4496e3d44f941a948bc20a9b098b` on 8 migrations. Rows: 6 editorial texts (all reviewed), 5 references with 5 authors and 6 links, 0 work datings, and 1 publication date claim (RS, not displayed) with 1 evidence row. **Rollback** (API only; the migrations and rows stay, and B/C ignores them): the `api-rollback` block, which tags `rollback-m07bc-20261115` as `local` and recreates only `api` (§4). It was rehearsed in step 2.
