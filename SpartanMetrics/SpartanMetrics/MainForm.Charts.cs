// ============================================================================
// File:        MainForm.Charts.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Partial class for MainForm handling ScottPlot chart styling,
//              weekly Monday axis shading, pastel sport color palette,
//              Distance/Duration plots, Heart Rate trends, Sport Donut
//              breakdown, Weekly Stacked Volume, Fitness/Fatigue/Form
//              (CTL/ATL/TSB) curves, and mouse hover readouts.
// ============================================================================
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BarList = System.Collections.Generic.List<ScottPlot.Bar>;
using DateList = System.Collections.Generic.List<System.DateTime>;
using DateReadOnlyList = System.Collections.Generic.IReadOnlyList<System.DateTime>;
using PieSliceList = System.Collections.Generic.List<ScottPlot.PieSlice>;
using StringList = System.Collections.Generic.List<string>;
using TickList = System.Collections.Generic.List<ScottPlot.Tick>;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Represents the MainForm class in SpartanMetrics.
    /// </summary>
    public partial class MainForm {
        private WorkoutSummary? lastHoveredDistanceWorkout;
        private WorkoutSummary? lastHoveredHrWorkout;
        private TabPage tabTimeChart = new();
        private ScottPlot.WinForms.FormsPlot plotTimeChart = new();
        private WorkoutSummary? lastHoveredTimeWorkout;
        private TabPage tabTrainingLoad = new();
        private ScottPlot.WinForms.FormsPlot plotTrainingLoad = new();
        private Panel pnlTrainingLoadHeader = new();
        private Button btnTrainingLoadHelp = new();
        private Rectangle trainingLoadHelpBadgeBounds = Rectangle.Empty;
        private List<TrainingLoadPoint> currentTrainingLoadSeries = new();
        private string trainingLoadBaseTitle = "Fitness, Fatigue & Form (CTL / ATL / TSB)";
        private ScottPlot.Plottables.Crosshair? trainingLoadCrosshair;

        private List<(double X, WorkoutSummary Workout)> plottedDistancePoints = new();
        private List<(double X, WorkoutSummary Workout)> plottedHrPoints = new();

        /// <summary>
        /// Executes the InitializeTrainingLoadTab operation.
        /// </summary>
        private void InitializeTrainingLoadTab() {
            tabTrainingLoad.Text = "Fitness && Form (CTL/ATL/TSB)";
            pnlTrainingLoadHeader.Dock = DockStyle.Top;
            pnlTrainingLoadHeader.Height = 32;
            pnlTrainingLoadHeader.Padding = new Padding(6, 4, 8, 2);

            btnTrainingLoadHelp.Text = "? Fitness && Form Guide";
            btnTrainingLoadHelp.AutoSize = true;
            btnTrainingLoadHelp.Dock = DockStyle.Right;
            btnTrainingLoadHelp.FlatStyle = FlatStyle.Flat;
            btnTrainingLoadHelp.Cursor = Cursors.Hand;
            btnTrainingLoadHelp.Click += (s, e) => OpenFitnessAndFormDocs();

            lblPmcRampStatus.Dock = DockStyle.Left;
            lblPmcRampStatus.TextAlign = ContentAlignment.MiddleLeft;
            pnlTrainingLoadHeader.Controls.Add(lblPmcRampStatus);
            btnTrainingLoadHelp.Visible = false;
            plotTrainingLoad.Dock = DockStyle.Fill;
            tabTrainingLoad.Controls.Add(plotTrainingLoad);
            tabTrainingLoad.Controls.Add(pnlTrainingLoadHeader);
            tabTimeChart.Text = "Time Bar Chart";
            plotTimeChart.Dock = DockStyle.Fill;
            tabTimeChart.Controls.Add(plotTimeChart);
            tabCharts.TabPages.Insert(1, tabTimeChart);
            tabCharts.TabPages.Insert(3, tabTrainingLoad);

            tabCharts.SizeMode = TabSizeMode.Normal;
            tabCharts.Padding = new Point(14, 4);
            tabCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabCharts.DrawItem += TabCharts_DrawItem;
            tabCharts.MouseUp += TabCharts_MouseUp;
        }

        /// <summary>
        /// Executes the WireChartHoverEvents operation.
        /// </summary>
        private void WireChartHoverEvents() {
            plotElevation.MouseMove += plotElevation_MouseMove;
            plotDistance.MouseMove += plotDistance_MouseMove;
            plotTimeChart.MouseMove += plotTimeChart_MouseMove;
            plotTimeChart.MouseLeave += (s, e) => { lastHoveredTimeWorkout = null; plotTimeChart.Plot.Title("Workout Duration (Minutes) by Sport — Bar Chart"); plotTimeChart.Refresh(); };
            plotHrPace.MouseMove += plotHrPace_MouseMove;
            plotDistance.MouseLeave += plotDistance_MouseLeave;
            plotHrPace.MouseLeave += plotHrPace_MouseLeave;

            plotElevation.MouseLeave += (s, e) => {
                lastHoveredTrackIndex = -1;

                if(gpsHoverMarker != null && gpsHoverMarker.IsVisible) {
                    gpsHoverMarker.IsVisible = false;
                    plotGpsMap.Refresh();
                }
            };

            plotTrainingLoad.MouseMove += PlotTrainingLoad_MouseMove;
            plotTrainingLoad.MouseLeave += (s, e) => {
                if(trainingLoadCrosshair != null)
                    trainingLoadCrosshair.IsVisible = false;

                plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
                plotTrainingLoad.Refresh();
            };
        }

        /// <summary>
        /// Executes the TabCharts_DrawItem operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void TabCharts_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= tabCharts.TabPages.Count)
                return;

            ThemePalette palette = ThemePalette.Get(currentTheme, isDarkMode);
            TabPage page = tabCharts.TabPages[e.Index];
            bool isSelected = e.Index == tabCharts.SelectedIndex;
            System.Drawing.Color bgColor = isSelected ? palette.CardBg : palette.FormBg;
            System.Drawing.Color fgColor = palette.TextFg;

            using var bgBrush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            if(false && page == tabTrainingLoad) {
                int badgeSize = 16;
                int badgeX = e.Bounds.Right - badgeSize - 6;
                int badgeY = e.Bounds.Top + (e.Bounds.Height - badgeSize) / 2;
                trainingLoadHelpBadgeBounds = new Rectangle(badgeX, badgeY, badgeSize, badgeSize);

                Rectangle textRect = new(e.Bounds.X + 4, e.Bounds.Y, badgeX - e.Bounds.X - 6, e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    e.Font ?? Font,
                    textRect,
                    fgColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var badgeBrush = new SolidBrush(palette.HeaderBg);
                e.Graphics.FillEllipse(badgeBrush, trainingLoadHelpBadgeBounds);

                using var badgeFont = new Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
                TextRenderer.DrawText(
                    e.Graphics,
                    "?",
                    badgeFont,
                    trainingLoadHelpBadgeBounds,
                    System.Drawing.Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else {
                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    e.Font ?? Font,
                    e.Bounds,
                    fgColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>
        /// Executes the TabCharts_MouseUp operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void TabCharts_MouseUp(object? sender, MouseEventArgs e) {
            if(e.Button == MouseButtons.Left && trainingLoadHelpBadgeBounds.Contains(e.Location))
                OpenFitnessAndFormDocs();
        }

        /// <summary>
        /// Executes the StylePlot operation.
        /// </summary>
        /// <param name="plotControl">The plotControl parameter.</param>
        /// <param name="theme">The theme parameter.</param>
        /// <param name="darkMode">The darkMode parameter.</param>
        private void StylePlot(ScottPlot.WinForms.FormsPlot plotControl, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            var plot = plotControl.Plot;

            if(plotControl == plotElevation) {
                ScottPlot.Color elevColor = darkMode ? ScottPlot.Color.FromHex("#BAE6FD") : ScottPlot.Colors.DodgerBlue;

                foreach(var sc in plot.GetPlottables<ScottPlot.Plottables.Scatter>())
                    sc.Color = elevColor;

                foreach(var fy in plot.GetPlottables<ScottPlot.Plottables.FillY>())
                    fy.FillColor = elevColor.WithAlpha(darkMode ? 0.55 : 0.25);
            }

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

        /// <summary>
        /// Executes the plotDistance_MouseLeave operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void plotDistance_MouseLeave(object? sender, EventArgs e) {
            lastHoveredDistanceWorkout = null;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            string selectedStyle = cmbChartStyle.SelectedItem?.ToString() ?? "Bar Chart";
            plotDistance.Plot.Title($"Workout {selectedMetric} by Sport — {selectedStyle}");
            plotDistance.Refresh();
        }

        /// <summary>
        /// Executes the plotHrPace_MouseLeave operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void plotHrPace_MouseLeave(object? sender, EventArgs e) {
            lastHoveredHrWorkout = null;
            plotHrPace.Plot.Title("Average Heart Rate Trend by Sport");
            plotHrPace.Refresh();
        }

        /// <summary>
        /// Converts verbose sport names into concise Swim, Bike, Run, Walk, or Hike labels.
        /// </summary>
        private static string FormatShortSport(string s) {
            string k = (s ?? "").ToLowerInvariant();

            if(k.Contains("swim"))
                return "Swim";

            if(k.Contains("cycl") || k.Contains("bik") || k.Contains("ride"))
                return "Bike";

            if(k.Contains("walk"))
                return "Walk";

            if(k.Contains("hik"))
                return "Hike";

            if(k.Contains("run"))
                return "Run";

            return s ?? string.Empty;
        }

        private void plotDistance_MouseMove(object? sender, MouseEventArgs e) {
            if(plottedDistancePoints.Count == 0)
                return;

            Coordinates mouseCoords = plotDistance.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            var nearest = plottedDistancePoints.MinBy(p => Math.Abs(p.X - mouseCoords.X));
            WorkoutSummary workout = nearest.Workout;

            if(ReferenceEquals(workout, lastHoveredDistanceWorkout))
                return;

            lastHoveredDistanceWorkout = workout;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            double yValue = GetMetricValue(workout, selectedMetric);
            string unitLabel = selectedMetric switch {
                "Distance (Kilometers)" => "km",
                "Duration (Minutes)" => "min",
                _ => "mi"
            };
            plotDistance.Plot.Title($"{workout.Date:MM/dd/yyyy} | {FormatShortSport(workout.Sport)} | {yValue:F2} {unitLabel} | Pace: {workout.FormattedPace}");
            plotDistance.Refresh();
        }

        /// <summary>
        /// Executes the plotHrPace_MouseMove operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void plotHrPace_MouseMove(object? sender, MouseEventArgs e) {
            if(plottedHrPoints.Count == 0)
                return;

            Coordinates mouseCoords = plotHrPace.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            var nearest = plottedHrPoints.MinBy(p => Math.Abs(p.X - mouseCoords.X));
            WorkoutSummary workout = nearest.Workout;

            if(ReferenceEquals(workout, lastHoveredHrWorkout))
                return;

            lastHoveredHrWorkout = workout;
            plotHrPace.Plot.Title($"{workout.Date:MM/dd/yyyy} | {FormatShortSport(workout.Sport)} | Avg HR: {workout.AvgHeartRate} bpm | Max HR: {workout.MaxHeartRate} bpm");
            plotHrPace.Refresh();
        }

        // Returns a soft pastel ScottPlot color mapped to each endurance sport category
        /// <summary>
        /// Executes the GetSportColor operation.
        /// </summary>
        /// <param name="sport">The sport parameter.</param>
        /// <returns>The result of GetSportColor.</returns>
        private static ScottPlot.Color GetSportColor(string sport) {
            string lower = sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim().ToLowerInvariant();

            if(lower.Contains("swim"))
                return ScottPlot.Color.FromHex("#5B8FB9"); // Pastel Sky Blue

            if(lower.Contains("cycl") || lower.Contains("ride") || lower.Contains("bik"))
                return ScottPlot.Color.FromHex("#C88A65"); // Pastel Peach

            if(lower.Contains("run"))
                return ScottPlot.Color.FromHex("#6A997B"); // Pastel Mint Green

            if(lower.Contains("walk"))
                return ScottPlot.Color.FromHex("#C2B280"); // Pastel Butter Yellow

            if(lower.Contains("strength") || lower.Contains("weight"))
                return ScottPlot.Color.FromHex("#887BB0"); // Pastel Lavender

            if(lower.Contains("hik"))
                return ScottPlot.Color.FromHex("#7A9A65"); // Pastel Sage Green

            if(lower.Contains("kayak") || lower.Contains("row") || lower.Contains("paddl"))
                return ScottPlot.Color.FromHex("#5C8D89"); // Pastel Aqua Mint

            if(lower.Contains("ski") || lower.Contains("snowboard"))
                return ScottPlot.Color.FromHex("#6B8CAE"); // Pastel Ice Blue

            if(lower.Contains("surf"))
                return ScottPlot.Color.FromHex("#64978F"); // Pastel Seafoam

            if(lower.Contains("tennis") || lower.Contains("pickle") || lower.Contains("racquet"))
                return ScottPlot.Color.FromHex("#8DA37E"); // Pastel Lime Cream

            if(lower.Contains("multi") || lower.Contains("tri"))
                return ScottPlot.Color.FromHex("#C06C78"); // Pastel Coral Rose
            return ScottPlot.Color.FromHex("#8C9BA5");     // Pastel Neutral Mist
        }

        /// <summary>
        /// Executes the GetMetricValue operation.
        /// </summary>
        /// <param name="workout">The workout parameter.</param>
        /// <param name="metric">The metric parameter.</param>
        /// <returns>The result of GetMetricValue.</returns>
        private static double GetMetricValue(WorkoutSummary workout, string metric) {
            return metric switch {
                "Distance (Kilometers)" => Math.Round(workout.DistanceMiles * MilesToKm, 2),
                "Duration (Minutes)" => Math.Round(workout.Duration.TotalMinutes, 1),
                _ => workout.DistanceMiles
            };
        }

        /// <summary>
        /// Gets or executes <c>ConfigureWeeklyAxisAndShading</c>.
        /// </summary>
        private static void ConfigureWeeklyAxisAndShading(
            ScottPlot.WinForms.FormsPlot plotControl,
            DateReadOnlyList dates,
            bool isDark,
            int maxLabels = 55,
            string dateFormat = "MM/dd/yy",
            bool showEveryLabel = false) {
            if(dates.Count == 0)
                return;

            /// <summary>
            /// Executes the <c>GetMonday</c> operation.
            /// </summary>
            static DateTime GetMonday(DateTime d) {
                int diff = (7 + (d.DayOfWeek - DayOfWeek.Monday)) % 7;
                return d.Date.AddDays(-diff);
            }
            var weekSpans = new List<(int StartIndex, int EndIndex, DateTime WeekStart)>();
            DateTime currentWeek = GetMonday(dates.ElementAt(0));
            int spanStart = 0;

            for(int i = 1; i < dates.Count; i++) {
                DateTime wk = GetMonday(dates.ElementAt(i));

                if(wk != currentWeek) {
                    weekSpans.Add((spanStart, i - 1, currentWeek));
                    currentWeek = wk;
                    spanStart = i;
                }
            }

            weekSpans.Add((spanStart, dates.Count - 1, currentWeek));
            ScottPlot.Color bandColor = isDark
            ? ScottPlot.Colors.White.WithAlpha(0.04)
            : ScottPlot.Colors.Black.WithAlpha(0.035);

            for(int w = 0; w < weekSpans.Count; w++) {
                if(w % 2 == 1) {
                    var span = weekSpans.ElementAt(w);
                    var rect = plotControl.Plot.Add.Rectangle(span.StartIndex - 0.5, span.EndIndex + 0.5, 0, 1);
                    rect.FillColor = bandColor;
                    rect.LineWidth = 0;
                    rect.Axes.YAxis = plotControl.Plot.Axes.Left;
                }
            }

            int weekStep = showEveryLabel ? 1 : Math.Max(1, (int)Math.Ceiling((double)weekSpans.Count / maxLabels));
            var ticks = new TickList();

            for(int w = 0; w < weekSpans.Count; w += weekStep) {
                var span = weekSpans.ElementAt(w);
                ticks.Add(new Tick(span.StartIndex - 0.5, span.WeekStart.ToString(dateFormat)));
            }

            var bottomAxis = plotControl.Plot.Axes.Bottom;
            bottomAxis.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            bottomAxis.TickLabelStyle.Rotation = 65;
            bottomAxis.TickLabelStyle.Alignment = ScottPlot.Alignment.UpperLeft;
            bottomAxis.TickLabelStyle.FontSize = weekStep == 1 ? 9.0f : 10.5f;
            bottomAxis.MinimumSize = 100;
            bottomAxis.MaximumSize = 100;
        }

        /// <summary>
        /// Executes the FitWeeklyShadingHeight operation.
        /// </summary>
        /// <param name="plotControl">The plotControl parameter.</param>
        private static void FitWeeklyShadingHeight(ScottPlot.WinForms.FormsPlot plotControl) {
            var limits = plotControl.Plot.Axes.GetLimits();

            foreach(var plottable in plotControl.Plot.GetPlottables()) {
                if(plottable is ScottPlot.Plottables.Rectangle rect) {
                    rect.Y1 = limits.Bottom;
                    rect.Y2 = limits.Top;
                }
            }
        }

        /// <summary>
        /// Executes the UpdateCharts operation.
        /// </summary>
        private void UpdateCharts() {
            chronologicalWorkouts = filteredWorkouts.OrderBy(w => w.Date).ToList();
            WorkoutList chrono = chronologicalWorkouts;
            string selectedMetric = cmbChartMetric.SelectedItem?.ToString() ?? "Distance (Miles)";
            string selectedStyle = cmbChartStyle.SelectedItem?.ToString() ?? "Bar Chart";
            ScottPlot.Color pastelBorder = isDarkMode ? ScottPlot.Color.FromHex("#455A64") : ScottPlot.Color.FromHex("#78909C");
            lastHoveredDistanceWorkout = null;
            lastHoveredHrWorkout = null;

            if(chrono.Count > 0 && chrono.All(w => w.DistanceMiles <= 0) && selectedMetric != "Duration (Minutes)")
                selectedMetric = "Duration (Minutes)";

            /// <summary>
            /// Executes the <c>GetWeekStart</c> operation.
            /// </summary>
            static DateTime GetWeekStart(DateTime dateValue) {
                int diff = (7 + (dateValue.DayOfWeek - DayOfWeek.Monday)) % 7;
                return dateValue.Date.AddDays(-diff);
            }

            /// <summary>
            /// Executes the <c>CleanSportLabel</c> operation.
            /// </summary>
            static string CleanSportLabel(string sport) {
                string cleaned = sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim();

                if(cleaned.Contains("Skiing", StringComparison.OrdinalIgnoreCase) || cleaned.Contains("Snowboard", StringComparison.OrdinalIgnoreCase))
                    return "Ski / Snowboard";

                return cleaned;
            }

            /// <summary>
            /// Executes the <c>ResetBottomLegend</c> operation.
            /// </summary>
            static void ResetBottomLegend(Plot plot) {
                foreach(var panel in plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                    plot.Remove(panel);
            }
            DateList allWeeks = new();

            bool isSevenDayView = (cmbDatePreset.SelectedItem?.ToString() == "This Week") || (dtpEnd.Value.Date - dtpStart.Value.Date).Days <= 6;
            DateTime weekStartDay = dtpStart.Value.Date;
            var dayCounts = new Dictionary<int, int>();

            if(isSevenDayView) {
                plottedDistancePoints.Clear();
                for(int d = 0; d < 7; d++) {
                    DateTime dayDate = weekStartDay.AddDays(d);
                    var dayWorkouts = chrono.Where(w => w.Date.Date == dayDate).ToList();
                    dayCounts[d] = Math.Max(1, dayWorkouts.Count);
                    double slotW = 0.82 / dayCounts[d];
                    for(int j = 0; j < dayWorkouts.Count; j++)
                        plottedDistancePoints.Add(((d - 0.41) + slotW * (j + 0.5), dayWorkouts[j]));
                }
            }
            else if(chrono.Count > 0) {
                DateTime firstWeek = GetWeekStart(chrono.Min(w => w.Date));
                DateTime lastWeek = GetWeekStart(chrono.Max(w => w.Date));
                for(DateTime wk = firstWeek; wk <= lastWeek; wk = wk.AddDays(7))
                    allWeeks.Add(wk);
                plottedDistancePoints.Clear();
            }

            var weekCounts = chrono.GroupBy(w => GetWeekStart(w.Date)).ToDictionary(g => g.Key, g => g.Count());

            if(!isSevenDayView && chrono.Count > 0) {
                var groupedByWeek = chrono.GroupBy(w => GetWeekStart(w.Date)).ToDictionary(g => g.Key, g => g.ToList());

                for(int wIdx = 0; wIdx < allWeeks.Count; wIdx++) {
                    if(!groupedByWeek.TryGetValue(allWeeks[wIdx], out var weekWorkouts))
                        continue;
                    int n = weekWorkouts.Count;
                    double slotWidth = 0.80 / n;

                    for(int j = 0; j < n; j++) {
                        double centerX = (wIdx - 0.40) + slotWidth * (j + 0.5);
                        plottedDistancePoints.Add((centerX, weekWorkouts[j]));
                    }
                }
            }

            // 1. Primary Chart (Bar / Line / Area / Scatter)
            plotDistance.Plot.Clear();
            plotDistance.Plot.Legend.ManualItems.Clear();
            ResetBottomLegend(plotDistance.Plot);

            if(chrono.Count > 0) {
                if(isSevenDayView) {
                    var ticks = new List<ScottPlot.Tick>();
                    for(int d = 0; d < 7; d++) {
                        DateTime dt = weekStartDay.AddDays(d);
                        ticks.Add(new ScottPlot.Tick(d, $"{dt:ddd}\n{dt:MM/dd}"));
                        if(d % 2 == 1) {
                            var span = plotDistance.Plot.Add.HorizontalSpan(d - 0.5, d + 0.5);
                            span.FillColor = isDarkMode ? ScottPlot.Color.FromHex("#1E293B").WithAlpha(90) : ScottPlot.Color.FromHex("#F1F5F9");
                        }
                        var div = plotDistance.Plot.Add.VerticalLine(d - 0.5);
                        div.Color = isDarkMode ? ScottPlot.Color.FromHex("#334155") : ScottPlot.Color.FromHex("#CBD5E1");
                        div.LineWidth = 1f;
                    }
                    var endDiv = plotDistance.Plot.Add.VerticalLine(6.5);
                    endDiv.Color = isDarkMode ? ScottPlot.Color.FromHex("#334155") : ScottPlot.Color.FromHex("#CBD5E1");
                    endDiv.LineWidth = 1f;
                    plotDistance.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
                    plotDistance.Plot.Axes.Bottom.TickLabelStyle.Rotation = 0;
                    plotDistance.Plot.Axes.SetLimitsX(-0.5, 6.5);
                }
                else
                    ConfigureWeeklyAxisAndShading(plotDistance, allWeeks, isDarkMode, maxLabels: allWeeks.Count <= 30 ? 55 : 24, dateFormat: "MM/dd/yy", showEveryLabel: allWeeks.Count <= 30);
                var xs = plottedDistancePoints.Select(p => p.X).ToArray();
                var ys = plottedDistancePoints.Select(p => GetMetricValue(p.Workout, selectedMetric)).ToArray();

                if(selectedStyle == "Bar Chart") {
                    var barList = new BarList();

                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        WorkoutSummary w = plottedDistancePoints[i].Workout;
                        int dIdx = Math.Clamp((w.Date.Date - weekStartDay).Days, 0, 6);
                        int n = isSevenDayView ? dayCounts[dIdx] : weekCounts[GetWeekStart(w.Date)];
                        barList.Add(new ScottPlot.Bar {
                            Position = plottedDistancePoints[i].X,
                            Value = ys[i],
                            Size = ((isSevenDayView ? 0.82 : 0.80) / n) * 0.82,
                            FillColor = GetSportColor(w.Sport),
                            LineColor = pastelBorder,
                            LineWidth = 0.75f
                        });
                    }
                    plotDistance.Plot.Add.Bars(barList);

                    if(selectedMetric == "Distance (Miles)") {
                        var ds = WorkoutHelper.Load();
                        string sp = cmbSport.SelectedItem?.ToString() ?? "All Activities";

                        if(sp != "All Activities") {
                            string sl = sp.ToLowerInvariant();
                            double goalMi = sl.Contains("swim") ? ds.WeeklySwimGoal
                            : (sl.Contains("bik") || sl.Contains("cycl") || sl.Contains("ride")) ? ds.WeeklyBikeGoal
                            : sl.Contains("walk") ? ds.WeeklyWalkGoal
                            : sl.Contains("hik") ? ds.WeeklyHikeGoal
                            : (sl.Contains("run") || sl.Contains("trail")) ? ds.WeeklyMileageGoal
                            : 0;

                            if(goalMi > 0) {
                                double goalDisplay = isMetricUnits ? goalMi * MilesToKm : goalMi;
                                string unitLbl = isMetricUnits ? "km" : "mi";
                                string goalLbl = $"Weekly Goal ({goalDisplay:F1} {unitLbl})";
                                var hLine = plotDistance.Plot.Add.HorizontalLine(goalDisplay);
                                hLine.Color = ScottPlot.Color.FromHex("#D97706");
                                hLine.LineWidth = 1.8f;
                                hLine.LinePattern = ScottPlot.LinePattern.Dashed;
                                plotDistance.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                                    LabelText = goalLbl,
                                    LineColor = ScottPlot.Color.FromHex("#D97706"),
                                    LineWidth = 2f,
                                    LinePattern = ScottPlot.LinePattern.Dashed
                                });
                            }
                        }
                    }
                }
                else if(selectedStyle == "Line Graph" || selectedStyle == "Area Graph") {
                    var line = plotDistance.Plot.Add.ScatterLine(xs, ys);
                    line.Color = ScottPlot.Color.FromHex("#5B8FB9");
                    line.LineWidth = 2.2f;

                    if(selectedStyle == "Area Graph") {
                        var fill = plotDistance.Plot.Add.FillY(xs, ys, new double[xs.Length]);
                        fill.FillColor = ScottPlot.Color.FromHex("#5B8FB9").WithAlpha(0.35);
                    }

                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(xs[i], ys[i]);
                        point.Color = GetSportColor(plottedDistancePoints[i].Workout.Sport);
                        point.Size = 9;
                    }
                }
                else if(selectedStyle == "Scatter Plot") {
                    for(int i = 0; i < plottedDistancePoints.Count; i++) {
                        var point = plotDistance.Plot.Add.Marker(xs[i], ys[i]);
                        point.Color = GetSportColor(plottedDistancePoints[i].Workout.Sport);
                        point.Size = 11;
                    }
                }

                foreach(var grp in chrono.GroupBy(w => FormatShortSport(CleanSportLabel(w.Sport))).OrderBy(g => g.Key)) {
                    plotDistance.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = grp.Key,
                        FillColor = GetSportColor(grp.First().Sport)
                    });
                }
                plotDistance.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotDistance.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                plotDistance.Plot.Title($"Workout {selectedMetric} by Sport — {selectedStyle}");
                plotDistance.Plot.YLabel(selectedMetric);
            }

            plotDistance.Plot.Axes.AutoScale();
            plotDistance.Plot.Axes.SetLimitsX(-0.5, isSevenDayView ? 6.5 : Math.Max(0.5, allWeeks.Count - 0.5));
            double topY = plottedDistancePoints.Count > 0 ? Math.Max(1.0, plottedDistancePoints.Max(p => GetMetricValue(p.Workout, selectedMetric)) * 1.15) : 10.0;
            plotDistance.Plot.Axes.SetLimitsY(0, topY);
            FitWeeklyShadingHeight(plotDistance);
            // 2. Heart Rate Trend Chart
            plotHrPace.Plot.Clear();
            plottedHrPoints = plottedDistancePoints.Where(p => p.Workout.AvgHeartRate > 0).ToList();

            if(plottedHrPoints.Count > 0) {
                ConfigureWeeklyAxisAndShading(plotHrPace, allWeeks, isDarkMode, maxLabels: allWeeks.Count <= 30 ? 55 : 24, dateFormat: "MM/dd/yy", showEveryLabel: allWeeks.Count <= 30);
                var xs = plottedHrPoints.Select(p => p.X).ToArray();
                var hrs = plottedHrPoints.Select(p => (double)p.Workout.AvgHeartRate).ToArray();
                var hrLine = plotHrPace.Plot.Add.ScatterLine(xs, hrs);
                hrLine.Color = ScottPlot.Color.FromHex("#B0BEC5");
                hrLine.LineWidth = 1.6f;

                for(int i = 0; i < plottedHrPoints.Count; i++) {
                    var point = plotHrPace.Plot.Add.Marker(xs[i], hrs[i]);
                    point.Color = GetSportColor(plottedHrPoints[i].Workout.Sport);
                    point.Size = 9;
                }
                plotHrPace.Plot.Title("Average Heart Rate Trend by Sport");
                plotHrPace.Plot.YLabel("Heart Rate (bpm)");
            }

            plotHrPace.Plot.Axes.AutoScale();
            plotHrPace.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            FitWeeklyShadingHeight(plotHrPace);
            // 3. Sport Breakdown Donut Chart
            plotSportPie.Plot.Clear();
            plotSportPie.Plot.Legend.ManualItems.Clear();

            if(chrono.Count > 0) {
                var sportGroups = chrono
                .GroupBy(w => FormatShortSport(CleanSportLabel(w.Sport)))
                .Select(group => new {
                    Sport = group.Key,
                    RawSport = group.First().Sport,
                    Total = group.Sum(x => GetMetricValue(x, selectedMetric))
                })
                .Where(group => group.Total > 0)
                .OrderByDescending(group => group.Total)
                .ToList();
                double grandTotal = sportGroups.Sum(group => group.Total);

                if(grandTotal > 0) {
                    var slices = new PieSliceList();

                    foreach(var grp in sportGroups) {
                        double percentage = (grp.Total / grandTotal) * 100.0;
                        ScottPlot.Color sliceColor = GetSportColor(grp.RawSport);
                        string sliceText = percentage >= 5.0 ? $"{percentage:F1}%" : string.Empty;
                        slices.Add(new PieSlice {
                            Value = grp.Total,
                            FillColor = sliceColor,
                            Label = sliceText,
                            LabelFontColor = ScottPlot.Color.FromHex("#F8FAFC"),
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
            ResetBottomLegend(plotWeekly.Plot);

            if(allWeeks.Count > 0) {
                StringList activeSports = chrono.Select(w => w.Sport).Distinct().OrderBy(s => CleanSportLabel(s)).ToList();
                var stackedBars = new BarList();

                for(int weekIndex = 0; weekIndex < allWeeks.Count; weekIndex++) {
                    DateTime weekStart = allWeeks[weekIndex];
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
                                LineColor = pastelBorder,
                                LineWidth = 0.75f
                            });
                            cumulative += sumValue;
                        }
                    }
                }
                plotWeekly.Plot.Add.Bars(stackedBars);

                if(selectedMetric == "Distance (Miles)") {
                    var ds = WorkoutHelper.Load();
                    string sp = cmbSport.SelectedItem?.ToString() ?? "All Activities";
                    string sl = sp.ToLowerInvariant();
                    double goalMi = sp == "All Activities"
                    ? (ds.WeeklyMileageGoal + ds.WeeklyBikeGoal + ds.WeeklySwimGoal + ds.WeeklyWalkGoal + ds.WeeklyHikeGoal)
                    : sl.Contains("swim") ? ds.WeeklySwimGoal
                    : (sl.Contains("bik") || sl.Contains("cycl") || sl.Contains("ride")) ? ds.WeeklyBikeGoal
                    : sl.Contains("walk") ? ds.WeeklyWalkGoal
                    : sl.Contains("hik") ? ds.WeeklyHikeGoal
                    : (sl.Contains("run") || sl.Contains("trail")) ? ds.WeeklyMileageGoal
                    : 0;

                    if(goalMi > 0) {
                        double goalDisplay = isMetricUnits ? goalMi * MilesToKm : goalMi;
                        string unitLbl = isMetricUnits ? "km" : "mi";
                        string prefix = sp == "All Activities" ? "Combined Weekly Goal" : "Weekly Goal";
                        var hLine = plotWeekly.Plot.Add.HorizontalLine(goalDisplay);
                        hLine.Color = ScottPlot.Color.FromHex("#D97706");
                        hLine.LineWidth = 1.8f;
                        hLine.LinePattern = ScottPlot.LinePattern.Dashed;
                        plotWeekly.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                            LabelText = $"{prefix} ({goalDisplay:F1} {unitLbl})",
                            LineColor = ScottPlot.Color.FromHex("#D97706"),
                            LineWidth = 2f,
                            LinePattern = ScottPlot.LinePattern.Dashed
                        });
                    }
                }

                foreach(var grp in chrono.GroupBy(w => FormatShortSport(CleanSportLabel(w.Sport))).OrderBy(g => g.Key)) {
                    plotWeekly.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem {
                        LabelText = grp.Key,
                        FillColor = GetSportColor(grp.First().Sport)
                    });
                }
                plotWeekly.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotWeekly.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                ConfigureWeeklyAxisAndShading(plotWeekly, allWeeks, isDarkMode, maxLabels: allWeeks.Count <= 30 ? 55 : 24, dateFormat: "MM/dd/yy", showEveryLabel: allWeeks.Count <= 30);
                plotWeekly.Plot.Title($"Weekly Stacked {selectedMetric} (Week Starting)");
                plotWeekly.Plot.YLabel(selectedMetric);
            }

            plotWeekly.Plot.Axes.AutoScale();
            plotWeekly.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            plotWeekly.Plot.Axes.SetLimitsY(0, double.NaN);
            FitWeeklyShadingHeight(plotWeekly);
            RenderTimeBarChart(chrono, allWeeks, weekCounts, pastelBorder, (allWeeks.Count <= 30 ? 55 : 24), (allWeeks.Count <= 30));
            StylePlot(plotTimeChart, currentTheme, isDarkMode);
            StylePlot(plotDistance, currentTheme, isDarkMode);
            StylePlot(plotHrPace, currentTheme, isDarkMode);
            StylePlot(plotSportPie, currentTheme, isDarkMode);
            StylePlot(plotWeekly, currentTheme, isDarkMode);
            UpdateTrainingLoadChart();
        }

        /// <summary>
        /// Executes the UpdateTrainingLoadChart operation.
        /// </summary>
        private void UpdateTrainingLoadChart() {
            plotTrainingLoad.Plot.Clear();
            trainingLoadCrosshair = null;
            string selectedSource = cmbSource.SelectedItem?.ToString() ?? "All (Unique Entries Only)";
            string selectedSport = cmbSport.SelectedItem?.ToString() ?? "All Activities";
            string loadSource = selectedSource.StartsWith("All", StringComparison.OrdinalIgnoreCase) ? "All Sources" : selectedSource;
            var baseWorkouts = selectedSource == "All (Unique Entries Only)" ? MultiSourceDeduplicator.DeduplicateAllSources(allWorkouts) : allWorkouts;
            IEnumerable<WorkoutSummary> srcPool = selectedSource == "All (Unique Entries Only)" ? MultiSourceDeduplicator.DeduplicateAllSources(allWorkouts) : (selectedSource == "All (Raw / Unfiltered)" ? allWorkouts : allWorkouts.Where(w => string.Equals(w.Source, selectedSource, StringComparison.OrdinalIgnoreCase)));
            var historyForLoad = srcPool.Where(w => selectedSport == "All Activities" || string.Equals(w.Sport, selectedSport, StringComparison.OrdinalIgnoreCase)).ToList();
            currentTrainingLoadSeries = DashboardLogic.CalculateTrainingLoadSeries(historyForLoad, dtpStart.Value, dtpEnd.Value);

            if(currentTrainingLoadSeries.Count == 0) {
                trainingLoadBaseTitle = "Fitness, Fatigue & Form (CTL / ATL / TSB)";
                plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
                plotTrainingLoad.Refresh();
                return;
            }

            double[] xs = currentTrainingLoadSeries.Select(p => p.Date.ToOADate()).ToArray();
            double[] ctlYs = currentTrainingLoadSeries.Select(p => p.CtlFitness).ToArray();
            double[] atlYs = currentTrainingLoadSeries.Select(p => p.AtlFatigue).ToArray();
            double[] tsbYs = currentTrainingLoadSeries.Select(p => p.TsbForm).ToArray();
            PmcChartEnhancer.ApplyZonesAndRampAlert(plotTrainingLoad.Plot, currentTrainingLoadSeries.Select(p => (p.Date, p.CtlFitness, p.AtlFatigue, p.TsbForm)).ToList(), lblPmcRampStatus);
            PmcChartEnhancer.OverlayPainMarkers(plotTrainingLoad.Plot, PainInjuryDialogForm.LoadPainEntries().Where(p => p.Date >= currentTrainingLoadSeries.First().Date && p.Date <= currentTrainingLoadSeries.Last().Date), minimumSeverity: 3);
            var zeroLine = plotTrainingLoad.Plot.Add.HorizontalLine(0);
            zeroLine.Color = ScottPlot.Colors.Gray.WithAlpha(0.5);
            zeroLine.LinePattern = ScottPlot.LinePattern.Dashed;
            var ctlScatter = plotTrainingLoad.Plot.Add.Scatter(xs, ctlYs);
            ctlScatter.LegendText = "Fitness (CTL 42d)";
            ctlScatter.Color = ScottPlot.Color.FromHex("#5B8FB9");
            ctlScatter.LineWidth = 2.5f;
            ctlScatter.MarkerSize = 3;
            var atlScatter = plotTrainingLoad.Plot.Add.Scatter(xs, atlYs);
            atlScatter.LegendText = "Fatigue (ATL 7d)";
            atlScatter.Color = ScottPlot.Color.FromHex("#C06C78");
            atlScatter.LineWidth = 2.0f;
            atlScatter.MarkerSize = 3;
            var tsbScatter = plotTrainingLoad.Plot.Add.Scatter(xs, tsbYs);
            tsbScatter.LegendText = "Form (TSB = CTL - ATL)";
            tsbScatter.Color = ScottPlot.Color.FromHex("#6A997B");
            tsbScatter.LineWidth = 2.0f;
            tsbScatter.MarkerSize = 3;

            if(xs.Length == 0 || currentTrainingLoadSeries.Count == 0) {
                plotTrainingLoad.Plot.Title("Fitness & Form (CTL/ATL/TSB) — No workouts in active filter");
                StylePlot(plotTrainingLoad, currentTheme, isDarkMode);
                plotTrainingLoad.Refresh();
                return;
            }

            trainingLoadCrosshair = plotTrainingLoad.Plot.Add.Crosshair(xs[0], ctlYs[0]);
            trainingLoadCrosshair.IsVisible = false;
            trainingLoadCrosshair.LineColor = ScottPlot.Color.FromHex("#887BB0").WithAlpha(0.85);
            trainingLoadCrosshair.LinePattern = ScottPlot.LinePattern.Dotted;
            TrainingLoadPoint latest = currentTrainingLoadSeries.Last();
            string formStatus = latest.TsbForm >= 5 ? "Fresh / Race Ready"
            : latest.TsbForm >= -10 ? "Optimal Training"
            : latest.TsbForm >= -25 ? "Productive Overload"
            : "High Fatigue / Taper Needed";
            trainingLoadBaseTitle = $"Fitness: {latest.CtlFitness:F1}  |  Fatigue: {latest.AtlFatigue:F1}  |  Form: {latest.TsbForm:+0.0;-0.0;0.0} ({formStatus})";
            plotTrainingLoad.Plot.Axes.DateTimeTicksBottom();
            plotTrainingLoad.Plot.Title(trainingLoadBaseTitle);
            plotTrainingLoad.Plot.YLabel("Training Load (TSS / Day)");
            plotTrainingLoad.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);
            plotTrainingLoad.Plot.Axes.AutoScale();

            if(xs.Length > 0)
                plotTrainingLoad.Plot.Axes.SetLimitsX(xs[0], xs[^1]);

            plotTrainingLoad.Refresh();
        }

        /// <summary>
        /// Executes the PlotTrainingLoad_MouseMove operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void PlotTrainingLoad_MouseMove(object? sender, MouseEventArgs e) {
            if(currentTrainingLoadSeries.Count == 0 || trainingLoadCrosshair == null)
                return;

            Pixel mousePixel = new(e.X, e.Y);
            Coordinates coords = plotTrainingLoad.Plot.GetCoordinates(mousePixel);
            TrainingLoadPoint nearest = currentTrainingLoadSeries[0];
            double bestDist = double.MaxValue;

            foreach(TrainingLoadPoint pt in currentTrainingLoadSeries) {
                double dist = Math.Abs(pt.Date.ToOADate() - coords.X);

                if(dist < bestDist) {
                    bestDist = dist;
                    nearest = pt;
                }
            }

            trainingLoadCrosshair.Position = new Coordinates(nearest.Date.ToOADate(), nearest.CtlFitness);
            trainingLoadCrosshair.IsVisible = true;
            plotTrainingLoad.Plot.Title(
                $"{nearest.Date:MMM dd, yyyy}  |  Daily TSS: {nearest.DailyTss:F0}  |  Fitness: {nearest.CtlFitness:F1}  |  Fatigue: {nearest.AtlFatigue:F1}  |  Form: {nearest.TsbForm:+0.0;-0.0;0.0}");
            plotTrainingLoad.Refresh();
        }

        /// <summary>
        /// Displays workout duration details on hover in the Time Bar Chart.
        /// </summary>
        private void plotTimeChart_MouseMove(object? sender, MouseEventArgs e) {
            if(plottedDistancePoints.Count == 0)
                return;

            Coordinates coords = plotTimeChart.Plot.GetCoordinates(new Pixel(e.X, e.Y));
            var nearest = plottedDistancePoints.MinBy(p => Math.Abs(p.X - coords.X)).Workout;

            if(ReferenceEquals(nearest, lastHoveredTimeWorkout))
                return;

            lastHoveredTimeWorkout = nearest;
            plotTimeChart.Plot.Title($"{nearest.Date:MM/dd/yyyy} | {nearest.Sport} | Time: {nearest.FormattedDuration} ({nearest.Duration.TotalMinutes:F1} min)");
            plotTimeChart.Refresh();
        }

        /// <summary>
        /// Renders the Workout Duration (Minutes) by Sport bar chart.
        /// </summary>
        private void RenderTimeBarChart(WorkoutList chrono, DateList allWeeks, Dictionary<DateTime, int> weekCounts, ScottPlot.Color border, int maxLabels, bool showAll) {
            plotTimeChart.Plot.Clear();
            plotTimeChart.Plot.Legend.ManualItems.Clear();

            foreach(var p in plotTimeChart.Plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                plotTimeChart.Plot.Remove(p);

            if(chrono.Count > 0) {
                ConfigureWeeklyAxisAndShading(plotTimeChart, allWeeks, isDarkMode, maxLabels, "MM/dd/yy", showAll);
                var bars = new BarList();

                foreach(var pt in plottedDistancePoints) {
                    int n = weekCounts[pt.Workout.Date.Date.AddDays(-((7 + (pt.Workout.Date.DayOfWeek - DayOfWeek.Monday)) % 7))];
                    bars.Add(new ScottPlot.Bar { Position = pt.X, Value = Math.Round(pt.Workout.Duration.TotalMinutes, 1), Size = (0.80 / n) * 0.85, FillColor = GetSportColor(pt.Workout.Sport), LineColor = border, LineWidth = 0.75f });
                }
                plotTimeChart.Plot.Add.Bars(bars);

                foreach(var grp in chrono.GroupBy(w => w.Sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim()).OrderBy(g => g.Key))
                    plotTimeChart.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = grp.Key, FillColor = GetSportColor(grp.First().Sport) });
                plotTimeChart.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotTimeChart.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                plotTimeChart.Plot.Title("Workout Duration (Minutes) by Sport — Bar Chart");
                plotTimeChart.Plot.YLabel("Duration (Minutes)");
            }

            plotTimeChart.Plot.Axes.AutoScale();
            plotTimeChart.Plot.Axes.SetLimitsX(-0.5, Math.Max(0.5, allWeeks.Count - 0.5));
            plotTimeChart.Plot.Axes.SetLimitsY(0, double.NaN);
            FitWeeklyShadingHeight(plotTimeChart);
        }
    }
}

