# Changelog

All notable changes to **SpartanMetrics** by **Christina Austin** (`@cnaustin`) are documented in this file.

---

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes → Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28×28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes → State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes → Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 12/27/2026

### Added
* **GPX Course Pacing & Aid-Station Fueling Solver (`CourseSimulationForm`):**
  * **Route & Checkpoint Parsing (`GpxCourseParser`, `GpxWaypointExtractor`):** Parses `.GPX` race routes and extracts course checkpoints (`CP`) with automatic waypoint naming and distance alignment.
  * **DEM Elevation Enrichment (`DemElevationEnricher`):** Fetches and enriches missing or noisy elevation data across `.GPX` routes.
  * **Physics, Fatigue & Thermal Pacing Engine (`CoursePhysicsAndFuelingSolver`, `CourseSegmentPhysics`, `CourseLegIntegrator`):** Simulates checkpoint-by-checkpoint arrival times, leg moving paces, aid-station stop durations (`Standard` vs. `Major/Crew/Medical`), fatigue drift, day/night temperature shifts, and humidity strain.
  * **Aid-Station Fueling & Exports (`CourseSimulationExporter`):** Models cumulative carbohydrates (`g`), fluids (`mL`), and sodium (`mg`), with one-click **Export Crew CSV**, **Copy Pace Band**, **Fill Race Goal**, and **Clear Inputs** actions, plus Target Race auto-population.
* **DocFX Documentation Updates:** Updated `planning-and-recovery.md` and `menu-reference.md` with worked examples and GPX Course Pacing & Fueling Solver instructions.

---

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes → Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28×28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes → State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes → Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 12/25/2026

### Added
* **Structured Interval Workout Builder (`StructuredWorkoutEngine`, `StructuredWorkoutBuilderForm`):** Multi-step interval builder for Bike (`% FTP`), Run (`% Threshold Pace`), and Swim (`% CSS`) with Garmin `.fit` (USB `GARMIN\NewFiles` auto-detect), Zwift `.zwo`, and Wahoo `.mrc` export.
* **Duration Curve & Threshold Estimator (`DurationCurveEngine`, `DurationCurveForm`):** `1m–3h` All-Time, 90-day, and 30-day curves with Critical Pace (`CS`), Critical Swim Speed (`CSS`), `eFTP`, and `D'/W'` anaerobic reserve.
* **Aerobic Decoupling & 80/20 Polarized Audit (`PolarizedAndDecouplingEngine`, `PolarizedAndDecouplingForm`):** Seiler 3-zone intensity balance audit plus Efficiency Factor (`EF`) and Cardiac Drift % durability scoring.
* **Future Taper PMC Simulator & ACWR Guardrails (`TaperAndAcwrEngine`, `TaperAndAcwrForm`):** Forward `CTL`/`ATL`/`TSB` race taper projection (`+10` to `+25` peak zone) and `ACWR` injury-risk guardrails.
* **OS/Data-Source Themes, Persistent Date Formats & UI Polish:** Added Apple, Linux, and Source themes, Custom Theme Builder, persistent date formatting, rounded KPI cards, Readiness `?` help dialog, and edge-sharpened transparent Spartan logo.

### Fixed
* Resolved XML documentation, nullable reference, and assembly warnings for a 0-warning build.

---

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes → Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28×28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes → State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes → Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 12/24/2026

### Added
* **Analytics & Race-Planning Tools:** Pain & Injury Body Map, Import Biometrics JSON, Weekly/Monthly Training Digest Report, Plan Templates & Smart Rebalancing, Heat Strain Pace & Race Fueling Planner, and Readiness & PR Medals.
* **Expanded Multi-Source Imports:** Added native import support and cross-source deduplication for Zwift, Wahoo KICKR / ELEMNT, Apple Watch (HealthFit `.FIT` / `export.xml`), Oura Ring (`.JSON`), and Polar Flow (`.TCX` / `.FIT`).
* **UI & Documentation Upgrades:** Custom 32x32 window title bar, uniform 28x28 menu icons, updated About dialog, printable Handbook PDF (`SpartanMetrics.pdf`) with clickable TOC and Mermaid architecture diagrams, interactive Send Feedback page, and live GitHub Pages documentation portal.

---

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes → Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28×28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes → State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes → Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 12/23/2026

### Added
* **Interactive Analytics & Grid Enhancements:** Real-time Live Search filter, sortable columns with white `▲` / `▼` sort arrows, `★` (Race/Key) and `📝` (Notes/Gear/RPE) Tag badges, and full Imperial/Metric unit sync across paces, KPI cards, and Excel exports.
* **Muted Nordic Chart Palette:** Updated all ScottPlot 5 visualizations (`Fitness_Form`, Volume, HR Trends, Donut, Weekly Stacked Volume) to a cohesive, low-glare Muted Nordic palette.
* **Drag-and-Drop & Copy/Paste Training Plans:** Drag-and-drop card reordering across Weekly and Monthly calendars plus `Ctrl + C`, `Ctrl + V`, duplicate, and `Delete` shortcuts.
* **Reporting & Docs:** Added bold `TOTAL` summary rows to multi-sheet ClosedXML Excel exports and regenerated DocFX XML API documentation.

---

## [v1.5.0] - 12/28/2026

### Added
- **195 World Country Themes Grouped by Continent:** Organized **Themes → Country** alphabetically into **Africa**, **Asia**, **Europe** (with EU flag), **North America**, **Oceania**, and **South America**, each with Light/Dark palettes and lazy-loaded 28×28 GDI+ flag icons.
- **All 50 U.S. State Themes:** Added all 50 U.S. states (Alabama through Wyoming) under **Themes → State** with custom GDI+ flag icons and Light/Dark palettes, including a dedicated 4-color Arizona state flag theme.
- **Expanded Operating System & SBC Themes:** Added **Raspberry Pi OS**, **Arduino UNO Q**, **NVIDIA Jetson**, **BeagleBone / BeagleBoard OS**, **Orange / Banana / Radxa**, and **ASUS Tinker Board** under **Themes → Operating System**.

### Changed & Improved
- **Menu & UI Polish:** Replaced the single-item **About** dropdown with a direct-click **About** menu button, updated the About summary for **GPX / FIT / TCX** routes and 3D playback, added a dynamic active theme icon to the top-right status badge, embedded the Spartan helmet application icon, and introduced a custom ThemedToolStripRenderer.
- **Faster Startup:** Deferred flag icon generation to submenu DropDownOpening and moved cached workout/GPX loads and startup Garmin sync onto background threads for sub-100ms startup.

## - 12/23/2026

### Added
* Initial self-contained Windows (`win-x64`) desktop release featuring Garmin `.FIT` / API & Strava sync, cross-source deduplication, `Fitness_Form` PMC chart (`CTL` / `ATL` / `TSB`), `PR Medals` tab, interactive ScottPlot 5 charts, multi-sheet ClosedXML Excel export, and local JSON storage in `%AppData%\SpartanMetrics\`.
