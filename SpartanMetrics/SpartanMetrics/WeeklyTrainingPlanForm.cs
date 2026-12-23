// ============================================================================
// File:        WeeklyTrainingPlanForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 22, 2026
// Description: Modal 7-day (Monday–Sunday) calendar board for planning weekly
//              endurance workouts, supporting multiple sessions per day,
//              auto-matching completed Garmin/Strava activities, manual edits,
//              copying the previous week's plan, and Imperial/Metric units.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Interactive 7-day Monday–Sunday training board allowing athletes to schedule multiple workouts
    /// per day, auto-match or manually edit completed activities, copy previous weeks, and compare compliance.
    /// </summary>
    internal sealed class WeeklyTrainingPlanForm : Form {
        /// <summary>Persisted list of all scheduled weekly plan entries.</summary>
        private readonly List<PlannedWorkoutEntry> planEntries;

        /// <summary>Complete collection of loaded Garmin and Strava workouts used for auto-matching.</summary>
        private readonly WorkoutList allWorkouts;

        /// <summary>Active theme color palette applied to all dialog controls.</summary>
        private readonly ThemePalette palette;

        /// <summary>Indicates whether Metric units (km / m) are active instead of Imperial units (mi / yd).</summary>
        private readonly bool isMetric;

        /// <summary>Cached 16x16 sport icons keyed by normalized sport identifier.</summary>
        private readonly Dictionary<string, Bitmap> sportIconCache = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Shared tooltip displaying full multi-line Focus notes when hovering over a workout card.</summary>
        private readonly ToolTip cardToolTip = new() { AutoPopDelay = 12000, InitialDelay = 350, ReshowDelay = 150 };

        /// <summary>Cached bold font used for workout card headers and titles.</summary>
        private readonly Font cardHeaderFont = new("Segoe UI", 8.5f, FontStyle.Bold);

        /// <summary>Cached regular font used for workout card Planned and Completed metric rows.</summary>
        private readonly Font cardBodyFont = new("Segoe UI", 8f, FontStyle.Regular);

        /// <summary>Monday start date of the currently displayed 7-day training week.</summary>
        private DateTime currentWeekMonday;

        /// <summary>Currently selected workout card loaded into the editor, or null when adding a new session.</summary>
        private PlannedWorkoutEntry? selectedEntry;

        /// <summary>Suppresses dirty-state tracking while editor controls are populated programmatically.</summary>
        private bool isInitializing;

        /// <summary>Tracks whether unsaved changes have been made since opening or last saving the plan.</summary>
        private bool hasUnsavedChanges;

        private readonly Label lblWeekRange = new() { AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Padding = new Padding(8, 5, 8, 0) };
        private readonly Label lblWeekSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Padding = new Padding(4, 4, 4, 4) };
        private readonly TableLayoutPanel boardGrid = new();
        private readonly FlowLayoutPanel[] dayColumns = new FlowLayoutPanel[7];
        private readonly Label[] dayHeaders = new Label[7];

        private readonly ComboBox cmbDayOfWeek = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
        private readonly ComboBox cmbSport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
        private readonly ComboBox cmbWorkoutType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };

        // Multi-line Focus / workout notes textarea with blank default text
        private readonly TextBox txtFocus = new() {
            Width = 220,
            Height = 52,
            Multiline = true,
            AcceptsReturn = true,
            ScrollBars = ScrollBars.Vertical,
            WordWrap = true
        };

        private readonly Label lblPlanDist = new() { Text = "Plan (mi):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) };
        private readonly NumericUpDown numPlanDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 80 };
        private readonly NumericUpDown numPlanHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 46 };
        private readonly NumericUpDown numPlanMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly NumericUpDown numPlanSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };

        private readonly Label lblDoneDist = new() { Text = "Done (mi):", AutoSize = true, Padding = new Padding(0, 6, 3, 0) };
        private readonly NumericUpDown numDoneDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 80 };
        private readonly NumericUpDown numDoneHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 46 };
        private readonly NumericUpDown numDoneMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly NumericUpDown numDoneSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };

        private readonly Button btnAddSession = new();
        private readonly Button btnUpdateSession = new();
        private readonly Button btnClearEditor = new();
        private readonly Button btnRemoveSession = new();
        private readonly Button btnSave = new();
        private readonly Button btnClose = new();

        /// <summary>
        /// Initializes a new instance of the WeeklyTrainingPlanForm dialog.
        /// </summary>
        /// <param name="workouts">All loaded Garmin and Strava workouts used for auto-matching completed sessions.</param>
        /// <param name="activePalette">The active ThemePalette applied to the dialog.</param>
        /// <param name="anchorDate">The reference date whose Monday–Sunday week opens initially.</param>
        /// <param name="useMetricUnits">True to display Metric units (km / m); false for Imperial (mi / yd).</param>
        public WeeklyTrainingPlanForm(
            WorkoutList workouts,
            ThemePalette activePalette,
            DateTime anchorDate,
            bool useMetricUnits) {
            planEntries = WeeklyPlanManager.Load();
            allWorkouts = workouts;
            palette = activePalette;
            isMetric = useMetricUnits;

            int diff = (7 + (anchorDate.Date.DayOfWeek - DayOfWeek.Monday)) % 7;
            currentWeekMonday = anchorDate.Date.AddDays(-diff);

            Text = isMetric
                ? "Weekly Training Plan"
                : "Weekly Training Plan";
            Size = new Size(1380, 860);
            MinimumSize = new Size(1240, 760);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            BuildLayout();
            WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
            RefreshBoard();
            ClearEditor(DayOfWeek.Monday);
            ClearDirty();
        }

        /// <summary>
        /// Builds the top week-navigation toolbar, compliance summary strip, 7-column Mon–Sun calendar board,
        /// inline Planned/Completed session editor, and Save/Close bar.
        /// </summary>
        private void BuildLayout() {
            // Root row styles (38px summary strip for per-activity totals, 142px editor for multi-line Focus)
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            // Top week-navigation toolbar
            var navBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnPrevWeek = new Button { Text = "< Prev Week" };
            StyleActionButton(btnPrevWeek, 96);
            btnPrevWeek.Click += (s, e) => NavigateWeek(-7);

            var btnNextWeek = new Button { Text = "Next Week >" };
            StyleActionButton(btnNextWeek, 96);
            btnNextWeek.Click += (s, e) => NavigateWeek(7);

            var btnThisWeek = new Button { Text = "This Week" };
            StyleActionButton(btnThisWeek, 88);
            btnThisWeek.Click += (s, e) => {
                int diff = (7 + (DateTime.Today.DayOfWeek - DayOfWeek.Monday)) % 7;
                currentWeekMonday = DateTime.Today.AddDays(-diff);
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                RefreshBoard();
            };

            var btnCopyPrev = new Button { Text = "Copy Previous Week" };
            StyleActionButton(btnCopyPrev, 142);
            btnCopyPrev.Click += (s, e) => {
                int copied = WeeklyPlanManager.CopyPreviousWeek(planEntries, currentWeekMonday);
                if(copied == 0) {
                    MessageBox.Show(this, "No scheduled workouts were found in the previous week.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                RefreshBoard();
                MarkDirty();
            };

            var btnAutoMatch = new Button { Text = "Auto-Match Completed" };
            StyleActionButton(btnAutoMatch, 152);
            btnAutoMatch.Click += (s, e) => {
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: true);
                RefreshBoard();
                MarkDirty();
            };

            navBar.Controls.AddRange(new Control[] { btnPrevWeek, lblWeekRange, btnNextWeek, new Label { Text = " ", Width = 10 }, btnThisWeek, btnCopyPrev, btnAutoMatch });

            // Weekly compliance summary bar
            var summaryPanel = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(8, 2, 8, 2) };
            summaryPanel.Controls.Add(lblWeekSummary);

            // 7-day Monday–Sunday calendar board grid
            boardGrid.Dock = DockStyle.Fill;
            boardGrid.ColumnCount = 7;
            boardGrid.RowCount = 2;
            boardGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            boardGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            boardGrid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            boardGrid.BackColor = palette.FormBg;

            for(int d = 0; d < 7; d++) {
                boardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f));
                var hdr = new Label {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9.25f, FontStyle.Bold),
                    BackColor = palette.HeaderBg,
                    ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.FromArgb(24, 24, 24) : Color.White
                };
                dayHeaders[d] = hdr;
                boardGrid.Controls.Add(hdr, d, 0);

                var colFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = palette.CardBg, Padding = new Padding(4) };
                int capturedDay = d;
                colFlow.SizeChanged += (s, e) => ResizeCardsInColumn(capturedDay);
                dayColumns[d] = colFlow;
                boardGrid.Controls.Add(colFlow, d, 1);
            }

            // Inline Planned / Completed Session Editor GroupBox
            var grpEditor = new GroupBox {
                Text = "Session Editor (Click any workout card to edit Planned or Completed metrics, or click + Add on any day)",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(10, 6, 10, 6)
            };

            // Populate all dropdown items BEFORE wiring events or selecting indices
            cmbDayOfWeek.Items.Clear();
            cmbDayOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });

            cmbWorkoutType.Items.Clear();
            cmbWorkoutType.Items.AddRange(new object[] { "Easy", "Aerobic", "Anaerobic", "VO2 Max", "Tempo", "Threshold", "Sprints", "Strides", "Long", "Back-to-back Long" });

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Planned", "Completed", "Partial", "Missed" });

            // Populate Activity items with concise names including Mountain Bike
            cmbSport.Items.Clear();
            cmbSport.Items.AddRange(new object[] {
                "Run",
                "Bike",
                "Swim",
                "Triathlon",
                "Trail/Ultra",
                "Strength",
                "Walk/Hike",
                "Mountain Bike",
                "Rest/Mobility"
            });
            cmbSport.DrawMode = DrawMode.OwnerDrawFixed;
            cmbSport.ItemHeight = 20;
            cmbSport.DrawItem += CmbSport_DrawItem;
            cmbSport.SelectedIndexChanged += (s, e) => UpdateEditorUnitLabels();


            // Select initial defaults safely after all item lists are populated
            cmbDayOfWeek.SelectedIndex = 0;
            cmbWorkoutType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbSport.SelectedIndex = 0;

            // Two-row editor layout (60px top row for multi-line Focus textarea, 38px bottom row for Done & buttons)
            var editorRows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

            // Use "Activity:" label in the Session Editor
            var editRow1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow1.Controls.AddRange(new Control[] {
                new Label { Text = "Day:", AutoSize = true, Padding = new Padding(0, 6, 3, 0) }, cmbDayOfWeek,
                new Label { Text = "Activity:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbSport,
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
            btnClearEditor.Click += (s, e) => ClearEditor(DayOfWeek.Monday);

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
                DialogResult prompt = MessageBox.Show(this, "You have unsaved changes to your Weekly Training Plan. Save before closing?", "Unsaved Training Plan Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if(prompt == DialogResult.Cancel)
                    e.Cancel = true;
                else if(prompt == DialogResult.Yes)
                    SavePlan();
            };

            root.Controls.Add(navBar, 0, 0);
            root.Controls.Add(summaryPanel, 0, 1);
            root.Controls.Add(boardGrid, 0, 2);
            root.Controls.Add(grpEditor, 0, 3);
            root.Controls.Add(bottomBar, 0, 4);
            Controls.Add(root);
            UpdateEditorUnitLabels();
        }

        /// <summary>
        /// Custom-draws each item in the Sport dropdown with its 16x16 sport icon and theme-matched text.
        /// </summary>
        /// <param name="sender">The Sport ComboBox raising the draw event.</param>
        /// <param name="e">A DrawItemEventArgs containing item bounds and graphics context.</param>
        private void CmbSport_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= cmbSport.Items.Count)
                return;

            e.DrawBackground();

            string sportText = cmbSport.Items[e.Index]?.ToString() ?? string.Empty;
            Bitmap icon = GetSportIcon(sportText);

            // Draw the 16x16 sport icon centered vertically on the left
            int iconY = e.Bounds.Top + (e.Bounds.Height - 16) / 2;
            e.Graphics.DrawImage(icon, new Rectangle(e.Bounds.Left + 4, iconY, 16, 16));

            // Draw the sport name to the right of the icon
            Rectangle textBounds = new(e.Bounds.Left + 24, e.Bounds.Top, e.Bounds.Width - 26, e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                sportText,
                e.Font ?? Font,
                textBounds,
                e.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            e.DrawFocusRectangle();
        }

        /// <summary>
        /// Shifts the active calendar week by the specified day offset, auto-matches workouts, and redraws the board.
        /// </summary>
        /// <param name="dayOffset">Number of days to shift (-7 for previous week, +7 for next week).</param>
        private void NavigateWeek(int dayOffset) {
            currentWeekMonday = currentWeekMonday.AddDays(dayOffset);
            WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
            RefreshBoard();
            ClearEditor(DayOfWeek.Monday);
        }

        /// <summary>
        /// Rebuilds all 7 Monday–Sunday day columns, workout cards, per-day Add buttons,
        /// and the per-activity weekly compliance summary strip.
        /// </summary>
        private void RefreshBoard() {
            // Update the header date range label for the active Monday–Sunday week
            DateTime weekSunday = currentWeekMonday.AddDays(6);
            lblWeekRange.Text = $"Week of {currentWeekMonday:MM/dd/yyyy} – {weekSunday:MM/dd/yyyy}";

            // Filter planned sessions belonging to the active 7-day window
            var weekEntries = planEntries
                .Where(p => p.Date.Date >= currentWeekMonday && p.Date.Date <= weekSunday)
                .ToList();

            // Populate each day column (Monday = 0 through Sunday = 6) with its cards and "+ Add" button
            for(int d = 0; d < 7; d++) {
                DateTime dayDate = currentWeekMonday.AddDays(d);
                dayHeaders[d].Text = $"{dayDate:ddd MM/dd}";

                FlowLayoutPanel col = dayColumns[d];
                col.SuspendLayout();
                col.Controls.Clear();

                int cardWidth = Math.Max(140, col.ClientSize.Width - 14);
                foreach(PlannedWorkoutEntry item in weekEntries.Where(p => p.Date.Date == dayDate))
                    col.Controls.Add(CreateWorkoutCard(item, cardWidth));

                var btnDayAdd = new Button { Text = $"+ Add ({dayDate:ddd})", Width = cardWidth, Height = 26, Margin = new Padding(0, 4, 0, 2) };
                StyleActionButton(btnDayAdd, cardWidth);
                btnDayAdd.Height = 26;
                DayOfWeek targetDow = dayDate.DayOfWeek;
                btnDayAdd.Click += (s, e) => {
                    ClearEditor(targetDow);
                    txtFocus.Focus();
                };
                col.Controls.Add(btnDayAdd);
                col.ResumeLayout();
            }

            // Build per-activity weekly totals (Completed / Planned) instead of an overall combined total
            var activityParts = new List<string>();
            foreach(var grp in weekEntries.GroupBy(p => NormalizeActivityLabel(p.Sport))) {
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

            // Compute overall session completion count and compliance percentage
            double totalPlanMiles = weekEntries.Sum(p => p.PlannedDistanceMiles);
            double totalDoneMiles = weekEntries.Sum(p => p.CompletedDistanceMiles);
            double totalPlanSec = weekEntries.Sum(p => p.PlannedDurationSeconds);
            double totalDoneSec = weekEntries.Sum(p => p.CompletedDurationSeconds);
            double pct = totalPlanMiles > 0
                ? (totalDoneMiles / totalPlanMiles) * 100.0
                : (totalPlanSec > 0 ? (totalDoneSec / totalPlanSec) * 100.0 : 0);

            string totalsBreakdown = activityParts.Count > 0
                ? string.Join("   |   ", activityParts)
                : "No sessions scheduled";

            lblWeekSummary.Text =
                $"Activity Totals:   {totalsBreakdown}   |   " +
                $"Sessions: {weekEntries.Count(p => p.Status == "Completed")}/{weekEntries.Count}   |   Compliance: {pct:F0}%";
        }

        /// <summary>
        /// Builds a clickable card displaying an activity icon, workout type, multi-line focus summary,
        /// status badge, and hover tooltip showing the full unflattened Focus notes.
        /// </summary>
        /// <param name="item">The PlannedWorkoutEntry to render.</param>
        /// <param name="width">The target card width in pixels.</param>
        /// <returns>A configured Panel card control.</returns>
        private Panel CreateWorkoutCard(PlannedWorkoutEntry item, int width) {
            bool isSelected = selectedEntry != null && selectedEntry.Id == item.Id;
            Color statusColor = item.Status switch {
                "Completed" => Color.FromArgb(46, 160, 67),
                "Partial" => Color.FromArgb(219, 109, 40),
                "Missed" => Color.FromArgb(218, 54, 51),
                _ => palette.PrimaryAccent
            };

            var card = new Panel {
                Width = width,
                Height = 96,
                BackColor = isSelected ? palette.SelectionBg : palette.FormBg,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(6, 4, 6, 4),
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle
            };
            Color textColor = isSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg;
            Color headerColor = isSelected && palette.WhiteSelectionText ? Color.White : statusColor;

            string displayActivity = NormalizeActivityLabel(item.Sport);
            string cleanFocus = string.IsNullOrWhiteSpace(item.Title)
                ? string.Empty
                : string.Join(" • ", item.Title
                    .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(line => line.Trim()));
            string summaryText = string.IsNullOrEmpty(cleanFocus)
                ? item.WorkoutType
                : $"{item.WorkoutType}: {cleanFocus}";

            var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = statusColor };

            var picSport = new PictureBox {
                Image = GetSportIcon(displayActivity),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(10, 4),
                Size = new Size(16, 16),
                BackColor = Color.Transparent
            };

            var lblTop = new Label {
                Text = $"{displayActivity}  [{item.Status}]",
                Font = cardHeaderFont,
                ForeColor = headerColor,
                Location = new Point(30, 4),
                Size = new Size(width - 36, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            var lblName = new Label {
                Text = summaryText,
                Font = cardHeaderFont,
                ForeColor = textColor,
                Location = new Point(10, 23),
                Size = new Size(width - 16, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            var lblPlan = new Label {
                Text = $"Plan: {FormatEntryMetrics(displayActivity, item.PlannedDistanceMiles, item.PlannedDurationSeconds)}",
                Font = cardBodyFont,
                ForeColor = textColor,
                Location = new Point(10, 44),
                Size = new Size(width - 16, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            var lblDone = new Label {
                Text = $"Done: {FormatEntryMetrics(displayActivity, item.CompletedDistanceMiles, item.CompletedDurationSeconds)}",
                Font = cardBodyFont,
                ForeColor = textColor,
                Location = new Point(10, 64),
                Size = new Size(width - 16, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };

            // Attach full multi-line Focus notes tooltip across the card and child controls
            if(!string.IsNullOrWhiteSpace(item.Title)) {
                string tipText = $"{displayActivity} — {item.WorkoutType}\n{item.Title.Trim()}";
                cardToolTip.SetToolTip(card, tipText);
                cardToolTip.SetToolTip(picSport, tipText);
                cardToolTip.SetToolTip(lblTop, tipText);
                cardToolTip.SetToolTip(lblName, tipText);
                cardToolTip.SetToolTip(lblPlan, tipText);
                cardToolTip.SetToolTip(lblDone, tipText);
            }

            void SelectCard(object? s, EventArgs e) => LoadEntryIntoEditor(item);
            card.Click += SelectCard;
            picSport.Click += SelectCard;
            lblTop.Click += SelectCard;
            lblName.Click += SelectCard;
            lblPlan.Click += SelectCard;
            lblDone.Click += SelectCard;

            card.Controls.AddRange(new Control[] { stripe, picSport, lblTop, lblName, lblPlan, lblDone });
            return card;
        }

        /// <summary>
        /// Releases cached activity icon bitmaps, fonts, and tooltips when the dialog is disposed.
        /// </summary>
        /// <param name="disposing">True to release managed resources; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                foreach(Bitmap bmp in sportIconCache.Values)
                    bmp.Dispose();
                sportIconCache.Clear();
                cardToolTip.Dispose();
                cardHeaderFont.Dispose();
                cardBodyFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Resizes all workout cards and Add buttons inside a day column when the form resizes.
        /// </summary>
        /// <param name="dayIndex">Zero-based day index (0 = Monday through 6 = Sunday).</param>
        private void ResizeCardsInColumn(int dayIndex) {
            FlowLayoutPanel col = dayColumns[dayIndex];
            int cardWidth = Math.Max(140, col.ClientSize.Width - 14);
            foreach(Control c in col.Controls)
                c.Width = cardWidth;
        }

        /// <summary>
        /// Formats a workout's distance (yards/meters for Swim, miles/km otherwise) and duration for card display.
        /// </summary>
        /// <param name="sport">The workout sport discipline.</param>
        /// <param name="miles">Distance in canonical miles.</param>
        /// <param name="seconds">Duration in total seconds.</param>
        /// <returns>A formatted metrics string, or "--" when empty.</returns>
        private string FormatEntryMetrics(string sport, double miles, double seconds) {
            if(miles <= 0 && seconds <= 0)
                return "--";
            string distPart = string.Empty;
            if(miles > 0) {
                if(sport.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                    double swimVal = miles * (isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile);
                    distPart = $"{swimVal:N0} {(isMetric ? "m" : "yd")}";
                }
                else {
                    double distVal = miles * (isMetric ? WeeklyPlanManager.MilesToKm : 1.0);
                    distPart = $"{distVal:F2} {(isMetric ? "km" : "mi")}";
                }
            }
            string timePart = seconds > 0 ? $"{(int)TimeSpan.FromSeconds(seconds).TotalHours}h {TimeSpan.FromSeconds(seconds).Minutes:D2}m" : string.Empty;
            return !string.IsNullOrEmpty(distPart) && !string.IsNullOrEmpty(timePart) ? $"{distPart} • {timePart}" : distPart + timePart;
        }

        /// <summary>
        /// Retrieves a cached 16x16 sport icon from the Icons folder or generates a crisp vector fallback.
        /// </summary>
        /// <param name="sport">The workout sport discipline name.</param>
        /// <returns>A 16x16 Bitmap icon representing the sport.</returns>
        private Bitmap GetSportIcon(string sport) {
            string key = WeeklyPlanManager.GetSportIconKey(sport);
            if(sportIconCache.TryGetValue(key, out Bitmap? cached))
                return cached;

            // Optional custom file overrides in SpartanMetrics\Icons\
            string fileName = $"sport_{key}.png";
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, "..", "..", ".."));
            string[] candidates = new[] {
        System.IO.Path.Combine(baseDir, "Icons", fileName),
        System.IO.Path.Combine(projectRoot, "Icons", fileName)
    };

            string? foundPath = candidates.FirstOrDefault(System.IO.File.Exists);
            if(foundPath != null) {
                try {
                    byte[] bytes = System.IO.File.ReadAllBytes(foundPath);
                    using var ms = new System.IO.MemoryStream(bytes);
                    using var src = Image.FromStream(ms);
                    var scaled = new Bitmap(16, 16);
                    using var g = Graphics.FromImage(scaled);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, 16, 16));
                    sportIconCache[key] = scaled;
                    return scaled;
                }
                catch {
                }
            }

            Bitmap drawn = CreateVectorSportIcon(key);
            sportIconCache[key] = drawn;
            return drawn;
        }

        /// <summary>
        /// Draws a crisp 16x16 sport badge icon when no custom PNG file is present in Icons\.
        /// </summary>
        /// <param name="key">Normalized sport key returned by WeeklyPlanManager.GetSportIconKey.</param>
        /// <returns>A rendered 16x16 Bitmap icon.</returns>
        private static Bitmap CreateVectorSportIcon(string key) {
            var bmp = new Bitmap(16, 16);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            Color badgeColor = key switch {
                "running" => Color.FromArgb(46, 125, 50),      // Green
                "trail" => Color.FromArgb(27, 94, 32),         // Forest Green
                "mtb" => Color.FromArgb(191, 54, 12),          // Burnt Terracotta / Dirt Orange
                "cycling" => Color.FromArgb(251, 140, 0),      // Road Orange
                "swimming" => Color.FromArgb(30, 136, 229),    // Blue
                "triathlon" => Color.FromArgb(229, 57, 53),    // Crimson
                "strength" => Color.FromArgb(142, 36, 170),    // Purple
                "walk" => Color.FromArgb(109, 76, 65),         // Earth Brown
                "rest" => Color.FromArgb(0, 137, 123),         // Teal
                _ => Color.FromArgb(120, 144, 156)             // Slate
            };

            using var bgBrush = new SolidBrush(badgeColor);
            g.FillEllipse(bgBrush, 0, 0, 15, 15);

            using var pen = new Pen(Color.White, 1.5f) {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };

            switch(key) {
                case "running":
                case "trail":
                // Runner silhouette (head, torso, stride legs, forward arm)
                g.FillEllipse(Brushes.White, 8.5f, 2.2f, 2.8f, 2.8f);
                g.DrawLine(pen, 9.2f, 5.5f, 7.2f, 9.2f);
                g.DrawLine(pen, 6.2f, 6.8f, 11.2f, 6.8f);
                g.DrawLine(pen, 7.2f, 9.2f, 10.8f, 13.0f);
                g.DrawLine(pen, 7.2f, 9.2f, 4.5f, 12.2f);
                break;

                case "cycling":
                // Two wheels and frame triangle
                g.DrawEllipse(pen, 2.2f, 8.2f, 4.2f, 4.2f);
                g.DrawEllipse(pen, 9.6f, 8.2f, 4.2f, 4.2f);
                g.DrawLine(pen, 4.3f, 10.3f, 7.8f, 6.2f);
                g.DrawLine(pen, 7.8f, 6.2f, 11.7f, 10.3f);
                g.DrawLine(pen, 4.3f, 10.3f, 8.6f, 10.3f);
                break;

                case "swimming":
                // Two wavy water lines
                g.DrawBezier(pen, 2.5f, 6.5f, 5.5f, 4.2f, 10.5f, 8.8f, 13.5f, 6.5f);
                g.DrawBezier(pen, 2.5f, 10.5f, 5.5f, 8.2f, 10.5f, 12.8f, 13.5f, 10.5f);
                break;

                case "triathlon":
                // Three discipline dots arranged in a triangle (Swim / Bike / Run)
                g.FillEllipse(Brushes.White, 6.5f, 2.5f, 3.0f, 3.0f);
                g.FillEllipse(Brushes.White, 3.2f, 9.5f, 3.0f, 3.0f);
                g.FillEllipse(Brushes.White, 9.8f, 9.5f, 3.0f, 3.0f);
                break;

                case "strength":
                // Horizontal dumbbell bar with end plates
                g.DrawLine(pen, 3.2f, 8.0f, 12.8f, 8.0f);
                g.DrawLine(pen, 4.2f, 5.2f, 4.2f, 10.8f);
                g.DrawLine(pen, 11.8f, 5.2f, 11.8f, 10.8f);
                break;

                case "walk":
                // Twin mountain peaks for hiking / walking
                g.DrawLines(pen, new[] { new PointF(2.5f, 11.5f), new PointF(6.2f, 5.0f), new PointF(9.5f, 11.5f) });
                g.DrawLines(pen, new[] { new PointF(7.8f, 11.5f), new PointF(10.5f, 6.8f), new PointF(13.5f, 11.5f) });
                break;

                case "mtb":
                // Mountain ridge peak above off-road bike wheels
                g.DrawLines(pen, new[] { new PointF(3.5f, 7.2f), new PointF(8.0f, 3.0f), new PointF(12.5f, 7.2f) });
                g.DrawEllipse(pen, 2.2f, 8.6f, 4.0f, 4.0f);
                g.DrawEllipse(pen, 9.8f, 8.6f, 4.0f, 4.0f);
                g.DrawLine(pen, 4.2f, 10.6f, 11.8f, 10.6f);
                break;

                case "rest":
                // Crescent / pause bars for recovery
                g.DrawLine(pen, 6.0f, 4.8f, 6.0f, 11.2f);
                g.DrawLine(pen, 10.0f, 4.8f, 10.0f, 11.2f);
                break;

                default:
                // Star / spark dot
                g.FillEllipse(Brushes.White, 5.5f, 5.5f, 5.0f, 5.0f);
                break;
            }

            return bmp;
        }

        /// <summary>
        /// Updates the Plan and Done distance unit labels in the editor based on Sport and Imperial/Metric mode.
        /// </summary>
        private void UpdateEditorUnitLabels() {
            bool isSwim = (cmbSport.SelectedItem?.ToString() ?? "").Contains("Swim", StringComparison.OrdinalIgnoreCase);
            string unit = isSwim ? (isMetric ? "m" : "yd") : (isMetric ? "km" : "mi");
            lblPlanDist.Text = $"Plan ({unit}):";
            lblDoneDist.Text = $"Done ({unit}):";
            numPlanDist.DecimalPlaces = isSwim ? 0 : 2;
            numDoneDist.DecimalPlaces = isSwim ? 0 : 2;
        }
        /// <summary>
        /// Loads the clicked workout card into the bottom editor controls.
        /// </summary>
        /// <param name="entry">The PlannedWorkoutEntry to edit.</param>
        private void LoadEntryIntoEditor(PlannedWorkoutEntry entry) {
            isInitializing = true;
            try {
                // Normalize legacy saved sport names ("Running", "Cycling", "Swimming") to current Activity labels
                string normalizedActivity = NormalizeActivityLabel(entry.Sport);
                int sportIdx = cmbSport.Items.IndexOf(normalizedActivity);
                cmbSport.SelectedIndex = sportIdx >= 0 ? sportIdx : 0;

                selectedEntry = entry;
                cmbDayOfWeek.SelectedIndex = (7 + (entry.Date.DayOfWeek - DayOfWeek.Monday)) % 7;
                cmbSport.SelectedIndex = sportIdx >= 0 ? sportIdx : 0;
                UpdateEditorUnitLabels();

                int typeIdx = cmbWorkoutType.Items.IndexOf(entry.WorkoutType);
                cmbWorkoutType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                txtFocus.Text = entry.Title;

                numPlanDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(entry.Sport, entry.PlannedDistanceMiles, isMetric), numPlanDist.Minimum, numPlanDist.Maximum);
                TimeSpan pTime = TimeSpan.FromSeconds(Math.Max(0, entry.PlannedDurationSeconds));
                numPlanHours.Value = Math.Clamp((int)pTime.TotalHours, 0, 100);
                numPlanMins.Value = Math.Clamp(pTime.Minutes, 0, 59);
                numPlanSecs.Value = Math.Clamp(pTime.Seconds, 0, 59);

                numDoneDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(entry.Sport, entry.CompletedDistanceMiles, isMetric), numDoneDist.Minimum, numDoneDist.Maximum);
                TimeSpan dTime = TimeSpan.FromSeconds(Math.Max(0, entry.CompletedDurationSeconds));
                numDoneHours.Value = Math.Clamp((int)dTime.TotalHours, 0, 100);
                numDoneMins.Value = Math.Clamp(dTime.Minutes, 0, 59);
                numDoneSecs.Value = Math.Clamp(dTime.Seconds, 0, 59);

                int statusIdx = cmbStatus.Items.IndexOf(entry.Status);
                cmbStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;
                btnUpdateSession.Enabled = true;
                btnRemoveSession.Enabled = true;
                RefreshBoard();
            }
            finally { isInitializing = false; }
        }

        /// <summary>
        /// Maps legacy full sport names (Running, Cycling, Swimming) to concise Activity labels.
        /// </summary>
        /// <param name="sport">The stored sport or activity label.</param>
        /// <returns>The normalized Activity dropdown label.</returns>
        private static string NormalizeActivityLabel(string sport) => sport switch {
            "Running" => "Run",
            "Cycling" => "Bike",
            "Swimming" => "Swim",
            _ => sport
        };

        /// <summary>
        /// Adds a new scheduled workout card to the selected day of the active week.
        /// </summary>
        private void AddNewSession() {
            string sport = cmbSport.SelectedItem?.ToString() ?? "Running";
            DateTime targetDate = currentWeekMonday.AddDays(cmbDayOfWeek.SelectedIndex);
            double planSec = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            double doneSec = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            double doneMiles = WeeklyPlanManager.DisplayToMiles(sport, numDoneDist.Value, isMetric);

            var entry = new PlannedWorkoutEntry {
                Date = targetDate,
                Sport = sport,
                WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy",
                Title = txtFocus.Text.Trim(),
                PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numPlanDist.Value, isMetric),
                PlannedDurationSeconds = planSec,
                CompletedDistanceMiles = doneMiles,
                CompletedDurationSeconds = doneSec,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Planned",
                IsManualCompletionOverride = doneMiles > 0 || doneSec > 0
            };

            planEntries.Add(entry);
            if(!entry.IsManualCompletionOverride)
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);

            ClearEditor(targetDate.DayOfWeek);
            RefreshBoard();
            MarkDirty();
        }

        /// <summary>
        /// Updates the currently selected workout card with the values in the bottom editor.
        /// </summary>
        private void UpdateSelectedSession() {
            if(selectedEntry == null)
                return;
            string sport = cmbSport.SelectedItem?.ToString() ?? "Running";
            selectedEntry.Date = currentWeekMonday.AddDays(cmbDayOfWeek.SelectedIndex);
            selectedEntry.Sport = sport;
            selectedEntry.WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy";
            selectedEntry.Title = txtFocus.Text.Trim();
            selectedEntry.PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numPlanDist.Value, isMetric);
            selectedEntry.PlannedDurationSeconds = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            selectedEntry.CompletedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numDoneDist.Value, isMetric);
            selectedEntry.CompletedDurationSeconds = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            selectedEntry.Status = cmbStatus.SelectedItem?.ToString() ?? "Planned";
            selectedEntry.IsManualCompletionOverride = true;

            ClearEditor(selectedEntry.Date.DayOfWeek);
            RefreshBoard();
            MarkDirty();
        }

        /// <summary>
        /// Removes the currently selected workout card from the weekly plan.
        /// </summary>
        private void RemoveSelectedSession() {
            if(selectedEntry == null)
                return;
            planEntries.Remove(selectedEntry);
            ClearEditor(DayOfWeek.Monday);
            RefreshBoard();
            MarkDirty();
        }

        /// <summary>
        /// Resets the session editor fields and selects the specified day of the week.
        /// </summary>
        /// <param name="dayOfWeek">The DayOfWeek to preselect in the Day dropdown.</param>
        private void ClearEditor(DayOfWeek dayOfWeek) {
            // Clear any active card selection
            selectedEntry = null;

            // Safely reset dropdown selections only when items exist
            if(cmbDayOfWeek.Items.Count > 0)
                cmbDayOfWeek.SelectedIndex = (7 + (dayOfWeek - DayOfWeek.Monday)) % 7;
            if(cmbSport.Items.Count > 0)
                cmbSport.SelectedIndex = 0;
            if(cmbWorkoutType.Items.Count > 0)
                cmbWorkoutType.SelectedIndex = 0;

            // Refresh distance labels and reset planned/completed values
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

            // Disable selection-dependent action buttons
            btnUpdateSession.Enabled = false;
            btnRemoveSession.Enabled = false;
        }

        /// <summary>
        /// Persists all weekly plan entries to weekly_plan.json.
        /// </summary>
        private void SavePlan() {
            if(selectedEntry != null)
                UpdateSelectedSession();
            WeeklyPlanManager.Save(planEntries);
            ClearDirty();
        }

        /// <summary>Marks the dialog as having unsaved changes.</summary>
        private void MarkDirty() { if(!isInitializing) hasUnsavedChanges = true; }

        /// <summary>Clears the unsaved changes flag.</summary>
        private void ClearDirty() => hasUnsavedChanges = false;

        /// <summary>
        /// Applies theme-appropriate button styling (native light controls in Standard Windows Light Mode).
        /// </summary>
        /// <param name="btn">The Button control to style.</param>
        /// <param name="width">The desired width in pixels.</param>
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
