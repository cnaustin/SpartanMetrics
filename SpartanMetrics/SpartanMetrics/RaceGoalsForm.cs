// ============================================================================
// File:        RaceGoalsForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 22, 2026
// Description: Modal dialog providing multi-sport target race countdowns
//              (with Swim/Bike/Run leg inputs for Triathlon, Fixed Time
//              discipline + fixed duration inputs, row editing, and delete
//              confirmation), a blank-by-default discipline-specific pace
//              calculator, and customizable Run, Bike, and Swim (yards) goals.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Interactive dialog for managing multi-sport target race countdowns, calculating discipline-specific
    /// race paces and splits, and tracking customizable weekly and annual Run, Bike, and Swim mileage goals.
    /// </summary>
    internal sealed class RaceGoalsForm : Form {

        /// <summary>
        /// Conversion factor from miles to yards (1,760 yards = 1 mile).
        /// </summary>
        private const double YardsPerMile = 1760.0;

        /// <summary>
        /// Conversion factor from miles to meters (1,609.344 meters = 1 mile).
        /// </summary>
        private const double MetersPerMile = 1609.344;

        /// <summary>
        /// Conversion factor from miles to kilometers (1.609344 km = 1 mile).
        /// </summary>
        private const double MilesToKm = 1.609344;

        /// <summary>
        /// Win32 DateTimePicker message used to retrieve the underlying month calendar handle.
        /// </summary>
        private const int DtmGetMonthCal = 0x1008;

        /// <summary>
        /// Win32 MonthCalendar message used to set the first day of the week (0 = Monday).
        /// </summary>
        private const int McmSetFirstDayOfWeek = 0x100C;

        /// <summary>
        /// Sends a Win32 window message to a native control handle.
        /// </summary>
        /// <param name="hWnd">Target control window handle.</param>
        /// <param name="msg">Message identifier.</param>
        /// <param name="wParam">First message parameter.</param>
        /// <param name="lParam">Second message parameter.</param>
        /// <returns>The result of message processing.</returns>
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        /// <summary>
        /// Gets or executes <c>SendMessage</c>.
        /// </summary>
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Disables visual theme overrides on the native popup MonthCalendar so <see cref="McmSetFirstDayOfWeek"/>
        /// renders Monday as the first column on Windows 10 and Windows 11.
        /// </summary>
        /// <param name="hwnd">The native MonthCalendar window handle.</param>
        /// <param name="pszSubAppName">Sub-application name (pass empty string to use classic layout).</param>
        /// <param name="pszSubIdList">Sub-ID list (pass empty string).</param>
        /// <returns>Zero if successful; otherwise an HRESULT error code.</returns>
        [DllImport("uxtheme.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        /// <summary>
        /// Gets or executes <c>SetWindowTheme</c>.
        /// </summary>
        private static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);

        private readonly WorkoutDataStore dataStore;
        private readonly WorkoutList allWorkouts;
        private readonly ThemePalette palette;
        private readonly DateTime referenceDate;
        private readonly bool isMetric;

        private TargetRaceEntry? editingRace;
        private bool hasUnsavedChanges;
        private bool isInitializing;

        private readonly TableLayoutPanel goalsGrid = new();
        private readonly ComboBox cmbAddGoalDiscipline = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 105 };
        private readonly Button btnAddGoalDiscipline = new();
        private readonly HashSet<string> activeGoalDisciplines = new(StringComparer.OrdinalIgnoreCase);

        private readonly NumericUpDown numWeeklyRunGoal = new() { Minimum = 0, Maximum = 1000, DecimalPlaces = 1, Increment = 5, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWeeklyRun = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWeeklyRunStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) };
        private readonly NumericUpDown numAnnualRunGoal = new() { Minimum = 0, Maximum = 50000, DecimalPlaces = 0, Increment = 100, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgAnnualRun = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblAnnualRunStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };

        private readonly NumericUpDown numWeeklyBikeGoal = new() { Minimum = 0, Maximum = 2000, DecimalPlaces = 1, Increment = 10, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWeeklyBike = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWeeklyBikeStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) };
        private readonly NumericUpDown numAnnualBikeGoal = new() { Minimum = 0, Maximum = 50000, DecimalPlaces = 0, Increment = 250, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgAnnualBike = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblAnnualBikeStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };

        private readonly NumericUpDown numWeeklySwimYards = new() { Minimum = 0, Maximum = 200000, DecimalPlaces = 0, Increment = 500, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgWeeklySwim = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblWeeklySwimStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 12, 0) };
        private readonly NumericUpDown numAnnualSwimYards = new() { Minimum = 0, Maximum = 5000000, DecimalPlaces = 0, Increment = 5000, Width = 80, Anchor = AnchorStyles.Left };
        private readonly ProgressBar prgAnnualSwim = new() { Height = 20, Width = 180, Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Left };
        private readonly Label lblAnnualSwimStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(6, 0, 6, 0) };

        private readonly DataGridView dgvRaces = new();
        private readonly CheckBox chkShowPastRaces = new() { Text = "Show Past Races", AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(0, 2, 0, 4) };
        private readonly TextBox txtRaceName = new() { Width = 220, PlaceholderText = "e.g., Oceanside 70.3" };
        private readonly ComboBox cmbRaceSport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135 };
        private readonly Label lblFixedDiscipline = new() { Text = "Event Type:", AutoSize = true, Padding = new Padding(10, 6, 4, 0), Visible = false };
        private readonly ComboBox cmbFixedTimeDiscipline = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Visible = false };
        private readonly DateTimePicker dtpRaceDate = new() {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "MM/dd/yyyy",
            Width = 115
        };

        private readonly Button btnAddRace = new();
        private readonly Button btnUpdateRace = new();
        private readonly Button btnClearRace = new();
        private readonly Button btnRemoveRace = new();
        private readonly Button btnSave = new();
        private readonly Button btnClose = new();
        private readonly Button btnCalculatePaces = new();

        private readonly Label lblSingleMiles = new() { Text = "Total Miles:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) };
        private readonly NumericUpDown numRaceMiles = new() { Minimum = 0.1m, Maximum = 1000m, DecimalPlaces = 2, Value = 26.22m, Width = 80 };
        private readonly Label lblSwimMiles = new() { Text = "Swim (mi):", AutoSize = true, Padding = new Padding(0, 6, 2, 0), Visible = false };
        private readonly NumericUpDown numSwimMiles = new() { Minimum = 0m, Maximum = 100m, DecimalPlaces = 2, Value = 1.20m, Width = 60, Visible = false };
        private readonly Label lblBikeMiles = new() { Text = "Bike (mi):", AutoSize = true, Padding = new Padding(4, 6, 2, 0), Visible = false };
        private readonly NumericUpDown numBikeMiles = new() { Minimum = 0m, Maximum = 1000m, DecimalPlaces = 2, Value = 56.00m, Width = 66, Visible = false };
        private readonly Label lblRunMiles = new() { Text = "Run (mi):", AutoSize = true, Padding = new Padding(4, 6, 2, 0), Visible = false };
        private readonly NumericUpDown numRunMiles = new() { Minimum = 0m, Maximum = 500m, DecimalPlaces = 2, Value = 13.10m, Width = 62, Visible = false };

        private readonly Label lblGoalTime = new() { Text = "Goal (H:M:S):", AutoSize = true, Padding = new Padding(6, 6, 2, 0) };
        private readonly NumericUpDown numGoalHours = new() { Minimum = 0, Maximum = 200, Value = 6, Width = 48 };
        private readonly NumericUpDown numGoalMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 48 };
        private readonly NumericUpDown numGoalSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 48 };

        private readonly ComboBox cmbCalcPreset = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly NumericUpDown numCalcMiles = new() { Minimum = 0m, Maximum = 1000m, DecimalPlaces = 2, Value = 0m, Width = 85 };

        private readonly Label lblCalcSingleDist = new() { Text = "Distance (mi):", AutoSize = true, Padding = new Padding(10, 6, 4, 0) };


        private readonly Label lblCalcSwim = new() { Text = "Swim (mi):", AutoSize = true, Padding = new Padding(8, 6, 2, 0), Visible = false };


        private readonly NumericUpDown numCalcSwimMiles = new() { Minimum = 0m, Maximum = 100m, DecimalPlaces = 2, Value = 0m, Width = 62, Visible = false };


        private readonly Label lblCalcBike = new() { Text = "Bike (mi):", AutoSize = true, Padding = new Padding(6, 6, 2, 0), Visible = false };


        private readonly NumericUpDown numCalcBikeMiles = new() { Minimum = 0m, Maximum = 1000m, DecimalPlaces = 2, Value = 0m, Width = 68, Visible = false };

        private readonly Label lblCalcRun = new() { Text = "Run (mi):", AutoSize = true, Padding = new Padding(6, 6, 2, 0), Visible = false };


        private readonly NumericUpDown numCalcRunMiles = new() { Minimum = 0m, Maximum = 500m, DecimalPlaces = 2, Value = 0m, Width = 64, Visible = false };

        private readonly NumericUpDown numCalcHours = new() { Minimum = 0, Maximum = 200, Value = 0, Width = 56 };
        private readonly NumericUpDown numCalcMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 56 };
        private readonly NumericUpDown numCalcSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 56 };
        private readonly Label lblCalcResult = new() { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };

        /// <summary>
        /// Initializes a new instance of the <see cref="RaceGoalsForm"/> dialog.
        /// </summary>
        /// <param name="store">The persisted <see cref="WorkoutDataStore"/> containing goals and target races.</param>
        /// <param name="workouts">All loaded workouts used to compute current weekly and annual mileage progress.</param>
        /// <param name="activePalette">The active <see cref="ThemePalette"/> used to style the dialog.</param>
        /// <param name="selectedReferenceDate">The anchor date from the active dashboard filter used for weekly mileage progress.</param>
        /// <param name="useMetricUnits"><see langword="true"/> to display and edit distances in Metric (km / m); <see langword="false"/> for Imperial (mi / yd).</param>
        public RaceGoalsForm(
            WorkoutDataStore store,
            WorkoutList workouts,
            ThemePalette activePalette,
            DateTime? selectedReferenceDate = null,
            bool useMetricUnits = false) {
            dataStore = store;
            allWorkouts = workouts;
            palette = activePalette;
            referenceDate = (selectedReferenceDate ?? DateTime.Today).Date;
            isMetric = useMetricUnits;

            Text = "Upcoming Races";
            Size = new Size(1310, 440);
            MinimumSize = new Size(1240, 380);
            ShowIcon = true;
            this.Icon = CreateRaceWindowIcon();
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            ConfigureMondayCalendar(dtpRaceDate);
            BuildLayout();
            LoadInitialValues();
        }

        /// <summary>
        /// Replaces a <see cref="DateTimePicker"/>'s default Sunday-first popup with a native
        /// <see cref="MonthCalendar"/> configured with <see cref="Day.Monday"/> as the first column.
        /// </summary>
        /// <param name="picker">The <see cref="DateTimePicker"/> control to configure.</param>
        internal static void ConfigureMondayCalendar(DateTimePicker picker) {
            var calendar = new MonthCalendar {
                FirstDayOfWeek = Day.Monday,
                MaxSelectionCount = 1,
                ShowToday = true,
                ShowTodayCircle = true
            };

            var host = new ToolStripControlHost(calendar) {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = true
            };

            var popup = new ToolStripDropDown {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = true
            };
            popup.Items.Add(host);

            bool suppressReopen = false;
            popup.Closed += (s, e) => {
                suppressReopen = true;
                if(picker.IsHandleCreated)
                    picker.BeginInvoke(new Action(() => suppressReopen = false));
            };

            calendar.DateSelected += (s, e) => {
                DateTime chosen = e.Start.Date;
                if(chosen >= picker.MinDate && chosen <= picker.MaxDate)
                    picker.Value = chosen;
                popup.Close();
            };

            picker.DropDown += (s, e) => {
                if(!picker.IsHandleCreated)
                    return;

                // Immediately close the built-in Sunday-first popup window
                SendMessage(picker.Handle, 0x100D /* DTM_CLOSEMONTHCAL */, IntPtr.Zero, IntPtr.Zero);

                if(suppressReopen)
                    return;

                calendar.MinDate = picker.MinDate;
                calendar.MaxDate = picker.MaxDate;
                calendar.SetDate(picker.Value.Date);
                popup.Show(picker, new Point(0, picker.Height));
            };
        }

        /// <summary>
        /// Builds and aligns the Mileage Goals (Run, Bike, Swim in yards), Upcoming Target Races,
        /// Pace Calculator (with the Paces button), and Save/Close sections.
        /// </summary>
                [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        /// <summary>
        /// Configures the native window title bar appearance to match the active theme when the handle is created.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> containing the event data.</param>
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            int d = palette.UseDarkTitleBar ? 1 : 0;
            DwmSetWindowAttribute(Handle, 20, ref d, 4);
        }

        /// <summary>
        /// Renders a 32x32 gold trophy and checkered racing flag icon for the dialog title bar.
        /// </summary>
        /// <returns>A 32x32 <see cref="Icon"/> depicting a championship trophy and checkered flag.</returns>
        private static Icon CreateRaceWindowIcon() {
            using var bmp = new Bitmap(32, 32);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.FromArgb(165, 24, 38));
            g.FillRoundedRectangle(bg, new Rectangle(1, 1, 30, 30), new Size(6, 6));
            using var gold = new SolidBrush(Color.FromArgb(255, 215, 0));
            g.FillPolygon(gold, new[] { new Point(6, 7), new Point(18, 7), new Point(15, 18), new Point(9, 18) });
            g.FillRectangle(gold, 11, 18, 2, 5);
            g.FillRectangle(gold, 7, 23, 10, 3);
            for(int row = 0; row < 3; row++)
                for(int col = 0; col < 3; col++) {
                    using var sq = new SolidBrush((row + col) % 2 == 0 ? Color.White : Color.Black);
                    g.FillRectangle(sq, 19 + col * 3, 7 + row * 3, 3, 3);
                }
            return Icon.FromHandle(bmp.GetHicon());
        }
        private void BuildLayout() {
            var mainPanel = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(14)
            };
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 158));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            var (weekStart, _) = DashboardLogic.CalculateDatePresetRange(
                "This Week",
                referenceDate,
                allWorkouts,
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            // 1. Weekly & Annual Mileage Goals Section (Customizable Run, Bike, Swim rows)
            var grpGoals = new GroupBox {
                Text = $"Weekly && Annual Goals (All Unique — Week of {weekStart:MM/dd/yyyy})",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(14, 8, 14, 8)
            };

            var goalsToolbar = new FlowLayoutPanel {
                Dock = DockStyle.Top,
                Height = 34,
                WrapContents = false,
                Padding = new Padding(0, 2, 0, 2)
            };
            goalsToolbar.Controls.Add(new Label { Text = "Add Goal Row:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            goalsToolbar.Controls.Add(cmbAddGoalDiscipline);
            btnAddGoalDiscipline.Text = "Add Goal";
            StyleActionButton(btnAddGoalDiscipline, 86);
            btnAddGoalDiscipline.Click += (s, e) => AddSelectedGoalDiscipline();
            goalsToolbar.Controls.Add(btnAddGoalDiscipline);

            goalsGrid.Dock = DockStyle.Fill;
            goalsGrid.ColumnCount = 9;
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 188));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 188));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            goalsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));

            grpGoals.Controls.Add(goalsGrid);
            grpGoals.Controls.Add(goalsToolbar);

            numWeeklyRunGoal.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };
            numAnnualRunGoal.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };
            numWeeklyBikeGoal.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };
            numAnnualBikeGoal.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };
            numWeeklySwimYards.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };
            numAnnualSwimYards.ValueChanged += (s, e) => { RefreshGoalBars(); MarkDirty(); };

            // 2. Target Race Countdown Section
            var grpRaces = new GroupBox {
                Text = "Upcoming Races",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(12)
            };

            cmbRaceSport.Items.AddRange(new object[] {
                "Running",
                "Triathlon",
                "Cycling",
                "Swimming",
                "Trail/Ultra",
                "Fixed Time",
                "Multi-Sport"
            });
            cmbRaceSport.SelectedIndex = 0;
            cmbRaceSport.SelectedIndexChanged += (s, e) => {
                ToggleSportSpecificInputs();
                if(editingRace != null)
                    MarkDirty();
            };

            cmbFixedTimeDiscipline.Items.AddRange(new object[] {
                "Run",
                "Bike",
                "Mountain Bike",
                "Swim",
                "Trail Run",
                "Walk/Hike"
            });
            cmbFixedTimeDiscipline.SelectedIndex = 0;
            cmbFixedTimeDiscipline.SelectedIndexChanged += (s, e) => { if(editingRace != null) MarkDirty(); };

            txtRaceName.TextChanged += (s, e) => {
                if(!isInitializing && (editingRace != null || !string.IsNullOrWhiteSpace(txtRaceName.Text)))
                    MarkDirty();
            };

            txtRaceName.Leave += (s, e) => {
                string lower = txtRaceName.Text.ToLowerInvariant();
                if(lower.Contains("70.3") || lower.Contains("half ironman")) {
                    if(IsTriathlonSelected()) {
                        numSwimMiles.Value = 1.20m;
                        numBikeMiles.Value = 56.00m;
                        numRunMiles.Value = 13.10m;
                    }
                    else {
                        numRaceMiles.Value = 70.30m;
                    }

                    if(editingRace == null) {
                        numGoalHours.Value = 6;
                        numGoalMins.Value = 0;
                        numGoalSecs.Value = 0;
                    }
                }
                else if(IsTriathlonSelected() && (lower.Contains("140.6") || lower.Contains("ironman"))) {
                    numSwimMiles.Value = 2.40m;
                    numBikeMiles.Value = 112.00m;
                    numRunMiles.Value = 26.20m;
                }
            };

            dtpRaceDate.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numRaceMiles.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numSwimMiles.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numBikeMiles.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numRunMiles.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numGoalHours.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numGoalMins.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };
            numGoalSecs.ValueChanged += (s, e) => { if(editingRace != null) MarkDirty(); };

            var inputRows = new TableLayoutPanel {
                Dock = DockStyle.Top,
                Height = 80,
                ColumnCount = 1,
                RowCount = 2
            };
            inputRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            inputRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

            var row1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 2, 0, 2) };
            row1.Controls.Add(new Label { Text = "Race Name:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            row1.Controls.Add(txtRaceName);
            row1.Controls.Add(new Label { Text = "Sport:", AutoSize = true, Padding = new Padding(12, 6, 4, 0) });
            row1.Controls.Add(cmbRaceSport);
            row1.Controls.Add(lblFixedDiscipline);
            row1.Controls.Add(cmbFixedTimeDiscipline);
            row1.Controls.Add(new Label { Text = "Race Date:", AutoSize = true, Padding = new Padding(12, 6, 4, 0) });
            row1.Controls.Add(dtpRaceDate);

            var row2 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 2, 0, 2) };
            btnAddRace.Text = "Add Race";
            StyleActionButton(btnAddRace, 86);
            btnAddRace.Click += (s, e) => TryAddPendingRace(showWarningIfEmpty: true);

            btnUpdateRace.Text = "Update Selected";
            StyleActionButton(btnUpdateRace, 114);
            btnUpdateRace.Enabled = false;
            btnUpdateRace.Click += (s, e) => UpdateSelectedRace();

            btnClearRace.Text = "Clear";
            StyleActionButton(btnClearRace, 58);
            btnClearRace.Click += (s, e) => ClearRaceEditor();

            btnRemoveRace.Text = "Remove Selected";
            StyleActionButton(btnRemoveRace, 118);
            btnRemoveRace.Click += BtnRemoveRace_Click;

            row2.Controls.Add(lblSingleMiles);
            row2.Controls.Add(numRaceMiles);
            row2.Controls.Add(lblSwimMiles);
            row2.Controls.Add(numSwimMiles);
            row2.Controls.Add(lblBikeMiles);
            row2.Controls.Add(numBikeMiles);
            row2.Controls.Add(lblRunMiles);
            row2.Controls.Add(numRunMiles);
            row2.Controls.Add(lblGoalTime);
            row2.Controls.Add(numGoalHours);
            row2.Controls.Add(numGoalMins);
            row2.Controls.Add(numGoalSecs);
            row2.Controls.Add(new Label { Text = " ", AutoSize = true, Width = 6 });
            row2.Controls.Add(btnAddRace);
            row2.Controls.Add(btnUpdateRace);
            row2.Controls.Add(btnClearRace);
            row2.Controls.Add(btnRemoveRace);

            inputRows.Controls.Add(row1, 0, 0);
            inputRows.Controls.Add(row2, 0, 1);

            dgvRaces.Dock = DockStyle.Fill;
            dgvRaces.ReadOnly = true;
            dgvRaces.AllowUserToAddRows = false;
            dgvRaces.RowHeadersVisible = false;
            dgvRaces.MultiSelect = false;
            dgvRaces.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRaces.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRaces.BackgroundColor = palette.FormBg;
            dgvRaces.DefaultCellStyle.BackColor = palette.CardBg;
            dgvRaces.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvRaces.DefaultCellStyle.SelectionBackColor = palette.UseDarkTitleBar ? Color.FromArgb(55, 65, 85) : Color.FromArgb(254, 243, 199);
            dgvRaces.DefaultCellStyle.SelectionForeColor = palette.UseDarkTitleBar ? Color.White : Color.FromArgb(30, 30, 35);
            dgvRaces.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvRaces.ColumnHeadersDefaultCellStyle.ForeColor = palette.HeaderBg.GetBrightness() > 0.6f
            ? System.Drawing.Color.FromArgb(24, 24, 24)
            : System.Drawing.Color.White;
            dgvRaces.EnableHeadersVisualStyles = false;
            dgvRaces.SelectionChanged += (s, e) => {
                if(editingRace != null)
                    LoadSelectedRaceIntoEditor();
            };
            
            
            chkShowPastRaces.CheckedChanged += (s, e) => RefreshRacesGrid();
                        var raceBanner = new Panel { Dock = DockStyle.Top, Height = 46, Margin = new Padding(0, 0, 0, 6) };
            raceBanner.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(raceBanner.ClientRectangle, Color.FromArgb(165, 24, 38), Color.FromArgb(217, 119, 6), 10f);
                e.Graphics.FillRectangle(grad, raceBanner.ClientRectangle);
                using var goldPen = new Pen(Color.FromArgb(255, 215, 0), 1.8f);
                e.Graphics.DrawRectangle(goldPen, 1, 1, raceBanner.Width - 3, raceBanner.Height - 3);
                using var cup = new SolidBrush(Color.FromArgb(255, 215, 0));
                e.Graphics.FillPolygon(cup, new[] { new Point(14, 10), new Point(28, 10), new Point(25, 23), new Point(17, 23) });
                e.Graphics.DrawArc(goldPen, 11, 11, 5, 8, 90, 180);
                e.Graphics.DrawArc(goldPen, 26, 11, 5, 8, 270, 180);
                e.Graphics.FillRectangle(cup, 20, 23, 2, 6);
                e.Graphics.FillRectangle(cup, 15, 29, 12, 3);
                for(int row = 0; row < 3; row++)
                    for(int col = 0; col < 4; col++) {
                        using var sq = new SolidBrush((row + col) % 2 == 0 ? Color.White : Color.Black);
                        e.Graphics.FillRectangle(sq, 32 + col * 4, 10 + row * 4, 4, 4);
                    }
                var next = dataStore.TargetRaces.Where(x => x.RaceDate.Date >= DateTime.Today).OrderBy(x => x.RaceDate).FirstOrDefault();
                string headline = next != null
                    ? $"NEXT RACE: {next.Name}  •  {(next.RaceDate.Date - DateTime.Today).Days} DAYS TO GO ({next.RaceDate:MM/dd/yyyy})"
                    : "TARGET RACE COUNTDOWN & CHAMPIONSHIP SCHEDULE";
                using var titleFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
                using var goldBrush = new SolidBrush(Color.FromArgb(255, 230, 100));
                e.Graphics.DrawString(headline, titleFont, goldBrush, 56, 13);
            };
            dgvRaces.RowTemplate.Height = 30;
            dgvRaces.ColumnHeadersHeight = 32;
            dgvRaces.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
            dgvRaces.CellFormatting += (s, e) => {
                if(e.RowIndex >= 0 && dgvRaces.Columns[e.ColumnIndex].Name == "Countdown" && e.Value is string txt) {
                    e.CellStyle!.Font = new Font(dgvRaces.Font, FontStyle.Bold);
                    if(txt.Contains("RACE DAY") || (int.TryParse(txt.Split(' ')[0], out int d) && d <= 14))
                        e.CellStyle.ForeColor = Color.FromArgb(218, 54, 51);
                    else if(int.TryParse(txt.Split(' ')[0], out int d2) && d2 <= 45)
                        e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                    else
                        e.CellStyle.ForeColor = Color.FromArgb(46, 160, 67);
                }
            };
            grpRaces.Controls.Add(dgvRaces);
            grpRaces.Controls.Add(chkShowPastRaces);
            grpRaces.Controls.Add(raceBanner);
            

            // 3. Interactive Multi-Sport Pace Calculator Section (Blank until Paces button is clicked)
            var grpCalc = new GroupBox {
                Text = "Multi-Sport Race Pace, Speed && Split Calculator",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(12)
            };

            string u = isMetric ? "km" : "mi";
            double f = isMetric ? MilesToKm : 1.0;

            cmbCalcPreset.Items.AddRange(new object[] {
                "Run",
                "Bike",
                "Swim",
                "Triathlon",
                "Fixed Time",
                $"Sprint Triathlon ({16.00 * f:F2} {u})",
                $"Olympic Triathlon ({31.94 * f:F2} {u})",
                $"Half Ironman 70.3 ({70.30 * f:F2} {u})",
                $"Full Ironman 140.6 ({140.60 * f:F2} {u})",
                $"5K Run ({3.11 * f:F2} {u})",
                $"10K Run ({6.21 * f:F2} {u})",
                $"Half Marathon ({13.11 * f:F2} {u})",
                $"Marathon ({26.22 * f:F2} {u})",
                $"50K Ultra ({31.07 * f:F2} {u})",
                $"50 Mile Ultra ({50.00 * f:F2} {u})",
                $"100K Ultra ({62.14 * f:F2} {u})",
                $"100 Mile Ultra ({100.00 * f:F2} {u})",
                $"Spartathlon ({152.86 * f:F2} {u})",
                $"Metric Century Ride ({62.14 * f:F2} {u})",
                $"Century Ride ({100.00 * f:F2} {u})",
                "Open Water Swim"
            });
            cmbCalcPreset.SelectedIndex = 0;
            cmbCalcPreset.SelectedIndexChanged += (s, e) => {
                int idx = cmbCalcPreset.SelectedIndex;
                bool isTriPreset = idx == 3 || (idx >= 5 && idx <= 8);
                decimal factor = isMetric ? (decimal)MilesToKm : 1.0m;

                lblCalcSingleDist.Visible = !isTriPreset;
                numCalcMiles.Visible = !isTriPreset;
                lblCalcSwim.Visible = isTriPreset;
                numCalcSwimMiles.Visible = isTriPreset;
                lblCalcBike.Visible = isTriPreset;
                numCalcBikeMiles.Visible = isTriPreset;
                lblCalcRun.Visible = isTriPreset;
                numCalcRunMiles.Visible = isTriPreset;

                if(isTriPreset) {
                    (decimal swimMi, decimal bikeMi, decimal runMi) = idx switch {
                        5 => (0.47m, 12.43m, 3.10m),
                        6 => (0.93m, 24.85m, 6.16m),
                        7 => (1.20m, 56.00m, 13.10m),
                        8 => (2.40m, 112.00m, 26.20m),
                        _ => (0m, 0m, 0m)
                    };
                    numCalcSwimMiles.Value = Math.Round(swimMi * factor, 2);
                    numCalcBikeMiles.Value = Math.Round(bikeMi * factor, 2);
                    numCalcRunMiles.Value = Math.Round(runMi * factor, 2);
                }
                else {
                    decimal baseMiles = idx switch {
                        0 or 1 or 2 or 4 => 0m,
                        9 => 3.11m,
                        10 => 6.21m,
                        11 => 13.11m,
                        12 => 26.22m,
                        13 => 31.07m,
                        14 => 50.00m,
                        15 => 62.14m,
                        16 => 100.00m,
                        17 => 152.86m,
                        18 => 62.14m,
                        19 => 100.00m,
                        20 => 3.11m,
                        _ => 0m
                    };
                    numCalcMiles.Value = Math.Round(baseMiles * factor, 2);
                }

                lblCalcResult.Text = string.Empty;
            };

            numCalcMiles.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcSwimMiles.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcBikeMiles.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcRunMiles.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcHours.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcMins.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;
            numCalcSecs.ValueChanged += (s, e) => lblCalcResult.Text = string.Empty;

            btnCalculatePaces.Text = "Paces";
            StyleActionButton(btnCalculatePaces, 84);
            btnCalculatePaces.Click += (s, e) => UpdatePaceCalculator();

            var calcTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false };
            calcTop.Controls.Add(new Label { Text = "Event Preset:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            calcTop.Controls.Add(cmbCalcPreset);
            calcTop.Controls.Add(lblCalcSingleDist);
            calcTop.Controls.Add(numCalcMiles);
            calcTop.Controls.Add(lblCalcSwim);
            calcTop.Controls.Add(numCalcSwimMiles);
            calcTop.Controls.Add(lblCalcBike);
            calcTop.Controls.Add(numCalcBikeMiles);
            calcTop.Controls.Add(lblCalcRun);
            calcTop.Controls.Add(numCalcRunMiles);
            calcTop.Controls.Add(new Label { Text = "Target Time (H : M : S):", AutoSize = true, Padding = new Padding(10, 6, 4, 0) });
            calcTop.Controls.Add(numCalcHours);
            calcTop.Controls.Add(numCalcMins);
            calcTop.Controls.Add(numCalcSecs);
            calcTop.Controls.Add(new Label { Text = " ", AutoSize = true, Width = 8 });
            calcTop.Controls.Add(btnCalculatePaces);

            lblCalcResult.Dock = DockStyle.Fill;
            lblCalcResult.Padding = new Padding(4, 8, 4, 0);
            lblCalcResult.Text = string.Empty;
            grpCalc.Controls.Add(lblCalcResult);
            grpCalc.Controls.Add(calcTop);

            // 4. Separate Save & Close Buttons
            var bottomBar = new FlowLayoutPanel {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 4, 0, 0)
            };
            btnClose.Text = "Close";
            StyleActionButton(btnClose, 96);
            btnClose.Click += (s, e) => Close();
            btnSave.Text = "Save";
            StyleActionButton(btnSave, 96);
            btnSave.Enabled = true;
            btnSave.Click += (s, e) => SaveAllChanges();
            bottomBar.Controls.Add(btnClose); bottomBar.Controls.Add(btnSave); bottomBar.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Upcoming Races — Guide & Examples", "HOW TO USE UPCOMING RACES & PACE TARGETS", "1. VIEWING UPCOMING RACES & COUNTDOWNS\r\n• Displays all active target races sorted chronologically with Days Out, Total Distance, Goal Time, Required Target Pace, and Recommended Taper Start.\r\n• Use Races -> Add a Race... to add new events or edit distances and goal times.\r\n\r\n2. MULTI-SPORT & PACING SPLITS\r\n• Select any race row to inspect leg-by-leg splits (Swim /100 yd, Bike mph, Run /mi) and taper countdown milestones.\r\n\r\n3. EXAMPLES\r\n• Marathon Taper Check: When Days Out reaches 14–21 days before a marathon (e.g., ATY Marathon, 26.20 mi, Goal 3:45:00 = 8:35 /mi), begin reducing weekly volume while keeping race-pace strides sharp.\r\n• 100-Mile Ultra Pacing: For a 100.00 mi goal under 22:00:00, Required Target Pace shows 13:12 /mi overall (including aid-station stops)."));
            FormClosing += (s, e) => {
                if(!hasUnsavedChanges)
                    return;
                DialogResult prompt = MessageBox.Show(
                this,
                "You have unsaved changes to your goals or target races. Save before closing?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
                if(prompt == DialogResult.Cancel) {
                    e.Cancel = true;
                }
                else if(prompt == DialogResult.Yes) {
                    SaveAllChanges();
                }
            };
            grpGoals.Visible = false; mainPanel.Controls.Add(grpGoals, 0, 0);
            mainPanel.Controls.Add(grpRaces, 0, 1);
            mainPanel.Controls.Add(grpCalc, 0, 2);
            mainPanel.Controls.Add(bottomBar, 0, 3);
            Controls.Add(mainPanel);
        }

        /// 
        /// Adds the discipline selected in the Add Goal dropdown back to the Weekly and Annual Goals table.
        /// 
        private void AddSelectedGoalDiscipline() {
            string? selected = cmbAddGoalDiscipline.SelectedItem?.ToString();
            if(string.IsNullOrEmpty(selected))
                return;
            activeGoalDisciplines.Add(selected);
            RebuildGoalRowsLayout();
            RefreshGoalBars();
            MarkDirty();
        }
        /// 
        /// Removes the specified discipline row from the Weekly and Annual Goals table and zeros its stored goals.
        /// 
        /// The discipline name (Run, Bike, or Swim) to remove.
        private void RemoveGoalDiscipline(string discipline) {
            activeGoalDisciplines.Remove(discipline);
            if(discipline == "Run") {
                numWeeklyRunGoal.Value = 0;
                numAnnualRunGoal.Value = 0;
            }
            else if(discipline == "Bike") {
                numWeeklyBikeGoal.Value = 0;
                numAnnualBikeGoal.Value = 0;
            }
            else if(discipline == "Swim") {
                numWeeklySwimYards.Value = 0;
                numAnnualSwimYards.Value = 0;
            }
            RebuildGoalRowsLayout();
            MarkDirty();
        }
        /// 
        /// Marks the form as having unsaved edits and enables the Save button.
        /// 
        private void MarkDirty() {
            if(isInitializing)
                return;
            hasUnsavedChanges = true;
            btnSave.Enabled = true;
        }
        /// 
        /// Clears the dirty flag and disables the Save button after changes are persisted.
        /// 
        private void ClearDirty() {
            hasUnsavedChanges = false;
            btnSave.Enabled = false;
        }
        /// 
        /// Determines whether Triathlon is currently selected in the race sport dropdown.
        /// 
        ///  if Triathlon is selected; otherwise, .
        private bool IsTriathlonSelected() =>
        string.Equals(cmbRaceSport.SelectedItem?.ToString(), "Triathlon", StringComparison.OrdinalIgnoreCase);
        /// 
        /// Determines whether Fixed Time is currently selected in the race sport dropdown.
        /// 
        ///  if Fixed Time is selected; otherwise, .
        private bool IsFixedTimeSelected() =>
        string.Equals(cmbRaceSport.SelectedItem?.ToString(), "Fixed Time", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Toggles visibility and unit labels between Triathlon Swim/Bike/Run leg inputs,
        /// Fixed Time discipline/duration inputs, and standard distance inputs.
        /// </summary>
        private void ToggleSportSpecificInputs() {
            bool isTri = IsTriathlonSelected();
            bool isFixed = IsFixedTimeSelected();

            lblFixedDiscipline.Visible = isFixed;
            cmbFixedTimeDiscipline.Visible = isFixed;
            lblSingleMiles.Text = isFixed
                ? (isMetric ? "Goal km:" : "Goal Miles:")
                : (isMetric ? "Total km:" : "Total Miles:");
            lblGoalTime.Text = isFixed ? "Fixed Time (H:M:S):" : "Goal (H:M:S):";

            lblSwimMiles.Text = isMetric ? "Swim (km):" : "Swim (mi):";
            lblBikeMiles.Text = isMetric ? "Bike (km):" : "Bike (mi):";
            lblRunMiles.Text = isMetric ? "Run (km):" : "Run (mi):";
            lblCalcSingleDist.Text = isMetric ? "Distance (km):" : "Distance (mi):";
            lblCalcSwim.Text = isMetric ? "Swim (km):" : "Swim (mi):";
            lblCalcBike.Text = isMetric ? "Bike (km):" : "Bike (mi):";
            lblCalcRun.Text = isMetric ? "Run (km):" : "Run (mi):";

            lblSingleMiles.Visible = !isTri;
            numRaceMiles.Visible = !isTri;
            lblSwimMiles.Visible = isTri;
            numSwimMiles.Visible = isTri;
            lblBikeMiles.Visible = isTri;
            numBikeMiles.Visible = isTri;
            lblRunMiles.Visible = isTri;
            numRunMiles.Visible = isTri;
        }

        /// <summary>
        /// Populates initial Run, Bike, and Swim (yards in Imperial, meters in Metric) goal values,
        /// target race rows, progress bars, and blank pace calculator state.
        /// </summary>
        private void LoadInitialValues() {
            isInitializing = true;
            try {
                double distFactor = isMetric ? MilesToKm : 1.0;
                double swimFactor = isMetric ? MetersPerMile : YardsPerMile;

                numWeeklyRunGoal.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyMileageGoal * distFactor, 1), 0, 1000);
                numAnnualRunGoal.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualMileageGoal * distFactor, 0), 0, 50000);
                numWeeklyBikeGoal.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklyBikeGoal * distFactor, 1), 0, 2000);
                numAnnualBikeGoal.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualBikeGoal * distFactor, 0), 0, 50000);
                numWeeklySwimYards.Value = (decimal)Math.Clamp(Math.Round(dataStore.WeeklySwimGoal * swimFactor), 0, 200000);
                numAnnualSwimYards.Value = (decimal)Math.Clamp(Math.Round(dataStore.AnnualSwimGoal * swimFactor), 0, 5000000);

                activeGoalDisciplines.Clear();
                if(numWeeklyRunGoal.Value > 0 || numAnnualRunGoal.Value > 0)
                    activeGoalDisciplines.Add("Run");
                if(numWeeklyBikeGoal.Value > 0 || numAnnualBikeGoal.Value > 0)
                    activeGoalDisciplines.Add("Bike");
                if(numWeeklySwimYards.Value > 0 || numAnnualSwimYards.Value > 0)
                    activeGoalDisciplines.Add("Swim");
                if(activeGoalDisciplines.Count == 0)
                    activeGoalDisciplines.Add("Run");

                RebuildGoalRowsLayout();
                dtpRaceDate.Value = DateTime.Today.AddDays(60);
                ToggleSportSpecificInputs();
                RefreshGoalBars();
                RefreshRacesGrid();
                dgvRaces.ClearSelection();
                lblCalcResult.Text = string.Empty;
            }
            finally {
                isInitializing = false;
                ClearDirty();
            }
        }

        /// <summary>
        /// Commits any pending race edits or additions along with updated Run, Bike, and Swim goals
        /// (converted back to canonical miles) to disk.
        /// </summary>
        private void SaveAllChanges() {
            double distFactor = isMetric ? MilesToKm : 1.0;
            double swimFactor = isMetric ? MetersPerMile : YardsPerMile;

            dataStore.WeeklyMileageGoal = activeGoalDisciplines.Contains("Run") ? (double)numWeeklyRunGoal.Value / distFactor : 0;
            dataStore.AnnualMileageGoal = activeGoalDisciplines.Contains("Run") ? (double)numAnnualRunGoal.Value / distFactor : 0;
            dataStore.WeeklyBikeGoal = activeGoalDisciplines.Contains("Bike") ? (double)numWeeklyBikeGoal.Value / distFactor : 0;
            dataStore.AnnualBikeGoal = activeGoalDisciplines.Contains("Bike") ? (double)numAnnualBikeGoal.Value / distFactor : 0;
            dataStore.WeeklySwimGoal = activeGoalDisciplines.Contains("Swim") ? (double)numWeeklySwimYards.Value / swimFactor : 0;
            dataStore.AnnualSwimGoal = activeGoalDisciplines.Contains("Swim") ? (double)numAnnualSwimYards.Value / swimFactor : 0;

            WorkoutHelper.Save(dataStore);
            ClearDirty();
        }

        /// <summary>
        /// Recalculates and updates the active Run, Bike, and Swim (yards in Imperial, meters in Metric)
        /// weekly and annual progress bars.
        /// </summary>
        private void RefreshGoalBars() {
            if(activeGoalDisciplines.Contains("Run"))
                UpdateMilesGoalRow("Run", (double)numWeeklyRunGoal.Value, (double)numAnnualRunGoal.Value, prgWeeklyRun, lblWeeklyRunStatus, prgAnnualRun, lblAnnualRunStatus);

            if(activeGoalDisciplines.Contains("Bike"))
                UpdateMilesGoalRow("Bike", (double)numWeeklyBikeGoal.Value, (double)numAnnualBikeGoal.Value, prgWeeklyBike, lblWeeklyBikeStatus, prgAnnualBike, lblAnnualBikeStatus);

            if(activeGoalDisciplines.Contains("Swim")) {
                double swimFactor = isMetric ? MetersPerMile : YardsPerMile;
                string swimUnit = isMetric ? "m" : "yd";

                double weeklyGoalMiles = (double)numWeeklySwimYards.Value / swimFactor;
                double annualGoalMiles = (double)numAnnualSwimYards.Value / swimFactor;
                MileageGoalProgress progress = DashboardLogic.CalculateSportMileageGoalProgress(
                    allWorkouts, "Swim", weeklyGoalMiles, annualGoalMiles, referenceDate);

                double currentWeekSwim = progress.CurrentWeekMiles * swimFactor;
                double currentYearSwim = progress.CurrentYearMiles * swimFactor;
                double targetWeekSwim = (double)numWeeklySwimYards.Value;
                double targetYearSwim = (double)numAnnualSwimYards.Value;

                prgWeeklySwim.Value = (int)Math.Clamp(progress.WeeklyPercent, 0, 100);
                lblWeeklySwimStatus.Text = targetWeekSwim > 0
                    ? $"{currentWeekSwim:N0} / {targetWeekSwim:N0} {swimUnit} ({progress.WeeklyPercent:F0}%)"
                    : $"{currentWeekSwim:N0} {swimUnit}";

                prgAnnualSwim.Value = (int)Math.Clamp(progress.AnnualPercent, 0, 100);
                lblAnnualSwimStatus.Text = targetYearSwim > 0
                    ? $"{currentYearSwim:N0} / {targetYearSwim:N0} {swimUnit} ({progress.AnnualPercent:F0}%)"
                    : $"{currentYearSwim:N0} {swimUnit}";
            }
        }

        /// <summary>
        /// Updates a Run or Bike discipline's weekly and annual progress bars in either miles or kilometers.
        /// </summary>
        private void UpdateMilesGoalRow(
            string discipline,
            double weeklyGoalDisplay,
            double annualGoalDisplay,
            ProgressBar prgWeek,
            Label lblWeek,
            ProgressBar prgYear,
            Label lblYear) {
            double distFactor = isMetric ? MilesToKm : 1.0;
            string unit = isMetric ? "km" : "mi";

            MileageGoalProgress progress = DashboardLogic.CalculateSportMileageGoalProgress(
                allWorkouts,
                discipline,
                weeklyGoalDisplay / distFactor,
                annualGoalDisplay / distFactor,
                referenceDate);

            double currentWeek = progress.CurrentWeekMiles * distFactor;
            double currentYear = progress.CurrentYearMiles * distFactor;

            prgWeek.Value = (int)Math.Clamp(progress.WeeklyPercent, 0, 100);
            lblWeek.Text = weeklyGoalDisplay > 0
                ? $"{currentWeek:F1} / {weeklyGoalDisplay:F1} {unit} ({progress.WeeklyPercent:F0}%)"
                : $"{currentWeek:F1} {unit}";

            prgYear.Value = (int)Math.Clamp(progress.AnnualPercent, 0, 100);
            lblYear.Text = annualGoalDisplay > 0
                ? $"{currentYear:F0} / {annualGoalDisplay:F0} {unit} ({progress.AnnualPercent:F0}%)"
                : $"{currentYear:F0} {unit}";
        }


        /// <summary>
        /// Rebuilds the active goal rows (<c>Run</c>, <c>Bike</c>, <c>Swim</c>) inside <see cref="goalsGrid"/>
        /// with uniform 36-pixel vertical spacing and updates <see cref="cmbAddGoalDiscipline"/> with any removed disciplines.
        /// </summary>
        private void RebuildGoalRowsLayout() {
            goalsGrid.SuspendLayout();
            goalsGrid.Controls.Clear();
            goalsGrid.RowStyles.Clear();

            string[] ordered = new[] { "Run", "Bike", "Swim" }
                .Where(d => activeGoalDisciplines.Contains(d))
                .ToArray();

            goalsGrid.Dock = DockStyle.Top;
            goalsGrid.RowCount = Math.Max(1, ordered.Length);
            goalsGrid.Height = Math.Max(36, ordered.Length * 36);

            for(int r = 0; r < ordered.Length; r++) {
                string disc = ordered[r];
                goalsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));

                var btnRemoveRow = new Button {
                    Text = "Remove",
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 4, 0, 4)
                };
                StyleActionButton(btnRemoveRow, 68);
                btnRemoveRow.Height = 26;
                string capturedDisc = disc;
                btnRemoveRow.Click += (s, e) => RemoveGoalDiscipline(capturedDisc);

                string distUnit = isMetric ? "km" : "mi";
                string swimUnit = isMetric ? "m" : "yd";

                if(disc == "Run") {
                    goalsGrid.Controls.Add(new Label { Text = $"Weekly Run ({distUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 0, r);
                    goalsGrid.Controls.Add(numWeeklyRunGoal, 1, r);
                    goalsGrid.Controls.Add(prgWeeklyRun, 2, r);
                    goalsGrid.Controls.Add(lblWeeklyRunStatus, 3, r);
                    goalsGrid.Controls.Add(new Label { Text = $"Annual Run ({distUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 4, r);
                    goalsGrid.Controls.Add(numAnnualRunGoal, 5, r);
                    goalsGrid.Controls.Add(prgAnnualRun, 6, r);
                    goalsGrid.Controls.Add(lblAnnualRunStatus, 7, r);
                    goalsGrid.Controls.Add(btnRemoveRow, 8, r);
                }
                else if(disc == "Bike") {
                    goalsGrid.Controls.Add(new Label { Text = $"Weekly Bike ({distUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 0, r);
                    goalsGrid.Controls.Add(numWeeklyBikeGoal, 1, r);
                    goalsGrid.Controls.Add(prgWeeklyBike, 2, r);
                    goalsGrid.Controls.Add(lblWeeklyBikeStatus, 3, r);
                    goalsGrid.Controls.Add(new Label { Text = $"Annual Bike ({distUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 4, r);
                    goalsGrid.Controls.Add(numAnnualBikeGoal, 5, r);
                    goalsGrid.Controls.Add(prgAnnualBike, 6, r);
                    goalsGrid.Controls.Add(lblAnnualBikeStatus, 7, r);
                    goalsGrid.Controls.Add(btnRemoveRow, 8, r);
                }
                else {
                    goalsGrid.Controls.Add(new Label { Text = $"Weekly Swim ({swimUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 0, r);
                    goalsGrid.Controls.Add(numWeeklySwimYards, 1, r);
                    goalsGrid.Controls.Add(prgWeeklySwim, 2, r);
                    goalsGrid.Controls.Add(lblWeeklySwimStatus, 3, r);
                    goalsGrid.Controls.Add(new Label { Text = $"Annual Swim ({swimUnit}):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0) }, 4, r);
                    goalsGrid.Controls.Add(numAnnualSwimYards, 5, r);
                    goalsGrid.Controls.Add(prgAnnualSwim, 6, r);
                    goalsGrid.Controls.Add(lblAnnualSwimStatus, 7, r);
                    goalsGrid.Controls.Add(btnRemoveRow, 8, r);
                }
            }

            string[] availableToAdd = new[] { "Run", "Bike", "Swim" }
                .Where(d => !activeGoalDisciplines.Contains(d))
                .ToArray();
            cmbAddGoalDiscipline.Items.Clear();
            cmbAddGoalDiscipline.Items.AddRange(availableToAdd);
            bool canAdd = availableToAdd.Length > 0;
            cmbAddGoalDiscipline.Enabled = canAdd;
            btnAddGoalDiscipline.Enabled = canAdd;
            if(canAdd)
                cmbAddGoalDiscipline.SelectedIndex = 0;

            goalsGrid.ResumeLayout();
        }

        /// <summary>
        /// Loads the clicked race row from the target races grid into the input controls for editing,
        /// converting stored miles to kilometers when Metric units are active.
        /// </summary>
        private void LoadSelectedRaceIntoEditor() {
            if(dgvRaces.CurrentRow == null || dgvRaces.CurrentRow.Index < 0)
                return;

            string? raceName = dgvRaces.CurrentRow.Cells["Race"].Value?.ToString();
            string? raceDate = dgvRaces.CurrentRow.Cells["Date"].Value?.ToString();
            TargetRaceEntry? match = dataStore.TargetRaces.FirstOrDefault(r =>
                r.Name == raceName && r.RaceDate.ToString("MM/dd/yyyy") == raceDate);
            if(match == null)
                return;

            isInitializing = true;
            try {
                double distFactor = isMetric ? MilesToKm : 1.0;

                editingRace = match;
                txtRaceName.Text = match.Name;
                int sportIdx = cmbRaceSport.Items.IndexOf(match.Sport);
                cmbRaceSport.SelectedIndex = sportIdx >= 0 ? sportIdx : 0;
                ToggleSportSpecificInputs();

                if(IsFixedTimeSelected() && !string.IsNullOrEmpty(match.FixedTimeDiscipline)) {
                    int discIdx = cmbFixedTimeDiscipline.Items.IndexOf(match.FixedTimeDiscipline);
                    cmbFixedTimeDiscipline.SelectedIndex = discIdx >= 0 ? discIdx : 0;
                }

                dtpRaceDate.Value = match.RaceDate >= dtpRaceDate.MinDate && match.RaceDate <= dtpRaceDate.MaxDate
                    ? match.RaceDate
                    : DateTime.Today;

                if(IsTriathlonSelected()) {
                    numSwimMiles.Value = Math.Clamp((decimal)(match.SwimMiles * distFactor), numSwimMiles.Minimum, numSwimMiles.Maximum);
                    numBikeMiles.Value = Math.Clamp((decimal)(match.BikeMiles * distFactor), numBikeMiles.Minimum, numBikeMiles.Maximum);
                    numRunMiles.Value = Math.Clamp((decimal)(match.RunMiles * distFactor), numRunMiles.Minimum, numRunMiles.Maximum);
                }
                else {
                    numRaceMiles.Value = Math.Clamp((decimal)(match.DistanceMiles * distFactor), numRaceMiles.Minimum, numRaceMiles.Maximum);
                }

                TimeSpan goal = TimeSpan.FromSeconds(Math.Max(0, match.GoalDurationSeconds));
                numGoalHours.Value = Math.Clamp((int)goal.TotalHours, (int)numGoalHours.Minimum, (int)numGoalHours.Maximum);
                numGoalMins.Value = Math.Clamp(goal.Minutes, 0, 59);
                numGoalSecs.Value = Math.Clamp(goal.Seconds, 0, 59);
                btnUpdateRace.Enabled = true;
            }
            finally {
                isInitializing = false;
            }
        }

        /// <summary>
        /// Saves edits from the input controls back into the currently selected <see cref="TargetRaceEntry"/>,
        /// converting entered kilometers back to canonical miles when Metric units are active.
        /// </summary>
        /// <param name="markDirtyAfter"><see langword="true"/> to keep the Save button enabled until persisted.</param>
        private void UpdateSelectedRace(bool markDirtyAfter = true) {
            if(editingRace == null)
                return;

            string updatedName = txtRaceName.Text.Trim();
            if(string.IsNullOrEmpty(updatedName)) {
                MessageBox.Show(this, "Enter a race name before updating.", "Missing Race Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double distFactor = isMetric ? MilesToKm : 1.0;
            bool isTri = IsTriathlonSelected();
            bool isFixed = IsFixedTimeSelected();
            double swim = isTri ? (double)numSwimMiles.Value / distFactor : 0;
            double bike = isTri ? (double)numBikeMiles.Value / distFactor : 0;
            double run = isTri ? (double)numRunMiles.Value / distFactor : 0;
            double totalMiles = isTri ? Math.Round(swim + bike + run, 2) : (double)numRaceMiles.Value / distFactor;
            double totalSeconds = ((double)numGoalHours.Value * 3600.0) +
                ((double)numGoalMins.Value * 60.0) +
                (double)numGoalSecs.Value;

            editingRace.Name = updatedName;
            editingRace.Sport = cmbRaceSport.SelectedItem?.ToString() ?? "Running";
            editingRace.FixedTimeDiscipline = isFixed ? (cmbFixedTimeDiscipline.SelectedItem?.ToString() ?? "Run") : string.Empty;
            editingRace.RaceDate = dtpRaceDate.Value.Date;
            editingRace.DistanceMiles = totalMiles;
            editingRace.SwimMiles = swim;
            editingRace.BikeMiles = bike;
            editingRace.RunMiles = run;
            editingRace.GoalDurationSeconds = totalSeconds;

            RefreshRacesGrid();
            ClearRaceEditor();
            if(markDirtyAfter)
                MarkDirty();
        }

        /// <summary>
        /// Validates and adds a new <see cref="TargetRaceEntry"/> from the current input fields,
        /// converting entered kilometers to canonical miles when Metric units are active.
        /// </summary>
        /// <param name="showWarningIfEmpty"><see langword="true"/> to display a validation warning when the race name is blank; otherwise, <see langword="false"/>.</param>
        /// <param name="markDirtyAfter"><see langword="true"/> to enable the Save button after adding the race.</param>
        private void TryAddPendingRace(bool showWarningIfEmpty, bool markDirtyAfter = true) {
            string name = txtRaceName.Text.Trim();
            if(string.IsNullOrEmpty(name)) {
                if(showWarningIfEmpty)
                    MessageBox.Show(this, "Enter a race name first.", "Missing Race Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double distFactor = isMetric ? MilesToKm : 1.0;
            bool isTri = IsTriathlonSelected();
            bool isFixed = IsFixedTimeSelected();
            double swim = isTri ? (double)numSwimMiles.Value / distFactor : 0;
            double bike = isTri ? (double)numBikeMiles.Value / distFactor : 0;
            double run = isTri ? (double)numRunMiles.Value / distFactor : 0;
            double totalMiles = isTri ? Math.Round(swim + bike + run, 2) : (double)numRaceMiles.Value / distFactor;
            double totalSeconds = ((double)numGoalHours.Value * 3600.0) +
                ((double)numGoalMins.Value * 60.0) +
                (double)numGoalSecs.Value;

            dataStore.TargetRaces.Add(new TargetRaceEntry {
                Name = name,
                Sport = cmbRaceSport.SelectedItem?.ToString() ?? "Running",
                FixedTimeDiscipline = isFixed ? (cmbFixedTimeDiscipline.SelectedItem?.ToString() ?? "Run") : string.Empty,
                RaceDate = dtpRaceDate.Value.Date,
                DistanceMiles = totalMiles,
                SwimMiles = swim,
                BikeMiles = bike,
                RunMiles = run,
                GoalDurationSeconds = totalSeconds
            });

            RefreshRacesGrid();
            ClearRaceEditor();
            if(markDirtyAfter)
                MarkDirty();
        }

        /// 
        /// Clears the race editor inputs and exits edit mode so a new race can be entered.
        /// 
        private void ClearRaceEditor() {
            bool previousInit = isInitializing;
            isInitializing = true;
            try {
                editingRace = null;
                dgvRaces.ClearSelection();
                txtRaceName.Clear();
                cmbRaceSport.SelectedIndex = 0;
                cmbFixedTimeDiscipline.SelectedIndex = 0;
                ToggleSportSpecificInputs();
                dtpRaceDate.Value = DateTime.Today.AddDays(60);
                double f = isMetric ? MilesToKm : 1.0;
                numRaceMiles.Value = Math.Round(26.22m * (decimal)f, 2);
                numSwimMiles.Value = Math.Round(1.20m * (decimal)f, 2);
                numBikeMiles.Value = Math.Round(56.00m * (decimal)f, 2);
                numRunMiles.Value = Math.Round(13.10m * (decimal)f, 2);
                numGoalHours.Value = 6;
                numGoalMins.Value = 0;
                numGoalSecs.Value = 0;
                btnUpdateRace.Enabled = false;
            }
            finally {
                isInitializing = previousInit;
            }
        }

        /// 
        /// Prompts for user confirmation and deletes the selected target race from the data store.
        /// 
        /// The Remove Selected button raising the click event.
        /// An  instance containing the event data.
        private void BtnRemoveRace_Click(object? sender, EventArgs e) {
            if(dgvRaces.CurrentRow == null || dgvRaces.CurrentRow.Index < 0) {
                MessageBox.Show(this, "Select a race in the table first.", "No Race Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string? raceName = dgvRaces.CurrentRow.Cells["Race"].Value?.ToString();
            string? raceDate = dgvRaces.CurrentRow.Cells["Date"].Value?.ToString();
            TargetRaceEntry? match = dataStore.TargetRaces.FirstOrDefault(r =>
            r.Name == raceName && r.RaceDate.ToString("MM/dd/yyyy") == raceDate);
            if(match == null)
                return;
            DialogResult confirm = MessageBox.Show(
            this,
            $"Are you sure you want to remove '{match.Name}' ({match.RaceDate:MM/dd/yyyy})?",
            "Confirm Remove Target Race",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
            if(confirm != DialogResult.Yes)
                return;
            dataStore.TargetRaces.Remove(match);
            RefreshRacesGrid();
            ClearRaceEditor();
            MarkDirty();
        }

        /// <summary>
        /// Rebinds <see cref="dgvRaces"/> with sorted upcoming target races, countdowns,
        /// Imperial/Metric distances and target paces, and taper start dates.
        /// </summary>
        private void RefreshRacesGrid() {
            double distFactor = isMetric ? MilesToKm : 1.0;
            string distUnit = isMetric ? "km" : "mi";
            string swimPaceUnit = isMetric ? "/100m" : "/100yd";
            string runPaceUnit = isMetric ? "/km" : "/mi";

            var rows = dataStore.TargetRaces.Where(r => chkShowPastRaces.Checked || r.RaceDate.Date >= DateTime.Today)
                .OrderBy(r => r.RaceDate)
                .Select(r => {
                    RacePlanSummary plan = DashboardLogic.CalculateRacePlan(r, DateTime.Today);
                    string countdown = plan.DaysRemaining > 0 ? $"{plan.DaysRemaining} days"
                        : plan.DaysRemaining == 0 ? "RACE DAY!"
                        : $"{Math.Abs(plan.DaysRemaining)}d ago";

                    bool isFixed = plan.Sport.Equals("Fixed Time", StringComparison.OrdinalIgnoreCase);
                    string sportDisplay = isFixed && !string.IsNullOrEmpty(r.FixedTimeDiscipline)
                        ? $"Fixed Time ({r.FixedTimeDiscipline})"
                        : plan.Sport;

                    string distanceDisplay = plan.Sport.Equals("Triathlon", StringComparison.OrdinalIgnoreCase) && (r.SwimMiles > 0 || r.BikeMiles > 0 || r.RunMiles > 0)
                        ? $"{r.SwimMiles * distFactor:F2} swim + {r.BikeMiles * distFactor:F2} bike + {r.RunMiles * distFactor:F2} run ({plan.DistanceMiles * distFactor:F2} {distUnit})"
                        : isFixed
                        ? $"Goal: {plan.DistanceMiles * distFactor:F2} {distUnit}"
                        : $"{plan.DistanceMiles * distFactor:F2} {distUnit}";

                    string effectiveDiscipline = isFixed ? (r.FixedTimeDiscipline ?? "Run") : plan.Sport;
                    string paceOrSpeed = plan.GoalDuration.TotalSeconds <= 0 ? "--"
                        : effectiveDiscipline.Contains("Bike", StringComparison.OrdinalIgnoreCase) || effectiveDiscipline.Equals("Cycling", StringComparison.OrdinalIgnoreCase) || effectiveDiscipline.Equals("Triathlon", StringComparison.OrdinalIgnoreCase)
                        ? (isMetric ? $"{plan.RequiredSpeedMph * MilesToKm:F1} km/h" : $"{plan.RequiredSpeedMph:F1} mph")
                        : effectiveDiscipline.Contains("Swim", StringComparison.OrdinalIgnoreCase)
                        ? $"{DashboardLogic.FormatPaceMinutes(isMetric ? plan.RequiredPaceMinPerKm / 10.0 : plan.RequiredPacePer100Yards)} {swimPaceUnit}"
                        : $"{DashboardLogic.FormatPaceMinutes(isMetric ? plan.RequiredPaceMinPerKm : plan.RequiredPaceMinPerMile)} {runPaceUnit}";

                    string durationDisplay = plan.GoalDuration.TotalSeconds > 0
                        ? $"{(int)plan.GoalDuration.TotalHours}h {plan.GoalDuration.Minutes:D2}m {plan.GoalDuration.Seconds:D2}s"
                        : "--";

                    return new {
                        Race = plan.Name,
                        Sport = sportDisplay,
                        Date = plan.RaceDate.ToString("MM/dd/yyyy"),
                        Countdown = countdown,
                        Distance = distanceDisplay,
                        GoalTime = isFixed ? $"Fixed: {durationDisplay}" : durationDisplay,
                        TargetPace = paceOrSpeed,
                        TaperStarts = plan.RecommendedTaperStart.ToString("MM/dd/yyyy")
                    };
                })
                .ToList();

            dgvRaces.DataSource = null;
            dgvRaces.DataSource = rows;

                        if(dgvRaces.Columns["Distance"] != null)
                dgvRaces.Columns["Distance"]!.FillWeight = 185f;
            if(dgvRaces.Columns["Race"] != null)
                dgvRaces.Columns["Race"]!.FillWeight = 135f;

            int visibleRows = Math.Max(1, rows.Count);
            int gridContentHeight = dgvRaces.ColumnHeadersHeight + (visibleRows * 30) + 2;
            int targetClientHeight = Math.Clamp(gridContentHeight + 345, 415, 920);
            if(WindowState == FormWindowState.Normal && Math.Abs(ClientSize.Height - targetClientHeight) > 6) {
                ClientSize = new Size(ClientSize.Width, targetClientHeight);
                CenterToParent();
            }
        }

        /// <summary>
        /// Computes and displays discipline-appropriate paces, speeds, and splits in either Imperial
        /// (mi, yd, mph, /mi, /100yd) or Metric (km, m, km/h, /km, /100m) when the Paces button is clicked.
        /// </summary>
        private void UpdatePaceCalculator() {
            int presetIdx = cmbCalcPreset.SelectedIndex;
            bool isTriPreset = presetIdx == 3 || (presetIdx >= 5 && presetIdx <= 8);
            double distFactor = isMetric ? MilesToKm : 1.0;

            double enteredTotal = isTriPreset
                ? (double)(numCalcSwimMiles.Value + numCalcBikeMiles.Value + numCalcRunMiles.Value)
                : (double)numCalcMiles.Value;

            double distMiles = enteredTotal / distFactor;
            double totalSeconds = ((double)numCalcHours.Value * 3600.0) +
                ((double)numCalcMins.Value * 60.0) +
                (double)numCalcSecs.Value;

            if(distMiles <= 0 || totalSeconds <= 0) {
                lblCalcResult.Text = string.Empty;
                return;
            }

            var sampleRace = new TargetRaceEntry {
                Name = "Calc",
                Sport = "Multi-Sport",
                RaceDate = DateTime.Today,
                DistanceMiles = distMiles,
                GoalDurationSeconds = totalSeconds
            };
            RacePlanSummary plan = DashboardLogic.CalculateRacePlan(sampleRace, DateTime.Today);
            string distUnit = isMetric ? "km" : "mi";
            string speedText = isMetric ? $"{plan.RequiredSpeedMph * MilesToKm:F2} km/h" : $"{plan.RequiredSpeedMph:F2} mph";

            // 1. Triathlon Presets
            if(isTriPreset) {
                double swimMi = (double)numCalcSwimMiles.Value / distFactor;
                double bikeMi = (double)numCalcBikeMiles.Value / distFactor;
                double runMi = (double)numCalcRunMiles.Value / distFactor;

                double swimSec = totalSeconds * 0.12;
                double bikeSec = totalSeconds * 0.53;
                double runSec = totalSeconds - swimSec - bikeSec;

                double swimPace = isMetric
                    ? (swimMi > 0 ? (swimSec / 60.0) / ((swimMi * MetersPerMile) / 100.0) : 0)
                    : (swimMi > 0 ? (swimSec / 60.0) / ((swimMi * YardsPerMile) / 100.0) : 0);
                double bikeSpeed = bikeSec > 0 ? (bikeMi * distFactor) / (bikeSec / 3600.0) : 0;
                double runPace = runMi > 0 ? (runSec / 60.0) / (runMi * distFactor) : 0;

                lblCalcResult.Text =
                    $"Overall Triathlon Avg ({enteredTotal:F2} {distUnit}):   {speedText}   •   Total Time: {FormatDurationHms(totalSeconds)}\n" +
                    $"Leg Splits:   Swim ({numCalcSwimMiles.Value:F2} {distUnit}): {FormatDurationHms(swimSec)} ({DashboardLogic.FormatPaceMinutes(swimPace)}{(isMetric ? "/100m" : "/100yd")})   |   " +
                    $"Bike ({numCalcBikeMiles.Value:F1} {distUnit}): {FormatDurationHms(bikeSec)} ({bikeSpeed:F1} {(isMetric ? "km/h" : "mph")})   |   " +
                    $"Run ({numCalcRunMiles.Value:F1} {distUnit}): {FormatDurationHms(runSec)} ({DashboardLogic.FormatPaceMinutes(runPace)}{(isMetric ? "/km" : "/mi")})";
                return;
            }

            // 2. Cycling Presets
            if(presetIdx == 1 || presetIdx == 18 || presetIdx == 19) {
                lblCalcResult.Text = isMetric
                    ? $"Cycling Target Speed:   {plan.RequiredSpeedMph * MilesToKm:F2} km/h   •   {plan.RequiredSpeedMph:F2} mph\n" +
                      $"Bike Splits:   20 km: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 20.0)}   |   50 km: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 50.0)}   |   100 km: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 100.0)}"
                    : $"Cycling Target Speed:   {plan.RequiredSpeedMph:F2} mph   •   {plan.RequiredSpeedMph * MilesToKm:F2} km/h\n" +
                      $"Bike Splits:   25 Miles: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 25.0)}   |   50 Miles: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 50.0)}   |   100K (62.1 mi): {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 62.1371)}";
                return;
            }

            // 3. Swim Presets (Meters for Metric, Yards for Imperial)
            if(presetIdx == 2 || presetIdx == 20) {
                double pacePer100M = plan.RequiredPaceMinPerKm / 10.0;
                lblCalcResult.Text = isMetric
                    ? $"Swim Target Pace:   {DashboardLogic.FormatPaceMinutes(pacePer100M)} /100m   •   {speedText}\n" +
                      $"Swim Splits:   400 m: {FormatDurationHms(pacePer100M * 4.0 * 60.0)}   |   800 m: {FormatDurationHms(pacePer100M * 8.0 * 60.0)}   |   1,500 m: {FormatDurationHms(pacePer100M * 15.0 * 60.0)}"
                    : $"Swim Target Pace:   {DashboardLogic.FormatPaceMinutes(plan.RequiredPacePer100Yards)} /100yd   •   {speedText}\n" +
                      $"Swim Splits:   500 yd: {FormatDurationHms(plan.RequiredPacePer100Yards * 5.0 * 60.0)}   |   1,000 yd: {FormatDurationHms(plan.RequiredPacePer100Yards * 10.0 * 60.0)}   |   1 Mile (1,760 yd): {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 1.0)}";
                return;
            }

            // 4. Custom Fixed Time
            if(presetIdx == 4) {
                double hourlyDist = plan.RequiredSpeedMph * distFactor;
                string primaryPace = isMetric
                    ? $"{DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerKm)} /km"
                    : $"{DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerMile)} /mi";
                lblCalcResult.Text =
                    $"Fixed Time Target Rate:   {speedText} ({hourlyDist:F2} {distUnit}/hr)   •   {primaryPace}\n" +
                    $"Projected Distance Checkpoints:   1 Hour: {hourlyDist:F2} {distUnit}   |   3 Hours: {hourlyDist * 3.0:F2} {distUnit}   |   6 Hours: {hourlyDist * 6.0:F2} {distUnit}";
                return;
            }

            // 5. Custom Run & Running / Ultra Presets
            lblCalcResult.Text = isMetric
                ? $"Run Target Pace:   {DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerKm)} /km   •   {speedText}\n" +
                  $"Run Splits:   5K: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 5.0)}   |   10K: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 10.0)}   |   Half Marathon: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 21.0975)}   |   Marathon: {FormatSplitAtDistance(plan.RequiredPaceMinPerKm, 42.195)}"
                : $"Run Target Pace:   {DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerMile)} /mi   •   {speedText}\n" +
                  $"Run Splits:   5K: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 3.10686)}   |   10K: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 6.21371)}   |   Half Marathon: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 13.1094)}   |   Marathon: {FormatSplitAtDistance(plan.RequiredPaceMinPerMile, 26.2188)}";
        }

        /// 
        /// Formats a duration in seconds as H:mm:ss.
        /// 
        /// The elapsed duration in seconds.
        /// A formatted H:mm:ss duration string.
        private static string FormatDurationHms(double totalSeconds) {
            if(totalSeconds <= 0)
                return "--";
            TimeSpan t = TimeSpan.FromSeconds(totalSeconds);
            return $"{(int)t.TotalHours}:{t.Minutes:D2}:{t.Seconds:D2}";
        }
        /// 
        /// Formats the elapsed split time at a checkpoint distance given an average pace in minutes per mile.
        /// 
        /// Average pace in decimal minutes per mile.
        /// The checkpoint distance in miles.
        /// A formatted H:mm:ss split duration string, or "--" if pace is non-positive.
        private static string FormatSplitAtDistance(double paceMinPerMile, double splitMiles) {
            if(paceMinPerMile <= 0)
                return "--";
            TimeSpan t = TimeSpan.FromMinutes(paceMinPerMile * splitMiles);
            return $"{(int)t.TotalHours}:{t.Minutes:D2}:{t.Seconds:D2}";
        }

        /// <summary>
        /// Applies consistent flat styling, dimensions, and theme-appropriate colors to a dialog action button.
        /// Uses native light Windows control colors in Standard Windows Light Mode and theme accent colors otherwise.
        /// </summary>
        /// <param name="btn">The <see cref="Button"/> control to style.</param>
        /// <param name="width">The desired button width in pixels.</param>
        private void StyleActionButton(Button btn, int width) {
            btn.Width = width;
            btn.Height = 30;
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
            FormHelpDialog.StyleDialogButton(btn, palette);
        }
    }
}







