using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Search;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Application.TextualHistory.Queries;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Search.Queries;

/// <summary>
/// Reference search (M10, SRCH-01): reads a passage reference such as <c>John 3:16</c>, <c>Ин 3:16</c>,
/// <c>John 3:16–18</c> or <c>Dhp 183</c> and finds it in the canonical reference scheme of each work and the recorded
/// segment locators of the readable text versions. It needs reading rights only: it reads locators, segment keys and
/// labels, never segment text and never search data (PROVENANCE_AND_RIGHTS §6.1).
/// </summary>
/// <remarks>
/// <para>A name is matched, case and diacritics ignored (<see cref="WorkReferenceName.Normalize"/>), against every work's
/// titles, its locus prefix and its curated reference names. A whole name wins; otherwise a name that begins with the
/// input (two characters or more). Several works matching is ambiguous: their candidates are returned, never one guessed.
/// Without a name, every work whose scheme has that form and at least one readable version with that passage is a
/// candidate.</para>
/// <para>A range covers every locus between its ends in the scheme's order (sort keys), at most
/// <see cref="MaxRangeLoci"/> loci. A passage (segment) that stands at several loci is listed once with all of them. A
/// locus that no readable version has is reported as missing; it is never invented.</para>
/// <para>Scope and languages (M10, SRCH-08, SRCH-10; <see cref="SearchConstraints"/>): only works inside the scope are
/// candidates, and only readable versions in the requested content languages are considered, so a passage is found only
/// when such a version has it. A name that matches only works outside the scope answers <c>NotFound</c> with the problem
/// <c>NotInScope</c>; a tradition or work that does not exist answers <c>Invalid</c> with <c>UnknownScope</c>.</para>
/// <para>Manuscript witnesses (M10, Bridge run 20261129-001, D-118): each target also lists the work's witness
/// transcriptions that are readable by the rule of the witness passage (current revision published, reading allowed) and in
/// the requested content languages, with the recorded attestation status of every locus of the range. Their recorded
/// evidence makes a locus part of the passage like a readable version's locator does. Only statuses are read, never text.</para>
/// </remarks>
public sealed record SearchReference(string? Query, string? Lang, string? Languages = null, string? Tradition = null, string? Work = null)
    : IQuery<ReferenceSearchDto>;

internal sealed class SearchReferenceHandler(IAppDbContext db) : IRequestHandler<SearchReference, ReferenceSearchDto>
{
    public const int MaxRangeLoci = 200;
    private const int MinPrefixLength = 2;
    private const int MaxMissingPerVersion = 50;
    private const long ChapterFactor = 1_000_000;
    private const long VerseFactor = 1_000;

    public async Task<ReferenceSearchDto> Handle(SearchReference request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var constraints = SearchConstraints.Parse(request.Languages, null, request.Tradition, request.Work);
        await constraints.ResolveScopeAsync(db, lang, cancellationToken);
        var answer = await SearchAsync(request.Query ?? "", constraints, lang, cancellationToken);
        return answer with { Scope = constraints.Scope, Languages = constraints.LanguageValues };
    }

    private async Task<ReferenceSearchDto> SearchAsync(string query, SearchConstraints constraints, string? lang, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new ReferenceSearchDto(query, "Empty", null, []);
        }

        if (query.Length > ReferenceInput.MaxQueryLength)
        {
            return Invalid(query, "TooLong");
        }

        var (input, problem) = ReferenceInput.Parse(query);
        if (input is null)
        {
            return Invalid(query, problem!);
        }

        if (!constraints.ScopeKnown)
        {
            return Invalid(query, "UnknownScope");
        }

        var works = await (
                from assignment in db.WorkCanonicalSchemes.AsNoTracking()
                join scheme in db.ReferenceSchemes.AsNoTracking() on assignment.SchemeId equals scheme.Id
                join work in db.Works.AsNoTracking() on assignment.WorkId equals work.Id
                orderby work.Key
                select new SchemedWork(work, scheme.Id, scheme.Key, scheme.Syntax, assignment.LocusPrefix))
            .ToListAsync(cancellationToken);

        List<(SchemedWork Work, ReferenceNameMatchDto? Name)> chosen;
        if (input.Name is { } name)
        {
            chosen = await MatchNameAsync(works, name, lang, cancellationToken);
            if (chosen.Count == 0)
            {
                return Invalid(query, "UnknownName");
            }

            // The name is known, but only works outside the scope answer to it: they are not candidates.
            chosen = chosen.Where(c => constraints.InScope(c.Work.Work.Id)).ToList();
            if (chosen.Count == 0)
            {
                return new ReferenceSearchDto(query, "NotFound", "NotInScope", []);
            }
        }
        else
        {
            chosen = works.Where(w => constraints.InScope(w.Work.Id)).Select(w => (w, (ReferenceNameMatchDto?)null)).ToList();
        }

        var targets = new List<Target>();
        var problems = new List<string>();
        foreach (var (work, match) in chosen)
        {
            var range = Range(work, input);
            if (range.Problem is not null)
            {
                problems.Add(range.Problem);
                continue;
            }

            var target = await TargetAsync(work, match, range, input, constraints, lang, cancellationToken);
            if (target.LociInRange > MaxRangeLoci)
            {
                problems.Add("RangeTooLong");
                continue;
            }

            targets.Add(target);
        }

        // A form or range that no candidate work can take.
        if (targets.Count == 0)
        {
            return problems.Count > 0 ? Invalid(query, Preferred(problems)) : new ReferenceSearchDto(query, "NotFound", "NoSuchPassage", []);
        }

        if (input.Name is null)
        {
            // Without a name, only works that have the passage are candidates.
            var found = targets.Where(t => t.Dto.Found).ToList();
            return found.Count switch
            {
                0 => new ReferenceSearchDto(query, "NotFound", "NoSuchPassage", []),
                1 => new ReferenceSearchDto(query, "Resolved", null, [found[0].Dto]),
                _ => new ReferenceSearchDto(query, "Ambiguous", null, found.Select(t => t.Dto).ToList()),
            };
        }

        if (targets.Count > 1)
        {
            return new ReferenceSearchDto(query, "Ambiguous", null, targets.Select(t => t.Dto).ToList());
        }

        var single = targets[0].Dto;
        return single.Found
            ? new ReferenceSearchDto(query, "Resolved", null, [single])
            : new ReferenceSearchDto(query, "NotFound", "NoSuchPassage", [single]);
    }

    private static ReferenceSearchDto Invalid(string query, string problem) => new(query, "Invalid", problem, []);

    private static string Preferred(List<string> problems) =>
        problems.Contains("ReversedRange") ? "ReversedRange"
        : problems.Contains("RangeTooLong") ? "RangeTooLong"
        : problems[0];

    private async Task<List<(SchemedWork, ReferenceNameMatchDto?)>> MatchNameAsync(
        List<SchemedWork> works, string input, string? lang, CancellationToken cancellationToken)
    {
        var folded = WorkReferenceName.Normalize(input);
        if (folded.Length == 0)
        {
            return [];
        }

        var workIds = works.Select(w => w.Work.Id).ToList();
        var curated = await db.WorkReferenceNames.AsNoTracking().Where(n => workIds.Contains(n.WorkId))
            .Select(n => new { n.WorkId, n.Value, n.FoldedValue, Language = n.Language.Value })
            .ToListAsync(cancellationToken);

        // Every name a work answers to, with where it comes from.
        var names = works.SelectMany(w =>
                w.Work.Titles.Select(t => new Name(w, t.Value, WorkReferenceName.Normalize(t.Value), "Title", t.Language.Value))
                    .Concat(w.LocusPrefix is { } prefix ? [new Name(w, prefix, WorkReferenceName.Normalize(prefix), "LocusPrefix", null)] : [])
                    .Concat(curated.Where(c => c.WorkId == w.Work.Id).Select(c => new Name(w, c.Value, c.FoldedValue, "ReferenceName", c.Language))))
            .ToList();

        var exact = names.Where(n => n.Folded == folded).ToList();
        var matches = exact.Count > 0
            ? exact
            : folded.Length >= MinPrefixLength ? names.Where(n => n.Folded.StartsWith(folded, StringComparison.Ordinal)).ToList() : [];

        // One match per work: the UI language first, then by source and value, so the choice is deterministic.
        return matches
            .GroupBy(n => n.Work.Work.Key, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g =>
            {
                var best = g.OrderBy(n => n.Language == lang ? 0 : 1)
                    .ThenBy(n => n.Source, StringComparer.Ordinal)
                    .ThenBy(n => n.Value, StringComparer.Ordinal)
                    .First();
                return (best.Work, (ReferenceNameMatchDto?)new ReferenceNameMatchDto(input, best.Value, best.Source, best.Language, exact.Count > 0));
            })
            .ToList();
    }

    /// <summary>The loci and sort keys the input means in a work's scheme, or why it cannot mean any.</summary>
    private static LocusRange Range(SchemedWork work, ReferenceInput input)
    {
        if (work.Syntax == LocusSyntax.Number)
        {
            if (input.FirstMinor is not null || input.LastMinor is not null)
            {
                return LocusRange.Fail("FormNotInScheme");
            }

            var last = input.LastMajor ?? input.FirstMajor;
            if (last < input.FirstMajor)
            {
                return LocusRange.Fail("ReversedRange");
            }

            return new LocusRange(
                input.FirstMajor * VerseFactor, last * VerseFactor + (VerseFactor - 1),
                $"{input.FirstMajor}", $"{last}", [$"{input.FirstMajor}", $"{last}"], null);
        }

        if (work.Syntax != LocusSyntax.BookChapterVerse)
        {
            return LocusRange.Fail("FormNotInScheme");
        }

        var prefix = work.LocusPrefix!;
        var fromKey = input.FirstMajor * ChapterFactor + (input.FirstMinor ?? 0) * VerseFactor;
        var lastChapter = input.LastMajor ?? input.FirstMajor;
        var lastVerse = input.IsRange ? input.LastMinor : input.FirstMinor;
        var toKey = lastVerse is { } v
            ? lastChapter * ChapterFactor + v * VerseFactor + (VerseFactor - 1)
            : lastChapter * ChapterFactor + (ChapterFactor - 1);
        if (toKey < fromKey)
        {
            return LocusRange.Fail("ReversedRange");
        }

        var from = input.FirstMinor is { } firstVerse ? $"{prefix}.{input.FirstMajor}.{firstVerse}" : $"{prefix}.{input.FirstMajor}";
        var to = lastVerse is { } lv ? $"{prefix}.{lastChapter}.{lv}" : $"{prefix}.{lastChapter}";
        return new LocusRange(fromKey, toKey, from, to, [from, to], null);
    }

    private async Task<Target> TargetAsync(
        SchemedWork work, ReferenceNameMatchDto? match, LocusRange range, ReferenceInput input, SearchConstraints constraints, string? lang,
        CancellationToken cancellationToken)
    {
        // Only the readable versions in the requested content languages (all, without a filter).
        var readable = (await ReadableTextVersions.Query(db).Where(r => r.TextVersion.WorkId == work.Work.Id)
                .Select(r => new { r.TextVersion.Key, r.TextVersion.Kind, r.TextVersion.Language, r.TextVersion.PublicationId, RevisionId = r.Revision.Id })
                .ToListAsync(cancellationToken))
            .Where(r => constraints.Admits(work.Work.Id, r.Language))
            .ToList();
        var revisionIds = readable.Select(r => r.RevisionId).ToList();

        // The work's readable witness transcriptions in the requested content languages, in witness order, and their recorded
        // attestations in the range (statuses only; no segment text).
        var transcriptions = (await (
                    from textVersion in db.TextVersions.AsNoTracking()
                        .Where(t => t.WorkId == work.Work.Id && t.Kind == TextVersionKind.Transcription)
                    from revision in db.Revisions.AsNoTracking()
                        .Where(r => r.Id == textVersion.CurrentRevisionId && r.Status == TextVersionRevisionStatus.Published)
                    from datasetVersion in db.DatasetVersions.AsNoTracking().Where(v => v.Id == revision.DatasetVersionId)
                    from witness in db.Witnesses.AsNoTracking().Where(w => w.Id == textVersion.WitnessId)
                    where db.UsageVerdicts.Any(u => u.DatasetId == datasetVersion.DatasetId && u.Use == ReadableTextVersions.ReadingUse
                        && u.Outcome == UsageVerdictOutcome.Allowed)
                    select new
                    {
                        textVersion.Key, textVersion.Language, textVersion.PublicationId, RevisionId = revision.Id,
                        WitnessKey = witness.Key, witness.Siglum, witness.SiglumSystem, witness.Designation,
                    })
                .ToListAsync(cancellationToken))
            .Where(t => constraints.Admits(work.Work.Id, t.Language))
            .OrderBy(t => GetWitnessPassageHandler.SiglumOrder(t.Siglum)).ThenBy(t => t.Siglum, StringComparer.Ordinal)
            .ToList();
        var transcriptionRevisions = transcriptions.Select(t => t.RevisionId).ToList();
        var attestations = transcriptionRevisions.Count == 0
            ? []
            : await db.WitnessAttestations.AsNoTracking()
                .Where(a => transcriptionRevisions.Contains(a.RevisionId) && a.WorkId == work.Work.Id
                    && a.SortKey >= range.FromKey && a.SortKey <= range.ToKey)
                .Select(a => new { a.RevisionId, a.Locus, a.SortKey, a.Status })
                .ToListAsync(cancellationToken);

        var sets = await db.SegmentLocatorSets.AsNoTracking()
            .Where(s => revisionIds.Contains(s.RevisionId) && s.SchemeId == work.SchemeId)
            .Select(s => new { s.Id, s.RevisionId })
            .ToDictionaryAsync(s => s.RevisionId, s => s.Id, cancellationToken);
        var setIds = sets.Values.ToList();

        // The segment's text is never selected.
        var inRange = await db.SegmentLocators.AsNoTracking()
            .Where(l => setIds.Contains(l.SetId) && l.SortKey >= range.FromKey && l.SortKey <= range.ToKey)
            .Select(l => new { l.SetId, l.SegmentId, l.LocusPath, l.SortKey })
            .ToListAsync(cancellationToken);
        var loci = inRange.Select(l => (l.LocusPath, l.SortKey)).Concat(attestations.Select(a => (LocusPath: a.Locus, a.SortKey)))
            .Distinct().OrderBy(l => l.SortKey).ThenBy(l => l.LocusPath, StringComparer.Ordinal).ToList();
        var found = loci.Count > 0;

        // An end is missing when no readable version or witness has it (a whole chapter, when the end is a chapter).
        var missing = range.Ends.Distinct(StringComparer.Ordinal)
            .Where(end => !loci.Any(l => l.LocusPath == end || l.LocusPath.StartsWith(end + ".", StringComparison.Ordinal)))
            .ToList();

        var versions = new List<ReferenceVersionDto>();
        if (found && loci.Count <= MaxRangeLoci)
        {
            var segmentIds = inRange.Select(l => l.SegmentId).Distinct().ToList();
            var segments = await (
                    from segment in db.Segments.AsNoTracking().Where(s => segmentIds.Contains(s.Id))
                    join division in db.Divisions.AsNoTracking() on segment.DivisionId equals division.Id
                    select new { segment.Id, segment.Key, segment.Label, segment.Sequence, division.Ordinal, DivisionLabel = division.Label })
                .ToDictionaryAsync(s => s.Id, cancellationToken);
            var allLoci = await db.SegmentLocators.AsNoTracking()
                .Where(l => setIds.Contains(l.SetId) && segmentIds.Contains(l.SegmentId))
                .Select(l => new { l.SetId, l.SegmentId, l.LocusPath, l.SortKey })
                .ToListAsync(cancellationToken);
            var publicationIds = readable.Select(r => r.PublicationId).Distinct().ToList();
            var publications = await db.Publications.AsNoTracking().Where(p => publicationIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.TitleAsPublished, cancellationToken);

            foreach (var version in readable.OrderBy(r => r.Key, StringComparer.Ordinal))
            {
                if (!sets.TryGetValue(version.RevisionId, out var setId))
                {
                    continue;
                }

                var own = inRange.Where(l => l.SetId == setId).ToList();
                if (own.Count == 0)
                {
                    continue;
                }

                var passages = own.Select(l => l.SegmentId).Distinct()
                    .Select(id => segments[id])
                    .OrderBy(s => s.Sequence)
                    .Select(s => new ReferencePassageDto(
                        s.Key, s.Label, s.Ordinal, s.DivisionLabel, s.Sequence,
                        allLoci.Where(l => l.SetId == setId && l.SegmentId == s.Id).OrderBy(l => l.SortKey).Select(l => l.LocusPath).ToList()))
                    .ToList();
                var ownLoci = own.Select(l => l.LocusPath).ToHashSet(StringComparer.Ordinal);
                var lacking = loci.Where(l => !ownLoci.Contains(l.LocusPath)).Select(l => l.LocusPath).Take(MaxMissingPerVersion).ToList();
                versions.Add(new ReferenceVersionDto(
                    version.Key, version.Kind.ToString(), version.Language.Value, publications[version.PublicationId], passages, lacking));
            }
        }

        var witnesses = new List<ReferenceWitnessDto>();
        if (found && loci.Count <= MaxRangeLoci && transcriptions.Count > 0)
        {
            var titleIds = transcriptions.Select(t => t.PublicationId).Distinct().ToList();
            var titles = await db.Publications.AsNoTracking().Where(p => titleIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.TitleAsPublished, cancellationToken);
            foreach (var transcription in transcriptions)
            {
                var own = attestations.Where(a => a.RevisionId == transcription.RevisionId)
                    .ToDictionary(a => a.Locus, a => a.Status.ToString(), StringComparer.Ordinal);
                witnesses.Add(new ReferenceWitnessDto(
                    transcription.WitnessKey, transcription.Siglum, transcription.SiglumSystem, transcription.Designation, transcription.Key,
                    transcription.Language.Value, titles[transcription.PublicationId],
                    loci.Select(l => new ReferenceWitnessLocusDto(
                        l.LocusPath, own.GetValueOrDefault(l.LocusPath) ?? GetWitnessPassageHandler.OutsideImportedScope)).ToList()));
            }
        }

        var dto = new ReferenceTargetDto(
            work.Work.Key,
            ReadableTextVersions.ChooseTitle(work.Work, lang),
            work.SchemeKey,
            work.Syntax.ToString(),
            range.From,
            range.To,
            input.IsRange,
            match,
            found,
            loci.Count,
            found ? missing : range.Ends.Distinct(StringComparer.Ordinal).ToList(),
            versions,
            witnesses);
        return new Target(dto, loci.Count);
    }

    private sealed record SchemedWork(Work Work, Guid SchemeId, string SchemeKey, LocusSyntax Syntax, string? LocusPrefix);

    private sealed record Name(SchemedWork Work, string Value, string Folded, string Source, string? Language);

    private sealed record LocusRange(long FromKey, long ToKey, string From, string To, IReadOnlyList<string> Ends, string? Problem)
    {
        public static LocusRange Fail(string problem) => new(0, 0, "", "", [], problem);
    }

    private sealed record Target(ReferenceTargetDto Dto, int LociInRange);
}
