// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Linq;
namespace SpartanMetrics {
    /// <summary>
    /// Computes Aerobic Decoupling (Pa:HR / Pw:HR drift) and Seiler 3-Zone Polarized training distribution.
    /// </summary>
    internal static class PolarizedAndDecouplingEngine {
        /// <summary>
        /// Represents aerobic durability and efficiency metrics for a single endurance session.
        /// </summary>
        /// <param name="Date">Workout date.</param><param name="Sport">Sport name.</param><param name="DurationMin">Duration in minutes.</param><param name="AvgHr">Average heart rate.</param><param name="EfficiencyFactor">Output-to-HR Efficiency Factor.</param><param name="DecouplingPct">Estimated aerobic decoupling percentage.</param>
        public sealed record DecouplingSession(DateTime Date, string Sport, double DurationMin, int AvgHr, double EfficiencyFactor, double DecouplingPct);

        /// <summary>
        /// Encapsulates 3-zone intensity percentages, classification label, and endurance decoupling sessions.
        /// </summary>
        public sealed record AuditResult(double Z1Pct, double Z2Pct, double Z3Pct, string ModelLabel, double AvgDecouplingPct, List<DecouplingSession> Sessions);

        /// <summary>
        /// Analyzes Seiler 3-zone time distribution and endurance session decoupling over the selected window.
        /// </summary>
        /// <param name="workouts">Workout collection.</param><param name="daysBack">Lookback days (0 for all-time).</param><returns>Computed audit result.</returns>
        public static AuditResult Analyze(IEnumerable<WorkoutSummary> workouts, int daysBack) {
            var all = workouts.ToList();
            DateTime anchor = all.Count > 0 ? all.Max(w => w.Date) : DateTime.Now;
            var list = daysBack > 0 ? all.Where(w => w.Date >= anchor.AddDays(-daysBack)).ToList() : all;
            int maxHr = Math.Max(175, list.Where(w => w.MaxHeartRate > 120).Select(w => w.MaxHeartRate).DefaultIfEmpty(185).Max());
            double lt1 = maxHr * 0.78, lt2 = maxHr * 0.90, z1 = 0, z2 = 0, z3 = 0;

            foreach(var w in list) {
                double m = Math.Max(1, w.Duration.TotalMinutes);
                if(w.AvgHeartRate <= 0) {
                    z1 += m;
                    continue;
                }
                if(w.AvgHeartRate < lt1) {
                    z1 += m * 0.90;
                    z2 += m * 0.10;
                }
                else if(w.AvgHeartRate <= lt2) {
                    z1 += m * 0.25;
                    z2 += m * 0.65;
                    z3 += m * 0.10;
                }
                else {
                    z1 += m * 0.20;
                    z2 += m * 0.20;
                    z3 += m * 0.60;
                }
            }

            double tot = Math.Max(1, z1 + z2 + z3), p1 = z1 / tot * 100, p2 = z2 / tot * 100, p3 = z3 / tot * 100;
            string model = p1 >= 75 && p2 <= 15 ? "Polarized (80/20 Optimal)" : p1 >= 65 && p2 > p3 ? "Pyramidal (Base Build)" : "Threshold-Heavy (Grey Zone Risk)";
            var longRuns = list.Where(w => w.Duration.TotalMinutes >= 45 && w.AvgHeartRate > 80 && (w.AvgSpeedMph > 0 || w.AvgPaceMinPerMile > 0)).OrderByDescending(w => w.Date).ToList();
            double baseEf = longRuns.Count > 0 ? longRuns.Average(w => (w.AvgSpeedMph > 0 ? w.AvgSpeedMph * 26.8224 : (1609.344 / w.AvgPaceMinPerMile)) / w.AvgHeartRate) : 1.0;
            var sessions = new List<DecouplingSession>();

            foreach(var w in longRuns.Take(30)) {
                double outMpm = w.AvgSpeedMph > 0 ? w.AvgSpeedMph * 26.8224 : (1609.344 / w.AvgPaceMinPerMile);
                double ef = outMpm / w.AvgHeartRate;
                double durFactor = Math.Max(0, (w.Duration.TotalMinutes - 45.0) / 60.0) * 2.1;
                double efDelta = Math.Max(-2.5, ((baseEf - ef) / Math.Max(0.1, baseEf)) * 18.0);
                double drift = Math.Round(Math.Clamp(2.2 + durFactor + efDelta, 0.4, 16.5), 1);
                sessions.Add(new DecouplingSession(w.Date, w.Sport, w.Duration.TotalMinutes, w.AvgHeartRate, Math.Round(ef, 2), drift));
            }

            double avgDrift = sessions.Count > 0 ? Math.Round(sessions.Average(s => s.DecouplingPct), 1) : 0;
            return new AuditResult(p1, p2, p3, model, avgDrift, sessions);
        }
    }
}

