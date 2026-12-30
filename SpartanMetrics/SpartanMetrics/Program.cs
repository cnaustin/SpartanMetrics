// ============================================================================
// File:        Program.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 19, 2026
// Description: Application entry point for the SpartMetrics Workout Analyzer Windows
//              Forms dashboard. Configures high-DPI visual styles and launches
//              the primary MainForm window.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-19   Christina Austin  Initial creation and MainForm startup setup.
// ============================================================================
namespace SpartanMetrics {
    /// <summary>
    /// Represents the Program class in SpartanMetrics.
    /// </summary>
    internal static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args) {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            if(args.Length > 0 && args[0] == "--build-pdf") {
                int p = DocsPdfGenerator.BuildHandbookPdf(args[1], args[2]);
                Console.WriteLine($"Generated PDF: {p} pages");
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}

