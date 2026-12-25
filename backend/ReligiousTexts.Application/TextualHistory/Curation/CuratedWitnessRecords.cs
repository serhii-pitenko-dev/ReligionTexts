using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Application.TextualHistory.Curation;

/// <summary>
/// The version-controlled record of manuscript facts (M08, Bridge run 20261120-004; <c>Curation/Library/witnesses.json</c>):
/// where each recorded witness, or each part of it, is held, and the dated claims of when it was produced, each with
/// citations of recorded bibliographic references. The witnesses themselves are recorded by their transcription imports;
/// this file never creates one. Records are data files, never migrations (PERSISTENCE_DESIGN §6.2). Every value is written
/// exactly as its cited source gives it; what no cited source gives is left out (unknown), never inferred.
/// </summary>
/// <param name="DecisionReference">The decision that authorizes the records of this file, applied to each.</param>
public sealed record CuratedWitnessRecords(
    string DecisionReference,
    IReadOnlyList<CuratedWitnessHolding> Holdings,
    IReadOnlyList<CuratedWitnessDateClaim> DateClaims);

/// <summary>One holding. See <c>WitnessHolding</c> for the meaning of each value.</summary>
/// <param name="Key">Stable key, unique among holdings.</param>
/// <param name="Witness">The key of a recorded witness, such as <c>ga-01</c>.</param>
/// <param name="Extent"><c>Whole</c>, <c>Part</c> or <c>Fragment</c>, as the cited source says.</param>
/// <param name="Shelfmark">The shelfmark exactly as cited, or left out when the cited source gives none.</param>
/// <param name="Contents">What the part contains or how large it is, verbatim from the cited source, or left out.</param>
/// <param name="Verification">The record's own verification (<c>V</c>, <c>VA</c> or <c>RS</c>), not that of the cited references.</param>
/// <param name="Citations">The citations that state the holding, in order; at least one.</param>
public sealed record CuratedWitnessHolding(
    string Key,
    string Witness,
    string Extent,
    string Institution,
    string Place,
    CuratedVerification Verification,
    IReadOnlyList<CuratedCitation> Citations,
    string? Shelfmark = null,
    string? Contents = null);

/// <summary>One witness date claim (event <c>WitnessProduction</c>, written implicitly). See <c>WitnessDateClaim</c> and <c>DateClaim</c>.</summary>
/// <param name="Key">Stable key, unique among witness date claims.</param>
/// <param name="Witness">The key of a recorded witness.</param>
/// <param name="Date">The date in the format of the dating record (<see cref="CuratedHistoricalDate"/>).</param>
/// <param name="ClaimType"><c>Traditional</c>, <c>Scholarly</c>, <c>Catalogue</c> or <c>Bibliographic</c>.</param>
/// <param name="Basis">A <c>DatingBasis</c> name, such as <c>CatalogueStatement</c> or <c>Palaeographic</c>.</param>
/// <param name="Status"><c>Unassessed</c> unless <paramref name="StatusCitations"/> support another status.</param>
/// <param name="Verification">The claim's own verification, not that of the cited references.</param>
/// <param name="Citations">The citations that state the date, in order; at least one.</param>
/// <param name="StatusCitations">The citations that support the status, in order; left out or empty when unassessed.</param>
public sealed record CuratedWitnessDateClaim(
    string Key,
    string Witness,
    CuratedHistoricalDate Date,
    string ClaimType,
    string Basis,
    string Status,
    CuratedVerification Verification,
    IReadOnlyList<CuratedCitation> Citations,
    IReadOnlyList<CuratedCitation>? StatusCitations = null);

/// <summary>
/// Reads the curated witness record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/> with a controlled message.
/// </summary>
public interface ICuratedWitnessRecordsSource
{
    CuratedWitnessRecords Load();
}
