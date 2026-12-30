using System.Drawing;
using System.Windows.Forms;
namespace SpartanMetrics {
    /// <summary>
    /// Modern styled dialog explaining the Daily Readiness Score and color zones.
    /// </summary>
    internal static class ReadinessHelpDialog {
        /// <summary>
        /// Gets or executes <c>Show</c>.
        /// </summary>
        public static void Show(IWin32Window owner) {
            using var dlg = new Form { Text = "Daily Readiness Score", Size = new Size(470, 385), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
            var hdr = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(18, 36, 58), Padding = new Padding(16, 12, 16, 10) };
            hdr.Controls.Add(new Label { Text = "Daily Readiness Score (0–100)", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 14) });
            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 10) };
            body.Controls.Add(new Label { Text = "Combines your recent training load, recovery balance (TSB / Form), and workout intensity to estimate how prepared your body is for hard training today:", Font = new Font("Segoe UI", 9.75f), ForeColor = Color.FromArgb(45, 55, 72), Location = new Point(18, 12), Size = new Size(418, 54) });

            void Zone(int y, Color c, string title, string desc) {
                var dot = new Panel { BackColor = c, Location = new Point(18, y + 4), Size = new Size(10, 34) };
                body.Controls.Add(dot);
                body.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold), ForeColor = c, Location = new Point(36, y), AutoSize = true });
                body.Controls.Add(new Label { Text = desc, Font = new Font("Segoe UI", 9.25f), ForeColor = Color.FromArgb(55, 65, 81), Location = new Point(36, y + 19), Size = new Size(400, 34) });
            }
            Zone(74, Color.FromArgb(22, 163, 74), "70–100 · Green (Ready)", "Primed for intervals, tempo runs, or peak race efforts.");
            Zone(132, Color.FromArgb(202, 138, 4), "45–69 · Yellow (Moderate)", "Productive load; stick to steady aerobic endurance.");
            Zone(190, Color.FromArgb(220, 38, 38), "0–44 · Red (Recover)", "High fatigue; prioritize easy recovery or rest.");
            var ok = new Button { Text = "Got It", Width = 96, Height = 32, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), DialogResult = DialogResult.OK, Location = new Point(340, 256) };
            ok.FlatAppearance.BorderSize = 0;
            body.Controls.Add(ok);
            dlg.Controls.Add(body);
            dlg.Controls.Add(hdr);
            dlg.AcceptButton = ok;
            dlg.ShowDialog(owner);
        }
    }
}

