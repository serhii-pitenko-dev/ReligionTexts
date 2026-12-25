using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A dating hypothesis: one <see cref="DateClaim"/> about one subject (DOMAIN_MODEL §5.3; LIB-10; I-04). Several
/// hypotheses may exist for the same subject and event, side by side: none of them is preferred, merged or replaced by
/// another, and recording a new one never changes a recorded one.
/// </summary>
/// <remarks>
/// <para>
/// <b>Subject.</b> In M07-E the only subject is a <see cref="Work"/>. Collections, witnesses and scribal hands are the
/// model's other subjects (§5.3); they get their own subject columns when those blocks need them, not before.
/// </para>
/// <para>
/// <b>Event and subject.</b> A work's hypothesis dates its composition or a textual-formation stage (§6.10). Translation
/// dates belong to works only when the work is an ancient version, which the work record does not model yet, and to
/// translation publications; witness production belongs to witnesses and hands; edition dates to publications; the
/// subjects of canonization are not defined. Those events are refused for works here.
/// </para>
/// </remarks>
public sealed class DatingHypothesis
{
    // EF Core materializes through this constructor; Create sets every property.
    private DatingHypothesis()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among dating hypotheses. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The dated work.</summary>
    public Guid WorkId { get; private set; }

    public DateClaim Claim { get; private set; } = null!;

    /// <summary>The decision that authorized this record, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the hypothesis (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The events a work's hypothesis may date: composition and textual formation (§6.10).</summary>
    public static bool IsWorkEvent(DatingEventType eventType) =>
        eventType is DatingEventType.Composition or DatingEventType.TextualFormation;

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static DatingHypothesis Create(string key, Work work, DateClaim claim, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(claim);

        var validKey = Guard.Key(key, "A dating hypothesis key");
        if (claim.Citations.Count == 0)
        {
            // I-04, a rule of the hypothesis (DateClaim leaves the evidence to its owner); the message is unchanged since M07-E.
            throw new DomainInvariantException("A date claim needs at least one citation that states the date (I-04).");
        }

        if (!IsWorkEvent(claim.EventType))
        {
            throw new DomainInvariantException(
                $"Dating hypothesis '{validKey}' dates the event {claim.EventType} of the work '{work.Key}'; a work's hypothesis " +
                "dates its Composition or a TextualFormation stage only.");
        }

        var hypothesis = new DatingHypothesis
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            WorkId = work.Id,
            Claim = claim,
            DecisionReference = Guard.NotBlank(decisionReference, $"The decision reference of dating hypothesis '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a dating hypothesis is recorded"),
        };

        if (claim.CheckedOn > DateOnly.FromDateTime(hypothesis.RecordedAt.UtcDateTime))
        {
            throw new DomainInvariantException(
                $"The check date of dating hypothesis '{validKey}' cannot be later than the recording date.");
        }

        return hypothesis;
    }
}
