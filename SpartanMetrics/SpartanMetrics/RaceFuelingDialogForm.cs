// ============================================================================
// File:        RaceFuelingDialogForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Interactive calculator for Heat/Grade Pace Normalization and
//              Race-Day Fueling matching the unified SpartanMetrics UI.
// ============================================================================
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Interactive calculator for Heat/Grade Pace Normalization and Race-Day Fueling.
    /// </summary>
    public class RaceFuelingDialogForm : Form {
        /// <summary>
        /// Initializes a new instance of <see cref="RaceFuelingDialogForm"/>.
        /// </summary>
        /// <param name="panelBg">Header background color.</param>
        /// <param name="gridBg">Card and input background color.</param>
        /// <param name="textFg">Primary foreground text color.</param>
        public RaceFuelingDialogForm(Color panelBg, Color gridBg, Color textFg) : this(panelBg, gridBg, textFg, ThemePalette.Get(default(AppTheme), false), null) { }

        /// <summary>
        /// Initializes a new instance of <see cref="RaceFuelingDialogForm"/> with the active theme palette and menu icon.
        /// </summary>
        /// <param name="panelBg">Header background color.</param>
        /// <param name="gridBg">Card and input background color.</param>
        /// <param name="textFg">Primary foreground text color.</param>
        /// <param name="palette">Active <see cref="ThemePalette"/> from the main window.</param>
        /// <param name="menuIcon">Matching menu <see cref="Bitmap"/> icon for the title bar.</param>
        internal RaceFuelingDialogForm(Color panelBg, Color gridBg, Color textFg, ThemePalette palette, Bitmap? menuIcon) {
            Text = "Heat Strain Pace & Race Fueling Planner";
            ClientSize = new Size(680, 445);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            Font = new Font("Segoe UI", 9.5f);

            if(menuIcon != null)
                Icon = Icon.FromHandle(menuIcon.GetHicon());

            Color c1 = palette.HeaderBg.GetBrightness() > 0.65f ? Color.FromArgb(24, 52, 92) : palette.HeaderBg, c2 = palette.SecondaryAccent != Color.Empty && palette.SecondaryAccent != c1 && palette.SecondaryAccent.GetBrightness() <= 0.65f ? palette.SecondaryAccent : ControlPaint.Dark(c1, 0.25f);
            Panel banner = new() {
                Dock = DockStyle.Top,
                Height = 52
            };
            banner.Paint += (_, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using var grad = new LinearGradientBrush(banner.ClientRectangle, c1, c2, 12f); e.Graphics.FillRectangle(grad, banner.ClientRectangle); using var gold = new SolidBrush(Color.FromArgb(255, 215, 0)); e.Graphics.FillRectangle(gold, 0, banner.Height - 3, banner.Width, 3); using var tf = new Font("Segoe UI", 10.5f, FontStyle.Bold); e.Graphics.DrawString("HEAT STRAIN PACE & RACE FUELING PLANNER", tf, Brushes.White, 16, 8); using var sf = new Font("Segoe UI", 8.2f); using var sb = new SolidBrush(Color.FromArgb(230, 240, 255)); e.Graphics.DrawString("Grade & Thermal Pace Normalization + Hourly Carbs, Fluids & Sodium", sf, sb, 17, 28); };
            Color secC = palette.UseDarkTitleBar ? Color.FromArgb(255, 215, 64) : palette.PrimaryAccent;
            Font secF = new("Segoe UI", 9.6f, FontStyle.Bold);
            Panel left = new() {
                Location = new Point(14, 64),
                Size = new Size(320, 164),
                BackColor = palette.CardBg
            }, right = new() {
                Location = new Point(346, 64),
                Size = new Size(320, 164),
                BackColor = palette.CardBg
            };
            NumericUpDown numPaceMin = new() {
                Minimum = 4,
                Maximum = 20,
                Value = 8,
                Left = 178,
                Top = 36,
                Width = 58,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            }, numPaceSec = new() {
                Minimum = 0,
                Maximum = 59,
                Value = 30,
                Left = 244,
                Top = 36,
                Width = 58,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            }, numGrade = new() {
                Minimum = -15,
                Maximum = 25,
                DecimalPlaces = 1,
                Increment = 0.5M,
                Value = 2.0M,
                Left = 178,
                Top = 68,
                Width = 124,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            }, numTemp = new() {
                Minimum = 30,
                Maximum = 120,
                Value = 88,
                Left = 178,
                Top = 100,
                Width = 124,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            }, numHumidity = new() {
                Minimum = 5,
                Maximum = 100,
                Value = 35,
                Left = 178,
                Top = 132,
                Width = 124,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            };
            left.Controls.AddRange(new Control[] { new Label { Text = "1. COURSE & THERMAL INPUTS", Left = 12, Top = 10, AutoSize = true, Font = secF, ForeColor = secC }, new Label { Text = "Raw Pace (min:sec /mi):", Left = 12, Top = 38, AutoSize = true }, numPaceMin, numPaceSec, new Label { Text = "Average Grade (%):", Left = 12, Top = 70, AutoSize = true }, numGrade, new Label { Text = "Temperature (F):", Left = 12, Top = 102, AutoSize = true }, numTemp, new Label { Text = "Humidity (%):", Left = 12, Top = 134, AutoSize = true }, numHumidity });
            NumericUpDown numHours = new() {
                Minimum = 1,
                Maximum = 36,
                DecimalPlaces = 1,
                Increment = 0.5M,
                Value = 4.5M,
                Left = 186,
                Top = 36,
                Width = 118,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            }, numWeight = new() {
                Minimum = 90,
                Maximum = 300,
                Value = 155,
                Left = 186,
                Top = 68,
                Width = 118,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            };
            CheckBox chkHard = new() {
                Text = "Race / Threshold Intensity",
                Checked = true,
                Left = 14,
                Top = 104,
                AutoSize = true
            };
            right.Controls.AddRange(new Control[] { new Label { Text = "2. RACE DURATION & ATHLETE", Left = 12, Top = 10, AutoSize = true, Font = secF, ForeColor = secC }, new Label { Text = "Target Duration (hrs):", Left = 12, Top = 38, AutoSize = true }, numHours, new Label { Text = "Body Weight (lbs):", Left = 12, Top = 70, AutoSize = true }, numWeight, chkHard });
            Panel outCard = new() {
                Location = new Point(14, 238),
                Size = new Size(652, 150),
                Padding = new Padding(12, 10, 12, 8),
                BackColor = palette.CardBg
            };
            RichTextBox rtb = new() {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.None,
                DetectUrls = false,
                BackColor = palette.CardBg,
                ForeColor = palette.TextFg,
                Font = new Font("Segoe UI", 9.6f)
            };
            outCard.Controls.Add(rtb);

            void Recalc() {
                double raw = (double)numPaceMin.Value + ((double)numPaceSec.Value / 60.0);
                var (norm, pen, tier) = RaceFuelingAndEnvironmentEngine.NormalizeEnvironmentPace(raw, (double)numGrade.Value, (double)numTemp.Value, (double)numHumidity.Value);
                TimeSpan ns = TimeSpan.FromMinutes(norm);
                var (carbs, oz, na, totC) = RaceFuelingAndEnvironmentEngine.CalculateRaceFuelingPlan((double)numHours.Value, (double)numWeight.Value, (double)numTemp.Value, chkHard.Checked);
                rtb.Clear();
                using Font hF = new("Segoe UI", 10.0f, FontStyle.Bold), bF = new("Segoe UI", 9.5f, FontStyle.Bold), rF = new("Segoe UI", 9.5f);
                rtb.SelectionFont = hF;
                rtb.SelectionColor = secC;
                rtb.AppendText("1. ENVIRONMENT & HEAT NORMALIZATION\n");
                rtb.SelectionFont = bF;
                rtb.SelectionColor = secC;
                rtb.AppendText("  \u25C6 ");
                rtb.SelectionFont = bF;
                rtb.SelectionColor = palette.TextFg;
                rtb.AppendText("Equivalent Flat/Cool Pace:");
                rtb.SelectionFont = rF;
                rtb.AppendText($" {(int)ns.TotalMinutes}:{ns.Seconds:D2} /mi (Heat Penalty: +{pen:F1}% | {tier})\n\n");
                rtb.SelectionFont = hF;
                rtb.SelectionColor = secC;
                rtb.AppendText($"2. RACE FUELING & HYDRATION TARGETS ({numHours.Value:F1} hrs @ {numTemp.Value}F)\n");
                rtb.SelectionFont = bF;
                rtb.SelectionColor = secC;
                rtb.AppendText("  \u25C6 ");
                rtb.SelectionFont = bF;
                rtb.SelectionColor = palette.TextFg;
                rtb.AppendText("Hourly Intake:");
                rtb.SelectionFont = rF;
                rtb.AppendText($" Carbs: {carbs} g/hr ({totC} g total)  |  Fluids: {oz} oz/hr  |  Sodium: {na} mg/hr\n");
                rtb.SelectionStart = 0;
                rtb.SelectionLength = 0;
            }

            foreach(NumericUpDown n in new[] { numPaceMin, numPaceSec, numGrade, numTemp, numHumidity, numHours, numWeight })
                n.ValueChanged += (_, _) => Recalc();

            chkHard.CheckedChanged += (_, _) => Recalc();
            string help = "1. HEAT & GRADE PACE NORMALIZATION\r\n• Enter observed pace, average course grade, temperature, and humidity to compute equivalent flat, cool-weather effort pace.\r\n\r\n2. RACE FUELING & HYDRATION TARGETS\r\n• Adjust Target Duration, Body Weight, and Race / Threshold Intensity to calculate hourly carbohydrate, fluid, and sodium targets.\r\n\r\n3. EXAMPLES\r\n• Hot Summer Marathon: 8:30 /mi at 2.0% grade, 88F, 35% humidity normalizes to 7:30 /mi (+6.2% High Heat Strain) with 85 g/hr carbs, 26 oz/hr fluids, and 850 mg/hr sodium.";
            Button btnHelp = FormHelpDialog.CreateHelpButton(this, palette, "Heat Strain & Race Fueling — Guide & Examples", "HOW TO USE HEAT STRAIN & FUELING PLANNER", help);
            btnHelp.Location = new Point(478, 400);
            btnHelp.Height = 30;
            Button btnClose = new() {
                Text = "Close",
                Left = 576,
                Top = 400,
                Width = 90,
                Height = 30
            };
            btnClose.Click += (_, _) => Close();
            CancelButton = btnClose;
            Controls.AddRange(new Control[] { banner, left, right, outCard, btnHelp, btnClose });
            FormHelpDialog.ApplyToForm(this, palette);
            Recalc();
        }
    }
}
