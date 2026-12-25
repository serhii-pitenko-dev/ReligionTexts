namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled reference-scheme record (<c>Curation/Library/reference-schemes.json</c>, M07-C): the schemes
/// with their levels, the canonical scheme of each work, and the locator derivations to run. Data, never migrations.
/// <c>catalogue schemes</c> records the schemes and the works' schemes; <c>catalogue locators</c> derives and records the
/// locators. Every record in this file is written by the project, so the commands record it as editorial.
/// </summary>
public sealed record CuratedReferenceSchemes(
    IReadOnlyList<CuratedReferenceScheme> Schemes,
    IReadOnlyList<CuratedWorkScheme> WorkSchemes,
    IReadOnlyList<CuratedLocatorMapping> LocatorMappings);

/// <param name="Syntax">A <c>LocusSyntax</c> name: <c>BookChapterVerse</c> or <c>Number</c>.</param>
/// <param name="Levels">From the outermost to the innermost, one per locus component of the syntax.</param>
public sealed record CuratedReferenceScheme(string Key, string Syntax, IReadOnlyList<CuratedSchemeLevel> Levels, string DecisionReference);

public sealed record CuratedSchemeLevel(string Key, IReadOnlyList<CuratedName> Names);

/// <param name="LocusPrefix">The book component of the work's loci in a <c>BookChapterVerse</c> scheme; left out otherwise.</param>
public sealed record CuratedWorkScheme(string Work, string Scheme, string DecisionReference, string? LocusPrefix = null);

/// <summary>Derive the locators of a text version's current published revision in a scheme.</summary>
/// <param name="Method">A <c>LocatorMethod</c> name, such as <c>UsfxBcv</c>.</param>
/// <param name="MethodVersion">The rule version of the method, such as 1.</param>
/// <param name="SourceBookCode">
/// The book code every source locator must have, such as <c>JHN</c>: required by <c>UsfxBcv</c>; left out for
/// <c>VerseNumber</c>, whose rule reads the segment labels.
/// </param>
public sealed record CuratedLocatorMapping(
    string TextVersion, string Scheme, string Method, int MethodVersion, string DecisionReference, string? SourceBookCode = null);

/// <summary>
/// Reads the reference-scheme record. When it cannot be used, <see cref="Load"/> throws
/// <see cref="CuratedCatalogueRecordsException"/>.
/// </summary>
public interface ICuratedReferenceSchemesSource
{
    CuratedReferenceSchemes Load();
}
