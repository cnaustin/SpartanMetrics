# SpartanMetrics -- Performance Analytics across Connected Apps & Devices

[![Download Latest Release](https://shields.io/github/v/release/cnaustin/SpartanMetrics?label=Download%20Latest%20Release&style=for-the-badge&color=dc2626)](https://github.com/cnaustin/SpartanMetrics/releases/latest)

## What's New in v1.3.0
- **Structured Interval Workout Builder & Exporter:** Build multi-step workouts for Bike (% FTP), Run (% Threshold Pace), and Swim (% CSS) with Garmin .fit (USB GARMIN\NewFiles auto-detect), Zwift .zwo, and Wahoo .mrc export.
- **Mean Maximal Pace & Power Duration Curve:** 1m–3h All-Time / 90d / 30d curves with Critical Pace (CS), Critical Swim Speed (CSS), eFTP, and D'/W' anaerobic reserve.
- **Aerobic Decoupling & 80/20 Polarized Zone Audit:** Seiler 3-zone intensity balance audit plus Efficiency Factor (EF) and Cardiac Drift % durability scoring.
- **Future Taper PMC Simulator & ACWR Injury Guardrails:** Forward CTL/ATL/TSB race taper projection (+10 to +25 peak zone) and ACWR injury-risk guardrails.
- **OS & Data-Source Themes, Persistent Date Formats & Spartan Branding:** Apple/Linux/Source themes, Custom Theme Builder, persistent Dark Mode, global date formats, rounded KPI cards, and transparent Spartan helmet icon.


Welcome to **SpartanMetrics**, an all-in-one Windows desktop endurance analytics, reporting, and race-planning application built on **.NET 11 (C# / Windows Forms)**, **ScottPlot 5**, and **ClosedXML**. SpartanMetrics unifies workout telemetry, recovery biometrics, and official race results across connected apps and devices -- including **Garmin** (`.FIT` files and API), **Strava** (OAuth2 API, WebView2 sync, and archive exports), **Apple Watch**, **Zwift**, **Wahoo KICKR**, **Polar**, **Oura Ring**, and **UltraSignup** -- into a single local-first performance dashboard, adaptive training planner, race calculator, and multi-sheet Excel & Markdown report generator.

## Key Features

### 1. Connected Apps & Devices (`Apps & Devices` Menu)
- **Multi-Source Sync & Import:** Sync directly with Garmin Connect API, scan local `.FIT` folders, import Strava `.ZIP` / `.CSV` exports, and load activities from **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (HealthFit `.FIT` & `export.xml`), **Oura Ring** (`.JSON`), **Polar Flow** (`.TCX` / `.FIT`), and **UltraSignup**.
- **Cross-Source Deduplication:** Filter by **All (Unique Entries Only)** to merge overlapping recordings of the same workout across devices without double-counting volume or `TSS`.
- **Subjective Workout Journal, `Tag` Badges & Gear Tracking:** Assign custom **`Tag`** flags (`Race`, `Key`, `Brick`, `Injury / Pain`), log **RPE (`1-10`)**, track shoe/bike mileage against replacement thresholds, and group multi-sport bricks and stage races.
- **Global Imperial & Metric Switching:** Toggle seamlessly between Imperial (`mi`, `yd`, `ft`, `/mi`, `/100yd`) and Metric (`km`, `m`, `/km`, `/100m`) across all grids, KPI cards, charts, PR medals, and race plans.

### 2. Visual Performance & Load Analytics
- **Performance Management Chart (`Fitness_Form` Tab):** Models **Fitness (`CTL` 42d)**, **Fatigue (`ATL` 7d)**, and **Form (`TSB = CTL - ATL`)** using `hrTSS` / TRIMP with shaded Form zones (**Fresh / Race Ready** `+5 to +25`, **Optimal Training** `-10 to -30`, **High Overreaching Risk** `below -30`), **7-day CTL Ramp Rate** injury alerts (`>5.0` Elevated, `>8.0` High Risk), and overlaid pain correlation markers.
- **Live Biometric Readiness Score (`0-100`):** Synthesizes imported Oura Ring or Apple Health HRV, resting heart rate, and sleep scores against rolling 30-day baselines and current Form (`TSB`), with automatic resting heart rate fallback baselines derived from cached workouts.
- **Peak Performance & PR Medals (`PR Medals` Tab):** Auto-detects **Gold (`All-Time`)**, **Silver (`Yearly`)**, and **Bronze (`90-Day`)** personal records across **Run (`Best 5K+ Pace`)**, **Swim (`Best 100yd / 100m Pace`)**, **Ride (`Fastest 20m+ Speed`)**, and **Longest Distance** -- with unit toggling, PR deletion, and double-click jump-to-workout highlighting.
- **Interactive Charts, Lap Splits & GPS Elevation:** Explore Distance, Heart Rate Trend, Training Load Summary, Sport Breakdown Donut, Weekly Stacked Volume, Lap Splits, and interactive GPS Route + Elevation profiles.

### 3. Recovery, Reporting & Adaptive Race Planning (`Analytics` & `Training` Menus)
- **Pain & Injury Body Map:** Interactive anatomical body silhouette to log soreness severity (`1-10`) and notes; active 14-day entries render as color-coded heatmap dots and plot warning markers along the `0` line on the `Fitness_Form` chart.
- **Weekly & Monthly Training Digest Reports:** Generates 5-section executive summaries covering volume by sport, `CTL / ATL / TSB` changes, ramp status, biometric recovery averages, PR highlights, and pain watchlists -- with one-click clipboard copy and `.MD` / `.TXT` export.
- **Training Plan Templates & Smart Rebalancing:** Builds backward-scheduled 28-day mesocycles (*Low-Mileage Ultra*, *Half-Ironman 70.3*, *Masters Recovery & Base*) anchored on your A-race date, auto-shifts colliding sessions (`Shift (+1d)`), and syncs directly with your Weekly & Monthly Training Plan calendars.
- **Heat Strain Pace & Race Fueling Planner:** Normalizes raw running pace for uphill grade (`%`), temperature (`F`), and humidity (`%`), and computes hourly carbohydrate (`g/hr`), fluid (`oz/hr`), and sodium (`mg/hr`) targets.
- **8-Sheet Excel Export & Embedded DocFX Portal:** Exports formatted `.xlsx` workbooks with live Excel formulas (`COUNTIF`, `SUMIF`, `AVERAGEIFS`) and hosts searchable offline User Guide & API documentation (`F1`).

## Installation

### Option 1: Quick Download (Windows 10 / 11 - No Setup Required)

1. Go to the [Latest Release](https://github.com) page and download `SpartanMetrics-v1.1.0-win-x64.zip` under **Assets**.
2. Right-click the `.zip` archive, select **Extract All...**, and choose a folder on your PC (for example, `C:\Apps\SpartanMetrics\`).
3. Open the extracted folder and double-click `SpartanMetrics.exe`.

> **First-Time Launch Note (Windows SmartScreen):** Because `SpartanMetrics.exe` is an unsigned open-source release, Windows may display a *"Windows protected your PC"* popup the first time you run it. Click **More info -> Run anyway** to launch the app (Windows will remember your choice for future launches).

### Option 2: Build from Source

#### Prerequisites
- **Windows 10 / Windows 11**
- **.NET 11.0 SDK** (or newer) with Windows Desktop workload (`net11.0-windows`)
- **Microsoft Edge WebView2 Runtime** (pre-installed on Windows 11; used for Strava and UltraSignup browser capture)
- **Visual Studio 2026** (or latest Visual Studio with .NET 11.0 SDK support) or the `dotnet` CLI

#### Build & Run

1. Open a **Windows Command Prompt (`cmd.exe`)** or **PowerShell** terminal window, clone the repository, and navigate to the solution folder:
   ```powershell
   git clone https://github.com
   cd SpartanMetrics/SpartanMetrics
   ```
2. Restore NuGet packages and build the solution:
   ```powershell
   dotnet restore
   dotnet build --configuration Release
   ```
3. Run the application:
   ```powershell
   dotnet run --project SpartanMetrics
   ```
4. *(Optional)* Run the xUnit test suite:
   ```powershell
   dotnet test
   ```

## Documentation & Architecture

- **Live Documentation Portal:** [SpartanMetrics Online Docs & API Reference](https://cnaustin.github.io/SpartanMetrics/) — Browse the full rendered DocFX site with system diagrams, user guide, and downloadable PDF handbook.

- **User Guide & Menu Reference:** Press **`F1`** inside SpartanMetrics (or open **Help > User Guide**) to browse the searchable offline DocFX portal covering every menu, submenu, chart tab, and usage example.
- **Software Architecture:** See [ARCHITECTURE.md](ARCHITECTURE.md) for system diagrams, layer responsibilities, and `%AppData%\SpartanMetrics\` local JSON storage schemas.
- **License:** See [LICENSE](LICENSE) for license terms.

