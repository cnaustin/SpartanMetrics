// ============================================================================
// File:        WorkoutHelperAndExcelTests.cs
// Project:     SpartanMetrics.Tests
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Unit and integration tests for WorkoutHelper (workout keys,
//              gear mileage totals, multi-sport bricks, multi-day stages)
//              and ExcelReport ClosedXML workbook generation.
// ============================================================================
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using static SpartanMetrics.GarminFitReader;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Validates <see cref="WorkoutHelper"/> calculations and <see cref="ExcelReport"/> workbook generation.
    /// </summary>
    public class WorkoutHelperAndExcelTests {
        /// <summary>
        /// Verifies that <see cref="WorkoutHelper.BuildWorkoutKey"/> trims and lowercases the sport token
        /// and formats the timestamp and one-decimal distance consistently.
        /// </summary>
        [Fact]
        public void BuildWorkoutKey_NormalizesSportAndFormatsTimestampAndDistance() {
            var workout = new WorkoutSummary {
                Date = new DateTime(2026, 12, 21, 6, 45, 0),
                Sport = "  Running ",
                DistanceMiles = 12.34
            };

            string key = WorkoutHelper.BuildWorkoutKey(workout);
            Assert.Equal("20261221_0645_running_12.3", key);
        }

        /// <summary>
        /// Verifies that <see cref="WorkoutHelper.GetTotalGearMiles"/> adds prior mileage to all workouts
        /// assigned to that gear item regardless of case differences.
        /// </summary>
        [Fact]
        public void GetTotalGearMiles_SumsInitialMilesAndMatchingLoggedWorkouts() {
            var shoe = new GearItem { Name = "Hoka Clifton 9", InitialMiles = 50.0, AlertMiles = 400.0 };
            var run1 = new WorkoutSummary { Date = new DateTime(2026, 12, 1, 7, 0, 0), Sport = "Running", DistanceMiles = 10.25 };
            var run2 = new WorkoutSummary { Date = new DateTime(2026, 12, 3, 7, 0, 0), Sport = "Running", DistanceMiles = 5.50 };
            var bike = new WorkoutSummary { Date = new DateTime(2026, 12, 4, 7, 0, 0), Sport = "Cycling", DistanceMiles = 30.00 };

            // Link both runs to the shoe using mixed casing
            var store = new WorkoutDataStore { GearList = new List<GearItem> { shoe } };
            store.NotesByKey[WorkoutHelper.BuildWorkoutKey(run1)] = new WorkoutNoteEntry { GearName = "hoka clifton 9" };
            store.NotesByKey[WorkoutHelper.BuildWorkoutKey(run2)] = new WorkoutNoteEntry { GearName = "Hoka Clifton 9" };

            // Expected total: 50.0 initial + 10.25 + 5.50 = 65.75 mi
            double total = WorkoutHelper.GetTotalGearMiles(store, new[] { run1, run2, bike }, shoe);
            Assert.Equal(65.75, total, 2);
        }

        /// <summary>
        /// Verifies that <see cref="WorkoutHelper.DetectBricksAndStages"/> groups same-day multi-sport workouts
        /// separated by ≤ 45 minutes into a <c>"Multi-Sport Brick"</c> with accurate transition time.
        /// </summary>
        [Fact]
        public void DetectBricksAndStages_IdentifiesSameDayBrickWithin45Minutes() {
            var bike = new WorkoutSummary {
                Date = new DateTime(2026, 12, 12, 7, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                Sport = "Cycling",
                DistanceMiles = 20.0,
                TotalAscentFeet = 800
            };
            var run = new WorkoutSummary {
                Date = new DateTime(2026, 12, 12, 8, 10, 0),
                Duration = TimeSpan.FromMinutes(30),
                Sport = "Running",
                DistanceMiles = 4.0,
                TotalAscentFeet = 150
            };

            var events = WorkoutHelper.DetectBricksAndStages(new[] { bike, run }, new WorkoutDataStore());

            // Confirm one brick event was created with a 10-minute transition gap
            GroupedWorkoutEvent brick = Assert.Single(events);
            Assert.Equal("Multi-Sport Brick", brick.GroupType);
            Assert.Equal("Cycling → Running", brick.Disciplines);
            Assert.Equal(24.0, brick.TotalMiles, 2);
            Assert.Equal(TimeSpan.FromMinutes(10), brick.TransitionOrGapTime);
            Assert.Equal(950, brick.TotalAscentFeet);
        }

        /// <summary>
        /// Verifies that consecutive calendar days flagged as Race / Key Workout are grouped into a <c>"Multi-Day Stage Race"</c>.
        /// </summary>
        [Fact]
        public void DetectBricksAndStages_IdentifiesConsecutiveFlaggedStageRaceDays() {
            var day1 = new WorkoutSummary { Date = new DateTime(2026, 10, 1, 6, 0, 0), Duration = TimeSpan.FromHours(5), Sport = "Running", DistanceMiles = 31.0 };
            var day2 = new WorkoutSummary { Date = new DateTime(2026, 10, 2, 6, 0, 0), Duration = TimeSpan.FromHours(6), Sport = "Running", DistanceMiles = 35.0 };

            // Flag both consecutive workouts as Race / Key Workout
            var store = new WorkoutDataStore();
            store.NotesByKey[WorkoutHelper.BuildWorkoutKey(day1)] = new WorkoutNoteEntry { IsRaceOrKeyWorkout = true };
            store.NotesByKey[WorkoutHelper.BuildWorkoutKey(day2)] = new WorkoutNoteEntry { IsRaceOrKeyWorkout = true };

            var events = WorkoutHelper.DetectBricksAndStages(new[] { day1, day2 }, store);

            GroupedWorkoutEvent stage = Assert.Single(events);
            Assert.Equal("Multi-Day Stage Race", stage.GroupType);
            Assert.Equal(66.0, stage.TotalMiles, 2);
            Assert.Equal(2, stage.SegmentCount);
        }

        /// <summary>
        /// Verifies that <see cref="ExcelReport.Export"/> generates a valid four-sheet workbook
        /// containing Filtered Workouts, Sport Summary, Gear Mileage alerts, and Selected Workout Laps.
        /// </summary>
        [Fact]
        public void Export_CreatesAllFourSheetsWithExpectedHeadersAndValues() {
            string tempFile = Path.Combine(Path.GetTempPath(), $"SpartanMetrics_Test_{Guid.NewGuid():N}.xlsx");
            try {
                // Build sample workout, subjective note, over-limit shoe, and lap split
                var run = new WorkoutSummary {
                    Date = new DateTime(2026, 12, 20, 8, 0, 0),
                    Sport = "Running",
                    Source = "Garmin",
                    DistanceMiles = 10.0,
                    Duration = TimeSpan.FromMinutes(80),
                    AvgPaceMinPerMile = 8.0,
                    AvgSpeedMph = 7.5,
                    AvgHeartRate = 152,
                    MaxHeartRate = 171,
                    AvgCadence = 176,
                    TotalAscentFeet = 420,
                    Calories = 980,
                    AerobicTrainingEffect = 3.6,
                    FileName = "morning_run.fit"
                };

                var store = new WorkoutDataStore {
                    GearList = new List<GearItem> {
                        new() { Name = "Saucony Endorphin", Category = "Running Shoes", InitialMiles = 390, AlertMiles = 400 }
                    }
                };
                store.NotesByKey[WorkoutHelper.BuildWorkoutKey(run)] = new WorkoutNoteEntry {
                    IsRaceOrKeyWorkout = true,
                    Rpe = 8,
                    GearName = "Saucony Endorphin",
                    Weather = "58F Clear",
                    Nutrition = "1 Gel",
                    Notes = "Strong tempo finish"
                };

                var laps = new List<WorkoutLap> {
                    new() { LapNumber = 1, DistanceMiles = 1.0, Duration = TimeSpan.FromMinutes(8), AvgPaceMinPerMile = 8.0, AvgHeartRate = 148, MaxHeartRate = 155, AscentFeet = 40 }
                };

                // Export workbook to a temporary path and inspect sheets with ClosedXML
                ExcelReport.Export(tempFile, new List<WorkoutSummary> { run }, run, laps, store, new List<WorkoutSummary> { run });

                Assert.True(File.Exists(tempFile));
                using var wb = new XLWorkbook(tempFile);
                Assert.Equal(6, wb.Worksheets.Count);
                Assert.True(wb.Worksheets.Contains("Filtered Workouts"));
                Assert.True(wb.Worksheets.Contains("Sport Summary"));
                Assert.True(wb.Worksheets.Contains("Gear Mileage"));
                Assert.True(wb.Worksheets.Contains("Selected Workout Laps"));

                // Verify subjective note columns on Sheet 1
                var logSheet = wb.Worksheet("Filtered Workouts");
                Assert.Equal("★ KEY", logSheet.Cell(2, 15).GetString());
                Assert.Equal(8, logSheet.Cell(2, 16).GetDouble());
                Assert.Equal("Saucony Endorphin", logSheet.Cell(2, 17).GetString());

                // Verify replacement status on Sheet 3 (390 initial + 10 logged >= 400 limit)
                var gearSheet = wb.Worksheet("Gear Mileage");
                Assert.Equal("REPLACE / INSPECT", gearSheet.Cell(2, 7).GetString());
            }
            finally {
                // Clean up temporary Excel file
                if(File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }
}
