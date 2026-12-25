using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Corpus.Queries;

/// <summary>
/// Every stored character count of a readable text version's published revision (D-096, LIB-14: counts for a version are
/// available on request), by reading layer, method and method version. 404 when the version is not readable, as for its text.
/// </summary>
public sealed record GetCharacterCounts(string Key) : IQuery<TextVersionCharacterCountsDto>;

internal sealed class GetCharacterCountsHandler(IAppDbContext db) : IRequestHandler<GetCharacterCounts, TextVersionCharacterCountsDto>
{
    public async Task<TextVersionCharacterCountsDto> Handle(GetCharacterCounts request, CancellationToken cancellationToken)
    {
        var readable = await ReadableTextVersions.GetAsync(db, request.Key, cancellationToken);
        var revisionId = readable.Revision.Id;
        var counts = await db.RevisionCharacterCounts.AsNoTracking()
            .Where(c => c.RevisionId == revisionId)
            .OrderBy(c => c.ReadingLayer).ThenBy(c => c.Method).ThenBy(c => c.MethodVersion)
            .Select(c => new CharacterCountDto(c.RevisionId, c.ReadingLayer, c.Method, c.MethodVersion, c.CharacterCount, c.SegmentCount, c.ComputedAt))
            .ToListAsync(cancellationToken);
        return new TextVersionCharacterCountsDto(readable.TextVersion.Key, revisionId, counts);
    }
}
