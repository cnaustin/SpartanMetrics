# Garmin Workout Analyzer & Report Generator

A Windows desktop dashboard built with **.NET 11**, **ScottPlot 5**, **Garmin FIT SDK**, and **ClosedXML** for analyzing, visualizing, and exporting Garmin `.FIT` workout files.

## Quick Start (Run the Application)

No coding tools or .NET runtime installation are required—everything is bundled into the standalone Windows release:

1. **Download:** Go to the **[Releases](https://github.com/cnaustin/GarminAnalyzer/releases/tag/v1.0.0)** page and download **`GarminAnalyzer-v1.0.0-win-x64.zip`**.
2. **Extract:** Right-click the downloaded `.zip` file and choose **Extract All...** to a folder on your PC.
3. **Launch:** Open the extracted folder and double-click **`GarminAnalyzer.exe`**. *(If Windows SmartScreen displays a prompt for an unrecognized app, click **More info** > **Run anyway**.)*
4. **Load Your Workouts:**
   * Click **Load .FIT Folder** in the top-left corner and select the folder containing your Garmin `.FIT` activity files (see below for how to get them from your watch or Garmin Connect).
   * Use the **Sport**, **Start Date / End Date**, or **Range** (*This Week*, *Last 30 Days*, *All Time*) filters to explore your workouts.
5. **Inspect & Export:**
   * Click any workout row to view lap splits, a heart-rate zone color-coded GPS route, and a synced elevation profile.
   * Switch visual themes anytime from the **Themes** menu in the top bar.
   * Click **Export Excel** to generate a formatted multi-sheet `.xlsx` report.

## How to Get Your Garmin `.FIT` Activity Files

You can gather your `.FIT` files either directly from your Garmin watch over USB or from the Garmin Connect website:

### Option A: Connect Your Garmin Watch via USB (Fastest for Multiple Workouts)
1. Plug your Garmin watch into your Windows laptop/PC using its USB charging/data cable.
2. Open **File Explorer** (`Win + E`) and select your Garmin device under **This PC**.
3. Open the **`GARMIN`** folder (or `Primary\GARMIN` on newer MTP watches such as Forerunner, Fenix, Epix, or Venu).
4. Open the **`Activity`** (or **`Activities`**) folder—all of your recorded workouts are stored here as `.FIT` files.
5. Copy the `.FIT` files into a folder on your PC (for example, `Documents\GarminWorkouts`), then select that folder in **GarminAnalyzer** using **Load .FIT Folder**.

### Option B: Download from Garmin Connect (Web)
* **Single Activity:**
  1. Sign in to [Garmin Connect](https://garmin.com) in your web browser.
  2. Click **Activities > All Activities** in the left navigation menu and open the workout you want to analyze.
  3. Click the **gear icon (⚙️)** in the top-right corner of the activity page and select **Export File** (this downloads a `.zip` containing the original `.FIT` file—extract it into your workouts folder).
* **Bulk Export (All Historical Activities):**
  1. Sign in to the [Garmin Account Data Management](https://garmin.com) page.
  2. Click **Request Data Export** to receive an email link with a `.zip` archive of your entire Garmin Connect history, including all `.FIT` files under `DI_CONNECT\DI-Connect-Uploaded-Files`.

## Features

* **Asynchronous `.FIT` Folder Loading:** Scans workout directories in the background without freezing the interface.
* **Dynamic Filtering & Date Presets:** Filter by **Sport**, custom date ranges, or quick presets (*This Week*, *Last 30 Days*, *All Time*).
* **Live KPI Summary Strip:** Displays total distance, workout count, moving time, total elevation gain, and average heart rate for the active filter set.
* **Interactive Multi-Style Charts (ScottPlot 5):**
  * **Primary Metric Chart:** Switch between *Distance (Miles)*, *Distance (Kilometers)*, and *Duration (Minutes)* across *Bar*, *Line*, *Area*, and *Scatter* styles.
  * **Heart Rate Trend:** Track average heart rate across sessions color-coded by sport.
  * **Sport Breakdown Donut:** Proportional breakdown of volume by sport.
  * **Weekly Stacked Volume:** Monday-start weekly mileage/duration totals stacked by sport.
* **Lap Splits, GPS Route & Elevation Inspection:**
  * Selecting any workout loads lap-by-lap splits, a heart-rate zone GPS track, and an interactive elevation profile with a synced map hover marker.
* **Multi-Theme Support:**
  * **Miami Dolphins** (Aqua & Orange)
  * **Arizona Cardinals** (Cardinal Red & Black)
  * **New England Patriots** (Nautical Blue & Red)
  * **AEK Athens F.C.** (Black & Gold Yellow)
  * **Light** & **Dark** modes (with native Windows DWM dark title bars)
* **Multi-Sheet Excel Export:** Generates formatted `.xlsx` reports via ClosedXML.

## Build from Source (Developers)

1. Clone the repository:
   ```bash
   git clone https://github.com/cnaustin/GarminAnalyzer.git
   ```
2. Open `GarminAnalyzer.slnx` (or `GarminAnalyzer.csproj`) in **Visual Studio 2026** with the **.NET 11 SDK** installed.
3. Press **F5** to build and run.

## Tech Stack

* **Framework:** .NET 11 Windows Forms (`net11.0-windows`)
* **Workout Parsing:** Garmin FIT SDK
* **Data Visualization:** ScottPlot 5 (`ScottPlot.WinForms`)
* **Excel Reporting:** ClosedXML
* **API Documentation:** DocFX (generated from XML documentation comments)

## License

© 2026 Christina Austin. All rights reserved.
