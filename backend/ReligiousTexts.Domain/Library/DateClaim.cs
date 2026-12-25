using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A dated claim (DOMAIN_MODEL §5.1, §6.10; R-30): which event it dates, the <see cref="HistoricalDate"/>, what kind of
/// claim it is and on what basis, its scholarly status, its own verification and the citations that state it.
/// </summary>
/// <remarks>
/// <para>
/// <b>Own verification.</b> <see cref="VerificationLevel"/>, <see cref="CheckedOn"/> and <see cref="VerificationBasis"/>
/// say how this claim was checked against its sources. They are independent of the cited references' levels: a
/// reference whose metadata is verified (V) never makes a claim that cites it verified, and nothing derives one level
/// from the other.
/// </para>
/// <para>
/// <b>Display eligibility.</b> A claim at level RS is stored but never displayed as a date until it is confirmed from a
/// reference work (§6.10, HISTORICAL_CHRONOLOGY §5): <see cref="IsDisplayable"/> is true only for V and VA. Read queries
/// apply the same rule in the database query (W-09).
/// </para>
/// <para>
/// <b>Status.</b> <see cref="DatingStatus.WidelyHeld"/>, <see cref="DatingStatus.MinorityView"/> and
/// <see cref="DatingStatus.Disputed"/> are claims about scholarship in their own right: each needs its own citations
/// (<see cref="StatusCitations"/>), separate from those that give the date. Without such evidence the status is
/// <see cref="DatingStatus.Unassessed"/>, which takes no status citation; consensus is never assumed.
/// </para>
/// <para>
/// <b>Citations.</b> Both lists keep their given order, stored as positions. The evidence an owner requires is that owner's
/// rule: a <see cref="DatingHypothesis"/> needs at least one citation that states the date (I-04); a publication's date
/// claim may rest on source metadata instead (<c>PublicationDateClaim</c>, INT-02).
/// </para>
/// </remarks>
public sealed class DateClaim
{
    private readonly List<Citation> _citations = [];
    private readonly List<Citation> _statusCitations = [];

    // EF Core materializes through this constructor; Create sets every property.
    private DateClaim()
    {
    }

    public DatingEventType EventType { get; private set; }

    public HistoricalDate Date { get; private set; } = null!;

    public DateClaimType ClaimType { get; private set; }

    public DatingBasis Basis { get; private set; }

    public DatingStatus Status { get; private set; }

    /// <summary>The citations that support <see cref="Status"/>; empty when the status is unassessed.</summary>
    public IReadOnlyList<Citation> StatusCitations => _statusCitations.AsReadOnly();

    /// <summary>How this claim (not the cited references) was checked: V, VA or RS.</summary>
    public VerificationLevel VerificationLevel { get; private set; }

    /// <summary>The date of the check that gave <see cref="VerificationLevel"/>.</summary>
    public DateOnly CheckedOn { get; private set; }

    /// <summary>What was read to check this claim, such as the research record and the cited pages.</summary>
    public string VerificationBasis { get; private set; } = null!;

    /// <summary>The citations that state the date, in their order. A dating hypothesis requires at least one (I-04).</summary>
    public IReadOnlyList<Citation> Citations => _citations.AsReadOnly();

    /// <summary>True only for V and VA. An RS claim is stored but never displayed as a date.</summary>
    public bool IsDisplayable => IsDisplayableLevel(VerificationLevel);

    /// <summary>The display rule of §6.10 for one level: V and VA are displayable, RS (and any future level) is not.</summary>
    public static bool IsDisplayableLevel(VerificationLevel level) =>
        level is VerificationLevel.Verified or VerificationLevel.VerifiedFromArchive;

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static DateClaim Create(
        DatingEventType eventType,
        HistoricalDate date,
        DateClaimType claimType,
        DatingBasis basis,
        DatingStatus status,
        IEnumerable<Citation> statusCitations,
        VerificationLevel verificationLevel,
        DateOnly checkedOn,
        string verificationBasis,
        IEnumerable<Citation> citations)
    {
        ArgumentNullException.ThrowIfNull(date);
        ArgumentNullException.ThrowIfNull(statusCitations);
        ArgumentNullException.ThrowIfNull(citations);

        var claim = new DateClaim
        {
            EventType = Guard.Defined(eventType, "The event type of a date claim"),
            Date = date,
            ClaimType = Guard.Defined(claimType, "The claim type of a date claim"),
            Basis = Guard.Defined(basis, "The basis of a date claim"),
            Status = Guard.Defined(status, "The status of a date claim"),
            VerificationLevel = Guard.Defined(verificationLevel, "The verification level of a date claim"),
            CheckedOn = checkedOn == default
                ? throw new DomainInvariantException("The check date of a date claim is required.")
                : checkedOn,
            VerificationBasis = Guard.NotBlank(verificationBasis, "The verification basis of a date claim"),
        };

        claim._citations.AddRange(Citation.InOrder(citations, "The citations of a date claim"));
        claim._statusCitations.AddRange(Citation.InOrder(statusCitations, "The status citations of a date claim"));
        if (claim.Status == DatingStatus.Unassessed && claim._statusCitations.Count > 0)
        {
            throw new DomainInvariantException(
                "An unassessed date claim has no status citations; a status citation supports a WidelyHeld, MinorityView or Disputed status.");
        }

        if (claim.Status != DatingStatus.Unassessed && claim._statusCitations.Count == 0)
        {
            throw new DomainInvariantException(
                $"The status {claim.Status} is a claim about scholarship and needs at least one status citation of its own; " +
                "without that evidence the status is Unassessed.");
        }

        return claim;
    }
}

/// <summary>The event a date claim dates (D-065, TL-04; HISTORICAL_CHRONOLOGY §1 codes).</summary>
public enum DatingEventType
{
    /// <summary><c>C</c>: estimated composition of a work. Never a manuscript date.</summary>
    Composition = 1,

    /// <summary><c>H</c>: a textual-formation hypothesis (stages, additions, redaction). Always attributed, never a fact.</summary>
    TextualFormation = 2,

    /// <summary><c>W</c>: production of a physical witness. Only for witnesses and scribal hands (not modelled yet).</summary>
    WitnessProduction = 3,

    /// <summary><c>T</c>: a translation. For ancient versions and translation publications (not modelled yet).</summary>
    Translation = 4,

    /// <summary><c>E</c>: a modern edition or digital input. Only for publications (not modelled yet).</summary>
    EditionOrDigitalInput = 5,

    /// <summary>Canonization. Its subjects are not yet defined by the domain model.</summary>
    Canonization = 6,
}

/// <summary>Who makes the claim (DOMAIN_MODEL §6.10).</summary>
public enum DateClaimType
{
    Traditional = 1,
    Scholarly = 2,
    Catalogue = 3,
    Bibliographic = 4,
}

/// <summary>What the claim rests on (DOMAIN_MODEL §6.10).</summary>
public enum DatingBasis
{
    Palaeographic = 1,
    Radiocarbon = 2,
    Colophon = 3,
    InternalEvidence = 4,
    CitationByLaterAuthors = 5,
    CatalogueStatement = 6,
    TraditionalAccount = 7,
    Other = 8,
}

/// <summary>
/// The claim's standing in scholarship (DOMAIN_MODEL §6.10). Every value except <see cref="Unassessed"/> needs its own
/// citations; <see cref="Unassessed"/> is the default and asserts nothing.
/// </summary>
public enum DatingStatus
{
    Unassessed = 1,
    WidelyHeld = 2,
    MinorityView = 3,
    Disputed = 4,
}
