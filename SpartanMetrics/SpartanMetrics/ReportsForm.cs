// ============================================================================
// File:        ReportsForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Multi-report viewer shell supporting Training Log, Health Status, and PRs.
// ============================================================================
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Identifies the report type displayed in <see cref="ReportsForm"/>.
    /// </summary>
    internal enum ReportCategory {
        TrainingLog, HealthStatus, RaceReadiness, VolumeDistribution, GearMileage, PersonalRecords
    }

    /// <summary>
    /// Interactive viewer and CSV exporter for SpartanMetrics endurance and health reports.
    /// </summary>
    internal sealed partial class ReportsForm : Form {
        private const double MilesToKm = 1.609344, FeetToMeters = 0.3048;
        private readonly WorkoutList workouts;
        private readonly WorkoutDataStore dataStore;
        private readonly ThemePalette palette;
        private readonly bool isMetric;
        private readonly DateTime rangeStart;
        private readonly DateTime rangeEnd;
        private readonly ComboBox cmbReport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
        private readonly System.Windows.Forms.Label lblBanner = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold), Padding = new Padding(8, 6, 8, 0) };
        private readonly Button btnImportWellness = new(), btnExportCsv = new(), btnClose = new();
        private readonly ScottPlot.WinForms.FormsPlot plotDailyLog = new();
        private readonly DataGridView dgvReport = new();
        private TableLayoutPanel mainLayout = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsForm"/> dialog.
        /// </summary>
        /// <param name="initialReport">The initial <see cref="ReportCategory"/> to display.</param>
        /// <param name="activeWorkouts">The filtered list of workouts to report on.</param>
        /// <param name="store">The persisted <see cref="WorkoutDataStore"/>.</param>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="useMetric"><see langword="true"/> for Metric units; <see langword="false"/> for Imperial.</param>
        /// <param name="startDate">Optional start date of the active dashboard range.</param>
        /// <param name="endDate">Optional end date of the active dashboard range.</param>
        /// <param name="windowIcon">Optional window icon displayed in the title bar.</param>
        public ReportsForm(ReportCategory initialReport, WorkoutList activeWorkouts, WorkoutDataStore store, ThemePalette activePalette, bool useMetric = false, DateTime? startDate = null, DateTime? endDate = null, Icon? windowIcon = null) {
            workouts = activeWorkouts;
            dataStore = store;
            palette = activePalette;
            isMetric = useMetric;
            rangeStart = (startDate ?? (workouts.Count > 0 ? workouts.Min(w => w.Date).Date : DateTime.Today.AddDays(-6))).Date;
            rangeEnd = (endDate ?? (workouts.Count > 0 ? workouts.Max(w => w.Date).Date : DateTime.Today)).Date;
            Text = "SpartanMetrics Reports";

            if(windowIcon != null)
                Icon = windowIcon;

            var wa = Screen.FromControl(this).WorkingArea;
            Size = initialReport == ReportCategory.TrainingLog ? new Size(Math.Min(1540, (int)(wa.Width * 0.92)), Math.Min(920, (int)(wa.Height * 0.90))) : new Size(1240, 660);
            MinimumSize = new Size(1060, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            BuildLayout();
            FormHelpDialog.ApplyToForm(this);
            cmbReport.SelectedIndex = (int)initialReport;
        }
    }
}

