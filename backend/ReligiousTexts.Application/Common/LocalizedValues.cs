using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Application.Common;

/// <summary>Chooses one localized metadata value, such as a work title or a tradition name, for a UI language (L10N-09).</summary>
internal static class LocalizedValues
{
    /// <summary>
    /// The value in the requested UI language, otherwise English, otherwise the first by language tag; within a language,
    /// the first by value (ordinal), so the choice never depends on storage order. The result always carries the value's
    /// actual language and origin, so the UI can mark a fallback.
    /// </summary>
    public static LocalizedValueDto Choose(IReadOnlyList<LocalizedText> values, string? lang)
    {
        var value = InLanguage(values, lang)
            ?? InLanguage(values, "en")
            ?? values.OrderBy(v => v.Language.Value, StringComparer.Ordinal).ThenBy(v => v.Value, StringComparer.Ordinal).First();

        return new LocalizedValueDto(value.Value, value.Language.Value, value.Origin.ToString());
    }

    private static LocalizedText? InLanguage(IReadOnlyList<LocalizedText> values, string? lang) =>
        lang is null
            ? null
            : values.Where(v => v.Language.Value == lang).OrderBy(v => v.Value, StringComparer.Ordinal).FirstOrDefault();
}
