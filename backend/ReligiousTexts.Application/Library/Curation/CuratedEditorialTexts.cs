using ReligiousTexts.Application.Sources.Citations;

namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled editorial-text record (M07-F, <c>Curation/Library/editorial-texts.json</c>): revisions of the
/// tradition descriptions, each in one language, as drafts or, with review evidence, as reviewed texts. Records are data
/// files, never migrations (PERSISTENCE_DESIGN §6.2). Every value is written exactly as intended; nothing is inferred.
/// The production file holds drafts only until the owner approves a wording (D-051, LIB-19).
/// </summary>
public sealed record CuratedEditorialTexts(IReadOnlyList<CuratedEditorialText> Texts);

/// <summary>One revision of a tradition's description. See <c>EditorialText</c> for the meaning of each value.</summary>
/// <param name="Key">Stable key of this revision, unique among editorial texts.</param>
/// <param name="Tradition">The key of an existing tradition.</param>
/// <param name="Language">A BCP 47 language tag, such as <c>en</c>, <c>uk</c> or <c>ru</c>.</param>
/// <param name="Revision">The revision number, from 1, unique per tradition and language.</param>
/// <param name="Body">The text exactly as written; paragraphs separated by <c>\n</c>.</param>
/// <param name="Basis">What the text rests on besides its citations, for example an approved project decision.</param>
/// <param name="AiAssisted">Whether the text was drafted with AI assistance.</param>
/// <param name="Citations">Citations of recorded bibliographic references for its factual claims, in order; may be empty.</param>
/// <param name="State"><c>Draft</c>, or <c>Reviewed</c> with <paramref name="Review"/>.</param>
/// <param name="CurationReference">The decision that authorizes recording the text; not an approval of its wording.</param>
/// <param name="Review">The review evidence; required for <c>Reviewed</c>, left out for <c>Draft</c>.</param>
public sealed record CuratedEditorialText(
    string Key,
    string Tradition,
    string Language,
    int Revision,
    string Body,
    string Basis,
    bool AiAssisted,
    IReadOnlyList<CuratedCitation> Citations,
    string State,
    string CurationReference,
    CuratedEditorialReview? Review = null);

/// <summary>Who reviewed and approved the wording, when (<c>yyyy-MM-dd</c>), and the reference of the approval decision.</summary>
public sealed record CuratedEditorialReview(string Reviewer, string ReviewedOn, string ApprovalReference);

/// <summary>
/// Reads the curated editorial-text record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/> with a controlled message.
/// </summary>
public interface ICuratedEditorialTextsSource
{
    CuratedEditorialTexts Load();
}
