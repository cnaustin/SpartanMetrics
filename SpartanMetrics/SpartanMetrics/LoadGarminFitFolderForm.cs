using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Dialog explaining local Garmin .FIT folder loading with File Explorer browse and built-in help.
    /// </summary>
    internal sealed class LoadGarminFitFolderForm : Form {
        private readonly TextBox txtPath;
        private readonly Label lblStatus;
        private readonly Button btnLoad;

        /// <summary>
        /// Gets the selected Garmin .FIT folder path.
        /// </summary>
        public string SelectedFolderPath { get; private set; } = string.Empty;

        /// <summary>
        /// Initializes a new instance of <see cref="LoadGarminFitFolderForm"/>.
        /// </summary>
        public LoadGarminFitFolderForm(Icon? icon, string? initialDir, string? intro, AppTheme theme, bool dark) {
            var p = ThemePalette.Get(theme, dark);
            Text = "Load Garmin .FIT Folder";
            Icon = icon;
            BackColor = p.FormBg;
            ForeColor = p.TextFg;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 290);
            var btnHelp = FormHelpDialog.CreateHelpButton(this, p, "Load Garmin .FIT Folder — Help & Working Example", "Load Garmin .FIT Folder — Local Import Guide",
                "WHAT THIS SCREEN DOES\r\n• Scans your chosen folder and subfolders for Garmin .FIT workout files.\r\n• Imports full summary metrics plus GPS, heart rate, and elevation telemetry.\r\n• Saves the folder as your default directory for future startups.\r\n\r\n" +
                "STEP-BY-STEP INSTRUCTIONS\r\n1. Click 'Browse Folder...' to open Windows File Explorer.\r\n2. Select the folder containing your .FIT files and click 'Select Folder'.\r\n3. Click 'Load Workouts' to import them into SpartanMetrics.\r\n\r\n" +
                "WORKING EXAMPLE\r\n• Scenario: You copy 48 .FIT files from your watch's GARMIN\\Activity folder into C:\\Users\\cnaus\\Documents\\GarminActivities.\r\n• Action: Click 'Browse Folder...', select that folder, and click 'Load Workouts'.\r\n• Result: SpartanMetrics saves that path as your default directory, imports all 48 workouts, and displays their charts and GPS routes.\r\n\r\n" +
                "CLOUD API SYNC VS. LOCAL .FIT FOLDER\r\n• Sync Garmin Connect (API)... (Cloud / Online): Pulls activities directly from Garmin Connect over HTTPS using a Personal API Key—no local .FIT files saved on disk.\r\n• Load Garmin .FIT Folder... (Local / Offline): Scans existing .FIT files stored on your hard drive or USB watch (GARMIN\\Activity) and saves that folder as your default.\r\n• Using Both Together: SpartanMetrics deduplicates workouts automatically so you can combine local archives with daily cloud syncs.");
            btnHelp.Location = new Point(444, 14);
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(new Label { Location = new Point(20, 16), Size = new Size(415, 68), ForeColor = p.TextFg, Text = string.IsNullOrWhiteSpace(intro) ? "Select a local folder containing Garmin .FIT workout files (from Garmin Express, a bulk export, or your watch's GARMIN\\Activity USB folder). SpartanMetrics scans all .FIT files in that folder and saves it as your default directory." : intro });
            Controls.Add(new Label { Text = "Garmin .FIT Folder Location:", Location = new Point(20, 96), AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
            txtPath = new TextBox { Location = new Point(20, 118), Size = new Size(380, 25), BackColor = p.ControlBg, ForeColor = p.TextFg, Text = initialDir ?? "" };
            var btnBrowse = new Button { Text = "Browse Folder...", Location = new Point(408, 116), Size = new Size(112, 29), FlatStyle = FlatStyle.Flat, BackColor = p.ControlBg, ForeColor = p.TextFg };
            btnBrowse.Click += (_, _) => { using var d = new FolderBrowserDialog { Description = "Select your default folder containing Garmin .FIT workout files", UseDescriptionForTitle = true }; if(Directory.Exists(txtPath.Text)) d.SelectedPath = txtPath.Text + Path.DirectorySeparatorChar; if(d.ShowDialog(this) == DialogResult.OK) txtPath.Text = d.SelectedPath; };
            lblStatus = new Label { Location = new Point(20, 156), Size = new Size(500, 40) };
            btnLoad = new Button { Text = "Load Workouts", Location = new Point(300, 238), Size = new Size(120, 34), FlatStyle = FlatStyle.Flat, BackColor = p.PrimaryAccent, ForeColor = Color.White };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += (_, _) => { SelectedFolderPath = txtPath.Text.Trim(); DialogResult = DialogResult.OK; Close(); };
            var btnCancel = new Button { Text = "Cancel", Location = new Point(428, 238), Size = new Size(92, 34), FlatStyle = FlatStyle.Flat, BackColor = p.ControlBg, ForeColor = p.TextFg, DialogResult = DialogResult.Cancel };
            Controls.AddRange(new Control[] { txtPath, btnBrowse, lblStatus, btnLoad, btnCancel });
            FormHelpDialog.ApplyToForm(this);
            txtPath.TextChanged += (_, _) => CheckDir();
            CheckDir();
            btnHelp.BringToFront();
        }

        /// <summary>
        /// Executes the <c>CheckDir</c> operation.
        /// </summary>
        private void CheckDir() {
            string d = txtPath.Text.Trim();
            bool ok = Directory.Exists(d);
            btnLoad.Enabled = ok;
            lblStatus.Text = !ok ? "Click 'Browse Folder...' to open File Explorer and select a .FIT folder." : $"Ready: Found {Directory.GetFiles(d, "*.fit", SearchOption.AllDirectories).Length:N0} .FIT file(s) in this folder.";
        }
    }
}
