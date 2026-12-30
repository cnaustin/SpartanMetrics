// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Linq;
namespace SpartanMetrics {
    /// <summary>
    /// Computes Mean Maximal Pace/Power Duration Curves for Running, Cycling, and Swimming (CSS).
    /// </summary>
    internal static class DurationCurveEngine {
        /// <summary>
        /// Supported endurance disciplines for duration curve analysis.
        /// </summary>
        public enum CurveSport {
            Running, Cycling, Swimming
        }

        /// <summary>
        /// Standard endurance benchmark durations from 1 minute to 3 hours.
        /// </summary>
        public static readonly (string Label, double Minutes)[] Buckets = { ("1m", 1), ("5m", 5), ("10m", 10), ("20m", 20), ("45m", 45), ("60m", 60), ("90m", 90), ("2h", 120), ("3h", 180) };

        /// <summary>
        /// Encapsulates 30-day, 90-day, and all-time duration curve values along with threshold metrics.
        /// </summary>
        public sealed record CurveResult(double[] AllTime, double[] Days90, double[] Days30, double CriticalSpeedMph, double DPrimeMeters, int EstFtpWatts, CurveSport Sport);

        /// <summary>
        /// Gets or executes <c>GetWatts</c>.
        /// </summary>
        private static double GetWatts(WorkoutSummary w) {
            var p = w.GetType().GetProperty("AvgPowerWatts") ?? w.GetType().GetProperty("NormalizedPowerWatts");

            if(p != null && p.GetValue(w) is IConvertible c) {
                double v = Convert.ToDouble(c);
                if(v > 0)
                    return v;
            }

            if(w.AvgSpeedMph <= 0)
                return 0;

            double vms = w.AvgSpeedMph * 0.44704;
            return 0.5 * 1.225 * 0.32 * vms * vms * vms + 75 * 9.81 * 0.004 * vms;
        }

        /// <summary>
        /// Computes duration curves and Monod-Scherrer threshold estimates for Running, Cycling, or Swimming.
        /// </summary>
        /// <param name="all">Complete workout collection.</param><param name="sport">Target sport discipline.</param><returns>Computed curve result.</returns>
        public static CurveResult Compute(IEnumerable<WorkoutSummary> all, CurveSport sport) {
            bool cyc = sport == CurveSport.Cycling, swim = sport == CurveSport.Swimming;
            var list = all.Where(w => w.Duration.TotalMinutes >= 1 && (cyc ? w.Sport.Contains("Cycl", StringComparison.OrdinalIgnoreCase) || w.Sport.Contains("Ride", StringComparison.OrdinalIgnoreCase) || w.Sport.Contains("Bike", StringComparison.OrdinalIgnoreCase) : swim ? w.Sport.Contains("Swim", StringComparison.OrdinalIgnoreCase) : w.Sport.Contains("Run", StringComparison.OrdinalIgnoreCase))).ToList();
            DateTime now = list.Count > 0 ? list.Max(w => w.Date) : DateTime.Now;

            double[] Eval(DateTime? since) {
                var sub = since == null ? list : list.Where(w => w.Date >= since.Value).ToList();
                var arr = new double[Buckets.Length];

                for(int i = 0; i < Buckets.Length; i++) {
                    double target = Buckets[i].Minutes, best = 0;
                    foreach(var w in sub) {
                        double wm = w.Duration.TotalMinutes;
                        if(wm < target * 0.85)
                            continue;
                        double baseVal = cyc ? GetWatts(w) : (w.AvgSpeedMph > 0 ? w.AvgSpeedMph : (w.AvgPaceMinPerMile > 0 ? 60.0 / w.AvgPaceMinPerMile : 0));
                        if(baseVal <= 0)
                            continue;
                        double adj = wm <= target ? baseVal : baseVal * Math.Pow(wm / target, swim ? 0.045 : 0.055);
                        if(adj > best)
                            best = adj;
                    }
                    arr[i] = best;
                }

                return arr;
            }
            var allC = Eval(null);
            var c90 = Eval(now.AddDays(-90));
            var c30 = Eval(now.AddDays(-30));
            double v5 = allC[1], v20 = allC[3], cs = 0, dp = 0;
            int eftp = 0;

            if(cyc) {
                eftp = (int)Math.Round((c90[3] > 0 ? c90[3] : v20) * 0.95);
                if(v5 > 0 && v20 > 0) {
                    double w5 = v5 * 300, w20 = v20 * 1200;
                    cs = Math.Max(0, (w20 - w5) / 900.0);
                    dp = Math.Max(0, w5 - cs * 300.0);
                }
            }
            else if(v5 > 0 && v20 > 0) {
                double d5 = v5 * 1609.344 * (5.0 / 60.0), d20 = v20 * 1609.344 * (20.0 / 60.0);
                double csMs = Math.Max(0, (d20 - d5) / 900.0);
                cs = csMs * 2.23694;
                dp = Math.Max(0, d5 - csMs * 300.0);
            }

            return new CurveResult(allC, c90, c30, cs, dp, eftp, sport);
        }

        /// <summary>
        /// Formats speed into mm:ss/mi (Running) or mm:ss/100yd (Swimming).
        /// </summary>
        public static string FormatPace(double mph, bool swim = false) {
            if(mph <= 0.05)
                return "--";

            double secPerUnit = swim ? (3600.0 / (mph * 1760.0)) * 100.0 : (3600.0 / mph);
            int min = (int)(secPerUnit / 60), sec = (int)Math.Round(secPerUnit % 60);

            if(sec == 60) {
                min++;
                sec = 0;
            }

            return swim ? $"{min}:{sec:00}/100yd" : $"{min}:{sec:00}/mi";
        }
    }
}

