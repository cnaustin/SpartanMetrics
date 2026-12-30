// =============================================================================
// File: CourseSolverPrefs.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Persists user inputs for CourseSimulationForm across sessions.
// =============================================================================

using System;
using System.IO;
using System.Text.Json;

namespace SpartanMetrics {
    /// <summary>
    /// Stores and restores user preferences for the GPX Course Solver.
    /// </summary>
    public class CourseSolverPrefs {
        /// <summary>
        /// Gets or sets whether the user has saved custom values previously.
        /// </summary>
        public bool HasSavedValues {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved target finish hours.
        /// </summary>
        public decimal TargetHours {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved target finish minutes.
        /// </summary>
        public decimal TargetMinutes {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved target pace or wattage.
        /// </summary>
        public decimal PaceOrWatts {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved fatigue drift percentage.
        /// </summary>
        public decimal FatigueDrift {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved standard aid stop minutes.
        /// </summary>
        public decimal StdStopMin {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved major/crew stop minutes.
        /// </summary>
        public decimal MajorStopMin {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved daytime peak temperature in Celsius.
        /// </summary>
        public decimal DayTempC {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved overnight low temperature in Celsius.
        /// </summary>
        public decimal NightTempC {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved humidity percentage.
        /// </summary>
        public decimal Humidity {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved hourly carbs in grams.
        /// </summary>
        public decimal CarbsPerHr {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved hourly fluid in milliliters.
        /// </summary>
        public decimal FluidPerHr {
            get; set;
        }

        /// <summary>
        /// Gets or sets saved hourly sodium in milligrams.
        /// </summary>
        public decimal SodiumPerHr {
            get; set;
        }

        private static readonly string PrefsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics", "course_solver_prefs.json");

        /// <summary>
        /// Loads saved solver preferences from disk, or returns an empty default instance.
        /// </summary>
        /// <returns>Loaded <see cref="CourseSolverPrefs"/> instance.</returns>
        public static CourseSolverPrefs Load() {
            try {
                if(File.Exists(PrefsPath))
                    return JsonSerializer.Deserialize<CourseSolverPrefs>(File.ReadAllText(PrefsPath)) ?? new CourseSolverPrefs();
            }
            catch { }
            return new CourseSolverPrefs();
        }

        /// <summary>
        /// Saves current solver preferences to disk for future sessions.
        /// </summary>
        public void Save() {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(PrefsPath)!);
                HasSavedValues = true;
                File.WriteAllText(PrefsPath, JsonSerializer.Serialize(this));
            }
            catch { }
        }
    }
}

