// ============================================================================
// File:        RaceRegistrationHelper.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/31/2026
// Description: Manages one-way race registration locking, grid row highlighting
//              for registered races, and race website URL normalization/launch.
// ============================================================================

using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SpartanMetrics {

    /// <summary>
    /// Provides helper methods for enforcing one-way race registration toggles,
    /// highlighting registered races in <see cref="AddRaceForm"/>, and opening race websites.
    /// </summary>
    internal static class RaceRegistrationHelper {

        /// <summary>
        /// Applies the one-way registration lock state to the <see cref="CheckBox"/> control
        /// so an already-registered race cannot be untoggled.
        /// </summary>
        /// <param name="chkRegistered">The registration toggle checkbox.</param>
        /// <param name="isAlreadyRegistered">Whether the race is already persisted as registered.</param>
        public static void ApplyRegistrationToggleState(CheckBox chkRegistered, bool isAlreadyRegistered) {
            if(chkRegistered == null)
                return;

            if(isAlreadyRegistered) {
                chkRegistered.Checked = true;
                chkRegistered.Enabled = false;
                chkRegistered.Text = "Registered (Locked)";
                chkRegistered.ForeColor = Color.FromArgb(5, 150, 105);
            }
            else {
                chkRegistered.Enabled = true;
                chkRegistered.Checked = false;
                chkRegistered.Text = "Registered";
                chkRegistered.ForeColor = SystemColors.ControlText;
            }
        }

        /// <summary>
        /// Computes the final registration state, preserving <c>true</c> if the race was
        /// already registered so registration can never be reverted.
        /// </summary>
        /// <param name="existingRace">The existing <see cref="TargetRaceEntry"/> being edited, if any.</param>
        /// <param name="isNewEntry">Whether a new race entry is being created.</param>
        /// <param name="checkboxChecked">The current checked state of the registration toggle.</param>
        /// <returns><c>true</c> if registered; otherwise, <c>false</c>.</returns>
        public static bool ResolveRegisteredFlag(TargetRaceEntry? existingRace, bool isNewEntry, bool checkboxChecked) {
            if(!isNewEntry && existingRace != null && existingRace.IsRegistered)
                return true;

            return checkboxChecked;
        }

        /// <summary>
        /// Highlights a <see cref="DataGridViewRow"/> when the race is registered.
        /// </summary>
        /// <param name="row">The grid row to style.</param>
        /// <param name="isRegistered">Whether the row represents a registered race.</param>
        /// <param name="cardBg">The active theme card background color.</param>
        /// <param name="textFg">The active theme foreground text color.</param>
        public static void StyleRaceGridRow(DataGridViewRow row, bool isRegistered, Color cardBg, Color textFg) {
            if(row == null || !isRegistered)
                return;

            bool darkBg = cardBg.GetBrightness() < 0.45f;
            Color highlightBg = darkBg ? Color.FromArgb(20, 83, 45) : Color.FromArgb(209, 250, 229);
            Color highlightFg = darkBg ? Color.FromArgb(167, 243, 208) : Color.FromArgb(6, 78, 59);
            row.DefaultCellStyle.BackColor = highlightBg;
            row.DefaultCellStyle.ForeColor = highlightFg;
            row.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        }

        /// <summary>
        /// Normalizes a race website URL by trimming whitespace and prepending <c>https://</c> if needed.
        /// </summary>
        /// <param name="rawUrl">The raw website text entered by the user.</param>
        /// <returns>A normalized URL string, or empty string when blank.</returns>
        public static string NormalizeWebsiteUrl(string? rawUrl) {
            if(string.IsNullOrWhiteSpace(rawUrl))
                return string.Empty;

            string trimmed = rawUrl.Trim();

            if(!trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
               !trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return "https://" + trimmed;

            return trimmed;
        }

        /// <summary>
        /// Launches the specified race website URL in the user's default browser.
        /// </summary>
        /// <param name="owner">The parent form for any validation message.</param>
        /// <param name="rawUrl">The website URL to open.</param>
        public static void OpenRaceWebsite(IWin32Window owner, string? rawUrl) {
            string url = NormalizeWebsiteUrl(rawUrl);

            if(string.IsNullOrEmpty(url)) {
                MessageBox.Show(owner, "Enter a race website URL first.", "Race Website", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch(Exception ex) {
                MessageBox.Show(owner, $"Unable to open website: {ex.Message}", "Race Website", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    
        /// <summary>
        /// Gets the calendar grid pill background color for a target race,
        /// distinguishing registered races in emerald green from unregistered races in crimson.
        /// </summary>
        /// <param name="race">The <see cref="TargetRaceEntry"/> to style.</param>
        /// <returns>The badge <see cref="Color"/> for the monthly calendar grid.</returns>
        public static Color GetCalendarRacePillColor(TargetRaceEntry? race) {
            if(race != null && race.IsRegistered)
                return Color.FromArgb(5, 150, 105);

            return Color.FromArgb(225, 29, 72);
        }

        /// <summary>
        /// Formats the monthly calendar pill text for a target race,
        /// prefixing registered races with a checkmark.
        /// </summary>
        /// <param name="race">The <see cref="TargetRaceEntry"/> to format.</param>
        /// <returns>A formatted badge string for the calendar grid.</returns>
        public static string FormatCalendarRacePillText(TargetRaceEntry? race) {
            if(race == null)
                return string.Empty;

            return race.IsRegistered ? $"✓ Race: {race.Name}" : $"Race: {race.Name}";
        }

        /// <summary>
        /// Formats the daily agenda title line for a target race,
        /// distinguishing registered races from planned target races.
        /// </summary>
        /// <param name="race">The <see cref="TargetRaceEntry"/> to format.</param>
        /// <returns>A formatted agenda summary string.</returns>
        public static string FormatCalendarRaceAgendaText(TargetRaceEntry? race) {
            if(race == null)
                return string.Empty;

            return race.IsRegistered ? $"✓ Registered Race: {race.Name}" : $"Target Race: {race.Name}";
        }
    
        /// <summary>
        /// Updates the enabled state of Add, Update, and Remove buttons so
        /// <c>+ Add Race</c> is disabled while an existing race is selected.
        /// </summary>
        /// <param name="btnAdd">The Add Race button.</param>
        /// <param name="btnUpd">The Update button.</param>
        /// <param name="btnRem">The Remove button.</param>
        /// <param name="hasSelectedRace">True when an existing race row is selected for editing.</param>
        /// <param name="hasRaceName">True when the Race Name input is non-empty.</param>
        /// <param name="hasEdits">True when the user modified fields on the selected race.</param>
        public static void SyncEditorActionButtons(
            Button btnAdd,
            Button btnUpd,
            Button btnRem,
            bool hasSelectedRace,
            bool hasRaceName,
            bool hasEdits) {
            btnAdd.Enabled = !hasSelectedRace && hasRaceName;
            btnUpd.Enabled = hasSelectedRace && hasEdits && hasRaceName;
            btnRem.Enabled = hasSelectedRace;
            btnAdd.Invalidate();
            btnUpd.Invalidate();
            btnRem.Invalidate();
        }
    
        /// <summary>
        /// Converts a stored swim mileage value into rounded yards (Imperial) or meters (Metric)
        /// for display in editor inputs and grid cells.
        /// </summary>
        /// <param name="rawSwimMiles">The stored swim distance in miles (or legacy raw yards/meters if &gt; 50).</param>
        /// <param name="isMetric">True for meters; false for yards.</param>
        /// <returns>The rounded swim distance in yards or meters.</returns>
        public static double GetSwimDisplayValue(double rawSwimMiles, bool isMetric) {
            if(rawSwimMiles <= 0)
                return 0;

            if(rawSwimMiles > 50.0)
                return Math.Round(rawSwimMiles);

            double factor = isMetric ? 1609.344 : 1760.0;
            return Math.Round(rawSwimMiles * factor);
        }

        /// <summary>
        /// Formats the <c>Distance</c> column text for a <see cref="TargetRaceEntry"/>,
        /// displaying <c>&lt;swim&gt;/&lt;bike&gt;/&lt;run&gt;</c> for Triathlon and
        /// <c>&lt;run1&gt;/&lt;bike&gt;/&lt;run2&gt;</c> for Duathlon.
        /// </summary>
        /// <param name="race">The target race entry.</param>
        /// <param name="isMetric">True for Metric units; false for Imperial units.</param>
        /// <returns>A formatted distance string for the race schedule table.</returns>
        public static string FormatRaceGridDistance(TargetRaceEntry race, bool isMetric) {
            if(race == null)
                return "--";

            if(!string.IsNullOrEmpty(race.FixedTimeDiscipline))
                return "Fixed Time";

            double f = isMetric ? 1.609344 : 1.0;
            string u = isMetric ? "km" : "mi";
            string swimU = isMetric ? "m" : "yd";

            if(string.Equals(race.Sport, "Triathlon", StringComparison.OrdinalIgnoreCase)) {
                double swim = GetSwimDisplayValue(race.SwimMiles, isMetric);
                return $"{swim:F0} {swimU} / {race.BikeMiles * f:F1} {u} / {race.RunMiles * f:F1} {u}";
            }

            if(string.Equals(race.Sport, "Duathlon", StringComparison.OrdinalIgnoreCase)) {
                double r1 = race.Run2Miles > 0 ? race.RunMiles : (race.RunMiles > 0 ? race.RunMiles / 2.0 : 0);
                double r2 = race.Run2Miles > 0 ? race.Run2Miles : (race.RunMiles > 0 ? race.RunMiles / 2.0 : 0);
                return $"{r1 * f:F1} {u} / {race.BikeMiles * f:F1} {u} / {r2 * f:F1} {u}";
            }

            if(string.Equals(race.Sport, "Aquathlon", StringComparison.OrdinalIgnoreCase)) {
                double swim = GetSwimDisplayValue(race.SwimMiles, isMetric);
                return $"{swim:F0} {swimU} / {race.RunMiles * f:F1} {u}";
            }

            if(string.Equals(race.Sport, "Swim", StringComparison.OrdinalIgnoreCase) && race.DistanceMiles > 0) {
                double swim = GetSwimDisplayValue(race.DistanceMiles, isMetric);
                return $"{swim:F0} {swimU}";
            }

            return race.DistanceMiles > 0 ? $"{race.DistanceMiles * f:F2} {u}" : "--";
        }
    
        /// <summary>
        /// Sorts a sequence of <see cref="TargetRaceEntry"/> records by the specified
        /// grid column name and direction, using chronological and numeric comparisons
        /// for <c>Date</c> and <c>Distance</c>.
        /// </summary>
        /// <param name="races">The filtered target races to sort.</param>
        /// <param name="columnName">The clicked <see cref="DataGridViewColumn.Name"/>.</param>
        /// <param name="ascending">True for ascending order; false for descending order.</param>
        /// <returns>A sorted list of <see cref="TargetRaceEntry"/> items.</returns>
                public static System.Collections.Generic.List<TargetRaceEntry> SortRaceEntries(
            System.Collections.Generic.IEnumerable<TargetRaceEntry> races,
            string? columnName,
            bool ascending) {
            if(races == null)
                return new System.Collections.Generic.List<TargetRaceEntry>();

            string col = columnName is "Event" or "Date" or "Status" ? columnName : "Date";
            System.Linq.IOrderedEnumerable<TargetRaceEntry> ordered = col switch {
                "Event" => ascending
                    ? System.Linq.Enumerable.OrderBy(races, r => r.Sport, StringComparer.OrdinalIgnoreCase)
                    : System.Linq.Enumerable.OrderByDescending(races, r => r.Sport, StringComparer.OrdinalIgnoreCase),
                "Status" => ascending
                    ? System.Linq.Enumerable.OrderBy(races, r => r.IsRegistered ? 0 : 1)
                    : System.Linq.Enumerable.OrderByDescending(races, r => r.IsRegistered ? 0 : 1),
                _ => ascending
                    ? System.Linq.Enumerable.OrderBy(races, r => r.RaceDate.Date)
                    : System.Linq.Enumerable.OrderByDescending(races, r => r.RaceDate.Date)
            };

            return System.Linq.Enumerable.ToList(
                System.Linq.Enumerable.ThenBy(ordered, r => r.RaceDate.Date));
        }
    }
}