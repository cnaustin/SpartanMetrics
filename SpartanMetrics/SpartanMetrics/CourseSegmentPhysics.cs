// =============================================================================
// File: CourseSegmentPhysics.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Minetti Grade-Adjusted Pace (GAP), cycling power equilibrium,
//              and diurnal ambient temperature physics models.
// =============================================================================

using System;

namespace SpartanMetrics {
    /// <summary>
    /// Computes segment speeds and environmental temperatures for endurance courses.
    /// </summary>
    public static class CourseSegmentPhysics {
        /// <summary>
        /// Calculates effective moving speed in km/h for a single track segment.
        /// </summary>
        /// <param name="p">Simulation parameters.</param>
        /// <param name="gradient">Segment slope ratio (rise/run).</param>
        /// <param name="progressFraction">Normalized course progress from 0.0 to 1.0.</param>
        /// <param name="elevationMeters">Segment altitude in meters.</param>
        /// <returns>Effective speed in kilometers per hour.</returns>
        public static double CalculateSegmentSpeedKmh(CourseSimulationParameters p, double gradient, double progressFraction, double elevationMeters) {
            double fatigueMultiplier = 1.0 + (p.LateRaceFatigueDriftPercent / 100.0) * Math.Clamp(progressFraction, 0.0, 1.0);
            double altitudePenalty = elevationMeters > 1500.0 ? 1.0 + ((elevationMeters - 1500.0) / 1000.0) * 0.06 : 1.0;

            if (p.SportMode == CourseSportMode.RunningAndUltra) {
                double i = Math.Clamp(gradient, -0.30, 0.30);
                double cost = 155.4 * Math.Pow(i, 5)
                    - 30.4 * Math.Pow(i, 4)
                    - 43.3 * Math.Pow(i, 3)
                    + 46.3 * Math.Pow(i, 2)
                    + 19.5 * i
                    + 3.6;
                double costRatio = Math.Max(0.55, cost / 3.6);
                if (i < -0.12)
                    costRatio += Math.Abs(i + 0.12) * 2.2;

                double effectivePaceMinPerKm = p.BaseFlatPaceMinPerKm * costRatio * fatigueMultiplier * altitudePenalty;
                return 60.0 / Math.Max(1.5, effectivePaceMinPerKm);
            }

            double effectiveWatts = Math.Max(50.0, p.TargetCyclingWatts / (fatigueMultiplier * altitudePenalty));
            double targetPower = effectiveWatts * 0.975;
            const double g = 9.80665;
            double theta = Math.Atan(Math.Clamp(gradient, -0.25, 0.25));
            double fGravity = p.RiderPlusBikeMassKg * g * Math.Sin(theta);
            double fRoll = p.RiderPlusBikeMassKg * g * Math.Cos(theta) * p.RollingResistanceCrr;
            double airDensity = 1.225 * Math.Exp(-elevationMeters / 8500.0);
            double aeroK = 0.5 * airDensity * p.AerodynamicCdA;

            double v = 8.0;
            for (int iter = 0; iter < 15; iter++) {
                double f = aeroK * v * v * v + (fGravity + fRoll) * v - targetPower;
                double df = 3.0 * aeroK * v * v + (fGravity + fRoll);
                if (Math.Abs(df) < 1e-6)
                    break;
                v = Math.Max(1.0, v - f / df);
            }

            return Math.Clamp(v * 3.6, 4.0, 85.0);
        }

        /// <summary>
        /// Estimates ambient air temperature in Celsius using a diurnal curve and altitude lapse rate.
        /// </summary>
        /// <param name="p">Simulation parameters.</param>
        /// <param name="hourOfDay">Local hour of day (0.0 to 24.0).</param>
        /// <param name="elevationMeters">Altitude in meters.</param>
        /// <returns>Estimated temperature in degrees Celsius.</returns>
        public static double EstimateAmbientTempC(CourseSimulationParameters p, double hourOfDay, double elevationMeters) {
            double phase = ((hourOfDay - 15.0) / 24.0) * 2.0 * Math.PI;
            double meanTemp = (p.DaytimePeakTempC + p.NightLowTempC) * 0.5;
            double amp = (p.DaytimePeakTempC - p.NightLowTempC) * 0.5;
            double baseTemp = meanTemp + amp * Math.Cos(phase);
            double lapseDrop = Math.Max(0.0, elevationMeters) / 1000.0 * 6.5;
            return baseTemp - lapseDrop;
        }
    }
}

