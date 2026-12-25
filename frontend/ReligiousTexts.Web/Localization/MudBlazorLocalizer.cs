using Microsoft.Extensions.Localization;
using MudBlazor;
using ReligiousTexts.Web.Resources;

namespace ReligiousTexts.Web.Localization;

/// <summary>
/// Gives MudBlazor's own interface strings (for example "Previous page" on the reader's pagination) in the UI language,
/// from the <see cref="MudBlazorText"/> resources. A key that is not there is reported as not found, and MudBlazor then
/// uses its built-in English text.
/// </summary>
public sealed class MudBlazorLocalizer(IStringLocalizer<MudBlazorText> localizer) : MudLocalizer
{
    public override LocalizedString this[string key] => localizer[key];
}
