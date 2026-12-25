using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// The locators of every segment of one revision in one reference scheme (M07-C), derived by a named and versioned
/// mapping method. A revision has at most one set per scheme. The set records how it was derived and a digest of its
/// content, so a repeated derivation can be compared with it; it is never recalculated in place.
/// </summary>
public sealed class SegmentLocatorSet
{
    private readonly List<SegmentLocator> _locators = [];

    // EF Core materializes through this constructor; Create sets every property.
    private SegmentLocatorSet()
    {
    }

    public Guid Id { get; private set; }

    public Guid RevisionId { get; private set; }

    public Guid SchemeId { get; private set; }

    public LocatorMethod Method { get; private set; }

    /// <summary>The version of <see cref="Method"/>'s rules that produced the set, from 1.</summary>
    public int MethodVersion { get; private set; }

    public int LocatorCount { get; private set; }

    /// <summary>SHA-256 of the set's canonical listing (see <see cref="SegmentLocatorMapping.Digest"/>).</summary>
    public string Digest { get; private set; } = null!;

    /// <summary>The decision that authorized the derivation, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the set (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    public IReadOnlyList<SegmentLocator> Locators => _locators.AsReadOnly();

    /// <summary>Records a complete mapping of a published revision. A mapping with problems cannot be recorded.</summary>
    public static SegmentLocatorSet Create(
        TextVersionRevision revision, ReferenceScheme scheme, SegmentLocatorMapping mapping, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(mapping);
        if (revision.Status != TextVersionRevisionStatus.Published)
        {
            throw new DomainInvariantException($"Revision {revision.Id} is not published; only a published revision gets locators.");
        }

        if (mapping.Problems.Count > 0 || mapping.Locators.Count == 0)
        {
            throw new DomainInvariantException("A locator mapping with problems or without locators cannot be recorded.");
        }

        var set = new SegmentLocatorSet
        {
            Id = Guid.CreateVersion7(),
            RevisionId = revision.Id,
            SchemeId = scheme.Id,
            Method = Guard.Defined(mapping.Method, "A locator method"),
            MethodVersion = Guard.Positive(mapping.MethodVersion, "A method version"),
            LocatorCount = mapping.Locators.Count,
            Digest = mapping.Digest,
            DecisionReference = Guard.NotBlank(decisionReference, "A decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };
        set._locators.AddRange(mapping.Locators.Select(l => new SegmentLocator(set, l)));
        return set;
    }
}

/// <summary>
/// One segment's address in a reference scheme. The source locator is kept exactly as the source gave it, next to the
/// normalized locus and its sort key; the segment itself (its key, text and identity) is never changed.
/// </summary>
public sealed class SegmentLocator
{
    // EF Core materializes through this constructor.
    private SegmentLocator()
    {
    }

    internal SegmentLocator(SegmentLocatorSet set, MappedLocator mapped)
    {
        SetId = set.Id;
        RevisionId = set.RevisionId;
        SegmentId = mapped.SegmentId;
        SourceLabel = mapped.SourceLabel;
        LocatorVerbatim = mapped.LocatorVerbatim;
        LocusPath = mapped.LocusPath;
        SortKey = mapped.SortKey;
    }

    public long Id { get; private set; }

    public Guid SetId { get; private set; }

    /// <summary>The set's revision; the database checks that the segment belongs to it.</summary>
    public Guid RevisionId { get; private set; }

    public long SegmentId { get; private set; }

    /// <summary>The source's locator system, such as <c>usfx-bcv</c> (USFX book code, chapter and verse ids).</summary>
    public string SourceLabel { get; private set; } = null!;

    /// <summary>The source locator exactly as stored with the segment, such as <c>JHN.3.16</c>.</summary>
    public string LocatorVerbatim { get; private set; } = null!;

    /// <summary>The normalized locus in the scheme's syntax, such as <c>John.3.16</c>; unique within the set.</summary>
    public string LocusPath { get; private set; } = null!;

    /// <summary>Orders the loci of one set; unique within the set.</summary>
    public long SortKey { get; private set; }
}

/// <summary>The derivation methods. Each has numbered rule versions; a version's rules never change once used.</summary>
public enum LocatorMethod
{
    /// <summary>
    /// USFX book, chapter and verse: the source locator <c>{BOOK}.{chapter}.{verse}</c> of every segment becomes the
    /// <see cref="LocusSyntax.BookChapterVerse"/> locus <c>{prefix}.{chapter}.{verse}</c>.
    /// </summary>
    UsfxBcv = 1,

    /// <summary>
    /// A verse number of the whole work: a segment labelled <c>{n}</c> or, when the source numbers one passage with
    /// several consecutive verses, <c>{first}-{last}</c>, gets the <see cref="LocusSyntax.Number"/> locus of every number
    /// it covers (M08, the Dhammapada). One segment may so stand at several loci; a locus never has two segments of one
    /// revision.
    /// </summary>
    VerseNumber = 2,

    /// <summary>
    /// A CNTR MES reference (M08, witness transcriptions): the source locator <c>BBCCCVVV</c> (book, chapter and verse as
    /// 2, 3 and 3 digits) of every segment becomes the <see cref="LocusSyntax.BookChapterVerse"/> locus
    /// <c>{prefix}.{chapter}.{verse}</c>, with the numbers written without leading zeros.
    /// </summary>
    MesReference = 3,
}

/// <summary>The segment facts a mapping reads. Nothing here is changed by the mapping.</summary>
public sealed record LocatorSource(long SegmentId, string SegmentKey, int Sequence, string? DivisionLabel, string? SegmentLabel, string? SourceLocator);

/// <summary>One derived locator before it is recorded.</summary>
public sealed record MappedLocator(long SegmentId, string SegmentKey, string SourceLabel, string LocatorVerbatim, string LocusPath, long SortKey);

/// <summary>
/// The result of deriving locators for every segment of a revision: either a locator for each segment and no problems,
/// or the problems. It is deterministic: the same segments and parameters always give the same locators and digest.
/// </summary>
public sealed partial class SegmentLocatorMapping
{
    /// <summary>The rule versions each method supports.</summary>
    public static readonly IReadOnlyDictionary<LocatorMethod, int[]> SupportedVersions = new Dictionary<LocatorMethod, int[]>
    {
        [LocatorMethod.UsfxBcv] = [1],
        [LocatorMethod.VerseNumber] = [1],
        [LocatorMethod.MesReference] = [1],
    };

    /// <summary>The source label recorded by <see cref="LocatorMethod.UsfxBcv"/>.</summary>
    public const string UsfxBcvSourceLabel = "usfx-bcv";

    /// <summary>The source label recorded by <see cref="LocatorMethod.VerseNumber"/>.</summary>
    public const string VerseNumberSourceLabel = "verse-number";

    /// <summary>The source label recorded by <see cref="LocatorMethod.MesReference"/>.</summary>
    public const string MesReferenceSourceLabel = "mes-reference";

    private const long ChapterFactor = 1_000_000;
    private const long VerseFactor = 1_000;

    private SegmentLocatorMapping(LocatorMethod method, int version, List<MappedLocator> locators, List<string> problems)
    {
        Method = method;
        MethodVersion = version;
        Locators = locators;
        Problems = problems;
        Digest = problems.Count == 0 ? ComputeDigest(locators) : "";
    }

    public LocatorMethod Method { get; }

    public int MethodVersion { get; }

    /// <summary>In sort-key order. Empty when there are problems.</summary>
    public IReadOnlyList<MappedLocator> Locators { get; }

    /// <summary>Every segment that cannot be addressed, and why. Any problem refuses the whole mapping.</summary>
    public IReadOnlyList<string> Problems { get; }

    /// <summary>
    /// SHA-256 (lower-case hex) of the UTF-8 listing: one line per locator in sort-key order,
    /// <c>{segment key}\t{source label}\t{source locator}\t{locus}\t{sort key}\n</c>. Empty when there are problems.
    /// </summary>
    public string Digest { get; }

    /// <summary>
    /// <see cref="LocatorMethod.UsfxBcv"/> version 1. For every segment: the source locator matches
    /// <c>^[A-Z0-9]{3}\.[1-9][0-9]*\.[1-9][0-9]*$</c>; its book is <paramref name="sourceBookCode"/>; its chapter equals the
    /// segment's division label and its verse equals the segment's label; the segment key is
    /// <c>{prefix}.{chapter}.{verse}</c>; the verse is below 1000 and the chapter below 1,000,000. The locus is
    /// <c>{prefix}.{chapter}.{verse}</c> and the sort key is <c>chapter × 1,000,000 + verse × 1,000</c> (room for
    /// subdivisions of a verse). Loci are unique. Nothing is guessed: any other input is a problem.
    /// </summary>
    public static SegmentLocatorMapping UsfxBcv(
        int version, ReferenceScheme scheme, string locusPrefix, string sourceBookCode, IReadOnlyList<LocatorSource> segments)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(segments);
        var problems = new List<string>();
        if (!SupportedVersions[LocatorMethod.UsfxBcv].Contains(version))
        {
            problems.Add($"method UsfxBcv has no rule version {version} (supported: {string.Join(", ", SupportedVersions[LocatorMethod.UsfxBcv])})");
        }

        if (scheme.Syntax != LocusSyntax.BookChapterVerse)
        {
            problems.Add($"method UsfxBcv produces {LocusSyntax.BookChapterVerse} loci, but scheme '{scheme.Key}' has the syntax {scheme.Syntax}");
        }

        if (string.IsNullOrWhiteSpace(sourceBookCode))
        {
            problems.Add("method UsfxBcv needs the source book code, and the curated mapping gives none");
        }

        if (segments.Count == 0)
        {
            problems.Add("the revision has no segments");
        }

        if (problems.Count > 0)
        {
            return new SegmentLocatorMapping(LocatorMethod.UsfxBcv, version, [], problems);
        }

        var locators = new List<MappedLocator>(segments.Count);
        foreach (var segment in segments.OrderBy(s => s.Sequence))
        {
            var at = $"segment {segment.SegmentKey}";
            if (segment.SourceLocator is not { } verbatim || UsfxBcvPattern().Match(verbatim) is not { Success: true } match)
            {
                problems.Add($"{at}: the source locator {Show(segment.SourceLocator)} is not BOOK.chapter.verse");
                continue;
            }

            var book = match.Groups[1].Value;
            var chapterText = match.Groups[2].Value;
            var verseText = match.Groups[3].Value;
            if (!string.Equals(book, sourceBookCode, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the source locator {verbatim} is not in book {sourceBookCode}");
                continue;
            }

            if (!long.TryParse(chapterText, NumberStyles.None, CultureInfo.InvariantCulture, out var chapter) || chapter >= ChapterFactor
                || !long.TryParse(verseText, NumberStyles.None, CultureInfo.InvariantCulture, out var verse) || verse >= VerseFactor)
            {
                problems.Add($"{at}: the chapter or verse of {verbatim} is out of range");
                continue;
            }

            if (!string.Equals(segment.DivisionLabel, chapterText, StringComparison.Ordinal)
                || !string.Equals(segment.SegmentLabel, verseText, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the source locator {verbatim} disagrees with the chapter label {Show(segment.DivisionLabel)} " +
                    $"or the verse label {Show(segment.SegmentLabel)}");
                continue;
            }

            var locus = $"{locusPrefix}.{chapterText}.{verseText}";
            if (!string.Equals(segment.SegmentKey, locus, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the segment key is not the locus {locus}");
                continue;
            }

            locators.Add(new MappedLocator(segment.SegmentId, segment.SegmentKey, UsfxBcvSourceLabel, verbatim, locus, chapter * ChapterFactor + verse * VerseFactor));
        }

        foreach (var duplicate in locators.GroupBy(l => l.LocusPath, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"the locus {duplicate.Key} is given to {duplicate.Count()} segments ({string.Join(", ", duplicate.Select(l => l.SegmentKey))})");
        }

        return problems.Count > 0
            ? new SegmentLocatorMapping(LocatorMethod.UsfxBcv, version, [], problems)
            : new SegmentLocatorMapping(LocatorMethod.UsfxBcv, version, locators.OrderBy(l => l.SortKey).ToList(), problems);
    }

    /// <summary>
    /// <see cref="LocatorMethod.MesReference"/> version 1. For every segment: the source locator matches
    /// <c>^[0-9]{2}[0-9]{3}[0-9]{3}$</c>; its first two digits are <paramref name="sourceBookCode"/>; its chapter and verse
    /// are at least 1 and, written without leading zeros, equal the segment's division label and label; the segment key is
    /// <c>{prefix}.{chapter}.{verse}</c>. The locus is <c>{prefix}.{chapter}.{verse}</c> and the sort key is
    /// <c>chapter × 1,000,000 + verse × 1,000</c>, as for <see cref="LocatorMethod.UsfxBcv"/>. Loci are unique. Nothing is
    /// guessed: any other input is a problem.
    /// </summary>
    public static SegmentLocatorMapping MesReference(
        int version, ReferenceScheme scheme, string locusPrefix, string sourceBookCode, IReadOnlyList<LocatorSource> segments)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(segments);
        var problems = new List<string>();
        if (!SupportedVersions[LocatorMethod.MesReference].Contains(version))
        {
            problems.Add($"method MesReference has no rule version {version} (supported: {string.Join(", ", SupportedVersions[LocatorMethod.MesReference])})");
        }

        if (scheme.Syntax != LocusSyntax.BookChapterVerse)
        {
            problems.Add($"method MesReference produces {LocusSyntax.BookChapterVerse} loci, but scheme '{scheme.Key}' has the syntax {scheme.Syntax}");
        }

        if (sourceBookCode is not { Length: 2 } || !sourceBookCode.All(char.IsAsciiDigit))
        {
            problems.Add("method MesReference needs the two-digit source book code, and the curated mapping gives none");
        }

        if (segments.Count == 0)
        {
            problems.Add("the revision has no segments");
        }

        if (problems.Count > 0)
        {
            return new SegmentLocatorMapping(LocatorMethod.MesReference, version, [], problems);
        }

        var locators = new List<MappedLocator>(segments.Count);
        foreach (var segment in segments.OrderBy(s => s.Sequence))
        {
            var at = $"segment {segment.SegmentKey}";
            if (segment.SourceLocator is not { } verbatim || MesReferencePattern().Match(verbatim) is not { Success: true } match)
            {
                problems.Add($"{at}: the source locator {Show(segment.SourceLocator)} is not a MES reference BBCCCVVV");
                continue;
            }

            if (!string.Equals(match.Groups[1].Value, sourceBookCode, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the source locator {verbatim} is not in book {sourceBookCode}");
                continue;
            }

            var chapter = long.Parse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture);
            var verse = long.Parse(match.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture);
            var chapterText = chapter.ToString(CultureInfo.InvariantCulture);
            var verseText = verse.ToString(CultureInfo.InvariantCulture);
            if (chapter < 1 || verse < 1)
            {
                problems.Add($"{at}: the chapter or verse of {verbatim} is 0");
                continue;
            }

            if (!string.Equals(segment.DivisionLabel, chapterText, StringComparison.Ordinal)
                || !string.Equals(segment.SegmentLabel, verseText, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the source locator {verbatim} disagrees with the chapter label {Show(segment.DivisionLabel)} " +
                    $"or the verse label {Show(segment.SegmentLabel)}");
                continue;
            }

            var locus = $"{locusPrefix}.{chapterText}.{verseText}";
            if (!string.Equals(segment.SegmentKey, locus, StringComparison.Ordinal))
            {
                problems.Add($"{at}: the segment key is not the locus {locus}");
                continue;
            }

            locators.Add(new MappedLocator(segment.SegmentId, segment.SegmentKey, MesReferenceSourceLabel, verbatim, locus, chapter * ChapterFactor + verse * VerseFactor));
        }

        foreach (var duplicate in locators.GroupBy(l => l.LocusPath, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"the locus {duplicate.Key} is given to {duplicate.Count()} segments ({string.Join(", ", duplicate.Select(l => l.SegmentKey))})");
        }

        return problems.Count > 0
            ? new SegmentLocatorMapping(LocatorMethod.MesReference, version, [], problems)
            : new SegmentLocatorMapping(LocatorMethod.MesReference, version, locators.OrderBy(l => l.SortKey).ToList(), problems);
    }

    /// <summary>
    /// <see cref="LocatorMethod.VerseNumber"/> version 1. For every segment in sequence order: the label is
    /// <c>{n}</c> or <c>{first}-{last}</c> with whole numbers from 1 below 1000 (no leading zero) and first below last; the
    /// source locator is present and is recorded verbatim. The segment stands at the locus <c>{n}</c> of every number it
    /// covers, with the sort key <c>n × 1,000</c>. The loci rise strictly with the segment order, so no locus is given twice
    /// and none is out of order. Gaps are not filled: a number no segment covers has no locus (the alignment reports it as
    /// missing). Nothing is guessed: any other input is a problem.
    /// </summary>
    public static SegmentLocatorMapping VerseNumber(int version, ReferenceScheme scheme, IReadOnlyList<LocatorSource> segments)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(segments);
        var problems = new List<string>();
        if (!SupportedVersions[LocatorMethod.VerseNumber].Contains(version))
        {
            problems.Add($"method VerseNumber has no rule version {version} (supported: {string.Join(", ", SupportedVersions[LocatorMethod.VerseNumber])})");
        }

        if (scheme.Syntax != LocusSyntax.Number)
        {
            problems.Add($"method VerseNumber produces {LocusSyntax.Number} loci, but scheme '{scheme.Key}' has the syntax {scheme.Syntax}");
        }

        if (segments.Count == 0)
        {
            problems.Add("the revision has no segments");
        }

        if (problems.Count > 0)
        {
            return new SegmentLocatorMapping(LocatorMethod.VerseNumber, version, [], problems);
        }

        var locators = new List<MappedLocator>(segments.Count);
        var previous = 0L;
        foreach (var segment in segments.OrderBy(s => s.Sequence))
        {
            var at = $"segment {segment.SegmentKey}";
            if (segment.SegmentLabel is not { } label || VerseNumberPattern().Match(label) is not { Success: true } match)
            {
                problems.Add($"{at}: the label {Show(segment.SegmentLabel)} is not a verse number or a range first-last");
                continue;
            }

            if (string.IsNullOrWhiteSpace(segment.SourceLocator))
            {
                problems.Add($"{at}: the segment has no source locator");
                continue;
            }

            var first = long.Parse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture);
            var last = match.Groups[2].Success ? long.Parse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture) : first;
            if (last <= first && match.Groups[2].Success)
            {
                problems.Add($"{at}: the range {label} does not rise");
                continue;
            }

            if (first <= previous)
            {
                problems.Add($"{at}: the verse {first} does not follow verse {previous} of the previous segment");
                continue;
            }

            for (var n = first; n <= last; n++)
            {
                locators.Add(new MappedLocator(segment.SegmentId, segment.SegmentKey, VerseNumberSourceLabel, segment.SourceLocator,
                    n.ToString(CultureInfo.InvariantCulture), n * VerseFactor));
            }

            previous = last;
        }

        return problems.Count > 0
            ? new SegmentLocatorMapping(LocatorMethod.VerseNumber, version, [], problems)
            : new SegmentLocatorMapping(LocatorMethod.VerseNumber, version, locators, problems);
    }

    private static string ComputeDigest(IEnumerable<MappedLocator> locators)
    {
        var listing = new StringBuilder();
        foreach (var l in locators)
        {
            listing.Append(l.SegmentKey).Append('\t').Append(l.SourceLabel).Append('\t').Append(l.LocatorVerbatim).Append('\t')
                .Append(l.LocusPath).Append('\t').Append(l.SortKey.ToString(CultureInfo.InvariantCulture)).Append('\n');
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(listing.ToString())));
    }

    private static string Show(string? value) => value is null ? "(none)" : $"'{value}'";

    [GeneratedRegex(@"^([A-Z0-9]{3})\.([1-9][0-9]*)\.([1-9][0-9]*)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UsfxBcvPattern();

    [GeneratedRegex(@"^([1-9][0-9]{0,2})(?:-([1-9][0-9]{0,2}))?$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VerseNumberPattern();

    [GeneratedRegex(@"^([0-9]{2})([0-9]{3})([0-9]{3})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MesReferencePattern();
}
