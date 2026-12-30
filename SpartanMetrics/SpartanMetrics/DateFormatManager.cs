using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
namespace SpartanMetrics {
    /// <summary>
    /// Manages user-selectable date formats, persistence, and 28x28 menu icons.
    /// </summary>
    internal static class DateFormatManager {
        /// <summary>
        /// Gets or executes <c>DateFormatOption</c>.
        /// </summary>
        public sealed record DateFormatOption(string Id, string Pattern, string Label, string Badge);
        public static readonly DateFormatOption[] Options = new[] { new DateFormatOption("US", "MM/dd/yyyy", "MM/dd/yyyy  (12/25/2026)", "US"), new DateFormatOption("EU", "dd/MM/yyyy", "dd/MM/yyyy  (25/12/2026)", "EU"), new DateFormatOption("ISO", "yyyy-MM-dd", "yyyy-MM-dd  (2026-12-25)", "ISO"), new DateFormatOption("SHORT", "MMM dd, yyyy", "MMM dd, yyyy  (Dec 25, 2026)", "MMM"), new DateFormatOption("DMY", "dd MMM yyyy", "dd MMM yyyy  (25 Dec 2026)", "DMY"), new DateFormatOption("COMPACT", "M/d/yyyy", "M/d/yyyy  (12/25/2026)", "M/D") };

        /// <summary>
        /// Gets or executes <c>PrefPath</c>.
        /// </summary>
        private static string PrefPath => Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics"), "date_format.txt");

        /// <summary>
        /// Gets or executes <c>CurrentPattern</c>.
        /// </summary>
        public static string CurrentPattern { get; private set; } = Load();

        /// <summary>
        /// Gets or executes <c>Load</c>.
        /// </summary>
        private static string Load() {
            try {
                if(File.Exists(PrefPath)) {
                    string s = File.ReadAllText(PrefPath).Trim();
                    if(!string.IsNullOrEmpty(s))
                        return s;
                }
            }
            catch { }
            return "MM/dd/yyyy";
        }

        /// <summary>
        /// Gets or executes <c>SetFormat</c>.
        /// </summary>
        public static void SetFormat(string pattern) {
            Directory.CreateDirectory(Path.GetDirectoryName(PrefPath)!);
            CurrentPattern = pattern;
            try {
                File.WriteAllText(PrefPath, pattern);
            }
            catch { }
        }

        /// <summary>
        /// Gets or executes <c>Format</c>.
        /// </summary>
        public static string Format(DateTime dt) => dt.ToString(CurrentPattern, CultureInfo.InvariantCulture);

        /// <summary>
        /// Executes the <c>FormatWithTime</c> operation.
        /// </summary>
        public static string FormatWithTime(DateTime dt) => dt.ToString(CurrentPattern + " HH:mm", CultureInfo.InvariantCulture);

        /// <summary>
        /// Gets or executes <c>CreateMenuIcon</c>.
        /// </summary>
        public static Bitmap CreateMenuIcon(int s = 28) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.White);
            g.FillRectangle(bg, 3, 5, 22, 20);
            using var hdr = new SolidBrush(Color.FromArgb(220, 38, 38));
            g.FillRectangle(hdr, 3, 5, 22, 6);
            using var pen = new Pen(Color.FromArgb(55, 65, 81), 1.5f);
            g.DrawRectangle(pen, 3, 5, 22, 20);
            g.DrawLine(pen, 8, 3, 8, 7);
            g.DrawLine(pen, 20, 3, 20, 7);
            using var f = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var tb = new SolidBrush(Color.FromArgb(30, 41, 59));
            g.DrawString("25", f, tb, 6.5f, 11.5f);
            return b;
        }

        /// <summary>
        /// Gets or executes <c>CreateOptionIcon</c>.
        /// </summary>
        public static Bitmap CreateOptionIcon(string badge, bool active, int s = 28) {
            var b = new Bitmap(s, s);
            using var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if(badge == "US") {
                int x = 3, y = 6, w = 22, h = 16;
                g.FillRectangle(Brushes.White, x, y, w, h);
                using var r = new SolidBrush(Color.FromArgb(178, 34, 52));

                for(int i = 0; i < 7; i += 2)
                    g.FillRectangle(r, x, y + i * h / 7f, w, h / 7f + 0.5f);

                using var bl = new SolidBrush(Color.FromArgb(60, 59, 110));
                g.FillRectangle(bl, x, y, w * 0.45f, h * 0.56f);
                using var p = new Pen(Color.FromArgb(140, 100, 100, 100), 1f);
                g.DrawRectangle(p, x, y, w, h);
            }
            else if(badge == "EU") {
                int x = 3, y = 6, w = 22, h = 16;
                using var bl = new SolidBrush(Color.FromArgb(0, 51, 153));
                g.FillRectangle(bl, x, y, w, h);
                using var gd = new SolidBrush(Color.FromArgb(255, 204, 0));
                for(int i = 0; i < 12; i++) {
                    double a = i * Math.PI / 6;
                    g.FillEllipse(gd, (float)(14 + 5.2 * Math.Cos(a) - 1), (float)(14 + 5.2 * Math.Sin(a) - 1), 2.1f, 2.1f);
                }
            }
            else if(badge == "ISO") {
                using var bg = new SolidBrush(Color.FromArgb(14, 116, 144));
                g.FillEllipse(bg, 2, 2, 24, 24);
                using var p = new Pen(Color.FromArgb(186, 230, 253), 1.4f);
                g.DrawEllipse(p, 3, 3, 22, 22);
                g.DrawEllipse(p, 8, 3, 12, 22);
                g.DrawLine(p, 3, 14, 25, 14);
                using var ac = new Pen(Color.FromArgb(250, 204, 21), 2f);
                g.DrawArc(ac, 4, 4, 20, 20, 210, 120);
            }
            else {
                Color hdr = badge == "MMM" ? Color.FromArgb(16, 185, 129) : badge == "DMY" ? Color.FromArgb(245, 158, 11) : Color.FromArgb(139, 92, 246);
                string txt = badge == "MMM" ? "DEC" : badge == "DMY" ? "25" : "1/5";
                using var hbr = new SolidBrush(hdr);
                g.FillRectangle(Brushes.White, 4, 4, 20, 20);
                g.FillRectangle(hbr, 4, 4, 20, 6.5f);
                using var bd = new Pen(hdr, 1.5f);
                g.DrawRectangle(bd, 4, 4, 20, 20);
                using var fn = new Font("Segoe UI", 6.8f, FontStyle.Bold);
                var sz = g.MeasureString(txt, fn);
                using var tb = new SolidBrush(Color.FromArgb(30, 41, 59));
                g.DrawString(txt, fn, tb, (s - sz.Width) / 2f, 11f);
            }

            if(active) {
                using var sel = new Pen(Color.FromArgb(0, 120, 215), 2f);
                g.DrawRectangle(sel, 1, 1, s - 3, s - 3);
            }

            return b;
        }
    }
}

