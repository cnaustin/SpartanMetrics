// ============================================================================
// File:        ModernUiStyler.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 29, 2026
// Description: Applies modern rounded pill styling and semantic colors to
//              Help, Save, Close, and Cancel buttons across all screens.
// ============================================================================
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Applies modern rounded pill geometry, hover transitions, and semantic colors
    /// to Help, Save, Close, and Cancel buttons across <see cref="MainForm"/> and all dialogs.
    /// </summary>
    internal static class ModernUiStyler {

        /// <summary>
        /// Styles all Help, Save, Close, and Cancel buttons on <paramref name="form"/>
        /// and attaches a listener for controls added dynamically afterward.
        /// </summary>
        /// <param name="form">The target <see cref="Form"/> whose buttons should be styled.</param>
        /// <param name="pal">The active <see cref="ThemePalette"/>.</param>
        public static void ApplyToForm(Form form, ThemePalette pal) {
            if(form == null || form.IsDisposed)
                return;

            foreach(Control c in form.Controls)
                StyleControlTree(c, pal);

            if(form.Tag as string != "ModernStyled") {
                form.Tag = "ModernStyled";
                form.ControlAdded += (_, e) => {
                    if(e.Control != null)
                        StyleControlTree(e.Control, pal);
                };
            }
        }

        /// <summary>
        /// Recursively inspects <paramref name="c"/> and styles any Help, Save, Close, or Cancel buttons.
        /// </summary>
        /// <param name="c">The root <see cref="Control"/> to traverse.</param>
        /// <param name="pal">The active <see cref="ThemePalette"/>.</param>
        public static void StyleControlTree(Control c, ThemePalette pal) {
            if(c is Button btn)
                StyleButton(btn, pal);

            foreach(Control child in c.Controls)
                StyleControlTree(child, pal);
        }

        /// <summary>
        /// Applies rounded pill styling and semantic role colors when <paramref name="btn"/>
        /// is a Help, Save, Close, or Cancel button; leaves all other controls untouched.
        /// </summary>
        /// <param name="btn">The <see cref="Button"/> control to inspect and style.</param>
        /// <param name="pal">The active <see cref="ThemePalette"/>.</param>
        public static void StyleButton(Button btn, ThemePalette pal) {
            if(btn.Width < 36 || btn.Height < 20)
                return;

            string t = (btn.Text ?? string.Empty).Trim();
            bool isHelp = t.Contains("Help", StringComparison.OrdinalIgnoreCase) || t == "Got It";
            bool isSave = t.StartsWith("Save", StringComparison.OrdinalIgnoreCase);
            bool isClose = t.Equals("Close", StringComparison.OrdinalIgnoreCase);
            bool isCancel = t.Equals("Cancel", StringComparison.OrdinalIgnoreCase);

            if(!isHelp && !isSave && !isClose && !isCancel)
                return;

            bool isDark = pal.FormBg.GetBrightness() < 0.45f;
            Color bg = isSave ? Color.FromArgb(22, 163, 74)
            : isHelp ? Color.FromArgb(217, 119, 6)
            : isCancel ? (isDark ? Color.FromArgb(63, 35, 44) : Color.FromArgb(254, 226, 226))
            : Color.FromArgb(71, 85, 105);
            Color hover = isSave ? Color.FromArgb(21, 128, 61)
            : isHelp ? Color.FromArgb(180, 83, 9)
            : isCancel ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(51, 65, 85);
            Color fg = isCancel ? (isDark ? Color.FromArgb(252, 165, 165) : Color.FromArgb(185, 28, 28)) : Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = isCancel ? 1 : 0;
            btn.FlatAppearance.BorderColor = isCancel ? (isDark ? Color.FromArgb(153, 27, 27) : Color.FromArgb(252, 165, 165)) : bg;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.BackColor = bg;
            btn.ForeColor = fg;

            if(isCancel) {
                btn.MouseEnter += (_, _) => btn.ForeColor = Color.White;
                btn.MouseLeave += (_, _) => btn.ForeColor = fg;
            }

            btn.Font = new Font("Segoe UI Semibold", 9.2f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Margin = new Padding(4, 3, 4, 3);

            void EnsureRowSpace() {
                Control? p = btn.Parent;

                while(p != null) {
                    if(p.Parent is TableLayoutPanel tlp) {
                        int row = tlp.GetRow(p);

                        if(row >= 0 && row < tlp.RowStyles.Count && tlp.RowStyles[row].SizeType == SizeType.Absolute && tlp.RowStyles[row].Height < 54f)
                            tlp.RowStyles[row].Height = 54f;
                        break;
                    }
                    p = p.Parent;
                }
            }
            EnsureRowSpace();

            if(btn.Parent != null)
                btn.Parent.ParentChanged += (_, _)
                => EnsureRowSpace();

            void UpdateRegion() {
                if(btn.Width <= 4 || btn.Height <= 4)
                    return;

                using var gp = new GraphicsPath();
                int r = 10, w = btn.Width, h = btn.Height;
                gp.AddArc(0, 0, r, r, 180, 90);
                gp.AddArc(w - r, 0, r, r, 270, 90);
                gp.AddArc(w - r, h - r, r, r, 0, 90);
                gp.AddArc(0, h - r, r, r, 90, 90);
                gp.CloseFigure();
                btn.Region = new Region(gp);
            }

            UpdateRegion();

            if(btn.Tag as string != "Rounded") {
                btn.Tag = "Rounded";
                btn.Resize += (_, _) => UpdateRegion();
            }
        }
    }
}

