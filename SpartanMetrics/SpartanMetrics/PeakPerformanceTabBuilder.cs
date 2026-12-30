using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Creates and manages the Peak Performance and PR Medals tab.
    /// </summary>
    public sealed class PeakPerformanceTabBuilder {
        private static readonly string IgnoredFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "ignored_pr_medals.json");
        private readonly DataGridView dgvMedals = new();
        private readonly ComboBox cmbWindowFilter = new();
        private readonly ComboBox cmbSportFilter = new();
        private List<PeakPerformanceRecord> cachedRecords = new();
        private IEnumerable<WorkoutSummary> lastWorkouts = Array.Empty<WorkoutSummary>();
        private bool lastIsMetric;
        private readonly Action<string>? onWorkoutSelected;

        /// <summary>
        /// Initializes the PR Medals tab inside the target tab control.
        /// </summary>
        /// <param name="targetTabControl">The parent tab control hosting the PR Medals tab.</param>
        /// <param name="workoutSelectedCallback">Optional callback invoked when a PR row is double-clicked.</param>
        public PeakPerformanceTabBuilder(TabControl targetTabControl, Action<string>? workoutSelectedCallback = null) {
            onWorkoutSelected = workoutSelectedCallback;
            BuildTab(targetTabControl);
        }

        /// <summary>
        /// Applies the active light or dark theme colors to the PR Medals tab and controls.
        /// </summary>
        /// <param name="panelBg">Panel background color.</param>
        /// <param name="gridBg">Grid background color.</param>
        /// <param name="textFg">Foreground text color.</param>
        /// <param name="headerBg">Header background color.</param>
        /// <param name="headerFg">Header text color.</param>
        public void ApplyTheme(Color panelBg, Color gridBg, Color textFg, Color headerBg, Color headerFg) {
            if(dgvMedals.Parent is TabPage tab) {
                tab.BackColor = panelBg;
                tab.ForeColor = textFg;

                foreach(Control c in tab.Controls)
                    if(c is FlowLayoutPanel b) {
                        b.BackColor = panelBg;
                        foreach(Control ch in b.Controls) {
                            ch.ForeColor = textFg;
                            if(ch is ComboBox cb) {
                                cb.BackColor = gridBg;
                                cb.ForeColor = textFg;
                            }
                            if(ch is Button btn) {
                                btn.BackColor = headerBg;
                                btn.ForeColor = headerFg;
                                btn.FlatStyle = FlatStyle.Flat;
                                btn.FlatAppearance.BorderColor = textFg;
                            }
                        }
                    }
            }

            dgvMedals.BackgroundColor = gridBg;
            dgvMedals.DefaultCellStyle.BackColor = gridBg;
            dgvMedals.DefaultCellStyle.ForeColor = textFg;
            dgvMedals.DefaultCellStyle.SelectionBackColor = headerBg;
            dgvMedals.DefaultCellStyle.SelectionForeColor = headerFg;
            dgvMedals.EnableHeadersVisualStyles = false;
            dgvMedals.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
            dgvMedals.ColumnHeadersDefaultCellStyle.ForeColor = headerFg;
        }

        /// <summary>
        /// Recomputes and refreshes the displayed personal record medals for the given workouts.
        /// </summary>
        /// <param name="workouts">The filtered workout collection.</param>
        /// <param name="isMetricUnits">True for metric units; false for imperial.</param>
        public void RefreshMedals(IEnumerable<WorkoutSummary> workouts, bool isMetricUnits = false) {
            lastWorkouts = workouts;
            lastIsMetric = isMetricUnits;
            var ignored = LoadIgnoredIds();
            cachedRecords = PerformanceAnalyticsEngine.ExtractPeakPerformances(workouts, DateTime.Today, isMetricUnits).Where(r => !ignored.Contains($"{r.WindowLabel}|{r.Category}|{r.WorkoutKey}")).ToList();
            ApplyFilters();
        }

        /// <summary>
        /// Gets or executes <c>LoadIgnoredIds</c>.
        /// </summary>
        private static HashSet<string> LoadIgnoredIds() => File.Exists(IgnoredFile) ? (JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(IgnoredFile)) ?? new()) : new();

        /// <summary>
        /// Gets or executes <c>SaveIgnoredIds</c>.
        /// </summary>
        private static void SaveIgnoredIds(HashSet<string> ids) {
            string dir = Path.GetDirectoryName(IgnoredFile) ?? string.Empty;

            if(!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(IgnoredFile, JsonSerializer.Serialize(ids));
        }

        /// <summary>
        /// Gets or executes <c>BuildTab</c>.
        /// </summary>
        private void BuildTab(TabControl targetTabControl) {
            var tab = new TabPage("PR Medals") { Name = "tabPeakPerformanceMedals", Padding = new Padding(8) };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36 };
            bar.Controls.Add(new System.Windows.Forms.Label { Text = "Window:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
            cmbWindowFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWindowFilter.Items.AddRange(new object[] { "All Windows", "All-Time", "Yearly", "90-Day" });
            cmbWindowFilter.SelectedIndex = 0;
            cmbWindowFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
            bar.Controls.Add(cmbWindowFilter);
            bar.Controls.Add(new System.Windows.Forms.Label { Text = "Sport:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
            cmbSportFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSportFilter.Items.AddRange(new object[] { "All Sports", "Run", "Ride", "Swim" });
            cmbSportFilter.SelectedIndex = 0;
            cmbSportFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
            bar.Controls.Add(cmbSportFilter);
            var btnDel = new Button { Text = "Delete Selected PR", Width = 145, Height = 26, Margin = new Padding(14, 1, 0, 0) };
            btnDel.Click += (_, _) => { if(dgvMedals.CurrentRow == null) return; string id = $"{dgvMedals.CurrentRow.Cells["WindowLabel"].Value}|{dgvMedals.CurrentRow.Cells["Category"].Value}|{dgvMedals.CurrentRow.Cells["WorkoutKey"].Value}"; var ignored = LoadIgnoredIds(); ignored.Add(id); SaveIgnoredIds(ignored); RefreshMedals(lastWorkouts, lastIsMetric); };
            bar.Controls.Add(btnDel);
            dgvMedals.Dock = DockStyle.Fill;
            dgvMedals.ReadOnly = true;
            dgvMedals.AllowUserToAddRows = false;
            dgvMedals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedals.CellDoubleClick += (_, e) => { if(e.RowIndex >= 0 && onWorkoutSelected != null) { string? key = dgvMedals.Rows[e.RowIndex].Cells["WorkoutKey"]?.Value?.ToString(); if(!string.IsNullOrEmpty(key)) onWorkoutSelected(key); } };
            tab.Controls.Add(dgvMedals);
            tab.Controls.Add(bar);
            targetTabControl.TabPages.Add(tab);
        }

        /// <summary>
        /// Gets or executes <c>ApplyFilters</c>.
        /// </summary>
        private void ApplyFilters() {
            string win = cmbWindowFilter.SelectedItem?.ToString() ?? "All Windows";
            string sport = cmbSportFilter.SelectedItem?.ToString() ?? "All Sports";
            dgvMedals.DataSource = cachedRecords.Where(r => win == "All Windows" || r.WindowLabel == win).Where(r => sport == "All Sports" || r.Sport.Contains(sport, StringComparison.OrdinalIgnoreCase)).Select(r => new { Medal = r.WindowLabel == "All-Time" ? "Gold (All-Time)" : r.WindowLabel == "Yearly" ? "Silver (Yearly)" : "Bronze (90-Day)", r.WindowLabel, r.Sport, r.Category, Record = r.FormattedValue, Achieved = r.AchievedDate.ToString("yyyy-MM-dd"), r.WorkoutKey }).ToList();
            var wkCol = dgvMedals.Columns["WorkoutKey"];

            if(wkCol != null)
                wkCol.Visible = false;
        }
    }
}

