using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Corpus.Queries;

/// <summary>
/// One page of one division of a readable text version, keyset-paged by sequence number (TEXT_STORAGE_STRATEGY §7.1).
/// </summary>
/// <param name="Division">The division ordinal, from 1.</param>
/// <param name="After">The page starts after this sequence number; 0 starts at the beginning of the division.</param>
/// <param name="Size">Segments per page, 1 to <see cref="ReadableTextVersions.MaxPageSize"/>.</param>
/// <param name="Lang">The UI language for localized metadata. It never changes the text.</param>
public sealed record GetReaderPage(string Key, int Division, int After, int Size, string? Lang) : IQuery<ReaderPageDto>;

internal sealed class GetReaderPageHandler(IAppDbContext db) : IRequestHandler<GetReaderPage, ReaderPageDto>
{
    public async Task<ReaderPageDto> Handle(GetReaderPage request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.Division < 1)
        {
            errors["division"] = ["The division must be 1 or greater."];
        }

        if (request.After < 0)
        {
            errors["after"] = ["The sequence number to start after must not be negative."];
        }

        if (request.Size is < 1 or > ReadableTextVersions.MaxPageSize)
        {
            errors["size"] = [$"The page size must be between 1 and {ReadableTextVersions.MaxPageSize}."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var row = await ReadableTextVersions.GetAsync(db, request.Key, cancellationToken);

        var division = (await ReadableTextVersions.DivisionsAsync(db, row.Revision.Id, request.Division, cancellationToken)).SingleOrDefault()
            ?? throw new NotFoundException($"Division {request.Division} does not exist in text version '{request.Key}'.");
        var divisionCount = await db.Divisions.CountAsync(d => d.RevisionId == row.Revision.Id, cancellationToken);

        var segments = await db.Segments.AsNoTracking()
            .Where(s => s.RevisionId == row.Revision.Id
                && s.Sequence >= division.FirstSequence && s.Sequence <= division.LastSequence
                && s.Sequence > request.After)
            .OrderBy(s => s.Sequence)
            .Take(request.Size + 1)
            .Select(s => new SegmentDto(s.Sequence, s.Key, s.Label, s.Text))
            .ToListAsync(cancellationToken);

        var hasMore = segments.Count > request.Size;
        if (hasMore)
        {
            segments.RemoveAt(segments.Count - 1);
        }

        var work = await db.Works.AsNoTracking().SingleAsync(w => w.Id == row.TextVersion.WorkId, cancellationToken);
        var publication = await db.Publications.AsNoTracking()
            .Where(p => p.Id == row.TextVersion.PublicationId)
            .Select(p => p.TitleAsPublished)
            .SingleAsync(cancellationToken);
        var isDemonstration = await db.Datasets.AnyAsync(
            d => d.Id == row.DatasetVersion.DatasetId && d.Kind == Domain.Sources.DatasetKind.Demonstration, cancellationToken);

        return new ReaderPageDto(
            row.TextVersion.Key,
            row.TextVersion.Kind.ToString(),
            row.TextVersion.Language.Value,
            ReadableTextVersions.ChooseTitle(work, lang),
            publication,
            isDemonstration,
            division,
            divisionCount,
            segments,
            request.After,
            request.Size,
            hasMore,
            hasMore ? segments[^1].Sequence : null);
    }
}
