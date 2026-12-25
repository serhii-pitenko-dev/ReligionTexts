using System.Security.Cryptography;
using ReligiousTexts.Application.Common.Files;

namespace ReligiousTexts.Infrastructure.Files;

/// <summary>
/// The original-file store in a local directory (TEXT_STORAGE_STRATEGY §10): <c>sha256/&lt;2 hex&gt;/&lt;sha256&gt;&lt;ext&gt;</c>
/// under the root, with a <c>staging</c> folder for downloads in progress. In Docker the root is a bind mount of the
/// gitignored <c>data/source-files</c> folder, never part of an image (D-034, D-082).
/// </summary>
internal sealed class LocalFileStore(string root) : IFileStore
{
    private readonly string _root = Path.GetFullPath(root);

    public string CreateStagingPath()
    {
        var staging = Path.Combine(_root, "staging");
        Directory.CreateDirectory(staging);
        return Path.Combine(staging, $"{Guid.CreateVersion7():N}.part");
    }

    public async Task<string> PromoteAsync(StagedFile file, string extension, CancellationToken cancellationToken)
    {
        if (extension.Length > 0 && (extension[0] != '.' || extension.Skip(1).Any(c => !char.IsAsciiLetterOrDigit(c))))
        {
            throw new ArgumentException($"'{extension}' is not a plain file extension.", nameof(extension));
        }

        var storageKey = $"sha256/{file.Sha256[..2]}/{file.Sha256}{extension.ToLowerInvariant()}";
        var target = Resolve(storageKey);
        if (File.Exists(target))
        {
            var (existing, _) = await HashAsync(storageKey, cancellationToken);
            if (existing != file.Sha256)
            {
                throw new InvalidOperationException($"The stored file {storageKey} does not match its content address.");
            }

            return storageKey;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Move(file.StagingPath, target);
        File.SetAttributes(target, File.GetAttributes(target) | FileAttributes.ReadOnly);
        return storageKey;
    }

    public void Discard(StagedFile file)
    {
        if (File.Exists(file.StagingPath))
        {
            File.Delete(file.StagingPath);
        }
    }

    public bool Exists(string storageKey) => File.Exists(Resolve(storageKey));

    public Stream OpenRead(string storageKey) =>
        new FileStream(Resolve(storageKey), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);

    public async Task<(string Sha256, long SizeBytes)> HashAsync(string storageKey, CancellationToken cancellationToken)
    {
        await using var stream = OpenRead(storageKey);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return (Convert.ToHexStringLower(hash), stream.Length);
    }

    // Storage keys come from the database; refuse anything that would leave the store's root.
    private string Resolve(string storageKey)
    {
        var path = Path.GetFullPath(Path.Combine(_root, storageKey));
        return path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? path
            : throw new InvalidOperationException($"Storage key '{storageKey}' is outside the file store.");
    }
}
