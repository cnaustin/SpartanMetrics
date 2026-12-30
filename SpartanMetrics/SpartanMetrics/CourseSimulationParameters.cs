// =============================================================================
// File: CourseSimulationParameters.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Configurable athlete and weather parameters for GPX simulation.
// =============================================================================

using System;

namespace SpartanMetrics {
    /// <summary>
    /// Configurable athlete and environmental parameters for simulation.
    /// </summary>
    public class CourseSimulationParameters {
        /// <summary>
        /// Gets or sets selected sport mode.
        /// </summary>
        public CourseSportMode SportMode { get; set; } = CourseSportMode.RunningAndUltra;

        /// <summary>
        /// Gets or sets race start date and clock time.
        /// </summary>
        public DateTime RaceStartDateTime { get; set; } = DateTime.Today.AddHours(7);

        /// <summary>
        /// Gets or sets target flat pace in minutes per kilometer.
        /// </summary>
        public double BaseFlatPaceMinPerKm { get; set; } = 6.00;

        /// <summary>
        /// Gets or sets target normalized cycling power in watts.
        /// </summary>
        public double TargetCyclingWatts { get; set; } = 210.0;

        /// <summary>
        /// Gets or sets total rider and bike mass in kilograms.
        /// </summary>
        public double RiderPlusBikeMassKg { get; set; } = 78.0;

        /// <summary>
        /// Gets or sets aerodynamic drag area CdA in square meters.
        /// </summary>
        public double AerodynamicCdA { get; set; } = 0.30;

        /// <summary>
        /// Gets or sets rolling resistance coefficient Crr.
        /// </summary>
        public double RollingResistanceCrr { get; set; } = 0.0045;

        /// <summary>
        /// Gets or sets linear slowdown percentage from start to finish.
        /// </summary>
        public double LateRaceFatigueDriftPercent { get; set; } = 10.0;

        /// <summary>
        /// Gets or sets stop duration in minutes at standard checkpoints.
        /// </summary>
        public double StandardAidStopMinutes { get; set; } = 1.0;

        /// <summary>
        /// Gets or sets stop duration in minutes at major/crew checkpoints.
        /// </summary>
        public double MajorAidStopMinutes { get; set; } = 4.0;

        /// <summary>
        /// Gets or sets daytime peak ambient temperature in Celsius.
        /// </summary>
        public double DaytimePeakTempC { get; set; } = 26.0;

        /// <summary>
        /// Gets or sets overnight low ambient temperature in Celsius.
        /// </summary>
        public double NightLowTempC { get; set; } = 10.0;

        /// <summary>
        /// Gets or sets relative humidity percentage.
        /// </summary>
        public double HumidityPercent { get; set; } = 55.0;

        /// <summary>
        /// Gets or sets target carbohydrate intake in grams per hour.
        /// </summary>
        public double TargetCarbsPerHourGrams { get; set; } = 75.0;

        /// <summary>
        /// Gets or sets base fluid intake in milliliters per hour.
        /// </summary>
        public double BaseFluidPerHourMl { get; set; } = 600.0;

        /// <summary>
        /// Gets or sets base sodium intake in milligrams per hour.
        /// </summary>
        public double BaseSodiumPerHourMg { get; set; } = 650.0;
    }
}

