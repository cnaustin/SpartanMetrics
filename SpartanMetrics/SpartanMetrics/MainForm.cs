// ============================================================================
// File:        MainForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Core partial class for MainForm handling startup/closing
//              lifecycle, preference persistence, toolbar filter controls,
//              KPI summary cards, theme/unit switching, and summary text.
//              Companion partial files: MainForm.Grid.cs, MainForm.Charts.cs,
//              and MainForm.MenusAndImports.cs.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial dashboard UI logic and filters.
// 2026-12-23   Christina Austin  Integrated 7-source persistence and filters.
// 2026-12-23   Christina Austin  Refactored MainForm into modular partial files
//                                (Grid, Charts, MenusAndImports, ThemePalette).
// ============================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SpartanMetrics.GarminFitReader;
using Control = System.Windows.Forms.Control;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Main Windows Forms dashboard for loading, filtering, charting, and exporting Garmin, Strava,
    /// Zwift, Wahoo KICKR, Apple Watch, Oura Ring, and Polar workout data.
    /// </summary>
    public partial class MainForm : Form {

        /// <summary>
        /// Desktop Window Manager attribute ID for enabling dark title bars on Windows 10/11.
        /// </summary>
        private const int DwmwaUseImmersiveDarkMode = 20;

        /// <summary>
        /// Conversion factor from miles to kilometers.
        /// </summary>
        private const double MilesToKm = 1.609344;

        /// <summary>
        /// Conversion factor from miles to yards (Imperial swimming distance).
        /// </summary>
        private const double YardsPerMile = 1760.0;

        /// <summary>
        /// Conversion factor from miles to meters (Metric swimming distance).
        /// </summary>
        private const double MetersPerMile = 1609.344;

        /// <summary>
        /// Conversion factor from feet to meters (Metric elevation).
        /// </summary>
        private const double FeetToMeters = 0.3048;

        /// <summary>
        /// File path used to persist the user's chosen Garmin .FIT directory across sessions.
        /// </summary>
        private static readonly string FolderConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "folder.txt");

        /// <summary>
        /// File path used to persist imported Strava workouts across sessions.
        /// </summary>
        private static readonly string StravaCachePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "strava_workouts.json");

        /// <summary>
        /// File path used to persist the user's selected color theme and Light/Dark mode across sessions.
        /// </summary>
        private static readonly string ThemeConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "theme.txt");

        /// <summary>
        /// File path used to persist the user's selected measurement system (Imperial or Metric).
        /// </summary>
        private static readonly string UnitsConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "units.txt");

        private CancellationTokenSource? selectionDebounceCts;
        private WorkoutSummary? currentSelectedWorkout;
        private WorkoutDetails? currentSelectedDetails;
        private WorkoutDataStore workoutDataStore = WorkoutHelper.Load();
        private WorkoutList allWorkouts = new();
        private WorkoutList filteredWorkouts = new();
        private WorkoutList chronologicalWorkouts = new();
        private string activeFitFolder = string.Empty;
        private AppTheme currentTheme = AppTheme.Default;
        private bool isDarkMode;
        private bool isMetricUnits;

        private ComboBox cmbDatePreset = new();
        private ComboBox cmbSource = new();
        private TextBox txtSearch = new();
        private string activeSortColumn = "colDate";
        private bool sortAscending;
        private MenuStrip mainMenuStrip = new();
        private ToolStripLabel lblActiveThemeBadge = new();
        private ToolStripLabel lblActiveUnitsBadge = new();
        private Panel pnlKpiStrip = new();
        private System.Windows.Forms.Label lblKpiMilesValue = new();
        private System.Windows.Forms.Label lblKpiWorkoutsValue = new();
        private System.Windows.Forms.Label lblKpiTimeValue = new();
        private System.Windows.Forms.Label lblKpiElevationValue = new();
        private System.Windows.Forms.Label lblKpiAvgHrValue = new();
        private System.Windows.Forms.Label lblKpiGoalsValue = new();
        private readonly ToolTip kpiGoalsTip = new() { AutoPopDelay = 10000, InitialDelay = 200 };

        private ToolStripMenuItem menuThemeDefault = new();
        private ToolStripMenuItem menuThemeMacOs = new(), menuThemeLinux = new();
        private ToolStripMenuItem menuThemeDolphins = new(), menuThemePanthers = new(), menuThemeInterMiami = new(), menuThemeHeat = new(), menuThemeMarlins = new();
        private ToolStripMenuItem menuThemeCardinals = new();
        private ToolStripMenuItem menuThemePatriots = new();
        private ToolStripMenuItem menuThemeAek = new();
        private ToolStripMenuItem menuThemeUsa = new();
        private ToolStripMenuItem menuThemeGreece = new();
        private ToolStripMenuItem menuThemeSpartathlon = new();
        private ToolStripMenuItem menuThemeGarmin = new(), menuThemeStrava = new(), menuThemeWahoo = new(), menuThemeApple = new(), menuThemeZwift = new(), menuThemePolar = new(), menuThemeOura = new(), menuThemeCustom = new();
        private ToolStripMenuItem menuUnitsImperial = new();
        private ToolStripMenuItem menuUnitsMetric = new();

        /// <summary>
        /// Sets a Desktop Window Manager (DWM) attribute on the specified window handle.
        /// </summary>
        /// <param name="hwnd">The window handle to update.</param>
        /// <param name="attr">The DWM attribute identifier.</param>
        /// <param name="attrValue">The attribute value to apply.</param>
        /// <param name="attrSize">The size of &lt;paramref name="attrValue"/> in bytes.</param>
        /// <returns>0 (S_OK) on success; otherwise an HRESULT error code.</returns>
        [DllImport("dwmapi.dll")]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        /// <summary>
        /// Initializes a new instance of the <see cref="MainForm"/> class, sizes it to fit the active screen,
        /// configures controls and event handlers, and restores saved theme and unit preferences.
        /// </summary>
        public MainForm() {
            InitializeComponent();

            // Initialize the Fitness, Fatigue & Form (CTL/ATL/TSB) chart tab and hover handlers
            InitializeTrainingLoadTab();

            // Size the dashboard window cleanly within the active monitor's working area
            var workArea = Screen.FromControl(this).WorkingArea;
            int targetWidth = Math.Min(1760, (int)(workArea.Width * 0.98));
            int targetHeight = Math.Min(1080, (int)(workArea.Height * 0.98));
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(targetWidth, targetHeight);
            this.Location = new Point(
                workArea.Left + (workArea.Width - targetWidth) / 2,
                workArea.Top + (workArea.Height - targetHeight) / 2);
            this.MinimumSize = new Size(1280, 780);

            ApplyCustomAppIcon();
            InitializeMenuStrip();
            InitializeKpiCards();
            InitializeDatePresetControl();
            ConfigureGrid();

            // Wire up grid double-click notes editor and chart mouse hover readouts
            dgvWorkouts.CellDoubleClick += dgvWorkouts_CellDoubleClick;
            WireChartHoverEvents();

            // Restore saved theme, Dark Mode, and Imperial/Metric unit preferences
            (currentTheme, isDarkMode) = LoadThemePreference();
            SelectDateFormat(DateFormatManager.CurrentPattern);
            isMetricUnits = LoadUnitsPreference();
            menuUnitsImperial.Checked = !isMetricUnits;
            menuUnitsMetric.Checked = isMetricUnits;
            chkDarkMode.CheckedChanged -= chkDarkMode_CheckedChanged;
            chkDarkMode.Checked = isDarkMode;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;

            ApplyTheme(currentTheme, isDarkMode);
            this.Shown += MainForm_Shown;
        }

        /// <summary>
        /// Cleans up background resources, including stopping <see cref="LocalDocsServer"/>, when the main form closes.
        /// </summary>
        /// <param name="e">A <see cref="FormClosingEventArgs"/> containing the form closing event data.</param>
        protected override void OnFormClosing(FormClosingEventArgs e) {
            LocalDocsServer.Stop();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Extracts the embedded application icon from the executable and assigns it to the form title bar and taskbar.
        /// </summary>
        private static Bitmap RenderCrispAppBitmap(int s) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            using var bg = new SolidBrush(Color.FromArgb(15, 42, 74));
            g.FillRectangle(bg, 0, 0, s, s);
            using var gold = new Pen(Color.FromArgb(234, 179, 8), s >= 24 ? 2f : 1.3f);
            g.DrawRectangle(gold, 1, 1, s - 2, s - 2);
            using var bar1 = new SolidBrush(Color.FromArgb(56, 189, 248));
            using var bar2 = new SolidBrush(Color.FromArgb(34, 197, 94));
            using var bar3 = new SolidBrush(Color.FromArgb(250, 204, 21));
            int m = Math.Max(3, s / 6), w = Math.Max(2, (s - m * 4) / 3);
            g.FillRectangle(bar1, m, s - m - (int)(s * 0.35), w, (int)(s * 0.35));
            g.FillRectangle(bar2, m * 2 + w, s - m - (int)(s * 0.55), w, (int)(s * 0.55));
            g.FillRectangle(bar3, m * 3 + w * 2, s - m - (int)(s * 0.72), w, (int)(s * 0.72));
            return b;
        }

        /// <summary>
        /// Executes the <c>ApplyCustomAppIcon</c> operation.
        /// </summary>
        private void ApplyCustomAppIcon() {
            try {
                SpartanLogoRenderer.EnsureAssets(AppDomain.CurrentDomain.BaseDirectory);
                string projDir = Path.GetDirectoryName(typeof(MainForm).Assembly.Location) ?? AppDomain.CurrentDomain.BaseDirectory;
                string srcDir = Path.Combine(Directory.GetCurrentDirectory(), "SpartanMetrics");

                if(Directory.Exists(srcDir))
                    SpartanLogoRenderer.EnsureAssets(srcDir);
                else
                    SpartanLogoRenderer.EnsureAssets(Directory.GetCurrentDirectory());

                using var b16 = SpartanLogoRenderer.Render(16);
                using var b32 = SpartanLogoRenderer.Render(32);
                this.Icon = Icon.FromHandle(b32.GetHicon());
                SendMessage(this.Handle, 0x0080, IntPtr.Zero, Icon.FromHandle(b16.GetHicon()).Handle);
                SendMessage(this.Handle, 0x0080, new IntPtr(1), this.Icon.Handle);
            }
            catch { }
        }

        /// <summary>
        /// Applies dark or light styling to the native Windows title bar via DWM.
        /// </summary>
        /// <param name="dark">True to enable dark title bar rendering; otherwise false.</param>
        private void ApplyDarkTitleBar(bool dark) {
            if(IsHandleCreated) {
                int useDark = dark ? 1 : 0;
                int roundCorners = 2;
                DwmSetWindowAttribute(this.Handle, DwmwaUseImmersiveDarkMode, ref useDark, sizeof(int));
                DwmSetWindowAttribute(this.Handle, 33, ref roundCorners, sizeof(int));
            }
        }

        /// <summary>
        /// Loads cached Garmin API, Strava, and additional multi-source workouts immediately on startup,
        /// scans any configured local .FIT folder, and silently checks Garmin Connect for new activities.
        /// The  instance.
        /// An  instance containing the event data.
        /// </summary>
        private async void MainForm_Shown(object? sender, EventArgs e) {
            ApplyDarkTitleBar(ThemePalette.Get(currentTheme, isDarkMode).UseDarkTitleBar);
            var cachedApiGarmin = GarminApiClient.LoadCachedWorkouts();
            var cachedAdditional = MultiSourceStorageHelper.LoadAllAdditionalSources();
            var cachedStrava = LoadCachedStravaWorkouts();

            if(cachedApiGarmin.Count > 0 || cachedAdditional.Count > 0 || cachedStrava.Count > 0) {
                allWorkouts.AddRange(cachedApiGarmin);
                allWorkouts.AddRange(cachedAdditional);
                MergeStravaList(cachedStrava);
                allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
                RefreshSportDropdown();
                ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
                ApplyFilters();
                _ = Task.Run(async () => { try { await SyncNewGarminActivitiesSilentlyAsync(); } catch(Exception ex) { System.Diagnostics.Debug.WriteLine($"Startup Garmin sync skipped: {ex.Message}"); } });
                return;
            }

            activeFitFolder = LoadFolderPreference();

            if(!string.IsNullOrEmpty(activeFitFolder) && Directory.Exists(activeFitFolder)) {
                await LoadWorkoutsAsync(activeFitFolder, isStartup: true);
                _ = Task.Run(async () => { try { await SyncNewGarminActivitiesSilentlyAsync(); } catch(Exception ex) { System.Diagnostics.Debug.WriteLine($"Startup Garmin sync skipped: {ex.Message}"); } });
            }
            else if(allWorkouts.Count > 0)
                _ = Task.Run(async () => { try { await SyncNewGarminActivitiesSilentlyAsync(); } catch(Exception ex) { System.Diagnostics.Debug.WriteLine($"Startup Garmin sync skipped: {ex.Message}"); } });
            else {
                PromptForDefaultFitFolder(
                    "Welcome to SpartanMetrics!\n\n" +
                    "You can sync directly from Garmin Connect via Data > Sync Garmin Connect (API)...\n" +
                    "or select a local folder containing Garmin .FIT files below.");
            }
        }

        /// <summary>
        /// Reads the saved default Garmin .FIT folder path from local application data,
        /// falling back to an Activity subfolder next to the executable if present.
        /// The resolved folder path, or  if none exists.
        /// </summary>
        private static string LoadFolderPreference() {
            try {
                if(File.Exists(FolderConfigPath)) {
                    string saved = File.ReadAllText(FolderConfigPath).Trim();

                    if(!string.IsNullOrWhiteSpace(saved) && Directory.Exists(saved))
                        return saved;
                }
            }
            catch {
            }
            string localActivityFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Activity");
            return Directory.Exists(localActivityFolder) ? localActivityFolder : string.Empty;
        }

        /// <summary>
        /// Saves the user's chosen Garmin .FIT folder path as the default for future launches.
        /// The directory path to save.
        /// </summary>
        private static void SaveFolderPreference(string folderPath) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(FolderConfigPath)!);
                File.WriteAllText(FolderConfigPath, folderPath);
            }
            catch {
            }
        }

        /// <summary>
        /// Loads previously imported Strava workouts from local application data.
        /// A list of cached Strava  records.
        /// </summary>
        private static WorkoutList LoadCachedStravaWorkouts() {
            try {
                if(File.Exists(StravaCachePath)) {
                    string json = File.ReadAllText(StravaCachePath);
                    return JsonSerializer.Deserialize<WorkoutList>(json) ?? new WorkoutList();
                }
            }
            catch {
            }
            return new WorkoutList();
        }

        /// <summary>
        /// Saves all currently loaded Strava workouts to local application data so they reload on startup.
        /// </summary>
        private void SaveCachedStravaWorkouts() {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(StravaCachePath)!);
                var stravaOnly = allWorkouts.Where(w => w.Source == "Strava").ToList();
                string json = JsonSerializer.Serialize(stravaOnly, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(StravaCachePath, json);
            }
            catch {
            }
        }

        /// <summary>
        /// Reads the saved theme and Light/Dark mode preference from local application data.
        /// A tuple containing the saved  and Dark Mode flag.
        /// </summary>
        private static (AppTheme Theme, bool IsDark) LoadThemePreference() {
            try {
                if(File.Exists(ThemeConfigPath)) {
                    string saved = File.ReadAllText(ThemeConfigPath).Trim();
                    string[] parts = saved.Split('|');

                    if(Enum.TryParse(parts[0], true, out AppTheme parsed)) {
                        bool dark = parts.Length > 1 && bool.TryParse(parts[1], out bool parsedDark) && parsedDark;
                        return (parsed, dark);
                    }
                }
            }
            catch {
            }
            return (AppTheme.Default, false);
        }

        /// <summary>
        /// Saves the user's selected color theme and Light/Dark mode state to local application data.
        /// The active .
        /// if Dark Mode is enabled; otherwise .
        /// </summary>
        private static void SaveThemePreference(AppTheme theme, bool dark) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(ThemeConfigPath)!);
                File.WriteAllText(ThemeConfigPath, $"{theme}|{dark}");
            }
            catch {
            }
        }

        /// <summary>
        /// Loads the saved measurement unit preference from local application data, defaulting to Imperial.
        /// if Metric is saved; otherwise  for Imperial.
        /// </summary>
        private static bool LoadUnitsPreference() {
            try {
                if(File.Exists(UnitsConfigPath)) {
                    string saved = File.ReadAllText(UnitsConfigPath).Trim();
                    return string.Equals(saved, "Metric", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch {
            }
            return false;
        }

        /// <summary>
        /// Persists the user's measurement unit selection (Imperial or Metric) to local application data.
        /// to save Metric;  to save Imperial.
        /// </summary>
        private static void SaveUnitsPreference(bool metric) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(UnitsConfigPath)!);
                File.WriteAllText(UnitsConfigPath, metric ? "Metric" : "Imperial");
            }
            catch {
            }
        }

        /// <summary>
        /// Activates the chosen theme in its default Light Mode and persists the preference.
        /// The  to activate.
        /// </summary>
        private void SelectTheme(AppTheme theme) {
            currentTheme = theme;
            isDarkMode = chkDarkMode.Checked;
            SaveThemePreference(currentTheme, isDarkMode);
            ApplyTheme(currentTheme, isDarkMode);
            UpdateCharts();
            ApplyAnalyticsTheme();
        }

        /// <summary>
        /// Switches between Imperial and Metric measurement units, persists the preference,
        /// updates the right-aligned menu badge, and refreshes all dashboard grids, KPI cards, charts, and summaries.
        /// to activate Metric units;  for Imperial.
        /// </summary>
        private ToolStripMenuItem[] dateFormatMenuItems = Array.Empty<ToolStripMenuItem>();

        /// <summary>
        /// Executes the <c>SelectDateFormat</c> operation.
        /// </summary>
        private void SelectDateFormat(string pattern) {
            DateFormatManager.SetFormat(pattern);
            dtpStart.CustomFormat = pattern;
            dtpEnd.CustomFormat = pattern;

            foreach(var it in dateFormatMenuItems)
                if(it.Tag is DateFormatManager.DateFormatOption o) {
                    it.Checked = o.Pattern == pattern;

                    it.Image = DateFormatManager.CreateOptionIcon(o.Badge, it.Checked);
                }

            if(dgvWorkouts.Columns.Contains("Date"))
                dgvWorkouts.Columns["Date"]!.DefaultCellStyle.Format = DateFormatManager.CurrentPattern + " HH:mm";

            dgvWorkouts.Invalidate();
            UpdateCharts();
        }
        private readonly System.Collections.Generic.Dictionary<Panel, (Color Accent, string Trend, bool? Good)> kpiCardMeta = new();

        /// <summary>
        /// Attaches custom owner-drawn accent borders and theme-aware paint handlers to the top dashboard KPI cards.
        /// </summary>
        private void AttachModernKpiCards() {
            var defs = new (Panel P, Color C)[] { (((Panel)lblKpiMilesValue.Parent!), Color.FromArgb(0, 122, 255)), (((Panel)lblKpiWorkoutsValue.Parent!), Color.FromArgb(16, 185, 129)), (((Panel)lblKpiTimeValue.Parent!), Color.FromArgb(245, 158, 11)), (((Panel)lblKpiAvgHrValue.Parent!), Color.FromArgb(139, 92, 246)), (((Panel)lblKpiElevationValue.Parent!), Color.FromArgb(236, 72, 153)) };

            foreach(var d in defs) {
                kpiCardMeta[d.P] = (d.C, "", null);
                foreach(Control ch in d.P.Controls)
                    if(ch is Panel)
                        ch.Visible = false;
                d.P.Paint += (s, e) => {
                    var pal = ThemePalette.Get(currentTheme, isDarkMode);
                    var m = kpiCardMeta[d.P];
                    KpiCardRenderer.PaintCard(d.P, e, m.Accent, pal, m.Trend, m.Good);
                };
            }
        }

        /// <summary>
        /// Gets or executes <c>SelectUnits</c>.
        /// </summary>
        private void SelectUnits(bool metric) {
            isMetricUnits = metric;
            RefreshAnalyticsExtensions();
            SaveUnitsPreference(isMetricUnits);
            menuUnitsImperial.Checked = !isMetricUnits;
            menuUnitsMetric.Checked = isMetricUnits;
            lblActiveUnitsBadge.Text = isMetricUnits ? "Units: Metric" : "Units: Imperial";

            if(cmbChartMetric.SelectedItem?.ToString() != "Duration (Minutes)") {
                string targetMetric = isMetricUnits ? "Distance (Kilometers)" : "Distance (Miles)";

                if(cmbChartMetric.Items.Contains(targetMetric))
                    cmbChartMetric.SelectedItem = targetMetric;
            }

            ConfigureGrid();
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;

            if(currentSelectedDetails != null) {
                ConfigureLapsGrid();
                dgvLaps.DataSource = null;
                dgvLaps.DataSource = currentSelectedDetails.Laps;

                if(currentSelectedWorkout != null)
                    RenderGpsAndElevation(currentSelectedWorkout, currentSelectedDetails.TrackPoints);
            }

            UpdateKpiCards();
            UpdateCharts();
            UpdateFancySummary();
            RefreshAnalyticsExtensions();
        }

        /// <summary>
        /// Applies the selected theme and Light/Dark mode palette to all controls, menus, grids, KPI cards, and charts.
        /// The active .
        /// for Dark Mode;  for Light Mode.
        /// </summary>
        private void ApplyTheme(AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            ApplyDarkTitleBar(palette.UseDarkTitleBar);
            tabTrainingLoad.BackColor = palette.FormBg;
            pnlTrainingLoadHeader.BackColor = palette.FormBg;
            btnTrainingLoadHelp.BackColor = palette.CardBg;
            btnTrainingLoadHelp.ForeColor = palette.TextFg;
            btnTrainingLoadHelp.FlatAppearance.BorderColor = palette.HeaderBg;
            StylePlot(plotTrainingLoad, theme, darkMode);
            tabCharts.Invalidate();
            menuThemeDefault.Checked = theme == AppTheme.Default;
            menuThemeMacOs.Checked = theme == AppTheme.MacOs;
            menuThemeLinux.Checked = theme == AppTheme.Linux;
            menuThemeDolphins.Checked = theme == AppTheme.MiamiDolphins;
            menuThemePanthers.Checked = theme == AppTheme.FloridaPanthers;
            menuThemeInterMiami.Checked = theme == AppTheme.InterMiamiCf;
            menuThemeHeat.Checked = theme == AppTheme.MiamiHeat;
            menuThemeMarlins.Checked = theme == AppTheme.MiamiMarlins;
            menuThemeCardinals.Checked = theme == AppTheme.ArizonaCardinals;
            menuThemePatriots.Checked = theme == AppTheme.NewEnglandPatriots;
            menuThemeAek.Checked = theme == AppTheme.AekAthens;
            menuThemeUsa.Checked = theme == AppTheme.Usa;
            menuThemeGreece.Checked = theme == AppTheme.Greece;
            menuThemeSpartathlon.Checked = theme == AppTheme.Spartathlon;
            menuThemeGarmin.Checked = theme == AppTheme.Garmin;
            menuThemeStrava.Checked = theme == AppTheme.Strava;
            menuThemeWahoo.Checked = theme == AppTheme.WahooKickr;
            menuThemeApple.Checked = theme == AppTheme.Apple;
            menuThemeZwift.Checked = theme == AppTheme.Zwift;
            menuThemePolar.Checked = theme == AppTheme.Polar;
            menuThemeOura.Checked = theme == AppTheme.Oura;
            menuThemeCustom.Checked = theme == AppTheme.Custom;
            this.BackColor = palette.FormBg;
            this.ForeColor = palette.TextFg;
            splitMain.BackColor = palette.GridColor;
            splitGps.BackColor = palette.GridColor;
            // Style MenuStrip and active theme badge
            mainMenuStrip.Renderer = new ThemedToolStripRenderer(palette);
            mainMenuStrip.BackColor = palette.MenuBg;
            double menuLuminance = (0.299 * palette.MenuBg.R) + (0.587 * palette.MenuBg.G) + (0.114 * palette.MenuBg.B);
            Color menuBarTextFg = menuLuminance >= 150.0 ? Color.FromArgb(36, 53, 75) : Color.White;
            mainMenuStrip.ForeColor = menuBarTextFg;
            lblActiveThemeBadge.Text = $"Theme: {palette.DisplayName}";
            lblActiveThemeBadge.Image?.Dispose();
            lblActiveThemeBadge.Image = theme switch {
                AppTheme.Default => CreateMenuIcon("themeDefault"),
                AppTheme.MiamiDolphins => CreateMenuIcon("themeDolphins"),
                AppTheme.FloridaPanthers => CreateMenuIcon("themePanthers"),
                AppTheme.InterMiamiCf => CreateMenuIcon("themeInterMiami"),
                AppTheme.MiamiHeat => CreateMenuIcon("themeHeat"),
                AppTheme.MiamiMarlins => CreateMenuIcon("themeMarlins"),
                AppTheme.ArizonaCardinals => CreateMenuIcon("themeCardinals"),
                AppTheme.NewEnglandPatriots => CreateMenuIcon("themePatriots"),
                AppTheme.AekAthens => CreateMenuIcon("themeAek"),
                AppTheme.Spartathlon => CreateMenuIcon("themeSpartathlon"),
                AppTheme.Usa => CreateCompactFlagIcon(true),
                AppTheme.Greece => CreateCompactFlagIcon(false),
                AppTheme.MacOs or AppTheme.Linux => OsThemes.CreateIcon(theme),
                AppTheme.RaspberryPi => OsThemes.CreateRaspberryPiIcon(20),
                AppTheme.ArduinoUnoQ => OsThemes.CreateArduinoIcon(20),
                AppTheme.NvidiaJetson or AppTheme.BeagleBoard or AppTheme.Armbian or AppTheme.AsusTinker => OsThemes.CreateSbcIcon(theme, 20),
                AppTheme.Garmin or AppTheme.Strava or AppTheme.WahooKickr or AppTheme.Apple or AppTheme.Zwift or AppTheme.Polar or AppTheme.Oura => SourceThemes.CreateIcon(theme),
                AppTheme.Custom => CustomThemeManager.CreateIcon(),
                >= AppTheme.CollegeAsu and <= AppTheme.CollegeWyoming => SouthFloridaTeamThemes.CreateIcon(theme, 20),
                _ => StateAndCountryThemes.CreateFlagIcon(theme, 22)
            };
            lblActiveThemeBadge.ForeColor = menuBarTextFg;

            foreach(ToolStripItem item in mainMenuStrip.Items) {
                item.ForeColor = menuBarTextFg;

                if(item is ToolStripMenuItem topItem) {
                    void Sync(ToolStripMenuItem p) {
                        foreach(ToolStripItem s in p.DropDownItems) {
                            s.BackColor = palette.ControlBg;
                            s.ForeColor = palette.TextFg;
                            if(s is ToolStripMenuItem n) {
                                if(n.Tag is AppTheme th)
                                    n.Checked = th == theme;
                                Sync(n);
                            }
                        }
                    }
                    Sync(topItem);
                }
            }

            // Style top filter toolbar
            pnlTop.BackColor = palette.PanelBg;
            pnlTop.ForeColor = palette.PanelTextFg;

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label || ctrl is CheckBox)
                    ctrl.ForeColor = palette.PanelTextFg;
                else if(ctrl is ComboBox || ctrl is NumericUpDown) {
                    ctrl.BackColor = palette.ControlBg;
                    ctrl.ForeColor = palette.TextFg;
                }
                else if(ctrl is Button btn) {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = palette.SecondaryAccent;
                    btn.Cursor = Cursors.Hand;

                    if(btn == btnApplyFilter) {
                        btn.BackColor = palette.PrimaryAccent;
                        btn.ForeColor = (theme == AppTheme.AekAthens && darkMode) || (theme == AppTheme.Spartathlon && darkMode)
                        ? Color.FromArgb(18, 18, 18)
                        : Color.White;
                    }
                    else {
                        btn.BackColor = palette.SecondaryAccent;
                        btn.ForeColor = Color.White;
                    }
                }
            }

            // Style KPI Cards
            pnlKpiStrip.BackColor = palette.FormBg;

            foreach(Control stripChild in pnlKpiStrip.Controls) {
                if(stripChild is TableLayoutPanel kpiTable) {
                    foreach(Control card in kpiTable.Controls) {
                        card.BackColor = palette.CardBg;

                        foreach(Control child in card.Controls) {
                            if(child is System.Windows.Forms.Label lbl)
                                lbl.ForeColor = lbl.Tag?.ToString() == "KpiTitle" ? palette.MutedFg : palette.TextFg;
                            else if(child is Panel accent && accent.Tag?.ToString() == "KpiAccent")
                                accent.BackColor = palette.PrimaryAccent;
                        }
                    }
                }
            }

            // Style DataGridViews, tab pages, and ScottPlot controls
            StyleDataGridView(dgvWorkouts, palette);
            StyleDataGridView(dgvLaps, palette);
            tabCharts.BackColor = palette.FormBg;
            tabDistance.BackColor = palette.FormBg;
            tabTimeChart.BackColor = palette.FormBg;
            tabHrPace.BackColor = palette.FormBg;
            tabSummary.BackColor = palette.FormBg;
            tabSportPie.BackColor = palette.FormBg;
            tabWeekly.BackColor = palette.FormBg;
            tabLaps.BackColor = palette.FormBg;
            tabGpsRoute.BackColor = palette.FormBg;
            rtbSummary.BackColor = palette.CardBg;
            rtbSummary.ForeColor = palette.TextFg;
            StylePlot(plotDistance, theme, darkMode);
            StylePlot(plotHrPace, theme, darkMode);
            StylePlot(plotSportPie, theme, darkMode);
            StylePlot(plotWeekly, theme, darkMode);
            StylePlot(plotGpsMap, theme, darkMode);
            StylePlot(plotElevation, theme, darkMode);
        }

        /// <summary>
        /// Replaces  with a date preset dropdown and adds the  filter.
        /// </summary>
        private void InitializeDatePresetControl() {
            int shiftLeft = btnLoadFolder.Width + 8;
            btnLoadFolder.Visible = false;

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl != btnLoadFolder && ctrl.Left > btnLoadFolder.Left)
                    ctrl.Left -= shiftLeft;
            }

            Point presetLocation = numMinDistance.Location;
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "MM/dd/yyyy";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "MM/dd/yyyy";
            RaceGoalsForm.ConfigureMondayCalendar(dtpStart);
            RaceGoalsForm.ConfigureMondayCalendar(dtpEnd);
            System.Windows.Forms.Label? rangeLabel = null;

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl && lbl.Text.Contains("Min", StringComparison.OrdinalIgnoreCase)) {
                    lbl.Text = "Range:";
                    rangeLabel = lbl;
                    break;
                }
            }

            cmbDatePreset = new ComboBox {
                Name = "cmbDatePreset",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = presetLocation,
                Size = new Size(122, numMinDistance.Height),
                Font = numMinDistance.Font,
                TabIndex = numMinDistance.TabIndex
            };
            cmbDatePreset.Items.AddRange(new object[] {
                    "This Week", "Last Week", "This Month", "Last Month",
                    "Last 7 Days", "Last 30 Days", "Last 60 Days",
                    "This Year", "Last Year", "Last Two Years",
                    "Last Five Years", "Last Ten Years", "All Time"
            });
            cmbDatePreset.SelectedIndex = 0;
            cmbDatePreset.SelectedIndexChanged += cmbDatePreset_SelectedIndexChanged;
            numMinDistance.Visible = false;
            pnlTop.Controls.Add(cmbDatePreset);
            var lblSource = new System.Windows.Forms.Label {
                Name = "lblSource",
                Text = "Source:",
                AutoSize = true,
                Font = lblSport.Font,
                Location = new Point(cmbDatePreset.Right + 10, lblSport.Top)
            };
            cmbSource = new ComboBox {
                Name = "cmbSource",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = cmbDatePreset.Font,
                Size = new Size(168, cmbDatePreset.Height),
                Location = new Point(cmbDatePreset.Right + 10, cmbDatePreset.Top)
            };
            cmbSource.Items.AddRange(new object[] {
                    "All (Unique Entries Only)",
                    "All (Raw / Unfiltered)",
                    "Garmin",
                    "Strava",
                    "Apple Watch",
                    "Oura",
                    "Polar",
                    "Zwift",
                    "Wahoo KICKR"
            });
            cmbSource.SelectedIndex = 0;
            cmbSource.SelectedIndexChanged += (s, e) => ApplyFilters();
            pnlTop.Controls.Add(lblSource);
            pnlTop.Controls.Add(cmbSource);
            cmbDatePreset.BringToFront();
            var topLabels = new List<System.Windows.Forms.Label>();
            var bottomControls = new List<Control>();

            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl) {
                    if(lbl != rangeLabel && lbl.Left >= numMinDistance.Left)
                        topLabels.Add(lbl);
                }
                else if(ctrl != numMinDistance && ctrl != cmbDatePreset && ctrl != chkDarkMode && ctrl.Left >= numMinDistance.Left)
                    bottomControls.Add(ctrl);
            }

            topLabels.Sort((a, b) => a.Left.CompareTo(b.Left));
            bottomControls.Sort((a, b) => a.Left.CompareTo(b.Left));
            int currentLeft = cmbDatePreset.Right + 10;

            for(int i = 0; i < bottomControls.Count; i++) {
                Control ctrl = bottomControls[i];

                if(ctrl is ComboBox && ctrl != cmbSource && ctrl.Width > 125)
                    ctrl.Width = 125;
                ctrl.Left = currentLeft;

                if(ctrl is ComboBox && i < topLabels.Count)
                    topLabels[i].Left = ctrl.Left;
                currentLeft = ctrl.Right + 8;
            }

            chkDarkMode.AutoSize = true;
            chkDarkMode.Left = currentLeft + 6;
            chkDarkMode.Top = cmbDatePreset.Top + (cmbDatePreset.Height - chkDarkMode.Height) / 2;
            chkDarkMode.BringToFront();
            var lblSearch = new System.Windows.Forms.Label {
                Name = "lblSearch",
                Text = "Search:",
                AutoSize = true,
                Font = lblSport.Font,
                Location = new Point(chkDarkMode.Right + 12, lblSport.Top)
            };
            txtSearch = new TextBox {
                Name = "txtSearch",
                Font = cmbDatePreset.Font,
                Size = new Size(150, cmbDatePreset.Height),
                Location = new Point(chkDarkMode.Right + 12, cmbDatePreset.Top),
                PlaceholderText = "Notes, gear, sport..."
            };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
        }

        /// <summary>
        /// Updates the start and end date pickers and refreshes the dashboard when a date preset is selected.
        /// </summary>
        private void cmbDatePreset_SelectedIndexChanged(object? sender, EventArgs e) {
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }

        /// <summary>
        /// Sets  and  according to the specified preset name.
        /// The selected date range preset label.
        /// </summary>
        private void ApplyDatePreset(string preset) {
            DateTime today = DateTime.Today;
            int daysSinceMonday = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime currentWeekMonday = today.AddDays(-daysSinceMonday);
            switch(preset) {
                case "Last Week":
                    DateTime lastWeekMonday = currentWeekMonday.AddDays(-7);
                    dtpStart.Value = lastWeekMonday;
                    dtpEnd.Value = lastWeekMonday.AddDays(6);
                    break;
                case "This Month":
                    dtpStart.Value = new DateTime(today.Year, today.Month, 1);
                    dtpEnd.Value = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                    break;
                case "Last Month":
                    DateTime firstOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                    dtpStart.Value = firstOfLastMonth;
                    dtpEnd.Value = new DateTime(firstOfLastMonth.Year, firstOfLastMonth.Month, DateTime.DaysInMonth(firstOfLastMonth.Year, firstOfLastMonth.Month));
                    break;
                case "Last 7 Days":
                    dtpStart.Value = today.AddDays(-6);
                    dtpEnd.Value = today;
                    break;
                case "Last 30 Days":
                    dtpStart.Value = today.AddDays(-29);
                    dtpEnd.Value = today;
                    break;
                case "Last 60 Days":
                    dtpStart.Value = today.AddDays(-59);
                    dtpEnd.Value = today;
                    break;
                case "This Year":
                    dtpStart.Value = new DateTime(today.Year, 1, 1);
                    dtpEnd.Value = new DateTime(today.Year, 12, 31);
                    break;
                case "Last Year":
                    int lastYear = today.Year - 1;
                    dtpStart.Value = new DateTime(lastYear, 1, 1);
                    dtpEnd.Value = new DateTime(lastYear, 12, 31);
                    break;
                case "Last Two Years":
                    dtpStart.Value = today.AddYears(-2);
                    dtpEnd.Value = today;
                    break;
                case "Last Five Years":
                    dtpStart.Value = today.AddYears(-5);
                    dtpEnd.Value = today;
                    break;
                case "Last Ten Years":
                    dtpStart.Value = today.AddYears(-10);
                    dtpEnd.Value = today;
                    break;
                case "All Time":
                    var validDates = allWorkouts
                    .Where(w => w.Date > dtpStart.MinDate && w.Date <= dtpEnd.MaxDate)
                    .Select(w => w.Date.Date)
                    .ToList();

                    if(validDates.Count > 0) {
                        dtpStart.Value = validDates.Min();
                        dtpEnd.Value = validDates.Max();
                    }

                    break;
                case "This Week":
                default:
                    dtpStart.Value = currentWeekMonday;
                    dtpEnd.Value = currentWeekMonday.AddDays(6);
                    break;
            }
        }

        /// <summary>
        /// Creates a row of five KPI summary cards docked directly beneath the top filter toolbar.
        /// </summary>
        private void InitializeKpiCards() {
            pnlKpiStrip = new Panel {
                Name = "pnlKpiStrip",
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(12, 8, 12, 8)
            };
            var table = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            for(int i = 0; i < 6; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));

            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            table.Controls.Add(CreateKpiCard("TOTAL DISTANCE", "0.00 mi", Color.FromArgb(46, 160, 67), out lblKpiMilesValue), 0, 0);
            table.Controls.Add(CreateKpiCard("WORKOUTS", "0", Color.FromArgb(56, 139, 253), out lblKpiWorkoutsValue), 1, 0);
            table.Controls.Add(CreateKpiCard("MOVING TIME", "0h 0m", Color.FromArgb(163, 113, 247), out lblKpiTimeValue), 2, 0);
            table.Controls.Add(CreateKpiCard("TOTAL ELEVATION", "0 ft", Color.FromArgb(219, 109, 40), out lblKpiElevationValue), 3, 0);
            table.Controls.Add(CreateKpiCard("AVG HEART RATE", "-- bpm", Color.FromArgb(218, 54, 51), out lblKpiAvgHrValue), 4, 0);
            var goalsCard = CreateKpiCard("GOALS TRACKER", "--", Color.FromArgb(13, 148, 136), out lblKpiGoalsValue);
            lblKpiGoalsValue.Font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            goalsCard.Cursor = Cursors.Hand;

            void OpenGoalsFromCard(object? s, EventArgs e) {
                using var dlg = new GoalsForm(WorkoutHelper.Load(), allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits, Icon.FromHandle(CreateGoalsIcon().GetHicon())) {
                    OnSyncDashboardWeek = (ws, we) => {
                        dtpStart.Value = ws;
                        dtpEnd.Value = we;
                        ApplyFilters();
                    }
                };
                dlg.ShowDialog(this);
                workoutDataStore = WorkoutHelper.Load();
                UpdateKpiCards();
                UpdateFancySummary();
            }
            goalsCard.Click += OpenGoalsFromCard;

            foreach(Control ch in goalsCard.Controls) {
                ch.Cursor = Cursors.Hand;
                ch.Click += OpenGoalsFromCard;
            }

            table.Controls.Add(goalsCard, 5, 0);
            pnlKpiStrip.Controls.Add(table);
            this.Controls.Add(pnlKpiStrip);
            mainMenuStrip.SendToBack();
            pnlTop.BringToFront();
            pnlKpiStrip.BringToFront();
            splitMain.BringToFront();
        }

        /// <summary>
        /// Builds an individual KPI card panel with a colored left accent bar, uppercase title, and bold metric value.
        /// </summary>
        private static Panel CreateKpiCard(
            string title,
            string initialValue,
            Color accentColor,
            out System.Windows.Forms.Label valueLabel) {
            var card = new Panel {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 5, 0),
                Tag = "KpiCard"
            };
            var accentBar = new Panel {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor,
                Tag = "KpiAccent"
            };
            var lblTitle = new System.Windows.Forms.Label {
                Text = title,
                Font = new Font("Segoe UI", 7.75f, System.Drawing.FontStyle.Bold),
                Location = new Point(14, 8),
                AutoSize = true,
                Tag = "KpiTitle"
            };
            valueLabel = new System.Windows.Forms.Label {
                Text = initialValue,
                Font = new Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new Point(13, 25),
                AutoSize = true,
                Tag = "KpiValue"
            };
            card.Controls.Add(accentBar);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }

        /// <summary>
        /// Refreshes all five KPI summary cards using the currently filtered workouts
        /// in either Imperial (mi / ft) or Metric (km / m) units.
        /// </summary>
        private void UpdateKpiCards() {
            if(filteredWorkouts.Count == 0) {
                lblKpiMilesValue.Text = isMetricUnits ? "0.00 km" : "0.00 mi";
                lblKpiWorkoutsValue.Text = "0";
                lblKpiTimeValue.Text = "0h 0m";
                lblKpiElevationValue.Text = isMetricUnits ? "0 m" : "0 ft";
                lblKpiAvgHrValue.Text = "-- bpm";
                return;
            }

            double totalMiles = filteredWorkouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            int totalAscentFeet = filteredWorkouts.Sum(w => w.TotalAscentFeet);
            double avgHr = filteredWorkouts
            .Where(w => w.AvgHeartRate > 0)
            .Select(w => (double)w.AvgHeartRate)
            .DefaultIfEmpty(0)
            .Average();

            lblKpiMilesValue.Text = isMetricUnits
            ? $"{totalMiles * MilesToKm:F2} km"
            : $"{totalMiles:F2} mi";
            lblKpiWorkoutsValue.Text = $"{filteredWorkouts.Count}";
            lblKpiTimeValue.Text = $"{(int)totalTime.TotalHours}h {totalTime.Minutes}m";
            lblKpiElevationValue.Text = isMetricUnits
            ? $"{(int)Math.Round(totalAscentFeet * FeetToMeters):N0} m"
            : $"{totalAscentFeet:N0} ft";
            lblKpiAvgHrValue.Text = avgHr > 0 ? $"{avgHr:F0} bpm" : "-- bpm";
            UpdateGoalsKpiAndSummary(null);
        }

        /// <summary>
        /// Toggles Light or Dark mode for the currently selected theme and persists the choice.
        /// </summary>
        private void chkDarkMode_CheckedChanged(object? sender, EventArgs e) {
            isDarkMode = chkDarkMode.Checked;
            SaveThemePreference(currentTheme, isDarkMode);
            ApplyTheme(currentTheme, isDarkMode);
            UpdateCharts();
            ApplyAnalyticsTheme();
        }

        /// <summary>
        /// Applies active UI filters when the Apply Filter button is clicked.
        /// </summary>
        private void btnApplyFilter_Click(object sender, EventArgs e) => ApplyFilters();

        /// <summary>
        /// Redraws all charts when the Chart Metric dropdown selection changes.
        /// </summary>
        private void cmbChartMetric_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();

        /// <summary>
        /// Redraws all charts when the Chart Style dropdown selection changes.
        /// </summary>
        private void cmbChartStyle_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();

        /// <summary>
        /// Filters workouts by source, sport, date range, and search query, applies column sorting,
        /// and refreshes the grid, KPI cards, charts, and summary.
        /// </summary>
        private void ApplyFilters() {
            string selectedSource = cmbSource.SelectedItem?.ToString() ?? "All (Unique Entries Only)";
            string selectedSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";
            string query = (txtSearch?.Text ?? string.Empty).Trim();
            DateTime startDate = dtpStart.Value.Date;
            DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);

            IEnumerable<WorkoutSummary> sourceFiltered;

            if(selectedSource == "All (Unique Entries Only)")
                sourceFiltered = MultiSourceDeduplicator.DeduplicateAllSources(allWorkouts);
            else if(selectedSource == "All (Raw / Unfiltered)")
                sourceFiltered = allWorkouts;
            else
                sourceFiltered = allWorkouts.Where<WorkoutSummary>(w => string.Equals(w.Source, selectedSource, StringComparison.OrdinalIgnoreCase));

            IEnumerable<WorkoutSummary> queryFiltered = sourceFiltered
            .Where<WorkoutSummary>(w => (selectedSport == "All Activities" || w.Sport == selectedSport)
                && w.Date >= startDate
                && w.Date <= endDate);

            if(!string.IsNullOrEmpty(query)) {
                queryFiltered = queryFiltered.Where(w => {
                    string key = WorkoutHelper.BuildWorkoutKey(w);
                    workoutDataStore.NotesByKey.TryGetValue(key, out WorkoutNoteEntry? note);
                    return w.Sport.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || w.Source.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (note != null && (
                            note.Notes.Contains(query, StringComparison.OrdinalIgnoreCase)
                            || note.GearName.Contains(query, StringComparison.OrdinalIgnoreCase)
                            || note.Weather.Contains(query, StringComparison.OrdinalIgnoreCase)
                            || (query.Contains("race", StringComparison.OrdinalIgnoreCase) && note.IsRaceOrKeyWorkout)));
                });
            }

            filteredWorkouts = SortWorkoutList(queryFiltered, activeSortColumn, sortAscending);

            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;
            UpdateSortGlyphs();
            UpdateKpiCards();
            UpdateCharts();
            UpdateFancySummary();
            RefreshAnalyticsExtensions();
        }

        private Panel? summaryBar;

        /// <summary>
        /// Mounts the Edit Goals and Copy Summary toolbar on <c>tabSummary</c>.
        /// </summary>
        private void EnsureSummaryBar() {
            if(summaryBar != null)
                return;

            summaryBar = new Panel { Dock = DockStyle.Top, Height = 32, Padding = new Padding(6, 3, 6, 3) };
            var btnEdit = new Button { Text = "Edit Goals...", AutoSize = true, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Left, Cursor = Cursors.Hand };
            btnEdit.Click += (s, e) => {
                using var dlg = new GoalsForm(WorkoutHelper.Load(), allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits, Icon.FromHandle(CreateGoalsIcon().GetHicon()));
                dlg.ShowDialog(this);
                workoutDataStore = WorkoutHelper.Load();
                UpdateKpiCards();
                UpdateFancySummary();
            };

            var btnCopy = new Button { Text = "Copy Summary", AutoSize = true, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Right, Cursor = Cursors.Hand };
            btnCopy.Click += (s, e) => {
                if(!string.IsNullOrWhiteSpace(rtbSummary.Text)) {
                    Clipboard.SetText(rtbSummary.Text);
                    btnCopy.Text = "Copied!";
                }
            };

            summaryBar.Controls.Add(btnEdit);
            summaryBar.Controls.Add(btnCopy);
            tabSummary.Controls.Add(summaryBar);
            rtbSummary.BringToFront();
        }

        /// <summary>
        /// Renders KPIs, CTL/ATL/TSB readiness, Next Race countdown, Weekly Pace &amp; EF, sport breakdown, and goal bars.
        /// </summary>
        private void UpdateFancySummary() {
            EnsureSummaryBar();
            rtbSummary.Clear();

            if(summaryBar != null) {
                summaryBar.BackColor = rtbSummary.BackColor;
                foreach(Control ctrl in summaryBar.Controls)
                    ctrl.ForeColor = rtbSummary.ForeColor;
            }

            if(filteredWorkouts.Count == 0) {
                rtbSummary.Text = "No workouts match the active filters.";
                return;
            }

            double df = isMetricUnits ? MilesToKm : 1.0, ef = isMetricUnits ? FeetToMeters : 1.0;
            string du = isMetricUnits ? "km" : "miles", su = isMetricUnits ? "km" : "mi", eu = isMetricUnits ? "m" : "ft";
            double totalDist = filteredWorkouts.Sum(w => w.DistanceMiles) * df;
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            double avgHr = filteredWorkouts.Where(w => w.AvgHeartRate > 0).Select(w => (double)w.AvgHeartRate).DefaultIfEmpty(0).Average();
            int totalAscent = (int)Math.Round(filteredWorkouts.Sum(w => w.TotalAscentFeet) * ef);
            WorkoutSummary longest = filteredWorkouts.OrderByDescending(w => w.DistanceMiles).First();
            Color blue = Color.FromArgb(37, 99, 235), green = Color.FromArgb(16, 185, 129), amber = Color.FromArgb(217, 119, 6), gray = Color.Gray;

            AppendRtf("SPARTANMETRICS PERFORMANCE SUMMARY\n", 12f, true, blue);
            AppendRtf("  Workouts: ", 10f, false, gray);
            AppendRtf($"{filteredWorkouts.Count}    ", 10.5f, true, rtbSummary.ForeColor);
            AppendRtf("Distance: ", 10f, false, gray);
            AppendRtf($"{totalDist:F2} {du}    ", 10.5f, true, green);
            AppendRtf("Time: ", 10f, false, gray);
            AppendRtf($"{(int)totalTime.TotalHours}h {totalTime.Minutes}m\n", 10.5f, true, rtbSummary.ForeColor);
            AppendRtf("  Elevation: ", 10f, false, gray);
            AppendRtf($"{totalAscent:N0} {eu}    ", 10.5f, true, rtbSummary.ForeColor);
            AppendRtf("Calories: ", 10f, false, gray);
            AppendRtf($"{filteredWorkouts.Sum(w => w.Calories):N0} kcal    ", 10.5f, true, rtbSummary.ForeColor);
            AppendRtf("Avg HR: ", 10f, false, gray);
            AppendRtf($"{(avgHr > 0 ? $"{avgHr:F0} bpm" : "--")}\n", 10.5f, true, rtbSummary.ForeColor);
            AppendRtf("  Longest Effort: ", 10f, false, gray);
            AppendRtf($"{longest.DistanceMiles * df:F2} {su} ({longest.Sport} on {longest.Date:MM/dd/yyyy})\n\n", 10f, true, amber);

            var tl = DashboardLogic.CalculateTrainingLoadSeries(allWorkouts, DateTime.Today.AddDays(-7), DateTime.Today).LastOrDefault();

            if(tl != null) {
                string status = tl.TsbForm > 5 ? "Fresh / Race Ready" : tl.TsbForm >= -10 ? "Optimal / Taper" : "Productive Overload";
                AppendRtf("TRAINING LOAD & READINESS\n", 10.5f, true, blue);
                AppendRtf($"  CTL (Fitness): {tl.CtlFitness:F1}   ATL (Fatigue): {tl.AtlFatigue:F1}   TSB (Form): {tl.TsbForm:+0.0;-0.0;0.0} [{status}]\n\n", 10f, true, tl.TsbForm >= -10 ? green : amber);
            }

            var race = WorkoutHelper.Load().TargetRaces?.Where(r => r.RaceDate.Date >= DateTime.Today).OrderBy(r => r.RaceDate.Date).FirstOrDefault();

            if(race != null) {
                var rp = DashboardLogic.CalculateRacePlan(race, DateTime.Today);
                double pVal = isMetricUnits ? rp.RequiredPaceMinPerKm : rp.RequiredPaceMinPerMile;
                string daysTxt = rp.DaysRemaining == 0 ? "RACE DAY!" : rp.DaysRemaining == 1 ? "Tomorrow (1 day)" : $"{rp.DaysRemaining} days away";
                AppendRtf("NEXT RACE COUNTDOWN & TARGET PACE\n", 10.5f, true, blue);
                AppendRtf($"  {rp.Name} ({rp.RaceDate:MM/dd/yyyy}) — {daysTxt}  │  {rp.DistanceMiles * df:F1} {su}  │  Pace: {(pVal > 0 ? DashboardLogic.FormatPaceMinutes(pVal) + "/" + su : "--")}\n\n", 10f, true, rtbSummary.ForeColor);
            }

            var (ws, we) = DashboardLogic.CalculateDatePresetRange("This Week", DateTime.Today, Array.Empty<WorkoutSummary>(), new DateTime(1990, 1, 1), new DateTime(2099, 12, 31));
            var wkRuns = allWorkouts.Where(w => w.Date.Date >= ws.Date && w.Date.Date <= we.Date && w.DistanceMiles > 0 && w.Duration.TotalMinutes > 0 && (w.Sport ?? "").Contains("run", StringComparison.OrdinalIgnoreCase)).GroupBy(w => (w.Date.Date, Math.Round(w.DistanceMiles, 2))).Select(g => g.First()).ToList();

            if(wkRuns.Count > 0) {
                double wm = wkRuns.Sum(w => w.DistanceMiles), wmin = wkRuns.Sum(w => w.Duration.TotalMinutes);
                double pace = isMetricUnits ? wmin / (wm * MilesToKm) : wmin / wm;
                var hrR = wkRuns.Where(w => w.AvgHeartRate > 0).ToList();
                string efTxt = hrR.Count > 0 ? $"{((hrR.Sum(w => w.DistanceMiles) * 1760.0) / hrR.Sum(w => w.Duration.TotalMinutes)) / hrR.Average(w => w.AvgHeartRate):F2}" : "--";
                AppendRtf("WEEKLY RUN PACE & EFFICIENCY FACTOR (EF)\n", 10.5f, true, blue);
                AppendRtf($"  Avg Pace: {DashboardLogic.FormatPaceMinutes(pace)} /{su}   │   Aerobic EF: {efTxt}\n\n", 10f, true, green);
            }

            AppendRtf("BREAKDOWN BY SPORT\n", 10.5f, true, blue);

            foreach(var grp in filteredWorkouts.GroupBy(w => w.Sport)) {
                double sHr = grp.Where(x => x.AvgHeartRate > 0).Select(x => (double)x.AvgHeartRate).DefaultIfEmpty(0).Average();
                var sc = DashboardLogic.GetSportColor(grp.Key);
                AppendRtf("  ● ", 10.5f, true, Color.FromArgb(sc.R, sc.G, sc.B));
                AppendRtf($"{grp.Key,-14}", 10f, true, rtbSummary.ForeColor);
                AppendRtf($" {grp.Count(),3} {(grp.Count() == 1 ? "session " : "sessions")}  │  {grp.Sum(x => x.DistanceMiles) * df,7:F2} {su}  │  Avg HR: {(sHr > 0 ? $"{sHr:F0} bpm" : "--")}\n", 10f, false, gray);
            }

            UpdateGoalsKpiAndSummary(null);
        }

        /// <summary>
        /// Appends styled text to <c>rtbSummary</c>.
        /// </summary>
        private void AppendRtf(string text, float size, bool bold, Color color) {
            rtbSummary.SelectionStart = rtbSummary.TextLength;
            rtbSummary.SelectionLength = 0;
            rtbSummary.SelectionFont = new Font("Consolas", size, bold ? FontStyle.Bold : FontStyle.Regular);
            rtbSummary.SelectionColor = color;
            rtbSummary.AppendText(text);
        }

        /// <summary>
        /// Updates the SPORT GOALS KPI card and renders color-coded goal progress bars in <c>rtbSummary</c>.
        /// </summary>
        /// <param name="builder">Unused optional builder kept for signature compatibility.</param>
        private void UpdateGoalsKpiAndSummary(StringBuilder? builder) {
            var ds = WorkoutHelper.Load();
            double df = isMetricUnits ? MilesToKm : 1.0, sf = isMetricUnits ? 1609.344 : 1760.0;
            string du = isMetricUnits ? "km" : "mi", su = isMetricUnits ? "m" : "yd";
            var goals = new (string Name, double Wk, double Yr, bool IsSwim)[] {
                ("Run", ds.WeeklyMileageGoal, ds.AnnualMileageGoal, false),
                ("Bike", ds.WeeklyBikeGoal, ds.AnnualBikeGoal, false),
                ("Swim", ds.WeeklySwimGoal, ds.AnnualSwimGoal, true),
                ("Walk", ds.WeeklyWalkGoal, ds.AnnualWalkGoal, false),
                ("Hike", ds.WeeklyHikeGoal, ds.AnnualHikeGoal, false)
            };
            var activeGoals = goals.Where(g => g.Wk > 0 || g.Yr > 0 || (ds.ActiveGoalDisciplines != null && ds.ActiveGoalDisciplines.Contains(g.Name, StringComparer.OrdinalIgnoreCase))).ToList();
            var kpiParts = new List<string>();
            var tipLines = new List<string> { "Weekly & Annual Sport Goals (Click to edit):" };

            if(activeGoals.Count > 0 && filteredWorkouts.Count > 0)
                AppendRtf("\nWEEKLY & ANNUAL SPORT GOALS\n", 10.5f, true, Color.FromArgb(37, 99, 235));

            foreach(var g in activeGoals) {
                double f = g.IsSwim ? sf : df;
                string u = g.IsSwim ? su : du;
                var prog = DashboardLogic.CalculateSportMileageGoalProgress(allWorkouts, g.Name, g.Wk, g.Yr, DateTime.Today);
                string wkStr = g.Wk > 0 ? $"{prog.CurrentWeekMiles * f:F1}/{g.Wk * f:F1} {u} ({prog.WeeklyPercent:F0}%)" : $"{prog.CurrentWeekMiles * f:F1} {u}";
                string yrStr = g.Yr > 0 ? $"{prog.CurrentYearMiles * f:F0}/{g.Yr * f:F0} {u} ({prog.AnnualPercent:F0}%)" : $"{prog.CurrentYearMiles * f:F0} {u}";

                if(g.Wk > 0 && (g.Name == "Run" || g.Name == "Bike" || g.Name == "Swim"))
                    kpiParts.Add($"{g.Name} {prog.WeeklyPercent:F0}%");
                tipLines.Add($"• {g.Name}: Wk {wkStr}  |  Yr {yrStr}");

                if(filteredWorkouts.Count > 0) {
                    var rawSportColor = DashboardLogic.GetSportColor(g.Name);
                    Color sportColor = System.Drawing.Color.FromArgb(rawSportColor.R, rawSportColor.G, rawSportColor.B);
                    Color green = Color.FromArgb(16, 185, 129);
                    AppendRtf("  ● ", 10.5f, true, sportColor);
                    AppendRtf($"{g.Name,-6} ", 10f, true, rtbSummary.ForeColor);
                    AppendRtf("Wk ", 9.5f, false, Color.Gray);
                    AppendRtf(MakeBar(prog.WeeklyPercent, g.Wk > 0) + " ", 9.5f, false, prog.WeeklyPercent >= 100 ? green : sportColor);
                    AppendRtf($"{wkStr,-22}  ", 9.5f, true, rtbSummary.ForeColor);
                    AppendRtf("Yr ", 9.5f, false, Color.Gray);
                    AppendRtf(MakeBar(prog.AnnualPercent, g.Yr > 0) + " ", 9.5f, false, prog.AnnualPercent >= 100 ? green : sportColor);
                    AppendRtf($"{yrStr}\n", 9.5f, true, rtbSummary.ForeColor);
                }
            }

            lblKpiGoalsValue.Text = kpiParts.Count > 0 ? string.Join(" • ", kpiParts) : (activeGoals.Count > 0 ? $"{activeGoals.Count} Active" : "Set Goals");
            string fullTip = string.Join("\n", tipLines);
            kpiGoalsTip.SetToolTip(lblKpiGoalsValue, fullTip);

            if(lblKpiGoalsValue.Parent != null)
                kpiGoalsTip.SetToolTip(lblKpiGoalsValue.Parent, fullTip);
        }

        /// <summary>
        /// Builds a 10-block visual progress bar string for a percentage value.
        /// </summary>
        /// <param name="percent">Completion percentage.</param>
        /// <param name="hasGoal">True if a target goal is configured.</param>
        /// <returns>A 10-character Unicode progress bar.</returns>
        private static string MakeBar(double percent, bool hasGoal) {
            if(!hasGoal)
                return "──────────";

            int filled = Math.Clamp((int)Math.Round(percent / 10.0), 0, 10);
            return new string('█', filled) + new string('░', 10 - filled);
        }

        /// <summary>
        /// Executes the <c>RefreshSportDropdown</c> operation.
        /// </summary>
        private void RefreshSportDropdown() {
            string previousSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";
            cmbSport.Items.Clear();
            cmbSport.Items.Add("All Activities");

            foreach(string sport in allWorkouts.Select(w => w.Sport).Distinct().OrderBy(s => s))
                cmbSport.Items.Add(sport);

            int idx = cmbSport.Items.IndexOf(previousSport);
            cmbSport.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }
}

