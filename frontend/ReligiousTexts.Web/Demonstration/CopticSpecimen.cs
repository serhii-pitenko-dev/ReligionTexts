using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ReligiousTexts.Web.Demonstration;

// The model and the parser of ONE isolated M05 demonstration (INT-03, L10N-11, RDR-14): lines 8–10 of the Coptic
// SCRIPTORIUM record cpr.4.16 ("Honey Delivery"), shown as a Coptic typography specimen
// (docs/demo-samples/coptic/MANIFEST.md §3). This is not a TEI reader. It accepts only the markup of that range, with
// the attributes it uses, and applies the manifest's extraction rule; anything else is reported as unsupported, so the
// page shows an error instead of text that might not be the source's.

/// <summary>
/// One source line: its <c>lb/@n</c>, and its text, made only of the source's characters in file order, with one U+0020
/// between bound groups. No character is normalized, added, removed or reordered.
/// </summary>
public sealed record CopticLine(string Number, string Text);

/// <summary>What the record's header says about it, read from the file itself.</summary>
public sealed record CopticRecord(
    string Title,
    string? Urn,
    string Authority,
    string Annotation,
    string SourceUrl,
    string Edition,
    string Version,
    DateOnly? VersionDate,
    string LanguageIdent,
    string LanguageName,
    string LicenceNotice,
    string LicenceUri);

/// <summary>A combining mark of the lines, with every place it occurs, as substrings of the source text.</summary>
/// <param name="CodePoints">The mark, or for a stroke over two letters its two halves.</param>
/// <param name="Examples">Each occurrence: the base letter (or letters) with the mark, exactly as in the line.</param>
public sealed record CopticMark(CopticMarkKind Kind, IReadOnlyList<int> CodePoints, IReadOnlyList<string> Examples);

public enum CopticMarkKind
{
    /// <summary>U+0304 COMBINING MACRON after one letter.</summary>
    Macron,

    /// <summary>U+FE24 COMBINING MACRON LEFT HALF after a letter, closed by U+FE25 RIGHT HALF after the next one.</summary>
    MacronHalves,

    /// <summary>U+0323 COMBINING DOT BELOW after one letter.</summary>
    DotBelow,
}

public sealed record ParsedCopticSpecimen(
    CopticRecord? Record,
    IReadOnlyList<CopticLine> Lines,
    IReadOnlyList<CopticMark> Marks,
    IReadOnlyList<string> Unsupported);

public static partial class CopticSpecimen
{
    private static readonly XNamespace Tei = "http://www.tei-c.org/ns/1.0";
    private static readonly XName XmlLang = XNamespace.Xml + "lang";

    /// <summary>The reviewed lines (manifest §3): from <c>lb n="8"</c> up to, not including, <c>lb n="11"</c>.</summary>
    public static readonly IReadOnlyList<string> LineNumbers = ["8", "9", "10"];

    private const string StopLine = "11";

    public const string ExpectedLanguage = "cop";

    // The only elements, with the only attributes, that the excerpt holds.
    private static readonly Dictionary<string, XName[]> Allowed = new()
    {
        ["lb"] = ["n"],
        ["s"] = ["style"],
        ["p"] = [],
        ["phr"] = [],
        ["w"] = ["type", "lemma", XmlLang],
        ["m"] = [XmlLang],
    };

    public static ParsedCopticSpecimen Parse(string xml)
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
            return new ParsedCopticSpecimen(null, [], [], [$"XML: {ex.Message}"]);
        }

        var record = ReadRecord(document, unsupported);
        var body = document.Root?.Element(Tei + "text")?.Element(Tei + "body");
        var lines = body is null ? [] : ReadLines(body, unsupported);
        if (body is null)
        {
            unsupported.Add("text/body: missing");
        }

        var marks = lines.Count > 0 ? ReadMarks(lines, unsupported) : [];
        return new ParsedCopticSpecimen(record, lines, marks, unsupported);
    }

    private static CopticRecord? ReadRecord(XDocument document, List<string> unsupported)
    {
        var header = document.Root?.Element(Tei + "teiHeader");
        var fileDesc = header?.Element(Tei + "fileDesc");
        var titleStmt = fileDesc?.Element(Tei + "titleStmt");
        var title = titleStmt?.Element(Tei + "title");
        var publication = fileDesc?.Element(Tei + "publicationStmt");
        var licence = publication?.Element(Tei + "availability")?.Element(Tei + "licence");
        var language = header?.Element(Tei + "profileDesc")?.Element(Tei + "langUsage")?.Element(Tei + "language");
        var change = header?.Element(Tei + "revisionDesc")?.Element(Tei + "change");
        string? Resp(string resp) => (string?)titleStmt?.Elements(Tei + "respStmt")
            .FirstOrDefault(r => (string?)r.Element(Tei + "resp") == resp)?.Element(Tei + "name");

        var values = new Dictionary<string, string?>
        {
            ["title"] = (string?)title,
            ["authority"] = (string?)publication?.Element(Tei + "authority"),
            ["annotation"] = Resp("annotation"),
            ["source"] = Resp("source"),
            ["bibl"] = (string?)fileDesc?.Element(Tei + "sourceDesc")?.Element(Tei + "listBibl")?.Element(Tei + "bibl"),
            ["change/@n"] = (string?)change?.Attribute("n"),
            ["language/@ident"] = (string?)language?.Attribute("ident"),
            ["language"] = (string?)language,
            ["licence"] = (string?)licence,
            ["licence/@target"] = (string?)licence?.Attribute("target"),
        };
        var missing = values.Where(v => string.IsNullOrWhiteSpace(v.Value)).Select(v => v.Key).ToList();
        if (missing.Count > 0)
        {
            // Identity, licence and language must come from the file itself.
            unsupported.Add($"teiHeader: missing {string.Join(", ", missing)}");
            return null;
        }

        if (values["language/@ident"] != ExpectedLanguage)
        {
            unsupported.Add($"language/@ident: {values["language/@ident"]}");
            return null;
        }

        var when = (string?)change?.Attribute("when");
        return new CopticRecord(
            values["title"]!.Trim(),
            (string?)title?.Attribute("ref"),
            values["authority"]!.Trim(),
            values["annotation"]!.Trim(),
            values["source"]!.Trim(),
            values["bibl"]!.Trim(),
            values["change/@n"]!,
            DateOnly.TryParseExact(when, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null,
            values["language/@ident"]!,
            values["language"]!.Trim(),
            values["licence"]!.Trim(),
            values["licence/@target"]!);
    }

    // The manifest's extraction rule (§3): every text node of a w or m is "\n" + characters + "\n"; take the characters.
    // Tokens of one phr are concatenated, phr groups are joined by one U+0020, and each lb starts a line. Only text nodes
    // are read, never an element's whole value, so the text of an m is never taken a second time through its w.
    private static List<CopticLine> ReadLines(XElement body, List<string> unsupported)
    {
        // The range must be unambiguous: each of its two bounds occurs once in the body.
        foreach (var bound in new[] { LineNumbers[0], StopLine })
        {
            var count = body.Descendants(Tei + "lb").Count(lb => (string?)lb.Attribute("n") == bound);
            if (count != 1)
            {
                unsupported.Add($"<lb n=\"{bound}\"> occurs {count} times");
                return [];
            }
        }

        var lines = new List<CopticLine>();
        var started = false;
        var ended = false;
        string? number = null;
        var groups = new List<string>();
        XElement? groupOf = null;
        var group = new StringBuilder();

        void EndGroup()
        {
            if (group.Length > 0)
            {
                groups.Add(group.ToString());
                group.Clear();
            }

            groupOf = null;
        }

        void EndLine()
        {
            EndGroup();
            if (number is not null)
            {
                lines.Add(new CopticLine(number, string.Join(' ', groups)));
            }

            groups.Clear();
        }

        foreach (var node in body.DescendantNodes())
        {
            if (!started)
            {
                started = node is XElement { Name.LocalName: "lb" } first && first.Name.Namespace == Tei && (string?)first.Attribute("n") == LineNumbers[0];
                if (!started)
                {
                    continue;
                }
            }

            switch (node)
            {
                case XElement element:
                    if (element.Name.Namespace != Tei || !Allowed.TryGetValue(element.Name.LocalName, out var attributes))
                    {
                        unsupported.Add($"<{element.Name.LocalName}>");
                        continue;
                    }

                    foreach (var attribute in element.Attributes().Where(a => !attributes.Contains(a.Name)))
                    {
                        unsupported.Add($"<{element.Name.LocalName} {attribute.Name.LocalName}>");
                    }

                    var parent = element.Parent?.Name.LocalName;
                    if ((element.Name.LocalName == "w" && parent != "phr") || (element.Name.LocalName == "m" && parent != "w")
                        || (element.Name.LocalName is "lb" or "phr" && parent is "phr" or "w" or "m"))
                    {
                        unsupported.Add($"<{element.Name.LocalName}> inside <{parent}>");
                    }

                    if (element.Name.LocalName == "w" && element.Elements().Any() && element.Nodes().OfType<XText>().Any(t => !IsLineFeeds(t.Value)))
                    {
                        unsupported.Add("<w> with both text and <m>");
                    }

                    if (element.Name.LocalName == "lb")
                    {
                        var n = (string?)element.Attribute("n");
                        if (n == StopLine)
                        {
                            ended = true;
                            break;
                        }

                        EndLine();
                        var expected = lines.Count < LineNumbers.Count ? LineNumbers[lines.Count] : null;
                        if (n != expected)
                        {
                            unsupported.Add($"<lb n=\"{n}\"> where {expected ?? "the end"} was expected");
                        }

                        number = n;
                    }

                    continue;

                case XCData:
                    unsupported.Add("CDATA");
                    continue;

                case XText text:
                    var owner = text.Parent?.Name.LocalName;
                    if (IsLineFeeds(text.Value))
                    {
                        continue;
                    }

                    var token = TokenPattern().Match(text.Value);
                    var phr = owner switch
                    {
                        "w" => text.Parent!.Parent,
                        "m" => text.Parent!.Parent?.Parent,
                        _ => null,
                    };
                    if (!token.Success || phr?.Name.LocalName != "phr")
                    {
                        unsupported.Add($"text in <{owner}>: {text.Value.Trim()}");
                        continue;
                    }

                    if (!ReferenceEquals(phr, groupOf))
                    {
                        EndGroup();
                        groupOf = phr;
                    }

                    group.Append(token.Groups[1].Value);
                    continue;

                default:
                    unsupported.Add(node.NodeType.ToString());
                    continue;
            }

            if (ended)
            {
                break;
            }
        }

        if (!started || !ended)
        {
            unsupported.Add(!started ? $"<lb n=\"{LineNumbers[0]}\">: missing" : $"<lb n=\"{StopLine}\">: missing");
            return [];
        }

        EndLine();
        if (lines.Count != LineNumbers.Count || lines.Any(l => l.Text.Length == 0))
        {
            unsupported.Add($"lines: {string.Join(", ", lines.Select(l => l.Number))}");
        }

        return lines;
    }

    // Each mark with every occurrence, taken as substrings of the lines (so nothing is rebuilt or normalized). A mark
    // other than these three kinds, or a left half without its right half on the next letter, is unsupported.
    private static List<CopticMark> ReadMarks(IReadOnlyList<CopticLine> lines, List<string> unsupported)
    {
        var examples = new Dictionary<CopticMarkKind, List<string>>
        {
            [CopticMarkKind.Macron] = [],
            [CopticMarkKind.MacronHalves] = [],
            [CopticMarkKind.DotBelow] = [],
        };
        foreach (var line in lines)
        {
            var runes = line.Text.EnumerateRunes().ToArray();
            var offsets = new int[runes.Length + 1];
            for (var i = 0; i < runes.Length; i++)
            {
                offsets[i + 1] = offsets[i] + runes[i].Utf16SequenceLength;
            }

            for (var i = 0; i < runes.Length; i++)
            {
                if (Rune.GetUnicodeCategory(runes[i]) != UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                var hasBase = i > 0 && Rune.GetUnicodeCategory(runes[i - 1]) is not (UnicodeCategory.NonSpacingMark or UnicodeCategory.SpaceSeparator);
                switch (runes[i].Value)
                {
                    case 0x0304 when hasBase:
                        examples[CopticMarkKind.Macron].Add(line.Text[offsets[i - 1]..offsets[i + 1]]);
                        break;
                    case 0x0323 when hasBase:
                        examples[CopticMarkKind.DotBelow].Add(line.Text[offsets[i - 1]..offsets[i + 1]]);
                        break;
                    case 0xFE24 when hasBase && i + 2 < runes.Length && runes[i + 2].Value == 0xFE25
                                     && Rune.GetUnicodeCategory(runes[i + 1]) is UnicodeCategory.LowercaseLetter or UnicodeCategory.UppercaseLetter:
                        examples[CopticMarkKind.MacronHalves].Add(line.Text[offsets[i - 1]..offsets[i + 3]]);
                        i += 2;
                        break;
                    default:
                        unsupported.Add($"mark U+{runes[i].Value:X4} in line {line.Number}");
                        break;
                }
            }
        }

        return
        [
            .. examples.Where(e => e.Value.Count > 0).Select(e => new CopticMark(e.Key, e.Key switch
            {
                CopticMarkKind.Macron => [0x0304],
                CopticMarkKind.MacronHalves => [0xFE24, 0xFE25],
                _ => [0x0323],
            }, e.Value)),
        ];
    }

    private static bool IsLineFeeds(string value) => value.All(c => c == '\n');

    [GeneratedRegex(@"\A\n(\S+)\n\z")]
    private static partial Regex TokenPattern();
}
