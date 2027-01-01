// ============================================================================
// File:        ReportsForm.Help.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Interactive guide dialog explaining all 6 ReportsForm views,
//              workflows, and real-world athlete usage examples.
// ============================================================================
using System;

namespace SpartanMetrics {
    /// <summary>
    /// Represents the <see cref="ReportsForm"/> class.
    /// </summary>
    internal sealed partial class ReportsForm {
        /// <summary>
        /// Displays a modal user guide explaining how to use all 6 report views with practical examples.
        /// </summary>
        private void ShowReportsHelpDialog() {
            string body =
            "OVERVIEW & EXPORT CONTROLS\r\n" +
            "• Use the Report dropdown (top-left) to switch across all 6 reports without leaving the window.\r\n" +
            "• Reports automatically reflect your active Start Date, End Date, Sport, and Unit (mi/km) filters from the main dashboard.\r\n" +
            "• Click Export CSV... (bottom-right) to save any active report table for Excel or your coach.\r\n\r\n" +
            "1. TRAINING LOG (Daily Stacked Chart + Workout Table)\r\n" +
            "• How to Use: Inspect daily mileage stacked by sport above and session-by-session Distance, Time, Pace, AvgHR, Elevation, Gear, and Notes below.\r\n" +
            "• Example: Filter to your peak race week (e.g., 12/28/2026 – 01/03/2027) to verify a 15.82 mi long run at 11:02 /mi (146 bpm) and export the log for your coach.\r\n\r\n" +
            "2. HEALTH STATUS (CTL/ATL/TSB + Garmin Wellness JSON)\r\n" +
            "• How to Use: Review your 30-day Fitness (CTL), Fatigue (ATL), and Form (TSB) readiness trend. Click Import Garmin Wellness JSON... to load Garmin Connect sleepData or UDSFile JSON exports for Sleep, SleepScore, HRV, RestingHR, BodyBattery, and Stress.\r\n" +
            "• Example: Two days before a marathon, check that Form_TSB is trending upward toward positive values while HRV and BodyBattery remain elevated.\r\n\r\n" +
            "3. RACE READINESS & TAPER\r\n" +
            "• How to Use: Displays all upcoming races saved in Races -> Add/View Races..., showing DaysOut, Distance (or Fixed Time), TargetPace, and recommended TaperStart date.\r\n" +
            "• Example: Compare ATY Marathon (2 days out, 26.20 mi) against Sparta City Ultra (60 days out, 62.00 mi) and Oceanside 70.3 (95 days out, 70.30 mi) to sequence build and taper blocks.\r\n\r\n" +
            "4. VOLUME & INTENSITY DISTRIBUTION\r\n" +
            "• How to Use: Breaks down Sessions, Distance, Percentage Share, Total Hours, Average HR, and Elevation Gain grouped by sport.\r\n" +
            "• Example: During a multi-sport build, verify your per-sport volume share and confirm aerobic AvgHR stays in Zone 2.\r\n\r\n" +
            "5. GEAR & EQUIPMENT MILEAGE\r\n" +
            "• How to Use: Sums cumulative distance, hours, and last-used date for each shoe, bike, or gear tag assigned in workout notes (grouping untagged sessions under Unassigned).\r\n" +
            "• Example: Track when daily trainers cross 350–450 miles so you can rotate fresh gear before race day.\r\n\r\n" +
            "6. PERSONAL RECORDS (PRs) SUMMARY\r\n" +
            "• How to Use: Summarizes LongestDist, LongestTime, MaxClimb, and BestPace (on efforts >= 0.5 mi/km) per sport across your filtered date range.\r\n" +
            "• Example: Filter to the current season to confirm your longest distance and fastest pace benchmark.";

            FormHelpDialog.Show(this, palette, "SpartanMetrics Reports — User Guide & Examples", "HOW TO USE REPORTS & PRACTICAL EXAMPLES", body);
        }
    }
}
