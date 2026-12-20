# Garmin Workout Analyzer & Report Generator

A Windows Forms desktop dashboard built with **.NET 11**, **ScottPlot 5**, **Garmin FIT SDK**, and **ClosedXML** for analyzing, visualizing, and exporting Garmin `.FIT` workout files.

## Features

* **Asynchronous `.FIT` Folder Loading:** Automatically scans your workout directory on startup or loads custom folders without blocking the UI.
* **Dynamic Filtering & Presets:** Filter workouts by **Sport**, custom **Start/End Dates**, or quick **Range** presets (*This Week*, *Last 30 Days*, *All Time*).
* **Live KPI Summary Strip:** Displays total distance, workout count, moving time, total elevation gain, and average heart rate for the active filter set.
* **Interactive Multi-Style Charts (ScottPlot 5):**
  * **Primary Metric Chart:** Switch between *Distance (Miles)*, *Distance (Kilometers)*, and *Duration (Minutes)* across *Bar*, *Line*, *Area*, and *Scatter* styles.
  * **Heart Rate Trend:** Track average heart rate across sessions color-coded by sport.
  * **Sport Breakdown Donut:** Proportional breakdown of volume by sport.
  * **Weekly Stacked Volume:** Monday-start weekly mileage/duration totals stacked by sport.
* **Lap Splits, GPS Route & Elevation Inspection:**
  * Selecting any workout loads lap-by-lap splits, a heart-rate zone color-coded GPS track, and an interactive elevation profile with a synced map hover marker.
* **Multi-Theme Support:**
  * **Miami Dolphins** (Aqua & Orange)
  * **Arizona Cardinals** (Cardinal Red & Black)
  * **New England Patriots** (Nautical Blue & Red)
  * **AEK Athens F.C.** (Black & Gold Yellow)
  * **Light** & **Dark** modes (with native Windows DWM dark title bars)
* **Multi-Sheet Excel Export:** Generates formatted `.xlsx` reports via ClosedXML.

## Tech Stack

* **Framework:** .NET 11 Windows Forms (`net11.0-windows`)
* **Workout Parsing:** Garmin FIT SDK
* **Data Visualization:** ScottPlot 5 (`ScottPlot.WinForms`)
* **Excel Reporting:** ClosedXML
* **API Documentation:** DocFX (generated from XML documentation comments)

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com<your-username>/GarminAnalyzer.git
   ```
2. Open `GarminAnalyzer.slnx` (or `GarminAnalyzer.csproj`) in **Visual Studio 2026**.
3. Build and run (`F5`), then click **Load .FIT Folder** to point the dashboard at your Garmin `.FIT` activity files.

## License

© 2026 Christina Austin. All rights reserved.
