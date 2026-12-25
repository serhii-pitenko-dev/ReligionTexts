using MudBlazor;

namespace ReligiousTexts.Web.Theme;

/// <summary>
/// The one theme definition (UI_UX_GUIDELINES §5): the approved Modern Academic palette (D-010) and its derived light
/// and dark tokens (§2.2, §3.1). Components never set colors themselves.
/// </summary>
/// <remarks>
/// Palette mapping: approved Primary → <c>Primary</c>; approved <b>Accent</b> → MudBlazor <c>Secondary</c>; approved
/// <b>Secondary Highlight</b> → <c>Tertiary</c>, decorative use only (D-052). MudBlazor's <c>Secondary</c> is the accent,
/// not the Secondary Highlight.
/// </remarks>
public static class AppTheme
{
    private static readonly string[] UiFont =
        ["system-ui", "-apple-system", "Segoe UI", "Roboto", "Helvetica Neue", "Arial", "Noto Sans", "sans-serif"];

    private static readonly string[] ReadingFont =
        ["Iowan Old Style", "Palatino Linotype", "Palatino", "Book Antiqua", "Georgia", "Noto Serif", "Times New Roman", "serif"];

    public static MudTheme Create() => new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#243C48",
            PrimaryContrastText = "#FFFFFF",
            Secondary = "#237C7A",
            SecondaryContrastText = "#FFFFFF",
            Tertiary = "#B3925D",
            Background = "#F7F6F2",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#243C48",
            DrawerBackground = "#F7F6F2",
            TextPrimary = "#1F2529",
            TextSecondary = "#5A6670",
            ActionDefault = "#5A6670",
            Divider = "#E3DFD6",
            LinesDefault = "#E3DFD6",
            LinesInputs = "#7D858B",
            TableHover = "#F6F7F8",
            Info = "#245E8F",
            Success = "#2E7D32",
            Warning = "#9A4D00",
            Error = "#B3261E",
            TextDisabled = "#9AA1A6",
            ActionDisabled = "#9AA1A6",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#8FB3C4",
            PrimaryContrastText = "#161B1E",
            Secondary = "#4FB3AF",
            SecondaryContrastText = "#161B1E",
            Tertiary = "#B3925D",
            Background = "#161B1E",
            Surface = "#1E2428",
            AppbarBackground = "#1E2428",
            AppbarText = "#8FB3C4",
            DrawerBackground = "#161B1E",
            TextPrimary = "#E6E3DC",
            TextSecondary = "#A9B1B6",
            ActionDefault = "#A9B1B6",
            Divider = "#333B41",
            LinesDefault = "#333B41",
            LinesInputs = "#6B757C",
            TableHover = "#252D31",
            Info = "#8FB3C4",
            Success = "#81C784",
            Warning = "#E0B565",
            Error = "#F2B8B5",
            TextDisabled = "#6B757C",
            ActionDisabled = "#6B757C",
        },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = UiFont, FontSize = "1rem", LineHeight = "1.5" },
            H1 = new H1Typography { FontFamily = ReadingFont, FontSize = "2rem", FontWeight = "600", LineHeight = "1.25" },
            H2 = new H2Typography { FontFamily = ReadingFont, FontSize = "1.5rem", FontWeight = "600", LineHeight = "1.3" },
            H3 = new H3Typography { FontFamily = UiFont, FontSize = "1.25rem", FontWeight = "600", LineHeight = "1.35" },
            H4 = new H4Typography { FontFamily = UiFont, FontSize = "1.125rem", FontWeight = "600", LineHeight = "1.4" },
            Body1 = new Body1Typography { FontFamily = UiFont, FontSize = "1rem", LineHeight = "1.5" },
            Body2 = new Body2Typography { FontFamily = UiFont, FontSize = "0.875rem", LineHeight = "1.45" },
            Caption = new CaptionTypography { FontFamily = UiFont, FontSize = "0.8125rem", LineHeight = "1.4" },
            Button = new ButtonTypography { FontFamily = UiFont, FontWeight = "600", TextTransform = "none" },
        },
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "6px" },
    };
}
