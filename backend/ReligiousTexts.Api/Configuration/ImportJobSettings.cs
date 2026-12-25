using System.Globalization;
using ReligiousTexts.Application.Ingestion.Jobs;

namespace ReligiousTexts.Api.Configuration;

/// <summary>
/// The <c>ImportJobs</c> configuration section (M08): job timing, and the hosted worker switch. Every key is optional; a
/// missing key keeps the default of <see cref="ImportJobOptions.Default"/>. Problems name the key, never a value.
/// </summary>
/// <remarks>
/// Keys: <c>LeaseSeconds</c>, <c>HeartbeatSeconds</c>, <c>AttemptTimeoutSeconds</c>, <c>MaxAttempts</c>,
/// <c>RetryBaseSeconds</c>, <c>RetryMaxSeconds</c>, <c>BatchSize</c>, <c>PollMilliseconds</c>, and
/// <c>Worker:Enabled</c> (false by default: the Api process runs no background work unless it is switched on).
/// </remarks>
internal static class ImportJobSettings
{
    public static (ImportJobOptions? Options, bool WorkerEnabled, IReadOnlyList<string> Problems) Read(IConfiguration configuration)
    {
        var section = configuration.GetSection("ImportJobs");
        var problems = new List<string>();
        var d = ImportJobOptions.Default;
        var options = new ImportJobOptions(
            Seconds(section, "LeaseSeconds", d.Lease, problems),
            Seconds(section, "HeartbeatSeconds", d.Heartbeat, problems),
            Seconds(section, "AttemptTimeoutSeconds", d.AttemptTimeout, problems),
            Integer(section, "MaxAttempts", d.MaxAttempts, problems),
            Seconds(section, "RetryBaseSeconds", d.RetryBase, problems),
            Seconds(section, "RetryMaxSeconds", d.RetryMax, problems),
            Integer(section, "BatchSize", d.BatchSize, problems),
            TimeSpan.FromMilliseconds(Integer(section, "PollMilliseconds", (int)d.Poll.TotalMilliseconds, problems)));

        var worker = false;
        if (section["Worker:Enabled"] is { } enabled && !bool.TryParse(enabled, out worker))
        {
            problems.Add("ImportJobs:Worker:Enabled must be true or false.");
        }

        if (problems.Count == 0)
        {
            try
            {
                options.Validated();
            }
            catch (InvalidOperationException exception)
            {
                problems.Add(exception.Message);
            }
        }

        return problems.Count == 0 ? (options, worker, problems) : (null, false, problems);
    }

    private static TimeSpan Seconds(IConfigurationSection section, string key, TimeSpan fallback, List<string> problems) =>
        section[key] is not { } text
            ? fallback
            : double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && value >= 0 && value <= 86_400
                ? TimeSpan.FromSeconds(value)
                : Problem(problems, $"ImportJobs:{key} must be a number of seconds from 0 to 86400.", fallback);

    private static int Integer(IConfigurationSection section, string key, int fallback, List<string> problems) =>
        section[key] is not { } text
            ? fallback
            : int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                ? value
                : Problem(problems, $"ImportJobs:{key} must be an integer.", fallback);

    private static T Problem<T>(List<string> problems, string problem, T fallback)
    {
        problems.Add(problem);
        return fallback;
    }
}
