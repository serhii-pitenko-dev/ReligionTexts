namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>Handles one request type. Each request type has exactly one handler, registered as scoped.</summary>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
