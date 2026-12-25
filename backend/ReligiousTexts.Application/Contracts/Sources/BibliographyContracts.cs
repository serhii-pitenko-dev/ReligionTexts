// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
namespace ReligiousTexts.Application.Contracts.Sources;

/// <summary>
/// A bibliographic reference (M07-D): secondary scholarship or a catalogue cited as evidence. Every value is the recorded
/// original, never translated or normalized; a value that is not recorded is null (or an empty list). The response is the
/// same in every UI language. A reference grants no access to any text and says nothing about any dataset's rights.
/// </summary>
/// <param name="Authors">The authors in their recorded order and form; empty when no author is recorded (not "anonymous").</param>
/// <param name="TitleLanguage">The BCP 47 tag of <paramref name="Title"/>.</param>
/// <param name="Container">The journal, series or website that contains the publication.</param>
/// <param name="Edition">The edition or version statement as printed.</param>
/// <param name="Year">The bibliographic year as printed. It is not a historical dating of any text.</param>
/// <param name="PageStart">The publication's own first page inside its container; a cited page is part of a citation's locator.</param>
/// <param name="PageEnd">The publication's own last page inside its container.</param>
/// <param name="Doi">The DOI without a resolver prefix.</param>
/// <param name="Links">Online copies or pages, in their recorded order. The library never fetches them.</param>
/// <param name="Verification">How this record's metadata was checked; not the verification of any statement that cites it.</param>
/// <param name="DecisionReference">The decision that authorized the record.</param>
public sealed record BibliographicReferenceDto(
    string Key,
    IReadOnlyList<string> Authors,
    string Title,
    string TitleLanguage,
    string? Container,
    string? Volume,
    string? Edition,
    string? Year,
    string? PageStart,
    string? PageEnd,
    string? Doi,
    IReadOnlyList<BibliographicLinkDto> Links,
    BibliographicVerificationDto Verification,
    string DecisionReference);

/// <param name="Label">What the link points to, such as <c>vol. 1</c>, or null.</param>
public sealed record BibliographicLinkDto(string Url, string? Label);

/// <summary>How a bibliographic reference's metadata was checked.</summary>
/// <param name="Level">
/// <c>V</c>: confirmed in the source itself, read live on <paramref name="CheckedOn"/>. <c>VA</c>: confirmed only from an
/// archived snapshot because the live source was not reachable. <c>RS</c>: reported in search results or secondary
/// sources and not independently confirmed; such a reference is provisional and must not be shown as verified.
/// </param>
/// <param name="CheckedOn">The date of the check, <c>yyyy-MM-dd</c>.</param>
/// <param name="Basis">Where the recorded values come from and how they were checked.</param>
public sealed record BibliographicVerificationDto(string Level, string CheckedOn, string Basis);

/// <summary>
/// A citation of secondary literature, for the records that will carry citations (M07-E onward): the cited reference and
/// the cited place in it. The reference is identified by its key; the locator and the quotation are exactly as recorded.
/// A citation does not make the citing statement verified.
/// </summary>
/// <param name="Locator">The cited place inside the reference, with its unit markers (<c>vol. 1: 90 n. 328</c>, <c>p. 220</c>).</param>
/// <param name="Quotation">A short quotation exactly as recorded, or null.</param>
public sealed record CitationDto(BibliographicReferenceRefDto Reference, string Locator, string? Quotation);

/// <summary>The identifying values of a cited reference; its full record is at <c>/api/bibliography/{key}</c>.</summary>
/// <param name="VerificationLevel"><c>V</c>, <c>VA</c> or <c>RS</c>, of the reference's metadata only (see <see cref="BibliographicVerificationDto"/>).</param>
public sealed record BibliographicReferenceRefDto(
    string Key, IReadOnlyList<string> Authors, string Title, string TitleLanguage, string? Year, string VerificationLevel);
