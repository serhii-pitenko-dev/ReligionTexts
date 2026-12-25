using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ReligiousTexts.Infrastructure;
using ReligiousTexts.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace ReligiousTexts.IntegrationTests;

/// <summary>
/// The tests' own PostgreSQL container, never the Compose database: a new password, a free port on the loopback address
/// and data in memory only. Without Docker the start fails, and so does every test.
/// </summary>
[TestClass]
public static partial class PostgresServer
{
    private const string MigratedTemplate = "migrated_template";

    private static PostgreSqlContainer? _container;

    private static PostgreSqlContainer Container =>
        _container ?? throw new InvalidOperationException("The PostgreSQL container is not running.");

    [AssemblyInitialize]
    public static async Task StartAsync(TestContext context)
    {
        _container = new PostgreSqlBuilder(ProjectImage())
            .WithPassword($"pw-{Guid.NewGuid():N}")
            .WithTmpfsMount("/var/lib/postgresql")
            .WithCreateParameterModifier(parameters =>
            {
                foreach (var binding in parameters.HostConfig!.PortBindings.Values.SelectMany(bindings => bindings))
                {
                    binding.HostIP = "127.0.0.1";
                }
            })
            .Build();
        try
        {
            await _container.StartAsync(context.CancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new InvalidOperationException(
                "The PostgreSQL container of the integration tests did not start. They need a running Docker.", exception);
        }

        await ExecuteAsync(ServerConnection, $"CREATE DATABASE {MigratedTemplate}", context.CancellationToken);
        await using (var services = Services(ConnectionTo(MigratedTemplate)))
        await using (var scope = services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync(context.CancellationToken);
        }
    }

    [AssemblyCleanup]
    public static async Task StopAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    public static async Task<string> CreateEmptyDatabaseAsync(CancellationToken cancellationToken) =>
        await CreateDatabaseAsync("template1", cancellationToken);

    /// <summary>Creates a database with every migration applied and returns its connection string.</summary>
    public static async Task<string> CreateMigratedDatabaseAsync(CancellationToken cancellationToken) =>
        await CreateDatabaseAsync(MigratedTemplate, cancellationToken);

    /// <summary>The application's own registration, so the tests use the DbContext as the API configures it.</summary>
    public static ServiceProvider Services(string connectionString)
    {
        const string unused = "not used by these tests";
        return new ServiceCollection()
            .AddLogging()
            .AddInfrastructure(new InfrastructureOptions(
                connectionString, null, unused, unused, unused, unused, unused, unused, unused, unused, unused, unused, unused))
            .BuildServiceProvider();
    }

    public static async Task ExecuteAsync(string connectionString, string sql, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public static async Task<string?> ScalarAsync(string connectionString, string sql, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        return (await command.ExecuteScalarAsync(cancellationToken))?.ToString();
    }

    private static string ServerConnection => ConnectionTo("postgres");

    // Without a pool no idle connection stays in the template, which PostgreSQL would then refuse to copy.
    private static string ConnectionTo(string database) =>
        new NpgsqlConnectionStringBuilder(Container.GetConnectionString()) { Database = database, Pooling = false }.ConnectionString;

    private static async Task<string> CreateDatabaseAsync(string template, CancellationToken cancellationToken)
    {
        var name = $"test_{Guid.NewGuid():N}";
        await ExecuteAsync(ServerConnection, $"CREATE DATABASE {name} TEMPLATE {template}", cancellationToken);
        return ConnectionTo(name);
    }

    /// <summary>The image with its digest from the project's Compose file; nothing else is read from there.</summary>
    private static string ProjectImage()
    {
        var file = typeof(PostgresServer).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "ComposeFile").Value!;
        var images = PostgresImage().Matches(File.ReadAllText(file));
        return images.Count == 1
            ? images[0].Groups[1].Value
            : throw new InvalidOperationException($"Expected one postgres image with a digest in {file}, found {images.Count}.");
    }

    [GeneratedRegex(@"^\s*image:\s*(postgres:\S+@sha256:[0-9a-f]{64})\s*$", RegexOptions.Multiline)]
    private static partial Regex PostgresImage();
}
