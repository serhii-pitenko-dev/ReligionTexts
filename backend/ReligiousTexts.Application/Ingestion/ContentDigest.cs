using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Application.Ingestion;

/// <summary>One segment's digest input.</summary>
internal readonly record struct DigestSegment(
    int Sequence, int DivisionOrdinal, string Key, string? Label, string? SourceLocator, string Text, SegmentMarkup? Markup);

/// <summary>
/// The SHA-256 over a revision's content (PERSISTENCE_DESIGN §10). Every division (ordinal, label) and every segment
/// (sequence, division ordinal, key, label, source locator, text) in sequence order, each field length-prefixed so that
/// no text can be confused with a separator. The text is hashed exactly as stored.
/// </summary>
/// <remarks>
/// <para><b><c>rt-content-v1</c></b> (since M04): plain segments only; a segment with markup is refused.</para>
/// <para>
/// <b><c>rt-content-v3</c></b> (M08, adapter <c>ebible-usfx</c> 3, markup schema 2): as v2, and the nodes are written
/// recursively: a span as <c>s</c>, its style, its attribute count, each attribute name and value (in their stored
/// ordinal order), its child count and its children; a note as <c>n</c>, its kind, its caller, its child count and its
/// children. v1 and v2 are unchanged.
/// </para>
/// <para>
/// <b><c>rt-content-v2</c></b> (M08, adapter <c>ebible-usfx</c> 2): as v1 (with its own method name first), and after the
/// text of a segment that has markup: <c>M</c>, the schema version, then per node <c>t</c> and the text, or <c>m</c>, the
/// kind and the style. So a revision's digest covers its structure as well as its text.
/// </para>
/// <para>
/// <b><c>rt-content-v4</c></b> (M08, adapters <c>vri-cst</c> 1 and <c>gutenberg-text</c> 1): as v3, and after each
/// division's label its title and its closing line (each length-prefixed; an absent one as <c>-1:</c>). v1–v3 refuse a
/// division with a title or a closing line, which they do not cover.
/// </para>
/// <para>
/// <b><c>rt-content-v5</c></b> (M08, adapter <c>cntr-mes</c> 1, markup schema 3): as v4, and the transcription nodes are
/// written recursively: a break as <c>b</c>, its kind and its skip digits; a gap as <c>g</c> and its kind; damaged letters
/// as <c>u</c>, their child count and children; supplied content as <c>p</c>, its code, its word attribute (<c>-1:</c> for
/// none), child count and children; an
/// abbreviation as <c>a</c>, its code, child count and children; a correction as <c>c</c>, its reading count, and per
/// reading its hand, child count and children; an alternate verse division as <c>v</c> and its number; a verse status as
/// <c>V</c> and its code. v1–v4 refuse schema 3 markup, which they do not cover.
/// </para>
/// The method a revision uses is recorded in its import configuration; existing v1 digests never change.
/// </remarks>
internal static class ContentDigest
{
    public const string Method = "rt-content-v1";

    public const string MethodWithMarkup = "rt-content-v2";

    public const string MethodWithSpans = "rt-content-v3";

    public const string MethodWithDivisionText = "rt-content-v4";

    public const string MethodWithTranscription = "rt-content-v5";

    public static string Compute(string method, IReadOnlyList<Division> divisions, IReadOnlyList<Segment> segments) => Compute(
        method,
        divisions.Select(d => (d.Ordinal, d.Label, d.Title, d.Closing)),
        segments.Select(s => new DigestSegment(s.Sequence, s.Division!.Ordinal, s.Key, s.Label, s.SourceLocator, s.Text, s.Markup)));

    /// <summary>The digest of a parsed book as the import would store it, for a dry run that stores nothing (import validate).</summary>
    public static string Compute(string method, ParsedBook book, string segmentKeyPrefix, out int segmentCount)
    {
        var divisions = book.Chapters.Select((c, i) => (Ordinal: i + 1, Label: (string?)c.Label, c.Title, c.Closing)).ToList();
        var segments = new List<DigestSegment>();
        for (var c = 0; c < book.Chapters.Count; c++)
        {
            foreach (var verse in book.Chapters[c].Verses)
            {
                segments.Add(new DigestSegment(segments.Count + 1, c + 1, $"{segmentKeyPrefix}.{book.Chapters[c].Label}.{verse.Label}",
                    verse.Label, verse.SourceLocator, verse.Text, verse.Markup));
            }
        }

        segmentCount = segments.Count;
        return Compute(method, divisions, segments);
    }

    /// <summary>Divisions and segments are ordered by ordinal and sequence here, as in the stored form.</summary>
    public static string Compute(
        string method, IEnumerable<(int Ordinal, string? Label, string? Title, string? Closing)> divisions, IEnumerable<DigestSegment> segments)
    {
        if (method is not (Method or MethodWithMarkup or MethodWithSpans or MethodWithDivisionText or MethodWithTranscription))
        {
            throw new ArgumentException($"Unknown content digest method '{method}'.", nameof(method));
        }

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Append(hash, method);

        foreach (var division in divisions.OrderBy(d => d.Ordinal))
        {
            Append(hash, "D");
            Append(hash, division.Ordinal.ToString(CultureInfo.InvariantCulture));
            Append(hash, division.Label);
            if (method is MethodWithDivisionText or MethodWithTranscription)
            {
                Append(hash, division.Title);
                Append(hash, division.Closing);
            }
            else if (division.Title is not null || division.Closing is not null)
            {
                throw new InvalidOperationException(
                    $"Division {division.Ordinal} has a title or a closing line, which content digest method {method} does not cover.");
            }
        }

        foreach (var segment in segments.OrderBy(s => s.Sequence))
        {
            Append(hash, "S");
            Append(hash, segment.Sequence.ToString(CultureInfo.InvariantCulture));
            Append(hash, segment.DivisionOrdinal.ToString(CultureInfo.InvariantCulture));
            Append(hash, segment.Key);
            Append(hash, segment.Label);
            Append(hash, segment.SourceLocator);
            Append(hash, segment.Text);
            if (segment.Markup is not { } markup)
            {
                continue;
            }

            if (method == Method)
            {
                throw new InvalidOperationException($"Segment {segment.Key} has markup, which content digest method {Method} does not cover.");
            }

            if (method == MethodWithMarkup && markup.SchemaVersion != SegmentMarkup.CurrentSchemaVersion)
            {
                throw new InvalidOperationException($"Segment {segment.Key} has markup schema {markup.SchemaVersion}, which content digest method {MethodWithMarkup} does not cover.");
            }

            if ((markup.SchemaVersion == SegmentMarkup.TranscriptionSchemaVersion) != (method == MethodWithTranscription))
            {
                throw new InvalidOperationException($"Segment {segment.Key} has markup schema {markup.SchemaVersion}, which content digest method {method} does not cover.");
            }

            Append(hash, "M");
            Append(hash, markup.SchemaVersion.ToString(CultureInfo.InvariantCulture));
            AppendNodes(hash, markup.Nodes, segment.Key);
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }

    private static void AppendNodes(IncrementalHash hash, IReadOnlyList<MarkupNode> nodes, string key)
    {
        foreach (var node in nodes)
        {
            switch (node)
            {
                case MarkupText text:
                    Append(hash, "t");
                    Append(hash, text.Value);
                    break;
                case MarkupMilestone milestone:
                    Append(hash, "m");
                    Append(hash, milestone.Kind);
                    Append(hash, milestone.Style);
                    break;
                case MarkupSpan span:
                    Append(hash, "s");
                    Append(hash, span.Style);
                    Append(hash, span.Attributes.Count.ToString(CultureInfo.InvariantCulture));
                    foreach (var attribute in span.Attributes)
                    {
                        Append(hash, attribute.Key);
                        Append(hash, attribute.Value);
                    }

                    Append(hash, span.Nodes.Count.ToString(CultureInfo.InvariantCulture));
                    AppendNodes(hash, span.Nodes, key);
                    break;
                case MarkupNote note:
                    Append(hash, "n");
                    Append(hash, note.Kind);
                    Append(hash, note.Caller);
                    Append(hash, note.Nodes.Count.ToString(CultureInfo.InvariantCulture));
                    AppendNodes(hash, note.Nodes, key);
                    break;
                case MarkupBreak breakNode:
                    Append(hash, "b");
                    Append(hash, breakNode.Kind);
                    Append(hash, breakNode.Skip);
                    break;
                case MarkupGap gap:
                    Append(hash, "g");
                    Append(hash, gap.Kind);
                    break;
                case MarkupUnclear unclear:
                    Append(hash, "u");
                    AppendChildren(hash, unclear.Nodes, key);
                    break;
                case MarkupSupplied supplied:
                    Append(hash, "p");
                    Append(hash, supplied.Code);
                    Append(hash, supplied.WordAttribute);
                    AppendChildren(hash, supplied.Nodes, key);
                    break;
                case MarkupAbbreviation abbreviation:
                    Append(hash, "a");
                    Append(hash, abbreviation.Code);
                    AppendChildren(hash, abbreviation.Nodes, key);
                    break;
                case MarkupCorrection correction:
                    Append(hash, "c");
                    Append(hash, correction.Readings.Count.ToString(CultureInfo.InvariantCulture));
                    foreach (var reading in correction.Readings)
                    {
                        Append(hash, reading.Hand);
                        AppendChildren(hash, reading.Nodes, key);
                    }

                    break;
                case MarkupAltVerse altVerse:
                    Append(hash, "v");
                    Append(hash, altVerse.Number);
                    break;
                case MarkupVerseStatus status:
                    Append(hash, "V");
                    Append(hash, status.Code);
                    break;
                default:
                    throw new InvalidOperationException($"Segment {key} has an unsupported markup node.");
            }
        }
    }

    private static void AppendChildren(IncrementalHash hash, IReadOnlyList<MarkupNode> nodes, string key)
    {
        Append(hash, nodes.Count.ToString(CultureInfo.InvariantCulture));
        AppendNodes(hash, nodes, key);
    }

    private static void Append(IncrementalHash hash, string? value)
    {
        var bytes = value is null ? [] : Encoding.UTF8.GetBytes(value);
        hash.AppendData(Encoding.ASCII.GetBytes(value is null ? "-1:" : $"{bytes.Length}:"));
        hash.AppendData(bytes);
    }
}
