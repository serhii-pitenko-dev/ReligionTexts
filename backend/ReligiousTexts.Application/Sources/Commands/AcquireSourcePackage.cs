using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Sources.Acquisition;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Commands;

/// <summary>
/// Registers a curated source with its rights records, then acquires its package (TEXT_STORAGE_STRATEGY §9):
/// re-checks the published terms, downloads the exact bytes, stores them content-addressed and records the dataset
/// version. Storing is local storage, so nothing is downloaded unless that use is allowed. A package whose bytes changed
/// upstream is recorded as a further dataset version (M08); recorded versions and their files never change.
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

            // New bytes at the source URL are a new upstream version (M08, IMP-06): recorded beside the earlier versions, which
            // stay unchanged with their files. New imports read the newest version; a text version already published from an
            // earlier one is held for the owner's decision, never replaced automatically.
            // A package pinned to a git commit (M08) is anchored to the commit; any other to the server's Last-Modified.
            var (anchorKind, anchorLabel, anchorValue) = source.Package.CommitSha is { } commit
                ? (DatasetVersionAnchorKind.CommitSha, "commit", (string?)PinnedCommit(source.Package, commit))
                : (DatasetVersionAnchorKind.LastModified, "Last-Modified", staged.LastModified);
            if (anchorValue is { } anchor && dataset.Versions.Any(v => v.AnchorKind == anchorKind && v.AnchorValue == anchor))
            {
                throw new DomainRuleException(
                    $"The downloaded package differs from the recorded version with the same {anchorLabel} '{anchor}' (downloaded " +
                    $"SHA-256 {staged.Sha256}). Different bytes under the same anchor cannot be told apart as a version; nothing was " +
                    "stored or changed.");
            }

            var lastModified = anchorValue
                ?? throw new DomainRuleException("The server sent no Last-Modified header, so the version has no anchor. Nothing was stored.");
            var storageKey = await files.PromoteAsync(staged, Path.GetExtension(source.Package.FileName), cancellationToken);
            var version = dataset.RecordAcquiredVersion(
                anchorKind,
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
            if (dataset.Versions.Count > 1)
            {
                messages.Add(
                    $"The package changed upstream: this is version {dataset.Versions.Count} of '{dataset.Key}'. The earlier version(s) " +
                    "and their files are kept unchanged. A new import reads this version; a text version already published from an " +
                    "earlier one is held for the owner's decision (import publish or import reject).");
            }

            return new AcquireSourcePackageResult(
                "Acquired", dataset.Key, version.Id, staged.Sha256, staged.SizeBytes, storageKey, lastModified, messages);
        }
        finally
        {
            files.Discard(staged);
        }
    }

    // Curated rights records are applied once. They never overwrite what is recorded: a different evaluation, or a
    // refused or revoked authorization, is reported and left for an explicit owner decision. A restatement (M08, run
    // 20261120-004) is recorded only while the approval it names is in force, and never changes a verdict. A curated
    // evaluation that names the recorded one under 'supersedes' (M10, run 20261129-001) replaces it; the domain keeps the
    // superseded evaluation, and the curated authorizations are recorded again under the new one, except a decision refused
    // or revoked under any evaluation and a decision older than the new evaluation for a use whose assessment it changed.
    // Shared with RecordSourceRights, which applies the same reconciliation without downloading.
    internal static void RecordCuratedRights(Dataset dataset, CuratedSource source, DateTimeOffset now, List<string> messages)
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
            if (curated.Supersedes is not { } supersedes)
            {
                throw new DomainRuleException(
                    $"The curated rights evaluation of '{dataset.Key}' differs from the recorded one. Recording a superseding " +
                    "evaluation needs an explicit owner decision, named under 'supersedes' in the curated record; nothing was changed.");
            }

            // M10 (Bridge run 20261129-001): a curated evaluation replaces the recorded one only when it names exactly that
            // evaluation, is later, and lists exactly the uses whose assessment it changes. The domain keeps the superseded
            // evaluation; its authorizations no longer apply, so the curated ones are recorded again under the new one below.
            if (supersedes.EvaluatedOn != current.EvaluatedOn || !string.Equals(supersedes.Evaluator, current.Evaluator, StringComparison.Ordinal))
            {
                throw new DomainRuleException(
                    $"The curated rights evaluation of '{dataset.Key}' supersedes the evaluation of {supersedes.EvaluatedOn:yyyy-MM-dd} by " +
                    $"'{supersedes.Evaluator}', which is not the recorded current one ({current.EvaluatedOn:yyyy-MM-dd}); nothing was changed.");
            }

            if (curated.EvaluatedOn <= current.EvaluatedOn)
            {
                throw new DomainRuleException(
                    $"The curated rights evaluation of '{dataset.Key}' is not later than the recorded one it supersedes; nothing was changed.");
            }

            var differing = Enum.GetValues<UsageType>()
                .Where(use => !curated.Decisions.TryGetValue(use, out var c) || c.Assessment != current.Decision(use).Assessment)
                .ToHashSet();
            if (!differing.SetEquals(supersedes.ChangedUses))
            {
                throw new DomainRuleException(
                    $"The curated rights evaluation of '{dataset.Key}' lists the changed uses {string.Join(", ", supersedes.ChangedUses.Order())}, " +
                    $"but the assessments differ for {string.Join(", ", differing.Order())}; nothing was changed.");
            }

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
            messages.Add(
                $"Recorded the rights evaluation of {curated.EvaluatedOn:yyyy-MM-dd} ({curated.Classification}), superseding the evaluation of " +
                $"{current.EvaluatedOn:yyyy-MM-dd} ({supersedes.DecisionReference}); changed assessments: {string.Join(", ", differing.Order())}.");
        }

        var evaluationId = dataset.CurrentRightsEvaluation!.Id;
        var changed = current is null || current.Id != evaluationId;
        // In decision order (a stable sort keeps the file order of equal times), so that an approval is recorded before
        // the restatement that names it.
        foreach (var authorization in source.Authorizations.OrderBy(a => a.DecidedAt))
        {
            var recorded = dataset.Authorizations
                .Where(a => a.Use == authorization.Use && a.RightsEvaluationId == evaluationId)
                .OrderByDescending(a => a.DecidedAt)
                .FirstOrDefault();
            if (authorization.Restates is { } restatedAt)
            {
                if (!source.Authorizations.Any(a => a.Use == authorization.Use && a.DecidedAt == restatedAt && a.Restates is null)
                    || authorization.DecidedAt <= restatedAt)
                {
                    throw new DomainRuleException(
                        $"The curated {authorization.Use} restatement of '{dataset.Key}' does not name an earlier approval of the same use " +
                        "in the curated record; nothing was changed.");
                }

                if (recorded is { Status: UsageAuthorizationStatus.Approved } inForce
                    && inForce.DecidedAt == authorization.DecidedAt
                    && inForce.RestatesId is not null
                    && string.Equals(inForce.DecisionReference, authorization.DecisionReference, StringComparison.Ordinal))
                {
                    continue;
                }

                if (recorded is { Status: UsageAuthorizationStatus.Approved } && recorded.DecidedAt == restatedAt)
                {
                    dataset.Restate(authorization.Use, restatedAt, authorization.Basis, authorization.DecisionReference, authorization.DecidedAt);
                    messages.Add($"Restated the owner authorization of {authorization.Use} ({authorization.DecisionReference}); its verdict is unchanged.");
                    changed = true;
                }
                else if (recorded is { Status: UsageAuthorizationStatus.Approved })
                {
                    throw new DomainRuleException(
                        $"The approved {authorization.Use} authorization of '{dataset.Key}' is neither the approval the curated restatement " +
                        "names nor that restatement; nothing was changed.");
                }
                else
                {
                    messages.Add(
                        $"{authorization.Use} is {recorded?.Status.ToString() ?? "not approved"} in the database; the curated restatement is not recorded, " +
                        "because a restatement never approves a use.");
                }

                continue;
            }

            if (recorded is null)
            {
                // Never revived: the same decision refused or revoked under any evaluation, superseded ones included.
                if (dataset.Authorizations.FirstOrDefault(a => a.Use == authorization.Use && a.DecidedAt == authorization.DecidedAt
                        && a.Status is UsageAuthorizationStatus.Refused or UsageAuthorizationStatus.Revoked) is { } ended)
                {
                    messages.Add($"{authorization.Use} ({authorization.DecisionReference}) is {ended.Status} in the database; the curated file does not re-approve it.");
                    continue;
                }

                // A decision made before a superseding evaluation never covers a use whose assessment that evaluation changed.
                if (source.RightsEvaluation.Supersedes is { } supersession
                    && supersession.ChangedUses.Contains(authorization.Use)
                    && DateOnly.FromDateTime(authorization.DecidedAt.UtcDateTime) < source.RightsEvaluation.EvaluatedOn)
                {
                    messages.Add(
                        $"{authorization.Use} ({authorization.DecisionReference}) was decided before the evaluation of " +
                        $"{source.RightsEvaluation.EvaluatedOn:yyyy-MM-dd} changed its assessment; it is not recorded under that evaluation.");
                    continue;
                }

                dataset.Authorize(authorization.Use, authorization.Basis, authorization.DecisionReference, authorization.DecidedAt);
                messages.Add($"Recorded the owner authorization of {authorization.Use} ({authorization.DecisionReference}).");
                changed = true;
            }
            else if (recorded.Status is not (UsageAuthorizationStatus.Approved or UsageAuthorizationStatus.Superseded))
            {
                messages.Add($"{authorization.Use} is {recorded.Status} in the database; the curated file does not re-approve it.");
            }
        }

        if (changed)
        {
            dataset.RecomputeVerdicts(now);
        }
    }

    // The curated commit must be a full lower-case SHA-1 that the pinned URL contains as a path segment; nothing is guessed.
    private static string PinnedCommit(CuratedPackage package, string commit) =>
        commit.Length == 40 && commit.All(c => char.IsAsciiDigit(c) || c is >= 'a' and <= 'f')
            && Uri.TryCreate(package.Url, UriKind.Absolute, out var url) && url.Segments.Any(s => s.TrimEnd('/') == commit)
            ? commit
            : throw new DomainRuleException(
                $"The curated package names the commit '{commit}', which is not a full lower-case commit hash in a path segment of its URL; nothing was stored.");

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
