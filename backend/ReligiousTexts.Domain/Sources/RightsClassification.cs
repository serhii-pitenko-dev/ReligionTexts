namespace ReligiousTexts.Domain.Sources;

/// <summary>The eligibility class of a rights evaluation (LICENSING_ASSESSMENT §2).</summary>
public enum RightsClassification
{
    /// <summary><c>VS</c>: verified suitable under the stated conditions.</summary>
    VerifiedSuitable = 1,

    /// <summary><c>CS</c>: conditionally suitable.</summary>
    ConditionallySuitable = 2,

    /// <summary><c>RC</c>: requires clarification or permission.</summary>
    RequiresClarification = 3,

    /// <summary><c>EX</c>: excluded by an owner decision.</summary>
    Excluded = 4,

    /// <summary><c>NS</c>: not suitable.</summary>
    NotSuitable = 5,

    /// <summary><c>IE</c>: insufficient evidence.</summary>
    InsufficientEvidence = 6,
}
