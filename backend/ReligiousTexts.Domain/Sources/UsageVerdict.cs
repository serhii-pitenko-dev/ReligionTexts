namespace ReligiousTexts.Domain.Sources;

public enum UsageVerdictOutcome
{
    Allowed = 1,

    Denied = 2,
}

/// <summary>
/// The stored result of <see cref="UsagePolicy"/> for one use of a dataset (R-35). It is recomputed by
/// <see cref="Dataset.RecomputeVerdicts"/> in the same transaction as every change to the evaluation or the
/// authorizations. Queries and import steps select through it; a missing verdict counts as denied.
/// </summary>
public sealed class UsageVerdict
{
    // EF Core materializes through this constructor.
    private UsageVerdict()
    {
    }

    public Guid DatasetId { get; private set; }

    public UsageType Use { get; private set; }

    public UsageVerdictOutcome Outcome { get; private set; }

    /// <summary>Why the use is allowed or denied, in English, for logs and the provenance display.</summary>
    public string Reason { get; private set; } = null!;

    /// <summary>The evaluation the verdict was computed from, or null when there is none.</summary>
    public Guid? RightsEvaluationId { get; private set; }

    public DateTimeOffset ComputedAt { get; private set; }

    internal static UsageVerdict Create(Guid datasetId, UsageType use) => new() { DatasetId = datasetId, Use = use };

    internal void Set(UsageVerdictOutcome outcome, string reason, Guid? rightsEvaluationId, DateTimeOffset computedAt)
    {
        Outcome = outcome;
        Reason = reason;
        RightsEvaluationId = rightsEvaluationId;
        ComputedAt = computedAt;
    }
}
