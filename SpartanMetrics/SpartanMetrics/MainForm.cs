// ============================================================================
// File:        MainForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Code-behind logic for the MainForm Windows Forms dashboard.
//              Handles asynchronous startup loading of Garmin .FIT files and
//              cached Strava exports, dynamic filtering by sport/source/date
//              (including deduplicated combined Garmin + Strava view),
//              multi-style ScottPlot visualizations (Bar, Line, Area, Scatter,
//              Donut, and Weekly Stacked Volume), persistent multi-theme
//              support (Default Windows, Miami Dolphins, Arizona Cardinals,
//              New England Patriots, AEK Athens F.C., USA, Greece, and
//              Spartathlon — each with Light and Dark modes) with Windows DWM
//              dark title bars, summary reporting, and Excel export triggers.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial dashboard UI logic, filters, and plots.
// 2026-12-19   Christina Austin  Added sport-specific color coding, metric unit
//                                selector (Miles/Km/Minutes), and chart styles.
// 2026-12-19   Christina Austin  Added persistent Dark Mode with DWM title bar,
//                                Donut and Weekly Stacked charts, camelCase
//                                naming, and full XML documentation comments.
// 2026-12-20   Christina Austin  Batched GPS HR zone lines, activated elevation
//                                crosshair, fixed Excel filter wildcard, and
//                                extended themes to dialogs.
// 2026-12-20   Christina Austin  Refactored to SpartanMetrics, added Strava CSV
//                                and ZIP import with caching, Source filter,
//                                13 date range presets, and Light/Dark palettes
//                                for all themes.
// 2026-12-20   Christina Austin  Added Default (Standard Windows) theme, set
//                                "All - No duplicates" as default Source, and
//                                resolved event, filter, and dialog issues.
// 2026-12-21   Christina Austin  Debounced chart hover refreshes, excluded 0 HR
//                                sessions from sport summary averages, avoided
//                                redundant full-form theme passes on chart draw,
//                                and completed XML documentation comments.
// ============================================================================
using ScottPlot;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SpartanMetrics.GarminFitReader;
using Control = System.Windows.Forms.Control;
using BarList = System.Collections.Generic.List<ScottPlot.Bar>;
using DateList = System.Collections.Generic.List<System.DateTime>;
using DateReadOnlyList = System.Collections.Generic.IReadOnlyList<System.DateTime>;
using GpsPointList = System.Collections.Generic.List<SpartanMetrics.GarminFitReader.GpsPoint>;
using PieSliceList = System.Collections.Generic.List<ScottPlot.PieSlice>;
using StringList = System.Collections.Generic.List<string>;
using TickList = System.Collections.Generic.List<ScottPlot.Tick>;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Supported visual color themes for the SpartanMetrics dashboard.
    /// </summary>
    internal enum AppTheme {
        Default,
        MiamiDolphins,
        ArizonaCardinals,
        NewEnglandPatriots,
        AekAthens,
        Usa,
        Greece,
        Spartathlon
    }

    /// <summary>
    /// Encapsulates all color values for an <see cref="AppTheme"/> in either Light Mode or Dark Mode.
    /// </summary>
    internal sealed class ThemePalette {
        /// <summary>
        /// Gets the user-facing display label for the theme and Light/Dark mode combination.
        /// </summary>
        public required string DisplayName {
            get; init;
        }

        /// <summary>
        /// Gets a value indicating whether the Windows DWM dark title bar attribute should be enabled.
        /// </summary>
        public required bool UseDarkTitleBar {
            get; init;
        }

        /// <summary>
        /// Gets a value indicating whether selected grid rows use white foreground text.
        /// </summary>
        public required bool WhiteSelectionText {
            get; init;
        }

        /// <summary>
        /// Gets the primary form background color.
        /// </summary>
        public required System.Drawing.Color FormBg {
            get; init;
        }

        /// <summary>
        /// Gets the top filter toolbar panel background color.
        /// </summary>
        public required System.Drawing.Color PanelBg {
            get; init;
        }

        /// <summary>
        /// Gets the top menu strip background color.
        /// </summary>
        public required System.Drawing.Color MenuBg {
            get; init;
        }

        /// <summary>
        /// Gets the foreground text color used on top panels and toolbars.
        /// </summary>
        public required System.Drawing.Color PanelTextFg {
            get; init;
        }

        /// <summary>
        /// Gets the input control background color.
        /// </summary>
        public required System.Drawing.Color ControlBg {
            get; init;
        }

        /// <summary>
        /// Gets the card and summary container background color.
        /// </summary>
        public required System.Drawing.Color CardBg {
            get; init;
        }

        /// <summary>
        /// Gets the alternating row background color for data grids.
        /// </summary>
        public required System.Drawing.Color AltRowBg {
            get; init;
        }

        /// <summary>
        /// Gets the primary body foreground text color.
        /// </summary>
        public required System.Drawing.Color TextFg {
            get; init;
        }

        /// <summary>
        /// Gets the muted secondary label foreground color.
        /// </summary>
        public required System.Drawing.Color MutedFg {
            get; init;
        }

        /// <summary>
        /// Gets the gridline and splitter border color.
        /// </summary>
        public required System.Drawing.Color GridColor {
            get; init;
        }

        /// <summary>
        /// Gets the column header background color for data grids.
        /// </summary>
        public required System.Drawing.Color HeaderBg {
            get; init;
        }

        /// <summary>
        /// Gets the selected row highlight color for data grids.
        /// </summary>
        public required System.Drawing.Color SelectionBg {
            get; init;
        }

        /// <summary>
        /// Gets the primary accent color for active buttons, KPI bars, and links.
        /// </summary>
        public required System.Drawing.Color PrimaryAccent {
            get; init;
        }

        /// <summary>
        /// Gets the secondary accent color for action buttons and borders.
        /// </summary>
        public required System.Drawing.Color SecondaryAccent {
            get; init;
        }

        /// <summary>
        /// Gets the hover highlight background color for menu items.
        /// </summary>
        public required System.Drawing.Color MenuHoverBg {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot outer figure background hex color.
        /// </summary>
        public required string PlotFigureHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot inner data area background hex color.
        /// </summary>
        public required string PlotDataHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot axis line, tick, and label hex color.
        /// </summary>
        public required string PlotAxisHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot major gridline hex color.
        /// </summary>
        public required string PlotGridHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot legend background hex color.
        /// </summary>
        public required string PlotLegendBgHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot legend text hex color.
        /// </summary>
        public required string PlotLegendFontHex {
            get; init;
        }

        /// <summary>
        /// Gets the ScottPlot legend border outline hex color.
        /// </summary>
        public required string PlotLegendOutlineHex {
            get; init;
        }

        /// <summary>
        /// Returns the complete color palette for the specified theme in Light Mode or Dark Mode.
        /// </summary>
        /// <param name="theme">The active <see cref="AppTheme"/>.</param>
        /// <param name="isDarkMode"><see langword="true"/> for the theme's Dark Mode palette; <see langword="false"/> for Light Mode.</param>
        /// <returns>A populated <see cref="ThemePalette"/> matching the requested theme and mode.</returns>
        public static ThemePalette Get(AppTheme theme, bool isDarkMode) {
            return (theme, isDarkMode) switch {
                // --- DEFAULT (Standard Windows Light & Dark System Colors) ---
                (AppTheme.Default, false) => new ThemePalette {
                    DisplayName = "Default (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.SystemColors.Control,
                    PanelBg = System.Drawing.SystemColors.ControlLight,
                    MenuBg = System.Drawing.SystemColors.MenuBar,
                    PanelTextFg = System.Drawing.SystemColors.ControlText,
                    ControlBg = System.Drawing.SystemColors.Window,
                    CardBg = System.Drawing.SystemColors.Window,
                    AltRowBg = System.Drawing.Color.FromArgb(245, 247, 250),
                    TextFg = System.Drawing.SystemColors.ControlText,
                    MutedFg = System.Drawing.SystemColors.GrayText,
                    GridColor = System.Drawing.SystemColors.ControlDark,
                    HeaderBg = System.Drawing.Color.FromArgb(230, 234, 240),
                    SelectionBg = System.Drawing.SystemColors.Highlight,
                    PrimaryAccent = System.Drawing.Color.FromArgb(0, 120, 215),
                    SecondaryAccent = System.Drawing.Color.FromArgb(80, 92, 108),
                    MenuHoverBg = System.Drawing.SystemColors.MenuHighlight,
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
                    FormBg = System.Drawing.Color.FromArgb(32, 32, 32),
                    PanelBg = System.Drawing.Color.FromArgb(43, 43, 43),
                    MenuBg = System.Drawing.Color.FromArgb(38, 38, 38),
                    PanelTextFg = System.Drawing.Color.FromArgb(243, 243, 243),
                    ControlBg = System.Drawing.Color.FromArgb(51, 51, 51),
                    CardBg = System.Drawing.Color.FromArgb(43, 43, 43),
                    AltRowBg = System.Drawing.Color.FromArgb(37, 37, 37),
                    TextFg = System.Drawing.Color.FromArgb(243, 243, 243),
                    MutedFg = System.Drawing.Color.FromArgb(166, 166, 166),
                    GridColor = System.Drawing.Color.FromArgb(68, 68, 68),
                    HeaderBg = System.Drawing.Color.FromArgb(48, 48, 48),
                    SelectionBg = System.Drawing.Color.FromArgb(0, 120, 215),
                    PrimaryAccent = System.Drawing.Color.FromArgb(76, 163, 232),
                    SecondaryAccent = System.Drawing.Color.FromArgb(72, 72, 72),
                    MenuHoverBg = System.Drawing.Color.FromArgb(62, 62, 62),
                    PlotFigureHex = "#202020",
                    PlotDataHex = "#2B2B2B",
                    PlotAxisHex = "#E0E0E0",
                    PlotGridHex = "#444444",
                    PlotLegendBgHex = "#333333",
                    PlotLegendFontHex = "#F3F3F3",
                    PlotLegendOutlineHex = "#666666"
                },
                (AppTheme.MiamiDolphins, false) => new ThemePalette {
                    DisplayName = "Miami Dolphins (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(255, 247, 240),
                    PanelBg = System.Drawing.Color.FromArgb(255, 122, 0),
                    MenuBg = System.Drawing.Color.FromArgb(0, 142, 151),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(255, 238, 224),
                    TextFg = System.Drawing.Color.FromArgb(0, 64, 88),
                    MutedFg = System.Drawing.Color.FromArgb(0, 125, 134),
                    GridColor = System.Drawing.Color.FromArgb(245, 202, 168),
                    HeaderBg = System.Drawing.Color.FromArgb(0, 142, 151),
                    SelectionBg = System.Drawing.Color.FromArgb(0, 142, 151),
                    PrimaryAccent = System.Drawing.Color.FromArgb(0, 142, 151),
                    SecondaryAccent = System.Drawing.Color.FromArgb(0, 87, 120),
                    MenuHoverBg = System.Drawing.Color.FromArgb(255, 234, 214),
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
                    FormBg = System.Drawing.Color.FromArgb(11, 44, 48),
                    PanelBg = System.Drawing.Color.FromArgb(0, 95, 102),
                    MenuBg = System.Drawing.Color.FromArgb(255, 122, 0),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(18, 62, 68),
                    CardBg = System.Drawing.Color.FromArgb(15, 54, 59),
                    AltRowBg = System.Drawing.Color.FromArgb(14, 50, 55),
                    TextFg = System.Drawing.Color.FromArgb(238, 250, 250),
                    MutedFg = System.Drawing.Color.FromArgb(255, 162, 77),
                    GridColor = System.Drawing.Color.FromArgb(30, 88, 95),
                    HeaderBg = System.Drawing.Color.FromArgb(0, 74, 80),
                    SelectionBg = System.Drawing.Color.FromArgb(255, 122, 0),
                    PrimaryAccent = System.Drawing.Color.FromArgb(255, 122, 0),
                    SecondaryAccent = System.Drawing.Color.FromArgb(0, 142, 151),
                    MenuHoverBg = System.Drawing.Color.FromArgb(24, 78, 84),
                    PlotFigureHex = "#0B2C30",
                    PlotDataHex = "#0F363B",
                    PlotAxisHex = "#FF9E40",
                    PlotGridHex = "#1E585F",
                    PlotLegendBgHex = "#123E44",
                    PlotLegendFontHex = "#EEFAFA",
                    PlotLegendOutlineHex = "#FF7A00"
                },
                // --- ARIZONA CARDINALS (Light: Cardinal Red w/ Black | Dark: Black w/ Cardinal Red) ---
                (AppTheme.ArizonaCardinals, false) => new ThemePalette {
                    DisplayName = "Arizona Cardinals (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(252, 242, 245),
                    PanelBg = System.Drawing.Color.FromArgb(151, 35, 63),
                    MenuBg = System.Drawing.Color.FromArgb(24, 24, 28),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(247, 230, 234),
                    TextFg = System.Drawing.Color.FromArgb(28, 18, 22),
                    MutedFg = System.Drawing.Color.FromArgb(125, 35, 58),
                    GridColor = System.Drawing.Color.FromArgb(228, 185, 196),
                    HeaderBg = System.Drawing.Color.FromArgb(24, 24, 28),
                    SelectionBg = System.Drawing.Color.FromArgb(24, 24, 28),
                    PrimaryAccent = System.Drawing.Color.FromArgb(24, 24, 28),
                    SecondaryAccent = System.Drawing.Color.FromArgb(151, 35, 63),
                    MenuHoverBg = System.Drawing.Color.FromArgb(245, 222, 228),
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
                    FormBg = System.Drawing.Color.FromArgb(20, 20, 24),
                    PanelBg = System.Drawing.Color.FromArgb(30, 30, 35),
                    MenuBg = System.Drawing.Color.FromArgb(151, 35, 63),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(38, 38, 44),
                    CardBg = System.Drawing.Color.FromArgb(30, 30, 35),
                    AltRowBg = System.Drawing.Color.FromArgb(26, 26, 31),
                    TextFg = System.Drawing.Color.FromArgb(245, 242, 243),
                    MutedFg = System.Drawing.Color.FromArgb(225, 110, 138),
                    GridColor = System.Drawing.Color.FromArgb(78, 36, 48),
                    HeaderBg = System.Drawing.Color.FromArgb(151, 35, 63),
                    SelectionBg = System.Drawing.Color.FromArgb(151, 35, 63),
                    PrimaryAccent = System.Drawing.Color.FromArgb(151, 35, 63),
                    SecondaryAccent = System.Drawing.Color.FromArgb(44, 44, 50),
                    MenuHoverBg = System.Drawing.Color.FromArgb(72, 28, 40),
                    PlotFigureHex = "#141418",
                    PlotDataHex = "#1E1E23",
                    PlotAxisHex = "#E06D88",
                    PlotGridHex = "#4A242F",
                    PlotLegendBgHex = "#26262C",
                    PlotLegendFontHex = "#F5F2F3",
                    PlotLegendOutlineHex = "#97233F"
                },
                // --- NEW ENGLAND PATRIOTS (Light: Patriots Red w/ Navy | Dark: Navy w/ Patriots Red) ---
                (AppTheme.NewEnglandPatriots, false) => new ThemePalette {
                    DisplayName = "New England Patriots (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(253, 243, 245),
                    PanelBg = System.Drawing.Color.FromArgb(198, 12, 48),
                    MenuBg = System.Drawing.Color.FromArgb(0, 34, 68),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(248, 232, 236),
                    TextFg = System.Drawing.Color.FromArgb(0, 34, 68),
                    MutedFg = System.Drawing.Color.FromArgb(150, 24, 50),
                    GridColor = System.Drawing.Color.FromArgb(230, 190, 198),
                    HeaderBg = System.Drawing.Color.FromArgb(0, 34, 68),
                    SelectionBg = System.Drawing.Color.FromArgb(0, 34, 68),
                    PrimaryAccent = System.Drawing.Color.FromArgb(0, 34, 68),
                    SecondaryAccent = System.Drawing.Color.FromArgb(198, 12, 48),
                    MenuHoverBg = System.Drawing.Color.FromArgb(246, 224, 230),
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
                    FormBg = System.Drawing.Color.FromArgb(9, 27, 51),
                    PanelBg = System.Drawing.Color.FromArgb(0, 34, 68),
                    MenuBg = System.Drawing.Color.FromArgb(198, 12, 48),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(18, 44, 78),
                    CardBg = System.Drawing.Color.FromArgb(14, 36, 66),
                    AltRowBg = System.Drawing.Color.FromArgb(12, 32, 58),
                    TextFg = System.Drawing.Color.FromArgb(240, 245, 252),
                    MutedFg = System.Drawing.Color.FromArgb(235, 110, 132),
                    GridColor = System.Drawing.Color.FromArgb(34, 66, 108),
                    HeaderBg = System.Drawing.Color.FromArgb(0, 24, 50),
                    SelectionBg = System.Drawing.Color.FromArgb(198, 12, 48),
                    PrimaryAccent = System.Drawing.Color.FromArgb(198, 12, 48),
                    SecondaryAccent = System.Drawing.Color.FromArgb(24, 64, 112),
                    MenuHoverBg = System.Drawing.Color.FromArgb(24, 56, 98),
                    PlotFigureHex = "#091B33",
                    PlotDataHex = "#0E2442",
                    PlotAxisHex = "#F06E86",
                    PlotGridHex = "#22426C",
                    PlotLegendBgHex = "#122C4E",
                    PlotLegendFontHex = "#F0F5FC",
                    PlotLegendOutlineHex = "#C60C30"
                },
                // --- AEK ATHENS F.C. (Light: Yellow w/ Black | Dark: Black w/ Yellow) ---
                (AppTheme.AekAthens, false) => new ThemePalette {
                    DisplayName = "AEK Athens F.C. (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = false,
                    FormBg = System.Drawing.Color.FromArgb(255, 246, 204),
                    PanelBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    MenuBg = System.Drawing.Color.FromArgb(20, 20, 20),
                    PanelTextFg = System.Drawing.Color.FromArgb(18, 18, 18),
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.FromArgb(255, 251, 232),
                    AltRowBg = System.Drawing.Color.FromArgb(254, 238, 175),
                    TextFg = System.Drawing.Color.FromArgb(18, 18, 18),
                    MutedFg = System.Drawing.Color.FromArgb(95, 72, 5),
                    GridColor = System.Drawing.Color.FromArgb(224, 185, 70),
                    HeaderBg = System.Drawing.Color.FromArgb(20, 20, 20),
                    SelectionBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    PrimaryAccent = System.Drawing.Color.FromArgb(20, 20, 20),
                    SecondaryAccent = System.Drawing.Color.FromArgb(42, 42, 42),
                    MenuHoverBg = System.Drawing.Color.FromArgb(254, 232, 150),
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
                    FormBg = System.Drawing.Color.FromArgb(20, 20, 20),
                    PanelBg = System.Drawing.Color.FromArgb(14, 14, 14),
                    MenuBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(36, 36, 36),
                    CardBg = System.Drawing.Color.FromArgb(30, 30, 30),
                    AltRowBg = System.Drawing.Color.FromArgb(26, 26, 26),
                    TextFg = System.Drawing.Color.FromArgb(245, 245, 245),
                    MutedFg = System.Drawing.Color.FromArgb(253, 185, 19),
                    GridColor = System.Drawing.Color.FromArgb(75, 66, 35),
                    HeaderBg = System.Drawing.Color.FromArgb(12, 12, 12),
                    SelectionBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    PrimaryAccent = System.Drawing.Color.FromArgb(253, 185, 19),
                    SecondaryAccent = System.Drawing.Color.FromArgb(44, 44, 44),
                    MenuHoverBg = System.Drawing.Color.FromArgb(70, 58, 20),
                    PlotFigureHex = "#141414",
                    PlotDataHex = "#1E1E1E",
                    PlotAxisHex = "#FDB913",
                    PlotGridHex = "#3E3A2C",
                    PlotLegendBgHex = "#242424",
                    PlotLegendFontHex = "#F5F5F5",
                    PlotLegendOutlineHex = "#FDB913"
                },
                // --- USA (Light: Old Glory Red w/ Navy & White | Dark: Deep Navy w/ Old Glory Red) ---
                (AppTheme.Usa, false) => new ThemePalette {
                    DisplayName = "USA (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(248, 250, 254),
                    PanelBg = System.Drawing.Color.FromArgb(178, 34, 52),
                    MenuBg = System.Drawing.Color.FromArgb(60, 59, 110),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(240, 244, 252),
                    TextFg = System.Drawing.Color.FromArgb(28, 32, 68),
                    MutedFg = System.Drawing.Color.FromArgb(148, 28, 44),
                    GridColor = System.Drawing.Color.FromArgb(204, 212, 232),
                    HeaderBg = System.Drawing.Color.FromArgb(60, 59, 110),
                    SelectionBg = System.Drawing.Color.FromArgb(60, 59, 110),
                    PrimaryAccent = System.Drawing.Color.FromArgb(60, 59, 110),
                    SecondaryAccent = System.Drawing.Color.FromArgb(178, 34, 52),
                    MenuHoverBg = System.Drawing.Color.FromArgb(236, 240, 250),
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
                    FormBg = System.Drawing.Color.FromArgb(20, 22, 44),
                    PanelBg = System.Drawing.Color.FromArgb(42, 42, 82),
                    MenuBg = System.Drawing.Color.FromArgb(178, 34, 52),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(34, 36, 70),
                    CardBg = System.Drawing.Color.FromArgb(28, 30, 58),
                    AltRowBg = System.Drawing.Color.FromArgb(24, 26, 52),
                    TextFg = System.Drawing.Color.FromArgb(244, 246, 252),
                    MutedFg = System.Drawing.Color.FromArgb(228, 108, 122),
                    GridColor = System.Drawing.Color.FromArgb(58, 60, 108),
                    HeaderBg = System.Drawing.Color.FromArgb(32, 32, 66),
                    SelectionBg = System.Drawing.Color.FromArgb(178, 34, 52),
                    PrimaryAccent = System.Drawing.Color.FromArgb(178, 34, 52),
                    SecondaryAccent = System.Drawing.Color.FromArgb(60, 59, 110),
                    MenuHoverBg = System.Drawing.Color.FromArgb(52, 54, 98),
                    PlotFigureHex = "#14162C",
                    PlotDataHex = "#1C1E3A",
                    PlotAxisHex = "#E47A88",
                    PlotGridHex = "#343666",
                    PlotLegendBgHex = "#222446",
                    PlotLegendFontHex = "#F4F6FC",
                    PlotLegendOutlineHex = "#B22234"
                },
                // --- GREECE (Light: Hellenic Sky Blue w/ White | Dark: Aegean Deep Blue w/ Sky Blue & White) ---
                (AppTheme.Greece, false) => new ThemePalette {
                    DisplayName = "Greece (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(244, 249, 255),
                    PanelBg = System.Drawing.Color.FromArgb(13, 94, 175),
                    MenuBg = System.Drawing.Color.FromArgb(8, 64, 124),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(232, 243, 255),
                    TextFg = System.Drawing.Color.FromArgb(10, 48, 92),
                    MutedFg = System.Drawing.Color.FromArgb(13, 94, 175),
                    GridColor = System.Drawing.Color.FromArgb(186, 214, 245),
                    HeaderBg = System.Drawing.Color.FromArgb(13, 94, 175),
                    SelectionBg = System.Drawing.Color.FromArgb(13, 94, 175),
                    PrimaryAccent = System.Drawing.Color.FromArgb(13, 94, 175),
                    SecondaryAccent = System.Drawing.Color.FromArgb(8, 64, 124),
                    MenuHoverBg = System.Drawing.Color.FromArgb(224, 238, 255),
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
                    FormBg = System.Drawing.Color.FromArgb(10, 28, 52),
                    PanelBg = System.Drawing.Color.FromArgb(13, 56, 108),
                    MenuBg = System.Drawing.Color.FromArgb(28, 126, 224),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(18, 44, 78),
                    CardBg = System.Drawing.Color.FromArgb(15, 38, 68),
                    AltRowBg = System.Drawing.Color.FromArgb(13, 33, 60),
                    TextFg = System.Drawing.Color.FromArgb(242, 248, 255),
                    MutedFg = System.Drawing.Color.FromArgb(118, 184, 250),
                    GridColor = System.Drawing.Color.FromArgb(34, 74, 124),
                    HeaderBg = System.Drawing.Color.FromArgb(13, 68, 132),
                    SelectionBg = System.Drawing.Color.FromArgb(28, 126, 224),
                    PrimaryAccent = System.Drawing.Color.FromArgb(46, 142, 240),
                    SecondaryAccent = System.Drawing.Color.FromArgb(13, 94, 175),
                    MenuHoverBg = System.Drawing.Color.FromArgb(24, 62, 108),
                    PlotFigureHex = "#0A1C34",
                    PlotDataHex = "#0F2644",
                    PlotAxisHex = "#76B8FA",
                    PlotGridHex = "#204674",
                    PlotLegendBgHex = "#122C4E",
                    PlotLegendFontHex = "#F2F8FF",
                    PlotLegendOutlineHex = "#2E8EF0"
                },
                // --- SPARTATHLON (Sampled Banner Steel Blue #4B678A & Pure White #FFFFFF) ---
                (AppTheme.Spartathlon, false) => new ThemePalette {
                    DisplayName = "Spartathlon (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(244, 247, 251),
                    PanelBg = System.Drawing.Color.FromArgb(75, 103, 138),
                    MenuBg = System.Drawing.Color.FromArgb(60, 84, 115),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(235, 241, 248),
                    TextFg = System.Drawing.Color.FromArgb(36, 53, 75),
                    MutedFg = System.Drawing.Color.FromArgb(92, 118, 150),
                    GridColor = System.Drawing.Color.FromArgb(198, 212, 228),
                    HeaderBg = System.Drawing.Color.FromArgb(60, 84, 115),
                    SelectionBg = System.Drawing.Color.FromArgb(75, 103, 138),
                    PrimaryAccent = System.Drawing.Color.FromArgb(75, 103, 138),
                    SecondaryAccent = System.Drawing.Color.FromArgb(60, 84, 115),
                    MenuHoverBg = System.Drawing.Color.FromArgb(226, 235, 245),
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
                    FormBg = System.Drawing.Color.FromArgb(52, 73, 99),
                    PanelBg = System.Drawing.Color.FromArgb(75, 103, 138),
                    MenuBg = System.Drawing.Color.White,
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(69, 96, 130),
                    CardBg = System.Drawing.Color.FromArgb(62, 86, 116),
                    AltRowBg = System.Drawing.Color.FromArgb(58, 81, 110),
                    TextFg = System.Drawing.Color.White,
                    MutedFg = System.Drawing.Color.FromArgb(208, 221, 236),
                    GridColor = System.Drawing.Color.FromArgb(108, 131, 161),
                    HeaderBg = System.Drawing.Color.FromArgb(42, 60, 82),
                    SelectionBg = System.Drawing.Color.White,
                    PrimaryAccent = System.Drawing.Color.White,
                    SecondaryAccent = System.Drawing.Color.FromArgb(92, 121, 158),
                    MenuHoverBg = System.Drawing.Color.FromArgb(88, 117, 154),
                    PlotFigureHex = "#344963",
                    PlotDataHex = "#3E5674",
                    PlotAxisHex = "#FFFFFF",
                    PlotGridHex = "#5A7699",
                    PlotLegendBgHex = "#3E5674",
                    PlotLegendFontHex = "#FFFFFF",
                    PlotLegendOutlineHex = "#FFFFFF"
                },
                _ => Get(AppTheme.Default, isDarkMode)
            };
        }
    }
    /// 
    /// Main Windows Forms dashboard for loading, filtering, charting, and exporting Garmin and Strava workout data.
    /// 
    public partial class MainForm : Form {
        private System.Threading.CancellationTokenSource? selectionDebounceCts;
        private WorkoutSummary? currentSelectedWorkout;
        private WorkoutDetails? currentSelectedDetails;
        private ScottPlot.Plottables.Marker? gpsHoverMarker;
        private WorkoutDataStore workoutDataStore = WorkoutHelper.Load();
        private WorkoutList chronologicalWorkouts = new();
        private WorkoutSummary? lastHoveredDistanceWorkout;
        private WorkoutSummary? lastHoveredHrWorkout;
        private int lastHoveredTrackIndex = -1;
        private TabPage tabTrainingLoad = new();
        private ScottPlot.WinForms.FormsPlot plotTrainingLoad = new();
        private Panel pnlTrainingLoadHeader = new();
        private Button btnTrainingLoadHelp = new();
        private Rectangle trainingLoadHelpBadgeBounds = Rectangle.Empty;
        private System.Collections.Generic.List<TrainingLoadPoint> currentTrainingLoadSeries = new();
        private string trainingLoadBaseTitle = "Fitness, Fatigue & Form (CTL / ATL / TSB)";
        private ScottPlot.Plottables.Crosshair? trainingLoadCrosshair;

        /// 
        /// Stores each plotted workout paired with its continuous weekly X-axis coordinate
        /// on  for accurate nearest-point mouse hover readouts.
        /// 
        private System.Collections.Generic.List<(double X, WorkoutSummary Workout)> plottedDistancePoints = new();
        /// 
        /// Stores each plotted workout with valid heart rate data paired with its continuous
        /// weekly X-axis coordinate on  for nearest-point mouse hover readouts.
        /// 
        private System.Collections.Generic.List<(double X, WorkoutSummary Workout)> plottedHrPoints = new();
        /// 
        /// File path used to persist the user's chosen Garmin .FIT directory across sessions.
        /// 
        private static readonly string FolderConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpartanMetrics",
        "folder.txt");
        /// 
        /// File path used to persist imported Strava workouts across sessions.
        /// 
        private static readonly string StravaCachePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpartanMetrics",
        "strava_workouts.json");
        /// 
        /// Reads the saved default Garmin .FIT folder path from local application data,
        /// falling back to an Activity subfolder next to the executable if present.
        /// 
        /// The resolved folder path, or  if none exists.
        private static string LoadFolderPreference() {
            try {
                if(File.Exists(FolderConfigPath)) {
                    string saved = File.ReadAllText(FolderConfigPath).Trim();
                    if(!string.IsNullOrWhiteSpace(saved) && Directory.Exists(saved))
                        return saved;
                }
            }
            catch {
            }
            string localActivityFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Activity");
            if(Directory.Exists(localActivityFolder))
                return localActivityFolder;
            return string.Empty;
        }
        /// 
        /// Saves the user's chosen Garmin .FIT folder path as the default for future launches.
        /// 
        /// The directory path to save.
        private static void SaveFolderPreference(string folderPath) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(FolderConfigPath)!);
                File.WriteAllText(FolderConfigPath, folderPath);
            }
            catch {
            }
        }
        /// 
        /// Loads previously imported Strava workouts from local application data.
        /// 
        /// A list of cached Strava  records.
        private static WorkoutList LoadCachedStravaWorkouts() {
            try {
                if(File.Exists(StravaCachePath)) {
                    string json = File.ReadAllText(StravaCachePath);
                    return System.Text.Json.JsonSerializer.Deserialize<WorkoutList>(json) ?? new WorkoutList();
                }
            }
            catch {
            }
            return new WorkoutList();
        }
        /// 
        /// Saves all currently loaded Strava workouts to local application data so they reload on startup.
        /// 
        private void SaveCachedStravaWorkouts() {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(StravaCachePath)!);
                var stravaOnly = allWorkouts.Where(w => w.Source == "Strava").ToList();
                string json = JsonSerializer.Serialize(stravaOnly, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(StravaCachePath, json);
            }
            catch {
            }
        }
        /// 
        /// Tracks the user's active or saved default directory for Garmin .FIT files.
        /// 
        private string activeFitFolder = string.Empty;
        /// 
        /// Desktop Window Manager attribute ID for enabling dark title bars on Windows 10/11.
        /// 
        private const int DwmwaUseImmersiveDarkMode = 20;
        /// 
        /// Complete collection of workouts loaded from Garmin .FIT files, Garmin API, and Strava sources.
        /// 
        private WorkoutList allWorkouts = new();
        /// 
        /// Preset date range selector replacing the minimum distance filter control.
        /// 
        private ComboBox cmbDatePreset = new();
        /// 
        /// Data source filter dropdown ("All - No duplicates", "Garmin", "Strava").
        /// 
        private ComboBox cmbSource = new();
        /// 
        /// Top application menu bar providing Data, Themes, Help, and About sections.
        /// 
        private MenuStrip mainMenuStrip = new();
        /// 
        /// Right-aligned label in the top menu bar displaying the currently active theme name.
        /// 
        private ToolStripLabel lblActiveThemeBadge = new();
        /// 
        /// Container panel hosting the KPI summary cards directly above the workout grid.
        /// 

        /// <summary>
        /// Conversion factor from miles to kilometers.
        /// </summary>
        private const double MilesToKm = 1.609344;

        /// <summary>
        /// Conversion factor from miles to yards (Imperial swimming distance).
        /// </summary>
        private const double YardsPerMile = 1760.0;

        /// <summary>
        /// Conversion factor from miles to meters (Metric swimming distance).
        /// </summary>
        private const double MetersPerMile = 1609.344;

        /// <summary>
        /// Conversion factor from feet to meters (Metric elevation).
        /// </summary>
        private const double FeetToMeters = 0.3048;

        private Panel pnlKpiStrip = new();
        private System.Windows.Forms.Label lblKpiMilesValue = new();
        private System.Windows.Forms.Label lblKpiWorkoutsValue = new();
        private System.Windows.Forms.Label lblKpiTimeValue = new();
        private System.Windows.Forms.Label lblKpiElevationValue = new();
        private System.Windows.Forms.Label lblKpiAvgHrValue = new();
        /// 
        /// Subset of workouts matching the currently active UI filters.
        /// 
        private WorkoutList filteredWorkouts = new();
        /// 
        /// File path used to persist the user's selected color theme and Light/Dark mode across sessions.
        /// 
        private static readonly string ThemeConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpartanMetrics",
        "theme.txt");
        /// 
        /// Tracks the currently active color theme (defaults to standard Windows Default theme).
        /// 
        private AppTheme currentTheme = AppTheme.Default;
        /// 
        /// Tracks whether Dark Mode is active for the currently selected theme (defaults to  / Light Mode).
        /// 
        private bool isDarkMode;
        private ToolStripMenuItem menuThemeDefault = new();
        private ToolStripMenuItem menuThemeDolphins = new();
        private ToolStripMenuItem menuThemeCardinals = new();
        private ToolStripMenuItem menuThemePatriots = new();
        private ToolStripMenuItem menuThemeAek = new();
        private ToolStripMenuItem menuThemeUsa = new();
        private ToolStripMenuItem menuThemeGreece = new();
        private ToolStripMenuItem menuThemeSpartathlon = new();
        /// 
        /// Sets a Desktop Window Manager (DWM) attribute on the specified window handle.
        /// 
        /// The window handle to update.
        /// The DWM attribute identifier.
        /// The attribute value to apply.
        /// The size of  in bytes.
        /// 0 (S_OK) on success; otherwise an HRESULT error code.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        /// 
        /// Initializes a new instance of the  class, sizes it to fit the active screen,
        /// configures controls and event handlers, and restores the saved theme preference.
        /// 
        public MainForm() {
            InitializeComponent();

            // Create the Fitness, Fatigue & Form (CTL / ATL / TSB) chart tab with a top-right Help button
            tabTrainingLoad.Text = "Fitness & Form (CTL/ATL/TSB)";

            pnlTrainingLoadHeader.Dock = DockStyle.Top;
            pnlTrainingLoadHeader.Height = 32;
            pnlTrainingLoadHeader.Padding = new Padding(6, 4, 8, 2);

            btnTrainingLoadHelp.Text = "? Fitness && Form Guide";
            btnTrainingLoadHelp.AutoSize = true;
            btnTrainingLoadHelp.Dock = DockStyle.Right;
            btnTrainingLoadHelp.FlatStyle = FlatStyle.Flat;
            btnTrainingLoadHelp.Cursor = Cursors.Hand;
            btnTrainingLoadHelp.Click += (s, e) => OpenFitnessAndFormDocs();
            pnlTrainingLoadHeader.Controls.Add(btnTrainingLoadHelp);

            plotTrainingLoad.Dock = DockStyle.Fill;
            tabTrainingLoad.Controls.Add(plotTrainingLoad);
            tabTrainingLoad.Controls.Add(pnlTrainingLoadHeader);
            tabCharts.TabPages.Insert(2, tabTrainingLoad);

            // Draw a clickable "?" badge directly on the "Fitness & Form (CTL/ATL/TSB)" tab header
            tabCharts.SizeMode = TabSizeMode.Normal;
            tabCharts.Padding = new System.Drawing.Point(14, 4);
            tabCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabCharts.DrawItem += TabCharts_DrawItem;
            tabCharts.MouseUp += TabCharts_MouseUp;

            // Wire up interactive hover crosshair readouts and reset on mouse leave
            plotTrainingLoad.MouseMove += PlotTrainingLoad_MouseMove;
            plotTrainingLoad.MouseLeave += (s, e) => {
                if(trainingLoadCrosshair != null)
                    trainingLoadCrosshair.IsVisible = false;
                plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
                plotTrainingLoad.Refresh();
            };

            var workArea = Screen.FromControl(this).WorkingArea;
            int targetWidth = Math.Min(1760, (int)(workArea.Width * 0.98));
            int targetHeight = Math.Min(1080, (int)(workArea.Height * 0.98));
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new System.Drawing.Size(targetWidth, targetHeight);
            this.Location = new System.Drawing.Point(
                workArea.Left + (workArea.Width - targetWidth) / 2,
                workArea.Top + (workArea.Height - targetHeight) / 2);
            this.MinimumSize = new System.Drawing.Size(1280, 780);
            ApplyCustomAppIcon();
            InitializeMenuStrip();
            InitializeKpiCards();
            InitializeDatePresetControl();
            ConfigureGrid();
            dgvWorkouts.CellDoubleClick += dgvWorkouts_CellDoubleClick;
            plotElevation.MouseMove += plotElevation_MouseMove;
            plotDistance.MouseMove += plotDistance_MouseMove;
            plotHrPace.MouseMove += plotHrPace_MouseMove;
            plotDistance.MouseLeave += plotDistance_MouseLeave;
            plotHrPace.MouseLeave += plotHrPace_MouseLeave;
            plotElevation.MouseLeave += (s, e) => {
                lastHoveredTrackIndex = -1;
                if(gpsHoverMarker != null && gpsHoverMarker.IsVisible) {
                    gpsHoverMarker.IsVisible = false;
                    plotGpsMap.Refresh();
                }
            };
            (currentTheme, isDarkMode) = LoadThemePreference();

            isMetricUnits = LoadUnitsPreference();
            menuUnitsImperial.Checked = !isMetricUnits;
            menuUnitsMetric.Checked = isMetricUnits;
            chkDarkMode.CheckedChanged -= chkDarkMode_CheckedChanged;
            chkDarkMode.Checked = isDarkMode;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
            ApplyTheme(currentTheme, isDarkMode);
            this.Shown += MainForm_Shown;
        }

        /// <summary>
        /// Opens the modal Race Countdown, Multi-Sport Pace Calculator, and Mileage Goals dialog
        /// anchored to the currently selected start date and active measurement unit system.
        /// </summary>
        private void OpenRaceGoalsDialog() {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            WorkoutDataStore store = WorkoutHelper.Load();
            using var dlg = new RaceGoalsForm(store, allWorkouts, palette, dtpStart.Value.Date, isMetricUnits);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Opens the modal UltraSignup Official Personal Records (PRs) and race history dialog
        /// styled with the currently active <see cref="AppTheme"/> and Light/Dark mode palette.
        /// </summary>
        private void OpenUltraSignupPrDialog() {
            ThemePalette activePalette = ThemePalette.Get(currentTheme, isDarkMode);
            using var dlg = new UltraSignupPrForm(this.Icon, activePalette, isMetricUnits);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Builds a concise one-line summary of the next upcoming target race and countdown
        /// for display inside the Races dropdown menu.
        /// </summary>
        /// <returns>A formatted string displaying the next upcoming race, date, and days remaining.</returns>
        private string BuildRaceGoalMenuSummary() {
            WorkoutDataStore store = WorkoutHelper.Load();
            TargetRaceEntry? nextRace = store.TargetRaces
                .Where(r => r.RaceDate.Date >= DateTime.Today)
                .OrderBy(r => r.RaceDate)
                .FirstOrDefault();

            return nextRace == null
                ? "Next Race: None set"
                : $"Next Race: {nextRace.Name} ({nextRace.RaceDate:MM/dd/yyyy} — {(nextRace.RaceDate.Date - DateTime.Today).Days}d)";
        }

        /// 
        /// Cleans up background resources, including stopping , when the main form closes.
        /// 
        /// A  containing the form closing event data.
        protected override void OnFormClosing(FormClosingEventArgs e) {
            // Shut down the local DocFX documentation HTTP listener if it is running
            LocalDocsServer.Stop();
            // Continue with standard Windows Forms closing behavior
            base.OnFormClosing(e);
        }
        /// 
        /// Activates the chosen theme in its default Light Mode and persists the preference.
        /// 
        /// The  to activate.
        private void SelectTheme(AppTheme theme) {
            currentTheme = theme;
            isDarkMode = false;
            SaveThemePreference(currentTheme, isDarkMode);
            chkDarkMode.CheckedChanged -= chkDarkMode_CheckedChanged;
            chkDarkMode.Checked = false;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
            ApplyTheme(currentTheme, isDarkMode);
            UpdateCharts();
        }

        /// <summary>
        /// File path used to persist the user's selected measurement system (Imperial or Metric).
        /// </summary>
        private static readonly string UnitsConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "units.txt");

        /// <summary>
        /// Tracks whether Metric units (km, meters, km/h) are active instead of Imperial units (miles, yards, feet, mph).
        /// </summary>
        private bool isMetricUnits;

        /// <summary>
        /// Menu item selecting Imperial measurement units (miles, yards, feet).
        /// </summary>
        private ToolStripMenuItem menuUnitsImperial = new();

        /// <summary>
        /// Menu item selecting Metric measurement units (kilometers, meters).
        /// </summary>
        private ToolStripMenuItem menuUnitsMetric = new();

        /// <summary>
        /// Right-aligned label in the top menu bar displaying the active measurement system (Imperial or Metric).
        /// </summary>
        private ToolStripLabel lblActiveUnitsBadge = new();

        /// <summary>
        /// Loads the saved measurement unit preference from local application data, defaulting to Imperial.
        /// </summary>
        /// <returns><see langword="true"/> if Metric is saved; otherwise, <see langword="false"/> for Imperial.</returns>
        private static bool LoadUnitsPreference() {
            try {
                if(File.Exists(UnitsConfigPath)) {
                    string saved = File.ReadAllText(UnitsConfigPath).Trim();
                    return string.Equals(saved, "Metric", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch {
            }
            return false;
        }

        /// <summary>
        /// Persists the user's measurement unit selection (Imperial or Metric) to local application data.
        /// </summary>
        /// <param name="metric"><see langword="true"/> to save Metric; <see langword="false"/> to save Imperial.</param>
        private static void SaveUnitsPreference(bool metric) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(UnitsConfigPath)!);
                File.WriteAllText(UnitsConfigPath, metric ? "Metric" : "Imperial");
            }
            catch {
            }
        }

        /// <summary>
        /// Switches between Imperial and Metric measurement units, persists the preference,
        /// updates the right-aligned menu badge, and refreshes all dashboard grids, KPI cards, charts, and summaries.
        /// </summary>
        /// <param name="metric"><see langword="true"/> to activate Metric units; <see langword="false"/> for Imperial.</param>
        private void SelectUnits(bool metric) {
            isMetricUnits = metric;
            SaveUnitsPreference(isMetricUnits);
            menuUnitsImperial.Checked = !isMetricUnits;
            menuUnitsMetric.Checked = isMetricUnits;
            lblActiveUnitsBadge.Text = isMetricUnits ? "Units: Metric" : "Units: Imperial";

            if(cmbChartMetric.SelectedItem?.ToString() != "Duration (Minutes)") {
                string targetMetric = isMetricUnits ? "Distance (Kilometers)" : "Distance (Miles)";
                if(cmbChartMetric.Items.Contains(targetMetric))
                    cmbChartMetric.SelectedItem = targetMetric;
            }

            ConfigureGrid();
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;
            if(currentSelectedDetails != null) {
                ConfigureLapsGrid();
                dgvLaps.DataSource = null;
                dgvLaps.DataSource = currentSelectedDetails.Laps;
                if(currentSelectedWorkout != null)
                    RenderGpsAndElevation(currentSelectedWorkout, currentSelectedDetails.TrackPoints);
            }
            UpdateKpiCards();
            UpdateCharts();
            UpdateFancySummary();
        }

        /// 
        /// Reads the saved theme and Light/Dark mode preference from local application data,
        /// defaulting to Default Light Mode.
        /// 
        /// A tuple containing the saved  and Dark Mode flag.
        private static (AppTheme Theme, bool IsDark) LoadThemePreference() {
            try {
                if(File.Exists(ThemeConfigPath)) {
                    string saved = File.ReadAllText(ThemeConfigPath).Trim();
                    string[] parts = saved.Split('|');
                    if(Enum.TryParse(parts[0], true, out AppTheme parsed)) {
                        bool dark = parts.Length > 1 && bool.TryParse(parts[1], out bool parsedDark) && parsedDark;
                        return (parsed, dark);
                    }
                }
            }
            catch {
            }
            return (AppTheme.Default, false);
        }
        /// 
        /// Saves the user's selected color theme and Light/Dark mode state to local application data.
        /// 
        /// The active .
        ///  if Dark Mode is enabled; otherwise .
        private static void SaveThemePreference(AppTheme theme, bool dark) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(ThemeConfigPath)!);
                File.WriteAllText(ThemeConfigPath, $"{theme}|{dark}");
            }
            catch {
            }
        }
        /// 
        /// Extracts the embedded application icon from the executable and assigns it to the form title bar and taskbar.
        /// 
        private void ApplyCustomAppIcon() {
            try {
                System.Drawing.Icon? exeIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if(exeIcon != null)
                    this.Icon = exeIcon;
            }
            catch {
            }
        }

        /// <summary>
        /// Hides the redundant <see cref="btnLoadFolder"/> button from the toolbar, shifts adjacent controls left,
        /// replaces <see cref="numMinDistance"/> with a date preset dropdown, and adds the <see cref="cmbSource"/> filter.
        /// </summary>
        private void InitializeDatePresetControl() {
            int shiftLeft = btnLoadFolder.Width + 8;
            btnLoadFolder.Visible = false;
            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl != btnLoadFolder && ctrl.Left > btnLoadFolder.Left)
                    ctrl.Left -= shiftLeft;
            }

            System.Drawing.Point presetLocation = numMinDistance.Location;

            // Format Start Date and End Date as MM/dd/yyyy with leading zeros and Monday calendar start
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "MM/dd/yyyy";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "MM/dd/yyyy";
            RaceGoalsForm.ConfigureMondayCalendar(dtpStart);
            RaceGoalsForm.ConfigureMondayCalendar(dtpEnd);

            System.Windows.Forms.Label? rangeLabel = null;

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl && lbl.Text.Contains("Min", StringComparison.OrdinalIgnoreCase)) {
                    lbl.Text = "Range:";
                    rangeLabel = lbl;
                    break;
                }
            }

            int newWidth = 122;
            cmbDatePreset = new ComboBox {
                Name = "cmbDatePreset",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = presetLocation,
                Size = new System.Drawing.Size(newWidth, numMinDistance.Height),
                Font = numMinDistance.Font,
                TabIndex = numMinDistance.TabIndex
            };

            cmbDatePreset.Items.AddRange(new object[] {
                "This Week",
                "Last Week",
                "This Month",
                "Last Month",
                "Last 7 Days",
                "Last 30 Days",
                "Last 60 Days",
                "This Year",
                "Last Year",
                "Last Two Years",
                "Last Five Years",
                "Last Ten Years",
                "All Time"
            });

            cmbDatePreset.SelectedIndex = 0;
            cmbDatePreset.SelectedIndexChanged += cmbDatePreset_SelectedIndexChanged;
            numMinDistance.Visible = false;
            pnlTop.Controls.Add(cmbDatePreset);

            var lblSource = new System.Windows.Forms.Label {
                Name = "lblSource",
                Text = "Source:",
                AutoSize = true,
                Font = lblSport.Font,
                Location = new System.Drawing.Point(cmbDatePreset.Right + 10, lblSport.Top)
            };

            cmbSource = new ComboBox {
                Name = "cmbSource",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = cmbDatePreset.Font,
                Size = new System.Drawing.Size(168, cmbDatePreset.Height),
                Location = new System.Drawing.Point(cmbDatePreset.Right + 10, cmbDatePreset.Top)
            };

            cmbSource.Items.AddRange(new object[] { "All (Unique Entries Only)", "Garmin", "Strava" });
            cmbSource.SelectedIndex = 0;
            cmbSource.SelectedIndexChanged += (s, e) => ApplyFilters();
            pnlTop.Controls.Add(lblSource);
            pnlTop.Controls.Add(cmbSource);
            cmbDatePreset.BringToFront();

            var topLabels = new System.Collections.Generic.List<System.Windows.Forms.Label>();
            var bottomControls = new System.Collections.Generic.List<System.Windows.Forms.Control>();

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl) {
                    if(lbl != rangeLabel && lbl.Left >= numMinDistance.Left)
                        topLabels.Add(lbl);
                }
                else if(ctrl != numMinDistance && ctrl != cmbDatePreset && ctrl != chkDarkMode && ctrl.Left >= numMinDistance.Left) {
                    bottomControls.Add(ctrl);
                }
            }

            topLabels.Sort((a, b) => a.Left.CompareTo(b.Left));
            bottomControls.Sort((a, b) => a.Left.CompareTo(b.Left));

            int currentLeft = cmbDatePreset.Right + 10;

            for(int i = 0; i < bottomControls.Count; i++) {
                Control ctrl = bottomControls.ElementAt(i);
                if(ctrl is ComboBox && ctrl != cmbSource && ctrl.Width > 125)
                    ctrl.Width = 125;
                ctrl.Left = currentLeft;
                if(ctrl is ComboBox && i < topLabels.Count)
                    topLabels.ElementAt(i).Left = ctrl.Left;
                currentLeft = ctrl.Right + 8;
            }

            chkDarkMode.AutoSize = true;
            chkDarkMode.Left = currentLeft + 6;
            chkDarkMode.Top = cmbDatePreset.Top + (cmbDatePreset.Height - chkDarkMode.Height) / 2;
            chkDarkMode.BringToFront();
        }

        /// 
        /// Updates the start and end date pickers and refreshes the dashboard when a date preset is selected.
        /// 
        /// The date preset .
        /// An  instance containing the event data.
        private void cmbDatePreset_SelectedIndexChanged(object? sender, EventArgs e) {
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }

        /// 
        /// Sets dtpStart and dtpEnd according to the specified preset name.
        /// 
        /// The selected date range preset label.
        private void ApplyDatePreset(string preset) {
            DateTime today = DateTime.Today;
            int daysSinceMonday = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime currentWeekMonday = today.AddDays(-daysSinceMonday);
            switch(preset) {
                case "Last Week":
                DateTime lastWeekMonday = currentWeekMonday.AddDays(-7);
                dtpStart.Value = lastWeekMonday;
                dtpEnd.Value = lastWeekMonday.AddDays(6);
                break;
                case "This Month":
                dtpStart.Value = new DateTime(today.Year, today.Month, 1);
                dtpEnd.Value = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                break;
                case "Last Month":
                DateTime firstOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                dtpStart.Value = firstOfLastMonth;
                dtpEnd.Value = new DateTime(firstOfLastMonth.Year, firstOfLastMonth.Month, DateTime.DaysInMonth(firstOfLastMonth.Year, firstOfLastMonth.Month));
                break;
                case "Last 7 Days":
                dtpStart.Value = today.AddDays(-6);
                dtpEnd.Value = today;
                break;
                case "Last 30 Days":
                dtpStart.Value = today.AddDays(-29);
                dtpEnd.Value = today;
                break;
                case "Last 60 Days":
                dtpStart.Value = today.AddDays(-59);
                dtpEnd.Value = today;
                break;
                case "This Year":
                dtpStart.Value = new DateTime(today.Year, 1, 1);
                dtpEnd.Value = new DateTime(today.Year, 12, 31);
                break;
                case "Last Year":
                int lastYear = today.Year - 1;
                dtpStart.Value = new DateTime(lastYear, 1, 1);
                dtpEnd.Value = new DateTime(lastYear, 12, 31);
                break;
                case "Last Two Years":
                dtpStart.Value = today.AddYears(-2);
                dtpEnd.Value = today;
                break;
                case "Last Five Years":
                dtpStart.Value = today.AddYears(-5);
                dtpEnd.Value = today;
                break;
                case "Last Ten Years":
                dtpStart.Value = today.AddYears(-10);
                dtpEnd.Value = today;
                break;
                case "All Time":
                var validDates = allWorkouts
                .Where(w => w.Date > dtpStart.MinDate && w.Date <= dtpEnd.MaxDate)
                .Select(w => w.Date.Date)
                .ToList();
                if(validDates.Count > 0) {
                    dtpStart.Value = validDates.Min();
                    dtpEnd.Value = validDates.Max();
                }
                break;
                case "This Week":
                default:
                dtpStart.Value = currentWeekMonday;
                dtpEnd.Value = currentWeekMonday.AddDays(6);
                break;
            }
        }
        /// 
        /// Creates a row of five KPI summary cards docked directly beneath the top filter toolbar.
        /// 
        private void InitializeKpiCards() {
            pnlKpiStrip = new Panel {
                Name = "pnlKpiStrip",
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(12, 8, 12, 8)
            };
            var table = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            for(int i = 0; i < 5; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            table.Controls.Add(CreateKpiCard("TOTAL DISTANCE", "0.00 mi", System.Drawing.Color.FromArgb(46, 160, 67), out lblKpiMilesValue), 0, 0);
            table.Controls.Add(CreateKpiCard("WORKOUTS", "0", System.Drawing.Color.FromArgb(56, 139, 253), out lblKpiWorkoutsValue), 1, 0);
            table.Controls.Add(CreateKpiCard("MOVING TIME", "0h 0m", System.Drawing.Color.FromArgb(163, 113, 247), out lblKpiTimeValue), 2, 0);
            table.Controls.Add(CreateKpiCard("TOTAL ELEVATION", "0 ft", System.Drawing.Color.FromArgb(219, 109, 40), out lblKpiElevationValue), 3, 0);
            table.Controls.Add(CreateKpiCard("AVG HEART RATE", "-- bpm", System.Drawing.Color.FromArgb(218, 54, 51), out lblKpiAvgHrValue), 4, 0);
            pnlKpiStrip.Controls.Add(table);
            this.Controls.Add(pnlKpiStrip);
            mainMenuStrip.SendToBack();
            pnlTop.BringToFront();
            pnlKpiStrip.BringToFront();
            splitMain.BringToFront();
        }

        /// 
        /// Builds an individual KPI card panel with a colored left accent bar, uppercase title, and bold metric value.
        /// 
        /// The uppercase metric header label.
        /// The initial formatted value displayed before workouts load.
        /// The default color of the vertical accent stripe.
        /// Receives a reference to the value  for later updates.
        /// A configured KPI card .
        private static Panel CreateKpiCard(
        string title,
        string initialValue,
        System.Drawing.Color accentColor,
        out System.Windows.Forms.Label valueLabel) {
            var card = new Panel {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 5, 0),
                Tag = "KpiCard"
            };
            var accentBar = new Panel {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor,
                Tag = "KpiAccent"
            };
            var lblTitle = new System.Windows.Forms.Label {
                Text = title,
                Font = new System.Drawing.Font("Segoe UI", 7.75f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(14, 8),
                AutoSize = true,
                Tag = "KpiTitle"
            };
            valueLabel = new System.Windows.Forms.Label {
                Text = initialValue,
                Font = new System.Drawing.Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(13, 25),
                AutoSize = true,
                Tag = "KpiValue"
            };
            card.Controls.Add(accentBar);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }

        /// 
        /// Refreshes all five KPI summary cards using the currently filtered workouts.
        /// 
        private void UpdateKpiCards() {
            if(filteredWorkouts.Count == 0) {
                lblKpiMilesValue.Text = "0.00 mi";
                lblKpiWorkoutsValue.Text = "0";
                lblKpiTimeValue.Text = "0h 0m";
                lblKpiElevationValue.Text = "0 ft";
                lblKpiAvgHrValue.Text = "-- bpm";
                return;
            }
            double totalMiles = filteredWorkouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            int totalAscent = filteredWorkouts.Sum(w => w.TotalAscentFeet);
            double avgHr = filteredWorkouts
            .Where(w => w.AvgHeartRate > 0)
            .Select(w => (double)w.AvgHeartRate)
            .DefaultIfEmpty(0)
            .Average();
            lblKpiMilesValue.Text = $"{totalMiles:F2} mi";
            lblKpiWorkoutsValue.Text = $"{filteredWorkouts.Count}";
            lblKpiTimeValue.Text = $"{(int)totalTime.TotalHours}h {totalTime.Minutes}m";
            lblKpiElevationValue.Text = $"{totalAscent:N0} ft";
            lblKpiAvgHrValue.Text = avgHr > 0 ? $"{avgHr:F0} bpm" : "-- bpm";
        }

        /// 
        /// Applies dark or light styling to the native Windows title bar via DWM.
        /// 
        ///  to enable dark title bar rendering; otherwise .
        private void ApplyDarkTitleBar(bool dark) {
            if(IsHandleCreated) {
                int useDark = dark ? 1 : 0;
                DwmSetWindowAttribute(this.Handle, DwmwaUseImmersiveDarkMode, ref useDark, sizeof(int));
            }
        }

        /// 
        /// Loads cached Garmin API and Strava workouts immediately on startup, scans any configured local
        /// .FIT folder, and silently checks Garmin Connect for new activities in the background.
        /// 
        /// The  instance.
        /// An  instance containing the event data.
        private async void MainForm_Shown(object? sender, EventArgs e) {
            ApplyDarkTitleBar(ThemePalette.Get(currentTheme, isDarkMode).UseDarkTitleBar);
            var cachedApiGarmin = GarminApiClient.LoadCachedWorkouts();
            if(cachedApiGarmin.Count > 0) {
                allWorkouts.AddRange(cachedApiGarmin);
                MergeStravaList(LoadCachedStravaWorkouts());
                allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
                RefreshSportDropdown();
                ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
                ApplyFilters();
                await SyncNewGarminActivitiesSilentlyAsync();
                return;
            }
            activeFitFolder = LoadFolderPreference();
            if(!string.IsNullOrEmpty(activeFitFolder) && Directory.Exists(activeFitFolder)) {
                await LoadWorkoutsAsync(activeFitFolder, isStartup: true);
                await SyncNewGarminActivitiesSilentlyAsync();
            }
            else if(!string.IsNullOrWhiteSpace(GarminApiClient.LoadSavedApiKey())) {
                await SyncNewGarminActivitiesSilentlyAsync();
            }
            else {
                PromptForDefaultFitFolder(
                "Welcome to SpartanMetrics!\n\n" +
                "You can sync directly from Garmin Connect via Data > Sync Garmin Connect (API)...\n" +
                "or select a local folder containing Garmin .FIT files below.");
            }
        }

        /// 
        /// Silently queries Garmin Connect for any newly uploaded workouts since the last sync
        /// and updates the dashboard and local cache if new sessions are found.
        /// 
        /// A  representing the asynchronous background sync.
        private async Task SyncNewGarminActivitiesSilentlyAsync() {
            string savedApiKey = GarminApiClient.LoadSavedApiKey();
            if(string.IsNullOrWhiteSpace(savedApiKey))
                return;
            try {
                var knownIds = allWorkouts
                .Where(w => w.Source == "Garmin" && !string.IsNullOrEmpty(w.GarminActivityId))
                .Select(w => w.GarminActivityId)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var newWorkouts = await GarminApiClient.FetchNewActivitiesAsync(savedApiKey, knownIds);
                if(newWorkouts.Count == 0)
                    return;
                allWorkouts.AddRange(newWorkouts);
                allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
                GarminApiClient.SaveCachedWorkouts(allWorkouts);
                RefreshSportDropdown();
                ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
                ApplyFilters();
            }
            catch {
                // Silently keep cached workouts if offline or if the Personal API Key has expired
            }
        }

        /// <summary>
        /// Opens the DocFX Fitness &amp; Form (<c>docs/training-load.html</c>) guide in the user's browser,
        /// falling back to a built-in dialog if the local DocFX site is unavailable.
        /// </summary>
        private void OpenFitnessAndFormDocs() {
            if(LocalDocsServer.OpenDocumentation("docs/training-load.html"))
                return;

            MessageBox.Show(
                this,
                "Fitness & Form (CTL / ATL / TSB) tracks your 42-day Fitness (CTL), 7-day Fatigue (ATL), and Form (TSB = CTL - ATL).\n\n" +
                "The DocFX _site folder was not found. Run 'docfx build' to enable the full web guide.",
                "Fitness & Form (CTL / ATL / TSB)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// 
        /// Applies the selected theme and Light/Dark mode palette to all controls, menus, grids, KPI cards, and charts.
        /// 
        /// The active .
        ///  for Dark Mode;  for Light Mode.
        private void ApplyTheme(AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            ApplyDarkTitleBar(palette.UseDarkTitleBar);
            tabTrainingLoad.BackColor = palette.FormBg;
            pnlTrainingLoadHeader.BackColor = palette.FormBg;
            btnTrainingLoadHelp.BackColor = palette.CardBg;
            btnTrainingLoadHelp.ForeColor = palette.TextFg;
            btnTrainingLoadHelp.FlatAppearance.BorderColor = palette.HeaderBg;
            StylePlot(plotTrainingLoad, theme, darkMode);
            tabCharts.Invalidate();
            menuThemeDefault.Checked = theme == AppTheme.Default;
            menuThemeDolphins.Checked = theme == AppTheme.MiamiDolphins;
            menuThemeCardinals.Checked = theme == AppTheme.ArizonaCardinals;
            menuThemePatriots.Checked = theme == AppTheme.NewEnglandPatriots;
            menuThemeAek.Checked = theme == AppTheme.AekAthens;
            menuThemeUsa.Checked = theme == AppTheme.Usa;
            menuThemeGreece.Checked = theme == AppTheme.Greece;
            menuThemeSpartathlon.Checked = theme == AppTheme.Spartathlon;
            this.BackColor = palette.FormBg;
            this.ForeColor = palette.TextFg;
            splitMain.BackColor = palette.GridColor;
            splitGps.BackColor = palette.GridColor;

            // MenuStrip & top-right active theme badge styling
            mainMenuStrip.Renderer = new ToolStripProfessionalRenderer(new ThemedMenuColorTable(theme, darkMode));
            mainMenuStrip.BackColor = palette.MenuBg;
            bool darkMenuText = (theme == AppTheme.AekAthens && darkMode) || (theme == AppTheme.Spartathlon && darkMode);
            System.Drawing.Color menuBarTextFg = darkMenuText
            ? System.Drawing.Color.FromArgb(36, 53, 75)
            : palette.PanelTextFg;
            mainMenuStrip.ForeColor = menuBarTextFg;
            lblActiveThemeBadge.Text = $"Theme: {palette.DisplayName}";
            lblActiveThemeBadge.ForeColor = menuBarTextFg;
            foreach(ToolStripItem item in mainMenuStrip.Items) {
                item.ForeColor = menuBarTextFg;
                if(item is ToolStripMenuItem topItem) {
                    foreach(ToolStripItem subItem in topItem.DropDownItems) {
                        subItem.BackColor = palette.ControlBg;
                        subItem.ForeColor = palette.TextFg;
                    }
                }
            }
            // Top filter toolbar styling
            pnlTop.BackColor = palette.PanelBg;
            pnlTop.ForeColor = palette.PanelTextFg;
            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label || ctrl is CheckBox)
                    ctrl.ForeColor = palette.PanelTextFg;
                else if(ctrl is ComboBox || ctrl is NumericUpDown) {
                    ctrl.BackColor = palette.ControlBg;
                    ctrl.ForeColor = palette.TextFg;
                }
                else if(ctrl is Button btn) {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = palette.SecondaryAccent;
                    btn.Cursor = Cursors.Hand;
                    if(btn == btnApplyFilter) {
                        btn.BackColor = palette.PrimaryAccent;
                        btn.ForeColor = (theme == AppTheme.AekAthens && darkMode) || (theme == AppTheme.Spartathlon && darkMode)
                        ? System.Drawing.Color.FromArgb(18, 18, 18)
                        : System.Drawing.Color.White;
                    }
                    else {
                        btn.BackColor = palette.SecondaryAccent;
                        btn.ForeColor = System.Drawing.Color.White;
                    }
                }
            }
            // KPI Cards styling
            pnlKpiStrip.BackColor = palette.FormBg;
            foreach(Control stripChild in pnlKpiStrip.Controls) {
                if(stripChild is TableLayoutPanel kpiTable) {
                    foreach(Control card in kpiTable.Controls) {
                        card.BackColor = palette.CardBg;
                        foreach(Control child in card.Controls) {
                            if(child is System.Windows.Forms.Label lbl)
                                lbl.ForeColor = lbl.Tag?.ToString() == "KpiTitle" ? palette.MutedFg : palette.TextFg;
                            else if(child is Panel accent && accent.Tag?.ToString() == "KpiAccent")
                                accent.BackColor = palette.PrimaryAccent;
                        }
                    }
                }
            }
            // Grids, tab container, and all seven tab pages
            StyleDataGridView(dgvWorkouts, palette);
            StyleDataGridView(dgvLaps, palette);
            tabCharts.BackColor = palette.FormBg;
            tabDistance.BackColor = palette.FormBg;
            tabHrPace.BackColor = palette.FormBg;
            tabSummary.BackColor = palette.FormBg;
            tabSportPie.BackColor = palette.FormBg;
            tabWeekly.BackColor = palette.FormBg;
            tabLaps.BackColor = palette.FormBg;
            tabGpsRoute.BackColor = palette.FormBg;
            rtbSummary.BackColor = palette.CardBg;
            rtbSummary.ForeColor = palette.TextFg;

            // Style all six ScottPlot controls (including GPS Route and Elevation Profile)
            StylePlot(plotDistance, theme, darkMode);
            StylePlot(plotHrPace, theme, darkMode);
            StylePlot(plotSportPie, theme, darkMode);
            StylePlot(plotWeekly, theme, darkMode);
            StylePlot(plotGpsMap, theme, darkMode);
            StylePlot(plotElevation, theme, darkMode);
        }

        /// <summary>
        /// Custom-draws the chart tab headers so the <c>Fitness &amp; Form (CTL/ATL/TSB)</c> tab
        /// displays an interactive <c>?</c> help badge directly on its tab strip.
        /// </summary>
        private void TabCharts_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= tabCharts.TabPages.Count)
                return;

            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            TabPage page = tabCharts.TabPages[e.Index];
            bool isSelected = e.Index == tabCharts.SelectedIndex;

            System.Drawing.Color bgColor = isSelected ? palette.CardBg : palette.FormBg;
            System.Drawing.Color fgColor = palette.TextFg;

            using var bgBrush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            if(page == tabTrainingLoad) {
                int badgeSize = 16;
                int badgeX = e.Bounds.Right - badgeSize - 6;
                int badgeY = e.Bounds.Top + (e.Bounds.Height - badgeSize) / 2;
                trainingLoadHelpBadgeBounds = new Rectangle(badgeX, badgeY, badgeSize, badgeSize);

                Rectangle textRect = new(e.Bounds.X + 4, e.Bounds.Y, badgeX - e.Bounds.X - 6, e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    e.Font ?? Font,
                    textRect,
                    fgColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var badgeBrush = new SolidBrush(palette.HeaderBg);
                e.Graphics.FillEllipse(badgeBrush, trainingLoadHelpBadgeBounds);

                using var badgeFont = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
                TextRenderer.DrawText(
                    e.Graphics,
                    "?",
                    badgeFont,
                    trainingLoadHelpBadgeBounds,
                    System.Drawing.Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else {
                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    e.Font ?? Font,
                    e.Bounds,
                    fgColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>
        /// Opens the <c>docs/training-load.html</c> guide when the user clicks the <c>?</c> badge
        /// on the <c>Fitness &amp; Form (CTL/ATL/TSB)</c> tab header.
        /// </summary>
        private void TabCharts_MouseUp(object? sender, MouseEventArgs e) {
            if(e.Button == MouseButtons.Left && trainingLoadHelpBadgeBounds.Contains(e.Location))
                OpenFitnessAndFormDocs();
        }

        /// <summary>
        /// Displays an explanatory dialog describing how Fitness (CTL), Fatigue (ATL),
        /// Form (TSB), and daily Training Stress Score (TSS) are calculated and interpreted.
        /// </summary>
        private void ShowFitnessAndFormHelp() {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);

            using var dlg = new Form {
                Text = "Fitness & Form (CTL / ATL / TSB) Guide",
                Size = new Size(640, 520),
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = palette.FormBg,
                ForeColor = palette.TextFg
            };

            var rtb = new RichTextBox {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = palette.CardBg,
                ForeColor = palette.TextFg,
                Font = new System.Drawing.Font("Segoe UI", 10f),
                Padding = new Padding(12),
                Text =
                    "FITNESS & FORM (CTL / ATL / TSB)\n" +
                    "============================================================\n\n" +
                    "The Fitness & Form chart models how your body adapts to training stress and recovery over time so you can build endurance safely and peak for race day.\n\n" +
                    "1. HOW DAILY TRAINING STRESS (TSS) IS CALCULATED\n" +
                    "• Heart-Rate Based (hrTSS): When heart rate is recorded, effort is computed using Heart Rate Reserve (TRIMP) normalized so 1 hour at lactate threshold equals 100 TSS.\n" +
                    "• Duration Fallback: When heart rate is absent (pool swims, strength), TSS is estimated from duration (~50 TSS/hr for aerobic sports; ~35 TSS/hr for strength, walking, or yoga).\n\n" +
                    "2. THE THREE TREND LINES (WITH 60-DAY WARM-UP)\n" +
                    "• Fitness — Chronic Training Load (CTL, Blue): 42-day rolling weighted average of daily TSS representing long-term aerobic conditioning.\n" +
                    "• Fatigue — Acute Training Load (ATL, Orange): 7-day rolling weighted average of daily TSS reflecting short-term strain.\n" +
                    "• Form — Training Stress Balance (TSB, Green): Fitness minus Fatigue (CTL - ATL), showing net freshness.\n\n" +
                    "3. INTERPRETING YOUR FORM (TSB) SCORE\n" +
                    "• +5 or higher (Fresh / Race Ready): Fatigue has cleared while fitness stays high — ideal for key races.\n" +
                    "• -10 to +5 (Optimal Training): Balanced load for steady, sustainable progress.\n" +
                    "• -25 to -10 (Productive Overload): Normal during heavy build blocks and peak marathon/ultra weeks.\n" +
                    "• Below -25 (High Fatigue / Taper Needed): Heavy accumulated strain; schedule extra recovery.\n\n" +
                    "4. INTERACTIVE CHART TIPS\n" +
                    "• Hover anywhere over the chart to inspect that day's exact Daily TSS, Fitness, Fatigue, and Form.\n" +
                    "• Use the top Source, Activity, and Date Preset filters to isolate a single sport or view combined load."
            };

            var pnlBottom = new Panel {
                Dock = DockStyle.Bottom,
                Height = 46,
                Padding = new Padding(10, 8, 12, 8),
                BackColor = palette.FormBg
            };

            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Right,
                Width = 90,
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.HeaderBg,
                ForeColor = System.Drawing.Color.White
            };

            pnlBottom.Controls.Add(btnClose);
            dlg.Controls.Add(rtb);
            dlg.Controls.Add(pnlBottom);
            dlg.AcceptButton = btnClose;
            dlg.ShowDialog(this);
        }

        /// 
        /// Applies modern flat styling, row height, and header padding to a .
        /// 
        /// The  to style.
        /// The active .
        private static void StyleDataGridView(DataGridView grid, ThemePalette palette) {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.BackgroundColor = palette.FormBg;
            grid.GridColor = palette.GridColor;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.HeaderBg.GetBrightness() > 0.6f
            ? System.Drawing.Color.FromArgb(24, 24, 24)
            : System.Drawing.Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.DefaultCellStyle.BackColor = palette.FormBg;
            grid.DefaultCellStyle.ForeColor = palette.TextFg;
            grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25f);
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.DefaultCellStyle.SelectionBackColor = palette.SelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = palette.WhiteSelectionText ? System.Drawing.Color.White : System.Drawing.Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
        }

        /// 
        /// Styles an individual ScottPlot control's backgrounds, axes, gridlines, and legend for the active theme and Light/Dark mode.
        /// 
        /// The  control to style.
        /// The active .
        ///  for Dark Mode;  for Light Mode.
        private void StylePlot(ScottPlot.WinForms.FormsPlot plotControl, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            var plot = plotControl.Plot;
            plot.Benchmark.IsVisible = false;
            plot.FigureBackground.Color = ScottPlot.Color.FromHex(palette.PlotFigureHex);
            plot.DataBackground.Color = ScottPlot.Color.FromHex(palette.PlotDataHex);
            plot.Axes.Color(ScottPlot.Color.FromHex(palette.PlotAxisHex));
            plot.Grid.MajorLineColor = ScottPlot.Color.FromHex(palette.PlotGridHex);
            plot.Legend.BackgroundColor = ScottPlot.Color.FromHex(palette.PlotLegendBgHex);
            plot.Legend.FontColor = ScottPlot.Color.FromHex(palette.PlotLegendFontHex);
            plot.Legend.OutlineColor = ScottPlot.Color.FromHex(palette.PlotLegendOutlineHex);
            plotControl.Refresh();
        }

        /// <summary>
        /// Configures the columns and data bindings for the workout summary grid.
        /// </summary>
        private void ConfigureGrid() {
            dgvWorkouts.AutoGenerateColumns = false;
            dgvWorkouts.Columns.Clear();
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date", DataPropertyName = "Date", DefaultCellStyle = { Format = "MM/dd/yyyy HH:mm" } });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sport", DataPropertyName = "Sport" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSource", HeaderText = "Source", DataPropertyName = "Source", FillWeight = 65 });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Miles", DataPropertyName = "DistanceMiles" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Time", DataPropertyName = "FormattedDuration" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pace", DataPropertyName = "FormattedPace" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg HR", DataPropertyName = "AvgHeartRate" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Max HR", DataPropertyName = "MaxHeartRate" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cadence", DataPropertyName = "AvgCadence" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ascent (ft)", DataPropertyName = "TotalAscentFeet" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aerobic TE", DataPropertyName = "AerobicTrainingEffect" });
            dgvWorkouts.CellFormatting -= dgvWorkouts_CellFormatting;
            dgvWorkouts.CellFormatting += dgvWorkouts_CellFormatting;
        }

        /// 
        /// Color-codes the Source column cells for Garmin and Strava in both Light and Dark modes,
        /// and formats Swimming distances to display both miles and yards.
        /// 
        /// The  raising the formatting event.
        /// A  containing cell formatting details.
        private void dgvWorkouts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) {
            if(e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string colName = dgvWorkouts.Columns[e.ColumnIndex].Name;
            string headerText = dgvWorkouts.Columns[e.ColumnIndex].HeaderText;
            if(colName == "colSource" && e.Value != null) {
                string source = e.Value.ToString() ?? string.Empty;
                bool dark = ThemePalette.Get(currentTheme, isDarkMode).UseDarkTitleBar;
                if(source == "Strava")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(255, 112, 67) : System.Drawing.Color.FromArgb(252, 76, 2);
                else if(source == "Garmin")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(79, 195, 247) : System.Drawing.Color.FromArgb(0, 124, 195);
                e.CellStyle.Font = new System.Drawing.Font(dgvWorkouts.Font, System.Drawing.FontStyle.Bold);
            }
            else if((colName == "colDistance" || colName == "DistanceMiles" || headerText == "Miles") &&
            dgvWorkouts.Rows[e.RowIndex].DataBoundItem is WorkoutSummary w &&
            w.Sport.Equals("Swimming", StringComparison.OrdinalIgnoreCase)) {
                int yards = (int)Math.Round(w.DistanceMiles * 1760.0);
                e.Value = yards > 0 ? $"{w.DistanceMiles:0.##} mi ({yards:N0} yd)" : "0 yd";
                e.FormattingApplied = true;
            }
        }

        /// 
        /// Configures the columns for the lap-by-lap splits .
        /// 
        private void ConfigureLapsGrid() {
            dgvLaps.AutoGenerateColumns = false;
            dgvLaps.Columns.Clear();
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lap #", DataPropertyName = "LapNumber" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Distance (mi)", DataPropertyName = "DistanceMiles" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Split Time", DataPropertyName = "FormattedDuration" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg Pace", DataPropertyName = "FormattedPace" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg HR (bpm)", DataPropertyName = "AvgHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Max HR (bpm)", DataPropertyName = "MaxHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ascent (ft)", DataPropertyName = "AscentFeet" });
        }

        /// 
        /// Debounces workout row selection changes and loads lap splits and GPS trackpoints
        /// from either a local .FIT file or in-memory Garmin API streaming.
        /// 
        /// The  raising the selection event.
        /// An  instance containing the event data.
        private async void dgvWorkouts_SelectionChanged(object? sender, EventArgs e) {
            if(dgvWorkouts.CurrentRow == null || dgvWorkouts.CurrentRow.Index < 0 || dgvWorkouts.CurrentRow.Index >= filteredWorkouts.Count)
                return;
            selectionDebounceCts?.Cancel();
            selectionDebounceCts = new System.Threading.CancellationTokenSource();
            var token = selectionDebounceCts.Token;
            WorkoutSummary selectedWorkout = filteredWorkouts.ElementAt(dgvWorkouts.CurrentRow.Index);
            if(selectedWorkout.Source == "Strava" ||
            (string.IsNullOrEmpty(selectedWorkout.FullFilePath) && string.IsNullOrEmpty(selectedWorkout.GarminActivityId))) {
                currentSelectedWorkout = selectedWorkout;
                currentSelectedDetails = null;
                lastHoveredTrackIndex = -1;
                ConfigureLapsGrid();
                dgvLaps.DataSource = null;
                plotGpsMap.Plot.Clear();
                plotGpsMap.Plot.Title("Summary Activity (No .FIT file or Garmin Activity ID attached)");
                plotElevation.Plot.Clear();
                plotElevation.Plot.Title($"Total Elevation Gain: +{selectedWorkout.TotalAscentFeet:N0} ft");
                StylePlot(plotGpsMap, currentTheme, isDarkMode);
                StylePlot(plotElevation, currentTheme, isDarkMode);
                return;
            }
            try {
                await Task.Delay(150, token);
            }
            catch(TaskCanceledException) {
                return;
            }
            WorkoutDetails details;
            if(!string.IsNullOrEmpty(selectedWorkout.FullFilePath)) {
                details = await Task.Run(() => GarminFitReader.LoadWorkoutDetails(selectedWorkout.FullFilePath), token);
            }
            else {
                string apiKey = GarminApiClient.LoadSavedApiKey();
                details = await GarminApiClient.FetchWorkoutDetailsInMemoryAsync(apiKey, selectedWorkout.GarminActivityId, token);
            }
            if(token.IsCancellationRequested)
                return;
            currentSelectedWorkout = selectedWorkout;
            currentSelectedDetails = details;
            lastHoveredTrackIndex = -1;
            ConfigureLapsGrid();
            dgvLaps.DataSource = null;
            dgvLaps.DataSource = details.Laps;
            RenderGpsAndElevation(selectedWorkout, details.TrackPoints);
        }

        /// 
        /// Maps an instantaneous heart rate value to a training zone color.
        /// 
        /// The instantaneous heart rate in beats per minute.
        /// A  corresponding to the heart-rate zone.
        private static ScottPlot.Color GetHeartRateZoneColor(int heartRate) {
            if(heartRate <= 0)
                return ScottPlot.Colors.SteelBlue;
            if(heartRate < 130)
                return ScottPlot.Colors.DodgerBlue;
            if(heartRate < 150)
                return ScottPlot.Colors.LimeGreen;
            if(heartRate < 165)
                return ScottPlot.Colors.Gold;
            if(heartRate < 175)
                return ScottPlot.Colors.DarkOrange;
            return ScottPlot.Colors.Crimson;
        }

        /// <summary>
        /// Renders the heart-rate color-coded GPS coordinate track and interactive elevation profile chart.
        /// </summary>
        /// <param name="workout">The selected <see cref="WorkoutSummary"/> being displayed.</param>
        /// <param name="points">The ordered list of <see cref="GpsPoint"/> trackpoints for the workout.</param>
        private void RenderGpsAndElevation(WorkoutSummary workout, GpsPointList points) {
            plotGpsMap.Plot.Clear();
            plotGpsMap.Plot.Legend.ManualItems.Clear();
            foreach(var panel in plotGpsMap.Plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                plotGpsMap.Plot.Remove(panel);

            plotElevation.Plot.Clear();
            gpsHoverMarker = null;
            lastHoveredTrackIndex = -1;

            if(points.Count > 1) {
                var lons = points.Select(p => p.Longitude).ToArray();
                var lats = points.Select(p => p.Latitude).ToArray();
                var miles = points.Select(p => p.CumulativeMiles).ToArray();
                var alts = points.Select(p => p.AltitudeFeet).ToArray();

                int runStart = 0;
                ScottPlot.Color runColor = GetHeartRateZoneColor(points.ElementAt(0).HeartRate);
                for(int i = 1; i < points.Count; i++) {
                    ScottPlot.Color nextColor = GetHeartRateZoneColor(points.ElementAt(i).HeartRate);
                    bool isLastPoint = i == points.Count - 1;
                    if(nextColor != runColor || isLastPoint) {
                        int length = i - runStart + 1;
                        var segLons = new double[length];
                        var segLats = new double[length];
                        Array.Copy(lons, runStart, segLons, 0, length);
                        Array.Copy(lats, runStart, segLats, 0, length);
                        var seg = plotGpsMap.Plot.Add.ScatterLine(segLons, segLats);
                        seg.Color = runColor;
                        seg.LineWidth = 3.0f;

                        if(isLastPoint && nextColor != runColor) {
                            var finalSeg = plotGpsMap.Plot.Add.Line(
                                lons.ElementAt(i - 1), lats.ElementAt(i - 1),
                                lons.ElementAt(i), lats.ElementAt(i));
                            finalSeg.Color = nextColor;
                            finalSeg.LineWidth = 3.0f;
                        }
                        runStart = i;
                        runColor = nextColor;
                    }
                }

                double startLon = lons.First();
                double startLat = lats.First();
                double endLon = lons.Last();
                double endLat = lats.Last();

                var startMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                startMarker.Color = ScottPlot.Colors.LimeGreen;
                startMarker.Size = 11;

                var endMarker = plotGpsMap.Plot.Add.Marker(endLon, endLat);
                endMarker.Color = ScottPlot.Colors.Crimson;
                endMarker.Size = 11;

                gpsHoverMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                gpsHoverMarker.Color = ScottPlot.Colors.Cyan;
                gpsHoverMarker.Size = 12;
                gpsHoverMarker.IsVisible = false;

                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "<130 bpm", FillColor = ScottPlot.Colors.DodgerBlue });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "130-149", FillColor = ScottPlot.Colors.LimeGreen });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "150-164", FillColor = ScottPlot.Colors.Gold });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "165-174", FillColor = ScottPlot.Colors.DarkOrange });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "175+ bpm", FillColor = ScottPlot.Colors.Crimson });
                plotGpsMap.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotGpsMap.Plot.ShowLegend(ScottPlot.Edge.Bottom);

                plotGpsMap.Plot.Title($"GPS Route (HR Zones) — {workout.Sport} ({workout.Date:MM/dd/yyyy})");
                plotGpsMap.Plot.XLabel("Longitude (°)");
                plotGpsMap.Plot.YLabel("Latitude (°)");

                var elevLine = plotElevation.Plot.Add.ScatterLine(miles, alts);
                elevLine.Color = ScottPlot.Colors.DodgerBlue;
                elevLine.LineWidth = 2.0f;

                double minAlt = alts.Min();
                var baseline = Enumerable.Repeat(minAlt, alts.Length).ToArray();
                var elevFill = plotElevation.Plot.Add.FillY(miles, alts, baseline);
                elevFill.FillColor = ScottPlot.Colors.DodgerBlue.WithAlpha(0.25);

                plotElevation.Plot.Title($"Elevation Profile (+{workout.TotalAscentFeet:N0} ft) — Hover to Inspect");
                plotElevation.Plot.XLabel("Distance (Miles)");
                plotElevation.Plot.YLabel("Elevation (ft)");
            }
            else {
                plotGpsMap.Plot.Title("No GPS Data Recorded (Indoor / Stationary Workout)");
                plotElevation.Plot.Title("No Elevation Data Available");
            }

            plotGpsMap.Plot.Axes.AutoScale();
            plotElevation.Plot.Axes.AutoScale();
            StylePlot(plotGpsMap, currentTheme, isDarkMode);
            StylePlot(plotElevation, currentTheme, isDarkMode);
        }

        /// <summary>
        /// Updates the synced GPS route marker and displays mile, elevation, heart rate, and pace on mouse hover.
        /// Skips redundant redraws when the nearest trackpoint index has not changed.
        /// </summary>
        /// <param name="sender">The elevation <see cref="ScottPlot.WinForms.FormsPlot"/> control.</param>
        /// <param name="e">A <see cref="MouseEventArgs"/> containing the cursor pixel coordinates.</param>
        private void plotElevation_MouseMove(object? sender, MouseEventArgs e) {
            if(currentSelectedDetails == null || currentSelectedDetails.TrackPoints.Count == 0)
                return;

            Pixel mousePixel = new(e.X, e.Y);
            Coordinates mouseCoords = plotElevation.Plot.GetCoordinates(mousePixel);
            GpsPointList pts = currentSelectedDetails.TrackPoints;

            int nearestIdx = 0;
            double bestDiff = double.MaxValue;
            for(int i = 0; i < pts.Count; i++) {
                double diff = Math.Abs(pts.ElementAt(i).CumulativeMiles - mouseCoords.X);
                if(diff < bestDiff) {
                    bestDiff = diff;
                    nearestIdx = i;
                }
            }

            if(nearestIdx == lastHoveredTrackIndex)
                return;
            lastHoveredTrackIndex = nearestIdx;

            GpsPoint pt = pts.ElementAt(nearestIdx);
            if(gpsHoverMarker != null) {
                gpsHoverMarker.Position = new Coordinates(pt.Longitude, pt.Latitude);
                gpsHoverMarker.IsVisible = true;
                plotGpsMap.Refresh();
            }

            string paceText = pt.PaceMinPerMile > 0 && pt.PaceMinPerMile < 60
                ? $"{(int)pt.PaceMinPerMile}:{(int)((pt.PaceMinPerMile % 1) * 60):D2}/mi"
                : "--";
            plotElevation.Plot.Title($"Mile {pt.CumulativeMiles:F2} | Elev: {pt.AltitudeFeet:F0} ft | HR: {pt.HeartRate} bpm | Pace: {paceText}");
            plotElevation.Refresh();
        }

        /// <summary>
        /// Resets the distance chart title and refreshes the plot when the mouse cursor leaves the control.
        /// </summary>
        /// <param name="sender">The <see cref="ScottPlot.WinForms.FormsPlot"/> control raising the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void plotDistance_MouseLeave(object? sender, EventArgs e) {
            lastHoveredDistanceWorkout = null;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            string selectedStyle = cmbChartStyle.SelectedItem?.ToString() ?? "Bar Chart";
            plotDistance.Plot.Title($"Workout {selectedMetric} by Sport — {selectedStyle}");
            plotDistance.Refresh();
        }

        /// <summary>
        /// Resets the heart rate and pace chart title and refreshes the plot when the mouse cursor leaves the control.
        /// </summary>
        /// <param name="sender">The <see cref="ScottPlot.WinForms.FormsPlot"/> control raising the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void plotHrPace_MouseLeave(object? sender, EventArgs e) {
            lastHoveredHrWorkout = null;
            plotHrPace.Plot.Title("Average Heart Rate Trend by Sport");
            plotHrPace.Refresh();
        }

        /// <summary>
        /// Snaps the cursor X-coordinate to the nearest plotted workout in <see cref="plottedDistancePoints"/>
        /// and displays its date, sport, metric value, and pace in the <see cref="plotDistance"/> chart title.
        /// </summary>
        /// <param name="sender">The <see cref="ScottPlot.WinForms.FormsPlot"/> control raising the hover event.</param>
        /// <param name="e">A <see cref="MouseEventArgs"/> containing the cursor pixel coordinates.</param>
        private void plotDistance_MouseMove(object? sender, MouseEventArgs e) {
            if(plottedDistancePoints.Count == 0)
                return;

            Coordinates mouseCoords = plotDistance.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            var nearest = plottedDistancePoints.MinBy(p => Math.Abs(p.X - mouseCoords.X));
            WorkoutSummary workout = nearest.Workout;
            if(ReferenceEquals(workout, lastHoveredDistanceWorkout))
                return;
            lastHoveredDistanceWorkout = workout;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            double yValue = GetMetricValue(workout, selectedMetric);
            string unitLabel = selectedMetric switch {
                "Distance (Kilometers)" => "km",
                "Duration (Minutes)" => "min",
                _ => "mi"
            };
            plotDistance.Plot.Title($"{workout.Date:MM/dd/yyyy} | {workout.Sport} | {yValue:F2} {unitLabel} | Pace: {workout.FormattedPace}");
            plotDistance.Refresh();
        }

        /// 
        /// Snaps the cursor X-coordinate to the nearest plotted heart-rate point in 
        /// and displays its date, sport, average HR, and max HR in the  chart title.
        /// 
        /// The  control raising the hover event.
        /// A  containing the cursor pixel coordinates.
        private void plotHrPace_MouseMove(object? sender, MouseEventArgs e) {
            if(plottedHrPoints.Count == 0)
                return;
            Coordinates mouseCoords = plotHrPace.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            var nearest = plottedHrPoints.MinBy(p => Math.Abs(p.X - mouseCoords.X));
            WorkoutSummary workout = nearest.Workout;
            if(ReferenceEquals(workout, lastHoveredHrWorkout))
                return;
            lastHoveredHrWorkout = workout;
            plotHrPace.Plot.Title($"{workout.Date:MM/dd/yyyy} | {workout.Sport} | Avg HR: {workout.AvgHeartRate} bpm | Max HR: {workout.MaxHeartRate} bpm");
            plotHrPace.Refresh();
        }

        /// <summary>
        /// Creates and docks the top <see cref="MenuStrip"/> containing Data, Themes, Races, Help, About,
        /// and the active theme badge using exact-matched custom <c>Icons\</c> assets with drawn fallbacks.
        /// </summary>
        private void InitializeMenuStrip() {
            mainMenuStrip = new MenuStrip {
                Name = "mainMenuStrip",
                Dock = DockStyle.Top
            };

            // 1. Data Menu
            var dataMenu = new ToolStripMenuItem("&Data", CreateMenuIcon("dataHeader"));
            var syncGarminApiItem = new ToolStripMenuItem("&Sync Garmin Connect (API)...", CreateMenuIcon("syncGarmin"), (s, e) => SyncGarminConnectApi());
            var loadGarminItem = new ToolStripMenuItem("&Load Garmin .FIT Folder...", CreateMenuIcon("loadGarminFolder"), (s, e) => PromptForDefaultFitFolder());
            var syncStravaApiItem = new ToolStripMenuItem("Sync &Strava (Web Login)...", CreateMenuIcon("syncStrava"), (s, e) => SyncStravaApi());
            var importStravaArchiveItem = new ToolStripMenuItem("&Import Strava Export (.ZIP / .CSV)...", CreateMenuIcon("importStrava"), (s, e) => ImportStravaArchiveFile());
            var clearStravaItem = new ToolStripMenuItem("&Clear Imported Strava Data", CreateMenuIcon("clearStrava"), (s, e) => ClearCachedStravaWorkouts());

            dataMenu.DropDownItems.Add(syncGarminApiItem);
            dataMenu.DropDownItems.Add(loadGarminItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncStravaApiItem);
            dataMenu.DropDownItems.Add(importStravaArchiveItem);
            dataMenu.DropDownItems.Add(clearStravaItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(new ToolStripMenuItem("&Edit Selected Workout Notes / RPE...", CreateMenuIcon("editNotes"), (s, e) => {
                if(dgvWorkouts.CurrentRow != null && dgvWorkouts.CurrentRow.Index >= 0)
                    dgvWorkouts_CellDoubleClick(dgvWorkouts, new DataGridViewCellEventArgs(0, dgvWorkouts.CurrentRow.Index));
            }));
            dataMenu.DropDownItems.Add(new ToolStripMenuItem("Shoe & Bike &Gear Mileage Tracker...", CreateMenuIcon("gear"), (s, e) => {
                using var gearDlg = new GearTrackerForm(workoutDataStore, allWorkouts, this.Icon, currentTheme, isDarkMode);
                gearDlg.ShowDialog(this);
                dgvWorkouts.Invalidate();
            }));
            dataMenu.DropDownItems.Add(new ToolStripMenuItem("Multi-Sport &Bricks && Stage Races...", CreateMenuIcon("bricks"), (s, e) => {
                var grouped = WorkoutHelper.DetectBricksAndStages(filteredWorkouts, workoutDataStore);
                if(grouped.Count == 0) {
                    MessageBox.Show(this, "No back-to-back Brick sessions (≤45 min gap) or multi-day Race/Key stage blocks were found in the active filter.", "Bricks & Stage Races", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var groupDlg = new BrickAndStageSummaryForm(grouped, this.Icon, currentTheme, isDarkMode);
                groupDlg.ShowDialog(this);
            }));

            // 2. Themes Menu
            var themesMenu = new ToolStripMenuItem("&Themes", CreateMenuIcon("themesHeader"));
            menuThemeDefault = new ToolStripMenuItem("&Default (Windows)", CreateMenuIcon("themeDefault"), (s, e) => SelectTheme(AppTheme.Default));
            menuThemeDolphins = new ToolStripMenuItem("&Miami Dolphins", CreateMenuIcon("themeDolphins"), (s, e) => SelectTheme(AppTheme.MiamiDolphins));
            menuThemeCardinals = new ToolStripMenuItem("&Arizona Cardinals", CreateMenuIcon("themeCardinals"), (s, e) => SelectTheme(AppTheme.ArizonaCardinals));
            menuThemePatriots = new ToolStripMenuItem("&New England Patriots", CreateMenuIcon("themePatriots"), (s, e) => SelectTheme(AppTheme.NewEnglandPatriots));
            menuThemeAek = new ToolStripMenuItem("A&EK Athens F.C.", CreateMenuIcon("themeAek"), (s, e) => SelectTheme(AppTheme.AekAthens));
            menuThemeUsa = new ToolStripMenuItem("&USA", CreateMenuIcon("themeUsa"), (s, e) => SelectTheme(AppTheme.Usa));
            menuThemeGreece = new ToolStripMenuItem("&Greece", CreateMenuIcon("themeGreece"), (s, e) => SelectTheme(AppTheme.Greece));
            menuThemeSpartathlon = new ToolStripMenuItem("&Spartathlon", CreateMenuIcon("themeSpartathlon"), (s, e) => SelectTheme(AppTheme.Spartathlon));

            themesMenu.DropDownItems.Add(menuThemeDefault);
            themesMenu.DropDownItems.Add(new ToolStripSeparator());
            themesMenu.DropDownItems.Add(menuThemeDolphins);
            themesMenu.DropDownItems.Add(menuThemeCardinals);
            themesMenu.DropDownItems.Add(menuThemePatriots);
            themesMenu.DropDownItems.Add(menuThemeAek);
            themesMenu.DropDownItems.Add(new ToolStripSeparator());
            themesMenu.DropDownItems.Add(menuThemeUsa);
            themesMenu.DropDownItems.Add(menuThemeGreece);
            themesMenu.DropDownItems.Add(menuThemeSpartathlon);

            // 2b. Units Menu (Imperial vs. Metric)
            var unitsMenu = new ToolStripMenuItem("&Units", CreateMenuIcon("unitsHeader"));
            menuUnitsImperial = new ToolStripMenuItem("&Imperial (mi / yd / ft)", null, (s, e) => SelectUnits(false)) {
                Checked = !isMetricUnits
            };
            menuUnitsMetric = new ToolStripMenuItem("&Metric (km / m)", null, (s, e) => SelectUnits(true)) {
                Checked = isMetricUnits
            };
            unitsMenu.DropDownItems.Add(menuUnitsImperial);
            unitsMenu.DropDownItems.Add(menuUnitsMetric);

            // 3. Races Menu (Countdown, Pace Calculator, Mileage Goals, UltraSignup PRs & Live Summary)
            var racesMenu = new ToolStripMenuItem("&Races", CreateMenuIcon("racesHeader"));
            var openRaceGoalsItem = new ToolStripMenuItem("Race Countdown, Pace Calculator && &Goals...", CreateMenuIcon("raceGoals"), (s, e) => OpenRaceGoalsDialog());
            var openUltraSignupPrsItem = new ToolStripMenuItem("&UltraSignup Personal Records (PRs)...", CreateMenuIcon("raceGoals"), (s, e) => OpenUltraSignupPrDialog());
            var raceSummaryMenuItem = new ToolStripMenuItem("Next Race: None set") { Enabled = false };
            racesMenu.DropDownItems.Add(openRaceGoalsItem);
            racesMenu.DropDownItems.Add(openUltraSignupPrsItem);
            racesMenu.DropDownItems.Add(new ToolStripSeparator());
            racesMenu.DropDownItems.Add(raceSummaryMenuItem);
            racesMenu.DropDownOpening += (s, e) => {
                raceSummaryMenuItem.Text = BuildRaceGoalMenuSummary();
            };

            // 3b. Training Menu (Weekly & Monthly Boards)
            var trainingMenu = new ToolStripMenuItem("&Training", CreateMenuIcon("fitness"));
            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Weekly Training Plan...", CreateMenuIcon("fitness"), (s, e) => {
                using var dlg = new WeeklyTrainingPlanForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits);
                dlg.ShowDialog(this);
            }));
            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Monthly Training Plan (Calendar View)...", CreateMenuIcon("fitness"), (s, e) => {
                using var dlg = new MonthlyTrainingPlanForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits);
                dlg.ShowDialog(this);
            }));

            // 4. Help Menu
            var helpMenu = new ToolStripMenuItem("&Help", CreateMenuIcon("helpHeader"));
            var fitnessFormGuideItem = new ToolStripMenuItem("&Fitness && Form (CTL/ATL/TSB) Guide...", CreateMenuIcon("fitness"), (s, e) => OpenFitnessAndFormDocs());
            var userGuideItem = new ToolStripMenuItem("&User Guide", CreateMenuIcon("guide"), menuUserGuide_Click) {
                ShortcutKeys = Keys.F1
            };
            var docsItem = new ToolStripMenuItem("&User Guide && API Docs (DocFX)", CreateMenuIcon("docs"), (s, e) => OpenAppDocumentation());
            var aerobicTeGuideItem = new ToolStripMenuItem("Understanding &Aerobic TE", CreateMenuIcon("aerobic"), menuAerobicTe_Click);

            helpMenu.DropDownItems.Add(fitnessFormGuideItem);
            helpMenu.DropDownItems.Add(new ToolStripSeparator());
            helpMenu.DropDownItems.Add(userGuideItem);
            helpMenu.DropDownItems.Add(docsItem);
            helpMenu.DropDownItems.Add(aerobicTeGuideItem);

            // 5. About Menu & Active Theme Badge
            var aboutMenu = new ToolStripMenuItem("&About", CreateMenuIcon("aboutHeader"));
            var aboutAppItem = new ToolStripMenuItem("&About SpartanMetrics", CreateMenuIcon("aboutApp"), menuAbout_Click);
            aboutMenu.DropDownItems.Add(aboutAppItem);

            lblActiveThemeBadge = new ToolStripLabel {
                Alignment = ToolStripItemAlignment.Right,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                Padding = new Padding(0, 0, 12, 0),
                Text = "Theme: Default (Light)"
            };

            lblActiveUnitsBadge = new ToolStripLabel {
                Alignment = ToolStripItemAlignment.Right,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                Padding = new Padding(0, 0, 14, 0),
                Text = isMetricUnits ? "Units: Metric" : "Units: Imperial"
            };

            mainMenuStrip.Items.Add(dataMenu);
            mainMenuStrip.Items.Add(themesMenu);
            mainMenuStrip.Items.Add(unitsMenu);
            mainMenuStrip.Items.Add(racesMenu);
            mainMenuStrip.Items.Add(helpMenu);
            mainMenuStrip.Items.Add(aboutMenu);
            mainMenuStrip.Items.Add(trainingMenu);
            mainMenuStrip.Items.Add(lblActiveUnitsBadge);
            mainMenuStrip.Items.Add(lblActiveThemeBadge);

            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);
            pnlTop.Dock = DockStyle.Top;
            mainMenuStrip.SendToBack();
        }

        /// <summary>
        /// Loads a custom 16x16 menu icon by exact filename from the <c>Icons\</c> directory,
        /// or renders a crisp procedural fallback icon when no custom file exists for <paramref name="kind"/>.
        /// </summary>
        /// <param name="kind">The identifier string specifying which menu icon to load or draw.</param>
        /// <returns>A 16x16 <see cref="System.Drawing.Bitmap"/> icon for the menu item.</returns>
        private System.Drawing.Bitmap CreateMenuIcon(string kind) {
            if(kind == "aboutApp" && this.Icon != null)
                return new System.Drawing.Bitmap(this.Icon.ToBitmap(), new System.Drawing.Size(16, 16));

            // Strict exact filename mapping to SpartanMetrics\Icons\
            string? exactFileName = kind switch {
                "dataHeader" => "data.png",
                "syncGarmin" => "sync_garmin_connect.jpeg",
                "loadGarminFolder" => "load_garmin_fit_folder.png",
                "syncStrava" => "sync_strava_web_login.png",
                "importStrava" => "import_strava_export.jpeg",
                "clearStrava" => "clear_imported_strava_data.jpeg",
                "editNotes" => "edit_selected_workout_notes.png",
                "gear" => "shoe_bike_gear.png",
                "bricks" => "bricks_stage_races.png",
                "themesHeader" => "themes.png",
                "themeDolphins" => "miami_dolphins.jpeg",
                "themeCardinals" => "arizona_cardinals.png",
                "themePatriots" => "new_England_patriots.jpeg",
                "themeAek" => "aek_athens.png",
                "themeUsa" => "usa.jpeg",
                "themeGreece" => "greece.png",
                "themeSpartathlon" => "spartathlon.png",
                "racesHeader" => "races.jpeg",
                "raceGoals" => "race_pace_goals.jpeg",
                "fitness" => "fitness_form.png",
                "aerobic" => "fitness_form.png",
                "guide" => "user_guide.png",
                "docs" => "user_guide_api_docs.png",
                _ => null
            };
            if(exactFileName != null) {
                System.Drawing.Bitmap? loaded = LoadCustomMenuIconFile(exactFileName);
                if(loaded != null)
                    return loaded;
            }
            if(kind == "themeSpartathlon") {
                System.Drawing.Bitmap? spartathlonBmp = LoadSpartathlonMenuIcon();
                if(spartathlonBmp != null)
                    return spartathlonBmp;
            }
            // Procedural 16x16 fallback for items without a custom file (Default Windows, Help, About)
            var bmp = new System.Drawing.Bitmap(16, 16);
            using var g = System.Drawing.Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            switch(kind) {
                case "themeDefault":
                using(var winBlue = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 120, 215))) {
                    g.FillRectangle(winBlue, 2, 2, 5, 5);
                    g.FillRectangle(winBlue, 9, 2, 5, 5);
                    g.FillRectangle(winBlue, 2, 9, 5, 5);
                    g.FillRectangle(winBlue, 9, 9, 5, 5);
                }
                break;
                case "helpHeader":
                using(var bgBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(45, 125, 210)))
                    g.FillEllipse(bgBrush, 1, 1, 14, 14);
                using(var font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                using(var sf = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
                    g.DrawString("?", font, System.Drawing.Brushes.White, new System.Drawing.RectangleF(0, 0, 16, 16), sf);
                break;
                default:
                using(var infoBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(52, 152, 136)))
                    g.FillEllipse(infoBrush, 1, 1, 14, 14);
                using(var font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                using(var sf = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
                    g.DrawString("i", font, System.Drawing.Brushes.White, new System.Drawing.RectangleF(0, 0, 16, 16), sf);
                break;
            }
            return bmp;
        }

        /// <summary>
        /// Locates <paramref name="exactFileName"/> inside the runtime, project, or solution <c>Icons\</c> directory
        /// by exact filename and scales it cleanly into a 16x16 menu bitmap.
        /// </summary>
        /// <param name="exactFileName">The exact filename (including extension) inside <c>Icons\</c>.</param>
        /// <returns>A 16x16 <see cref="System.Drawing.Bitmap"/> if the exact file exists; otherwise, <see langword="null"/>.</returns>
        private static System.Drawing.Bitmap? LoadCustomMenuIconFile(string exactFileName) {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string solutionRoot = Path.GetFullPath(Path.Combine(projectRoot, ".."));

            string[] candidates = new[] {
                Path.Combine(baseDir, "Icons", exactFileName),
                Path.Combine(projectRoot, "Icons", exactFileName),
                Path.Combine(solutionRoot, "Icons", exactFileName)
            };

            string? path = candidates.FirstOrDefault(File.Exists);
            if(path == null)
                return null;

            try {
                byte[] bytes = File.ReadAllBytes(path);
                using var ms = new MemoryStream(bytes);
                using var src = System.Drawing.Image.FromStream(ms);
                var scaled = new System.Drawing.Bitmap(16, 16);
                using var g = System.Drawing.Graphics.FromImage(scaled);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.Clear(System.Drawing.Color.Transparent);
                g.DrawImage(src, new System.Drawing.Rectangle(0, 0, 16, 16));
                return scaled;
            }
            catch {
                return null;
            }
        }

        /// 
        /// Opens the Garmin Personal API sync dialog, merges all synced Garmin workouts in memory,
        /// persists the full merged Garmin workout set to the local cache, and refreshes the dashboard.
        /// 
        private void SyncGarminConnectApi() {
            using var syncDlg = new GarminSyncDialogForm(this.Icon, currentTheme, isDarkMode);
            if(syncDlg.ShowDialog(this) != DialogResult.OK)
                return;
            int addedCount = 0;
            foreach(WorkoutSummary item in syncDlg.SyncedWorkouts) {
                if(allWorkouts.Any(w => w.Source == "Garmin" && w.GarminActivityId == item.GarminActivityId))
                    continue;
                allWorkouts.Add(item);
                addedCount++;
            }
            allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
            WorkoutList mergedGarminWorkouts = allWorkouts
            .Where(w => w.Source == "Garmin")
            .ToList();
            GarminApiClient.SaveCachedWorkouts(mergedGarminWorkouts);
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "Last 30 Days");
            ApplyFilters();
            MessageBox.Show(this, $"Synced {syncDlg.SyncedWorkouts.Count} Garmin workout(s) ({addedCount} new).", "Garmin Connect Sync", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        /// 
        /// Opens the embedded WebView2 Strava login and sync dialog, merges all synced Strava workouts,
        /// caches them locally, and refreshes the dashboard.
        /// 
        private void SyncStravaApi() {
            using var syncDlg = new StravaSyncDialogForm(this.Icon, currentTheme, isDarkMode);
            if(syncDlg.ShowDialog(this) != DialogResult.OK)
                return;
            int addedCount = MergeStravaList(syncDlg.SyncedWorkouts);
            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "Last 30 Days");
            ApplyFilters();
            MessageBox.Show(this, $"Synced {syncDlg.SyncedWorkouts.Count} Strava workout(s) ({addedCount} new).", "Strava Sync Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        /// 
        /// Loads and scales the official Spartathlon runner emblem from spartathlon_icon.png onto a contrasting Steel Blue badge.
        /// 
        /// A 16x16  if found; otherwise null.
        private static System.Drawing.Bitmap? LoadSpartathlonMenuIcon() {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string[] candidates = new[] {
Path.Combine(baseDir, "spartathlon_icon.png"),
Path.Combine(baseDir, "SpartanMetrics", "spartathlon_icon.png"),
Path.Combine(projectRoot, "spartathlon_icon.png"),
Path.Combine(projectRoot, "SpartanMetrics", "spartathlon_icon.png")
};
            string? path = candidates.FirstOrDefault(File.Exists);
            if(path == null)
                return null;
            try {
                using var src = new System.Drawing.Bitmap(path);
                System.Drawing.Rectangle cropRect = src.Width > src.Height
                ? new System.Drawing.Rectangle((int)(src.Width * 0.28), (int)(src.Height * 0.04), (int)(src.Width * 0.40), (int)(src.Height * 0.62))
                : new System.Drawing.Rectangle(0, 0, src.Width, src.Height);
                var iconBmp = new System.Drawing.Bitmap(16, 16);
                using var g = System.Drawing.Graphics.FromImage(iconBmp);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using(var bgBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(75, 103, 138)))
                    g.FillEllipse(bgBrush, 0, 0, 15, 15);
                using(var clipPath = new System.Drawing.Drawing2D.GraphicsPath()) {
                    clipPath.AddEllipse(1, 1, 13, 13);
                    g.SetClip(clipPath);
                    g.DrawImage(src, new System.Drawing.Rectangle(1, 1, 14, 14), cropRect, System.Drawing.GraphicsUnit.Pixel);
                    g.ResetClip();
                }
                using(var ringPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(60, 84, 115), 1f))
                    g.DrawEllipse(ringPen, 0.5f, 0.5f, 14f, 14f);
                return iconBmp;
            }
            catch {
                return null;
            }
        }
        /// 
        /// Opens the  dialog when the user double-clicks a workout row
        /// in , allowing subjective RPE, gear assignment, weather, nutrition,
        /// session notes, and Race/Key workout tags to be edited and persisted to workout_notes.json.
        /// 
        /// The  control that raised the event.
        /// A  containing the zero-based row and column indices of the clicked cell.
        private void dgvWorkouts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) {
            if(e.RowIndex < 0 || e.RowIndex >= filteredWorkouts.Count)
                return;
            WorkoutSummary workout = filteredWorkouts.ElementAt(e.RowIndex);
            string key = WorkoutHelper.BuildWorkoutKey(workout);
            if(!workoutDataStore.NotesByKey.TryGetValue(key, out WorkoutNoteEntry? existing))
                existing = new WorkoutNoteEntry { WorkoutKey = key };
            using var editor = new WorkoutNoteEditorForm(workout, existing, workoutDataStore.GearList, this.Icon, currentTheme, isDarkMode);
            if(editor.ShowDialog(this) == DialogResult.OK) {
                workoutDataStore.NotesByKey[key] = editor.ResultEntry;
                WorkoutHelper.Save(workoutDataStore);
                dgvWorkouts.InvalidateRow(e.RowIndex);
                UpdateFancySummary();
            }
        }
        /// 
        /// Opens the custom User Guide dialog displaying the complete SpartanMetrics documentation.
        /// 
        /// The menu item raising the click event.
        /// An  instance containing the event data.
        private void menuUserGuide_Click(object? sender, EventArgs e) {
            string guideText =
            "1. CONNECTING GARMIN CONNECT (DIRECT API SYNC — NO LOCAL FILES)\n" +
            "   • Step 1 — Create a Personal API Key: Open Data > Sync Garmin Connect\n" +
            "     (API)... and click the link to open Garmin Connect Account Settings in\n" +
            "     your browser. Under Personal API Key, click Create Key, choose an\n" +
            "     expiration (30–365 days), and copy the key.\n" +
            "   • Step 2 — Initial Sync: Paste your key into SpartanMetrics and click\n" +
            "     Sync All Activities. Your full workout history loads into memory and\n" +
            "     caches locally in your Windows user profile.\n" +
            "   • Automatic Background Sync on Startup: You do NOT need to manually sync\n" +
            "     every day. On launch, SpartanMetrics loads your cached workouts\n" +
            "     immediately (even offline) and silently checks Garmin Connect in the\n" +
            "     background for any new activities since your last session.\n" +
            "   • On-Demand GPS & Laps: Clicking any synced Garmin workout streams its\n" +
            "     .FIT trackpoints and lap splits in memory without saving files to disk.\n" +
            "   • Privacy Note: Your API key and cached data stay strictly on your own PC.\n\n" +
            "2. LOADING LOCAL GARMIN .FIT FOLDERS & STRAVA EXPORTS\n" +
            "   • Local Garmin .FIT Folder: Click Data > Load Garmin .FIT Folder... to\n" +
            "     scan a local directory of .FIT files.\n" +
            "   • Importing Strava Archives: Download your bulk archive from Strava\n" +
            "     (Settings > My Account > Download or Delete Your Account), then click\n" +
            "     Data > Import Strava Export (.ZIP / .CSV)... and select the .zip or\n" +
            "     activities.csv file.\n" +
            "   • Source Filter: Use the Source dropdown on the toolbar:\n" +
            "       – All (Unique Entries Only) : Combines Garmin and unique Strava workouts,\n" +
            "         automatically skipping Strava duplicates within ±5 min and ±0.15 mi.\n" +
            "       – Garmin / Strava : View either platform individually.\n\n" +
            "3. WORKOUT NOTES, RPE, RACE TAGS & GEAR MILEAGE TRACKER\n" +
            "   • Logging Subjective Context: Double-click any workout row (or click\n" +
            "     Data > Edit Selected Workout Notes / RPE...) to log RPE (1–10), Weather,\n" +
            "     Nutrition/Fuel, Session Notes, Gear, and the ★ Race / Key Workout flag.\n" +
            "   • Shoe & Bike Mileage Alerts: Open Data > Shoe & Bike Gear Mileage\n" +
            "     Tracker... to add, edit, or retire shoes and bikes. SpartanMetrics sums\n" +
            "     lifetime miles and flags gear with a ⚠ warning once it hits your limit.\n\n" +
            "4. MULTI-SPORT BRICKS & STAGE RACES\n" +
            "   • Bricks & Stage Races: Open Data > Multi-Sport Bricks & Stage Races... to\n" +
            "     automatically group back-to-back workouts (≤ 45 min transition) and\n" +
            "     consecutive days flagged as ★ Race / Key Workout.\n\n" +
            "5. CHARTS, GPS / ELEVATION & EXCEL (.XLSX) EXPORTS\n" +
            "   • Continuous Weekly Charts: Distance, Heart Rate, and Weekly Stacked\n" +
            "     charts align to a Monday-to-Monday calendar grid so rest weeks and\n" +
            "     weekly dates stay visible. Hover over any chart to inspect workouts.\n" +
            "   • Multi-Sheet Excel Export: Click Export Excel to generate a formatted\n" +
            "     .xlsx workbook containing Filtered Workouts (with Tag, RPE, Gear, and\n" +
            "     Notes), Sport Summary (live formulas), Gear Mileage, and Workout Laps.\n\n" +
            "6. THEMES, LIGHT/DARK MODE & SHORTCUTS\n" +
            "   • Themes Menu: Choose Default (Windows), Miami Dolphins, Arizona\n" +
            "     Cardinals, New England Patriots, AEK Athens F.C., USA, Greece, or\n" +
            "     Spartathlon—each with Light Mode and Dark Mode (toolbar checkbox).\n" +
            "   • Press F1 anytime to open this User Guide.";
            using var dlg = new InfoDialogForm(
            "SpartanMetrics — Complete User's Guide",
            "SpartanMetrics User’s Guide",
            guideText,
            this.Icon,
            currentTheme,
            isDarkMode,
            width: 680,
            height: 600);
            dlg.ShowDialog(this);
        }
        /// 
        /// Opens the custom reference dialog explaining Garmin's 0.0–5.0 Aerobic Training Effect scale.
        /// 
        /// The menu item raising the click event.
        /// An  instance containing the event data.
        private void menuAerobicTe_Click(object? sender, EventArgs e) {
            string teText =
            "Garmin's Aerobic Training Effect (0.0 – 5.0) measures how a single session\n" +
            "impacts your aerobic endurance and cardiovascular capacity:\n\n" +
            "•  0.0 – 0.9  |  No Benefit\n" +
            "    Minimal aerobic stimulus; short casual walk or brief warm-up.\n\n" +
            "•  1.0 – 1.9  |  Minor\n" +
            "    Easy recovery effort that promotes blood flow without fatigue.\n\n" +
            "•  2.0 – 2.9  |  Maintaining\n" +
            "    Sustains your existing aerobic base fitness.\n\n" +
            "•  3.0 – 3.9  |  Improving\n" +
            "    Productive training stimulus that builds endurance.\n\n" +
            "•  4.0 – 4.9  |  Highly Improving\n" +
            "    Major aerobic overload; requires extra recovery afterward.\n\n" +
            "•  5.0        |  Overreaching\n" +
            "    Maximum physiological strain; use sparingly.";
            using var dlg = new InfoDialogForm("Aerobic Training Effect Reference", "Understanding Aerobic TE (0.0 – 5.0)", teText, this.Icon, currentTheme, isDarkMode);
            dlg.ShowDialog(this);
        }
        /// 
        /// Opens the custom About dialog displaying the Spartathlon portrait, version info, and DocFX documentation link.
        /// 
        /// The menu item raising the click event.
        /// An  instance containing the event data.
        private void menuAbout_Click(object? sender, EventArgs e) {
            using var aboutDialog = new AboutForm(this.Icon, AppDomain.CurrentDomain.BaseDirectory, currentTheme, isDarkMode);
            aboutDialog.ShowDialog(this);
        }
        /// 
        /// Prompts the user to select a Garmin .FIT folder and saves it as their default location.
        /// 
        /// Optional introductory message shown before opening the folder picker.
        private async void PromptForDefaultFitFolder(string? introMessage = null) {
            if(!string.IsNullOrEmpty(introMessage)) {
                MessageBox.Show(
                this,
                introMessage,
                "Select Default Garmin .FIT Folder",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            using var folderDialog = new FolderBrowserDialog {
                Description = "Select your default folder containing Garmin .FIT workout files",
                UseDescriptionForTitle = true
            };
            string initialDir = !string.IsNullOrEmpty(activeFitFolder) && Directory.Exists(activeFitFolder)
            ? activeFitFolder
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            folderDialog.SelectedPath = initialDir + Path.DirectorySeparatorChar;
            if(folderDialog.ShowDialog(this) != DialogResult.OK)
                return;
            activeFitFolder = folderDialog.SelectedPath;
            SaveFolderPreference(activeFitFolder);
            await LoadWorkoutsAsync(activeFitFolder, isStartup: false);
        }
        /// 
        /// Prompts the user to choose a folder containing Garmin FIT files and updates the saved default folder.
        /// 
        /// The toolbar button raising the click event.
        /// An  instance containing the event data.
        private void btnLoadFolder_Click(object sender, EventArgs e) => PromptForDefaultFitFolder();
        /// 
        /// Asynchronously loads FIT files from the specified folder, merges cached Strava workouts,
        /// populates filter controls, and updates the dashboard.
        /// 
        /// The root directory path containing Garmin .FIT files.
        /// Indicates whether the load was triggered automatically during startup.
        /// A  representing the asynchronous load operation.
        private async Task LoadWorkoutsAsync(string folderPath, bool isStartup = false) {
            Cursor = Cursors.WaitCursor;
            btnLoadFolder.Enabled = false;
            try {
                var existingStrava = allWorkouts.Where(w => w.Source == "Strava").ToList();
                if(existingStrava.Count == 0)
                    existingStrava = LoadCachedStravaWorkouts();
                allWorkouts = await Task.Run(() => GarminFitReader.LoadFolder(folderPath));
                MergeStravaList(existingStrava);
            }
            finally {
                btnLoadFolder.Enabled = true;
                UseWaitCursor = false;
                Cursor = Cursors.Default;
            }
            if(allWorkouts.Count == 0) {
                var choice = MessageBox.Show(
                this,
                $"No valid Garmin .FIT activity files were found in:\n{folderPath}\n\nWould you like to choose a different default folder?",
                "No .FIT Files Found",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                if(choice == DialogResult.Yes)
                    PromptForDefaultFitFolder();
                return;
            }
            activeFitFolder = folderPath;
            SaveFolderPreference(folderPath);
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }
        /// 
        /// Toggles Light or Dark mode for the currently selected theme and persists the choice.
        /// 
        /// The Dark Mode checkbox raising the event.
        /// An  instance containing the event data.
        private void chkDarkMode_CheckedChanged(object? sender, EventArgs e) {
            isDarkMode = chkDarkMode.Checked;
            SaveThemePreference(currentTheme, isDarkMode);
            ApplyTheme(currentTheme, isDarkMode);
            UpdateCharts();
        }

        /// 
        /// Applies active UI filters when the Apply Filter button is clicked.
        /// 
        private void btnApplyFilter_Click(object sender, EventArgs e) => ApplyFilters();

        /// 
        /// Redraws all charts when the Chart Metric dropdown selection changes.
        /// 
        private void cmbChartMetric_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();

        /// 
        /// Redraws all charts when the Chart Style dropdown selection changes.
        /// 
        private void cmbChartStyle_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();

        /// 
        /// Filters workouts by source (including deduplicated combined mode), sport, and date range,
        /// then refreshes the grid, KPI cards, charts, and summary.
        /// 
        private void ApplyFilters() {
            string selectedSource = cmbSource.SelectedItem?.ToString() ?? "All (Unique Entries Only)";
            string selectedSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";
            DateTime startDate = dtpStart.Value.Date;
            DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);
            IEnumerable<WorkoutSummary> sourceFiltered;

            if(selectedSource == "All (Unique Entries Only)") {
                var garminWorkouts = allWorkouts.Where(w => w.Source == "Garmin").ToList();
                var uniqueStravaWorkouts = allWorkouts.Where(w =>
                w.Source == "Strava" &&
                !garminWorkouts.Any(g =>
                Math.Abs((g.Date - w.Date).TotalMinutes) <= 5.0 &&
                Math.Abs(g.DistanceMiles - w.DistanceMiles) <= 0.15));
                sourceFiltered = garminWorkouts
                .Concat(uniqueStravaWorkouts)
                .OrderByDescending(w => w.Date);
            }
            else 
                sourceFiltered = allWorkouts.Where(w => w.Source == selectedSource);
            
            filteredWorkouts = sourceFiltered
            .Where(w => (selectedSport == "All Activities" || w.Sport == selectedSport)
            && w.Date >= startDate
            && w.Date <= endDate)
            .ToList();

            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;
            UpdateKpiCards();
            UpdateCharts();
            UpdateFancySummary();
        }

        /// 
        /// Returns a distinct, high-contrast color for each sport while preserving core sport colors.
        /// 
        /// The normalized sport category name.
        /// A  assigned to that sport.
        private static ScottPlot.Color GetSportColor(string sport) {
            string lower = sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim().ToLowerInvariant();
            if(lower.Contains("swim"))
                return ScottPlot.Color.FromHex("#1E88E5"); // Blue
            if(lower.Contains("cycl") || lower.Contains("ride") || lower.Contains("bik"))
                return ScottPlot.Color.FromHex("#FB8C00"); // Orange
            if(lower.Contains("run"))
                return ScottPlot.Color.FromHex("#2E7D32"); // Green
            if(lower.Contains("walk"))
                return ScottPlot.Color.FromHex("#FDD835"); // Yellow
            if(lower.Contains("strength") || lower.Contains("weight"))
                return ScottPlot.Color.FromHex("#8E24AA"); // Purple
            if(lower.Contains("hik"))
                return ScottPlot.Color.FromHex("#6D4C41"); // Earth Brown
            if(lower.Contains("kayak") || lower.Contains("row") || lower.Contains("paddl"))
                return ScottPlot.Color.FromHex("#00897B"); // Teal
            if(lower.Contains("ski") || lower.Contains("snowboard"))
                return ScottPlot.Color.FromHex("#00ACC1"); // Ice Cyan
            if(lower.Contains("surf"))
                return ScottPlot.Color.FromHex("#0097A7"); // Deep Aqua
            if(lower.Contains("tennis") || lower.Contains("pickle") || lower.Contains("racquet"))
                return ScottPlot.Color.FromHex("#C0CA33"); // Lime / Tennis Ball Yellow-Green
            if(lower.Contains("multi") || lower.Contains("tri"))
                return ScottPlot.Color.FromHex("#E53935"); // Crimson Red
            return ScottPlot.Color.FromHex("#78909C"); // Blue-Gray for Other
        }
        /// 
        /// Extracts the numeric chart value for a workout based on the selected metric unit.
        /// 
        /// The  to read.
        /// The selected metric display label.
        /// The converted numeric value for plotting.
        private static double GetMetricValue(WorkoutSummary workout, string metric) {
            const double MilesToKm = 1.609344;
            return metric switch {
                "Distance (Kilometers)" => Math.Round(workout.DistanceMiles * MilesToKm, 2),
                "Duration (Minutes)" => Math.Round(workout.Duration.TotalMinutes, 1),
                _ => workout.DistanceMiles
            };
        }
        /// 
        /// Configures weekly Monday date ticks, vertical gridlines, and subtle alternating weekly background shading.
        /// 
        /// The target  control.
        /// Ordered list of Monday week-start dates.
        /// Indicates whether Dark Mode is active.
        /// Maximum number of X-axis date labels to display before thinning.
        /// Date format string for X-axis tick labels.
        /// true to label every week without thinning.
        private static void ConfigureWeeklyAxisAndShading(
        ScottPlot.WinForms.FormsPlot plotControl,
        DateReadOnlyList dates,
        bool isDark,
        int maxLabels = 55,
        string dateFormat = "MM/dd/yy",
        bool showEveryLabel = false) {
            if(dates.Count == 0)
                return;
            static DateTime GetMonday(DateTime d) {
                int diff = (7 + (d.DayOfWeek - DayOfWeek.Monday)) % 7;
                return d.Date.AddDays(-diff);
            }
            var weekSpans = new System.Collections.Generic.List<(int StartIndex, int EndIndex, DateTime WeekStart)>();
            DateTime currentWeek = GetMonday(dates.ElementAt(0));
            int spanStart = 0;
            for(int i = 1; i < dates.Count; i++) {
                DateTime wk = GetMonday(dates.ElementAt(i));
                if(wk != currentWeek) {
                    weekSpans.Add((spanStart, i - 1, currentWeek));
                    currentWeek = wk;
                    spanStart = i;
                }
            }
            weekSpans.Add((spanStart, dates.Count - 1, currentWeek));
            ScottPlot.Color bandColor = isDark
            ? ScottPlot.Colors.White.WithAlpha(0.04)
            : ScottPlot.Colors.Black.WithAlpha(0.035);
            for(int w = 0; w < weekSpans.Count; w++) {
                if(w % 2 == 1) {
                    var span = weekSpans.ElementAt(w);
                    var rect = plotControl.Plot.Add.Rectangle(span.StartIndex - 0.5, span.EndIndex + 0.5, 0, 1);
                    rect.FillColor = bandColor;
                    rect.LineWidth = 0;
                    rect.Axes.YAxis = plotControl.Plot.Axes.Left;
                }
            }
            int weekStep = showEveryLabel ? 1 : Math.Max(1, (int)Math.Ceiling((double)weekSpans.Count / maxLabels));
            var ticks = new TickList();
            for(int w = 0; w < weekSpans.Count; w += weekStep) {
                var span = weekSpans.ElementAt(w);
                ticks.Add(new Tick(span.StartIndex - 0.5, span.WeekStart.ToString(dateFormat)));
            }
            var bottomAxis = plotControl.Plot.Axes.Bottom;
            bottomAxis.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            bottomAxis.TickLabelStyle.Rotation = 65;
            bottomAxis.TickLabelStyle.Alignment = ScottPlot.Alignment.UpperLeft;
            bottomAxis.TickLabelStyle.FontSize = weekStep == 1 ? 9.0f : 10.5f;
            bottomAxis.MinimumSize = 100;
            bottomAxis.MaximumSize = 100;
        }
        /// 
        /// Stretches any weekly background shading rectangles to match the chart's auto-scaled Y-axis range.
        /// 
        /// The target  control.
        private static void FitWeeklyShadingHeight(ScottPlot.WinForms.FormsPlot plotControl) {
            var limits = plotControl.Plot.Axes.GetLimits();
            foreach(var plottable in plotControl.Plot.GetPlottables()) {
                if(plottable is ScottPlot.Plottables.Rectangle rect) {
                    rect.Y1 = limits.Bottom;
                    rect.Y2 = limits.Top;
                }
            }
        }
        /// 
        /// Clears and redraws all four ScottPlot charts aligned to a continuous Monday-to-Monday
        /// calendar week grid so empty weeks and readable Monday date labels remain visible.
        /// 
        private void UpdateCharts() {
            chronologicalWorkouts = filteredWorkouts.OrderBy(w => w.Date).ToList();
            WorkoutList chrono = chronologicalWorkouts;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            string selectedStyle = cmbChartStyle.SelectedItem?.ToString() ?? "Bar Chart";
            bool darkTextOnSlice = isDarkMode;
            lastHoveredDistanceWorkout = null;
            lastHoveredHrWorkout = null;
            if(chrono.Count > 0 && chrono.All(w => w.DistanceMiles <= 0) && selectedMetric != "Duration (Minutes)")
                selectedMetric = "Duration (Minutes)";
            static DateTime GetWeekStart(DateTime dateValue) {
                int diff = (7 + (dateValue.DayOfWeek - DayOfWeek.Monday)) % 7;
                return dateValue.Date.AddDays(-diff);
            }
            static string CleanSportLabel(string sport) {
                string cleaned = sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim();
                if(cleaned.Contains("Skiing", StringComparison.OrdinalIgnoreCase) || cleaned.Contains("Snowboard", StringComparison.OrdinalIgnoreCase))
                    return "Ski / Snowboard";
                return cleaned;
            }
            static void ResetBottomLegend(ScottPlot.Plot plot) {
                foreach(var panel in plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                    plot.Remove(panel);
            }
            DateList allWeeks = new();
            if(chrono.Count > 0) {
                DateTime firstWeek = GetWeekStart(chrono.Min(w => w.Date));
                DateTime lastWeek = GetWeekStart(chrono.Max(w => w.Date));
                for(DateTime wk = firstWeek; wk <= lastWeek; wk = wk.AddDays(7))
                    allWeeks.Add(wk);
            }
            bool showAllWeeks = allWeeks.Count <= 30;
            int targetLabels = showAllWeeks ? 55 : 24;
            plottedDistancePoints.Clear();
            var weekCounts = chrono.GroupBy(w => GetWeekStart(w.Date)).ToDictionary(g => g.Key, g => g.Count());
            if(chrono.Count > 0) {
                var groupedByWeek = chrono.GroupBy(w => GetWeekStart(w.Date)).ToDictionary(g => g.Key, g => g.ToList());
                for(int wIdx = 0; wIdx < allWeeks.Count; wIdx++) {
                    if(!groupedByWeek.TryGetValue(allWeeks[wIdx], out var weekWorkouts))
                        continue;
                    int n = weekWorkouts.Count;
                    double slotWidth = 0.80 / n;
                    for(int j = 0; j < n; j++) {
                        double centerX = (wIdx - 0.40) + slotWidth * (j + 0.5);
                        plottedDistancePoints.Add((centerX, weekWorkouts[j]));
                    }
                }
            }
            // 1. Primary Chart (Bar / Line / Area / Scatter)
            plotDistance.Plot.Clear();
            plotDistance.Plot.Legend.ManualItems.Clear();
            ResetBottomLegend(plotDistance.Plot);
            if(chrono.Count > 0) {
                ConfigureWeeklyAxisAndShading(plotDistance, allWeeks, isDarkMode, maxLabels: targetLabels, dateFormat: "MM/dd/yy", showEveryLabel: showAllWeeks);
                var xs = plottedDistancePoints.Select(p => p.X).ToArray();
                var ys = plottedDistancePoints.Select(p => GetMetricValue(p.Workout, selectedMetric)).ToArray();
                if(selectedStyle == "Bar Chart") {
                    var barList = new BarList();
                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        WorkoutSummary w = plottedDistancePoints[i].Workout;
                        int n = weekCounts[GetWeekStart(w.Date)];
                        barList.Add(new ScottPlot.Bar {
                            Position = plottedDistancePoints[i].X,
                            Value = ys[i],
                            Size = (0.80 / n) * 0.85,
                            FillColor = GetSportColor(w.Sport),
                            LineColor = ScottPlot.Colors.Black,
                            LineWidth = 0.5f
                        });
                    }
                    plotDistance.Plot.Add.Bars(barList);
                }
                else if(selectedStyle == "Line Graph" || selectedStyle == "Area Graph") {
                    var line = plotDistance.Plot.Add.ScatterLine(xs, ys);
                    line.Color = ScottPlot.Colors.SteelBlue;
                    line.LineWidth = 2.2f;
                    if(selectedStyle == "Area Graph") {
                        var fill = plotDistance.Plot.Add.FillY(xs, ys, new double[xs.Length]);
                        fill.FillColor = ScottPlot.Colors.SteelBlue.WithAlpha(0.25);
                    }
                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(xs[i], ys[i]);
                        point.Color = GetSportColor(plottedDistancePoints[i].Workout.Sport);
                        point.Size = 9;
                    }
                }
                else if(selectedStyle == "Scatter Plot") {
                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(xs[i], ys[i]);
                        point.Color = GetSportColor(plottedDistancePoints[i].Workout.Sport);
                        point.Size = 11;
                    }
                }
                foreach(var grp in chrono.GroupBy(w => CleanSportLabel(w.Sport)).OrderBy(g => g.Key)) {
                    plotDistance.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = grp.Key,
                        FillColor = GetSportColor(grp.First().Sport)
                    });
                }
                plotDistance.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotDistance.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                plotDistance.Plot.Title($"Workout {selectedMetric} by Sport — {selectedStyle}");
                plotDistance.Plot.YLabel(selectedMetric);
            }
            plotDistance.Plot.Axes.AutoScale();
            plotDistance.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            plotDistance.Plot.Axes.SetLimitsY(0, double.NaN);
            FitWeeklyShadingHeight(plotDistance);
            // 2. Heart Rate Trend Chart
            plotHrPace.Plot.Clear();
            plottedHrPoints = plottedDistancePoints.Where(p => p.Workout.AvgHeartRate > 0).ToList();
            if(plottedHrPoints.Count > 0) {
                ConfigureWeeklyAxisAndShading(plotHrPace, allWeeks, isDarkMode, maxLabels: targetLabels, dateFormat: "MM/dd/yy", showEveryLabel: showAllWeeks);
                var xs = plottedHrPoints.Select(p => p.X).ToArray();
                var hrs = plottedHrPoints.Select(p => (double)p.Workout.AvgHeartRate).ToArray();
                var hrLine = plotHrPace.Plot.Add.ScatterLine(xs, hrs);
                hrLine.Color = ScottPlot.Colors.Gray;
                hrLine.LineWidth = 1.5f;
                for(int i = 0; i < plottedHrPoints.Count; i++) {
                    var point = plotHrPace.Plot.Add.Marker(xs[i], hrs[i]);
                    point.Color = GetSportColor(plottedHrPoints[i].Workout.Sport);
                    point.Size = 9;
                }
                plotHrPace.Plot.Title("Average Heart Rate Trend by Sport");
                plotHrPace.Plot.YLabel("Heart Rate (bpm)");
            }
            plotHrPace.Plot.Axes.AutoScale();
            plotHrPace.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            FitWeeklyShadingHeight(plotHrPace);
            // 3. Sport Breakdown Donut Chart
            plotSportPie.Plot.Clear();
            plotSportPie.Plot.Legend.ManualItems.Clear();
            if(chrono.Count > 0) {
                var sportGroups = chrono
                .GroupBy(w => CleanSportLabel(w.Sport))
                .Select(group => new {
                    Sport = group.Key,
                    RawSport = group.First().Sport,
                    Total = group.Sum(x => GetMetricValue(x, selectedMetric)),
                    Count = group.Count()
                })
                .Where(group => group.Total > 0)
                .OrderByDescending(group => group.Total)
                .ToList();
                double grandTotal = sportGroups.Sum(group => group.Total);
                if(grandTotal > 0) {
                    var slices = new PieSliceList();
                    foreach(var grp in sportGroups) {
                        double percentage = (grp.Total / grandTotal) * 100.0;
                        ScottPlot.Color sliceColor = GetSportColor(grp.RawSport);
                        string sliceText = percentage >= 5.0 ? $"{percentage:F1}%" : string.Empty;
                        slices.Add(new PieSlice {
                            Value = grp.Total,
                            FillColor = sliceColor,
                            Label = sliceText,
                            LabelFontColor = darkTextOnSlice ? ScottPlot.Colors.White : ScottPlot.Colors.Black,
                            LabelFontSize = 11,
                            LabelBold = true
                        });
                        plotSportPie.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                            LabelText = $"{grp.Sport}: {percentage:F1}% ({grp.Total:F1})",
                            FillColor = sliceColor
                        });
                    }
                    var pie = plotSportPie.Plot.Add.Pie(slices);
                    pie.DonutFraction = 0.45;
                    pie.ExplodeFraction = 0.03;
                    pie.SliceLabelDistance = 1.18;
                    plotSportPie.Plot.ShowLegend(ScottPlot.Alignment.MiddleRight);
                    plotSportPie.Plot.Axes.Frameless();
                    plotSportPie.Plot.HideGrid();
                    plotSportPie.Plot.Title($"Sport Breakdown by {selectedMetric}");
                }
            }
            plotSportPie.Plot.Axes.AutoScale();
            // 4. Weekly Stacked Volume Chart
            plotWeekly.Plot.Clear();
            plotWeekly.Plot.Legend.ManualItems.Clear();
            ResetBottomLegend(plotWeekly.Plot);
            if(allWeeks.Count > 0) {
                StringList activeSports = chrono.Select(w => w.Sport).Distinct().OrderBy(s => CleanSportLabel(s)).ToList();
                var stackedBars = new BarList();
                for(int weekIndex = 0; weekIndex < allWeeks.Count; weekIndex++) {
                    DateTime weekStart = allWeeks[weekIndex];
                    double cumulative = 0;
                    foreach(var sport in activeSports) {
                        double sumValue = chrono
                        .Where(x => GetWeekStart(x.Date) == weekStart && x.Sport == sport)
                        .Sum(x => GetMetricValue(x, selectedMetric));
                        if(sumValue > 0) {
                            stackedBars.Add(new ScottPlot.Bar {
                                Position = weekIndex,
                                ValueBase = cumulative,
                                Value = cumulative + sumValue,
                                FillColor = GetSportColor(sport),
                                LineColor = ScottPlot.Colors.Black,
                                LineWidth = 0.5f
                            });
                            cumulative += sumValue;
                        }
                    }
                }
                plotWeekly.Plot.Add.Bars(stackedBars);
                foreach(var grp in chrono.GroupBy(w => CleanSportLabel(w.Sport)).OrderBy(g => g.Key)) {
                    plotWeekly.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = grp.Key,
                        FillColor = GetSportColor(grp.First().Sport)
                    });
                }
                plotWeekly.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotWeekly.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                ConfigureWeeklyAxisAndShading(plotWeekly, allWeeks, isDarkMode, maxLabels: targetLabels, dateFormat: "MM/dd/yy", showEveryLabel: showAllWeeks);
                plotWeekly.Plot.Title($"Weekly Stacked {selectedMetric} (Week Starting)");
                plotWeekly.Plot.YLabel(selectedMetric);
            }
            plotWeekly.Plot.Axes.AutoScale();
            plotWeekly.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            plotWeekly.Plot.Axes.SetLimitsY(0, double.NaN);
            FitWeeklyShadingHeight(plotWeekly);
            StylePlot(plotDistance, currentTheme, isDarkMode);
            StylePlot(plotHrPace, currentTheme, isDarkMode);
            StylePlot(plotSportPie, currentTheme, isDarkMode);
            StylePlot(plotWeekly, currentTheme, isDarkMode);

            UpdateTrainingLoadChart();
        }

        /// <summary>
        /// Renders the Fitness (CTL), Fatigue (ATL), and Form (TSB) trend lines for the active source/sport filters.
        /// </summary>
        private void UpdateTrainingLoadChart() {
            plotTrainingLoad.Plot.Clear();
            trainingLoadCrosshair = null;

            string selectedSource = cmbSource.SelectedItem?.ToString() ?? "All - No duplicates";
            string selectedSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";

            // Pull all source/sport-matched workouts across all dates so the 60-day warmup is accurate
            var historyForLoad = DashboardLogic.FilterWorkouts(
                allWorkouts,
                selectedSource,
                selectedSport,
                new DateTime(1990, 1, 1),
                DateTime.Today.AddDays(1));

            currentTrainingLoadSeries = DashboardLogic.CalculateTrainingLoadSeries(historyForLoad, dtpStart.Value, dtpEnd.Value);
            if(currentTrainingLoadSeries.Count == 0) {
                trainingLoadBaseTitle = "Fitness, Fatigue & Form (CTL / ATL / TSB)";
                plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
                plotTrainingLoad.Refresh();
                return;
            }

            double[] xs = currentTrainingLoadSeries.Select(p => p.Date.ToOADate()).ToArray();
            double[] ctlYs = currentTrainingLoadSeries.Select(p => p.CtlFitness).ToArray();
            double[] atlYs = currentTrainingLoadSeries.Select(p => p.AtlFatigue).ToArray();
            double[] tsbYs = currentTrainingLoadSeries.Select(p => p.TsbForm).ToArray();

            // Zero baseline reference line for Form (TSB > 0 = fresh/tapered, TSB < 0 = fatigued)
            var zeroLine = plotTrainingLoad.Plot.Add.HorizontalLine(0);
            zeroLine.Color = ScottPlot.Colors.Gray.WithAlpha(0.5);
            zeroLine.LinePattern = ScottPlot.LinePattern.Dashed;

            // Plot Fitness (CTL - Blue), Fatigue (ATL - Orange), and Form (TSB - Green)
            var ctlScatter = plotTrainingLoad.Plot.Add.Scatter(xs, ctlYs);
            ctlScatter.LegendText = "Fitness (CTL 42d)";
            ctlScatter.Color = ScottPlot.Color.FromHex("#1E88E5");
            ctlScatter.LineWidth = 2.5f;
            ctlScatter.MarkerSize = 3;

            var atlScatter = plotTrainingLoad.Plot.Add.Scatter(xs, atlYs);
            atlScatter.LegendText = "Fatigue (ATL 7d)";
            atlScatter.Color = ScottPlot.Color.FromHex("#FB8C00");
            atlScatter.LineWidth = 2.0f;
            atlScatter.MarkerSize = 3;

            var tsbScatter = plotTrainingLoad.Plot.Add.Scatter(xs, tsbYs);
            tsbScatter.LegendText = "Form (TSB = CTL - ATL)";
            tsbScatter.Color = ScottPlot.Color.FromHex("#2E7D32");
            tsbScatter.LineWidth = 2.0f;
            tsbScatter.MarkerSize = 3;

            // Add hidden hover crosshair snapped on mouse movement
            trainingLoadCrosshair = plotTrainingLoad.Plot.Add.Crosshair(xs[0], ctlYs[0]);
            trainingLoadCrosshair.IsVisible = false;
            trainingLoadCrosshair.LineColor = ScottPlot.Colors.Cyan.WithAlpha(0.75);
            trainingLoadCrosshair.LinePattern = ScottPlot.LinePattern.Dotted;

            TrainingLoadPoint latest = currentTrainingLoadSeries.Last();
            string formStatus = latest.TsbForm >= 5 ? "Fresh / Race Ready"
                : latest.TsbForm >= -10 ? "Optimal Training"
                : latest.TsbForm >= -25 ? "Productive Overload"
                : "High Fatigue / Taper Needed";

            trainingLoadBaseTitle = $"Fitness: {latest.CtlFitness:F1}  |  Fatigue: {latest.AtlFatigue:F1}  |  Form: {latest.TsbForm:+0.0;-0.0;0.0} ({formStatus})";
            plotTrainingLoad.Plot.Axes.DateTimeTicksBottom();
            plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
            plotTrainingLoad.Plot.YLabel("Training Load (TSS / Day)");
            plotTrainingLoad.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);
            plotTrainingLoad.Plot.Axes.AutoScale();
            plotTrainingLoad.Refresh();
        }

        /// <summary>
        /// Snaps the crosshair to the nearest calendar day under the cursor and displays
        /// Daily TSS, Fitness (CTL), Fatigue (ATL), and Form (TSB) in the chart title.
        /// </summary>
        private void PlotTrainingLoad_MouseMove(object? sender, MouseEventArgs e) {
            if(currentTrainingLoadSeries.Count == 0 || trainingLoadCrosshair == null)
                return;

            ScottPlot.Pixel mousePixel = new(e.X, e.Y);
            ScottPlot.Coordinates coords = plotTrainingLoad.Plot.GetCoordinates(mousePixel);

            // Find the nearest day by OADate X-coordinate
            TrainingLoadPoint nearest = currentTrainingLoadSeries[0];
            double bestDist = double.MaxValue;
            foreach(TrainingLoadPoint pt in currentTrainingLoadSeries) {
                double dist = Math.Abs(pt.Date.ToOADate() - coords.X);
                if(dist < bestDist) {
                    bestDist = dist;
                    nearest = pt;
                }
            }

            trainingLoadCrosshair.Position = new ScottPlot.Coordinates(nearest.Date.ToOADate(), nearest.CtlFitness);
            trainingLoadCrosshair.IsVisible = true;
            plotTrainingLoad.Plot.Title(
                $"{nearest.Date:MMM dd, yyyy}  |  Daily TSS: {nearest.DailyTss:F0}  |  Fitness: {nearest.CtlFitness:F1}  |  Fatigue: {nearest.AtlFatigue:F1}  |  Form: {nearest.TsbForm:+0.0;-0.0;0.0}");
            plotTrainingLoad.Refresh();
        }

        /// 
        /// Generates a formatted text summary of aggregate totals, averages, and per-sport statistics in the summary tab.
        /// 
        private void UpdateFancySummary() {
            if(filteredWorkouts.Count == 0) {
                rtbSummary.Text = "No workouts match the active filters.";
                return;
            }
            double totalMiles = filteredWorkouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            double avgHr = filteredWorkouts.Where(w => w.AvgHeartRate > 0).Select(w => (double)w.AvgHeartRate).DefaultIfEmpty(0).Average();
            int totalAscent = filteredWorkouts.Sum(w => w.TotalAscentFeet);
            WorkoutSummary longest = filteredWorkouts.OrderByDescending(w => w.DistanceMiles).First();
            var builder = new StringBuilder();
            builder.AppendLine("============================================================");
            builder.AppendLine("             SPARTANMETRICS PERFORMANCE SUMMARY             ");
            builder.AppendLine("============================================================");
            builder.AppendLine($"  Workouts Matched   : {filteredWorkouts.Count}");
            builder.AppendLine($"  Total Distance     : {totalMiles:F2} miles");
            builder.AppendLine($"  Total Moving Time  : {(int)totalTime.TotalHours}h {totalTime.Minutes}m");
            builder.AppendLine($"  Total Elevation    : {totalAscent:N0} ft");
            builder.AppendLine($"  Average Heart Rate : {(avgHr > 0 ? $"{avgHr:F0} bpm" : "--")}");
            builder.AppendLine($"  Longest Effort     : {longest.DistanceMiles:F2} mi ({longest.Sport} on {longest.Date:MM/dd/yyyy})");
            builder.AppendLine("============================================================");
            builder.AppendLine("\nBREAKDOWN BY SPORT:");
            foreach(var grp in filteredWorkouts.GroupBy(w => w.Sport)) {
                double sportAvgHr = grp.Where(x => x.AvgHeartRate > 0).Select(x => (double)x.AvgHeartRate).DefaultIfEmpty(0).Average();
                string hrLabel = sportAvgHr > 0 ? $"{sportAvgHr:F0} bpm" : "--";
                builder.AppendLine($"  - {grp.Key,-18} | {grp.Count(),3} sessions | {grp.Sum(x => x.DistanceMiles),7:F2} mi | Avg HR: {hrLabel}");
            }
            rtbSummary.Text = builder.ToString();
        }

        /// 
        /// Prompts for a save location and exports the currently filtered workouts to a multi-sheet Excel workbook.
        /// 
        /// The Export Excel button raising the click event.
        /// An  instance containing the event data.
        private void btnExportExcel_Click(object sender, EventArgs e) {
            if(filteredWorkouts.Count == 0) {
                MessageBox.Show("Filter or load some workouts first.", "Nothing to Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var saveDialog = new SaveFileDialog {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"SpartanMetrics_Report_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if(saveDialog.ShowDialog() == DialogResult.OK) {
                ExcelReport.Export(
                    saveDialog.FileName,
                    filteredWorkouts,
                    currentSelectedWorkout,
                    currentSelectedDetails?.Laps,
                    workoutDataStore,
                    allWorkouts,
                    isMetricUnits);
                MessageBox.Show("Excel report generated successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// 
        /// Merges imported Strava workouts into , skipping any Strava ID already loaded.
        /// 
        /// The collection of Strava  entries to merge.
        /// The count of newly added Strava workouts.
        private int MergeStravaList(WorkoutList stravaActivities) {
            int addedCount = 0;
            foreach(WorkoutSummary item in stravaActivities) {
                if(allWorkouts.Any(w => w.Source == "Strava" && w.StravaActivityId == item.StravaActivityId))
                    continue;
                allWorkouts.Add(item);
                addedCount++;
            }
            allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
            return addedCount;
        }

        /// 
        /// Rebuilds the sport filter dropdown from all currently loaded workouts while preserving the active selection.
        /// 
        private void RefreshSportDropdown() {
            string previousSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";
            cmbSport.Items.Clear();
            cmbSport.Items.Add("All Activities");
            foreach(string sport in allWorkouts.Select(w => w.Sport).Distinct().OrderBy(s => s))
                cmbSport.Items.Add(sport);
            int idx = cmbSport.Items.IndexOf(previousSport);
            cmbSport.SelectedIndex = idx >= 0 ? idx : 0;
        }

        /// 
        /// Prompts the user to select a Strava bulk export .zip archive or activities.csv file,
        /// merges unique workouts, caches them, and refreshes the dashboard.
        /// 
        private void ImportStravaArchiveFile() {
            using var openDialog = new OpenFileDialog {
                Title = "Select Strava Export Archive (.zip) or activities.csv",
                Filter = "Strava Export (.zip;.csv)|.zip;.csv|ZIP Archive (.zip)|.zip|CSV File (.csv)|.csv"
            };

            if(openDialog.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imported = StravaArchiveImporter.ImportFromFile(openDialog.FileName);
            if(imported.Count == 0) {
                MessageBox.Show(this, "No activities were found in the selected Strava export file.", "Strava Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int addedCount = MergeStravaList(imported);

            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            cmbSource.SelectedItem = "All (Unique Entries Only)";
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "All Time");
            ApplyFilters();

            MessageBox.Show(this, $"Imported {addedCount} Strava workout(s).", "SpartanMetrics", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// 
        /// Removes all imported Strava workouts from memory and updates the local cache file on disk.
        /// 
        private void ClearCachedStravaWorkouts() {
            allWorkouts.RemoveAll(w => w.Source == "Strava");
            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            ApplyFilters();
            MessageBox.Show(this, "Imported Strava workouts have been cleared.", "SpartanMetrics", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// 
        /// Opens the bundled DocFX User Guide and API Reference via  on a local
        /// loopback HTTP port, falling back to the hosted GitHub Pages documentation site if local files are absent.
        /// 
        internal static void OpenAppDocumentation() {
            if(LocalDocsServer.OpenDocumentation())
                return;
            string docsHost = string.Join(".", "cnaustin", "github", "io");
            var onlineUri = new UriBuilder("https", docsHost, -1, "SpartanMetrics/").Uri;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                FileName = onlineUri.AbsoluteUri,
                UseShellExecute = true
            });
        }
    }

    /// 
    /// Displays application version details, author credits, and custom branding for .
    /// 
    internal sealed class AboutForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly System.Drawing.Image? portraitImage;
        /// 
        /// Initializes a new instance of the  class.
        /// 
        /// The application icon displayed in the dialog title bar.
        /// The base directory searched for the Spartathlon portrait image.
        /// The active  palette.
        /// true if Dark Mode is enabled; otherwise false.
        public AboutForm(System.Drawing.Icon? appIcon, string imageFolder, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = "About SpartanMetrics";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(560, 295);
            Icon = appIcon;
            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }
            System.Drawing.Color borderCol = palette.SecondaryAccent;
            System.Drawing.Color btnBg = palette.SecondaryAccent;
            System.Drawing.Color btnFg = System.Drawing.Color.White;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var pnlPhotoFrame = new Panel {
                Location = new System.Drawing.Point(24, 24),
                Size = new System.Drawing.Size(188, 188),
                BackColor = borderCol,
                Padding = new Padding(1)
            };
            var picPortrait = new PictureBox {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = palette.FormBg
            };
            portraitImage = LoadHighResCroppedPortrait(imageFolder, 360);
            if(portraitImage != null)
                picPortrait.Image = portraitImage;
            else if(appIcon != null) {
                portraitImage = appIcon.ToBitmap();
                picPortrait.Image = portraitImage;
            }
            pnlPhotoFrame.Controls.Add(picPortrait);
            int rightX = 232;
            int rightW = 304;
            var lblTitle = new System.Windows.Forms.Label {
                Text = "SpartanMetrics\nEndurance Workout Analyzer",
                Font = new System.Drawing.Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(rightX, 22),
                Size = new System.Drawing.Size(rightW, 52),
                ForeColor = palette.TextFg
            };
            var lblVersion = new System.Windows.Forms.Label {
                Text = "Version 1.0  •  .NET 11 Windows Forms",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 78),
                Size = new System.Drawing.Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var lblAuthor = new System.Windows.Forms.Label {
                Text = "Author: Christina Austin",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 106),
                Size = new System.Drawing.Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var pnlDivider = new Panel {
                Location = new System.Drawing.Point(rightX, 136),
                Size = new System.Drawing.Size(rightW, 1),
                BackColor = borderCol
            };
            var lblBuiltWithHeader = new System.Windows.Forms.Label {
                Text = "Built with:",
                Font = new System.Drawing.Font("Segoe UI", 9f),
                Location = new System.Drawing.Point(rightX, 146),
                Size = new System.Drawing.Size(rightW, 18),
                ForeColor = palette.MutedFg
            };
            var lblStack = new System.Windows.Forms.Label {
                Text = "Garmin FIT SDK • Strava Export • ScottPlot 5 • ClosedXML",
                Font = new System.Drawing.Font("Segoe UI", 8.75f),
                Location = new System.Drawing.Point(rightX, 166),
                Size = new System.Drawing.Size(rightW + 12, 22),
                ForeColor = palette.TextFg
            };
            var lnkDocs = new LinkLabel {
                Text = "User Guide && API Documentation (DocFX) ↗",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 196),
                AutoSize = true,
                LinkColor = (theme == AppTheme.AekAthens && !darkMode) ? palette.TextFg : palette.PrimaryAccent,
                ActiveLinkColor = System.Drawing.Color.DodgerBlue
            };
            lnkDocs.LinkArea = new LinkArea(0, lnkDocs.Text.Length);
            lnkDocs.LinkClicked += (s, e) => MainForm.OpenAppDocumentation();
            var lblCopyright = new System.Windows.Forms.Label {
                Text = "© 2026 Christina Austin. All rights reserved.",
                Font = new System.Drawing.Font("Segoe UI", 8.5f),
                Location = new System.Drawing.Point(rightX, 226),
                Size = new System.Drawing.Size(rightW, 20),
                ForeColor = palette.MutedFg
            };
            var btnOk = new Button {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(440, 250),
                Size = new System.Drawing.Size(96, 30),
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnOk.FlatAppearance.BorderColor = borderCol;
            btnOk.FlatAppearance.BorderSize = 1;
            AcceptButton = btnOk;
            Controls.Add(pnlPhotoFrame);
            Controls.Add(lblTitle);
            Controls.Add(lblVersion);
            Controls.Add(lblAuthor);
            Controls.Add(pnlDivider);
            Controls.Add(lblBuiltWithHeader);
            Controls.Add(lblStack);
            Controls.Add(lnkDocs);
            Controls.Add(lblCopyright);
            Controls.Add(btnOk);
        }

        /// 
        /// Releases the loaded portrait bitmap when the About dialog is disposed.
        /// 
        /// true to release managed resources; otherwise false.
        protected override void Dispose(bool disposing) {
            if(disposing)
                portraitImage?.Dispose();
            base.Dispose(disposing);
        }

        /// 
        /// Locates and crops the Spartathlon portrait image into a square high-resolution bitmap.
        /// 
        /// The starting directory to search.
        /// The width and height in pixels of the output square bitmap.
        /// A cropped  if found; otherwise null.
        private static System.Drawing.Bitmap? LoadHighResCroppedPortrait(string baseFolder, int targetSize) {
            string projectRoot = Path.GetFullPath(Path.Combine(baseFolder, "..", "..", ".."));
            
            var folders = new StringList {
                baseFolder,
                AppDomain.CurrentDomain.BaseDirectory,
                projectRoot,
                Path.Combine(projectRoot, "SpartanMetrics")
            };
            
            var fileNames = new StringList {"app_icon.png", "app_icon.jpg", "app_icon.jpeg"};
            string? imagePath = folders.SelectMany(folder => fileNames.Select(file => Path.Combine(folder, file))).FirstOrDefault(File.Exists);

            if(imagePath == null)
                return null;
            try {
                using var original = new System.Drawing.Bitmap(imagePath);
                int squareSize = Math.Min(original.Width, original.Height);
                int cropX = (original.Width - squareSize) / 2;
                int cropY = Math.Max(0, (original.Height - squareSize) / 6);
                var cropRect = new System.Drawing.Rectangle(cropX, cropY, squareSize, squareSize);
                var squareBitmap = new System.Drawing.Bitmap(targetSize, targetSize);
                using(var graphics = System.Drawing.Graphics.FromImage(squareBitmap)) {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    graphics.DrawImage(original, new System.Drawing.Rectangle(0, 0, targetSize, targetSize), cropRect, System.Drawing.GraphicsUnit.Pixel);
                }
                return squareBitmap;
            }
            catch {
                return null;
            }
        }
    }

    /// 
    /// Displays formatted informational messages and status summaries in a styled modal dialog.
    /// 
    internal sealed class InfoDialogForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        /// 
        /// Initializes a new instance of the  class.
        /// 
        /// The window title bar text.
        /// The bold header text displayed above the scrollable body.
        /// The formatted multi-line informational text.
        /// The application icon displayed in the dialog title bar.
        /// The active  palette.
        /// true if Dark Mode is enabled; otherwise false.
        /// The client width of the dialog in pixels.
        /// The client height of the dialog in pixels.
        public InfoDialogForm(
        string title,
        string heading,
        string bodyText,
        System.Drawing.Icon? appIcon,
        AppTheme theme,
        bool darkMode,
        int width = 540,
        int height = 390) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(width, height);
            Icon = appIcon;
            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }
            System.Drawing.Color borderCol = palette.SecondaryAccent;
            System.Drawing.Color btnBg = palette.SecondaryAccent;
            System.Drawing.Color btnFg = System.Drawing.Color.White;
            bool isBrightAccent = (theme == AppTheme.AekAthens && !darkMode) || (theme == AppTheme.Spartathlon && darkMode);
            System.Drawing.Color accentHeaderFg = isBrightAccent
            ? palette.TextFg
            : palette.PrimaryAccent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var lblHeading = new System.Windows.Forms.Label {
                Text = heading,
                Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(22, 16),
                Size = new System.Drawing.Size(width - 44, 28),
                ForeColor = accentHeaderFg
            };
            var rtbBody = new RichTextBox {
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = palette.CardBg,
                ForeColor = palette.TextFg,
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(22, 52),
                Size = new System.Drawing.Size(width - 44, height - 108),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            using var regularFont = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular);
            using var sectionFont = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            string[] lines = bodyText.Split('\n');
            for(int i = 0; i < lines.Length; i++) {
                string line = lines[i];
                bool isSectionHeader = line.Length > 3 && char.IsDigit(line[0]) && line[1] == '.' && line[2] == ' ';
                rtbBody.SelectionFont = isSectionHeader ? sectionFont : regularFont;
                rtbBody.SelectionColor = isSectionHeader ? accentHeaderFg : palette.TextFg;
                rtbBody.AppendText(i < lines.Length - 1 ? line + "\n" : line);
            }
            rtbBody.SelectionStart = 0;
            rtbBody.ScrollToCaret();
            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(width - 118, height - 44),
                Size = new System.Drawing.Size(96, 30),
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnClose.FlatAppearance.BorderColor = borderCol;
            btnClose.FlatAppearance.BorderSize = 1;
            AcceptButton = btnClose;
            Controls.Add(lblHeading);
            Controls.Add(rtbBody);
            Controls.Add(btnClose);
        }
    }

    /// 
    /// Custom color table for  so hover highlights and dropdown borders match the active theme and Light/Dark mode.
    /// 
    internal sealed class ThemedMenuColorTable : ProfessionalColorTable {
        private readonly ThemePalette palette;
        /// 
        /// Initializes a new instance of the  class.
        /// 
        /// The active  palette.
        /// true if Dark Mode is enabled; otherwise false.
        public ThemedMenuColorTable(AppTheme activeTheme, bool darkMode) => palette = ThemePalette.Get(activeTheme, darkMode);
        public override System.Drawing.Color MenuStripGradientBegin => palette.MenuBg;
        public override System.Drawing.Color MenuStripGradientEnd => palette.MenuBg;
        public override System.Drawing.Color ToolStripDropDownBackground => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientBegin => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientMiddle => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientEnd => palette.ControlBg;
        public override System.Drawing.Color MenuBorder => palette.GridColor;
        public override System.Drawing.Color MenuItemBorder => palette.PrimaryAccent;
        public override System.Drawing.Color MenuItemSelected => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemSelectedGradientBegin => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemSelectedGradientEnd => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemPressedGradientBegin => palette.PrimaryAccent;
        public override System.Drawing.Color MenuItemPressedGradientEnd => palette.PrimaryAccent;
    }
}
