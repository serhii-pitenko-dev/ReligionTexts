using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ReligiousTexts.Web.Demonstration;

// The model and the parser of ONE isolated M05 demonstration (INT-03, RDR-24, UI_UX_GUIDELINES §12.9): the edition of
// the DDbDP record P.Cair. Zen. 3 59450 (docs/demo-samples/fragmentary-greek/MANIFEST.md). This is not a general EpiDoc
// engine. It reads only the markup that record uses, with the attribute values it uses; anything else is reported as
// unsupported, so it never turns into plain text that looks like the papyrus had it.

/// <summary>A piece of the transcription, as the source encodes it.</summary>
public abstract record TranscriptionNode;

/// <summary>Text as the source has it. Runs of whitespace (the file's indentation) are one space.</summary>
public sealed record TranscriptionText(string Text) : TranscriptionNode;

public enum GapKind
{
    /// <summary><c>gap reason="lost" unit="character"</c> with a <c>quantity</c>.</summary>
    LostCharacters,

    /// <summary><c>gap reason="illegible" unit="character"</c> with a <c>quantity</c>.</summary>
    IllegibleCharacters,

    /// <summary><c>gap reason="lost" unit="line" extent="unknown"</c>.</summary>
    LostLinesUnknown,
}

/// <param name="Quantity">The source's count of characters; null when the extent is unknown.</param>
public sealed record TranscriptionGap(GapKind Kind, int? Quantity) : TranscriptionNode;

/// <summary><c>supplied reason="lost"</c>: lost from the support and restored by the editor.</summary>
public sealed record SuppliedText(IReadOnlyList<TranscriptionNode> Content) : TranscriptionNode;

/// <summary><c>unclear</c>: characters only partly preserved.</summary>
public sealed record UnclearText(IReadOnlyList<TranscriptionNode> Content) : TranscriptionNode;

/// <summary><c>add place="above"</c>: added above the line.</summary>
public sealed record AddedAboveLine(IReadOnlyList<TranscriptionNode> Content) : TranscriptionNode;

/// <summary><c>del rend="erasure"</c>: erased but legible.</summary>
public sealed record ErasedText(IReadOnlyList<TranscriptionNode> Content) : TranscriptionNode;

/// <summary>
/// <c>subst</c> of <c>add place="inline"</c> and <c>del rend="corrected"</c>: a correction where both texts are read. The
/// source names no hand, so no corrector is recorded.
/// </summary>
public sealed record Correction(IReadOnlyList<TranscriptionNode> Corrected, IReadOnlyList<TranscriptionNode> FirstWritten) : TranscriptionNode;

/// <summary><c>choice</c> of <c>orig</c> (the spelling as written) and <c>reg</c> (the editor's regularized form).</summary>
public sealed record Regularization(IReadOnlyList<TranscriptionNode> Written, IReadOnlyList<TranscriptionNode> Regularized) : TranscriptionNode;

/// <param name="Number">The source's <c>lb/@n</c>.</param>
/// <param name="ContinuesWord"><c>lb break="no"</c>: the line continues the last word of the line before.</param>
public sealed record TranscriptionLine(string Number, bool ContinuesWord, IReadOnlyList<TranscriptionNode> Content);

/// <summary>What the record's header and edition heading say about it, read from the file itself.</summary>
public sealed record SampleRecord(
    string Id,
    IReadOnlyList<KeyValuePair<string, string>> Identifiers,
    string? EditionTitle,
    string? EditionYear,
    string? EditionUri,
    string LicenceNotice,
    string? LicenceUri,
    string EditionLanguage);

public sealed record ParsedTranscription(SampleRecord? Record, IReadOnlyList<TranscriptionLine> Lines, IReadOnlyList<string> Unsupported);

public static partial class FragmentaryTranscription
{
    private static readonly XNamespace Tei = "http://www.tei-c.org/ns/1.0";

    // The identifiers shown, in this order, with the label the page gives them (the idno types are the source's).
    private static readonly (string Type, string Label)[] IdentifierTypes = [("TM", "TM"), ("HGV", "HGV"), ("ddb-hybrid", "DDbDP")];

    public static ParsedTranscription Parse(string xml)
    {
        var unsupported = new List<string>();
        XDocument document;
        try
        {
            // No DTD and no external resources: the record has neither, and none may be fetched.
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(new StringReader(xml), settings);
            document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        }
        catch (XmlException ex)
        {
            return new ParsedTranscription(null, [], [$"XML: {ex.Message}"]);
        }

        var record = ReadRecord(document, unsupported);
        var editions = document.Root?.Element(Tei + "text")?.Element(Tei + "body")?.Elements(Tei + "div")
            .Where(d => (string?)d.Attribute("type") == "edition").ToList() ?? [];
        if (editions.Count != 1)
        {
            unsupported.Add($"div[@type='edition'] × {editions.Count}");
            return new ParsedTranscription(record, [], unsupported);
        }

        var edition = editions[0];
        var parts = edition.Nodes().Where(n => !IsWhitespace(n)).ToList();
        if (parts is not [XElement { Name.LocalName: "ab" } ab] || ab.Name.Namespace != Tei || ab.HasAttributes)
        {
            unsupported.Add("div[@type='edition']: content other than one <ab>");
            return new ParsedTranscription(record, [], unsupported);
        }

        return new ParsedTranscription(record, ReadLines(ab, unsupported), unsupported);
    }

    private static SampleRecord? ReadRecord(XDocument document, List<string> unsupported)
    {
        var root = document.Root;
        var publication = root?.Element(Tei + "teiHeader")?.Element(Tei + "fileDesc")?.Element(Tei + "publicationStmt");
        var availability = publication?.Element(Tei + "availability")?.Element(Tei + "p");
        var id = (string?)root?.Attribute(XNamespace.Xml + "id");
        var language = (string?)root?.Element(Tei + "text")?.Element(Tei + "body")?.Elements(Tei + "div")
            .FirstOrDefault(d => (string?)d.Attribute("type") == "edition")?.Attribute(XNamespace.Xml + "lang");
        if (id is null || availability is null || language is null)
        {
            // The licence notice must come from the file itself, and the text must carry its language.
            unsupported.Add("teiHeader: missing xml:id, availability or the edition's xml:lang");
            return null;
        }

        var identifiers = IdentifierTypes
            .Select(t => (t.Label, Value: (string?)publication!.Elements(Tei + "idno").FirstOrDefault(i => (string?)i.Attribute("type") == t.Type)))
            .Where(t => t.Value is not null)
            .Select(t => new KeyValuePair<string, string>(t.Label, t.Value!))
            .ToList();
        var editionRef = root!.Element(Tei + "text")?.Element(Tei + "body")?.Element(Tei + "head")?.Element(Tei + "ref");
        return new SampleRecord(
            id,
            identifiers,
            (string?)editionRef?.Element(Tei + "title"),
            (string?)editionRef?.Element(Tei + "date"),
            (string?)editionRef?.Attribute("target"),
            Collapse(availability.Value).Trim(),
            (string?)availability.Element(Tei + "ref")?.Attribute("target"),
            language);
    }

    private static List<TranscriptionLine> ReadLines(XElement ab, List<string> unsupported)
    {
        var lines = new List<TranscriptionLine>();
        string? number = null;
        var continuesWord = false;
        var content = new List<TranscriptionNode>();

        void EndLine()
        {
            if (number is not null)
            {
                lines.Add(new TranscriptionLine(number, continuesWord, TrimEdges(content)));
            }
        }

        foreach (var node in ab.Nodes())
        {
            switch (node)
            {
                case XElement { Name.LocalName: "lb" } lb when lb.Name.Namespace == Tei:
                    EndLine();
                    content = [];
                    number = (string?)lb.Attribute("n");
                    var lineBreak = (string?)lb.Attribute("break");
                    continuesWord = lineBreak == "no";
                    if (number is null || (lineBreak is not null && lineBreak != "no") || !OnlyAttributes(lb, "n", "break") || !lb.IsEmpty)
                    {
                        unsupported.Add(Describe(lb));
                    }

                    break;
                case XText text when number is null:
                    if (!string.IsNullOrWhiteSpace(text.Value))
                    {
                        unsupported.Add("text before the first <lb>");
                    }

                    break;
                case XText text:
                    content.Add(new TranscriptionText(Collapse(text.Value)));
                    break;
                case XElement element when number is not null:
                    if (Inline(element, unsupported, inAlternative: false) is { } inline)
                    {
                        content.Add(inline);
                    }

                    break;
                default:
                    unsupported.Add(node is XElement e ? $"{Describe(e)} before the first <lb>" : node.NodeType.ToString());
                    break;
            }
        }

        EndLine();
        return lines;
    }

    /// <param name="inAlternative">Inside one reading of a correction or a regularization, where no other correction or
    /// regularization occurs in this record, so none is supported.</param>
    private static TranscriptionNode? Inline(XElement element, List<string> unsupported, bool inAlternative)
    {
        if (element.Name.Namespace != Tei)
        {
            unsupported.Add(Describe(element));
            return null;
        }

        switch (element.Name.LocalName)
        {
            case "gap" when OnlyAttributes(element, "reason", "unit", "quantity", "extent") && element.IsEmpty:
            {
                var reason = (string?)element.Attribute("reason");
                var unit = (string?)element.Attribute("unit");
                var quantity = (string?)element.Attribute("quantity");
                var extent = (string?)element.Attribute("extent");
                var count = int.TryParse(quantity, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) && n > 0 ? n : (int?)null;
                TranscriptionGap? gap = (reason, unit, count, quantity, extent) switch
                {
                    ("lost", "character", { } c, _, null) => new TranscriptionGap(GapKind.LostCharacters, c),
                    ("illegible", "character", { } c, _, null) => new TranscriptionGap(GapKind.IllegibleCharacters, c),
                    ("lost", "line", null, null, "unknown") => new TranscriptionGap(GapKind.LostLinesUnknown, null),
                    _ => null,
                };
                if (gap is null)
                {
                    unsupported.Add(Describe(element));
                }

                return gap;
            }
            case "supplied" when (string?)element.Attribute("reason") == "lost" && OnlyAttributes(element, "reason"):
                return new SuppliedText(Children(element, unsupported, inAlternative));
            case "unclear" when !element.HasAttributes:
                return new UnclearText(Children(element, unsupported, inAlternative));
            case "add" when (string?)element.Attribute("place") == "above" && OnlyAttributes(element, "place"):
                return new AddedAboveLine(Children(element, unsupported, inAlternative));
            case "del" when (string?)element.Attribute("rend") == "erasure" && OnlyAttributes(element, "rend"):
                return new ErasedText(Children(element, unsupported, inAlternative));
            case "subst" when !inAlternative && !element.HasAttributes:
            {
                var parts = Parts(element);
                var added = parts?.SingleOrDefault(p => p.Name == Tei + "add" && (string?)p.Attribute("place") == "inline" && OnlyAttributes(p, "place"));
                var deleted = parts?.SingleOrDefault(p => p.Name == Tei + "del" && (string?)p.Attribute("rend") == "corrected" && OnlyAttributes(p, "rend"));
                if (parts is not { Count: 2 } || added is null || deleted is null)
                {
                    break;
                }

                return new Correction(Children(added, unsupported, inAlternative: true), Children(deleted, unsupported, inAlternative: true));
            }
            case "choice" when !inAlternative && !element.HasAttributes:
            {
                var parts = Parts(element);
                var written = parts?.SingleOrDefault(p => p.Name == Tei + "orig" && !p.HasAttributes);
                var regularized = parts?.SingleOrDefault(p => p.Name == Tei + "reg" && !p.HasAttributes);
                if (parts is not { Count: 2 } || written is null || regularized is null)
                {
                    break;
                }

                return new Regularization(Children(written, unsupported, inAlternative: true), Children(regularized, unsupported, inAlternative: true));
            }
        }

        unsupported.Add(Describe(element));
        return null;
    }

    private static List<TranscriptionNode> Children(XElement element, List<string> unsupported, bool inAlternative)
    {
        var children = new List<TranscriptionNode>();
        foreach (var node in element.Nodes())
        {
            switch (node)
            {
                case XText text:
                    children.Add(new TranscriptionText(Collapse(text.Value)));
                    break;
                case XElement child when Inline(child, unsupported, inAlternative) is { } inline:
                    children.Add(inline);
                    break;
                case XElement:
                    break;
                default:
                    unsupported.Add($"{node.NodeType} in {Describe(element)}");
                    break;
            }
        }

        return children;
    }

    // The element children of a subst or choice, or null when it also holds text that is not whitespace.
    private static List<XElement>? Parts(XElement element) =>
        element.Nodes().All(n => n is XElement || IsWhitespace(n)) ? element.Elements().ToList() : null;

    // A line's own leading and trailing whitespace is the file's layout, not text.
    private static List<TranscriptionNode> TrimEdges(List<TranscriptionNode> content)
    {
        if (content is [TranscriptionText first, ..])
        {
            content[0] = first with { Text = first.Text.TrimStart() };
        }

        if (content is [.., TranscriptionText last])
        {
            content[^1] = last with { Text = last.Text.TrimEnd() };
        }

        content.RemoveAll(n => n is TranscriptionText { Text: "" });
        return content;
    }

    private static bool OnlyAttributes(XElement element, params string[] names) =>
        element.Attributes().All(a => a.Name.Namespace == XNamespace.None && names.Contains(a.Name.LocalName));

    private static bool IsWhitespace(XNode node) => node is XText text && string.IsNullOrWhiteSpace(text.Value);

    private static string Collapse(string text) => Whitespace().Replace(text, " ");

    // The element as it appears in the source, for the unsupported-markup message (technical, not translated).
    private static string Describe(XElement element) =>
        $"<{element.Name.LocalName}{string.Concat(element.Attributes().Select(a => $" {a.Name.LocalName}=\"{a.Value}\""))}>";

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
