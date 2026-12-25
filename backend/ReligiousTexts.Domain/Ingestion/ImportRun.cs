using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Ingestion;

public enum ImportRunStatus
{
    /// <summary>The run has started and has not finished.</summary>
    Running = 1,

    /// <summary>The run created and published a revision. Recorded in the same transaction as the publication.</summary>
    Succeeded = 2,

    /// <summary>The same dataset version, adapter version and configuration were already published; nothing was created.</summary>
    Unchanged = 3,

    /// <summary>The run stopped with an error. No content of the run was published.</summary>
    Failed = 4,

    /// <summary>
    /// The run was interrupted (for example the process was killed) and was found unfinished by a later run, which
    /// checked that no revision of it was published.
    /// </summary>
    Abandoned = 5,
}

/// <summary>
/// One execution of a source adapter for one dataset version and import configuration (DOMAIN_MODEL §5.7). It records
/// the outcome, including failures, so an import's history stays explainable. Content of a failed or abandoned run
/// is never published: a run whose revision is published is <see cref="ImportRunStatus.Succeeded"/>, or is corrected
/// to it by <see cref="ReconcilePublished"/>.
/// </summary>
public sealed class ImportRun
{
    // EF Core materializes through this constructor; Start sets every property.
    private ImportRun()
    {
    }

    public Guid Id { get; private set; }

    public Guid DatasetVersionId { get; private set; }

    /// <summary>The import profile, for example <c>ebible-russyn-john</c>.</summary>
    public string ConfigurationKey { get; private set; } = null!;

    /// <summary>The effective import configuration as JSON.</summary>
    public string Configuration { get; private set; } = null!;

    public string AdapterId { get; private set; } = null!;

    public string AdapterVersion { get; private set; } = null!;

    public ImportRunStatus Status { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    /// <summary>The revision the run published, or found already published.</summary>
    public Guid? RevisionId { get; private set; }

    public int? DivisionCount { get; private set; }

    public int? SegmentCount { get; private set; }

    /// <summary>The outcome or failure message, without secrets.</summary>
    public string? Message { get; private set; }

    /// <summary>The durable job this run is an attempt of (M08); null for runs before import jobs existed.</summary>
    public Guid? ImportJobId { get; private set; }

    /// <summary>The attempt number within the job, from 1; null without a job.</summary>
    public int? Attempt { get; private set; }

    public static ImportRun Start(
        Guid datasetVersionId, string configurationKey, string configuration, string adapterId, string adapterVersion,
        DateTimeOffset startedAt, Guid? importJobId = null, int? attempt = null)
    {
        if ((importJobId is null) != (attempt is null) || attempt < 1)
        {
            throw new DomainInvariantException("An import run is an attempt of a job only with a job and an attempt number from 1.");
        }

        return new ImportRun
        {
            Id = Guid.CreateVersion7(),
            DatasetVersionId = datasetVersionId,
            ConfigurationKey = Guard.Key(configurationKey, "An import configuration key"),
            Configuration = Guard.NotBlank(configuration, "An import configuration"),
            AdapterId = Guard.Key(adapterId, "An adapter id"),
            AdapterVersion = Guard.Key(adapterVersion, "An adapter version"),
            Status = ImportRunStatus.Running,
            StartedAt = Guard.Timestamp(startedAt, "The start time"),
            ImportJobId = importJobId,
            Attempt = attempt,
        };
    }

    public void Succeed(Guid revisionId, int divisionCount, int segmentCount, DateTimeOffset finishedAt)
    {
        Finish(ImportRunStatus.Succeeded, $"Published revision {revisionId}.", finishedAt);
        RevisionId = revisionId;
        DivisionCount = Guard.Positive(divisionCount, "A division count");
        SegmentCount = Guard.Positive(segmentCount, "A segment count");
    }

    /// <summary>
    /// The run created and validated a revision that is held for an owner decision, because another revision of the text
    /// version is published (M08). Nothing was published.
    /// </summary>
    public void SucceedHeld(
        Guid revisionId, Guid publishedRevisionId, bool sameContent, int divisionCount, int segmentCount, DateTimeOffset finishedAt)
    {
        Finish(ImportRunStatus.Succeeded,
            $"Validated revision {revisionId} and held it: revision {publishedRevisionId} stays published until the owner " +
            "decides to publish the new one (import publish) or to reject it (import reject). " +
            (sameContent
                ? "Its content digest equals the published revision's: only the source package (dataset version) differs."
                : "Its content differs from the published revision's."),
            finishedAt);
        RevisionId = revisionId;
        DivisionCount = Guard.Positive(divisionCount, "A division count");
        SegmentCount = Guard.Positive(segmentCount, "A segment count");
    }

    public void CompleteUnchanged(Guid revisionId, string message, DateTimeOffset finishedAt)
    {
        Finish(ImportRunStatus.Unchanged, message, finishedAt);
        RevisionId = revisionId;
    }

    public void Fail(string message, DateTimeOffset finishedAt) => Finish(ImportRunStatus.Failed, message, finishedAt);

    public void Abandon(string message, DateTimeOffset finishedAt) => Finish(ImportRunStatus.Abandoned, message, finishedAt);

    /// <summary>
    /// Corrects a run whose revision is published although the run is recorded as running, failed or abandoned. Before
    /// 2026-10-26 success was recorded after the publication had committed, so an error or a stopped process in between
    /// left such a run. The run becomes <see cref="ImportRunStatus.Succeeded"/>, finished when the revision was
    /// published; the earlier status and message stay in the message.
    /// </summary>
    public void ReconcilePublished(
        Guid revisionId, int divisionCount, int segmentCount, DateTimeOffset publishedAt, DateTimeOffset reconciledAt)
    {
        if (Status is not (ImportRunStatus.Running or ImportRunStatus.Failed or ImportRunStatus.Abandoned))
        {
            throw new DomainInvariantException($"Import run {Id} is {Status}; only a running, failed or abandoned run can be reconciled.");
        }

        var earlier = Message is null ? Status.ToString() : $"{Status}: {Message}";
        var message = $"Published revision {revisionId}. Reconciled at {reconciledAt.UtcDateTime:yyyy-MM-dd HH:mm:ss} UTC " +
            $"from the stored publication; the run had been recorded as {earlier}";
        Message = message.Length <= 4000 ? message : message[..4000];
        FinishedAt = Guard.Timestamp(publishedAt, "The publication time");
        Status = ImportRunStatus.Succeeded;
        RevisionId = revisionId;
        DivisionCount = Guard.Positive(divisionCount, "A division count");
        SegmentCount = Guard.Positive(segmentCount, "A segment count");
    }

    private void Finish(ImportRunStatus status, string message, DateTimeOffset finishedAt)
    {
        if (Status != ImportRunStatus.Running)
        {
            throw new DomainInvariantException($"Import run {Id} is {Status}; only a running import can finish.");
        }

        Message = Guard.NotBlank(message, "An import message");
        FinishedAt = Guard.Timestamp(finishedAt, "The finish time");
        Status = status;
    }
}
