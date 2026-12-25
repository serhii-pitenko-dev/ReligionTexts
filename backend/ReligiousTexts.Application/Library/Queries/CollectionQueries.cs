using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>
/// Every recorded collection, ordered by key, with its parent and the number of distinct readable works in it and in the
/// collections nested in it. Collections are listed whether or not any of their works is readable: they are catalogue
/// metadata, not text.
/// </summary>
public sealed record GetCollections(string? Lang) : IQuery<IReadOnlyList<CollectionSummaryDto>>;

/// <summary>
/// One collection with its direct members in order and the readable works of the collections nested in it. A work is
/// included only when at least one of its text versions is readable, and only its readable versions are returned (the
/// rights-aware selection of the reader); an unreadable work is left out, never described.
/// </summary>
public sealed record GetCollection(string Key, string? Lang) : IQuery<CollectionDetailsDto>;

/// <summary>The collection tree as recorded: members by collection in position order, and each collection's parent.</summary>
internal sealed class CollectionTree
{
    private readonly Dictionary<Guid, List<CollectionMember>> _members;
    private readonly Dictionary<Guid, CollectionMember> _parentMembership;

    private CollectionTree(List<CollectionMember> members)
    {
        _members = members.GroupBy(m => m.CollectionId).ToDictionary(g => g.Key, g => g.OrderBy(m => m.Position).ToList());
        _parentMembership = members.Where(m => m.ChildCollectionId is not null).ToDictionary(m => m.ChildCollectionId!.Value);
    }

    public static async Task<CollectionTree> LoadAsync(IAppDbContext db, CancellationToken cancellationToken) =>
        new(await db.CollectionMembers.AsNoTracking().ToListAsync(cancellationToken));

    public IReadOnlyList<CollectionMember> MembersOf(Guid collectionId) =>
        _members.TryGetValue(collectionId, out var members) ? members : [];

    public CollectionMember? ParentMembership(Guid collectionId) => _parentMembership.GetValueOrDefault(collectionId);

    /// <summary>The ancestors from the top of the tree down to the parent. The database forbids cycles; the walk stops on one anyway.</summary>
    public IReadOnlyList<Guid> Ancestors(Guid collectionId)
    {
        var path = new List<Guid>();
        var seen = new HashSet<Guid> { collectionId };
        while (ParentMembership(collectionId) is { } membership && seen.Add(membership.CollectionId))
        {
            collectionId = membership.CollectionId;
            path.Add(collectionId);
        }

        path.Reverse();
        return path;
    }

    /// <summary>The collections nested in <paramref name="collectionId"/>, depth first in position order, without itself.</summary>
    public IReadOnlyList<Guid> Descendants(Guid collectionId)
    {
        var result = new List<Guid>();
        var seen = new HashSet<Guid> { collectionId };
        void Walk(Guid id)
        {
            foreach (var child in MembersOf(id).Select(m => m.ChildCollectionId).OfType<Guid>())
            {
                if (seen.Add(child))
                {
                    result.Add(child);
                    Walk(child);
                }
            }
        }

        Walk(collectionId);
        return result;
    }

    /// <summary>The distinct readable works in the collection and in every collection nested in it.</summary>
    public int ReadableWorkCount(Guid collectionId, IReadOnlySet<Guid> readableWorkIds) =>
        Descendants(collectionId).Prepend(collectionId)
            .SelectMany(MembersOf)
            .Select(m => m.WorkId)
            .OfType<Guid>()
            .Where(readableWorkIds.Contains)
            .Distinct()
            .Count();
}

internal static class CollectionReads
{
    public static async Task<HashSet<Guid>> ReadableWorkIdsAsync(IAppDbContext db, CancellationToken cancellationToken) =>
        (await ReadableTextVersions.Query(db).Select(r => r.TextVersion.WorkId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

    public static CatalogueAssociationDto Membership(CollectionMember member) => new(member.Origin.ToString(), member.DecisionReference);
}

internal sealed class GetCollectionsHandler(IAppDbContext db) : IRequestHandler<GetCollections, IReadOnlyList<CollectionSummaryDto>>
{
    public async Task<IReadOnlyList<CollectionSummaryDto>> Handle(GetCollections request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var collections = await db.Collections.AsNoTracking().ToListAsync(cancellationToken);
        var keys = collections.ToDictionary(c => c.Id, c => c.Key);
        var tree = await CollectionTree.LoadAsync(db, cancellationToken);
        var readable = await CollectionReads.ReadableWorkIdsAsync(db, cancellationToken);

        return collections
            .OrderBy(c => c.Key, StringComparer.Ordinal)
            .Select(c =>
            {
                var parent = tree.ParentMembership(c.Id);
                return new CollectionSummaryDto(
                    c.Key,
                    LocalizedValues.Choose(c.Names, lang),
                    parent is null ? null : keys[parent.CollectionId],
                    parent?.Position,
                    c.Contents.ToString(),
                    tree.ReadableWorkCount(c.Id, readable));
            })
            .ToList();
    }
}

internal sealed class GetCollectionHandler(IAppDbContext db) : IRequestHandler<GetCollection, CollectionDetailsDto>
{
    public async Task<CollectionDetailsDto> Handle(GetCollection request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "collection");
        var collection = await db.Collections.AsNoTracking().SingleOrDefaultAsync(c => c.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Collection '{key}' does not exist.");

        var collections = await db.Collections.AsNoTracking().ToDictionaryAsync(c => c.Id, cancellationToken);
        var tree = await CollectionTree.LoadAsync(db, cancellationToken);
        var readable = await CollectionReads.ReadableWorkIdsAsync(db, cancellationToken);
        CollectionRefDto Ref(Guid id) => new(collections[id].Key, LocalizedValues.Choose(collections[id].Names, lang));

        // The works to describe: the readable direct members, then the readable members of nested collections that are not
        // direct members, each once, in tree order, with the nested collections that contain it.
        var direct = tree.MembersOf(collection.Id);
        var directWorkIds = direct.Select(m => m.WorkId).OfType<Guid>().ToHashSet();
        var nested = new List<(Guid WorkId, List<Guid> Via)>();
        foreach (var descendant in tree.Descendants(collection.Id))
        {
            foreach (var workId in tree.MembersOf(descendant).Select(m => m.WorkId).OfType<Guid>().Where(readable.Contains))
            {
                if (directWorkIds.Contains(workId))
                {
                    continue;
                }

                var entry = nested.FindIndex(n => n.WorkId == workId);
                if (entry < 0)
                {
                    nested.Add((workId, [descendant]));
                }
                else if (!nested[entry].Via.Contains(descendant))
                {
                    nested[entry].Via.Add(descendant);
                }
            }
        }

        // One query for the readable versions of all these works, then the fixed set of summary queries.
        var workIds = directWorkIds.Where(readable.Contains).Concat(nested.Select(n => n.WorkId)).ToList();
        var rows = await ReadableTextVersions.Query(db).Where(r => workIds.Contains(r.TextVersion.WorkId)).ToListAsync(cancellationToken);
        var summaries = await ReadableTextVersions.SummariesAsync(db, rows, lang, cancellationToken);
        var versionsByWork = rows.Zip(summaries, (row, summary) => (row.TextVersion.WorkId, Summary: summary))
            .GroupBy(x => x.WorkId)
            .ToDictionary(g => g.Key, g => ReadableTextVersions.InWorkOrder(g.Select(x => x.Summary)));

        var members = new List<CollectionMemberDto>();
        foreach (var member in direct)
        {
            if (member.WorkId is { } workId)
            {
                if (versionsByWork.TryGetValue(workId, out var versions))
                {
                    members.Add(new CollectionMemberDto(
                        member.Position, "Work", member.Label, CollectionReads.Membership(member),
                        new CollectionWorkDto(versions[0].WorkKey, versions[0].WorkTitle, versions), null));
                }
            }
            else
            {
                var child = collections[member.ChildCollectionId!.Value];
                members.Add(new CollectionMemberDto(
                    member.Position, "Collection", member.Label, CollectionReads.Membership(member), null,
                    new ChildCollectionDto(child.Key, LocalizedValues.Choose(child.Names, lang), child.Contents.ToString(),
                        tree.ReadableWorkCount(child.Id, readable))));
            }
        }

        var nestedWorks = nested
            .Where(n => versionsByWork.ContainsKey(n.WorkId))
            .Select(n =>
            {
                var versions = versionsByWork[n.WorkId];
                return new NestedWorkDto(versions[0].WorkKey, versions[0].WorkTitle, versions, n.Via.Select(Ref).ToList());
            })
            .ToList();

        return new CollectionDetailsDto(
            collection.Key,
            LocalizedValues.Choose(collection.Names, lang),
            collection.Contents.ToString(),
            collection.DecisionReference,
            tree.Ancestors(collection.Id).Select(Ref).ToList(),
            members,
            nestedWorks);
    }
}
