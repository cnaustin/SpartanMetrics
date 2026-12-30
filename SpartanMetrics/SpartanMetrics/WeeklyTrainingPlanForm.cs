// ============================================================================
// File:        WeeklyTrainingPlanForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Modal 7-day (Monday-Sunday) calendar board for planning weekly
//              endurance workouts, supporting drag-and-drop moving across days
//              with hover highlighting, Ctrl+C / Ctrl+V and context menu copy/
//              paste with live clipboard badge, Delete-key removal, flicker-free
//              selection updates, auto-matching completed activities, and units.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-22   Christina Austin  Initial 7-day weekly training board.
// 2026-12-23   Christina Austin  Added drag-and-drop moving, Ctrl+C/V copy-paste,
//                                Delete removal, live clipboard badge, drag-over
//                                highlight, and flicker-free selection.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Interactive 7-day Monday�Sunday training board allowing athletes to schedule multiple workouts
    /// per day, drag-and-drop cards across days, copy/paste sessions, delete selected cards, and compare compliance.
    /// </summary>
    internal sealed class WeeklyTrainingPlanForm : Form {
        private readonly List<PlannedWorkoutEntry> planEntries;
        private readonly WorkoutList allWorkouts;
        private readonly ThemePalette palette;
        private readonly bool isMetric;
        private readonly Dictionary<string, Bitmap> sportIconCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly ToolTip cardToolTip = new() { AutoPopDelay = 12000, InitialDelay = 350, ReshowDelay = 150 };
        private readonly System.Drawing.Font cardHeaderFont = new("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
        private readonly System.Drawing.Font cardBodyFont = new("Segoe UI", 8f, FontStyle.Regular);

        private DateTime currentWeekMonday;
        private PlannedWorkoutEntry? selectedEntry;
        private PlannedWorkoutEntry? rangeAnchorEntry;
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        /// <summary>
        /// Executes the <c>OnHandleCreated</c> operation.
        /// </summary>
        /// <param name="e">The e parameter.</param>
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            int d = palette.UseDarkTitleBar ? 1 : 0;
            DwmSetWindowAttribute(Handle, 20, ref d, 4);
        }
        private readonly HashSet<string> selectedEntryIds = new(StringComparer.OrdinalIgnoreCase);
        private PlannedWorkoutEntry? copiedEntry;
        private DayOfWeek activeTargetDay = DayOfWeek.Monday;
        private Point dragStartPoint = Point.Empty;
        private PlannedWorkoutEntry? dragCandidateEntry;
        private bool isInitializing;
        private bool hasUnsavedChanges;

        private readonly Label lblWeekRange = new() { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Bold), Padding = new Padding(8, 5, 8, 0) };
        private readonly Label lblWeekSummary = new() { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold), Padding = new Padding(4, 4, 4, 4) };

        private readonly Label lblClipboardStatus = new() {
            AutoSize = true,
            Font = new System.Drawing.Font("Segoe UI", 8.75f, System.Drawing.FontStyle.Bold),
            Padding = new Padding(10, 6, 4, 0),
            Text = "Clipboard: Empty"
        };

        private readonly TableLayoutPanel boardGrid = new();
        private readonly FlowLayoutPanel[] dayColumns = new FlowLayoutPanel[7];
        private readonly Label[] dayHeaders = new Label[7];

        private readonly ComboBox cmbDayOfWeek = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
        private readonly ComboBox cmbSport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
        private readonly ComboBox cmbWorkoutType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };

        private readonly TextBox txtFocus = new() {
            Width = 220,
            Height = 52,
            Multiline = true,
            AcceptsReturn = true,
            ScrollBars = ScrollBars.Vertical,
            WordWrap = true
        };

        private readonly Label lblPlanDist = new() { Text = "Plan (mi):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) };
        private readonly NumericUpDown numPlanDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 80 };
        private readonly NumericUpDown numPlanHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 46 };
        private readonly NumericUpDown numPlanMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly NumericUpDown numPlanSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };

        private readonly Label lblDoneDist = new() { Text = "Done (mi):", AutoSize = true, Padding = new Padding(0, 6, 3, 0) };
        private readonly NumericUpDown numDoneDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 80 };
        private readonly NumericUpDown numDoneHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 46 };
        private readonly NumericUpDown numDoneMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly NumericUpDown numDoneSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };

        private readonly Button btnAddSession = new();
        private readonly Button btnUpdateSession = new();
        private readonly Button btnClearEditor = new();
        private readonly Button btnRemoveSession = new();
        private readonly Button btnSave = new();
        private readonly Button btnClose = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="WeeklyTrainingPlanForm"/> dialog.
        /// </summary>
        public WeeklyTrainingPlanForm(
            WorkoutList workouts,
            ThemePalette activePalette,
            DateTime anchorDate,
            bool useMetricUnits) {
            planEntries = WeeklyPlanManager.Load();
            allWorkouts = workouts;
            palette = activePalette;
            isMetric = useMetricUnits;

            int diff = (7 + (anchorDate.Date.DayOfWeek - DayOfWeek.Monday)) % 7;
            currentWeekMonday = anchorDate.Date.AddDays(-diff);

            Text = "Weekly Training Plan";
            using(Bitmap bmp = new Bitmap(32, 32))
            using(Graphics g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using SolidBrush body = new SolidBrush(Color.FromArgb(46, 125, 210));
                using SolidBrush header = new SolidBrush(Color.FromArgb(24, 78, 148));
                using SolidBrush cell = new SolidBrush(Color.FromArgb(225, 240, 255));
                g.FillRectangle(body, 3, 5, 26, 23);
                g.FillRectangle(header, 3, 5, 26, 7);
                g.FillRectangle(cell, 6, 15, 20, 10);
                Icon = Icon.FromHandle(bmp.GetHicon());
            }
            Size = new Size(1380, 860);
            MinimumSize = new Size(1240, 760);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            KeyPreview = true;
            DoubleBuffered = true;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            BuildLayout();
            UpdateClipboardBadge();
            WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
            RefreshBoard();
            ClearEditor(DayOfWeek.Monday);
            ClearDirty();
        }

        /// <summary>
        /// Enables composited painting on child controls to prevent flicker during selection changes.
        /// </summary>
        protected override CreateParams CreateParams {
            get {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        /// <summary>
        /// Handles Ctrl+C (copy selected card), Ctrl+V (paste to active day), and Delete (remove selected card).
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if(ActiveControl is not TextBoxBase && ActiveControl is not NumericUpDown) {
                if(keyData == (Keys.Control | Keys.C) && selectedEntry != null) {
                    copiedEntry = selectedEntry;
                    UpdateClipboardBadge();
                    return true;
                }

                if(keyData == (Keys.Control | Keys.V) && copiedEntry != null) {
                    int offset = (7 + (activeTargetDay - DayOfWeek.Monday)) % 7;
                    var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, currentWeekMonday.AddDays(offset));
                    planEntries.Add(pasted);
                    WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                    LoadEntryIntoEditor(pasted, deferRefresh: true);
                    MarkDirty();
                    return true;
                }

                if(keyData == Keys.Delete && (selectedEntry != null || selectedEntryIds.Count > 0)) {
                    RemoveSelectedSession();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Ensures Ctrl+C, Ctrl+V, and Delete fire reliably whenever the user is not typing in the Focus text box.
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e) {
            if(ActiveControl is not TextBoxBase) {
                if(e.Control && e.KeyCode == Keys.C && selectedEntry != null) {
                    copiedEntry = selectedEntry;
                    UpdateClipboardBadge();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if(e.Control && e.KeyCode == Keys.V && copiedEntry != null) {
                    int offset = (7 + (activeTargetDay - DayOfWeek.Monday)) % 7;
                    var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, currentWeekMonday.AddDays(offset));
                    planEntries.Add(pasted);
                    WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                    LoadEntryIntoEditor(pasted, deferRefresh: true);
                    MarkDirty();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if(e.KeyCode == Keys.Delete && (selectedEntry != null || selectedEntryIds.Count > 0) && ActiveControl is not NumericUpDown) {
                    RemoveSelectedSession();
                    e.Handled = true;
                    return;
                }
            }

            base.OnKeyDown(e);
        }

        /// <summary>
        /// Builds the top week-navigation toolbar, compliance summary strip, 7-column Mon�Sun calendar board
        /// with drag-and-drop targets and Paste context menus, inline Planned/Completed session editor, and Save/Close bar.
        /// </summary>
        private void BuildLayout() {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            var navBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnPrevWeek = new Button { Text = "< Prev Week" };
            StyleActionButton(btnPrevWeek, 96);
            btnPrevWeek.Click += (s, e) => NavigateWeek(-7);
            var btnNextWeek = new Button { Text = "Next Week >" };
            StyleActionButton(btnNextWeek, 96);
            btnNextWeek.Click += (s, e) => NavigateWeek(7);
            var btnThisWeek = new Button { Text = "This Week" };
            StyleActionButton(btnThisWeek, 88);
            btnThisWeek.Click += (s, e) => {
                int diff = (7 + (DateTime.Today.DayOfWeek - DayOfWeek.Monday)) % 7;
                currentWeekMonday = DateTime.Today.AddDays(-diff);
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                RefreshBoard();
            };
            var btnCopyPrev = new Button { Text = "Copy Previous Week" };
            StyleActionButton(btnCopyPrev, 142);
            btnCopyPrev.Click += (s, e) => {
                int copied = WeeklyPlanManager.CopyPreviousWeek(planEntries, currentWeekMonday);

                if(copied == 0) {
                    MessageBox.Show(this, "No scheduled workouts were found in the previous week.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                RefreshBoard();
                MarkDirty();
            };
            var btnAutoMatch = new Button { Text = "Auto-Match Completed" };
            StyleActionButton(btnAutoMatch, 152);
            btnAutoMatch.Click += (s, e) => {
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: true);
                RefreshBoard();
                MarkDirty();
            };
            navBar.Controls.AddRange(new Control[] {
                    btnPrevWeek, lblWeekRange, btnNextWeek,
                    new Label { Text = " ", Width = 10 },
                    btnThisWeek, btnCopyPrev, btnAutoMatch, lblClipboardStatus
            });
            var summaryPanel = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(8, 2, 8, 2) };
            summaryPanel.Controls.Add(lblWeekSummary);
            boardGrid.Dock = DockStyle.Fill;
            boardGrid.ColumnCount = 7;
            boardGrid.RowCount = 2;
            boardGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            boardGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            boardGrid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            boardGrid.BackColor = palette.FormBg;
            Color dropHighlightColor = ControlPaint.Light(palette.PrimaryAccent, 0.80f);

            for(int d = 0; d < 7; d++) {
                boardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f));
                int capturedDay = d;
                var hdr = new Label {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font("Segoe UI", 9.25f, System.Drawing.FontStyle.Bold),
                    BackColor = palette.HeaderBg,
                    ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.FromArgb(24, 24, 24) : Color.White,
                    AllowDrop = true
                };
                dayHeaders[d] = hdr;
                boardGrid.Controls.Add(hdr, d, 0);
                var colFlow = new FlowLayoutPanel {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    BackColor = palette.CardBg,
                    Padding = new Padding(4),
                    AllowDrop = true
                };
                colFlow.SizeChanged += (s, e) => ResizeCardsInColumn(capturedDay);
                colFlow.MouseDown += (s, e) => {
                    activeTargetDay = currentWeekMonday.AddDays(capturedDay).DayOfWeek;

                    if(e.Button == MouseButtons.Left) {
                        ClearEditor(activeTargetDay);
                        UpdateCardSelectionHighlight();
                    }
                };
                DragEventHandler onDragEnter = (s, e) => {
                    if(e.Data != null && e.Data.GetDataPresent(typeof(PlannedWorkoutEntry))) {
                        e.Effect = DragDropEffects.Move;
                        colFlow.BackColor = dropHighlightColor;
                    }

                    e.Effect = DragDropEffects.None;
                };
                EventHandler onDragLeave = (s, e) => {
                    colFlow.BackColor = palette.CardBg;
                };
                DragEventHandler onDragDrop = (s, e) => {
                    colFlow.BackColor = palette.CardBg;

                    if(e.Data?.GetData(typeof(PlannedWorkoutEntry)) is PlannedWorkoutEntry dropped) {
                        DateTime targetDate = currentWeekMonday.AddDays(capturedDay);
                        Point dropPt = colFlow.PointToClient(new Point(e.X, e.Y));

                        // Determine exact slot (0 = top, middle, or bottom) based on drop Y coordinate
                        int insertIdx = 0;

                        foreach(Control c in colFlow.Controls) {
                            if(c is Panel existingCard && existingCard.Tag is PlannedWorkoutEntry existingEntry) {
                                if(existingEntry.Id == dropped.Id)
                                    continue;
                                int cardMidY = existingCard.Top + (existingCard.Height / 2);

                                if(dropPt.Y > cardMidY)
                                    insertIdx++;
                            }
                        }

                        bool dateChanged = dropped.Date.Date != targetDate.Date;
                        WeeklyPlanManager.MoveEntryToDateAtIndex(planEntries, dropped, targetDate, insertIdx);
                        activeTargetDay = targetDate.DayOfWeek;

                        if(dateChanged && !dropped.IsManualCompletionOverride) {
                            dropped.CompletedDistanceMiles = 0;
                            dropped.CompletedDurationSeconds = 0;
                            dropped.Status = "Planned";
                            WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                        }

                        LoadEntryIntoEditor(dropped, deferRefresh: true);
                        MarkDirty();
                    }
                };
                colFlow.DragEnter += onDragEnter;
                colFlow.DragLeave += onDragLeave;
                colFlow.DragDrop += onDragDrop;
                hdr.DragEnter += onDragEnter;
                hdr.DragLeave += onDragLeave;
                hdr.DragDrop += onDragDrop;
                var colMenu = new ContextMenuStrip();
                var copySelectedDayItem = new ToolStripMenuItem("Copy Selected Workout (Ctrl+C)");
                copySelectedDayItem.Click += (s, e) => {
                    if(selectedEntry != null) {
                        copiedEntry = selectedEntry;
                        UpdateClipboardBadge();
                    }
                };
                var pasteItem = new ToolStripMenuItem("Paste Workout Here (Ctrl+V)");
                pasteItem.Click += (s, e) => {
                    if(copiedEntry == null)
                        return;
                    var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, currentWeekMonday.AddDays(capturedDay));
                    planEntries.Add(pasted);
                    WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
                    LoadEntryIntoEditor(pasted, deferRefresh: true);
                    MarkDirty();
                };
                colMenu.Opening += (s, e) => {
                    activeTargetDay = currentWeekMonday.AddDays(capturedDay).DayOfWeek;
                    copySelectedDayItem.Enabled = selectedEntry != null;
                    pasteItem.Enabled = copiedEntry != null;
                };
                colMenu.Items.Add(copySelectedDayItem);
                colMenu.Items.Add(pasteItem);
                colFlow.ContextMenuStrip = colMenu;
                dayColumns[d] = colFlow;
                boardGrid.Controls.Add(colFlow, d, 1);
            }

            var grpEditor = new GroupBox {
                Text = "Session Editor (Click card to select, Drag to move days, Ctrl+C / Ctrl+V to copy-paste, Delete key to remove)",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(10, 6, 10, 6)
            };
            cmbDayOfWeek.Items.Clear();
            cmbDayOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            cmbWorkoutType.Items.Clear();
            cmbWorkoutType.Items.AddRange(new object[] { "Easy", "Aerobic", "Anaerobic", "VO2 Max", "Tempo", "Threshold", "Sprints", "Strides", "Long", "Back-to-back Long" });
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Planned", "Completed", "Partial", "Missed" });
            cmbSport.Items.Clear();
            cmbSport.Items.AddRange(new object[] {
                    "Run", "Bike", "Swim", "Triathlon", "Trail/Ultra", "Strength", "Walk/Hike", "Mountain Bike", "Rest/Mobility"
            });
            cmbSport.DrawMode = DrawMode.OwnerDrawFixed;
            cmbSport.ItemHeight = 20;
            cmbSport.DrawItem += CmbSport_DrawItem;
            cmbSport.SelectedIndexChanged += (s, e) => UpdateEditorUnitLabels();
            cmbDayOfWeek.SelectedIndex = 0;
            cmbWorkoutType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbSport.SelectedIndex = 0;
            var editorRows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            var editRow1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow1.Controls.AddRange(new Control[] {
                    new Label { Text = "Day:", AutoSize = true, Padding = new Padding(0, 6, 3, 0) }, cmbDayOfWeek,
                    new Label { Text = "Activity:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbSport,
                    new Label { Text = "Workout:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbWorkoutType,
                    new Label { Text = "Focus:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, txtFocus,
                    lblPlanDist, numPlanDist,
                    new Label { Text = "Plan Time (H:M:S):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, numPlanHours, numPlanMins, numPlanSecs
            });
            btnAddSession.Text = "Add Session";
            StyleActionButton(btnAddSession, 96);
            btnAddSession.Click += (s, e) => AddNewSession();
            btnUpdateSession.Text = "Update Selected";
            StyleActionButton(btnUpdateSession, 114);
            btnUpdateSession.Enabled = false;
            btnUpdateSession.Click += (s, e) => UpdateSelectedSession();
            btnClearEditor.Text = "Clear";
            StyleActionButton(btnClearEditor, 62);
            btnClearEditor.Click += (s, e) => { ClearEditor(DayOfWeek.Monday); UpdateCardSelectionHighlight(); };
            btnRemoveSession.Text = "Remove Selected";
            StyleActionButton(btnRemoveSession, 118);
            btnRemoveSession.Enabled = false;
            btnRemoveSession.Text = "Remove Selected";
            selectedEntryIds.Clear();
            btnRemoveSession.Click += (s, e) => RemoveSelectedSession();
            var editRow2 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow2.Controls.AddRange(new Control[] {
                    lblDoneDist, numDoneDist,
                    new Label { Text = "Done Time (H:M:S):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, numDoneHours, numDoneMins, numDoneSecs,
                    new Label { Text = "Status:", AutoSize = true, Padding = new Padding(8, 6, 3, 0) }, cmbStatus,
                    new Label { Text = " ", Width = 10 }, btnAddSession, btnUpdateSession, btnClearEditor, btnRemoveSession, CreateTrashBinTarget()
            });
            editorRows.Controls.Add(editRow1, 0, 0);
            editorRows.Controls.Add(editRow2, 0, 1);
            grpEditor.Controls.Add(editorRows);
            var bottomBar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };
            btnClose.Text = "Close";
            StyleActionButton(btnClose, 96);
            btnClose.Click += (s, e) => Close();
            btnSave.Text = "Save Plan";
            StyleActionButton(btnSave, 96);
            btnSave.Click += (s, e) => SavePlan();
            bottomBar.Controls.AddRange(new Control[] { btnClose, btnSave, FormHelpDialog.CreateHelpButton(this, palette, "Weekly Training Plan � Guide & Examples", "HOW TO USE THE WEEKLY TRAINING PLAN", "1. SCHEDULING & MOVING WORKOUTS\r\n� Click + Add under any day column to schedule a workout session for any supported sport.\r\n� Drag and drop any workout card to a different day column to reschedule it.\r\n� Saved Target Races automatically appear as crimson-and-gold RACE DAY banners on their race date.\r\n\r\n2. MULTI-SELECT, TRASH BIN & COPY/PASTE\r\n� Shift+Click selects a range of workouts; Ctrl+Click toggles individual workout cards.\r\n� Drag one or more selected cards into the Trash Bin icon (or press Delete / click Remove) to delete them at once.\r\n� Press Ctrl+C to copy a selected workout and Ctrl+V (or right-click) to paste it onto another day.\r\n\r\n3. EXAMPLES\r\n� Week Roll-Forward: Click Copy Previous Week on Monday morning, then adjust key session volume or drag recovery days as needed.\r\n� Auto-Matching Completed Workouts: Click Auto-Match Completed to link imported Garmin/Strava activities to your planned sessions.") });
            FormClosing += (s, e) => {
                if(!hasUnsavedChanges)
                    return;

                DialogResult prompt = MessageBox.Show(this, "You have unsaved changes to your Weekly Training Plan. Save before closing?", "Unsaved Training Plan Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if(prompt == DialogResult.Cancel)
                    e.Cancel = true;
                else if(prompt == DialogResult.Yes)
                    SavePlan();
            };
            root.Controls.Add(navBar, 0, 0);
            root.Controls.Add(summaryPanel, 0, 1);
            root.Controls.Add(boardGrid, 0, 2);
            root.Controls.Add(grpEditor, 0, 3);
            root.Controls.Add(bottomBar, 0, 4);
            Controls.Add(root);
            UpdateEditorUnitLabels();
        }

        /// <summary>
        /// Executes the CmbSport_DrawItem operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void CmbSport_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= cmbSport.Items.Count)
                return;

            e.DrawBackground();
            string sportText = cmbSport.Items[e.Index]?.ToString() ?? string.Empty;
            Bitmap icon = GetSportIcon(sportText);
            int iconY = e.Bounds.Top + (e.Bounds.Height - 16) / 2;
            e.Graphics.DrawImage(icon, new Rectangle(e.Bounds.Left + 4, iconY, 16, 16));
            Rectangle textBounds = new(e.Bounds.Left + 24, e.Bounds.Top, e.Bounds.Width - 26, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, sportText, e.Font ?? Font, textBounds, e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.DrawFocusRectangle();
        }

        /// <summary>
        /// Executes the NavigateWeek operation.
        /// </summary>
        /// <param name="dayOffset">The dayOffset parameter.</param>
        private void NavigateWeek(int dayOffset) {
            currentWeekMonday = currentWeekMonday.AddDays(dayOffset);
            WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);
            RefreshBoard();
            ClearEditor(DayOfWeek.Monday);
        }

        /// <summary>
        /// Updates workout card selection colors in-place without rebuilding all 7 day columns.
        /// </summary>
        private void UpdateCardSelectionHighlight() {
            for(int d = 0; d < 7; d++) {
                foreach(Control c in dayColumns[d].Controls) {
                    if(c is Panel card && card.Tag is PlannedWorkoutEntry item) {
                        bool isSelected = selectedEntryIds.Contains(item.Id) || (selectedEntry != null && selectedEntry.Id == item.Id);
                        Color statusColor = item.Status switch {
                            "Completed" => Color.FromArgb(46, 160, 67),
                            "Partial" => Color.FromArgb(219, 109, 40),
                            "Missed" => Color.FromArgb(218, 54, 51),
                            _ => palette.PrimaryAccent
                        };
                        card.BackColor = isSelected ? palette.SelectionBg : palette.FormBg;
                        Color textColor = isSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg;
                        Color headerColor = isSelected && palette.WhiteSelectionText ? Color.White : statusColor;

                        foreach(Control sub in card.Controls) {
                            if(sub is Label lbl)
                                lbl.ForeColor = lbl.Left >= 28 ? headerColor : textColor;
                        }
                    }
                }
            }
        }

        ///
        /// Safely disposes old card controls and rebuilds all 7 Monday�Sunday day columns and weekly totals.
        ///
        /// <summary>
        /// Builds a flashy crimson-and-gold gradient banner card with a custom GDI+ trophy and checkered flag emblem for a saved target race.
        /// </summary>
        private Panel CreateTargetRaceCard(TargetRaceEntry race, int width) {
            Color gold = Color.FromArgb(255, 215, 0), crimson = Color.FromArgb(165, 24, 38);
            var card = new Panel { Width = width, Height = 62, Margin = new Padding(0, 0, 0, 6), Padding = new Padding(4), BorderStyle = BorderStyle.FixedSingle };
            card.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(card.ClientRectangle, crimson, Color.FromArgb(217, 119, 6), 15f);
                e.Graphics.FillRectangle(grad, card.ClientRectangle);
                using var border = new Pen(gold, 1.8f);
                e.Graphics.DrawRectangle(border, 1, 1, card.Width - 3, card.Height - 3);
                using var cup = new SolidBrush(gold);
                using var cupPen = new Pen(gold, 1.6f);
                e.Graphics.FillPolygon(cup, new[] { new Point(12, 14), new Point(26, 14), new Point(23, 27), new Point(15, 27) });
                e.Graphics.DrawArc(cupPen, 9, 15, 5, 8, 90, 180);
                e.Graphics.DrawArc(cupPen, 24, 15, 5, 8, 270, 180);
                e.Graphics.FillRectangle(cup, 18, 27, 2, 6);
                e.Graphics.FillRectangle(cup, 13, 33, 12, 3);
                e.Graphics.DrawLine(Pens.White, 28, 12, 28, 36);

                for(int r = 0; r < 3; r++)
                    for(int c = 0; c < 4; c++) {
                        using var b = new SolidBrush((r + c) % 2 == 0 ? Color.White : Color.Black);

                        e.Graphics.FillRectangle(b, 29 + c * 3, 12 + r * 3, 3, 3);
                    }
            };
            double dist = isMetric ? race.DistanceMiles * WeeklyPlanManager.MilesToKm : race.DistanceMiles;
            string unit = isMetric ? "km" : "mi";
            string goal = race.GoalDurationSeconds > 0 ? $" � Goal {TimeSpan.FromSeconds(race.GoalDurationSeconds):hh\\:mm\\:ss}" : string.Empty;
            var lblTop = new Label { Text = $"RACE DAY: {(string.IsNullOrWhiteSpace(race.Name) ? "Target Race" : race.Name)}", Font = cardHeaderFont, ForeColor = gold, BackColor = Color.Transparent, Location = new Point(44, 7), Size = new Size(width - 50, 19), AutoEllipsis = true };
            var lblSub = new Label { Text = $"{dist:F1} {unit}{goal}", Font = cardBodyFont, ForeColor = Color.White, BackColor = Color.Transparent, Location = new Point(44, 30), Size = new Size(width - 50, 18), AutoEllipsis = true };
            cardToolTip.SetToolTip(card, $"{lblTop.Text}\n{lblSub.Text}");
            card.Controls.AddRange(new Control[] { lblTop, lblSub });
            return card;
        }

        /// <summary>
        /// Executes the <c>RefreshBoard</c> operation.
        /// </summary>
        private void RefreshBoard() {
            if(IsDisposed)
                return;

            DateTime weekSunday = currentWeekMonday.AddDays(6);
            lblWeekRange.Text = $"Week of {currentWeekMonday:MM/dd/yyyy} � {weekSunday:MM/dd/yyyy}";
            var targetRaces = WorkoutHelper.Load().TargetRaces;
            var weekEntries = planEntries
            .Where(p => p.Date.Date >= currentWeekMonday && p.Date.Date <= weekSunday)
            .ToList();

            for(int d = 0; d < 7; d++) {
                DateTime dayDate = currentWeekMonday.AddDays(d);
                dayHeaders[d].Text = $"{dayDate:ddd MM/dd}";
                FlowLayoutPanel col = dayColumns[d];
                col.SuspendLayout();

                while(col.Controls.Count > 0) {
                    Control old = col.Controls[0];
                    col.Controls.RemoveAt(0);
                    old.Dispose();
                }
                int cardWidth = Math.Max(140, col.ClientSize.Width - 14);

                foreach(TargetRaceEntry race in targetRaces.Where(r => r.RaceDate.Date == dayDate))
                    col.Controls.Add(CreateTargetRaceCard(race, cardWidth));

                foreach(PlannedWorkoutEntry item in weekEntries.Where(p => p.Date.Date == dayDate))
                    col.Controls.Add(CreateWorkoutCard(item, cardWidth));
                var btnDayAdd = new Button { Text = $"+ Add ({dayDate:ddd})", Width = cardWidth, Height = 26, Margin = new Padding(0, 4, 0, 2) };
                StyleActionButton(btnDayAdd, cardWidth);
                btnDayAdd.Height = 26;
                DayOfWeek targetDow = dayDate.DayOfWeek;
                btnDayAdd.Click += (s, e) => {
                    activeTargetDay = targetDow;
                    ClearEditor(targetDow);
                    UpdateCardSelectionHighlight();
                    txtFocus.Focus();
                };
                col.Controls.Add(btnDayAdd);
                col.ResumeLayout();
            }

            var activityParts = new List<string>();

            foreach(var grp in weekEntries.GroupBy(p => NormalizeActivityLabel(p.Sport))) {
                string activityName = grp.Key;
                double actPlanMiles = grp.Sum(p => p.PlannedDistanceMiles);
                double actDoneMiles = grp.Sum(p => p.CompletedDistanceMiles);
                double actPlanSec = grp.Sum(p => p.PlannedDurationSeconds);
                double actDoneSec = grp.Sum(p => p.CompletedDurationSeconds);

                if(actPlanMiles > 0 || actDoneMiles > 0) {
                    if(activityName.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                        double swimFactor = isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile;
                        string swimUnit = isMetric ? "m" : "yd";
                        activityParts.Add($"{activityName}: {actDoneMiles * swimFactor:N0}/{actPlanMiles * swimFactor:N0} {swimUnit}");
                    }
                    else {
                        double distFactor = isMetric ? WeeklyPlanManager.MilesToKm : 1.0;
                        string distUnit = isMetric ? "km" : "mi";
                        activityParts.Add($"{activityName}: {actDoneMiles * distFactor:F1}/{actPlanMiles * distFactor:F1} {distUnit}");
                    }
                }
                else if(actPlanSec > 0 || actDoneSec > 0) {
                    TimeSpan doneTs = TimeSpan.FromSeconds(actDoneSec);
                    TimeSpan planTs = TimeSpan.FromSeconds(actPlanSec);
                    activityParts.Add($"{activityName}: {(int)doneTs.TotalHours}h{doneTs.Minutes:D2}m/{(int)planTs.TotalHours}h{planTs.Minutes:D2}m");
                }

                activityParts.Add($"{activityName}: {grp.Count(p => p.Status == "Completed")}/{grp.Count()}");
            }

            double totalPlanMiles = weekEntries.Sum(p => p.PlannedDistanceMiles);
            double totalDoneMiles = weekEntries.Sum(p => p.CompletedDistanceMiles);
            double totalPlanSec = weekEntries.Sum(p => p.PlannedDurationSeconds);
            double totalDoneSec = weekEntries.Sum(p => p.CompletedDurationSeconds);
            double pct = totalPlanMiles > 0
            ? (totalDoneMiles / totalPlanMiles) * 100.0
            : (totalPlanSec > 0 ? (totalDoneSec / totalPlanSec) * 100.0 : 0);
            string totalsBreakdown = activityParts.Count > 0 ? string.Join("   |   ", activityParts) : "No sessions scheduled";
            lblWeekSummary.Text =
            $"Activity Totals:   {totalsBreakdown}   |   " +
            $"Sessions: {weekEntries.Count(p => p.Status == "Completed")}/{weekEntries.Count}   |   Compliance: {pct:F0}%";
        }

        /// <summary>
        /// Builds a clickable, draggable workout card with right-click Copy/Duplicate/Delete menu.
        /// </summary>
        private Panel CreateWorkoutCard(PlannedWorkoutEntry item, int width) {
            bool isSelected = selectedEntryIds.Contains(item.Id) || (selectedEntry != null && selectedEntry.Id == item.Id);
            Color statusColor = item.Status switch {
                "Completed" => Color.FromArgb(46, 160, 67),
                "Partial" => Color.FromArgb(219, 109, 40),
                "Missed" => Color.FromArgb(218, 54, 51),
                _ => palette.PrimaryAccent
            };
            var card = new Panel {
                Width = width,
                Height = 96,
                BackColor = isSelected ? palette.SelectionBg : palette.FormBg,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(6, 4, 6, 4),
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = item
            };
            Color textColor = isSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg;
            Color headerColor = isSelected && palette.WhiteSelectionText ? Color.White : statusColor;
            string displayActivity = NormalizeActivityLabel(item.Sport);
            string cleanFocus = string.IsNullOrWhiteSpace(item.Title)
            ? string.Empty
            : string.Join(" � ", item.Title.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim()));
            string summaryText = string.IsNullOrEmpty(cleanFocus) ? item.WorkoutType : $"{item.WorkoutType}: {cleanFocus}";
            var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = statusColor };
            var picSport = new PictureBox { Image = GetSportIcon(displayActivity), SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(10, 4), Size = new Size(16, 16), BackColor = Color.Transparent };
            var lblTop = new Label { Text = $"{displayActivity}  [{item.Status}]", Font = cardHeaderFont, ForeColor = headerColor, Location = new Point(30, 4), Size = new Size(width - 36, 18), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true };
            var lblName = new Label { Text = summaryText, Font = cardHeaderFont, ForeColor = textColor, Location = new Point(10, 23), Size = new Size(width - 16, 18), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true };
            var lblPlan = new Label { Text = $"Plan: {FormatEntryMetrics(displayActivity, item.PlannedDistanceMiles, item.PlannedDurationSeconds)}", Font = cardBodyFont, ForeColor = textColor, Location = new Point(10, 44), Size = new Size(width - 16, 18), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true };
            var lblDone = new Label { Text = $"Done: {FormatEntryMetrics(displayActivity, item.CompletedDistanceMiles, item.CompletedDurationSeconds)}", Font = cardBodyFont, ForeColor = textColor, Location = new Point(10, 64), Size = new Size(width - 16, 18), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true };

            if(!string.IsNullOrWhiteSpace(item.Title)) {
                string tipText = $"{displayActivity} � {item.WorkoutType}\n{item.Title.Trim()}";

                foreach(Control c in new Control[] { card, picSport, lblTop, lblName, lblPlan, lblDone })
                    cardToolTip.SetToolTip(c, tipText);
            }

            var cardMenu = new ContextMenuStrip();
            cardMenu.Items.Add("Copy Workout (Ctrl+C)", null, (s, e) => {
                LoadEntryIntoEditor(item, deferRefresh: false);
                copiedEntry = item;
                UpdateClipboardBadge();
            });
            cardMenu.Items.Add("Duplicate on This Day", null, (s, e) => {
                var dup = WeeklyPlanManager.CloneEntryToDate(item, item.Date);
                planEntries.Add(dup);
                LoadEntryIntoEditor(dup, deferRefresh: true);
                MarkDirty();
            });
            cardMenu.Items.Add(new ToolStripSeparator());
            cardMenu.Items.Add("Delete Workout (Del)", null, (s, e) => {
                selectedEntry = item;
                RemoveSelectedSession();
            });

            void OnMouseDown(object? s, MouseEventArgs e) {
                if(e.Button == MouseButtons.Left) {
                    dragStartPoint = e.Location;
                    dragCandidateEntry = item;
                }
            }

            void OnMouseMove(object? s, MouseEventArgs e) {
                if(e.Button == MouseButtons.Left && dragCandidateEntry != null &&
                    (Math.Abs(e.X - dragStartPoint.X) >= 5 || Math.Abs(e.Y - dragStartPoint.Y) >= 5)) {
                    var toDrag = dragCandidateEntry;

                    dragCandidateEntry = null;

                    if(!selectedEntryIds.Contains(toDrag.Id)) {
                        selectedEntryIds.Clear();
                        selectedEntryIds.Add(toDrag.Id);
                        selectedEntry = toDrag;
                        UpdateCardSelectionHighlight();
                    }

                    card.DoDragDrop(toDrag, DragDropEffects.Move);
                }
            }

            void OnMouseUp(object? s, MouseEventArgs e) {
                dragCandidateEntry = null;

                if(e.Button == MouseButtons.Left) {
                    activeTargetDay = item.Date.DayOfWeek;
                    bool isShift = (Control.ModifierKeys & Keys.Shift) == Keys.Shift, isCtrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;
                    if(isShift || isCtrl) {
                        if(isShift && rangeAnchorEntry != null) {
                            var ordered = planEntries.Where(p => p.Date.Date >= currentWeekMonday && p.Date.Date <= currentWeekMonday.AddDays(6)).OrderBy(p => p.Date.Date).ToList();
                            int i1 = ordered.FindIndex(p => p.Id == rangeAnchorEntry.Id), i2 = ordered.FindIndex(p => p.Id == item.Id);
                            if(i1 >= 0 && i2 >= 0) {
                                if(!isCtrl)
                                    selectedEntryIds.Clear();
                                for(int k = Math.Min(i1, i2); k <= Math.Max(i1, i2); k++)
                                    selectedEntryIds.Add(ordered[k].Id);
                            }
                        }
                        else {
                            if(!selectedEntryIds.Add(item.Id))
                                selectedEntryIds.Remove(item.Id);
                            rangeAnchorEntry = item;
                        }
                        selectedEntry = selectedEntryIds.Contains(item.Id) ? item : planEntries.FirstOrDefault(p => selectedEntryIds.Contains(p.Id));
                        btnUpdateSession.Enabled = selectedEntryIds.Count == 1 && selectedEntry != null;
                        btnRemoveSession.Enabled = selectedEntryIds.Count > 0;
                        btnRemoveSession.Text = selectedEntryIds.Count > 1 ? $"Remove ({selectedEntryIds.Count})" : "Remove Selected";
                        UpdateCardSelectionHighlight();
                    }
                    else {
                        rangeAnchorEntry = item;
                        selectedEntryIds.Clear();
                        selectedEntryIds.Add(item.Id);
                        LoadEntryIntoEditor(item, deferRefresh: false);
                    }
                    this.ActiveControl = null;
                }
            }

            foreach(Control ctrl in new Control[] { card, stripe, picSport, lblTop, lblName, lblPlan, lblDone }) {
                ctrl.ContextMenuStrip = cardMenu;
                ctrl.MouseDown += OnMouseDown;
                ctrl.MouseMove += OnMouseMove;
                ctrl.MouseUp += OnMouseUp;
            }

            card.Controls.AddRange(new Control[] { stripe, picSport, lblTop, lblName, lblPlan, lblDone });
            return card;
        }

        /// <summary>
        /// Executes the Dispose operation.
        /// </summary>
        /// <param name="disposing">The disposing parameter.</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                sportIconCache.Clear();
                cardToolTip.Dispose();
                cardHeaderFont.Dispose();
                cardBodyFont.Dispose();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Executes the ResizeCardsInColumn operation.
        /// </summary>
        /// <param name="dayIndex">The dayIndex parameter.</param>
        private void ResizeCardsInColumn(int dayIndex) {
            FlowLayoutPanel col = dayColumns[dayIndex];
            int cardWidth = Math.Max(140, col.ClientSize.Width - 14);

            foreach(Control c in col.Controls)
                c.Width = cardWidth;
        }

        /// <summary>
        /// Executes the FormatEntryMetrics operation.
        /// </summary>
        /// <param name="sport">The sport parameter.</param>
        /// <param name="miles">The miles parameter.</param>
        /// <param name="seconds">The seconds parameter.</param>
        /// <returns>The result of FormatEntryMetrics.</returns>
        private string FormatEntryMetrics(string sport, double miles, double seconds) {
            if(miles <= 0 && seconds <= 0)
                return "--";

            string distPart = string.Empty;

            if(miles > 0) {
                if(sport.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                    double swimVal = miles * (isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile);
                    distPart = $"{swimVal:N0} {(isMetric ? "m" : "yd")}";
                }
                else {
                    double distVal = miles * (isMetric ? WeeklyPlanManager.MilesToKm : 1.0);
                    distPart = $"{distVal:F2} {(isMetric ? "km" : "mi")}";
                }
            }

            string timePart = seconds > 0 ? $"{(int)TimeSpan.FromSeconds(seconds).TotalHours}h {TimeSpan.FromSeconds(seconds).Minutes:D2}m" : string.Empty;
            return !string.IsNullOrEmpty(distPart) && !string.IsNullOrEmpty(timePart) ? $"{distPart} - {timePart}" : distPart + timePart;
        }

        /// <summary>
        /// Executes the GetSportIcon operation.
        /// </summary>
        /// <param name="sport">The sport parameter.</param>
        /// <returns>The result of GetSportIcon.</returns>
        private Bitmap GetSportIcon(string sport) {
            string key = WeeklyPlanManager.GetSportIconKey(sport);

            if(sportIconCache.TryGetValue(key, out Bitmap? cached))
                return cached;

            Bitmap drawn = WeeklyPlanManager.GetActivityIcon(sport);
            sportIconCache[key] = drawn;
            return drawn;
        }

        /// <summary>
        /// Executes the UpdateEditorUnitLabels operation.
        /// </summary>
        private void UpdateEditorUnitLabels() {
            bool isSwim = (cmbSport.SelectedItem?.ToString() ?? "").Contains("Swim", StringComparison.OrdinalIgnoreCase);
            string unit = isSwim ? (isMetric ? "m" : "yd") : (isMetric ? "km" : "mi");
            lblPlanDist.Text = $"Plan ({unit}):";
            lblDoneDist.Text = $"Done ({unit}):";
            numPlanDist.DecimalPlaces = isSwim ? 0 : 2;
            numDoneDist.DecimalPlaces = isSwim ? 0 : 2;
        }

        /// <summary>
        /// Executes the LoadEntryIntoEditor operation.
        /// </summary>
        /// <param name="entry">The entry parameter.</param>
        /// <param name="deferRefresh">The deferRefresh parameter.</param>
        private void LoadEntryIntoEditor(PlannedWorkoutEntry entry, bool deferRefresh = false) {
            isInitializing = true;
            try {
                string normalizedActivity = NormalizeActivityLabel(entry.Sport);
                int sportIdx = cmbSport.Items.IndexOf(normalizedActivity);
                selectedEntry = entry;
                rangeAnchorEntry = entry;
                selectedEntryIds.Clear();
                selectedEntryIds.Add(entry.Id);
                btnRemoveSession.Text = "Remove Selected";
                ;
                activeTargetDay = entry.Date.DayOfWeek;
                cmbDayOfWeek.SelectedIndex = (7 + (entry.Date.DayOfWeek - DayOfWeek.Monday)) % 7;
                cmbSport.SelectedIndex = sportIdx >= 0 ? sportIdx : 0;
                UpdateEditorUnitLabels();
                int typeIdx = cmbWorkoutType.Items.IndexOf(entry.WorkoutType);
                cmbWorkoutType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                txtFocus.Text = entry.Title;
                numPlanDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(entry.Sport, entry.PlannedDistanceMiles, isMetric), numPlanDist.Minimum, numPlanDist.Maximum);
                TimeSpan pTime = TimeSpan.FromSeconds(Math.Max(0, entry.PlannedDurationSeconds));
                numPlanHours.Value = Math.Clamp((int)pTime.TotalHours, 0, 100);
                numPlanMins.Value = Math.Clamp(pTime.Minutes, 0, 59);
                numPlanSecs.Value = Math.Clamp(pTime.Seconds, 0, 59);
                numDoneDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(entry.Sport, entry.CompletedDistanceMiles, isMetric), numDoneDist.Minimum, numDoneDist.Maximum);
                TimeSpan dTime = TimeSpan.FromSeconds(Math.Max(0, entry.CompletedDurationSeconds));
                numDoneHours.Value = Math.Clamp((int)dTime.TotalHours, 0, 100);
                numDoneMins.Value = Math.Clamp(dTime.Minutes, 0, 59);
                numDoneSecs.Value = Math.Clamp(dTime.Seconds, 0, 59);
                int statusIdx = cmbStatus.Items.IndexOf(entry.Status);
                cmbStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;
                btnUpdateSession.Enabled = true;
                btnRemoveSession.Enabled = true;

                if(deferRefresh && IsHandleCreated)
                    BeginInvoke(new Action(RefreshBoard));
                else
                    UpdateCardSelectionHighlight();
            }
            finally {
                isInitializing = false;
            }
        }

        /// <summary>
        /// Executes the NormalizeActivityLabel operation.
        /// </summary>
        /// <param name="sport">The sport parameter.</param>
        /// <returns>The result of NormalizeActivityLabel.</returns>
        private static string NormalizeActivityLabel(string sport) => sport switch {
            "Running" => "Run",
            "Cycling" => "Bike",
            "Swimming" => "Swim",
            _ => sport
        };

        /// <summary>
        /// Executes the AddNewSession operation.
        /// </summary>
        private void AddNewSession() {
            string sport = cmbSport.SelectedItem?.ToString() ?? "Run";
            DateTime targetDate = currentWeekMonday.AddDays(cmbDayOfWeek.SelectedIndex);
            double planSec = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            double doneSec = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            double doneMiles = WeeklyPlanManager.DisplayToMiles(sport, numDoneDist.Value, isMetric);
            var entry = new PlannedWorkoutEntry {
                Date = targetDate,
                Sport = sport,
                WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy",
                Title = txtFocus.Text.Trim(),
                PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numPlanDist.Value, isMetric),
                PlannedDurationSeconds = planSec,
                CompletedDistanceMiles = doneMiles,
                CompletedDurationSeconds = doneSec,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Planned",
                IsManualCompletionOverride = doneMiles > 0 || doneSec > 0
            };
            planEntries.Add(entry);

            if(!entry.IsManualCompletionOverride)
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);

            ClearEditor(targetDate.DayOfWeek);
            RefreshBoard();
            MarkDirty();
        }

        /// <summary>
        /// Executes the UpdateSelectedSession operation.
        /// </summary>
        private void UpdateSelectedSession() {
            if(selectedEntry == null)
                return;

            string sport = cmbSport.SelectedItem?.ToString() ?? "Run";
            selectedEntry.Date = currentWeekMonday.AddDays(cmbDayOfWeek.SelectedIndex);
            selectedEntry.Sport = sport;
            selectedEntry.WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy";
            selectedEntry.Title = txtFocus.Text.Trim();
            selectedEntry.PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numPlanDist.Value, isMetric);
            selectedEntry.PlannedDurationSeconds = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            selectedEntry.CompletedDistanceMiles = WeeklyPlanManager.DisplayToMiles(sport, numDoneDist.Value, isMetric);
            selectedEntry.CompletedDurationSeconds = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            selectedEntry.Status = cmbStatus.SelectedItem?.ToString() ?? "Planned";
            selectedEntry.IsManualCompletionOverride = selectedEntry.CompletedDistanceMiles > 0 || selectedEntry.CompletedDurationSeconds > 0 || selectedEntry.Status != "Planned";

            if(!selectedEntry.IsManualCompletionOverride)
                WeeklyPlanManager.AutoMatchWeek(planEntries, allWorkouts, currentWeekMonday, overwriteManual: false);

            ClearEditor(selectedEntry.Date.DayOfWeek);
            RefreshBoard();
            MarkDirty();
        }

        /// <summary>
        /// Creates the borderless drag-and-drop Trash Bin target for deleting selected workout cards.
        /// </summary>
        /// <returns>A configured <see cref="Panel"/> drop target rendered with a classic trash bin icon.</returns>
        private Panel CreateTrashBinTarget() {
            bool hover = false;
            var bin = new Panel { Width = 36, Height = 32, Margin = new Padding(10, 0, 0, 0), BackColor = Color.Transparent, AllowDrop = true, Cursor = Cursors.Hand };
            bin.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Color c = hover ? Color.FromArgb(218, 54, 51) : palette.TextFg;
                using var p = new Pen(c, 2f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round, LineJoin = System.Drawing.Drawing2D.LineJoin.Round };
                e.Graphics.DrawRectangle(p, 14, 3, 8, 3);
                e.Graphics.DrawRoundedRectangle(p, new Rectangle(7, 6, 22, 4), new Size(2, 2));
                e.Graphics.DrawPolygon(p, new[] { new Point(9, 10), new Point(27, 10), new Point(25, 29), new Point(11, 29) });
                e.Graphics.DrawLine(p, 14, 14, 14, 24);
                e.Graphics.DrawLine(p, 18, 14, 18, 24);
                e.Graphics.DrawLine(p, 22, 14, 22, 24);
            };
            bin.DragEnter += (s, e) => {
                if(e.Data?.GetDataPresent(typeof(PlannedWorkoutEntry)) == true) {
                    e.Effect = DragDropEffects.Move;
                    hover = true;
                    bin.Invalidate();
                }
            };
            bin.DragLeave += (s, e) => {
                hover = false;
                bin.Invalidate();
            };
            bin.DragDrop += (s, e) => {
                hover = false;
                bin.Invalidate();

                if(e.Data?.GetData(typeof(PlannedWorkoutEntry)) is PlannedWorkoutEntry dropped) {
                    if(!selectedEntryIds.Contains(dropped.Id)) {
                        selectedEntryIds.Clear();
                        selectedEntryIds.Add(dropped.Id);
                        selectedEntry = dropped;
                    }
                    RemoveSelectedSession();
                }
            };
            bin.Click += (s, e) => RemoveSelectedSession();
            cardToolTip.SetToolTip(bin, "Drag selected workouts into the Trash Bin to delete");
            return bin;
        }

        /// <summary>
        /// Removes all currently selected planned workout sessions and clears the editor.
        /// </summary>
        private void RemoveSelectedSession() {
            var toRemove = planEntries.Where(p => selectedEntryIds.Contains(p.Id) || (selectedEntry != null && p.Id == selectedEntry.Id)).ToList();

            if(toRemove.Count == 0)
                return;

            DayOfWeek removedDow = toRemove[0].Date.DayOfWeek;

            foreach(var entry in toRemove)
                planEntries.Remove(entry);

            ClearEditor(removedDow);

            if(IsHandleCreated)
                BeginInvoke(new Action(RefreshBoard));
            else
                RefreshBoard();

            MarkDirty();
        }

        /// <summary>
        /// Executes the ClearEditor operation.
        /// </summary>
        /// <param name="dayOfWeek">The dayOfWeek parameter.</param>
        private void ClearEditor(DayOfWeek dayOfWeek) {
            selectedEntry = null;
            activeTargetDay = dayOfWeek;

            if(cmbDayOfWeek.Items.Count > 0)
                cmbDayOfWeek.SelectedIndex = (7 + (dayOfWeek - DayOfWeek.Monday)) % 7;

            if(cmbSport.Items.Count > 0)
                cmbSport.SelectedIndex = 0;

            if(cmbWorkoutType.Items.Count > 0)
                cmbWorkoutType.SelectedIndex = 0;

            UpdateEditorUnitLabels();
            txtFocus.Clear();
            numPlanDist.Value = 0;
            numPlanHours.Value = 0;
            numPlanMins.Value = 0;
            numPlanSecs.Value = 0;
            numDoneDist.Value = 0;
            numDoneHours.Value = 0;
            numDoneMins.Value = 0;
            numDoneSecs.Value = 0;

            if(cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            btnUpdateSession.Enabled = false;
            btnRemoveSession.Enabled = false;
            btnRemoveSession.Text = "Remove Selected";
            selectedEntryIds.Clear();
        }

        /// <summary>
        /// Executes the SavePlan operation.
        /// </summary>
        private void SavePlan() {
            if(selectedEntry != null)
                UpdateSelectedSession();

            WeeklyPlanManager.Save(planEntries);
            ClearDirty();
        }

        /// <summary>
        /// Executes the MarkDirty operation.
        /// </summary>
        private void MarkDirty() {
            if(!isInitializing)
                hasUnsavedChanges = true;
        }

        /// <summary>
        /// Executes the ClearDirty operation.
        /// </summary>
        private void ClearDirty() => hasUnsavedChanges = false;

        /// <summary>
        /// Updates the top toolbar clipboard indicator whenever a workout card is copied.
        /// </summary>
        private void UpdateClipboardBadge() {
            if(copiedEntry == null) {
                lblClipboardStatus.Text = "Clipboard: Empty";
                lblClipboardStatus.ForeColor = palette.MutedFg;
            }
            else {
                string act = NormalizeActivityLabel(copiedEntry.Sport);
                lblClipboardStatus.Text = $"Clipboard: {act} ({copiedEntry.WorkoutType}) � Ctrl+V to paste";
                lblClipboardStatus.ForeColor = palette.PrimaryAccent;
            }
        }

        /// <summary>
        /// Executes the StyleActionButton operation.
        /// </summary>
        /// <param name="btn">The btn parameter.</param>
        /// <param name="width">The width parameter.</param>
        private void StyleActionButton(Button btn, int width) {
            btn.Width = width;
            btn.Height = 30;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 1;

            if(palette.DisplayName == "Default (Light)") {
                btn.BackColor = SystemColors.ControlLight;
                btn.ForeColor = SystemColors.ControlText;
                btn.FlatAppearance.BorderColor = SystemColors.ControlDark;
            }
            else {
                btn.BackColor = palette.SecondaryAccent;
                btn.ForeColor = palette.SecondaryAccent.GetBrightness() > 0.65f ? Color.FromArgb(20, 20, 20) : Color.White;
                btn.FlatAppearance.BorderColor = palette.GridColor;
            }
            FormHelpDialog.StyleDialogButton(btn, palette);
        }
    }
}
