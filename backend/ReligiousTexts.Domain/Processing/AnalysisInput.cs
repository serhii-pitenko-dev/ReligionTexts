using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.Processing;

/// <summary>
/// A published, immutable revision admitted to local analysis (schema <c>processing</c>, M12.1, D-127). The revision's
/// segments in <c>public</c> stay the only text: analysis rows refer to them and never copy them. The content digest and
/// segment count are the revision's identity at admission and must equal the revision's own; a new revision is admitted
/// separately and gets its own analysis, while the analysis of an older revision stays attached to that revision.
/// </summary>
/// <remarks>
/// Rows are written by the reviewed migration tooling and, later, by the local analysis executor; the application only
/// reads them. Deleting a revision that has analysis is refused by the foreign keys (<c>ON DELETE RESTRICT</c>).
/// </remarks>
public sealed class AnalysisInputRevision
{
    // EF Core materializes through this constructor; rows are written outside the application.
    private AnalysisInputRevision()
    {
    }

    public Guid RevisionId { get; private set; }

    /// <summary>The revision's SHA-256 content digest at admission (lowercase hex), equal to <c>text_version_revision.content_digest</c>.</summary>
    public string ContentDigest { get; private set; } = null!;

    /// <summary>The revision's segment count at admission.</summary>
    public int SegmentCount { get; private set; }

    /// <summary>The position of the revision in the analyzed set (M11: Matthew 1, Mark 2, Luke 3, John 4), for display order.</summary>
    public int ScopeOrder { get; private set; }

    public DateTimeOffset AdmittedAt { get; private set; }
}

/// <summary>
/// The owner authorization that an admitted revision was analyzed under, per use (D-094, D-121): for example the
/// <see cref="UsageType.Embeddings"/> authorization of its dataset. It records the authorization relied on; whether a
/// result may be shown is still decided by the current verdict when it is read.
/// </summary>
public sealed class AnalysisInputAuthorization
{
    private AnalysisInputAuthorization()
    {
    }

    public Guid RevisionId { get; private set; }

    public UsageType Use { get; private set; }

    public Guid AuthorizationId { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }
}

/// <summary>
/// One canonical segment admitted to analysis: the unit every embedding, candidate, judgment and relation refers to. It
/// holds no text: the model input is derived from the segment's stored text by the input form of the configuration that
/// used it (M11: <c>rt-chars v1</c>), and its hash is kept with the result.
/// </summary>
public sealed class AnalysisUnit
{
    private AnalysisUnit()
    {
    }

    /// <summary>The segment's id in <c>public.segment</c>.</summary>
    public long SegmentId { get; private set; }

    /// <summary>The segment's revision, which must be an admitted revision (composite foreign keys enforce both).</summary>
    public Guid RevisionId { get; private set; }
}
