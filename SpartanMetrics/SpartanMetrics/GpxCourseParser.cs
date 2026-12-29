// =============================================================================
// File: GpxCourseParser.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Generic GPX 1.0/1.1 track/route parser and elevation smoother.
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SpartanMetrics {
    /// <summary>
    /// Parses arbitrary GPX files into normalized trackpoints, gradients, and checkpoints.
    /// </summary>
    public static class GpxCourseParser {
        /// <summary>
        /// Parses a GPX file containing tracks or routes and optional waypoints.
        /// </summary>
        /// <param name="gpxFilePath">Full path to the .gpx file.</param>
        /// <param name="autoSplitIntervalKm">Fallback split interval in km when no waypoints exist.</param>
        /// <returns>A populated <see cref="ParsedGpxCourse"/> instance.</returns>
        public static ParsedGpxCourse ParseGpxFile(string gpxFilePath, double autoSplitIntervalKm = 10.0) {
            if (string.IsNullOrWhiteSpace(gpxFilePath) || !File.Exists(gpxFilePath))
                throw new FileNotFoundException("GPX file was not found.", gpxFilePath);

            XDocument doc = XDocument.Load(gpxFilePath);
            XNamespace ns = doc.Root?.GetDefaultNamespace() ?? XNamespace.None;

            string courseName = doc.Descendants(ns + "trk").Elements(ns + "name").FirstOrDefault()?.Value
                ?? doc.Descendants(ns + "rte").Elements(ns + "name").FirstOrDefault()?.Value
                ?? Path.GetFileNameWithoutExtension(gpxFilePath).Replace(" (Merged)", "", StringComparison.OrdinalIgnoreCase).Replace("_Merged", "", StringComparison.OrdinalIgnoreCase).Trim();

            List<XElement> rawPoints = doc.Descendants(ns + "trkpt").ToList();
            if (rawPoints.Count == 0)
                rawPoints = doc.Descendants(ns + "rtept").ToList();
            if (rawPoints.Count < 2)
                throw new InvalidDataException("GPX file must contain at least two trackpoints or routepoints.");

            List<CourseTrackPoint> trackPoints = new List<CourseTrackPoint>(rawPoints.Count);
            bool anyElevation = false;

            foreach (XElement pt in rawPoints) {
                XElement? eleEl = pt.Element(ns + "ele");
                bool hasEle = eleEl != null && !string.IsNullOrWhiteSpace(eleEl.Value);
                double ele = hasEle ? CourseGeoMath.ParseFlexibleDouble(eleEl.Value) : 0.0;
                if (hasEle)
                    anyElevation = true;

                trackPoints.Add(new CourseTrackPoint {
                    Latitude = CourseGeoMath.ParseFlexibleDouble(pt.Attribute("lat")?.Value),
                    Longitude = CourseGeoMath.ParseFlexibleDouble(pt.Attribute("lon")?.Value),
                    RawElevationMeters = ele,
                    SmoothedElevationMeters = ele,
                    HasElevation = hasEle
                });
            }

            CourseGeoMath.ComputeCumulativeDistances(trackPoints);
            ParsedGpxCourse course = new ParsedGpxCourse {
                CourseName = courseName.Replace(" (Merged)", "", StringComparison.OrdinalIgnoreCase).Replace("_Merged", "", StringComparison.OrdinalIgnoreCase).Trim(),
                SourceFilePath = gpxFilePath,
                TrackPoints = trackPoints,
                TotalDistanceKm = trackPoints[trackPoints.Count - 1].CumulativeDistanceKm,
                HasElevationData = anyElevation
            };

            if (anyElevation)
                RecalculateElevationMetrics(course);

            List<XElement> wptElements = doc.Descendants(ns + "wpt").ToList();
            course.Checkpoints = wptElements.Count > 0
                ? GpxWaypointExtractor.ExtractAndSnapWaypoints(wptElements, ns, course)
                : GpxWaypointExtractor.GenerateUniformCheckpoints(course, autoSplitIntervalKm);

            return course;
        }

        /// <summary>
        /// Smooths elevation noise and updates point gradients and total ascent/descent metrics.
        /// </summary>
        /// <param name="course">The course whose elevation metrics should be recalculated.</param>
        public static void RecalculateElevationMetrics(ParsedGpxCourse course) {
            List<CourseTrackPoint> pts = course.TrackPoints;
            if (pts.Count == 0)
                return;

            int halfWindow = Math.Max(2, Math.Min(12, pts.Count / 150));
            for (int i = 0; i < pts.Count; i++) {
                int lo = Math.Max(0, i - halfWindow);
                int hi = Math.Min(pts.Count - 1, i + halfWindow);
                double sum = 0.0;
                for (int j = lo; j <= hi; j++)
                    sum += pts[j].RawElevationMeters;
                pts[i].SmoothedElevationMeters = sum / (hi - lo + 1);
            }

            double ascent = 0.0;
            double descent = 0.0;
            double minEle = pts[0].SmoothedElevationMeters;
            double maxEle = pts[0].SmoothedElevationMeters;
            pts[0].Gradient = 0.0;

            for (int i = 1; i < pts.Count; i++) {
                double dMeters = (pts[i].CumulativeDistanceKm - pts[i - 1].CumulativeDistanceKm) * 1000.0;
                double dEle = pts[i].SmoothedElevationMeters - pts[i - 1].SmoothedElevationMeters;
                if (dEle > 0)
                    ascent += dEle;
                else
                    descent += Math.Abs(dEle);

                if (pts[i].SmoothedElevationMeters < minEle)
                    minEle = pts[i].SmoothedElevationMeters;
                if (pts[i].SmoothedElevationMeters > maxEle)
                    maxEle = pts[i].SmoothedElevationMeters;

                pts[i].Gradient = dMeters > 0.5 ? Math.Clamp(dEle / dMeters, -0.35, 0.35) : pts[i - 1].Gradient;
            }

            course.TotalAscentMeters = ascent;
            course.TotalDescentMeters = descent;
            course.MinElevationMeters = minEle;
            course.MaxElevationMeters = maxEle;
        }
    }
}



