using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// A citation of secondary literature: a recorded <see cref="BibliographicReference"/>, the place cited inside it, and
/// optionally a short quotation (DOMAIN_MODEL §5.1). It is a value object: it belongs to the record that cites it and is
/// stored with that record's other values, never on its own (PERSISTENCE_DESIGN §2, §7: <c>dating_citation</c>,
/// <c>editorial_citation</c> and the other owners' citation tables).
/// </summary>
/// <remarks>
/// <para>
/// It is not the corpus citation of DOMAIN_GLOSSARY "Evidence / Citation", which points to passages of a text version
/// (<c>PassageRange</c>, <c>LocusRange</c>). It points to a place in a scholarly publication or catalogue.
/// </para>
/// <para>
/// <see cref="Locator"/> is the cited place exactly as the citing record gives it, including its unit markers, for
/// example <c>vol. 1: 90 n. 328</c>, <c>p. 220</c> or <c>Table 1.14</c>. It is not parsed or normalized. The publication's
/// own page range is part of the reference, not of the citation.
/// </para>
/// <para>
/// A citation records that a statement cites this place. It does not make the statement true or verified: the citing
/// record keeps its own verification level and status, and the reference's level is about the reference's metadata only.
/// </para>
/// </remarks>
public sealed class Citation
{
    /// <summary>
    /// The longest quotation, in Unicode scalar values. Quotations of scholarship stay short (LICENSING_ASSESSMENT B7);
    /// this bound is an implementation default of M07-D.
    /// </summary>
    public const int MaxQuotationLength = 300;

    // EF Core materializes through this constructor; Create sets every property.
    private Citation()
    {
    }

    /// <summary>The cited reference. It must exist: the database refuses a citation of a missing reference, and a cited reference cannot be deleted.</summary>
    public Guid BibliographicReferenceId { get; private set; }

    /// <summary>The cited place inside the reference, exactly as given.</summary>
    public string Locator { get; private set; } = null!;

    /// <summary>A short quotation exactly as given, or null.</summary>
    public string? Quotation { get; private set; }

    /// <summary>
    /// The citation's place in its owner's list, from 1, stored so that the order survives a reload (M07-E). It is 0 for a
    /// citation that no owner has taken yet: <see cref="Create"/> does not place it, the owner does
    /// (<see cref="InOrder"/>).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// The citations of one owner list, placed in the given order: copies with positions 1, 2, 3, … (the given values are
    /// not changed). Owners in the domain call this when they take their citations.
    /// </summary>
    internal static List<Citation> InOrder(IEnumerable<Citation> citations, string description)
    {
        ArgumentNullException.ThrowIfNull(citations);

        var placed = new List<Citation>();
        foreach (var citation in citations)
        {
            if (citation is null)
            {
                throw new DomainInvariantException($"{description} contains a null citation.");
            }

            placed.Add(new Citation
            {
                BibliographicReferenceId = citation.BibliographicReferenceId,
                Locator = citation.Locator,
                Quotation = citation.Quotation,
                Position = placed.Count + 1,
            });
        }

        return placed;
    }

    /// <summary>Same reference, locator, quotation (ordinal, no normalization) and position.</summary>
    public bool SameAs(Citation other) =>
        other is not null && BibliographicReferenceId == other.BibliographicReferenceId && Position == other.Position
        && string.Equals(Locator, other.Locator, StringComparison.Ordinal)
        && string.Equals(Quotation, other.Quotation, StringComparison.Ordinal);

    /// <summary>Cites <paramref name="reference"/>, which is passed as a loaded record, so that a citation always names an existing reference.</summary>
    /// <exception cref="DomainInvariantException">The locator or the quotation breaks a rule of this type.</exception>
    public static Citation Create(BibliographicReference reference, string locator, string? quotation)
    {
        ArgumentNullException.ThrowIfNull(reference);

        var validLocator = BibliographicReference.Verbatim(locator, $"The locator of a citation of '{reference.Key}'");
        if (quotation is not null)
        {
            BibliographicReference.Verbatim(quotation, $"The quotation of a citation of '{reference.Key}'");
            var length = quotation.EnumerateRunes().Count();
            if (length > MaxQuotationLength)
            {
                throw new DomainInvariantException(
                    $"The quotation of a citation of '{reference.Key}' has {length} characters; a quotation has at most {MaxQuotationLength}.");
            }
        }

        return new Citation
        {
            BibliographicReferenceId = reference.Id,
            Locator = validLocator,
            Quotation = quotation,
        };
    }
}
