using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Library.Queries;

namespace ReligionTexts.Api.Endpoints;

/// <summary>
/// Read-only catalogue API: traditions, the works listed under them and single works (M07-A), collections (M07-B) and
/// reference schemes (M07-C; the locators of a text version are under its own route).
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

        app.MapGroup("/api/works").WithTags("Works")
            .MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
                mediator.Send(new GetWork(key, lang), ct));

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
