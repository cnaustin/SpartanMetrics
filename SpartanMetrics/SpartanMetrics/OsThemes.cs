using System.Drawing;
using System.Drawing.Drawing2D;
namespace SpartanMetrics {
    /// <summary>
    /// Provides classic, traditional Light/Dark palettes and 28x28 swatch icons for Apple (macOS) and Linux.
    /// </summary>
    internal static class OsThemes {
        /// <summary>
        /// Gets or executes <c>Make</c>.
        /// </summary>
        private static ThemePalette Make(string n, bool d, Color bg, Color pnl, Color mnu, Color pfg, Color ctl, Color crd, Color alt, Color fg, Color mut, Color grd, Color hdr, Color sel, Color p1, Color p2, Color hov, string fig, string dat, string ax, string pg, string lbg, string lfg, string lo) => new() { DisplayName = n, UseDarkTitleBar = d, WhiteSelectionText = true, FormBg = bg, PanelBg = pnl, MenuBg = mnu, PanelTextFg = pfg, ControlBg = ctl, CardBg = crd, AltRowBg = alt, TextFg = fg, MutedFg = mut, GridColor = grd, HeaderBg = hdr, SelectionBg = sel, PrimaryAccent = p1, SecondaryAccent = p2, MenuHoverBg = hov, PlotFigureHex = fig, PlotDataHex = dat, PlotAxisHex = ax, PlotGridHex = pg, PlotLegendBgHex = lbg, PlotLegendFontHex = lfg, PlotLegendOutlineHex = lo };

        /// <summary>
        /// Gets or executes <c>TryGet</c>.
        /// </summary>
        public static ThemePalette? TryGet(AppTheme t, bool d) => (t, d) switch {
            (AppTheme.MacOs, false) => Make("Apple Classic (Aqua)", false, Color.FromArgb(236, 238, 242), Color.FromArgb(29, 112, 216), Color.FromArgb(72, 76, 84), Color.White, Color.White, Color.White, Color.FromArgb(228, 233, 242), Color.FromArgb(30, 32, 36), Color.FromArgb(29, 112, 216), Color.FromArgb(198, 204, 214), Color.FromArgb(72, 76, 84), Color.FromArgb(29, 112, 216), Color.FromArgb(29, 112, 216), Color.FromArgb(94, 168, 247), Color.FromArgb(216, 228, 246), "#ECEEF2", "#FFFFFF", "#1E2024", "#C6CCD6", "#FFFFFF", "#1E2024", "#1D70D8"),
            (AppTheme.MacOs, true) => Make("Apple Classic (Graphite)", true, Color.FromArgb(30, 30, 32), Color.FromArgb(46, 47, 50), Color.FromArgb(38, 39, 42), Color.White, Color.FromArgb(58, 60, 64), Color.FromArgb(42, 43, 46), Color.FromArgb(36, 37, 40), Color.FromArgb(235, 237, 240), Color.FromArgb(142, 168, 195), Color.FromArgb(72, 74, 80), Color.FromArgb(26, 27, 29), Color.FromArgb(94, 138, 199), Color.FromArgb(94, 138, 199), Color.FromArgb(142, 168, 195), Color.FromArgb(56, 60, 66), "#1E1E20", "#2A2B2E", "#8EA8C3", "#484A50", "#2E2F32", "#EBEDF0", "#5E8AC7"),
            (AppTheme.NvidiaJetson, false) => new ThemePalette { DisplayName = "NVIDIA Jetson â€” JetPack OS (Light)", UseDarkTitleBar = false, WhiteSelectionText = true, FormBg = Color.FromArgb(245, 250, 238), PanelBg = Color.FromArgb(118, 185, 0), MenuBg = Color.FromArgb(26, 26, 26), PanelTextFg = Color.White, ControlBg = Color.White, CardBg = Color.White, AltRowBg = Color.FromArgb(234, 245, 218), TextFg = Color.FromArgb(24, 34, 14), MutedFg = Color.FromArgb(84, 134, 0), GridColor = Color.FromArgb(198, 224, 160), HeaderBg = Color.FromArgb(26, 26, 26), SelectionBg = Color.FromArgb(118, 185, 0), PrimaryAccent = Color.FromArgb(118, 185, 0), SecondaryAccent = Color.FromArgb(26, 26, 26), MenuHoverBg = Color.FromArgb(224, 240, 198), PlotFigureHex = "#F5FAEE", PlotDataHex = "#FFFFFF", PlotAxisHex = "#5A8E00", PlotGridHex = "#C6E0A0", PlotLegendBgHex = "#FFFFFF", PlotLegendFontHex = "#18220E", PlotLegendOutlineHex = "#76B900" },
            (AppTheme.NvidiaJetson, true) => new ThemePalette { DisplayName = "NVIDIA Jetson â€” JetPack OS (Dark)", UseDarkTitleBar = true, WhiteSelectionText = true, FormBg = Color.FromArgb(20, 22, 18), PanelBg = Color.FromArgb(32, 36, 28), MenuBg = Color.FromArgb(118, 185, 0), PanelTextFg = Color.White, ControlBg = Color.FromArgb(30, 34, 26), CardBg = Color.FromArgb(26, 28, 22), AltRowBg = Color.FromArgb(23, 25, 20), TextFg = Color.FromArgb(242, 248, 234), MutedFg = Color.FromArgb(148, 218, 28), GridColor = Color.FromArgb(56, 72, 38), HeaderBg = Color.FromArgb(74, 118, 0), SelectionBg = Color.FromArgb(118, 185, 0), PrimaryAccent = Color.FromArgb(138, 212, 14), SecondaryAccent = Color.FromArgb(44, 48, 40), MenuHoverBg = Color.FromArgb(44, 54, 34), PlotFigureHex = "#141612", PlotDataHex = "#1A1C16", PlotAxisHex = "#94DA1C", PlotGridHex = "#384826", PlotLegendBgHex = "#1E221A", PlotLegendFontHex = "#F2F8EA", PlotLegendOutlineHex = "#76B900" },
            (AppTheme.BeagleBoard, false) => new ThemePalette { DisplayName = "BeagleBoard (Light)", UseDarkTitleBar = false, WhiteSelectionText = true, FormBg = Color.FromArgb(254, 247, 240), PanelBg = Color.FromArgb(232, 119, 34), MenuBg = Color.FromArgb(74, 46, 27), PanelTextFg = Color.White, ControlBg = Color.White, CardBg = Color.White, AltRowBg = Color.FromArgb(250, 236, 222), TextFg = Color.FromArgb(54, 32, 18), MutedFg = Color.FromArgb(186, 88, 18), GridColor = Color.FromArgb(234, 202, 174), HeaderBg = Color.FromArgb(74, 46, 27), SelectionBg = Color.FromArgb(232, 119, 34), PrimaryAccent = Color.FromArgb(232, 119, 34), SecondaryAccent = Color.FromArgb(74, 46, 27), MenuHoverBg = Color.FromArgb(248, 228, 208), PlotFigureHex = "#FEF7F0", PlotDataHex = "#FFFFFF", PlotAxisHex = "#C85E12", PlotGridHex = "#EACAAE", PlotLegendBgHex = "#FFFFFF", PlotLegendFontHex = "#362012", PlotLegendOutlineHex = "#E87722" },
            (AppTheme.BeagleBoard, true) => new ThemePalette { DisplayName = "BeagleBoard (Dark)", UseDarkTitleBar = true, WhiteSelectionText = true, FormBg = Color.FromArgb(28, 20, 15), PanelBg = Color.FromArgb(52, 34, 22), MenuBg = Color.FromArgb(232, 119, 34), PanelTextFg = Color.White, ControlBg = Color.FromArgb(42, 28, 19), CardBg = Color.FromArgb(35, 24, 17), AltRowBg = Color.FromArgb(31, 21, 15), TextFg = Color.FromArgb(250, 242, 236), MutedFg = Color.FromArgb(246, 152, 76), GridColor = Color.FromArgb(84, 54, 34), HeaderBg = Color.FromArgb(164, 78, 16), SelectionBg = Color.FromArgb(232, 119, 34), PrimaryAccent = Color.FromArgb(244, 142, 58), SecondaryAccent = Color.FromArgb(74, 46, 27), MenuHoverBg = Color.FromArgb(66, 42, 26), PlotFigureHex = "#1C140F", PlotDataHex = "#231811", PlotAxisHex = "#F6984C", PlotGridHex = "#543622", PlotLegendBgHex = "#2A1C13", PlotLegendFontHex = "#FAF2EC", PlotLegendOutlineHex = "#E87722" },
            (AppTheme.Armbian, false) => new ThemePalette { DisplayName = "Armbian â€” Orange / Banana / Radxa (Light)", UseDarkTitleBar = false, WhiteSelectionText = true, FormBg = Color.FromArgb(255, 246, 238), PanelBg = Color.FromArgb(255, 107, 0), MenuBg = Color.FromArgb(38, 50, 56), PanelTextFg = Color.White, ControlBg = Color.White, CardBg = Color.White, AltRowBg = Color.FromArgb(254, 235, 218), TextFg = Color.FromArgb(30, 40, 46), MutedFg = Color.FromArgb(204, 82, 0), GridColor = Color.FromArgb(236, 200, 172), HeaderBg = Color.FromArgb(38, 50, 56), SelectionBg = Color.FromArgb(255, 107, 0), PrimaryAccent = Color.FromArgb(255, 107, 0), SecondaryAccent = Color.FromArgb(38, 50, 56), MenuHoverBg = Color.FromArgb(252, 226, 204), PlotFigureHex = "#FFF6EE", PlotDataHex = "#FFFFFF", PlotAxisHex = "#D85600", PlotGridHex = "#ECC8AC", PlotLegendBgHex = "#FFFFFF", PlotLegendFontHex = "#1E282E", PlotLegendOutlineHex = "#FF6B00" },
            (AppTheme.Armbian, true) => new ThemePalette { DisplayName = "Armbian â€” Orange / Banana / Radxa (Dark)", UseDarkTitleBar = true, WhiteSelectionText = true, FormBg = Color.FromArgb(22, 28, 32), PanelBg = Color.FromArgb(36, 46, 52), MenuBg = Color.FromArgb(255, 107, 0), PanelTextFg = Color.White, ControlBg = Color.FromArgb(32, 42, 48), CardBg = Color.FromArgb(27, 35, 40), AltRowBg = Color.FromArgb(24, 31, 36), TextFg = Color.FromArgb(242, 246, 250), MutedFg = Color.FromArgb(255, 148, 66), GridColor = Color.FromArgb(56, 70, 78), HeaderBg = Color.FromArgb(184, 74, 0), SelectionBg = Color.FromArgb(255, 107, 0), PrimaryAccent = Color.FromArgb(255, 134, 42), SecondaryAccent = Color.FromArgb(55, 71, 79), MenuHoverBg = Color.FromArgb(48, 60, 68), PlotFigureHex = "#161C20", PlotDataHex = "#1B2328", PlotAxisHex = "#FF9442", PlotGridHex = "#38464E", PlotLegendBgHex = "#202A30", PlotLegendFontHex = "#F2F6FA", PlotLegendOutlineHex = "#FF6B00" },
            (AppTheme.AsusTinker, false) => new ThemePalette { DisplayName = "ASUS TinkerOS (Light)", UseDarkTitleBar = false, WhiteSelectionText = true, FormBg = Color.FromArgb(242, 247, 254), PanelBg = Color.FromArgb(0, 83, 155), MenuBg = Color.FromArgb(0, 56, 108), PanelTextFg = Color.White, ControlBg = Color.White, CardBg = Color.White, AltRowBg = Color.FromArgb(230, 240, 252), TextFg = Color.FromArgb(14, 38, 68), MutedFg = Color.FromArgb(0, 83, 155), GridColor = Color.FromArgb(188, 212, 240), HeaderBg = Color.FromArgb(0, 83, 155), SelectionBg = Color.FromArgb(0, 83, 155), PrimaryAccent = Color.FromArgb(0, 83, 155), SecondaryAccent = Color.FromArgb(245, 166, 35), MenuHoverBg = Color.FromArgb(220, 234, 250), PlotFigureHex = "#F2F7FE", PlotDataHex = "#FFFFFF", PlotAxisHex = "#00539B", PlotGridHex = "#BCD4F0", PlotLegendBgHex = "#FFFFFF", PlotLegendFontHex = "#0E2644", PlotLegendOutlineHex = "#F5A623" },
            (AppTheme.AsusTinker, true) => new ThemePalette { DisplayName = "ASUS TinkerOS (Dark)", UseDarkTitleBar = true, WhiteSelectionText = true, FormBg = Color.FromArgb(12, 24, 42), PanelBg = Color.FromArgb(18, 42, 76), MenuBg = Color.FromArgb(0, 83, 155), PanelTextFg = Color.White, ControlBg = Color.FromArgb(22, 38, 66), CardBg = Color.FromArgb(17, 31, 54), AltRowBg = Color.FromArgb(15, 27, 48), TextFg = Color.FromArgb(238, 245, 255), MutedFg = Color.FromArgb(112, 178, 248), GridColor = Color.FromArgb(36, 66, 108), HeaderBg = Color.FromArgb(0, 64, 122), SelectionBg = Color.FromArgb(0, 83, 155), PrimaryAccent = Color.FromArgb(56, 146, 238), SecondaryAccent = Color.FromArgb(245, 166, 35), MenuHoverBg = Color.FromArgb(28, 54, 92), PlotFigureHex = "#0C182A", PlotDataHex = "#111F36", PlotAxisHex = "#70B2F8", PlotGridHex = "#24426C", PlotLegendBgHex = "#162642", PlotLegendFontHex = "#EEF5FF", PlotLegendOutlineHex = "#F5A623" },
            (AppTheme.ArduinoUnoQ, false) => new ThemePalette {
                DisplayName = "Arduino UNO Q (Light)",
                UseDarkTitleBar = false,
                WhiteSelectionText = true,
                FormBg = Color.FromArgb(242, 250, 250),
                PanelBg = Color.FromArgb(0, 151, 157),
                MenuBg = Color.FromArgb(0, 118, 124),
                PanelTextFg = Color.White,
                ControlBg = Color.White,
                CardBg = Color.White,
                AltRowBg = Color.FromArgb(230, 245, 246),
                TextFg = Color.FromArgb(14, 54, 58),
                MutedFg = Color.FromArgb(0, 128, 134),
                GridColor = Color.FromArgb(190, 226, 228),
                HeaderBg = Color.FromArgb(0, 151, 157),
                SelectionBg = Color.FromArgb(0, 151, 157),
                PrimaryAccent = Color.FromArgb(0, 151, 157),
                SecondaryAccent = Color.FromArgb(228, 113, 40),
                MenuHoverBg = Color.FromArgb(220, 242, 244),
                PlotFigureHex = "#F2FAFA",
                PlotDataHex = "#FFFFFF",
                PlotAxisHex = "#00979D",
                PlotGridHex = "#C8E4E6",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#0E363A",
                PlotLegendOutlineHex = "#E47128"
            },
            (AppTheme.ArduinoUnoQ, true) => new ThemePalette {
                DisplayName = "Arduino UNO Q (Dark)",
                UseDarkTitleBar = true,
                WhiteSelectionText = true,
                FormBg = Color.FromArgb(14, 30, 33),
                PanelBg = Color.FromArgb(18, 52, 56),
                MenuBg = Color.FromArgb(0, 151, 157),
                PanelTextFg = Color.White,
                ControlBg = Color.FromArgb(22, 46, 50),
                CardBg = Color.FromArgb(18, 38, 42),
                AltRowBg = Color.FromArgb(16, 34, 38),
                TextFg = Color.FromArgb(238, 250, 250),
                MutedFg = Color.FromArgb(92, 212, 216),
                GridColor = Color.FromArgb(36, 78, 82),
                HeaderBg = Color.FromArgb(0, 112, 118),
                SelectionBg = Color.FromArgb(0, 151, 157),
                PrimaryAccent = Color.FromArgb(46, 196, 202),
                SecondaryAccent = Color.FromArgb(228, 113, 40),
                MenuHoverBg = Color.FromArgb(28, 62, 68),
                PlotFigureHex = "#0E1E21",
                PlotDataHex = "#12262A",
                PlotAxisHex = "#2EC4CA",
                PlotGridHex = "#244E52",
                PlotLegendBgHex = "#162E32",
                PlotLegendFontHex = "#EEFAFA",
                PlotLegendOutlineHex = "#E47128"
            },
            (AppTheme.RaspberryPi, false) => new ThemePalette {
                DisplayName = "Raspberry Pi (Light)",
                UseDarkTitleBar = false,
                WhiteSelectionText = true,
                FormBg = Color.FromArgb(253, 244, 247),
                PanelBg = Color.FromArgb(197, 26, 74),
                MenuBg = Color.FromArgb(108, 179, 63),
                PanelTextFg = Color.White,
                ControlBg = Color.White,
                CardBg = Color.White,
                AltRowBg = Color.FromArgb(249, 234, 239),
                TextFg = Color.FromArgb(52, 18, 28),
                MutedFg = Color.FromArgb(156, 20, 58),
                GridColor = Color.FromArgb(232, 194, 206),
                HeaderBg = Color.FromArgb(197, 26, 74),
                SelectionBg = Color.FromArgb(197, 26, 74),
                PrimaryAccent = Color.FromArgb(197, 26, 74),
                SecondaryAccent = Color.FromArgb(108, 179, 63),
                MenuHoverBg = Color.FromArgb(247, 224, 232),
                PlotFigureHex = "#FDF4F7",
                PlotDataHex = "#FFFFFF",
                PlotAxisHex = "#C51A4A",
                PlotGridHex = "#EED2DC",
                PlotLegendBgHex = "#FFFFFF",
                PlotLegendFontHex = "#34121C",
                PlotLegendOutlineHex = "#C51A4A"
            },
            (AppTheme.RaspberryPi, true) => new ThemePalette {
                DisplayName = "Raspberry Pi (Dark)",
                UseDarkTitleBar = true,
                WhiteSelectionText = true,
                FormBg = Color.FromArgb(30, 18, 24),
                PanelBg = Color.FromArgb(58, 24, 38),
                MenuBg = Color.FromArgb(197, 26, 74),
                PanelTextFg = Color.White,
                ControlBg = Color.FromArgb(46, 26, 36),
                CardBg = Color.FromArgb(38, 22, 30),
                AltRowBg = Color.FromArgb(34, 20, 27),
                TextFg = Color.FromArgb(248, 240, 243),
                MutedFg = Color.FromArgb(146, 210, 96),
                GridColor = Color.FromArgb(88, 42, 60),
                HeaderBg = Color.FromArgb(148, 18, 56),
                SelectionBg = Color.FromArgb(197, 26, 74),
                PrimaryAccent = Color.FromArgb(228, 58, 106),
                SecondaryAccent = Color.FromArgb(108, 179, 63),
                MenuHoverBg = Color.FromArgb(72, 32, 48),
                PlotFigureHex = "#1E1218",
                PlotDataHex = "#26161E",
                PlotAxisHex = "#E43A6A",
                PlotGridHex = "#582A3C",
                PlotLegendBgHex = "#2E1A24",
                PlotLegendFontHex = "#F8F0F3",
                PlotLegendOutlineHex = "#6CB33F"
            },
            (AppTheme.Linux, false) => Make("Linux Classic (Clearlooks)", false, Color.FromArgb(237, 235, 230), Color.FromArgb(52, 101, 164), Color.FromArgb(46, 52, 54), Color.White, Color.White, Color.White, Color.FromArgb(230, 228, 222), Color.FromArgb(46, 52, 54), Color.FromArgb(52, 101, 164), Color.FromArgb(204, 200, 192), Color.FromArgb(46, 52, 54), Color.FromArgb(52, 101, 164), Color.FromArgb(52, 101, 164), Color.FromArgb(245, 121, 0), Color.FromArgb(222, 230, 242), "#EDEBE6", "#FFFFFF", "#2E3436", "#CCC8C0", "#FFFFFF", "#2E3436", "#3465A4"),
            (AppTheme.Linux, true) => Make("Linux Classic (Tango Dark)", true, Color.FromArgb(34, 37, 42), Color.FromArgb(46, 52, 54), Color.FromArgb(28, 31, 34), Color.FromArgb(238, 238, 236), Color.FromArgb(58, 64, 68), Color.FromArgb(42, 47, 50), Color.FromArgb(38, 42, 45), Color.FromArgb(238, 238, 236), Color.FromArgb(115, 210, 22), Color.FromArgb(72, 78, 82), Color.FromArgb(24, 27, 30), Color.FromArgb(52, 101, 164), Color.FromArgb(115, 210, 22), Color.FromArgb(114, 159, 207), Color.FromArgb(56, 64, 70), "#22252A", "#2A2F32", "#73D216", "#484E52", "#2E3436", "#EEEEEC", "#73D216"),
            _ => null
        };

        /// <summary>
        /// Gets or executes <c>CreateIcon</c>.
        /// </summary>
        public static Bitmap CreateIcon(AppTheme t, int s = 28) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if(t == AppTheme.MacOs) {
                using var p = new GraphicsPath();
                p.AddBezier(14, 8, 10, 6, 3.5f, 8, 3.5f, 15.5f);
                p.AddBezier(3.5f, 15.5f, 3.5f, 22.5f, 8.5f, 26.5f, 11.5f, 26.5f);
                p.AddBezier(11.5f, 26.5f, 13, 26.5f, 13.5f, 25.5f, 14, 25.5f);
                p.AddBezier(14, 25.5f, 14.5f, 25.5f, 15, 26.5f, 16.5f, 26.5f);
                p.AddBezier(16.5f, 26.5f, 19.5f, 26.5f, 24.5f, 22.5f, 24.5f, 15.5f);
                p.AddBezier(24.5f, 15.5f, 24.5f, 8, 18, 6, 14, 8);
                using var br = new SolidBrush(Color.FromArgb(228, 34, 34));
                g.FillPath(br, p);
                using var leaf = new GraphicsPath();
                leaf.AddBezier(14, 7, 14, 3, 18, 1.5f, 20.5f, 1.5f);
                leaf.AddBezier(20.5f, 1.5f, 20.5f, 5.5f, 16.5f, 7, 14, 7);
                using var lbr = new SolidBrush(Color.FromArgb(34, 197, 94));
                g.FillPath(lbr, leaf);
                g.CompositingMode = CompositingMode.SourceCopy;
                using var clr = new SolidBrush(Color.Transparent);
                g.FillEllipse(clr, 20.5f, 9.5f, 8.5f, 9.5f);
            }
            else {
                using var blk = new SolidBrush(Color.FromArgb(30, 34, 40));
                g.FillEllipse(blk, 5, 4, 18, 21);
                using var wht = new SolidBrush(Color.FromArgb(248, 250, 252));
                g.FillEllipse(wht, 8, 11, 12, 12);
                g.FillEllipse(wht, 9.5f, 6, 4, 4.5f);
                g.FillEllipse(wht, 14.5f, 6, 4, 4.5f);
                g.FillEllipse(blk, 11, 7.5f, 1.8f, 2.2f);
                g.FillEllipse(blk, 15.5f, 7.5f, 1.8f, 2.2f);
                using var org = new SolidBrush(Color.FromArgb(245, 158, 11));
                g.FillPolygon(org, new PointF[] { new(11, 10.5f), new(17, 10.5f), new(14, 13.5f) });
                g.FillEllipse(org, 6.5f, 22.5f, 6.5f, 3.5f);
                g.FillEllipse(org, 15, 22.5f, 6.5f, 3.5f);
            }
            return b;
        }

        /// <summary>
        /// Renders a 28x28 GDI+ Raspberry Pi icon with green leaves and crimson berry drupelets.
        /// </summary>
        /// <param name="size">The square bitmap width and height in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> displaying the Raspberry Pi emblem.</returns>
        public static Bitmap CreateRaspberryPiIcon(int size = 28) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if(size != 28)
                g.ScaleTransform(size / 28f, size / 28f);

            using var leaf = new SolidBrush(Color.FromArgb(108, 179, 63));
            using var berry = new SolidBrush(Color.FromArgb(197, 26, 74));
            using var drupe = new SolidBrush(Color.FromArgb(255, 224, 234));
            g.FillEllipse(leaf, 6f, 2f, 8f, 5.5f);
            g.FillEllipse(leaf, 14f, 2f, 8f, 5.5f);
            g.FillEllipse(berry, 6.5f, 6.5f, 15f, 18.5f);

            foreach(var pt in new[] { new PointF(10.2f, 9.5f), new PointF(14.8f, 9.5f), new PointF(8.5f, 14f), new PointF(12.5f, 14f), new PointF(16.5f, 14f), new PointF(10.2f, 18.5f), new PointF(14.8f, 18.5f) })
                g.FillEllipse(drupe, pt.X, pt.Y, 2.6f, 2.6f);

            return bmp;
        }

        /// <summary>
        /// Renders a 28x28 GDI+ Arduino UNO Q icon with teal badge and white infinity plus/minus loops.
        /// </summary>
        /// <param name="size">The square bitmap width and height in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> displaying the Arduino emblem.</returns>
        public static Bitmap CreateArduinoIcon(int size = 28) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if(size != 28)
                g.ScaleTransform(size / 28f, size / 28f);

            using var teal = new SolidBrush(Color.FromArgb(0, 151, 157));
            using var orange = new SolidBrush(Color.FromArgb(228, 113, 40));
            using var loopPen = new Pen(Color.White, 2.2f);
            using var symPen = new Pen(Color.White, 1.6f);
            g.FillEllipse(teal, 2f, 2f, 24f, 24f);
            g.FillEllipse(orange, 19.5f, 3.5f, 5f, 5f);
            g.DrawEllipse(loopPen, 5.2f, 9.5f, 8.2f, 9f);
            g.DrawEllipse(loopPen, 14.6f, 9.5f, 8.2f, 9f);
            g.DrawLine(symPen, 7.6f, 14f, 11.0f, 14f);
            g.DrawLine(symPen, 17.0f, 14f, 20.4f, 14f);
            g.DrawLine(symPen, 18.7f, 12.3f, 18.7f, 15.7f);
            return bmp;
        }

        /// <summary>
        /// Renders a 28x28 GDI+ SBC icon for Jetson, BeagleBoard, Armbian, or ASUS Tinker Board.
        /// </summary>
        /// <param name="theme">The SBC <see cref="AppTheme"/>.</param>
        /// <param name="size">The square bitmap width and height in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> displaying the SBC emblem.</returns>
        public static Bitmap CreateSbcIcon(AppTheme theme, int size = 28) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if(size != 28)
                g.ScaleTransform(size / 28f, size / 28f);

            switch(theme) {
                case AppTheme.NvidiaJetson:
                    using(var nv = new SolidBrush(Color.FromArgb(118, 185, 0)))
                    using(var dk = new SolidBrush(Color.FromArgb(26, 26, 26)))
                    using(var wp = new Pen(Color.White, 2.0f)) {
                        g.FillRectangle(nv, 3f, 3f, 22f, 22f);
                        g.FillEllipse(dk, 7f, 8f, 14f, 12f);
                        g.DrawArc(wp, 8.5f, 9.5f, 11f, 9f, 180, 180);
                        g.FillEllipse(Brushes.White, 12.2f, 12.5f, 3.6f, 3.6f);
                    }
                    break;
                case AppTheme.BeagleBoard:
                    using(var br = new SolidBrush(Color.FromArgb(74, 46, 27)))
                    using(var or = new SolidBrush(Color.FromArgb(232, 119, 34))) {
                        g.FillEllipse(or, 2f, 2f, 24f, 24f);
                        g.FillEllipse(br, 4.5f, 8f, 5f, 11f);
                        g.FillEllipse(br, 18.5f, 8f, 5f, 11f);
                        g.FillEllipse(Brushes.White, 8f, 6.5f, 12f, 14f);
                        g.FillEllipse(br, 10.5f, 10.5f, 2.4f, 2.4f);
                        g.FillEllipse(br, 15.1f, 10.5f, 2.4f, 2.4f);
                        g.FillEllipse(br, 12.4f, 14.5f, 3.2f, 2.4f);
                    }
                    break;
                case AppTheme.Armbian:
                    using(var tg = new SolidBrush(Color.FromArgb(255, 107, 0)))
                    using(var sl = new SolidBrush(Color.FromArgb(38, 50, 56)))
                    using(var ap = new Pen(Color.White, 2.4f)) {
                        g.FillEllipse(sl, 2f, 2f, 24f, 24f);
                        g.FillEllipse(tg, 4f, 4f, 20f, 20f);
                        g.DrawLine(ap, 9.5f, 19f, 14f, 8f);
                        g.DrawLine(ap, 18.5f, 19f, 14f, 8f);
                        g.DrawLine(ap, 11.2f, 15.5f, 16.8f, 15.5f);
                    }
                    break;
                default:
                    using(var bl = new SolidBrush(Color.FromArgb(0, 83, 155)))
                    using(var gd = new SolidBrush(Color.FromArgb(245, 166, 35)))
                    using(var tp = new Pen(Color.White, 2.4f)) {
                        g.FillRectangle(bl, 3f, 3f, 22f, 22f);
                        g.FillRectangle(gd, 3f, 3f, 22f, 3.5f);
                        g.DrawLine(tp, 8.5f, 10.5f, 19.5f, 10.5f);
                        g.DrawLine(tp, 14f, 10.5f, 14f, 20.5f);
                    }
                    break;
            }
            return bmp;
        }
    }
}
