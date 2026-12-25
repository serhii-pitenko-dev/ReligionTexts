using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Curation;

/// <summary>
/// A curated, version-controlled source record (IMP-09, ONION_CQRS_MODULES §5.1): the dataset, the package to acquire,
/// the recorded rights evaluation, the owner authorizations and the import profiles. Rights and source records are
/// data files, never migrations (D-082, PERSISTENCE_DESIGN §6.2).
/// </summary>
public sealed record CuratedSource(
    string Key,
    string Title,
    string Distributor,
    CuratedPackage Package,
    CuratedRightsEvaluation RightsEvaluation,
    IReadOnlyList<CuratedAuthorization> Authorizations,
    IReadOnlyList<CuratedImportProfile> Imports);

/// <param name="TermsStatement">
/// The evaluated terms statement. Acquisition re-reads <paramref name="TermsUrl"/> and refuses when the page no longer
/// contains it.
/// </param>
/// <param name="CommitSha">
/// For a file in a git repository fetched from a URL pinned to one commit (M08, VRI's <c>tipitaka-xml</c>): that commit
/// (40 lower-case hex digits, contained in <paramref name="Url"/>). The dataset version is then anchored to the commit
/// (<c>CommitSha</c>) instead of a Last-Modified header, which such hosts do not send. Left out otherwise.
/// </param>
public sealed record CuratedPackage(string Url, string FileName, string MediaType, string TermsUrl, string TermsStatement, string? CommitSha = null);

/// <param name="Supersedes">
/// For an evaluation that replaces the recorded one (M10, Bridge run 20261129-001): the recorded evaluation it supersedes,
/// the uses whose assessment it changes and the owner decision that asks for the re-evaluation. Left out otherwise; without
/// it a curated evaluation that differs from the recorded one is refused.
/// </param>
public sealed record CuratedRightsEvaluation(
    RightsClassification Classification,
    string Licence,
    string TermsUrl,
    string TermsVerbatim,
    DateOnly EvaluatedOn,
    string Evaluator,
    string? Notes,
    IReadOnlyDictionary<UsageType, CuratedUsageDecision> Decisions,
    CuratedSupersession? Supersedes = null);

/// <summary>
/// The recorded evaluation a curated evaluation supersedes, named by its evaluation date and evaluator (M10, Bridge run
/// 20261129-001). <paramref name="ChangedUses"/> lists exactly the uses whose assessment differs between the two; an owner
/// authorization decided before the new evaluation is never recorded under it for such a use, because that decision was
/// made on a different assessment. <paramref name="DecisionReference"/> is the owner decision that asks for the
/// re-evaluation; it authorizes no use.
/// </summary>
public sealed record CuratedSupersession(
    DateOnly EvaluatedOn, string Evaluator, IReadOnlyList<UsageType> ChangedUses, string DecisionReference);

public sealed record CuratedUsageDecision(UsageAssessment Assessment, string Reason);

/// <param name="Restates">
/// For a restatement only (M08, Bridge run 20261120-004): the decision time of the earlier entry of the same use that this
/// entry restates with a clearer basis. A restatement never widens a use; it is recorded only while that approval is in force.
/// </param>
public sealed record CuratedAuthorization(
    UsageType Use, AuthorizationBasis Basis, string DecisionReference, DateTimeOffset DecidedAt, DateTimeOffset? Restates = null);

/// <summary>How one work is imported from the source's package.</summary>
/// <param name="BookCode">The book identifier in the source, for example <c>JHN</c>.</param>
/// <param name="SourceBookTitle">
/// The book title the source must give; a mismatch stops the import. Null while it is not established (it is read from
/// the acquired package); such a profile cannot run.
/// </param>
/// <param name="SegmentKeyPrefix">The OSIS-style book name of segment keys, for example <c>John</c> in <c>John.8.12</c>.</param>
/// <param name="Scope">
/// Whether the owner has authorized importing this work from this dataset (M08). The dataset's usage verdicts are still
/// required; this is an additional gate, because an authorization of a dataset's uses is not an authorization to import
/// every work in its package (D-097, D-102).
/// </param>
/// <param name="AdapterVersion">
/// The adapter rule version this profile imports with (M08). Pinned per profile, so a new adapter version never changes
/// what an existing profile imports. Null while the package's structure is not profiled; such a profile cannot run.
/// </param>
/// <param name="ExpectedCoverage">The chapter and verse counts the import must find; null where not yet established.</param>
/// <param name="PublicationKind">
/// The kind of the publication the profile creates when it does not exist yet (M08): left out for a
/// <c>TranslationEdition</c> (text version kind <c>Translation</c>, basis <c>Unknown</c> with
/// <paramref name="TranslationBasisEvidence"/>), as in every profile before the Dhammapada; <c>CanonicalCollectionEdition</c>
/// or <c>CriticalEdition</c> for an original-language edition (text version kind <c>Edition</c>; the translation basis
/// evidence is then not used). Left out of the import configuration when left out here, so existing configurations stay
/// the same.
/// </param>
/// <param name="VerseNumbering">
/// How the source numbers its verses (M08): left out (<c>PerChapter</c>) when every chapter numbers its verses from 1, as
/// the Bible books do; <c>Continuous</c> when the whole work numbers them 1, 2, 3, … across its chapters, as the
/// Dhammapada does, where a segment may also carry a range <c>{first}-{last}</c> when the source numbers one passage with
/// consecutive verses.
/// </param>
/// <param name="Transcription">
/// For a witness transcription (M08, publication kind <c>TranscriptionSet</c>): the witness and the passage of the work
/// the import takes from the source file. Left out for every other profile, and then left out of the import configuration.
/// </param>
public sealed record CuratedImportProfile(
    string Key,
    string AdapterId,
    string? AdapterVersion,
    string BookCode,
    string? SourceBookTitle,
    string WorkKey,
    IReadOnlyList<CuratedTitle> WorkTitles,
    string PublicationKey,
    string PublicationTitle,
    string TranslationBasisEvidence,
    string TextVersionKey,
    string Language,
    string SegmentKeyPrefix,
    CuratedImportScope Scope,
    CuratedCoverage ExpectedCoverage,
    PublicationKind? PublicationKind = null,
    VerseNumbering? VerseNumbering = null,
    CuratedTranscription? Transcription = null);

/// <summary>
/// The witness and the imported passage of a transcription profile (M08). The source file may transcribe much more; only
/// the passage is imported, and both coverages are recorded apart (DOMAIN_MODEL §6.5).
/// </summary>
/// <param name="Passage">
/// The loci imported, as verse ranges of the work's chapters in reading order, for example <c>7.52-53</c> and
/// <c>8.1-12</c>: every locus of the passage is listed, so a locus the source has no line for is known and reported.
/// </param>
/// <param name="PassageBasis">Where the list of loci comes from (the work's reference scheme and the versions checked against it).</param>
public sealed record CuratedTranscription(CuratedWitness Witness, IReadOnlyList<string> Passage, string PassageBasis);

/// <summary>A manuscript witness as the curated record identifies it: identity only, never dates or holdings without a source.</summary>
/// <param name="Siglum">The siglum exactly as the source gives it, for example <c>P66</c>.</param>
/// <param name="SiglumSystem">The siglum system, for example <c>Gregory-Aland</c>.</param>
/// <param name="Designation">A conventional designation, for example <c>Papyrus Bodmer II</c>.</param>
/// <param name="IdentityBasis">Where the siglum and the designation come from.</param>
public sealed record CuratedWitness(string Key, string Siglum, string SiglumSystem, string Designation, string IdentityBasis);

/// <summary>How a source numbers its verses (see <see cref="CuratedImportProfile.VerseNumbering"/>).</summary>
public enum VerseNumbering
{
    /// <summary>Every chapter numbers its verses from 1 (the default when a profile leaves it out).</summary>
    PerChapter = 1,

    /// <summary>The work numbers its verses 1, 2, 3, … across its chapters; a segment may carry a range first-last.</summary>
    Continuous = 2,
}

public enum ImportScopeStatus
{
    /// <summary>The owner authorized importing this work from this dataset; <c>reference</c> names the decision.</summary>
    Authorized = 1,

    /// <summary>Prepared only; <c>reference</c> states the owner decision that is needed. Nothing is imported or parsed.</summary>
    Pending = 2,
}

public sealed record CuratedImportScope(ImportScopeStatus Status, string Reference);

/// <param name="Chapters">The number of chapters (divisions) the source must give, or null when not established.</param>
/// <param name="Verses">The number of verses (segments) the source must give, or null when not established.</param>
/// <param name="VerseNumbers">
/// With <see cref="VerseNumbering.Continuous"/> numbering: the number of verse numbers the segments must cover, 1 to this
/// number without a gap (more than <paramref name="Verses"/> when the source numbers some passages with several verses),
/// or null when not established.
/// </param>
/// <param name="Paragraphs">
/// The number of source paragraph starts the import must keep as markup milestones (adapter versions that keep
/// paragraphs), or null when not established or not kept.
/// </param>
public sealed record CuratedCoverage(int? Chapters, int? Verses, int? Paragraphs = null, int? VerseNumbers = null);

public sealed record CuratedTitle(string Language, string Value, LocalizedTextOrigin Origin);

/// <summary>
/// Reads curated source records. The Infrastructure implementation reads version-controlled JSON files. The first
/// lookup loads every record; when they cannot be used, lookups throw <see cref="CuratedSourceRecordsException"/>.
/// </summary>
public interface ICuratedSourceCatalog
{
    CuratedSource? Find(string sourceKey);

    (CuratedSource Source, CuratedImportProfile Profile)? FindImportProfile(string profileKey);
}
