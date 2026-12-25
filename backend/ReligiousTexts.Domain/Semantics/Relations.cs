namespace ReligiousTexts.Domain.Semantics;

/// <summary>
/// A relation method (M11 task 003): how candidate pools are fused from verse and context scores, which NLI checks a
/// pair must pass, and the group sizes; identified by the SHA-256 of its parameters. Its results are model proposals,
/// labeled as AI output, never relations established by research (D-110).
/// </summary>
public sealed class RelationMethod
{
    private RelationMethod()
    {
    }

    public short Id { get; private set; }

    public string MethodSha256 { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public short ContextMethodId { get; private set; }

    public short ClassifierConfigId { get; private set; }

    /// <summary>The parameters (JSON object): fusion weight, pools, thresholds, group limit, the judges by model key.</summary>
    public string Params { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>One member of a relation method's candidate pool for a source unit under one segment configuration.</summary>
public sealed class ContextCandidate
{
    private ContextCandidate()
    {
    }

    public short EncodingConfigId { get; private set; }

    public short RelationMethodId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public long TargetSegmentId { get; private set; }

    public Guid TargetWorkId { get; private set; }

    public short PoolRank { get; private set; }

    public double FusedScore { get; private set; }

    public double VerseScore { get; private set; }

    public double ContextScore { get; private set; }

    public Guid RunId { get; private set; }
}

/// <summary>
/// A proposed relation of a source unit to a target unit (similar or opposite meaning, ranks 1–3) by a relation method
/// under one segment configuration, with the scores and the checks it passed (<see cref="Evidence"/>, JSON).
/// </summary>
public sealed class PassageRelation
{
    private PassageRelation()
    {
    }

    public short EncodingConfigId { get; private set; }

    public short RelationMethodId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public long TargetSegmentId { get; private set; }

    public Guid TargetWorkId { get; private set; }

    public PassageRelationKind Kind { get; private set; }

    public short Rank { get; private set; }

    public double FusedScore { get; private set; }

    public double VerseScore { get; private set; }

    public double ContextScore { get; private set; }

    public short PoolRank { get; private set; }

    public string Evidence { get; private set; } = null!;

    public Guid RunId { get; private set; }
}

public enum PassageRelationKind
{
    Similar,
    Opposite,
}

/// <summary>
/// That a relation method examined a source unit under one configuration, with the group counts (0–3 each) and how many
/// pool members each group examined. Its presence distinguishes "analyzed, nothing found" from "not analyzed".
/// </summary>
public sealed class RelationSource
{
    private RelationSource()
    {
    }

    public short EncodingConfigId { get; private set; }

    public short RelationMethodId { get; private set; }

    public long SourceSegmentId { get; private set; }

    public int SimilarCount { get; private set; }

    public int OppositeCount { get; private set; }

    public int SimilarExamined { get; private set; }

    public int OppositeExamined { get; private set; }

    public Guid RunId { get; private set; }
}
