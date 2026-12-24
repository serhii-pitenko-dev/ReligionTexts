# ADR 0003: Blazor WebAssembly with MudBlazor and standard .NET localization

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-008, D-017; also records OQ-02, OQ-03

## Context
Frontend and backend are to use one .NET stack, with a component library that provides theming (D-008). The UI exists in English, Ukrainian and Russian and must be open to more languages (D-017).

## Decision
- The frontend uses Blazor and MudBlazor.
- UI strings use the standard .NET mechanisms: `.resx` resources, `IStringLocalizer`, `CultureInfo`.
- **Hosting (OQ-02, confirmed by the owner on 2026-12-24):** standalone Blazor WebAssembly, served by the Api from the same origin.
- **Contracts (OQ-03, confirmed by the owner on 2026-12-24):** request and response records live in `ReligionTexts.Application/Contracts` and are compiled into Web as linked source files. They use base class library types only.

## Rejected alternatives
- **A shared contracts assembly**: it would be a sixth production project (D-085).
- **Web referencing Application**: it would bring Domain types and EF Core into the browser bundle (OQ-03).
- Other Blazor hosting models were compared in OQ-02; the reason for not choosing them: reason not recorded.

## Consequences
- One backend image serves API and UI; no cross-origin setup.
- A change of the UI language reloads the page. The URL keeps the reading context, so nothing is lost.
- The same contract types exist in two assemblies. The Api refers to Web under the alias `web` for this reason.
- Localized religious texts and catalogue data are not UI resources; they come from the database.
