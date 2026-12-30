// ============================================================================
// File:        WorldFlagRenderer.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Builds Light/Dark ThemePalettes and renders 28x28 GDI+ flag
//              icons for all 50 U.S. states and 195 countries.
// ============================================================================
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SpartanMetrics {
    /// <summary>
    /// Builds <see cref="ThemePalette"/> definitions and 28x28 GDI+ flag icons for states and countries.
    /// </summary>
    internal static class WorldFlagRenderer {
        /// <summary>
        /// Creates a Light or Dark <see cref="ThemePalette"/> from primary and secondary colors.
        /// </summary>
        public static ThemePalette BuildPalette(string name, Color p1, Color p2, bool dark) {
            Color Blend(Color a, Color b, float t) => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
            string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
            Color bg = dark ? Blend(Color.FromArgb(18, 22, 30), p1, 0.14f) : Blend(Color.FromArgb(247, 249, 253), p1, 0.05f);
            Color card = dark ? Blend(Color.FromArgb(26, 31, 42), p1, 0.16f) : Color.White, ctl = dark ? Blend(Color.FromArgb(32, 38, 50), p1, 0.18f) : Color.White;
            Color grd = dark ? Blend(Color.FromArgb(48, 56, 72), p1, 0.25f) : Blend(Color.FromArgb(205, 214, 228), p1, 0.20f);
            Color fg = dark ? Color.FromArgb(242, 245, 250) : Blend(Color.FromArgb(20, 26, 36), p1, 0.15f), acc = dark ? Blend(p1, Color.White, 0.18f) : p1;
            return new ThemePalette { DisplayName = $"{name} ({(dark ? "Dark" : "Light")})", UseDarkTitleBar = dark, WhiteSelectionText = true, FormBg = bg, PanelBg = dark ? Blend(Color.FromArgb(24, 30, 42), p1, 0.45f) : p1, MenuBg = dark ? p1 : p2, PanelTextFg = Color.White, ControlBg = ctl, CardBg = card, AltRowBg = dark ? Blend(Color.FromArgb(22, 27, 36), p1, 0.15f) : Blend(Color.FromArgb(238, 243, 250), p1, 0.08f), TextFg = fg, MutedFg = dark ? Blend(Color.FromArgb(190, 205, 225), p1, 0.35f) : p1, GridColor = grd, HeaderBg = dark ? Blend(Color.FromArgb(20, 25, 35), p1, 0.50f) : p2, SelectionBg = acc, PrimaryAccent = acc, SecondaryAccent = p2, MenuHoverBg = dark ? Blend(Color.FromArgb(44, 52, 68), p1, 0.28f) : Blend(Color.FromArgb(228, 236, 248), p1, 0.14f), PlotFigureHex = Hex(bg), PlotDataHex = Hex(card), PlotAxisHex = Hex(acc), PlotGridHex = Hex(grd), PlotLegendBgHex = Hex(ctl), PlotLegendFontHex = Hex(fg), PlotLegendOutlineHex = Hex(acc) };
        }

        /// <summary>
        /// Renders a 28x28 flag bitmap using the specified layout code and colors.
        /// </summary>
        public static Bitmap Render(string style, Color c1, Color c2, Color c3, int size = 28) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = 3, y = 6, w = 22, h = 16;
            g.SetClip(new Rectangle(x, y, w, h));
            using var b1 = new SolidBrush(c1);
            using var b2 = new SolidBrush(c2);
            using var b3 = new SolidBrush(c3);
            g.FillRectangle(b1, x, y, w, h);
            switch(style) {
                case "h" or "hc":
                    g.FillRectangle(b2, x, y + 5, w, 6);
                    g.FillRectangle(b3, x, y + 11, w, 5);

                    if(style == "hc")
                        g.FillEllipse(b1, x + 9, y + 6, 4, 4);

                    break;
                case "v" or "vc":
                    g.FillRectangle(b2, x + 7, y, 8, h);
                    g.FillRectangle(b3, x + 15, y, 7, h);

                    if(style == "vc")
                        g.FillEllipse(b3, x + 9, y + 6, 4, 4);

                    break;
                case "b":
                    g.FillRectangle(b2, x, y + 8, w, 8);
                    break;
                case "vb":
                    g.FillRectangle(b2, x + 11, y, 11, h);
                    break;
                case "n" or "nw":

                    if(style == "nw")
                        g.FillRectangle(Brushes.White, x, y, w, h);

                    var cb = style == "nw" ? b1 : Brushes.White;
                    g.FillRectangle(cb, x + 6, y, 3, h);
                    g.FillRectangle(cb, x, y + 6, w, 3);
                    break;
                case "x" or "fl":

                    if(style == "fl")
                        g.FillRectangle(Brushes.White, x, y, w, h);

                    using(var pn = new Pen(b2.Color, 2.6f)) {
                        g.DrawLine(pn, x, y, x + w, y + h);
                        g.DrawLine(pn, x + w, y, x, y + h);
                    }

                    if(c3 != Color.White && c3 != c1)
                        g.FillEllipse(b3, x + 8, y + 5, 6, 6);

                    break;
                case "de":
                    g.FillPolygon(b2, new[] { new Point(x + 11, y + 2), new Point(x + 19, y + 8), new Point(x + 11, y + 14), new Point(x + 3, y + 8) });
                    g.FillEllipse(b3, x + 9, y + 6, 4, 4);
                    break;
                case "in":
                    g.FillRectangle(b2, x + 10, y + 5, 2, 7);
                    g.FillEllipse(b2, x + 9, y + 3, 4, 3);
                    using(var ip = new Pen(b2.Color, 1.2f) { DashStyle = DashStyle.Dot })
                        g.DrawEllipse(ip, x + 5, y + 2, 12, 12);
                    break;
                case "la":
                    g.FillEllipse(Brushes.White, x + 8, y + 4, 6, 5);
                    g.FillRectangle(b3, x + 7, y + 9, 8, 3);
                    break;
                case "nv":
                    g.FillEllipse(b2, x + 3, y + 3, 5, 5);
                    g.FillRectangle(b3, x + 3, y + 8, 5, 2);
                    break;
                case "ok":
                    g.FillEllipse(b2, x + 7, y + 4, 8, 8);
                    using(var op = new Pen(Color.White, 1.5f))
                        g.DrawLine(op, x + 6, y + 11, x + 16, y + 5);
                    break;
                case "ri":
                    g.FillRectangle(Brushes.White, x, y, w, h);
                    g.FillRectangle(b2, x + 10, y + 4, 2, 7);
                    g.DrawArc(new Pen(b2.Color, 1.5f), x + 8, y + 7, 6, 5, 0, 180);
                    using(var rp = new Pen(b2.Color, 1.2f) { DashStyle = DashStyle.Dot })
                        g.DrawEllipse(rp, x + 5, y + 2, 12, 12);
                    break;
                case "sd":
                    g.FillEllipse(b2, x + 7, y + 4, 8, 8);
                    using(var sp = new Pen(b2.Color, 1.2f) { DashStyle = DashStyle.Dash })
                        g.DrawEllipse(sp, x + 5, y + 2, 12, 12);
                    break;
                case "wa":
                    g.FillEllipse(b2, x + 7, y + 4, 8, 8);
                    g.FillEllipse(b3, x + 9, y + 5, 4, 5);
                    break;
                case "wv":
                    g.FillRectangle(Brushes.White, x, y, w, h);
                    using(var wp = new Pen(b2.Color, 2.2f))
                        g.DrawRectangle(wp, x + 1, y + 1, w - 2, h - 2);
                    g.FillEllipse(b3, x + 8, y + 5, 6, 6);
                    break;
                case "sw":
                    g.FillRectangle(Brushes.White, x + 9, y + 3, 4, 10);
                    g.FillRectangle(Brushes.White, x + 6, y + 6, 10, 4);
                    break;
                case "uk":
                    using(var wp = new Pen(Color.White, 2f)) {
                        g.DrawLine(wp, x, y, x + w, y + h);
                        g.DrawLine(wp, x + w, y, x, y + h);
                    }
                    g.FillRectangle(Brushes.White, x + 9, y, 4, h);
                    g.FillRectangle(Brushes.White, x, y + 6, w, 4);
                    g.FillRectangle(b2, x + 10, y, 2, h);
                    g.FillRectangle(b2, x, y + 7, w, 2);
                    break;
                case "cw":
                    g.FillRectangle(Brushes.White, x, y, 10, 8);
                    g.FillRectangle(b2, x + 4, y, 2, 8);
                    g.FillRectangle(b2, x, y + 3, 10, 2);
                    g.FillEllipse(Brushes.White, x + 14, y + 4, 3, 3);
                    g.FillEllipse(Brushes.White, x + 16, y + 10, 3, 3);
                    break;
                case "ca2":
                    g.FillRectangle(Brushes.White, x + 6, y, 10, h);
                    g.FillEllipse(b1, x + 8, y + 5, 6, 6);
                    break;
                case "ch":
                    g.FillRectangle(Brushes.White, x, y, w, 8);
                    g.FillRectangle(b2, x, y + 8, w, 8);
                    g.FillPolygon(b3, new[] { new Point(x, y), new Point(x + 10, y + 8), new Point(x, y + h) });
                    break;
                case "cr":
                    g.FillEllipse(b2, x + 6, y + 4, 8, 8);
                    g.FillEllipse(b1, x + 8, y + 5, 6, 6);
                    g.FillEllipse(b2, x + 14, y + 7, 3, 3);
                    break;
                case "ew":
                    g.FillRectangle(Brushes.White, x, y, w, h);
                    g.FillEllipse(b2, x + 8, y + 5, 6, 6);
                    break;
                case "az":
                    g.FillRectangle(b1, x, y + 8, w, 8);
                    g.FillRectangle(b2, x, y, w, 8);

                    for(int i = 0; i < 5; i++)
                        g.FillPolygon(b3, new[] { new Point(x + 11, y + 8), new Point(x + i * 5, y), new Point(x + i * 5 + 2, y) });

                    g.FillEllipse(new SolidBrush(Color.FromArgb(206, 92, 23)), x + 8, y + 5, 6, 6);
                    break;
                case "tx":
                    g.FillRectangle(Brushes.White, x + 7, y, 15, 8);
                    g.FillRectangle(b2, x + 7, y + 8, 15, 8);
                    g.FillEllipse(Brushes.White, x + 2, y + 6, 4, 4);
                    break;
                case "ca":
                    g.FillRectangle(Brushes.White, x, y, w, h);
                    g.FillRectangle(b2, x, y + 13, w, 3);
                    g.FillEllipse(b2, x + 3, y + 2, 3, 3);
                    g.FillEllipse(b3, x + 8, y + 6, 7, 4);
                    break;
                case "co":
                    g.FillRectangle(Brushes.White, x, y + 5, w, 6);
                    g.FillEllipse(b2, x + 5, y + 4, 8, 8);
                    g.FillEllipse(b3, x + 7, y + 6, 4, 4);
                    break;
                case "nm":
                    g.FillRectangle(b2, x + 10, y + 3, 2, 10);
                    g.FillRectangle(b2, x + 6, y + 7, 10, 2);
                    g.FillEllipse(b1, x + 9, y + 6, 4, 4);
                    break;
                case "oh":
                    g.FillRectangle(Brushes.White, x, y, w, h);
                    g.FillRectangle(b1, x, y + 3, w, 3);
                    g.FillRectangle(b1, x, y + 10, w, 3);
                    g.FillPolygon(b2, new[] { new Point(x, y), new Point(x + 11, y + 8), new Point(x, y + h) });
                    g.FillEllipse(Brushes.White, x + 2, y + 6, 4, 4);
                    break;
                case "md":
                    g.FillRectangle(b2, x, y, 11, 8);
                    g.FillRectangle(b3, x + 11, y, 11, 8);
                    g.FillRectangle(b3, x, y + 8, 11, 8);
                    g.FillRectangle(b2, x + 11, y + 8, 11, 8);
                    g.FillRectangle(Brushes.White, x + 15, y, 2, 8);
                    g.FillRectangle(Brushes.White, x + 4, y + 8, 2, 8);
                    break;
                case "tn":
                    g.FillRectangle(b2, x + 19, y, 3, h);
                    g.FillEllipse(Brushes.White, x + 7, y + 4, 8, 8);
                    g.FillEllipse(b2, x + 8, y + 5, 6, 6);
                    break;
                case "sc":
                    g.FillEllipse(Brushes.White, x + 3, y + 3, 4, 4);
                    g.FillRectangle(Brushes.White, x + 10, y + 6, 2, 7);
                    g.FillEllipse(Brushes.White, x + 8, y + 4, 6, 3);
                    break;
                case "ak":

                    foreach(var pt in new[] { new Point(x + 4, y + 5), new Point(x + 7, y + 7), new Point(x + 10, y + 9), new Point(x + 13, y + 10), new Point(x + 14, y + 13), new Point(x + 18, y + 3) })
                        g.FillEllipse(b2, pt.X, pt.Y, 2, 2);

                    break;
                case "wy":
                    using(var rp = new Pen(b2, 2.5f))
                        g.DrawRectangle(rp, x + 1, y + 1, w - 2, h - 2);
                    g.FillEllipse(Brushes.White, x + 8, y + 6, 6, 4);
                    break;
                case "mn":
                    g.FillRectangle(b2, x + 9, y, 13, h);
                    g.FillEllipse(Brushes.White, x + 3, y + 6, 4, 4);
                    break;
                case "cs":
                    g.FillRectangle(Brushes.White, x, y + 5, w, 6);
                    g.FillRectangle(b2, x, y, 10, 11);
                    g.FillEllipse(b3, x + 3, y + 4, 4, 4);
                    break;
                case "ar":
                    g.FillPolygon(b3, new[] { new Point(x + 11, y + 1), new Point(x + 20, y + 8), new Point(x + 11, y + 15), new Point(x + 2, y + 8) });
                    g.FillPolygon(Brushes.White, new[] { new Point(x + 11, y + 3), new Point(x + 18, y + 8), new Point(x + 11, y + 13), new Point(x + 4, y + 8) });
                    g.FillEllipse(b1, x + 9, y + 6, 4, 4);
                    break;
                case "ms":
                    g.FillRectangle(b3, x + 5, y, 12, h);
                    g.FillRectangle(b2, x + 4, y, 1, h);
                    g.FillRectangle(b2, x + 17, y, 1, h);
                    g.FillEllipse(Brushes.White, x + 8, y + 5, 6, 6);
                    g.FillEllipse(b2, x + 10, y + 7, 2, 2);
                    break;
                case "nc":
                    g.FillRectangle(b1, x, y, 7, h);
                    g.FillRectangle(b2, x + 7, y, 15, 8);
                    g.FillRectangle(Brushes.White, x + 7, y + 8, 15, 8);
                    g.FillEllipse(Brushes.White, x + 2, y + 6, 4, 4);
                    break;
                case "ia":
                    g.FillRectangle(Brushes.White, x + 6, y, 10, h);
                    g.FillRectangle(b2, x + 16, y, 6, h);
                    g.FillEllipse(b3, x + 9, y + 5, 4, 4);
                    break;
                case "mo":
                    g.FillRectangle(Brushes.White, x, y + 5, w, 6);
                    g.FillRectangle(b3, x, y + 11, w, 5);
                    g.FillEllipse(b3, x + 8, y + 5, 6, 6);
                    g.FillEllipse(Brushes.White, x + 9, y + 6, 4, 4);
                    break;
                case "ut":
                    g.FillRectangle(Brushes.White, x, y + 5, w, 6);
                    g.FillRectangle(b3, x, y + 11, w, 5);
                    g.FillPolygon(b1, new[] { new Point(x + 11, y + 3), new Point(x + 15, y + 7), new Point(x + 13, y + 12), new Point(x + 9, y + 12), new Point(x + 7, y + 7) });
                    g.FillEllipse(new SolidBrush(Color.FromArgb(255, 184, 28)), x + 9, y + 6, 4, 4);
                    break;
                case "sh":
                    g.FillPolygon(Brushes.White, new[] { new Point(x + 8, y + 3), new Point(x + 14, y + 3), new Point(x + 14, y + 10), new Point(x + 11, y + 13), new Point(x + 8, y + 10) });
                    g.FillEllipse(b2, x + 10, y + 5, 2, 4);
                    break;
                case "tr":
                    g.FillPolygon(Brushes.White, new[] { new Point(x + 8, y + 3), new Point(x + 14, y + 3), new Point(x + 14, y + 10), new Point(x + 11, y + 13), new Point(x + 8, y + 10) });
                    g.FillPolygon(b2, new[] { new Point(x + 11, y + 4), new Point(x + 13, y + 10), new Point(x + 9, y + 10) });
                    break;
                case "bn":
                    g.FillRectangle(Brushes.White, x + 7, y + 2, 8, 2);
                    g.FillPolygon(b2, new[] { new Point(x + 8, y + 4), new Point(x + 14, y + 4), new Point(x + 14, y + 10), new Point(x + 11, y + 13), new Point(x + 8, y + 10) });
                    g.FillRectangle(Brushes.White, x + 7, y + 13, 8, 2);
                    break;
                default:
                    g.FillEllipse(b2, x + 8, y + 5, 6, 6);
                    g.FillEllipse(b3, x + 9, y + 6, 4, 4);
                    break;
            }
            g.ResetClip();
            using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f);
            g.DrawRectangle(pen, x, y, w, h);
            return bmp;
        }

        /// <summary>
        /// Renders a 28x28 European Union (EU) flag icon with a ring of 12 gold stars on royal blue.
        /// </summary>
        /// <param name="size">The square bitmap width and height in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> displaying the EU flag.</returns>
        public static Bitmap CreateEuFlagIcon(int size = 28) {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = 3, y = 6, w = 22, h = 16;
            using var blue = new SolidBrush(Color.FromArgb(0, 51, 153));
            using var gold = new SolidBrush(Color.FromArgb(255, 204, 0));
            g.FillRectangle(blue, x, y, w, h);
            float cx = x + w / 2f, cy = y + h / 2f, r = 4.6f;

            for(int i = 0; i < 12; i++) {
                double a = i * Math.PI / 6.0;
                g.FillEllipse(gold, cx + (float)(Math.Cos(a) * r) - 0.85f, cy + (float)(Math.Sin(a) * r) - 0.85f, 1.7f, 1.7f);
            }

            using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f);
            g.DrawRectangle(pen, x, y, w, h);
            return bmp;
        }
    }
}

