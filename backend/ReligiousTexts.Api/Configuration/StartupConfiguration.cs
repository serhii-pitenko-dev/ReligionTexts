using ReligiousTexts.Infrastructure.Persistence;

namespace ReligiousTexts.Api.Configuration;

/// <summary>How a host mode uses the original-file store (<c>SourceFiles:Root</c>).</summary>
internal enum SourceFilesUse
{
    /// <summary>The API, <c>migrate</c> and <c>rights</c> never use the store, so the setting is not read.</summary>
    None,

    /// <summary><c>acquire</c> writes to the store, which creates its folders when it saves a file.</summary>
    Write,

    /// <summary><c>import</c> reads the files that <c>acquire</c> stored, so the folder must exist.</summary>
    Read,
}

/// <summary>The settings of a host mode, as accepted by <see cref="StartupConfiguration.Check"/>.</summary>
/// <param name="AnalysisConnectionString">
/// The local M11 analysis database (D-122), read-only, for the prepared similarity results in the reader; null when not
/// set, and then the reader says that this copy has no analysis results.
/// </param>
internal sealed record HostSettings(string ConnectionString, string? SourceFilesRoot, string? AnalysisConnectionString = null);

/// <summary>
/// Checks the configuration that a host mode needs before any service is composed (INF-09), for the API and the local
/// commands alike. The commands never start the host, so <c>ValidateOnStart</c> would not run for them.
/// Only configuration and the file system are read: no folder is created, and the database is not contacted. Whether it
/// is reachable is reported by <c>/health/ready</c> and by the commands when they use it.
/// Problems name the setting and never quote its value, which may hold a password.
/// </summary>
internal static class StartupConfiguration
{
    private const string ConnectionStringKey = "ConnectionStrings:Main";
    private const string AnalysisConnectionStringKey = "ConnectionStrings:Analysis";
    private const string SourceFilesRootKey = "SourceFiles:Root";

    public static (HostSettings? Settings, IReadOnlyList<string> Problems) Check(
        IConfiguration configuration, string contentRootPath, SourceFilesUse sourceFiles)
    {
        var problems = new List<string>();
        var connectionString = CheckConnectionString(configuration.GetConnectionString("Main"), problems);
        var analysisConnectionString = CheckAnalysisConnectionString(configuration.GetConnectionString("Analysis"), problems);
        var sourceFilesRoot = sourceFiles == SourceFilesUse.None
            ? null
            : CheckSourceFilesRoot(configuration[SourceFilesRootKey], contentRootPath, sourceFiles, problems);

        return problems.Count == 0 && connectionString is not null
            ? (new HostSettings(connectionString, sourceFilesRoot, analysisConnectionString), problems)
            : (null, problems);
    }

    /// <summary>Writes the problems to standard error and returns the failure exit code, 1.</summary>
    /// <param name="what">What cannot go ahead, for example "the API cannot start".</param>
    public static int Fail(string what, IEnumerable<string> problems)
    {
        Console.Error.WriteLine($"Configuration error: {what}. Nothing was changed.");
        foreach (var problem in problems)
        {
            Console.Error.WriteLine($"  - {problem}");
        }

        return 1;
    }

    private static string? CheckConnectionString(string? value, List<string> problems)
    {
        if (value is null)
        {
            problems.Add($"{ConnectionStringKey} is not set. Set the environment variable ConnectionStrings__Main; " +
                "Docker Compose builds it from POSTGRES_PASSWORD in backend/.env (see backend/.env.example).");
            return null;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            problems.Add($"{ConnectionStringKey} is empty.");
            return null;
        }

        if (ConnectionStringCheck.FindProblem(value) is { } reason)
        {
            problems.Add($"{ConnectionStringKey} is malformed: {reason}.");
            return null;
        }

        return value;
    }

    /// <summary>
    /// The optional analysis database (M11, D-122): not set is fine (no results in this copy); set, it must be a connection
    /// string that Npgsql accepts, checked like the main one and never quoted.
    /// </summary>
    private static string? CheckAnalysisConnectionString(string? value, List<string> problems)
    {
        if (value is null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            problems.Add($"{AnalysisConnectionStringKey} is empty. Remove it, or set the read-only connection string of the M11 analysis database.");
            return null;
        }

        if (ConnectionStringCheck.FindProblem(value) is { } reason)
        {
            problems.Add($"{AnalysisConnectionStringKey} is malformed: {reason}.");
            return null;
        }

        return value;
    }

    private static string? CheckSourceFilesRoot(string? value, string contentRootPath, SourceFilesUse use, List<string> problems)
    {
        if (value is null)
        {
            problems.Add($"{SourceFilesRootKey} is not set. acquire and import need the original-file store " +
                "(environment variable SourceFiles__Root; the backend image sets /data/source-files).");
            return null;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            problems.Add($"{SourceFilesRootKey} is empty.");
            return null;
        }

        string root;
        try
        {
            // A relative path is resolved against the content root, as before.
            root = Path.GetFullPath(value, contentRootPath);
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            problems.Add($"{SourceFilesRootKey} is not a valid path.");
            return null;
        }

        if (File.Exists(root))
        {
            problems.Add($"{SourceFilesRootKey} names a file, not a folder.");
            return null;
        }

        if (use == SourceFilesUse.Read && !Directory.Exists(root))
        {
            problems.Add($"{SourceFilesRootKey} names a folder that does not exist; import reads the files that acquire stored there.");
            return null;
        }

        return root;
    }
}
