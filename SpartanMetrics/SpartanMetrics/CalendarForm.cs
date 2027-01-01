// ============================================================================
// File:        CalendarForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/30/2026
// Description: Interactive monthly planner and daily checklist dialog for
//              managing personal errands, appointments, and chores.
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
    /// Displays an interactive monthly calendar grid and selected-day agenda for
    /// scheduling errands, appointments, and recurring chores.
    /// </summary>
    internal sealed partial class CalendarForm : Form {
        private readonly WorkoutDataStore dataStore;
        private readonly ThemePalette palette;
        private readonly List<WorkoutSummary> workouts;
        private List<PlannedWorkoutEntry> plannedWorkouts = new();
        private readonly bool isMetric;

        private DateTime displayedMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        private DateTime selectedDate = DateTime.Today;
        private DateTime? hoveredDate;
        private string activeFilter = "All";
        private bool showRaces = true;
        private bool showWorkouts = true;
        private bool hasUnsaved;
        private CalendarItemEntry? editingItem;

        private readonly Label lblMonth = new() { AutoSize = true };
        private readonly Label lblAgenda = new() { AutoSize = true };
        private readonly Label lblCount = new() { AutoSize = true };
        private readonly Panel pnlGrid = new() { Dock = DockStyle.Fill };
        private readonly ListBox lstItems = new() { DrawMode = DrawMode.OwnerDrawVariable, BorderStyle = BorderStyle.None, IntegralHeight = false };

        private readonly Button btnPrev = new() { Text = "< Prev", Width = 70, Height = 28 };
        private readonly Button btnToday = new() { Text = "Today", Width = 64, Height = 28 };
        private readonly Button btnNext = new() { Text = "Next >", Width = 70, Height = 28 };
        private readonly DateTimePicker dtpJumpDate = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy", Width = 112, Height = 28 };
        private bool isSyncingJumpDate;
        private readonly Button btnAll = new() { Text = "All", Width = 50, Height = 26 };
        private readonly Button btnErr = new() { Text = "Errands", Width = 72, Height = 26 };
        private readonly Button btnApt = new() { Text = "Appointments", Width = 98, Height = 26 };
        private readonly Button btnChr = new() { Text = "Chores", Width = 66, Height = 26 }, btnTrv = new() { Text = "Travel", Width = 62, Height = 26 };

        private readonly CheckBox chkRaces = new() { Text = "Show Races", Checked = true, AutoSize = true }, chkWorkouts = new() { Text = "Show Workouts", Checked = true, AutoSize = true };
        private readonly CheckBox chkAllDay = new() { Text = "All Day", Checked = false, AutoSize = true };
        private readonly TextBox txtTitle = new() { PlaceholderText = "Errand, appointment, or chore..." };
        private readonly TextBox txtNotes = new() { PlaceholderText = "Optional notes...", Multiline = true };
        private readonly ComboBox cmbCat = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 124 };
        private readonly ComboBox cmbRec = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 112 };
        private readonly DateTimePicker dtpTime = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "hh:mm tt", ShowUpDown = true, Width = 94, Enabled = true };

        private readonly Button btnAdd = new() { Text = "+ Add", Width = 76, Height = 30 };
        private readonly Button btnUpd = new() { Text = "Update", Width = 76, Height = 30, Enabled = false };
        private readonly Button btnClr = new() { Text = "Clear", Width = 68, Height = 30 };
        private readonly Button btnRem = new() { Text = "Remove", Width = 76, Height = 30, Enabled = false };
        private readonly Button btnDone = new() { Text = "Toggle Done", Width = 98, Height = 30, Enabled = false };

        private readonly Button btnHelp = new() { Text = "? Help", Width = 90, Height = 34 };
        private readonly Button btnSave = new() { Text = "Save", Width = 92, Height = 34 };
        private readonly Button btnClose = new() { Text = "Close", Width = 92, Height = 34 };

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarForm"/> class.
        /// </summary>
        /// <param name="store">The loaded <see cref="WorkoutDataStore"/> containing saved items and races.</param>
        /// <param name="pal">The active <see cref="ThemePalette"/> colors.</param>
        /// <param name="workoutList">The optional collection of workouts to display on the calendar.</param>
        /// <param name="metric">True to display distances in kilometers; false for miles.</param>
        /// <param name="icon">The optional window icon.</param>
        public CalendarForm(WorkoutDataStore store, ThemePalette pal, IEnumerable<WorkoutSummary>? workoutList = null, bool metric = false, Icon? icon = null) {
            dataStore = store;
            palette = pal;
            workouts = workoutList?.ToList() ?? new List<WorkoutSummary>();
            plannedWorkouts = CalendarWorkoutScheduleHelper.LoadPlannedWorkouts();
            isMetric = metric;
            Text = "Life, Training & Racing Calendar";
            Size = new Size(1580, 960);
            MinimumSize = new Size(1340, 820);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            KeyPreview = true;

            if(icon != null)
                Icon = icon;

            BuildUi();
            WireEvents();
            RefreshAll();
        }
    }
}