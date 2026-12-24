# Stage: preflight

Goal: the environment is ready before work on the feature starts.

1. Create the feature branch and merge the unmerged dependency branches; on resume, switch to it (see Git in SKILL.md). Note `HEAD` (the `base commit`) but do not write `state.md` yet: the script checks that the working tree is clean.
2. Run `pwsh -NoProfile -File .claude/skills/architect/scripts/preflight.ps1`. Exit code: 0 no `FAIL`, 2 at least one `FAIL`, anything else: the script did not finish, treat it as a `FAIL`. Any `FAIL` is a blocker: do the action below, then run it again.

| Check | FAIL means | Action |
|---|---|---|
| git | uncommitted changes | show `git status --short`, ask whether to commit or stash |
| sdk | `dotnet` missing, or no installed SDK satisfies `global.json` | show the output, ask the user; do not install |
| docker | the Docker daemon is not reachable (the integration tests need it) | ask the user to start Docker Desktop |
| build | the solution does not build at `base commit` | tell the user; fix before new work |
| references | a forbidden reference, a missing project, or the checker could not run | tell the user; fix before new work |
| unit-tests | unit tests are red, or none was found | show the output, ask the user |

3. `web: WARN` (no internet access): continue, but research is impossible; note it in `state.md`.
4. The script does not look at the running site or its database, and nothing in this stage starts, stops or builds them.
5. No `FAIL`: write `state.md` (`branch`, `from`, `base commit`, `baseline`: unit test count, all green; `stage: plan`), then commit on the feature branch.
