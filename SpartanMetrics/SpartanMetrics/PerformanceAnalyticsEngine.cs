// ============================================================================
// File: PerformanceAnalyticsEngine.cs
// Author: Christina Austin
// Date: December 24, 2026
// Description: Pure calculation methods for CTL ramp rate alerts, biometric
//              readiness scoring, and peak performance PR detection.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanMetrics {
    /// <summary>
    /// Provides pure analytical computations for training ramp rates, readiness, and personal records.
    /// </summary>
    public static class PerformanceAnalyticsEngine {
        /// <summary>
        /// Evaluates the 7-day Chronic Training Load (CTL) ramp rate and generates an injury-risk warning if elevated.
        /// </summary>
        /// <param name="pmcSeries">Chronologically ordered daily tuples of Date, CTL, ATL, and TSB values.</param>
        /// <returns>A tuple containing the numeric 7-day CTL delta and a human-readable alert message.</returns>
        public static (double RampRate, string AlertMessage) EvaluateCtlRampRate(
            IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmcSeries) {
            // Require at least 8 daily points to compare today against 7 days prior
            if(pmcSeries == null || pmcSeries.Count < 8)
                return (0.0, "Insufficient history for 7-day ramp rate.");

            var latest = pmcSeries[^1];
            var sevenDaysAgo = pmcSeries[^8];
            double rampRate = Math.Round(latest.Ctl - sevenDaysAgo.Ctl, 1);

            // Flag aggressive weekly ramp rates linked to overuse injury
            if(rampRate > 8.0)
                return (rampRate, $"High Ramp Alert (+{rampRate:F1} CTL/wk): High overreaching/injury risk.");

            if(rampRate > 5.0)
                return (rampRate, $"Elevated Ramp (+{rampRate:F1} CTL/wk): Monitor recovery closely.");

            return (rampRate, $"Sustainable Ramp ({rampRate:+0.0;-0.0;0.0} CTL/wk)");
        }

        /// <summary>
        /// Synthesizes daily biometric inputs with personal baselines and current Form (TSB) into a Readiness Score.
        /// </summary>
        /// <param name="today">The biometric record for the target evaluation date.</param>
        /// <param name="baselineHistory">Historical biometric records used to compute rolling personal baselines.</param>
        /// <param name="currentTsb">The current Training Stress Balance (Form) value from the PMC chart.</param>
        /// <returns>A populated <see cref="ReadinessSummary"/> containing the 1 to 100 score and training advice.</returns>
        public static ReadinessSummary CalculateDailyReadiness(
            DailyBiometricRecord today,
            IReadOnlyList<DailyBiometricRecord> baselineHistory,
            double currentTsb) {
            // Compute rolling baselines for HRV and Resting HR from available history
            double baselineHrv = baselineHistory
                .Where(b => b.HrvMs.HasValue)
                .Select(b => b.HrvMs!.Value)
                .DefaultIfEmpty(50.0)
                .Average();

            double baselineRhr = baselineHistory
                .Where(b => b.RestingHeartRate.HasValue)
                .Select(b => b.RestingHeartRate!.Value)
                .DefaultIfEmpty(55.0)
                .Average();

            double score = 75.0;

            // Reward positive HRV deviations above personal baseline
            if(today.HrvMs.HasValue && baselineHrv > 0)
                score += ((today.HrvMs.Value - baselineHrv) / baselineHrv) * 40.0;

            // Penalize elevated resting heart rate above personal baseline
            if(today.RestingHeartRate.HasValue && baselineRhr > 0)
                score -= ((today.RestingHeartRate.Value - baselineRhr) / baselineRhr) * 45.0;

            // Blend sleep quality score when wearable sleep tracking is present
            if(today.SleepScore.HasValue)
                score = (score * 0.7) + (today.SleepScore.Value * 0.3);

            // Apply a fatigue adjustment when Form (TSB) indicates deep acute overload
            if(currentTsb < -30.0)
                score -= 8.0;

            int clampedScore = Math.Clamp((int)Math.Round(score), 1, 100);

            if(clampedScore >= 75)
                return new ReadinessSummary {
                    Date = today.Date,
                    Score = clampedScore,
                    StatusLabel = "Green - Ready",
                    GuidanceNote = "Biometrics and form support key intensity or long volume."
                };

            if(clampedScore >= 50)
                return new ReadinessSummary {
                    Date = today.Date,
                    Score = clampedScore,
                    StatusLabel = "Yellow - Moderate",
                    GuidanceNote = "Keep effort aerobic; prioritize hydration and sleep."
                };

            return new ReadinessSummary {
                Date = today.Date,
                Score = clampedScore,
                StatusLabel = "Red - Recover",
                GuidanceNote = "Elevated physiological strain; consider rest or easy recovery."
            };
        }

        /// <summary>
        /// Scans filtered workouts across 90-Day, Yearly, and All-Time windows to surface peak performance medals.
        /// </summary>
        /// <param name="workouts">The collection of normalized workout records to evaluate.</param>
        /// <param name="referenceDate">The anchor date from which rolling windows are calculated.</param>
        /// <param name="isMetricUnits">True for metric units; false for imperial.</param>
        /// <returns>A list of <see cref="PeakPerformanceRecord"/> entries across all evaluated windows.</returns>
        public static List<PeakPerformanceRecord> ExtractPeakPerformances(
            IEnumerable<WorkoutSummary> workouts,
            DateTime referenceDate, bool isMetricUnits = false) {
            var results = new List<PeakPerformanceRecord>();
            var windows = new (string Label, DateTime Cutoff)[]
            {
                ("90-Day", referenceDate.AddDays(-90)),
                ("Yearly", new DateTime(referenceDate.Year, 1, 1)),
                ("All-Time", DateTime.MinValue)
            };

            foreach(var window in windows) {
                var windowWorkouts = workouts.Where(w => w.Date >= window.Cutoff).ToList();

                // Identify fastest running pace on efforts of at least 3.1 miles (5K+ benchmark)
                var best5kRun = windowWorkouts
                    .Where(w => w.Sport.Contains("Run", StringComparison.OrdinalIgnoreCase)
                             && w.DistanceMiles >= 3.1
                             && w.Duration.TotalMinutes > 0)
                    .OrderBy(w => w.Duration.TotalMinutes / w.DistanceMiles)
                    .FirstOrDefault();

                if(best5kRun != null) {
                    double paceMinPerMile = best5kRun.Duration.TotalMinutes / best5kRun.DistanceMiles;
                    TimeSpan paceSpan = TimeSpan.FromMinutes(paceMinPerMile);

                    results.Add(new PeakPerformanceRecord {
                        Sport = "Run",
                        Category = "Best 5K+ Pace",
                        WindowLabel = window.Label,
                        FormattedValue = $"{(int)paceSpan.TotalMinutes}:{paceSpan.Seconds:D2} /mi",
                        RawSortMetric = paceMinPerMile,
                        AchievedDate = best5kRun.Date,
                        WorkoutKey = WorkoutHelper.BuildWorkoutKey(best5kRun)
                    });
                }

                // Identify longest single distance effort within the active window
                var longestEffort = windowWorkouts
                    .Where(w => w.DistanceMiles > 0)
                    .OrderByDescending(w => w.DistanceMiles)
                    .FirstOrDefault();

                if(longestEffort != null)
                    results.Add(new PeakPerformanceRecord {
                        Sport = longestEffort.Sport,
                        Category = "Longest Distance",
                        WindowLabel = window.Label,
                        FormattedValue = $"{longestEffort.DistanceMiles:F2} mi",
                        RawSortMetric = longestEffort.DistanceMiles,
                        AchievedDate = longestEffort.Date,
                        WorkoutKey = WorkoutHelper.BuildWorkoutKey(longestEffort)
                    });
            }

            return results;
        }
    }
}



