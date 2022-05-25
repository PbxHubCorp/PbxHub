using MudBlazor;
using MudBlazor.Utilities;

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
 
        public static MudColor Primary = "#49B265";


        public static MudTheme MudTheme = new()
        {
            Palette = new Palette
            {
                Black = "#27272f",
                
                Background = Black,
                BackgroundGrey = Black,
                Surface = Colors.Grey.Darken4,
                DrawerBackground = Black,
                DrawerText = GreyLight1,
                DrawerIcon = Primary,
                AppbarBackground = Black,
                AppbarText = Primary,
                TextPrimary = GreyLight1,
                TextSecondary = "rgba(255, 255, 255, 0.50)",
                ActionDefault = GreyDark3,
                ActionDisabled = "rgba(255, 255, 255, 0.26)",
                ActionDisabledBackground = "rgba(255, 255, 255, 0.12)",
                Divider = GreyDark2,
                DividerLight = GreyDark2,
                TableLines = GreyDark4,
                LinesDefault = GreyDark2,
                LinesInputs = GreyDark2,
                TextDisabled = "rgba(255,255,255, 0.2)",
                Primary = Primary,
                Info = Primary,
                //White = null,
                //PrimaryDarken = null,
                //PrimaryLighten = null,
                //SecondaryDarken = null,
                //SecondaryLighten = null,
                //TertiaryDarken = null,
                //TertiaryLighten = null,
                //InfoDarken = null,
                //InfoLighten = null,
                //SuccessDarken = null,
                //SuccessLighten = null,
                //WarningDarken = null,
                //WarningLighten = null,
                //ErrorDarken = null,
                //ErrorLighten = null,
                //DarkDarken = null,
                //DarkLighten = null,
                //HoverOpacity = 0,
                //GrayDefault = null,
                //GrayLight = null,
                //GrayLighter = null,
                //GrayDark = null,
                //GrayDarker = null,
                //OverlayDark = null,
                //OverlayLight = null,
                //TableStriped = null,
                //TableHover = null,
                //PrimaryContrastText = null,
                //Secondary = Color3,
                //SecondaryContrastText = null,
                //Tertiary = Color3,
                //TertiaryContrastText = null,
                
                //InfoContrastText = null,
                //Success = null,
                //SuccessContrastText = null,
                //Warning = null,
                //WarningContrastText = null,
                //Error = null,
                //ErrorContrastText = null,
                //Dark = null,
                //DarkContrastText = null,

            }
        };
    }
}