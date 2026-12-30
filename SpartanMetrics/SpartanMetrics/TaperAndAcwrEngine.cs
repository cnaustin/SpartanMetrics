// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Linq;
namespace SpartanMetrics {
    /// <summary>
    /// Computes current CTL/ATL/TSB/ACWR and projects future taper Performance Management Curves.
    /// </summary>
    internal static class TaperAndAcwrEngine {
        /// <summary>
        /// Represents a single daily point on the projected PMC curve.
        /// </summary>
        public sealed record PmcPoint(DateTime Date, double Ctl, double Atl, double Tsb, bool IsFuture);

        /// <summary>
        /// Encapsulates current ACWR risk status, historical/projected points, and race-day readiness.
        /// </summary>
        public sealed record TaperProjection(double CurrentCtl, double CurrentAtl, double CurrentTsb, double Acwr, string AcwrStatus, double RaceDayCtl, double RaceDayTsb, string RaceVerdict, List<PmcPoint> Points);

        /// <summary>
        /// Gets or executes <c>EstimateTss</c>.
        /// </summary>
        private static double EstimateTss(WorkoutSummary w) {
            double h = Math.Max(0, w.Duration.TotalHours);
            double hrFactor = w.AvgHeartRate > 80 ? Math.Pow(w.AvgHeartRate / 152.0, 2) : 0.75;
            return Math.Clamp(h * hrFactor * 85.0, 5.0, 450.0);
        }

        /// <summary>
        /// Simulates CTL, ATL, TSB, and ACWR from historical workouts through a target race taper.
        /// </summary>
        /// <param name="workouts">Workout history.</param><param name="raceDate">Target race date.</param><param name="taperDays">Length of taper in days.</param><param name="taperVolumePct">Percentage of normal daily TSS maintained during taper.</param><returns>Complete taper projection.</returns>
        public static TaperProjection Simulate(IEnumerable<WorkoutSummary> workouts, DateTime raceDate, int taperDays, int taperVolumePct) {
            var list = workouts.ToList();
            DateTime today = DateTime.Today;
            DateTime start = list.Count > 0 ? list.Min(w => w.Date.Date) : today.AddDays(-60);

            if(start > today.AddDays(-42))
                start = today.AddDays(-42);

            var byDay = list.GroupBy(w => w.Date.Date).ToDictionary(g => g.Key, g => g.Sum(EstimateTss));
            double ctl = 0, atl = 0;
            var pts = new List<PmcPoint>();

            for(var d = start; d <= today; d = d.AddDays(1)) {
                double tss = byDay.GetValueOrDefault(d, 0);
                ctl += (tss - ctl) / 42.0;
                atl += (tss - atl) / 7.0;
                if(d >= today.AddDays(-28))
                    pts.Add(new PmcPoint(d, ctl, atl, ctl - atl, false));
            }

            double curCtl = ctl, curAtl = atl, curTsb = ctl - atl, acwr = curCtl > 1 ? curAtl / curCtl : 1.0;
            string acwrStat = acwr > 1.50 ? "High Spike (>1.50 — Injury Risk)" : acwr > 1.30 ? "Caution (1.31–1.50 — Elevated Load)" : acwr >= 0.80 ? "Optimal Sweet Spot (0.80–1.30)" : "Low Load (<0.80 — Detraining Risk)";
            DateTime end = raceDate.Date > today ? raceDate.Date : today.AddDays(21);
            DateTime taperStart = end.AddDays(-Math.Max(1, taperDays));
            double baseDailyTss = Math.Max(20, curCtl);

            for(var d = today.AddDays(1); d <= end; d = d.AddDays(1)) {
                double tss = d >= taperStart ? baseDailyTss * (taperVolumePct / 100.0) : baseDailyTss * 1.05;
                ctl += (tss - ctl) / 42.0;
                atl += (tss - atl) / 7.0;
                pts.Add(new PmcPoint(d, ctl, atl, ctl - atl, true));
            }

            string verdict = ctl - atl >= 10 && ctl - atl <= 25 ? "Peak Race Window (+10 to +25 TSB)" : ctl - atl > 25 ? "Over-Tapered (> +25 TSB — Fresh but Losing Fitness)" : "Under-Rested (< +10 TSB — Increase Taper Reduction)";
            return new TaperProjection(curCtl, curAtl, curTsb, acwr, acwrStat, ctl, ctl - atl, verdict, pts);
        }
    }
}

