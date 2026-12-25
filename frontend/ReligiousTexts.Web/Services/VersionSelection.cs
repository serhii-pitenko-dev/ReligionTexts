using System.Text.RegularExpressions;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Library;

namespace ReligiousTexts.Web.Services;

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
    /// Versions in the owner's order (ROADMAP M09 item 2, decision of 2026-11-25), for the tradition, library and
    /// collection lists, the reader's version selector and Translations: the preferred language of texts first (the
    /// explicit choice, else the UI language, as the caller passes it), then the other languages in the order of the
    /// interface language selector (<see cref="Preferences.Cultures"/>), then the languages that selector does not list,
    /// in the order they first appear. Within a language the given order is kept (the sort is stable), and no version is
    /// left out. Languages match on the primary subtag, as in <see cref="SameLanguage"/>; English has no place of its own.
    /// </summary>
    public static IReadOnlyList<TextVersionSummaryDto> OrderForPreference(IEnumerable<TextVersionSummaryDto> versions, string preferred)
    {
        var list = versions.ToList();
        var unlisted = list.Select(v => PrimarySubtag(v.Language))
            .Where(primary => !Preferences.Cultures.Any(c => SameLanguage(c, primary)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        int Rank(string language)
        {
            if (SameLanguage(language, preferred))
            {
                return 0;
            }

            for (var i = 0; i < Preferences.Cultures.Count; i++)
            {
                if (SameLanguage(language, Preferences.Cultures[i]))
                {
                    return 1 + i;
                }
            }

            return 1 + Preferences.Cultures.Count + unlisted.FindIndex(u => SameLanguage(u, language));
        }

        // Enumerable.OrderBy is a stable sort: versions of one language keep their order.
        return list.OrderBy(v => Rank(v.Language)).ToArray();
    }

    /// <summary>
    /// The passage of <paramref name="targetKey"/> that the reference alignment gives at the reference of
    /// <paramref name="passageKey"/> of <paramref name="shownKey"/> (RDR-07 acceptance 2), or null when it gives none: either
    /// version is not aligned, or the target has no passage there. A passage at several loci, or several target passages
    /// at one, give the first in reference order. A shared locus is a reference correspondence, not a claim that the texts
    /// are equivalent.
    /// </summary>
    public static string? MappedPassage(ReferenceAlignmentDto alignment, string shownKey, string passageKey, string targetKey)
    {
        var shown = ColumnOf(alignment, shownKey);
        var target = ColumnOf(alignment, targetKey);
        if (shown < 0 || target < 0)
        {
            return null;
        }

        return alignment.Rows.Where(r => r.Segments[shown].Contains(passageKey)).SelectMany(r => r.Segments[target]).FirstOrDefault();
    }

    /// <summary>The column of a version in the alignment's rows, or -1 when it is not aligned.</summary>
    public static int ColumnOf(ReferenceAlignmentDto alignment, string versionKey)
    {
        for (var i = 0; i < alignment.Versions.Count; i++)
        {
            if (alignment.Versions[i].TextVersionKey == versionKey)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>The number of passages on one reader page; a passage's page follows from its sequence in its division.</summary>
    public const int ReaderPageSize = 30;

    /// <summary>
    /// A link to one passage of a version without its chapter (a version switch, a Translations link): the reader finds
    /// the passage's division from the version's locators and replaces the address with the full one,
    /// <c>read/{version}/{chapter}?page=…&amp;passage=…</c>, which is the deep link that is kept.
    /// </summary>
    public static string PassageHref(string versionKey, string passage) =>
        $"read/{Uri.EscapeDataString(versionKey)}?{PassageParameter}={Uri.EscapeDataString(passage)}";

    private static string PrimarySubtag(string tag) => tag.Split('-')[0];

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
