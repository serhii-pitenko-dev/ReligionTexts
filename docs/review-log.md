# Review log

Critical errors that the external reviewer (Codex) found in specs, plans and workflow documents written by Claude. Purpose: to see over time what kind of errors Claude makes and the external review catches. All findings on specs with their decisions are in `specs/<feature>/reports/spec-review.md`.

**What goes in.** A finding that turned out to be real and
- is marked `blocker`; or
- has another label, but a concrete sequence of events leads from the text as written to a wrong result for the user, lost or changed source text, a use without permission, a leaked secret, a function that cannot work, or a check that passes although the function it checks is broken.

Not in the log: rejected findings and rejected parts, unclear wording and missing detail alone. The label is the reviewer's; whether a finding belongs here is judged by Claude, and the owner can correct it.

**Kinds** (the first wrong assumption decides): *False pass* (a check passes although the function is broken) · *Race* (overlapping operations have no order) · *Failure case* (a crash, a restart, a lost answer or bad input was not thought through) · *Contract* (data, a rule or a permission is missing, or two of them contradict each other) · *Algorithm* (the method does not do what the text promises).

**How it is kept.** One row per finding: what Claude proposed, what was wrong and the consequence. Two or three sentences, facts only. The Architect adds the rows when a spec is approved (`.claude/skills/architect/stages/spec-review.md`), and for any other external review in the commit that applies it. A finding that already has a row is updated. New rows go to the end. The summary is updated in the same commit; its numbers are counted from the reports and must add up.

**Who.** *Written by*: model and effort of Claude when the reviewed draft was written. *Reviewed by*: model and effort of the reviewer. Both are read from the session records at the time of the review; "not recorded" where they do not show it.

**What it does not show.** Claude writes and Codex reviews, so the log has the errors of the author, not what the reviewer missed. The number of rows is no score: the documents differ in size and difficulty.

## Summary

All findings, by the label of the reviewer and the decision of Claude. *Accepted* includes findings of which a part is deferred to another feature.

| Date | Reviewed | Commit | Verdict | Findings | Blocker | Major | Minor | Accepted | Partly | Rejected |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-24 | Plan for the move to agentic development, draft 1 | e695cb8 | not ready | 16 | 5 | 10 | 1 | 14 | 2 | 0 |
| 2026-12-24 | Spec 0001, rename to Religious Texts, round 1 | 668e678 | not ready | 10 | 2 | 7 | 1 | 7 | 3 | 0 |
| 2026-12-24 | Spec 0001, round 2 | 72c5ef7 | not ready | 7 | 1 | 6 | 0 | 6 | 1 | 0 |
| 2026-12-25 | Spec 0002, test foundation, round 1 | 688e95e | not stated | 15 | 0 | 13 | 2 | 12 | 3 | 0 |
| 2026-12-25 | Spec 0002, round 2 | d9c1454 | not stated | 10 | 0 | 8 | 2 | 10 | 0 | 0 |
| | **Total** | | | **58** | **8** | **44** | **6** | **49** | **9** | **0** |

Critical findings, the rows below, by kind:

| Reviewed | Critical | False pass | Contract | Failure case | Race | Algorithm |
|---|---|---|---|---|---|---|
| Plan | 15 | 7 | 7 | 1 | 0 | 0 |
| Spec 0001, round 1 | 7 | 4 | 1 | 1 | 0 | 1 |
| Spec 0001, round 2 | 3 | 2 | 1 | 0 | 0 | 0 |
| Spec 0002, round 1 | 8 | 8 | 0 | 0 | 0 | 0 |
| Spec 0002, round 2 | 4 | 4 | 0 | 0 | 0 | 0 |
| **Total** | **37** | **25** | **9** | **2** | **0** | **1** |

**Decisions on the plan review.** Accepted, in full or for a later phase: AP-2 to AP-7 and AP-9 to AP-16, of AP-4 without the thin child files. Accepted in part: AP-1 (tag and release ban taken; the owner chose the merge into `main`) and AP-8 (hosting alias and linked sources are left to the build). Refuted: none. AP-16 (minor, how reading size is measured) is not a critical error and has no row below. The text of this review is not in Git, so its rows have no link.

## Critical findings

| Finding | Label | Kind | Written by | Reviewed by | What Claude proposed | What was wrong |
|---|---|---|---|---|---|---|
| Plan AP-1 | blocker | Contract | not recorded | Astra 6.3 high | Phase 0 ended with merging the unfinished M11 and M12.1 work into `main`, although the same plan left that merge as an open question. | Ordinary build and migrate commands on `main` would then carry a schema nobody had accepted, and a fix of the released M10 had no route. |
| Plan AP-2 | major | False pass | not recorded | Astra 6.3 high | Check the work with `scripts/smoke.ps1`. | Its defaults read the running site and another source folder than the release uses. The check could pass while the branch was broken. |
| Plan AP-3 | blocker | Contract | not recorded | Astra 6.3 high | Copy the preflight and the build hook first, create the test projects in a later phase. | The preflight fails without unit test projects, so it blocked the very feature that creates them, while the hook succeeded with no tests at all. |
| Plan AP-4 | blocker | Contract | not recorded | Astra 6.3 high | Delete the instruction files of the areas and reduce DECISIONS to rights. | D-044 required those files, D-019 and D-050 still limited tests, and no place was left to change a decision. Rules in force would have contradicted each other. |
| Plan AP-5 | major | Contract | not recorded | Astra 6.3 high | Archive the roadmap and keep only the queue. | Open acceptance criteria of M11 and later would have been lost before any spec held them. Equal transfer results would even confirm a wrong ranking. |
| Plan AP-6 | major | Contract | not recorded | Astra 6.3 high | Give rights rules to the agents through rules that load by file path. | A shell command, a review request or a test fixture could use or send a text before any rule was loaded. A use without permission was possible. |
| Plan AP-7 | major | False pass | not recorded | Astra 6.3 high | Rely on the spec guard and the build hook as guarantees. | The guard sees only the edit tools, not shell changes or deletion, and an implementer whose build stays red can still stop successfully after the retries. |
| Plan AP-8 | major | False pass | not recorded | Astra 6.3 high | Check the architecture with a list of allowed project references. | The list alone passes when a project is missing or a forbidden package is added. |
| Plan AP-9 | blocker | Failure case | not recorded | Astra 6.3 high | Rename the live folder within the rename phase and build with the usual image tag. | API, command line and migration share the tag `religiontexts-api:local`, so an isolated build could replace the image that the site starts next. Mounts, backups and settings outside Git were not covered. |
| Plan AP-10 | major | False pass | not recorded | Astra 6.3 high | Prove the rename harmless by "no pending model changes" and a comparison of SQL. | Neither shows that old migrations still run, that the command line works or that older images can read the database. |
| Plan AP-11 | major | False pass | not recorded | Astra 6.3 high | Check the rename with API smoke checks and replace the name broadly. | API checks do not see a UI that fails to start or lost settings, and a broad replacement could change attributions in curated records. |
| Plan AP-12 | major | False pass | not recorded | Astra 6.3 high | Rely on the existing backup check after the unification. | The fingerprint covers the schema `public` only. A restore with missing analysis results would pass. |
| Plan AP-13 | blocker | Contract | not recorded | Astra 6.3 high | Adopt the M12.1 runbook for feature 0003. | Its preflight demands the migration and the rights that later steps create, so it cannot pass in the documented order. It cannot be executed as written. |
| Plan AP-14 | major | False pass | not recorded | Astra 6.3 high | Prove equal answers with `api-sweep.sh`. | The script accepts two identical "unavailable" answers or the same address twice, and discards the answers it should keep for comparison. |
| Plan AP-15 | major | Contract | not recorded | Astra 6.3 high | Update one package with a known vulnerability, together with analyzers and new tests. | The build reported two vulnerable packages; the second would have stayed. |
| [0001 SR-1](../specs/0001-religious-texts/reports/spec-review.md#sr-1--blocker--scope-r9-and-ac-12-12-34-81-107109) | blocker | Algorithm | Opus 5.6 medium | Astra 6.3 high | Repair the parentheses difference of a restored backup in `verify-restore.sh`. | `restore.sh` fails on the same comparison before that script runs, so the repair would never have been reached. |
| [0001 SR-2](../specs/0001-religious-texts/reports/spec-review.md#sr-2--blocker--r9-and-ac-13-34-82-107109) | blocker | False pass | Opus 5.6 medium | Astra 6.3 high | Check the repair with two wrong constraints that must be refused. | A script that refuses every difference passes too. Nothing showed that the accepted case was exercised. |
| [0001 SR-3](../specs/0001-religious-texts/reports/spec-review.md#sr-3--major--rights-ac-9-through-ac-13-63-7882) | major | Contract | Opus 5.6 medium | Astra 6.3 high | Restore a real backup as a test of the renamed scripts. | The policy allows only invented or committed samples as test data. The backup holds corpus text. |
| [0001 SR-4](../specs/0001-religious-texts/reports/spec-review.md#sr-4--major--isolation-and-ac-8-ac-12-ac-14-68-77-81-83-8795) | major | Failure case | Opus 5.6 medium | Astra 6.3 high | Call a stack isolated because it has its own project name and tag. | The CLI service mounts a writable store folder taken from the settings. A check could have written into the store of the site. |
| [0001 SR-5](../specs/0001-religious-texts/reports/spec-review.md#sr-5--major--ac-8-and-ac-12-77-81-91-113) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Compare the API reads before and after the migration. | The text did not say which image answers, and equal errors count as equal. The old image could have passed for the new one. |
| [0001 SR-7](../specs/0001-religious-texts/reports/spec-review.md#sr-7--major--r2-and-ac-12-21-7071) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Count the passed tests and run the reference checker. | The checker does not require the test projects. The integration tests could have vanished unnoticed. |
| [0001 SR-8](../specs/0001-religious-texts/reports/spec-review.md#sr-8--major--r15-r8-and-ac-6711-2030-33-3655-7576-80) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Search the result for the old name. | A deleted value, a wrong new path or a changed name that must stay is not found that way. |
| [0001 SR-11](../specs/0001-religious-texts/reports/spec-review.md#sr-11--blocker--recovery-after-the-known-difference-docsreleasesmd-3) | blocker | Contract | Opus 5.6 medium | Astra 6.3 high | Keep the old recovery step in `releases.md` and put a warning before it. | For both backups the step switched the site to the kept M09 copy instead of the restored database. |
| [0001 SR-12](../specs/0001-religious-texts/reports/spec-review.md#sr-12--major--meaning-of-the-fingerprint-warning-docsreleasesmd-3-and-queue-0011) | major, accepted part | False pass | Opus 5.6 medium | Astra 6.3 high | Call a restore harmless when only the known line of the fingerprint differs. | The fingerprint does not record whether the protective triggers are switched on. |
| [0001 SR-17](../specs/0001-religious-texts/reports/spec-review.md#sr-17--major--ac-13-can-pass-without-detecting-corruption) | major | False pass | Opus 5.6 medium | Astra 6.3 high | A changed backup must make the restore fail. | A repeated restore into the same target is refused for another reason and would have counted as detection. |
| [0002 SR-1](../specs/0002-test-foundation/reports/spec-review.md#sr-1--major--e-ac-13--acquisition-can-satisfy-its-own-precondition) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Acquire or import a source without an evaluation or without local storage: refused, no text stored. | Acquiring records the evaluation itself, so that case could not occur there; a refusal for another reason, or a download that is deleted again, would have passed. |
| [0002 SR-2](../specs/0002-test-foundation/reports/spec-review.md#sr-2--major--e-and-i-ac-14-ac-15-ac-25--private-reading-can-be-bypassed) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Test the rights gates by revoking the permission for indexing and for embeddings. | Reading has its own permission. Without its check in search a withdrawn text would still appear in results, and all criteria would pass. |
| [0002 SR-4](../specs/0002-test-foundation/reports/spec-review.md#sr-4--major--requirements-24-c-and-f--provenance-and-report-contents-have-no-effective-check) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Check that file hash, adapter version and import report are stored. | A wrong hash, the licence of another evaluation or a dropped warning is also "stored". |
| [0002 SR-5](../specs/0002-test-foundation/reports/spec-review.md#sr-5--major--f-ac-19--no-failure-after-writes-start) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Test only imports that fail before anything is written. | Chapters are committed in batches. A missing last check of the permission, or partial content left behind, would not be noticed. |
| [0002 SR-7](../specs/0002-test-foundation/reports/spec-review.md#sr-7--major--b-c-f-and-g--witness-evidence-can-be-reversed-or-indexed-from-the-wrong-layer) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Test import and search with ordinary editions only. | Manuscript witnesses follow other rules: a missing line could be stored as an absent verse, and supplied letters could be found as text of the manuscript. |
| [0002 SR-8](../specs/0002-test-foundation/reports/spec-review.md#sr-8--major--a-d-and-g-ac-2-ac-2021--search-claims-exceed-the-assertions) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Preferred language: its hits come first at equal relevance. | A plain sort by language also passes, although the rule is a limited advantage in relevance; full-text search with a dropped query word passed as well. |
| [0002 SR-10](../specs/0002-test-foundation/reports/spec-review.md#sr-10--major--h-ac-23--a-skipped-migration-can-pass) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Upgrade from M10: every segment unchanged by count and checksum. | No rows before and after, or a migration that did not run, also gives equal values; the checksum of the fixture is made from the work key, not from the text. |
| [0002 SR-11](../specs/0002-test-foundation/reports/spec-review.md#sr-11--major--i-ac-2425--revision-identity-needs-a-real-transition) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Results for another revision: the state says "not analyzed". | A version that never had results also says so. Old results shown under the same key after a new revision would not be noticed. |
| [0002 SR-17](../specs/0002-test-foundation/reports/spec-review.md#sr-17--major--f-ac-29--three-distinct-statuses-can-still-reverse-the-evidence) | major | False pass | Opus 5.6 medium | Astra 6.3 high | The three states of a verse in a witness are stored as three different ones. | With "absent" and "no line" exchanged they still differ: missing evidence would be shown as evidence of absence. |
| [0002 SR-18](../specs/0002-test-foundation/reports/spec-review.md#sr-18--major--e-ac-1920--a-missing-result-can-predate-revocation) | major | False pass | Opus 5.6 medium | Astra 6.3 high | After a permission is revoked the text is not shown. | The criterion did not require that it was shown before; a text missing for another reason passes. Totals and sources were not checked for the second permission. |
| [0002 SR-20](../specs/0002-test-foundation/reports/spec-review.md#sr-20--major--f-ac-25--search-can-hide-an-improperly-indexed-held-revision) | major | False pass | Opus 5.6 medium | Astra 6.3 high | A held revision is not found by search after an index run. | Search leaves it out by a second rule, so an index that wrongly contains the held text would not be noticed. |
| [0002 SR-21](../specs/0002-test-foundation/reports/spec-review.md#sr-21--major--g-ac-33--tie-breaking-alone-passes-the-preference-test) | major | False pass | Opus 5.6 medium | Astra 6.3 high | Preferred language: first at equal relevance, not before a clearly better hit. | A tie-break alone passes both; the advantage of 25% could be gone. |
