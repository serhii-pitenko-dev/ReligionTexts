using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Contracts.Search;
using ReligiousTexts.Application.Contracts.SimilarPassages;
using ReligiousTexts.Application.Contracts.Sources;
using ReligiousTexts.Application.Contracts.TextualHistory;

namespace ReligiousTexts.Web.Services;

public enum ApiOutcome
{
    Ok,
    NotFound,
    Failed,
    Unreachable,
}

/// <param name="TraceId">The server's correlation ID from Problem Details, for the error state's technical details.</param>
public sealed record ApiResult<T>(ApiOutcome Outcome, T? Value, int? StatusCode = null, string? TraceId = null);

/// <summary>The read-only reader API over HTTP (M04 blueprint §5–§6). The UI never talks to the database.</summary>
public sealed class ReaderApi(HttpClient http)
{
    public Task<ApiResult<IReadOnlyList<TextVersionSummaryDto>>> GetTextVersionsAsync(string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/text-versions?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.IReadOnlyListTextVersionSummaryDto, cancellationToken);

    public Task<ApiResult<TextVersionDetailsDto>> GetTextVersionAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/text-versions/{Uri.EscapeDataString(key)}?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.TextVersionDetailsDto, cancellationToken);

    public Task<ApiResult<ReaderPageDto>> GetReaderPageAsync(
        string key, int division, int after, int size, string lang, CancellationToken cancellationToken) =>
        GetAsync(
            $"api/text-versions/{Uri.EscapeDataString(key)}/reader?division={division}&after={after}&size={size}&lang={Uri.EscapeDataString(lang)}",
            ApiJson.Default.ReaderPageDto,
            cancellationToken);

    // The locators of a version in its work's canonical scheme (M07-C): which division holds a passage, for a passage link
    // without a chapter (ROADMAP M09, stage 2). Only keys, divisions, sequence numbers and loci; no text.
    public Task<ApiResult<SegmentLocatorsDto>> GetLocatorsAsync(string key, CancellationToken cancellationToken) =>
        GetAsync($"api/text-versions/{Uri.EscapeDataString(key)}/locators", ApiJson.Default.SegmentLocatorsDto, cancellationToken);

    // The catalogue (M07-A): traditions, the works listed under them, and single works.
    public Task<ApiResult<IReadOnlyList<TraditionSummaryDto>>> GetTraditionsAsync(string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/traditions?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.IReadOnlyListTraditionSummaryDto, cancellationToken);

    public Task<ApiResult<TraditionDetailsDto>> GetTraditionAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/traditions/{Uri.EscapeDataString(key)}?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.TraditionDetailsDto, cancellationToken);

    // The reviewed description of a tradition (M07-F); drafts are never served by the API.
    public Task<ApiResult<TraditionDescriptionDto>> GetTraditionDescriptionAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/traditions/{Uri.EscapeDataString(key)}/description?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.TraditionDescriptionDto, cancellationToken);

    // The reference-based alignment of the work's readable versions (M08, IMP-10), in the work's canonical scheme.
    public Task<ApiResult<ReferenceAlignmentDto>> GetAlignmentAsync(string workKey, CancellationToken cancellationToken) =>
        GetAsync($"api/works/{Uri.EscapeDataString(workKey)}/alignment", ApiJson.Default.ReferenceAlignmentDto, cancellationToken);

    public Task<ApiResult<WorkDetailsDto>> GetWorkAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/works/{Uri.EscapeDataString(key)}?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.WorkDetailsDto, cancellationToken);

    // The work's own dating hypotheses (M07-E), shown apart from any manuscript's production date (ROADMAP M09 stage 4).
    public Task<ApiResult<WorkDatesDto>> GetWorkDatesAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/works/{Uri.EscapeDataString(key)}/dates?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.WorkDatesDto, cancellationToken);

    // A passage of a work in its manuscript witnesses (M08): per locus and witness the attestation status, the stored
    // first-hand text and the source's markup (ROADMAP M09 stage 4). Loci are Book.chapter.verse.
    public Task<ApiResult<WitnessPassageDto>> GetWitnessPassageAsync(string workKey, string from, string to, CancellationToken cancellationToken) =>
        GetAsync(
            $"api/works/{Uri.EscapeDataString(workKey)}/witnesses?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}",
            ApiJson.Default.WitnessPassageDto,
            cancellationToken);

    // The recorded witnesses with their sourced holdings and production date claims (M08).
    public Task<ApiResult<WitnessRecordsDto>> GetWitnessRecordsAsync(CancellationToken cancellationToken) =>
        GetAsync("api/witnesses", ApiJson.Default.WitnessRecordsDto, cancellationToken);

    // The bibliographic references (M07-D), for the external links of the citations in a witness record.
    public Task<ApiResult<IReadOnlyList<BibliographicReferenceDto>>> GetBibliographyAsync(string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/bibliography?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.IReadOnlyListBibliographicReferenceDto, cancellationToken);

    // Collections (M07-B): the collection tree and single collections with their members.
    public Task<ApiResult<IReadOnlyList<CollectionSummaryDto>>> GetCollectionsAsync(string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/collections?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.IReadOnlyListCollectionSummaryDto, cancellationToken);

    public Task<ApiResult<CollectionDetailsDto>> GetCollectionAsync(string key, string lang, CancellationToken cancellationToken) =>
        GetAsync($"api/collections/{Uri.EscapeDataString(key)}?lang={Uri.EscapeDataString(lang)}", ApiJson.Default.CollectionDetailsDto, cancellationToken);

    // M10 (SRCH-01): a passage reference, read against the works' reference schemes and the recorded locators; SRCH-08 and
    // SRCH-10: only in the given scope and content languages.
    public Task<ApiResult<ReferenceSearchDto>> SearchReferenceAsync(string query, string lang, SearchFilter filter, CancellationToken cancellationToken) =>
        GetAsync($"api/search/reference?q={Uri.EscapeDataString(query)}&lang={Uri.EscapeDataString(lang)}{filter.Query()}", ApiJson.Default.ReferenceSearchDto, cancellationToken);

    // M10 (SRCH-02–04): exact text, a phrase or all words, only in versions whose dataset allows LexicalIndexing and
    // reading; SRCH-08 and SRCH-10: only in the given scope and content languages; SRCH-07: ranked for the preferred
    // content language (never filtered by it). The UI language (lang) only localizes metadata.
    public Task<ApiResult<TextSearchResultDto>> SearchTextAsync(
        string query, string mode, bool ignoreCaseAndDiacritics, int page, int size, string lang, SearchFilter filter, string? preferred,
        CancellationToken cancellationToken) =>
        GetAsync(
            $"api/search/text?q={Uri.EscapeDataString(query)}&mode={Uri.EscapeDataString(mode)}&fold={(ignoreCaseAndDiacritics ? "true" : "false")}&page={page}&size={size}&lang={Uri.EscapeDataString(lang)}{filter.Query()}"
                + (preferred is null ? "" : $"&prefer={Uri.EscapeDataString(preferred)}"),
            ApiJson.Default.TextSearchResultDto,
            cancellationToken);

    // M11 (D-122, D-123): the prepared similarity results of one passage (model suggestions), read from the local analysis
    // database by the API. No model runs; the answer says whether the passage was analyzed and whether results are available.
    public Task<ApiResult<SimilarPassagesDto>> GetSimilarPassagesAsync(string key, string segment, string lang, CancellationToken cancellationToken) =>
        GetAsync(
            $"api/text-versions/{Uri.EscapeDataString(key)}/similar?segment={Uri.EscapeDataString(segment)}&lang={Uri.EscapeDataString(lang)}",
            ApiJson.Default.SimilarPassagesDto,
            cancellationToken);

    private async Task<ApiResult<T>> GetAsync<T>(string url, JsonTypeInfo<T> type, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(url, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var value = await ReadValueAsync(response, type, cancellationToken);
                return value is null
                    ? new ApiResult<T>(ApiOutcome.Failed, default, (int)response.StatusCode)
                    : new ApiResult<T>(ApiOutcome.Ok, value);
            }

            var traceId = await ReadTraceIdAsync(response, cancellationToken);
            return new ApiResult<T>(
                response.StatusCode == HttpStatusCode.NotFound ? ApiOutcome.NotFound : ApiOutcome.Failed,
                default,
                (int)response.StatusCode,
                traceId);
        }
        catch (HttpRequestException)
        {
            return new ApiResult<T>(ApiOutcome.Unreachable, default);
        }
        // HttpClient's timeout ends the request with a TaskCanceledException that the caller did not ask for: the API did
        // not answer, as when it cannot be reached. The caller's own cancellation (a page left or a changed route) is not
        // caught here; it still reaches the page, which abandons the request without an error state.
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new ApiResult<T>(ApiOutcome.Unreachable, default);
        }
    }

    /// <summary>
    /// The body of a success response, or null when it is not the expected JSON (for example an HTML page served in place
    /// of the API), so that such an answer becomes a failure with its status instead of an exception.
    /// </summary>
    private static async Task<T?> ReadValueAsync<T>(HttpResponseMessage response, JsonTypeInfo<T> type, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync(type, cancellationToken);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static async Task<string?> ReadTraceIdAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync(ApiJson.Default.ProblemInfo, cancellationToken);
            return problem?.TraceId;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>The part of a Problem Details response the error state shows.</summary>
public sealed record ProblemInfo(string? Title, int? Status, string? TraceId);

/// <summary>Source-generated JSON metadata, so the trimmed WebAssembly app needs no reflection (web defaults: camelCase).</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(IReadOnlyList<TextVersionSummaryDto>))]
[JsonSerializable(typeof(TextVersionDetailsDto))]
[JsonSerializable(typeof(ReaderPageDto))]
[JsonSerializable(typeof(IReadOnlyList<TraditionSummaryDto>))]
[JsonSerializable(typeof(TraditionDetailsDto))]
[JsonSerializable(typeof(TraditionDescriptionDto))]
[JsonSerializable(typeof(WorkDetailsDto))]
[JsonSerializable(typeof(ReferenceAlignmentDto))]
[JsonSerializable(typeof(SegmentLocatorsDto))]
[JsonSerializable(typeof(IReadOnlyList<CollectionSummaryDto>))]
[JsonSerializable(typeof(CollectionDetailsDto))]
[JsonSerializable(typeof(WorkDatesDto))]
[JsonSerializable(typeof(WitnessPassageDto))]
[JsonSerializable(typeof(WitnessRecordsDto))]
[JsonSerializable(typeof(IReadOnlyList<BibliographicReferenceDto>))]
[JsonSerializable(typeof(ReferenceSearchDto))]
[JsonSerializable(typeof(TextSearchResultDto))]
[JsonSerializable(typeof(SimilarPassagesDto))]
[JsonSerializable(typeof(ProblemInfo))]
internal sealed partial class ApiJson : JsonSerializerContext;
