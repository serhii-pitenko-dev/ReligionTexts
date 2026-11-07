using System.Security.Cryptography;
using System.Text;
using ReligionTexts.Application.Common.Files;
using ReligionTexts.Application.Sources.Acquisition;

namespace ReligionTexts.Infrastructure.Files;

/// <summary>
/// Plain HTTPS GET of one published file or terms page at a time: no crawling, no retries in a loop, a size cap and an
/// identifying User-Agent. The bytes are hashed while they are written, so the stored file is exactly what was sent.
/// </summary>
internal sealed class HttpSourceDownloader(HttpClient http, IFileStore files, TimeProvider clock) : ISourceDownloader
{
    public const long MaxPackageBytes = 200L * 1024 * 1024;
    private const int MaxTermsBytes = 1024 * 1024;

    public async Task<string> GetTextAsync(string url, CancellationToken cancellationToken)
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

    public async Task<StagedFile> DownloadAsync(string url, CancellationToken cancellationToken)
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
