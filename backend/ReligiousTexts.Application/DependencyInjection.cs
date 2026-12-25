using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Application.Library.Commands;

namespace ReligiousTexts.Application;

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

        // Durable import jobs (M08, R-37). The options can be replaced by the host (configuration ImportJobs:*).
        services.TryAddSingleton(ImportJobOptions.Default);
        services.AddSingleton<SourceAdapters>();
        services.AddSingleton<ImportJobProcessor>();
        services.AddScoped<ImportAttempt>();
        services.AddScoped<ImportJobQueue>();
        services.AddScoped<PublicationLocators>();

        return services;
    }
}
