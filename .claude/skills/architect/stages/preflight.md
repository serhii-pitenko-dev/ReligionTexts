# Stage: preflight

Goal: the environment is ready before work on the feature starts.

1. Switch to the feature branch, which exists since the spec stage; merge `main` and the unmerged dependency branches into it (see Git in SKILL.md). On resume from a later stage only switch. Note `HEAD` (the `base commit`) but do not write `state.md` yet: the script checks that the working tree is clean.
2. Run `pwsh -NoProfile -File .claude/skills/architect/scripts/preflight.ps1`. Exit code: 0 no `FAIL`, 2 at least one `FAIL`, anything else: the script did not finish, treat it as a `FAIL`. Any `FAIL` is a blocker: do the action below, then run it again.

| Check | FAIL means | Action |
|---|---|---|
| git | uncommitted changes | show `git status --short`, ask whether to commit or stash |
| spec | the branch is not `feature/<feature>`; the spec is missing on `main` or not approved there; the spec here differs from `main` | not approved: back to stage spec-review. Otherwise show the difference, ask the user |
| sdk | `dotnet` missing, or no installed SDK satisfies `global.json` | show the output, ask the user; do not install |
| docker | the Docker daemon is not reachable (the integration tests need it) | ask the user to start Docker Desktop |
| build | the solution does not build at `base commit` | tell the user; fix before new work |
| references | a forbidden reference, a missing project, or the checker could not run | tell the user; fix before new work |
| unit-tests | unit tests are red, or none was found | show the output, ask the user |

3. `web: WARN` (no internet access): continue, but research is impossible; note it in `state.md`.
4. The script does not look at the running site or its database, and nothing in this stage starts, stops or builds them.
5. No `FAIL`: write `state.md` (`branch`, `from`, `base commit`, `baseline`: unit test count, all green; `stage: plan`), then commit on the feature branch.
