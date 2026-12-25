using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Application.Library.Commands;

/// <summary>
/// Derives and records segment locators (M07-C) for every <c>locatorMappings</c> entry of
/// <c>Curation/Library/reference-schemes.json</c>: the locators of the text version's current published revision in the
/// scheme, by the named method and rule version. The scheme and the work's canonical scheme must be recorded first
/// (<c>catalogue schemes</c>). Segments, their keys, text and identities are only read.
/// </summary>
/// <remarks>
/// All or nothing: a segment the method cannot address, an unsupported method or version, or a recorded set that differs
/// from the derivation refuses the whole run and nothing is written. A recorded set with the same method, version,
/// count, digest and decision is unchanged; it is never recalculated in place.
/// Since M08 a publication records the locators of the newly published revision itself (<see cref="PublicationLocators"/>),
/// so this command finds them unchanged; it still derives the locators of revisions published before a scheme existed.
/// </remarks>
public sealed record RecordSegmentLocators : ICommand<CatalogueCurationResult>;

internal sealed class RecordSegmentLocatorsHandler(
    IAppDbContext db, ICuratedReferenceSchemesSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordSegmentLocators, CatalogueCurationResult>
{
    private const int ProblemsShown = 10;

    public async Task<CatalogueCurationResult> Handle(RecordSegmentLocators request, CancellationToken cancellationToken)
    {
        var mappings = source.Load().LocatorMappings;
        CatalogueCuration.RefuseDuplicates(mappings.Select(m => $"{m.TextVersion} → {m.Scheme}"), "a locator mapping");
        var now = clock.GetUtcNow();

        await using var held = await CatalogueCuration.LockAsync(exclusiveLock, cancellationToken);

        var recorded = new List<string>();
        var unchanged = new List<string>();
        var problems = new List<string>();
        var notImported = new List<string>();
        var newSets = new List<SegmentLocatorSet>();
        var covered = new HashSet<(Guid Revision, Guid Scheme)>();
        foreach (var mapping in mappings)
        {
            var name = $"{mapping.TextVersion} → {mapping.Scheme}";
            if (!PublicationLocators.TryParseMethod(mapping.Method, out var method))
            {
                problems.Add($"'{name}': unsupported method; use {string.Join(" or ", Enum.GetNames<LocatorMethod>())}");
                continue;
            }

            var textVersion = await db.TextVersions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == mapping.TextVersion, cancellationToken);
            if (textVersion is null && method == LocatorMethod.MesReference)
            {
                // A witness transcription is imported only by its own profile (owner decision, never the batch) and its
                // locators are recorded with its publication; where it is not imported, there is nothing to derive.
                notImported.Add($"{name}: the witness transcription is not imported in this database");
                continue;
            }

            var revision = textVersion?.CurrentRevisionId is { } revisionId
                ? await db.Revisions.AsNoTracking().SingleOrDefaultAsync(r => r.Id == revisionId, cancellationToken)
                : null;
            if (textVersion is null || revision is not { Status: TextVersionRevisionStatus.Published })
            {
                problems.Add($"'{name}': the text version does not exist or has no published current revision (import it first)");
                continue;
            }

            var scheme = await db.ReferenceSchemes.AsNoTracking().Include(s => s.Levels).SingleOrDefaultAsync(s => s.Key == mapping.Scheme, cancellationToken);
            var assignment = scheme is null
                ? null
                : await db.WorkCanonicalSchemes.AsNoTracking().SingleOrDefaultAsync(a => a.WorkId == textVersion.WorkId, cancellationToken);
            if (scheme is null || assignment is null || assignment.SchemeId != scheme.Id)
            {
                problems.Add($"'{name}': the scheme is not recorded or is not the canonical scheme of the text version's work (run 'catalogue schemes' first)");
                continue;
            }

            var derived = await PublicationLocators.DeriveAsync(db, method, mapping, scheme, assignment, revision.Id, cancellationToken);
            if (derived.Problems.Count > 0)
            {
                problems.Add($"'{name}': {derived.Problems.Count} problem(s): {string.Join("; ", derived.Problems.Take(ProblemsShown))}" +
                    (derived.Problems.Count > ProblemsShown ? "; …" : ""));
                continue;
            }

            covered.Add((revision.Id, scheme.Id));
            var label = $"{name} ({derived.Locators.Count} locators, {method} v{derived.MethodVersion})";
            var existing = await db.SegmentLocatorSets.AsNoTracking()
                .SingleOrDefaultAsync(s => s.RevisionId == revision.Id && s.SchemeId == scheme.Id, cancellationToken);
            if (existing is null)
            {
                newSets.Add(SegmentLocatorSet.Create(revision, scheme, derived, mapping.DecisionReference, now));
                recorded.Add(label);
            }
            else if (existing.Method != derived.Method || existing.MethodVersion != derived.MethodVersion || existing.LocatorCount != derived.Locators.Count
                || !string.Equals(existing.Digest, derived.Digest, StringComparison.Ordinal)
                || !string.Equals(existing.DecisionReference, mapping.DecisionReference, StringComparison.Ordinal))
            {
                problems.Add($"'{name}': the revision's recorded locators ({existing.Method} v{existing.MethodVersion}, {existing.LocatorCount} locators, " +
                    $"digest {existing.Digest[..12]}…) differ from this derivation (digest {derived.Digest[..12]}…) or decision; recorded locators are never replaced");
            }
            else
            {
                unchanged.Add(label);
            }
        }

        if (problems.Count > 0)
        {
            throw new DomainRuleException($"The segment locators cannot be recorded: {string.Join(" | ", problems)}. Nothing was changed.");
        }

        db.SegmentLocatorSets.AddRange(newSets);
        await db.SaveChangesAsync(cancellationToken);

        // Sets are few (one per revision and scheme), so they are compared in memory.
        var allSets = await (
                from set in db.SegmentLocatorSets.AsNoTracking()
                join revision in db.Revisions.AsNoTracking() on set.RevisionId equals revision.Id
                join textVersion in db.TextVersions.AsNoTracking() on revision.TextVersionId equals textVersion.Id
                join scheme in db.ReferenceSchemes.AsNoTracking() on set.SchemeId equals scheme.Id
                select new { set.RevisionId, set.SchemeId, TextVersionKey = textVersion.Key, SchemeKey = scheme.Key })
            .ToListAsync(cancellationToken);
        var notInFile = allSets
            .Where(s => !covered.Contains((s.RevisionId, s.SchemeId)))
            .Select(s => $"{s.TextVersionKey} → {s.SchemeKey} (revision {s.RevisionId})");
        return CatalogueCuration.Result(recorded, unchanged, notInFile) with { NotImportedHere = notImported };
    }
}
