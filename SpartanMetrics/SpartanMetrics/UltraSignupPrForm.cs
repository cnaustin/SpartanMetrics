// ============================================================================
// File:        UltraSignupPrForm.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Provides UltraSignupPrForm and UltraSignupWebViewDialogForm to
//              search, capture, cache, and display official UltraSignup race
//              finishes and computed Personal Records across distance and
//              fixed-time categories, styled with the active ThemePalette.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-23   Christina Austin  Initial UltraSignup Official PRs dashboard
//                                and embedded WebView2 fallback capture form.
// 2026-12-23   Christina Austin  Wired directly to ThemePalette properties
//                                (FormBg, CardBg, HeaderBg, PrimaryAccent,
//                                UseDarkTitleBar) and completed XML comments.
// ============================================================================
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Displays official UltraSignup race finishes and computed Personal Records (PRs)
    /// across standard trail/ultra distances and fixed-time events, supporting direct lookup,
    /// embedded WebView2 login/page capture, and local JSON caching.
    /// </summary>
    internal sealed class UltraSignupPrForm : Form {

        /// <summary>
        /// Sets a Desktop Window Manager (DWM) attribute to enable dark title bars when Dark Mode is active.
        /// </summary>
        /// <param name="hwnd">The handle to the window for which the attribute value is to be set.</param>
        /// <param name="attr">A flag describing which value to set.</param>
        /// <param name="attrValue">A pointer to an object containing the attribute value to set.</param>
        /// <param name="attrSize">The size, in bytes, of the attribute value.</param>
        /// <returns>Zero (<c>S_OK</c>) on success; otherwise an <c>HRESULT</c> error code.</returns>
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const double MilesToKm = 1.609344;

        private readonly ThemePalette activePalette;
        private readonly bool isMetric;
        private readonly string initialDefaultName;

        private readonly TextBox txtFirstName = new();
        private readonly TextBox txtLastName = new();
        private readonly TextBox txtParticipantUrl = new();
        private readonly ComboBox cmbProfileFilter = new();
        private readonly Button btnSearch = new();
        private readonly Button btnLoadUrl = new();
        private readonly Button btnWebViewCapture = new();
        private readonly Button btnClearCache = new();
        private readonly Label lblStatus = new();
        private readonly Label lblSummary = new();
        private readonly DataGridView dgvPrSummary = new();
        private readonly DataGridView dgvRaceHistory = new();

        private UltraSignupCacheStore cacheStore = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="UltraSignupPrForm"/> class.
        /// </summary>
        /// <param name="appIcon">The application icon displayed in the window title bar.</param>
        /// <param name="palette">The active <see cref="ThemePalette"/> applied to all controls.</param>
        /// <param name="useMetric"><c>true</c> to display distances and paces in metric units; <c>false</c> for imperial.</param>
        /// <param name="defaultRunnerName">Optional runner full name used to pre-populate the search fields.</param>
        public UltraSignupPrForm(Icon? appIcon, ThemePalette palette, bool useMetric, string? defaultRunnerName = null) {
            activePalette = palette;
            isMetric = useMetric;
            initialDefaultName = defaultRunnerName?.Trim() ?? string.Empty;

            if(appIcon != null)
                Icon = appIcon;

            Text = "UltraSignup Official Personal Records (PRs)";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(980, 660);
            Size = new Size(1160, 760);

            InitializeLayout();
            ApplyTheme();
            PopulateDefaultName();
            LoadCachedResults();
        }

        /// <summary>
        /// Applies the dark or light DWM title bar attribute when the window handle is created.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            int useDarkMode = activePalette.UseDarkTitleBar ? 1 : 0;
            DwmSetWindowAttribute(Handle, 20, ref useDarkMode, sizeof(int));
        }

        /// <summary>
        /// Builds the search toolbar, summary banner, PR summary grid, and full race history grid.
        /// </summary>
        private void InitializeLayout() {
            var rootLayout = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12),
                BackColor = activePalette.FormBg
            };

            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 56f));

            // Row 0: Search & WebView2 Capture Bar
            var topPanel = new FlowLayoutPanel {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(4),
                BackColor = activePalette.FormBg
            };

            var lblFirst = new Label { Text = "First Name:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) };
            txtFirstName.Width = 130;
            txtFirstName.Margin = new Padding(0, 4, 10, 4);

            var lblLast = new Label { Text = "Last Name:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) };
            txtLastName.Width = 140;
            txtLastName.Margin = new Padding(0, 4, 10, 4);

            btnSearch.Text = "Fetch UltraSignup PRs";
            btnSearch.AutoSize = true;
            btnSearch.Padding = new Padding(8, 3, 8, 3);
            btnSearch.Margin = new Padding(0, 3, 14, 3);
            btnSearch.Click += async (_, _) => await SearchByNameAsync();

            var lblUrl = new Label { Text = "Participant URL / ID:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) };
            txtParticipantUrl.Width = 220;
            txtParticipantUrl.PlaceholderText = "https://ultrasignup.com...";
            txtParticipantUrl.Margin = new Padding(0, 4, 6, 4);

            btnLoadUrl.Text = "Open URL in Browser";
            btnLoadUrl.AutoSize = true;
            btnLoadUrl.Padding = new Padding(8, 3, 8, 3);
            btnLoadUrl.Margin = new Padding(0, 3, 10, 3);
            btnLoadUrl.Click += (_, _) => OpenParticipantUrlInBrowser();

            btnWebViewCapture.Text = "Login / Capture via Browser...";
            btnWebViewCapture.AutoSize = true;
            btnWebViewCapture.Padding = new Padding(8, 3, 8, 3);
            btnWebViewCapture.Margin = new Padding(0, 3, 10, 3);
            btnWebViewCapture.Click += (_, _) => OpenWebViewCaptureDialog();

            var lblProfile = new Label { Text = "Runner Profile:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) };
            cmbProfileFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfileFilter.Width = 180;
            cmbProfileFilter.Margin = new Padding(0, 4, 10, 4);
            cmbProfileFilter.SelectedIndexChanged += (_, _) => {
                cacheStore.SelectedRunnerProfile = cmbProfileFilter.SelectedItem as string ?? string.Empty;
                UltraSignupClient.SaveCache(cacheStore);
                RefreshDisplayedTables();
            };

            btnClearCache.Text = "Clear Saved";
            btnClearCache.AutoSize = true;
            btnClearCache.Padding = new Padding(6, 3, 6, 3);
            btnClearCache.Margin = new Padding(0, 3, 10, 3);
            btnClearCache.Click += (_, _) => ClearSavedCache();

            string helpBody =
            "1. FETCHING OFFICIAL ULTRASIGNUP RESULTS\r\n" +
            "• Enter your First Name and Last Name, then click Fetch UltraSignup PRs to import your official race finishes and category PRs.\r\n" +
            "• If multiple runners share your name, select your profile from the Runner Profile dropdown.\r\n\r\n" +
            "2. BROWSER CAPTURE & DIRECT URL\r\n" +
            "• Click Login / Capture via Browser... to sign into UltraSignup or capture results directly from your runner results page.\r\n" +
            "• Paste a participant URL or ID into Participant URL / ID and click Open URL in Browser to verify official standings.\r\n\r\n" +
            "3. EXAMPLES\r\n" +
            "• Standard Distance & Timed PRs: Inspect the top table for your fastest official 50K, 50 Mile, 100K, 100 Mile, or furthest 6/12/24-hour fixed-time distance.\r\n" +
            "• Race History Audit: Sort or review the bottom table to verify official finish times, overall/gender placements, and UltraSignup rank percentages.";
            Button btnHelp = FormHelpDialog.CreateHelpButton(this, activePalette, "UltraSignup Official PRs — Guide & Examples", "HOW TO USE ULTRASIGNUP PERSONAL RECORDS", helpBody);
            btnHelp.Margin = new Padding(0, 3, 0, 3);

            topPanel.Controls.AddRange(new Control[] {
                    lblFirst, txtFirstName,
                    lblLast, txtLastName,
                    btnSearch,
                    lblUrl, txtParticipantUrl, btnLoadUrl,
                    btnWebViewCapture,
                    lblProfile, cmbProfileFilter,
                    btnClearCache, btnHelp
            });
            FormHelpDialog.ApplyToForm(this, activePalette);

            // Row 1: Status & Summary Strip
            var statusPanel = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(4, 2, 4, 6),
                BackColor = activePalette.FormBg
            };
            statusPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            statusPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = activePalette.MutedFg;
            lblStatus.Text = "Enter your name or open the browser capture dialog to import UltraSignup race results.";

            // Inside InitializeLayout():
            rootLayout.BackColor = activePalette.FormBg;
            topPanel.BackColor = activePalette.FormBg;
            statusPanel.BackColor = activePalette.FormBg;

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = activePalette.MutedFg;
            lblStatus.Text = "Enter your name or open the browser capture dialog to import UltraSignup race results.";

            lblSummary.AutoSize = true;
            lblSummary.Dock = DockStyle.Right;
            lblSummary.ForeColor = activePalette.TextFg;
            lblSummary.Font = new Font(Font, System.Drawing.FontStyle.Bold);
            lblSummary.Text = "0 Official Finishes | 0 PR Categories";

            lblSummary.AutoSize = true;
            lblSummary.Dock = DockStyle.Right;
            lblSummary.ForeColor = activePalette.TextFg;
            lblSummary.Font = new Font(Font, System.Drawing.FontStyle.Bold);
            lblSummary.Text = "0 Official Finishes | 0 PR Categories";
            statusPanel.Controls.Add(lblStatus, 0, 0);
            FormHelpDialog.ApplyToForm(this);
            statusPanel.Controls.Add(lblSummary, 1, 0);
            FormHelpDialog.ApplyToForm(this);
            // Row 2: Personal Records Summary Group
            var grpPrs = new GroupBox {
                Text = "Official Personal Records (Fastest Finish per Distance / Furthest Fixed-Time Effort)",
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                BackColor = activePalette.CardBg,
                ForeColor = activePalette.TextFg
            };
            ConfigureGrid(dgvPrSummary);
            grpPrs.Controls.Add(dgvPrSummary);
            FormHelpDialog.ApplyToForm(this);
            // Row 3: All Official Finishes Group
            var grpHistory = new GroupBox {
                Text = "All Official UltraSignup Finishes",
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                BackColor = activePalette.CardBg,
                ForeColor = activePalette.TextFg
            };
            ConfigureGrid(dgvRaceHistory);
            grpHistory.Controls.Add(dgvRaceHistory);
            FormHelpDialog.ApplyToForm(this);
            rootLayout.Controls.Add(topPanel, 0, 0);
            FormHelpDialog.ApplyToForm(this);
            rootLayout.Controls.Add(statusPanel, 0, 1);
            FormHelpDialog.ApplyToForm(this);
            rootLayout.Controls.Add(grpPrs, 0, 2);
            FormHelpDialog.ApplyToForm(this);
            rootLayout.Controls.Add(grpHistory, 0, 3);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(rootLayout);
            FormHelpDialog.ApplyToForm(this);
        }

        /// <summary>
        /// Configures common read-only, full-row-select behavior for a .
        /// The grid control to configure.
        /// </summary>
        private static void ConfigureGrid(DataGridView grid) {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
        }

        /// <summary>
        /// Applies the active <see cref="ThemePalette"/> colors to the form, inputs, buttons, and grids.
        /// </summary>
        private void ApplyTheme() {
            BackColor = activePalette.FormBg;
            ForeColor = activePalette.TextFg;

            foreach(Control ctrl in Controls)
                ApplyThemeRecursive(ctrl);

            StyleGrid(dgvPrSummary);
            StyleGrid(dgvRaceHistory);
        }

        /// <summary>
        /// Recursively applies <see cref="activePalette"/> colors to child controls.
        /// </summary>
        /// <param name="control">The root control to theme.</param>
        private void ApplyThemeRecursive(Control control) {
            if(control is TextBox or ComboBox) {
                control.BackColor = activePalette.ControlBg;
                control.ForeColor = activePalette.TextFg;
            }
            else if(control is Button helpBtn && helpBtn.Text.Contains("Help"))
                FormHelpDialog.StyleDialogButton(helpBtn, activePalette);
            else if(control is Button btn) {
                if(btn.Text.Contains("Help")) {
                    FormHelpDialog.StyleDialogButton(btn, activePalette);
                    return;
                }
                bool isPrimary = btn == btnSearch;
                Color bg = isPrimary ? activePalette.PrimaryAccent : activePalette.SecondaryAccent;
                btn.BackColor = bg;
                btn.ForeColor = bg.GetBrightness() > 0.65f ? Color.FromArgb(20, 20, 20) : Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Cursor = Cursors.Hand;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = activePalette.GridColor;
            }
            else if(control is GroupBox grp) {
                grp.BackColor = activePalette.CardBg;
                grp.ForeColor = activePalette.TextFg;
            }
            else if(control is Label lbl)
                lbl.ForeColor = lbl == lblStatus ? activePalette.MutedFg : activePalette.TextFg;

            foreach(Control child in control.Controls)
                ApplyThemeRecursive(child);
        }

        /// <summary>
        /// Applies header, row, and selection styling from <see cref="activePalette"/> to a <see cref="DataGridView"/>.
        /// </summary>
        /// <param name="grid">The grid control to style.</param>
        private void StyleGrid(DataGridView grid) {
            grid.BackgroundColor = activePalette.CardBg;
            grid.GridColor = activePalette.GridColor;
            grid.DefaultCellStyle.BackColor = activePalette.CardBg;
            grid.DefaultCellStyle.ForeColor = activePalette.TextFg;
            grid.DefaultCellStyle.SelectionBackColor = activePalette.SelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = activePalette.WhiteSelectionText ? Color.White : Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = activePalette.AltRowBg;
            grid.ColumnHeadersDefaultCellStyle.BackColor = activePalette.HeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = activePalette.HeaderBg.GetBrightness() > 0.6f
            ? Color.FromArgb(24, 24, 24)
            : Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(Font, System.Drawing.FontStyle.Bold);
        }

        /// <summary>
        /// Splits  into first and last name text boxes when available.
        /// </summary>
        private void PopulateDefaultName() {
            if(string.IsNullOrWhiteSpace(initialDefaultName))
                return;

            string[] parts = initialDefaultName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if(parts.Length >= 1)
                txtFirstName.Text = parts[0];

            if(parts.Length >= 2)
                txtLastName.Text = string.Join(" ", parts.Skip(1));
        }

        /// <summary>
        /// Loads cached UltraSignup results from disk and binds them to the UI.
        /// </summary>
        private void LoadCachedResults() {
            cacheStore = UltraSignupClient.LoadCache();

            if(!string.IsNullOrWhiteSpace(cacheStore.FirstName) && string.IsNullOrWhiteSpace(txtFirstName.Text))
                txtFirstName.Text = cacheStore.FirstName;

            if(!string.IsNullOrWhiteSpace(cacheStore.LastName) && string.IsNullOrWhiteSpace(txtLastName.Text))
                txtLastName.Text = cacheStore.LastName;

            RebuildProfileDropdown();
            RefreshDisplayedTables();

            if(cacheStore.Results.Count > 0)
                lblStatus.Text = $"Loaded {cacheStore.Results.Count} cached UltraSignup results (Last synced: {cacheStore.LastSyncedUtc.ToLocalTime():g}).";
        }

        /// <summary>
        /// Populates the runner profile filter dropdown from distinct profile labels in .
        /// </summary>
        private void RebuildProfileDropdown() {
            string? previousSelection = cmbProfileFilter.SelectedItem as string;

            if(string.IsNullOrWhiteSpace(previousSelection))
                previousSelection = cacheStore.SelectedRunnerProfile;

            cmbProfileFilter.Items.Clear();
            cmbProfileFilter.Items.Add("All Runner Profiles");
            List<string> profiles = cacheStore.Results.Select(r => r.RunnerProfile)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(p => p)
            .ToList();

            foreach(string profile in profiles)
                cmbProfileFilter.Items.Add(profile);

            if(!string.IsNullOrEmpty(previousSelection) && cmbProfileFilter.Items.Contains(previousSelection))
                cmbProfileFilter.SelectedItem = previousSelection;
            else
                cmbProfileFilter.SelectedIndex = 0;
        }

        /// <summary>
        /// Filters cached results by the selected runner profile and refreshes both DataGridViews.
        /// </summary>
        private void RefreshDisplayedTables() {
            string? selectedProfile = cmbProfileFilter.SelectedItem as string;
            List<UltraSignupRaceResult> scopedResults = string.IsNullOrEmpty(selectedProfile) || selectedProfile == "All Runner Profiles"
            ? cacheStore.Results.ToList()
            : cacheStore.Results
            .Where(r => string.Equals(r.RunnerProfile, selectedProfile, StringComparison.OrdinalIgnoreCase))
            .ToList();
            double distFactor = isMetric ? MilesToKm : 1.0;
            string distUnit = isMetric ? "km" : "mi";
            string paceUnit = isMetric ? "/km" : "/mi";
            // 1. Populate Personal Records Summary Grid
            List<UltraSignupPrRecord> prs = UltraSignupClient.ComputePersonalRecords(scopedResults);
            var prRows = prs.Select(pr => {
                UltraSignupRaceResult r = pr.BestRace;
                string paceDisplay = r.DistanceMiles > 0 && r.FinishTime.TotalMinutes > 0
                ? $"{DashboardLogic.FormatPaceMinutes(r.FinishTime.TotalMinutes / (r.DistanceMiles * distFactor))} {paceUnit}"
                : "--";
                string recordValue = r.IsFixedTimeEvent && r.DistanceMiles > 0
                ? $"{r.DistanceMiles * distFactor:F2} {distUnit} ({r.FormattedFinishTime})"
                : r.FormattedFinishTime;
                return new {
                    Distance = pr.Category,
                    OfficialPR = recordValue,
                    AvgPace = paceDisplay,
                    Event = r.EventName,
                    Date = r.RaceDate > DateTime.MinValue ? r.RaceDate.ToString("MM/dd/yyyy") : "--",
                    Place = string.IsNullOrEmpty(r.OverallPlace) ? "--" : r.OverallPlace,
                    Rank = r.RankPercent > 0 ? $"{r.RankPercent:F1}%" : "--",
                    Finishes = pr.FinishCount
                };
            }).ToList();
            dgvPrSummary.DataSource = null;
            dgvPrSummary.DataSource = prRows;
            // 2. Populate Full Official Race History Grid
            var historyRows = scopedResults
            .OrderByDescending(r => r.RaceDate)
            .Select(r => {
                string paceDisplay = r.DistanceMiles > 0 && r.FinishTime.TotalMinutes > 0
                ? $"{DashboardLogic.FormatPaceMinutes(r.FinishTime.TotalMinutes / (r.DistanceMiles * distFactor))} {paceUnit}"
                : "--";
                string distDisplay = r.DistanceMiles > 0
                ? $"{r.DistanceMiles * distFactor:F2} {distUnit}"
                : "--";
                return new {
                    Date = r.RaceDate > DateTime.MinValue ? r.RaceDate.ToString("MM/dd/yyyy") : "--",
                    Event = r.EventName,
                    Category = r.DistanceCategory,
                    Distance = distDisplay,
                    OfficialTime = r.FormattedFinishTime,
                    AvgPace = paceDisplay,
                    Overall = string.IsNullOrEmpty(r.OverallPlace) ? "--" : r.OverallPlace,
                    Gender = string.IsNullOrEmpty(r.GenderPlace) ? "--" : r.GenderPlace,
                    Rank = r.RankPercent > 0 ? $"{r.RankPercent:F1}%" : "--",
                    Profile = r.RunnerProfile
                };
            }).ToList();
            dgvRaceHistory.DataSource = null;
            dgvRaceHistory.DataSource = historyRows;
            lblSummary.Text = $"{scopedResults.Count} Official Finishes | {prs.Count} PR Categories";
        }

        /// <summary>
        /// Queries UltraSignup directly by first and last name, falling back to browser capture if blocked.
        /// A  representing the asynchronous lookup operation.
        /// </summary>
        private async Task SearchByNameAsync() {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();

            if(string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last)) {
                MessageBox.Show(
                    this,
                    "Please enter both a First Name and Last Name before searching UltraSignup.",
                    "Missing Runner Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            SetBusyState(true, $"Searching UltraSignup for {first} {last}...");
            try {
                List<UltraSignupRaceResult> fetched = await UltraSignupClient.FetchResultsByNameAsync(first, last);

                if(fetched.Count == 0) {
                    lblStatus.Text = "No direct results returned (UltraSignup may require browser verification).";
                    DialogResult choice = MessageBox.Show(
                        this,
                        $"No official finishes were returned directly for {first} {last}.\n\n" +
                        "UltraSignup often requires browser session cookies or disambiguation when multiple runners share a name. " +
                        "Would you like to open the built-in browser window to select your runner page and capture results?",
                        "Open Browser Capture?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if(choice == DialogResult.Yes)
                        OpenWebViewCaptureDialog();
                    return;
                }

                MergeAndPersistResults(fetched, first, last);
                lblStatus.Text = $"Successfully fetched {fetched.Count} official finishes for {first} {last}.";
            }
            catch(Exception ex) {
                lblStatus.Text = $"Direct lookup failed: {ex.Message}";
                MessageBox.Show(
                    this,
                    $"Unable to fetch UltraSignup results directly:\n{ex.Message}\n\nTry 'Login / Capture via Browser...' instead.",
                    "UltraSignup Lookup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally {
                SetBusyState(false);
            }
        }

        /// <summary>
        /// Opens a pasted UltraSignup participant URL or numeric participant ID in the embedded WebView2 capture dialog.
        /// </summary>
        private void OpenParticipantUrlInBrowser() {
            string rawInput = txtParticipantUrl.Text.Trim();

            if(string.IsNullOrWhiteSpace(rawInput)) {
                MessageBox.Show(
                    this,
                    "Paste an UltraSignup participant URL (or numeric participant ID) first.",
                    "Missing URL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string normalizedUrl = NormalizeParticipantUrl(rawInput);
            txtParticipantUrl.Text = normalizedUrl;
            OpenWebViewCaptureDialog(normalizedUrl);
        }

        /// <summary>
        /// Normalizes a numeric participant ID or partial URL into a full UltraSignup participant URL.
        /// A full URL, relative path, or numeric UltraSignup participant ID.
        /// An absolute HTTPS UltraSignup URL.
        /// </summary>
        private static string NormalizeParticipantUrl(string input) {
            if(input.All(char.IsDigit))
                return $"ultrasignup.com{input}";

            if(input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    input.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return input;

            return $"ultrasignup.com{input.TrimStart('/')}";
        }

        /// <summary>
        /// Opens the embedded WebView2 capture dialog so the user can sign in or browse to their UltraSignup results page.
        /// Optional URL to open instead of the search/participant URL.
        /// </summary>
        private void OpenWebViewCaptureDialog(string? overrideUrl = null) {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string defaultRunner = $"{first} {last}".Trim();
            string startUrl = !string.IsNullOrWhiteSpace(overrideUrl)
            ? overrideUrl
            : !string.IsNullOrWhiteSpace(txtParticipantUrl.Text)

            ? NormalizeParticipantUrl(txtParticipantUrl.Text.Trim())
            : UltraSignupClient.BuildParticipantSearchUrl(first, last);
            using var dialog = new UltraSignupWebViewDialogForm(Icon, activePalette, startUrl, defaultRunner);

            if(dialog.ShowDialog(this) == DialogResult.OK && dialog.CapturedResults.Count > 0) {
                MergeAndPersistResults(dialog.CapturedResults, first, last);
                lblStatus.Text = $"Captured {dialog.CapturedResults.Count} official finishes from embedded browser.";
            }
        }

        /// <summary>
        /// Merges newly fetched results with existing cached results (deduplicating by event, date, and finish time) and saves to disk.
        /// Newly parsed  records.
        /// First name to persist in the cache metadata.
        /// Last name to persist in the cache metadata.
        /// </summary>
        private void MergeAndPersistResults(List<UltraSignupRaceResult> incoming, string firstName, string lastName) {
            var existingKeys = new HashSet<string>(
                cacheStore.Results.Select(BuildResultKey),
                StringComparer.OrdinalIgnoreCase);

            foreach(UltraSignupRaceResult item in incoming) {
                string key = BuildResultKey(item);

                if(existingKeys.Add(key))
                    cacheStore.Results.Add(item);
            }

            cacheStore.FirstName = firstName;
            cacheStore.LastName = lastName;
            cacheStore.SelectedRunnerProfile = cmbProfileFilter.SelectedItem as string ?? string.Empty;
            cacheStore.LastSyncedUtc = DateTime.UtcNow;
            UltraSignupClient.SaveCache(cacheStore);
            RebuildProfileDropdown();
            RefreshDisplayedTables();
        }

        /// <summary>
        /// Builds a unique deduplication key for an .
        /// The race result record.
        /// A normalized composite key string.
        /// </summary>
        private static string BuildResultKey(UltraSignupRaceResult r) =>
        $"{r.RaceDate:yyyy-MM-dd}|{r.EventName.Trim()}|{r.DistanceCategory.Trim()}|{r.FormattedFinishTime.Trim()}";

        /// <summary>
        /// Clears all saved UltraSignup results from memory and local disk cache after user confirmation.
        /// </summary>
        private void ClearSavedCache() {
            if(cacheStore.Results.Count == 0)
                return;

            DialogResult confirm = MessageBox.Show(
                this,
                "Clear all locally cached UltraSignup race finishes and PRs?",
                "Confirm Clear Cache",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(confirm != DialogResult.Yes)
                return;

            cacheStore = new UltraSignupCacheStore();
            UltraSignupClient.SaveCache(cacheStore);
            RebuildProfileDropdown();
            RefreshDisplayedTables();
            lblStatus.Text = "Cleared saved UltraSignup cache.";
        }

        /// <summary>
        /// Enables or disables action buttons and updates the status label during async network operations.
        /// true while an operation is running; otherwise false.
        /// Optional status message to display when entering the busy state.
        /// </summary>
        private void SetBusyState(bool isBusy, string? statusMessage = null) {
            btnSearch.Enabled = !isBusy;
            btnLoadUrl.Enabled = !isBusy;
            btnWebViewCapture.Enabled = !isBusy;
            btnClearCache.Enabled = !isBusy;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;

            if(!string.IsNullOrEmpty(statusMessage))
                lblStatus.Text = statusMessage;
        }
    }

    /// <summary>
    /// Embedded WebView2 fallback dialog allowing users to navigate to their UltraSignup participant
    /// or logged-in runner results page and capture rendered HTML and plain text across the main frame and child iframes.
    /// </summary>
    internal sealed class UltraSignupWebViewDialogForm : Form {
        /// <summary>
        /// Sets a Desktop Window Manager (DWM) attribute to enable dark title bars when Dark Mode is active.
        /// The handle to the window for which the attribute value is to be set.
        /// A flag describing which value to set.
        /// A pointer to an object containing the attribute value to set.
        /// The size, in bytes, of the attribute value.
        /// Zero (S_OK) on success; otherwise an HRESULT error code.
        /// </summary>
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly WebView2 webView = new();
        private readonly Label lblStatus = new();
        private readonly Button btnCapture = new();
        private readonly Button btnCancel = new();
        private readonly string initialUrl;
        private readonly string defaultRunnerName;
        private readonly List<CoreWebView2Frame> childFrames = new();

        /// <summary>
        /// Gets the official race results parsed from the rendered WebView2 page.
        /// </summary>
        public List<UltraSignupRaceResult> CapturedResults { get; private set; } = new();

        /// <summary>
        /// Initializes a new instance of the  class.
        /// The application icon displayed in the dialog title bar.
        /// The active  applied to all controls.
        /// The initial UltraSignup URL to load in the embedded browser.
        /// The default runner name used when parsing captured tables.
        /// </summary>
        public UltraSignupWebViewDialogForm(Icon? appIcon, ThemePalette palette, string startUrl, string runnerName) {
            initialUrl = startUrl;
            defaultRunnerName = runnerName;

            if(appIcon != null)
                Icon = appIcon;

            Text = "UltraSignup Browser Capture — Navigate to Your Results Page & Click Capture";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 760);
            MinimumSize = new Size(860, 580);
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            var bottomBar = new Panel {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(12, 8, 12, 8),
                BackColor = palette.PanelBg
            };

            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.ForeColor = palette.PanelTextFg;
            lblStatus.Text = "1. Log in or click your runner profile on UltraSignup   2. Click 'Capture Results' once your race table is visible.";

            btnCapture.Text = "Capture Results";
            btnCapture.Dock = DockStyle.Right;
            btnCapture.Width = 150;
            btnCapture.BackColor = palette.PrimaryAccent;
            btnCapture.ForeColor = palette.PrimaryAccent.GetBrightness() > 0.65f ? Color.FromArgb(20, 20, 20) : Color.White;
            btnCapture.FlatStyle = FlatStyle.Flat;
            btnCapture.FlatAppearance.BorderSize = 0;
            btnCapture.Click += async (_, _) => await CapturePageHtmlAsync();

            var spacer = new Panel { Dock = DockStyle.Right, Width = 8 };

            btnCancel.Text = "Close";
            btnCancel.Dock = DockStyle.Right;
            btnCancel.Width = 90;
            btnCancel.BackColor = palette.ControlBg;
            btnCancel.ForeColor = palette.TextFg;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = palette.GridColor;
            btnCancel.Click += (_, _) => {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            bottomBar.Controls.Add(lblStatus);
            FormHelpDialog.ApplyToForm(this);
            bottomBar.Controls.Add(btnCapture);
            FormHelpDialog.ApplyToForm(this);
            bottomBar.Controls.Add(spacer);
            FormHelpDialog.ApplyToForm(this);
            bottomBar.Controls.Add(btnCancel);
            FormHelpDialog.ApplyToForm(this);
            webView.Dock = DockStyle.Fill;
            Controls.Add(webView);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(bottomBar);
            FormHelpDialog.ApplyToForm(this);
            Load += async (s, e) => await InitializeBrowserAsync();
            HandleCreated += (s, e) => {
                int useDarkMode = palette.UseDarkTitleBar ? 1 : 0;
                DwmSetWindowAttribute(Handle, 20, ref useDarkMode, sizeof(int));
            };
        }

        /// <summary>
        /// Initializes the embedded WebView2 runtime, tracks child iframes, and navigates to <see cref="initialUrl"/>.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous browser initialization.</returns>
        private async Task InitializeBrowserAsync() {
            try {
                await webView.EnsureCoreWebView2Async();
                webView.CoreWebView2.FrameCreated += (s, args) => {
                    CoreWebView2Frame frame = args.Frame;
                    childFrames.Add(frame);
                    frame.Destroyed += (fs, fe) => childFrames.Remove(frame);
                };
                webView.CoreWebView2.NavigationCompleted += (s, args) => {
                    lblStatus.Text = args.IsSuccess
                    ? $"Loaded: {webView.Source} — Click 'Capture Results' when your finishes table is displayed."
                    : $"Navigation status: {args.WebErrorStatus}. You can still navigate manually in the browser.";
                };
                webView.Source = new Uri(initialUrl);
            }
            catch(Exception ex) {
                lblStatus.Text = $"WebView2 initialization error: {ex.Message}";
                MessageBox.Show(
                    this,
                    $"Could not initialize Microsoft Edge WebView2:\n{ex.Message}",
                    "WebView2 Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Extracts rendered plain text and DOM HTML across the main WebView2 document and all child iframes,
        /// then parses official UltraSignup race results.
        /// A  representing the asynchronous capture and parsing operation.
        /// </summary>
        private async Task CapturePageHtmlAsync() {
            if(webView.CoreWebView2 == null)
                return;

            btnCapture.Enabled = false;
            lblStatus.Text = "Extracting race table from page...";
            try {
                var textChunks = new List<string>();
                string mainTextJson = await webView.CoreWebView2.ExecuteScriptAsync("document.body ? document.body.innerText : ''");
                string mainText = JsonSerializer.Deserialize<string>(mainTextJson) ?? string.Empty;

                if(!string.IsNullOrWhiteSpace(mainText))
                    textChunks.Add(mainText);

                foreach(CoreWebView2Frame frame in childFrames.ToList()) {
                    try {
                        if(frame.IsDestroyed() != 0)
                            continue;
                        string frameTextJson = await frame.ExecuteScriptAsync("document.body ? document.body.innerText : ''");
                        string frameText = JsonSerializer.Deserialize<string>(frameTextJson) ?? string.Empty;

                        if(!string.IsNullOrWhiteSpace(frameText))
                            textChunks.Add(frameText);
                    }
                    catch {
                    }
                }

                List<UltraSignupRaceResult> parsed = UltraSignupClient.ParseRenderedPageText(string.Join("\n", textChunks), defaultRunnerName);

                if(parsed.Count == 0) {
                    string jsonHtml = await webView.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML");
                    string rawHtml = JsonSerializer.Deserialize<string>(jsonHtml) ?? string.Empty;
                    parsed = UltraSignupClient.ParseParticipantHtml(rawHtml, defaultRunnerName);
                }

                CapturedResults = parsed;

                if(CapturedResults.Count == 0) {
                    lblStatus.Text = "No race finishes found on this page yet.";
                    MessageBox.Show(
                        this,
                        "No UltraSignup race finish rows were detected on the current page. Make sure your runner results table is visible, then click 'Capture Results'.",
                        "No Results Detected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    btnCapture.Enabled = true;
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch(Exception ex) {
                lblStatus.Text = $"Capture failed: {ex.Message}";
                btnCapture.Enabled = true;
            }
        }
    }
}

