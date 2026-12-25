using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Sources.Queries;

namespace ReligiousTexts.Api.Endpoints;

/// <summary>
/// Read-only bibliography API (M07-D): the recorded bibliographic references, each with its metadata exactly as recorded
/// and its verification level. References are recorded by the local <c>bibliography record</c> command; there are no
/// write endpoints, and no URL or identifier given here is ever fetched.
/// </summary>
internal static class SourcesEndpoints
{
    public static IEndpointRouteBuilder MapSourcesEndpoints(this IEndpointRouteBuilder app)
    {
        var bibliography = app.MapGroup("/api/bibliography").WithTags("Bibliography");

        bibliography.MapGet("/", (string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetBibliographicReferences(lang), ct));

        bibliography.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetBibliographicReference(key, lang), ct));

        return app;
    }
}
