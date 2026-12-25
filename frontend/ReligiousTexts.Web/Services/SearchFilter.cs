namespace ReligiousTexts.Web.Services;

/// <summary>
/// The scope and content-language filter of a search (M10, SRCH-08, SRCH-10), as the search page's URL and the search API
/// take them: <c>tradition</c> or <c>work</c> (a key; neither for the whole library) and <c>languages</c> (content
/// language tags separated by commas; none for all languages). The API decides what they match (RFC 4647 basic
/// filtering) and only ever narrows the rights selection with them.
/// </summary>
/// <param name="ScopeKind"><c>global</c>, <c>tradition</c> or <c>work</c>.</param>
/// <param name="ScopeKey">The tradition or work key; null for the whole library.</param>
/// <param name="Languages">The tags joined by commas, in the order chosen, without repeats; empty for all languages.</param>
public sealed record SearchFilter(string ScopeKind, string? ScopeKey, string Languages)
{
    public static readonly SearchFilter Everything = new("global", null, "");

    public bool AllLanguages => Languages.Length == 0;

    public bool IsGlobal => ScopeKind == "global";

    public IReadOnlyList<string> LanguageList => AllLanguages ? [] : Languages.Split(',');

    /// <summary>The scope as one value: <c>global</c>, <c>tradition:{key}</c> or <c>work:{key}</c> (the scope selector's value).</summary>
    public string ScopeValue => IsGlobal ? "global" : $"{ScopeKind}:{ScopeKey}";

    /// <summary>
    /// The filter of a URL. A tradition wins over a work when a hand-written URL has both (the page never writes both);
    /// <c>all</c> or no tags is every language.
    /// </summary>
    public static SearchFilter FromUrl(string? tradition, string? work, string? languages)
    {
        var tags = JoinLanguages((languages ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !string.Equals(t, "all", StringComparison.OrdinalIgnoreCase)));
        if (!string.IsNullOrWhiteSpace(tradition))
        {
            return new SearchFilter("tradition", tradition.Trim(), tags);
        }

        return !string.IsNullOrWhiteSpace(work) ? new SearchFilter("work", work.Trim(), tags) : new SearchFilter("global", null, tags);
    }

    /// <summary>Tags in the order given, without repeats (case ignored), joined by commas.</summary>
    public static string JoinLanguages(IEnumerable<string> tags) => string.Join(',', tags.Distinct(StringComparer.OrdinalIgnoreCase));

    public SearchFilter WithScope(string value)
    {
        var colon = value.IndexOf(':');
        return colon > 0 && value[..colon] is "tradition" or "work"
            ? this with { ScopeKind = value[..colon], ScopeKey = value[(colon + 1)..] }
            : this with { ScopeKind = "global", ScopeKey = null };
    }

    public SearchFilter WithLanguages(IEnumerable<string> tags) => this with { Languages = JoinLanguages(tags) };

    /// <summary>The query-string part for the API and the page URL: <c>&amp;languages=…</c>, <c>&amp;tradition=…</c> or <c>&amp;work=…</c>.</summary>
    public string Query()
    {
        var query = AllLanguages ? "" : $"&languages={Uri.EscapeDataString(Languages)}";
        return IsGlobal ? query : $"{query}&{ScopeKind}={Uri.EscapeDataString(ScopeKey ?? "")}";
    }
}

/// <summary>
/// A search submitted on another page (the tradition page's search box) that /search is to carry out as if submitted
/// there: a reference that resolves to one passage opens the reader at once. The hand-off is taken once, by the next
/// search page, so Back to that page, or a reload, shows the result and never opens the reader again.
/// </summary>
public sealed class SearchSubmission
{
    private bool _pending;

    public void Submit() => _pending = true;

    public bool Take()
    {
        var pending = _pending;
        _pending = false;
        return pending;
    }
}

/// <summary>
/// The search mode that the app-bar search field (UI_UX_GUIDELINES §7; M10, D-118, Bridge run 20261129-001) submits, chosen
/// from the form of the query only. The query itself is never changed (SRCH-09), and the search page shows the mode, where
/// it can be changed: words in quotation marks are a phrase; a reference form (an optional name followed by a number, a
/// chapter and verse, or a range, such as <c>John 3:16</c>, <c>Ин 3:16–18</c>, <c>Dhp 183</c> or <c>SN 22.59</c>) is a
/// reference; anything else searches the full text.
/// </summary>
public static partial class GlobalSearch
{
    private const string OpeningQuotes = "\"“”„«‘‚";
    private const string ClosingQuotes = "\"“”»‘’";

    public static string Mode(string query)
    {
        var trimmed = query.Trim();
        if (trimmed.Length >= 3 && OpeningQuotes.Contains(trimmed[0]) && ClosingQuotes.Contains(trimmed[^1]))
        {
            return "phrase";
        }

        return ReferenceForm().IsMatch(trimmed) ? "reference" : "fulltext";
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"^(\d\s*)?(\p{L}[\p{L}\p{M}.]*(\s+\p{L}[\p{L}\p{M}.]*)*\s*)?\d+(\s*[:.,]\s*\d+)?(\s*[-–—]\s*\d+(\s*[:.]\s*\d+)?)?$")]
    private static partial System.Text.RegularExpressions.Regex ReferenceForm();
}
