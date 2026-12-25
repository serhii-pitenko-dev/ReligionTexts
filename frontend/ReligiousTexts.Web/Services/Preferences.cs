using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ReligiousTexts.Web.Services;

/// <summary>The theme choice (UI_UX_GUIDELINES §3). <see cref="System"/> follows the OS or browser setting.</summary>
public enum ThemePreference
{
    Light,
    Dark,
    System,
}

/// <summary>
/// The UI language, the theme, the preferred language of texts and the reading text size, stored in browser local storage
/// (R-17, UI_UX_GUIDELINES §3, §4, §18, §19), through <c>wwwroot/js/preferences.js</c>. One instance holds the state for
/// the app bar, the settings page, the work entry and the reader, so all of them always show the same choice.
/// </summary>
public sealed class Preferences(IJSRuntime js, NavigationManager navigation)
{
    /// <summary>
    /// The supported UI cultures in selector order (D-012): the one ordered list of languages. The interface language
    /// selectors (app bar, settings) list it in this order, and the order of text versions follows it
    /// (<see cref="VersionSelection.OrderForPreference"/>, ROADMAP M09 item 2, owner decision of 2026-11-25), so reordering
    /// it here reorders both. <c>wwwroot/js/preferences.js</c> keeps the same tags only as the set of supported values,
    /// for before the app starts; its order has no effect.
    /// </summary>
    public static readonly IReadOnlyList<string> Cultures = ["en", "uk", "ru"];

    /// <summary>The reading text sizes in px at the browser's default text size, smallest first (RDR-13, UI_UX_GUIDELINES §4).</summary>
    public static readonly IReadOnlyList<int> ReadingSizes = [16, 18, 20, 22, 24, 28];

    public const int DefaultReadingSize = 18;

    /// <summary>The stored value of "Same as interface language" (UI_UX_GUIDELINES §18: <c>follow</c> or a tag).</summary>
    private const string FollowInterface = "follow";

    /// <summary>The culture applied at startup; see Program.cs.</summary>
    public static string CurrentCulture => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    public ThemePreference Theme { get; private set; } = ThemePreference.System;

    /// <summary>Whether the OS or browser currently asks for a dark theme.</summary>
    public bool SystemDark { get; private set; }

    public bool IsDark => Theme == ThemePreference.Dark || (Theme == ThemePreference.System && SystemDark);

    /// <summary>
    /// The explicitly chosen preferred language of texts (a BCP 47 tag), or null for "Same as interface language", the
    /// default (D-040). Changing the UI language never changes an explicit choice.
    /// </summary>
    public string? ContentLanguage { get; private set; }

    /// <summary>The language a version is chosen for when a work is opened: the explicit choice, else the UI language.</summary>
    public string PreferredContentLanguage => ContentLanguage ?? CurrentCulture;

    /// <summary>
    /// The reading text size in px, one of <see cref="ReadingSizes"/>. It applies to the reading text through the CSS
    /// variable <c>--rt-reading-size</c>, which research-panel excerpts are to use as well; the UI chrome keeps its sizes.
    /// </summary>
    public int ReadingSize { get; private set; } = DefaultReadingSize;

    /// <summary>False when the browser does not keep choices, so they last only until the page reloads.</summary>
    public bool StorageAvailable { get; private set; } = true;

    /// <summary>
    /// Raised when the theme choice, the system setting, the preferred language of texts or the reading text size changes.
    /// </summary>
    public event Action? Changed;

    /// <summary>Reads the stored choices and starts following the system setting. Called once, before the app starts.</summary>
    public async Task InitializeAsync()
    {
        Theme = ParseTheme(await js.InvokeAsync<string>("rtPreferences.getTheme"));
        var content = await js.InvokeAsync<string>("rtPreferences.getContentLanguage");
        ContentLanguage = content == FollowInterface ? null : content;
        ReadingSize = await js.InvokeAsync<int>("rtPreferences.getReadingSize");
        SystemDark = await js.InvokeAsync<bool>("rtPreferences.isSystemDark");
        StorageAvailable = await js.InvokeAsync<bool>("rtPreferences.isStorageAvailable");
        await js.InvokeVoidAsync("rtPreferences.watchSystemTheme", DotNetObjectReference.Create(this));
    }

    public ValueTask<string> GetCultureAsync() => js.InvokeAsync<string>("rtPreferences.getCulture");

    /// <summary>
    /// Stores the culture and reloads the same URL in it, replacing the history entry, so the route, chapter and page
    /// are kept (UI_UX_GUIDELINES §18). After the reload, focus returns to the first displayed element among the
    /// space-separated ids in <paramref name="focusTarget"/>. Returns false, without reloading, when the browser could
    /// not store the choice: the reload would lose it.
    /// </summary>
    public async Task<bool> ChangeCultureAsync(string culture, string focusTarget)
    {
        if (culture == CurrentCulture)
        {
            return true;
        }

        if (!await js.InvokeAsync<bool>("rtPreferences.setCulture", culture, focusTarget))
        {
            StorageAvailable = false;
            return false;
        }

        navigation.NavigateTo(navigation.Uri, forceLoad: true, replace: true);
        return true;
    }

    /// <summary>Applies the theme at once and stores it. The app bar toggle passes Light or Dark, which ends System.</summary>
    public async Task SetThemeAsync(ThemePreference theme)
    {
        Theme = theme;
        if (!await js.InvokeAsync<bool>("rtPreferences.setTheme", theme.ToString().ToLowerInvariant()))
        {
            StorageAvailable = false;
        }

        Changed?.Invoke();
    }

    /// <summary>
    /// Applies and stores the preferred language of texts: a language tag, or null for "Same as interface language". It
    /// only affects works opened afterwards; a reading context already in a URL is never changed (§18).
    /// </summary>
    public async Task SetContentLanguageAsync(string? language)
    {
        ContentLanguage = language;
        if (!await js.InvokeAsync<bool>("rtPreferences.setContentLanguage", language ?? FollowInterface))
        {
            StorageAvailable = false;
        }

        Changed?.Invoke();
    }

    /// <summary>
    /// Applies the reading text size at once, on every page, and stores it. Returns false when the browser did not keep it,
    /// so it lasts only until the page reloads. Nothing else changes: no navigation, no reload.
    /// </summary>
    public async Task<bool> SetReadingSizeAsync(int size)
    {
        if (!ReadingSizes.Contains(size))
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "Not a reading text size.");
        }

        ReadingSize = size;
        var stored = await js.InvokeAsync<bool>("rtPreferences.setReadingSize", size);
        if (!stored)
        {
            StorageAvailable = false;
        }

        Changed?.Invoke();
        return stored;
    }

    [JSInvokable]
    public void OnSystemThemeChanged(bool dark)
    {
        SystemDark = dark;
        Changed?.Invoke();
    }

    /// <summary>Moves focus back to the language control after a language change reloaded the page.</summary>
    public ValueTask RestoreFocusAsync() => js.InvokeVoidAsync("rtPreferences.restoreFocus");

    public ValueTask ScrollToTopAsync() => js.InvokeVoidAsync("rtPreferences.scrollToTop");

    private static ThemePreference ParseTheme(string? value) => value switch
    {
        "light" => ThemePreference.Light,
        "dark" => ThemePreference.Dark,
        _ => ThemePreference.System,
    };
}
