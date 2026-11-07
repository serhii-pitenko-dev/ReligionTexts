namespace ReligionTexts.Application.Ingestion;

/// <summary>One verse as the source gives it.</summary>
/// <param name="Label">The verse number exactly as in the source (<c>v/@id</c>).</param>
/// <param name="SourceLocator">The source's verse locator exactly as given (<c>v/@bcv</c>, for example <c>JHN.3.16</c>).</param>
/// <param name="Text">
/// The verse text: all character data between the verse's start and end milestones, exactly as the XML parser reports
/// it, with no trimming, whitespace change or Unicode normalization.
/// </param>
/// <param name="Line">The line of the verse start in the source XML, for findings.</param>
public sealed record ParsedVerse(string Label, string SourceLocator, string Text, int Line);

/// <param name="Label">The chapter number exactly as in the source (<c>c/@id</c>).</param>
public sealed record ParsedChapter(string Label, IReadOnlyList<ParsedVerse> Verses, int Line);

/// <param name="Title">The book title from the source's running header (<c>h</c>), without its final line break.</param>
/// <param name="SourceEntry">The archive entry the book was read from.</param>
public sealed record ParsedBook(string BookCode, string? Title, IReadOnlyList<ParsedChapter> Chapters, string SourceEntry);

/// <summary>
/// Reads one book from an eBible USFX package (SOURCE_FORMAT_ANALYSIS §1). Only the markup the adapter explicitly
/// supports is accepted; anything else is reported as a finding instead of being dropped or guessed (IMP-05).
/// </summary>
public interface IUsfxSourceAdapter
{
    string AdapterId { get; }

    /// <summary>Changes whenever the extraction rules change, so a re-import with other rules is not "unchanged".</summary>
    string AdapterVersion { get; }

    /// <exception cref="SourceFormatException">The package or the book contains unsupported or malformed structure.</exception>
    ParsedBook ReadBook(Stream package, string bookCode);
}

/// <summary>The source does not have the structure the adapter or the import rules require. Nothing is imported.</summary>
public sealed class SourceFormatException(IReadOnlyList<string> findings)
    : Exception($"The source failed validation with {findings.Count} finding(s): {string.Join(" | ", findings.Take(10))}")
{
    public IReadOnlyList<string> Findings { get; } = findings;
}
