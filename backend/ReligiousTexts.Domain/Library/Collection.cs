using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A collection: an organisational grouping of works and of other collections, such as the New Testament or the
/// Majjhima Nikāya (DOMAIN_MODEL §3, §5.3, §6.1). Its members are <see cref="CollectionMember"/> records. A collection
/// makes no claim of canonical status, religious authority or tradition: those are separate records (LIB-04).
/// </summary>
/// <remarks>
/// The first collections block (M07-B) records the identity, the localized names, the extent of the listed contents
/// and the decision that authorized the record, from a curated file. Kind labels, descriptions, datings and
/// bibliography are not modelled yet. The hierarchy is held only by the membership rows (a child collection is a member
/// of its parent); there is no separate parent column that could disagree with them.
/// </remarks>
public sealed class Collection
{
    private readonly List<LocalizedText> _names = [];

    // EF Core materializes through this constructor; Create sets every property.
    private Collection()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among collections, such as <c>new-testament</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The localized names: at least one, and at most one per language.</summary>
    public IReadOnlyList<LocalizedText> Names => _names.AsReadOnly();

    /// <summary>How much of the collection's contents the members list (see <see cref="CollectionContents"/>).</summary>
    public CollectionContents Contents { get; private set; }

    /// <summary>The decision that authorized this record, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the collection (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    public static Collection Create(
        string key, IEnumerable<LocalizedText> names, CollectionContents contents, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(names);

        var collection = new Collection
        {
            Id = Guid.CreateVersion7(),
            Key = Guard.Key(key, "A collection key"),
            Contents = Guard.Defined(contents, "The extent of a collection's listed contents"),
            DecisionReference = Guard.NotBlank(decisionReference, "A collection's decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a collection is recorded"),
        };
        foreach (var name in names)
        {
            ArgumentNullException.ThrowIfNull(name, nameof(names));
            if (collection._names.Any(n => n.Language == name.Language))
            {
                throw new DomainInvariantException(
                    $"Collection '{collection.Key}' has more than one name in language '{name.Language}'; at most one is allowed.");
            }

            collection._names.Add(name);
        }

        return collection._names.Count > 0
            ? collection
            : throw new DomainInvariantException($"Collection '{collection.Key}' needs at least one name.");
    }
}

/// <summary>How much of a collection's contents its recorded members list.</summary>
public enum CollectionContents
{
    /// <summary>
    /// The members are only the part of the collection that this library holds or lists. The record makes no claim
    /// about the collection's full contents, their number or their order outside this list.
    /// </summary>
    PartialSelection = 1,

    /// <summary>The members are the collection's full contents, as the decision reference states.</summary>
    Complete = 2,
}
