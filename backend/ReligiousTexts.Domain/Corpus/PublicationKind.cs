namespace ReligiousTexts.Domain.Corpus;

/// <summary>The kinds of a publication (DOMAIN_MODEL §5.4).</summary>
public enum PublicationKind
{
    CriticalEdition = 1,
    TextformEdition = 2,
    CanonicalCollectionEdition = 3,
    DiplomaticEdition = 4,

    /// <summary>
    /// A published translation, for example an eBible translation package. It always states a
    /// <see cref="Corpus.TranslationBasis"/>, which may be explicitly unknown (DOMAIN_MODEL §6.2, §6.3).
    /// Created only by <see cref="Publication.CreateTranslationEdition"/>.
    /// </summary>
    TranslationEdition = 5,

    /// <summary>
    /// A set of digital transcriptions of manuscript witnesses published by one transcriber or project, for example the
    /// CNTR electronic transcriptions (M08). Its text versions are transcriptions, each linked to one witness.
    /// </summary>
    TranscriptionSet = 6,
}
