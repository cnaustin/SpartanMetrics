# SpartanMetrics

[![Download Latest Release](https://img.shields.io/github/v/release/cnaustin/SpartanMetrics?style=for-the-badge&label=Download%20Latest%20Release&color=2ea44f&logo=github)](https://github.com/cnaustin/SpartanMetrics/releases/latest/download/SpartanMetrics-win-x64.zip)
[![Online Docs](https://img.shields.io/badge/Docs-GitHub_Pages-005A9C?style=for-the-badge&logo=readthedocs&logoColor=white)](https://cnaustin.github.io/SpartanMetrics/)

**SpartanMetrics** is a local-first Windows desktop endurance analytics, training planner, and race-pacing suite built on **.NET 11 (Windows Forms)**, **ScottPlot 5**, and **ClosedXML**. All data stays locally in `%AppData%\SpartanMetrics\`.

---

## Core Capabilities

- **Multi-Source Sync & Offline Cache:** Unify Garmin, Strava, Apple Watch, Zwift, Wahoo, Oura, Polar, and UltraSignup with duplicate detection and local offline telemetry caching.
- **Performance, Load & Time Analytics:** Model CTL/ATL/TSB load, 1m-3h Duration Curves (CS, CSS, eFTP, D'/W'), Aerobic Decoupling, 80/20 Audits, Future Taper/ACWR, Biometric Readiness, Time Bar Charts, and PR Medals.
- **Interactive Maps & GPX Course Solver:** Explore 6 map layers with Open in New Window zoom controls, DEM elevation enrichment, checkpoint extraction, thermal/fatigue splits, Crew CSV, and Pace Band export.
- **Race Planner, 52-Week Goals & Workouts:** Plan single-sport, multi-sport, and Fixed-Time races; auto-sync 52-week Run/Bike/Swim goals; build .fit/.zwo/.mrc workouts; manage drag-and-drop calendars; and track soreness on the Pain Body Map.
- **6-View Reports, Excel & 275+ Themes:** Export 6 CSV reports, 8-sheet formula Excel workbooks, and Digests; customize OS/SBC, Pro/College Team, 195 Country, and 50 Regional U.S. State themes; and press F1 or ? Help anywhere.

## Release History

| Version | Date | Key Additions |
| :--- | :--- | :--- |
| **v1.5.5 (Current)** | 12/31/2026 | Added standalone **Race Pace & Split Calculator** (`RacePaceCalculatorForm`) with KPI cards, distance-bounded splits, `Fixed Time` Run/Bike mode, yard/meter Swim inputs, and Triathlon presets, plus **Running Pace Chart & Matrix** (`RunningPaceMatrixForm`) with dual `min/mi` & `min/km` columns and goal-pace highlighting. |
| **v1.5.4** | 12/30/2026 | Added **Life, Training & Racing Calendar** (errands, appointments, recurring chores, travel & per-sport workout overlays), **7-Day Weekly View** on the main chart, short sport labels (**Swim / Bike / Run**), right-click / `Delete` workout removal, and cross-year **Weekly Training Plan** status fix. |
| **v1.5.3** | 12/29/2026 | Unified `FormHelpDialog` across every screen with theme-adaptive accents, framed cards, `EXAMPLES`, auto-fit height without scrollbars, 28x28 circular GPS watch `Apps & Devices` icon, high-contrast dropdown menus, and snug borderless `About` dialog. |
| **v1.5.2** | 12/29/2026 | Unified Sync & Import dialogs for all 7 devices, distinct Sync/Import icons, auto-sized ? Help guides with Working Examples, reorganized Training/Analytics menus, and Dark Mode elevation & menu contrast fixes. |
| **v1.5.1** | 12/29/2026 | Multi-sport & Fixed-Time Race Planner, view-only Upcoming Races, 52-week Goals auto-sync, 6-view Reports Suite, Time Bar Chart, 6-layer Interactive Maps, Offline Telemetry Cache, regional State submenus, South Florida Pro & 15 College themes, and `? Help` / `F1` guides. |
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
   * **First-time Windows SmartScreen prompt:** Because `SpartanMetrics.exe` is a newly compiled open-source executable without a paid commercial code-signing certificate, Windows Defender SmartScreen flags downloaded builds from an *"Unknown publisher"*. Click **More info - Run anyway** to unblock and launch the app (you only need to do this once per release).

### Option 2: Build from Source (.NET 11 SDK)
```powershell
git clone https://github.com/cnaustin/SpartanMetrics.git
cd SpartanMetrics/SpartanMetrics
dotnet run --project SpartanMetrics
```

---

## Feedback, Bug Reports & Feature Requests

Have an idea for a new endurance metric, file importer, chart, or pacing tool-or ran into a bug?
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

## What's New in v1.5.5 (December 31, 2026)

- **Multi-Sport Race Pace, Speed & Split Calculator (`Training` Menu):** Added `RacePaceCalculatorForm` featuring accent-striped **Event & Mode**, **Target Time**, and **Distance(s)** cards, live KPI summary cards (**Target Pace**, **Average Speed**, **Distance & Goal**), distance-bounded checkpoint split tables, `Fixed Time` toggle for Run and Bike events, yard/meter Swim inputs, prepopulated **Triathlon** presets (*Sprint*, *Olympic*, *Half Ironman 70.3*, *Full Ironman 140.6*), Tab select-all navigation, custom stopwatch icon, and `? Help` worked examples.
- **Running Pace Chart & Finish Time Matrix (`Training` Menu):** Added `RunningPaceMatrixForm` providing a magazine-style tabular pace reference chart across 19 standard running distances (*1 Mile* through *100 Miles*) with dual `min/mi` and `min/km` column headers, selectable pace brackets (*Competitive*, *Recreational*, *Endurance / Ultra*, *All Paces*), `15s` / `30s` step increments, and gold goal-pace column highlighting.

## What's New in v1.5.4 (December 30, 2026)

- **Life, Training & Racing Calendar (`Calendar` Menu):** Added a split-pane monthly planner and daily checklist supporting **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** entries alongside color-coded daily workouts (**Swim**, **Bike**, **Run**, **Walk**, **Hike**) and target races, with category filter chips, `Last Workout` jump button, non-closing `Save`, and unified theme-accent action buttons + \? Help\ / `F1` guide.
- **7-Day Weekly Bar Chart View (`This Week`):** Divided the main dashboard bar chart into 7 distinct daily panels (*Mon–Sun*) with vertical dividers, alternating shading, horizontal day labels, and per-day bar sizing.
- **Concise Sport Labels & Mistaken Workout Removal:** Standardized sport badges and chart legends to **Swim**, **Bike**, **Run**, **Walk**, and **Hike**, and added right-click (**Remove Selected Workout...**) and `Delete` key removal on the main workouts table with multi-source cache persistence.
- **Weekly Training Plan Status Fix:** Fixed `WeeklyPlanManager.AutoMatch` so future sessions across the December–January year boundary remain `Planned` and matched workouts retain `Completed` / `Partial` status instead of being overwritten to `Missed`.

## What's New in v1.5.3 (December 29, 2026)

- **Unified Theme-Adaptive `FormHelpDialog` Across All Views:** Routed Reports, Fitness & Form, GPX Course Solver (with Imperial/Metric unit-aware examples), Weekly Training Plan (generalized across all supported sports), Understanding Aerobic TE, Weekly & Monthly Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup Official PRs through `FormHelpDialog` with theme-matched accents, framed cards, `\u25C6` diamond bullets, `EXAMPLES` headings, and auto-sized height with no scrollbars.
- **Modern Pill Action Buttons & High-Contrast Dark Mode UI:** Standardized rounded pill styling across Help, Save, Close, and GPX Solver action buttons, added luminance-aware dropdown menu text contrast in `ThemedToolStripRenderer`, and enhanced Dark Mode accent visibility.
- **Custom 28×28 `Apps & Devices` GPS Smartwatch Icon & Snug `About` Dialog:** Replaced the generic grid icon with a circular GPS fitness watch + heart-rate pulse + wireless sync badge and tightened the borderless `About SpartanMetrics` layout.

## What's New in v1.5.2 (December 29, 2026)

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## What's New in v1.5.1 (December 29, 2026)

- **Multi-Sport & Fixed-Time Race Planner (`Races - Add a Race...`):** Added multi-sport leg fields (*Triathlon*, *Duathlon*, *Aquabike*), *Fixed Time* mode with *Time (H)* spinner, *Show Past Races* filter, and unsaved-changes confirmation.
- **View-Only Upcoming Races (`Races - Upcoming Races...`):** Streamlined `RaceGoalsForm` into a clean race schedule, countdown, target pace, and taper summary.
- **Weekly & Annual Goals Auto-Sync (`Training - Weekly & Annual Goals...`):** Added `GoalsForm` with live progress bars and `Weekly - 52 - Annual - 52` sync.
- **Reports Suite & Time Bar Chart:** Added `ReportsForm` with **6 CSV-exportable reports** (*Training Log* + daily stacked bar chart, *Health Status* + Garmin Wellness JSON import, *Race Readiness & Taper*, *Volume & Intensity*, *Gear Mileage*, *PRs Summary*) and a **Time Bar Chart** tab.
- **Interactive Maps & Offline Telemetry Cache:** Added **6 map layers** (*Plain*, *Street Map*, *Satellite*, *Topo / Terrain*, *Trail & Cycling*, *Dark Mode*) with parallel tile fetching, **Open in New Window** viewer with floating zoom pill, and `TelemetryCacheHelper` offline fallback.
- **Regional State Submenus, Pro/College Themes & `? Help`:** Grouped 50 U.S. States under **Northeast**, **Midwest**, **South**, and **West** with cached official flags; added **4 South Florida Pro Teams** and **15 College themes** with cached official logos; and added `? Help` / `F1` guides.


## What's New in v1.5.0 (December 2026)

- **195 World Country Themes Grouped by Continent:** Browse **Themes - Country** organized alphabetically under **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28-28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Select any U.S. state (Alabama through Wyoming) under **Themes - State** with custom GDI+ state flag icons and tailored Light/Dark palettes (including a 4-color Arizona flag theme).
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes - Operating System**.
- **UI, GPX & Startup Enhancements:**
  - Direct-click **About** menu item with updated **GPX / FIT / TCX** route and 3D playback summary.
  - Dynamic active theme icon in the top-right status badge (Theme: ...) and custom ThemedToolStripRenderer menu highlights.
  - Embedded Spartan helmet application icon and asynchronous background cache/sync loading for sub-100ms startup.

