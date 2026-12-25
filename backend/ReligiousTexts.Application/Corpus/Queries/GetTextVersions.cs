using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Corpus.Queries;

/// <summary>The readable text versions (catalogue), with work titles chosen for the UI language <paramref name="Lang"/>.</summary>
public sealed record GetTextVersions(string? Lang) : IQuery<IReadOnlyList<TextVersionSummaryDto>>;

internal sealed class GetTextVersionsHandler(IAppDbContext db)
    : IRequestHandler<GetTextVersions, IReadOnlyList<TextVersionSummaryDto>>
{
    public async Task<IReadOnlyList<TextVersionSummaryDto>> Handle(GetTextVersions request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var rows = await ReadableTextVersions.Query(db)
            .OrderBy(r => r.TextVersion.Key)
            .Take(200)
            .ToListAsync(cancellationToken);

        return await ReadableTextVersions.SummariesAsync(db, rows, lang, cancellationToken);
    }
}
