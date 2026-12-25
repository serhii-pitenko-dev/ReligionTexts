namespace ReligiousTexts.Application.SimilarPassages;

/// <summary>
/// The prepared results of the local text-similarity analysis (M11, D-122): for a passage, the similar-meaning and
/// opposite-meaning groups that each embedding model's relation run built, read from the local analysis database. The
/// analysis jobs computed them beforehand, so reading needs no model, GPU or inference. This port only reads and never
/// widens what the caller may show: the caller checks rights and readability of every passage it serves.
/// </summary>
public interface ISimilarPassageResults
{
    /// <param name="segmentId">The passage's segment id in the application database, which the analysis keys its units by.</param>
    Task<SimilarResultsLookup> FindAsync(long segmentId, CancellationToken cancellationToken);
}

public enum SimilarResultsAvailability
{
    /// <summary>This copy has no analysis database configured (<c>ConnectionStrings:Analysis</c>).</summary>
    NotConfigured,

    /// <summary>The analysis database could not be reached.</summary>
    Unreachable,

    /// <summary>The analysis database answered with an error.</summary>
    Failed,

    Available,
}

/// <param name="SourceRevisionId">The analyzed revision that holds the passage, or null when the passage is not in the analysis.</param>
/// <param name="ScopeRevisionIds">The revisions of the analyzed set, in work order.</param>
/// <param name="Method">The relation method whose results are served, or null when the analysis has none.</param>
/// <param name="SourceContext">The passage's context range under the method, or null.</param>
/// <param name="Models">Every model with results of the method, in configuration order.</param>
public sealed record SimilarResultsLookup(
    SimilarResultsAvailability Availability,
    Guid? SourceRevisionId,
    IReadOnlyList<Guid> ScopeRevisionIds,
    SimilarMethod? Method,
    SimilarContextRange? SourceContext,
    IReadOnlyList<SimilarModelResult> Models)
{
    public static SimilarResultsLookup Unavailable(SimilarResultsAvailability availability) => new(availability, null, [], null, null, []);
}

/// <summary>The relation method: its context method, fusion weight, pools, group size and NLI models.</summary>
public sealed record SimilarMethod(
    string Name,
    string ContextMethod,
    int ContextMaxSide,
    double VerseWeight,
    int SimilarPool,
    int OppositePool,
    int GroupLimit,
    IReadOnlyList<SimilarClassifier> Classifiers);

/// <summary>An NLI model whose stored judgments the method uses.</summary>
public sealed record SimilarClassifier(string Repository, string Revision);

/// <summary>A context range: the first and last segment (application ids) of consecutive verses of one revision.</summary>
public sealed record SimilarContextRange(long FirstSegmentId, long LastSegmentId);

/// <summary>One embedding model (its verse encoding configuration) with the passage's groups, if it has them.</summary>
/// <param name="Analyzed">The passage has a recorded relation result for this model: its groups, possibly empty.</param>
/// <param name="Relations">Both groups' passages, each with its kind and rank.</param>
public sealed record SimilarModelResult(
    string ModelKey,
    string Repository,
    string Revision,
    int Dimension,
    string Prompt,
    string Pooling,
    string Precision,
    int MaxTokens,
    bool Analyzed,
    DateTimeOffset? AnalyzedAt,
    Guid? RunId,
    int SimilarExamined,
    int OppositeExamined,
    IReadOnlyList<SimilarRelation> Relations);

/// <param name="Kind"><c>similar</c> or <c>opposite</c>, as stored.</param>
/// <param name="Checks">The checks the pair passed, as stored in the relation's evidence.</param>
public sealed record SimilarRelation(
    string Kind,
    int Rank,
    int PoolRank,
    double Score,
    double VerseScore,
    double ContextScore,
    long TargetSegmentId,
    SimilarContextRange? TargetContext,
    IReadOnlyList<string> Checks);
