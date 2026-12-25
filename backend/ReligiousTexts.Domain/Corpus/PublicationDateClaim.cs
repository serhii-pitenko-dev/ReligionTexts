using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// A dated claim about one publication (DOMAIN_MODEL §5.4, §6.3; LIB-21): the date of the translation that the publication
/// carries, of its publication, or of a revision of its text, kept apart from one another and from the dates of works
/// (<see cref="DatingHypothesis"/>). It reuses <see cref="DateClaim"/> and its <see cref="HistoricalDate"/> unchanged.
/// Several claims may exist for one publication and event, side by side. None is preferred, and recording one never
/// changes another (M07, Bridge run 20261115-001).
/// </summary>
/// <remarks>
/// <para>
/// <b>Events and subjects</b> (§6.10). A <see cref="PublicationDateEvent.Translation"/> date is a <c>T</c> claim and only a
/// translation edition has one. A <see cref="PublicationDateEvent.Publication"/> or
/// <see cref="PublicationDateEvent.Revision"/> date is an <c>E</c> claim (edition or digital input). A publication never
/// takes a composition, textual-formation, witness-production or canonization date. The date of a digital package that
/// the library acquired is not a claim: it is the dataset version's anchor and the source file's retrieval time.
/// </para>
/// <para>
/// <b>Provenance.</b> Every claim carries its evidence (INT-02): citations of recorded bibliographic references, values read
/// in the source metadata of a dataset (<see cref="SourceMetadataEvidence"/>), or both. Neither kind of evidence verifies
/// the claim; the claim keeps its own verification level, and an RS claim is stored but never displayed
/// (<see cref="DateClaim.IsDisplayable"/>).
/// </para>
/// </remarks>
public sealed class PublicationDateClaim
{
    private readonly List<SourceMetadataEvidence> _sourceEvidence = [];

    // EF Core materializes through this constructor; Create sets every property.
    private PublicationDateClaim()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among publication date claims. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The dated publication.</summary>
    public Guid PublicationId { get; private set; }

    /// <summary>Which date of the publication this is. It fixes the claim's event type (<see cref="EventTypeOf"/>).</summary>
    public PublicationDateEvent Event { get; private set; }

    public DateClaim Claim { get; private set; } = null!;

    /// <summary>The source metadata evidence, in its order; may be empty when the claim has citations.</summary>
    public IReadOnlyList<SourceMetadataEvidence> SourceEvidence => _sourceEvidence.AsReadOnly();

    /// <summary>The decision that authorized this record, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the claim (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The event type of §6.10 for a publication date: <c>T</c> for a translation date, <c>E</c> for a publication or revision date.</summary>
    /// <exception cref="DomainInvariantException">The event is not a defined value.</exception>
    public static DatingEventType EventTypeOf(PublicationDateEvent dateEvent) => dateEvent switch
    {
        PublicationDateEvent.Translation => DatingEventType.Translation,
        PublicationDateEvent.Publication or PublicationDateEvent.Revision => DatingEventType.EditionOrDigitalInput,
        _ => throw new DomainInvariantException($"The publication date event '{dateEvent}' is not a defined PublicationDateEvent value."),
    };

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static PublicationDateClaim Create(
        string key,
        Publication publication,
        PublicationDateEvent dateEvent,
        DateClaim claim,
        IEnumerable<SourceMetadataEvidence> sourceEvidence,
        string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(publication);
        ArgumentNullException.ThrowIfNull(claim);
        ArgumentNullException.ThrowIfNull(sourceEvidence);

        var validKey = Guard.Key(key, "A publication date claim key");
        var validEvent = Guard.Defined(dateEvent, "The event of a publication date claim");
        if (claim.EventType != EventTypeOf(validEvent))
        {
            throw new DomainInvariantException(
                $"Publication date claim '{validKey}' dates the {validEvent} of '{publication.Key}' with a claim of event type " +
                $"{claim.EventType}; a Translation date is a Translation claim, a Publication or Revision date an EditionOrDigitalInput claim.");
        }

        if (validEvent == PublicationDateEvent.Translation && publication.Kind != PublicationKind.TranslationEdition)
        {
            throw new DomainInvariantException(
                $"Publication date claim '{validKey}' dates a translation, but '{publication.Key}' is a {publication.Kind}, " +
                "not a translation edition.");
        }

        var dateClaim = new PublicationDateClaim
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            PublicationId = publication.Id,
            Event = validEvent,
            Claim = claim,
            DecisionReference = Guard.NotBlank(decisionReference, $"The decision reference of publication date claim '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a publication date claim is recorded"),
        };
        dateClaim._sourceEvidence.AddRange(SourceMetadataEvidence.InOrder(
            sourceEvidence, $"The source metadata evidence of publication date claim '{validKey}'"));

        if (claim.Citations.Count == 0 && dateClaim._sourceEvidence.Count == 0)
        {
            throw new DomainInvariantException(
                $"Publication date claim '{validKey}' has no evidence; it needs at least one citation or one source metadata value (INT-02).");
        }

        if (claim.CheckedOn > DateOnly.FromDateTime(dateClaim.RecordedAt.UtcDateTime))
        {
            throw new DomainInvariantException(
                $"The check date of publication date claim '{validKey}' cannot be later than the recording date.");
        }

        if (dateClaim._sourceEvidence.Any(e => e.RetrievedAt > dateClaim.RecordedAt))
        {
            throw new DomainInvariantException(
                $"The source metadata of publication date claim '{validKey}' cannot have been retrieved after the claim is recorded.");
        }

        return dateClaim;
    }
}

/// <summary>Which date of a publication a <see cref="PublicationDateClaim"/> gives (LIB-21: kept separately).</summary>
public enum PublicationDateEvent
{
    /// <summary>The date of the translation that a translation edition carries (completion or first appearance, as the source dates it). A <c>T</c> claim.</summary>
    Translation = 1,

    /// <summary>The publication of this publication (edition), not of the work or of the translation it carries. An <c>E</c> claim.</summary>
    Publication = 2,

    /// <summary>A revision of this publication's text that the publisher identifies. An <c>E</c> claim.</summary>
    Revision = 3,
}
