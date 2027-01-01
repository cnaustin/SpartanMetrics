// ============================================================================
// File:        RunningPaceMatrixForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/31/2026
// Description: Standalone magazine-style running pace matrix dialog displaying
//              projected finish times across 19 standard distances with dual
//              min/mi and min/km pace columns under the Training menu.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Magazine-style tabular pace reference dialog showing dual min/mi and min/km
    /// pace columns and projected finish times across standard running distances.
    /// </summary>
    internal sealed class RunningPaceMatrixForm : Form {
        private const double MilesToKm = 1.609344;
        private readonly ThemePalette palette;
        private readonly ComboBox cmbBracket = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
        private readonly ComboBox cmbStep = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
        private readonly NumericUpDown numHighlightMin = new() { Minimum = 4, Maximum = 16, Value = 8, Width = 48 };
        private readonly NumericUpDown numHighlightSec = new() { Minimum = 0, Maximum = 59, Increment = 15, Value = 0, Width = 48 };
        private readonly CheckBox chkHighlight = new() { Text = "Highlight Goal Pace:", AutoSize = true };
        private readonly Panel gridCard = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
        private DataGridView dgvMatrix = new();
        private readonly Button btnClose = new() { Text = "Close", Width = 96, Height = 32 };
        private int highlightedColIndex = -1;

        private static readonly (string Name, double Miles)[] Distances = new[] {
            ("1 Mile", 1.0), ("5K", 3.106856), ("4 Miles", 4.0), ("8K", 4.97097),
            ("5 Miles", 5.0), ("10K", 6.213712), ("12K", 7.456454), ("15K", 9.320568),
            ("10 Miles", 10.0), ("20K", 12.427424), ("Half Marathon", 13.109379),
            ("25K", 15.53428), ("30K", 18.641136), ("20 Miles", 20.0),
            ("Marathon", 26.218757), ("50K", 31.06856), ("50 Miles", 50.0),
            ("100K", 62.137119), ("100 Miles", 100.0)
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="RunningPaceMatrixForm"/> dialog.
        /// </summary>
        /// <param name="activePalette">The active <see cref="ThemePalette"/>.</param>
        public RunningPaceMatrixForm(ThemePalette activePalette) {
            palette = activePalette;
            Text = "Running Pace Chart & Finish Time Matrix";
            Size = new Size(1360, 760);
            MinimumSize = new Size(1240, 720);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;
            Icon = Icon.FromHandle(CreateMatrixBitmap().GetHicon());
            BuildUi();
            RebuildMatrix();
        }

        /// <summary>
        /// Creates a 28x28 grid-matrix icon for the Training menu and dialog title bar.
        /// </summary>
        /// <returns>A rendered <see cref="Bitmap"/> icon.</returns>
        public static Bitmap CreateMatrixBitmap() {
            var bmp = new Bitmap(28, 28);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.FromArgb(13, 148, 136));
            using var pen = new Pen(Color.White, 1.8f);
            g.FillRectangle(bg, 2, 2, 24, 24);
            g.DrawRectangle(pen, 6, 6, 16, 16);
            g.DrawLine(pen, 6, 11, 22, 11);
            g.DrawLine(pen, 6, 16, 22, 16);
            g.DrawLine(pen, 12, 6, 12, 22);
            return bmp;
        }

        /// <summary>
        /// Builds the top pace-bracket filter cards, goal-pace highlight bar, and matrix grid.
        /// </summary>
        private void BuildUi() {
            Font lf = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
            var hdr = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = palette.HeaderBg };
            hdr.Controls.Add(new Label { Text = "RUNNING PACE CHART && PROJECTED FINISH TIME MATRIX", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 7) });
            hdr.Controls.Add(new Label { Text = "Magazine-style pace reference table showing dual min/mi & min/km pace columns across standard race distances", ForeColor = Color.FromArgb(215, 224, 238), Font = new Font("Segoe UI", 8.75f), AutoSize = true, Location = new Point(16, 28) });

            cmbBracket.Items.AddRange(new object[] { "Competitive (5:00 – 7:30 /mi)", "Recreational (7:30 – 10:00 /mi)", "Endurance / Ultra (10:00 – 13:00 /mi)", "All Paces (5:00 – 13:00 /mi)" });
            cmbBracket.SelectedIndex = 1;
            cmbBracket.SelectedIndexChanged += (_, _) => RebuildMatrix();
            cmbStep.Items.AddRange(new object[] { "15 sec step", "30 sec step" });
            cmbStep.SelectedIndex = 0;
            cmbStep.SelectedIndexChanged += (_, _) => RebuildMatrix();

            chkHighlight.ForeColor = palette.TextFg;
            chkHighlight.Font = lf;
            chkHighlight.CheckedChanged += (_, _) => RebuildMatrix();

            foreach(NumericUpDown n in new[] { numHighlightMin, numHighlightSec }) {
                n.ValueChanged += (_, _) => { if(chkHighlight.Checked) RebuildMatrix(); };
                n.Enter += (_, _) => n.Select(0, n.Text.Length);
            }

            TableLayoutPanel MakeCenteredRow(params Control[] items) {
                var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = items.Length, RowCount = 1, Margin = Padding.Empty, BackColor = palette.CardBg };
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                for(int i = 0; i < items.Length; i++) {
                    row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    items[i].Dock = DockStyle.None;
                    items[i].Anchor = AnchorStyles.Left;
                    items[i].Margin = new Padding(0, 0, i == items.Length - 1 ? 0 : 8, 0);
                    row.Controls.Add(items[i], i, 0);
                }

                return row;
            }

            Panel MakeCard(string title, Color stripe, Padding margin, Control content) {
                var c = new Panel { Dock = DockStyle.Fill, BackColor = palette.CardBg, Margin = margin, BorderStyle = BorderStyle.FixedSingle };
                var bar = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = stripe };
                var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(12, 8, 10, 8), BackColor = palette.CardBg };
                body.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
                body.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                body.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold) }, 0, 0);
                body.Controls.Add(content, 0, 1);
                c.Controls.Add(body);
                c.Controls.Add(bar);
                return c;
            }

            var topBar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 78, ColumnCount = 2, RowCount = 1, BackColor = palette.FormBg, Margin = Padding.Empty, Padding = new Padding(0, 0, 0, 2) };
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            topBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var leftRow = MakeCenteredRow(new Label { Text = "Pace Bracket:", AutoSize = true, ForeColor = palette.TextFg, Font = lf }, cmbBracket, cmbStep);
            var rightRow = MakeCenteredRow(chkHighlight, numHighlightMin, new Label { Text = ":", AutoSize = true, ForeColor = palette.TextFg, Font = lf }, numHighlightSec, new Label { Text = "/mi", AutoSize = true, ForeColor = Color.FromArgb(100, 116, 139), Font = lf });
            topBar.Controls.Add(MakeCard("1. PACE RANGE && INCREMENT", palette.PrimaryAccent, new Padding(0, 0, 5, 0), leftRow), 0, 0);
            topBar.Controls.Add(MakeCard("2. GOAL PACE COLUMN HIGHLIGHT", Color.FromArgb(217, 119, 6), new Padding(5, 0, 0, 0), rightRow), 1, 0);

            gridCard.BackColor = palette.CardBg;
            ConfigureGrid(dgvMatrix);
            gridCard.Controls.Add(dgvMatrix);

            string helpText = "1. HOW TO READ THE RUNNING PACE CHART\r\n• Each column header displays both the Mile pace (top) and Kilometer pace equivalent (bottom).\r\n• Each row shows a standard running distance (from 1 Mile up to 100 Miles) with its exact distance in miles and kilometers.\r\n• Read across any distance row to compare projected finish times across paces, or read down any pace column to see equivalent race times.\r\n\r\n2. FILTERING & GOAL PACE HIGHLIGHT\r\n• Switch Pace Bracket (Competitive, Recreational, Endurance/Ultra, or All Paces) and step interval (15s or 30s).\r\n• Check Highlight Goal Pace and enter your target min/mi pace to highlight the closest pace column in gold.";
            var bot = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = palette.SecondaryAccent;
            btnClose.ForeColor = Color.White;
            btnClose.Font = lf;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (_, _) => Close();
            bot.Controls.Add(btnClose);
            bot.Controls.Add(FormHelpDialog.CreateHelpButton(this, palette, "Running Pace Chart & Matrix — Guide", "HOW TO USE THE RUNNING PACE MATRIX", helpText));

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 10) };
            host.Controls.Add(gridCard);
            host.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            host.Controls.Add(topBar);
            host.Controls.Add(bot);
            Controls.Add(host);
            Controls.Add(hdr);
        }

        /// <summary>
        /// Applies theme styling, header layout, and goal-pace cell highlighting to the matrix grid.
        /// </summary>
        /// <param name="g">The <see cref="DataGridView"/> to configure.</param>
        private void ConfigureGrid(DataGridView g) {
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = palette.CardBg;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersHeight = 38;
            g.DefaultCellStyle.BackColor = palette.CardBg;
            g.DefaultCellStyle.ForeColor = palette.TextFg;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            g.DefaultCellStyle.SelectionForeColor = palette.TextFg;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.RowTemplate.Height = 23;
            g.CellFormatting += (_, e) => {
                if(e.ColumnIndex == 0) {
                    e.CellStyle!.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
                    e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                }
                else if(highlightedColIndex > 0 && e.ColumnIndex == highlightedColIndex) {
                    e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(120, 53, 15);
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
                }
            };
        }

        /// <summary>
        /// Rebuilds the dual-unit pace columns and projected finish-time rows for the active bracket.
        /// </summary>
        private void RebuildMatrix() {
            (int startSec, int endSec) = cmbBracket.SelectedIndex switch {
                0 => (300, 450),
                1 => (450, 600),
                2 => (600, 780),
                _ => (300, 780)
            };
            int stepSec = cmbStep.SelectedIndex == 0 ? 15 : 30;
            int goalSec = ((int)numHighlightMin.Value * 60) + (int)numHighlightSec.Value;

            var table = new DataTable();
            table.Columns.Add("Race Distance", typeof(string));
            var paces = new List<int>();
            highlightedColIndex = -1;
            int bestDiff = int.MaxValue;

            for(int sec = startSec; sec <= endSec; sec += stepSec) {
                paces.Add(sec);
                double minPerMi = sec / 60.0;
                double minPerKm = minPerMi / MilesToKm;
                table.Columns.Add($"{DashboardLogic.FormatPaceMinutes(minPerMi)} /mi\n({DashboardLogic.FormatPaceMinutes(minPerKm)} /km)", typeof(string));
                if(chkHighlight.Checked && Math.Abs(sec - goalSec) < bestDiff) {
                    bestDiff = Math.Abs(sec - goalSec);
                    highlightedColIndex = paces.Count;
                }
            }

            foreach(var d in Distances) {
                var row = table.NewRow();
                row[0] = $"{d.Name}  ({d.Miles:F2} mi / {d.Miles * MilesToKm:F2} km)";
                for(int i = 0; i < paces.Count; i++) {
                    TimeSpan ts = TimeSpan.FromSeconds(Math.Round(d.Miles * paces[i]));
                    row[i + 1] = ts.TotalHours >= 1.0 ? $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}" : $"{ts.Minutes}:{ts.Seconds:D2}";
                }
                table.Rows.Add(row);
            }

            dgvMatrix.DataSource = table;

            if(dgvMatrix.Columns.Count > 0) {
                dgvMatrix.Columns[0].Frozen = false;
                dgvMatrix.Columns[0].DisplayIndex = 0;
                dgvMatrix.Columns[0].Width = 225;
                dgvMatrix.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvMatrix.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

                for(int c = 1; c < dgvMatrix.Columns.Count; c++) {
                    dgvMatrix.Columns[c].Frozen = false;
                    dgvMatrix.Columns[c].DisplayIndex = c;
                    dgvMatrix.Columns[c].Width = 92;
                    dgvMatrix.Columns[c].SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                dgvMatrix.Columns[0].Frozen = true;
            }
        }
    }
}