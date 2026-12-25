namespace ReligiousTexts.Domain.Common;

/// <summary>
/// A localized metadata value, such as a work title in one language, with the origin of that value
/// (DOMAIN_MODEL §5.1). The value is kept exactly as given.
/// </summary>
/// <remarks>
/// Choosing a value for the UI language, and falling back to another language with a visible language marker, is a
/// concern of the read queries (L10N-09), not of this type.
/// </remarks>
public sealed class LocalizedText
{
    public LocalizedText(LanguageTag language, string value, LocalizedTextOrigin origin)
    {
        ArgumentNullException.ThrowIfNull(language);

        Language = language;
        Value = Guard.NotBlank(value, "A localized text value");
        Origin = Guard.Defined(origin, "The localized text origin");
    }

    // EF Core materializes through this constructor (step 4).
    private LocalizedText()
    {
    }

    public LanguageTag Language { get; private set; } = null!;

    public string Value { get; private set; } = null!;

    public LocalizedTextOrigin Origin { get; private set; }
}
