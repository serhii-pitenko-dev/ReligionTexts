// API contracts (M04 blueprint §6). BCL types and other contract types only.
namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>
/// The reference-based, passage-level alignment of a work's readable text versions in one reference scheme (IMP-10,
/// DOMAIN_MODEL §6.9, R-27), computed on request from the stored segment locator sets and never stored. A shared locus is
/// a reference correspondence: it does not claim that the versions' texts are equivalent or cover the same content.
/// </summary>
/// <param name="Rule">The alignment rule (<c>rt-align-ref</c>) and <paramref name="RuleVersion"/> its version.</param>
/// <param name="Basis">What the rows rest on, in words.</param>
/// <param name="Versions">The aligned versions, in the order of the cells of every row.</param>
/// <param name="NotAligned">Readable versions of the work that are not aligned, each with the reason (IMP-10 acceptance 2).</param>
/// <param name="Digest">SHA-256 (hex) of the rule, work, scheme, versions with their revisions and locator-set digests, and every row.</param>
public sealed record ReferenceAlignmentDto(
    string WorkKey,
    string SchemeKey,
    string Rule,
    int RuleVersion,
    string Basis,
    IReadOnlyList<AlignedVersionDto> Versions,
    IReadOnlyList<NotAlignedVersionDto> NotAligned,
    AlignmentSummaryDto Summary,
    string Digest,
    IReadOnlyList<AlignmentRowDto> Rows);

/// <param name="RevisionId">The revision whose locators were joined; the alignment is of this revision.</param>
/// <param name="Pinned">True when the request named this revision; otherwise it is the version's current published revision.</param>
/// <param name="LocatorMethod">How the locators were derived (for example <c>UsfxBcv</c>) and <paramref name="LocatorMethodVersion"/> its version.</param>
/// <param name="UnmatchedLoci">Loci of this version that some other aligned version lacks.</param>
/// <param name="MissingLoci">Loci of other aligned versions that this version lacks.</param>
/// <param name="SegmentsWithSeveralLoci">
/// Segments of this version that stand at more than one locus, because the source numbers one passage with several
/// consecutive verses (for example a translation's «58, 59.»). Such a passage is not split; its loci share it.
/// </param>
public sealed record AlignedVersionDto(
    string TextVersionKey,
    string Language,
    Guid RevisionId,
    bool Pinned,
    string LocatorMethod,
    int LocatorMethodVersion,
    int LocatorCount,
    string LocatorSetDigest,
    int UnmatchedLoci,
    int MissingLoci,
    int SegmentsWithSeveralLoci);

/// <param name="RevisionId">The revision that was considered (the current published one, or the pinned one).</param>
public sealed record NotAlignedVersionDto(string TextVersionKey, string Language, Guid? RevisionId, bool Pinned, string Reason);

/// <param name="Loci">Distinct loci over all aligned versions.</param>
/// <param name="SharedByAll">Loci present in every aligned version.</param>
/// <param name="Partial">Loci present in some aligned versions only.</param>
/// <param name="OneToOne">
/// Loci shared by all aligned versions with exactly one segment in each, where no such segment also stands at another
/// locus. A one-to-one locus is still only a reference correspondence, not a claim that the texts are equivalent.
/// </param>
/// <param name="MultipleSegments">Loci at which some version has more than one segment (a verse split in that version).</param>
/// <param name="SharedSegmentLoci">
/// Loci at which some version's segment also stands at another locus (verses that version gives as one passage, merged).
/// </param>
public sealed record AlignmentSummaryDto(int Loci, int SharedByAll, int Partial, int OneToOne, int MultipleSegments, int SharedSegmentLoci);

/// <param name="Locus">The normalized locus, for example <c>John.3.16</c>.</param>
/// <param name="Status"><c>shared</c> (in every aligned version) or <c>partial</c>.</param>
/// <param name="Segments">Per aligned version (in <see cref="ReferenceAlignmentDto.Versions"/> order), the keys of its segments at
/// this locus; empty when the version has none.</param>
public sealed record AlignmentRowDto(string Locus, long SortKey, string Status, IReadOnlyList<IReadOnlyList<string>> Segments);
