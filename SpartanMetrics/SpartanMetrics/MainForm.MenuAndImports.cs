// ============================================================================
// File:        MainForm.MenusAndImports.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Partial class for MainForm managing the top MenuStrip, custom
//              16x16 menu icons, Garmin/Strava/multi-source data importers,
//              DocFX documentation launchers, Excel export trigger, and the
//              themed AboutForm, InfoDialogForm, and ThemedMenuColorTable
//              helper classes.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Extracted menus, icon loaders, importers,
//                                documentation helpers, and modal dialogs
//                                from MainForm.cs into a partial file.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using StringList = System.Collections.Generic.List<string>;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Represents the MainForm class in SpartanMetrics.
    /// </summary>
    public partial class MainForm {

        /// <summary>
        /// Renders a crisp vector GPS fitness watch with heart-rate pulse and wireless sync arcs for Apps &amp; Devices menus.
        /// </summary>
        /// <returns>A 20x20 <see cref="Bitmap"/> icon.</returns>
        private static Bitmap CreateAppsAndDevicesIcon() {
            Bitmap bmp = new(28, 28);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using SolidBrush badge = new(Color.FromArgb(15, 23, 42));
            using Pen outerRim = new(Color.FromArgb(56, 189, 248), 1.6f);
            g.FillEllipse(badge, 1, 1, 26, 26);
            g.DrawEllipse(outerRim, 1, 1, 26, 26);
            using SolidBrush band = new(Color.FromArgb(100, 116, 139));
            g.FillRectangle(band, 10, 3, 8, 4);
            g.FillRectangle(band, 10, 21, 8, 4);
            using SolidBrush screen = new(Color.FromArgb(30, 41, 59));
            using Pen bezel = new(Color.FromArgb(203, 213, 225), 1.4f);
            g.FillRectangle(screen, 6, 7, 16, 14);
            g.DrawRectangle(bezel, 6, 7, 16, 14);
            using Pen pulse = new(Color.FromArgb(52, 211, 153), 2.1f) {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };
            g.DrawLines(pulse, new[] { new PointF(7.5f, 14.5f), new PointF(10.5f, 14.5f), new PointF(12.2f, 10f), new PointF(14.3f, 18.2f), new PointF(16.2f, 12.8f), new PointF(20.5f, 12.8f) });
            using Pen syncArc = new(Color.FromArgb(56, 189, 248), 1.8f) {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };
            g.DrawArc(syncArc, 16, 3, 8, 8, 275, 85);
            return bmp;
        }

        /// <summary>
        /// Renders a compact vector flag icon for the USA or Greece country theme menu items.
        /// </summary>
        /// <param name="usa"><see langword="true"/> to draw the USA flag; <see langword="false"/> for Greece.</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> flag icon.</returns>
        private static Bitmap CreateCompactFlagIcon(bool usa) {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int x = 3, y = 6, w = 22, h = 16;
            using var wht = new SolidBrush(Color.White);
            g.FillRectangle(wht, x, y, w, h);

            if(usa) {
                using var red = new SolidBrush(Color.FromArgb(178, 34, 52));

                for(int i = 0; i < 7; i += 2)
                    g.FillRectangle(red, x, y + i * h / 7f, w, h / 7f + 0.5f);
                using var blu = new SolidBrush(Color.FromArgb(60, 59, 110));
                g.FillRectangle(blu, x, y, w * 0.45f, h * 0.56f);
            }
            else {
                using var blu = new SolidBrush(Color.FromArgb(13, 94, 175));

                for(int i = 0; i < 9; i += 2)
                    g.FillRectangle(blu, x, y + i * h / 9f, w, h / 9f + 0.5f);

                g.FillRectangle(blu, x, y, 9, 9);
                g.FillRectangle(wht, x + 3.6f, y, 1.8f, 9);
                g.FillRectangle(wht, x, y + 3.6f, 9, 1.8f);
            }
            using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f);
            g.DrawRectangle(pen, x, y, w, h);
            return b;
        }

        /// <summary>
        /// Creates and docks the top <see cref="MenuStrip"/> containing Apps &amp; Devices, Themes, Units,
        /// Date Format, Races, Training, Reports, Analytics, Help, About, and right-aligned status badges.
        /// </summary>
        private void InitializeMenuStrip() {
            mainMenuStrip = new MenuStrip {
                Name = "mainMenuStrip",
                ImageScalingSize = new Size(28, 28),
                Dock = DockStyle.Top
            };

            // 1. Data Menu
            var dataMenu = new ToolStripMenuItem("&Apps && Devices", CreateAppsAndDevicesIcon());
            var syncGarminApiItem = new ToolStripMenuItem("&Sync Garmin Connect (API)...", CreateMenuIcon("syncGarmin"), (s, e) => SyncGarminConnectApi());
            var loadGarminItem = new ToolStripMenuItem("&Load Garmin .FIT Folder...", CreateMenuIcon("loadGarminFolder"), (s, e) => PromptForDefaultFitFolder());
            var syncStravaApiItem = new ToolStripMenuItem("Sync &Strava (Web Login)...", CreateMenuIcon("syncStrava"), (s, e) => SyncStravaApi());
            var importStravaArchiveItem = new ToolStripMenuItem("&Import Strava Export (.ZIP / .CSV)...", CreateMenuIcon("importStrava"), (s, e) => ImportStravaArchiveFile());
            var clearStravaItem = new ToolStripMenuItem("&Clear Imported Strava Data", CreateMenuIcon("clearStrava"), (s, e) => ClearCachedStravaWorkouts());

            // Additional Multi-Source Importers (Zwift, Wahoo KICKR, Apple Watch, Oura, Polar)
            var importMultiSourceMenu = new ToolStripMenuItem("Import &Additional Sources...", CreateMenuIcon("importAdditional"));
            var syncZwiftItem = new ToolStripMenuItem("Sync &Zwift (Web Portal)...", SourceThemes.CreateIcon(AppTheme.Zwift), (s, e) => SyncZwiftWeb());
            var importZwiftItem = new ToolStripMenuItem("Load Zwift .&FIT Folder...", SourceThemes.CreateImportIcon(AppTheme.Zwift), (s, e) => LoadZwiftFolder());
            var syncWahooItem = new ToolStripMenuItem("Sync &Wahoo Cloud (Web Portal)...", SourceThemes.CreateIcon(AppTheme.WahooKickr), (s, e) => SyncWahooWeb());
            var importWahooItem = new ToolStripMenuItem("Load Wahoo KICKR / ELEMNT (.&FIT Folder)...", SourceThemes.CreateImportIcon(AppTheme.WahooKickr), (s, e) => LoadWahooFolder());
            var importAppleWatchItem = new ToolStripMenuItem("Import &Apple Watch (HealthFit .FIT / export.xml)...", SourceThemes.CreateImportIcon(AppTheme.Apple), (s, e) => ImportAppleWatchData());
            var syncOuraApiItem = new ToolStripMenuItem("Sync &Oura Ring (API Token)...", SourceThemes.CreateIcon(AppTheme.Oura), (s, e) => SyncOuraApi());
            var importOuraItem = new ToolStripMenuItem("Import Oura Ring (.&JSON File)...", SourceThemes.CreateImportIcon(AppTheme.Oura), (s, e) => ImportOuraData());
            var syncPolarItem = new ToolStripMenuItem("Sync &Polar Flow (Web Portal)...", SourceThemes.CreateIcon(AppTheme.Polar), (s, e) => SyncPolarWeb());
            var importPolarItem = new ToolStripMenuItem("Import Polar Flow (.&TCX / .FIT File)...", SourceThemes.CreateImportIcon(AppTheme.Polar), (s, e) => ImportPolarData());
            var generateSamplesItem = new ToolStripMenuItem("Generate &Sample Test Files on Desktop (Dev Test)", CreateMenuIcon("generateSamples"), (s, e) => GenerateOfflineTestFixtures());
            var clearAdditionalItem = new ToolStripMenuItem("Clear Imported Additional Sources", CreateMenuIcon("clearAdditional"), (s, e) => ClearCachedAdditionalSources());
            var buildWorkoutItem = new ToolStripMenuItem("&Structured Workout Builder (.FIT / .ZWO / .MRC)...", CreateMenuIcon("importZwift"), (s, e) => { using var f = new StructuredWorkoutBuilderForm(ThemePalette.Get(currentTheme, isDarkMode)); f.ShowDialog(this); });

            importMultiSourceMenu.Text = "&Sample Data && Clear Sources...";
            importMultiSourceMenu.DropDownItems.Add(generateSamplesItem);
            importMultiSourceMenu.DropDownItems.Add(clearAdditionalItem);

            dataMenu.DropDownItems.Add(syncGarminApiItem);
            dataMenu.DropDownItems.Add(loadGarminItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncStravaApiItem);
            dataMenu.DropDownItems.Add(importStravaArchiveItem);
            dataMenu.DropDownItems.Add(clearStravaItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncOuraApiItem);
            dataMenu.DropDownItems.Add(importOuraItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncZwiftItem);
            dataMenu.DropDownItems.Add(importZwiftItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncWahooItem);
            dataMenu.DropDownItems.Add(importWahooItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(importAppleWatchItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(syncPolarItem);
            dataMenu.DropDownItems.Add(importPolarItem);
            dataMenu.DropDownItems.Add(new ToolStripSeparator());
            dataMenu.DropDownItems.Add(importMultiSourceMenu);
            // 2. Themes Menu
            var themesMenu = new ToolStripMenuItem("&Themes", CreateMenuIcon("themesHeader"));
            menuThemeDefault = new("&Windows", CreateMenuIcon("themeDefault"), (s, e) => SelectTheme(AppTheme.Default)) {
                Tag = AppTheme.Default
            };
            menuThemeMacOs = new("&Apple", OsThemes.CreateIcon(AppTheme.MacOs), (s, e) => SelectTheme(AppTheme.MacOs)) {
                Tag = AppTheme.MacOs
            };
            menuThemeLinux = new("&Linux", OsThemes.CreateIcon(AppTheme.Linux), (s, e) => SelectTheme(AppTheme.Linux)) {
                Tag = AppTheme.Linux
            };
            menuThemeDolphins = new("&Miami Dolphins", CreateMenuIcon("themeDolphins"), (s, e) => SelectTheme(AppTheme.MiamiDolphins)) {
                Tag = AppTheme.MiamiDolphins
            };
            menuThemePanthers = new("&Florida Panthers", CreateMenuIcon("themePanthers"), (s, e) => SelectTheme(AppTheme.FloridaPanthers)) {
                Tag = AppTheme.FloridaPanthers
            };
            menuThemeInterMiami = new("&Inter Miami CF", CreateMenuIcon("themeInterMiami"), (s, e) => SelectTheme(AppTheme.InterMiamiCf)) {
                Tag = AppTheme.InterMiamiCf
            };
            menuThemeHeat = new("Miami &Heat", CreateMenuIcon("themeHeat"), (s, e) => SelectTheme(AppTheme.MiamiHeat)) {
                Tag = AppTheme.MiamiHeat
            };
            menuThemeMarlins = new("Miami Ma&rlins", CreateMenuIcon("themeMarlins"), (s, e) => SelectTheme(AppTheme.MiamiMarlins)) {
                Tag = AppTheme.MiamiMarlins
            };
            menuThemeCardinals = new("&Arizona Cardinals", CreateMenuIcon("themeCardinals"), (s, e) => SelectTheme(AppTheme.ArizonaCardinals)) {
                Tag = AppTheme.ArizonaCardinals
            };
            menuThemePatriots = new("&New England Patriots", CreateMenuIcon("themePatriots"), (s, e) => SelectTheme(AppTheme.NewEnglandPatriots)) {
                Tag = AppTheme.NewEnglandPatriots
            };
            menuThemeAek = new("A&EK Athens F.C.", CreateMenuIcon("themeAek"), (s, e) => SelectTheme(AppTheme.AekAthens)) {
                Tag = AppTheme.AekAthens
            };
            menuThemeUsa = new("USA", CreateCompactFlagIcon(true), (s, e) => SelectTheme(AppTheme.Usa)) {
                Tag = AppTheme.Usa
            };
            menuThemeGreece = new("Greece", CreateCompactFlagIcon(false), (s, e) => SelectTheme(AppTheme.Greece)) {
                Tag = AppTheme.Greece
            };
            menuThemeSpartathlon = new("&Spartathlon", CreateMenuIcon("themeSpartathlon"), (s, e) => SelectTheme(AppTheme.Spartathlon)) {
                Tag = AppTheme.Spartathlon
            };
            menuThemeGarmin = new("&Garmin", SourceThemes.CreateIcon(AppTheme.Garmin), (s, e) => SelectTheme(AppTheme.Garmin)) {
                Tag = AppTheme.Garmin
            };
            menuThemeStrava = new("&Strava", SourceThemes.CreateIcon(AppTheme.Strava), (s, e) => SelectTheme(AppTheme.Strava)) {
                Tag = AppTheme.Strava
            };
            menuThemeWahoo = new("&Wahoo KICKR", SourceThemes.CreateIcon(AppTheme.WahooKickr), (s, e) => SelectTheme(AppTheme.WahooKickr)) {
                Tag = AppTheme.WahooKickr
            };
            menuThemeApple = new("&Apple Fitness", SourceThemes.CreateIcon(AppTheme.Apple), (s, e) => SelectTheme(AppTheme.Apple)) {
                Tag = AppTheme.Apple
            };
            menuThemeZwift = new("&Zwift", SourceThemes.CreateIcon(AppTheme.Zwift), (s, e) => SelectTheme(AppTheme.Zwift)) {
                Tag = AppTheme.Zwift
            };
            menuThemePolar = new("&Polar Flow", SourceThemes.CreateIcon(AppTheme.Polar), (s, e) => SelectTheme(AppTheme.Polar)) {
                Tag = AppTheme.Polar
            };
            menuThemeOura = new("&Oura Ring", SourceThemes.CreateIcon(AppTheme.Oura), (s, e) => SelectTheme(AppTheme.Oura)) {
                Tag = AppTheme.Oura
            };
            menuThemeCustom = new("&Custom Theme...", CustomThemeManager.CreateIcon(), (s, e) => { using var d = new CustomThemeDialog(); if(d.ShowDialog(this) == DialogResult.OK) { menuThemeCustom.Image = CustomThemeManager.CreateIcon(); SelectTheme(AppTheme.Custom); } }) {
                Tag = AppTheme.Custom
            };

            var osMenu = new ToolStripMenuItem("&Operating System", CreateMenuIcon("themeDefault"));
            var menuThemeRpi = new ToolStripMenuItem("&Raspberry Pi", OsThemes.CreateRaspberryPiIcon(), (s, e) => SelectTheme(AppTheme.RaspberryPi)) { Tag = AppTheme.RaspberryPi };
            var menuThemeArduino = new ToolStripMenuItem("&Arduino UNO Q", OsThemes.CreateArduinoIcon(), (s, e) => SelectTheme(AppTheme.ArduinoUnoQ)) { Tag = AppTheme.ArduinoUnoQ };
            var menuThemeJetson = new ToolStripMenuItem("NVIDIA &Jetson", OsThemes.CreateSbcIcon(AppTheme.NvidiaJetson), (s, e) => SelectTheme(AppTheme.NvidiaJetson)) { Tag = AppTheme.NvidiaJetson };
            var menuThemeBeagle = new ToolStripMenuItem("&BeagleBone / BeagleBoard", OsThemes.CreateSbcIcon(AppTheme.BeagleBoard), (s, e) => SelectTheme(AppTheme.BeagleBoard)) { Tag = AppTheme.BeagleBoard };
            var menuThemeArmbian = new ToolStripMenuItem("&Orange / Banana / Radxa", OsThemes.CreateSbcIcon(AppTheme.Armbian), (s, e) => SelectTheme(AppTheme.Armbian)) { Tag = AppTheme.Armbian };
            var menuThemeTinker = new ToolStripMenuItem("ASUS &Tinker Board", OsThemes.CreateSbcIcon(AppTheme.AsusTinker), (s, e) => SelectTheme(AppTheme.AsusTinker)) { Tag = AppTheme.AsusTinker };
            osMenu.DropDownItems.AddRange(new ToolStripItem[] { menuThemeDefault, menuThemeMacOs, menuThemeLinux, new ToolStripSeparator(), menuThemeRpi, menuThemeArduino, menuThemeJetson, menuThemeBeagle, menuThemeArmbian, menuThemeTinker });
            var teamMenu = new ToolStripMenuItem("&Team", CreateMenuIcon("racesHeader"));
            teamMenu.DropDownItems.AddRange(new ToolStripItem[] { menuThemeAek, menuThemeCardinals, menuThemePanthers, menuThemeInterMiami, menuThemeDolphins, menuThemeHeat, menuThemeMarlins, menuThemePatriots });
            var countryMenu = new ToolStripMenuItem("&Country", CreateCompactFlagIcon(true));

            foreach(var cont in new[] { ("Africa", AppTheme.CountryKenya), ("Asia", AppTheme.CountryJapan), ("Europe", AppTheme.Greece), ("North America", AppTheme.Usa), ("Oceania", AppTheme.CountryAustralia), ("South America", AppTheme.CountryBrazil) }) {
                var cSub = new ToolStripMenuItem(cont.Item1, cont.Item2 == AppTheme.Usa ? CreateCompactFlagIcon(true) : (cont.Item1 == "Europe" ? WorldFlagRenderer.CreateEuFlagIcon() : StateAndCountryThemes.CreateFlagIcon(cont.Item2)));
                var items = new List<ToolStripMenuItem>();

                if(cont.Item1 == "North America")
                    items.Add(menuThemeUsa);

                if(cont.Item1 == "Europe")
                    items.Add(menuThemeGreece);

                foreach(var c in StateAndCountryThemes.GetContinentCountries(cont.Item1)) {
                    var t = c.Theme;
                    items.Add(new ToolStripMenuItem(c.Name, null, (s, e) => SelectTheme(t)) { Tag = t });
                }

                foreach(var it in items.OrderBy(x => x.Text, StringComparer.OrdinalIgnoreCase))
                    cSub.DropDownItems.Add(it);
                cSub.DropDownOpening += (_, _) => {
                    foreach(ToolStripItem sub in cSub.DropDownItems) {
                        if(sub is ToolStripMenuItem mi && mi.Image == null && mi.Tag is AppTheme th)
                            mi.Image = StateAndCountryThemes.CreateFlagIcon(th);
                    }
                };
                countryMenu.DropDownItems.Add(cSub);
            }

            var stateMenu = new ToolStripMenuItem("&State", StateAndCountryThemes.CreateFlagIcon(AppTheme.StateArizona));

            foreach(var (regName, regIcon) in new[] { ("Northeast", AppTheme.StateNewYork), ("Midwest", AppTheme.StateOhio), ("South", AppTheme.StateTexas), ("West", AppTheme.StateArizona) }) {
                var rSub = new ToolStripMenuItem(regName, StateAndCountryThemes.CreateFlagIcon(regIcon));

                foreach(var st in StateAndCountryThemes.GetStatesByRegion(regName)) {
                    var t = st.Theme;
                    rSub.DropDownItems.Add(new ToolStripMenuItem(st.Name, null, (s, e) => SelectTheme(t)) { Tag = t });
                }
                rSub.DropDownOpening += (_, _) => {
                    foreach(ToolStripItem sub in rSub.DropDownItems) {
                        if(sub is ToolStripMenuItem mi && mi.Image == null && mi.Tag is AppTheme th)
                            mi.Image = StateAndCountryThemes.CreateFlagIcon(th);
                    }
                };
                stateMenu.DropDownItems.Add(rSub);
            }

            var appsMenu = new ToolStripMenuItem("&Apps && Devices", CreateAppsAndDevicesIcon());
            appsMenu.DropDownItems.AddRange(new ToolStripItem[] { menuThemeGarmin, menuThemeStrava, menuThemeWahoo, menuThemeApple, menuThemeZwift, menuThemePolar, menuThemeOura });
            var collegeMenu = new ToolStripMenuItem("&College", SouthFloridaTeamThemes.CreateIcon(AppTheme.CollegeAsu));

            foreach(var col in SouthFloridaTeamThemes.GetCollegesAlphabetical()) {
                var ct = col.Theme;
                collegeMenu.DropDownItems.Add(new ToolStripMenuItem(col.Name, null, (s, e) => SelectTheme(ct)) { Tag = ct });
            }

            collegeMenu.DropDownOpening += (_, _) => { foreach(ToolStripItem sub in collegeMenu.DropDownItems) if(sub is ToolStripMenuItem mi && mi.Image == null && mi.Tag is AppTheme th) mi.Image = SouthFloridaTeamThemes.CreateIcon(th); };
            themesMenu.DropDownItems.AddRange(new ToolStripItem[] { osMenu, teamMenu, collegeMenu, countryMenu, stateMenu, appsMenu, new ToolStripSeparator(), menuThemeSpartathlon, new ToolStripSeparator(), menuThemeCustom });

            // 2b. Units Menu (Imperial vs. Metric)
            var unitsMenu = new ToolStripMenuItem("&Units", LoadCustomMenuIconFile("units.png") ?? CreateMenuIcon("unitsHeader"));
            menuUnitsImperial = new ToolStripMenuItem("&Imperial (mi / yd / ft)", CreateMenuIcon("unitsImperial"), (s, e) => SelectUnits(false)) {
                Checked = !isMetricUnits
            };
            menuUnitsMetric = new ToolStripMenuItem("&Metric (km / m)", CreateMenuIcon("unitsMetric"), (s, e) => SelectUnits(true)) {
                Checked = isMetricUnits
            };
            unitsMenu.DropDownItems.Add(menuUnitsImperial);
            unitsMenu.DropDownItems.Add(menuUnitsMetric);

            // 3. Races Menu (Countdown, Pace Calculator, Mileage Goals, UltraSignup PRs & Live Summary)
            var racesMenu = new ToolStripMenuItem("&Races", CreateMenuIcon("racesHeader"));
            var addRaceItem = new ToolStripMenuItem("&Add/View Races...", CreateAddRaceIcon(), (s, e) => { using var dlg = new AddRaceForm(WorkoutHelper.Load(), ThemePalette.Get(currentTheme, isDarkMode), isMetricUnits, Icon.FromHandle(CreateAddRaceIcon().GetHicon())); dlg.ShowDialog(this); workoutDataStore = WorkoutHelper.Load(); UpdateKpiCards(); UpdateFancySummary(); });
            var openRaceGoalsItem = new ToolStripMenuItem("&Upcoming Races...", CreateMenuIcon("raceGoals"), (s, e) => OpenRaceGoalsDialog());
            var openUltraSignupPrsItem = new ToolStripMenuItem("&UltraSignup Personal Records (PRs)...", CreateMenuIcon("ultraSignupPrs"), (s, e) => OpenUltraSignupPrDialog());
            var raceSummaryMenuItem = new ToolStripMenuItem("Next Race: None set") { Enabled = false };
            racesMenu.DropDownItems.Add(addRaceItem);
            racesMenu.DropDownItems.Add(openRaceGoalsItem);
            racesMenu.DropDownItems.Add(openUltraSignupPrsItem);
            racesMenu.DropDownItems.Add(new ToolStripSeparator());
            racesMenu.DropDownItems.Add(raceSummaryMenuItem);
            racesMenu.DropDownOpening += (s, e) => {
                raceSummaryMenuItem.Text = BuildRaceGoalMenuSummary();
            };
            // 3b. Training Menu (Weekly & Monthly Boards)
            var trainingMenu = new ToolStripMenuItem("&Training", CreateMenuIcon("fitness"));
            var openGoalsItem = new ToolStripMenuItem("&Weekly && Annual Goals...", CreateGoalsIcon(), (s, e) => { using var dlg = new GoalsForm(WorkoutHelper.Load(), allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits, Icon.FromHandle(CreateGoalsIcon().GetHicon())) { OnSyncDashboardWeek = (ws, we) => { dtpStart.Value = ws; dtpEnd.Value = we; ApplyFilters(); } }; dlg.ShowDialog(this); workoutDataStore = WorkoutHelper.Load(); UpdateKpiCards(); UpdateFancySummary(); });

            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Weekly Training Plan...", CreateMenuIcon("weeklyPlan"), (s, e) => {
                using var dlg = new WeeklyTrainingPlanForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits);
                dlg.ShowDialog(this);
            }));

            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Monthly Training Plan...", CreateMenuIcon("monthlyPlan"), (s, e) => {
                using var dlg = new MonthlyTrainingPlanForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode), dtpStart.Value.Date, isMetricUnits);
                dlg.ShowDialog(this);
            }));
            trainingMenu.DropDownItems.Add(new ToolStripSeparator());
            trainingMenu.DropDownItems.Add(openGoalsItem);
            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Race Pace && Split Calculator...", RacePaceCalculatorForm.CreateCalculatorBitmap(), (s, e) => { using var calcDlg = new RacePaceCalculatorForm(ThemePalette.Get(currentTheme, isDarkMode), isMetricUnits); calcDlg.ShowDialog(this); }));
            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("Running Pace &Chart && Matrix...", RunningPaceMatrixForm.CreateMatrixBitmap(), (s, e) => { using var matrixDlg = new RunningPaceMatrixForm(ThemePalette.Get(currentTheme, isDarkMode)); matrixDlg.ShowDialog(this); }));
            trainingMenu.DropDownItems.Add(new ToolStripSeparator());

            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("&Edit Selected Workout Notes / RPE...", CreateMenuIcon("editNotes"), (s, e) => {
                if(dgvWorkouts.CurrentRow != null && dgvWorkouts.CurrentRow.Index >= 0)
                    dgvWorkouts_CellDoubleClick(dgvWorkouts, new DataGridViewCellEventArgs(0, dgvWorkouts.CurrentRow.Index));
            }));
            trainingMenu.DropDownItems.Add(new ToolStripSeparator());

            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("Shoe & Bike &Gear Mileage Tracker...", CreateMenuIcon("gear"), (s, e) => {
                using var gearDlg = new GearTrackerForm(workoutDataStore, allWorkouts, this.Icon, currentTheme, isDarkMode);
                gearDlg.ShowDialog(this);
                dgvWorkouts.Invalidate();
            }));

            trainingMenu.DropDownItems.Add(new ToolStripMenuItem("Multi-Sport &Bricks && Stage Races...", CreateMenuIcon("bricks"), (s, e) => {
                var grouped = WorkoutHelper.DetectBricksAndStages(filteredWorkouts, workoutDataStore);

                if(grouped.Count == 0) {
                    MessageBox.Show(this, "No back-to-back Brick sessions (<=45 min gap) or multi-day Race/Key stage blocks were found in the active filter.", "Bricks & Stage Races", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var groupDlg = new BrickAndStageSummaryForm(grouped, this.Icon, currentTheme, isDarkMode);
                groupDlg.ShowDialog(this);
            }));
            trainingMenu.DropDownItems.Add(new ToolStripSeparator());
            trainingMenu.DropDownItems.Add(buildWorkoutItem);
            // 4. Help Menu
            var helpMenu = new ToolStripMenuItem("&Help", CreateMenuIcon("helpHeader")) { ImageScaling = ToolStripItemImageScaling.None };
            var mainDashboardGuideItem = new ToolStripMenuItem("&Main Dashboard — Features && Examples...", CreateMenuIcon("guide"), (s, e) => ShowMainDashboardHelp());
            var docsItem = new ToolStripMenuItem("&User Guide && API Docs (DocFX)", CreateMenuIcon("docs"), (s, e) => OpenAppDocumentation());
            helpMenu.DropDownItems.Add(mainDashboardGuideItem);
            helpMenu.DropDownItems.Add(docsItem);
            // 5. About Menu & Right-Aligned Status Badges
            var aboutMenu = new ToolStripMenuItem("&About", CreateMenuIcon("aboutHeader"), menuAbout_Click) { ImageScaling = ToolStripItemImageScaling.None };
            lblActiveThemeBadge = new ToolStripLabel {
                Alignment = ToolStripItemAlignment.Right,
                Font = new Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                Padding = new Padding(0, 0, 12, 0),
                Text = "Theme: Default (Light)"
            };
            lblActiveUnitsBadge = new ToolStripLabel {
                Alignment = ToolStripItemAlignment.Right,
                Font = new Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                Padding = new Padding(0, 0, 14, 0),
                Text = isMetricUnits ? "Units: Metric" : "Units: Imperial"
            };
            mainMenuStrip.Items.Add(dataMenu);
            mainMenuStrip.Items.Add(themesMenu);
            mainMenuStrip.Items.Add(unitsMenu);
            var dateFmtMenu = new ToolStripMenuItem("&Date Format", DateFormatManager.CreateMenuIcon());
            dateFmtMenu.DropDown.ImageScalingSize = new Size(28, 28);
            dateFormatMenuItems = new ToolStripMenuItem[DateFormatManager.Options.Length];

            for(int i = 0; i < DateFormatManager.Options.Length; i++) {
                var opt = DateFormatManager.Options[i];
                bool chk = opt.Pattern == DateFormatManager.CurrentPattern;
                var mi = new ToolStripMenuItem(opt.Label, DateFormatManager.CreateOptionIcon(opt.Badge, chk), (s, e) => SelectDateFormat(opt.Pattern)) { Checked = chk, Tag = opt };
                dateFormatMenuItems[i] = mi;
                dateFmtMenu.DropDownItems.Add(mi);
            }

            mainMenuStrip.Items.Add(dateFmtMenu);
            mainMenuStrip.Items.Add(racesMenu);
            mainMenuStrip.Items.Add(trainingMenu);

            static Bitmap CreateLifeCalendarIcon() {
                var bmp = new Bitmap(28, 28);
                using(var g = Graphics.FromImage(bmp)) {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);
                    using var sh = new SolidBrush(Color.FromArgb(45, 15, 23, 42));
                    g.FillRectangle(sh, 4, 7, 21, 19);
                    using var bg = new SolidBrush(Color.FromArgb(248, 250, 252));
                    using var bd = new Pen(Color.FromArgb(51, 65, 85), 1.4f);
                    g.FillRectangle(bg, 3, 6, 21, 19);
                    g.DrawRectangle(bd, 3, 6, 21, 19);
                    using var hd = new SolidBrush(Color.FromArgb(14, 165, 233));
                    g.FillRectangle(hd, 3, 6, 21, 6);
                    using var rg = new Pen(Color.FromArgb(30, 41, 59), 2.2f);
                    g.DrawLine(rg, 8, 3, 8, 8);
                    g.DrawLine(rg, 19, 3, 19, 8);
                    using var d1 = new SolidBrush(Color.FromArgb(100, 116, 139));
                    using var d2 = new SolidBrush(Color.FromArgb(139, 92, 246));
                    using var d3 = new SolidBrush(Color.FromArgb(13, 148, 136));
                    g.FillRectangle(d1, 6, 14, 3, 3);
                    g.FillRectangle(d2, 12, 14, 3, 3);
                    g.FillRectangle(d3, 18, 14, 3, 3);
                    g.FillRectangle(d3, 6, 19, 3, 3);
                    g.FillRectangle(d1, 12, 19, 3, 3);
                    g.FillRectangle(d2, 18, 19, 3, 3);
                }
                return bmp;
            }

            var calendarMenu = new ToolStripMenuItem("&Calendar", CreateLifeCalendarIcon(), (s, e) => {
                using var dlg = new CalendarForm(WorkoutHelper.Load(), ThemePalette.Get(currentTheme, isDarkMode), MultiSourceDeduplicator.DeduplicateAllSources(allWorkouts.Count > 0 ? allWorkouts : GarminApiClient.LoadCachedWorkouts().Concat(MultiSourceStorageHelper.LoadAllAdditionalSources()).ToList()), isMetricUnits, Icon.FromHandle(CreateLifeCalendarIcon().GetHicon()));
                dlg.ShowDialog(this);
                workoutDataStore = WorkoutHelper.Load();
            });
            mainMenuStrip.Items.Add(calendarMenu);
            // Reports Menu (Training Log, Health Status, Race Readiness, Volume, Gear & PRs)
            var reportsMenu = new ToolStripMenuItem("&Reports", CreateReportsIcon());
            void AddReportItem(string label, ReportCategory cat) => reportsMenu.DropDownItems.Add(new ToolStripMenuItem(label, CreateReportSubIcon(cat), (s, e) => { using var dlg = new ReportsForm(cat, filteredWorkouts, workoutDataStore, ThemePalette.Get(currentTheme, isDarkMode), isMetricUnits, dtpStart.Value.Date, dtpEnd.Value.Date, Icon.FromHandle(CreateReportSubIcon(cat).GetHicon())); dlg.ShowDialog(this); }));
            AddReportItem("&Training Log...", ReportCategory.TrainingLog);
            AddReportItem("&Health Status...", ReportCategory.HealthStatus);
            reportsMenu.DropDownItems.Add(new ToolStripSeparator());
            AddReportItem("&Race Readiness && Taper...", ReportCategory.RaceReadiness);
            AddReportItem("&Volume && Intensity Distribution...", ReportCategory.VolumeDistribution);
            AddReportItem("&Gear && Equipment Mileage...", ReportCategory.GearMileage);
            AddReportItem("&Personal Records (PRs) Summary...", ReportCategory.PersonalRecords);
            mainMenuStrip.Items.Add(reportsMenu);
            mainMenuStrip.Items.Add(helpMenu);
            mainMenuStrip.Items.Add(aboutMenu);

            foreach(ToolStripItem it in mainMenuStrip.Items) {
                it.ImageScaling = ToolStripItemImageScaling.None;

                if(it is ToolStripMenuItem mi && mi.DropDown is ToolStripDropDownMenu dd) {
                    dd.ImageScalingSize = new Size(28, 28);
                    foreach(ToolStripItem s in dd.Items) {
                        s.ImageScaling = ToolStripItemImageScaling.None;
                        if(s is ToolStripMenuItem sm && sm.DropDown is ToolStripDropDownMenu sdd) {
                            sdd.ImageScalingSize = new Size(28, 28);
                            foreach(ToolStripItem l in sdd.Items)
                                l.ImageScaling = ToolStripItemImageScaling.None;
                        }
                    }
                }
            }

            mainMenuStrip.Items.Add(lblActiveUnitsBadge);
            mainMenuStrip.Items.Add(lblActiveThemeBadge);
            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);
            FormHelpDialog.ApplyToForm(this);
            InitializeCustomTitleBar();
            pnlTop.Dock = DockStyle.Top;
            mainMenuStrip.SendToBack();
        }

        /// <summary>
        /// Scales the source menu icon bitmap to the target square pixel size using high-quality bicubic interpolation.
        /// </summary>
        /// <param name="src">The source <see cref="Image"/> to scale.</param>
        /// <param name="size">The target width and height in pixels.</param>
        /// <returns>A scaled <see cref="Bitmap"/> of dimensions <paramref name="size"/> by <paramref name="size"/>.</returns>
        private static Bitmap ScaleMenuBitmap(Image src, int size) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.DrawImage(src, 0, 0, size, size);
            return bmp;
        }

        /// <summary>
        /// Gets or executes <c>CreateTaperIcon</c>.
        /// </summary>
        private static Bitmap CreateTaperIcon() {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.FromArgb(15, 118, 110));
            g.FillEllipse(bg, 2, 2, 24, 24);
            using var band = new SolidBrush(Color.FromArgb(70, 52, 211, 153));
            g.FillRectangle(band, 5, 7, 18, 6);
            using var pen = new Pen(Color.FromArgb(110, 231, 183), 2.2f);
            g.DrawLines(pen, new[] { new Point(6, 21), new Point(11, 19), new Point(16, 13), new Point(22, 9) });
            using var star = new SolidBrush(Color.FromArgb(250, 204, 21));
            g.FillEllipse(star, 19, 7, 5, 5);
            return b;
        }

        /// <summary>
        /// Executes the <c>CreateMenuIcon</c> operation.
        /// </summary>
        /// <param name="kind">The kind parameter.</param>
        /// <returns>The resulting value.</returns>
        private Bitmap CreateMenuIcon(string kind) {
            if(kind == "aboutApp")
                return SpartanLogoRenderer.Render(64);
            // Strict exact filename mapping to SpartanMetrics\Icons
            string? exactFileName = kind switch {
                "dataHeader" => "data.png",
                "syncGarmin" => "sync_garmin_connect.png",
                "loadGarminFolder" => "load_garmin_fit_folder.png",
                "syncStrava" => "sync_strava_web_login.png",
                "importStrava" => "import_strava_export.png",
                "clearStrava" => "clear_imported_strava_data.jpeg",
                "editNotes" => "edit_selected_workout_notes.png",
                "gear" => "shoe_bike_gear.png",
                "bricks" => "bricks_stage_races.png",
                "themesHeader" => "themes.png",
                "themeDolphins" => "miami_dolphins.jpeg",
                "themePanthers" => "florida_panthers.png",
                "themeInterMiami" => "inter_miami_cf.png",
                "themeHeat" => "miami_heat.png",
                "themeMarlins" => "miami_marlins.png",
                "themeCardinals" => "arizona_cardinals.png",
                "themePatriots" => "new_england_patriots.png",
                "themeDefault" => "theme_default.png",
                "themeAek" => "aek_athens.png",
                "themeUsa" => "usa.png",
                "themeGreece" => "greece.png",
                "themeSpartathlon" => "spartathlon.png",
                "racesHeader" => "races.png",
                "raceGoals" => "race_pace_goals.jpeg",
                "fitness" => "fitness_form.png",
                "analyticsHeader" => "analytics_header.png",
                "painBodyMap" => "pain_body_map.png",
                "importBiometrics" => "import_biometrics.png",
                "trainingDigest" => "training_digest.png",
                "planTemplates" => "plan_templates.png",
                "heatFueling" => "heat_fueling.png",
                "importAdditional" => "import_additional.png",
                "importZwift" => "import_zwift.png",
                "importWahoo" => "import_wahoo.png",
                "importAppleWatch" => "import_apple_watch.png",
                "importOura" => "import_oura.png",
                "importPolar" => "import_polar.png",
                "generateSamples" => "generate_samples.png",
                "clearAdditional" => "clear_additional.png",
                "unitsImperial" => "units_imperial.png",
                "unitsMetric" => "units_metric.png",
                "ultraSignupPrs" => "ultrasignup_prs.png",
                "weeklyPlan" => "weekly_plan.png",
                "monthlyPlan" => "monthly_plan.png",
                "aerobic" => "aerobic_te.png",
                "helpHeader" => "help_header.png",
                "aboutHeader" => "about_header.png",
                "guide" => "user_guide.png",
                "docs" => "user_guide_api_docs.png",
                _ => null
            };

            if(exactFileName != null) {
                var loaded = LoadCustomMenuIconFile(exactFileName);

                if(loaded != null)
                    return ScaleMenuBitmap(loaded, 28);
            }

            if(kind is "themePanthers" or "themeInterMiami" or "themeHeat" or "themeMarlins") {
                AppTheme southFloridaTheme = kind switch {
                    "themePanthers" => AppTheme.FloridaPanthers,
                    "themeInterMiami" => AppTheme.InterMiamiCf,
                    "themeHeat" => AppTheme.MiamiHeat,
                    _ => AppTheme.MiamiMarlins
                };
                return SouthFloridaTeamThemes.CreateIcon(southFloridaTheme, 28);
            }

            if(kind == "themeSpartathlon") {
                Bitmap? spartathlonBmp = LoadSpartathlonMenuIcon();

                if(spartathlonBmp != null)
                    return ScaleMenuBitmap(spartathlonBmp, 28);
            }

            // Procedural 16x16 fallback for items without a custom file
            int sz = 28;
            var bmp = new Bitmap(sz, sz);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            switch(kind) {
                case "themeDefault":
                    using(var winBlue = new SolidBrush(Color.FromArgb(0, 120, 215))) {
                        g.FillRectangle(winBlue, 2, 2, 5, 5);
                        g.FillRectangle(winBlue, 9, 2, 5, 5);
                        g.FillRectangle(winBlue, 2, 9, 5, 5);
                        g.FillRectangle(winBlue, 9, 9, 5, 5);
                    }
                    break;
                case "helpHeader":
                    using(var bgBrush = new SolidBrush(Color.FromArgb(45, 125, 210)))
                        g.FillEllipse(bgBrush, 1, 1, 18, 18);
                    using(var font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel))
                    using(var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("?", font, Brushes.White, new RectangleF(0, 0, 28, 28), sf);
                    break;
                default:
                    using(var infoBrush = new SolidBrush(Color.FromArgb(52, 152, 136)))
                        g.FillEllipse(infoBrush, 1, 1, 18, 18);
                    using(var font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel))
                    using(var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("i", font, Brushes.White, new RectangleF(0, 0, 28, 28), sf);
                    break;
            }
            return bmp;
        }

        /// <summary>
        /// Locates and scales a custom icon file into a 16x16 menu bitmap.
        /// </summary>
        /// <param name="exactFileName">The exact filename inside the Icons directory.</param>
        /// <returns>A 16x16 Bitmap if the file exists; otherwise null.</returns>
        private static Bitmap? LoadCustomMenuIconFile(string exactFileName) {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string solutionRoot = Path.GetFullPath(Path.Combine(projectRoot, ".."));
            string[] candidates = new[] {
                Path.Combine(baseDir, "Icons", exactFileName),
                Path.Combine(projectRoot, "Icons", exactFileName),
                Path.Combine(solutionRoot, "Icons", exactFileName)
            };
            string? path = candidates.FirstOrDefault(File.Exists);

            if(path == null)
                return null;

            try {
                byte[] bytes = File.ReadAllBytes(path);
                using var ms = new MemoryStream(bytes);
                using var src = Image.FromStream(ms);
                var scaled = new Bitmap(28, 28);
                using var g = Graphics.FromImage(scaled);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(src, new Rectangle(0, 0, 28, 28));
                return scaled;
            }
            catch {
                return null;
            }
        }

        /// <summary>
        /// Loads and scales the official Spartathlon runner emblem from spartathlon_icon.png onto a Steel Blue badge.
        /// A 16x16  if found; otherwise .
        /// </summary>
        private static Bitmap? LoadSpartathlonMenuIcon() {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string[] candidates = new[] {
                Path.Combine(baseDir, "spartathlon_icon.png"),
                Path.Combine(baseDir, "SpartanMetrics", "spartathlon_icon.png"),
                Path.Combine(projectRoot, "spartathlon_icon.png"),
                Path.Combine(projectRoot, "SpartanMetrics", "spartathlon_icon.png")
            };
            string? path = candidates.FirstOrDefault(File.Exists);

            if(path == null)
                return null;

            try {
                using var src = new Bitmap(path);
                Rectangle cropRect = src.Width > src.Height
                ? new Rectangle((int)(src.Width * 0.28), (int)(src.Height * 0.04), (int)(src.Width * 0.40), (int)(src.Height * 0.62))
                : new Rectangle(0, 0, src.Width, src.Height);
                var iconBmp = new Bitmap(28, 28);
                using var g = Graphics.FromImage(iconBmp);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using(var bgBrush = new SolidBrush(Color.FromArgb(75, 103, 138)))
                    g.FillEllipse(bgBrush, 0, 0, 15, 15);
                using(var clipPath = new System.Drawing.Drawing2D.GraphicsPath()) {
                    clipPath.AddEllipse(1, 1, 13, 13);
                    g.SetClip(clipPath);
                    g.DrawImage(src, new Rectangle(1, 1, 14, 14), cropRect, GraphicsUnit.Pixel);
                    g.ResetClip();
                }
                using(var ringPen = new Pen(Color.FromArgb(60, 84, 115), 1f))
                    g.DrawEllipse(ringPen, 0.5f, 0.5f, 14f, 14f);
                return iconBmp;
            }
            catch {
                return null;
            }
        }

        ///
        /// Opens the modal Race Countdown, Multi-Sport Pace Calculator, and Mileage Goals dialog.
        ///
        /// <summary>
        /// Creates a unique 28x28 calendar-and-plus icon for Add a Race.
        /// </summary>
        /// <summary>
        /// Creates a unique 28x28 calendar-plus icon for Add a Race.
        /// </summary>
        private static Bitmap CreateAddRaceIcon() {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.FillRectangle(Brushes.White, 3, 5, 18, 18);
            using var hdr = new SolidBrush(Color.FromArgb(29, 78, 216));
            g.FillRectangle(hdr, 3, 5, 18, 5);
            g.DrawRectangle(Pens.SlateGray, 3, 5, 18, 18);
            using var grn = new SolidBrush(Color.FromArgb(22, 163, 74));
            g.FillEllipse(grn, 14, 14, 12, 12);
            using var wht = new Pen(Color.White, 2f);
            g.DrawLine(wht, 20, 17, 20, 23);
            g.DrawLine(wht, 17, 20, 23, 20);
            return b;
        }

        /// <summary>
        /// Creates a unique 28x28 progress-bars and star icon for Weekly &amp; Annual Goals.
        /// </summary>
        private static Bitmap CreateGoalsIcon() {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var b1 = new SolidBrush(Color.FromArgb(22, 163, 74));
            using var b2 = new SolidBrush(Color.FromArgb(37, 99, 235));
            using var b3 = new SolidBrush(Color.FromArgb(234, 88, 12));
            g.FillRectangle(b1, 4, 15, 5, 9);
            g.FillRectangle(b2, 11, 10, 5, 14);
            g.FillRectangle(b3, 18, 5, 5, 19);
            return b;
        }

        /// <summary>
        /// Creates a unique 28x28 document-report icon for the Reports menu.
        /// </summary>
        private static Bitmap CreateReportsIcon() {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.FillRectangle(Brushes.White, 5, 3, 18, 22);
            g.DrawRectangle(Pens.SlateGray, 5, 3, 18, 22);
            using var p = new Pen(Color.FromArgb(37, 99, 235), 2f);
            g.DrawLine(p, 8, 9, 20, 9);
            g.DrawLine(p, 8, 14, 20, 14);
            g.DrawLine(p, 8, 19, 16, 19);
            return b;
        }

        /// <summary>
        /// Creates a unique 28x28 icon for each Reports submenu item.
        /// </summary>
        private static Bitmap CreateReportSubIcon(ReportCategory cat) {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var c = cat switch {
                ReportCategory.TrainingLog => Color.FromArgb(37, 99, 235),
                ReportCategory.HealthStatus => Color.FromArgb(220, 38, 38),
                ReportCategory.RaceReadiness => Color.FromArgb(22, 163, 74),
                ReportCategory.VolumeDistribution => Color.FromArgb(147, 51, 234),
                ReportCategory.GearMileage => Color.FromArgb(234, 88, 12),
                _ => Color.FromArgb(202, 138, 4)
            };
            using var bg = new SolidBrush(c);
            g.FillEllipse(bg, 3, 3, 22, 22);
            using var w = new Pen(Color.White, 2f);

            if(cat == ReportCategory.TrainingLog) {
                g.DrawLine(w, 8, 20, 8, 13);
                g.DrawLine(w, 14, 20, 14, 8);
                g.DrawLine(w, 20, 20, 20, 11);
            }
            else if(cat == ReportCategory.HealthStatus)
                g.DrawLines(w, new[] { new Point(6, 15), new Point(11, 15), new Point(13, 9), new Point(16, 20), new Point(18, 15), new Point(22, 15) });
            else if(cat == ReportCategory.RaceReadiness) {
                g.DrawEllipse(w, 8, 8, 12, 12);
                g.FillEllipse(Brushes.White, 12, 12, 4, 4);
            }
            else if(cat == ReportCategory.VolumeDistribution)
                g.DrawPie(w, 7, 7, 14, 14, 0, 250);
            else if(cat == ReportCategory.GearMileage) {
                g.DrawRectangle(w, 8, 11, 12, 8);
                g.DrawArc(w, 10, 7, 8, 8, 180, 180);
            }

            g.DrawPolygon(w, new[] { new Point(14, 6), new Point(16, 12), new Point(22, 12), new Point(17, 16), new Point(19, 22), new Point(14, 18), new Point(9, 22), new Point(11, 16), new Point(6, 12), new Point(12, 12) });
            return b;
        }

        /// <summary>
        /// Executes the <see cref="OpenRaceGoalsDialog"/> operation.
        /// </summary>
        private void OpenRaceGoalsDialog() {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            WorkoutDataStore store = WorkoutHelper.Load();
            using var dlg = new RaceGoalsForm(store, allWorkouts, palette, dtpStart.Value.Date, isMetricUnits);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Opens the modal UltraSignup Official Personal Records (PRs) and race history dialog.
        /// </summary>
        private void OpenUltraSignupPrDialog() {
            ThemePalette activePalette = ThemePalette.Get(currentTheme, isDarkMode);
            using Bitmap uBmp = CreateMenuIcon("ultraSignupPrs");
            using var dlg = new UltraSignupPrForm(Icon.FromHandle(uBmp.GetHicon()), activePalette, isMetricUnits);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Builds a concise one-line summary of the next upcoming target race and countdown
        /// for display inside the Races dropdown menu.
        /// A formatted string displaying the next upcoming race, date, and days remaining.
        /// </summary>
        private string BuildRaceGoalMenuSummary() {
            WorkoutDataStore store = WorkoutHelper.Load();
            TargetRaceEntry? nextRace = store.TargetRaces
            .Where(r => r.RaceDate.Date >= DateTime.Today)
            .OrderBy(r => r.RaceDate)
            .FirstOrDefault();
            return nextRace == null
            ? "Next Race: None set"
            : $"Next Race: {nextRace.Name} ({nextRace.RaceDate:MM/dd/yyyy} - {(nextRace.RaceDate.Date - DateTime.Today).Days}d)";
        }

        /// <summary>
        /// Displays an interactive guide explaining every panel, KPI card, filter, chart,
        /// and export feature on the Main Dashboard with practical examples.
        /// </summary>
        private void ShowMainDashboardHelp() {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            string body =
            "SpartanMetrics unifies workouts, recovery, gear mileage, race planning, and multi-sport analytics across Garmin, Strava, Wahoo, Apple Health, Zwift, Polar, and Oura.\r\n\r\n" +
            "1. APPS & DEVICES MENU (DATA SYNC & IMPORTS)\r\n" +
            "• Sync Garmin Connect / Strava / Oura Ring: Pull workouts and daily readiness metrics directly from connected accounts.\r\n" +
            "• Load Garmin .FIT Folder / Import Strava Archive / Apple Watch / Zwift / Wahoo / Polar: Import local workout files or generate sample workouts for testing.\r\n" +
            "• Example 1 (Multi-Device Deduplication): If you record a run on both Garmin and Strava, keep Source = 'All (Unique Entries Only)' in the filter bar so SpartanMetrics automatically merges duplicates and counts the run once.\r\n\r\n" +
            "2. THEMES, UNITS, DATE FORMAT & STATUS BADGES\r\n" +
            "• Themes & Dark Mode: Choose from OS, Sports Teams, Countries, States, Colleges, or Device Brand palettes, and toggle Dark Mode anytime.\r\n" +
            "• Units & Date Format: Switch between Imperial (mi / yd / ft) and Metric (km / m) or change date display formats globally.\r\n" +
            "• Readiness Badge (Top Right): Displays your Oura/recovery readiness score (0–100) with color-coded status (Green = Ready, Amber = Moderate, Red = Rest).\r\n" +
            "• Example 2 (Metric Race Prep): Before a European marathon or trail race, click Units -> Metric (km / m) to convert all KPI cards, charts, paces, and goals into kilometers and meters.\r\n\r\n" +
            "3. RACES, TRAINING & REPORTS MENUS\r\n" +
            "• Races -> Add/View Races / Upcoming Races / UltraSignup PRs: Track race countdowns, target paces, aid-station fueling plans, and official UltraSignup PR history.\r\n" +
            "• Training -> Weekly & Annual Goals: Set weekly/annual targets for Run, Bike, Swim, Walk, and Hike with 52-week auto-sync, On Pace/Behind indicators, and consecutive Goal Streak badges.\r\n" +
            "• Training -> Weekly & Monthly Training Plans: Schedule planned workouts, compare Planned vs. Actual completion, and apply training templates.\r\n" +
            "• Training -> Edit Selected Workout Notes / RPE, Shoe & Bike Gear Mileage, Multi-Sport Brick/Stage Grouping: Log RPE/notes, track shoe/bike wear alerts, and group triathlon/stage blocks.\r\n" +
            "• Reports & Export Excel: Open printable/exportable Training Log, Sport Summary, Gear Mileage, or multi-sheet Excel workbooks (including Race & Goals).\r\n" +
            "• Example 3 (Shoe Retirement Alert): Open Training -> Shoe & Bike Gear Mileage to assign shoes to runs and get alerted when a pair crosses 400–500 miles.\r\n\r\n" +
            "4. ANALYTICS MENU (ADVANCED PERFORMANCE TOOLS)\r\n" +
            "• Duration Curve & Critical Speed/Power: View peak pace/power across durations from 1 minute to multi-hour ultra efforts.\r\n" +
            "• Aerobic Decoupling (Pw:Hr): Measure cardiac drift on long aerobic runs/rides to verify endurance durability.\r\n" +
            "• Future Taper PMC Simulator: Project Fitness (CTL), Fatigue (ATL), and Form (TSB) forward into race week.\r\n" +
            "• Pain & Injury Body Map, Biometrics JSON, Training Digest & GPX Elevation Comparison: Track soreness, resting HR/HRV, weekly digests, and elevation profiles.\r\n" +
            "• Example 4 (Taper Check): Open Analytics -> Future Taper PMC Simulator 14 days before race day to test reducing volume by 40% and verify Form (TSB) reaches +5 to +15.\r\n\r\n" +
            "5. FILTER TOOLBAR & SEARCH BAR\r\n" +
            "• Activity, Start Date, End Date & Range: Filter by sport and date preset (This Week, Last 4 Weeks, This Month, This Year, All Time), then click Apply Filter.\r\n" +
            "• Chart Metric & Chart Style: Switch charts between Distance, Duration, Elevation, or Calories and Bar, Line, Area, or Scatter styles.\r\n" +
            "• Search Box: Filter workouts live by sport, source, notes, gear name, weather, or 'race'.\r\n" +
            "• Example 5 (Find Tagged Races): Type 'race' in Search and click Apply Filter to display only workouts flagged as races or key efforts.\r\n\r\n" +
            "6. SIX KPI SUMMARY CARDS & GOALS TRACKER\r\n" +
            "• Total Distance, Workouts, Moving Time, Total Elevation & Avg Heart Rate: Update automatically for whatever filter is active.\r\n" +
            "• GOALS TRACKER Card (Top Right): Shows live weekly completion % for Run, Bike, and Swim. Hover over it to see all 5 sports (including Walk & Hike) + Annual progress, or click anywhere on the card to open Weekly & Annual Goals.\r\n" +
            "• Example 6 (Syncing a Past Week): Click GOALS TRACKER -> pick a past week in Select Week -> click Sync Dashboard to filter the main grid and charts to that exact Monday–Sunday week.\r\n\r\n" +
            "7. INTERACTIVE WORKOUT LOG GRID\r\n" +
            "• Displays Tag, Date, Sport, Source, Miles/Km, Time, Pace/Speed, Avg HR, Max HR, Cadence, Ascent, Aerobic TE, and Calories.\r\n" +
            "• Click any column header to sort ascending/descending; click a row to load its Lap Splits and GPS Route/Elevation tabs; right-click or use Training menu to edit Notes/RPE.\r\n" +
            "• Example 7 (Inspecting Hardest Efforts): Click the Aerobic TE or Miles column header twice to sort descending and inspect your longest or highest-stimulus sessions.\r\n\r\n" +
            "8. TEN BOTTOM CHART & SUMMARY TABS\r\n" +
            "• Distance Bar Chart & Time Bar Chart: Show per-workout bars grouped by Monday–Sunday week with hover readouts. When filtered to a single sport, an amber dashed Weekly Goal line marks your target.\r\n" +
            "• Heart Rate Trend: Plots average and max heart rate progression across filtered sessions.\r\n" +
            "• Fitness & Form (CTL/ATL/TSB): Tracks 42-day Fitness, 7-day Fatigue, and net Form readiness.\r\n" +
            "• Training Load Summary & Performance Summary: Show aggregate totals, sport breakdowns, and your Weekly & Annual Sport Goals table.\r\n" +
            "• Sport Breakdown (Donut) & Weekly Stacked Volume: Compare sport share (%) and stacked weekly volume against your dashed Weekly Goal / Combined Weekly Goal line.\r\n" +
            "• Lap Splits, GPS Route / Elevation & PR Medals: Inspect mile/km lap splits, interactive GPS map + elevation profile, and personal record medals.\r\n" +
            "• Example 8 (Weekly Consistency Audit): Set Activity = Running, Range = Last 4 Weeks -> open Weekly Stacked Volume to see which weeks cleared your dashed Weekly Goal line.\r\n" +
            "• Example 9 (Pacing & Drift Review): Click a long run in the grid -> open Lap Splits to compare first-half vs. second-half pace and heart rate.\r\n" +
            "• Example 10 (Route & Climb Check): Click a trail run or hilly ride -> open GPS Route / Elevation to inspect the course map and climb gradient.";

            FormHelpDialog.Show(this, palette, "Main Dashboard — Features & Examples", "SPARTANMETRICS MAIN DASHBOARD — COMPLETE REFERENCE", body);
        }

        /// <summary>
        /// Executes the <c>OpenFitnessAndFormDocs</c> operation.
        /// </summary>
        private void OpenFitnessAndFormDocs() {
            if(LocalDocsServer.OpenDocumentation("docs/charts-and-analytics.html"))
                return;

            ShowFitnessAndFormHelp();
        }

        /// <summary>
        /// Displays an explanatory dialog describing how Fitness (CTL), Fatigue (ATL),
        /// Form (TSB), and daily Training Stress Score (TSS) are calculated and interpreted.
        /// </summary>
        private void ShowFitnessAndFormHelp() {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            string body =
            "The Fitness & Form chart models how your body adapts to training stress and recovery over time so you can build endurance safely and peak for race day.\r\n\r\n" +
            "1. HOW DAILY TRAINING STRESS (TSS) IS CALCULATED\r\n" +
            "• Heart-Rate Based (hrTSS): When heart rate is recorded, effort is computed using Heart Rate Reserve (TRIMP) normalized so 1 hour at lactate threshold equals 100 TSS.\r\n" +
            "• Duration Fallback: When heart rate is absent (pool swims, strength), TSS is estimated from duration (~50 TSS/hr for aerobic sports; ~35 TSS/hr for strength, walking, or yoga).\r\n\r\n" +
            "2. THE THREE TREND LINES (WITH 60-DAY WARM-UP)\r\n" +
            "• Fitness - Chronic Training Load (CTL, Blue): 42-day rolling weighted average of daily TSS representing long-term aerobic conditioning.\r\n" +
            "• Fatigue - Acute Training Load (ATL, Orange): 7-day rolling weighted average of daily TSS reflecting short-term strain.\r\n" +
            "• Form - Training Stress Balance (TSB, Green): Fitness minus Fatigue (CTL - ATL), showing net freshness.\r\n\r\n" +
            "3. INTERPRETING YOUR FORM (TSB) SCORE\r\n" +
            "• +5 or higher (Fresh / Race Ready): Fatigue has cleared while fitness stays high - ideal for key races.\r\n" +
            "• -10 to +5 (Optimal Training): Balanced load for steady, sustainable progress.\r\n" +
            "• -25 to -10 (Productive Overload): Normal during heavy build blocks and peak marathon/ultra weeks.\r\n" +
            "• Below -25 (High Fatigue / Taper Needed): Heavy accumulated strain; schedule extra recovery.\r\n\r\n" +
            "4. INTERACTIVE CHART TIPS & EXAMPLES\r\n" +
            "• Hover anywhere over the chart to inspect that day's exact Daily TSS, Fitness, Fatigue, and Form.\r\n" +
            "• Example: Filter to a single sport or view combined load using the top Source, Activity, and Date Preset filters before tapering for race week.";

            FormHelpDialog.Show(this, palette, "Fitness & Form (CTL / ATL / TSB) — Guide & Examples", "HOW TO INTERPRET FITNESS, FATIGUE & FORM", body);
        }

        /// <summary>
        /// Opens the bundled DocFX User Guide and API Reference via  on a local
        /// loopback HTTP port, falling back to the hosted GitHub Pages documentation site if local files are absent.
        /// </summary>
        internal static void OpenAppDocumentation() {
            if(LocalDocsServer.OpenDocumentation())
                return;

            string docsHost = string.Join(".", "cnaustin", "github", "io");
            var onlineUri = new UriBuilder("https", docsHost, -1, "SpartanMetrics/").Uri;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                FileName = onlineUri.AbsoluteUri,
                UseShellExecute = true
            });
        }

        /// <summary>
        /// Opens the custom User Guide dialog displaying the complete SpartanMetrics documentation.
        /// </summary>
        private void menuUserGuide_Click(object? sender, EventArgs e) {
            string guideText =
            "1. CONNECTING GARMIN CONNECT (DIRECT API SYNC - NO LOCAL FILES)\n" +
            "   \u2022 Step 1 - Create a Personal API Key: Open Data > Sync Garmin Connect\n" +
            "     (API)... and click the link to open Garmin Connect Account Settings in\n" +
            "     your browser. Under Personal API Key, click Create Key, choose an\n" +
            "     expiration (30â€“365 days), and copy the key.\n" +
            "   \u2022 Step 2 - Initial Sync: Paste your key into SpartanMetrics and click\n" +
            "     Sync All Activities. Your full workout history loads into memory and\n" +
            "     caches locally in your Windows user profile.\n" +
            "   \u2022 Automatic Background Sync on Startup: You do NOT need to manually sync\n" +
            "     every day. On launch, SpartanMetrics loads your cached workouts\n" +
            "     immediately (even offline) and silently checks Garmin Connect in the\n" +
            "     background for any new activities since your last session.\n" +
            "   \u2022 On-Demand GPS & Laps: Clicking any synced Garmin workout streams its\n" +
            "     .FIT trackpoints and lap splits in memory without saving files to disk.\n" +
            "   \u2022 Privacy Note: Your API key and cached data stay strictly on your own PC.\n\n" +
            "2. MULTI-SOURCE IMPORTS (STRAVA, ZWIFT, WAHOO, APPLE WATCH, OURA & POLAR)\n" +
            "   \u2022 Additional Platforms: Use Data > Import Additional Sources... to import\n" +
            "     Zwift (.FIT), Wahoo KICKR (.FIT), Apple Watch (HealthFit .FIT or\n" +
            "     export.xml), Oura Ring (.JSON), and Polar Flow (.TCX or .FIT).\n" +
            "   \u2022 Source Filter: Use the Source dropdown on the toolbar:\n" +
            "       â€“ All (Unique Entries Only) : Combines all 7 sources and removes\n" +
            "         cross-platform duplicates within Â±5 min while retaining the richest telemetry.\n" +
            "       â€“ All (Raw / Unfiltered) : Shows every imported record across all sources.\n\n" +
            "3. WORKOUT NOTES, RPE, RACE TAGS & GEAR MILEAGE TRACKER\n" +
            "   \u2022 Logging Subjective Context: Double-click any workout row (or click\n" +
            "     Data > Edit Selected Workout Notes / RPE...) to log RPE (1â€“10), Weather,\n" +
            "     Nutrition/Fuel, Session Notes, Gear, and the â˜… Race / Key Workout flag.\n" +
            "   \u2022 Shoe & Bike Mileage Alerts: Open Data > Shoe & Bike Gear Mileage\n" +
            "     Tracker... to add, edit, or retire shoes and bikes. SpartanMetrics sums\n" +
            "     lifetime miles and flags gear with a âš  warning once it hits your limit.\n\n" +
            "4. MULTI-SPORT BRICKS & STAGE RACES\n" +
            "   \u2022 Bricks & Stage Races: Open Data > Multi-Sport Bricks & Stage Races... to\n" +
            "     automatically group back-to-back workouts (<= 45 min transition) and\n" +
            "     consecutive days flagged as â˜… Race / Key Workout.\n\n" +
            "5. CHARTS, GPS / ELEVATION & EXCEL (.XLSX) EXPORTS\n" +
            "   \u2022 Continuous Weekly Charts: Distance, Heart Rate, and Weekly Stacked\n" +
            "     charts align to a Monday-to-Monday calendar grid so rest weeks and\n" +
            "     weekly dates stay visible. Hover over any chart to inspect workouts.\n" +
            "   \u2022 Multi-Sheet Excel Export: Click Export Excel to generate a formatted\n" +
            "     .xlsx workbook containing Filtered Workouts (with Tag, RPE, Gear, and\n" +
            "     Notes), Sport Summary (live formulas), Gear Mileage, and Workout Laps.\n\n" +
            "6. THEMES, LIGHT/DARK MODE & SHORTCUTS\n" +
            "   \u2022 Themes Menu: Choose Default (Windows), Miami Dolphins, Arizona\n" +
            "     Cardinals, New England Patriots, AEK Athens F.C., USA, Greece, or\n" +
            "     Spartathlon-each with Light Mode and Dark Mode (toolbar checkbox).\n" +
            "   \u2022 Press F1 anytime to open this User Guide.";
            using var dlg = new InfoDialogForm(
                "SpartanMetrics - Complete User's Guide",
                "SpartanMetrics Userâ€™s Guide",
                guideText,
                this.Icon,
                currentTheme,
                isDarkMode,
                width: 680,
                height: 600);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Opens the custom reference dialog explaining Garmin's 0.0â€“5.0 Aerobic Training Effect scale.
        /// </summary>
        private void menuAerobicTe_Click(object? sender, EventArgs e) {
            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            string body =
            "Garmin's Aerobic Training Effect (0.0 \u2013 5.0) measures how a single session impacts your aerobic endurance and cardiovascular capacity:\r\n\r\n" +
            "1. AEROBIC TRAINING EFFECT SCALE (0.0 \u2013 5.0)\r\n" +
            "• 0.0 \u2013 0.9 (No Benefit): Minimal aerobic stimulus; short casual walk or brief warm-up.\r\n" +
            "• 1.0 \u2013 1.9 (Minor): Easy recovery effort that promotes blood flow without fatigue.\r\n" +
            "• 2.0 \u2013 2.9 (Maintaining): Sustains your existing aerobic base fitness.\r\n" +
            "• 3.0 \u2013 3.9 (Improving): Productive training stimulus that builds endurance.\r\n" +
            "• 4.0 \u2013 4.9 (Highly Improving): Major aerobic overload; requires extra recovery afterward.\r\n" +
            "• 5.0 (Overreaching): Maximum physiological strain; use sparingly.\r\n\r\n" +
            "2. EXAMPLES\r\n" +
            "• Easy Shakeout Run: A 35-minute Zone 1–2 recovery run typically scores 1.4 – 1.8 (Minor), aiding recovery without adding fatigue.\r\n" +
            "• Marathon Tempo / Long Run: A sustained threshold session or 16-mile endurance run scores 3.6 – 4.4 (Improving to Highly Improving); follow with 1–2 easy days.";

            FormHelpDialog.Show(this, palette, "Aerobic Training Effect Reference — Guide & Examples", "UNDERSTANDING AEROBIC TRAINING EFFECT (0.0 – 5.0)", body);
        }

        /// <summary>
        /// Opens the custom About dialog displaying the Spartathlon portrait, version info, and DocFX documentation link.
        /// </summary>
        private void menuAbout_Click(object? sender, EventArgs e) {
            using var aboutDialog = new AboutForm(this.Icon, AppDomain.CurrentDomain.BaseDirectory, currentTheme, isDarkMode);
            aboutDialog.ShowDialog(this);
        }

        /// <summary>
        /// Silently queries Garmin Connect for any newly uploaded workouts since the last sync
        /// and updates the dashboard and local cache if new sessions are found.
        /// A  representing the asynchronous background sync.
        /// </summary>
        private async Task SyncNewGarminActivitiesSilentlyAsync() {
            string savedApiKey = GarminApiClient.LoadSavedApiKey();

            if(string.IsNullOrWhiteSpace(savedApiKey))
                return;

            try {
                var knownIds = allWorkouts
                .Where(w => w.Source == "Garmin" && !string.IsNullOrEmpty(w.GarminActivityId))
                .Select(w => w.GarminActivityId)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var newWorkouts = await GarminApiClient.FetchNewActivitiesAsync(savedApiKey, knownIds);

                if(newWorkouts.Count == 0)
                    return;

                allWorkouts.AddRange(newWorkouts);
                allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
                GarminApiClient.SaveCachedWorkouts(allWorkouts);
                RefreshSportDropdown();
                ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
                ApplyFilters();
            }
            catch {
                // Silently keep cached workouts if offline or if the Personal API Key has expired
            }
        }

        /// <summary>
        /// Opens the Garmin Personal API sync dialog, merges all synced Garmin workouts in memory,
        /// persists the full merged Garmin workout set to the local cache, and refreshes the dashboard.
        /// </summary>
        private void SyncGarminConnectApi() {
            using Bitmap garminBmp = CreateMenuIcon("syncGarmin");
            using Icon garminIcon = Icon.FromHandle(garminBmp.GetHicon());
            using var syncDlg = new GarminSyncDialogForm(garminIcon, currentTheme, isDarkMode);

            if(syncDlg.ShowDialog(this) != DialogResult.OK)
                return;

            int addedCount = 0;

            foreach(WorkoutSummary item in syncDlg.SyncedWorkouts) {
                if(allWorkouts.Any(w => w.Source == "Garmin" && w.GarminActivityId == item.GarminActivityId))
                    continue;
                allWorkouts.Add(item);
                addedCount++;
            }

            allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
            WorkoutList mergedGarminWorkouts = allWorkouts.Where(w => w.Source == "Garmin").ToList();
            GarminApiClient.SaveCachedWorkouts(mergedGarminWorkouts);
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "Last 30 Days");
            ApplyFilters();
            MessageBox.Show(this, $"Synced {syncDlg.SyncedWorkouts.Count} Garmin workout(s) ({addedCount} new).", "Garmin Connect Sync", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Prompts the user to select a Garmin .FIT folder and saves it as their default location.
        /// Optional introductory message shown before opening the folder picker.
        /// </summary>
        private async void PromptForDefaultFitFolder(string? introMessage = null) {
            using Bitmap bmp = CreateMenuIcon("loadGarminFolder");
            using Icon ico = Icon.FromHandle(bmp.GetHicon());
            using var dlg = new LoadGarminFitFolderForm(ico, activeFitFolder, introMessage, currentTheme, isDarkMode);

            if(dlg.ShowDialog(this) != DialogResult.OK)
                return;

            activeFitFolder = dlg.SelectedFolderPath;
            SaveFolderPreference(activeFitFolder);
            await LoadWorkoutsAsync(activeFitFolder, isStartup: false);
        }

        /// <summary>
        /// Prompts the user to choose a folder containing Garmin FIT files and updates the saved default folder.
        /// </summary>
        private void btnLoadFolder_Click(object sender, EventArgs e) => PromptForDefaultFitFolder();

        /// <summary>
        /// Asynchronously loads FIT files from the specified folder, merges cached Strava and additional sources,
        /// populates filter controls, and updates the dashboard.
        /// The root directory path containing Garmin .FIT files.
        /// Indicates whether the load was triggered automatically during startup.
        /// A  representing the asynchronous load operation.
        /// </summary>
        private async Task LoadWorkoutsAsync(string folderPath, bool isStartup = false) {
            Cursor = Cursors.WaitCursor;
            btnLoadFolder.Enabled = false;
            try {
                var existingStrava = allWorkouts.Where(w => w.Source == "Strava").ToList();

                if(existingStrava.Count == 0)
                    existingStrava = LoadCachedStravaWorkouts();

                var existingAdditional = MultiSourceStorageHelper.LoadAllAdditionalSources();
                allWorkouts = await Task.Run(() => GarminFitReader.LoadFolder(folderPath));
                allWorkouts.AddRange(existingAdditional);
                MergeStravaList(existingStrava);
            }
            finally {
                btnLoadFolder.Enabled = true;
                UseWaitCursor = false;
                Cursor = Cursors.Default;
            }

            if(allWorkouts.Count == 0) {
                var choice = MessageBox.Show(
                    this,
                    $"No valid Garmin .FIT activity files were found in:\n{folderPath}\n\nWould you like to choose a different default folder?",
                    "No .FIT Files Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if(choice == DialogResult.Yes)
                    PromptForDefaultFitFolder();
                return;
            }

            activeFitFolder = folderPath;
            SaveFolderPreference(folderPath);
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "This Week");
            ApplyFilters();
        }

        /// <summary>
        /// Prompts for a save location and exports the currently filtered workouts to a multi-sheet Excel workbook.
        /// </summary>
        private void btnExportExcel_Click(object sender, EventArgs e) {
            if(filteredWorkouts.Count == 0) {
                MessageBox.Show("Filter or load some workouts first.", "Nothing to Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog {
                Filter = "Excel Workbook (.xlsx)|.xlsx",
                FileName = $"SpartanMetrics_Report_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if(saveDialog.ShowDialog() == DialogResult.OK) {
                ExcelReport.Export(
                    saveDialog.FileName,
                    filteredWorkouts,
                    currentSelectedWorkout,
                    currentSelectedDetails?.Laps,
                    workoutDataStore,
                    allWorkouts,
                    isMetricUnits);
                MessageBox.Show("Excel report generated successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Opens the embedded WebView2 Strava login and sync dialog, merges all synced Strava workouts,
        /// caches them locally, and refreshes the dashboard.
        /// </summary>
        private void SyncStravaApi() {
            using Bitmap stravaBmp = CreateMenuIcon("syncStrava");
            using Icon stravaIcon = Icon.FromHandle(stravaBmp.GetHicon());
            using var syncDlg = new StravaSyncDialogForm(stravaIcon, currentTheme, isDarkMode);

            if(syncDlg.ShowDialog(this) != DialogResult.OK)
                return;

            int addedCount = MergeStravaList(syncDlg.SyncedWorkouts);
            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "Last 30 Days");
            ApplyFilters();
            MessageBox.Show(this, $"Synced {syncDlg.SyncedWorkouts.Count} Strava workout(s) ({addedCount} new).", "Strava Sync Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Merges imported Strava workouts into , skipping any Strava ID already loaded.
        /// The collection of Strava  entries to merge.
        /// The count of newly added Strava workouts.
        /// </summary>
        private int MergeStravaList(WorkoutList stravaActivities) {
            int addedCount = 0;

            foreach(WorkoutSummary item in stravaActivities) {
                if(allWorkouts.Any(w => w.Source == "Strava" && w.StravaActivityId == item.StravaActivityId))
                    continue;
                allWorkouts.Add(item);
                addedCount++;
            }

            allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
            return addedCount;
        }

        /// <summary>
        /// Prompts the user to select a Strava bulk export .zip archive or activities.csv file,
        /// merges unique workouts, caches them, and refreshes the dashboard.
        /// </summary>
        private void ImportStravaArchiveFile() {
            using Bitmap stravaBmp = CreateMenuIcon("importStrava");
            using Icon stravaIcon = Icon.FromHandle(stravaBmp.GetHicon());
            using var dlg = new DeviceLocalImportForm(
                "Import Strava Export (.ZIP / .CSV)",
                "Select a Strava bulk export archive (.zip) or activities.csv file saved on your computer to import activities and embedded .FIT/.GPX routes without duplicates.",
                false,
                "",
                "Strava Export (*.zip;*.csv)|*.zip;*.csv|ZIP Archive (*.zip)|*.zip|CSV File (*.csv)|*.csv|All Files (*.*)|*.*",
                "WHAT THIS SCREEN DOES\r\n" +
                "• Imports your complete Strava workout history from a Strava bulk export .zip archive or activities.csv file.\r\n" +
                "• Automatically extracts embedded .fit, .fit.gz, and .gpx route files inside the .zip archive and deduplicates against existing Strava workouts.\r\n\r\n" +
                "STEP-BY-STEP INSTRUCTIONS\r\n" +
                "1. On Strava.com, go to Settings > My Account > Download or Delete Your Account > Get Started > Request Your Archive.\r\n" +
                "2. Download the export .zip file from your email, click 'Browse File(s)...' here, select the .zip (or extracted activities.csv), and click 'Import Workouts'.\r\n\r\n" +
                "WORKING EXAMPLE\r\n" +
                "• Scenario: You download export_12345678.zip from Strava to C:\\Users\\cnaus\\Downloads.\r\n" +
                "• Action: Click 'Browse File(s)...', select export_12345678.zip, and click 'Import Workouts'.\r\n" +
                "• Result: SpartanMetrics parses all summary activities and GPS tracks inside the archive, skips duplicates, and caches them locally.\r\n\r\n" +
                "WEB LOGIN SYNC VS. BULK ARCHIVE IMPORT\r\n" +
                "• Sync Strava (Web Login)...: Signs in via browser session to sync recent activities without requesting an archive.\r\n" +
                "• Import Strava Export (.ZIP / .CSV)...: Imports a full offline Strava account archive .zip or activities.csv file.",
                stravaIcon,
                currentTheme,
                isDarkMode);

            if(dlg.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imported = StravaArchiveImporter.ImportFromFile(dlg.SelectedPaths[0]);

            if(imported.Count == 0) {
                MessageBox.Show(this, "No activities were found in the selected Strava export file.", "Strava Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int addedCount = MergeStravaList(imported);
            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            cmbSource.SelectedItem = "All (Unique Entries Only)";
            ApplyDatePreset(cmbDatePreset.SelectedItem?.ToString() ?? "All Time");
            ApplyFilters();
            MessageBox.Show(this, $"Imported {addedCount} Strava workout(s).", "SpartanMetrics", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Removes all imported Strava workouts from memory and updates the local cache file on disk.
        /// </summary>
        private void ClearCachedStravaWorkouts() {
            allWorkouts.RemoveAll(w => w.Source == "Strava");
            SaveCachedStravaWorkouts();
            RefreshSportDropdown();
            ApplyFilters();
            MessageBox.Show(this, "Imported Strava workouts have been cleared.", "SpartanMetrics", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Returns the standard local Zwift Activities folder path if it exists on this PC.
        /// The local Zwift Activities directory path, or an empty string if not found.
        /// </summary>
        private static string GetDefaultZwiftActivitiesFolder() {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string zwiftPath = Path.Combine(docs, "Zwift", "Activities");
            return Directory.Exists(zwiftPath) ? zwiftPath : string.Empty;
        }

        /// <summary>
        /// Prompts for a folder (or uses the default Zwift folder) and imports .FIT workouts for the target source.
        /// Canonical source name (such as Zwift or Wahoo KICKR).
        /// Optional pre-selected directory path.
        /// </summary>
        private void ImportFitSourceFromFolder(string sourceName, string defaultFolder) {
            string targetFolder = defaultFolder;

            if(string.IsNullOrWhiteSpace(targetFolder)) {
                using var dialog = new FolderBrowserDialog {
                    Description = $"Select folder containing {sourceName} .FIT workout files",
                    UseDescriptionForTitle = true
                };

                if(dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                targetFolder = dialog.SelectedPath;
            }

            WorkoutList imported = MultiSourceImporter.ImportFitFolder(targetFolder, sourceName);
            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts(sourceName, imported);
            ReloadAllSourcesAndRefresh($"Imported {added} new {sourceName} workout(s) from {targetFolder}.");
        }

        /// <summary>
        /// Imports Apple Watch workouts from HealthFit .FIT files or an Apple Health export.xml file.
        /// </summary>
        private void SyncZwiftWeb() {
            using Bitmap b = SourceThemes.CreateIcon(AppTheme.Zwift);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceWebSyncForm("Zwift", "https://zwift.com", "Zwift FIT Files (*.fit)|*.fit", "• Open https://zwift.com, download your Watopia ride .fit file, and select it to merge into SpartanMetrics.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = new();

            foreach(var p in d.SelectedPaths) {
                var r = MultiSourceImporter.ImportSingleFitFile(p, "Zwift");
                if(r != null)
                    imp.Add(r);
            }

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Zwift", imp);
            ReloadAllSourcesAndRefresh($"Synced {added} new Zwift workout(s).");
        }

        /// <summary>
        /// Executes the <c>LoadZwiftFolder</c> operation.
        /// </summary>
        private void LoadZwiftFolder() {
            using Bitmap b = SourceThemes.CreateImportIcon(AppTheme.Zwift);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceLocalImportForm("Load Zwift .FIT Folder", "SpartanMetrics auto-detects Documents\\Zwift\\Activities or lets you browse any local Zwift .FIT folder.", true, GetDefaultZwiftActivitiesFolder(), "", "WHAT THIS SCREEN DOES\r\n• Scans your local Zwift Activities folder for .FIT rides and runs.\r\n\r\nWORKING EXAMPLE\r\n• Keep the default Documents\\Zwift\\Activities path and click 'Import Workouts' to load all indoor rides without duplicates.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Zwift", MultiSourceImporter.ImportFitFolder(d.SelectedPaths[0], "Zwift"));
            ReloadAllSourcesAndRefresh($"Imported {added} new Zwift workout(s).");
        }

        /// <summary>
        /// Executes the <c>SyncWahooWeb</c> operation.
        /// </summary>
        private void SyncWahooWeb() {
            using Bitmap b = SourceThemes.CreateIcon(AppTheme.WahooKickr);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceWebSyncForm("Wahoo KICKR", "https://wahooligan.com", "Wahoo FIT Files (*.fit)|*.fit", "• Export your KICKR trainer session as .FIT from the Wahoo app and select it here.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = new();

            foreach(var p in d.SelectedPaths) {
                var r = MultiSourceImporter.ImportSingleFitFile(p, "Wahoo KICKR");
                if(r != null)
                    imp.Add(r);
            }

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Wahoo KICKR", imp);
            ReloadAllSourcesAndRefresh($"Synced {added} new Wahoo KICKR workout(s).");
        }

        /// <summary>
        /// Executes the <c>LoadWahooFolder</c> operation.
        /// </summary>
        private void LoadWahooFolder() {
            using Bitmap b = SourceThemes.CreateImportIcon(AppTheme.WahooKickr);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceLocalImportForm("Load Wahoo KICKR / ELEMNT (.FIT Folder)", "Select a local folder containing Wahoo KICKR or ELEMNT .FIT workout files.", true, "", "", "WHAT THIS SCREEN DOES\r\n• Imports power, cadence, heart rate, and GPS telemetry from Wahoo .FIT files.\r\n\r\nWORKING EXAMPLE\r\n• Browse to C:\\Users\\cnaus\\Documents\\WahooFit and click 'Import Workouts'.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Wahoo KICKR", MultiSourceImporter.ImportFitFolder(d.SelectedPaths[0], "Wahoo KICKR"));
            ReloadAllSourcesAndRefresh($"Imported {added} new Wahoo KICKR workout(s).");
        }

        /// <summary>
        /// Executes the <c>ImportAppleWatchData</c> operation.
        /// </summary>
        private void ImportAppleWatchData() {
            using Bitmap b = SourceThemes.CreateImportIcon(AppTheme.Apple);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceLocalImportForm("Import Apple Watch (HealthFit .FIT / export.xml)", "Apple Health has no web portal—export from your iPhone via Apple Health (export.xml) or HealthFit (.FIT) and select below.", false, "", "Apple Watch Files (*.fit;*.xml)|*.fit;*.xml|FIT Files (*.fit)|*.fit|Apple Health XML (*.xml)|*.xml", "WHY APPLE WATCH USES FILE IMPORT (NO WEB PORTAL)\r\n• Apple does not provide a web dashboard on iCloud.com or a public web API for Apple Health/Fitness workouts—all HealthKit data is encrypted on your iPhone.\r\n\r\nTWO WAYS TO EXPORT FROM IPHONE\r\n1. Apple Health (export.xml): Open Health on iPhone > tap your Profile picture > Export All Health Data, unzip the archive, and select export.xml.\r\n2. HealthFit App (.FIT): Use HealthFit on iPhone to auto-export workouts as .FIT files (with full GPS routes & elevation) to iCloud Drive or OneDrive.\r\n\r\nWORKING EXAMPLE\r\n• Select your extracted export.xml or HealthFit .fit files and click 'Import Workouts' to merge them into SpartanMetrics without duplicates.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = new();

            foreach(var file in d.SelectedPaths) {
                if(file.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    imp.AddRange(MultiSourceImporter.ParseAppleHealthXml(File.ReadAllText(file)));
                else {
                    var r = MultiSourceImporter.ImportSingleFitFile(file, "Apple Watch");
                    if(r != null)
                        imp.Add(r);
                }
            }

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Apple Watch", imp);
            ReloadAllSourcesAndRefresh($"Imported {added} new Apple Watch workout(s).");
        }

        /// <summary>
        /// Executes the <c>SyncPolarWeb</c> operation.
        /// </summary>
        private void SyncPolarWeb() {
            using Bitmap b = SourceThemes.CreateIcon(AppTheme.Polar);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceWebSyncForm("Polar Flow", "https://polar.com", "Polar Files (*.tcx;*.fit)|*.tcx;*.fit", "• Sign in to https://polar.com, export a session as .TCX or .FIT, and select it here.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = new();

            foreach(var file in d.SelectedPaths) {
                if(file.EndsWith(".tcx", StringComparison.OrdinalIgnoreCase))
                    imp.AddRange(MultiSourceImporter.ParsePolarTcxXml(File.ReadAllText(file)));
                else {
                    var r = MultiSourceImporter.ImportSingleFitFile(file, "Polar");
                    if(r != null)
                        imp.Add(r);
                }
            }

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Polar", imp);
            ReloadAllSourcesAndRefresh($"Synced {added} new Polar workout(s).");
        }

        /// <summary>
        /// Executes the <c>ImportPolarData</c> operation.
        /// </summary>
        private void ImportPolarData() {
            using Bitmap b = SourceThemes.CreateImportIcon(AppTheme.Polar);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceLocalImportForm("Import Polar Flow (.TCX / .FIT File)", "Select one or more Polar Flow .TCX or .FIT workout files saved on your computer.", false, "", "Polar Workout Files (*.tcx;*.fit)|*.tcx;*.fit|TCX Files (*.tcx)|*.tcx|FIT Files (*.fit)|*.fit", "WHAT THIS SCREEN DOES\r\n• Imports Polar Flow .TCX and .FIT sessions with GPS, lap, and heart rate data.\r\n\r\nWORKING EXAMPLE\r\n• Select your downloaded Polar .tcx files and click 'Import Workouts' to merge them into SpartanMetrics.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = new();

            foreach(var file in d.SelectedPaths) {
                if(file.EndsWith(".tcx", StringComparison.OrdinalIgnoreCase))
                    imp.AddRange(MultiSourceImporter.ParsePolarTcxXml(File.ReadAllText(file)));
                else {
                    var r = MultiSourceImporter.ImportSingleFitFile(file, "Polar");
                    if(r != null)
                        imp.Add(r);
                }
            }

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Polar", imp);
            ReloadAllSourcesAndRefresh($"Imported {added} new Polar workout(s).");
        }

        /// <summary>
        /// Executes the <c>SyncOuraApi</c> operation.
        /// </summary>
        private void SyncOuraApi() {
            using Bitmap b = SourceThemes.CreateIcon(AppTheme.Oura);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new OuraSyncDialogForm(ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Oura", d.SyncedWorkouts);
            ReloadAllSourcesAndRefresh($"Synced {d.SyncedWorkouts.Count} Oura workout(s) ({added} new).");
        }

        /// <summary>
        /// Executes the <c>ImportOuraData</c> operation.
        /// </summary>
        private void ImportOuraData() {
            using Bitmap b = SourceThemes.CreateImportIcon(AppTheme.Oura);
            using Icon ico = Icon.FromHandle(b.GetHicon());
            using var d = new DeviceLocalImportForm("Import Oura Ring (.JSON File)", "Select a local Oura Ring workout .JSON export file saved on your computer to merge sessions without duplicates.", false, "", "Oura JSON Files (*.json)|*.json|All Files (*.*)|*.*", "WHAT THIS SCREEN DOES\r\n• Imports Oura Ring workout sessions from a local .json file on your PC.\r\n\r\nSTEP-BY-STEP INSTRUCTIONS\r\n1. Click 'Browse File(s)...' to open File Explorer.\r\n2. Select your Oura workout .json file and click 'Import Workouts'.\r\n\r\nWORKING EXAMPLE\r\n• Browse to C:\\Users\\cnaus\\Downloads\\oura_workouts.json and click 'Import Workouts'. SpartanMetrics parses all workouts and skips duplicates.", ico, currentTheme, isDarkMode);

            if(d.ShowDialog(this) != DialogResult.OK)
                return;

            WorkoutList imp = MultiSourceImporter.ParseOuraWorkoutsJson(File.ReadAllText(d.SelectedPaths[0]));
            int added = MultiSourceStorageHelper.MergeAndSaveSourceWorkouts("Oura", imp);
            ReloadAllSourcesAndRefresh($"Imported {added} new Oura workout(s).");
        }

        /// <summary>
        /// Generates synthetic sample files for Zwift, Wahoo, Apple Watch, Oura, and Polar on the Desktop.
        /// </summary>
        private void GenerateOfflineTestFixtures() {
            string folder = SampleMultiSourceFixtureGenerator.GenerateAllSampleFiles();
            MessageBox.Show(
                this,
                $"Sample multi-source workout files generated at:\n{folder}\n\nYou can now import them via Data > Import Additional Sources to verify deduplication.",
                "Sample Test Files Ready",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Clears all cached workouts for Zwift, Wahoo KICKR, Apple Watch, Oura, and Polar from memory and disk.
        /// </summary>
        private void ClearCachedAdditionalSources() {
            MultiSourceStorageHelper.ClearAllAdditionalSources();
            ReloadAllSourcesAndRefresh("Imported additional sources (Zwift, Wahoo, Apple Watch, Oura, Polar) have been cleared.");
        }

        /// <summary>
        /// Reloads all additional sources from disk into  and refreshes the dashboard.
        /// Confirmation message displayed after refresh.
        /// </summary>
        private void ReloadAllSourcesAndRefresh(string statusMessage) {
            HashSet<string> additionalSources = new(StringComparer.OrdinalIgnoreCase) {
                                        "Zwift", "Wahoo KICKR", "Apple Watch", "Oura", "Polar"
                                    };
            allWorkouts.RemoveAll(w => additionalSources.Contains(w.Source));
            allWorkouts.AddRange(MultiSourceStorageHelper.LoadAllAdditionalSources());
            allWorkouts = allWorkouts.OrderByDescending(w => w.Date).ToList();
            RefreshSportDropdown();
            ApplyFilters();
            MessageBox.Show(this, statusMessage, "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// Displays application version details, author credits, and custom branding for .
    /// </summary>
    internal sealed class AboutForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly Image? portraitImage;

        /// <summary>
        /// Initializes a new instance of the  class.
        /// The application icon displayed in the dialog title bar.
        /// The base directory searched for the Spartathlon portrait image.
        /// The active  palette.
        /// if Dark Mode is enabled; otherwise .
        /// </summary>
        public AboutForm(Icon? appIcon, string imageFolder, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = "About SpartanMetrics";
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(554, 422);
            Icon = appIcon;

            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }

            Color borderCol = palette.SecondaryAccent;
            Color btnBg = palette.SecondaryAccent;
            Color btnFg = Color.White;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var pnlPhotoFrame = new Panel {
                Location = new Point(24, 24),
                Size = new Size(188, 188),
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
            FormHelpDialog.ApplyToForm(this);
            int rightX = 232;
            int rightW = 304;
            var lblTitle = new Label {
                Text = "SpartanMetrics\nPerformance Analytics across\nConnected Apps && Devices",
                Font = new Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                Location = new Point(rightX, 22),
                Size = new Size(rightW + 24, 78),
                ForeColor = palette.TextFg
            };
            var lblVersion = new Label {
                Text = "Version 1.5.5  \u2022  .NET 11 Windows Forms",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(rightX, 102),
                Size = new Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var lblAuthor = new Label {
                Text = "Author: Christina Austin",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(rightX, 124),
                Size = new Size(rightW, 22),
                ForeColor = palette.MutedFg
            };
            var lblDescription = new Label { Text = "All-in-one endurance workspace unifying workouts, GPX/FIT/TCX routes, and recovery biometrics across apps - with 3D route playback, elevation analytics, GPX export, PMC load modeling, readiness, PR medals, and race plans.", Font = new Font("Segoe UI", 8.5f), Location = new Point(rightX, 142), Size = new Size(rightW + 14, 78), ForeColor = palette.TextFg };
            Controls.Add(lblDescription);
            FormHelpDialog.ApplyToForm(this);
            var pnlDivider = new Panel {
                Location = new Point(rightX, 226),
                Size = new Size(ClientSize.Width - rightX - 24, 1),
                BackColor = borderCol
            };
            var lblBuiltWithHeader = new Label {
                Text = "Supported Apps & Devices:",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9f),
                Location = new Point(rightX, 236),
                Size = new Size(rightW, 18),
                ForeColor = palette.MutedFg
            };
            var lblStack = new Label {
                Text = "Garmin \u00B7 Strava \u00B7 Apple \u00B7 Oura \u00B7 Zwift \u00B7 Wahoo \u00B7 Polar \u00B7 GPX",
                Font = new Font("Segoe UI", 8.75f),
                Location = new Point(rightX, 256),
                Size = new Size(rightW + 24, 34),
                ForeColor = palette.TextFg
            };
            var lnkDocs = new LinkLabel {
                Text = "User Guide & API Documentation (DocFX) \u2197",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(rightX, 286),
                AutoSize = true,
                LinkColor = (theme == AppTheme.AekAthens && !darkMode) ? palette.TextFg : palette.PrimaryAccent,
                ActiveLinkColor = Color.DodgerBlue
            };
            lnkDocs.LinkArea = new LinkArea(0, lnkDocs.Text.Length);
            lnkDocs.LinkClicked += (s, e) => MainForm.OpenAppDocumentation();
            var lblCopyright = new Label {
                Text = "\u00A9 2026 Christina Austin. All rights reserved.",
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(rightX, 316),
                Size = new Size(rightW, 20),
                ForeColor = palette.MutedFg
            };
            var btnOk = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new Point(434, 338),
                Size = new Size(96, 30),
                Font = new Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnOk.FlatAppearance.BorderColor = borderCol;
            btnOk.FlatAppearance.BorderSize = 1;
            AcceptButton = btnOk;
            Controls.Add(pnlPhotoFrame);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblTitle);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblVersion);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblAuthor);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(pnlDivider);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblBuiltWithHeader);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblStack);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lnkDocs);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblCopyright);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(btnOk);
            FormHelpDialog.ApplyToForm(this);
            FormBorderStyle = FormBorderStyle.None;
            Height += 40;

            foreach(Control c in Controls)
                c.Top += 40;

            ClientSize = new Size(ClientSize.Width, btnOk.Bottom + 16);

            Padding = new Padding(1);
            var aBar = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = palette.HeaderBg };
            var aLogo = new PictureBox { Size = new Size(30, 30), Location = new Point(12, 6), SizeMode = PictureBoxSizeMode.Zoom, Image = this.Icon?.ToBitmap() };
            var aTitle = new Label { Text = "About SpartanMetrics", AutoSize = false, Location = new Point(50, 0), Height = 41, Width = 360, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = palette.PanelTextFg };
            var aClose = new Button { Text = "\u2715", Dock = DockStyle.Right, Width = 44, Margin = Padding.Empty, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11f), ForeColor = palette.PanelTextFg, BackColor = Color.Transparent, TabStop = false };
            aClose.FlatAppearance.BorderSize = 0;
            aClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            aClose.MouseEnter += (_, _) => aClose.ForeColor = Color.White;
            aClose.MouseLeave += (_, _) => aClose.ForeColor = palette.PanelTextFg;
            aClose.Click += (_, _) => Close();
            aBar.Width = ClientSize.Width - 2;
            aBar.Paint += (_, e) => { using var sep = new Pen(palette.GridColor, 1f); e.Graphics.DrawLine(sep, 0, aBar.Height - 1, aBar.ClientSize.Width, aBar.Height - 1); };
            aBar.Controls.AddRange(new Control[] { aLogo, aTitle, aClose });
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(aBar);
            FormHelpDialog.ApplyToForm(this);

            foreach(Control c in Controls)
                if(c.Right > ClientSize.Width - 2)
                    c.Width = ClientSize.Width - 2 - c.Left;

            Paint += (_, e) => { using var p = new Pen(Color.FromArgb(148, 163, 184), 1f); e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1); };
        }

        /// <summary>
        /// Releases the loaded portrait bitmap when the About dialog is disposed.
        /// to release managed resources; otherwise .
        /// </summary>
        protected override void Dispose(bool disposing) {
            if(disposing)
                portraitImage?.Dispose();

            base.Dispose(disposing);
        }

        /// <summary>
        /// Locates and crops the Spartathlon portrait image into a square high-resolution bitmap.
        /// The starting directory to search.
        /// The width and height in pixels of the output square bitmap.
        /// A cropped  if found; otherwise .
        /// </summary>
        private static Bitmap? LoadHighResCroppedPortrait(string baseFolder, int targetSize) {
            string projectRoot = Path.GetFullPath(Path.Combine(baseFolder, "..", "..", ".."));
            var folders = new StringList {
                                        baseFolder,
                                        AppDomain.CurrentDomain.BaseDirectory,
                                        projectRoot,
                                        Path.Combine(projectRoot, "SpartanMetrics")
                                    };
            var fileNames = new StringList { "app_icon.png", "app_icon.jpg", "app_icon.jpeg" };
            string? imagePath = folders.SelectMany(folder => fileNames.Select(file => Path.Combine(folder, file))).FirstOrDefault(File.Exists);

            if(imagePath == null)
                return null;

            try {
                using var original = new Bitmap(imagePath);
                int squareSize = Math.Min(original.Width, original.Height);
                int cropX = (original.Width - squareSize) / 2;
                int cropY = Math.Max(0, (original.Height - squareSize) / 6);
                var cropRect = new Rectangle(cropX, cropY, squareSize, squareSize);
                var squareBitmap = new Bitmap(targetSize, targetSize);
                using(var graphics = Graphics.FromImage(squareBitmap)) {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    graphics.DrawImage(original, new Rectangle(0, 0, targetSize, targetSize), cropRect, GraphicsUnit.Pixel);
                }
                return squareBitmap;
            }
            catch {
                return null;
            }
        }
    }

    /// <summary>
    /// Displays formatted informational messages and status summaries in a styled modal dialog.
    /// </summary>
    internal sealed class InfoDialogForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        public InfoDialogForm(
            string title,
            string heading,
            string bodyText,
            Icon? appIcon,
            AppTheme theme,
            bool darkMode,
            int width = 540,
            int height = 390) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = title;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(width, height);
            Icon = appIcon;

            if(palette.UseDarkTitleBar) {
                int darkModeVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkModeVal, sizeof(int));
            }

            Color borderCol = palette.SecondaryAccent;
            Color btnBg = palette.SecondaryAccent;
            Color btnFg = Color.White;
            bool isBrightAccent = (theme == AppTheme.AekAthens && !darkMode) || (theme == AppTheme.Spartathlon && darkMode);
            Color accentHeaderFg = isBrightAccent ? palette.TextFg : palette.PrimaryAccent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            var lblHeading = new Label {
                Text = heading,
                Font = new Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold),
                Location = new Point(22, 16),
                Size = new Size(width - 44, 28),
                ForeColor = accentHeaderFg
            };
            var rtbBody = new RichTextBox {
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = palette.CardBg,
                ForeColor = palette.TextFg,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(22, 52),
                Size = new Size(width - 44, height - 108),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            using var regularFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            using var sectionFont = new Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            string[] lines = bodyText.Split('\n');

            for(int i = 0; i < lines.Length; i++) {
                string line = lines[i];
                bool isSectionHeader = line.Length > 3 && char.IsDigit(line[0]) && line[1] == '.' && line[2] == ' ';
                rtbBody.SelectionFont = isSectionHeader ? sectionFont : regularFont;
                rtbBody.SelectionColor = isSectionHeader ? accentHeaderFg : palette.TextFg;
                rtbBody.AppendText(i < lines.Length - 1 ? line + "\n" : line);
            }

            rtbBody.SelectionStart = 0;
            rtbBody.ScrollToCaret();
            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new Point(width - 118, height - 44),
                Size = new Size(96, 30),
                Font = new Font("Segoe UI", 9.5f),
                FlatStyle = FlatStyle.Flat,
                BackColor = btnBg,
                ForeColor = btnFg
            };
            btnClose.FlatAppearance.BorderColor = borderCol;
            btnClose.FlatAppearance.BorderSize = 1;
            AcceptButton = btnClose;
            Controls.Add(lblHeading);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(rtbBody);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(btnClose);
            FormHelpDialog.ApplyToForm(this);
        }
    }

    /// <summary>
    /// Custom color table for  so hover highlights and dropdown borders match the active theme.
    /// </summary>
    internal sealed class ThemedMenuColorTable : ProfessionalColorTable {
        private readonly ThemePalette palette;

        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        public ThemedMenuColorTable(AppTheme activeTheme, bool darkMode) => palette = ThemePalette.Get(activeTheme, darkMode);

        /// <summary>
        /// Gets or executes <c>MenuStripGradientBegin</c>.
        /// </summary>
        public override Color MenuStripGradientBegin => palette.MenuBg;

        /// <summary>
        /// Gets or executes <c>MenuStripGradientEnd</c>.
        /// </summary>
        public override Color MenuStripGradientEnd => palette.MenuBg;

        /// <summary>
        /// Gets or executes <c>ToolStripDropDownBackground</c>.
        /// </summary>
        public override Color ToolStripDropDownBackground => palette.ControlBg;

        /// <summary>
        /// Gets or executes <c>ImageMarginGradientBegin</c>.
        /// </summary>
        public override Color ImageMarginGradientBegin => palette.ControlBg;

        /// <summary>
        /// Gets or executes <c>ImageMarginGradientMiddle</c>.
        /// </summary>
        public override Color ImageMarginGradientMiddle => palette.ControlBg;

        /// <summary>
        /// Gets or executes <c>ImageMarginGradientEnd</c>.
        /// </summary>
        public override Color ImageMarginGradientEnd => palette.ControlBg;

        /// <summary>
        /// Gets or executes <c>MenuBorder</c>.
        /// </summary>
        public override Color MenuBorder => palette.GridColor;

        /// <summary>
        /// Gets or executes <c>MenuItemBorder</c>.
        /// </summary>
        public override Color MenuItemBorder => palette.PrimaryAccent;

        /// <summary>
        /// Gets or executes <c>MenuItemSelected</c>.
        /// </summary>
        public override Color MenuItemSelected => palette.MenuHoverBg;

        /// <summary>
        /// Gets or executes <c>MenuItemSelectedGradientBegin</c>.
        /// </summary>
        public override Color MenuItemSelectedGradientBegin => palette.MenuHoverBg;

        /// <summary>
        /// Gets or executes <c>MenuItemSelectedGradientEnd</c>.
        /// </summary>
        public override Color MenuItemSelectedGradientEnd => palette.MenuHoverBg;

        /// <summary>
        /// Gets or executes <c>MenuItemPressedGradientBegin</c>.
        /// </summary>
        public override Color MenuItemPressedGradientBegin => palette.PrimaryAccent;

        /// <summary>
        /// Gets or executes <c>MenuItemPressedGradientEnd</c>.
        /// </summary>
        public override Color MenuItemPressedGradientEnd => palette.PrimaryAccent;

        /// <summary>
        /// Gets or executes <c>CreateCompactFlagIcon</c>.
        /// </summary>
        /// <summary>
        /// Renders a compact vector flag icon for the USA or Greece country theme menu items.
        /// </summary>
        /// <param name="usa"><see langword="true"/> to draw the USA flag; <see langword="false"/> for Greece.</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> flag icon.</returns>
        private static Bitmap CreateCompactFlagIcon(bool usa) {
            var b = new Bitmap(28, 28);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int x = 3, y = 6, w = 22, h = 16;
            using var wht = new SolidBrush(Color.White);
            g.FillRectangle(wht, x, y, w, h);

            if(usa) {
                using var red = new SolidBrush(Color.FromArgb(178, 34, 52));

                for(int i = 0; i < 7; i += 2)
                    g.FillRectangle(red, x, y + i * h / 7f, w, h / 7f + 0.5f);

                using var blu = new SolidBrush(Color.FromArgb(60, 59, 110));
                g.FillRectangle(blu, x, y, w * 0.45f, h * 0.56f);
            }
            else {
                using var blu = new SolidBrush(Color.FromArgb(13, 94, 175));

                for(int i = 0; i < 9; i += 2)
                    g.FillRectangle(blu, x, y + i * h / 9f, w, h / 9f + 0.5f);

                g.FillRectangle(blu, x, y, 9, 9);
                g.FillRectangle(wht, x + 3.6f, y, 1.8f, 9);
                g.FillRectangle(wht, x, y + 3.6f, 9, 1.8f);
            }
            using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f);
            g.DrawRectangle(pen, x, y, w, h);
            return b;
        }

        /// <summary>
        /// Renders a 28x28 crisp vector calendar icon for the top-level Life &amp; Training Calendar menu item.
        /// </summary>
        /// <returns>A 28x28 <see cref="Bitmap"/> calendar icon.</returns>
        private static Bitmap CreateLifeCalendarIcon() {
            var bmp = new Bitmap(28, 28);
            using(var g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using var bodyBrush = new SolidBrush(Color.White);
                using var borderPen = new Pen(Color.FromArgb(71, 85, 105), 1.6f);
                g.FillRectangle(bodyBrush, 3, 5, 22, 20);
                g.DrawRectangle(borderPen, 3, 5, 22, 20);

                using var headerBrush = new SolidBrush(Color.FromArgb(225, 29, 72));
                g.FillRectangle(headerBrush, 3, 5, 22, 6);

                using var ringPen = new Pen(Color.FromArgb(51, 65, 85), 2f);
                g.DrawLine(ringPen, 9, 2, 9, 7);
                g.DrawLine(ringPen, 19, 2, 19, 7);

                using var dotAmber = new SolidBrush(Color.FromArgb(245, 158, 11));
                using var dotBlue = new SolidBrush(Color.FromArgb(59, 130, 246));
                using var dotGreen = new SolidBrush(Color.FromArgb(16, 185, 129));
                g.FillEllipse(dotAmber, 6, 14, 4, 4);
                g.FillEllipse(dotBlue, 12, 14, 4, 4);
                g.FillEllipse(dotGreen, 18, 14, 4, 4);
                g.FillEllipse(dotBlue, 6, 19, 4, 4);
                g.FillEllipse(dotAmber, 12, 19, 4, 4);
            }

            return bmp;
        }
    }
}