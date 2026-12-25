using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads one book of the Vipassana Research Institute's Chaṭṭha Saṅgāyana Tipiṭaka XML (repository
/// <c>VipassanaTech/tipitaka-xml</c>, a <c>*.mul.xml</c> file in a script directory such as <c>romn</c>) whose book is a
/// verse collection divided into vaggas, as the Dhammapada (<c>s0502m.mul.xml</c>, book <c>kn2</c>). The package is the
/// XML file itself. One rule version; its rules never change.
/// </summary>
/// <remarks>
/// <para><b>Safe XML:</b> no DTD, no external resources, character checking on. The encoding comes from the byte order
/// mark (the files are UTF-16). Line ends are as the XML parser reports them (CR LF becomes LF, XML 1.0 §2.11); nothing
/// else is changed: no trimming, whitespace change, Unicode normalization or spelling change.</para>
/// <para>
/// <b>Version 1</b> (M08). Supported structure; everything else is a finding, never dropped or guessed:
/// <list type="bullet">
/// <item><c>TEI.2</c> with an empty <c>teiHeader</c> and a <c>text</c> of an empty <c>front</c>, a <c>body</c> and an empty
/// <c>back</c>; a processing instruction is allowed only before the root; no comments.</item>
/// <item>In the body, before the book: paragraphs <c>p rend="centre"</c> (the homage line) and <c>p rend="nikaya"</c> (the
/// collection title). They are not the book's text: they are recorded as not imported. Then exactly one
/// <c>div type="book"</c> whose <c>id</c> and <c>n</c> are the requested book code. Nothing after it.</item>
/// <item>In the book: <c>head rend="book"</c> (the book title, text only), then the vaggas <c>div type="vagga"</c> with
/// <c>id</c> <c>{book}_{k}</c> for k = 1, 2, 3, … and an <c>n</c> attribute. The id and the head's number identify the
/// vagga and must agree; an <c>n</c> that differs from the id is a source discrepancy, recorded (in the Dhammapada the
/// ninth vagga has <c>id="kn2_9" n="kn2_2"</c>), and not used. Then optionally a closing section of paragraphs with
/// <c>rend</c> <c>bodytext</c>, <c>gatha1</c>, <c>gatha2</c>, <c>gatha3</c>, <c>gathalast</c> or <c>centre</c> (in the
/// Dhammapada: the summary verses (uddāna) and the book's end line). The closing section is recorded as not imported,
/// with its paragraphs, notes, page breaks and characters counted.</item>
/// <item>In a vagga: <c>head rend="chapter"</c> of the form <c>{k}. {name}</c> (text only), which gives the chapter label
/// <c>k</c> and the title <c>name</c> verbatim; then verses; then optionally one <c>trailer rend="centre"</c> (text only),
/// kept verbatim as the chapter's closing line.</item>
/// <item>A verse is <c>p rend="hangnum" n="{n}"</c> whose content is exactly <c>hi rend="paranum"</c> with the text
/// <c>n</c> and <c>hi rend="dot"</c> with the text <c>.</c>, followed by one or more gāthā paragraphs <c>p rend</c>
/// <c>gatha1</c>, <c>gatha2</c>, <c>gatha3</c> or <c>gathalast</c>. The label is <c>n</c>; the source locator is
/// <c>{vagga id}:{n}</c>.</item>
/// <item>A gāthā paragraph contains character data, <c>pb</c> page breaks (attributes <c>ed</c> and <c>n</c> only, empty)
/// and <c>note</c> elements (no attributes, character data only).</item>
/// </list>
/// Between the blocks only whitespace is allowed.
/// </para>
/// <para>
/// <b>Verse text and markup</b> (schema 2): every gāthā paragraph start is a <c>paragraph</c> milestone with the
/// paragraph's <c>rend</c> as its style. The text is the character data of the verse's gāthā paragraphs and the
/// whitespace between them, from the start of the first to the end of the last; note content is outside the text. A
/// note is a <c>footnote</c> note without a caller (VRI's notes are variant readings with their witnesses, such as
/// «anupāyinī (ka.)»). A page break is kept as an empty span with the style <c>pb</c> and its attributes <c>ed</c> and
/// <c>n</c> verbatim: the schema-2 form of an empty source element; it adds no text.
/// </para>
/// </remarks>
internal sealed partial class VriCstAdapter : IUsfxSourceAdapter
{
    private const long MaxFileBytes = 50L * 1024 * 1024;
    private const int FindingsShown = 50;

    private static readonly string[] SupportedVersions = ["1"];
    private static readonly HashSet<string> GathaStyles = new(StringComparer.Ordinal) { "gatha1", "gatha2", "gatha3", "gathalast" };
    private static readonly HashSet<string> ClosingStyles = new(StringComparer.Ordinal) { "bodytext", "gatha1", "gatha2", "gatha3", "gathalast", "centre" };

    public string AdapterId => "vri-cst";

    public IReadOnlyList<string> Versions => SupportedVersions;

    public string ContentDigestMethod(string version) => version == "1"
        ? "rt-content-v4"
        : throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version));

    public ParsedBook ReadBook(Stream package, string bookCode, string version)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookCode);
        if (version != "1")
        {
            throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version));
        }

        using var buffer = new MemoryStream();
        CopyLimited(package, buffer);
        buffer.Position = 0;
        XDocument document;
        try
        {
            using var reader = XmlReader.Create(buffer, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                CheckCharacters = true,
                IgnoreWhitespace = false,
                IgnoreComments = false,
                IgnoreProcessingInstructions = false,
            });
            document = XDocument.Load(reader, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
        }
        catch (XmlException exception)
        {
            throw new SourceFormatException([$"The file is not well-formed XML: {exception.Message}"]);
        }

        return new Reader(bookCode).Read(document);
    }

    private static void CopyLimited(Stream source, Stream target)
    {
        var chunk = new byte[81920];
        long total = 0;
        int read;
        while ((read = source.Read(chunk, 0, chunk.Length)) > 0)
        {
            total += read;
            if (total > MaxFileBytes)
            {
                throw new SourceFormatException([$"The file is larger than {MaxFileBytes} bytes."]);
            }

            target.Write(chunk, 0, read);
        }
    }

    private static int LineOf(XObject node) => node is IXmlLineInfo info && info.HasLineInfo() ? info.LineNumber : 0;

    private static string Shorten(string value) => value.Length <= 60 ? value : value[..60] + "…";

    [GeneratedRegex(@"^([1-9][0-9]*)\. (.+)$", RegexOptions.CultureInvariant | RegexOptions.Singleline, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ChapterHeadPattern();

    [GeneratedRegex(@"^[1-9][0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NumberPattern();

    private sealed class Reader(string bookCode)
    {
        private readonly List<string> _findings = [];
        private readonly List<string> _notImported = [];

        public ParsedBook Read(XDocument document)
        {
            foreach (var node in document.Nodes())
            {
                if (node is XComment)
                {
                    Finding(node, "a comment is not supported.");
                }
                else if (node is XProcessingInstruction && document.Root is { } root && node.IsAfter(root))
                {
                    Finding(node, "a processing instruction after the root element is not supported.");
                }
            }

            var tei = document.Root!;
            if (tei.Name.LocalName != "TEI.2" || tei.Name.NamespaceName.Length != 0)
            {
                return Fail(tei, $"the root element is '{tei.Name}', not TEI.2.");
            }

            var top = Children(tei);
            if (top.Count != 2 || top[0].Name != "teiHeader" || top[1].Name != "text")
            {
                return Fail(tei, "TEI.2 must contain exactly teiHeader and text.");
            }

            ExpectEmpty(top[0]);
            var parts = Children(top[1]);
            if (parts.Count != 3 || parts[0].Name != "front" || parts[1].Name != "body" || parts[2].Name != "back")
            {
                return Fail(top[1], "text must contain exactly front, body and back.");
            }

            ExpectEmpty(parts[0]);
            ExpectEmpty(parts[2]);
            var body = parts[1];
            XElement? book = null;
            foreach (var element in Children(body))
            {
                if (book is not null)
                {
                    Finding(element, $"'{element.Name}' after the book is not supported.");
                }
                else if (element.Name == "div" && Attr(element, "type") == "book")
                {
                    book = element;
                }
                else if (element.Name == "p" && Attr(element, "rend") is "centre" or "nikaya" && OnlyAttributes(element, "rend")
                         && TextOnly(element) is { } text)
                {
                    _notImported.Add(Attr(element, "rend") == "centre"
                        ? $"the homage line before the book (line {LineOf(element)}): «{text}»"
                        : $"the collection title before the book (line {LineOf(element)}): «{text}»");
                }
                else
                {
                    Finding(element, $"'{Describe(element)}' before the book is not supported.");
                }
            }

            if (book is null)
            {
                return Fail(body, "the body has no div type=\"book\".");
            }

            if (Attr(book, "id") != bookCode || Attr(book, "n") != bookCode || !OnlyAttributes(book, "id", "n", "type"))
            {
                return Fail(book, $"the book div is '{Attr(book, "id")}', not the requested book '{bookCode}' (id and n), or has other attributes.");
            }

            var items = Children(book);
            if (items.Count == 0 || items[0].Name != "head" || Attr(items[0], "rend") != "book" || !OnlyAttributes(items[0], "rend")
                || TextOnly(items[0]) is not { } title)
            {
                return Fail(book, "the book must start with head rend=\"book\" containing text only.");
            }

            var chapters = new List<ParsedChapter>();
            var closing = new List<XElement>();
            foreach (var element in items.Skip(1))
            {
                if (element.Name == "div" && closing.Count == 0)
                {
                    var expected = $"{bookCode}_{chapters.Count + 1}";
                    if (Attr(element, "type") != "vagga" || Attr(element, "id") != expected || Attr(element, "n") is not { Length: > 0 } n
                        || !OnlyAttributes(element, "id", "n", "type"))
                    {
                        Finding(element, $"a div that is not vagga '{expected}' (type, id and an n attribute) is not supported.");
                        continue;
                    }

                    if (n != expected)
                    {
                        _notImported.Add($"the n attribute «{n}» of vagga {expected} (line {LineOf(element)}), which differs from its id; " +
                            "the id and the head's number identify the vagga");
                    }

                    if (Vagga(element, chapters.Count + 1) is { } chapter)
                    {
                        chapters.Add(chapter);
                    }
                }
                else if (element.Name == "p" && Attr(element, "rend") is { } rend && ClosingStyles.Contains(rend) && OnlyAttributes(element, "rend"))
                {
                    closing.Add(element);
                }
                else
                {
                    Finding(element, $"'{Describe(element)}' in the book is not supported here.");
                }
            }

            if (closing.Count > 0)
            {
                RecordClosing(closing, chapters.Count);
            }

            if (_findings.Count > 0)
            {
                throw new SourceFormatException(_findings.Take(FindingsShown).ToList());
            }

            return new ParsedBook(bookCode, title, chapters, $"div id=\"{bookCode}\"", _notImported);
        }

        private ParsedChapter? Vagga(XElement vagga, int number)
        {
            var items = Children(vagga);
            if (items.Count == 0 || items[0].Name != "head" || Attr(items[0], "rend") != "chapter" || !OnlyAttributes(items[0], "rend")
                || TextOnly(items[0]) is not { } head || ChapterHeadPattern().Match(head) is not { Success: true } match)
            {
                Finding(vagga, "a vagga must start with head rend=\"chapter\" of the form '{number}. {name}' (text only).");
                return null;
            }

            var label = match.Groups[1].Value;
            if (label != number.ToString(CultureInfo.InvariantCulture))
            {
                Finding(items[0], $"the vagga head number '{label}' is not the vagga's number {number}.");
            }

            var verses = new List<ParsedVerse>();
            string? closingLine = null;
            var i = 1;
            while (i < items.Count)
            {
                var element = items[i];
                if (closingLine is not null)
                {
                    Finding(element, $"'{Describe(element)}' after the vagga's closing line is not supported.");
                    i++;
                    continue;
                }

                if (element.Name == "trailer")
                {
                    if (Attr(element, "rend") == "centre" && OnlyAttributes(element, "rend") && TextOnly(element) is { } trailer)
                    {
                        closingLine = trailer;
                    }
                    else
                    {
                        Finding(element, "a trailer must be rend=\"centre\" with text only.");
                    }

                    i++;
                    continue;
                }

                if (element.Name != "p" || Attr(element, "rend") != "hangnum")
                {
                    Finding(element, $"'{Describe(element)}' where a verse number (p rend=\"hangnum\") is expected is not supported.");
                    i++;
                    continue;
                }

                var end = i + 1;
                while (end < items.Count && items[end].Name == "p" && Attr(items[end], "rend") is { } rend && GathaStyles.Contains(rend))
                {
                    end++;
                }

                if (Verse(vagga, element, items.Skip(i + 1).Take(end - i - 1).ToList()) is { } verse)
                {
                    verses.Add(verse);
                }

                i = end;
            }

            return new ParsedChapter(label, verses, LineOf(vagga), match.Groups[2].Value, closingLine);
        }

        private ParsedVerse? Verse(XElement vagga, XElement number, IReadOnlyList<XElement> lines)
        {
            var n = Attr(number, "n");
            if (n is null || !NumberPattern().IsMatch(n) || !OnlyAttributes(number, "n", "rend"))
            {
                Finding(number, "a verse number needs n with a whole number from 1 and no other attributes.");
                return null;
            }

            var shown = number.Nodes().ToList();
            if (shown.Count != 2 || shown[0] is not XElement paranum || shown[1] is not XElement dot
                || paranum.Name != "hi" || Attr(paranum, "rend") != "paranum" || !OnlyAttributes(paranum, "rend") || TextOnly(paranum) != n
                || dot.Name != "hi" || Attr(dot, "rend") != "dot" || !OnlyAttributes(dot, "rend") || TextOnly(dot) != ".")
            {
                Finding(number, $"verse number {n} must contain exactly hi rend=\"paranum\" «{n}» and hi rend=\"dot\" «.».");
                return null;
            }

            if (lines.Count == 0)
            {
                Finding(number, $"verse {n} has no gāthā paragraph.");
                return null;
            }

            var nodes = new List<MarkupNode>();
            var text = new StringBuilder();
            var findings = _findings.Count;
            for (var l = 0; l < lines.Count; l++)
            {
                var line = lines[l];
                if (!OnlyAttributes(line, "rend"))
                {
                    Finding(line, $"a gāthā paragraph of verse {n} has attributes other than rend.");
                }

                if (l > 0)
                {
                    // The whitespace between two gāthā paragraphs of the verse (Children allowed only whitespace there).
                    var between = string.Concat(line.NodesBeforeSelf().Where(x => x.IsAfter(lines[l - 1])).OfType<XText>().Select(t => t.Value));
                    AddText(nodes, text, between);
                }

                nodes.Add(new MarkupMilestone(SegmentMarkup.ParagraphKind, Attr(line, "rend")!));
                foreach (var node in line.Nodes())
                {
                    switch (node)
                    {
                        case XText characters:
                            AddText(nodes, text, characters.Value);
                            break;
                        case XElement { Name.LocalName: "pb" } pb when pb.Name.NamespaceName.Length == 0 && !pb.Nodes().Any()
                            && OnlyAttributes(pb, "ed", "n") && Attr(pb, "ed") is { Length: > 0 } ed && Attr(pb, "n") is { Length: > 0 } page:
                            nodes.Add(new MarkupSpan("pb", [new("ed", ed), new("n", page)], []));
                            break;
                        case XElement { Name.LocalName: "note" } note when note.Name.NamespaceName.Length == 0 && !note.Attributes().Any()
                            && TextOnly(note) is { } content:
                            nodes.Add(new MarkupNote(SegmentMarkup.FootnoteKind, null, [new MarkupText(content)]));
                            break;
                        default:
                            Finding(node, $"'{(node is XElement e ? Describe(e) : node.NodeType.ToString())}' in a gāthā paragraph of verse {n} is not supported.");
                            break;
                    }
                }
            }

            if (_findings.Count > findings)
            {
                return null;
            }

            try
            {
                return new ParsedVerse(n, $"{Attr(vagga, "id")}:{n}", text.ToString(), LineOf(number),
                    SegmentMarkup.Create(SegmentMarkup.SpanSchemaVersion, nodes));
            }
            catch (Domain.Common.DomainInvariantException exception)
            {
                Finding(number, $"verse {n} cannot be kept as markup: {exception.Message}");
                return null;
            }
        }

        private void RecordClosing(IReadOnlyList<XElement> closing, int vaggas)
        {
            var notes = closing.Sum(p => p.Descendants("note").Count());
            var pages = closing.Sum(p => p.Descendants("pb").Count());
            foreach (var other in closing.SelectMany(p => p.Descendants()).Where(e => e.Name.LocalName is not ("note" or "pb")))
            {
                Finding(other, $"'{Describe(other)}' in the closing section is not supported.");
            }

            var characters = closing.Sum(p => p.Nodes().OfType<XText>().Sum(t => t.Value.Length));
            var styles = closing.GroupBy(p => Attr(p, "rend")!).Select(g => $"{g.Count()} {g.Key}");
            _notImported.Add(
                $"the closing section after vagga {vaggas} (lines {LineOf(closing[0])}–{LineOf(closing[^1])}): {closing.Count} paragraphs " +
                $"({string.Join(", ", styles)}), {notes} notes, {pages} page breaks, {characters} characters of text outside notes; " +
                $"it ends with «{Shorten(string.Concat(closing[^1].Nodes().OfType<XText>().Select(t => t.Value)))}»");
        }

        private static void AddText(List<MarkupNode> nodes, StringBuilder text, string value)
        {
            if (value.Length == 0)
            {
                return;
            }

            text.Append(value);
            if (nodes.Count > 0 && nodes[^1] is MarkupText last)
            {
                nodes[^1] = new MarkupText(last.Value + value);
            }
            else
            {
                nodes.Add(new MarkupText(value));
            }
        }

        // The element children; any non-whitespace character data or comment between them is a finding.
        private List<XElement> Children(XElement parent)
        {
            var elements = new List<XElement>();
            foreach (var node in parent.Nodes())
            {
                switch (node)
                {
                    case XElement element when element.Name.NamespaceName.Length == 0:
                        elements.Add(element);
                        break;
                    case XText text when string.IsNullOrWhiteSpace(text.Value):
                        break;
                    case XText text:
                        Finding(node, $"text '{Shorten(text.Value)}' directly in '{parent.Name}' is not supported.");
                        break;
                    default:
                        Finding(node, $"a {node.NodeType} in '{parent.Name}' is not supported.");
                        break;
                }
            }

            return elements;
        }

        // The element's character data when it has only character data (and no attributes other than allowed), else null.
        private static string? TextOnly(XElement element)
        {
            var nodes = element.Nodes().ToList();
            return nodes.Count > 0 && nodes.All(n => n is XText) && string.Concat(nodes.Cast<XText>().Select(t => t.Value)) is { Length: > 0 } value
                && !string.IsNullOrWhiteSpace(value)
                ? value
                : null;
        }

        private void ExpectEmpty(XElement element)
        {
            if (element.HasAttributes || element.Nodes().Any(n => n is not XText t || !string.IsNullOrWhiteSpace(t.Value)))
            {
                Finding(element, $"'{element.Name}' must be empty.");
            }
        }

        private static string? Attr(XElement element, string name) => element.Attribute(name)?.Value;

        private static bool OnlyAttributes(XElement element, params string[] names) =>
            element.Attributes().All(a => a.Name.NamespaceName.Length == 0 && names.Contains(a.Name.LocalName, StringComparer.Ordinal));

        private static string Describe(XElement element) =>
            element.Attribute("rend") is { } rend ? $"{element.Name} rend=\"{rend.Value}\"" : element.Name.ToString();

        private void Finding(XObject at, string message) => _findings.Add($"Line {LineOf(at)}: {message}");

        private ParsedBook Fail(XObject at, string message)
        {
            Finding(at, message);
            throw new SourceFormatException(_findings.Take(FindingsShown).ToList());
        }
    }
}
