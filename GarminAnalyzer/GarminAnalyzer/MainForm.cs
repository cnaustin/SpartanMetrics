// ============================================================================
// File:        MainForm.cs
// Project:     GarminAnalyzer
// Author:      Christina Austin
// Date:        December 19, 2026
// Description: Code-behind logic for the MainForm Windows Forms dashboard.
//              Handles asynchronous startup loading of Garmin .FIT files,
//              dynamic filtering by sport/date/distance, multi-style ScottPlot
//              visualizations (Bar, Line, Area, Scatter, Donut, and Weekly
//              Stacked Volume), persistent multi-theme support (Miami Dolphins,
//              Arizona Cardinals, New England Patriots, AEK Athens F.C., Light,
//              and Dark) with Windows DWM dark title bars, summary reporting,
//              and Excel export triggers.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial dashboard UI logic, filters, and plots.
// 2026-12-19   Christina Austin  Added sport-specific color coding, metric unit
//                                selector (Miles/Km/Minutes), and chart styles.
// 2026-12-19   Christina Austin  Added persistent Dark Mode with DWM title bar,
//                                Donut and Weekly Stacked charts, camelCase
//                                naming, and full XML documentation comments.
// 2026-12-20   Christina Austin  Batched GPS HR zone lines, activated elevation
//                                crosshair, fixed Excel filter wildcard, and
//                                extended themes to dialogs.
// 2026-12-20   Christina Austin  Adjusted Miami Dolphins orange, added Arizona
//                                Cardinals, New England Patriots, and AEK Athens
//                                F.C. themes, and added top-right theme label.
// ============================================================================
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GarminAnalyzer.GarminFitReader;

using WorkoutList = System.Collections.Generic.List<GarminAnalyzer.WorkoutSummary>;
using GpsPointList = System.Collections.Generic.List<GarminAnalyzer.GarminFitReader.GpsPoint>;
using DateList = System.Collections.Generic.List<System.DateTime>;
using DateReadOnlyList = System.Collections.Generic.IReadOnlyList<System.DateTime>;
using StringList = System.Collections.Generic.List<string>;
using TickList = System.Collections.Generic.List<ScottPlot.Tick>;
using BarList = System.Collections.Generic.List<ScottPlot.Bar>;
using PieSliceList = System.Collections.Generic.List<ScottPlot.PieSlice>;

namespace GarminAnalyzer {
    /// <summary>
    /// Supported visual color themes for the GarminAnalyzer dashboard.
    /// </summary>
    internal enum AppTheme {
        MiamiDolphins,
        ArizonaCardinals,
        NewEnglandPatriots,
        AekAthens,
        Light,
        Dark
    }

    /// <summary>
    /// Encapsulates all color values for an <see cref="AppTheme"/> across forms, toolbars, cards, grids, and charts.
    /// </summary>
    internal sealed class ThemePalette {
        public required string DisplayName {
            get; init;
        }
        public required bool UseDarkTitleBar {
            get; init;
        }
        public required bool WhiteSelectionText {
            get; init;
        }
        public required System.Drawing.Color FormBg {
            get; init;
        }
        public required System.Drawing.Color PanelBg {
            get; init;
        }
        public required System.Drawing.Color MenuBg {
            get; init;
        }
        public required System.Drawing.Color PanelTextFg {
            get; init;
        }
        public required System.Drawing.Color ControlBg {
            get; init;
        }
        public required System.Drawing.Color CardBg {
            get; init;
        }
        public required System.Drawing.Color AltRowBg {
            get; init;
        }
        public required System.Drawing.Color TextFg {
            get; init;
        }
        public required System.Drawing.Color MutedFg {
            get; init;
        }
        public required System.Drawing.Color GridColor {
            get; init;
        }
        public required System.Drawing.Color HeaderBg {
            get; init;
        }
        public required System.Drawing.Color SelectionBg {
            get; init;
        }
        public required System.Drawing.Color PrimaryAccent {
            get; init;
        }
        public required System.Drawing.Color SecondaryAccent {
            get; init;
        }
        public required System.Drawing.Color MenuHoverBg {
            get; init;
        }
        public required string PlotFigureHex {
            get; init;
        }
        public required string PlotDataHex {
            get; init;
        }
        public required string PlotAxisHex {
            get; init;
        }
        public required string PlotGridHex {
            get; init;
        }
        public required string PlotLegendBgHex {
            get; init;
        }
        public required string PlotLegendFontHex {
            get; init;
        }
        public required string PlotLegendOutlineHex {
            get; init;
        }

        /// <summary>
        /// Returns the complete color palette for the specified <see cref="AppTheme"/>.
        /// </summary>
        public static ThemePalette Get(AppTheme theme) {
            return theme switch {
            AppTheme.MiamiDolphins => new ThemePalette {
                DisplayName = "Miami Dolphins",
                UseDarkTitleBar = false,
                WhiteSelectionText = true,
                FormBg = System.Drawing.Color.FromArgb(242, 250, 250),
                PanelBg = System.Drawing.Color.FromArgb(0, 142, 151),
                MenuBg = System.Drawing.Color.FromArgb(0, 87, 120),
                PanelTextFg = System.Drawing.Color.White,
                ControlBg = System.Drawing.Color.White,
                CardBg = System.Drawing.Color.White,
                AltRowBg = System.Drawing.Color.FromArgb(230, 245, 246),
                TextFg = System.Drawing.Color.FromArgb(0, 64, 88),
                MutedFg = System.Drawing.Color.FromArgb(0, 115, 125),
                GridColor = System.Drawing.Color.FromArgb(180, 222, 225),
                HeaderBg = System.Drawing.Color.FromArgb(0, 87, 120),
                SelectionBg = System.Drawing.Color.FromArgb(255, 122, 0),
                PrimaryAccent = System.Drawing.Color.FromArgb(255, 122, 0),
                SecondaryAccent = System.Drawing.Color.FromArgb(0, 87, 120),
                MenuHoverBg = System.Drawing.Color.FromArgb(224, 244, 245),
                PlotFigureHex = "#F2FAFA",
                PlotDataHex = "#FFFFFF",
                PlotAxisHex = "#005778",
                PlotGridHex = "#CBE8EA",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#004058",
                PlotLegendOutlineHex = "#008E97"
            },
            AppTheme.ArizonaCardinals => new ThemePalette {
                DisplayName = "Arizona Cardinals",
                UseDarkTitleBar = false,
                WhiteSelectionText = true,
                FormBg = System.Drawing.Color.FromArgb(252, 246, 247),
                PanelBg = System.Drawing.Color.FromArgb(151, 35, 63),
                MenuBg = System.Drawing.Color.FromArgb(24, 24, 28),
                PanelTextFg = System.Drawing.Color.White,
                ControlBg = System.Drawing.Color.White,
                CardBg = System.Drawing.Color.White,
                AltRowBg = System.Drawing.Color.FromArgb(247, 234, 237),
                TextFg = System.Drawing.Color.FromArgb(35, 20, 25),
                MutedFg = System.Drawing.Color.FromArgb(125, 45, 65),
                GridColor = System.Drawing.Color.FromArgb(228, 192, 200),
                HeaderBg = System.Drawing.Color.FromArgb(24, 24, 28),
                SelectionBg = System.Drawing.Color.FromArgb(151, 35, 63),
                PrimaryAccent = System.Drawing.Color.FromArgb(255, 182, 18),
                SecondaryAccent = System.Drawing.Color.FromArgb(24, 24, 28),
                MenuHoverBg = System.Drawing.Color.FromArgb(248, 228, 233),
                PlotFigureHex = "#FCF6F7",
                PlotDataHex = "#FFFFFF",
                PlotAxisHex = "#97233F",
                PlotGridHex = "#EED5DB",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#231419",
                PlotLegendOutlineHex = "#97233F"
            },
            AppTheme.NewEnglandPatriots => new ThemePalette {
                DisplayName = "New England Patriots",
                UseDarkTitleBar = false,
                WhiteSelectionText = true,
                FormBg = System.Drawing.Color.FromArgb(244, 247, 251),
                PanelBg = System.Drawing.Color.FromArgb(0, 34, 68),
                MenuBg = System.Drawing.Color.FromArgb(198, 12, 48),
                PanelTextFg = System.Drawing.Color.White,
                ControlBg = System.Drawing.Color.White,
                CardBg = System.Drawing.Color.White,
                AltRowBg = System.Drawing.Color.FromArgb(232, 238, 246),
                TextFg = System.Drawing.Color.FromArgb(0, 34, 68),
                MutedFg = System.Drawing.Color.FromArgb(90, 104, 122),
                GridColor = System.Drawing.Color.FromArgb(195, 206, 220),
                HeaderBg = System.Drawing.Color.FromArgb(0, 34, 68),
                SelectionBg = System.Drawing.Color.FromArgb(198, 12, 48),
                PrimaryAccent = System.Drawing.Color.FromArgb(198, 12, 48),
                SecondaryAccent = System.Drawing.Color.FromArgb(0, 56, 112),
                MenuHoverBg = System.Drawing.Color.FromArgb(230, 238, 248),
                PlotFigureHex = "#F4F7FB",
                PlotDataHex = "#FFFFFF",
                PlotAxisHex = "#002244",
                PlotGridHex = "#D5DFEC",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#002244",
                PlotLegendOutlineHex = "#C60C30"
            },
                AppTheme.AekAthens => new ThemePalette {
                    DisplayName = "AEK Athens F.C.",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = false,
                    FormBg = System.Drawing.Color.FromArgb(26, 26, 26),
                    PanelBg = System.Drawing.Color.FromArgb(18, 18, 18),
                    MenuBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(42, 42, 42),
                    CardBg = System.Drawing.Color.FromArgb(36, 36, 36),
                    AltRowBg = System.Drawing.Color.FromArgb(34, 34, 34),
                    TextFg = System.Drawing.Color.FromArgb(245, 245, 245),
                    MutedFg = System.Drawing.Color.FromArgb(253, 185, 19),
                    GridColor = System.Drawing.Color.FromArgb(72, 66, 45),
                    HeaderBg = System.Drawing.Color.FromArgb(15, 15, 15),
                    SelectionBg = System.Drawing.Color.FromArgb(253, 185, 19),
                    PrimaryAccent = System.Drawing.Color.FromArgb(253, 185, 19),
                    SecondaryAccent = System.Drawing.Color.FromArgb(48, 48, 48),
                    MenuHoverBg = System.Drawing.Color.FromArgb(70, 58, 20),
                    PlotFigureHex = "#1A1A1A",
                    PlotDataHex = "#242424",
                    PlotAxisHex = "#FDB913",
                    PlotGridHex = "#3E3A2C",
                    PlotLegendBgHex = "#262626",
                    PlotLegendFontHex = "#F5F5F5",
                    PlotLegendOutlineHex = "#FDB913"
                },
                AppTheme.Dark => new ThemePalette {
                    DisplayName = "Dark",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = System.Drawing.Color.FromArgb(60, 60, 60),
                    PanelBg = System.Drawing.Color.FromArgb(70, 70, 70),
                    MenuBg = System.Drawing.Color.FromArgb(68, 68, 68),
                    PanelTextFg = System.Drawing.Color.White,
                    ControlBg = System.Drawing.Color.FromArgb(82, 82, 82),
                    CardBg = System.Drawing.Color.FromArgb(72, 72, 72),
                    AltRowBg = System.Drawing.Color.FromArgb(66, 66, 66),
                    TextFg = System.Drawing.Color.FromArgb(242, 242, 242),
                    MutedFg = System.Drawing.Color.FromArgb(180, 180, 180),
                    GridColor = System.Drawing.Color.FromArgb(95, 95, 95),
                    HeaderBg = System.Drawing.Color.FromArgb(78, 78, 78),
                    SelectionBg = System.Drawing.Color.FromArgb(95, 95, 95),
                    PrimaryAccent = System.Drawing.Color.FromArgb(40, 167, 69),
                    SecondaryAccent = System.Drawing.Color.FromArgb(30, 115, 215),
                    MenuHoverBg = System.Drawing.Color.FromArgb(90, 90, 90),
                    PlotFigureHex = "#3C3C3C",
                    PlotDataHex = "#444444",
                    PlotAxisHex = "#E4E4E4",
                    PlotGridHex = "#585858",
                    PlotLegendBgHex = "#4A4A4A",
                    PlotLegendFontHex = "#F2F2F2",
                    PlotLegendOutlineHex = "#686868"
                },
                _ => new ThemePalette {
                    DisplayName = "Light",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = false,
                    FormBg = System.Drawing.Color.White,
                    PanelBg = System.Drawing.Color.FromArgb(240, 244, 248),
                    MenuBg = System.Drawing.Color.FromArgb(245, 247, 250),
                    PanelTextFg = System.Drawing.Color.FromArgb(25, 28, 34),
                    ControlBg = System.Drawing.Color.White,
                    CardBg = System.Drawing.Color.White,
                    AltRowBg = System.Drawing.Color.FromArgb(245, 248, 252),
                    TextFg = System.Drawing.Color.FromArgb(25, 28, 34),
                    MutedFg = System.Drawing.Color.FromArgb(100, 110, 125),
                    GridColor = System.Drawing.Color.LightGray,
                    HeaderBg = System.Drawing.Color.FromArgb(31, 78, 120),
                    SelectionBg = System.Drawing.Color.FromArgb(204, 224, 245),
                    PrimaryAccent = System.Drawing.Color.FromArgb(40, 167, 69),
                    SecondaryAccent = System.Drawing.Color.FromArgb(30, 115, 215),
                    MenuHoverBg = System.Drawing.Color.FromArgb(230, 240, 255),
                    PlotFigureHex = "#FFFFFF",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#000000",
                    PlotGridHex = "#E5E7EB",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#000000",
                    PlotLegendOutlineHex = "#D3D3D3"
                }
            };
        }
    }
    /// 
    /// Main Windows Forms dashboard for loading, filtering, charting, and exporting Garmin workout data.
    /// 
    public partial class MainForm : Form {
        private System.Threading.CancellationTokenSource? selectionDebounceCts;
        private WorkoutSummary? currentSelectedWorkout;
        private WorkoutDetails? currentSelectedDetails;
        private ScottPlot.Plottables.Crosshair? elevationCrosshair;
        private ScottPlot.Plottables.Marker? gpsHoverMarker;
        private WorkoutList chronologicalWorkouts = new();
        /// 
        /// Default directory path scanned automatically on application startup.
        /// 
        private const string DefaultFitFolder = @"C:\Users\cnaus\Store and Go\Software Projects\Garmin Analyzer\GarminAnalyzer";
        /// 
        /// Desktop Window Manager attribute ID for enabling dark title bars on Windows 10/11.
        /// 
        private const int DwmwaUseImmersiveDarkMode = 20;
        /// 
        /// Complete collection of workouts loaded from the selected FIT folder.
        /// 
        private WorkoutList allWorkouts = new();
        /// 
        /// Preset date range selector replacing the minimum distance filter control.
        /// 
        private ComboBox cmbDatePreset = new();
        /// 
        /// Top application menu bar providing Themes, Help, and About sections.
        /// 
        private MenuStrip mainMenuStrip = new();
        /// 
        /// Right-aligned label in the top menu bar displaying the currently active theme name.
        /// 
        private ToolStripLabel lblActiveThemeBadge = new();
        /// 
        /// Container panel hosting the KPI summary cards directly above the workout grid.
        /// 
        private Panel pnlKpiStrip = new();
        private System.Windows.Forms.Label lblKpiMilesValue = new();
        private System.Windows.Forms.Label lblKpiWorkoutsValue = new();
        private System.Windows.Forms.Label lblKpiTimeValue = new();
        private System.Windows.Forms.Label lblKpiElevationValue = new();
        private System.Windows.Forms.Label lblKpiAvgHrValue = new();
        /// 
        /// Subset of workouts matching the currently active UI filters.
        /// 
        private WorkoutList filteredWorkouts = new();
        /// 
        /// File path used to persist the user's selected color theme across sessions.
        /// 
        private static readonly string ThemeConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GarminAnalyzer",
        "theme.txt");
        /// 
        /// Tracks the currently active color theme (defaults to Miami Dolphins).
        /// 
        private AppTheme currentTheme = AppTheme.MiamiDolphins;
        private ToolStripMenuItem menuThemeDolphins = new();
        private ToolStripMenuItem menuThemeCardinals = new();
        private ToolStripMenuItem menuThemePatriots = new();
        private ToolStripMenuItem menuThemeAek = new();
        private ToolStripMenuItem menuThemeLight = new();
        private ToolStripMenuItem menuThemeDark = new();
        /// 
        /// Sets a Desktop Window Manager (DWM) attribute on the specified window handle.
        /// 
        /// The window handle.
        /// The DWM window attribute identifier.
        /// The attribute value to apply.
        /// The byte size of the attribute value.
        /// Zero if successful; otherwise, an HRESULT error code.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        /// 
        /// Initializes a new instance of the MainForm class.
        /// 
        public MainForm() {
            InitializeComponent();
            var workArea = Screen.FromControl(this).WorkingArea;
            int targetWidth = Math.Min(1760, (int)(workArea.Width * 0.98));
            int targetHeight = Math.Min(1080, (int)(workArea.Height * 0.98));
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new System.Drawing.Size(targetWidth, targetHeight);
            this.Location = new System.Drawing.Point(
            workArea.Left + (workArea.Width - targetWidth) / 2,
            workArea.Top + (workArea.Height - targetHeight) / 2);
            this.MinimumSize = new System.Drawing.Size(1280, 780);
            ApplyCustomAppIcon();
            InitializeMenuStrip();
            InitializeKpiCards();
            InitializeDatePresetControl();
            ConfigureGrid();
            plotElevation.MouseMove += plotElevation_MouseMove;
            plotElevation.MouseLeave += (s, e) => HideChartCrosshair(plotElevation, elevationCrosshair);
            currentTheme = LoadThemePreference();
            chkDarkMode.Checked = currentTheme == AppTheme.Dark;
            ApplyTheme(currentTheme);
            this.Shown += MainForm_Shown;
        }
        /// 
        /// Selects, persists, and applies the chosen application color theme.
        /// 
        /// The AppTheme to activate.
        private void SelectTheme(AppTheme theme) {
            currentTheme = theme;
            SaveThemePreference(theme);
            chkDarkMode.CheckedChanged -= chkDarkMode_CheckedChanged;
            chkDarkMode.Checked = theme == AppTheme.Dark;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
            ApplyTheme(theme);
            UpdateCharts();
        }
        /// 
        /// Reads the saved theme preference from local application data, defaulting to Miami Dolphins.
        /// 
        /// The persisted AppTheme or AppTheme.MiamiDolphins.
        private static AppTheme LoadThemePreference() {
            try {
                if(File.Exists(ThemeConfigPath)) {
                    string saved = File.ReadAllText(ThemeConfigPath).Trim();
                    if(Enum.TryParse(saved, true, out AppTheme parsed))
                        return parsed;
                }
            }
            catch {
            }
            return AppTheme.MiamiDolphins;
        }
        /// 
        /// Saves the user's selected color theme to local application data.
        /// 
        /// The AppTheme to persist.
        private static void SaveThemePreference(AppTheme theme) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(ThemeConfigPath)!);
                File.WriteAllText(ThemeConfigPath, theme.ToString());
            }
            catch {
            }
        }
        /// 
        /// Extracts the embedded application icon from the executable and assigns it to the form title bar and taskbar.
        /// 
        private void ApplyCustomAppIcon() {
            try {
                System.Drawing.Icon? exeIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if(exeIcon != null)
                    this.Icon = exeIcon;
            }
            catch {
            }
        }
        /// 
        /// Replaces the Designer's numMinDistance control with a compact date preset dropdown
        /// and reflows the toolbar controls by type so Apply Filter, Export Excel, and Dark Mode never overlap.
        /// 
        private void InitializeDatePresetControl() {
            System.Drawing.Point presetLocation = numMinDistance.Location;
            System.Windows.Forms.Label? rangeLabel = null;
            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl && lbl.Text.Contains("Min", StringComparison.OrdinalIgnoreCase)) {
                    lbl.Text = "Range:";
                    rangeLabel = lbl;
                    break;
                }
            }
            int newWidth = 102;
            cmbDatePreset = new ComboBox {
                Name = "cmbDatePreset",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = presetLocation,
                Size = new System.Drawing.Size(newWidth, numMinDistance.Height),
                Font = numMinDistance.Font,
                TabIndex = numMinDistance.TabIndex
            };
            cmbDatePreset.Items.Add("This Week");
            cmbDatePreset.Items.Add("Last 30 Days");
            cmbDatePreset.Items.Add("All Time");
            cmbDatePreset.SelectedIndex = 0;
            cmbDatePreset.SelectedIndexChanged += cmbDatePreset_SelectedIndexChanged;
            numMinDistance.Visible = false;
            pnlTop.Controls.Add(cmbDatePreset);
            cmbDatePreset.BringToFront();
            var topLabels = new System.Collections.Generic.List<System.Windows.Forms.Label>();
            var bottomControls = new System.Collections.Generic.List<System.Windows.Forms.Control>();
            foreach(Control ctrl in pnlTop.Controls) {
                if(ctrl is System.Windows.Forms.Label lbl) {
                    if(lbl != rangeLabel && lbl.Left >= numMinDistance.Left)
                        topLabels.Add(lbl);
                }
                else if(ctrl != numMinDistance && ctrl != cmbDatePreset && ctrl != chkDarkMode && ctrl.Left >= numMinDistance.Left) {
                    bottomControls.Add(ctrl);
                }
            }
            topLabels.Sort((a, b) => a.Left.CompareTo(b.Left));
            bottomControls.Sort((a, b) => a.Left.CompareTo(b.Left));
            int currentLeft = cmbDatePreset.Right + 10;
            for(int i = 0; i < bottomControls.Count; i++) {
                Control ctrl = bottomControls.ElementAt(i);
                if(ctrl is ComboBox && ctrl.Width > 125)
                    ctrl.Width = 125;
                ctrl.Left = currentLeft;
                if(ctrl is ComboBox && i < topLabels.Count)
                    topLabels.ElementAt(i).Left = ctrl.Left;
                currentLeft = ctrl.Right + 8;
            }
            chkDarkMode.AutoSize = true;
            chkDarkMode.Left = currentLeft + 6;
            chkDarkMode.Top = cmbDatePreset.Top + (cmbDatePreset.Height - chkDarkMode.Height) / 2;
            chkDarkMode.BringToFront();
        }
        /// 
        /// Updates the start and end date pickers and refreshes the dashboard when a date preset is selected.
        /// 
        /// The event source.
        /// Event arguments.
        private void cmbDatePreset_SelectedIndexChanged(object? sender, EventArgs e) {
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }
        /// 
        /// Sets dtpStart and dtpEnd according to the specified preset name.
        /// 
        /// The preset label ("This Week", "Last 30 Days", or "All Time").
        private void ApplyDatePreset(string preset) {
            DateTime today = DateTime.Today;
            switch(preset) {
                case "Last 30 Days":
                    dtpStart.Value = today.AddDays(-29);
                    dtpEnd.Value = today;
                    break;
                case "All Time":
                    if(allWorkouts.Count > 0) {
                        dtpStart.Value = allWorkouts.Min(w => w.Date).Date;
                        dtpEnd.Value = allWorkouts.Max(w => w.Date).Date;
                    }
                    break;
                case "This Week":
                default:
                    int daysSinceMonday = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    DateTime currentWeekMonday = today.AddDays(-daysSinceMonday);
                    dtpStart.Value = currentWeekMonday;
                    dtpEnd.Value = currentWeekMonday.AddDays(6);
                    break;
            }
        }
        /// 
        /// Creates a row of five KPI summary cards docked directly beneath the top filter toolbar.
        /// 
        private void InitializeKpiCards() {
            pnlKpiStrip = new Panel {
                Name = "pnlKpiStrip",
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(12, 8, 12, 8)
            };
            var table = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            for(int i = 0; i < 5; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            table.Controls.Add(CreateKpiCard("TOTAL DISTANCE", "0.00 mi", System.Drawing.Color.FromArgb(46, 160, 67), out lblKpiMilesValue), 0, 0);
            table.Controls.Add(CreateKpiCard("WORKOUTS", "0", System.Drawing.Color.FromArgb(56, 139, 253), out lblKpiWorkoutsValue), 1, 0);
            table.Controls.Add(CreateKpiCard("MOVING TIME", "0h 0m", System.Drawing.Color.FromArgb(163, 113, 247), out lblKpiTimeValue), 2, 0);
            table.Controls.Add(CreateKpiCard("TOTAL ELEVATION", "0 ft", System.Drawing.Color.FromArgb(219, 109, 40), out lblKpiElevationValue), 3, 0);
            table.Controls.Add(CreateKpiCard("AVG HEART RATE", "-- bpm", System.Drawing.Color.FromArgb(218, 54, 51), out lblKpiAvgHrValue), 4, 0);
            pnlKpiStrip.Controls.Add(table);
            this.Controls.Add(pnlKpiStrip);
            mainMenuStrip.SendToBack();
            pnlTop.BringToFront();
            pnlKpiStrip.BringToFront();
            splitMain.BringToFront();
        }
        /// 
        /// Builds an individual KPI card panel with a colored left accent bar, uppercase title, and bold metric value.
        /// 
        private static Panel CreateKpiCard(
        string title,
        string initialValue,
        System.Drawing.Color accentColor,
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
                Font = new System.Drawing.Font("Segoe UI", 7.75f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(14, 8),
                AutoSize = true,
                Tag = "KpiTitle"
            };
            valueLabel = new System.Windows.Forms.Label {
                Text = initialValue,
                Font = new System.Drawing.Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(13, 25),
                AutoSize = true,
                Tag = "KpiValue"
            };
            card.Controls.Add(accentBar);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }
        /// 
        /// Refreshes all five KPI summary cards using the currently filtered workouts.
        /// 
        private void UpdateKpiCards() {
            if(filteredWorkouts.Count == 0) {
                lblKpiMilesValue.Text = "0.00 mi";
                lblKpiWorkoutsValue.Text = "0";
                lblKpiTimeValue.Text = "0h 0m";
                lblKpiElevationValue.Text = "0 ft";
                lblKpiAvgHrValue.Text = "-- bpm";
                return;
            }
            double totalMiles = filteredWorkouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            int totalAscent = filteredWorkouts.Sum(w => w.TotalAscentFeet);
            double avgHr = filteredWorkouts
            .Where(w => w.AvgHeartRate > 0)
            .Select(w => (double)w.AvgHeartRate)
            .DefaultIfEmpty(0)
            .Average();
            lblKpiMilesValue.Text = $"{totalMiles:F2} mi";
            lblKpiWorkoutsValue.Text = $"{filteredWorkouts.Count}";
            lblKpiTimeValue.Text = $"{(int)totalTime.TotalHours}h {totalTime.Minutes}m";
            lblKpiElevationValue.Text = $"{totalAscent:N0} ft";
            lblKpiAvgHrValue.Text = avgHr > 0 ? $"{avgHr:F0} bpm" : "-- bpm";
        }
        /// 
        /// Applies dark or light styling to the native Windows title bar via DWM.
        /// 
        /// Indicates whether to enable the dark title bar.
        private void ApplyDarkTitleBar(bool dark) {
            if(IsHandleCreated) {
                int useDark = dark ? 1 : 0;
                DwmSetWindowAttribute(this.Handle, DwmwaUseImmersiveDarkMode, ref useDark, sizeof(int));
            }
        }
        private void chkDarkMode_CheckedChanged(object? sender, EventArgs e) =>
        SelectTheme(chkDarkMode.Checked ? AppTheme.Dark : AppTheme.MiamiDolphins);
        private async void MainForm_Shown(object? sender, EventArgs e) {
            ApplyDarkTitleBar(ThemePalette.Get(currentTheme).UseDarkTitleBar);
            if(Directory.Exists(DefaultFitFolder))
                await LoadWorkoutsAsync(DefaultFitFolder);
        }
        /// 
        /// Applies the selected color theme palette to all controls, menus, grids, KPI cards, and charts.
        /// 
        /// The AppTheme to apply.
        private void ApplyTheme(AppTheme theme) {
            ThemePalette palette = ThemePalette.Get(theme);
            bool isThemed = theme != AppTheme.Light && theme != AppTheme.Dark;
            ApplyDarkTitleBar(palette.UseDarkTitleBar);
            menuThemeDolphins.Checked = theme == AppTheme.MiamiDolphins;
            menuThemeCardinals.Checked = theme == AppTheme.ArizonaCardinals;
            menuThemePatriots.Checked = theme == AppTheme.NewEnglandPatriots;
            menuThemeAek.Checked = theme == AppTheme.AekAthens;
            menuThemeLight.Checked = theme == AppTheme.Light;
            menuThemeDark.Checked = theme == AppTheme.Dark;
            this.BackColor = palette.FormBg;
            this.ForeColor = palette.TextFg;
            splitMain.BackColor = palette.GridColor;
            splitGps.BackColor = palette.GridColor;
            // MenuStrip & top-right active theme badge styling
            mainMenuStrip.Renderer = new ToolStripProfessionalRenderer(new ThemedMenuColorTable(theme));
            mainMenuStrip.BackColor = palette.MenuBg;
            System.Drawing.Color menuBarTextFg = theme == AppTheme.AekAthens
            ? System.Drawing.Color.FromArgb(18, 18, 18)
            : palette.PanelTextFg;
            mainMenuStrip.ForeColor = menuBarTextFg;
            lblActiveThemeBadge.Text = $"Theme: {palette.DisplayName}";
            lblActiveThemeBadge.ForeColor = menuBarTextFg;
            foreach(ToolStripItem item in mainMenuStrip.Items) {
                item.ForeColor = menuBarTextFg;
                if(item is ToolStripMenuItem topItem) {
                    foreach(ToolStripItem subItem in topItem.DropDownItems) {
                        subItem.BackColor = palette.ControlBg;
                        subItem.ForeColor = palette.TextFg;
                    }
                }
            }
            // Top filter toolbar styling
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
                    btn.FlatAppearance.BorderColor = isThemed ? palette.SecondaryAccent : palette.GridColor;
                    btn.Cursor = Cursors.Hand;
                    if(btn == btnApplyFilter) {
                        btn.BackColor = palette.PrimaryAccent;
                        btn.ForeColor = theme == AppTheme.AekAthens
                        ? System.Drawing.Color.FromArgb(18, 18, 18)
                        : System.Drawing.Color.White;
                    }
                    else if(btn == btnExportExcel) {
                        btn.BackColor = palette.SecondaryAccent;
                        btn.ForeColor = System.Drawing.Color.White;
                    }
                    else {
                        btn.BackColor = isThemed ? palette.SecondaryAccent : palette.ControlBg;
                        btn.ForeColor = isThemed ? System.Drawing.Color.White : palette.TextFg;
                    }
                }
            }
            // KPI Cards styling
            pnlKpiStrip.BackColor = palette.FormBg;
            foreach(Control stripChild in pnlKpiStrip.Controls) {
                if(stripChild is TableLayoutPanel kpiTable) {
                    foreach(Control card in kpiTable.Controls) {
                        card.BackColor = palette.CardBg;
                        foreach(Control child in card.Controls) {
                            if(child is System.Windows.Forms.Label lbl)
                                lbl.ForeColor = lbl.Tag?.ToString() == "KpiTitle" ? palette.MutedFg : palette.TextFg;
                            else if(child is Panel accent && accent.Tag?.ToString() == "KpiAccent" && isThemed)
                                accent.BackColor = palette.PrimaryAccent;
                        }
                    }
                }
            }
            // Grids
            StyleDataGridView(dgvWorkouts, palette);
            StyleDataGridView(dgvLaps, palette);
            tabDistance.BackColor = palette.FormBg;
            tabHrPace.BackColor = palette.FormBg;
            tabSummary.BackColor = palette.FormBg;
            tabSportPie.BackColor = palette.FormBg;
            tabWeekly.BackColor = palette.FormBg;
            rtbSummary.BackColor = palette.CardBg;
            rtbSummary.ForeColor = palette.TextFg;
            StylePlot(plotDistance, theme);
            StylePlot(plotHrPace, theme);
            StylePlot(plotSportPie, theme);
            StylePlot(plotWeekly, theme);
        }
        /// 
        /// Applies modern flat styling, row height, and header padding to a DataGridView.
        /// 
        private static void StyleDataGridView(DataGridView grid, ThemePalette palette) {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.BackgroundColor = palette.FormBg;
            grid.GridColor = palette.GridColor;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.DefaultCellStyle.BackColor = palette.FormBg;
            grid.DefaultCellStyle.ForeColor = palette.TextFg;
            grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25f);
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.DefaultCellStyle.SelectionBackColor = palette.SelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = palette.WhiteSelectionText ? System.Drawing.Color.White : System.Drawing.Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
        }
        /// 
        /// Styles an individual ScottPlot control's backgrounds, axes, gridlines, and legend for the active theme.
        /// 
        private void StylePlot(ScottPlot.WinForms.FormsPlot plotControl, AppTheme theme) {
            ThemePalette palette = ThemePalette.Get(theme);
            var plot = plotControl.Plot;
            plot.Benchmark.IsVisible = false;
            plot.FigureBackground.Color = ScottPlot.Color.FromHex(palette.PlotFigureHex);
            plot.DataBackground.Color = ScottPlot.Color.FromHex(palette.PlotDataHex);
            plot.Axes.Color(ScottPlot.Color.FromHex(palette.PlotAxisHex));
            plot.Grid.MajorLineColor = ScottPlot.Color.FromHex(palette.PlotGridHex);
            plot.Legend.BackgroundColor = ScottPlot.Color.FromHex(palette.PlotLegendBgHex);
            plot.Legend.FontColor = ScottPlot.Color.FromHex(palette.PlotLegendFontHex);
            plot.Legend.OutlineColor = ScottPlot.Color.FromHex(palette.PlotLegendOutlineHex);
            plotControl.Refresh();
        }
        /// 
        /// Configures the columns and data bindings for the workout summary DataGridView.
        /// 
        private void ConfigureGrid() {
            dgvWorkouts.AutoGenerateColumns = false;
            dgvWorkouts.Columns.Clear();
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date", DataPropertyName = "Date", DefaultCellStyle = { Format = "yyyy-MM-dd HH:mm" } });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sport", DataPropertyName = "Sport" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Miles", DataPropertyName = "DistanceMiles" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Time", DataPropertyName = "FormattedDuration" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pace", DataPropertyName = "FormattedPace" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg HR", DataPropertyName = "AvgHeartRate" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Max HR", DataPropertyName = "MaxHeartRate" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cadence", DataPropertyName = "AvgCadence" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ascent (ft)", DataPropertyName = "TotalAscentFeet" });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aerobic TE", DataPropertyName = "AerobicTrainingEffect" });
        }
        /// 
        /// Configures the columns for the lap-by-lap splits DataGridView.
        /// 
        private void ConfigureLapsGrid() {
            dgvLaps.AutoGenerateColumns = false;
            dgvLaps.Columns.Clear();
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lap #", DataPropertyName = "LapNumber" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Distance (mi)", DataPropertyName = "DistanceMiles" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Split Time", DataPropertyName = "FormattedDuration" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg Pace", DataPropertyName = "FormattedPace" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg HR (bpm)", DataPropertyName = "AvgHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Max HR (bpm)", DataPropertyName = "MaxHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ascent (ft)", DataPropertyName = "AscentFeet" });
        }
        /// 
        /// Loads lap splits and GPS trackpoints on single-click or arrow-key selection with a 150ms debounce.
        /// 
        private async void dgvWorkouts_SelectionChanged(object? sender, EventArgs e) {
            if(dgvWorkouts.CurrentRow == null || dgvWorkouts.CurrentRow.Index < 0 || dgvWorkouts.CurrentRow.Index >= filteredWorkouts.Count)
                return;
            selectionDebounceCts?.Cancel();
            selectionDebounceCts = new System.Threading.CancellationTokenSource();
            var token = selectionDebounceCts.Token;
            WorkoutSummary selectedWorkout = filteredWorkouts.ElementAt(dgvWorkouts.CurrentRow.Index);
            try {
                await Task.Delay(150, token);
            }
            catch(TaskCanceledException) {
                return;
            }
            WorkoutDetails details = await Task.Run(() => GarminFitReader.LoadWorkoutDetails(selectedWorkout.FullFilePath), token);
            if(token.IsCancellationRequested)
                return;
            currentSelectedWorkout = selectedWorkout;
            currentSelectedDetails = details;
            ConfigureLapsGrid();
            dgvLaps.DataSource = null;
            dgvLaps.DataSource = details.Laps;
            RenderGpsAndElevation(selectedWorkout, details.TrackPoints);
        }
        /// 
        /// Maps an instantaneous heart rate value to a training zone color.
        /// 
        private static ScottPlot.Color GetHeartRateZoneColor(int heartRate) {
            if(heartRate <= 0)
                return ScottPlot.Colors.SteelBlue;
            if(heartRate < 130)
                return ScottPlot.Colors.DodgerBlue;
            if(heartRate < 150)
                return ScottPlot.Colors.LimeGreen;
            if(heartRate < 165)
                return ScottPlot.Colors.Gold;
            if(heartRate < 175)
                return ScottPlot.Colors.DarkOrange;
            return ScottPlot.Colors.Crimson;
        }
        /// 
        /// Renders the heart-rate color-coded GPS coordinate track and interactive elevation profile chart.
        /// 
        private void RenderGpsAndElevation(WorkoutSummary workout, GpsPointList points) {
            plotGpsMap.Plot.Clear();
            plotGpsMap.Plot.Legend.ManualItems.Clear();
            plotElevation.Plot.Clear();
            elevationCrosshair = null;
            gpsHoverMarker = null;
            if(points.Count > 1) {
                var lons = points.Select(p => p.Longitude).ToArray();
                var lats = points.Select(p => p.Latitude).ToArray();
                var miles = points.Select(p => p.CumulativeMiles).ToArray();
                var alts = points.Select(p => p.AltitudeFeet).ToArray();
                int runStart = 0;
                ScottPlot.Color runColor = GetHeartRateZoneColor(points.ElementAt(0).HeartRate);
                for(int i = 1; i < points.Count; i++) {
                    ScottPlot.Color nextColor = GetHeartRateZoneColor(points.ElementAt(i).HeartRate);
                    bool isLastPoint = i == points.Count - 1;
                    if(nextColor != runColor || isLastPoint) {
                        int length = i - runStart + 1;
                        var segLons = new double[length];
                        var segLats = new double[length];
                        Array.Copy(lons, runStart, segLons, 0, length);
                        Array.Copy(lats, runStart, segLats, 0, length);
                        var seg = plotGpsMap.Plot.Add.ScatterLine(segLons, segLats);
                        seg.Color = runColor;
                        seg.LineWidth = 3.0f;
                        if(isLastPoint && nextColor != runColor) {
                            var finalSeg = plotGpsMap.Plot.Add.Line(
                            lons.ElementAt(i - 1), lats.ElementAt(i - 1),
                            lons.ElementAt(i), lats.ElementAt(i));
                            finalSeg.Color = nextColor;
                            finalSeg.LineWidth = 3.0f;
                        }
                        runStart = i;
                        runColor = nextColor;
                    }
                }
                double startLon = lons.First();
                double startLat = lats.First();
                double endLon = lons.Last();
                double endLat = lats.Last();
                var startMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                startMarker.Color = ScottPlot.Colors.LimeGreen;
                startMarker.Size = 11;
                var endMarker = plotGpsMap.Plot.Add.Marker(endLon, endLat);
                endMarker.Color = ScottPlot.Colors.Crimson;
                endMarker.Size = 11;
                gpsHoverMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                gpsHoverMarker.Color = ScottPlot.Colors.Cyan;
                gpsHoverMarker.Size = 12;
                gpsHoverMarker.IsVisible = false;
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "<130 bpm", FillColor = ScottPlot.Colors.DodgerBlue });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "130-149", FillColor = ScottPlot.Colors.LimeGreen });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "150-164", FillColor = ScottPlot.Colors.Gold });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "165-174", FillColor = ScottPlot.Colors.DarkOrange });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "175+ bpm", FillColor = ScottPlot.Colors.Crimson });
                plotGpsMap.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);
                plotGpsMap.Plot.Title($"GPS Route (HR Zones) — {workout.Sport} ({workout.Date:yyyy-MM-dd})");
                plotGpsMap.Plot.XLabel("Longitude (°)");
                plotGpsMap.Plot.YLabel("Latitude (°)");
                var elevLine = plotElevation.Plot.Add.ScatterLine(miles, alts);
                elevLine.Color = ScottPlot.Colors.DodgerBlue;
                elevLine.LineWidth = 2.0f;
                double minAlt = alts.Min();
                var baseline = Enumerable.Repeat(minAlt, alts.Length).ToArray();
                var elevFill = plotElevation.Plot.Add.FillY(miles, alts, baseline);
                elevFill.FillColor = ScottPlot.Colors.DodgerBlue.WithAlpha(0.25);
                elevationCrosshair = plotElevation.Plot.Add.Crosshair(miles.First(), alts.First());
                elevationCrosshair.LineColor = ScottPlot.Colors.OrangeRed;
                elevationCrosshair.IsVisible = false;
                plotElevation.Plot.Title($"Elevation Profile (+{workout.TotalAscentFeet:N0} ft) — Hover to Inspect");
                plotElevation.Plot.XLabel("Distance (Miles)");
                plotElevation.Plot.YLabel("Elevation (ft)");
            }
            else {
                plotGpsMap.Plot.Title("No GPS Data Recorded (Indoor / Stationary Workout)");
                plotElevation.Plot.Title("No Elevation Data Available");
            }
            plotGpsMap.Plot.Axes.AutoScale();
            plotElevation.Plot.Axes.AutoScale();
            StylePlot(plotGpsMap, currentTheme);
            StylePlot(plotElevation, currentTheme);
        }
        /// 
        /// Updates the synced GPS route marker, moves the elevation crosshair, and displays mile, elevation, heart rate, and pace on mouse hover.
        /// 
        private void plotElevation_MouseMove(object? sender, MouseEventArgs e) {
            if(currentSelectedDetails == null || currentSelectedDetails.TrackPoints.Count == 0)
                return;
            Pixel mousePixel = new(e.X, e.Y);
            Coordinates mouseCoords = plotElevation.Plot.GetCoordinates(mousePixel);
            GpsPointList pts = currentSelectedDetails.TrackPoints;
            int nearestIdx = 0;
            double bestDiff = double.MaxValue;
            for(int i = 0; i < pts.Count; i++) {
                double diff = Math.Abs(pts.ElementAt(i).CumulativeMiles - mouseCoords.X);
                if(diff < bestDiff) {
                    bestDiff = diff;
                    nearestIdx = i;
                }
            }
            GpsPoint pt = pts.ElementAt(nearestIdx);
            if(elevationCrosshair != null) {
                elevationCrosshair.Position = new Coordinates(pt.CumulativeMiles, pt.AltitudeFeet);
                elevationCrosshair.IsVisible = true;
            }
            if(gpsHoverMarker != null) {
                gpsHoverMarker.Position = new Coordinates(pt.Longitude, pt.Latitude);
                gpsHoverMarker.IsVisible = true;
                plotGpsMap.Refresh();
            }
            string paceText = pt.PaceMinPerMile > 0 && pt.PaceMinPerMile < 60
            ? $"{(int)pt.PaceMinPerMile}:{(int)((pt.PaceMinPerMile % 1) * 60):D2}/mi"
            : "--";
            plotElevation.Plot.Title($"Mile {pt.CumulativeMiles:F2} | Elev: {pt.AltitudeFeet:F0} ft | HR: {pt.HeartRate} bpm | Pace: {paceText}");
            plotElevation.Refresh();
        }
        /// 
        /// Displays the hovered workout's date, sport, metric value, and pace in the primary chart title on mouse hover.
        /// 
        private void plotDistance_MouseMove(object? sender, MouseEventArgs e) {
            if(chronologicalWorkouts.Count == 0)
                return;
            Coordinates mouseCoords = plotDistance.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            int index = Math.Clamp((int)Math.Round(mouseCoords.X), 0, chronologicalWorkouts.Count - 1);
            WorkoutSummary workout = chronologicalWorkouts.ElementAt(index);
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            double yValue = GetMetricValue(workout, selectedMetric);
            string unitLabel = selectedMetric switch {
                "Distance (Kilometers)" => "km",
                "Duration (Minutes)" => "min",
                _ => "mi"
            };
            plotDistance.Plot.Title($"{workout.Date:yyyy-MM-dd} | {workout.Sport} | {yValue:F2} {unitLabel} | Pace: {workout.FormattedPace}");
            plotDistance.Refresh();
        }
        /// 
        /// Displays the hovered workout's date, sport, average HR, and max HR in the heart rate chart title on mouse hover.
        /// 
        private void plotHrPace_MouseMove(object? sender, MouseEventArgs e) {
            if(chronologicalWorkouts.Count == 0)
                return;
            Coordinates mouseCoords = plotHrPace.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            int index = Math.Clamp((int)Math.Round(mouseCoords.X), 0, chronologicalWorkouts.Count - 1);
            WorkoutSummary workout = chronologicalWorkouts.ElementAt(index);
            plotHrPace.Plot.Title($"{workout.Date:yyyy-MM-dd} | {workout.Sport} | Avg HR: {workout.AvgHeartRate} bpm | Max HR: {workout.MaxHeartRate} bpm");
            plotHrPace.Refresh();
        }
        /// 
        /// Hides a chart's hover crosshair when the cursor leaves the plot area.
        /// 
        private static void HideChartCrosshair(ScottPlot.WinForms.FormsPlot plotControl, ScottPlot.Plottables.Crosshair? crosshair) {
            if(crosshair != null && crosshair.IsVisible) {
                crosshair.IsVisible = false;
                plotControl.Refresh();
            }
        }
        /// 
        /// Creates and docks the top MenuStrip containing Themes, Help, About, and the top-right active theme badge.
        /// 
        private void InitializeMenuStrip() {
            mainMenuStrip = new MenuStrip {
                Name = "mainMenuStrip",
                Dock = DockStyle.Top
            };
            var themesMenu = new ToolStripMenuItem("&Themes", CreateMenuIcon("themesHeader"));
            menuThemeDolphins = new ToolStripMenuItem("&Miami Dolphins", CreateMenuIcon("themeDolphins"), (s, e) => SelectTheme(AppTheme.MiamiDolphins));
            menuThemeCardinals = new ToolStripMenuItem("&Arizona Cardinals", CreateMenuIcon("themeCardinals"), (s, e) => SelectTheme(AppTheme.ArizonaCardinals));
            menuThemePatriots = new ToolStripMenuItem("&New England Patriots", CreateMenuIcon("themePatriots"), (s, e) => SelectTheme(AppTheme.NewEnglandPatriots));
            menuThemeAek = new ToolStripMenuItem("A&EK Athens F.C.", CreateMenuIcon("themeAek"), (s, e) => SelectTheme(AppTheme.AekAthens));
            menuThemeLight = new ToolStripMenuItem("&Light", CreateMenuIcon("themeLight"), (s, e) => SelectTheme(AppTheme.Light));
            menuThemeDark = new ToolStripMenuItem("&Dark", CreateMenuIcon("themeDark"), (s, e) => SelectTheme(AppTheme.Dark));
            themesMenu.DropDownItems.Add(menuThemeDolphins);
            themesMenu.DropDownItems.Add(menuThemeCardinals);
            themesMenu.DropDownItems.Add(menuThemePatriots);
            themesMenu.DropDownItems.Add(menuThemeAek);
            themesMenu.DropDownItems.Add(new ToolStripSeparator());
            themesMenu.DropDownItems.Add(menuThemeLight);
            themesMenu.DropDownItems.Add(menuThemeDark);
            var helpMenu = new ToolStripMenuItem("&Help", CreateMenuIcon("helpHeader"));
            var userGuideItem = new ToolStripMenuItem("&User Guide", CreateMenuIcon("guide"), menuUserGuide_Click) {
                ShortcutKeys = Keys.F1
            };
            var aerobicTeGuideItem = new ToolStripMenuItem("Understanding &Aerobic TE", CreateMenuIcon("aerobic"), menuAerobicTe_Click);
            helpMenu.DropDownItems.Add(userGuideItem);
            helpMenu.DropDownItems.Add(aerobicTeGuideItem);
            var aboutMenu = new ToolStripMenuItem("&About", CreateMenuIcon("aboutHeader"));
            var aboutAppItem = new ToolStripMenuItem("&About GarminAnalyzer", CreateMenuIcon("aboutApp"), menuAbout_Click);
            aboutMenu.DropDownItems.Add(aboutAppItem);
            lblActiveThemeBadge = new ToolStripLabel {
                Alignment = ToolStripItemAlignment.Right,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                Padding = new Padding(0, 0, 12, 0),
                Text = "Theme: Miami Dolphins"
            };
            mainMenuStrip.Items.Add(themesMenu);
            mainMenuStrip.Items.Add(helpMenu);
            mainMenuStrip.Items.Add(aboutMenu);
            mainMenuStrip.Items.Add(lblActiveThemeBadge);
            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);
            pnlTop.Dock = DockStyle.Top;
            mainMenuStrip.SendToBack();
        }
        /// 
        /// Generates a crisp 16x16 menu item bitmap with unique icons for each Themes, Help, and About header and item.
        /// 
        private System.Drawing.Bitmap CreateMenuIcon(string kind) {
            if(kind == "aboutApp" && this.Icon != null)
                return new System.Drawing.Bitmap(this.Icon.ToBitmap(), new System.Drawing.Size(16, 16));
            var bmp = new System.Drawing.Bitmap(16, 16);
            using var g = System.Drawing.Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            switch(kind) {
                case "helpHeader":
                    using(var bgBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(45, 125, 210)))
                        g.FillEllipse(bgBrush, 1, 1, 14, 14);
                    using(var font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                    using(var sf = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
                        g.DrawString("?", font, System.Drawing.Brushes.White, new System.Drawing.RectangleF(0, 0, 16, 16), sf);
                    break;
                case "guide":
                    using(var bookBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(37, 99, 235)))
                        g.FillRectangle(bookBrush, 2, 1, 12, 14);
                    using(var spinePen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(147, 197, 253), 1.5f))
                        g.DrawLine(spinePen, 4, 2, 4, 14);
                    using(var linePen = new System.Drawing.Pen(System.Drawing.Color.White, 1.3f)) {
                        g.DrawLine(linePen, 6, 5, 12, 5);
                        g.DrawLine(linePen, 6, 8, 12, 8);
                        g.DrawLine(linePen, 6, 11, 10, 11);
                    }
                    break;
                case "aerobic":
                    using(var heartBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(220, 68, 82))) {
                        g.FillEllipse(heartBrush, 2, 2, 6, 6);
                        g.FillEllipse(heartBrush, 8, 2, 6, 6);
                        var heartPoints = new System.Drawing.Point[3];
                        heartPoints.SetValue(new System.Drawing.Point(2, 6), 0);
                        heartPoints.SetValue(new System.Drawing.Point(14, 6), 1);
                        heartPoints.SetValue(new System.Drawing.Point(8, 14), 2);
                        g.FillPolygon(heartBrush, heartPoints);
                    }
                    using(var pulsePen = new System.Drawing.Pen(System.Drawing.Color.White, 1.4f)) {
                        var pulsePoints = new System.Drawing.PointF[6];
                        pulsePoints.SetValue(new System.Drawing.PointF(3.5f, 7.5f), 0);
                        pulsePoints.SetValue(new System.Drawing.PointF(6.2f, 7.5f), 1);
                        pulsePoints.SetValue(new System.Drawing.PointF(7.4f, 4.8f), 2);
                        pulsePoints.SetValue(new System.Drawing.PointF(8.8f, 9.8f), 3);
                        pulsePoints.SetValue(new System.Drawing.PointF(10.0f, 7.5f), 4);
                        pulsePoints.SetValue(new System.Drawing.PointF(12.5f, 7.5f), 5);
                        g.DrawLines(pulsePen, pulsePoints);
                    }
                    break;
                case "themesHeader":
                    using(var aquaBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 142, 151)))
                        g.FillEllipse(aquaBrush, 1, 1, 14, 14);
                    using(var orangeBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 122, 0)))
                        g.FillEllipse(orangeBrush, 6, 6, 8, 8);
                    break;
                case "themeDolphins":
                    using(var aquaBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 142, 151)))
                        g.FillEllipse(aquaBrush, 1, 1, 14, 14);
                    using(var orangeBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 122, 0)))
                        g.FillPie(orangeBrush, 1, 1, 14, 14, -45, 180);
                    break;
                case "themeCardinals":
                    using(var cardinalBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(151, 35, 63)))
                        g.FillEllipse(cardinalBrush, 1, 1, 14, 14);
                    using(var blackBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(24, 24, 28)))
                        g.FillPie(blackBrush, 1, 1, 14, 14, -45, 180);
                    break;
                case "themePatriots":
                    using(var navyBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 34, 68)))
                        g.FillEllipse(navyBrush, 1, 1, 14, 14);
                    using(var redBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(198, 12, 48)))
                        g.FillPie(redBrush, 1, 1, 14, 14, -45, 180);
                    break;
                case "themeAek":
                    using(var yellowBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(253, 185, 19)))
                        g.FillEllipse(yellowBrush, 1, 1, 14, 14);
                    using(var blackBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(18, 18, 18)))
                        g.FillPie(blackBrush, 1, 1, 14, 14, -45, 180);
                    break;
                case "themeLight":
                    using(var lightBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White))
                        g.FillEllipse(lightBrush, 2, 2, 12, 12);
                    using(var borderPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(120, 130, 145), 1.4f))
                        g.DrawEllipse(borderPen, 2, 2, 12, 12);
                    break;
                case "themeDark":
                    using(var darkBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(60, 60, 60)))
                        g.FillEllipse(darkBrush, 2, 2, 12, 12);
                    using(var borderPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(160, 160, 160), 1.2f))
                        g.DrawEllipse(borderPen, 2, 2, 12, 12);
                    break;
                case "aboutHeader":
                case "aboutApp":
                default:
                    using(var infoBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(52, 152, 136)))
                        g.FillEllipse(infoBrush, 1, 1, 14, 14);
                    using(var font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                    using(var sf = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
                        g.DrawString("i", font, System.Drawing.Brushes.White, new System.Drawing.RectangleF(0, 0, 16, 16), sf);
                    break;
            }
            return bmp;
        }
        /// 
        /// Opens the custom User Guide dialog detailing workout loading, filtering, charts, GPS inspection, and Excel exports.
        /// 
        private void menuUserGuide_Click(object? sender, EventArgs e) {
            string guideText =
            "1. Loading Workouts\n" +
            "   • Automatically scans your default Garmin .FIT folder on startup.\n" +
            "   • Click 'Load .FIT Folder' to analyze another directory.\n\n" +
            "2. Filtering & Date Presets\n" +
            "   • Filter by Sport, custom Start/End Dates, or use the Range preset\n" +
            "     (This Week, Last 30 Days, All Time) to update immediately.\n\n" +
            "3. Charts & Metrics\n" +
            "   • Switch between Distance (Miles/Kilometers) and Duration (Minutes).\n" +
            "   • Choose Bar, Line, Area, Scatter, Donut, or Weekly Stacked tabs.\n" +
            "   • Hover over points on Distance, HR, or Elevation charts for live stats.\n\n" +
            "4. Laps, GPS Route & Elevation\n" +
            "   • Click any workout row to view lap splits, heart-rate zone GPS track,\n" +
            "     and synced elevation profile.\n\n" +
            "5. Excel Export & Theme\n" +
            "   • Click 'Export Excel' to generate a multi-sheet .xlsx report.\n" +
            "   • Use the Themes menu (or Dark Mode toggle) to switch color themes.";
            using var dlg = new InfoDialogForm("Garmin Analyzer User Guide", "Quick Start & Feature Guide", guideText, this.Icon, currentTheme);
            dlg.ShowDialog(this);
        }
        /// 
        /// Opens the custom reference dialog explaining Garmin's 0.0–5.0 Aerobic Training Effect scale.
        /// 
        private void menuAerobicTe_Click(object? sender, EventArgs e) {
            string teText =
            "Garmin's Aerobic Training Effect (0.0 – 5.0) measures how a single session\n" +
            "impacts your aerobic endurance and cardiovascular capacity:\n\n" +
            "•  0.0 – 0.9  |  No Benefit\n" +
            "    Minimal aerobic stimulus; short casual walk or brief warm-up.\n\n" +
            "•  1.0 – 1.9  |  Minor\n" +
            "    Easy recovery effort that promotes blood flow without fatigue.\n\n" +
            "•  2.0 – 2.9  |  Maintaining\n" +
            "    Sustains your existing aerobic base fitness.\n\n" +
            "•  3.0 – 3.9  |  Improving\n" +
            "    Productive training stimulus that builds endurance.\n\n" +
            "•  4.0 – 4.9  |  Highly Improving\n" +
            "    Major aerobic overload; requires extra recovery afterward.\n\n" +
            "•  5.0        |  Overreaching\n" +
            "    Maximum physiological strain; use sparingly.";
            using var dlg = new InfoDialogForm("Aerobic Training Effect Reference", "Understanding Aerobic TE (0.0 – 5.0)", teText, this.Icon, currentTheme);
            dlg.ShowDialog(this);
        }
        /// 
        /// Opens the custom About dialog displaying the Spartathlon portrait, version info, and DocFX documentation link.
        /// 
        private void menuAbout_Click(object? sender, EventArgs e) {
            using var aboutDialog = new AboutForm(this.Icon, DefaultFitFolder, currentTheme);
            aboutDialog.ShowDialog(this);
        }
        /// 
        /// Prompts the user to choose a folder containing Garmin FIT files and loads its workouts asynchronously.
        /// 
        private async void btnLoadFolder_Click(object sender, EventArgs e) {
            using var folderDialog = new FolderBrowserDialog {
                Description = "Select folder containing Garmin .FIT workout files",
                UseDescriptionForTitle = true
            };
            if(Directory.Exists(DefaultFitFolder))
                folderDialog.SelectedPath = DefaultFitFolder + Path.DirectorySeparatorChar;
            if(folderDialog.ShowDialog(this) != DialogResult.OK)
                return;
            await LoadWorkoutsAsync(folderDialog.SelectedPath);
        }
        /// 
        /// Asynchronously loads FIT files from the specified folder, populates filter controls, and updates the dashboard.
        /// 
        private async Task LoadWorkoutsAsync(string folderPath) {
            Cursor = Cursors.WaitCursor;
            btnLoadFolder.Enabled = false;
            try {
                allWorkouts = await Task.Run(() => GarminFitReader.LoadFolder(folderPath));
            }
            finally {
                btnLoadFolder.Enabled = true;
                UseWaitCursor = false;
                Cursor = Cursors.Default;
            }
            if(allWorkouts.Count == 0) {
                MessageBox.Show($"No valid Garmin .FIT activity files were found in:\n{folderPath}", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            cmbSport.Items.Clear();
            cmbSport.Items.Add("All Sports");
            foreach(var sport in allWorkouts.Select(w => w.Sport).Distinct().OrderBy(s => s))
                cmbSport.Items.Add(sport);
            cmbSport.SelectedIndex = 0;
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }
        private void btnApplyFilter_Click(object sender, EventArgs e) => ApplyFilters();
        private void cmbChartMetric_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();
        private void cmbChartStyle_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCharts();
        /// 
        /// Filters workouts by sport and date range, then refreshes the grid, KPI cards, charts, and summary.
        /// 
        private void ApplyFilters() {
            string selectedSport = cmbSport.SelectedItem?.ToString() ?? "All Sports";
            DateTime startDate = dtpStart.Value.Date;
            DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);
            filteredWorkouts = allWorkouts
            .Where(w => (selectedSport == "All Sports" || w.Sport == selectedSport)
            && w.Date >= startDate
            && w.Date <= endDate)
            .ToList();
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;
            UpdateKpiCards();
            UpdateCharts();
            UpdateFancySummary();
        }
        /// 
        /// Returns the designated ScottPlot color associated with a given sport name.
        /// 
        private static ScottPlot.Color GetSportColor(string sport) {
            string lowerSport = sport.ToLowerInvariant();
            if(lowerSport.Contains("swim"))
                return ScottPlot.Colors.DodgerBlue;
            if(lowerSport.Contains("cycl") || lowerSport.Contains("bik"))
                return ScottPlot.Colors.DarkOrange;
            if(lowerSport.Contains("run"))
                return ScottPlot.Colors.ForestGreen;
            if(lowerSport.Contains("walk") || lowerSport.Contains("hik"))
                return ScottPlot.Colors.Gold;
            if(lowerSport.Contains("strength") || lowerSport.Contains("train"))
                return ScottPlot.Colors.MediumPurple;
            return ScottPlot.Colors.SlateGray;
        }
        /// 
        /// Extracts the numeric chart value for a workout based on the selected metric unit.
        /// 
        private static double GetMetricValue(WorkoutSummary workout, string metric) {
            const double MilesToKm = 1.609344;
            return metric switch {
                "Distance (Kilometers)" => Math.Round(workout.DistanceMiles * MilesToKm, 2),
                "Duration (Minutes)" => Math.Round(workout.Duration.TotalMinutes, 1),
                _ => workout.DistanceMiles
            };
        }
        /// 
        /// Configures rotated date labels along the bottom X-axis of a ScottPlot chart.
        /// 
        private static void ConfigureDateBottomAxis(
        ScottPlot.WinForms.FormsPlot plotControl,
        DateReadOnlyList dates,
        int maxLabels = 12,
        string dateFormat = "MM/dd/yy",
        bool showEveryLabel = false) {
            if(dates.Count == 0)
                return;
            int step = showEveryLabel ? 1 : Math.Max(1, (int)Math.Ceiling((double)dates.Count / maxLabels));
            var ticks = new TickList();
            for(int i = 0; i < dates.Count; i += step)
                ticks.Add(new Tick(i, dates.ElementAt(i).ToString(dateFormat)));
            if(!showEveryLabel) {
                int lastIndex = dates.Count - 1;
                if(lastIndex > 0 && lastIndex % step != 0 && (lastIndex - ticks.Last().Position) >= step / 2.0)
                    ticks.Add(new Tick(lastIndex, dates.ElementAt(lastIndex).ToString(dateFormat)));
            }
            var bottomAxis = plotControl.Plot.Axes.Bottom;
            bottomAxis.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            bottomAxis.TickLabelStyle.Rotation = 65;
            bottomAxis.TickLabelStyle.Alignment = ScottPlot.Alignment.UpperLeft;
            bottomAxis.TickLabelStyle.FontSize = showEveryLabel ? 9.5f : 11f;
            bottomAxis.MinimumSize = 100;
            bottomAxis.MaximumSize = 100;
        }
        /// 
        /// Clears and redraws all four ScottPlot charts using the currently filtered workouts and display options.
        /// 
        private void UpdateCharts() {
            chronologicalWorkouts = filteredWorkouts.OrderBy(w => w.Date).ToList();
            WorkoutList chrono = chronologicalWorkouts;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            string selectedStyle = cmbChartStyle.SelectedItem?.ToString() ?? "Bar Chart";
            bool darkTextOnSlice = currentTheme == AppTheme.Dark || currentTheme == AppTheme.AekAthens;
            if(chrono.Count > 0 && chrono.All(w => w.DistanceMiles <= 0) && selectedMetric != "Duration (Minutes)")
                selectedMetric = "Duration (Minutes)";
            // 1. Primary Chart (Bar / Line / Area / Scatter)
            plotDistance.Plot.Clear();
            plotDistance.Plot.Legend.ManualItems.Clear();
            if(chrono.Count > 0) {
                var xs = Enumerable.Range(0, chrono.Count).Select(i => (double)i).ToArray();
                var ys = chrono.Select(w => GetMetricValue(w, selectedMetric)).ToArray();
                if(selectedStyle == "Bar Chart") {
                    var barList = new BarList();
                    for(int i = 0; i < chrono.Count; i++) {
                        barList.Add(new ScottPlot.Bar {
                            Position = i,
                            Value = ys.ElementAt(i),
                            FillColor = GetSportColor(chrono.ElementAt(i).Sport),
                            LineColor = ScottPlot.Colors.Black,
                            LineWidth = 0.5f
                        });
                    }
                    plotDistance.Plot.Add.Bars(barList);
                }
                else if(selectedStyle == "Line Graph" || selectedStyle == "Area Graph") {
                    var line = plotDistance.Plot.Add.ScatterLine(xs, ys);
                    line.Color = ScottPlot.Colors.SteelBlue;
                    line.LineWidth = 2.2f;
                    if(selectedStyle == "Area Graph") {
                        var fill = plotDistance.Plot.Add.FillY(xs, ys, new double[xs.Length]);
                        fill.FillColor = ScottPlot.Colors.SteelBlue.WithAlpha(0.25);
                    }
                    for(int i = 0; i < chrono.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(i, ys.ElementAt(i));
                        point.Color = GetSportColor(chrono.ElementAt(i).Sport);
                        point.Size = 9;
                    }
                }
                else if(selectedStyle == "Scatter Plot") {
                    for(int i = 0; i < chrono.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(i, ys.ElementAt(i));
                        point.Color = GetSportColor(chrono.ElementAt(i).Sport);
                        point.Size = 11;
                    }
                }
                foreach(var sport in chrono.Select(w => w.Sport).Distinct().OrderBy(s => s)) {
                    plotDistance.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = sport,
                        FillColor = GetSportColor(sport)
                    });
                }
                plotDistance.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);
                ConfigureDateBottomAxis(plotDistance, chrono.Select(w => w.Date).ToList());
                plotDistance.Plot.Title($"Workout {selectedMetric} by Sport — {selectedStyle}");
                plotDistance.Plot.YLabel(selectedMetric);
            }
            plotDistance.Plot.Axes.AutoScale();
            plotDistance.Plot.Axes.SetLimitsY(0, double.NaN);
            // 2. Heart Rate Trend Chart
            plotHrPace.Plot.Clear();
            if(chrono.Count > 0) {
                var xs = Enumerable.Range(0, chrono.Count).Select(i => (double)i).ToArray();
                var hrs = chrono.Select(w => (double)w.AvgHeartRate).ToArray();
                var hrLine = plotHrPace.Plot.Add.ScatterLine(xs, hrs);
                hrLine.Color = ScottPlot.Colors.Gray;
                hrLine.LineWidth = 1.5f;
                for(int i = 0; i < chrono.Count; i++) {
                    var point = plotHrPace.Plot.Add.Marker(i, chrono.ElementAt(i).AvgHeartRate);
                    point.Color = GetSportColor(chrono.ElementAt(i).Sport);
                    point.Size = 9;
                }
                ConfigureDateBottomAxis(plotHrPace, chrono.Select(w => w.Date).ToList());
                plotHrPace.Plot.Title("Average Heart Rate Trend by Sport");
                plotHrPace.Plot.YLabel("Heart Rate (bpm)");
            }
            plotHrPace.Plot.Axes.AutoScale();
            // 3. Sport Breakdown Donut Chart
            plotSportPie.Plot.Clear();
            plotSportPie.Plot.Legend.ManualItems.Clear();
            if(chrono.Count > 0) {
                var sportGroups = chrono
                .GroupBy(w => w.Sport)
                .Select(group => new {
                    Sport = group.Key,
                    Total = group.Sum(x => GetMetricValue(x, selectedMetric)),
                    Count = group.Count()
                })
                .Where(group => group.Total > 0)
                .OrderByDescending(group => group.Total)
                .ToList();
                double grandTotal = sportGroups.Sum(group => group.Total);
                if(grandTotal > 0) {
                    var slices = new PieSliceList();
                    foreach(var grp in sportGroups) {
                        double percentage = (grp.Total / grandTotal) * 100.0;
                        ScottPlot.Color sliceColor = GetSportColor(grp.Sport);
                        string sliceText = percentage >= 5.0 ? $"{percentage:F1}%" : string.Empty;
                        slices.Add(new PieSlice {
                            Value = grp.Total,
                            FillColor = sliceColor,
                            Label = sliceText,
                            LabelFontColor = darkTextOnSlice ? ScottPlot.Colors.White : ScottPlot.Colors.Black,
                            LabelFontSize = 11,
                            LabelBold = true
                        });
                        plotSportPie.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                            LabelText = $"{grp.Sport}: {percentage:F1}% ({grp.Total:F1})",
                            FillColor = sliceColor
                        });
                    }
                    var pie = plotSportPie.Plot.Add.Pie(slices);
                    pie.DonutFraction = 0.45;
                    pie.ExplodeFraction = 0.03;
                    pie.SliceLabelDistance = 1.18;
                    plotSportPie.Plot.ShowLegend(ScottPlot.Alignment.MiddleRight);
                    plotSportPie.Plot.Axes.Frameless();
                    plotSportPie.Plot.HideGrid();
                    plotSportPie.Plot.Title($"Sport Breakdown by {selectedMetric}");
                }
            }
            plotSportPie.Plot.Axes.AutoScale();
            // 4. Weekly Stacked Volume Chart
            plotWeekly.Plot.Clear();
            plotWeekly.Plot.Legend.ManualItems.Clear();
            if(chrono.Count > 0) {
                static DateTime GetWeekStart(DateTime dateValue) {
                    int diff = (7 + (dateValue.DayOfWeek - DayOfWeek.Monday)) % 7;
                    return dateValue.Date.AddDays(-diff);
                }
                DateTime firstWeek = GetWeekStart(chrono.Min(w => w.Date));
                DateTime lastWeek = GetWeekStart(chrono.Max(w => w.Date));
                DateList weeks = new();
                for(DateTime wk = firstWeek; wk <= lastWeek; wk = wk.AddDays(7))
                    weeks.Add(wk);
                StringList activeSports = chrono.Select(w => w.Sport).Distinct().OrderBy(s => s).ToList();
                var stackedBars = new BarList();
                for(int weekIndex = 0; weekIndex < weeks.Count; weekIndex++) {
                    DateTime weekStart = weeks.ElementAt(weekIndex);
                    double cumulative = 0;
                    foreach(var sport in activeSports) {
                        double sumValue = chrono
                        .Where(x => GetWeekStart(x.Date) == weekStart && x.Sport == sport)
                        .Sum(x => GetMetricValue(x, selectedMetric));
                        if(sumValue > 0) {
                            stackedBars.Add(new ScottPlot.Bar {
                                Position = weekIndex,
                                ValueBase = cumulative,
                                Value = cumulative + sumValue,
                                FillColor = GetSportColor(sport),
                                LineColor = ScottPlot.Colors.Black,
                                LineWidth = 0.5f
                            });
                            cumulative += sumValue;
                        }
                    }
                }
                plotWeekly.Plot.Add.Bars(stackedBars);
                foreach(var sport in activeSports) {
                    plotWeekly.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = sport,
                        FillColor = GetSportColor(sport)
                    });
                }
                plotWeekly.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);
                ConfigureDateBottomAxis(plotWeekly, weeks, dateFormat: "MM/dd/yy", showEveryLabel: true);
                plotWeekly.Plot.Title($"Weekly Stacked {selectedMetric} (Week Starting)");
                plotWeekly.Plot.YLabel(selectedMetric);
            }
            plotWeekly.Plot.Axes.AutoScale();
            plotWeekly.Plot.Axes.SetLimitsY(0, double.NaN);
            ApplyTheme(currentTheme);
        }
        /// 
        /// Generates a formatted text summary of aggregate totals, averages, and per-sport statistics in the summary tab.
        /// 
        private void UpdateFancySummary() {
            if(filteredWorkouts.Count == 0) {
                rtbSummary.Text = "No workouts match the active filters.";
                return;
            }
            double totalMiles = filteredWorkouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(filteredWorkouts.Sum(w => w.Duration.TotalSeconds));
            double avgHr = filteredWorkouts.Where(w => w.AvgHeartRate > 0).Select(w => (double)w.AvgHeartRate).DefaultIfEmpty(0).Average();
            int totalAscent = filteredWorkouts.Sum(w => w.TotalAscentFeet);
            WorkoutSummary longest = filteredWorkouts.OrderByDescending(w => w.DistanceMiles).First();
            var builder = new StringBuilder();
            builder.AppendLine("============================================================");
            builder.AppendLine("                 GARMIN PERFORMANCE SUMMARY                 ");
            builder.AppendLine("============================================================");
            builder.AppendLine($"  Workouts Matched   : {filteredWorkouts.Count}");
            builder.AppendLine($"  Total Distance     : {totalMiles:F2} miles");
            builder.AppendLine($"  Total Moving Time  : {(int)totalTime.TotalHours}h {totalTime.Minutes}m");
            builder.AppendLine($"  Total Elevation    : {totalAscent:N0} ft");
            builder.AppendLine($"  Average Heart Rate : {avgHr:F0} bpm");
            builder.AppendLine($"  Longest Effort     : {longest.DistanceMiles:F2} mi ({longest.Sport} on {longest.Date:yyyy-MM-dd})");
            builder.AppendLine("============================================================");
            builder.AppendLine("\nBREAKDOWN BY SPORT:");
            foreach(var grp in filteredWorkouts.GroupBy(w => w.Sport))
                builder.AppendLine($"  - {grp.Key,-18} | {grp.Count(),3} sessions | {grp.Sum(x => x.DistanceMiles),7:F2} mi | Avg HR: {grp.Average(x => x.AvgHeartRate):F0} bpm");
            rtbSummary.Text = builder.ToString();
        }
        /// 
        /// Prompts for a save location and exports the currently filtered workouts to a multi-sheet Excel workbook.
        /// 
        private void btnExportExcel_Click(object sender, EventArgs e) {
            if(filteredWorkouts.Count == 0) {
                MessageBox.Show("Filter or load some workouts first.", "Nothing to Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var saveDialog = new SaveFileDialog {
                Filter = "Excel Workbook (.xlsx)|.xlsx",
                FileName = $"Garmin_Report_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if(saveDialog.ShowDialog() == DialogResult.OK) {
                ExcelReport.Export(saveDialog.FileName, filteredWorkouts, currentSelectedWorkout);
                MessageBox.Show("Excel report generated successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
    /// 
    /// Custom themed About dialog supporting all application themes.
    /// 
    internal sealed class AboutForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly System.Drawing.Image? portraitImage;
        /// 
        /// Initializes a new instance of the AboutForm class.
        /// 
        public AboutForm(System.Drawing.Icon? appIcon, string imageFolder, AppTheme theme) {
            ThemePalette palette = ThemePalette.Get(theme);
            bool isThemed = theme != AppTheme.Light && theme != AppTheme.Dark;
            Text = "About GarminAnalyzer";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(560, 295);
            Icon = appIcon;
            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }
            System.Drawing.Color borderCol = isThemed ? palette.SecondaryAccent : palette.GridColor;
            System.Drawing.Color btnBg = isThemed ? palette.SecondaryAccent : palette.ControlBg;
            System.Drawing.Color btnFg = isThemed ? System.Drawing.Color.White : palette.TextFg;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var pnlPhotoFrame = new Panel {
                Location = new System.Drawing.Point(24, 24),
                Size = new System.Drawing.Size(188, 188),
                BackColor = borderCol,
                Padding = new Padding(1)
            };
            var picPortrait = new PictureBox {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = palette.FormBg
            };
            portraitImage = LoadHighResCroppedPortrait(imageFolder, 360);
            if(portraitImage != null)
                picPortrait.Image = portraitImage;
            else if(appIcon != null) {
                portraitImage = appIcon.ToBitmap();
                picPortrait.Image = portraitImage;
            }
            pnlPhotoFrame.Controls.Add(picPortrait);
            int rightX = 232;
            int rightW = 304;
            var lblTitle = new System.Windows.Forms.Label {
                Text = "Garmin Workout Analyzer &\nReport Generator",
                Font = new System.Drawing.Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(rightX, 22),
                Size = new System.Drawing.Size(rightW, 52),
                ForeColor = palette.TextFg
            };
            var lblVersion = new System.Windows.Forms.Label {
                Text = "Version 1.0  •  .NET 11 Windows Forms",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 78),
                Size = new System.Drawing.Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var lblAuthor = new System.Windows.Forms.Label {
                Text = "Author: Christina Austin",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 106),
                Size = new System.Drawing.Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var pnlDivider = new Panel {
                Location = new System.Drawing.Point(rightX, 136),
                Size = new System.Drawing.Size(rightW, 1),
                BackColor = borderCol
            };
            var lblBuiltWithHeader = new System.Windows.Forms.Label {
                Text = "Built with:",
                Font = new System.Drawing.Font("Segoe UI", 9f),
                Location = new System.Drawing.Point(rightX, 146),
                Size = new System.Drawing.Size(rightW, 18),
                ForeColor = palette.MutedFg
            };
            var lblStack = new System.Windows.Forms.Label {
                Text = "Garmin FIT SDK  •  ScottPlot 5  •  ClosedXML",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 166),
                Size = new System.Drawing.Size(rightW, 22),
                ForeColor = palette.TextFg
            };
            var lnkDocs = new LinkLabel {
                Text = "View Online API Documentation (DocFX) ↗",
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(rightX, 196),
                AutoSize = true,
                LinkColor = isThemed
                    ? palette.PrimaryAccent
                    : theme == AppTheme.Dark
                        ? System.Drawing.Color.FromArgb(88, 166, 255)
                        : System.Drawing.Color.RoyalBlue,
                ActiveLinkColor = System.Drawing.Color.DodgerBlue
            };
            lnkDocs.LinkClicked += (s, e) => {
                try {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://github.io") { UseShellExecute = true });
                }
                catch {
                }
            };
            var lblCopyright = new System.Windows.Forms.Label {
                Text = "© 2026 Christina Austin. All rights reserved.",
                Font = new System.Drawing.Font("Segoe UI", 8.5f),
                Location = new System.Drawing.Point(rightX, 226),
                Size = new System.Drawing.Size(rightW, 20),
                ForeColor = palette.MutedFg
            };
            var btnOk = new Button {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(440, 250),
                Size = new System.Drawing.Size(96, 30),
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnOk.FlatAppearance.BorderColor = borderCol;
            btnOk.FlatAppearance.BorderSize = 1;
            AcceptButton = btnOk;
            Controls.Add(pnlPhotoFrame);
            Controls.Add(lblTitle);
            Controls.Add(lblVersion);
            Controls.Add(lblAuthor);
            Controls.Add(pnlDivider);
            Controls.Add(lblBuiltWithHeader);
            Controls.Add(lblStack);
            Controls.Add(lnkDocs);
            Controls.Add(lblCopyright);
            Controls.Add(btnOk);
        }
        protected override void Dispose(bool disposing) {
            if(disposing)
                portraitImage?.Dispose();
            base.Dispose(disposing);
        }
        private static System.Drawing.Bitmap? LoadHighResCroppedPortrait(string baseFolder, int targetSize) {
            var folders = new StringList {
baseFolder,
Path.Combine(baseFolder, "GarminAnalyzer"),
AppDomain.CurrentDomain.BaseDirectory
};
            var fileNames = new StringList { "app_icon.png", "app_icon.jpg", "app_icon.jpeg" };
            string? imagePath = folders
            .SelectMany(folder => fileNames.Select(file => Path.Combine(folder, file)))
            .FirstOrDefault(File.Exists);
            if(imagePath == null)
                return null;
            try {
                using var original = new System.Drawing.Bitmap(imagePath);
                int squareSize = Math.Min(original.Width, original.Height);
                int cropX = (original.Width - squareSize) / 2;
                int cropY = Math.Max(0, (original.Height - squareSize) / 6);
                var cropRect = new System.Drawing.Rectangle(cropX, cropY, squareSize, squareSize);
                var squareBitmap = new System.Drawing.Bitmap(targetSize, targetSize);
                using(var graphics = System.Drawing.Graphics.FromImage(squareBitmap)) {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    graphics.DrawImage(original, new System.Drawing.Rectangle(0, 0, targetSize, targetSize), cropRect, System.Drawing.GraphicsUnit.Pixel);
                }
                return squareBitmap;
            }
            catch {
                return null;
            }
        }
    }
    /// 
    /// Custom themed reference dialog replacing plain Windows MessageBox popups.
    /// 
    internal sealed class InfoDialogForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        public InfoDialogForm(string title, string heading, string bodyText, System.Drawing.Icon? appIcon, AppTheme theme) {
            ThemePalette palette = ThemePalette.Get(theme);
            bool isThemed = theme != AppTheme.Light && theme != AppTheme.Dark;
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(540, 390);
            Icon = appIcon;
            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }
            System.Drawing.Color borderCol = isThemed ? palette.SecondaryAccent : palette.GridColor;
            System.Drawing.Color btnBg = isThemed ? palette.SecondaryAccent : palette.ControlBg;
            System.Drawing.Color btnFg = isThemed ? System.Drawing.Color.White : palette.TextFg;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var lblHeading = new System.Windows.Forms.Label {
                Text = heading,
                Font = new System.Drawing.Font("Segoe UI", 12.5f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(22, 18),
                Size = new System.Drawing.Size(496, 28),
                ForeColor = isThemed
            ? palette.PrimaryAccent
            : theme == AppTheme.Dark
            ? System.Drawing.Color.FromArgb(88, 166, 255)
            : System.Drawing.Color.FromArgb(31, 78, 120)
            };
            var rtbBody = new RichTextBox {
                Text = bodyText,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = palette.CardBg,
                ForeColor = palette.TextFg,
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                Location = new System.Drawing.Point(22, 54),
                Size = new System.Drawing.Size(496, 276)
            };
            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(422, 344),
                Size = new System.Drawing.Size(96, 30),
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnClose.FlatAppearance.BorderColor = borderCol;
            btnClose.FlatAppearance.BorderSize = 1;
            AcceptButton = btnClose;
            Controls.Add(lblHeading);
            Controls.Add(rtbBody);
            Controls.Add(btnClose);
        }
    }
    /// 
    /// Custom color table for MenuStrip so hover highlights and dropdown borders match the active theme.
    /// 
    internal sealed class ThemedMenuColorTable : ProfessionalColorTable {
        private readonly ThemePalette palette;
        public ThemedMenuColorTable(AppTheme activeTheme) => palette = ThemePalette.Get(activeTheme);
        public override System.Drawing.Color MenuStripGradientBegin => palette.MenuBg;
        public override System.Drawing.Color MenuStripGradientEnd => palette.MenuBg;
        public override System.Drawing.Color ToolStripDropDownBackground => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientBegin => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientMiddle => palette.ControlBg;
        public override System.Drawing.Color ImageMarginGradientEnd => palette.ControlBg;
        public override System.Drawing.Color MenuBorder => palette.GridColor;
        public override System.Drawing.Color MenuItemBorder => palette.PrimaryAccent;
        public override System.Drawing.Color MenuItemSelected => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemSelectedGradientBegin => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemSelectedGradientEnd => palette.MenuHoverBg;
        public override System.Drawing.Color MenuItemPressedGradientBegin => palette.PrimaryAccent;
        public override System.Drawing.Color MenuItemPressedGradientEnd => palette.PrimaryAccent;
    }
}