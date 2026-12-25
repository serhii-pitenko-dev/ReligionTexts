using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Commands;

/// <summary>
/// Applies the curated rights record of a registered dataset without downloading anything (M08, Bridge run 20261120-004;
/// <c>rights record &lt;dataset&gt;</c>). It runs exactly the reconciliation that <see cref="AcquireSourcePackage"/> runs
/// before it downloads: a missing evaluation or authorization is recorded, a restatement is recorded while the approval it
/// restates is in force, a refused or revoked use is never re-approved, and a curated evaluation that differs from the
/// recorded one is refused with nothing changed unless it names that evaluation under <c>supersedes</c> with the owner
/// decision that asks for it (M10, Bridge run 20261129-001). The verdicts are recomputed in the same transaction. A dataset that is
/// not registered is refused: it is registered by acquiring it. Repeating the command changes nothing.
/// </summary>
public sealed record RecordSourceRights(string SourceKey) : ICommand<RecordSourceRightsResult>;

public sealed record RecordSourceRightsResult(
    string DatasetKey,
    string Outcome,
    IReadOnlyList<string> Messages,
    IReadOnlyList<(UsageType Use, bool Allowed, string Reason)> Verdicts);

internal sealed class RecordSourceRightsHandler(
    IAppDbContext db, ICuratedSourceCatalog catalog, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordSourceRights, RecordSourceRightsResult>
{
    public async Task<RecordSourceRightsResult> Handle(RecordSourceRights request, CancellationToken cancellationToken)
    {
        var source = catalog.Find(request.SourceKey)
            ?? throw new NotFoundException($"Source '{request.SourceKey}' is not defined in the curated sources.");

        // The acquisition's lock: rights are never reconciled while the same dataset is being acquired.
        await using var held = await exclusiveLock.TryAcquireAsync($"acquire:{source.Key}", cancellationToken)
            ?? throw new DomainRuleException($"Another acquisition or rights record of '{source.Key}' is running. Nothing was changed.");

        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken)
            ?? throw new DomainRuleException(
                $"Dataset '{source.Key}' is not registered; it is registered with its rights by 'acquire {source.Key}'. Nothing was changed.");

        var messages = new List<string>();
        AcquireSourcePackageHandler.RecordCuratedRights(dataset, source, clock.GetUtcNow(), messages);
        var outcome = db.ChangeTracker.HasChanges() ? "Recorded" : "Unchanged";
        await db.SaveChangesAsync(cancellationToken);
        if (messages.Count == 0)
        {
            messages.Add("The recorded rights evaluation and authorizations already match the curated record; nothing was changed.");
        }

        return new RecordSourceRightsResult(
            dataset.Key,
            outcome,
            messages,
            dataset.Verdicts.OrderBy(v => v.Use).Select(v => (v.Use, v.Outcome == UsageVerdictOutcome.Allowed, v.Reason)).ToList());
    }
}
