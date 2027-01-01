// ============================================================================
// File:        RacePaceCalculatorForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/31/2026
// Description: Standalone multi-sport race pace, speed, and checkpoint split
//              calculator dialog with KPI cards and Fixed Time support.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Standalone multi-sport calculator dialog displaying live target pace, speed,
    /// KPI cards, and checkpoint splits under the Training menu.
    /// </summary>
    internal sealed class RacePaceCalculatorForm : Form {
        private const double MilesToKm = 1.609344, MetersPerMile = 1609.344, YardsPerMile = 1760.0;
        private readonly ThemePalette palette;
        private readonly bool isMetric;
        private readonly ComboBox cmbPreset = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
        private readonly CheckBox chkFixedTime = new() { Text = "Fixed Time", AutoSize = true, Padding = new Padding(10, 4, 0, 0) };
        private readonly NumericUpDown numMiles = new() { Minimum = 0m, Maximum = 50000m, DecimalPlaces = 2, Value = 0m, Width = 92 };
        private readonly Label lblSingleDist = new() { Text = "Distance (mi):", AutoSize = true, Padding = new Padding(0, 5, 6, 0) };
        private readonly Label lblFixedNote = new() { Text = "Time-only event — enter duration above.", AutoSize = true, Padding = new Padding(0, 5, 0, 0), Visible = false };
        private readonly Label lblSwim = new() { Text = "Swim (yd):", AutoSize = true };
        private readonly NumericUpDown numSwim = new() { Minimum = 0m, Maximum = 20000m, DecimalPlaces = 0, Increment = 50m, Value = 0m, Width = 64 };
        private readonly Label lblBike = new() { Text = "Bike (mi):", AutoSize = true };
        private readonly NumericUpDown numBike = new() { Minimum = 0m, Maximum = 1000m, DecimalPlaces = 2, Value = 0m, Width = 66 };
        private readonly Label lblRun = new() { Text = "Run (mi):", AutoSize = true };
        private readonly NumericUpDown numRun = new() { Minimum = 0m, Maximum = 500m, DecimalPlaces = 2, Value = 0m, Width = 64 };
        private readonly NumericUpDown numHrs = new() { Minimum = 0, Maximum = 200, Value = 0, Width = 54 };
        private readonly NumericUpDown numMins = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 54 };
        private readonly NumericUpDown numSecs = new() { Minimum = 0, Maximum = 59, Value = 0, Width = 54 };
        private readonly Button btnPaces = new() { Text = "Calculate Paces", Width = 136, Height = 29 };
        private readonly Button btnClose = new() { Text = "Close", Width = 96, Height = 32 };
        private readonly Label lblKpi1Title = new(), lblKpi1Val = new(), lblKpi1Sub = new();
        private readonly Label lblKpi2Title = new(), lblKpi2Val = new(), lblKpi2Sub = new();
        private readonly Label lblKpi3Title = new(), lblKpi3Val = new(), lblKpi3Sub = new();
        private readonly DataGridView dgvSplits = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.None };
        private readonly Panel singleFlowHost = new() { Dock = DockStyle.Fill, Margin = Padding.Empty };
        private readonly TableLayoutPanel triGrid = new() { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, Margin = Padding.Empty, Visible = false };
        private bool isResetting;

        /// <summary>
        /// Initializes a new instance of the <see cref="RacePaceCalculatorForm"/> dialog.
        /// </summary>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="useMetric">True for Metric units; false for Imperial units.</param>
        public RacePaceCalculatorForm(ThemePalette activePalette, bool useMetric = false) {
            palette = activePalette;
            isMetric = useMetric;
            Text = "Race Pace & Split Calculator";
            Size = new Size(1040, 585);
            MinimumSize = new Size(960, 540);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            Icon = Icon.FromHandle(CreateCalculatorBitmap().GetHicon());
            BuildUi();
            ApplyPresetSelection();
        }

        /// <summary>
        /// Creates a 28x28 stopwatch icon for the Training menu item and dialog title bar.
        /// </summary>
        /// <returns>A rendered <see cref="Bitmap"/> icon.</returns>
        public static Bitmap CreateCalculatorBitmap() {
            var bmp = new Bitmap(28, 28);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.FromArgb(14, 165, 233));
            using var ring = new Pen(Color.White, 2.2f);
            using var hand = new Pen(Color.FromArgb(250, 204, 21), 2.2f);
            g.FillEllipse(bg, 1, 1, 26, 26);
            g.DrawEllipse(ring, 6, 7, 16, 16);
            g.DrawLine(ring, 11, 4, 17, 4);
            g.DrawLine(hand, 14, 15, 14, 10);
            g.DrawLine(hand, 14, 15, 18, 15);
            return bmp;
        }

        /// <summary>
        /// Builds the Event, Target Time, and Distance input cards, KPI strip, and split grid.
        /// </summary>
        private void BuildUi() {
            string u = isMetric ? "km" : "mi", swimU = isMetric ? "m" : "yd";
            double f = isMetric ? MilesToKm : 1.0;
            Font lf = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
            lblSingleDist.ForeColor = lblSwim.ForeColor = lblBike.ForeColor = lblRun.ForeColor = palette.TextFg;
            lblSingleDist.Font = lblSwim.Font = lblBike.Font = lblRun.Font = lf;
            lblSwim.Text = $"Swim ({swimU}):";
            lblBike.Text = $"Bike ({u}):";
            lblRun.Text = $"Run ({u}):";
            lblFixedNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblFixedNote.Font = new Font("Segoe UI", 8.75f, FontStyle.Italic);

            var hdr = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = palette.HeaderBg };
            hdr.Controls.Add(new Label { Text = "RACE PACE, SPEED && SPLIT CALCULATOR", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 7) });
            hdr.Controls.Add(new Label { Text = "Configure event parameters to view target KPI cards and checkpoint splits", ForeColor = Color.FromArgb(215, 224, 238), Font = new Font("Segoe UI", 8.75f), AutoSize = true, Location = new Point(16, 28) });

            cmbPreset.Items.AddRange(new object[] {
                "Run", "Bike", "Swim", "Triathlon (Custom)", "Sprint Triathlon", "Olympic Triathlon", "Half Ironman 70.3", "Full Ironman 140.6",
                $"5K Run ({3.11 * f:F2} {u})", $"10K Run ({6.21 * f:F2} {u})", $"Half Marathon ({13.11 * f:F2} {u})", $"Marathon ({26.22 * f:F2} {u})",
                $"50K Ultra ({31.07 * f:F2} {u})", $"50 Mile Ultra ({50.00 * f:F2} {u})", $"100K Ultra ({62.14 * f:F2} {u})", $"100 Mile Ultra ({100.00 * f:F2} {u})",
                $"Spartathlon ({152.86 * f:F2} {u})", $"Metric Century Ride ({62.14 * f:F2} {u})", $"Century Ride ({100.00 * f:F2} {u})", "Open Water Swim"
            });
            cmbPreset.SelectedIndex = 0;
            cmbPreset.SelectedIndexChanged += (_, _) => ApplyPresetSelection();
            chkFixedTime.ForeColor = palette.TextFg;
            chkFixedTime.Font = lf;
            chkFixedTime.CheckedChanged += (_, _) => { if(!isResetting) OnFixedTimeToggled(); };

            foreach(NumericUpDown n in new[] { numMiles, numSwim, numBike, numRun, numHrs, numMins, numSecs }) {
                n.ValueChanged += (_, _) => { if(!isResetting) CalculatePaces(); };
                n.Enter += (_, _) => n.Select(0, n.Text.Length);
                n.MouseUp += (_, _) => { if(n.Controls.Count > 1 && n.Controls[1] is TextBox tb && tb.SelectionLength == 0) n.Select(0, n.Text.Length); };
            }

            btnPaces.FlatStyle = FlatStyle.Flat;
            btnPaces.FlatAppearance.BorderSize = 0;
            btnPaces.BackColor = palette.PrimaryAccent;
            btnPaces.ForeColor = Color.White;
            btnPaces.Font = lf;
            btnPaces.Cursor = Cursors.Hand;
            btnPaces.Click += (_, _) => CalculatePaces();

            Panel MakeInputCard(string sectionTitle, Color stripeColor, Padding margin, Control content) {
                var card = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Margin = margin, BorderStyle = BorderStyle.FixedSingle };
                var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = stripeColor };
                var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(12, 8, 10, 8), BackColor = palette.CardBg };
                body.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
                body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                body.Controls.Add(new Label { Text = sectionTitle, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold) }, 0, 0);
                body.Controls.Add(content, 0, 1);
                card.Controls.Add(body);
                card.Controls.Add(stripe);
                return card;
            }

            TableLayoutPanel MakeCenteredRow(params Control[] items) {
                var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = items.Length, RowCount = 1, Margin = Padding.Empty, BackColor = palette.CardBg };
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                for(int i = 0; i < items.Length; i++) {
                    row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    items[i].Dock = DockStyle.None;
                    items[i].Anchor = AnchorStyles.Left;
                    items[i].Margin = new Padding(0, 0, i == items.Length - 1 ? 0 : 6, 0);
                    row.Controls.Add(items[i], i, 0);
                }

                return row;
            }

            var editorCard = new TableLayoutPanel { Dock = DockStyle.Top, Height = 136, ColumnCount = 2, RowCount = 2, BackColor = palette.FormBg, Margin = Padding.Empty };
            editorCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            editorCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            editorCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));
            editorCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));

            cmbPreset.Width = 245;
            chkFixedTime.Padding = new Padding(10, 0, 0, 0);
            var r1Left = MakeCenteredRow(cmbPreset, chkFixedTime);

            lblSingleDist.Padding = Padding.Empty;
            lblFixedNote.Padding = Padding.Empty;
            numMiles.Width = 110;
            var singleRow = MakeCenteredRow(lblSingleDist, numMiles, lblFixedNote);
            singleFlowHost.Controls.Add(singleRow);

            triGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            for(int c = 0; c < 6; c++)
                triGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            lblSwim.Dock = lblBike.Dock = lblRun.Dock = DockStyle.None;
            lblSwim.Anchor = lblBike.Anchor = lblRun.Anchor = AnchorStyles.Left;
            lblSwim.Margin = new Padding(0, 0, 6, 0);
            lblBike.Margin = new Padding(28, 0, 6, 0);
            lblRun.Margin = new Padding(28, 0, 6, 0);
            numSwim.Width = 84;
            numBike.Width = 84;
            numRun.Width = 84;
            numSwim.Dock = numBike.Dock = numRun.Dock = DockStyle.None;
            numSwim.Anchor = numBike.Anchor = numRun.Anchor = AnchorStyles.Left;
            numSwim.Margin = numBike.Margin = numRun.Margin = Padding.Empty;
            triGrid.Controls.Add(lblSwim, 0, 0);
            triGrid.Controls.Add(numSwim, 1, 0);
            triGrid.Controls.Add(lblBike, 2, 0);
            triGrid.Controls.Add(numBike, 3, 0);
            triGrid.Controls.Add(lblRun, 4, 0);
            triGrid.Controls.Add(numRun, 5, 0);

            var distHost = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            distHost.Controls.Add(triGrid);
            distHost.Controls.Add(singleFlowHost);

            numHrs.Width = 56;
            numMins.Width = 54;
            numSecs.Width = 54;
            var lblH = new Label { Text = "h", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Margin = new Padding(0, 0, 8, 0) };
            var lblM = new Label { Text = "m", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Margin = new Padding(0, 0, 8, 0) };
            var lblS = new Label { Text = "s", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Margin = new Padding(0, 0, 16, 0) };
            var r1Right = MakeCenteredRow(numHrs, lblH, numMins, lblM, numSecs, lblS, btnPaces);

            var cardEvent = MakeInputCard("1. EVENT && MODE", palette.PrimaryAccent, new Padding(0, 0, 5, 4), r1Left);
            var cardTime = MakeInputCard("2. TARGET TIME && CALCULATE", Color.FromArgb(217, 119, 6), new Padding(5, 0, 0, 4), r1Right);
            var cardDist = MakeInputCard("3. DISTANCE(S)", Color.FromArgb(13, 148, 136), new Padding(0, 4, 0, 0), distHost);

            editorCard.Controls.Add(cardEvent, 0, 0);
            editorCard.Controls.Add(cardTime, 1, 0);
            editorCard.Controls.Add(cardDist, 0, 1);
            editorCard.SetColumnSpan(cardDist, 2);

            Panel MakeKpi(Color accent, Padding margin, Label tLbl, Label vLbl, Label sLbl) {
                var c = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Margin = margin, BorderStyle = BorderStyle.FixedSingle };
                var bar = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
                var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 7, 10, 7), BackColor = palette.CardBg };
                tLbl.Dock = DockStyle.Top;
                tLbl.Height = 17;
                tLbl.Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold);
                tLbl.ForeColor = Color.FromArgb(100, 116, 139);
                vLbl.Dock = DockStyle.Top;
                vLbl.Height = 30;
                vLbl.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
                vLbl.ForeColor = palette.TextFg;
                sLbl.Dock = DockStyle.Fill;
                sLbl.Font = new Font("Segoe UI", 8.25f);
                sLbl.ForeColor = accent;
                body.Controls.Add(sLbl);
                body.Controls.Add(vLbl);
                body.Controls.Add(tLbl);
                c.Controls.Add(body);
                c.Controls.Add(bar);
                return c;
            }

            var kpiStrip = new TableLayoutPanel { Dock = DockStyle.Top, Height = 92, ColumnCount = 3, RowCount = 1, BackColor = palette.FormBg, Margin = Padding.Empty, Padding = new Padding(0, 0, 0, 2) };
            kpiStrip.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            kpiStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            kpiStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            kpiStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            kpiStrip.Controls.Add(MakeKpi(palette.PrimaryAccent, new Padding(0, 0, 5, 0), lblKpi1Title, lblKpi1Val, lblKpi1Sub), 0, 0);
            kpiStrip.Controls.Add(MakeKpi(Color.FromArgb(13, 148, 136), new Padding(5, 0, 5, 0), lblKpi2Title, lblKpi2Val, lblKpi2Sub), 1, 0);
            kpiStrip.Controls.Add(MakeKpi(Color.FromArgb(217, 119, 6), new Padding(5, 0, 0, 0), lblKpi3Title, lblKpi3Val, lblKpi3Sub), 2, 0);

            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, BorderStyle = BorderStyle.FixedSingle };
            dgvSplits.BackgroundColor = palette.CardBg;
            dgvSplits.GridColor = Color.FromArgb(226, 232, 240);
            dgvSplits.EnableHeadersVisualStyles = false;
            dgvSplits.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvSplits.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.HeaderBg;
            dgvSplits.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSplits.ColumnHeadersDefaultCellStyle.Font = lf;
            dgvSplits.ColumnHeadersHeight = 26;
            dgvSplits.DefaultCellStyle.BackColor = palette.CardBg;
            dgvSplits.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvSplits.DefaultCellStyle.Font = new Font("Segoe UI", 9.25f);
            dgvSplits.RowTemplate.Height = 23;
            dgvSplits.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvSplits.DefaultCellStyle.SelectionBackColor = palette.CardBg;
            dgvSplits.DefaultCellStyle.SelectionForeColor = palette.TextFg;
            dgvSplits.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dgvSplits.AlternatingRowsDefaultCellStyle.SelectionForeColor = palette.TextFg;
            dgvSplits.DataBindingComplete += (_, _) => {
                if(dgvSplits.Columns.Contains("TargetPaceOrSpeed"))
                    dgvSplits.Columns["TargetPaceOrSpeed"].HeaderText = "Target Pace / Speed";

                if(dgvSplits.Columns.Contains("Checkpoint"))
                    dgvSplits.Columns["Checkpoint"].FillWeight = 20f;

                if(dgvSplits.Columns.Contains("TargetPaceOrSpeed")) {
                    dgvSplits.Columns["TargetPaceOrSpeed"].HeaderText = "Target Pace / Speed";
                    dgvSplits.Columns["TargetPaceOrSpeed"].FillWeight = 28f;
                }

                if(dgvSplits.Columns.Contains("ElapsedSplit")) {
                    dgvSplits.Columns["ElapsedSplit"].HeaderText = "Elapsed Split";
                    dgvSplits.Columns["ElapsedSplit"].FillWeight = 52f;
                }
            };
            gridCard.Controls.Add(dgvSplits);

            string helpText = "1. LIVE CALCULATION & PRESETS\r\n• Select a discipline or race preset; changing presets resets inputs automatically.\r\n• Press Tab between fields to highlight the value and type immediately—KPI cards and splits update live.\r\n\r\n2. EXAMPLES BY DISCIPLINE\r\n• Run (10-Mile Race): Run, Distance = 10.00 mi, Time = 1 h 25 m 0 s -> 8:30 /mi (7.06 mph) with splits at 1 mi, 5K, 10K, and Finish.\r\n• Bike (Metric Century): Metric Century Ride (62.14 mi), Time = 3 h 15 m 0 s -> 19.12 mph with splits at 10, 25, 40, 50 mi, and Finish.\r\n• Swim (Open Water Swim): Open Water Swim, Distance = 2000 yd, Time = 0 h 30 m 0 s -> 1:30 /100yd with splits at 100, 250, 500, 1000 yd, 1 Mile, and Finish.\r\n• Triathlon (Olympic): Olympic Triathlon (1640 yd Swim / 24.80 mi Bike / 6.20 mi Run), Time = 2 h 30 m 0 s -> leg split times & paces.\r\n• Fixed-Time (12-Hour Ultra): Run or Bike + check Fixed Time, Time = 12 h 0 m 0 s -> required pace/speed milestones.";

            var bot = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = palette.SecondaryAccent;
            btnClose.ForeColor = Color.White;
            btnClose.Font = lf;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (_, _) => Close();
            bot.Controls.Add(btnClose);
            bot.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Race Pace & Split Calculator — Guide & Examples", "HOW TO USE THE RACE PACE & SPLIT CALCULATOR", helpText));

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 10) };
            host.Controls.Add(gridCard);
            host.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            host.Controls.Add(kpiStrip);
            host.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            host.Controls.Add(editorCard);
            host.Controls.Add(bot);
            Controls.Add(host);
            Controls.Add(hdr);
        }

        /// <summary>
        /// Resets all inputs and configures distance controls when the preset changes.
        /// </summary>
        private void ApplyPresetSelection() {
            isResetting = true;
            try {
                int idx = cmbPreset.SelectedIndex;
                numHrs.Value = numMins.Value = numSecs.Value = 0;
                numMiles.Value = numSwim.Value = numBike.Value = numRun.Value = 0;
                bool supportsFixed = idx == 0 || idx == 1;
                chkFixedTime.Visible = supportsFixed;

                if(!supportsFixed)
                    chkFixedTime.Checked = false;

                OnFixedTimeToggled();
            }
            finally { isResetting = false; }
            CalculatePaces();
        }

        /// <summary>
        /// Toggles distance inputs between standard distance mode, Triathlon legs, and Fixed Time.
        /// </summary>
        private void OnFixedTimeToggled() {
            int idx = cmbPreset.SelectedIndex;
            bool isTri = idx >= 3 && idx <= 7, isSwim = idx == 2 || idx == 19, isFixed = (idx == 0 || idx == 1) && chkFixedTime.Checked;
            string landU = isMetric ? "km" : "mi", swimU = isMetric ? "m" : "yd";
            decimal landF = isMetric ? (decimal)MilesToKm : 1.0m;

            triGrid.Visible = isTri;
            singleFlowHost.Visible = !isTri;
            lblSingleDist.Visible = numMiles.Visible = !isTri && !isFixed;
            lblFixedNote.Text = idx == 1 ? "Fixed-time Bike — enter duration above." : "Fixed-time Run — enter duration above.";
            lblFixedNote.Visible = isFixed;

            if(isTri) {
                (decimal swimYd, decimal swimM, decimal bikeMi, decimal runMi) = idx switch {
                    4 => (400m, 366m, 12.00m, 3.10m),
                    5 => (1640m, 1500m, 24.80m, 6.20m),
                    6 => (2112m, 1931m, 56.00m, 13.10m),
                    7 => (4224m, 3862m, 112.00m, 26.20m),
                    _ => (0m, 0m, 0m, 0m)
                };
                numSwim.Value = isMetric ? swimM : swimYd;
                numBike.Value = Math.Round(bikeMi * landF, 2);
                numRun.Value = Math.Round(runMi * landF, 2);
            }
            else if(isSwim) {
                lblSingleDist.Text = $"Distance ({swimU}):";
                numMiles.DecimalPlaces = 0;
                numMiles.Increment = 50m;
                numMiles.Value = 0m;
            }
            else if(!isFixed) {
                lblSingleDist.Text = $"Distance ({landU}):";
                numMiles.DecimalPlaces = 2;
                numMiles.Increment = 1m;

                decimal baseMi = idx switch {
                    8 => 3.11m,
                    9 => 6.21m,
                    10 => 13.11m,
                    11 => 26.22m,
                    12 => 31.07m,
                    13 => 50.00m,
                    14 => 62.14m,
                    15 => 100.00m,
                    16 => 152.86m,
                    17 => 62.14m,
                    18 => 100.00m,
                    _ => 0m
                };
                numMiles.Value = Math.Round(baseMi * landF, 2);
            }

            if(!isResetting)
                CalculatePaces();
        }

        /// <summary>
        /// Updates the three summary KPI cards.
        /// </summary>
        private void SetKpis(string t1, string v1, string s1, string t2, string v2, string s2, string t3, string v3, string s3) {
            lblKpi1Title.Text = t1;
            lblKpi1Val.Text = v1;
            lblKpi1Sub.Text = s1;
            lblKpi2Title.Text = t2;
            lblKpi2Val.Text = v2;
            lblKpi2Sub.Text = s2;
            lblKpi3Title.Text = t3;
            lblKpi3Val.Text = v3;
            lblKpi3Sub.Text = s3;
        }

        /// <summary>
        /// Computes target pace, average speed, KPI cards, and checkpoint split rows.
        /// </summary>
        private void CalculatePaces() {
            int idx = cmbPreset.SelectedIndex;
            bool isTri = idx >= 3 && idx <= 7, isSwim = idx == 2 || idx == 19, isBike = idx == 1 || idx == 17 || idx == 18, isFixed = (idx == 0 || idx == 1) && chkFixedTime.Checked;
            double f = isMetric ? MilesToKm : 1.0, swimF = isMetric ? MetersPerMile : YardsPerMile;
            double sMi = isTri ? (double)numSwim.Value / swimF : 0, bMi = isTri ? (double)numBike.Value / f : 0, rMi = isTri ? (double)numRun.Value / f : 0;
            double distMi = isTri ? (sMi + bMi + rMi) : (isSwim ? (double)numMiles.Value / swimF : (double)numMiles.Value / f);
            double entered = distMi * f, totalSec = ((double)numHrs.Value * 3600.0) + ((double)numMins.Value * 60.0) + (double)numSecs.Value;
            string u = isMetric ? "km" : "mi", swimU = isMetric ? "m" : "yd";
            var rows = new List<object>();

            if(isFixed) {
                if(totalSec <= 0) {
                    SetKpis("MODE", idx == 1 ? "Fixed-Time Bike" : "Fixed-Time Run", "Time-only target", "FIXED DURATION", "0:00:00", "Enter H : M : S", "MILESTONES", "--", "Awaiting time");
                    dgvSplits.DataSource = new List<object> { new { Checkpoint = "--", TargetPaceOrSpeed = "--", ElapsedSplit = "--" } };
                    return;
                }
                double hrs = totalSec / 3600.0;
                double[] targets = idx == 1 ? (isMetric ? new[] { 60.0, 100.0, 140.0, 160.934, 200.0, 250.0 } : new[] { 40.0, 60.0, 80.0, 100.0, 125.0, 150.0 }) : (isMetric ? new[] { 40.0, 50.0, 80.0, 100.0, 120.0, 160.934 } : new[] { 25.0, 40.0, 50.0, 62.1371, 75.0, 100.0 });
                foreach(double d in targets) {
                    double paceMin = (totalSec / 60.0) / d;
                    string lbl = !isMetric && Math.Abs(d - 62.1371) < 0.01 ? "100K (62.1 mi)" : $"{d:F0} {u}";
                    string req = idx == 1
                        ? $"{d / hrs:F1} {(isMetric ? "km/h" : "mph")}"
                        : $"{DashboardLogic.FormatPaceMinutes(paceMin)} /{u}  ({d / hrs:F2} {u}/hr)";

                    var pts = new List<string>();
                    double[] checks = idx == 1
                        ? (isMetric ? new[] { 40.0, 100.0, 160.934 } : new[] { 25.0, 50.0, 100.0 })
                        : (isMetric ? new[] { 10.0, 42.195, 80.0 } : new[] { 10.0, 26.2188, 50.0 });

                    foreach(double c in checks) {
                        if(c < d - 0.5) {
                            string cLbl = !isMetric && Math.Abs(c - 26.2188) < 0.01 ? "Marathon" : (isMetric && Math.Abs(c - 42.195) < 0.01 ? "Marathon" : $"{c:F0} {u}");
                            pts.Add($"{cLbl}: {FormatSplit(paceMin, c)}");
                        }
                    }

                    if(pts.Count == 0)
                        pts.Add($"Halfway ({d / 2.0:F1} {u}): {FormatHms(totalSec / 2.0)}");
                    rows.Add(new {
                        Checkpoint = lbl,
                        TargetPaceOrSpeed = req,
                        ElapsedSplit = string.Join("  •  ", pts)
                    });
                }
                SetKpis("EVENT MODE", idx == 1 ? "Fixed-Time Bike" : "Fixed-Time Run", "Duration-capped", "FIXED DURATION", FormatHms(totalSec), $"{hrs:F2} hours", "TARGET BENCHMARKS", $"{targets.Length} Milestones", "See table below");
                dgvSplits.DataSource = rows;
                return;
            }

            if(distMi <= 0 || totalSec <= 0) {
                SetKpis("TARGET PACE", "--", "Enter distance && time", "AVERAGE SPEED", "--", "Live calculation", "DISTANCE && GOAL", "--", "Select preset above");
                dgvSplits.DataSource = new List<object> { new { Checkpoint = "--", TargetPaceOrSpeed = "--", ElapsedSplit = "--" } };
                return;
            }

            RacePlanSummary plan = DashboardLogic.CalculateRacePlan(new TargetRaceEntry { Name = "Calc", Sport = "Multi-Sport", RaceDate = DateTime.Today, DistanceMiles = distMi, GoalDurationSeconds = totalSec }, DateTime.Today);
            string spd = isMetric ? $"{plan.RequiredSpeedMph * MilesToKm:F2} km/h" : $"{plan.RequiredSpeedMph:F2} mph";
            string altSpd = isMetric ? $"{plan.RequiredSpeedMph:F2} mph" : $"{plan.RequiredSpeedMph * MilesToKm:F2} km/h";

            if(isTri) {
                double sSec = totalSec * 0.12, bSec = totalSec * 0.53, rSec = totalSec - sSec - bSec;
                double sPace = sMi > 0 ? (sSec / 60.0) / ((sMi * swimF) / 100.0) : 0, bSpd = bSec > 0 ? (bMi * f) / (bSec / 3600.0) : 0, rPace = rMi > 0 ? (rSec / 60.0) / (rMi * f) : 0;
                SetKpis("TRIATHLON AVG SPEED", spd, altSpd, "RUN LEG TARGET", $"{DashboardLogic.FormatPaceMinutes(rPace)} /{u}", $"Bike: {bSpd:F1} {(isMetric ? "km/h" : "mph")}", "TOTAL DISTANCE", $"{entered:F2} {u}", $"Goal: {FormatHms(totalSec)}");
                rows.Add(new {
                    Checkpoint = $"Swim ({numSwim.Value:F0} {swimU})",
                    TargetPaceOrSpeed = $"{DashboardLogic.FormatPaceMinutes(sPace)} /100{swimU}",
                    ElapsedSplit = FormatHms(sSec)
                });
                rows.Add(new {
                    Checkpoint = $"Bike ({numBike.Value:F1} {u})",
                    TargetPaceOrSpeed = $"{bSpd:F1} {(isMetric ? "km/h" : "mph")}",
                    ElapsedSplit = FormatHms(bSec)
                });
                rows.Add(new {
                    Checkpoint = $"Run ({numRun.Value:F1} {u})",
                    TargetPaceOrSpeed = $"{DashboardLogic.FormatPaceMinutes(rPace)} /{u}",
                    ElapsedSplit = FormatHms(rSec)
                });
                rows.Add(new {
                    Checkpoint = "Total Finish",
                    TargetPaceOrSpeed = spd,
                    ElapsedSplit = FormatHms(totalSec)
                });
                dgvSplits.DataSource = rows;
                return;
            }

            void AddLandRows(double pacePerU, string paceText, params (string lbl, double d)[] markers) {
                foreach(var m in markers)
                    if(m.d > 0 && m.d < entered - 0.001)
                        rows.Add(new {
                            Checkpoint = m.lbl,
                            TargetPaceOrSpeed = paceText,
                            ElapsedSplit = FormatSplit(pacePerU, m.d)
                        });

                if(rows.Count == 0)
                    foreach(double pct in new[] { 0.25, 0.50, 0.75 })
                        rows.Add(new {
                            Checkpoint = $"{entered * pct:F2} {u}",
                            TargetPaceOrSpeed = paceText,
                            ElapsedSplit = FormatSplit(pacePerU, entered * pct)
                        });

                rows.Add(new {
                    Checkpoint = $"Finish ({entered:F2} {u})",
                    TargetPaceOrSpeed = paceText,
                    ElapsedSplit = FormatHms(totalSec)
                });
                dgvSplits.DataSource = rows;
            }

            if(isBike) {
                string bPace = $"{DashboardLogic.FormatPaceMinutes(isMetric ? plan.RequiredPaceMinPerKm : plan.RequiredPaceMinPerMile)} /{u}";
                SetKpis("CYCLING SPEED", spd, altSpd, "EQUIVALENT PACE", bPace, "Steady effort", "DISTANCE && GOAL", $"{entered:F2} {u}", $"Goal: {FormatHms(totalSec)}");
                if(isMetric)
                    AddLandRows(plan.RequiredPaceMinPerKm, spd, ("10 km", 10), ("20 km", 20), ("40 km", 40), ("50 km", 50), ("100 km", 100));
                else
                    AddLandRows(plan.RequiredPaceMinPerMile, spd, ("10 mi", 10), ("25 mi", 25), ("40 mi", 40), ("50 mi", 50), ("100K (62.1 mi)", 62.1371), ("100 mi", 100));
                return;
            }

            if(isSwim) {
                double p100m = plan.RequiredPaceMinPerKm / 10.0, totalSwim = (double)numMiles.Value;
                string swPaceTxt = isMetric ? $"{DashboardLogic.FormatPaceMinutes(p100m)} /100m" : $"{DashboardLogic.FormatPaceMinutes(plan.RequiredPacePer100Yards)} /100yd";
                SetKpis("SWIM TARGET PACE", swPaceTxt, "Per 100" + swimU, "AVERAGE SPEED", spd, altSpd, "SWIM DISTANCE", $"{totalSwim:F0} {swimU}", $"Goal: {FormatHms(totalSec)}");
                foreach(double m in isMetric ? new[] { 100.0, 200.0, 400.0, 800.0, 1500.0, 3000.0 } : new[] { 100.0, 250.0, 500.0, 1000.0, 1760.0, 3520.0 })
                    if(m < totalSwim - 1.0)
                        rows.Add(new {
                            Checkpoint = $"{m:F0} {swimU}",
                            TargetPaceOrSpeed = swPaceTxt,
                            ElapsedSplit = FormatHms((isMetric ? p100m : plan.RequiredPacePer100Yards) * (m / 100.0) * 60.0)
                        });
                rows.Add(new {
                    Checkpoint = $"Finish ({totalSwim:F0} {swimU})",
                    TargetPaceOrSpeed = swPaceTxt,
                    ElapsedSplit = FormatHms(totalSec)
                });
                dgvSplits.DataSource = rows;
                return;
            }

            string rPaceTxt = isMetric ? $"{DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerKm)} /km" : $"{DashboardLogic.FormatPaceMinutes(plan.RequiredPaceMinPerMile)} /mi";
            SetKpis("RUN TARGET PACE", rPaceTxt, "Required average", "AVERAGE SPEED", spd, altSpd, "RUN DISTANCE", $"{entered:F2} {u}", $"Goal: {FormatHms(totalSec)}");

            if(isMetric)
                AddLandRows(plan.RequiredPaceMinPerKm, rPaceTxt, ("1 km", 1), ("5K", 5), ("10K", 10), ("Half Marathon", 21.0975), ("Marathon", 42.195), ("50K", 50), ("100K", 100));
            else
                AddLandRows(plan.RequiredPaceMinPerMile, rPaceTxt, ("1 mi", 1), ("5K", 3.10686), ("10K", 6.21371), ("Half Marathon", 13.1094), ("Marathon", 26.2188), ("50K", 31.0686), ("50 mi", 50), ("100K", 62.1371), ("100 mi", 100));
        }

        private static string FormatHms(double s) => s <= 0 ? "--" : $"{(int)TimeSpan.FromSeconds(s).TotalHours}:{TimeSpan.FromSeconds(s).Minutes:D2}:{TimeSpan.FromSeconds(s).Seconds:D2}";
        private static string FormatSplit(double pace, double d) => pace <= 0 ? "--" : FormatHms(pace * d * 60.0);
    }
}