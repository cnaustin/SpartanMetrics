// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Theme-aware Future Taper PMC Simulator and ACWR Injury Guardrail dialog.
    /// </summary>
    internal sealed class TaperAndAcwrForm : Form {
        private readonly List<WorkoutSummary> workouts;
        private readonly ThemePalette pal;
        private readonly DateTimePicker dtpRace = new() { Format = DateTimePickerFormat.Short, Width = 105, Value = DateTime.Today.AddDays(28) };
        private readonly NumericUpDown numTaperDays = new() { Minimum = 3, Maximum = 28, Value = 14, Width = 48 };
        private readonly NumericUpDown numTaperPct = new() { Minimum = 20, Maximum = 90, Value = 55, Width = 52 };
        private readonly Label lblAcwr = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold) };
        private readonly Label lblRace = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold) };
        private readonly Panel pnlChart = new() { Dock = DockStyle.Fill };
        private TaperAndAcwrEngine.TaperProjection? proj;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaperAndAcwrForm"/> class.
        /// </summary>
        public TaperAndAcwrForm(IEnumerable<WorkoutSummary> data, ThemePalette? palette = null) {
            workouts = data.ToList();
            pal = palette ?? ThemePalette.Get(AppTheme.Default, false);
            Text = "Future Taper PMC Simulator & ACWR Injury Guardrails";
            Size = new Size(800, 540);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = pal.FormBg;
            ForeColor = pal.TextFg;
            var hdr = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = pal.HeaderBg };
            hdr.Controls.Add(new Label { Text = "FUTURE TAPER PMC SIMULATOR  •  ACWR INJURY GUARDRAILS", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), Location = new Point(16, 14), AutoSize = true });
            var btnHelp = new Button { Text = "? Help", Width = 76, Height = 28, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold), Location = new Point(698, 10) };
            btnHelp.FlatAppearance.BorderSize = 0;
            string helpTitle = "Taper Simulator & ACWR — Complete Guide";
            string helpBanner = "TAPER SIMULATOR, Y-AXIS SCALE & ACWR EXAMPLES";
            string helpBody = "1. WHAT THE Y-AXIS NUMBERS MEAN (TSS / FORM SCALE)\r\n• Top Number (e.g., 142): Peak Fitness (CTL) or Fatigue (ATL) in TSS/day.\r\n• +10 to +25 (Shaded Green Band): Ideal Race-Day Form (TSB) peak window.\r\n• 0 Line: Neutral balance where Fitness (CTL) equals Fatigue (ATL).\r\n• Negative Numbers (e.g., -46): Heavy training fatigue load (TSB < 0).\r\n\r\n2. CORE METRICS\r\n• CTL (Blue — Fitness): 42-day rolling average daily training load.\r\n• ATL (Red — Fatigue): 7-day acute training load.\r\n• TSB (Green — Form): CTL minus ATL. Positive = fresh; Negative = fatigued.\r\n• ACWR (ATL / CTL): Acute-to-Chronic Workload Ratio.\r\n   - 0.80 to 1.30 (Optimal): Safe, productive fitness building.\r\n   - 1.31 to 1.50 (Caution): Heavy load — prioritize sleep & nutrition.\r\n   - Above 1.50 (High Risk): Rapid spike linked to overtraining/injury.\r\n\r\n3. PRACTICAL EXAMPLES\r\n• Example A — Marathon / 50K Ultra Peak:\r\n  Set Race Date 21 days out, Taper Days = 14, Taper Vol % = 55%.\r\n  Watch Fatigue (Red) drop rapidly while Fitness (Blue) holds steady, lifting Form (Green) from -20 up into the +10 to +25 green band on race morning.\r\n• Example B — Over-Tapering Check:\r\n  If Taper Days = 21 and Taper Vol % = 30%, TSB climbs above +25 and CTL drops sharply — meaning too much fitness loss. Increase Taper Vol % to 60%.\r\n• Example C — Fixing an ACWR Spike (> 1.50):\r\n  If ACWR exceeds 1.50 after a big camp, schedule 3–4 easy recovery days (35%–45% normal TSS) until ACWR returns below 1.30.";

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
            var ctrl = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, BackColor = pal.CardBg, Padding = new Padding(14, 8, 14, 4) };
            dtpRace.ValueChanged += (_, _) => Recalc();
            numTaperDays.ValueChanged += (_, _) => Recalc();
            numTaperPct.ValueChanged += (_, _) => Recalc();
            ctrl.Controls.AddRange(new Control[] { new Label { Text = "Race Date:", AutoSize = true, Margin = new Padding(0, 4, 4, 0) }, dtpRace, new Label { Text = "Taper Days:", AutoSize = true, Margin = new Padding(12, 4, 4, 0) }, numTaperDays, new Label { Text = "Taper Vol %:", AutoSize = true, Margin = new Padding(12, 4, 4, 0) }, numTaperPct });
            var info = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, BackColor = pal.FormBg, Padding = new Padding(14, 4, 14, 4), FlowDirection = FlowDirection.TopDown };
            info.Controls.AddRange(new Control[] { lblAcwr, lblRace });
            FormHelpDialog.ApplyToForm(this);
            pnlChart.Paint += (_, e) => {
                if(proj == null || proj.Points.Count < 2)
                    return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int L = 54, R = 24, T = 30, B = 36, W = pnlChart.Width - L - R, H = pnlChart.Height - T - B;

                if(W < 60 || H < 60)
                    return;

                double minY = Math.Min(-25, proj.Points.Min(p => p.Tsb) - 5), maxY = Math.Max(40, proj.Points.Max(p => Math.Max(p.Ctl, p.Atl)) + 8);
                float Y(double v) => T + H - (float)((v - minY) / (maxY - minY)) * H;
                using(var peakBr = new SolidBrush(Color.FromArgb(32, 16, 185, 129)))
                    g.FillRectangle(peakBr, L, Y(25), W, Math.Max(2, Y(10) - Y(25)));
                using var gp = new Pen(pal.GridColor, 1f) { DashStyle = DashStyle.Dot };
                using var fn = new Font("Segoe UI", 8.5f);
                using var fb = new SolidBrush(pal.MutedFg);

                foreach(double v in new[] {
    minY, 0, 10, 25, maxY }) {
                    float y = Y(v);
                    g.DrawLine(gp, L, y, L + W, y);
                    g.DrawString($"{v:0}", fn, fb, 10, y - 7);
                }

                void Line(Func<TaperAndAcwrEngine.PmcPoint, double> sel, Color col) {
                    var pts = proj.Points.Select((p, i) => new PointF(L + (W * i) / (float)(proj.Points.Count - 1), Y(sel(p)))).ToArray();
                    using var pen = new Pen(col, 2.2f);
                    g.DrawLines(pen, pts);
                }
                Line(p => p.Ctl, Color.FromArgb(56, 189, 248));
                Line(p => p.Atl, Color.FromArgb(239, 68, 68));
                Line(p => p.Tsb, Color.FromArgb(16, 185, 129));
                int todayIdx = proj.Points.FindLastIndex(p => !p.IsFuture);

                if(todayIdx > 0) {
                    float tx = L + (W * todayIdx) / (float)(proj.Points.Count - 1);
                    using var tp = new Pen(Color.FromArgb(234, 179, 8), 1.6f) { DashStyle = DashStyle.Dash };
                    g.DrawLine(tp, tx, T, tx, T + H);
                    g.DrawString("Today", fn, fb, tx + 4, T + 2);
                }

                g.DrawString("TSS/Form", fn, fb, 6, 8);
                g.DrawString("— Fitness CTL (Blue)   — Fatigue ATL (Red)   — Form TSB (Green)   [Shaded: +10 to +25 Race Peak]", fn, fb, L, 8);
            };
            var bot = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = pal.CardBg };
            var btnClose = new Button { Text = "Close", Width = 96, Height = 30, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), DialogResult = DialogResult.Cancel, Location = new Point(678, 9) };
            btnClose.FlatAppearance.BorderSize = 0;
            bot.Controls.Add(btnClose);
            FormHelpDialog.ApplyToForm(this);
            CancelButton = btnClose;
            Controls.Add(pnlChart);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(info);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(ctrl);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(hdr);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(bot);
            FormHelpDialog.ApplyToForm(this);
            Recalc();
        }

        /// <summary>
        /// Recalculates ACWR and future taper projection curves.
        /// </summary>
        private void Recalc() {
            proj = TaperAndAcwrEngine.Simulate(workouts, dtpRace.Value, (int)numTaperDays.Value, (int)numTaperPct.Value);
            lblAcwr.Text = $"Current Load: CTL {proj.CurrentCtl:0.0} • ATL {proj.CurrentAtl:0.0} • TSB {proj.CurrentTsb:+0.0;-0.0;0.0}   |   ACWR: {proj.Acwr:0.00} ({proj.AcwrStatus})";
            lblRace.Text = $"Projected Race Day ({dtpRace.Value:yyyy-MM-dd}): CTL {proj.RaceDayCtl:0.0} • Form (TSB) {proj.RaceDayTsb:+0.0;-0.0;0.0}   →   {proj.RaceVerdict}";
            pnlChart.Invalidate();
        }
    }
}

