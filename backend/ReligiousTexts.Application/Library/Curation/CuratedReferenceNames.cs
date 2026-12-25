namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled reference-name record (<c>Curation/Library/reference-names.json</c>, M10): the names and
/// abbreviations that reference search accepts for a work besides its titles and its locus prefix, each with the basis it
/// rests on. Data, never migrations. <c>catalogue reference-names</c> records it.
/// </summary>
public sealed record CuratedReferenceNames(IReadOnlyList<CuratedWorkReferenceNames> Works);

/// <param name="Work">An existing work's key.</param>
/// <param name="DecisionReference">The decision that authorizes recording these names.</param>
public sealed record CuratedWorkReferenceNames(string Work, string DecisionReference, IReadOnlyList<CuratedReferenceName> Names);

/// <param name="Language">The language tag the name belongs to.</param>
/// <param name="Kind">A <c>ReferenceNameKind</c> name: <c>Name</c> or <c>Abbreviation</c>.</param>
/// <param name="Basis">Where the name comes from (a source file and field, or an owner's example). Required.</param>
public sealed record CuratedReferenceName(string Language, string Value, string Kind, string Basis);

/// <summary>Reads the reference-name record; a record that cannot be used throws <see cref="CuratedCatalogueRecordsException"/>.</summary>
public interface ICuratedReferenceNamesSource
{
    CuratedReferenceNames Load();
}
