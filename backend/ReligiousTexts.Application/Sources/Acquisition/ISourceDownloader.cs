using ReligiousTexts.Application.Common.Files;

namespace ReligiousTexts.Application.Sources.Acquisition;

/// <summary>HTTP access to a source's published files and terms pages (Infrastructure, D-078).</summary>
public interface ISourceDownloader
{
    /// <summary>Reads a terms page as text, to re-check the evaluated terms before acquisition.</summary>
    Task<string> GetTextAsync(string url, CancellationToken cancellationToken);

    /// <summary>Downloads the exact bytes of <paramref name="url"/> into the file store's staging area and hashes them.</summary>
    Task<StagedFile> DownloadAsync(string url, CancellationToken cancellationToken);
}
