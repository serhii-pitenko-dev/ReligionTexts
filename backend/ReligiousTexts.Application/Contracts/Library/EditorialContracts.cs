using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Sources;

namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>
/// The approved description of a tradition (M07-F, <c>GET /api/traditions/{key}/description</c>). Only reviewed editorial
/// texts are ever returned; a draft is never part of this response (D-051, LIB-19, I-17).
/// </summary>
/// <param name="TraditionKey">The tradition's key.</param>
/// <param name="TraditionName">The tradition's name for the requested UI language, with its actual language (L10N-09).</param>
/// <param name="Available">Whether a reviewed description exists in any language. When false, <paramref name="Description"/> is null.</param>
/// <param name="Description">The chosen reviewed description, or null.</param>
public sealed record TraditionDescriptionDto(
    string TraditionKey,
    LocalizedValueDto TraditionName,
    bool Available,
    EditorialTextDto? Description);

/// <summary>
/// One reviewed editorial text. Chosen by language as other localized metadata (L10N-09): the requested language, then
/// English, then the first language by tag; within a language, the highest reviewed revision.
/// </summary>
/// <param name="Key">The key of this revision.</param>
/// <param name="Revision">Its revision number.</param>
/// <param name="Language">The actual language of <paramref name="Body"/>.</param>
/// <param name="IsFallback">True when <paramref name="Language"/> is not the requested language (English when none was requested).</param>
/// <param name="Body">The text exactly as recorded; paragraphs separated by line feeds.</param>
/// <param name="Origin">Always <c>Editorial</c>: project-authored text, never a primary religious text.</param>
/// <param name="AiAssisted">Whether the text was drafted with AI assistance.</param>
/// <param name="Basis">What the text rests on besides its citations.</param>
/// <param name="Review">The review evidence.</param>
/// <param name="Citations">Citations for its factual claims, in their recorded order.</param>
public sealed record EditorialTextDto(
    string Key,
    int Revision,
    string Language,
    bool IsFallback,
    string Body,
    string Origin,
    bool AiAssisted,
    string Basis,
    EditorialReviewDto Review,
    IReadOnlyList<CitationDto> Citations);

/// <param name="State">Always <c>Reviewed</c> in this API.</param>
/// <param name="Reviewer">Who reviewed and approved the wording.</param>
/// <param name="ReviewedOn">The review date, <c>yyyy-MM-dd</c>.</param>
/// <param name="ApprovalReference">The reference of the approval decision.</param>
public sealed record EditorialReviewDto(string State, string Reviewer, string ReviewedOn, string ApprovalReference);
