# Stage: implement

Goal: plan tasks implemented or findings fixed, build and tests green.

1. Delegate to the `implementer` subagent: feature folder, task ids or finding ids, decisions made since the plan. For findings also the location and the files to read. For a repeated library-related finding, tell it to start with web-research.
2. The `verify-build` hook runs `dotnet build`, the reference checker and the unit tests when the implementer stops and sends it back while they are red, up to 3 times per run. After that it lets the implementer stop and prints `verify-build: STILL RED`; the message is stored in the transcript of the implementer and may not reach you, so look at the marker file named below. That is a failed round, not a finished one. The file `.review/verify-build.failed` exists from the start of a check until a check is green: when it is there, the last check was red, crashed or ran out of time.
3. After the implementer returns, before any build: read its report and compare `git status --short --untracked-files=all` and `git diff --name-status HEAD` with the task list. Open what is not expected there: other paths, deletions (above all of tests), project files and packages, migrations, scripts, hooks, workflow files, curated records. A reported spec conflict or out-of-plan dependency is a blocker.
4. Your own green result is required; the hook and the report of the implementer do not replace it. Run, each with exit code 0:
   - `dotnet build ReligiousTexts.sln`
   - `pwsh -NoProfile -File engineering/check-references.ps1` (no output)
   - `dotnet test --project tests/ReligiousTexts.UnitTests` (at least as many tests as the baseline, unless the plan removes some)

   Red: write `status: failed` into `state.md` and send the implementer back once with the errors. Red again: blocker. `status` returns to `in progress`, and you delete `.review/verify-build.failed`, only after a green run of your own. Do not run the integration tests, the tester does.
5. Mark tasks or findings done in `state.md`, then commit.
6. The next stage is always `test`, even if this round fixed review findings.
