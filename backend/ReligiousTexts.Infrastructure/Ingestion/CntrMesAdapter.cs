using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ReligiousTexts.Application.Ingestion;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads one passage of a work from a CNTR witness transcription in the Manuscript Encoding Specification (MES): one UTF-8
/// text file per witness, one line per verse, as the CNTR distributes them (repository
/// <c>Center-for-New-Testament-Restoration/transcriptions</c>, folder <c>class 1</c>). The grammar is the CNTR's own
/// <c>MES.g4</c>; the meaning of each code is the CNTR Technical Reference §1.2.1. One rule version; its rules never change.
/// </summary>
/// <remarks>
/// <para>
/// <b>Version 1</b> (M08). The whole file is read and every line is checked against the grammar:
/// <c>line: reference SPACE (text | empty) NEWLINE</c>, reference <c>BBCCCVVV</c>, references strictly rising. Lines outside the
/// imported passage are counted for the file's coverage and not imported; a line there that does not parse, or is out of
/// order, is reported with its line number, never repaired. Inside the passage every line must parse and be supported, or
/// nothing is imported.
/// </para>
/// <para>
/// <b>Markup</b> (schema 3), each code kept as written: <c>\ | /</c> page, column and line breaks with their digits (how many
/// units are skipped; <c>0</c> an unknown number), never a page or folio number; <c>&amp;</c> line remnant and <c>*</c>
/// verse remnant (gaps); a letter with <c>%</c> damaged (witness text); a letter with <c>^</c> missing and supplied from
/// context (not witness text); <c>=</c> nomen sacrum and <c>$</c> numeric abbreviation around the word; <c>⋄n</c> an
/// alternate verse division; corrections <c>x{…} {…} a{…}</c> with every reading by hand; a line <c>-</c> without words, the
/// whole verse absent. A word prefixed <c>~</c>, <c>+</c> or <c>+~</c> (supplied; supplied by vid; by transpositional vid)
/// is wholly supplied when it has no <c>^</c> letter; when it has, only its <c>^</c> letters are supplied and they carry the
/// prefix as their word attribute (§1.2.1.6: the missing characters take on the word's attributes).
/// </para>
/// <para>
/// <b>Text</b>: the first-hand reading (TEXT_STORAGE_STRATEGY §3.4): letters on the manuscript, damaged ones included, in
/// order, words separated by one space; supplied letters and words left out; a correction read as its <c>x</c> reading, or
/// its reading without a hand code when it has none. Nothing is normalized.
/// </para>
/// <para>
/// <b>Not supported inside the passage</b> (each refuses the import with its line and position): a line that does not parse;
/// editorial marks <c>[ ] _</c> (not in the grammar); a verse line <c>+</c>, <c>+~</c> or <c>-~</c>; a word prefixed
/// <c>-</c> (absent by vid); a word prefixed <c>~</c>, <c>+</c> or <c>+~</c> with damaged but no missing letters, or with no
/// letter; a line with no letter on the manuscript; a reference given twice, or after a higher verse of the same book (outside
/// the passage both are reported as the transcription's line order: a manuscript may repeat or transpose verses).
/// </para>
/// </remarks>
internal sealed class CntrMesAdapter : ITranscriptionSourceAdapter
{
    private const long MaxFileBytes = 20L * 1024 * 1024;
    private const int FindingsShown = 50;
    private const int ExamplesShown = 20;

    private static readonly string[] SupportedVersions = ["1"];

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public string AdapterId => "cntr-mes";

    public IReadOnlyList<string> Versions => SupportedVersions;

    public string ContentDigestMethod(string version) => version == "1"
        ? "rt-content-v5"
        : throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version));

    public ParsedBook ReadBook(Stream package, string bookCode, string version) =>
        throw new SourceFormatException([$"Adapter {AdapterId} reads a passage of a witness transcription; the import profile names no passage."]);

    public ParsedBook ReadPassage(Stream source, string bookCode, string version, IReadOnlyList<PassageRange> passage)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(passage);
        if (version != "1")
        {
            throw new ArgumentException($"Adapter {AdapterId} has no version '{version}'.", nameof(version));
        }

        if (bookCode is not { Length: 2 } || !bookCode.All(char.IsAsciiDigit) || passage.Count == 0)
        {
            throw new SourceFormatException([$"Adapter {AdapterId} needs a two-digit book code and a passage."]);
        }

        return new Reader(bookCode, passage, Lines(Decode(source))).Read();
    }

    private static string Decode(Stream source)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = source.Read(chunk, 0, chunk.Length)) > 0)
        {
            if (buffer.Length + read > MaxFileBytes)
            {
                throw new SourceFormatException([$"The file is larger than {MaxFileBytes} bytes."]);
            }

            buffer.Write(chunk, 0, read);
        }

        var bytes = buffer.ToArray();
        if (bytes.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xEF, 0xBB, 0xBF]))
        {
            throw new SourceFormatException(["The file starts with a UTF-8 byte order mark, which version 1 does not support."]);
        }

        try
        {
            return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException exception)
        {
            throw new SourceFormatException([$"The file is not valid UTF-8: {exception.Message}"]);
        }
    }

    // MES NEWLINE is '\r'? '\n'; every line, the last included, ends with one.
    private static List<string> Lines(string content)
    {
        var lines = new List<string>();
        var start = 0;
        while (start < content.Length)
        {
            var lf = content.IndexOf('\n', start);
            if (lf < 0)
            {
                throw new SourceFormatException([$"Line {lines.Count + 1} does not end with a line break (MES: every line ends with NEWLINE)."]);
            }

            lines.Add(content[start..(lf > start && content[lf - 1] == '\r' ? lf - 1 : lf)]);
            start = lf + 1;
        }

        return lines;
    }

    private sealed class Reader(string bookCode, IReadOnlyList<PassageRange> passage, List<string> lines)
    {
        private readonly List<string> _findings = [];

        public ParsedBook Read()
        {
            var parsed = new Dictionary<(int Chapter, int Verse), ParsedVerse>();
            var codes = new Dictionary<(int Chapter, int Verse), string>();
            // Books in the order the file has them (a manuscript's own book order, not an error).
            var books = new Dictionary<string, BookStats>(StringComparer.Ordinal);
            var bookOrder = new List<string>();
            var unparsed = new List<string>();
            var duplicates = new List<string>();
            var lowerThanPrevious = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var runs = new List<(int C1, int V1, int C2, int V2)>();
            var inPassage = 0;
            for (var i = 0; i < lines.Count; i++)
            {
                var number = i + 1;
                var line = lines[i];
                if (line.Length < 10 || line[8] != ' ' || line.AsSpan(0, 8).ContainsAnyExceptInRange('0', '9'))
                {
                    // An unreadable reference cannot be placed inside or outside the passage, so it refuses the import.
                    _findings.Add($"Line {number}: '{Show(line, 0)}' does not start with a reference BBCCCVVV, a space and content.");
                    continue;
                }

                var reference = line[..8];
                var book = reference[..2];
                var chapter = int.Parse(reference.AsSpan(2, 3), NumberStyles.None, CultureInfo.InvariantCulture);
                var verse = int.Parse(reference.AsSpan(5, 3), NumberStyles.None, CultureInfo.InvariantCulture);
                var inside = book == bookCode && passage.Any(r => r.Chapter == chapter && verse >= r.FirstVerse && verse <= r.LastVerse);
                if (!books.TryGetValue(book, out var stats))
                {
                    stats = books[book] = new BookStats(reference);
                    bookOrder.Add(book);
                }

                // A reference given twice (a manuscript that repeats a passage) and a verse after a higher-numbered one of
                // the same book (a transposition) are the transcription's own line order: reported outside the passage, never
                // repaired. Inside it version 1 refuses both, because it stores one segment per locus in the scheme's order.
                if (!seen.Add(reference))
                {
                    if (inside)
                    {
                        _findings.Add($"Line {number}: reference {reference} is given more than once; version 1 stores one segment per locus.");
                    }
                    else
                    {
                        duplicates.Add($"line {number} ({reference})");
                    }
                }
                else if (string.CompareOrdinal(reference, stats.Last) < 0 && stats.Lines > 0)
                {
                    if (inside)
                    {
                        _findings.Add($"Line {number}: reference {reference} follows {stats.Last} in the file; a passage in another verse order is not supported by version 1.");
                    }
                    else
                    {
                        lowerThanPrevious.Add($"line {number} ({reference} after {stats.Last})");
                    }
                }

                var content = line[9..];
                stats.Lines++;
                if (string.CompareOrdinal(reference, stats.Last) > 0)
                {
                    stats.Last = reference;
                }
                if (book == bookCode)
                {
                    if (runs.Count > 0 && runs[^1] is var run
                        && ((chapter == run.C2 && verse == run.V2 + 1) || (chapter == run.C2 + 1 && verse == 1)))
                    {
                        runs[^1] = run with { C2 = chapter, V2 = verse };
                    }
                    else
                    {
                        runs.Add((chapter, verse, chapter, verse));
                    }
                }

                if (content is "-" or "+" or "-~" or "+~")
                {
                    stats.Status[content] = stats.Status.GetValueOrDefault(content) + 1;
                    if (inside)
                    {
                        inPassage++;
                        if (content != "-")
                        {
                            _findings.Add($"Line {number} ({reference}): the verse line '{content}' (whole verse {(content[0] == '+' ? "present" : "absent")}" +
                                $"{(content.EndsWith('~') ? " by vid" : "")}) is not supported by version 1 inside the passage.");
                            continue;
                        }

                        parsed[(chapter, verse)] = new ParsedVerse(
                            verse.ToString(CultureInfo.InvariantCulture), reference, "", number,
                            SegmentMarkup.Create(SegmentMarkup.TranscriptionSchemaVersion, [new MarkupVerseStatus(content)]));
                        codes[(chapter, verse)] = content;
                    }

                    continue;
                }

                stats.TextLines++;
                var parser = new LineParser(content);
                var nodes = parser.ParseLine();
                if (nodes is null)
                {
                    var problem = $"line {number} ({reference}): {parser.Error}";
                    if (inside)
                    {
                        _findings.Add($"Line {number} ({reference}): {parser.Error}");
                    }
                    else
                    {
                        unparsed.Add(problem);
                    }

                    continue;
                }

                if (!inside)
                {
                    continue;
                }

                inPassage++;
                foreach (var unsupported in parser.Unsupported)
                {
                    _findings.Add($"Line {number} ({reference}): {unsupported}, which version 1 does not support inside the passage.");
                }

                if (parser.WitnessLetters == 0)
                {
                    _findings.Add($"Line {number} ({reference}): the line has no letter on the manuscript (only supplied text or layout).");
                }

                if (parser.Unsupported.Count > 0 || parser.WitnessLetters == 0)
                {
                    continue;
                }

                SegmentMarkup? markup = null;
                string text;
                if (nodes.All(n => n is MarkupText))
                {
                    text = string.Concat(nodes.Cast<MarkupText>().Select(t => t.Value));
                }
                else
                {
                    try
                    {
                        markup = SegmentMarkup.Create(SegmentMarkup.TranscriptionSchemaVersion, nodes);
                    }
                    catch (DomainInvariantException exception)
                    {
                        _findings.Add($"Line {number} ({reference}): {exception.Message}");
                        continue;
                    }

                    text = markup.PlainText;
                }

                parsed[(chapter, verse)] = new ParsedVerse(verse.ToString(CultureInfo.InvariantCulture), reference, text, number, markup);
                codes[(chapter, verse)] = ParsedLocus.TextCode;
            }

            if (_findings.Count > 0)
            {
                throw new SourceFormatException(
                    [.. _findings.Take(FindingsShown), .. _findings.Count > FindingsShown ? [$"… and {_findings.Count - FindingsShown} more."] : Array.Empty<string>()]);
            }

            var chapters = new List<ParsedChapter>();
            var loci = new List<ParsedLocus>();
            foreach (var range in passage)
            {
                for (var verse = range.FirstVerse; verse <= range.LastVerse; verse++)
                {
                    if (parsed.TryGetValue((range.Chapter, verse), out var parsedVerse))
                    {
                        loci.Add(new ParsedLocus(range.Chapter, verse, codes[(range.Chapter, verse)], parsedVerse.SourceLocator, parsedVerse.Line));
                    }
                    else
                    {
                        loci.Add(new ParsedLocus(range.Chapter, verse, ParsedLocus.NoLineCode, null, null));
                    }
                }
            }

            foreach (var group in parsed.OrderBy(p => p.Key).GroupBy(p => p.Key.Chapter))
            {
                var verses = group.Select(p => p.Value).ToList();
                chapters.Add(new ParsedChapter(group.Key.ToString(CultureInfo.InvariantCulture), verses, verses[0].Line));
            }

            var work = books.GetValueOrDefault(bookCode);
            var summary = $"The file has {lines.Count} verse lines in {books.Count} book(s), in file order {string.Join(" ", bookOrder)} ({string.Join(", ", bookOrder.Select(b => $"{b}: {books[b].Lines}"))}); " +
                (work is null
                    ? $"none in book {bookCode}. "
                    : $"book {bookCode}: {work.Lines} lines ({work.TextLines} with text, {work.Lines - work.TextLines} without words) in {runs.Count} run(s) of consecutive verses. ") +
                $"Outside the passage: {unparsed.Count} line(s) do not parse, {duplicates.Count} repeat a reference, {lowerThanPrevious.Count} follow a higher verse of the same book (the transcription's line order). Lines in the file, not the manuscript's extant coverage.";
            var details = JsonSerializer.Serialize(new
            {
                rule = "cntr-mes 1",
                lines = lines.Count,
                books = bookOrder.Select(b => new
                {
                    book = b,
                    lines = books[b].Lines,
                    textLines = books[b].TextLines,
                    verseStatusLines = books[b].Status.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value),
                    first = books[b].First,
                    highest = books[b].Last,
                }).ToList(),
                work = new
                {
                    book = bookCode,
                    runs = runs.Select(r => r.C1 == r.C2 && r.V1 == r.V2 ? $"{r.C1}.{r.V1}" : $"{r.C1}.{r.V1}-{r.C2}.{r.V2}").ToList(),
                },
                unparsedOutsidePassage = new { count = unparsed.Count, examples = unparsed.Take(ExamplesShown).ToList() },
                duplicatesOutsidePassage = new { count = duplicates.Count, examples = duplicates.Take(ExamplesShown).ToList() },
                lineOrderOutsidePassage = new { count = lowerThanPrevious.Count, examples = lowerThanPrevious.Take(ExamplesShown).ToList() },
                note = "The lines the source file has. Not the witness's extant coverage, which is a separate sourced record.",
            }, Json);

            List<string> notImported = [$"{lines.Count - inPassage} of the file's {lines.Count} verse lines, outside the passage"];
            if (unparsed.Count > 0)
            {
                notImported.Add($"{unparsed.Count} of them do not parse as MES (first: {unparsed[0]})");
            }

            if (duplicates.Count > 0)
            {
                notImported.Add($"{duplicates.Count} of them repeat a reference (first: {duplicates[0]})");
            }

            return new ParsedBook(bookCode, null, chapters, $"book {bookCode}", notImported,
                new ParsedTranscription(summary, details, loci));
        }
    }

    private sealed class BookStats(string first)
    {
        public string First { get; } = first;

        /// <summary>The highest reference of the book so far (lines may follow the manuscript's own order).</summary>
        public string Last { get; set; } = first;

        public int Lines { get; set; }

        public int TextLines { get; set; }

        public SortedDictionary<string, int> Status { get; } = new(StringComparer.Ordinal);
    }

    private static string Show(string text, int position)
    {
        var shown = text.Length - position > 40 ? text.Substring(position, 40) + "…" : text[position..];
        return shown.Replace("\r", "\\r", StringComparison.Ordinal);
    }

    /// <summary>
    /// A recursive-descent parser of one line's text by <c>MES.g4</c>: <c>text: segment (SPACE segment)*</c>,
    /// <c>segment: words | correction</c>, <c>word: prefix wordAttribute glyph+ suffix</c>. It builds schema 3 nodes, counts
    /// the letters on the manuscript and collects the constructs version 1 does not support. The first grammar error stops it.
    /// </summary>
    private sealed class LineParser(string text)
    {
        private int _pos;

        public string? Error { get; private set; }

        public List<string> Unsupported { get; } = [];

        /// <summary>Letters on the manuscript (plain or damaged), in any reading; supplied letters are not counted.</summary>
        public int WitnessLetters { get; private set; }

        private char Peek => _pos < text.Length ? text[_pos] : '\0';

        public List<MarkupNode>? ParseLine()
        {
            var nodes = new List<MarkupNode>();
            while (true)
            {
                if (!ParseSegment(nodes))
                {
                    return null;
                }

                if (_pos == text.Length)
                {
                    return nodes;
                }

                if (Peek != ' ')
                {
                    return Fail<List<MarkupNode>>("a space or the end of the line");
                }

                _pos++;
                Append(nodes, new MarkupText(" "));
            }
        }

        private bool ParseSegment(List<MarkupNode> nodes) =>
            Peek == '{' || (Peek == 'x' && _pos + 1 < text.Length && text[_pos + 1] == '{')
                ? ParseCorrection(nodes)
                : ParseWord(nodes);

        // correction: (ORIGINAL edit SPACE)? edit (SPACE CORRECTOR edit)*
        private bool ParseCorrection(List<MarkupNode> nodes)
        {
            var readings = new List<MarkupReading>();
            if (Peek == 'x')
            {
                _pos++;
                if (ParseEdit() is not { } original)
                {
                    return false;
                }

                readings.Add(new MarkupReading(SegmentMarkup.OriginalUncorrectedHand, original));
                if (Peek != ' ' || _pos + 1 >= text.Length || text[_pos + 1] != '{')
                {
                    return Fail<bool>("a space and the corrected reading {…} after x{…}");
                }

                _pos++;
            }

            if (ParseEdit() is not { } corrected)
            {
                return false;
            }

            readings.Add(new MarkupReading(SegmentMarkup.OriginalScribeHand, corrected));
            while (_pos + 2 < text.Length && text[_pos] == ' ' && text[_pos + 1] is 'a' or 'b' or 'c' && text[_pos + 2] == '{')
            {
                var hand = text[_pos + 1].ToString();
                _pos += 2;
                if (ParseEdit() is not { } later)
                {
                    return false;
                }

                readings.Add(new MarkupReading(hand, later));
            }

            nodes.Add(new MarkupCorrection(readings));
            return true;
        }

        // edit: OPEN words? CLOSED
        private List<MarkupNode>? ParseEdit()
        {
            if (Peek != '{')
            {
                return Fail<List<MarkupNode>>("'{'");
            }

            _pos++;
            var nodes = new List<MarkupNode>();
            if (Peek == '}')
            {
                _pos++;
                return nodes;
            }

            while (true)
            {
                if (!ParseWord(nodes))
                {
                    return null;
                }

                if (Peek == '}')
                {
                    _pos++;
                    return nodes;
                }

                if (Peek != ' ')
                {
                    return Fail<List<MarkupNode>>("a space or '}'");
                }

                _pos++;
                Append(nodes, new MarkupText(" "));
            }
        }

        // word: prefix wordAttribute glyph+ suffix
        // prefix: altReference? break* REMNANT_LINE? REMNANT_VERSE?; suffix: REMNANT_VERSE? REMNANT_LINE? break*
        // A glyph is a letter or a break, so a word may consist of breaks only (x{/}: a reading that is a line break).
        // The prefix takes leading breaks first; when no glyph follows them, the word is read again with those breaks as
        // its glyphs (prefixBreaks: false), which is the grammar's other parse. Both readings give the same nodes.
        private bool ParseWord(List<MarkupNode> nodes, bool prefixBreaks = true)
        {
            var start = _pos;
            var mark = nodes.Count;
            if (Peek == '⋄')
            {
                _pos++;
                var digits = Digits();
                if (digits.Length == 0)
                {
                    return Fail<bool>("the verse number after ⋄");
                }

                nodes.Add(new MarkupAltVerse(digits));
            }

            var leadingBreaks = 0;
            while (prefixBreaks && IsBreak(Peek))
            {
                nodes.Add(Break());
                leadingBreaks++;
            }

            if (Peek == '&')
            {
                _pos++;
                nodes.Add(new MarkupGap("line-remnant"));
            }

            if (Peek == '*')
            {
                _pos++;
                nodes.Add(new MarkupGap("verse-remnant"));
            }

            var vid = Peek is '+' or '-' ? text[_pos++].ToString() : "";
            var supplied = Peek == '~' ? text[_pos++].ToString() : "";
            var abbreviation = Peek is '=' or '$' ? text[_pos++].ToString() : "";

            // glyph: (LETTER condition?) | break, grouped into runs of letters with the same condition.
            var content = new List<MarkupNode>();
            var run = new StringBuilder();
            var runCondition = '\0';
            int letters = 0, missing = 0, damaged = 0;
            var attribute = vid + supplied;
            var partial = false; // decided below; runs of missing letters take the attribute only in a partial word
            var glyphStart = _pos;
            while (_pos < text.Length)
            {
                var c = text[_pos];
                if (IsLetter(c))
                {
                    _pos++;
                    var condition = Peek is '%' or '^' ? text[_pos++] : '\0';
                    if (run.Length > 0 && condition != runCondition)
                    {
                        FlushRun(content, run, runCondition, null);
                    }

                    runCondition = condition;
                    run.Append(c);
                    letters++;
                    missing += condition == '^' ? 1 : 0;
                    damaged += condition == '%' ? 1 : 0;
                }
                else if (IsBreak(c))
                {
                    FlushRun(content, run, runCondition, null);
                    content.Add(Break());
                }
                else
                {
                    break;
                }
            }

            FlushRun(content, run, runCondition, null);
            if (_pos == glyphStart)
            {
                if (leadingBreaks > 0)
                {
                    nodes.RemoveRange(mark, nodes.Count - mark);
                    _pos = start;
                    return ParseWord(nodes, prefixBreaks: false);
                }

                return Fail<bool>("a letter of the word");
            }

            var suffix = new List<MarkupNode>();
            if (Peek == '*')
            {
                _pos++;
                suffix.Add(new MarkupGap("verse-remnant"));
            }

            if (Peek == '&')
            {
                _pos++;
                suffix.Add(new MarkupGap("line-remnant"));
            }

            while (IsBreak(Peek))
            {
                suffix.Add(Break());
            }

            if (_pos < text.Length && Peek is not (' ' or '}'))
            {
                return Fail<bool>("the end of the word");
            }

            // The word attribute (CNTR Technical Reference §1.2.1.6).
            var word = text[start.._pos];
            var wholeWordSupplied = false;
            if (vid == "-")
            {
                Unsupported.Add($"the word '{word}' is marked absent by vid ('-')");
            }
            else if (attribute.Length > 0)
            {
                if (letters == 0)
                {
                    Unsupported.Add($"the word '{word}' is marked '{attribute}' but has no letter");
                }
                else if (missing > 0)
                {
                    partial = true;
                }
                else if (damaged > 0)
                {
                    Unsupported.Add($"the word '{word}' is marked '{attribute}' and has damaged letters (%) but no missing letters (^)");
                }
                else
                {
                    wholeWordSupplied = true;
                }
            }

            if (partial)
            {
                content = content.Select(n => n is MarkupSupplied { Code: "^" } s ? s with { WordAttribute = attribute } : n).ToList();
            }

            if (!wholeWordSupplied)
            {
                WitnessLetters += letters - missing;
            }

            List<MarkupNode> wrapped = abbreviation.Length > 0 ? [new MarkupAbbreviation(abbreviation, content)] : content;
            if (wholeWordSupplied)
            {
                wrapped = [new MarkupSupplied(attribute, wrapped)];
            }

            foreach (var node in wrapped.Concat(suffix))
            {
                Append(nodes, node);
            }

            return true;
        }

        private static void FlushRun(List<MarkupNode> content, StringBuilder run, char condition, string? attribute)
        {
            if (run.Length == 0)
            {
                return;
            }

            var letters = new MarkupText(run.ToString());
            content.Add(condition switch
            {
                '%' => new MarkupUnclear([letters]),
                '^' => new MarkupSupplied("^", [letters], attribute),
                _ => letters,
            });
            run.Clear();
        }

        private MarkupBreak Break()
        {
            var kind = text[_pos++] switch
            {
                '\\' => "page",
                '|' => "column",
                _ => "line",
            };
            var digits = Digits();
            return new MarkupBreak(kind, digits.Length > 0 ? digits : null);
        }

        private string Digits()
        {
            var start = _pos;
            while (char.IsAsciiDigit(Peek))
            {
                _pos++;
            }

            return text[start.._pos];
        }

        private T? Fail<T>(string expected)
        {
            var found = _pos < text.Length ? $"'{text[_pos]}' (U+{(int)text[_pos]:X4})" : "the end of the line";
            Error ??= $"at character {_pos + 1} of the content, {expected} was expected, not {found} (MES.g4)";
            return default;
        }

        private static bool IsBreak(char c) => c is '\\' or '|' or '/';

        // MES.g4 LETTER: Greek small letters U+03B1–U+03C9 and eight listed characters.
        private static bool IsLetter(char c) =>
            c is >= 'α' and <= 'ω' or '¯' or 'ϛ' or 'ϟ' or '⳨' or 'ϗ' or '' or '͵' or '�';

        // Canonical form: adjacent text nodes are one.
        private static void Append(List<MarkupNode> nodes, MarkupNode node)
        {
            if (node is MarkupText text && nodes.Count > 0 && nodes[^1] is MarkupText previous)
            {
                nodes[^1] = new MarkupText(previous.Value + text.Value);
            }
            else
            {
                nodes.Add(node);
            }
        }
    }
}
