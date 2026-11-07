// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligionTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
namespace ReligionTexts.Application.Contracts.Corpus;

/// <summary>A localized metadata value with its actual language and origin (<c>SourceProvided</c> or <c>Editorial</c>).</summary>
public sealed record LocalizedValueDto(string Value, string Language, string Origin);

/// <summary>A readable text version, as listed in the catalogue.</summary>
/// <param name="Kind"><c>Edition</c> or <c>Translation</c>.</param>
/// <param name="Language">The BCP 47 tag of the text itself, independent of the UI language.</param>
/// <param name="WorkTitle">The work title in the requested UI language when one exists, otherwise a fallback with its own language.</param>
/// <param name="PublicationTitle">The publication's title exactly as published.</param>
/// <param name="PublicationKind">For example <c>TranslationEdition</c>.</param>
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
    SourceSummaryDto Source);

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
public sealed record DivisionDto(int Ordinal, string? Label, int SegmentCount, int FirstSequence, int LastSequence);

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
