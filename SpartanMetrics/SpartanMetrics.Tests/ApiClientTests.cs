// ============================================================================
// File:        ApiClientTests.cs
// Project:     SpartanMetrics.Tests
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Unit tests for GarminApiClient, StravaApiClient, and StravaService
//              JSON activity mapping, timestamp parsing, string distance unit
//              conversion (yd, km, mi, meters), sport normalization, cadence
//              selection/scaling, and in-memory detail guard clauses.
// ============================================================================
using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Validates JSON payload mapping, sport normalization, and defensive guards across
    /// <see cref="GarminApiClient"/>, <see cref="StravaApiClient"/>, and <see cref="StravaService"/>.
    /// </summary>
    public class ApiClientTests {
        /// <summary>
        /// Verifies that <see cref="GarminApiClient"/> maps a standard Garmin Connect JSON activity object,
        /// converting meters to miles, meters to feet, running cadence, and Aerobic Training Effect.
        /// </summary>
        [Fact]
        public void GarminApiClient_MapJsonActivity_ParsesRunningActivityAccurately() {
            string json = """
            {
                "activityId": 18492019482,
                "activityName": "Spartathlon Tempo Run",
                "startTimeLocal": "2026-12-21 06:15:00",
                "activityType": { "typeKey": "trail_running" },
                "distance": 16093.44,
                "duration": 4500,
                "averageHR": 154.6,
                "maxHR": 176.2,
                "averageRunningCadenceInStepsPerMinute": 177.8,
                "elevationGain": 304.8,
                "calories": 985.4,
                "aerobicTrainingEffect": 3.84
            }
            """;

            using JsonDocument doc = JsonDocument.Parse(json);
            WorkoutSummary? summary = InvokeGarminMapJsonActivity(doc.RootElement);

            // Confirm all Garmin fields mapped and rounded accurately
            Assert.NotNull(summary);
            Assert.Equal("Garmin", summary!.Source);
            Assert.Equal("18492019482", summary.GarminActivityId);
            Assert.Equal("Spartathlon Tempo Run", summary.FileName);
            Assert.Equal("Running", summary.Sport);
            Assert.Equal(10.0, summary.DistanceMiles, 2);
            Assert.Equal(TimeSpan.FromSeconds(4500), summary.Duration);
            Assert.Equal(7.5, summary.AvgPaceMinPerMile, 2);
            Assert.Equal(8.0, summary.AvgSpeedMph, 2);
            Assert.Equal(155, summary.AvgHeartRate);
            Assert.Equal(176, summary.MaxHeartRate);
            Assert.Equal(178, summary.AvgCadence);
            Assert.Equal(1000, summary.TotalAscentFeet);
            Assert.Equal(985, summary.Calories);
            Assert.Equal(3.8, summary.AerobicTrainingEffect, 1);
        }

        /// <summary>
        /// Verifies that <see cref="GarminApiClient"/> falls back to <c>averageBikingCadenceInRevPerMinute</c>
        /// when running cadence is absent, and normalizes snake_case sport keys properly.
        /// </summary>
        [Theory]
        [InlineData("road_biking", "Cycling")]
        [InlineData("lap_swimming", "Swimming")]
        [InlineData("casual_walking", "Walking")]
        [InlineData("mountain_hiking", "Hiking")]
        [InlineData("strength_training", "Strength Training")]
        [InlineData("stand_up_paddleboarding", "Kayaking / Paddling")]
        [InlineData("kayaking_v2", "Kayaking / Paddling")]
        [InlineData("surfing_v2", "Surfing")]
        [InlineData("tennis_v2", "Tennis")]
        [InlineData("resort_skiing_snowboarding_ws", "Skiing / Snowboarding")]
        public void GarminApiClient_MapJsonActivity_NormalizesSportAndFallsBackToBikingCadence(
            string rawTypeKey,
            string expectedSport) {
            string json = $$"""
            {
                "activityId": 5551234,
                "startTimeLocal": "2026-12-20 08:00:00",
                "activityType": { "typeKey": "{{rawTypeKey}}" },
                "distance": 32186.88,
                "duration": 3600,
                "averageBikingCadenceInRevPerMinute": 86.4
            }
            """;

            using JsonDocument doc = JsonDocument.Parse(json);
            WorkoutSummary? summary = InvokeGarminMapJsonActivity(doc.RootElement);

            Assert.NotNull(summary);
            Assert.Equal(expectedSport, summary!.Sport);
            Assert.Equal(86, summary.AvgCadence);
        }

        /// <summary>
        /// Verifies that <see cref="GarminApiClient"/> returns <see langword="null"/> when <c>activityId</c> is missing,
        /// and <see cref="GarminApiClient.FetchWorkoutDetailsInMemoryAsync"/> returns empty details when given blank inputs.
        /// </summary>
        [Fact]
        public async Task GarminApiClient_DefensiveGuards_HandleMissingIdAndBlankParameters() {
            using JsonDocument doc = JsonDocument.Parse("""{ "activityName": "Invalid Entry" }""");
            Assert.Null(InvokeGarminMapJsonActivity(doc.RootElement));

            var emptyDetails = await GarminApiClient.FetchWorkoutDetailsInMemoryAsync(string.Empty, "12345");
            Assert.Empty(emptyDetails.Laps);
            Assert.Empty(emptyDetails.TrackPoints);
        }

        /// <summary>
        /// Verifies that <see cref="StravaApiClient"/> parses Unix timestamps, meter distances,
        /// elevation gain, heart rate, and sport names from Strava's <c>training_activities</c> JSON feed.
        /// </summary>
        [Fact]
        public void StravaApiClient_MapTrainingActivity_ParsesStandardNumericFieldsAccurately() {
            long unixTime = new DateTimeOffset(2026, 12, 20, 14, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds();
            string json = $$"""
            {
                "id": 9988776655,
                "name": "Morning Phoenix Long Run",
                "sport_type": "TrailRun",
                "start_date_local_raw": {{unixTime}},
                "distance_raw": 16093.44,
                "moving_time_raw": 4800,
                "elevation_gain_raw": 304.8,
                "average_heartrate": 148.4,
                "max_heartrate": 169.6,
                "calories": 1050.2
            }
            """;

            using JsonDocument doc = JsonDocument.Parse(json);
            WorkoutSummary? summary = InvokeStravaMapTrainingActivity(doc.RootElement);

            Assert.NotNull(summary);
            Assert.Equal("Strava", summary!.Source);
            Assert.Equal("9988776655", summary.StravaActivityId);
            Assert.Equal("Morning Phoenix Long Run", summary.FileName);
            Assert.Equal("Running", summary.Sport);
            Assert.Equal(10.0, summary.DistanceMiles, 2);
            Assert.Equal(TimeSpan.FromSeconds(4800), summary.Duration);
            Assert.Equal(8.0, summary.AvgPaceMinPerMile, 2);
            Assert.Equal(7.5, summary.AvgSpeedMph, 2);
            Assert.Equal(1000, summary.TotalAscentFeet);
            Assert.Equal(148, summary.AvgHeartRate);
            Assert.Equal(170, summary.MaxHeartRate);
            Assert.Equal(1050, summary.Calories);
        }

        /// <summary>
        /// Verifies that <see cref="StravaApiClient"/> converts formatted string distances
        /// across yards (<c>yd</c>), kilometers (<c>km</c>), miles (<c>mi</c>), and raw meters.
        /// </summary>
        [Theory]
        [InlineData("1760 yd", "Swim", 1.00)]
        [InlineData("10 km", "Run", 6.21)]
        [InlineData("26.2 mi", "Run", 26.20)]
        [InlineData("5000", "Run", 3.11)]
        public void StravaApiClient_MapTrainingActivity_ParsesStringDistanceUnits(
            string distanceText,
            string sportType,
            double expectedMiles) {
            string json = $$"""
            {
                "id": "12345",
                "sport_type": "{{sportType}}",
                "start_time": "2026-12-21 06:30:00",
                "distance": "{{distanceText}}",
                "moving_time_raw": 1800
            }
            """;

            using JsonDocument doc = JsonDocument.Parse(json);
            WorkoutSummary? summary = InvokeStravaMapTrainingActivity(doc.RootElement);

            Assert.NotNull(summary);
            Assert.Equal(expectedMiles, summary!.DistanceMiles, 2);
        }

        /// <summary>
        /// Verifies that <see cref="StravaApiClient"/> returns <see langword="null"/> when an activity item lacks an <c>id</c>.
        /// </summary>
        [Fact]
        public void StravaApiClient_MapTrainingActivity_MissingId_ReturnsNull() {
            using JsonDocument doc = JsonDocument.Parse("""{ "name": "No ID Workout", "sport_type": "Run" }""");
            WorkoutSummary? summary = InvokeStravaMapTrainingActivity(doc.RootElement);
            Assert.Null(summary);
        }

        /// <summary>
        /// Verifies that <see cref="StravaService"/> parses a Strava v3 REST API JSON array,
        /// doubles running cadence (strides to steps per minute), and keeps cycling cadence unchanged.
        /// </summary>
        [Fact]
        public void StravaService_ParseActivitiesJson_DoublesRunningCadenceOnly() {
            string json = """
            [
                {
                    "id": 1001,
                    "start_date_local": "2026-12-19T07:00:00Z",
                    "sport_type": "Run",
                    "distance": 8046.72,
                    "moving_time": 2400,
                    "total_elevation_gain": 100.0,
                    "average_heartrate": 152.0,
                    "max_heartrate": 172.0,
                    "average_cadence": 89.0,
                    "kilojoules": 520.0
                },
                {
                    "id": 1002,
                    "start_date_local": "2026-12-20T09:00:00Z",
                    "sport_type": "GravelRide",
                    "distance": 32186.88,
                    "moving_time": 3600,
                    "total_elevation_gain": 450.0,
                    "average_heartrate": 138.0,
                    "max_heartrate": 161.0,
                    "average_cadence": 84.0,
                    "kilojoules": 890.0
                }
            ]
            """;
            MethodInfo? parseMethod = typeof(StravaService).GetMethod(
                "ParseActivitiesJson",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(parseMethod);
            var results = parseMethod!.Invoke(null, new object[] { json }) as WorkoutList;
            Assert.NotNull(results);
            Assert.Equal(2, results!.Count);
            // Running cadence 89 * 2 = 178 spm
            WorkoutSummary first = results.First();
            Assert.Equal("Running", first.Sport);
            Assert.Equal(5.0, first.DistanceMiles, 2);
            Assert.Equal(178, first.AvgCadence);
            // Cycling cadence remains 84 rpm
            WorkoutSummary second = results.Last();
            Assert.Equal("Cycling", second.Sport);
            Assert.Equal(20.0, second.DistanceMiles, 2);
            Assert.Equal(84, second.AvgCadence);
        }

        ///
        /// Invokes GarminApiClient.MapJsonActivity via reflection.
        ///
        private static WorkoutSummary? InvokeGarminMapJsonActivity(JsonElement item) {
            MethodInfo? method = typeof(GarminApiClient).GetMethod(
                "MapJsonActivity",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method);
            return method!.Invoke(null, new object[] { item }) as WorkoutSummary;
        }

        ///
        /// Invokes StravaApiClient.MapTrainingActivity via reflection.
        ///
        private static WorkoutSummary? InvokeStravaMapTrainingActivity(JsonElement item) {
            MethodInfo? method = typeof(StravaApiClient).GetMethod(
                "MapTrainingActivity",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method);
            return method!.Invoke(null, new object[] { item }) as WorkoutSummary;
        }
    }
}