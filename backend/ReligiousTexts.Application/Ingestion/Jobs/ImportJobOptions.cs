namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <summary>
/// Timing of durable import jobs (M08). The defaults suit the local single-owner deployment; the isolated verification
/// shortens them through configuration (<c>ImportJobs:*</c>) to exercise expiry and retries quickly.
/// </summary>
/// <param name="Lease">How long a claim or heartbeat keeps a job leased. Another worker can take the job over once it expires.</param>
/// <param name="Heartbeat">How often a worker extends its lease; well under <paramref name="Lease"/>.</param>
/// <param name="AttemptTimeout">The longest an attempt may run before it is stopped and, while attempts remain, retried.</param>
/// <param name="MaxAttempts">Attempts per job, 1 to 10.</param>
/// <param name="RetryBase">The delay before the second attempt; it doubles per attempt up to <paramref name="RetryMax"/>.</param>
/// <param name="RetryMax">The longest delay between attempts.</param>
/// <param name="BatchSize">Segments written and committed per checkpoint.</param>
/// <param name="Poll">How often a waiting command or an idle worker looks at the job table.</param>
public sealed record ImportJobOptions(
    TimeSpan Lease,
    TimeSpan Heartbeat,
    TimeSpan AttemptTimeout,
    int MaxAttempts,
    TimeSpan RetryBase,
    TimeSpan RetryMax,
    int BatchSize,
    TimeSpan Poll)
{
    public static ImportJobOptions Default { get; } = new(
        Lease: TimeSpan.FromSeconds(60),
        Heartbeat: TimeSpan.FromSeconds(15),
        AttemptTimeout: TimeSpan.FromMinutes(30),
        MaxAttempts: 3,
        RetryBase: TimeSpan.FromSeconds(10),
        RetryMax: TimeSpan.FromMinutes(5),
        BatchSize: 250,
        Poll: TimeSpan.FromSeconds(1));

    /// <summary>Throws when the values cannot work together (for example a heartbeat slower than the lease).</summary>
    public ImportJobOptions Validated()
    {
        if (Lease < TimeSpan.FromSeconds(5) || Heartbeat <= TimeSpan.Zero || Heartbeat * 2 > Lease)
        {
            throw new InvalidOperationException("ImportJobs: the lease must be at least 5 s and at least twice the heartbeat interval.");
        }

        if (MaxAttempts is < 1 or > 10 || BatchSize is < 1 or > 10_000 || AttemptTimeout <= TimeSpan.Zero
            || RetryBase < TimeSpan.Zero || RetryMax < RetryBase || Poll <= TimeSpan.Zero)
        {
            throw new InvalidOperationException(
                "ImportJobs: MaxAttempts must be 1–10, BatchSize 1–10000, and the timeout, retry delays and poll interval positive.");
        }

        return this;
    }

    /// <summary>The delay after a failed attempt <paramref name="attempt"/> (1-based): base · 2^(attempt−1), at most the maximum.</summary>
    public TimeSpan RetryDelay(int attempt)
    {
        var factor = Math.Pow(2, Math.Clamp(attempt - 1, 0, 20));
        var delay = TimeSpan.FromTicks((long)Math.Min(RetryBase.Ticks * factor, RetryMax.Ticks));
        return delay;
    }
}
