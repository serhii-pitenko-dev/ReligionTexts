# Implementation report 1: T-1 to T-4

Done: T-1, T-2, T-3, T-4. No blocker, no open question.

## Results
| Check | Result |
|---|---|
| `dotnet build ReligiousTexts.sln --no-incremental` | 0 errors, 0 warnings |
| Unit tests | 64 of 64 passed, none skipped (baseline 64) |
| `engineering/check-references.ps1` with `pwsh` | exit 0 |
| Integration tests, `dotnet ef`, image, browser | not run (tester, Architect) |

## Git state for the two commits
- **Staged (T-1):** 422 entries, each an `R100` rename with unchanged mode 100644; nothing else.
- **Unstaged (T-2, T-3):** 385 files, 3,481 lines. This report is untracked.
- The first commit still has the old paths in `.gitattributes`, so its `-text` rules miss the moved demo and font files. Their blobs are unchanged. With `core.autocrlf=true`, a checkout of that commit alone would give the text files among them CRLF. The second commit repairs this.

## What changed
| Class | Occurrences |
|---|---|
| Code, project files, scripts, comments: `ReligiousTexts` | 1,019 |
| Migration files | 2,350 |
| Page titles: `Religious Texts` | 29 |
| UI texts in en, uk, ru: `Religious Texts` | 28 |
| Documents, identifier or path: `ReligiousTexts` | 52 |
| Documents, prose: `Religious Texts` | 35 |

- The first four numbers equal the table in the spec. The documents have 87 instead of 88; I did not trace the difference (the spec counted at 4d4d1fa, before the later document changes).
- In the 17 migration files with `Up` and `Down`, the only changed line is the namespace. In the Designer files and the snapshot, only namespace, `using` and type name strings changed.
- After mapping the name back, every changed file equals its staged version, apart from the one below. This comparison ignores CRLF against LF; the replacement script itself does not touch line endings or a BOM.
- No changed line contains `religiontexts`. No file changed in `ReligiousTexts.Api/Curation/`, `wwwroot/demo/`, `wwwroot/fonts/`, `docs/history/`, `docs/research/`, `docs/demo-samples/` or `docs/adr/`.
- `.claude/` was writable: `agents/tester.md`, seven rules and `skills/architect/stages/implement.md` are changed. Every pattern in the rules matches at least one tracked file.

## More than a plain replacement
- `docs/UI_UX_GUIDELINES.md` line 329: two spaces removed after the wordmark in the text drawing, so that the frame stays aligned. The only case.

## What is left of the old name
No tracked file or folder name has it. In file contents:

| Where | Occurrences | Reason |
|---|---|---|
| `backend/ReligiousTexts.Api/Curation/cntr-01.json`, `cntr-03.json`, `cntr-05.json`, `cntr-p66.json` | 2 lines each | curated records |
| `20261224092632_UnifiedAnalysisSchemas.cs` line 10 | 1 | comment in a migration |
| `docs/DECISIONS.md` lines 53, 100, 110, 128, 165, 172, 199, 289 | 10 | entries of the register, D-146 included |
| `docs/adr/0001-…`, `docs/adr/0003-…` | 1 line each | accepted ADRs |
| `README.md` line 27; `docs/REQUIREMENTS.md` line 946; `docs/TECHNICAL_CONSTRAINTS.md` line 300 | 3 | repository address |
| `docs/OPEN_QUESTIONS.md` line 434 (3); `docs/TECHNICAL_CONSTRAINTS.md` line 300 (2); `scripts/migration/m11-unify/config.example` line 29 (1) | 6 | folder paths |
| `docs/history/` (36 files), `docs/research/` (3), `docs/demo-samples/` (5) | not counted | archive, research, manifests |
| `specs/0001-religious-texts/` | not counted | this feature |

## Deviations and notes
- The first run of the script skipped every folder named `Curation`, also the 11 C# files in `Curation` folders of `ReligiousTexts.Application`, and the build failed. I narrowed the exclusion to the records in `ReligiousTexts.Api/Curation/` and ran it again. **For the tester's own script:** "leave out `Curation/`" in the plan means only that folder.
- The move script also removed the 104 old directories that the moves had left empty. No file was deleted.
- `check-references.ps1` stops with an error in Windows PowerShell 5.1 (`StringSplitOptions` conversion, line 40, a line that this feature does not change). It needs `pwsh`.

## Old folders that remain
Only ignored files are in them; nothing was deleted:
- `backend/ReligionTexts.Api`: `bin`, `obj`, `ReligionTexts.Api.csproj.user`
- `backend/ReligionTexts.Application`, `backend/ReligionTexts.Domain`, `backend/ReligionTexts.Infrastructure`: `bin`, `obj`
- `frontend/ReligionTexts.Web`: `bin`, `obj`, `ReligionTexts.Web.csproj.user`
- `tests/ReligionTexts.IntegrationTests`, `tests/ReligionTexts.UnitTests`: `bin`, `obj`

## Scripts and logs
In `data/verification/0001-religious-texts/checks/implementer` (git-ignored): `move.js`, `replace.js`, `verify.js`; `replace-dry.log` and `replace-run1.log` list each occurrence with its line and decision, `replace.log` those of the second run.
