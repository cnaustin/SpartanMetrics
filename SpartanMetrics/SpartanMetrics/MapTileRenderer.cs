// ============================================================================
// File:        MapTileRenderer.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Fetches, caches, and stitches native high-resolution Web Mercator
//              map tiles (Street Map, Satellite, Topo / Terrain, Trail & Cycling,
//              Dark Mode) and attaches a floating zoom pill to ScottPlot maps.
// ============================================================================
using ScottPlot;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Supported background map terrain layers for the GPS Route plot.
    /// </summary>
    internal enum MapTerrainLayer {
        Plain,
        Street,
        Satellite,
        Terrain,
        CyclingTrail,
        DarkMode
    }

    /// <summary>
    /// Downloads, caches, and stitches crisp Web Mercator map tiles for <see cref="ScottPlot.WinForms.FormsPlot"/>.
    /// </summary>
    internal static class MapTileRenderer {
        private const double OriginShift = 20037508.342789244;
        private static readonly HttpClient Http = CreateClient();
        private static readonly string CacheRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "MapTilesV6");

        /// <summary>
        /// Creates a shared <see cref="HttpClient"/> configured with a compliant User-Agent header.
        /// </summary>
        /// <returns>A configured <see cref="HttpClient"/> instance.</returns>
        private static HttpClient CreateClient() {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SpartanMetrics/1.5.1 (Windows Desktop App; +https://github.com)");
            return client;
        }

        /// <summary>
        /// Projects WGS84 longitude and latitude degrees to Web Mercator (EPSG:3857) meters.
        /// </summary>
        /// <param name="lon">Longitude in decimal degrees.</param>
        /// <param name="lat">Latitude in decimal degrees.</param>
        /// <returns>A tuple containing Web Mercator <c>X</c> and <c>Y</c> coordinates in meters.</returns>
        public static (double X, double Y) LonLatToMercator(double lon, double lat) {
            double clampedLat = Math.Clamp(lat, -85.05112878, 85.05112878);
            double x = lon * OriginShift / 180.0;
            double y = Math.Log(Math.Tan((90.0 + clampedLat) * Math.PI / 360.0)) * OriginShift / Math.PI;
            return (x, y);
        }

        /// <summary>
        /// Builds the XYZ tile URL for the specified terrain layer and tile indices.
        /// </summary>
        /// <param name="layer">The selected <see cref="MapTerrainLayer"/>.</param>
        /// <param name="z">Zoom level.</param>
        /// <param name="x">Tile X index.</param>
        /// <param name="y">Tile Y index.</param>
        /// <returns>The tile download URI.</returns>
        private static string GetTileUrl(MapTerrainLayer layer, int z, int x, int y) {
            char s3 = (char)('a' + ((x + y) % 3));
            string arc = string.Join(".", "server", "arcgisonline", "com") + "/ArcGIS/rest/services";
            string osm = string.Join(".", "tile", "openstreetmap", "org");
            string topo = string.Join(".", "tile", "opentopomap", "org");
            string cyc = string.Join(".", "tile-cyclosm", "openstreetmap", "fr") + "/cyclosm";
            return layer switch {
                MapTerrainLayer.Street => $"https://{s3}.{osm}/{Math.Min(z, 19)}/{x}/{y}.png",
                MapTerrainLayer.Satellite => $"https://{arc}/World_Imagery/MapServer/tile/{Math.Min(z, 18)}/{y}/{x}",
                MapTerrainLayer.Terrain => $"https://{s3}.{topo}/{Math.Min(z, 17)}/{x}/{y}.png",
                MapTerrainLayer.CyclingTrail => $"https://{s3}.{cyc}/{Math.Min(z, 18)}/{x}/{y}.png",
                MapTerrainLayer.DarkMode => $"https://{s3}.{osm}/{Math.Min(z, 19)}/{x}/{y}.png",
                _ => string.Empty
            };
        }

        /// <summary>
        /// Downloads or loads from local disk cache the raw image bytes for a single map tile.
        /// </summary>
        /// <param name="layer">The selected <see cref="MapTerrainLayer"/>.</param>
        /// <param name="z">Zoom level.</param>
        /// <param name="x">Tile X index.</param>
        /// <param name="y">Tile Y index.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Raw image bytes, or <see langword="null"/> if unavailable.</returns>
        private static async Task<byte[]?> FetchTileBytesAsync(MapTerrainLayer layer, int z, int x, int y, CancellationToken token) {
            string dir = Path.Combine(CacheRoot, layer.ToString()), file = Path.Combine(dir, $"{z}_{x}_{y}.img");
            try {
                if(File.Exists(file))
                    return await File.ReadAllBytesAsync(file, token);

                string url = GetTileUrl(layer, z, x, y);

                if(string.IsNullOrEmpty(url))
                    return null;

                byte[] bytes = await Http.GetByteArrayAsync(url, token);

                if(bytes.Length < 256)
                    return null;

                Directory.CreateDirectory(dir);
                await File.WriteAllBytesAsync(file, bytes, token);
                return bytes;
            }
            catch { return null; }
        }

        /// <summary>
        /// Fetches in parallel and stitches high-DPI map tiles covering the given WGS84 bounds.
        /// </summary>
        /// <param name="plot">The target ScottPlot <see cref="Plot"/>.</param>
        /// <param name="layer">The selected <see cref="MapTerrainLayer"/>.</param>
        /// <param name="minLon">Minimum route longitude.</param>
        /// <param name="maxLon">Maximum route longitude.</param>
        /// <param name="minLat">Minimum route latitude.</param>
        /// <param name="maxLat">Maximum route latitude.</param>
        /// <param name="token">Cancellation token.</param>
        /// <param name="zoomOffset">Optional zoom level delta relative to automatic route bounds.</param>
        /// <returns><see langword="true"/> if map tiles were rendered; otherwise <see langword="false"/>.</returns>
        public static async Task<bool> ApplyTileBackgroundAsync(Plot plot, MapTerrainLayer layer, double minLon, double maxLon, double minLat, double maxLat, CancellationToken token, int zoomOffset = 0) {
            if(layer == MapTerrainLayer.Plain)
                return false;

            var lim = plot.Axes.GetLimits();
            double viewSpanM = lim.Right > lim.Left ? (lim.Right - lim.Left) : (LonLatToMercator(maxLon, maxLat).X - LonLatToMercator(minLon, minLat).X) * 2.2;
            double pxW = Math.Max(plot.LastRender.DataRect.Width * (Graphics.FromHwnd(IntPtr.Zero).DpiX / 96.0), 1600.0);
            bool isRetina = false;
            int maxZ = layer == MapTerrainLayer.Terrain ? 17 : (layer == MapTerrainLayer.CyclingTrail ? 19 : 18);
            int zoom = Math.Clamp((int)Math.Round(Math.Log2((2.0 * OriginShift * pxW) / (256.0 * Math.Max(60.0, viewSpanM)))) + zoomOffset, 2, maxZ);
            int n = 1 << zoom;
            double res = (2.0 * OriginShift) / (256.0 * n);
            double reqLeft = lim.Right > lim.Left ? lim.Left : LonLatToMercator(minLon, minLat).X - viewSpanM * 0.5;
            double reqRight = lim.Right > lim.Left ? lim.Right : LonLatToMercator(maxLon, maxLat).X + viewSpanM * 0.5;
            double reqBottom = lim.Top > lim.Bottom ? lim.Bottom : LonLatToMercator(minLon, minLat).Y - viewSpanM * 0.25;
            double reqTop = lim.Top > lim.Bottom ? lim.Top : LonLatToMercator(maxLon, maxLat).Y + viewSpanM * 0.25;
            int xMin = Math.Clamp((int)Math.Floor((reqLeft + OriginShift) / (256.0 * res)), 0, n - 1), xMax = Math.Clamp((int)Math.Floor((reqRight + OriginShift) / (256.0 * res)), 0, n - 1);
            int yMin = Math.Clamp((int)Math.Floor((OriginShift - reqTop) / (256.0 * res)), 0, n - 1), yMax = Math.Clamp((int)Math.Floor((OriginShift - reqBottom) / (256.0 * res)), 0, n - 1);
            int cols = xMax - xMin + 1, rows = yMax - yMin + 1;

            if(cols * rows > 256)
                return false;

            var tasks = new System.Collections.Generic.List<Task<(int tx, int ty, byte[]? data)>>(cols * rows);

            for(int tx = xMin; tx <= xMax; tx++)
                for(int ty = yMin; ty <= yMax; ty++) {
                    int cx = tx, cy = ty;

                    tasks.Add(Task.Run(async () => (cx, cy, await FetchTileBytesAsync(layer, zoom, cx, cy, token)), token));
                }

            var results = await Task.WhenAll(tasks);

            if(token.IsCancellationRequested)
                return false;

            int tilePx = isRetina ? 512 : 256;
            using var stitched = new Bitmap(cols * tilePx, rows * tilePx, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using(var g = Graphics.FromImage(stitched)) {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.Clear(layer == MapTerrainLayer.DarkMode ? System.Drawing.Color.FromArgb(24, 26, 30) : System.Drawing.Color.FromArgb(238, 240, 243));
                int loaded = 0;

                foreach(var (tx, ty, data) in results) {
                    if(data == null)
                        continue;
                    using var ms = new MemoryStream(data);
                    using var tile = new Bitmap(ms);
                    if(layer == MapTerrainLayer.DarkMode) {
                        using var ia = new System.Drawing.Imaging.ImageAttributes();
                        ia.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(new float[][] { new[] { -0.82f, 0f, 0f, 0f, 0f }, new[] { 0f, -0.80f, 0f, 0f, 0f }, new[] { 0f, 0f, -0.74f, 0f, 0f }, new[] { 0f, 0f, 0f, 1f, 0f }, new[] { 0.90f, 0.91f, 0.94f, 0f, 1f } }));
                        g.DrawImage(tile, new Rectangle((tx - xMin) * tilePx, (ty - yMin) * tilePx, tilePx, tilePx), 0, 0, tile.Width, tile.Height, GraphicsUnit.Pixel, ia);
                    }

                    g.DrawImage(tile, (tx - xMin) * tilePx, (ty - yMin) * tilePx, tilePx, tilePx);
                    loaded++;
                }

                if(loaded == 0)
                    return false;
            }
            int targetW = Math.Clamp((int)Math.Round((lim.Right > lim.Left ? (lim.Right - lim.Left) : viewSpanM) / res), 400, 3200);
            int targetH = Math.Clamp((int)Math.Round(targetW * (rows / (double)Math.Max(1, cols))), 200, 2000);
            using var finalBmp = new Bitmap(targetW, targetH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using(var fg = Graphics.FromImage(finalBmp)) {
                fg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                fg.SmoothingMode = SmoothingMode.HighQuality;
                fg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                fg.DrawImage(stitched, new Rectangle(0, 0, targetW, targetH), new Rectangle(0, 0, stitched.Width, stitched.Height), GraphicsUnit.Pixel);
            }
            using var pngStream = new MemoryStream();
            finalBmp.Save(pngStream, System.Drawing.Imaging.ImageFormat.Png);
            var imgPlot = plot.Add.ImageRect(new ScottPlot.Image(pngStream.ToArray()), new CoordinateRect(-OriginShift + xMin * 256.0 * res, -OriginShift + (xMax + 1) * 256.0 * res, OriginShift - (yMax + 1) * 256.0 * res, OriginShift - yMin * 256.0 * res));
            imgPlot.AntiAlias = true;
            plot.MoveToBack(imgPlot);
            plot.DataBackground.Color = ScottPlot.Colors.Transparent;
            plot.Grid.IsVisible = false;
            return true;
        }

        /// <summary>
        /// Creates a modern floating vertical zoom pill (+ / - / Reset) overlaid in the bottom-right corner of a map plot.
        /// </summary>
        /// <param name="host">The <see cref="ScottPlot.WinForms.FormsPlot"/> container.</param>
        /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="onZoomIn">Callback invoked when + is clicked.</param>
        /// <param name="onZoomOut">Callback invoked when - is clicked.</param>
        /// <param name="onReset">Callback invoked when Reset is clicked.</param>
        public static void AttachFloatingZoomPill(ScottPlot.WinForms.FormsPlot host, ThemePalette palette, Action onZoomIn, Action onZoomOut, Action onReset) {
            var wrap = new Panel { Width = 44, Height = 122, BackColor = System.Drawing.Color.Transparent, Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Cursor = Cursors.Hand };
            int hoverIdx = -1;
            wrap.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                GraphicsPath RoundRect(RectangleF r, float rad) {
                    var p = new GraphicsPath();
                    float d = rad * 2f;
                    p.AddArc(r.X, r.Y, d, d, 180, 90);
                    p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    p.CloseFigure();
                    return p;
                }
                using var shPath = RoundRect(new RectangleF(3, 4, 38, 114), 10f);
                using var shBrush = new SolidBrush(System.Drawing.Color.FromArgb(45, 0, 0, 0));
                g.FillPath(shBrush, shPath);

                using var path = RoundRect(new RectangleF(1, 1, 38, 114), 10f);
                using var bg = new SolidBrush(palette.CardBg);
                g.FillPath(bg, path);
                g.SetClip(path);

                if(hoverIdx >= 0) {
                    using var hb = new SolidBrush(System.Drawing.Color.FromArgb(35, palette.PrimaryAccent));
                    g.FillRectangle(hb, 1, 1 + hoverIdx * 38, 38, 38);
                }

                using var sep = new Pen(palette.GridColor, 1f);
                g.DrawLine(sep, 7, 39, 33, 39);
                g.DrawLine(sep, 7, 77, 33, 77);
                using var pen = new Pen(palette.TextFg, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(pen, 20, 14, 20, 26);
                g.DrawLine(pen, 14, 20, 26, 20);
                g.DrawLine(pen, 14, 58, 26, 58);
                g.DrawArc(pen, 14, 90, 12, 12, -55, 290);
                g.DrawLine(pen, 23, 89, 26, 93);
                g.DrawLine(pen, 26, 93, 21, 94);
                g.ResetClip();
                using var bdr = new Pen(palette.GridColor, 1.2f);
                g.DrawPath(bdr, path);
            };
            wrap.MouseMove += (s, e) => { int idx = Math.Clamp((e.Y - 1) / 38, 0, 2); if(idx != hoverIdx) { hoverIdx = idx; wrap.Invalidate(); } };
            wrap.MouseLeave += (s, e) => { hoverIdx = -1; wrap.Invalidate(); };
            wrap.MouseClick += (s, e) => { int idx = Math.Clamp((e.Y - 1) / 38, 0, 2); if(idx == 0) onZoomIn(); else if(idx == 1) onZoomOut(); else onReset(); };
            void PositionPill() => wrap.Location = new Point(Math.Max(8, host.ClientSize.Width - wrap.Width - 22), Math.Max(8, host.ClientSize.Height - wrap.Height - 22));
            host.Controls.Add(wrap);
            wrap.BringToFront();
            PositionPill();
            host.Resize += (s, e) => PositionPill();
            host.HandleCreated += (s, e) => PositionPill();
        }
    }
}

