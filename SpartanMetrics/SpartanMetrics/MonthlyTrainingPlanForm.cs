// ============================================================================
// File:        MonthlyTrainingPlanForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Modal Monday-Sunday monthly calendar board supporting drag-and-drop
//              pill moving between calendar dates with hover highlighting,
//              Ctrl+C / Ctrl+V and context menu copy/paste with live clipboard
//              badge, Delete-key pill removal, flicker-free selection updates,
//              per-activity monthly totals, activity icons, and drill-down into
//              WeeklyTrainingPlanForm.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Initial monthly training calendar board.
// 2026-12-23   Christina Austin  Added drag-and-drop moving, Ctrl+C/V copy-paste,
//                                Delete removal, and safe control disposal to
//                                prevent Win32 handle exhaustion.
// 2026-12-23   Christina Austin  Added live clipboard status badge, drag-over
//                                cell highlight, and flicker-free selection.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Interactive Monday�Sunday monthly training calendar displaying scheduled and completed
    /// sessions with activity icons, drag-and-drop moving, copy/paste, and inline session editing.
    /// </summary>
    internal sealed class MonthlyTrainingPlanForm : Form {
        private readonly List<PlannedWorkoutEntry> planEntries;
        private readonly WorkoutList allWorkouts;
        private readonly ThemePalette palette;
        private readonly bool isMetric;
        private DateTime currentMonthFirst;
        private DateTime selectedDate;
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
        private Point dragStartPoint = Point.Empty;
        private PlannedWorkoutEntry? dragCandidateEntry;
        private bool isInitializing;
        private bool hasUnsavedChanges;

        private readonly ToolTip cellToolTip = new() { AutoPopDelay = 12000, InitialDelay = 300, ReshowDelay = 150 };
        private readonly Font pillBoldFont = new("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
        private readonly Font pillRegularFont = new("Segoe UI", 7.75f, FontStyle.Regular);

        private readonly Label lblMonthTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold), Padding = new Padding(10, 4, 10, 0) };
        private readonly Label lblMonthSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.25f, System.Drawing.FontStyle.Bold), Padding = new Padding(4, 4, 4, 4) };

        private readonly Label lblClipboardStatus = new() {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.75f, System.Drawing.FontStyle.Bold),
            Padding = new Padding(10, 6, 4, 0),
            Text = "Clipboard: Empty"
        };

        private readonly TableLayoutPanel calendarGrid = new();
        private readonly Panel[] dayCells = new Panel[42];

        private readonly Label lblSelectedDateValue = new() { AutoSize = true, Font = new Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold), Padding = new Padding(2, 6, 8, 0) };
        private readonly ComboBox cmbActivity = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135 };
        private readonly ComboBox cmbWorkoutType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly TextBox txtFocus = new() { Width = 210, Height = 52, Multiline = true, AcceptsReturn = true, ScrollBars = ScrollBars.Vertical, WordWrap = true };
        private readonly Label lblPlanDist = new() { Text = "Plan (mi):", AutoSize = true, Padding = new Padding(8, 6, 3, 0) };
        private readonly NumericUpDown numPlanDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 78 };
        private readonly NumericUpDown numPlanHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 44 };
        private readonly NumericUpDown numPlanMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly NumericUpDown numPlanSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };

        private readonly Label lblDoneDist = new() { Text = "Done (mi):", AutoSize = true, Padding = new Padding(0, 6, 3, 0) };
        private readonly NumericUpDown numDoneDist = new() { Minimum = 0m, Maximum = 5000000m, DecimalPlaces = 2, Value = 0m, Width = 78 };
        private readonly NumericUpDown numDoneHours = new() { Minimum = 0, Maximum = 100, Value = 0, Width = 44 };
        private readonly NumericUpDown numDoneMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly NumericUpDown numDoneSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 44 };
        private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };

        private readonly Button btnAddSession = new();
        private readonly Button btnUpdateSession = new();
        private readonly Button btnClearEditor = new();
        private readonly Button btnRemoveSession = new();
        private readonly Button btnOpenWeek = new();
        private readonly Button btnSave = new();
        private readonly Button btnClose = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MonthlyTrainingPlanForm"/> dialog.
        /// </summary>
        public MonthlyTrainingPlanForm(WorkoutList workouts, ThemePalette activePalette, DateTime anchorDate, bool useMetricUnits) {
            planEntries = WeeklyPlanManager.Load();
            allWorkouts = workouts;
            palette = activePalette;
            isMetric = useMetricUnits;

            currentMonthFirst = new DateTime(anchorDate.Year, anchorDate.Month, 1);
            selectedDate = anchorDate.Date;

            Text = "Monthly Training Plan";
            Size = new Size(1420, 900);
            MinimumSize = new Size(1260, 780);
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
            AutoMatchVisibleMonth(overwriteManual: false);
            RefreshCalendar();
            ClearEditor(selectedDate);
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
        /// Handles Ctrl+C (copy selected pill), Ctrl+V (paste to selected date), and Delete (remove selected pill).
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            bool isTypingInFocusBox = ActiveControl is TextBoxBase tb && tb.Focused;

            if(keyData == (Keys.Control | Keys.C) && selectedEntry != null) {
                if(!isTypingInFocusBox || (ActiveControl is TextBoxBase box && box.SelectionLength == 0)) {
                    copiedEntry = selectedEntry;
                    UpdateClipboardBadge();
                    return true;
                }
            }

            if(keyData == (Keys.Control | Keys.V) && copiedEntry != null && !isTypingInFocusBox) {
                var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, selectedDate);
                planEntries.Add(pasted);
                AutoMatchVisibleMonth(overwriteManual: false);
                LoadEntryIntoEditor(pasted, deferRefresh: true);
                MarkDirty();
                return true;
            }

            if(keyData == Keys.Delete && (selectedEntry != null || selectedEntryIds.Count > 0) && !isTypingInFocusBox && ActiveControl is not NumericUpDown) {
                RemoveSelectedSession();
                return true;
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
                    var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, selectedDate);
                    planEntries.Add(pasted);
                    AutoMatchVisibleMonth(overwriteManual: false);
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
        /// Releases cached GDI+ fonts and tooltips when the monthly calendar dialog is disposed.
        /// </summary>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                cellToolTip.Dispose();
                pillBoldFont.Dispose();
                pillRegularFont.Dispose();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Disposes all child controls inside a panel before clearing so Windows USER handles are never leaked.
        /// </summary>
        private static void DisposeAndClearControls(Control container) {
            while(container.Controls.Count > 0) {
                Control child = container.Controls[0];
                container.Controls.RemoveAt(0);
                child.Dispose();
            }
        }

        /// <summary>
        /// Builds the month navigation toolbar, per-activity monthly totals bar, 6x7 Monday�Sunday calendar grid,
        /// inline session editor, and Save/Close action bar.
        /// </summary>
        private void BuildLayout() {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            var navBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnPrevMonth = new Button { Text = "< Prev Month" };
            StyleActionButton(btnPrevMonth, 102);
            btnPrevMonth.Click += (s, e) => NavigateMonth(-1);
            var btnNextMonth = new Button { Text = "Next Month >" };
            StyleActionButton(btnNextMonth, 102);
            btnNextMonth.Click += (s, e) => NavigateMonth(1);
            var btnThisMonth = new Button { Text = "This Month" };
            StyleActionButton(btnThisMonth, 94);
            btnThisMonth.Click += (s, e) => {
                currentMonthFirst = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                selectedDate = DateTime.Today;
                AutoMatchVisibleMonth(overwriteManual: false);
                RefreshCalendar();
                ClearEditor(selectedDate);
            };
            var btnCopyPrevMonth = new Button { Text = "Copy Previous Month" };
            StyleActionButton(btnCopyPrevMonth, 148);
            btnCopyPrevMonth.Click += (s, e) => {
                int copied = WeeklyPlanManager.CopyPreviousMonth(planEntries, currentMonthFirst);

                if(copied == 0) {
                    MessageBox.Show(this, "No scheduled workouts were found in the previous month.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AutoMatchVisibleMonth(overwriteManual: false);
                RefreshCalendar();
                MarkDirty();
            };
            var btnAutoMatch = new Button { Text = "Auto-Match Completed" };
            StyleActionButton(btnAutoMatch, 152);
            btnAutoMatch.Click += (s, e) => {
                AutoMatchVisibleMonth(overwriteManual: true);
                RefreshCalendar();
                MarkDirty();
            };
            btnOpenWeek.Text = "Open Selected Week View...";
            StyleActionButton(btnOpenWeek, 174);
            btnOpenWeek.Click += (s, e) => OpenWeeklyPlanForSelectedDate();
            navBar.Controls.AddRange(new Control[] {
                    btnPrevMonth, lblMonthTitle, btnNextMonth,
                    new Label { Text = " ", Width = 8 },
                    btnThisMonth, btnCopyPrevMonth, btnAutoMatch, btnOpenWeek, lblClipboardStatus
            });
            var summaryPanel = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(8, 2, 8, 2) };
            summaryPanel.Controls.Add(lblMonthSummary);
            calendarGrid.Dock = DockStyle.Fill;
            calendarGrid.ColumnCount = 7;
            calendarGrid.RowCount = 7;
            calendarGrid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            calendarGrid.BackColor = palette.FormBg;
            calendarGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            for(int r = 0; r < 6; r++)
                calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6f));

            string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            for(int c = 0; c < 7; c++) {
                calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f));
                var hdr = new Label {
                    Text = dayNames[c],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                    BackColor = palette.HeaderBg,
                    ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.FromArgb(24, 24, 24) : Color.White
                };
                calendarGrid.Controls.Add(hdr, c, 0);
            }

            Color dropHighlightColor = ControlPaint.Light(palette.PrimaryAccent, 0.80f);

            for(int idx = 0; idx < 42; idx++) {
                var cell = new Panel {
                    Dock = DockStyle.Fill,
                    BackColor = palette.CardBg,
                    Padding = new Padding(3),
                    Margin = new Padding(0),
                    AutoScroll = true,
                    AllowDrop = true
                };
                cell.DragEnter += (s, e) => {
                    if(e.Data != null && e.Data.GetDataPresent(typeof(PlannedWorkoutEntry))) {
                        e.Effect = DragDropEffects.Move;
                        cell.BackColor = dropHighlightColor;
                    }

                    e.Effect = DragDropEffects.None;
                };
                cell.DragLeave += (s, e) => {
                    UpdateSelectionHighlight();
                };
                cell.DragDrop += (s, e) => {
                    if(e.Data?.GetData(typeof(PlannedWorkoutEntry)) is PlannedWorkoutEntry dropped &&
                        cell.Tag is DateTime targetDate) {
                        Point dropPt = cell.PointToClient(new Point(e.X, e.Y));

                        // Pills are stacked top-to-bottom visually; measure midpoints to find insert index
                        var visualPills = cell.Controls
                        .OfType<Panel>()
                        .Where(p => p.Tag is PlannedWorkoutEntry pe && pe.Id != dropped.Id)
                        .OrderBy(p => p.Top)
                        .ToList();

                        int insertIdx = 0;

                        foreach(Panel pillCtrl in visualPills) {
                            int pillMidY = pillCtrl.Top + (pillCtrl.Height / 2);

                            if(dropPt.Y > pillMidY)
                                insertIdx++;
                        }

                        bool dateChanged = dropped.Date.Date != targetDate.Date;
                        WeeklyPlanManager.MoveEntryToDateAtIndex(planEntries, dropped, targetDate, insertIdx);
                        selectedDate = targetDate.Date;

                        if(dateChanged && !dropped.IsManualCompletionOverride) {
                            dropped.CompletedDistanceMiles = 0;
                            dropped.CompletedDurationSeconds = 0;
                            dropped.Status = "Planned";
                            AutoMatchVisibleMonth(overwriteManual: false);
                        }

                        LoadEntryIntoEditor(dropped, deferRefresh: true);
                        MarkDirty();
                    }

                    UpdateSelectionHighlight();
                };

                var cellMenu = new ContextMenuStrip();
                var copySelectedCellItem = new ToolStripMenuItem("Copy Selected Workout (Ctrl+C)");
                copySelectedCellItem.Click += (s, e) => {
                    if(selectedEntry != null) {
                        copiedEntry = selectedEntry;
                        UpdateClipboardBadge();
                    }
                };
                var pasteItem = new ToolStripMenuItem("Paste Workout Here (Ctrl+V)");
                pasteItem.Click += (s, e) => {
                    if(copiedEntry == null || cell.Tag is not DateTime targetDate)
                        return;
                    var pasted = WeeklyPlanManager.CloneEntryToDate(copiedEntry, targetDate);
                    planEntries.Add(pasted);
                    AutoMatchVisibleMonth(overwriteManual: false);
                    LoadEntryIntoEditor(pasted, deferRefresh: true);
                    MarkDirty();
                };
                cellMenu.Opening += (s, e) => {
                    if(cell.Tag is DateTime targetDate)
                        selectedDate = targetDate;
                    copySelectedCellItem.Enabled = selectedEntry != null;
                    pasteItem.Enabled = copiedEntry != null;
                };
                cellMenu.Items.Add(copySelectedCellItem);
                cellMenu.Items.Add(pasteItem);
                cell.ContextMenuStrip = cellMenu;
                dayCells[idx] = cell;
                calendarGrid.Controls.Add(cell, idx % 7, (idx / 7) + 1);
            }

            var grpEditor = new GroupBox {
                Text = "Session Editor (Click pill to select, Drag to move days, Ctrl+C / Ctrl+V to copy-paste, Delete key to remove, Double-click day for Weekly View)",
                Dock = DockStyle.Fill,
                ForeColor = palette.TextFg,
                BackColor = palette.CardBg,
                Padding = new Padding(10, 6, 10, 6)
            };
            cmbActivity.Items.Clear();
            cmbActivity.Items.AddRange(new object[] {
                    "Run", "Bike", "Mountain Bike", "Swim", "Triathlon", "Trail / Ultra", "Strength", "Walk / Hike", "Rest / Mobility"
            });
            cmbActivity.DrawMode = DrawMode.OwnerDrawFixed;
            cmbActivity.ItemHeight = 20;
            cmbActivity.DrawItem += CmbActivity_DrawItem;
            cmbActivity.SelectedIndexChanged += (s, e) => UpdateEditorUnitLabels();
            cmbWorkoutType.Items.Clear();
            cmbWorkoutType.Items.AddRange(new object[] {
                    "Easy", "Aerobic", "Anaerobic", "VO2 Max", "Tempo", "Threshold", "Sprints", "Strides", "Long", "Back-to-back Long"
            });
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Planned", "Completed", "Partial", "Missed" });
            cmbActivity.SelectedIndex = 0;
            cmbWorkoutType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            var editorRows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            editorRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            var editRow1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            editRow1.Controls.AddRange(new Control[] {
                    new Label { Text = "Date:", AutoSize = true, Padding = new Padding(0, 6, 3, 0) }, lblSelectedDateValue,
                    new Label { Text = "Activity:", AutoSize = true, Padding = new Padding(6, 6, 3, 0) }, cmbActivity,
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
            btnClearEditor.Click += (s, e) => { ClearEditor(selectedDate); UpdateSelectionHighlight(); };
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
            bottomBar.Controls.AddRange(new Control[] { btnClose, btnSave, FormHelpDialog.CreateHelpButton(this, palette, "Monthly Training Plan � Guide & Examples", "HOW TO USE THE MONTHLY TRAINING PLAN", "1. MONTHLY CALENDAR & RACE DAY OVERVIEW\r\n� Click any day cell to select that date, or double-click a day cell (or click Open Selected Week View...) to zoom into that week.\r\n� Saved Target Races automatically display as crimson-and-gold RACE DAY pills on their scheduled race dates.\r\n\r\n2. MULTI-SELECT, TRASH BIN & DRAG-AND-DROP\r\n� Shift+Click selects a range of workout pills; Ctrl+Click toggles individual pills.\r\n� Drag selected workout pills onto a new date to reschedule, or drop them into the Trash Bin icon to delete them.\r\n� Use Ctrl+C and Ctrl+V to copy and paste sessions across any days in the month.\r\n\r\n3. EXAMPLES\r\n� Taper Block Cleanup: Shift+Click a block of workouts during race week and drop them onto the Trash Bin to trim volume in one step.") });
            FormClosing += (s, e) => {
                if(!hasUnsavedChanges)
                    return;

                DialogResult prompt = MessageBox.Show(this, "You have unsaved changes to your Monthly Training Plan. Save before closing?", "Unsaved Training Plan Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if(prompt == DialogResult.Cancel)
                    e.Cancel = true;
                else if(prompt == DialogResult.Yes)
                    SavePlan();
            };
            root.Controls.Add(navBar, 0, 0);
            root.Controls.Add(summaryPanel, 0, 1);
            root.Controls.Add(calendarGrid, 0, 2);
            root.Controls.Add(grpEditor, 0, 3);
            root.Controls.Add(bottomBar, 0, 4);
            Controls.Add(root);
            UpdateEditorUnitLabels();
        }

        /// <summary>
        /// Executes the CmbActivity_DrawItem operation.
        /// </summary>
        /// <param name="sender">The sender parameter.</param>
        /// <param name="e">The e parameter.</param>
        private void CmbActivity_DrawItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0 || e.Index >= cmbActivity.Items.Count)
                return;

            e.DrawBackground();
            string activityText = cmbActivity.Items[e.Index]?.ToString() ?? string.Empty;
            Bitmap icon = WeeklyPlanManager.GetActivityIcon(activityText);
            int iconY = e.Bounds.Top + (e.Bounds.Height - 16) / 2;
            e.Graphics.DrawImage(icon, new Rectangle(e.Bounds.Left + 4, iconY, 16, 16));
            Rectangle textBounds = new(e.Bounds.Left + 24, e.Bounds.Top, e.Bounds.Width - 26, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, activityText, e.Font ?? Font, textBounds, e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.DrawFocusRectangle();
        }

        /// <summary>
        /// Executes the NavigateMonth operation.
        /// </summary>
        /// <param name="monthOffset">The monthOffset parameter.</param>
        private void NavigateMonth(int monthOffset) {
            currentMonthFirst = currentMonthFirst.AddMonths(monthOffset);
            selectedDate = currentMonthFirst;
            AutoMatchVisibleMonth(overwriteManual: false);
            RefreshCalendar();
            ClearEditor(selectedDate);
        }

        /// <summary>
        /// Executes the AutoMatchVisibleMonth operation.
        /// </summary>
        /// <param name="overwriteManual">The overwriteManual parameter.</param>
        private void AutoMatchVisibleMonth(bool overwriteManual) {
            DateTime monthLast = currentMonthFirst.AddMonths(1).AddDays(-1);
            WeeklyPlanManager.AutoMatchRange(planEntries, allWorkouts, currentMonthFirst, monthLast, overwriteManual);
        }

        /// <summary>
        /// Executes the OpenWeeklyPlanForSelectedDate operation.
        /// </summary>
        private void OpenWeeklyPlanForSelectedDate() {
            if(hasUnsavedChanges)
                SavePlan();

            using var weekDlg = new WeeklyTrainingPlanForm(allWorkouts, palette, selectedDate, isMetric);
            weekDlg.ShowDialog(this);
            planEntries.Clear();
            planEntries.AddRange(WeeklyPlanManager.Load());
            RefreshCalendar();
            ClearEditor(selectedDate);
        }

        /// <summary>
        /// Updates day cell and session pill selection colors in-place without recreating controls,
        /// eliminating flicker when clicking between calendar dates or pills.
        /// </summary>
        private void UpdateSelectionHighlight() {
            for(int idx = 0; idx < 42; idx++) {
                Panel cell = dayCells[idx];

                if(cell.Tag is not DateTime cellDate)
                    continue;
                bool isCurrentMonth = cellDate.Month == currentMonthFirst.Month;
                bool isSelectedDay = cellDate.Date == selectedDate.Date;
                cell.BackColor = isSelectedDay
                ? ControlPaint.Light(palette.PrimaryAccent, 0.75f)
                : isCurrentMonth ? palette.CardBg : palette.FormBg;

                foreach(Control child in cell.Controls) {
                    if(child is Panel pill && pill.Tag is PlannedWorkoutEntry entry) {
                        bool isPillSelected = selectedEntryIds.Contains(entry.Id) || (selectedEntry != null && selectedEntry.Id == entry.Id);
                        pill.BackColor = isPillSelected ? palette.SelectionBg : palette.FormBg;

                        foreach(Control sub in pill.Controls) {
                            if(sub is Label lbl)
                                lbl.ForeColor = isPillSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg;
                        }
                    }
                }
            }
        }

        ///
        /// Safely disposes old cell controls and rebuilds all 42 Monday�Sunday calendar cells, session pills,
        /// and the per-activity monthly totals summary strip.
        ///
        /// <summary>
        /// Builds a flashy crimson-and-gold gradient calendar pill with a custom GDI+ trophy and checkered flag icon for a saved target race.
        /// </summary>
        private Panel CreateTargetRacePill(TargetRaceEntry race) {
            Color gold = Color.FromArgb(255, 215, 0), crimson = Color.FromArgb(165, 24, 38);
            var pill = new Panel { Dock = DockStyle.Top, Height = 24, Margin = new Padding(0, 2, 0, 0), BorderStyle = BorderStyle.FixedSingle };
            pill.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(pill.ClientRectangle, crimson, Color.FromArgb(217, 119, 6), 10f);
                e.Graphics.FillRectangle(grad, pill.ClientRectangle);
                using var border = new Pen(gold, 1.3f);
                e.Graphics.DrawRectangle(border, 0, 0, pill.Width - 1, pill.Height - 1);
                using var cup = new SolidBrush(gold);
                e.Graphics.FillPolygon(cup, new[] { new Point(5, 4), new Point(13, 4), new Point(11, 12), new Point(7, 12) });
                e.Graphics.FillRectangle(cup, 8, 12, 2, 4);
                e.Graphics.FillRectangle(cup, 6, 16, 6, 2);

                for(int r = 0; r < 3; r++)
                    for(int c = 0; c < 3; c++) {
                        using var b = new SolidBrush((r + c) % 2 == 0 ? Color.White : Color.Black);

                        e.Graphics.FillRectangle(b, 15 + c * 3, 4 + r * 3, 3, 3);
                    }
            };
            double dist = isMetric ? race.DistanceMiles * WeeklyPlanManager.MilesToKm : race.DistanceMiles;
            string unit = isMetric ? "km" : "mi";
            string title = string.IsNullOrWhiteSpace(race.Name) ? "Target Race" : race.Name;
            var lbl = new Label { Text = $"{title} ({dist:F1} {unit})", Font = pillBoldFont, ForeColor = Color.White, BackColor = Color.Transparent, Location = new Point(27, 3), Size = new Size(146, 17), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true };
            string goal = race.GoalDurationSeconds > 0 ? $"\nGoal: {TimeSpan.FromSeconds(race.GoalDurationSeconds):hh\\:mm\\:ss}" : string.Empty;
            cellToolTip.SetToolTip(lbl, $"RACE DAY: {title}\nDistance: {dist:F1} {unit}{goal}");
            pill.Controls.Add(lbl);
            return pill;
        }

        /// <summary>
        /// Executes the <c>RefreshCalendar</c> operation.
        /// </summary>
        private void RefreshCalendar() {
            if(IsDisposed)
                return;

            DateTime monthLast = currentMonthFirst.AddMonths(1).AddDays(-1);
            lblMonthTitle.Text = $"{currentMonthFirst:MMMM yyyy}";
            int leadingOffset = (7 + (currentMonthFirst.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime gridStart = currentMonthFirst.AddDays(-leadingOffset);
            DateTime gridEnd = gridStart.AddDays(41);
            var targetRaces = WorkoutHelper.Load().TargetRaces;
            var visibleEntries = planEntries
            .Where(p => p.Date.Date >= gridStart && p.Date.Date <= gridEnd)
            .ToList();

            for(int idx = 0; idx < 42; idx++) {
                DateTime cellDate = gridStart.AddDays(idx);
                bool isCurrentMonth = cellDate.Month == currentMonthFirst.Month;
                bool isToday = cellDate.Date == DateTime.Today;
                bool isSelectedDay = cellDate.Date == selectedDate.Date;
                Panel cell = dayCells[idx];
                cell.Tag = cellDate;
                cell.SuspendLayout();
                DisposeAndClearControls(cell);
                cell.BackColor = isSelectedDay
                ? ControlPaint.Light(palette.PrimaryAccent, 0.75f)
                : isCurrentMonth ? palette.CardBg : palette.FormBg;
                var topRow = new Panel {
                    Dock = DockStyle.Top,
                    Height = 20,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    ContextMenuStrip = cell.ContextMenuStrip
                };
                var lblDayNum = new Label {
                    Text = isToday ? $"{cellDate.Day} � Today" : $"{cellDate.Day}",
                    Font = pillBoldFont,
                    ForeColor = isToday ? palette.PrimaryAccent : isCurrentMonth ? palette.TextFg : palette.MutedFg,
                    AutoSize = true,
                    Location = new Point(2, 2),
                    Cursor = Cursors.Hand,
                    ContextMenuStrip = cell.ContextMenuStrip
                };
                var lblAddHint = new Label {
                    Text = "+",
                    Font = pillBoldFont,
                    ForeColor = palette.MutedFg,
                    AutoSize = true,
                    Dock = DockStyle.Right,
                    Padding = new Padding(0, 1, 4, 0),
                    Cursor = Cursors.Hand,
                    ContextMenuStrip = cell.ContextMenuStrip
                };
                DateTime capturedDate = cellDate;

                void SelectDay(object? s, EventArgs e) {
                    selectedDate = capturedDate;
                    ClearEditor(capturedDate);
                    UpdateSelectionHighlight();
                    btnSave.Focus();
                }

                void DrillDownWeek(object? s, EventArgs e) {
                    selectedDate = capturedDate;
                    OpenWeeklyPlanForSelectedDate();
                }
                cell.Click += SelectDay;
                topRow.Click += SelectDay;
                lblDayNum.Click += SelectDay;
                lblAddHint.Click += SelectDay;
                cell.DoubleClick += DrillDownWeek;
                topRow.DoubleClick += DrillDownWeek;
                lblDayNum.DoubleClick += DrillDownWeek;
                topRow.Controls.Add(lblDayNum);
                topRow.Controls.Add(lblAddHint);
                var dayItems = visibleEntries.Where(p => p.Date.Date == cellDate.Date).ToList();

                for(int i = dayItems.Count - 1; i >= 0; i--)
                    cell.Controls.Add(CreateSessionPill(dayItems[i]));

                foreach(TargetRaceEntry race in targetRaces.Where(r => r.RaceDate.Date == cellDate.Date).Reverse())
                    cell.Controls.Add(CreateTargetRacePill(race));
                cell.Controls.Add(topRow);
                cell.ResumeLayout();
            }

            var monthEntries = planEntries
            .Where(p => p.Date.Date >= currentMonthFirst && p.Date.Date <= monthLast)
            .ToList();
            List<string> activityParts = new();

            foreach(var grp in monthEntries.GroupBy(p => WeeklyPlanManager.NormalizeActivityLabel(p.Sport))) {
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

            double totalPlanMiles = monthEntries.Sum(p => p.PlannedDistanceMiles);
            double totalDoneMiles = monthEntries.Sum(p => p.CompletedDistanceMiles);
            double totalPlanSec = monthEntries.Sum(p => p.PlannedDurationSeconds);
            double totalDoneSec = monthEntries.Sum(p => p.CompletedDurationSeconds);
            double pct = totalPlanMiles > 0
            ? (totalDoneMiles / totalPlanMiles) * 100.0
            : (totalPlanSec > 0 ? (totalDoneSec / totalPlanSec) * 100.0 : 0);
            string breakdown = activityParts.Count > 0 ? string.Join("   |   ", activityParts) : "No sessions scheduled";
            lblMonthSummary.Text =
            $"{currentMonthFirst:MMMM} Totals:   {breakdown}   |   " +
            $"Sessions: {monthEntries.Count(p => p.Status == "Completed")}/{monthEntries.Count}   |   Compliance: {pct:F0}%";
        }

        /// <summary>
        /// Builds a compact clickable, draggable session pill with right-click Copy/Duplicate/Delete menu,
        /// 16x16 activity icon, status stripe, and full multi-line Focus tooltip.
        /// </summary>
        private Panel CreateSessionPill(PlannedWorkoutEntry item) {
            bool isSelected = selectedEntryIds.Contains(item.Id) || (selectedEntry != null && selectedEntry.Id == item.Id);
            Color statusColor = item.Status switch {
                "Completed" => Color.FromArgb(46, 160, 67),
                "Partial" => Color.FromArgb(219, 109, 40),
                "Missed" => Color.FromArgb(218, 54, 51),
                _ => palette.PrimaryAccent
            };
            string displayActivity = WeeklyPlanManager.NormalizeActivityLabel(item.Sport);
            double activeMiles = item.CompletedDistanceMiles > 0 ? item.CompletedDistanceMiles : item.PlannedDistanceMiles;
            double activeSec = item.CompletedDurationSeconds > 0 ? item.CompletedDurationSeconds : item.PlannedDurationSeconds;
            string metricText = FormatCompactMetric(displayActivity, activeMiles, activeSec);
            var pill = new Panel {
                Dock = DockStyle.Top,
                Height = 22,
                BackColor = isSelected ? palette.SelectionBg : palette.FormBg,
                Margin = new Padding(0, 2, 0, 0),
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = item
            };
            var stripe = new Panel { Dock = DockStyle.Left, Width = 3, BackColor = statusColor };
            var pic = new PictureBox {
                Image = WeeklyPlanManager.GetActivityIcon(displayActivity),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(5, 2),
                Size = new Size(16, 16),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            string pillLabel = string.IsNullOrEmpty(metricText)
            ? $"{displayActivity} ({item.WorkoutType})"
            : $"{metricText} � {item.WorkoutType}";
            var lbl = new Label {
                Text = pillLabel,
                Font = pillRegularFont,
                ForeColor = isSelected && palette.WhiteSelectionText ? Color.White : palette.TextFg,
                Location = new Point(23, 2),
                Size = new Size(150, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };
            string focusDetail = string.IsNullOrWhiteSpace(item.Title) ? string.Empty : $"\nFocus: {item.Title.Trim()}";
            string tipText = $"{displayActivity} [{item.Status}] � {item.WorkoutType}\n" +
            $"Plan: {FormatCompactMetric(displayActivity, item.PlannedDistanceMiles, item.PlannedDurationSeconds)}\n" +
            $"Done: {FormatCompactMetric(displayActivity, item.CompletedDistanceMiles, item.CompletedDurationSeconds)}" +
            focusDetail;

            foreach(Control c in new Control[] { pill, pic, lbl })
                cellToolTip.SetToolTip(c, tipText);

            var pillMenu = new ContextMenuStrip();
            pillMenu.Items.Add("Copy Workout (Ctrl+C)", null, (s, e) => {
                LoadEntryIntoEditor(item, deferRefresh: true);
                copiedEntry = item;
                UpdateClipboardBadge();
            });
            pillMenu.Items.Add("Duplicate on This Date", null, (s, e) => {
                var dup = WeeklyPlanManager.CloneEntryToDate(item, item.Date);
                planEntries.Add(dup);
                LoadEntryIntoEditor(dup, deferRefresh: true);
                MarkDirty();
            });
            pillMenu.Items.Add(new ToolStripSeparator());
            pillMenu.Items.Add("Delete Workout (Del)", null, (s, e) => {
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
                        UpdateSelectionHighlight();
                    }

                    pill.DoDragDrop(toDrag, DragDropEffects.Move);
                }
            }

            void OnMouseUp(object? s, MouseEventArgs e) {
                dragCandidateEntry = null;

                if(e.Button == MouseButtons.Left) {
                    bool isShift = (Control.ModifierKeys & Keys.Shift) == Keys.Shift, isCtrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;
                    if(isShift || isCtrl) {
                        if(isShift && rangeAnchorEntry != null) {
                            DateTime mEnd = currentMonthFirst.AddMonths(1).AddDays(-1);
                            var ordered = planEntries.Where(p => p.Date.Date >= currentMonthFirst && p.Date.Date <= mEnd).OrderBy(p => p.Date.Date).ToList();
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
                        if(selectedEntry != null)
                            selectedDate = selectedEntry.Date.Date;
                        btnUpdateSession.Enabled = selectedEntryIds.Count == 1 && selectedEntry != null;
                        btnRemoveSession.Enabled = selectedEntryIds.Count > 0;
                        btnRemoveSession.Text = selectedEntryIds.Count > 1 ? $"Remove ({selectedEntryIds.Count})" : "Remove Selected";
                        UpdateSelectionHighlight();
                    }
                    else {
                        rangeAnchorEntry = item;
                        selectedEntryIds.Clear();
                        selectedEntryIds.Add(item.Id);
                        LoadEntryIntoEditor(item, deferRefresh: false);
                    }
                    btnSave.Focus();
                }
            }

            foreach(Control ctrl in new Control[] { pill, stripe, pic, lbl }) {
                ctrl.ContextMenuStrip = pillMenu;
                ctrl.MouseDown += OnMouseDown;
                ctrl.MouseMove += OnMouseMove;
                ctrl.MouseUp += OnMouseUp;
            }

            pill.Controls.AddRange(new Control[] { stripe, pic, lbl });
            return pill;
        }

        /// <summary>
        /// Executes the FormatCompactMetric operation.
        /// </summary>
        /// <param name="activity">The activity parameter.</param>
        /// <param name="miles">The miles parameter.</param>
        /// <param name="seconds">The seconds parameter.</param>
        /// <returns>The result of FormatCompactMetric.</returns>
        private string FormatCompactMetric(string activity, double miles, double seconds) {
            if(miles > 0) {
                if(activity.Contains("Swim", StringComparison.OrdinalIgnoreCase)) {
                    double swimVal = miles * (isMetric ? WeeklyPlanManager.MetersPerMile : WeeklyPlanManager.YardsPerMile);
                    return $"{swimVal:N0} {(isMetric ? "m" : "yd")}";
                }
                double distVal = miles * (isMetric ? WeeklyPlanManager.MilesToKm : 1.0);
                return $"{distVal:F1} {(isMetric ? "km" : "mi")}";
            }

            if(seconds > 0) {
                TimeSpan ts = TimeSpan.FromSeconds(seconds);
                return $"{(int)ts.TotalHours}h{ts.Minutes:D2}m";
            }

            return "--";
        }

        /// <summary>
        /// Executes the UpdateEditorUnitLabels operation.
        /// </summary>
        private void UpdateEditorUnitLabels() {
            bool isSwim = (cmbActivity.SelectedItem?.ToString() ?? "").Contains("Swim", StringComparison.OrdinalIgnoreCase);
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
                selectedEntry = entry;
                rangeAnchorEntry = entry;
                selectedEntryIds.Clear();
                selectedEntryIds.Add(entry.Id);
                btnRemoveSession.Text = "Remove Selected";
                ;
                selectedDate = entry.Date.Date;
                lblSelectedDateValue.Text = $"{selectedDate:ddd MM/dd/yyyy}";
                string normalized = WeeklyPlanManager.NormalizeActivityLabel(entry.Sport);
                int actIdx = cmbActivity.Items.IndexOf(normalized);

                if(cmbActivity.Items.Count > 0)
                    cmbActivity.SelectedIndex = actIdx >= 0 ? actIdx : 0;

                UpdateEditorUnitLabels();
                int typeIdx = cmbWorkoutType.Items.IndexOf(entry.WorkoutType);

                if(cmbWorkoutType.Items.Count > 0)
                    cmbWorkoutType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;

                txtFocus.Text = entry.Title;
                numPlanDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(normalized, entry.PlannedDistanceMiles, isMetric), numPlanDist.Minimum, numPlanDist.Maximum);
                TimeSpan pTime = TimeSpan.FromSeconds(Math.Max(0, entry.PlannedDurationSeconds));
                numPlanHours.Value = Math.Clamp((int)pTime.TotalHours, 0, 100);
                numPlanMins.Value = Math.Clamp(pTime.Minutes, 0, 59);
                numPlanSecs.Value = Math.Clamp(pTime.Seconds, 0, 59);
                numDoneDist.Value = Math.Clamp(WeeklyPlanManager.MilesToDisplay(normalized, entry.CompletedDistanceMiles, isMetric), numDoneDist.Minimum, numDoneDist.Maximum);
                TimeSpan dTime = TimeSpan.FromSeconds(Math.Max(0, entry.CompletedDurationSeconds));
                numDoneHours.Value = Math.Clamp((int)dTime.TotalHours, 0, 100);
                numDoneMins.Value = Math.Clamp(dTime.Minutes, 0, 59);
                numDoneSecs.Value = Math.Clamp(dTime.Seconds, 0, 59);
                int statusIdx = cmbStatus.Items.IndexOf(entry.Status);

                if(cmbStatus.Items.Count > 0)
                    cmbStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;

                btnUpdateSession.Enabled = true;
                btnRemoveSession.Enabled = true;

                if(deferRefresh && IsHandleCreated)
                    BeginInvoke(new Action(RefreshCalendar));
                else
                    UpdateSelectionHighlight();
            }
            finally {
                isInitializing = false;
            }
        }

        /// <summary>
        /// Executes the AddNewSession operation.
        /// </summary>
        private void AddNewSession() {
            string activity = cmbActivity.SelectedItem?.ToString() ?? "Run";
            double planSec = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            double doneSec = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            double doneMiles = WeeklyPlanManager.DisplayToMiles(activity, numDoneDist.Value, isMetric);
            var entry = new PlannedWorkoutEntry {
                Date = selectedDate.Date,
                Sport = activity,
                WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy",
                Title = txtFocus.Text.Trim(),
                PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numPlanDist.Value, isMetric),
                PlannedDurationSeconds = planSec,
                CompletedDistanceMiles = doneMiles,
                CompletedDurationSeconds = doneSec,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Planned",
                IsManualCompletionOverride = doneMiles > 0 || doneSec > 0
            };
            planEntries.Add(entry);

            if(!entry.IsManualCompletionOverride)
                AutoMatchVisibleMonth(overwriteManual: false);

            ClearEditor(selectedDate);
            RefreshCalendar();
            MarkDirty();
        }

        /// <summary>
        /// Executes the UpdateSelectedSession operation.
        /// </summary>
        private void UpdateSelectedSession() {
            if(selectedEntry == null)
                return;

            string activity = cmbActivity.SelectedItem?.ToString() ?? "Run";
            selectedEntry.Date = selectedDate.Date;
            selectedEntry.Sport = activity;
            selectedEntry.WorkoutType = cmbWorkoutType.SelectedItem?.ToString() ?? "Easy";
            selectedEntry.Title = txtFocus.Text.Trim();
            selectedEntry.PlannedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numPlanDist.Value, isMetric);
            selectedEntry.PlannedDurationSeconds = ((double)numPlanHours.Value * 3600) + ((double)numPlanMins.Value * 60) + (double)numPlanSecs.Value;
            selectedEntry.CompletedDistanceMiles = WeeklyPlanManager.DisplayToMiles(activity, numDoneDist.Value, isMetric);
            selectedEntry.CompletedDurationSeconds = ((double)numDoneHours.Value * 3600) + ((double)numDoneMins.Value * 60) + (double)numDoneSecs.Value;
            selectedEntry.Status = cmbStatus.SelectedItem?.ToString() ?? "Planned";
            selectedEntry.IsManualCompletionOverride = selectedEntry.CompletedDistanceMiles > 0 || selectedEntry.CompletedDurationSeconds > 0 || selectedEntry.Status != "Planned";

            if(!selectedEntry.IsManualCompletionOverride)
                AutoMatchVisibleMonth(overwriteManual: false);

            ClearEditor(selectedDate);
            RefreshCalendar();
            MarkDirty();
        }

        /// <summary>
        /// Creates the borderless drag-and-drop Trash Bin target for deleting selected workout pills.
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
            cellToolTip.SetToolTip(bin, "Drag selected workouts into the Trash Bin to delete");
            return bin;
        }

        /// <summary>
        /// Removes all currently selected planned workout sessions and clears the editor.
        /// </summary>
        private void RemoveSelectedSession() {
            var toRemove = planEntries.Where(p => selectedEntryIds.Contains(p.Id) || (selectedEntry != null && p.Id == selectedEntry.Id)).ToList();

            if(toRemove.Count == 0)
                return;

            DateTime removedDate = toRemove[0].Date;

            foreach(var entry in toRemove)
                planEntries.Remove(entry);

            ClearEditor(removedDate);

            if(IsHandleCreated)
                BeginInvoke(new Action(RefreshCalendar));
            else
                RefreshCalendar();

            MarkDirty();
        }

        /// <summary>
        /// Executes the ClearEditor operation.
        /// </summary>
        /// <param name="targetDate">The targetDate parameter.</param>
        private void ClearEditor(DateTime targetDate) {
            selectedEntry = null;
            selectedDate = targetDate.Date;
            lblSelectedDateValue.Text = $"{selectedDate:ddd MM/dd/yyyy}";

            if(cmbActivity.Items.Count > 0)
                cmbActivity.SelectedIndex = 0;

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
        /// Updates the top toolbar clipboard indicator whenever a workout pill is copied.
        /// </summary>
        private void UpdateClipboardBadge() {
            if(copiedEntry == null) {
                lblClipboardStatus.Text = "Clipboard: Empty";
                lblClipboardStatus.ForeColor = palette.MutedFg;
            }
            else {
                string act = WeeklyPlanManager.NormalizeActivityLabel(copiedEntry.Sport);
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
