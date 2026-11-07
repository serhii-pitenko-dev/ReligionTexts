using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using ReligionTexts.Api.Endpoints;
using ReligionTexts.Api.Errors;
using ReligionTexts.Api.Health;
using ReligionTexts.Api.Tools;
using ReligionTexts.Application;
using ReligionTexts.Infrastructure;

// Local commands (migrate, acquire, import, rights, probe) share this composition root but never start the web server.
if (await CommandLine.TryRunWithoutHostAsync(args) is { } exitCode)
{
    return exitCode;
}

var isCommand = CommandLine.IsVerb(args);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = isCommand ? [] : args });

builder.Services.AddApplication();
builder.Services.AddInfrastructure(new InfrastructureOptions(
    builder.Configuration.GetConnectionString("Main")
        ?? throw new InvalidOperationException("ConnectionStrings:Main is not configured (see backend/.env.example)."),
    Path.GetFullPath(
        builder.Configuration["SourceFiles:Root"] ?? throw new InvalidOperationException("SourceFiles:Root is not configured."),
        builder.Environment.ContentRootPath),
    Path.Combine(AppContext.BaseDirectory, "Curation")));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddCheck<DatabaseReadinessCheck>("database", tags: ["ready"]);

var app = builder.Build();

if (isCommand)
{
    return await CommandLine.RunAsync(app.Services, args);
}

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
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found."));

// The Blazor WebAssembly app (ReligionTexts.Web); every other path falls back to it (M04 blueprint §5). Static-asset
// endpoints serve Web's files, including _framework with compression negotiation; UseBlazorFrameworkFiles is not used,
// because its separate _framework branch conflicts with these endpoints in .NET 10.
app.MapStaticAssets();
app.MapFallbackToFile("index.html");

await app.RunAsync();
return 0;
