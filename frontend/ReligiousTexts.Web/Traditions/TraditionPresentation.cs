using System.Globalization;
using ReligiousTexts.Application.Contracts.Library;

namespace ReligiousTexts.Web.Traditions;

public enum TraditionSymbolKind
{
    Cross,
    DharmaWheel,
}

/// <summary>
/// How this UI presents a tradition from the catalogue API: its line symbol and the order of the tradition list. Which
/// traditions exist, their names and the works listed under them come only from the catalogue API (M07-A); nothing here
/// decides them, and no tradition is inferred from titles or text-version names.
/// </summary>
public static class TraditionPresentation
{
    /// <summary>
    /// The monochrome line symbol drawn by <c>TraditionSymbol</c> for a catalogue key (OQ-23 recommended default), or
    /// null for a key this UI has no symbol for: such a tradition is still listed, with its name only.
    /// </summary>
    public static TraditionSymbolKind? SymbolFor(string key) => key switch
    {
        "buddhism" => TraditionSymbolKind.DharmaWheel,
        "christianity" => TraditionSymbolKind.Cross,
        _ => null,
    };

    /// <summary>
    /// The traditions ordered alphabetically by the name the API returned, in the UI culture, then by key: a neutral
    /// order (OQ-23 recommended default, a delegated implementation choice). It gives Buddhism, Christianity in en, uk
    /// and ru.
    /// </summary>
    public static IReadOnlyList<TraditionSummaryDto> InDisplayOrder(IEnumerable<TraditionSummaryDto> traditions) =>
        traditions
            .OrderBy(t => t.Name.Value, StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true))
            .ThenBy(t => t.Key, StringComparer.Ordinal)
            .ToArray();

    /// <summary>
    /// The traditions in the order of the header navigation: Christianity, then Buddhism, as the owner set for the header
    /// (Bridge run 20261129-002, task 001); any other key follows in <see cref="InDisplayOrder"/>. Only the header uses
    /// this order; the home page and the other lists keep <see cref="InDisplayOrder"/>.
    /// </summary>
    public static IReadOnlyList<TraditionSummaryDto> InHeaderOrder(IEnumerable<TraditionSummaryDto> traditions) =>
        InDisplayOrder(traditions)
            .OrderBy(t => t.Key switch { "christianity" => 0, "buddhism" => 1, _ => 2 })
            .ToArray();

    /// <summary>The URL of a tradition page, <c>/traditions/{key}</c> (UI_UX_GUIDELINES §7).</summary>
    public static string Href(string key) => $"traditions/{Uri.EscapeDataString(key)}";
}
