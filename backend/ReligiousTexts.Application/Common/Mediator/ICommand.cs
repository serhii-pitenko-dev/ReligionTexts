namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>A request that changes state (the write side of CQRS).</summary>
public interface ICommand<TResponse> : IRequest<TResponse>;
