namespace ReligiousTexts.Domain.Embeddings;

/// <summary>
/// One encoding configuration (schema <c>embeddings</c>, M12.1, D-127): an embedding model at an exact revision with
/// its dimension, input form, prompt, pooling, precision and token limit, identified by the SHA-256 of its canonical
/// JSON. Vectors of different configurations are never compared: a vector row names its configuration, dimension and
/// unit kind, and a composite foreign key admits only the configuration's own dimension and unit kind.
/// </summary>
public sealed class EncodingConfig
{
    private EncodingConfig()
    {
    }

    public short Id { get; private set; }

    public string ConfigSha256 { get; private set; } = null!;

    /// <summary>The short model key, such as <c>frida</c>; shared by a model's segment and context configurations.</summary>
    public string ModelKey { get; private set; } = null!;

    public string ModelRepository { get; private set; } = null!;

    /// <summary>The exact model revision (for Hugging Face models, the commit).</summary>
    public string ModelRevision { get; private set; } = null!;

    public int Dimension { get; private set; }

    public EmbeddingUnitKind UnitKind { get; private set; }

    /// <summary>How the model input is derived from the stored text, such as the <c>rt-chars v1</c> display form.</summary>
    public string InputForm { get; private set; } = null!;

    public string Prompt { get; private set; } = null!;

    public string Pooling { get; private set; } = null!;

    public bool Normalized { get; private set; }

    public string Precision { get; private set; } = null!;

    public int MaxSequenceLength { get; private set; }

    /// <summary>The canonical configuration (JSON object) whose SHA-256 is <see cref="ConfigSha256"/>.</summary>
    public string Config { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>What an encoding configuration encodes: one canonical segment, or a context span of consecutive segments.</summary>
public enum EmbeddingUnitKind
{
    Segment,
    ContextSpan,
}

/// <summary>
/// The vector of one analysis unit (a canonical segment) under one encoding configuration. Stored as PostgreSQL
/// <c>real[]</c> (float4, the precision pgvector's <c>vector</c> uses), so the schema needs no extension: local
/// similarity jobs cast it to <c>vector(n)</c> where pgvector is installed; the public deployment needs no pgvector
/// (D-099). Check constraints require one dimension equal to <see cref="Dimension"/>, no NULL and no NaN or infinity.
/// </summary>
public sealed class SegmentEmbedding
{
    private SegmentEmbedding()
    {
    }

    public short EncodingConfigId { get; private set; }

    public long SegmentId { get; private set; }

    public int Dimension { get; private set; }

    /// <summary>Always <see cref="EmbeddingUnitKind.Segment"/>: part of the foreign key to the configuration.</summary>
    public EmbeddingUnitKind UnitKind { get; private set; }

    /// <summary>SHA-256 of the exact model input (the configuration's input form of the segment text).</summary>
    public string InputSha256 { get; private set; } = null!;

    public float[] Embedding { get; private set; } = null!;

    public Guid RunId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>The vector of one context span under one context-span encoding configuration; constraints as for <see cref="SegmentEmbedding"/>.</summary>
public sealed class ContextEmbedding
{
    private ContextEmbedding()
    {
    }

    public short EncodingConfigId { get; private set; }

    public long ContextSpanId { get; private set; }

    public int Dimension { get; private set; }

    /// <summary>Always <see cref="EmbeddingUnitKind.ContextSpan"/>.</summary>
    public EmbeddingUnitKind UnitKind { get; private set; }

    public float[] Embedding { get; private set; } = null!;

    public Guid RunId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}
