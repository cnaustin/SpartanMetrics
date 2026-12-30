// ============================================================================
// File:        ThemedToolStripRenderer.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Custom ToolStripProfessionalRenderer that styles menu hover
//              highlights, checked icon badges, and separators using ThemePalette.
// ============================================================================
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Renders menu bars, dropdowns, hover highlights, and checked badges using the active <see cref="ThemePalette"/>.
    /// </summary>
    internal sealed class ThemedToolStripRenderer : ToolStripProfessionalRenderer {
        /// <summary>
        /// Active theme palette used for menu colors.
        /// </summary>
        private readonly ThemePalette palette;

        /// <summary>
        /// Initializes a new instance of <see cref="ThemedToolStripRenderer"/> with the specified palette.
        /// </summary>
        /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
        public ThemedToolStripRenderer(ThemePalette palette) : base(new ThemedColorTable(palette)) {
            this.palette = palette;
            this.RoundedEdges = false;
        }

        /// <summary>
        /// Renders the selection/hover background for menu items without harsh system-blue borders.
        /// </summary>
        /// <param name="e">Event arguments containing graphics surface and item bounds.</param>
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e) {
            if (!e.Item.Selected && !e.Item.Pressed) {
                base.OnRenderMenuItemBackground(e);
                return;
            }
            Rectangle rect = new(2, 1, e.Item.Width - 4, e.Item.Height - 2);
            Color fill = e.Item.IsOnDropDown
                ? (palette.UseDarkTitleBar ? Color.FromArgb(46, palette.PrimaryAccent) : Color.FromArgb(28, palette.PrimaryAccent))
                : ControlPaint.Dark(palette.MenuBg, 0.18f);
            Color border = e.Item.IsOnDropDown ? Color.FromArgb(140, palette.PrimaryAccent) : Color.FromArgb(150, Color.White);
            using var br = new SolidBrush(fill);
            using var pen = new Pen(border, 1f);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(br, rect);
            e.Graphics.DrawRectangle(pen, rect);
        }

        /// <summary>
        /// Renders a themed pill highlight behind checked menu item icons instead of the default system-blue square.
        /// </summary>
        /// <param name="e">Event arguments containing graphics surface and image bounds.</param>
        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) {
            Rectangle box = new(e.ImageRectangle.X - 2, e.ImageRectangle.Y - 2, e.ImageRectangle.Width + 4, e.ImageRectangle.Height + 4);
            using var fill = new SolidBrush(Color.FromArgb(42, palette.PrimaryAccent));
            using var pen = new Pen(palette.PrimaryAccent, 1.4f);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(fill, box);
            e.Graphics.DrawRectangle(pen, box);
        }

        /// <summary>
        /// Ensures menu item text always maintains high contrast against the active bar or dropdown background.
        /// </summary>
        /// <param name="e">Event arguments containing text and graphics context.</param>
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
            if (e.Item.IsOnDropDown) {
                double lum = (0.299 * palette.ControlBg.R) + (0.587 * palette.ControlBg.G) + (0.114 * palette.ControlBg.B);
                e.TextColor = lum >= 145.0 ? Color.FromArgb(24, 34, 48) : Color.White;
            }
            base.OnRenderItemText(e);
        }

        /// <summary>
        /// Provides themed colors for <see cref="ToolStripProfessionalRenderer"/>.
        /// </summary>
        private sealed class ThemedColorTable : ProfessionalColorTable {
            /// <summary>
            /// Active theme palette.
            /// </summary>
            private readonly ThemePalette p;

            /// <summary>
            /// Initializes a new instance of <see cref="ThemedColorTable"/>.
            /// </summary>
            /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
            public ThemedColorTable(ThemePalette palette) => p = palette;

            /// <inheritdoc />
            public override Color ToolStripDropDownBackground => p.ControlBg;
            /// <inheritdoc />
            public override Color ImageMarginGradientBegin => p.ControlBg;
            /// <inheritdoc />
            public override Color ImageMarginGradientMiddle => p.ControlBg;
            /// <inheritdoc />
            public override Color ImageMarginGradientEnd => p.ControlBg;
            /// <inheritdoc />
            public override Color MenuBorder => p.GridColor;
            /// <inheritdoc />
            public override Color MenuItemBorder => p.PrimaryAccent;
            /// <inheritdoc />
            public override Color MenuItemSelected => p.MenuHoverBg;
            /// <inheritdoc />
            public override Color SeparatorDark => p.GridColor;
            /// <inheritdoc />
            public override Color SeparatorLight => p.ControlBg;
        }
    }
}

