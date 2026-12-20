// ============================================================================
// File:        ExcelReport.cs
// Project:     GarminAnalyzer
// Author:      Christina Austin
// Date:        December 19, 2026
// Description: Provides ExcelReport using ClosedXML to generate styled,
//              multi-sheet .xlsx workbooks from filtered Garmin workouts.
//              Builds a formatted workout log table with conditional heart-rate
//              color scales alongside a dynamic Sport Summary sheet with live
//              COUNTIF, SUMIF, and AVERAGEIF formulas, plus Selected Workout Laps.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial multi-sheet Excel report generator.
// 2026-12-19   Christina Austin  Standardized variable naming to camelCase,
//                                added XML documentation comments, and added
//                                Selected Workout Laps export sheet.
// ============================================================================

using ClosedXML.Excel;
using System.Collections.Generic;
using System.Linq;
using static GarminAnalyzer.GarminFitReader;

namespace GarminAnalyzer {
    /// <summary>
    /// Generates multi-sheet formatted Excel workbooks from filtered Garmin workout data.
    /// </summary>
    public static class ExcelReport {
        /// <summary>
        /// Exports the supplied workouts to an Excel file, optionally including a third sheet with the selected workout's lap splits.
        /// </summary>
        /// <param name="savePath">The destination file path for the generated .xlsx workbook.</param>
        /// <param name="workouts">The collection of filtered workouts to include in the report.</param>
        /// <param name="selectedWorkout">The currently selected workout whose laps are exported, or <c>null</c>.</param>
        /// <param name="selectedLaps">The lap-by-lap splits for the selected workout, or <c>null</c>.</param>
        public static void Export(
            string savePath,
            List<WorkoutSummary> workouts,
            WorkoutSummary? selectedWorkout = null,
            List<WorkoutLap>? selectedLaps = null) {
            using var workbook = new XLWorkbook();

            // Sheet 1: Detailed Workout Log
            var worksheetData = workbook.Worksheets.Add("Filtered Workouts");
            string[] headers =
            {
                "Date", "Sport", "Distance (mi)", "Duration", "Avg Pace (min/mi)",
                "Avg Speed (mph)", "Avg HR (bpm)", "Max HR (bpm)", "Cadence",
                "Ascent (ft)", "Calories", "Aerobic TE", "Source File"
            };

            for(int colIndex = 0; colIndex < headers.Length; colIndex++) {
                var headerCell = worksheetData.Cell(1, colIndex + 1);
                headerCell.Value = headers[colIndex];
                headerCell.Style.Font.Bold = true;
                headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                headerCell.Style.Font.FontColor = XLColor.White;
            }

            for(int rowIndex = 0; rowIndex < workouts.Count; rowIndex++) {
                WorkoutSummary workout = workouts[rowIndex];
                int excelRow = rowIndex + 2;

                worksheetData.Cell(excelRow, 1).Value = workout.Date;
                worksheetData.Cell(excelRow, 1).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
                worksheetData.Cell(excelRow, 2).Value = workout.Sport;
                worksheetData.Cell(excelRow, 3).Value = workout.DistanceMiles;
                worksheetData.Cell(excelRow, 4).Value = workout.FormattedDuration;
                worksheetData.Cell(excelRow, 5).Value = workout.AvgPaceMinPerMile;
                worksheetData.Cell(excelRow, 6).Value = workout.AvgSpeedMph;
                worksheetData.Cell(excelRow, 7).Value = workout.AvgHeartRate;
                worksheetData.Cell(excelRow, 8).Value = workout.MaxHeartRate;
                worksheetData.Cell(excelRow, 9).Value = workout.AvgCadence;
                worksheetData.Cell(excelRow, 10).Value = workout.TotalAscentFeet;
                worksheetData.Cell(excelRow, 11).Value = workout.Calories;
                worksheetData.Cell(excelRow, 12).Value = workout.AerobicTrainingEffect;
                worksheetData.Cell(excelRow, 13).Value = workout.FileName;
            }

            if(workouts.Count > 0) {
                int lastRow = workouts.Count + 1;
                var tableRange = worksheetData.Range(1, 1, lastRow, headers.Length);
                var table = tableRange.CreateTable("WorkoutsTable");
                table.Theme = XLTableTheme.TableStyleMedium2;

                worksheetData.Range(2, 7, lastRow, 7).AddConditionalFormat()
                    .ColorScale()
                    .LowestValue(XLColor.LightGreen)
                    .Midpoint(XLCFContentType.Percentile, "50", XLColor.Yellow)
                    .HighestValue(XLColor.Salmon);
            }

            worksheetData.Columns().AdjustToContents();

            // Sheet 2: Executive Summary by Sport
            var worksheetSummary = workbook.Worksheets.Add("Sport Summary");
            worksheetSummary.Cell("A1").Value = "Sport";
            worksheetSummary.Cell("B1").Value = "Workouts";
            worksheetSummary.Cell("C1").Value = "Total Miles";
            worksheetSummary.Cell("D1").Value = "Avg Heart Rate";
            worksheetSummary.Cell("E1").Value = "Total Elevation (ft)";
            worksheetSummary.Cell("F1").Value = "Total Calories";

            var summaryHeaderRange = worksheetSummary.Range("A1:F1");
            summaryHeaderRange.Style.Font.Bold = true;
            summaryHeaderRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F5597");
            summaryHeaderRange.Style.Font.FontColor = XLColor.White;

            List<string> sports = workouts.Select(w => w.Sport).Distinct().OrderBy(s => s).ToList();
            for(int sportIndex = 0; sportIndex < sports.Count; sportIndex++) {
                int summaryRow = sportIndex + 2;
                worksheetSummary.Cell(summaryRow, 1).Value = sports[sportIndex];
                worksheetSummary.Cell(summaryRow, 2).FormulaA1 = $"=COUNTIF('Filtered Workouts'!$B:$B, A{summaryRow})";
                worksheetSummary.Cell(summaryRow, 3).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$C:$C)";
                worksheetSummary.Cell(summaryRow, 4).FormulaA1 = $"=AVERAGEIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$G:$G)";
                worksheetSummary.Cell(summaryRow, 5).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$J:$J)";
                worksheetSummary.Cell(summaryRow, 6).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$K:$K)";
            }

            worksheetSummary.Range($"C2:D{sports.Count + 1}").Style.NumberFormat.Format = "0.00";
            worksheetSummary.Columns().AdjustToContents();

            // Sheet 3: Selected Workout Lap Splits (when a workout is selected)
            if(selectedWorkout != null && selectedLaps != null && selectedLaps.Count > 0) {
                var worksheetLaps = workbook.Worksheets.Add("Selected Workout Laps");
                worksheetLaps.Cell("A1").Value = $"Lap Splits — {selectedWorkout.Sport} ({selectedWorkout.Date:yyyy-MM-dd HH:mm})";
                worksheetLaps.Cell("A1").Style.Font.Bold = true;
                worksheetLaps.Cell("A1").Style.Font.FontSize = 12;

                string[] lapHeaders = { "Lap #", "Distance (mi)", "Split Time", "Avg Pace", "Avg HR (bpm)", "Max HR (bpm)", "Ascent (ft)" };
                for(int colIndex = 0; colIndex < lapHeaders.Length; colIndex++) {
                    var headerCell = worksheetLaps.Cell(3, colIndex + 1);
                    headerCell.Value = lapHeaders[colIndex];
                    headerCell.Style.Font.Bold = true;
                    headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                    headerCell.Style.Font.FontColor = XLColor.White;
                }

                for(int rowIndex = 0; rowIndex < selectedLaps.Count; rowIndex++) {
                    WorkoutLap lap = selectedLaps[rowIndex];
                    int excelRow = rowIndex + 4;
                    worksheetLaps.Cell(excelRow, 1).Value = lap.LapNumber;
                    worksheetLaps.Cell(excelRow, 2).Value = lap.DistanceMiles;
                    worksheetLaps.Cell(excelRow, 3).Value = lap.FormattedDuration;
                    worksheetLaps.Cell(excelRow, 4).Value = lap.FormattedPace;
                    worksheetLaps.Cell(excelRow, 5).Value = lap.AvgHeartRate;
                    worksheetLaps.Cell(excelRow, 6).Value = lap.MaxHeartRate;
                    worksheetLaps.Cell(excelRow, 7).Value = lap.AscentFeet;
                }

                var lapTable = worksheetLaps.Range(3, 1, selectedLaps.Count + 3, lapHeaders.Length).CreateTable("LapSplitsTable");
                lapTable.Theme = XLTableTheme.TableStyleMedium2;
                worksheetLaps.Columns().AdjustToContents();
            }

            workbook.SaveAs(savePath);
        }
    }
}
