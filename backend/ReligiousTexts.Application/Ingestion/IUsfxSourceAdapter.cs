using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Application.Ingestion;

/// <summary>One verse as the source gives it.</summary>
/// <param name="Label">
/// The verse number exactly as in the source (USFX <c>v/@id</c>; VRI <c>hangnum/@n</c>), or, where the source numbers one
/// passage with consecutive verses (Project Gutenberg «58, 59.»), the range <c>{first}-{last}</c> of those numbers.
/// </param>
/// <param name="SourceLocator">
/// The source's verse locator as given (<c>v/@bcv</c>, for example <c>JHN.3.16</c>), or, for a source without verse
/// locators, the adapter's documented composition of the source's own identifiers (for example <c>kn2_4:58</c>).
/// </param>
/// <param name="Text">
/// The verse text: all character data between the verse's start and end milestones, exactly as the XML parser reports
/// it, with no trimming, whitespace change or Unicode normalization.
/// </param>
/// <param name="Line">The line of the verse start in the source XML, for findings.</param>
/// <param name="Markup">
/// The source structure inside or before the verse (adapter versions that keep it, such as paragraph starts), or null
/// for a plain verse. When present, <paramref name="Text"/> is exactly its text nodes.
/// </param>
public sealed record ParsedVerse(string Label, string SourceLocator, string Text, int Line, SegmentMarkup? Markup = null);

/// <param name="Label">
/// The chapter number exactly as in the source (<c>c/@id</c>, or the number of a heading «1. Yamakavaggo»), or the
/// documented arabic value of a roman chapter number («Chapter IV.» gives <c>4</c>).
/// </param>
/// <param name="Title">The chapter heading's text after its number, verbatim, or null when the source gives none.</param>
/// <param name="Closing">The chapter's closing line, verbatim, or null when the source gives none.</param>
public sealed record ParsedChapter(string Label, IReadOnlyList<ParsedVerse> Verses, int Line, string? Title = null, string? Closing = null);

/// <param name="Title">The book title from the source's running header (<c>h</c>), without its final line break.</param>
/// <param name="SourceEntry">The archive entry the book was read from, or the file name for a single-file source.</param>
/// <param name="NotImported">
/// The parts of the source the adapter's rules deliberately leave out of the revision, each named with its place and size
/// (for example a Project Gutenberg licence or an edition's closing summary verses), so nothing is dropped silently.
/// Recorded in the import run's message. Empty when nothing is left out.
/// </param>
/// <param name="Transcription">
/// For a passage read from a witness transcription (M08): the source file's coverage and what the source has at every
/// locus of the passage. Null for every other source.
/// </param>
public sealed record ParsedBook(
    string BookCode, string? Title, IReadOnlyList<ParsedChapter> Chapters, string SourceEntry, IReadOnlyList<string>? NotImported = null,
    ParsedTranscription? Transcription = null);

/// <summary>A run of verses of one chapter, inclusive, that an import takes from a transcription (M08).</summary>
public sealed record PassageRange(int Chapter, int FirstVerse, int LastVerse);

/// <summary>
/// What a transcription source has at one locus of the imported passage: <c>text</c> (a line with at least one letter on
/// the manuscript, not supplied), the verse status code of a line without words (<c>-</c>), or <c>no-line</c>.
/// </summary>
/// <param name="SourceLocator">The source's reference, verbatim, or null when the source has no line.</param>
/// <param name="Line">The source line number, or null when the source has no line.</param>
public sealed record ParsedLocus(int Chapter, int Verse, string SourceCode, string? SourceLocator, int? Line)
{
    /// <summary>The source code of a locus with a line that has at least one letter on the manuscript.</summary>
    public const string TextCode = "text";

    /// <summary>The source code of a locus the source has no line for.</summary>
    public const string NoLineCode = "no-line";
}

/// <summary>
/// The transcription facts of a parsed passage (M08): what the whole source file covers (a summary and a JSON object,
/// computed by the adapter's rules) and what it has at each locus of the passage, in passage order.
/// </summary>
public sealed record ParsedTranscription(string SourceCoverageSummary, string SourceCoverageJson, IReadOnlyList<ParsedLocus> Loci);

/// <summary>
/// Reads one book from a source package: an eBible USFX package (SOURCE_FORMAT_ANALYSIS §1; the first adapter, which gave
/// the interface its name), a VRI CST XML book or a Project Gutenberg plain-text eBook (M08). Only the structure the
/// adapter explicitly supports is accepted; anything else is reported as a finding instead of being dropped or guessed
/// (IMP-05).
/// </summary>
/// <remarks>
/// The extraction rules are versioned. Each curated import profile pins the version it uses, so a new version never
/// changes what an existing profile imports, and a revision records the version that produced it. A version's rules
/// never change once used; a change is a new version (and a new input for any profile that moves to it).
/// </remarks>
public interface IUsfxSourceAdapter
{
    string AdapterId { get; }

    /// <summary>The rule versions this build supports, oldest first.</summary>
    IReadOnlyList<string> Versions { get; }

    /// <summary>The content digest method of revisions that rule version <paramref name="version"/> produces.</summary>
    string ContentDigestMethod(string version);

    /// <exception cref="SourceFormatException">The package or the book contains unsupported or malformed structure.</exception>
    /// <exception cref="ArgumentException"><paramref name="version"/> is not one of <see cref="Versions"/>.</exception>
    ParsedBook ReadBook(Stream package, string bookCode, string version);
}

/// <summary>
/// An adapter for witness transcriptions (M08): it reads one passage of a work from a transcription file. The whole file is
/// checked against the format, and its coverage is reported; only the passage is returned for import. A construct the
/// rules do not support inside the passage refuses the import; outside it, it is reported and not imported.
/// </summary>
public interface ITranscriptionSourceAdapter : IUsfxSourceAdapter
{
    /// <exception cref="SourceFormatException">The file, or the passage, has unsupported or malformed structure.</exception>
    ParsedBook ReadPassage(Stream source, string bookCode, string version, IReadOnlyList<PassageRange> passage);
}

/// <summary>The source does not have the structure the adapter or the import rules require. Nothing is imported.</summary>
public sealed class SourceFormatException(IReadOnlyList<string> findings)
    : Exception($"The source failed validation with {findings.Count} finding(s): {string.Join(" | ", findings.Take(10))}")
{
    public IReadOnlyList<string> Findings { get; } = findings;
}
