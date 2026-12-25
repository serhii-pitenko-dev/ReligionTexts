// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
namespace ReligiousTexts.Application.Contracts.Corpus;

/// <summary>A localized metadata value with its actual language and origin (<c>SourceProvided</c> or <c>Editorial</c>).</summary>
public sealed record LocalizedValueDto(string Value, string Language, string Origin);

/// <summary>A readable text version, as listed in the catalogue.</summary>
/// <param name="Kind"><c>Edition</c> or <c>Translation</c>.</param>
/// <param name="Language">The BCP 47 tag of the text itself, independent of the UI language.</param>
/// <param name="WorkTitle">The work title in the requested UI language when one exists, otherwise a fallback with its own language.</param>
/// <param name="PublicationTitle">The publication's title exactly as published.</param>
/// <param name="PublicationKind">For example <c>TranslationEdition</c>.</param>
/// <param name="CharacterCount">The stored base-layer character count of the published revision (D-096, LIB-14), or null
/// when none is stored yet.</param>
public sealed record TextVersionSummaryDto(
    string Key,
    string Kind,
    string Language,
    string WorkKey,
    LocalizedValueDto WorkTitle,
    string PublicationTitle,
    string PublicationKind,
    int DivisionCount,
    int SegmentCount,
    bool IsDemonstration,
    SourceSummaryDto Source,
    CharacterCountDto? CharacterCount = null);

/// <summary>
/// A stored character count (D-096, R-08, LIB-14): always with the revision, reading layer and counting method it describes.
/// </summary>
/// <param name="ReadingLayer"><c>base</c>: the segment text of the revision's default layer.</param>
/// <param name="Method">The counting method (<c>rt-chars</c>: extended grapheme clusters of the displayed text).</param>
/// <param name="Characters">The count in user-perceived characters, including displayed whitespace and punctuation.</param>
/// <param name="Segments">The number of segments counted.</param>
public sealed record CharacterCountDto(
    Guid RevisionId, string ReadingLayer, string Method, int MethodVersion, long Characters, int Segments, DateTimeOffset ComputedAt);

/// <summary>The stored character counts of a readable text version's published revision, one per layer and method version.</summary>
public sealed record TextVersionCharacterCountsDto(string TextVersionKey, Guid RevisionId, IReadOnlyList<CharacterCountDto> Counts);

/// <summary>The dataset a version comes from and its terms as evaluated.</summary>
public sealed record SourceSummaryDto(
    string DatasetKey, string DatasetTitle, string? Distributor, string Licence, string TermsVerbatim, string TermsUrl);

/// <summary>One readable text version with its divisions and full provenance (<i>About this text</i>, RDR-16).</summary>
public sealed record TextVersionDetailsDto(
    TextVersionSummaryDto Summary,
    TranslationBasisDto? TranslationBasis,
    IReadOnlyList<DivisionDto> Divisions,
    ProvenanceDto Provenance);

/// <param name="Kind">For example <c>Unknown</c>.</param>
/// <param name="Evidence">What was checked, as recorded by the curator.</param>
public sealed record TranslationBasisDto(string Kind, string Evidence);

/// <summary>A division of the published revision, such as a chapter, with the range of its segment sequence numbers.</summary>
/// <param name="Title">The source's heading text of the division after its number (for example a vagga's name), or null.</param>
/// <param name="Closing">The source's closing line of the division (for example a vagga's end formula), or null.</param>
public sealed record DivisionDto(
    int Ordinal, string? Label, int SegmentCount, int FirstSequence, int LastSequence, string? Title = null, string? Closing = null);

/// <summary>Where the text comes from and under which recorded rights it is shown.</summary>
public sealed record ProvenanceDto(
    string DatasetKey,
    string DatasetTitle,
    string? Distributor,
    string VersionAnchorKind,
    string VersionAnchorValue,
    string SourceUrl,
    string OriginalFileName,
    string FileSha256,
    long FileSizeBytes,
    DateTimeOffset RetrievedAt,
    DateTimeOffset TermsVerifiedAt,
    string RightsClassification,
    string Licence,
    string TermsUrl,
    string TermsVerbatim,
    DateOnly EvaluatedOn,
    string Evaluator,
    IReadOnlyList<UsageVerdictDto> Uses,
    string AdapterId,
    string AdapterVersion,
    Guid RevisionId,
    string ContentDigest,
    DateTimeOffset PublishedAt);

/// <summary>The stored verdict of one of the nine uses.</summary>
public sealed record UsageVerdictDto(string Use, bool Allowed, string Reason);

/// <summary>One keyset-paged page of one division of the published revision.</summary>
/// <param name="After">The sequence number the page starts after.</param>
/// <param name="NextAfter">The value of <paramref name="After"/> for the next page, or null on the last page.</param>
public sealed record ReaderPageDto(
    string TextVersionKey,
    string Kind,
    string Language,
    LocalizedValueDto WorkTitle,
    string PublicationTitle,
    bool IsDemonstration,
    DivisionDto Division,
    int DivisionCount,
    IReadOnlyList<SegmentDto> Segments,
    int After,
    int PageSize,
    bool HasMore,
    int? NextAfter);

/// <param name="Text">The authentic text exactly as stored, without trimming or normalization.</param>
public sealed record SegmentDto(int Sequence, string Key, string? Label, string Text);
