// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Theme-aware dialog displaying Aerobic Decoupling (Pa:HR) and Seiler 3-Zone Polarized distribution.
    /// </summary>
    internal sealed class PolarizedAndDecouplingForm : Form {
        private readonly List<WorkoutSummary> workouts;
        private readonly ThemePalette pal;
        private readonly ComboBox cmbWin = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        private readonly Label lblModel = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold) };
        private readonly Panel pnlZones = new() { Dock = DockStyle.Top, Height = 86 };
        private readonly ListBox lstDrift = new() { Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 28, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9.5f) };
        private PolarizedAndDecouplingEngine.AuditResult? res;

        /// <summary>
        /// Initializes a new instance of the <see cref="PolarizedAndDecouplingForm"/> class.
        /// </summary>
        public PolarizedAndDecouplingForm(IEnumerable<WorkoutSummary> data, ThemePalette? palette = null) {
            workouts = data.ToList();
            pal = palette ?? ThemePalette.Get(AppTheme.Default, false);
            Text = "Aerobic Decoupling & 80/20 Polarized Zone Audit";
            Size = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = pal.FormBg;
            ForeColor = pal.TextFg;
            var hdr = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = pal.HeaderBg };
            hdr.Controls.Add(new Label { Text = "AEROBIC DECOUPLING (Pa:HR)  •  80/20 POLARIZED AUDIT", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), Location = new Point(16, 14), AutoSize = true });
            var btnHelp = new Button { Text = "? Help", Width = 76, Height = 28, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold), Location = new Point(658, 10) };
            btnHelp.FlatAppearance.BorderSize = 0;
            string helpTitle = "Aerobic Decoupling & 80/20 Polarized — Complete Guide";
            string helpBanner = "AEROBIC DECOUPLING (Pa:HR) & 80/20 POLARIZED GUIDE";
            string helpBody = "1. AEROBIC DECOUPLING (Pa:HR / Pw:HR)\r\n• Measures cardiovascular drift between the first half and second half of a steady aerobic session.\r\n• Efficiency Factor (EF) = Normalized Pace or Power divided by Average Heart Rate.\r\n• Drift < 5.0% (Coupled): Strong aerobic durability at that intensity.\r\n• Drift >= 5.0% (Decoupled): Cardiac drift indicates fatigue, dehydration, heat stress, or pacing above aerobic threshold.\r\n\r\n2. 80/20 POLARIZED INTENSITY DISTRIBUTION\r\n• Zone 1–2 (Easy / Aerobic, <= 80% HRmax): Builds mitochondrial density and capillary network with low recovery cost.\r\n• Zone 3 (Tempo / Grey Zone, 81–88% HRmax): High fatigue cost relative to aerobic adaptation if overused.\r\n• Zone 4–5 (Threshold / VO2 Max, >= 89% HRmax): Sharpens top-end speed and lactate clearance.\r\n• Target Ratio: ~80% of sessions/volume in Zone 1–2 and ~20% in Zone 4–5.\r\n\r\nEXAMPLES\r\n• Example A — Aerobic Base Check: 90-min steady run at 142 bpm with 2.4% drift -> Coupled; ready to extend long-run duration.\r\n• Example B — Heat or Fatigue Drift: 15-mile run starts at 9:30/mi (145 bpm) and fades to 10:15/mi (154 bpm) -> 8.1% drift; prioritize hydration and keep easy days strictly in Zone 2.\r\n• Example C — Polarized Rebalance: Weekly distribution shows 55% Z1–2 / 35% Z3 / 10% Z4–5 -> slow moderate runs by 30–45 sec/mi so hard workouts stay truly sharp.";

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
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, BackColor = pal.CardBg, Padding = new Padding(14, 8, 14, 4) };
            cmbWin.Items.AddRange(new object[] { "Last 30 Days", "Last 90 Days", "All-Time" });
            cmbWin.SelectedIndex = 1;
            cmbWin.SelectedIndexChanged += (_, _) => Recalc();
            bar.Controls.AddRange(new Control[] { new Label { Text = "Window:", AutoSize = true, Margin = new Padding(0, 4, 6, 0) }, cmbWin, lblModel });
            pnlZones.BackColor = pal.FormBg;
            pnlZones.Paint += (_, e) => { if(res == null) return; var g = e.Graphics; int x = 16, w = pnlZones.Width - 32, y = 28, h = 26; using var fn = new Font("Segoe UI Semibold", 9f, FontStyle.Bold); using var fb = new SolidBrush(pal.TextFg); g.DrawString($"3-Zone Distribution:   Z1 Easy {res.Z1Pct:0.0}%   |   Z2 Grey Zone {res.Z2Pct:0.0}%   |   Z3 High {res.Z3Pct:0.0}%", fn, fb, x, 6); float w1 = (float)(res.Z1Pct / 100.0) * w, w2 = (float)(res.Z2Pct / 100.0) * w, w3 = Math.Max(0, w - w1 - w2); using(var b1 = new SolidBrush(Color.FromArgb(56, 189, 248))) g.FillRectangle(b1, x, y, w1, h); using(var b2 = new SolidBrush(Color.FromArgb(245, 158, 11))) g.FillRectangle(b2, x + w1, y, w2, h); using(var b3 = new SolidBrush(Color.FromArgb(220, 38, 38))) g.FillRectangle(b3, x + w1 + w2, y, w3, h); using var mf = new Font("Segoe UI", 8f); using var mb = new SolidBrush(pal.MutedFg); g.DrawString("Elite Polarized Target:  ~80% Zone 1 (Blue)  •  <10% Zone 2 (Amber)  •  ~10-15% Zone 3 (Red)", mf, mb, x, y + h + 6); };
            lstDrift.BackColor = pal.CardBg;
            lstDrift.DrawItem += (_, e) => { if(e.Index < 0 || res == null) return; var s = res.Sessions[e.Index]; using var bg = new SolidBrush((e.State & DrawItemState.Selected) != 0 ? pal.SelectionBg : pal.CardBg); e.Graphics.FillRectangle(bg, e.Bounds); Color dc = s.DecouplingPct < 5.0 ? Color.FromArgb(22, 163, 74) : s.DecouplingPct <= 8.0 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(220, 38, 38); using(var db = new SolidBrush(dc)) e.Graphics.FillEllipse(db, e.Bounds.X + 14, e.Bounds.Y + 9, 10, 10); string tag = s.DecouplingPct < 5.0 ? "Coupled (<5%)" : s.DecouplingPct <= 8.0 ? "Moderate Drift" : "Decoupled (>8%)"; using var fb = new SolidBrush((e.State & DrawItemState.Selected) != 0 ? Color.White : pal.TextFg); e.Graphics.DrawString($"{s.Date:yyyy-MM-dd}  •  {s.Sport,-10}  •  {s.DurationMin:0} min  •  Avg HR {s.AvgHr} bpm  •  EF {s.EfficiencyFactor:0.00}  •  Drift {s.DecouplingPct:0.0}% ({tag})", e.Font!, fb, e.Bounds.X + 32, e.Bounds.Y + 5); };
            var bot = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = pal.CardBg };
            var btnClose = new Button { Text = "Close", Width = 96, Height = 30, BackColor = pal.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), DialogResult = DialogResult.Cancel, Location = new Point(638, 9) };
            btnClose.FlatAppearance.BorderSize = 0;
            bot.Controls.Add(btnClose);
            FormHelpDialog.ApplyToForm(this);
            CancelButton = btnClose;
            Controls.Add(lstDrift);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(pnlZones);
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
        /// Gets or executes <c>GetHelpText</c>.
        /// </summary>
        private static string GetHelpText() => "1. SEILER 3-ZONE POLARIZED DISTRIBUTION (80/20)\r\n• Zone 1 (Blue — Easy < LT1): Conversational aerobic base (<78% Max HR). Elite target: ~80% of weekly training minutes.\r\n• Zone 2 (Amber — Threshold Grey Zone): Moderate tempo (78–90% Max HR). High fatigue cost. Target: <10–15%.\r\n• Zone 3 (Red — High Intensity > LT2): VO2 Max / race intervals (>90% Max HR). Target: ~10–15%.\r\n\r\n2. AEROBIC DECOUPLING (CARDIAC DRIFT %) & EFFICIENCY FACTOR (EF)\r\n• Efficiency Factor (EF) = Output (meters/min or watts) / Avg HR. Rising EF at the same HR proves stronger aerobic fitness.\r\n• Decoupling % measures HR drift relative to pace/power on steady sessions >= 45 min:\r\n   - < 5.0% (Green — Coupled): Aerobic base handles the distance/duration cleanly.\r\n   - 5.0%–8.0% (Amber — Moderate Drift): Developing durability; keep building volume.\r\n   - > 8.0% (Red — Decoupled): Base fatigue, heat stress, or dehydration.\r\n\r\n3. PRACTICAL REAL-WORLD EXAMPLES\r\n• Example 1 — Marathon / 50K Ultra Base Readiness:\r\n  You run 16 miles at 8:15/mi. EF is 1.38 and Decoupling is 3.4% (Green). Your aerobic base is ready for race-pace marathon blocks.\r\n• Example 2 — Escaping the Grey Zone Trap:\r\n  Your 30-day bar reads 50% Z1 / 40% Z2 / 10% Z3 (Threshold-Heavy) and long-run drift is 9.8% (Red). Slow your easy runs by 35–45 sec/mi for 3 weeks until Z1 climbs above 78% and drift drops below 5%.\r\n• Example 3 — Phoenix Summer Heat & Hydration Check:\r\n  In 95°F Phoenix heat, drift jumps from 3.6% to 9.2% at the exact same pace. Slow target pace by 20–30 sec/mi and boost sodium/fluid intake.\r\n• Example 4 — Tracking Fitness Gains Without Racing:\r\n  Over 6 weeks, your 10-mile aerobic run EF rises from 1.29 to 1.41 while drift stays under 4% — proving your aerobic threshold has improved.\r\n• Example 5 — Indoor Wahoo KICKR Aerobic Ride:\r\n  During a 2-hour steady Z2 ride at 205 W, drift stays at 2.8% (Green), confirming mitochondrial endurance for 3–4 hour rides.";

        /// <summary>
        /// Gets or executes <c>Recalc</c>.
        /// </summary>
        private void Recalc() {
            int d = cmbWin.SelectedIndex == 0 ? 30 : cmbWin.SelectedIndex == 1 ? 90 : 0;
            res = PolarizedAndDecouplingEngine.Analyze(workouts, d);
            lblModel.Text = $"    Model: {res.ModelLabel}   •   Avg Long-Session Drift: {res.AvgDecouplingPct:0.0}%";
            lstDrift.Items.Clear();

            foreach(var s in res.Sessions)
                lstDrift.Items.Add(s);

            pnlZones.Invalidate();
        }
    }
}

