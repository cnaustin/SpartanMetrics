// ============================================================================
// File:        ExcelReport.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Provides ExcelReport using ClosedXML to generate styled,
//              multi-sheet .xlsx workbooks from filtered Garmin and Strava
//              workouts. Supports Imperial and Metric unit formatting, builds
//              a formatted workout log table (including subjective RPE, Gear,
//              Weather, Nutrition, Race/Key tags, and Notes) with conditional
//              heart-rate color scales alongside a dynamic Sport Summary sheet
//              with live COUNTIF, SUMIF, and zero-HR-excluding AVERAGEIFS
//              formulas, Gear Mileage tracking, Selected Workout Laps, and
//              Training Plan Compliance with per-activity rollups.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial multi-sheet Excel report generator.
// 2026-12-19   Christina Austin  Standardized variable naming to camelCase,
//                                added XML documentation comments, and added
//                                Selected Workout Laps export sheet.
// 2026-12-20   Christina Austin  Added Tag, RPE, Gear, Weather, Nutrition, and
//                                Session Notes columns plus Gear Mileage sheet.
// 2026-12-23   Christina Austin  Added isMetric unit support, AVERAGEIFS zero-HR
//                                exclusion, Retired gear status, and Training
//                                Plan Compliance sheet with per-activity rollup.
// ============================================================================
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using static SpartanMetrics.GarminFitReader;

namespace SpartanMetrics {

    /// <summary>
    /// Generates multi-sheet formatted Excel workbooks from filtered Garmin and Strava workout data.
    /// </summary>
    public static class ExcelReport {
        private const double MilesToKm = 1.609344;
        private const double FeetToMeters = 0.3048;

        /// <summary>
        /// Exports the supplied workouts to an Excel file, including subjective notes, gear mileage,
        /// optional lap splits, and Planned vs. Completed training plan compliance.
        /// </summary>
        /// <param name="savePath">The destination file path for the generated .xlsx workbook.</param>
        /// <param name="workouts">The collection of filtered workouts to include in the report.</param>
        /// <param name="selectedWorkout">The currently selected workout whose laps are exported, or <c>null</c>.</param>
        /// <param name="selectedLaps">The lap-by-lap splits for the selected workout, or <c>null</c>.</param>
        /// <param name="dataStore">The subjective notes and gear definitions store, or <c>null</c>.</param>
        /// <param name="allWorkouts">All loaded workouts used to compute lifetime gear mileage and plan compliance, or <c>null</c>.</param>
        /// <param name="isMetric"><c>true</c> to export distances, paces, speeds, and elevation in Metric units; <c>false</c> for Imperial.</param>
        public static void Export(
            string savePath,
            List<WorkoutSummary> workouts,
            WorkoutSummary? selectedWorkout = null,
            List<WorkoutLap>? selectedLaps = null,
            WorkoutDataStore? dataStore = null,
            List<WorkoutSummary>? allWorkouts = null,
            bool isMetric = false) {
            using var workbook = new XLWorkbook();

            double distFactor = isMetric ? MilesToKm : 1.0;
            double elevFactor = isMetric ? FeetToMeters : 1.0;
            string distUnit = isMetric ? "km" : "mi";
            string paceUnit = isMetric ? "min/km" : "min/mi";
            string speedUnit = isMetric ? "km/h" : "mph";
            string elevUnit = isMetric ? "m" : "ft";

            // Sheet 1: Detailed Workout Log
            var worksheetData = workbook.Worksheets.Add("Filtered Workouts");
            string[] headers = { "Date", "Sport", "Source", $"Distance ({distUnit})", "Duration", "Pace / Speed",
                $"Avg Speed ({speedUnit})", "Avg HR (bpm)", "Max HR (bpm)", "Cadence",
                $"Ascent ({elevUnit})", "Calories", "Aerobic TE", "Source File",
                "Tag", "RPE", "Gear", "Weather", "Nutrition", "Session Notes"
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

                WorkoutNoteEntry? note = null;

                if(dataStore != null) {
                    string key = WorkoutHelper.BuildWorkoutKey(workout);
                    dataStore.NotesByKey.TryGetValue(key, out note);
                }

                double exportDist = Math.Round(workout.DistanceMiles * distFactor, 2);
                double exportPace = workout.AvgPaceMinPerMile > 0
                ? Math.Round(workout.AvgPaceMinPerMile / distFactor, 2)
                : 0;
                double exportSpeed = Math.Round(workout.AvgSpeedMph * distFactor, 2);
                int exportAscent = (int)Math.Round(workout.TotalAscentFeet * elevFactor);

                worksheetData.Cell(excelRow, 1).Value = workout.Date;
                worksheetData.Cell(excelRow, 1).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
                worksheetData.Cell(excelRow, 2).Value = workout.Sport;
                worksheetData.Cell(excelRow, 3).Value = workout.Source;
                worksheetData.Cell(excelRow, 4).Value = exportDist;
                worksheetData.Cell(excelRow, 5).Value = workout.FormattedDuration;
                worksheetData.Cell(excelRow, 6).Value = workout.FormatPace(isMetric);
                worksheetData.Cell(excelRow, 7).Value = exportSpeed;
                worksheetData.Cell(excelRow, 8).Value = workout.AvgHeartRate;
                worksheetData.Cell(excelRow, 9).Value = workout.MaxHeartRate;
                worksheetData.Cell(excelRow, 10).Value = workout.AvgCadence;
                worksheetData.Cell(excelRow, 11).Value = exportAscent;
                worksheetData.Cell(excelRow, 12).Value = workout.Calories;
                worksheetData.Cell(excelRow, 13).Value = workout.AerobicTrainingEffect;
                worksheetData.Cell(excelRow, 14).Value = workout.FileName;
                worksheetData.Cell(excelRow, 15).Value = note?.IsRaceOrKeyWorkout == true ? "★ KEY" : string.Empty;
                worksheetData.Cell(excelRow, 16).Value = note != null && note.Rpe > 0 ? note.Rpe : string.Empty;
                worksheetData.Cell(excelRow, 17).Value = note?.GearName ?? string.Empty;
                worksheetData.Cell(excelRow, 18).Value = note?.Weather ?? string.Empty;
                worksheetData.Cell(excelRow, 19).Value = note?.Nutrition ?? string.Empty;
                worksheetData.Cell(excelRow, 20).Value = note?.Notes ?? string.Empty;
            }

            if(workouts.Count > 0) {
                int lastRow = workouts.Count + 1;
                var tableRange = worksheetData.Range(1, 1, lastRow, headers.Length);
                var table = tableRange.CreateTable("WorkoutsTable");
                table.Theme = XLTableTheme.TableStyleMedium2;

                worksheetData.Range(2, 8, lastRow, 8).AddConditionalFormat()
                .ColorScale()
                .LowestValue(XLColor.LightGreen)
                .Midpoint(XLCFContentType.Percentile, "50", XLColor.Yellow)
                .HighestValue(XLColor.Salmon);
            }

            worksheetData.Columns(1, 19).AdjustToContents();
            worksheetData.Column(20).Width = 42;
            worksheetData.Column(20).Style.Alignment.WrapText = true;

            // Sheet 2: Executive Summary by Sport (with zero-HR exclusion via AVERAGEIFS)
            var worksheetSummary = workbook.Worksheets.Add("Sport Summary");
            worksheetSummary.Cell("A1").Value = "Sport";
            worksheetSummary.Cell("B1").Value = "Workouts";
            worksheetSummary.Cell("C1").Value = isMetric ? "Total Kilometers" : "Total Miles";
            worksheetSummary.Cell("D1").Value = "Avg Heart Rate";
            worksheetSummary.Cell("E1").Value = $"Total Elevation ({elevUnit})";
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
                worksheetSummary.Cell(summaryRow, 3).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$D:$D)";
                worksheetSummary.Cell(summaryRow, 4).FormulaA1 = $"=IFERROR(AVERAGEIFS('Filtered Workouts'!$H:$H, 'Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$H:$H, \">0\"), 0)";
                worksheetSummary.Cell(summaryRow, 5).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$K:$K)";
                worksheetSummary.Cell(summaryRow, 6).FormulaA1 = $"=SUMIF('Filtered Workouts'!$B:$B, A{summaryRow}, 'Filtered Workouts'!$L:$L)";
            }

            if(sports.Count > 0)
                worksheetSummary.Range($"C2:D{sports.Count + 1}").Style.NumberFormat.Format = "0.00";

            worksheetSummary.Columns().AdjustToContents();
            // Sheet 3: Gear Mileage Summary (when shoes or bikes are configured)
            if(dataStore != null && dataStore.GearList.Count > 0) {
                var worksheetGear = workbook.Worksheets.Add("Gear Mileage");
                string gearUnitLabel = isMetric ? "Kilometers" : "Miles";
                string[] gearHeaders = {
                    "Gear Name", "Category", $"Prior {gearUnitLabel}", $"Logged {gearUnitLabel}",
                    $"Total {gearUnitLabel}", "Alert Limit", "Status"
                };

                for(int colIndex = 0; colIndex < gearHeaders.Length; colIndex++) {
                    var headerCell = worksheetGear.Cell(1, colIndex + 1);
                    headerCell.Value = gearHeaders[colIndex];
                    headerCell.Style.Font.Bold = true;
                    headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                    headerCell.Style.Font.FontColor = XLColor.White;
                }
                List<WorkoutSummary> gearSourceWorkouts = allWorkouts ?? workouts;

                for(int gearIndex = 0; gearIndex < dataStore.GearList.Count; gearIndex++) {
                    GearItem gear = dataStore.GearList[gearIndex];
                    int excelRow = gearIndex + 2;
                    double totalMiles = WorkoutHelper.GetTotalGearMiles(dataStore, gearSourceWorkouts, gear);
                    double loggedMiles = Math.Max(0, Math.Round(totalMiles - gear.InitialMiles, 2));
                    string status = gear.IsRetired
                    ? "Retired"
                    : gear.AlertMiles > 0 && totalMiles >= gear.AlertMiles
                    ? "REPLACE / INSPECT"
                    : gear.AlertMiles > 0 && totalMiles >= gear.AlertMiles * 0.85
                    ? "Nearing Limit"
                    : "Good";
                    worksheetGear.Cell(excelRow, 1).Value = gear.Name;
                    worksheetGear.Cell(excelRow, 2).Value = gear.Category;
                    worksheetGear.Cell(excelRow, 3).Value = Math.Round(gear.InitialMiles * distFactor, 1);
                    worksheetGear.Cell(excelRow, 4).Value = Math.Round(loggedMiles * distFactor, 1);
                    worksheetGear.Cell(excelRow, 5).FormulaA1 = $"=C{excelRow}+D{excelRow}";
                    worksheetGear.Cell(excelRow, 6).Value = Math.Round(gear.AlertMiles * distFactor, 0);
                    worksheetGear.Cell(excelRow, 7).Value = status;

                    if(gear.IsRetired)
                        worksheetGear.Cell(excelRow, 7).Style.Font.FontColor = XLColor.Gray;
                    else if(status == "REPLACE / INSPECT")
                        worksheetGear.Cell(excelRow, 7).Style.Font.FontColor = XLColor.Red;
                }
                worksheetGear.Range($"C2:F{dataStore.GearList.Count + 1}").Style.NumberFormat.Format = "0.0";
                var gearTable = worksheetGear.Range(1, 1, dataStore.GearList.Count + 1, gearHeaders.Length).CreateTable("GearTable");
                gearTable.Theme = XLTableTheme.TableStyleMedium2;
                worksheetGear.Columns().AdjustToContents();
            }

            // Sheet 4: Selected Workout Lap Splits (when a workout is selected)
            if(selectedWorkout != null && selectedLaps != null && selectedLaps.Count > 0) {
                var worksheetLaps = workbook.Worksheets.Add("Selected Workout Laps");
                worksheetLaps.Cell("A1").Value = $"Lap Splits — {selectedWorkout.Sport} ({selectedWorkout.Date:yyyy-MM-dd HH:mm})";
                worksheetLaps.Cell("A1").Style.Font.Bold = true;
                worksheetLaps.Cell("A1").Style.Font.FontSize = 12;
                string[] lapHeaders = {
                    "Lap #", $"Distance ({distUnit})", "Split Time", $"Avg Pace ({paceUnit})",
                    "Avg HR (bpm)", "Max HR (bpm)", $"Ascent ({elevUnit})"
                };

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
                    double lapPaceMin = lap.AvgPaceMinPerMile > 0 ? lap.AvgPaceMinPerMile / distFactor : 0;
                    string formattedLapPace = lapPaceMin > 0 && lapPaceMin < 60
                    ? $"{(int)lapPaceMin}:{(int)((lapPaceMin % 1) * 60):D2} /{distUnit}"
                    : "--";
                    worksheetLaps.Cell(excelRow, 1).Value = lap.LapNumber;
                    worksheetLaps.Cell(excelRow, 2).Value = Math.Round(lap.DistanceMiles * distFactor, 2);
                    worksheetLaps.Cell(excelRow, 3).Value = lap.FormattedDuration;
                    worksheetLaps.Cell(excelRow, 4).Value = formattedLapPace;
                    worksheetLaps.Cell(excelRow, 5).Value = lap.AvgHeartRate;
                    worksheetLaps.Cell(excelRow, 6).Value = lap.MaxHeartRate;
                    worksheetLaps.Cell(excelRow, 7).Value = (int)Math.Round(lap.AscentFeet * elevFactor);
                }
                var lapTable = worksheetLaps.Range(3, 1, selectedLaps.Count + 3, lapHeaders.Length).CreateTable("LapSplitsTable");
                lapTable.Theme = XLTableTheme.TableStyleMedium2;
                worksheetLaps.Columns().AdjustToContents();
            }

            // Sheet 5: Training Plan Compliance (Planned vs. Completed + Right-Side Per-Activity Summary)
            List<PlannedWorkoutEntry> planEntries = WeeklyPlanManager.Load();

            if(planEntries.Count > 0) {
                DateTime minExportDate = workouts.Count > 0 ? workouts.Min(w => w.Date.Date) : DateTime.Today.AddDays(-30);
                DateTime maxExportDate = workouts.Count > 0 ? workouts.Max(w => w.Date.Date) : DateTime.Today;
                // Auto-match un-overridden sessions against all loaded workouts before exporting
                WeeklyPlanManager.AutoMatchRange(planEntries, allWorkouts ?? workouts, minExportDate, maxExportDate, overwriteManual: false);
                var scopedPlan = planEntries
                .Where(p => p.Date.Date >= minExportDate && p.Date.Date <= maxExportDate)
                .OrderBy(p => p.Date)
                .ToList();
                // Fall back to all saved plan entries if none fall strictly inside the filtered workout dates
                if(scopedPlan.Count == 0)
                    scopedPlan = planEntries.OrderBy(p => p.Date).ToList();
                var worksheetPlan = workbook.Worksheets.Add("Training Plan Compliance");
                string[] planHeaders = {
                    "Date", "Activity", "Workout Type", "Status",
                    $"Planned Distance ({distUnit})", $"Completed Distance ({distUnit})", "Distance Compliance %",
                    "Planned Time", "Completed Time", "Focus / Notes"
                };

                for(int colIndex = 0; colIndex < planHeaders.Length; colIndex++) {
                    var headerCell = worksheetPlan.Cell(1, colIndex + 1);
                    headerCell.Value = planHeaders[colIndex];
                    headerCell.Style.Font.Bold = true;
                    headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                    headerCell.Style.Font.FontColor = XLColor.White;
                }

                for(int i = 0; i < scopedPlan.Count; i++) {
                    PlannedWorkoutEntry entry = scopedPlan[i];
                    int excelRow = i + 2;
                    TimeSpan planTs = TimeSpan.FromSeconds(Math.Max(0, entry.PlannedDurationSeconds));
                    TimeSpan doneTs = TimeSpan.FromSeconds(Math.Max(0, entry.CompletedDurationSeconds));
                    worksheetPlan.Cell(excelRow, 1).Value = entry.Date.Date;
                    worksheetPlan.Cell(excelRow, 1).Style.DateFormat.Format = "yyyy-mm-dd";
                    worksheetPlan.Cell(excelRow, 2).Value = WeeklyPlanManager.NormalizeActivityLabel(entry.Sport);
                    worksheetPlan.Cell(excelRow, 3).Value = entry.WorkoutType;
                    worksheetPlan.Cell(excelRow, 4).Value = entry.Status;
                    worksheetPlan.Cell(excelRow, 5).Value = Math.Round(entry.PlannedDistanceMiles * distFactor, 2);
                    worksheetPlan.Cell(excelRow, 6).Value = Math.Round(entry.CompletedDistanceMiles * distFactor, 2);
                    worksheetPlan.Cell(excelRow, 7).FormulaA1 = $"=IF(E{excelRow}>0, F{excelRow}/E{excelRow}, IF(D{excelRow}=\"Completed\", 1, 0))";
                    worksheetPlan.Cell(excelRow, 8).Value = entry.PlannedDurationSeconds > 0
                    ? $"{(int)planTs.TotalHours:D2}:{planTs.Minutes:D2}:{planTs.Seconds:D2}"
                    : "--";
                    worksheetPlan.Cell(excelRow, 9).Value = entry.CompletedDurationSeconds > 0
                    ? $"{(int)doneTs.TotalHours:D2}:{doneTs.Minutes:D2}:{doneTs.Seconds:D2}"
                    : "--";
                    worksheetPlan.Cell(excelRow, 10).Value = entry.Title;
                    XLColor statusColor = entry.Status switch {
                        "Completed" => XLColor.FromHtml("#2EA043"),
                        "Partial" => XLColor.FromHtml("#DB6D28"),
                        "Missed" => XLColor.FromHtml("#DA3633"),
                        _ => XLColor.FromHtml("#1F4E78")
                    };
                    worksheetPlan.Cell(excelRow, 4).Style.Font.FontColor = statusColor;
                    worksheetPlan.Cell(excelRow, 4).Style.Font.Bold = true;
                }
                int lastPlanRow = scopedPlan.Count + 1;
                worksheetPlan.Range($"E2:F{lastPlanRow}").Style.NumberFormat.Format = "0.00";
                worksheetPlan.Range($"G2:G{lastPlanRow}").Style.NumberFormat.Format = "0.0%";
                var planTable = worksheetPlan.Range(1, 1, lastPlanRow, planHeaders.Length).CreateTable("TrainingPlanTable");
                planTable.Theme = XLTableTheme.TableStyleMedium2;
                // Overall summary totals row directly beneath the left table
                int summaryRow = lastPlanRow + 1;
                worksheetPlan.Cell(summaryRow, 1).Value = "TOTAL / OVERALL";
                worksheetPlan.Cell(summaryRow, 4).FormulaA1 = $"=COUNTIF(D2:D{lastPlanRow}, \"Completed\")&\" / \"&COUNTA(D2:D{lastPlanRow})&\" Done\"";
                worksheetPlan.Cell(summaryRow, 5).FormulaA1 = $"=SUM(E2:E{lastPlanRow})";
                worksheetPlan.Cell(summaryRow, 6).FormulaA1 = $"=SUM(F2:F{lastPlanRow})";
                worksheetPlan.Cell(summaryRow, 7).FormulaA1 = $"=IF(E{summaryRow}>0, F{summaryRow}/E{summaryRow}, AVERAGE(G2:G{lastPlanRow}))";
                worksheetPlan.Range(summaryRow, 1, summaryRow, planHeaders.Length).Style.Font.Bold = true;
                worksheetPlan.Range($"E{summaryRow}:F{summaryRow}").Style.NumberFormat.Format = "0.00";
                worksheetPlan.Cell(summaryRow, 7).Style.NumberFormat.Format = "0.0%";
                // Right-side Per-Activity Planned vs. Completed Summary Table (Columns L–Q, leaving Column K as a spacer)
                const int actStartCol = 12; // Column L
                string[] actHeaders = {
                    "Activity", "Planned Sessions", "Completed Sessions",
                    $"Planned Distance ({distUnit})", $"Completed Distance ({distUnit})", "Activity Compliance %"
                };

                for(int colOffset = 0; colOffset < actHeaders.Length; colOffset++) {
                    var headerCell = worksheetPlan.Cell(1, actStartCol + colOffset);
                    headerCell.Value = actHeaders[colOffset];
                    headerCell.Style.Font.Bold = true;
                    headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F5597");
                    headerCell.Style.Font.FontColor = XLColor.White;
                }
                List<string> activities = scopedPlan.Select(p => WeeklyPlanManager.NormalizeActivityLabel(p.Sport))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(a => a)
                .ToList();

                for(int idx = 0; idx < activities.Count; idx++) {
                    int row = idx + 2;
                    worksheetPlan.Cell(row, actStartCol).Value = activities[idx];
                    worksheetPlan.Cell(row, actStartCol + 1).FormulaA1 = $"=COUNTIF($B$2:$B${lastPlanRow}, L{row})";
                    worksheetPlan.Cell(row, actStartCol + 2).FormulaA1 = $"=COUNTIFS($B$2:$B${lastPlanRow}, L{row}, $D$2:$D${lastPlanRow}, \"Completed\")";
                    worksheetPlan.Cell(row, actStartCol + 3).FormulaA1 = $"=SUMIF($B$2:$B${lastPlanRow}, L{row}, $E$2:$E${lastPlanRow})";
                    worksheetPlan.Cell(row, actStartCol + 4).FormulaA1 = $"=SUMIF($B$2:$B${lastPlanRow}, L{row}, $F$2:$F${lastPlanRow})";
                    worksheetPlan.Cell(row, actStartCol + 5).FormulaA1 = $"=IF(O{row}>0, P{row}/O{row}, IF(M{row}>0, N{row}/M{row}, 0))";
                }
                int lastActRow = activities.Count + 1;
                var actSummaryTable = worksheetPlan.Range(1, actStartCol, lastActRow, actStartCol + actHeaders.Length - 1)
                .CreateTable("ActivityComplianceTable");
                actSummaryTable.Theme = XLTableTheme.TableStyleMedium2;
                int actTotalRow = lastActRow + 1;
                worksheetPlan.Cell(actTotalRow, actStartCol).Value = "TOTAL";
                worksheetPlan.Cell(actTotalRow, actStartCol + 1).FormulaA1 = $"=SUM(M2:M{lastActRow})";
                worksheetPlan.Cell(actTotalRow, actStartCol + 2).FormulaA1 = $"=SUM(N2:N{lastActRow})";
                worksheetPlan.Cell(actTotalRow, actStartCol + 3).FormulaA1 = $"=SUM(O2:O{lastActRow})";
                worksheetPlan.Cell(actTotalRow, actStartCol + 4).FormulaA1 = $"=SUM(P2:P{lastActRow})";
                worksheetPlan.Cell(actTotalRow, actStartCol + 5).FormulaA1 = $"=IF(O{actTotalRow}>0, P{actTotalRow}/O{actTotalRow}, IF(M{actTotalRow}>0, N{actTotalRow}/M{actTotalRow}, 0))";
                worksheetPlan.Range(actTotalRow, actStartCol, actTotalRow, actStartCol + actHeaders.Length - 1).Style.Font.Bold = true;
                worksheetPlan.Range($"O2:P{actTotalRow}").Style.NumberFormat.Format = "0.00";
                worksheetPlan.Range($"Q2:Q{actTotalRow}").Style.NumberFormat.Format = "0.0%";
                worksheetPlan.Columns(1, 9).AdjustToContents();
                worksheetPlan.Column(10).Width = 42;
                worksheetPlan.Column(10).Style.Alignment.WrapText = true;
                worksheetPlan.Column(11).Width = 4;
                worksheetPlan.Columns(actStartCol, actStartCol + actHeaders.Length - 1).AdjustToContents();
            }

            // Sheet 6: Multi-Sport Bricks & Stage Races (when bricks or stage blocks are detected)
            if(dataStore != null) {
                List<GroupedWorkoutEvent> groupedEvents = WorkoutHelper.DetectBricksAndStages(workouts, dataStore);

                if(groupedEvents.Count > 0) {
                    var worksheetGroups = workbook.Worksheets.Add("Bricks & Stage Races");
                    string[] groupHeaders = {
                        "Date", "Group Type", "Disciplines / Stages", "Segments",
                        $"Total Distance ({distUnit})", "Active Time", "Transition / Gap", $"Ascent ({elevUnit})"
                    };
                    // Style header row
                    for(int colIndex = 0; colIndex < groupHeaders.Length; colIndex++) {
                        var headerCell = worksheetGroups.Cell(1, colIndex + 1);
                        headerCell.Value = groupHeaders[colIndex];
                        headerCell.Style.Font.Bold = true;
                        headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                        headerCell.Style.Font.FontColor = XLColor.White;
                    }

                    // Populate each detected Brick or Multi-Day Stage Race row
                    for(int i = 0; i < groupedEvents.Count; i++) {
                        GroupedWorkoutEvent ev = groupedEvents[i];
                        int excelRow = i + 2;
                        string dateLabel = ev.StartDate.Date == ev.EndDate.Date
                        ? $"{ev.StartDate:MM/dd/yyyy}"
                        : $"{ev.StartDate:MM/dd/yyyy} → {ev.EndDate:MM/dd/yyyy}";
                        string transitionLabel = ev.TransitionOrGapTime > TimeSpan.Zero
                        ? $"{(int)ev.TransitionOrGapTime.TotalMinutes}m {ev.TransitionOrGapTime.Seconds}s"
                        : "--";
                        worksheetGroups.Cell(excelRow, 1).Value = dateLabel;
                        worksheetGroups.Cell(excelRow, 2).Value = ev.GroupType;
                        worksheetGroups.Cell(excelRow, 3).Value = ev.Disciplines;
                        worksheetGroups.Cell(excelRow, 4).Value = ev.SegmentCount;
                        worksheetGroups.Cell(excelRow, 5).Value = Math.Round(ev.TotalMiles * distFactor, 2);
                        worksheetGroups.Cell(excelRow, 6).Value = $"{(int)ev.ActiveTime.TotalHours}h {ev.ActiveTime.Minutes:D2}m";
                        worksheetGroups.Cell(excelRow, 7).Value = transitionLabel;
                        worksheetGroups.Cell(excelRow, 8).Value = (int)Math.Round(ev.TotalAscentFeet * elevFactor);
                    }
                    int lastGroupRow = groupedEvents.Count + 1;
                    worksheetGroups.Range($"E2:E{lastGroupRow}").Style.NumberFormat.Format = "0.00";
                    worksheetGroups.Range($"H2:H{lastGroupRow}").Style.NumberFormat.Format = "#,##0";
                    // Format as a native Excel table
                    var groupTable = worksheetGroups.Range(1, 1, lastGroupRow, groupHeaders.Length).CreateTable("BricksAndStagesTable");
                    groupTable.Theme = XLTableTheme.TableStyleMedium2;
                    // Add summary totals row directly below the table
                    int groupSummaryRow = lastGroupRow + 1;
                    worksheetGroups.Cell(groupSummaryRow, 1).Value = "TOTAL";
                    worksheetGroups.Cell(groupSummaryRow, 4).FormulaA1 = $"=SUM(D2:D{lastGroupRow})";
                    worksheetGroups.Cell(groupSummaryRow, 5).FormulaA1 = $"=SUM(E2:E{lastGroupRow})";
                    worksheetGroups.Cell(groupSummaryRow, 8).FormulaA1 = $"=SUM(H2:H{lastGroupRow})";
                    worksheetGroups.Range(groupSummaryRow, 1, groupSummaryRow, groupHeaders.Length).Style.Font.Bold = true;
                    worksheetGroups.Cell(groupSummaryRow, 5).Style.NumberFormat.Format = "0.00";
                    worksheetGroups.Cell(groupSummaryRow, 8).Style.NumberFormat.Format = "#,##0";
                    worksheetGroups.Columns().AdjustToContents();
                }
            }

            // Sheet 7: Race Countdown & Mileage Goals (Weekly/Annual Run, Bike, Swim + Upcoming Target Races)
            if(dataStore != null) {
                bool hasAnyGoal = dataStore.WeeklyMileageGoal > 0 || dataStore.AnnualMileageGoal > 0 ||
                dataStore.WeeklyBikeGoal > 0 || dataStore.AnnualBikeGoal > 0 ||
                dataStore.WeeklySwimGoal > 0 || dataStore.AnnualSwimGoal > 0 || dataStore.WeeklyWalkGoal > 0 || dataStore.AnnualWalkGoal > 0 || dataStore.WeeklyHikeGoal > 0 || dataStore.AnnualHikeGoal > 0;
                bool hasRaces = dataStore.TargetRaces.Count > 0;

                if(hasAnyGoal || hasRaces) {
                    var worksheetGoals = workbook.Worksheets.Add("Race & Goals");
                    List<WorkoutSummary> goalWorkouts = allWorkouts ?? workouts;
                    double swimFactor = isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile;
                    string swimUnit = isMetric ? "m" : "yd";
                    int nextRow = 1;
                    // Section A: Weekly & Annual Discipline Goals Table (when any goal > 0)
                    if(hasAnyGoal) {
                        worksheetGoals.Cell(nextRow, 1).Value = $"Weekly & Annual Training Goals (As of {DateTime.Today:MM/dd/yyyy})";
                        worksheetGoals.Cell(nextRow, 1).Style.Font.Bold = true;
                        worksheetGoals.Cell(nextRow, 1).Style.Font.FontSize = 12;
                        nextRow += 2;
                        int goalHeaderRow = nextRow;
                        string[] goalHeaders = {
                            "Discipline", "Unit",
                            "Weekly Logged", "Weekly Goal", "Weekly %",
                            "Annual Logged", "Annual Goal", "Annual %"
                        };

                        for(int colIndex = 0; colIndex < goalHeaders.Length; colIndex++) {
                            var headerCell = worksheetGoals.Cell(goalHeaderRow, colIndex + 1);
                            headerCell.Value = goalHeaders[colIndex];
                            headerCell.Style.Font.Bold = true;
                            headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                            headerCell.Style.Font.FontColor = XLColor.White;
                        }
                        var disciplineRows = new List<(string Name, double WeeklyGoalMi, double AnnualGoalMi, bool IsSwim)>();

                        if(dataStore.WeeklyMileageGoal > 0 || dataStore.AnnualMileageGoal > 0)
                            disciplineRows.Add(("Run", dataStore.WeeklyMileageGoal, dataStore.AnnualMileageGoal, false));

                        if(dataStore.WeeklyBikeGoal > 0 || dataStore.AnnualBikeGoal > 0)
                            disciplineRows.Add(("Bike", dataStore.WeeklyBikeGoal, dataStore.AnnualBikeGoal, false));

                        if(dataStore.WeeklySwimGoal > 0 || dataStore.AnnualSwimGoal > 0)
                            disciplineRows.Add(("Swim", dataStore.WeeklySwimGoal, dataStore.AnnualSwimGoal, true));

                        if(dataStore.WeeklyWalkGoal > 0 || dataStore.AnnualWalkGoal > 0)
                            disciplineRows.Add(("Walk", dataStore.WeeklyWalkGoal, dataStore.AnnualWalkGoal, false));

                        if(dataStore.WeeklyHikeGoal > 0 || dataStore.AnnualHikeGoal > 0)
                            disciplineRows.Add(("Hike", dataStore.WeeklyHikeGoal, dataStore.AnnualHikeGoal, false));

                        for(int i = 0; i < disciplineRows.Count; i++) {
                            var disc = disciplineRows[i];
                            int row = goalHeaderRow + 1 + i;
                            MileageGoalProgress prog = DashboardLogic.CalculateSportMileageGoalProgress(
                                goalWorkouts,
                                disc.Name,
                                disc.WeeklyGoalMi,
                                disc.AnnualGoalMi,
                                DateTime.Today);
                            double unitScale = disc.IsSwim ? swimFactor : distFactor;
                            string unitLabel = disc.IsSwim ? swimUnit : distUnit;
                            string numFmt = disc.IsSwim ? "#,##0" : "0.0";
                            worksheetGoals.Cell(row, 1).Value = disc.Name;
                            worksheetGoals.Cell(row, 2).Value = unitLabel;
                            worksheetGoals.Cell(row, 3).Value = Math.Round(prog.CurrentWeekMiles * unitScale, disc.IsSwim ? 0 : 2);
                            worksheetGoals.Cell(row, 4).Value = Math.Round(disc.WeeklyGoalMi * unitScale, disc.IsSwim ? 0 : 2);
                            worksheetGoals.Cell(row, 5).FormulaA1 = $"=IF(D{row}>0, C{row}/D{row}, 0)";
                            worksheetGoals.Cell(row, 6).Value = Math.Round(prog.CurrentYearMiles * unitScale, disc.IsSwim ? 0 : 2);
                            worksheetGoals.Cell(row, 7).Value = Math.Round(disc.AnnualGoalMi * unitScale, disc.IsSwim ? 0 : 2);
                            worksheetGoals.Cell(row, 8).FormulaA1 = $"=IF(G{row}>0, F{row}/G{row}, 0)";
                            worksheetGoals.Range($"C{row}:D{row}").Style.NumberFormat.Format = numFmt;
                            worksheetGoals.Range($"F{row}:G{row}").Style.NumberFormat.Format = numFmt;
                            worksheetGoals.Cell(row, 5).Style.NumberFormat.Format = "0.0%";
                            worksheetGoals.Cell(row, 8).Style.NumberFormat.Format = "0.0%";
                        }
                        int lastGoalRow = goalHeaderRow + disciplineRows.Count;
                        var goalTable = worksheetGoals.Range(goalHeaderRow, 1, lastGoalRow, goalHeaders.Length)
                        .CreateTable("MileageGoalsTable");
                        goalTable.Theme = XLTableTheme.TableStyleMedium2;
                        nextRow = lastGoalRow + 3;
                    }

                    // Section B: Upcoming Target Races Table (when target races exist)
                    if(hasRaces) {
                        worksheetGoals.Cell(nextRow, 1).Value = "Upcoming Target Races & Pace Targets";
                        worksheetGoals.Cell(nextRow, 1).Style.Font.Bold = true;
                        worksheetGoals.Cell(nextRow, 1).Style.Font.FontSize = 12;
                        nextRow += 2;
                        int raceHeaderRow = nextRow;
                        string[] raceHeaders = {
                            "Race Name", "Sport / Event", "Race Date", "Countdown",
                            $"Distance ({distUnit})", "Goal Time", "Required Pace / Speed", "Taper Starts"
                        };

                        for(int colIndex = 0; colIndex < raceHeaders.Length; colIndex++) {
                            var headerCell = worksheetGoals.Cell(raceHeaderRow, colIndex + 1);
                            headerCell.Value = raceHeaders[colIndex];
                            headerCell.Style.Font.Bold = true;
                            headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F5597");
                            headerCell.Style.Font.FontColor = XLColor.White;
                        }
                        var sortedRaces = dataStore.TargetRaces.OrderBy(r => r.RaceDate).ToList();
                        string swimPaceUnit = isMetric ? "/100m" : "/100yd";
                        string runPaceUnit = isMetric ? "/km" : "/mi";

                        for(int i = 0; i < sortedRaces.Count; i++) {
                            TargetRaceEntry race = sortedRaces[i];
                            int row = raceHeaderRow + 1 + i;
                            RacePlanSummary plan = DashboardLogic.CalculateRacePlan(race, DateTime.Today);
                            string countdown = plan.DaysRemaining > 0
                            ? $"{plan.DaysRemaining} days"
                            : plan.DaysRemaining == 0
                            ? "RACE DAY!"
                            : $"{Math.Abs(plan.DaysRemaining)}d ago";
                            bool isFixed = plan.Sport.Equals("Fixed Time", StringComparison.OrdinalIgnoreCase);
                            string sportDisplay = isFixed && !string.IsNullOrEmpty(race.FixedTimeDiscipline)
                            ? $"Fixed Time ({race.FixedTimeDiscipline})"
                            : plan.Sport;
                            string distDisplay = plan.Sport.Equals("Triathlon", StringComparison.OrdinalIgnoreCase) &&
                            (race.SwimMiles > 0 || race.BikeMiles > 0 || race.RunMiles > 0)
                            ? $"{race.SwimMiles * distFactor:F2} swim + {race.BikeMiles * distFactor:F2} bike + {race.RunMiles * distFactor:F2} run ({plan.DistanceMiles * distFactor:F2} {distUnit})"
                            : $"{plan.DistanceMiles * distFactor:F2} {distUnit}";
                            string effectiveDisc = isFixed ? (race.FixedTimeDiscipline ?? "Run") : plan.Sport;
                            string paceOrSpeed = plan.GoalDuration.TotalSeconds <= 0
                            ? "--"
                            : effectiveDisc.Contains("Bike", StringComparison.OrdinalIgnoreCase) ||
                            effectiveDisc.Equals("Cycling", StringComparison.OrdinalIgnoreCase) ||
                            effectiveDisc.Equals("Triathlon", StringComparison.OrdinalIgnoreCase)
                            ? (isMetric ? $"{plan.RequiredSpeedMph * MilesToKm:F1} km/h" : $"{plan.RequiredSpeedMph:F1} mph")
                            : effectiveDisc.Contains("Swim", StringComparison.OrdinalIgnoreCase)
                            ? $"{DashboardLogic.FormatPaceMinutes(isMetric ? plan.RequiredPaceMinPerKm / 10.0 : plan.RequiredPacePer100Yards)} {swimPaceUnit}"
                            : $"{DashboardLogic.FormatPaceMinutes(isMetric ? plan.RequiredPaceMinPerKm : plan.RequiredPaceMinPerMile)} {runPaceUnit}";
                            string durationDisplay = plan.GoalDuration.TotalSeconds > 0
                            ? $"{(int)plan.GoalDuration.TotalHours}h {plan.GoalDuration.Minutes:D2}m {plan.GoalDuration.Seconds:D2}s"
                            : "--";
                            worksheetGoals.Cell(row, 1).Value = plan.Name;
                            worksheetGoals.Cell(row, 2).Value = sportDisplay;
                            worksheetGoals.Cell(row, 3).Value = plan.RaceDate;
                            worksheetGoals.Cell(row, 3).Style.DateFormat.Format = "yyyy-mm-dd";
                            worksheetGoals.Cell(row, 4).Value = countdown;
                            worksheetGoals.Cell(row, 5).Value = distDisplay;
                            worksheetGoals.Cell(row, 6).Value = isFixed ? $"Fixed: {durationDisplay}" : durationDisplay;
                            worksheetGoals.Cell(row, 7).Value = paceOrSpeed;
                            worksheetGoals.Cell(row, 8).Value = plan.RecommendedTaperStart;
                            worksheetGoals.Cell(row, 8).Style.DateFormat.Format = "yyyy-mm-dd";
                        }
                        int lastRaceRow = raceHeaderRow + sortedRaces.Count;
                        var raceTable = worksheetGoals.Range(raceHeaderRow, 1, lastRaceRow, raceHeaders.Length)
                        .CreateTable("TargetRacesTable");
                        raceTable.Theme = XLTableTheme.TableStyleMedium2;
                    }
                    worksheetGoals.Columns().AdjustToContents();
                }
            }

            workbook.SaveAs(savePath);
        }
    }
}

