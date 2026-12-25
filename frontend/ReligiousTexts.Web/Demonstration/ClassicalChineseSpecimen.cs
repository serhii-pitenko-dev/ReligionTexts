using System.Globalization;

namespace ReligiousTexts.Web.Demonstration;

// The model and the parser of ONE isolated M05 demonstration (INT-03, L10N-11, RDR-14): the heading and the text of one
// validated Chinese Wikisource page, revision 2125439 of "Page:CADAL01060126 四明叢書·四明人鑑.djvu/10", shown as a
// specimen of Classical Chinese in Traditional characters (docs/demo-samples/classical-chinese/MANIFEST.md §3). This is
// not a wikitext parser. It accepts only that record's shape and refuses anything else, so the page shows an error
// instead of text that might not be the source's. Nothing is interpreted as markup and nothing is rendered as HTML.

/// <summary>
/// The page's heading and text, each exactly as stored: no normalization, variant mapping, Traditional/Simplified
/// conversion, punctuation, spaces or line breaks are added, and no character is removed or reordered.
/// </summary>
/// <param name="Quality">The ProofreadPage quality level the record states (4 = validated).</param>
public sealed record ClassicalChineseText(string Heading, string Text, int Quality);

public sealed record ParsedClassicalChineseSpecimen(ClassicalChineseText? Page, IReadOnlyList<string> Unsupported);

public static class ClassicalChineseSpecimen
{
    // ProofreadPage's wrapper as the record stores it (manifest §3): a header before the page body, a footer after it.
    private const string HeaderStart = "<noinclude><pagequality level=\"";
    private const string HeaderUser = "\" user=\"";
    private const string HeaderEnd = "\" /></noinclude>";
    private const string Footer = "<noinclude></noinclude>";

    // The heading and the text are separated by one empty line: structure, not characters to show.
    private const string Separator = "\n\n";

    /// <summary>Only a validated page is shown.</summary>
    public const int ValidatedQuality = 4;

    /// <summary>
    /// The record's shape is: header, heading, one empty line, one line of text, footer, and nothing else. The heading and
    /// the text may hold only CJK Unified Ideographs of the BMP (U+4E00–U+9FFF), the only characters of the record (manifest
    /// §4): any markup character, space, line break, punctuation, surrogate, variation selector or compatibility
    /// ideograph is refused.
    /// </summary>
    public static ParsedClassicalChineseSpecimen Parse(string raw)
    {
        var unsupported = new List<string>();
        if (!raw.StartsWith(HeaderStart, StringComparison.Ordinal))
        {
            return Refused("the record does not start with the ProofreadPage header");
        }

        var at = HeaderStart.Length;
        var userAt = raw.IndexOf(HeaderUser, at, StringComparison.Ordinal);
        if (userAt != at + 1 || !int.TryParse(raw.AsSpan(at, 1), NumberStyles.None, CultureInfo.InvariantCulture, out var quality))
        {
            return Refused("the header's quality level is not one digit");
        }

        var headerEnd = raw.IndexOf(HeaderEnd, userAt + HeaderUser.Length, StringComparison.Ordinal);
        if (headerEnd < 0 || raw.AsSpan(userAt + HeaderUser.Length, headerEnd - userAt - HeaderUser.Length).IndexOfAny("\"<>&\n") >= 0)
        {
            return Refused("the header is not the ProofreadPage header");
        }

        if (quality != ValidatedQuality)
        {
            unsupported.Add($"proofreading quality {quality}, not {ValidatedQuality} (validated)");
        }

        var bodyStart = headerEnd + HeaderEnd.Length;
        if (!raw.EndsWith(Footer, StringComparison.Ordinal) || raw.Length - Footer.Length < bodyStart)
        {
            return Refused("the record does not end with the ProofreadPage footer");
        }

        var body = raw[bodyStart..^Footer.Length];
        var separator = body.IndexOf(Separator, StringComparison.Ordinal);
        if (separator <= 0)
        {
            return Refused("the body is not a heading, an empty line and a text");
        }

        var heading = body[..separator];
        var text = body[(separator + Separator.Length)..];
        Check("heading", heading, unsupported);
        Check("text", text, unsupported);

        return unsupported.Count > 0
            ? new ParsedClassicalChineseSpecimen(null, unsupported)
            : new ParsedClassicalChineseSpecimen(new ClassicalChineseText(heading, text, quality), []);
    }

    private static void Check(string part, string value, List<string> unsupported)
    {
        if (value.Length == 0)
        {
            unsupported.Add($"the {part} is empty");
            return;
        }

        foreach (var c in value.Distinct().Where(c => c is < '一' or > '鿿').Order())
        {
            unsupported.Add($"{part}: U+{(int)c:X4} is not a CJK Unified Ideograph of the BMP");
        }
    }

    private static ParsedClassicalChineseSpecimen Refused(string reason) => new(null, [reason]);
}
