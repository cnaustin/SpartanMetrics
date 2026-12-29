# SpartanMetrics

[![Download Latest Release](https://img.shields.io/github/v/release/cnaustin/SpartanMetrics?style=for-the-badge&label=Download%20Latest%20Release&color=2ea44f&logo=github)](https://github.com/cnaustin/SpartanMetrics/releases/latest)
[![Online Docs](https://img.shields.io/badge/Docs-GitHub_Pages-005A9C?style=for-the-badge&logo=readthedocs&logoColor=white)](https://cnaustin.github.io/SpartanMetrics/)

**SpartanMetrics** is a local-first Windows desktop endurance analytics, training planner, and race-pacing suite built on **.NET 11 (Windows Forms)**, **ScottPlot 5**, and **ClosedXML**. All data stays locally in `%AppData%\SpartanMetrics\`.

---

## Core Capabilities

* **Multi-Source Sync & Duplicate Detection:** Import from **Garmin** (`.FIT` & API), **Strava** (OAuth2, WebView2 & `.ZIP`/`.CSV`), **Apple Watch** (HealthFit & `export.xml`), **Zwift**, **Wahoo KICKR/ELEMNT**, **Oura Ring** (`.JSON`), **Polar Flow** (`.TCX`/`.FIT`), and **UltraSignup** with automatic cross-device duplicate detection.
* **Performance & Load Analytics:** Track **Fitness (`CTL`), Fatigue (`ATL`), and Form (`TSB`)** with ramp-rate alerts, **1mâ€“3h Duration Curves** (`CS`, `CSS`, `eFTP`, `D'/W'`), **Aerobic Decoupling & 80/20 Polarized Audits**, **Future Taper & ACWR Projections**, **Biometric Readiness (`0â€“100`)**, and **Gold/Silver/Bronze PR Medals**.
* **GPX Course Pacing & Fueling Solver:** Load `.GPX` routes, enrich elevation via **DEM lookup**, extract checkpoints (`CP`), auto-fill Target Races, and model grade/fatigue/heat splits, aid-station stops, and hourly **carbs/fluids/sodium**â€”with **Crew CSV** and **Pace Band** export.
* **Workouts, Training Plans & Heat Pacing:** Build multi-step structured workouts (**Garmin `.fit`**, **Zwift `.zwo`**, **Wahoo `.mrc`**), drag-and-drop Weekly/Monthly calendars with 28-day templates, model heat/grade-adjusted paces, and log soreness on the **Pain & Injury Body Map**.
* **Reporting, Themes & Offline Docs:** Export **8-sheet Excel workbooks** with live formulas and **Weekly/Monthly Training Digests**; switch Imperial/Metric units, date formats, and OS/Data-Source themes; and press **`F1`** for the embedded DocFX User Guide & PDF handbook.

---

## Release History

| Version | Date | Key Additions |
| :--- | :--- | :--- |
| **v1.5.1 (Current)** | 12/29/2026 | Multi-sport & Fixed-Time Race Planner, view-only Upcoming Races, 52-week Goals auto-sync, 6-view Reports Suite, Time Bar Chart, 6-layer Interactive Maps, Offline Telemetry Cache, regional State submenus, South Florida Pro & 15 College themes, and `? Help` / `F1` guides. |
| **v1.5.0** | 12/28/2026 | 195 World Country themes grouped by continent, all 50 U.S. State themes, expanded OS & SBC themes, dynamic status bar theme badge, and async sub-100ms startup. |
| **v1.4.0** | 12/27/2026 | GPX Course Pacing & Aid-Station Fueling Solver (DEM elevation, CP extraction, thermal/fatigue physics, Crew CSV, Pace Band). |
| **`v1.3.0`** | 12/25/2026 | Structured Interval Workout Builder (`.fit`/`.zwo`/`.mrc`), Duration Curve (`CS`/`CSS`/`eFTP`), 80/20 & Decoupling Audit, Taper/ACWR Simulator, OS/Source themes & Custom Theme Builder. |
| **`v1.2.0`** | 12/24/2026 | Zwift, Wahoo, Apple Watch, Oura & Polar imports; Pain Body Map; Biometrics JSON; Digest Reports; Plan Templates; Heat/Fueling Planner; custom title bar & printable PDF handbook. |
| **`v1.1.0`** | 12/23/2026 | Live search, sortable columns & Tag badges, Imperial/Metric unit sync, Muted Nordic chart palette, drag-and-drop/copy-paste plans, Excel `TOTAL` rows & DocFX API docs. |
| **`v1.0.0`** | 12/23/2026 | Initial `win-x64` release with Garmin/Strava sync, duplicate detection, `Fitness_Form` PMC chart, `PR Medals`, ScottPlot 5 charts & 8-sheet Excel export. |

---

## Quick Start

### Option 1: Windows Download (No Setup Required)
1. Download **`SpartanMetrics-win-x64.zip`** from the [Latest Release](https://github.com/cnaustin/SpartanMetrics/releases/latest) page.
2. Extract the `.zip` archive and double-click **`SpartanMetrics.exe`**.
   * **First-time Windows SmartScreen prompt:** Because `SpartanMetrics.exe` is a newly compiled open-source executable without a paid commercial code-signing certificate, Windows Defender SmartScreen flags downloaded builds from an *"Unknown publisher"*. Click **More info â†’ Run anyway** to unblock and launch the app (you only need to do this once per release).

### Option 2: Build from Source (.NET 11 SDK)
```powershell
git clone https://github.com/cnaustin/SpartanMetrics.git
cd SpartanMetrics/SpartanMetrics
dotnet run --project SpartanMetrics
```

---

## Feedback, Bug Reports & Feature Requests

Have an idea for a new endurance metric, file importer, chart, or pacing toolâ€”or ran into a bug?
* **Suggest a Feature or Share Feedback:** Open a [Feature Request](https://github.com/cnaustin/SpartanMetrics/issues/new?template=feature_request.md) or browse open threads on the [Issues](https://github.com/cnaustin/SpartanMetrics/issues) page.
* **Report a Bug:** Submit steps to reproduce via a [Bug Report](https://github.com/cnaustin/SpartanMetrics/issues/new?template=bug_report.md).

---

## Author, Credits & License
* **Author:** Created and maintained by **Christina Austin** ([@cnaustin](https://github.com/cnaustin))
* **Supported Platforms & Ecosystems:** Garmin, Strava, Polar, Oura, Wahoo KICKR, Apple Watch, Zwift, and UltraSignup
* **Core Technologies:** Built with **ScottPlot 5**, **ClosedXML**, **DocFX**, and **.NET 11 (Windows Forms)**
* **Documentation & PDF Handbook:** [cnaustin.github.io/SpartanMetrics](https://cnaustin.github.io/SpartanMetrics/) (or press **`F1`** in-app)
* **Architecture & Storage:** [`ARCHITECTURE.md`](ARCHITECTURE.md) | **License:** [`LICENSE`](LICENSE)
---

## What's New in v1.5.1 (December 29, 2026)

- **Multi-Sport & Fixed-Time Race Planner (`Races â†’ Add a Race...`):** Added multi-sport leg fields (*Triathlon*, *Duathlon*, *Aquabike*), *Fixed Time* mode with *Time (H)* spinner, *Show Past Races* filter, and unsaved-changes confirmation.
- **View-Only Upcoming Races (`Races â†’ Upcoming Races...`):** Streamlined `RaceGoalsForm` into a clean race schedule, countdown, target pace, and taper summary.
- **Weekly & Annual Goals Auto-Sync (`Training â†’ Weekly & Annual Goals...`):** Added `GoalsForm` with live progress bars and `Weekly Ã— 52 â†” Annual Ã· 52` sync.
- **Reports Suite & Time Bar Chart:** Added `ReportsForm` with **6 CSV-exportable reports** (*Training Log* + daily stacked bar chart, *Health Status* + Garmin Wellness JSON import, *Race Readiness & Taper*, *Volume & Intensity*, *Gear Mileage*, *PRs Summary*) and a **Time Bar Chart** tab.
- **Interactive Maps & Offline Telemetry Cache:** Added **6 map layers** (*Plain*, *Street Map*, *Satellite*, *Topo / Terrain*, *Trail & Cycling*, *Dark Mode*) with parallel tile fetching, **Open in New Window** viewer with floating zoom pill, and `TelemetryCacheHelper` offline fallback.
- **Regional State Submenus, Pro/College Themes & `? Help`:** Grouped 50 U.S. States under **Northeast**, **Midwest**, **South**, and **West** with cached official flags; added **4 South Florida Pro Teams** and **15 College themes** with cached official logos; and added `? Help` / `F1` guides.

## What's New in v1.5.1 (December 29, 2026)

- **Multi-Sport & Fixed-Time Race Planner (`Races → Add a Race...`):** Added multi-sport leg fields (*Triathlon*, *Duathlon*, *Aquabike*), *Fixed Time* mode with *Time (H)* spinner, *Show Past Races* filter, and unsaved-changes confirmation.
- **View-Only Upcoming Races (`Races → Upcoming Races...`):** Streamlined `RaceGoalsForm` into a clean race schedule, countdown, target pace, and taper summary.
- **Weekly & Annual Goals Auto-Sync (`Training → Weekly & Annual Goals...`):** Added `GoalsForm` with live progress bars and `Weekly × 52 ↔ Annual ÷ 52` sync.
- **Reports Suite & Time Bar Chart:** Added `ReportsForm` with **6 CSV-exportable reports** (*Training Log* + daily stacked bar chart, *Health Status* + Garmin Wellness JSON import, *Race Readiness & Taper*, *Volume & Intensity*, *Gear Mileage*, *PRs Summary*) and a **Time Bar Chart** tab.
- **Interactive Maps & Offline Telemetry Cache:** Added **6 map layers** (*Plain*, *Street Map*, *Satellite*, *Topo / Terrain*, *Trail & Cycling*, *Dark Mode*) with parallel tile fetching, **Open in New Window** viewer with floating zoom pill, and `TelemetryCacheHelper` offline fallback.
- **Regional State Submenus, Pro/College Themes & `? Help`:** Grouped 50 U.S. States under **Northeast**, **Midwest**, **South**, and **West** with cached official flags; added **4 South Florida Pro Teams** and **15 College themes** with cached official logos; and added `? Help` / `F1` guides.

## What's New in v1.5.1 (December 29, 2026)

- **Multi-Sport & Fixed-Time Race Planner (`Races → Add a Race...`):** Added multi-sport leg fields (*Triathlon*, *Duathlon*, *Aquabike*), *Fixed Time* mode with *Time (H)* spinner, *Show Past Races* filter, and unsaved-changes confirmation.
- **View-Only Upcoming Races (`Races → Upcoming Races...`):** Streamlined `RaceGoalsForm` into a clean race schedule, countdown, target pace, and taper summary.
- **Weekly & Annual Goals Auto-Sync (`Training → Weekly & Annual Goals...`):** Added `GoalsForm` with live progress bars and `Weekly × 52 ↔ Annual ÷ 52` sync.
- **Reports Suite & Time Bar Chart:** Added `ReportsForm` with **6 CSV-exportable reports** (*Training Log* + daily stacked bar chart, *Health Status* + Garmin Wellness JSON import, *Race Readiness & Taper*, *Volume & Intensity*, *Gear Mileage*, *PRs Summary*) and a **Time Bar Chart** tab.
- **Interactive Maps & Offline Telemetry Cache:** Added **6 map layers** (*Plain*, *Street Map*, *Satellite*, *Topo / Terrain*, *Trail & Cycling*, *Dark Mode*) with parallel tile fetching, **Open in New Window** viewer with floating zoom pill, and `TelemetryCacheHelper` offline fallback.
- **Regional State Submenus, Pro/College Themes & `? Help`:** Grouped 50 U.S. States under **Northeast**, **Midwest**, **South**, and **West** with cached official flags; added **4 South Florida Pro Teams** and **15 College themes** with cached official logos; and added `? Help` / `F1` guides.

## What's New in v1.5.0 (December 2026)

- **195 World Country Themes Grouped by Continent:** Browse **Themes â†’ Country** organized alphabetically under **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Select any U.S. state (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ state flag icons and tailored Light/Dark palettes (including a 4-color Arizona flag theme).
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.
- **UI, GPX & Startup Enhancements:**
  - Direct-click **About** menu item with updated **GPX / FIT / TCX** route and 3D playback summary.
  - Dynamic active theme icon in the top-right status badge (Theme: ...) and custom ThemedToolStripRenderer menu highlights.
  - Embedded Spartan helmet application icon and asynchronous background cache/sync loading for sub-100ms startup.
