using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Corpus.Queries;

/// <summary>One readable text version with its divisions, translation basis and provenance.</summary>
public sealed record GetTextVersion(string Key, string? Lang) : IQuery<TextVersionDetailsDto>;

internal sealed class GetTextVersionHandler(IAppDbContext db) : IRequestHandler<GetTextVersion, TextVersionDetailsDto>
{
    public async Task<TextVersionDetailsDto> Handle(GetTextVersion request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var row = await ReadableTextVersions.GetAsync(db, request.Key, cancellationToken);
        var summary = (await ReadableTextVersions.SummariesAsync(db, [row], lang, cancellationToken)).Single();
        var divisions = await ReadableTextVersions.DivisionsAsync(db, row.Revision.Id, null, cancellationToken);

        var publication = await db.Publications.AsNoTracking().SingleAsync(p => p.Id == row.TextVersion.PublicationId, cancellationToken);
        var dataset = await db.Datasets.AsNoTracking()
            .Where(d => d.Id == row.DatasetVersion.DatasetId)
            .Select(d => new { d.Key, d.Title, d.Distributor })
            .SingleAsync(cancellationToken);
        var file = await db.SourceFiles.AsNoTracking()
            .Where(f => f.DatasetVersionId == row.DatasetVersion.Id)
            .OrderBy(f => f.RetrievedAt)
            .FirstAsync(cancellationToken);
        var evaluation = await db.RightsEvaluations.AsNoTracking()
            .SingleAsync(e => e.DatasetId == row.DatasetVersion.DatasetId && e.SupersededAt == null, cancellationToken);
        // Uses are stored as text, so the database would sort them alphabetically; they are listed in declaration order.
        var verdicts = (await db.UsageVerdicts.AsNoTracking()
            .Where(v => v.DatasetId == row.DatasetVersion.DatasetId)
            .ToListAsync(cancellationToken))
            .OrderBy(v => v.Use)
            .ToList();
        var importRun = await db.ImportRuns.AsNoTracking().SingleAsync(r => r.Id == row.Revision.ImportRunId, cancellationToken);

        var provenance = new ProvenanceDto(
            dataset.Key,
            dataset.Title,
            dataset.Distributor,
            row.DatasetVersion.AnchorKind.ToString(),
            row.DatasetVersion.AnchorValue,
            file.SourceUrl,
            file.OriginalName,
            file.Sha256,
            file.SizeBytes,
            file.RetrievedAt,
            row.DatasetVersion.TermsVerifiedAt,
            evaluation.Classification.ToString(),
            evaluation.Licence,
            evaluation.TermsUrl,
            evaluation.TermsVerbatim,
            evaluation.EvaluatedOn,
            evaluation.Evaluator,
            verdicts.Select(v => new UsageVerdictDto(v.Use.ToString(), v.Outcome == Domain.Sources.UsageVerdictOutcome.Allowed, v.Reason)).ToList(),
            importRun.AdapterId,
            importRun.AdapterVersion,
            row.Revision.Id,
            row.Revision.ContentDigest!,
            row.Revision.PublishedAt!.Value);

        var basis = publication.TranslationBasis is { } b ? new TranslationBasisDto(b.Kind.ToString(), b.Evidence) : null;

        return new TextVersionDetailsDto(summary, basis, divisions, provenance);
    }
}
