// ============================================================================
// File:        AddRaceTopPanelBuilder.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/31/2026
// Description: Builds the dedicated top action toolbar and evenly distributed
//              3-column card grid for AddRaceForm.
// ============================================================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Builds the dedicated top action toolbar, evenly distributed 3-column editor
    /// cards, and unit-labeled distance inputs for <see cref="AddRaceForm"/>.
    /// </summary>
    internal static class AddRaceTopPanelBuilder {

        /// <summary>
        /// Populates <paramref name="pnlDistanceInputs"/> with evenly distributed leg
        /// textboxes and dynamic unit labels (<c>yd</c>/<c>m</c> for Swim, <c>mi</c>/<c>km</c> for land).
        /// </summary>
        /// <param name="pnlDistanceInputs">The target container panel.</param>
        /// <param name="sportEvent">The selected sport event name.</param>
        /// <param name="isMetric">True for metric units; false for imperial units.</param>
        /// <param name="textFg">The active foreground text color.</param>
        /// <param name="d1">First distance textbox.</param>
        /// <param name="d2">Second distance textbox.</param>
        /// <param name="d3">Third distance textbox.</param>
        public static void PopulateDistanceInputs(FlowLayoutPanel pnlDistanceInputs, string sportEvent, bool isMetric, Color textFg, TextBox d1, TextBox d2, TextBox d3) {
            string landUnit = isMetric ? "km" : "mi";
            string swimUnit = isMetric ? "m" : "yd";
            Font lf = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);

            d1.Parent?.Controls.Remove(d1);
            d2.Parent?.Controls.Remove(d2);
            d3.Parent?.Controls.Remove(d3);
            pnlDistanceInputs.Controls.Clear();
            d1.PlaceholderText = d2.PlaceholderText = d3.PlaceholderText = string.Empty;

            var grid = new TableLayoutPanel {
                Width = Math.Max(260, pnlDistanceInputs.Parent?.ClientSize.Width - 104 ?? 320),
                Height = 28,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                RowCount = 1
            };
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            void AddLeg(int col, string? legTitle, TextBox box, string unit) {
                var cell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = legTitle == null ? 2 : 3, RowCount = 1, Margin = Padding.Empty, Padding = new Padding(col > 0 ? 4 : 0, 0, 0, 0) };
                cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                int idx = 0;

                if(legTitle != null) {
                    cell.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    cell.Controls.Add(new Label { Text = legTitle, AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = textFg, Font = lf, Margin = Padding.Empty, Padding = new Padding(0, 0, 3, 0) }, idx++, 0);
                }

                cell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                box.Dock = DockStyle.Fill;
                box.Margin = new Padding(0, 2, 0, 2);
                cell.Controls.Add(box, idx++, 0);

                cell.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                cell.Controls.Add(new Label { Text = unit, AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Margin = Padding.Empty, Padding = new Padding(3, 0, 0, 0) }, idx, 0);
                grid.Controls.Add(cell, col, 0);
            }

            if(sportEvent == "Triathlon") {
                grid.ColumnCount = 3;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
                AddLeg(0, "Swim:", d1, swimUnit);
                AddLeg(1, "Bike:", d2, landUnit);
                AddLeg(2, "Run:", d3, landUnit);
            }
            else if(sportEvent == "Duathlon") {
                grid.ColumnCount = 3;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
                AddLeg(0, "Run 1:", d1, landUnit);
                AddLeg(1, "Bike:", d2, landUnit);
                AddLeg(2, "Run 2:", d3, landUnit);
            }
            else if(sportEvent == "Aquathlon") {
                grid.ColumnCount = 2;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                AddLeg(0, "Swim:", d1, swimUnit);
                AddLeg(1, "Run:", d2, landUnit);
            }
            else {
                grid.ColumnCount = 3;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                d1.Dock = DockStyle.Fill;
                d1.Margin = new Padding(0, 2, 0, 2);
                grid.Controls.Add(d1, 0, 0);
                grid.Controls.Add(new Label { Text = sportEvent == "Swim" ? swimUnit : landUnit, AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(100, 116, 139), Font = lf, Margin = Padding.Empty, Padding = new Padding(4, 0, 0, 0) }, 1, 0);
            }

            pnlDistanceInputs.Controls.Add(grid);
        }

        /// <summary>
        /// Creates a dark-navy card header bar matching the bottom <see cref="DataGridView"/> header.
        /// </summary>
        /// <param name="title">The uppercase section title.</param>
        /// <param name="headerBg">The active theme header background color.</param>
        /// <returns>A configured header <see cref="Panel"/>.</returns>
        public static Panel CreateCardHeader(string title, Color headerBg) {
            var h = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = headerBg, Padding = new Padding(12, 0, 12, 0) };
            h.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold) });
            return h;
        }

        /// <summary>
        /// Creates a bordered card panel with a navy header bar and a 2-column form body table.
        /// </summary>
        /// <param name="title">The uppercase card title.</param>
        /// <param name="cardBg">The card background color.</param>
        /// <param name="headerBg">The header background color.</param>
        /// <param name="margin">Outer card margin.</param>
        /// <param name="labelWidth">Fixed width of the left label column.</param>
        /// <param name="body">Outputs the populated 2-column <see cref="TableLayoutPanel"/>.</param>
        /// <returns>The outer bordered card <see cref="Panel"/>.</returns>
        public static Panel CreateSectionCard(string title, Color cardBg, Color headerBg, Padding margin, int labelWidth, out TableLayoutPanel body) {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = cardBg, Margin = margin, BorderStyle = BorderStyle.FixedSingle };
            body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(12, 8, 12, 8), BackColor = cardBg };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            for(int i = 0; i < 4; i++)
                body.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));

            card.Controls.Add(body);
            card.Controls.Add(CreateCardHeader(title, headerBg));
            return card;
        }

        /// <summary>
        /// Creates the dedicated top action toolbar hosting primary race actions and the past-races filter.
        /// </summary>
        /// <param name="cardBg">The card background color.</param>
        /// <param name="textFg">The foreground text color.</param>
        /// <param name="btnAdd">The Add Race button.</param>
        /// <param name="btnUpd">The Update button.</param>
        /// <param name="btnClr">The Clear button.</param>
        /// <param name="btnRem">The Remove button.</param>
        /// <param name="chkShowPast">The Show Past Races checkbox.</param>
        /// <returns>The configured toolbar <see cref="Panel"/>.</returns>
        public static Panel CreateActionToolbar(Color cardBg, Color textFg, Button btnAdd, Button btnUpd, Button btnClr, Button btnRem, CheckBox chkShowPast) {
            var bar = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = cardBg, Padding = new Padding(10, 5, 12, 5), BorderStyle = BorderStyle.FixedSingle };
            var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            left.Controls.AddRange(new Control[] { btnAdd, new Label { Width = 6 }, btnUpd, new Label { Width = 6 }, btnClr, new Label { Width = 6 }, btnRem });
            chkShowPast.Dock = DockStyle.Right;
            chkShowPast.ForeColor = textFg;
            chkShowPast.Font = new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold);
            chkShowPast.Padding = new Padding(0, 4, 0, 0);
            bar.Controls.Add(left);
            bar.Controls.Add(chkShowPast);
            return bar;
        }
    }
}