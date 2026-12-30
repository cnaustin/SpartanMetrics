// =============================================================================
// File: CourseSimulationEnums.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Enums for generic GPX course pacing and checkpoint categories.
// =============================================================================

namespace SpartanMetrics {
    /// <summary>
    /// Supported endurance disciplines for GPX course simulation.
    /// </summary>
    public enum CourseSportMode {
        /// <summary>
        /// Road, trail, or ultra running using Minetti Grade-Adjusted Pace.
        /// </summary>
        RunningAndUltra,

        /// <summary>
        /// Cycling using aerodynamic and gravitational power equilibrium.
        /// </summary>
        Cycling
    }

    /// <summary>
    /// Categorizes checkpoints or split markers along a GPX course.
    /// </summary>
    public enum CourseCheckpointCategory {
        /// <summary>
        /// Official race start line.
        /// </summary>
        Start,

        /// <summary>
        /// Standard hydration or minor aid checkpoint.
        /// </summary>
        StandardAid,

        /// <summary>
        /// Major crew access, drop bag, or medical checkpoint.
        /// </summary>
        MajorAidOrCrew,

        /// <summary>
        /// Official race finish line.
        /// </summary>
        Finish
    }
}

