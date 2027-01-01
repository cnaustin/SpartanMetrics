// ============================================================================
// File:        AddRaceForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Editable dialog fields and constructor for adding and editing target races.
// ============================================================================
using System;
using System.Drawing;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Editable dialog for adding, editing, and removing target races.
    /// </summary>
    internal sealed partial class AddRaceForm : Form {
        private const double MilesToKm = 1.609344;
        private readonly WorkoutDataStore dataStore;
        private readonly ThemePalette palette;
        private readonly bool isMetric;
        private TargetRaceEntry? editingRace;
        private bool isInitializing;
        private bool hasUnsavedChanges;
        private string sortColumn = "Date";
        private bool sortAscending = true;
        private readonly DataGridView dgvRaces = new();
        private readonly TextBox txtRaceName = new() { Width = 200 };
        private readonly ComboBox cmbEvent = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
        private readonly DateTimePicker dtpRaceDate = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy", Width = 112 };
        private readonly Label lblDist = new() { Text = "Distance:", AutoSize = true, Padding = new Padding(10, 6, 4, 0) };
        private readonly FlowLayoutPanel pnlDistanceInputs = new() { AutoSize = true, WrapContents = false, Margin = Padding.Empty, Padding = Padding.Empty };
        private readonly TextBox txtDist1 = new() { Width = 64 }, txtDist2 = new() { Width = 64 }, txtDist3 = new() { Width = 64 };
        private readonly Label lblGoal = new() { Text = "Goal (H:M:S):", AutoSize = true, Padding = new Padding(0, 6, 4, 0) };
        private readonly CheckBox chkFixedTime = new() { Text = "Fixed Time", AutoSize = true, Padding = new Padding(8, 4, 2, 0) };
        private readonly Label lblFixedTime = new() { Text = "Time (H):", AutoSize = true, Padding = new Padding(8, 6, 4, 0), Visible = false };
        private readonly NumericUpDown numFixedHrs = new() { Minimum = 0, Maximum = 200, Value = 0, Width = 48, Visible = false };
        private readonly CheckBox chkShowPast = new() { Text = "Show Past Races", AutoSize = true, Padding = new Padding(2, 4, 0, 0) };
        private readonly CheckBox chkRegistered = new() { Text = "Registered", AutoSize = true, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold), Padding = new Padding(8, 4, 4, 0) };
        private readonly TextBox txtWebsite = new() { Width = 280, PlaceholderText = "https://racewebsite.com" };
        private readonly Button btnOpenWebsite = new();
        private readonly NumericUpDown numHrs = new() { Minimum = 0, Maximum = 200, Value = 0, Width = 46 }, numMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 }, numSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 46 };
        private readonly Button btnAdd = new(), btnUpd = new(), btnClr = new(), btnRem = new(), btnSave = new(), btnClose = new(), btnCalcDist = new(), btnRouteMap = new(); private readonly ComboBox cmbState = new() { Width = 64, DropDownStyle = ComboBoxStyle.DropDown }, cmbFromState = new() { Width = 64, DropDownStyle = ComboBoxStyle.DropDown }, cmbCountry = new() { Width = 112, DropDownStyle = ComboBoxStyle.DropDown }; private readonly Label lblRaceState = new() { Text = "State:", AutoSize = true }, lblFromState = new() { Text = "State:", AutoSize = true }; private readonly TextBox txtCity = new() { Width = 120, PlaceholderText = "City" }, txtFromAddress = new() { Width = 175, PlaceholderText = "Street address" }, txtFromCity = new() { Width = 110, PlaceholderText = "City" }, txtDistFrom = new() { Width = 62, PlaceholderText = "Auto" }, txtZip = new() { Width = 74, PlaceholderText = "Zip" }, txtFromZip = new() { Width = 74, PlaceholderText = "Zip" };

        /// <summary>
        /// Initializes a new instance of the <see cref="AddRaceForm"/> dialog.
        /// </summary>
        /// <param name="store">The persisted <see cref="WorkoutDataStore"/>.</param>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="useMetric"><see langword="true"/> for Metric units; <see langword="false"/> for Imperial.</param>
        /// <param name="windowIcon">Optional window icon displayed in the title bar.</param>
        public AddRaceForm(WorkoutDataStore store, ThemePalette activePalette, bool useMetric = false, Icon? windowIcon = null) {
            dataStore = store;
            palette = activePalette;
            isMetric = useMetric;
            Text = "Add/View Races";

            if(windowIcon != null)
                Icon = windowIcon;

            Size = new Size(1480, 820);
            MinimumSize = new Size(1320, 700);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            RaceGoalsForm.ConfigureMondayCalendar(dtpRaceDate);
            FormHelpDialog.ApplyToForm(this);
            BuildLayout();
            ClearEditor();
            RefreshGrid();
            hasUnsavedChanges = false;
        }
    }
}

