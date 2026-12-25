using System.Text.Json.Serialization;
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
/// Records the curated traditions and their names (stage 1 of the catalogue curation, M07-A). It needs no work, so it runs
/// on an empty database. A tradition already recorded with the same names and decision reference is left unchanged; a
/// tradition recorded differently is a conflict, and then nothing at all is written.
/// </summary>
public sealed record RecordCuratedTraditions : ICommand<CatalogueCurationResult>;

/// <summary>
/// Records the curated work–tradition associations (stage 2). Every work and tradition the file names must already exist:
/// otherwise nothing is written and the missing keys are reported. No work is ever created here. An association already
/// recorded with the same origin and decision reference is left unchanged; one recorded differently is a conflict, and then
/// nothing at all is written.
/// </summary>
public sealed record RecordCuratedWorkAssociations : ICommand<CatalogueCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote at least one record, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Recorded">The records written by this run, by key (<c>christianity</c>, or <c>john → christianity</c>).</param>
/// <param name="Unchanged">The curated records that were already recorded identically.</param>
/// <param name="NotInCuratedFile">Records in the database that the curated file does not list. They are reported and left unchanged.</param>
/// <param name="NotImportedHere">
/// <c>catalogue locators</c> only (M08): curated mappings of witness transcriptions (<c>MesReference</c>) whose text version
/// is not in this database. A transcription is imported only by its own profile under an owner decision, never by the
/// batch, and its locators are recorded with its publication; so its absence here is reported, not refused. Null for
/// the other commands.
/// </param>
public sealed record CatalogueCurationResult(
    string Outcome,
    IReadOnlyList<string> Recorded,
    IReadOnlyList<string> Unchanged,
    IReadOnlyList<string> NotInCuratedFile,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? NotImportedHere = null);

internal static class CatalogueCuration
{
    public const string LockName = "catalogue";

    /// <summary>Everything in the curated file is written by the project.</summary>
    public const LocalizedTextOrigin NameOrigin = LocalizedTextOrigin.Editorial;

    public const AssociationOrigin Origin = AssociationOrigin.Editorial;

    public static async Task<IAsyncDisposable> LockAsync(IExclusiveLock exclusiveLock, CancellationToken cancellationToken) =>
        await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another catalogue curation is running. Nothing was changed.");

    public static CatalogueCurationResult Result(List<string> recorded, List<string> unchanged, IEnumerable<string> notInFile) => new(
        recorded.Count > 0 ? "Recorded" : "Unchanged",
        recorded,
        unchanged,
        notInFile.Order(StringComparer.Ordinal).ToList());

    /// <summary>The same key twice in the file is refused before anything is read from the database.</summary>
    public static void RefuseDuplicates(IEnumerable<string> keys, string what)
    {
        var duplicates = keys.GroupBy(k => k, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicates.Count > 0)
        {
            throw new CuratedCatalogueRecordsException(
                $"The curated catalogue record lists {what} more than once: {string.Join(", ", duplicates)}. Nothing was changed.");
        }
    }
}

internal sealed class RecordCuratedTraditionsHandler(
    IAppDbContext db, ICuratedCatalogueSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedTraditions, CatalogueCurationResult>
{
    public async Task<CatalogueCurationResult> Handle(RecordCuratedTraditions request, CancellationToken cancellationToken)
    {
        var curated = source.Load().Traditions;
        CatalogueCuration.RefuseDuplicates(curated.Select(t => t.Key), "a tradition key");

        // The domain checks every value (key, language tags, blank values, one name per language) before anything is read.
        var now = clock.GetUtcNow();
        var candidates = curated
            .Select(t => Tradition.Create(
                t.Key,
                t.Names.Select(n => new LocalizedText(LanguageTag.Parse(n.Language), n.Value, CatalogueCuration.NameOrigin)),
                t.DecisionReference,
                now))
            .ToList();

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var existing = await db.Traditions.ToDictionaryAsync(t => t.Key, StringComparer.Ordinal, cancellationToken);
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var candidate in candidates)
        {
            if (!existing.TryGetValue(candidate.Key, out var stored))
            {
                db.Traditions.Add(candidate);
                recorded.Add(candidate.Key);
            }
            else if (Differences(stored, candidate) is { Count: > 0 } differences)
            {
                conflicts.Add($"'{candidate.Key}' ({string.Join("; ", differences)})");
            }
            else
            {
                unchanged.Add(candidate.Key);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated catalogue record conflicts with the recorded traditions: {string.Join(", ", conflicts)}. " +
                "Recorded traditions are never overwritten, so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);
        var curatedKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        return CatalogueCuration.Result(recorded, unchanged, existing.Keys.Where(k => !curatedKeys.Contains(k)));
    }

    private static List<string> Differences(Tradition stored, Tradition candidate)
    {
        var differences = new List<string>();
        var storedNames = stored.Names.Select(Describe).Order(StringComparer.Ordinal).ToList();
        var candidateNames = candidate.Names.Select(Describe).Order(StringComparer.Ordinal).ToList();
        if (!storedNames.SequenceEqual(candidateNames, StringComparer.Ordinal))
        {
            differences.Add("its names differ");
        }

        if (!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal))
        {
            differences.Add("its decision reference differs");
        }

        return differences;
    }

    private static string Describe(LocalizedText name) => $"{name.Language.Value}\u0001{name.Value}\u0001{name.Origin}";
}

internal sealed class RecordCuratedWorkAssociationsHandler(
    IAppDbContext db, ICuratedCatalogueSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedWorkAssociations, CatalogueCurationResult>
{
    public async Task<CatalogueCurationResult> Handle(RecordCuratedWorkAssociations request, CancellationToken cancellationToken)
    {
        var curated = source.Load().WorkAssociations;
        CatalogueCuration.RefuseDuplicates(curated.Select(Name), "an association");
        foreach (var association in curated)
        {
            // Checked before anything is read from the database.
            Validate(association);
        }

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var workKeys = curated.Select(a => a.WorkKey).Distinct(StringComparer.Ordinal).ToList();
        var traditionKeys = curated.Select(a => a.TraditionKey).Distinct(StringComparer.Ordinal).ToList();
        var works = await db.Works.Where(w => workKeys.Contains(w.Key)).ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        var traditions = await db.Traditions.Where(t => traditionKeys.Contains(t.Key))
            .ToDictionaryAsync(t => t.Key, StringComparer.Ordinal, cancellationToken);

        var missingWorks = workKeys.Where(k => !works.ContainsKey(k)).ToList();
        var missingTraditions = traditionKeys.Where(k => !traditions.ContainsKey(k)).ToList();
        if (missingWorks.Count > 0 || missingTraditions.Count > 0)
        {
            var problems = new List<string>();
            if (missingWorks.Count > 0)
            {
                problems.Add($"work(s) {string.Join(", ", missingWorks.Select(k => $"'{k}'"))} do not exist (import them first; " +
                    "the catalogue never creates a work)");
            }

            if (missingTraditions.Count > 0)
            {
                problems.Add($"tradition(s) {string.Join(", ", missingTraditions.Select(k => $"'{k}'"))} are not recorded " +
                    "(run 'catalogue traditions' first)");
            }

            throw new DomainRuleException(
                $"The curated associations cannot be recorded: {string.Join("; ", problems)}. Nothing was changed.");
        }

        // Every recorded association, with its keys, so that records missing from the file can be reported.
        var stored = await db.WorkTraditionAssociations.ToListAsync(cancellationToken);
        var storedWorkIds = stored.Select(a => a.WorkId).Distinct().ToList();
        var storedTraditionIds = stored.Select(a => a.TraditionId).Distinct().ToList();
        var keysByWorkId = await db.Works.AsNoTracking().Where(w => storedWorkIds.Contains(w.Id))
            .Select(w => new { w.Id, w.Key })
            .ToDictionaryAsync(w => w.Id, w => w.Key, cancellationToken);
        var traditionKeysById = await db.Traditions.AsNoTracking().Where(t => storedTraditionIds.Contains(t.Id))
            .Select(t => new { t.Id, t.Key })
            .ToDictionaryAsync(t => t.Id, t => t.Key, cancellationToken);

        var now = clock.GetUtcNow();
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var association in curated)
        {
            var work = works[association.WorkKey];
            var tradition = traditions[association.TraditionKey];
            var existing = stored.SingleOrDefault(a => a.WorkId == work.Id && a.TraditionId == tradition.Id);
            if (existing is null)
            {
                db.WorkTraditionAssociations.Add(WorkTraditionAssociation.Create(
                    work, tradition, CatalogueCuration.Origin, association.DecisionReference, now));
                recorded.Add(Name(association));
            }
            else if (existing.Origin != CatalogueCuration.Origin
                || !string.Equals(existing.DecisionReference, association.DecisionReference, StringComparison.Ordinal))
            {
                conflicts.Add($"'{Name(association)}' (its origin or decision reference differs)");
            }
            else
            {
                unchanged.Add(Name(association));
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated catalogue record conflicts with the recorded associations: {string.Join(", ", conflicts)}. " +
                "Recorded associations are never overwritten, so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);
        var curatedNames = curated.Select(Name).ToHashSet(StringComparer.Ordinal);
        return CatalogueCuration.Result(
            recorded,
            unchanged,
            stored.Select(a => $"{keysByWorkId[a.WorkId]} → {traditionKeysById[a.TraditionId]}").Where(n => !curatedNames.Contains(n)));
    }

    private static string Name(CuratedWorkAssociation association) => $"{association.WorkKey} → {association.TraditionKey}";

    private static void Validate(CuratedWorkAssociation association)
    {
        if (string.IsNullOrWhiteSpace(association.WorkKey) || string.IsNullOrWhiteSpace(association.TraditionKey))
        {
            throw new DomainInvariantException("A curated association needs a work key and a tradition key. Nothing was changed.");
        }

        if (string.IsNullOrWhiteSpace(association.DecisionReference))
        {
            throw new DomainInvariantException($"The association '{Name(association)}' needs a decision reference. Nothing was changed.");
        }
    }
}
