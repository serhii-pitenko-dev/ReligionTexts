using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// One ordered member of a collection: an existing work, or another collection nested in it (DOMAIN_MODEL §5.3).
/// Exactly one of <see cref="WorkId"/> and <see cref="ChildCollectionId"/> is set.
/// </summary>
/// <remarks>
/// <para>
/// A work may be a member of several collections: each membership refers to the same work, so no work, text version or
/// segment is ever duplicated. Within one collection a work is a member at most once.
/// </para>
/// <para>
/// The hierarchy of collections is a tree: a collection is the child member of at most one parent, never of itself, and
/// never of its own descendants. These rules span several records, so the curation command checks the whole resulting
/// tree before it writes, and the database enforces them too (a unique child, a check against self-membership and a
/// trigger against cycles).
/// </para>
/// <para>
/// Membership is an organisational listing made by the project. It states no canonical status, authority, order of
/// composition or tradition (LIB-04, LIB-05).
/// </para>
/// </remarks>
public sealed class CollectionMember
{
    // EF Core materializes through this constructor; the factory methods set every property.
    private CollectionMember()
    {
    }

    public Guid Id { get; private set; }

    public Guid CollectionId { get; private set; }

    /// <summary>The member's position in its collection, from 1; unique within the collection.</summary>
    public int Position { get; private set; }

    /// <summary>The member work, or null when the member is a collection.</summary>
    public Guid? WorkId { get; private set; }

    /// <summary>The member collection, or null when the member is a work.</summary>
    public Guid? ChildCollectionId { get; private set; }

    /// <summary>
    /// The member's label within this collection as the curated file gives it, such as <c>MN 10</c>, or null when it has
    /// none. It is a citation label, not a translation, so it is not localized.
    /// </summary>
    public string? Label { get; private set; }

    /// <summary>Who made the membership. Only <see cref="AssociationOrigin.Editorial"/> exists.</summary>
    public AssociationOrigin Origin { get; private set; }

    /// <summary>The decision that authorized the membership, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the membership (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>Makes an existing work a member of <paramref name="collection"/>. The work is passed as a loaded record.</summary>
    public static CollectionMember ForWork(
        Collection collection, Work work, int position, string? label, AssociationOrigin origin, string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(work);
        var member = New(collection, position, label, origin, decisionReference, recordedAt);
        member.WorkId = work.Id;
        return member;
    }

    /// <summary>Nests <paramref name="child"/> in <paramref name="collection"/>. A collection is never its own member.</summary>
    public static CollectionMember ForCollection(
        Collection collection, Collection child, int position, string? label, AssociationOrigin origin, string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(child);
        var member = New(collection, position, label, origin, decisionReference, recordedAt);
        if (child.Id == collection.Id)
        {
            throw new DomainInvariantException($"Collection '{collection.Key}' cannot be a member of itself.");
        }

        member.ChildCollectionId = child.Id;
        return member;
    }

    private static CollectionMember New(
        Collection collection, int position, string? label, AssociationOrigin origin, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(collection);

        return new CollectionMember
        {
            Id = Guid.CreateVersion7(),
            CollectionId = collection.Id,
            Position = Guard.Positive(position, "A collection member's position"),
            Label = Guard.NullOrNotBlank(label, "A collection member's label"),
            Origin = Guard.Defined(origin, "The membership origin"),
            DecisionReference = Guard.NotBlank(decisionReference, "A membership's decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a membership is recorded"),
        };
    }
}
