// =============================================================================
// File: CourseSimulationForm.Help.cs
// Author: Christina Austin
// Date: 12/29/2026
// Description: Partial class displaying a unified FormHelpDialog quick guide
//              and EXAMPLES dialog for CourseSimulationForm matching active units.
// =============================================================================
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Help dialog partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Displays a unified user guide with EXAMPLES matching the active Imperial or Metric unit setting.
        /// </summary>
        /// <param name="sender">The Help button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private void BtnHelp_Click(object? sender, EventArgs e) {
            bool isDark = themeSurfaceBg.GetBrightness() < 0.45f;
            Color hdr = themeHeaderBg.GetBrightness() > 0.65f ? Color.FromArgb(24, 52, 92) : themeHeaderBg;
            ThemePalette palette = new() {
                DisplayName = "Course Solver",
                UseDarkTitleBar = isDark,
                WhiteSelectionText = true,
                FormBg = themeSurfaceBg,
                PanelBg = themeAltBg,
                MenuBg = themeSurfaceBg,
                PanelTextFg = themeForeColor,
                ControlBg = themeSurfaceBg,
                CardBg = isDark ? Color.FromArgb(38, 43, 52) : Color.FromArgb(247, 250, 253),
                AltRowBg = themeAltBg,
                TextFg = themeForeColor,
                MutedFg = isDark ? Color.FromArgb(185, 198, 214) : Color.FromArgb(65, 80, 98),
                GridColor = themeAltBg,
                HeaderBg = hdr,
                SelectionBg = Color.FromArgb(46, 125, 210),
                PrimaryAccent = Color.FromArgb(46, 125, 210),
                SecondaryAccent = ControlPaint.Dark(hdr, 0.25f),
                MenuHoverBg = themeAltBg,
                PlotFigureHex = "#FFFFFF",
                PlotDataHex = "#2E7DD2",
                PlotAxisHex = "#333333",
                PlotGridHex = "#E5E7EB",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#111827",
                PlotLegendOutlineHex = "#D1D5DB"
            };
            string paceEx = useImperialUnits ? "153 mi Ultra) Enter Target Finish = 32 : 00 hrs → ~11:15 min/mi" : "246 km Ultra) Enter Target Finish = 32 : 00 hrs → ~7:00 min/km";
            string altEx = useImperialUnits ? "4,920 ft" : "1,500 m";
            string lapseEx = useImperialUnits ? "-3.6°F per 1,000 ft" : "-6.5°C per 1,000 m";
            string weatherEx = useImperialUnits ? "Day = 90°F, Night = 54°F, Humidity = 60%, Carbs = 80 g/hr, Fluid = 22 oz/hr, Sodium = 750 mg/hr" : "Day = 32°C, Night = 12°C, Humidity = 60%, Carbs = 80 g/hr, Fluid = 650 mL/hr, Sodium = 750 mg/hr";
            string body =
            "1. LOAD GPX & FETCH DEM ELEVATION\r\n" +
            "• Load any .GPX file. Waypoints (<wpt>) snap to the route as Standard Aid or Major Crew/Medical hubs. If a GPX lacks altitude tags, click 'Fetch DEM Elevation' to download and cache SRTM terrain elevations.\r\n" +
            "• Example: <wpt lat=\"37.98\" lon=\"23.72\"><name>CP 22 Hellas Can (Major Crew)</name></wpt> snaps as a Major hub.\r\n\r\n" +
            "2. BIDIRECTIONAL TARGET FINISH TIME ↔ TARGET PACE / POWER\r\n" +
            "• Both fields stay linked live. Editing 'Target Finish Time (Hrs : Min)' solves the baseline pace (or watts) required to hit your goal; editing 'Target Pace' (or 'Target Power') updates your projected finish time.\r\n" +
            $"• Example ({paceEx}. (Cycling): Select a Cycling Race Name and enter 215 W.\r\n\r\n" +
            "3. COURSE PHYSICS, FATIGUE DRIFT & STATION STOPS\r\n" +
            $"• Running/Ultra uses the Minetti Grade-Adjusted Pace curve across uphill and downhill gradients plus altitude penalties above {altEx}. Cycling solves aerodynamic drag (CdA), rolling resistance (Crr), and gravity.\r\n" +
            "• Example: Fatigue Drift = 10% slows late-race legs gradually by 10%; Std Aid Stop = 1.5 min and Major/Crew Stop = 6.0 min add realistic aid delays.\r\n\r\n" +
            "4. DIURNAL WEATHER & FUELING\r\n" +
            $"• Day Peak Temp and Night Low Temp model 24-hour temperature swings ({lapseEx} elevation), adjusting hourly fluid and sodium targets per leg.\r\n" +
            $"• Example: {weatherEx} → boosts fluid/sodium on hot afternoon legs.\r\n\r\n" +
            "5. EXPORTS & EXAMPLES\r\n" +
            "• 'Copy Pace Band' copies a compact wristband summary to the clipboard; 'Export Crew CSV' saves a complete checkpoint-by-checkpoint crew sheet.\r\n" +
            "• Example: Use 'Fill Race Goal' to populate recommended ultra defaults or 'Clear Inputs' to reset all fields to blank.";

            FormHelpDialog.Show(this, palette, "GPX Course Pacing & Fueling Solver — Quick Guide & Examples", "GPX COURSE PACING & AID-STATION FUELING SOLVER", body);
        }
    }
}
