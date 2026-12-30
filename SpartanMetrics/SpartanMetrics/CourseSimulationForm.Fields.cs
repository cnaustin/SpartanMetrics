// =============================================================================
// File: CourseSimulationForm.Fields.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Documented UI control and state fields for CourseSimulationForm.
// =============================================================================

using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Field declarations partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm : Form {
        /// <summary>
        /// Currently loaded and parsed GPX course geometry and checkpoints.
        /// </summary>
        private ParsedGpxCourse? currentCourse;

        /// <summary>
        /// Most recently computed leg-by-leg pacing and fueling simulation report.
        /// </summary>
        private CourseSimulationReport? currentReport;

        /// <summary>
        /// Indicates whether distances, elevations, and fluids are displayed in imperial units.
        /// </summary>
        private readonly bool useImperialUnits;

        /// <summary>
        /// Theme header background color.
        /// </summary>
        private readonly Color themeHeaderBg;

        /// <summary>
        /// Theme surface background color.
        /// </summary>
        private readonly Color themeSurfaceBg;

        /// <summary>
        /// Theme primary foreground text color.
        /// </summary>
        private readonly Color themeForeColor;

        /// <summary>
        /// Theme secondary panel background color.
        /// </summary>
        private readonly Color themeAltBg;

        /// <summary>
        /// Toolbar button that opens a file dialog to load a GPX file.
        /// </summary>
        private Button btnLoadGpx = null!;

        /// <summary>
        /// Toolbar button that fetches SRTM elevation data for 2D GPX tracks.
        /// </summary>
        private Button btnEnrichElevation = null!;

        /// <summary>
        /// Toolbar button that exports the simulated split table to a CSV file.
        /// </summary>
        private Button btnExportCsv = null!;

        /// <summary>
        /// Toolbar button that copies a compact pace and fueling band to the clipboard.
        /// </summary>
        private Button btnCopyWristband = null!;

        /// <summary>
        /// Toolbar button that closes the course simulation dialog.
        /// </summary>
        private Button btnClose = null!;

        /// <summary>
        /// Header label displaying the active course name, checkpoint count, and elevation status.
        /// </summary>
        private Label lblCourseTitle = null!;

        /// <summary>
        /// Dynamic label switching between target running pace and target cycling wattage.
        /// </summary>
        private Label lblPaceOrWatts = null!;

        /// <summary>
        /// KPI summary card displaying estimated finish duration and local clock timestamp.
        /// </summary>
        private Label lblKpiFinishTime = null!;

        /// <summary>
        /// KPI summary card displaying average moving pace or speed and total station stop time.
        /// </summary>
        private Label lblKpiAvgPace = null!;

        /// <summary>
        /// KPI summary card displaying total course distance and cumulative elevation gain.
        /// </summary>
        private Label lblKpiElevation = null!;

        /// <summary>
        /// KPI summary card displaying total carbohydrate, sodium, and fluid requirements.
        /// </summary>
        private Label lblKpiFuelTotals = null!;

        /// <summary>
        /// Selector switching between Running/Ultra and Cycling physics models.
        /// </summary>
        private ComboBox cmbRaceName = null!;

        /// <summary>
        /// Date and time picker specifying the race start timestamp.
        /// </summary>
        private DateTimePicker dtpRaceStart = null!;

        /// <summary>
        /// Numeric input for target flat pace or target normalized cycling power.
        /// </summary>
        private NumericUpDown numPaceOrWatts = null!;

        /// <summary>
        /// Numeric input for linear late-race fatigue slowdown percentage.
        /// </summary>
        private NumericUpDown numFatigueDrift = null!;

        /// <summary>
        /// Numeric input for planned stop duration in minutes at standard aid checkpoints.
        /// </summary>
        private NumericUpDown numStdStopMin = null!;

        /// <summary>
        /// Numeric input for planned stop duration in minutes at major crew or medical checkpoints.
        /// </summary>
        private NumericUpDown numMajorStopMin = null!;

        /// <summary>
        /// Numeric input for peak daytime ambient temperature in Celsius.
        /// </summary>
        private NumericUpDown numDayTempC = null!;

        /// <summary>
        /// Numeric input for minimum overnight ambient temperature in Celsius.
        /// </summary>
        private NumericUpDown numNightTempC = null!;

        /// <summary>
        /// Numeric input for ambient relative humidity percentage.
        /// </summary>
        private NumericUpDown numHumidity = null!;

        /// <summary>
        /// Numeric input for target hourly carbohydrate intake in grams.
        /// </summary>
        private NumericUpDown numCarbsPerHr = null!;

        /// <summary>
        /// Numeric input for baseline hourly fluid intake in milliliters.
        /// </summary>
        private NumericUpDown numFluidPerHr = null!;

        /// <summary>
        /// Numeric input for baseline hourly sodium intake in milligrams.
        /// </summary>
        private NumericUpDown numSodiumPerHr = null!;

        /// <summary>
        /// Filter checkbox restricting the split grid to major crew/medical and finish checkpoints.
        /// </summary>
        private CheckBox chkMajorCheckpointsOnly = null!;

        /// <summary>
        /// Checkbox toggling goal-finish-time back-calculation mode.
        /// </summary>
        /// <summary>
        /// Tracks whether Target Finish Time or Target Pace was most recently edited.
        /// </summary>
        private bool lastSolvedFromGoalTime = true;

        /// <summary>
        /// Toolbar button displaying help documentation.
        /// </summary>
        private Button btnHelp = null!;

        /// <summary>
        /// Numeric input for target finish hours.
        /// </summary>
        private NumericUpDown numTargetHours = null!;

        /// <summary>
        /// Numeric input for target finish minutes.
        /// </summary>
        private NumericUpDown numTargetMinutes = null!;

        /// <summary>
        /// Container panel hosting the four top-level KPI summary cards.
        /// </summary>
        private Panel pnlKpiStrip = null!;

        /// <summary>
        /// Canvas surface rendering the interactive GPX elevation profile and checkpoint callouts.
        /// </summary>
        private PictureBox picCourseProfile = null!;

        /// <summary>
        /// Data grid displaying leg-by-leg distance, grade, pace, arrival clock, and fueling targets.
        /// </summary>
        private DataGridView dgvSplits = null!;

        /// <summary>
        /// Index of the trackpoint currently highlighted by the mouse hover crosshair, or -1 if none.
        /// </summary>
        private int hoveredTrackIndex = -1;

        /// <summary>
        /// Prevents recursive simulation triggers while updating solved controls.
        /// </summary>
        private bool isUpdatingControls;
    }
}

