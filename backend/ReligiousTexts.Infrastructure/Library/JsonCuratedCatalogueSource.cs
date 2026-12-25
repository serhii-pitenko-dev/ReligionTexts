using System.Text.Json;
using System.Text.Json.Serialization;
using ReligiousTexts.Application.Library.Curation;

namespace ReligiousTexts.Infrastructure.Library;

/// <summary>
/// Reads the version-controlled catalogue record (<c>Curation/Library/catalogue.json</c>). Unknown properties and missing
/// or null values fail instead of being defaulted, as in the curated source records. Messages name the file by its role
/// and give the category of the failure and, for JSON, the line and byte position; they never quote the parser's message.
/// </summary>
/// <remarks>
/// Only the format is checked here. The commands check the content (keys, language tags, duplicates) through the domain.
/// </remarks>
internal sealed class JsonCuratedCatalogueSource(string path) : ICuratedCatalogueSource
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private const string What = "The curated catalogue record (Curation/Library/catalogue.json, next to the application)";

    public CuratedCatalogue Load()
    {
        byte[] content;
        try
        {
            content = File.ReadAllBytes(path);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new CuratedCatalogueRecordsException($"{What} does not exist.", exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CuratedCatalogueRecordsException($"{What} cannot be read ({exception.GetType().Name}).", exception);
        }

        try
        {
            using var document = JsonDocument.Parse(new MemoryStream(content));
        }
        catch (JsonException exception)
        {
            throw new CuratedCatalogueRecordsException($"{What} is not well-formed JSON{Position(exception)}.", exception);
        }

        try
        {
            return JsonSerializer.Deserialize<CuratedCatalogue>(new MemoryStream(content), Options)
                ?? throw new CuratedCatalogueRecordsException($"{What} is empty (JSON null).");
        }
        catch (JsonException exception)
        {
            throw new CuratedCatalogueRecordsException(
                $"{What} does not match its format: a property is unknown, missing, null or of the wrong type{Position(exception)}.",
                exception);
        }
    }

    // JsonException numbers lines and byte positions from zero; the message numbers them from one.
    private static string Position(JsonException exception) =>
        exception.LineNumber is { } line
            ? $" (line {line + 1}{(exception.BytePositionInLine is { } position ? $", byte {position + 1} in that line" : "")})"
            : "";
}
