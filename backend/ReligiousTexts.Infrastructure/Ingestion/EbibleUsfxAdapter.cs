using System.IO.Compression;
using System.Text;
using System.Xml;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads one book of an eBible.org USFX package (<c>*_usfx.zip</c>, SOURCE_FORMAT_ANALYSIS §1). Three rule versions; each
/// curated import profile pins one, and a version's rules never change (version 3 is in
/// <c>EbibleUsfxAdapter.Version3.cs</c>).
/// </summary>
/// <remarks>
/// <para><b>Safe XML:</b> no DTD, no external resources, character checking on.</para>
/// <para>
/// <b>Version 1</b> (M04). Supported structure (everything else inside the book is a finding, never silently dropped):
/// before the first chapter, the book identification <c>id</c>, the running header <c>h</c>, <c>toc</c> entries and
/// the main title <c>p style="mt1"</c>, which are book metadata, not verse text; chapter milestones <c>c id</c>;
/// exactly one <c>p style="p"</c> per chapter that directly follows the chapter milestone and encloses all of its
/// verses, so no paragraph break inside a chapter is lost; verse milestones <c>v id bcv</c> … <c>ve</c> that contain
/// only character data. Every verse is plain.
/// </para>
/// <para>
/// <b>Version 2</b> (M08) keeps paragraph structure inside chapters. The book metadata, chapter and verse milestones are
/// as in version 1. Paragraphs <c>p style="p"</c> and <c>p style="m"</c> may start anywhere after a chapter milestone
/// once the previous paragraph has ended, also between the start and end milestones of a verse (the source's paragraphs
/// do not follow verse boundaries). A verse starts and ends inside a paragraph; inside a verse, between a paragraph's end
/// and the next paragraph's start, only whitespace is allowed. Every paragraph start becomes a
/// <c>paragraph</c> milestone with the source's style in the markup of the verse it falls in, or, when it falls between
/// two verses (as the paragraph that opens a chapter), at the start of the next verse. A paragraph start after a
/// chapter's last verse, other paragraph styles, nested paragraphs and paragraphs spanning chapters are findings.
/// </para>
/// <para>
/// <b>Verse text</b> (both versions) is every character between <c>v</c> and <c>ve</c> exactly as the XML parser reports
/// it: leading spaces, the line break before <c>ve</c> and, in version 2, the whitespace between two paragraphs inside the
/// verse are kept; nothing is trimmed or normalized. Between verses only whitespace is allowed. In version 2 the verse's
/// markup is its character data split at its paragraph milestones, so the text is exactly the markup's text nodes.
/// </para>
/// </remarks>
internal sealed partial class EbibleUsfxAdapter : IUsfxSourceAdapter
{
    private const long MaxEntryBytes = 100L * 1024 * 1024;

    private static readonly string[] SupportedVersions = ["1", "2", "3"];

    public string AdapterId => "ebible-usfx";

    public IReadOnlyList<string> Versions => SupportedVersions;

    // The method names of ContentDigest (Application): version 1 has plain verses only, version 2 adds paragraph markup
    // (schema 1), version 3 adds spans and notes (schema 2).
    public string ContentDigestMethod(string version) => version switch
    {
        "1" => "rt-content-v1",
        "2" => "rt-content-v2",
        "3" => "rt-content-v3",
        _ => throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version)),
    };

    public ParsedBook ReadBook(Stream package, string bookCode, string version)
    {
        if (!SupportedVersions.Contains(version, StringComparer.Ordinal))
        {
            throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version));
        }

        using var archive = new ZipArchive(package, ZipArchiveMode.Read, leaveOpen: true);
        var entries = archive.Entries.Where(e => e.FullName.EndsWith("_usfx.xml", StringComparison.Ordinal)).ToList();
        if (entries.Count != 1)
        {
            throw new SourceFormatException([$"The package has {entries.Count} '*_usfx.xml' entries; exactly one is supported."]);
        }

        var entry = entries[0];
        if (entry.Length > MaxEntryBytes)
        {
            throw new SourceFormatException([$"{entry.FullName} is {entry.Length} bytes; at most {MaxEntryBytes} are supported."]);
        }

        using var stream = entry.Open();
        using var reader = XmlReader.Create(stream, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            CheckCharacters = true,
            IgnoreWhitespace = false,
            IgnoreComments = false,
            IgnoreProcessingInstructions = false,
            CloseInput = false,
        });

        ParsedBook? book = null;
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "book" && reader.GetAttribute("id") == bookCode)
            {
                if (book is not null)
                {
                    throw new SourceFormatException([$"Book {bookCode} occurs more than once in {entry.FullName}."]);
                }

                book = version == "3"
                    ? new BookReaderVersion3(reader, bookCode, entry.FullName).Read()
                    : new BookReader(reader, bookCode, entry.FullName, keepParagraphs: version == "2").Read();
            }
        }

        return book ?? throw new SourceFormatException([$"Book {bookCode} does not occur in {entry.FullName}."]);
    }

    private sealed class VerseState(string label, string locator, int line)
    {
        public string Label { get; } = label;

        public string Locator { get; } = locator;

        public int Line { get; } = line;

        public StringBuilder Text { get; } = new();

        // Version 2: the markup so far, and the character data since the last milestone.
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

    private sealed class BookReader(XmlReader reader, string bookCode, string entryName, bool keepParagraphs)
    {
        private readonly IXmlLineInfo _line = (IXmlLineInfo)reader;
        private readonly List<string> _findings = [];
        private readonly List<ParsedChapter> _chapters = [];
        private string? _title;

        private (string Label, int Line, List<ParsedVerse> Verses)? _chapter;
        private bool _chapterHasParagraph;
        private bool _inParagraph;
        private VerseState? _verse;

        // Version 2: paragraph starts seen after the last verse ended; they go to the start of the next verse.
        private readonly List<string> _pendingParagraphs = [];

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
                    case XmlNodeType.EndElement when reader.LocalName == "p" && _inParagraph:
                        _inParagraph = false;
                        break;
                    case XmlNodeType.EndElement:
                        Finding($"unexpected end of element '{reader.LocalName}'.");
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
            if (_verse is not null && name != "ve" && !(keepParagraphs && name == "p"))
            {
                Finding($"element '{name}' inside verse {_verse.Locator} is not supported.");
                SkipElement();
                return;
            }

            switch (name)
            {
                case "id" or "h" or "toc" when _chapter is null && _chapters.Count == 0:
                    var content = ReadPlainContent(name);
                    if (name == "h")
                    {
                        _title = _title is null ? content.EndsWith('\n') ? content[..^1] : content
                            : throw new SourceFormatException([$"Line {_line.LineNumber}: book {bookCode} has more than one 'h'."]);
                    }

                    break;
                case "p" when _chapter is null && _chapters.Count == 0 && reader.GetAttribute("style") == "mt1":
                    ReadPlainContent(name);
                    break;
                case "c":
                    RequireEmpty(name);
                    if (_inParagraph)
                    {
                        Finding("a chapter starts inside a paragraph; paragraphs spanning chapters are not supported.");
                    }

                    CloseChapter();
                    _chapter = (reader.GetAttribute("id") ?? "", _line.LineNumber, []);
                    _chapterHasParagraph = false;
                    if (_chapter.Value.Label.Length == 0)
                    {
                        Finding("a chapter milestone has no id.");
                    }

                    break;
                case "p" when !keepParagraphs && _chapter is not null && reader.GetAttribute("style") == "p" && !_inParagraph:
                    if (_chapterHasParagraph || _chapter.Value.Verses.Count > 0)
                    {
                        Finding($"chapter {_chapter.Value.Label} has a paragraph break inside it, which this adapter version does not keep.");
                    }

                    _chapterHasParagraph = true;
                    _inParagraph = !reader.IsEmptyElement;
                    break;
                case "p" when keepParagraphs && _chapter is not null && !_inParagraph && reader.GetAttribute("style") is "p" or "m":
                    var style = reader.GetAttribute("style")!;
                    if (_verse is not null)
                    {
                        _verse.FlushRun();
                        _verse.Nodes.Add(new MarkupMilestone(SegmentMarkup.ParagraphKind, style));
                    }
                    else
                    {
                        _pendingParagraphs.Add(style);
                    }

                    _chapterHasParagraph = true;
                    _inParagraph = !reader.IsEmptyElement;
                    break;
                case "v" when _chapter is not null && _inParagraph:
                    RequireEmpty(name);
                    _verse = new VerseState(reader.GetAttribute("id") ?? "", reader.GetAttribute("bcv") ?? "", _line.LineNumber);
                    if (_verse.Label.Length == 0 || _verse.Locator.Length == 0)
                    {
                        Finding("a verse milestone has no id or bcv.");
                    }

                    if (keepParagraphs)
                    {
                        _verse.Nodes.AddRange(_pendingParagraphs.Select(s => new MarkupMilestone(SegmentMarkup.ParagraphKind, s)));
                        _pendingParagraphs.Clear();
                    }

                    break;
                case "ve" when _verse is not null:
                    RequireEmpty(name);
                    var verse = _verse;
                    if (keepParagraphs && !_inParagraph)
                    {
                        Finding($"verse {verse.Locator} ends outside a paragraph.");
                    }

                    SegmentMarkup? markup = null;
                    if (keepParagraphs)
                    {
                        verse.FlushRun();
                        markup = verse.Nodes.Any(n => n is MarkupMilestone)
                            ? SegmentMarkup.Create(SegmentMarkup.CurrentSchemaVersion, verse.Nodes)
                            : null;
                    }

                    _chapter!.Value.Verses.Add(new ParsedVerse(verse.Label, verse.Locator, verse.Text.ToString(), verse.Line, markup));
                    _verse = null;
                    break;
                default:
                    Finding($"element '{name}'{Describe()} is not supported here.");
                    SkipElement();
                    break;
            }
        }

        private void Characters()
        {
            if (_verse is not null)
            {
                if (keepParagraphs && !_inParagraph && !string.IsNullOrWhiteSpace(reader.Value))
                {
                    Finding($"text inside verse {_verse.Locator} between two paragraphs is not supported: '{Shorten(reader.Value)}'.");
                }

                _verse.Text.Append(reader.Value);
                _verse.Run.Append(reader.Value);
            }
            else if (!string.IsNullOrWhiteSpace(reader.Value))
            {
                Finding($"text outside a verse is not supported: '{Shorten(reader.Value)}'.");
            }
        }

        // Book metadata elements: character data only.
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
                if (!_chapterHasParagraph)
                {
                    Finding($"chapter {chapter.Label} has no paragraph.");
                }

                if (_pendingParagraphs.Count > 0)
                {
                    Finding($"chapter {chapter.Label} has {_pendingParagraphs.Count} paragraph start(s) after its last verse, which are not kept.");
                    _pendingParagraphs.Clear();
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
    }
}
