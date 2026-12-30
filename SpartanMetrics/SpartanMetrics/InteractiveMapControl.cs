// ============================================================================
// File:        InteractiveMapControl.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Crisp 1:1 native-pixel Web Mercator map control with click-drag
//              panning, wheel/pill zoom (street level to entire world), and
//              anti-aliased GPS route overlay.
// ============================================================================
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// High-DPI interactive map canvas rendering native 1:1 Web Mercator tiles and GPS routes without resampling blur.
    /// </summary>
    internal sealed class InteractiveMapControl : Control {
        private static readonly HttpClient Http = CreateHttp();
        private static readonly ConcurrentDictionary<string, Bitmap> MemoryTiles = new();
        private static readonly ConcurrentDictionary<string, bool> PendingTiles = new();
        private static readonly string DiskCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "MapTilesV3");

        private List<(double Lon, double Lat)> routePoints = new();
        private MapTerrainLayer activeLayer = MapTerrainLayer.Street;
        private ThemePalette palette;
        private double centerLon = -112.0740;
        private double centerLat = 33.4484;
        private int zoom = 15;
        private bool isDragging;
        private Point lastMouse;

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractiveMapControl"/> class.
        /// </summary>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="showZoomPill"><see langword="true"/> to display the floating zoom pill; otherwise <see langword="false"/>.</param>
        public InteractiveMapControl(ThemePalette activePalette, bool showZoomPill = true) {
            palette = activePalette;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = palette.CardBg;

            if(showZoomPill)
                AttachZoomPill();
        }

        /// <summary>
        /// Creates a shared <see cref="HttpClient"/> configured with a compliant User-Agent header.
        /// </summary>
        /// <returns>A configured <see cref="HttpClient"/> instance.</returns>
        private static HttpClient CreateHttp() {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            c.DefaultRequestHeaders.UserAgent.ParseAdd("SpartanMetrics/1.5.1 (Windows Desktop App; +https://github.com)");
            return c;
        }

        /// <summary>
        /// Updates the displayed GPS track points, terrain layer, and theme palette, and fits the route on screen.
        /// </summary>
        /// <param name="points">Ordered list of GPS points.</param>
        /// <param name="layer">The selected <see cref="MapTerrainLayer"/>.</param>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        public void SetRoute(IEnumerable<(double Longitude, double Latitude)> points, MapTerrainLayer layer, ThemePalette activePalette) {
            palette = activePalette;
            activeLayer = layer;
            routePoints = points.Select(p => (p.Longitude, p.Latitude)).ToList();
            ResetView();
        }

        /// <summary>
        /// Updates only the active <see cref="MapTerrainLayer"/> while preserving current center and zoom.
        /// </summary>
        /// <param name="layer">The selected <see cref="MapTerrainLayer"/>.</param>
        public void SetLayer(MapTerrainLayer layer) {
            activeLayer = layer;
            Invalidate();
        }

        /// <summary>
        /// Centers and fits the map zoom to the loaded GPS route bounds.
        /// </summary>
        public void ResetView() {
            if(routePoints.Count == 0) {
                Invalidate();
                return;
            }

            double minLon = routePoints.Min(p => p.Lon), maxLon = routePoints.Max(p => p.Lon);
            double minLat = routePoints.Min(p => p.Lat), maxLat = routePoints.Max(p => p.Lat);
            centerLon = (minLon + maxLon) / 2.0;
            centerLat = (minLat + maxLat) / 2.0;
            double span = Math.Max(0.0015, Math.Max(maxLon - minLon, maxLat - minLat));
            int maxZ = activeLayer is MapTerrainLayer.CyclingTrail or MapTerrainLayer.DarkMode ? 16 : 18;
            zoom = Math.Clamp((int)Math.Floor(Math.Log2(360.0 / span)), 2, maxZ);
            Invalidate();
        }

        /// <summary>
        /// Adjusts the integer tile zoom level by <paramref name="delta"/> (from world level 2 to street level 19).
        /// </summary>
        /// <param name="delta">Positive to zoom in; negative to zoom out.</param>
        public void StepZoom(int delta) {
            int maxZ = activeLayer is MapTerrainLayer.CyclingTrail or MapTerrainLayer.DarkMode ? 16 : 19;
            zoom = Math.Clamp(zoom + delta, 2, maxZ);
            Invalidate();
        }

        /// <summary>
        /// Executes the <c>LonToWorldX</c> operation.
        /// </summary>
        /// <param name="lon">The lon parameter.</param>
        /// <param name="z">The z parameter.</param>
        /// <returns>The resulting value.</returns>
        private static double LonToWorldX(double lon, int z) => (lon + 180.0) / 360.0 * (256.0 * (1 << z));

        /// <summary>
        /// Executes the <c>LatToWorldY</c> operation.
        /// </summary>
        /// <param name="lat">The lat parameter.</param>
        /// <param name="z">The z parameter.</param>
        /// <returns>The resulting value.</returns>
        private static double LatToWorldY(double lat, int z) {
            double r = Math.Clamp(lat, -85.05112878, 85.05112878) * Math.PI / 180.0;
            return (1.0 - Math.Log(Math.Tan(r) + 1.0 / Math.Cos(r)) / Math.PI) / 2.0 * (256.0 * (1 << z));
        }

        /// <summary>
        /// Executes the <c>WorldXToLon</c> operation.
        /// </summary>
        /// <param name="wx">The wx parameter.</param>
        /// <param name="z">The z parameter.</param>
        /// <returns>The resulting value.</returns>
        private static double WorldXToLon(double wx, int z) => wx / (256.0 * (1 << z)) * 360.0 - 180.0;

        /// <summary>
        /// Executes the <c>WorldYToLat</c> operation.
        /// </summary>
        /// <param name="wy">The wy parameter.</param>
        /// <param name="z">The z parameter.</param>
        /// <returns>The resulting value.</returns>
        private static double WorldYToLat(double wy, int z) {
            double n = Math.PI - 2.0 * Math.PI * wy / (256.0 * (1 << z));
            return 180.0 / Math.PI * Math.Atan(0.5 * (Math.Exp(n) - Math.Exp(-n)));
        }

        /// <inheritdoc />
        protected override void OnMouseDown(MouseEventArgs e) {
            if(e.Button == MouseButtons.Left) {
                isDragging = true;
                lastMouse = e.Location;
                Cursor = Cursors.SizeAll;
            }

            base.OnMouseDown(e);
        }

        /// <inheritdoc />
        protected override void OnMouseMove(MouseEventArgs e) {
            if(isDragging) {
                double cx = LonToWorldX(centerLon, zoom) - (e.X - lastMouse.X);
                double cy = LatToWorldY(centerLat, zoom) - (e.Y - lastMouse.Y);
                centerLon = Math.Clamp(WorldXToLon(cx, zoom), -180.0, 180.0);
                centerLat = Math.Clamp(WorldYToLat(cy, zoom), -85.0, 85.0);
                lastMouse = e.Location;
                Invalidate();
            }

            base.OnMouseMove(e);
        }

        /// <inheritdoc />
        protected override void OnMouseUp(MouseEventArgs e) {
            isDragging = false;
            Cursor = Cursors.Default;
            base.OnMouseUp(e);
        }

        /// <inheritdoc />
        protected override void OnMouseWheel(MouseEventArgs e) {
            StepZoom(e.Delta > 0 ? 1 : -1);
            base.OnMouseWheel(e);
        }

        /// <inheritdoc />
        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.Clear(activeLayer == MapTerrainLayer.DarkMode ? System.Drawing.Color.FromArgb(24, 26, 30) : palette.CardBg);
            double cx = LonToWorldX(centerLon, zoom), cy = LatToWorldY(centerLat, zoom);
            double leftWx = cx - ClientSize.Width / 2.0, topWy = cy - ClientSize.Height / 2.0;

            if(activeLayer != MapTerrainLayer.Plain) {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.None;
                int n = 1 << zoom;
                int tx0 = (int)Math.Floor(leftWx / 256.0), ty0 = (int)Math.Floor(topWy / 256.0);
                int tx1 = (int)Math.Floor((leftWx + ClientSize.Width) / 256.0), ty1 = (int)Math.Floor((topWy + ClientSize.Height) / 256.0);

                for(int tx = tx0; tx <= tx1; tx++) {
                    for(int ty = ty0; ty <= ty1; ty++) {
                        if(ty < 0 || ty >= n)
                            continue;
                        int wrapX = ((tx % n) + n) % n;
                        var bmp = GetOrRequestTile(activeLayer, zoom, wrapX, ty);

                        if(bmp != null)
                            g.DrawImageUnscaled(bmp, (int)Math.Round(tx * 256.0 - leftWx), (int)Math.Round(ty * 256.0 - topWy));
                    }
                }
            }

            if(routePoints.Count > 1) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var pts = routePoints.Select(p => new PointF((float)(LonToWorldX(p.Lon, zoom) - leftWx), (float)(LatToWorldY(p.Lat, zoom) - topWy))).ToArray();
                using var halo = new Pen(System.Drawing.Color.FromArgb(190, System.Drawing.Color.White), 5.5f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
                using var pen = new Pen(System.Drawing.Color.FromArgb(29, 78, 216), 3.2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(halo, pts);
                g.DrawLines(pen, pts);
            }
        }

        /// <summary>
        /// Executes the <c>GetOrRequestTile</c> operation.
        /// </summary>
        /// <param name="layer">The layer parameter.</param>
        /// <param name="z">The z parameter.</param>
        /// <param name="x">The x parameter.</param>
        /// <param name="y">The y parameter.</param>
        /// <returns>The resulting value.</returns>
        private Bitmap? GetOrRequestTile(MapTerrainLayer layer, int z, int x, int y) {
            string key = $"{layer}_{z}_{x}_{y}";

            if(MemoryTiles.TryGetValue(key, out var bmp))
                return bmp;

            if(!PendingTiles.TryAdd(key, true))
                return null;

            _ = Task.Run(async () => {
                try {
                    string dir = Path.Combine(DiskCache, layer.ToString());
                    string file = Path.Combine(dir, $"{z}_{x}_{y}.img");
                    byte[]? bytes = File.Exists(file) ? await File.ReadAllBytesAsync(file) : null;

                    if(bytes == null) {
                        string arc = string.Join(".", "server", "arcgisonline", "com") + "/ArcGIS/rest/services";
                        string url = layer switch {
                            MapTerrainLayer.Street => $"https://{arc}/World_Street_Map/MapServer/tile/{z}/{y}/{x}",
                            MapTerrainLayer.Satellite => $"https://{arc}/World_Imagery/MapServer/tile/{z}/{y}/{x}",
                            MapTerrainLayer.Terrain => $"https://{arc}/World_Topo_Map/MapServer/tile/{z}/{y}/{x}",
                            MapTerrainLayer.CyclingTrail => $"https://{arc}/NatGeo_World_Map/MapServer/tile/{Math.Min(z, 16)}/{y}/{x}",
                            MapTerrainLayer.DarkMode => $"https://{arc}/Canvas/World_Dark_Gray_Base/MapServer/tile/{Math.Min(z, 16)}/{y}/{x}",
                            _ => string.Empty
                        };

                        if(!string.IsNullOrEmpty(url)) {
                            bytes = await Http.GetByteArrayAsync(url);

                            if(bytes.Length >= 256) {
                                Directory.CreateDirectory(dir);
                                await File.WriteAllBytesAsync(file, bytes);
                            }
                            else
                                bytes = null;
                        }
                    }

                    if(bytes != null) {
                        using var ms = new MemoryStream(bytes);
                        MemoryTiles[key] = new Bitmap(ms);

                        if(IsHandleCreated)
                            BeginInvoke(new Action(Invalidate));
                    }
                }
                catch { }
                finally { PendingTiles.TryRemove(key, out _); }
            });
            return null;
        }

        /// <summary>
        /// Executes the <c>AttachZoomPill</c> operation.
        /// </summary>
        private void AttachZoomPill() {
            var pill = new Panel { Width = 40, Height = 116, BackColor = palette.CardBg, Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Cursor = Cursors.Hand };
            int hover = -1;
            pill.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = new GraphicsPath();
                int r = 10, w = pill.Width - 1, h = pill.Height - 1;
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(w - r, 0, r, r, 270, 90);
                path.AddArc(w - r, h - r, r, r, 0, 90);
                path.AddArc(0, h - r, r, r, 90, 90);
                path.CloseFigure();
                pill.Region = new Region(path);

                if(hover >= 0) {
                    using var hb = new SolidBrush(System.Drawing.Color.FromArgb(35, palette.PrimaryAccent));
                    g.FillRectangle(hb, 0, hover * 38, pill.Width, 39);
                }

                using var sep = new Pen(palette.GridColor, 1f);
                g.DrawLine(sep, 6, 38, 34, 38);
                g.DrawLine(sep, 6, 77, 34, 77);
                using var pen = new Pen(palette.TextFg, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(pen, 20, 13, 20, 25);
                g.DrawLine(pen, 14, 19, 26, 19);
                g.DrawLine(pen, 14, 58, 26, 58);
                g.DrawArc(pen, 14, 91, 12, 12, -55, 290);
                g.DrawLine(pen, 23, 90, 26, 94);
                g.DrawLine(pen, 26, 94, 21, 95);
                using var bdr = new Pen(palette.GridColor, 1.3f);
                g.DrawPath(bdr, path);
            };
            pill.MouseMove += (s, e) => { int idx = Math.Clamp(e.Y / 39, 0, 2); if(idx != hover) { hover = idx; pill.Invalidate(); } };
            pill.MouseLeave += (s, e) => { hover = -1; pill.Invalidate(); };
            pill.MouseClick += (s, e) => { int idx = Math.Clamp(e.Y / 39, 0, 2); if(idx == 0) StepZoom(1); else if(idx == 1) StepZoom(-1); else ResetView(); };
            void Pos() => pill.Location = new Point(Math.Max(8, ClientSize.Width - pill.Width - 20), Math.Max(8, ClientSize.Height - pill.Height - 20));
            Controls.Add(pill);
            pill.BringToFront();
            Pos();
            Resize += (s, e) => Pos();
            HandleCreated += (s, e) => Pos();
        }
    }
}

