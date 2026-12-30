using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace SpartanMetrics {
    /// <summary>
    /// Generates Weekly and Monthly executive training digests.
    /// </summary>
    /// <summary>
    /// Represents TrainingDigestGenerator.
    /// </summary>
    public static class TrainingDigestGenerator {
        /// <summary>
        /// Builds a structured training digest for the specified date window.
        /// </summary>
        /// <summary>
        /// Provides BuildDigestReport functionality.
        /// </summary>
        public static string BuildDigestReport(string periodLabel, DateTime startDate, DateTime endDate, IEnumerable<WorkoutSummary> workouts, IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmcSeries, IReadOnlyList<DailyBiometricRecord> biometrics, IEnumerable<PainLogEntry> painEntries, bool isMetricUnits = false) {
            var pw = workouts.Where(w => w.Date.Date >= startDate.Date && w.Date.Date <= endDate.Date).ToList();
            double dist = pw.Sum(w => isMetricUnits ? w.DistanceMiles * 1.609344 : w.DistanceMiles);
            double hrs = pw.Sum(w => w.Duration.TotalHours);
            string u = isMetricUnits ? "km" : "mi";
            var sb = new StringBuilder();
            sb.AppendLine($"=== {periodLabel.ToUpperInvariant()} ({startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy}) ===");
            sb.AppendLine($"\n1. TRAINING VOLUME: {pw.Count} sessions | {dist:F1} {u} | {hrs:F1} hrs");

            foreach(var g in pw.GroupBy(w => w.Sport).OrderByDescending(x => x.Sum(y => y.Duration.TotalMinutes)))
                sb.AppendLine($"   - {g.Key}: {g.Count()} sessions | {g.Sum(x => isMetricUnits ? x.DistanceMiles * 1.609344 : x.DistanceMiles):F1} {u} | {g.Sum(x => x.Duration.TotalHours):F1} hrs");

            sb.AppendLine("\n2. FITNESS, FATIGUE & FORM (PMC)");

            if(pmcSeries.Count > 0) {
                var s = pmcSeries.FirstOrDefault(p => p.Date.Date >= startDate.Date);
                if(s.Date == default)
                    s = pmcSeries[0];
                var e = pmcSeries.LastOrDefault(p => p.Date.Date <= endDate.Date);
                if(e.Date == default)
                    e = pmcSeries[^1];
                var (_, msg) = PerformanceAnalyticsEngine.EvaluateCtlRampRate(pmcSeries);
                sb.AppendLine($"   - Ending CTL: {e.Ctl:F1} ({e.Ctl - s.Ctl:+0.0;-0.0;0.0}) | ATL: {e.Atl:F1} | Form (TSB): {e.Tsb:+0.0;-0.0;0.0}\n   - Ramp Status: {msg}");
            }

            sb.AppendLine("\n3. BIOMETRIC READINESS & RECOVERY");
            var pb = biometrics.Where(b => b.Date.Date >= startDate.Date && b.Date.Date <= endDate.Date).ToList();
            sb.AppendLine(pb.Count > 0 ? $"   - Recovery Days: {pb.Count} | Avg HRV: {pb.Where(b => b.HrvMs.HasValue).Select(b => b.HrvMs!.Value).DefaultIfEmpty(0).Average():F1} ms | Avg RHR: {pb.Where(b => b.RestingHeartRate.HasValue).Select(b => b.RestingHeartRate!.Value).DefaultIfEmpty(0).Average():F0} bpm" : "   - No wearable biometrics logged.");
            sb.AppendLine("\n4. PR HIGHLIGHTS");
            var prs = PerformanceAnalyticsEngine.ExtractPeakPerformances(workouts, endDate, isMetricUnits).Where(p => p.AchievedDate.Date >= startDate.Date && p.AchievedDate.Date <= endDate.Date).ToList();

            if(prs.Count > 0)
                foreach(var pr in prs)
                    sb.AppendLine($"   - [{pr.WindowLabel}] {pr.Sport} {pr.Category}: {pr.FormattedValue} ({pr.AchievedDate:MMM dd})");
            else
                sb.AppendLine("   - No new PR medals set in this period.");

            sb.AppendLine("\n5. PAIN & INJURY WATCHLIST");
            var pp = painEntries.Where(p => p.Date.Date >= startDate.Date && p.Date.Date <= endDate.Date).ToList();

            if(pp.Count > 0)
                foreach(var p in pp)
                    sb.AppendLine($"   - {p.Date:MMM dd}: {p.BodyRegion} ({p.Severity}/10) {p.Notes}");
            else
                sb.AppendLine("   - Zero pain entries logged.");

            return sb.ToString();
        }
    }
}
