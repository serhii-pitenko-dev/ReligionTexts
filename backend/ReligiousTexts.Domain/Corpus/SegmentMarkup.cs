using System.Text.RegularExpressions;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// The structured content of a segment whose source has inline structure (TEXT_STORAGE_STRATEGY §3.1–3.2): an ordered
/// list of nodes. The segment's <see cref="Segment.Text"/> is exactly the concatenation of the text nodes outside notes,
/// so the text stays the complete authentic text and the markup adds where the source's structure falls inside or
/// before it.
/// </summary>
/// <remarks>
/// <para>
/// Schema version 1 (M08, adapter <c>ebible-usfx</c> 2) has two node types: <see cref="MarkupText"/> (verbatim character
/// data) and <see cref="MarkupMilestone"/> of kind <c>paragraph</c> (a source paragraph starts here, with the source's
/// paragraph style). Its rules never change.
/// </para>
/// <para>
/// Schema version 2 (M08, adapter <c>ebible-usfx</c> 3) adds <see cref="MarkupSpan"/> (a character-level span with the
/// source's style and attributes, such as a word with its lexical attributes or the words of a speaker) and
/// <see cref="MarkupNote"/> (a footnote or cross-reference with its own content). Note content is an editorial addition
/// of the source, not part of the authentic text: it is outside <see cref="PlainText"/>. Milestones occur only at the top
/// level; notes do not nest. A new node type or kind is a new schema version. Unknown structure is never mapped here by
/// guess: the adapter reports it as a finding instead (IMP-05).
/// </para>
/// <para>
/// Schema version 3 (M08, adapter <c>cntr-mes</c> 1: witness transcriptions in the CNTR Manuscript Encoding Specification)
/// has text nodes and the transcription nodes only: <see cref="MarkupBreak"/> (page, column or line break, with the
/// source's count of skipped units), <see cref="MarkupGap"/> (a remnant in lacuna), <see cref="MarkupUnclear"/> (damaged
/// letters), <see cref="MarkupSupplied"/> (letters or words that are not on the manuscript but supplied by the
/// transcriber), <see cref="MarkupAbbreviation"/> (nomina sacra and numeric abbreviations), <see cref="MarkupCorrection"/>
/// (the readings of a scribal correction, by hand), <see cref="MarkupAltVerse"/> (an alternate verse division) and
/// <see cref="MarkupVerseStatus"/> (a whole verse stated present or absent without words). Every node keeps the source's
/// own code verbatim; the meaning of each code is the source's documentation (TEXT_STORAGE_STRATEGY §3.2). Supplied
/// content is never witness text: it is outside <see cref="PlainText"/>. The plain text of a correction is its
/// first-hand reading (the default reading layer of a witness transcription, TEXT_STORAGE_STRATEGY §3.4).
/// </para>
/// <para>
/// Canonical form: no empty text node and no two adjacent text nodes at any level; span attributes in ordinal name
/// order, so one structure has one representation. Only segments that need structure have markup; a segment without any
/// structural node is plain (markup null). In schema 3, adjacent damaged runs, and adjacent supplied runs with the same
/// code, are one node.
/// </para>
/// </remarks>
public sealed partial class SegmentMarkup
{
    /// <summary>Schema version 1: text and paragraph milestones (adapter <c>ebible-usfx</c> 2).</summary>
    public const int CurrentSchemaVersion = 1;

    /// <summary>Schema version 2: schema 1 plus spans and notes (adapter <c>ebible-usfx</c> 3).</summary>
    public const int SpanSchemaVersion = 2;

    /// <summary>Schema version 3: text plus the witness transcription nodes (adapter <c>cntr-mes</c> 1).</summary>
    public const int TranscriptionSchemaVersion = 3;

    /// <summary>The hand of a correction reading that is the original scribe's uncorrected text (CNTR <c>x</c>).</summary>
    public const string OriginalUncorrectedHand = "x";

    /// <summary>The hand of the reading without a hand code (CNTR: the original scribe's reading or own correction).</summary>
    public const string OriginalScribeHand = "";

    private static readonly string[] BreakKinds = ["page", "column", "line"];
    private static readonly string[] GapKinds = ["line-remnant", "verse-remnant"];
    private static readonly string[] SuppliedCodes = ["^", "~", "+", "+~"];
    private static readonly string[] AbbreviationCodes = ["=", "$"];
    private static readonly string[] VerseStatusCodes = ["-", "-~", "+", "+~"];

    /// <summary>The milestone kind of a paragraph start.</summary>
    public const string ParagraphKind = "paragraph";

    /// <summary>The note kind of a footnote.</summary>
    public const string FootnoteKind = "footnote";

    /// <summary>The note kind of a cross-reference.</summary>
    public const string CrossReferenceKind = "crossref";

    private SegmentMarkup(int schemaVersion, IReadOnlyList<MarkupNode> nodes)
    {
        SchemaVersion = schemaVersion;
        Nodes = nodes;
    }

    public int SchemaVersion { get; }

    public IReadOnlyList<MarkupNode> Nodes { get; }

    /// <summary>The concatenated text nodes outside notes: what <see cref="Segment.Text"/> must be.</summary>
    public string PlainText => Concat(Nodes);

    /// <summary>Checks and creates markup in the canonical form of its schema version.</summary>
    public static SegmentMarkup Create(int schemaVersion, IEnumerable<MarkupNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (schemaVersion is not (CurrentSchemaVersion or SpanSchemaVersion or TranscriptionSchemaVersion))
        {
            throw new DomainInvariantException(
                $"Segment markup schema version {schemaVersion} is not supported (supported: {CurrentSchemaVersion}, {SpanSchemaVersion}, {TranscriptionSchemaVersion}).");
        }

        var list = nodes.ToList();
        if (!list.Any(n => n is not MarkupText))
        {
            throw new DomainInvariantException("Segment markup without a structural node is not used; the segment is plain.");
        }

        if (schemaVersion == TranscriptionSchemaVersion)
        {
            if (list.Any(n => n is MarkupVerseStatus) && list.Count != 1)
            {
                throw new DomainInvariantException("A verse status (a whole verse stated present or absent) is the only node of its segment.");
            }

            CheckTranscription(list, "node", inCorrection: false, inWordLevel: false);
        }
        else
        {
            Check(schemaVersion, list, "node", topLevel: true, inNote: false);
        }

        return new SegmentMarkup(schemaVersion, list.AsReadOnly());
    }

    /// <summary>
    /// The text of the reading layer that resolves every correction to its last recorded reading (TEXT_STORAGE_STRATEGY
    /// §3.4, layer <c>final</c>); supplied content excluded, as in <see cref="PlainText"/>. Computed, never stored.
    /// </summary>
    public string FinalLayerText => Concat(Nodes, final: true);

    /// <summary>The text of a node list, such as one reading of a correction; supplied content excluded, as in <see cref="PlainText"/>.</summary>
    public static string TextOf(IEnumerable<MarkupNode> nodes) => Concat(nodes);

    private static string Concat(IEnumerable<MarkupNode> nodes, bool final = false) => string.Concat(nodes.Select(n => n switch
    {
        MarkupText text => text.Value,
        MarkupSpan span => Concat(span.Nodes, final),
        MarkupUnclear unclear => Concat(unclear.Nodes, final),
        MarkupAbbreviation abbreviation => Concat(abbreviation.Nodes, final),
        MarkupCorrection correction => Concat((final ? correction.Readings[^1] : correction.FirstHand).Nodes, final),
        _ => "",
    }));

    // Schema 3. Supplied (code ^) and damaged runs hold letters only; word-level supplied and abbreviations hold letters,
    // damaged and supplied letters and breaks; a correction's readings hold any of those plus gaps, never another
    // correction. Breaks, gaps and alternate verse divisions may stand anywhere outside a letters-only node.
    private static void CheckTranscription(IReadOnlyList<MarkupNode> list, string path, bool inCorrection, bool inWordLevel)
    {
        for (var i = 0; i < list.Count; i++)
        {
            var at = $"Markup {path} {i + 1}";
            var node = list[i];
            switch (node)
            {
                case MarkupText text:
                    if (string.IsNullOrEmpty(text.Value))
                    {
                        throw new DomainInvariantException($"{at} is an empty text node.");
                    }

                    if (i > 0 && list[i - 1] is MarkupText)
                    {
                        throw new DomainInvariantException($"{at} follows another text node; markup is stored in canonical form.");
                    }

                    break;
                case MarkupBreak breakNode:
                    if (!BreakKinds.Contains(breakNode.Kind, StringComparer.Ordinal))
                    {
                        throw new DomainInvariantException($"{at} is a break of kind '{breakNode.Kind}'; only {string.Join(", ", BreakKinds)} are defined.");
                    }

                    if (breakNode.Skip is { } skip && (skip.Length is 0 or > 6 || !skip.All(char.IsAsciiDigit)))
                    {
                        throw new DomainInvariantException($"{at}: a break's count of skipped units is 1–6 digits as in the source.");
                    }

                    break;
                case MarkupGap gap:
                    if (!GapKinds.Contains(gap.Kind, StringComparer.Ordinal) || inWordLevel)
                    {
                        throw new DomainInvariantException($"{at} is a gap of kind '{gap.Kind}' here; only {string.Join(", ", GapKinds)} are defined, outside word-level nodes.");
                    }

                    break;
                case MarkupAltVerse altVerse:
                    if (string.IsNullOrEmpty(altVerse.Number) || altVerse.Number.Length > 6 || !altVerse.Number.All(char.IsAsciiDigit) || inWordLevel)
                    {
                        throw new DomainInvariantException($"{at}: an alternate verse division needs its verse number as in the source (1–6 digits), outside word-level nodes.");
                    }

                    break;
                case MarkupVerseStatus status:
                    if (!VerseStatusCodes.Contains(status.Code, StringComparer.Ordinal))
                    {
                        throw new DomainInvariantException($"{at} is a verse status '{status.Code}'; only {string.Join(" ", VerseStatusCodes)} are defined.");
                    }

                    if (path != "node")
                    {
                        throw new DomainInvariantException($"{at}: a verse status stands only at the top level.");
                    }

                    break;
                case MarkupUnclear unclear:
                    CheckLettersOnly(unclear.Nodes, at, "damaged letters");
                    if (i > 0 && list[i - 1] is MarkupUnclear)
                    {
                        throw new DomainInvariantException($"{at} follows other damaged letters; markup is stored in canonical form.");
                    }

                    break;
                case MarkupSupplied supplied:
                    if (!SuppliedCodes.Contains(supplied.Code, StringComparer.Ordinal))
                    {
                        throw new DomainInvariantException($"{at} is supplied with code '{supplied.Code}'; only {string.Join(" ", SuppliedCodes)} are defined.");
                    }

                    if (supplied.WordAttribute is not null
                        && (supplied.Code != "^" || supplied.WordAttribute is not ("~" or "+" or "+~")))
                    {
                        throw new DomainInvariantException($"{at}: only missing letters (^) carry a word attribute, which is ~, + or +~.");
                    }

                    if (i > 0 && list[i - 1] is MarkupSupplied previous && previous.Code == supplied.Code && previous.WordAttribute == supplied.WordAttribute)
                    {
                        throw new DomainInvariantException($"{at} follows other supplied content with the same code; markup is stored in canonical form.");
                    }

                    if (supplied.Code == "^")
                    {
                        CheckLettersOnly(supplied.Nodes, at, "supplied letters");
                    }
                    else
                    {
                        if (inWordLevel)
                        {
                            throw new DomainInvariantException($"{at}: a supplied word does not nest in another word-level node.");
                        }

                        CheckWordContent(supplied.Nodes, at);
                        CheckTranscription(supplied.Nodes, $"{path} {i + 1} supplied node", inCorrection, inWordLevel: true);
                    }

                    break;
                case MarkupAbbreviation abbreviation:
                    if (!AbbreviationCodes.Contains(abbreviation.Code, StringComparer.Ordinal))
                    {
                        throw new DomainInvariantException($"{at} is an abbreviation with code '{abbreviation.Code}'; only {string.Join(" ", AbbreviationCodes)} are defined.");
                    }

                    CheckWordContent(abbreviation.Nodes, at);
                    CheckTranscription(abbreviation.Nodes, $"{path} {i + 1} abbreviation node", inCorrection, inWordLevel: true);
                    break;
                case MarkupCorrection correction:
                    if (inCorrection || inWordLevel)
                    {
                        throw new DomainInvariantException($"{at}: a correction does not nest in a correction or a word.");
                    }

                    CheckReadings(correction, at);
                    for (var r = 0; r < correction.Readings.Count; r++)
                    {
                        CheckTranscription(correction.Readings[r].Nodes, $"{path} {i + 1} reading {r + 1} node", inCorrection: true, inWordLevel: false);
                    }

                    break;
                default:
                    throw new DomainInvariantException($"{at}: schema {TranscriptionSchemaVersion} has text and transcription nodes only, not {node.GetType().Name}.");
            }
        }
    }

    private static void CheckLettersOnly(IReadOnlyList<MarkupNode>? nodes, string at, string what)
    {
        if (nodes is not [MarkupText { Value.Length: > 0 }])
        {
            throw new DomainInvariantException($"{at}: {what} are one non-empty text node.");
        }
    }

    private static void CheckWordContent(IReadOnlyList<MarkupNode>? nodes, string at)
    {
        if (nodes is null || !nodes.Any(n => n is MarkupText or MarkupUnclear or MarkupSupplied or MarkupAbbreviation)
            || nodes.Any(n => n is MarkupCorrection or MarkupVerseStatus or MarkupGap or MarkupAltVerse))
        {
            throw new DomainInvariantException($"{at}: a word-level node holds letters (with breaks), never gaps, corrections or verse marks.");
        }
    }

    // Hands as CNTR orders them: the original uncorrected reading (x) first if there is one, then exactly one reading
    // without a hand code, then later scribes (a, b, c) in order, each at most once.
    private static void CheckReadings(MarkupCorrection correction, string at)
    {
        if (correction.Readings is not { Count: > 0 } readings || readings.Any(r => r?.Hand is null || r.Nodes is null))
        {
            throw new DomainInvariantException($"{at}: a correction needs its readings, each with a hand code (possibly empty) and a node list.");
        }

        var index = readings[0].Hand == OriginalUncorrectedHand ? 1 : 0;
        if (index >= readings.Count || readings[index].Hand != OriginalScribeHand)
        {
            throw new DomainInvariantException($"{at}: a correction has one reading without a hand code, after the uncorrected reading (x) if any.");
        }

        var next = 'a';
        for (var r = index + 1; r < readings.Count; r++)
        {
            if (readings[r].Hand is not ("a" or "b" or "c") || readings[r].Hand[0] < next)
            {
                throw new DomainInvariantException($"{at}: later hands are a, b, c in order, each at most once.");
            }

            next = (char)(readings[r].Hand[0] + 1);
        }
    }

    private static void Check(int schemaVersion, IReadOnlyList<MarkupNode> list, string path, bool topLevel, bool inNote)
    {
        for (var i = 0; i < list.Count; i++)
        {
            var at = $"Markup {path} {i + 1}";
            switch (list[i])
            {
                case MarkupText text:
                    if (text.Value is null || text.Value.Length == 0)
                    {
                        throw new DomainInvariantException($"{at} is an empty text node.");
                    }

                    if (i > 0 && list[i - 1] is MarkupText)
                    {
                        throw new DomainInvariantException($"{at} follows another text node; markup is stored in canonical form.");
                    }

                    break;
                case MarkupMilestone milestone:
                    if (!topLevel)
                    {
                        throw new DomainInvariantException($"{at} is a milestone inside a span or note; milestones are top-level only.");
                    }

                    if (milestone.Kind != ParagraphKind)
                    {
                        throw new DomainInvariantException($"{at} is a milestone of kind '{milestone.Kind}'; only '{ParagraphKind}' is defined.");
                    }

                    if (milestone.Style is not { } style || !StylePattern().IsMatch(style))
                    {
                        throw new DomainInvariantException($"{at}: a paragraph milestone needs the source's style (letters and digits).");
                    }

                    break;
                case MarkupSpan span when schemaVersion >= SpanSchemaVersion:
                    if (span.Style is null || !StylePattern().IsMatch(span.Style))
                    {
                        throw new DomainInvariantException($"{at}: a span needs the source's style (letters and digits).");
                    }

                    CheckAttributes(span, at);
                    Check(schemaVersion, span.Nodes ?? throw new DomainInvariantException($"{at}: a span needs a node list."),
                        $"{path} {i + 1} span node", topLevel: false, inNote);
                    break;
                case MarkupNote note when schemaVersion >= SpanSchemaVersion:
                    if (inNote)
                    {
                        throw new DomainInvariantException($"{at} is a note inside a note; notes do not nest.");
                    }

                    if (note.Kind is not (FootnoteKind or CrossReferenceKind))
                    {
                        throw new DomainInvariantException($"{at} is a note of kind '{note.Kind}'; only '{FootnoteKind}' and '{CrossReferenceKind}' are defined.");
                    }

                    if (note.Caller is { } caller && (caller.Length == 0 || caller.Length > 8 || caller.Any(char.IsWhiteSpace)))
                    {
                        throw new DomainInvariantException($"{at}: a note caller is 1–8 characters without whitespace.");
                    }

                    Check(schemaVersion, note.Nodes ?? throw new DomainInvariantException($"{at}: a note needs a node list."),
                        $"{path} {i + 1} note node", topLevel: false, inNote: true);
                    break;
                case MarkupSpan or MarkupNote:
                    throw new DomainInvariantException($"{at}: spans and notes need schema version {SpanSchemaVersion}.");
                default:
                    throw new DomainInvariantException($"{at} has an unsupported type.");
            }
        }
    }

    private static void CheckAttributes(MarkupSpan span, string at)
    {
        var attributes = span.Attributes ?? throw new DomainInvariantException($"{at}: a span needs an attribute list (possibly empty).");
        for (var a = 0; a < attributes.Count; a++)
        {
            var (name, value) = (attributes[a].Key, attributes[a].Value);
            if (name is null || !StylePattern().IsMatch(name) || value is null)
            {
                throw new DomainInvariantException($"{at}: span attribute {a + 1} needs a name (letters and digits) and a value.");
            }

            if (a > 0 && string.CompareOrdinal(attributes[a - 1].Key, name) >= 0)
            {
                throw new DomainInvariantException($"{at}: span attributes are unique and in ordinal name order.");
            }
        }
    }

    [GeneratedRegex("^[a-z][a-z0-9]{0,15}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StylePattern();
}

/// <summary>A node of <see cref="SegmentMarkup"/>.</summary>
public abstract record MarkupNode;

/// <summary>Character data exactly as the source gives it: no trimming, whitespace change or Unicode normalization.</summary>
public sealed record MarkupText(string Value) : MarkupNode;

/// <summary>A point in the segment where source structure starts, such as a paragraph with its source style.</summary>
public sealed record MarkupMilestone(string Kind, string? Style) : MarkupNode;

/// <summary>
/// Schema 2: a character-level span of the source with its style and attributes exactly as given (for example a word
/// with a lexical attribute, or words marked as a speaker's). Its text nodes are part of the segment text.
/// </summary>
public sealed record MarkupSpan(string Style, IReadOnlyList<KeyValuePair<string, string>> Attributes, IReadOnlyList<MarkupNode> Nodes)
    : MarkupNode;

/// <summary>
/// Schema 2: a footnote or cross-reference of the source at this point, with its caller and its own content (spans such
/// as the note's origin reference and text). Its content is not part of the segment text.
/// </summary>
public sealed record MarkupNote(string Kind, string? Caller, IReadOnlyList<MarkupNode> Nodes) : MarkupNode;

/// <summary>
/// Schema 3: a page, column or line break of the manuscript (CNTR <c>\</c>, <c>|</c>, <c>/</c>). <see cref="Skip"/> is the
/// source's digits after the code, verbatim: how many such units are skipped, <c>0</c> for an unknown number (CNTR
/// Technical Reference §1.2.1.8). It is a count, never a page or folio number.
/// </summary>
public sealed record MarkupBreak(string Kind, string? Skip) : MarkupNode;

/// <summary>
/// Schema 3: a gap in lacuna: <c>line-remnant</c> (CNTR <c>&amp;</c>: some characters of a line are missing) or
/// <c>verse-remnant</c> (CNTR <c>*</c>: a gap of unknown text relative to the verse). Nothing is supplied for it.
/// </summary>
public sealed record MarkupGap(string Kind) : MarkupNode;

/// <summary>Schema 3: damaged letters, traces of which remain (CNTR <c>%</c> after each letter). Part of the witness text.</summary>
public sealed record MarkupUnclear(IReadOnlyList<MarkupNode> Nodes) : MarkupNode;

/// <summary>
/// Schema 3: content that is not on the manuscript but supplied by the transcriber: <c>^</c> letters missing and supplied
/// from the surrounding context; <c>~</c> a word supplied; <c>+</c> a word supplied by vid; <c>+~</c> a word supplied by
/// transpositional vid (CNTR Technical Reference §1.2.1.4, §1.2.1.6). Never witness evidence; outside the plain text.
/// <see cref="WordAttribute"/> is set only on missing letters (<c>^</c>) of a word prefixed <c>~</c>, <c>+</c> or
/// <c>+~</c>: the missing characters take on the word's attribute (§1.2.1.6), while its other letters stay witness text.
/// </summary>
public sealed record MarkupSupplied(string Code, IReadOnlyList<MarkupNode> Nodes, string? WordAttribute = null) : MarkupNode;

/// <summary>Schema 3: an abbreviated word as written: <c>=</c> nomen sacrum, <c>$</c> numeric abbreviation. Its letters are witness text.</summary>
public sealed record MarkupAbbreviation(string Code, IReadOnlyList<MarkupNode> Nodes) : MarkupNode;

/// <summary>
/// Schema 3: a scribal correction (CNTR <c>x{…} {…} a{…}</c>): its readings in source order. Hand <c>x</c> is the original
/// scribe's uncorrected reading, the empty hand the original scribe's reading (corrected by that scribe when an <c>x</c>
/// reading precedes it), <c>a</c>, <c>b</c>, <c>c</c> corrections by later scribes (CNTR Technical Reference §1.2.1.7). The
/// first-hand reading is the <c>x</c> reading if there is one, otherwise the reading without a hand code.
/// </summary>
public sealed record MarkupCorrection(IReadOnlyList<MarkupReading> Readings) : MarkupNode
{
    public MarkupReading FirstHand => Readings[0].Hand == SegmentMarkup.OriginalUncorrectedHand
        ? Readings[0]
        : Readings.First(r => r.Hand == SegmentMarkup.OriginalScribeHand);
}

/// <summary>One reading of a <see cref="MarkupCorrection"/>, with the source's hand code verbatim (empty for none).</summary>
public sealed record MarkupReading(string Hand, IReadOnlyList<MarkupNode> Nodes);

/// <summary>Schema 3: an alternate verse division (CNTR <c>⋄</c> and a verse number) before the word it marks.</summary>
public sealed record MarkupAltVerse(string Number) : MarkupNode;

/// <summary>
/// Schema 3: a whole verse stated without words: <c>-</c> absent, <c>+</c> present, each followed by <c>~</c> when this was
/// determined by vid (CNTR Technical Reference §1.2.1.6). The only node of its segment; the segment text is empty.
/// </summary>
public sealed record MarkupVerseStatus(string Code) : MarkupNode;
