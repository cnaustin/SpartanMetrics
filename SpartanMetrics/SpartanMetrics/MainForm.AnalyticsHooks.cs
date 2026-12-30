// File: MainForm.AnalyticsHooks.cs | Author: Christina Austin | Date: 2026-12-24
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Represents the <see cref="MainForm"/> class.
    /// </summary>
    public partial class MainForm {
        private PeakPerformanceTabBuilder? prMedalsTabBuilder;
        private ToolStripLabel lblReadinessBadge = new();
        private System.Windows.Forms.Label lblPmcRampStatus = new() { AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

        /// <summary>
        /// Adds the Analytics menu (Pain Body Map and Biometric JSON importer) and Readiness badge.
        /// </summary>
        private void InitializeAnalyticsMenuHooks() {
            if(prMedalsTabBuilder != null)
                return;

            prMedalsTabBuilder = new PeakPerformanceTabBuilder(tabCharts,

SelectWorkoutByKey);

            var menu = new ToolStripMenuItem("Analytics", CreateMenuIcon("analyticsHeader"));
            menu.DropDownItems.Add(new ToolStripSeparator());
            menu.DropDownItems.Add(new ToolStripMenuItem("&Duration Curve && Critical Pace / eFTP...", CreateMenuIcon("importStrava"), (s, e) => { using var f = new DurationCurveForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode)); f.ShowDialog(this); }));
            menu.DropDownItems.Add(new ToolStripMenuItem("&Aerobic Decoupling && 80/20 Polarized Audit...", CreateMenuIcon("importPolar"), (s, e) => { using var f = new PolarizedAndDecouplingForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode)); f.ShowDialog(this); }));
            menu.DropDownItems.Add(new ToolStripMenuItem("&Future Taper PMC Simulator && ACWR Guardrails...", CreateTaperIcon(), (s, e) => { using var f = new TaperAndAcwrForm(allWorkouts, ThemePalette.Get(currentTheme, isDarkMode)); f.ShowDialog(this); }));
            var itemPain = new ToolStripMenuItem("Pain && Injury Body Map...", CreateMenuIcon("painBodyMap"));
            itemPain.Click += (_, _) => { using var dlg = new PainInjuryDialogForm(); dlg.ShowDialog(this); UpdateCharts(); };

            var itemBio = new ToolStripMenuItem("Import Biometrics JSON...", CreateMenuIcon("importBiometrics"));
            itemBio.Click += (_, _) => {
                using var ofd = new OpenFileDialog { Filter = "JSON Files (*.json)|*.json" };

                if(ofd.ShowDialog(this) == DialogResult.OK) {
                    BiometricImporterMapper.MergeAndSaveBiometrics(BiometricImporterMapper.ParseBiometricJsonFile(ofd.FileName));
                    RefreshAnalyticsExtensions();
                }
            };

            menu.DropDownItems.Add(itemPain);
            menu.DropDownItems.Add(itemBio);
            var itemDigest = new ToolStripMenuItem("Training Digest Report (Weekly / Monthly)...", CreateMenuIcon("trainingDigest"));
            itemDigest.Click += (_, _) => { var bio = BiometricImporterMapper.LoadBiometricHistory(); if(bio.Count == 0) bio = BiometricImporterMapper.BuildFallbackFromWorkouts(allWorkouts); var pmc = currentTrainingLoadSeries.Select(p => (p.Date, p.CtlFitness, p.AtlFatigue, p.TsbForm)).ToList(); using var dlg = new TrainingDigestDialogForm(allWorkouts, pmc, bio, PainInjuryDialogForm.LoadPainEntries(), isMetricUnits, ThemePalette.Get(currentTheme, isDarkMode), itemDigest.Image as Bitmap); dlg.ShowDialog(this); };
            menu.DropDownItems.Add(itemDigest);
            var itemTemplates = new ToolStripMenuItem("Plan Templates && Smart Rebalancing...", CreateMenuIcon("planTemplates"));
            itemTemplates.Click += (_, _) => { using var dlg = new PlanTemplatesDialogForm(isMetricUnits, pnlTrainingLoadHeader.BackColor, dgvWorkouts.BackgroundColor, dgvWorkouts.DefaultCellStyle.ForeColor, dgvWorkouts.ColumnHeadersDefaultCellStyle.BackColor, dgvWorkouts.ColumnHeadersDefaultCellStyle.ForeColor); dlg.ShowDialog(this); };
            menu.DropDownItems.Add(itemTemplates);
            var itemFuel = new ToolStripMenuItem("Heat Strain Pace && Race Fueling Planner...", CreateMenuIcon("heatFueling"));
            itemFuel.Click += (_, _) => { using var dlg = new RaceFuelingDialogForm(pnlTrainingLoadHeader.BackColor, dgvWorkouts.BackgroundColor, dgvWorkouts.DefaultCellStyle.ForeColor, ThemePalette.Get(currentTheme, isDarkMode), itemFuel.Image as Bitmap); dlg.ShowDialog(this); };
            menu.DropDownItems.Add(itemFuel);
            var gpxBmp = new Bitmap(28, 28);
            using(var gg = Graphics.FromImage(gpxBmp)) {
                gg.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var mtn = new SolidBrush(Color.FromArgb(46, 125, 210));
                gg.FillPolygon(mtn, new[] { new Point(2, 24), new Point(10, 9), new Point(16, 17), new Point(20, 11), new Point(26, 24) });
                using var pin = new SolidBrush(Color.FromArgb(235, 87, 87));
                gg.FillEllipse(pin, 17, 3, 7, 7);
            }
            var itemGpxSolver = new ToolStripMenuItem("GPX Course Pacing && Aid-Station Fueling Solver...", gpxBmp);
            itemGpxSolver.Click += (_, _) => { using var dlg = new CourseSimulationForm(!isMetricUnits, pnlTrainingLoadHeader.BackColor, dgvWorkouts.BackgroundColor, dgvWorkouts.DefaultCellStyle.ForeColor, dgvWorkouts.ColumnHeadersDefaultCellStyle.BackColor, dgvWorkouts.ColumnHeadersDefaultCellStyle.ForeColor); dlg.ShowDialog(this); };
            menu.DropDownItems.Add(itemGpxSolver);
            int helpIdx = mainMenuStrip.Items.IndexOf(mainMenuStrip.Items.Cast<ToolStripItem>().First(x => x.Text.Contains("Help")));
            menu.ImageScaling = ToolStripItemImageScaling.None;

            if(menu.DropDown is ToolStripDropDownMenu add) {
                add.ImageScalingSize = new Size(28, 28);

                foreach(ToolStripItem s in add.Items)
                    s.ImageScaling = ToolStripItemImageScaling.None;
            }

            mainMenuStrip.Items.Insert(helpIdx, menu);

            lblReadinessBadge = new ToolStripLabel("Readiness: --") { Alignment = ToolStripItemAlignment.Right, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            mainMenuStrip.Items.Add(lblReadinessBadge);
            var qBmp = new Bitmap(20, 20);
            using(var g = Graphics.FromImage(qBmp)) {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var bg = new SolidBrush(Color.FromArgb(0, 120, 215));
                g.FillEllipse(bg, 1, 1, 18, 18);
                using var fn = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                var sz = g.MeasureString("?", fn);
                g.DrawString("?", fn, Brushes.White, (20 - sz.Width) / 2f, (20 - sz.Height) / 2f);
            }
            var btnReadinessHelp = new ToolStripButton(qBmp) { Alignment = ToolStripItemAlignment.Right, ToolTipText = "What does Readiness mean?", DisplayStyle = ToolStripItemDisplayStyle.Image, ImageScaling = ToolStripItemImageScaling.None };
            btnReadinessHelp.Click += (s, e) => ReadinessHelpDialog.Show(this);
            mainMenuStrip.Items.Add(btnReadinessHelp);
        }

        /// <summary>
        /// Refreshes the PR Medals tab and updates the top Readiness Score badge.
        /// </summary>
        private void ApplyAnalyticsTheme() {
            var bg = pnlTrainingLoadHeader.BackColor;
            var grid = dgvWorkouts.BackgroundColor;
            var fg = dgvWorkouts.DefaultCellStyle.ForeColor;
            var hdrBg = dgvWorkouts.ColumnHeadersDefaultCellStyle.BackColor;
            var hdrFg = dgvWorkouts.ColumnHeadersDefaultCellStyle.ForeColor;
            lblPmcRampStatus.ForeColor = fg;
            lblPmcRampStatus.BackColor = bg;
            lblReadinessBadge.ForeColor = mainMenuStrip.ForeColor;
            lblReadinessBadge.BackColor = mainMenuStrip.BackColor;
            prMedalsTabBuilder?.ApplyTheme(bg, grid, fg, hdrBg, hdrFg);
        }

        /// <summary>
        /// Executes the <c>RefreshAnalyticsExtensions</c> operation.
        /// </summary>
        private void RefreshAnalyticsExtensions() {
            InitializeAnalyticsMenuHooks();
            prMedalsTabBuilder?.RefreshMedals(allWorkouts, isMetricUnits);

            var history = BiometricImporterMapper.LoadBiometricHistory();

            if(history.Count == 0)
                history = BiometricImporterMapper.BuildFallbackFromWorkouts(allWorkouts);

            var today = history.LastOrDefault() ?? new DailyBiometricRecord { Date = DateTime.Today };

            double latestTsb = currentTrainingLoadSeries.Count > 0 ? currentTrainingLoadSeries[^1].TsbForm : 0.0;
            var readiness = PerformanceAnalyticsEngine.CalculateDailyReadiness(today, history, latestTsb);
            lblReadinessBadge.Text = $"Readiness: {readiness.Score}/100 ({readiness.StatusLabel})";
        }

        /// <summary>
        /// Selects and scrolls to the workout row matching the specified WorkoutKey.
        /// </summary>
        /// <param name="workoutKey">The unique workout key.</param>
        /// <summary>
        /// Gets or executes <c>SelectWorkoutByKey</c>.
        /// </summary>
        private void SelectWorkoutByKey(string workoutKey) {
            for(int i = 0; i < filteredWorkouts.Count; i++)

                if(WorkoutHelper.BuildWorkoutKey(filteredWorkouts[i]) == workoutKey && i < dgvWorkouts.Rows.Count) {
                    dgvWorkouts.ClearSelection();

                    dgvWorkouts.Rows[i].Selected = true;
                    dgvWorkouts.CurrentCell = dgvWorkouts.Rows[i].Cells[0];

                    dgvWorkouts.FirstDisplayedScrollingRowIndex = i;
                    dgvWorkouts.Focus();
                    break;

                }
        }
    }
}

