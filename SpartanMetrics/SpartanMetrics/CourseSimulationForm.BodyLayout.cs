// =============================================================================
// File: CourseSimulationForm.BodyLayout.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class building spacious parameter inputs with live
//              bidirectional Target Finish Time and Target Pace controls.
// =============================================================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Parameter strip and split grid layout partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Builds the parameter configuration panel with spacious column spacing and live updates.
        /// </summary>
        /// <returns>The configured parameter <see cref="Panel"/>.</returns>
        private Panel BuildParameterPanel() {
            Panel p = new Panel { Dock = DockStyle.Top, Height = 118, BackColor = themeAltBg, Padding = new Padding(12, 6, 12, 6) };

            AddLabel(p, "Race Name:", 12, 8);
            cmbRaceName = new ComboBox { Location = new Point(12, 28), Width = 175, DropDownStyle = ComboBoxStyle.DropDown, BackColor = themeSurfaceBg, ForeColor = themeForeColor };
            var races = WorkoutHelper.Load().TargetRaces.OrderBy(r => r.RaceDate).ToList();

            foreach(TargetRaceEntry r in races)
                cmbRaceName.Items.Add(r);

            cmbRaceName.DisplayMember = "Name";
            TargetRaceEntry? nextRace = races.FirstOrDefault(r => r.RaceDate.Date >= DateTime.Today) ?? races.LastOrDefault();
            cmbRaceName.Text = nextRace?.Name ?? string.Empty;
            cmbRaceName.SelectedIndexChanged += (s, e) => {
                if(cmbRaceName.SelectedItem is TargetRaceEntry sel) {
                    dtpRaceStart.Value = sel.RaceDate.Date.AddHours(7);
                    UpdateSportModeLabels();
                }
            };
            p.Controls.Add(cmbRaceName);

            AddLabel(p, "Race Start:", 12, 62);
            dtpRaceStart = new DateTimePicker { Location = new Point(12, 82), Width = 175, Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy HH:mm", Value = (nextRace?.RaceDate.Date ?? DateTime.Today).AddHours(7) };
            dtpRaceStart.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: true);
            p.Controls.Add(dtpRaceStart);

            AddLabel(p, "Target Finish Time (Hrs : Min):", 215, 8);
            numTargetHours = AddNumeric(p, 215, 28, 72, 0m, 99m, 30m, 0, 1m);
            numTargetMinutes = AddNumeric(p, 293, 28, 66, 0m, 59m, 0m, 0, 5m);
            numTargetHours.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: true);
            numTargetMinutes.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: true);
            numTargetHours.KeyUp += (s, e) => { if(decimal.TryParse(numTargetHours.Text, out decimal h)) { numTargetHours.Value = Math.Clamp(h, 0m, 99m); RunSimulation(solveFromGoalTime: true); } };
            numTargetMinutes.KeyUp += (s, e) => { if(decimal.TryParse(numTargetMinutes.Text, out decimal m)) { numTargetMinutes.Value = Math.Clamp(m, 0m, 59m); RunSimulation(solveFromGoalTime: true); } };

            lblPaceOrWatts = AddLabel(p, useImperialUnits ? "Target Pace (min/mi):" : "Target Pace (min/km):", 215, 62);
            numPaceOrWatts = AddNumeric(p, 215, 82, 144, 2.0m, 600.0m, useImperialUnits ? 9.50m : 6.00m, 2, 0.10m);
            numPaceOrWatts.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: false);
            numPaceOrWatts.KeyUp += (s, e) => { if(decimal.TryParse(numPaceOrWatts.Text, out decimal v)) { numPaceOrWatts.Value = Math.Clamp(v, numPaceOrWatts.Minimum, numPaceOrWatts.Maximum); RunSimulation(solveFromGoalTime: false); } };

            AddLabel(p, "Fatigue Drift (%):", 425, 8);
            numFatigueDrift = AddNumeric(p, 425, 28, 110, 0m, 50m, 10.0m, 1, 1.0m);
            numFatigueDrift.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Std Aid Stop (min):", 425, 62);
            numStdStopMin = AddNumeric(p, 425, 82, 110, 0m, 60m, 1.0m, 1, 0.5m);
            numStdStopMin.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Major/Crew Stop (min):", 565, 8);
            numMajorStopMin = AddNumeric(p, 565, 28, 120, 0m, 120m, 4.0m, 1, 0.5m);
            numMajorStopMin.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Day Peak Temp (�C):", 565, 62);
            numDayTempC = AddNumeric(p, 565, 82, 120, -10m, 48m, 26.0m, 1, 1.0m);
            numDayTempC.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Night Low Temp (�C):", 725, 8);
            numNightTempC = AddNumeric(p, 725, 28, 115, -20m, 35m, 10.0m, 1, 1.0m);
            numNightTempC.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Humidity (%):", 725, 62);
            numHumidity = AddNumeric(p, 725, 82, 115, 10m, 100m, 55.0m, 0, 5m);
            numHumidity.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Carbs / Hour (g):", 875, 8);
            numCarbsPerHr = AddNumeric(p, 875, 28, 110, 20m, 140m, 75.0m, 0, 5m);
            numCarbsPerHr.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Base Fluid / Hr (mL):", 875, 62);
            numFluidPerHr = AddNumeric(p, 875, 82, 110, 200m, 1500m, 600.0m, 0, 50m);
            numFluidPerHr.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            AddLabel(p, "Base Sodium / Hr (mg):", 1015, 8);
            numSodiumPerHr = AddNumeric(p, 1015, 28, 120, 100m, 2000m, 650.0m, 0, 50m);
            numSodiumPerHr.ValueChanged += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);

            chkMajorCheckpointsOnly = new CheckBox { Text = "Major Crew/Medical Only", Location = new Point(1015, 80), Size = new Size(230, 24), ForeColor = themeAltBg.GetBrightness() < 0.45f ? Color.White : Color.FromArgb(24, 32, 48), Font = new Font("Segoe UI", 9.0f, FontStyle.Bold) };
            chkMajorCheckpointsOnly.CheckedChanged += (s, e) => PopulateGrid();
            p.Controls.Add(chkMajorCheckpointsOnly);
            return p;
        }

        /// <summary>
        /// Builds the horizontal SplitContainer hosting the elevation chart and leg split grid.
        /// </summary>
        /// <returns>The configured <see cref="SplitContainer"/>.</returns>
        private SplitContainer BuildMainSplitContainer() {
            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 240, BackColor = Color.FromArgb(40, 45, 56) };
            picCourseProfile = new PictureBox { Dock = DockStyle.Fill, BackColor = themeSurfaceBg };
            picCourseProfile.Paint += PicCourseProfile_Paint;
            picCourseProfile.MouseMove += PicCourseProfile_MouseMove;
            picCourseProfile.MouseLeave += (s, e) => { hoveredTrackIndex = -1; picCourseProfile.Invalidate(); };
            split.Panel1.Controls.Add(picCourseProfile);

            dgvSplits = new DataGridView {
                Dock = DockStyle.Fill,
                BackgroundColor = themeSurfaceBg,
                ForeColor = themeForeColor,
                GridColor = Color.FromArgb(48, 54, 68),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };
            dgvSplits.ColumnHeadersDefaultCellStyle.BackColor = themeHeaderBg;
            dgvSplits.ColumnHeadersDefaultCellStyle.ForeColor = themeForeColor;
            dgvSplits.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
            dgvSplits.DefaultCellStyle.BackColor = themeSurfaceBg;
            dgvSplits.DefaultCellStyle.ForeColor = themeForeColor;
            dgvSplits.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 96, 158);
            dgvSplits.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSplits.AlternatingRowsDefaultCellStyle.BackColor = themeAltBg;
            dgvSplits.AlternatingRowsDefaultCellStyle.ForeColor = themeAltBg.GetBrightness() < 0.45f ? Color.White : Color.FromArgb(24, 32, 48);
            split.Panel2.Controls.Add(dgvSplits);
            return split;
        }

        /// <summary>
        /// Creates and adds a high-contrast caption label to a parent container.
        /// </summary>
        /// <param name="parent">Parent control receiving the label.</param>
        /// <param name="text">Caption text.</param>
        /// <param name="x">Horizontal offset in pixels.</param>
        /// <param name="y">Vertical offset in pixels.</param>
        /// <returns>The created <see cref="Label"/>.</returns>
        private Label AddLabel(Control parent, string text, int x, int y) {
            Label lbl = new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = themeAltBg.GetBrightness() < 0.45f ? Color.White : Color.FromArgb(24, 32, 48), Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            parent.Controls.Add(lbl);
            return lbl;
        }

        /// <summary>
        /// Creates and adds a styled numeric input control that commits typed values on focus leave.
        /// </summary>
        /// <param name="parent">Parent control receiving the input.</param>
        /// <param name="x">Horizontal offset in pixels.</param>
        /// <param name="y">Vertical offset in pixels.</param>
        /// <param name="width">Control width in pixels.</param>
        /// <param name="min">Minimum allowed value.</param>
        /// <param name="max">Maximum allowed value.</param>
        /// <param name="val">Initial default value.</param>
        /// <param name="decimals">Number of decimal places.</param>
        /// <param name="inc">Step increment.</param>
        /// <returns>The created <see cref="NumericUpDown"/> control.</returns>
        private NumericUpDown AddNumeric(Control parent, int x, int y, int width, decimal min, decimal max, decimal val, int decimals, decimal inc) {
            NumericUpDown num = new NumericUpDown { Location = new Point(x, y), Width = width, Minimum = Math.Min(0m, min), Maximum = max, DecimalPlaces = decimals, Increment = inc, Value = 0m, BackColor = themeSurfaceBg, ForeColor = themeForeColor, Font = new Font("Segoe UI", 9.2f) };
            num.Leave += (s, e) => RunSimulation(solveFromGoalTime: lastSolvedFromGoalTime);
            num.Text = string.Empty;
            parent.Controls.Add(num);
            return num;
        }
    }
}

