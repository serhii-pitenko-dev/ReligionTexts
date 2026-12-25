using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Logging.EventLog;
using Microsoft.Extensions.Logging.EventSource;
using ReligiousTexts.Api.Configuration;
using ReligiousTexts.Api.Diagnostics;
using ReligiousTexts.Api.Endpoints;
using ReligiousTexts.Api.Errors;
using ReligiousTexts.Api.Health;
using ReligiousTexts.Api.Tools;
using ReligiousTexts.Application;
using ReligiousTexts.Infrastructure;

// Local commands (migrate, acquire, import, catalogue, rights, probe) share this composition root but never start the web server.
// probe, help and malformed command lines (exit 2) are handled first, without reading any configuration.
if (await CommandLine.TryRunWithoutHostAsync(args) is { } exitCode)
{
    return exitCode;
}

var isCommand = CommandLine.IsVerb(args);
var what = isCommand ? $"the '{args[0]}' command cannot run" : "the API cannot start";

WebApplicationBuilder builder;
try
{
    builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = isCommand ? [] : args });
}
catch (InvalidDataException exception)
{
    // An appsettings file that cannot be parsed. The message names the file; the parser's details are not shown.
    return StartupConfiguration.Fail(what, [exception.Message]);
}

// Each mode is checked for what it needs before anything is composed (INF-09); see StartupConfiguration. The import job
// settings (M08) come first: the hosted import worker, when switched on, reads the original-file store.
var (jobOptions, workerEnabled, jobProblems) = ImportJobSettings.Read(builder.Configuration);
if (jobOptions is null)
{
    return StartupConfiguration.Fail(what, jobProblems);
}

var runsWorker = !isCommand && workerEnabled;
var (settings, problems) = StartupConfiguration.Check(builder.Configuration, builder.Environment.ContentRootPath,
    isCommand ? CommandLine.SourceFilesUseOf(args) : runsWorker ? SourceFilesUse.Read : SourceFilesUse.None);
if (settings is null)
{
    return StartupConfiguration.Fail(what, problems);
}

builder.Services.AddSingleton(jobOptions);
if (runsWorker)
{
    builder.Services.AddHostedService<ReligiousTexts.Api.Background.ImportJobWorker>();
}

builder.Services.AddApplication();
builder.Services.AddInfrastructure(new InfrastructureOptions(
    settings.ConnectionString,
    settings.SourceFilesRoot,
    Path.Combine(AppContext.BaseDirectory, "Curation"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "catalogue.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "collections.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "reference-schemes.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Sources", "bibliography.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "datings.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "editorial-texts.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Corpus", "publication-dates.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Corpus", "first-batch.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "witnesses.json"),
    Path.Combine(AppContext.BaseDirectory, "Curation", "Library", "reference-names.json"),
    settings.AnalysisConnectionString));

// Logging (INF-11). The console format, scopes and UTC timestamps are set in the Logging section of appsettings.
// ASP.NET Core's hosting diagnostics logger is off for every provider: its request scope carries the raw path into every
// entry of the request, whichever provider writes it, and its request entries log the full URL with the query string.
// RequestLogging writes the request entry instead. The EventSource provider (enabled by a session such as dotnet-trace
// or dotnet-monitor) and Windows' EventLog provider have their own rules, which would otherwise win over the first one.
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
builder.Logging.AddFilter<EventSourceLoggerProvider>("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
if (OperatingSystem.IsWindows())
{
    builder.Logging.AddFilter<EventLogLoggerProvider>("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
}

// When something listens for Activities (a tracing agent, for example), ASP.NET Core starts one per request and the
// logger adds its TraceId, SpanId and ParentId as scopes. This propagator keeps that Activity from adopting the trace
// context a client sends, so those scopes never hold client values.
builder.Services.AddSingleton<DistributedContextPropagator, IgnoreClientTraceContext>();

if (isCommand)
{
    // A command's result is its standard output (JSON for acquire, import and rights); its log entries go to standard error.
    builder.Services.Configure<ConsoleLoggerOptions>(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
}

// traceId is the RequestId of the request's log entries (RequestLogging), set here rather than left to the framework's
// default, which is the Activity's ID when there is one.
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
    context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
// Known errors first; UnexpectedExceptionHandler takes every other exception and logs only its types and SQLSTATE.
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
builder.Services.AddExceptionHandler<UnexpectedExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddCheck<DatabaseReadinessCheck>("database", tags: ["ready"]);

var app = builder.Build();

if (isCommand)
{
    // Disposing the host flushes the console logger's queue before the process ends.
    await using (app)
    {
        return await CommandLine.RunAsync(app.Services, args);
    }
}

app.UseMiddleware<RequestLogging>();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = (context, report) => context.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString(),
        checks = report.Entries.ToDictionary(e => e.Key, e => new { status = e.Value.Status.ToString(), description = e.Value.Description }),
    }),
});

app.MapTextVersionEndpoints();
app.MapCatalogueEndpoints();
app.MapSourcesEndpoints();
app.MapSearchEndpoints();
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found."));

// The Blazor WebAssembly app (ReligiousTexts.Web); every other path falls back to it (M04 blueprint §5). Static-asset
// endpoints serve Web's files, including _framework with compression negotiation; UseBlazorFrameworkFiles is not used,
// because its separate _framework branch conflicts with these endpoints in .NET 10.
app.MapStaticAssets();
app.MapFallbackToFile("index.html");

await app.RunAsync();
return 0;
