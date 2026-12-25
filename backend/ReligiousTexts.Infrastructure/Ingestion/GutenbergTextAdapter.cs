using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ReligiousTexts.Application.Ingestion;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads a Project Gutenberg plain-text eBook (UTF-8, the <c>pg{number}.txt</c> format with the Project Gutenberg header
/// and licence) whose text is a verse collection in numbered chapters with numbered verse paragraphs, as eBook #2017, F.
/// Max Müller's Dhammapada. The package is the text file itself; the book code is the eBook number. One rule version;
/// its rules never change.
/// </summary>
/// <remarks>
/// <para>
/// <b>Version 1</b> (M08). Supported structure; everything else is a finding, never dropped or guessed:
/// <list type="bullet">
/// <item>Valid UTF-8 without a byte order mark. Every line from the START marker to the END marker ends with CR LF.</item>
/// <item>The Project Gutenberg header: the lines before the START marker, with exactly one line
/// <c>Release date: … [eBook #{book code}]</c>. It is service metadata, recorded as not imported.</item>
/// <item>One line <c>*** START OF THE PROJECT GUTENBERG EBOOK {name} ***</c> and, after it, one line
/// <c>*** END OF THE PROJECT GUTENBERG EBOOK {name} ***</c> with the same name. Everything after the END marker (the
/// Project Gutenberg Licence) is the service licence, recorded as not imported.</item>
/// <item>The front matter: the body lines before the first chapter heading. Its first non-blank line is the book title.
/// It is the publisher's front matter (title block, source note, contents), recorded as not imported, with its
/// <c>[Note: …]</c> lines verbatim. Its contents lines <c>Chapter {n}: {title}</c> must number the chapters 1, 2, 3, …
/// as many as there are; where a contents title differs from the chapter heading, or a contents line lacks the colon
/// after its number (eBook #2017 has «Chapter 26 The Brahmana (Arhat)»), the difference is recorded, not repaired. The
/// contents are not imported; they only cross-check the headings. A line that starts like a verse is a finding there.</item>
/// <item>A chapter heading is a line <c>Chapter {roman}. {title}</c>; the roman number must be in canonical form. The
/// label is its arabic value (a documented conversion: «IV» gives <c>4</c>); the title is the rest of the line,
/// verbatim.</item>
/// <item>After a heading, paragraphs separated by blank lines. A paragraph's first line starts with the verse number
/// <c>{n}. </c> or, for a passage the source numbers with several verses, <c>{n}, {m}. </c> (consecutive numbers). The
/// label is <c>n</c>, or <c>{first}-{last}</c>; the source locator is <c>{roman}:{numbers as written}</c>, for example
/// <c>IV:58, 59</c>. Any other paragraph is a finding.</item>
/// </list>
/// </para>
/// <para>
/// <b>Verse text</b>: the paragraph from just after the number and its one following space to the end of its last line,
/// with the line breaks inside it kept as they are in the file (CR LF); nothing is trimmed, joined or normalized. Plain
/// segments; no markup.
/// </para>
/// </remarks>
internal sealed partial class GutenbergTextAdapter : IUsfxSourceAdapter
{
    private const long MaxFileBytes = 20L * 1024 * 1024;
    private const int FindingsShown = 50;

    private static readonly string[] SupportedVersions = ["1"];

    public string AdapterId => "gutenberg-text";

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
        var chunk = new byte[81920];
        int read;
        while ((read = package.Read(chunk, 0, chunk.Length)) > 0)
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

        string content;
        try
        {
            content = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException exception)
        {
            throw new SourceFormatException([$"The file is not valid UTF-8: {exception.Message}"]);
        }

        return new Reader(bookCode, Lines(content)).Read();
    }

    // The lines with their terminators, so that the text between them is kept exactly.
    private static List<(string Text, string End)> Lines(string content)
    {
        var lines = new List<(string, string)>();
        var start = 0;
        while (start < content.Length)
        {
            var lf = content.IndexOf('\n', start);
            if (lf < 0)
            {
                lines.Add((content[start..], ""));
                break;
            }

            var cr = lf > start && content[lf - 1] == '\r';
            lines.Add((content[start..(cr ? lf - 1 : lf)], cr ? "\r\n" : "\n"));
            start = lf + 1;
        }

        return lines;
    }

    [GeneratedRegex(@"^\*\*\* START OF THE PROJECT GUTENBERG EBOOK (.+) \*\*\*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StartPattern();

    [GeneratedRegex(@"^\*\*\* END OF THE PROJECT GUTENBERG EBOOK (.+) \*\*\*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex EndPattern();

    [GeneratedRegex(@"^Release date: .*\[eBook #([0-9]+)\]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ReleasePattern();

    [GeneratedRegex(@"^Chapter ([IVXLCDM]+)\. (.+)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HeadingPattern();

    [GeneratedRegex(@"^([1-9][0-9]*(?:, [1-9][0-9]*)*)\. (.*)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VersePattern();

    [GeneratedRegex(@"^ +Chapter ([1-9][0-9]*)(:?) (.+)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ContentsPattern();

    private sealed class Reader(string bookCode, List<(string Text, string End)> lines)
    {
        private readonly List<string> _findings = [];
        private readonly List<string> _notImported = [];

        public ParsedBook Read()
        {
            var starts = Indexes(StartPattern());
            var ends = Indexes(EndPattern());
            if (starts.Count != 1 || ends.Count != 1 || ends[0] < starts[0])
            {
                throw Fail($"the file needs exactly one START marker and one END marker after it (found {starts.Count} and {ends.Count}).");
            }

            int start = starts[0], end = ends[0];
            var name = StartPattern().Match(lines[start].Text).Groups[1].Value;
            if (EndPattern().Match(lines[end].Text).Groups[1].Value != name)
            {
                Finding(end, "the END marker names another eBook than the START marker.");
            }

            var releases = lines.Take(start).Select(l => ReleasePattern().Match(l.Text)).Where(m => m.Success).ToList();
            if (releases.Count != 1 || releases[0].Groups[1].Value != bookCode)
            {
                Finding(0, $"the header must have exactly one 'Release date: … [eBook #{bookCode}]' line (found {releases.Count}" +
                    $"{(releases.Count == 1 ? $", eBook #{releases[0].Groups[1].Value}" : "")}).");
            }

            for (var i = start; i <= end; i++)
            {
                if (lines[i].End != "\r\n")
                {
                    Finding(i, "the line does not end with CR LF.");
                }
            }

            _notImported.Add($"the Project Gutenberg header (lines 1–{start}, {Characters(0, start)} characters)");
            var first = Enumerable.Range(start + 1, end - start - 1).FirstOrDefault(i => HeadingPattern().IsMatch(lines[i].Text), -1);
            if (first < 0)
            {
                throw Fail("the text has no chapter heading 'Chapter {roman}. {title}'.");
            }

            var title = Enumerable.Range(start + 1, first - start - 1).Select(i => lines[i].Text).FirstOrDefault(t => t.Trim().Length > 0);
            var contents = new List<(int Line, string Number, bool Colon, string Title)>();
            for (var i = start + 1; i < first; i++)
            {
                if (VersePattern().IsMatch(lines[i].Text))
                {
                    Finding(i, "a line that starts like a verse in the front matter is not supported.");
                }
                else if (ContentsPattern().Match(lines[i].Text) is { Success: true } entry)
                {
                    contents.Add((i, entry.Groups[1].Value, entry.Groups[2].Length > 0, entry.Groups[3].Value));
                }
            }

            var notes = Enumerable.Range(start + 1, first - start - 1).Select(i => lines[i].Text.Trim())
                .Where(t => t.StartsWith("[Note:", StringComparison.Ordinal)).Select(t => $"«{t}»");
            _notImported.Add($"the front matter (lines {start + 2}–{first}, {Characters(start + 1, first)} characters: the title block, " +
                $"{contents.Count} contents lines{string.Concat(notes.Select(n => ", the note " + n))})");

            var chapters = new List<ParsedChapter>();
            var verses = new List<ParsedVerse>();
            (int Line, string Roman, string Label, string Title)? chapter = null;
            var i2 = first;
            while (i2 < end)
            {
                var text = lines[i2].Text;
                if (text.Length == 0)
                {
                    i2++;
                    continue;
                }

                if (HeadingPattern().Match(text) is { Success: true } heading)
                {
                    Close(chapters, chapter, verses);
                    verses = [];
                    var roman = heading.Groups[1].Value;
                    var value = Roman(roman);
                    if (value is null)
                    {
                        Finding(i2, $"the chapter number '{roman}' is not a roman number in canonical form.");
                    }

                    chapter = (i2, roman, (value ?? 0).ToString(CultureInfo.InvariantCulture), heading.Groups[2].Value);
                    i2++;
                    continue;
                }

                // A paragraph: the run of non-empty lines from here.
                var last = i2;
                while (last + 1 < end && lines[last + 1].Text.Length > 0)
                {
                    last++;
                }

                if (VersePattern().Match(text) is not { Success: true } verse)
                {
                    Finding(i2, $"a paragraph that does not start with a verse number is not supported: '{Shorten(text)}'.");
                }
                else if (Label(verse.Groups[1].Value) is not { } label)
                {
                    Finding(i2, $"the verse numbers '{verse.Groups[1].Value}' are not consecutive.");
                }
                else
                {
                    var body = new StringBuilder(verse.Groups[2].Value);
                    for (var k = i2 + 1; k <= last; k++)
                    {
                        body.Append(lines[k - 1].End).Append(lines[k].Text);
                    }

                    verses.Add(new ParsedVerse(label, $"{chapter!.Value.Roman}:{verse.Groups[1].Value}", body.ToString(), i2 + 1));
                }

                i2 = last + 1;
            }

            Close(chapters, chapter, verses);
            _notImported.Add($"the END marker and the Project Gutenberg Licence after it (lines {end + 1}–{lines.Count}, " +
                $"{Characters(end, lines.Count)} characters)");
            Contents(contents, chapters);
            if (_findings.Count > 0)
            {
                throw new SourceFormatException(_findings.Take(FindingsShown).ToList());
            }

            return new ParsedBook(bookCode, title, chapters, $"eBook #{bookCode}", _notImported);
        }

        private void Close(List<ParsedChapter> chapters, (int Line, string Roman, string Label, string Title)? chapter, List<ParsedVerse> verses)
        {
            if (chapter is { } c)
            {
                chapters.Add(new ParsedChapter(c.Label, verses, c.Line + 1, c.Title));
            }
        }

        // The contents must number the chapters 1..N, as many as there are; title differences are recorded, not repaired.
        private void Contents(List<(int Line, string Number, bool Colon, string Title)> contents, List<ParsedChapter> chapters)
        {
            if (contents.Count != chapters.Count)
            {
                Finding(contents.Count > 0 ? contents[0].Line : 0, $"the contents list {contents.Count} chapters; the text has {chapters.Count}.");
                return;
            }

            var differences = new List<string>();
            for (var c = 0; c < contents.Count; c++)
            {
                if (contents[c].Number != (c + 1).ToString(CultureInfo.InvariantCulture))
                {
                    Finding(contents[c].Line, $"contents line {c + 1} numbers chapter '{contents[c].Number}'.");
                    continue;
                }

                if (!contents[c].Colon)
                {
                    _notImported.Add($"contents line {c + 1} (line {contents[c].Line + 1}) has no colon after its number: «{lines[contents[c].Line].Text}»");
                }

                if (contents[c].Title != chapters[c].Title)
                {
                    differences.Add($"{c + 1} «{contents[c].Title}» / «{chapters[c].Title}»");
                }
            }

            if (differences.Count > 0)
            {
                _notImported.Add($"{differences.Count} contents titles differ from their chapter headings (contents / heading; the headings are kept): " +
                    string.Join(", ", differences));
            }
        }

        // "n" or consecutive "n, n+1, …" as the label "n" or "first-last"; null when not consecutive.
        private static string? Label(string numbers)
        {
            var values = numbers.Split(", ").Select(v => long.Parse(v, NumberStyles.None, CultureInfo.InvariantCulture)).ToList();
            for (var k = 1; k < values.Count; k++)
            {
                if (values[k] != values[k - 1] + 1)
                {
                    return null;
                }
            }

            return values.Count == 1
                ? values[0].ToString(CultureInfo.InvariantCulture)
                : $"{values[0].ToString(CultureInfo.InvariantCulture)}-{values[^1].ToString(CultureInfo.InvariantCulture)}";
        }

        // The value of a roman number in canonical form (I … MMMCMXCIX), or null.
        private static int? Roman(string roman)
        {
            var values = new Dictionary<char, int> { ['I'] = 1, ['V'] = 5, ['X'] = 10, ['L'] = 50, ['C'] = 100, ['D'] = 500, ['M'] = 1000 };
            var total = 0;
            for (var k = 0; k < roman.Length; k++)
            {
                var v = values[roman[k]];
                total += k + 1 < roman.Length && values[roman[k + 1]] > v ? -v : v;
            }

            return total is > 0 and < 4000 && ToRoman(total) == roman ? total : null;
        }

        private static string ToRoman(int value)
        {
            (int, string)[] steps = [(1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"), (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")];
            var result = new StringBuilder();
            foreach (var (step, text) in steps)
            {
                while (value >= step)
                {
                    result.Append(text);
                    value -= step;
                }
            }

            return result.ToString();
        }

        private List<int> Indexes(Regex pattern) => Enumerable.Range(0, lines.Count).Where(i => pattern.IsMatch(lines[i].Text)).ToList();

        private int Characters(int from, int to) => Enumerable.Range(from, Math.Max(0, to - from)).Sum(i => lines[i].Text.Length + lines[i].End.Length);

        private static string Shorten(string value) => value.Length <= 60 ? value : value[..60] + "…";

        private void Finding(int index, string message) => _findings.Add($"Line {index + 1}: {message}");

        private SourceFormatException Fail(string message)
        {
            _findings.Add(message);
            return new SourceFormatException(_findings.Take(FindingsShown).ToList());
        }
    }
}
