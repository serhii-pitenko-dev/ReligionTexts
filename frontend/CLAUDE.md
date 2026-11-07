# CLAUDE.md — ReligionTexts frontend

**Read [frontend/README.md](README.md) before any frontend implementation** (D-044). The root [CLAUDE.md](../CLAUDE.md) also applies in full, including its localization and UI rules; this file adds frontend-specific rules.

## Before a frontend task

1. Read [README.md](README.md) (the frontend as built: structure, behaviour, packages, commands, editorial content and known gaps).
2. Read [UI_UX_GUIDELINES](../docs/UI_UX_GUIDELINES.md) for any UI work, [TERMINOLOGY](../docs/TERMINOLOGY.md) for any visible text (every term is provisional), and [M04_IMPLEMENTATION_BLUEPRINT §5, §6, §10](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md) for hosting, contracts and the reader slice.
3. Inspect the existing code. Implement only the blueprint step you were asked for.

## Rules

- **No backend project references** (D-021, D-087). Talk to the Api over HTTP only. Shared request/response records come from `backend/ReligionTexts.Application/Contracts` as linked source files; they use BCL types only.
- **No domain logic or database access** in the UI (D-021).
- **Packages:** versions live only in the root `Directory.Packages.props`. Review any new package (SEC-10).
- **Localization (D-055):** every user-facing string comes from `.resx` resources in `en`, `uk` and `ru` through `IStringLocalizer`. No hardcoded strings in components. The language selector shows native names (D-041); the UI language is stored locally (D-042) and is separate from the preferred content language.
- **Texts and languages:** always show the actual language and text version; never hide translations because of the UI language; mark text containers with `lang` and `dir`.
- **Theme:** colors only from the central MudBlazor theme (D-010), light and dark. Never use color as the only signal; never assign colors to religions.
- **Honest UI:** no working-looking controls for features that are not implemented. Demonstration data is visibly labeled as such.

## Verification for frontend changes

Run and report: `dotnet build ReligionTexts.sln` (0 errors; review every warning), load the app through the Api, and check every changed screen in English, Українська and Русский, including language switching, refresh persistence and the absence of untranslated strings.
