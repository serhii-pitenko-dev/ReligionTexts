using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Sources.Acquisition;

namespace ReligiousTexts.Infrastructure.Files;

/// <summary>
/// Plain HTTPS GET of one published file or terms page at a time: no crawling, a size cap and an identifying User-Agent.
/// A transient failure (no response, 408, 429 or 5xx, a timeout or a broken transfer) is retried at most twice, after 2 s
/// and 8 s (M08); anything else fails at once. The bytes are hashed while they are written, so the stored file is exactly what was sent.
/// </summary>
internal sealed class HttpSourceDownloader(HttpClient http, IFileStore files, TimeProvider clock, ILogger<HttpSourceDownloader> logger)
    : ISourceDownloader
{
    public const long MaxPackageBytes = 200L * 1024 * 1024;
    private const int MaxTermsBytes = 1024 * 1024;

    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(8)];

    public Task<string> GetTextAsync(string url, CancellationToken cancellationToken) =>
        WithRetriesAsync(url, () => GetTextOnceAsync(url, cancellationToken), cancellationToken);

    public Task<StagedFile> DownloadAsync(string url, CancellationToken cancellationToken) =>
        WithRetriesAsync(url, () => DownloadOnceAsync(url, cancellationToken), cancellationToken);

    private async Task<T> WithRetriesAsync<T>(string url, Func<Task<T>> operation, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception exception) when (attempt < RetryDelays.Length && IsTransient(exception, cancellationToken))
            {
                // The curated public URL and the exception type only (no message, no response body).
                logger.LogWarning(
                    "Transient failure fetching {Url} (try {Try} of {Tries}, {ExceptionType}); retrying in {DelaySeconds} s.",
                    url, attempt + 1, RetryDelays.Length + 1, exception.GetType().Name, RetryDelays[attempt].TotalSeconds);
                await Task.Delay(RetryDelays[attempt], cancellationToken);
            }
        }
    }

    private static bool IsTransient(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException { StatusCode: null } => true,
        HttpRequestException { StatusCode: { } status } => (int)status is 408 or 429 or >= 500,
        IOException => true,
        TaskCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    private async Task<string> GetTextOnceAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(RequireHttps(url), HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > MaxTermsBytes)
        {
            throw new InvalidOperationException($"{url} is larger than {MaxTermsBytes} bytes.");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var buffer = new MemoryStream();
        await CopyBoundedAsync(stream, buffer, MaxTermsBytes, null, cancellationToken);
        var charset = response.Content.Headers.ContentType?.CharSet;
        var encoding = charset is null ? Encoding.UTF8 : Encoding.GetEncoding(charset.Trim('"'));
        return encoding.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
    }

    private async Task<StagedFile> DownloadOnceAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(RequireHttps(url), HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        var retrievedAt = clock.GetUtcNow();
        if (response.Content.Headers.ContentLength > MaxPackageBytes)
        {
            throw new InvalidOperationException($"{url} is larger than {MaxPackageBytes} bytes.");
        }

        var lastModified = response.Content.Headers.TryGetValues("Last-Modified", out var values) ? values.Single() : null;
        var path = files.CreateStagingPath();
        try
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            long size;
            await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
            {
                size = await CopyBoundedAsync(source, target, MaxPackageBytes, hash, cancellationToken);
            }

            if (response.Content.Headers.ContentLength is { } expected && expected != size)
            {
                throw new InvalidOperationException($"{url} sent {size} bytes instead of the announced {expected}.");
            }

            return new StagedFile(path, Convert.ToHexStringLower(hash.GetHashAndReset()), size, lastModified, retrievedAt);
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    private static Uri RequireHttps(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
            ? uri
            : throw new InvalidOperationException($"'{url}' is not an absolute HTTPS URL.");

    private static async Task<long> CopyBoundedAsync(
        Stream source, Stream target, long maxBytes, IncrementalHash? hash, CancellationToken cancellationToken)
    {
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await source.ReadAsync(buffer, cancellationToken)) > 0)
        {
            total += read;
            if (total > maxBytes)
            {
                throw new InvalidOperationException($"The response is larger than {maxBytes} bytes.");
            }

            hash?.AppendData(buffer, 0, read);
            await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        return total;
    }
}
