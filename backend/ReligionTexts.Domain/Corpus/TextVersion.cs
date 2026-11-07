using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Library;

namespace ReligionTexts.Domain.Corpus;

/// <summary>
/// A text version: the readable text of one work in one publication and one language (DOMAIN_MODEL §5.4, §6.2).
/// Editions and translations are implemented; the kind always matches the publication's kind.
/// </summary>
/// <remarks>
/// A work may have many text versions in the same language; nothing here restricts that (LIB-21).
/// The current revision changes only through <see cref="Publish"/>.
/// </remarks>
public sealed class TextVersion
{
    // EF Core materializes through this constructor (step 4); the factories set every property.
    private TextVersion()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among text versions. It cannot be changed (I-05).</summary>
    public string Key { get; private set; } = null!;

    public Guid WorkId { get; private set; }

    public Guid PublicationId { get; private set; }

    public TextVersionKind Kind { get; private set; }

    public LanguageTag Language { get; private set; } = null!;

    /// <summary>The published revision, or null while no revision has been published.</summary>
    public Guid? CurrentRevisionId { get; private set; }

    /// <summary>Creates an edition: the text of <paramref name="work"/> in <paramref name="publication"/>, an edition.</summary>
    public static TextVersion CreateEdition(string key, Work work, Publication publication, LanguageTag language)
    {
        ArgumentNullException.ThrowIfNull(publication);

        return publication.Kind == PublicationKind.TranslationEdition
            ? throw new DomainInvariantException(
                $"Publication '{publication.Key}' is a translation edition; its text versions are translations.")
            : Create(key, work, publication, language, TextVersionKind.Edition);
    }

    /// <summary>
    /// Creates a translation: the text of <paramref name="work"/> in <paramref name="publication"/>, which must be a
    /// translation edition and therefore states its translation basis (DOMAIN_MODEL §6.2).
    /// </summary>
    public static TextVersion CreateTranslation(string key, Work work, Publication publication, LanguageTag language)
    {
        ArgumentNullException.ThrowIfNull(publication);

        return publication.Kind != PublicationKind.TranslationEdition || publication.TranslationBasis is null
            ? throw new DomainInvariantException(
                $"Publication '{publication.Key}' is not a translation edition with a stated basis; a translation needs one.")
            : Create(key, work, publication, language, TextVersionKind.Translation);
    }

    private static TextVersion Create(
        string key, Work work, Publication publication, LanguageTag language, TextVersionKind kind)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(language);

        return new TextVersion
        {
            Id = Guid.CreateVersion7(),
            Key = Guard.Key(key, "A text version key"),
            WorkId = work.Id,
            PublicationId = publication.Id,
            Kind = kind,
            Language = language,
        };
    }

    /// <summary>Publishes a validated revision of this text version and makes it the current revision.</summary>
    /// <remarks>
    /// The checks cover this object and the given revision only. That no other revision of the text version is
    /// published, also under concurrent requests, is guaranteed by the database (step 4). Publishing a further
    /// revision, which would supersede the current one, is not implemented in the slice and is rejected.
    /// </remarks>
    /// <param name="revision">A validated revision of this text version.</param>
    /// <param name="publishedAt">When the revision is published; stored in UTC.</param>
    public void Publish(TextVersionRevision revision, DateTimeOffset publishedAt)
    {
        ArgumentNullException.ThrowIfNull(revision);

        if (revision.TextVersionId != Id)
        {
            throw new DomainInvariantException(
                $"Revision {revision.Id} belongs to another text version, not to '{Key}'.");
        }

        if (CurrentRevisionId is not null)
        {
            throw new DomainInvariantException(
                $"Text version '{Key}' already has a published revision. Superseding it is not implemented yet.");
        }

        revision.MarkPublished(publishedAt);
        CurrentRevisionId = revision.Id;
    }
}
