using System.Globalization;
using System.Text.RegularExpressions;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Contracts.SimilarPassages;
using ReligiousTexts.Application.Contracts.Sources;
using ReligiousTexts.Application.Contracts.TextualHistory;

namespace ReligiousTexts.Web.Services;

/// <summary>One passage of another version, read through the reader API (its server checks PrivateReading, D-094).</summary>
/// <param name="Outcome"><c>Ok</c> with the segment, or why there is none.</param>
/// <param name="Language">The version's text language, as the reader page gives it.</param>
/// <param name="Division">The division (chapter) the segment is in, for its reference and its exact reader address.</param>
public sealed record PassageText(ApiOutcome Outcome, SegmentDto? Segment, string? Language, DivisionDto? Division = null)
{
    /// <summary>
    /// The reader address of exactly this passage in its version: chapter, page and passage, the deep link the reader keeps
    /// (ROADMAP M09 stage 3, the Translations requirement of 2026-11-25). Null without the segment.
    /// </summary>
    public string? Href(string versionKey) => Segment is { } segment && Division is { } division
        ? VersionSelection.ReaderHref(versionKey, division.Ordinal, (segment.Sequence - division.FirstSequence) / VersionSelection.ReaderPageSize + 1, null, segment.Key)
        : null;
}

/// <summary>
/// The requests of the research panel and the witness pages (ROADMAP M09 stages 3 and 4), shared by every copy of the panel
/// (beside the text and in the sheet), so that each is made once. Every result is keyed by what it describes (a version, a
/// segment, a locus range), never by "the current passage": a late answer to an earlier passage fills only its own entry
/// and can never be shown for another passage. A failed or unreachable answer is not kept, so asking again retries it.
/// Nothing is stored beyond this browser tab; the texts are those this copy may show for private reading.
/// </summary>
public sealed partial class ResearchData(ReaderApi api)
{
    private readonly Dictionary<string, Task<ApiResult<SegmentLocatorsDto>>> _locators = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Version, string Segment), Task<PassageText>> _texts = [];
    private readonly Dictionary<(string Work, string From, string To), Task<ApiResult<WitnessPassageDto>>> _witnessPassages = [];
    private readonly Dictionary<string, Task<ApiResult<ReferenceAlignmentDto>>> _alignments = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Task<ApiResult<WorkDatesDto>>> _workDates = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Task<ApiResult<WitnessRecordsDto>>> _witnessRecords = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Task<ApiResult<IReadOnlyList<BibliographicReferenceDto>>>> _bibliography = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Version, string Segment, string Ui), Task<ApiResult<SimilarPassagesDto>>> _similar = [];

    /// <summary>
    /// The model whose suggestions the reader chose last (M11), kept for this tab so that the choice stays when another
    /// passage is selected; null until one is chosen, and then the API's default model (D-123) is shown.
    /// </summary>
    public string? SimilarModel { get; set; }

    /// <summary>
    /// The prepared similarity results of one passage (M11, model suggestions). An answer that the analysis results could
    /// not be read (unreachable or failed) is not kept, so selecting the passage again asks again.
    /// </summary>
    public Task<ApiResult<SimilarPassagesDto>> SimilarAsync(string versionKey, string segmentKey) =>
        Cached(_similar, (versionKey, segmentKey, Ui), () => api.GetSimilarPassagesAsync(versionKey, segmentKey, Ui, CancellationToken.None),
            result => result.Outcome == ApiOutcome.NotFound
                || result is { Outcome: ApiOutcome.Ok, Value: { } value } && !(value.State == "Unavailable" && value.Reason is "Unreachable" or "Failed"));

    /// <summary>Forgets the similarity results of one passage, so that the next request asks the API again (the retry button).</summary>
    public void ForgetSimilar(string versionKey, string segmentKey) => _similar.Remove((versionKey, segmentKey, Ui));

    /// <summary>The locators of a version in its work's canonical scheme: division, sequence and locus of every segment.</summary>
    public Task<ApiResult<SegmentLocatorsDto>> LocatorsAsync(string versionKey) =>
        Cached(_locators, versionKey, () => api.GetLocatorsAsync(versionKey, CancellationToken.None), Keep);

    /// <summary>
    /// The exact segment <paramref name="segmentKey"/> of <paramref name="versionKey"/>: its division and sequence come from
    /// the locators, and the reader API serves that one segment. The text is exactly as stored.
    /// </summary>
    public Task<PassageText> PassageAsync(string versionKey, string segmentKey) =>
        Cached(_texts, (versionKey, segmentKey), async () =>
        {
            var locators = await LocatorsAsync(versionKey);
            if (locators is not { Outcome: ApiOutcome.Ok, Value: { } value })
            {
                return new PassageText(locators.Outcome, null, null);
            }

            if (value.Locators.FirstOrDefault(l => l.SegmentKey == segmentKey) is not { } locator)
            {
                return new PassageText(ApiOutcome.NotFound, null, null);
            }

            var page = await api.GetReaderPageAsync(versionKey, locator.Division, locator.Sequence - 1, 1, Ui, CancellationToken.None);
            if (page is not { Outcome: ApiOutcome.Ok, Value: { } reader })
            {
                return new PassageText(page.Outcome, null, null);
            }

            return reader.Segments.FirstOrDefault(s => s.Key == segmentKey) is { } segment
                ? new PassageText(ApiOutcome.Ok, segment, reader.Language, reader.Division)
                : new PassageText(ApiOutcome.NotFound, null, null);
        }, result => result.Outcome is ApiOutcome.Ok or ApiOutcome.NotFound);

    /// <summary>A passage of a work in its manuscript witnesses; <paramref name="from"/> and <paramref name="to"/> are Book.chapter.verse.</summary>
    public Task<ApiResult<WitnessPassageDto>> WitnessPassageAsync(string workKey, string from, string to) =>
        Cached(_witnessPassages, (workKey, from, to), () => api.GetWitnessPassageAsync(workKey, from, to, CancellationToken.None), Keep);

    /// <summary>The reference alignment of a work (M08): its loci in the canonical scheme, for the chapters of the witness pages.</summary>
    public Task<ApiResult<ReferenceAlignmentDto>> AlignmentAsync(string workKey) =>
        Cached(_alignments, workKey, () => api.GetAlignmentAsync(workKey, CancellationToken.None), Keep);

    /// <summary>The recorded witnesses with their holdings and production date claims.</summary>
    public Task<ApiResult<WitnessRecordsDto>> WitnessRecordsAsync() =>
        Cached(_witnessRecords, "", () => api.GetWitnessRecordsAsync(CancellationToken.None), Keep);

    /// <summary>The work's own dating hypotheses, in the UI language for the work title.</summary>
    public Task<ApiResult<WorkDatesDto>> WorkDatesAsync(string workKey) =>
        Cached(_workDates, $"{workKey}|{Ui}", () => api.GetWorkDatesAsync(workKey, Ui, CancellationToken.None), Keep);

    /// <summary>The bibliographic references, for the external links of citations. The response is the same in every UI language.</summary>
    public Task<ApiResult<IReadOnlyList<BibliographicReferenceDto>>> BibliographyAsync() =>
        Cached(_bibliography, "", () => api.GetBibliographyAsync(Ui, CancellationToken.None), Keep);

    /// <summary>
    /// The range of Book.chapter.verse loci by which the witness passage of a segment is asked for. The loci are those of
    /// the shown version's locators in the work's canonical scheme when that scheme has the form Book.chapter.verse (the
    /// New Testament books). Otherwise the segment's own key is used when it has that form (Dhp.1.1, or Dhp.4.58-59 as
    /// Dhp.4.58 to Dhp.4.59): the witness API lists the witnesses of the whole work whatever the range, so its answer
    /// still says whether this copy holds any witness transcription of the work. Null when neither has the form.
    /// </summary>
    public static (string From, string To)? WitnessRange(SegmentLocatorsDto? locators, string segmentKey)
    {
        if (locators is { Syntax: "BookChapterVerse" })
        {
            var loci = locators.Locators.Where(l => l.SegmentKey == segmentKey && Bcv().IsMatch(l.Locus)).OrderBy(l => l.SortKey).ToList();
            if (loci.Count > 0)
            {
                return (loci[0].Locus, loci[^1].Locus);
            }
        }

        var match = BcvKey().Match(segmentKey);
        if (!match.Success)
        {
            return null;
        }

        var start = $"{match.Groups[1].Value}.{match.Groups[2].Value}.{match.Groups[3].Value}";
        return match.Groups[4].Success ? (start, $"{match.Groups[1].Value}.{match.Groups[2].Value}.{match.Groups[4].Value}") : (start, start);
    }

    private static string Ui => CultureInfo.CurrentUICulture.Name;

    private static bool Keep<T>(ApiResult<T> result) => result.Outcome is ApiOutcome.Ok or ApiOutcome.NotFound;

    private static Task<T> Cached<TKey, T>(Dictionary<TKey, Task<T>> cache, TKey key, Func<Task<T>> start, Func<T, bool> keep)
        where TKey : notnull
    {
        if (cache.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var task = Run();
        cache[key] = task;
        return task;

        async Task<T> Run()
        {
            // The entry is in the cache before the request can finish, so a failed answer is always removed again.
            await Task.Yield();
            var result = await start();
            if (!keep(result))
            {
                cache.Remove(key);
            }

            return result;
        }
    }

    [GeneratedRegex(@"^[A-Za-z0-9]+\.\d+\.\d+$")]
    private static partial Regex Bcv();

    [GeneratedRegex(@"^([A-Za-z0-9]+)\.(\d+)\.(\d+)(?:-(\d+))?$")]
    private static partial Regex BcvKey();
}
