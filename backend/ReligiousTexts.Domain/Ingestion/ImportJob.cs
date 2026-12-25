using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Ingestion;

public enum ImportJobStatus
{
    /// <summary>Waiting to be claimed, at or after <see cref="ImportJob.NextAttemptAt"/>.</summary>
    Queued = 1,

    /// <summary>Claimed by a worker that holds a lease; an expired lease makes the job claimable again.</summary>
    Running = 2,

    /// <summary>Finished with an <see cref="ImportJobOutcome"/>; recorded in the same transaction as its result.</summary>
    Succeeded = 3,

    /// <summary>Finished without a result: a permanent error, or every attempt used.</summary>
    Failed = 4,

    /// <summary>Stopped on request before it finished; nothing of it was published.</summary>
    Cancelled = 5,
}

public enum ImportJobOutcome
{
    /// <summary>A new revision was published as the text version's first revision.</summary>
    Published = 1,

    /// <summary>The same input was already published (or already held); nothing new was created.</summary>
    Unchanged = 2,

    /// <summary>
    /// A new revision was validated and is held: another revision of the text version is published, and replacing it
    /// needs an explicit owner decision (<c>import publish</c>).
    /// </summary>
    Held = 3,
}

/// <summary>What ended an attempt that did not succeed.</summary>
public enum ImportJobErrorKind
{
    /// <summary>A transient error (network, I/O, database connection, timeout); the job is retried while attempts remain.</summary>
    Retryable = 1,

    /// <summary>An error that a retry cannot fix (format, rights, hash, configuration); the job fails at once.</summary>
    Permanent = 2,

    /// <summary>The worker lost its lease (expired or taken over); the attempt stopped and published nothing.</summary>
    LeaseLost = 3,

    /// <summary>The attempt exceeded its time limit; retried while attempts remain.</summary>
    TimedOut = 4,

    /// <summary>Stopped on request.</summary>
    Cancelled = 5,
}

/// <summary>The checkpoint of a job: the last phase it reached (progress, IMP-07).</summary>
public enum ImportJobPhase
{
    Queued = 1,
    Preparing = 2,
    Parsing = 3,
    Writing = 4,
    Validating = 5,
    Publishing = 6,
    Done = 7,
}

/// <summary>
/// A durable import job (R-37, OQ-05, IMP-07): one import profile applied to one dataset version, claimed by one worker
/// at a time under a lease, retried a bounded number of times. Each attempt is an <see cref="ImportRun"/>. A job is an
/// operational record: running the same input again creates a new job, never a new corpus revision.
/// </summary>
/// <remarks>
/// <para>
/// The row is created here. Every later change (claim, heartbeat, checkpoint, retry, finish, cancel) is a single
/// conditional SQL statement in Infrastructure that names the lease token it holds (fencing), so a worker that has lost
/// its lease changes nothing. The publication and the job's success share one transaction. Check constraints in the
/// database keep the status, outcome and lease columns consistent.
/// </para>
/// <para>
/// <see cref="IdempotencyKey"/> is the SHA-256 of the canonical import input (profile semantics, adapter and version,
/// dataset version, source file hash), so a job is the same job only when everything that decides the content is the same.
/// </para>
/// </remarks>
public sealed class ImportJob
{
    public const int MaxErrorLength = 4000;

    // EF Core materializes through this constructor; Enqueue sets every property.
    private ImportJob()
    {
    }

    public Guid Id { get; private set; }

    public string ProfileKey { get; private set; } = null!;

    /// <summary>The dataset version the job imports, fixed when it is enqueued.</summary>
    public Guid DatasetVersionId { get; private set; }

    public string IdempotencyKey { get; private set; } = null!;

    /// <summary>The canonical import input as JSON; an attempt refuses to run when the curated profile now differs.</summary>
    public string Configuration { get; private set; } = null!;

    public ImportJobStatus Status { get; private set; }

    public ImportJobOutcome? Outcome { get; private set; }

    public ImportJobPhase Phase { get; private set; }

    public int Attempts { get; private set; }

    public int MaxAttempts { get; private set; }

    /// <summary>Who holds the lease (host and process), for display only; the token is the fence.</summary>
    public string? LeaseOwner { get; private set; }

    public Guid? LeaseToken { get; private set; }

    public DateTimeOffset? LeaseExpiresAt { get; private set; }

    public DateTimeOffset? HeartbeatAt { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public DateTimeOffset? CancelRequestedAt { get; private set; }

    public string? CancelReason { get; private set; }

    public int? ProgressDone { get; private set; }

    public int? ProgressTotal { get; private set; }

    /// <summary>The revision of the current or last attempt (in progress, published, held, or found unchanged).</summary>
    public Guid? RevisionId { get; private set; }

    public ImportJobErrorKind? LastErrorKind { get; private set; }

    public string? LastError { get; private set; }

    /// <summary>What asked for the job, for example <c>import</c>, <c>jobs enqueue</c> or <c>batch run</c>.</summary>
    public string RequestedBy { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    public bool IsActive => Status is ImportJobStatus.Queued or ImportJobStatus.Running;

    public static ImportJob Enqueue(
        string profileKey, Guid datasetVersionId, string idempotencyKey, string configuration, int maxAttempts,
        string requestedBy, DateTimeOffset now)
    {
        if (maxAttempts is < 1 or > 10)
        {
            throw new DomainInvariantException("An import job allows 1 to 10 attempts.");
        }

        var at = Guard.Timestamp(now, "The enqueue time");
        return new ImportJob
        {
            Id = Guid.CreateVersion7(),
            ProfileKey = Guard.Key(profileKey, "An import profile key"),
            DatasetVersionId = datasetVersionId,
            IdempotencyKey = Guard.Sha256(idempotencyKey, "An idempotency key"),
            Configuration = Guard.NotBlank(configuration, "An import configuration"),
            Status = ImportJobStatus.Queued,
            Phase = ImportJobPhase.Queued,
            Attempts = 0,
            MaxAttempts = maxAttempts,
            NextAttemptAt = at,
            RequestedBy = Guard.NotBlank(requestedBy, "The requester of an import job"),
            CreatedAt = at,
            UpdatedAt = at,
        };
    }

    public static string Truncate(string message) => message.Length <= MaxErrorLength ? message : message[..MaxErrorLength];
}

/// <summary>Kinds of entries in a job's status history (DATA-10).</summary>
public enum ImportJobEventKind
{
    Enqueued = 1,
    Claimed = 2,
    Reclaimed = 3,
    Checkpoint = 4,
    PartialDiscarded = 5,
    RetryScheduled = 6,
    Succeeded = 7,
    Failed = 8,
    CancelRequested = 9,
    Cancelled = 10,
    LeaseLost = 11,
    Recovered = 12,
}

/// <summary>One entry of a job's status history (DATA-10): written by the statements that change the job.</summary>
public sealed class ImportJobEvent
{
    private ImportJobEvent()
    {
    }

    public long Id { get; private set; }

    public Guid ImportJobId { get; private set; }

    public DateTimeOffset At { get; private set; }

    public ImportJobEventKind Kind { get; private set; }

    public int? Attempt { get; private set; }

    public string? Worker { get; private set; }

    public string Detail { get; private set; } = null!;

    public static ImportJobEvent Create(Guid jobId, DateTimeOffset at, ImportJobEventKind kind, int? attempt, string? worker, string detail) => new()
    {
        ImportJobId = jobId,
        At = Guard.Timestamp(at, "The event time"),
        Kind = Guard.Defined(kind, "The event kind"),
        Attempt = attempt,
        Worker = worker,
        Detail = ImportJob.Truncate(Guard.NotBlank(detail, "An event detail")),
    };
}
