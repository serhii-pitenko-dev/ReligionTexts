# ReligionTexts — Frontend

`ReligionTexts.Web` is the Blazor WebAssembly UI of ReligionTexts, the fifth of the five production projects (D-085). It is a standalone WebAssembly app that the Api serves from the same origin (blueprint §4–§5) and that calls the Api over HTTP under `/api`. It references no backend project.

> **Status (2026-10-23):** M04 implementation blueprint **step 1 of 8**: the project exists and builds. It contains only the template shell (router, empty layout, empty home page). MudBlazor and localization packages are referenced but not yet configured. Theme, layout, localization (en/uk/ru), pages and the API client come in blueprint step 7.

## Project

| | |
|---|---|
| SDK | `Microsoft.NET.Sdk.BlazorWebAssembly`, `net10.0` (from the root `Directory.Build.props`) |
| Project references | none (D-087; contracts will be linked source files from `backend/ReligionTexts.Application/Contracts`, blueprint §6) |
| Served by | `ReligionTexts.Api`, which references this project for its static files only |

### Pinned package versions (root `Directory.Packages.props`)

| Package | Version | Purpose |
|---|---|---|
| Microsoft.AspNetCore.Components.WebAssembly | 10.0.13 | Blazor WebAssembly runtime |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 10.0.13 | `dotnet run` of the frontend alone (private asset; from the template) |
| MudBlazor | 9.11.0 (MIT) | Component library (D-008) |
| Microsoft.Extensions.Localization | 10.0.13 | `IStringLocalizer` with `.resx` resources |

The SDK also adds implicit packages at its own bundled version (10.0.10 with SDK 10.0.302): `Microsoft.NET.Sdk.WebAssembly.Pack`, `Microsoft.AspNetCore.App.Internal.Assets` and `Microsoft.NET.ILLink.Tasks`. The app was checked to boot with this combination.

## Commands

Run from the repository root.

```powershell
dotnet build frontend/ReligionTexts.Web
dotnet run --project frontend/ReligionTexts.Web --launch-profile http   # http://localhost:5226 (frontend only, no API)
```

Normally the app is opened through the Api, which serves it (blueprint step 7).

## Known template leftovers (replaced in step 7)

The template shell still has English-only text: the error bar in `wwwroot/index.html` and `Pages/NotFound.razor`. Step 7 replaces them with localized resources so that no hardcoded UI strings remain (D-055, L10N-14).

## Further reading

- [UI_UX_GUIDELINES](../docs/UI_UX_GUIDELINES.md): Modern Academic design, layouts, localization UX
- [M04_IMPLEMENTATION_BLUEPRINT §5, §6, §10](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): hosting, contracts, the reader slice
- [DECISIONS](../docs/DECISIONS.md): D-008, D-010, D-041, D-042, D-055
