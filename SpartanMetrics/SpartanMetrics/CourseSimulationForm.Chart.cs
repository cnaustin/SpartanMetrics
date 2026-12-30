// =============================================================================
// File: CourseSimulationForm.Chart.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class handling GDI+ elevation profile rendering,
//              checkpoint callouts, and hover crosshair readouts.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Elevation profile chart rendering partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Renders the elevation area curve, checkpoint callouts, and hover crosshair.
        /// </summary>
        /// <param name="sender">The PictureBox surface raising the paint event.</param>
        /// <param name="e">Paint event arguments providing the GDI+ graphics context.</param>
        private void PicCourseProfile_Paint(object? sender, PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = picCourseProfile.ClientRectangle;

            if(currentCourse == null || currentCourse.TrackPoints.Count < 2 || rect.Width < 120 || rect.Height < 80) {
                using Brush b = new SolidBrush(Color.FromArgb(140, 155, 180));
                g.DrawString("Load any .GPX file to render its elevation profile, gradient zones, and aid-station markers.",
                    Font, b, new PointF(24, rect.Height / 2f - 10));
                return;
            }

            Rectangle plot = new Rectangle(58, 26, rect.Width - 82, rect.Height - 58);
            double maxDist = Math.Max(0.1, currentCourse.TotalDistanceKm);
            double minEle = currentCourse.HasElevationData ? currentCourse.MinElevationMeters : 0.0;
            double maxEle = currentCourse.HasElevationData ? Math.Max(minEle + 20.0, currentCourse.MaxElevationMeters) : 100.0;
            double eleSpan = maxEle - minEle;

            DrawChartGrid(g, plot, maxDist, minEle, eleSpan);
            DrawElevationPolygon(g, plot, maxDist, minEle, eleSpan);
            DrawMajorCheckpointMarkers(g, plot, maxDist);
            DrawHoverCrosshair(g, plot, maxDist, minEle, eleSpan);
        }

        /// <summary>
        /// Draws horizontal altitude and vertical distance reference grid lines.
        /// </summary>
        /// <param name="g">Active GDI+ graphics context.</param>
        /// <param name="plot">Inner chart bounding rectangle.</param>
        /// <param name="maxDist">Total course distance in kilometers.</param>
        /// <param name="minEle">Minimum course elevation in meters.</param>
        /// <param name="eleSpan">Elevation range in meters.</param>
        private void DrawChartGrid(Graphics g, Rectangle plot, double maxDist, double minEle, double eleSpan) {
            using Pen gridPen = new Pen(Color.FromArgb(60, themeForeColor), 1f);
            using Brush axisBrush = new SolidBrush(themeForeColor);
            using Font smallFont = new Font("Segoe UI", 8.0f);

            for(int i = 0; i <= 4; i++) {
                float y = plot.Bottom - (plot.Height * i / 4f);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                double eleVal = (minEle + eleSpan * i / 4.0) * (useImperialUnits ? 3.28084 : 1.0);
                g.DrawString($"{eleVal:F0}{(useImperialUnits ? "ft" : "m")}", smallFont, axisBrush, 6, y - 7);
            }

            for(int i = 0; i <= 6; i++) {
                float x = plot.Left + (plot.Width * i / 6f);
                g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                double distVal = (maxDist * i / 6.0) * (useImperialUnits ? 0.621371 : 1.0);
                g.DrawString($"{distVal:F1}{(useImperialUnits ? "mi" : "km")}", smallFont, axisBrush, x - 16, plot.Bottom + 6);
            }
        }

        /// <summary>
        /// Renders the shaded elevation area polygon and top contour line.
        /// </summary>
        /// <param name="g">Active GDI+ graphics context.</param>
        /// <param name="plot">Inner chart bounding rectangle.</param>
        /// <param name="maxDist">Total course distance in kilometers.</param>
        /// <param name="minEle">Minimum course elevation in meters.</param>
        /// <param name="eleSpan">Elevation range in meters.</param>
        private void DrawElevationPolygon(Graphics g, Rectangle plot, double maxDist, double minEle, double eleSpan) {
            List<PointF> poly = new List<PointF>(currentCourse!.TrackPoints.Count + 2) { new PointF(plot.Left, plot.Bottom) };

            foreach(CourseTrackPoint tp in currentCourse.TrackPoints) {
                float x = plot.Left + (float)((tp.CumulativeDistanceKm / maxDist) * plot.Width);
                double ele = currentCourse.HasElevationData ? tp.SmoothedElevationMeters : 50.0;
                float y = plot.Bottom - (float)(((ele - minEle) / eleSpan) * plot.Height);
                poly.Add(new PointF(x, y));
            }

            poly.Add(new PointF(plot.Right, plot.Bottom));

            using(LinearGradientBrush fill = new LinearGradientBrush(plot, Color.FromArgb(110, 46, 156, 235), Color.FromArgb(18, 46, 156, 235), LinearGradientMode.Vertical))
                g.FillPolygon(fill, poly.ToArray());

            using Pen linePen = new Pen(Color.FromArgb(88, 185, 255), 2f);
            g.DrawLines(linePen, poly.Skip(1).Take(poly.Count - 2).ToArray());
        }

        /// <summary>
        /// Draws vertical dashed callouts for major crew, medical, and finish checkpoints.
        /// </summary>
        /// <param name="g">Active GDI+ graphics context.</param>
        /// <param name="plot">Inner chart bounding rectangle.</param>
        /// <param name="maxDist">Total course distance in kilometers.</param>
        private void DrawMajorCheckpointMarkers(Graphics g, Rectangle plot, double maxDist) {
            bool isLight = themeSurfaceBg.GetBrightness() > 0.5f;
            Color lineCol = isLight ? Color.FromArgb(150, 180, 95, 10) : Color.FromArgb(150, 245, 195, 95);
            Color pillBg = isLight ? Color.FromArgb(235, 30, 41, 59) : Color.FromArgb(235, 245, 195, 95);
            Color pillFg = isLight ? Color.White : Color.FromArgb(20, 24, 32);

            using Pen cpPen = new Pen(lineCol, 1.2f) { DashStyle = DashStyle.Dash };
            using Brush bgBrush = new SolidBrush(pillBg);
            using Brush fgBrush = new SolidBrush(pillFg);
            using Font cpFont = new Font("Segoe UI", 7.8f, FontStyle.Bold);

            int tier = 0;

            foreach(CourseCheckpoint cp in currentCourse!.Checkpoints) {
                if(cp.Category != CourseCheckpointCategory.MajorAidOrCrew && cp.Category != CourseCheckpointCategory.Finish)
                    continue;
                float x = plot.Left + (float)((cp.DistanceKm / maxDist) * plot.Width);
                float labelY = plot.Top + 3 + (tier % 3) * 18f;
                tier++;
                g.DrawLine(cpPen, x, plot.Top, x, plot.Bottom);
                SizeF sz = g.MeasureString(cp.Name, cpFont);
                float lx = Math.Min(plot.Right - sz.Width - 6, x + 4);
                g.FillRectangle(bgBrush, lx - 2, labelY, sz.Width + 4, sz.Height);
                g.DrawString(cp.Name, cpFont, fgBrush, lx, labelY);
            }
        }

        /// <summary>
        /// Draws the vertical crosshair and live distance/elevation/grade readout under the cursor.
        /// </summary>
        /// <param name="g">Active GDI+ graphics context.</param>
        /// <param name="plot">Inner chart bounding rectangle.</param>
        /// <param name="maxDist">Total course distance in kilometers.</param>
        /// <param name="minEle">Minimum course elevation in meters.</param>
        /// <param name="eleSpan">Elevation range in meters.</param>
        private void DrawHoverCrosshair(Graphics g, Rectangle plot, double maxDist, double minEle, double eleSpan) {
            if(hoveredTrackIndex < 0 || hoveredTrackIndex >= currentCourse!.TrackPoints.Count)
                return;

            CourseTrackPoint hp = currentCourse.TrackPoints[hoveredTrackIndex];
            float hx = plot.Left + (float)((hp.CumulativeDistanceKm / maxDist) * plot.Width);
            double hEle = currentCourse.HasElevationData ? hp.SmoothedElevationMeters : 0.0;
            float hy = plot.Bottom - (float)(((hEle - minEle) / eleSpan) * plot.Height);

            using Pen crossPen = new Pen(Color.FromArgb(220, 255, 255, 255), 1f);
            g.DrawLine(crossPen, hx, plot.Top, hx, plot.Bottom);
            g.FillEllipse(Brushes.OrangeRed, hx - 4, hy - 4, 8, 8);

            double dDisp = hp.CumulativeDistanceKm * (useImperialUnits ? 0.621371 : 1.0);
            double eDisp = hEle * (useImperialUnits ? 3.28084 : 1.0);
            string tip = $"{dDisp:F2} {(useImperialUnits ? "mi" : "km")}  |  {eDisp:F0} {(useImperialUnits ? "ft" : "m")}  |  Grade: {hp.Gradient * 100.0:+0.0;-0.0;0.0}%";
            using Brush tipBrush = new SolidBrush(themeForeColor);
            g.DrawString(tip, Font, tipBrush, plot.Left + 8, 5);
        }

        /// <summary>
        /// Updates the hovered trackpoint index as the pointer moves across the elevation profile.
        /// </summary>
        /// <param name="sender">The PictureBox surface raising the mouse move event.</param>
        /// <param name="e">Mouse event arguments containing pointer coordinates.</param>
        private void PicCourseProfile_MouseMove(object? sender, MouseEventArgs e) {
            if(currentCourse == null || currentCourse.TrackPoints.Count < 2)
                return;

            int plotWidth = picCourseProfile.Width - 82;

            if(plotWidth <= 10)
                return;

            double targetKm = Math.Clamp((double)(e.X - 58) / plotWidth, 0.0, 1.0) * currentCourse.TotalDistanceKm;
            int idx = currentCourse.TrackPoints.FindIndex(p => p.CumulativeDistanceKm >= targetKm);
            hoveredTrackIndex = idx < 0 ? currentCourse.TrackPoints.Count - 1 : idx;
            picCourseProfile.Invalidate();
        }
    }
}

