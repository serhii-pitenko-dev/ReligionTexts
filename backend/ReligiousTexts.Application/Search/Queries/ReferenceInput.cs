using System.Text;
using System.Text.RegularExpressions;

namespace ReligiousTexts.Application.Search.Queries;

/// <summary>
/// The parsed form of a reference query (M10, SRCH-01): an optional work name and the numbers after it. Parsing reads
/// only the query; which work and which loci it means is decided against the catalogue and the locators.
/// </summary>
/// <remarks>
/// Grammar, after spaces are collapsed and every dash (U+002D, U+2010–U+2015, U+2212) is read as <c>-</c>:
/// <c>[name] first [- last]</c>, where <c>first</c> is <c>chapter[:verse]</c> or <c>chapter.verse</c> and <c>last</c> is
/// <c>verse</c>, <c>chapter:verse</c> or <c>chapter.verse</c> (or <c>chapter</c> when <c>first</c> has no verse). A bare
/// number is a chapter in a chapter-and-verse scheme and a verse number in a numbered scheme. The name is everything before
/// the numbers; it may itself begin with a number followed by a space and a letter (<c>1 John</c>).
/// </remarks>
internal sealed partial record ReferenceInput(string? Name, int FirstMajor, int? FirstMinor, int? LastMajor, int? LastMinor, bool IsRange)
{
    public const int MaxQueryLength = 100;

    /// <summary>The largest chapter or verse number accepted (sort keys give each verse 1,000 and each chapter 1,000,000).</summary>
    public const int MaxNumber = 999;

    public static (ReferenceInput? Input, string? Problem) Parse(string query)
    {
        var text = Clean(query);
        if (text.Length == 0)
        {
            return (null, "Syntax");
        }

        var match = Pattern().Match(text);
        if (!match.Success)
        {
            return (null, "Syntax");
        }

        var name = match.Groups["name"].Success ? match.Groups["name"].Value.Trim() : null;
        if (name is { Length: 0 })
        {
            name = null;
        }

        if (!TryNumber(match.Groups["a"], out var a) || !TryNumber(match.Groups["b"], out var b)
            || !TryNumber(match.Groups["c"], out var c) || !TryNumber(match.Groups["d"], out var d))
        {
            return (null, "NumberTooLarge");
        }

        if (a == 0 || b == 0 || c == 0 || d == 0)
        {
            return (null, "Syntax");
        }

        var isRange = match.Groups["dash"].Success;
        int? lastMajor;
        int? lastMinor;
        if (!isRange)
        {
            lastMajor = null;
            lastMinor = null;
        }
        else if (match.Groups["c"].Success)
        {
            // first - chapter:verse
            lastMajor = c;
            lastMinor = d;
        }
        else if (b is not null)
        {
            // chapter:verse - verse (same chapter)
            lastMajor = a;
            lastMinor = d;
        }
        else
        {
            // chapter - chapter, or number - number
            lastMajor = d;
            lastMinor = null;
        }

        return (new ReferenceInput(name, a!.Value, b, lastMajor, lastMinor, isRange), null);
    }

    /// <summary>Trims, collapses white space and reads every dash as a hyphen-minus.</summary>
    private static string Clean(string query)
    {
        var builder = new StringBuilder(query.Length);
        var space = false;
        foreach (var ch in query.Trim())
        {
            if (char.IsWhiteSpace(ch))
            {
                space = true;
                continue;
            }

            if (space && builder.Length > 0)
            {
                builder.Append(' ');
            }

            space = false;
            builder.Append(ch is '\u2010' or '\u2011' or '\u2012' or '\u2013' or '\u2014' or '\u2015' or '\u2212' ? '-' : ch);
        }

        return builder.ToString();
    }

    private static bool TryNumber(Group group, out int? value)
    {
        value = null;
        if (!group.Success)
        {
            return true;
        }

        if (group.Value.Length > 3 || !int.TryParse(group.Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var parsed)
            || parsed > MaxNumber)
        {
            return false;
        }

        value = parsed;
        return true;
    }

    // ASCII digits only: other numeral systems are not read as numbers.
    [GeneratedRegex(
        @"^(?:(?<name>(?:[1-4] )?[^\d:.\-][^\d:\-]*?)\.? ?)?(?<a>[0-9]+)(?: ?[:.] ?(?<b>[0-9]+))?(?: ?(?<dash>-) ?(?:(?<c>[0-9]+) ?[:.] ?)?(?<d>[0-9]+))?$",
        RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}
