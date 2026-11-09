using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Sources;

namespace ReligionTexts.Application.Sources.Curation;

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
public sealed record CuratedPackage(string Url, string FileName, string MediaType, string TermsUrl, string TermsStatement);

public sealed record CuratedRightsEvaluation(
    RightsClassification Classification,
    string Licence,
    string TermsUrl,
    string TermsVerbatim,
    DateOnly EvaluatedOn,
    string Evaluator,
    string? Notes,
    IReadOnlyDictionary<UsageType, CuratedUsageDecision> Decisions);

public sealed record CuratedUsageDecision(UsageAssessment Assessment, string Reason);

public sealed record CuratedAuthorization(
    UsageType Use, AuthorizationBasis Basis, string DecisionReference, DateTimeOffset DecidedAt);

/// <summary>How one work is imported from the source's package.</summary>
/// <param name="BookCode">The book identifier in the source, for example <c>JHN</c>.</param>
/// <param name="SourceBookTitle">The book title the source must give; a mismatch stops the import.</param>
/// <param name="SegmentKeyPrefix">The OSIS-style book name of segment keys, for example <c>John</c> in <c>John.8.12</c>.</param>
public sealed record CuratedImportProfile(
    string Key,
    string AdapterId,
    string BookCode,
    string SourceBookTitle,
    string WorkKey,
    IReadOnlyList<CuratedTitle> WorkTitles,
    string PublicationKey,
    string PublicationTitle,
    string TranslationBasisEvidence,
    string TextVersionKey,
    string Language,
    string SegmentKeyPrefix);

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
