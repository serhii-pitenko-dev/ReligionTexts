namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// The research assessment of one use under the evaluated terms (LICENSING_ASSESSMENT §2). An assessment is not an
/// authorization: every use also needs an owner authorization (PROVENANCE_AND_RIGHTS §5).
/// </summary>
public enum UsageAssessment
{
    /// <summary><c>Y</c>: allowed by the stated terms, subject to their attribution and notice conditions.</summary>
    Allowed = 1,

    /// <summary><c>Y-NC</c>: allowed for non-commercial purposes only.</summary>
    AllowedNonCommercial = 2,

    /// <summary><c>Y-SA</c>: allowed; share-alike applies when adapted material is shared.</summary>
    AllowedShareAlike = 3,

    /// <summary><c>Y-NC-SA</c>.</summary>
    AllowedNonCommercialShareAlike = 4,

    /// <summary><c>Y-V</c>: allowed verbatim only.</summary>
    AllowedVerbatimOnly = 5,

    /// <summary><c>?</c>: the terms are silent or ambiguous. Never read as permission (D-084).</summary>
    Unknown = 6,

    /// <summary><c>N</c>: not allowed without permission.</summary>
    NotAllowed = 7,

    /// <summary><c>EX</c>: excluded by an owner decision (D-076).</summary>
    Excluded = 8,
}
