// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>A reference scheme (M07-C): a citation system for addressing passages.</summary>
/// <param name="Syntax">
/// <c>BookChapterVerse</c>: a locus is <c>{book}.{chapter}.{verse}</c>, ordered by chapter, then verse. <c>Number</c>: a
/// locus is <c>{number}</c>, in numeric order.
/// </param>
/// <param name="Levels">From the outermost (depth 1) to the innermost, one per locus component.</param>
/// <param name="DecisionReference">The decision that authorized the record.</param>
public sealed record ReferenceSchemeDto(string Key, string Syntax, IReadOnlyList<ReferenceSchemeLevelDto> Levels, string DecisionReference);

/// <param name="Name">The level's name in the requested UI language, otherwise English, otherwise the first by language tag, with its actual language and origin.</param>
public sealed record ReferenceSchemeLevelDto(int Depth, string Key, LocalizedValueDto Name);

/// <summary>The reference scheme in which a work's passages are cited. It states nothing about canonical status.</summary>
/// <param name="LocusPrefix">The book component of the work's loci, or null for a scheme without one.</param>
/// <param name="Assignment">Who made the assignment (<c>Editorial</c>: the project) and the decision that authorized it.</param>
public sealed record WorkCanonicalSchemeDto(string Key, string Syntax, string? LocusPrefix, CatalogueAssociationDto Assignment);

/// <summary>
/// The locators of a readable text version's current revision in one scheme (M07-C), in locus order.
/// </summary>
/// <param name="Method">How the locators were derived, such as <c>UsfxBcv</c>, and <paramref name="MethodVersion"/> its rule version.</param>
/// <param name="LocatorCount">The locators of the whole revision; <paramref name="Locators"/> has only the requested division's when one is given.</param>
/// <param name="Digest">SHA-256 of the whole set's canonical listing, recorded with it.</param>
/// <param name="Division">The requested division ordinal, or null for the whole revision.</param>
public sealed record SegmentLocatorsDto(
    string TextVersionKey,
    string SchemeKey,
    string Syntax,
    string Method,
    int MethodVersion,
    int LocatorCount,
    string Digest,
    int? Division,
    IReadOnlyList<SegmentLocatorDto> Locators);

/// <summary>One segment's address. The segment is identified as in the reader: its key, division ordinal and sequence number.</summary>
/// <param name="SourceLabel">The source's locator system, such as <c>usfx-bcv</c>.</param>
/// <param name="SourceLocator">The locator exactly as the source gave it, such as <c>JHN.3.16</c>.</param>
/// <param name="Locus">The normalized address in the scheme, such as <c>John.3.16</c>.</param>
/// <param name="SortKey">Orders the loci of the set.</param>
public sealed record SegmentLocatorDto(
    string SegmentKey, int Division, int Sequence, string SourceLabel, string SourceLocator, string Locus, long SortKey);
