using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Ingestion.Jobs;
using ReligiousTexts.Domain.Ingestion;

namespace ReligiousTexts.Application.Ingestion.Commands;

/// <summary>
/// Imports one work from the acquired package of a curated source, as a durable import job run in the foreground
/// (M08, R-37): queue the job (or join the active job with the same input), then run its attempts here until it finishes,
/// waiting for retries and for another worker's lease. The import itself is <see cref="ImportAttempt"/>.
/// </summary>
/// <remarks>
/// Outcomes: <c>Succeeded</c> (published as the text version's first revision), <c>Unchanged</c> (the same input is
/// already published or held) and <c>Held</c> (a different input was validated and waits for the owner's decision; the
/// published revision stays current). A failed or cancelled job throws with its last error; the job and its runs keep
/// the history.
/// </remarks>
public sealed record ImportTextVersion(string ProfileKey, string RequestedBy = "import") : ICommand<ImportTextVersionResult>;

/// <param name="Outcome"><c>Succeeded</c>, <c>Unchanged</c> or <c>Held</c>. Failures throw.</param>
public sealed record ImportTextVersionResult(
    string Outcome,
    Guid ImportRunId,
    Guid RevisionId,
    string TextVersionKey,
    int DivisionCount,
    int SegmentCount,
    string ContentDigest,
    string SourceFileSha256,
    string Message,
    Guid JobId,
    bool JoinedExistingJob,
    IReadOnlyList<string> Attempts);

internal sealed class ImportTextVersionHandler(ImportJobQueue queue, ImportJobProcessor processor)
    : IRequestHandler<ImportTextVersion, ImportTextVersionResult>
{
    public async Task<ImportTextVersionResult> Handle(ImportTextVersion request, CancellationToken cancellationToken)
    {
        var job = await queue.EnqueueAsync(request.ProfileKey, request.RequestedBy, cancellationToken);
        var worker = ImportJobProcessor.WorkerName("cli-import");
        var attempts = await processor.RunToEndAsync(job.JobId, worker, TimeSpan.FromHours(2), cancellationToken);
        var log = attempts.Select(Describe).ToList();

        // The result of this call's last attempt, or, when another worker finished the joined job, the stored result.
        var result = attempts.LastOrDefault(a => a.Result is not null)?.Result
            ?? (await processor.StatusAsync(job.JobId, cancellationToken) == ImportJobStatus.Succeeded
                ? await processor.ReadStoredResultAsync(job.JobId, cancellationToken)
                : null);
        if (result is not null)
        {
            return new ImportTextVersionResult(
                result.Outcome == ImportJobOutcome.Published ? "Succeeded" : result.Outcome.ToString(),
                result.ImportRunId, result.RevisionId, result.TextVersionKey, result.DivisionCount, result.SegmentCount,
                result.ContentDigest, result.SourceFileSha256, result.Message, job.JobId, job.Joined, log);
        }

        var last = attempts.LastOrDefault();
        throw new DomainRuleException(
            last is null
                ? $"Import job {job.JobId} for '{job.ProfileKey}' did not finish in this call (another worker holds it, or it waits for a retry). " +
                  $"See 'jobs status {job.JobId}'."
                : $"Import job {job.JobId} for '{job.ProfileKey}' ended {last.StatusAfter?.ToString() ?? "in an unknown state"} after attempt " +
                  $"{last.Attempt} of {last.MaxAttempts} ({last.ErrorKind}): {last.Error} Attempts: {string.Join(" / ", log)}");
    }

    internal static string Describe(ProcessedAttempt a) =>
        $"attempt {a.Attempt}/{a.MaxAttempts}{(a.Reclaimed ? " (taken over)" : "")}: " +
        (a.Result is { } r ? $"{r.Outcome}, revision {r.RevisionId}" : $"{a.ErrorKind} → job {a.StatusAfter}: {a.Error}");
}
