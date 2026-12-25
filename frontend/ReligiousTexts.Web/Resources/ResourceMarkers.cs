namespace ReligiousTexts.Web.Resources;

// Marker types for IStringLocalizer<T>, one per resource group (UI_UX_GUIDELINES §17). Each has ShellText.resx
// (neutral, English), ShellText.uk.resx and ShellText.ru.resx, and so on.

/// <summary>App bar, layout, language and theme controls.</summary>
public sealed class ShellText;

/// <summary>The home page: the Phase 1 tradition cards.</summary>
public sealed class HomeText;

/// <summary>Tradition names, their editorial introductions and the tradition pages.</summary>
public sealed class TraditionText;

/// <summary>The library page (<c>/library</c>).</summary>
public sealed class LibraryText;

/// <summary>The search page (<c>/search</c>, M10): reference, exact text and phrase search.</summary>
public sealed class SearchText;

/// <summary>The reader and its <i>About this text</i> panel.</summary>
public sealed class ReaderText;

/// <summary>The settings page (<c>/settings</c>).</summary>
public sealed class SettingsText;

/// <summary>Loading, empty, error and not-found states.</summary>
public sealed class StateText;

/// <summary>Terms used on several screens: language names, kinds, counts, uses of the rights model.</summary>
public sealed class SharedText;

/// <summary>The isolated demonstrations (INT-03), such as the fragmentary-transcription page and its marking labels.</summary>
public sealed class DemoText;

/// <summary>
/// Strings that MudBlazor components render themselves, such as the accessible names of the pagination buttons. The keys
/// are MudBlazor's own; <see cref="Localization.MudBlazorLocalizer"/> passes them on.
/// </summary>
public sealed class MudBlazorText;

/// <summary>The collection pages (<c>/collections</c> and <c>/collections/{key}</c>, M07-B).</summary>
public sealed class CollectionText;

public sealed class WitnessText;
