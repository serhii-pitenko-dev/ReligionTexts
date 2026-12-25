using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.SimilarPassages;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.SimilarPassages.Queries;

/// <summary>
/// The prepared similarity results of one passage of a readable text version (M11, D-122, D-123), for the reader's
/// Parallels section. They come from the local analysis database through <see cref="ISimilarPassageResults"/>; no model
/// runs. A passage outside the analysis is <c>NotAnalyzed</c>, never an empty result. Every candidate is served only when
/// its version is readable here (PrivateReading, as the reader) and both datasets allow Embeddings (D-094, D-121), so a
/// revoked authorization takes effect at once; the analysis database cannot widen what is shown.
/// </summary>
/// <param name="Segment">The passage's segment key, such as <c>Matt.5.3</c>.</param>
/// <param name="Lang">The UI language for localized metadata. It never changes the text.</param>
public sealed record GetSimilarPassages(string Key, string? Segment, string? Lang) : IQuery<SimilarPassagesDto>;

internal sealed class GetSimilarPassagesHandler(IAppDbContext db, ISimilarPassageResults results)
    : IRequestHandler<GetSimilarPassages, SimilarPassagesDto>
{
    /// <summary>The model the reader selects first: the owner's choice in the M11 design approval (D-123).</summary>
    public const string DefaultModelKey = "frida";

    /// <summary>The use that analyzing a dataset's texts with embedding models requires (D-094, D-121).</summary>
    private const UsageType AnalysisUse = UsageType.Embeddings;

    /// <summary>Short display names of the analyzed models (the mockup the owner approved, D-123); others use the repository name.</summary>
    private static readonly Dictionary<string, string> ModelNames = new(StringComparer.Ordinal)
    {
        ["harrier"] = "Harrier",
        ["frida"] = "FRIDA",
        ["e5-small"] = "E5-small",
    };

    public async Task<SimilarPassagesDto> Handle(GetSimilarPassages request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Segment) || request.Segment.Length > 200)
        {
            throw RequestValidationException.For("segment", "A passage (segment) key is required and has at most 200 characters.");
        }

        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var row = await ReadableTextVersions.GetAsync(db, request.Key, cancellationToken);
        var source = await db.Segments.AsNoTracking()
            .Where(s => s.RevisionId == row.Revision.Id && s.Key == request.Segment)
            .Select(s => new { s.Id })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Passage '{request.Segment}' does not exist in text version '{request.Key}'.");

        SimilarPassagesDto Result(string state, string? reason, SimilarMethodDto? method, SimilarContextDto? context,
            IReadOnlyList<SimilarModelDto> models, IReadOnlyList<SimilarScopeDto> scope) =>
            new(row.TextVersion.Key, request.Segment, state, reason,
                models.Count == 0 ? null : models.Any(m => m.Key == DefaultModelKey) ? DefaultModelKey : models[0].Key,
                method, context, models, scope);

        if ((await AllowedForAnalysisAsync([row.DatasetVersion.DatasetId], cancellationToken)).Count == 0)
        {
            return Result("Unavailable", "NotAuthorized", null, null, [], []);
        }

        var lookup = await results.FindAsync(source.Id, cancellationToken);
        if (lookup.Availability != SimilarResultsAvailability.Available)
        {
            return Result("Unavailable", lookup.Availability.ToString(), null, null, [], []);
        }

        // The analysis keys its units by the application's segment ids, which belong to one revision; the passage is
        // analyzed only when the analysis holds exactly this revision of it.
        var analyzed = lookup.SourceRevisionId == row.Revision.Id && lookup.Method is not null;
        var relations = analyzed ? lookup.Models.Where(m => m.Analyzed).SelectMany(m => m.Relations).ToList() : [];

        // The context ranges (first and last segment of consecutive verses of one revision) of the passage and of every
        // group member, read from this database: the analysis database only names their ends.
        var ranges = relations.Select(r => r.TargetContext).Append(analyzed ? lookup.SourceContext : null).OfType<SimilarContextRange>().Distinct().ToList();
        var endIds = ranges.SelectMany(r => new[] { r.FirstSegmentId, r.LastSegmentId }).Concat(relations.Select(r => r.TargetSegmentId)).Distinct().ToList();
        var ends = await db.Segments.AsNoTracking()
            .Where(s => endIds.Contains(s.Id))
            .Select(s => new { s.Id, s.RevisionId, s.DivisionId, s.Sequence, s.Key, s.Label, s.Text })
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        // Only readable versions in their published current revision, whose dataset also allows Embeddings.
        var revisionIds = ends.Values.Select(t => t.RevisionId).Concat(lookup.ScopeRevisionIds).Distinct().ToList();
        var readable = await ReadableTextVersions.Query(db).Where(r => revisionIds.Contains(r.Revision.Id)).ToListAsync(cancellationToken);
        var authorized = await AllowedForAnalysisAsync(readable.Select(r => r.DatasetVersion.DatasetId).Distinct().ToList(), cancellationToken);
        var versions = readable.Where(r => authorized.Contains(r.DatasetVersion.DatasetId)).ToDictionary(r => r.Revision.Id);

        var contexts = await ContextsAsync(ranges, ends.ToDictionary(e => e.Key, e => (e.Value.RevisionId, e.Value.DivisionId, e.Value.Sequence)),
            versions.Keys.ToHashSet(), cancellationToken);

        var datasetIds = versions.Values.Select(v => v.DatasetVersion.DatasetId).Distinct().ToList();
        var datasetKeys = await db.Datasets.AsNoTracking().Where(d => datasetIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, d => d.Key, cancellationToken);
        var workIds = versions.Values.Select(v => v.TextVersion.WorkId).Distinct().ToList();
        var works = await db.Works.AsNoTracking().Where(w => workIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, cancellationToken);
        var publicationIds = versions.Values.Select(v => v.TextVersion.PublicationId).Distinct().ToList();
        var publications = await db.Publications.AsNoTracking()
            .Where(p => publicationIds.Contains(p.Id))
            .Select(p => new { p.Id, p.TitleAsPublished })
            .ToDictionaryAsync(p => p.Id, p => p.TitleAsPublished, cancellationToken);
        var divisions = await DivisionsAsync(relations.Where(r => ends.ContainsKey(r.TargetSegmentId)).Select(r => ends[r.TargetSegmentId])
            .Where(t => versions.ContainsKey(t.RevisionId)).Select(t => t.DivisionId).Distinct().ToList(), cancellationToken);

        var scope = lookup.ScopeRevisionIds
            .Where(versions.ContainsKey)
            .Select(id => versions[id])
            .Select(v => new SimilarScopeDto(v.TextVersion.Key, works[v.TextVersion.WorkId].Key, ReadableTextVersions.ChooseTitle(works[v.TextVersion.WorkId], lang),
                publications[v.TextVersion.PublicationId], v.TextVersion.Language.Value))
            .ToList();

        SimilarContextDto? ContextOf(SimilarContextRange? range, string focalKey) =>
            range is not null && contexts.TryGetValue(range, out var segments) ? new SimilarContextDto(focalKey, segments) : null;

        var models = lookup.Models.Select(model =>
        {
            var hasResults = analyzed && model.Analyzed;
            var withheld = 0;
            SimilarGroupDto Group(string kind, string storedKind, int examined)
            {
                var items = new List<SimilarCandidateDto>();
                foreach (var relation in hasResults ? model.Relations.Where(r => r.Kind == storedKind) : [])
                {
                    if (ends.TryGetValue(relation.TargetSegmentId, out var target) && versions.TryGetValue(target.RevisionId, out var version)
                        && divisions.TryGetValue(target.DivisionId, out var division))
                    {
                        var work = works[version.TextVersion.WorkId];
                        items.Add(new SimilarCandidateDto(
                            relation.Rank, relation.PoolRank, relation.Score, relation.VerseScore, relation.ContextScore,
                            version.TextVersion.Key, work.Key, ReadableTextVersions.ChooseTitle(work, lang), publications[version.TextVersion.PublicationId],
                            version.TextVersion.Language.Value, datasetKeys[version.DatasetVersion.DatasetId], division, new SegmentDto(target.Sequence, target.Key, target.Label, target.Text),
                            ContextOf(relation.TargetContext, target.Key), relation.Checks));
                    }
                    else
                    {
                        withheld++;
                    }
                }

                return new SimilarGroupDto(kind, lookup.Method?.GroupLimit ?? 0, hasResults ? examined : 0, items);
            }

            var similar = Group("Similar", "similar", model.SimilarExamined);
            var opposite = Group("Opposite", "opposite", model.OppositeExamined);
            return new SimilarModelDto(
                model.ModelKey, ModelNames.GetValueOrDefault(model.ModelKey) ?? model.Repository.Split('/')[^1], model.Repository, model.Revision,
                model.Dimension, model.Prompt, model.Pooling, model.Precision, model.MaxTokens,
                hasResults ? "Analyzed" : "NotAnalyzed", hasResults ? model.AnalyzedAt : null, hasResults ? model.RunId?.ToString() : null,
                withheld, similar, opposite);
        }).ToList();

        var method = lookup.Method is { } m
            ? new SimilarMethodDto(m.Name, m.ContextMethod, m.ContextMaxSide, m.VerseWeight, m.SimilarPool, m.OppositePool, m.GroupLimit,
                m.Classifiers.Select(c => new SimilarClassifierDto(c.Repository, c.Revision)).ToList())
            : null;
        return Result(models.Any(x => x.State == "Analyzed") ? "Analyzed" : "NotAnalyzed", null, method,
            analyzed ? ContextOf(lookup.SourceContext, request.Segment) : null, models, scope);
    }

    /// <summary>
    /// The stored verses of each context range, in order, when both ends lie in one division of one readable revision;
    /// a range that cannot be read here is left out, and its passage is then shown without context.
    /// </summary>
    private async Task<Dictionary<SimilarContextRange, IReadOnlyList<SegmentDto>>> ContextsAsync(
        IReadOnlyList<SimilarContextRange> ranges, IReadOnlyDictionary<long, (Guid RevisionId, long DivisionId, int Sequence)> ends,
        IReadOnlySet<Guid> readableRevisions, CancellationToken cancellationToken)
    {
        var result = new Dictionary<SimilarContextRange, IReadOnlyList<SegmentDto>>();
        var valid = ranges
            .Where(r => ends.TryGetValue(r.FirstSegmentId, out var a) && ends.TryGetValue(r.LastSegmentId, out var b)
                && a.RevisionId == b.RevisionId && a.DivisionId == b.DivisionId && a.Sequence <= b.Sequence && readableRevisions.Contains(a.RevisionId))
            .Select(r => (Range: r, First: ends[r.FirstSegmentId], Last: ends[r.LastSegmentId]))
            .ToList();
        if (valid.Count == 0)
        {
            return result;
        }

        var divisionIds = valid.Select(v => v.First.DivisionId).Distinct().ToList();
        var minSequence = valid.Min(v => v.First.Sequence);
        var maxSequence = valid.Max(v => v.Last.Sequence);
        var rows = await db.Segments.AsNoTracking()
            .Where(s => divisionIds.Contains(s.DivisionId) && s.Sequence >= minSequence && s.Sequence <= maxSequence)
            .Select(s => new { s.RevisionId, s.DivisionId, s.Sequence, s.Key, s.Label, s.Text })
            .ToListAsync(cancellationToken);
        foreach (var (range, first, last) in valid)
        {
            result[range] = rows
                .Where(s => s.RevisionId == first.RevisionId && s.DivisionId == first.DivisionId && s.Sequence >= first.Sequence && s.Sequence <= last.Sequence)
                .OrderBy(s => s.Sequence)
                .Select(s => new SegmentDto(s.Sequence, s.Key, s.Label, s.Text))
                .ToList();
        }

        return result;
    }

    /// <summary>The datasets among <paramref name="datasetIds"/> whose stored verdict allows Embeddings; a missing verdict is denied.</summary>
    private async Task<HashSet<Guid>> AllowedForAnalysisAsync(IReadOnlyList<Guid> datasetIds, CancellationToken cancellationToken) =>
        (await db.UsageVerdicts.AsNoTracking()
            .Where(u => datasetIds.Contains(u.DatasetId) && u.Use == AnalysisUse && u.Outcome == UsageVerdictOutcome.Allowed)
            .Select(u => u.DatasetId)
            .ToListAsync(cancellationToken)).ToHashSet();

    /// <summary>The divisions by id, with their sequence ranges, as the reader's division records give them.</summary>
    private async Task<Dictionary<long, DivisionDto>> DivisionsAsync(IReadOnlyList<long> divisionIds, CancellationToken cancellationToken)
    {
        var divisions = await db.Divisions.AsNoTracking()
            .Where(d => divisionIds.Contains(d.Id))
            .Select(d => new { d.Id, d.Ordinal, d.Label, d.Title, d.Closing })
            .ToListAsync(cancellationToken);
        var ranges = await db.Segments
            .Where(s => divisionIds.Contains(s.DivisionId))
            .GroupBy(s => s.DivisionId)
            .Select(g => new { DivisionId = g.Key, Count = g.Count(), First = g.Min(s => s.Sequence), Last = g.Max(s => s.Sequence) })
            .ToDictionaryAsync(x => x.DivisionId, cancellationToken);
        return divisions
            .Where(d => ranges.ContainsKey(d.Id))
            .ToDictionary(d => d.Id, d =>
            {
                var r = ranges[d.Id];
                return new DivisionDto(d.Ordinal, d.Label, r.Count, r.First, r.Last, d.Title, d.Closing);
            });
    }
}
