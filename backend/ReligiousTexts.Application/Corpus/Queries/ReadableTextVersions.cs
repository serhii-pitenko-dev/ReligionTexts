using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Corpus.Queries;

/// <summary>A text version together with its published revision and the dataset version that revision came from.</summary>
internal sealed class ReadableTextVersion
{
    public required TextVersion TextVersion { get; init; }

    public required TextVersionRevision Revision { get; init; }

    public required DatasetVersion DatasetVersion { get; init; }
}

/// <summary>
/// The rights-aware selection shared by the reader queries (PROVENANCE_AND_RIGHTS §6.1–§6.2). A text version is
/// readable only when its current revision is published and the stored verdict of its dataset allows reading in the
/// deployment profile. A missing verdict counts as denied, and a denied version is reported exactly like an unknown one.
/// </summary>
/// <remarks>
/// Witness transcriptions (M08) are not readable text versions of a work: they are evidence about manuscripts, read only
/// through the witness passage query, so the reader, the library and the reference alignment never mix a witness with
/// editions and translations.
/// </remarks>
internal static class ReadableTextVersions
{
    /// <summary>
    /// The use that reading requires. ReligiousTexts runs only in the private, local profile (D-054): display to the
    /// local operator is <see cref="UsageType.PrivateReading"/> (D-094, R-39). A public profile, which would require
    /// <see cref="UsageType.PublicDisplay"/>, is not implemented and nothing here authorizes it.
    /// </summary>
    public const UsageType ReadingUse = UsageType.PrivateReading;

    public const int MaxPageSize = 100;

    /// <summary>UI languages for localized metadata (D-012). The text's own language never depends on them.</summary>
    private static readonly string[] UiLanguages = ["en", "uk", "ru"];

    public static IQueryable<ReadableTextVersion> Query(IAppDbContext db) =>
        from textVersion in db.TextVersions.AsNoTracking().Where(t => t.Kind != TextVersionKind.Transcription)
        from revision in db.Revisions.AsNoTracking()
            .Where(r => r.Id == textVersion.CurrentRevisionId && r.Status == TextVersionRevisionStatus.Published)
        from datasetVersion in db.DatasetVersions.AsNoTracking().Where(v => v.Id == revision.DatasetVersionId)
        where db.UsageVerdicts.Any(u =>
            u.DatasetId == datasetVersion.DatasetId && u.Use == ReadingUse && u.Outcome == UsageVerdictOutcome.Allowed)
        select new ReadableTextVersion { TextVersion = textVersion, Revision = revision, DatasetVersion = datasetVersion };

    public static async Task<ReadableTextVersion> GetAsync(IAppDbContext db, string key, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 200)
        {
            throw RequestValidationException.For("key", "A text version key is required and has at most 200 characters.");
        }

        return await Query(db).SingleOrDefaultAsync(r => r.TextVersion.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Text version '{key}' does not exist or is not available for reading.");
    }

    /// <summary>Returns the language as given when it is a supported UI language, or null when none is given.</summary>
    public static string? ValidateLanguage(string? lang) =>
        lang is null || UiLanguages.Contains(lang, StringComparer.Ordinal)
            ? lang
            : throw RequestValidationException.For("lang", $"Supported UI languages are {string.Join(", ", UiLanguages)}.");

    public static async Task<IReadOnlyList<TextVersionSummaryDto>> SummariesAsync(
        IAppDbContext db, IReadOnlyList<ReadableTextVersion> rows, string? lang, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var revisionIds = rows.Select(r => r.Revision.Id).ToList();
        var workIds = rows.Select(r => r.TextVersion.WorkId).Distinct().ToList();
        var publicationIds = rows.Select(r => r.TextVersion.PublicationId).Distinct().ToList();
        var datasetIds = rows.Select(r => r.DatasetVersion.DatasetId).Distinct().ToList();

        var segmentCounts = await db.Segments
            .Where(s => revisionIds.Contains(s.RevisionId))
            .GroupBy(s => s.RevisionId)
            .Select(g => new { RevisionId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RevisionId, x => x.Count, cancellationToken);
        var divisionCounts = await db.Divisions
            .Where(d => revisionIds.Contains(d.RevisionId))
            .GroupBy(d => d.RevisionId)
            .Select(g => new { RevisionId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RevisionId, x => x.Count, cancellationToken);
        var works = await db.Works.AsNoTracking().Where(w => workIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, cancellationToken);
        var publications = await db.Publications.AsNoTracking()
            .Where(p => publicationIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, cancellationToken);
        var datasets = await db.Datasets.AsNoTracking()
            .Where(d => datasetIds.Contains(d.Id))
            .Select(d => new { d.Id, d.Key, d.Title, d.Kind, d.Distributor })
            .ToDictionaryAsync(d => d.Id, cancellationToken);
        var evaluations = await db.RightsEvaluations.AsNoTracking()
            .Where(e => datasetIds.Contains(e.DatasetId) && e.SupersededAt == null)
            .ToDictionaryAsync(e => e.DatasetId, cancellationToken);
        var characterCounts = await CharacterCountsAsync(db, revisionIds, cancellationToken);

        return rows.Select(row =>
        {
            var dataset = datasets[row.DatasetVersion.DatasetId];
            var evaluation = evaluations[dataset.Id];
            var publication = publications[row.TextVersion.PublicationId];

            return new TextVersionSummaryDto(
                row.TextVersion.Key,
                row.TextVersion.Kind.ToString(),
                row.TextVersion.Language.Value,
                works[row.TextVersion.WorkId].Key,
                ChooseTitle(works[row.TextVersion.WorkId], lang),
                publication.TitleAsPublished,
                publication.Kind.ToString(),
                divisionCounts.GetValueOrDefault(row.Revision.Id),
                segmentCounts.GetValueOrDefault(row.Revision.Id),
                dataset.Kind == DatasetKind.Demonstration,
                new SourceSummaryDto(
                    dataset.Key, dataset.Title, dataset.Distributor, evaluation.Licence, evaluation.TermsVerbatim, evaluation.TermsUrl),
                characterCounts.GetValueOrDefault(row.Revision.Id));
        }).ToList();
    }

    /// <summary>
    /// The base-layer count of each revision by the current counting method version (D-096, LIB-14); a revision without
    /// one is absent. A count by another method version is never shown as this one.
    /// </summary>
    public static async Task<Dictionary<Guid, CharacterCountDto>> CharacterCountsAsync(
        IAppDbContext db, IReadOnlyCollection<Guid> revisionIds, CancellationToken cancellationToken) =>
        await db.RevisionCharacterCounts.AsNoTracking()
            .Where(c => revisionIds.Contains(c.RevisionId) && c.ReadingLayer == CharacterCounting.BaseLayer
                && c.Method == CharacterCounting.Method && c.MethodVersion == CharacterCounting.MethodVersion)
            .Select(c => new CharacterCountDto(c.RevisionId, c.ReadingLayer, c.Method, c.MethodVersion, c.CharacterCount, c.SegmentCount, c.ComputedAt))
            .ToDictionaryAsync(c => c.RevisionId, cancellationToken);

    /// <summary>
    /// The title in the requested UI language, otherwise English, otherwise the first by language tag (L10N-09). The
    /// returned language is always the title's actual language, so the UI can mark a fallback. Several titles in one
    /// language are ordered by value, so the choice is deterministic (<see cref="LocalizedValues.Choose"/>).
    /// </summary>
    public static LocalizedValueDto ChooseTitle(Work work, string? lang) => LocalizedValues.Choose(work.Titles, lang);

    /// <summary>A catalogue key from the route: required and at most 200 characters (400 otherwise).</summary>
    public static string ValidateKey(string? key, string what) =>
        string.IsNullOrWhiteSpace(key) || key.Length > 200
            ? throw RequestValidationException.For("key", $"A {what} key is required and has at most 200 characters.")
            : key;

    /// <summary>Text versions in the order the catalogue lists them within one work: by language tag, then key.</summary>
    public static IReadOnlyList<TextVersionSummaryDto> InWorkOrder(IEnumerable<TextVersionSummaryDto> versions) =>
        versions.OrderBy(v => v.Language, StringComparer.Ordinal).ThenBy(v => v.Key, StringComparer.Ordinal).ToList();

    public static async Task<IReadOnlyList<DivisionDto>> DivisionsAsync(
        IAppDbContext db, Guid revisionId, int? ordinal, CancellationToken cancellationToken)
    {
        var divisions = await db.Divisions.AsNoTracking()
            .Where(d => d.RevisionId == revisionId && (ordinal == null || d.Ordinal == ordinal))
            .OrderBy(d => d.Ordinal)
            .Select(d => new { d.Id, d.Ordinal, d.Label, d.Title, d.Closing })
            .ToListAsync(cancellationToken);
        var divisionIds = divisions.Select(d => d.Id).ToList();
        var ranges = await db.Segments
            .Where(s => divisionIds.Contains(s.DivisionId))
            .GroupBy(s => s.DivisionId)
            .Select(g => new { DivisionId = g.Key, Count = g.Count(), First = g.Min(s => s.Sequence), Last = g.Max(s => s.Sequence) })
            .ToDictionaryAsync(x => x.DivisionId, cancellationToken);

        return divisions
            .Select(d => ranges.TryGetValue(d.Id, out var r)
                ? new DivisionDto(d.Ordinal, d.Label, r.Count, r.First, r.Last, d.Title, d.Closing)
                : new DivisionDto(d.Ordinal, d.Label, 0, 0, 0, d.Title, d.Closing))
            .ToList();
    }
}
