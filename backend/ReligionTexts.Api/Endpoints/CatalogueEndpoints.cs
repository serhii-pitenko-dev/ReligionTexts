using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Library.Queries;

namespace ReligionTexts.Api.Endpoints;

/// <summary>
/// Read-only catalogue API (M07-A): traditions, the works listed under them and single works. The catalogue is recorded
/// by the local <c>catalogue</c> command; there are no write endpoints. <c>GET /api/works</c> (a works list) does not
/// exist yet and answers 404 through the API fallback.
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

        return app;
    }
}
