using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// One acquired file of a dataset version: the exact bytes as downloaded, kept in the local file store
/// (TEXT_STORAGE_STRATEGY §2, §10). It is an entity of the <see cref="Dataset"/> aggregate.
/// </summary>
public sealed class SourceFile
{
    // EF Core materializes through this constructor; Create sets every property.
    private SourceFile()
    {
    }

    public Guid Id { get; private set; }

    public Guid DatasetVersionId { get; private set; }

    /// <summary>The file's location in the file store, relative to the store root (content-addressed).</summary>
    public string StorageKey { get; private set; } = null!;

    /// <summary>The file name as published by the source.</summary>
    public string OriginalName { get; private set; } = null!;

    /// <summary>The URL the file was downloaded from.</summary>
    public string SourceUrl { get; private set; } = null!;

    /// <summary>SHA-256 of the exact bytes, 64 lower-case hexadecimal characters.</summary>
    public string Sha256 { get; private set; } = null!;

    public long SizeBytes { get; private set; }

    public string MediaType { get; private set; } = null!;

    /// <summary>When the bytes were downloaded, in UTC.</summary>
    public DateTimeOffset RetrievedAt { get; private set; }

    internal static SourceFile Create(
        Guid datasetVersionId, string storageKey, string originalName, string sourceUrl, string sha256, long sizeBytes,
        string mediaType, DateTimeOffset retrievedAt) => new()
    {
        Id = Guid.CreateVersion7(),
        DatasetVersionId = datasetVersionId,
        StorageKey = Guard.NotBlank(storageKey, "A storage key"),
        OriginalName = Guard.NotBlank(originalName, "An original file name"),
        SourceUrl = Guard.HttpUrl(sourceUrl, "A source URL"),
        Sha256 = Guard.Sha256(sha256, "A file digest"),
        SizeBytes = Guard.NotNegative(sizeBytes, "A file size"),
        MediaType = Guard.NotBlank(mediaType, "A media type"),
        RetrievedAt = Guard.Timestamp(retrievedAt, "The retrieval time"),
    };
}
