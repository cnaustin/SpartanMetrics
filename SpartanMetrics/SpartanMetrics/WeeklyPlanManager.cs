// ============================================================================
// File:        WeeklyPlanManager.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Standalone JSON persistence, Garmin/Strava auto-matching,
//              week/month copying, Imperial/Metric conversion logic, and
//              shared 16x16 activity icon rendering for WeeklyTrainingPlanForm,
//              MonthlyTrainingPlanForm, and ExcelReport compliance exports.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Represents a single planned and/or completed training session on a specific calendar date.
    /// </summary>
    public sealed class PlannedWorkoutEntry {

        /// <summary>
        /// Gets or sets the unique identifier for this scheduled workout card.
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// Gets or sets the calendar date on which the session is scheduled.
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Today;

        /// <summary>
        /// Gets or sets the activity discipline (for example, Run, Bike, Mountain Bike, Swim, or Strength).
        /// </summary>
        public string Sport { get; set; } = "Run";

        /// <summary>
        /// Gets or sets the structured workout category (Easy, Aerobic, Tempo, Long, etc.).
        /// </summary>
        public string WorkoutType { get; set; } = "Easy";

        /// <summary>
        /// Gets or sets the workout title or target focus (for example, Tempo 2x15m @ LT).
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the planned distance in canonical miles.
        /// </summary>
        public double PlannedDistanceMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the planned workout duration in total seconds.
        /// </summary>
        public double PlannedDurationSeconds {
            get; set;
        }

        /// <summary>
        /// Gets or sets the completed distance in canonical miles.
        /// </summary>
        public double CompletedDistanceMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the completed workout duration in total seconds.
        /// </summary>
        public double CompletedDurationSeconds {
            get; set;
        }

        /// <summary>
        /// Gets or sets the completion status (Planned, Completed, Partial, or Missed).
        /// </summary>
        public string Status { get; set; } = "Planned";

        /// <summary>
        /// Gets or sets a value indicating whether the user manually overrode the completed values.
        /// </summary>
        public bool IsManualCompletionOverride {
            get; set;
        }
    }

    /// <summary>
    /// Provides standalone JSON persistence, Garmin/Strava workout auto-matching, unit conversions,
    /// and shared activity icon rendering for <see cref="WeeklyTrainingPlanForm"/> and <see cref="MonthlyTrainingPlanForm"/>.
    /// </summary>
    internal static class WeeklyPlanManager {
        internal const double MilesToKm = 1.609344;
        internal const double YardsPerMile = 1760.0;
        internal const double MetersPerMile = 1609.344;

        /// <summary>
        /// Shared cache of 16x16 activity icons keyed by normalized activity identifier.
        /// </summary>
        private static readonly Dictionary<string, Bitmap> IconCache = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// File path where scheduled training plan entries are persisted (<c>%AppData%\SpartanMetrics\weekly_plan.json</c>).
        /// </summary>
        private static readonly string PlanFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "weekly_plan.json");

        /// <summary>
        /// Loads all saved <see cref="PlannedWorkoutEntry"/> items from <c>%AppData%\SpartanMetrics\weekly_plan.json</c>.
        /// </summary>
        /// <returns>A List of WorkoutSummary of scheduled workout entries.</returns>
        public static List<PlannedWorkoutEntry> Load() {
            try {
                if(File.Exists(PlanFilePath)) {
                    string json = File.ReadAllText(PlanFilePath);
                    return JsonSerializer.Deserialize<List<PlannedWorkoutEntry>>(json) ?? new List<PlannedWorkoutEntry>();
                }
            }
            catch {
            }
            return new List<PlannedWorkoutEntry>();
        }

        /// <summary>
        /// Persists all <see cref="PlannedWorkoutEntry"/> items to <c>%AppData%\SpartanMetrics\weekly_plan.json</c>.
        /// </summary>
        /// <param name="entries">The collection of training plan entries to save.</param>
        public static void Save(IEnumerable<PlannedWorkoutEntry> entries) {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(PlanFilePath)!);
                string json = JsonSerializer.Serialize(entries.ToList(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(PlanFilePath, json);
            }
            catch {
            }
        }

        /// <summary>
        /// Matches deduplicated Garmin and Strava workouts in the active Monday–Sunday week to scheduled
        /// plan entries on the same date and activity (supporting multiple workouts per day without double-counting).
        /// </summary>
        /// <param name="allEntries">All stored training plan entries.</param>
        /// <param name="allWorkouts">All loaded Garmin and Strava workouts.</param>
        /// <param name="weekMonday">The Monday start date of the target week.</param>
        /// <param name="overwriteManual">True to overwrite manual completion entries; false to preserve them.</param>
        public static void AutoMatchWeek(
            List<PlannedWorkoutEntry> allEntries,
            WorkoutList allWorkouts,
            DateTime weekMonday,
            bool overwriteManual) {
            AutoMatchRange(allEntries, allWorkouts, weekMonday.Date, weekMonday.Date.AddDays(6), overwriteManual);
        }

        /// <summary>
        /// Matches deduplicated Garmin and Strava workouts across an inclusive calendar date range
        /// to scheduled plan entries on the same date and activity.
        /// </summary>
        /// <param name="allEntries">All stored training plan entries.</param>
        /// <param name="allWorkouts">All loaded Garmin and Strava workouts.</param>
        /// <param name="startDate">The inclusive first calendar date to match.</param>
        /// <param name="endDate">The inclusive final calendar date to match.</param>
        /// <param name="overwriteManual">True to overwrite manual completion entries; false to preserve them.</param>
        public static void AutoMatchRange(
            List<PlannedWorkoutEntry> allEntries,
            WorkoutList allWorkouts,
            DateTime startDate,
            DateTime endDate,
            bool overwriteManual) {
            DateTime rangeStart = startDate.Date;
            DateTime rangeEnd = endDate.Date;

            // Pull deduplicated workouts across the target date window
            var actuals = DashboardLogic.FilterWorkouts(allWorkouts, "All - No duplicates", "All Activities", rangeStart, rangeEnd);
            var usedActuals = new HashSet<WorkoutSummary>();

            var rangePlans = allEntries
            .Where(p => p.Date.Date >= rangeStart && p.Date.Date <= rangeEnd)
            .ToList();

            // Match each planned session to at most one actual workout on the same date and activity
            foreach(var plan in rangePlans) {
                bool hasManualResult = plan.CompletedDistanceMiles > 0 || plan.CompletedDurationSeconds > 0 || plan.Status != "Planned";

                if(plan.IsManualCompletionOverride && hasManualResult && !overwriteManual)
                    continue;

                if(!hasManualResult)
                    plan.IsManualCompletionOverride = false;

                WorkoutSummary? match = actuals.FirstOrDefault(w =>
                    !usedActuals.Contains(w) &&
                    w.Date.Date == plan.Date.Date &&
                    SportsMatch(plan.Sport, w.Sport));

                if(match != null) {
                    usedActuals.Add(match);
                    plan.CompletedDistanceMiles = match.DistanceMiles;
                    plan.CompletedDurationSeconds = match.Duration.TotalSeconds;
                    plan.IsManualCompletionOverride = false;

                    bool hitTarget = (plan.PlannedDistanceMiles > 0 && match.DistanceMiles >= plan.PlannedDistanceMiles * 0.90) ||
                    (plan.PlannedDistanceMiles <= 0 && plan.PlannedDurationSeconds > 0 && match.Duration.TotalSeconds >= plan.PlannedDurationSeconds * 0.90) ||
                    (plan.PlannedDistanceMiles <= 0 && plan.PlannedDurationSeconds <= 0);
                    plan.Status = hitTarget ? "Completed" : "Partial";
                }
                else
                    plan.Status = plan.Date.Date < DateTime.Today ? "Missed" : "Planned";
            }
        }

        /// <summary>
        /// Copies all planned sessions from the preceding week into &lt;paramref name="targetWeekMonday"/> as fresh Planned entries.
        /// </summary>
        /// <param name="allEntries">All stored training plan entries.</param>
        /// <param name="targetWeekMonday">The Monday start date of the destination week.</param>
        /// <returns>The number of sessions copied from the previous week.</returns>
        public static int CopyPreviousWeek(List<PlannedWorkoutEntry> allEntries, DateTime targetWeekMonday) {
            DateTime prevMonday = targetWeekMonday.AddDays(-7);
            DateTime prevSunday = prevMonday.AddDays(6);
            var prevEntries = allEntries
            .Where(p => p.Date.Date >= prevMonday && p.Date.Date <= prevSunday)
            .ToList();

            foreach(var src in prevEntries) {
                int dayOffset = (src.Date.Date - prevMonday).Days;
                allEntries.Add(new PlannedWorkoutEntry {
                    Date = targetWeekMonday.AddDays(dayOffset),
                    Sport = src.Sport,
                    WorkoutType = src.WorkoutType,
                    Title = src.Title,
                    PlannedDistanceMiles = src.PlannedDistanceMiles,
                    PlannedDurationSeconds = src.PlannedDurationSeconds,
                    Status = "Planned"
                });
            }

            return prevEntries.Count;
        }

        /// <summary>
        /// Copies all scheduled sessions from the preceding calendar month into
        /// aligned by day-of-month (clamped to the target month's maximum days).
        /// All stored training plan entries.
        /// The first day of the destination month.
        /// The number of sessions copied from the previous month.
        /// </summary>
        public static int CopyPreviousMonth(List<PlannedWorkoutEntry> allEntries, DateTime targetMonthFirstDay) {
            DateTime targetFirst = new(targetMonthFirstDay.Year, targetMonthFirstDay.Month, 1);
            DateTime prevFirst = targetFirst.AddMonths(-1);
            DateTime prevLast = prevFirst.AddMonths(1).AddDays(-1);
            int targetMaxDays = DateTime.DaysInMonth(targetFirst.Year, targetFirst.Month);
            var prevEntries = allEntries
            .Where(p => p.Date.Date >= prevFirst && p.Date.Date <= prevLast)
            .ToList();

            foreach(var src in prevEntries) {
                int clampedDay = Math.Min(src.Date.Day, targetMaxDays);
                allEntries.Add(new PlannedWorkoutEntry {
                    Date = new DateTime(targetFirst.Year, targetFirst.Month, clampedDay),
                    Sport = src.Sport,
                    WorkoutType = src.WorkoutType,
                    Title = src.Title,
                    PlannedDistanceMiles = src.PlannedDistanceMiles,
                    PlannedDurationSeconds = src.PlannedDurationSeconds,
                    Status = "Planned"
                });
            }

            return prevEntries.Count;
        }

        /// <summary>
        /// Creates a fresh copy of &lt;paramref name="source"/> scheduled on &lt;paramref name="targetDate"/>
        /// with a new unique identifier and <c>"Planned"</c> status.
        /// </summary>
        public static PlannedWorkoutEntry CloneEntryToDate(PlannedWorkoutEntry source, DateTime targetDate) {
            return new PlannedWorkoutEntry {
                Id = Guid.NewGuid().ToString("N"),
                Date = targetDate.Date,
                Sport = source.Sport,
                WorkoutType = source.WorkoutType,
                Title = source.Title,
                PlannedDistanceMiles = source.PlannedDistanceMiles,
                PlannedDurationSeconds = source.PlannedDurationSeconds,
                CompletedDistanceMiles = 0,
                CompletedDurationSeconds = 0,
                Status = "Planned",
                IsManualCompletionOverride = false
            };
        }

        /// <summary>
        /// Moves &lt;paramref name="entry"/> to &lt;paramref name="targetDate"/> and inserts it at the exact
        /// zero-based &lt;paramref name="targetIndexWithinDay"/> position among workouts scheduled on that date.
        /// </summary>
        public static void MoveEntryToDateAtIndex(
            List<PlannedWorkoutEntry> allEntries,
            PlannedWorkoutEntry entry,
            DateTime targetDate,
            int targetIndexWithinDay) {
            allEntries.Remove(entry);
            entry.Date = targetDate.Date;

            var sameDayEntries = allEntries
            .Where(p => p.Date.Date == targetDate.Date)
            .ToList();

            if(sameDayEntries.Count == 0 || targetIndexWithinDay <= 0) {
                int firstSameDayIdx = allEntries.FindIndex(p => p.Date.Date == targetDate.Date);

                if(firstSameDayIdx >= 0)
                    allEntries.Insert(firstSameDayIdx, entry);
                else
                    allEntries.Add(entry);
                return;
            }

            if(targetIndexWithinDay >= sameDayEntries.Count) {
                PlannedWorkoutEntry lastSameDay = sameDayEntries[sameDayEntries.Count - 1];
                int lastIdx = allEntries.IndexOf(lastSameDay);
                allEntries.Insert(lastIdx + 1, entry);
                return;
            }

            PlannedWorkoutEntry anchorEntry = sameDayEntries[targetIndexWithinDay];
            int anchorIdx = allEntries.IndexOf(anchorEntry);
            allEntries.Insert(anchorIdx, entry);
        }

        /// <summary>
        /// Determines whether a planned activity category matches an imported Garmin or Strava sport name.
        /// The activity selected in the training plan.
        /// The sport recorded in the Garmin/Strava activity.
        /// if the activities match; otherwise, .
        /// </summary>
        public static bool SportsMatch(string plannedSport, string actualSport) {
            string p = plannedSport.ToLowerInvariant();
            string a = actualSport.ToLowerInvariant();

            if(p.Contains("swim"))
                return a.Contains("swim");

            if(p.Contains("mountain") || p.Contains("mtb"))
                return a.Contains("mountain") || a.Contains("mtb") || a.Contains("cycl") || a.Contains("bik") || a.Contains("ride");

            if(p.Contains("cycl") || p.Contains("bik"))
                return a.Contains("cycl") || a.Contains("bik") || a.Contains("ride");

            if(p.Contains("run") || p.Contains("trail"))
                return a.Contains("run") || a.Contains("trail");

            if(p.Contains("walk") || p.Contains("hik"))
                return a.Contains("walk") || a.Contains("hik");

            if(p.Contains("strength"))
                return a.Contains("strength") || a.Contains("weight");

            return string.Equals(p, a, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Normalizes legacy full sport names (Running, Cycling, Swimming) to concise Activity labels (Run, Bike, Swim).
        /// The stored sport or activity label.
        /// The normalized concise Activity label.
        /// </summary>
        public static string NormalizeActivityLabel(string sport) => sport switch {
            "Running" => "Run",
            "Cycling" => "Bike",
            "Swimming" => "Swim",
            _ => string.IsNullOrWhiteSpace(sport) ? "Run" : sport
        };

        /// <summary>
        /// Maps a workout activity name to a normalized icon key for UI rendering.
        /// The activity name (for example, Run, Bike, Mountain Bike, or Swim).
        /// A normalized icon identifier string.
        /// </summary>
        public static string GetSportIconKey(string sport) {
            string lower = (sport ?? string.Empty).ToLowerInvariant();

            if(lower.Contains("tri"))
                return "triathlon";

            if(lower.Contains("trail") || lower.Contains("ultra"))
                return "trail";

            if(lower.Contains("run"))
                return "running";

            if(lower.Contains("mountain") || lower.Contains("mtb"))
                return "mtb";

            if(lower.Contains("cycl") || lower.Contains("bik") || lower.Contains("ride"))
                return "cycling";

            if(lower.Contains("swim"))
                return "swimming";

            if(lower.Contains("strength") || lower.Contains("weight"))
                return "strength";

            if(lower.Contains("walk") || lower.Contains("hik"))
                return "walk";

            if(lower.Contains("rest") || lower.Contains("mobility"))
                return "rest";

            return "default";
        }

        /// <summary>
        /// Generates or retrieves a graphical icon representing the specified workout sport or activity category.
        /// </summary>
        /// <param name="sport">The normalized sport or activity name (e.g., Run, Bike, Swim, Strength).</param>
        /// <returns>A <see cref="Bitmap"/> icon corresponding to the given activity.</returns>
        public static Bitmap GetActivityIcon(string sport) {
            string key = GetSportIconKey(sport);

            if(IconCache.TryGetValue(key, out Bitmap? cached))
                return cached;
            // Optional custom PNG icon override in SpartanMetrics\Icons\ (e.g., sport_running.png)
            string fileName = $"sport_{key}.png";
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string[] candidates = new[] {
                Path.Combine(baseDir, "Icons", fileName),
                Path.Combine(projectRoot, "Icons", fileName)
            };
            string? foundPath = candidates.FirstOrDefault(File.Exists);

            if(foundPath != null) {
                try {
                    byte[] bytes = File.ReadAllBytes(foundPath);
                    using var ms = new MemoryStream(bytes);
                    using var src = Image.FromStream(ms);
                    var scaled = new Bitmap(16, 16);
                    using var g = Graphics.FromImage(scaled);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, 16, 16));
                    IconCache[key] = scaled;
                    return scaled;
                }
                catch {
                }
            }

            Bitmap drawn = CreateVectorActivityIcon(key);
            IconCache[key] = drawn;
            return drawn;
        }

        /// <summary>
        /// Draws a crisp 16x16 vector badge icon for the specified normalized activity key.
        /// Normalized activity key returned by .
        /// A rendered 16x16  icon.
        /// </summary>
        private static Bitmap CreateVectorActivityIcon(string key) {
            var bmp = new Bitmap(16, 16);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            Color badgeColor = key switch {
                "running" => Color.FromArgb(46, 125, 50),      // Green
                "trail" => Color.FromArgb(27, 94, 32),         // Forest Green
                "mtb" => Color.FromArgb(191, 54, 12),          // Burnt Terracotta
                "cycling" => Color.FromArgb(251, 140, 0),      // Road Orange
                "swimming" => Color.FromArgb(30, 136, 229),    // Blue
                "triathlon" => Color.FromArgb(229, 57, 53),    // Crimson
                "strength" => Color.FromArgb(142, 36, 170),    // Purple
                "walk" => Color.FromArgb(109, 76, 65),         // Earth Brown
                "rest" => Color.FromArgb(0, 137, 123),         // Teal
                _ => Color.FromArgb(120, 144, 156)             // Slate
            };
            using var bgBrush = new SolidBrush(badgeColor);
            g.FillEllipse(bgBrush, 0, 0, 15, 15);
            using var pen = new Pen(Color.White, 1.5f) {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            switch(key) {
                case "running":
                case "trail":
                    // Runner silhouette
                    g.FillEllipse(Brushes.White, 8.5f, 2.2f, 2.8f, 2.8f);
                    g.DrawLine(pen, 9.2f, 5.5f, 7.2f, 9.2f);
                    g.DrawLine(pen, 6.2f, 6.8f, 11.2f, 6.8f);
                    g.DrawLine(pen, 7.2f, 9.2f, 10.8f, 13.0f);
                    g.DrawLine(pen, 7.2f, 9.2f, 4.5f, 12.2f);
                    break;
                case "mtb":
                    // Mountain ridge peak above off-road bike wheels
                    g.DrawLines(pen, new[] { new PointF(3.5f, 7.2f), new PointF(8.0f, 3.0f), new PointF(12.5f, 7.2f) });
                    g.DrawEllipse(pen, 2.2f, 8.6f, 4.0f, 4.0f);
                    g.DrawEllipse(pen, 9.8f, 8.6f, 4.0f, 4.0f);
                    g.DrawLine(pen, 4.2f, 10.6f, 11.8f, 10.6f);
                    break;
                case "cycling":
                    // Road bike wheels and frame triangle
                    g.DrawEllipse(pen, 2.2f, 8.2f, 4.2f, 4.2f);
                    g.DrawEllipse(pen, 9.6f, 8.2f, 4.2f, 4.2f);
                    g.DrawLine(pen, 4.3f, 10.3f, 7.8f, 6.2f);
                    g.DrawLine(pen, 7.8f, 6.2f, 11.7f, 10.3f);
                    g.DrawLine(pen, 4.3f, 10.3f, 8.6f, 10.3f);
                    break;
                case "swimming":
                    // Twin water waves
                    g.DrawBezier(pen, 2.5f, 6.5f, 5.5f, 4.2f, 10.5f, 8.8f, 13.5f, 6.5f);
                    g.DrawBezier(pen, 2.5f, 10.5f, 5.5f, 8.2f, 10.5f, 12.8f, 13.5f, 10.5f);
                    break;
                case "triathlon":
                    // Three discipline dots arranged in a triangle
                    g.FillEllipse(Brushes.White, 6.5f, 2.5f, 3.0f, 3.0f);
                    g.FillEllipse(Brushes.White, 3.2f, 9.5f, 3.0f, 3.0f);
                    g.FillEllipse(Brushes.White, 9.8f, 9.5f, 3.0f, 3.0f);
                    break;
                case "strength":
                    // Horizontal dumbbell bar with end plates
                    g.DrawLine(pen, 3.2f, 8.0f, 12.8f, 8.0f);
                    g.DrawLine(pen, 4.2f, 5.2f, 4.2f, 10.8f);
                    g.DrawLine(pen, 11.8f, 5.2f, 11.8f, 10.8f);
                    break;
                case "walk":
                    // Twin trail/mountain peaks
                    g.DrawLines(pen, new[] { new PointF(2.5f, 11.5f), new PointF(6.2f, 5.0f), new PointF(9.5f, 11.5f) });
                    g.DrawLines(pen, new[] { new PointF(7.8f, 11.5f), new PointF(10.5f, 6.8f), new PointF(13.5f, 11.5f) });
                    break;
                case "rest":
                    // Recovery pause bars
                    g.DrawLine(pen, 6.0f, 4.8f, 6.0f, 11.2f);
                    g.DrawLine(pen, 10.0f, 4.8f, 10.0f, 11.2f);
                    break;
                default:
                    // Center accent dot
                    g.FillEllipse(Brushes.White, 5.5f, 5.5f, 5.0f, 5.0f);
                    break;
            }
            return bmp;
        }

        /// <summary>
        /// Converts a user-entered distance value into canonical miles based on activity and unit mode.
        /// The workout activity discipline.
        /// The distance entered in the UI (yd/m for Swim, mi/km otherwise).
        /// True if Metric units are active; false for Imperial.
        /// The equivalent distance in miles.
        /// </summary>
        public static double DisplayToMiles(string sport, decimal displayValue, bool isMetric) {
            bool isSwim = sport.Contains("Swim", StringComparison.OrdinalIgnoreCase);
            double factor = isSwim
            ? (isMetric ? MetersPerMile : YardsPerMile)
            : (isMetric ? MilesToKm : 1.0);
            return (double)displayValue / factor;
        }

        /// <summary>
        /// Converts canonical miles into the appropriate display unit (yd/m for Swim, mi/km otherwise).
        /// The workout activity discipline.
        /// The stored distance in canonical miles.
        /// True if Metric units are active; false for Imperial.
        /// The rounded display value.
        /// </summary>
        public static decimal MilesToDisplay(string sport, double miles, bool isMetric) {
            bool isSwim = sport.Contains("Swim", StringComparison.OrdinalIgnoreCase);
            double factor = isSwim
            ? (isMetric ? MetersPerMile : YardsPerMile)
            : (isMetric ? MilesToKm : 1.0);
            return Math.Round((decimal)(miles * factor), isSwim ? 0 : 2);
        }
    }
}

