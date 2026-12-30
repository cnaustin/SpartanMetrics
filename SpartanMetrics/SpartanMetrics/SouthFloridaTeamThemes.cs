// ============================================================================
// File:        SouthFloridaTeamThemes.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Light/Dark ThemePalettes and cached official logo icons for
//              South Florida pro franchises and 15 NCAA/University teams.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;

namespace SpartanMetrics {
    /// <summary>
    /// Provides Light/Dark <see cref="ThemePalette"/> definitions and cached 28x28 logos for pro and college teams.
    /// </summary>
    internal static class SouthFloridaTeamThemes {
        private static readonly HttpClient LogoHttp = new() { Timeout = TimeSpan.FromSeconds(5) };

        /// <summary>
        /// Executes the <c>readonly</c> operation.
        /// </summary>
        private static readonly (AppTheme Theme, string Name, string UrlPath, Color P1, Color P2, string Mono)[] Colleges = {
            (AppTheme.CollegeAsu, "Arizona State", "ncaa/500/9.png", Color.FromArgb(140, 29, 64), Color.FromArgb(255, 198, 39), "ASU"),
            (AppTheme.CollegeBu, "Boston University", "ncaa/500/104.png", Color.FromArgb(204, 0, 0), Color.FromArgb(40, 40, 44), "BU"),
            (AppTheme.CollegeDuke, "Duke", "ncaa/500/150.png", Color.FromArgb(0, 48, 135), Color.FromArgb(0, 26, 87), "D"),
            (AppTheme.CollegeMit, "MIT", "ncaa/500/153.png", Color.FromArgb(117, 0, 20), Color.FromArgb(110, 118, 125), "MIT"),
            (AppTheme.CollegeNcState, "North Carolina State", "ncaa/500/152.png", Color.FromArgb(204, 0, 0), Color.FromArgb(34, 34, 34), "NCS"),
            (AppTheme.CollegeNau, "Northern Arizona University", "ncaa/500/2464.png", Color.FromArgb(0, 36, 84), Color.FromArgb(250, 192, 26), "NAU"),
            (AppTheme.CollegeOklahoma, "Oklahoma Sooners", "ncaa/500/201.png", Color.FromArgb(132, 22, 23), Color.FromArgb(90, 18, 20), "OU"),
            (AppTheme.CollegePurdue, "Purdue", "ncaa/500/2509.png", Color.FromArgb(184, 155, 94), Color.FromArgb(24, 24, 28), "P"),
            (AppTheme.CollegeTexasTech, "Texas Tech", "ncaa/500/2641.png", Color.FromArgb(204, 0, 0), Color.FromArgb(24, 24, 28), "TT"),
            (AppTheme.CollegeUcla, "UCLA", "ncaa/500/26.png", Color.FromArgb(39, 116, 174), Color.FromArgb(255, 209, 0), "UCLA"),
            (AppTheme.CollegeArizona, "University of Arizona", "ncaa/500/12.png", Color.FromArgb(204, 0, 51), Color.FromArgb(0, 51, 102), "UA"),
            (AppTheme.CollegeFlorida, "University of Florida", "ncaa/500/57.png", Color.FromArgb(0, 33, 165), Color.FromArgb(250, 70, 22), "UF"),
            (AppTheme.CollegeMiami, "University of Miami", "ncaa/500/2390.png", Color.FromArgb(244, 115, 33), Color.FromArgb(0, 80, 48), "UM"),
            (AppTheme.CollegeVermont, "University of Vermont", "ncaa/500/261.png", Color.FromArgb(0, 90, 50), Color.FromArgb(255, 209, 0), "UVM"),
            (AppTheme.CollegeWyoming, "University of Wyoming", "ncaa/500/2751.png", Color.FromArgb(73, 47, 36), Color.FromArgb(255, 196, 37), "UW")
        };

        /// <summary>
        /// Gets all 15 College themes ordered alphabetically.
        /// </summary>
        /// <returns>Sequence of <see cref="AppTheme"/> and display name pairs.</returns>
        public static IEnumerable<(AppTheme Theme, string Name)> GetCollegesAlphabetical() {
            foreach(var c in Colleges)
                yield return (c.Theme, c.Name);
        }

        /// <summary>
        /// Returns the Light or Dark <see cref="ThemePalette"/> for a pro or college team theme.
        /// </summary>
        /// <param name="theme">The requested <see cref="AppTheme"/>.</param>
        /// <param name="dark"><see langword="true"/> for Dark mode; <see langword="false"/> for Light mode.</param>
        /// <returns>The matching <see cref="ThemePalette"/>, or <see langword="null"/>.</returns>
        public static ThemePalette? TryGetPalette(AppTheme theme, bool dark) {
            if(theme == AppTheme.FloridaPanthers)
                return WorldFlagRenderer.BuildPalette("Florida Panthers", Color.FromArgb(200, 16, 46), Color.FromArgb(4, 30, 66), dark);

            if(theme == AppTheme.InterMiamiCf)
                return WorldFlagRenderer.BuildPalette("Inter Miami CF", Color.FromArgb(247, 181, 205), Color.FromArgb(35, 31, 32), dark);

            if(theme == AppTheme.MiamiHeat)
                return WorldFlagRenderer.BuildPalette("Miami Heat", Color.FromArgb(152, 0, 46), Color.FromArgb(249, 160, 27), dark);

            if(theme == AppTheme.MiamiMarlins)
                return WorldFlagRenderer.BuildPalette("Miami Marlins", Color.FromArgb(0, 163, 224), Color.FromArgb(239, 51, 64), dark);

            foreach(var c in Colleges)
                if(c.Theme == theme)
                    return WorldFlagRenderer.BuildPalette(c.Name, c.P1, c.P2, dark);

            return null;
        }

        /// <summary>
        /// Downloads, caches, and renders a crisp 28x28 official logo icon for pro and college teams.
        /// </summary>
        /// <param name="theme">The target <see cref="AppTheme"/>.</param>
        /// <param name="size">Square icon size in pixels (default 28).</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> team icon.</returns>
        public static Bitmap CreateIcon(AppTheme theme, int size = 28) {
            (string path, Color p1, Color p2, string mono) info = theme switch {
                AppTheme.FloridaPanthers => ("nhl/500/fla.png", Color.FromArgb(200, 16, 46), Color.FromArgb(4, 30, 66), "FLA"),
                AppTheme.InterMiamiCf => ("soccer/500/20232.png", Color.FromArgb(247, 181, 205), Color.FromArgb(35, 31, 32), "IM"),
                AppTheme.MiamiHeat => ("nba/500/mia.png", Color.FromArgb(152, 0, 46), Color.FromArgb(249, 160, 27), "MIA"),
                AppTheme.MiamiMarlins => ("mlb/500/mia.png", Color.FromArgb(0, 163, 224), Color.FromArgb(239, 51, 64), "MIA"),
                _ => ("", Color.Empty, Color.Empty, "")
            };

            if(info.path == "")
                foreach(var c in Colleges)
                    if(c.Theme == theme) {
                        info = (c.UrlPath, c.P1, c.P2, c.Mono);

                        break;
                    }

            if(info.path != "") {
                try {
                    string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "TeamLogoCache");
                    string file = Path.Combine(dir, $"{theme}.png");
                    byte[] bytes;

                    if(File.Exists(file))
                        bytes = File.ReadAllBytes(file);
                    else {
                        string host = string.Join(".", "a", "espncdn", "com") + "/i/teamlogos/";
                        bytes = LogoHttp.GetByteArrayAsync($"https://{host}{info.path}").GetAwaiter().GetResult();
                        Directory.CreateDirectory(dir);
                        File.WriteAllBytes(file, bytes);
                    }
                    using var ms = new MemoryStream(bytes);
                    using var raw = new Bitmap(ms);
                    var bmp = new Bitmap(size, size);
                    using var g = Graphics.FromImage(bmp);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(raw, 2, 2, size - 4, size - 4);
                    return bmp;
                }
                catch { }
            }

            var fb = new Bitmap(size, size);
            using var fg = Graphics.FromImage(fb);
            fg.SmoothingMode = SmoothingMode.AntiAlias;
            using var br = new SolidBrush(info.p1 == Color.Empty ? Color.SteelBlue : info.p1);
            fg.FillEllipse(br, 2, 2, size - 4, size - 4);
            using var fnt = new Font("Segoe UI", info.mono.Length > 2 ? 7.5f : 9f, FontStyle.Bold);
            var sz = fg.MeasureString(info.mono, fnt);
            fg.DrawString(info.mono, fnt, Brushes.White, (size - sz.Width) / 2f, (size - sz.Height) / 2f);
            return fb;
        }
    }
}
