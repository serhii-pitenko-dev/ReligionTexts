using Microsoft.Extensions.DependencyInjection;
using ReligionTexts.Application.Common.Mediator;

namespace ReligionTexts.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the Application layer: the custom Mediator and every request handler in this assembly (scoped).
    /// Throws at startup if a request type has no handler or more than one.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(typeof(DependencyInjection).Assembly);

        return services;
    }
}
