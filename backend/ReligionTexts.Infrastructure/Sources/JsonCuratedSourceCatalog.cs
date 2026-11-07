using System.Text.Json;
using System.Text.Json.Serialization;
using ReligionTexts.Application.Sources.Curation;

namespace ReligionTexts.Infrastructure.Sources;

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

    private static IReadOnlyList<CuratedSource> Load(string directory)
    {
        var sources = new List<CuratedSource>();
        foreach (var path in Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal))
        {
            using var stream = File.OpenRead(path);
            var source = JsonSerializer.Deserialize<CuratedSource>(stream, Options)
                ?? throw new InvalidDataException($"{path} is empty.");
            if (source.Key != Path.GetFileNameWithoutExtension(path))
            {
                throw new InvalidDataException($"{path} defines source '{source.Key}'; the file name must be the source key.");
            }

            sources.Add(source);
        }

        var duplicate = sources.SelectMany(s => s.Imports).GroupBy(p => p.Key).FirstOrDefault(g => g.Count() > 1);
        return duplicate is null
            ? sources
            : throw new InvalidDataException($"Import profile '{duplicate.Key}' is defined more than once.");
    }
}
