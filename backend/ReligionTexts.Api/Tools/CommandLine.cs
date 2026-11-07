using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ReligionTexts.Application.Common.Exceptions;
using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Ingestion;
using ReligionTexts.Application.Ingestion.Commands;
using ReligionTexts.Application.Sources.Commands;
using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Sources;
using ReligionTexts.Infrastructure.Persistence;

namespace ReligionTexts.Api.Tools;

/// <summary>
/// The local administration commands of the backend image (D-092, R-36). They run in a one-off process with the same
/// configuration as the API and are never reachable over HTTP.
/// </summary>
internal static class CommandLine
{
    private static readonly string[] Verbs = ["migrate", "acquire", "import", "rights", "probe", "help"];

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public static bool IsVerb(string[] args) => args.Length > 0 && Verbs.Contains(args[0], StringComparer.Ordinal);

    /// <summary>
    /// <c>probe</c> needs no database or configuration, so it runs before the host is built. It is the container's
    /// health check: the runtime image has no curl.
    /// </summary>
    public static async Task<int?> TryRunWithoutHostAsync(string[] args)
    {
        switch (args)
        {
            case ["probe", ..]:
            {
                var url = args.Length > 1 ? args[1] : "http://127.0.0.1:8080/health/live";
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                try
                {
                    using var response = await http.GetAsync(url);
                    return response.IsSuccessStatusCode ? 0 : 1;
                }
                catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
                {
                    return 1;
                }
            }

            case ["help", ..]:
                Console.Out.WriteLine(Usage);
                return 0;
            default:
                return null;
        }
    }

    public static async Task<int> RunAsync(IServiceProvider services, string[] args)
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancellation.Cancel();
        };

        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        try
        {
            switch (args)
            {
                case ["migrate"]:
                    return await MigrateAsync(provider.GetRequiredService<AppDbContext>(), cancellation.Token);
                case ["acquire", var source]:
                    return Print(await provider.GetRequiredService<IMediator>().Send(new AcquireSourcePackage(source), cancellation.Token));
                case ["import", var profile]:
                    return Print(await provider.GetRequiredService<IMediator>().Send(new ImportTextVersion(profile), cancellation.Token));
                case ["rights", "revoke", var dataset, var use, "--reason", var reason]:
                    if (!Enum.TryParse<UsageType>(use, ignoreCase: false, out var usage) || !Enum.IsDefined(usage) || int.TryParse(use, out _))
                    {
                        return UsageError($"'{use}' is not a use. Uses: {string.Join(", ", Enum.GetNames<UsageType>())}.");
                    }

                    var revoked = await provider.GetRequiredService<IMediator>()
                        .Send(new RevokeUsageAuthorization(dataset, usage, reason), cancellation.Token);
                    return Print(new
                    {
                        revoked.DatasetKey,
                        Verdicts = revoked.Verdicts.Select(v => new { v.Use, v.Allowed, v.Reason }),
                    });
                default:
                    return UsageError($"Unknown command: {string.Join(' ', args)}");
            }
        }
        catch (Exception exception) when (exception is NotFoundException or DomainRuleException or DomainInvariantException
            or SourceFormatException or OperationCanceledException)
        {
            await Console.Error.WriteLineAsync($"{exception.GetType().Name}: {exception.Message}");
            return 1;
        }
        catch (Exception exception)
        {
            // Unexpected failures, such as the database rejecting a write, are reported in full and fail the command.
            await Console.Error.WriteLineAsync($"Failed unexpectedly: {exception}");
            return 1;
        }
    }

    private static async Task<int> MigrateAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        var pending = await MigrationStatus.GetPendingAsync(db, cancellationToken);
        if (pending.Count == 0)
        {
            Console.Out.WriteLine("No pending migrations; the database is up to date.");
            return 0;
        }

        Console.Out.WriteLine($"Applying {pending.Count} migration(s): {string.Join(", ", pending)}");
        await db.Database.MigrateAsync(cancellationToken);
        var applied = await db.Database.GetAppliedMigrationsAsync(cancellationToken);
        Console.Out.WriteLine($"Applied. The database now has: {string.Join(", ", applied)}");
        return 0;
    }

    private static int Print<T>(T result)
    {
        Console.Out.WriteLine(JsonSerializer.Serialize(result, Json));
        return 0;
    }

    private static int UsageError(string message)
    {
        Console.Error.WriteLine(message);
        Console.Error.WriteLine(Usage);
        return 2;
    }

    private const string Usage = """
        Usage (local administration only; never exposed over HTTP):
          migrate                                        apply pending EF Core migrations
          acquire <source>                               register a curated source and download its package (e.g. ebible-russyn)
          import <profile>                               import and publish one work (e.g. ebible-russyn-john); repeatable
          rights revoke <dataset> <use> --reason <text>  revoke an owner authorization (e.g. PrivateReading)
          probe [url]                                    exit 0 when the URL answers 2xx (container health check)
          help                                           show this text
        """;
}
