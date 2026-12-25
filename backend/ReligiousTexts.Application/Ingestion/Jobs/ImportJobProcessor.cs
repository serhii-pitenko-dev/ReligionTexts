using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Domain.Ingestion;

namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <summary>What one claimed attempt did.</summary>
/// <param name="StatusAfter">The job's status after the attempt: succeeded, queued again (retry), failed or cancelled.</param>
public sealed record ProcessedAttempt(
    Guid JobId,
    string ProfileKey,
    int Attempt,
    int MaxAttempts,
    bool Reclaimed,
    ImportJobStatus? StatusAfter,
    AttemptResult? Result,
    ImportJobErrorKind? ErrorKind,
    string? Error);

/// <summary>
/// Runs import job attempts (R-37, IMP-07): claims a due job under a lease, keeps the lease alive with heartbeats on its
/// own connection, stops the attempt when the lease is lost, cancellation is requested or the attempt times out, then
/// classifies the error and ends the attempt (retry with bounded exponential backoff, fail, or cancel). Used by the
/// command line (in the foreground) and by the optional hosted worker of the Api process.
/// </summary>
public sealed class ImportJobProcessor(IServiceScopeFactory scopes, ImportJobOptions options)
{
    public ImportJobOptions Options => options;

    /// <summary>A worker name for leases and events: role, host, process and a random suffix. No user or secret.</summary>
    public static string WorkerName(string role) =>
        $"{role}@{Environment.MachineName}/{Environment.ProcessId}/{Guid.NewGuid().ToString("N")[..8]}";

    /// <summary>Claims and runs one attempt of the oldest due job (or of <paramref name="onlyJobId"/>); null when none is due.</summary>
    public async Task<ProcessedAttempt?> ProcessNextAsync(string worker, Guid? onlyJobId, CancellationToken stopping)
    {
        ClaimedJob? claim;
        await using (var scope = scopes.CreateAsyncScope())
        {
            claim = await scope.ServiceProvider.GetRequiredService<IImportJobLeases>().ClaimAsync(worker, options.Lease, onlyJobId, stopping);
        }

        if (claim is null)
        {
            return null;
        }

        using var timeout = new CancellationTokenSource(options.AttemptTimeout);
        using var signal = new CancellationTokenSource();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(stopping, timeout.Token, signal.Token);
        using var stopHeartbeat = new CancellationTokenSource();
        var state = new HeartbeatState();
        var heartbeat = HeartbeatLoopAsync(claim, state, signal, stopHeartbeat.Token);

        AttemptResult? result = null;
        Exception? error = null;
        await using (var scope = scopes.CreateAsyncScope())
        {
            try
            {
                result = await scope.ServiceProvider.GetRequiredService<ImportAttempt>().RunAsync(claim, worker, linked.Token);
            }
            catch (Exception exception)
            {
                error = exception;
            }
        }

        await stopHeartbeat.CancelAsync();
        await heartbeat;

        if (result is not null)
        {
            return new ProcessedAttempt(claim.JobId, claim.ProfileKey, claim.Attempt, claim.MaxAttempts, claim.Reclaimed,
                ImportJobStatus.Succeeded, result, null, null);
        }

        var kind = error is OperationCanceledException
            ? state.Lost ? ImportJobErrorKind.LeaseLost
            : state.CancelRequested ? ImportJobErrorKind.Cancelled
            : timeout.IsCancellationRequested ? ImportJobErrorKind.TimedOut
            : ImportJobErrorKind.Retryable
            : ImportJobFailure.Classify(error!);
        var message = kind switch
        {
            ImportJobErrorKind.TimedOut => $"The attempt exceeded its time limit of {options.AttemptTimeout}. Nothing was published.",
            ImportJobErrorKind.Cancelled => "Cancellation was requested; the attempt stopped. Nothing was published.",
            ImportJobErrorKind.LeaseLost when error is OperationCanceledException =>
                "The heartbeat found the lease no longer held by this worker; the attempt stopped. Nothing was published.",
            _ => ImportJobFailure.Describe(error!),
        };

        var retry = (kind is ImportJobErrorKind.Retryable or ImportJobErrorKind.TimedOut or ImportJobErrorKind.LeaseLost)
            && claim.Attempt < claim.MaxAttempts && !state.CancelRequested;
        using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        if (!retry)
        {
            // The job ends here: remove what this job's attempts wrote, so no unfinished revision is left behind.
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ImportAttempt>().DiscardOwnPartialAsync(claim, message, cleanup.Token);
            }
            catch (Exception)
            {
                // Left to the recovery of the next attempt of the profile.
            }
        }

        ImportJobStatus? after;
        await using (var scope = scopes.CreateAsyncScope())
        {
            var retryAfter = stopping.IsCancellationRequested ? TimeSpan.Zero : options.RetryDelay(claim.Attempt);
            after = await scope.ServiceProvider.GetRequiredService<IImportJobLeases>()
                .EndAttemptAsync(claim.JobId, claim.LeaseToken, kind, message, retryAfter, cleanup.Token);
        }

        if (after == ImportJobStatus.Succeeded)
        {
            // The error came after the commit (for example a lost commit response): the stored job shows the success.
            var stored = await ReadStoredResultAsync(claim.JobId, cleanup.Token);
            return new ProcessedAttempt(claim.JobId, claim.ProfileKey, claim.Attempt, claim.MaxAttempts, claim.Reclaimed, after,
                stored is null ? null : stored with { Message = $"{stored.Message} The commit reported an error ({message}), but the stored job and run show it committed." },
                null, null);
        }

        if (after == ImportJobStatus.Running)
        {
            // EndAttempt changed nothing: the job runs under another worker's lease (this one expired and was taken over).
            kind = ImportJobErrorKind.LeaseLost;
            message = $"The lease had expired and another worker took the job over; this attempt ended without effect ({message}).";
        }

        return new ProcessedAttempt(claim.JobId, claim.ProfileKey, claim.Attempt, claim.MaxAttempts, claim.Reclaimed, after, null, kind, message);
    }

    /// <summary>
    /// Runs the job in the foreground until it finishes (succeeded, failed or cancelled), waiting for retries and for
    /// another worker's lease, at most <paramref name="maxWait"/>. Returns the attempts this call made.
    /// </summary>
    public async Task<IReadOnlyList<ProcessedAttempt>> RunToEndAsync(Guid jobId, string worker, TimeSpan maxWait, CancellationToken cancellationToken)
    {
        var attempts = new List<ProcessedAttempt>();
        var deadline = DateTimeOffset.UtcNow + maxWait;
        while (true)
        {
            var processed = await ProcessNextAsync(worker, jobId, cancellationToken);
            if (processed is not null)
            {
                attempts.Add(processed);
            }

            var status = await StatusAsync(jobId, cancellationToken);
            if (status is not (ImportJobStatus.Queued or ImportJobStatus.Running) || DateTimeOffset.UtcNow > deadline)
            {
                return attempts;
            }

            if (processed is null)
            {
                await Task.Delay(options.Poll, cancellationToken);
            }
        }
    }

    /// <summary>
    /// Processes due jobs until none is active (<paramref name="untilIdle"/>), or until <paramref name="stopping"/> is
    /// cancelled. A job queued for a later retry or held by another worker's lease is waited for.
    /// </summary>
    public async Task<IReadOnlyList<ProcessedAttempt>> WorkAsync(string worker, bool untilIdle, CancellationToken stopping)
    {
        var attempts = new List<ProcessedAttempt>();
        while (!stopping.IsCancellationRequested)
        {
            var processed = await ProcessNextAsync(worker, null, stopping);
            if (processed is not null)
            {
                attempts.Add(processed);
                continue;
            }

            if (untilIdle && !await AnyActiveAsync(stopping))
            {
                break;
            }

            await Task.Delay(options.Poll, stopping);
        }

        return attempts;
    }

    private async Task HeartbeatLoopAsync(ClaimedJob claim, HeartbeatState state, CancellationTokenSource signal, CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(options.Heartbeat, stop);
                await using var scope = scopes.CreateAsyncScope();
                var beat = await scope.ServiceProvider.GetRequiredService<IImportJobLeases>()
                    .HeartbeatAsync(claim.JobId, claim.LeaseToken, options.Lease, stop);
                if (beat == HeartbeatResult.Lost)
                {
                    state.Lost = true;
                    await signal.CancelAsync();
                    return;
                }

                if (beat == HeartbeatResult.CancelRequested)
                {
                    state.CancelRequested = true;
                    await signal.CancelAsync();
                    return;
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
                return;
            }
            catch (Exception)
            {
                // A failed heartbeat is retried at the next interval; if the lease expires meanwhile, the next one reports it lost.
            }
        }
    }

    /// <summary>The stored result of a succeeded job (its outcome, the run that produced it, the revision), or null.</summary>
    public async Task<AttemptResult?> ReadStoredResultAsync(Guid jobId, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var job = await db.ImportJobs.AsNoTracking().SingleAsync(j => j.Id == jobId, cancellationToken);
        var run = await db.ImportRuns.AsNoTracking()
            .Where(r => r.ImportJobId == jobId && r.RevisionId == job.RevisionId)
            .OrderByDescending(r => r.Attempt)
            .FirstOrDefaultAsync(cancellationToken);
        var revision = await db.Revisions.AsNoTracking().SingleOrDefaultAsync(r => r.Id == job.RevisionId, cancellationToken);
        var file = await db.SourceFiles.AsNoTracking().FirstOrDefaultAsync(f => f.DatasetVersionId == job.DatasetVersionId, cancellationToken);
        if (run is null || revision is null || job.Outcome is null)
        {
            return null;
        }

        var textVersionKey = await db.TextVersions.Where(t => t.Id == revision.TextVersionId).Select(t => t.Key).SingleAsync(cancellationToken);
        var counts = (Divisions: await db.Divisions.CountAsync(d => d.RevisionId == revision.Id, cancellationToken),
            Segments: await db.Segments.CountAsync(s => s.RevisionId == revision.Id, cancellationToken));
        // The success event stores the full completion message (with the locators recorded at a first publication).
        var succeeded = await db.ImportJobEvents.AsNoTracking()
            .Where(e => e.ImportJobId == jobId && e.Kind == ImportJobEventKind.Succeeded)
            .OrderByDescending(e => e.Id).Select(e => e.Detail).FirstOrDefaultAsync(cancellationToken);
        return new AttemptResult(job.Outcome.Value, run.Id, revision.Id, textVersionKey, counts.Divisions, counts.Segments,
            revision.ContentDigest ?? string.Empty, file?.Sha256 ?? string.Empty, succeeded ?? run.Message ?? string.Empty);
    }

    public async Task<ImportJobStatus?> StatusAsync(Guid jobId, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        return await db.ImportJobs.AsNoTracking().Where(j => j.Id == jobId).Select(j => (ImportJobStatus?)j.Status).SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<bool> AnyActiveAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        return await db.ImportJobs.AnyAsync(j => j.Status == ImportJobStatus.Queued || j.Status == ImportJobStatus.Running, cancellationToken);
    }

    private sealed class HeartbeatState
    {
        public volatile bool Lost;
        public volatile bool CancelRequested;
    }
}
