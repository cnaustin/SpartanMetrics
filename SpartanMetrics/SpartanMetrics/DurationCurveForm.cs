// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Displays Mean Maximal Pace/Power Duration Curves, Critical Pace/eFTP, and D'/W' metrics.
    /// </summary>
    internal sealed class DurationCurveForm : Form {
        private readonly List<WorkoutSummary> workouts;
        private readonly ThemePalette pal;
        private readonly ComboBox cmbSport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
        private readonly Label lblStat1 = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold) };
        private readonly Label lblStat2 = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold) };
        private readonly Panel pnlChart = new() { Dock = DockStyle.Fill };
        private DurationCurveEngine.CurveResult? res;

        /// <summary>
        /// Initializes a new instance of the <see cref="DurationCurveForm"/> class.
        /// </summary>
        /// <param name="data">Workout collection to analyze.</param><param name="palette">Active theme palette.</param>
        public DurationCurveForm(IEnumerable<WorkoutSummary> data, ThemePalette? palette = null) {
            workouts = data.ToList();
            pal = palette ?? ThemePalette.Get(AppTheme.Default, false);
            Text = "Mean Maximal Power & Critical Pace Duration Curve";
            Size = new Size(780, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = pal.FormBg;
            ForeColor = pal.TextFg;
            var hdr = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = pal.HeaderBg };
            hdr.Controls.Add(new Label { Text = "DURATION CURVE  •  CRITICAL SPEED & eFTP ESTIMATOR", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), Location = new Point(16, 14), AutoSize = true });
            var btnHelp = new Button { Text = "? Help", Width = 76, Height = 28, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold), Location = new Point(678, 10) };
            btnHelp.FlatAppearance.BorderSize = 0;
            string helpTitle = "Duration Curve — Guide";
            string helpBanner = "HOW TO READ THE DURATION CURVE";
            string helpBody =
                "1. HOW TO READ THE THREE CURVES (1 MIN TO 3 HOURS)\r\n" +
                "• Gold Dashed Line (All-Time PR): Lifetime ceiling across every duration.\r\n" +
                "• Emerald Line (Last 90 Days): Current seasonal fitness profile.\r\n" +
                "• Blue Line (Last 30 Days): Acute race-readiness curve.\r\n\r\n" +
                "2. PHYSIOLOGICAL BENCHMARKS\r\n" +
                "• Critical Pace / Speed (CS): Fastest sustainable steady-state pace without rapid lactate buildup, modeled from 5m & 20m peaks.\r\n" +
                "• Critical Swim Speed (CSS): Threshold swim pace per 100 yards.\r\n" +
                "• eFTP: Estimated Functional Threshold Power (95% of best 20-min cycling power).\r\n" +
                "• D'' / W'' Reserve: Finite anaerobic battery above threshold (meters for Run/Swim, kJ for Cycling).\r\n\r\n" +
                "EXAMPLES\r\n" +
                "• Example A — 10K / Half-Marathon Pacing: Critical Pace = 6:52/mi, D'' = 260 m → target 6:45–6:50/mi for 10K and 7:05–7:15/mi for Half.\r\n" +
                "• Example B — Curve Decay: 5m Blue matches Gold PR, but 60m–2h Blue drops below Emerald → add weekly 60–90 min tempo progressions.\r\n" +
                "• Example C — KICKR / Zwift Zones: eFTP = 285 W, W'' = 18.5 kJ → Sweet Spot at 250–262 W (88–92%), VO2 Max at 308–319 W (108–112%).";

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
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, BackColor = pal.CardBg, Padding = new Padding(14, 9, 14, 6) };
            cmbSport.Items.AddRange(new object[] { "Running", "Cycling", "Swimming" });
            cmbSport.SelectedIndex = 0;
            cmbSport.SelectedIndexChanged += (_, _) => Recalc();
            bar.Controls.AddRange(new Control[] { new Label { Text = "Sport:", AutoSize = true, Margin = new Padding(0, 4, 4, 0) }, cmbSport, lblStat1, lblStat2 });
            pnlChart.Paint += (_, e) => {
                if(res == null)
                    return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int L = 64, R = 26, T = 34, B = 44, W = pnlChart.Width - L - R, H = pnlChart.Height - T - B;

                if(W < 60 || H < 60)
                    return;

                double maxV = Math.Max(1, res.AllTime.Max() * 1.12);
                using var gp = new Pen(pal.GridColor, 1f) { DashStyle = DashStyle.Dot };
                using var fb = new SolidBrush(pal.MutedFg);
                using var fn = new Font("Segoe UI", 8.5f);

                for(int i = 0; i <= 4; i++) {
                    int y = T + (H * i) / 4;
                    g.DrawLine(gp, L, y, L + W, y);
                    double val = maxV * (4 - i) / 4.0;
                    string lbl = res.Sport == DurationCurveEngine.CurveSport.Cycling ? $"{val:0} W" : DurationCurveEngine.FormatPace(val, res.Sport == DurationCurveEngine.CurveSport.Swimming);
                    g.DrawString(lbl, fn, fb, 6, y - 7);
                }

                void DrawSeries(double[] arr, Color col, bool dash) {
                    var pts = new List<PointF>();

                    for(int i = 0; i < arr.Length; i++) {
                        if(arr[i] <= 0)
                            continue;
                        float x = L + (W * i) / (float)(arr.Length - 1);
                        float y = T + H - (float)(arr[i] / maxV) * H;
                        pts.Add(new PointF(x, y));
                    }

                    if(pts.Count > 1) {
                        using var pen = new Pen(col, 2.4f) { DashStyle = dash ? DashStyle.Dash : DashStyle.Solid };
                        g.DrawLines(pen, pts.ToArray());
                    }

                    using var br = new SolidBrush(col);

                    foreach(var pt in pts)
                        g.FillEllipse(br, pt.X - 3.5f, pt.Y - 3.5f, 7, 7);
                }
                DrawSeries(res.AllTime, Color.FromArgb(234, 179, 8), true);
                DrawSeries(res.Days90, Color.FromArgb(16, 185, 129), false);
                DrawSeries(res.Days30, Color.FromArgb(56, 189, 248), false);

                for(int i = 0; i < DurationCurveEngine.Buckets.Length; i++) {
                    float x = L + (W * i) / (float)(DurationCurveEngine.Buckets.Length - 1);
                    g.DrawString(DurationCurveEngine.Buckets[i].Label, fn, fb, x - 10, T + H + 10);
                }

                g.DrawString("— All-Time PR (Gold)    — 90 Days (Green)    — 30 Days (Blue)", fn, fb, L, 10);
            };
            var bot = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = pal.CardBg };
            var btnClose = new Button { Text = "Close", Width = 96, Height = 30, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), DialogResult = DialogResult.Cancel, Location = new Point(658, 9) };
            btnClose.FlatAppearance.BorderSize = 0;
            bot.Controls.Add(btnClose);
            FormHelpDialog.ApplyToForm(this);
            CancelButton = btnClose;
            Controls.Add(pnlChart);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(bar);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(hdr);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(bot);
            FormHelpDialog.ApplyToForm(this);
            Recalc();
        }

        /// <summary>
        /// Recalculates the duration curve and threshold summary metrics for the selected sport.
        /// </summary>
        private void Recalc() {
            var sp = (DurationCurveEngine.CurveSport)cmbSport.SelectedIndex;
            bool cyc = sp == DurationCurveEngine.CurveSport.Cycling, sw = sp == DurationCurveEngine.CurveSport.Swimming;
            res = DurationCurveEngine.Compute(workouts, sp);
            lblStat1.Text = cyc ? $"    eFTP: {res.EstFtpWatts} W   •   Critical Power: {res.CriticalSpeedMph:0} W" : sw ? $"    Critical Swim Speed (CSS): {DurationCurveEngine.FormatPace(res.CriticalSpeedMph, true)}" : $"    Critical Pace: {DurationCurveEngine.FormatPace(res.CriticalSpeedMph)} ({res.CriticalSpeedMph:0.0} mph)";
            lblStat2.Text = cyc ? $"   •   W' Reserve: {res.DPrimeMeters / 1000.0:0.0} kJ" : $"   •   D' Reserve: {res.DPrimeMeters:0} m";
            pnlChart.Invalidate();
        }
    }
}

