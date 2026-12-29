// =============================================================================
// File: CourseSimulationForm.Help.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class displaying a color-coded, icon-illustrated quick
//              guide and worked examples dialog for CourseSimulationForm.
// =============================================================================

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Help dialog partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Displays a color-coded, illustrated user guide with worked examples for all solver controls.
        /// </summary>
        /// <param name="sender">The Help button raising the click event.</param>
        /// <param name="e">Event arguments.</param>
        private void BtnHelp_Click(object? sender, EventArgs e) {
            bool isDark = themeSurfaceBg.GetBrightness() < 0.45f;
            Color cardBg = isDark ? Color.FromArgb(38, 43, 52) : Color.FromArgb(247, 250, 253);
            Color mutedText = isDark ? Color.FromArgb(185, 198, 214) : Color.FromArgb(65, 80, 98);

            using Form dlg = new Form {
                Text = "GPX Course Pacing & Fueling Solver — Quick Guide & Examples",
                ClientSize = new Size(950, 610), FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent,
                BackColor = themeSurfaceBg, ForeColor = themeForeColor, Icon = Icon
            };

            Panel banner = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(30, 88, 156) };
            PictureBox bannerIcon = new PictureBox { Location = new Point(16, 11), Size = new Size(32, 32), Image = RenderStepIcon(0, Color.White) };
            Label bannerTitle = new Label {
                Text = "GPX Course Pacing & Aid-Station Fueling Solver — Quick Guide & Worked Examples",
                Location = new Point(56, 15), AutoSize = true, ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.0f, FontStyle.Bold)
            };
            banner.Controls.AddRange(new Control[] { bannerIcon, bannerTitle });

            var steps = new (Color Accent, string Title, string Body, string Example)[] {
                (Color.FromArgb(46, 125, 210), "1. LOAD GPX & FETCH DEM ELEVATION",
                 "Load any .GPX file. Waypoints (<wpt>) snap to the route as Standard Aid or Major Crew/Medical hubs. If a GPX lacks altitude tags, click 'Fetch DEM Elevation' to download and cache SRTM terrain elevations.",
                 "Example: <wpt lat=\"37.98\" lon=\"23.72\"><name>CP 22 Hellas Can (Major Crew)</name></wpt> snaps as a Major hub."),
                (Color.FromArgb(56, 142, 60), "2. BIDIRECTIONAL TARGET FINISH TIME ↔ TARGET PACE / POWER",
                 "Both fields stay linked live. Editing 'Target Finish Time (Hrs : Min)' solves the baseline pace (or watts) required to hit your goal; editing 'Target Pace' (or 'Target Power') updates your projected finish time.",
                 "Examples: (100M / 246 km Ultra) Enter Target Finish = 32 : 00 hrs → ~11:15 min/mi (7:00 min/km). (Cycling) Select a Cycling Race Name and enter 215 W."),
                (Color.FromArgb(217, 119, 6), "3. COURSE PHYSICS, FATIGUE DRIFT & STATION STOPS",
                 "Running/Ultra uses the Minetti Grade-Adjusted Pace curve across uphill and downhill gradients plus altitude penalties above 1,500 m. Cycling solves aerodynamic drag (CdA), rolling resistance (Crr), and gravity.",
                 "Example: Fatigue Drift = 10% slows late-race legs gradually by 10%; Std Aid Stop = 1.5 min and Major/Crew Stop = 6.0 min add realistic aid delays."),
                (Color.FromArgb(0, 137, 123), "4. DIURNAL WEATHER & FUELING",
                 "Day Peak Temp and Night Low Temp model 24-hour temperature swings (-6.5°C per 1,000 m elevation), adjusting hourly fluid and sodium targets per leg.",
                 "Example: Day = 32°C, Night = 12°C, Humidity = 60%, Carbs = 80 g/hr, Fluid = 650 mL/hr, Sodium = 750 mg/hr → boosts fluid/sodium on hot afternoon legs."),
                (Color.FromArgb(106, 76, 175), "5. EXPORTS (PACE BAND & CREW CSV)",
                 "'Copy Pace Band' copies a compact wristband summary to the clipboard; 'Export Crew CSV' saves a complete checkpoint-by-checkpoint crew sheet.",
                 "Tip: Use 'Fill Race Goal' to populate recommended ultra defaults or 'Clear Inputs' to reset all fields to blank.")
            };

            int y = 66;
            for (int i = 0; i < steps.Length; i++) {
                Panel card = new Panel { Location = new Point(16, y), Size = new Size(918, 92), BackColor = cardBg };
                Panel stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = steps[i].Accent };
                PictureBox pic = new PictureBox { Location = new Point(16, 26), Size = new Size(38, 38), Image = RenderStepIcon(i + 1, steps[i].Accent) };
                Label lblHead = new Label { Location = new Point(64, 7), AutoSize = true, Text = steps[i].Title, ForeColor = steps[i].Accent, Font = new Font("Segoe UI", 9.3f, FontStyle.Bold) };
                Label lblBody = new Label { Location = new Point(64, 27), Size = new Size(842, 34), Text = steps[i].Body, ForeColor = themeForeColor, Font = new Font("Segoe UI", 8.6f) };
                Label lblEx = new Label { Location = new Point(64, 62), Size = new Size(842, 24), Text = steps[i].Example, ForeColor = mutedText, Font = new Font("Segoe UI", 8.4f, FontStyle.Italic) };
                card.Controls.AddRange(new Control[] { lblHead, lblBody, lblEx, pic, stripe });
                dlg.Controls.Add(card);
                y += 98;
            }

            Button ok = new Button {
                Text = "Got It", Width = 108, Height = 32, Location = new Point(826, 564),
                BackColor = Color.FromArgb(46, 125, 210), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.0f, FontStyle.Bold), DialogResult = DialogResult.OK
            };
            dlg.Controls.AddRange(new Control[] { banner, ok });
            dlg.AcceptButton = ok;
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Renders a crisp GDI+ vector illustration for each step card in the Help dialog.
        /// </summary>
        /// <param name="stepIndex">Zero-based icon identifier (0 = banner, 1–5 = step cards).</param>
        /// <param name="accent">Primary stroke and fill color.</param>
        /// <returns>Rendered <see cref="Bitmap"/> icon.</returns>
        private static Bitmap RenderStepIcon(int stepIndex, Color accent) {
            Bitmap bmp = new Bitmap(38, 38);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using SolidBrush fill = new SolidBrush(accent);
            using Pen pen = new Pen(accent, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            switch (stepIndex) {
                case 0:
                case 1:
                    g.FillPolygon(fill, new[] { new Point(4, 31), new Point(14, 12), new Point(22, 22), new Point(28, 14), new Point(35, 31) });
                    using (SolidBrush pin = new SolidBrush(Color.FromArgb(235, 87, 87)))
                        g.FillEllipse(pin, 24, 5, 9, 9);
                    break;
                case 2:
                    g.DrawEllipse(pen, 6, 8, 22, 22);
                    g.DrawLine(pen, 17, 19, 17, 12);
                    g.DrawLine(pen, 17, 19, 23, 19);
                    g.DrawLine(pen, 29, 13, 35, 13);
                    g.DrawLine(pen, 35, 25, 29, 25);
                    break;
                case 3:
                    g.DrawLines(pen, new[] { new Point(4, 29), new Point(16, 13), new Point(25, 21), new Point(34, 10) });
                    using (SolidBrush runner = new SolidBrush(Color.FromArgb(235, 87, 87)))
                        g.FillEllipse(runner, 13, 7, 7, 7);
                    break;
                case 4:
                    using (SolidBrush sun = new SolidBrush(Color.FromArgb(245, 158, 11)))
                        g.FillEllipse(sun, 5, 6, 13, 13);
                    g.FillRectangle(fill, 22, 14, 10, 18);
                    g.FillRectangle(fill, 24, 10, 6, 4);
                    break;
                default:
                    g.DrawRectangle(pen, 7, 6, 20, 26);
                    g.DrawLine(pen, 11, 13, 23, 13);
                    g.DrawLine(pen, 11, 19, 23, 19);
                    g.DrawLine(pen, 11, 25, 19, 25);
                    break;
            }
            return bmp;
        }
    }
}

