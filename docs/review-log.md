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

**Decisions on this review.** Accepted, in full or for a later phase: AP-2 to AP-7 and AP-9 to AP-16, of AP-4 without the thin child files. Accepted in part: AP-1 (tag and release ban taken; the owner chose the merge into `main`) and AP-8 (hosting alias and linked sources are left to the build). Refuted: none. AP-16 (minor, how reading size is measured) is not a critical error and has no row below.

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
