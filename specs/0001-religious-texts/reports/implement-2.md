# Implementation report 2: RV-1, RV-4

Done: RV-1, RV-4. No deviation, no blocker.

- **RV-1:** `frontend/ReligiousTexts.Web/wwwroot/css/app.css`, directly after the `.rt-wordmark` block: below 336 px (`max-width: 335.98px`) the wordmark has `font-size: 1.125rem`, with a comment giving the reason. No later rule overrides it: the only other rule for `.rt-wordmark` in the file hides it while the search is open below 960 px.
- **RV-4:** `docs/M12_1_MIGRATION_RUNBOOK.md` line 8 now says "The text below is unchanged, apart from the project name (0001)."

**Provisional:** the smaller wordmark for RV-1 is a choice made by Claude. The owner has not confirmed it yet.

## Results
| Check | Result |
|---|---|
| `dotnet build ReligiousTexts.sln` | 0 errors, 0 warnings |
| `engineering/check-references.ps1` with `pwsh` | exit 0 |
| Unit tests | 64 of 64 passed, none skipped |
| Line endings and BOM of both files | unchanged (CRLF, no BOM) |
| Header and focus ring in the browser | not run on this build; `test-1.md` measured the same rule only as a trial in the browser |

## Open for the Architect
- The owner's confirmation of the RV-1 choice.
- The header check (AC-9) on the new build, at 320 px with keyboard focus on the theme button.

**2026-12-25, 11:48 UTC:** the owner confirmed the choice for RV-1. It is no longer provisional.
