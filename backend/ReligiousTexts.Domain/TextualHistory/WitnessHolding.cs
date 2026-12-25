using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.TextualHistory;

/// <summary>
/// Where a manuscript witness, or one part of it, is held (DOMAIN_MODEL §5.5 <c>Holding</c>; LIB-11; M08, Bridge run
/// 20261120-004): the holding institution and its place, the shelfmark, and which part of the manuscript this holding is.
/// It keeps three things apart: the manuscript (the <see cref="Witness"/>), the part or fragment held under one shelfmark
/// (this record and its <see cref="Extent"/>) and the institution (<see cref="Institution"/>, <see cref="Place"/>). A
/// manuscript divided among institutions has one holding per part; P66 has three (Cologny, Dublin, Köln).
/// </summary>
/// <remarks>
/// <para>
/// <b>Sourced, never inferred.</b> Every value is written exactly as a cited source gives it (no normalization,
/// transliteration or translation). A shelfmark that the cited source does not give stays null (unknown); nothing is
/// derived from another holding. At least one citation of a recorded bibliographic reference supports the record (I-03:
/// holdings carry provenance).
/// </para>
/// <para>
/// <b>Not coverage.</b> <see cref="Contents"/> is what the cited source says the part contains, verbatim. It is not the
/// witness's extant coverage of a work, and nothing is derived from it or from the absence of transcription lines
/// (D-063, DOMAIN_MODEL §6.5).
/// </para>
/// <para>
/// <b>Own verification.</b> <see cref="VerificationLevel"/>, <see cref="CheckedOn"/> and <see cref="VerificationBasis"/> say
/// how this record was checked against its sources; a verified reference never makes the record verified. Recorded once,
/// never changed: a correction is a new record decided by the owner.
/// </para>
/// </remarks>
public sealed class WitnessHolding
{
    private readonly List<Citation> _citations = [];

    // EF Core materializes through this constructor; Create sets every property.
    private WitnessHolding()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among holdings, such as <c>ga-01-london-bl-add-ms-43725</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The held manuscript.</summary>
    public Guid WitnessId { get; private set; }

    /// <summary>The holding's place among the witness's holdings, from 1, in the curated order (which states no rank).</summary>
    public int Position { get; private set; }

    /// <summary>Whether the institution holds the whole extant manuscript, a part of it or a fragment, as the cited source says.</summary>
    public WitnessHoldingExtent Extent { get; private set; }

    /// <summary>The holding institution exactly as the cited source names it, for example <c>British Library</c>.</summary>
    public string Institution { get; private set; } = null!;

    /// <summary>The institution's place exactly as the cited source gives it, for example <c>London</c>.</summary>
    public string Place { get; private set; } = null!;

    /// <summary>The shelfmark or inventory number exactly as the cited source gives it, or null when it gives none (unknown).</summary>
    public string? Shelfmark { get; private set; }

    /// <summary>What this part contains or how large it is, verbatim from the cited source (leaves, books, pages), or null.</summary>
    public string? Contents { get; private set; }

    /// <summary>The citations that state the holding, in their order; at least one.</summary>
    public IReadOnlyList<Citation> Citations => _citations.AsReadOnly();

    /// <summary>How this record (not the cited references) was checked: V, VA or RS.</summary>
    public VerificationLevel VerificationLevel { get; private set; }

    /// <summary>The date of the check that gave <see cref="VerificationLevel"/>. It is not later than the recording date.</summary>
    public DateOnly CheckedOn { get; private set; }

    /// <summary>What was read to check the record, such as the retrieved catalogue page and its retrieval time.</summary>
    public string VerificationBasis { get; private set; } = null!;

    /// <summary>The decision that authorized this record, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the holding (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static WitnessHolding Create(
        string key,
        Witness witness,
        int position,
        WitnessHoldingExtent extent,
        string institution,
        string place,
        string? shelfmark,
        string? contents,
        IEnumerable<Citation> citations,
        VerificationLevel verificationLevel,
        DateOnly checkedOn,
        string verificationBasis,
        string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(witness);
        ArgumentNullException.ThrowIfNull(citations);

        var validKey = Guard.Key(key, "A witness holding key");
        string Text(string value, string what) => BibliographicReference.Verbatim(value, $"The {what} of witness holding '{validKey}'");

        var holding = new WitnessHolding
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            WitnessId = witness.Id,
            Position = position >= 1
                ? position
                : throw new DomainInvariantException($"The position of witness holding '{validKey}' starts at 1."),
            Extent = Guard.Defined(extent, $"The extent of witness holding '{validKey}'"),
            Institution = Text(institution, "institution"),
            Place = Text(place, "place"),
            Shelfmark = shelfmark is null ? null : Text(shelfmark, "shelfmark"),
            Contents = contents is null ? null : Text(contents, "contents"),
            VerificationLevel = Guard.Defined(verificationLevel, $"The verification level of witness holding '{validKey}'"),
            VerificationBasis = Guard.NotBlank(verificationBasis, $"The verification basis of witness holding '{validKey}'"),
            DecisionReference = Guard.NotBlank(decisionReference, $"The decision reference of witness holding '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a witness holding is recorded"),
        };

        if (checkedOn == default || checkedOn > DateOnly.FromDateTime(holding.RecordedAt.UtcDateTime))
        {
            throw new DomainInvariantException(
                $"The check date of witness holding '{validKey}' is required and cannot be later than the recording date.");
        }

        holding.CheckedOn = checkedOn;
        holding._citations.AddRange(Citation.InOrder(citations, $"The citations of witness holding '{validKey}'"));
        if (holding._citations.Count == 0)
        {
            throw new DomainInvariantException(
                $"Witness holding '{validKey}' has no citation; a holding carries its provenance (I-03).");
        }

        return holding;
    }
}

/// <summary>How much of the manuscript one <see cref="WitnessHolding"/> is, as its cited source says.</summary>
public enum WitnessHoldingExtent
{
    /// <summary>The institution holds the whole extant manuscript. The witness then has no other holding.</summary>
    Whole = 1,

    /// <summary>One part of a manuscript divided among holdings (for example one or more volumes, or a block of leaves).</summary>
    Part = 2,

    /// <summary>A fragment: a leaf or less, or pieces of leaves, separated from the rest of the manuscript.</summary>
    Fragment = 3,
}
