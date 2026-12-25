using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A religious tradition as a catalogue record (DOMAIN_MODEL §5.3, LIB-01): a stable key and localized names. The first
/// catalogue block (M07-A) records only this identity and its names, from a curated file. It holds no description,
/// branch, community, canon, dating or timeline, and nothing here classifies a tradition.
/// </summary>
public sealed class Tradition
{
    private readonly List<LocalizedText> _names = [];

    // EF Core materializes through this constructor; Create sets every property.
    private Tradition()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among traditions, such as <c>christianity</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The localized names: at least one, and at most one per language, so the name chosen for a language is unambiguous.</summary>
    public IReadOnlyList<LocalizedText> Names => _names.AsReadOnly();

    /// <summary>
    /// The decision that authorized this record, as written in the curated file, for example the owner's approval of a
    /// catalogue block. Required: a tradition record is never created without one.
    /// </summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the tradition (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    public static Tradition Create(string key, IEnumerable<LocalizedText> names, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(names);

        var tradition = new Tradition
        {
            Id = Guid.CreateVersion7(),
            Key = Guard.Key(key, "A tradition key"),
            DecisionReference = Guard.NotBlank(decisionReference, "A tradition's decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a tradition is recorded"),
        };
        foreach (var name in names)
        {
            ArgumentNullException.ThrowIfNull(name, nameof(names));
            if (tradition._names.Any(n => n.Language == name.Language))
            {
                throw new DomainInvariantException(
                    $"Tradition '{tradition.Key}' has more than one name in language '{name.Language}'; at most one is allowed.");
            }

            tradition._names.Add(name);
        }

        return tradition._names.Count > 0
            ? tradition
            : throw new DomainInvariantException($"Tradition '{tradition.Key}' needs at least one name.");
    }
}
