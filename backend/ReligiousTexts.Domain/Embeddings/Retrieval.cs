namespace ReligiousTexts.Domain.Embeddings;

/// <summary>A vector retrieval method (M11: exact cosine top 10 in each other work), identified by the SHA-256 of its parameters.</summary>
public sealed class RetrievalMethod
{
    private RetrievalMethod()
    {
    }

    public short Id { get; private set; }

    public string MethodSha256 { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    /// <summary>The parameters (JSON object).</summary>
    public string Params { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>
/// One ranked candidate of a retrieval method for a source unit under one encoding configuration: a target unit in
/// another work, its rank within that work and overall, and the raw cosine score. A score is comparable only within its
/// configuration. M11 task 001 kept these as the baseline of the contextual method.
/// </summary>
public sealed class SimilarityCandidate
{
    private SimilarityCandidate()
    {
    }

    public short EncodingConfigId { get; private set; }

    public short RetrievalMethodId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public long TargetSegmentId { get; private set; }

    /// <summary>The target's work (catalogue id).</summary>
    public Guid TargetWorkId { get; private set; }

    public short RankInWork { get; private set; }

    /// <summary>The rank among all candidates of the source, set for the overall top 10 only.</summary>
    public short? OverallRank { get; private set; }

    public double Score { get; private set; }

    public Guid RunId { get; private set; }
}

/// <summary>That a source unit was retrieved by a method and configuration, with its candidate count (0 is a real result).</summary>
public sealed class SimilarityCandidateSource
{
    private SimilarityCandidateSource()
    {
    }

    public short EncodingConfigId { get; private set; }

    public short RetrievalMethodId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public int CandidateCount { get; private set; }

    public Guid RunId { get; private set; }
}

/// <summary>The nearest units of a source unit in each other work (ranks 1–3) under one segment configuration (M11 relation statistics).</summary>
public sealed class SegmentNeighbor
{
    private SegmentNeighbor()
    {
    }

    public short EncodingConfigId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public Guid TargetWorkId { get; private set; }

    public short RankInWork { get; private set; }

    public long TargetSegmentId { get; private set; }

    public double Score { get; private set; }

    public Guid RunId { get; private set; }
}

/// <summary>The mean cosine of a context span to its nearest spans of other works under one context configuration (M11 relation statistics).</summary>
public sealed class SpanNeighborhood
{
    private SpanNeighborhood()
    {
    }

    public short ContextEncodingConfigId { get; private set; }

    public short ContextMethodId { get; private set; }

    public long ContextSpanId { get; private set; }

    public short K { get; private set; }

    public double MeanScore { get; private set; }

    public Guid RunId { get; private set; }
}
