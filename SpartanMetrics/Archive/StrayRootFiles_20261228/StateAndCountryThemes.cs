// ============================================================================
// File:        StateAndCountryThemes.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Light/Dark ThemePalettes and 28x28 GDI+ flag icons for all
//              50 U.S. States and 50 Countries sorted alphabetically.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SpartanMetrics {
    /// <summary>Supplies Light/Dark <see cref="ThemePalette"/> entries and 28x28 flag icons for U.S. States and Countries.</summary>
    internal static class StateAndCountryThemes {
        /// <summary>Represents a state or country theme entry.</summary>
        internal sealed record GeoDef(AppTheme Theme, string Name, bool IsState, Color P1, Color P2, string Style);
        /// <summary>Holds all parsed state and country definitions.</summary>
        private static readonly GeoDef[] Defs = BuildDefs();
        /// <summary>Lookup dictionary mapping each <see cref="AppTheme"/> to its <see cref="GeoDef"/>.</summary>
        private static readonly Dictionary<AppTheme, GeoDef> Map = Defs.ToDictionary(d => d.Theme);

        /// <summary>Parses compact state and country definitions into <see cref="GeoDef"/> records.</summary>
        /// <returns>An array of <see cref="GeoDef"/> records.</returns>
        private static GeoDef[] BuildDefs() {
            var list = new List<GeoDef>();
            void Add(string raw, bool isState, string pfx) {
                foreach(var item in raw.Split(',')) {
                    var p = item.Split('|');

                    if(Enum.TryParse<AppTheme>(pfx + p[0].Replace(" ", ""), out var th))
                        list.Add(new GeoDef(th, p[0], isState, ColorTranslator.FromHtml("#" + p[1]), ColorTranslator.FromHtml("#" + p[2]), p[3]));
                }
            }
            Add("Alabama|B10021|780016|x,Alaska|0F204B|FFB612|s,Arizona|CE1126|002868|az,Arkansas|BF0A30|002868|d,California|B71234|008542|ca,Colorado|002868|BF0A30|co,Connecticut|002868|D4AF37|e,Delaware|005F73|D9B87C|d,Florida|C8102E|F2A900|fl,Georgia|BF0A30|002868|cs,Hawaii|002868|C8102E|uk,Idaho|003087|D4AF37|e,Illinois|003366|BF0A30|ew,Indiana|002D62|FFB81C|e,Iowa|002868|BF0A30|v,Kansas|0038A8|FFC72C|e,Kentucky|003087|D4AF37|e,Louisiana|003D79|D4AF37|e,Maine|003087|226E3C|e,Maryland|9D2235|EAAA00|md,Massachusetts|003087|D4AF37|ew,Michigan|002D62|D4AF37|e,Minnesota|002D62|52B2DC|mn,Mississippi|BF0A30|002868|v,Missouri|BF0A30|002868|h,Montana|003087|D4AF37|e,Nebraska|003087|D4AF37|e,Nevada|0038A8|A5ACAF|e,New Hampshire|003087|D4AF37|e,New Jersey|003087|D8B86A|eb,New Mexico|BF0A30|FFD700|nm,New York|002D62|D4AF37|e,North Carolina|002868|BF0A30|tx,North Dakota|003087|D4AF37|e,Ohio|C1121F|002868|oh,Oklahoma|0072CE|D4AF37|e,Oregon|002D62|FFC72C|e,Pennsylvania|002D62|D4AF37|e,Rhode Island|003087|D4AF37|ew,South Carolina|003366|506E91|sc,South Dakota|0072CE|FFC72C|e,Tennessee|CC0000|002D65|tn,Texas|002868|BF0A30|tx,Utah|002868|AA0200|h,Vermont|003087|226E3C|e,Virginia|003087|B41E2D|e,Washington|00843D|D4AF37|e,West Virginia|002868|D4AF37|ew,Wisconsin|003087|D4AF37|e,Wyoming|002868|BF0A30|wy", true, "State"); Add("Albania|DA291C|18181C|e,Andorra|0018A8|D0103A|v,Armenia|D90012|0033A0|h,Australia|00008B|DC143C|uk,Austria|C8102E|8C0C22|h,Azerbaijan|00B5E2|EF3340|h,Belarus|C8313E|4AA657|b,Belgium|18181C|C8102E|v,Bosnia and Herzegovina|002395|FECB00|d,Bulgaria|00966E|D62612|h,Canada|D80621|960416|ca2,Croatia|FF0000|171796|h,Cyprus|D57800|4E5B31|ew,Czechia|11457E|D7141A|ch,Denmark|C8102E|940C22|n,Estonia|0072CE|18181C|h,Finland|002F6C|0052A5|nw,France|002654|ED2939|v,Georgia|FF0000|AF0000|ew,Germany|18181C|DD0000|h,Hungary|CE2939|477050|h,Iceland|02529C|DC1E35|n,Ireland|169B62|FF883E|v,Italy|009246|CE2B37|v,Liechtenstein|002B7F|CE1126|b,Luxembourg|EF3340|00A3E0|h,Malta|CF142B|940E1E|v,Moldova|0046AE|CC092F|v,Monaco|CE1126|910C1A|b,Montenegro|C40308|D4AF37|e,Netherlands|AE1C28|21468B|h,New Zealand|00247D|CC142B|uk,North Macedonia|D20000|FFE600|x,Norway|BA0C2F|00205B|n,Poland|DC143C|960E2A|b,Portugal|006600|FF0000|v,Romania|002B7F|CE1126|v,Russia|0039A6|D52B1E|h,San Marino|5EB6E4|2E6E3C|b,Serbia|C6363C|0C4076|h,Slovakia|0B4EA2|EE1C25|h,Slovenia|005CE6|ED1C24|h,Spain|AA151B|F1BF00|h,Sweden|006AA7|FECC02|n,Switzerland|DA291C|961810|sw,Turkey|E30A17|9B0810|e,Ukraine|0057B7|FFD700|b,United Kingdom|012169|C8102E|uk,Vatican City|FFE000|B49100|v", false, "Country");
            return list.ToArray();
        }

        /// <summary>Returns all 50 U.S. States ordered alphabetically.</summary>
        /// <returns>Alphabetically ordered <see cref="GeoDef"/> sequence for U.S. States.</returns>
        public static IEnumerable<GeoDef> GetStatesAlphabetical() => Defs.Where(d => d.IsState).OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

        /// <summary>Returns all additional Countries ordered alphabetically.</summary>
        /// <returns>Alphabetically ordered <see cref="GeoDef"/> sequence for Countries.</returns>
        public static IEnumerable<GeoDef> GetCountriesAlphabetical() => Defs.Where(d => !d.IsState).OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

        /// <summary>Gets the Light or Dark <see cref="ThemePalette"/> for the specified state or country theme.</summary>
        /// <param name="theme">The <see cref="AppTheme"/> to resolve.</param>
        /// <param name="dark"><see langword="true"/> for Dark Mode; <see langword="false"/> for Light Mode.</param>
        /// <returns>A matching <see cref="ThemePalette"/> or <see langword="null"/>.</returns>
        public static ThemePalette? TryGet(AppTheme theme, bool dark) {
            if(!Map.TryGetValue(theme, out var d))
                return null;
            Color Blend(Color a, Color b, float t) => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
            string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
            Color bg = dark ? Blend(Color.FromArgb(18, 22, 30), d.P1, 0.14f) : Blend(Color.FromArgb(247, 249, 253), d.P1, 0.05f);
            Color card = dark ? Blend(Color.FromArgb(26, 31, 42), d.P1, 0.16f) : Color.White, ctl = dark ? Blend(Color.FromArgb(32, 38, 50), d.P1, 0.18f) : Color.White;
            Color grd = dark ? Blend(Color.FromArgb(48, 56, 72), d.P1, 0.25f) : Blend(Color.FromArgb(205, 214, 228), d.P1, 0.20f);
            Color fg = dark ? Color.FromArgb(242, 245, 250) : Blend(Color.FromArgb(20, 26, 36), d.P1, 0.15f), acc = dark ? Blend(d.P1, Color.White, 0.18f) : d.P1;
            return new ThemePalette { DisplayName = $"{d.Name} ({(dark ? "Dark" : "Light")})", UseDarkTitleBar = dark, WhiteSelectionText = true, FormBg = bg, PanelBg = dark ? Blend(Color.FromArgb(24, 30, 42), d.P1, 0.45f) : d.P1, MenuBg = dark ? d.P1 : d.P2, PanelTextFg = Color.White, ControlBg = ctl, CardBg = card, AltRowBg = dark ? Blend(Color.FromArgb(22, 27, 36), d.P1, 0.15f) : Blend(Color.FromArgb(238, 243, 250), d.P1, 0.08f), TextFg = fg, MutedFg = dark ? Blend(Color.FromArgb(190, 205, 225), d.P1, 0.35f) : d.P1, GridColor = grd, HeaderBg = dark ? Blend(Color.FromArgb(20, 25, 35), d.P1, 0.50f) : d.P2, SelectionBg = acc, PrimaryAccent = acc, SecondaryAccent = d.P2, MenuHoverBg = dark ? Blend(Color.FromArgb(44, 52, 68), d.P1, 0.28f) : Blend(Color.FromArgb(228, 236, 248), d.P1, 0.14f), PlotFigureHex = Hex(bg), PlotDataHex = Hex(card), PlotAxisHex = Hex(acc), PlotGridHex = Hex(grd), PlotLegendBgHex = Hex(ctl), PlotLegendFontHex = Hex(fg), PlotLegendOutlineHex = Hex(acc) };
        }

        /// <summary>Renders a 28x28 GDI+ flag icon for the specified state or country theme.</summary>
        /// <param name="theme">The <see cref="AppTheme"/> whose flag should be rendered.</param>
        /// <param name="size">The square bitmap size in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> displaying the flag.</returns>
        public static Bitmap CreateFlagIcon(AppTheme theme, int size = 28) {
            var bmp = new Bitmap(size, size);

            if(!Map.TryGetValue(theme, out var d))
                return bmp;
            using var g = Graphics.FromImage(bmp); g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = 3, y = 6, w = 22, h = 16; g.SetClip(new Rectangle(x, y, w, h));
            using var b1 = new SolidBrush(d.P1); using var b2 = new SolidBrush(d.P2);
            g.FillRectangle(b1, x, y, w, h);

            if(d.Style is "h" or "co" or "tx") {
                g.FillRectangle(Brushes.White, x, y + 5, w, 6);
                g.FillRectangle(b2, x, y + 11, w, 5);
            }
else if(d.Style is "v" or "ca2") {
    g.FillRectangle(Brushes.White, x + 7, y, 8, h);
    g.FillRectangle(b2, x + 15, y, 7, h);
}
            else if(d.Style == "b") { g.FillRectangle(b2, x, y + 8, w, 8); }
else if(d.Style is "n" or "nw") {
    if (d.Style == "nw") g.FillRectangle(Brushes.White, x, y, w, h);
    var cb = d.Style == "nw" ? b1 : Brushes.White;
    g.FillRectangle(cb, x + 6, y, 3, h);
    g.FillRectangle(cb, x, y + 6, w, 3);
}
else if(d.Style is "x" or "fl") {
    if (d.Style == "fl") g.FillRectangle(Brushes.White, x, y, w, h);
    using var pn = new Pen(d.Style == "fl" ? d.P1 : d.P2, 2.5f);
    g.DrawLine(pn, x, y, x + w, y + h);
    g.DrawLine(pn, x + w, y, x, y + h);
}
else if(d.Style == "sw") {
    g.FillRectangle(Brushes.White, x + 9, y + 3, 4, 10);
    g.FillRectangle(Brushes.White, x + 6, y + 6, 10, 4);
}
else if(d.Style == "uk") {
    using var wp = new Pen(Color.White, 2f);
    g.DrawLine(wp, x, y, x + w, y + h);
    g.DrawLine(wp, x + w, y, x, y + h);
    g.FillRectangle(Brushes.White, x + 9, y, 4, h);
    g.FillRectangle(Brushes.White, x, y + 6, w, 4);
    g.FillRectangle(b2, x + 10, y, 2, h);
    g.FillRectangle(b2, x, y + 7, w, 2);
}
else if(d.Style is "ew" or "ca") {
    g.FillRectangle(Brushes.White, x, y, w, h);
    g.FillEllipse(b1, x + 8, y + 5, 6, 6);
}
            else { g.FillEllipse(b2, x + 8, y + 5, 6, 6); }
            g.ResetClip(); using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f); g.DrawRectangle(pen, x, y, w, h);
            return bmp;
        }
    }
}