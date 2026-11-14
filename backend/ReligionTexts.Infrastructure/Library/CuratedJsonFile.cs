using System.Text.Json;
using System.Text.Json.Serialization;
using ReligionTexts.Application.Library.Curation;

namespace ReligionTexts.Infrastructure.Library;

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
        where T : class
    {
        byte[] content;
        try
        {
            content = File.ReadAllBytes(path);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new CuratedCatalogueRecordsException($"{what} does not exist.", exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CuratedCatalogueRecordsException($"{what} cannot be read ({exception.GetType().Name}).", exception);
        }

        try
        {
            using var document = JsonDocument.Parse(new MemoryStream(content));
        }
        catch (JsonException exception)
        {
            throw new CuratedCatalogueRecordsException($"{what} is not well-formed JSON{Position(exception)}.", exception);
        }

        try
        {
            return JsonSerializer.Deserialize<T>(new MemoryStream(content), Options)
                ?? throw new CuratedCatalogueRecordsException($"{what} is empty (JSON null).");
        }
        catch (JsonException exception)
        {
            throw new CuratedCatalogueRecordsException(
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
