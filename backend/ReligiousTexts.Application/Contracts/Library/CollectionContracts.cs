// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>A collection as listed by the catalogue (M07-B).</summary>
/// <param name="Name">The name in the requested UI language, otherwise English, otherwise the first by language tag, with its actual language and origin.</param>
/// <param name="ParentKey">The collection this one is a member of, or null at the top of the tree. A collection has at most one parent.</param>
/// <param name="Position">Its position among the parent's members, or null at the top of the tree.</param>
/// <param name="Contents"><c>PartialSelection</c>: the members are only what this library lists, not the full contents. <c>Complete</c>: the full contents.</param>
/// <param name="ReadableWorkCount">The distinct works with a readable text version in this collection and all collections nested in it.</param>
public sealed record CollectionSummaryDto(
    string Key, LocalizedValueDto Name, string? ParentKey, int? Position, string Contents, int ReadableWorkCount);

/// <summary>One collection with its direct members and the works of the collections nested in it.</summary>
/// <param name="DecisionReference">The decision that authorized the collection record.</param>
/// <param name="Ancestors">The collections this one is nested in, from the top of the tree down to its parent; empty at the top.</param>
/// <param name="Members">
/// The direct members in their recorded order. A work member is included only when it has a readable text version, with
/// only its readable versions; a nested collection is always included.
/// </param>
/// <param name="NestedWorks">
/// The readable works that are members of collections nested in this one but not direct members of it, each listed once
/// however many nested collections contain it, in tree order.
/// </param>
public sealed record CollectionDetailsDto(
    string Key,
    LocalizedValueDto Name,
    string Contents,
    string DecisionReference,
    IReadOnlyList<CollectionRefDto> Ancestors,
    IReadOnlyList<CollectionMemberDto> Members,
    IReadOnlyList<NestedWorkDto> NestedWorks);

/// <summary>A reference to a collection: its key and name.</summary>
public sealed record CollectionRefDto(string Key, LocalizedValueDto Name);

/// <summary>A direct member. <paramref name="Kind"/> is <c>Work</c> or <c>Collection</c>; exactly one of the matching properties is set.</summary>
/// <param name="Position">The recorded position, from 1. Positions of members that are not readable are left out, so gaps can occur.</param>
/// <param name="Label">The member's label within the collection, such as <c>MN 10</c>, or null.</param>
/// <param name="Membership">Who made the membership (<c>Editorial</c>: the project) and the decision that authorized it.</param>
public sealed record CollectionMemberDto(
    int Position,
    string Kind,
    string? Label,
    CatalogueAssociationDto Membership,
    CollectionWorkDto? Work,
    ChildCollectionDto? Collection);

/// <summary>A work in a collection, with its readable text versions (by language tag, then key).</summary>
public sealed record CollectionWorkDto(string WorkKey, LocalizedValueDto Title, IReadOnlyList<TextVersionSummaryDto> Versions);

/// <summary>A collection nested in another one.</summary>
/// <param name="ReadableWorkCount">The distinct readable works in it and in the collections nested in it.</param>
public sealed record ChildCollectionDto(string Key, LocalizedValueDto Name, string Contents, int ReadableWorkCount);

/// <summary>A readable work reached only through nested collections.</summary>
/// <param name="Via">The nested collections it is a direct member of, in tree order.</param>
public sealed record NestedWorkDto(
    string WorkKey, LocalizedValueDto Title, IReadOnlyList<TextVersionSummaryDto> Versions, IReadOnlyList<CollectionRefDto> Via);

/// <summary>A collection a work is a direct member of (M07-B). No collection is the work's canonical parent.</summary>
public sealed record WorkCollectionDto(string Key, LocalizedValueDto Name, int Position, string? Label, CatalogueAssociationDto Membership);
