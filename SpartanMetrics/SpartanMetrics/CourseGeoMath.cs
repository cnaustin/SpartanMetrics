// =============================================================================
// File: CourseGeoMath.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Haversine distance, elevation smoothing, and trackpoint
//              interpolation helpers for GPX courses.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;

namespace SpartanMetrics {
    /// <summary>
    /// Provides geospatial distance, smoothing, and interpolation helpers.
    /// </summary>
    public static class CourseGeoMath {
        /// <summary>
        /// Computes great-circle distance in kilometers between two coordinates.
        /// </summary>
        /// <param name="lat1">Origin latitude in degrees.</param>
        /// <param name="lon1">Origin longitude in degrees.</param>
        /// <param name="lat2">Destination latitude in degrees.</param>
        /// <param name="lon2">Destination longitude in degrees.</param>
        /// <returns>Distance in kilometers.</returns>
        public static double HaversineKm(double lat1, double lon1, double lat2, double lon2) {
            const double earthRadiusKm = 6371.0088;
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;
            double a = Math.Sin(dLat * 0.5) * Math.Sin(dLat * 0.5)
                + Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0)
                * Math.Sin(dLon * 0.5) * Math.Sin(dLon * 0.5);
            return earthRadiusKm * 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));
        }

        /// <summary>
        /// Populates cumulative distances across an ordered list of trackpoints.
        /// </summary>
        /// <param name="pts">Ordered trackpoints.</param>
        public static void ComputeCumulativeDistances(List<CourseTrackPoint> pts) {
            pts[0].CumulativeDistanceKm = 0.0;
            for (int i = 1; i < pts.Count; i++)
                pts[i].CumulativeDistanceKm = pts[i - 1].CumulativeDistanceKm
                    + HaversineKm(pts[i - 1].Latitude, pts[i - 1].Longitude, pts[i].Latitude, pts[i].Longitude);
        }

        /// <summary>
        /// Finds the index of the trackpoint closest to a given coordinate.
        /// </summary>
        /// <param name="pts">Ordered trackpoints.</param>
        /// <param name="lat">Target latitude in degrees.</param>
        /// <param name="lon">Target longitude in degrees.</param>
        /// <returns>Zero-based index of the nearest trackpoint.</returns>
        public static int FindNearestTrackPointIndex(List<CourseTrackPoint> pts, double lat, double lon) {
            int bestIdx = 0;
            double bestDist = double.MaxValue;
            for (int i = 0; i < pts.Count; i++) {
                double d = HaversineKm(lat, lon, pts[i].Latitude, pts[i].Longitude);
                if (d < bestDist) {
                    bestDist = d;
                    bestIdx = i;
                }
            }
            return bestIdx;
        }

        /// <summary>
        /// Interpolates a trackpoint at an exact cumulative distance along the route.
        /// </summary>
        /// <param name="pts">Ordered trackpoints.</param>
        /// <param name="targetKm">Target cumulative distance in kilometers.</param>
        /// <returns>An interpolated <see cref="CourseTrackPoint"/>.</returns>
        public static CourseTrackPoint InterpolateTrackPointAtDistance(List<CourseTrackPoint> pts, double targetKm) {
            if (targetKm <= 0)
                return pts[0];
            if (targetKm >= pts[pts.Count - 1].CumulativeDistanceKm)
                return pts[pts.Count - 1];

            int idx = pts.FindIndex(p => p.CumulativeDistanceKm >= targetKm);
            if (idx <= 0)
                return pts[0];

            CourseTrackPoint p1 = pts[idx - 1];
            CourseTrackPoint p2 = pts[idx];
            double span = Math.Max(1e-6, p2.CumulativeDistanceKm - p1.CumulativeDistanceKm);
            double t = (targetKm - p1.CumulativeDistanceKm) / span;

            return new CourseTrackPoint {
                Latitude = p1.Latitude + t * (p2.Latitude - p1.Latitude),
                Longitude = p1.Longitude + t * (p2.Longitude - p1.Longitude),
                SmoothedElevationMeters = p1.SmoothedElevationMeters + t * (p2.SmoothedElevationMeters - p1.SmoothedElevationMeters),
                CumulativeDistanceKm = targetKm
            };
        }

        /// <summary>
        /// Parses a floating-point string accepting either period or comma decimal separators.
        /// </summary>
        /// <param name="raw">Raw numeric string.</param>
        /// <returns>Parsed double or 0.0 on failure.</returns>
        public static double ParseFlexibleDouble(string raw) {
            if (string.IsNullOrWhiteSpace(raw))
                return 0.0;
            string normalized = raw.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double val) ? val : 0.0;
        }
    }
}

