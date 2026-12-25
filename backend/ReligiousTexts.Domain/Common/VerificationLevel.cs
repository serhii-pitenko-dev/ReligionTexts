namespace ReligiousTexts.Domain.Common;

/// <summary>
/// How a recorded statement was checked, with the three levels the M02 research defined (CHRISTIAN_SOURCES §2 legend,
/// HISTORICAL_CHRONOLOGY, BUDDHIST_SOURCES §2; DOMAIN_MODEL §5.2, §6.10). The codes <c>V</c>, <c>VA</c> and <c>RS</c> are
/// those of the research documents; <see cref="VerificationLevels"/> converts between codes and values.
/// </summary>
/// <remarks>
/// A level belongs to the record it is stored on and to its check date. For a bibliographic reference it says how that
/// reference's metadata (that the publication exists, with these authors, title and other values) was checked. It says
/// nothing about any statement that cites the reference: a statement has its own level (for example a future
/// <c>DateClaim</c>, DOMAIN_MODEL §6.10), and a verified reference never makes a citing statement verified.
/// </remarks>
public enum VerificationLevel
{
    /// <summary><c>V</c>: confirmed in the source itself, read live on the check date (its pages, files or data retrieved).</summary>
    Verified = 1,

    /// <summary><c>VA</c>: confirmed only from an archived snapshot (Internet Archive), because the live source was not reachable.</summary>
    VerifiedFromArchive = 2,

    /// <summary>
    /// <c>RS</c>: reported in search results or secondary sources, not independently confirmed. It is never presented as
    /// verified.
    /// </summary>
    ReportedNotConfirmed = 3,
}

/// <summary>The research codes of <see cref="VerificationLevel"/>: <c>V</c>, <c>VA</c>, <c>RS</c>. Codes compare ordinally.</summary>
public static class VerificationLevels
{
    public static string Code(VerificationLevel level) => level switch
    {
        VerificationLevel.Verified => "V",
        VerificationLevel.VerifiedFromArchive => "VA",
        VerificationLevel.ReportedNotConfirmed => "RS",
        _ => throw new DomainInvariantException($"Verification level '{level}' is not a defined VerificationLevel value."),
    };

    /// <exception cref="DomainInvariantException">The code is not exactly <c>V</c>, <c>VA</c> or <c>RS</c>.</exception>
    public static VerificationLevel Parse(string code) => code switch
    {
        "V" => VerificationLevel.Verified,
        "VA" => VerificationLevel.VerifiedFromArchive,
        "RS" => VerificationLevel.ReportedNotConfirmed,
        _ => throw new DomainInvariantException("A verification level is exactly one of the codes V, VA or RS."),
    };
}
