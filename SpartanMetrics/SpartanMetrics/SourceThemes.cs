using System.Drawing;
using System.Drawing.Drawing2D;

namespace SpartanMetrics {
    /// <summary>
    /// Provides Light/Dark palettes and 28x28 swatch icons for workout data sources.
    /// </summary>
    internal static class SourceThemes {
        /// <summary>
        /// Gets or executes <c>Make</c>.
        /// </summary>
        private static ThemePalette Make(string name, bool dark, Color bg, Color panel, Color menu, Color panelFg, Color ctrl, Color card, Color alt, Color fg, Color muted, Color grid, Color hdr, Color sel, Color p1, Color p2, Color hover, string fig, string data, string axis, string pgrid, string lbg, string lfg, string lout) => new() {
            DisplayName = name,
            UseDarkTitleBar = dark,
            WhiteSelectionText = true,
            FormBg = bg,
            PanelBg = panel,
            MenuBg = menu,
            PanelTextFg = panelFg,
            ControlBg = ctrl,
            CardBg = card,
            AltRowBg = alt,
            TextFg = fg,
            MutedFg = muted,
            GridColor = grid,
            HeaderBg = hdr,
            SelectionBg = sel,
            PrimaryAccent = p1,
            SecondaryAccent = p2,
            MenuHoverBg = hover,
            PlotFigureHex = fig,
            PlotDataHex = data,
            PlotAxisHex = axis,
            PlotGridHex = pgrid,
            PlotLegendBgHex = lbg,
            PlotLegendFontHex = lfg,
            PlotLegendOutlineHex = lout
        };

        /// <summary>
        /// Returns the Light or Dark <see cref="ThemePalette"/> for a source theme, or null if not a source theme.
        /// </summary>
        public static ThemePalette? TryGet(AppTheme t, bool dark) => (t, dark) switch {
            (AppTheme.Garmin, false) => Make("Garmin (Light)", false, Color.FromArgb(240, 246, 252), Color.FromArgb(0, 124, 195), Color.FromArgb(16, 38, 62), Color.White, Color.White, Color.White, Color.FromArgb(228, 239, 250), Color.FromArgb(16, 38, 62), Color.FromArgb(0, 124, 195), Color.FromArgb(196, 218, 240), Color.FromArgb(16, 38, 62), Color.FromArgb(0, 124, 195), Color.FromArgb(0, 124, 195), Color.FromArgb(0, 168, 232), Color.FromArgb(216, 234, 250), "#F0F6FC", "#FFFFFF", "#10263E", "#C4DAF0", "#FFFFFF", "#10263E", "#007CC3"),
            (AppTheme.Garmin, true) => Make("Garmin (Dark)", true, Color.FromArgb(11, 22, 36), Color.FromArgb(18, 36, 58), Color.FromArgb(0, 124, 195), Color.White, Color.FromArgb(26, 50, 78), Color.FromArgb(18, 34, 54), Color.FromArgb(14, 28, 46), Color.FromArgb(236, 244, 252), Color.FromArgb(56, 189, 248), Color.FromArgb(38, 68, 104), Color.FromArgb(8, 18, 30), Color.FromArgb(0, 124, 195), Color.FromArgb(56, 189, 248), Color.FromArgb(14, 165, 233), Color.FromArgb(30, 58, 90), "#0B1624", "#122236", "#38BDF8", "#264468", "#162A42", "#ECF4FC", "#38BDF8"),
            (AppTheme.Strava, false) => Make("Strava (Light)", false, Color.FromArgb(250, 248, 246), Color.FromArgb(252, 76, 2), Color.FromArgb(36, 36, 40), Color.White, Color.White, Color.White, Color.FromArgb(255, 243, 236), Color.FromArgb(34, 34, 38), Color.FromArgb(180, 58, 8), Color.FromArgb(235, 215, 204), Color.FromArgb(36, 36, 40), Color.FromArgb(252, 76, 2), Color.FromArgb(252, 76, 2), Color.FromArgb(54, 54, 60), Color.FromArgb(255, 236, 224), "#FAF8F6", "#FFFFFF", "#242428", "#EADCD4", "#FFFFFF", "#242428", "#FC4C02"),
            (AppTheme.Strava, true) => Make("Strava (Dark)", true, Color.FromArgb(22, 22, 25), Color.FromArgb(34, 34, 38), Color.FromArgb(252, 76, 2), Color.White, Color.FromArgb(44, 44, 50), Color.FromArgb(32, 32, 36), Color.FromArgb(28, 28, 32), Color.FromArgb(245, 245, 247), Color.FromArgb(255, 138, 80), Color.FromArgb(64, 64, 72), Color.FromArgb(18, 18, 20), Color.FromArgb(252, 76, 2), Color.FromArgb(252, 76, 2), Color.FromArgb(68, 68, 76), Color.FromArgb(58, 42, 34), "#161619", "#202024", "#FF8A50", "#3C3C44", "#28282E", "#F5F5F7", "#FC4C02"),
            (AppTheme.WahooKickr, false) => Make("Wahoo KICKR (Light)", false, Color.FromArgb(238, 248, 255), Color.FromArgb(0, 163, 224), Color.FromArgb(13, 34, 56), Color.White, Color.White, Color.White, Color.FromArgb(224, 242, 254), Color.FromArgb(13, 34, 56), Color.FromArgb(2, 132, 199), Color.FromArgb(186, 230, 253), Color.FromArgb(13, 34, 56), Color.FromArgb(0, 163, 224), Color.FromArgb(0, 163, 224), Color.FromArgb(14, 116, 144), Color.FromArgb(210, 238, 254), "#EEF8FF", "#FFFFFF", "#0D2238", "#BAE6FD", "#FFFFFF", "#0D2238", "#00A3E0"),
            (AppTheme.WahooKickr, true) => Make("Wahoo KICKR (Dark)", true, Color.FromArgb(10, 20, 34), Color.FromArgb(16, 34, 56), Color.FromArgb(0, 163, 224), Color.White, Color.FromArgb(24, 48, 78), Color.FromArgb(15, 30, 50), Color.FromArgb(12, 25, 42), Color.FromArgb(240, 249, 255), Color.FromArgb(56, 189, 248), Color.FromArgb(30, 58, 92), Color.FromArgb(8, 16, 28), Color.FromArgb(0, 163, 224), Color.FromArgb(0, 180, 240), Color.FromArgb(2, 132, 199), Color.FromArgb(26, 54, 86), "#0A1422", "#0F1E32", "#00B4F0", "#1E3A5C", "#142842", "#F0F9FF", "#00B4F0"),
            (AppTheme.Apple, false) => Make("Apple Fitness (Light)", false, Color.FromArgb(245, 245, 247), Color.FromArgb(29, 29, 31), Color.FromArgb(29, 29, 31), Color.White, Color.White, Color.White, Color.FromArgb(238, 238, 242), Color.FromArgb(29, 29, 31), Color.FromArgb(250, 17, 79), Color.FromArgb(210, 210, 215), Color.FromArgb(29, 29, 31), Color.FromArgb(250, 17, 79), Color.FromArgb(250, 17, 79), Color.FromArgb(166, 255, 0), Color.FromArgb(232, 232, 237), "#F5F5F7", "#FFFFFF", "#1D1D1F", "#D2D2D7", "#FFFFFF", "#1D1D1F", "#FA114F"),
            (AppTheme.Apple, true) => Make("Apple Fitness (Dark)", true, Color.FromArgb(0, 0, 0), Color.FromArgb(28, 28, 30), Color.FromArgb(28, 28, 30), Color.White, Color.FromArgb(44, 44, 46), Color.FromArgb(28, 28, 30), Color.FromArgb(20, 20, 22), Color.FromArgb(245, 245, 247), Color.FromArgb(166, 255, 0), Color.FromArgb(58, 58, 60), Color.FromArgb(18, 18, 20), Color.FromArgb(250, 17, 79), Color.FromArgb(250, 17, 79), Color.FromArgb(0, 245, 234), Color.FromArgb(44, 44, 46), "#000000", "#1C1C1E", "#A6FF00", "#3A3A3C", "#242426", "#F5F5F7", "#FA114F"),
            (AppTheme.Zwift, false) => Make("Zwift (Light)", false, Color.FromArgb(255, 247, 240), Color.FromArgb(252, 103, 25), Color.FromArgb(30, 41, 59), Color.White, Color.White, Color.White, Color.FromArgb(255, 237, 222), Color.FromArgb(30, 41, 59), Color.FromArgb(234, 88, 12), Color.FromArgb(254, 215, 170), Color.FromArgb(30, 41, 59), Color.FromArgb(252, 103, 25), Color.FromArgb(252, 103, 25), Color.FromArgb(14, 165, 233), Color.FromArgb(255, 232, 214), "#FFF7F0", "#FFFFFF", "#1E293B", "#FED7AA", "#FFFFFF", "#1E293B", "#FC6719"),
            (AppTheme.Zwift, true) => Make("Zwift (Dark)", true, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59), Color.FromArgb(252, 103, 25), Color.White, Color.FromArgb(51, 65, 85), Color.FromArgb(30, 41, 59), Color.FromArgb(22, 32, 50), Color.FromArgb(248, 250, 252), Color.FromArgb(251, 146, 60), Color.FromArgb(51, 65, 85), Color.FromArgb(15, 23, 42), Color.FromArgb(252, 103, 25), Color.FromArgb(252, 103, 25), Color.FromArgb(56, 189, 248), Color.FromArgb(51, 65, 85), "#0F172A", "#1E293B", "#FB923C", "#334155", "#1E293B", "#F8FAFC", "#FC6719"),
            (AppTheme.Polar, false) => Make("Polar Flow (Light)", false, Color.FromArgb(253, 242, 244), Color.FromArgb(211, 0, 36), Color.FromArgb(24, 24, 27), Color.White, Color.White, Color.White, Color.FromArgb(252, 231, 235), Color.FromArgb(24, 24, 27), Color.FromArgb(211, 0, 36), Color.FromArgb(244, 198, 206), Color.FromArgb(24, 24, 27), Color.FromArgb(211, 0, 36), Color.FromArgb(211, 0, 36), Color.FromArgb(82, 82, 91), Color.FromArgb(250, 224, 230), "#FDF2F4", "#FFFFFF", "#18181B", "#F4C6CE", "#FFFFFF", "#18181B", "#D30024"),
            (AppTheme.Polar, true) => Make("Polar Flow (Dark)", true, Color.FromArgb(18, 18, 20), Color.FromArgb(30, 30, 34), Color.FromArgb(211, 0, 36), Color.White, Color.FromArgb(44, 44, 50), Color.FromArgb(28, 28, 32), Color.FromArgb(22, 22, 26), Color.FromArgb(244, 244, 245), Color.FromArgb(244, 63, 94), Color.FromArgb(63, 63, 70), Color.FromArgb(14, 14, 16), Color.FromArgb(211, 0, 36), Color.FromArgb(225, 29, 72), Color.FromArgb(161, 161, 170), Color.FromArgb(52, 32, 38), "#121214", "#1C1C20", "#F43F5E", "#3F3F46", "#242428", "#F4F4F5", "#E11D48"),
            (AppTheme.Oura, false) => Make("Oura Ring (Light)", false, Color.FromArgb(248, 246, 242), Color.FromArgb(44, 42, 40), Color.FromArgb(28, 27, 26), Color.FromArgb(248, 246, 242), Color.White, Color.White, Color.FromArgb(240, 236, 228), Color.FromArgb(28, 27, 26), Color.FromArgb(166, 134, 82), Color.FromArgb(222, 216, 204), Color.FromArgb(28, 27, 26), Color.FromArgb(166, 134, 82), Color.FromArgb(166, 134, 82), Color.FromArgb(74, 111, 138), Color.FromArgb(236, 231, 222), "#F8F6F2", "#FFFFFF", "#1C1B1A", "#DED8CC", "#FFFFFF", "#1C1B1A", "#A68652"),
            (AppTheme.Oura, true) => Make("Oura Ring (Dark)", true, Color.FromArgb(16, 16, 18), Color.FromArgb(28, 28, 32), Color.FromArgb(22, 22, 25), Color.FromArgb(242, 238, 230), Color.FromArgb(40, 40, 45), Color.FromArgb(26, 26, 30), Color.FromArgb(20, 20, 24), Color.FromArgb(242, 238, 230), Color.FromArgb(212, 184, 134), Color.FromArgb(56, 54, 50), Color.FromArgb(12, 12, 14), Color.FromArgb(184, 152, 98), Color.FromArgb(212, 184, 134), Color.FromArgb(100, 148, 184), Color.FromArgb(42, 40, 38), "#101012", "#1A1A1E", "#D4B886", "#383632", "#222226", "#F2EEE6", "#D4B886"),
            _ => null
        };

        /// <summary>
        /// Renders a 28x28 dual-color swatch icon for each source theme.
        /// </summary>
        /// <summary>
        /// Renders a 28x28 source icon with a bottom-right import arrow badge for local file imports.
        /// </summary>
        /// <param name="t">The <see cref="AppTheme"/> source platform.</param>
        /// <param name="s">The icon width and height in pixels.</param>
        /// <returns>A <see cref="Bitmap"/> displaying the source mark with an import badge.</returns>
        public static Bitmap CreateImportIcon(AppTheme t, int s = 28) {
            var b = CreateIcon(t, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var badgeBg = new SolidBrush(Color.FromArgb(212, 160, 56));
            g.FillEllipse(badgeBg, 14, 14, 13, 13);
            using var pen = new Pen(Color.FromArgb(24, 24, 27), 2.0f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, 20.5f, 17f, 20.5f, 23f);
            g.DrawLines(pen, new PointF[] { new(18f, 21f), new(20.5f, 23.5f), new(23f, 21f) });
            return b;
        }

        /// <summary>
        /// Executes the <c>CreateIcon</c> operation.
        /// </summary>
        /// <param name="t">The t parameter.</param>
        /// <param name="s">The s parameter.</param>
        /// <returns>The resulting value.</returns>
        public static Bitmap CreateIcon(AppTheme t, int s = 28) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if(t == AppTheme.Garmin) {
                using var br = new SolidBrush(Color.FromArgb(0, 124, 195));
                g.FillPolygon(br, new Point[] { new(14, 4), new(4, 23), new(24, 23) });
            }
            else if(t == AppTheme.Strava) {
                using var bg = new SolidBrush(Color.FromArgb(252, 76, 2));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var w = new Pen(Color.White, 2.6f);
                g.DrawLines(w, new Point[] { new(8, 18), new(13, 8), new(18, 18) });
                g.DrawLines(w, new Point[] { new(13, 16), new(16, 21), new(19, 16) });
            }
            else if(t == AppTheme.WahooKickr) {
                using var bg = new SolidBrush(Color.FromArgb(0, 163, 224));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var w = new Pen(Color.White, 2.5f);
                g.DrawLines(w, new Point[] { new(6, 10), new(10, 19), new(14, 12), new(18, 19), new(22, 10) });
            }
            else if(t == AppTheme.Apple) {
                using var bg = new SolidBrush(Color.FromArgb(20, 20, 22));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var r1 = new Pen(Color.FromArgb(250, 17, 79), 2.3f);
                g.DrawEllipse(r1, 5, 5, 18, 18);
                using var r2 = new Pen(Color.FromArgb(166, 255, 0), 2.3f);
                g.DrawEllipse(r2, 8, 8, 12, 12);
                using var r3 = new Pen(Color.FromArgb(0, 245, 234), 2.3f);
                g.DrawEllipse(r3, 11, 11, 6, 6);
            }
            else if(t == AppTheme.Zwift) {
                using var bg = new SolidBrush(Color.FromArgb(252, 103, 25));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var w = new Pen(Color.White, 2.6f);
                g.DrawLines(w, new Point[] { new(8, 9), new(20, 9), new(8, 19), new(20, 19) });
            }
            else if(t == AppTheme.Polar) {
                using var bg = new SolidBrush(Color.FromArgb(211, 0, 36));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var w = new Pen(Color.White, 2.5f);
                g.DrawLine(w, 10, 20, 10, 8);
                g.DrawArc(w, 10, 8, 9, 7, 270, 180);
            }
            else {
                using var bg = new SolidBrush(Color.FromArgb(24, 24, 27));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var mark = new Pen(Color.White, 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(mark, 9, 7, 19, 7);
                g.DrawEllipse(mark, 8, 10, 12, 12);
            }
            return b;
        }
    }
}

