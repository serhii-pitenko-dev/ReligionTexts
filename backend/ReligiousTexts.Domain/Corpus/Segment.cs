using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// A segment: one passage of a revision's content, such as a verse, with its authentic text
/// (DOMAIN_MODEL §5.4, TEXT_STORAGE_STRATEGY §3). The first vertical slice has plain segments only.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Text"/> is kept exactly as given: no trimming, Unicode normalization, case change or whitespace
/// rewriting (I-08). It may be empty. A segment whose source has inline structure also has <see cref="Markup"/> (M08),
/// and then its text is exactly the markup's text nodes. The empty-container flag comes with witness sources.
/// </para>
/// <para>
/// Content is immutable: a segment is created while its revision is being imported and has no methods that change it.
/// </para>
/// <para>
/// <see cref="Id"/> is a database-generated <c>bigint</c>. It is 0 for a new segment and is assigned when the segment
/// is saved (step 4). A new segment refers to its division through <see cref="Division"/>, so neither key has to exist
/// before both rows are saved.
/// </para>
/// </remarks>
public sealed class Segment
{
    // EF Core materializes through this constructor (step 4); Create sets every property.
    private Segment()
    {
    }

    public long Id { get; private set; }

    public Guid RevisionId { get; private set; }

    /// <summary>The division's key. For a new segment of a new division it is 0 until both are saved.</summary>
    public long DivisionId { get; private set; }

    /// <summary>
    /// The division. It is set for a new segment; for a stored segment it is loaded only when the query includes it.
    /// </summary>
    public Division? Division { get; private set; }

    /// <summary>
    /// The position of the segment in its revision, from 1. The publication workflow checks that the sequence is
    /// contiguous and unique within the revision (step 5).
    /// </summary>
    public int Sequence { get; private set; }

    /// <summary>
    /// Stable segment key, for example <c>John.8.12</c> (DOMAIN_MODEL §6.11). It cannot be changed. The publication
    /// workflow checks that keys are unique within the revision (step 5).
    /// </summary>
    public string Key { get; private set; } = null!;

    /// <summary>The display label as given, for example a verse number, or null when there is none.</summary>
    public string? Label { get; private set; }

    /// <summary>The authentic text, exactly as given.</summary>
    public string Text { get; private set; } = null!;

    /// <summary>
    /// The source's own locator exactly as given, for example the USFX <c>bcv</c> value <c>JHN.8.12</c>
    /// (TEXT_STORAGE_STRATEGY §5), or null when the source has none.
    /// </summary>
    public string? SourceLocator { get; private set; }

    /// <summary>
    /// The source's inline structure (TEXT_STORAGE_STRATEGY §3.1), or null for a plain segment. When present,
    /// <see cref="Text"/> equals its concatenated text nodes.
    /// </summary>
    public SegmentMarkup? Markup { get; private set; }

    /// <summary>
    /// Creates a segment of <paramref name="revision"/>, which must still be importing, in <paramref name="division"/>,
    /// which must belong to the same revision.
    /// </summary>
    public static Segment Create(
        TextVersionRevision revision, Division division, int sequence, string key, string? label, string text,
        string? sourceLocator = null, SegmentMarkup? markup = null)
    {
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(division);
        ArgumentNullException.ThrowIfNull(text);
        revision.EnsureImporting();

        if (division.RevisionId != revision.Id)
        {
            throw new DomainInvariantException(
                $"Division {division.Ordinal} belongs to another revision, not to revision {revision.Id}.");
        }

        if (markup is not null && !string.Equals(markup.PlainText, text, StringComparison.Ordinal))
        {
            throw new DomainInvariantException($"Segment {key}: the text is not exactly the text nodes of its markup.");
        }

        return new Segment
        {
            RevisionId = revision.Id,
            DivisionId = division.Id,
            Division = division,
            Sequence = Guard.Positive(sequence, "A segment sequence number"),
            Key = Guard.Key(key, "A segment key"),
            Label = Guard.NullOrNotBlank(label, "A segment label"),
            Text = text,
            SourceLocator = Guard.NullOrNotBlank(sourceLocator, "A source locator"),
            Markup = markup,
        };
    }
}
