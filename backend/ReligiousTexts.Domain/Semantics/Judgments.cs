namespace ReligiousTexts.Domain.Semantics;

/// <summary>
/// An NLI classifier configuration (schema <c>semantics</c>, M12.1, D-127): the model at an exact revision, its license,
/// labels, precision and token limit, identified by the SHA-256 of its canonical JSON. <see cref="ModelKey"/> is unique,
/// because relation methods name their classifiers by it.
/// </summary>
public sealed class ClassifierConfig
{
    private ClassifierConfig()
    {
    }

    public short Id { get; private set; }

    public string ConfigSha256 { get; private set; } = null!;

    public string ModelKey { get; private set; } = null!;

    public string ModelRepository { get; private set; } = null!;

    public string ModelRevision { get; private set; } = null!;

    public string License { get; private set; } = null!;

    public string[] Labels { get; private set; } = null!;

    public string Precision { get; private set; } = null!;

    public int MaxSequenceLength { get; private set; }

    public string Config { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>
/// One NLI judgment of an ordered pair of analysis units: the premise (alone, or in its context under a context method)
/// and the hypothesis, with the classifier's three probabilities. Owned by <c>semantics</c>: it is a model's reading of
/// meaning, not a vector. It is a model output, never an established relation between the texts.
/// </summary>
public sealed class PairJudgment
{
    private PairJudgment()
    {
    }

    public long Id { get; private set; }

    public short ClassifierConfigId { get; private set; }

    /// <summary>Null when the premise was the unit alone; otherwise the context method whose span was the premise.</summary>
    public short? PremiseContextMethodId { get; private set; }

    public long PremiseSegmentId { get; private set; }

    public long HypothesisSegmentId { get; private set; }

    public float Entailment { get; private set; }

    public float Neutral { get; private set; }

    public float Contradiction { get; private set; }

    public Guid RunId { get; private set; }
}
