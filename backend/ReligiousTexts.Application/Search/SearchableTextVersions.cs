using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Search;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Search;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Search;

/// <summary>One text version that text search may scan: readable, lexical indexing allowed, search data built.</summary>
internal sealed record SearchableTextVersion(
    Guid RevisionId, Guid TextVersionId, string TextVersionKey, Guid DatasetId, LanguageTag Language, Guid WorkId, bool IsTranscription);

/// <summary>
/// The rights selection of text search (PROVENANCE_AND_RIGHTS §6.1–§6.2, D-084, D-094). A text version is searched only
/// when it is readable (<see cref="Readable"/>), its dataset's stored verdict allows <see cref="UsageType.LexicalIndexing"/>,
/// and its current revision has search data of the current <see cref="LexicalForms"/> method version. A missing verdict
/// counts as denied. Search data that still exists after a revocation is therefore never used. A scope or language filter
/// (<see cref="SearchConstraints"/>) only narrows this selection, before anything is counted or paged.
/// </summary>
internal static class SearchableTextVersions
{
    public const UsageType IndexingUse = UsageType.LexicalIndexing;

    /// <summary>
    /// The text versions search may read: the editions and translations of <see cref="ReadableTextVersions"/>, and (M10,
    /// Bridge run 20261129-001, D-118) the manuscript witness transcriptions readable by the rule of the witness passage
    /// (<c>GetWitnessPassage</c>): a transcription of a recorded witness whose current revision is published and whose
    /// dataset's stored verdict allows reading. The reader and the library still never list a transcription.
    /// </summary>
    public static IQueryable<ReadableTextVersion> Readable(IAppDbContext db) =>
        from textVersion in db.TextVersions.AsNoTracking().Where(t => t.Kind != TextVersionKind.Transcription || t.WitnessId != null)
        from revision in db.Revisions.AsNoTracking()
            .Where(r => r.Id == textVersion.CurrentRevisionId && r.Status == TextVersionRevisionStatus.Published)
        from datasetVersion in db.DatasetVersions.AsNoTracking().Where(v => v.Id == revision.DatasetVersionId)
        where db.UsageVerdicts.Any(u => u.DatasetId == datasetVersion.DatasetId && u.Use == ReadableTextVersions.ReadingUse
            && u.Outcome == UsageVerdictOutcome.Allowed)
        select new ReadableTextVersion { TextVersion = textVersion, Revision = revision, DatasetVersion = datasetVersion };

    public static async Task<IReadOnlyList<SearchableTextVersion>> ListAsync(IAppDbContext db, CancellationToken cancellationToken) =>
        await (
                from readable in Readable(db)
                where db.UsageVerdicts.Any(u => u.DatasetId == readable.DatasetVersion.DatasetId && u.Use == IndexingUse
                    && u.Outcome == UsageVerdictOutcome.Allowed)
                where db.RevisionSearchData.Any(d => d.RevisionId == readable.Revision.Id && d.Method == LexicalForms.Method
                    && d.MethodVersion == LexicalForms.MethodVersion)
                orderby readable.TextVersion.Key
                select new SearchableTextVersion(
                    readable.Revision.Id, readable.TextVersion.Id, readable.TextVersion.Key, readable.DatasetVersion.DatasetId, readable.TextVersion.Language,
                    readable.TextVersion.WorkId, readable.TextVersion.Kind == TextVersionKind.Transcription))
            .ToListAsync(cancellationToken);

    /// <summary>The searchable versions inside the scope and language filter of <paramref name="constraints"/>.</summary>
    public static async Task<IReadOnlyList<SearchableTextVersion>> ListAsync(
        IAppDbContext db, SearchConstraints constraints, CancellationToken cancellationToken) =>
        (await ListAsync(db, cancellationToken)).Where(s => constraints.Admits(s.WorkId, s.Language)).ToList();

    /// <summary>
    /// The coverage inside the scope and language filter of <paramref name="constraints"/>; <paramref name="searched"/> are
    /// the versions that were searched (none when nothing was). Without a scope or filter it covers every readable version.
    /// </summary>
    public static async Task<SearchCoverageDto> CoverageAsync(
        IAppDbContext db, SearchConstraints constraints, IReadOnlyList<SearchableTextVersion> searched, CancellationToken cancellationToken)
    {
        var versions = await Readable(db)
            .Select(r => new
            {
                r.TextVersion.WorkId,
                r.TextVersion.Language,
                Transcription = r.TextVersion.Kind == TextVersionKind.Transcription,
                Allowed = db.UsageVerdicts.Any(u => u.DatasetId == r.DatasetVersion.DatasetId && u.Use == IndexingUse
                    && u.Outcome == UsageVerdictOutcome.Allowed),
            })
            .ToListAsync(cancellationToken);
        var inside = versions.Where(v => constraints.Admits(v.WorkId, v.Language)).ToList();
        return new SearchCoverageDto(
            inside.Count, inside.Count(v => v.Allowed), searched.Count, inside.Count(v => v.Transcription), searched.Count(s => s.IsTranscription));
    }
}
