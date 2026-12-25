using System.Globalization;
using Microsoft.Extensions.Localization;

namespace ReligiousTexts.Web.Localization;

/// <summary>
/// A localized format string split around one of its arguments, so that the page can render that argument in its own
/// element, with its own <c>lang</c> (L10N-11): for example English quoted as recorded inside a Ukrainian or Russian
/// sentence. The text before and after it is formatted with the other arguments, as the localizer would format it.
/// </summary>
public static class LocalizedParts
{
    public static (string Before, string After) Around(this IStringLocalizer localizer, string key, int index, params object?[] arguments)
    {
        var culture = CultureInfo.CurrentCulture;
        var format = localizer[key].Value;
        var placeholder = $"{{{index}}}";
        var at = format.IndexOf(placeholder, StringComparison.Ordinal);
        if (at < 0)
        {
            return (string.Format(culture, format, arguments), "");
        }

        return (string.Format(culture, format[..at], arguments),
            string.Format(culture, format[(at + placeholder.Length)..], arguments));
    }
}
