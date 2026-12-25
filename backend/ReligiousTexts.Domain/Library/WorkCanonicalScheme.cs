using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Library;

/// <summary>
/// The reference scheme in which a work's passages are cited (M07-C), such as New Testament verses for the Gospel of
/// John. A work has at most one canonical scheme. It is a separate record, so the work's own row never changes.
/// </summary>
/// <remarks>
/// "Canonical" means the scheme this library uses to address the work's passages; it states nothing about canonical
/// status or religious authority (LIB-04).
/// </remarks>
public sealed class WorkCanonicalScheme
{
    // EF Core materializes through this constructor; Create sets every property.
    private WorkCanonicalScheme()
    {
    }

    /// <summary>The work; also the key of this record, since a work has at most one canonical scheme.</summary>
    public Guid WorkId { get; private set; }

    public Guid SchemeId { get; private set; }

    /// <summary>
    /// The book component of every locus of this work in a <see cref="LocusSyntax.BookChapterVerse"/> scheme, such as
    /// <c>John</c>; null for a scheme without a book component.
    /// </summary>
    public string? LocusPrefix { get; private set; }

    /// <summary>Who made the assignment. Only <see cref="AssociationOrigin.Editorial"/> exists.</summary>
    public AssociationOrigin Origin { get; private set; }

    /// <summary>The decision that authorized the assignment, as written in the curated file. Required.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the assignment (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>Assigns <paramref name="scheme"/> to an existing work, passed as a loaded record.</summary>
    public static WorkCanonicalScheme Create(
        Work work,
        ReferenceScheme scheme,
        string? locusPrefix,
        AssociationOrigin origin,
        string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(scheme);
        if (scheme.Syntax == LocusSyntax.BookChapterVerse)
        {
            // The prefix is one locus component: no separator, no whitespace.
            if (locusPrefix is null || Guard.Key(locusPrefix, "A locus prefix").Contains('.', StringComparison.Ordinal))
            {
                throw new DomainInvariantException(
                    $"Work '{work.Key}' needs a locus prefix without '.' for reference scheme '{scheme.Key}' ({scheme.Syntax}).");
            }
        }
        else if (locusPrefix is not null)
        {
            throw new DomainInvariantException(
                $"Work '{work.Key}' must not have a locus prefix for reference scheme '{scheme.Key}' ({scheme.Syntax}).");
        }

        return new WorkCanonicalScheme
        {
            WorkId = work.Id,
            SchemeId = scheme.Id,
            LocusPrefix = locusPrefix,
            Origin = Guard.Defined(origin, "An association origin"),
            DecisionReference = Guard.NotBlank(decisionReference, "A decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };
    }
}
