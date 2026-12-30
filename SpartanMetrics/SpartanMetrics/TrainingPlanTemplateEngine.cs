using System;
using System.Collections.Generic;
using System.Linq;
namespace SpartanMetrics {
    /// <summary>
    /// Represents a single planned workout inside a mesocycle template.
    /// </summary>
    /// <summary>
    /// Represents PlannedSessionItem.
    /// </summary>
    public class PlannedSessionItem {
        /// <summary>
        /// Provides Date functionality.
        /// </summary>
        public DateTime Date {
            get; set;
        }

        /// <summary>
        /// Provides Phase functionality.
        /// </summary>
        public string Phase { get; set; } = string.Empty;

        /// <summary>
        /// Provides Sport functionality.
        /// </summary>
        public string Sport { get; set; } = string.Empty;

        /// <summary>
        /// Provides Title functionality.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Provides DistanceMiles functionality.
        /// </summary>
        public double DistanceMiles {
            get; set;
        }

        /// <summary>
        /// Provides IsKeyEffort functionality.
        /// </summary>
        public bool IsKeyEffort {
            get; set;
        }

        /// <summary>
        /// Provides Notes functionality.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }

    /// <summary>
    /// Generates backward-scheduled training templates and smart-rebalances missed sessions.
    /// </summary>
    /// <summary>
    /// Represents TrainingPlanTemplateEngine.
    /// </summary>
    public static class TrainingPlanTemplateEngine {
        /// <summary>
        /// Builds a backward-scheduled plan ending on the specified A-race date.
        /// </summary>
        /// <summary>
        /// Provides GenerateFromTemplate functionality.
        /// </summary>
        public static List<PlannedSessionItem> GenerateFromTemplate(string templateName, DateTime raceDate) {
            var list = new List<PlannedSessionItem>();
            DateTime start = raceDate.Date.AddDays(-27);

            for(int d = 0; d < 28; d++) {
                DateTime day = start.AddDays(d);
                int weekNum = (d / 7) + 1;
                string phase = weekNum == 4 ? "Taper / Race Week" : weekNum == 3 ? "Peak Specific" : "Build";
                double scale = weekNum == 4 ? 0.55 : weekNum == 3 ? 1.15 : 1.0;
                if(day == raceDate.Date) {
                    list.Add(new PlannedSessionItem { Date = day, Phase = "Race Day", Sport = "Race", Title = $"A-Race Goal ({templateName})", DistanceMiles = templateName.Contains("70.3") ? 70.3 : 31.0, IsKeyEffort = true, Notes = "Execute pacing & fueling plan." });
                    continue;
                }
                if(templateName.Contains("70.3")) {
                    if(day.DayOfWeek == DayOfWeek.Tuesday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Swim", Title = "Threshold Swim Intervals", DistanceMiles = Math.Round(1.5 * scale, 2), IsKeyEffort = true, Notes = "4x400m @ CSS pace" });
                    else if(day.DayOfWeek == DayOfWeek.Thursday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Run", Title = "Tempo Brick Run", DistanceMiles = Math.Round(6.0 * scale, 1), IsKeyEffort = true, Notes = "Half-marathon race effort" });
                    else if(day.DayOfWeek == DayOfWeek.Saturday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Ride", Title = "Long Aero Ride + Short Transition Run", DistanceMiles = Math.Round(45.0 * scale, 1), IsKeyEffort = true, Notes = "Practice 70-90g carbs/hr" });
                    else if(day.DayOfWeek == DayOfWeek.Sunday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Run", Title = "Steady Aerobic Long Run", DistanceMiles = Math.Round(10.0 * scale, 1), IsKeyEffort = false, Notes = "Zone 2 heart rate cap" });
                }
                else if(templateName.Contains("Masters")) {
                    if(day.DayOfWeek == DayOfWeek.Tuesday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = "Recovery & Mobility", Sport = "Ride", Title = "Easy Spin + Mobility", DistanceMiles = 15.0, IsKeyEffort = false, Notes = "Keep HR strictly Zone 1-2" });
                    else if(day.DayOfWeek == DayOfWeek.Thursday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = "Aerobic Maintenance", Sport = "Run", Title = "Aerobic Strides Run", DistanceMiles = 4.5, IsKeyEffort = false, Notes = "Include 4x20s relaxed strides" });
                    else if(day.DayOfWeek == DayOfWeek.Saturday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = "Aerobic Endurance", Sport = "Run", Title = "Conversational Trail Run", DistanceMiles = 7.5, IsKeyEffort = false, Notes = "Focus on cadence & recovery" });
                }
                else {
                    if(day.DayOfWeek == DayOfWeek.Tuesday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Run", Title = "Uphill Tempo / Hill Repeats", DistanceMiles = Math.Round(6.5 * scale, 1), IsKeyEffort = true, Notes = "Controlled climbing effort" });
                    else if(day.DayOfWeek == DayOfWeek.Thursday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Ride", Title = "Low-Impact Cross-Train Spin", DistanceMiles = Math.Round(22.0 * scale, 1), IsKeyEffort = false, Notes = "Aerobic volume without impact" });
                    else if(day.DayOfWeek == DayOfWeek.Saturday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Run", Title = "Key Long Trail / Ultra Effort", DistanceMiles = Math.Round(16.0 * scale, 1), IsKeyEffort = true, Notes = "Test race nutrition & hydration" });
                    else if(day.DayOfWeek == DayOfWeek.Sunday)
                        list.Add(new PlannedSessionItem { Date = day, Phase = phase, Sport = "Run", Title = "Back-to-Back Easy Shakeout", DistanceMiles = Math.Round(6.0 * scale, 1), IsKeyEffort = false, Notes = "Easy effort on tired legs" });
                }
            }

            return list.OrderBy(x => x.Date).ToList();
        }

        /// <summary>
        /// Shifts a session to a new date and pushes any colliding key workout forward to preserve recovery spacing.
        /// </summary>
        /// <summary>
        /// Provides SmartRebalanceSession functionality.
        /// </summary>
        public static List<PlannedSessionItem> SmartRebalanceSession(List<PlannedSessionItem> plan, PlannedSessionItem target, DateTime newDate) {
            target.Date = newDate.Date;
            var ordered = plan.OrderBy(p => p.Date).ThenByDescending(p => p.IsKeyEffort).ToList();

            for(int i = 1; i < ordered.Count; i++) {
                if(ordered[i].Date == ordered[i - 1].Date && ordered[i].Phase != "Race Day") {
                    ordered[i].Date = ordered[i].Date.AddDays(1);
                    ordered[i].Notes = string.IsNullOrWhiteSpace(ordered[i].Notes) ? "[Auto-shifted for recovery]" : $"{ordered[i].Notes} [Auto-shifted]";
                }
            }

            return ordered.OrderBy(p => p.Date).ToList();
        }
    }
}
