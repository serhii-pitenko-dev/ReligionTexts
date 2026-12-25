namespace ReligiousTexts.Domain.Sources;

/// <summary>Whether a dataset holds demonstration placeholders or comes from a real source (M04 blueprint §10–§11).</summary>
public enum DatasetKind
{
    /// <summary>Project-authored neutral placeholders, never religious text. Always flagged as demonstration data.</summary>
    Demonstration = 1,

    /// <summary>
    /// Data from a real source. Every use needs a rights evaluation and an owner authorization (D-084, D-094, D-097),
    /// enforced through <see cref="UsagePolicy"/> and the stored verdicts.
    /// </summary>
    Source = 2,
}
