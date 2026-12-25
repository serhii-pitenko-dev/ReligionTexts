using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// A reference scheme: a citation system that addresses passages of a work, such as New Testament book, chapter and verse
/// or numbered sayings (DOMAIN_MODEL §5.6, M07-C). It has a syntax, which fixes the form of a normalized locus and its
/// order, and named levels from the outermost to the innermost.
/// </summary>
/// <remarks>
/// A scheme is citation metadata only: it does not parse arbitrary references and does not map one versification to
/// another (M10). The levels' localized names are what the UI shows for each level, such as "Chapter".
/// </remarks>
public sealed class ReferenceScheme
{
    private readonly List<ReferenceSchemeLevel> _levels = [];

    // EF Core materializes through this constructor; Create sets every property.
    private ReferenceScheme()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among schemes, such as <c>nt-verse</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The form and the order of a normalized locus in this scheme.</summary>
    public LocusSyntax Syntax { get; private set; }

    /// <summary>The levels from the outermost (depth 1) to the innermost; as many as the syntax has components.</summary>
    public IReadOnlyList<ReferenceSchemeLevel> Levels => _levels.OrderBy(l => l.Depth).ToList().AsReadOnly();

    /// <summary>The decision that authorized this record, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the scheme (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The number of locus components, and so of levels, for each syntax.</summary>
    public static int LevelCount(LocusSyntax syntax) => Guard.Defined(syntax, "A locus syntax") switch
    {
        LocusSyntax.BookChapterVerse => 3,
        LocusSyntax.Number => 1,
        _ => throw new DomainInvariantException($"Locus syntax '{syntax}' has no level count."),
    };

    /// <param name="levels">The levels from the outermost to the innermost: a key and the localized names of each.</param>
    public static ReferenceScheme Create(
        string key,
        LocusSyntax syntax,
        IEnumerable<(string Key, IEnumerable<LocalizedText> Names)> levels,
        string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(levels);
        var scheme = new ReferenceScheme
        {
            Id = Guid.CreateVersion7(),
            Key = Guard.Key(key, "A reference scheme key"),
            Syntax = Guard.Defined(syntax, "A locus syntax"),
            DecisionReference = Guard.NotBlank(decisionReference, "A decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };

        var depth = 0;
        foreach (var (levelKey, names) in levels)
        {
            depth++;
            if (scheme._levels.Any(l => string.Equals(l.Key, levelKey, StringComparison.Ordinal)))
            {
                throw new DomainInvariantException($"Reference scheme '{scheme.Key}' lists the level '{levelKey}' more than once.");
            }

            scheme._levels.Add(ReferenceSchemeLevel.Create(scheme, depth, levelKey, names));
        }

        var expected = LevelCount(scheme.Syntax);
        return depth == expected
            ? scheme
            : throw new DomainInvariantException(
                $"Reference scheme '{scheme.Key}' has {depth} level(s); the syntax {scheme.Syntax} has {expected}.");
    }
}

/// <summary>
/// The form of a normalized locus, which also fixes its order (M07-C). Each value has a fixed number of components, one
/// per level of the scheme.
/// </summary>
public enum LocusSyntax
{
    /// <summary>
    /// <c>{book}.{chapter}.{verse}</c>, such as <c>John.3.16</c>: the book is the work's locus prefix, chapter and verse are
    /// whole numbers from 1. Within one work the order is by chapter, then by verse.
    /// </summary>
    BookChapterVerse = 1,

    /// <summary><c>{number}</c>, such as <c>12</c> for a numbered saying: a whole number from 1, in numeric order.</summary>
    Number = 2,
}

/// <summary>One level of a reference scheme, such as the chapter level, with its localized names.</summary>
public sealed class ReferenceSchemeLevel
{
    private readonly List<LocalizedText> _names = [];

    // EF Core materializes through this constructor; Create sets every property.
    private ReferenceSchemeLevel()
    {
    }

    public Guid Id { get; private set; }

    public Guid SchemeId { get; private set; }

    /// <summary>1 for the outermost level, such as the book.</summary>
    public int Depth { get; private set; }

    /// <summary>The level's key within its scheme, such as <c>chapter</c>.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The localized names: at least one, and at most one per language.</summary>
    public IReadOnlyList<LocalizedText> Names => _names.AsReadOnly();

    internal static ReferenceSchemeLevel Create(ReferenceScheme scheme, int depth, string key, IEnumerable<LocalizedText> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        var level = new ReferenceSchemeLevel
        {
            Id = Guid.CreateVersion7(),
            SchemeId = scheme.Id,
            Depth = Guard.Positive(depth, "A level depth"),
            Key = Guard.Key(key, "A reference scheme level key"),
        };

        foreach (var name in names)
        {
            ArgumentNullException.ThrowIfNull(name);
            if (level._names.Any(n => n.Language == name.Language))
            {
                throw new DomainInvariantException(
                    $"Level '{level.Key}' of reference scheme '{scheme.Key}' has more than one name in language '{name.Language}'; at most one is allowed.");
            }

            level._names.Add(name);
        }

        return level._names.Count > 0
            ? level
            : throw new DomainInvariantException($"Level '{level.Key}' of reference scheme '{scheme.Key}' needs at least one name.");
    }
}
