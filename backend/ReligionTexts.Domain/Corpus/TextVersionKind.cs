namespace ReligionTexts.Domain.Corpus;

/// <summary>The kind of a text version (DOMAIN_MODEL §6.2).</summary>
/// <remarks>
/// <i>Transcription</i> (which requires exactly one witness) is added together with that rule (I-05).
/// </remarks>
public enum TextVersionKind
{
    Edition = 1,

    /// <summary>A translation: a text version of a translation edition, whose basis the publication states.</summary>
    Translation = 2,
}
