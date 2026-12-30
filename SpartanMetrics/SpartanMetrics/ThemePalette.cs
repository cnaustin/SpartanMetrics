// ============================================================================
// File:        ThemePalette.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Defines the AppTheme enumeration and ThemePalette color model
//              providing Light and Dark palettes for Default Windows, Miami
//              Dolphins, Arizona Cardinals, New England Patriots, AEK Athens
//              F.C., USA, Greece, and Spartathlon themes.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-20   Christina Austin  Initial Light/Dark palettes for all themes.
// 2026-12-23   Christina Austin  Extracted AppTheme and ThemePalette from
//                                MainForm.cs into a dedicated source file.
// ============================================================================
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SpartanMetrics {

    /// <summary>
    /// Supported visual color themes for the SpartanMetrics dashboard.
    /// </summary>
    internal enum AppTheme {
        Default, MacOs, Linux, RaspberryPi, ArduinoUnoQ, NvidiaJetson, BeagleBoard, Armbian, AsusTinker, MiamiDolphins, FloridaPanthers, InterMiamiCf, MiamiHeat, MiamiMarlins, CollegeAsu, CollegeBu, CollegeDuke, CollegeMit, CollegeNcState, CollegeNau, CollegeOklahoma, CollegePurdue, CollegeTexasTech, CollegeUcla, CollegeArizona, CollegeFlorida, CollegeMiami, CollegeVermont, CollegeWyoming, ArizonaCardinals, NewEnglandPatriots, AekAthens, Usa, Greece, Spartathlon, Garmin, Strava, WahooKickr, Apple, Zwift, Polar, Oura, Custom, StateAlabama, StateAlaska, StateArizona, StateArkansas, StateCalifornia, StateColorado, StateConnecticut, StateDelaware, StateFlorida, StateGeorgia, StateHawaii, StateIdaho, StateIllinois, StateIndiana, StateIowa, StateKansas, StateKentucky, StateLouisiana, StateMaine, StateMaryland, StateMassachusetts, StateMichigan, StateMinnesota, StateMississippi, StateMissouri, StateMontana, StateNebraska, StateNevada, StateNewHampshire, StateNewJersey, StateNewMexico, StateNewYork, StateNorthCarolina, StateNorthDakota, StateOhio, StateOklahoma, StateOregon, StatePennsylvania, StateRhodeIsland, StateSouthCarolina, StateSouthDakota, StateTennessee, StateTexas, StateUtah, StateVermont, StateVirginia, StateWashington, StateWestVirginia, StateWisconsin, StateWyoming, CountryAlgeria, CountryAngola, CountryBenin, CountryBotswana, CountryBurkinaFaso, CountryBurundi, CountryCaboVerde, CountryCameroon, CountryCentralAfricanRepublic, CountryChad, CountryComoros, CountryCongo, CountryCotedIvoire, CountryDemocraticRepublicoftheCongo, CountryDjibouti, CountryEgypt, CountryEquatorialGuinea, CountryEritrea, CountryEswatini, CountryEthiopia, CountryGabon, CountryGambia, CountryGhana, CountryGuinea, CountryGuineaBissau, CountryKenya, CountryLesotho, CountryLiberia, CountryLibya, CountryMadagascar, CountryMalawi, CountryMali, CountryMauritania, CountryMauritius, CountryMorocco, CountryMozambique, CountryNamibia, CountryNiger, CountryNigeria, CountryRwanda, CountrySaoTomeandPrincipe, CountrySenegal, CountrySeychelles, CountrySierraLeone, CountrySomalia, CountrySouthAfrica, CountrySouthSudan, CountrySudan, CountryTanzania, CountryTogo, CountryTunisia, CountryUganda, CountryZambia, CountryZimbabwe, CountryAfghanistan, CountryArmenia, CountryAzerbaijan, CountryBahrain, CountryBangladesh, CountryBhutan, CountryBrunei, CountryCambodia, CountryChina, CountryCyprus, CountryGeorgia, CountryIndia, CountryIndonesia, CountryIran, CountryIraq, CountryIsrael, CountryJapan, CountryJordan, CountryKazakhstan, CountryKuwait, CountryKyrgyzstan, CountryLaos, CountryLebanon, CountryMalaysia, CountryMaldives, CountryMongolia, CountryMyanmar, CountryNepal, CountryNorthKorea, CountryOman, CountryPakistan, CountryPalestine, CountryPhilippines, CountryQatar, CountrySaudiArabia, CountrySingapore, CountrySouthKorea, CountrySriLanka, CountrySyria, CountryTajikistan, CountryThailand, CountryTimorLeste, CountryTurkey, CountryTurkmenistan, CountryUnitedArabEmirates, CountryUzbekistan, CountryVietnam, CountryYemen, CountryAlbania, CountryAndorra, CountryAustria, CountryBelarus, CountryBelgium, CountryBosniaandHerzegovina, CountryBulgaria, CountryCroatia, CountryCzechia, CountryDenmark, CountryEstonia, CountryFinland, CountryFrance, CountryGermany, CountryHungary, CountryIceland, CountryIreland, CountryItaly, CountryKosovo, CountryLatvia, CountryLiechtenstein, CountryLithuania, CountryLuxembourg, CountryMalta, CountryMoldova, CountryMonaco, CountryMontenegro, CountryNetherlands, CountryNorthMacedonia, CountryNorway, CountryPoland, CountryPortugal, CountryRomania, CountryRussia, CountrySanMarino, CountrySerbia, CountrySlovakia, CountrySlovenia, CountrySpain, CountrySweden, CountrySwitzerland, CountryUkraine, CountryUnitedKingdom, CountryVaticanCity, CountryAntiguaandBarbuda, CountryBahamas, CountryBarbados, CountryBelize, CountryCanada, CountryCostaRica, CountryCuba, CountryDominica, CountryDominicanRepublic, CountryElSalvador, CountryGrenada, CountryGuatemala, CountryHaiti, CountryHonduras, CountryJamaica, CountryMexico, CountryNicaragua, CountryPanama, CountrySaintKittsandNevis, CountrySaintLucia, CountrySaintVincentandtheGrenadines, CountryTrinidadandTobago, CountryAustralia, CountryFiji, CountryKiribati, CountryMarshallIslands, CountryMicronesia, CountryNauru, CountryNewZealand, CountryPalau, CountryPapuaNewGuinea, CountrySamoa, CountrySolomonIslands, CountryTonga, CountryTuvalu, CountryVanuatu, CountryArgentina, CountryBolivia, CountryBrazil, CountryChile, CountryColombia, CountryEcuador, CountryGuyana, CountryParaguay, CountryPeru, CountrySuriname, CountryUruguay, CountryVenezuela
    }

    /// <summary>
    /// Encapsulates all color values for an <see cref="AppTheme"/> in either Light Mode or Dark Mode.
    /// </summary>
    internal sealed class ThemePalette {

        /// <summary>
        /// Gets the user-facing display label for the theme and Light/Dark mode combination.
        /// </summary>
        public required string DisplayName {
            get;
            init;
        }

        /// <summary>
        /// Gets a value indicating whether the Windows DWM dark title bar attribute should be enabled.
        /// </summary>
        public required bool UseDarkTitleBar {
            get;
            init;
        }

        /// <summary>
        /// Gets a value indicating whether selected grid rows use white foreground text.
        /// </summary>
        public required bool WhiteSelectionText {
            get;
            init;
        }

        /// <summary>
        /// Gets the primary form background color.
        /// </summary>
        public required Color FormBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the top filter toolbar panel background color.
        /// </summary>
        public required Color PanelBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the top menu strip background color.
        /// </summary>
        public required Color MenuBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the foreground text color used on top panels and toolbars.
        /// </summary>
        public required Color PanelTextFg {
            get;
            init;
        }

        /// <summary>
        /// Gets the input control background color.
        /// </summary>
        public required Color ControlBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the card and summary container background color.
        /// </summary>
        public required Color CardBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the alternating row background color for data grids.
        /// </summary>
        public required Color AltRowBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the primary body foreground text color.
        /// </summary>
        public required Color TextFg {
            get;
            init;
        }

        /// <summary>
        /// Gets the muted secondary label foreground color.
        /// </summary>
        public required Color MutedFg {
            get;
            init;
        }

        /// <summary>
        /// Gets the gridline and splitter border color.
        /// </summary>
        public required Color GridColor {
            get;
            init;
        }

        /// <summary>
        /// Gets the column header background color for data grids.
        /// </summary>
        public required Color HeaderBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the selected row highlight color for data grids.
        /// </summary>
        public required Color SelectionBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the primary accent color for active buttons, KPI bars, and links.
        /// </summary>
        public required Color PrimaryAccent {
            get;
            init;
        }

        /// <summary>
        /// Gets the secondary accent color for action buttons and borders.
        /// </summary>
        public required Color SecondaryAccent {
            get;
            init;
        }

        /// <summary>
        /// Gets the hover highlight background color for menu items.
        /// </summary>
        public required Color MenuHoverBg {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot outer figure background hex color.
        /// </summary>
        public required string PlotFigureHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot inner data area background hex color.
        /// </summary>
        public required string PlotDataHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot axis line, tick, and label hex color.
        /// </summary>
        public required string PlotAxisHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot major gridline hex color.
        /// </summary>
        public required string PlotGridHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot legend background hex color.
        /// </summary>
        public required string PlotLegendBgHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot legend text hex color.
        /// </summary>
        public required string PlotLegendFontHex {
            get;
            init;
        }

        /// <summary>
        /// Gets the ScottPlot legend border outline hex color.
        /// </summary>
        public required string PlotLegendOutlineHex {
            get;
            init;
        }

        /// <summary>
        /// Returns the complete color palette for the specified theme in Light Mode or Dark Mode.
        /// </summary>
        /// <param name="theme">The active <see cref="AppTheme"/>.</param>
        /// <param name="isDarkMode"><see langword="true"/> for the theme's Dark Mode palette; <see langword="false"/> for Light Mode.</param>
        /// <returns>A populated <see cref="ThemePalette"/> matching the requested theme and mode.</returns>
        public static ThemePalette Get(AppTheme theme, bool isDarkMode) {
            if(SouthFloridaTeamThemes.TryGetPalette(theme, isDarkMode) is { } teamPal)
                return teamPal;

            return (theme, isDarkMode) switch {
                // --- DEFAULT (Standard Windows Light & Dark System Colors) ---
                (AppTheme.Default, false) => new ThemePalette {
                    DisplayName = "Default (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = SystemColors.Control,
                    PanelBg = SystemColors.ControlLight,
                    MenuBg = SystemColors.MenuBar,
                    PanelTextFg = SystemColors.ControlText,
                    ControlBg = SystemColors.Window,
                    CardBg = SystemColors.Window,
                    AltRowBg = Color.FromArgb(245, 247, 250),
                    TextFg = SystemColors.ControlText,
                    MutedFg = SystemColors.GrayText,
                    GridColor = SystemColors.ControlDark,
                    HeaderBg = Color.FromArgb(230, 234, 240),
                    SelectionBg = SystemColors.Highlight,
                    PrimaryAccent = Color.FromArgb(0, 120, 215),
                    SecondaryAccent = Color.FromArgb(80, 92, 108),
                    MenuHoverBg = SystemColors.MenuHighlight,
                    PlotFigureHex = "#F0F0F0",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#1E1E1E",
                    PlotGridHex = "#DCDCDC",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#1E1E1E",
                    PlotLegendOutlineHex = "#808080"
                },
                (AppTheme.Default, true) => new ThemePalette {
                    DisplayName = "Default (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(32, 32, 32),
                    PanelBg = Color.FromArgb(43, 43, 43),
                    MenuBg = Color.FromArgb(38, 38, 38),
                    PanelTextFg = Color.FromArgb(243, 243, 243),
                    ControlBg = Color.FromArgb(51, 51, 51),
                    CardBg = Color.FromArgb(43, 43, 43),
                    AltRowBg = Color.FromArgb(37, 37, 37),
                    TextFg = Color.FromArgb(243, 243, 243),
                    MutedFg = Color.FromArgb(166, 166, 166),
                    GridColor = Color.FromArgb(68, 68, 68),
                    HeaderBg = Color.FromArgb(48, 48, 48),
                    SelectionBg = Color.FromArgb(0, 120, 215),
                    PrimaryAccent = Color.FromArgb(76, 163, 232),
                    SecondaryAccent = Color.FromArgb(72, 72, 72),
                    MenuHoverBg = Color.FromArgb(62, 62, 62),
                    PlotFigureHex = "#202020",
                    PlotDataHex = "#2B2B2B",
                    PlotAxisHex = "#E0E0E0",
                    PlotGridHex = "#444444",
                    PlotLegendBgHex = "#333333",
                    PlotLegendFontHex = "#F3F3F3",
                    PlotLegendOutlineHex = "#666666"
                },
                // --- MIAMI DOLPHINS ---
                (AppTheme.MiamiDolphins, false) => new ThemePalette {
                    DisplayName = "Miami Dolphins (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(255, 247, 240),
                    PanelBg = Color.FromArgb(255, 122, 0),
                    MenuBg = Color.FromArgb(0, 142, 151),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(255, 238, 224),
                    TextFg = Color.FromArgb(0, 64, 88),
                    MutedFg = Color.FromArgb(0, 125, 134),
                    GridColor = Color.FromArgb(245, 202, 168),
                    HeaderBg = Color.FromArgb(0, 142, 151),
                    SelectionBg = Color.FromArgb(0, 142, 151),
                    PrimaryAccent = Color.FromArgb(0, 142, 151),
                    SecondaryAccent = Color.FromArgb(0, 87, 120),
                    MenuHoverBg = Color.FromArgb(255, 234, 214),
                    PlotFigureHex = "#FFF7F0",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#006D75",
                    PlotGridHex = "#F5D6BC",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#004058",
                    PlotLegendOutlineHex = "#FF7A00"
                },
                (AppTheme.MiamiDolphins, true) => new ThemePalette {
                    DisplayName = "Miami Dolphins (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(11, 44, 48),
                    PanelBg = Color.FromArgb(0, 95, 102),
                    MenuBg = Color.FromArgb(255, 122, 0),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(18, 62, 68),
                    CardBg = Color.FromArgb(15, 54, 59),
                    AltRowBg = Color.FromArgb(14, 50, 55),
                    TextFg = Color.FromArgb(238, 250, 250),
                    MutedFg = Color.FromArgb(255, 162, 77),
                    GridColor = Color.FromArgb(30, 88, 95),
                    HeaderBg = Color.FromArgb(0, 74, 80),
                    SelectionBg = Color.FromArgb(255, 122, 0),
                    PrimaryAccent = Color.FromArgb(255, 122, 0),
                    SecondaryAccent = Color.FromArgb(0, 142, 151),
                    MenuHoverBg = Color.FromArgb(24, 78, 84),
                    PlotFigureHex = "#0B2C30",
                    PlotDataHex = "#0F363B",
                    PlotAxisHex = "#FF9E40",
                    PlotGridHex = "#1E585F",
                    PlotLegendBgHex = "#123E44",
                    PlotLegendFontHex = "#EEFAFA",
                    PlotLegendOutlineHex = "#FF7A00"
                },
                // --- ARIZONA CARDINALS ---
                (AppTheme.ArizonaCardinals, false) => new ThemePalette {
                    DisplayName = "Arizona Cardinals (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(252, 242, 245),
                    PanelBg = Color.FromArgb(151, 35, 63),
                    MenuBg = Color.FromArgb(24, 24, 28),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(247, 230, 234),
                    TextFg = Color.FromArgb(28, 18, 22),
                    MutedFg = Color.FromArgb(125, 35, 58),
                    GridColor = Color.FromArgb(228, 185, 196),
                    HeaderBg = Color.FromArgb(24, 24, 28),
                    SelectionBg = Color.FromArgb(24, 24, 28),
                    PrimaryAccent = Color.FromArgb(24, 24, 28),
                    SecondaryAccent = Color.FromArgb(151, 35, 63),
                    MenuHoverBg = Color.FromArgb(245, 222, 228),
                    PlotFigureHex = "#FCF2F5",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#97233F",
                    PlotGridHex = "#EBD0D7",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#1C1216",
                    PlotLegendOutlineHex = "#97233F"
                },
                (AppTheme.ArizonaCardinals, true) => new ThemePalette {
                    DisplayName = "Arizona Cardinals (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(20, 20, 24),
                    PanelBg = Color.FromArgb(30, 30, 35),
                    MenuBg = Color.FromArgb(151, 35, 63),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(38, 38, 44),
                    CardBg = Color.FromArgb(30, 30, 35),
                    AltRowBg = Color.FromArgb(26, 26, 31),
                    TextFg = Color.FromArgb(245, 242, 243),
                    MutedFg = Color.FromArgb(225, 110, 138),
                    GridColor = Color.FromArgb(78, 36, 48),
                    HeaderBg = Color.FromArgb(151, 35, 63),
                    SelectionBg = Color.FromArgb(151, 35, 63),
                    PrimaryAccent = Color.FromArgb(151, 35, 63),
                    SecondaryAccent = Color.FromArgb(44, 44, 50),
                    MenuHoverBg = Color.FromArgb(72, 28, 40),
                    PlotFigureHex = "#141418",
                    PlotDataHex = "#1E1E23",
                    PlotAxisHex = "#E06D88",
                    PlotGridHex = "#4A242F",
                    PlotLegendBgHex = "#26262C",
                    PlotLegendFontHex = "#F5F2F3",
                    PlotLegendOutlineHex = "#97233F"
                },
                // --- NEW ENGLAND PATRIOTS ---
                (AppTheme.NewEnglandPatriots, false) => new ThemePalette {
                    DisplayName = "New England Patriots (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(253, 243, 245),
                    PanelBg = Color.FromArgb(198, 12, 48),
                    MenuBg = Color.FromArgb(0, 34, 68),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(248, 232, 236),
                    TextFg = Color.FromArgb(0, 34, 68),
                    MutedFg = Color.FromArgb(150, 24, 50),
                    GridColor = Color.FromArgb(230, 190, 198),
                    HeaderBg = Color.FromArgb(0, 34, 68),
                    SelectionBg = Color.FromArgb(0, 34, 68),
                    PrimaryAccent = Color.FromArgb(0, 34, 68),
                    SecondaryAccent = Color.FromArgb(198, 12, 48),
                    MenuHoverBg = Color.FromArgb(246, 224, 230),
                    PlotFigureHex = "#FDF3F5",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#C60C30",
                    PlotGridHex = "#EED2D8",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#002244",
                    PlotLegendOutlineHex = "#C60C30"
                },
                (AppTheme.NewEnglandPatriots, true) => new ThemePalette {
                    DisplayName = "New England Patriots (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(9, 27, 51),
                    PanelBg = Color.FromArgb(0, 34, 68),
                    MenuBg = Color.FromArgb(198, 12, 48),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(18, 44, 78),
                    CardBg = Color.FromArgb(14, 36, 66),
                    AltRowBg = Color.FromArgb(12, 32, 58),
                    TextFg = Color.FromArgb(240, 245, 252),
                    MutedFg = Color.FromArgb(235, 110, 132),
                    GridColor = Color.FromArgb(34, 66, 108),
                    HeaderBg = Color.FromArgb(0, 24, 50),
                    SelectionBg = Color.FromArgb(198, 12, 48),
                    PrimaryAccent = Color.FromArgb(198, 12, 48),
                    SecondaryAccent = Color.FromArgb(24, 64, 112),
                    MenuHoverBg = Color.FromArgb(24, 56, 98),
                    PlotFigureHex = "#091B33",
                    PlotDataHex = "#0E2442",
                    PlotAxisHex = "#F06E86",
                    PlotGridHex = "#22426C",
                    PlotLegendBgHex = "#122C4E",
                    PlotLegendFontHex = "#F0F5FC",
                    PlotLegendOutlineHex = "#C60C30"
                },
                // --- AEK ATHENS F.C. ---
                (AppTheme.AekAthens, false) => new ThemePalette {
                    DisplayName = "AEK Athens F.C. (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = false,
                    FormBg = Color.FromArgb(255, 246, 204),
                    PanelBg = Color.FromArgb(253, 185, 19),
                    MenuBg = Color.FromArgb(20, 20, 20),
                    PanelTextFg = Color.FromArgb(18, 18, 18),
                    ControlBg = Color.White,
                    CardBg = Color.FromArgb(255, 251, 232),
                    AltRowBg = Color.FromArgb(254, 238, 175),
                    TextFg = Color.FromArgb(18, 18, 18),
                    MutedFg = Color.FromArgb(95, 72, 5),
                    GridColor = Color.FromArgb(224, 185, 70),
                    HeaderBg = Color.FromArgb(20, 20, 20),
                    SelectionBg = Color.FromArgb(253, 185, 19),
                    PrimaryAccent = Color.FromArgb(20, 20, 20),
                    SecondaryAccent = Color.FromArgb(42, 42, 42),
                    MenuHoverBg = Color.FromArgb(254, 232, 150),
                    PlotFigureHex = "#FFF6CC",
                    PlotDataHex = "#FFFDF2",
                    PlotAxisHex = "#141414",
                    PlotGridHex = "#E8CE74",
                    PlotLegendBgHex = "#FFFDF2",
                    PlotLegendFontHex = "#141414",
                    PlotLegendOutlineHex = "#141414"
                },
                (AppTheme.AekAthens, true) => new ThemePalette {
                    DisplayName = "AEK Athens F.C. (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = false,
                    FormBg = Color.FromArgb(20, 20, 20),
                    PanelBg = Color.FromArgb(14, 14, 14),
                    MenuBg = Color.FromArgb(253, 185, 19),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(36, 36, 36),
                    CardBg = Color.FromArgb(30, 30, 30),
                    AltRowBg = Color.FromArgb(26, 26, 26),
                    TextFg = Color.FromArgb(245, 245, 245),
                    MutedFg = Color.FromArgb(253, 185, 19),
                    GridColor = Color.FromArgb(75, 66, 35),
                    HeaderBg = Color.FromArgb(12, 12, 12),
                    SelectionBg = Color.FromArgb(253, 185, 19),
                    PrimaryAccent = Color.FromArgb(253, 185, 19),
                    SecondaryAccent = Color.FromArgb(44, 44, 44),
                    MenuHoverBg = Color.FromArgb(70, 58, 20),
                    PlotFigureHex = "#141414",
                    PlotDataHex = "#1E1E1E",
                    PlotAxisHex = "#FDB913",
                    PlotGridHex = "#3E3A2C",
                    PlotLegendBgHex = "#242424",
                    PlotLegendFontHex = "#F5F5F5",
                    PlotLegendOutlineHex = "#FDB913"
                },
                // --- USA ---
                (AppTheme.Usa, false) => new ThemePalette {
                    DisplayName = "USA (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(248, 250, 254),
                    PanelBg = Color.FromArgb(178, 34, 52),
                    MenuBg = Color.FromArgb(60, 59, 110),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(240, 244, 252),
                    TextFg = Color.FromArgb(28, 32, 68),
                    MutedFg = Color.FromArgb(148, 28, 44),
                    GridColor = Color.FromArgb(204, 212, 232),
                    HeaderBg = Color.FromArgb(60, 59, 110),
                    SelectionBg = Color.FromArgb(60, 59, 110),
                    PrimaryAccent = Color.FromArgb(60, 59, 110),
                    SecondaryAccent = Color.FromArgb(178, 34, 52),
                    MenuHoverBg = Color.FromArgb(236, 240, 250),
                    PlotFigureHex = "#F8FAFE",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#3C3B6E",
                    PlotGridHex = "#DCE2F2",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#1C2044",
                    PlotLegendOutlineHex = "#B22234"
                },
                (AppTheme.Usa, true) => new ThemePalette {
                    DisplayName = "USA (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(20, 22, 44),
                    PanelBg = Color.FromArgb(42, 42, 82),
                    MenuBg = Color.FromArgb(178, 34, 52),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(34, 36, 70),
                    CardBg = Color.FromArgb(28, 30, 58),
                    AltRowBg = Color.FromArgb(24, 26, 52),
                    TextFg = Color.FromArgb(244, 246, 252),
                    MutedFg = Color.FromArgb(228, 108, 122),
                    GridColor = Color.FromArgb(58, 60, 108),
                    HeaderBg = Color.FromArgb(32, 32, 66),
                    SelectionBg = Color.FromArgb(178, 34, 52),
                    PrimaryAccent = Color.FromArgb(178, 34, 52),
                    SecondaryAccent = Color.FromArgb(60, 59, 110),
                    MenuHoverBg = Color.FromArgb(52, 54, 98),
                    PlotFigureHex = "#14162C",
                    PlotDataHex = "#1C1E3A",
                    PlotAxisHex = "#E47A88",
                    PlotGridHex = "#343666",
                    PlotLegendBgHex = "#222446",
                    PlotLegendFontHex = "#F4F6FC",
                    PlotLegendOutlineHex = "#B22234"
                },
                // --- GREECE ---
                (AppTheme.Greece, false) => new ThemePalette {
                    DisplayName = "Greece (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(244, 249, 255),
                    PanelBg = Color.FromArgb(13, 94, 175),
                    MenuBg = Color.FromArgb(8, 64, 124),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(232, 243, 255),
                    TextFg = Color.FromArgb(10, 48, 92),
                    MutedFg = Color.FromArgb(13, 94, 175),
                    GridColor = Color.FromArgb(186, 214, 245),
                    HeaderBg = Color.FromArgb(13, 94, 175),
                    SelectionBg = Color.FromArgb(13, 94, 175),
                    PrimaryAccent = Color.FromArgb(13, 94, 175),
                    SecondaryAccent = Color.FromArgb(8, 64, 124),
                    MenuHoverBg = Color.FromArgb(224, 238, 255),
                    PlotFigureHex = "#F4F9FF",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#0D5EAF",
                    PlotGridHex = "#D2E5FA",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#0A305C",
                    PlotLegendOutlineHex = "#0D5EAF"
                },
                (AppTheme.Greece, true) => new ThemePalette {
                    DisplayName = "Greece (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(10, 28, 52),
                    PanelBg = Color.FromArgb(13, 56, 108),
                    MenuBg = Color.FromArgb(28, 126, 224),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(18, 44, 78),
                    CardBg = Color.FromArgb(15, 38, 68),
                    AltRowBg = Color.FromArgb(13, 33, 60),
                    TextFg = Color.FromArgb(242, 248, 255),
                    MutedFg = Color.FromArgb(118, 184, 250),
                    GridColor = Color.FromArgb(34, 74, 124),
                    HeaderBg = Color.FromArgb(13, 68, 132),
                    SelectionBg = Color.FromArgb(28, 126, 224),
                    PrimaryAccent = Color.FromArgb(46, 142, 240),
                    SecondaryAccent = Color.FromArgb(13, 94, 175),
                    MenuHoverBg = Color.FromArgb(24, 62, 108),
                    PlotFigureHex = "#0A1C34",
                    PlotDataHex = "#0F2644",
                    PlotAxisHex = "#76B8FA",
                    PlotGridHex = "#204674",
                    PlotLegendBgHex = "#122C4E",
                    PlotLegendFontHex = "#F2F8FF",
                    PlotLegendOutlineHex = "#2E8EF0"
                },
                // --- Spartathlon ---
                (AppTheme.Spartathlon, false) => new ThemePalette {
                    DisplayName = "Spartathlon (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(244, 247, 251),
                    PanelBg = Color.FromArgb(75, 103, 138),
                    MenuBg = Color.FromArgb(60, 84, 115),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(235, 241, 248),
                    TextFg = Color.FromArgb(36, 53, 75),
                    MutedFg = Color.FromArgb(92, 118, 150),
                    GridColor = Color.FromArgb(198, 212, 228),
                    HeaderBg = Color.FromArgb(60, 84, 115),
                    SelectionBg = Color.FromArgb(75, 103, 138),
                    PrimaryAccent = Color.FromArgb(75, 103, 138),
                    SecondaryAccent = Color.FromArgb(60, 84, 115),
                    MenuHoverBg = Color.FromArgb(226, 235, 245),
                    PlotFigureHex = "#F4F7FB",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#3C5473",
                    PlotGridHex = "#D6E1EE",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#24354B",
                    PlotLegendOutlineHex = "#4B678A"
                },
                (AppTheme.Spartathlon, true) => new ThemePalette {
                    DisplayName = "Spartathlon (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = false,
                    FormBg = Color.FromArgb(52, 73, 99),
                    PanelBg = Color.FromArgb(75, 103, 138),
                    MenuBg = Color.White,
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(69, 96, 130),
                    CardBg = Color.FromArgb(62, 86, 116),
                    AltRowBg = Color.FromArgb(58, 81, 110),
                    TextFg = Color.White,
                    MutedFg = Color.FromArgb(208, 221, 236),
                    GridColor = Color.FromArgb(108, 131, 161),
                    HeaderBg = Color.FromArgb(42, 60, 82),
                    SelectionBg = Color.White,
                    PrimaryAccent = Color.White,
                    SecondaryAccent = Color.FromArgb(92, 121, 158),
                    MenuHoverBg = Color.FromArgb(88, 117, 154),
                    PlotFigureHex = "#344963",
                    PlotDataHex = "#3E5674",
                    PlotAxisHex = "#FFFFFF",
                    PlotGridHex = "#5A7699",
                    PlotLegendBgHex = "#3E5674",
                    PlotLegendFontHex = "#FFFFFF",
                    PlotLegendOutlineHex = "#FFFFFF"
                },
                _ => (OsThemes.TryGet(theme, isDarkMode) ?? SourceThemes.TryGet(theme, isDarkMode) ?? StateAndCountryThemes.TryGet(theme, isDarkMode)) ?? (theme == AppTheme.Custom ? CustomThemeManager.GetPalette(isDarkMode) : Get(AppTheme.Default, isDarkMode))
            };
        }
    }
}

