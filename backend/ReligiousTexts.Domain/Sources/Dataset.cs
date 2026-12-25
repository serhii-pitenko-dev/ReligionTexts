using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// A dataset: a distributable body of data whose provenance and rights are tracked (DOMAIN_MODEL §5.2). It is the
/// aggregate root of its versions (with their files), its rights evaluations, its usage authorizations and the stored
/// verdicts computed from them (R-35).
/// </summary>
/// <remarks>
/// A dataset record authorizes nothing. A use is allowed only when <see cref="UsagePolicy"/> allows it: a current rights
/// evaluation that does not deny or leave the use unknown, and an approved owner authorization for that use under
/// that evaluation (D-084, D-093, D-094). Every change to the evaluation or the authorizations recomputes
/// <see cref="Verdicts"/> in the same transaction.
/// </remarks>
public sealed class Dataset
{
    private readonly List<DatasetVersion> _versions = [];
    private readonly List<RightsEvaluation> _rightsEvaluations = [];
    private readonly List<UsageAuthorization> _authorizations = [];
    private readonly List<UsageVerdict> _verdicts = [];

    // EF Core materializes through this constructor (step 4); Create sets every property.
    private Dataset()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among datasets. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    public string Title { get; private set; } = null!;

    public DatasetKind Kind { get; private set; }

    /// <summary>The distributor as it names itself, for example <c>eBible.org</c>, or null for demonstration data.</summary>
    public string? Distributor { get; private set; }

    /// <summary>The versions recorded so far. A stored dataset has them only when the query includes them.</summary>
    public IReadOnlyList<DatasetVersion> Versions => _versions.AsReadOnly();

    /// <summary>All evaluations, current and superseded. Loaded only when the query includes them.</summary>
    public IReadOnlyList<RightsEvaluation> RightsEvaluations => _rightsEvaluations.AsReadOnly();

    /// <summary>All owner authorizations, including refused and revoked ones. Loaded only when the query includes them.</summary>
    public IReadOnlyList<UsageAuthorization> Authorizations => _authorizations.AsReadOnly();

    /// <summary>One stored verdict per use once evaluated. Loaded only when the query includes them.</summary>
    public IReadOnlyList<UsageVerdict> Verdicts => _verdicts.AsReadOnly();

    public RightsEvaluation? CurrentRightsEvaluation => _rightsEvaluations.SingleOrDefault(e => e.IsCurrent);

    public static Dataset Create(string key, string title, DatasetKind kind, string? distributor = null) => new()
    {
        Id = Guid.CreateVersion7(),
        Key = Guard.Key(key, "A dataset key"),
        Title = Guard.NotBlank(title, "A dataset title"),
        Kind = Guard.Defined(kind, "The dataset kind"),
        Distributor = Guard.NullOrNotBlank(distributor, "A distributor"),
    };

    /// <summary>
    /// Records a rights evaluation as the current one. The previous evaluation is kept and marked superseded; its
    /// authorizations no longer apply. Verdicts are recomputed.
    /// </summary>
    public RightsEvaluation RecordRightsEvaluation(
        RightsClassification classification,
        string licence,
        string termsUrl,
        string termsVerbatim,
        IEnumerable<UsageDecision> decisions,
        DateOnly evaluatedOn,
        string evaluator,
        string? notes,
        DateTimeOffset recordedAt)
    {
        var evaluation = RightsEvaluation.Create(
            Id, classification, licence, termsUrl, termsVerbatim, decisions, evaluatedOn, evaluator, notes, recordedAt);

        CurrentRightsEvaluation?.Supersede(recordedAt);
        _rightsEvaluations.Add(evaluation);
        RecomputeVerdicts(recordedAt);
        return evaluation;
    }

    /// <summary>Records the owner's approval of one use under the current evaluation and recomputes the verdicts.</summary>
    public UsageAuthorization Authorize(
        UsageType use, AuthorizationBasis basis, string decisionReference, DateTimeOffset decidedAt)
    {
        var evaluation = CurrentRightsEvaluation
            ?? throw new DomainInvariantException($"Dataset '{Key}' has no rights evaluation; a use cannot be authorized without one.");

        if (_authorizations.Any(a => a.Use == use && a.RightsEvaluationId == evaluation.Id && a.Status == UsageAuthorizationStatus.Approved))
        {
            throw new DomainInvariantException($"Dataset '{Key}' already has an approved {use} authorization under the current evaluation.");
        }

        var authorization = UsageAuthorization.Approve(Id, evaluation.Id, use, basis, decisionReference, decidedAt);
        _authorizations.Add(authorization);
        RecomputeVerdicts(decidedAt);
        return authorization;
    }

    /// <summary>
    /// Restates the approved authorization of one use under the current evaluation (M08, Bridge run 20261120-004): the
    /// approval decided at <paramref name="restatedDecidedAt"/> is marked superseded and kept, and a new approval with the
    /// clearer <paramref name="decisionReference"/> names it. A restatement records the basis of a use the owner has already
    /// approved; it is never a new permission, so the use's verdict must be allowed before and after, and it can neither
    /// revive a refused or revoked use nor approve one that is pending.
    /// </summary>
    /// <exception cref="DomainInvariantException">No such approval is in force, the new decision is not later, or the verdict would change.</exception>
    public UsageAuthorization Restate(
        UsageType use, DateTimeOffset restatedDecidedAt, AuthorizationBasis basis, string decisionReference, DateTimeOffset decidedAt)
    {
        var evaluation = CurrentRightsEvaluation
            ?? throw new DomainInvariantException($"Dataset '{Key}' has no rights evaluation; there is no authorization to restate.");
        var restated = _authorizations.SingleOrDefault(
                a => a.Use == use && a.RightsEvaluationId == evaluation.Id && a.Status == UsageAuthorizationStatus.Approved)
            ?? throw new DomainInvariantException(
                $"Dataset '{Key}' has no approved {use} authorization in force; a restatement never approves a use that is not approved.");
        if (restated.DecidedAt != restatedDecidedAt)
        {
            throw new DomainInvariantException(
                $"The approved {use} authorization of dataset '{Key}' was decided at {restated.DecidedAt:O}, not at {restatedDecidedAt:O}; " +
                "a restatement names exactly the approval it restates.");
        }

        if (decidedAt <= restated.DecidedAt)
        {
            throw new DomainInvariantException(
                $"A restatement of the {use} authorization of dataset '{Key}' is decided after the approval it restates.");
        }

        var before = UsagePolicy.Evaluate(this, use).Outcome;
        var authorization = UsageAuthorization.Restatement(restated, basis, decisionReference, decidedAt);
        restated.Supersede(decidedAt);
        _authorizations.Add(authorization);
        if (before != UsageVerdictOutcome.Allowed || UsagePolicy.Evaluate(this, use).Outcome != UsageVerdictOutcome.Allowed)
        {
            throw new DomainInvariantException(
                $"Restating the {use} authorization of dataset '{Key}' would change its verdict; a restatement is never a new permission.");
        }

        RecomputeVerdicts(decidedAt);
        return authorization;
    }

    /// <summary>Revokes the approved authorization of one use under the current evaluation and recomputes the verdicts.</summary>
    public void Revoke(UsageType use, string reason, DateTimeOffset at)
    {
        var evaluation = CurrentRightsEvaluation;
        var authorization = _authorizations.SingleOrDefault(
                a => a.Use == use && a.RightsEvaluationId == evaluation?.Id && a.Status == UsageAuthorizationStatus.Approved)
            ?? throw new DomainInvariantException($"Dataset '{Key}' has no approved {use} authorization to revoke.");

        authorization.Revoke(reason, at);
        RecomputeVerdicts(at);
    }

    /// <summary>Recomputes the stored verdict of every use from the current evaluation and authorizations.</summary>
    public void RecomputeVerdicts(DateTimeOffset at)
    {
        var computedAt = Guard.Timestamp(at, "The verdict computation time");
        foreach (var use in Enum.GetValues<UsageType>())
        {
            var verdict = _verdicts.SingleOrDefault(v => v.Use == use);
            if (verdict is null)
            {
                verdict = UsageVerdict.Create(Id, use);
                _verdicts.Add(verdict);
            }

            var (outcome, reason) = UsagePolicy.Evaluate(this, use);
            verdict.Set(outcome, reason, CurrentRightsEvaluation?.Id, computedAt);
        }
    }

    /// <summary>Throws unless the stored verdict allows <paramref name="use"/>. A missing verdict counts as denied.</summary>
    /// <exception cref="DomainInvariantException">The use is not allowed.</exception>
    public void EnsureAllowed(UsageType use)
    {
        var verdict = _verdicts.SingleOrDefault(v => v.Use == use);
        if (verdict?.Outcome != UsageVerdictOutcome.Allowed)
        {
            throw new DomainInvariantException(
                $"{use} is not allowed for dataset '{Key}': {verdict?.Reason ?? "no verdict is recorded (denied by default)."}");
        }
    }

    /// <summary>
    /// Records a newly acquired version with its file. Storing the file is local storage, so the use must be allowed.
    /// </summary>
    /// <param name="anchorKind">What identifies the version.</param>
    /// <param name="anchorValue">The anchor exactly as the source gives it, for example an HTTP <c>Last-Modified</c> value.</param>
    /// <param name="recordedAt">When the version is recorded; stored in UTC.</param>
    /// <param name="termsVerifiedAt">When the published terms were re-checked for this acquisition.</param>
    public DatasetVersion RecordAcquiredVersion(
        DatasetVersionAnchorKind anchorKind,
        string anchorValue,
        DateTimeOffset recordedAt,
        DateTimeOffset termsVerifiedAt,
        string storageKey,
        string originalName,
        string sourceUrl,
        string sha256,
        long sizeBytes,
        string mediaType,
        DateTimeOffset retrievedAt)
    {
        EnsureAllowed(UsageType.LocalStorage);

        if (_versions.Any(v => v.Files.Any(f => f.Sha256 == sha256)))
        {
            throw new DomainInvariantException($"Dataset '{Key}' already has a version with a file of SHA-256 {sha256}.");
        }

        var version = DatasetVersion.Create(Id, anchorKind, anchorValue, recordedAt, CurrentRightsEvaluation!.Id, termsVerifiedAt);
        version.AddFile(storageKey, originalName, sourceUrl, sha256, sizeBytes, mediaType, retrievedAt);
        _versions.Add(version);
        return version;
    }
}
