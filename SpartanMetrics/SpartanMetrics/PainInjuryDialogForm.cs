using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Dialog window for logging and reviewing anatomical soreness and injury entries.
    /// </summary>
    public class PainInjuryDialogForm : Form {
        private static readonly string PainLogFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "pain_injury_log.json");
        private readonly PainBodyMapControl bodyMapControl = new();
        private readonly System.Windows.Forms.Label lblSelectedRegion = new();
        private readonly DateTimePicker dtpLogDate = new();
        private readonly TrackBar trkSeverity = new();
        private readonly System.Windows.Forms.Label lblSeverityValue = new();
        private readonly TextBox txtNotes = new();
        private readonly DataGridView dgvHistory = new();

        /// <summary>
        /// Gets the active list of logged anatomical pain entries.
        /// </summary>
        public List<PainLogEntry> Entries {
            get; private set;
        }

        /// <summary>
        /// Initializes the Pain and Injury Body Map dialog and loads saved entries.
        /// </summary>
        public PainInjuryDialogForm() {
            Entries = LoadPainEntries();
            BuildLayout();
            FormHelpDialog.ApplyToForm(this);
            RefreshView();
        }

        /// <summary>
        /// Loads persisted anatomical pain entries ordered by most recent date.
        /// </summary>
        /// <returns>A list of logged pain entries.</returns>
        public static List<PainLogEntry> LoadPainEntries() {
            if(!File.Exists(PainLogFilePath))
                return new List<PainLogEntry>();

            var list = JsonSerializer.Deserialize<List<PainLogEntry>>(File.ReadAllText(PainLogFilePath)) ?? new();
            return list.OrderByDescending(e => e.Date).ToList();
        }

        /// <summary>
        /// Gets or executes <c>SavePainEntries</c>.
        /// </summary>
        private static void SavePainEntries(IEnumerable<PainLogEntry> entries) {
            string dir = Path.GetDirectoryName(PainLogFilePath) ?? string.Empty;

            if(!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(PainLogFilePath, JsonSerializer.Serialize(entries.OrderByDescending(e => e.Date).ToList(), new JsonSerializerOptions { WriteIndented = true }));
        }

        /// <summary>
        /// Gets or executes <c>BuildLayout</c>.
        /// </summary>
        private void BuildLayout() {
            Text = "SpartanMetrics - Pain & Injury Body Map";
            Size = new Size(780, 470);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            bodyMapControl.Location = new Point(16, 16);
            bodyMapControl.RegionSelected += r => lblSelectedRegion.Text = $"Selected Region: {r}";
            Controls.Add(bodyMapControl);
            FormHelpDialog.ApplyToForm(this);
            int x = 275;
            lblSelectedRegion.Text = $"Selected Region: {bodyMapControl.SelectedRegion}";
            lblSelectedRegion.Font = new Font(Font, FontStyle.Bold);
            lblSelectedRegion.Location = new Point(x, 18);
            lblSelectedRegion.AutoSize = true;
            Controls.Add(lblSelectedRegion);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new System.Windows.Forms.Label { Text = "Date:", Location = new Point(x, 50), AutoSize = true });
            dtpLogDate.Format = DateTimePickerFormat.Short;
            dtpLogDate.Location = new Point(x + 75, 46);
            dtpLogDate.Width = 120;
            Controls.Add(dtpLogDate);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new System.Windows.Forms.Label { Text = "Severity:", Location = new Point(x + 215, 50), AutoSize = true });
            trkSeverity.Minimum = 1;
            trkSeverity.Maximum = 10;
            trkSeverity.Value = 3;
            trkSeverity.Location = new Point(x + 275, 44);
            trkSeverity.Width = 140;
            trkSeverity.ValueChanged += (_, _) => lblSeverityValue.Text = $"{trkSeverity.Value}/10";
            lblSeverityValue.Text = "3/10";
            lblSeverityValue.Location = new Point(x + 422, 50);
            lblSeverityValue.AutoSize = true;
            Controls.Add(trkSeverity);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(lblSeverityValue);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new System.Windows.Forms.Label { Text = "Notes:", Location = new Point(x, 86), AutoSize = true });
            txtNotes.Location = new Point(x + 75, 83);
            txtNotes.Width = 385;
            Controls.Add(txtNotes);
            FormHelpDialog.ApplyToForm(this);
            var btnSave = new Button { Text = "Log Pain Entry", Location = new Point(x + 75, 118), Width = 120 };
            btnSave.Click += (_, _) => { Entries.Insert(0, new PainLogEntry { Date = dtpLogDate.Value.Date, BodyRegion = bodyMapControl.SelectedRegion, Severity = trkSeverity.Value, Notes = txtNotes.Text.Trim() }); SavePainEntries(Entries); txtNotes.Clear(); RefreshView(); };
            var btnDel = new Button { Text = "Delete Selected", Location = new Point(x + 203, 118), Width = 125 };
            btnDel.Click += (_, _) => { if(dgvHistory.CurrentRow == null) return; if(Guid.TryParse(dgvHistory.CurrentRow.Cells["Id"].Value?.ToString(), out Guid id)) { Entries.RemoveAll(item => item.Id == id); SavePainEntries(Entries); RefreshView(); } };
            var btnClose = new Button { Text = "Close", Location = new Point(x + 336, 118), Width = 100 };
            btnClose.Click += (_, _) => Close();
            CancelButton = btnClose;
            Controls.AddRange(new Control[] { btnSave, btnDel, btnClose });
            FormHelpDialog.ApplyToForm(this);
            dgvHistory.Location = new Point(x, 156);
            dgvHistory.Size = new Size(470, 250);
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(dgvHistory);
            FormHelpDialog.ApplyToForm(this);
        }

        /// <summary>
        /// Gets or executes <c>RefreshView</c>.
        /// </summary>
        private void RefreshView() {
            dgvHistory.DataSource = null;
            dgvHistory.DataSource = Entries.Select(e => new { e.Id, Date = e.Date.ToString("yyyy-MM-dd"), Region = e.BodyRegion, Severity = $"{e.Severity}/10", e.Notes }).ToList();
            var idCol = dgvHistory.Columns["Id"];

            if(idCol != null)
                idCol.Visible = false;

            bodyMapControl.SetActivePainEntries(Entries.Where(e => e.Date >= DateTime.Today.AddDays(-14)));
        }
    }
}

