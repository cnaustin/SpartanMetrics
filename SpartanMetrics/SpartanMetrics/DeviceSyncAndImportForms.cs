using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Unified web-portal sync dialog for Zwift, Wahoo Cloud, and Polar Flow.
    /// </summary>
    internal sealed class DeviceWebSyncForm : Form {
        /// <summary>
        /// Executes the <c>DwmSetWindowAttribute</c> operation.
        /// </summary>
        /// <param name="hwnd">The hwnd parameter.</param>
        /// <param name="attr">The attr parameter.</param>
        /// <param name="attrValue">The attrValue parameter.</param>
        /// <param name="attrSize">The attrSize parameter.</param>
        /// <returns>The resulting value.</returns>
        [System.Runtime.InteropServices.DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        /// <summary>
        /// Gets the selected activity file paths downloaded from the web portal.
        /// </summary>
        public string[] SelectedPaths { get; private set; } = Array.Empty<string>();

        /// <summary>
        /// Initializes a new instance of <see cref="DeviceWebSyncForm"/>.
        /// </summary>
        /// <param name="device">The device or platform display name.</param>
        /// <param name="url">The web portal URL.</param>
        /// <param name="filter">The file dialog filter for downloaded workout files.</param>
        /// <param name="example">The worked example text shown in the help dialog.</param>
        /// <param name="icon">The window icon matching the parent menu item.</param>
        /// <param name="theme">The active <see cref="AppTheme"/>.</param>
        /// <param name="dark">Indicates whether dark mode is active.</param>
        public DeviceWebSyncForm(string device, string url, string filter, string example, Icon? icon, AppTheme theme, bool dark) {
            var p = ThemePalette.Get(theme, dark);
            Text = $"Sync {device} (Web Portal)";
            Icon = icon;
            BackColor = p.FormBg;
            ForeColor = p.TextFg;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 236);

            if(p.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            var btnHelp = FormHelpDialog.CreateHelpButton(this, p, $"{device} Sync — Help & Working Example", $"{device} Cloud Sync Guide",
                $"STEP-BY-STEP INSTRUCTIONS\r\n1. Click 'Open {device} Web Portal' in Step 1 to sign in to your {device} account.\r\n2. Download your latest workout file(s) ({filter}).\r\n3. Click 'Select Downloaded File(s)...' to import them into SpartanMetrics.\r\n\r\n" +
                $"WORKING EXAMPLE\r\n{example}\r\n\r\nCLOUD PORTAL SYNC VS. LOCAL FOLDER/FILE IMPORT\r\n• Sync {device} (Web Portal): Opens {url} so you can download and import your latest session.\r\n• Import/Load {device}: Directly imports files already saved on your computer.");
            btnHelp.Location = new Point(444, 14);
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);

            Controls.Add(new Label {
                Text = $"Download your latest {device} activity from the web portal and import it into SpartanMetrics.",
                Location = new Point(20, 16),
                Size = new Size(412, 34),
                ForeColor = p.TextFg
            });

            var cardBorder = new Panel { Location = new Point(20, 58), Size = new Size(500, 114), BackColor = p.GridColor, Padding = new Padding(1) };
            var card = new Panel { Dock = DockStyle.Fill, BackColor = p.CardBg };
            cardBorder.Controls.Add(card);
            FormHelpDialog.ApplyToForm(this);

            var lblStep1 = new Label { Text = "Step 1 — Open Web Portal & Download Activity:", Location = new Point(14, 12), AutoSize = true, Font = new Font(Font, FontStyle.Bold), ForeColor = p.TextFg };
            var lnk = new LinkLabel {
                Text = $"Open {device} Web Portal ({url})",
                Location = new Point(14, 34),
                AutoSize = true,
                LinkBehavior = LinkBehavior.HoverUnderline,
                LinkColor = dark ? Color.FromArgb(125, 211, 252) : p.PrimaryAccent,
                ActiveLinkColor = p.PrimaryAccent
            };
            lnk.LinkClicked += (_, _) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

            var lblStep2 = new Label {
                Text = "Step 2 — Click 'Select Downloaded File(s)...' below to stream your downloaded file(s) into SpartanMetrics without duplicates.",
                Location = new Point(14, 64),
                Size = new Size(470, 36),
                ForeColor = p.TextFg
            };
            card.Controls.AddRange(new Control[] { lblStep1, lnk, lblStep2 });
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(cardBorder);
            FormHelpDialog.ApplyToForm(this);

            var btnPick = new Button {
                Text = "Select Downloaded File(s)...",
                Location = new Point(226, 186),
                Size = new Size(194, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = p.PrimaryAccent,
                ForeColor = Color.White,
                Font = new Font(Font, FontStyle.Bold)
            };
            btnPick.FlatAppearance.BorderSize = 0;
            btnPick.Click += (_, _) => {
                using var d = new OpenFileDialog { Title = $"Select {device} Workout File(s)", Filter = filter, Multiselect = true };

                if(d.ShowDialog(this) == DialogResult.OK) {
                    SelectedPaths = d.FileNames;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            var btnCancel = new Button {
                Text = "Cancel",
                Location = new Point(428, 186),
                Size = new Size(92, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = p.ControlBg,
                ForeColor = p.TextFg,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderColor = p.GridColor;

            Controls.AddRange(new Control[] { btnPick, btnCancel });
            FormHelpDialog.ApplyToForm(this);
            AcceptButton = btnPick;
            CancelButton = btnCancel;
            btnHelp.BringToFront();
        }
    }

    /// <summary>
    /// Unified local file/folder import dialog for Zwift, Wahoo KICKR, Apple Watch, and Polar Flow.
    /// </summary>
    internal sealed class DeviceLocalImportForm : Form {
        /// <summary>
        /// Executes the <c>DwmSetWindowAttribute</c> operation.
        /// </summary>
        /// <param name="hwnd">The hwnd parameter.</param>
        /// <param name="attr">The attr parameter.</param>
        /// <param name="attrValue">The attrValue parameter.</param>
        /// <param name="attrSize">The attrSize parameter.</param>
        /// <returns>The resulting value.</returns>
        [System.Runtime.InteropServices.DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private readonly TextBox txtPath;
        private readonly Label lblStatus;
        private readonly Button btnImport;
        private readonly bool isFolder;
        private readonly string filter;

        /// <summary>
        /// Gets the selected folder or file paths.
        /// </summary>
        public string[] SelectedPaths { get; private set; } = Array.Empty<string>();

        /// <summary>
        /// Initializes a new instance of <see cref="DeviceLocalImportForm"/>.
        /// </summary>
        public DeviceLocalImportForm(string title, string desc, bool folderMode, string defaultPath, string fileFilter, string helpBody, Icon? icon, AppTheme theme, bool dark) {
            isFolder = folderMode;
            filter = fileFilter;
            var p = ThemePalette.Get(theme, dark);
            Text = title;
            Icon = icon;
            BackColor = p.FormBg;
            ForeColor = p.TextFg;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 272);

            if(p.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            var btnHelp = FormHelpDialog.CreateHelpButton(this, p, $"{title} — Help & Working Example", $"{title} Guide", helpBody);
            btnHelp.Location = new Point(444, 14);
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);

            Controls.Add(new Label { Location = new Point(20, 14), Size = new Size(414, 48), Text = desc, ForeColor = p.TextFg });

            var cardBorder = new Panel { Location = new Point(20, 68), Size = new Size(500, 136), BackColor = p.GridColor, Padding = new Padding(1) };
            var card = new Panel { Dock = DockStyle.Fill, BackColor = p.CardBg };
            cardBorder.Controls.Add(card);
            FormHelpDialog.ApplyToForm(this);

            var lblStep1 = new Label {
                Text = folderMode ? "Step 1 — Choose Local Workout Folder:" : "Step 1 — Choose Local Workout File(s):",
                Location = new Point(14, 12),
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                ForeColor = p.TextFg
            };
            txtPath = new TextBox { Location = new Point(14, 36), Size = new Size(348, 25), BackColor = p.ControlBg, ForeColor = p.TextFg, Text = defaultPath };
            var btnBrowse = new Button {
                Text = folderMode ? "Browse Folder..." : "Browse File(s)...",
                Location = new Point(370, 34),
                Size = new Size(114, 29),
                FlatStyle = FlatStyle.Flat,
                BackColor = p.ControlBg,
                ForeColor = p.TextFg
            };
            btnBrowse.FlatAppearance.BorderColor = p.GridColor;
            btnBrowse.Click += (_, _) => Browse();

            lblStatus = new Label { Location = new Point(14, 74), Size = new Size(470, 48), ForeColor = p.TextFg };
            card.Controls.AddRange(new Control[] { lblStep1, txtPath, btnBrowse, lblStatus });
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(cardBorder);
            FormHelpDialog.ApplyToForm(this);

            btnImport = new Button {
                Text = "Import Workouts",
                Location = new Point(292, 220),
                Size = new Size(128, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = p.PrimaryAccent,
                ForeColor = Color.White,
                Font = new Font(Font, FontStyle.Bold)
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += (_, _) => Confirm();

            var btnCancel = new Button {
                Text = "Cancel",
                Location = new Point(428, 220),
                Size = new Size(92, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = p.ControlBg,
                ForeColor = p.TextFg,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderColor = p.GridColor;

            Controls.AddRange(new Control[] { btnImport, btnCancel });
            FormHelpDialog.ApplyToForm(this);
            AcceptButton = btnImport;
            CancelButton = btnCancel;
            txtPath.TextChanged += (_, _) => ValidateInput();
            ValidateInput();
            btnHelp.BringToFront();
        }

        /// <summary>
        /// Executes the <c>Browse</c> operation.
        /// </summary>
        private void Browse() {
            if(isFolder) {
                using var d = new FolderBrowserDialog { Description = Text, UseDescriptionForTitle = true };

                if(Directory.Exists(txtPath.Text))
                    d.SelectedPath = txtPath.Text + Path.DirectorySeparatorChar;

                if(d.ShowDialog(this) == DialogResult.OK) {
                    txtPath.Text = d.SelectedPath;
                    SelectedPaths = new[] { d.SelectedPath };
                }
            }
            else {
                using var d = new OpenFileDialog { Title = Text, Filter = filter, Multiselect = true };

                if(d.ShowDialog(this) == DialogResult.OK) {
                    SelectedPaths = d.FileNames;
                    txtPath.Text = string.Join(";", d.FileNames);
                }
            }
        }

        /// <summary>
        /// Executes the <c>ValidateInput</c> operation.
        /// </summary>
        private void ValidateInput() {
            string v = txtPath.Text.Trim();

            if(isFolder) {
                bool ok = Directory.Exists(v);
                btnImport.Enabled = ok;
                lblStatus.Text = ok
                ? $"Step 2 — Ready: Found {Directory.GetFiles(v, "*.fit", SearchOption.AllDirectories).Length:N0} .FIT file(s). Click 'Import Workouts' to merge without duplicates."
                : "Step 2 — Click 'Browse Folder...' to open File Explorer and select your .FIT directory.";
            }
            else {
                var parts = v.Split(';', StringSplitOptions.RemoveEmptyEntries);
                bool ok = parts.Length > 0 && Array.TrueForAll(parts, File.Exists);
                btnImport.Enabled = ok;
                lblStatus.Text = ok
                ? $"Step 2 — Ready: {parts.Length} workout file(s) selected. Click 'Import Workouts' to merge without duplicates."
                : "Step 2 — Click 'Browse File(s)...' to open File Explorer and select your workout file(s).";
            }
        }

        /// <summary>
        /// Executes the <c>Confirm</c> operation.
        /// </summary>
        private void Confirm() {
            if(SelectedPaths.Length == 0)
                SelectedPaths = txtPath.Text.Split(';', StringSplitOptions.RemoveEmptyEntries);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
