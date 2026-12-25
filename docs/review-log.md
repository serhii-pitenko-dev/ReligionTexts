# Review log

Critical errors that the external reviewer (Codex) found in specs, plans and workflow documents written by Claude. Purpose: to see over time what kind of errors Claude makes and the external review catches. All findings on specs with their decisions are in `specs/<feature>/reports/spec-review.md`.

**What goes in.** A finding that turned out to be real and
- is marked `blocker`; or
- has another label, but a concrete sequence of events leads from the text as written to a wrong result for the user, lost or changed source text, a use without permission, a leaked secret, a function that cannot work, or a check that passes although the function it checks is broken.

Not in the log: rejected findings and rejected parts, unclear wording and missing detail alone. The label is the reviewer's; whether a finding belongs here is judged by Claude, and the owner can correct it.

**Kinds** (the first wrong assumption decides): *False pass* (a check passes although the function is broken) · *Race* (overlapping operations have no order) · *Failure case* (a crash, a restart, a lost answer or bad input was not thought through) · *Contract* (data, a rule or a permission is missing, or two of them contradict each other) · *Algorithm* (the method does not do what the text promises).

**How it is kept.** One row per finding: what Claude proposed, what was wrong and the consequence. Two or three sentences, facts only. The Architect adds the rows when a spec is approved (`.claude/skills/architect/stages/spec-review.md`), and for any other external review in the commit that applies it. A finding that already has a row is updated. New rows go to the end.

## Reviews

| Date | Reviewed | Commit | Findings | Verdict |
|---|---|---|---|---|
| 2026-12-24 | Plan for the move to agentic development, draft 1 | e695cb8 | 16 | not ready |
| 2026-12-24 | Spec 0001, rename to Religious Texts, round 1 | 668e678 | 10 | not ready |
| 2026-12-24 | Spec 0001, rename to Religious Texts, round 2 | 72c5ef7 | 7 | not ready |
| 2026-12-25 | Spec 0002, test foundation, round 1 | 688e95e | 15 | not stated; 13 major, no blocker |
| 2026-12-25 | Spec 0002, test foundation, round 2 | d9c1454 | 10 | not stated; 8 major, no blocker |

**Decisions on the plan review.** Accepted, in full or for a later phase: AP-2 to AP-7 and AP-9 to AP-16, of AP-4 without the thin child files. Accepted in part: AP-1 (tag and release ban taken; the owner chose the merge into `main`) and AP-8 (hosting alias and linked sources are left to the build). Refuted: none. AP-16 (minor, how reading size is measured) is not a critical error and has no row below.

## Critical findings

| Date | Document | Finding | Kind | What Claude proposed | What was wrong |
|---|---|---|---|---|---|
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-1 (blocker) | Contract | Phase 0 ended with merging the unfinished M11 and M12.1 work into `main`, although the same plan left that merge as an open question. | Ordinary build and migrate commands on `main` would then carry a schema nobody had accepted, and a fix of the released M10 had no route. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-2 (major) | False pass | Check the work with `scripts/smoke.ps1`. | Its defaults read the running site and another source folder than the release uses. The check could pass while the branch was broken. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-3 (blocker) | Contract | Copy the preflight and the build hook first, create the test projects in a later phase. | The preflight fails without unit test projects, so it blocked the very feature that creates them, while the hook succeeded with no tests at all. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-4 (blocker) | Contract | Delete the instruction files of the areas and reduce DECISIONS to rights. | D-044 required those files, D-019 and D-050 still limited tests, and no place was left to change a decision. Rules in force would have contradicted each other. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-5 (major) | Contract | Archive the roadmap and keep only the queue. | Open acceptance criteria of M11 and later would have been lost before any spec held them. Equal transfer results would even confirm a wrong ranking. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-6 (major) | Contract | Give rights rules to the agents through rules that load by file path. | A shell command, a review request or a test fixture could use or send a text before any rule was loaded. A use without permission was possible. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-7 (major) | False pass | Rely on the spec guard and the build hook as guarantees. | The guard sees only the edit tools, not shell changes or deletion, and an implementer whose build stays red can still stop successfully after the retries. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-8 (major) | False pass | Check the architecture with a list of allowed project references. | The list alone passes when a project is missing or a forbidden package is added. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-9 (blocker) | Failure case | Rename the live folder within the rename phase and build with the usual image tag. | API, command line and migration share the tag `religiontexts-api:local`, so an isolated build could replace the image that the site starts next. Mounts, backups and settings outside Git were not covered. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-10 (major) | False pass | Prove the rename harmless by "no pending model changes" and a comparison of SQL. | Neither shows that old migrations still run, that the command line works or that older images can read the database. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-11 (major) | False pass | Check the rename with API smoke checks and replace the name broadly. | API checks do not see a UI that fails to start or lost settings, and a broad replacement could change attributions in curated records. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-12 (major) | False pass | Rely on the existing backup check after the unification. | The fingerprint covers the schema `public` only. A restore with missing analysis results would pass. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-13 (blocker) | Contract | Adopt the M12.1 runbook for feature 0003. | Its preflight demands the migration and the rights that later steps create, so it cannot pass in the documented order. It cannot be executed as written. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-14 (major) | False pass | Prove equal answers with `api-sweep.sh`. | The script accepts two identical "unavailable" answers or the same address twice, and discards the answers it should keep for comparison. |
| 2026-12-24 | Plan for the move to agentic development, draft 1 | AP-15 (major) | Contract | Update one package with a known vulnerability, together with analyzers and new tests. | The build reported two vulnerable packages; the second would have stayed. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-1 (blocker) | Algorithm | Repair the parentheses difference of a restored backup in `verify-restore.sh`. | `restore.sh` fails on the same comparison before that script runs, so the repair would never have been reached. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-2 (blocker) | False pass | Check the repair with two wrong constraints that must be refused. | A script that refuses every difference passes too. Nothing showed that the accepted case was exercised. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-3 (major) | Contract | Restore a real backup as a test of the renamed scripts. | The policy allows only invented or committed samples as test data. The backup holds corpus text. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-4 (major) | Failure case | Call a stack isolated because it has its own project name and tag. | The CLI service mounts a writable store folder taken from the settings. A check could have written into the store of the site. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-5 (major) | False pass | Compare the API reads before and after the migration. | The text did not say which image answers, and equal errors count as equal. The old image could have passed for the new one. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-7 (major) | False pass | Count the passed tests and run the reference checker. | The checker does not require the test projects. The integration tests could have vanished unnoticed. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-8 (major) | False pass | Search the result for the old name. | A deleted value, a wrong new path or a changed name that must stay is not found that way. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-11 (blocker) | Contract | Keep the old recovery step in `releases.md` and put a warning before it. | For both backups the step switched the site to the kept M09 copy instead of the restored database. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-12 (major, accepted part) | False pass | Call a restore harmless when only the known line of the fingerprint differs. | The fingerprint does not record whether the protective triggers are switched on. |
| 2026-12-24 | Spec 0001, rename to Religious Texts | SR-17 (major) | False pass | A changed backup must make the restore fail. | A repeated restore into the same target is refused for another reason and would have counted as detection. |
| 2026-12-25 | Spec 0002, test foundation | SR-1 (major) | False pass | Acquire or import a source without an evaluation or without local storage: refused, no text stored. | Acquiring records the evaluation itself, so that case could not occur there; a refusal for another reason, or a download that is deleted again, would have passed. |
| 2026-12-25 | Spec 0002, test foundation | SR-2 (major) | False pass | Test the rights gates by revoking the permission for indexing and for embeddings. | Reading has its own permission. Without its check in search a withdrawn text would still appear in results, and all criteria would pass. |
| 2026-12-25 | Spec 0002, test foundation | SR-4 (major) | False pass | Check that file hash, adapter version and import report are stored. | A wrong hash, the licence of another evaluation or a dropped warning is also "stored". |
| 2026-12-25 | Spec 0002, test foundation | SR-5 (major) | False pass | Test only imports that fail before anything is written. | Chapters are committed in batches. A missing last check of the permission, or partial content left behind, would not be noticed. |
| 2026-12-25 | Spec 0002, test foundation | SR-7 (major) | False pass | Test import and search with ordinary editions only. | Manuscript witnesses follow other rules: a missing line could be stored as an absent verse, and supplied letters could be found as text of the manuscript. |
| 2026-12-25 | Spec 0002, test foundation | SR-8 (major) | False pass | Preferred language: its hits come first at equal relevance. | A plain sort by language also passes, although the rule is a limited advantage in relevance; full-text search with a dropped query word passed as well. |
| 2026-12-25 | Spec 0002, test foundation | SR-10 (major) | False pass | Upgrade from M10: every segment unchanged by count and checksum. | No rows before and after, or a migration that did not run, also gives equal values; the checksum of the fixture is made from the work key, not from the text. |
| 2026-12-25 | Spec 0002, test foundation | SR-11 (major) | False pass | Results for another revision: the state says "not analyzed". | A version that never had results also says so. Old results shown under the same key after a new revision would not be noticed. |
| 2026-12-25 | Spec 0002, test foundation | SR-17 (major) | False pass | The three states of a verse in a witness are stored as three different ones. | With "absent" and "no line" exchanged they still differ: missing evidence would be shown as evidence of absence. |
| 2026-12-25 | Spec 0002, test foundation | SR-18 (major) | False pass | After a permission is revoked the text is not shown. | The criterion did not require that it was shown before; a text missing for another reason passes. Totals and sources were not checked for the second permission. |
| 2026-12-25 | Spec 0002, test foundation | SR-20 (major) | False pass | A held revision is not found by search after an index run. | Search leaves it out by a second rule, so an index that wrongly contains the held text would not be noticed. |
| 2026-12-25 | Spec 0002, test foundation | SR-21 (major) | False pass | Preferred language: first at equal relevance, not before a clearly better hit. | A tie-break alone passes both; the advantage of 25% could be gone. |
