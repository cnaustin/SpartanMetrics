// ============================================================================
// File:        TrainingDigestDialogForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Dialog displaying Weekly or Monthly Training Digest reports
//              with matching menu icon, active theme palette, and F1 Help.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Dialog displaying Weekly or Monthly Training Digest reports.
    /// </summary>
    public class TrainingDigestDialogForm : Form {
        private readonly ComboBox cmb = new();
        private readonly RichTextBox txt = new();
        private string rawReportText = string.Empty;

        /// <summary>
        /// Initializes a new instance of <see cref="TrainingDigestDialogForm"/>.
        /// </summary>
        /// <param name="w">Collection of recorded workouts.</param>
        /// <param name="pmc">Performance Management Chart series (Date, CTL, ATL, TSB).</param>
        /// <param name="bio">Daily biometric and recovery records.</param>
        /// <param name="pain">Logged pain and injury entries.</param>
        /// <param name="metric">True for metric units (km); false for imperial units (mi).</param>
        public TrainingDigestDialogForm(IEnumerable<WorkoutSummary> w, IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmc, IReadOnlyList<DailyBiometricRecord> bio, IReadOnlyList<PainLogEntry> pain, bool metric)
        : this(w, pmc, bio, pain, metric, ThemePalette.Get(default(AppTheme), false), null) {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="TrainingDigestDialogForm"/> using the active theme palette and menu icon.
        /// </summary>
        /// <param name="w">Collection of recorded workouts.</param>
        /// <param name="pmc">Performance Management Chart series (Date, CTL, ATL, TSB).</param>
        /// <param name="bio">Daily biometric and recovery records.</param>
        /// <param name="pain">Logged pain and injury entries.</param>
        /// <param name="metric">True for metric units (km); false for imperial units (mi).</param>
        /// <param name="palette">Active <see cref="ThemePalette"/> from the main window.</param>
        /// <param name="menuIcon">Matching menu <see cref="Bitmap"/> icon for the title bar.</param>
        internal TrainingDigestDialogForm(IEnumerable<WorkoutSummary> w, IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmc, IReadOnlyList<DailyBiometricRecord> bio, IReadOnlyList<PainLogEntry> pain, bool metric, ThemePalette palette, Bitmap? menuIcon) {
            Text = "Weekly & Monthly Training Digest";
            Size = new Size(760, 515);
            MinimumSize = new Size(680, 470);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            if(menuIcon != null)
                Icon = Icon.FromHandle(menuIcon.GetHicon());

            Color c1 = palette.HeaderBg.GetBrightness() > 0.65f ? Color.FromArgb(24, 52, 92) : palette.HeaderBg;
            Color c2 = palette.SecondaryAccent != Color.Empty && palette.SecondaryAccent != c1 && palette.SecondaryAccent.GetBrightness() <= 0.65f ? palette.SecondaryAccent : ControlPaint.Dark(c1, 0.25f);
            Panel banner = new() {
                Dock = DockStyle.Top,
                Height = 52
            };
            banner.Paint += (_, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var grad = new LinearGradientBrush(banner.ClientRectangle, c1, c2, 12f);
                e.Graphics.FillRectangle(grad, banner.ClientRectangle);
                using var gold = new SolidBrush(Color.FromArgb(255, 215, 0));
                e.Graphics.FillRectangle(gold, 0, banner.Height - 3, banner.Width, 3);
                using var tf = new Font("Segoe UI", 10.5f, FontStyle.Bold);
                e.Graphics.DrawString("WEEKLY & MONTHLY TRAINING DIGEST", tf, Brushes.White, 16, 8);
                using var sf = new Font("Segoe UI", 8.2f);
                using var sb = new SolidBrush(Color.FromArgb(230, 240, 255));
                e.Graphics.DrawString("Automated Volume, PMC Readiness, Biometrics, PRs & Injury Summary", sf, sb, 17, 28);
            };

            string helpBody =
            "1. DIGEST TIMEFRAMES\r\n" +
            "• Switch between Weekly Digest (Last 7 Days) and Monthly Digest (Last 30 Days) using the top-left dropdown.\r\n" +
            "• Sections summarize Training Volume by sport, Fitness/Fatigue/Form (PMC) trends, Biometric Readiness, PR Highlights, and Pain/Injury entries.\r\n\r\n" +
            "2. SHARING & ARCHIVING REPORTS\r\n" +
            "• Click Copy Report to place the formatted digest onto your clipboard for quick pasting into messages or training logs.\r\n" +
            "• Click Export .MD... to save a Markdown or plain-text snapshot for your coach or long-term training archive.\r\n\r\n" +
            "3. EXAMPLES\r\n" +
            "• Sunday Coach Check-In: Select Weekly Digest (Last 7 Days), click Copy Report, and paste the summary into your weekly check-in email.\r\n" +
            "• Block Review: Switch to Monthly Digest (Last 30 Days) before a taper week to verify ramp rate, HRV recovery days, and any active pain watchlist items.";

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(12, 6, 12, 4), BackColor = palette.PanelBg };
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Items.AddRange(new object[] { "Weekly Digest (Last 7 Days)", "Monthly Digest (Last 30 Days)" });
            cmb.SelectedIndex = 0;
            cmb.Width = 215;
            cmb.Font = new Font("Segoe UI", 9.5f);
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 22;
            cmb.Height = 28;
            cmb.Margin = new Padding(0, 2, 8, 0);
            cmb.BackColor = palette.ControlBg;
            cmb.ForeColor = palette.TextFg;
            cmb.DrawItem += (_, e) => { if(e.Index < 0) return; e.DrawBackground(); using SolidBrush br = new(e.ForeColor); TextRenderer.DrawText(e.Graphics, cmb.Items[e.Index]?.ToString() ?? "", e.Font ?? cmb.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left); e.DrawFocusRectangle(); };
            var btnCopy = new Button { Text = "Copy Report", Width = 105, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = palette.ControlBg, ForeColor = palette.TextFg };
            btnCopy.FlatAppearance.BorderColor = palette.GridColor;
            btnCopy.Click += (_, _) => Clipboard.SetText(rawReportText);
            var btnSave = new Button { Text = "Export .MD...", Width = 105, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = palette.ControlBg, ForeColor = palette.TextFg };
            btnSave.FlatAppearance.BorderColor = palette.GridColor;
            btnSave.Click += (_, _) => {
                using var sfd = new SaveFileDialog { Filter = "Markdown (*.md)|*.md|Text (*.txt)|*.txt", FileName = $"Digest_{DateTime.Today:yyyyMMdd}.md" };

                if(sfd.ShowDialog(this) == DialogResult.OK)
                    File.WriteAllText(sfd.FileName, rawReportText);
            };
            Button btnHelp = FormHelpDialog.CreateHelpButton(this, palette, "Training Digest — Guide & Examples", "HOW TO USE TRAINING DIGESTS", helpBody);
            btnHelp.Height = 28;
            var btnClose = new Button { Text = "Close", Width = 86, Height = 28 };
            btnClose.Click += (_, _) => Close();
            CancelButton = btnClose;

            foreach(Button b in new[] { btnCopy, btnSave, btnHelp, btnClose })
                b.Margin = new Padding(0, 2, 8, 0);

            bar.Controls.AddRange(new Control[] { cmb, btnCopy, btnSave, btnHelp, btnClose });

            Panel bodyHost = new() {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 8, 12, 12),
                BackColor = palette.FormBg
            };
            txt.Dock = DockStyle.Fill;
            txt.ReadOnly = true;
            txt.ScrollBars = RichTextBoxScrollBars.None;
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = palette.CardBg;
            txt.ForeColor = palette.TextFg;
            txt.Font = new Font("Segoe UI", 9.6f);
            bodyHost.Controls.Add(txt);

            Controls.Add(bodyHost);
            Controls.Add(bar);
            Controls.Add(banner);
            FormHelpDialog.ApplyToForm(this, palette);

            void RefreshReport() {
                bool m = cmb.SelectedIndex == 1;
                rawReportText = TrainingDigestGenerator.BuildDigestReport(m ? "Monthly Training Digest" : "Weekly Training Digest", DateTime.Today.AddDays(m ? -29 : -6), DateTime.Today, w, pmc, bio, pain, metric);
                txt.Clear();
                using Font secF = new("Segoe UI", 10.2f, FontStyle.Bold);
                using Font bodyF = new("Segoe UI", 9.5f);
                using Font boldF = new("Segoe UI", 9.5f, FontStyle.Bold);
                Color secC = palette.UseDarkTitleBar ? Color.FromArgb(255, 215, 64) : palette.PrimaryAccent;

                foreach(string raw in rawReportText.Replace("\r\n", "\n").Split('\n')) {
                    string line = raw.TrimEnd();

                    if(line.StartsWith("===") && line.EndsWith("===")) {
                        txt.SelectionFont = secF;
                        txt.SelectionColor = palette.TextFg;
                        txt.AppendText(line.Trim('=').Trim() + "\n");
                    }
                    else if(line.Length > 2 && char.IsDigit(line[0]) && line[1] == '.') {
                        txt.SelectionFont = secF;
                        txt.SelectionColor = secC;
                        txt.AppendText("\n" + line + "\n");
                    }
                    else if(line.TrimStart().StartsWith("- ")) {
                        string rest = line.TrimStart().Substring(2);
                        txt.SelectionFont = boldF;
                        txt.SelectionColor = secC;
                        txt.AppendText("  \u25C6 ");
                        int idx = rest.IndexOf(':');

                        if(idx > 0 && idx < 36) {
                            txt.SelectionFont = boldF;
                            txt.SelectionColor = palette.TextFg;
                            txt.AppendText(rest.Substring(0, idx + 1));
                            txt.SelectionFont = bodyF;
                            txt.AppendText(rest.Substring(idx + 1) + "\n");
                        }
                        else {
                            txt.SelectionFont = bodyF;
                            txt.SelectionColor = palette.TextFg;
                            txt.AppendText(rest + "\n");
                        }
                    }
                    else if(line.Length > 0) {
                        txt.SelectionFont = bodyF;
                        txt.SelectionColor = palette.TextFg;
                        txt.AppendText(line + "\n");
                    }
                }

                txt.SelectionStart = 0;
                txt.SelectionLength = 0;
            }
            cmb.SelectedIndexChanged += (_, _) => RefreshReport();
            RefreshReport();
        }
    }
}

