using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Represents the <see cref="FormHelpDialog"/> class.
    /// </summary>
    internal static class FormHelpDialog {
        /// <summary>
        /// Executes the <c>ResolveButtonAccent</c> operation.
        /// </summary>
        /// <param name="pal">The pal parameter.</param>
        /// <returns>The resulting value.</returns>
        private static Color ResolveButtonAccent(ThemePalette? pal) {
            Color c = pal?.PrimaryAccent ?? Color.Empty;
            return (c == Color.Empty || c.GetBrightness() > 0.62f || c.GetSaturation() < 0.25f) ? Color.FromArgb(37, 99, 235) : c;
        }

        /// <summary>
        /// Executes the <c>ResolveHighlightAccent</c> operation.
        /// </summary>
        /// <param name="palette">The palette parameter.</param>
        /// <returns>The resulting value.</returns>
        private static Color ResolveHighlightAccent(ThemePalette palette) {
            Color c = palette.PrimaryAccent;

            if(palette.UseDarkTitleBar)
                return (c == Color.Empty || c.GetSaturation() < 0.25f || c.GetBrightness() > 0.85f) ? Color.FromArgb(56, 189, 248) : (c.GetBrightness() < 0.55f ? ControlPaint.Light(c, 0.35f) : c);

            return (c == Color.Empty || c.GetBrightness() > 0.65f) ? Color.FromArgb(29, 78, 216) : c;
        }

        /// <summary>
        /// Executes the <c>ApplyToForm</c> operation.
        /// </summary>
        /// <param name="form">The form parameter.</param>
        /// <param name="pal">The pal parameter.</param>
        public static void ApplyToForm(Form form, ThemePalette? pal = null) {
            foreach(Control c in form.Controls)
                StyleRecursive(c, pal);

            form.ControlAdded += (_, e) => { if(e.Control != null) StyleRecursive(e.Control, pal); };
        }

        /// <summary>
        /// Executes the <c>StyleRecursive</c> operation.
        /// </summary>
        /// <param name="c">The c parameter.</param>
        /// <param name="pal">The pal parameter.</param>
        private static void StyleRecursive(Control c, ThemePalette? pal) {
            if(c is Button b)
                StyleDialogButton(b, pal);

            foreach(Control child in c.Controls)
                StyleRecursive(child, pal);
        }

        /// <summary>
        /// Executes the <c>StyleDialogButton</c> operation.
        /// </summary>
        /// <param name="btn">The btn parameter.</param>
        /// <param name="pal">The pal parameter.</param>
        public static void StyleDialogButton(Button btn, ThemePalette? pal = null) {
            string t = (btn.Text ?? "").Trim();
            bool isHelp = t.Contains("Help", StringComparison.OrdinalIgnoreCase) || t == "Got It";
            bool isSave = t.StartsWith("Save", StringComparison.OrdinalIgnoreCase);
            bool isClose = t.Equals("Close", StringComparison.OrdinalIgnoreCase);
            bool isCancel = t.Equals("Cancel", StringComparison.OrdinalIgnoreCase);

            if(!isHelp && !isSave && !isClose && !isCancel)
                return;

            bool isDark = pal != null && pal.FormBg.GetBrightness() < 0.45f;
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
            btn.Height = Math.Max(btn.Height, 30);
            btn.Padding = new Padding(6, 0, 6, 0);

            void Round() {
                if(btn.Width <= 0 || btn.Height <= 0)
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
            Round();
            btn.Resize += (_, _) => Round();
        }

        /// <summary>
        /// Executes the <c>CreateHelpButton</c> operation.
        /// </summary>
        /// <param name="owner">The owner parameter.</param>
        /// <param name="palette">The palette parameter.</param>
        /// <param name="title">The title parameter.</param>
        /// <param name="banner">The banner parameter.</param>
        /// <param name="body">The body parameter.</param>
        /// <returns>The resulting value.</returns>
        public static Button CreateHelpButton(Form owner, ThemePalette palette, string title, string banner, string body) {
            var btn = new Button { Text = "? Help", Width = 88, Height = 30 };
            StyleDialogButton(btn, palette);
            btn.Click += (_, _) => Show(owner, palette, title, banner, body);
            owner.KeyPreview = true;
            owner.KeyDown += (_, e) => { if(e.KeyCode == Keys.F1) { Show(owner, palette, title, banner, body); e.Handled = true; } };
            return btn;
        }

        /// <summary>
        /// Executes the <c>Show</c> operation.
        /// </summary>
        /// <param name="owner">The owner parameter.</param>
        /// <param name="palette">The palette parameter.</param>
        /// <param name="title">The title parameter.</param>
        /// <param name="banner">The banner parameter.</param>
        /// <param name="body">The body parameter.</param>
        public static void Show(Form owner, ThemePalette palette, string title, string banner, string body) {
            string norm = body.Replace("\r\n", "\n");
            int h = Math.Clamp(235 + (norm.Split('\n').Length * 21), 350, 630);
            Color secC = ResolveHighlightAccent(palette), btnC = ResolveButtonAccent(palette);
            Color cardSurface = palette.UseDarkTitleBar ? ControlPaint.Dark(palette.CardBg, 0.08f) : palette.CardBg;
            Color cardBorder = palette.UseDarkTitleBar ? Color.FromArgb(95, secC) : palette.GridColor;
            using var hd = new Form { Text = title, Size = new Size(768, h), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowIcon = true, BackColor = palette.FormBg, ForeColor = palette.TextFg };
            using var bmp = new Bitmap(32, 32);
            using(var g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var b = new SolidBrush(btnC);
                g.FillEllipse(b, 2, 2, 28, 28);
                using var f = new Font("Segoe UI", 14f, FontStyle.Bold);
                g.DrawString("?", f, Brushes.White, 8, 4);
            }
            hd.Icon = Icon.FromHandle(bmp.GetHicon());
            var hTop = new Panel { Dock = DockStyle.Top, Height = 58 };
            hTop.Paint += (_, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color c1 = palette.HeaderBg.GetBrightness() > 0.65f ? Color.FromArgb(24, 52, 92) : palette.HeaderBg;
                Color c2 = palette.SecondaryAccent != Color.Empty && palette.SecondaryAccent != c1 && palette.SecondaryAccent.GetBrightness() <= 0.65f ? palette.SecondaryAccent : ControlPaint.Dark(c1, 0.28f);
                using var grad = new LinearGradientBrush(hTop.ClientRectangle, c1, c2, 12f);
                e.Graphics.FillRectangle(grad, hTop.ClientRectangle);
                using var bar = new SolidBrush(secC);
                e.Graphics.FillRectangle(bar, 0, hTop.Height - 3, hTop.Width, 3);
                e.Graphics.FillEllipse(bar, 16, 13, 30, 30);
                using var qf = new Font("Segoe UI", 13f, FontStyle.Bold);
                Brush qb = secC.GetBrightness() > 0.58f ? Brushes.Black : Brushes.White;
                e.Graphics.DrawString("?", qf, qb, 23, 15);
                using var tf = new Font("Segoe UI", 10.5f, FontStyle.Bold);
                e.Graphics.DrawString(banner, tf, Brushes.White, 56, 11);
                using var sf = new Font("Segoe UI", 8.2f);
                using var sb = new SolidBrush(Color.FromArgb(225, 238, 255));
                e.Graphics.DrawString("Interactive Quick-Start Guide & Practical Scenarios  (Press F1 anytime)", sf, sb, 57, 31);
            };
            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 12, 14, 8), BackColor = palette.FormBg };
            var card = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 12, 12, 10), BackColor = cardSurface };
            card.Paint += (_, e) => { using var pen = new Pen(cardBorder, 1.2f); e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1); };
            var rtb = new RichTextBox { ReadOnly = true, BorderStyle = BorderStyle.None, ScrollBars = RichTextBoxScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = cardSurface, ForeColor = palette.TextFg, Font = new Font("Segoe UI", 9.8f), DetectUrls = false };
            using var secF = new Font("Segoe UI", 10.3f, FontStyle.Bold);
            using var bodyF = new Font("Segoe UI", 9.5f);
            using var boldF = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            foreach(string line in norm.Split('\n')) {
                if(line.Length > 2 && char.IsDigit(line[0]) && line[1] == '.') {
                    rtb.SelectionFont = secF;
                    rtb.SelectionColor = secC;
                    rtb.AppendText(line + "\n");
                }
                else if(line.StartsWith("\u2022 ") || line.StartsWith("? ") || line.StartsWith("- ")) {
                    rtb.SelectionFont = boldF;
                    rtb.SelectionColor = secC;
                    rtb.AppendText("  \u25C6 ");
                    string rest = line.Substring(2);
                    int idx = rest.IndexOf(':');

                    if(idx > 0 && idx < 38) {
                        rtb.SelectionFont = boldF;
                        rtb.SelectionColor = palette.TextFg;
                        rtb.AppendText(rest.Substring(0, idx + 1));
                        rtb.SelectionFont = bodyF;
                        rtb.AppendText(rest.Substring(idx + 1) + "\n");
                    }
                    else {
                        rtb.SelectionFont = bodyF;
                        rtb.SelectionColor = palette.TextFg;
                        rtb.AppendText(rest + "\n");
                    }
                }
                else {
                    rtb.SelectionFont = bodyF;
                    rtb.SelectionColor = palette.TextFg;
                    rtb.AppendText(line + "\n");
                }
            }

            card.Controls.Add(rtb);
            host.Controls.Add(card);
            var hBot = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = palette.FormBg };
            var ok = new Button { Text = "Got It", Width = 104, Height = 32, DialogResult = DialogResult.OK, Location = new Point(636, 8) };
            StyleDialogButton(ok, palette);
            ok.FlatAppearance.BorderSize = 0;
            hBot.Controls.Add(ok);
            hd.Controls.Add(host);
            hd.Controls.Add(hTop);
            hd.Controls.Add(hBot);
            hd.AcceptButton = ok;
            hd.Shown += (_, _) => { if(rtb.TextLength > 0) { int bottomY = rtb.GetPositionFromCharIndex(rtb.TextLength - 1).Y + 28; int diff = bottomY - rtb.ClientSize.Height; if(diff > 0) hd.Height = Math.Min(Screen.FromControl(hd).WorkingArea.Height - 40, hd.Height + diff); } rtb.SelectionStart = 0; rtb.SelectionLength = 0; ok.Focus(); };
            hd.ShowDialog(owner);
        }
    }
}

