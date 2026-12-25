namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>A request that only reads state (the read side of CQRS).</summary>
public interface IQuery<TResponse> : IRequest<TResponse>;
