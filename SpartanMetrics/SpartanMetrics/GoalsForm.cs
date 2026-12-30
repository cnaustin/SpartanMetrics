// ============================================================================
// File:        GoalsForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/30/2026
// Description: Dedicated Weekly and Annual Goals dialog with week/year calendar
//              selectors, GDI+ sport progress bars, and single-line readouts.
// ============================================================================
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {
    /// <summary>
    /// Dedicated dialog for managing weekly and annual sport volume goals.
    /// </summary>
    internal sealed class GoalsForm : Form {
        private const double YardsPerMile = 1760.0, MetersPerMile = 1609.344, MilesToKm = 1.609344;
        private static readonly string[] AllDisciplines = { "Run", "Bike", "Swim", "Walk", "Hike" };
        private readonly WorkoutDataStore dataStore;
        private readonly WorkoutList allWorkouts;
        private readonly ThemePalette palette;
        private DateTime selectedWeekDate;
        private int selectedYear;
        private readonly bool isMetric;
        private bool hasUnsavedChanges, isInitializing, isSyncingGoals;
        private readonly TableLayoutPanel weeklyGrid = new(), annualGrid = new();
        private readonly TableLayoutPanel removeCol = new() { ColumnCount = 1, CellBorderStyle = TableLayoutPanelCellBorderStyle.None };
        private readonly GoalCardPanel grpWeekly = new(), grpAnnual = new();
        private readonly DateTimePicker dtpWeek = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy", Width = 112 };
        private readonly NumericUpDown numYear = new() { Minimum = 2000, Maximum = 2099, Width = 68 };
        private readonly ComboBox cmbAddDisc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 158 };
        private readonly Button btnAddDisc = new(), btnSave = new(), btnCancel = new(), btnClose = new();
        private readonly ToolTip goalToolTip = new() { AutoPopDelay = 8000, InitialDelay = 250, ReshowDelay = 100 };
        private readonly HashSet<string> activeDisc = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, NumericUpDown> numWeekly = new(), numAnnual = new();
        private readonly Dictionary<string, SportProgressBar> prgWeekly = new(), prgAnnual = new();
        private readonly Dictionary<string, Label> lblWeekly = new(), lblAnnual = new();

        /// <summary>
        /// Initializes a new instance of <see cref="GoalsForm"/>.
        /// </summary>
        /// <summary>
        /// Gets or sets an optional callback invoked to filter the Main Dashboard to the selected week.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<DateTime, DateTime>? OnSyncDashboardWeek {
            get; set;
        }

        /// <summary>
        /// Executes the <c>GoalsForm</c> operation.
        /// </summary>
        /// <param name="store">The store parameter.</param>
        /// <param name="workouts">The workouts parameter.</param>
        /// <param name="activePalette">The activePalette parameter.</param>
        /// <param name="selectedRefDate">The selectedRefDate parameter.</param>
        /// <param name="useMetric">The useMetric parameter.</param>
        /// <param name="windowIcon">The windowIcon parameter.</param>
        /// <returns>The resulting value.</returns>
        public GoalsForm(WorkoutDataStore store, WorkoutList workouts, ThemePalette activePalette, DateTime? selectedRefDate = null, bool useMetric = false, Icon? windowIcon = null) {
            if(windowIcon != null)
                Icon = windowIcon;

            dataStore = store;
            allWorkouts = workouts;
            palette = activePalette;
            isMetric = useMetric;
            selectedWeekDate = (selectedRefDate ?? DateTime.Today).Date;
            selectedYear = selectedWeekDate.Year;
            Text = "Weekly & Annual Goals";
            KeyPreview = true;
            KeyDown += (s, e) => { if(e.Control && e.KeyCode == Keys.S) { if(btnSave.Enabled) SaveChanges(); e.Handled = true; } else if(e.KeyCode == Keys.Escape) { Close(); e.Handled = true; } };
            ClientSize = new Size(1310, 395);
            MinimumSize = new Size(1280, 420);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            InitControls();
            BuildLayout();
            FormHelpDialog.ApplyToForm(this);
            LoadValues();
        }

        /// <summary>
        /// Initializes spinners, GDI+ progress bars, and single-line labels.
        /// </summary>
        private void InitControls() {
            bool dark = palette.FormBg.GetBrightness() < 0.45f;
            Color trk = dark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240), brd = dark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(203, 213, 225);

            foreach(string d in AllDisciplines) {
                bool swim = d == "Swim";
                int dec = swim ? 0 : 1;
                Color acc = GetSportColor(d);
                var wN = new NumericUpDown { Minimum = 0, Maximum = swim ? 200000 : 2000, DecimalPlaces = dec, Increment = swim ? 500 : 5, Width = 80, Anchor = AnchorStyles.Left };
                var aN = new NumericUpDown { Minimum = 0, Maximum = swim ? 5000000 : 50000, DecimalPlaces = 0, Increment = swim ? 5000 : 100, Width = 80, Anchor = AnchorStyles.Left };
                wN.ValueChanged += (s, e) => { if(!isInitializing && !isSyncingGoals) { isSyncingGoals = true; aN.Value = Math.Clamp(Math.Round(wN.Value * 52m, 0), aN.Minimum, aN.Maximum); isSyncingGoals = false; } RefreshBars(); MarkDirty(); };
                aN.ValueChanged += (s, e) => { if(!isInitializing && !isSyncingGoals) { isSyncingGoals = true; wN.Value = Math.Clamp(Math.Round(aN.Value / 52m, dec), wN.Minimum, wN.Maximum); isSyncingGoals = false; } RefreshBars(); MarkDirty(); };
                wN.KeyUp += (s, e) => { if(!isInitializing) MarkDirty(); };
                aN.KeyUp += (s, e) => { if(!isInitializing) MarkDirty(); };
                numWeekly[d] = wN;
                numAnnual[d] = aN;
                prgWeekly[d] = new SportProgressBar { Height = 20, Width = 165, FillColor = acc, TrackColor = trk, BorderColor = brd, Anchor = AnchorStyles.Left };
                prgAnnual[d] = new SportProgressBar { Height = 20, Width = 136, FillColor = acc, TrackColor = trk, BorderColor = brd, Anchor = AnchorStyles.Left };
                lblWeekly[d] = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 4, 0) };
                lblAnnual[d] = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 4, 0) };
            }
        }

        /// <summary>
        /// Builds header banner, unclipped Add Goal bar, Weekly/Annual panels with date pickers, and footer.
        /// </summary>
        private void BuildLayout() {
            var (wkStart, _) = DashboardLogic.CalculateDatePresetRange("This Week", selectedWeekDate, allWorkouts, new DateTime(1990, 1, 1), new DateTime(2099, 12, 31));
            bool dark = palette.FormBg.GetBrightness() < 0.45f;
            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(14, 12, 14, 12) };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            var banner = new Panel { Dock = DockStyle.Fill, BackColor = dark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249) };
            banner.Controls.Add(new Label { Text = "Weekly && Annual Training Goals", Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = palette.TextFg, AutoSize = true, Location = new Point(12, 6) });
            banner.Controls.Add(new Label { Text = "Auto-syncs Weekly × 52  •  Select any week or year below to inspect historical progress", Font = new Font("Segoe UI", 8.75f), ForeColor = dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(71, 85, 105), AutoSize = true, Location = new Point(13, 30) });
            Color cardBrd = dark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(203, 213, 225);
            var barCard = new GoalCardPanel { CardTitle = "Add Activity Goal", BadgeText = "Walk • Hike • Run • Bike • Swim", HeaderStart = Color.FromArgb(51, 65, 85), HeaderEnd = Color.FromArgb(71, 85, 105), Dock = DockStyle.Fill, BackColor = palette.FormBg, CardFill = dark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(238, 242, 255), BorderColor = dark ? Color.FromArgb(79, 70, 229) : Color.FromArgb(165, 180, 252), Margin = new Padding(0, 6, 102, 8), Padding = new Padding(14, 41, 12, 8) };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.Transparent };
            cmbAddDisc.Margin = new Padding(0, 2, 0, 0);
            btnAddDisc.Click += (s, e) => { if(cmbAddDisc.SelectedItem is string d) { activeDisc.Add(d); RebuildRows(); RefreshBars(); MarkDirty(); } };
            bar.Controls.AddRange(new Control[] { new Label { Text = "Add Goal:", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = palette.TextFg, AutoSize = true, Padding = new Padding(0, 6, 6, 0) }, cmbAddDisc, btnAddDisc, new Label { Text = "Select an unlisted activity to track weekly and annual targets.", Font = new Font("Segoe UI", 8.5f, FontStyle.Italic), ForeColor = dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139), AutoSize = true, Padding = new Padding(12, 7, 0, 0) } });
            barCard.Controls.Add(bar);
            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0) };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57f));
            grpWeekly.CardTitle = $"Weekly Goals  •  Week of {wkStart:MM/dd/yyyy}";
            grpWeekly.BadgeText = "Mon – Sun";
            grpWeekly.Dock = DockStyle.Fill;
            grpWeekly.BackColor = palette.FormBg;
            grpWeekly.CardFill = palette.CardBg;
            grpWeekly.BorderColor = cardBrd;
            grpWeekly.HeaderStart = Color.FromArgb(5, 150, 105);
            grpWeekly.HeaderEnd = Color.FromArgb(13, 148, 136);
            grpWeekly.Padding = new Padding(12, 40, 12, 10);
            grpWeekly.Margin = new Padding(0, 0, 8, 0);
            grpAnnual.CardTitle = $"Annual Goals  •  {selectedYear} Season";
            grpAnnual.BadgeText = "52-Wk Sync";
            grpAnnual.Dock = DockStyle.Fill;
            grpAnnual.BackColor = palette.FormBg;
            grpAnnual.CardFill = palette.CardBg;
            grpAnnual.BorderColor = cardBrd;
            grpAnnual.HeaderStart = Color.FromArgb(29, 78, 216);
            grpAnnual.HeaderEnd = Color.FromArgb(67, 56, 202);
            grpAnnual.Padding = new Padding(12, 40, 12, 10);
            grpAnnual.Margin = new Padding(6, 0, 6, 0);
            dtpWeek.Value = wkStart;
            dtpWeek.Font = new Font("Segoe UI", 9f);
            dtpWeek.ValueChanged += (s, e) => { selectedWeekDate = dtpWeek.Value.Date; var (ws, _) = DashboardLogic.CalculateDatePresetRange("This Week", selectedWeekDate, allWorkouts, new DateTime(1990, 1, 1), new DateTime(2099, 12, 31)); grpWeekly.CardTitle = $"Weekly Goals  •  Week of {ws:MM/dd/yyyy}"; RefreshBars(); };
            numYear.Value = selectedYear;
            numYear.Font = new Font("Segoe UI", 9f);
            numYear.ValueChanged += (s, e) => { selectedYear = (int)numYear.Value; grpAnnual.CardTitle = $"Annual Goals  •  {selectedYear} Season"; RefreshBars(); };
            var wHeader = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false, BackColor = dark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249), Padding = new Padding(8, 2, 8, 2), Margin = new Padding(0, 0, 0, 4), Font = new Font("Segoe UI", 9f) };
            var btnToday = new Button { Text = "Today", Width = 62, Height = 24, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(8, 2, 0, 0), BackColor = dark ? Color.FromArgb(51, 65, 85) : Color.White, ForeColor = palette.TextFg };
            btnToday.FlatAppearance.BorderColor = dark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(203, 213, 225);
            btnToday.Click += (s, e) => { dtpWeek.Value = DateTime.Today; };
            var btnSyncDash = new Button { Text = "Sync Dashboard", Width = 106, Height = 24, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(6, 2, 0, 0), BackColor = dark ? Color.FromArgb(30, 58, 138) : Color.FromArgb(239, 246, 255), ForeColor = dark ? Color.FromArgb(147, 197, 253) : Color.FromArgb(29, 78, 216) };
            btnSyncDash.FlatAppearance.BorderColor = dark ? Color.FromArgb(59, 130, 246) : Color.FromArgb(147, 197, 253);
            btnSyncDash.Click += (s, e) => { var (ws, we) = DashboardLogic.CalculateDatePresetRange("This Week", selectedWeekDate, allWorkouts, new DateTime(1990, 1, 1), new DateTime(2099, 12, 31)); OnSyncDashboardWeek?.Invoke(ws, we); };
            wHeader.Controls.AddRange(new Control[] { new Label { Text = "Select Week:", AutoSize = true, Padding = new Padding(0, 5, 6, 0) }, dtpWeek, btnToday, btnSyncDash });
            var aHeader = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false, BackColor = dark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249), Padding = new Padding(8, 2, 8, 2), Margin = new Padding(0, 0, 0, 4), Font = new Font("Segoe UI", 9f) };
            aHeader.Controls.AddRange(new Control[] { new Label { Text = "Select Year:", AutoSize = true, Padding = new Padding(0, 5, 6, 0) }, numYear });
            ConfigGrid(weeklyGrid, false);
            ConfigGrid(annualGrid, false);
            grpWeekly.Controls.Add(weeklyGrid);
            grpWeekly.Controls.Add(wHeader);
            grpAnnual.Controls.Add(annualGrid);
            grpAnnual.Controls.Add(aHeader);
            removeCol.Dock = DockStyle.Top;
            removeCol.Padding = new Padding(6, 70, 0, 0);
            removeCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            split.Controls.Add(grpWeekly, 0, 0);
            split.Controls.Add(grpAnnual, 1, 0);
            split.Controls.Add(removeCol, 2, 0);
            var bot = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 102, 8) };
            StyleBtn(btnClose, "Close", 92);
            btnClose.Click += (s, e) => Close();
            StyleBtn(btnCancel, "Cancel", 92);
            btnCancel.Click += (s, e) => { hasUnsavedChanges = false; DialogResult = DialogResult.Cancel; Close(); };
            StyleBtn(btnSave, "Save", 92);
            btnSave.Enabled = false;
            btnSave.Click += (s, e) => SaveChanges();
            bot.Controls.AddRange(new Control[] { btnClose, btnCancel, btnSave, FormHelpDialog.CreateHelpButton(this, palette, "Weekly & Annual Goals — Guide & Examples", "HOW TO USE WEEKLY & ANNUAL TRAINING GOALS", "1. SEPARATE WEEKLY & ANNUAL PANELS\r\n• The Weekly panel (left) tracks Monday–Sunday volume and the Annual panel (right) tracks calendar-year volume with sport-colored progress bars.\r\n• Use Select Week or Select Year inside each panel header to inspect any past or upcoming week or year.\r\n\r\n2. ADDING & REMOVING ACTIVITIES (RUN, BIKE, SWIM, WALK, HIKE)\r\n• Pick any unlisted activity in Add Goal and click + Add Goal to add it to both panels (the window auto-sizes to fit).\r\n• Click Remove on any row to clear that activity and return it to the Add Goal list.\r\n\r\n3. 52-WEEK AUTO-SYNC, COMPLETION BADGES & SAVING\r\n• Weekly & Annual targets auto-sync (× 52); Annual rows show • On Pace or • Behind vs. elapsed season days, and 100%+ goals earn a gold/emerald ★ badge.\r\n• Click Save to persist targets and your active sport list, or Cancel to discard unsaved edits without prompting.\r\n\r\n4. EXAMPLES\r\n• 100-Mile Ultra Build: Set Weekly Run = 55.0 mi -> Annual Run auto-syncs to 2,860 mi; switch Select Week to review past build weeks.\r\n• Multi-Sport & Recovery: Add Walk (15.0 mi/wk) and Hike (10.0 mi/wk) alongside Run, Bike, and Swim to track all five activities.") });
            FormClosing += (s, e) => { if(hasUnsavedChanges) { var r = MessageBox.Show(this, "Save changes before closing?", "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question); if(r == DialogResult.Cancel) e.Cancel = true; else if(r == DialogResult.Yes) SaveChanges(); } };
            main.Controls.Add(banner, 0, 0);
            main.Controls.Add(barCard, 0, 1);
            main.Controls.Add(split, 0, 2);
            main.Controls.Add(bot, 0, 3);
            Controls.Add(main);
        }

        /// <summary>
        /// Configures column widths for the Weekly or Annual goal grid.
        /// </summary>
        /// <param name="g">The target <see cref="TableLayoutPanel"/>.</param>
        /// <param name="hasRm">True to reserve a trailing remove column.</param>
        private static void ConfigGrid(TableLayoutPanel g, bool hasRm) {
            g.Dock = DockStyle.Top;
            g.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            g.Font = new Font("Segoe UI", 9.25f);
            g.ColumnCount = hasRm ? 5 : 4;
            g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
            g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144));
            g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248));

            if(hasRm)
                g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
        }

        /// <summary>
        /// Loads persisted goals into spinners and activates non-zero sports.
        /// </summary>
        private void LoadValues() {
            isInitializing = true;
            double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile;
            numWeekly["Run"].Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyMileageGoal * df, 1), 0, 1000);
            numAnnual["Run"].Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualMileageGoal * df, 0), 0, 50000);
            numWeekly["Bike"].Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyBikeGoal * df, 1), 0, 2000);
            numAnnual["Bike"].Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualBikeGoal * df, 0), 0, 50000);
            numWeekly["Swim"].Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklySwimGoal * sf), 0, 200000);
            numAnnual["Swim"].Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualSwimGoal * sf), 0, 5000000);
            numWeekly["Walk"].Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyWalkGoal * df, 1), 0, 1000);
            numAnnual["Walk"].Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualWalkGoal * df, 0), 0, 50000);
            numWeekly["Hike"].Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyHikeGoal * df, 1), 0, 1000);
            numAnnual["Hike"].Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualHikeGoal * df, 0), 0, 50000);
            activeDisc.Clear();

            if(dataStore.ActiveGoalDisciplines != null)

                foreach(string d in dataStore.ActiveGoalDisciplines)

                    if(AllDisciplines.Contains(d, StringComparer.OrdinalIgnoreCase))
                        activeDisc.Add(d);

            foreach(string d in AllDisciplines)

                if(numWeekly[d].Value > 0 || numAnnual[d].Value > 0)
                    activeDisc.Add(d);

            if(activeDisc.Count == 0)
                activeDisc.Add("Run");

            RebuildRows();
            RefreshBars();
            isInitializing = false;
            hasUnsavedChanges = false;
            btnSave.Enabled = false;
        }

        /// <summary>
        /// Rebuilds active sport rows inside the Weekly and Annual panels.
        /// </summary>
        private void RebuildRows() {
            weeklyGrid.SuspendLayout();
            annualGrid.SuspendLayout();
            removeCol.SuspendLayout();
            weeklyGrid.Controls.Clear();
            weeklyGrid.RowStyles.Clear();
            annualGrid.Controls.Clear();
            annualGrid.RowStyles.Clear();
            removeCol.Controls.Clear();
            removeCol.RowStyles.Clear();
            string[] ord = AllDisciplines.Where(activeDisc.Contains).ToArray();
            weeklyGrid.RowCount = annualGrid.RowCount = removeCol.RowCount = Math.Max(1, ord.Length);
            int gridH = Math.Max(40, ord.Length * 39 + 2);
            weeklyGrid.Height = annualGrid.Height = gridH;
            removeCol.Height = gridH + 70;
            string du = isMetric ? "km" : "mi", su = isMetric ? "m" : "yd";

            for(int r = 0; r < ord.Length; r++) {
                string d = ord[r], u = d == "Swim" ? su : du;
                Color acc = GetSportColor(d);
                weeklyGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
                annualGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
                removeCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 39f));
                weeklyGrid.Controls.Add(new Label { Text = $"● {d} ({u}):", ForeColor = acc, Font = new Font("Segoe UI", 9.25f, FontStyle.Bold), AutoSize = true, Anchor = AnchorStyles.Left }, 0, r);
                weeklyGrid.Controls.Add(numWeekly[d], 1, r);
                weeklyGrid.Controls.Add(prgWeekly[d], 2, r);
                weeklyGrid.Controls.Add(lblWeekly[d], 3, r);
                annualGrid.Controls.Add(new Label { Text = $"● {d} ({u}):", ForeColor = acc, Font = new Font("Segoe UI", 9.25f, FontStyle.Bold), AutoSize = true, Anchor = AnchorStyles.Left }, 0, r);
                annualGrid.Controls.Add(numAnnual[d], 1, r);
                annualGrid.Controls.Add(prgAnnual[d], 2, r);
                annualGrid.Controls.Add(lblAnnual[d], 3, r);
                var rm = new Button { Anchor = AnchorStyles.None, Margin = new Padding(0) };
                StyleRemoveBtn(rm);
                rm.Click += (s, e) => { activeDisc.Remove(d); numWeekly[d].Value = numAnnual[d].Value = 0; RebuildRows(); MarkDirty(); };
                removeCol.Controls.Add(rm, 0, r);
            }

            string[] avail = AllDisciplines.Where(x => !activeDisc.Contains(x)).ToArray();
            cmbAddDisc.Items.Clear();

            cmbAddDisc.Items.AddRange(avail);

            if(avail.Length > 0) {
                cmbAddDisc.Enabled = btnAddDisc.Enabled = true;
                cmbAddDisc.SelectedIndex = 0;
            }
            else
                cmbAddDisc.Enabled = btnAddDisc.Enabled = false;

            cmbAddDisc.Items.Add("All activities added");
            cmbAddDisc.SelectedIndex = 0;
            cmbAddDisc.Enabled = btnAddDisc.Enabled = false;
            StyleAddBtn();
            int requiredClientHeight = 330 + ord.Length * 38;
            MinimumSize = new Size(1060, 220);
            ClientSize = new Size(ClientSize.Width, requiredClientHeight);
            weeklyGrid.ResumeLayout();
            annualGrid.ResumeLayout();
            removeCol.ResumeLayout();
            FormHelpDialog.ApplyToForm(this);
        }

        /// <summary>
        /// Refreshes all GDI+ progress bars, completion labels, pacing badges, and hover tooltips.
        /// </summary>
        private void RefreshBars() {
            double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile;
            string du = isMetric ? "km" : "mi", su = isMetric ? "m" : "yd";
            ;
            int streak = ComputeWeeklyGoalStreak(df, sf);
            grpWeekly.BadgeText = streak > 0 ? $"🔥 {streak}-Wk Streak" : "Mon – Sun";
            grpWeekly.Invalidate();
            DateTime yearRef = new(selectedYear, selectedYear == DateTime.Today.Year ? DateTime.Today.Month : 12, selectedYear == DateTime.Today.Year ? DateTime.Today.Day : 31);
            double daysInYr = DateTime.IsLeapYear(selectedYear) ? 366.0 : 365.0;
            double expectedPct = selectedYear < DateTime.Today.Year ? 100.0 : (selectedYear > DateTime.Today.Year ? 0.0 : (DateTime.Today.DayOfYear / daysInYr) * 100.0);

            foreach(string d in activeDisc) {
                bool sw = d == "Swim";
                double f = sw ? sf : df;
                string u = sw ? su : du;
                var pw = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, d, (double)numWeekly[d].Value / f, (double)numAnnual[d].Value / f, selectedWeekDate);
                var pa = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, d, (double)numWeekly[d].Value / f, (double)numAnnual[d].Value / f, yearRef);
                bool wDone = numWeekly[d].Value > 0 && pw.WeeklyPercent >= 100.0;
                bool aDone = numAnnual[d].Value > 0 && pa.AnnualPercent >= 100.0;
                string paceTag = numAnnual[d].Value > 0 ? (aDone ? " ★" : (pa.AnnualPercent >= expectedPct ? " • On Pace" : " • Behind")) : "";
                prgWeekly[d].FillColor = wDone ? Color.FromArgb(217, 119, 6) : GetSportColor(d);
                prgAnnual[d].FillColor = aDone ? Color.FromArgb(217, 119, 6) : GetSportColor(d);
                prgWeekly[d].Value = (int)Math.Clamp(pw.WeeklyPercent, 0, 100);
                prgAnnual[d].Value = (int)Math.Clamp(pa.AnnualPercent, 0, 100);
                ApplyGoalHighlight(lblWeekly[d], wDone);
                ApplyGoalHighlight(lblAnnual[d], aDone);
                lblWeekly[d].Text = sw ? (numWeekly[d].Value > 0 ? $"{pw.CurrentWeekMiles * sf:N0} / {numWeekly[d].Value:N0} {u} ({pw.WeeklyPercent:F0}%)" + (wDone ? " ★" : "") : $"{pw.CurrentWeekMiles * sf:N0} {u}") : (numWeekly[d].Value > 0 ? $"{pw.CurrentWeekMiles * df:F1} / {numWeekly[d].Value:F1} {u} ({pw.WeeklyPercent:F0}%)" + (wDone ? " ★" : "") : $"{pw.CurrentWeekMiles * df:F1} {u}");
                lblAnnual[d].Text = sw ? (numAnnual[d].Value > 0 ? $"{pa.CurrentYearMiles * sf:N0} / {numAnnual[d].Value:N0} {u} ({pa.AnnualPercent:F0}%){paceTag}" : $"{pa.CurrentYearMiles * sf:N0} {u}") : (numAnnual[d].Value > 0 ? $"{pa.CurrentYearMiles * df:F0} / {numAnnual[d].Value:F0} {u} ({pa.AnnualPercent:F0}%){paceTag}" : $"{pa.CurrentYearMiles * df:F0} {u}");
                double loggedAnn = pa.CurrentYearMiles * f, goalAnn = (double)numAnnual[d].Value;
                double rem = Math.Max(0, goalAnn - loggedAnn);
                double wksLeft = selectedYear < DateTime.Today.Year ? 0 : (selectedYear > DateTime.Today.Year ? 52.0 : Math.Max(1.0 / 7.0, (new DateTime(selectedYear, 12, 31) - DateTime.Today).TotalDays / 7.0));
                string tip = goalAnn <= 0 ? $"{d}: No annual target set ({loggedAnn:N0} {u} logged)."
                : aDone ? $"{d}: 100%+ complete! Exceeded annual goal by {loggedAnn - goalAnn:N0} {u}."
                : wksLeft <= 0 ? $"{d}: Season ended {rem:N0} {u} short of {goalAnn:N0} {u}."
                : $"{d}: {rem:N0} {u} remaining • Need {(rem / wksLeft):N1} {u}/wk over {wksLeft:F1} wks left in {selectedYear} (Season elapsed: {expectedPct:F0}%).";
                goalToolTip.SetToolTip(lblAnnual[d], tip);
                goalToolTip.SetToolTip(prgAnnual[d], tip);
            }
        }

        /// <summary>
        /// Applies gold/emerald badge styling to completion labels at 100%+.
        /// </summary>
        /// <param name="lbl">The completion label to style.</param>
        /// <param name="isComplete">True when goal completion is 100% or higher.</param>
        private void ApplyGoalHighlight(Label lbl, bool isComplete) {
            bool dark = palette.FormBg.GetBrightness() < 0.45f;

            if(isComplete) {
                lbl.BackColor = dark ? Color.FromArgb(46, 56, 36) : Color.FromArgb(254, 243, 199);
                lbl.ForeColor = dark ? Color.FromArgb(252, 211, 77) : Color.FromArgb(4, 120, 87);
                lbl.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
                lbl.Padding = new Padding(6, 2, 6, 2);
            }
            else {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = palette.TextFg;
                lbl.Font = new Font("Segoe UI", 9.25f, FontStyle.Regular);
                lbl.Padding = new Padding(6, 0, 4, 0);
            }
        }

        /// <summary>
        /// Counts consecutive weeks up to 52 weeks back where at least one active weekly goal reached 100%.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="sf">Swim unit conversion factor.</param>
        /// <returns>The consecutive weekly goal streak count.</returns>
        private int ComputeWeeklyGoalStreak(double df, double sf) {
            var targets = activeDisc.Where(d => numWeekly[d].Value > 0).Select(d => (d, (double)numWeekly[d].Value / (d == "Swim" ? sf : df))).ToList();

            if(targets.Count == 0)
                return 0;

            int streak = 0;

            for(int w = 0; w < 52; w++) {
                DateTime probe = selectedWeekDate.AddDays(-7 * w);
                bool hitAny = targets.Any(t => DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, t.d, t.Item2, 0, probe).WeeklyPercent >= 100.0);

                if(hitAny)
                    streak++;
                else if(w > 0)
                    break;
            }

            return streak;
        }

        /// <summary>
        /// Marks the form as having unsaved changes and enables the Save button.
        /// </summary>
        private void MarkDirty() {
            if(!isInitializing) {
                hasUnsavedChanges = true;
                btnSave.Enabled = true;
            }
        }

        /// <summary>
        /// Persists all active Weekly and Annual discipline targets and active sport selections to disk.
        /// </summary>
        private void SaveChanges() {
            double df = isMetric ? MilesToKm : 1.0, sf = isMetric ? MetersPerMile : YardsPerMile;
            dataStore.WeeklyMileageGoal = activeDisc.Contains("Run") ? (double)numWeekly["Run"].Value / df : 0;
            dataStore.AnnualMileageGoal = activeDisc.Contains("Run") ? (double)numAnnual["Run"].Value / df : 0;
            dataStore.WeeklyBikeGoal = activeDisc.Contains("Bike") ? (double)numWeekly["Bike"].Value / df : 0;
            dataStore.AnnualBikeGoal = activeDisc.Contains("Bike") ? (double)numAnnual["Bike"].Value / df : 0;
            dataStore.WeeklySwimGoal = activeDisc.Contains("Swim") ? (double)numWeekly["Swim"].Value / sf : 0;
            dataStore.AnnualSwimGoal = activeDisc.Contains("Swim") ? (double)numAnnual["Swim"].Value / sf : 0;
            dataStore.WeeklyWalkGoal = activeDisc.Contains("Walk") ? (double)numWeekly["Walk"].Value / df : 0;
            dataStore.AnnualWalkGoal = activeDisc.Contains("Walk") ? (double)numAnnual["Walk"].Value / df : 0;
            dataStore.WeeklyHikeGoal = activeDisc.Contains("Hike") ? (double)numWeekly["Hike"].Value / df : 0;
            dataStore.AnnualHikeGoal = activeDisc.Contains("Hike") ? (double)numAnnual["Hike"].Value / df : 0;
            dataStore.ActiveGoalDisciplines = AllDisciplines.Where(activeDisc.Contains).ToList();
            WorkoutHelper.Save(dataStore);
            hasUnsavedChanges = false;
            btnSave.Enabled = false;
        }

        /// <summary>
        /// Applies high-contrast styling to the + Add Goal button based on enabled state.
        /// </summary>
        private void StyleAddBtn() {
            btnAddDisc.Text = "+ Add Goal";
            btnAddDisc.Width = 104;
            btnAddDisc.Height = 25;
            btnAddDisc.FlatStyle = FlatStyle.Flat;
            btnAddDisc.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            btnAddDisc.Margin = new Padding(6, 1, 0, 0);
            btnAddDisc.BackColor = btnAddDisc.Enabled ? Color.FromArgb(29, 78, 216) : Color.FromArgb(226, 232, 240);
            btnAddDisc.ForeColor = btnAddDisc.Enabled ? Color.White : Color.FromArgb(100, 116, 139);
        }

        /// <summary>
        /// Returns the theme accent color associated with a specific endurance sport.
        /// </summary>
        /// <param name="s">The sport name.</param>
        /// <returns>The sport accent <see cref="Color"/>.</returns>
        private static Color GetSportColor(string s) => s.ToLowerInvariant() switch { "run" => Color.FromArgb(22, 163, 74), "bike" => Color.FromArgb(234, 88, 12), "swim" => Color.FromArgb(2, 132, 199), "walk" => Color.FromArgb(13, 148, 136), "hike" => Color.FromArgb(217, 119, 6), _ => Color.FromArgb(37, 99, 235) };

        /// <summary>
        /// Styles the Remove button as a clean subtle rose pill in Light and Dark modes.
        /// </summary>
        /// <param name="b">The remove button to style.</param>
        private void StyleRemoveBtn(Button b) {
            bool dark = palette.FormBg.GetBrightness() < 0.45f;
            b.Text = "✕ Remove";
            b.Width = 82;
            b.Height = 26;
            b.FlatStyle = FlatStyle.Flat;
            b.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.BackColor = dark ? Color.FromArgb(69, 26, 36) : Color.FromArgb(254, 242, 242);
            b.ForeColor = dark ? Color.FromArgb(252, 165, 165) : Color.FromArgb(185, 28, 28);
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = dark ? Color.FromArgb(153, 27, 27) : Color.FromArgb(254, 202, 202);
        }

        /// <summary>
        /// Executes the <c>StyleBtn</c> operation.
        /// </summary>
        /// <param name="b">The b parameter.</param>
        /// <param name="t">The t parameter.</param>
        /// <param name="w">The w parameter.</param>
        private void StyleBtn(Button b, string t, int w) {
            b.Text = t;
            b.Width = w;
            b.Height = 30;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = palette.SecondaryAccent;
            b.ForeColor = Color.White;
        }
    }
}

