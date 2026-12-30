// =============================================================================
// File: CourseSimulationReport.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Leg-by-leg and overall simulation output DTOs.
// =============================================================================

using System;
using System.Collections.Generic;

namespace SpartanMetrics {
    /// <summary>
    /// Simulated execution, pacing, and fueling metrics for one course leg.
    /// </summary>
    public class CourseLegSimulationResult {
        /// <summary>
        /// Gets or sets sequential leg number.
        /// </summary>
        public int LegNumber {
            get; set;
        }

        /// <summary>
        /// Gets or sets origin checkpoint name.
        /// </summary>
        public string FromCheckpoint { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets destination checkpoint name.
        /// </summary>
        public string ToCheckpoint { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets destination checkpoint category.
        /// </summary>
        public CourseCheckpointCategory DestinationCategory {
            get; set;
        }

        /// <summary>
        /// Gets or sets cumulative distance at leg end in kilometers.
        /// </summary>
        public double CumulativeDistanceKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets leg distance in kilometers.
        /// </summary>
        public double LegDistanceKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets leg ascent in meters.
        /// </summary>
        public double LegAscentMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets leg descent in meters.
        /// </summary>
        public double LegDescentMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets average grade percentage.
        /// </summary>
        public double AverageGradePercent {
            get; set;
        }

        /// <summary>
        /// Gets or sets moving duration for this leg.
        /// </summary>
        public TimeSpan MovingDuration {
            get; set;
        }

        /// <summary>
        /// Gets or sets stop duration at destination.
        /// </summary>
        public TimeSpan AidStopDuration {
            get; set;
        }

        /// <summary>
        /// Gets or sets cumulative elapsed time upon departing destination.
        /// </summary>
        public TimeSpan CumulativeElapsed {
            get; set;
        }

        /// <summary>
        /// Gets or sets estimated local arrival timestamp.
        /// </summary>
        public DateTime EstimatedArrivalTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets optional cutoff margin.
        /// </summary>
        public TimeSpan? CutoffBuffer {
            get; set;
        }

        /// <summary>
        /// Gets or sets effective moving pace in minutes per kilometer.
        /// </summary>
        public double EffectivePaceMinPerKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets effective moving speed in kilometers per hour.
        /// </summary>
        public double EffectiveSpeedKmh {
            get; set;
        }

        /// <summary>
        /// Gets or sets estimated ambient temperature in Celsius.
        /// </summary>
        public double EstimatedTempC {
            get; set;
        }

        /// <summary>
        /// Gets or sets recommended carbs in grams for this leg.
        /// </summary>
        public double LegCarbsGrams {
            get; set;
        }

        /// <summary>
        /// Gets or sets recommended fluid in milliliters for this leg.
        /// </summary>
        public double LegFluidMl {
            get; set;
        }

        /// <summary>
        /// Gets or sets recommended sodium in milligrams for this leg.
        /// </summary>
        public double LegSodiumMg {
            get; set;
        }
    }

    /// <summary>
    /// Complete simulation summary across an entire GPX course.
    /// </summary>
    public class CourseSimulationReport {
        /// <summary>
        /// Gets or sets parsed GPX course geometry.
        /// </summary>
        public ParsedGpxCourse Course { get; set; } = new ParsedGpxCourse();

        /// <summary>
        /// Gets or sets parameters used for this simulation.
        /// </summary>
        public CourseSimulationParameters Parameters { get; set; } = new CourseSimulationParameters();

        /// <summary>
        /// Gets or sets ordered leg results.
        /// </summary>
        public List<CourseLegSimulationResult> Legs { get; set; } = new List<CourseLegSimulationResult>();

        /// <summary>
        /// Gets or sets total moving duration.
        /// </summary>
        public TimeSpan TotalMovingTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets total stop duration.
        /// </summary>
        public TimeSpan TotalStopTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets total elapsed duration.
        /// </summary>
        public TimeSpan TotalElapsedTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets estimated local finish timestamp.
        /// </summary>
        public DateTime EstimatedFinishTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets average moving pace in minutes per kilometer.
        /// </summary>
        public double AverageMovingPaceMinPerKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets average moving speed in kilometers per hour.
        /// </summary>
        public double AverageMovingSpeedKmh {
            get; set;
        }

        /// <summary>
        /// Gets or sets total carbs in grams.
        /// </summary>
        public double TotalCarbsGrams {
            get; set;
        }

        /// <summary>
        /// Gets or sets total fluid in liters.
        /// </summary>
        public double TotalFluidLiters {
            get; set;
        }

        /// <summary>
        /// Gets or sets total sodium in milligrams.
        /// </summary>
        public double TotalSodiumMg {
            get; set;
        }
    }
}

