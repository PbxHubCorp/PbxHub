using MudBlazor;

namespace PbxHub.Admin.App.Settings;

public static class PbxHubTheme
{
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
                TextDisabled = "rgba(0, 0, 0, 0.2)"
            }
        };
    }
   
    public static class Dark
    {
        public static string ThemeIcon = Icons.Material.Filled.Brightness5;

        public static MudTheme MudTheme = new()
        {
            Palette = new Palette()
            {
                Black = "#27272f",
                Background = "#32333d",
                BackgroundGrey = "#27272f",
                Surface = "#373740",
                DrawerBackground = "#27272f",
                DrawerText = "rgba(255, 255, 255, 0.50)",
                DrawerIcon = "rgba(255, 255, 255, 0.50)",
                AppbarBackground = "#27272f",
                AppbarText = "rgba(255, 255, 255, 0.70)",
                TextPrimary = "rgba(255, 255, 255, 0.70)",
                TextSecondary = "rgba(255, 255, 255, 0.50)",
                ActionDefault = "#adadb1",
                ActionDisabled = "rgba(255, 255, 255, 0.26)",
                ActionDisabledBackground = "rgba(255, 255, 255, 0.12)",
                Divider = "rgba(255, 255, 255, 0.12)",
                DividerLight = "rgba(255, 255, 255, 0.06)",
                TableLines = "rgba(255,255,255, 0.12)",
                LinesDefault = "rgba(255, 255, 255, 0.12)",
                LinesInputs = "rgba(255, 255, 255, 0.3)",
                TextDisabled = "rgba(255,255,255, 0.2)"
            }
        };
    }
}