using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>The state of an owner authorization. A use without an authorization is pending, and pending is denied.</summary>
public enum UsageAuthorizationStatus
{
    Approved = 1,

    Refused = 2,

    /// <summary>Was approved and has been withdrawn. A revoked use is denied from the moment it is revoked.</summary>
    Revoked = 3,

    /// <summary>
    /// Was approved and has been restated by a later approval of the same use under the same evaluation, which names it
    /// (<see cref="UsageAuthorization.RestatesId"/>). The use stays allowed throughout; only the recorded basis is replaced.
    /// The superseded record is otherwise kept unchanged (M08, Bridge run 20261120-004).
    /// </summary>
    Superseded = 4,
}

/// <summary>Why an authorization was given (PROVENANCE_AND_RIGHTS §4.3).</summary>
public enum AuthorizationBasis
{
    /// <summary>An explicit decision of the project owner, identified by its decision reference.</summary>
    OwnerDecision = 1,
}

/// <summary>
/// The owner's decision on one use of a dataset under one rights evaluation (PROVENANCE_AND_RIGHTS §4.3).
/// It is an entity of the <see cref="Dataset"/> aggregate, created by <see cref="Dataset.Authorize"/>.
/// </summary>
public sealed class UsageAuthorization
{
    // EF Core materializes through this constructor; Create sets every property.
    private UsageAuthorization()
    {
    }

    public Guid Id { get; private set; }

    public Guid DatasetId { get; private set; }

    /// <summary>The evaluation this authorization approves. A later evaluation needs its own authorizations.</summary>
    public Guid RightsEvaluationId { get; private set; }

    public UsageType Use { get; private set; }

    public UsageAuthorizationStatus Status { get; private set; }

    public AuthorizationBasis Basis { get; private set; }

    /// <summary>Where the owner's decision is recorded, exactly as given.</summary>
    public string DecisionReference { get; private set; } = null!;

    public DateTimeOffset DecidedAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public string? RevocationReason { get; private set; }

    /// <summary>When a later restatement superseded this approval; null unless <see cref="Status"/> is Superseded.</summary>
    public DateTimeOffset? SupersededAt { get; private set; }

    /// <summary>
    /// The approval this one restates, or null. A restatement records a clearer or corrected basis for a use that the
    /// owner had already approved; it never widens or narrows the use (see <see cref="Dataset.Restate"/>).
    /// </summary>
    public Guid? RestatesId { get; private set; }

    internal static UsageAuthorization Approve(
        Guid datasetId, Guid rightsEvaluationId, UsageType use, AuthorizationBasis basis, string decisionReference,
        DateTimeOffset decidedAt) => new()
    {
        Id = Guid.CreateVersion7(),
        DatasetId = datasetId,
        RightsEvaluationId = rightsEvaluationId,
        Use = Guard.Defined(use, "The use"),
        Status = UsageAuthorizationStatus.Approved,
        Basis = Guard.Defined(basis, "The authorization basis"),
        DecisionReference = Guard.NotBlank(decisionReference, "The decision reference"),
        DecidedAt = Guard.Timestamp(decidedAt, "The decision time"),
    };

    internal static UsageAuthorization Restatement(
        UsageAuthorization restated, AuthorizationBasis basis, string decisionReference, DateTimeOffset decidedAt)
    {
        var authorization = Approve(restated.DatasetId, restated.RightsEvaluationId, restated.Use, basis, decisionReference, decidedAt);
        authorization.RestatesId = restated.Id;
        return authorization;
    }

    internal void Supersede(DateTimeOffset at)
    {
        if (Status != UsageAuthorizationStatus.Approved)
        {
            throw new DomainInvariantException($"The {Use} authorization is {Status}; only an approved authorization can be restated.");
        }

        SupersededAt = Guard.Timestamp(at, "The time an authorization is superseded");
        Status = UsageAuthorizationStatus.Superseded;
    }

    internal void Revoke(string reason, DateTimeOffset at)
    {
        if (Status != UsageAuthorizationStatus.Approved)
        {
            throw new DomainInvariantException($"The {Use} authorization is {Status}; only an approved authorization can be revoked.");
        }

        RevocationReason = Guard.NotBlank(reason, "The revocation reason");
        RevokedAt = Guard.Timestamp(at, "The revocation time");
        Status = UsageAuthorizationStatus.Revoked;
    }
}
