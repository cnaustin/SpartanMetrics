// =============================================================================
// File: CourseSimulationExporter.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Exports simulated race pacing and aid-station fueling plans to
//              CSV crew spreadsheets and plain-text pace wristbands.
// =============================================================================

using System;
using System.Globalization;
using System.Text;

namespace SpartanMetrics {
    /// <summary>
    /// Formats <see cref="CourseSimulationReport"/> data for crew CSV files and clipboard pace bands.
    /// </summary>
    public static class CourseSimulationExporter {
        /// <summary>
        /// Exports the leg-by-leg simulation report to CSV format.
        /// </summary>
        /// <param name="report">Completed simulation report.</param>
        /// <param name="useImperial">True for miles/feet/oz; false for metric.</param>
        /// <returns>CSV content string.</returns>
        public static string ExportToCsv(CourseSimulationReport report, bool useImperial) {
            StringBuilder sb = new StringBuilder();
            string dU = useImperial ? "mi" : "km";
            string eU = useImperial ? "ft" : "m";
            string pU = useImperial ? "min/mi" : "min/km";
            string fU = useImperial ? "oz" : "mL";

            sb.AppendLine($"Leg,From,To,Type,CumDist({dU}),LegDist({dU}),Ascent({eU}),Descent({eU}),AvgGrade(%),TargetPace({pU}),LegTime,ElapsedTime,ArrivalClock,CutoffMargin,Temp(C),Carbs(g),Fluid({fU}),Sodium(mg)");

            foreach(CourseLegSimulationResult leg in report.Legs) {
                double cumD = useImperial ? leg.CumulativeDistanceKm * 0.621371 : leg.CumulativeDistanceKm;
                double legD = useImperial ? leg.LegDistanceKm * 0.621371 : leg.LegDistanceKm;
                double asc = useImperial ? leg.LegAscentMeters * 3.28084 : leg.LegAscentMeters;
                double desc = useImperial ? leg.LegDescentMeters * 3.28084 : leg.LegDescentMeters;
                double pace = useImperial ? leg.EffectivePaceMinPerKm / 0.621371 : leg.EffectivePaceMinPerKm;
                double fluid = useImperial ? leg.LegFluidMl * 0.033814 : leg.LegFluidMl;
                string cutoff = leg.CutoffBuffer.HasValue ? FormatSignedSpan(leg.CutoffBuffer.Value) : "";

                sb.AppendLine(string.Join(",",
                        leg.LegNumber, EscapeCsv(leg.FromCheckpoint), EscapeCsv(leg.ToCheckpoint), leg.DestinationCategory,
                        cumD.ToString("F2", CultureInfo.InvariantCulture), legD.ToString("F2", CultureInfo.InvariantCulture),
                        asc.ToString("F0", CultureInfo.InvariantCulture), desc.ToString("F0", CultureInfo.InvariantCulture),
                        leg.AverageGradePercent.ToString("F1", CultureInfo.InvariantCulture), FormatPace(pace),
                        FormatDuration(leg.MovingDuration), FormatDuration(leg.CumulativeElapsed),
                        leg.EstimatedArrivalTime.ToString("MM/dd/yyyy HH:mm", CultureInfo.InvariantCulture), cutoff,
                        leg.EstimatedTempC.ToString("F1", CultureInfo.InvariantCulture), leg.LegCarbsGrams.ToString("F0", CultureInfo.InvariantCulture),
                        fluid.ToString("F0", CultureInfo.InvariantCulture), leg.LegSodiumMg.ToString("F0", CultureInfo.InvariantCulture)));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Formats a compact plain-text pace and fueling wristband summary for clipboard export.
        /// </summary>
        /// <param name="report">Completed simulation report.</param>
        /// <param name="useImperial">True for miles; false for kilometers.</param>
        /// <returns>Formatted plain-text wristband summary.</returns>
        public static string FormatWristbandText(CourseSimulationReport report, bool useImperial) {
            StringBuilder sb = new StringBuilder();
            string dUnit = useImperial ? "mi" : "km";
            sb.AppendLine($"=== {report.Course.CourseName} RACE PACE & FUELING BAND ===");
            sb.AppendLine($"Start: {report.Parameters.RaceStartDateTime:MM/dd/yyyy HH:mm}  |  Est. Finish: {report.EstimatedFinishTime:MM/dd/yyyy HH:mm}");
            sb.AppendLine();

            foreach(CourseLegSimulationResult leg in report.Legs) {
                double cumD = useImperial ? leg.CumulativeDistanceKm * 0.621371 : leg.CumulativeDistanceKm;
                int hrs = (int)Math.Floor(leg.CumulativeElapsed.TotalHours);
                sb.AppendLine($"{leg.ToCheckpoint,-28} | {cumD,6:F1} {dUnit} | Elap {hrs:D2}:{leg.CumulativeElapsed.Minutes:D2} | Arr {leg.EstimatedArrivalTime:HH:mm} | {leg.LegCarbsGrams:F0}g C / {leg.LegSodiumMg:F0}mg Na");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Member: private static string FormatPace(double minPerUnit).
        /// </summary>
        private static string FormatPace(double minPerUnit) {
            int totalSec = (int)Math.Round(minPerUnit * 60.0);
            return $"{totalSec / 60}:{totalSec % 60:D2}";
        }

        /// <summary>
        /// Member: private static string FormatDuration(TimeSpan span).
        /// </summary>
        private static string FormatDuration(TimeSpan span) {
            return $"{(int)Math.Floor(span.TotalHours):D2}:{span.Minutes:D2}:{span.Seconds:D2}";
        }

        /// <summary>
        /// Member: private static string FormatSignedSpan(TimeSpan span).
        /// </summary>
        private static string FormatSignedSpan(TimeSpan span) {
            string sign = span >= TimeSpan.Zero ? "+" : "-";
            TimeSpan abs = span.Duration();
            return $"{sign}{(int)Math.Floor(abs.TotalHours):D2}:{abs.Minutes:D2}";
        }

        /// <summary>
        /// Member: private static string EscapeCsv(string val).
        /// </summary>
        private static string EscapeCsv(string val) {
            if(string.IsNullOrEmpty(val))
                return "";

            return (val.Contains(',') || val.Contains('"') || val.Contains('\n')) ? "\"" + val.Replace("\"", "\"\"") + "\"" : val;
        }
    }
}

