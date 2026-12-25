namespace ReligiousTexts.Domain.Processing;

/// <summary>
/// One run of a local analysis step (schema <c>processing</c>, M12.1, D-127): encoding, retrieval, contextual retrieval,
/// NLI judging, neighbourhood statistics or relation building. Every result row names the run that wrote it, so the
/// configuration, timing and outcome of a result can be traced. The M11 runs keep their ids.
/// </summary>
/// <remarks>
/// A run names exactly the configuration its kind needs (a check constraint): an encoding configuration for
/// <see cref="AnalysisRunKind.Encode"/>, also a retrieval method for <see cref="AnalysisRunKind.Retrieve"/>, a relation
/// method for <see cref="AnalysisRunKind.Judge"/>, and both an encoding configuration and a relation method for the
/// others. Rows written by an interrupted run are valid results of that run (M11 resumed interrupted runs without
/// duplicates). The future local executor of D-135/D-136 is not implemented here.
/// </remarks>
public sealed class AnalysisRun
{
    private AnalysisRun()
    {
    }

    public Guid Id { get; private set; }

    public AnalysisRunKind Kind { get; private set; }

    public AnalysisRunStatus Status { get; private set; }

    public short? EncodingConfigId { get; private set; }

    public short? RetrievalMethodId { get; private set; }

    public short? RelationMethodId { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    public int? RowsPlanned { get; private set; }

    public int RowsWritten { get; private set; }

    /// <summary>The run's own measurements and environment notes (JSON object), as recorded by the job.</summary>
    public string Details { get; private set; } = null!;

    /// <summary>Where the run was ordered, for example a Bridge run id; null for runs of the future local executor.</summary>
    public string? ExternalReference { get; private set; }
}

public enum AnalysisRunKind
{
    Encode,
    Retrieve,
    RetrieveContext,
    Judge,
    Relate,
    Neighbors,
}

public enum AnalysisRunStatus
{
    Running,
    Completed,
    Failed,
    Interrupted,
}

/// <summary>
/// A completed transfer of an existing analysis store into these schemas (M12.1): its source, the source's schema
/// version and system identifier, the manifest hash of the exported data and the row counts. It makes the transfer
/// idempotent (one row per source) and keeps its lineage.
/// </summary>
public sealed class AnalysisImport
{
    private AnalysisImport()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>The source store, for example <c>rt_m11_analysis</c>; unique.</summary>
    public string SourceKey { get; private set; } = null!;

    public string SourceSystemIdentifier { get; private set; } = null!;

    public int SourceSchemaVersion { get; private set; }

    /// <summary>SHA-256 of the export manifest that was loaded (lowercase hex).</summary>
    public string ManifestSha256 { get; private set; } = null!;

    /// <summary>Row counts per target table (JSON object).</summary>
    public string RowCounts { get; private set; } = null!;

    /// <summary>Source facts kept for lineage, such as the source authorization snapshot (JSON object).</summary>
    public string Details { get; private set; } = null!;

    public DateTimeOffset ImportedAt { get; private set; }
}
