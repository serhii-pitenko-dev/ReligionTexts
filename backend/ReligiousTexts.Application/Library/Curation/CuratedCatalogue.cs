namespace ReligiousTexts.Application.Library.Curation;

/// <summary>
/// The version-controlled catalogue record (M07-A): the traditions with their names, and the work–tradition associations.
/// It is separate from the curated source records and their import profiles, so recording the catalogue never changes an
/// import's compared configuration. Catalogue records are data files, never migrations (PERSISTENCE_DESIGN §6.2).
/// </summary>
/// <remarks>
/// Every name and association in this file is written by the project, so the commands record them as editorial. The
/// file holds no description, role, canon, dating or bibliography.
/// </remarks>
public sealed record CuratedCatalogue(
    IReadOnlyList<CuratedTradition> Traditions,
    IReadOnlyList<CuratedWorkAssociation> WorkAssociations);

/// <param name="DecisionReference">The decision that authorized the record, such as the owner's approval of a catalogue block.</param>
public sealed record CuratedTradition(string Key, IReadOnlyList<CuratedName> Names, string DecisionReference);

public sealed record CuratedName(string Language, string Value);

/// <summary>Lists an existing work under a tradition. The work is never created by the catalogue.</summary>
public sealed record CuratedWorkAssociation(string WorkKey, string TraditionKey, string DecisionReference);

/// <summary>
/// Reads the curated catalogue record. The Infrastructure implementation reads a version-controlled JSON file. When the
/// record cannot be used, <see cref="Load"/> throws <see cref="CuratedCatalogueRecordsException"/>.
/// </summary>
public interface ICuratedCatalogueSource
{
    CuratedCatalogue Load();
}

/// <summary>The curated catalogue record cannot be read or does not match its format. The message is controlled.</summary>
public sealed class CuratedCatalogueRecordsException(string message, Exception? innerException = null)
    : Exception(message, innerException);
