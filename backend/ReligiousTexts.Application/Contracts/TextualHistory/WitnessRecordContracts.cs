// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Contracts.Sources;

namespace ReligiousTexts.Application.Contracts.TextualHistory;

/// <summary>
/// The recorded manuscript witnesses (M08, Bridge run 20261120-004), each with its sourced holdings and production date
/// claims. Facts that no cited source gives are not returned and stay unknown; nothing is inferred.
/// </summary>
public sealed record WitnessRecordsDto(IReadOnlyList<WitnessRecordDto> Witnesses);

/// <summary>
/// One manuscript witness: its identity as its transcription import recorded it, the readable transcriptions of it, where
/// it or its parts are held and when it was produced according to its cited sources.
/// </summary>
/// <param name="IdentityBasis">
/// Where the siglum and designation come from, as recorded when the witness was registered (run 20261121-001: attributed,
/// no longer a bare text). It describes the identity record at that moment only; the current holdings, dates and extant
/// coverage are the fields below.
/// </param>
/// <param name="Transcriptions">The keys of readable transcription text versions of this witness; a manuscript is not a translation or an edition.</param>
/// <param name="HoldingsUnknown">True when no displayable holding is recorded: where the witness is held is then unknown, not absent.</param>
/// <param name="Holdings">The holdings in their recorded order, which states no rank.</param>
/// <param name="Undated">True when no displayable date claim is recorded: the witness is then undated, and no date is inferred.</param>
/// <param name="DateClaims">
/// The displayable production date claims (levels <c>V</c> and <c>VA</c>), side by side; their order (key) states no
/// preference. A manuscript's date is never a date of the work it carries.
/// </param>
/// <param name="ExtantCoverage">The manuscript's extant coverage: <c>NotRecorded</c> while no sourced record exists (unknown, not absent).</param>
public sealed record WitnessRecordDto(
    string Key,
    string Siglum,
    string SiglumSystem,
    string Designation,
    WitnessIdentityBasisDto IdentityBasis,
    IReadOnlyList<string> Transcriptions,
    bool HoldingsUnknown,
    IReadOnlyList<WitnessHoldingDto> Holdings,
    bool Undated,
    IReadOnlyList<WitnessDateClaimDto> DateClaims,
    string ExtantCoverage);

/// <summary>
/// The basis of a witness's identity (siglum and designation), verbatim as it was recorded when the witness was registered
/// by its first transcription import (M08, Bridge run 20261121-001). The identity record is immutable, so the text is never
/// updated: whatever it says about other facts (holdings, dates, extant coverage) describes the state at registration
/// only. The current state of those facts is given by the witness's sourced records (<c>HoldingsUnknown</c>,
/// <c>Holdings</c>, <c>Undated</c>, <c>DateClaims</c>, <c>ExtantCoverage</c>), never by this text.
/// </summary>
/// <param name="AsOf">Always <see cref="Registration"/>: the text is the record made when the witness was registered.</param>
/// <param name="Text">The recorded text, verbatim.</param>
public sealed record WitnessIdentityBasisDto(string AsOf, string Text)
{
    public const string Registration = "Registration";
}

/// <summary>Where the witness or one part of it is held, exactly as its cited sources give it.</summary>
/// <param name="Extent"><c>Whole</c> (the whole extant manuscript), <c>Part</c> or <c>Fragment</c>.</param>
/// <param name="Shelfmark">The shelfmark or inventory number, or null when the cited source gives none (unknown).</param>
/// <param name="Contents">What the part contains or how large it is, verbatim from the cited source; it is not extant coverage.</param>
/// <param name="Verification">How this record was checked; independent of the cited references' own levels.</param>
public sealed record WitnessHoldingDto(
    string Key,
    int Position,
    string Extent,
    string Institution,
    string Place,
    string? Shelfmark,
    string? Contents,
    DatingVerificationDto Verification,
    IReadOnlyList<CitationDto> Citations,
    string DecisionReference);

/// <summary>One production date claim of a witness (event <c>WitnessProduction</c>), with its uncertainty and its own verification.</summary>
public sealed record WitnessDateClaimDto(
    string Key,
    string EventType,
    HistoricalDateDto Date,
    string ClaimType,
    string Basis,
    DatingStatusDto Status,
    DatingVerificationDto Verification,
    IReadOnlyList<CitationDto> Citations,
    string DecisionReference);
