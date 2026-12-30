// ============================================================================
// File:        MainForm.Designer.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 19, 2026
// Description: Windows Forms Designer layout and control initialization for
//              MainForm, defining the top filter toolbar, DataGridView workout
//              table, and tabbed ScottPlot / DataGridView / RichTextBox panes.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial WinForms Designer layout and controls.
// 2026-12-19   Christina Austin  Added Chart Metric, Chart Style, Dark Mode
//                                checkbox, Donut tab, and Weekly Volume tab.
// 2026-12-19   Christina Austin  Added Lap Splits DataGridView tab and GPS
//                                Route & Elevation split-view chart tab.
// ============================================================================
using ScottPlot.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {
    partial class MainForm {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            pnlTop = new Panel();
            btnLoadFolder = new Button();
            lblSport = new Label();
            cmbSport = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblMinDist = new Label();
            numMinDistance = new NumericUpDown();
            lblChartMetric = new Label();
            cmbChartMetric = new ComboBox();
            lblChartStyle = new Label();
            cmbChartStyle = new ComboBox();
            btnApplyFilter = new Button();
            btnExportExcel = new Button();
            chkDarkMode = new CheckBox();
            splitMain = new SplitContainer();
            dgvWorkouts = new DataGridView();
            tabCharts = new TabControl();
            tabDistance = new TabPage();
            plotDistance = new FormsPlot();
            tabHrPace = new TabPage();
            plotHrPace = new FormsPlot();
            tabSummary = new TabPage();
            rtbSummary = new RichTextBox();
            tabSportPie = new TabPage();
            plotSportPie = new FormsPlot();
            tabWeekly = new TabPage();
            plotWeekly = new FormsPlot();
            tabLaps = new TabPage();
            dgvLaps = new DataGridView();
            tabGpsRoute = new TabPage();
            splitGps = new SplitContainer();
            plotGpsMap = new FormsPlot();
            plotElevation = new FormsPlot();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMinDistance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).BeginInit();
            tabCharts.SuspendLayout();
            tabDistance.SuspendLayout();
            tabHrPace.SuspendLayout();
            tabSummary.SuspendLayout();
            tabSportPie.SuspendLayout();
            tabWeekly.SuspendLayout();
            tabLaps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLaps).BeginInit();
            tabGpsRoute.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitGps).BeginInit();
            splitGps.Panel1.SuspendLayout();
            splitGps.Panel2.SuspendLayout();
            splitGps.SuspendLayout();
            SuspendLayout();

            pnlTop.BackColor = Color.FromArgb(240, 244, 248);
            pnlTop.BorderStyle = BorderStyle.FixedSingle;
            pnlTop.Controls.Add(chkDarkMode);
            pnlTop.Controls.Add(btnExportExcel);
            pnlTop.Controls.Add(btnApplyFilter);
            pnlTop.Controls.Add(cmbChartStyle);
            pnlTop.Controls.Add(lblChartStyle);
            pnlTop.Controls.Add(cmbChartMetric);
            pnlTop.Controls.Add(lblChartMetric);
            pnlTop.Controls.Add(numMinDistance);
            pnlTop.Controls.Add(lblMinDist);
            pnlTop.Controls.Add(dtpEnd);
            pnlTop.Controls.Add(lblEnd);
            pnlTop.Controls.Add(dtpStart);
            pnlTop.Controls.Add(lblStart);
            pnlTop.Controls.Add(cmbSport);
            pnlTop.Controls.Add(lblSport);
            pnlTop.Controls.Add(btnLoadFolder);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1295, 70);
            pnlTop.TabIndex = 0;

            btnLoadFolder.BackColor = Color.FromArgb(31, 78, 120);
            btnLoadFolder.FlatStyle = FlatStyle.Flat;
            btnLoadFolder.Font = new Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLoadFolder.ForeColor = Color.White;
            btnLoadFolder.Location = new Point(12, 18);
            btnLoadFolder.Name = "btnLoadFolder";
            btnLoadFolder.Size = new Size(135, 34);
            btnLoadFolder.TabIndex = 0;
            btnLoadFolder.Text = "Load .FIT Folder";
            btnLoadFolder.UseVisualStyleBackColor = false;
            btnLoadFolder.Click += btnLoadFolder_Click;

            lblSport.AutoSize = true;
            lblSport.Location = new Point(162, 10);
            lblSport.Name = "lblSport";
            lblSport.Size = new Size(38, 15);
            lblSport.TabIndex = 1;
            lblSport.Text = "Activity:";

            cmbSport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSport.FormattingEnabled = true;
            cmbSport.Location = new Point(162, 28);
            cmbSport.Name = "cmbSport";
            cmbSport.Size = new Size(140, 23);
            cmbSport.TabIndex = 2;

            lblStart.AutoSize = true;
            lblStart.Location = new Point(316, 10);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(64, 15);
            lblStart.TabIndex = 3;
            lblStart.Text = "Start Date:";

            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(316, 28);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(115, 23);
            dtpStart.TabIndex = 4;

            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(445, 10);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(60, 15);
            lblEnd.TabIndex = 5;
            lblEnd.Text = "End Date:";

            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Location = new Point(445, 28);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(115, 23);
            dtpEnd.TabIndex = 6;

            lblMinDist.AutoSize = true;
            lblMinDist.Location = new Point(575, 10);
            lblMinDist.Name = "lblMinDist";
            lblMinDist.Size = new Size(64, 15);
            lblMinDist.TabIndex = 7;
            lblMinDist.Text = "Min Miles:";

            numMinDistance.DecimalPlaces = 1;
            numMinDistance.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numMinDistance.Location = new Point(575, 28);
            numMinDistance.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numMinDistance.Name = "numMinDistance";
            numMinDistance.Size = new Size(80, 23);
            numMinDistance.TabIndex = 8;

            lblChartMetric.AutoSize = true;
            lblChartMetric.Location = new Point(668, 10);
            lblChartMetric.Name = "lblChartMetric";
            lblChartMetric.Size = new Size(76, 15);
            lblChartMetric.TabIndex = 9;
            lblChartMetric.Text = "Chart Metric:";

            cmbChartMetric.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChartMetric.FormattingEnabled = true;
            cmbChartMetric.Items.AddRange(new object[] { "Distance (Miles)", "Distance (Kilometers)", "Duration (Minutes)" });
            cmbChartMetric.Location = new Point(668, 28);
            cmbChartMetric.Name = "cmbChartMetric";
            cmbChartMetric.Size = new Size(145, 23);
            cmbChartMetric.TabIndex = 10;
            cmbChartMetric.SelectedIndex = 0;
            cmbChartMetric.SelectedIndexChanged += cmbChartMetric_SelectedIndexChanged;

            lblChartStyle.AutoSize = true;
            lblChartStyle.Location = new Point(822, 10);
            lblChartStyle.Name = "lblChartStyle";
            lblChartStyle.Size = new Size(70, 15);
            lblChartStyle.TabIndex = 11;
            lblChartStyle.Text = "Chart Style:";

            cmbChartStyle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChartStyle.FormattingEnabled = true;
            cmbChartStyle.Items.AddRange(new object[] { "Bar Chart", "Line Graph", "Area Graph", "Scatter Plot" });
            cmbChartStyle.Location = new Point(822, 28);
            cmbChartStyle.Name = "cmbChartStyle";
            cmbChartStyle.Size = new Size(115, 23);
            cmbChartStyle.TabIndex = 12;
            cmbChartStyle.SelectedIndex = 0;
            cmbChartStyle.SelectedIndexChanged += cmbChartStyle_SelectedIndexChanged;

            btnApplyFilter.BackColor = Color.FromArgb(46, 125, 50);
            btnApplyFilter.FlatStyle = FlatStyle.Flat;
            btnApplyFilter.Font = new Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnApplyFilter.ForeColor = Color.White;
            btnApplyFilter.Location = new Point(948, 18);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(95, 34);
            btnApplyFilter.TabIndex = 13;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += btnApplyFilter_Click;

            btnExportExcel.BackColor = Color.FromArgb(33, 115, 70);
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(1050, 18);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(125, 34);
            btnExportExcel.TabIndex = 14;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;

            chkDarkMode.AutoSize = true;
            chkDarkMode.Font = new Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            chkDarkMode.Location = new Point(1188, 26);
            chkDarkMode.Name = "chkDarkMode";
            chkDarkMode.Size = new Size(92, 19);
            chkDarkMode.TabIndex = 15;
            chkDarkMode.Text = "Dark Mode";
            chkDarkMode.UseVisualStyleBackColor = true;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;

            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 70);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            splitMain.Panel1.Controls.Add(dgvWorkouts);
            splitMain.Panel2.Controls.Add(tabCharts);
            splitMain.Size = new Size(1295, 691);
            splitMain.SplitterDistance = 300;
            splitMain.TabIndex = 1;

            dgvWorkouts.AllowUserToAddRows = false;
            dgvWorkouts.AllowUserToDeleteRows = false;
            dgvWorkouts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dgvWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkouts.BackgroundColor = Color.White;
            dgvWorkouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkouts.Dock = DockStyle.Fill;
            dgvWorkouts.Location = new Point(0, 0);
            dgvWorkouts.Name = "dgvWorkouts";
            dgvWorkouts.ReadOnly = true;
            dgvWorkouts.RowHeadersVisible = false;
            dgvWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkouts.Size = new Size(1295, 300);
            dgvWorkouts.TabIndex = 0;
            dgvWorkouts.SelectionChanged += dgvWorkouts_SelectionChanged;

            tabCharts.Controls.Add(tabDistance);
            tabCharts.Controls.Add(tabHrPace);
            tabCharts.Controls.Add(tabSummary);
            tabCharts.Controls.Add(tabSportPie);
            tabCharts.Controls.Add(tabWeekly);
            tabCharts.Controls.Add(tabLaps);
            tabCharts.Controls.Add(tabGpsRoute);
            tabCharts.Dock = DockStyle.Fill;
            tabCharts.Location = new Point(0, 0);
            tabCharts.Name = "tabCharts";
            tabCharts.SelectedIndex = 0;
            tabCharts.Size = new Size(1295, 387);
            tabCharts.TabIndex = 0;

            tabDistance.Controls.Add(plotDistance);
            tabDistance.Location = new Point(4, 24);
            tabDistance.Name = "tabDistance";
            tabDistance.Padding = new Padding(3);
            tabDistance.Size = new Size(1287, 359);
            tabDistance.TabIndex = 0;
            tabDistance.Text = "Distance Bar Chart";
            tabDistance.UseVisualStyleBackColor = true;

            plotDistance.DisplayScale = 1F;
            plotDistance.Dock = DockStyle.Fill;
            plotDistance.Location = new Point(3, 3);
            plotDistance.Name = "plotDistance";
            plotDistance.Size = new Size(1281, 353);
            plotDistance.TabIndex = 0;

            tabHrPace.Controls.Add(plotHrPace);
            tabHrPace.Location = new Point(4, 24);
            tabHrPace.Name = "tabHrPace";
            tabHrPace.Padding = new Padding(3);
            tabHrPace.Size = new Size(1287, 359);
            tabHrPace.TabIndex = 1;
            tabHrPace.Text = "Heart Rate Trend";
            tabHrPace.UseVisualStyleBackColor = true;

            plotHrPace.DisplayScale = 1F;
            plotHrPace.Dock = DockStyle.Fill;
            plotHrPace.Location = new Point(3, 3);
            plotHrPace.Name = "plotHrPace";
            plotHrPace.Size = new Size(1281, 353);
            plotHrPace.TabIndex = 0;

            tabSummary.Controls.Add(rtbSummary);
            tabSummary.Location = new Point(4, 24);
            tabSummary.Name = "tabSummary";
            tabSummary.Padding = new Padding(3);
            tabSummary.Size = new Size(1287, 359);
            tabSummary.TabIndex = 2;
            tabSummary.Text = "Training Load && Summary";
            tabSummary.UseVisualStyleBackColor = true;

            rtbSummary.BackColor = Color.FromArgb(250, 250, 252);
            rtbSummary.BorderStyle = BorderStyle.None;
            rtbSummary.Dock = DockStyle.Fill;
            rtbSummary.Font = new Font("Consolas", 10.5F, FontStyle.Regular);
            rtbSummary.Location = new Point(3, 3);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.ReadOnly = true;
            rtbSummary.Size = new Size(1281, 353);
            rtbSummary.TabIndex = 0;
            rtbSummary.Text = "Load a folder of Garmin .FIT files to view your workout summary.";

            tabSportPie.Controls.Add(plotSportPie);
            tabSportPie.Location = new Point(4, 24);
            tabSportPie.Name = "tabSportPie";
            tabSportPie.Padding = new Padding(3);
            tabSportPie.Size = new Size(1287, 359);
            tabSportPie.TabIndex = 3;
            tabSportPie.Text = "Sport Breakdown (Donut)";
            tabSportPie.UseVisualStyleBackColor = true;

            plotSportPie.DisplayScale = 1F;
            plotSportPie.Dock = DockStyle.Fill;
            plotSportPie.Location = new Point(3, 3);
            plotSportPie.Name = "plotSportPie";
            plotSportPie.Size = new Size(1281, 353);
            plotSportPie.TabIndex = 0;

            tabWeekly.Controls.Add(plotWeekly);
            tabWeekly.Location = new Point(4, 24);
            tabWeekly.Name = "tabWeekly";
            tabWeekly.Padding = new Padding(3);
            tabWeekly.Size = new Size(1287, 359);
            tabWeekly.TabIndex = 4;
            tabWeekly.Text = "Weekly Stacked Volume";
            tabWeekly.UseVisualStyleBackColor = true;

            plotWeekly.DisplayScale = 1F;
            plotWeekly.Dock = DockStyle.Fill;
            plotWeekly.Location = new Point(3, 3);
            plotWeekly.Name = "plotWeekly";
            plotWeekly.Size = new Size(1281, 353);
            plotWeekly.TabIndex = 0;

            tabLaps.Controls.Add(dgvLaps);
            tabLaps.Location = new Point(4, 24);
            tabLaps.Name = "tabLaps";
            tabLaps.Padding = new Padding(3);
            tabLaps.Size = new Size(1287, 359);
            tabLaps.TabIndex = 5;
            tabLaps.Text = "Lap Splits";
            tabLaps.UseVisualStyleBackColor = true;

            dgvLaps.AllowUserToAddRows = false;
            dgvLaps.AllowUserToDeleteRows = false;
            dgvLaps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLaps.BackgroundColor = Color.White;
            dgvLaps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLaps.Dock = DockStyle.Fill;
            dgvLaps.Location = new Point(3, 3);
            dgvLaps.Name = "dgvLaps";
            dgvLaps.ReadOnly = true;
            dgvLaps.RowHeadersVisible = false;
            dgvLaps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLaps.Size = new Size(1281, 353);
            dgvLaps.TabIndex = 0;

            tabGpsRoute.Controls.Add(splitGps);
            tabGpsRoute.Location = new Point(4, 24);
            tabGpsRoute.Name = "tabGpsRoute";
            tabGpsRoute.Padding = new Padding(3);
            tabGpsRoute.Size = new Size(1287, 359);
            tabGpsRoute.TabIndex = 6;
            tabGpsRoute.Text = "GPS Route && Elevation";
            tabGpsRoute.UseVisualStyleBackColor = true;

            splitGps.Dock = DockStyle.Fill;
            splitGps.Location = new Point(3, 3);
            splitGps.Name = "splitGps";
            splitGps.Orientation = Orientation.Vertical;
            splitGps.Panel1.Controls.Add(plotGpsMap);
            splitGps.Panel2.Controls.Add(plotElevation);
            splitGps.Size = new Size(1281, 353);
            splitGps.SplitterDistance = 635;
            splitGps.TabIndex = 0;

            plotGpsMap.DisplayScale = 1F;
            plotGpsMap.Dock = DockStyle.Fill;
            plotGpsMap.Location = new Point(0, 0);
            plotGpsMap.Name = "plotGpsMap";
            plotGpsMap.Size = new Size(635, 353);
            plotGpsMap.TabIndex = 0;

            plotElevation.DisplayScale = 1F;
            plotElevation.Dock = DockStyle.Fill;
            plotElevation.Location = new Point(0, 0);
            plotElevation.Name = "plotElevation";
            plotElevation.Size = new Size(642, 353);
            plotElevation.TabIndex = 0;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new Size(1295, 761);
            Controls.Add(splitMain);
            Controls.Add(pnlTop);
            MinimumSize = new Size(1100, 620);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SpartanMetrics - Performance Analytics across Connected Apps & Devices";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMinDistance).EndInit();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).EndInit();
            tabCharts.ResumeLayout(false);
            tabDistance.ResumeLayout(false);
            tabHrPace.ResumeLayout(false);
            tabSummary.ResumeLayout(false);
            tabSportPie.ResumeLayout(false);
            tabWeekly.ResumeLayout(false);
            tabLaps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLaps).EndInit();
            tabGpsRoute.ResumeLayout(false);
            splitGps.Panel1.ResumeLayout(false);
            splitGps.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitGps).EndInit();
            splitGps.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
        private Panel pnlTop;
        private Button btnLoadFolder;
        private Label lblSport;
        private ComboBox cmbSport;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblMinDist;
        private NumericUpDown numMinDistance;
        private Label lblChartMetric;
        private ComboBox cmbChartMetric;
        private Label lblChartStyle;
        private ComboBox cmbChartStyle;
        private Button btnApplyFilter;
        private Button btnExportExcel;
        private CheckBox chkDarkMode;
        private SplitContainer splitMain;
        private DataGridView dgvWorkouts;
        private TabControl tabCharts;
        private TabPage tabDistance;
        private FormsPlot plotDistance;
        private TabPage tabHrPace;
        private FormsPlot plotHrPace;
        private TabPage tabSummary;
        private RichTextBox rtbSummary;
        private TabPage tabSportPie;
        private FormsPlot plotSportPie;
        private TabPage tabWeekly;
        private FormsPlot plotWeekly;
        private TabPage tabLaps;
        private DataGridView dgvLaps;
        private TabPage tabGpsRoute;
        private SplitContainer splitGps;
        private FormsPlot plotGpsMap;
        private FormsPlot plotElevation;
    }
}






