using System.Text.Json;
using System.Text.Json.Serialization;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Infrastructure.Sources;

/// <summary>
/// Reads the version-controlled curated source records (<c>*.json</c>, one source per file, the file name being the
/// source key) from a directory. Unknown properties and missing values fail instead of being defaulted.
/// </summary>
internal sealed class JsonCuratedSourceCatalog(string directory) : ICuratedSourceCatalog
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private readonly Lazy<IReadOnlyList<CuratedSource>> _sources = new(() => Load(directory));

    public CuratedSource? Find(string sourceKey) => _sources.Value.SingleOrDefault(s => s.Key == sourceKey);

    public (CuratedSource Source, CuratedImportProfile Profile)? FindImportProfile(string profileKey)
    {
        foreach (var source in _sources.Value)
        {
            var profile = source.Imports.SingleOrDefault(p => p.Key == profileKey);
            if (profile is not null)
            {
                return (source, profile);
            }
        }

        return null;
    }

    // Every failure to load the records is a CuratedSourceRecordsException with a controlled message: the folder, or the
    // record by its number in file-name order, the category of the failure and, for JSON, the line and byte position.
    // Messages never quote file names (a valid file name is the source key), paths, keys, JSON property names or paths,
    // or parser messages, which can repeat parts of the input. The original exception is kept as the inner exception.
    // The rules are unchanged.
    private static IReadOnlyList<CuratedSource> Load(string directory)
    {
        string[] paths;
        try
        {
            paths = Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal).ToArray();
        }
        catch (DirectoryNotFoundException exception)
        {
            throw new CuratedSourceRecordsException("The curated source records folder (Curation, next to the application) does not exist.", exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CuratedSourceRecordsException(
                $"The curated source records folder (Curation, next to the application) cannot be read ({exception.GetType().Name}).", exception);
        }

        var sources = new List<CuratedSource>();
        for (var i = 0; i < paths.Length; i++)
        {
            var record = $"Curated record {i + 1} of {paths.Length} (in file-name order)";
            var source = Read(paths[i], record);
            if (source.Key != Path.GetFileNameWithoutExtension(paths[i]))
            {
                throw new CuratedSourceRecordsException($"{record} defines a source key that differs from its file name; the file name must be the source key.");
            }

            sources.Add(source);
        }

        var duplicate = sources
            .SelectMany((source, index) => source.Imports.Select(profile => (profile.Key, Record: index + 1)))
            .GroupBy(entry => entry.Key)
            .FirstOrDefault(group => group.Count() > 1);
        return duplicate is null
            ? sources
            : throw new CuratedSourceRecordsException(
                $"An import profile key is defined more than once, in curated record(s) {string.Join(", ", duplicate.Select(e => e.Record).Distinct())} " +
                $"of {paths.Length} (in file-name order); each import profile key must be unique.");
    }

    private static CuratedSource Read(string path, string record)
    {
        byte[] content;
        try
        {
            content = File.ReadAllBytes(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CuratedSourceRecordsException($"{record} cannot be read ({exception.GetType().Name}).", exception);
        }

        // Well-formedness first, so that the two categories can be told apart without reading the parser's message.
        // Both parsers read streams, which skip a UTF-8 byte order mark as before.
        try
        {
            using var document = JsonDocument.Parse(new MemoryStream(content));
        }
        catch (JsonException exception)
        {
            throw new CuratedSourceRecordsException($"{record} is not well-formed JSON{Position(exception)}.", exception);
        }

        try
        {
            return JsonSerializer.Deserialize<CuratedSource>(new MemoryStream(content), Options)
                ?? throw new CuratedSourceRecordsException($"{record} is empty (JSON null).");
        }
        catch (JsonException exception)
        {
            throw new CuratedSourceRecordsException(
                $"{record} does not match the curated source record format: a property is unknown, missing, null or of the wrong type{Position(exception)}.",
                exception);
        }
    }

    // JsonException numbers lines and byte positions from zero; the message numbers them from one.
    private static string Position(JsonException exception) =>
        exception.LineNumber is { } line
            ? $" (line {line + 1}{(exception.BytePositionInLine is { } position ? $", byte {position + 1} in that line" : "")})"
            : "";
}
