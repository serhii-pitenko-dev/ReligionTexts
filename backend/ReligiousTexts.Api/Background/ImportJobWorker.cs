using ReligiousTexts.Application.Ingestion.Jobs;

namespace ReligiousTexts.Api.Background;

/// <summary>
/// The optional hosted import worker of the Api process (R-37, ONION_CQRS_MODULES §10), switched on by
/// <c>ImportJobs:Worker:Enabled</c> and off by default. It runs the same <see cref="ImportJobProcessor"/> as
/// <c>jobs work</c>: claims due jobs under a lease, one at a time. It lives in the Api project because the hosting
/// abstractions come with ASP.NET Core there; Infrastructure would need a new package. A stopped process leaves its
/// lease to expire; another worker or a later start takes the job over.
/// </summary>
internal sealed partial class ImportJobWorker(ImportJobProcessor processor, ILogger<ImportJobWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var worker = ImportJobProcessor.WorkerName("api-worker");
        WorkerStarted(logger, worker);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var processed = await processor.ProcessNextAsync(worker, null, stoppingToken);
                if (processed is not null)
                {
                    AttemptEnded(logger, processed.JobId, processed.ProfileKey, processed.Attempt, processed.StatusAfter?.ToString() ?? "unknown",
                        processed.Result?.Outcome.ToString() ?? processed.ErrorKind?.ToString() ?? "none");
                    continue;
                }

                await Task.Delay(processor.Options.Poll * 5, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                // The job table could not be read (for example the database restarted). Only the exception type is logged.
                WorkerError(logger, exception.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    [LoggerMessage(EventId = 40, EventName = "ImportWorkerStarted", Level = LogLevel.Information, Message = "Import job worker {Worker} started")]
    private static partial void WorkerStarted(ILogger logger, string worker);

    [LoggerMessage(EventId = 41, EventName = "ImportAttemptEnded", Level = LogLevel.Information,
        Message = "Import job {JobId} ({Profile}) attempt {Attempt} ended: job {Status}, {Result}")]
    private static partial void AttemptEnded(ILogger logger, Guid jobId, string profile, int attempt, string status, string result);

    [LoggerMessage(EventId = 42, EventName = "ImportWorkerError", Level = LogLevel.Warning, Message = "Import job worker error: {ErrorType}")]
    private static partial void WorkerError(ILogger logger, string errorType);
}
