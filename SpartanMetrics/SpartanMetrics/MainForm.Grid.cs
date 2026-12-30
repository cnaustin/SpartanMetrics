// ============================================================================
// File:        MainForm.Grid.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Partial class for MainForm managing DataGridView styling,
//              column bindings (including Calories), source color-coding,
//              lap splits display, and heart-rate color-coded GPS route &
//              elevation profile rendering.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Extracted grid, lap splits, and GPS/elevation
//                                rendering from MainForm.cs and added Calories.
// ============================================================================
using ScottPlot;
using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SpartanMetrics.GarminFitReader;
using GpsPointList = System.Collections.Generic.List<SpartanMetrics.GarminFitReader.GpsPoint>;

namespace SpartanMetrics {

    /// <summary>
    /// Represents the MainForm class in SpartanMetrics.
    /// </summary>
    public partial class MainForm {
        private ScottPlot.Plottables.Marker? gpsHoverMarker;
        private int lastHoveredTrackIndex = -1;
        private ComboBox? cmbMapTerrain;
        private bool isMapTilesActive;
        private CancellationTokenSource? mapTileCts;

        /// <summary>
        /// Applies modern flat styling, row height, and header padding to a <see cref="DataGridView"/>.
        /// </summary>
        /// <param name="grid">The <see cref="DataGridView"/> to style.</param>
        /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
        private static void StyleDataGridView(DataGridView grid, ThemePalette palette) {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.BackgroundColor = palette.FormBg;
            grid.GridColor = palette.GridColor;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersHeight = 34;

            // Ensure header text remains high-contrast against bright header backgrounds
            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.HeaderBg.GetBrightness() > 0.6f
            ? System.Drawing.Color.FromArgb(24, 24, 24)
            : System.Drawing.Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.BackColor = palette.FormBg;
            grid.DefaultCellStyle.ForeColor = palette.TextFg;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.25f);
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.DefaultCellStyle.SelectionBackColor = palette.SelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = palette.WhiteSelectionText
            ? System.Drawing.Color.White
            : System.Drawing.Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
        }

        /// <summary>
        /// Configures the columns and data bindings for the primary workout summary grid,
        /// enabling programmatic column-header sorting and Race/Note badge rendering.
        /// </summary>
        private void ConfigureGrid() {
            dgvWorkouts.AutoGenerateColumns = false;
            dgvWorkouts.Columns.Clear();

            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTag", HeaderText = "Tag", Width = 48, AutoSizeMode = DataGridViewAutoSizeColumnMode.None, SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", DefaultCellStyle = { Format = (DateFormatManager.CurrentPattern + " HH:mm") }, SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSport", HeaderText = "Sport", DataPropertyName = "Sport", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "colSource",
                HeaderText = "Source",
                DataPropertyName = "Source",
                FillWeight = 115,
                MinimumWidth = 105,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDist", HeaderText = isMetricUnits ? "Km" : "Miles", DataPropertyName = "DistanceMiles", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTime", HeaderText = "Time", DataPropertyName = "FormattedDuration", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPace", HeaderText = "Pace", DataPropertyName = "FormattedPace", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAvgHr", HeaderText = "Avg HR", DataPropertyName = "AvgHeartRate", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaxHr", HeaderText = "Max HR", DataPropertyName = "MaxHeartRate", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCadence", HeaderText = "Cadence", DataPropertyName = "AvgCadence", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAscent", HeaderText = isMetricUnits ? "Ascent (m)" : "Ascent (ft)", DataPropertyName = "TotalAscentFeet", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTe", HeaderText = "Aerobic TE", DataPropertyName = "AerobicTrainingEffect", SortMode = DataGridViewColumnSortMode.Programmatic });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCalories", HeaderText = "Calories", DataPropertyName = "Calories", SortMode = DataGridViewColumnSortMode.Programmatic });

            dgvWorkouts.CellFormatting -= dgvWorkouts_CellFormatting;
            dgvWorkouts.CellFormatting += dgvWorkouts_CellFormatting;

            dgvWorkouts.ColumnHeaderMouseClick -= dgvWorkouts_ColumnHeaderMouseClick;
            dgvWorkouts.ColumnHeaderMouseClick += dgvWorkouts_ColumnHeaderMouseClick;
        }

        /// <summary>
        /// Toggles ascending/descending sort order when the user clicks any column header in <see cref="dgvWorkouts"/>.
        /// </summary>
        private void dgvWorkouts_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e) {
            if(e.ColumnIndex < 0 || e.ColumnIndex >= dgvWorkouts.Columns.Count)
                return;

            string clickedCol = dgvWorkouts.Columns[e.ColumnIndex].Name;

            if(activeSortColumn == clickedCol)
                sortAscending = !sortAscending;
            else {
                activeSortColumn = clickedCol;
                sortAscending = clickedCol is "colSport" or "colSource";
            }

            filteredWorkouts = SortWorkoutList(filteredWorkouts, activeSortColumn, sortAscending);
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = filteredWorkouts;
            UpdateSortGlyphs();

            if(dgvWorkouts.ContextMenuStrip == null)
                WireWorkoutGridDeletion();
        }

        /// <summary>
        /// Sorts a sequence of workouts by the selected column identifier and sort direction.
        /// </summary>
        private List<WorkoutSummary> SortWorkoutList(IEnumerable<WorkoutSummary> items, string columnName, bool ascending) {
            Func<WorkoutSummary, object> keySelector = columnName switch {
                "colTag" => w => {
                    workoutDataStore.NotesByKey.TryGetValue(WorkoutHelper.BuildWorkoutKey(w), out var n);
                    return n == null ? 0 : (n.IsRaceOrKeyWorkout ? 2 : 1);
                }
                ,
                "colSport" => w => w.Sport,
                "colSource" => w => w.Source,
                "colDist" => w => w.DistanceMiles,
                "colTime" => w => w.Duration.TotalSeconds,
                "colPace" => w => w.AvgPaceMinPerMile > 0 ? w.AvgPaceMinPerMile : double.MaxValue,
                "colAvgHr" => w => w.AvgHeartRate,
                "colMaxHr" => w => w.MaxHeartRate,
                "colCadence" => w => w.AvgCadence,
                "colAscent" => w => w.TotalAscentFeet,
                "colTe" => w => w.AerobicTrainingEffect,
                "colCalories" => w => w.Calories,
                _ => w => w.Date
            };

            return ascending
            ? items.OrderBy(keySelector).ThenByDescending(w => w.Date).ToList()
            : items.OrderByDescending(keySelector).ThenByDescending(w => w.Date).ToList();
        }

        /// <summary>
        /// Displays a crisp white sort arrow (? or ?) in the sorted column header text
        /// so it remains clearly visible on dark and team-colored headers.
        /// </summary>
        private void UpdateSortGlyphs() {
            if(dgvWorkouts.ContextMenuStrip == null)
                WireWorkoutGridDeletion();

            foreach(DataGridViewColumn col in dgvWorkouts.Columns) {
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
                string baseTitle = (col.HeaderText ?? string.Empty)
                .Replace(" ?", string.Empty)
                .Replace(" ?", string.Empty);

                col.HeaderText = col.Name == activeSortColumn
                ? baseTitle + (sortAscending ? " ?" : " ?")
                : baseTitle;
            }
        }

        /// <summary>
        /// Color-codes the Source column cells across all 7 platforms in both Light and Dark modes,
        /// and formats Swimming distances to display both miles and yards.
        /// </summary>
        /// <param name="sender">The <see cref="DataGridView"/> raising the formatting event.</param>
        /// <param name="e">A <see cref="DataGridViewCellFormattingEventArgs"/> containing cell formatting details.</param>
        private void dgvWorkouts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) {
            if(e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgvWorkouts.Columns[e.ColumnIndex].Name;
            string headerText = dgvWorkouts.Columns[e.ColumnIndex].HeaderText;

            if(colName == "colTag" && dgvWorkouts.Rows[e.RowIndex].DataBoundItem is WorkoutSummary tagWorkout) {
                string key = WorkoutHelper.BuildWorkoutKey(tagWorkout);

                if(workoutDataStore.NotesByKey.TryGetValue(key, out WorkoutNoteEntry? note)) {
                    bool hasDetails = !string.IsNullOrWhiteSpace(note.Notes) || !string.IsNullOrWhiteSpace(note.GearName) || note.Rpe > 0;
                    e.Value = note.IsRaceOrKeyWorkout ? (hasDetails ? "? ??" : "?") : (hasDetails ? "??" : string.Empty);
                    e.CellStyle.ForeColor = System.Drawing.Color.Goldenrod;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                e.Value = string.Empty;
                e.FormattingApplied = true;
            }
            else if(colName == "colSource" && e.Value != null) {
                string source = e.Value.ToString() ?? string.Empty;
                bool dark = ThemePalette.Get(currentTheme, isDarkMode).UseDarkTitleBar;

                if(source == "Strava")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(255, 112, 67) : System.Drawing.Color.FromArgb(252, 76, 2);
                else if(source == "Garmin")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(79, 195, 247) : System.Drawing.Color.FromArgb(0, 124, 195);
                else if(source == "Zwift")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(255, 167, 38) : System.Drawing.Color.FromArgb(230, 81, 0);
                else if(source == "Wahoo KICKR")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(100, 181, 246) : System.Drawing.Color.FromArgb(21, 101, 192);
                else if(source == "Apple Watch")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(244, 143, 177) : System.Drawing.Color.FromArgb(194, 24, 91);
                else if(source == "Oura")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(176, 190, 197) : System.Drawing.Color.FromArgb(69, 90, 100);
                else if(source == "Polar")
                    e.CellStyle.ForeColor = dark ? System.Drawing.Color.FromArgb(239, 83, 80) : System.Drawing.Color.FromArgb(198, 40, 40);

                e.CellStyle.Font = new Font(dgvWorkouts.Font, System.Drawing.FontStyle.Bold);
            }
            else if((colName == "colDistance" || colName == "DistanceMiles" || headerText == "Miles") &&
                dgvWorkouts.Rows[e.RowIndex].DataBoundItem is WorkoutSummary w &&
                w.Sport.Equals("Swimming", StringComparison.OrdinalIgnoreCase)) {
                // Append pool yardage alongside miles for swimming activities
                int yards = (int)Math.Round(w.DistanceMiles * YardsPerMile);

                e.Value = yards > 0 ? $"{w.DistanceMiles:0.##} mi ({yards:N0} yd)" : "0 yd";
                e.FormattingApplied = true;
            }
            else if((colName == "colPace" || headerText.StartsWith("Pace", StringComparison.OrdinalIgnoreCase)) &&
                dgvWorkouts.Rows[e.RowIndex].DataBoundItem is WorkoutSummary paceWorkout) {
                e.Value = paceWorkout.FormatPace(isMetricUnits);

                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Configures the columns for the lap-by-lap splits <see cref="DataGridView"/>.
        /// </summary>
        /// <summary>
        /// Initializes the Map Terrain selector dropdown above the GPS Route plot.
        /// </summary>
        private void EnsureMapTerrainToolbar() {
            if(cmbMapTerrain != null)
                return;

            var pal = ThemePalette.Get(currentTheme, isDarkMode);
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, BackColor = pal.CardBg, Padding = new Padding(8, 5, 8, 4), WrapContents = false };
            bar.Controls.Add(new System.Windows.Forms.Label { Text = "Map:", AutoSize = true, ForeColor = pal.TextFg, Padding = new Padding(0, 4, 4, 0) });
            cmbMapTerrain = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 148 };
            cmbMapTerrain.Items.AddRange(new object[] { "Plain (No Map)", "Street Map", "Satellite", "Topo / Terrain", "Trail & Cycling", "Dark Mode" });
            cmbMapTerrain.SelectedIndex = 0;
            cmbMapTerrain.SelectedIndexChanged += (s, e) => {
                if(currentSelectedWorkout != null && currentSelectedDetails != null)
                    RenderGpsAndElevation(currentSelectedWorkout, currentSelectedDetails.TrackPoints);
            };

            Button MkBtn(string t, int w) {
                var b = new Button { Text = t, Width = w, Height = 24, FlatStyle = FlatStyle.Flat, BackColor = pal.SecondaryAccent, ForeColor = System.Drawing.Color.White, Cursor = Cursors.Hand, Margin = new Padding(4, 0, 0, 0) };
                b.FlatAppearance.BorderSize = 0;
                return b;
            }
            var btnPopoutMap = MkBtn("Open in New Window", 142);
            btnPopoutMap.Click += (s, e) => OpenGpsRouteWindow();
            bar.Controls.Add(cmbMapTerrain);
            bar.Controls.Add(btnPopoutMap);
            splitGps.Panel1.Controls.Add(bar);
            plotGpsMap.BringToFront();
        }

        /// <summary>
        /// Opens the active GPS Route and map terrain in a full-size standalone window without the elevation profile.
        /// </summary>
        private void OpenGpsRouteWindow() {
            if(currentSelectedWorkout == null || currentSelectedDetails == null)
                return;

            var pal = ThemePalette.Get(currentTheme, isDarkMode);
            var wa = Screen.FromControl(this).WorkingArea;
            var dlg = new Form { Text = $"GPS Route � {currentSelectedWorkout.Sport} ({currentSelectedWorkout.Date:MM/dd/yyyy})", Size = new Size((int)(wa.Width * 0.85), (int)(wa.Height * 0.85)), StartPosition = FormStartPosition.Manual, BackColor = pal.FormBg, ForeColor = pal.TextFg, Icon = this.Icon };
            var mapCtrl = new InteractiveMapControl(pal, showZoomPill: true) { Dock = DockStyle.Fill };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, BackColor = pal.CardBg, Padding = new Padding(8, 5, 8, 4) };
            var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165 };
            cmb.Items.AddRange(new object[] { "Plain (No Map)", "Street Map", "Satellite", "Topo / Terrain", "Trail & Cycling", "Dark Mode" });
            cmb.SelectedIndex = Math.Max(1, cmbMapTerrain?.SelectedIndex ?? 1);
            cmb.SelectedIndexChanged += (s, e) => mapCtrl.SetLayer((MapTerrainLayer)Math.Max(0, cmb.SelectedIndex));
            bar.Controls.Add(new System.Windows.Forms.Label { Text = "Map Terrain:", AutoSize = true, ForeColor = pal.TextFg, Padding = new Padding(0, 4, 4, 0) });
            bar.Controls.Add(cmb);
            dlg.Controls.Add(mapCtrl);
            dlg.Controls.Add(bar);
            dlg.Shown += (s, e) => {
                dlg.Location = new Point(this.Left + (this.Width - dlg.Width) / 2, this.Top + (this.Height - dlg.Height) / 2);
                mapCtrl.SetRoute(currentSelectedDetails.TrackPoints.Select(p => (p.Longitude, p.Latitude)), (MapTerrainLayer)Math.Max(0, cmb.SelectedIndex), pal);
            };
            dlg.Show(this);
        }

        /// <summary>
        /// Executes the <c>ConfigureLapsGrid</c> operation.
        /// </summary>
        private void ConfigureLapsGrid() {
            dgvLaps.AutoGenerateColumns = false;
            dgvLaps.Columns.Clear();
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lap #", DataPropertyName = "LapNumber" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Distance (mi)", DataPropertyName = "DistanceMiles" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Split Time", DataPropertyName = "FormattedDuration" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg Pace", DataPropertyName = "FormattedPace" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Avg HR (bpm)", DataPropertyName = "AvgHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Max HR (bpm)", DataPropertyName = "MaxHeartRate" });
            dgvLaps.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ascent (ft)", DataPropertyName = "AscentFeet" });
        }

        /// <summary>
        /// Wires the right-click context menu and Delete key handler on <see cref="dgvWorkouts"/> for removing mistaken workouts.
        /// </summary>
        private void WireWorkoutGridDeletion() {
            var ctxMenu = new ContextMenuStrip();
            var mnuRemove = new ToolStripMenuItem("Remove Selected Workout...");
            mnuRemove.Click += (_, _) => RemoveSelectedWorkout();
            ctxMenu.Items.Add(mnuRemove);
            dgvWorkouts.ContextMenuStrip = ctxMenu;

            dgvWorkouts.CellMouseDown += (_, e) => {
                if(e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < dgvWorkouts.Rows.Count) {
                    dgvWorkouts.ClearSelection();
                    dgvWorkouts.Rows[e.RowIndex].Selected = true;
                    dgvWorkouts.CurrentCell = dgvWorkouts.Rows[e.RowIndex].Cells[0];
                }
            };

            dgvWorkouts.KeyDown += (_, e) => {
                if(e.KeyCode == Keys.Delete) {
                    e.Handled = true;
                    RemoveSelectedWorkout();
                }
            };
        }

        /// <summary>
        /// Prompts the user and permanently removes the currently selected workout from memory and cached storage.
        /// </summary>
        private void RemoveSelectedWorkout() {
            if(dgvWorkouts.CurrentRow == null || dgvWorkouts.CurrentRow.Index < 0 || dgvWorkouts.CurrentRow.Index >= filteredWorkouts.Count)
                return;

            WorkoutSummary target = filteredWorkouts.ElementAt(dgvWorkouts.CurrentRow.Index);
            double dist = isMetricUnits ? target.DistanceMiles * MilesToKm : target.DistanceMiles;
            string unit = isMetricUnits ? "km" : "mi";
            string detail = dist > 0 ? $"{dist:F2} {unit}" : $"{target.Duration:hh\\:mm\\:ss}";

            DialogResult confirm = MessageBox.Show(this,
                $"Remove this workout?\n\n{target.Sport} on {target.Date:MM/dd/yyyy HH:mm} ({detail}) [{target.Source}]",
                "Remove Workout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if(confirm != DialogResult.Yes)
                return;

            allWorkouts.RemoveAll(w => w.Date == target.Date && string.Equals(w.Sport, target.Sport, StringComparison.OrdinalIgnoreCase) && string.Equals(w.Source, target.Source, StringComparison.OrdinalIgnoreCase) && Math.Abs(w.DistanceMiles - target.DistanceMiles) < 0.001);
            GarminApiClient.SaveCachedWorkouts(allWorkouts.Where(w => string.Equals(w.Source, "Garmin", StringComparison.OrdinalIgnoreCase)).ToList());
            SaveCachedStravaWorkouts();

            if(!string.Equals(target.Source, "Garmin", StringComparison.OrdinalIgnoreCase) && !string.Equals(target.Source, "Strava", StringComparison.OrdinalIgnoreCase))
                MultiSourceStorageHelper.ReplaceSourceWorkouts(target.Source, allWorkouts.Where(w => string.Equals(w.Source, target.Source, StringComparison.OrdinalIgnoreCase)));

            RefreshSportDropdown();
            ApplyFilters();
        }

        /// <summary>
        /// Opens the workout notes/RPE editor when double-clicking a row.
        /// </summary>
        private void dgvWorkouts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) {
            if(e.RowIndex < 0 || e.RowIndex >= filteredWorkouts.Count)
                return;

            WorkoutSummary workout = filteredWorkouts.ElementAt(e.RowIndex);
            string key = WorkoutHelper.BuildWorkoutKey(workout);

            if(!workoutDataStore.NotesByKey.TryGetValue(key, out WorkoutNoteEntry? existing))
                existing = new WorkoutNoteEntry { WorkoutKey = key };

            using var editor = new WorkoutNoteEditorForm(workout, existing, workoutDataStore.GearList, this.Icon, currentTheme, isDarkMode);

            if(editor.ShowDialog(this) == DialogResult.OK) {
                workoutDataStore.NotesByKey[key] = editor.ResultEntry;
                WorkoutHelper.Save(workoutDataStore);
                dgvWorkouts.InvalidateRow(e.RowIndex);
                UpdateFancySummary();
            }
        }

        /// <summary>
        /// Debounces workout row selection changes and loads lap splits and GPS trackpoints
        /// from either a local .FIT file or in-memory Garmin API streaming.
        /// The  raising the selection event.
        /// An  instance containing the event data.
        /// </summary>
        private async void dgvWorkouts_SelectionChanged(object? sender, EventArgs e) {
            if(dgvWorkouts.CurrentRow == null || dgvWorkouts.CurrentRow.Index < 0 || dgvWorkouts.CurrentRow.Index >= filteredWorkouts.Count)
                return;

            selectionDebounceCts?.Cancel();
            selectionDebounceCts = new CancellationTokenSource();
            CancellationToken token = selectionDebounceCts.Token;
            WorkoutSummary selectedWorkout = filteredWorkouts.ElementAt(dgvWorkouts.CurrentRow.Index);

            if(selectedWorkout.Source == "Strava" ||
                (string.IsNullOrEmpty(selectedWorkout.FullFilePath) && string.IsNullOrEmpty(selectedWorkout.GarminActivityId))) {
                currentSelectedWorkout = selectedWorkout;

                currentSelectedDetails = null;
                lastHoveredTrackIndex = -1;
                ConfigureLapsGrid();
                dgvLaps.DataSource = null;
                plotGpsMap.Plot.Clear();
                plotGpsMap.Plot.Title("Summary Activity (No .FIT file or Garmin Activity ID attached)");
                plotElevation.Plot.Clear();
                plotElevation.Plot.Title($"Total Elevation Gain: +{selectedWorkout.TotalAscentFeet:N0} ft");
                StylePlot(plotGpsMap, currentTheme, isDarkMode);
                StylePlot(plotElevation, currentTheme, isDarkMode);
                return;
            }
            try {
                await Task.Delay(150, token);
            }
            catch(TaskCanceledException) {
                return;
            }

            WorkoutDetails details;
            try {
                if(!string.IsNullOrEmpty(selectedWorkout.FullFilePath))
                    details = await Task.Run(() => GarminFitReader.LoadWorkoutDetails(selectedWorkout.FullFilePath), token);
                else {
                    string apiKey = GarminApiClient.LoadSavedApiKey();
                    details = await GarminApiClient.FetchWorkoutDetailsInMemoryAsync(apiKey, selectedWorkout.GarminActivityId, token);
                }
            }
            catch(OperationCanceledException) { return; }
            catch(Exception ex) {
                if(!token.IsCancellationRequested) {
                    plotGpsMap.Plot.Clear();
                    plotGpsMap.Plot.Title($"Garmin telemetry unavailable ({ex.Message})");
                    StylePlot(plotGpsMap, currentTheme, isDarkMode);
                }

                return;
            }

            if(token.IsCancellationRequested)
                return;

            currentSelectedWorkout = selectedWorkout;
            currentSelectedDetails = details;
            lastHoveredTrackIndex = -1;
            ConfigureLapsGrid();
            dgvLaps.DataSource = null;
            dgvLaps.DataSource = details.Laps;
            RenderGpsAndElevation(selectedWorkout, details.TrackPoints);
        }

        /// <summary>
        /// Maps an instantaneous heart rate value to a training zone color.
        /// The instantaneous heart rate in beats per minute.
        /// A  corresponding to the heart-rate zone.
        /// </summary>
        private static ScottPlot.Color GetHeartRateZoneColor(int heartRate) {
            if(heartRate <= 0)
                return ScottPlot.Colors.SteelBlue;

            if(heartRate < 130)
                return ScottPlot.Colors.DodgerBlue;

            if(heartRate < 150)
                return ScottPlot.Colors.LimeGreen;

            if(heartRate < 165)
                return ScottPlot.Colors.Gold;

            if(heartRate < 175)
                return ScottPlot.Colors.DarkOrange;

            return ScottPlot.Colors.Crimson;
        }

        /// <summary>
        /// Renders the heart-rate color-coded GPS coordinate track and interactive elevation profile chart.
        /// The selected  being displayed.
        /// The ordered list of  trackpoints for the workout.
        /// </summary>
        private async void RenderGpsAndElevation(WorkoutSummary workout, GpsPointList points) {
            EnsureMapTerrainToolbar();
            mapTileCts?.Cancel();
            mapTileCts = new CancellationTokenSource();
            var tileToken = mapTileCts.Token;
            var layer = (MapTerrainLayer)(cmbMapTerrain?.SelectedIndex ?? 0);
            isMapTilesActive = layer != MapTerrainLayer.Plain;
            plotGpsMap.Plot.Clear();
            plotGpsMap.Plot.Legend.ManualItems.Clear();

            foreach(var panel in plotGpsMap.Plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToList())
                plotGpsMap.Plot.Remove(panel);

            plotElevation.Plot.Clear();
            gpsHoverMarker = null;
            lastHoveredTrackIndex = -1;

            if(points.Count > 1) {
                var projected = isMapTilesActive ? points.Select(p => MapTileRenderer.LonLatToMercator(p.Longitude, p.Latitude)).ToArray() : points.Select(p => (X: p.Longitude, Y: p.Latitude)).ToArray();
                var lons = projected.Select(p => p.X).ToArray();
                var lats = projected.Select(p => p.Y).ToArray();
                var miles = points.Select(p => p.CumulativeMiles).ToArray();
                var alts = points.Select(p => p.AltitudeFeet).ToArray();
                // Batch contiguous trackpoint segments that share the same heart-rate zone color
                int runStart = 0;
                ScottPlot.Color runColor = GetHeartRateZoneColor(points.ElementAt(0).HeartRate);

                for(int i = 1; i < points.Count; i++) {
                    ScottPlot.Color nextColor = GetHeartRateZoneColor(points.ElementAt(i).HeartRate);
                    bool isLastPoint = i == points.Count - 1;

                    if(nextColor != runColor || isLastPoint) {
                        int length = i - runStart + 1;
                        var segLons = new double[length];
                        var segLats = new double[length];
                        Array.Copy(lons, runStart, segLons, 0, length);
                        Array.Copy(lats, runStart, segLats, 0, length);
                        var seg = plotGpsMap.Plot.Add.ScatterLine(segLons, segLats);
                        seg.Color = runColor;
                        seg.LineWidth = 3.0f;

                        if(isLastPoint && nextColor != runColor) {
                            var finalSeg = plotGpsMap.Plot.Add.Line(
                                lons.ElementAt(i - 1), lats.ElementAt(i - 1),
                                lons.ElementAt(i), lats.ElementAt(i));
                            finalSeg.Color = nextColor;
                            finalSeg.LineWidth = 3.0f;
                        }
                        runStart = i;
                        runColor = nextColor;
                    }
                }

                // Add start, finish, and hidden hover tracking markers
                double startLon = lons.First();
                double startLat = lats.First();
                double endLon = lons.Last();
                double endLat = lats.Last();
                var startMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                startMarker.Color = ScottPlot.Colors.LimeGreen;
                startMarker.Size = 11;
                var endMarker = plotGpsMap.Plot.Add.Marker(endLon, endLat);
                endMarker.Color = ScottPlot.Colors.Crimson;
                endMarker.Size = 11;
                gpsHoverMarker = plotGpsMap.Plot.Add.Marker(startLon, startLat);
                gpsHoverMarker.Color = ScottPlot.Colors.Cyan;
                gpsHoverMarker.Size = 12;
                gpsHoverMarker.IsVisible = false;
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "<130 bpm", FillColor = ScottPlot.Colors.DodgerBlue });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "130-149", FillColor = ScottPlot.Colors.LimeGreen });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "150-164", FillColor = ScottPlot.Colors.Gold });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "165-174", FillColor = ScottPlot.Colors.DarkOrange });
                plotGpsMap.Plot.Legend.ManualItems.Add(new ScottPlot.LegendItem { LabelText = "175+ bpm", FillColor = ScottPlot.Colors.Crimson });
                plotGpsMap.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
                plotGpsMap.Plot.ShowLegend(ScottPlot.Edge.Bottom);
                plotGpsMap.Plot.Title($"GPS Route (HR Zones) � {workout.Sport} ({workout.Date:MM/dd/yyyy})");
                plotGpsMap.Plot.XLabel("Longitude (�)");
                plotGpsMap.Plot.YLabel("Latitude (�)");
                // Render elevation profile line with shaded area beneath
                var elevLine = plotElevation.Plot.Add.ScatterLine(miles, alts);
                ScottPlot.Color elevBaseColor = isDarkMode ? ScottPlot.Color.FromHex("#BAE6FD") : ScottPlot.Colors.DodgerBlue;
                elevLine.Color = elevBaseColor;
                elevLine.LineWidth = 2.0f;
                double minAlt = alts.Min();
                var baseline = Enumerable.Repeat(minAlt, alts.Length).ToArray();
                var elevFill = plotElevation.Plot.Add.FillY(miles, alts, baseline);
                elevFill.FillColor = elevBaseColor.WithAlpha(isDarkMode ? 0.55 : 0.25);
                plotElevation.Plot.Title($"Elevation Profile (+{workout.TotalAscentFeet:N0} ft) � Hover to Inspect");
                plotElevation.Plot.XLabel("Distance (Miles)");
                plotElevation.Plot.YLabel("Elevation (ft)");
            }
            else {
                plotGpsMap.Plot.Title("No GPS Data Recorded (Indoor / Stationary Workout)");
                plotElevation.Plot.Title("No Elevation Data Available");
            }
            plotGpsMap.Plot.Axes.AutoScale();
            plotElevation.Plot.Axes.AutoScale();
            StylePlot(plotGpsMap, currentTheme, isDarkMode);
            StylePlot(plotElevation, currentTheme, isDarkMode);

            if(points.Count > 1) {
                var pAll = isMapTilesActive ? points.Select(p => MapTileRenderer.LonLatToMercator(p.Longitude, p.Latitude)).ToArray() : points.Select(p => (X: p.Longitude, Y: p.Latitude)).ToArray();
                double minX = pAll.Min(p => p.X), maxX = pAll.Max(p => p.X), minY = pAll.Min(p => p.Y), maxY = pAll.Max(p => p.Y);
                double cx = (minX + maxX) / 2.0, cy = (minY + maxY) / 2.0;
                double spanX = Math.Max(isMapTilesActive ? 60 : 0.0005, (maxX - minX) * 1.15);
                double spanY = Math.Max(isMapTilesActive ? 60 : 0.0005, (maxY - minY) * 1.15);
                double dpi = Math.Max(1.0, plotGpsMap.DeviceDpi / 96.0);
                double dataW = (plotGpsMap.Plot.LastRender.DataRect.Width > 50 ? plotGpsMap.Plot.LastRender.DataRect.Width : Math.Max(200, plotGpsMap.Width - 110)) * dpi;
                double dataH = (plotGpsMap.Plot.LastRender.DataRect.Height > 50 ? plotGpsMap.Plot.LastRender.DataRect.Height : Math.Max(120, plotGpsMap.Height - 95)) * dpi;
                double aspect = Math.Max(0.4, dataW / dataH);

                if(spanX / spanY < aspect)
                    spanX = spanY * aspect;
                else
                    spanY = spanX / aspect;
                plotGpsMap.Plot.Axes.SetLimits(cx - spanX / 2.0, cx + spanX / 2.0, cy - spanY / 2.0, cy + spanY / 2.0);
            }

            plotGpsMap.Plot.Axes.AutoScale();

            await MapTileRenderer.ApplyTileBackgroundAsync(plotGpsMap.Plot, layer, points.Min(p => p.Longitude), points.Max(p => p.Longitude), points.Min(p => p.Latitude), points.Max(p => p.Latitude), tileToken, 0);
            plotGpsMap.Plot.Axes.Bottom.TickLabelStyle.IsVisible = true;
            plotGpsMap.Plot.Axes.Left.TickLabelStyle.IsVisible = true;
            var bx = new ScottPlot.TickGenerators.NumericAutomatic { LabelFormatter = v => isMapTilesActive ? $"{v / 20037508.342789244 * 180.0:F4}" : $"{v:F4}" };
            var ly = new ScottPlot.TickGenerators.NumericAutomatic { LabelFormatter = v => isMapTilesActive ? $"{180.0 / Math.PI * (2.0 * Math.Atan(Math.Exp(v / 20037508.342789244 * Math.PI)) - Math.PI / 2.0):F4}" : $"{v:F4}" };
            plotGpsMap.Plot.Axes.Bottom.TickGenerator = bx;
            plotGpsMap.Plot.Axes.Left.TickGenerator = ly;
            plotGpsMap.Refresh();
        }

        /// <summary>
        /// Updates the synced GPS route marker and displays mile, elevation, heart rate, and pace on mouse hover.
        /// Skips redundant redraws when the nearest trackpoint index has not changed.
        /// The elevation  control.
        /// A  containing the cursor pixel coordinates.
        /// </summary>
        private void plotElevation_MouseMove(object? sender, MouseEventArgs e) {
            if(currentSelectedDetails == null || currentSelectedDetails.TrackPoints.Count == 0)
                return;

            Pixel mousePixel = new(e.X, e.Y);
            Coordinates mouseCoords = plotElevation.Plot.GetCoordinates(mousePixel);
            GpsPointList pts = currentSelectedDetails.TrackPoints;
            int nearestIdx = 0;
            double bestDiff = double.MaxValue;

            for(int i = 0; i < pts.Count; i++) {
                double diff = Math.Abs(pts.ElementAt(i).CumulativeMiles - mouseCoords.X);

                if(diff < bestDiff) {
                    bestDiff = diff;
                    nearestIdx = i;
                }
            }

            if(nearestIdx == lastHoveredTrackIndex)
                return;

            lastHoveredTrackIndex = nearestIdx;
            GpsPoint pt = pts.ElementAt(nearestIdx);

            if(gpsHoverMarker != null) {
                var hp = isMapTilesActive ? MapTileRenderer.LonLatToMercator(pt.Longitude, pt.Latitude) : (X: pt.Longitude, Y: pt.Latitude);
                gpsHoverMarker.Position = new Coordinates(hp.X, hp.Y);
                gpsHoverMarker.IsVisible = true;
                plotGpsMap.Plot.Axes.Bottom.TickLabelStyle.IsVisible = true;
                plotGpsMap.Plot.Axes.Left.TickLabelStyle.IsVisible = true;
                var bx = new ScottPlot.TickGenerators.NumericAutomatic { LabelFormatter = v => isMapTilesActive ? $"{v / 20037508.342789244 * 180.0:F4}" : $"{v:F4}" };
                var ly = new ScottPlot.TickGenerators.NumericAutomatic { LabelFormatter = v => isMapTilesActive ? $"{180.0 / Math.PI * (2.0 * Math.Atan(Math.Exp(v / 20037508.342789244 * Math.PI)) - Math.PI / 2.0):F4}" : $"{v:F4}" };
                plotGpsMap.Plot.Axes.Bottom.TickGenerator = bx;
                plotGpsMap.Plot.Axes.Left.TickGenerator = ly;
                plotGpsMap.Refresh();
            }

            string paceText = pt.PaceMinPerMile > 0 && pt.PaceMinPerMile < 60
            ? $"{(int)pt.PaceMinPerMile}:{(int)((pt.PaceMinPerMile % 1) * 60):D2}/mi"
            : "--";
            plotElevation.Plot.Title($"Mile {pt.CumulativeMiles:F2} | Elev: {pt.AltitudeFeet:F0} ft | HR: {pt.HeartRate} bpm | Pace: {paceText}");
            plotElevation.Refresh();
        }
    }
}

