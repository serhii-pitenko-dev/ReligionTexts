# Review 1: 0001-religious-texts

Report of the reviewer, saved by the Architect. Reviewed commit: `e3beabce0528f5b22aab4afe3f240162faefdf5c`, whole feature against base `88a9500dbd159738117c3cae1d2f214ea994ad1e`. Complete: every mechanical check ran.

**Verdict: changes required.** One major finding, RV-1: AC-9 is not met at 320 px. The rename itself is clean. The spec leaves the header fit to the owner, so RV-1 closes with a small CSS fix or with the owner's recorded acceptance.

## Mechanical checks

| Check | Result |
|---|---|
| Reference checker, in the repository and in a fresh clone | exit 0, no violation |
| Mediator library, packages | No MediatR. `Directory.Packages.props`, `Directory.Build.props`, `nuget.config`, `global.json` unchanged; `*.csproj` differ only in project paths |
| Passage text in `processing`, `embeddings`, `semantics` | No column changed; text columns hold hashes, keys, model data and configuration only |
| Visible strings in `.razor` | Only the product name in page titles, as planned |
| Resource keys | Same set as in the baseline |
| Migrations | All 35 files changed under the owner's exception. In the 17 migrations only the namespace line; Designer files and snapshot: namespace, `using`, type names. No `Up` or `Down` body, id, trigger or RESTRICT key changed; no text inserted |
| Corpus text, secrets, session ids | None; every changed line is a name replacement |
| Approved spec against `main` | equal; no other spec changed |

Own build of the reviewed commit: 0 warnings, 0 errors, 64 of 64 unit tests. Integration tests, `dotnet ef` and images were not run again; the scripts and output of the tester were read.

## Review focus
All blobs compared with an own script after mapping the three spellings to one.

- **Moves:** 86a9a3d has 422 entries, all `R100`, modes unchanged.
- **Text:** 625 baseline files, none lost. Apart from `state.md`, only `docs/UI_UX_GUIDELINES.md` differs by more than the name (line 329, two spaces, reported). Line endings, BOM and modes unchanged.
- **Requirement 4:** met. Lock prefix, backup format name, `religiontexts_design` and `rt.*` keys identical; `docker-compose.yml` changes only in its first comment; the number of `religiontexts` is the same in every changed file.
- **Requirement 5 and ADRs:** all blobs equal, also `docs/review-log.md`.
- **Requirement 6:** in `DECISIONS.md` only lines 1 and 25 changed, no table row.
- **Requirement 7:** met; the one comment keeps the old name.
- **Spellings:** page titles 29, UI texts 28, the same name in en, uk and ru.
- **87 instead of 88 document occurrences:** traced. `specs/queue.md` had 2 at 4d4d1fa and has 1 at the base commit.

## Evidence per criterion
AC-1 to AC-8 and AC-11 to AC-13: covered. AC-9: pages covered (102 of 102), header not met at 320 px (RV-1, RV-2). AC-10: covered, with a gap in the setup (RV-3). AC-14: equal in all five parts, to be taken again at the end. AC-15: pending, owner.

## Earlier findings
- **TD-1:** not fixed; numbers right, description incomplete. RV-1 replaces it.

## New findings
- **RV-1, major, AC-9.** `app.css:224` (`.rt-wordmark`), focus ring at `app.css:179`. With keyboard focus on the theme button the ring is cut: at 320 px by 13.6 px in a desktop window (ends at 323.6 of 310) and by 3.6 px on a phone. The baseline ends at 309.4 and is whole. From 334 px (desktop) and 328 px (phone) it is whole. The icon stays whole and nothing scrolls sideways; the practical effect is small, but it is a regression against AC-9. Fix: save at least 14 px below about 335 px, or the owner accepts it.
- **RV-2, minor.** `test-1.md`: the three FAIL lines of the header check at 320 px were not named, and `w320.js` had no stored output.
- **RV-3, minor, AC-10.** The script wrote the stored values with `localStorage.setItem` and not through the controls of the baseline, and the report did not say so.
- **RV-4, minor.** `docs/M12_1_MIGRATION_RUNBOOK.md:8` says "The text below is unchanged", but line 108 now has the new file name. Fix: "apart from the project name (0001)".
- **RV-5, minor.** "Next step" in `state.md` still named the preflight.
