# SpartanMetrics

[![SpartanMetrics](https://img.shields.io/badge/SpartanMetrics-.NET_11_%7C_WinForms-8B0000?style=for-the-badge&logo=dotnet&logoColor=white)](https://github.com/cnaustin/SpartanMetrics)
[![Download Release](https://img.shields.io/badge/Download-Windows_v1.1.0-2EA44F?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/cnaustin/SpartanMetrics/releases/latest)
[![Documentation](https://img.shields.io/badge/Docs-GitHub_Pages-005A9C?style=for-the-badge&logo=readthedocs&logoColor=white)](https://cnaustin.github.io/SpartanMetrics/)
[![License: MIT](https://img.shields.io/badge/License-MIT-DAA520?style=for-the-badge)](LICENSE)

**Created & Developed by Christina Austin**

**SpartanMetrics** is a local-first Windows desktop analytics, training-planning, and race-management application built with **.NET (C# / WinForms)** for endurance and ultra-endurance athletes. It consolidates workout telemetry from **Garmin**, **Strava**, **Apple-Watch**, **Zwift**, **Wahoo-kickr**, **Polar**, and **UltraSignup** into a unified dashboard with fitness/fatigue modeling, weekly and monthly training calendars, official race PR tracking, and 8-sheet Excel workbook exports.

---

## Key Features

### Multi-Source Telemetry & Deduplication
* **Garmin Integration**: Import binary `.FIT` files (including lap splits, heart-rate zones, cadence, elevation gain, and Aerobic Training Effect) or sync incrementally via the Garmin API.
* **Strava Integration**: Sync via OAuth2 API, embedded **WebView2** browser session capture, or bulk RFC-4180 CSV archive imports.
* **Smart Deduplication**: Automatically deduplicates overlapping Garmin and Strava activities (`All (Unique Entries Only)`) so volume, KPIs, and training load metrics are never double-counted.

### Performance & Fitness Analytics
* **CTL / ATL / TSB Training Load Model**: Tracks Chronic Training Load (Fitness), Acute Training Load (Fatigue), and Training Stress Balance (Form) with a 60-day warmup window.
* **Interactive Dashboard**: Filter by date presets, custom date ranges, sport discipline, or data source with dynamic KPI cards, performance summaries, and sport-colored charts.
* **Multi-Sport Brick & Stage Race Detection**: Automatically identifies back-to-back Brick sessions (â‰¤ 45-minute transition gap) and consecutive-day Race/Key stage blocks.
* **Subjective Logging & Gear Mileage**: Record session RPE, weather, nutrition, race/key tags, and track cumulative shoe and bike mileage against replacement thresholds.

### Weekly & Monthly Training Plans (Planned vs. Completed)
* **Weekly Board & Monthly Calendar**: Switch between a 7-column Mondayâ€“Sunday weekly board and a 6Ã—7 monthly calendar grid with custom activity icons (`Run`, `Bike`, `Mountain Bike`, `Swim`, `Triathlon`, `Trail / Ultra`, `Strength`, `Walk / Hike`, `Rest / Mobility`).
* **Auto-Matching & Templates**: Automatically matches completed Garmin/Strava workouts against scheduled sessions, supports multi-line Focus notes with hover tooltips, and copies previous weeks or months in one click.
* **Per-Activity Rollups**: Tracks completed vs. planned distance (miles/km, plus yards/meters for swimming) and compliance percentage per activity.

### Race Goals & UltraSignup Official PRs
* **Race Countdown & Pace Calculator**: Track upcoming races with countdown timers, triathlon leg splits, fixed-time endurance targets, recommended taper dates, and weekly/annual Run, Bike, and Swim volume goals.
* **UltraSignup Official PRs**: Search by runner name or capture results via embedded **WebView2** (supporting multi-profile disambiguation and fixed-time mileage events like 6H/12H/24H) to view official PRs per distance alongside your complete finish history.

### 8-Sheet Excel Reporting & 16 Themes
* **ClosedXML `.xlsx` Export**: Generates a styled workbook with live Excel formulas (`COUNTIF`, `SUMIF`, `AVERAGEIFS` excluding zero-HR sessions, and compliance `%`) across up to 8 worksheets: *Filtered Workouts*, *Sport Summary*, *Gear Mileage*, *Selected Workout Laps*, *Training Plan Compliance*, *Bricks & Stage Races*, *Race & Goals*, and *UltraSignup PRs*.
* **16 Light & Dark Themes + Unit Toggle**: Switch dynamically between **Imperial (`mi`, `yd`, `ft`, `/mi`)** and **Metric (`km`, `m`, `/km`)** units, and choose from 8 palettes (*Default*, *Spartathlon*, *Greece*, *USA*, *Miami Dolphins*, *Arizona Cardinals*, *New England Patriots*, *AEK Athens F.C.*) in both Light and Dark modes.

---

## Screenshots

| Main Analytics Dashboard | Weekly & Monthly Training Plan |
| :---: | :---: |
| ![Main Dashboard](docs/images/dashboard.png) | ![Weekly Training Plan](docs/images/weekly-plan.png) |

| UltraSignup Official PRs | Race Countdown & Pace Calculator |
| :---: | :---: |
| ![UltraSignup PRs](docs/images/ultrasignup-prs.png) | ![Race Goals](docs/images/race-goals.png) |

---

## Getting Started

### Option 1: Quick Download (Windows 10 / 11 â€” No Setup Required)
1. Go to the [Latest Release](https://github.com) page and download **`SpartanMetrics-v1.1.0-win-x64.zip`** under **Assets**.
2. Right-click the `.zip` archive, select **Extract All...**, and choose a folder on your PC (for example, `C:\Apps\SpartanMetrics\`).
3. Open the extracted folder and double-click **`SpartanMetrics.exe`**.

> **First-Time Launch Note (Windows SmartScreen):** Because `SpartanMetrics.exe` is an unsigned open-source release, Windows may display a *"Windows protected your PC"* popup the first time you run it. Click **More info** â†’ **Run anyway** to launch the app (Windows will remember your choice for future launches).

### Option 2: Build from Source

#### Prerequisites
* **Windows 10 / Windows 11**
* **.NET 11.0 SDK** (or newer) with Windows Desktop workload (`net11.0-windows`)
* **Microsoft Edge WebView2 Runtime** (pre-installed on Windows 11; used for Strava and UltraSignup browser capture)
* **Visual Studio 2026** (or latest Visual Studio with .NET 11.0 SDK support) or the `dotnet` CLI

#### Build & Run
1. Clone the repository and navigate to the solution folder:
   ```bash
   git clone https://github.com/cnaustin/SpartanMetrics.git
   cd SpartanMetrics/SpartanMetrics
   ```
2. Restore NuGet packages and build the solution:
   ```bash
   dotnet restore
   dotnet build --configuration Release
   ```
3. Run the application:
   ```bash
   dotnet run --project SpartanMetrics
   ```
4. *(Optional)* Run the xUnit test suite:
   ```bash
   dotnet test
   ```

---

## Data Storage & Privacy

SpartanMetrics is **100% local-first**â€”no cloud account or external database is required. Your personal data is never stored inside the source repository; instead, each JSON file below is generated automatically at runtime in your Windows user profile folder (`C:\Users\<username>\AppData\Roaming\SpartanMetrics\`, accessible via `Win + R` â†’ `%AppData%\SpartanMetrics`) as you sync or save each feature:

```text
C:\Users\<username>\AppData\Roaming\SpartanMetrics\   (%AppData%\SpartanMetrics\)
â”œâ”€â”€ garmin_workouts.json
â”œâ”€â”€ strava_workouts.json
â”œâ”€â”€ weekly_plan.json
â”œâ”€â”€ ultrasignup_prs.json
â””â”€â”€ workout_notes_gear.json
```

---

## Documentation & Architecture

* **System Architecture**: See [ARCHITECTURE.md](ARCHITECTURE.md) for layer diagrams, data-sync sequences, and component responsibilities.
* **API Reference**: Built-in **DocFX** documentation is accessible directly from the application's **Help** menu via `LocalDocsServer`.

---

## Author & Credits

* **Author & Developer**: **Christina Austin**
* **Third-Party Libraries**:
  * [ClosedXML](https://github.com) â€” Multi-sheet Excel `.xlsx` workbook generation
  * [Microsoft Edge WebView2](https://microsoft.com) â€” Embedded browser authentication and page capture
  * [Garmin FIT SDK](https://garmin.com) â€” Binary `.FIT` activity and lap telemetry decoding
  * [ScottPlot.WinForms](https://scottplot.net) â€” Interactive performance and training-load charting
  * [DocFX](https://github.io) â€” Static API documentation generation

---

## License

Copyright Â© 2026 **Christina Austin**.  
This project is licensed under the MIT License â€” see the [LICENSE](LICENSE) file for details.
