using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// The association of a work with a tradition (DOMAIN_GLOSSARY "Tradition Association", LIB-05), as a catalogue record.
/// A work may be associated with several traditions. The work's identity does not depend on it.
/// </summary>
/// <remarks>
/// The glossary gives the association a role, such as <i>scripture within canon X</i>. No role vocabulary is approved,
/// so none is stored: the association says only that the catalogue lists the work under the tradition. It never states
/// canonical status (LIB-04), authenticity or a historical claim.
/// </remarks>
public sealed class WorkTraditionAssociation
{
    // EF Core materializes through this constructor; Create sets every property.
    private WorkTraditionAssociation()
    {
    }

    public Guid WorkId { get; private set; }

    public Guid TraditionId { get; private set; }

    /// <summary>Who made the association. Only <see cref="AssociationOrigin.Editorial"/> exists.</summary>
    public AssociationOrigin Origin { get; private set; }

    /// <summary>The decision that authorized the association, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the association (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>
    /// Associates an existing work with an existing tradition. Both are passed as loaded records, so an association is
    /// never made to a work or tradition that does not exist.
    /// </summary>
    public static WorkTraditionAssociation Create(
        Work work, Tradition tradition, AssociationOrigin origin, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(tradition);

        return new WorkTraditionAssociation
        {
            WorkId = work.Id,
            TraditionId = tradition.Id,
            Origin = Guard.Defined(origin, "The association origin"),
            DecisionReference = Guard.NotBlank(decisionReference, "An association's decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time an association is recorded"),
        };
    }
}

/// <summary>Who made a catalogue association.</summary>
public enum AssociationOrigin
{
    /// <summary>
    /// Made by the project, from a curated file authorized by a recorded decision. An association given by a source,
    /// with a citation, is not modelled yet.
    /// </summary>
    Editorial = 1,
}
