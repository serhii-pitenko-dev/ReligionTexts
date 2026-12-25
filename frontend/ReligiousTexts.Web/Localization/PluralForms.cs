using System.Globalization;
using Microsoft.Extensions.Localization;

namespace ReligiousTexts.Web.Localization;

/// <summary>
/// Plural selection for whole numbers by the CLDR rules (UI_UX_GUIDELINES §17): English <c>One</c>/<c>Other</c>;
/// Ukrainian and Russian <c>One</c>/<c>Few</c>/<c>Many</c>. The resource keys are <c>&lt;key&gt;.One</c>, … and each
/// form is a whole format string with the number as <c>{0}</c>.
/// </summary>
public static class PluralForms
{
    public static string Plural(this IStringLocalizer localizer, string key, int count)
    {
        var culture = CultureInfo.CurrentUICulture;
        return localizer[$"{key}.{Category(culture.TwoLetterISOLanguageName, count)}", count.ToString("N0", culture)];
    }

    private static string Category(string language, int count)
    {
        var n = Math.Abs(count);
        if (language is "uk" or "ru")
        {
            var mod10 = n % 10;
            var mod100 = n % 100;
            return mod10 == 1 && mod100 != 11 ? "One"
                : mod10 is >= 2 and <= 4 && mod100 is < 12 or > 14 ? "Few"
                : "Many";
        }

        return n == 1 ? "One" : "Other";
    }
}
