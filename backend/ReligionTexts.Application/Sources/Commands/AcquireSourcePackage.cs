using ReligionTexts.Application.Common.Exceptions;
using ReligionTexts.Application.Common.Files;
using ReligionTexts.Application.Common.Locking;
using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Common.Persistence;
using ReligionTexts.Application.Sources.Acquisition;
using ReligionTexts.Application.Sources.Curation;
using ReligionTexts.Domain.Sources;

namespace ReligionTexts.Application.Sources.Commands;

/// <summary>
/// Registers a curated source with its rights records, then acquires its package (TEXT_STORAGE_STRATEGY §9):
/// re-checks the published terms, downloads the exact bytes, stores them content-addressed and records the dataset
/// version. Storing is local storage, so nothing is downloaded unless that use is allowed.
/// </summary>
public sealed record AcquireSourcePackage(string SourceKey) : ICommand<AcquireSourcePackageResult>;

/// <param name="Outcome"><c>Acquired</c> or <c>AlreadyAcquired</c>.</param>
public sealed record AcquireSourcePackageResult(
    string Outcome,
    string DatasetKey,
    Guid DatasetVersionId,
    string Sha256,
    long SizeBytes,
    string StorageKey,
    string VersionAnchor,
    IReadOnlyList<string> Messages);

internal sealed class AcquireSourcePackageHandler(
    IAppDbContext db,
    ICuratedSourceCatalog catalog,
    ISourceDownloader downloader,
    IFileStore files,
    IExclusiveLock exclusiveLock,
    TimeProvider clock) : IRequestHandler<AcquireSourcePackage, AcquireSourcePackageResult>
{
    public async Task<AcquireSourcePackageResult> Handle(AcquireSourcePackage request, CancellationToken cancellationToken)
    {
        var source = catalog.Find(request.SourceKey)
            ?? throw new NotFoundException($"Source '{request.SourceKey}' is not defined in the curated sources.");

        await using var held = await exclusiveLock.TryAcquireAsync($"acquire:{source.Key}", cancellationToken)
            ?? throw new DomainRuleException($"Another acquisition of '{source.Key}' is running.");

        var messages = new List<string>();
        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken);
        if (dataset is null)
        {
            dataset = Dataset.Create(source.Key, source.Title, DatasetKind.Source, source.Distributor);
            db.Datasets.Add(dataset);
            messages.Add($"Registered dataset '{dataset.Key}'.");
        }

        RecordCuratedRights(dataset, source, clock.GetUtcNow(), messages);
        await db.SaveChangesAsync(cancellationToken);

        // Enforcement point "acquisition" (PROVENANCE_AND_RIGHTS §6.1): nothing is downloaded or stored without local storage.
        dataset.EnsureAllowed(UsageType.LocalStorage);

        var terms = await downloader.GetTextAsync(source.Package.TermsUrl, cancellationToken);
        if (!terms.Contains(source.Package.TermsStatement, StringComparison.Ordinal))
        {
            throw new DomainRuleException(
                $"The terms page {source.Package.TermsUrl} no longer contains the evaluated statement " +
                $"'{source.Package.TermsStatement}'. Nothing was downloaded; the rights must be re-evaluated first.");
        }

        var termsVerifiedAt = clock.GetUtcNow();
        messages.Add($"Terms re-checked at {termsVerifiedAt:O}: '{source.Package.TermsStatement}' is still stated at {source.Package.TermsUrl}.");

        var staged = await downloader.DownloadAsync(source.Package.Url, cancellationToken);
        try
        {
            var known = dataset.Versions
                .SelectMany(v => v.Files.Select(f => (Version: v, File: f)))
                .FirstOrDefault(x => x.File.Sha256 == staged.Sha256);
            if (known.File is not null)
            {
                if (files.Exists(known.File.StorageKey))
                {
                    files.Discard(staged);
                }
                else
                {
                    await files.PromoteAsync(staged, Path.GetExtension(source.Package.FileName), cancellationToken);
                    messages.Add("The stored file was missing and was restored from the identical download.");
                }

                messages.Add("The package bytes are identical to the recorded version; no new version was recorded.");
                return new AcquireSourcePackageResult(
                    "AlreadyAcquired", dataset.Key, known.Version.Id, known.File.Sha256, known.File.SizeBytes,
                    known.File.StorageKey, known.Version.AnchorValue, messages);
            }

            if (dataset.Versions.Count > 0)
            {
                var recorded = dataset.Versions.SelectMany(v => v.Files).Single();
                throw new DomainRuleException(
                    $"The downloaded package differs from the recorded version (recorded SHA-256 {recorded.Sha256}; downloaded " +
                    $"SHA-256 {staged.Sha256}, Last-Modified '{staged.LastModified}'). Published content is immutable and this " +
                    "package has no refresh workflow, so nothing was stored or changed.");
            }

            var lastModified = staged.LastModified
                ?? throw new DomainRuleException("The server sent no Last-Modified header, so the version has no anchor. Nothing was stored.");
            var storageKey = await files.PromoteAsync(staged, Path.GetExtension(source.Package.FileName), cancellationToken);
            var version = dataset.RecordAcquiredVersion(
                DatasetVersionAnchorKind.LastModified,
                lastModified,
                clock.GetUtcNow(),
                termsVerifiedAt,
                storageKey,
                source.Package.FileName,
                source.Package.Url,
                staged.Sha256,
                staged.SizeBytes,
                source.Package.MediaType,
                staged.RetrievedAt);
            await db.SaveChangesAsync(cancellationToken);

            messages.Add($"Stored {staged.SizeBytes} bytes as {storageKey} and recorded dataset version {version.Id}.");
            return new AcquireSourcePackageResult(
                "Acquired", dataset.Key, version.Id, staged.Sha256, staged.SizeBytes, storageKey, lastModified, messages);
        }
        finally
        {
            files.Discard(staged);
        }
    }

    // Curated rights records are applied once. They never overwrite what is recorded: a different evaluation, or a
    // refused or revoked authorization, is reported and left for an explicit owner decision.
    private static void RecordCuratedRights(Dataset dataset, CuratedSource source, DateTimeOffset now, List<string> messages)
    {
        var curated = source.RightsEvaluation;
        var current = dataset.CurrentRightsEvaluation;
        if (current is null)
        {
            dataset.RecordRightsEvaluation(
                curated.Classification,
                curated.Licence,
                curated.TermsUrl,
                curated.TermsVerbatim,
                curated.Decisions.Select(d => new UsageDecision(d.Key, d.Value.Assessment, d.Value.Reason)),
                curated.EvaluatedOn,
                curated.Evaluator,
                curated.Notes,
                now);
            messages.Add($"Recorded the rights evaluation of {curated.EvaluatedOn:yyyy-MM-dd} ({curated.Classification}).");
        }
        else if (!Matches(current, curated))
        {
            throw new DomainRuleException(
                $"The curated rights evaluation of '{dataset.Key}' differs from the recorded one. Recording a superseding " +
                "evaluation needs an explicit owner decision and is not automated; nothing was changed.");
        }

        var evaluationId = dataset.CurrentRightsEvaluation!.Id;
        var changed = current is null;
        foreach (var authorization in source.Authorizations)
        {
            var recorded = dataset.Authorizations
                .Where(a => a.Use == authorization.Use && a.RightsEvaluationId == evaluationId)
                .OrderByDescending(a => a.DecidedAt)
                .FirstOrDefault();
            if (recorded is null)
            {
                dataset.Authorize(authorization.Use, authorization.Basis, authorization.DecisionReference, authorization.DecidedAt);
                messages.Add($"Recorded the owner authorization of {authorization.Use} ({authorization.DecisionReference}).");
                changed = true;
            }
            else if (recorded.Status != UsageAuthorizationStatus.Approved)
            {
                messages.Add($"{authorization.Use} is {recorded.Status} in the database; the curated file does not re-approve it.");
            }
        }

        if (changed)
        {
            dataset.RecomputeVerdicts(now);
        }
    }

    private static bool Matches(RightsEvaluation recorded, CuratedRightsEvaluation curated) =>
        recorded.Classification == curated.Classification
        && recorded.Licence == curated.Licence
        && recorded.TermsUrl == curated.TermsUrl
        && recorded.TermsVerbatim == curated.TermsVerbatim
        && recorded.EvaluatedOn == curated.EvaluatedOn
        && recorded.Evaluator == curated.Evaluator
        && recorded.Notes == curated.Notes
        && recorded.Decisions.Count == curated.Decisions.Count
        && recorded.Decisions.All(d => curated.Decisions.TryGetValue(d.Use, out var c)
            && c.Assessment == d.Assessment && c.Reason == d.Reason);
}
