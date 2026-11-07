namespace ReligionTexts.Domain.Corpus;

/// <summary>The kinds of a publication (DOMAIN_MODEL §5.4).</summary>
/// <remarks>
/// DOMAIN_MODEL §5.4 also lists <i>transcription set</i>. It is added together with its rule (a witness for
/// transcriptions); no path creates it yet.
/// </remarks>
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
}
