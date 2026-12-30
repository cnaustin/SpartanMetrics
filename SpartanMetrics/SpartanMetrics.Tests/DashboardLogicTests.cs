// ============================================================================
// File:        DashboardLogicTests.cs
// Project:     SpartanMetrics.Tests
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Comprehensive xUnit tests for DashboardLogic covering all date
//              range presets, Garmin/Strava duplicate suppression, KPI metrics,
//              performance summary text formatting, unit conversions, sport and
//              heart-rate zone color mapping, CTL/ATL/TSB training load modeling,
//              and all 16 theme palettes.
// ============================================================================
using System;
using Xunit;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Validates all filtering, deduplication, date preset, summary formatting, training load,
    /// and color mapping logic in <see cref="DashboardLogic"/>.
    /// </summary>
    public class DashboardLogicTests {
        /// <summary>
        /// Verifies that <c>"All - No duplicates"</c> suppresses a Strava activity matching a Garmin activity
        /// within ±5 minutes and ±0.15 miles while retaining distinct Strava workouts.
        /// </summary>
        [Fact]
        public void FilterWorkouts_AllNoDuplicates_SuppressesMatchingStravaWorkout() {
            var baseDate = new DateTime(2026, 12, 20, 7, 30, 0);
            var workouts = new WorkoutList {
                new() { Source = "Garmin", GarminActivityId = "G1", Sport = "Running", Date = baseDate, DistanceMiles = 10.00 },
                new() { Source = "Strava", StravaActivityId = "S1", Sport = "Running", Date = baseDate.AddMinutes(3), DistanceMiles = 10.10 },
                new() { Source = "Strava", StravaActivityId = "S2", Sport = "Cycling", Date = baseDate.AddHours(4), DistanceMiles = 25.00 }
            };

            var filtered = DashboardLogic.FilterWorkouts(
                workouts,
                "All - No duplicates",
                "All Activities",
                baseDate.Date,
                baseDate.Date);

            Assert.Equal(2, filtered.Count);
            Assert.Contains(filtered, w => w.GarminActivityId == "G1");
            Assert.Contains(filtered, w => w.StravaActivityId == "S2");
            Assert.DoesNotContain(filtered, w => w.StravaActivityId == "S1");
        }

        /// <summary>
        /// Verifies that selecting a specific platform source and sport returns only matching records.
        /// </summary>
        [Fact]
        public void FilterWorkouts_SingleSourceAndSport_AppliesExactConstraints() {
            var day = new DateTime(2026, 12, 15, 9, 0, 0);
            var workouts = new WorkoutList {
                new() { Source = "Garmin", Sport = "Running", Date = day, DistanceMiles = 6.2 },
                new() { Source = "Garmin", Sport = "Swimming", Date = day, DistanceMiles = 1.5 },
                new() { Source = "Strava", Sport = "Running", Date = day, DistanceMiles = 6.2 }
            };

            var filtered = DashboardLogic.FilterWorkouts(workouts, "Garmin", "Running", day, day);

            WorkoutSummary match = Assert.Single(filtered);
            Assert.Equal("Garmin", match.Source);
            Assert.Equal("Running", match.Sport);
        }

        /// <summary>
        /// Verifies that every relative date preset (plus unknown fallback) resolves to the expected calendar bounds.
        /// </summary>
        [Theory]
        [InlineData("This Week", "2026-12-16", "2026-12-14", "2026-12-20")]
        [InlineData("Last Week", "2026-12-16", "2026-12-07", "2026-12-13")]
        [InlineData("This Month", "2026-12-16", "2026-12-01", "2026-12-31")]
        [InlineData("Last Month", "2026-03-10", "2026-02-01", "2026-02-28")]
        [InlineData("Last 7 Days", "2026-12-16", "2026-12-10", "2026-12-16")]
        [InlineData("Last 30 Days", "2026-12-16", "2026-11-17", "2026-12-16")]
        [InlineData("Last 60 Days", "2026-12-16", "2026-10-18", "2026-12-16")]
        [InlineData("This Year", "2026-12-16", "2026-01-01", "2026-12-31")]
        [InlineData("Last Year", "2026-12-16", "2025-01-01", "2025-12-31")]
        [InlineData("Last Two Years", "2026-12-16", "2024-12-16", "2026-12-16")]
        [InlineData("Last Five Years", "2026-12-16", "2021-12-16", "2026-12-16")]
        [InlineData("Last Ten Years", "2026-12-16", "2016-12-16", "2026-12-16")]
        [InlineData("Custom Unknown Preset", "2026-12-16", "2026-12-14", "2026-12-20")]
        public void CalculateDatePresetRange_AllRelativePresets_ReturnsExpectedBounds(
            string preset,
            string refDateStr,
            string expectedStartStr,
            string expectedEndStr) {
            DateTime refDate = DateTime.Parse(refDateStr);
            var (start, end) = DashboardLogic.CalculateDatePresetRange(
                preset,
                refDate,
                Array.Empty<WorkoutSummary>(),
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            Assert.Equal(DateTime.Parse(expectedStartStr), start);
            Assert.Equal(DateTime.Parse(expectedEndStr), end);
        }

        /// <summary>
        /// Verifies that the <c>"All Time"</c> preset spans the earliest and latest valid workout dates,
        /// and falls back to the current week when no valid workouts exist.
        /// </summary>
        [Fact]
        public void CalculateDatePresetRange_AllTime_UsesMinMaxOrFallsBackToCurrentWeek() {
            var workouts = new WorkoutList {
                new() { Date = new DateTime(2021, 4, 12, 8, 0, 0) },
                new() { Date = new DateTime(2026, 12, 21, 6, 0, 0) }
            };

            var (start, end) = DashboardLogic.CalculateDatePresetRange(
                "All Time",
                new DateTime(2026, 12, 21),
                workouts,
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            Assert.Equal(new DateTime(2021, 4, 12), start);
            Assert.Equal(new DateTime(2026, 12, 21), end);

            var (fallbackStart, fallbackEnd) = DashboardLogic.CalculateDatePresetRange(
                "All Time",
                new DateTime(2026, 12, 16),
                Array.Empty<WorkoutSummary>(),
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            Assert.Equal(new DateTime(2026, 12, 14), fallbackStart);
            Assert.Equal(new DateTime(2026, 12, 20), fallbackEnd);
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.MergeStravaWorkouts"/> skips existing Strava IDs
        /// and sorts the combined collection newest first.
        /// </summary>
        [Fact]
        public void MergeStravaWorkouts_SkipsExistingIdsAndSortsNewestFirst() {
            var existing = new WorkoutList {
                new() { Source = "Strava", StravaActivityId = "100", Date = new DateTime(2026, 12, 10) }
            };
            var incoming = new WorkoutList {
                new() { Source = "Strava", StravaActivityId = "100", Date = new DateTime(2026, 12, 10) },
                new() { Source = "Strava", StravaActivityId = "200", Date = new DateTime(2026, 12, 18) }
            };

            var (merged, addedCount) = DashboardLogic.MergeStravaWorkouts(existing, incoming);

            Assert.Equal(1, addedCount);
            Assert.Equal(2, merged.Count);
            Assert.Equal("200", merged[0].StravaActivityId);
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.CalculateKpiMetrics"/> sums totals accurately,
        /// excludes <c>AvgHeartRate == 0</c> sessions, and returns zeroed defaults when empty.
        /// </summary>
        [Fact]
        public void CalculateKpiMetrics_ComputesTotalsAndHandlesEmptyCollection() {
            DashboardKpiMetrics emptyKpis = DashboardLogic.CalculateKpiMetrics(Array.Empty<WorkoutSummary>());
            Assert.Equal(0, emptyKpis.WorkoutCount);
            Assert.Equal(0.0, emptyKpis.TotalMiles);

            var workouts = new WorkoutList {
                new() { DistanceMiles = 5.0, Duration = TimeSpan.FromMinutes(40), TotalAscentFeet = 300, AvgHeartRate = 150 },
                new() { DistanceMiles = 3.0, Duration = TimeSpan.FromMinutes(30), TotalAscentFeet = 100, AvgHeartRate = 0 },
                new() { DistanceMiles = 2.0, Duration = TimeSpan.FromMinutes(20), TotalAscentFeet = 50, AvgHeartRate = 170 }
            };

            DashboardKpiMetrics kpis = DashboardLogic.CalculateKpiMetrics(workouts);

            Assert.Equal(10.0, kpis.TotalMiles, 2);
            Assert.Equal(3, kpis.WorkoutCount);
            Assert.Equal(TimeSpan.FromMinutes(90), kpis.TotalMovingTime);
            Assert.Equal(450, kpis.TotalAscentFeet);
            Assert.Equal(160.0, kpis.AverageHeartRate, 1);
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.BuildPerformanceSummaryText"/> formats totals, longest effort,
        /// and per-sport breakdowns accurately, and returns a friendly message when no workouts match.
        /// </summary>
        [Fact]
        public void BuildPerformanceSummaryText_FormatsReportAndHandlesEmptyList() {
            Assert.Equal(
                "No workouts match the active filters.",
                DashboardLogic.BuildPerformanceSummaryText(Array.Empty<WorkoutSummary>()));

            var workouts = new WorkoutList {
                new() { Sport = "Running", Date = new DateTime(2026, 12, 20), DistanceMiles = 14.50, Duration = TimeSpan.FromMinutes(115), TotalAscentFeet = 650, AvgHeartRate = 156 },
                new() { Sport = "Strength Training", Date = new DateTime(2026, 12, 21), DistanceMiles = 0.00, Duration = TimeSpan.FromMinutes(45), TotalAscentFeet = 0, AvgHeartRate = 0 }
            };
            string report = DashboardLogic.BuildPerformanceSummaryText(workouts);
            Assert.Contains("SPARTANMETRICS PERFORMANCE SUMMARY", report);
            Assert.Contains("Workouts Matched   : 2", report);
            Assert.Contains("Total Distance     : 14.50 miles", report);
            Assert.Contains("Total Moving Time  : 2h 40m", report);
            Assert.Contains("Total Elevation    : 650 ft", report);
            Assert.Contains("Average Heart Rate : 156 bpm", report);
            Assert.Contains("Longest Effort     : 14.50 mi (Running on 2026-12-20)", report);
            Assert.Contains("Running", report);
            Assert.Contains("Strength Training", report);
            Assert.Contains("Avg HR: --", report);
        }

        ///
        /// Verifies that  yields ~100 TSS for 1 hour at threshold HR
        /// and falls back cleanly to sport-weighted duration when heart rate is missing.
        ///
        [Fact]
        public void EstimateWorkoutTss_ThresholdEffortAndFallback_ReturnsExpectedStress() {
            var thresholdRun = new WorkoutSummary {
                Sport = "Running",
                Duration = TimeSpan.FromHours(1),
                AvgHeartRate = 158
            };
            Assert.Equal(100.0, DashboardLogic.EstimateWorkoutTss(thresholdRun), 1);
            var noHrSwim = new WorkoutSummary {
                Sport = "Swimming",
                Duration = TimeSpan.FromHours(1.5),
                AvgHeartRate = 0
            };
            Assert.Equal(75.0, DashboardLogic.EstimateWorkoutTss(noHrSwim), 1);
            var noHrStrength = new WorkoutSummary {
                Sport = "Strength Training",
                Duration = TimeSpan.FromHours(1.0),
                AvgHeartRate = 0
            };
            Assert.Equal(35.0, DashboardLogic.EstimateWorkoutTss(noHrStrength), 1);
        }

        ///
        /// Verifies that  builds daily CTL, ATL, and TSB
        /// values where heavy training drives Form (TSB) negative and rest days recover Form back positive.
        ///
        [Fact]
        public void CalculateTrainingLoadSeries_HeavyWeekFollowedByTaper_TracksFatigueAndRecovery() {
            DateTime start = new DateTime(2026, 12, 1);
            var workouts = new WorkoutList();
            // Simulate 7 consecutive hard training days (~150 TSS/day)
            for(int i = 0; i < 7; i++) {
                workouts.Add(new WorkoutSummary {
                        Source = "Garmin",
                        Sport = "Running",
                        Date = start.AddDays(i).AddHours(7),
                        Duration = TimeSpan.FromMinutes(90),
                        AvgHeartRate = 158
                });
            }
            // Query 14 days (7 hard days + 7 rest/taper days)
            var series = DashboardLogic.CalculateTrainingLoadSeries(workouts, start, start.AddDays(13));
            Assert.Equal(14, series.Count);
            // End of hard week (Day 7): Acute Fatigue spikes above Fitness, so Form (TSB) is negative
            TrainingLoadPoint peakFatigueDay = series[6];
            Assert.True(peakFatigueDay.AtlFatigue > peakFatigueDay.CtlFitness);
            Assert.True(peakFatigueDay.TsbForm < 0);
            // After 7 rest days (Day 14): Fatigue decays faster than Fitness, improving Form
            TrainingLoadPoint taperedDay = series[13];
            Assert.True(taperedDay.AtlFatigue < peakFatigueDay.AtlFatigue);
            Assert.True(taperedDay.TsbForm > peakFatigueDay.TsbForm);
        }

        ///
        /// Verifies that  converts miles to kilometers and duration to minutes.
        ///
        [Theory]
        [InlineData(10.0, 60, "Distance (Miles)", 10.0)]
        [InlineData(10.0, 60, "Distance (Kilometers)", 16.09)]
        [InlineData(10.0, 75, "Duration (Minutes)", 75.0)]
        public void GetMetricValue_ConvertsUnitsAccurately(double miles, int minutes, string metric, double expected) {
            var workout = new WorkoutSummary { DistanceMiles = miles, Duration = TimeSpan.FromMinutes(minutes) };
            double actual = DashboardLogic.GetMetricValue(workout, metric);
            Assert.Equal(expected, actual, 2);
        }

        ///
        /// Verifies that  returns the expected distinct hex color
        /// across all supported sport keywords (including " V2" suffixes) and unknown fallback sports.
        ///
        [Theory]
        [InlineData("Swimming", "#1E88E5")]
        [InlineData("Cycling", "#FB8C00")]
        [InlineData("Running V2", "#2E7D32")]
        [InlineData("Walking", "#FDD835")]
        [InlineData("Strength Training", "#8E24AA")]
        [InlineData("Hiking", "#6D4C41")]
        [InlineData("Kayaking", "#00897B")]
        [InlineData("Backcountry Ski", "#00ACC1")]
        [InlineData("Surfing", "#0097A7")]
        [InlineData("Pickleball", "#C0CA33")]
        [InlineData("Triathlon", "#E53935")]
        [InlineData("Yoga", "#78909C")]
        public void GetSportColor_AllSportCategories_ReturnsAssignedColor(string sport, string expectedHex) {
            ScottPlot.Color actual = DashboardLogic.GetSportColor(sport);
            Assert.Equal(ScottPlot.Color.FromHex(expectedHex), actual);
        }

        ///
        /// Verifies that  maps every heart-rate threshold
        /// to its designated training zone color.
        ///
        [Fact]
        public void GetHeartRateZoneColor_AllZoneThresholds_ReturnsExpectedColors() {
            Assert.Equal(ScottPlot.Colors.SteelBlue, DashboardLogic.GetHeartRateZoneColor(0));
            Assert.Equal(ScottPlot.Colors.DodgerBlue, DashboardLogic.GetHeartRateZoneColor(120));
            Assert.Equal(ScottPlot.Colors.LimeGreen, DashboardLogic.GetHeartRateZoneColor(142));
            Assert.Equal(ScottPlot.Colors.Gold, DashboardLogic.GetHeartRateZoneColor(158));
            Assert.Equal(ScottPlot.Colors.DarkOrange, DashboardLogic.GetHeartRateZoneColor(170));
            Assert.Equal(ScottPlot.Colors.Crimson, DashboardLogic.GetHeartRateZoneColor(182));
        }

        ///
        /// Verifies that every  in both Light and Dark modes returns a complete .
        ///
        [Theory]
        [InlineData("Default", false)]
        [InlineData("Default", true)]
        [InlineData("MiamiDolphins", false)]
        [InlineData("MiamiDolphins", true)]
        [InlineData("ArizonaCardinals", false)]
        [InlineData("ArizonaCardinals", true)]
        [InlineData("NewEnglandPatriots", false)]
        [InlineData("NewEnglandPatriots", true)]
        [InlineData("AekAthens", false)]
        [InlineData("AekAthens", true)]
        [InlineData("Usa", false)]
        [InlineData("Usa", true)]
        [InlineData("Greece", false)]
        [InlineData("Greece", true)]
        [InlineData("Spartathlon", false)]
        [InlineData("Spartathlon", true)]
        public void ThemePalette_Get_ReturnsValidPaletteForAllThemesAndModes(string themeName, bool darkMode) {
            var theme = (AppTheme)Enum.Parse(typeof(AppTheme), themeName);
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Assert.False(string.IsNullOrWhiteSpace(palette.DisplayName));
            Assert.Equal(darkMode, palette.UseDarkTitleBar);
            Assert.StartsWith("#", palette.PlotFigureHex);
            Assert.StartsWith("#", palette.PlotDataHex);
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.CalculateRacePlan"/> computes countdown days,
        /// required mile/km paces, speed, and taper dates accurately.
        /// </summary>
        [Fact]
        public void CalculateRacePlan_MarathonAndUltra_ComputesPaceSpeedAndTaperWindow() {
            var marathon = new TargetRaceEntry {
                Name = "Phoenix Marathon",
                RaceDate = new DateTime(2027, 2, 14),
                DistanceMiles = 26.2,
                GoalDurationSeconds = 3.5 * 3600
            };

            RacePlanSummary plan = DashboardLogic.CalculateRacePlan(marathon, new DateTime(2026, 12, 21));

            Assert.Equal(55, plan.DaysRemaining);
            Assert.Equal(8.02, plan.RequiredPaceMinPerMile, 2);
            Assert.Equal(4.98, plan.RequiredPaceMinPerKm, 2);
            Assert.Equal(7.49, plan.RequiredSpeedMph, 2);
            Assert.Equal(new DateTime(2027, 1, 31), plan.RecommendedTaperStart);

            var spartathlon = new TargetRaceEntry {
                Name = "Spartathlon",
                RaceDate = new DateTime(2027, 9, 25),
                DistanceMiles = 152.86,
                GoalDurationSeconds = 34 * 3600
            };
            RacePlanSummary ultraPlan = DashboardLogic.CalculateRacePlan(spartathlon, new DateTime(2027, 9, 1));
            Assert.Equal(new DateTime(2027, 9, 4), ultraPlan.RecommendedTaperStart);
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.FormatPaceMinutes"/> formats decimal minutes as <c>mm:ss</c>.
        /// </summary>
        [Theory]
        [InlineData(8.5, "8:30")]
        [InlineData(7.0, "7:00")]
        [InlineData(0.0, "--:--")]
        public void FormatPaceMinutes_ValidAndZeroInputs_ReturnsExpectedString(double pace, string expected) {
            Assert.Equal(expected, DashboardLogic.FormatPaceMinutes(pace));
        }

        /// <summary>
        /// Verifies that <see cref="DashboardLogic.CalculateMileageGoalProgress"/> sums deduplicated weekly
        /// and annual mileage and computes accurate completion percentages.
        /// </summary>
        [Fact]
        public void CalculateMileageGoalProgress_DeduplicatesAndComputesPercentages() {
            DateTime wed = new DateTime(2026, 12, 16, 7, 0, 0);
            var workouts = new WorkoutList {
                new() { Source = "Garmin", Sport = "Running", Date = wed, DistanceMiles = 10.0 },
                new() { Source = "Strava", Sport = "Running", Date = wed.AddMinutes(2), DistanceMiles = 10.05 },
                new() { Source = "Garmin", Sport = "Running", Date = new DateTime(2026, 6, 10, 7, 0, 0), DistanceMiles = 290.0 }
            };

            MileageGoalProgress progress = DashboardLogic.CalculateMileageGoalProgress(workouts, 40.0, 1000.0, wed);

            Assert.Equal(10.0, progress.CurrentWeekMiles, 2);
            Assert.Equal(25.0, progress.WeeklyPercent, 1);
            Assert.Equal(300.0, progress.CurrentYearMiles, 2);
            Assert.Equal(30.0, progress.AnnualPercent, 1);
        }
    }
}
