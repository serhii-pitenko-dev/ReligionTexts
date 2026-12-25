namespace ReligiousTexts.Domain.Corpus;

/// <summary>The kind of a text version (DOMAIN_MODEL §6.2).</summary>
public enum TextVersionKind
{
    Edition = 1,

    /// <summary>A translation: a text version of a translation edition, whose basis the publication states.</summary>
    Translation = 2,

    /// <summary>
    /// A digital transcription of one manuscript witness (M08, IMP-11): a text version of a transcription set, linked to
    /// exactly one <see cref="TextualHistory.Witness"/> (I-05). Its segments keep the source's transcription markup.
    /// </summary>
    Transcription = 3,
}
