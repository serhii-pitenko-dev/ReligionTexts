using ReligiousTexts.Domain.Ingestion;

namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <summary>A job claimed by a worker: the lease token fences every later change of the job.</summary>
public sealed record ClaimedJob(Guid JobId, string ProfileKey, Guid LeaseToken, int Attempt, int MaxAttempts, bool Reclaimed);

public enum HeartbeatResult
{
    /// <summary>The lease was extended.</summary>
    Held = 1,

    /// <summary>The lease is no longer this worker's (expired and claimed, or the job finished); stop at once.</summary>
    Lost = 2,

    /// <summary>The lease was extended, and cancellation of the job was requested; stop and report it cancelled.</summary>
    CancelRequested = 3,
}

/// <summary>The lease no longer belongs to this worker; nothing more of the attempt may be written or published.</summary>
public sealed class LeaseLostException(Guid jobId)
    : Exception($"Import job {jobId}: the lease is no longer held by this worker; the attempt stopped without publishing.")
{
    public Guid JobId { get; } = jobId;
}

/// <summary>
/// The PostgreSQL job table operations of M08 (R-37, OQ-05). Implemented in Infrastructure with SQL: claims use
/// <c>FOR UPDATE SKIP LOCKED</c>, times come from the database clock, and every change after the claim names the lease
/// token (fencing), so a worker that lost its lease changes nothing. Methods marked "in the current transaction" run on
/// the scoped DbContext's connection and transaction.
/// </summary>
public interface IImportJobLeases
{
    /// <summary>
    /// Claims the oldest due job (or only <paramref name="onlyJobId"/>): a queued job whose next attempt is due, or a running
    /// job whose lease expired. A running job whose attempts are used up is failed instead of claimed. Own transaction.
    /// </summary>
    Task<ClaimedJob?> ClaimAsync(string worker, TimeSpan lease, Guid? onlyJobId, CancellationToken cancellationToken);

    /// <summary>Extends the lease. Own connection: safe to call while the attempt uses the DbContext.</summary>
    Task<HeartbeatResult> HeartbeatAsync(Guid jobId, Guid leaseToken, TimeSpan lease, CancellationToken cancellationToken);

    /// <summary>
    /// In the current transaction: locks the job row and checks that this worker still holds an unexpired lease;
    /// throws <see cref="LeaseLostException"/> otherwise. Every write transaction of an attempt starts with it.
    /// </summary>
    Task EnsureHeldAsync(Guid jobId, Guid leaseToken, CancellationToken cancellationToken);

    /// <summary>In the current transaction: records the phase and progress; throws <see cref="LeaseLostException"/> if the lease is not held.</summary>
    Task CheckpointAsync(Guid jobId, Guid leaseToken, ImportJobPhase phase, int? done, int? total, Guid? revisionId, string? detail,
        CancellationToken cancellationToken);

    /// <summary>
    /// In the current transaction (the one that publishes or records the result): the job succeeds with its outcome and
    /// revision; throws <see cref="LeaseLostException"/> if the lease is not held.
    /// </summary>
    Task CompleteAsync(Guid jobId, Guid leaseToken, ImportJobOutcome outcome, Guid revisionId, string detail, CancellationToken cancellationToken);

    /// <summary>
    /// Ends an attempt that did not succeed. A retryable kind with attempts left re-queues the job after
    /// <paramref name="retryAfter"/>; otherwise the job fails, or is cancelled for <see cref="ImportJobErrorKind.Cancelled"/>.
    /// Does nothing when the lease is no longer held. Own transaction. Returns the job's status afterwards, or null.
    /// </summary>
    Task<ImportJobStatus?> EndAttemptAsync(Guid jobId, Guid leaseToken, ImportJobErrorKind kind, string error, TimeSpan retryAfter,
        CancellationToken cancellationToken);

    /// <summary>Records an event in the current transaction (for example a discarded partial revision).</summary>
    Task AddEventAsync(Guid jobId, ImportJobEventKind kind, int? attempt, string? worker, string detail, CancellationToken cancellationToken);

    /// <summary>
    /// Requests cancellation: a queued job is cancelled at once; a running one is stopped by its worker at the next
    /// heartbeat. Own transaction. Returns the job's status afterwards, or null when no such job exists.
    /// </summary>
    Task<ImportJobStatus?> RequestCancelAsync(Guid jobId, string reason, CancellationToken cancellationToken);
}
