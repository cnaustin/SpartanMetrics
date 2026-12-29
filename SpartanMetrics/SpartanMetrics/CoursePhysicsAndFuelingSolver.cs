// =============================================================================
// File: CoursePhysicsAndFuelingSolver.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Coordinates leg-by-leg pacing splits, arrival timestamps, and
//              thermal fueling targets across any GPX course.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanMetrics {
    /// <summary>
    /// Simulates pacing splits and hourly fueling requirements across any GPX course.
    /// </summary>
    public static class CoursePhysicsAndFuelingSolver {
        /// <summary>
        /// Solves for the required flat pace or cycling wattage needed to finish within a target elapsed duration,
        /// accounting for terrain gradients, station stops, and late-race fatigue drift.
        /// </summary>
        /// <param name="course">Parsed GPX course geometry and checkpoints.</param>
        /// <param name="parameters">Simulation parameters whose pace or wattage will be solved.</param>
        /// <param name="targetFinishTime">Desired total elapsed finish duration from gun start.</param>
        /// <returns>A complete <see cref="CourseSimulationReport"/> matching the target finish time.</returns>
        public static CourseSimulationReport SimulateForTargetFinishTime(ParsedGpxCourse course, CourseSimulationParameters parameters, TimeSpan targetFinishTime) {
            if (parameters.SportMode == CourseSportMode.RunningAndUltra) {
                double lo = 2.0, hi = 35.0;
                for (int i = 0; i < 24; i++) {
                    double mid = (lo + hi) * 0.5;
                    parameters.BaseFlatPaceMinPerKm = mid;
                    CourseSimulationReport probe = SimulateCourse(course, parameters);
                    if (probe.TotalElapsedTime < targetFinishTime)
                        lo = mid;
                    else
                        hi = mid;
                }
                parameters.BaseFlatPaceMinPerKm = (lo + hi) * 0.5;
            }
            else {
                double lo = 40.0, hi = 650.0;
                for (int i = 0; i < 24; i++) {
                    double mid = (lo + hi) * 0.5;
                    parameters.TargetCyclingWatts = mid;
                    CourseSimulationReport probe = SimulateCourse(course, parameters);
                    if (probe.TotalElapsedTime > targetFinishTime)
                        lo = mid;
                    else
                        hi = mid;
                }
                parameters.TargetCyclingWatts = (lo + hi) * 0.5;
            }
            return SimulateCourse(course, parameters);
        }

        /// <summary>
        /// Runs a full course simulation across all parsed or auto-generated checkpoints.
        /// </summary>
        /// <param name="course">Parsed GPX course geometry and checkpoints.</param>
        /// <param name="parameters">Athlete pacing, fatigue, environment, and fueling settings.</param>
        /// <returns>A complete <see cref="CourseSimulationReport"/>.</returns>
        public static CourseSimulationReport SimulateCourse(ParsedGpxCourse course, CourseSimulationParameters parameters) {
            if (course == null || course.TrackPoints.Count < 2)
                throw new ArgumentException("Valid parsed course is required.", nameof(course));

            List<CourseCheckpoint> checkpoints = EnsureEndpoints(course);
            CourseSimulationReport report = new CourseSimulationReport { Course = course, Parameters = parameters };
            TimeSpan elapsed = TimeSpan.Zero;
            TimeSpan movingTotal = TimeSpan.Zero;
            TimeSpan stopTotal = TimeSpan.Zero;
            double carbsTotal = 0.0, fluidMlTotal = 0.0, sodiumTotal = 0.0;
            int cursor = 0;

            for (int c = 1; c < checkpoints.Count; c++) {
                CourseCheckpoint fromCp = checkpoints[c - 1];
                CourseCheckpoint toCp = checkpoints[c];
                double startKm = fromCp.DistanceKm;
                double endKm = Math.Max(startKm + 0.001, toCp.DistanceKm);
                double legKm = endKm - startKm;

                CourseLegIntegrator.IntegrateLeg(course, parameters, startKm, endKm, legKm, toCp.ElevationMeters,
                    ref cursor, out double movSec, out double ascent, out double descent);

                TimeSpan movSpan = TimeSpan.FromSeconds(movSec);
                double stopMin = toCp.Category == CourseCheckpointCategory.MajorAidOrCrew ? parameters.MajorAidStopMinutes
                    : (toCp.Category == CourseCheckpointCategory.StandardAid ? parameters.StandardAidStopMinutes : 0.0);
                TimeSpan stopSpan = TimeSpan.FromMinutes(stopMin);
                DateTime arrival = parameters.RaceStartDateTime.Add(elapsed).Add(movSpan);
                elapsed = elapsed.Add(movSpan).Add(stopSpan);
                movingTotal = movingTotal.Add(movSpan);
                stopTotal = stopTotal.Add(stopSpan);

                double hours = (movSpan + stopSpan).TotalHours;
                double midHour = arrival.Subtract(TimeSpan.FromSeconds(movSec * 0.5)).TimeOfDay.TotalHours;
                double tempC = CourseSegmentPhysics.EstimateAmbientTempC(parameters, midHour, toCp.ElevationMeters);
                double heatMult = tempC > 20.0 ? 1.0 + (tempC - 20.0) * 0.032 : 1.0;
                double humMult = parameters.HumidityPercent > 65.0 ? 1.0 + (parameters.HumidityPercent - 65.0) * 0.004 : 1.0;

                double carbs = parameters.TargetCarbsPerHourGrams * hours;
                double fluid = parameters.BaseFluidPerHourMl * hours * heatMult * humMult;
                double sodium = parameters.BaseSodiumPerHourMg * hours * heatMult;
                carbsTotal += carbs;
                fluidMlTotal += fluid;
                sodiumTotal += sodium;

                double speedKmh = legKm / Math.Max(1e-5, movSpan.TotalHours);
                report.Legs.Add(new CourseLegSimulationResult {
                    LegNumber = c,
                    FromCheckpoint = fromCp.Name,
                    ToCheckpoint = toCp.Name,
                    DestinationCategory = toCp.Category,
                    CumulativeDistanceKm = endKm,
                    LegDistanceKm = legKm,
                    LegAscentMeters = ascent,
                    LegDescentMeters = descent,
                    AverageGradePercent = course.HasElevationData ? ((ascent - descent) / (legKm * 1000.0)) * 100.0 : 0.0,
                    MovingDuration = movSpan,
                    AidStopDuration = stopSpan,
                    CumulativeElapsed = elapsed,
                    EstimatedArrivalTime = arrival,
                    CutoffBuffer = toCp.CutoffElapsed.HasValue ? toCp.CutoffElapsed.Value - elapsed : null,
                    EffectivePaceMinPerKm = 60.0 / Math.Max(0.1, speedKmh),
                    EffectiveSpeedKmh = speedKmh,
                    EstimatedTempC = tempC,
                    LegCarbsGrams = carbs,
                    LegFluidMl = fluid,
                    LegSodiumMg = sodium
                });
            }

            report.TotalMovingTime = movingTotal;
            report.TotalStopTime = stopTotal;
            report.TotalElapsedTime = elapsed;
            report.EstimatedFinishTime = parameters.RaceStartDateTime.Add(elapsed);
            report.AverageMovingSpeedKmh = course.TotalDistanceKm / Math.Max(1e-5, movingTotal.TotalHours);
            report.AverageMovingPaceMinPerKm = 60.0 / Math.Max(0.1, report.AverageMovingSpeedKmh);
            report.TotalCarbsGrams = carbsTotal;
            report.TotalFluidLiters = fluidMlTotal / 1000.0;
            report.TotalSodiumMg = sodiumTotal;
            return report;
        }

        /// <summary>
        /// Ensures start and finish checkpoints exist at the route endpoints.
        /// </summary>
        /// <param name="course">The parsed GPX course.</param>
        /// <returns>Ordered list of checkpoints bounded by Start and Finish.</returns>
        private static List<CourseCheckpoint> EnsureEndpoints(ParsedGpxCourse course) {
            List<CourseCheckpoint> ordered = course.Checkpoints.OrderBy(c => c.DistanceKm).ToList();
            if (ordered.Count == 0 || ordered[0].DistanceKm > 0.05) {
                ordered.Insert(0, new CourseCheckpoint {
                    Name = "Start",
                    DistanceKm = 0.0,
                    Latitude = course.TrackPoints[0].Latitude,
                    Longitude = course.TrackPoints[0].Longitude,
                    ElevationMeters = course.TrackPoints[0].SmoothedElevationMeters,
                    Category = CourseCheckpointCategory.Start
                });
            }
            if (ordered[ordered.Count - 1].DistanceKm < course.TotalDistanceKm - 0.05) {
                CourseTrackPoint last = course.TrackPoints[course.TrackPoints.Count - 1];
                ordered.Add(new CourseCheckpoint {
                    Name = "Finish",
                    DistanceKm = course.TotalDistanceKm,
                    Latitude = last.Latitude,
                    Longitude = last.Longitude,
                    ElevationMeters = last.SmoothedElevationMeters,
                    Category = CourseCheckpointCategory.Finish
                });
            }
            return ordered;
        }
    }
}


