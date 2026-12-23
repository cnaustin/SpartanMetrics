// ============================================================================
// File:        StravaArchiveImporter.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Provides StravaArchiveImporter to parse workout summaries from
//              Strava bulk export ZIP archives or standalone activities.csv
//              files into WorkoutSummary records with RFC-4180 multi-line CSV
//              support, unit normalization, and sport category mapping.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-20   Christina Austin  Initial Strava CSV/ZIP bulk export importer
//                                and full XML documentation comments.
// 2026-12-21   Christina Austin  Replaced line-based ReadLine with stateful
//                                RFC-4180 record reader to handle multi-line
//                                quoted workout descriptions cleanly.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace SpartanMetrics {

    /// <summary>
    /// Imports workout summaries from a Strava bulk export ZIP archive or standalone <c>activities.csv</c> file.
    /// </summary>
    public static class StravaArchiveImporter {

        /// <summary>
        /// Reads and parses workout activities from either a Strava <c>.zip</c> export archive or an <c>activities.csv</c> file.
        /// </summary>
        /// <param name="filePath">The full file path to the Strava <c>.zip</c> archive or <c>.csv</c> export file.</param>
        /// <returns>A List of WorkoutSummary of <see cref="WorkoutSummary"/> objects parsed from the export file.</returns>
        public static List<WorkoutSummary> ImportFromFile(string filePath) {
            if(filePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) {
                using ZipArchive archive = ZipFile.OpenRead(filePath);
                ZipArchiveEntry? csvEntry = archive.GetEntry("activities.csv");
                if(csvEntry == null)
                    return new List<WorkoutSummary>();

                using Stream stream = csvEntry.Open();
                using var reader = new StreamReader(stream);
                return ParseActivitiesCsv(reader);
            }

            using var fileReader = new StreamReader(filePath);
            return ParseActivitiesCsv(fileReader);
        }

        /// <summary>
        /// Parses complete RFC-4180 records from a Strava <c>activities.csv</c> stream into normalized
        /// <see cref="WorkoutSummary"/> records.
        /// </summary>
        /// <param name="reader">The <see cref="TextReader"/> positioned at the start of <c>activities.csv</c>.</param>
        /// <returns>A List of WorkoutSummary of populated <see cref="WorkoutSummary"/> instances.</returns>
        private static List<WorkoutSummary> ParseActivitiesCsv(TextReader reader) {
            var results = new List<WorkoutSummary>();
            List<string>? headers = ReadNextCsvRecord(reader);
            if(headers == null || headers.Count == 0)
                return results;

            int idxId = FindColumn(headers, "Activity ID");
            int idxDate = FindColumn(headers, "Activity Date");
            int idxType = FindColumn(headers, "Activity Type");
            int idxDistance = FindColumn(headers, "Distance");
            int idxMovingTime = FindColumn(headers, "Moving Time");
            int idxElapsedTime = FindColumn(headers, "Elapsed Time");
            int idxElevation = FindColumn(headers, "Elevation Gain");
            int idxAvgHr = FindColumn(headers, "Average Heart Rate");
            int idxMaxHr = FindColumn(headers, "Max Heart Rate");
            int idxCadence = FindColumn(headers, "Average Cadence");
            int idxCalories = FindColumn(headers, "Calories");

            List<string>? cols;
            while((cols = ReadNextCsvRecord(reader)) != null) {
                if(cols.Count < 4)
                    continue;

                string stravaId = GetCol(cols, idxId);
                string rawDate = GetCol(cols, idxDate);
                if(string.IsNullOrWhiteSpace(stravaId) || string.IsNullOrWhiteSpace(rawDate))
                    continue;

                if(!DateTime.TryParse(rawDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime parsedUtc) &&
                   !DateTime.TryParse(rawDate, out parsedUtc)) {
                    continue;
                }

                DateTime localDate = parsedUtc.Kind == DateTimeKind.Utc ? parsedUtc.ToLocalTime() : parsedUtc;
                string sportName = NormalizeStravaSport(GetCol(cols, idxType));

                double rawDist = ParseDouble(GetCol(cols, idxDistance));
                // Strava CSV Distance is reported in kilometers (or meters in older exports if > 500)
                double miles = rawDist > 500 ? rawDist * 0.000621371 : rawDist * 0.621371;

                double seconds = ParseDouble(GetCol(cols, idxMovingTime));
                if(seconds <= 0)
                    seconds = ParseDouble(GetCol(cols, idxElapsedTime));

                double mph = seconds > 0 ? miles / (seconds / 3600.0) : 0;
                double pace = miles > 0 ? (seconds / 60.0) / miles : 0;
                double elevMeters = ParseDouble(GetCol(cols, idxElevation));

                int avgHr = (int)Math.Round(ParseDouble(GetCol(cols, idxAvgHr)));
                int maxHr = (int)Math.Round(ParseDouble(GetCol(cols, idxMaxHr)));
                int rawCadence = (int)Math.Round(ParseDouble(GetCol(cols, idxCadence)));
                int cadence = sportName.Equals("Running", StringComparison.OrdinalIgnoreCase) ? rawCadence * 2 : rawCadence;
                int calories = (int)Math.Round(ParseDouble(GetCol(cols, idxCalories)));

                results.Add(new WorkoutSummary {
                    Source = "Strava",
                    StravaActivityId = stravaId,
                    FileName = $"Strava #{stravaId}",
                    FullFilePath = string.Empty,
                    Date = localDate,
                    Sport = sportName,
                    DistanceMiles = Math.Round(miles, 2),
                    Duration = TimeSpan.FromSeconds(seconds),
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = avgHr,
                    MaxHeartRate = maxHr,
                    AvgCadence = cadence,
                    TotalAscentFeet = (int)Math.Round(elevMeters * 3.28084),
                    Calories = calories,
                    AerobicTrainingEffect = 0
                });
            }

            return results;
        }

        /// <summary>
        /// Reads the next complete RFC-4180 CSV record from &lt;paramref name="reader"/>, keeping newlines
        /// inside double-quoted fields intact so multi-line descriptions never split into false rows.
        /// </summary>
        /// <param name="reader">The underlying CSV text stream.</param>
        /// <returns>A List of WorkoutSummary of unquoted field values for the next record, or <see langword="null"/> at EOF.</returns>
        private static List<string>? ReadNextCsvRecord(TextReader reader) {
            var fields = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;
            int ch;

            while((ch = reader.Read()) != -1) {
                char c = (char)ch;
                if(inQuotes) {
                    if(c == '"') {
                        if(reader.Peek() == '"') {
                            current.Append('"');
                            reader.Read();
                        }
                        else {
                            inQuotes = false;
                        }
                    }
                    else {
                        current.Append(c);
                    }
                }
                else if(c == '"') {
                    inQuotes = true;
                }
                else if(c == ',') {
                    fields.Add(current.ToString());
                    current.Clear();
                }
                else if(c == '\r') {
                    if(reader.Peek() == '\n')
                        reader.Read();
                    fields.Add(current.ToString());
                    if(fields.All(string.IsNullOrWhiteSpace)) {
                        fields.Clear();
                        current.Clear();
                        continue;
                    }
                    return fields;
                }
                else if(c == '\n') {
                    fields.Add(current.ToString());
                    if(fields.All(string.IsNullOrWhiteSpace)) {
                        fields.Clear();
                        current.Clear();
                        continue;
                    }
                    return fields;
                }
                else {
                    current.Append(c);
                }
            }

            if(current.Length > 0 || fields.Count > 0) {
                fields.Add(current.ToString());
                if(!fields.All(string.IsNullOrWhiteSpace))
                    return fields;
            }

            return null;
        }

        /// <summary>
        /// Finds the zero-based column index matching the specified header name (case-insensitive).
        /// </summary>
        /// <param name="headers">The parsed List of WorkoutSummary of CSV header names.</param>
        /// <param name="name">The target column header name to locate.</param>
        /// <returns>The matching column index, or <c>-1</c> if not found.</returns>
        private static int FindColumn(List<string> headers, string name) {
            for(int i = 0; i < headers.Count; i++) {
                if(headers[i].Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
        /// 
        /// Safely retrieves and trims a column value by index from a parsed CSV row.
        /// 
        /// The List of WorkoutSummary of column values for the current CSV row.
        /// The zero-based column index.
        /// The trimmed string value, or  if out of range.
        private static string GetCol(List<string> cols, int index) =>
        index >= 0 && index < cols.Count ? cols[index].Trim() : string.Empty;
        /// 
        /// Parses a numeric string using invariant culture formatting, returning 0 if empty or invalid.
        /// 
        /// The raw numeric text from the CSV cell.
        /// The parsed  value, or 0 on failure.
        private static double ParseDouble(string text) =>
        double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) ? val : 0;
        /// 
        /// Maps Strava's activity type names to the standardized sport categories used across SpartanMetrics.
        /// 
        /// The raw activity type string from Strava's CSV export.
        /// A normalized sport display name (e.g., Running, Cycling, Swimming, Walking, Strength Training).
        private static string NormalizeStravaSport(string rawSport) {
            return rawSport switch {
                "Run" or "Trail Run" or "Virtual Run" => "Running",
                "Ride" or "Virtual Ride" or "Gravel Ride" or "Mountain Bike Ride" or "E-Bike Ride" => "Cycling",
                "Swim" => "Swimming",
                "Walk" => "Walking",
                "Hike" => "Hiking",
                "Weight Training" or "Workout" => "Strength Training",
                "Alpine Ski" or "Backcountry Ski" or "Nordic Ski" or "Snowboard" => "Skiing / Snowboarding",
                "Kayaking" or "Rowing" or "Canoeing" or "Stand Up Paddling" => "Kayaking / Paddling",
                _ => string.IsNullOrWhiteSpace(rawSport) ? "Other" : rawSport
            };
        }
    }
}




