// API contracts (M04 blueprint §6). BCL types and other contract types only.
namespace ReligiousTexts.Application.Contracts.TextualHistory;

/// <summary>
/// One passage of a work in its manuscript witnesses (M08): per locus and witness what the witness's published
/// transcription shows, with its attestation status (D-063) and evidence. Witnesses are evidence, not editions or
/// translations, and no witness is presented as the true text.
/// </summary>
public sealed record WitnessPassageDto(
    string WorkKey,
    string From,
    string To,
    IReadOnlyList<WitnessColumnDto> Witnesses,
    IReadOnlyList<WitnessPassageRowDto> Rows,
    IReadOnlyList<string> Notes);

/// <summary>A witness and the published transcription revision the passage is read from, with its source and rights.</summary>
/// <param name="IdentityBasis">Where the siglum and designation come from, as recorded when the witness was registered (never updated).</param>
/// <param name="ExtantCoverage">The manuscript's extant coverage: <c>NotRecorded</c> while no sourced record exists.</param>
/// <param name="HoldingsUnknown">
/// True when no displayable holding of the witness is recorded (where it is held is then unknown); the holdings themselves
/// are served by <c>/api/witnesses/{key}</c>.
/// </param>
/// <param name="Undated">True when no displayable production date claim of the witness is recorded (no date is inferred).</param>
/// <param name="Language">
/// The BCP 47 tag of the transcription text, as recorded on its text version (M09 stage 4), so that a reader can mark the
/// text with its own language. Added after the fields above, which are unchanged.
/// </param>
public sealed record WitnessColumnDto(
    string WitnessKey,
    string Siglum,
    string SiglumSystem,
    string Designation,
    WitnessIdentityBasisDto IdentityBasis,
    string TextVersionKey,
    Guid RevisionId,
    string ContentDigest,
    string ReadingLayer,
    string DatasetKey,
    string DatasetTitle,
    string? Distributor,
    string DatasetVersionAnchor,
    string Licence,
    string TermsUrl,
    string SourceUrl,
    string SourceFileSha256,
    string SourceFileCoverage,
    string ImportedCoverage,
    string ExtantCoverage,
    bool HoldingsUnknown,
    bool Undated,
    string Language);

public sealed record WitnessPassageRowDto(string Locus, IReadOnlyList<WitnessCellDto> Cells);

/// <param name="State">
/// One of the five attestation statuses (<c>PresentInSurvivingText</c>, <c>AbsentWhereCorrespondingTextSurvives</c>,
/// <c>PhysicallyMissingOrDamaged</c>, <c>OutsideManuscriptCoverage</c>, <c>InsufficientEvidence</c>), or
/// <c>OutsideImportedScope</c> when the locus is outside the passage imported from this witness's transcription.
/// </param>
/// <param name="Text">The first-hand text as stored (supplied content excluded), or null without a segment.</param>
/// <param name="FinalText">The text with every correction read as its last reading, when it differs from <paramref name="Text"/>.</param>
public sealed record WitnessCellDto(
    string WitnessKey,
    string State,
    string? EvidenceKind,
    string? ReviewState,
    string? Rule,
    string? SourceCode,
    string? SourceLocator,
    string? Text,
    string? FinalText,
    IReadOnlyList<WitnessCorrectionDto> Corrections,
    IReadOnlyDictionary<string, int> Signs,
    IReadOnlyList<WitnessMarkupNodeDto>? Markup);

/// <summary>A scribal correction: its readings in source order, each with its hand code and plain text.</summary>
public sealed record WitnessCorrectionDto(IReadOnlyList<WitnessReadingDto> Readings);

public sealed record WitnessReadingDto(string Hand, string Text);

/// <summary>A markup node of a transcription segment (schema 3), with the source's codes verbatim.</summary>
public sealed record WitnessMarkupNodeDto(
    string Type,
    string? Value = null,
    string? Kind = null,
    string? Code = null,
    string? WordAttribute = null,
    string? Skip = null,
    IReadOnlyList<WitnessMarkupNodeDto>? Nodes = null,
    IReadOnlyList<WitnessMarkupReadingDto>? Readings = null);

public sealed record WitnessMarkupReadingDto(string Hand, IReadOnlyList<WitnessMarkupNodeDto> Nodes);
