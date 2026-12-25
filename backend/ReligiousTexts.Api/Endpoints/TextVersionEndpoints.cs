using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Application.Library.Queries;
using ReligiousTexts.Application.SimilarPassages.Queries;

namespace ReligiousTexts.Api.Endpoints;

/// <summary>Read-only reader API (R-13). There are no write endpoints; acquisition and import run only as local commands.</summary>
internal static class TextVersionEndpoints
{
    public const int DefaultPageSize = 50;

    public static IEndpointRouteBuilder MapTextVersionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/text-versions").WithTags("Text versions");

        group.MapGet("/", (string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetTextVersions(lang), ct));

        group.MapGet("/{key}", (string key, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetTextVersion(key, lang), ct));

        group.MapGet("/{key}/reader", (string key, int? division, int? after, int? size, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetReaderPage(key, division ?? 1, after ?? 0, size ?? DefaultPageSize, lang), ct));

        // M07-C: the locators of the current revision in a reference scheme (by default the work's canonical scheme).
        group.MapGet("/{key}/locators", (string key, string? scheme, int? division, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetSegmentLocators(key, scheme, division), ct));

        // M08 (D-096, LIB-14): the stored character counts of the published revision, with layer and method.
        group.MapGet("/{key}/character-counts", (string key, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetCharacterCounts(key), ct));

        // M11 (D-122, D-123): the prepared similarity results of one passage, read from the local analysis database; no
        // model runs. Unavailable, not analysed and analysed with or without candidates are told apart.
        group.MapGet("/{key}/similar", (string key, string? segment, string? lang, IMediator mediator, CancellationToken ct) =>
            mediator.Send(new GetSimilarPassages(key, segment, lang), ct));

        return app;
    }
}
