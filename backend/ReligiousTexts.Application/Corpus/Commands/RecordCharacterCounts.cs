using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Application.Corpus.Commands;

/// <summary>
/// Computes and stores the base-layer character count (D-096, LIB-14; <see cref="CharacterCounting"/>) of every revision with
/// complete content (validated, published or superseded) that has none by the current method version: the revisions
/// published before counts existed. A publication stores the count of its revision itself, so for those this finds it
/// unchanged. A stored count is recomputed and compared, never replaced: a difference refuses the whole run and nothing is
/// written. Segments and their text are only read. Runs under its own lock, in one transaction; repeating it changes nothing.
/// </summary>
public sealed record RecordCharacterCounts : ICommand<CharacterCountsResult>;

/// <param name="Outcome"><c>Recorded</c> when this run stored at least one count, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Method">The counting method and version applied (<c>rt-chars v1</c>), in reading layer <c>base</c>.</param>
/// <param name="Recorded">The counts stored by this run (text version, revision, status, characters, segments).</param>
/// <param name="Unchanged">The stored counts that the recomputation confirmed.</param>
public sealed record CharacterCountsResult(string Outcome, string Method, IReadOnlyList<string> Recorded, IReadOnlyList<string> Unchanged);

internal sealed class RecordCharacterCountsHandler(IAppDbContext db, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCharacterCounts, CharacterCountsResult>
{
    public const string LockName = "character-counts";

    public async Task<CharacterCountsResult> Handle(RecordCharacterCounts request, CancellationToken cancellationToken)
    {
        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another 'counts record' is running; nothing was written. Try again when it has finished.");

        var revisions = await (
                from revision in db.Revisions.AsNoTracking()
                join textVersion in db.TextVersions.AsNoTracking() on revision.TextVersionId equals textVersion.Id
                where revision.Status == TextVersionRevisionStatus.Validated || revision.Status == TextVersionRevisionStatus.Published
                    || revision.Status == TextVersionRevisionStatus.Superseded
                orderby textVersion.Key, revision.Id
                select new { Revision = revision, TextVersionKey = textVersion.Key, Layer = CharacterCounting.LayerOf(textVersion.Kind) })
            .ToListAsync(cancellationToken);

        // Each revision is counted in the reading layer its stored text is: base, or first hand for a transcription (M08).
        var stored = (await db.RevisionCharacterCounts.AsNoTracking()
                .Where(c => (c.ReadingLayer == CharacterCounting.BaseLayer || c.ReadingLayer == CharacterCounting.FirstHandLayer)
                    && c.Method == CharacterCounting.Method && c.MethodVersion == CharacterCounting.MethodVersion)
                .ToListAsync(cancellationToken))
            .ToDictionary(c => (c.RevisionId, c.ReadingLayer));

        var now = clock.GetUtcNow();
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var item in revisions)
        {
            var texts = await db.Segments.AsNoTracking().Where(s => s.RevisionId == item.Revision.Id)
                .OrderBy(s => s.Sequence).Select(s => s.Text).ToListAsync(cancellationToken);
            var count = RevisionCharacterCount.ForLayer(item.Revision, item.Layer, texts, now);
            var label = $"{item.TextVersionKey} revision {item.Revision.Id} ({item.Revision.Status}): {count.CharacterCount} characters in {count.SegmentCount} segments" +
                (item.Layer == CharacterCounting.BaseLayer ? "" : $", layer {item.Layer}");
            if (stored.TryGetValue((item.Revision.Id, item.Layer), out var existing))
            {
                if (existing.CharacterCount != count.CharacterCount || existing.SegmentCount != count.SegmentCount)
                {
                    conflicts.Add($"{label}; stored: {existing.CharacterCount} characters in {existing.SegmentCount} segments");
                }
                else
                {
                    unchanged.Add(label);
                }
            }
            else
            {
                db.RevisionCharacterCounts.Add(count);
                recorded.Add(label);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"Stored character counts differ from their recomputation; nothing was written: {string.Join("; ", conflicts)}.");
        }

        await db.SaveChangesAsync(cancellationToken);
        return new CharacterCountsResult(recorded.Count > 0 ? "Recorded" : "Unchanged",
            $"{CharacterCounting.Method} v{CharacterCounting.MethodVersion}, layer {CharacterCounting.BaseLayer}" +
                (revisions.Any(r => r.Layer != CharacterCounting.BaseLayer) ? $" ({CharacterCounting.FirstHandLayer} for transcriptions)" : ""),
            recorded, unchanged);
    }
}
