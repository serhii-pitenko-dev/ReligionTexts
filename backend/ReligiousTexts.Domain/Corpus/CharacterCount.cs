using System.Globalization;
using System.Text;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// The user-facing character count of a text (D-096, R-08, LIB-14): per revision and reading layer, as the reader
/// displays the text. Derived data (TEXT_STORAGE_STRATEGY §2 layer 3): computed from the stored segments, never edited,
/// and never written back into the text.
/// </summary>
/// <remarks>
/// <para>
/// <b>Method <c>rt-chars</c>, version 1</b> (M08, run 20261116-002), reading layer <c>base</c> (the segment text, which is
/// the authentic text of the revision's default layer; for markup schema 2 it excludes note content):
/// </para>
/// <list type="number">
/// <item>Each segment is taken as stored. Its displayed form follows the reader, which shows every segment as its own
/// block with CSS <c>white-space: normal</c>: each run of the CSS collapsible white space characters (U+0020 space,
/// U+0009 tab, U+000A line feed, U+000D carriage return, U+000C form feed) counts as one space, and such runs at the
/// segment's start or end are not displayed and not counted. Every other character, including no-break and other Unicode
/// spaces, counts as displayed. Nothing else is changed: no Unicode normalization, case change or removal.</item>
/// <item>The displayed form is counted in extended grapheme clusters (Unicode UAX #29) as .NET's
/// <see cref="StringInfo"/> segments them, so a base letter with combining marks counts once.</item>
/// <item>The revision's count is the sum over its segments. Verse numbers, division labels, titles, notes, markup and the
/// spacing between segments are not counted: they are not part of the segment text.</item>
/// </list>
/// <para>
/// Bytes, UTF-16 code units and code points are different measures and are never stored or reported as this count.
/// </para>
/// </remarks>
public static class CharacterCounting
{
    public const string Method = "rt-chars";

    public const int MethodVersion = 1;

    /// <summary>The reading layer of a single-layer source (DOMAIN_MODEL §6.4).</summary>
    public const string BaseLayer = "base";

    /// <summary>
    /// The default reading layer of a witness transcription (M08, TEXT_STORAGE_STRATEGY §3.4): the first hand, which is the
    /// stored segment text of a transcription (supplied content excluded; a correction read as its first-hand reading).
    /// </summary>
    public const string FirstHandLayer = "firsthand";

    /// <summary>The reading layer a text version's stored segment text is: first hand for a transcription, base otherwise.</summary>
    public static string LayerOf(TextVersionKind kind) => kind == TextVersionKind.Transcription ? FirstHandLayer : BaseLayer;

    /// <summary>Counts one segment's displayed text by method version 1.</summary>
    public static int CountSegment(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var displayed = new StringBuilder(text.Length);
        var pendingSpace = false;
        foreach (var c in text)
        {
            if (c is ' ' or '\t' or '\n' or '\r' or '\f')
            {
                pendingSpace = displayed.Length > 0;
                continue;
            }

            if (pendingSpace)
            {
                displayed.Append(' ');
                pendingSpace = false;
            }

            displayed.Append(c);
        }

        return new StringInfo(displayed.ToString()).LengthInTextElements;
    }

    /// <summary>Counts a revision's segments (in any order; the sum does not depend on it).</summary>
    public static (long Characters, int Segments) Count(IEnumerable<string> segmentTexts)
    {
        ArgumentNullException.ThrowIfNull(segmentTexts);
        long characters = 0;
        var segments = 0;
        foreach (var text in segmentTexts)
        {
            characters += CountSegment(text);
            segments++;
        }

        return (characters, segments);
    }
}

/// <summary>
/// A stored character count of one revision in one reading layer by one counting method version (D-096, LIB-14).
/// Unique per (revision, layer, method, method version), so repeating a computation adds nothing. Counts are derived
/// data kept apart from the revision row: a revision published before counts existed gets one without being changed.
/// </summary>
public sealed class RevisionCharacterCount
{
    // EF Core materializes through this constructor; Create sets every property.
    private RevisionCharacterCount()
    {
    }

    public Guid Id { get; private set; }

    public Guid RevisionId { get; private set; }

    public string ReadingLayer { get; private set; } = null!;

    public string Method { get; private set; } = null!;

    public int MethodVersion { get; private set; }

    public long CharacterCount { get; private set; }

    public int SegmentCount { get; private set; }

    public DateTimeOffset ComputedAt { get; private set; }

    /// <summary>
    /// The base-layer count of a revision whose content is complete (validated, published or superseded), computed from
    /// all of its segment texts by the current method version.
    /// </summary>
    public static RevisionCharacterCount ForBaseLayer(TextVersionRevision revision, IReadOnlyCollection<string> segmentTexts, DateTimeOffset computedAt) =>
        ForLayer(revision, CharacterCounting.BaseLayer, segmentTexts, computedAt);

    /// <summary>The count of the reading layer that the stored segment text is (<see cref="CharacterCounting.LayerOf"/>).</summary>
    public static RevisionCharacterCount ForLayer(
        TextVersionRevision revision, string readingLayer, IReadOnlyCollection<string> segmentTexts, DateTimeOffset computedAt)
    {
        ArgumentNullException.ThrowIfNull(revision);
        if (readingLayer is not (CharacterCounting.BaseLayer or CharacterCounting.FirstHandLayer))
        {
            throw new DomainInvariantException($"Reading layer '{readingLayer}' is not a stored segment text; only {CharacterCounting.BaseLayer} and {CharacterCounting.FirstHandLayer} are counted.");
        }

        ArgumentNullException.ThrowIfNull(segmentTexts);
        if (revision.Status is not (TextVersionRevisionStatus.Validated or TextVersionRevisionStatus.Published or TextVersionRevisionStatus.Superseded))
        {
            throw new DomainInvariantException($"Revision {revision.Id} is {revision.Status}; only complete content is counted.");
        }

        if (segmentTexts.Count == 0)
        {
            throw new DomainInvariantException($"Revision {revision.Id} has no segments to count.");
        }

        var (characters, segments) = CharacterCounting.Count(segmentTexts);
        return new RevisionCharacterCount
        {
            Id = Guid.CreateVersion7(),
            RevisionId = revision.Id,
            ReadingLayer = readingLayer,
            Method = CharacterCounting.Method,
            MethodVersion = CharacterCounting.MethodVersion,
            CharacterCount = characters,
            SegmentCount = segments,
            ComputedAt = computedAt,
        };
    }
}
