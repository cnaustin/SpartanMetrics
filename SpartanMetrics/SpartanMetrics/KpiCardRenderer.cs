using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Renders modern rounded KPI cards with soft drop shadows, top gradient accents, and trend pills.
    /// </summary>
    internal static class KpiCardRenderer {
        /// <summary>
        /// Gets or executes <c>RoundRect</c>.
        /// </summary>
        private static GraphicsPath RoundRect(RectangleF r, float rad) {
            float d = rad * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>
        /// Gets or executes <c>PaintCard</c>.
        /// </summary>
        public static void PaintCard(Panel card, PaintEventArgs e, Color accent, ThemePalette pal, string? trendText, bool? isPositive) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(pal.FormBg);
            var rc = new RectangleF(2, 2, card.Width - 6, card.Height - 6);

            if(rc.Width < 12 || rc.Height < 12)
                return;

            for(int i = 3; i >= 1; i--) {
                using var sp = RoundRect(new RectangleF(rc.X + i * 0.7f, rc.Y + i * 1.1f, rc.Width, rc.Height), 11f);
                using var sb = new SolidBrush(Color.FromArgb(pal.UseDarkTitleBar ? 28 : 12, 0, 0, 0));
                g.FillPath(sb, sp);
            }

            using var path = RoundRect(rc, 11f);
            using(var bg = new SolidBrush(pal.CardBg))
                g.FillPath(bg, path);
            g.SetClip(path);
            using(var gb = new LinearGradientBrush(new RectangleF(rc.X, rc.Y, rc.Width, 5), accent, ControlPaint.Light(accent, 0.28f), 0f))
                g.FillRectangle(gb, rc.X, rc.Y, rc.Width, 4.5f);
            g.ResetClip();
            using(var bp = new Pen(pal.GridColor, 1f))
                g.DrawPath(bp, path);

            if(!string.IsNullOrWhiteSpace(trendText)) {
                using var fn = new Font("Segoe UI", 7.8f, FontStyle.Bold);
                var sz = g.MeasureString(trendText, fn);
                float pw = sz.Width + 14, ph = sz.Height + 4, px = rc.Right - pw - 10, py = rc.Bottom - ph - 8;
                Color fg = isPositive == null ? pal.MutedFg : (isPositive.Value ? Color.FromArgb(22, 163, 74) : Color.FromArgb(225, 29, 72));
                Color bg = Color.FromArgb(pal.UseDarkTitleBar ? 42 : 26, fg);
                using var pp = RoundRect(new RectangleF(px, py, pw, ph), ph / 2f);
                using(var pb = new SolidBrush(bg))
                    g.FillPath(pb, pp);
                using var tb = new SolidBrush(fg);
                g.DrawString(trendText, fn, tb, px + 7, py + 2);
            }
        }

        /// <summary>
        /// Gets or executes <c>static</c>.
        /// </summary>
        public static (string Text, bool? Positive) FormatDelta(double cur, double prev, bool lowerIsBetter = false) {
            if(prev <= 0.0001)
                return cur > 0 ? ("▲ New", true) : ("• 0%", null);

            double pct = ((cur - prev) / prev) * 100.0;

            if(Math.Abs(pct) < 0.5)
                return ("• 0.0%", null);

            bool up = pct > 0;
            bool good = lowerIsBetter ? !up : up;
            return ($"{(up ? "▲ +" : "▼ ")}{pct:0.0}%", good);
        }
    }
}

