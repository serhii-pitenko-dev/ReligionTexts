namespace ReligiousTexts.Application.Common.Files;

/// <summary>A downloaded file in the store's staging area, not yet part of the store.</summary>
/// <param name="LastModified">The HTTP <c>Last-Modified</c> header exactly as sent, or null.</param>
public sealed record StagedFile(string StagingPath, string Sha256, long SizeBytes, string? LastModified, DateTimeOffset RetrievedAt);

/// <summary>
/// The store of original source files (TEXT_STORAGE_STRATEGY §10, D-034): content-addressed paths, outside the
/// database and the application image. The local implementation is a directory on a persistent host mount.
/// </summary>
public interface IFileStore
{
    /// <summary>A new, empty path in the staging area for a download.</summary>
    string CreateStagingPath();

    /// <summary>Moves a staged file into the store under its content address and returns its storage key.</summary>
    Task<string> PromoteAsync(StagedFile file, string extension, CancellationToken cancellationToken);

    void Discard(StagedFile file);

    bool Exists(string storageKey);

    Stream OpenRead(string storageKey);

    /// <summary>Re-hashes a stored file (SHA-256, lower-case hexadecimal) and returns it with the size in bytes.</summary>
    Task<(string Sha256, long SizeBytes)> HashAsync(string storageKey, CancellationToken cancellationToken);
}
