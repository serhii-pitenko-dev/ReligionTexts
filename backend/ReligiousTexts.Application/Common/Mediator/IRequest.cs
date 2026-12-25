namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>A use-case request that the <see cref="IMediator"/> sends to exactly one handler.</summary>
/// <typeparam name="TResponse">The type the handler returns.</typeparam>
public interface IRequest<TResponse>;
