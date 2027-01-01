// ============================================================================
// File:        CalendarForm.Actions.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/30/2026
// Description: UI layout, GDI+ calendar rendering, and CRUD logic for
//              CalendarForm.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Implements UI construction, custom GDI+ month grid rendering, and agenda
    /// management for <see cref="CalendarForm"/>.
    /// </summary>
    internal sealed partial class CalendarForm {

        /// <summary>
        /// Builds the themed banner, dual-card split workspace, and rounded-pill bottom action bar.
        /// </summary>
        private void BuildUi() {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = palette.FormBg };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            var banner = new Panel { Dock = DockStyle.Fill, BackColor = palette.HeaderBg };
            banner.Controls.Add(new Label { Text = "LIFE  \u2022  TRAINING  \u2022  RACING", Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 13) });
            root.Controls.Add(banner, 0, 0);

            var ws = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12, 10, 12, 6), BackColor = palette.FormBg };
            ws.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70f));
            ws.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));

            var left = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(12), Margin = new Padding(0, 0, 6, 0) };
            left.Paint += (_, e) => {
                using var p = new Pen(palette.GridColor);
                e.Graphics.DrawRectangle(p, 0, 0, left.Width - 1, left.Height - 1);
            };

            var lTbl = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = palette.CardBg };
            lTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            lTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            lTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var nav = new Panel { Dock = DockStyle.Fill };
            lblMonth.AutoSize = false;
            lblMonth.Size = new Size(290, 36);
            lblMonth.Location = new Point(0, 0);
            lblMonth.Paint += (_, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.Clear(palette.CardBg); string[] parts = (lblMonth.Text ?? "").Split(' '); string mName = parts.Length > 0 ? parts[0].ToUpperInvariant() : ""; string yr = parts.Length > 1 ? parts[1] : ""; using var bar = new SolidBrush(palette.PrimaryAccent); e.Graphics.FillRectangle(bar, 0, 6, 4, 22); using var mf = new Font("Segoe UI", 12.5f, FontStyle.Bold); using var mb = new SolidBrush(palette.TextFg); e.Graphics.DrawString(mName, mf, mb, 10, 4); float mw = e.Graphics.MeasureString(mName, mf).Width; var yrRect = new RectangleF(14 + mw, 6, 52, 22); using var yp = RoundRect(yrRect, 11f); using var yb = new SolidBrush(Color.FromArgb(32, palette.PrimaryAccent)); e.Graphics.FillPath(yb, yp); using var ypen = new Pen(palette.PrimaryAccent, 1.2f); e.Graphics.DrawPath(ypen, yp); using var yf = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold); using var ytb = new SolidBrush(palette.PrimaryAccent); e.Graphics.DrawString(yr, yf, ytb, yrRect, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }); };

            var btnLastWk = new Button { Text = "Last Workout", Width = 96, Height = 28 };
            FlatBtn(btnLastWk, Color.FromArgb(13, 148, 136), Color.White);
            btnLastWk.Click += (_, _) => { if(workouts.Count > 0) { selectedDate = workouts.Max(w => w.Date).Date; displayedMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1); ClearEd(); RefreshAll(); } };
            var navBtns = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
            FlatBtn(btnPrev, Color.FromArgb(71, 85, 105), Color.White);
            FlatBtn(btnToday, palette.PrimaryAccent, Color.White);
            FlatBtn(btnNext, Color.FromArgb(71, 85, 105), Color.White);
            RaceGoalsForm.ConfigureMondayCalendar(dtpJumpDate);
            dtpJumpDate.Margin = new Padding(4, 2, 4, 0);
            dtpJumpDate.ValueChanged += (_, _) => { if(isSyncingJumpDate) return; selectedDate = dtpJumpDate.Value.Date; displayedMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1); ClearEd(); RefreshAll(); };
            navBtns.Controls.AddRange(new Control[] { dtpJumpDate, btnPrev, btnToday, btnLastWk, btnNext });
            nav.Controls.Add(lblMonth);
            nav.Controls.Add(navBtns);
            lTbl.Controls.Add(nav, 0, 0);

            var flt = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            chkRaces.ForeColor = palette.TextFg;
            chkRaces.Font = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            chkRaces.Margin = new Padding(10, 4, 0, 0);
            chkWorkouts.ForeColor = palette.TextFg;
            chkWorkouts.Font = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            chkWorkouts.Margin = new Padding(8, 4, 0, 0);
            flt.Controls.AddRange(new Control[] { btnAll, btnErr, btnApt, btnChr, btnTrv, chkRaces, chkWorkouts });
            lTbl.Controls.Add(flt, 0, 1);

            typeof(Panel).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, pnlGrid, new object[] { true });
            lTbl.Controls.Add(pnlGrid, 0, 2);
            left.Controls.Add(lTbl);
            ws.Controls.Add(left, 0, 0);

            var right = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Padding = new Padding(12), Margin = new Padding(6, 0, 0, 0) };
            right.Paint += (_, e) => {
                using var p = new Pen(palette.GridColor);
                e.Graphics.DrawRectangle(p, 0, 0, right.Width - 1, right.Height - 1);
            };

            var rTbl = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = palette.CardBg };
            rTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            rTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 324));
            rTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var hdr = new Panel { Dock = DockStyle.Fill };
            lblAgenda.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblAgenda.ForeColor = palette.TextFg;
            lblAgenda.Location = new Point(0, 3);
            lblCount.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
            lblCount.ForeColor = palette.PrimaryAccent;
            lblCount.Dock = DockStyle.Right;
            hdr.Controls.Add(lblAgenda);
            hdr.Controls.Add(lblCount);
            rTbl.Controls.Add(hdr, 0, 0);

            var fTbl = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 5, ColumnCount = 2, Padding = new Padding(6), BackColor = palette.FormBg };
            fTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            fTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            fTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            fTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            fTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            fTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
            fTbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            cmbCat.Items.AddRange(new object[] { "Errand", "Appointment", "Chore", "Travel" });
            cmbCat.SelectedIndex = 0;
            cmbRec.Items.AddRange(new object[] { "None", "Weekly", "Bi-Weekly", "Monthly" });
            cmbRec.SelectedIndex = 0;
            txtTitle.Dock = DockStyle.Fill;
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.AcceptsReturn = true;

            fTbl.Controls.Add(FldLbl("Title:"), 0, 0);
            fTbl.Controls.Add(txtTitle, 1, 0);

            var ct = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0) };
            chkAllDay.ForeColor = palette.TextFg;
            chkAllDay.Margin = new Padding(8, 4, 6, 0);
            ct.Controls.AddRange(new Control[] { cmbCat, chkAllDay, dtpTime });
            fTbl.Controls.Add(FldLbl("Category:"), 0, 1);
            fTbl.Controls.Add(ct, 1, 1);
            fTbl.Controls.Add(FldLbl("Repeat:"), 0, 2);
            fTbl.Controls.Add(cmbRec, 1, 2);
            fTbl.Controls.Add(FldLbl("Notes:"), 0, 3);
            fTbl.Controls.Add(txtNotes, 1, 3);

            var acts = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 3, 0, 0) };
            FlatBtn(btnAdd, palette.PrimaryAccent, Color.White);
            FlatBtn(btnUpd, palette.PrimaryAccent, Color.White);
            FlatBtn(btnClr, palette.PrimaryAccent, Color.White);
            FlatBtn(btnRem, palette.PrimaryAccent, Color.White);
            acts.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnClr, btnRem });
            fTbl.Controls.Add(acts, 0, 4);
            fTbl.SetColumnSpan(acts, 2);
            rTbl.Controls.Add(fTbl, 0, 1);

            var lHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
            var lBot = new Panel { Dock = DockStyle.Bottom, Height = 36, Padding = new Padding(0, 4, 0, 0) };
            FlatBtn(btnDone, palette.PrimaryAccent, Color.White);
            btnDone.Dock = DockStyle.Left;
            lBot.Controls.Add(btnDone);
            lstItems.Dock = DockStyle.Fill;
            lstItems.BackColor = palette.FormBg;
            lstItems.ForeColor = palette.TextFg;
            lHost.Controls.Add(lstItems);
            lHost.Controls.Add(lBot);
            rTbl.Controls.Add(lHost, 0, 2);

            right.Controls.Add(rTbl);
            ws.Controls.Add(right, 1, 0);
            root.Controls.Add(ws, 0, 1);

            var bot = new Panel { Dock = DockStyle.Fill, BackColor = palette.FormBg, Padding = new Padding(12, 6, 16, 8) };
            var fRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
            PillBtn(btnHelp, Color.FromArgb(217, 119, 6));
            PillBtn(btnSave, Color.FromArgb(22, 163, 74));
            PillBtn(btnClose, Color.FromArgb(71, 85, 105));
            fRight.Controls.AddRange(new Control[] { btnHelp, new Label { Width = 8 }, btnSave, new Label { Width = 8 }, btnClose });
            bot.Controls.Add(fRight);
            root.Controls.Add(bot, 0, 2);
            Controls.Add(root);
        }

        private void WireEvents() {
            btnPrev.Click += (_, _) => { displayedMonth = displayedMonth.AddMonths(-1); RefreshAll(); };
            btnNext.Click += (_, _) => { displayedMonth = displayedMonth.AddMonths(1); RefreshAll(); };
            btnToday.Click += (_, _) => { selectedDate = DateTime.Today; displayedMonth = new(selectedDate.Year, selectedDate.Month, 1); ClearEd(); RefreshAll(); };
            btnAll.Click += (_, _) => { activeFilter = "All"; RefreshAll(); };
            btnErr.Click += (_, _) => { activeFilter = "Errand"; RefreshAll(); };
            btnApt.Click += (_, _) => { activeFilter = "Appointment"; RefreshAll(); };
            btnChr.Click += (_, _) => { activeFilter = "Chore"; RefreshAll(); };
            btnTrv.Click += (_, _) => { activeFilter = "Travel"; RefreshAll(); };
            chkWorkouts.CheckedChanged += (_, _) => { showWorkouts = chkWorkouts.Checked; RefreshAll(); };
            chkRaces.CheckedChanged += (_, _) => { showRaces = chkRaces.Checked; RefreshAll(); };
            chkAllDay.CheckedChanged += (_, _) => dtpTime.Enabled = !chkAllDay.Checked;
            pnlGrid.Paint += PaintGrid;
            pnlGrid.MouseMove += (_, e) => { var h = HitDate(e.Location); if(h != hoveredDate) { hoveredDate = h; pnlGrid.Invalidate(); } };
            pnlGrid.MouseLeave += (_, _) => { hoveredDate = null; pnlGrid.Invalidate(); };
            pnlGrid.MouseClick += (_, e) => { var h = HitDate(e.Location); if(h.HasValue) { selectedDate = h.Value; displayedMonth = new(selectedDate.Year, selectedDate.Month, 1); ClearEd(); RefreshAll(); } };
            lstItems.MeasureItem += (_, e) => { if(e.Index >= 0) e.ItemHeight = (lstItems.Items[e.Index] is CalendarItemEntry it && !string.IsNullOrWhiteSpace(it.Notes)) ? 68 : 40; };
            lstItems.DrawItem += DrawAgendaItem;
            lstItems.SelectedIndexChanged += (_, _) => {
                if(lstItems.SelectedItem is CalendarItemEntry it) {
                    bool hadDraftNotes = editingItem == null && !string.IsNullOrWhiteSpace(txtNotes.Text);
                    bool hadDraftTitle = editingItem == null && !string.IsNullOrWhiteSpace(txtTitle.Text);
                    editingItem = it;

                    if(!hadDraftTitle)
                        txtTitle.Text = it.Title;

                    cmbCat.SelectedItem = it.Category;
                    chkAllDay.Checked = it.IsAllDay;
                    dtpTime.Value = DateTime.Today.Add(it.TimeOfDay);
                    cmbRec.SelectedItem = it.Recurrence;

                    if(!hadDraftNotes)
                        txtNotes.Text = it.Notes;
                }
                else
                    editingItem = null;

                btnUpd.Enabled = btnRem.Enabled = btnDone.Enabled = editingItem != null;
            };
            lstItems.DoubleClick += (_, _) => ToggleDone();
            btnAdd.Click += (_, _) => AddItem();
            btnUpd.Click += (_, _) => UpdItem();
            btnClr.Click += (_, _) => ClearEd();
            btnRem.Click += (_, _) => RemItem();
            btnDone.Click += (_, _) => ToggleDone();
            btnHelp.Click += (_, _) => FormHelpDialog.Show(this, palette, "Life, Training & Racing Calendar Help", "LIFE  \u2022  TRAINING  \u2022  RACING  \u2022  QUICK GUIDE", "OVERVIEW\nManage personal errands, appointments, recurring chores, and travel plans alongside your completed workouts and upcoming target races.\n\nCALENDAR NAVIGATION & FILTERS\n• Month Navigation: Use < Prev, Today, Last Workout, and Next > to move across months or jump straight to your latest logged workout.\n• Category Filters: Click All, Errands, Appointments, Chores, or Travel to filter tasks on the grid and daily agenda.\n• Overlays: Toggle Show Races and Show Workouts to display scheduled target races and color-coded workouts (Swim, Bike, Run, Walk, Hike) on each day.\n\nMANAGING DAILY ITEMS\n• Add / Update / Clear / Remove: Fill in Title, Category, All Day or specific clock time, Repeat frequency (None, Weekly, Bi-Weekly, Monthly), and Notes, then click + Add. Select any existing item in the agenda list to edit and click Update, or click Remove.\n• Toggle Done: Select an agenda item and click Toggle Done (or double-click the item) to mark it completed with a checkmark and strikethrough.\n• Save vs. Close: Click Save to persist changes while keeping the calendar open; click Close when finished.\n\nEXAMPLES\n• Timed Appointment: Click 01/15/2027, enter Title 'Sports Massage', select Category 'Appointment', uncheck All Day, set 02:30 PM, and click + Add.\n• Recurring Weekly Chore: Enter Title 'Meal Prep & Hydration Mix', select Category 'Chore', set Repeat to 'Weekly', and click + Add.\n• Travel Itinerary: Enter Title 'PHX -> ATH Flight', select Category 'Travel', add flight/hotel details in Notes, and click + Add.\n• Marking Complete: Double-click 'Meal Prep & Hydration Mix' (or select it and click Toggle Done) to cross it off, then click Save.");
            btnSave.Click += (_, _) => {
                if(editingItem != null)
                    UpdItem();

                WorkoutHelper.Save(dataStore);
                hasUnsaved = false;
                lblCount.Text = "Saved ✓";
            };
            btnClose.Click += (_, _) => Close();
            KeyDown += (_, e) => { if(e.KeyCode == Keys.F1) { e.Handled = true; btnHelp.PerformClick(); } };
            FormClosing += (_, e) => { if(hasUnsaved && DialogResult != DialogResult.OK) { var r = MessageBox.Show(this, "Save calendar changes?", "Calendar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question); if(r == DialogResult.Yes) WorkoutHelper.Save(dataStore); else if(r == DialogResult.Cancel) e.Cancel = true; } };
        }

        private void RefreshAll() {
            plannedWorkouts = CalendarWorkoutScheduleHelper.LoadPlannedWorkouts();
            lblMonth.Text = displayedMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            isSyncingJumpDate = true;
            try {
                if(dtpJumpDate.Value.Date != selectedDate.Date)
                    dtpJumpDate.Value = selectedDate.Date;
            }
            finally { isSyncingJumpDate = false; }
            lblMonth.Invalidate();
            lblMonth.Invalidate();
            Chip(btnAll, activeFilter == "All", palette.PrimaryAccent);
            Chip(btnErr, activeFilter == "Errand", CatColor("Errand"));
            Chip(btnApt, activeFilter == "Appointment", CatColor("Appointment"));
            Chip(btnChr, activeFilter == "Chore", CatColor("Chore"));
            Chip(btnTrv, activeFilter == "Travel", CatColor("Travel"));
            pnlGrid.Invalidate();
            lblAgenda.Text = $"{selectedDate:MM/dd/yyyy}  •  {selectedDate:dddd}";
            lstItems.Items.Clear();

            if(showRaces)
                foreach(var r in dataStore.TargetRaces.Where(x => x.RaceDate.Date == selectedDate.Date))
                    lstItems.Items.Add(r);

            foreach(var i in GetItems(selectedDate))
                lstItems.Items.Add(i);

            if(showWorkouts)
                foreach(var w in workouts.Where(x => x.Date.Date == selectedDate.Date).OrderBy(x => x.Date))
                    lstItems.Items.Add(w);

            if(showWorkouts)
                foreach(var pw in CalendarWorkoutScheduleHelper.GetVisiblePlannedWorkoutsForDate(selectedDate, plannedWorkouts, workouts))
                    lstItems.Items.Add(pw);

            lblCount.Text = $"{lstItems.Items.Count} item{(lstItems.Items.Count == 1 ? "" : "s")}";

            if(editingItem == null) {
                var dayEntries = lstItems.Items.OfType<CalendarItemEntry>().ToList();

                if(dayEntries.Count == 1)
                    lstItems.SelectedItem = dayEntries[0];
            }
        }

        private void PaintGrid(object? sender, PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(palette.CardBg);
            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            int hh = 24;
            float cw = pnlGrid.Width / 7f, rh = (pnlGrid.Height - hh) / 6f;
            using var hf = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            using var hb = new SolidBrush(Color.FromArgb(148, 163, 184));

            for(int c = 0; c < 7; c++)
                g.DrawString(days[c], hf, hb, new RectangleF(c * cw, 2, cw, hh), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

            DateTime first = new(displayedMonth.Year, displayedMonth.Month, 1), start = first.AddDays(-(((int)first.DayOfWeek + 6) % 7));
            using var df = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
            using var pf = new Font("Segoe UI", 8f, FontStyle.Bold);

            for(int i = 0; i < 42; i++) {
                DateTime d = start.AddDays(i);
                bool inM = d.Month == displayedMonth.Month, isTod = d.Date == DateTime.Today, isSel = d.Date == selectedDate.Date;
                var r = new RectangleF((i % 7) * cw + 3, hh + (i / 7) * rh + 3, cw - 6, rh - 6);
                using var path = RoundRect(r, 7f);
                using var fb = new SolidBrush(isSel ? Color.FromArgb(38, palette.PrimaryAccent) : (hoveredDate == d.Date ? Color.FromArgb(20, palette.PrimaryAccent) : (inM ? palette.FormBg : palette.CardBg)));
                g.FillPath(fb, path);
                using var bp = new Pen(isSel ? palette.PrimaryAccent : (isTod ? Color.FromArgb(59, 130, 246) : palette.GridColor), (isSel || isTod) ? 1.7f : 1f);
                g.DrawPath(bp, path);
                using var nb = new SolidBrush(isTod ? palette.PrimaryAccent : (inM ? palette.TextFg : Color.FromArgb(148, 163, 184)));
                g.DrawString(d.Day.ToString(), df, nb, r.X + 7, r.Y + 5);
                float py = r.Y + 24;
                int drawn = 0, max = Math.Max(1, (int)((r.Height - 28) / 19));
                if(showRaces)
                    foreach(var rc in dataStore.TargetRaces.Where(x => x.RaceDate.Date == d.Date)) {
                        if(drawn++ >= max)
                            break;
                        DrawPill(g, pf, new RectangleF(r.X + 4, py, r.Width - 8, 17), RaceRegistrationHelper.FormatCalendarRacePillText(rc), RaceRegistrationHelper.GetCalendarRacePillColor(rc), false);
                        py += 19;
                    }
                foreach(var it in GetItems(d)) {
                    if(drawn++ >= max)
                        break;
                    DrawPill(g, pf, new RectangleF(r.X + 4, py, r.Width - 8, 17), it.Title, CatColor(it.Category), it.IsCompleted);
                    py += 19;
                }
                if(showWorkouts)
                    foreach(var w in workouts.Where(x => x.Date.Date == d.Date)) {
                        if(drawn++ >= max)
                            break;
                        string distTxt = CalendarWorkoutScheduleHelper.FormatDistance(w.Sport, w.DistanceMiles, isMetric, 1);
                        string lbl = !string.IsNullOrEmpty(distTxt) ? $"{ShortSport(w.Sport)}: {distTxt}" : ShortSport(w.Sport);
                        DrawPill(g, pf, new RectangleF(r.X + 4, py, r.Width - 8, 17), lbl, SportColor(w.Sport), false);
                        py += 19;
                    }
                if(showWorkouts)
                    foreach(var pw in CalendarWorkoutScheduleHelper.GetVisiblePlannedWorkoutsForDate(d, plannedWorkouts, workouts)) {
                        if(drawn++ >= max)
                            break;
                        DrawPill(g, pf, new RectangleF(r.X + 4, py, r.Width - 8, 17), CalendarWorkoutScheduleHelper.FormatGridPillText(pw, isMetric), SportColor(pw.Sport), false);
                        py += 19;
                    }
            }
        }

        private static void DrawPill(Graphics g, Font f, RectangleF r, string txt, Color c, bool done) {
            using var p = RoundRect(r, 4f);
            using var b = new SolidBrush(done ? Color.FromArgb(90, c) : c);
            g.FillPath(b, p);
            using var df = new Font(f.FontFamily, f.Size, done ? (FontStyle.Bold | FontStyle.Strikeout) : FontStyle.Bold);
            using var tb = new SolidBrush(Color.White);
            g.DrawString(txt, df, tb, new RectangleF(r.X + 4, r.Y, r.Width - 8, r.Height), new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center });
        }
        private DateTime? HitDate(Point pt) => pt.Y < 24 ? null : new DateTime(displayedMonth.Year, displayedMonth.Month, 1).AddDays(-(((int)new DateTime(displayedMonth.Year, displayedMonth.Month, 1).DayOfWeek + 6) % 7) + Math.Clamp((int)((pt.Y - 24) / ((pnlGrid.Height - 24) / 6f)), 0, 5) * 7 + Math.Clamp((int)(pt.X / (pnlGrid.Width / 7f)), 0, 6));
        private List<CalendarItemEntry> GetItems(DateTime d) => dataStore.CalendarItems.Where(i => (activeFilter == "All" || i.Category == activeFilter) && Occurs(i, d.Date)).OrderBy(i => i.IsAllDay ? 0 : 1).ThenBy(i => i.TimeOfDay).ToList();

        private static bool Occurs(CalendarItemEntry i, DateTime t) {
            DateTime s = i.Date.Date;

            if(t < s)
                return false;

            if(t == s)
                return true;

            int days = (t - s).Days;
            return i.Recurrence switch {
                "Weekly" => days % 7 == 0,
                "Bi-Weekly" => days % 14 == 0,
                "Monthly" => t.Day == Math.Min(s.Day, DateTime.DaysInMonth(t.Year, t.Month)),
                _ => false
            };
        }

        private void AddItem() {
            if(string.IsNullOrWhiteSpace(txtTitle.Text))
                return;

            dataStore.CalendarItems.Add(new CalendarItemEntry { Title = txtTitle.Text.Trim(), Category = cmbCat.Text, Date = selectedDate.Date, IsAllDay = chkAllDay.Checked, TimeOfDay = dtpTime.Value.TimeOfDay, Recurrence = cmbRec.Text, Notes = txtNotes.Text.Trim() });
            hasUnsaved = true;
            ClearEd();
            RefreshAll();
        }

        private void UpdItem() {
            if(editingItem == null)
                return;

            if(!string.IsNullOrWhiteSpace(txtTitle.Text))
                editingItem.Title = txtTitle.Text.Trim();

            editingItem.Category = cmbCat.Text;
            editingItem.IsAllDay = chkAllDay.Checked;
            editingItem.TimeOfDay = dtpTime.Value.TimeOfDay;
            editingItem.Recurrence = cmbRec.Text;
            editingItem.Notes = txtNotes.Text.Trim();
            hasUnsaved = true;
            ClearEd();
            RefreshAll();
        }

        private void RemItem() {
            if(editingItem == null)
                return;

            dataStore.CalendarItems.Remove(editingItem);
            hasUnsaved = true;
            ClearEd();
            RefreshAll();
        }

        private void ToggleDone() {
            if(lstItems.SelectedItem is CalendarItemEntry it) {
                it.IsCompleted = !it.IsCompleted;
                hasUnsaved = true;
                RefreshAll();
            }
        }

        private void ClearEd() {
            editingItem = null;
            txtTitle.Clear();
            cmbCat.SelectedIndex = 0;
            chkAllDay.Checked = false;
            dtpTime.Enabled = true;
            cmbRec.SelectedIndex = 0;
            txtNotes.Clear();
            lstItems.ClearSelected();
            btnUpd.Enabled = btnRem.Enabled = btnDone.Enabled = false;
        }

        private void DrawAgendaItem(object? sender, DrawItemEventArgs e) {
            if(e.Index < 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(palette.CardBg);
            e.Graphics.FillRectangle(bg, e.Bounds);
            var r = new RectangleF(e.Bounds.X + 2, e.Bounds.Y + 2, e.Bounds.Width - 6, e.Bounds.Height - 4);
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using var p = RoundRect(r, 6f);
            using var cb = new SolidBrush(sel ? Color.FromArgb(35, palette.PrimaryAccent) : palette.FormBg);
            e.Graphics.FillPath(cb, p);
            using var bp = new Pen(sel ? palette.PrimaryAccent : palette.GridColor);
            e.Graphics.DrawPath(bp, p);

            if(lstItems.Items[e.Index] is PlannedWorkoutEntry pw) {
                using var sb = new SolidBrush(SportColor(pw.Sport));
                e.Graphics.FillRectangle(sb, r.X + 5, r.Y + 6, 4, r.Height - 12);
                using var tf = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
                using var tb = new SolidBrush(palette.TextFg);
                e.Graphics.DrawString(CalendarWorkoutScheduleHelper.FormatAgendaText(pw, isMetric), tf, tb, r.X + 14, r.Y + 9);
                return;
            }

            if(lstItems.Items[e.Index] is WorkoutSummary wk) {
                using var sb = new SolidBrush(SportColor(wk.Sport));
                e.Graphics.FillRectangle(sb, r.X + 5, r.Y + 6, 4, r.Height - 12);
                using var tf = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
                using var tb = new SolidBrush(palette.TextFg);
                string distTxt = CalendarWorkoutScheduleHelper.FormatDistance(wk.Sport, wk.DistanceMiles, isMetric, 2);
                string dStr = !string.IsNullOrEmpty(distTxt) ? $"{distTxt} • " : "";
                e.Graphics.DrawString($"Workout: {ShortSport(wk.Sport)} ({dStr}{wk.Duration:hh\\:mm\\:ss})", tf, tb, r.X + 14, r.Y + 9);
                return;
            }

            if(lstItems.Items[e.Index] is TargetRaceEntry rc) {
                using var sb = new SolidBrush(RaceRegistrationHelper.GetCalendarRacePillColor(rc));
                e.Graphics.FillRectangle(sb, r.X + 5, r.Y + 6, 4, r.Height - 12);
                using var tb = new SolidBrush(palette.TextFg);
                using var tf = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
                e.Graphics.DrawString(RaceRegistrationHelper.FormatCalendarRaceAgendaText(rc), tf, tb, r.X + 14, r.Y + 9);
                return;
            }

            if(lstItems.Items[e.Index] is CalendarItemEntry it) {
                using var sb = new SolidBrush(CatColor(it.Category));
                e.Graphics.FillRectangle(sb, r.X + 5, r.Y + 6, 4, r.Height - 12);
                using var tf = new Font("Segoe UI Semibold", 9f, it.IsCompleted ? (FontStyle.Bold | FontStyle.Strikeout) : FontStyle.Bold);
                using var sf = new Font("Segoe UI", 8f);
                using var tb = new SolidBrush(it.IsCompleted ? Color.FromArgb(148, 163, 184) : palette.TextFg);
                using var mb = new SolidBrush(Color.FromArgb(148, 163, 184));
                e.Graphics.DrawString((it.IsCompleted ? "☑ " : "☐ ") + it.Title, tf, tb, r.X + 14, r.Y + 5);
                e.Graphics.DrawString(it.Category + " • " + (it.IsAllDay ? "All Day" : DateTime.Today.Add(it.TimeOfDay).ToString("h:mm tt")) + (it.Recurrence != "None" ? " • " + it.Recurrence : "") + (string.IsNullOrWhiteSpace(it.Notes) ? "" : " — " + it.Notes), sf, mb, r.X + 16, r.Y + 23);
            }
        }

        private void Chip(Button b, bool act, Color c) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = act ? c : palette.GridColor;
            b.BackColor = act ? c : Color.FromArgb(71, 85, 105);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
        }

        /// <summary>
        /// Normalizes verbose sport names to Swim, Bike, Run, Walk, or Hike.
        /// </summary>
        private static string ShortSport(string s) {
            string k = (s ?? "").ToLowerInvariant();

            if(k.Contains("swim"))
                return "Swim";

            if(k.Contains("cycl") || k.Contains("bik") || k.Contains("ride"))
                return "Bike";

            if(k.Contains("walk"))
                return "Walk";

            if(k.Contains("hik"))
                return "Hike";

            if(k.Contains("run"))
                return "Run";

            return s ?? string.Empty;
        }

        private static Color SportColor(string s) {
            string k = (s ?? "").ToLowerInvariant();

            if(k.Contains("swim"))
                return Color.FromArgb(2, 132, 199);

            if(k.Contains("cycl") || k.Contains("bik") || k.Contains("mtb"))
                return Color.FromArgb(234, 88, 12);

            if(k.Contains("walk") || k.Contains("hik") || k.Contains("trail"))
                return Color.FromArgb(101, 163, 13);

            if(k.Contains("strength") || k.Contains("weight") || k.Contains("gym"))
                return Color.FromArgb(147, 51, 234);

            if(k.Contains("row") || k.Contains("kayak"))
                return Color.FromArgb(8, 145, 178);

            return Color.FromArgb(13, 148, 136);
        }
        private static Color CatColor(string c) => c switch { "Appointment" => Color.FromArgb(59, 130, 246), "Chore" => Color.FromArgb(16, 185, 129), "Travel" => Color.FromArgb(139, 92, 246), _ => Color.FromArgb(245, 158, 11) };
        private Label FldLbl(string t) => new() { Text = t, AutoSize = true, ForeColor = palette.TextFg, Font = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold), Padding = new Padding(0, 5, 0, 0) };

        private static void FlatBtn(Button b, Color bg, Color fg) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = bg;
            b.ForeColor = fg;
            b.Font = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        private static void PillBtn(Button b, Color bg) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 9.25f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Resize += (_, _) => { using var p = RoundRect(new RectangleF(0, 0, b.Width, b.Height), b.Height / 2f); b.Region = new Region(p); };
        }

        private static GraphicsPath RoundRect(RectangleF b, float r) {
            float d = r * 2f;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}