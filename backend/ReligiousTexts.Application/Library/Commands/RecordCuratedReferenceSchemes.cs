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
/// Records the curated reference schemes with their levels, and the canonical scheme of each listed work (M07-C), from
/// <c>Curation/Library/reference-schemes.json</c>. Every work must exist; no work row is changed. Recorded schemes and
/// assignments are never overwritten or deleted: a difference is a conflict and then nothing is written. The whole file
/// is checked before anything is written, under the catalogue lock, in one transaction. Repeating it changes nothing.
/// </summary>
public sealed record RecordCuratedReferenceSchemes : ICommand<CatalogueCurationResult>;

internal sealed class RecordCuratedReferenceSchemesHandler(
    IAppDbContext db, ICuratedReferenceSchemesSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedReferenceSchemes, CatalogueCurationResult>
{
    public async Task<CatalogueCurationResult> Handle(RecordCuratedReferenceSchemes request, CancellationToken cancellationToken)
    {
        var file = source.Load();
        CatalogueCuration.RefuseDuplicates(file.Schemes.Select(s => s.Key), "a reference scheme key");
        CatalogueCuration.RefuseDuplicates(file.WorkSchemes.Select(w => w.Work), "a work in workSchemes");

        // The domain checks every value before anything is read from the database.
        var now = clock.GetUtcNow();
        var candidates = file.Schemes.ToDictionary(
            s => s.Key,
            s => ReferenceScheme.Create(
                s.Key,
                ParseSyntax(s.Syntax, s.Key),
                s.Levels.Select(l => (l.Key, l.Names.Select(n => new LocalizedText(LanguageTag.Parse(n.Language), n.Value, CatalogueCuration.NameOrigin)))),
                s.DecisionReference,
                now),
            StringComparer.Ordinal);

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var stored = await db.ReferenceSchemes.Include(s => s.Levels).ToDictionaryAsync(s => s.Key, StringComparer.Ordinal, cancellationToken);
        var workKeys = file.WorkSchemes.Select(w => w.Work).ToList();
        var works = await db.Works.AsNoTracking().Where(w => workKeys.Contains(w.Key)).ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        var storedAssignments = await db.WorkCanonicalSchemes.AsNoTracking().ToListAsync(cancellationToken);
        var schemeKeyById = stored.Values.ToDictionary(s => s.Id, s => s.Key);
        var assignedWorkIds = storedAssignments.Select(a => a.WorkId).ToList();
        var workKeyById = await db.Works.AsNoTracking().Where(w => assignedWorkIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Key, cancellationToken);

        var problems = new List<string>();
        if (workKeys.Where(k => !works.ContainsKey(k)).ToList() is { Count: > 0 } missingWorks)
        {
            problems.Add($"work(s) {string.Join(", ", missingWorks.Select(k => $"'{k}'"))} do not exist (import them first; a scheme never creates a work)");
        }

        if (file.WorkSchemes.Select(w => w.Scheme).Where(k => !candidates.ContainsKey(k) && !stored.ContainsKey(k)).Distinct(StringComparer.Ordinal).ToList()
            is { Count: > 0 } missingSchemes)
        {
            problems.Add($"scheme(s) {string.Join(", ", missingSchemes.Select(k => $"'{k}'"))} are neither in the file nor recorded");
        }

        if (problems.Count > 0)
        {
            throw new DomainRuleException($"The curated reference schemes cannot be recorded: {string.Join("; ", problems)}. Nothing was changed.");
        }

        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        var resolved = new Dictionary<string, ReferenceScheme>(stored, StringComparer.Ordinal);
        foreach (var (key, candidate) in candidates)
        {
            if (!stored.TryGetValue(key, out var existing))
            {
                db.ReferenceSchemes.Add(candidate);
                resolved[key] = candidate;
                recorded.Add(key);
            }
            else if (Differences(existing, candidate) is { Count: > 0 } differences)
            {
                conflicts.Add($"'{key}' ({string.Join("; ", differences)})");
            }
            else
            {
                unchanged.Add(key);
            }
        }

        foreach (var assignment in file.WorkSchemes)
        {
            var name = $"{assignment.Work} → {assignment.Scheme}";
            var work = works[assignment.Work];
            var candidate = WorkCanonicalScheme.Create(
                work, resolved[assignment.Scheme], assignment.LocusPrefix, CatalogueCuration.Origin, assignment.DecisionReference, now);
            if (storedAssignments.FirstOrDefault(a => a.WorkId == work.Id) is not { } existing)
            {
                db.WorkCanonicalSchemes.Add(candidate);
                recorded.Add(name);
            }
            else if (existing.SchemeId != candidate.SchemeId)
            {
                conflicts.Add($"'{name}' (the work's canonical scheme is recorded as '{schemeKeyById.GetValueOrDefault(existing.SchemeId, "?")}'; a work has one)");
            }
            else if (!string.Equals(existing.LocusPrefix, candidate.LocusPrefix, StringComparison.Ordinal) || existing.Origin != candidate.Origin
                || !string.Equals(existing.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal))
            {
                conflicts.Add($"'{name}' (its locus prefix, origin or decision reference differs)");
            }
            else
            {
                unchanged.Add(name);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated reference schemes conflict with the recorded ones: {string.Join(", ", conflicts)}. " +
                "Recorded schemes and assignments are never overwritten or deleted, so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var notInFile = stored.Keys.Where(k => !candidates.ContainsKey(k))
            .Concat(storedAssignments
                .Where(a => !workKeys.Contains(workKeyById.GetValueOrDefault(a.WorkId, ""), StringComparer.Ordinal))
                .Select(a => $"{workKeyById.GetValueOrDefault(a.WorkId, a.WorkId.ToString())} → {schemeKeyById.GetValueOrDefault(a.SchemeId, "?")}"));
        return CatalogueCuration.Result(recorded, unchanged, notInFile);
    }

    private static LocusSyntax ParseSyntax(string value, string key) =>
        Enum.TryParse<LocusSyntax>(value, ignoreCase: false, out var syntax) && Enum.IsDefined(syntax) && !int.TryParse(value, out _)
            ? syntax
            : throw new DomainInvariantException(
                $"Reference scheme '{key}' has an unsupported syntax; use {string.Join(" or ", Enum.GetNames<LocusSyntax>())}. Nothing was changed.");

    private static List<string> Differences(ReferenceScheme stored, ReferenceScheme candidate)
    {
        var differences = new List<string>();
        if (stored.Syntax != candidate.Syntax)
        {
            differences.Add("its syntax differs");
        }

        static string Level(ReferenceSchemeLevel l) =>
            $"{l.Depth}\u0001{l.Key}\u0001{string.Join("\u0002", l.Names.Select(n => $"{n.Language.Value}\u0003{n.Value}\u0003{n.Origin}").Order(StringComparer.Ordinal))}";
        if (!stored.Levels.Select(Level).SequenceEqual(candidate.Levels.Select(Level), StringComparer.Ordinal))
        {
            differences.Add("its levels or level names differ");
        }

        if (!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal))
        {
            differences.Add("its decision reference differs");
        }

        return differences;
    }
}
