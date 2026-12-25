using Microsoft.Extensions.Diagnostics.HealthChecks;
using ReligiousTexts.Infrastructure.Persistence;

namespace ReligiousTexts.Api.Health;

/// <summary>
/// Ready when the database answers and no migration is pending (D-092, R-36). The API never applies migrations
/// itself; they are applied explicitly with the <c>migrate</c> command.
/// </summary>
internal sealed class DatabaseReadinessCheck(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await db.Database.CanConnectAsync(cancellationToken))
            {
                return HealthCheckResult.Unhealthy("The database is not reachable.");
            }

            var pending = await MigrationStatus.GetPendingAsync(db, cancellationToken);
            return pending.Count == 0
                ? HealthCheckResult.Healthy("The database is reachable and all migrations are applied.")
                : HealthCheckResult.Unhealthy($"{pending.Count} migration(s) pending: {string.Join(", ", pending)}.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return HealthCheckResult.Unhealthy($"The database check failed: {exception.GetType().Name}.");
        }
    }
}
