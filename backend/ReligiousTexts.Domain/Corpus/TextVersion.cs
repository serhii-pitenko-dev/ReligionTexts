using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Domain.Corpus;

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

    /// <summary>The manuscript witness a transcription transcribes (I-05): set for every transcription, null otherwise.</summary>
    public Guid? WitnessId { get; private set; }

    /// <summary>Creates an edition: the text of <paramref name="work"/> in <paramref name="publication"/>, an edition.</summary>
    public static TextVersion CreateEdition(string key, Work work, Publication publication, LanguageTag language)
    {
        ArgumentNullException.ThrowIfNull(publication);

        return publication.Kind is PublicationKind.TranslationEdition or PublicationKind.TranscriptionSet
            ? throw new DomainInvariantException(
                $"Publication '{publication.Key}' is a {publication.Kind}; its text versions are not editions.")
            : Create(key, work, publication, language, TextVersionKind.Edition);
    }

    /// <summary>
    /// Creates a transcription: the text of <paramref name="work"/> in one manuscript <paramref name="witness"/>, as the
    /// transcription set <paramref name="publication"/> transcribes it (M08, I-05: exactly one witness).
    /// </summary>
    public static TextVersion CreateTranscription(string key, Work work, Publication publication, LanguageTag language, TextualHistory.Witness witness)
    {
        ArgumentNullException.ThrowIfNull(publication);
        ArgumentNullException.ThrowIfNull(witness);

        if (publication.Kind != PublicationKind.TranscriptionSet)
        {
            throw new DomainInvariantException($"Publication '{publication.Key}' is not a transcription set; a transcription needs one.");
        }

        var version = Create(key, work, publication, language, TextVersionKind.Transcription);
        version.WitnessId = witness.Id;
        return version;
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
    /// published, also under concurrent requests, is guaranteed by the database (step 4). A text version that already has
    /// a published revision changes it only through <see cref="Supersede"/>, with an owner decision.
    /// </remarks>
    /// <param name="revision">A validated revision of this text version.</param>
    /// <param name="publishedAt">When the revision is published; stored in UTC.</param>
    public void Publish(TextVersionRevision revision, DateTimeOffset publishedAt)
    {
        EnsureOwn(revision);

        if (CurrentRevisionId is not null)
        {
            throw new DomainInvariantException(
                $"Text version '{Key}' already has a published revision; replacing it needs an owner decision (Supersede).");
        }

        revision.MarkPublished(publishedAt);
        CurrentRevisionId = revision.Id;
    }

    // The revision withdrawn by WithdrawForReplacement, until PublishReplacement publishes its successor. Not stored.
    private Guid? _withdrawnRevisionId;

    /// <summary>
    /// Step 1 of replacing the published revision by an explicit owner decision (M08): the current revision becomes
    /// superseded (its content is kept) and the text version has no current revision. The caller saves this, then calls
    /// <see cref="PublishReplacement"/> and saves again, in one transaction: at commit the database requires a published
    /// current revision again, and at most one revision is published at any moment, row by row.
    /// </summary>
    public void WithdrawForReplacement(TextVersionRevision current, DateTimeOffset at)
    {
        EnsureOwn(current);

        if (CurrentRevisionId != current.Id)
        {
            throw new DomainInvariantException($"Revision {current.Id} is not the current revision of '{Key}'.");
        }

        current.MarkSuperseded(at);
        CurrentRevisionId = null;
        _withdrawnRevisionId = current.Id;
    }

    /// <summary>Step 2: publishes the validated replacement, recording the revision it replaces and the owner decision.</summary>
    public void PublishReplacement(TextVersionRevision replacement, DateTimeOffset at, string decision)
    {
        EnsureOwn(replacement);

        if (CurrentRevisionId is not null || _withdrawnRevisionId is not { } withdrawn)
        {
            throw new DomainInvariantException($"Text version '{Key}' has no withdrawn revision to replace (WithdrawForReplacement first).");
        }

        replacement.MarkPublished(at, withdrawn, decision);
        CurrentRevisionId = replacement.Id;
        _withdrawnRevisionId = null;
    }

    private void EnsureOwn(TextVersionRevision revision)
    {
        ArgumentNullException.ThrowIfNull(revision);

        if (revision.TextVersionId != Id)
        {
            throw new DomainInvariantException(
                $"Revision {revision.Id} belongs to another text version, not to '{Key}'.");
        }
    }
}
