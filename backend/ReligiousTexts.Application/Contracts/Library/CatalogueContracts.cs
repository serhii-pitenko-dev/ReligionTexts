// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Contracts.Library;

/// <summary>A tradition as listed by the catalogue (M07-A).</summary>
/// <param name="Name">
/// The name in the requested UI language when one exists, otherwise English, otherwise the first by language tag, with its
/// actual language and origin (<c>Editorial</c>: written by the project).
/// </param>
public sealed record TraditionSummaryDto(string Key, LocalizedValueDto Name);

/// <summary>One tradition with the works the catalogue lists under it that have at least one readable text version.</summary>
/// <param name="DecisionReference">The decision that authorized the tradition record.</param>
/// <param name="Works">Ordered by work key. Empty when no associated work is readable in this copy.</param>
public sealed record TraditionDetailsDto(
    string Key, LocalizedValueDto Name, string DecisionReference, IReadOnlyList<TraditionWorkDto> Works);

/// <summary>A work listed under a tradition, with its readable text versions (by language tag, then key).</summary>
/// <param name="Title">The work title chosen as in the text-version catalogue, with its actual language and origin.</param>
public sealed record TraditionWorkDto(
    string WorkKey, LocalizedValueDto Title, CatalogueAssociationDto Association, IReadOnlyList<TextVersionSummaryDto> Versions);

/// <summary>Who made a work–tradition association and which decision authorized it.</summary>
/// <param name="Origin"><c>Editorial</c>: made by the project. No role or canonical status is recorded.</param>
public sealed record CatalogueAssociationDto(string Origin, string DecisionReference);

/// <summary>A work with at least one readable text version (M07-A).</summary>
/// <param name="Traditions">Every tradition the catalogue lists the work under, ordered by key; empty when there is none.</param>
/// <param name="Versions">Only the readable text versions, by language tag, then key.</param>
/// <param name="Collections">
/// Every collection the work is a direct member of, ordered by key; empty when there is none (M07-B). Added after M07-A:
/// clients that ignore it keep working.
/// </param>
/// <param name="CanonicalScheme">
/// The reference scheme in which the work's passages are cited, or null when none is recorded (M07-C). Added after M07-B.
/// </param>
public sealed record WorkDetailsDto(
    string Key,
    LocalizedValueDto Title,
    IReadOnlyList<WorkTraditionDto> Traditions,
    IReadOnlyList<TextVersionSummaryDto> Versions,
    IReadOnlyList<WorkCollectionDto> Collections,
    WorkCanonicalSchemeDto? CanonicalScheme);

/// <summary>A tradition a work is listed under.</summary>
public sealed record WorkTraditionDto(string Key, LocalizedValueDto Name, CatalogueAssociationDto Association);
