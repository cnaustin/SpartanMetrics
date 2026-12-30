// =============================================================================
// File: CourseSimulationForm.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Main partial class for CourseSimulationForm handling GPX loading,
//              DEM elevation enrichment, and bidirectional simulation.
// =============================================================================

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Interactive dialog for simulating pacing and aid-station fueling on any GPX route.
    /// </summary>
    public partial class CourseSimulationForm : Form {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseSimulationForm"/> class.
        /// </summary>
        /// <param name="useImperial">True to display distances in miles and elevations in feet; false for metric.</param>
        /// <param name="headerBg">Active theme header background color.</param>
        /// <param name="surfaceBg">Active theme primary surface background color.</param>
        /// <param name="foreColor">Active theme foreground text color.</param>
        /// <param name="altBg">Active theme secondary surface background color.</param>
        /// <param name="altFore">Active theme secondary foreground text color.</param>
        /// <param name="initialGpxPath">Optional file path to a GPX course to load immediately when the dialog opens.</param>
        public CourseSimulationForm(bool useImperial, Color headerBg, Color surfaceBg, Color foreColor, Color altBg, Color altFore, string? initialGpxPath = null) {
            useImperialUnits = useImperial;
            themeHeaderBg = headerBg;
            themeSurfaceBg = surfaceBg;
            themeForeColor = foreColor;
            themeAltBg = altBg;
            InitializeUi();
            Icon = CreateCourseSolverIcon();
            Shown += (s, e) => {
                Icon = CreateCourseSolverIcon();

                if(string.IsNullOrWhiteSpace(initialGpxPath) || !File.Exists(initialGpxPath))
                    BlankAllNumericFields();
            };

            if(!string.IsNullOrWhiteSpace(initialGpxPath) && File.Exists(initialGpxPath))
                LoadGpxFromFile(initialGpxPath);
        }

        /// <summary>
        /// Creates a window icon matching the GPX Course Pacing menu item graphic.
        /// </summary>
        /// <returns>An <see cref="Icon"/> featuring the blue mountain range and red course pin.</returns>
        private static Icon CreateCourseSolverIcon() {
            using Bitmap bmp = new Bitmap(32, 32);
            using(Graphics g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using SolidBrush mtn = new SolidBrush(Color.FromArgb(46, 125, 210));
                g.FillPolygon(mtn, new[] { new Point(2, 27), new Point(11, 10), new Point(18, 19), new Point(23, 12), new Point(30, 27) });
                using SolidBrush pin = new SolidBrush(Color.FromArgb(235, 87, 87));
                g.FillEllipse(pin, 19, 3, 8, 8);
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        /// <summary>
        /// Loads and parses a GPX file from disk, updates toolbar state, and executes an initial simulation.
        /// </summary>
        /// <param name="filePath">Full file path to the .gpx file.</param>
        public void LoadGpxFromFile(string filePath) {
            try {
                lblCourseTitle.Text = "Parsing GPX course...";
                Cursor = Cursors.WaitCursor;
                Application.DoEvents();
                currentCourse = GpxCourseParser.ParseGpxFile(filePath, useImperialUnits ? 8.04672 : 10.0);
                SyncRaceSelection(currentCourse.CourseName, Path.GetFileNameWithoutExtension(filePath));
                Cursor = Cursors.Default;
                btnEnrichElevation.Enabled = true;
                btnExportCsv.Enabled = true;
                btnCopyWristband.Enabled = true;
                picCourseProfile.Invalidate();
                PopulateGrid();
                lblCourseTitle.Text = $"{currentCourse.CourseName}  •  {currentCourse.Checkpoints.Count} Checkpoints  •  Enter goal time or pace to simulate";
                ;
            }
            catch(Exception ex) {
                Cursor = Cursors.Default;
                MessageBox.Show(this, $"Unable to parse GPX file:\n{ex.Message}", "GPX Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Matches the loaded GPX course name or file stem against saved Target Races or updates Race Name directly.
        /// </summary>
        private void SyncRaceSelection(string courseName, string fileStem) {
            string cleanName = courseName.Replace(" (Merged)", "", StringComparison.OrdinalIgnoreCase).Replace("_Merged", "", StringComparison.OrdinalIgnoreCase).Trim();
            string firstWord = cleanName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? cleanName;

            for(int i = 0; i < cmbRaceName.Items.Count; i++) {
                if(cmbRaceName.Items[i] is TargetRaceEntry tr && (tr.Name.Contains(cleanName, StringComparison.OrdinalIgnoreCase) || cleanName.Contains(tr.Name, StringComparison.OrdinalIgnoreCase) || (firstWord.Length >= 5 && tr.Name.Contains(firstWord, StringComparison.OrdinalIgnoreCase)))) {
                    cmbRaceName.SelectedIndex = i;
                    return;
                }
            }

            cmbRaceName.SelectedIndex = -1;
            cmbRaceName.Text = !string.IsNullOrWhiteSpace(cleanName) ? cleanName : fileStem;
            dtpRaceStart.Value = DateTime.Today.AddHours(7);
        }

        /// <summary>
        /// Prompts the user to browse for a GPX file and loads it into the simulator.
        /// </summary>
        /// <param name="sender">The toolbar button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private void BtnLoadGpx_Click(object? sender, EventArgs e) {
            using OpenFileDialog ofd = new OpenFileDialog { Title = "Select GPX Course File", Filter = "GPX Files (*.gpx)|*.gpx|All Files (*.*)|*.*" };

            if(ofd.ShowDialog(this) == DialogResult.OK)
                LoadGpxFromFile(ofd.FileName);
        }

        /// <summary>
        /// Queries online SRTM elevation data for the loaded 2D GPX course and re-runs the simulation.
        /// </summary>
        /// <param name="sender">The toolbar button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private async void BtnEnrichElevation_Click(object? sender, EventArgs e) {
            if(currentCourse == null)
                return;

            btnEnrichElevation.Enabled = false;
            btnEnrichElevation.Text = "Fetching SRTM...";
            Cursor = Cursors.WaitCursor;
            try {
                if(await DemElevationEnricher.EnrichElevationAsync(currentCourse))
                    RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);
                else
                    MessageBox.Show(this, $"Could not retrieve online SRTM elevation data.\n{DemElevationEnricher.LastErrorMessage}", "DEM Lookup Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally {
                Cursor = Cursors.Default;
                btnEnrichElevation.Text = "Fetch DEM Elevation";
                btnEnrichElevation.Enabled = true;
            }
        }

        /// <summary>
        /// Executes the pacing and fueling simulation, synchronizing Target Finish Time and Target Pace.
        /// </summary>
        /// <param name="solveFromGoalTime">True to solve Target Pace from Target Finish Time; false to solve Finish Time from Target Pace.</param>
        private void RunSimulation(bool solveFromGoalTime) {
            if(currentCourse == null || isUpdatingControls || (string.IsNullOrWhiteSpace(numTargetHours.Text) && string.IsNullOrWhiteSpace(numTargetMinutes.Text) && string.IsNullOrWhiteSpace(numPaceOrWatts.Text)))
                return;

            this.Validate();
            isUpdatingControls = true;
            lastSolvedFromGoalTime = solveFromGoalTime;
            try {
                bool isCycling = cmbRaceName.SelectedItem is TargetRaceEntry tr && tr.Sport.Contains("Cycl", StringComparison.OrdinalIgnoreCase);
                double flatPace = isCycling ? 6.0 : (useImperialUnits ? (double)numPaceOrWatts.Value * 0.621371 : (double)numPaceOrWatts.Value);
                CourseSimulationParameters parameters = new CourseSimulationParameters {
                    SportMode = isCycling ? CourseSportMode.Cycling : CourseSportMode.RunningAndUltra,
                    RaceStartDateTime = dtpRaceStart.Value,
                    BaseFlatPaceMinPerKm = flatPace,
                    TargetCyclingWatts = isCycling ? (double)numPaceOrWatts.Value : 210.0,
                    LateRaceFatigueDriftPercent = (double)numFatigueDrift.Value,
                    StandardAidStopMinutes = (double)numStdStopMin.Value,
                    MajorAidStopMinutes = (double)numMajorStopMin.Value,
                    DaytimePeakTempC = (double)numDayTempC.Value,
                    NightLowTempC = (double)numNightTempC.Value,
                    HumidityPercent = (double)numHumidity.Value,
                    TargetCarbsPerHourGrams = (double)numCarbsPerHr.Value,
                    BaseFluidPerHourMl = (double)numFluidPerHr.Value,
                    BaseSodiumPerHourMg = (double)numSodiumPerHr.Value
                };

                if(solveFromGoalTime) {
                    TimeSpan goalSpan = new TimeSpan((int)numTargetHours.Value, (int)numTargetMinutes.Value, 0);

                    if(goalSpan.TotalMinutes < 5)
                        goalSpan = TimeSpan.FromMinutes(5);
                    currentReport = CoursePhysicsAndFuelingSolver.SimulateForTargetFinishTime(currentCourse, parameters, goalSpan);

                    if(isCycling)
                        numPaceOrWatts.Value = Math.Clamp((decimal)Math.Round(parameters.TargetCyclingWatts), numPaceOrWatts.Minimum, numPaceOrWatts.Maximum);
                    else {
                        double solvedPace = useImperialUnits ? parameters.BaseFlatPaceMinPerKm / 0.621371 : parameters.BaseFlatPaceMinPerKm;
                        numPaceOrWatts.Value = Math.Clamp((decimal)Math.Round(solvedPace, 2), numPaceOrWatts.Minimum, numPaceOrWatts.Maximum);
                    }
                }
                else {
                    currentReport = CoursePhysicsAndFuelingSolver.SimulateCourse(currentCourse, parameters);
                    int totalMins = (int)Math.Round(currentReport.TotalElapsedTime.TotalMinutes);
                    numTargetHours.Value = Math.Clamp(totalMins / 60, 0, 99);
                    numTargetMinutes.Value = Math.Clamp(totalMins % 60, 0, 59);
                }

                UpdateKpiCards();
                PopulateGrid();
                picCourseProfile.Invalidate();
                lblCourseTitle.Text = $"{currentCourse.CourseName}  •  {currentCourse.Checkpoints.Count} Checkpoints  •  Simulated ({DateTime.Now:HH:mm:ss})";
            }
            finally {
                isUpdatingControls = false;
            }
        }
    }
}

