using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A work: the language- and version-independent identity of a text, such as a Gospel or a sutta
/// (DOMAIN_MODEL §5.3, LIB-02). The first vertical slice holds its key and localized titles (M04 blueprint §10).
/// </summary>
public sealed class Work
{
    private readonly List<LocalizedText> _titles = [];

    // EF Core materializes through this constructor (step 4); Create sets every property.
    private Work()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among works. It cannot be changed (I-01).</summary>
    public string Key { get; private set; } = null!;

    /// <summary>
    /// The localized titles: at least one (I-01). Several titles may share a language. Title roles (primary,
    /// original-language, alternate) are not modelled in the slice.
    /// </summary>
    public IReadOnlyList<LocalizedText> Titles => _titles.AsReadOnly();

    public static Work Create(string key, IEnumerable<LocalizedText> titles)
    {
        ArgumentNullException.ThrowIfNull(titles);

        var work = new Work { Id = Guid.CreateVersion7(), Key = Guard.Key(key, "A work key") };
        foreach (var title in titles)
        {
            work._titles.Add(title ?? throw new ArgumentException("A title must not be null.", nameof(titles)));
        }

        return work._titles.Count > 0
            ? work
            : throw new DomainInvariantException($"Work '{work.Key}' needs at least one title.");
    }
}
