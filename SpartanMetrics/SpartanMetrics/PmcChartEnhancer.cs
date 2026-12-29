// ============================================================================
// File: PmcChartEnhancer.cs
// Author: Christina Austin
// Date: December 24, 2026
// Description: Extension and helper methods to overlay Form (TSB) zones,
//              CTL ramp rate alerts, and injury markers onto ScottPlot PMC charts.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ScottPlot;

namespace SpartanMetrics {
    /// <summary>
    /// Enhances an existing ScottPlot Performance Management Chart with Form zones and ramp rate alerts.
    /// </summary>
    /// <summary>
    /// Represents PmcChartEnhancer.
    /// </summary>
    public static class PmcChartEnhancer {
        /// <summary>
        /// Applies horizontal Form (TSB) color bands and updates the ramp rate status label on a PMC plot.
        /// </summary>
        /// <param name="plot">The ScottPlot <see cref="Plot"/> instance rendering CTL, ATL, and TSB.</param>
        /// <param name="pmcSeries">The daily PMC data series used to evaluate the 7-day CTL ramp rate.</param>
        /// <param name="rampStatusLabel">The WinForms <see cref="System.Windows.Forms.Label"/> displaying the ramp status.</param>
        /// <summary>
        /// Provides ApplyZonesAndRampAlert functionality.
        /// </summary>
        public static void ApplyZonesAndRampAlert(
            Plot plot,
            IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmcSeries,
            System.Windows.Forms.Label rampStatusLabel) {
            if(plot == null)
                return;

            // Shade Fresh / Race Ready TSB zone (+5 to +25)
            var freshZone = plot.Add.HorizontalSpan(5, 25);
            freshZone.FillStyle.Color = Colors.Green.WithAlpha(22);

            // Shade Optimal Productive Training TSB zone (-30 to -10)
            var optimalZone = plot.Add.HorizontalSpan(-30, -10);
            optimalZone.FillStyle.Color = Colors.SteelBlue.WithAlpha(18);

            // Shade High Overreaching Risk TSB zone (below -30)
            var highRiskZone = plot.Add.HorizontalSpan(-150, -30);
            highRiskZone.FillStyle.Color = Colors.Crimson.WithAlpha(20);

            // Evaluate 7-day CTL ramp rate and update the status label if provided
            if(rampStatusLabel != null) {
                var (_, alertMessage) = PerformanceAnalyticsEngine.EvaluateCtlRampRate(pmcSeries);
                rampStatusLabel.Text = alertMessage;
            }
        }

        /// <summary>
        /// Plots warning markers on the PMC chart for dates with moderate-to-severe logged pain entries.
        /// </summary>
        /// <param name="plot">The ScottPlot <see cref="Plot"/> instance rendering the PMC chart.</param>
        /// <param name="painEntries">The collection of logged pain and soreness records.</param>
        /// <param name="minimumSeverity">The minimum pain severity threshold (1-10) required to display a marker.</param>
        /// <summary>
        /// Provides OverlayPainMarkers functionality.
        /// </summary>
        public static void OverlayPainMarkers(
            Plot plot,
            IEnumerable<PainLogEntry> painEntries,
            int minimumSeverity = 5) {
            if(plot == null || painEntries == null)
                return;

            var significantEntries = painEntries.Where(p => p.Severity >= minimumSeverity).ToList();

            foreach(var entry in significantEntries) {
                var marker = plot.Add.Marker(entry.Date.ToOADate(), 0);
                marker.Shape = MarkerShape.FilledTriangleUp;
                marker.Size = 10;
                marker.Color = Colors.OrangeRed;
            }
        }
    }
}


