using MudBlazor;
using MudBlazor.Utilities;

namespace PbxHub.Admin.App.Settings;

public static class PbxHubTheme
{
    internal static string ThemeIcon = Icons.Material.Filled.Brightness5;
    internal static MudColor Primary = "#49B265";
    internal static MudColor Grey = Colors.Grey.Default;
    internal static MudColor Black = Colors.Shades.Black;
    internal static MudColor GreyLight1 = Colors.Grey.Lighten1;
    internal static MudColor GreyDark1 = Colors.Grey.Darken1;
    internal static MudColor GreyDark2 = Colors.Grey.Darken2;
    internal static MudColor GreyDark3 = Colors.Grey.Darken3;
    internal static MudColor GreyDark4 = Colors.Grey.Darken4;
    internal static MudColor BlueDark3 = Colors.Blue.Darken3;
    internal static MudColor Orange = Colors.Orange.Default;
    internal static MudColor Red = Colors.Red.Darken3;
    internal static MudColor White = Colors.Shades.White;

    public static class Default
    {
        public static MudTheme MudTheme = new()
        {
            Palette = new Palette()
            {
                Black = Black,
                Background = White,
                BackgroundGrey = White,
                Surface = White,
                DrawerBackground = White,
                DrawerText = Black,
                DrawerIcon = BlueDark3,
                AppbarBackground = White,
                AppbarText = Black,
                TextPrimary = Black,
                TextSecondary = GreyDark1,
                ActionDefault = BlueDark3,
                ActionDisabled = GreyLight1,
                ActionDisabledBackground = GreyDark2,
                Divider = Black,
                DividerLight = GreyDark4,
                TableLines = Black,
                LinesDefault = Black,
                LinesInputs = GreyDark4,
                TextDisabled = GreyLight1,
                Primary = BlueDark3,
                Info = BlueDark3,
                Warning = Orange,
                Error = Red,
                Success = BlueDark3,
            }
        };
    }

    public static class Dark
    {
        public static MudTheme MudTheme = new()
        {
            Palette = new Palette
            {
                Black = "#27272f",
                Background = GreyDark3,
                BackgroundGrey = GreyDark4,
                Surface = GreyDark4,
                DrawerBackground = GreyDark4,
                DrawerText = Grey,
                DrawerIcon = Grey,
                AppbarBackground = GreyDark4,
                AppbarText = Primary,
                TextPrimary = Grey,
                TextSecondary = Grey,
                ActionDefault = Primary,
                ActionDisabled = GreyDark2,
                ActionDisabledBackground = GreyDark2,
                Divider = GreyDark1,
                DividerLight = GreyDark1,
                TableLines = GreyDark3,
                LinesDefault = GreyDark1,
                LinesInputs = GreyDark1,
                TextDisabled = GreyDark2,
                Primary = Primary,
                Info = Primary,
                Success = Primary
            }
        };
    }
}