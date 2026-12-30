# Changelog

All notable changes to **SpartanMetrics** by **Christina Austin** (`@cnaustin`) are documented in this file.

---

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026

### Added
- **Multi-Sport & Fixed-Time Race Entry**: Added multi-sport leg fields, a Fixed Time hour spinner, a past-race filter, and an unsaved-changes prompt to AddRaceForm, plus a view-only RaceGoalsForm.
- **52-Week Goal Auto-Sync**: Updated GoalsForm with automatic 52-week synchronization.
- **Time Bar Chart & Expanded Reports**: Added a Time Bar Chart tab to MainForm and expanded ReportsForm with 6 CSV-exportable reports, including a daily Training Log stacked bar chart and Health Status (CTL/ATL/TSB + Garmin Wellness JSON import).
- **Interactive Maps & Offline Caching**: Added MapTileRenderer and InteractiveMapControl with 6 layers (Plain, Street Map, Satellite, Topo / Terrain, Trail & Cycling, Dark Mode), a floating zoom pill, an Open in New Window viewer, and TelemetryCacheHelper offline tile/telemetry caching.
- **Themes & Regional State Submenus**: Added regional U.S. State submenus (Northeast, Midwest, South, West) with cached flag icons, 4 South Florida Pro Team themes (Florida Panthers, Inter Miami CF, Miami Heat, Miami Marlins), and 15 College themes with cached logos.
- **Contextual Help Dialogs (F1)**: Added FormHelpDialog with ? Help buttons, F1 shortcuts, and worked examples across ReportsForm, AddRaceForm, RaceGoalsForm, and GoalsForm.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026
- Unified `FormHelpDialog` across Reports, Fitness & Form, GPX Course Solver, Weekly Training Plan (all sports), Aerobic TE, Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup PRs with theme-adaptive accents, `EXAMPLES`, and auto-fit height without scrollbars.
- Added custom 28x28 circular GPS watch + wireless sync icon for `Apps & Devices`, luminance-aware dropdown menu text contrast, and snug borderless `About SpartanMetrics` sizing.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes â†’ Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/27/2026

### Added
* **GPX Course Pacing & Aid-Station Fueling Solver (`CourseSimulationForm`):**
  * **Route & Checkpoint Parsing (`GpxCourseParser`, `GpxWaypointExtractor`):** Parses `.GPX` race routes and extracts course checkpoints (`CP`) with automatic waypoint naming and distance alignment.
  * **DEM Elevation Enrichment (`DemElevationEnricher`):** Fetches and enriches missing or noisy elevation data across `.GPX` routes.
  * **Physics, Fatigue & Thermal Pacing Engine (`CoursePhysicsAndFuelingSolver`, `CourseSegmentPhysics`, `CourseLegIntegrator`):** Simulates checkpoint-by-checkpoint arrival times, leg moving paces, aid-station stop durations (`Standard` vs. `Major/Crew/Medical`), fatigue drift, day/night temperature shifts, and humidity strain.
  * **Aid-Station Fueling & Exports (`CourseSimulationExporter`):** Models cumulative carbohydrates (`g`), fluids (`mL`), and sodium (`mg`), with one-click **Export Crew CSV**, **Copy Pace Band**, **Fill Race Goal**, and **Clear Inputs** actions, plus Target Race auto-population.
* **DocFX Documentation Updates:** Updated `planning-and-recovery.md` and `menu-reference.md` with worked examples and GPX Course Pacing & Fueling Solver instructions.

---

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026
- Unified `FormHelpDialog` across Reports, Fitness & Form, GPX Course Solver, Weekly Training Plan (all sports), Aerobic TE, Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup PRs with theme-adaptive accents, `EXAMPLES`, and auto-fit height without scrollbars.
- Added custom 28x28 circular GPS watch + wireless sync icon for `Apps & Devices`, luminance-aware dropdown menu text contrast, and snug borderless `About SpartanMetrics` sizing.

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes â†’ Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/25/2026

### Added
* **Structured Interval Workout Builder (`StructuredWorkoutEngine`, `StructuredWorkoutBuilderForm`):** Multi-step interval builder for Bike (`% FTP`), Run (`% Threshold Pace`), and Swim (`% CSS`) with Garmin `.fit` (USB `GARMIN\NewFiles` auto-detect), Zwift `.zwo`, and Wahoo `.mrc` export.
* **Duration Curve & Threshold Estimator (`DurationCurveEngine`, `DurationCurveForm`):** `1mâ€“3h` All-Time, 90-day, and 30-day curves with Critical Pace (`CS`), Critical Swim Speed (`CSS`), `eFTP`, and `D'/W'` anaerobic reserve.
* **Aerobic Decoupling & 80/20 Polarized Audit (`PolarizedAndDecouplingEngine`, `PolarizedAndDecouplingForm`):** Seiler 3-zone intensity balance audit plus Efficiency Factor (`EF`) and Cardiac Drift % durability scoring.
* **Future Taper PMC Simulator & ACWR Guardrails (`TaperAndAcwrEngine`, `TaperAndAcwrForm`):** Forward `CTL`/`ATL`/`TSB` race taper projection (`+10` to `+25` peak zone) and `ACWR` injury-risk guardrails.
* **OS/Data-Source Themes, Persistent Date Formats & UI Polish:** Added Apple, Linux, and Source themes, Custom Theme Builder, persistent date formatting, rounded KPI cards, Readiness `?` help dialog, and edge-sharpened transparent Spartan logo.

### Fixed
* Resolved XML documentation, nullable reference, and assembly warnings for a 0-warning build.

---

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026
- Unified `FormHelpDialog` across Reports, Fitness & Form, GPX Course Solver, Weekly Training Plan (all sports), Aerobic TE, Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup PRs with theme-adaptive accents, `EXAMPLES`, and auto-fit height without scrollbars.
- Added custom 28x28 circular GPS watch + wireless sync icon for `Apps & Devices`, luminance-aware dropdown menu text contrast, and snug borderless `About SpartanMetrics` sizing.

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes â†’ Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/24/2026

### Added
* **Analytics & Race-Planning Tools:** Pain & Injury Body Map, Import Biometrics JSON, Weekly/Monthly Training Digest Report, Plan Templates & Smart Rebalancing, Heat Strain Pace & Race Fueling Planner, and Readiness & PR Medals.
* **Expanded Multi-Source Imports:** Added native import support and cross-source deduplication for Zwift, Wahoo KICKR / ELEMNT, Apple Watch (HealthFit `.FIT` / `export.xml`), Oura Ring (`.JSON`), and Polar Flow (`.TCX` / `.FIT`).
* **UI & Documentation Upgrades:** Custom 32x32 window title bar, uniform 28x28 menu icons, updated About dialog, printable Handbook PDF (`SpartanMetrics.pdf`) with clickable TOC and Mermaid architecture diagrams, interactive Send Feedback page, and live GitHub Pages documentation portal.

---

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026
- Unified `FormHelpDialog` across Reports, Fitness & Form, GPX Course Solver, Weekly Training Plan (all sports), Aerobic TE, Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup PRs with theme-adaptive accents, `EXAMPLES`, and auto-fit height without scrollbars.
- Added custom 28x28 circular GPS watch + wireless sync icon for `Apps & Devices`, luminance-aware dropdown menu text contrast, and snug borderless `About SpartanMetrics` sizing.

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes â†’ Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/23/2026

### Added
* **Interactive Analytics & Grid Enhancements:** Real-time Live Search filter, sortable columns with white `â–²` / `â–¼` sort arrows, `â˜…` (Race/Key) and `ðŸ“` (Notes/Gear/RPE) Tag badges, and full Imperial/Metric unit sync across paces, KPI cards, and Excel exports.
* **Muted Nordic Chart Palette:** Updated all ScottPlot 5 visualizations (`Fitness_Form`, Volume, HR Trends, Donut, Weekly Stacked Volume) to a cohesive, low-glare Muted Nordic palette.
* **Drag-and-Drop & Copy/Paste Training Plans:** Drag-and-drop card reordering across Weekly and Monthly calendars plus `Ctrl + C`, `Ctrl + V`, duplicate, and `Delete` shortcuts.
* **Reporting & Docs:** Added bold `TOTAL` summary rows to multi-sheet ClosedXML Excel exports and regenerated DocFX XML API documentation.

---

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/29/2026
- Unified `FormHelpDialog` across Reports, Fitness & Form, GPX Course Solver, Weekly Training Plan (all sports), Aerobic TE, Training Digest, Heat Strain & Race Fueling Planner, and UltraSignup PRs with theme-adaptive accents, `EXAMPLES`, and auto-fit height without scrollbars.
- Added custom 28x28 circular GPS watch + wireless sync icon for `Apps & Devices`, luminance-aware dropdown menu text contrast, and snug borderless `About SpartanMetrics` sizing.

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes â†’ Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28Ã—28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes â†’ State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes â†’ Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 2026-12-30

### Added
- **Life, Training & Racing Calendar (\CalendarForm\):** Added interactive monthly planner and daily checklist for **Errands**, **Appointments**, recurring **Chores** (*Weekly*, *Bi-Weekly*, *Monthly*), and **Travel** with per-sport workout overlays, target race overlays, \Last Workout\ navigation, and \FormHelpDialog\ documentation.
- **7-Day Weekly Chart Layout:** Divided \This Week\ bar charts into 7 distinct daily columns (*Mon–Sun*) with vertical panel dividers and horizontal date ticks.
- **Workout Deletion:** Added right-click context menu (**Remove Selected Workout...**) and \Delete\ key support on \dgvWorkouts\ with persistent removal across Garmin, Strava, and multi-source caches.

### Changed
- **Concise Activity Labels:** Normalized sport names to **Swim**, **Bike**, **Run**, **Walk**, and **Hike** across the calendar and dashboard charts.
- **Version Banner:** Updated application version banner to **1.5.4**.

### Fixed
- **Weekly Training Plan Status Evaluation:** Fixed \WeeklyPlanManager\ auto-match logic so future sessions remain \Planned\ across year boundaries and matched sessions are not overwritten as \Missed\.

## - 2026-12-29

- **Unified Sync & Import Dialogs Across All Connected Platforms:** Upgraded **Oura Ring** (`Sync Oura Ring (API Token)...` via Oura Cloud v2 API + `Import Oura Ring (.JSON File)...`), **Zwift**, **Wahoo KICKR / ELEMNT**, **Apple Watch** (`HealthFit .FIT` / `export.xml`), **Polar Flow**, **Garmin (`Load Garmin .FIT Folder...`)**, and **Strava (`Import Strava Export`)** to open consistent, theme-aware Step 1 / Step 2 card dialogs with File Explorer pickers before importing.
- **Matching Dialog Icons & Distinct Import Badges:** Updated all device dialogs to display their matching platform icons in the title bar, rendered the true Oura `O` mark, and added a gold download arrow badge (`CreateImportIcon`) on local file/folder import items to distinguish them from cloud sync items at a glance.
- **Auto-Sized `? Help` / `F1` Guides with Working Examples:** Added top-right `? Help` buttons and `F1` shortcuts across every device sync and import screen—including step-by-step instructions, cloud-vs-local comparisons (plus Apple Health's on-device export guide), and concrete **Working Examples**—with automatic dialog height sizing in `FormHelpDialog`.
- **Reorganized `Apps & Devices`, `Training`, and `Analytics` Menus:** Promoted all 7 connected platforms directly into `Apps & Devices` grouped cleanly with separators, gated developer sample-data tools behind `#if DEBUG`, moved workout notes, gear mileage, bricks/stage races, and the structured workout builder into `Training`, and moved physiological modeling tools (`Duration Curve`, `Aerobic Decoupling & 80/20 Audit`, `Future Taper PMC & ACWR`) into `Analytics`.
- **Dark Mode Elevation & Menu Contrast Fixes:** Brightened the elevation profile curve and shaded fill (`#BAE6FD`) when Dark Mode is enabled for clear readability against dark canvases, and computed menu bar text contrast directly from `MenuBg` luminance so menu titles remain crisp in both Light and Dark modes across every theme.

## - 12/23/2026

### Added
* Initial self-contained Windows (`win-x64`) desktop release featuring Garmin `.FIT` / API & Strava sync, cross-source deduplication, `Fitness_Form` PMC chart (`CTL` / `ATL` / `TSB`), `PR Medals` tab, interactive ScottPlot 5 charts, multi-sheet ClosedXML Excel export, and local JSON storage in `%AppData%\SpartanMetrics\`.


