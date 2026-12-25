// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Sources;

namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>
/// The displayable dating hypotheses of one work (M07-E). Only claims verified in their sources (<c>V</c>) or from an
/// archived copy (<c>VA</c>) are returned; claims reported in secondary sources and not confirmed (<c>RS</c>) are stored
/// but never served as dates (DOMAIN_MODEL §6.10). Several hypotheses for the same event are all returned, side by side;
/// their order (event type, then key) states no preference.
/// </summary>
/// <param name="WorkTitle">The title in the requested UI language, otherwise English, otherwise the first by language tag, with its actual language and origin.</param>
/// <param name="Undated">
/// True when the work has no displayable dating hypothesis. The work is then undated: no year, range or default is
/// inferred, and <paramref name="Hypotheses"/> is empty.
/// </param>
public sealed record WorkDatesDto(string WorkKey, LocalizedValueDto WorkTitle, bool Undated, IReadOnlyList<DatingHypothesisDto> Hypotheses);

/// <summary>
/// One displayable dating hypothesis (M07-E): a dated claim about a work, with its uncertainty, its own verification and
/// the citations that state it. It is one hypothesis among possibly several; it is not the work's date.
/// </summary>
/// <param name="EventType"><c>Composition</c> or <c>TextualFormation</c>. A composition date is never a manuscript date.</param>
/// <param name="ClaimType"><c>Traditional</c>, <c>Scholarly</c>, <c>Catalogue</c> or <c>Bibliographic</c>.</param>
/// <param name="Basis">
/// <c>Palaeographic</c>, <c>Radiocarbon</c>, <c>Colophon</c>, <c>InternalEvidence</c>, <c>CitationByLaterAuthors</c>,
/// <c>CatalogueStatement</c>, <c>TraditionalAccount</c> or <c>Other</c>.
/// </param>
/// <param name="Verification">How this claim was checked; independent of the cited references' own levels.</param>
/// <param name="Citations">The citations that state the date, in their recorded order; at least one.</param>
/// <param name="DecisionReference">The decision that authorized the record.</param>
public sealed record DatingHypothesisDto(
    string Key,
    string WorkKey,
    LocalizedValueDto WorkTitle,
    string EventType,
    HistoricalDateDto Date,
    string ClaimType,
    string Basis,
    DatingStatusDto Status,
    DatingVerificationDto Verification,
    IReadOnlyList<CitationDto> Citations,
    string DecisionReference);

/// <summary>
/// A historical date as the source states it. Years are given both as stored (astronomical: 1 BCE = 0, 100 BCE = −99)
/// and for display (BCE/CE, never year 0). Show no more precision than <paramref name="Precision"/>, and keep
/// <paramref name="SourceExpression"/> next to any rendering.
/// </summary>
/// <param name="Kind">
/// <c>Point</c> (one unit of the precision; both bounds), <c>Range</c> (both bounds), <c>TerminusPostQuem</c> (only
/// <paramref name="Earliest"/>; the end is open), <c>TerminusAnteQuem</c> (only <paramref name="Latest"/>; the start is
/// open) or <c>Unknown</c> (no bound and no precision: the source says the date is not known).
/// </param>
/// <param name="Earliest">The earliest bound, or null when it is open or the date is unknown.</param>
/// <param name="Latest">The latest bound, or null when it is open or the date is unknown.</param>
/// <param name="Precision"><c>Year</c>, <c>Decade</c>, <c>Century</c> or <c>Millennium</c>; null for an unknown date.</param>
/// <param name="Circa">The source qualifies the date as approximate.</param>
/// <param name="SourceExpression">The date exactly as the source expresses it.</param>
public sealed record HistoricalDateDto(
    string Kind, HistoricalYearDto? Earliest, HistoricalYearDto? Latest, string? Precision, bool Circa, string SourceExpression);

/// <summary>One year bound.</summary>
/// <param name="Astronomical">The stored astronomical year (1 BCE = 0, 100 BCE = −99).</param>
/// <param name="Year">The displayed year, 1 or greater.</param>
/// <param name="Era"><c>BCE</c> or <c>CE</c>. Era labels are localized by the UI (TL-02).</param>
public sealed record HistoricalYearDto(int Astronomical, int Year, string Era);

/// <param name="Value">
/// <c>Unassessed</c> (no evidence about the claim's standing is recorded; consensus is not assumed), <c>WidelyHeld</c>,
/// <c>MinorityView</c> or <c>Disputed</c>.
/// </param>
/// <param name="Citations">The citations that support <paramref name="Value"/>, in order; empty when it is unassessed.</param>
public sealed record DatingStatusDto(string Value, IReadOnlyList<CitationDto> Citations);

/// <summary>How a dating hypothesis's claim was checked.</summary>
/// <param name="Level">
/// <c>V</c>: confirmed in the cited source itself, read on <paramref name="CheckedOn"/>. <c>VA</c>: confirmed only from
/// an archived copy. (<c>RS</c> claims are never returned.)
/// </param>
/// <param name="CheckedOn">The date of the check, <c>yyyy-MM-dd</c>.</param>
/// <param name="Basis">What was read to check the claim.</param>
public sealed record DatingVerificationDto(string Level, string CheckedOn, string Basis);
