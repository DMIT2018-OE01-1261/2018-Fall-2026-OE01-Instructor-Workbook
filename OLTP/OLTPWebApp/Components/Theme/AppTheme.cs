using MudBlazor;

namespace OLTPWebApp.Components.Theme
{
    public static class AppTheme
    {
        public static readonly MudTheme Theme = new MudTheme
        {
            // 1. PaletteLight: colours for light mode
            //  Colours are written as hex strings: "#RRGGBB".
            //  The "brand" colours (Primary, Secondary, Tertiary) are the
            //  ones you pick with Color="Color.Primary" on a component.

            PaletteLight = new PaletteLight
            {
                // Brand colours
                Primary = "#1E5A8A",        // deep blue: main buttons, links, active nav item
                Secondary = "#D9721C",      // orange: second-choice actions
                Tertiary = "#2A9D8F",       // teal: a third accent colour,

                //Status Colours (used by MudAlert, MudChips, Color.Success, and so on)
                Info = "#2F80C9",
                Success = "#2E7D32",
                Warning = "#E6A100",
                Error = "#C62828",

                // Page and container colours
                Background = "#F4F6F9", // behind everything on the page
                Surface = "#FFFFFF", // cards, papers, tables, dialogs

                // App bar (the strip across the top)
                AppbarBackground = "#1E5A8A",
                AppbarText = "#FFFFFF",

                // Drawer (the navigation menu on the left)
                DrawerBackground = "#FFFFFF",
                DrawerText = "#37474F",
                DrawerIcon = "#1E5A8A",

                // Text colours
                TextPrimary = "#1F2933",    // normal text
                TextSecondary = "#52606D",  // quieter text, such as captions
            },
            // 2. PaletteDark: colours for dark mode
            // Same properties names as PaletteLight, different Values.
            // In dark mode the background is dark, so the brand colours are
            // made lighters so they still stand out.
            PaletteDark = new PaletteDark
            {
                // Brand colours (lighter versions of the light-mode colours)
                Primary = "#6CA8DC",
                Secondary = "#F2A65A",
                Tertiary = "#4FC3B5",

                // Status colours
                Info = "#64B5F6",
                Success = "#66BB6A",
                Warning = "#FFCA28",
                Error = "#EF5350",

                // "ContrastText" is the colour of text drawn ON TOP of a colour,
                // such as the word on a filled Primary button. The default is white,
                // which is hard to read on these light colours, so we use near-black.
                PrimaryContrastText = "#10141A",
                SecondaryContrastText = "#10141A",
                TertiaryContrastText = "#10141A",
                InfoContrastText = "#10141A",
                SuccessContrastText = "#10141A",
                WarningContrastText = "#10141A",
                ErrorContrastText = "#10141A",

                // Page and container colours
                Background = "#121418",
                Surface = "#1C1F26",

                // App bar
                AppbarBackground = "#1C1F26",
                AppbarText = "#E4E7EB",

                // Drawer
                DrawerBackground = "#181B21",
                DrawerText = "#C9CED6",
                DrawerIcon = "#6CA8DC",

                // Text colours
                TextPrimary = "#E4E7EB",
                TextSecondary = "#9AA5B1",
            },

            // 3. Typography: fonts and text styles
            // "Default" applies to all text. Each heading style (H1 to H6),
            // Body1, Button, and so on can then override parts of it.

            // IMPORTANT: naming a font here does not download it.
            // The font must also be loaded in App.razor with a <link> tag
            // (we load Roboto and Montserrat from Google Fonts there).
            // FontFamily is a list: if the first font is missing, the
            // browser tries the next one, ending with a generic family.

            Typography = new Typography
            {
                Default = new DefaultTypography
                {
                    FontFamily = new[] { "Roboto", "Helvetica", "Arial", "sans-serif" },
                    FontSize = ".875rem",   // rem = relative to the browser's base size (usually 16px)
                    FontWeight = "400",     // 400 = normal, 500 = medium, 700 = bold
                    LineHeight = "1.5",
                },

                // Headings use a different font so they stand out from body text.
                H3 = new H3Typography
                {
                    FontFamily = new[] { "Montserrat", "Roboto", "sans-serif" },
                    FontSize = "2.5rem",
                    FontWeight = "700",
                },
                H4 = new H4Typography
                {
                    FontFamily = new[] { "Montserrat", "Roboto", "sans-serif" },
                    FontSize = "2rem",
                    FontWeight = "600",
                },
                H5 = new H5Typography
                {
                    FontFamily = new[] { "Montserrat", "Roboto", "sans-serif" },
                    FontSize = "1.5rem",
                    FontWeight = "600",
                },
                H6 = new H6Typography
                {
                    FontFamily = new[] { "Montserrat", "Roboto", "sans-serif" },
                    FontSize = "1.25rem",
                    FontWeight = "600",
                },

                // Buttons: MudBlazor makes button text ALL CAPS by default.
                // TextTransform = "none" keeps the text exactly as typed.
                Button = new ButtonTypography
                {
                    FontWeight = "500",
                    TextTransform = "none",
                },
            },

            // 4. LayoutProperties: sizes and rounding
            LayoutProperties = new LayoutProperties
            {
                // How rounded the corners are on buttons, cards, inputs, etc.
                // "0px" = square corners, "4px" = MudBlazor default, "16px" = very round.
                DefaultBorderRadius = "8px",

                // Width of the navigation drawer on the left.
                DrawerWidthLeft = "260px",

                // Height of the app bar. MainLayout uses Class="mt-16" (64px)
                // on MudMainContent so the page starts below the app bar.
                // If you change this value, change that margin to match.
                AppbarHeight = "72px",
            },
        };
    }
}
