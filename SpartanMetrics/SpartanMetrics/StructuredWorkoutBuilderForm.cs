// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Theme-aware dialog for building structured interval workouts and exporting to Garmin, Zwift, and Wahoo.
    /// </summary>
    internal sealed class StructuredWorkoutBuilderForm : Form {
        private readonly List<StructuredWorkoutEngine.WorkoutStep> steps = new() { new(StructuredWorkoutEngine.StepKind.Warmup, "Warmup", 10, 65), new(StructuredWorkoutEngine.StepKind.Intervals, "VO2 Max Repeats", 4, 108, 5, 3, 55), new(StructuredWorkoutEngine.StepKind.Cooldown, "Cooldown", 8, 55) };
        private readonly TextBox txtTitle = new() { Text = "Spartan VO2 Max 5x4m", Width = 200 };
        private readonly ComboBox cmbSport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 85 };
        private readonly ListBox lstSteps = new() { Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 28, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9.5f) };
        private readonly Label lblSummary = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold) };
        private readonly Label lblPct = new() { Text = "% FTP:", AutoSize = true, Margin = new Padding(6, 5, 2, 0) };
        private readonly Panel pnlBar = new() { Dock = DockStyle.Bottom, Height = 74 };
        private readonly Button btnFit = new() { Text = "Export Garmin (.fit)", Width = 145, Height = 32, FlatStyle = FlatStyle.Flat };
        private readonly Button btnZwo = new() { Text = "Export Zwift (.zwo)", Width = 140, Height = 32, FlatStyle = FlatStyle.Flat };
        private readonly Button btnMrc = new() { Text = "Export Wahoo (.mrc)", Width = 145, Height = 32, FlatStyle = FlatStyle.Flat };
        private readonly Button btnClose = new() { Text = "Close", Width = 90, Height = 32, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };

        /// <summary>
        /// Initializes a new instance of the <see cref="StructuredWorkoutBuilderForm"/> class.
        /// </summary>
        /// <param name="pal">Active theme palette.</param>
        public StructuredWorkoutBuilderForm(ThemePalette? pal = null) {
            pal ??= ThemePalette.Get(AppTheme.Default, false);
            Text = "Structured Interval Workout Builder";
            Size = new Size(720, 510);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = pal.FormBg;
            ForeColor = pal.TextFg;
            var hdr = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = pal.HeaderBg };
            hdr.Controls.Add(new Label { Text = "STRUCTURED INTERVAL WORKOUT BUILDER", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold), Location = new Point(16, 13), AutoSize = true });
            var btnHelp = new Button { Text = "? Help", Width = 76, Height = 28, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold), Location = new Point(618, 10) };
            btnHelp.FlatAppearance.BorderSize = 0;
            string helpTitle = "Structured Workout Builder — Guide";
            string helpBanner = "HOW TO BUILD & EXPORT STRUCTURED WORKOUTS";
            string helpBody = "1. BUILD YOUR WORKOUT\r\n• Enter a Title and select Bike (% FTP) or Run (% Threshold Pace).\r\n• Pick a step type (Warmup, Steady, Intervals, or Cooldown), set Duration (Min), Intensity (%), Reps, and Rest, then click + Add.\r\n• Select any step and click Remove to delete it. Watch Total Duration, Est. TSS, and the color-coded zone bar update live.\r\n\r\n2. PUSH TO GARMIN WATCH / EDGE (.FIT)\r\n• Connect your Garmin via USB so it appears as a drive.\r\n• Click Export Garmin (.fit) — SpartanMetrics auto-detects GARMIN\\NewFiles.\r\n• Save, safely eject your Garmin, and open Training > Workouts.\r\n\r\n3. PUSH TO WAHOO KICKR / ELEMNT (.MRC — BIKE ONLY)\r\n• With Sport set to Bike, click Export Wahoo (.mrc) and save the file.\r\n• Open the .mrc file in the Wahoo ELEMNT / SYSTM app (or copy to the plans folder on an ELEMNT head unit) to ride in ERG mode.\r\n\r\n4. PUSH TO ZWIFT (.ZWO — BIKE ONLY)\r\n• Click Export Zwift (.zwo) and save into Documents\\Zwift\\Workouts\\<YourID>\\.";

            btnHelp.Click += (_, _) => FormHelpDialog.Show(this, pal, helpTitle, helpBanner, helpBody);
            KeyPreview = true;
            KeyDown += (_, e) => {
                if(e.KeyCode == Keys.F1) {
                    e.Handled = true;
                    FormHelpDialog.Show(this, pal, helpTitle, helpBanner, helpBody);
                }
            };
            hdr.Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);
            cmbSport.Items.AddRange(new object[] { "Bike", "Run", "Swim" });
            cmbSport.SelectedIndex = 0;
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, BackColor = pal.CardBg, Padding = new Padding(12, 8, 12, 4) };
            top.Controls.AddRange(new Control[] { new Label { Text = "Title:", AutoSize = true, Margin = new Padding(0, 5, 4, 0) }, txtTitle, new Label { Text = "Sport:", AutoSize = true, Margin = new Padding(12, 5, 4, 0) }, cmbSport, lblSummary });
            var addBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, BackColor = pal.FormBg, Padding = new Padding(12, 6, 12, 4) };
            var cmbKind = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 92 };
            cmbKind.Items.AddRange(Enum.GetNames(typeof(StructuredWorkoutEngine.StepKind)));
            cmbKind.SelectedIndex = 1;
            var numMin = new NumericUpDown { Minimum = 1, Maximum = 180, Value = 8, Width = 48 };
            var numPct = new NumericUpDown { Minimum = 30, Maximum = 200, Value = 95, Width = 52 };
            var numRep = new NumericUpDown { Minimum = 1, Maximum = 30, Value = 4, Width = 44 };
            var numOff = new NumericUpDown { Minimum = 0, Maximum = 60, Value = 2, Width = 44 };
            var btnAdd = new Button { Text = "+ Add", Width = 68, Height = 26, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.FlatAppearance.BorderSize = 0;
            var btnDel = new Button { Text = "Remove", Width = 68, Height = 26, BackColor = pal.ControlBg, ForeColor = pal.TextFg, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += (s, e) => { var k = (StructuredWorkoutEngine.StepKind)cmbKind.SelectedIndex; steps.Add(new(k, k.ToString(), (double)numMin.Value, (int)numPct.Value, (int)numRep.Value, (double)numOff.Value, 55)); RefreshSteps(); };
            btnDel.Click += (s, e) => { if(lstSteps.SelectedIndex >= 0) { steps.RemoveAt(lstSteps.SelectedIndex); RefreshSteps(); } };
            addBar.Controls.AddRange(new Control[] { cmbKind, new Label { Text = "Min:", AutoSize = true, Margin = new Padding(6, 5, 2, 0) }, numMin, lblPct, numPct, new Label { Text = "Reps:", AutoSize = true, Margin = new Padding(6, 5, 2, 0) }, numRep, new Label { Text = "Rest:", AutoSize = true, Margin = new Padding(6, 5, 2, 0) }, numOff, btnAdd, btnDel });
            lstSteps.BackColor = pal.CardBg;
            lstSteps.ForeColor = pal.TextFg;
            lstSteps.DrawItem += (s, e) => { if(e.Index < 0) return; var st = steps[e.Index]; bool sel = (e.State & DrawItemState.Selected) != 0; using var bg = new SolidBrush(sel ? pal.SelectionBg : pal.CardBg); e.Graphics.FillRectangle(bg, e.Bounds); Color zc = st.PctFtp >= 105 ? Color.FromArgb(220, 38, 38) : st.PctFtp >= 90 ? Color.FromArgb(245, 158, 11) : st.PctFtp >= 75 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(56, 189, 248); using(var zb = new SolidBrush(zc)) e.Graphics.FillEllipse(zb, e.Bounds.X + 12, e.Bounds.Y + 9, 10, 10); using var fb = new SolidBrush(sel ? Color.White : pal.TextFg); e.Graphics.DrawString(lstSteps.Items[e.Index].ToString()!, e.Font!, fb, e.Bounds.X + 30, e.Bounds.Y + 5); };
            cmbSport.SelectedIndexChanged += (s, e) => { bool run = cmbSport.Text == "Run", swim = cmbSport.Text == "Swim"; lblPct.Text = swim ? "% CSS:" : (run ? "% Pace:" : "% FTP:"); bool dryBike = !run && !swim; btnMrc.Enabled = dryBike; btnZwo.Enabled = dryBike; Color dis = Color.FromArgb(148, 163, 184); btnMrc.BackColor = dryBike ? pal.ControlBg : dis; btnZwo.BackColor = dryBike ? pal.ControlBg : dis; };
            var bot = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = pal.CardBg };
            bot.Resize += (_, _) => { int y = 9, m = 14, cw = 86, w = (bot.ClientSize.Width - m * 2 - cw - 24) / 3; btnMrc.SetBounds(m, y, w, 32); btnZwo.SetBounds(m + w + 8, y, w, 32); btnFit.SetBounds(m + (w + 8) * 2, y, w, 32); btnClose.SetBounds(bot.ClientSize.Width - m - cw, y, cw, 32); };

            foreach(var b in new[] {
    btnFit, btnZwo, btnMrc, btnClose }) {
                b.Margin = new Padding(8, 0, 0, 0);
                b.Height = 32;
            }

            btnFit.BackColor = pal.PrimaryAccent;
            btnFit.ForeColor = Color.White;
            btnFit.FlatAppearance.BorderSize = 0;
            btnZwo.BackColor = pal.ControlBg;
            btnZwo.ForeColor = pal.TextFg;
            btnMrc.BackColor = pal.ControlBg;
            btnMrc.ForeColor = pal.TextFg;
            btnClose.BackColor = pal.ControlBg;
            btnClose.ForeColor = pal.TextFg;
            CancelButton = btnClose;
            btnFit.Click += (s, e) => { string? gd = Array.Find(DriveInfo.GetDrives(), dr => dr.IsReady && Directory.Exists(Path.Combine(dr.RootDirectory.FullName, "GARMIN", "NewFiles")))?.RootDirectory.FullName; using var sd = new SaveFileDialog { Filter = "Garmin FIT Workout (*.fit)|*.fit", FileName = txtTitle.Text + ".fit", InitialDirectory = gd != null ? Path.Combine(gd, "GARMIN", "NewFiles") : "" }; if(sd.ShowDialog(this) == DialogResult.OK) { File.WriteAllBytes(sd.FileName, StructuredWorkoutEngine.ToGarminFit(txtTitle.Text, cmbSport.Text, steps)); MessageBox.Show(this, gd != null ? "Sent directly to Garmin NewFiles!" : "Exported Garmin .fit workout!", "SpartanMetrics"); } };
            btnZwo.Click += (s, e) => { using var sd = new SaveFileDialog { Filter = "Zwift Workout (*.zwo)|*.zwo", FileName = txtTitle.Text + ".zwo" }; if(sd.ShowDialog(this) == DialogResult.OK) { File.WriteAllText(sd.FileName, StructuredWorkoutEngine.ToZwiftZwo(txtTitle.Text, cmbSport.Text, steps)); MessageBox.Show(this, "Exported Zwift .zwo workout!", "SpartanMetrics"); } };
            btnMrc.Click += (s, e) => { using var sd = new SaveFileDialog { Filter = "Wahoo / TrainerRoad (*.mrc)|*.mrc", FileName = txtTitle.Text + ".mrc" }; if(sd.ShowDialog(this) == DialogResult.OK) { File.WriteAllText(sd.FileName, StructuredWorkoutEngine.ToMrc(txtTitle.Text, steps)); MessageBox.Show(this, "Exported Wahoo/TrainerRoad .mrc workout!", "SpartanMetrics"); } };
            bot.Controls.AddRange(new Control[] { btnFit, btnZwo, btnMrc, btnClose });
            FormHelpDialog.ApplyToForm(this);
            pnlBar.BackColor = pal.FormBg;
            pnlBar.Paint += (s, e) => { var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; var (tot, _) = StructuredWorkoutEngine.ComputeMetrics(steps); if(tot <= 0) return; using var gp = new Pen(pal.GridColor, 1f) { DashStyle = DashStyle.Dot }; g.DrawLine(gp, 14, 22, pnlBar.Width - 14, 22); g.DrawLine(gp, 14, 44, pnlBar.Width - 14, 44); float x = 14, w = pnlBar.Width - 28; foreach(var st in steps) { int reps = st.Kind == StructuredWorkoutEngine.StepKind.Intervals ? st.Repeats : 1; for(int r = 0; r < reps; r++) { float sw = (float)(st.Minutes / tot) * w; Color c = st.PctFtp >= 105 ? Color.FromArgb(220, 38, 38) : st.PctFtp >= 90 ? Color.FromArgb(245, 158, 11) : st.PctFtp >= 75 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(56, 189, 248); int bh = Math.Clamp((int)(st.PctFtp * 0.46), 12, 56); using var br = new SolidBrush(c); g.FillRectangle(br, x, pnlBar.Height - bh - 8, Math.Max(2, sw - 1.5f), bh); x += sw; if(st.Kind == StructuredWorkoutEngine.StepKind.Intervals && st.OffMinutes > 0) { float rw = (float)(st.OffMinutes / tot) * w; using var rbr = new SolidBrush(Color.FromArgb(120, 148, 163, 184)); g.FillRectangle(rbr, x, pnlBar.Height - 22, Math.Max(2, rw - 1.5f), 14); x += rw; } } } };
            Controls.Add(lstSteps);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(addBar);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(top);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(hdr);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(pnlBar);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(bot);
            FormHelpDialog.ApplyToForm(this);
            RefreshSteps();
        }

        /// <summary>
        /// Refreshes the step list, summary metrics, and interval profile preview.
        /// </summary>
        private void RefreshSteps() {
            lstSteps.Items.Clear();
            string unit = cmbSport.Text == "Swim" ? "% CSS" : (cmbSport.Text == "Run" ? "% Pace" : "% FTP");

            foreach(var s in steps)
                lstSteps.Items.Add(s.Kind == StructuredWorkoutEngine.StepKind.Intervals ? $"{s.Name}:  {s.Repeats}× ({s.Minutes}m @ {s.PctFtp}{unit}  /  {s.OffMinutes}m @ {s.OffPctFtp}{unit})" : $"{s.Name}:  {s.Minutes}m @ {s.PctFtp}{unit}");

            var (m, t) = StructuredWorkoutEngine.ComputeMetrics(steps);
            lblSummary.Text = $"   Total: {m:0} min  •  Est. TSS: {t:0}";
            pnlBar.Invalidate();
        }
    }
}

