using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Application.Corpus.Curation;

/// <summary>
/// The version-controlled record of publication date claims (M07, Bridge run 20261115-001;
/// <c>Curation/Corpus/publication-dates.json</c>): dates of existing publications, each with its date claim and its
/// evidence. Records are data files, never migrations (PERSISTENCE_DESIGN §6.2). Every value is written exactly as the
/// evidence gives it; nothing is inferred.
/// </summary>
public sealed record CuratedPublicationDates(IReadOnlyList<CuratedPublicationDateClaim> Claims);

/// <summary>One publication date claim. See <c>PublicationDateClaim</c> and <c>DateClaim</c> for the meaning of each value.</summary>
/// <param name="Key">Stable key, unique among publication date claims.</param>
/// <param name="Publication">The key of an existing publication.</param>
/// <param name="Event"><c>Translation</c> (translation editions only), <c>Publication</c> or <c>Revision</c>. It fixes the claim's event type.</param>
/// <param name="Date">The date in the format of the dating record (<see cref="CuratedHistoricalDate"/>).</param>
/// <param name="ClaimType"><c>Traditional</c>, <c>Scholarly</c>, <c>Catalogue</c> or <c>Bibliographic</c>.</param>
/// <param name="Basis">A <c>DatingBasis</c> name, such as <c>CatalogueStatement</c> or <c>Other</c>.</param>
/// <param name="Status"><c>Unassessed</c> unless <paramref name="StatusCitations"/> support another status.</param>
/// <param name="Verification">The claim's own verification (<c>V</c>, <c>VA</c> or <c>RS</c>), not that of its evidence.</param>
/// <param name="Citations">Citations of recorded bibliographic references that state the date, in order; may be empty.</param>
/// <param name="SourceEvidence">Values read in the source metadata of datasets, in order; may be empty. With <paramref name="Citations"/>, at least one item.</param>
/// <param name="DecisionReference">The decision that authorizes the record.</param>
/// <param name="StatusCitations">The citations that support the status, in order; left out or empty when unassessed.</param>
public sealed record CuratedPublicationDateClaim(
    string Key,
    string Publication,
    string Event,
    CuratedHistoricalDate Date,
    string ClaimType,
    string Basis,
    string Status,
    CuratedVerification Verification,
    IReadOnlyList<CuratedCitation> Citations,
    IReadOnlyList<CuratedSourceMetadata> SourceEvidence,
    string DecisionReference,
    IReadOnlyList<CuratedCitation>? StatusCitations = null);

/// <summary>A value read in a dataset's source metadata (<c>SourceMetadataEvidence</c>).</summary>
/// <param name="Dataset">The key of an existing dataset whose version the publication's text comes from.</param>
/// <param name="SourceUrl">Where the metadata is published.</param>
/// <param name="Locator">Where the value is inside it, exactly as given.</param>
/// <param name="Value">The value exactly as read.</param>
/// <param name="RetrievedAt">When the copy that was read was retrieved, in UTC: <c>yyyy-MM-ddTHH:mm:ssZ</c>.</param>
/// <param name="Sha256">The SHA-256 of the retained copy, or left out when none is kept.</param>
public sealed record CuratedSourceMetadata(
    string Dataset,
    string SourceUrl,
    string Locator,
    string Value,
    string RetrievedAt,
    string? Sha256 = null);

/// <summary>
/// Reads the curated publication date record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/> with a controlled message.
/// </summary>
public interface ICuratedPublicationDatesSource
{
    CuratedPublicationDates Load();
}
