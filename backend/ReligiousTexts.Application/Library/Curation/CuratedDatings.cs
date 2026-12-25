using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled dating record (M07-E, <c>Curation/Library/datings.json</c>): dating hypotheses of existing works,
/// each with its date claim and citations of recorded bibliographic references. Records are data files, never migrations
/// (PERSISTENCE_DESIGN §6.2). Every value is written exactly as the evidence gives it; nothing is inferred.
/// </summary>
public sealed record CuratedDatings(IReadOnlyList<CuratedDatingHypothesis> Hypotheses);

/// <summary>One dating hypothesis. See <c>DatingHypothesis</c> and <c>DateClaim</c> for the meaning of each value.</summary>
/// <param name="Key">Stable key, unique among dating hypotheses.</param>
/// <param name="Work">The key of an existing work.</param>
/// <param name="EventType"><c>Composition</c> or <c>TextualFormation</c> (the events a work may date).</param>
/// <param name="ClaimType"><c>Traditional</c>, <c>Scholarly</c>, <c>Catalogue</c> or <c>Bibliographic</c>.</param>
/// <param name="Basis">A <c>DatingBasis</c> name, such as <c>InternalEvidence</c> or <c>Other</c>.</param>
/// <param name="Status"><c>Unassessed</c> unless <paramref name="StatusCitations"/> support <c>WidelyHeld</c>, <c>MinorityView</c> or <c>Disputed</c>.</param>
/// <param name="Verification">The claim's own verification (<c>V</c>, <c>VA</c> or <c>RS</c>), not that of the cited references.</param>
/// <param name="Citations">The citations that state the date, in order; at least one. Every cited reference must be recorded.</param>
/// <param name="StatusCitations">The citations that support the status, in order; left out or empty when unassessed.</param>
public sealed record CuratedDatingHypothesis(
    string Key,
    string Work,
    string EventType,
    CuratedHistoricalDate Date,
    string ClaimType,
    string Basis,
    string Status,
    CuratedVerification Verification,
    IReadOnlyList<CuratedCitation> Citations,
    string DecisionReference,
    IReadOnlyList<CuratedCitation>? StatusCitations = null);

/// <summary>
/// A historical date as written in the curated file. Years are written with their era, <c>100 BCE</c> or <c>90 CE</c>
/// (there is no year 0); they are stored as astronomical years. A bound that the kind does not have is left out.
/// </summary>
/// <param name="Kind"><c>Point</c>, <c>Range</c>, <c>TerminusPostQuem</c>, <c>TerminusAnteQuem</c> or <c>Unknown</c>.</param>
/// <param name="SourceExpression">The date exactly as the source expresses it.</param>
/// <param name="Circa">Whether the source qualifies the date as approximate; always written.</param>
/// <param name="Earliest">The earliest year, such as <c>90 CE</c>; for a point, range or terminus post quem.</param>
/// <param name="Latest">The latest year; for a point, range or terminus ante quem.</param>
/// <param name="Precision"><c>Year</c>, <c>Decade</c>, <c>Century</c> or <c>Millennium</c>; left out for an unknown date.</param>
public sealed record CuratedHistoricalDate(
    string Kind,
    string SourceExpression,
    bool Circa,
    string? Earliest = null,
    string? Latest = null,
    string? Precision = null);

/// <summary>
/// Reads the curated dating record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/> with a controlled message.
/// </summary>
public interface ICuratedDatingsSource
{
    CuratedDatings Load();
}
