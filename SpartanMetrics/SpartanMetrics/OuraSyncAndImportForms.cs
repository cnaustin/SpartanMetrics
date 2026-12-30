using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;
namespace SpartanMetrics {
    /// <summary>
    /// Dialog for syncing Oura Ring workouts via Personal Access Token.
    /// </summary>
    internal sealed class OuraSyncDialogForm : Form {
        private readonly TextBox txtToken;
        private readonly DateTimePicker dtpStart, dtpEnd;
        private readonly Label lblStatus;
        private readonly Button btnSync;
        private static readonly string TokenFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "oura_token.dat");

        /// <summary>
        /// Gets workouts synced from Oura Cloud.
        /// </summary>
        public WorkoutList SyncedWorkouts { get; private set; } = new();

        /// <summary>
        /// Initializes <see cref="OuraSyncDialogForm"/>.
        /// </summary>
        public OuraSyncDialogForm(Icon? icon, AppTheme theme, bool dark) {
            var p = ThemePalette.Get(theme, dark);
            Text = "Sync Oura Ring (Personal Access Token)";
            Icon = icon;
            BackColor = p.FormBg;
            ForeColor = p.TextFg;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 315);
            var btnHelp = FormHelpDialog.CreateHelpButton(this, p, "Oura Ring Sync — Help & Working Example", "Oura Ring Cloud v2 API Sync Guide",
                "STEP-BY-STEP INSTRUCTIONS\r\n1. Click 'Open Oura Cloud Personal Access Tokens Page.'\r\n2. Create a Personal Access Token and copy it.\r\n3. Paste it below, pick Start/End dates, and click 'Sync Oura Workouts'.\r\n\r\n" +
                "WORKING EXAMPLE\r\n• Paste your token, keep the 90-day range, and click 'Sync Oura Workouts'. SpartanMetrics streams workouts from https://ouraring.com into memory and saves them to %AppData%\\SpartanMetrics\\oura_workouts.json without duplicates.\r\n\r\n" +
                "CLOUD SYNC VS. LOCAL JSON\r\n• Sync Oura Ring (API Token): Online cloud sync via token.\r\n• Import Oura Ring (.JSON File): Offline import from a saved .json file.");
            btnHelp.Location = new Point(444, 14);
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);
            var lnk = new LinkLabel { Text = "Open Oura Cloud Personal Access Tokens Page.", Location = new Point(20, 18), AutoSize = true };
            lnk.LinkClicked += (_, _) => Process.Start(new ProcessStartInfo("https://ouraring.com") { UseShellExecute = true });
            Controls.Add(lnk);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new Label { Text = "Paste your Oura Personal Access Token below.", Location = new Point(20, 44), Size = new Size(415, 22) });
            txtToken = new TextBox { Location = new Point(20, 68), Size = new Size(500, 25), UseSystemPasswordChar = true, BackColor = p.ControlBg, ForeColor = p.TextFg };

            if(File.Exists(TokenFile))
                txtToken.Text = File.ReadAllText(TokenFile).Trim();

            var chk = new CheckBox { Text = "Show Token", Location = new Point(20, 98), AutoSize = true };
            chk.CheckedChanged += (_, _) => txtToken.UseSystemPasswordChar = !chk.Checked;
            Controls.Add(new Label { Text = "Start:", Location = new Point(20, 130), AutoSize = true });
            dtpStart = new DateTimePicker { Location = new Point(66, 126), Width = 135, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-90) };
            Controls.Add(new Label { Text = "End:", Location = new Point(220, 130), AutoSize = true });
            dtpEnd = new DateTimePicker { Location = new Point(258, 126), Width = 135, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            lblStatus = new Label { Location = new Point(20, 165), Size = new Size(500, 45), Text = "Ready to sync workouts from Oura Cloud v2 API." };
            btnSync = new Button { Text = "Sync Oura Workouts", Location = new Point(276, 262), Size = new Size(144, 34), FlatStyle = FlatStyle.Flat, BackColor = p.PrimaryAccent, ForeColor = Color.White };
            btnSync.FlatAppearance.BorderSize = 0;
            btnSync.Click += async (_, _) => await SyncAsync();
            var btnCancel = new Button { Text = "Cancel", Location = new Point(428, 262), Size = new Size(92, 34), FlatStyle = FlatStyle.Flat, BackColor = p.ControlBg, ForeColor = p.TextFg, DialogResult = DialogResult.Cancel };
            Controls.AddRange(new Control[] { txtToken, chk, dtpStart, dtpEnd, lblStatus, btnSync, btnCancel });
            FormHelpDialog.ApplyToForm(this);
            btnHelp.BringToFront();
        }

        /// <summary>
        /// Executes the <c>SyncAsync</c> operation.
        /// </summary>
        private async Task SyncAsync() {
            string t = txtToken.Text.Trim();

            if(string.IsNullOrEmpty(t)) {
                lblStatus.Text = "Paste your Oura token first.";
                return;
            }

            btnSync.Enabled = false;
            Cursor = Cursors.WaitCursor;
            lblStatus.Text = "Syncing from Oura Cloud...";
            ;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(TokenFile)!);
                File.WriteAllText(TokenFile, t);
                using var http = new HttpClient();
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", t);
                string json = await http.GetStringAsync($"https://ouraring.com{dtpStart.Value:yyyy-MM-dd}&end_date={dtpEnd.Value:yyyy-MM-dd}");
                SyncedWorkouts = MultiSourceImporter.ParseOuraWorkoutsJson(json);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch(Exception ex) { lblStatus.Text = $"Sync failed: {ex.Message}"; }
            finally {
                btnSync.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }

    /// <summary>
    /// Dialog for importing a local Oura Ring workout JSON file.
    /// </summary>
    internal sealed class ImportOuraJsonForm : Form {
        private readonly TextBox txtFile;
        private readonly Label lblStatus;
        private readonly Button btnImport;

        /// <summary>
        /// Gets the selected JSON file path.
        /// </summary>
        public string SelectedFilePath { get; private set; } = string.Empty;

        /// <summary>
        /// Initializes <see cref="ImportOuraJsonForm"/>.
        /// </summary>
        public ImportOuraJsonForm(Icon? icon, AppTheme theme, bool dark) {
            var p = ThemePalette.Get(theme, dark);
            Text = "Import Oura Ring (.JSON File)";
            Icon = icon;
            BackColor = p.FormBg;
            ForeColor = p.TextFg;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 280);
            var btnHelp = FormHelpDialog.CreateHelpButton(this, p, "Import Oura JSON — Help & Working Example", "Import Oura Ring (.JSON File) Guide",
                "WHAT THIS SCREEN DOES\r\n• Imports Oura Ring workout sessions from a local .json file on your PC.\r\n\r\n" +
                "STEP-BY-STEP INSTRUCTIONS\r\n1. Click 'Browse JSON...' to open File Explorer.\r\n2. Select your Oura workout .json file and click 'Import Workouts'.\r\n\r\n" +
                "WORKING EXAMPLE\r\n• Browse to C:\\Users\\cnaus\\Downloads\\oura_workouts.json and click 'Import Workouts'. SpartanMetrics parses all workouts and skips duplicates.");
            btnHelp.Location = new Point(444, 14);
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new Label { Location = new Point(20, 16), Size = new Size(415, 60), Text = "Select a local Oura Ring workout .JSON file on your PC. SpartanMetrics will parse your sessions, skip duplicates, and update your dashboard." });
            Controls.Add(new Label { Text = "Oura Workout JSON File:", Location = new Point(20, 88), AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
            txtFile = new TextBox { Location = new Point(20, 110), Size = new Size(380, 25), BackColor = p.ControlBg, ForeColor = p.TextFg };
            var btnBrowse = new Button { Text = "Browse JSON...", Location = new Point(408, 108), Size = new Size(112, 29), FlatStyle = FlatStyle.Flat, BackColor = p.ControlBg, ForeColor = p.TextFg };
            btnBrowse.Click += (_, _) => { using var d = new OpenFileDialog { Title = "Select Oura Ring Workout JSON File", Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*" }; if(d.ShowDialog(this) == DialogResult.OK) txtFile.Text = d.FileName; };
            lblStatus = new Label { Location = new Point(20, 148), Size = new Size(500, 38), Text = "Click 'Browse JSON...' to open File Explorer." };
            btnImport = new Button { Text = "Import Workouts", Location = new Point(292, 228), Size = new Size(128, 34), FlatStyle = FlatStyle.Flat, BackColor = p.PrimaryAccent, ForeColor = Color.White, Enabled = false };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += (_, _) => { SelectedFilePath = txtFile.Text.Trim(); DialogResult = DialogResult.OK; Close(); };
            var btnCancel = new Button { Text = "Cancel", Location = new Point(428, 228), Size = new Size(92, 34), FlatStyle = FlatStyle.Flat, BackColor = p.ControlBg, ForeColor = p.TextFg, DialogResult = DialogResult.Cancel };
            Controls.AddRange(new Control[] { txtFile, btnBrowse, lblStatus, btnImport, btnCancel });
            FormHelpDialog.ApplyToForm(this);
            txtFile.TextChanged += (_, _) => { bool ok = File.Exists(txtFile.Text.Trim()); btnImport.Enabled = ok; lblStatus.Text = ok ? "Ready: Oura JSON file found." : "Select an existing .json file."; };
            btnHelp.BringToFront();
        }
    }
}
