using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
namespace SpartanMetrics {
    /// <summary>
    /// Gets or executes <c>SpartanLogoRenderer</c>.
    /// </summary>
    internal static class SpartanLogoRenderer {
        /// <summary>
        /// Gets or executes <c>FindSrc</c>.
        /// </summary>
        private static string? FindSrc() {
            string[] dirs = { AppDomain.CurrentDomain.BaseDirectory, Directory.GetCurrentDirectory(), Path.Combine(Directory.GetCurrentDirectory(), "SpartanMetrics") };
            string[] names = { "app_icon.png" };
            return dirs.SelectMany(d => names.Select(n => Path.Combine(d, n))).FirstOrDefault(File.Exists);
        }

        /// <summary>
        /// Gets or executes <c>Render</c>.
        /// </summary>
        public static Bitmap Render(int s) {
            string? p = FindSrc();

            if(p == null)
                return new Bitmap(s, s);

            using var raw = new Bitmap(p);
            int w = raw.Width, h = raw.Height;
            using var clean = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            var vis = new bool[w, h];
            var q = new Queue<(int X, int Y)>();

            bool IsBg(int x, int y) {
                var c = raw.GetPixel(x, y);
                return c.R < 35 && c.G < 35 && c.B < 35;
            }

            for(int x = 0; x < w; x++) {
                if(IsBg(x, 0)) {
                    vis[x, 0] = true;
                    q.Enqueue((x, 0));
                }
                if(IsBg(x, h - 1)) {
                    vis[x, h - 1] = true;
                    q.Enqueue((x, h - 1));
                }
            }

            for(int y = 0; y < h; y++) {
                if(IsBg(0, y)) {
                    vis[0, y] = true;
                    q.Enqueue((0, y));
                }
                if(IsBg(w - 1, y)) {
                    vis[w - 1, y] = true;
                    q.Enqueue((w - 1, y));
                }
            }

            while(q.Count > 0) {
                var (cx, cy) = q.Dequeue();
                foreach(var (nx, ny) in new[] { (cx - 1, cy), (cx + 1, cy), (cx, cy - 1), (cx, cy + 1) })
                    if(nx >= 0 && nx < w && ny >= 0 && ny < h && !vis[nx, ny] && IsBg(nx, ny)) {
                        vis[nx, ny] = true;
                        q.Enqueue((nx, ny));
                    }
            }

            int x0 = w, y0 = h, x1 = 0, y1 = 0;

            for(int y = 0; y < h; y++)
                for(int x = 0; x < w; x++) {
                    if(vis[x, y])
                        clean.SetPixel(x, y, Color.Transparent);
                    else {
                        if(x < x0)
                            x0 = x;

                        if(x > x1)
                            x1 = x;

                        if(y < y0)
                            y0 = y;

                        if(y > y1)
                            y1 = y;

                        var c = raw.GetPixel(x, y);
                        int lum = (c.R + c.G + c.B) / 3;
                        bool nb = (x > 0 && vis[x - 1, y]) || (x + 1 < w && vis[x + 1, y]) || (y > 0 && vis[x, y - 1]) || (y + 1 < h && vis[x, y + 1]);
                        clean.SetPixel(x, y, nb && lum < 55 ? Color.FromArgb(145, c.R, c.G, c.B) : c);
                    }
                }

            if(x1 <= x0 || y1 <= y0) {
                x0 = 0;
                y0 = 0;
                x1 = w - 1;
                y1 = h - 1;
            }

            int cw = x1 - x0 + 1, ch = y1 - y0 + 1, side = Math.Max(cw, ch);
            using var sq = new Bitmap(side, side);
            using(var gs = Graphics.FromImage(sq)) {
                gs.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gs.DrawImage(clean, new Rectangle((side - cw) / 2, (side - ch) / 2, cw, ch), new Rectangle(x0, y0, cw, ch), GraphicsUnit.Pixel);
            }
            Bitmap cur = (Bitmap)sq.Clone();

            while(cur.Width > s * 2) {
                int nw = cur.Width / 2;
                var nxt = new Bitmap(nw, nw);
                using(var gn = Graphics.FromImage(nxt)) {
                    gn.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gn.DrawImage(cur, 0, 0, nw, nw);
                }
                cur.Dispose();
                cur = nxt;
            }

            var dst = new Bitmap(s, s);
            using(var gd = Graphics.FromImage(dst)) {
                gd.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gd.SmoothingMode = SmoothingMode.AntiAlias;
                gd.PixelOffsetMode = PixelOffsetMode.HighQuality;
                gd.DrawImage(cur, 0, 0, s, s);
            }
            cur.Dispose();
            var sharp = new Bitmap(s, s);

            for(int y = 0; y < s; y++)
                for(int x = 0; x < s; x++) {
                    var c = dst.GetPixel(x, y);

                    if(c.A < 20 || x == 0 || y == 0 || x == s - 1 || y == s - 1) {
                        sharp.SetPixel(x, y, c);
                        continue;
                    }

                    int r = c.R * 5, g2 = c.G * 5, b2 = c.B * 5;

                    foreach(var (dx, dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }) {
                        var n = dst.GetPixel(x + dx, y + dy);
                        r -= n.R;
                        g2 -= n.G;
                        b2 -= n.B;
                    }

                    sharp.SetPixel(x, y, Color.FromArgb(c.A, Math.Clamp(r, 0, 255), Math.Clamp(g2, 0, 255), Math.Clamp(b2, 0, 255)));
                }
            dst.Dispose();
            return sharp;
        }

        /// <summary>
        /// Gets or executes <c>EnsureAssets</c>.
        /// </summary>
        public static void EnsureAssets(string dir) {
            try {
                int[] sz = { 16, 24, 32, 64 };
                using var ms = new MemoryStream();
                using var bw = new BinaryWriter(ms);
                bw.Write((short)0);
                bw.Write((short)1);
                bw.Write((short)sz.Length);
                var pngs = new byte[sz.Length][];

                for(int i = 0; i < sz.Length; i++) {
                    using var bmp = Render(sz[i]);
                    using var pms = new MemoryStream();
                    bmp.Save(pms, System.Drawing.Imaging.ImageFormat.Png);
                    pngs[i] = pms.ToArray();
                }

                int off = 6 + 16 * sz.Length;

                for(int i = 0; i < sz.Length; i++) {
                    bw.Write((byte)sz[i]);
                    bw.Write((byte)sz[i]);
                    bw.Write((byte)0);
                    bw.Write((byte)0);
                    bw.Write((short)1);
                    bw.Write((short)32);
                    bw.Write(pngs[i].Length);
                    bw.Write(off);
                    off += pngs[i].Length;
                }

                foreach(var p in pngs)
                    bw.Write(p);

                File.WriteAllBytes(Path.Combine(dir, "app_icon.ico"), ms.ToArray());
            }
            catch { }
        }
    }
}

