// ============================================================================
// File:        ThemeSyncTests.cs
// Project:     SpartanMetrics.Tests
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Automated UI integration tests verifying that toggling Dark Mode
//              and switching themes updates all FormsPlot controls (including
//              plotGpsMap and plotElevation) and all TabPage backgrounds.
// ============================================================================
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using Xunit;
using Control = System.Windows.Forms.Control;

namespace SpartanMetrics.Tests {
    /// <summary>
    /// Verifies that <see cref="MainForm"/> synchronizes colors across all charts, tabs, and grids
    /// whenever Light/Dark mode or the active <see cref="AppTheme"/> changes.
    /// </summary>
    public class ThemeSyncTests {
        /// <summary>
        /// Verifies that toggling Dark Mode off and on updates every <see cref="FormsPlot"/> control
        /// (including <c>plotGpsMap</c> and <c>plotElevation</c>) and every <see cref="TabPage"/>.
        /// </summary>
        [Theory]
        [InlineData("Default")]
        [InlineData("MiamiDolphins")]
        [InlineData("ArizonaCardinals")]
        [InlineData("NewEnglandPatriots")]
        [InlineData("AekAthens")]
        [InlineData("Usa")]
        [InlineData("Greece")]
        [InlineData("Spartathlon")]
        public void ApplyTheme_DarkToLightToggle_UpdatesAllPlotsAndTabs(string themeName) {
            AppTheme theme = Enum.Parse<AppTheme>(themeName);
            using var form = new MainForm();

            // Invoke internal/private ApplyTheme via reflection without displaying the form
            MethodInfo? applyThemeMethod = typeof(MainForm).GetMethod(
                "ApplyTheme",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(applyThemeMethod);

            // First switch to Dark Mode
            applyThemeMethod!.Invoke(form, new object[] { theme, true });
            ThemePalette darkPalette = ThemePalette.Get(theme, true);
            AssertAllPlotsAndTabsMatchPalette(form, darkPalette);

            // Then toggle back to Light Mode and confirm lower GPS/Elevation plots do not stay dark
            applyThemeMethod.Invoke(form, new object[] { theme, false });
            ThemePalette lightPalette = ThemePalette.Get(theme, false);
            AssertAllPlotsAndTabsMatchPalette(form, lightPalette);
        }

        /// <summary>
        /// Recursively checks every <see cref="FormsPlot"/> and <see cref="TabPage"/> inside <paramref name="root"/>
        /// against the expected <see cref="ThemePalette"/> colors.
        /// </summary>
        private static void AssertAllPlotsAndTabsMatchPalette(Control root, ThemePalette expected) {
            var plots = new List<FormsPlot>();
            var tabs = new List<TabPage>();
            CollectControls(root, plots, tabs);

            // Confirm all 7 ScottPlot controls and all 8 TabPages were found and styled
            Assert.Equal(7, plots.Count);
            Assert.Equal(8, tabs.Count);

            ScottPlot.Color expectedFigure = ScottPlot.Color.FromHex(expected.PlotFigureHex);
            ScottPlot.Color expectedData = ScottPlot.Color.FromHex(expected.PlotDataHex);

            foreach(FormsPlot fp in plots) {
                Assert.Equal(expectedFigure, fp.Plot.FigureBackground.Color);
                Assert.Equal(expectedData, fp.Plot.DataBackground.Color);
            }

            foreach(TabPage tab in tabs)
                Assert.Equal(expected.FormBg, tab.BackColor);
        }

        /// <summary>
        /// Walks the WinForms control tree to collect all <see cref="FormsPlot"/> and <see cref="TabPage"/> instances.
        /// </summary>
        private static void CollectControls(Control parent, List<FormsPlot> plots, List<TabPage> tabs) {
            foreach(Control child in parent.Controls) {
                if(child is FormsPlot fp)
                    plots.Add(fp);
                else if(child is TabPage tp)
                    tabs.Add(tp);

                if(child.HasChildren)
                    CollectControls(child, plots, tabs);
            }
        }
    }
}
