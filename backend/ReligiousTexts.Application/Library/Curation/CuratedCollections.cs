namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled collections record (M07-B, <c>Curation/Library/collections.json</c>): collections, their names
/// and their ordered members. It is a file of its own, separate from the traditions record of M07-A and from the curated
/// source records and import profiles, so recording collections never changes an import's compared configuration.
/// Catalogue records are data files, never migrations (PERSISTENCE_DESIGN §6.2).
/// </summary>
public sealed record CuratedCollections(IReadOnlyList<CuratedCollection> Collections);

/// <param name="Contents"><c>PartialSelection</c> or <c>Complete</c> (see <c>CollectionContents</c>).</param>
/// <param name="Members">The members in their order; a member's position is its place in this list, from 1.</param>
public sealed record CuratedCollection(
    string Key,
    IReadOnlyList<CuratedName> Names,
    string Contents,
    string DecisionReference,
    IReadOnlyList<CuratedCollectionMember> Members);

/// <summary>A member: exactly one of <paramref name="Work"/> (a work key) and <paramref name="Collection"/> (a collection key).</summary>
/// <param name="Label">The member's label within the collection, such as <c>MN 10</c>, or null.</param>
public sealed record CuratedCollectionMember(
    string DecisionReference, string? Work = null, string? Collection = null, string? Label = null);

/// <summary>
/// Reads the curated collections record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/>.
/// </summary>
public interface ICuratedCollectionsSource
{
    CuratedCollections Load();
}
