using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Commands;

/// <summary>
/// Records the curated collections, their names and their ordered members (M07-B). The whole file is checked against
/// the whole resulting hierarchy (the recorded one plus the file's) before anything is written, under the catalogue lock,
/// and everything is written in one transaction:
/// <list type="bullet">
/// <item>every member names exactly one existing work or one collection (in the file or already recorded); a missing
/// work is reported and never created;</item>
/// <item>within a collection, a work or a collection is a member at most once;</item>
/// <item>a collection is the member of at most one parent, never of itself, and never of its own descendants;</item>
/// <item>recorded collections and members are never overwritten, moved or deleted: a difference is a conflict, and then
/// nothing at all is written. Recorded members the file no longer lists are reported and kept.</item>
/// </list>
/// Repeating the command with the same file changes nothing.
/// </summary>
public sealed record RecordCuratedCollections : ICommand<CatalogueCurationResult>;

internal sealed class RecordCuratedCollectionsHandler(
    IAppDbContext db, ICuratedCollectionsSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedCollections, CatalogueCurationResult>
{
    public async Task<CatalogueCurationResult> Handle(RecordCuratedCollections request, CancellationToken cancellationToken)
    {
        var curated = source.Load().Collections;
        CatalogueCuration.RefuseDuplicates(curated.Select(c => c.Key), "a collection key");

        // The domain checks every value (keys, language tags, blank values, one name per language) and the file is checked
        // for its own consistency, before anything is read from the database.
        var now = clock.GetUtcNow();
        var candidates = curated.ToDictionary(
            c => c.Key,
            c => Collection.Create(
                c.Key,
                c.Names.Select(n => new LocalizedText(LanguageTag.Parse(n.Language), n.Value, CatalogueCuration.NameOrigin)),
                ParseContents(c.Contents, c.Key),
                c.DecisionReference,
                now),
            StringComparer.Ordinal);
        CheckFile(curated);

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var stored = await db.Collections.ToDictionaryAsync(c => c.Key, StringComparer.Ordinal, cancellationToken);
        var storedMembers = await db.CollectionMembers.AsNoTracking().ToListAsync(cancellationToken);
        var keyById = stored.Values.ToDictionary(c => c.Id, c => c.Key);

        var workKeys = curated.SelectMany(c => c.Members).Select(m => m.Work).OfType<string>().Distinct(StringComparer.Ordinal).ToList();
        var works = await db.Works.AsNoTracking().Where(w => workKeys.Contains(w.Key))
            .ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        var storedWorkIds = storedMembers.Select(m => m.WorkId).OfType<Guid>().Distinct().ToList();
        var workKeyById = await db.Works.AsNoTracking().Where(w => storedWorkIds.Contains(w.Id))
            .Select(w => new { w.Id, w.Key })
            .ToDictionaryAsync(w => w.Id, w => w.Key, cancellationToken);
        foreach (var work in works.Values)
        {
            workKeyById[work.Id] = work.Key;
        }

        var problems = new List<string>();
        var missingWorks = workKeys.Where(k => !works.ContainsKey(k)).ToList();
        if (missingWorks.Count > 0)
        {
            problems.Add($"work(s) {Quote(missingWorks)} do not exist (import them first; a collection never creates a work)");
        }

        var missingCollections = curated.SelectMany(c => c.Members).Select(m => m.Collection).OfType<string>()
            .Where(k => !candidates.ContainsKey(k) && !stored.ContainsKey(k))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (missingCollections.Count > 0)
        {
            problems.Add($"member collection(s) {Quote(missingCollections)} are neither in the file nor recorded");
        }

        if (problems.Count > 0)
        {
            throw new DomainRuleException($"The curated collections cannot be recorded: {string.Join("; ", problems)}. Nothing was changed.");
        }

        // The collections as they will be after this run: a recorded one keeps its identity, a new one is the candidate.
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        var resolved = new Dictionary<string, Collection>(StringComparer.Ordinal);
        foreach (var (key, candidate) in candidates)
        {
            if (!stored.TryGetValue(key, out var existing))
            {
                resolved[key] = candidate;
                keyById[candidate.Id] = key;
                db.Collections.Add(candidate);
                recorded.Add(key);
            }
            else
            {
                resolved[key] = existing;
                if (Differences(existing, candidate) is { Count: > 0 } differences)
                {
                    conflicts.Add($"'{key}' ({string.Join("; ", differences)})");
                }
                else
                {
                    unchanged.Add(key);
                }
            }
        }

        Collection CollectionByKey(string key) => resolved.TryGetValue(key, out var c) ? c : stored[key];

        // The tree after this run: child → (parent, position), from the recorded members and the file's new members.
        var parentOf = storedMembers.Where(m => m.ChildCollectionId is not null)
            .ToDictionary(m => m.ChildCollectionId!.Value, m => (Parent: m.CollectionId, m.Position));
        var newMembers = new List<CollectionMember>();
        foreach (var collection in curated)
        {
            var parent = resolved[collection.Key];
            var storedByPosition = storedMembers.Where(m => m.CollectionId == parent.Id).ToDictionary(m => m.Position);
            for (var index = 0; index < collection.Members.Count; index++)
            {
                var member = collection.Members[index];
                var position = index + 1;
                var name = $"{collection.Key} #{position}: {Target(member)}";
                Guid? workId = member.Work is { } w ? works[w].Id : null;
                Guid? childId = member.Collection is { } c ? CollectionByKey(c).Id : null;

                if (storedByPosition.TryGetValue(position, out var existing))
                {
                    var differences = new List<string>();
                    if (existing.WorkId != workId || existing.ChildCollectionId != childId)
                    {
                        differences.Add($"position {position} is recorded as {Describe(existing, keyById, workKeyById)}");
                    }

                    if (!string.Equals(existing.Label, member.Label, StringComparison.Ordinal))
                    {
                        differences.Add("its label differs");
                    }

                    if (existing.Origin != CatalogueCuration.Origin
                        || !string.Equals(existing.DecisionReference, member.DecisionReference, StringComparison.Ordinal))
                    {
                        differences.Add("its origin or decision reference differs");
                    }

                    if (differences.Count > 0)
                    {
                        conflicts.Add($"'{name}' ({string.Join("; ", differences)})");
                    }
                    else
                    {
                        unchanged.Add(name);
                    }

                    continue;
                }

                if (storedByPosition.Values.FirstOrDefault(m => m.WorkId == workId && m.ChildCollectionId == childId) is { } elsewhere)
                {
                    conflicts.Add($"'{name}' (already a member of '{collection.Key}' at position {elsewhere.Position})");
                    continue;
                }

                if (childId is { } child)
                {
                    if (parentOf.TryGetValue(child, out var current) && current.Parent != parent.Id)
                    {
                        conflicts.Add($"'{name}' ('{member.Collection}' is already a member of '{keyById[current.Parent]}'; " +
                            "a collection has at most one parent)");
                        continue;
                    }

                    parentOf[child] = (parent.Id, position);
                }

                newMembers.Add(member.Work is not null
                    ? CollectionMember.ForWork(parent, works[member.Work], position, member.Label, CatalogueCuration.Origin,
                        member.DecisionReference, now)
                    : CollectionMember.ForCollection(parent, CollectionByKey(member.Collection!), position, member.Label,
                        CatalogueCuration.Origin, member.DecisionReference, now));
                recorded.Add(name);
            }
        }

        conflicts.AddRange(Cycles(parentOf, keyById));
        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated collections conflict with the recorded ones or with the collection tree: {string.Join(", ", conflicts)}. " +
                "Recorded collections and members are never overwritten, moved or deleted, so nothing was changed.");
        }

        db.CollectionMembers.AddRange(newMembers);
        await db.SaveChangesAsync(cancellationToken);

        var curatedNames = curated.SelectMany(c => c.Members.Select((m, i) => $"{c.Key} #{i + 1}: {Target(m)}")).ToHashSet(StringComparer.Ordinal);
        var curatedKeys = curated.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var notInFile = stored.Keys.Where(k => !curatedKeys.Contains(k))
            .Concat(storedMembers
                .Select(m => (Collection: keyById[m.CollectionId], Member: m))
                .Where(x => curatedKeys.Contains(x.Collection))
                .Select(x => $"{x.Collection} #{x.Member.Position}: {Describe(x.Member, keyById, workKeyById)}")
                .Where(n => !curatedNames.Contains(n)));
        return CatalogueCuration.Result(recorded, unchanged, notInFile);
    }

    private static CollectionContents ParseContents(string value, string key) =>
        Enum.TryParse<CollectionContents>(value, ignoreCase: false, out var contents) && Enum.IsDefined(contents) && !int.TryParse(value, out _)
            ? contents
            : throw new DomainInvariantException(
                $"Collection '{key}' has an unsupported contents value; use {string.Join(" or ", Enum.GetNames<CollectionContents>())}. " +
                "Nothing was changed.");

    /// <summary>The file's own consistency: member shape, duplicates within a collection, self-membership, one parent.</summary>
    private static void CheckFile(IReadOnlyList<CuratedCollection> curated)
    {
        var problems = new List<string>();
        var parents = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var collection in curated)
        {
            var targets = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < collection.Members.Count; index++)
            {
                var member = collection.Members[index];
                var at = $"'{collection.Key}' member {index + 1}";
                if (member is null)
                {
                    problems.Add($"{at} is null");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(member.Work) == string.IsNullOrWhiteSpace(member.Collection))
                {
                    problems.Add($"{at} must name exactly one work or one collection");
                    continue;
                }

                if (member.Label is not null && string.IsNullOrWhiteSpace(member.Label))
                {
                    problems.Add($"{at} has a blank label (leave it out when there is none)");
                }

                if (string.IsNullOrWhiteSpace(member.DecisionReference))
                {
                    problems.Add($"{at} needs a decision reference");
                }

                if (!targets.Add(Target(member)))
                {
                    problems.Add($"{at} repeats {Target(member)}; a member is listed at most once per collection");
                }

                if (member.Collection is { } child)
                {
                    if (string.Equals(child, collection.Key, StringComparison.Ordinal))
                    {
                        problems.Add($"{at} is the collection itself; a collection is never its own member");
                    }
                    else if (parents.TryGetValue(child, out var other) && !string.Equals(other, collection.Key, StringComparison.Ordinal))
                    {
                        problems.Add($"'{child}' is listed under both '{other}' and '{collection.Key}'; a collection has at most one parent");
                    }
                    else
                    {
                        parents[child] = collection.Key;
                    }
                }
            }
        }

        if (problems.Count > 0)
        {
            throw new DomainInvariantException($"The curated collections record is inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    /// <summary>Every cycle in the tree after this run, as a path of keys. Each cycle is reported once.</summary>
    private static IEnumerable<string> Cycles(Dictionary<Guid, (Guid Parent, int Position)> parentOf, Dictionary<Guid, string> keyById)
    {
        var reported = new HashSet<Guid>();
        foreach (var start in parentOf.Keys.OrderBy(id => keyById[id], StringComparer.Ordinal))
        {
            var path = new List<Guid> { start };
            var current = start;
            while (parentOf.TryGetValue(current, out var up))
            {
                current = up.Parent;
                if (current == start)
                {
                    if (path.All(reported.Add))
                    {
                        // Read as "is a member of": each collection is a member of the next one.
                        yield return $"a cycle of collections ({string.Join(" in ", path.Append(start).Select(id => $"'{keyById[id]}'"))}); " +
                            "a collection cannot contain itself through its members";
                    }

                    break;
                }

                if (path.Contains(current) || path.Count > parentOf.Count)
                {
                    break; // a cycle that does not pass through start is reported from one of its own members
                }

                path.Add(current);
            }
        }
    }

    private static List<string> Differences(Collection stored, Collection candidate)
    {
        var differences = new List<string>();
        static string Describe(LocalizedText n) => $"{n.Language.Value}\u0001{n.Value}\u0001{n.Origin}";
        if (!stored.Names.Select(Describe).Order(StringComparer.Ordinal)
                .SequenceEqual(candidate.Names.Select(Describe).Order(StringComparer.Ordinal), StringComparer.Ordinal))
        {
            differences.Add("its names differ");
        }

        if (stored.Contents != candidate.Contents)
        {
            differences.Add("its contents value differs");
        }

        if (!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal))
        {
            differences.Add("its decision reference differs");
        }

        return differences;
    }

    private static string Target(CuratedCollectionMember member) =>
        member.Work is { } work ? $"work {work}" : $"collection {member.Collection}";

    private static string Describe(CollectionMember member, Dictionary<Guid, string> collectionKeys, Dictionary<Guid, string> workKeys) =>
        member.WorkId is { } workId
            ? $"work {workKeys.GetValueOrDefault(workId, workId.ToString())}"
            : $"collection {collectionKeys.GetValueOrDefault(member.ChildCollectionId!.Value, member.ChildCollectionId!.Value.ToString())}";

    private static string Quote(IEnumerable<string> keys) => string.Join(", ", keys.Select(k => $"'{k}'"));
}
