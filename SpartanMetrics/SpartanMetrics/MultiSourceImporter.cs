// ============================================================================
// File:        MultiSourceImporter.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Imports endurance workouts from Zwift, Wahoo KICKR, Apple Watch,
//              Oura Ring, and Polar via binary .FIT manufacturer auto-detection,
//              Oura Cloud API v2 JSON, Polar Flow TCX XML, and Apple Health XML.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Aligned object initializers with WorkoutSummary.
// 2026-12-23   Christina Austin  Added full telemetry extraction (Pace, Speed,
//                                Max HR, Cadence, Ascent, Aerobic TE, Calories)
//                                across FIT, Oura JSON, Polar TCX, and Apple XML.
// ============================================================================
using Dynastream.Fit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SpartanMetrics {

    /// <summary>
    /// Imports endurance workouts from Zwift, Wahoo KICKR, Apple Watch, Oura Ring, and Polar
    /// using .FIT manufacturer auto-detection, Oura Cloud v2 JSON, Polar TCX, and Apple Health XML.
    /// </summary>
    public static class MultiSourceImporter {
        private const double MetersPerMile = 1609.344;
        private const double FeetPerMeter = 3.28084;
        private const ushort AppleManufacturerId = 255;

        /// <summary>
        /// Scans a local folder recursively and imports all .FIT files with automatic manufacturer-based Source tagging.
        /// </summary>
        /// <param name="folderPath">Directory path containing .FIT files.</param>
        /// <param name="fallbackSource">Default Source label if manufacturer cannot be inferred.</param>
        /// <returns>A List of WorkoutSummary of parsed <see cref="WorkoutSummary"/> objects.</returns>
        public static List<WorkoutSummary> ImportFitFolder(string folderPath, string fallbackSource = "FIT Import") {
            List<WorkoutSummary> results = new();

            if(string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return results;

            // Recursively scan all subdirectories for binary .FIT workout files
            string[] fitFiles = Directory.GetFiles(folderPath, "*.fit", SearchOption.AllDirectories);

            foreach(string filePath in fitFiles) {
                WorkoutSummary? record = ImportSingleFitFile(filePath, fallbackSource);

                if(record != null)
                    results.Add(record);
            }

            return results;
        }

        /// <summary>
        /// Decodes a single binary .FIT file and assigns Source from <see cref="FileIdMesg.GetManufacturer"/>.
        /// </summary>
        /// <param name="filePath">Full file path to the binary .FIT file.</param>
        /// <param name="fallbackSource">Fallback Source label when manufacturer ID is unrecognized.</param>
        /// <returns>A populated <see cref="WorkoutSummary"/> if valid; otherwise, <see langword="null"/>.</returns>
        public static WorkoutSummary? ImportSingleFitFile(string filePath, string fallbackSource = "FIT Import") {
            if(string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
                return null;

            using FileStream stream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            Decode decoder = new();
            MesgBroadcaster broadcaster = new();

            ushort manufacturerId = 0;
            SessionMesg? capturedSession = null;

            // Capture manufacturer ID from FileIdMesg to identify Zwift, Wahoo, Apple, or Polar
            broadcaster.FileIdMesgEvent += (sender, e) => {
                if(e.mesg is FileIdMesg fileId && fileId.GetManufacturer().HasValue)
                    manufacturerId = fileId.GetManufacturer()!.Value;
            };

            // Capture the primary session summary message
            broadcaster.SessionMesgEvent += (sender, e) => {
                if(e.mesg is SessionMesg session && capturedSession == null)
                    capturedSession = session;
            };

            decoder.MesgEvent += broadcaster.OnMesg;
            bool decoded = decoder.Read(stream);

            if(!decoded || capturedSession == null)
                return null;

            string detectedSource = ResolveManufacturerSource(manufacturerId, filePath, fallbackSource);
            System.DateTime localStart = capturedSession.GetStartTime() != null
            ? capturedSession.GetStartTime().GetDateTime().ToLocalTime()
            : System.IO.File.GetCreationTime(filePath);

            double durationSec = capturedSession.GetTotalTimerTime() ?? capturedSession.GetTotalElapsedTime() ?? 0f;
            double distanceMeters = capturedSession.GetTotalDistance() ?? 0f;
            double miles = distanceMeters / MetersPerMile;
            double pace = miles > 0 && durationSec > 0 ? (durationSec / 60.0) / miles : 0;
            double mph = durationSec > 0 ? miles / (durationSec / 3600.0) : 0;

            int avgHr = capturedSession.GetAvgHeartRate() ?? 0;
            int maxHr = capturedSession.GetMaxHeartRate() ?? 0;
            int avgCadence = capturedSession.GetAvgCadence() ?? 0;
            int ascentFeet = (int)Math.Round((capturedSession.GetTotalAscent() ?? 0) * FeetPerMeter);
            int calories = capturedSession.GetTotalCalories() ?? 0;
            double aerobicTe = Math.Round(capturedSession.GetTotalTrainingEffect() ?? 0, 1);
            string sportName = MapFitSport(capturedSession.GetSport());

            return new WorkoutSummary {
                FileName = Path.GetFileName(filePath),
                Date = localStart,
                Sport = sportName,
                Source = detectedSource,
                DistanceMiles = Math.Round(miles, 3),
                Duration = TimeSpan.FromSeconds(durationSec),
                AvgPaceMinPerMile = Math.Round(pace, 2),
                AvgSpeedMph = Math.Round(mph, 2),
                AvgHeartRate = avgHr,
                MaxHeartRate = maxHr,
                AvgCadence = avgCadence,
                TotalAscentFeet = ascentFeet,
                Calories = calories,
                AerobicTrainingEffect = aerobicTe,
                FullFilePath = filePath
            };
        }

        /// <summary>
        /// Maps a FIT Manufacturer ID or folder path hint to the canonical SpartanMetrics Source label.
        /// </summary>
        /// <param name="manufacturerId">ANT+/FIT manufacturer identifier from <see cref="FileIdMesg"/>.</param>
        /// <param name="filePath">Source file path used for folder-name fallback hints.</param>
        /// <param name="fallbackSource">Default Source label if no match is found.</param>
        /// <returns>Canonical Source string.</returns>
        public static string ResolveManufacturerSource(ushort manufacturerId, string filePath, string fallbackSource) {
            if(manufacturerId == Manufacturer.Zwift)
                return "Zwift";

            if(manufacturerId == Manufacturer.WahooFitness)
                return "Wahoo KICKR";

            if(manufacturerId == AppleManufacturerId)
                return "Apple Watch";

            if(manufacturerId == Manufacturer.PolarElectro)
                return "Polar";

            if(manufacturerId == Manufacturer.Garmin || manufacturerId == Manufacturer.Dynastream)
                return "Garmin";

            // Fall back to matching platform keywords in the directory or file name
            string lowerPath = (filePath ?? string.Empty).ToLowerInvariant();

            if(lowerPath.Contains("zwift"))
                return "Zwift";

            if(lowerPath.Contains("wahoo") || lowerPath.Contains("kickr"))
                return "Wahoo KICKR";

            if(lowerPath.Contains("apple") || lowerPath.Contains("healthfit"))
                return "Apple Watch";

            if(lowerPath.Contains("polar"))
                return "Polar";

            return fallbackSource;
        }

        /// <summary>
        /// Parses Oura Cloud API v2 workout JSON into normalized <see cref="WorkoutSummary"/> items.
        /// </summary>
        /// <param name="jsonPayload">JSON string containing an array or a root <c>data</c> array of Oura workout objects.</param>
        /// <returns>A List of WorkoutSummary of parsed Oura workout summaries.</returns>
        public static List<WorkoutSummary> ParseOuraWorkoutsJson(string jsonPayload) {
            List<WorkoutSummary> results = new();

            if(string.IsNullOrWhiteSpace(jsonPayload))
                return results;

            using JsonDocument doc = JsonDocument.Parse(jsonPayload);
            JsonElement root = doc.RootElement;
            JsonElement dataArray = root.ValueKind == JsonValueKind.Array
            ? root
            : (root.TryGetProperty("data", out JsonElement dataProp) ? dataProp : default);

            if(dataArray.ValueKind != JsonValueKind.Array)
                return results;

            foreach(JsonElement item in dataArray.EnumerateArray()) {
                string activityRaw = item.TryGetProperty("activity", out JsonElement actProp) ? (actProp.GetString() ?? "Workout") : "Workout";

                if(!item.TryGetProperty("start_datetime", out JsonElement startProp) ||
                    !DateTimeOffset.TryParse(startProp.GetString(), out DateTimeOffset startDto))
                    continue;

                TimeSpan duration = TimeSpan.Zero;

                if(item.TryGetProperty("end_datetime", out JsonElement endProp) &&
                    DateTimeOffset.TryParse(endProp.GetString(), out DateTimeOffset endDto))
                    duration = endDto > startDto ? endDto - startDto : TimeSpan.Zero;
                double distanceMeters = GetJsonDouble(item, "distance");
                double miles = distanceMeters / MetersPerMile;
                double seconds = duration.TotalSeconds;
                double pace = miles > 0 && seconds > 0 ? (seconds / 60.0) / miles : 0;
                double mph = seconds > 0 ? miles / (seconds / 3600.0) : 0;
                int avgHr = (int)Math.Round(GetJsonDouble(item, "average_heart_rate"));
                int maxHr = (int)Math.Round(GetJsonDouble(item, "max_heart_rate"));
                int cadence = (int)Math.Round(GetJsonDouble(item, "average_cadence"));
                int ascentFeet = (int)Math.Round(GetJsonDouble(item, "elevation_gain") * FeetPerMeter);
                int calories = (int)Math.Round(GetJsonDouble(item, "calories"));
                double aerobicTe = Math.Round(GetJsonDouble(item, "aerobic_training_effect"), 1);
                results.Add(new WorkoutSummary {
                    Date = startDto.LocalDateTime,
                    Sport = NormalizeActivityLabel(activityRaw),
                    Source = "Oura",
                    DistanceMiles = Math.Round(miles, 3),
                    Duration = duration,
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = avgHr,
                    MaxHeartRate = maxHr,
                    AvgCadence = cadence,
                    TotalAscentFeet = ascentFeet,
                    Calories = calories,
                    AerobicTrainingEffect = aerobicTe
                });
            }

            return results;
        }

        /// <summary>
        /// Fetches workouts from Oura Cloud API v2 using a Personal Access Token.
        /// Oura Personal Access Token bearer string.
        /// Inclusive start date for workout query.
        /// Inclusive end date for workout query.
        /// Optional  for offline unit testing.
        /// A task resolving to a List of WorkoutSummary of parsed Oura workout summaries.
        /// </summary>
        public static async Task<List<WorkoutSummary>> FetchOuraWorkoutsAsync(
            string personalAccessToken,
            System.DateTime startDate,
            System.DateTime endDate,
            HttpMessageHandler? mockHandler = null) {
            if(string.IsNullOrWhiteSpace(personalAccessToken))
                return new List<WorkoutSummary>();

            using HttpClient client = mockHandler != null ? new HttpClient(mockHandler, disposeHandler: false) : new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", personalAccessToken.Trim());
            string ouraHost = string.Join(".", "api", "ouraring", "com");
            string query = $"start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}";
            Uri requestUri = new UriBuilder("https", ouraHost, -1, "v2/usercollection/workout") { Query = query }.Uri;
            HttpResponseMessage response = await client.GetAsync(requestUri);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return ParseOuraWorkoutsJson(json);
        }

        /// <summary>
        /// Parses a Polar Flow TCX XML workout export into normalized <see cref="WorkoutSummary"/> items,
        /// matching elements by local XML name so both v1 and v2 TCX schemas import reliably.
        /// </summary>
        /// <param name="tcxXmlContent">Raw XML string from a Polar Flow .TCX export file.</param>
        /// <returns>A list of parsed Polar workout summaries.</returns>
        public static List<WorkoutSummary> ParsePolarTcxXml(string tcxXmlContent) {
            List<WorkoutSummary> results = new();

            if(string.IsNullOrWhiteSpace(tcxXmlContent))
                return results;

            XDocument doc = XDocument.Parse(tcxXmlContent);

            foreach(XElement activity in doc.Descendants().Where(e => e.Name.LocalName == "Activity")) {
                string sportAttr = activity.Attribute("Sport")?.Value ?? "Other";
                string? idText = activity.Elements().FirstOrDefault(e => e.Name.LocalName == "Id")?.Value;

                if(!DateTimeOffset.TryParse(idText, out DateTimeOffset startDto))
                    continue;

                string sportName = NormalizeActivityLabel(sportAttr);
                double totalSeconds = 0;
                double totalMeters = 0;
                double totalCalories = 0;
                List<double> lapAvgHrs = new();
                List<double> lapMaxHrs = new();
                List<double> lapCadences = new();

                // Aggregate lap totals for time, distance, calories, heart rate, and cadence
                foreach(XElement lap in activity.Elements().Where(e => e.Name.LocalName == "Lap")) {
                    if(double.TryParse(lap.Elements().FirstOrDefault(e => e.Name.LocalName == "TotalTimeSeconds")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double lapSec))
                        totalSeconds += lapSec;

                    if(double.TryParse(lap.Elements().FirstOrDefault(e => e.Name.LocalName == "DistanceMeters")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double lapDist))
                        totalMeters += lapDist;

                    if(double.TryParse(lap.Elements().FirstOrDefault(e => e.Name.LocalName == "Calories")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double lapCal))
                        totalCalories += lapCal;

                    XElement? avgHrVal = lap.Elements().FirstOrDefault(e => e.Name.LocalName == "AverageHeartRateBpm")?
                    .Elements().FirstOrDefault(e => e.Name.LocalName == "Value");

                    if(avgHrVal != null && double.TryParse(avgHrVal!.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double hr))
                        lapAvgHrs.Add(hr);

                    XElement? maxHrVal = lap.Elements().FirstOrDefault(e => e.Name.LocalName == "MaximumHeartRateBpm")?
                    .Elements().FirstOrDefault(e => e.Name.LocalName == "Value");

                    if(maxHrVal != null && double.TryParse(maxHrVal!.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double maxHr))
                        lapMaxHrs.Add(maxHr);

                    if(double.TryParse(lap.Elements().FirstOrDefault(e => e.Name.LocalName == "Cadence")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double cad))
                        lapCadences.Add(cad);
                }

                // Compute positive elevation gain across TCX trackpoint altitudes
                double ascentMeters = 0;
                double? prevAlt = null;

                foreach(XElement altElem in activity.Descendants().Where(e => e.Name.LocalName == "AltitudeMeters")) {
                    if(double.TryParse(altElem!.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double alt)) {
                        if(prevAlt.HasValue && alt > prevAlt!.Value)
                            ascentMeters += (alt - prevAlt!.Value);
                        prevAlt = alt;
                    }
                }

                double miles = totalMeters / MetersPerMile;
                double mph = totalSeconds > 0 ? miles / (totalSeconds / 3600.0) : 0;
                double paceMinPerMile = miles > 0 ? (totalSeconds / 60.0) / miles : 0;
                int avgHrResult = lapAvgHrs.Count > 0 ? (int)Math.Round(lapAvgHrs.Average()) : 0;
                int maxHrResult = lapMaxHrs.Count > 0 ? (int)Math.Round(lapMaxHrs.Max()) : 0;
                int rawCadence = lapCadences.Count > 0 ? (int)Math.Round(lapCadences.Average()) : 0;
                int cadenceResult = sportName.Equals("Running", StringComparison.OrdinalIgnoreCase) && rawCadence > 0 && rawCadence < 120
                ? rawCadence * 2
                : rawCadence;

                results.Add(new WorkoutSummary {
                    Date = startDto.LocalDateTime,
                    Sport = sportName,
                    Source = "Polar",
                    DistanceMiles = Math.Round(miles, 3),
                    Duration = TimeSpan.FromSeconds(totalSeconds),
                    AvgPaceMinPerMile = Math.Round(paceMinPerMile, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = avgHrResult,
                    MaxHeartRate = maxHrResult,
                    AvgCadence = cadenceResult,
                    TotalAscentFeet = (int)Math.Round(ascentMeters * FeetPerMeter),
                    Calories = (int)Math.Round(totalCalories)
                });
            }

            return results;
        }

        /// <summary>
        /// Parses Apple Health export.xml Workout nodes and MetadataEntry tags into normalized  items.
        /// Raw XML string from an Apple Health export.xml file.
        /// A List of WorkoutSummary of parsed Apple Watch workout summaries.
        /// </summary>
        public static List<WorkoutSummary> ParseAppleHealthXml(string exportXmlContent) {
            List<WorkoutSummary> results = new();

            if(string.IsNullOrWhiteSpace(exportXmlContent))
                return results;

            XDocument doc = XDocument.Parse(exportXmlContent);

            foreach(XElement workout in doc.Descendants("Workout")) {
                string typeRaw = workout.Attribute("workoutActivityType")?.Value ?? "Workout";
                string? startRaw = workout.Attribute("startDate")?.Value;

                if(!DateTimeOffset.TryParse(startRaw, out DateTimeOffset startDto))
                    continue;
                double.TryParse(workout.Attribute("duration")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double durationMin);
                double.TryParse(workout.Attribute("totalDistance")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double distVal);
                string distUnit = (workout.Attribute("totalDistanceUnit")?.Value ?? "mi").ToLowerInvariant();
                double distanceMiles = distUnit.StartsWith("km")
                ? distVal * 0.621371
                : (distUnit == "m" ? distVal / MetersPerMile : distVal);
                double.TryParse(workout.Attribute("totalEnergyBurned")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double energyVal);
                // Extract optional MetadataEntry values (heart rate, cadence, elevation, aerobic TE)
                var meta = workout.Elements("MetadataEntry")
                .Where(m => m.Attribute("key") != null && m.Attribute("value") != null)
                .ToDictionary(
                    m => m.Attribute("key")!.Value,
                    m => m.Attribute("value")!.Value,
                    StringComparer.OrdinalIgnoreCase);
                int avgHr = (int)Math.Round(ParseLeadingNumber(meta, "HKAverageHeartRate"));
                int maxHr = (int)Math.Round(ParseLeadingNumber(meta, "HKMaximumHeartRate"));
                int cadence = (int)Math.Round(ParseLeadingNumber(meta, "HKAverageCadence"));
                double ascentRaw = ParseLeadingNumber(meta, "HKElevationAscended");
                int ascentFeet = meta.TryGetValue("HKElevationAscended", out string? elevStr) && elevStr.Contains("m", StringComparison.OrdinalIgnoreCase) && !elevStr.Contains("ft", StringComparison.OrdinalIgnoreCase)
                ? (int)Math.Round(ascentRaw * FeetPerMeter)
                : (int)Math.Round(ascentRaw);
                double aerobicTe = Math.Round(ParseLeadingNumber(meta, "HKAerobicTrainingEffect"), 1);
                double seconds = durationMin * 60.0;
                double pace = distanceMiles > 0 && seconds > 0 ? durationMin / distanceMiles : 0;
                double mph = seconds > 0 ? distanceMiles / (seconds / 3600.0) : 0;
                string cleanType = typeRaw.Replace("HKWorkoutActivityType", string.Empty);
                results.Add(new WorkoutSummary {
                    Date = startDto.LocalDateTime,
                    Sport = NormalizeActivityLabel(cleanType),
                    Source = "Apple Watch",
                    DistanceMiles = Math.Round(distanceMiles, 3),
                    Duration = TimeSpan.FromMinutes(durationMin),
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = avgHr,
                    MaxHeartRate = maxHr,
                    AvgCadence = cadence,
                    TotalAscentFeet = ascentFeet,
                    Calories = (int)Math.Round(energyVal),
                    AerobicTrainingEffect = aerobicTe
                });
            }

            return results;
        }

        /// <summary>
        /// Safely extracts a numeric  value from a JSON object property.
        /// The parent .
        /// The JSON property key to read.
        /// The parsed  value, or 0.0 if absent or non-numeric.
        /// </summary>
        private static double GetJsonDouble(JsonElement item, string propertyName) {
            if(item.TryGetProperty(propertyName, out JsonElement prop) && prop.ValueKind == JsonValueKind.Number)
                return prop.GetDouble();

            return 0;
        }

        /// <summary>
        /// Extracts the leading numeric value from an Apple Health metadata string (such as "154 bpm").
        /// Dictionary of Apple Health metadata key/value pairs.
        /// The metadata key to look up.
        /// The parsed leading numeric value, or 0.0 if missing or unparseable.
        /// </summary>
        private static double ParseLeadingNumber(Dictionary<string, string> metadata, string key) {
            if(!metadata.TryGetValue(key, out string? raw) || string.IsNullOrWhiteSpace(raw))
                return 0;

            string token = raw.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
            return double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) ? val : 0;
        }

        /// <summary>
        /// Maps a FIT  enum value to a normalized SpartanMetrics sport label.
        /// The nullable FIT sport enum.
        /// A normalized sport display string.
        /// </summary>
        private static string MapFitSport(Sport? fitSport) {
            if(!fitSport.HasValue)
                return "Other";

            return fitSport!.Value switch {
                Sport.Running => "Running",
                Sport.Cycling => "Cycling",
                Sport.Swimming => "Swimming",
                Sport.Walking => "Walking",
                Sport.Hiking => "Hiking",
                Sport.Training => "Strength",
                _ => fitSport!.Value.ToString()
            };
        }

        /// <summary>
        /// Normalizes raw activity strings from external platforms into canonical SpartanMetrics sport names.
        /// The raw activity or sport string.
        /// A normalized sport category name.
        /// </summary>
        private static string NormalizeActivityLabel(string raw) {
            if(string.IsNullOrWhiteSpace(raw))
                return "Other";

            string s = raw.Trim().ToLowerInvariant();

            if(s.Contains("run") || s.Contains("trail"))
                return "Running";

            if(s.Contains("cycl") || s.Contains("bike") || s.Contains("ride") || s.Contains("spin"))
                return "Cycling";

            if(s.Contains("swim"))
                return "Swimming";

            if(s.Contains("walk") || s.Contains("hik"))
                return "Walking";

            if(s.Contains("strength") || s.Contains("weight") || s.Contains("functional"))
                return "Strength";

            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(s);
        }
    }
}

