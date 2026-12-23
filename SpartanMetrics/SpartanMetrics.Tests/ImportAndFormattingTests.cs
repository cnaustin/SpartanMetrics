// ============================================================================
// File:        ImportAndFormattingTests.cs
// Project:     SpartanMetrics.Tests
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Unit tests for StravaArchiveImporter (CSV and ZIP parsing,
//              quoted commas, unit normalization, running cadence doubling),
//              WorkoutSummary/WorkoutLap formatting, and invalid FIT streams.
// ============================================================================
using System;
using System.IO;
using System.IO.Compression;
using Xunit;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Validates Strava archive importing, model formatting helpers, and defensive FIT stream handling.
    /// </summary>
    public class ImportAndFormattingTests {
        /// <summary>
        /// Verifies that <see cref="StravaArchiveImporter.ImportFromFile"/> parses RFC-4180 quoted CSV fields,
        /// converts both kilometer and meter distances, doubles running cadence, and converts elevation to feet.
        /// </summary>
        [Fact]
        public void ImportFromFile_CsvWithQuotedFieldsAndMixedUnits_ParsesAccurately() {
            string tempCsv = Path.Combine(Path.GetTempPath(), $"activities_{Guid.NewGuid():N}.csv");
            try {
                // Build a two-row Strava CSV covering km distance (Trail Run) and meter distance > 500 (Ride)
                string csvContent =
                    "Activity ID,Activity Date,Activity Type,Distance,Moving Time,Elapsed Time,Elevation Gain,Average Heart Rate,Max Heart Rate,Average Cadence,Calories\n" +
                    "\"987654321\",\"Dec 20, 2026, 2:00:00 PM\",Trail Run,10.0,4800,4900,304.8,154,175,88,920\n" +
                    "\"987654322\",\"Dec 21, 2026, 3:00:00 PM\",Ride,40233.6,5400,5500,500,142,168,85,1100\n";
                File.WriteAllText(tempCsv, csvContent);

                var workouts = StravaArchiveImporter.ImportFromFile(tempCsv);

                Assert.Equal(2, workouts.Count);

                // Row 1: 10.0 km -> 6.21 mi, running cadence 88 * 2 = 176 spm, 304.8 m -> 1000 ft
                Assert.Equal("Running", workouts[0].Sport);
                Assert.Equal(6.21, workouts[0].DistanceMiles, 2);
                Assert.Equal(176, workouts[0].AvgCadence);
                Assert.Equal(1000, workouts[0].TotalAscentFeet);

                // Row 2: 40233.6 m (> 500 threshold) -> 25.00 mi, cycling cadence stays 85 rpm
                Assert.Equal("Cycling", workouts[1].Sport);
                Assert.Equal(25.00, workouts[1].DistanceMiles, 2);
                Assert.Equal(85, workouts[1].AvgCadence);
            }
            finally {
                // Remove temporary CSV test file
                if(File.Exists(tempCsv))
                    File.Delete(tempCsv);
            }
        }

        /// <summary>
        /// Verifies that importing a ZIP archive missing <c>activities.csv</c> returns an empty List<WorkoutSummary> cleanly.
        /// </summary>
        [Fact]
        public void ImportFromFile_ZipWithoutActivitiesCsv_ReturnsEmptyList() {
            string tempZip = Path.Combine(Path.GetTempPath(), $"empty_strava_{Guid.NewGuid():N}.zip");
            try {
                // Create a ZIP archive containing only an unrelated text file
                using(var archive = ZipFile.Open(tempZip, ZipArchiveMode.Create)) {
                    var entry = archive.CreateEntry("readme.txt");
                    using var writer = new StreamWriter(entry.Open());
                    writer.Write("No activities here");
                }

                var workouts = StravaArchiveImporter.ImportFromFile(tempZip);
                Assert.Empty(workouts);
            }
            finally {
                // Remove temporary ZIP test file
                if(File.Exists(tempZip))
                    File.Delete(tempZip);
            }
        }

        /// <summary>
        /// Verifies that <see cref="WorkoutSummary.FormattedPace"/> formats valid paces as <c>mm:ss /mi</c>
        /// and returns <c>"--"</c> when pace is zero or ≥ 60 min/mi.
        /// </summary>
        [Theory]
        [InlineData(0, "--")]
        [InlineData(8.5, "8:30 /mi")]
        [InlineData(65.0, "--")]
        public void WorkoutSummary_FormattedPace_FormatsValidPaceAndReturnsDashesForZeroOrOutOfRange(
            double pace,
            string expected) {
            var summary = new WorkoutSummary { AvgPaceMinPerMile = pace };
            Assert.Equal(expected, summary.FormattedPace);
        }

        /// <summary>
        /// Verifies that <see cref="GarminFitReader.LoadWorkoutDetails(Stream)"/> returns empty laps and trackpoints
        /// without throwing when given corrupted or non-FIT bytes.
        /// </summary>
        [Fact]
        public void LoadWorkoutDetails_InvalidFitStream_ReturnsEmptyDetailsWithoutThrowing() {
            using var invalidStream = new MemoryStream(new byte[] { 0x01, 0x02, 0x03, 0x04 });
            var details = GarminFitReader.LoadWorkoutDetails(invalidStream);

            Assert.Empty(details.Laps);
            Assert.Empty(details.TrackPoints);
        }

        /// <summary>
        /// Regression test verifying that multi-line quoted Activity Description cells do not split
        /// into false rows or corrupt the Sport dropdown column.
        /// </summary>
        [Fact]
        public void ImportFromFile_CsvWithMultilineQuotedDescription_PreservesSingleWorkoutRow() {
            string tempCsv = Path.Combine(Path.GetTempPath(), $"multiline_{Guid.NewGuid():N}.csv");
            try {
                string csvContent =
                    "Activity ID,Activity Date,Activity Type,Activity Description,Distance,Moving Time,Elapsed Time,Elevation Gain\n" +
                    "\"555111222\",\"Dec 20, 2026, 2:00:00 PM\",Run,\"1200-400\n400 easy\n@4:09,Run,\",10.0,3600,3650,150\n";
                File.WriteAllText(tempCsv, csvContent);

                var workouts = StravaArchiveImporter.ImportFromFile(tempCsv);

                WorkoutSummary single = Assert.Single(workouts);
                Assert.Equal("555111222", single.StravaActivityId);
                Assert.Equal("Running", single.Sport);
                Assert.Equal(6.21, single.DistanceMiles, 2);
            }
            finally {
                if(File.Exists(tempCsv))
                    File.Delete(tempCsv);
            }
        }
    }
}
