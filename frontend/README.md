> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Earlier pending-review wording below is historical and superseded by [Final review](../docs/M05_FINAL_REVIEW.md). Limits and owner exclusions remain explicit.

# ReligionTexts — Frontend

`ReligionTexts.Web` is the Blazor WebAssembly UI of ReligionTexts, the fifth of the five production projects (D-085). It is a standalone WebAssembly app that the Api serves from the same origin (blueprint §4–§5) and that calls the Api over HTTP under `/api`. It references no backend project.

**Where the history is.** This page describes the frontend as built. Blueprint step 7 built it for the real-text slice (OD-RT, D-102), and M05 extended it. How each part was built and reviewed is recorded in [M05_PROGRESS](../docs/M05_PROGRESS.md): the three stages of run 20261026-002 in [§1](../docs/M05_PROGRESS.md#1-staged-plan-bridge-run-20261026-002), the tasks of run 20261027-001 in [§1.1](../docs/M05_PROGRESS.md#11-run-20261027-001-completing-m05-in-small-reviewed-steps), and each task's details in §2. The current project state is in [STATUS](../docs/STATUS.md).

The app has:
- the MudBlazor theme: light, dark, or the system setting;
- the navigation panel (Home, the traditions of the catalogue API, Library): docked from 1280 px, a rail in the reader, and below 1280 px a drawer opened from the app bar's menu button;
- the app bar with the language menu, theme toggle and Settings link;
- the Settings page (`/settings`): interface language, preferred language of texts, theme and reading text size;
- the home page (`/`): the traditions of the catalogue API (today Buddhism and Christianity) as equal cards, with a short static *About ReligionTexts* note to their right from 1280 px;
- tradition pages (`/traditions/{key}`, today `buddhism` and `christianity`) with a *Historical timeline* area (no dating data in this copy, so it shows that state) and the works the catalogue API associates with the tradition, each with a *Read this work* entry and its explicit version cards;
- the work entry (`/works/{work}/read`), which opens the version chosen for the preferred language of texts;
- the Library page (`/library`, moved from `/`);
- the Reader (`/read/{textVersion}/{chapter}?page=n&passage={segment key}`) with the breadcrumb, chapter navigation, paging, passage selection, the text size control, "About this text" and the research panel with its four sections;
- seven isolated demonstrations, labelled *Demonstration data* and reached only from *Settings › Demonstrations*: the fragmentary Greek transcription, the Coptic, Classical Chinese and pointed Hebrew specimens, one Gospel parallel, one witness and a one-entry timeline;
- loading, empty, error and not-found states.

All UI strings are in en/uk/ru. It runs inside the Api at <http://127.0.0.1:8080>. It was checked in Chrome on Windows 11, live and headless, at desktop and emulated phone widths ([blueprint §14.5, §14.7, §14.7a](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md#145-web); M05: [M05_PROGRESS §5](../docs/M05_PROGRESS.md#5-verification-evidence) and the [final review](../docs/M05_FINAL_REVIEW.md)). No real device or other browser was tested; see [Known gaps](#known-gaps).

## Project

| | |
|---|---|
| SDK | `Microsoft.NET.Sdk.BlazorWebAssembly`, `net10.0` (from the root `Directory.Build.props`) |
| Project references | none (D-087). The contracts are linked source files from `backend/ReligionTexts.Application/Contracts` (blueprint §6) |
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

Normally the app is opened through the Api, which serves it: `docker compose up -d` in `backend/`, then <http://127.0.0.1:8080>. The frontend alone has no API, so it shows the error state.

## Structure

| Path | Content |
|---|---|
| `Theme/AppTheme.cs` | The one MudBlazor theme (D-010 light palette, UI_UX_GUIDELINES dark palette, typography). Components use no other colours |
| `Layout/MainLayout.razor` | App bar (menu button below 1280 px, wordmark, language menu with English, Українська and Русский, theme toggle, and the Settings icon link from 600 px). The navigation panel (docked, rail or temporary drawer, §7, §14) with its backdrop. Also the skip link, the "language not saved" notice, the private-use footer and the localized error bar |
| `Pages/` | `Home` (tradition cards, `/`), `Tradition` (`/traditions/{key}`), `Collections` (`/collections`) and `Collection` (`/collections/{key}`) (M07-B), `Library` (`/library`), `ReadWork` (`/works/{work}/read`, the work entry), `Reader`, `Settings` (`/settings`), `FragmentaryDemo` (`/demo/fragmentary-transcription`), `CopticDemo` (`/demo/coptic-script`), `ClassicalChineseDemo` (`/demo/classical-chinese`), `HebrewDemo` (`/demo/hebrew`) `GospelParallelDemo` (`/demo/gospel-parallel`), `WitnessDemo` (`/demo/witness-attestation`) and `TimelineDemo` (`/demo/timeline`), the isolated demonstrations, `NotFound` |
| `Traditions/TraditionPresentation.cs` | **Presentation only** (M07-A): the symbol for a tradition key (`buddhism` → dharma wheel, `christianity` → cross; any other key gets no symbol), the display order (localized name, then key) and the page URL. The traditions, their names and the works they list come from the catalogue API; the client holds no list of traditions and no mapping of works. It replaced `TraditionCatalog.cs`, the temporary mapping of [M05_PROGRESS §2.1](../docs/M05_PROGRESS.md#21-temporary-presentation-mapping) |
| `Collections/CollectionPresentation.cs` | **Presentation only** (M07-B): the collection page URL and the API's `contents` values. Collections, their names, members and order come from `GET /api/collections` and `GET /api/collections/{key}` |
| `Components/` | `StatePanel` (loading, empty, error, not found), `LanguageBadge`, `WorkTitleNotes` (the editorial marker and the fallback language under a work title), `AboutText` (work title origin, provenance, source terms and the authorizations of this copy), `TextVersionCard` (one catalogue version; used by the library and the tradition pages), `TraditionSymbol` (local SVG line symbols), `EditorialDraftLabel`, `EditorialReviewedText` (a reviewed editorial text with its review, AI note, language and sources; M07-F), `TraditionIntroduction` (a tradition's introduction on the home cards and the tradition page from the description API: loading, reviewed, labelled draft or error with retry; run 20261115-001), `DemonstrationLabel` (marks demonstration data, INT-03), `HeadingFocus` (focus on the page heading after navigation, also when it renders later; replaces `FocusOnNavigate`), `ResearchPanel` (the selected passage's reference, version and exact text, or why there is none, then the Original text, Translations, Witnesses and Parallels sections, each a `ResearchSection`), `TranscriptionNotes` and `TranscriptionLegend` (the notes and legend of a fragmentary transcription, shared by the transcription and Witnesses demonstrations) |
| `Demonstration/` | The isolated fragmentary-transcription demonstration (task 011): `FragmentaryDemoSampleProvider` (reads only the static sample and checks its SHA-256; never the API), `FragmentaryTranscription` (a strict parser for exactly the markup of that record; anything else is refused), `TranscriptionView` (renders the nodes as text in a render tree, with signs hidden from screen readers and labels in the interface language). Limits: [the manifest §6](../docs/demo-samples/fragmentary-greek/MANIFEST.md#6-keeping-the-demonstration-separate-from-real-data). The isolated Coptic script specimen (task 014): `CopticDemoSampleProvider` (the same SHA-256 check before extraction) and `CopticSpecimen` (a strict parser for lines 8–10 of that record that reads text nodes only; anything else is refused). Limits: [its manifest §10](../docs/demo-samples/coptic/MANIFEST.md#10-implementation-task-014-accepted). The isolated Classical Chinese specimen (task 018, accepted): `ClassicalChineseDemoSampleProvider` (the same SHA-256 check before extraction) and `ClassicalChineseSpecimen` (a strict parser for that record's shape, heading and text only, CJK Unified Ideographs only; anything else is refused). Limits: [its manifest §11](../docs/demo-samples/classical-chinese/MANIFEST.md#11-the-specimen-task-018-accepted). The isolated pointed Hebrew specimen (task 022, accepted): `HebrewDemoSampleProvider` (the same SHA-256 check, then strict UTF-8) and `HebrewSpecimen` (a strict parser for that record's 46-line shape that keeps the heading and the eight lines as stored, with Hebrew letters and points, space, comma, full stop, hyphen-minus and en dash only; anything else is refused). Limits: [its manifest §11](../docs/demo-samples/hebrew/MANIFEST.md#11-the-specimen-task-022-accepted). The isolated Parallels demonstration (task 025, accepted): `GospelParallelDemoProvider`, a static record of one source-attested parallel, references and citation only, with no file and no API. The isolated Witnesses demonstration (task 027, accepted): `WitnessAttestation` (`HgvWitnessRecord`, the HGV wording verbatim, and `LineEvidence`, a line's status or breakdown read from its markup) and `TranscriptionIndex` (the note numbers and legend examples, shared with the transcription demonstration). The isolated timeline demonstration (task 029; made clearer in task 032): `TimelineDemoProvider`, a static record of HGV's dating of the same papyrus with the attribute values as written, and the axis window, with no file and no API; `HgvYear` reads HGV's signed years (no year 0) and converts them to astronomical years for the geometry only. Limits: [its manifest §6](../docs/demo-samples/timeline/MANIFEST.md#6-implementation-run-20261027-001-task-029) |
| `wwwroot/demo/` | Demonstration samples, byte-identical to their manifests' source copies, with line-ending conversion off (root `.gitattributes`). Not catalogue data |
| `wwwroot/fonts/` | Self-hosted OFL fonts, each the official release file unchanged, with its licence file beside it and line-ending conversion off (root `.gitattributes`). Source, version and SHA-256 per file: [docs/fonts/README.md](../docs/fonts/README.md). Today `noto-sans-coptic/` (Noto Sans Coptic 2.004, task 015), applied by `:lang(cop)`, `noto-serif-cjk-tc/` (Noto Serif CJK TC 2.003 Regular, 24.5 MB, task 019), applied by `:lang(lzh)`, and `noto-serif-hebrew/` (Noto Serif Hebrew 2.004 Regular, 77.5 KB, task 023), applied only to the Hebrew demonstration's specimen, all in `css/app.css`. The browser fetches each only for the text that uses it |
| `Resources/` | Eleven resource sets (`Shell`, `Home`, `Tradition`, `Collection` (M07-B), `Library`, `Reader`, `Settings`, `State`, `Shared`, `Demo`, `MudBlazor`), each in English (neutral), `uk` and `ru`. The `.resx` files are generated from a table, so keep the three languages in step. `MudBlazorText` uses MudBlazor's own key names. To add a UI language, follow the steps in the L10N-07 row of [M05_ACCEPTANCE_REPORT §3](../docs/M05_ACCEPTANCE_REPORT.md#3-the-requirements-m05-cites), including the plural rule |
| `Localization/PluralForms.cs` | CLDR plural keys for whole-number counts: `.One` and `.Other` for en, and `.One`, `.Few` and `.Many` for uk and ru. The plural resources follow this, so `SharedText` has `.Other` forms in English only (since 2026-11-09) |
| `Localization/MudBlazorLocalizer.cs` | Supplies MudBlazor's own interface strings (for example the pagination buttons' accessible names) from `MudBlazorText`, so they follow the UI language |
| `Services/` | `ReaderApi`, the typed API client with a source-generated JSON context for trimming. It returns these outcomes as results, not exceptions: no connection and HttpClient's timeout (100 s) are *unreachable*, and an error status or a success body that is not the expected JSON is a *failure*. Only the page's own cancellation (a route left or changed) is passed on as an exception, and the page drops that request without an error state. `Preferences` (a singleton): the culture, the theme, the preferred language of texts and the reading text size in `localStorage`, and the one state that the app bar, Settings, the work entry and the reader share. `VersionSelection`: the D-039 rule that chooses a version when a work is opened, and the reader URLs with the `auto` marker. `TraditionDirectory` (M07-A): the tradition list of `GET /api/traditions`, requested once per app load and shared by the navigation and the home page; a failed request, or one that threw, is not kept, so the next page or a Retry requests it again |
| `wwwroot/js/reader.js` | The reader's passage keys: while a passage has focus, ArrowUp/ArrowDown, Home and End move focus and the selection within the page, and Enter and Space select. No other key is handled, and nothing outside the reading area is affected. Also the research sheet (a native modal `<dialog>`): opening with focus on its heading, a close on the backdrop or on widening to 1280 px, Tab wrapping inside it (skipping the content of a closed `<details>`, task 027), and focus returned when it closes |
| `wwwroot/js/shell.js` | The shell's focus hooks: focus the page heading after navigation, or wait for it while focus has not moved; `focusAt` moves focus to an element and brings it into view (the demonstration's notes); while the drawer is open, close it when focus leaves it or the window widens to 1280 px. It cancels or intercepts no event |
| `wwwroot/js/preferences.js` | Applies the stored culture, theme and reading text size (`--rt-reading-size`) to `<html>` before the app starts, and keeps the preferred language of texts. It tolerates unavailable or corrupt storage, reports OS light/dark changes to `Preferences`, and returns focus to the language control after a language reload |

**Behaviour:**
- **Home and tradition pages (M05 stages 1–2; data from the catalogue API since M07-A):**
  - The home page shows one identical card per tradition of `GET /api/traditions` (today Buddhism and Christianity), ordered alphabetically by the localized name, then by key. That gives Buddhism, Christianity in all three languages. The order is a delegated default, not an owner decision ([DECISIONS §2.2](../docs/DECISIONS.md#22-delegated-defaults-not-owner-decisions)); OQ-23 stays open.
  - The name is the API's: in the UI language, else English, else the first recorded language. It carries its language in `lang`, and a name not in the UI language gets a language badge. While the list loads the page shows the loading state. A failed request shows an error with Retry, never an empty list. An empty list shows "No traditions are recorded in this copy yet."
  - Each card is one link named by the tradition. The link's overlay covers the card, so the whole card is clickable with one tab stop and no nested controls.
  - The introductions are **editorial drafts, not yet reviewed** (D-051), and are marked so. They stay UI resources (`Tradition.{key}.Intro`), shown only for a key that has one; the catalogue holds no description. They describe the approved collection scope (D-059), not the tradition itself. See [Editorial content](#editorial-content).
  - *2026-11-14 (M07-F, not deployed):* the tradition page also loads `GET /api/traditions/{key}/description` together with the tradition and waits for both, so the draft never flashes before a reviewed text. When the API returns a **reviewed** description, `EditorialReviewedText` shows it instead of the introduction: its paragraphs (with their `lang`), "Editorial text, reviewed on ‹date›", "Approval: ‹reference›", the AI note when it applies, a language badge when the text is not in the UI language (L10N-09), and its sources in order. The API never serves a draft, and today no text is reviewed, so the pages look as before ([backend/README](../backend/README.md#editorial-texts-of-traditions-m07-f)).
  - *2026-11-15 (run 20261115-001, not deployed):* the home page's cards and the tradition page show the introduction through one component, `TraditionIntroduction`, and both request the description route for every tradition (the home page once per card, after the tradition list). Four states:
    - while the request runs, a loading placeholder (`.rt-intro-loading`), never a text that could be replaced later;
    - a **reviewed** description: `EditorialReviewedText`, as above (the home card shows it in full);
    - the route answers `available: false`: the draft introduction of the UI resources with its draft label (and, on the tradition page, its basis), only for a key that has one;
    - the request **fails** (an error status, no connection, an unreadable answer): "The introduction could not be loaded" (or "…: the server did not answer"), the note that it is unknown whether a reviewed introduction exists, so no draft is shown in its place, and *Retry*. Neither the draft nor a reviewed text is shown, so an approved wording is never shown as unreviewed and a draft never stands in for an unknown answer.
    - *Retry* requests only that description again; on a home card it sits above the card's link overlay (`.rt-card-control`), so it does not open the tradition. A newer tradition list, a changed route or a left page cancels older requests. The tradition page still waits for both of its requests before it renders.
    - The three new strings `Editorial.Description.{Failed,Unreachable,Unknown}` are in en, uk and ru (`TraditionText`); like the other UI strings, the uk and ru wording has had no native speaker's review.
  - *2026-11-15 (run 20261115-002, not deployed):* the owner approved the six descriptions as written ([D-104](../docs/DECISIONS.md#d-104)). The backend's curated record now lists them as reviewed (candidate `verify-m07i-20261115`), so with that record the home cards and the tradition pages show them as **reviewed** texts through `EditorialReviewedText` instead of the labelled draft. The UI code is unchanged. Until a rollout, the live stack still shows the drafts. The `Tradition.{key}.Intro` resources keep the same wording and are shown only when the API answers `available: false`.
  - A tradition page loads `GET /api/traditions/{key}`. It lists only the works associated with the tradition that have a readable version, and only their readable versions. An unknown key (404), or a key the API refuses (400), shows the not-found state; any other failure shows an error with Retry, never "no texts". Under "Texts in this collection" it then shows one of two states:
    - empty: "No texts are available for reading in this collection.";
    - the works, each with its version cards and Read links, after a note that they are listed under this tradition by an editorial assignment of this project, not by the source.
  - Above the works, a *Historical timeline* section (H2, task 009, [M05_PROGRESS §2.10](../docs/M05_PROGRESS.md#210-tradition-timeline-area-no-dating-data-run-20261027-001-task-009)) shows the no-data state in the shared `StatePanel` (with its new optional `Detail` line). No API holds dating data, so it shows no axis, event, date or control. It explains that this concerns this copy only. When the collection has works here, a note says they are not placed on a timeline because they have no dating data.
  - Changing the route key cancels the pending request and clears the list, so no stale data appears.
  - Works that no tradition lists appear only in the library.
  - An unknown key shows a localized not-found state.
- **Collections (M07-B; implemented and verified in isolation on 2026-11-13, not deployed; *later on 2026-11-13* deployed to the local stack, run 20261113-002):**
  - `/collections` shows the tree of `GET /api/collections`: the top-level collections, each followed by its nested ones. Each shows its name (with a language badge when it is not in the UI language), and a caption with the count of readable works, plus *Partial selection* for a partial selection. The states are loading, empty ("No collections are recorded…"), and failure or unreachable with Retry.
  - `/collections/{key}` loads `GET /api/collections/{key}`:
    - a breadcrumb *Home › Collections › ancestors › name*;
    - the partial-selection note and the editorial note (listing is an organisation of this project and does not state canonical status);
    - the direct members in order: a child collection as a link, or a work with its label, its version cards and a *Read this work* link to `/works/{work}/read`;
    - *Also in the collections nested here*, the readable works of nested collections, each once with the collections that list it.

    Its states are loading, empty members, not found (404 or 400) and failure or unreachable with Retry. Changing the key cancels the pending request.
  - A work has no canonical parent collection: the reader's breadcrumb keeps *Home › tradition › work › chapter* and never shows a collection.
  - M07-C (reference schemes and segment locators) has no UI; the reader is unchanged.
- **Navigation:**
  - *2026-11-13 (M07-B):* the panel also lists *Collections* between the traditions and Library. It is current on `/collections` (`aria-current="page"`) and on a collection page (`aria-current="true"`).
  - The panel lists Home, Traditions and Library, plus Settings in the drawer below 600 px ([M05_PROGRESS §2.5](../docs/M05_PROGRESS.md#25-responsive-shell-home-areas-and-focus-after-navigation-run-20261027-001-task-004)). The traditions are those of `GET /api/traditions`, in the home page's order, each label marked with its name's language (M07-A). While they load, the group shows a loading placeholder. With none recorded it says "None in this copy". When the request fails it says "Could not load the traditions." with Retry. There is no built-in list to fall back on.
  - From 1280 px it is docked, 272 px wide. In the reader it is a 104 px rail by default, which a toggle widens for the visit. Below 1280 px it is a temporary drawer, hidden when closed.
  - Each destination is current on its own page. Library is also current in the reader (`aria-current="true"`).
  - The current item has `aria-current`, a bold weight, the Primary colour and a Primary bar.
- **Keyboard (checked in M05 stage 3):**
  - The skip link moves focus to the main content.
  - The language menus open with Enter or a click and close with one Escape, either way, returning focus to their button.
  - The navigation drawer moves focus to its first link when it opens. Escape, the backdrop or the menu button close it and return focus to the button. Tab out of either end closes it.
  - After navigation, the page heading gets focus. In the reader that happens once the heading has loaded, unless focus has moved in the meantime.
  - In the reader's chapter select, the arrow keys only highlight a chapter; Enter or a click opens it (`SelectionOnEnter`).
  - In the reader text, Tab reaches only the selected passage. From there, ArrowUp and ArrowDown, Home and End move the selection within the page, and Enter or Space selects the focused passage ([M05_PROGRESS §2.6](../docs/M05_PROGRESS.md#26-passage-selection-and-passage-links-run-20261027-001-task-005)).
  - From 1280 px the research panel is one Tab stop after the reader's controls; it never holds focus. Below 1280 px the bar's button opens the research sheet with focus on its heading; Tab stays inside, and Escape, *Close* or the backdrop close it and return focus to the button ([M05_PROGRESS §2.7](../docs/M05_PROGRESS.md#27-research-panel-container-and-the-selected-passages-context-run-20261027-001-task-006)).
  - "About this text" opens and closes with Enter or Space.
- **Focus in the reader's pages and in selects** (M05 tasks 039–041):
  - After a page change within a chapter (the page buttons, Back or Forward), focus that is in the page buttons, was dropped from them, or is on the page line goes to the page line ("Page 2 of 3", `#reader-page-line`, `tabindex="-1"`) at the start of the text. Tab continues from it to the selected passage. After a key, the view starts at the chapter heading (`scroll-margin-top` clears the fixed app bar); after a pointer, the page stays at its top. Focus anywhere else is left alone (`rtReader.focusPageLine` in `wwwroot/js/reader.js`; [M05_PROGRESS §2.37](../docs/M05_PROGRESS.md#237-focus-after-a-page-change-run-20261027-001-task-040), [§2.38](../docs/M05_PROGRESS.md#238-focus-in-view-after-a-page-change-run-20261027-001-task-041)).
  - A focused select shows the shared accent ring around its field. In an open select list, the keyboard position (`.mud-selected-item`) has an inset accent ring (at least 4.47:1) and the current value (`aria-selected="true"`) a leading marker with semibold text (`wwwroot/css/app.css`; [M05_PROGRESS §2.36](../docs/M05_PROGRESS.md#236-select-focus-and-list-marks-run-20261027-001-task-039)).
- **Language:**
  - On first visit the browser language is used when it is en, uk or ru; otherwise English. The detected value is not stored.
  - It can be changed in the app bar menu or on Settings. The choice is stored in `rt.ui-culture`.
  - Changing it reloads the same URL and replaces the history entry, so the chapter and page are kept and Back still works. Focus returns to the control that made the change.
  - In the Settings select, arrow keys only highlight; Enter or a click chooses.
  - If the browser cannot store the choice, nothing reloads. The app bar shows a notice, and Settings disables the select.
- **Theme:**
  - Stored in `rt.theme` as `light`, `dark` or `system`. With no stored choice, `system` applies.
  - Settings offers all three choices. While *Use system setting* is selected, OS or browser changes apply at once on every page.
  - The app bar toggle stores the opposite of the theme on screen as an explicit `light` or `dark`, which ends the system mode.
  - Values that are not recognized are ignored. Without storage, a choice lasts for the page session ([M05_PROGRESS §2.2](../docs/M05_PROGRESS.md#22-settings-interface-language-and-theme-run-20261027-001-task-001)).
- **Preferred language of texts** ([M05_PROGRESS §2.3](../docs/M05_PROGRESS.md#23-preferred-language-of-texts-and-opening-a-work-run-20261027-001-task-002)):
  - Stored in `rt.content-language` as `follow` (the default, *Same as interface language*) or a language tag. Only the Settings select writes it; an interface language change never does.
  - It is used only when a work is opened through `/works/{work}/read`: preferred language, else English, else the first version by (language tag, version key). Ties go by version key; the API has no curator default or completeness.
  - The chosen version opens as `/read/{version}/1?auto={tag}`. The reader keeps `auto` on its links and shows a fallback notice only after re-checking the choice against the current catalogue.
  - `/read/...` URLs never get another version. The reader only corrects them in place: it adds a missing chapter (1), and it moves a linked passage to its page (task 005).
- **Reading text size** ([M05_PROGRESS §2.4](../docs/M05_PROGRESS.md#24-reading-text-size-run-20261027-001-task-003)):
  - Six steps, 16 · 18 (default) · 20 · 22 · 24 · 28 px, stored in `rt.reader.font-size` as the number. Set with A− and A+ in the reader or in Settings; both show the same value.
  - `preferences.js` sets `--rt-reading-size` (in rem) on `<html>` before the first paint. Only `.rt-reading` and the research panel's excerpt use it, so the chrome keeps its sizes. No media query overrides it.
  - Invalid stored values count as no choice. Without storage, the size lasts for the session, and the reader and Settings say so.
- **Reader breadcrumb** (task 012, accepted, [M05_PROGRESS §2.13](../docs/M05_PROGRESS.md#213-reader-breadcrumb-run-20261027-001-task-012)):
  - *Home › Tradition › Work › Chapter* above the reader's H1. The tradition comes from the work's traditions in `GET /api/works/{work}` (M07-A), the work title from the version's catalogue metadata.
  - Home and the tradition are links. The work is text, because `/works/{work}/read` would choose another version. The chapter is the current page.
  - A work that the catalogue lists under no tradition, or under more than one, has no tradition item: none is inferred or chosen. While the work request runs, or when it fails, the item is left out and the text stays usable. A chapter that does not exist is left out. No breadcrumb while the version loads or is missing.
  - Every breadcrumb link, here, on the tradition pages and on the demonstrations, is a target of at least 44 × 44 px with its text centred (shared `.rt-breadcrumb a`, task 031, accepted, [M05_PROGRESS §2.29](../docs/M05_PROGRESS.md#229-breadcrumb-link-targets-run-20261027-001-task-031)). The separators and the current page stay plain text.
- **Passage selection** ([M05_PROGRESS §2.6](../docs/M05_PROGRESS.md#26-passage-selection-and-passage-links-run-20261027-001-task-005)):
  - A click, a tap or the keyboard selects a passage. The selected one has the highlight tint, a 3 px marker and `aria-current`; keyboard focus adds the accent ring.
  - With no passage named, the first passage of the page is selected.
  - The URL names the selected passage by its segment key: `?passage=John.6.65`. A selection replaces the history entry; a page or chapter change adds one.
  - A linked passage opens the page of its chapter that holds it. A passage that is not in the chapter is explained in a notice and dropped from the URL.
  - Links name a passage of one version only. Version-independent links come with work loci (M09).
- **Research panel** ([M05_PROGRESS §2.7](../docs/M05_PROGRESS.md#27-research-panel-container-and-the-selected-passages-context-run-20261027-001-task-006)):
  - It reads only `Reader.SelectedPassage` and shows the reference, the version (title, language, kind), the passage key and the exact text in its `lang`/`dir`, reading font and size. While a page loads, fails or has no passage it says so, and never keeps the previous passage.
  - From 1280 px: an `aside` beside the text, about 60/40, sticky below the app bar, announced politely when the selection changes. Below 1280 px: a bottom bar opens a modal sheet, from the right on tablets and full screen on phones. Selection never opens it.
  - Two collapsible sections follow the context (task 007, [M05_PROGRESS §2.8](../docs/M05_PROGRESS.md#28-research-panel-original-text-and-translations-run-20261027-001-task-007)): *Original text* and *Translations*. Each is an H3 with a disclosure button (`aria-expanded`, `aria-controls`) that names its state. The API has no alignment, so neither shows an aligned passage. *Translations* lists the other versions of the work from the catalogue (`GET /api/text-versions`, one request per version, shared with the automatic-choice check), with links to their beginning. The open or closed state is held by the reader for the visit, so the panel and the sheet agree; it is not stored.
  - *Witnesses* and *Parallels* follow (task 008, [M05_PROGRESS §2.9](../docs/M05_PROGRESS.md#29-research-panel-witnesses-and-parallels-run-20261027-001-task-008)). This copy holds no witness, attestation or source-attested parallel data and no endpoint serves any, so both state that, make no request and offer no action. All four sections use `Components/ResearchSection.razor`; the reader holds one set of closed sections.
  - Fragmentary markings are not shown in the panel or the reader; their isolated demonstration is below. The panel shows no text of another version, so nothing new is exported.
- **Accessible names and landmarks** ([M05_PROGRESS §2.32](../docs/M05_PROGRESS.md#232-keyboard-reachable-raw-xml-and-the-compact-language-buttons-name-run-20261027-001-task-034), [§2.33](../docs/M05_PROGRESS.md#233-the-readers-verse-numbers-and-chapter-navigations-run-20261027-001-task-035), [§2.34](../docs/M05_PROGRESS.md#234-the-footer-landmark-and-the-language-chip-run-20261027-001-task-036)):
  - The fragmentary demonstration's raw XML (`FragmentaryDemo.razor`) is a focusable region named by its summary, so the keyboard reaches it.
  - The compact language button's name starts with the code it shows (`Shell.Language.CompactLabel` in `MainLayout.razor`).
  - A verse number is read from visually hidden "Verse N" text (`rt-visually-hidden`), with the visible digits `aria-hidden`, instead of an `aria-label` on a generic span. The bottom chapter navigation has its own name (`Reader.ChapterNavigationAfter` in `Reader.razor`).
  - The shell notice is in a `footer`, the page's one contentinfo landmark (`MainLayout.razor`). The language chip (`LanguageBadge.razor`) has no `aria-label`, which was redundant.
- **Touch targets** (UI_UX_GUIDELINES §14; [M05_PROGRESS §2.40](../docs/M05_PROGRESS.md#240-touch-targets-of-44-px-run-20261027-001-task-043), [§2.41](../docs/M05_PROGRESS.md#241-short-passages-and-note-markers-run-20261027-001-task-045)):
  - At least 44 px: the wordmark and MudBlazor's ordinary buttons, including the language button and the button links (`wwwroot/css/app.css`); the chapter selector, its list items and the page buttons (`Pages/Reader.razor`); the action link of the empty, error and not-found states (`Components/StatePanel.razor`). The breadcrumb links are described under *Reader breadcrumb*.
  - A reader passage that fits on one line is a target of at least 44 px high, with its text centred.
  - The fragmentary transcription's lines have an even gap, and the witness demonstration's selectable lines are spaced, so that the note markers' 44 px hit areas do not overlap.
- **The reader on phones,** below 600 px ([M05_PROGRESS §2.42](../docs/M05_PROGRESS.md#242-the-readers-start-on-phones-run-20261027-001-task-046)):
  - A chapter or page opened at its start shows its text in the first screen (`Pages/Reader.razor`, `wwwroot/css/app.css`). The work entry with a fallback notice still starts its text below the first screen on 640 px high phones, an accepted context-first exception.
  - The top chapter navigation fits one line: arrow buttons that keep their names, and the chapter list. The chapter heading and the page line share a line, and the gaps are smaller.
  - The private-copy notice is left to *About this text*, which lists the uses authorized for this copy. The fallback notice keeps its whole text in smaller type.
  - From 600 px nothing changes.
- **Motion and popups** ([M05_PROGRESS §2.43](../docs/M05_PROGRESS.md#243-transitions-and-presses-outside-the-menus-run-20261027-001-task-047), [§2.44](../docs/M05_PROGRESS.md#244-the-tap-that-closes-the-chapter-list-run-20261027-001-task-048)):
  - The drawer, the content shift and the menus' and select lists' fade take 150 ms; with reduced motion nothing slides or fades (`Program.cs`, `wwwroot/css/app.css`).
  - The language menus and the chapter list are modal: a press outside only closes them (`Layout/MainLayout.razor`, `Pages/Reader.razor`). The chapter list opens under its field, so it stays within a phone's width.
  - The tap that closes the open chapter list does not select a passage, open the research sheet or reopen the list. `wwwroot/js/reader.js` drops only that press's mouse events and click; the next tap, scrolling and the keys work as before. Real devices and assistive-technology activation are unverified.
- **Fragmentary-transcription demonstration** (task 011, accepted, [M05_PROGRESS §2.12](../docs/M05_PROGRESS.md#212-fragmentary-transcription-demonstration-one-isolated-greek-sample-run-20261027-001-task-011)):
  - Reached only from *Settings › Demonstrations*, with a link back. It is labelled *Demonstration data* and is not linked from the library, the tradition pages, the reader or its panel.
  - It shows the six lines of P.Cair. Zen. 3 59450 (DDbDP, CC BY 3.0) with `lang="grc"`, at the reading size. Each marking has its own sign (never colour alone) and a screen-reader label in the interface language.
  - A correction or a regularized spelling shows one reading in the line. Its numbered note gives both readings; the marker is a button that moves focus to the note, and the note leads back.
  - If the file is not byte-identical to the reviewed record, or holds markup the parser does not know, the page shows an error instead of the text.
- **Coptic script specimen** (task 014, accepted, [M05_PROGRESS §2.15](../docs/M05_PROGRESS.md#215-coptic-script-specimen-run-20261027-001-task-014); its font, task 015, accepted, §2.16):
  - Reached only from *Settings › Demonstrations*, beside the Greek demonstration, with a link back. It is labelled *Demonstration data*. It is not linked from the library, the tradition pages, the reader or its panel.
  - It shows lines 8–10 of CPR 4 16 (Coptic SCRIPTORIUM, CC BY 4.0, based on DDbDP, CC BY 3.0) at the reading size.
    - Each line is one plain text node with `lang="cop" dir="ltr"`, so no element, font or style boundary falls inside a combining sequence.
    - The line numbers and labels are outside it.
    - No letter or word spacing, justification or break inside a bound group is applied.
  - `:lang(cop)` uses `--rt-font-coptic`: `"RT Noto Sans Coptic", "Sans Serif Collection", sans-serif`.
    - The first is the self-hosted Noto Sans Coptic 2.004 (`wwwroot/fonts/`), with no `local()` source. Its marks were checked on pixels in Chrome on Windows 11 only.
    - The installed fonts after it are used only if the file cannot be loaded.
    - The page names the font, its version and licence, links `OFL.txt`, and says what a detached mark means.
  - On a column narrower than 13 times the text size, the line number moves above its line, so a bound group never breaks and nothing scrolls sideways.
  - If the file is not byte-identical to the reviewed record, the page shows an error instead of the text.
- **Classical Chinese script specimen** (task 018, accepted, [M05_PROGRESS §2.18](../docs/M05_PROGRESS.md#218-classical-chinese-script-specimen-run-20261027-001-task-018); its font, task 019, accepted with explicit size and platform limits, [§2.19](../docs/M05_PROGRESS.md#219-classical-chinese-serif-font-run-20261027-001-task-019)):
  - Reached only from *Settings › Demonstrations*, after the Coptic one, with a link back. It is labelled *Demonstration data*. It is not linked from the library, the tradition pages, the reader or its panel.
  - It shows the heading and the 168-character text of one validated Chinese Wikisource page (revision 2125439, CC BY-SA 3.0 as originally granted) at the reading size.
    - Each is one plain text node with `lang="lzh-Hant" dir="ltr" translate="no"`, set horizontally.
    - Lines break between ideographs where the width requires. No punctuation, spacing or line division is added.
  - `:lang(lzh)` uses `--rt-font-han-traditional`: `"RT Noto Serif CJK TC", serif`.
    - The first is the self-hosted Noto Serif CJK TC 2.003 Regular (`wwwroot/fonts/noto-serif-cjk-tc/`, OFL 1.1), with no `local()` source. It is 24.5 MB, and the browser fetches it only for text marked `lang="lzh…"`, today only on this page.
    - The page's note names the font, links to its licence, and says it was checked in Chrome on Windows 11 only.
  - If the file is not byte-identical to the reviewed record, or not in that record's exact shape, the page shows an error instead of the text. The unchanged file is offered as a download.
- **Pointed Hebrew script specimen** (task 022, accepted, [M05_PROGRESS §2.21](../docs/M05_PROGRESS.md#221-rtl-script-specimen-pointed-hebrew-run-20261027-001-task-022); its font, task 023, accepted, [§2.22](../docs/M05_PROGRESS.md#222-pointed-hebrew-serif-font-run-20261027-001-task-023)):
  - Reached only from *Settings › Demonstrations*, after the Classical Chinese one, with a link back. It is labelled *Demonstration data*. It is not linked from the library, the tradition pages, the reader or its panel.
  - It shows the heading and the eight lines, in two stanzas, of one short poem from Project Ben-Yehuda's public-domain dump (release `2026-03`), at the reading size.
    - The specimen is `lang="he" dir="rtl" translate="no"` inside the LTR page. The heading and each line are one plain text node, exactly as stored: the combining marks keep the file's order, and nothing is normalized.
    - The line numbers are the page's labels, in the interface language, on the start (right) side. Hebrew quoted in interface lines is isolated in `<bdi>`.
  - The rights are given as the publisher's statement, quoted from the release's licence file, with the credit it requests.
  - `.rt-he-heading` and `.rt-he-text` use `--rt-font-hebrew`: `"RT Noto Serif Hebrew", serif`. There is no general `:lang(he)` rule, so Hebrew quoted in interface lines keeps the UI font.
    - The first is the self-hosted Noto Serif Hebrew 2.004 Regular (`wwwroot/fonts/noto-serif-hebrew/`, OFL 1.1), with no `local()` source. It is 77.5 KB, and only this page fetches it.
    - The page's note names the font, gives its copyright notice, links to its licence, and says it was checked in Chrome on Windows 11 only.
  - If the file is not byte-identical to the reviewed record, the page shows an error instead of the text. The unchanged file is offered as a download.
- **Parallels demonstration** (task 025, accepted, [M05_PROGRESS §2.24](../docs/M05_PROGRESS.md#224-parallels-demonstration-one-source-attested-gospel-parallel-run-20261027-001-task-025)):
  - Reached only from *Settings › Demonstrations*, after the Hebrew one, and labelled *Demonstration data*. The reader's own Parallels section is unchanged.
  - It shows the research panel's Parallels section (UI_UX_GUIDELINES §12.8) for the selected John 6:1–13, with one item, Mark 6:30–44: work, reference, tradition, a no-local-version language state, the neutral relationship and the citation of A. T. Robertson's *Harmony of the Gospels* (1922), §72, with an external link to that section.
  - John links to the real reader at `John.6.1`, the range's first verse. Mark has no reader link, only a statement that it is not in this copy. There is no *Compare*, AI label or score, and no Gospel text.
- **Witnesses demonstration** (task 027, accepted, [M05_PROGRESS §2.26](../docs/M05_PROGRESS.md#226-witnesses-demonstration-one-witness-of-its-own-text-run-20261027-001-task-027)):
  - Reached only from *Settings › Demonstrations*, after the Parallels one, and labelled *Demonstration data*. The reader's own Witnesses section is unchanged.
  - The accepted Greek transcription in the reader's layout, with selectable edition lines. The research panel sits beside it from 1280 px; below that, the reader's sheet opens from a bar.
  - The Witnesses section (UI_UX_GUIDELINES §12.7) shows one witness, the papyrus itself:
    - its designation, HGV's description and HGV's dating;
    - the source-reported status at the selected line, or a breakdown for lines 4 and 5;
    - the reading at that line.

    Its actions are *Open transcription*, *Witness details* and the papyri.info record.
- **Timeline demonstration** (task 029, [M05_PROGRESS §2.28](../docs/M05_PROGRESS.md#228-timeline-demonstration-one-dated-papyrus-run-20261027-001-task-029); made clearer in task 032, [§2.30](../docs/M05_PROGRESS.md#230-timeline-clarity-run-20261027-001-task-032)):
  - Reached only from *Settings › Demonstrations*, at `/demo/timeline`, and labelled *Demonstration data*. The tradition pages keep their no-data timeline state.
  - One entry, HGV's dating of the same papyrus, P.Cair. Zen. 3 59450: the phrase "Mitte III v.Chr." first, then HGV's recorded bounds as an approximate band (275–226 BCE) on a linear axis, with a legend, keyboard-operable details and an always-visible table. HGV's signed years are historical numbering with no year 0 (`-0275` = 275 BCE; [manifest](../docs/demo-samples/timeline/MANIFEST.md)).
  - The caption and About text name the axis window by its edge ticks, and the band's ends are labelled with the recorded years at their caps. The drawing inside the named image is hidden from assistive technology, and era abbreviations use no-break spaces.
  - The papyrus is not assigned to a tradition in this library, so this is not tradition chronology.
- **Text versus interface language:**
  - Text is shown in its own language, with `lang` and `dir` set on its container.
  - The interface language never changes the text.
  - Work titles fall back with a visible language note.
  - A title whose origin is `Editorial` shows "Editorial title, not from the source" under it, in the library, on tradition pages and in the reader. "About this text" explains the origin. Source-provided titles carry no marker there; About says "As given in the source".
  - The dataset title, which mixes languages, is marked `lang=""` in `Components/AboutText.razor` and in the dormant fallback of `TextVersionCard.razor` (B1, corrected in task 053; [ACCEPTANCE_REPORT §4](../docs/M05_ACCEPTANCE_REPORT.md#4-items-assessed-against-their-own-criteria)).
- **Rights wording:**
  - The reader notice says only how this copy is set up ("This local copy is set up for private reading.").
  - "About this text" lists the source's terms as published, then the uses authorized and not authorized *in this copy*. A note explains that "not authorized" means not enabled here, not forbidden by the source.

## Editorial content

- **Tradition introductions** (`Tradition.{buddhism,christianity}.Intro`, in en, uk and ru) are editorial drafts, not yet reviewed. Claude drafted and translated them on 2026-10-26 (AI-assisted). No definition source that could be verified for both traditions was found, so they restate the approved Phase 1 collection scope (D-059): they describe the planned collection, not the tradition. The UI marks them "Editorial draft, not yet reviewed". The owner's approval of their sources and text is pending (D-051), and the uk and ru wording needs a native-speaker review (L10N-15). Basis and sources: [M05_PROGRESS §3](../docs/M05_PROGRESS.md#3-editorial-introductions-basis-and-sources-lib-19). *2026-11-15:* the owner approved the same wording, recorded as the six backend descriptions r1 ([D-104](../docs/DECISIONS.md#d-104)); the resources themselves stay the fallback shown, labelled as a draft, only when the API has no reviewed text. D-104 is the owner's own review, not a native-speaker review of uk and ru.
- **Editorial work titles** are marked "Editorial title, not from the source"; see *Text versus interface language* above.
- **Tradition names and work assignments** (M07-A) come from the catalogue API, recorded by the project with the owner's approval of 2026-11-09 (origin `Editorial`; see [backend README](../backend/README.md)). The tradition page says once that its works are listed by an editorial assignment of this project, not by the source. The uk and ru names were not reviewed by a native speaker (L10N-15).

## Known gaps

- **Not checked:** browsers other than Chrome, and real devices. Everything was checked in Chrome on Windows 11, live and headless, at desktop and emulated phone widths, a stated platform limit of M05 ([ACCEPTANCE_REPORT §5, D5](../docs/M05_ACCEPTANCE_REPORT.md#5-scope-questions-as-accepted-by-the-review-of-task-052)). Screen readers (NVDA or others): the owner excluded screen-reader validation from M05 on 2026-11-01, so it is neither tested nor passed.
- **Automated scan:** axe-core 4.14.0 ran 158 scans in M05 (task 033), as an external tool kept outside the project ([M05_PROGRESS §2.31](../docs/M05_PROGRESS.md#231-automated-accessibility-scan-run-20261027-001-task-033)). It is not a dependency of the app: no project or package file references it, and it is not added. Colour contrast was measured in M05 stage 3, and again in the keyboard and contrast audit; see [M05_PROGRESS §5](../docs/M05_PROGRESS.md#5-verification-evidence) and [§2.35](../docs/M05_PROGRESS.md#235-keyboard-focus-contrast-and-journeys-audit-run-20261027-001-tasks-037-and-038).
- **Borders below 3:1:** card and "About this text" borders measure 1.23:1 (light) and 1.52:1 (dark) against the page. The components are identified by their text, so WCAG 1.4.11 does not require these borders to reach 3:1.
- **MudBlazor workarounds (M05 stage 3), to recheck when MudBlazor is upgraded:**
  - Menus: Escape on a trigger is handled in `MainLayout`, because MudBlazor 9.11 does not handle it there.
  - Language selector: two built-in menu buttons, one for phones and one for wider screens, rather than a custom activator. MudBlazor's custom activator nested a button inside a button.
  - "About this text" is a native `<details>`, because MudExpansionPanel's header has no button role or expanded state.
  - The current page in the reader's pagination is filled by CSS (`.rt-pagination`).
  - Settings (run 20261027-001): the focus ring of a radio option is drawn on its round button, because MudRadio's native input is invisible. The vertical stacking of the theme options overrides MudBlazor's row layout for radio groups.
  - MudBlazor's own strings come from the `MudBlazorText` resources through `Localization/MudBlazorLocalizer.cs`. Only the pagination keys are translated; any other MudBlazor string would fall back to English (none is shown at present).
  - Selects (task 039): the accent focus ring is drawn around a focused MudSelect's field, because MudBlazor removes the outline of its input.
  - Pagination (tasks 040–041): MudPagination keeps its buttons while the page changes. It replaces the current page's button and disables Previous or Next at the ends, which drops focus. So the reader moves focus to the page line after a page change (see *Focus in the reader's pages and in selects*).
- **The navigation panel is not a MudDrawer.** It is a CSS-switched `<nav>` with a backdrop, because of how MudBlazor 9.11's drawer behaves (from its source; see M05_PROGRESS §2.5). When closed, that drawer is moved off-screen but stays in the tab order. It does not move focus or handle Escape, and its mini variant keeps a rail on phones. Recheck when MudBlazor is upgraded.
- **Advisory accessibility notes,** accepted by the M05 review as advisory, not on screen-reader validation ([ACCEPTANCE_REPORT §4](../docs/M05_ACCEPTANCE_REPORT.md#4-items-assessed-against-their-own-criteria)):
  - V3b: axe's `region` rule, a best-practice rule, flags the open language menu and select lists, which MudBlazor renders at the end of `body`, outside the page landmarks.
  - The open listbox of the three selects has no name (`listbox ""`). Focus stays on the named combobox, and MudSelect 9.11 offers no parameter to name the listbox.
- **F3** (M05 localization audit, [ACCEPTANCE_REPORT §6](../docs/M05_ACCEPTANCE_REPORT.md#6-limits-kept-not-m05-criteria)): the four unused `ReaderText` keys `Reader.VerseRange`, `Reader.TextLanguage`, `About.Licence` and `About.Import` were removed from the en, uk and ru resources on 2026-11-09 (Bridge run 20261109-001, task 001). The uk and ru `.Other` forms of `Chapters`, `Verses`, `Works` and `TextVersions` were removed with them, because `Localization/PluralForms.cs` selects only `.One`, `.Few` and `.Many` for those languages; the English `.Other` forms stay. The source cleanup is implemented and build-verified (`dotnet build`, 0 warnings, 0 errors). Whether it is committed and whether the running application has it is recorded in [STATUS §2](../docs/STATUS.md#2-repository-and-application-as-last-recorded).
- **Delegated choices:** the UI choices made in M05, such as the order of the tradition cards (OQ-23), and the demonstration samples are delegated defaults, not owner decisions. [DECISIONS §2.2](../docs/DECISIONS.md#22-delegated-defaults-not-owner-decisions) lists them with their scope. Each demonstration covers only its own sample; its limits are in its manifest.
- There is no favicon (`index.html` declares an empty one).

## Further reading

- [UI_UX_GUIDELINES](../docs/UI_UX_GUIDELINES.md): Modern Academic design, layouts, localization UX
- [M04_IMPLEMENTATION_BLUEPRINT §5, §6, §14](../docs/architecture/M04_IMPLEMENTATION_BLUEPRINT.md): hosting, contracts, the real-text reader slice
- [DECISIONS](../docs/DECISIONS.md): D-008, D-010, D-041, D-042, D-055
