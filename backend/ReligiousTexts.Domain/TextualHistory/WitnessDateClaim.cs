using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.TextualHistory;

/// <summary>
/// A dated claim about when a manuscript witness was produced (DOMAIN_MODEL §5.5, §6.10: event <c>W</c>; LIB-11; M08,
/// Bridge run 20261120-004). It reuses <see cref="DateClaim"/> and its <see cref="HistoricalDate"/> unchanged, as
/// <see cref="Corpus.PublicationDateClaim"/> does for publications, and is kept apart from the dates of works
/// (<see cref="DatingHypothesis"/>, composition and textual formation): a manuscript's date is never a date of the work it
/// carries, and a work's date is never a manuscript's.
/// </summary>
/// <remarks>
/// Several claims may exist for one witness, side by side, when sources differ (the British Library and the INTF date
/// Codex Sinaiticus differently). None is preferred, merged or replaced, and recording one never changes another. Each
/// claim needs at least one citation that states the date (I-04) and keeps its own verification level; an RS claim is
/// stored but never displayed (<see cref="DateClaim.IsDisplayable"/>).
/// </remarks>
public sealed class WitnessDateClaim
{
    // EF Core materializes through this constructor; Create sets every property.
    private WitnessDateClaim()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among witness date claims. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The dated manuscript.</summary>
    public Guid WitnessId { get; private set; }

    /// <summary>The claim; its event type is always <see cref="DatingEventType.WitnessProduction"/>.</summary>
    public DateClaim Claim { get; private set; } = null!;

    /// <summary>The decision that authorized this record, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the claim (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static WitnessDateClaim Create(string key, Witness witness, DateClaim claim, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(witness);
        ArgumentNullException.ThrowIfNull(claim);

        var validKey = Guard.Key(key, "A witness date claim key");
        if (claim.EventType != DatingEventType.WitnessProduction)
        {
            throw new DomainInvariantException(
                $"Witness date claim '{validKey}' of '{witness.Key}' has the event type {claim.EventType}; a witness date claim " +
                "dates the production of the manuscript (WitnessProduction) only, never the composition of a work.");
        }

        if (claim.Citations.Count == 0)
        {
            throw new DomainInvariantException(
                $"Witness date claim '{validKey}' has no citation; a date claim needs at least one citation that states the date (I-04).");
        }

        var dateClaim = new WitnessDateClaim
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            WitnessId = witness.Id,
            Claim = claim,
            DecisionReference = Guard.NotBlank(decisionReference, $"The decision reference of witness date claim '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a witness date claim is recorded"),
        };

        if (claim.CheckedOn > DateOnly.FromDateTime(dateClaim.RecordedAt.UtcDateTime))
        {
            throw new DomainInvariantException(
                $"The check date of witness date claim '{validKey}' cannot be later than the recording date.");
        }

        return dateClaim;
    }
}
