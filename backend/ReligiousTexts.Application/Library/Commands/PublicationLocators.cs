using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Commands;

/// <summary>
/// The segment locators a revision gets at the moment it is published (M08): every curated locator mapping of its text
/// version whose scheme is recorded as the canonical scheme of the work is derived and checked <b>before</b> the current
/// revision is switched, and recorded in the same transaction as the switch. So the reader and the locator API change
/// together: either the new revision is current with its locators, or nothing changed and the published revision keeps
/// its locators.
/// </summary>
/// <remarks>
/// <para>
/// Nothing is invented: a mapping whose scheme is not recorded in this database, or not the work's canonical scheme, is
/// skipped and reported (<c>catalogue schemes</c> and <c>catalogue locators</c> handle it later, as in M07). Text versions
/// without a curated mapping get no locators.
/// </para>
/// <para>
/// Refused (and then nothing is published): a mapping the method cannot apply to every segment, an unsupported method or
/// rule version, two mappings of the text version for one scheme, and a replaced revision that has locators in a scheme
/// for which the new revision would get none.
/// </para>
/// </remarks>
internal sealed class PublicationLocators(IAppDbContext db, ICuratedReferenceSchemesSource source, TimeProvider clock)
{
    private const int ProblemsShown = 10;

    /// <summary>
    /// Derives and checks the locators of <paramref name="revisionId"/> (stored segments, not yet published). Throws
    /// <see cref="DomainRuleException"/> when they cannot be complete; nothing is written.
    /// </summary>
    /// <param name="replacedRevisionId">The published revision the new one replaces, or null for a first publication.</param>
    public async Task<PreparedLocators> PrepareAsync(
        TextVersion textVersion, Guid revisionId, Guid? replacedRevisionId, CancellationToken cancellationToken)
    {
        var mappings = source.Load().LocatorMappings.Where(m => string.Equals(m.TextVersion, textVersion.Key, StringComparison.Ordinal)).ToList();
        var problems = new List<string>();
        foreach (var duplicate in mappings.GroupBy(m => m.Scheme, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"{duplicate.Count()} curated locator mappings of '{textVersion.Key}' name scheme '{duplicate.Key}'");
        }

        var assignment = await db.WorkCanonicalSchemes.AsNoTracking().SingleOrDefaultAsync(a => a.WorkId == textVersion.WorkId, cancellationToken);
        var derived = new List<PreparedLocatorSet>();
        var skipped = new List<string>();
        foreach (var mapping in mappings)
        {
            var name = $"{mapping.TextVersion} → {mapping.Scheme}";
            if (!TryParseMethod(mapping.Method, out var method))
            {
                problems.Add($"'{name}': unsupported method; use {string.Join(" or ", Enum.GetNames<LocatorMethod>())}");
                continue;
            }

            var scheme = await db.ReferenceSchemes.AsNoTracking().Include(s => s.Levels).SingleOrDefaultAsync(s => s.Key == mapping.Scheme, cancellationToken);
            if (scheme is null || assignment is null || assignment.SchemeId != scheme.Id)
            {
                skipped.Add($"'{name}': the scheme is not recorded as the canonical scheme of the work in this database");
                continue;
            }

            var result = await DeriveAsync(db, method, mapping, scheme, assignment, revisionId, cancellationToken);
            if (result.Problems.Count > 0)
            {
                problems.Add($"'{name}': {result.Problems.Count} problem(s): {string.Join("; ", result.Problems.Take(ProblemsShown))}" +
                    (result.Problems.Count > ProblemsShown ? "; …" : ""));
                continue;
            }

            derived.Add(new PreparedLocatorSet(name, mapping.DecisionReference, scheme, result));
        }

        if (replacedRevisionId is { } replaced)
        {
            var replacedSets = await (
                    from set in db.SegmentLocatorSets.AsNoTracking().Where(s => s.RevisionId == replaced)
                    join scheme in db.ReferenceSchemes.AsNoTracking() on set.SchemeId equals scheme.Id
                    select new { set.SchemeId, scheme.Key })
                .ToListAsync(cancellationToken);
            foreach (var set in replacedSets.Where(s => derived.All(d => d.Scheme.Id != s.SchemeId)))
            {
                problems.Add($"the published revision {replaced} has locators in scheme '{set.Key}', but no curated mapping of " +
                    $"'{textVersion.Key}' derives them for revision {revisionId} in the work's canonical scheme");
            }
        }

        if (problems.Count > 0)
        {
            throw new DomainRuleException(
                $"The segment locators of revision {revisionId} cannot be prepared: {string.Join(" | ", problems)}. Nothing was " +
                "published; the published revision and its locators are unchanged.");
        }

        return new PreparedLocators(derived, skipped);
    }

    /// <summary>
    /// Records the prepared sets of <paramref name="revision"/>, which the caller has just marked published in its open
    /// transaction (not yet committed), then reads them back: each set must store one locator per segment of the revision.
    /// Returns a short summary for the caller's message.
    /// </summary>
    public async Task<string> RecordAsync(PreparedLocators prepared, TextVersionRevision revision, CancellationToken cancellationToken)
    {
        if (prepared.Sets.Count == 0)
        {
            return prepared.Skipped.Count == 0
                ? "No locator mapping is curated for this text version; no segment locators were derived."
                : $"No segment locators were derived: {string.Join("; ", prepared.Skipped)}.";
        }

        var now = clock.GetUtcNow();
        var sets = prepared.Sets
            .Select(p => (Prepared: p, Set: SegmentLocatorSet.Create(revision, p.Scheme, p.Mapping, p.DecisionReference, now)))
            .ToList();
        db.SegmentLocatorSets.AddRange(sets.Select(s => s.Set));
        await db.SaveChangesAsync(cancellationToken);

        var segments = await db.Segments.CountAsync(s => s.RevisionId == revision.Id, cancellationToken);
        foreach (var (p, set) in sets)
        {
            // Every segment has a locator; one segment may have several when its method gives it several loci (VerseNumber).
            var stored = await db.SegmentLocators.CountAsync(l => l.SetId == set.Id && l.RevisionId == revision.Id, cancellationToken);
            var located = await db.SegmentLocators.Where(l => l.SetId == set.Id && l.RevisionId == revision.Id)
                .Select(l => l.SegmentId).Distinct().CountAsync(cancellationToken);
            if (stored != set.LocatorCount || located != segments)
            {
                throw new DomainRuleException(
                    $"'{p.Name}': {stored} locators were stored for {located} of {segments} segments of revision {revision.Id} " +
                    $"(set of {set.LocatorCount}); nothing was published.");
            }
        }

        var summary = string.Join("; ", sets.Select(s => $"{s.Prepared.Name}: {s.Set.LocatorCount} locators, {s.Set.Method} v{s.Set.MethodVersion}, digest {s.Set.Digest[..12]}…"));
        return prepared.Skipped.Count == 0
            ? $"Segment locators recorded with the publication: {summary}."
            : $"Segment locators recorded with the publication: {summary}. Not derived: {string.Join("; ", prepared.Skipped)}.";
    }

    /// <summary>Parses a curated method name (names only, never numbers).</summary>
    internal static bool TryParseMethod(string value, out LocatorMethod method) =>
        Enum.TryParse(value, ignoreCase: false, out method) && Enum.IsDefined(method) && !int.TryParse(value, out _);

    /// <summary>Derives the locators of every segment of a revision by a curated mapping (shared with <c>catalogue locators</c>).</summary>
    internal static async Task<SegmentLocatorMapping> DeriveAsync(
        IAppDbContext db, LocatorMethod method, CuratedLocatorMapping mapping, ReferenceScheme scheme, WorkCanonicalScheme assignment,
        Guid revisionId, CancellationToken cancellationToken)
    {
        var segments = await (
                from segment in db.Segments.AsNoTracking().Where(s => s.RevisionId == revisionId)
                join division in db.Divisions.AsNoTracking() on segment.DivisionId equals division.Id
                select new LocatorSource(segment.Id, segment.Key, segment.Sequence, division.Label, segment.Label, segment.SourceLocator))
            .ToListAsync(cancellationToken);
        return method switch
        {
            LocatorMethod.UsfxBcv => SegmentLocatorMapping.UsfxBcv(mapping.MethodVersion, scheme, assignment.LocusPrefix ?? "", mapping.SourceBookCode ?? "", segments),
            LocatorMethod.VerseNumber => SegmentLocatorMapping.VerseNumber(mapping.MethodVersion, scheme, segments),
            LocatorMethod.MesReference => SegmentLocatorMapping.MesReference(mapping.MethodVersion, scheme, assignment.LocusPrefix ?? "", mapping.SourceBookCode ?? "", segments),
            _ => throw new InvalidOperationException($"No mapping for method {method}."),
        };
    }
}

/// <summary>Locator sets derived and checked for a revision before it is published, and the mappings skipped.</summary>
internal sealed record PreparedLocators(IReadOnlyList<PreparedLocatorSet> Sets, IReadOnlyList<string> Skipped);

internal sealed record PreparedLocatorSet(string Name, string DecisionReference, ReferenceScheme Scheme, SegmentLocatorMapping Mapping);
