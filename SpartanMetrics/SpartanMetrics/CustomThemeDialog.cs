using System;
using System.Drawing;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Represents the <see cref="CustomThemeDialog"/> class.
    /// </summary>
    internal sealed class CustomThemeDialog : Form {
        private readonly CustomThemeManager.CustomThemeConfig cfg;
        private readonly TextBox txtName = new() { Width = 200 };
        private readonly Panel pnlPreview = new() { Dock = DockStyle.Fill };

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomThemeDialog"/> class.
        /// </summary>
        public CustomThemeDialog() {
            var cur = CustomThemeManager.Current;
            cfg = new() {
                Name = cur.Name,
                PrimaryRgb = cur.PrimaryRgb,
                SecondaryRgb = cur.SecondaryRgb,
                HeaderRgb = cur.HeaderRgb,
                LightBgRgb = cur.LightBgRgb,
                DarkBgRgb = cur.DarkBgRgb
            };
            Text = "Custom Theme Builder";
            Size = new Size(440, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            var g = new TableLayoutPanel { Dock = DockStyle.Top, Height = 230, ColumnCount = 2, Padding = new Padding(12) };
            g.ColumnStyles.Add(new(SizeType.Percent, 55));
            g.ColumnStyles.Add(new(SizeType.Percent, 45));
            txtName.Text = cfg.Name;
            txtName.TextChanged += (s, e) => { cfg.Name = string.IsNullOrWhiteSpace(txtName.Text) ? "Custom Theme" : txtName.Text.Trim(); };
            g.Controls.Add(new Label { Text = "Theme Name:", AutoSize = true, Margin = new Padding(0, 6, 0, 6) }, 0, 0);
            g.Controls.Add(txtName, 1, 0);
            FormHelpDialog.ApplyToForm(this);
            Row(g, 1, "Primary Accent:", () => Color.FromArgb(cfg.PrimaryRgb), c => cfg.PrimaryRgb = c.ToArgb());
            Row(g, 2, "Secondary Accent:", () => Color.FromArgb(cfg.SecondaryRgb), c => cfg.SecondaryRgb = c.ToArgb());
            Row(g, 3, "Top Menu / Header:", () => Color.FromArgb(cfg.HeaderRgb), c => cfg.HeaderRgb = c.ToArgb());
            Row(g, 4, "Light Background:", () => Color.FromArgb(cfg.LightBgRgb), c => cfg.LightBgRgb = c.ToArgb());
            Row(g, 5, "Dark Background:", () => Color.FromArgb(cfg.DarkBgRgb), c => cfg.DarkBgRgb = c.ToArgb());
            var btns = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var ok = new Button { Text = "Save && Apply", Width = 105, Height = 28, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Width = 80, Height = 28, DialogResult = DialogResult.Cancel };
            ok.Click += (s, e) => CustomThemeManager.Save(cfg);
            btns.Controls.AddRange(new Control[] { cancel, ok });
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(pnlPreview);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(g);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(btns);
            FormHelpDialog.ApplyToForm(this);
            AcceptButton = ok;
            CancelButton = cancel;
            pnlPreview.BackColor = Color.FromArgb(cfg.LightBgRgb);
        }

        /// <summary>
        /// Gets or executes <c>Row</c>.
        /// </summary>
        private void Row(TableLayoutPanel g, int r, string lbl, Func<Color> get, Action<Color> set) {
            g.Controls.Add(new Label { Text = lbl, AutoSize = true, Margin = new Padding(0, 6, 0, 6) }, 0, r);
            var b = new Button { Width = 115, Height = 25, FlatStyle = FlatStyle.Flat, BackColor = get(), Text = "Choose..." };
            b.ForeColor = b.BackColor.GetBrightness() < 0.5f ? Color.White : Color.Black;
            b.Click += (s, e) => { using var d = new ColorDialog { Color = get(), FullOpen = true }; if(d.ShowDialog(this) != DialogResult.OK) return; set(d.Color); b.BackColor = d.Color; b.ForeColor = d.Color.GetBrightness() < 0.5f ? Color.White : Color.Black; pnlPreview.BackColor = Color.FromArgb(cfg.LightBgRgb); };
            g.Controls.Add(b, 1, r);
            FormHelpDialog.ApplyToForm(this);
        }
    }
}

