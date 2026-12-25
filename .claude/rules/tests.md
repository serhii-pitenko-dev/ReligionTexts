---
paths:
  - "tests/**"
---
# Tests

- `tests/ReligiousTexts.UnitTests`: runs in-process, no Docker, database, browser or network. The `verify-build` hook and preflight run every `*.UnitTests` project.
- `tests/ReligiousTexts.IntegrationTests`: needs Docker. Testcontainers starts its own PostgreSQL with the image that `docker-compose.yml` pins; never the Compose database, the stand or the M11 store. Without Docker the tests fail, they are not skipped. The tester runs them.
- Permanent unit tests are allowed (D-141); smoke checks (`scripts/smoke.ps1`) and risk-based integration tests stay (D-050). Guideline, not a decision: write unit tests where an error damages data or trust, not for coverage, and name in each integration test the risk it covers.
- Test data: invented neutral placeholders or committed licensed samples (`.claude/policy.md`).
- MSTest 4: `[DataRow]` for data, `Assert.ThrowsExactly<T>` for exceptions. Test behaviour from the spec, not implementation details.
- UI end-to-end tests do not exist yet (D-020). UI criteria are `one-off`, or `manual` when they need the owner's judgment.
- A test project may reference only what `engineering/check-references.ps1` allows.

Commands, from the repository root (Microsoft.Testing.Platform mode, set in `global.json`; positional paths do not work):

| What | Command |
|---|---|
| Unit tests | `dotnet test --project tests/ReligiousTexts.UnitTests` |
| Everything | `dotnet test --solution ReligiousTexts.sln` |
| One class | add `--filter "ClassName~UsageRightsTests"` |

Failing tests exit with 2; no matching or discovered test exits with 8. Do not hide the exit code behind a pipe.
