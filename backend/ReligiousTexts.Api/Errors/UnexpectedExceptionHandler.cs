using Microsoft.AspNetCore.Diagnostics;
using ReligiousTexts.Api.Diagnostics;

namespace ReligiousTexts.Api.Errors;

/// <summary>
/// The last exception handler. Every exception that <see cref="ProblemDetailsExceptionHandler"/> does not map, such as a
/// database failure, becomes a 500 without details, as before. It logs <c>RequestFailedUnexpectedly</c> with the method,
/// the route template, the status, the exception types and the SQLSTATE (<see cref="ExceptionSummary"/>). The entry is
/// written in the request's scope, so it carries the <c>RequestId</c> that the response returns as <c>traceId</c>.
/// </summary>
/// <remarks>
/// The exception is handled by an exception handler service, so the exception handler middleware writes no entry of its
/// own, which would hold the whole exception (the .NET 10 default). The handler returns true even when no Problem Details
/// writer accepts the request (an <c>Accept</c> header without JSON); the response is then an empty 500.
/// </remarks>
internal sealed partial class UnexpectedExceptionHandler(
    IProblemDetailsService problemDetails, ILogger<UnexpectedExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // The middleware has cleared the endpoint; its feature keeps the endpoint that failed.
        var endpoint = httpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint;
        RequestFailedUnexpectedly(logger, RequestLogging.MethodOf(httpContext.Request.Method), RequestLogging.RouteOf(endpoint),
            StatusCodes.Status500InternalServerError, ExceptionSummary.TypeChain(exception), ExceptionSummary.SqlState(exception));

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            AdditionalMetadata = endpoint?.Metadata,
            ProblemDetails = { Status = StatusCodes.Status500InternalServerError },
            Exception = exception,
        });
        return true;
    }

    [LoggerMessage(EventId = 2, EventName = "RequestFailedUnexpectedly", Level = LogLevel.Error,
        Message = "HTTP {Method} {Route} failed unexpectedly with status {StatusCode}: {ExceptionTypes}; SQLSTATE {SqlState}")]
    private static partial void RequestFailedUnexpectedly(ILogger logger, string method, string route, int statusCode,
        string exceptionTypes, string? sqlState);
}
