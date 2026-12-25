using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>
/// The reference-based alignment of a work's readable text versions (IMP-10, M08), passage level, computed on request by
/// rule <c>rt-align-ref</c> v1 and never stored (DOMAIN_MODEL §6.9: versions that share the work's canonical scheme are
/// aligned by joining their locators on the normalized locus).
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Only readable versions take part (the reader's rights-aware selection); the others are not mentioned, exactly
/// as the reader does not reveal them. Each version is aligned through its current published revision's locator set
/// in <paramref name="Scheme"/> (by default the work's canonical scheme), or through the revision given for it in
/// <paramref name="Revisions"/>: a published or superseded revision of that version. Locator sets are never replaced
/// or deleted, so an alignment of pinned revisions is reproduced exactly, with the same digest, after a version gets a
/// new revision.</item>
/// <item>A version without a locator set in that scheme, or the only version with one, is listed as not aligned with
/// the reason. Nothing is guessed: no versification mapping is applied (none is recorded), and a locus missing from a
/// version is reported as missing, never filled from a neighbour.</item>
/// <item>A segment the source numbers with several verses (VerseNumber locators, M08) stands at each of their loci;
/// it is never split. Such loci are counted apart (<c>SharedSegmentLoci</c>) and are never one-to-one. Before M08 no
/// locator set could give a segment two loci, so every earlier alignment and its digest are unchanged; the rows and the
/// digest are computed as before.</item>
/// <item>The segment text is never read.</item>
/// </list>
/// </remarks>
public sealed record GetReferenceAlignment(string WorkKey, string? Scheme, IReadOnlyList<Guid>? Revisions = null) : IQuery<ReferenceAlignmentDto>;

internal sealed class GetReferenceAlignmentHandler(IAppDbContext db) : IRequestHandler<GetReferenceAlignment, ReferenceAlignmentDto>
{
    public const string Rule = "rt-align-ref";

    public const int RuleVersion = 1;

    private const int MaxPinnedRevisions = 50;

    private sealed record Participant(string TextVersionKey, string Language, Guid RevisionId, bool Pinned);

    public async Task<ReferenceAlignmentDto> Handle(GetReferenceAlignment request, CancellationToken cancellationToken)
    {
        var workKey = ReadableTextVersions.ValidateKey(request.WorkKey, "work");
        var schemeKey = request.Scheme is null ? null
            : string.IsNullOrWhiteSpace(request.Scheme) || request.Scheme.Length > 200
                ? throw RequestValidationException.For("scheme", "A reference scheme key, when given, is not blank and has at most 200 characters.")
                : request.Scheme;
        var pins = request.Revisions ?? [];
        if (pins.Count > MaxPinnedRevisions || pins.Distinct().Count() != pins.Count || pins.Contains(Guid.Empty))
        {
            throw RequestValidationException.For("revision",
                $"Pinned revisions are distinct revision IDs, at most {MaxPinnedRevisions}, one per text version.");
        }

        var work = await db.Works.AsNoTracking().SingleOrDefaultAsync(w => w.Key == workKey, cancellationToken)
            ?? throw new NotFoundException($"Work '{workKey}' does not exist.");

        ReferenceScheme scheme;
        if (schemeKey is null)
        {
            var assignment = await db.WorkCanonicalSchemes.AsNoTracking().SingleOrDefaultAsync(a => a.WorkId == work.Id, cancellationToken)
                ?? throw new NotFoundException($"Work '{workKey}' has no canonical reference scheme, so its versions cannot be aligned by reference.");
            scheme = await db.ReferenceSchemes.AsNoTracking().SingleAsync(s => s.Id == assignment.SchemeId, cancellationToken);
        }
        else
        {
            scheme = await db.ReferenceSchemes.AsNoTracking().SingleOrDefaultAsync(s => s.Key == schemeKey, cancellationToken)
                ?? throw new NotFoundException($"Reference scheme '{schemeKey}' does not exist.");
        }

        var readable = await ReadableTextVersions.Query(db).Where(r => r.TextVersion.WorkId == work.Id).ToListAsync(cancellationToken);
        if (readable.Count == 0)
        {
            throw new NotFoundException($"Work '{workKey}' has no text version available for reading.");
        }

        var participants = readable.ToDictionary(
            r => r.TextVersion.Id, r => new Participant(r.TextVersion.Key, r.TextVersion.Language.Value, r.Revision.Id, false));
        if (pins.Count > 0)
        {
            // A pinned revision belongs to a readable version of this work, has complete published content (published or
            // superseded) and comes from a dataset whose reading is allowed; otherwise it is reported like an unknown one.
            var pinned = await db.Revisions.AsNoTracking()
                .Where(r => pins.Contains(r.Id)
                    && (r.Status == TextVersionRevisionStatus.Published || r.Status == TextVersionRevisionStatus.Superseded))
                .Join(db.DatasetVersions.AsNoTracking(), r => r.DatasetVersionId, v => v.Id, (r, v) => new { r.Id, r.TextVersionId, v.DatasetId })
                .Where(x => db.UsageVerdicts.Any(u => u.DatasetId == x.DatasetId && u.Use == ReadableTextVersions.ReadingUse
                    && u.Outcome == UsageVerdictOutcome.Allowed))
                .ToListAsync(cancellationToken);
            foreach (var id in pins)
            {
                var found = pinned.SingleOrDefault(p => p.Id == id);
                if (found is null || !participants.TryGetValue(found.TextVersionId, out var participant))
                {
                    throw new NotFoundException(
                        $"Revision {id} is not a published or superseded revision of a readable text version of work '{workKey}'.");
                }

                if (participant.Pinned)
                {
                    throw RequestValidationException.For("revision", $"Two revisions are pinned for text version '{participant.TextVersionKey}'.");
                }

                participants[found.TextVersionId] = participant with { RevisionId = id, Pinned = true };
            }
        }

        var ordered = participants.Values.OrderBy(p => p.TextVersionKey, StringComparer.Ordinal).ToList();
        var revisionIds = ordered.Select(p => p.RevisionId).ToList();
        var sets = await db.SegmentLocatorSets.AsNoTracking()
            .Where(s => s.SchemeId == scheme.Id && revisionIds.Contains(s.RevisionId))
            .ToDictionaryAsync(s => s.RevisionId, cancellationToken);

        var withSets = ordered.Where(p => sets.ContainsKey(p.RevisionId)).ToList();
        var notAligned = ordered.Where(p => !sets.ContainsKey(p.RevisionId))
            .Select(p => new NotAlignedVersionDto(p.TextVersionKey, p.Language, p.RevisionId, p.Pinned,
                $"No segment locators are recorded for this revision in reference scheme '{scheme.Key}'."))
            .ToList();
        if (withSets.Count == 1)
        {
            var only = withSets[0];
            notAligned.Add(new NotAlignedVersionDto(only.TextVersionKey, only.Language, only.RevisionId, only.Pinned,
                $"It is the only readable version of work '{workKey}' with locators in reference scheme '{scheme.Key}'; there is nothing to align it with."));
            withSets.Clear();
        }

        notAligned = notAligned.OrderBy(n => n.TextVersionKey, StringComparer.Ordinal).ToList();
        var basis = $"Shared normalized loci of the recorded segment locator sets in reference scheme '{scheme.Key}' (DOMAIN_MODEL §6.9, " +
            "IMP-10): one row per locus, with each version's segments at it. A shared locus is a reference correspondence only: it " +
            "does not claim that the texts are equivalent or cover the same content. No versification mapping is applied; none is recorded.";
        if (withSets.Count == 0)
        {
            return new ReferenceAlignmentDto(workKey, scheme.Key, Rule, RuleVersion, basis, [], notAligned,
                new AlignmentSummaryDto(0, 0, 0, 0, 0, 0), Digest(workKey, scheme.Key, [], notAligned, []), []);
        }

        var setIds = withSets.Select(p => sets[p.RevisionId].Id).ToList();
        var column = withSets.Select((p, i) => (sets[p.RevisionId].Id, i)).ToDictionary(x => x.Id, x => x.i);
        var locators = await (
                from locator in db.SegmentLocators.AsNoTracking().Where(l => setIds.Contains(l.SetId))
                join segment in db.Segments.AsNoTracking() on locator.SegmentId equals segment.Id
                select new { locator.SetId, locator.LocusPath, locator.SortKey, segment.Key, segment.Sequence })
            .ToListAsync(cancellationToken);

        // Segments that stand at more than one locus of their set (a passage the source numbers with several verses).
        var severalLoci = locators.GroupBy(l => (l.SetId, l.Key)).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        var sharedSegmentLoci = locators.Where(l => severalLoci.Contains((l.SetId, l.Key)))
            .Select(l => l.LocusPath).ToHashSet(StringComparer.Ordinal);
        var rows = locators
            .GroupBy(l => l.LocusPath, StringComparer.Ordinal)
            .Select(g =>
            {
                var cells = new List<string>[withSets.Count];
                for (var i = 0; i < cells.Length; i++)
                {
                    cells[i] = [];
                }

                foreach (var l in g.OrderBy(l => l.Sequence))
                {
                    cells[column[l.SetId]].Add(l.Key);
                }

                var shared = cells.All(c => c.Count > 0);
                return new AlignmentRowDto(g.Key, g.Min(l => l.SortKey), shared ? "shared" : "partial",
                    cells.Select(c => (IReadOnlyList<string>)c).ToList());
            })
            .OrderBy(r => r.SortKey).ThenBy(r => r.Locus, StringComparer.Ordinal)
            .ToList();

        var versions = withSets.Select((p, i) =>
        {
            var set = sets[p.RevisionId];
            var unmatched = rows.Count(row => row.Status == "partial" && row.Segments[i].Count > 0);
            var missing = rows.Count(row => row.Segments[i].Count == 0);
            return new AlignedVersionDto(p.TextVersionKey, p.Language, p.RevisionId, p.Pinned, set.Method.ToString(),
                set.MethodVersion, set.LocatorCount, set.Digest, unmatched, missing, severalLoci.Count(s => s.SetId == set.Id));
        }).ToList();
        var summary = new AlignmentSummaryDto(
            rows.Count,
            rows.Count(r => r.Status == "shared"),
            rows.Count(r => r.Status == "partial"),
            rows.Count(r => r.Status == "shared" && r.Segments.All(c => c.Count == 1) && !sharedSegmentLoci.Contains(r.Locus)),
            rows.Count(r => r.Segments.Any(c => c.Count > 1)),
            rows.Count(r => sharedSegmentLoci.Contains(r.Locus)));

        return new ReferenceAlignmentDto(workKey, scheme.Key, Rule, RuleVersion, basis, versions, notAligned, summary,
            Digest(workKey, scheme.Key, versions, notAligned, rows), rows);
    }

    // The digest covers everything the alignment claims, in a fixed order and encoding (UTF-8, one item per line). Whether a
    // revision was pinned is not part of it: the same revisions give the same digest.
    private static string Digest(
        string work, string scheme, IReadOnlyList<AlignedVersionDto> versions, IReadOnlyList<NotAlignedVersionDto> notAligned, IReadOnlyList<AlignmentRowDto> rows)
    {
        var text = new StringBuilder();
        text.Append(Rule).Append('\u001f').Append(RuleVersion).Append('\u001f').Append(work).Append('\u001f').Append(scheme).Append('\n');
        foreach (var v in versions)
        {
            text.Append("v\u001f").Append(v.TextVersionKey).Append('\u001f').Append(v.RevisionId.ToString("D"))
                .Append('\u001f').Append(v.LocatorMethod).Append('\u001f').Append(v.LocatorMethodVersion)
                .Append('\u001f').Append(v.LocatorSetDigest).Append('\n');
        }

        foreach (var n in notAligned)
        {
            text.Append("n\u001f").Append(n.TextVersionKey).Append('\u001f').Append(n.RevisionId?.ToString("D") ?? "").Append('\n');
        }

        foreach (var row in rows)
        {
            text.Append("r\u001f").Append(row.Locus);
            foreach (var cell in row.Segments)
            {
                text.Append('\u001f').Append(string.Join('\u001e', cell));
            }

            text.Append('\n');
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }
}
