// =============================================================================
// File: CourseTrackModels.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: GPX trackpoint, checkpoint, and parsed course geometry models.
// =============================================================================

using System;
using System.Collections.Generic;

namespace SpartanMetrics {
    /// <summary>
    /// Represents a single geographic trackpoint along a parsed GPX route.
    /// </summary>
    public class CourseTrackPoint {
        /// <summary>
        /// Gets or sets latitude in decimal degrees.
        /// </summary>
        public double Latitude {
            get; set;
        }

        /// <summary>
        /// Gets or sets longitude in decimal degrees.
        /// </summary>
        public double Longitude {
            get; set;
        }

        /// <summary>
        /// Gets or sets raw elevation in meters.
        /// </summary>
        public double RawElevationMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets smoothed elevation in meters.
        /// </summary>
        public double SmoothedElevationMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets cumulative distance from start in kilometers.
        /// </summary>
        public double CumulativeDistanceKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets local segment gradient ratio.
        /// </summary>
        public double Gradient {
            get; set;
        }

        /// <summary>
        /// Gets or sets whether elevation data is available.
        /// </summary>
        public bool HasElevation {
            get; set;
        }
    }

    /// <summary>
    /// Represents an aid station, waypoint, or auto-generated split marker.
    /// </summary>
    public class CourseCheckpoint {
        /// <summary>
        /// Gets or sets checkpoint display name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets descriptive notes from the GPX waypoint.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets latitude in decimal degrees.
        /// </summary>
        public double Latitude {
            get; set;
        }

        /// <summary>
        /// Gets or sets longitude in decimal degrees.
        /// </summary>
        public double Longitude {
            get; set;
        }

        /// <summary>
        /// Gets or sets cumulative distance from start in kilometers.
        /// </summary>
        public double DistanceKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets elevation at checkpoint in meters.
        /// </summary>
        public double ElevationMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets checkpoint category.
        /// </summary>
        public CourseCheckpointCategory Category { get; set; } = CourseCheckpointCategory.StandardAid;

        /// <summary>
        /// Gets or sets optional official elapsed cutoff duration.
        /// </summary>
        public TimeSpan? CutoffElapsed {
            get; set;
        }
    }

    /// <summary>
    /// Holds parsed trackpoints, checkpoints, and elevation metrics for a GPX course.
    /// </summary>
    public class ParsedGpxCourse {
        /// <summary>
        /// Gets or sets route or track name.
        /// </summary>
        public string CourseName { get; set; } = "Unnamed GPX Course";

        /// <summary>
        /// Gets or sets source file path.
        /// </summary>
        public string SourceFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets ordered trackpoints.
        /// </summary>
        public List<CourseTrackPoint> TrackPoints { get; set; } = new List<CourseTrackPoint>();

        /// <summary>
        /// Gets or sets ordered checkpoints.
        /// </summary>
        public List<CourseCheckpoint> Checkpoints { get; set; } = new List<CourseCheckpoint>();

        /// <summary>
        /// Gets or sets total course distance in kilometers.
        /// </summary>
        public double TotalDistanceKm {
            get; set;
        }

        /// <summary>
        /// Gets or sets total cumulative ascent in meters.
        /// </summary>
        public double TotalAscentMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets total cumulative descent in meters.
        /// </summary>
        public double TotalDescentMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets minimum elevation in meters.
        /// </summary>
        public double MinElevationMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets maximum elevation in meters.
        /// </summary>
        public double MaxElevationMeters {
            get; set;
        }

        /// <summary>
        /// Gets or sets whether elevation data is populated.
        /// </summary>
        public bool HasElevationData {
            get; set;
        }
    }
}

