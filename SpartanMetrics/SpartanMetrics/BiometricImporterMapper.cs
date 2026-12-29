// ============================================================================
// File: BiometricImporterMapper.cs
// Author: Christina Austin
// Date: December 24, 2026
// Description: Maps imported Oura Ring, Apple Watch, and Garmin recovery data
//              into DailyBiometricRecord objects with local JSON persistence.
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SpartanMetrics {
    /// <summary>
    /// Converts wearable recovery exports and workout history into normalized <see cref="DailyBiometricRecord"/> items.
    /// </summary>
    public static class BiometricImporterMapper {
        private static readonly string BiometricsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SpartanMetrics",
            "biometrics_history.json");

        /// <summary>
        /// Loads all persisted <see cref="DailyBiometricRecord"/> entries from local disk.
        /// </summary>
        /// <returns>A chronologically sorted list of saved daily biometric records.</returns>
                /// <summary>
                /// Builds fallback daily biometric baselines from easy aerobic workouts when no wearable JSON is imported.
                /// </summary>
        public static List<DailyBiometricRecord> BuildFallbackFromWorkouts(IEnumerable<WorkoutSummary> workouts)
        {
            if (workouts == null)
                return new List<DailyBiometricRecord>();
            return workouts.Where(w => w.AvgHeartRate > 0).GroupBy(w => w.Date.Date).OrderBy(g => g.Key).TakeLast(30)
                .Select(g => new DailyBiometricRecord { Date = g.Key, RestingHeartRate = Math.Clamp(g.Min(w => w.AvgHeartRate) * 0.45, 42.0, 75.0) }).ToList();
        }

        /// <summary>
        /// Loads persisted biometric recovery records from local storage.
        /// </summary>
        public static List<DailyBiometricRecord> LoadBiometricHistory() {
            if(!File.Exists(BiometricsFilePath))
                return new List<DailyBiometricRecord>();

            string json = File.ReadAllText(BiometricsFilePath);
            var records = JsonSerializer.Deserialize<List<DailyBiometricRecord>>(json) ?? new List<DailyBiometricRecord>();
            return records.OrderBy(r => r.Date).ToList();
        }

        /// <summary>
        /// Merges incoming biometric records by calendar date and saves the updated history to disk.
        /// </summary>
        /// <param name="incomingRecords">Newly imported daily biometric records to merge.</param>
        /// <returns>The complete merged and sorted list of <see cref="DailyBiometricRecord"/> entries.</returns>
        public static List<DailyBiometricRecord> MergeAndSaveBiometrics(IEnumerable<DailyBiometricRecord> incomingRecords) {
            var existingByDate = LoadBiometricHistory().ToDictionary(r => r.Date.Date);

            // Upsert incoming wearable fields while preserving existing non-null metrics
            foreach(var item in incomingRecords) {
                DateTime day = item.Date.Date;
                if(!existingByDate.TryGetValue(day, out var target)) {
                    target = new DailyBiometricRecord { Date = day };
                    existingByDate[day] = target;
                }

                if(item.HrvMs.HasValue)
                    target.HrvMs = item.HrvMs;
                if(item.RestingHeartRate.HasValue)
                    target.RestingHeartRate = item.RestingHeartRate;
                if(item.SleepScore.HasValue)
                    target.SleepScore = item.SleepScore;
                if(item.SleepHours.HasValue)
                    target.SleepHours = item.SleepHours;
            }

            var merged = existingByDate.Values.OrderBy(r => r.Date).ToList();
            string? directory = Path.GetDirectoryName(BiometricsFilePath);
            if(!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(BiometricsFilePath, JsonSerializer.Serialize(merged, new JsonSerializerOptions { WriteIndented = true }));
            return merged;
        }

        /// <summary>
        /// Parses an Oura Ring or Apple Health JSON export file into <see cref="DailyBiometricRecord"/> items.
        /// </summary>
        /// <param name="filePath">Full path to the exported JSON recovery file.</param>
        /// <returns>A list of parsed <see cref="DailyBiometricRecord"/> entries.</returns>
        public static List<DailyBiometricRecord> ParseBiometricJsonFile(string filePath) {
            var results = new List<DailyBiometricRecord>();
            if(!File.Exists(filePath))
                return results;

            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(filePath));
            JsonElement root = doc.RootElement;

            // Support either a root JSON array or an object containing a "data" array (Oura v2 style)
            JsonElement itemsElement = root.ValueKind == JsonValueKind.Array
                ? root
                : root.TryGetProperty("data", out var dataProp) && dataProp.ValueKind == JsonValueKind.Array
                    ? dataProp
                    : default;

            if(itemsElement.ValueKind != JsonValueKind.Array)
                return results;

            foreach(JsonElement item in itemsElement.EnumerateArray()) {
                if(!TryReadDate(item, out DateTime parsedDate))
                    continue;

                results.Add(new DailyBiometricRecord {
                    Date = parsedDate.Date,
                    HrvMs = ReadNullableDouble(item, "hrv", "hrv_ms", "average_hrv", "rmssd"),
                    RestingHeartRate = ReadNullableDouble(item, "resting_heart_rate", "rhr", "lowest_heart_rate"),
                    SleepScore = ReadNullableDouble(item, "sleep_score", "score"),
                    SleepHours = ReadNullableDouble(item, "sleep_hours", "total_sleep_hours")
                });
            }

            return results;
        }

        /// <summary>
        /// Attempts to extract a valid calendar date from common JSON date property names.
        /// </summary>
        /// <param name="element">The JSON object representing a single daily record.</param>
        /// <param name="date">The parsed <see cref="DateTime"/> if found.</param>
        /// <returns><c>true</c> if a valid date was parsed; otherwise <c>false</c>.</returns>
        private static bool TryReadDate(JsonElement element, out DateTime date) {
            string[] dateKeys = { "day", "date", "calendarDate", "timestamp" };
            foreach(string key in dateKeys)
                if(element.TryGetProperty(key, out JsonElement prop) && prop.ValueKind == JsonValueKind.String)
                    if(DateTime.TryParse(prop.GetString(), out date))
                        return true;

            date = default;
            return false;
        }

        /// <summary>
        /// Reads the first matching numeric property from a JSON element across candidate field names.
        /// </summary>
        /// <param name="element">The JSON object to inspect.</param>
        /// <param name="candidateKeys">Ordered property names to check.</param>
        /// <returns>The numeric value if present; otherwise <c>null</c>.</returns>
        private static double? ReadNullableDouble(JsonElement element, params string[] candidateKeys) {
            foreach(string key in candidateKeys)
                if(element.TryGetProperty(key, out JsonElement prop) && prop.ValueKind == JsonValueKind.Number)
                    return prop.GetDouble();

            return null;
        }
    }
}


