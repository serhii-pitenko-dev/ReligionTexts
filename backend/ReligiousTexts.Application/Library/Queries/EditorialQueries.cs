using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>
/// The reviewed description of one tradition for a UI language (M07-F). An unknown tradition answers 404, as
/// <c>GetTradition</c>. A tradition without a reviewed description answers with <c>available: false</c>; drafts are never
/// read by this query.
/// </summary>
public sealed record GetTraditionDescription(string Key, string? Lang) : IQuery<TraditionDescriptionDto>;

internal sealed class GetTraditionDescriptionHandler(IAppDbContext db) : IRequestHandler<GetTraditionDescription, TraditionDescriptionDto>
{
    private const string English = "en";

    public async Task<TraditionDescriptionDto> Handle(GetTraditionDescription request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "tradition");
        var tradition = await db.Traditions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Tradition '{key}' does not exist.");

        // The approval rule in the database query: drafts are never loaded by a read endpoint.
        var reviewed = await db.EditorialTexts.AsNoTracking()
            .Where(t => t.TraditionId == tradition.Id && t.State == EditorialTextState.Reviewed)
            .ToListAsync(cancellationToken);
        var name = LocalizedValues.Choose(tradition.Names, lang);
        var chosen = Choose(reviewed, lang);
        if (chosen is null)
        {
            return new TraditionDescriptionDto(tradition.Key, name, false, null);
        }

        if (chosen.State != EditorialTextState.Reviewed || chosen.Review is not { } review)
        {
            // The query filters in the database; this guards the mapping itself against a future caller that does not.
            throw new InvalidOperationException("An editorial text that is not reviewed reached the read contract.");
        }

        var citations = await CitationValues.ToDtosAsync(db, chosen.Citations.OrderBy(c => c.Position).ToList(), cancellationToken);
        return new TraditionDescriptionDto(
            tradition.Key,
            name,
            true,
            new EditorialTextDto(
                chosen.Key,
                chosen.Revision,
                chosen.Language.Value,
                !string.Equals(chosen.Language.Value, lang ?? English, StringComparison.Ordinal),
                chosen.Body,
                chosen.Origin.ToString(),
                chosen.AiAssisted,
                chosen.Basis,
                new EditorialReviewDto(
                    chosen.State.ToString(),
                    review.Reviewer,
                    review.ReviewedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    review.ApprovalReference),
                citations));
    }

    /// <summary>
    /// The language order of other localized metadata (L10N-09, <c>LocalizedValues</c>): the requested language, then
    /// English, then the first language by tag (ordinal). Within the language, the highest revision. Deterministic.
    /// </summary>
    private static EditorialText? Choose(IReadOnlyList<EditorialText> reviewed, string? lang)
    {
        EditorialText? Latest(string language) => reviewed
            .Where(t => string.Equals(t.Language.Value, language, StringComparison.Ordinal))
            .OrderByDescending(t => t.Revision)
            .FirstOrDefault();

        return (lang is null ? null : Latest(lang))
            ?? Latest(English)
            ?? reviewed.OrderBy(t => t.Language.Value, StringComparer.Ordinal).ThenByDescending(t => t.Revision).FirstOrDefault();
    }
}
