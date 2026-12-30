// ============================================================================
// File:        DashboardLogic.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Pure, UI-independent business logic extracted from MainForm.cs
//              for date preset resolution, duplicate-aware workout filtering,
//              Strava List<WorkoutSummary> merging, KPI aggregation, summary report formatting,
//              chart metric/color calculations, and CTL/ATL/TSB training load
//              modeling.
// ============================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TrainingLoadList = System.Collections.Generic.List<SpartanMetrics.TrainingLoadPoint>;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;
using WorkoutReadOnlyList = System.Collections.Generic.IReadOnlyCollection<SpartanMetrics.WorkoutSummary>;
using WorkoutEnumerable = System.Collections.Generic.IEnumerable<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Holds aggregated KPI metrics displayed in the top dashboard summary cards.
    /// </summary>
    internal sealed class DashboardKpiMetrics {

        /// <summary>
        /// Gets the cumulative workout distance in miles across all matched sessions.
        /// </summary>
        public double TotalMiles {
            get; init;
        }

        /// <summary>
        /// Gets the total number of matched workout sessions.
        /// </summary>
        public int WorkoutCount {
            get; init;
        }

        /// <summary>
        /// Gets the cumulative active moving duration across all matched sessions.
        /// </summary>
        public TimeSpan TotalMovingTime {
            get; init;
        }

        /// <summary>
        /// Gets the cumulative elevation gain in feet across all matched sessions.
        /// </summary>
        public int TotalAscentFeet {
            get; init;
        }

        /// <summary>
        /// Gets the mean heart rate in beats per minute across sessions with recorded heart-rate data.
        /// </summary>
        public double AverageHeartRate {
            get; init;
        }
    }

    /// <summary>
    /// Represents a single calendar day's training stress and cumulative Fitness (CTL),
    /// Fatigue (ATL), and Form (TSB) metrics.
    /// </summary>
    internal sealed class TrainingLoadPoint {

        /// <summary>
        /// Gets the calendar date represented by this data point.
        /// </summary>
        public DateTime Date {
            get; init;
        }

        /// <summary>
        /// Gets the total Training Stress Score (TSS) accumulated on this date.
        /// </summary>
        public double DailyTss {
            get; init;
        }

        /// <summary>
        /// Gets the 42-day exponentially weighted Chronic Training Load (Fitness).
        /// </summary>
        public double CtlFitness {
            get; init;
        }

        /// <summary>
        /// Gets the 7-day exponentially weighted Acute Training Load (Fatigue).
        /// </summary>
        public double AtlFatigue {
            get; init;
        }

        /// <summary>
        /// Gets the Training Stress Balance (Form = CTL - ATL).
        /// </summary>
        public double TsbForm {
            get; init;
        }
    }

    /// <summary>
    /// Holds computed pace, speed, countdown, and taper guidance for a target race.
    /// </summary>
    internal sealed class RacePlanSummary {

        /// <summary>
        /// Gets the race display name.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Gets the race discipline (for example, <c>"Running"</c>, <c>"Triathlon"</c>, <c>"Cycling"</c>, or <c>"Swimming"</c>).
        /// </summary>
        public string Sport { get; init; } = "Running";

        /// <summary>
        /// Gets the scheduled race date.
        /// </summary>
        public DateTime RaceDate {
            get; init;
        }

        /// <summary>
        /// Gets the whole number of calendar days remaining until race day (0 on race day, negative if past).
        /// </summary>
        public int DaysRemaining {
            get; init;
        }

        /// <summary>
        /// Gets the race distance in miles.
        /// </summary>
        public double DistanceMiles {
            get; init;
        }

        /// <summary>
        /// Gets the target finish duration.
        /// </summary>
        public TimeSpan GoalDuration {
            get; init;
        }

        /// <summary>
        /// Gets the required average pace in minutes per mile.
        /// </summary>
        public double RequiredPaceMinPerMile {
            get; init;
        }

        /// <summary>
        /// Gets the required average pace in minutes per kilometer.
        /// </summary>
        public double RequiredPaceMinPerKm {
            get; init;
        }

        /// <summary>
        /// Gets the required average swimming pace in minutes per 100 yards.
        /// </summary>
        public double RequiredPacePer100Yards {
            get; init;
        }

        /// <summary>
        /// Gets the required average speed in miles per hour.
        /// </summary>
        public double RequiredSpeedMph {
            get; init;
        }

        /// <summary>
        /// Gets the recommended taper start date based on race discipline and distance.
        /// </summary>
        public DateTime RecommendedTaperStart {
            get; init;
        }
    }

    /// <summary>
    /// Holds current weekly and annual mileage progress against configured athlete goals.
    /// </summary>
    internal sealed class MileageGoalProgress {

        /// <summary>
        /// Gets actual deduplicated miles logged in the current Monday–Sunday week.
        /// </summary>
        public double CurrentWeekMiles {
            get; init;
        }

        /// <summary>
        /// Gets the target weekly mileage goal in miles.
        /// </summary>
        public double WeeklyGoalMiles {
            get; init;
        }

        /// <summary>
        /// Gets weekly goal completion percentage (0–100+, or 0 when no weekly goal is set).
        /// </summary>
        public double WeeklyPercent {
            get; init;
        }

        /// <summary>
        /// Gets actual deduplicated miles logged in the current calendar year.
        /// </summary>
        public double CurrentYearMiles {
            get; init;
        }

        /// <summary>
        /// Gets the target annual mileage goal in miles.
        /// </summary>
        public double AnnualGoalMiles {
            get; init;
        }

        /// <summary>
        /// Gets annual goal completion percentage (0–100+, or 0 when no annual goal is set).
        /// </summary>
        public double AnnualPercent {
            get; init;
        }
    }

    /// <summary>
    /// Provides pure, unit-testable helper methods extracted from <see cref="MainForm"/>.
    /// </summary>
    internal static class DashboardLogic {

        /// <summary>
        /// Resolves the inclusive start and end calendar dates for a named date range preset
        /// relative to &lt;paramref name="referenceDate"/>.
        /// </summary>
        /// <param name="preset">The selected date preset label (for example, "This Week" or "All Time").</param>
        /// <param name="referenceDate">The anchor date used to compute relative ranges.</param>
        /// <param name="allWorkouts">All loaded workouts, inspected when resolving "All Time" bounds.</param>
        /// <param name="minPickerDate">The minimum date supported by the UI DateTimePicker.</param>
        /// <param name="maxPickerDate">The maximum date supported by the UI DateTimePicker.</param>
        /// <returns>A tuple containing the inclusive Start and End dates for the requested preset.</returns>
        public static (DateTime Start, DateTime End) CalculateDatePresetRange(
            string preset,
            DateTime referenceDate,
            IEnumerable<WorkoutSummary> allWorkouts,
            DateTime minPickerDate,
            DateTime maxPickerDate) {
            // Normalize to midnight and compute Monday of the reference week
            DateTime today = referenceDate.Date;
            int daysSinceMonday = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime currentWeekMonday = today.AddDays(-daysSinceMonday);

            switch(preset) {
                case "Last Week":
                    DateTime lastWeekMonday = currentWeekMonday.AddDays(-7);
                    return (lastWeekMonday, lastWeekMonday.AddDays(6));
                case "This Month":
                    return (new DateTime(today.Year, today.Month, 1),
                        new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month)));
                case "Last Month":
                    DateTime firstOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                    return (firstOfLastMonth,
                        new DateTime(firstOfLastMonth.Year, firstOfLastMonth.Month, DateTime.DaysInMonth(firstOfLastMonth.Year, firstOfLastMonth.Month)));
                case "Last 7 Days":
                    return (today.AddDays(-6), today);
                case "Last 30 Days":
                    return (today.AddDays(-29), today);
                case "Last 60 Days":
                    return (today.AddDays(-59), today);
                case "This Year":
                    return (new DateTime(today.Year, 1, 1), new DateTime(today.Year, 12, 31));
                case "Last Year":
                    int lastYear = today.Year - 1;
                    return (new DateTime(lastYear, 1, 1), new DateTime(lastYear, 12, 31));
                case "Last Two Years":
                    return (today.AddYears(-2), today);
                case "Last Five Years":
                    return (today.AddYears(-5), today);
                case "Last Ten Years":
                    return (today.AddYears(-10), today);
                case "All Time":
                    // Bound All Time to valid dates within the DateTimePicker limits
                    var validDates = allWorkouts
                    .Where(w => w.Date > minPickerDate && w.Date <= maxPickerDate)
                    .Select(w => w.Date.Date)
                    .ToList();

                    if(validDates.Count > 0)
                        return (validDates.Min(), validDates.Max());

                    return (currentWeekMonday, currentWeekMonday.AddDays(6));
                case "This Week":
                default:
                    return (currentWeekMonday, currentWeekMonday.AddDays(6));
            }
        }

        /// <summary>
        /// Filters workouts by platform source (suppressing Strava duplicates within 5 minutes and 0.15 miles
        /// of a Garmin session when "All - No duplicates" is active), sport category, and inclusive date bounds.
        /// </summary>
        /// <param name="allWorkouts">The complete collection of loaded Garmin and Strava workouts.</param>
        /// <param name="selectedSource">The selected source filter.</param>
        /// <param name="selectedSport">The selected sport filter, or "All Activities" for all sports.</param>
        /// <param name="startDate">The inclusive start date of the filter window.</param>
        /// <param name="endDate">The inclusive end date of the filter window.</param>
        /// <returns>A filtered <see cref="WorkoutList"/> matching all active criteria.</returns>
        public static WorkoutList FilterWorkouts(
            IEnumerable<WorkoutSummary> allWorkouts,
            string selectedSource,
            string selectedSport,
            DateTime startDate,
            DateTime endDate) {
            // Expand endDate to the final tick of the day so same-day timestamps match inclusively
            DateTime startInclusive = startDate.Date;
            DateTime endInclusive = endDate.Date.AddDays(1).AddTicks(-1);
            IEnumerable<WorkoutSummary> sourceFiltered;

            if(selectedSource == "All - No duplicates") {
                // Keep all Garmin records and append only Strava sessions without a matching Garmin timestamp/distance
                var garminWorkouts = allWorkouts.Where(w => w.Source == "Garmin").ToList();
                var uniqueStravaWorkouts = allWorkouts.Where(w =>
                    w.Source == "Strava" &&
                    !garminWorkouts.Any(g =>
                        Math.Abs((g.Date - w.Date).TotalMinutes) <= 5.0 &&
                        Math.Abs(g.DistanceMiles - w.DistanceMiles) <= 0.15));

                sourceFiltered = garminWorkouts
                .Concat(uniqueStravaWorkouts)
                .OrderByDescending(w => w.Date);
            }

            sourceFiltered = allWorkouts.Where(w => w.Source == selectedSource);

            // Apply sport category and date range constraints
            return sourceFiltered
            .Where(w => (selectedSport == "All Activities" || w.Sport == selectedSport)
                && w.Date >= startInclusive
                && w.Date <= endInclusive)
            .ToList();
        }

        /// <summary>
        /// Merges incoming Strava workouts into an existing workout collection, skipping any
        /// <see cref="WorkoutSummary.StravaActivityId"/> already present and sorting newest first.
        /// </summary>
        /// <param name="existingWorkouts">Existing workout collection to merge into.</param>
        /// <param name="incomingStrava">Newly synced or imported Strava workouts to merge.</param>
        /// <returns>A tuple containing the sorted merged <see cref="WorkoutList"/> and the count of newly added records.</returns>
        public static (WorkoutList MergedList, int AddedCount) MergeStravaWorkouts(
            WorkoutEnumerable existingWorkouts,
            WorkoutEnumerable incomingStrava) {
            var merged = existingWorkouts.ToList();
            int addedCount = 0;
            // Append only Strava activities whose IDs are not already in memory
            foreach(WorkoutSummary item in incomingStrava) {
                if(merged.Any(w => w.Source == "Strava" && w.StravaActivityId == item.StravaActivityId))
                    continue;
                merged.Add(item);
                addedCount++;
            }

            return (merged.OrderByDescending(w => w.Date).ToList(), addedCount);
        }

        /// <summary>
        /// Computes aggregate KPI card totals and averages from a filtered workout collection,
        /// excluding zero-heart-rate sessions from the average heart-rate calculation.
        /// The filtered collection of workouts to aggregate.
        /// A populated  instance.
        /// </summary>
        public static DashboardKpiMetrics CalculateKpiMetrics(WorkoutReadOnlyList workouts) {
            if(workouts.Count == 0)
                return new DashboardKpiMetrics();
            // Sum distance, moving time, and ascent across all matched workouts
            double totalMiles = workouts.Sum(w => w.DistanceMiles);
            TimeSpan totalTime = TimeSpan.FromSeconds(workouts.Sum(w => w.Duration.TotalSeconds));
            int totalAscent = workouts.Sum(w => w.TotalAscentFeet);
            // Exclude sessions with missing (0 bpm) heart-rate readings from the average
            double avgHr = workouts
            .Where(w => w.AvgHeartRate > 0)
            .Select(w => (double)w.AvgHeartRate)
            .DefaultIfEmpty(0)
            .Average();
            return new DashboardKpiMetrics {
                TotalMiles = totalMiles,
                WorkoutCount = workouts.Count,
                TotalMovingTime = totalTime,
                TotalAscentFeet = totalAscent,
                AverageHeartRate = avgHr
            };
        }

        /// <summary>
        /// Builds the formatted multi-line performance report displayed in the Training Load and Summary tab.
        /// The filtered collection of workouts to summarize.
        /// A formatted summary report string, or a placeholder message when  is empty.
        /// </summary>
        public static string BuildPerformanceSummaryText(WorkoutReadOnlyList workouts) {
            if(workouts.Count == 0)
                return "No workouts match the active filters.";

            DashboardKpiMetrics kpis = CalculateKpiMetrics(workouts);
            WorkoutSummary longest = workouts.OrderByDescending(w => w.DistanceMiles).First();
            var builder = new StringBuilder();
            // Format overall performance header block
            builder.AppendLine("============================================================");
            builder.AppendLine("             SPARTANMETRICS PERFORMANCE SUMMARY             ");
            builder.AppendLine("============================================================");
            builder.AppendLine($"  Workouts Matched   : {kpis.WorkoutCount}");
            builder.AppendLine($"  Total Distance     : {kpis.TotalMiles:F2} miles");
            builder.AppendLine($"  Total Moving Time  : {(int)kpis.TotalMovingTime.TotalHours}h {kpis.TotalMovingTime.Minutes}m");
            builder.AppendLine($"  Total Elevation    : {kpis.TotalAscentFeet:N0} ft");
            builder.AppendLine($"  Average Heart Rate : {(kpis.AverageHeartRate > 0 ? $"{kpis.AverageHeartRate:F0} bpm" : "--")}");
            builder.AppendLine($"  Longest Effort     : {longest.DistanceMiles:F2} mi ({longest.Sport} on {longest.Date:yyyy-MM-dd})");
            builder.AppendLine("============================================================");
            builder.AppendLine("\nBREAKDOWN BY SPORT:");
            // Append per-sport session count, distance, and non-zero average heart rate
            foreach(var grp in workouts.GroupBy(w => w.Sport)) {
                double sportAvgHr = grp.Where(x => x.AvgHeartRate > 0).Select(x => (double)x.AvgHeartRate).DefaultIfEmpty(0).Average();
                string hrLabel = sportAvgHr > 0 ? $"{sportAvgHr:F0} bpm" : "--";
                builder.AppendLine($"  - {grp.Key,-18} | {grp.Count(),3} sessions | {grp.Sum(x => x.DistanceMiles),7:F2} mi | Avg HR: {hrLabel}");
            }

            return builder.ToString();
        }

        /// <summary>
        /// Estimates a single workout's Training Stress Score (TSS) using heart-rate reserve TRIMP
        /// when heart-rate data is available, or sport-weighted duration when heart rate is absent.
        /// The workout session to score.
        /// Athlete resting heart rate in bpm (default 52).
        /// Athlete lactate threshold heart rate in bpm (default 158).
        /// Athlete maximum heart rate in bpm (default 178).
        /// The estimated Training Stress Score (TSS) for the session.
        /// </summary>
        public static double EstimateWorkoutTss(
            WorkoutSummary workout,
            int restingHr = 52,
            int thresholdHr = 158,
            int maxHr = 178) {
            double hours = workout.Duration.TotalHours;

            if(hours <= 0)
                return 0.0;
            // Compute Banister TRIMP-based hrTSS when heart-rate data is recorded
            if(workout.AvgHeartRate > 0 && maxHr > restingHr && thresholdHr > restingHr) {
                double hrr = Math.Clamp((double)(workout.AvgHeartRate - restingHr) / (maxHr - restingHr), 0.0, 1.25);
                double thresholdHrr = (double)(thresholdHr - restingHr) / (maxHr - restingHr);
                // Normalize so 1 hour sustained at lactate threshold heart rate equals 100 TSS
                double sessionTrimp = hours * 60.0 * hrr * 0.64 * Math.Exp(1.92 * hrr);
                double thresholdHourTrimp = 60.0 * thresholdHrr * 0.64 * Math.Exp(1.92 * thresholdHrr);
                return Math.Round((sessionTrimp / thresholdHourTrimp) * 100.0, 1);
            }

            // Fall back to duration-based stress when no heart-rate monitor reading exists
            string lower = workout.Sport.ToLowerInvariant();
            double tssPerHour = lower.Contains("strength") || lower.Contains("walk") || lower.Contains("yoga") ? 35.0 : 50.0;
            return Math.Round(hours * tssPerHour, 1);
        }

        /// <summary>
        /// Computes daily Fitness (CTL, 42-day EWMA), Fatigue (ATL, 7-day EWMA), and Form (TSB = CTL - ATL)
        /// across the requested date window, warming up the exponential averages over the prior 60 days.
        /// All workouts matching the active source and sport filters (unbounded by date).
        /// The first visible date on the chart.
        /// The final visible date on the chart.
        /// An ordered daily List of WorkoutSummary of  values from  to .
        /// </summary>
        public static TrainingLoadList CalculateTrainingLoadSeries(
            WorkoutEnumerable sourceWorkouts,
            DateTime startDate,
            DateTime endDate) {
            DateTime visibleStart = startDate.Date;
            DateTime visibleEnd = endDate.Date;

            if(visibleEnd < visibleStart)
                visibleEnd = visibleStart;
            // Warm up CTL (42d) and ATL (7d) for 60 days prior to visibleStart so Day 1 is accurate
            DateTime warmupStart = visibleStart.AddDays(-60);
            // Aggregate total daily TSS by calendar date across the warmup and visible window
            var dailyTssLookup = sourceWorkouts
            .Where(w => w.Date.Date >= warmupStart && w.Date.Date <= visibleEnd)
            .GroupBy(w => w.Date.Date)
            .ToDictionary(g => g.Key, g => g.Sum(w => EstimateWorkoutTss(w)));
            double ctl = 0.0;
            double atl = 0.0;
            const double CtlDecay = 1.0 / 42.0;
            const double AtlDecay = 1.0 / 7.0;
            var visiblePoints = new TrainingLoadList();
            // Step day-by-day (including rest days with 0 TSS) to decay fatigue and fitness accurately
            for(DateTime day = warmupStart; day <= visibleEnd; day = day.AddDays(1)) {
                double tss = dailyTssLookup.TryGetValue(day, out double val) ? val : 0.0;
                ctl += (tss - ctl) * CtlDecay;
                atl += (tss - atl) * AtlDecay;

                if(day >= visibleStart) {
                    visiblePoints.Add(new TrainingLoadPoint {
                        Date = day,
                        DailyTss = Math.Round(tss, 1),
                        CtlFitness = Math.Round(ctl, 1),
                        AtlFatigue = Math.Round(atl, 1),
                        TsbForm = Math.Round(ctl - atl, 1)
                    });
                }
            }

            return visiblePoints;
        }

        /// <summary>
        /// Extracts and converts a workout's distance or duration into the requested chart unit.
        /// The  to read.
        /// The selected chart metric label.
        /// The converted numeric value ready for plotting.
        /// </summary>
        public static double GetMetricValue(WorkoutSummary workout, string metric) {
            const double MilesToKm = 1.609344;
            return metric switch {
                "Distance (Kilometers)" => Math.Round(workout.DistanceMiles * MilesToKm, 2),
                "Duration (Minutes)" => Math.Round(workout.Duration.TotalMinutes, 1),
                _ => workout.DistanceMiles
            };
        }

        /// <summary>
        /// Returns a distinct, high-contrast  assigned to the specified sport category.
        /// The normalized sport category name.
        /// A  representing that sport across charts and legends.
        /// </summary>
        public static ScottPlot.Color GetSportColor(string sport) {
            string lower = sport.Replace(" V2", "", StringComparison.OrdinalIgnoreCase).Trim().ToLowerInvariant();

            if(lower.Contains("swim"))
                return ScottPlot.Color.FromHex("#1E88E5");

            if(lower.Contains("cycl") || lower.Contains("ride") || lower.Contains("bik"))
                return ScottPlot.Color.FromHex("#FB8C00");

            if(lower.Contains("run"))
                return ScottPlot.Color.FromHex("#2E7D32");

            if(lower.Contains("walk"))
                return ScottPlot.Color.FromHex("#FDD835");

            if(lower.Contains("strength") || lower.Contains("weight"))
                return ScottPlot.Color.FromHex("#8E24AA");

            if(lower.Contains("hik"))
                return ScottPlot.Color.FromHex("#6D4C41");

            if(lower.Contains("kayak") || lower.Contains("row") || lower.Contains("paddl"))
                return ScottPlot.Color.FromHex("#00897B");

            if(lower.Contains("ski") || lower.Contains("snowboard"))
                return ScottPlot.Color.FromHex("#00ACC1");

            if(lower.Contains("surf"))
                return ScottPlot.Color.FromHex("#0097A7");

            if(lower.Contains("tennis") || lower.Contains("pickle") || lower.Contains("racquet"))
                return ScottPlot.Color.FromHex("#C0CA33");

            if(lower.Contains("multi") || lower.Contains("tri"))
                return ScottPlot.Color.FromHex("#E53935");

            return ScottPlot.Color.FromHex("#78909C");
        }

        /// <summary>
        /// Maps an instantaneous heart rate in beats per minute to its corresponding training zone color.
        /// The instantaneous heart rate in bpm.
        /// A  corresponding to the heart-rate intensity zone.
        /// </summary>
        public static ScottPlot.Color GetHeartRateZoneColor(int heartRate) {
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

        /// <summary>
        /// Computes countdown days, required pace/speed across running, cycling, swimming, and triathlon,
        /// and recommended taper start date for a target race.
        /// </summary>
        /// <param name="race">The target race configuration.</param>
        /// <param name="referenceDate">The anchor date (typically <see cref="DateTime.Today"/>).</param>
        /// <returns>A populated <see cref="RacePlanSummary"/>.</returns>
        public static RacePlanSummary CalculateRacePlan(TargetRaceEntry race, DateTime referenceDate) {
            DateTime today = referenceDate.Date;
            DateTime raceDay = race.RaceDate.Date;
            int daysRemaining = (raceDay - today).Days;

            TimeSpan goalDuration = TimeSpan.FromSeconds(Math.Max(0, race.GoalDurationSeconds));
            double miles = Math.Max(0, race.DistanceMiles);
            double km = miles * 1.609344;
            double yards = miles * 1760.0;

            double paceMinPerMile = (miles > 0 && goalDuration.TotalMinutes > 0) ? goalDuration.TotalMinutes / miles : 0.0;
            double paceMinPerKm = (km > 0 && goalDuration.TotalMinutes > 0) ? goalDuration.TotalMinutes / km : 0.0;
            double pacePer100Yd = (yards > 0 && goalDuration.TotalMinutes > 0) ? goalDuration.TotalMinutes / (yards / 100.0) : 0.0;
            double speedMph = (miles > 0 && goalDuration.TotalHours > 0) ? miles / goalDuration.TotalHours : 0.0;

            string sport = string.IsNullOrWhiteSpace(race.Sport) ? "Running" : race.Sport;
            bool isTriOrCycle = sport.Equals("Triathlon", StringComparison.OrdinalIgnoreCase) ||
            sport.Equals("Cycling", StringComparison.OrdinalIgnoreCase);

            // Scale taper window to discipline and distance (21d for long-course tri/ultras, 14d for marathon/Olympic, 10d for half/sprint, 7d short)
            int taperDays = isTriOrCycle
            ? (miles >= 70.0 ? 21 : miles >= 30.0 ? 14 : 10)
            : (miles >= 31.0 ? 21 : miles >= 26.0 ? 14 : miles >= 13.0 ? 10 : 7);

            return new RacePlanSummary {
                Name = race.Name,
                Sport = sport,
                RaceDate = raceDay,
                DaysRemaining = daysRemaining,
                DistanceMiles = Math.Round(miles, 2),
                GoalDuration = goalDuration,
                RequiredPaceMinPerMile = Math.Round(paceMinPerMile, 2),
                RequiredPaceMinPerKm = Math.Round(paceMinPerKm, 2),
                RequiredPacePer100Yards = Math.Round(pacePer100Yd, 2),
                RequiredSpeedMph = Math.Round(speedMph, 2),
                RecommendedTaperStart = raceDay.AddDays(-taperDays)
            };
        }

        /// <summary>
        /// Formats a decimal minutes-per-unit pace (for example, <c>8.5</c>) as <c>mm:ss</c> (for example, <c>"8:30"</c>).
        /// </summary>
        /// <param name="minutesPerUnit">Pace in decimal minutes per mile or kilometer.</param>
        /// <returns>A formatted <c>mm:ss</c> string, or <c>"--:--"</c> when pace is non-positive.</returns>
        public static string FormatPaceMinutes(double minutesPerUnit) {
            if(minutesPerUnit <= 0 || double.IsNaN(minutesPerUnit) || double.IsInfinity(minutesPerUnit))
                return "--:--";

            int totalSeconds = (int)Math.Round(minutesPerUnit * 60.0);
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            return $"{mins}:{secs:D2}";
        }

        /// <summary>
        /// Computes deduplicated current-week (Monday–Sunday) and year-to-date mileage progress
        /// against the athlete's configured weekly and annual goals across all workout sources.
        /// </summary>
        /// <param name="allWorkouts">The complete collection of loaded workouts across all sources.</param>
        /// <param name="weeklyGoalMiles">Target weekly distance in miles.</param>
        /// <param name="annualGoalMiles">Target annual distance in miles.</param>
        /// <param name="referenceDate">The anchor date (typically <see cref="DateTime.Today"/>).</param>
        /// <returns>A populated <see cref="MileageGoalProgress"/> summary.</returns>
        public static MileageGoalProgress CalculateMileageGoalProgress(
            WorkoutEnumerable allWorkouts,
            double weeklyGoalMiles,
            double annualGoalMiles,
            DateTime referenceDate) {
            if(allWorkouts == null)
                return new MileageGoalProgress {
                    CurrentWeekMiles = 0.0,
                    WeeklyGoalMiles = weeklyGoalMiles,
                    WeeklyPercent = 0.0,
                    CurrentYearMiles = 0.0,
                    AnnualGoalMiles = annualGoalMiles,
                    AnnualPercent = 0.0
                };

            var (weekStart, weekEnd) = CalculateDatePresetRange(
                "This Week",
                referenceDate,
                Array.Empty<WorkoutSummary>(),
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            var (yearStart, yearEnd) = CalculateDatePresetRange(
                "This Year",
                referenceDate,
                Array.Empty<WorkoutSummary>(),
                new DateTime(1990, 1, 1),
                new DateTime(2099, 12, 31));

            DateTime weekStartInclusive = weekStart.Date;
            DateTime weekEndInclusive = weekEnd.Date.AddDays(1).AddTicks(-1);
            DateTime yearStartInclusive = yearStart.Date;
            DateTime yearEndInclusive = yearEnd.Date.AddDays(1).AddTicks(-1);

            // Deduplicate matching sessions across all platforms (Garmin, Strava, Wahoo, Apple Watch, etc.)
            WorkoutList deduplicatedWorkouts = allWorkouts
                .Where(w => w != null && w.DistanceMiles > 0)
                .OrderBy(w => w.Source == "Garmin" ? 0 : 1)
                .ThenByDescending(w => w.Date)
                .GroupBy(w => (w.Date.Date, Math.Round(w.DistanceMiles, 2)))
                .Select(g => g.First())
                .ToList();

            double weekMiles = Math.Round(
                deduplicatedWorkouts
                    .Where(w => w.Date >= weekStartInclusive && w.Date <= weekEndInclusive)
                    .Sum(w => w.DistanceMiles),
                2);

            double yearMiles = Math.Round(
                deduplicatedWorkouts
                    .Where(w => w.Date >= yearStartInclusive && w.Date <= yearEndInclusive)
                    .Sum(w => w.DistanceMiles),
                2);

            double weekPct = weeklyGoalMiles > 0 ? Math.Round((weekMiles / weeklyGoalMiles) * 100.0, 1) : 0.0;
            double yearPct = annualGoalMiles > 0 ? Math.Round((yearMiles / annualGoalMiles) * 100.0, 1) : 0.0;

            return new MileageGoalProgress {
                CurrentWeekMiles = weekMiles,
                WeeklyGoalMiles = weeklyGoalMiles,
                WeeklyPercent = weekPct,
                CurrentYearMiles = yearMiles,
                AnnualGoalMiles = annualGoalMiles,
                AnnualPercent = yearPct
            };
        }

        /// <summary>
        /// Calculates deduplicated weekly (Monday–Sunday) and calendar-year mileage progress
        /// filtered to a specific discipline (<c>"Run"</c>, <c>"Bike"</c>, or <c>"Swim"</c>).
        /// </summary>
        /// <param name="allWorkouts">Complete List of WorkoutSummary of loaded workouts across all sources.</param>
        /// <param name="discipline">The target discipline (<c>"Run"</c>, <c>"Bike"</c>, or <c>"Swim"</c>).</param>
        /// <param name="weeklyGoalMiles">The athlete's target weekly distance in miles for that discipline.</param>
        /// <param name="annualGoalMiles">The athlete's target annual distance in miles for that discipline.</param>
        /// <param name="today">The reference date used to determine the active week and year.</param>
        /// <returns>A <see cref="MileageGoalProgress"/> summary containing logged distance and completion percentages.</returns>
        public static MileageGoalProgress CalculateSportMileageGoalProgress(
            IEnumerable<WorkoutSummary> allWorkouts,
            string discipline,
            double weeklyGoalMiles,
            double annualGoalMiles,
            DateTime today) {
            IEnumerable<WorkoutSummary> matching = allWorkouts
            .Where(w => w.DistanceMiles > 0)
            .Where(w => {
                string s = (w.Sport ?? string.Empty).ToLowerInvariant();
                return discipline.ToLowerInvariant() switch {
                    "swim" => s.Contains("swim"),
                    "bike" => s.Contains("cycl") || s.Contains("bik") || s.Contains("ride"),
                    "walk" => s.Contains("walk"),
                    "hike" => s.Contains("hik"),
                    _ => (s.Contains("run") || s.Contains("trail")) && !s.Contains("walk") && !s.Contains("hik")
                };
            })
            .GroupBy(w => (w.Date.Date, Math.Round(w.DistanceMiles, 2)))
            .Select(g => g.First());

            return CalculateMileageGoalProgress(matching, weeklyGoalMiles, annualGoalMiles, today);
        }
    }
}

