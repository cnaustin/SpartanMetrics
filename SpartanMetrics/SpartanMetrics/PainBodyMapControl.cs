// ============================================================================
// File: PainBodyMapControl.cs
// Author: Christina Austin
// Date: December 24, 2026
// Description: Custom double-buffered WinForms UserControl rendering an
//              interactive anatomical body diagram for logging pain severity.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Interactive anatomical body diagram control allowing athletes to select regions and visualize pain severity.
    /// </summary>
    /// <summary>
    /// Represents PainBodyMapControl.
    /// </summary>
    public class PainBodyMapControl : UserControl {
        private readonly Dictionary<string, Rectangle> hotspotRegions = new();
        private readonly Dictionary<string, int> activeSeverityByRegion = new();

        /// <summary>
        /// Gets the currently selected anatomical region name.
        /// </summary>
        /// <summary>
        /// Provides SelectedRegion functionality.
        /// </summary>
        public string SelectedRegion { get; private set; } = "Left Achilles";

        /// <summary>
        /// Occurs when the user clicks an anatomical region hotspot on the diagram.
        /// </summary>
        public event Action<string>? RegionSelected;

        /// <summary>
        /// Initializes a new instance of the <see cref="PainBodyMapControl"/> class.
        /// </summary>
        public PainBodyMapControl() {
            DoubleBuffered = true;
            Size = new Size(240, 380);
            InitializeHotspots();
        }

        /// <summary>
        /// Updates the severity heatmap dots displayed on the body diagram from recent pain entries.
        /// </summary>
        /// <param name="recentEntries">Recent pain log entries used to color-code anatomical regions.</param>
        /// <summary>
        /// Provides SetActivePainEntries functionality.
        /// </summary>
        public void SetActivePainEntries(IEnumerable<PainLogEntry> recentEntries) {
            activeSeverityByRegion.Clear();

            if(recentEntries != null)
                foreach(var group in recentEntries.GroupBy(e => e.BodyRegion))
                    activeSeverityByRegion[group.Key] = group.Max(e => e.Severity);

            Invalidate();
        }

        /// <summary>
        /// Populates clickable bounding boxes for common endurance athlete injury hotspots.
        /// </summary>
        private void InitializeHotspots() {
            hotspotRegions["Lower Back"] = new Rectangle(95, 130, 50, 28);
            hotspotRegions["Left Hip"] = new Rectangle(78, 162, 34, 28);
            hotspotRegions["Right Hip"] = new Rectangle(128, 162, 34, 28);
            hotspotRegions["Left Quad / Hamstring"] = new Rectangle(80, 195, 32, 35);
            hotspotRegions["Right Quad / Hamstring"] = new Rectangle(128, 195, 32, 35);
            hotspotRegions["Left Knee"] = new Rectangle(82, 235, 30, 28);
            hotspotRegions["Right Knee"] = new Rectangle(128, 235, 30, 28);
            hotspotRegions["Left Shin / Calf"] = new Rectangle(82, 268, 30, 40);
            hotspotRegions["Right Shin / Calf"] = new Rectangle(128, 268, 30, 40);
            hotspotRegions["Left Achilles / Foot"] = new Rectangle(82, 314, 30, 32);
            hotspotRegions["Right Achilles / Foot"] = new Rectangle(128, 314, 30, 32);
        }

        /// <summary>
        /// Handles mouse clicks to select an anatomical hotspot and notify subscribers.
        /// </summary>
        /// <param name="e">Mouse event arguments containing click coordinates.</param>
        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);

            foreach(var kvp in hotspotRegions)
                if(kvp.Value.Contains(e.Location)) {
                    SelectedRegion = kvp.Key;
                    RegionSelected?.Invoke(SelectedRegion);
                    Invalidate();
                    break;
                }
        }

        /// <summary>
        /// Renders the stylized human silhouette and color-coded anatomical hotspot indicators.
        /// </summary>
        /// <param name="e">Paint event arguments providing the GDI+ graphics surface.</param>
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw stylized human silhouette outline
            using var silhouettePen = new Pen(Color.Gray, 2f);
            using var silhouetteBrush = new SolidBrush(Color.FromArgb(40, Color.SlateGray));

            // Head and torso
            e.Graphics.FillEllipse(silhouetteBrush, 102, 18, 36, 36);
            e.Graphics.DrawEllipse(silhouettePen, 102, 18, 36, 36);
            e.Graphics.FillRectangle(silhouetteBrush, 88, 60, 64, 100);
            e.Graphics.DrawRectangle(silhouettePen, 88, 60, 64, 100);

            // Left and right legs
            e.Graphics.FillRectangle(silhouetteBrush, 86, 162, 26, 185);
            e.Graphics.DrawRectangle(silhouettePen, 86, 162, 26, 185);
            e.Graphics.FillRectangle(silhouetteBrush, 128, 162, 26, 185);
            e.Graphics.DrawRectangle(silhouettePen, 128, 162, 26, 185);

            // Render interactive hotspots and severity heat indicators
            foreach(var kvp in hotspotRegions) {
                bool isSelected = string.Equals(kvp.Key, SelectedRegion, StringComparison.OrdinalIgnoreCase);
                activeSeverityByRegion.TryGetValue(kvp.Key, out int severity);

                Color fillColor = severity >= 7
                    ? Color.FromArgb(180, Color.Crimson)
                    : severity >= 4
                        ? Color.FromArgb(170, Color.DarkOrange)
                        : severity >= 1
                            ? Color.FromArgb(150, Color.Gold)
                            : Color.FromArgb(65, Color.SteelBlue);

                using var spotBrush = new SolidBrush(fillColor);
                using var borderPen = new Pen(isSelected ? Color.DodgerBlue : Color.DimGray, isSelected ? 2.5f : 1f);

                e.Graphics.FillEllipse(spotBrush, kvp.Value);
                e.Graphics.DrawEllipse(borderPen, kvp.Value);
            }
        }
    }
}

