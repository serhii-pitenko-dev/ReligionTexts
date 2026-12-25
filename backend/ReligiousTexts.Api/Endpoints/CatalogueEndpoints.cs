using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Library.Queries;
using ReligiousTexts.Application.TextualHistory.Queries;

namespace ReligiousTexts.Api.Endpoints;

/// <summary>
/// Read-only catalogue API: traditions, the works listed under them and single works (M07-A), collections (M07-B) and
/// reference schemes (M07-C; the locators of a text version are under its own route), and the displayable dating
/// hypotheses of works (M07-E; RS claims are filtered out in the query and never served), and the reviewed descriptions
/// of traditions (M07-F; drafts are filtered out in the query and never served).
/// The catalogue is recorded by the local <c>catalogue</c> command; there are no write endpoints. <c>GET /api/works</c>
/// (a works list) does not exist yet and answers 404 through the API fallback.
/// </summary>
internal static class CatalogueEndpoints
{
    public static IEndpointRouteBuilder MapCatalogueEndpoints(this IEndpointRouteBuilder app)
    {
        var traditions = app.MapGroup("/api/traditions").WithTags("Traditions");

        traditions.MapGet("/", (string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetTraditions(lang), ct));

        traditions.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetTradition(key, lang), ct));

        // The reviewed description of a tradition (M07-F): drafts are never served; available: false when none is reviewed.
        traditions.MapGet("/{key}/description", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetTraditionDescription(key, lang), ct));

        var works = app.MapGroup("/api/works").WithTags("Works");

        works.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetWork(key, lang), ct));

        // The displayable dating hypotheses of a work; an undated work answers with an empty list (M07-E).
        // M08 (IMP-10): the reference-based alignment of the work's readable versions, computed on request.
        works.MapGet("/{key}/alignment", (string key, string? scheme, Guid[]? revision, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetReferenceAlignment(key, scheme, revision), ct));

        // M08: a passage of the work in its manuscript witnesses (published transcriptions), with attestation evidence.
        works.MapGet("/{key}/witnesses", (string key, string? from, string? to, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetWitnessPassage(key, from, to), ct));

        // M08 (run 20261120-004): the recorded manuscript witnesses with their sourced holdings and production date claims.
        var witnesses = app.MapGroup("/api/witnesses").WithTags("Witnesses");
        witnesses.MapGet("/", (IMediator mediator, CancellationToken ct) => mediator.Send(new GetWitnessRecords(null), ct));
        witnesses.MapGet("/{key}", (string key, IMediator mediator, CancellationToken ct) => mediator.Send(new GetWitnessRecords(key), ct));

        works.MapGet("/{key}/dates", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetWorkDates(key, lang), ct));

        // One displayable dating hypothesis. There is no list route: GET /api/dating-hypotheses answers 404 through the
        // API fallback, so no unfiltered list exists.
        app.MapGroup("/api/dating-hypotheses").WithTags("Dating hypotheses")
            .MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
                mediator.Send(new GetDatingHypothesis(key, lang), ct));

        var collections = app.MapGroup("/api/collections").WithTags("Collections");

        collections.MapGet("/", (string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetCollections(lang), ct));

        collections.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetCollection(key, lang), ct));

        var schemes = app.MapGroup("/api/reference-schemes").WithTags("Reference schemes");

        schemes.MapGet("/", (string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetReferenceSchemes(lang), ct));

        schemes.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetReferenceScheme(key, lang), ct));

        return app;
    }
}
