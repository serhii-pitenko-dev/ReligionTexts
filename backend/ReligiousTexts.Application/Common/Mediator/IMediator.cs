namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>
/// Entry point for use cases from endpoints, command-line verbs and jobs. It is not a message bus:
/// handlers never send other requests (ONION_CQRS_MODULES §4, §6).
/// </summary>
public interface IMediator
{
    /// <summary>Sends the request to its handler. Exceptions thrown by the handler propagate unchanged.</summary>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
