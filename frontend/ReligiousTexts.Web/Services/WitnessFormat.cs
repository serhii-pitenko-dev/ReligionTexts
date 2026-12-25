using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Localization;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Contracts.Sources;
using ReligiousTexts.Application.Contracts.TextualHistory;
using ReligiousTexts.Web.Resources;

namespace ReligiousTexts.Web.Services;

/// <summary>
/// Shared wording and addresses of the witness cards and pages (ROADMAP M09 stage 4). Nothing here infers a fact: a date
/// is the recorded claim's own years, a status is the API's, a link is one the bibliography records.
/// </summary>
public static partial class WitnessFormat
{
    /// <summary>The attestation states of the witness passage API, in the order of TERMINOLOGY (TXH-02), with OutsideImportedScope last.</summary>
    public static readonly IReadOnlyList<string> States =
    [
        "PresentInSurvivingText",
        "AbsentWhereCorrespondingTextSurvives",
        "PhysicallyMissingOrDamaged",
        "OutsideManuscriptCoverage",
        "InsufficientEvidence",
        "OutsideImportedScope",
    ];

    /// <summary>The icon of a state: each state has its own shape, and its name is always written next to it.</summary>
    public static string StateIcon(string state) => state switch
    {
        "PresentInSurvivingText" => MudBlazor.Icons.Material.Filled.Circle,
        "AbsentWhereCorrespondingTextSurvives" => MudBlazor.Icons.Material.Outlined.RemoveCircleOutline,
        "PhysicallyMissingOrDamaged" => MudBlazor.Icons.Material.Outlined.DataUsage,
        "OutsideManuscriptCoverage" => MudBlazor.Icons.Material.Outlined.CropFree,
        "InsufficientEvidence" => MudBlazor.Icons.Material.Outlined.HelpOutline,
        _ => MudBlazor.Icons.Material.Outlined.Block,
    };

    /// <summary>The state's name, or the API's own value when this page does not know it (never a guessed name).</summary>
    public static string StateName(IStringLocalizer<WitnessText> t, string state) =>
        t[$"State.{state}"] is { ResourceNotFound: false } name ? name.Value : state;

    /// <summary>What a state means for this locus; empty when the state needs no explanation or is unknown.</summary>
    public static string StateHelp(IStringLocalizer<WitnessText> t, string state) =>
        t[$"State.{state}.Help"] is { ResourceNotFound: false } help ? help.Value : "";

    /// <summary>
    /// The years of a recorded date, such as "200–225 CE": the claim's own earliest and latest years, never narrowed. Empty
    /// when the claim records no years; the source's expression is always shown beside it.
    /// </summary>
    public static string Years(IStringLocalizer<WitnessText> t, HistoricalDateDto date)
    {
        if (date.Earliest is not { } earliest)
        {
            return date.Latest is { } only ? Year(t, only) : "";
        }

        var latest = date.Latest ?? earliest;
        var text = earliest.Astronomical == latest.Astronomical ? Year(t, earliest)
            : earliest.Era == latest.Era ? t["Date.Range", Number(earliest.Year), Number(latest.Year), Era(t, latest.Era)]
            : t["Date.RangeEras", Year(t, earliest), Year(t, latest)];
        return date.Circa ? t["Date.Circa", text] : text;
    }

    private static string Year(IStringLocalizer<WitnessText> t, HistoricalYearDto year) => t["Date.Year", Number(year.Year), Era(t, year.Era)];

    private static string Number(int year) => year.ToString(CultureInfo.InvariantCulture);

    private static string Era(IStringLocalizer<WitnessText> t, string era) =>
        t[$"Era.{era}"] is { ResourceNotFound: false } name ? name.Value : era;

    /// <summary>True when the recorded claims give different years; then every claim is shown and none is preferred.</summary>
    public static bool DatesDiffer(IReadOnlyList<WitnessDateClaimDto> claims) =>
        claims.Select(c => (c.Date.Earliest?.Astronomical, c.Date.Latest?.Astronomical)).Distinct().Count() > 1;

    /// <summary>
    /// The language of a claim's expression: that of the work it is quoted from (the first citation's title language), or
    /// null when no citation names one.
    /// </summary>
    public static string? ExpressionLanguage(WitnessDateClaimDto claim) =>
        claim.Citations.FirstOrDefault()?.Reference.TitleLanguage;

    /// <summary>
    /// The bibliography's links for a citation. A reference whose links name catalogue documents (the INTF's docID) gives
    /// only the link of the document the citation's locator names; any other reference gives all its links.
    /// </summary>
    public static IReadOnlyList<BibliographicLinkDto> LinksFor(CitationDto citation, IReadOnlyList<BibliographicReferenceDto>? bibliography)
    {
        if (bibliography?.FirstOrDefault(r => r.Key == citation.Reference.Key) is not { } reference)
        {
            return [];
        }

        var document = DocId().Match(citation.Locator);
        if (document.Success)
        {
            var id = document.Groups[1].Value;
            var named = reference.Links.Where(l => l.Url.Contains($"docID={id}&", StringComparison.Ordinal) || l.Url.EndsWith($"docID={id}", StringComparison.Ordinal)).ToList();
            if (named.Count > 0)
            {
                return named;
            }
        }

        return reference.Links;
    }

    /// <summary>The chapter of a Book.chapter.verse locus, or null.</summary>
    public static int? Chapter(string locus) => Locus().Match(locus) is { Success: true } m && int.TryParse(m.Groups[2].Value, out var c) ? c : null;

    /// <summary>The verse of a Book.chapter.verse locus, or null.</summary>
    public static string? Verse(string locus) => Locus().Match(locus) is { Success: true } m ? m.Groups[3].Value : null;

    /// <summary>The book component of a Book.chapter.verse locus, or null.</summary>
    public static string? Book(string locus) => Locus().Match(locus) is { Success: true } m ? m.Groups[1].Value : null;

    /// <summary>True for a Book.chapter.verse locus.</summary>
    public static bool IsLocus(string? locus) => locus is not null && Locus().IsMatch(locus);

    /// <summary>
    /// The witness details page, with the work and locus it was opened from and the reader page to return to.
    /// </summary>
    public static string DetailsHref(string witnessKey, string? workKey, string? locus, string? back)
    {
        var query = new List<string>(3);
        if (workKey is not null)
        {
            query.Add($"work={Uri.EscapeDataString(workKey)}");
        }

        if (locus is not null)
        {
            query.Add($"locus={Uri.EscapeDataString(locus)}");
        }

        if (SafeBack(back) is { } safe)
        {
            query.Add($"back={Uri.EscapeDataString(safe)}");
        }

        return $"witnesses/{Uri.EscapeDataString(witnessKey)}{(query.Count > 0 ? "?" + string.Join('&', query) : "")}";
    }

    /// <summary>The transcription of one chapter of a work in one witness, at a locus.</summary>
    public static string ChapterHref(string witnessKey, string workKey, int chapter, string? locus, string? back)
    {
        var query = new List<string>(2);
        if (locus is not null)
        {
            query.Add($"locus={Uri.EscapeDataString(locus)}");
        }

        if (SafeBack(back) is { } safe)
        {
            query.Add($"back={Uri.EscapeDataString(safe)}");
        }

        return $"witnesses/{Uri.EscapeDataString(witnessKey)}/{Uri.EscapeDataString(workKey)}/{chapter}{(query.Count > 0 ? "?" + string.Join('&', query) : "")}";
    }

    /// <summary>
    /// A return address, kept only when it is a relative reader address of this site (<c>read/{version}[/{chapter}][?query]</c>)
    /// or, since M10 (Bridge run 20261129-001), a relative search address (<c>search?query</c>) of a search result, so the
    /// parameter can never send the reader elsewhere.
    /// </summary>
    public static string? SafeBack(string? back) => back is not null && Back().IsMatch(back) ? back : null;

    /// <summary>Whether a kept return address goes back to search results rather than to a passage in the reader.</summary>
    public static bool IsSearchBack(string? back) => SafeBack(back) is { } safe && safe.StartsWith("search", StringComparison.Ordinal);

    /// <summary>The element id of a locus row on the transcription page.</summary>
    public static string RowId(string locus) => "locus-" + locus.Replace('.', '-');

    [GeneratedRegex(@"\bdocID (\d+)\b")]
    private static partial Regex DocId();

    [GeneratedRegex(@"^([A-Za-z0-9]+)\.(\d+)\.(\d+)$")]
    private static partial Regex Locus();

    [GeneratedRegex(@"^(read/[A-Za-z0-9._~-]+(/\d+)?|search)(\?[A-Za-z0-9._~%=&,+-]*)?$")]
    private static partial Regex Back();
}
