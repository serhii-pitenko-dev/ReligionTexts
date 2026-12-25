using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Domain.Ingestion;

namespace ReligiousTexts.Application.Ingestion.Commands;

/// <summary>Queues an import job without running it (<c>jobs enqueue</c>); a worker (<c>jobs work</c> or the hosted worker) runs it.</summary>
public sealed record EnqueueImportJob(string ProfileKey) : ICommand<EnqueuedJob>;

internal sealed class EnqueueImportJobHandler(ImportJobQueue queue) : IRequestHandler<EnqueueImportJob, EnqueuedJob>
{
    public Task<EnqueuedJob> Handle(EnqueueImportJob request, CancellationToken cancellationToken) =>
        queue.EnqueueAsync(request.ProfileKey, "jobs enqueue", cancellationToken);
}

/// <summary>
/// Runs due import jobs in this process (<c>jobs work</c>): until no job is queued or running when
/// <see cref="UntilIdle"/>, otherwise until the process is stopped.
/// </summary>
public sealed record ProcessImportJobs(bool UntilIdle) : ICommand<ProcessImportJobsResult>;

public sealed record ProcessImportJobsResult(string Worker, IReadOnlyList<string> Attempts);

internal sealed class ProcessImportJobsHandler(ImportJobProcessor processor) : IRequestHandler<ProcessImportJobs, ProcessImportJobsResult>
{
    public async Task<ProcessImportJobsResult> Handle(ProcessImportJobs request, CancellationToken cancellationToken)
    {
        var worker = ImportJobProcessor.WorkerName("cli-worker");
        IReadOnlyList<ProcessedAttempt> attempts;
        try
        {
            attempts = await processor.WorkAsync(worker, request.UntilIdle, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            attempts = [];
        }

        return new ProcessImportJobsResult(worker, attempts.Select(a => $"job {a.JobId} ({a.ProfileKey}) {ImportTextVersionHandler.Describe(a)}").ToList());
    }
}

/// <summary>
/// Requests cancellation of an import job (<c>jobs cancel</c>): a queued job is cancelled at once; a running job is stopped
/// by its worker at the next heartbeat, its unfinished revision discarded. A published or held result is never undone.
/// </summary>
public sealed record CancelImportJob(Guid JobId, string Reason) : ICommand<CancelImportJobResult>;

public sealed record CancelImportJobResult(Guid JobId, string Status, string Message);

internal sealed class CancelImportJobHandler(IImportJobLeases leases) : IRequestHandler<CancelImportJob, CancelImportJobResult>
{
    public async Task<CancelImportJobResult> Handle(CancelImportJob request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new DomainRuleException("A cancellation needs a reason (--reason).");
        }

        var status = await leases.RequestCancelAsync(request.JobId, request.Reason, cancellationToken)
            ?? throw new NotFoundException($"Import job {request.JobId} does not exist.");
        var message = status switch
        {
            ImportJobStatus.Cancelled => "The job is cancelled.",
            ImportJobStatus.Running => "Cancellation is requested; the worker stops the attempt at its next heartbeat and discards its unfinished revision.",
            _ => $"The job had already finished ({status}); nothing was changed.",
        };
        return new CancelImportJobResult(request.JobId, status.ToString(), message);
    }
}

/// <summary>Import jobs with their status history and attempts (<c>jobs status</c>, IMP-07, DATA-10).</summary>
/// <param name="JobId">One job, or null for the most recent jobs.</param>
public sealed record GetImportJobs(Guid? JobId, int Limit = 20) : IQuery<IReadOnlyList<ImportJobView>>;

public sealed record ImportJobView(
    Guid Id,
    string Profile,
    string Status,
    string? Outcome,
    string Phase,
    int? ProgressDone,
    int? ProgressTotal,
    int Attempts,
    int MaxAttempts,
    string? LeaseOwner,
    DateTimeOffset? LeaseExpiresAt,
    DateTimeOffset? HeartbeatAt,
    DateTimeOffset NextAttemptAt,
    DateTimeOffset? CancelRequestedAt,
    Guid DatasetVersionId,
    Guid? RevisionId,
    string? LastErrorKind,
    string? LastError,
    string RequestedBy,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FinishedAt,
    IReadOnlyList<ImportJobEventView> Events,
    IReadOnlyList<ImportJobRunView> Runs);

public sealed record ImportJobEventView(DateTimeOffset At, string Kind, int? Attempt, string? Worker, string Detail);

public sealed record ImportJobRunView(Guid Id, int? Attempt, string Status, Guid? RevisionId, int? Segments, DateTimeOffset StartedAt, DateTimeOffset? FinishedAt, string? Message);

internal sealed class GetImportJobsHandler(IAppDbContext db) : IRequestHandler<GetImportJobs, IReadOnlyList<ImportJobView>>
{
    public async Task<IReadOnlyList<ImportJobView>> Handle(GetImportJobs request, CancellationToken cancellationToken)
    {
        var query = db.ImportJobs.AsNoTracking();
        var jobs = request.JobId is { } id
            ? await query.Where(j => j.Id == id).ToListAsync(cancellationToken)
            : await query.OrderByDescending(j => j.CreatedAt).Take(Math.Clamp(request.Limit, 1, 200)).ToListAsync(cancellationToken);
        if (request.JobId is not null && jobs.Count == 0)
        {
            throw new NotFoundException($"Import job {request.JobId} does not exist.");
        }

        var ids = jobs.Select(j => j.Id).ToList();
        var events = await db.ImportJobEvents.AsNoTracking().Where(e => ids.Contains(e.ImportJobId)).OrderBy(e => e.Id).ToListAsync(cancellationToken);
        var runs = await db.ImportRuns.AsNoTracking().Where(r => r.ImportJobId != null && ids.Contains(r.ImportJobId.Value))
            .OrderBy(r => r.Attempt).ToListAsync(cancellationToken);
        return jobs.Select(j => new ImportJobView(
            j.Id, j.ProfileKey, j.Status.ToString(), j.Outcome?.ToString(), j.Phase.ToString(), j.ProgressDone, j.ProgressTotal, j.Attempts,
            j.MaxAttempts, j.LeaseOwner, j.LeaseExpiresAt, j.HeartbeatAt, j.NextAttemptAt, j.CancelRequestedAt, j.DatasetVersionId,
            j.RevisionId, j.LastErrorKind?.ToString(), j.LastError, j.RequestedBy, j.CreatedAt, j.FinishedAt,
            events.Where(e => e.ImportJobId == j.Id).Select(e => new ImportJobEventView(e.At, e.Kind.ToString(), e.Attempt, e.Worker, e.Detail)).ToList(),
            runs.Where(r => r.ImportJobId == j.Id)
                .Select(r => new ImportJobRunView(r.Id, r.Attempt, r.Status.ToString(), r.RevisionId, r.SegmentCount, r.StartedAt, r.FinishedAt, r.Message))
                .ToList())).ToList();
    }
}
