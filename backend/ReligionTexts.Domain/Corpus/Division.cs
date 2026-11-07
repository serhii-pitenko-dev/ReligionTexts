using ReligionTexts.Domain.Common;

namespace ReligionTexts.Domain.Corpus;

/// <summary>
/// A structural division of a revision's content, such as a chapter (DOMAIN_MODEL §5.4, TEXT_STORAGE_STRATEGY §4.1).
/// The first vertical slice has one level of divisions, addressed by their ordinal.
/// </summary>
/// <remarks>
/// <para>
/// Content is immutable: a division is created while its revision is being imported and has no methods that change it.
/// Level, parent, path and segment range (PERSISTENCE_DESIGN §7.3) are added when nested divisions are needed.
/// </para>
/// <para>
/// <see cref="Id"/> is a database-generated <c>bigint</c>. It is 0 for a new division and is assigned when the
/// division is saved (step 4). Nothing here needs it before then.
/// </para>
/// </remarks>
public sealed class Division
{
    // EF Core materializes through this constructor (step 4); Create sets every property.
    private Division()
    {
    }

    public long Id { get; private set; }

    public Guid RevisionId { get; private set; }

    /// <summary>
    /// The position of the division in its revision, from 1. The publication workflow checks that ordinals are unique
    /// within the revision (step 5).
    /// </summary>
    public int Ordinal { get; private set; }

    /// <summary>The display label as given, for example a chapter number, or null when there is none.</summary>
    public string? Label { get; private set; }

    /// <summary>Creates a division of <paramref name="revision"/>, which must still be importing.</summary>
    public static Division Create(TextVersionRevision revision, int ordinal, string? label)
    {
        ArgumentNullException.ThrowIfNull(revision);
        revision.EnsureImporting();

        return new Division
        {
            RevisionId = revision.Id,
            Ordinal = Guard.Positive(ordinal, "A division ordinal"),
            Label = Guard.NullOrNotBlank(label, "A division label"),
        };
    }
}
