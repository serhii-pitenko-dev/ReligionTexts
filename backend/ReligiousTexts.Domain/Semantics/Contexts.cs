namespace ReligiousTexts.Domain.Semantics;

/// <summary>
/// A method that assigns each analysis unit its context (schema <c>semantics</c>, M12.1, D-127): M11's
/// <c>bnd-tiling-v1</c>, identified by the SHA-256 of its parameters.
/// </summary>
public sealed class ContextMethod
{
    private ContextMethod()
    {
    }

    public short Id { get; private set; }

    public string MethodSha256 { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    /// <summary>The parameters (JSON object), for example the largest number of units on each side.</summary>
    public string Params { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>
/// A context: consecutive segments of one admitted revision, stored as ordered references (<see cref="ContextSpanMember"/>),
/// never as a text copy (D-127). <see cref="InputSha256"/> is the hash of the model input built from the members (M11:
/// their <c>rt-chars v1</c> forms joined by one space), so a rebuilt input can be checked against what the models read.
/// </summary>
public sealed class ContextSpan
{
    private ContextSpan()
    {
    }

    public long Id { get; private set; }

    public Guid RevisionId { get; private set; }

    /// <summary>The sequence number of the first member in the revision.</summary>
    public int FirstSequence { get; private set; }

    public int LastSequence { get; private set; }

    public int MemberCount { get; private set; }

    public string InputSha256 { get; private set; } = null!;
}

/// <summary>One member of a context span, by position (1 = first) and canonical segment of the span's revision.</summary>
public sealed class ContextSpanMember
{
    private ContextSpanMember()
    {
    }

    public long ContextSpanId { get; private set; }

    public short Ordinal { get; private set; }

    public long SegmentId { get; private set; }

    public Guid RevisionId { get; private set; }
}

/// <summary>The context span a method assigns to an analysis unit, with the number of members before and after it.</summary>
public sealed class UnitContext
{
    private UnitContext()
    {
    }

    public short ContextMethodId { get; private set; }

    public long SegmentId { get; private set; }

    public Guid RevisionId { get; private set; }

    public long ContextSpanId { get; private set; }

    public int UnitsBefore { get; private set; }

    public int UnitsAfter { get; private set; }
}
