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
/// Records the curated reference names of works (M10, SRCH-01) from <c>Curation/Library/reference-names.json</c>. Every
/// work must exist; nothing else is changed. A recorded name is never changed or deleted: the same work, language and
/// value with another kind, basis or decision is a conflict, and then nothing is written. The whole file is checked through
/// the domain first, then written under the catalogue lock in one save. Repeating it changes nothing.
/// </summary>
public sealed record RecordCuratedReferenceNames : ICommand<CatalogueCurationResult>;

internal sealed class RecordCuratedReferenceNamesHandler(
    IAppDbContext db, ICuratedReferenceNamesSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedReferenceNames, CatalogueCurationResult>
{
    public async Task<CatalogueCurationResult> Handle(RecordCuratedReferenceNames request, CancellationToken cancellationToken)
    {
        var file = source.Load();
        CatalogueCuration.RefuseDuplicates(file.Works.Select(w => w.Work), "a work in the reference names");
        CatalogueCuration.RefuseDuplicates(
            file.Works.SelectMany(w => w.Names.Select(n => $"{w.Work} {n.Language} {n.Value}")), "a reference name (work, language and value)");

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var workKeys = file.Works.Select(w => w.Work).ToList();
        var works = await db.Works.AsNoTracking().Where(w => workKeys.Contains(w.Key)).ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        if (workKeys.Where(k => !works.ContainsKey(k)).ToList() is { Count: > 0 } missing)
        {
            throw new DomainRuleException(
                $"The curated reference names cannot be recorded: work(s) {string.Join(", ", missing.Select(k => $"'{k}'"))} do not exist (a name never creates a work). Nothing was changed.");
        }

        var now = clock.GetUtcNow();
        var candidates = file.Works.SelectMany(w => w.Names.Select(n => (WorkKey: w.Work, Name: WorkReferenceName.Create(
                works[w.Work],
                LanguageTag.Parse(n.Language),
                n.Value,
                ParseKind(n.Kind, w.Work),
                n.Basis,
                w.DecisionReference,
                now))))
            .ToList();

        var stored = await db.WorkReferenceNames.AsNoTracking().ToListAsync(cancellationToken);
        var storedWorkIds = stored.Select(s => s.WorkId).Distinct().ToList();
        var storedKeys = await db.Works.AsNoTracking().Where(w => storedWorkIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Key, cancellationToken);
        var storedByKey = stored.ToDictionary(s => (s.WorkId, s.Language.Value, s.Value));

        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var (workKey, candidate) in candidates)
        {
            var label = $"{workKey} {candidate.Language.Value} \"{candidate.Value}\"";
            if (storedByKey.Remove((candidate.WorkId, candidate.Language.Value, candidate.Value), out var existing))
            {
                if (existing.Kind != candidate.Kind || existing.Basis != candidate.Basis || existing.DecisionReference != candidate.DecisionReference)
                {
                    conflicts.Add(label);
                }
                else
                {
                    unchanged.Add(label);
                }
            }
            else
            {
                db.WorkReferenceNames.Add(candidate);
                recorded.Add(label);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"Recorded reference names differ from the curated file (a recorded name is never changed): {string.Join("; ", conflicts)}. Nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);
        var notInFile = storedByKey.Values.Select(s => $"{storedKeys.GetValueOrDefault(s.WorkId, s.WorkId.ToString())} {s.Language.Value} \"{s.Value}\"");
        return CatalogueCuration.Result(recorded, unchanged, notInFile);
    }

    private static ReferenceNameKind ParseKind(string kind, string work) =>
        Enum.TryParse<ReferenceNameKind>(kind, ignoreCase: false, out var parsed) && Enum.IsDefined(parsed) && !int.TryParse(kind, out _)
            ? parsed
            : throw new CuratedCatalogueRecordsException(
                $"The curated reference names of work '{work}' have an unknown kind; use {string.Join(" or ", Enum.GetNames<ReferenceNameKind>())}. Nothing was changed.");
}
