using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Search;
using ReligiousTexts.Application.SimilarPassages;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Corpus.Curation;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Application.Ingestion.Batch;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Sources.Acquisition;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Application.TextualHistory.Curation;
using ReligiousTexts.Infrastructure.Files;
using ReligiousTexts.Infrastructure.Ingestion;
using ReligiousTexts.Infrastructure.Library;
using ReligiousTexts.Infrastructure.Persistence;
using ReligiousTexts.Infrastructure.SimilarPassages;
using ReligiousTexts.Infrastructure.Sources;

namespace ReligiousTexts.Infrastructure;

/// <param name="ConnectionString">
/// The connection string of the dedicated ReligiousTexts database (D-098), already accepted by
/// <see cref="ConnectionStringCheck"/>.
/// </param>
/// <param name="SourceFilesRoot">
/// The original-file store; in Docker a bind mount of <c>data/source-files</c>. Null in the modes that never use it
/// (the API, <c>migrate</c> and <c>rights</c>).
/// </param>
/// <param name="CuratedSourcesDirectory">The version-controlled curated source records (<c>*.json</c>).</param>
/// <param name="CuratedCatalogueFile">
/// The version-controlled catalogue record (<c>Curation/Library/catalogue.json</c>): traditions and work associations.
/// It is in a subfolder, so the source records' folder scan never reads it.
/// </param>
/// <param name="CuratedCollectionsFile">The version-controlled collections record (<c>Curation/Library/collections.json</c>, M07-B).</param>
/// <param name="CuratedReferenceSchemesFile">
/// The version-controlled reference-scheme record (<c>Curation/Library/reference-schemes.json</c>, M07-C).
/// </param>
/// <param name="CuratedBibliographyFile">
/// The version-controlled bibliography record (<c>Curation/Sources/bibliography.json</c>, M07-D). It is in a subfolder, so
/// the source records' folder scan never reads it.
/// </param>
/// <param name="CuratedDatingsFile">The version-controlled dating record (<c>Curation/Library/datings.json</c>, M07-E).</param>
/// <param name="CuratedEditorialTextsFile">
/// The version-controlled editorial-text record (<c>Curation/Library/editorial-texts.json</c>, M07-F).
/// </param>
/// <param name="CuratedWitnessRecordsFile">
/// The version-controlled manuscript record (<c>Curation/Library/witnesses.json</c>, M08, Bridge run 20261120-004): holdings
/// and production date claims of recorded witnesses.
/// </param>
/// <param name="CuratedReferenceNamesFile">
/// The version-controlled reference-name record (<c>Curation/Library/reference-names.json</c>, M10): names and abbreviations
/// that reference search accepts for works, each with its basis.
/// </param>
/// <param name="CuratedFirstBatchFile">The version-controlled first corpus batch manifest (<c>Curation/Corpus/first-batch.json</c>, M08).</param>
/// <param name="AnalysisConnectionString">
/// The local M11 analysis database (D-122), opened with its read-only role for the prepared similarity results; null when
/// this copy has none. It is a separate database from the application's (D-098), never migrated or written by this
/// application. When null, the results are read from the analysis schemas of the application database (D-127, M12.1).
/// </param>
/// <param name="CuratedPublicationDatesFile">
/// The version-controlled publication date record (<c>Curation/Corpus/publication-dates.json</c>, M07, Bridge run 20261115-001).
/// </param>
public sealed record InfrastructureOptions(
    string ConnectionString,
    string? SourceFilesRoot,
    string CuratedSourcesDirectory,
    string CuratedCatalogueFile,
    string CuratedCollectionsFile,
    string CuratedReferenceSchemesFile,
    string CuratedBibliographyFile,
    string CuratedDatingsFile,
    string CuratedEditorialTextsFile,
    string CuratedPublicationDatesFile,
    string CuratedFirstBatchFile,
    string CuratedWitnessRecordsFile,
    string CuratedReferenceNamesFile,
    string? AnalysisConnectionString = null);

public static class DependencyInjection
{
    /// <summary>
    /// Registers the AppDbContext (Npgsql, snake_case) as <see cref="IAppDbContext"/> and the Infrastructure services
    /// behind the Application's interfaces.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, InfrastructureOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(options.ConnectionString);

        var dataSource = new NpgsqlDataSourceBuilder(options.ConnectionString).Build();
        services.AddSingleton(dataSource);
        // Single queries: the only multi-collection load is the small Dataset aggregate (Application/Sources/DatasetLoading).
        // EF Core logs a failed query or save as an Error entry that holds the whole exception (QueryIterationFailed,
        // SaveChangesFailed): Npgsql's and PostgreSQL's messages, which can name the database user or quote input and
        // stored values. Both events only repeat an exception that still propagates, so they are ignored: no logging level
        // and no EventSource logging session brings them back. Where the exception ends, only its types and SQLSTATE are
        // logged (the API's UnexpectedExceptionHandler, a command's CommandFailedUnexpectedly entry); the readiness check
        // reports only a description. Import catches the exception first to record the failed run, then rethrows it,
        // except when the stored run shows that the commit succeeded. Ignore applies to logging only: EF Core still raises
        // both events on its DiagnosticListener. EF Core's other events are unchanged. See the backend README, "Logging
        // and correlation".
        services.AddDbContext<AppDbContext>(db => db
            .UseNpgsql(dataSource, npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(events => events.Ignore(CoreEventId.QueryIterationFailed, CoreEventId.SaveChangesFailed)));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        services.AddSingleton<IExclusiveLock, PostgresAdvisoryLock>();
        services.AddScoped<IFullTextSearch, PostgresFullTextSearch>();
        // M11 (D-122, D-123): prepared similarity results, read from the optional analysis database. Its own data source,
        // not registered as NpgsqlDataSource, so nothing else can use it by accident.
        // M12.1 (D-127): without that setting they are read from the analysis schemas of the application database, which
        // say "not configured" until results are migrated into them. The separate database stays selectable until the
        // owner retires it after the approved migration.
        if (options.AnalysisConnectionString is { } analysisConnectionString)
        {
            var analysis = new NpgsqlDataSourceBuilder(analysisConnectionString).Build();
            services.AddSingleton<ISimilarPassageResults>(provider => new PostgresSimilarPassageResults(
                analysis, SimilarResultsStore.M11AnalysisDatabase, provider.GetRequiredService<ILogger<PostgresSimilarPassageResults>>()));
        }
        else
        {
            services.AddSingleton<ISimilarPassageResults>(provider => new PostgresSimilarPassageResults(
                dataSource, SimilarResultsStore.AnalysisSchemas, provider.GetRequiredService<ILogger<PostgresSimilarPassageResults>>()));
        }
        services.AddSingleton<IFileStore>(_ => new LocalFileStore(options.SourceFilesRoot ?? throw new InvalidOperationException(
            "No original-file store is configured. Only acquire and import use it, and they require SourceFiles:Root.")));
        services.AddSingleton<ICuratedSourceCatalog>(_ => new JsonCuratedSourceCatalog(options.CuratedSourcesDirectory));
        services.AddSingleton<ICuratedCatalogueSource>(_ => new JsonCuratedCatalogueSource(options.CuratedCatalogueFile));
        services.AddSingleton<ICuratedCollectionsSource>(_ => new JsonCuratedCollectionsSource(options.CuratedCollectionsFile));
        services.AddSingleton<ICuratedReferenceSchemesSource>(_ => new JsonCuratedReferenceSchemesSource(options.CuratedReferenceSchemesFile));
        services.AddSingleton<ICuratedBibliographySource>(_ => new JsonCuratedBibliographySource(options.CuratedBibliographyFile));
        services.AddSingleton<ICuratedDatingsSource>(_ => new JsonCuratedDatingsSource(options.CuratedDatingsFile));
        services.AddSingleton<ICuratedEditorialTextsSource>(_ => new JsonCuratedEditorialTextsSource(options.CuratedEditorialTextsFile));
        services.AddSingleton<ICuratedPublicationDatesSource>(_ => new JsonCuratedPublicationDatesSource(options.CuratedPublicationDatesFile));
        services.AddSingleton<ICuratedWitnessRecordsSource>(_ => new JsonCuratedWitnessRecordsSource(options.CuratedWitnessRecordsFile));
        services.AddSingleton<ICuratedReferenceNamesSource>(_ => new JsonCuratedReferenceNamesSource(options.CuratedReferenceNamesFile));
        services.AddSingleton<ICuratedBatchManifest>(_ => new JsonCuratedBatchManifest(options.CuratedFirstBatchFile));
        services.AddSingleton<IUsfxSourceAdapter, EbibleUsfxAdapter>();
        services.AddSingleton<IUsfxSourceAdapter, VriCstAdapter>();
        services.AddSingleton<IUsfxSourceAdapter, GutenbergTextAdapter>();
        services.AddSingleton<IUsfxSourceAdapter, CntrMesAdapter>();
        services.AddScoped<IImportJobLeases, ImportJobLeases>();
        services.AddSingleton<ISourceDownloader>(provider => new HttpSourceDownloader(
            CreateHttpClient(), provider.GetRequiredService<IFileStore>(), provider.GetRequiredService<TimeProvider>(),
            provider.GetRequiredService<ILogger<HttpSourceDownloader>>()));

        return services;
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient(new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.None,
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 3,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        })
        {
            Timeout = TimeSpan.FromMinutes(5),
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ReligiousTexts/0.1 (local research reader; single owner-authorized download)");
        return client;
    }
}
