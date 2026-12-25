using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// A value read in metadata that the source of a dataset publishes about that dataset, such as a field of its catalogue
/// row (DOMAIN_MODEL §5.1 <c>ProvenanceRef</c>: a dataset, with a locator inside what was read). It is the provenance of a
/// statement that rests on such metadata rather than on a bibliographic reference: for example the year 1876, which the
/// research record HISTORICAL_CHRONOLOGY T-X3 reads in the eBible SWORD module name <c>russyn1876eb</c>. It is a value
/// object stored with the record it supports (M07, Bridge run 20261115-001).
/// </summary>
/// <remarks>
/// <para>
/// It records what was read, where and when, exactly as given. It does not interpret the value, does not make the
/// statement it supports true or verified, and grants or changes no rights. The supported record keeps its own
/// verification level.
/// </para>
/// <para>
/// It is not a <see cref="Citation"/>, which points into a recorded <see cref="BibliographicReference"/>. It is not a
/// <see cref="SourceFile"/> of a dataset version either: the metadata need not belong to an acquired package. When a copy
/// of what was read is kept, <see cref="Sha256"/> identifies that copy.
/// </para>
/// </remarks>
public sealed class SourceMetadataEvidence
{
    /// <summary>The longest recorded value, in Unicode scalar values (as a citation's quotation, M07-D).</summary>
    public const int MaxValueLength = Citation.MaxQuotationLength;

    // EF Core materializes through this constructor; Create sets every property.
    private SourceMetadataEvidence()
    {
    }

    /// <summary>The dataset that the metadata describes. It must exist and cannot be deleted while this value refers to it.</summary>
    public Guid DatasetId { get; private set; }

    /// <summary>Where the metadata is published, an absolute http or https URL exactly as recorded.</summary>
    public string SourceUrl { get; private set; } = null!;

    /// <summary>Where the value is inside what was read, exactly as given, such as <c>row translationId=russyn, column swordName</c>.</summary>
    public string Locator { get; private set; } = null!;

    /// <summary>The value exactly as read, such as <c>russyn1876eb</c>. It is not normalized or interpreted.</summary>
    public string Value { get; private set; } = null!;

    /// <summary>When the copy that was read was retrieved (UTC).</summary>
    public DateTimeOffset RetrievedAt { get; private set; }

    /// <summary>The SHA-256 of the retained copy that was read, or null when no copy is kept.</summary>
    public string? Sha256 { get; private set; }

    /// <summary>The value's place in its owner's list, from 1; 0 until an owner takes it (as <see cref="Citation.Position"/>).</summary>
    public int Position { get; private set; }

    /// <summary>Reads <paramref name="dataset"/>'s metadata; the dataset is passed as a loaded record, so that it always exists.</summary>
    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static SourceMetadataEvidence Create(
        Dataset dataset, string sourceUrl, string locator, string value, DateTimeOffset retrievedAt, string? sha256)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        var description = $"The source metadata evidence of dataset '{dataset.Key}'";
        var validValue = BibliographicReference.Verbatim(value, $"{description}: its value");
        var length = validValue.EnumerateRunes().Count();
        if (length > MaxValueLength)
        {
            throw new DomainInvariantException($"{description} has a value of {length} characters; a value has at most {MaxValueLength}.");
        }

        return new SourceMetadataEvidence
        {
            DatasetId = dataset.Id,
            SourceUrl = Guard.HttpUrl(sourceUrl, $"{description}: its source URL"),
            Locator = BibliographicReference.Verbatim(locator, $"{description}: its locator"),
            Value = validValue,
            RetrievedAt = Guard.Timestamp(retrievedAt, $"{description}: its retrieval time"),
            Sha256 = sha256 is null ? null : Guard.Sha256(sha256, $"{description}: its SHA-256"),
        };
    }

    /// <summary>Copies of the given values with positions 1, 2, 3, … in the given order; owners call this when they take them.</summary>
    internal static List<SourceMetadataEvidence> InOrder(IEnumerable<SourceMetadataEvidence> evidence, string description)
    {
        ArgumentNullException.ThrowIfNull(evidence);

        var placed = new List<SourceMetadataEvidence>();
        foreach (var item in evidence)
        {
            if (item is null)
            {
                throw new DomainInvariantException($"{description} contains a null value.");
            }

            if (placed.Any(p => p.DatasetId == item.DatasetId && string.Equals(p.SourceUrl, item.SourceUrl, StringComparison.Ordinal)
                                && string.Equals(p.Locator, item.Locator, StringComparison.Ordinal)))
            {
                throw new DomainInvariantException($"{description} lists the same dataset, source URL and locator more than once.");
            }

            placed.Add(new SourceMetadataEvidence
            {
                DatasetId = item.DatasetId,
                SourceUrl = item.SourceUrl,
                Locator = item.Locator,
                Value = item.Value,
                RetrievedAt = item.RetrievedAt,
                Sha256 = item.Sha256,
                Position = placed.Count + 1,
            });
        }

        return placed;
    }

    /// <summary>Same dataset, URL, locator, value (ordinal, no normalization), retrieval time, digest and position.</summary>
    public bool SameAs(SourceMetadataEvidence other) =>
        other is not null && DatasetId == other.DatasetId && Position == other.Position && RetrievedAt == other.RetrievedAt
        && string.Equals(SourceUrl, other.SourceUrl, StringComparison.Ordinal)
        && string.Equals(Locator, other.Locator, StringComparison.Ordinal)
        && string.Equals(Value, other.Value, StringComparison.Ordinal)
        && string.Equals(Sha256, other.Sha256, StringComparison.Ordinal);
}
