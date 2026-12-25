using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Search;

/// <summary>
/// The lexical search data of one published revision (M10): derived data built only while the revision's dataset allows
/// <c>LexicalIndexing</c> and reading (PROVENANCE_AND_RIGHTS §6.1). It records the method version and the verdict it was
/// built under. Its segment rows (<see cref="SegmentSearchData"/>) are written in the same transaction, so a revision has
/// all of them or none.
/// </summary>
/// <remarks>
/// Search data is never a permission: every query joins the current verdicts again, so data that still exists after a
/// revocation is never used. <c>search index</c> removes it (PROVENANCE_AND_RIGHTS §6.4).
/// </remarks>
public sealed class RevisionSearchData
{
    // EF Core materializes through this constructor; Build sets every property.
    private RevisionSearchData()
    {
    }

    public Guid RevisionId { get; private set; }

    public string Method { get; private set; } = null!;

    public int MethodVersion { get; private set; }

    public int SegmentCount { get; private set; }

    /// <summary>The stored <c>LexicalIndexing</c> verdict's reason at build time, for the record.</summary>
    public string VerdictReason { get; private set; } = null!;

    public DateTimeOffset BuiltAt { get; private set; }

    /// <summary>
    /// Builds the search data of a revision from all of its segments, with the full-text configuration of the text
    /// version's language (<see cref="FullTextForms.ConfigurationFor"/>). The caller has checked, right before, that the
    /// dataset allows <c>LexicalIndexing</c> and reading (<c>Dataset.EnsureAllowed</c>).
    /// </summary>
    public static (RevisionSearchData Revision, IReadOnlyList<SegmentSearchData> Segments) Build(
        Guid revisionId, IReadOnlyCollection<(long SegmentId, string Text)> segments, LanguageTag language, string verdictReason, DateTimeOffset builtAt)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(segments);
        if (segments.Count == 0)
        {
            throw new DomainInvariantException($"Revision {revisionId} has no segments to build search data from.");
        }

        var configuration = FullTextForms.ConfigurationFor(language);
        var rows = segments.Select(s => SegmentSearchData.Create(revisionId, s.SegmentId, s.Text, configuration)).ToList();
        var revision = new RevisionSearchData
        {
            RevisionId = revisionId,
            Method = LexicalForms.Method,
            MethodVersion = LexicalForms.MethodVersion,
            SegmentCount = rows.Count,
            VerdictReason = Guard.NotBlank(verdictReason, "The verdict reason"),
            BuiltAt = Guard.Timestamp(builtAt, "The build time"),
        };
        return (revision, rows);
    }
}

/// <summary>
/// One segment's lexical forms (<see cref="LexicalForms"/>): its folded text, its token line and its folded token line;
/// and its full-text configuration and input line (<see cref="FullTextForms"/>), from which PostgreSQL derives the stored
/// vector <c>full_text</c> (a generated column, written with the row and removed with it). The segment and its text are
/// never changed.
/// </summary>
public sealed class SegmentSearchData
{
    // EF Core materializes through this constructor.
    private SegmentSearchData()
    {
    }

    public long SegmentId { get; private set; }

    public Guid RevisionId { get; private set; }

    /// <summary>The folded segment text (ignore case and diacritics).</summary>
    public string Folded { get; private set; } = null!;

    /// <summary>The token line of the segment text, tokens exactly as in the text.</summary>
    public string Tokens { get; private set; } = null!;

    /// <summary>The token line of the folded tokens.</summary>
    public string FoldedTokens { get; private set; } = null!;

    /// <summary>The PostgreSQL text search configuration of the segment's language: <c>english</c>, <c>russian</c> or <c>simple</c>.</summary>
    public string TextSearchConfig { get; private set; } = null!;

    /// <summary>The token line that configuration receives (<see cref="FullTextForms.Input"/>).</summary>
    public string FullTextInput { get; private set; } = null!;

    internal static SegmentSearchData Create(Guid revisionId, long segmentId, string text, string configuration)
    {
        ArgumentNullException.ThrowIfNull(text);
        var tokens = LexicalForms.Tokenize(text);
        return new SegmentSearchData
        {
            SegmentId = segmentId,
            RevisionId = revisionId,
            Folded = LexicalForms.FoldValue(text),
            Tokens = LexicalForms.TokenLine(tokens.Select(t => t.Value)),
            FoldedTokens = LexicalForms.TokenLine(tokens.Select(t => LexicalForms.FoldValue(t.Value))),
            TextSearchConfig = configuration,
            FullTextInput = FullTextForms.Input(configuration, tokens),
        };
    }
}
