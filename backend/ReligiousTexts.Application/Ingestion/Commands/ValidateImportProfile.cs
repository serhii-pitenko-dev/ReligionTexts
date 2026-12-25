using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Application.Sources;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Ingestion.Commands;

/// <summary>
/// A dry run of an authorized import profile (<c>import validate</c>): verifies the stored file of the newest dataset
/// version, parses and validates the book (IMP-05, including the expected coverage) and computes the content digest, and
/// compares it with the published revision. Writes nothing. Profiles whose scope is pending are refused before the
/// source is read.
/// </summary>
public sealed record ValidateImportProfile(string ProfileKey) : IQuery<ValidateImportProfileResult>;

/// <param name="SameAsPublished">True when the digest equals the published revision's (the import would be <c>Unchanged</c> in content).</param>
public sealed record ValidateImportProfileResult(
    string Profile,
    Guid DatasetVersionId,
    string SourceFileSha256,
    string AdapterId,
    string AdapterVersion,
    int Chapters,
    int Verses,
    string ContentDigest,
    Guid? PublishedRevisionId,
    string? PublishedContentDigest,
    bool? SameAsPublished,
    string Message);

internal sealed class ValidateImportProfileHandler(IAppDbContext db, ICuratedSourceCatalog catalog, IFileStore files, SourceAdapters adapters)
    : IRequestHandler<ValidateImportProfile, ValidateImportProfileResult>
{
    public async Task<ValidateImportProfileResult> Handle(ValidateImportProfile request, CancellationToken cancellationToken)
    {
        var (source, profile) = catalog.FindImportProfile(request.ProfileKey)
            ?? throw new NotFoundException($"Import profile '{request.ProfileKey}' is not defined in the curated sources.");
        ImportInput.EnsureScopeAuthorized(profile);
        var adapter = adapters.For(profile);
        ImportInput.EnsureAdapter(profile, adapter);

        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken)
            ?? throw new DomainRuleException($"Dataset '{source.Key}' is not registered. Run 'acquire {source.Key}' first.");
        dataset.EnsureAllowed(UsageType.LocalStorage);
        var version = ImportInput.NewestVersion(dataset);
        var file = version.Files.Single();
        if (!files.Exists(file.StorageKey))
        {
            throw new DomainRuleException($"The stored source file {file.StorageKey} is missing.");
        }

        var (sha256, size) = await files.HashAsync(file.StorageKey, cancellationToken);
        if (sha256 != file.Sha256 || size != file.SizeBytes)
        {
            throw new DomainRuleException($"The stored source file {file.StorageKey} does not match its recorded SHA-256 {file.Sha256}.");
        }

        ParsedBook book;
        await using (var stream = files.OpenRead(file.StorageKey))
        {
            book = Transcriptions.Read(adapter, stream, profile);
        }

        ImportAttempt.Validate(book, profile);
        var digest = ContentDigest.Compute(adapter.ContentDigestMethod(profile.AdapterVersion!), book, profile.SegmentKeyPrefix, out var segmentCount);
        var current = await db.TextVersions.AsNoTracking().Where(t => t.Key == profile.TextVersionKey).Select(t => t.CurrentRevisionId).SingleOrDefaultAsync(cancellationToken);
        var publishedDigest = current is null
            ? null
            : await db.Revisions.AsNoTracking().Where(r => r.Id == current).Select(r => r.ContentDigest).SingleAsync(cancellationToken);
        bool? same = publishedDigest is null ? null : publishedDigest == digest;
        return new ValidateImportProfileResult(
            profile.Key, version.Id, file.Sha256, adapter.AdapterId, profile.AdapterVersion!, book.Chapters.Count, segmentCount, digest,
            current, publishedDigest, same,
            same switch
            {
                true => "Valid. The content equals the published revision's; nothing was written.",
                false => "Valid. The content differs from the published revision's; an import would be held for the owner's decision. Nothing was written.",
                null => "Valid. The text version has no published revision; an import would publish it. Nothing was written.",
            });
    }
}
