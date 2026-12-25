using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Commands;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Ingestion.Commands;

public enum HeldRevisionDecision
{
    /// <summary>Publish the held revision in place of the published one, which becomes superseded (kept, unchanged).</summary>
    Publish = 1,

    /// <summary>Reject the held revision: it is marked discarded and never published; its content stays as a record.</summary>
    Reject = 2,
}

/// <summary>
/// The owner's decision on a held revision (M08, IMP-06): a new input validated while another revision of the text version
/// is published. Nothing is decided automatically. <see cref="Decision"/> names the owner decision (for example an OD
/// reference) and is stored on the published revision. A publication records the new revision's segment locators in the
/// same transaction, derived and checked before the switch (<see cref="PublicationLocators"/>); when they cannot be
/// prepared, nothing is published and the published revision keeps its locators.
/// </summary>
public sealed record DecideHeldRevision(string ProfileKey, Guid RevisionId, HeldRevisionDecision Choice, string Decision)
    : ICommand<DecideHeldRevisionResult>;

public sealed record DecideHeldRevisionResult(
    string TextVersionKey, string Choice, Guid RevisionId, string RevisionStatus, Guid? SupersededRevisionId, string Message);

internal sealed class DecideHeldRevisionHandler(
    IAppDbContext db, ICuratedSourceCatalog catalog, IExclusiveLock exclusiveLock, PublicationLocators locators, TimeProvider clock)
    : IRequestHandler<DecideHeldRevision, DecideHeldRevisionResult>
{
    public async Task<DecideHeldRevisionResult> Handle(DecideHeldRevision request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Decision))
        {
            throw new DomainRuleException("A decision on a held revision needs the owner decision it applies (--decision).");
        }

        var (_, profile) = catalog.FindImportProfile(request.ProfileKey)
            ?? throw new NotFoundException($"Import profile '{request.ProfileKey}' is not defined in the curated sources.");

        await using var held = await exclusiveLock.TryAcquireAsync($"publish:{profile.TextVersionKey}", cancellationToken)
            ?? throw new DomainRuleException($"Another publication decision for '{profile.TextVersionKey}' is running. Nothing was changed.");

        var active = await db.ImportJobs.AnyAsync(
            j => j.ProfileKey == profile.Key && (j.Status == ImportJobStatus.Queued || j.Status == ImportJobStatus.Running), cancellationToken);
        if (active)
        {
            throw new DomainRuleException($"An import job for '{profile.Key}' is active; decide after it finishes. Nothing was changed.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var textVersion = await db.TextVersions.SingleOrDefaultAsync(t => t.Key == profile.TextVersionKey, cancellationToken)
            ?? throw new NotFoundException($"Text version '{profile.TextVersionKey}' does not exist.");
        var revision = await db.Revisions.SingleOrDefaultAsync(r => r.Id == request.RevisionId && r.TextVersionId == textVersion.Id, cancellationToken)
            ?? throw new NotFoundException($"Revision {request.RevisionId} is not a revision of '{textVersion.Key}'.");
        var run = await db.ImportRuns.AsNoTracking().SingleAsync(r => r.Id == revision.ImportRunId, cancellationToken);
        if (revision.Status != TextVersionRevisionStatus.Validated || run.Status != ImportRunStatus.Succeeded)
        {
            throw new DomainRuleException($"Revision {revision.Id} is {revision.Status}, not a held (validated) revision. Nothing was changed.");
        }

        string message;
        Guid? superseded = null;
        if (request.Choice == HeldRevisionDecision.Reject)
        {
            revision.Discard($"Rejected by owner decision: {request.Decision}");
            await db.SaveChangesAsync(cancellationToken);
            message = $"Held revision {revision.Id} was rejected and marked discarded; the published revision is unchanged.";
        }
        else
        {
            // Enforcement point "publication" (I-06): the held revision's dataset must still allow local storage.
            var datasetId = await db.DatasetVersions.Where(v => v.Id == revision.DatasetVersionId).Select(v => v.DatasetId).SingleAsync(cancellationToken);
            var allowed = await db.UsageVerdicts.AnyAsync(
                v => v.DatasetId == datasetId && v.Use == UsageType.LocalStorage && v.Outcome == UsageVerdictOutcome.Allowed, cancellationToken);
            if (!allowed)
            {
                throw new DomainRuleException($"Local storage is not allowed for the dataset of revision {revision.Id}; nothing was published.");
            }

            // The new revision's locators are derived and checked before anything is switched; a refusal changes nothing.
            var prepared = await locators.PrepareAsync(textVersion, revision.Id, textVersion.CurrentRevisionId, cancellationToken);
            var at = clock.GetUtcNow();
            if (textVersion.CurrentRevisionId is { } currentId)
            {
                var current = await db.Revisions.SingleAsync(r => r.Id == currentId, cancellationToken);
                textVersion.WithdrawForReplacement(current, at);
                await db.SaveChangesAsync(cancellationToken);
                textVersion.PublishReplacement(revision, at, request.Decision);
                superseded = current.Id;
                message = $"Revision {revision.Id} is published and current; revision {current.Id} is superseded (kept, unchanged).";
            }
            else
            {
                textVersion.Publish(revision, at);
                message = $"Revision {revision.Id} is published and current.";
            }

            await db.SaveChangesAsync(cancellationToken);
            message = $"{message} {await locators.RecordAsync(prepared, revision, cancellationToken)}";
        }

        await transaction.CommitAsync(cancellationToken);
        return new DecideHeldRevisionResult(textVersion.Key, request.Choice.ToString(), revision.Id, revision.Status.ToString(), superseded, message);
    }
}
