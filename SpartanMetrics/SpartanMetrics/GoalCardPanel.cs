// ============================================================================
// File:        GoalCardPanel.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/30/2026
// Description: Custom GDI+ dashboard card with continuous wrapped rounded
//              border, gradient header banner, and right-aligned status pill.
// ============================================================================
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Renders a modern dashboard card with a wrapped rounded border and gradient header.
    /// </summary>
    internal sealed class GoalCardPanel : Panel {
        private Color cardFill = Color.White, borderColor = Color.FromArgb(148, 163, 184);
        private Color headerStart = Color.FromArgb(16, 185, 129), headerEnd = Color.FromArgb(13, 148, 136);
        private string cardTitle = string.Empty, badgeText = string.Empty;

        /// <summary>
        /// Initializes a new instance of <see cref="GoalCardPanel"/>.
        /// </summary>
        public GoalCardPanel() {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        /// <summary>
        /// Gets or sets the card interior background fill color.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CardFill {
            get => cardFill;
            set {
                cardFill = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the outer rounded border color.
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
        /// Gets or sets the starting color of the gradient header banner.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HeaderStart {
            get => headerStart;
            set {
                headerStart = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the ending color of the gradient header banner.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HeaderEnd {
            get => headerEnd;
            set {
                headerEnd = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the title displayed inside the gradient header banner.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CardTitle {
            get => cardTitle;
            set {
                cardTitle = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the right-aligned pill badge text inside the header banner.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BadgeText {
            get => badgeText;
            set {
                badgeText = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Paints rounded card surface, gradient header clipped inside corners, and continuous border.
        /// </summary>
        /// <param name="e">Paint event arguments.</param>
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF outer = new(1f, 1f, Width - 2.5f, Height - 2.5f);
            RectangleF inner = new(1.5f, 1.5f, Width - 3.5f, Height - 3.5f);
            using GraphicsPath outerPath = RoundRect(outer, 10f);
            using GraphicsPath innerPath = RoundRect(inner, 9.5f);
            using(SolidBrush bg = new(cardFill))
                g.FillPath(bg, outerPath);
            g.SetClip(innerPath);

            if(!string.IsNullOrEmpty(cardTitle)) {
                RectangleF hr = new(0, 0, Width, 36f);
                using LinearGradientBrush hb = new(hr, headerStart, headerEnd, LinearGradientMode.Horizontal);
                g.FillRectangle(hb, hr);
                using Font tf = new("Segoe UI", 10f, FontStyle.Bold);
                g.DrawString(cardTitle, tf, Brushes.White, 14f, 8f);

                if(!string.IsNullOrEmpty(badgeText)) {
                    using Font bf = new("Segoe UI", 8.25f, FontStyle.Bold);
                    SizeF sz = g.MeasureString(badgeText, bf);
                    RectangleF pill = new(Width - sz.Width - 26f, 8f, sz.Width + 14f, 20f);
                    using GraphicsPath pp = RoundRect(pill, 10f);
                    using SolidBrush pb = new(Color.FromArgb(65, 255, 255, 255));
                    g.FillPath(pb, pp);
                    g.DrawString(badgeText, bf, Brushes.White, pill.X + 7f, 10f);
                }
            }

            g.ResetClip();
            using Pen bp = new(borderColor, 1.5f);
            g.DrawPath(bp, outerPath);
        }

        /// <summary>
        /// Creates a closed rounded rectangle path for the specified bounds and corner radius.
        /// </summary>
        /// <param name="r">Target rectangle bounds.</param>
        /// <param name="rad">Corner radius in pixels.</param>
        /// <returns>A closed <see cref="GraphicsPath"/>.</returns>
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

