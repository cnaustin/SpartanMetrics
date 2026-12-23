// ============================================================================
// File:        MonthlyTrainingPlanForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Modal Monday–Sunday monthly calendar board for viewing and
//              planning endurance training blocks, displaying per-activity
//              monthly totals, activity icons, multi-line Focus tooltips,
//              and drill-down into WeeklyTrainingPlanForm.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Interactive Monday–Sunday monthly training calendar displaying scheduled and completed
    /// sessions with activity icons, per-activity monthly totals, and inline session editing.
    /// </summary>
    internal sealed class MonthlyTrainingPlanForm : Form {
        /// <summary>Persisted list of all scheduled training plan entries.</summary>
        private readonly List<PlannedWorkoutEntry> planEntries;

        /// <summary>Complete collection of loaded Garmin and Strava workouts used for auto-matching.</summary>
        private readonly WorkoutList allWorkouts;

        /// <summary>Active theme color palette applied to all dialog controls.</summary>
        private readonly ThemePalette palette;

        /// <summary>Indicates whether Metric units (km / m) are active instead of Imperial units (mi / yd).</summary>
        private readonly bool isMetric;

        /// <summary>First calendar day of the currently displayed month.</summary>
        private DateTime currentMonthFirst;

        /// <summary>Currently active date selected for adding or editing sessions.</summary>
        private DateTime selectedDate;

        /// <summary>Currently selected workout entry loaded into the editor, or null when adding a new session.</summary>
        private PlannedWorkoutEntry? selectedEntry;

        /// <summary>Suppresses dirty-state tracking while editor controls are populated programmatically.</summary>
        private bool isInitializing;

        /// <summary>Tracks whether unsaved changes have been made since opening or last saving.</summary>
        private bool hasUnsavedChanges;

        /// <summary>Shared tooltip displaying full multi-line Focus notes on hover.</summary>
        private readonly ToolTip cellToolTip = new() { AutoPopDelay = 12000, InitialDelay = 300, ReshowDelay = 150 };

        /// <summary>Cached bold font used for day numbers and session pills.</summary>
        private readonly Font pillBoldFont = new("Segoe UI", 8f, FontStyle.Bold);

        /// <summary>Cached regular font used for compact session metrics.</summary>
        private readonly Font pillRegularFont = new("Segoe UI", 7.75f, FontStyle.Regular);

        private readonly Label lblMonthTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Padding = new Padding(10, 4, 10, 0) };
        private readonly Label lblMonthSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.25f, FontStyle.Bold), Padding = new Padding(4, 4, 4, 4) };
        private readonly TableLayoutPanel calendarGrid = new();
        private readonly Panel[] dayCells = new Panel[42];

        private readonly Label lblSelectedDateValue = new() { AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Padding = new Padding(2, 6, 8, 0) };
        private readonly ComboBox cmbActivity = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135 };
        private readonly ComboBox cmbWorkoutType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly TextBox txtFocus = new() { Width = 210, Height = 52, Multiline = true, AcceptsReturn = true, ScrollBars = ScrollBars.Vertical, WordWrap = true };
        private readonly Label lblPlanDist = new() { Text = "Plan (mi):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) };
        private readonly NumericUpDown numPlanDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 78 };
        private readonly NumericUpDown numPlanHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 44 };
        private readonly NumericUpDown numPlanMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly NumericUpDown numPlanSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };

        private readonly Label lblDoneDist = new() { Text = "Done (mi):", AutoSize = true, Padding = new Padding(0, 6, 3, 0) };
        private readonly NumericUpDown numDoneDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 78 };
        private readonly NumericUpDown numDoneHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 44 };
        private readonly NumericUpDown numDoneMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly NumericUpDown numDoneSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };

        private readonly Button btnAddSession = new();
        private readonly Button btnUpdateSession = new();
        private readonly Button btnClearEditor = new();
        private readonly Button btnRemoveSession = new();
        private readonly Button btnOpenWeek = new();
        private readonly Button btnSave = new();
        private readonly Button btnClose = new();

        /// <summary>
        /// Initializes a new instance of the MonthlyTrainingPlanForm dialog.
        /// </summary>
        /// <param name="workouts">All loaded Garmin and Strava workouts used for auto-matching.</param>
        /// <param name="activePalette">The active ThemePalette applied to the dialog.</param>
        /// <param name="anchorDate">The reference date whose calendar month opens initially.</param>
        /// <param name="useMetricUnits">True to display Metric units (km / m); false for Imperial (mi / yd).</param>
        public MonthlyTrainingPlanForm(
            WorkoutList workouts,
            ThemePalette activePalette,
            DateTime anchorDate,
            bool useMetricUnits) {
            planEntries = WeeklyPlanManager.Load();
            allWorkouts = workouts;
            palette = activePalette;
            isMetric = useMetricUnits;

            currentMonthFirst = new DateTime(anchorDate.Year, anchorDate.Month, 1);
            selectedDate = anchorDate.Date;

            Text = "Monthly Training Plan";
            Size = new Size(1420, 900);
            MinimumSize = new Size(1260, 780);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            BuildLayout();
            AutoMatchVisibleMonth(overwriteManual: false);
            RefreshCalendar();
            ClearEditor(selectedDate);
            ClearDirty();
        }

        /// <summary>
        /// Releases cached GDI+ fonts and tooltips when the monthly calendar dialog is disposed.
        /// </summary>
        /// <param name="disposing">True to release managed resources; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                cellToolTip.Dispose();
                pillBoldFont.Dispose();
                pillRegularFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Builds the month navigation toolbar, per-activity monthly totals bar, 6x7 Monday–Sunday calendar grid,
        /// inline session editor, and Save/Close action bar.
        /// </summary>
        private void BuildLayout() {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            // Top month-navigation bar
            var navBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnPrevMonth = new Button { Text = "< Prev Month" };
            StyleActionButton(btnPrevMonth, 102);
            btnPrevMonth.Click += (s, e) => NavigateMonth(-1);

            var btnNextMonth = new Button { Text = "Next Month >" };
            StyleActionButton(btnNextMonth, 102);
            btnNextMonth.Click += (s, e) => NavigateMonth(1);

            var btnThisMonth = new Button { Text = "This Month" };
            StyleActionButton(btnThisMonth, 94);
            btnThisMonth.Click += (s, e) => {
                currentMonthFirst = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                selectedDate = DateTime.Today;
                AutoMatchVisibleMonth(overwriteManual: false);
                RefreshCalendar();
                ClearEditor(selectedDate);
            };

            var btnCopyPrevMonth = new Button { Text = "Copy Previous Month" };
            StyleActionButton(btnCopyPrevMonth, 148);
            btnCopyPrevMonth.Click += (s, e) => {
                int copied = WeeklyPlanManager.CopyPreviousMonth(planEntries, currentMonthFirst);
                if(copied == 0) {
                    MessageBox.Show(this, "No scheduled workouts were found in the previous month.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                AutoMatchVisibleMonth(overwriteManual: false);
                RefreshCalendar();
                MarkDirty();
            };
            var btnAutoMatch = new Button { Text = "Auto-Match Completed" };
            StyleActionButton(btnAutoMatch, 152);
            btnAutoMatch.Click += (s, e) => {
                AutoMatchVisibleMonth(overwriteManual: true);
                RefreshCalendar();
                MarkDirty();
            };
            btnOpenWeek.Text = "Open Selected Week View...";
            StyleActionButton(btnOpenWeek, 174);
            btnOpenWeek.Click += (s, e) => OpenWeeklyPlanForSelectedDate();
            navBar.Controls.AddRange(new Control[] {
btnPrevMonth, lblMonthTitle, btnNextMonth,
new Label { Text = " ", Width = 8 },
btnThisMonth, btnCopyPrevMonth, btnAutoMatch, btnOpenWeek
});
            // Per-activity monthly totals bar
            var summaryPanel = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(8, 2, 8, 2) };
            summaryPanel.Controls.Add(lblMonthSummary);
            // 7-column (Mon–Sun) x 7-row (Header + 6 calendar weeks) grid
            calendarGrid.Dock = DockStyle.Fill;
            calendarGrid.ColumnCount = 7;
            calendarGrid.RowCount = 7;
            calendarGrid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            calendarGrid.BackColor = palette.FormBg;
            calendarGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            for(int r = 0; r < 6; r++)
                calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6f));
            string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            for(int c = 0; c < 7; c++) {
                calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f));
                var hdr = new Label {
                    Text = dayNames[c],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    BackColor = palette.HeaderBg,
                    ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.FromArgb(24, 24, 24) : Color.White
                };
                calendarGrid.Controls.Add(hdr, c, 0);
            }
            for(int idx = 0; idx < 42; idx++) {
                var cell = new Panel {
                    Dock = DockStyle.Fill,
                    BackColor = palette.CardBg,
                    Padding = new Padding(3),
                    Margin = new Padding(0),
                    AutoScroll = true
                };
                dayCells[idx] = cell;
                calendarGrid.Controls.Add(cell, idx % 7, (idx / 7) + 1);
            }
            // Inline Session Editor GroupBox
            var grpEditor = new GroupBox {
                Text = "Session Editor (Click any calendar day to schedule, click any workout pill to edit, or double-click a day to open Weekly View)",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(10, 6, 10, 6)
            };
            cmbActivity.Items.Clear();
            cmbActivity.Items.AddRange(new object[] {
"Run", "Bike", "Mountain Bike", "Swim", "Triathlon", "Trail / Ultra", "Strength", "Walk / Hike", "Rest / Mobility"
});
            cmbActivity.DrawMode = DrawMode.OwnerDrawFixed;
            cmbActivity.ItemHeight = 20;
            cmbActivity.DrawItem += CmbActivity_DrawItem;
            cmbActivity.SelectedIndexChanged += (s, e) => UpdateEditorUnitLabels();
            cmbWorkoutType.Items.Clear();
            cmbWorkoutType.Items.AddRange(new object[] {
"Easy", "Aerobic", "Anaerobic", "VO2 Max", "Tempo", "Threshold", "Sprints", "Strides", "Long", "Back-to-back Long"
});
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Planned", "Completed", "Partial", "Missed" });
            cmbActivity.SelectedIndex = 0;
            cmbWorkoutType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            var editorRows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            var editRow1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow1.Controls.AddRange(new Control[] {
new Label { Text = "Date:", AutoSize = true, Padding = new Padding(0, 6, 3, 0) }, lblSelectedDateValue,
new Label { Text = "Activity:", AutoSize = true, Padding = new Padding(6, 6, 3, 0) }, cmbActivity,
new Label { Text = "Workout:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbWorkoutType,
new Label { Text = "Focus:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, txtFocus,
lblPlanDist, numPlanDist,
new Label { Text = "Plan Time (H:M:S):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, numPlanHours, numPlanMins, numPlanSecs
});
            btnAddSession.Text = "Add Session";
            StyleActionButton(btnAddSession, 96);
            btnAddSession.Click += (s, e) => AddNewSession();
            btnUpdateSession.Text = "Update Selected";
            StyleActionButton(btnUpdateSession, 114);
            btnUpdateSession.Enabled = false;
            btnUpdateSession.Click += (s, e) => UpdateSelectedSession();
            btnClearEditor.Text = "Clear";
            StyleActionButton(btnClearEditor, 62);
            btnClearEditor.Click += (s, e) => ClearEditor(selectedDate);
            btnRemoveSession.Text = "Remove Selected";
            StyleActionButton(btnRemoveSession, 118);
            btnRemoveSession.Enabled = false;
            btnRemoveSession.Click += (s, e) => RemoveSelectedSession();
            var editRow2 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow2.Controls.AddRange(new Control[] {
lblDoneDist, numDoneDist,
new Label { Text = "Done Time (H:M:S):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, numDoneHours, numDoneMins, numDoneSecs,
new Label { Text = "Status:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbStatus,
new Label { Text = " ", Width = 10 }, btnAddSession, btnUpdateSession, btnClearEditor, btnRemoveSession
});
            editorRows.Controls.Add(editRow1, 0, 0);
            editorRows.Controls.Add(editRow2, 0, 1);
            grpEditor.Controls.Add(editorRows);
            // Bottom Save / Close bar
            var bottomBar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };
            btnClose.Text = "Close";
            StyleActionButton(btnClose, 96);
            btnClose.Click += (s, e) => Close();
            btnSave.Text = "Save Plan";
            StyleActionButton(btnSave, 96);
            btnSave.Click += (s, e) => SavePlan();
            bottomBar.Controls.AddRange(new Control[] { btnClose, btnSave });
            FormClosing += (s, e) => {
                if(!hasUnsavedChanges)
                    return;
                DialogResult prompt = MessageBox.Show(this, "You have unsaved changes to your Monthly Training Plan. Save before closing?", "Unsaved Training Plan Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if(prompt == DialogResult.Cancel)
                    e.Cancel = true;
                else if(prompt == DialogResult.Yes)
                    SavePlan();
            };
            root.Controls.Add(navBar, 0, 0);
            root.Controls.Add(summaryPanel, 0, 1);
            root.Controls.Add(calendarGrid, 0, 2);
            root.Controls.Add(grpEditor, 0, 3);
            root.Controls.Add(bottomBar, 0, 4);
            Controls.Add(root);
            UpdateEditorUnitLabels();
        }
        /// 
        /// Custom-draws each item in the Activity dropdown with its 16x16 activity icon.
        /// 
        private void CmbActivity_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= cmbActivity.Items.Count)
                return;
            e.DrawBackground();
            string activityText = cmbActivity.Items[e.Index]?.ToString() ?? string.Empty;
            Bitmap icon = WeeklyPlanManager.GetActivityIcon(activityText);
            int iconY = e.Bounds.Top + (e.Bounds.Height - 16) / 2;
            e.Graphics.DrawImage(icon, new Rectangle(e.Bounds.Left + 4, iconY, 16, 16));
            Rectangle textBounds = new(e.Bounds.Left + 24, e.Bounds.Top, e.Bounds.Width - 26, e.Bounds.Height);
            TextRenderer.DrawText(
            e.Graphics,
            activityText,
            e.Font ?? Font,
            textBounds,
            e.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.DrawFocusRectangle();
        }
        /// 
        /// Shifts the active calendar month by the specified offset, auto-matches workouts, and redraws the grid.
        /// 
        /// Number of months to shift (-1 for previous month, +1 for next month).
        private void NavigateMonth(int monthOffset) {
            currentMonthFirst = currentMonthFirst.AddMonths(monthOffset);
            selectedDate = currentMonthFirst;
            AutoMatchVisibleMonth(overwriteManual: false);
            RefreshCalendar();
            ClearEditor(selectedDate);
        }
        /// 
        /// Auto-matches completed Garmin and Strava workouts across the active calendar month.
        /// 
        /// True to overwrite manual completion entries; false to preserve them.
        private void AutoMatchVisibleMonth(bool overwriteManual) {
            DateTime monthLast = currentMonthFirst.AddMonths(1).AddDays(-1);
            WeeklyPlanManager.AutoMatchRange(planEntries, allWorkouts, currentMonthFirst, monthLast, overwriteManual);
        }
        /// 
        /// Opens WeeklyTrainingPlanForm focused on the selected calendar date and reloads entries upon return.
        /// 
        private void OpenWeeklyPlanForSelectedDate() {
            if(hasUnsavedChanges)
                SavePlan();
            using var weekDlg = new WeeklyTrainingPlanForm(allWorkouts, palette, selectedDate, isMetric);
            weekDlg.ShowDialog(this);
            // Reload from disk in case edits were saved inside WeeklyTrainingPlanForm
            planEntries.Clear();
            planEntries.AddRange(WeeklyPlanManager.Load());
            RefreshCalendar();
            ClearEditor(selectedDate);
        }
        /// 
        /// Rebuilds all 42 Monday–Sunday calendar cells, session pills with activity icons,
        /// and the per-activity monthly totals summary strip.
        /// 
        private void RefreshCalendar() {
            DateTime monthLast = currentMonthFirst.AddMonths(1).AddDays(-1);
            lblMonthTitle.Text = $"{currentMonthFirst:MMMM yyyy}";
            int leadingOffset = (7 + (currentMonthFirst.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime gridStart = currentMonthFirst.AddDays(-leadingOffset);
            DateTime gridEnd = gridStart.AddDays(41);
            var visibleEntries = planEntries
            .Where(p => p.Date.Date >= gridStart && p.Date.Date <= gridEnd)
            .ToList();
            for(int idx = 0; idx < 42; idx++) {
                DateTime cellDate = gridStart.AddDays(idx);
                bool isCurrentMonth = cellDate.Month == currentMonthFirst.Month;
                bool isToday = cellDate.Date == DateTime.Today;
                bool isSelectedDay = cellDate.Date == selectedDate.Date;
                Panel cell = dayCells[idx];
                cell.SuspendLayout();
                cell.Controls.Clear();
                cell.BackColor = isSelectedDay
                ? ControlPaint.Light(palette.PrimaryAccent, 0.75f)
                : isCurrentMonth
                ? palette.CardBg
                : palette.FormBg;
                // Top header strip inside each calendar day cell
                var topRow = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.Transparent, Cursor = Cursors.Hand };
                var lblDayNum = new Label {
                    Text = isToday ? $"{cellDate.Day} • Today" : $"{cellDate.Day}",
                    Font = pillBoldFont,
                    ForeColor = isToday
                ? palette.PrimaryAccent
                : isCurrentMonth
                ? palette.TextFg
                : palette.MutedFg,
                    AutoSize = true,
                    Location = new Point(2, 2),
                    Cursor = Cursors.Hand
                };
                var lblAddHint = new Label {
                    Text = "+",
                    Font = pillBoldFont,
                    ForeColor = palette.MutedFg,
                    AutoSize = true,
                    Dock = DockStyle.Right,
                    Padding = new Padding(0, 1, 4, 0),
                    Cursor = Cursors.Hand
                };
                DateTime capturedDate = cellDate;
                void SelectDay(object? s, EventArgs e) {
                    selectedDate = capturedDate;
                    ClearEditor(capturedDate);
                    RefreshCalendar();
                    txtFocus.Focus();
                }
                void DrillDownWeek(object? s, EventArgs e) {
                    selectedDate = capturedDate;
                    OpenWeeklyPlanForSelectedDate();
                }
                cell.Click += SelectDay;
                topRow.Click += SelectDay;
                lblDayNum.Click += SelectDay;
                lblAddHint.Click += SelectDay;
                cell.DoubleClick += DrillDownWeek;
                topRow.DoubleClick += DrillDownWeek;
                lblDayNum.DoubleClick += DrillDownWeek;
                topRow.Controls.Add(lblDayNum);
                topRow.Controls.Add(lblAddHint);
                // Render compact session pills from bottom-to-top then add topRow last so Dock.Top stacks cleanly
                var dayItems = visibleEntries.Where(p => p.Date.Date == cellDate.Date).ToList();
                for(int i = dayItems.Count - 1; i >= 0; i--)
                    cell.Controls.Add(CreateSessionPill(dayItems[i]));
                cell.Controls.Add(topRow);
                cell.ResumeLayout();
            }
            // Compute per-activity totals strictly for the active calendar month
            var monthEntries = planEntries
            .Where(p => p.Date.Date >= currentMonthFirst && p.Date.Date <= monthLast)
            .ToList();
            List<string> activityParts = new List<string>();
            foreach(var grp in monthEntries.GroupBy(p => WeeklyPlanManager.NormalizeActivityLabel(p.Sport))) {
                string activityName = grp.Key;
                double actPlanMiles = grp.Sum(p => p.PlannedDistanceMiles);
                double actDoneMiles = grp.Sum(p => p.CompletedDistanceMiles);
                double actPlanSec = grp.Sum(p => p.PlannedDurationSeconds);
                double actDoneSec = grp.Sum(p => p.CompletedDurationSeconds);
                if(actPlanMiles > 0 || actDoneMiles > 0) {
                    if(activityName.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                        double swimFactor = isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile;
                        string swimUnit = isMetric ? "m" : "yd";
                        activityParts.Add($"{activityName}: {actDoneMiles * swimFactor:N0}/{actPlanMiles * swimFactor:N0} {swimUnit}");
                    }
                    else {
                        double distFactor = isMetric ? WeeklyPlanManager.MilesToKm : 1.0;
                        string distUnit = isMetric ? "km" : "mi";
                        activityParts.Add($"{activityName}: {actDoneMiles * distFactor:F1}/{actPlanMiles * distFactor:F1} {distUnit}");
                    }
                }
                else if(actPlanSec > 0 || actDoneSec > 0) {
                    TimeSpan doneTs = TimeSpan.FromSeconds(actDoneSec);
                    TimeSpan planTs = TimeSpan.FromSeconds(actPlanSec);
                    activityParts.Add($"{activityName}: {(int)doneTs.TotalHours}h{doneTs.Minutes:D2}m/{(int)planTs.TotalHours}h{planTs.Minutes:D2}m");
                }
                else {
                    activityParts.Add($"{activityName}: {grp.Count(p => p.Status == "Completed")}/{grp.Count()}");
                }
            }
            double totalPlanMiles = monthEntries.Sum(p => p.PlannedDistanceMiles);
            double totalDoneMiles = monthEntries.Sum(p => p.CompletedDistanceMiles);
            double totalPlanSec = monthEntries.Sum(p => p.PlannedDurationSeconds);
            double totalDoneSec = monthEntries.Sum(p => p.CompletedDurationSeconds);
            double pct = totalPlanMiles > 0
            ? (totalDoneMiles / totalPlanMiles) * 100.0
            : (totalPlanSec > 0 ? (totalDoneSec / totalPlanSec) * 100.0 : 0);
            string breakdown = activityParts.Count > 0 ? string.Join("   |   ", activityParts) : "No sessions scheduled";
            lblMonthSummary.Text =
            $"{currentMonthFirst:MMMM} Totals:   {breakdown}   |   " +
            $"Sessions: {monthEntries.Count(p => p.Status == "Completed")}/{monthEntries.Count}   |   Compliance: {pct:F0}%";
        }
        /// 
        /// Builds a compact clickable session pill containing the 16x16 activity icon, distance/time summary,
        /// status stripe, and full multi-line Focus tooltip.
        /// 
        /// The PlannedWorkoutEntry to render.
        /// A configured Panel pill control.
        private Panel CreateSessionPill(PlannedWorkoutEntry item) {
            bool isSelected = selectedEntry != null && selectedEntry.Id == item.Id;
            Color statusColor = item.Status switch {
                "Completed" => Color.FromArgb(46, 160, 67),
                "Partial" => Color.FromArgb(219, 109, 40),
                "Missed" => Color.FromArgb(218, 54, 51),
                _ => palette.PrimaryAccent
            };
            string displayActivity = WeeklyPlanManager.NormalizeActivityLabel(item.Sport);
            double activeMiles = item.CompletedDistanceMiles > 0 ? item.CompletedDistanceMiles : item.PlannedDistanceMiles;
            double activeSec = item.CompletedDurationSeconds > 0 ? item.CompletedDurationSeconds : item.PlannedDurationSeconds;
            string metricText = FormatCompactMetric(displayActivity, activeMiles, activeSec);
            var pill = new Panel {
                Dock = DockStyle.Top,
                Height = 22,
                BackColor = isSelected ? palette.SelectionBg : palette.FormBg,
                Margin = new Padding(0, 2, 0, 0),
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle
            };
            var stripe = new Panel { Dock = DockStyle.Left, Width = 3, BackColor = statusColor };
            var pic = new PictureBox {
                Image = WeeklyPlanManager.GetActivityIcon(displayActivity),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(5, 2),
                Size = new Size(16, 16),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            string pillLabel = string.IsNullOrEmpty(metricText)
            ? $"{displayActivity} ({item.WorkoutType})"
            : $"{metricText} • {item.WorkoutType}";
            var lbl = new Label {
                Text = pillLabel,
                Font = pillRegularFont,
                ForeColor = isSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg,
                Location = new Point(23, 2),
                Size = new Size(150, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };
            string focusDetail = string.IsNullOrWhiteSpace(item.Title) ? string.Empty : $"\nFocus: {item.Title.Trim()}";
            string tipText = $"{displayActivity} [{item.Status}] — {item.WorkoutType}\n" +
            $"Plan: {FormatCompactMetric(displayActivity, item.PlannedDistanceMiles, item.PlannedDurationSeconds)}\n" +
            $"Done: {FormatCompactMetric(displayActivity, item.CompletedDistanceMiles, item.CompletedDurationSeconds)}" +
            focusDetail;
            cellToolTip.SetToolTip(pill, tipText);
            cellToolTip.SetToolTip(pic, tipText);
            cellToolTip.SetToolTip(lbl, tipText);
            void SelectPill(object? s, EventArgs e) => LoadEntryIntoEditor(item);
            pill.Click += SelectPill;
            pic.Click += SelectPill;
            lbl.Click += SelectPill;
            pill.Controls.AddRange(new Control[] { stripe, pic, lbl });
            return pill;
        }
        /// 
        /// Formats distance or duration compactly for calendar cell pills.
        /// 
        private string FormatCompactMetric(string activity, double miles, double seconds) {
            if(miles > 0) {
                if(activity.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                    double swimVal = miles * (isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile);
                    return $"{swimVal:N0} {(isMetric ? "m" : "yd")}";
                }
                double distVal = miles * (isMetric ? WeeklyPlanManager.MilesToKm : 1.0);
                return $"{distVal:F1} {(isMetric ? "km" : "mi")}";
            }
            if(seconds > 0) {
                TimeSpan ts = TimeSpan.FromSeconds(seconds);
                return $"{(int)ts.TotalHours}h{ts.Minutes:D2}m";
            }
            return "--";
        }
        /// 
        /// Updates the Plan and Done distance unit labels in the editor based on Activity and Imperial/Metric mode.
        /// 
        private void UpdateEditorUnitLabels() {
            bool isSwim = (cmbActivity.SelectedItem?.ToString() ?? "").Contains("Swim", StringComparison.OrdinalIgnoreCase);
            string unit = isSwim ? (isMetric ? "m" : "yd") : (isMetric ? "km" : "mi");
            lblPlanDist.Text = $"Plan ({unit}):";
            lblDoneDist.Text = $"Done ({unit}):";
            numPlanDist.DecimalPlaces = isSwim ? 0 : 2;
            numDoneDist.DecimalPlaces = isSwim ? 0 : 2;
        }
        /// 
        /// Loads the clicked workout pill into the bottom editor controls.
        /// 
        private void LoadEntryIntoEditor(PlannedWorkoutEntry entry) {
            isInitializing = true;
            try {
                selectedEntry = entry;
                selectedDate = entry.Date.Date;
                lblSelectedDateValue.Text = $"{selectedDate:ddd MM/dd/yyyy}";
                string normalized = WeeklyPlanManager.NormalizeActivityLabel(entry.Sport);
                int actIdx = cmbActivity.Items.IndexOf(normalized);
                if(cmbActivity.Items.Count > 0)
                    cmbActivity.SelectedIndex = actIdx >= 0 ? actIdx : 0;
                UpdateEditorUnitLabels();
                int typeIdx = cmbWorkoutType.Items.IndexOf(entry.WorkoutType);
                if(cmbWorkoutType.Items.Count > 0)
                    cmbWorkoutType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                txtFocus.Text = entry.Title;
                numPlanDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(normalized, entry.PlannedDistanceMiles, isMetric), numPlanDist.Minimum, numPlanDist.Maximum);
                TimeSpan pTime = TimeSpan.FromSeconds(Math.Max(0, entry.PlannedDurationSeconds));
                numPlanHours.Value = Math.Clamp((int)pTime.TotalHours, 0, 100);
                numPlanMins.Value = Math.Clamp(pTime.Minutes, 0, 59);
                numPlanSecs.Value = Math.Clamp(pTime.Seconds, 0, 59);
                numDoneDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(normalized, entry.CompletedDistanceMiles, isMetric), numDoneDist.Minimum, numDoneDist.Maximum);
                TimeSpan dTime = TimeSpan.FromSeconds(Math.Max(0, entry.CompletedDurationSeconds));
                numDoneHours.Value = Math.Clamp((int)dTime.TotalHours, 0, 100);
                numDoneMins.Value = Math.Clamp(dTime.Minutes, 0, 59);
                numDoneSecs.Value = Math.Clamp(dTime.Seconds, 0, 59);
                int statusIdx = cmbStatus.Items.IndexOf(entry.Status);
                if(cmbStatus.Items.Count > 0)
                    cmbStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;
                btnUpdateSession.Enabled = true;
                btnRemoveSession.Enabled = true;
                RefreshCalendar();
            }
            finally {
                isInitializing = false;
            }
        }
        /// 
        /// Adds a new scheduled session to the currently selected calendar date.
        /// 
        private void AddNewSession() {
            string activity = cmbActivity.SelectedItem?.ToString() ?? "Run";
            double planSec = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            double doneSec = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            double doneMiles = WeeklyPlanManager.DisplayToMiles(activity, numDoneDist.Value, isMetric);
            var entry = new PlannedWorkoutEntry {
                Date = selectedDate.Date,
                Sport = activity,
                WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy",
                Title = txtFocus.Text.Trim(),
                PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numPlanDist.Value, isMetric),
                PlannedDurationSeconds = planSec,
                CompletedDistanceMiles = doneMiles,
                CompletedDurationSeconds = doneSec,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Planned",
                IsManualCompletionOverride = doneMiles > 0 || doneSec > 0
            };
            planEntries.Add(entry);
            if(!entry.IsManualCompletionOverride)
                AutoMatchVisibleMonth(overwriteManual: false);
            ClearEditor(selectedDate);
            RefreshCalendar();
            MarkDirty();
        }
        /// 
        /// Updates the currently selected session pill with values from the inline editor.
        /// 
        private void UpdateSelectedSession() {
            if(selectedEntry == null)
                return;
            string activity = cmbActivity.SelectedItem?.ToString() ?? "Run";
            selectedEntry.Date = selectedDate.Date;
            selectedEntry.Sport = activity;
            selectedEntry.WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy";
            selectedEntry.Title = txtFocus.Text.Trim();
            selectedEntry.PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numPlanDist.Value, isMetric);
            selectedEntry.PlannedDurationSeconds = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            selectedEntry.CompletedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numDoneDist.Value, isMetric);
            selectedEntry.CompletedDurationSeconds = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            selectedEntry.Status = cmbStatus.SelectedItem?.ToString() ?? "Planned";
            selectedEntry.IsManualCompletionOverride = true;
            ClearEditor(selectedDate);
            RefreshCalendar();
            MarkDirty();
        }
        /// 
        /// Removes the currently selected session from the training plan.
        /// 
        private void RemoveSelectedSession() {
            if(selectedEntry == null)
                return;
            planEntries.Remove(selectedEntry);
            ClearEditor(selectedDate);
            RefreshCalendar();
            MarkDirty();
        }
        /// 
        /// Resets the session editor fields for the specified calendar date.
        /// 
        private void ClearEditor(DateTime targetDate) {
            selectedEntry = null;
            selectedDate = targetDate.Date;
            lblSelectedDateValue.Text = $"{selectedDate:ddd MM/dd/yyyy}";
            if(cmbActivity.Items.Count > 0)
                cmbActivity.SelectedIndex = 0;
            if(cmbWorkoutType.Items.Count > 0)
                cmbWorkoutType.SelectedIndex = 0;
            UpdateEditorUnitLabels();
            txtFocus.Clear();
            numPlanDist.Value = 0;
            numPlanHours.Value = 0;
            numPlanMins.Value = 0;
            numPlanSecs.Value = 0;
            numDoneDist.Value = 0;
            numDoneHours.Value = 0;
            numDoneMins.Value = 0;
            numDoneSecs.Value = 0;
            if(cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;
            btnUpdateSession.Enabled = false;
            btnRemoveSession.Enabled = false;
        }
        /// 
        /// Persists all plan entries to weekly_plan.json.
        /// 
        private void SavePlan() {
            if(selectedEntry != null)
                UpdateSelectedSession();
            WeeklyPlanManager.Save(planEntries);
            ClearDirty();
        }
        private void MarkDirty() {
            if(!isInitializing)
                hasUnsavedChanges = true;
        }
        private void ClearDirty() => hasUnsavedChanges = false;
        /// 
        /// Applies theme-appropriate styling to dialog action buttons.
        /// 
        private void StyleActionButton(Button btn, int width) {
            btn.Width = width;
            btn.Height = 28;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 1;
            if(palette.DisplayName == "Default (Light)") {
                btn.BackColor = SystemColors.ControlLight;
                btn.ForeColor = SystemColors.ControlText;
                btn.FlatAppearance.BorderColor = SystemColors.ControlDark;
            }
            else {
                btn.BackColor = palette.SecondaryAccent;
                btn.ForeColor = palette.SecondaryAccent.GetBrightness() > 0.65f ? Color.FromArgb(20, 20, 20) : Color.White;
                btn.FlatAppearance.BorderColor = palette.GridColor;
            }
        }
    }
}