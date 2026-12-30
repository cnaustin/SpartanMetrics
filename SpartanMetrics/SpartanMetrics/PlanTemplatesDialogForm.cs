using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Interactive dialog for generating backward training templates and smart-rebalancing missed sessions.
    /// </summary>
    /// <summary>
    /// Represents PlanTemplatesDialogForm.
    /// </summary>
    public class PlanTemplatesDialogForm : Form {
        private readonly ComboBox cmbTemplate = new();
        private readonly DateTimePicker dtpRaceDate = new();
        private readonly DataGridView dgvPlan = new();
        private readonly System.Windows.Forms.Label lblSummary = new();
        private List<PlannedSessionItem> currentPlan = new();
        private readonly bool isMetric;

        /// <summary>
        /// Initializes or executes PlanTemplatesDialogForm.
        /// </summary>
        public PlanTemplatesDialogForm(bool isMetricUnits, Color panelBg, Color gridBg, Color textFg, Color headerBg, Color headerFg) {
            isMetric = isMetricUnits;
            Text = "SpartanMetrics - Training Plan Templates & Smart Rebalancing";
            Size = new Size(980, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = panelBg;
            ForeColor = textFg;
            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 4), BackColor = panelBg };
            cmbTemplate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemplate.Items.AddRange(new object[] { "Low-Mileage Ultra 4-Week Build", "Half-Ironman (70.3) 4-Week Prep", "Masters Recovery & Aerobic Base" });
            cmbTemplate.SelectedIndex = 0;
            cmbTemplate.Width = 220;
            dtpRaceDate.Format = DateTimePickerFormat.Short;
            dtpRaceDate.Value = DateTime.Today.AddDays(28);
            dtpRaceDate.Width = 105;
            var btnGen = new Button { Text = "Generate", Width = 85, BackColor = gridBg, ForeColor = textFg };
            btnGen.Click += (_, _) => GeneratePlan();
            var btnShift = new Button { Text = "Shift (+1d)", Width = 85, BackColor = gridBg, ForeColor = textFg };
            btnShift.Click += (_, _) => ShiftSelectedSession();
            var btnExport = new Button { Text = "Export .CSV", Width = 90, BackColor = gridBg, ForeColor = textFg };
            btnExport.Click += (_, _) => ExportCsv();
            var btnSavePlan = new Button { Text = "Save to My Plan", Width = 115, BackColor = gridBg, ForeColor = textFg };
            btnSavePlan.Click += (_, _) => {
                var existing = WeeklyPlanManager.Load();
                int added = 0;

                foreach(var s in currentPlan) {
                    if(existing.Any(e => e.Date.Date == s.Date.Date && e.Title == s.Title))
                        continue;
                    existing.Add(new PlannedWorkoutEntry { Date = s.Date.Date, Sport = s.Sport == "Race" ? "Run" : s.Sport, WorkoutType = s.Phase == "Race Day" ? "Race" : s.IsKeyEffort ? "Tempo / Key" : "Easy", Title = s.Title, PlannedDistanceMiles = s.DistanceMiles, Status = "Planned" });
                    added++;
                }

                WeeklyPlanManager.Save(existing);
                MessageBox.Show(this, $"Added {added} planned workouts to your Training Plan calendar.", "Saved to Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            var btnRemovePlan = new Button { Text = "Remove from Plan", Width = 125, BackColor = gridBg, ForeColor = textFg };
            btnRemovePlan.Click += (_, _) => {
                var existing = WeeklyPlanManager.Load();
                int removed = existing.RemoveAll(e => currentPlan.Any(s => e.Date.Date == s.Date.Date && e.Title == s.Title));
                WeeklyPlanManager.Save(existing);
                MessageBox.Show(this, $"Removed {removed} matching workouts from your Training Plan calendar.", "Removed from Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            topBar.Controls.AddRange(new Control[] { cmbTemplate, new System.Windows.Forms.Label { Text = "A-Race:", AutoSize = true, Margin = new Padding(6, 6, 2, 0) }, dtpRaceDate, btnGen, btnShift, btnExport, btnSavePlan, btnRemovePlan });
            var btnClose = new Button { Text = "Close", Width = 80, BackColor = gridBg, ForeColor = textFg };
            btnClose.Click += (_, _) => Close();
            CancelButton = btnClose;
            topBar.Controls.Add(btnClose);
            FormHelpDialog.ApplyToForm(this);
            lblSummary.Dock = DockStyle.Bottom;
            lblSummary.Height = 28;
            lblSummary.Padding = new Padding(10, 5, 10, 4);
            lblSummary.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvPlan.Dock = DockStyle.Fill;
            dgvPlan.ReadOnly = true;
            dgvPlan.AllowUserToAddRows = false;
            dgvPlan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlan.BackgroundColor = gridBg;
            dgvPlan.DefaultCellStyle.BackColor = gridBg;
            dgvPlan.DefaultCellStyle.ForeColor = textFg;
            dgvPlan.DefaultCellStyle.SelectionBackColor = headerBg;
            dgvPlan.DefaultCellStyle.SelectionForeColor = headerFg;
            dgvPlan.EnableHeadersVisualStyles = false;
            dgvPlan.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
            dgvPlan.ColumnHeadersDefaultCellStyle.ForeColor = headerFg;
            Controls.AddRange(new Control[] { dgvPlan, topBar, lblSummary });
            FormHelpDialog.ApplyToForm(this);
            GeneratePlan();
        }

        /// <summary>
        /// Executes the <c>GeneratePlan</c> operation.
        /// </summary>
        private void GeneratePlan() {
            currentPlan = TrainingPlanTemplateEngine.GenerateFromTemplate(cmbTemplate.SelectedItem?.ToString() ?? "Ultra", dtpRaceDate.Value);
            BindGrid();
        }

        /// <summary>
        /// Executes the <c>ShiftSelectedSession</c> operation.
        /// </summary>
        private void ShiftSelectedSession() {
            if(dgvPlan.CurrentRow == null || dgvPlan.CurrentRow.Index >= currentPlan.Count)
                return;

            var item = currentPlan[dgvPlan.CurrentRow.Index];
            currentPlan = TrainingPlanTemplateEngine.SmartRebalanceSession(currentPlan, item, item.Date.AddDays(1));
            BindGrid();
        }

        /// <summary>
        /// Executes the <c>BindGrid</c> operation.
        /// </summary>
        private void BindGrid() {
            string u = isMetric ? "km" : "mi";
            double totalDist = currentPlan.Sum(p => isMetric ? p.DistanceMiles * 1.609344 : p.DistanceMiles);
            dgvPlan.DataSource = currentPlan.Select(p => new { Date = p.Date.ToString("ddd yyyy-MM-dd"), p.Phase, p.Sport, p.Title, Distance = $"{(isMetric ? p.DistanceMiles * 1.609344 : p.DistanceMiles):F1} {u}", Key = p.IsKeyEffort ? "Yes" : "Easy", p.Notes }).ToList();
            lblSummary.Text = $"4-Week Planned Sessions: {currentPlan.Count} | Total Volume: {totalDist:F1} {u} | Key Efforts: {currentPlan.Count(p => p.IsKeyEffort)}";
        }

        /// <summary>
        /// Executes the <c>ExportCsv</c> operation.
        /// </summary>
        private void ExportCsv() {
            using var sfd = new SaveFileDialog { Filter = "CSV Plan (*.csv)|*.csv", FileName = $"SpartanMetrics_Plan_{dtpRaceDate.Value:yyyyMMdd}.csv" };

            if(sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var lines = new List<string> { "Date,Phase,Sport,Title,DistanceMiles,IsKeyEffort,Notes" };
            lines.AddRange(currentPlan.Select(p => $"{p.Date:yyyy-MM-dd},\"{p.Phase}\",\"{p.Sport}\",\"{p.Title}\",{p.DistanceMiles:F2},{p.IsKeyEffort},\"{p.Notes}\""));
            File.WriteAllLines(sfd.FileName, lines);
        }
    }
}

