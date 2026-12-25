namespace ReligiousTexts.Application.Sources.Curation;

/// <summary>
/// The version-controlled bibliography record (M07-D, <c>Curation/Sources/bibliography.json</c>): the bibliographic
/// references that the library cites as evidence. It is a file of its own in a subfolder, so the curated source records'
/// folder scan (<c>Curation/*.json</c>) never reads it and recording references never changes an import's compared
/// configuration. Records are data files, never migrations (PERSISTENCE_DESIGN §6.2).
/// </summary>
public sealed record CuratedBibliography(IReadOnlyList<CuratedBibliographicReference> References);

/// <summary>
/// One reference. Every value is recorded exactly as the evidence gives it; an optional value that the evidence does not
/// give is left out (never guessed). See <c>BibliographicReference</c> for the meaning of each value.
/// </summary>
/// <param name="Authors">The authors in their order and recorded form; <c>[]</c> when none is recorded (not "anonymous").</param>
/// <param name="TitleLanguage">The BCP 47 tag of the title's language.</param>
/// <param name="Year">The bibliographic year as printed, such as <c>2011</c>; not a historical dating.</param>
/// <param name="PageStart">The publication's first page inside its container; a cited page belongs to a citation's locator.</param>
/// <param name="Doi">The DOI without a resolver prefix.</param>
/// <param name="Links">Online copies or pages in their order; never fetched by the library.</param>
public sealed record CuratedBibliographicReference(
    string Key,
    IReadOnlyList<string> Authors,
    string Title,
    string TitleLanguage,
    CuratedVerification Verification,
    string DecisionReference,
    string? Container = null,
    string? Volume = null,
    string? Edition = null,
    string? Year = null,
    string? PageStart = null,
    string? PageEnd = null,
    string? Doi = null,
    IReadOnlyList<CuratedLink>? Links = null);

/// <param name="Level">Exactly <c>V</c>, <c>VA</c> or <c>RS</c>, as defined by the M02 research (see <c>VerificationLevel</c>).</param>
/// <param name="CheckedOn">The date of the check, <c>yyyy-MM-dd</c>.</param>
/// <param name="Basis">Where the values come from and how they were checked.</param>
public sealed record CuratedVerification(string Level, string CheckedOn, string Basis);

/// <param name="Label">What the link points to, such as <c>vol. 1</c>, or null.</param>
public sealed record CuratedLink(string Url, string? Label = null);

/// <summary>
/// Reads the curated bibliography record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedSourceRecordsException"/> with a controlled message.
/// </summary>
public interface ICuratedBibliographySource
{
    CuratedBibliography Load();
}
