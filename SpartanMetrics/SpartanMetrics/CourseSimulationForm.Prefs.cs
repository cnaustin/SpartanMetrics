// =============================================================================
// File: CourseSimulationForm.Prefs.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Partial class managing blank initial state on first run and
//              persistence of user-entered values across sessions.
// =============================================================================

using System;
using System.Windows.Forms;

namespace SpartanMetrics {
    /// <summary>
    /// Preference persistence and blank-initial-state partial for <see cref="CourseSimulationForm"/>.
    /// </summary>
    public partial class CourseSimulationForm {
        /// <summary>
        /// Clears the visible text of all numeric input controls so fields start blank.
        /// </summary>
        private void BlankAllNumericFields() {
            isUpdatingControls = true;
            try {
                NumericUpDown[] allBoxes = {
                    numTargetHours, numTargetMinutes, numPaceOrWatts, numFatigueDrift,
                    numStdStopMin, numMajorStopMin, numDayTempC, numNightTempC,
                    numHumidity, numCarbsPerHr, numFluidPerHr, numSodiumPerHr
                };

                foreach(NumericUpDown box in allBoxes) {
                    box.Text = string.Empty;

                    if(box.Controls.Count > 1)
                        box.Controls[1].Text = string.Empty;
                }
            }
            finally { isUpdatingControls = false; }
        }

        /// <summary>
        /// Blanks all numeric fields on startup.
        /// </summary>
        private void ApplyInitialBlankOrSavedPrefs() {
            BlankAllNumericFields();
        }
    }
}

