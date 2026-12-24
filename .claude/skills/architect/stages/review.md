# Stage: review

Goal: an independent review against spec, plan and policy, then done.

1. **Compare the approved spec with `main`** (the hook covers only the edit tools; this also finds changes made through a shell, and a deleted file). From the repository root, with the feature's folder name:

   ```
   git grep -n "^status: approved" main -- specs/<feature>/spec.md
   git diff --exit-code main -- specs/<feature>/spec.md
   git diff --exit-code main...HEAD -- ":(glob)specs/*/spec.md"
   ```

   All three must exit with 0. The first proves that `main` holds an approved version, the second compares it with the working tree, the third finds changes to other specs. Any other exit code: stop, set a blocker in `state.md`, show the difference to the user. Never repair it silently.
2. Increase `review round` in `state.md`. Round 7: blocker.
3. Delegate to the `reviewer` subagent: feature folder, `base commit`, the commit to review (`HEAD`), round, review focus, open finding ids and all findings fixed since the last review ("fixed" is a claim until the reviewer confirms it).
   - From round 2 the reviewer checks the changes since `reviewed commit` and what they affect.
   - The whole feature again (`base commit`..`HEAD`) when `reviewed commit` is empty or not an ancestor of `HEAD`, when `base commit`, the spec or an ADR the feature uses changed, or when the reviewer cannot bound a change.
   - The report must be complete and name the reviewed commit. Only then set `reviewed commit` in `state.md`. Incomplete: repeat the round under the same number.
4. Save its report as `reports/review-<round>.md` (the reviewer does not write files).
5. Record findings in `state.md` with ids `RV-<n>`. A repeated finding: see SKILL.md.
6. Blocker or major findings: back to `implement`, then `test` again before the next review round.
7. A complete report with only minor findings or none: done.

## Done
1. Every `manual` check in `state.md` is `confirmed` or `waived`.
2. Set `state.md`: `stage: done`, `status: complete`, minor findings left; commit on the feature branch.
3. Right after that commit run the three commands of step 1 again. Anything but 0: the feature is not done, set it back to a blocker.
4. Give the user the final summary (result, branch, minor findings, manual checks) and propose merging the feature branch into `main`. Merge, push, release and database migration are separate steps, each on the user's own word.
5. The user's yes to the merge is the acceptance of the feature (D-145). Before merging, record it in `state.md` (`accepted: <date>`) and commit on the feature branch. It approves no release, push or migration.
