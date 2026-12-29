// =============================================================================
// File: CourseLegIntegrator.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Integrates segment speeds and elevation deltas across a single
//              checkpoint-to-checkpoint leg of a GPX course.
// =============================================================================

using System;

namespace SpartanMetrics {
    /// <summary>
    /// Integrates moving duration and elevation gain/loss across a course leg.
    /// </summary>
    public static class CourseLegIntegrator {
        /// <summary>
        /// Integrates segment moving time, ascent, and descent between two distances.
        /// </summary>
        /// <param name="course">Parsed GPX course.</param>
        /// <param name="parameters">Simulation parameters.</param>
        /// <param name="legStartKm">Leg start distance in km.</param>
        /// <param name="legEndKm">Leg end distance in km.</param>
        /// <param name="legDistKm">Total leg distance in km.</param>
        /// <param name="fallbackEle">Fallback elevation in meters if trackpoints are sparse.</param>
        /// <param name="trackCursor">Rolling trackpoint index cursor.</param>
        /// <param name="movingSeconds">Output moving time in seconds.</param>
        /// <param name="ascent">Output ascent in meters.</param>
        /// <param name="descent">Output descent in meters.</param>
        public static void IntegrateLeg(
            ParsedGpxCourse course, CourseSimulationParameters parameters,
            double legStartKm, double legEndKm, double legDistKm, double fallbackEle,
            ref int trackCursor, out double movingSeconds, out double ascent, out double descent) {

            movingSeconds = 0.0;
            ascent = 0.0;
            descent = 0.0;

            while (trackCursor < course.TrackPoints.Count - 2 && course.TrackPoints[trackCursor + 1].CumulativeDistanceKm < legStartKm)
                trackCursor++;

            int idx = trackCursor;
            while (idx < course.TrackPoints.Count - 1 && course.TrackPoints[idx].CumulativeDistanceKm < legEndKm) {
                CourseTrackPoint p1 = course.TrackPoints[idx];
                CourseTrackPoint p2 = course.TrackPoints[idx + 1];
                double segStart = Math.Max(legStartKm, p1.CumulativeDistanceKm);
                double segEnd = Math.Min(legEndKm, p2.CumulativeDistanceKm);
                double segKm = segEnd - segStart;

                if (segKm > 0.0) {
                    double fullSegKm = Math.Max(1e-6, p2.CumulativeDistanceKm - p1.CumulativeDistanceKm);
                    double dEle = (p2.SmoothedElevationMeters - p1.SmoothedElevationMeters) * (segKm / fullSegKm);
                    if (dEle > 0)
                        ascent += dEle;
                    else
                        descent += Math.Abs(dEle);

                    double midProgress = ((segStart + segEnd) * 0.5) / Math.Max(0.001, course.TotalDistanceKm);
                    double midEle = p1.SmoothedElevationMeters + (p2.SmoothedElevationMeters - p1.SmoothedElevationMeters) * 0.5;
                    double grade = course.HasElevationData ? p2.Gradient : 0.0;
                    double speedKmh = CourseSegmentPhysics.CalculateSegmentSpeedKmh(parameters, grade, midProgress, midEle);
                    movingSeconds += (segKm / Math.Max(0.5, speedKmh)) * 3600.0;
                }

                if (p2.CumulativeDistanceKm <= legEndKm)
                    idx++;
                else
                    break;
            }

            if (movingSeconds <= 0.1) {
                double midProgress = ((legStartKm + legEndKm) * 0.5) / Math.Max(0.001, course.TotalDistanceKm);
                double fallbackSpeed = CourseSegmentPhysics.CalculateSegmentSpeedKmh(parameters, 0.0, midProgress, fallbackEle);
                movingSeconds = (legDistKm / Math.Max(0.5, fallbackSpeed)) * 3600.0;
            }
        }
    }
}

