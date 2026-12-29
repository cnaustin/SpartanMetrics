// ============================================================================
// File:        FormHelpDialog.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/29/2026
// Description: Reusable themed Help dialog and ? Help / F1 button binder for
//              SpartanMetrics planning and race management forms.
// ============================================================================
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Provides a standardized themed <c>? Help</c> button, <c>F1</c> shortcut, and scrollable user guide dialog.
    /// </summary>
    internal static class FormHelpDialog {
        /// <summary>
        /// Creates a styled <c>? Help</c> button and binds <c>F1</c> on <paramref name="owner"/> to open <paramref name="title"/>.
        /// </summary>
        /// <param name="owner">The parent <see cref="Form"/>.</param>
        /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="title">The help dialog window title.</param>
        /// <param name="banner">The uppercase header banner text.</param>
        /// <param name="body">The multi-line instructions and worked examples text.</param>
        /// <returns>The configured <see cref="Button"/> ready to add to a toolbar.</returns>
        public static Button CreateHelpButton(Form owner, ThemePalette palette, string title, string banner, string body) {
            var btn = new Button { Text = "? Help", Width = 80, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = palette.PrimaryAccent, ForeColor = Color.White };
            btn.Click += (_, _) => Show(owner, palette, title, banner, body);
            owner.KeyPreview = true;
            owner.KeyDown += (_, e) => { if(e.KeyCode == Keys.F1) { Show(owner, palette, title, banner, body); e.Handled = true; } };
            return btn;
        }

        /// <summary>
        /// Displays a modal themed user guide dialog with usage instructions and worked examples.
        /// </summary>
        /// <param name="owner">The parent <see cref="Form"/>.</param>
        /// <param name="palette">The active <see cref="ThemePalette"/>.</param>
        /// <param name="title">The dialog window title.</param>
        /// <param name="banner">The uppercase header banner text.</param>
        /// <param name="body">The multi-line instructions and worked examples text.</param>
        public static void Show(Form owner, ThemePalette palette, string title, string banner, string body) {
            body = body.Replace("\r\n", "\n").Replace("\n", "\r\n");
            using var hd = new Form { Text = title, Size = new Size(650, Math.Clamp(165 + (TextRenderer.MeasureText(body, new Font("Segoe UI", 9.5f), new Size(590, 0), TextFormatFlags.WordBreak).Height), 280, 540)), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = palette.FormBg, ForeColor = palette.TextFg };
            var hTop = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = palette.HeaderBg };
            hTop.Controls.Add(new Label { Text = banner, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), Location = new Point(14, 12), AutoSize = true });
            var tb = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = palette.CardBg, ForeColor = palette.TextFg, Font = new Font("Segoe UI", 9.5f), Text = body };
            var hBot = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = palette.FormBg };
            var ok = new Button { Text = "Got It", Width = 90, Height = 28, BackColor = palette.PrimaryAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK, Location = new Point(534, 8) };
            ok.FlatAppearance.BorderSize = 0; hBot.Controls.Add(ok);
            hd.Controls.Add(tb); hd.Controls.Add(hTop); hd.Controls.Add(hBot);
            hd.AcceptButton = ok; hd.Shown += (_, _) => { tb.SelectionLength = 0; ok.Focus(); };
            hd.ShowDialog(owner);
        }
    }
}
