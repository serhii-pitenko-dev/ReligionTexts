using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace ReligiousTexts.Application.Common.Mediator;

internal static class MediatorRegistration
{
    /// <summary>
    /// Registers the scoped <see cref="IMediator"/> and every concrete request handler in <paramref name="assembly"/> as scoped.
    /// Fails fast at startup unless each concrete request type in the assembly has exactly one handler.
    /// Open generic handlers and requests are not supported and are ignored.
    /// </summary>
    public static IServiceCollection AddMediator(this IServiceCollection services, Assembly assembly)
    {
        services.AddScoped<IMediator, Mediator>();

        var concreteTypes = assembly.GetTypes()
            .Where(type => !type.IsAbstract && !type.IsInterface && !type.IsGenericTypeDefinition)
            .ToList();

        foreach (var handlerType in concreteTypes)
        {
            foreach (var handlerInterface in ClosedInterfaces(handlerType, typeof(IRequestHandler<,>)))
            {
                var existing = FindRegistration(services, handlerInterface);
                if (existing is not null)
                {
                    throw new InvalidOperationException(
                        $"Request '{handlerInterface.GenericTypeArguments[0].FullName}' has more than one handler: " +
                        $"'{existing.ImplementationType?.FullName ?? "a factory or instance registration"}' and '{handlerType.FullName}'. " +
                        "Each request must have exactly one handler.");
                }

                services.AddScoped(handlerInterface, handlerType);
            }
        }

        foreach (var requestType in concreteTypes)
        {
            foreach (var requestInterface in ClosedInterfaces(requestType, typeof(IRequest<>)))
            {
                var responseType = requestInterface.GenericTypeArguments[0];
                var handlerInterface = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
                if (FindRegistration(services, handlerInterface) is null)
                {
                    throw new InvalidOperationException(
                        $"Request '{requestType.FullName}' has no handler. " +
                        $"Add a class that implements IRequestHandler<{requestType.Name}, {responseType.Name}>.");
                }
            }
        }

        return services;
    }

    private static IEnumerable<Type> ClosedInterfaces(Type type, Type genericInterface) =>
        type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == genericInterface);

    private static ServiceDescriptor? FindRegistration(IServiceCollection services, Type serviceType) =>
        services.FirstOrDefault(d => !d.IsKeyedService && d.ServiceType == serviceType);
}
