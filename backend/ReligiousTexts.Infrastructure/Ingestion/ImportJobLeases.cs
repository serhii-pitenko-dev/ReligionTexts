using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Infrastructure.Persistence;
using ReligiousTexts.Infrastructure.Persistence.Configurations;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// <see cref="IImportJobLeases"/> in PostgreSQL (M08, R-37). Every time comes from the database clock
/// (<c>clock_timestamp()</c>), so workers on different hosts agree on lease expiry. Every change after a claim is one
/// conditional statement on <c>(id, lease_token, status = 'running')</c>; a worker whose lease was taken over matches no
/// row and changes nothing (fencing).
/// </summary>
internal sealed class ImportJobLeases(NpgsqlDataSource dataSource, AppDbContext db, ImportJobOptions options) : IImportJobLeases
{
    private const string Due =
        "((status = 'queued' AND next_attempt_at <= clock_timestamp()) OR (status = 'running' AND lease_expires_at <= clock_timestamp()))";

    public async Task<ClaimedJob?> ClaimAsync(string worker, TimeSpan lease, Guid? onlyJobId, CancellationToken cancellationToken)
    {
        // A loop, because a candidate may have to be closed instead of claimed (attempts used up, or cancellation requested
        // while its worker was gone); then the next candidate is tried.
        for (var guard = 0; guard < 100; guard++)
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            Candidate? candidate = null;
            await using (var select = new NpgsqlCommand(
                $"""
                SELECT id, profile_key, status, attempts, max_attempts, lease_owner, cancel_requested_at IS NOT NULL
                FROM import_job
                WHERE {Due} AND ($1::uuid IS NULL OR id = $1)
                ORDER BY next_attempt_at, created_at
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """, connection, transaction))
            {
                select.Parameters.Add(new NpgsqlParameter { Value = (object?)onlyJobId ?? DBNull.Value, NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Uuid });
                await using var reader = await select.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    candidate = new Candidate(
                        reader.GetGuid(0), reader.GetString(1), EnumText.FromText<ImportJobStatus>(reader.GetString(2)),
                        reader.GetInt32(3), reader.GetInt32(4), reader.IsDBNull(5) ? null : reader.GetString(5), reader.GetBoolean(6));
                }
            }

            if (candidate is null)
            {
                await transaction.CommitAsync(cancellationToken);
                return null;
            }

            var reclaimed = candidate.Status == ImportJobStatus.Running;
            if (candidate.CancelRequested || candidate.Attempts >= candidate.MaxAttempts)
            {
                var cancelled = candidate.CancelRequested;
                var detail = cancelled
                    ? $"Cancelled: cancellation was requested and the lease of {candidate.LeaseOwner ?? "its worker"} expired without a result."
                    : $"Failed: the lease of {candidate.LeaseOwner ?? "its worker"} expired during attempt {candidate.Attempts} of " +
                      $"{candidate.MaxAttempts}, and no attempt is left. Nothing of this job was published.";
                await ExecuteAsync(connection, transaction,
                    """
                    UPDATE import_job
                    SET status = $2, lease_owner = NULL, lease_token = NULL, lease_expires_at = NULL,
                        finished_at = clock_timestamp(), updated_at = clock_timestamp(), last_error_kind = $3, last_error = $4
                    WHERE id = $1
                    """,
                    cancellationToken, candidate.Id, cancelled ? "cancelled" : "failed", cancelled ? "cancelled" : "lease_lost", detail);
                await InsertEventAsync(connection, transaction, candidate.Id,
                    cancelled ? ImportJobEventKind.Cancelled : ImportJobEventKind.Failed, candidate.Attempts, worker, detail, cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                if (onlyJobId is not null)
                {
                    return null;
                }

                continue;
            }

            var token = Guid.NewGuid();
            await ExecuteAsync(connection, transaction,
                """
                UPDATE import_job
                SET status = 'running', attempts = attempts + 1, phase = 'preparing', lease_owner = $2, lease_token = $3,
                    lease_expires_at = clock_timestamp() + $4, heartbeat_at = clock_timestamp(), updated_at = clock_timestamp(),
                    progress_done = NULL, progress_total = NULL
                WHERE id = $1
                """,
                cancellationToken, candidate.Id, worker, token, lease);
            var attempt = candidate.Attempts + 1;
            await InsertEventAsync(connection, transaction, candidate.Id,
                reclaimed ? ImportJobEventKind.Reclaimed : ImportJobEventKind.Claimed, attempt, worker,
                reclaimed
                    ? $"Attempt {attempt} of {candidate.MaxAttempts}: taken over after the lease of {candidate.LeaseOwner} expired."
                    : $"Attempt {attempt} of {candidate.MaxAttempts} started.",
                cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new ClaimedJob(candidate.Id, candidate.ProfileKey, token, attempt, candidate.MaxAttempts, reclaimed);
        }

        throw new InvalidOperationException("Import job claim: too many jobs had to be closed in one call.");
    }

    public async Task<HeartbeatResult> HeartbeatAsync(Guid jobId, Guid leaseToken, TimeSpan lease, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            UPDATE import_job
            SET lease_expires_at = clock_timestamp() + $3, heartbeat_at = clock_timestamp(), updated_at = clock_timestamp()
            WHERE id = $1 AND lease_token = $2 AND status = 'running' AND lease_expires_at > clock_timestamp()
            RETURNING cancel_requested_at IS NOT NULL
            """, connection);
        command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = jobId });
        command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = leaseToken });
        command.Parameters.Add(new NpgsqlParameter<TimeSpan> { TypedValue = lease });
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result switch
        {
            true => HeartbeatResult.CancelRequested,
            false => HeartbeatResult.Held,
            _ => HeartbeatResult.Lost,
        };
    }

    public async Task EnsureHeldAsync(Guid jobId, Guid leaseToken, CancellationToken cancellationToken)
    {
        var (connection, transaction) = Current();

        // A transaction of an attempt never waits idle longer than the lease: if its process freezes while it holds the
        // job row, PostgreSQL ends the session, the row is released, and the job can be taken over.
        await using (var timeout = new NpgsqlCommand(
            $"SET LOCAL idle_in_transaction_session_timeout = {(long)options.Lease.TotalMilliseconds}", connection, transaction))
        {
            await timeout.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var command = new NpgsqlCommand(
            """
            SELECT 1 FROM import_job
            WHERE id = $1 AND lease_token = $2 AND status = 'running' AND lease_expires_at > clock_timestamp()
            FOR UPDATE
            """, connection, transaction);
        command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = jobId });
        command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = leaseToken });
        if (await command.ExecuteScalarAsync(cancellationToken) is null)
        {
            throw new LeaseLostException(jobId);
        }
    }

    public async Task CheckpointAsync(
        Guid jobId, Guid leaseToken, ImportJobPhase phase, int? done, int? total, Guid? revisionId, string? detail,
        CancellationToken cancellationToken)
    {
        var (connection, transaction) = Current();
        var rows = await ExecuteAsync(connection, transaction,
            """
            UPDATE import_job
            SET phase = $3, progress_done = $4, progress_total = $5, revision_id = COALESCE($6, revision_id), updated_at = clock_timestamp()
            WHERE id = $1 AND lease_token = $2 AND status = 'running'
            """,
            cancellationToken, jobId, leaseToken, EnumText.ToText(phase), done, total, revisionId);
        if (rows == 0)
        {
            throw new LeaseLostException(jobId);
        }

        if (detail is not null)
        {
            await InsertEventAsync(connection, transaction, jobId, ImportJobEventKind.Checkpoint, null, null, detail, cancellationToken);
        }
    }

    public async Task CompleteAsync(
        Guid jobId, Guid leaseToken, ImportJobOutcome outcome, Guid revisionId, string detail, CancellationToken cancellationToken)
    {
        var (connection, transaction) = Current();
        var rows = await ExecuteAsync(connection, transaction,
            """
            UPDATE import_job
            SET status = 'succeeded', outcome = $3, revision_id = $4, phase = 'done', lease_owner = NULL, lease_token = NULL,
                lease_expires_at = NULL, finished_at = clock_timestamp(), updated_at = clock_timestamp()
            WHERE id = $1 AND lease_token = $2 AND status = 'running'
            """,
            cancellationToken, jobId, leaseToken, EnumText.ToText(outcome), revisionId);
        if (rows == 0)
        {
            throw new LeaseLostException(jobId);
        }

        await InsertEventAsync(connection, transaction, jobId, ImportJobEventKind.Succeeded, null, null, detail, cancellationToken);
    }

    public async Task<ImportJobStatus?> EndAttemptAsync(
        Guid jobId, Guid leaseToken, ImportJobErrorKind kind, string error, TimeSpan retryAfter, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int attempts, maxAttempts;
        bool cancelRequested;
        await using (var select = new NpgsqlCommand(
            "SELECT attempts, max_attempts, cancel_requested_at IS NOT NULL FROM import_job WHERE id = $1 AND lease_token = $2 AND status = 'running' FOR UPDATE",
            connection, transaction))
        {
            select.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = jobId });
            select.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = leaseToken });
            await using var reader = await select.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                await reader.DisposeAsync();
                var status = await StatusAsync(connection, transaction, jobId, cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return status;
            }

            (attempts, maxAttempts, cancelRequested) = (reader.GetInt32(0), reader.GetInt32(1), reader.GetBoolean(2));
        }

        var message = ImportJob.Truncate(error);
        // A lease that expired without a takeover still names this worker, so the attempt ends here and may be retried.
        var retry = (kind is ImportJobErrorKind.Retryable or ImportJobErrorKind.TimedOut or ImportJobErrorKind.LeaseLost)
            && attempts < maxAttempts && !cancelRequested;
        var cancelled = kind == ImportJobErrorKind.Cancelled || (cancelRequested && !retry);
        string next;
        ImportJobEventKind eventKind;
        string detail;
        if (retry)
        {
            next = "queued";
            eventKind = ImportJobEventKind.RetryScheduled;
            detail = $"Attempt {attempts} of {maxAttempts} ended ({EnumText.ToText(kind)}); retry in {retryAfter.TotalSeconds:0} s. {message}";
        }
        else if (cancelled)
        {
            next = "cancelled";
            eventKind = ImportJobEventKind.Cancelled;
            detail = $"Attempt {attempts} stopped on request; nothing was published. {message}";
        }
        else
        {
            next = "failed";
            eventKind = ImportJobEventKind.Failed;
            detail = kind == ImportJobErrorKind.Permanent
                ? $"Attempt {attempts} failed with an error a retry cannot fix; nothing was published. {message}"
                : $"Attempt {attempts} of {maxAttempts} failed and no attempt is left; nothing was published. {message}";
        }

        await ExecuteAsync(connection, transaction,
            """
            UPDATE import_job
            SET status = $2, phase = CASE WHEN $2 = 'queued' THEN 'queued' ELSE phase END,
                lease_owner = NULL, lease_token = NULL, lease_expires_at = NULL,
                next_attempt_at = CASE WHEN $2 = 'queued' THEN clock_timestamp() + $3 ELSE next_attempt_at END,
                finished_at = CASE WHEN $2 = 'queued' THEN NULL ELSE clock_timestamp() END,
                last_error_kind = $4, last_error = $5, updated_at = clock_timestamp()
            WHERE id = $1
            """,
            cancellationToken, jobId, next, retryAfter, EnumText.ToText(cancelled ? ImportJobErrorKind.Cancelled : kind), message);
        await InsertEventAsync(connection, transaction, jobId, eventKind, attempts, null, detail, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return EnumText.FromText<ImportJobStatus>(next);
    }

    public async Task AddEventAsync(
        Guid jobId, ImportJobEventKind kind, int? attempt, string? worker, string detail, CancellationToken cancellationToken)
    {
        var (connection, transaction) = Current();
        await InsertEventAsync(connection, transaction, jobId, kind, attempt, worker, detail, cancellationToken);
    }

    public async Task<ImportJobStatus?> RequestCancelAsync(Guid jobId, string reason, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string? after;
        await using (var command = new NpgsqlCommand(
            """
            UPDATE import_job
            SET cancel_requested_at = COALESCE(cancel_requested_at, clock_timestamp()), cancel_reason = COALESCE(cancel_reason, $2),
                status = CASE WHEN status = 'queued' THEN 'cancelled' ELSE status END,
                finished_at = CASE WHEN status = 'queued' THEN clock_timestamp() ELSE finished_at END,
                last_error_kind = CASE WHEN status = 'queued' THEN 'cancelled' ELSE last_error_kind END,
                updated_at = clock_timestamp()
            WHERE id = $1 AND status IN ('queued', 'running')
            RETURNING status
            """, connection, transaction))
        {
            command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = jobId });
            command.Parameters.Add(new NpgsqlParameter<string> { TypedValue = ImportJob.Truncate(reason) });
            after = await command.ExecuteScalarAsync(cancellationToken) as string;
        }

        if (after is null)
        {
            var status = await StatusAsync(connection, transaction, jobId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return status;
        }

        await InsertEventAsync(connection, transaction, jobId, ImportJobEventKind.CancelRequested, null, null, $"Cancellation requested: {reason}", cancellationToken);
        if (after == "cancelled")
        {
            await InsertEventAsync(connection, transaction, jobId, ImportJobEventKind.Cancelled, null, null,
                "Cancelled before any attempt started; nothing was read or written.", cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return EnumText.FromText<ImportJobStatus>(after);
    }

    private (NpgsqlConnection Connection, NpgsqlTransaction Transaction) Current()
    {
        var transaction = db.Database.CurrentTransaction?.GetDbTransaction() as NpgsqlTransaction
            ?? throw new InvalidOperationException("This import job operation must run inside the attempt's database transaction.");
        return ((NpgsqlConnection)db.Database.GetDbConnection(), transaction);
    }

    private static async Task<ImportJobStatus?> StatusAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, Guid jobId, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("SELECT status FROM import_job WHERE id = $1", connection, transaction);
        command.Parameters.Add(new NpgsqlParameter<Guid> { TypedValue = jobId });
        return await command.ExecuteScalarAsync(cancellationToken) is string text ? EnumText.FromText<ImportJobStatus>(text) : null;
    }

    private static async Task InsertEventAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, Guid jobId, ImportJobEventKind kind, int? attempt, string? worker,
        string detail, CancellationToken cancellationToken) =>
        await ExecuteAsync(connection, transaction,
            "INSERT INTO import_job_event (import_job_id, at, kind, attempt, worker, detail) VALUES ($1, clock_timestamp(), $2, $3, $4, $5)",
            cancellationToken, jobId, EnumText.ToText(kind), attempt, worker, ImportJob.Truncate(detail));

    private static async Task<int> ExecuteAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string sql, CancellationToken cancellationToken, params object?[] values)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var value in values)
        {
            command.Parameters.Add(value switch
            {
                null => new NpgsqlParameter { Value = DBNull.Value },
                Guid g => new NpgsqlParameter<Guid> { TypedValue = g },
                string s => new NpgsqlParameter<string> { TypedValue = s },
                int i => new NpgsqlParameter<int> { TypedValue = i },
                TimeSpan t => new NpgsqlParameter<TimeSpan> { TypedValue = t },
                _ => throw new ArgumentException($"Unsupported parameter type {value.GetType().Name}."),
            });
        }

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private sealed record Candidate(
        Guid Id, string ProfileKey, ImportJobStatus Status, int Attempts, int MaxAttempts, string? LeaseOwner, bool CancelRequested);
}
