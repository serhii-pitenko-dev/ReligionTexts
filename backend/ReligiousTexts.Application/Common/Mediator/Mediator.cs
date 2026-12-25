using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace ReligiousTexts.Application.Common.Mediator;

/// <summary>
/// Sends each request to its one handler, resolved from the current DI scope.
/// Registered as scoped by <c>AddApplication()</c>: resolve it from an HTTP request scope, or create a scope
/// first in command-line verbs and jobs. It never creates scopes itself.
/// </summary>
internal sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return RequestInvoker<TResponse>.For(request.GetType()).Invoke(request, serviceProvider, cancellationToken);
    }

    // One invoker per request type, created by reflection on first use and cached. Later calls are a
    // dictionary lookup and an ordinary virtual call, so handler exceptions reach the caller unwrapped.
    // Invokers are stateless; services always come from the caller's scope.
    private abstract class RequestInvoker<TResponse>
    {
        private static readonly ConcurrentDictionary<Type, RequestInvoker<TResponse>> Cache = new();

        public static RequestInvoker<TResponse> For(Type requestType) =>
            Cache.GetOrAdd(requestType, static type => (RequestInvoker<TResponse>)Activator.CreateInstance(
                typeof(RequestInvoker<,>).MakeGenericType(type, typeof(TResponse)))!);

        public abstract Task<TResponse> Invoke(
            IRequest<TResponse> request, IServiceProvider services, CancellationToken cancellationToken);
    }

    private sealed class RequestInvoker<TRequest, TResponse> : RequestInvoker<TResponse>
        where TRequest : IRequest<TResponse>
    {
        public override Task<TResponse> Invoke(
            IRequest<TResponse> request, IServiceProvider services, CancellationToken cancellationToken)
        {
            var handlers = services.GetServices<IRequestHandler<TRequest, TResponse>>().ToArray();

            return handlers.Length switch
            {
                1 => handlers[0].Handle((TRequest)request, cancellationToken),
                0 => throw new InvalidOperationException(
                    $"No handler is registered for request '{typeof(TRequest).FullName}'. " +
                    "Request handlers in the ReligiousTexts.Application assembly are registered by AddApplication()."),
                _ => throw new InvalidOperationException(
                    $"Request '{typeof(TRequest).FullName}' has {handlers.Length} registered handlers " +
                    $"({string.Join(", ", handlers.Select(h => h.GetType().FullName))}). Each request must have exactly one handler."),
            };
        }
    }
}
