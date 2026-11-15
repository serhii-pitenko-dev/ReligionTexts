using ReligionTexts.Application.Sources.Curation;
using ReligionTexts.Infrastructure.Library;

namespace ReligionTexts.Infrastructure.Sources;

/// <summary>
/// Reads the curated bibliography record (<c>Curation/Sources/bibliography.json</c>, M07-D) with the same strict reader as
/// the catalogue records: unknown properties and missing or null required values fail. Failures are
/// <see cref="CuratedSourceRecordsException"/> with a controlled message.
/// </summary>
internal sealed class JsonCuratedBibliographySource(string path) : ICuratedBibliographySource
{
    public CuratedBibliography Load() => CuratedJsonFile.Load<CuratedBibliography>(
        path,
        "The curated bibliography record (Curation/Sources/bibliography.json, next to the application)",
        (message, inner) => new CuratedSourceRecordsException(message, inner));
}
