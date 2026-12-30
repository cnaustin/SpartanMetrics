// ============================================================================
// File:        SportProgressBar.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/30/2026
// Description: Custom GDI+ rounded progress bar in sport accent colors.
// ============================================================================
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Renders an anti-aliased rounded progress bar using GDI+ in sport accent colors.
    /// </summary>
    internal sealed class SportProgressBar : Control {
        private int currentValue, maxValue = 100;
        private Color fillColor = Color.FromArgb(22, 163, 74), trackColor = Color.FromArgb(226, 232, 240), borderColor = Color.FromArgb(203, 213, 225);

        /// <summary>
        /// Initializes a new instance of <see cref="SportProgressBar"/>.
        /// </summary>
        public SportProgressBar() {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(185, 20);
        }

        /// <summary>
        /// Gets or sets the current progress value.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value {
            get => currentValue;
            set {
                currentValue = Math.Clamp(value, 0, maxValue);
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the maximum progress value.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Maximum {
            get => maxValue;
            set {
                maxValue = Math.Max(1, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the sport accent fill color.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FillColor {
            get => fillColor;
            set {
                fillColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the track background color.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TrackColor {
            get => trackColor;
            set {
                trackColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the outer border color.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor {
            get => borderColor;
            set {
                borderColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Paints the rounded track, gradient sport fill, and border.
        /// </summary>
        /// <param name="e">Paint event arguments.</param>
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF b = new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath track = RoundRect(b, 9f);
            using(SolidBrush tb = new(trackColor))
                g.FillPath(tb, track);
            float ratio = (float)currentValue / maxValue;

            if(ratio > 0f) {
                RectangleF f = new(b.X, b.Y, Math.Min(b.Width, Math.Max(12f, b.Width * ratio)), b.Height);
                g.SetClip(track);
                using LinearGradientBrush fb = new(f, ControlPaint.Light(fillColor, 0.14f), fillColor, LinearGradientMode.Vertical);
                using GraphicsPath fp = RoundRect(f, 9f);
                g.FillPath(fb, fp);
                g.ResetClip();
            }

            using Pen bp = new(borderColor, 1f);
            g.DrawPath(bp, track);
        }

        /// <summary>
        /// Creates a closed rounded rectangle path.
        /// </summary>
        private static GraphicsPath RoundRect(RectangleF r, float rad) {
            float d = rad * 2f;
            GraphicsPath p = new();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
