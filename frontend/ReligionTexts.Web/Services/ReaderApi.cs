using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using ReligionTexts.Application.Contracts.Corpus;

namespace ReligionTexts.Web.Services;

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

    private async Task<ApiResult<T>> GetAsync<T>(string url, JsonTypeInfo<T> type, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(url, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var value = await response.Content.ReadFromJsonAsync(type, cancellationToken);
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
[JsonSerializable(typeof(ProblemInfo))]
internal sealed partial class ApiJson : JsonSerializerContext;
