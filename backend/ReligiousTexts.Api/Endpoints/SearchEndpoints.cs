using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Search.Queries;

namespace ReligiousTexts.Api.Endpoints;

/// <summary>
/// Read-only search API (M10). <c>GET /api/search/reference</c> reads a passage reference against the works' reference
/// schemes and the recorded locators of readable versions (SRCH-01); it needs reading rights only and reads no text.
/// <c>GET /api/search/text</c> finds exact text (<c>mode=exact</c>, SRCH-02), a phrase (<c>mode=phrase</c>, SRCH-03) or every
/// word of a query in any grammatical form, ranked by relevance (<c>mode=fulltext</c>, SRCH-04; <c>fold</c> does not apply
/// to it), only in text versions whose dataset allows both reading and <c>LexicalIndexing</c>; otherwise it answers
/// <c>Unavailable</c> without searching. Search data is built by the local <c>search index</c> command; there are no write
/// endpoints. Both take, additively (SRCH-08, SRCH-10): <c>languages</c> (content language tags separated by commas, or
/// <c>all</c>; absent = all), and <c>tradition</c> or <c>work</c> (a key; absent = the whole library). Text search also
/// takes <c>prefer</c>, the preferred content language that ranks results (SRCH-07); it never filters. <c>lang</c> stays
/// the UI language of the metadata.
/// </summary>
internal static class SearchEndpoints
{
    public static IEndpointRouteBuilder MapSearchEndpoints(this IEndpointRouteBuilder app)
    {
        var search = app.MapGroup("/api/search").WithTags("Search");

        search.MapGet("/reference", (string? q, string? lang, string? languages, string? tradition, string? work, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new SearchReference(q, lang, languages, tradition, work), ct));

        search.MapGet("/text", (
                string? q, string? mode, bool? fold, int? page, int? size, string? lang, string? languages, string? prefer, string? tradition,
                string? work, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new SearchText(q, mode, fold ?? false, page, size, lang, languages, prefer, tradition, work), ct));

        return app;
    }
}
