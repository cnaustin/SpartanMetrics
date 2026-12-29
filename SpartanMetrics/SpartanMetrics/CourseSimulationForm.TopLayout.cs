// =============================================================================
// File: CourseSimulationForm.TopLayout.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class building top action bar, KPI strip, and UI factory
//              helpers for CourseSimulationForm.
// =============================================================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Top bar and KPI strip layout partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Initializes all top-level panels and controls on the form.
        /// </summary>
        private void InitializeUi() {
            Text = "GPX Course Pacing & Aid-Station Fueling Solver";
            ClientSize = new Size(1380, 840);
            MinimumSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterParent;
            ShowIcon = true;
            BackColor = themeSurfaceBg;
            ForeColor = themeForeColor;
            Font = new Font("Segoe UI", 9.5f);

            Panel topBar = BuildTopBar();
            Panel paramPanel = BuildParameterPanel();
            pnlKpiStrip = BuildKpiStrip();
            SplitContainer splitMain = BuildMainSplitContainer();

            Controls.Add(splitMain);
            Controls.Add(pnlKpiStrip);
            Controls.Add(paramPanel);
            Controls.Add(topBar);
        }

        /// <summary>
        /// Builds the top toolbar with left GPX actions and right-aligned Help/Export/Close buttons.
        /// </summary>
        /// <returns>The configured toolbar <see cref="Panel"/>.</returns>
        private Panel BuildTopBar() {
            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = themeHeaderBg, Padding = new Padding(12, 8, 12, 8) };

            btnLoadGpx = CreateActionButton("Load GPX File...", Color.FromArgb(46, 125, 210), 135);
            btnLoadGpx.Location = new Point(12, 9);
            btnLoadGpx.Click += BtnLoadGpx_Click;

            btnEnrichElevation = CreateActionButton("Fetch DEM Elevation", Color.FromArgb(56, 142, 60), 160);
            btnEnrichElevation.Location = new Point(155, 9);
            btnEnrichElevation.Enabled = false;
            btnEnrichElevation.Click += BtnEnrichElevation_Click;

            FlowLayoutPanel rightButtons = new FlowLayoutPanel {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 1, 0, 0)
            };

            btnHelp = CreateActionButton("Help ?", Color.FromArgb(45, 110, 165), 85);
            btnHelp.Click += BtnHelp_Click;

            btnExportCsv = CreateActionButton("Export Crew CSV", Color.FromArgb(0, 137, 123), 135);
            btnExportCsv.Enabled = false;
            btnExportCsv.Click += BtnExportCsv_Click;

            btnCopyWristband = CreateActionButton("Copy Pace Band", Color.FromArgb(106, 76, 175), 130);
            btnCopyWristband.Enabled = false;
            btnCopyWristband.Click += BtnCopyWristband_Click;

            btnClose = CreateActionButton("Close", Color.FromArgb(85, 92, 108), 78);
            btnClose.Click += (s, e) => Close();

            rightButtons.Controls.AddRange(new Control[] { btnHelp, btnExportCsv, btnCopyWristband, btnClose });

            lblCourseTitle = new Label {
                Text = "No GPX course loaded — select any .gpx file to begin",
                Location = new Point(328, 14),
                Size = new Size(560, 24),
                Font = new Font("Segoe UI", 10.2f, FontStyle.Bold),
                ForeColor = themeForeColor
            };

            topBar.Controls.Add(lblCourseTitle);
            topBar.Controls.Add(rightButtons);
            topBar.Controls.Add(btnEnrichElevation);
            topBar.Controls.Add(btnLoadGpx);
            return topBar;
        }

        /// <summary>
        /// Builds the KPI summary cards strip.
        /// </summary>
        /// <returns>The configured KPI <see cref="Panel"/>.</returns>
        private Panel BuildKpiStrip() {
            Panel strip = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = themeSurfaceBg, Padding = new Padding(12, 6, 12, 6) };
            lblKpiFinishTime = CreateKpiBox(strip, 12, 315, "ESTIMATED FINISH: --");
            lblKpiAvgPace = CreateKpiBox(strip, 339, 315, "AVG MOVING PACE / SPEED: --");
            lblKpiElevation = CreateKpiBox(strip, 666, 315, "DISTANCE & ELEVATION: --");
            lblKpiFuelTotals = CreateKpiBox(strip, 993, 345, "TOTAL FUELING: --");
            return strip;
        }

        /// <summary>
        /// Creates a styled toolbar button.
        /// </summary>
        /// <param name="text">Button label text.</param>
        /// <param name="backColor">Button fill color.</param>
        /// <param name="width">Button width in pixels.</param>
        /// <returns>The configured <see cref="Button"/>.</returns>
        private static Button CreateActionButton(string text, Color backColor, int width) {
            return new Button { Text = text, Width = width, Height = 32, BackColor = backColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(4, 0, 0, 0) };
        }

        /// <summary>
        /// Creates a styled KPI card label.
        /// </summary>
        /// <param name="parent">Parent strip panel.</param>
        /// <param name="x">Horizontal offset in pixels.</param>
        /// <param name="width">Card width in pixels.</param>
        /// <param name="initialText">Initial placeholder text.</param>
        /// <returns>The configured KPI <see cref="Label"/>.</returns>
        private Label CreateKpiBox(Control parent, int x, int width, string initialText) {
            Label lbl = new Label { Text = initialText, Location = new Point(x, 6), Size = new Size(width, 50), BackColor = themeAltBg, ForeColor = themeForeColor, Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), Padding = new Padding(10, 6, 8, 6) };
            parent.Controls.Add(lbl);
            return lbl;
        }
    }
}


