---
paths:
  - "frontend/**"
---
# Frontend

- **Boundaries (D-021, D-087):** no reference to a backend project, no domain logic, no database. HTTP to `/api` only. Shared records are linked source files from `backend/ReligiousTexts.Application/Contracts`.
- **Localization (D-055):** every visible string comes from `.resx` in `en`, `uk` and `ru` through `IStringLocalizer`; add all three in the same change. Terms: search `docs/TERMINOLOGY.md` for the ones you use; all are provisional.
- UI strings, localized catalogue data and translations of religious texts are three separate things.
- **Language settings:** UI language and preferred content language are separate (D-042). Changing the UI language never changes a chosen content language or a manually selected translation. The selector shows native names (D-041).
- **Texts (D-039):** always show the actual language and version. Never hide a translation because of the UI language, never pass a fallback off as the preferred language. Text containers have `lang` and `dir`; right-to-left text works inside the left-to-right UI.
- **Theme (D-010, D-052):** colours only from the central MudBlazor theme; light and dark. Colour is never the only signal, and no colour stands for a religion.
- **Honest UI:** no working-looking control for something not implemented. Demonstration data is labelled.
- **Parallels (D-110):** published research (author, citation) and AI suggestions (AI label, provenance) are visibly distinct. Similarity is shown as the raw score of one model, comparable only within that model (D-123).
- No manuscript image viewer (D-066).
- Prefer Blazor and MudBlazor over JavaScript. Look up the official MudBlazor example before using a component in a new way.
- Design questions: open the section of `docs/UI_UX_GUIDELINES.md` you need, not the whole file.
- Packages: versions only in `Directory.Packages.props`; a new package is named in the plan.
- A changed screen is checked in all three languages and both themes, with language switching and a refresh.
