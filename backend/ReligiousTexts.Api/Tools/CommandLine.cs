using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Api.Configuration;
using ReligiousTexts.Api.Diagnostics;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Corpus.Commands;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Application.Ingestion.Batch;
using ReligiousTexts.Application.Ingestion.Commands;
using ReligiousTexts.Application.Library.Commands;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Library.Queries;
using ReligiousTexts.Application.Search.Commands;
using ReligiousTexts.Application.Sources.Commands;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Application.TextualHistory.Commands;
using ReligiousTexts.Application.TextualHistory.Queries;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Infrastructure.Persistence;

namespace ReligiousTexts.Api.Tools;

/// <summary>
/// The local administration commands of the backend image (D-092, R-36). They run in a one-off process with the same
/// configuration as the API and are never reachable over HTTP. A command's result is its standard output; its log
/// entries go to standard error (Program.cs).
/// </summary>
internal static partial class CommandLine
{
    private static readonly string[] Verbs = ["migrate", "acquire", "import", "jobs", "batch", "catalogue", "bibliography", "dating", "editorial", "counts", "align", "witnesses", "rights", "search", "probe", "help"];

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
        ["import", "publish" or "reject", ..] => SourceFilesUse.None,
        ["import", "validate", _] or ["import", _] => SourceFilesUse.Read,
        ["jobs", "work", ..] or ["batch", "readiness" or "run"] => SourceFilesUse.Read,
        _ => SourceFilesUse.None,
    };

    // The command lines that RunAsync accepts. Only the verb (one of Verbs) is echoed, never another argument: the
    // commands read no configuration from their arguments, so a setting typed there by mistake, which may hold a
    // password, ends up here. A wrong use is reported by the argument's name and the fixed list of uses.
    private static string? UsageProblem(string[] args) => args switch
    {
        ["import", "publish" or "reject", _, var revision, "--decision", _] when !Guid.TryParse(revision, out _) =>
            "The <revision-id> argument of 'import publish|reject' is not a GUID.",
        ["jobs", "status" or "cancel", var job, ..] when !Guid.TryParse(job, out _) =>
            "The <job-id> argument of 'jobs status|cancel' is not a GUID.",
        ["jobs", "status", _] or ["jobs", "cancel", _, "--reason", _] => null,
        ["migrate"] or ["acquire", _] or ["import", _] or ["catalogue", "traditions" or "associations" or "collections" or "schemes" or "locators" or "reference-names"]
            or ["bibliography", "record"] or ["dating", "record" or "publications"] or ["editorial", "record"]
            or ["import", "validate", _] or ["import", "publish" or "reject", _, _, "--decision", _]
            or ["jobs", "enqueue", _] or ["jobs", "work"] or ["jobs", "work", "--until-stopped"] or ["jobs", "status"]
            or ["batch", "readiness" or "run"] or ["counts", "record"] or ["search", "index"] => null,
        ["align", _, .. var options] => AlignOptions(options, out _, out _),
        ["witnesses", _, "--from", _, "--to", _] or ["witnesses", "record"] or ["witnesses", "show"] or ["witnesses", "show", _] => null,
        ["rights", "record", _] => null,
        ["rights", "revoke", _, var use, "--reason", _] => TryParseUse(use, out _)
            ? null
            : $"The <use> argument of 'rights revoke' is not a supported use. Uses: {string.Join(", ", Enum.GetNames<UsageType>())}.",
        _ => $"Unknown command or wrong arguments for '{args[0]}'.",
    };

    // align <work> [--scheme <key>] [--revision <id>]...: returns the problem, or null when the options are well formed.
    private static string? AlignOptions(string[] options, out string? scheme, out List<Guid> revisions)
    {
        scheme = null;
        revisions = [];
        for (var i = 0; i < options.Length; i += 2)
        {
            if (i + 1 >= options.Length)
            {
                return "An option of 'align' has no value. Use: align <work> [--scheme <key>] [--revision <id>]...";
            }

            switch (options[i])
            {
                case "--scheme" when scheme is null:
                    scheme = options[i + 1];
                    break;
                case "--revision" when Guid.TryParse(options[i + 1], out var revision):
                    revisions.Add(revision);
                    break;
                case "--revision":
                    return "The <id> argument of 'align --revision' is not a GUID.";
                default:
                    return "Unknown or repeated option of 'align'. Use: align <work> [--scheme <key>] [--revision <id>]...";
            }
        }

        return null;
    }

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
            case ["import", "validate", var profile]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new ValidateImportProfile(profile), cancellationToken));
            case ["import", "publish" or "reject", var profile, var revision, "--decision", var decision]:
                return Print(await provider.GetRequiredService<IMediator>().Send(
                    new DecideHeldRevision(profile, Guid.Parse(revision), args[1] == "publish" ? HeldRevisionDecision.Publish : HeldRevisionDecision.Reject, decision),
                    cancellationToken));
            case ["import", var profile]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new ImportTextVersion(profile), cancellationToken));
            case ["jobs", "enqueue", var profile]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new EnqueueImportJob(profile), cancellationToken));
            case ["jobs", "work", ..]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new ProcessImportJobs(UntilIdle: args.Length == 2), cancellationToken));
            case ["jobs", "status"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetImportJobs(null), cancellationToken));
            case ["jobs", "status", var job]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetImportJobs(Guid.Parse(job)), cancellationToken));
            case ["jobs", "cancel", var job, "--reason", var reason]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new CancelImportJob(Guid.Parse(job), reason), cancellationToken));
            case ["batch", "readiness"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetBatchReadiness(), cancellationToken));
            case ["batch", "run"]:
                return await RunBatchAsync(provider.GetRequiredService<IMediator>(), cancellationToken);
            case ["catalogue", "traditions"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedTraditions(), cancellationToken));
            case ["catalogue", "associations"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedWorkAssociations(), cancellationToken));
            case ["catalogue", "collections"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedCollections(), cancellationToken));
            case ["catalogue", "schemes"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedReferenceSchemes(), cancellationToken));
            case ["catalogue", "reference-names"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedReferenceNames(), cancellationToken));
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
            case ["search", "index"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new BuildSearchData(), cancellationToken));
            case ["counts", "record"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCharacterCounts(), cancellationToken));
            case ["align", var work, .. var options] when AlignOptions(options, out var scheme, out var revisions) is null:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetReferenceAlignment(work, scheme, revisions), cancellationToken));
            case ["witnesses", "record"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new RecordCuratedWitnessRecords(), cancellationToken));
            case ["witnesses", "show"]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetWitnessRecords(null), cancellationToken));
            case ["witnesses", "show", var witness]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetWitnessRecords(witness), cancellationToken));
            case ["rights", "record", var source]:
                var rights = await provider.GetRequiredService<IMediator>().Send(new RecordSourceRights(source), cancellationToken);
                return Print(new
                {
                    rights.DatasetKey,
                    rights.Outcome,
                    rights.Messages,
                    Verdicts = rights.Verdicts.Select(v => new { v.Use, v.Allowed, v.Reason }),
                });
            case ["witnesses", var work, "--from", var from, "--to", var to]:
                return Print(await provider.GetRequiredService<IMediator>().Send(new GetWitnessPassage(work, from, to), cancellationToken));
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
        ["import", "validate", _] => "import validate",
        ["import", "publish", ..] => "import publish",
        ["import", "reject", ..] => "import reject",
        ["import", _] => "import",
        ["jobs", "enqueue", _] => "jobs enqueue",
        ["jobs", "work", ..] => "jobs work",
        ["jobs", "status", ..] => "jobs status",
        ["jobs", "cancel", ..] => "jobs cancel",
        ["batch", "readiness"] => "batch readiness",
        ["batch", "run"] => "batch run",
        ["catalogue", "traditions"] => "catalogue traditions",
        ["catalogue", "associations"] => "catalogue associations",
        ["catalogue", "collections"] => "catalogue collections",
        ["catalogue", "schemes"] => "catalogue schemes",
        ["catalogue", "locators"] => "catalogue locators",
        ["catalogue", "reference-names"] => "catalogue reference-names",
        ["search", "index"] => "search index",
        ["bibliography", "record"] => "bibliography record",
        ["dating", "record"] => "dating record",
        ["dating", "publications"] => "dating publications",
        ["editorial", "record"] => "editorial record",
        ["counts", "record"] => "counts record",
        ["align", ..] => "align",
        ["witnesses", "record"] => "witnesses record",
        ["witnesses", "show", ..] => "witnesses show",
        ["witnesses", ..] => "witnesses",
        ["rights", "record", _] => "rights record",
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

    /// <summary>
    /// Imports every entry of the first batch that is authorized and has a curated profile, one after another, each as a
    /// foreground job. Entries that are pending, deferred, blocked or excluded are listed and skipped; nothing of them is
    /// read. Exit 0 when every authorized entry ended Succeeded, Unchanged or Held.
    /// </summary>
    private static async Task<int> RunBatchAsync(IMediator mediator, CancellationToken cancellationToken)
    {
        var readiness = await mediator.Send(new GetBatchReadiness(), cancellationToken);
        var results = new List<object>();
        var failed = 0;
        foreach (var entry in readiness.Entries)
        {
            if (entry.Status != nameof(BatchEntryStatus.Authorized) || entry.Profile is null)
            {
                results.Add(new { entry.Key, Skipped = $"{entry.Status}: {entry.Reference}" });
                continue;
            }

            if (entry.State == "rejected")
            {
                // The owner rejected a revision of exactly this input; importing it again is refused until the input changes.
                results.Add(new { entry.Key, Skipped = "rejected: the owner rejected a revision of the newest input; a new input is needed" });
                continue;
            }

            try
            {
                var imported = await mediator.Send(new ImportTextVersion(entry.Profile, "batch run"), cancellationToken);
                results.Add(new { entry.Key, imported.Outcome, imported.JobId, imported.RevisionId, imported.ContentDigest, imported.Message });
            }
            catch (Exception exception) when (exception is NotFoundException or DomainRuleException or DomainInvariantException or SourceFormatException)
            {
                failed++;
                results.Add(new { entry.Key, Failed = $"{exception.GetType().Name}: {exception.Message}" });
            }
        }

        Print(new { readiness.Batch, Entries = results });
        return failed == 0 ? 0 : 1;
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
          import <profile>                               import one work as a durable job, in the foreground (e.g. ebible-russyn-john);
                                                         repeatable: Succeeded (published), Unchanged, or Held (a new input waits for a decision)
          import validate <profile>                      dry run: verify, parse and validate the newest dataset version; writes nothing
          import publish <profile> <revision-id> --decision <text>
                                                         publish a held revision by an owner decision; the published one becomes superseded
          import reject <profile> <revision-id> --decision <text>
                                                         reject a held revision (marked discarded, never published)
          jobs enqueue <profile>                         queue an import job (or join the active job with the same input)
          jobs work [--until-stopped]                    run queued import jobs in this process until none is active (or until stopped)
          jobs status [<job-id>]                         import jobs with status, progress, attempts and history
          jobs cancel <job-id> --reason <text>           cancel a queued job, or stop a running one at its next heartbeat
          batch readiness                                the state of every entry of the first corpus batch; read-only
          batch run                                      import the authorized entries of the first corpus batch; skips the others
          catalogue traditions                           record the curated traditions and their names; needs no work; repeatable
          catalogue associations                         record the curated work-tradition associations; every work must exist; repeatable
          catalogue collections                          record the curated collections and their ordered members; every work must exist; repeatable
          catalogue schemes                              record the curated reference schemes and the works' canonical schemes; every work must exist; repeatable
          catalogue locators                             derive and record segment locators of published revisions (after schemes); repeatable
          catalogue reference-names                      record the curated reference names and abbreviations of works (M10); every work must
                                                         exist; never changes a recorded name; repeatable
          bibliography record                            record the curated bibliographic references; never overwrites a recorded one; repeatable
          dating record                                  record the curated dating hypotheses of works; every work and cited reference must exist; never overwrites; repeatable
          dating publications                            record the curated date claims of publications (translation, publication, revision dates); every publication, evidence dataset and cited reference must exist; never overwrites; repeatable
          editorial record                               record the curated editorial texts of traditions (drafts, or reviewed with evidence); never rewrites a recorded text; repeatable
          search index                                   build the lexical search data (M10) of every current published edition, translation or
                                                         witness transcription whose dataset allows LexicalIndexing and reading, and remove it
                                                         where it no longer does; never reads the text of any other revision; repeatable
          counts record                                  store the base-layer character count of every complete revision that has none (D-096); never replaces one; repeatable
          align <work> [--scheme <key>] [--revision <id>]...
                                                         the reference-based alignment of the work's readable versions (IMP-10), of their
                                                         current revisions or of pinned published/superseded ones; read-only
          witnesses <work> --from <locus> --to <locus>   a passage in the work's manuscript witnesses (published transcriptions, M08):
                                                         per locus and witness the attestation status, evidence and first-hand text; read-only
          witnesses record                               record the curated manuscript facts of recorded witnesses (holdings, production date
                                                         claims, Curation/Library/witnesses.json); every witness and cited reference must
                                                         exist; never overwrites; repeatable
          witnesses show [<witness>]                     the recorded witnesses with their displayable holdings and date claims; read-only
          rights record <dataset>                        apply the curated rights record of a registered dataset without downloading
                                                         (evaluation, authorizations, restatements); never re-approves; repeatable
          rights revoke <dataset> <use> --reason <text>  revoke an owner authorization (e.g. PrivateReading)
          probe [url]                                    exit 0 when the URL answers 2xx (container health check)
          help                                           show this text
        """;
}
