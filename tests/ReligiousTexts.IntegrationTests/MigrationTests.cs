using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReligiousTexts.Infrastructure.Persistence;

namespace ReligiousTexts.IntegrationTests;

/// <summary>Risk: a migration that works only on a database that already has data or objects from elsewhere.</summary>
[TestClass]
public sealed class MigrationTests
{
    public required TestContext TestContext { get; init; }

    [TestMethod]
    public async Task AllMigrationsApplyToAnEmptyDatabase()
    {
        var cancellationToken = TestContext.CancellationToken;
        var connectionString = await PostgresServer.CreateEmptyDatabaseAsync(cancellationToken);
        await using var services = PostgresServer.Services(connectionString);
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;
        var known = database.GetMigrations().ToArray();
        Assert.IsNotEmpty(known);
        CollectionAssert.AreEqual(known, (await database.GetPendingMigrationsAsync(cancellationToken)).ToArray());

        await database.MigrateAsync(cancellationToken);

        Assert.IsEmpty(await database.GetPendingMigrationsAsync(cancellationToken));
        CollectionAssert.AreEqual(known, (await database.GetAppliedMigrationsAsync(cancellationToken)).ToArray());
        Assert.IsFalse(database.HasPendingModelChanges(), "The model has changes that no migration contains.");
    }
}
