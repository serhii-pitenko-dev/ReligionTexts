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

## Critical findings

| Date | Document | Finding | Kind | What Claude proposed | What was wrong |
|---|---|---|---|---|---|
