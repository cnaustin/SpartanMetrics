// =============================================================================
// File: CourseSimulationForm.GridAndExport.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class handling KPI card updates, checkpoint split grid
//              population, CSV/clipboard export, and sport mode labels.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// KPI updates, grid rendering, and export partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Refreshes the four top-level KPI summary cards with aggregate simulation totals.
        /// </summary>
        private void UpdateKpiCards() {
            if (currentReport == null || currentCourse == null)
                return;
            int hrs = (int)Math.Floor(currentReport.TotalElapsedTime.TotalHours);
            lblKpiFinishTime.Text = $"ESTIMATED FINISH: {hrs:D2}h {currentReport.TotalElapsedTime.Minutes:D2}m\nClock: {currentReport.EstimatedFinishTime:MM/dd/yyyy HH:mm}";
            if (currentReport.Parameters.SportMode == CourseSportMode.Cycling) {
                double spd = useImperialUnits ? currentReport.AverageMovingSpeedKmh * 0.621371 : currentReport.AverageMovingSpeedKmh;
                lblKpiAvgPace.Text = $"AVG MOVING SPEED: {spd:F1} {(useImperialUnits ? "mph" : "km/h")}\nTarget Power: {currentReport.Parameters.TargetCyclingWatts:F0} W";
            }
            else {
                double p = useImperialUnits ? currentReport.AverageMovingPaceMinPerKm / 0.621371 : currentReport.AverageMovingPaceMinPerKm;
                lblKpiAvgPace.Text = $"AVG MOVING PACE: {(int)Math.Floor(p)}:{(int)Math.Round((p - Math.Floor(p)) * 60.0):D2} {(useImperialUnits ? "min/mi" : "min/km")}\nStop Time: {currentReport.TotalStopTime.TotalMinutes:F0} min total";
            }
            double dist = currentCourse.TotalDistanceKm * (useImperialUnits ? 0.621371 : 1.0);
            double gain = currentCourse.TotalAscentMeters * (useImperialUnits ? 3.28084 : 1.0);
            lblKpiElevation.Text = $"DISTANCE: {dist:F2} {(useImperialUnits ? "mi" : "km")}\nTotal Gain: +{gain:F0} {(useImperialUnits ? "ft" : "m")}";
            double fluid = currentReport.TotalFluidLiters * (useImperialUnits ? 33.814 : 1.0);
            lblKpiFuelTotals.Text = $"CARBS: {currentReport.TotalCarbsGrams:F0} g  |  SODIUM: {currentReport.TotalSodiumMg:F0} mg\nTotal Fluid: {fluid:F1} {(useImperialUnits ? "oz" : "L")}";
        }

        /// <summary>
        /// Populates the checkpoint split grid with leg-by-leg pacing, arrival clock, and fueling values.
        /// </summary>
        private void PopulateGrid() {
            if (currentCourse == null)
                return;
            if (currentReport == null) {
                var previewParams = new CourseSimulationParameters { BaseFlatPaceMinPerKm = 6.0 };
                currentReport = CoursePhysicsAndFuelingSolver.SimulateCourse(currentCourse, previewParams);
            }
            dgvSplits.SuspendLayout();
            dgvSplits.Columns.Clear();
            dgvSplits.Rows.Clear();
            string dU = useImperialUnits ? "mi" : "km", eU = useImperialUnits ? "ft" : "m", fU = useImperialUnits ? "oz" : "mL";
            string pU = currentReport.Parameters.SportMode == CourseSportMode.Cycling ? (useImperialUnits ? "mph" : "km/h") : (useImperialUnits ? "min/mi" : "min/km");
            dgvSplits.Columns.Add("Leg", "#");
            dgvSplits.Columns.Add("Checkpoint", "Checkpoint / Split");
            dgvSplits.Columns.Add("Type", "Category");
            dgvSplits.Columns.Add("CumDist", $"Cum ({dU})");
            dgvSplits.Columns.Add("LegDist", $"Leg ({dU})");
            dgvSplits.Columns.Add("Gain", $"Gain ({eU})");
            dgvSplits.Columns.Add("Grade", "Grade %");
            dgvSplits.Columns.Add("Pace", $"Target ({pU})");
            dgvSplits.Columns.Add("LegTime", "Leg Time");
            dgvSplits.Columns.Add("Elapsed", "Elapsed");
            dgvSplits.Columns.Add("Arrival", "Arrival Clock");
            dgvSplits.Columns.Add("Temp", "Temp °C");
            dgvSplits.Columns.Add("Carbs", "Carbs (g)");
            dgvSplits.Columns.Add("Fluid", $"Fluid ({fU})");
            dgvSplits.Columns.Add("Sodium", "Sodium (mg)");

            IEnumerable<CourseLegSimulationResult> rows = chkMajorCheckpointsOnly.Checked
                ? currentReport.Legs.Where(r => r.DestinationCategory == CourseCheckpointCategory.MajorAidOrCrew || r.DestinationCategory == CourseCheckpointCategory.Finish)
                : currentReport.Legs;

            foreach (CourseLegSimulationResult leg in rows) {
                double p = useImperialUnits ? leg.EffectivePaceMinPerKm / 0.621371 : leg.EffectivePaceMinPerKm;
                string paceStr = currentReport.Parameters.SportMode == CourseSportMode.Cycling
                    ? $"{(leg.EffectiveSpeedKmh * (useImperialUnits ? 0.621371 : 1.0)):F1}"
                    : $"{(int)Math.Floor(p)}:{(int)Math.Round((p - Math.Floor(p)) * 60.0):D2}";
                int rowIdx = dgvSplits.Rows.Add(
                    leg.LegNumber, leg.ToCheckpoint,
                    leg.DestinationCategory == CourseCheckpointCategory.MajorAidOrCrew ? "Major / Crew" : (leg.DestinationCategory == CourseCheckpointCategory.Finish ? "Finish" : "Aid / Split"),
                    (leg.CumulativeDistanceKm * (useImperialUnits ? 0.621371 : 1.0)).ToString("F2"),
                    (leg.LegDistanceKm * (useImperialUnits ? 0.621371 : 1.0)).ToString("F2"),
                    $"+{(leg.LegAscentMeters * (useImperialUnits ? 3.28084 : 1.0)):F0}",
                    $"{leg.AverageGradePercent:+0.0;-0.0;0.0}%", paceStr,
                    $"{(int)leg.MovingDuration.TotalHours:D2}:{leg.MovingDuration.Minutes:D2}:{leg.MovingDuration.Seconds:D2}",
                    $"{(int)Math.Floor(leg.CumulativeElapsed.TotalHours):D2}:{leg.CumulativeElapsed.Minutes:D2}",
                    leg.EstimatedArrivalTime.ToString("MM/dd HH:mm"), $"{leg.EstimatedTempC:F1}°",
                    $"{leg.LegCarbsGrams:F0}", $"{(leg.LegFluidMl * (useImperialUnits ? 0.033814 : 1.0)):F0}", $"{leg.LegSodiumMg:F0}");

                if (leg.DestinationCategory == CourseCheckpointCategory.MajorAidOrCrew || leg.DestinationCategory == CourseCheckpointCategory.Finish) {
                    bool isLight = themeSurfaceBg.GetBrightness() > 0.5f; dgvSplits.Rows[rowIdx].DefaultCellStyle.ForeColor = isLight ? Color.FromArgb(12, 115, 58) : Color.FromArgb(130, 224, 170);
                    dgvSplits.Rows[rowIdx].DefaultCellStyle.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold);
                }
            }
            dgvSplits.ResumeLayout();
        }

        /// <summary>
        /// Opens a save dialog and writes the simulated crew pacing and fueling table to CSV.
        /// </summary>
        /// <param name="sender">The toolbar button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private void BtnExportCsv_Click(object? sender, EventArgs e) {
            if (currentReport == null || currentCourse == null)
                return;
            using SaveFileDialog sfd = new SaveFileDialog { Title = "Export Crew Plan", Filter = "CSV File (*.csv)|*.csv", FileName = $"{currentCourse.CourseName}_PaceAndFuelingPlan.csv" };
            if (sfd.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(sfd.FileName, CourseSimulationExporter.ExportToCsv(currentReport, useImperialUnits), Encoding.UTF8);
        }

        /// <summary>
        /// Copies a compact plain-text race pace and fueling band to the system clipboard.
        /// </summary>
        /// <param name="sender">The toolbar button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private void BtnCopyWristband_Click(object? sender, EventArgs e) {
            if (currentReport != null) {
                Clipboard.SetText(CourseSimulationExporter.FormatWristbandText(currentReport, useImperialUnits));
                MessageBox.Show(this, "Race pace & fueling band copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Updates pace/wattage input bounds and labels when switching between Running/Ultra and Cycling.
        /// </summary>
        private void UpdateSportModeLabels() {
            bool isCycling = cmbRaceName.SelectedItem is TargetRaceEntry tr && tr.Sport.Contains("Cycl", StringComparison.OrdinalIgnoreCase);
            lblPaceOrWatts.Text = isCycling ? "Target Power (Watts):" : (useImperialUnits ? "Target Pace (min/mi):" : "Target Pace (min/km):");
            numPaceOrWatts.Minimum = 0m;
            numPaceOrWatts.Maximum = isCycling ? 600m : 30.0m;
            numPaceOrWatts.DecimalPlaces = isCycling ? 0 : 2;
            numPaceOrWatts.Increment = isCycling ? 5m : 0.10m;
        }
    }
}




