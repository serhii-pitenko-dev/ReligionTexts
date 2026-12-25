using System.Text;
using System.Xml;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <remarks>
/// <para>
/// <b>Version 3</b> (M08, run 20261116-002) reads the eBible USFX markup of the World English Bible and the
/// Kulish/Puluj Bible as found in their John (SOURCE_FORMAT_ANALYSIS §1), keeping all of it in segment markup schema 2;
/// versions 1 and 2 are unchanged. Supported structure (everything else is a finding, never silently dropped):
/// </para>
/// <list type="bullet">
/// <item>Book metadata before the first chapter: <c>id</c>, <c>ide</c> (charset UTF-8 only), the running header
/// <c>h</c> (the book title), <c>toc</c> entries and the main title lines <c>p style="mt1"</c> and <c>"mt2"</c>.</item>
/// <item>Chapter milestones <c>c id</c> between blocks. Blocks after a chapter milestone: paragraphs
/// <c>p style="p"</c>, <c>"m"</c> and <c>"nb"</c>, and poetic lines <c>q style="q1"</c> or <c>"q2"</c> (a <c>level</c>
/// attribute must agree with the style). Every block start is a <c>paragraph</c> milestone with the source's style, in
/// the verse it falls in or, between verses, at the start of the next verse (as version 2). A block start after a
/// chapter's last verse, nested blocks and blocks spanning chapters are findings.</item>
/// <item>Verse milestones <c>v id bcv</c> … <c>ve</c> inside blocks; a verse may span blocks, and between blocks inside
/// a verse only whitespace is allowed.</item>
/// <item>Inside a verse: spans <c>w</c> (attribute <c>s</c> only; in the verse or in <c>wj</c>) and <c>wj</c> (no
/// attributes; in the verse), kept as schema-2 spans with the source's element name as style and its attributes; their
/// character data is verse text. Notes <c>f</c> (children <c>fr</c>, <c>ft</c>) and <c>x</c> (children <c>xo</c>,
/// <c>xt</c>), attribute <c>caller</c> only, with <c>ref tgt</c> inside <c>ft</c> or <c>xt</c>: kept as schema-2 notes of
/// kind <c>footnote</c> and <c>crossref</c> whose content is not verse text.</item>
/// </list>
/// <para>
/// <b>Verse text</b>: every character between <c>v</c> and <c>ve</c> outside notes, exactly as the XML parser reports it
/// (nothing trimmed or normalized); the markup's text nodes outside notes are exactly that text.
/// </para>
/// </remarks>
internal sealed partial class EbibleUsfxAdapter
{
    private sealed class BookReaderVersion3(XmlReader reader, string bookCode, string entryName)
    {
        private static readonly string[] BlockStyles = ["p", "m", "nb"];
        private static readonly string[] LineStyles = ["q1", "q2"];

        private readonly IXmlLineInfo _line = (IXmlLineInfo)reader;
        private readonly List<string> _findings = [];
        private readonly List<ParsedChapter> _chapters = [];
        private readonly List<string> _pendingBlocks = [];
        private readonly Stack<Frame> _frames = new();
        private string? _title;
        private (string Label, int Line, List<ParsedVerse> Verses)? _chapter;
        private bool _chapterHasBlock;
        private string? _block;
        private VerseFrame? _verse;

        public ParsedBook Read()
        {
            var depth = reader.Depth;
            if (reader.IsEmptyElement)
            {
                throw new SourceFormatException([$"Line {_line.LineNumber}: book {bookCode} is empty."]);
            }

            while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        Element();
                        break;
                    case XmlNodeType.EndElement:
                        EndElement();
                        break;
                    case XmlNodeType.Text or XmlNodeType.Whitespace or XmlNodeType.SignificantWhitespace or XmlNodeType.CDATA:
                        Characters();
                        break;
                    default:
                        Finding($"unsupported {reader.NodeType} node.");
                        break;
                }
            }

            if (_verse is not null)
            {
                Finding($"verse {_verse.Locator} has no end milestone.");
            }

            CloseChapter();
            return _findings.Count == 0
                ? new ParsedBook(bookCode, _title, _chapters, entryName)
                : throw new SourceFormatException(_findings);
        }

        private void Element()
        {
            var name = reader.LocalName;
            if (_frames.Count > 0)
            {
                SpanOrNote(name);
                return;
            }

            if (_chapter is null && _chapters.Count == 0)
            {
                Metadata(name);
                return;
            }

            switch (name)
            {
                case "c" when _block is null && _verse is null:
                    RequireEmpty(name);
                    CloseChapter();
                    _chapter = (reader.GetAttribute("id") ?? "", _line.LineNumber, []);
                    _chapterHasBlock = false;
                    if (_chapter.Value.Label.Length == 0)
                    {
                        Finding("a chapter milestone has no id.");
                    }

                    break;
                case "c":
                    Finding(_verse is not null
                        ? $"a chapter starts inside verse {_verse.Locator}."
                        : "a chapter starts inside a paragraph; paragraphs spanning chapters are not supported.");
                    RequireEmpty(name);
                    break;
                case "p" or "q" when _chapter is not null && _block is null:
                    Block(name);
                    break;
                case "v" when _block is not null && _verse is null:
                    RequireEmpty(name);
                    _verse = new VerseFrame(reader.GetAttribute("id") ?? "", reader.GetAttribute("bcv") ?? "", _line.LineNumber);
                    if (_verse.Label.Length == 0 || _verse.Locator.Length == 0)
                    {
                        Finding("a verse milestone has no id or bcv.");
                    }

                    _verse.Nodes.AddRange(_pendingBlocks.Select(s => new MarkupMilestone(SegmentMarkup.ParagraphKind, s)));
                    _pendingBlocks.Clear();
                    break;
                case "ve" when _verse is not null:
                    RequireEmpty(name);
                    EndVerse();
                    break;
                case "w" or "wj" or "f" or "x" when _verse is not null:
                    SpanOrNote(name);
                    break;
                default:
                    Finding($"element '{name}'{Describe()} is not supported here.");
                    SkipElement();
                    break;
            }
        }

        private void Metadata(string name)
        {
            switch (name)
            {
                case "id" or "toc":
                    ReadPlainContent(name);
                    break;
                case "h":
                    var content = ReadPlainContent(name);
                    if (_title is not null)
                    {
                        throw new SourceFormatException([$"Line {_line.LineNumber}: book {bookCode} has more than one 'h'."]);
                    }

                    _title = content.EndsWith('\n') ? content[..^1] : content;
                    break;
                case "ide":
                    if (!string.Equals(reader.GetAttribute("charset"), "UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        Finding($"'ide' declares charset '{reader.GetAttribute("charset")}'; only UTF-8 is supported.");
                    }

                    RequireEmpty(name);
                    break;
                case "p" when reader.GetAttribute("style") is "mt1" or "mt2":
                    ReadPlainContent(name);
                    break;
                case "c":
                    RequireEmpty(name);
                    _chapter = (reader.GetAttribute("id") ?? "", _line.LineNumber, []);
                    _chapterHasBlock = false;
                    if (_chapter.Value.Label.Length == 0)
                    {
                        Finding("a chapter milestone has no id.");
                    }

                    break;
                default:
                    Finding($"element '{name}'{Describe()} before the first chapter is not supported.");
                    SkipElement();
                    break;
            }
        }

        private void Block(string name)
        {
            var style = reader.GetAttribute("style");
            var level = reader.GetAttribute("level");
            var supported = name == "p" ? BlockStyles.Contains(style) && level is null : LineStyles.Contains(style) && (level is null || style == $"q{level}");
            if (!supported)
            {
                Finding($"block '{name}'{Describe()} is not supported.");
                SkipElement();
                return;
            }

            if (_verse is not null)
            {
                _verse.FlushRun();
                _verse.Nodes.Add(new MarkupMilestone(SegmentMarkup.ParagraphKind, style!));
            }
            else
            {
                _pendingBlocks.Add(style!);
            }

            _chapterHasBlock = true;
            _block = reader.IsEmptyElement ? null : name;
        }

        // Spans and notes inside a verse. The parent decides what may occur.
        private void SpanOrNote(string name)
        {
            var parent = _frames.Count > 0 ? _frames.Peek().Element : "verse";
            var inNote = _frames.Any(f => f.Note is not null);
            var (allowed, attribute) = name switch
            {
                "w" => (parent is "verse" or "wj", "s"),
                "wj" => (parent == "verse", null),
                "f" or "x" => (parent == "verse", "caller"),
                "fr" or "ft" => (parent == "f", null),
                "xo" or "xt" => (parent == "x", null),
                "ref" => (parent is "ft" or "xt", "tgt"),
                _ => (false, null),
            };
            if (!allowed || !AttributesAre(attribute))
            {
                Finding($"element '{name}'{Describe()} inside {(inNote ? "a note" : $"verse {_verse!.Locator}")} (in '{parent}') is not supported.");
                SkipElement();
                return;
            }

            (_frames.Count > 0 ? _frames.Peek().Content : _verse!).FlushRun();
            var frame = name is "f" or "x"
                ? new Frame(name, note: name == "f" ? SegmentMarkup.FootnoteKind : SegmentMarkup.CrossReferenceKind, caller: reader.GetAttribute("caller"))
                : new Frame(name, attributes: attribute is null || reader.GetAttribute(attribute) is not { } value
                    ? [] : [new KeyValuePair<string, string>(attribute, value)]);
            _frames.Push(frame);
            if (reader.IsEmptyElement)
            {
                CloseFrame();
            }
        }

        private void EndElement()
        {
            if (_frames.Count > 0 && reader.LocalName == _frames.Peek().Element)
            {
                CloseFrame();
            }
            else if (_frames.Count == 0 && reader.LocalName == _block)
            {
                _block = null;
            }
            else
            {
                Finding($"unexpected end of element '{reader.LocalName}'.");
            }
        }

        private void CloseFrame()
        {
            var frame = _frames.Pop();
            frame.Content.FlushRun();
            MarkupNode node = frame.Note is { } kind
                ? new MarkupNote(kind, frame.Caller, frame.Content.Nodes)
                : new MarkupSpan(frame.Element, frame.Attributes, frame.Content.Nodes);
            (_frames.Count > 0 ? _frames.Peek().Content : _verse!).Nodes.Add(node);
        }

        private void Characters()
        {
            var value = reader.Value;
            if (_frames.Count > 0)
            {
                _frames.Peek().Content.Run.Append(value);
                if (!_frames.Any(f => f.Note is not null))
                {
                    _verse!.Text.Append(value);
                }
            }
            else if (_verse is not null)
            {
                if (_block is null && !string.IsNullOrWhiteSpace(value))
                {
                    Finding($"text inside verse {_verse.Locator} between two blocks is not supported: '{Shorten(value)}'.");
                }

                _verse.Text.Append(value);
                _verse.Run.Append(value);
            }
            else if (!string.IsNullOrWhiteSpace(value))
            {
                Finding($"text outside a verse is not supported: '{Shorten(value)}'.");
            }
        }

        private void EndVerse()
        {
            var verse = _verse!;
            if (_block is null)
            {
                Finding($"verse {verse.Locator} ends outside a block.");
            }

            verse.FlushRun();
            var markup = verse.Nodes.Any(n => n is not MarkupText)
                ? SegmentMarkup.Create(SegmentMarkup.SpanSchemaVersion, verse.Nodes)
                : null;
            _chapter!.Value.Verses.Add(new ParsedVerse(verse.Label, verse.Locator, verse.Text.ToString(), verse.Line, markup));
            _verse = null;
        }

        private bool AttributesAre(string? allowed)
        {
            for (var i = 0; i < reader.AttributeCount; i++)
            {
                reader.MoveToAttribute(i);
                if (reader.Name != allowed)
                {
                    reader.MoveToElement();
                    return false;
                }
            }

            reader.MoveToElement();
            return true;
        }

        private string ReadPlainContent(string name)
        {
            if (reader.IsEmptyElement)
            {
                return "";
            }

            var depth = reader.Depth;
            var text = new StringBuilder();
            while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
            {
                if (reader.NodeType is XmlNodeType.Text or XmlNodeType.Whitespace or XmlNodeType.SignificantWhitespace)
                {
                    text.Append(reader.Value);
                }
                else
                {
                    Finding($"'{name}' contains an unsupported {reader.NodeType} node.");
                }
            }

            return text.ToString();
        }

        private void RequireEmpty(string name)
        {
            if (!reader.IsEmptyElement)
            {
                Finding($"milestone '{name}' has content, which is not supported.");
                SkipElement();
            }
        }

        private void SkipElement()
        {
            if (!reader.IsEmptyElement)
            {
                var depth = reader.Depth;
                while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
                {
                }
            }
        }

        private void CloseChapter()
        {
            if (_chapter is { } chapter)
            {
                if (!_chapterHasBlock)
                {
                    Finding($"chapter {chapter.Label} has no paragraph.");
                }

                if (_pendingBlocks.Count > 0)
                {
                    Finding($"chapter {chapter.Label} has {_pendingBlocks.Count} paragraph start(s) after its last verse, which are not kept.");
                    _pendingBlocks.Clear();
                }

                _chapters.Add(new ParsedChapter(chapter.Label, chapter.Verses, chapter.Line));
                _chapter = null;
            }
        }

        private string Describe()
        {
            if (!reader.HasAttributes)
            {
                return "";
            }

            var attributes = new List<string>();
            for (var i = 0; i < reader.AttributeCount; i++)
            {
                reader.MoveToAttribute(i);
                attributes.Add($"{reader.Name}=\"{reader.Value}\"");
            }

            reader.MoveToElement();
            return $" ({string.Join(' ', attributes)})";
        }

        private void Finding(string message)
        {
            if (_findings.Count < 100)
            {
                _findings.Add($"{entryName} line {_line.LineNumber}: {message}");
            }
        }

        private static string Shorten(string value) => value.Length <= 60 ? value : value[..60] + "…";

        // The nodes being built at one level, and the character data since the last structural node.
        private class Content
        {
            public List<MarkupNode> Nodes { get; } = [];

            public StringBuilder Run { get; } = new();

            public void FlushRun()
            {
                if (Run.Length > 0)
                {
                    Nodes.Add(new MarkupText(Run.ToString()));
                    Run.Clear();
                }
            }
        }

        private sealed class VerseFrame(string label, string locator, int line) : Content
        {
            public string Label { get; } = label;

            public string Locator { get; } = locator;

            public int Line { get; } = line;

            public StringBuilder Text { get; } = new();
        }

        private sealed class Frame(string element, string? note = null, string? caller = null,
            IReadOnlyList<KeyValuePair<string, string>>? attributes = null)
        {
            public string Element { get; } = element;

            public string? Note { get; } = note;

            public string? Caller { get; } = caller;

            public IReadOnlyList<KeyValuePair<string, string>> Attributes { get; } = attributes ?? [];

            public Content Content { get; } = new();
        }
    }
}
