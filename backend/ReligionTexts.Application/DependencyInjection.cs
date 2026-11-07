using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ReligionTexts.Application.Common.Mediator;

namespace ReligionTexts.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the Application layer: the custom Mediator and every request handler in this assembly (scoped), and
    /// the system clock (<see cref="TimeProvider"/>) unless another one is registered.
    /// Throws at startup if a request type has no handler or more than one.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(typeof(DependencyInjection).Assembly);
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
