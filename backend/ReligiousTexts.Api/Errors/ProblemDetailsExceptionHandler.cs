using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Api.Errors;

/// <summary>
/// Maps the Application and Domain exceptions to Problem Details (M04 blueprint §7, §12.1): invalid input 400, not
/// found 404, broken domain rules or invariants 422. <see cref="ArgumentException"/> and
/// <see cref="InvalidOperationException"/> are programming errors and stay 500 without details
/// (<see cref="UnexpectedExceptionHandler"/>).
/// </summary>
internal sealed class ProblemDetailsExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            RequestValidationException validation => new ValidationProblemDetails(
                validation.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more request parameters are invalid.",
            },
            BadHttpRequestException badRequest => new ProblemDetails
            {
                Status = badRequest.StatusCode,
                Title = "The request is malformed.",
                Detail = badRequest.Message,
            },
            NotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found.",
                Detail = notFound.Message,
            },
            DomainRuleException or DomainInvariantException => new ProblemDetails
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "The request breaks a domain rule.",
                Detail = exception.Message,
            },
            _ => null,
        };

        if (problem is null)
        {
            return false;
        }

        // The status stands even when no Problem Details writer accepts the request (an Accept header without JSON): the
        // response is then empty. Returning false would pass a known error on as an unexpected one.
        httpContext.Response.StatusCode = problem.Status!.Value;
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
        return true;
    }
}
