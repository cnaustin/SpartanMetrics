// ============================================================================
// File:        TelemetryCacheHelper.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Generic local JSON disk cache for workout telemetry payloads
//              in %AppData%\SpartanMetrics\TelemetryCache so routes load
//              offline during Garmin API outages.
// ============================================================================
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SpartanMetrics {

    /// <summary>
    /// Provides local JSON disk caching for workout telemetry payloads.
    /// </summary>
    internal static class TelemetryCacheHelper {
        private static readonly string CacheDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "TelemetryCache");

        /// <summary>
        /// Computes a safe, deterministic cache file path for the specified <see cref="WorkoutSummary"/>.
        /// </summary>
        /// <param name="workout">The <see cref="WorkoutSummary"/> to build a cache path for.</param>
        /// <returns>The full file path inside <see cref="CacheDir"/>.</returns>
        private static string GetCachePath(WorkoutSummary workout) {
            string key = WorkoutHelper.BuildWorkoutKey(workout);
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(key));
            return Path.Combine(CacheDir, $"{Convert.ToHexString(hash)[..24]}.json");
        }

        /// <summary>
        /// Attempts to load cached telemetry of type <typeparamref name="T"/> for <paramref name="workout"/> from disk.
        /// </summary>
        /// <typeparam name="T">The telemetry model type.</typeparam>
        /// <param name="workout">The <see cref="WorkoutSummary"/> whose telemetry is requested.</param>
        /// <param name="template">Unused sample reference used for C# type inference.</param>
        /// <returns>The cached telemetry instance if available; otherwise <see langword="null"/>.</returns>
        public static T? TryLoad<T>(WorkoutSummary workout, T? template) where T : class {
            try {
                string path = GetCachePath(workout);

                if(!File.Exists(path))
                    return null;

                return JsonSerializer.Deserialize<T>(File.ReadAllText(path));
            }
            catch { return null; }
        }

        /// <summary>
        /// Saves downloaded telemetry of type <typeparamref name="T"/> for <paramref name="workout"/> to disk.
        /// </summary>
        /// <typeparam name="T">The telemetry model type.</typeparam>
        /// <param name="workout">The <see cref="WorkoutSummary"/> associated with <paramref name="details"/>.</param>
        /// <param name="details">The telemetry payload to cache.</param>
        public static void Save<T>(WorkoutSummary workout, T? details) where T : class {
            if(details == null)
                return;

            try {
                Directory.CreateDirectory(CacheDir);
                File.WriteAllText(GetCachePath(workout), JsonSerializer.Serialize(details));
            }
            catch { }
        }
    }
}
