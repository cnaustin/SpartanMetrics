using System;
namespace SpartanMetrics {
    /// <summary>
    /// Computes heat/elevation normalized pace and race-day carb, sodium, and hydration targets.
    /// </summary>
    /// <summary>
    /// Represents RaceFuelingAndEnvironmentEngine.
    /// </summary>
    public static class RaceFuelingAndEnvironmentEngine {
        /// <summary>
        /// Normalizes a raw pace (min/mi) to sea-level, flat, cool-weather equivalent effort.
        /// </summary>
        /// <summary>
        /// Provides NormalizeEnvironmentPace functionality.
        /// </summary>
        public static (double NormalizedPaceMinPerMile, double HeatPenaltyPercent, string HeatRiskTier) NormalizeEnvironmentPace(double rawPaceMinPerMile, double gradePercent, double tempFahrenheit, double humidityPercent) {
            if(rawPaceMinPerMile <= 0)
                return (0, 0, "N/A");

            double gradeFactor = 1.0 + (gradePercent * 0.033);
            double effectiveTemp = tempFahrenheit + (humidityPercent > 50 ? (humidityPercent - 50) * 0.15 : 0);
            double heatPenaltyPct = effectiveTemp <= 60 ? 0 : Math.Round((effectiveTemp - 60) * 0.22, 1);
            double totalFactor = Math.Max(0.75, gradeFactor * (1.0 + (heatPenaltyPct / 100.0)));
            double normalizedPace = rawPaceMinPerMile / totalFactor;
            string tier = effectiveTemp >= 95 ? "Extreme Heat Strain" : effectiveTemp >= 82 ? "High Heat Strain" : effectiveTemp >= 70 ? "Moderate Heat Strain" : "Optimal Thermal Conditions";
            return (normalizedPace, heatPenaltyPct, tier);
        }

        /// <summary>
        /// Calculates hourly carbohydrate, fluid, and sodium targets for endurance races.
        /// </summary>
        /// <summary>
        /// Provides CalculateRaceFuelingPlan functionality.
        /// </summary>
        public static (int CarbsGramsPerHour, int FluidOzPerHour, int SodiumMgPerHour, int TotalCarbsGrams) CalculateRaceFuelingPlan(double durationHours, double bodyWeightLbs, double tempFahrenheit, bool isHighIntensity) {
            double dur = Math.Max(0.5, durationHours);
            int carbsPerHr = dur >= 3.0 ? (isHighIntensity ? 85 : 70) : dur >= 1.5 ? (isHighIntensity ? 70 : 55) : 35;
            double weightScale = Math.Clamp(bodyWeightLbs / 155.0, 0.75, 1.35);
            int fluidOzPerHr = (int)Math.Round((tempFahrenheit >= 85 ? 26.0 : tempFahrenheit >= 72 ? 21.0 : 17.0) * weightScale);
            int sodiumMgPerHr = tempFahrenheit >= 85 ? 850 : tempFahrenheit >= 72 ? 650 : 500;
            return (carbsPerHr, fluidOzPerHr, sodiumMgPerHr, (int)Math.Round(carbsPerHr * dur));
        }
    }
}
