// =============================================================================
// File: GpxWaypointExtractor.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Extracts and snaps GPX waypoints or generates uniform distance
//              splits when a GPX file contains no waypoints.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SpartanMetrics {
    /// <summary>
    /// Extracts GPX waypoints or generates uniform course checkpoints.
    /// </summary>
    public static class GpxWaypointExtractor {
        /// <summary>
        /// Snaps GPX waypoint elements onto the parsed course track.
        /// </summary>
        /// <param name="wptElements">XML waypoint elements from the GPX document.</param>
        /// <param name="ns">XML namespace of the GPX root.</param>
        /// <param name="course">Parsed GPX course containing trackpoints.</param>
        /// <returns>Ordered list of snapped <see cref="CourseCheckpoint"/> instances.</returns>
        public static List<CourseCheckpoint> ExtractAndSnapWaypoints(List<XElement> wptElements, XNamespace ns, ParsedGpxCourse course) {
            List<CourseCheckpoint> list = new List<CourseCheckpoint>();
            Regex distRegex = new Regex(@"Distance\s*:\s*([0-9]+(?:[.,][0-9]+)?)", RegexOptions.IgnoreCase);

            for (int i = 0; i < wptElements.Count; i++) {
                XElement w = wptElements[i];
                double lat = CourseGeoMath.ParseFlexibleDouble(w.Attribute("lat")?.Value);
                double lon = CourseGeoMath.ParseFlexibleDouble(w.Attribute("lon")?.Value);
                string rawName = (w.Element(ns + "name")?.Value ?? $"WP {i + 1}").Trim().TrimEnd(':');
                string cleanDesc = Regex.Replace(w.Element(ns + "desc")?.Value ?? string.Empty, "<.*?>", " ").Trim();
                string sym = (w.Element(ns + "sym")?.Value ?? string.Empty).Trim();

                int nearestIdx = CourseGeoMath.FindNearestTrackPointIndex(course.TrackPoints, lat, lon);
                double snappedDistKm = course.TrackPoints[nearestIdx].CumulativeDistanceKm;

                Match m = distRegex.Match(cleanDesc);
                if (m.Success) {
                    double parsedKm = CourseGeoMath.ParseFlexibleDouble(m.Groups[1].Value);
                    if (Math.Abs(parsedKm - snappedDistKm) <= Math.Max(3.0, course.TotalDistanceKm * 0.05))
                        snappedDistKm = parsedKm;
                }

                CourseCheckpointCategory cat = ClassifyCheckpoint(i, wptElements.Count, snappedDistKm, course.TotalDistanceKm, sym, cleanDesc);
                list.Add(new CourseCheckpoint {
                    Name = rawName,
                    Notes = cleanDesc,
                    Latitude = lat,
                    Longitude = lon,
                    DistanceKm = snappedDistKm,
                    ElevationMeters = course.TrackPoints[nearestIdx].SmoothedElevationMeters,
                    Category = cat
                });
            }

            return list.OrderBy(c => c.DistanceKm).ToList();
        }

        /// <summary>
        /// Generates evenly spaced checkpoints when a GPX file has no waypoints.
        /// </summary>
        /// <param name="course">Parsed GPX course.</param>
        /// <param name="intervalKm">Split interval in kilometers.</param>
        /// <returns>Ordered list of uniform <see cref="CourseCheckpoint"/> instances.</returns>
        public static List<CourseCheckpoint> GenerateUniformCheckpoints(ParsedGpxCourse course, double intervalKm) {
            double stepKm = Math.Max(1.0, intervalKm);
            List<CourseCheckpoint> list = new List<CourseCheckpoint> {
                new CourseCheckpoint {
                    Name = "Start",
                    DistanceKm = 0.0,
                    Latitude = course.TrackPoints[0].Latitude,
                    Longitude = course.TrackPoints[0].Longitude,
                    ElevationMeters = course.TrackPoints[0].SmoothedElevationMeters,
                    Category = CourseCheckpointCategory.Start
                }
            };

            int splitNum = 1;
            for (double d = stepKm; d < course.TotalDistanceKm - 0.5; d += stepKm) {
                CourseTrackPoint pt = CourseGeoMath.InterpolateTrackPointAtDistance(course.TrackPoints, d);
                list.Add(new CourseCheckpoint {
                    Name = $"Split {splitNum++}",
                    DistanceKm = d,
                    Latitude = pt.Latitude,
                    Longitude = pt.Longitude,
                    ElevationMeters = pt.SmoothedElevationMeters,
                    Category = CourseCheckpointCategory.StandardAid
                });
            }

            CourseTrackPoint endPt = course.TrackPoints[course.TrackPoints.Count - 1];
            list.Add(new CourseCheckpoint {
                Name = "Finish",
                DistanceKm = course.TotalDistanceKm,
                Latitude = endPt.Latitude,
                Longitude = endPt.Longitude,
                ElevationMeters = endPt.SmoothedElevationMeters,
                Category = CourseCheckpointCategory.Finish
            });

            return list;
        }

        /// <summary>
        /// Member: private static CourseCheckpointCategory ClassifyCheckpoint(int idx, int total, double distKm, double totalKm, string sym, string desc).
        /// </summary>
        private static CourseCheckpointCategory ClassifyCheckpoint(int idx, int total, double distKm, double totalKm, string sym, string desc) {
            if (idx == 0 && distKm < 0.5)
                return CourseCheckpointCategory.Start;
            if (idx == total - 1 && Math.Abs(distKm - totalKm) < 1.5)
                return CourseCheckpointCategory.Finish;
            if (sym.Contains("icon-3", StringComparison.OrdinalIgnoreCase)
                || desc.Contains("medical", StringComparison.OrdinalIgnoreCase)
                || desc.Contains("major", StringComparison.OrdinalIgnoreCase)
                || desc.Contains("crew", StringComparison.OrdinalIgnoreCase))
                return CourseCheckpointCategory.MajorAidOrCrew;
            return CourseCheckpointCategory.StandardAid;
        }
    }
}

