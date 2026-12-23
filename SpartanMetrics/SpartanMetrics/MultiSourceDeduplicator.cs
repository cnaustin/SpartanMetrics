// ============================================================================
// File:        MultiSourceDeduplicator.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Deduplicates overlapping workouts across Garmin, Strava, Zwift,
//              Wahoo KICKR, Apple Watch, Oura Ring, and Polar, handling both
//              same-timezone (±10 min) and UTC-vs-Local timezone-shifted
//              Garmin/Strava pairs while retaining the richest telemetry.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Initial 7-source deduplicator.
// 2026-12-23   Christina Austin  Added UTC-offset matching for Garmin/Strava
//                                pairs and non-zero telemetry merging.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanMetrics {

    /// <summary>
    /// Removes cross-platform duplicate workouts when combining all 7 endurance data sources,
    /// retaining the highest-priority source and merging any missing telemetry fields.
    /// </summary>
    public static class MultiSourceDeduplicator {

        /// <summary>
        /// Combines workouts across all sources and removes cross-platform duplicates,
        /// keeping one canonical entry per workout ordered newest first.
        /// </summary>
        /// <param name="workouts">The raw collection of <see cref="WorkoutSummary"/> entries across all sources.</param>
        /// <returns>A deduplicated list of <see cref="WorkoutSummary"/> records ordered by descending date.</returns>
        public static List<WorkoutSummary> DeduplicateAllSources(IEnumerable<WorkoutSummary> workouts) {
            List<WorkoutSummary> all = workouts?.ToList() ?? new List<WorkoutSummary>();
            if(all.Count <= 1)
                return all;

            // Sort by source priority first, then by richest telemetry score so the best record anchors each group
            List<WorkoutSummary> prioritized = all
                .OrderBy(w => GetSourcePriority(w.Source))
                .ThenByDescending(GetTelemetryRichnessScore)
                .ThenByDescending(w => w.Date)
                .ToList();

            List<WorkoutSummary> unique = new();

            foreach(WorkoutSummary candidate in prioritized) {
                WorkoutSummary? existingMatch = unique.FirstOrDefault(u => IsSameWorkout(u, candidate));
                if(existingMatch == null) {
                    unique.Add(CloneWorkout(candidate));
                }
                else {
                    // Merge any non-zero telemetry fields from the duplicate into the primary record
                    MergeMissingTelemetry(existingMatch, candidate);
                }
            }

            return unique.OrderByDescending(w => w.Date).ToList();
        }

        /// <summary>
        /// Determines whether two workouts represent the same real-world session across different platforms,
        /// accounting for ±10 minute clock drift as well as whole-hour UTC-vs-Local timezone offsets.
        /// </summary>
        /// <param name="a">The primary <see cref="WorkoutSummary"/> record.</param>
        /// <param name="b">The candidate <see cref="WorkoutSummary"/> record.</param>
        /// <returns><see langword="true"/> if both records represent the same workout; otherwise <see langword="false"/>.</returns>
        private static bool IsSameWorkout(WorkoutSummary a, WorkoutSummary b) {
            if(!string.Equals(a.Sport, b.Sport, StringComparison.OrdinalIgnoreCase))
                return false;

            // Check distance similarity (within 5% or 0.15 miles)
            double distDiff = Math.Abs(a.DistanceMiles - b.DistanceMiles);
            double maxDist = Math.Max(a.DistanceMiles, b.DistanceMiles);
            bool distanceMatches = (maxDist == 0 && distDiff == 0) ||
                distDiff <= Math.Max(0.15, maxDist * 0.05);

            if(!distanceMatches)
                return false;

            // Check duration similarity (within 5% or 3 minutes)
            double secDiff = Math.Abs((a.Duration - b.Duration).TotalSeconds);
            double maxSec = Math.Max(a.Duration.TotalSeconds, b.Duration.TotalSeconds);
            bool durationMatches = secDiff <= Math.Max(180.0, maxSec * 0.05);

            if(!durationMatches)
                return false;

            // 1. Direct timestamp match within ±10 minutes
            double minutesApart = Math.Abs((a.Date - b.Date).TotalMinutes);
            if(minutesApart <= 10.0)
                return true;

            // 2. Whole-hour timezone shift check (e.g., Strava UTC vs Garmin Local MST within ±14 hours)
            double hoursApart = Math.Abs((a.Date - b.Date).TotalHours);
            if(hoursApart <= 14.0 && !string.Equals(a.Source, b.Source, StringComparison.OrdinalIgnoreCase)) {
                double fractionalMinutes = Math.Abs((minutesApart % 60.0));
                if(fractionalMinutes <= 5.0 || fractionalMinutes >= 55.0)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Backfills any zero or missing telemetry values on &lt;paramref name="primary"/> from &lt;paramref name="secondary"/>.
        /// </summary>
        private static void MergeMissingTelemetry(WorkoutSummary primary, WorkoutSummary secondary) {
            if(primary.AvgHeartRate <= 0 && secondary.AvgHeartRate > 0)
                primary.AvgHeartRate = secondary.AvgHeartRate;
            if(primary.MaxHeartRate <= 0 && secondary.MaxHeartRate > 0)
                primary.MaxHeartRate = secondary.MaxHeartRate;
            if(primary.AvgCadence <= 0 && secondary.AvgCadence > 0)
                primary.AvgCadence = secondary.AvgCadence;
            if(primary.TotalAscentFeet <= 0 && secondary.TotalAscentFeet > 0)
                primary.TotalAscentFeet = secondary.TotalAscentFeet;
            if(primary.Calories <= 0 && secondary.Calories > 0)
                primary.Calories = secondary.Calories;
            if(primary.AerobicTrainingEffect <= 0 && secondary.AerobicTrainingEffect > 0)
                primary.AerobicTrainingEffect = secondary.AerobicTrainingEffect;
            if(primary.AvgPaceMinPerMile <= 0 && secondary.AvgPaceMinPerMile > 0)
                primary.AvgPaceMinPerMile = secondary.AvgPaceMinPerMile;
            if(primary.AvgSpeedMph <= 0 && secondary.AvgSpeedMph > 0)
                primary.AvgSpeedMph = secondary.AvgSpeedMph;
            if(string.IsNullOrEmpty(primary.FullFilePath) && !string.IsNullOrEmpty(secondary.FullFilePath))
                primary.FullFilePath = secondary.FullFilePath;
            if(string.IsNullOrEmpty(primary.GarminActivityId) && !string.IsNullOrEmpty(secondary.GarminActivityId))
                primary.GarminActivityId = secondary.GarminActivityId;
        }

        /// <summary>
        /// Returns the canonical source priority rank (lower numbers take precedence).
        /// </summary>
        private static int GetSourcePriority(string source) {
            return (source ?? string.Empty).ToLowerInvariant() switch {
                "garmin" => 1,
                "zwift" => 2,
                "wahoo kickr" => 3,
                "polar" => 4,
                "apple watch" => 5,
                "oura" => 6,
                "strava" => 7,
                _ => 99
            };
        }

        /// <summary>
        /// Computes a telemetry completeness score so richer records win ties.
        /// </summary>
        private static int GetTelemetryRichnessScore(WorkoutSummary w) {
            int score = 0;
            if(!string.IsNullOrEmpty(w.FullFilePath))
                score += 3;
            if(w.AvgHeartRate > 0)
                score += 2;
            if(w.MaxHeartRate > 0)
                score += 1;
            if(w.AvgCadence > 0)
                score += 1;
            if(w.TotalAscentFeet > 0)
                score += 1;
            if(w.Calories > 0)
                score += 1;
            if(w.AerobicTrainingEffect > 0)
                score += 1;
            return score;
        }

        /// <summary>
        /// Creates a shallow copy of a <see cref="WorkoutSummary"/> so merging telemetry does not mutate cached originals.
        /// </summary>
        private static WorkoutSummary CloneWorkout(WorkoutSummary w) {
            return new WorkoutSummary {
                FileName = w.FileName,
                FullFilePath = w.FullFilePath,
                GarminActivityId = w.GarminActivityId,
                StravaActivityId = w.StravaActivityId,
                Date = w.Date,
                Sport = w.Sport,
                Source = w.Source,
                DistanceMiles = w.DistanceMiles,
                Duration = w.Duration,
                AvgPaceMinPerMile = w.AvgPaceMinPerMile,
                AvgSpeedMph = w.AvgSpeedMph,
                AvgHeartRate = w.AvgHeartRate,
                MaxHeartRate = w.MaxHeartRate,
                AvgCadence = w.AvgCadence,
                TotalAscentFeet = w.TotalAscentFeet,
                Calories = w.Calories,
                AerobicTrainingEffect = w.AerobicTrainingEffect
            };
        }
    }
}
