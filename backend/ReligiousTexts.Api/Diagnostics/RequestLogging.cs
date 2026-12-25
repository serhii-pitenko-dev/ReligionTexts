using System.Diagnostics;

namespace ReligiousTexts.Api.Diagnostics;

/// <summary>
/// Writes one completion entry per HTTP request (INF-11): the method, the matched route template, the status code and
/// the duration. It runs first in the pipeline, so it sees the final status after the exception handler, and it opens
/// the log scope that gives every entry of the request, the framework's included, the field <c>RequestId</c>. That is
/// <see cref="HttpContext.TraceIdentifier"/>, which Problem Details return as <c>traceId</c> (Program.cs).
/// </summary>
/// <remarks>
/// Nothing the client chose is logged: no path or route value, query string, header or body. The route is the template
/// of the endpoint that routing matched, or a fixed classification; an unknown method is logged as <c>OTHER</c>.
/// </remarks>
internal sealed partial class RequestLogging(RequestDelegate next, ILogger<RequestLogging> logger)
{
    private static readonly string[] KnownMethods =
    [
        HttpMethods.Get, HttpMethods.Head, HttpMethods.Post, HttpMethods.Put, HttpMethods.Delete,
        HttpMethods.Patch, HttpMethods.Options, HttpMethods.Trace, HttpMethods.Connect,
    ];

    private static readonly Func<ILogger, string, IDisposable?> RequestScope =
        LoggerMessage.DefineScope<string>("HTTP request {RequestId}");

    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        // WebApplication runs routing before this middleware, so the endpoint is known here. The exception handler clears
        // it when it handles an exception, so it is read before the rest of the pipeline runs.
        var route = RouteOf(context.GetEndpoint());
        using var scope = RequestScope(logger, context.TraceIdentifier);
        var escaped = true;
        try
        {
            await next(context);
            escaped = false;
        }
        finally
        {
            // An exception that escapes the exception handler ends the request with 500 unless the response had started.
            var status = escaped && !context.Response.HasStarted ? StatusCodes.Status500InternalServerError : context.Response.StatusCode;
            RequestCompleted(logger, status >= 500 ? LogLevel.Error : LogLevel.Information, MethodOf(context.Request.Method),
                route, status, Math.Round(Stopwatch.GetElapsedTime(started).TotalMilliseconds, 3));
        }
    }

    internal static string RouteOf(Endpoint? endpoint) => endpoint switch
    {
        RouteEndpoint { RoutePattern.RawText: { } template } => template,
        null => "(unmatched)",
        _ => "(endpoint without a route template)",
    };

    internal static string MethodOf(string method) => KnownMethods.Contains(method, StringComparer.Ordinal) ? method : "OTHER";

    [LoggerMessage(EventId = 1, EventName = "RequestCompleted",
        Message = "HTTP {Method} {Route} responded {StatusCode} in {ElapsedMilliseconds} ms")]
    private static partial void RequestCompleted(ILogger logger, LogLevel level, string method, string route, int statusCode,
        double elapsedMilliseconds);
}
