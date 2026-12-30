using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.Json;
namespace SpartanMetrics {
    /// <summary>
    /// Gets or executes <c>CustomThemeManager</c>.
    /// </summary>
    internal static class CustomThemeManager {
        /// <summary>
        /// Gets or executes <c>CustomThemeConfig</c>.
        /// </summary>
        internal sealed class CustomThemeConfig {
            /// <summary>
            /// Gets or executes <c>Name</c>.
            /// </summary>
            public string Name { get; set; } = "My Custom Theme";

            /// <summary>
            /// Gets or executes <c>PrimaryRgb</c>.
            /// </summary>
            public int PrimaryRgb { get; set; } = Color.FromArgb(0, 120, 215).ToArgb();

            /// <summary>
            /// Gets or executes <c>SecondaryRgb</c>.
            /// </summary>
            public int SecondaryRgb { get; set; } = Color.FromArgb(255, 122, 0).ToArgb();

            /// <summary>
            /// Gets or executes <c>HeaderRgb</c>.
            /// </summary>
            public int HeaderRgb { get; set; } = Color.FromArgb(24, 34, 48).ToArgb();

            /// <summary>
            /// Gets or executes <c>LightBgRgb</c>.
            /// </summary>
            public int LightBgRgb { get; set; } = Color.FromArgb(244, 246, 250).ToArgb();

            /// <summary>
            /// Gets or executes <c>DarkBgRgb</c>.
            /// </summary>
            public int DarkBgRgb { get; set; } = Color.FromArgb(24, 26, 32).ToArgb();
        }

        /// <summary>
        /// Gets or executes <c>ConfigPath</c>.
        /// </summary>
        private static string ConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "custom_theme.json");

        /// <summary>
        /// Gets or executes <c>Current</c>.
        /// </summary>
        public static CustomThemeConfig Current { get; private set; } = Load();

        /// <summary>
        /// Gets or executes <c>Load</c>.
        /// </summary>
        public static CustomThemeConfig Load() {
            try {
                if(File.Exists(ConfigPath))
                    return JsonSerializer.Deserialize<CustomThemeConfig>(File.ReadAllText(ConfigPath)) ?? new();
            }
            catch { }
            return new();
        }

        /// <summary>
        /// Gets or executes <c>Save</c>.
        /// </summary>
        public static void Save(CustomThemeConfig c) {
            Current = c;
            try {
                File.WriteAllText(ConfigPath, JsonSerializer.Serialize(c));
            }
            catch { }
        }

        /// <summary>
        /// Gets or executes <c>Hex</c>.
        /// </summary>
        private static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

        /// <summary>
        /// Gets or executes <c>GetPalette</c>.
        /// </summary>
        public static ThemePalette GetPalette(bool dark) {
            Color p1 = Color.FromArgb(Current.PrimaryRgb), p2 = Color.FromArgb(Current.SecondaryRgb), hdr = Color.FromArgb(Current.HeaderRgb), bg = Color.FromArgb(dark ? Current.DarkBgRgb : Current.LightBgRgb);
            Color card = dark ? ControlPaint.Light(bg, 0.08f) : Color.White, alt = dark ? ControlPaint.Light(bg, 0.04f) : ControlPaint.Dark(bg, 0.03f), fg = dark ? Color.FromArgb(242, 244, 248) : Color.FromArgb(26, 30, 38), grid = dark ? ControlPaint.Light(bg, 0.16f) : ControlPaint.Dark(bg, 0.12f);
            return new ThemePalette { DisplayName = $"{Current.Name} ({(dark ? "Dark" : "Light")})", UseDarkTitleBar = dark, WhiteSelectionText = true, FormBg = bg, PanelBg = dark ? card : p1, MenuBg = hdr, PanelTextFg = Color.White, ControlBg = dark ? ControlPaint.Light(bg, 0.12f) : Color.White, CardBg = card, AltRowBg = alt, TextFg = fg, MutedFg = p1, GridColor = grid, HeaderBg = hdr, SelectionBg = p1, PrimaryAccent = p1, SecondaryAccent = p2, MenuHoverBg = dark ? ControlPaint.Light(bg, 0.15f) : ControlPaint.Dark(bg, 0.06f), PlotFigureHex = Hex(bg), PlotDataHex = Hex(card), PlotAxisHex = Hex(fg), PlotGridHex = Hex(grid), PlotLegendBgHex = Hex(card), PlotLegendFontHex = Hex(fg), PlotLegendOutlineHex = Hex(p1) };
        }

        /// <summary>
        /// Gets or executes <c>CreateIcon</c>.
        /// </summary>
        public static Bitmap CreateIcon(int s = 28) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.FromArgb(Current.HeaderRgb));
            g.FillEllipse(bg, 2, 2, 24, 24);
            using var b1 = new SolidBrush(Color.FromArgb(Current.PrimaryRgb));
            g.FillEllipse(b1, 7, 7, 7, 7);
            using var b2 = new SolidBrush(Color.FromArgb(Current.SecondaryRgb));
            g.FillEllipse(b2, 15, 8, 6, 6);
            using var b3 = new SolidBrush(Color.FromArgb(52, 211, 153));
            g.FillEllipse(b3, 11, 15, 7, 7);
            return b;
        }
    }
}

