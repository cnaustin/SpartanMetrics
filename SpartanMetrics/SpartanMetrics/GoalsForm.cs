// ============================================================================
// File:        GoalsForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Dedicated Weekly and Annual Goals dialog with 52-week auto-sync.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Dedicated dialog for managing weekly and annual Run, Bike, and Swim goals.
    /// </summary>
    internal sealed class GoalsForm : Form {
        private const double YardsPerMile = 1760.0, MetersPerMile = 1609.344, MilesToKm = 1.609344;
        private readonly WorkoutDataStore dataStore;
        private readonly WorkoutList allWorkouts;
        private readonly ThemePalette palette;
        private readonly DateTime referenceDate;
        private readonly bool isMetric;
        private bool hasUnsavedChanges, isInitializing, isSyncingGoals;
        private readonly TableLayoutPanel goalsGrid = new();
        private readonly ComboBox cmbAddDisc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 105 };
        private readonly Button btnAddDisc = new(), btnSave = new(), btnClose = new();
        private readonly HashSet<string> activeDisc = new(StringComparer.OrdinalIgnoreCase);
        private readonly NumericUpDown numWRun = new() { Minimum = 0, Maximum = 1000, DecimalPlaces = 1, Increment = 5, Width = 80, Anchor = AnchorStyles.Left }, numARun = new() { Minimum = 0, Maximum = 50000, DecimalPlaces = 0, Increment = 100, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWRun = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left }, prgARun = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWRun = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) }, lblARun = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };
        private readonly NumericUpDown numWBike = new() { Minimum = 0, Maximum = 2000, DecimalPlaces = 1, Increment = 10, Width = 80, Anchor = AnchorStyles.Left }, numABike = new() { Minimum = 0, Maximum = 50000, DecimalPlaces = 0, Increment = 250, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWBike = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left }, prgABike = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWBike = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) }, lblABike = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };
        private readonly NumericUpDown numWSwim = new() { Minimum = 0, Maximum = 200000, DecimalPlaces = 0, Increment = 500, Width = 80, Anchor = AnchorStyles.Left }, numASwim = new() { Minimum = 0, Maximum = 5000000, DecimalPlaces = 0, Increment = 5000, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWSwim = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left }, prgASwim = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWSwim = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) }, lblASwim = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };

        /// <summary>
        /// Initializes a new instance of the <see cref="GoalsForm"/> dialog.
        /// </summary>
        /// <param name="store">The persisted <see cref="WorkoutDataStore"/>.</param>
        /// <param name="workouts">All loaded workouts used to compute weekly and annual progress.</param>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="selectedRefDate">Optional reference date for weekly progress calculation.</param>
        /// <param name="useMetric"><see langword="true"/> for Metric units; <see langword="false"/> for Imperial.</param>
        /// <param name="windowIcon">Optional window icon displayed in the title bar.</param>
        public GoalsForm(WorkoutDataStore store, WorkoutList workouts, ThemePalette activePalette, DateTime? selectedRefDate = null, bool useMetric = false, Icon? windowIcon = null) { if(windowIcon != null) Icon = windowIcon;
            dataStore = store; allWorkouts = workouts; palette = activePalette; referenceDate = (selectedRefDate ?? DateTime.Today).Date; isMetric = useMetric;
            Text = "Weekly & Annual Goals";
            Size = new Size(1280, 310); MinimumSize = new Size(1200, 280); StartPosition = FormStartPosition.CenterParent; BackColor = palette.FormBg; ForeColor = palette.TextFg;
            BuildLayout(); FormHelpDialog.ApplyToForm(this); LoadValues();
        }
        /// <summary>
        /// Builds the weekly and annual goals grid and Save/Close buttons.
        /// </summary>
        private void BuildLayout() {
            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(14) };
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); main.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            var (wkStart, _) = DashboardLogic.CalculateDatePresetRange("This Week", referenceDate, allWorkouts, new DateTime(1990, 1, 1), new DateTime(2099, 12, 31));
            var grp = new GroupBox { Text = $"Weekly && Annual Goals (All Unique — Week of {wkStart:MM/dd/yyyy})", Dock = DockStyle.Fill, ForeColor = palette.TextFg, BackColor = palette.CardBg, Padding = new Padding(14, 8, 14, 8) };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false };
            bar.Controls.AddRange(new Control[] { new Label { Text = "Add Goal:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) }, cmbAddDisc, btnAddDisc });
            StyleBtn(btnAddDisc, "Add Goal", 86); btnAddDisc.Click += (s, e) => { if(cmbAddDisc.SelectedItem is string d) { activeDisc.Add(d); RebuildRows(); RefreshBars(); MarkDirty(); } };
            goalsGrid.Dock = DockStyle.Top; goalsGrid.ColumnCount = 9;
            int[] widths = { 122, 88, 188, 0, 122, 88, 188, 0, 78 };
            for(int i = 0; i < 9; i++) goalsGrid.ColumnStyles.Add(widths[i] > 0 ? new ColumnStyle(SizeType.Absolute, widths[i]) : new ColumnStyle(SizeType.Percent, 50f));
            grp.Controls.Add(goalsGrid); FormHelpDialog.ApplyToForm(this); grp.Controls.Add(bar); FormHelpDialog.ApplyToForm(this);
            foreach(var (w, a, dec) in new[] { (numWRun, numARun, 1), (numWBike, numABike, 1), (numWSwim, numASwim, 0) }) {
                w.ValueChanged += (s, e) => { if(!isInitializing && !isSyncingGoals) { isSyncingGoals = true; a.Value = Math.Clamp(Math.Round(w.Value * 52m, dec == 0 ? 0 : 0), a.Minimum, a.Maximum); isSyncingGoals = false; } RefreshBars(); MarkDirty(); };
                a.ValueChanged += (s, e) => { if(!isInitializing && !isSyncingGoals) { isSyncingGoals = true; w.Value = Math.Clamp(Math.Round(a.Value / 52m, dec), w.Minimum, w.Maximum); isSyncingGoals = false; } RefreshBars(); MarkDirty(); };
            }
            var bot = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };
            StyleBtn(btnClose, "Close", 90); btnClose.Click += (s, e) => Close();
            StyleBtn(btnSave, "Save", 90); btnSave.Enabled = false; btnSave.Click += (s, e) => SaveChanges();
            bot.Controls.Add(btnClose); FormHelpDialog.ApplyToForm(this); bot.Controls.Add(btnSave); FormHelpDialog.ApplyToForm(this); bot.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Weekly & Annual Goals — Guide & Examples", "HOW TO SET WEEKLY & ANNUAL VOLUME GOALS", "1. ADDING & REMOVING DISCIPLINE GOALS\r\n• Pick Run, Bike, or Swim from Add Goal and click Add Goal to display live progress bars comparing completed volume against your targets.\r\n• Click Remove on any row to clear that discipline goal.\r\n\r\n2. 52-WEEK AUTO-SYNC\r\n• Changing a Weekly goal automatically updates the Annual goal (Weekly x 52), and changing an Annual goal automatically updates the Weekly target (Annual / 52).\r\n• Click Save to persist your targets to the main dashboard.\r\n\r\n3. EXAMPLES\r\n• 100-Mile Ultra Build: Set Weekly Run = 55.0 mi -> Annual Run auto-syncs to 2,860 mi; progress bars show exact % completed this week and year-to-date.\r\n• 70.3 Triathlon Balance: Add Run (30 mi/wk = 1,560 mi/yr), Bike (120 mi/wk = 6,240 mi/yr), and Swim (6,000 yd/wk = 312,000 yd/yr)."));
            FormClosing += (s, e) => { if(hasUnsavedChanges) { var r = MessageBox.Show(this, "Save changes to your goals before closing?", "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question); if(r == DialogResult.Cancel) e.Cancel = true; else if(r == DialogResult.Yes) SaveChanges(); } };
            main.Controls.Add(grp, 0, 0); FormHelpDialog.ApplyToForm(this); main.Controls.Add(bot, 0, 1); FormHelpDialog.ApplyToForm(this); Controls.Add(main); FormHelpDialog.ApplyToForm(this);
        }
        /// <summary>
        /// Loads persisted goals into the numeric controls.
        /// </summary>
        private void LoadValues() {
            isInitializing = true; double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile;
            numWRun.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyMileageGoal * df, 1), 0, 1000); numARun.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualMileageGoal * df, 0), 0, 50000);
            numWBike.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyBikeGoal * df, 1), 0, 2000); numABike.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualBikeGoal * df, 0), 0, 50000);
            numWSwim.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklySwimGoal * sf), 0, 200000); numASwim.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualSwimGoal * sf), 0, 5000000);
            activeDisc.Clear(); if(numWRun.Value > 0 || numARun.Value > 0) activeDisc.Add("Run"); if(numWBike.Value > 0 || numABike.Value > 0) activeDisc.Add("Bike"); if(numWSwim.Value > 0 || numASwim.Value > 0) activeDisc.Add("Swim"); if(activeDisc.Count == 0) activeDisc.Add("Run");
            RebuildRows(); RefreshBars(); isInitializing = false; hasUnsavedChanges = false; btnSave.Enabled = false;
        }
        /// <summary>
        /// Rebuilds active discipline rows in the grid.
        /// </summary>
        private void RebuildRows() {
            goalsGrid.SuspendLayout(); goalsGrid.Controls.Clear(); goalsGrid.RowStyles.Clear();
            string[] ord = new[] { "Run", "Bike", "Swim" }.Where(activeDisc.Contains).ToArray();
            goalsGrid.RowCount = Math.Max(1, ord.Length); goalsGrid.Height = Math.Max(36, ord.Length * 36);
            string du = isMetric ? "km" : "mi", su = isMetric ? "m" : "yd";
            for(int r = 0; r < ord.Length; r++) {
                string d = ord[r]; goalsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
                var rm = new Button { Anchor = AnchorStyles.Left }; StyleBtn(rm, "Remove", 68); rm.Height = 26;
                rm.Click += (s, e) => { activeDisc.Remove(d); if(d == "Run") numWRun.Value = numARun.Value = 0; else if(d == "Bike") numWBike.Value = numABike.Value = 0; else numWSwim.Value = numASwim.Value = 0; RebuildRows(); MarkDirty(); };
                if(d == "Run") { goalsGrid.Controls.Add(new Label { Text = $"Weekly Run ({du}):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, r); goalsGrid.Controls.Add(numWRun, 1, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgWRun, 2, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblWRun, 3, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(new Label { Text = $"Annual Run ({du}):", AutoSize = true, Anchor = AnchorStyles.Left }, 4, r); goalsGrid.Controls.Add(numARun, 5, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgARun, 6, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblARun, 7, r); FormHelpDialog.ApplyToForm(this); }
                else if(d == "Bike") { goalsGrid.Controls.Add(new Label { Text = $"Weekly Bike ({du}):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, r); goalsGrid.Controls.Add(numWBike, 1, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgWBike, 2, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblWBike, 3, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(new Label { Text = $"Annual Bike ({du}):", AutoSize = true, Anchor = AnchorStyles.Left }, 4, r); goalsGrid.Controls.Add(numABike, 5, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgABike, 6, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblABike, 7, r); FormHelpDialog.ApplyToForm(this); }
                else { goalsGrid.Controls.Add(new Label { Text = $"Weekly Swim ({su}):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, r); goalsGrid.Controls.Add(numWSwim, 1, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgWSwim, 2, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblWSwim, 3, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(new Label { Text = $"Annual Swim ({su}):", AutoSize = true, Anchor = AnchorStyles.Left }, 4, r); goalsGrid.Controls.Add(numASwim, 5, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(prgASwim, 6, r); FormHelpDialog.ApplyToForm(this); goalsGrid.Controls.Add(lblASwim, 7, r); FormHelpDialog.ApplyToForm(this); }
                goalsGrid.Controls.Add(rm, 8, r); FormHelpDialog.ApplyToForm(this);
            }
            string[] avail = new[] { "Run", "Bike", "Swim" }.Where(x => !activeDisc.Contains(x)).ToArray();
            cmbAddDisc.Items.Clear(); cmbAddDisc.Items.AddRange(avail); cmbAddDisc.Enabled = btnAddDisc.Enabled = avail.Length > 0; if(avail.Length > 0) cmbAddDisc.SelectedIndex = 0;
            goalsGrid.ResumeLayout();
        }
        /// <summary>
        /// Updates progress bars and labels for active disciplines.
        /// </summary>
        private void RefreshBars() {
            double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile; string du = isMetric ? "km" : "mi", su = isMetric ? "m" : "yd";
            if(activeDisc.Contains("Run")) { var p = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, "Run", (double)numWRun.Value / df, (double)numARun.Value / df, referenceDate); prgWRun.Value = (int)Math.Clamp(p.WeeklyPercent, 0, 100); lblWRun.Text = numWRun.Value > 0 ? $"{p.CurrentWeekMiles * df:F1} / {numWRun.Value:F1} {du} ({p.WeeklyPercent:F0}%)" : $"{p.CurrentWeekMiles * df:F1} {du}"; prgARun.Value = (int)Math.Clamp(p.AnnualPercent, 0, 100); lblARun.Text = numARun.Value > 0 ? $"{p.CurrentYearMiles * df:F0} / {numARun.Value:F0} {du} ({p.AnnualPercent:F0}%)" : $"{p.CurrentYearMiles * df:F0} {du}"; }
            if(activeDisc.Contains("Bike")) { var p = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, "Bike", (double)numWBike.Value / df, (double)numABike.Value / df, referenceDate); prgWBike.Value = (int)Math.Clamp(p.WeeklyPercent, 0, 100); lblWBike.Text = numWBike.Value > 0 ? $"{p.CurrentWeekMiles * df:F1} / {numWBike.Value:F1} {du} ({p.WeeklyPercent:F0}%)" : $"{p.CurrentWeekMiles * df:F1} {du}"; prgABike.Value = (int)Math.Clamp(p.AnnualPercent, 0, 100); lblABike.Text = numABike.Value > 0 ? $"{p.CurrentYearMiles * df:F0} / {numABike.Value:F0} {du} ({p.AnnualPercent:F0}%)" : $"{p.CurrentYearMiles * df:F0} {du}"; }
            if(activeDisc.Contains("Swim")) { var p = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, "Swim", (double)numWSwim.Value / sf, (double)numASwim.Value / sf, referenceDate); prgWSwim.Value = (int)Math.Clamp(p.WeeklyPercent, 0, 100); lblWSwim.Text = numWSwim.Value > 0 ? $"{p.CurrentWeekMiles * sf:N0} / {numWSwim.Value:N0} {su} ({p.WeeklyPercent:F0}%)" : $"{p.CurrentWeekMiles * sf:N0} {su}"; prgASwim.Value = (int)Math.Clamp(p.AnnualPercent, 0, 100); lblASwim.Text = numASwim.Value > 0 ? $"{p.CurrentYearMiles * sf:N0} / {numASwim.Value:N0} {su} ({p.AnnualPercent:F0}%)" : $"{p.CurrentYearMiles * sf:N0} {su}"; }
        }
        /// <summary>
        /// Marks goals as modified.
        /// </summary>
        private void MarkDirty() { if(!isInitializing) { hasUnsavedChanges = true; btnSave.Enabled = true; } }
        /// <summary>
        /// Saves goals to disk.
        /// </summary>
        private void SaveChanges() { double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile; dataStore.WeeklyMileageGoal = activeDisc.Contains("Run") ? (double)numWRun.Value / df : 0; dataStore.AnnualMileageGoal = activeDisc.Contains("Run") ? (double)numARun.Value / df : 0; dataStore.WeeklyBikeGoal = activeDisc.Contains("Bike") ? (double)numWBike.Value / df : 0; dataStore.AnnualBikeGoal = activeDisc.Contains("Bike") ? (double)numABike.Value / df : 0; dataStore.WeeklySwimGoal = activeDisc.Contains("Swim") ? (double)numWSwim.Value / sf : 0; dataStore.AnnualSwimGoal = activeDisc.Contains("Swim") ? (double)numASwim.Value / sf : 0; WorkoutHelper.Save(dataStore); hasUnsavedChanges = false; btnSave.Enabled = false; }
        /// <summary>
        /// Applies consistent theme styling to a button.
        /// </summary>
        /// <param name="b">The button to style.</param>
        /// <param name="t">The button display text.</param>
        /// <param name="w">The button width in pixels.</param>
        private void StyleBtn(Button b, string t, int w) { b.Text = t; b.Width = w; b.Height = 28; b.FlatStyle = FlatStyle.Flat; b.BackColor = palette.SecondaryAccent; b.ForeColor = Color.White; }
    }
}










