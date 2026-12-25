namespace ReligiousTexts.Web.Demonstration;

// The model and the parser of ONE isolated M05 demonstration (INT-03, L10N-11, RDR-14): the heading and the eight lines of
// one pointed Hebrew poem, file txt/p89/m954.txt of Project Ben-Yehuda's public-domain dump, release 2026-03, shown as a
// specimen of right-to-left text (docs/demo-samples/hebrew/MANIFEST.md §3). It accepts only that record's shape and
// refuses anything else, so the page shows an error instead of text that might not be the source's. No Hebrew is typed in
// this file: the Hebrew characters it checks are written as \u escapes.

/// <summary>One line of the poem, exactly as stored, and the line of the file it stands on.</summary>
public sealed record HebrewPoemLine(int FileLine, string Text);

/// <summary>
/// The heading and the stanzas, each line exactly as stored: no Unicode normalization (the record stores some marks in
/// an order that normalization would change, manifest §4), no reordering or stripping of points, no maqaf for the
/// hyphen, no trimming and no added punctuation.
/// </summary>
public sealed record HebrewPoem(string Heading, IReadOnlyList<IReadOnlyList<HebrewPoemLine>> Stanzas);

public sealed record ParsedHebrewSpecimen(HebrewPoem? Poem, IReadOnlyList<string> Unsupported);

public static class HebrewSpecimen
{
    // The record's layout (manifest §3): 46 lines separated by LF, with no CR and no final LF. Text stands only on the
    // heading's line, the verse lines and the credit line; three lines hold only whitespace; every other line is empty.
    // The whitespace and the empty lines are structure, not text to show.
    private const int LineCount = 46;
    private const int HeadingLine = 1;
    private static readonly int[][] StanzaLines = [[7, 11, 15, 19], [25, 29, 33, 37]];
    private const int CreditLine = 46;
    private static readonly Dictionary<int, string> BlankLines = new() { [2] = "\t", [22] = "  ", [38] = " " };

    // The credit line's opening words and its end, the poem's address, as the record has them. The line is not shown.
    private const string CreditStart = "\u05D0\u05EA \u05D4\u05D8\u05E7\u05E1\u05D8[\u05D9\u05DD] \u05DC\u05E2\u05D9\u05DC";
    private const string CreditEnd = "https://benyehuda.org/read/954";

    /// <summary>
    /// The heading and the verse lines may hold only Hebrew letters (U+05D0–U+05EA), Hebrew points (U+05B0–U+05BC and the
    /// shin and sin dots U+05C1–U+05C2), each after a letter or another point, and space, comma, full stop, hyphen-minus
    /// and en dash (manifest §4). Cantillation, maqaf, presentation forms, digits, Latin letters, bidi controls and any
    /// other character are refused, as is a line that is empty or starts or ends with a space.
    /// </summary>
    public static ParsedHebrewSpecimen Parse(string raw)
    {
        if (raw.Contains('\r'))
        {
            return Refused("the record contains a carriage return");
        }

        var lines = raw.Split('\n');
        if (lines.Length != LineCount)
        {
            return Refused($"the record has {lines.Length} lines, not {LineCount}");
        }

        var textLines = StanzaLines.SelectMany(s => s).Append(HeadingLine).Append(CreditLine).ToHashSet();
        var unsupported = new List<string>();
        for (var number = 1; number <= LineCount; number++)
        {
            var line = lines[number - 1];
            if (textLines.Contains(number))
            {
                continue;
            }

            var expected = BlankLines.GetValueOrDefault(number, "");
            if (line != expected)
            {
                unsupported.Add($"line {number} is not {(expected.Length == 0 ? "empty" : "the separator the record has there")}");
            }
        }

        var credit = lines[CreditLine - 1];
        if (!credit.StartsWith(CreditStart, StringComparison.Ordinal) || !credit.EndsWith(CreditEnd, StringComparison.Ordinal))
        {
            unsupported.Add($"line {CreditLine} is not the record's credit line");
        }

        Check(HeadingLine, lines[HeadingLine - 1], unsupported);
        foreach (var number in StanzaLines.SelectMany(s => s))
        {
            Check(number, lines[number - 1], unsupported);
        }

        if (unsupported.Count > 0)
        {
            return new ParsedHebrewSpecimen(null, unsupported);
        }

        var stanzas = StanzaLines
            .Select(s => (IReadOnlyList<HebrewPoemLine>)s.Select(n => new HebrewPoemLine(n, lines[n - 1])).ToList())
            .ToList();
        return new ParsedHebrewSpecimen(new HebrewPoem(lines[HeadingLine - 1], stanzas), []);
    }

    private static void Check(int number, string line, List<string> unsupported)
    {
        if (line.Length == 0 || line[0] == ' ' || line[^1] == ' ')
        {
            unsupported.Add($"line {number} is empty or starts or ends with a space");
            return;
        }

        var previous = ' ';
        foreach (var c in line)
        {
            if (IsPoint(c) && !IsLetter(previous) && !IsPoint(previous))
            {
                unsupported.Add($"line {number}: the point U+{(int)c:X4} does not follow a letter");
            }
            else if (!IsLetter(c) && !IsPoint(c) && c is not (' ' or ',' or '.' or '-' or '\u2013'))
            {
                unsupported.Add($"line {number}: U+{(int)c:X4} is not a character this page shows");
            }

            previous = c;
        }
    }

    private static bool IsLetter(char c) => c is >= '\u05D0' and <= '\u05EA';

    private static bool IsPoint(char c) => c is >= '\u05B0' and <= '\u05BC' or '\u05C1' or '\u05C2';

    private static ParsedHebrewSpecimen Refused(string reason) => new(null, [reason]);
}
