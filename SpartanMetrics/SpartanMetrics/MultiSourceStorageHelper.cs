// ============================================================================
// File:        MultiSourceStorageHelper.cs
// Purpose:     Persists, loads, and clears cached workout JSON files for Zwift,
//              Wahoo KICKR, Apple Watch, Oura, and Polar in %AppData%\SpartanMetrics\.
// Author:      Christina Austin
// Date:        December 23, 2026
// Revision History:
//   2026-12-23 - Aligned with WorkoutSummary and added ClearAllAdditionalSources.
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SpartanMetrics {

    /// <summary>
    /// Manages local JSON cache persistence in %AppData%\SpartanMetrics\ for
    /// Zwift, Wahoo KICKR, Apple Watch, Oura, and Polar workouts.
    /// </summary>
    public static class MultiSourceStorageHelper {
        private static readonly Dictionary<string, string> SourceFileMap = new(StringComparer.OrdinalIgnoreCase) {
            { "Zwift", "zwift_workouts.json" },
            { "Wahoo KICKR", "wahoo_workouts.json" },
            { "Apple Watch", "apple_workouts.json" },
            { "Oura", "oura_workouts.json" },
            { "Polar", "polar_workouts.json" }
        };

        /// <summary>
        /// Gets the %AppData%\SpartanMetrics directory path, creating it if missing.
        /// </summary>
        public static string GetAppDataDirectory() {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SpartanMetrics");
            Directory.CreateDirectory(dir);
            return dir;
        }

        /// <summary>
        /// Loads all cached workouts across Zwift, Wahoo KICKR, Apple Watch, Oura, and Polar.
        /// </summary>
        public static List<WorkoutSummary> LoadAllAdditionalSources() {
            List<WorkoutSummary> combined = new();

            foreach(string sourceName in SourceFileMap.Keys)
                combined.AddRange(LoadSourceWorkouts(sourceName));

            return combined;
        }

        /// <summary>
        /// Loads cached workouts for a single specified source.
        /// </summary>
        public static List<WorkoutSummary> LoadSourceWorkouts(string sourceName) {
            if(!SourceFileMap.TryGetValue(sourceName, out string? fileName))
                return new List<WorkoutSummary>();

            string fullPath = Path.Combine(GetAppDataDirectory(), fileName);

            if(!File.Exists(fullPath))
                return new List<WorkoutSummary>();

            string json = File.ReadAllText(fullPath);

            if(string.IsNullOrWhiteSpace(json))
                return new List<WorkoutSummary>();

            return JsonSerializer.Deserialize<List<WorkoutSummary>>(json) ?? new List<WorkoutSummary>();
        }

        /// <summary>
        /// Overwrites the cached workouts for a single specified source.
        /// </summary>
        public static void ReplaceSourceWorkouts(string sourceName, IEnumerable<WorkoutSummary> workouts) {
            if(!SourceFileMap.TryGetValue(sourceName, out string? fileName))
                return;

            string fullPath = Path.Combine(GetAppDataDirectory(), fileName);
            File.WriteAllText(fullPath, JsonSerializer.Serialize(workouts.ToList(), new JsonSerializerOptions { WriteIndented = true }));
        }

        /// <summary>
        /// Merges newly imported workouts into the target source's JSON store without duplicating existing sessions.
        /// </summary>
        public static int MergeAndSaveSourceWorkouts(string sourceName, IEnumerable<WorkoutSummary> incomingWorkouts) {
            if(incomingWorkouts == null || !SourceFileMap.TryGetValue(sourceName, out string? fileName))
                return 0;

            List<WorkoutSummary> existing = LoadSourceWorkouts(sourceName);
            HashSet<string> seenKeys = new(
                existing.Select(w => $"{w.Date:yyyyMMddHHmmss}_{w.Sport}_{w.DistanceMiles:F3}"),
                StringComparer.OrdinalIgnoreCase);

            int addedCount = 0;

            foreach(WorkoutSummary item in incomingWorkouts) {
                item.Source = sourceName;
                string key = $"{item.Date:yyyyMMddHHmmss}_{item.Sport}_{item.DistanceMiles:F3}";

                if(seenKeys.Contains(key))
                    continue;

                existing.Add(item);
                seenKeys.Add(key);
                addedCount++;
            }

            List<WorkoutSummary> sorted = existing.OrderByDescending(w => w.Date).ToList();
            string fullPath = Path.Combine(GetAppDataDirectory(), fileName);
            JsonSerializerOptions options = new() {
                WriteIndented = true
            };
            File.WriteAllText(fullPath, JsonSerializer.Serialize(sorted, options));

            return addedCount;
        }

        /// <summary>
        /// Deletes all cached JSON files for Zwift, Wahoo KICKR, Apple Watch, Oura, and Polar.
        /// </summary>
        public static void ClearAllAdditionalSources() {
            string dir = GetAppDataDirectory();

            foreach(string fileName in SourceFileMap.Values) {
                string fullPath = Path.Combine(dir, fileName);

                if(File.Exists(fullPath))
                    File.Delete(fullPath);
            }
        }
    }
}

