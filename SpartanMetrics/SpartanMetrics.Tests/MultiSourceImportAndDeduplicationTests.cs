// ============================================================================
// File:        MultiSourceImportAndDeduplicationTests.cs
// Purpose:     Automated xUnit integration and unit tests verifying offline
//              importing and cross-source deduplication for Zwift, Wahoo KICKR,
//              Apple Watch, Oura Ring, and Polar without physical hardware.
// Author:      Christina Austin
// Date:        December 23, 2026
// Revision History:
//   2026-12-23 - Aligned assertions with WorkoutSummary model.
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Verifies offline importing and cross-source deduplication for Zwift, Wahoo KICKR,
    /// Apple Watch, Oura Ring, and Polar without physical devices.
    /// </summary>
    public class MultiSourceImportAndDeduplicationTests {
        /// <summary>
        /// Verifies that synthetic files from all five new sources parse cleanly and that a
        /// triple-recorded ride collapses into a single Zwift entry while preserving distinct sessions.
        /// </summary>
        [Fact]
        public void AllFiveNewSources_ImportAndDeduplicateOverlappingRide_KeepsUniqueWorkouts() {
            string tempRoot = Path.Combine(Path.GetTempPath(), "SpartanMetrics_Test_" + Guid.NewGuid().ToString("N"));
            try {
                SampleMultiSourceFixtureGenerator.GenerateAllSampleFiles(tempRoot);

                List<WorkoutSummary> allImported = new();

                // Import all generated .FIT files (Zwift ride, Wahoo duplicate ride, Apple Watch duplicate ride, Apple Watch brick run)
                allImported.AddRange(MultiSourceImporter.ImportFitFolder(tempRoot));

                // Import Oura JSON, Polar TCX, and Apple Health XML
                allImported.AddRange(MultiSourceImporter.ParseOuraWorkoutsJson(
                        File.ReadAllText(Path.Combine(tempRoot, "Oura", "oura_workouts_sample.json"))));
                allImported.AddRange(MultiSourceImporter.ParsePolarTcxXml(
                        File.ReadAllText(Path.Combine(tempRoot, "Polar", "polar_flow_run.tcx"))));
                allImported.AddRange(MultiSourceImporter.ParseAppleHealthXml(
                        File.ReadAllText(Path.Combine(tempRoot, "AppleWatch", "apple_health_export.xml"))));

                // Raw count across all sources equals 8 total records (including 3 copies of the same ride)
                Assert.Equal(8, allImported.Count);

                // Deduplicate across all sources -> 3 overlapping rides collapse into 1 unique Zwift ride = 6 unique workouts
                List<WorkoutSummary> unique = MultiSourceDeduplicator.DeduplicateAllSources(allImported);
                Assert.Equal(6, unique.Count);

                // Verify the triple-recorded ride retained Wahoo KICKR (highest priority among Wahoo/Zwift/Apple)
                WorkoutSummary keptRide = unique.Single(w => w.Sport == "Cycling");
                Assert.Equal("Wahoo KICKR", keptRide.Source);
                Assert.Equal(21.9, keptRide.DistanceMiles, 1);

                // Verify the Apple Watch brick run 10 minutes later was NOT merged into the ride
                Assert.Contains(unique, w => w.Source == "Apple Watch" && w.Sport == "Running");
                Assert.Contains(unique, w => w.Source == "Apple Watch" && w.Sport == "Swimming");
                Assert.Contains(unique, w => w.Source == "Polar" && w.Sport == "Running");
                Assert.Contains(unique, w => w.Source == "Oura" && w.Sport == "Strength");
                Assert.Contains(unique, w => w.Source == "Oura" && w.Sport == "Walking");
            }
            finally {
                if(Directory.Exists(tempRoot))
                    Directory.Delete(tempRoot, recursive: true);
            }
        }

        /// <summary>
        /// Verifies that <see cref="MultiSourceImporter.FetchOuraWorkoutsAsync"/> parses Oura Cloud v2 JSON
        /// cleanly using an injected mock HTTP handler.
        /// </summary>
        [Fact]
        public async Task FetchOuraWorkoutsAsync_WithMockHttpHandler_ParsesApiResponse() {
            string cannedOuraResponse = @"{
              ""data"": [
                {
                  ""id"": ""api-test-1"",
                  ""activity"": ""running"",
                  ""start_datetime"": ""2026-12-23T06:00:00-07:00"",
                  ""end_datetime"": ""2026-12-23T06:45:00-07:00"",
                  ""distance"": 8046.72,
                  ""average_heart_rate"": 151
                }
              ]
            }";

            MockHttpHandler handler = new(cannedOuraResponse);
            List<WorkoutSummary> workouts = await MultiSourceImporter.FetchOuraWorkoutsAsync(
                "fake-personal-token",
                new DateTime(2026, 12, 20),
                new DateTime(2026, 12, 23),
                handler);

            Assert.Single(workouts);
            Assert.Equal("Oura", workouts[0].Source);
            Assert.Equal("Running", workouts[0].Sport);
            Assert.Equal(5.0, workouts[0].DistanceMiles, 2);
            Assert.Equal(151, workouts[0].AvgHeartRate);
        }

        /// <summary>
        /// Lightweight mock HTTP message handler returning a predefined JSON payload for offline API tests.
        /// </summary>
        private sealed class MockHttpHandler : HttpMessageHandler {
            private readonly string jsonResponse;

            /// <summary>
            /// Initializes a new instance of the <see cref="MockHttpHandler"/> class.
            /// </summary>
            /// <param name="jsonResponse">JSON payload returned on HTTP GET requests.</param>
            public MockHttpHandler(string jsonResponse) {
                this.jsonResponse = jsonResponse;
            }

            /// <summary>
            /// Returns an HTTP 200 OK response containing the configured JSON payload.
            /// </summary>
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
                HttpResponseMessage response = new(HttpStatusCode.OK) {
                    Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
                };
                return Task.FromResult(response);
            }
        }
    }
}
