using MudBlazor;
using MudBlazor.Utilities;

namespace PbxHub.Admin.App.Settings;

public static class PbxHubTheme
{
    public static MudColor Primary = "#49B265";

    public static class Default
    {
        public static string ThemeIcon = Icons.Material.Filled.Brightness4;
       
        public static MudTheme MudTheme = new()
        {
            Palette = new Palette()
            {
                Black = "#272c34",
                Background = "#cfcfcf",
                Surface = "#ffffff",
                DrawerBackground = "#e5e5e5",
                DrawerText = "rgba(23, 102, 155, 0.70)",
                DrawerIcon = "rgba(23, 102, 155, 0.70)",
                AppbarBackground = "#bbbbbb",
                AppbarText = "rgba(0, 0, 0, 0.70)",
                TextPrimary = "rgba(0, 0, 0, 1.0)",
                TextSecondary = "rgba(0, 0, 0, 1.0)",
                ActionDefault = "#adadb1",
                ActionDisabled = "rgba(0, 0, 0, 0.26)",
                ActionDisabledBackground = "rgba(0, 0, 0, 0.12)",
                Divider = "rgba(0, 0, 0, 0.12)",
                DividerLight = "rgba(0, 0, 0, 0.06)",
                TableLines = "rgba(0, 0, 0, 0.12)",
                LinesDefault = "rgba(0, 0, 0, 0.12)",
                LinesInputs = "rgba(0, 0, 0, 0.3)",
                TextDisabled = "rgba(0, 0, 0, 0.2)",
                Primary = "#06373A",
            }
        };
    }

    public static class Dark
    {
        public static string ThemeIcon = Icons.Material.Filled.Brightness5;
        public static MudColor Black = Colors.Shades.Black;
        public static MudColor GreyLight1 = Colors.Grey.Default;
        public static MudColor GreyDark1 = Colors.Grey.Darken1;
        public static MudColor GreyDark2 = Colors.Grey.Darken2;
        public static MudColor GreyDark3 = Colors.Grey.Darken3;
        public static MudColor GreyDark4 = Colors.Grey.Darken4;
        
        public static MudTheme MudTheme = new()
        {
            Palette = new Palette
            {
                Black = "#27272f",
                Background = GreyDark3,
                BackgroundGrey = GreyDark4,
                Surface = GreyDark4,
                DrawerBackground = GreyDark4,
                DrawerText = GreyLight1,
                DrawerIcon = GreyLight1,
                AppbarBackground = GreyDark4,
                AppbarText = Primary,
                TextPrimary = GreyLight1,
                TextSecondary = GreyLight1,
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
            }
        };
    }
}