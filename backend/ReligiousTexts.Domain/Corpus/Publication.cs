using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// A publication: the bibliographic object that text versions come from, such as an edition or a translation edition
/// (DOMAIN_MODEL §5.4). It holds its key, kind, title as published and, for a translation edition, the translation
/// basis.
/// </summary>
/// <remarks>
/// A publication, a text version (one work in a publication) and a revision (one acquired state of a text version)
/// are separate records (DOMAIN_MODEL §6.3).
/// </remarks>
public sealed class Publication
{
    // EF Core materializes through this constructor (step 4); Create sets every property.
    private Publication()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among publications. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    public PublicationKind Kind { get; private set; }

    /// <summary>The title exactly as the publication gives it.</summary>
    public string TitleAsPublished { get; private set; } = null!;

    /// <summary>The translation basis. Set exactly when <see cref="Kind"/> is <see cref="PublicationKind.TranslationEdition"/>.</summary>
    public TranslationBasis? TranslationBasis { get; private set; }

    /// <summary>Creates an edition. A translation edition needs a basis: use <see cref="CreateTranslationEdition"/>.</summary>
    public static Publication Create(string key, PublicationKind kind, string titleAsPublished) => new()
    {
        Id = Guid.CreateVersion7(),
        Key = Guard.Key(key, "A publication key"),
        Kind = Guard.Defined(kind, "The publication kind") == PublicationKind.TranslationEdition
            ? throw new DomainInvariantException("A translation edition needs a translation basis; use CreateTranslationEdition.")
            : kind,
        TitleAsPublished = Guard.NotBlank(titleAsPublished, "A publication title"),
    };

    /// <summary>Creates a translation edition with its stated translation basis, which may be explicitly unknown.</summary>
    public static Publication CreateTranslationEdition(string key, string titleAsPublished, TranslationBasis basis)
    {
        ArgumentNullException.ThrowIfNull(basis);

        return new Publication
        {
            Id = Guid.CreateVersion7(),
            Key = Guard.Key(key, "A publication key"),
            Kind = PublicationKind.TranslationEdition,
            TitleAsPublished = Guard.NotBlank(titleAsPublished, "A publication title"),
            TranslationBasis = basis,
        };
    }
}
