// ============================================================================
// File:        AddRaceForm.Actions.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Event handlers, dynamic distance inputs, and persistence for AddRaceForm.
// ============================================================================
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace SpartanMetrics {
    internal sealed partial class AddRaceForm {
        /// <summary>
        /// Builds the editor layout, themed grid, and action buttons.
        /// </summary>
        private void BuildLayout() {
            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); main.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); main.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); main.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            cmbEvent.Items.AddRange(new object[] { "Run", "Bike", "Swim", "Triathlon", "Duathlon", "Aquathlon", "MTB", "Trail" });
            cmbEvent.SelectedIndexChanged += (s, e) => RebuildDistanceBoxes();
            chkFixedTime.CheckedChanged += (s, e) => ToggleFixedTime();
            chkShowPast.CheckedChanged += (s, e) => RefreshGrid(); dgvRaces.ClearSelection(); dgvRaces.ClearSelection(); hasUnsavedChanges = false;
            var grp = new GroupBox { Text = "Race Details", Dock = DockStyle.Fill, ForeColor = palette.TextFg, BackColor = palette.CardBg, Padding = new Padding(10) };
            var r1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false };
            r1.Controls.AddRange(new Control[] { new Label { Text = "Name:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) }, txtRaceName, new Label { Text = "Event:", AutoSize = true, Padding = new Padding(10, 6, 4, 0) }, cmbEvent, new Label { Text = "Date:", AutoSize = true, Padding = new Padding(10, 6, 4, 0) }, dtpRaceDate, lblDist, pnlDistanceInputs });
            StyleBtn(btnAdd, "Add Race", 84); btnAdd.Click += (s, e) => SaveEntry(true);
            StyleBtn(btnUpd, "Update", 72); btnUpd.Enabled = false; btnUpd.Click += (s, e) => SaveEntry(false);
            StyleBtn(btnClr, "Clear", 58); btnClr.Click += (s, e) => ClearEditor();
            StyleBtn(btnRem, "Remove", 72); btnRem.Click += RemoveSelected;
            var r2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false };
            r2.Controls.AddRange(new Control[] { lblGoal, numHrs, numMins, numSecs, chkFixedTime, lblFixedTime, numFixedHrs, new Label { Width = 8 }, btnAdd, btnUpd, btnClr, btnRem });
            r2.Controls.SetChildIndex(lblFixedTime, r2.Controls.GetChildIndex(numFixedHrs));
            grp.Controls.Add(r2); grp.Controls.Add(r1);
            dgvRaces.Dock = DockStyle.Fill; dgvRaces.ReadOnly = true; dgvRaces.AllowUserToAddRows = false; dgvRaces.RowHeadersVisible = false; dgvRaces.BorderStyle = BorderStyle.FixedSingle;
            dgvRaces.BackgroundColor = palette.CardBg; dgvRaces.GridColor = palette.GridColor; dgvRaces.DefaultCellStyle.BackColor = palette.CardBg; dgvRaces.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvRaces.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg; dgvRaces.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgvRaces.EnableHeadersVisualStyles = false;
            dgvRaces.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvRaces.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvRaces.CellClick += (s, e) => { if(e.RowIndex >= 0) LoadSelected(e.RowIndex); }; dgvRaces.SelectionChanged += (s, e) => { if(!isInitializing && dgvRaces.Focused && dgvRaces.CurrentRow != null) LoadSelected(dgvRaces.CurrentRow.Index); };
            var bot = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };
            StyleBtn(btnClose, "Close", 84); btnClose.Click += (s, e) => Close();
            StyleBtn(btnSave, "Save", 84); btnSave.Enabled = false; btnSave.Click += (s, e) => { if(!string.IsNullOrWhiteSpace(txtRaceName.Text)) SaveEntry(editingRace == null); WorkoutHelper.Save(dataStore); hasUnsavedChanges = false; btnSave.Enabled = false; dgvRaces.ClearSelection(); };
            bot.Controls.Add(btnClose); bot.Controls.Add(btnSave); bot.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Add / Edit Race — Guide & Examples", "HOW TO ADD & MANAGE TARGET RACES", "1. ADDING A RACE\r\n• Enter Race Name, choose Event (Run, Bike, Swim, Triathlon, Duathlon, Aquabike, or Fixed Time), pick Race Date, enter Distance(s), and set Goal (H:M:S).\r\n• Click Add Race to append to the schedule, then click Save (or confirm on Close) to persist.\r\n\r\n2. MULTI-SPORT & FIXED-TIME EVENTS\r\n• Triathlon / Duathlon / Aquabike: Separate leg inputs appear automatically (e.g., Swim 1.2 mi, Bike 56.0 mi, Run 13.1 mi for Oceanside 70.3).\r\n• Fixed Time (e.g., 6-Hour, 12-Hour, 24-Hour): Check Fixed Time to switch Goal (H:M:S) to the Time (H) spinner.\r\n\r\n3. EDITING, REMOVING & PAST RACES\r\n• Click any row in the grid to load it into the editor, adjust values, and click Update.\r\n• Check Show Past Races to review completed events or delete outdated entries with Remove.\r\n\r\n4. WORKED EXAMPLES\r\n• Marathon: Name = ATY Marathon, Event = Run, Distance = 26.20 mi, Goal = 03:45:00 -> Target Pace = 8:35 /mi.\r\n• Half Ironman: Name = Oceanside 70.3, Event = Triathlon, Swim = 1.2 mi, Bike = 56.0 mi, Run = 13.1 mi, Goal = 05:30:00.\r\n• 24-Hour Ultra: Name = Desert Solstice 24H, Event = Fixed Time, Time (H) = 24."));
            main.Controls.Add(grp, 0, 0); main.Controls.Add(chkShowPast, 0, 1); main.Controls.Add(dgvRaces, 0, 2); main.Controls.Add(bot, 0, 3); Controls.Add(main);
            txtRaceName.TextChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            cmbEvent.SelectedIndexChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            dtpRaceDate.ValueChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            txtDist1.TextChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            txtDist2.TextChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            txtDist3.TextChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            numHrs.ValueChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            numMins.ValueChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            numSecs.ValueChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            chkFixedTime.CheckedChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            numFixedHrs.ValueChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; if(editingRace != null) btnUpd.Enabled = true; };
            FormClosing += (s, e) => { if(!hasUnsavedChanges) return; var res = MessageBox.Show(this, "You have unsaved race changes. Save before closing?", "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question); if(res == DialogResult.Cancel) e.Cancel = true; else if(res == DialogResult.Yes) { try { if(!string.IsNullOrWhiteSpace(txtRaceName.Text)) SaveEntry(editingRace == null); WorkoutHelper.Save(dataStore); } catch { } hasUnsavedChanges = false; } };
        }
        /// <summary>
        /// Disables Distance and Goal (H:M:S) and displays the Time (H) spinner when Fixed Time is checked.
        /// </summary>
        private void ToggleFixedTime() {
            bool fixedMode = chkFixedTime.Checked;
            lblFixedTime.Visible = numFixedHrs.Visible = fixedMode;
            lblDist.Enabled = pnlDistanceInputs.Enabled = !fixedMode;
            lblGoal.Enabled = numHrs.Enabled = numMins.Enabled = numSecs.Enabled = !fixedMode;
        }
        /// <summary>
        /// Creates blank distance textbox(es) for the selected event.
        /// </summary>
        private void RebuildDistanceBoxes() {
            string ev = cmbEvent.SelectedItem?.ToString() ?? "Run";
            pnlDistanceInputs.Controls.Clear(); txtDist1.PlaceholderText = txtDist2.PlaceholderText = txtDist3.PlaceholderText = string.Empty;
            if(ev == "Triathlon") pnlDistanceInputs.Controls.AddRange(new Control[] { new Label { Text = "Swim:", AutoSize = true, Padding = new Padding(0, 6, 2, 0) }, txtDist1, new Label { Text = "Bike:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) }, txtDist2, new Label { Text = "Run:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) }, txtDist3 });
            else if(ev == "Duathlon") pnlDistanceInputs.Controls.AddRange(new Control[] { new Label { Text = "Run 1:", AutoSize = true, Padding = new Padding(0, 6, 2, 0) }, txtDist1, new Label { Text = "Bike:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) }, txtDist2, new Label { Text = "Run 2:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) }, txtDist3 });
            else if(ev == "Aquathlon") pnlDistanceInputs.Controls.AddRange(new Control[] { new Label { Text = "Swim:", AutoSize = true, Padding = new Padding(0, 6, 2, 0) }, txtDist1, new Label { Text = "Run:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) }, txtDist2 });
            else pnlDistanceInputs.Controls.Add(txtDist1);
        }
        /// <summary>
        /// Adds or updates a race entry and saves it to disk.
        /// </summary>
        /// <param name="isNew"><see langword="true"/> to add a new race; <see langword="false"/> to update.</param>
        private void SaveEntry(bool isNew) {
            if(string.IsNullOrWhiteSpace(txtRaceName.Text)) return;
            double f = isMetric ? MilesToKm : 1.0; string ev = cmbEvent.SelectedItem?.ToString() ?? "Run";
            bool fixedMode = chkFixedTime.Checked;
            double d1 = !fixedMode && double.TryParse(txtDist1.Text, out double v1) ? v1 / f : 0, d2 = !fixedMode && double.TryParse(txtDist2.Text, out double v2) ? v2 / f : 0, d3 = !fixedMode && double.TryParse(txtDist3.Text, out double v3) ? v3 / f : 0;
            TargetRaceEntry t = isNew || editingRace == null ? new TargetRaceEntry() : editingRace;
            t.Name = txtRaceName.Text.Trim(); t.Sport = ev; t.RaceDate = dtpRaceDate.Value.Date; t.FixedTimeDiscipline = fixedMode ? ev : string.Empty;
            t.SwimMiles = ev is "Triathlon" or "Aquathlon" ? d1 : 0; t.BikeMiles = ev is "Triathlon" or "Duathlon" ? d2 : 0;
            t.RunMiles = ev == "Triathlon" ? d3 : (ev == "Duathlon" ? d1 + d3 : (ev == "Aquathlon" ? d2 : 0));
            t.DistanceMiles = fixedMode ? 0 : (ev is "Triathlon" or "Duathlon" ? Math.Round(d1 + d2 + d3, 2) : (ev == "Aquathlon" ? Math.Round(d1 + d2, 2) : Math.Round(d1, 2)));
            t.GoalDurationSeconds = fixedMode ? (double)numFixedHrs.Value * 3600.0 : (((double)numHrs.Value * 3600) + ((double)numMins.Value * 60) + (double)numSecs.Value);
            if(isNew || editingRace == null) dataStore.TargetRaces.Add(t);
            WorkoutHelper.Save(dataStore); RefreshGrid(); dgvRaces.ClearSelection(); dgvRaces.ClearSelection(); hasUnsavedChanges = false; ClearEditor();
        }
        /// <summary>
        /// Loads the selected race row into the editor controls.
        /// </summary>
        /// <param name="rowIndex">Optional zero-based row index to load.</param>
        private void LoadSelected(int rowIndex = -1) { isInitializing = true; try { var row = rowIndex >= 0 && rowIndex < dgvRaces.Rows.Count ? dgvRaces.Rows[rowIndex] : dgvRaces.CurrentRow; if(row == null) return; isInitializing = true; try {
            
            var m = dataStore.TargetRaces.FirstOrDefault(r => r.Name == row.Cells["Race"].Value?.ToString() && r.RaceDate.ToString("MM/dd/yyyy") == row.Cells["Date"].Value?.ToString());
            if(m == null) return; editingRace = m; txtRaceName.Text = m.Name; cmbEvent.SelectedItem = cmbEvent.Items.Contains(m.Sport) ? m.Sport : "Run"; RebuildDistanceBoxes();
            dtpRaceDate.Value = m.RaceDate; double f = isMetric ? MilesToKm : 1.0;
            txtDist1.Text = m.Sport is "Triathlon" or "Aquathlon" ? $"{m.SwimMiles * f:F2}" : (m.DistanceMiles > 0 ? $"{m.DistanceMiles * f:F2}" : string.Empty);
            txtDist2.Text = m.Sport is "Triathlon" or "Duathlon" ? $"{m.BikeMiles * f:F2}" : (m.Sport == "Aquathlon" ? $"{m.RunMiles * f:F2}" : string.Empty);
            txtDist3.Text = m.Sport == "Triathlon" ? $"{m.RunMiles * f:F2}" : string.Empty;
            bool isFixed = !string.IsNullOrEmpty(m.FixedTimeDiscipline); chkFixedTime.Checked = isFixed; ToggleFixedTime();
            TimeSpan g = TimeSpan.FromSeconds(Math.Max(0, m.GoalDurationSeconds));
            numFixedHrs.Value = isFixed ? Math.Clamp((int)g.TotalHours, 0, 200) : 0;
            numHrs.Value = isFixed ? 0 : Math.Clamp((int)g.TotalHours, 0, 200); numMins.Value = isFixed ? 0 : g.Minutes; numSecs.Value = isFixed ? 0 : g.Seconds; btnUpd.Enabled = false; } finally { isInitializing = false; } } finally { isInitializing = false; }
        }
        /// <summary>
        /// Removes the selected race after user confirmation.
        /// </summary>
        /// <param name="s">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void RemoveSelected(object? s, EventArgs e) { if(editingRace != null && MessageBox.Show(this, $"Remove '{editingRace.Name}'?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { dataStore.TargetRaces.Remove(editingRace); WorkoutHelper.Save(dataStore); RefreshGrid(); dgvRaces.ClearSelection(); dgvRaces.ClearSelection(); hasUnsavedChanges = false; ClearEditor(); } }
        /// <summary>
        /// Clears all editor inputs back to default blank values.
        /// </summary>
        private void ClearEditor() { isInitializing = true; editingRace = null; txtRaceName.Clear(); cmbEvent.SelectedIndex = 0; txtDist1.Clear(); txtDist2.Clear(); txtDist3.Clear(); chkFixedTime.Checked = false; ToggleFixedTime(); numFixedHrs.Value = numHrs.Value = numMins.Value = numSecs.Value = 0; RebuildDistanceBoxes(); dtpRaceDate.Value = DateTime.Today.AddDays(60); btnUpd.Enabled = false; isInitializing = false; }
        /// <summary>
        /// Refreshes the saved races grid sorted nearest first, hiding past races unless checked.
        /// </summary>
        private void RefreshGrid() { double f = isMetric ? MilesToKm : 1.0; string u = isMetric ? "km" : "mi"; dgvRaces.DataSource = dataStore.TargetRaces.Where(r => chkShowPast.Checked || r.RaceDate.Date >= DateTime.Today).OrderBy(r => r.RaceDate).Select(r => new { Race = r.Name, Event = string.IsNullOrEmpty(r.FixedTimeDiscipline) ? r.Sport : $"{r.Sport} (Fixed Time)", Date = r.RaceDate.ToString("MM/dd/yyyy"), Distance = r.DistanceMiles > 0 ? $"{r.DistanceMiles * f:F2} {u}" : "--" }).ToList(); }
        /// <summary>
        /// Applies consistent theme styling to a dialog button.
        /// </summary>
        /// <param name="b">The button to style.</param>
        /// <param name="t">The button display text.</param>
        /// <param name="w">The button width in pixels.</param>
        private void StyleBtn(Button b, string t, int w) { b.Text = t; b.Width = w; b.Height = 28; b.FlatStyle = FlatStyle.Flat; b.BackColor = palette.SecondaryAccent; b.ForeColor = Color.White; }
    }
}















