using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Commands;

/// <summary>
/// Revokes the owner authorization of one use of a dataset (PROVENANCE_AND_RIGHTS §6.4). The verdicts are recomputed
/// in the same transaction, so a revoked reading authorization withdraws the text from the reader at once. Stored
/// content is not deleted.
/// </summary>
public sealed record RevokeUsageAuthorization(string DatasetKey, UsageType Use, string Reason) : ICommand<RevokeUsageAuthorizationResult>;

public sealed record RevokeUsageAuthorizationResult(string DatasetKey, IReadOnlyList<(UsageType Use, bool Allowed, string Reason)> Verdicts);

internal sealed class RevokeUsageAuthorizationHandler(IAppDbContext db, TimeProvider clock)
    : IRequestHandler<RevokeUsageAuthorization, RevokeUsageAuthorizationResult>
{
    public async Task<RevokeUsageAuthorizationResult> Handle(RevokeUsageAuthorization request, CancellationToken cancellationToken)
    {
        var dataset = await db.LoadAggregateAsync(request.DatasetKey, cancellationToken)
            ?? throw new NotFoundException($"Dataset '{request.DatasetKey}' does not exist.");

        dataset.Revoke(request.Use, request.Reason, clock.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);

        return new RevokeUsageAuthorizationResult(
            dataset.Key,
            dataset.Verdicts.OrderBy(v => v.Use).Select(v => (v.Use, v.Outcome == UsageVerdictOutcome.Allowed, v.Reason)).ToList());
    }
}
