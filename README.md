# Garmin Workout Analyzer

A Windows desktop app built on .NET 11, ScottPlot 5, Garmin FIT SDK, and ClosedXML to chart, inspect, and export Garmin `.FIT` workouts.

* [Download Release v1.0.0](https://github.com/cnaustin/GarminAnalyzer/releases/tag/v1.0.0)
* [API Documentation (DocFX)](https://github.io)

## Quick Start

1. Download `GarminAnalyzer-v1.0.0-win-x64.zip` from [Releases](https://github.com/cnaustin/GarminAnalyzer/releases/tag/v1.0.0) and extract it.
2. Run `GarminAnalyzer.exe` (click **More info > Run anyway** if SmartScreen prompts).
3. Click **Load .FIT Folder** to pick your workouts folder, then filter by sport, dates, or presets (*This Week*, *Last 30 Days*, *All Time*).
4. Select any workout row to view lap splits, heart-rate zone GPS routes, and elevation profiles, switch themes in the top menu, or click **Export Excel**.

## Getting Your `.FIT` Files

* **Via USB Cable:** Plug your Garmin watch into your PC, open `GARMIN\Activity` (or `Primary\GARMIN\Activity`) in File Explorer, and copy the `.FIT` files to a local folder.
* **Via Garmin Connect:** Sign in to [Garmin Connect](https://garmin.com), open an activity, and click **⚙️ > Export File** (or use [Garmin Account Management](https://garmin.com) for a full bulk export).

## Highlights & Stack

* **Visuals & Themes:** Bar, line, area, scatter, donut, and weekly stacked charts across 6 themes (Miami Dolphins, Arizona Cardinals, New England Patriots, AEK Athens F.C., Light, and Dark).
* **Build from Source:** Clone `https://github.com/cnaustin/GarminAnalyzer.git`, open `GarminAnalyzer.slnx` in Visual Studio 2026 (.NET 11 SDK), and press **F5**.
* **Docs & License:** Full API reference hosted at [cnaustin.github.io/GarminAnalyzer](https://github.io). © 2026 Christina Austin.
