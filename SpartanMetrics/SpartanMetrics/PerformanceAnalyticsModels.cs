// ============================================================================
// File: PerformanceAnalyticsModels.cs
// Author: Christina Austin
// Date: December 24, 2026
// Description: Data models for biometric readiness scoring, automated peak
//              performance medals, and interactive pain/injury tracking.
// ============================================================================

using System;

namespace SpartanMetrics {
    /// <summary>
    /// Represents daily biometric recovery data imported from Oura Ring, Apple Watch, or Garmin.
    /// </summary>
    public class DailyBiometricRecord {
        /// <summary>
        /// Gets or sets the calendar date for the biometric measurements.
        /// </summary>
        public DateTime Date {
            get; set;
        }

        /// <summary>
        /// Gets or sets the overnight or morning heart rate variability in milliseconds.
        /// </summary>
        public double? HrvMs {
            get; set;
        }

        /// <summary>
        /// Gets or sets the resting heart rate in beats per minute.
        /// </summary>
        public double? RestingHeartRate {
            get; set;
        }

        /// <summary>
        /// Gets or sets the normalized sleep quality score on a 0 to 100 scale.
        /// </summary>
        public double? SleepScore {
            get; set;
        }

        /// <summary>
        /// Gets or sets the total sleep duration in hours.
        /// </summary>
        public double? SleepHours {
            get; set;
        }
    }

    /// <summary>
    /// Represents the synthesized daily readiness result displayed on the dashboard.
    /// </summary>
    public class ReadinessSummary {
        /// <summary>
        /// Gets or sets the calendar date evaluated for readiness.
        /// </summary>
        public DateTime Date {
            get; set;
        }

        /// <summary>
        /// Gets or sets the calculated readiness score from 1 to 100.
        /// </summary>
        public int Score {
            get; set;
        }

        /// <summary>
        /// Gets or sets the readiness tier label such as Green, Yellow, or Red.
        /// </summary>
        public string StatusLabel { get; set; } = "Green - Ready";

        /// <summary>
        /// Gets or sets actionable training guidance derived from biometric and load trends.
        /// </summary>
        public string GuidanceNote { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents an automatically detected personal record across a specific time window.
    /// </summary>
    public class PeakPerformanceRecord {
        /// <summary>
        /// Gets or sets the sport discipline for the personal record.
        /// </summary>
        public string Sport { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the benchmark category such as Best 5K+ Pace or Longest Distance.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the evaluation window label such as 90-Day, Yearly, or All-Time.
        /// </summary>
        public string WindowLabel { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the human-readable formatted performance value.
        /// </summary>
        public string FormattedValue { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the numeric metric used for ranking records.
        /// </summary>
        public double RawSortMetric {
            get; set;
        }

        /// <summary>
        /// Gets or sets the date on which the personal record was achieved.
        /// </summary>
        public DateTime AchievedDate {
            get; set;
        }

        /// <summary>
        /// Gets or sets the unique key linking back to the source workout entry.
        /// </summary>
        public string WorkoutKey { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a logged soreness or injury entry recorded on the interactive body diagram.
    /// </summary>
    public class PainLogEntry {
        /// <summary>
        /// Gets or sets the unique identifier for the pain log entry.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the date the pain or soreness was recorded.
        /// </summary>
        public DateTime Date {
            get; set;
        }

        /// <summary>
        /// Gets or sets the anatomical body region name.
        /// </summary>
        public string BodyRegion { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the subjective pain severity from 1 (mild) to 10 (severe).
        /// </summary>
        public int Severity {
            get; set;
        }

        /// <summary>
        /// Gets or sets optional athlete notes describing symptoms or triggers.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
