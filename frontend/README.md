# Frontend

`ReligiousTexts.Web`: standalone Blazor WebAssembly with MudBlazor, served by the Api, which it calls under `/api`. Rules: [.claude/rules/frontend.md](../.claude/rules/frontend.md). Design: [UI_UX_GUIDELINES](../docs/UI_UX_GUIDELINES.md). Words: [TERMINOLOGY](../docs/TERMINOLOGY.md).

Every behaviour with its history and checks is in the [archived page](../docs/history/frontend-README.md), state of 2026-12-24; code and this page win.

## Commands

```powershell
dotnet build frontend/ReligiousTexts.Web
dotnet run --project frontend/ReligiousTexts.Web --launch-profile http   # http://localhost:5226, no API: shows the error state
```

Packages: Blazor WebAssembly 10.0.16, MudBlazor 9.11.0, `Microsoft.Extensions.Localization` 10.0.16, all in `Directory.Packages.props`.

## Structure

| Path | Content |
|---|---|
| `Theme/AppTheme.cs` | The one theme; the only source of colours |
| `Layout/` | `MainLayout` (app bar, search field, language, theme, notices), `MainNavigation` (menu and traditions; in the app bar from 1280 px, a second row below) |
| `Pages/` | See *Pages*. The seven `*Demo` pages have no route since M09; their code and samples stay until the owner decides |
| `Components/` | Shared parts: states, language badge, version cards, introductions, research sections, witness cards, similar passages |
| `Services/` | `ReaderApi` (the only API client), `Preferences`, `TraditionDirectory`, `ResearchData`, `VersionSelection`, `SearchFilter` |
| `Traditions/`, `Collections/` | Presentation only: symbols, order, addresses. All data comes from the API |
| `Demonstration/`, `wwwroot/demo/` | Providers and byte-identical samples; manifests in `docs/demo-samples/` |
| `Resources/` | Twelve sets of `.resx` in en, uk and ru |
| `Localization/` | Plural forms (en: One, Other; uk and ru: One, Few, Many) and the strings of MudBlazor |
| `wwwroot/fonts/` | Self-hosted OFL fonts, unchanged: [docs/fonts](../docs/fonts/README.md) |
| `wwwroot/js/` | Only what Blazor cannot do: settings before the start, focus, passage keys, research sheet, popovers |

## Pages

| Address | Page |
|---|---|
| `/` | Traditions as equal cards |
| `/traditions/{key}`, `/collections`, `/collections/{key}`, `/library` | Catalogue |
| `/works/{work}/read` | Opens the version chosen for the preferred language |
| `/read/{version}/{chapter}?page=n&passage={key}` | Reader with the research panel |
| `/witnesses/{key}`, `/witnesses/{key}/{work}/{chapter}` | A witness and its transcription |
| `/search?mode=reference\|exact\|phrase\|fulltext&q=…` | Search |
| `/settings` | Languages, theme, text size |

## Behaviour to keep

- **State in the address.** Chapter, page, passage, mode and filters are in the URL, so reload and Back work. A selected passage replaces the history entry, a new page or chapter adds one.
- **Two languages.** The UI language is stored in `rt.ui-culture`; changing it reloads the same address. The preferred language of texts is in `rt.content-language` (`follow` or a tag) and only Settings writes it. Order for opening a work: preferred, English, first by tag and key. A `/read/…` address never opens another version.
- **Fallback is visible:** a notice for the text, a badge for a name in another language.
- **Theme and size:** `rt.theme` (`light`, `dark`, `system`) and `rt.reader.font-size` (16, 18, 20, 22, 24, 28 px), applied before the first paint. Without storage a choice lasts for the session and the page says so.
- **States.** Loading, empty, error and not found are different. A failed request is never shown as an empty list. Late answers for an earlier passage are not shown for the current one.
- **Introductions.** A reviewed text comes from the API with its review. The UI draft is shown only when the API says that none exists, never after a failed request.
- **Research panel.** Beside the text from 1280 px, below that a modal sheet. Sections: original text, translations, textual witnesses, parallels. Each says what this copy does not have.
- **Keyboard.** Focus goes to the heading after navigation. In the text, arrow keys, Home and End move the selection, Enter and Space select. In selects the arrows only highlight. Escape closes and returns focus.
- **Accessibility.** Targets of at least 44 px, focus rings, `lang` and `dir` on every text, no meaning by colour alone, no motion with reduced motion.

## Known gaps

- Not checked: screen readers, real devices, browsers other than Chrome. All limits: [releases.md §5](../docs/releases.md#5-known-limits-of-the-interface).
- Borders of cards measure 1.23:1 (light) and 1.52:1 (dark). The cards are identified by their text.
- Workarounds for MudBlazor 9.11, to check at an update:
  - Escape on a menu trigger is handled in `MainLayout`.
  - Two language buttons (phone, wide) instead of a custom activator; that nested a button in a button.
  - *About this text* is a native `<details>`; the expansion panel has no button role.
  - The navigation is no `MudDrawer`: closed, that one stays in the tab order.
  - Focus rings of radio buttons and selects, the current page of the pagination and the stacking of theme options come from own CSS.
  - After a page change the reader moves the focus, because the pagination replaces its buttons.
  - Only the pagination strings of MudBlazor are translated.
  - axe `region` on popovers and the unnamed popup list cannot be fixed from outside.
- The wording in Ukrainian and Russian has had no native speaker's review (L10N-15, [OQ-39](../docs/OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology)).
- UI choices of M05 are delegated defaults, not decisions: [DECISIONS §2.2](../docs/DECISIONS.md#22-delegated-defaults-not-owner-decisions).
- There is no favicon.
