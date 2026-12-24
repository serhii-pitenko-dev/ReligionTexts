# UI/UX Guidelines — ReligionTexts

**Status:** v1.2 (scope updated in Prompt 02A; §12.5 localization note for D-101, 2026-10-25) · **Last updated:** 2026-10-25
Related: [REQUIREMENTS](REQUIREMENTS.md) (UX, RDR, TL, TXH, TRA, L10N, CLP) · [USER_JOURNEYS](USER_JOURNEYS.md) · [DECISIONS](DECISIONS.md) · [OPEN_QUESTIONS](OPEN_QUESTIONS.md)

**M09 (2026-11-26):** accepted by the owner in the verified scope ([D-115](DECISIONS.md#d-115)) and released to the local stack ([D-116](DECISIONS.md#d-116)). The M09 notes below marked *as built … not yet accepted* keep the state at the time they were written; the behaviour they describe is what was accepted and released. This note approves nothing beyond D-115.

This is the practical design specification for the Blazor + MudBlazor frontend. It defines principles, tokens, layouts and behavior. It contains **no component code**.

**What is approved here:** only statements that cite an approved decision (D-xxx) or an approved requirement. Everything else is a **design proposal** that the M05 UI prototype must validate, whether or not it carries an explicit **[R]**. That covers layouts, wireframes, tokens beyond the approved palette, component names, sizes and wording examples (D-057).

---

## 1. Modern Academic design philosophy

ReligionTexts should feel like a **modern scholarly research platform**: a digital humanities reading room. It must not look like a religious promotional site or an enterprise admin dashboard (D-009).

**The interface communicates:** academic credibility · neutrality · clarity · readability · historical depth · modern technology · research orientation.

**Principles:**
1. **Content first.** Religious texts are the visual focus. Chrome recedes.
2. **Calm, neutral surfaces**: warm off-white backgrounds, white reading surfaces, restrained accents.
3. **Typography carries the design**: elegant serif for texts, clear sans-serif for the interface.
4. **Structure through whitespace and thin borders**, not heavy shadows or boxes.
5. **Explicit honesty**: uncertainty, language, provenance and AI origin are always visible and never decorative.
6. **Equal treatment** of all traditions: the same layout, icon style and color treatment for each (INT-01).
7. **Evidence, not verdicts** (D-058). The interface presents evidence and leaves the conclusions to the user. No screen declares a religion true, tells users what to believe, ranks traditions, or scores translations (D-064).

**Avoid:** heavy gradients · heavy or decorative animation · ornamental backgrounds · excessive religious iconography · dense dashboard grids · KPI tiles · color-coded religions (D-047) · stock imagery of worship.

**Review checklist** (used in M05 and in every UI milestone):
- [ ] Is the text, not the chrome, the first thing the eye lands on?
- [ ] Is any tradition visually privileged?
- [ ] Does anything rely on color alone?
- [ ] Is every AI output labeled and contained (§12.3)?
- [ ] Are the language and version of every displayed text stated?
- [ ] Is anything clickable that doesn't work yet (D-038)?
- [ ] Does any wording tell users what to believe, declare a religion true, or score a translation (D-058, D-064)?
- [ ] Does any wording call a passage "removed" or "added" where the evidence only shows absence or damage (D-063)?
- [ ] Does the screen work in light and dark themes, in en, uk and ru, and at 360 px?

## 2. Color palette

### 2.1 Approved base palette (light theme, D-010)

| Purpose | Color | Usage rules |
|---|---|---|
| Background | `#F7F6F2` | Page background, navigation drawer background |
| Surface | `#FFFFFF` | Cards, reading panel, research panel, dialogs, app bar |
| Primary | `#243C48` | Headings, primary buttons, active navigation indicator, wordmark |
| Accent | `#237C7A` | Links (always underlined or otherwise marked), focus ring, selected tab indicator, interactive highlights |
| Secondary Highlight | `#B3925D` | **Decorative accents** (D-052): rules, ornaments, timeline uncertainty bands. Never for text, required UI boundaries or other functional elements (see §2.3–§2.4). |

### 2.2 Derived tokens, light theme **[R]** (R-09)

Contrast ratios use the WCAG 2.x relative-luminance formula. They were recomputed with a script in Prompt 01A; the full matrix of backgrounds and states is in §2.4. Re-check them with the real components in M05.

| Token | Value | Use | Contrast |
|---|---|---|---|
| `text-primary` | `#1F2529` | Body and reading text | 15.5:1 on surface · 14.3:1 on background |
| `text-secondary` | `#5A6670` | Metadata, captions, passage numbers | 5.9:1 on surface · 5.4:1 on background |
| `primary` (base) | `#243C48` | See above | 11.6:1 on surface · 10.7:1 on background |
| `accent` (base) | `#237C7A` | Links, focus | 4.96:1 on surface · 4.58:1 on background (AA, tight margin: prefer links on surface) |
| `highlight-strong` | `#8A6A35` | **Functional non-text elements** in the highlight hue, such as the selected-passage marker and icons (D-052). As text, only on surface, background or hover. | At least 3.96:1 on every light background and state (§2.4) |
| `highlight-text` | `#7E6030` | Gold-colored **text** on any light background (R-19) | At least 4.61:1 everywhere (§2.4) |
| `highlight-tint` | `#F1EBE2` | Selected-passage background | `text-primary` on it: 13.1:1 |
| `hover` | `#F6F7F8` | Hover background for list rows and passages (primary at 4% over surface) | `text-primary` on it: 14.5:1 |
| `selected-hover` | `#E9E4DC` | Hover on the selected passage (primary at 4% over `highlight-tint`) | `text-primary` on it: 12.3:1 |
| `info-tint` | `#EDF2F6` | Background of informational notices (info at 8% over surface) | `text-primary` on it: 13.8:1 |
| `border-subtle` | `#E3DFD6` | Card borders, dividers (decorative) | Not used for required boundaries |
| `border-input` | `#7D858B` | Input outlines and other required component boundaries | 3.75:1 on surface · 3.47:1 on background |
| `ai-surface` | `#EEF3F5` | Background of AI-generated content containers | `text-primary` on it: about 13.9:1 |
| `ai-border` | `#5B7F95` | Dashed border of AI containers | 3.8:1 on `ai-surface` · 4.3:1 on surface |
| `info` | `#245E8F` | Informational notices (for example fallback notices) | 6.8:1 on surface |
| `success` | `#2E7D32` | Success states | 5.1:1 on surface |
| `warning` | `#9A4D00` | Warnings | 6.1:1 on surface |
| `error` | `#B3261E` | Errors, validation | 6.5:1 on surface |
| `disabled` | `#9AA1A6` | Disabled controls (exempt from contrast rules; always paired with a disabled state) | n/a |

### 2.3 Rules

- **Secondary Highlight `#B3925D` is for decorative accents only (D-052).** It measures 2.31–2.92:1 on the light backgrounds, which fails both text contrast (4.5:1) and non-text contrast (3:1).
- **Functional gold elements** use `highlight-strong` `#8A6A35` for non-text elements and `highlight-text` `#7E6030` for text (§2.4).
- **Accent links** pass only on background, surface and hover (4.58–4.96:1). On tinted containers (selected passage, AI container, notices) they fall to 3.92–4.43:1, so links there use `primary`, always underlined.
- Never encode meaning in color alone (D-047). Pair color with an icon, a label, a shape or a pattern.
- No per-religion colors (D-047). Traditions share the same neutral treatment.
- Hover and pressed states use the `hover` and `selected-hover` tokens, or MudBlazor's opacity overlays on the existing token, set to match those tokens. Do not introduce new hues.

### 2.4 Contrast verification against backgrounds and component states (D-052)

Computed on 2026-10-22 with the WCAG 2.x formula. Required minimums: **4.5:1** for normal text, **3:1** for large text and non-text elements (markers, borders, focus rings, icons). In the original, cells below the minimum for their intended use are bold.

**Light theme**

| Foreground | background `#F7F6F2` | surface `#FFFFFF` | selected `#F1EBE2` | ai-surface `#EEF3F5` | hover `#F6F7F8` | selected-hover `#E9E4DC` | info-tint `#EDF2F6` |
|---|---|---|---|---|---|---|---|
| text-primary `#1F2529` | 14.33 | 15.50 | 13.08 | 13.86 | 14.45 | 12.25 | 13.75 |
| text-secondary `#5A6670` | 5.44 | 5.88 | 4.97 | 5.26 | 5.49 | 4.65 | 5.22 |
| primary `#243C48` | 10.70 | 11.57 | 9.76 | 10.34 | 10.79 | 9.14 | 10.27 |
| accent `#237C7A` (text) | 4.58 | 4.96 | **4.18** | **4.43** | 4.62 | **3.92** | **4.40** |
| highlight `#B3925D` | **2.70** | **2.92** | **2.47** | **2.61** | **2.72** | **2.31** | **2.59** |
| highlight-strong `#8A6A35` (as text) | 4.63 | 5.01 | **4.23** | **4.48** | 4.67 | **3.96** | **4.44** |
| highlight-strong `#8A6A35` (non-text) | 4.63 | 5.01 | 4.23 | 4.48 | 4.67 | 3.96 | 4.44 |
| highlight-text `#7E6030` | 5.39 | 5.83 | 4.92 | 5.21 | 5.43 | 4.61 | 5.17 |
| border-input `#7D858B` (non-text) | 3.47 | 3.75 | 3.16 | 3.35 | 3.50 | **2.96** | 3.33 |
| ai-border `#5B7F95` (non-text) | 3.95 | 4.27 | 3.61 | 3.82 | 3.98 | 3.38 | 3.79 |
| info `#245E8F` | 6.32 | 6.83 | 5.77 | 6.11 | 6.37 | 5.40 | 6.06 |
| success `#2E7D32` | 4.74 | 5.13 | **4.33** | 4.58 | 4.78 | **4.05** | 4.55 |
| warning `#9A4D00` | 5.65 | 6.11 | 5.16 | 5.46 | 5.70 | 4.83 | 5.42 |
| error `#B3261E` | 6.04 | 6.54 | 5.52 | 5.84 | 6.09 | 5.17 | 5.80 |

**Dark theme**

| Foreground | background `#161B1E` | surface `#1E2428` | raised `#252C31` | selected `#323431` | ai-surface `#1F2A30` | hover `#252D31` | selected-hover `#383C3A` |
|---|---|---|---|---|---|---|---|
| text-primary `#E6E3DC` | 13.55 | 12.24 | 11.05 | 9.80 | 11.44 | 10.94 | 8.74 |
| text-secondary `#A9B1B6` | 7.98 | 7.21 | 6.51 | 5.78 | 6.74 | 6.44 | 5.15 |
| primary `#8FB3C4` | 7.78 | 7.03 | 6.35 | 5.63 | 6.57 | 6.28 | 5.02 |
| accent `#4FB3AF` | 6.94 | 6.28 | 5.66 | 5.03 | 5.87 | 5.61 | **4.48** |
| highlight `#C9A974` (functional) | 7.78 | 7.03 | 6.34 | 5.63 | 6.57 | 6.28 | 5.02 |
| highlight `#B3925D` (decorative) | 5.94 | 5.37 | 4.84 | 4.30 | 5.02 | 4.80 | 3.83 |
| border-input `#6B757C` (non-text) | 3.69 | 3.33 | 3.01 | **2.67** | 3.11 | **2.98** | **2.38** |
| ai-border `#7FA3B8` (non-text) | 6.48 | 5.85 | 5.28 | 4.69 | 5.47 | 5.23 | 4.18 |
| success / warning / error | ≥ 8.63 | ≥ 7.80 | ≥ 7.04 | ≥ 6.24 | ≥ 7.29 | ≥ 6.96 | ≥ 5.56 |

**Rules derived from the matrix:**
1. `#B3925D` is never functional, in either theme (D-052). Dark-theme functional gold is `#C9A974`.
2. `#8A6A35` is valid for **every non-text use** in the light theme, including the selected and hover states (minimum 3.96:1). It is valid for **text** only on background, surface and hover. Gold text elsewhere uses `#7E6030`.
3. Links and accent-colored text inside tinted containers (selected passage, AI container, notices) use `primary`. In the dark theme, avoid accent text on `selected-hover`.
4. Form inputs are never placed on the selected or hover backgrounds. Their borders fail there.
5. Status colors (success, warning, error) are used as text only on background, surface, `ai-surface` or `info-tint`. Elsewhere, show an icon plus `text-primary`.
6. Focus rings (`accent`) pass 3:1 against every background and state: at least 3.92:1 in light and 4.48:1 in dark.
7. M05 re-checks these pairs with the real MudBlazor components, because hover, ripple and disabled overlays may differ from the tokens above.

## 3. Light and dark themes

**Requirements (D-011, UX-03):** both themes are complete, with the same Modern Academic character. A theme switcher sits in the app bar. The preference is preserved locally before authentication exists (D-042). **[R]** Use browser local storage (R-17).

**Behavior [R]:**
- Preference values: `light` | `dark` | `system`. With no stored choice, `system` applies (the OS `prefers-color-scheme`).
- The app bar toggle switches between light and dark. Settings also offers *Use system setting*.
- **No flash of the wrong theme.** Apply the stored theme before first render. For WebAssembly, a tiny inline script in the host page sets the root background and a theme attribute before Blazor starts.

### 3.1 Dark theme tokens **[R]**

Muted and comfortable for long reading. No pure black, no pure white.

| Token | Value | Contrast |
|---|---|---|
| `background` | `#161B1E` | n/a |
| `surface` | `#1E2428` | n/a |
| `surface-raised` | `#252C31` | Dialogs, menus |
| `text-primary` | `#E6E3DC` | 12.2:1 on surface · 13.5:1 on background |
| `text-secondary` | `#A9B1B6` | 7.2:1 on surface |
| `primary` | `#8FB3C4` | 7.0:1 on surface (filled buttons use dark text `#161B1E`) |
| `accent` | `#4FB3AF` | 6.3:1 on surface |
| `highlight` | `#C9A974` | 7.0:1 on surface |
| `highlight-tint` | `#323431` | `text-primary` on it: about 9.8:1 |
| `hover` | `#252D31` | `text-primary` on it: 10.9:1 (primary at 6% over surface) |
| `selected-hover` | `#383C3A` | `text-primary` on it: 8.7:1 |
| `border-subtle` | `#333B41` | Decorative |
| `border-input` | `#6B757C` | 3.3:1 on surface |
| `ai-surface` | `#1F2A30` | `text-primary` on it: about 11.4:1 |
| `ai-border` | `#7FA3B8` | 5.5:1 on `ai-surface` |
| `success` / `warning` / `error` | `#81C784` / `#E0B565` / `#F2B8B5` | 7.8:1 / 8.2:1 / 9.2:1 on surface |
| `info` | uses dark `primary` | n/a |

Dark theme rules: elevation is shown with slightly lighter surfaces, not shadows. Symbols and icons use `currentColor` so they adapt. Original-language fonts must stay legible: check thin Hebrew points and Greek diacritics at small sizes.

## 4. Typography

**Roles (D-037):**

| Role | Family type | Used for |
|---|---|---|
| UI | Sans-serif | Navigation, controls, metadata, labels, tables, notices |
| Reading | Serif | Religious texts, long descriptions, page titles (H1–H2) |
| Script-specific | Per script | Phase 1: Greek (polytonic), Coptic, Han (Classical Chinese), Devanagari, Kharoṣṭhī (if used). Phase 2: Hebrew (pointed and cantillated). Later: Tibetan, Syriac |

**Candidate fonts [R]** (R-10, OQ-22). All are believed to be under the SIL Open Font License 1.1. Confirm the license file before adoption and self-host the fonts, with no third-party CDN.

| Role | Candidates | Coverage notes |
|---|---|---|
| UI sans | Inter **or** IBM Plex Sans | Latin, Cyrillic, Greek |
| Reading serif | Literata **or** Noto Serif | Latin (with diacritics for Pali and IAST), Cyrillic, Greek |
| Greek (polytonic) | Gentium Plus (fallback: Noto Serif) | Full polytonic Greek |
| Coptic | Noto Sans Coptic | Gospel witnesses and non-canonical Gospels in Coptic |
| Classical Chinese (Traditional) | Noto Serif TC | Chinese Āgamas and Mahāyāna sūtras. Large files: load on demand only |
| Devanagari (Sanskrit) | Noto Serif Devanagari | Load on demand |
| Kharoṣṭhī (Gāndhārī, RTL) | Noto Sans Kharoshthi | Only if transcriptions use the original script. Romanized Gāndhārī uses the Latin reading serif. |
| Hebrew (pointed, cantillation), Phase 2 | Ezra SIL **or** Noto Serif Hebrew | Vowel points, cantillation marks |
| Later: Tibetan, Syriac | Noto Serif Tibetan / Syriac | Load on demand only |

**Script selection by language tag:** apply font stacks with `:lang()` selectors that match the BCP 47 `lang` attribute set on every text container. Examples:
- `:lang(grc)` → Greek stack.
- `:lang(cop)` → Coptic stack.
- `:lang(lzh)` → Han (Traditional) stack.
- `:lang(sa)` → Devanagari stack, except `sa-Latn` (IAST), which uses the Latin reading serif.
- `:lang(pgd-Khar)` → Kharoṣṭhī stack (RTL), while `pgd-Latn` uses the Latin reading serif.
- `:lang(hbo)`, `:lang(he)`, `:lang(arc)` → Hebrew stack (Phase 2).

**Do not subset original-language fonts aggressively.** Subsetting can drop rare combining marks.

**Type scale [R]** (base 16 px):

| Style | Size / line height | Family |
|---|---|---|
| H1 (page title) | 2.0 rem / 1.25 | Reading serif |
| H2 (section) | 1.5 rem / 1.3 | Reading serif |
| H3 | 1.25 rem / 1.35 | UI sans, semibold |
| H4 | 1.125 rem / 1.4 | UI sans, semibold |
| Body | 1.0 rem / 1.5 | UI sans |
| Body small | 0.875 rem / 1.45 | UI sans |
| Caption / metadata | 0.8125 rem / 1.4 (minimum 12 px) | UI sans, `text-secondary` |
| **Reading text (default)** | **1.125 rem (18 px) / 1.7** | Reading serif |

**Reading rules:**
- Measure: maximum about **70 characters** per line for Latin, Cyrillic and Greek.
- Pointed Hebrew with cantillation needs a larger line height (about 1.9–2.0) and a size factor of about 1.1–1.15×. Devanagari needs a line height of about 1.8. Tune per font in M05.
- Reader font-size steps: **16 · 18 (default) · 20 · 22 · 24 · 28 px** (RDR-13). The step applies to the reading text and to research-panel excerpts.
- Passage numbers use the UI sans in small size, `text-secondary` and **tabular numerals**. They never touch the text baseline in a way that breaks RTL flow.
- Avoid all-caps for long Cyrillic or Greek labels. Use italics sparingly.

## 5. MudBlazor theming principles

- **One theme definition** (`MudTheme`: light palette, dark palette, typography, layout properties) in a single place. `MudThemeProvider` switches dark mode from the stored preference. Components never hardcode colors (UX-02).
- **Palette mapping [R]:**

| Approved name | MudBlazor palette slot |
|---|---|
| Primary | `Primary` |
| Accent | `Secondary` |
| Secondary Highlight | `Tertiary` |
| Background | `Background` |
| Surface | `Surface` |

  Also set `AppbarBackground` = Surface, `AppbarText` = Primary, `TextPrimary`/`TextSecondary` from §2.2, `Divider` = `border-subtle`, `LinesInputs` = `border-input`, and `Info`/`Success`/`Warning`/`Error` from §2.2 and §3.1.
  ⚠ The approved name *Secondary Highlight* is **not** MudBlazor's `Secondary` slot. Keep this mapping documented in code comments to avoid confusion. Because `#B3925D` is decorative only (D-052), use the `Tertiary` slot only for decorative elements. Functional gold elements use the custom tokens `highlight-strong` and `highlight-text`.
- Palette property names differ between MudBlazor versions. Verify them against the version chosen at bootstrap (M06).
- **Custom tokens** not covered by MudBlazor (`highlight-strong`, `highlight-tint`, `ai-surface`, `ai-border`, reading font stacks) are CSS custom properties in one stylesheet, with light and dark values switched by the theme attribute on the root element.
- **Calm components [R]:**
  - Elevation 0–1. Prefer 1 px borders to shadows.
  - Border radius 4–6 px.
  - Disable the ripple effect or keep it subtle.
  - Keep transitions short (≤150 ms) and respect `prefers-reduced-motion`.
- **Button hierarchy:** one filled Primary button per view at most, for the main action. Secondary actions are outlined or text buttons.
- **Shared components** (UX-14):

| Component | Purpose |
|---|---|
| `PassageView` | One passage with its number, `lang`/`dir`, selection state |
| `LanguageBadge` | The actual language of a text or value |
| `VersionLabel` | Text version title, translator and year |
| `HistoricalDate` | Localized BCE/CE date with qualifiers and uncertainty |
| `MetadataList` | Consistent label/value lists |
| `StatePanel` | Loading, empty, error, no results, unavailable, not analyzed |
| `AiContentContainer` | The only way AI output is rendered |
| `FallbackNotice` | Explains a fallback to another language or version |
| `ProvenanceInfo` | *About this text* and *How was this generated?* |

## 6. Spacing and visual hierarchy

- **4 px base grid.** Spacing scale: 4 · 8 · 12 · 16 · 24 · 32 · 48 · 64. In MudBlazor's spacing classes one unit is 4 px.
- **Page gutters:** desktop 32 px · tablet 24 px · phone 16 px.
- **Max widths:** the three-column shell is about 1600 px. The reading column is limited by measure (about 70 ch). The research panel is at least 340 px wide.
- **Hierarchy:** one H1 per page. Section headings follow a strict order. Metadata uses small secondary text. Visible separation between the *authentic text area* and *UI chrome* is a priority.
- **Cards:** Surface background, 1 px `border-subtle`, radius 6 px, elevation 0, 16–24 px padding.
- **Density:** comfortable. List rows have at least 44 px touch height. Avoid multi-column dense tables. Prefer stacked metadata for works.

## 7. Navigation

**App bar (top, all pages), left to right:**
1. Wordmark *ReligionTexts*, linking home.
2. *(From M10)* global search field. **Not shown before search exists** (D-038).
3. Spacer.
4. Language selector (§18).
5. Theme toggle (labeled icon button).
6. Settings link (preferences).

**Left navigation panel (desktop):** shows **only implemented destinations**:
- Home
- Traditions: **Christianity and Buddhism** in Phase 1, each a direct link (D-067). Judaism and Hinduism are added in Phase 2 (D-061).
- Search (from M10)
- *(Later)* Sources and licenses

The active item uses a Primary indicator bar together with a weight change, not color alone.

**As built after the M09 UI review (owner request of 2026-11-26; Bridge run 20261124-002, task 005; not yet accepted):** from 1280 px there is no left panel. The same destinations (Home, the traditions of the catalogue, Collections, Library), in the same order and with the same current state, sit in the app bar right after the wordmark, as a named `<nav>` landmark: text links at least 44 px high, the current one bold with a 3 px Primary bar under it. Nothing is reserved beside the content. Below 1280 px the temporary drawer opened by the menu button is unchanged; only one of the two is ever displayed. The language, theme and Settings controls keep their place at the end of the app bar.

**As built for the header layout the owner approved on 2026-11-29 (Bridge run 20261129-002, task 001; implemented and verified in isolation, not yet accepted):**
- **Home:** there is no Home item. The wordmark links home from every route, with the accessible name *ReligionTexts: home page* (localized) and `aria-current="page"` on the home page.
- **Menu:** in Home's former place, a localized *Menu* button opens a list of Collections, Library and Search, in that order; on phones Settings follows, after a divider, because the app bar has no room for its icon there. It is a disclosure (`aria-expanded`, `aria-controls`), not an ARIA menu: Enter or Space opens it, Tab moves through the links, Escape closes it and returns focus to the button, and focus or a press outside closes it. The button shows the current state when one of its destinations is current.
- **Traditions:** after Menu, Christianity, then Buddhism, as direct text links with their localized names, each after its monochrome line symbol (a simple cross; an eight-spoked Dharma wheel) at 20 px with the same stroke. The symbols are decorative (`aria-hidden`); the name is the link's name. This order is the owner's for the header; the home page keeps the OQ-23 alphabetical order.
- **Placement:** from 1280 px in the app bar between the wordmark and the global search field. Below 1280 px the same navigation is a second row fixed under the app bar; it replaced the temporary drawer and its menu button. Focused elements scroll clear of both rows. The row fits at 320 px in en, uk and ru.
- **Quick search** keeps its place and behaviour (item 2 below), independent of the Menu.

**As built for item 2, the global search field (M10; owner requirement [D-118](DECISIONS.md#d-118); Bridge run 20261129-001, task 001; not yet accepted):**
- **Wide screens:** from 960 px the field sits in the app bar after the navigation, as a `role="search"` landmark (*Search the library*). It has a visible placeholder (*Reference or words*), a hidden label and help text, and a labelled Search button. It is at least 44 px high, with the focus outline of §15.
- **Narrow screens:** below 960 px a labelled Search icon button before the language menu opens the field in place of the app bar's other items, with focus in the field. Escape or the close button closes it and returns focus to the button. With the field open there was no horizontal scroll at 390 px, the narrow width checked in en, uk and ru.
- **What it searches:** the whole library in every content language.
- **Choosing the mode:** the form of the query chooses the kind of search. Words in quotation marks are a phrase, a reference such as *John 3:16* opens the passage, and anything else is a full-text search. The Search page shows the kind of search and can change it.
- **Empty query:** submitting with no words only moves focus to the field.
- **Language:** the field is localized in en, uk and ru.
- **Shown before search existed:** never (D-038 holds).

**Breadcrumbs** on tradition, work and reader pages: Tradition › (Collection) › Work › Division (RDR-06).

**Responsive behavior:**

| Width | Navigation panel |
|---|---|
| ≥1280 px | Permanent drawer, 264–280 px. In the reader it collapses to a rail by default to give the text space [R]. **As built after the M09 UI review (2026-11-26, not yet accepted):** no drawer and no rail; the destinations are in the app bar (§7). |
| 600–1279 px | Rail or temporary drawer |
| <600 px | Temporary drawer opened from a menu button in the app bar |

**URLs [R]** (finalized in M04, R-12):
- URLs are culture-neutral: **no language prefix**. The UI language is a user preference, so links work across languages.
- Readable keys, for example `/traditions/buddhism`, `/works/dhammapada`, and a reader route carrying the work, version key and reference.
- The reading context lives entirely in the URL.

**Focus management:** after navigation, focus moves to the page H1. Opening a drawer moves focus into it, and closing it returns focus to the trigger.

## 8. Homepage layout

Three unequal areas (UX-05). Only the center is functional in the first iteration.

```
┌──────────────────────────────────────────────────────────────────────────────────┐
│ ReligionTexts                                        [English ▾]  [◐]  [⚙]        │ app bar
├─────────────┬────────────────────────────────────────────────────┬───────────────┤
│ Home        │  Religious traditions                   (H1 serif) │  RIGHT PANEL  │
│ Traditions  │  Short neutral introduction to the platform        │  (reserved)   │
│  Buddhism   │  (editorial, localized)                            │               │
│  Christian. │  ┌─────────────────────┐ ┌─────────────────────┐   │  Phase 1:     │
│             │  │       [symbol]      │ │       [symbol]      │   │  static note  │
│             │  │     ⟨Tradition⟩     │ │     ⟨Tradition⟩     │   │  or empty —   │
│             │  │  2–3 line           │ │  2–3 line           │   │  no controls  │
│             │  │  introduction       │ │  introduction       │   │               │
│             │  │  Explore →          │ │  Explore →          │   │               │
│             │  └─────────────────────┘ └─────────────────────┘   │               │
│   ~272 px   │                  fluid, min ~640 px                │   ~272 px     │
└─────────────┴────────────────────────────────────────────────────┴───────────────┘
```

- **Left and right panels have about the same width.** The center is significantly wider.
- **Tradition cards** (UX-06): equal size, the same monochrome symbol style (OQ-23) and the same structure. The whole card is one link whose accessible name is the tradition name. The introduction is localized **editorial content** (D-051, LIB-19), drafted from verifiable sources, styled as UI text rather than as a primary religious text, and visibly marked *draft* until reviewed.
- **Phase 1 shows two traditions: Christianity and Buddhism** (D-067). **[R]** The card grid must take up to four cards without redesign: two side by side in Phase 1, a 2×2 grid once Judaism and Hinduism arrive in Phase 2.
- **Card order [R]:** alphabetical by localized name, as a neutral rule. That gives Buddhism, Christianity in en, uk and ru alike. The alternative is the order used in the owner's scope decision (Christianity, Buddhism; D-059). Owner to confirm in M05.
- **Right panel (reserved for facts and quotations):**
  - It must not contain interactive controls (D-038).
  - **[R]** Phase 1: keep the column to preserve the approved proportions, and fill it with a short static, localized *About ReligionTexts* note (research tool, neutrality, provenance), or leave it visually empty.
  - Quotations may appear only later, and only as authentic, sourced passages linked to the reader (INT-03).
- **Tablet:** the left panel becomes a rail or drawer. The two cards stay side by side if they fit, otherwise they stack. The right panel moves below the cards.
- **Phone:** cards stack in one column. The right panel follows below or is hidden.

## 9. Tradition overview page

```
Home › ⟨Tradition⟩
[symbol]  ⟨Tradition⟩                                                    (H1)
⟨Short description — editorial, localized; language marker if fallback⟩
┌ Search in ⟨Tradition⟩ ──────────────────────────────────── [Search] ┐   ← from M10 only
Historical timeline (H2)                [Timeline | List]   [legend / event-type toggles]
┌──────────────────────────────────────────────────────────────────────┐
│  (scaled BCE/CE axis — see §10)                                      │
└──────────────────────────────────────────────────────────────────────┘
Works (H2)          Sort: [Collection order ▾]               ⟨n⟩ works
┌──────────────────────────────────────────────────────────────────────┐
│ ⟨Work title⟩  ·  ⟨original title⟩                       [Read →]     │
│ Attribution: ⟨traditional: …⟩ · ⟨scholarly: …⟩                       │
│ Composition / formation: ⟨date or range⟩  [disputed]                 │
│ ⟨n⟩ characters (⟨version label⟩)                                     │
│ Original: [⟨LANG⟩] available · Translations: [EN] [RU] …             │
│ Witnesses: ⟨n⟩ transcriptions  ·  Parallels: ⟨n⟩                     │
│ Canonical in: ⟨canon / community⟩  (or: non-canonical, …)            │
└──────────────────────────────────────────────────────────────────────┘
```

- The description is neutral **editorial text** (D-051, LIB-19). It carries a small *Editorial* label, its sources are available on request, and drafts are marked *draft*. A metadata fallback shows a language marker (L10N-09).
- The **search box** appears only once search exists (M10). Its scope defaults to this tradition (SRCH-10).
- **Works list** (UX-08):
  - Each entry shows title (localized plus original), attribution with its type, a typed date with uncertainty, character count with its version, original language, availability badges, canonical context, and the number of witness transcriptions and source-attested parallels (LIB-15, LIB-17).
  - In Phase 1 the lists hold the D-059 corpus: canonical and non-canonical Gospels for Christianity; Pali discourses, Chinese Āgamas, Sanskrit and Gāndhārī witnesses and selected Mahāyāna sūtras for Buddhism. Canonical status is always stated relative to a named canon (LIB-04).
  - **[R]** Group entries by collection or canon section where defined (for example the divisions of a canon).
  - Sort options: collection order (default), date, title.
  - Long lists are paginated on the server.
- **Shared works** appear in every associated tradition, with that tradition's naming and canonical context where available (LIB-05).

## 10. Historical timeline

**Goal:** show when texts were composed or formed, redacted, attested in surviving witnesses, edited and translated, without overstating certainty (TL-01–TL-08, D-046, D-065).

```
          1000 BCE        500 BCE          1 BCE │ 1 CE          500 CE         1000 CE
⟨Work A⟩     ├──────────────────┤ composition · scholarly             ◆ witness
             ┆  ●c. ⟨date⟩ composition · traditional          [Disputed ▾]
⟨Work B⟩                          ├────╌╌╌┤ composition            ▲ translation
⟨Work C⟩                                      ◁──── before ⟨date⟩ (terminus ante quem)
Legend:  ├──┤ range   ● c. approximate   ╌╌ uncertain extent   ◆ surviving witness   ▲ translation   ▨ redaction
```

- **Axis:** BCE/CE, no year zero, localized era labels (en *BCE/CE*, uk *до н. е./н. е.*, ru *до н. э./н. э.*). Ticks per century, finer when zoomed in.
- **Marks** use distinct shapes and line styles, plus text labels. They never rely on color alone (TL-03, TL-04):

| Event | Mark |
|---|---|
| Composition or textual-formation range | Solid band |
| Approximate composition date | Point with *c.* |
| Redaction | Hatched band |
| Surviving witness (manuscript) | Diamond |
| Edition | Square |
| Translation | Triangle |
| Uncertain extent | Dashed ends |
| Terminus | Open-ended arrow |

- **Default layers [R]:** composition and textual formation, and redaction, are shown. Witness, edition and translation layers can be switched on in the legend, to reduce clutter. A witness date is never drawn as a composition date (TL-04).
- **Disputed chronology:** several hypotheses share one lane. Each is labeled *traditional* or *scholarly*, together with a **Disputed** badge. A keyboard-accessible popover shows the date text, hypothesis type, basis, sources and evidence references (D-065).
- **Interaction:** activating an entry opens the work (TL-06). Zoom (fit all, in, out) and pan support long spans. Any non-linear or compressed section is visibly marked (TL-08).
- **List view** (TL-07): a table with Work | Event | Date | Hypothesis type | Source. **[R]** It is the default on phones.
- Undated works are listed under *Undated*, never placed arbitrarily.
- **Implementation note [R]:** MudBlazor's timeline component is a vertical event list, not a scaled axis. Expect a custom SVG-based component. Add a charting library only if justified.

### 10.1 Future: attestation timeline for a passage or variant (TL-10, not in MVP)

Selecting a passage or a textual variant opens a dedicated timeline of its **attestations** (D-065). Each point is a dated witness, edition or translation, carrying its attestation status (§12.7) and dating hypothesis.

```
Passage ⟨ref⟩ — attestations
          200 CE          400 CE          600 CE          800 CE
⟨Witness A⟩   ◆├────┤ present
⟨Witness B⟩         ◆├──┤ absent where text survives
⟨Witness C⟩               ◆├────┤ physically missing / damaged
(no inferred insertion or deletion dates — gaps stay gaps)
```

- It **never infers** a precise date of insertion, deletion or editorial modification without sufficient cited evidence. Scholarly hypotheses about such dates appear only as attributed hypotheses.
- It is not built in the MVP. The M03 data model must make it possible later.

## 11. Text Reader

The most important screen (RDR-01–RDR-25). Desktop layout:

```
┌ app bar ───────────────────────────────────────────────────────────────────────────┐
├rail┬───────────────────────────────────────────────────────────────────────────────┤
│ ≡  │ ⟨Tradition⟩ › ⟨Collection⟩ › ⟨Work⟩ › ⟨Division⟩                    breadcrumb  │
│    │ ⟨Work title⟩ (H1)   ⟨original title⟩                                           │
│    │ [⟨Version title⟩ · ⟨translator, year⟩ ▾]  [EN]  [About this text]  [A− A+]     │
│    │ ⓘ No Ukrainian translation is available. Showing: English — ⟨title⟩. [Change]  │ ← only on fallback
│    ├───────────────────────────────────────────────┬───────────────────────────────┤
│    │ MAIN READING PANEL (~60 %)                    │ RESEARCH PANEL (~40 %, ≥340px) │
│    │  ⟨Division heading⟩                           │ ⟨ref⟩ · ⟨version⟩ · [EN]       │
│    │  1  ⟨passage text⟩                            │ ───────────────────────────── │
│    │  2  ⟨passage text⟩                            │ ▾ Original text    [GRC]       │
│    │ ▌3  ⟨selected passage — tint + marker⟩        │    ⟨aligned original passage⟩  │
│    │  4  ⟨passage text⟩                            │ ▸ Translations (⟨n⟩)           │
│    │  …                                            │ ▸ Witnesses (⟨n⟩)              │
│    │                                               │ ▸ Parallels (⟨n⟩)              │
│    │                                               │ ▸ Similar passages   (M11+)    │
│    │                                               │ ▸ AI analysis        (M12+)    │
│    │  [‹ Previous]   ⟨Division n of N⟩ ▾   [Next ›]│                               │
└────┴───────────────────────────────────────────────┴───────────────────────────────┘
```

**Header:**
- Breadcrumb, then the H1 with the localized title (and the original title in secondary style).
- **Version selector** (RDR-07): grouped by language, with the preferred language first, then the other languages in the order of the interface language selector, then the others (owner decision of 2026-11-25, [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1)). Original-language versions are marked *Original language*. Each option shows its kind, translator or editor, and year.
- `LanguageBadge`, *About this text* (provenance and license, RDR-16) and the font-size control (RDR-13).
- **Fallback notice** (CLP-05), only when the shown version is not in the preferred content language (§20).

**Main reading panel:**
- Passages appear in reading order. Each shows its number or reference (small sans, secondary) and its text (reading serif, with `lang`/`dir` set).
- Structural division headings (chapter, vagga, tractate chapter) appear as headings within the text.
- The reading column is limited to the reading measure and centered in its panel on very wide screens.
- **Selection:** click, tap, Enter or Space. The arrow keys move the selection (RDR-18).
  - *Selection* uses `highlight-tint` plus a 3 px `highlight-strong` marker plus a programmatic state.
  - *Focus* uses the accent focus ring.
  - The two are always visually distinct.
- **Pagination** (RDR-02):
  - **[R]** One page per structural division (chapter, vagga, …), with sub-pages for very long divisions (OQ-25).
  - Previous and next buttons, plus a division picker.
  - On a page change, the panel scrolls to the top and selects the first passage, unless a target reference was requested (RDR-03).
- **URL:** reflects the work, version, division and selected passage (RDR-05, R-12). Selection changes replace the history entry; page changes push one **[R]**.

**Research panel:**
- A sticky header shows the selected passage's reference, version and language.
- *Selected text* shows the passage exactly as stored, in its `lang` and `dir`, with its stored line breaks (lines of verse, paragraphs). A version whose stored line breaks inside a verse are only the source file's layout is shown as one paragraph that wraps at the available width, as the reader's text shows it; the text is unchanged. Today that is the Synodal Gospels (`ebible-russyn`; Bridge run 20261208-001 task 002, not yet accepted).
- Sections are stacked and collapsible **[R]**, and their open or closed state is remembered locally. **A section appears only once its feature exists** (D-038):

| Section | From |
|---|---|
| Original text | M09 |
| Translations | M09 |
| Witnesses (§12.7) | M09 |
| Parallels, source-attested (§12.8) | M09 |
| Similar passages | M11 |
| AI analysis | M12 |
| Related concepts | P3 |

- Selecting a passage updates the panel without a navigation (RDR-04). The panel shows its own loading state while the rest of the reader stays interactive.

## 12. Contextual analysis panels

### 12.1 Original text
- Shows the aligned original-language passage(s) with label *Original text · ⟨language⟩ · ⟨edition⟩*, RTL where needed and the script font stack.
- **1:n alignments** show every aligned segment. Several original-language versions (for example a Greek critical edition and an ancient Coptic version, or a Pali edition and a Gāndhārī witness) are each labeled separately.
- States: *not available*, *not aligned* (with an *Open original version* link), *earliest attested language* (CLP-09).
- **As built in M09 stage 3 (Bridge run 20261124-002, task 004; not yet accepted):** a version of the catalogue kind *Edition* that the reference alignment matches is shown like a translation (§12.2): its title, language and kind, its source and licence, the full text of every mapped passage in its own `lang` and a `Link`. Today that is only the Dhammapada's VRI Pali edition. Where no edition is held (John), the section says so and invents none; where witnesses are held it adds that their transcriptions are readings of single manuscripts, not an edition. The *earliest attested language* state is not built.

### 12.2 Translations
- Lists the aligned passage in the other versions. The preferred language comes first, then the other languages in the order of the interface language selector, then the rest (owner decision of 2026-11-25, [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1)). Each entry shows `VersionLabel` and `LanguageBadge`, plus an action: *Read in this version*.
- Shows the first ⟨n⟩ entries with a *Show all* link.
- **As built in M09 stage 3 (the owner's Translations requirement of 2026-11-25; Bridge run 20261124-002, task 004; not yet accepted).** It replaces the *Read in this version* action; every entry is shown (this copy has at most two per work), so there is no *Show all*. Each entry has three visibly distinct parts:
  - **Source:** the version title in its language with `LanguageBadge` and kind (bold, interface font), a line *Source: ⟨distributor⟩ · ⟨licence⟩*, and a *Source and licence* disclosure with the dataset, distributor, licence, the terms as published and the terms page (new tab, announced).
  - **Verse:** for each passage the reference alignment maps to the selected one (all of them for 1:n), the reference and the full text exactly as stored, in the reading font at 0.875 of the reading size, with a start border, in the version's `lang` and `dir`.
  - **Link:** a separate underlined link with a link icon and the visible text *Link*, at least 44 px high, to that exact verse in its version (`/read/{version}/{chapter}?page=…&passage=…`). Its accessible name adds the version and the reference, so repeated links differ.
  - States per passage: loading, failed (with *Retry*), unreachable, not found; per version: no passage at this reference, not aligned. Versions of the kind *Edition* appear under *Original text* instead.

- **As changed by the M09 UI review (owner request of 2026-11-26; Bridge run 20261124-002, task 005; not yet accepted):** directly under each verse is one actions row: the *Link*, then right after it the *Source and licence* button, which expands that translation's details (dataset, distributor, licence, terms as published, terms page) below the row; `aria-expanded` and `aria-controls` state what it controls, and its accessible name adds the version. The row wraps on narrow screens. For a 1:n mapping every passage has its own *Link*; the button follows the last one. A version without a passage at this reference shows *Read from the beginning* and the button in the same row. The source line under the title stays. *Original text* entries use the same row.

### Explanations in Research (M09 UI review)

**As built (owner request of 2026-11-26; Bridge run 20261124-002, task 005; not yet accepted).** Paragraphs that explain a section's method or how to read it are not in the section body. A link-styled button with a question (for example *How are verses matched?*, Russian *Как сопоставлены стихи?*) next to the section title opens them in a popover:
- The button is beside the section's own disclosure button, never inside it, so using it never opens or closes the section. In a narrow panel or the phone sheet it moves under the title.
- Hover with a mouse shows it, and the popover can be hovered; keyboard focus shows it; a click, a tap, Enter or Space pins it or closes it; Escape closes it and leaves focus on the button without closing the research sheet; a click or tap elsewhere or focus moving on closes it (WCAG 1.4.13). One at a time. `aria-expanded` and `aria-controls` on the button.
- Short state and availability messages (for example *No parallel data is available for this passage yet*, the number of other translations, *This local copy has no original-language edition of this work*) stay visible in the section.
- Contents: Parallels — "this describes only this copy"; Translations — the matching method, the reference scheme and "not a claim"; Textual witnesses — how to read a card, or what "none" means; Original text — what a shared reference means and that manuscript transcriptions are not an edition.

### 12.3 AI content container (applies everywhere)

```
┌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌┐  ai-surface, dashed ai-border
╎ [AI icon] AI-generated · ⟨model short name⟩ · ⟨date⟩ ╎
╎ ⟨AI prose⟩                                            ╎
╎ Evidence: [⟨ref A, version⟩] [⟨ref B, version⟩]      ╎
╎ Limitations: ⟨e.g., compared via English translations⟩╎
╎ How was this generated? ›                             ╎
└╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌╌┘
```

- **All** AI output is rendered only through this container (UX-13, INT-04). The label is text, not only an icon or a color.
- Authentic passage text is never rendered *inside* AI prose as if it were the AI's words. Passages are referenced through citation chips that open the reader.
- AI renderings or paraphrases of a passage are labeled *AI rendering, not a published translation* (RA-08, D-029).
- **Explanation language** (D-049, CAI-18):
  - The header shows a language marker whenever an explanation is not in the UI language.
  - A machine-localized explanation is labeled *AI-generated · translated by AI from ⟨language⟩*.
  - One explanation never mixes languages silently.
- Links inside the container use `primary`, underlined, because accent text fails contrast on `ai-surface` (§2.4).

### 12.4 Similar passages
- Scope filter chips: *This work · Other works · Other traditions · Other languages*.
- Each item has:
  - an **authentic snippet** from the related passage (outside the AI container), with work, reference, tradition, language and version;
  - a **relationship chip**: either *Embedding similarity* (with a coarse level; the raw score appears on request with its configuration) or a classified type (*Similar*, *Textual parallel*, *Potential contradiction*, *Possible historical influence*). Each chip has an icon and the *AI-generated* marker.
- Wording rules: always *Potential* contradiction and *Possible* influence (CAI-13).
- States: *Not yet analyzed* (never an empty list implying "no relations"), *AI unavailable*, *No related passages found in analyzed scope*.
- *As built in M11 (Bridge run 20261208-001, task 001; not yet accepted), under the owner's design approval [D-123](DECISIONS.md#d-123):* the embedding-similarity candidates appear as **Model suggestions (AI)** inside the *Parallels* section of the research panel, below the source-attested block *From sources* and visually distinct from it (the AI container: a dashed border, the AI icon and *AI-generated · text similarity*). Model tabs (Harrier, FRIDA, E5-small; FRIDA by default) switch the list; each model shows its overall top 10 across the other works of the analyzed set, 5 at first and the rest behind *Show more*. Each candidate has its rank, a working reference link, the version with its language badge, an authentic excerpt and the chip *AI · similarity 0.903*: the **raw score** replaces the coarse level above for these candidates (D-123), and the container says that scores compare only within one model. *How was this generated?* lists the model and revision, prompt, pooling, precision, unit, method, analyzed texts and run. The scope chips and classified types are not built (M12). States: not analyzed (the passage, or one model), analyzed with no candidates, results that cannot be read (with *Check again*), not available in this copy, and analysis not authorized for the source.
- *Changed in M11 task 003 (Bridge run 20261208-001; not yet accepted), at the owner's request recorded in [ROADMAP M11](ROADMAP.md#m11--local-embeddings-and-similar-passages--p1) "Text similarity" (2026-12-14):* each model tab shows **two separate groups** instead of the single list: **Similar meaning** first, then **Opposite meaning**, each ranked on its own, at most 3 passages, and never the same passage in both. A group with fewer says why (*N of 3 found: the other candidates did not pass the checks*); an empty group is a state (*No credible opposite: none of the N passages closest in topic passed the contradiction checks*), never an empty list. Each passage: its rank, a link to exactly that verse, the chip *AI suggestion* (**no score or probability on the chip**; the scores appear only inside the explanation, as similarities), the version with its language badge and the verse in flowing prose for the Synodal text (PassageLayout). The disclosure *Context and how this was determined* shows the context of **both** passages, each focal verse marked by weight, a dotted underline and the AI surface (never color alone) and announced to screen readers, then the checks that admitted the passage in plain words and a group caveat (*not a finding that the texts contradict each other*). *How was this generated?* adds the context unit, the fusion of verse and context similarity, the group pools and the two NLI models (the first decides, the second must support an opposite). The context blocks of Synodal passages are flowing prose as well. The states stay distinct: not analyzed, not available in this copy, not authorized, and analyzed with no credible match in a group.

### 12.5 AI analysis
- Classification and explanation inside the AI container.
- Confidence appears as text (*Low / Medium / High — AI estimate*), never as a probability of truth.
- Limitations are always listed, for example a translation-based comparison or ancient-language model limits.
- **Phase 1 scope:** explanations concern **relationships between passages** only (D-056). There is no free-form question box. The conversational assistant is Phase 3.
- **Localization:** the classification (type, confidence, evidence) is language-independent and shown with localized UI labels. The explanation text appears in the UI language when available. Otherwise **[R]** it is shown in its available language with a marker, and a localized version is produced on demand and cached (R-18). Pre-generated languages are an optional optimization (D-049). *On-demand production needs reconciliation: the initial public deployment has no AI runtime (D-099, D-101, OQ-31). The marker fallback works either way.*

### 12.6 Provenance displays
- **About this text** (side sheet): source repository, upstream version or revision, import date, license and link, required attribution, editor or translator, translation basis, rights evaluation, character count.
- **How was this generated?**: model ID and version, configuration, prompt or method version, run date, input passages and versions (INT-06).
- **Witness details** (side sheet): siglum, holding institution, dating hypotheses and their sources, coverage, the transcription's provenance and license, and **external archive links** that open outside the app. There is no in-app image viewer in Phases 1–3 (D-066).

### 12.7 Witnesses (textual history, D-063)
- Lists the witnesses relevant to the selected passage, sorted by dating hypothesis **[R]**. Each entry shows its siglum, a short description, its date as a range, its **attestation status** and its reading where present.
- **Attestation status chips** (TXH-02) always combine icon and text, never color alone. Status chips use `text-primary` on a neutral chip, not status colors, so that no status looks like an "error" or a "success":

| Status | Chip text (en) | Icon idea **[R]** |
|---|---|---|
| Present in surviving text | Present | filled circle |
| Absent where corresponding text survives | Absent (text survives) | empty circle |
| Physically missing or damaged | Lacuna / damaged | broken circle |
| Outside manuscript coverage | Not covered | dashed circle |
| Insufficient evidence | Insufficient evidence | question mark |

- Witnesses that do not cover the passage are hidden behind *Show witnesses not covering this passage*.
- **Wording rules (TXH-03):** never "removed", "added", "original" or "corrupted". A scholarly hypothesis that uses such terms is quoted and attributed.
- Actions: *Open transcription*, *Witness details*, *External archive* (outside link). States: *No witness data for this passage*.
- **As built in M09 stage 4 (Bridge run 20261124-002, task 004; not yet accepted):**
  - One compact card per witness of the work, in the API's order (no dating hypothesis of the witnesses is recorded, so no date sort): siglum, designation, every catalogue dating of the manuscript with its source as the source expresses it, and a note when the sources differ. These are dates of the manuscript, never of the work.
  - The chip text is the full state name (for example *Present in surviving text*), with an explanation below for every state but *Present*. Icons: filled circle (present), circle with a bar (absent where text survives), partial circle (missing or damaged), dashed frame (not covered), question mark (insufficient evidence), a blocked sign (outside the imported scope).
  - Every witness of the work is listed, including one with *Insufficient evidence* at the passage; the column set is the work's, so nothing is hidden behind a toggle.
  - Actions: *Witness details* (a page, `/witnesses/{key}`, instead of the side sheet of §12.6) and *Transcription, chapter ⟨n⟩* (`/witnesses/{key}/{work}/{chapter}`, opening at the selected verse). Both keep the way back to the passage. No *External archive* action: the details page links the catalogue entries its citations name.
  - The details page shows identity, the manuscript dates with citations and verification, the work's dating apart, holdings with shelfmarks as the sources give them (or *not recorded in this source*), and the transcription's source, licence, version anchor, SHA-256 and coverage. No physical locator (folio, page, line) is shown, because none is recorded.

### 12.8 Parallels (source-attested)
- Lists parallels attested by a cited source (LIB-17, RDR-25). Examples: the Chinese Āgama parallels of a Pali discourse, Sanskrit or Gāndhārī witnesses, or parallel Gospel passages.
- Each item shows work, reference, language, tradition or collection, and **the source of the parallel**. Parallels carry **no AI label**, and they are visually distinct from *Similar passages* (§12.4).
- Actions: *Open parallel*, *Compare* (side by side once parallel reading exists). States: *No parallels recorded*.

### 12.9 Fragmentary transcriptions in the reader
Every marking is preserved from the source markup (IMP-11) and has an accessible text alternative (RDR-24). **[R]** Visual treatment:
- **Lacuna:** a gap marker `[…]` labeled *lacuna*, with the estimated extent if the source gives one.
- **Uncertain letters:** dotted underline, with tooltip and screen-reader label *uncertain reading*.
- **Supplied text** (editorial restoration): square brackets in a lighter weight, labeled *supplied by editor*. It is never shown as if the witness had it.
- **Corrections in the manuscript:** marked with the corrector's siglum where the source records it.

**As built for the CNTR transcriptions (M09 stage 4, Bridge run 20261124-002, task 004; not yet accepted).** The marks of the CNTR markup (its README and Technical Reference) are shown in the witness cards and the chapter transcription. The signs this site adds are secondary text and hidden from screen readers, which hear a label in the interface language instead:
- **Damaged letters** (`%`, traces remain): dotted underline.
- **Supplied by the editor** (`^` letters, `~` word, `+` apparent reading, `+~` apparent order): square brackets, italic in the secondary text colour; the label names the kind.
- **Lacuna** (`&` line remnant, `*` verse remnant): `[…]` or `[⋯]`.
- **Nomina sacra and numerals** (`=`, `$`): overline.
- **Corrections:** `⸢x … | corr. … | a …⸣`, every hand's reading, an empty reading as `∅`.
- **Breaks:** `‖` page, `¦` column, `/` line, with the units skipped where given.
- **Verse coded absent** (`-`): `–`.

A legend lists the marks, each with an example taken from the shown reading, never invented.

## 13. Future parallel reading (not in MVP)

- Two to four columns of text versions side by side, aligned by work locus, with synchronized scrolling and selection. Each column has a version header. RTL columns are supported (RDR-19).
- Tablet: at most two columns. Phone: tabs or swipe between versions.
- **The MVP must not block this.** The reading context can hold several version keys, and the alignment data supports n:m mappings.

## 14. Responsiveness

Desktop-first, usable on tablets and phones (D-036). Breakpoints follow MudBlazor's defaults (xs <600, sm 600–959, md 960–1279, lg 1280–1919, xl ≥1920; verify for the version used).

| Screen | ≥1280 (lg+) | 960–1279 (md) | 600–959 (sm) | <600 (xs) |
|---|---|---|---|---|
| Shell | Nav drawer + content (+ right panel on home). *As built after the M09 UI review (not yet accepted): navigation in the app bar, no drawer* | Nav rail. *As built: temporary drawer, menu button. 2026-11-29 (owner-approved header, not yet accepted): a navigation row under the app bar* | Temporary drawer. *2026-11-29: the navigation row* | Temporary drawer, menu button. *2026-11-29: the navigation row; Settings in its Menu* |
| Home | 3 columns | 2 columns; right panel below | Cards in 2 columns | Single column |
| Tradition | Full timeline + list | Same, compact | Timeline zoomable; list toggle | List view default |
| Reader | Two panels side by side (60/40). *As built after the M09 UI review (2026-11-26, not yet accepted): the page is at most 1600 px wide, with no minimum; the reading column keeps its measure (70 characters of the reading font) and Research, at least 340 px, takes the rest, so most extra width goes to Research* | Reading full width; research panel as toggleable right sheet | Same as md | Reading full width; a **bottom bar** *⟨ref⟩ · Research ▸* opens a full-height sheet with tabs (Original · Translations · Similar · AI) |

- Touch targets at least 44 px. No hover-only affordances.
- No horizontal page scrolling at 360 px (UX-10). Content must reflow at 320 CSS px (WCAG 1.4.10).

## 15. Accessibility

Target: **WCAG 2.2 AA** **[R]** (R-11, UX-11).

- **Keyboard:**
  - A *Skip to content* link.
  - Logical focus order.
  - Roving focus in the passage list, with arrow keys to move and Enter or Space to select.
  - Escape closes drawers, sheets and dialogs.
  - No keyboard traps.
- **Focus visible:** 2 px accent outline with offset, at least 3:1 against adjacent colors, never removed.
- **Semantics:**
  - Landmarks: `header`, `nav`, `main`, and `aside` for the research panel, labeled for example "Research panel for ⟨ref⟩".
  - Correct heading levels.
  - The selected passage exposes its state programmatically, for example `aria-current="true"` **[R]**, validated with a screen reader in M05.
  - A concise polite live-region announcement when the research panel updates.
- **Language:** `<html lang>` equals the UI culture. Every text container carries `lang` and `dir`, so screen readers switch pronunciation and the text renders correctly (L10N-11).
- **Contrast:** text at least 4.5:1, large text at least 3:1, non-text at least 3:1 (§2.2).
- **Motion and zoom:** honor `prefers-reduced-motion`. Support 200% zoom without loss of content.
- **Timeline:** a list alternative, text labels on marks, no color-only meaning.
- **Forms:** visible labels. Errors show as text plus an icon and are linked to their field.
- **Target size:** at least 24×24 CSS px (WCAG 2.2 SC 2.5.8). The design uses 44 px for touch.
- **Verification per screen:** an automated checker (axe-based browser tool), a manual keyboard pass, and an NVDA spot check on Windows **[R]**.

## 16. Loading, empty, error and special states

All states are localized, neutral in tone and use the shared `StatePanel` (UX-12). The example wording below is English; the final wording comes from the resource files.

| State | When | Presentation | Example (en) |
|---|---|---|---|
| Loading | Data being fetched | Skeletons shaped like the content (lists, cards, passages); spinner only for small inline actions; `aria-busy`; no layout shift | n/a |
| Empty | No data exists yet | Icon and short text | "No works have been added to this tradition yet." |
| Error | Request failed | Message, **Retry**, collapsible technical details (correlation ID, no stack traces) | "Something went wrong while loading this page." |
| No results | Search found nothing | Echo of query, scope and languages, plus suggestions | "No results for ⟨query⟩ in ⟨scope⟩. Try all languages or diacritic-insensitive search." |
| Unavailable translation | No version in the requested language | Statement plus the list of what is available | "No Ukrainian translation of this work is available." |
| Unavailable original | No original-language version | Statement; earliest attested language if known | "The original-language text is not available in the library." |
| Original lost | Original does not survive | Explanatory label | "The original text has not survived; the earliest surviving text is in ⟨language⟩." |
| Not aligned | Versions lack alignment | Statement plus a link to open the other version | "This version is not aligned with ⟨version⟩." |
| Not yet analyzed | No AI analysis for a passage | Neutral statement; never implies absence of relations | "This passage has not been analyzed yet." |
| AI unavailable | Runtime down | Notice; stored results still shown | "AI features are temporarily unavailable. Stored results are still shown." |
| Restricted (public mode) | License forbids display | Statement plus license info | "This text can't be displayed under its license." |
| Server unreachable | API down | Full-page state plus Retry | "Cannot reach the ReligionTexts server." |
| No witness data | No witness transcriptions cover the passage | Neutral statement; never implies the passage is unattested | "No manuscript witness data is available for this passage." |
| No parallels recorded | No source-attested parallels | Neutral statement | "No parallels are recorded for this passage." |

## 17. English, Ukrainian and Russian UI localization

Mandatory from the **first functional UI implementation**, which is the interactive M05 prototype. It is not postponed to M09 (D-012, D-055, L10N-01–L10N-15).

**Mechanics:**
- `.resx` files with `IStringLocalizer` (D-017).
- **[R]** Resources are grouped by feature (Shell, Home, Traditions, Timeline, Reader, Search, Settings, States, AI), plus a *Shared* resource for common terms.
- Keys are semantic (`Reader.VersionSelector.Label`), never English sentences.
- **Whole sentences only.** Never build sentences by concatenating fragments. Use format strings with placeholders, so translators control word order and grammatical case.
- **Plurals:** Ukrainian and Russian have *one / few / many* forms, and `.resx` has no plural support. **[R]** Add a small plural helper that follows the CLDR rules, with keys such as `Works.Count.One`, `.Few`, `.Many` and `.Other`. Example (uk): *21 твір · 22 твори · 25 творів*.
- **Text expansion:** Ukrainian and Russian strings often run 15–30% longer than English. Avoid fixed-width buttons and labels. Test every screen in the longest language.
- **Numbers and modern dates** use the UI culture: en *21,345* · uk/ru *21 345*.
- **Historical dates** use the `HistoricalDate` component with localized patterns **[R]**. A native speaker reviews them (L10N-15):

| Meaning | en | uk | ru |
|---|---|---|---|
| Approximate year | c. 50 CE | бл. 50 р. н. е. | ок. 50 г. н. э. |
| Century | 2nd century BCE | II ст. до н. е. | II в. до н. э. |
| Century range | 1st–2nd century CE | I–II ст. н. е. | I–II вв. н. э. |
| Year range | between 50 and 60 CE | між 50 і 60 рр. н. е. | между 50 и 60 гг. н. э. |
| Terminus ante quem | before 70 CE | до 70 р. н. е. | до 70 г. н. э. |
| Terminus post quem | after 200 BCE | після 200 р. до н. е. | после 200 г. до н. э. |

**Terminology [R]** (L10N-15). The owner reviews the term table before M09. Since 2026-11-06 the table is kept in [TERMINOLOGY.md](TERMINOLOGY.md), §1, with its rows unchanged. That file is the working register of UI terms in English, Ukrainian and Russian: it also holds the terms added in M05, the forms the UI applies, the open questions and the review record. The table is not repeated here.

Localized UI resources, localized bibliographic metadata and religious text translations stay separate (L10N-08). The term table covers **UI terms only**.

## 18. Language selector behavior

- **Location:** the app bar on every page (L10N-04), and also in Settings.
- **Trigger:** shows the current language's native name (on phones, a language icon plus a short code). **No flags**: flags stand for countries, not languages **[R]**.
- **Options:** *English*, *Українська*, *Русский*, each marked with its own `lang` attribute so screen readers pronounce it correctly. The current option shows a check mark and a programmatic checked state.
- **On change:**
  1. Store the UI culture locally.
  2. Apply the culture to the whole UI. A WebAssembly host reloads, keeping the URL.
  3. Return focus to the selector.

  The route, the selected passage and any manual version selection are kept (L10N-05, CLP-06).
- **Interaction with content language:**
  - If the preferred content language is *explicit*, nothing about content changes (D-040).
  - If it *follows* the UI language, the new language becomes the preference for **newly opened works and for search ranking**.
  - **[R]** The work currently open keeps its displayed version, because the URL holds the version key, so the text never jumps unexpectedly. If the new language has a version of the current work, a subtle notice offers to switch.
- **First visit:** browser language detection (L10N-06), with English as the fallback. The detected value is not stored as an explicit choice **[R]**.
  - **As built and verified in M09 stage 5 (Bridge run 20261124-002, task 005; not yet accepted):** a saved explicit choice, then the first of the browser's languages whose primary subtag is en, uk or ru, then English. No IP address or location service is used (ROADMAP M09 item 1 leaves an IP hint as an unapproved proposal). The owner's language policy is not yet approved.
- **Local storage keys [R]:** `rt.ui-culture`, `rt.content-language` (`follow` or a BCP 47 tag), `rt.theme` (`light` | `dark` | `system`), `rt.reader.font-size`, `rt.reader.sections`. Every read and write tolerates storage being unavailable.

## 19. Preferred content language settings

The settings page, section *Languages*:

```
Interface language                 [ English                         ▾ ]
  Language of menus, buttons and messages.

Preferred language of texts        [ Same as interface language (English) ▾ ]
  Used to choose which translation opens first.
  You can always pick another translation or the original text in the reader.
```

- **Options [R]** (A-04, OQ-18):
  1. *Same as interface language* (default).
  2. The UI languages.
  3. Every other language that has at least one publishable text version, such as Ancient Greek, Pali or Classical Chinese.

  Language names are localized, for example `grc` → *Давньогрецька* in Ukrainian. As built in M09 stage 5, the corpus language `pi-Latn` reads *Pali, Latin script (pi-Latn)* (*Палі, латиниця*, *Пали, латиница*) instead of the bare tag.
- **Effect:** applies immediately to newly opened works and to search ranking (SRCH-07). An established reading context is never altered (§18).
- *Same as interface language* restores following the UI language (CLP-03).
- Plain wording, with no jargon such as "content language" in the UI (CLP-10).

## 20. Translation selection and fallback behavior

**Approved order (D-039):** explicit reading-context selection → Preferred Content Language → English → deterministic fallback. **Detailed algorithm [R]** (OQ-17):

```
Given work W, reading context C, preferred content language P, publishable versions V(W):
1. Explicit: if C names version v and v ∈ V(W) → show v.
   If C names a version that is unavailable or restricted → show a notice, continue at 2.
2. Preferred: candidates = versions in V(W) whose language matches P → pick by tie-breakers.
3. English: candidates = English versions in V(W) → pick by tie-breakers; show fallback notice.
4. Deterministic fallback: (a) the curator-designated primary version of W
   (usually the principal original-language edition); else (b) the first version
   ordered by (language tag, version key), ordinal comparison → show fallback notice.
After display, the chosen version key is written to the URL, which fixes the reading context.
```

- **Language matching:** BCP 47 lookup on the primary language subtag (`uk-UA` matches `uk`). Different languages never match: `uk` ≠ `ru`, `he` ≠ `hbo`, `el` ≠ `grc`.
- Steps 2 and 3 consider **any** text version in that language, translation or original-language edition (A-05).
- **Tie-breakers [R]:**
  1. The curator-designated default for that language.
  2. Completeness: a version covering the whole work beats a partial one.
  3. Ordinal order of version key.

  Never "most recently imported", because that is not stable.
- **Fallback notice:** `FallbackNotice`, *info* styling, text plus icon. Example: "No Ukrainian translation is available. Showing: English — ⟨title⟩." with a *Choose another version* action. It can be dismissed for the session, but the language badge always stays (CLP-05).
- **Never silent:** the actual language and version are visible in the header at all times.
- **Entry points set an explicit version:** a search result, a *Translations* entry or a similar-passage link opens that specific version.

## 21. Original-language presentation

- **Labels by kind** (LIB-11):

| Kind | Label |
|---|---|
| Original-language edition | *Original language · ⟨edition⟩* |
| Critical reconstruction | *Critical edition (reconstructed text)* |
| Manuscript transcription | *Manuscript transcription · ⟨siglum⟩* |
| Ancient version | *Ancient translation · ⟨language⟩* |
| Earliest surviving form when the original is lost | *Earliest surviving text · ⟨language⟩* (CLP-09) |

- **RTL:**
  - Hebrew, Aramaic, Syriac and Kharoṣṭhī containers use `dir="rtl"` and align to the start (right) of their column. Phase 1 content is mostly LTR (Greek, Coptic, Pali, Chinese, Sanskrit). Hebrew content arrives in Phase 2 (D-061), but RTL support stays a Phase 1 capability (L10N-11).
  - **[R]** Passage numbers sit on the start (right) side for RTL passages.
  - Inline mixed-direction fragments use `<bdi>` or `dir="auto"`.
- **Fonts:** script-specific stacks selected with `:lang()` (§4). Rendering of combining marks (niqqud, cantillation, polytonic diacritics) is verified in M05 and M09.
- **Display transformations (Future, Could):** toggles that hide Hebrew cantillation or vowel points, or Greek accents, are computed **on the fly** for display. Stored text is never changed (D-027). Default: show the text exactly as stored.
- **Transliteration (Future):** shown only when it comes from a source or from a documented deterministic scheme, and always labeled *transliteration*.
- **Never** translate an original automatically, and **never** generate an "original" with AI (CLP-08, CLP-09).
- **Witness transcriptions** carry the label *Manuscript transcription · ⟨siglum⟩*, never just "original". Their markings follow §12.9.
- **Classical Chinese** is displayed horizontally in Traditional characters, as transcribed. Punctuation added by modern editions is shown as stored and labeled as editorial where the source says so.
- Original-language metadata can be complex, for example *Hebrew, with Aramaic portions*, or *disputed*. Show it as recorded, with uncertainty markers.

## 22. MVP UI scope

| Milestone | UI delivered |
|---|---|
| **M05 UI prototype** (first functional UI implementation, D-055) | Shell (app bar, navigation, language selector, theme toggle); home; tradition page (description, timeline, works list); reader layout with research panel; settings (languages, theme); all state panels; responsive layouts; **en/uk/ru**; light and dark. Clearly labeled demonstration data (INT-03). |
| **M09 first UI release on real data** | Everything from M05 on real data: traditions, tradition pages with timeline and works list, reader (pagination, selection, version selector, fallback notice, Original text, Translations, **Witnesses** and **Parallels** sections, fragmentary transcription display, About this text, font size), settings. The home page shows **Christianity and Buddhism** (D-067). **All ten L10N-14 criteria pass.** |
| **M10** | Global search in the app bar, tradition-scoped search, results page with language filter and preferred-language ranking |
| **M11** | *Similar passages* section |
| **M12** | *AI analysis* section; *How was this generated?* |

**Not shown in the MVP** (D-038):
- Related concepts
- Parallel reading
- Research Workspace
- Resizable panels
- Relationship graphs
- AI chat
- Notes and bookmarks
- Accounts
- Quotations in the right panel (until authentic, sourced content exists)
- Word-level morphology
- Semantic query search
- Diacritic display toggles
- Passage or variant attestation timeline (TL-10)
- Variant apparatus view (TXH-06)
- Word-level translation alignment and alternative word meanings (TRA-03, TRA-04)
- Manuscript image viewer: **not planned for Phases 1–3** (D-066). External archive links only.

## 23. Future Research Workspace

**Vision:** a multi-pane workspace for serious comparative work. It brings together:
- parallel reading of several versions, works and traditions;
- saved research sets and personal notes;
- relationship graphs and concept maps;
- AI-assisted thematic exploration;
- resizable, synchronized panes, with the workspace state saved to the account (Phase 2+).

```
┌ Workspace: ⟨name⟩ ───────────────────────────────────────────────────────────────┐
│ [+ Add pane]  [Sync scrolling ☐]  [Save]                                          │
├───────────────────────┬───────────────────────┬──────────────────────────────────┤
│ Pane 1: ⟨Work/version⟩ │ Pane 2: ⟨Work/version⟩ │ Pane 3: Relationships / Notes /  │
│ (PassageView list)     │ (PassageView list)     │ AI exploration (AI container)    │
└───────────────────────┴───────────────────────┴──────────────────────────────────┘
```

**Constraints already in force, so the MVP does not block it:**
- The reading context can be serialized (URL or state object) and can hold several versions.
- `PassageView`, research sections and `AiContentContainer` work in any pane. No global state may assume a single reader.
- The alignment model supports n:m mappings.
- Preferences and workspace state are designed to move from local storage to the account (D-042).
- Panes show text, witnesses, relationships and notes. There are **no image panes in Phases 1–3** (D-066).

## Owner clarification: origin of parallels (2026-11-20, D-110)

The future Parallels experience must visibly distinguish research-based relationships from AI-proposed candidates and any other origin. For research, show the named study/author and an accessible precise citation/link, preserving multiple attributions. For AI, show an explicit AI label and access to generation provenance. If both apply, preserve both without implying that AI similarity proves a scholarly claim. Use text labels, not color alone, localized in en/uk/ru.

The owner has approved this provenance requirement, **not the UI layout or wording**. A common area with distinguishable groups/labels is permitted; the exact relationship with Similar passages will be reviewed when the relevant UI is designed. See REQUIREMENTS RDR-25 and DECISIONS D-110. No implementation, import, AI execution or release is triggered by this note.
## Planning update after run 20261120-003: D-111 (2026-11-20)

The owner approved a dedicated Text relationships block spanning M11–M12. Source-attested parallels are moved out of M08 acceptance into that block and remain **not implemented**. Earlier dated gap/acceptance tables and pending alternatives concerning parallels are superseded only on this scheduling point. M09 reviews placement/navigation and honest unavailable states, not the full relationship UI. Concept, scenarios, provisional types, evaluation and UI mockup require owner review before the block is implemented. This does not accept M08, approve its entire proposed corpus, waive manuscript metadata/physical locator decisions, authorize sources/AI use, or trigger deployment. See ROADMAP and DECISIONS D-110/D-111.