using System.Text.RegularExpressions;
using ReligionTexts.Application.Contracts.Corpus;

namespace ReligionTexts.Web.Services;

/// <summary>Why a version was chosen when a work was opened without one (D-039).</summary>
public enum SelectionReason
{
    /// <summary>A version in the preferred language of texts.</summary>
    Preferred,

    /// <summary>No version in the preferred language; an English one.</summary>
    English,

    /// <summary>Neither; the deterministic fallback.</summary>
    Fallback,
}

public sealed record VersionChoice(TextVersionSummaryDto Version, SelectionReason Reason);

/// <summary>
/// The version that opens when a work is opened without one (D-039, UI_UX_GUIDELINES §20): a version in the preferred
/// language of texts, else an English one, else a deterministic fallback. A version named in a URL is the explicit
/// reading context and is never chosen again; the reader uses this rule only to check an automatic choice it is told
/// about.
/// </summary>
/// <remarks>
/// It uses only what the rights-filtered catalogue API returns. The API has no curator-designated default and no
/// completeness, so of the §20 tie-breakers only the ordinal order of version keys applies, and the fallback is the first
/// version by (language tag, version key). Languages match on the primary subtag: <c>uk-UA</c> matches <c>uk</c>, and
/// <c>uk</c> never matches <c>ru</c> nor <c>el</c> <c>grc</c>.
/// </remarks>
public static partial class VersionSelection
{
    /// <summary>The query parameter of a reader URL that records the language an automatic choice was made for.</summary>
    public const string AutoParameter = "auto";

    /// <summary>
    /// The query parameter of a reader URL that names the selected passage by its segment key, such as <c>John.6.40</c>
    /// (RDR-05). Segment keys are the stable segment identifiers of a version (DOMAIN_MODEL §6.11), so the link names a
    /// passage of that version only; version-independent work loci come later (M09).
    /// </summary>
    public const string PassageParameter = "passage";

    public static VersionChoice? Choose(IEnumerable<TextVersionSummaryDto> catalogue, string workKey, string preferred)
    {
        var versions = catalogue
            .Where(v => string.Equals(v.WorkKey, workKey, StringComparison.Ordinal))
            .OrderBy(v => v.Key, StringComparer.Ordinal)
            .ToArray();
        if (versions.Length == 0)
        {
            return null;
        }

        if (versions.FirstOrDefault(v => SameLanguage(v.Language, preferred)) is { } match)
        {
            return new VersionChoice(match, SelectionReason.Preferred);
        }

        if (versions.FirstOrDefault(v => SameLanguage(v.Language, "en")) is { } english)
        {
            return new VersionChoice(english, SelectionReason.English);
        }

        var fallback = versions.OrderBy(v => v.Language, StringComparer.Ordinal).ThenBy(v => v.Key, StringComparer.Ordinal).First();
        return new VersionChoice(fallback, SelectionReason.Fallback);
    }

    /// <summary>
    /// Versions in the order UI_UX_GUIDELINES §12.2 lists translations: the preferred language of texts first, then
    /// English, then the rest, each group by (language tag, version key) in ordinal order.
    /// </summary>
    public static IReadOnlyList<TextVersionSummaryDto> OrderForPreference(IEnumerable<TextVersionSummaryDto> versions, string preferred) =>
        versions
            .OrderBy(v => SameLanguage(v.Language, preferred) ? 0 : SameLanguage(v.Language, "en") ? 1 : 2)
            .ThenBy(v => v.Language, StringComparer.Ordinal)
            .ThenBy(v => v.Key, StringComparer.Ordinal)
            .ToArray();

    public static bool SameLanguage(string a, string b) =>
        string.Equals(a.Split('-')[0], b.Split('-')[0], StringComparison.OrdinalIgnoreCase);

    /// <summary>A BCP 47 tag of the form the catalogue uses, such as <c>uk</c>, <c>grc</c> or <c>zh-Hant</c>.</summary>
    public static bool IsLanguageTag(string? value) => value is not null && LanguageTag().IsMatch(value);

    /// <summary>The work entry: opens the version this rule chooses.</summary>
    public static string WorkHref(string workKey) => $"works/{Uri.EscapeDataString(workKey)}/read";

    /// <summary>
    /// A reader URL. <paramref name="autoFor"/> is set only when the version was chosen automatically, for that preferred
    /// language; the reader keeps it on its chapter and page links, so the explanation survives navigation and reload.
    /// <paramref name="passage"/> is the segment key of the selected passage, which is on that page.
    /// </summary>
    public static string ReaderHref(string versionKey, int chapter, int page, string? autoFor, string? passage = null)
    {
        var query = new List<string>(3);
        if (page > 1)
        {
            query.Add($"page={page}");
        }

        if (autoFor is not null)
        {
            query.Add($"{AutoParameter}={Uri.EscapeDataString(autoFor)}");
        }

        if (passage is not null)
        {
            query.Add($"{PassageParameter}={Uri.EscapeDataString(passage)}");
        }

        return $"read/{Uri.EscapeDataString(versionKey)}/{chapter}{(query.Count > 0 ? "?" + string.Join('&', query) : "")}";
    }

    [GeneratedRegex("^[a-z]{2,3}(-[A-Za-z0-9]{2,8})*$")]
    private static partial Regex LanguageTag();
}
