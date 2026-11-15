using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ReligionTexts.Api.Configuration;
using ReligionTexts.Api.Diagnostics;
using ReligionTexts.Application.Common.Exceptions;
using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Corpus.Commands;
using ReligionTexts.Application.Ingestion;
using ReligionTexts.Application.Ingestion.Commands;
using ReligionTexts.Application.Library.Commands;
using ReligionTexts.Application.Library.Curation;
using ReligionTexts.Application.Sources.Commands;
using ReligionTexts.Application.Sources.Curation;
using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Sources;
using ReligionTexts.Infrastructure.Persistence;

namespace ReligionTexts.Api.Tools;

/// <summary>
/// The local administration commands of the backend image (D-092, R-36). They run in a one-off process with the same
/// configuration as the API and are never reachable over HTTP. A command's result is its standard output; its log
/// entries go to standard error (Program.cs).
/// </summary>
internal static partial class CommandLine
{
    private static readonly string[] Verbs = ["migrate", "acquire", "import", "catalogue", "bibliography", "dating", "editorial", "rights", "probe", "help"];

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public static bool IsVerb(string[] args) => args.Length > 0 && Verbs.Contains(args[0], StringComparer.Ordinal);

    /// <summary>
    /// What needs no host runs here, before any configuration is read: <c>probe</c> and <c>help</c>, and the usage error
    /// (exit 2) of a malformed command line, so that usage errors never depend on configuration. <c>probe</c> is the
    /// container's health check: the runtime image has no curl.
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
                return IsVerb(args) && UsageProblem(args) is { } problem ? UsageError(problem) : null;
        }
    }

    /// <summary>How a well-formed command uses the original-file store, for <see cref="StartupConfiguration"/>.</summary>
    public static SourceFilesUse SourceFilesUseOf(string[] args) => args switch
    {
        ["acquire", _] => SourceFilesUse.Write,
        ["import", _] => SourceFilesUse.Read,
        _ => SourceFilesUse.None,
    };

    // The command lines that RunAsync accepts. Only the verb (one of Verbs) is echoed, never another argument: the
    // commands read no configuration from their arguments, so a setting typed there by mistake, which may hold a
    // password, ends up here. A wrong use is reported by the argument's name and the fixed list of uses.
    private static string? UsageProblem(string[] args) => args switch
    {
        ["migrate"] or ["acquire", _] or ["import", _] or ["catalogue", "traditions" or "associations" or "collections" or "schemes" or "locators"]
            or ["bibliography", "record"] or ["dating", "record" or "publications"] or ["editorial", "record"] => null,
        ["rights", "revoke", _, var use, "--reason", _] => TryParseUse(use, out _)
            ? null
            : $"The <use> argument of 'rights revoke' is not a supported use. Uses: {string.Join(", ", Enum.GetNames<UsageType>())}.",
        _ => $"Unknown command or wrong arguments for '{args[0]}'.",
    };

    private static bool TryParseUse(string use, out UsageType usage) =>
        Enum.TryParse(use, ignoreCase: false, out usage) && Enum.IsDefined(usage) && !int.TryParse(use, out _);

    public static async Task<int> RunAsync(IServiceProvider services, string[] args)
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancellation.Cancel();
        };

        // Every log entry of this run, EF Core's included, carries the fixed command name and a generated execution ID
        // (INF-11). The arguments are never logged: they hold keys and free text typed by the operator.
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(CommandLine).FullName!);
        var command = CommandName(args);
        var executionId = Guid.NewGuid().ToString("N");
        using var logScope = CommandScope(logger, command, executionId);
        var started = Stopwatch.GetTimestamp();
        CommandStarted(logger, command);

        int exitCode;
        try
        {
            await using var scope = services.CreateAsyncScope();
            exitCode = await ExecuteAsync(scope.ServiceProvider, args, cancellation.Token);
        }
        catch (Exception exception) when (exception is NotFoundException or DomainRuleException or DomainInvariantException
            or SourceFormatException or CuratedSourceRecordsException or CuratedCatalogueRecordsException or OperationCanceledException)
        {
            // Known failures keep their controlled messages; the log entry names only the exception type.
            await Console.Error.WriteLineAsync($"{exception.GetType().Name}: {exception.Message}");
            CommandFailed(logger, command, 1, ElapsedMilliseconds(started), ExceptionSummary.TypeName(exception));
            return 1;
        }
        catch (Exception exception)
        {
            // Unexpected failures, such as an unreachable database: the messages and stack trace of the exception and its
            // inner exceptions may hold database details, so the report and the log entry name only the exception types,
            // outermost first, and the PostgreSQL error code (SQLSTATE) if there is one (ExceptionSummary).
            var types = ExceptionSummary.TypeChain(exception);
            var sqlState = ExceptionSummary.SqlState(exception);
            await Console.Error.WriteLineAsync($"Failed unexpectedly: {types}" +
                (sqlState is null ? "" : $" (SQLSTATE {sqlState})") +
                $". Execution ID {executionId}; this run's log entries carry it as ExecutionId. " +
                "The exception messages and stack trace are not shown.");
            CommandFailedUnexpectedly(logger, command, 1, ElapsedMilliseconds(started), types, sqlState);
            return 1;
        }

        CommandCompleted(logger, command, exitCode, ElapsedMilliseconds(started));
        return exitCode;
    }

    private static async Task<int> ExecuteAsync(IServiceProvider provider, string[] args, CancellationToken cancellationToken)
    {
        switch (args)
        {
            case ["migrate"]:
                return await MigrateAsync(provider.GetRequiredService<AppDbContext>(), cancellationToken);
            case ["acquire", var source]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new AcquireSourcePackage(source), cancellationToken));
            case ["import", var profile]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new ImportTextVersion(profile), cancellationToken));
            case ["catalogue", "traditions"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedTraditions(), cancellationToken));
            case ["catalogue", "associations"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedWorkAssociations(), cancellationToken));
            case ["catalogue", "collections"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedCollections(), cancellationToken));
            case ["catalogue", "schemes"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedReferenceSchemes(), cancellationToken));
            case ["catalogue", "locators"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordSegmentLocators(), cancellationToken));
            case ["bibliography", "record"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedBibliography(), cancellationToken));
            case ["dating", "publications"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedPublicationDates(), cancellationToken));
            case ["dating", "record"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedDatings(), cancellationToken));
            case ["editorial", "record"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedEditorialTexts(), cancellationToken));
            case ["rights", "revoke", var dataset, var use, "--reason", var reason] when TryParseUse(use, out var usage):
                var revoked = await provider.GetRequiredService<IMediator>()
                    .Send(new RevokeUsageAuthorization(dataset, usage, reason), cancellationToken);
                return Print(new
                {
                    revoked.DatasetKey,
                    Verdicts = revoked.Verdicts.Select(v => new { v.Use, v.Allowed, v.Reason }),
                });
            default:
                // TryRunWithoutHostAsync has already refused malformed command lines.
                return UsageError(UsageProblem(args) ?? $"Unknown command or wrong arguments for '{args[0]}'.");
        }
    }

    // The fixed name of a well-formed command line, for the log; never an argument value.
    private static string CommandName(string[] args) => args switch
    {
        ["migrate"] => "migrate",
        ["acquire", _] => "acquire",
        ["import", _] => "import",
        ["catalogue", "traditions"] => "catalogue traditions",
        ["catalogue", "associations"] => "catalogue associations",
        ["catalogue", "collections"] => "catalogue collections",
        ["catalogue", "schemes"] => "catalogue schemes",
        ["catalogue", "locators"] => "catalogue locators",
        ["bibliography", "record"] => "bibliography record",
        ["dating", "record"] => "dating record",
        ["dating", "publications"] => "dating publications",
        ["editorial", "record"] => "editorial record",
        ["rights", "revoke", ..] => "rights revoke",
        _ => "(unknown)",
    };

    private static double ElapsedMilliseconds(long started) => Math.Round(Stopwatch.GetElapsedTime(started).TotalMilliseconds, 3);

    private static readonly Func<ILogger, string, string, IDisposable?> CommandScope =
        LoggerMessage.DefineScope<string, string>("Command {Command}, execution {ExecutionId}");

    [LoggerMessage(EventId = 10, EventName = "CommandStarted", Level = LogLevel.Information,
        Message = "Command {Command} started")]
    private static partial void CommandStarted(ILogger logger, string command);

    [LoggerMessage(EventId = 11, EventName = "CommandCompleted", Level = LogLevel.Information,
        Message = "Command {Command} completed with exit code {ExitCode} in {ElapsedMilliseconds} ms")]
    private static partial void CommandCompleted(ILogger logger, string command, int exitCode, double elapsedMilliseconds);

    [LoggerMessage(EventId = 12, EventName = "CommandFailed", Level = LogLevel.Warning,
        Message = "Command {Command} failed with exit code {ExitCode} in {ElapsedMilliseconds} ms: {ErrorType}")]
    private static partial void CommandFailed(ILogger logger, string command, int exitCode, double elapsedMilliseconds,
        string errorType);

    [LoggerMessage(EventId = 13, EventName = "CommandFailedUnexpectedly", Level = LogLevel.Error,
        Message = "Command {Command} failed unexpectedly with exit code {ExitCode} in {ElapsedMilliseconds} ms: " +
            "{ExceptionTypes}; SQLSTATE {SqlState}")]
    private static partial void CommandFailedUnexpectedly(ILogger logger, string command, int exitCode,
        double elapsedMilliseconds, string exceptionTypes, string? sqlState);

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
          catalogue traditions                           record the curated traditions and their names; needs no work; repeatable
          catalogue associations                         record the curated work-tradition associations; every work must exist; repeatable
          catalogue collections                          record the curated collections and their ordered members; every work must exist; repeatable
          catalogue schemes                              record the curated reference schemes and the works' canonical schemes; every work must exist; repeatable
          catalogue locators                             derive and record segment locators of published revisions (after schemes); repeatable
          bibliography record                            record the curated bibliographic references; never overwrites a recorded one; repeatable
          dating record                                  record the curated dating hypotheses of works; every work and cited reference must exist; never overwrites; repeatable
          dating publications                            record the curated date claims of publications (translation, publication, revision dates); every publication, evidence dataset and cited reference must exist; never overwrites; repeatable
          editorial record                               record the curated editorial texts of traditions (drafts, or reviewed with evidence); never rewrites a recorded text; repeatable
          rights revoke <dataset> <use> --reason <text>  revoke an owner authorization (e.g. PrivateReading)
          probe [url]                                    exit 0 when the URL answers 2xx (container health check)
          help                                           show this text
        """;
}
