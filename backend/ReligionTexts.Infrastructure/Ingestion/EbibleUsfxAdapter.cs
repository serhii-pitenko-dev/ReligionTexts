using System.IO.Compression;
using System.Text;
using System.Xml;
using ReligionTexts.Application.Ingestion;

namespace ReligionTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads one book of an eBible.org USFX package (<c>*_usfx.zip</c>, SOURCE_FORMAT_ANALYSIS §1).
/// </summary>
/// <remarks>
/// <para><b>Safe XML:</b> no DTD, no external resources, character checking on.</para>
/// <para>
/// <b>Supported structure</b> (everything else inside the book is a finding, never silently dropped):
/// before the first chapter, the book identification <c>id</c>, the running header <c>h</c>, <c>toc</c> entries and
/// the main title <c>p style="mt1"</c>, which are book metadata, not verse text; chapter milestones <c>c id</c>;
/// exactly one <c>p style="p"</c> per chapter that directly follows the chapter milestone and encloses all of its
/// verses, so no paragraph break inside a chapter is lost; verse milestones <c>v id bcv</c> … <c>ve</c> that contain
/// only character data.
/// </para>
/// <para>
/// <b>Verse text</b> is every character between <c>v</c> and <c>ve</c> exactly as the XML parser reports it: leading
/// spaces and the line break before <c>ve</c> are kept, nothing is trimmed or normalized. Between verses only
/// whitespace is allowed.
/// </para>
/// </remarks>
internal sealed class EbibleUsfxAdapter : IUsfxSourceAdapter
{
    private const long MaxEntryBytes = 100L * 1024 * 1024;

    public string AdapterId => "ebible-usfx";

    public string AdapterVersion => "1";

    public ParsedBook ReadBook(Stream package, string bookCode)
    {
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

                book = new BookReader(reader, bookCode, entry.FullName).Read();
            }
        }

        return book ?? throw new SourceFormatException([$"Book {bookCode} does not occur in {entry.FullName}."]);
    }

    private sealed class BookReader(XmlReader reader, string bookCode, string entryName)
    {
        private readonly IXmlLineInfo _line = (IXmlLineInfo)reader;
        private readonly List<string> _findings = [];
        private readonly List<ParsedChapter> _chapters = [];
        private string? _title;

        private (string Label, int Line, List<ParsedVerse> Verses)? _chapter;
        private bool _chapterHasParagraph;
        private bool _inParagraph;
        private (string Label, string Locator, int Line, StringBuilder Text)? _verse;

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
                Finding($"verse {_verse.Value.Locator} has no end milestone.");
            }

            CloseChapter();
            return _findings.Count == 0
                ? new ParsedBook(bookCode, _title, _chapters, entryName)
                : throw new SourceFormatException(_findings);
        }

        private void Element()
        {
            var name = reader.LocalName;
            if (_verse is not null && name != "ve")
            {
                Finding($"element '{name}' inside verse {_verse.Value.Locator} is not supported.");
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
                case "p" when _chapter is not null && reader.GetAttribute("style") == "p" && !_inParagraph:
                    if (_chapterHasParagraph || _chapter.Value.Verses.Count > 0)
                    {
                        Finding($"chapter {_chapter.Value.Label} has a paragraph break inside it, which this adapter version does not keep.");
                    }

                    _chapterHasParagraph = true;
                    _inParagraph = !reader.IsEmptyElement;
                    break;
                case "v" when _chapter is not null && _inParagraph:
                    RequireEmpty(name);
                    _verse = (reader.GetAttribute("id") ?? "", reader.GetAttribute("bcv") ?? "", _line.LineNumber, new StringBuilder());
                    if (_verse.Value.Label.Length == 0 || _verse.Value.Locator.Length == 0)
                    {
                        Finding("a verse milestone has no id or bcv.");
                    }

                    break;
                case "ve" when _verse is not null:
                    RequireEmpty(name);
                    var verse = _verse.Value;
                    _chapter!.Value.Verses.Add(new ParsedVerse(verse.Label, verse.Locator, verse.Text.ToString(), verse.Line));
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
                _verse.Value.Text.Append(reader.Value);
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
