using ReligiousTexts.Web.Services;

namespace ReligiousTexts.Web.Demonstration;

/// <summary>A chapter and verse range of one Gospel, as the cited source bounds it. The book is a page key, not catalogue data.</summary>
public sealed record GospelRange(string Book, int Chapter, int FirstVerse, int LastVerse);

/// <summary>
/// The selected passage of the demonstration. It is in this library, so it has a real reader link: the reader selects one
/// passage at a time, so the link opens the range at its first verse.
/// </summary>
public sealed record ParallelAnchor(GospelRange Range, string VersionKey, string FirstPassageKey)
{
    public string ReaderHref => VersionSelection.ReaderHref(VersionKey, Range.Chapter, 1, null, FirstPassageKey);
}

/// <summary>
/// One parallel attested by the cited source. No version of its work is in this copy, so there is nothing to open: the
/// page states that and offers no reader link.
/// </summary>
public sealed record SourceAttestedParallel(GospelRange Range);

/// <summary>
/// The isolated provider of the source-attested Parallels demonstration (INT-03, RDR-25, LIB-17; M09 removes or disables
/// it, ROADMAP). It holds one static record: the anchor John 6:1-13, which is in this library (Synodal John), and the
/// counterpart Mark 6:30-44, which is not, as A. T. Robertson's Harmony of the Gospels (1922) groups them in section 72.
/// Only references and the citation: no Gospel text, translation or commentary. It never calls the API, and nothing in
/// the catalogue, the database or the reader uses it; the reader's own Parallels section keeps its no-data state.
/// Source, observed support and rights: docs/demo-samples/gospel-parallel/MANIFEST.md.
/// </summary>
public sealed class GospelParallelDemoProvider
{
    // The cited source (manifest §2), read in Project Gutenberg's edition. English bibliographic metadata, not interface text.
    public const string SourceAuthor = "A. T. Robertson";
    public const string SourceTitle = "A Harmony of the Gospels for Students of the Life of Christ";
    public const string SourcePublisher = "Harper & Brothers";
    public const int SourceYear = 1922;
    public const int SourceSection = 72;
    public const string SourceUrl = "https://www.gutenberg.org/cache/epub/36264/pg36264-images.html#section72";
    public const string SourceHost = "gutenberg.org";
    public const int EditionNumber = 36264;
    public static readonly DateOnly RetrievedOn = new(2026, 10, 30);

    // Project Gutenberg's rights statement for the eBook, verbatim from its landing page; recorded as stated (manifest §3).
    public const string RightsStatement = "Public domain in the USA.";

    public ParallelAnchor Anchor { get; } = new(new GospelRange("john", 6, 1, 13), "synodal-john", "John.6.1");

    /// <summary>The tradition page key of both works (TraditionText).</summary>
    public string Tradition { get; } = "christianity";

    public IReadOnlyList<SourceAttestedParallel> Parallels { get; } = [new(new GospelRange("mark", 6, 30, 44))];
}
