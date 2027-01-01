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
    /// <summary>
    /// Represents the <see cref="AddRaceForm"/> class.
    /// </summary>
    internal sealed partial class AddRaceForm {
        /// <summary>
        /// Builds the editor layout, themed grid, and action buttons.
        /// </summary>
        private void BuildLayout() {
            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 212));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 212));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 212));
            cmbEvent.Items.AddRange(new object[] { "Run", "Bike", "Swim", "Triathlon", "Duathlon", "Aquathlon", "MTB", "Trail" });
            cmbState.Items.AddRange(new object[] { "", "AL", "AK", "AZ", "AR", "CA", "CO", "CT", "DE", "DC", "FL", "GA", "HI", "ID", "IL", "IN", "IA", "KS", "KY", "LA", "ME", "MD", "MA", "MI", "MN", "MS", "MO", "MT", "NE", "NV", "NH", "NJ", "NM", "NY", "NC", "ND", "OH", "OK", "OR", "PA", "RI", "SC", "SD", "TN", "TX", "UT", "VT", "VA", "WA", "WV", "WI", "WY" });

            foreach(var item in cmbState.Items)
                cmbFromState.Items.Add(item);

            cmbCountry.Items.AddRange(new object[] { "USA", "Canada", "Greece", "United Kingdom", "France", "Germany", "Italy", "Spain", "Switzerland", "Austria", "Netherlands", "Ireland", "Portugal", "Norway", "Sweden", "Australia", "New Zealand", "Japan", "Mexico" });
            cmbCountry.Text = "USA";
            cmbCountry.TextChanged += (_, _) => UpdateCountryRegionMode();
            cmbState.Text = "AZ";
            cmbFromState.Text = "AZ";
            txtCity.Leave += (_, _) => { if(string.IsNullOrWhiteSpace(txtZip.Text)) txtZip.Text = GetDefaultZip(txtCity.Text, cmbState.Text); };
            cmbEvent.SelectedIndexChanged += (s, e) => RebuildDistanceBoxes();
            chkFixedTime.CheckedChanged += (s, e) => ToggleFixedTime();
            chkRegistered.CheckedChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; btnSave.Text = "Save"; if(editingRace != null) btnUpd.Enabled = true; };
            txtWebsite.TextChanged += (s, e) => { if(!isInitializing) hasUnsavedChanges = true; btnSave.Enabled = true; btnSave.Text = "Save"; if(editingRace != null) btnUpd.Enabled = true; };
            dgvRaces.DataBindingComplete += (_, _) => {
                if(dgvRaces.Columns.Contains("Website"))
                    dgvRaces.Columns["Website"].FillWeight = 185f;

                foreach(DataGridViewColumn col in dgvRaces.Columns) {
                    bool sortable = col.Name is "Event" or "Date" or "Status";
                    col.SortMode = sortable ? DataGridViewColumnSortMode.Programmatic : DataGridViewColumnSortMode.NotSortable;
                    col.HeaderCell.SortGlyphDirection = SortOrder.None;
                    col.HeaderText = sortable && col.Name == sortColumn ? $"{col.Name} {(sortAscending ? "▲" : "▼")}" : col.Name;
                }

                if(dgvRaces.Columns.Contains("Distance"))
                    dgvRaces.Columns["Distance"].FillWeight = 145f;

                foreach(DataGridViewRow row in dgvRaces.Rows) {
                    bool isReg = string.Equals(row.Cells["Status"]?.Value?.ToString(), "✓ Registered", StringComparison.Ordinal);
                    RaceRegistrationHelper.StyleRaceGridRow(row, isReg, palette.CardBg, palette.TextFg);
                    string? url = row.Cells["Website"]?.Value?.ToString();

                    if(!string.IsNullOrWhiteSpace(url) && url != "--") {
                        row.Cells["Website"].Style.ForeColor = palette.PrimaryAccent;
                        row.Cells["Website"].Style.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Underline);
                    }
                }
            };
            chkShowPast.CheckedChanged += (s, e) => RefreshGrid();
            dgvRaces.ClearSelection();
            dgvRaces.ClearSelection();
            hasUnsavedChanges = false;
            StyleBtn(btnAdd, "+ Add Race", 98);
            btnAdd.BackColor = palette.PrimaryAccent;
            btnAdd.ForeColor = Color.White;
            btnAdd.Click += (s, e) => SaveEntry(true);
            StyleBtn(btnUpd, "Update", 78);
            btnUpd.Enabled = false;
            btnUpd.Paint += (s, pe) => { if(!btnUpd.Enabled) { using var bg = new SolidBrush(Color.FromArgb(226, 232, 240)); pe.Graphics.FillRectangle(bg, btnUpd.ClientRectangle); TextRenderer.DrawText(pe.Graphics, btnUpd.Text, btnUpd.Font, btnUpd.ClientRectangle, Color.FromArgb(100, 116, 139), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); } };
            btnUpd.Click += (s, e) => SaveEntry(false);
            StyleBtn(btnClr, "Clear", 66);
            btnClr.Click += (s, e) => ClearEditor();
            StyleBtn(btnRem, "Remove", 78);
            btnRem.Click += RemoveSelected;
            var toolbar = AddRaceTopPanelBuilder.CreateActionToolbar(palette.CardBg, palette.TextFg, btnAdd, btnUpd, btnClr, btnRem, chkShowPast);

            var topCards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 190, ColumnCount = 3, RowCount = 1, BackColor = palette.FormBg };
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            Font lf = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            Label FLbl(string s) => new Label { Text = s, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = palette.TextFg, Font = lf };

            TableLayoutPanel MakeRow(params (Control ctrl, SizeType st, float val)[] cols) {
                var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = cols.Length, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty };
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                for(int i = 0; i < cols.Length; i++) {
                    row.ColumnStyles.Add(new ColumnStyle(cols[i].st, cols[i].val));
                    row.Controls.Add(cols[i].ctrl, i, 0);
                }

                return row;
            }

            // Column 1: EVENT & GOAL
            var cardEvent = AddRaceTopPanelBuilder.CreateSectionCard("EVENT && GOAL", palette.CardBg, palette.HeaderBg, new Padding(0, 0, 5, 0), 76, out var eb);
            txtRaceName.Dock = DockStyle.Fill;
            txtRaceName.Margin = new Padding(0, 3, 0, 3);
            eb.Controls.Add(FLbl("Race Name:"), 0, 0);
            eb.Controls.Add(txtRaceName, 1, 0);

            cmbEvent.Dock = DockStyle.Fill;
            cmbEvent.Margin = new Padding(0, 3, 0, 3);
            dtpRaceDate.Dock = DockStyle.Fill;
            dtpRaceDate.Margin = new Padding(0, 3, 0, 3);
            var rEvDate = MakeRow(
                (cmbEvent, SizeType.Percent, 50f),
                (new Label { Text = "Date:", AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = palette.TextFg, Font = lf, Padding = new Padding(10, 0, 4, 0) }, SizeType.AutoSize, 0),
                (dtpRaceDate, SizeType.Percent, 50f));
            eb.Controls.Add(FLbl("Event:"), 0, 1);
            eb.Controls.Add(rEvDate, 1, 1);

            lblDist.Dock = DockStyle.Fill;
            lblDist.TextAlign = ContentAlignment.MiddleLeft;
            lblDist.ForeColor = palette.TextFg;
            lblDist.Font = lf;
            lblDist.Padding = Padding.Empty;
            pnlDistanceInputs.Dock = DockStyle.Fill;
            pnlDistanceInputs.AutoSize = false;
            pnlDistanceInputs.Margin = Padding.Empty;
            pnlDistanceInputs.Padding = new Padding(0, 2, 0, 0);
            eb.SizeChanged += (_, _) => RebuildDistanceBoxes();
            eb.Controls.Add(lblDist, 0, 2);
            eb.Controls.Add(pnlDistanceInputs, 1, 2);

            lblGoal.Dock = DockStyle.Fill;
            lblGoal.TextAlign = ContentAlignment.MiddleLeft;
            lblGoal.ForeColor = palette.TextFg;
            lblGoal.Font = lf;
            lblGoal.Padding = Padding.Empty;
            lblFixedTime.ForeColor = palette.TextFg;
            lblFixedTime.Font = lf;
            chkFixedTime.ForeColor = palette.TextFg;
            chkFixedTime.Font = lf;
            var rGoal = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty, Padding = new Padding(0, 3, 0, 0) };
            rGoal.Controls.AddRange(new Control[] { numHrs, new Label { Text = "h", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Padding = new Padding(1, 5, 4, 0) }, numMins, new Label { Text = "m", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Padding = new Padding(1, 5, 4, 0) }, numSecs, new Label { Text = "s", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Padding = new Padding(1, 5, 8, 0) }, chkFixedTime, lblFixedTime, numFixedHrs });
            rGoal.Controls.SetChildIndex(lblFixedTime, rGoal.Controls.GetChildIndex(numFixedHrs));
            eb.Controls.Add(lblGoal, 0, 3);
            eb.Controls.Add(rGoal, 1, 3);

            // Column 2: LOCATION & REGISTRATION
            var cardLoc = AddRaceTopPanelBuilder.CreateSectionCard("LOCATION && REGISTRATION", palette.CardBg, palette.HeaderBg, new Padding(5, 0, 5, 0), 74, out var lb);
            lblRaceState.ForeColor = palette.TextFg;
            lblRaceState.Font = lf;
            lblRaceState.Dock = DockStyle.Fill;
            lblRaceState.TextAlign = ContentAlignment.MiddleLeft;
            lblRaceState.Padding = new Padding(10, 0, 4, 0);
            txtCity.Dock = DockStyle.Fill;
            txtCity.Margin = new Padding(0, 3, 0, 3);
            cmbState.Dock = DockStyle.Fill;
            cmbState.Margin = new Padding(0, 3, 0, 3);
            var rCitySt = MakeRow((txtCity, SizeType.Percent, 68f), (lblRaceState, SizeType.AutoSize, 0), (cmbState, SizeType.Percent, 32f));
            lb.Controls.Add(FLbl("Race City:"), 0, 0);
            lb.Controls.Add(rCitySt, 1, 0);

            cmbCountry.Dock = DockStyle.Fill;
            cmbCountry.Margin = new Padding(0, 3, 0, 3);
            txtZip.Dock = DockStyle.Fill;
            txtZip.Margin = new Padding(0, 3, 0, 3);
            var rCtryZip = MakeRow(
                (cmbCountry, SizeType.Percent, 62f),
                (new Label { Text = "Zip:", AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = palette.TextFg, Font = lf, Padding = new Padding(10, 0, 4, 0) }, SizeType.AutoSize, 0),
                (txtZip, SizeType.Percent, 38f));
            lb.Controls.Add(FLbl("Country:"), 0, 1);
            lb.Controls.Add(rCtryZip, 1, 1);

            StyleBtn(btnOpenWebsite, "Open", 62);
            btnOpenWebsite.Dock = DockStyle.Fill;
            btnOpenWebsite.Margin = new Padding(6, 2, 0, 2);
            btnOpenWebsite.Click += (_, _) => RaceRegistrationHelper.OpenRaceWebsite(this, txtWebsite.Text);
            txtWebsite.Dock = DockStyle.Fill;
            txtWebsite.Margin = new Padding(0, 3, 0, 3);
            var rWeb = MakeRow((txtWebsite, SizeType.Percent, 100f), (btnOpenWebsite, SizeType.Absolute, 68f));
            lb.Controls.Add(FLbl("Website:"), 0, 2);
            lb.Controls.Add(rWeb, 1, 2);
            chkRegistered.Dock = DockStyle.Fill;
            chkRegistered.TextAlign = ContentAlignment.MiddleLeft;
            lb.Controls.Add(FLbl("Status:"), 0, 3);
            lb.Controls.Add(chkRegistered, 1, 3);

            // Column 3: TRAVEL & ROUTE
            var cardTravel = AddRaceTopPanelBuilder.CreateSectionCard("TRAVEL && ROUTE", palette.CardBg, palette.HeaderBg, new Padding(5, 0, 0, 0), 78, out var tb);
            txtFromAddress.Dock = DockStyle.Fill;
            txtFromAddress.Margin = new Padding(0, 3, 0, 3);
            tb.Controls.Add(FLbl("From Street:"), 0, 0);
            tb.Controls.Add(txtFromAddress, 1, 0);

            lblFromState.ForeColor = palette.TextFg;
            lblFromState.Font = lf;
            lblFromState.Dock = DockStyle.Fill;
            lblFromState.TextAlign = ContentAlignment.MiddleLeft;
            lblFromState.Padding = new Padding(8, 0, 4, 0);
            txtFromCity.Dock = DockStyle.Fill;
            txtFromCity.Margin = new Padding(0, 3, 0, 3);
            cmbFromState.Dock = DockStyle.Fill;
            cmbFromState.Margin = new Padding(0, 3, 0, 3);
            txtFromZip.Dock = DockStyle.Fill;
            txtFromZip.Margin = new Padding(0, 3, 0, 3);
            var rTC = MakeRow(
                (txtFromCity, SizeType.Percent, 48f),
                (lblFromState, SizeType.AutoSize, 0),
                (cmbFromState, SizeType.Percent, 26f),
                (new Label { Text = "Zip:", AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = palette.TextFg, Font = lf, Padding = new Padding(8, 0, 4, 0) }, SizeType.AutoSize, 0),
                (txtFromZip, SizeType.Percent, 26f));
            tb.Controls.Add(FLbl("From City:"), 0, 1);
            tb.Controls.Add(rTC, 1, 1);

            txtDistFrom.Dock = DockStyle.Fill;
            txtDistFrom.Margin = new Padding(0, 3, 0, 3);
            StyleBtn(btnCalcDist, "Calc Dist", 84);
            btnCalcDist.Dock = DockStyle.Fill;
            btnCalcDist.Margin = new Padding(8, 2, 0, 2);
            btnCalcDist.Click += async (_, _) => await CalcTravelAsync();
            StyleBtn(btnRouteMap, "Google Maps", 108);
            btnRouteMap.Dock = DockStyle.Fill;
            btnRouteMap.Margin = new Padding(6, 2, 0, 2);
            btnRouteMap.BackColor = Color.FromArgb(16, 185, 129);
            btnRouteMap.ForeColor = Color.White;
            btnRouteMap.Click += (_, _) => ShowRouteMap();
            var rTD = MakeRow(
                (txtDistFrom, SizeType.Percent, 100f),
                (new Label { Text = isMetric ? "km" : "mi", AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Padding = new Padding(3, 0, 4, 0) }, SizeType.AutoSize, 0),
                (btnCalcDist, SizeType.Absolute, 92f),
                (btnRouteMap, SizeType.Absolute, 114f));
            tb.Controls.Add(FLbl("Distance:"), 0, 2);
            tb.Controls.Add(rTD, 1, 2);

            topCards.Controls.Add(cardEvent, 0, 0);
            topCards.Controls.Add(cardLoc, 1, 0);
            topCards.Controls.Add(cardTravel, 2, 0);
            UpdateCountryRegionMode();

            var bot = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(0, 10, 0, 0) };
            var botFlow = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = Padding.Empty, Margin = Padding.Empty };
            StyleBtn(btnClose, "Close", 88);
            btnClose.Click += (s, e) => Close();
            StyleBtn(btnSave, "Save", 88);
            btnSave.Enabled = true;
            btnSave.Text = "Save";
            btnSave.Click += (s, e) => {
                if(!string.IsNullOrWhiteSpace(txtRaceName.Text))
                    SaveEntry(editingRace == null);
                else
                    WorkoutHelper.Save(dataStore);

                hasUnsavedChanges = false;
                btnSave.Text = "Saved ✓";
                btnSave.Refresh();
            };
            botFlow.Controls.Add(btnClose);
            botFlow.Controls.Add(btnSave);
            botFlow.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Add / Edit Race — Guide & Examples", "HOW TO ADD & MANAGE TARGET RACES", "1. ADDING A RACE\r\n• Enter Race Name, choose Event (Run, Bike, Swim, Triathlon, Duathlon, Aquabike, or Fixed Time), pick Race Date, enter Distance(s), and set Goal (H:M:S).\r\n• Click + Add Race to append to the schedule, then click Save (or confirm on Close) to persist.\r\n\r\n2. MULTI-SPORT & FIXED-TIME EVENTS\r\n• Triathlon / Duathlon / Aquabike: Separate leg inputs appear automatically (e.g., Swim 1.2 mi, Bike 56.0 mi, Run 13.1 mi for Oceanside 70.3).\r\n• Fixed Time (e.g., 6-Hour, 12-Hour, 24-Hour): Check Fixed Time to switch Goal (H:M:S) to the Time (H) spinner.\r\n\r\n3. EDITING, REMOVING & PAST RACES\r\n• Click any row in the grid to load it into the editor, adjust values, and click Update.\r\n• Check Show Past Races to review completed events or delete outdated entries with Remove.\r\n\r\nEXAMPLES\r\n• Marathon: Name = ATY Marathon, Event = Run, Distance = 26.20 mi, Goal = 03:45:00 -> Target Pace = 8:35 /mi.\r\n• Half Ironman: Name = Oceanside 70.3, Event = Triathlon, Swim = 1.2 mi, Bike = 56.0 mi, Run = 13.1 mi, Goal = 05:30:00.\r\n• 24-Hour Ultra: Name = Desert Solstice 24H, Event = Fixed Time, Time (H) = 24."));
            bot.Controls.Add(botFlow);

            dgvRaces.Dock = DockStyle.Fill;
            dgvRaces.Visible = true;
            dgvRaces.ReadOnly = true;
            dgvRaces.AllowUserToAddRows = false;
            dgvRaces.RowHeadersVisible = false;
            dgvRaces.BorderStyle = BorderStyle.FixedSingle;
            dgvRaces.RowTemplate.Height = 32;
            dgvRaces.ColumnHeadersHeight = 36;
            dgvRaces.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRaces.Font = new Font("Segoe UI", 9.5f);
            dgvRaces.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            dgvRaces.BackgroundColor = palette.CardBg;
            dgvRaces.GridColor = palette.GridColor;
            dgvRaces.DefaultCellStyle.BackColor = palette.CardBg;
            dgvRaces.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvRaces.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvRaces.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.HeaderBg;
            dgvRaces.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvRaces.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(Math.Max(0, palette.CardBg.R - 6), Math.Max(0, palette.CardBg.G - 6), Math.Max(0, palette.CardBg.B - 4));
            dgvRaces.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRaces.EnableHeadersVisualStyles = false;
            dgvRaces.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRaces.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRaces.ColumnHeaderMouseClick += (_, e) => { if(e.ColumnIndex < 0) return; string clicked = dgvRaces.Columns[e.ColumnIndex].Name; if(clicked is not ("Event" or "Date" or "Status")) return; if(sortColumn == clicked) sortAscending = !sortAscending; else { sortColumn = clicked; sortAscending = true; } RefreshGrid(); };
            dgvRaces.CellClick += (s, e) => {
                if(e.RowIndex < 0)
                    return;

                LoadSelected(e.RowIndex);

                if(e.ColumnIndex >= 0 && dgvRaces.Columns[e.ColumnIndex].Name == "Website") {
                    string? url = dgvRaces.Rows[e.RowIndex].Cells["Website"].Value?.ToString();

                    if(!string.IsNullOrWhiteSpace(url) && url != "--")
                        RaceRegistrationHelper.OpenRaceWebsite(this, url);
                }
            };
            dgvRaces.CellMouseEnter += (_, e) => {
                if(e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRaces.Columns[e.ColumnIndex].Name == "Website") {
                    string? url = dgvRaces.Rows[e.RowIndex].Cells["Website"].Value?.ToString();
                    dgvRaces.Cursor = (!string.IsNullOrWhiteSpace(url) && url != "--") ? Cursors.Hand : Cursors.Default;
                }
                else
                    dgvRaces.Cursor = Cursors.Default;
            };
            dgvRaces.SelectionChanged += (s, e) => { if(!isInitializing && dgvRaces.Focused && dgvRaces.CurrentRow != null) LoadSelected(dgvRaces.CurrentRow.Index); };
            this.Shown += (_, _) => {
                if(dgvRaces.Rows.Count > 0) {
                    dgvRaces.Rows[0].Selected = true;
                    LoadSelected(0);
                    txtFromZip.Clear();
                    txtDistFrom.Clear();
                    txtWebsite.Clear();
                    RaceRegistrationHelper.ApplyRegistrationToggleState(chkRegistered, false);
                    chkRegistered.ForeColor = palette.TextFg;
                    hasUnsavedChanges = false;
                }
            };

            var contentHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 12, 14, 12), BackColor = palette.FormBg };
            var sp1 = new Panel { Dock = DockStyle.Top, Height = 8 };
            var sp2 = new Panel { Dock = DockStyle.Top, Height = 8 };
            contentHost.Controls.Add(dgvRaces);
            contentHost.Controls.Add(sp2);
            contentHost.Controls.Add(topCards);
            contentHost.Controls.Add(sp1);
            contentHost.Controls.Add(toolbar);
            contentHost.Controls.Add(bot);
            dgvRaces.BringToFront();

            var hdr = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = palette.HeaderBg };
            hdr.Controls.Add(new Label { Text = "TARGET RACE PLANNER  •  SCHEDULE && GOAL PACE", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 7) });
            hdr.Controls.Add(new Label { Text = "Add or edit upcoming races, multi-sport legs, and fixed-time events", ForeColor = Color.FromArgb(215, 224, 238), Font = new Font("Segoe UI", 8.75f), AutoSize = true, Location = new Point(16, 28) });

            Controls.Add(contentHost);
            Controls.Add(hdr);
            contentHost.BringToFront();

            void MarkEdited() {
                if(isInitializing)
                    return;

                hasUnsavedChanges = true;
                btnSave.Enabled = true;

                if(btnSave.Text != "Save") {
                    btnSave.Text = "Save";
                    btnSave.Refresh();
                }

                RaceRegistrationHelper.SyncEditorActionButtons(btnAdd, btnUpd, btnRem, editingRace != null, !string.IsNullOrWhiteSpace(txtRaceName.Text), true);
            }

            foreach(TextBox tbInput in new[] { txtRaceName, txtDist1, txtDist2, txtDist3, txtCity, txtZip, txtWebsite, txtFromAddress, txtFromCity, txtFromZip, txtDistFrom }) {
                tbInput.TextChanged += (_, _) => MarkEdited();
                tbInput.KeyUp += (_, _) => MarkEdited();
            }

            foreach(ComboBox cbInput in new[] { cmbEvent, cmbState, cmbCountry, cmbFromState }) {
                cbInput.SelectedIndexChanged += (_, _) => MarkEdited();
                cbInput.TextChanged += (_, _) => MarkEdited();
            }

            foreach(NumericUpDown numInput in new[] { numHrs, numMins, numSecs, numFixedHrs })
                numInput.ValueChanged += (_, _) => MarkEdited();

            foreach(CheckBox chkInput in new[] { chkFixedTime, chkRegistered })
                chkInput.CheckedChanged += (_, _) => MarkEdited();

            dtpRaceDate.ValueChanged += (_, _) => MarkEdited();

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
        private void RebuildDistanceBoxes() => AddRaceTopPanelBuilder.PopulateDistanceInputs(pnlDistanceInputs, cmbEvent.SelectedItem?.ToString() ?? "Run", isMetric, palette.TextFg, txtDist1, txtDist2, txtDist3);

        /// <summary>
        /// Adds or updates a race entry and saves it to disk.
        /// </summary>
        /// <param name="isNew"><see langword="true"/> to add a new race; <see langword="false"/> to update.</param>
        private void SaveEntry(bool isNew) {
            if(string.IsNullOrWhiteSpace(txtRaceName.Text))
                return;

            if(isNew && editingRace != null)
                return;

            if(isNew && dataStore.TargetRaces.Any(r =>
                string.Equals(r.Name.Trim(), txtRaceName.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
                r.RaceDate.Date == dtpRaceDate.Value.Date)) {
                MessageBox.Show(this, "A race with this name and date already exists. Click Update to modify it or Clear to enter a new race.", "Duplicate Race", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            double f = isMetric ? MilesToKm : 1.0;
            string ev = cmbEvent.SelectedItem?.ToString() ?? "Run";
            ;
            bool fixedMode = chkFixedTime.Checked;
            double swimFactor = isMetric ? 1609.344 : 1760.0;
            double d1Factor = ev is "Swim" or "Triathlon" or "Aquathlon" ? swimFactor : f;
            double d1 = !fixedMode && double.TryParse(txtDist1.Text, out double v1) ? v1 / d1Factor : 0, d2 = !fixedMode && double.TryParse(txtDist2.Text, out double v2) ? v2 / f : 0, d3 = !fixedMode && double.TryParse(txtDist3.Text, out double v3) ? v3 / f : 0;
            TargetRaceEntry t = isNew || editingRace == null ? new TargetRaceEntry() : editingRace;
            t.Name = txtRaceName.Text.Trim();
            t.Sport = ev;
            t.RaceDate = dtpRaceDate.Value.Date;
            t.FixedTimeDiscipline = fixedMode ? ev : string.Empty;
            t.Location = string.Join(", ", new[] { txtCity.Text.Trim(), cmbState.Text.Trim(), txtZip.Text.Trim(), cmbCountry.Text.Trim() }.Where(s => !string.IsNullOrWhiteSpace(s)));
            t.FromAddress = string.Join(", ", new[] { txtFromAddress.Text.Trim(), txtFromCity.Text.Trim(), cmbFromState.Text.Trim(), txtFromZip.Text.Trim() }.Where(s => !string.IsNullOrWhiteSpace(s)));
            t.DistanceFromMiles = double.TryParse(txtDistFrom.Text, out double dFrom) ? Math.Round(dFrom / f, 2) : 0;
            t.IsRegistered = RaceRegistrationHelper.ResolveRegisteredFlag(editingRace, isNew, chkRegistered.Checked);
            t.WebsiteUrl = RaceRegistrationHelper.NormalizeWebsiteUrl(txtWebsite.Text);
            t.SwimMiles = ev is "Triathlon" or "Aquathlon" ? d1 : 0;
            t.BikeMiles = ev is "Triathlon" or "Duathlon" ? d2 : 0;
            t.RunMiles = ev == "Triathlon" ? d3 : (ev == "Duathlon" ? d1 : (ev == "Aquathlon" ? d2 : 0));
            t.Run2Miles = ev == "Duathlon" ? d3 : 0;
            t.DistanceMiles = fixedMode ? 0 : (ev is "Triathlon" or "Duathlon" ? Math.Round(d1 + d2 + d3, 2) : (ev == "Aquathlon" ? Math.Round(d1 + d2, 2) : Math.Round(d1, 2)));
            t.GoalDurationSeconds = fixedMode ? (double)numFixedHrs.Value * 3600.0 : (((double)numHrs.Value * 3600) + ((double)numMins.Value * 60) + (double)numSecs.Value);

            if(isNew || editingRace == null)
                dataStore.TargetRaces.Add(t);

            WorkoutHelper.Save(dataStore);
            RefreshGrid();
            hasUnsavedChanges = false;
            btnSave.Enabled = true;
            btnSave.Text = "Save";

            if(isNew) {
                dgvRaces.ClearSelection();
                ClearEditor();
            }
            else {
                for(int i = 0; i < dgvRaces.Rows.Count; i++) {
                    if(dgvRaces.Rows[i].Cells["Race"].Value?.ToString() == t.Name &&
                       dgvRaces.Rows[i].Cells["Date"].Value?.ToString() == t.RaceDate.ToString("MM/dd/yyyy")) {
                        dgvRaces.ClearSelection();
                        dgvRaces.Rows[i].Selected = true;
                        LoadSelected(i);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Loads the selected race row into the editor controls.
        /// </summary>
        /// <param name="rowIndex">Optional zero-based row index to load.</param>
        private void LoadSelected(int rowIndex = -1) {
            isInitializing = true;
            try {
                var row = rowIndex >= 0 && rowIndex < dgvRaces.Rows.Count ? dgvRaces.Rows[rowIndex] : dgvRaces.CurrentRow;

                if(row == null)
                    return;

                var m = dataStore.TargetRaces.FirstOrDefault(r =>
                    r.Name == row.Cells["Race"].Value?.ToString() &&
                    r.RaceDate.ToString("MM/dd/yyyy") == row.Cells["Date"].Value?.ToString());

                if(m == null)
                    return;

                editingRace = m;
                txtRaceName.Text = m.Name;
                var locParts = (m.Location ?? "").Split(',').Select(s => s.Trim()).ToArray();
                txtCity.Text = locParts.Length > 0 ? locParts[0] : "";
                cmbState.Text = locParts.Length > 2 ? locParts[1] : "AZ";
                txtZip.Text = locParts.Length > 3 && !string.IsNullOrWhiteSpace(locParts[2]) ? locParts[2] : GetDefaultZip(txtCity.Text, cmbState.Text);
                cmbCountry.Text = locParts.Length == 2 ? locParts[1] : (locParts.Length == 3 ? locParts[2] : (locParts.Length > 3 ? locParts[3] : "USA"));

                if(locParts.Length == 2)
                    cmbState.Text = "";

                UpdateCountryRegionMode();
                var fromParts = (m.FromAddress ?? "").Split(',').Select(s => s.Trim()).ToArray();
                txtFromAddress.Text = fromParts.Length > 0 ? fromParts[0] : "";
                txtFromCity.Text = fromParts.Length > 1 ? fromParts[1] : "";
                cmbFromState.Text = fromParts.Length > 2 ? fromParts[2] : "AZ";
                txtFromZip.Text = fromParts.Length > 3 ? fromParts[3] : string.Empty;
                txtDistFrom.Text = m.DistanceFromMiles > 0 ? $"{m.DistanceFromMiles * (isMetric ? MilesToKm : 1.0):F1}" : "";
                txtWebsite.Text = m.WebsiteUrl ?? string.Empty;
                RaceRegistrationHelper.ApplyRegistrationToggleState(chkRegistered, m.IsRegistered);

                if(!m.IsRegistered)
                    chkRegistered.ForeColor = palette.TextFg;

                cmbEvent.SelectedItem = cmbEvent.Items.Contains(m.Sport) ? m.Sport : "Run";
                RebuildDistanceBoxes();

                dtpRaceDate.Value = m.RaceDate;
                double f = isMetric ? MilesToKm : 1.0;
                double duoRun1 = m.Run2Miles > 0 ? m.RunMiles : (m.RunMiles > 0 ? m.RunMiles / 2.0 : 0);
                double duoRun2 = m.Run2Miles > 0 ? m.RunMiles : (m.RunMiles > 0 ? m.RunMiles / 2.0 : 0);
                double rawSwimMi = m.Sport == "Swim" ? m.DistanceMiles : m.SwimMiles;

                txtDist1.Text = m.Sport is "Triathlon" or "Aquathlon" or "Swim"
                    ? (rawSwimMi > 0 ? $"{RaceRegistrationHelper.GetSwimDisplayValue(rawSwimMi, isMetric):F0}" : string.Empty)
                    : (m.Sport == "Duathlon"
                        ? (duoRun1 > 0 ? $"{duoRun1 * f:F2}" : string.Empty)
                        : (m.DistanceMiles > 0 ? $"{m.DistanceMiles * f:F2}" : string.Empty));
                txtDist2.Text = m.Sport is "Triathlon" or "Duathlon"
                    ? (m.BikeMiles > 0 ? $"{m.BikeMiles * f:F2}" : string.Empty)
                    : (m.Sport == "Aquathlon" && m.RunMiles > 0 ? $"{m.RunMiles * f:F2}" : string.Empty);
                txtDist3.Text = m.Sport == "Triathlon"
                    ? (m.RunMiles > 0 ? $"{m.RunMiles * f:F2}" : string.Empty)
                    : (m.Sport == "Duathlon" && duoRun2 > 0 ? $"{duoRun2 * f:F2}" : string.Empty);

                bool isFixed = !string.IsNullOrEmpty(m.FixedTimeDiscipline);
                chkFixedTime.Checked = isFixed;
                ToggleFixedTime();
                TimeSpan g = TimeSpan.FromSeconds(Math.Max(0, m.GoalDurationSeconds));
                numFixedHrs.Value = isFixed ? Math.Clamp((int)g.TotalHours, 0, 200) : 0;
                numHrs.Value = isFixed ? 0 : Math.Clamp((int)g.TotalHours, 0, 200);
                numMins.Value = isFixed ? 0 : g.Minutes;
                numSecs.Value = isFixed ? 0 : g.Seconds;
                hasUnsavedChanges = false;
                RaceRegistrationHelper.SyncEditorActionButtons(btnAdd, btnUpd, btnRem, true, true, false);
            }
            finally {
                isInitializing = false;
            }
        }

        /// <summary>
        /// Removes the selected race after user confirmation.
        /// </summary>
        /// <param name="s">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void RemoveSelected(object? s, EventArgs e) {
            if(editingRace != null && MessageBox.Show(this, $"Remove '{editingRace.Name}'?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                dataStore.TargetRaces.Remove(editingRace);
                WorkoutHelper.Save(dataStore);
                RefreshGrid();
                dgvRaces.ClearSelection();
                hasUnsavedChanges = false;
                ClearEditor();
            }
        }

        /// <summary>
        /// Clears all editor inputs back to default blank values.
        /// </summary>
        private void ClearEditor() {
            isInitializing = true;
            editingRace = null;
            txtRaceName.Clear();
            txtCity.Clear();
            txtZip.Clear();

            foreach(var item in cmbState.Items)
                cmbFromState.Items.Add(item);

            cmbCountry.Items.AddRange(new object[] { "USA", "Canada", "Greece", "United Kingdom", "France", "Germany", "Italy", "Spain", "Switzerland", "Austria", "Netherlands", "Ireland", "Portugal", "Norway", "Sweden", "Australia", "New Zealand", "Japan", "Mexico" });
            cmbCountry.Text = "USA";
            cmbCountry.TextChanged += (_, _) => UpdateCountryRegionMode();
            cmbState.Text = "AZ";
            cmbFromState.Text = "AZ";
            txtCity.Leave += (_, _) => { if(string.IsNullOrWhiteSpace(txtZip.Text)) txtZip.Text = GetDefaultZip(txtCity.Text, cmbState.Text); };
            cmbCountry.Text = "USA";
            UpdateCountryRegionMode();
            txtFromAddress.Clear();
            txtFromCity.Clear();
            txtFromZip.Clear();
            cmbFromState.Text = "AZ";
            txtDistFrom.Clear();
            txtWebsite.Clear();
            RaceRegistrationHelper.ApplyRegistrationToggleState(chkRegistered, false);
            chkRegistered.ForeColor = palette.TextFg;
            cmbEvent.SelectedIndex = 0;
            txtDist1.Clear();
            txtDist2.Clear();
            txtDist3.Clear();
            chkFixedTime.Checked = false;
            ToggleFixedTime();
            numFixedHrs.Value = numHrs.Value = numMins.Value = numSecs.Value = 0;
            RebuildDistanceBoxes();
            dtpRaceDate.Value = DateTime.Today;
            dgvRaces.ClearSelection();
            RaceRegistrationHelper.SyncEditorActionButtons(btnAdd, btnUpd, btnRem, false, false, false);
            isInitializing = false;
        }

        /// <summary>
        /// Refreshes the saved races grid sorted nearest first, hiding past races unless checked.
        /// </summary>
        private void RefreshGrid() {
            var filtered = dataStore.TargetRaces
                .Where(r => chkShowPast.Checked || r.RaceDate.Date >= DateTime.Today);
            var sorted = RaceRegistrationHelper.SortRaceEntries(filtered, sortColumn, sortAscending);

            dgvRaces.Visible = true;
            dgvRaces.AutoGenerateColumns = true;
            dgvRaces.DataSource = null;
            dgvRaces.DataSource = sorted
                .Select(r => new {
                    Race = r.Name,
                    Event = string.IsNullOrEmpty(r.FixedTimeDiscipline) ? r.Sport : $"{r.Sport} (Fixed Time)",
                    Date = r.RaceDate.ToString("MM/dd/yyyy"),
                    Distance = RaceRegistrationHelper.FormatRaceGridDistance(r, isMetric),
                    Location = string.IsNullOrWhiteSpace(r.Location) ? "--" : r.Location,
                    Status = r.IsRegistered ? "✓ Registered" : "Planned",
                    Website = string.IsNullOrWhiteSpace(r.WebsiteUrl) ? "--" : r.WebsiteUrl
                })
                .ToList();
        }

        /// <summary>
        /// Adapts the State/Province dropdowns and labels based on the selected <see cref="cmbCountry"/>
        /// (hiding State for European and international countries that do not use states).
        /// </summary>
        private void UpdateCountryRegionMode() {
            string country = cmbCountry.Text.Trim();
            bool isUs = string.IsNullOrWhiteSpace(country) || country.Equals("USA", StringComparison.OrdinalIgnoreCase) || country.Equals("United States", StringComparison.OrdinalIgnoreCase);
            bool isCa = country.Equals("Canada", StringComparison.OrdinalIgnoreCase);
            bool isAu = country.Equals("Australia", StringComparison.OrdinalIgnoreCase);
            bool hasSubdivision = isUs || isCa || isAu;

            lblRaceState.Visible = cmbState.Visible = hasSubdivision;
            lblFromState.Visible = cmbFromState.Visible = hasSubdivision;

            if(!hasSubdivision) {
                cmbState.Text = string.Empty;
                cmbFromState.Text = string.Empty;
                return;
            }

            string targetLabel = isCa ? "Province:" : "State:";
            lblRaceState.Text = targetLabel;
            lblFromState.Text = targetLabel;

            string[] items = isCa
                ? new[] { "", "AB", "BC", "MB", "NB", "NL", "NS", "NT", "NU", "ON", "PE", "QC", "SK", "YT" }
                : isAu
                    ? new[] { "", "ACT", "NSW", "NT", "QLD", "SA", "TAS", "VIC", "WA" }
                    : new[] { "", "AL", "AK", "AZ", "AR", "CA", "CO", "CT", "DE", "DC", "FL", "GA", "HI", "ID", "IL", "IN", "IA", "KS", "KY", "LA", "ME", "MD", "MA", "MI", "MN", "MS", "MO", "MT", "NE", "NV", "NH", "NJ", "NM", "NY", "NC", "ND", "OH", "OK", "OR", "PA", "RI", "SC", "SD", "TN", "TX", "UT", "VT", "VA", "WA", "WV", "WI", "WY" };

            if(cmbState.Items.Count != items.Length || (items.Length > 1 && cmbState.Items[1]?.ToString() != items[1])) {
                string prevRace = cmbState.Text;
                string prevFrom = cmbFromState.Text;
                cmbState.Items.Clear();
                cmbFromState.Items.Clear();
                cmbState.Items.AddRange(items);
                cmbFromState.Items.AddRange(items);
                cmbState.Text = items.Contains(prevRace) ? prevRace : (isUs ? "AZ" : items[1]);
                cmbFromState.Text = items.Contains(prevFrom) ? prevFrom : (isUs ? "AZ" : items[1]);
            }
        }

        /// <summary>
        /// Builds the formatted destination query from <see cref="txtCity"/>, optional <see cref="cmbState"/>, and <see cref="cmbCountry"/>.
        /// </summary>
        /// <returns>A comma-separated location string, or empty if no fields are filled.</returns>
        private string BuildDestinationQuery() {
            string statePart = cmbState.Visible ? cmbState.Text.Trim() : string.Empty;
            return string.Join(", ", new[] { txtCity.Text.Trim(), statePart, txtZip.Text.Trim(), cmbCountry.Text.Trim() }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        /// <summary>
        /// Builds the starting location string from <see cref="txtFromAddress"/>, <see cref="txtFromCity"/>, optional <see cref="cmbFromState"/>, and <see cref="cmbCountry"/>.
        /// </summary>
        /// <returns>A formatted starting address string, or empty if starting city is missing.</returns>
        private string BuildOriginQuery() {
            string street = txtFromAddress.Text.Trim();
            string city = txtFromCity.Text.Trim();
            string state = cmbFromState.Visible ? cmbFromState.Text.Trim() : string.Empty;
            string country = cmbCountry.Text.Trim();

            if(string.IsNullOrWhiteSpace(city) && !street.Contains(','))
                return string.Empty;

            return string.Join(", ", new[] { street, city, state, txtFromZip.Text.Trim(), country }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        private void ShowRouteMap() {
            string to = BuildDestinationQuery();
            string from = BuildOriginQuery();

            if(string.IsNullOrWhiteSpace(to)) {
                MessageBox.Show(this, "Enter at least a Race City and State first.", "Missing Location", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var mapsUb = string.IsNullOrWhiteSpace(from)
                ? new UriBuilder("https", "google.com", 443, "maps/search/") { Query = $"api=1&query={Uri.EscapeDataString(to)}" }
                : new UriBuilder("https", "google.com", 443, "maps/dir/") { Query = $"api=1&origin={Uri.EscapeDataString(from)}&destination={Uri.EscapeDataString(to)}&travelmode=driving" };

            Uri targetUri = mapsUb.Uri;
            var w = new Form { Text = $"Google Maps Route — {to}", Size = new Size(Math.Max(1480, (int)(Screen.FromControl(this).WorkingArea.Width * 0.92)), Math.Max(940, (int)(Screen.FromControl(this).WorkingArea.Height * 0.92))), StartPosition = FormStartPosition.CenterScreen, BackColor = palette.FormBg, Icon = Icon };
            var topBar = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = palette.HeaderBg };
            topBar.Controls.Add(new Label { Text = string.IsNullOrWhiteSpace(from) ? $"Destination: {to}" : $"Route: {from}  →  {to}", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), AutoSize = true, Location = new Point(14, 11) });
            var btnBrowser = new Button { Text = "Open in Browser", Width = 135, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = palette.PrimaryAccent, ForeColor = Color.White, Dock = DockStyle.Right, Cursor = Cursors.Hand };
            btnBrowser.FlatAppearance.BorderSize = 0;
            btnBrowser.Click += (_, _) => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(targetUri.AbsoluteUri) { UseShellExecute = true });
            topBar.Controls.Add(btnBrowser);

            var webView = new Microsoft.Web.WebView2.WinForms.WebView2 { Dock = DockStyle.Fill, Source = targetUri };
            w.Controls.Add(webView);
            w.Controls.Add(topBar);
            w.Show(this);
        }

        /// <summary>
        /// Applies consistent theme styling to a dialog button.
        /// </summary>
        /// <param name="b">The button to style.</param>
        /// <param name="t">The button display text.</param>
        /// <param name="w">The button width in pixels.</param>
        private void StyleBtn(Button b, string t, int w) {
            b.Text = t;
            b.Width = w;
            b.Height = 28;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = palette.SecondaryAccent;
            b.ForeColor = Color.White;
        }

        /// <summary>
        /// Geocodes the starting and destination addresses via Nominatim and calculates
        /// driving distance via OSRM, populating the numeric distance field.
        /// </summary>
        /// <returns>A task representing the asynchronous distance calculation.</returns>
        private async System.Threading.Tasks.Task CalcTravelAsync() {
            string origin = BuildOriginQuery();
            string dest = BuildDestinationQuery();

            if(string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(dest)) {
                System.Windows.Forms.MessageBox.Show(this, "Enter both starting city/zip and race city/zip to calculate distance.", "Calculate Distance",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                return;
            }

            string prevText = txtDistFrom.Text;
            btnCalcDist.Enabled = false;
            txtDistFrom.Text = "...";

            try {
                using var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("SpartanMetrics/1.5.1");

                var fromUri = new System.UriBuilder("https", "nominatim.openstreetmap.org") {
                    Path = "search",
                    Query = "format=json&limit=1&q=" + System.Uri.EscapeDataString(origin)
                }.Uri;

                var toUri = new System.UriBuilder("https", "nominatim.openstreetmap.org") {
                    Path = "search",
                    Query = "format=json&limit=1&q=" + System.Uri.EscapeDataString(dest)
                }.Uri;

                string fromJson = await client.GetStringAsync(fromUri);
                string toJson = await client.GetStringAsync(toUri);

                using var fromDoc = System.Text.Json.JsonDocument.Parse(fromJson);
                using var toDoc = System.Text.Json.JsonDocument.Parse(toJson);

                if(fromDoc.RootElement.GetArrayLength() == 0 || toDoc.RootElement.GetArrayLength() == 0) {
                    txtDistFrom.Text = prevText;
                    System.Windows.Forms.MessageBox.Show(this, "Could not geocode one or both locations.", "Calculate Distance",
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }

                string fromLon = fromDoc.RootElement[0].GetProperty("lon").GetString() ?? "";
                string fromLat = fromDoc.RootElement[0].GetProperty("lat").GetString() ?? "";
                string toLon = toDoc.RootElement[0].GetProperty("lon").GetString() ?? "";
                string toLat = toDoc.RootElement[0].GetProperty("lat").GetString() ?? "";

                var osrmUri = new System.UriBuilder("https", "router.project-osrm.org") {
                    Path = $"route/v1/driving/{fromLon},{fromLat};{toLon},{toLat}",
                    Query = "overview=false"
                }.Uri;

                string osrmJson = await client.GetStringAsync(osrmUri);

                using var osrmDoc = System.Text.Json.JsonDocument.Parse(osrmJson);
                var routes = osrmDoc.RootElement.GetProperty("routes");

                if(routes.GetArrayLength() == 0) {
                    txtDistFrom.Text = prevText;
                    System.Windows.Forms.MessageBox.Show(this, "No driving route found between locations.", "Calculate Distance",
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }

                double meters = routes[0].GetProperty("distance").GetDouble();
                double miles = meters / 1609.344;
                double displayDist = isMetric ? miles * MilesToKm : miles;
                txtDistFrom.Text = $"{displayDist:F1}";
            }
            catch(System.Exception ex) {
                txtDistFrom.Text = prevText;
                System.Windows.Forms.MessageBox.Show(this, $"Route lookup error: {ex.Message}", "Calculate Distance",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
            finally {
                btnCalcDist.Enabled = true;
            }
        }

        /// <summary>
        /// Returns a default postal/zip code for common race and starting cities when none is stored.
        /// </summary>
        /// <param name="city">The city name.</param>
        /// <param name="state">The two-letter state abbreviation.</param>
        /// <returns>A default 5-digit US zip code, or empty string if unknown.</returns>
        private static string GetDefaultZip(string city, string state) {
            if(string.IsNullOrWhiteSpace(city))
                return string.Empty;

            string key = $"{city.Trim().ToLowerInvariant()}|{state.Trim().ToUpperInvariant()}";
            return key switch {
                "phoenix|AZ" or "phoenix|" => "85001",
                "peoria|AZ" or "peoria|" => "85345",
                "mesa|AZ" or "mesa|" => "85201",
                "scottsdale|AZ" or "scottsdale|" => "85251",
                "tempe|AZ" or "tempe|" => "85281",
                "chandler|AZ" or "chandler|" => "85224",
                "gilbert|AZ" or "gilbert|" => "85233",
                "glendale|AZ" or "glendale|" => "85301",
                "surprise|AZ" or "surprise|" => "85374",
                "tucson|AZ" or "tucson|" => "85701",
                "oro valley|AZ" or "oro valley|" => "85737",
                "flagstaff|AZ" or "flagstaff|" => "86001",
                "sedona|AZ" or "sedona|" => "86336",
                "prescott|AZ" or "prescott|" => "86301",
                "yuma|AZ" or "yuma|" => "85364",
                "oceanside|CA" or "oceanside|" => "92054",
                "san diego|CA" or "san diego|" => "92101",
                "los angeles|CA" or "los angeles|" => "90001",
                "boston|MA" or "boston|" => "02116",
                "chicago|IL" or "chicago|" => "60601",
                "new york|NY" or "new york|" => "10001",
                _ => string.Empty
            };
        }
    }
}
