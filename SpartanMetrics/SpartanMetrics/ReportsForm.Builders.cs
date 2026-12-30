// ============================================================================
// File:        ReportsForm.Builders.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Report builders, daily Training Log bar chart, and CSV exporter.
// ============================================================================
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Represents the <see cref="ReportsForm"/> class.
    /// </summary>
    internal sealed partial class ReportsForm {
        /// <summary>
        /// Builds the report selector toolbar, daily bar chart, grid, and export controls.
        /// </summary>
        private void BuildLayout() {
            mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            cmbReport.Items.AddRange(new object[] { "Training Log", "Health Status", "Race Readiness & Taper", "Volume & Intensity Distribution", "Gear & Equipment Mileage", "Personal Records (PRs) Summary" });
            cmbReport.SelectedIndexChanged += (s, e) => RenderSelectedReport();

            StyleBtn(btnImportWellness, "Import Garmin Wellness JSON...", 195);
            btnImportWellness.Visible = false;
            btnImportWellness.Click += (s, e) => ImportGarminWellnessJson();
            StyleBtn(btnExportCsv, "Export CSV...", 110);
            btnExportCsv.Click += (s, e) => ExportCurrentGridCsv();
            var btnHelp = new Button();
            StyleBtn(btnHelp, "? Help", 80);
            btnHelp.BackColor = palette.PrimaryAccent;
            btnHelp.Click += (s, e) => ShowReportsHelpDialog();
            KeyPreview = true;
            KeyDown += (s, e) => { if(e.KeyCode == Keys.F1) { ShowReportsHelpDialog(); e.Handled = true; } };
            StyleBtn(btnClose, "Close", 85);
            btnClose.Click += (s, e) => Close();

            var top = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            top.Controls.AddRange(new Control[] { new System.Windows.Forms.Label { Text = "Report:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) }, cmbReport, btnImportWellness, lblBanner });

            plotDailyLog.Dock = DockStyle.Fill;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.RowHeadersVisible = false;
            dgvReport.BorderStyle = BorderStyle.FixedSingle;
            dgvReport.BackgroundColor = palette.CardBg;
            dgvReport.GridColor = palette.GridColor;
            dgvReport.DefaultCellStyle.BackColor = palette.CardBg;
            dgvReport.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var bot = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };
            bot.Controls.AddRange(new Control[] { btnClose, btnExportCsv, btnHelp });
            mainLayout.Controls.Add(top, 0, 0);
            mainLayout.Controls.Add(plotDailyLog, 0, 1);
            mainLayout.Controls.Add(dgvReport, 0, 2);
            mainLayout.Controls.Add(bot, 0, 3);
            Controls.Add(mainLayout);
        }

        /// <summary>
        /// Renders the stacked daily activity bar chart across Start Date to End Date.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="du">Distance unit label (<c>mi</c> or <c>km</c>).</param>
        private void RenderDailyTrainingLogChart(double df, string du) {
            plotDailyLog.Plot.Clear();
            plotDailyLog.Plot.Legend.ManualItems.Clear();

            foreach(var p in plotDailyLog.Plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                plotDailyLog.Plot.Remove(p);

            int totalDays = Math.Max(1, (rangeEnd - rangeStart).Days + 1);
            var days = Enumerable.Range(0, totalDays).Select(i => rangeStart.AddDays(i)).ToList();
            var sports = workouts.Select(w => w.Sport).Distinct().OrderBy(s => s).ToList();
            var bars = new List<ScottPlot.Bar>();
            var ticks = new List<Tick>();
            int step = Math.Max(1, totalDays / 18);

            for(int i = 0; i < days.Count; i++) {
                DateTime d = days[i];

                if(i % step == 0)
                    ticks.Add(new Tick(i, d.ToString("MM/dd")));
                double cum = 0;

                foreach(string sp in sports) {
                    double val = workouts.Where(w => w.Date.Date == d && w.Sport == sp).Sum(w => w.DistanceMiles * df);

                    if(val > 0) {
                        bars.Add(new ScottPlot.Bar { Position = i, ValueBase = cum, Value = cum + val, Size = 0.72, FillColor = GetLogSportColor(sp) });
                        cum += val;
                    }
                }
            }

            if(bars.Count > 0)
                plotDailyLog.Plot.Add.Bars(bars);

            foreach(string sp in sports)
                plotDailyLog.Plot.Legend.ManualItems.Add(new LegendItem { LabelText = sp, FillColor = GetLogSportColor(sp) });

            plotDailyLog.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
            plotDailyLog.Plot.ShowLegend(Edge.Bottom);
            plotDailyLog.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            plotDailyLog.Plot.Title($"Daily Activities ({rangeStart:MM/dd/yyyy} – {rangeEnd:MM/dd/yyyy})");
            plotDailyLog.Plot.YLabel($"Distance ({du})");
            plotDailyLog.Plot.FigureBackground.Color = ScottPlot.Color.FromHex(palette.PlotFigureHex);
            plotDailyLog.Plot.DataBackground.Color = ScottPlot.Color.FromHex(palette.PlotDataHex);
            plotDailyLog.Plot.Axes.Color(ScottPlot.Color.FromHex(palette.PlotAxisHex));
            plotDailyLog.Plot.Axes.AutoScale();
            plotDailyLog.Plot.Axes.SetLimitsX(-0.6, days.Count - 0.4);
            plotDailyLog.Plot.Axes.SetLimitsY(0, double.NaN);
            plotDailyLog.Refresh();
        }

        /// <summary>
        /// Maps a sport name to a pastel chart color.
        /// </summary>
        /// <param name="s">The sport name.</param>
        /// <returns>The corresponding <see cref="ScottPlot.Color"/>.</returns>
        private static ScottPlot.Color GetLogSportColor(string s) => s.ToLowerInvariant() switch {
            var x when x.Contains("swim") => ScottPlot.Color.FromHex("#5B8FB9"),
            var x when x.Contains("cycl") || x.Contains("bik") => ScottPlot.Color.FromHex("#C88A65"),
            var x when x.Contains("run") => ScottPlot.Color.FromHex("#6A997B"),
            var x when x.Contains("walk") => ScottPlot.Color.FromHex("#C2B280"),
            _ => ScottPlot.Color.FromHex("#887BB0")
        };

        /// <summary>
        /// Populates the active report chart and table.
        /// </summary>
        private void RenderSelectedReport() {
            var cat = (ReportCategory)Math.Max(0, cmbReport.SelectedIndex);
            bool isLog = cat == ReportCategory.TrainingLog;
            plotDailyLog.Visible = isLog;
            mainLayout.RowStyles[1].Height = isLog ? 320 : 0;
            btnImportWellness.Visible = cat == ReportCategory.HealthStatus;
            double df = isMetric ? MilesToKm : 1.0, ef = isMetric ? FeetToMeters : 1.0;
            string du = isMetric ? "km" : "mi", eu = isMetric ? "m" : "ft";

            if(isLog) {
                RenderDailyTrainingLogChart(df, du);
                dgvReport.DataSource = workouts.OrderByDescending(w => w.Date).Select(w => {
                    dataStore.NotesByKey.TryGetValue(WorkoutHelper.BuildWorkoutKey(w), out var n);
                    return new {
                        Date = w.Date.ToString("MM/dd/yyyy"),
                        Sport = w.Sport,
                        Source = w.Source,
                        Distance = $"{w.DistanceMiles * df:F2} {du}",
                        Time = w.FormattedDuration,
                        Pace = w.FormatPace(isMetric),
                        AvgHR = w.AvgHeartRate > 0 ? $"{w.AvgHeartRate}" : "--",
                        Elevation = $"{Math.Round(w.TotalAscentFeet * ef):N0} {eu}",
                        Gear = n?.GearName ?? "",
                        Notes = n?.Notes ?? ""
                    };
                }).ToList();
                lblBanner.Text = $"Range: {rangeStart:MM/dd/yyyy} - {rangeEnd:MM/dd/yyyy}   |   Sessions: {workouts.Count}   |   Total: {workouts.Sum(w => w.DistanceMiles) * df:F2} {du}";
            }
            else if(cat == ReportCategory.HealthStatus)
                RenderHealthStatusReport();
            else if(cat == ReportCategory.RaceReadiness)
                RenderRaceReadinessReport(df, du);
            else if(cat == ReportCategory.VolumeDistribution)
                RenderVolumeReport(df, ef, du, eu);
            else if(cat == ReportCategory.GearMileage)
                RenderGearReport(df, du);
            else
                RenderPrReport(df, ef, du, eu);
        }

        /// <summary>
        /// Renders daily Health Status &amp; Recovery metrics alongside training readiness.
        /// </summary>
        private void RenderHealthStatusReport() {
            var load = DashboardLogic.CalculateTrainingLoadSeries(workouts, DateTime.Today.AddDays(-30), DateTime.Today);
            string wellnessPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "wellness_cache.json");
            var wellness = File.Exists(wellnessPath) ? JsonSerializer.Deserialize<List<Dictionary<string, string>>>(File.ReadAllText(wellnessPath)) ?? new() : new();

            if(wellness.Count > 0) {
                dgvReport.DataSource = wellness.Select(x => new { Date = x.GetValueOrDefault("Date", "--"), Sleep = x.GetValueOrDefault("Sleep", "--"), SleepScore = x.GetValueOrDefault("SleepScore", "--"), HRV = x.GetValueOrDefault("HRV", "--"), RestingHR = x.GetValueOrDefault("RestingHR", "--"), BodyBattery = x.GetValueOrDefault("BodyBattery", "--"), Stress = x.GetValueOrDefault("Stress", "--") }).ToList();
                lblBanner.Text = $"Loaded {wellness.Count} daily Garmin wellness entries";
            }
            else {
                dgvReport.DataSource = load.OrderByDescending(p => p.Date).Select(p => new { Date = p.Date.ToString("MM/dd/yyyy"), DailyTSS = $"{p.DailyTss:F0}", Fitness_CTL = $"{p.CtlFitness:F1}", Fatigue_ATL = $"{p.AtlFatigue:F1}", Form_TSB = $"{p.TsbForm:+0.0;-0.0;0.0}", Sleep = "Import JSON", HRV = "Import JSON", BodyBattery = "Import JSON" }).ToList();
                lblBanner.Text = "Showing CTL/ATL/TSB readiness — Click 'Import Garmin Wellness JSON...' to load Sleep, HRV & Body Battery";
            }
        }

        /// <summary>
        /// Imports Garmin exported sleepData or UDSFile wellness JSON records.
        /// </summary>
        private void ImportGarminWellnessJson() {
            using var ofd = new OpenFileDialog { Filter = "Garmin Wellness JSON (*.json)|*.json", Title = "Select Garmin sleepData or UDSFile JSON" };

            if(ofd.ShowDialog(this) != DialogResult.OK)
                return;

            using var doc = JsonDocument.Parse(File.ReadAllText(ofd.FileName));
            var rows = new List<Dictionary<string, string>>();

            if(doc.RootElement.ValueKind == JsonValueKind.Array) {
                foreach(var el in doc.RootElement.EnumerateArray()) {
                    rows.Add(new Dictionary<string, string> {
                        ["Date"] = el.TryGetProperty("calendarDate", out var d) ? d.ToString() : "--",
                        ["Sleep"] = el.TryGetProperty("sleepTimeSeconds", out var s) && s.TryGetDouble(out double sec) ? $"{sec / 3600.0:F1} hr" : "--",
                        ["SleepScore"] = el.TryGetProperty("sleepScores", out var sc) && sc.TryGetProperty("overall", out var ov) && ov.TryGetProperty("value", out var v) ? v.ToString() : "--",
                        ["HRV"] = el.TryGetProperty("lastNightAvg", out var hrv) ? $"{hrv} ms" : "--",
                        ["RestingHR"] = el.TryGetProperty("restingHeartRate", out var rhr) ? $"{rhr} bpm" : "--",
                        ["BodyBattery"] = el.TryGetProperty("bodyBatteryHighestValue", out var bb) ? $"{bb}" : "--",
                        ["Stress"] = el.TryGetProperty("averageStressLevel", out var st) ? $"{st}" : "--"
                    });
                }
            }

            string wellnessPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "wellness_cache.json");
            Directory.CreateDirectory(Path.GetDirectoryName(wellnessPath)!);
            File.WriteAllText(wellnessPath, JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true }));
            RenderHealthStatusReport();
        }

        /// <summary>
        /// Renders upcoming race countdowns, target paces, and taper dates.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="du">Distance unit label (<c>mi</c> or <c>km</c>).</param>
        private void RenderRaceReadinessReport(double df, string du) {
            dgvReport.DataSource = dataStore.TargetRaces.Where(r => r.RaceDate.Date >= DateTime.Today).OrderBy(r => r.RaceDate).Select(r => { var p = DashboardLogic.CalculateRacePlan(r, DateTime.Today); return new { Race = p.Name, Event = p.Sport, Date = p.RaceDate.ToString("MM/dd/yyyy"), DaysOut = p.DaysRemaining, Distance = p.DistanceMiles > 0 ? $"{p.DistanceMiles * df:F2} {du}" : "Fixed Time", TargetPace = p.RequiredPaceMinPerMile > 0 ? DashboardLogic.FormatPaceMinutes(isMetric ? p.RequiredPaceMinPerKm : p.RequiredPaceMinPerMile) : "--", TaperStart = p.RecommendedTaperStart.ToString("MM/dd/yyyy") }; }).ToList();
            lblBanner.Text = $"Upcoming Target Races: {dgvReport.Rows.Count}";
        }

        /// <summary>
        /// Renders volume and intensity distribution grouped by sport.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="ef">Elevation unit conversion factor.</param>
        /// <param name="du">Distance unit label (<c>mi</c> or <c>km</c>).</param>
        /// <param name="eu">Elevation unit label (<c>ft</c> or <c>m</c>).</param>
        private void RenderVolumeReport(double df, double ef, string du, string eu) {
            double totalMiles = Math.Max(0.001, workouts.Sum(w => w.DistanceMiles));
            dgvReport.DataSource = workouts.GroupBy(w => w.Sport).OrderByDescending(g => g.Sum(x => x.DistanceMiles)).Select(g => new { Sport = g.Key, Sessions = g.Count(), Distance = $"{g.Sum(x => x.DistanceMiles) * df:F2} {du}", Share = $"{(g.Sum(x => x.DistanceMiles) / totalMiles) * 100:F1}%", Time = $"{TimeSpan.FromSeconds(g.Sum(x => x.Duration.TotalSeconds)).TotalHours:F1} hr", AvgHR = g.Any(x => x.AvgHeartRate > 0) ? $"{g.Where(x => x.AvgHeartRate > 0).Average(x => x.AvgHeartRate):F0} bpm" : "--", Elevation = $"{Math.Round(g.Sum(x => x.TotalAscentFeet) * ef):N0} {eu}" }).ToList();
            lblBanner.Text = $"Active Sports: {dgvReport.Rows.Count}";
        }

        /// <summary>
        /// Renders distance and duration logged per gear item.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="du">Distance unit label (<c>mi</c> or <c>km</c>).</param>
        private void RenderGearReport(double df, string du) {
            var rows = workouts.Select(w => { dataStore.NotesByKey.TryGetValue(WorkoutHelper.BuildWorkoutKey(w), out var n); return (Workout: w, Gear: string.IsNullOrWhiteSpace(n?.GearName) ? "Unassigned" : n.GearName.Trim()); }).GroupBy(x => x.Gear).OrderByDescending(g => g.Sum(x => x.Workout.DistanceMiles)).Select(g => new { Gear = g.Key, Sessions = g.Count(), Distance = $"{g.Sum(x => x.Workout.DistanceMiles) * df:F2} {du}", Hours = $"{TimeSpan.FromSeconds(g.Sum(x => x.Workout.Duration.TotalSeconds)).TotalHours:F1} hr", LastUsed = g.Max(x => x.Workout.Date).ToString("MM/dd/yyyy") }).ToList();
            dgvReport.DataSource = rows;
            lblBanner.Text = $"Tracked Gear Items: {rows.Count}";
        }

        /// <summary>
        /// Renders best distance, duration, elevation, and pace records per sport.
        /// </summary>
        /// <param name="df">Distance unit conversion factor.</param>
        /// <param name="ef">Elevation unit conversion factor.</param>
        /// <param name="du">Distance unit label (<c>mi</c> or <c>km</c>).</param>
        /// <param name="eu">Elevation unit label (<c>ft</c> or <c>m</c>).</param>
        private void RenderPrReport(double df, double ef, string du, string eu) {
            dgvReport.DataSource = workouts.GroupBy(w => w.Sport).OrderBy(g => g.Key).Select(g => { var fastest = g.Where(x => x.AvgPaceMinPerMile > 0 && x.DistanceMiles >= 0.5).OrderBy(x => x.AvgPaceMinPerMile).FirstOrDefault(); return new { Sport = g.Key, LongestDist = $"{g.Max(x => x.DistanceMiles) * df:F2} {du}", LongestTime = TimeSpan.FromSeconds(g.Max(x => x.Duration.TotalSeconds)).ToString(@"hh\:mm\:ss"), MaxClimb = $"{Math.Round(g.Max(x => x.TotalAscentFeet) * ef):N0} {eu}", BestPace = fastest != null ? $"{fastest.FormatPace(isMetric)} ({fastest.Date:MM/dd/yy})" : "--" }; }).ToList();
            lblBanner.Text = "Best Performances Across Filtered Workouts";
        }

        /// <summary>
        /// Exports the active report table to a CSV file.
        /// </summary>
        private void ExportCurrentGridCsv() {
            using var sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = $"{cmbReport.SelectedItem?.ToString()?.Replace(" ", "_") ?? "Report"}.csv" };

            if(sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", dgvReport.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"")));

            foreach(DataGridViewRow row in dgvReport.Rows)
                sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString()?.Replace("\"", "\"\"")}\"")));

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Applies consistent theme styling to a button.
        /// </summary>
        /// <param name="b">The button to style.</param>
        /// <param name="t">The button display text.</param>
        /// <param name="w">The button width in pixels.</param>
        private void StyleBtn(Button b, string t, int w) {
            b.Text = t;
            b.Width = w;
            b.Height = 28;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = palette.SecondaryAccent;
            b.ForeColor = System.Drawing.Color.White;
        }
    }
}

