using System.Text.Json;
using System.Text.Json.Serialization;
using ReligiousTexts.Application.Ingestion.Batch;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Infrastructure.Ingestion;

/// <summary>
/// Reads the version-controlled corpus batch manifest (M08). Unknown properties and missing values fail instead of being
/// defaulted; entry keys must be unique. Failures are <see cref="CuratedSourceRecordsException"/> with controlled messages.
/// </summary>
internal sealed class JsonCuratedBatchManifest(string path) : ICuratedBatchManifest
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private readonly Lazy<CuratedBatch> _batch = new(() => Read(path));

    public CuratedBatch Load() => _batch.Value;

    private static CuratedBatch Read(string path)
    {
        byte[] content;
        try
        {
            content = File.ReadAllBytes(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CuratedSourceRecordsException($"The corpus batch manifest (Curation/Corpus) cannot be read ({exception.GetType().Name}).", exception);
        }

        CuratedBatch batch;
        try
        {
            batch = JsonSerializer.Deserialize<CuratedBatch>(new MemoryStream(content), Options)
                ?? throw new CuratedSourceRecordsException("The corpus batch manifest is empty (JSON null).");
        }
        catch (JsonException exception)
        {
            throw new CuratedSourceRecordsException(
                "The corpus batch manifest does not match its format: a property is unknown, missing, null or of the wrong type" +
                (exception.LineNumber is { } line ? $" (line {line + 1})." : "."),
                exception);
        }

        var duplicate = batch.Entries.GroupBy(e => e.Key, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1);
        return duplicate is null
            ? batch
            : throw new CuratedSourceRecordsException("The corpus batch manifest defines an entry key more than once.");
    }
}
