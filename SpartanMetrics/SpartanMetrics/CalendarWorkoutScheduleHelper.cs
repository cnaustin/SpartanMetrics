// ============================================================================
// File:        CalendarWorkoutScheduleHelper.cs
// Project:     SpartanMetrics
// Description: Filters and formats upcoming PlannedWorkoutEntry items and
//              sport-specific distances (yards/meters for Swim) for CalendarForm.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanMetrics {

    /// <summary>
    /// Filters and formats saved <see cref="PlannedWorkoutEntry"/> items and
    /// sport-specific workout distances for <see cref="CalendarForm"/>.
    /// </summary>
    internal static class CalendarWorkoutScheduleHelper {

        /// <summary>
        /// Loads all saved <see cref="PlannedWorkoutEntry"/> records safely.
        /// </summary>
        /// <returns>A list of saved <see cref="PlannedWorkoutEntry"/> items.</returns>
        public static List<PlannedWorkoutEntry> LoadPlannedWorkouts() {
            try {
                return WeeklyPlanManager.Load() ?? new List<PlannedWorkoutEntry>();
            }
            catch {
                return new List<PlannedWorkoutEntry>();
            }
        }

        /// <summary>
        /// Returns planned workouts on <paramref name="date"/> that are today or in
        /// the future and have not already been completed.
        /// </summary>
        /// <param name="date">The calendar date being rendered.</param>
        /// <param name="plannedEntries">The full list of saved planned workouts.</param>
        /// <param name="completedWorkouts">The collection of logged completed workouts.</param>
        /// <returns>Visible upcoming <see cref="PlannedWorkoutEntry"/> items.</returns>
        public static IEnumerable<PlannedWorkoutEntry> GetVisiblePlannedWorkoutsForDate(
            DateTime date,
            IEnumerable<PlannedWorkoutEntry>? plannedEntries,
            IEnumerable<WorkoutSummary>? completedWorkouts) {
            if(plannedEntries == null || date.Date < DateTime.Today)
                return Enumerable.Empty<PlannedWorkoutEntry>();

            List<WorkoutSummary> dayDone = completedWorkouts == null
                ? new List<WorkoutSummary>()
                : completedWorkouts.Where(w => w.Date.Date == date.Date).ToList();

            return plannedEntries
                .Where(p => p != null && p.Date.Date == date.Date && ShouldDisplayPlannedWorkout(p, dayDone))
                .OrderBy(p => p.Sport, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Checks whether <paramref name="plan"/> should still appear on the calendar.
        /// </summary>
        /// <param name="plan">The planned workout entry to evaluate.</param>
        /// <param name="dayCompletedWorkouts">Completed workouts logged on the same date.</param>
        /// <returns><c>true</c> if upcoming and uncompleted; otherwise, <c>false</c>.</returns>
        public static bool ShouldDisplayPlannedWorkout(
            PlannedWorkoutEntry plan,
            IEnumerable<WorkoutSummary>? dayCompletedWorkouts) {
            if(plan == null || plan.Date.Date < DateTime.Today)
                return false;

            if(string.Equals(plan.Status, "Completed", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(plan.Status, "Partial", StringComparison.OrdinalIgnoreCase) ||
               plan.CompletedDistanceMiles > 0 || plan.CompletedDurationSeconds > 0)
                return false;

            if(dayCompletedWorkouts == null)
                return true;

            string planCat = NormalizeCategory(plan.Sport);

            foreach(WorkoutSummary done in dayCompletedWorkouts) {
                string doneCat = NormalizeCategory(done.Sport);

                if(string.IsNullOrWhiteSpace(planCat) ||
                   string.Equals(planCat, doneCat, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Formats a distance value using yards or meters for Swim and miles or kilometers for land sports.
        /// </summary>
        /// <param name="sport">The sport name.</param>
        /// <param name="distanceMiles">The canonical distance in miles.</param>
        /// <param name="isMetric">True to use meters/kilometers; false to use yards/miles.</param>
        /// <param name="decimals">Number of decimal places for non-swim distances.</param>
        /// <returns>A formatted distance string with unit, or empty string when zero.</returns>
        public static string FormatDistance(string? sport, double distanceMiles, bool isMetric, int decimals = 1) {
            if(distanceMiles <= 0)
                return string.Empty;

            if(string.Equals(NormalizeCategory(sport), "Swim", StringComparison.OrdinalIgnoreCase)) {
                double swimDist = isMetric ? Math.Round(distanceMiles * 1609.344) : Math.Round(distanceMiles * 1760.0);
                return $"{swimDist:F0} {(isMetric ? "m" : "yd")}";
            }

            double landDist = isMetric ? distanceMiles * 1.60934 : distanceMiles;
            return $"{landDist.ToString($"F{decimals}")} {(isMetric ? "km" : "mi")}";
        }

        /// <summary>
        /// Formats a monthly grid pill label for a planned workout with distance and workout focus.
        /// </summary>
        /// <param name="plan">The planned workout entry.</param>
        /// <param name="isMetric">True for metric units; false for imperial units.</param>
        /// <returns>A formatted badge string.</returns>
        public static string FormatGridPillText(PlannedWorkoutEntry plan, bool isMetric) {
            string sport = NormalizeCategory(plan.Sport);
            string dist = FormatDistance(sport, plan.PlannedDistanceMiles, isMetric, 1);

            if(!string.IsNullOrEmpty(dist))
                return string.IsNullOrWhiteSpace(plan.Title) ? $"Plan: {sport} {dist}" : $"Plan: {sport} {dist} ({plan.Title.Trim()})";

            if(plan.PlannedDurationSeconds > 0) {
                int mins = (int)Math.Round(plan.PlannedDurationSeconds / 60.0);
                return string.IsNullOrWhiteSpace(plan.Title) ? $"Plan: {sport} {mins}m" : $"Plan: {sport} {mins}m ({plan.Title.Trim()})";
            }

            return string.IsNullOrWhiteSpace(plan.Title) ? $"Plan: {sport}" : $"Plan: {sport}: {plan.Title.Trim()}";
        }

        /// <summary>
        /// Formats a detailed daily agenda summary line for a planned workout.
        /// </summary>
        /// <param name="plan">The planned workout entry.</param>
        /// <param name="isMetric">True for metric units; false for imperial units.</param>
        /// <returns>A formatted agenda summary string.</returns>
        public static string FormatAgendaText(PlannedWorkoutEntry plan, bool isMetric) {
            string sport = NormalizeCategory(plan.Sport);
            List<string> parts = new List<string>();

            if(!string.IsNullOrWhiteSpace(plan.WorkoutType))
                parts.Add(plan.WorkoutType.Trim());

            string dist = FormatDistance(sport, plan.PlannedDistanceMiles, isMetric, 2);

            if(!string.IsNullOrEmpty(dist))
                parts.Add(dist);

            if(!string.IsNullOrWhiteSpace(plan.Title))
                parts.Add(plan.Title.Trim());

            return parts.Count > 0 ? $"Planned: {sport} ({string.Join(" • ", parts)})" : $"Planned: {sport}";
        }

        /// <summary>
        /// Normalizes verbose sport names into Swim, Bike, Run, Walk, Hike, or Strength.
        /// </summary>
        /// <param name="sport">The raw sport label.</param>
        /// <returns>A canonical short sport label.</returns>
        public static string NormalizeCategory(string? sport) {
            if(string.IsNullOrWhiteSpace(sport))
                return "Workout";

            string s = sport.Trim();

            if(s.Contains("Swim", StringComparison.OrdinalIgnoreCase))
                return "Swim";

            if(s.Contains("Bike", StringComparison.OrdinalIgnoreCase) || s.Contains("Cycl", StringComparison.OrdinalIgnoreCase) || s.Contains("Ride", StringComparison.OrdinalIgnoreCase))
                return "Bike";

            if(s.Contains("Run", StringComparison.OrdinalIgnoreCase))
                return "Run";

            if(s.Contains("Walk", StringComparison.OrdinalIgnoreCase))
                return "Walk";

            if(s.Contains("Hike", StringComparison.OrdinalIgnoreCase))
                return "Hike";

            if(s.Contains("Strength", StringComparison.OrdinalIgnoreCase) || s.Contains("Weight", StringComparison.OrdinalIgnoreCase))
                return "Strength";

            return s;
        }
    }
}