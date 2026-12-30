// ============================================================================
// File:        GarminReader.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 19, 2026
// Description: Defines the WorkoutSummary data model and GarminFitReader static
//              decoder class. Recursively scans directories for Garmin .FIT
//              activity files, extracts session-level metrics (distance, pace,
//              heart rate, cadence, ascent, calories, training effect), and
//              normalizes parent/sub-sport names such as Strength Training.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial FIT file parser and WorkoutSummary model.
// 2026-12-19   Christina Austin  Mapped Training sub-sports to Strength Training
//                                and added full XML documentation comments.
// ============================================================================
using System;
using System.Collections.Generic;
using System.IO;
using Dynastream.Fit;
using File = System.IO.File;
using DateTime = System.DateTime;

namespace SpartanMetrics {

    /// <summary>
    /// Represents a summarized workout session parsed from a Garmin FIT activity file.
    /// </summary>
    public class WorkoutSummary {

        /// <summary>
        /// Gets or sets the source FIT file name.
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the full file path to the source FIT file.
        /// </summary>
        public string FullFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the local start date and time of the workout.
        /// </summary>
        public DateTime Date {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the normalized sport category name (e.g., Running, Cycling, Swimming, Walking, Strength Training).
        /// </summary>
        public string Sport { get; set; } = "Unknown";

        /// <summary>
        /// Gets or sets the total workout distance in miles.
        /// </summary>
        public double DistanceMiles {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the active timer duration of the workout.
        /// </summary>
        public TimeSpan Duration {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the average pace in decimal minutes per mile.
        /// </summary>
        public double AvgPaceMinPerMile {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the average moving speed in miles per hour.
        /// </summary>
        public double AvgSpeedMph {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the average heart rate in beats per minute.
        /// </summary>
        public int AvgHeartRate {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum heart rate recorded in beats per minute.
        /// </summary>
        public int MaxHeartRate {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the average cadence (steps per minute for running, RPM for cycling).
        /// </summary>
        public int AvgCadence {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the total elevation gain in feet.
        /// </summary>
        public int TotalAscentFeet {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the total calories burned during the workout.
        /// </summary>
        public int Calories {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Garmin Aerobic Training Effect score (0.0 to 5.0).
        /// </summary>
        public double AerobicTrainingEffect {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the platform source of the workout ("Garmin" or "Strava").
        /// </summary>
        public string Source {
            get;
            set;
        } = "Garmin";

        /// <summary>
        /// Gets or sets the unique Strava activity ID when <see cref="Source"/> is "Strava".
        /// </summary>
        public string StravaActivityId {
            get;
            set;
        } = string.Empty;

        /// <summary>
        /// Gets or sets the unique Garmin Connect activity ID when synced from the Garmin Personal API.
        /// </summary>
        public string GarminActivityId {
            get;
            set;
        } = string.Empty;

        /// <summary>
        /// Gets the workout duration formatted as HH:mm:ss.
        /// </summary>
        public string FormattedDuration => $"{(int)Duration.TotalHours:D2}:{Duration.Minutes:D2}:{Duration.Seconds:D2}";

        /// <summary>
        /// Gets the formatted speed or pace string using Imperial units by default.
        /// </summary>
        public string FormattedPace => FormatPace(false);

        /// <summary>
        /// Formats the workout speed or pace in either Imperial (mph, /100yd, /mi)
        /// or Metric (km/h, /100m, /km) units based on the sport.
        /// </summary>
        /// <param name="isMetric"><see langword="true"/> for Metric units; <see langword="false"/> for Imperial units.</param>
        /// <returns>A formatted speed or pace string, or <c>"--"</c> if distance or duration is zero.</returns>
        public string FormatPace(bool isMetric) {
            if(DistanceMiles <= 0 || Duration.TotalSeconds <= 0)
                return "--";

            double distanceKm = DistanceMiles * 1.609344;

            // Display speed in km/h (Metric) or mph (Imperial) for Cycling workouts
            if(Sport.Equals("Cycling", StringComparison.OrdinalIgnoreCase)) {
                if(isMetric) {
                    double kmh = distanceKm / Duration.TotalHours;
                    return $"{kmh:F1} km/h";
                }
                double mph = AvgSpeedMph > 0
                ? AvgSpeedMph
                : DistanceMiles / Duration.TotalHours;
                return $"{mph:F1} mph";
            }

            // Display pace per 100 meters (Metric) or per 100 yards (Imperial) for Swimming workouts
            if(Sport.Equals("Swimming", StringComparison.OrdinalIgnoreCase)) {
                double totalSwimUnits = isMetric
                ? DistanceMiles * 1609.344
                : DistanceMiles * 1760.0;

                if(totalSwimUnits <= 0)
                    return "--";

                double secPer100 = Duration.TotalSeconds / (totalSwimUnits / 100.0);
                TimeSpan swimPace = TimeSpan.FromSeconds(secPer100);
                string unitLabel = isMetric ? "/100m" : "/100yd";
                return $"{(int)swimPace.TotalMinutes}:{swimPace.Seconds:D2} {unitLabel}";
            }

            // Display mm:ss /km (Metric) or mm:ss /mi (Imperial) for Running, Walking, and Hiking

            double paceMinutes = isMetric
                        ? Duration.TotalMinutes / distanceKm
                        : (AvgPaceMinPerMile > 0 ? AvgPaceMinPerMile : Duration.TotalMinutes / DistanceMiles);

            if(paceMinutes <= 0 || paceMinutes > 60)
                return "--";

            int mins = (int)paceMinutes;
            int secs = (int)Math.Round((paceMinutes - mins) * 60);

            if(secs == 60) {
                mins++;
                secs = 0;
            }

            return isMetric ? $"{mins}:{secs:D2} /km" : $"{mins}:{secs:D2} /mi";
        }
    }

    /// <summary>
    /// Provides methods for reading and decoding Garmin FIT activity files from disk.
    /// </summary>
    public static class GarminFitReader {

        /// <summary>
        /// Recursively scans a directory for valid Garmin FIT files and parses their session summaries.
        /// </summary>
        /// <param name="folderPath">The root directory path containing Garmin FIT files.</param>
        /// <returns>A List of WorkoutSummary of <see cref="WorkoutSummary"/> objects sorted newest first.</returns>
        public static List<WorkoutSummary> LoadFolder(string folderPath) {
            var results = new List<WorkoutSummary>();
            string[] fitFiles = Directory.GetFiles(folderPath, "*.fit", SearchOption.AllDirectories);

            foreach(string file in fitFiles) {
                try {
                    WorkoutSummary? summary = ParseFitFile(file);

                    results.Add(summary);
                }
                catch {
                    // Skip corrupted or non-activity FIT files (e.g., device settings or monitoring files)
                }
            }

            results.Sort((first, second) => second.Date.CompareTo(first.Date));
            return results;
        }

        /// <summary>
        /// Decodes lap-by-lap split messages and GPS/altitude record messages for a specific FIT file on demand.
        /// </summary>
        /// <param name="filePath">The full path to the Garmin FIT activity file.</param>
        /// <returns>A <see cref="WorkoutDetails"/> object containing all laps and GPS trackpoints.</returns>
        public static WorkoutDetails LoadWorkoutDetails(string filePath) {
            if(!File.Exists(filePath))
                return new WorkoutDetails();

            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return LoadWorkoutDetails(fileStream);
        }

        /// <summary>
        /// Decodes lap-by-lap split messages and GPS/altitude record messages directly from an open FIT stream in memory.
        /// </summary>
        /// <param name="fitStream">A readable stream positioned at the beginning of valid FIT data.</param>
        /// <returns>A <see cref="WorkoutDetails"/> object containing all laps and GPS trackpoints.</returns>
        public static WorkoutDetails LoadWorkoutDetails(Stream fitStream) {
            var details = new WorkoutDetails();
            var decoder = new Decode();
            var broadcaster = new MesgBroadcaster();

            if(!decoder.IsFIT(fitStream) || !decoder.CheckIntegrity(fitStream))
                return details;

            fitStream.Position = 0;
            const double SemicirclesToDegrees = 180.0 / 2147483648.0;
            int lapCounter = 1;

            broadcaster.LapMesgEvent += (sender, eventArgs) => {
                var lap = (LapMesg)eventArgs.mesg;
                double meters = lap.GetTotalDistance() ?? 0;
                double seconds = lap.GetTotalTimerTime() ?? 0;
                double miles = meters * 0.000621371;
                double pace = miles > 0 ? (seconds / 60.0) / miles : 0;

                details.Laps.Add(new WorkoutLap {
                    LapNumber = lapCounter++,
                    DistanceMiles = Math.Round(miles, 2),
                    Duration = TimeSpan.FromSeconds(seconds),
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgHeartRate = lap.GetAvgHeartRate() ?? 0,
                    MaxHeartRate = lap.GetMaxHeartRate() ?? 0,
                    AscentFeet = (int)Math.Round((lap.GetTotalAscent() ?? 0) * 3.28084)
                });
            };

            broadcaster.RecordMesgEvent += (sender, eventArgs) => {
                var record = (RecordMesg)eventArgs.mesg;
                int? rawLat = record.GetPositionLat();
                int? rawLon = record.GetPositionLong();
                float? rawAlt = record.GetEnhancedAltitude() ?? record.GetAltitude();
                float? rawDist = record.GetDistance();
                float? rawSpeed = record.GetEnhancedSpeed() ?? record.GetSpeed();
                byte? rawHr = record.GetHeartRate();

                if(rawLat.HasValue && rawLon.HasValue) {
                    double mph = (rawSpeed ?? 0) * 2.236936;
                    double pace = mph > 0.5 ? 60.0 / mph : 0;

                    details.TrackPoints.Add(new GpsPoint {
                        Latitude = rawLat.Value * SemicirclesToDegrees,
                        Longitude = rawLon.Value * SemicirclesToDegrees,
                        CumulativeMiles = Math.Round((rawDist ?? 0) * 0.000621371, 3),
                        AltitudeFeet = Math.Round((rawAlt ?? 0) * 3.28084, 1),
                        HeartRate = rawHr ?? 0,
                        PaceMinPerMile = Math.Round(pace, 2)
                    });
                }
            };

            decoder.MesgEvent += broadcaster.OnMesg;
            decoder.Read(fitStream);
            return details;
        }

        /// <summary>
        /// Decodes a single Garmin FIT file and extracts its primary session message metrics.
        /// </summary>
        /// <param name="filePath">The full file path to the FIT file.</param>
        /// <returns>A populated <see cref="WorkoutSummary"/>, or <c>null</c> if the file is invalid or contains no session.</returns>
        private static WorkoutSummary? ParseFitFile(string filePath) {
            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var decoder = new Decode();
            var broadcaster = new MesgBroadcaster();

            if(!decoder.IsFIT(fileStream))
                return null;

            fileStream.Position = 0;
            WorkoutSummary? workout = null;

            broadcaster.SessionMesgEvent += (sender, eventArgs) => {
                var session = (SessionMesg)eventArgs.mesg;
                DateTime startTime = session.GetStartTime()?.GetDateTime().ToLocalTime() ?? DateTime.MinValue;
                double meters = session.GetTotalDistance() ?? 0;
                double seconds = session.GetTotalTimerTime() ?? 0;
                double miles = meters * 0.000621371;
                double mph = seconds > 0 ? miles / (seconds / 3600.0) : 0;
                double pace = miles > 0 ? (seconds / 60.0) / miles : 0;

                string rawSport = session.GetSport()?.ToString() ?? "Other";
                string subSport = session.GetSubSport()?.ToString() ?? "Generic";
                string sportName = NormalizeSportName(rawSport, subSport);

                int rawCadence = session.GetAvgCadence() ?? 0;
                int cadence = sportName.Equals("Running", StringComparison.OrdinalIgnoreCase)
                ? rawCadence * 2
                : rawCadence;

                workout = new WorkoutSummary {
                    FileName = Path.GetFileName(filePath),
                    FullFilePath = filePath,
                    Date = startTime,
                    Sport = sportName,
                    DistanceMiles = Math.Round(miles, 2),
                    Duration = TimeSpan.FromSeconds(seconds),
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = session.GetAvgHeartRate() ?? 0,
                    MaxHeartRate = session.GetMaxHeartRate() ?? 0,
                    AvgCadence = cadence,
                    TotalAscentFeet = (int)Math.Round((session.GetTotalAscent() ?? 0) * 3.28084),
                    Calories = session.GetTotalCalories() ?? 0,
                    AerobicTrainingEffect = Math.Round(session.GetTotalTrainingEffect() ?? 0, 1)
                };
            };

            decoder.MesgEvent += broadcaster.OnMesg;
            decoder.Read(fileStream);
            return workout;
        }

        /// <summary>
        /// Represents a single lap or auto-lap split extracted from a Garmin FIT activity file.
        /// </summary>
        public class WorkoutLap {

            /// <summary>
            /// Gets or sets the 1-based lap sequence number.
            /// </summary>
            public int LapNumber {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the lap distance in miles.
            /// </summary>
            public double DistanceMiles {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the active duration of the lap.
            /// </summary>
            public TimeSpan Duration {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the average pace during the lap in decimal minutes per mile.
            /// </summary>
            public double AvgPaceMinPerMile {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the average heart rate during the lap in beats per minute.
            /// </summary>
            public int AvgHeartRate {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the maximum heart rate during the lap in beats per minute.
            /// </summary>
            public int MaxHeartRate {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the total elevation gain during the lap in feet.
            /// </summary>
            public int AscentFeet {
                get;
                set;
            }

            /// <summary>
            /// Gets the lap duration formatted as mm:ss or HH:mm:ss.
            /// </summary>
            public string FormattedDuration => Duration.TotalHours >= 1
            ? $"{(int)Duration.TotalHours:D2}:{Duration.Minutes:D2}:{Duration.Seconds:D2}"
            : $"{Duration.Minutes:D2}:{Duration.Seconds:D2}";

            /// <summary>
            /// Gets the lap pace formatted as mm:ss /mi, or "--" when distance is zero.
            /// </summary>
            public string FormattedPace => AvgPaceMinPerMile > 0 && AvgPaceMinPerMile < 60
            ? $"{(int)AvgPaceMinPerMile}:{(int)((AvgPaceMinPerMile % 1) * 60):D2} /mi"
            : "--";
        }

        /// <summary>
        /// Represents a single timestamped GPS coordinate, altitude, heart rate, and pace sample from a Garmin FIT record message.
        /// </summary>
        public class GpsPoint {

            /// <summary>
            /// Gets or sets the latitude in decimal degrees.
            /// </summary>
            public double Latitude {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the longitude in decimal degrees.
            /// </summary>
            public double Longitude {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the cumulative distance from the start of the activity in miles.
            /// </summary>
            public double CumulativeMiles {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the altitude in feet above sea level.
            /// </summary>
            public double AltitudeFeet {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the instantaneous heart rate in beats per minute.
            /// </summary>
            public int HeartRate {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the instantaneous pace in decimal minutes per mile.
            /// </summary>
            public double PaceMinPerMile {
                get;
                set;
            }
        }

        /// <summary>
        /// Holds detailed lap splits and GPS trackpoint series for a single workout file.
        /// </summary>
        public class WorkoutDetails {

            /// <summary>
            /// Gets or sets the ordered List of WorkoutSummary of lap splits for the workout.
            /// </summary>
            public List<WorkoutLap> Laps { get; set; } = new();

            /// <summary>
            /// Gets or sets the ordered List of WorkoutSummary of GPS and elevation trackpoints for the workout.
            /// </summary>
            public List<GpsPoint> TrackPoints { get; set; } = new();
        }

        /// <summary>
        /// Maps Garmin's raw sport and sub-sport enum strings into user-friendly display labels.
        /// </summary>
        /// <param name="rawSport">The primary sport name from the FIT session message.</param>
        /// <param name="subSport">The secondary sub-sport name from the FIT session message.</param>
        /// <returns>A readable sport display string.</returns>
        private static string NormalizeSportName(string rawSport, string subSport) {
            if(rawSport.Equals("Training", StringComparison.OrdinalIgnoreCase)) {
                return subSport.Equals("Generic", StringComparison.OrdinalIgnoreCase)
                ? "Strength Training"
                : subSport switch {
                    "StrengthTraining" => "Strength Training",
                    "FlexibilityTraining" => "Mobility / Stretching",
                    "CardioTraining" => "Cardio Training",
                    _ => subSport
                };
            }

            return rawSport;
        }
    }
}

