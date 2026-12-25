using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Search;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Search.Commands;

/// <summary>
/// Builds, keeps or removes the lexical search data (<see cref="RevisionSearchData"/>) of every current published revision
/// of an edition, a translation or a manuscript witness transcription (M10; <c>search index</c>; transcriptions since Bridge
/// run 20261129-001, D-118: their stored first-hand text, the text the witness passage shows). PROVENANCE_AND_RIGHTS §6: search data is built only for a
/// revision whose dataset allows both <see cref="UsageType.LexicalIndexing"/> and reading; the stored verdicts must allow
/// them and agree with the policy recomputed now, and <c>Dataset.EnsureAllowed</c> is checked right before the segment texts
/// are read. A revision whose dataset no longer allows it loses its search data (§6.4), as does a revision that is no longer
/// current. The texts of a revision that is not allowed are never read. One transaction under its own lock; repeatable.
/// Method version 2 adds the full-text configuration and input of each segment; PostgreSQL derives the vector of the
/// generated column <c>full_text</c> from them in the same insert (SRCH-04).
/// </summary>
public sealed record BuildSearchData : ICommand<SearchDataResult>;

/// <param name="Outcome"><c>Changed</c> when search data was built or removed, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Method">The lexical method applied, such as <c>rt-lexical v1</c>.</param>
/// <param name="Built">Text versions whose search data this run built.</param>
/// <param name="Unchanged">Text versions whose search data of the current method was kept.</param>
/// <param name="Removed">Search data removed by this run, with the reason.</param>
/// <param name="NotBuilt">Text versions without search data because their dataset does not allow it, with the verdict's reason.</param>
public sealed record SearchDataResult(
    string Outcome, string Method, IReadOnlyList<string> Built, IReadOnlyList<string> Unchanged, IReadOnlyList<string> Removed, IReadOnlyList<string> NotBuilt);

internal sealed class BuildSearchDataHandler(IAppDbContext db, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<BuildSearchData, SearchDataResult>
{
    public const string LockName = "search-data";

    public async Task<SearchDataResult> Handle(BuildSearchData request, CancellationToken cancellationToken)
    {
        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another 'search index' is running; nothing was changed. Try again when it has finished.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var current = await (
                from textVersion in db.TextVersions.AsNoTracking()
                join revision in db.Revisions.AsNoTracking() on textVersion.CurrentRevisionId equals revision.Id
                where revision.Status == TextVersionRevisionStatus.Published
                join datasetVersion in db.DatasetVersions.AsNoTracking() on revision.DatasetVersionId equals datasetVersion.Id
                orderby textVersion.Key
                select new { TextVersionKey = textVersion.Key, RevisionId = revision.Id, datasetVersion.DatasetId, textVersion.Language })
            .ToListAsync(cancellationToken);

        var datasetIds = current.Select(c => c.DatasetId).Distinct().ToList();
        var datasets = await db.Datasets
            .Include(d => d.RightsEvaluations)
            .Include(d => d.Authorizations)
            .Include(d => d.Verdicts)
            .Where(d => datasetIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);
        var headers = await db.RevisionSearchData.AsNoTracking().ToDictionaryAsync(h => h.RevisionId, cancellationToken);

        var now = clock.GetUtcNow();
        var built = new List<string>();
        var unchanged = new List<string>();
        var removed = new List<string>();
        var notBuilt = new List<string>();

        foreach (var item in current)
        {
            var dataset = datasets[item.DatasetId];
            var (eligible, reason) = Eligibility(dataset);
            var label = $"{item.TextVersionKey} revision {item.RevisionId} (dataset {dataset.Key})";
            headers.Remove(item.RevisionId, out var header);

            if (!eligible)
            {
                if (header is not null)
                {
                    await RemoveAsync(header, cancellationToken);
                    removed.Add($"{label}: {reason}");
                }
                else
                {
                    notBuilt.Add($"{label}: {reason}");
                }

                continue;
            }

            if (header is { Method: LexicalForms.Method, MethodVersion: LexicalForms.MethodVersion })
            {
                unchanged.Add($"{label}: {header.SegmentCount} segments");
                continue;
            }

            if (header is not null)
            {
                await RemoveAsync(header, cancellationToken);
                removed.Add($"{label}: built by {header.Method} v{header.MethodVersion}, rebuilt by the current method");
            }

            // Right before the text is read: the stored verdicts must allow indexing and reading (throws otherwise).
            dataset.EnsureAllowed(SearchableTextVersions.IndexingUse);
            dataset.EnsureAllowed(ReadableTextVersions.ReadingUse);
            var segments = await db.Segments.AsNoTracking().Where(s => s.RevisionId == item.RevisionId)
                .OrderBy(s => s.Sequence).Select(s => new { s.Id, s.Text }).ToListAsync(cancellationToken);
            var verdictReason = dataset.Verdicts.Single(v => v.Use == SearchableTextVersions.IndexingUse).Reason;
            var (revisionData, rows) = RevisionSearchData.Build(item.RevisionId, segments.Select(s => (s.Id, s.Text)).ToList(), item.Language, verdictReason, now);
            db.RevisionSearchData.Add(revisionData);
            db.SegmentSearchData.AddRange(rows);
            built.Add($"{label}: {rows.Count} segments, full-text configuration {FullTextForms.ConfigurationFor(item.Language)}");
        }

        // What is left belongs to a revision that is no longer the current published revision of a text version.
        foreach (var header in headers.Values)
        {
            await RemoveAsync(header, cancellationToken);
            removed.Add($"revision {header.RevisionId}: no longer the current published revision of a text version");
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new SearchDataResult(
            built.Count + removed.Count > 0 ? "Changed" : "Unchanged",
            $"{LexicalForms.Method} v{LexicalForms.MethodVersion}",
            built, unchanged, removed, notBuilt);
    }

    /// <summary>
    /// Whether search data may exist for the dataset's texts: the stored verdicts allow lexical indexing and reading, and the
    /// policy recomputed now agrees with the stored lexical-indexing verdict (a disagreement is never resolved in favour of use).
    /// </summary>
    private static (bool Eligible, string Reason) Eligibility(Dataset dataset)
    {
        var indexing = dataset.Verdicts.SingleOrDefault(v => v.Use == SearchableTextVersions.IndexingUse);
        if (indexing?.Outcome != UsageVerdictOutcome.Allowed)
        {
            return (false, $"{SearchableTextVersions.IndexingUse} is not allowed: {indexing?.Reason ?? "no verdict is recorded (denied by default)."}");
        }

        var reading = dataset.Verdicts.SingleOrDefault(v => v.Use == ReadableTextVersions.ReadingUse);
        if (reading?.Outcome != UsageVerdictOutcome.Allowed)
        {
            return (false, $"{ReadableTextVersions.ReadingUse} is not allowed: {reading?.Reason ?? "no verdict is recorded (denied by default)."}");
        }

        foreach (var use in new[] { SearchableTextVersions.IndexingUse, ReadableTextVersions.ReadingUse })
        {
            var (outcome, reason) = UsagePolicy.Evaluate(dataset, use);
            if (outcome != UsageVerdictOutcome.Allowed)
            {
                return (false, $"the stored {use} verdict differs from the policy now: {reason}");
            }
        }

        return (true, indexing.Reason);
    }

    private async Task RemoveAsync(RevisionSearchData header, CancellationToken cancellationToken)
    {
        await db.SegmentSearchData.Where(s => s.RevisionId == header.RevisionId).ExecuteDeleteAsync(cancellationToken);
        await db.RevisionSearchData.Where(d => d.RevisionId == header.RevisionId).ExecuteDeleteAsync(cancellationToken);
    }
}
