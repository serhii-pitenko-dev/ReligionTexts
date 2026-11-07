using System.Globalization;
using ReligionTexts.Application.Contracts.Corpus;

namespace ReligionTexts.Web.Traditions;

/// <summary>
/// One tradition page planned for Phase 1 (D-059, D-067). Presentation metadata only: the URL key, the symbol and the
/// works the page presents. It is not a domain classification (M05, Bridge run 20261026-002).
/// </summary>
/// <param name="Key">The culture-neutral URL key, <c>/traditions/{Key}</c> (UI_UX_GUIDELINES §7).</param>
/// <param name="Symbol">The monochrome line symbol drawn by <c>TraditionSymbol</c> (OQ-23 recommended default).</param>
/// <param name="WorkKeys">
/// The API work keys this page presents, in display order. A temporary, explicit mapping maintained by hand: no tradition
/// is inferred from titles or text-version names, and a work that is not listed here appears only in the library. It
/// is to be replaced by tradition data from the API once that is separately approved (M07).
/// </param>
public sealed record TraditionPresentation(string Key, TraditionSymbolKind Symbol, IReadOnlyList<string> WorkKeys);

public enum TraditionSymbolKind
{
    Cross,
    DharmaWheel,
}

/// <summary>A work of a tradition page with its readable text versions, as returned by the catalogue API.</summary>
public sealed record TraditionWork(string WorkKey, IReadOnlyList<TextVersionSummaryDto> Versions)
{
    public LocalizedValueDto Title => Versions[0].WorkTitle;
}

/// <summary>The two Phase 1 tradition pages. Names and introductions come from <c>TraditionText</c>.</summary>
public static class TraditionCatalog
{
    private static readonly TraditionPresentation[] Traditions =
    [
        new("buddhism", TraditionSymbolKind.DharmaWheel, WorkKeys: []),
        new("christianity", TraditionSymbolKind.Cross, WorkKeys: ["john"]),
    ];

    public static TraditionPresentation? Find(string key) =>
        Traditions.FirstOrDefault(t => string.Equals(t.Key, key, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The tradition page whose explicit mapping lists this API work key, for the reader's breadcrumb (RDR-06). A work
    /// that no page lists, or that more than one lists, gets none: no tradition is inferred or chosen.
    /// </summary>
    public static TraditionPresentation? ForWork(string workKey)
    {
        var pages = Traditions.Where(t => t.WorkKeys.Contains(workKey, StringComparer.Ordinal)).Take(2).ToArray();
        return pages.Length == 1 ? pages[0] : null;
    }

    /// <summary>
    /// The traditions ordered alphabetically by localized name in the UI culture, a neutral order (OQ-23 recommended
    /// default, a delegated implementation choice). It gives Buddhism, Christianity in en, uk and ru.
    /// </summary>
    public static IReadOnlyList<TraditionPresentation> InDisplayOrder(Func<TraditionPresentation, string> name) =>
        Traditions.OrderBy(name, StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true)).ToArray();

    /// <summary>
    /// The mapped works that the rights-filtered catalogue actually returned, each with its versions. A mapped work the
    /// catalogue does not return (not imported, withdrawn or not authorized for reading) is left out, never synthesized.
    /// </summary>
    public static IReadOnlyList<TraditionWork> WorksIn(TraditionPresentation tradition, IReadOnlyList<TextVersionSummaryDto> catalogue) =>
        tradition.WorkKeys
            .Select(workKey => new TraditionWork(
                workKey,
                catalogue.Where(v => string.Equals(v.WorkKey, workKey, StringComparison.Ordinal))
                    .OrderBy(v => v.Language, StringComparer.Ordinal)
                    .ThenBy(v => v.Key, StringComparer.Ordinal)
                    .ToArray()))
            .Where(work => work.Versions.Count > 0)
            .ToArray();
}
