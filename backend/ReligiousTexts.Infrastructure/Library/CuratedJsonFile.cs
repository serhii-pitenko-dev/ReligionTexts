using System.Text.Json;
using System.Text.Json.Serialization;
using ReligiousTexts.Application.Corpus.Curation;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.TextualHistory.Curation;

namespace ReligiousTexts.Infrastructure.Library;

/// <summary>
/// Reads one version-controlled curated catalogue file strictly, as <see cref="JsonCuratedCatalogueSource"/> does: unknown
/// properties and missing or null required values fail instead of being defaulted. Messages name the file by its role and
/// give the category of the failure and, for JSON, the line and byte position; they never quote the parser's message.
/// Only the format is checked here; the commands check the content through the domain.
/// </summary>
internal static class CuratedJsonFile
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public static T Load<T>(string path, string what)
        where T : class =>
        Load<T>(path, what, (message, inner) => new CuratedCatalogueRecordsException(message, inner));

    /// <summary>
    /// The same strict reading for a record outside the catalogue (the bibliography record of M07-D), which reports its
    /// failures with its own area's exception type, built by <paramref name="failure"/> from the controlled message and
    /// the original exception (null when there is none).
    /// </summary>
    public static T Load<T>(string path, string what, Func<string, Exception?, Exception> failure)
        where T : class
    {
        byte[] content;
        try
        {
            content = File.ReadAllBytes(path);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            throw failure($"{what} does not exist.", exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw failure($"{what} cannot be read ({exception.GetType().Name}).", exception);
        }

        try
        {
            using var document = JsonDocument.Parse(new MemoryStream(content));
        }
        catch (JsonException exception)
        {
            throw failure($"{what} is not well-formed JSON{Position(exception)}.", exception);
        }

        try
        {
            return JsonSerializer.Deserialize<T>(new MemoryStream(content), Options)
                ?? throw failure($"{what} is empty (JSON null).", null);
        }
        catch (JsonException exception)
        {
            throw failure(
                $"{what} does not match its format: a property is unknown, missing, null or of the wrong type{Position(exception)}.",
                exception);
        }
    }

    // JsonException numbers lines and byte positions from zero; the message numbers them from one.
    private static string Position(JsonException exception) =>
        exception.LineNumber is { } line
            ? $" (line {line + 1}{(exception.BytePositionInLine is { } position ? $", byte {position + 1} in that line" : "")})"
            : "";
}

/// <summary>Reads the curated collections record (<c>Curation/Library/collections.json</c>, M07-B).</summary>
internal sealed class JsonCuratedCollectionsSource(string path) : ICuratedCollectionsSource
{
    public CuratedCollections Load() => CuratedJsonFile.Load<CuratedCollections>(
        path, "The curated collections record (Curation/Library/collections.json, next to the application)");
}

/// <summary>Reads the curated reference-scheme record (<c>Curation/Library/reference-schemes.json</c>, M07-C).</summary>
internal sealed class JsonCuratedReferenceSchemesSource(string path) : ICuratedReferenceSchemesSource
{
    public CuratedReferenceSchemes Load() => CuratedJsonFile.Load<CuratedReferenceSchemes>(
        path, "The curated reference-scheme record (Curation/Library/reference-schemes.json, next to the application)");
}

/// <summary>Reads the curated dating record (<c>Curation/Library/datings.json</c>, M07-E).</summary>
internal sealed class JsonCuratedDatingsSource(string path) : ICuratedDatingsSource
{
    public CuratedDatings Load() => CuratedJsonFile.Load<CuratedDatings>(
        path, "The curated dating record (Curation/Library/datings.json, next to the application)");
}

/// <summary>Reads the curated editorial-text record (<c>Curation/Library/editorial-texts.json</c>, M07-F).</summary>
internal sealed class JsonCuratedEditorialTextsSource(string path) : ICuratedEditorialTextsSource
{
    public CuratedEditorialTexts Load() => CuratedJsonFile.Load<CuratedEditorialTexts>(
        path, "The curated editorial-text record (Curation/Library/editorial-texts.json, next to the application)");
}

/// <summary>Reads the curated manuscript record (<c>Curation/Library/witnesses.json</c>, M08, Bridge run 20261120-004).</summary>
internal sealed class JsonCuratedWitnessRecordsSource(string path) : ICuratedWitnessRecordsSource
{
    public CuratedWitnessRecords Load() => CuratedJsonFile.Load<CuratedWitnessRecords>(
        path, "The curated manuscript record (Curation/Library/witnesses.json, next to the application)");
}

/// <summary>Reads the curated reference-name record (<c>Curation/Library/reference-names.json</c>, M10).</summary>
internal sealed class JsonCuratedReferenceNamesSource(string path) : ICuratedReferenceNamesSource
{
    public CuratedReferenceNames Load() => CuratedJsonFile.Load<CuratedReferenceNames>(
        path, "The curated reference-name record (Curation/Library/reference-names.json, next to the application)");
}

/// <summary>Reads the curated publication date record (<c>Curation/Corpus/publication-dates.json</c>, M07, run 20261115-001).</summary>
internal sealed class JsonCuratedPublicationDatesSource(string path) : ICuratedPublicationDatesSource
{
    public CuratedPublicationDates Load() => CuratedJsonFile.Load<CuratedPublicationDates>(
        path, "The curated publication date record (Curation/Corpus/publication-dates.json, next to the application)");
}
