---
title: Complete Menu Documentation w/Examples
description: Exhaustive guide to every top-level menu and submenu in SpartanMetrics with usage examples
---

[&larr; Back to SpartanMetrics Documentation](../index.md)

# Complete Menu Documentation w/Examples

This reference documents every top-level menu and submenu item in SpartanMetrics from left to right (**Apps & Devices** through **About**), explaining what each option represents, what it displays, and how to use it.

## 1. Apps & Devices Menu
- **Sync Garmin Connect (API)...:** Downloads new workouts directly from Garmin Connect into your local cache. *Example:* Click after a morning run to pull the activity immediately without exporting .FIT files manually.
- **Load Garmin .FIT Folder...:** Recursively scans a local folder for .FIT files, extracting GPS routes, elevation, lap splits, HR zones, and Aerobic TE. *Example:* Point to C:\Users\<You>\Desktop\GarminFits to backfill an entire race block offline.
- **Sync Strava (Web Login)... & Import Strava Export (.ZIP / .CSV)...:** Connects via Strava OAuth or parses a bulk Strava export .ZIP (ctivities.csv + embedded tracks). *Example:* Import your Strava .zip, then set **Source: All (Unique Entries Only)** to deduplicate overlapping Garmin/Strava sessions.
- **Clear Imported Strava Data:** Removes cached Strava workouts while keeping Garmin and additional sources intact.
- **Import Additional Sources... Submenu:**
  - **Zwift (Auto-Detect Documents\Zwift\Activities or Folder)...:** Imports virtual cycling/running .FIT files from Zwift so indoor trainer sessions count toward weekly volume and CTL.
  - **Wahoo KICKR / ELEMNT (.FIT Folder)...:** Imports .FIT sessions from Wahoo bike computers or smart trainers.
  - **Apple Watch (HealthFit .FIT or export.xml)...:** Imports workouts from HealthFit .FIT files or Apple Health export.xml.
  - **Oura Ring (Workout JSON File)...:** Imports Oura workout summaries and daily recovery metrics.
  - **Polar Flow (.TCX or .FIT File)...:** Parses Polar .TCX or .FIT files into unified workout rows.
  - **Generate Sample Test Files on Desktop (Dev Test):** Generates realistic sample files on your Desktop for offline multi-source testing.
  - **Clear Imported Additional Sources:** Removes cached Zwift, Wahoo, Apple, Oura, and Polar workouts.
- **Edit Selected Workout Notes / RPE... (and the Tag Column):** Opens the journal editor for the selected workout row to assign a **Tag** (Race, Key, Brick, Injury / Pain), rate **RPE (1â€“10)**, log nutrition/hydration notes, and attach gear. *Example:* Tag Saturday's long run as **Key** and set RPE = 8; the **Tag** column immediately displays the badge for instant sorting.
- **Shoe & Bike Gear Mileage Tracker...:** Tracks cumulative distance per shoe/bike against replacement thresholds (e.g., 400 mi / 640 km). *Example:* Tag your trail shoes on every run to monitor remaining midsole lifespan before race day.
- **Multi-Sport Bricks & Stage Races...:** Groups consecutive back-to-back sessions or multi-day stage races into a single combined effort. *Example:* Combine a 45-mile Saturday ride and 5-mile transition run to inspect total brick time and heart rate.

## 2. Themes Menu
- **Available Themes:** **Default (Windows)**, **Miami Dolphins**, **Arizona Cardinals**, **New England Patriots**, **AEK Athens F.C.**, **USA**, **Greece**, and **Spartathlon**, plus Light/Dark mode toggling. *Example:* Toggle Dark Mode for low-glare evening analysis.

## 3. Units Menu
- **Imperial (mi / yd / ft) vs. Metric (km / m):** Converts all workout distances, elevations, paces (/mi vs /km, /100yd vs /100m), PR Medals, and Training Plans globally. *Example:* Switch to **Metric** when preparing for a 50K or 100K ultra.

## 4. Races Menu
- **Race Countdown, Pace Calculator & Goals...:** Configure upcoming A/B/C races, pin a live day countdown badge to the menu bar, and compute goal split paces.
- **UltraSignup Personal Records (PRs)...:** Imports and displays official ultra-marathon race results, distances, finish times, and placements.

## 5. Training Menu
- **Weekly Training Plan... & Monthly Training Plan...:** Interactive 7-day and full-month calendars to schedule planned workouts (Easy, Tempo / Key, Long, Race), track Planned vs. Completed status, and compare planned vs. actual mileage.

## 6. Analytics Menu
- **Pain & Injury Body Map...:** Click anatomical regions (Lower Back, Hips, Quads, Knees, Shins, Achilles/Foot) to log soreness (1â€“10) and notes. Entries within 14 days appear as color-coded heatmap dots (Gold 1â€“3, Dark Orange 4â€“6, Crimson 7â€“10) and plot warning triangles on Fitness_Form. *Example:* Log Right Knee at 6/10 after a downhill run and check Fitness_Form to correlate with ATL spikes.
- **Import Biometrics JSON...:** Imports Oura Ring or Apple Health recovery JSON (HRV, Resting HR, Sleep Score) and updates the live **Readiness Score (1â€“100)** badge on the top menu bar.
- **Training Digest Report (Weekly / Monthly)...:** Generates a 5-section executive report covering volume by sport, CTL/ATL/TSB & ramp status, recovery averages, PR highlights, and pain watchlistâ€”with **Copy Report** and **Export .MD...**.
- **Plan Templates & Smart Rebalancing...:** Builds a 28-day backward-scheduled plan from your **A-Race Date** (*Low-Mileage Ultra*, *Half-Ironman 70.3*, *Masters Recovery*), supports **Shift (+1d)** auto-rebalancing, and syncs directly via **Save to My Plan** / **Remove from Plan**.
- **Heat Strain Pace & Race Fueling Planner...:** Normalizes raw pace for grade (%), temperature (Â°F), and humidity (%), and calculates hourly carbohydrate (g/hr), fluid (oz/hr), and sodium (mg/hr) targets.

## 7. Help Menu
- **Fitness & Form (CTL/ATL/TSB) Guide...:** Quick visual guide explaining Fitness, Fatigue, and Form training zones.
- **User Guide (F1) & User Guide & API Docs (DocFX):** Opens this searchable offline documentation portal.
- **Understanding Aerobic TE:** Explains Garmin's 1.0â€“5.0 Aerobic Training Effect zones.

## 8. About Menu
- **About SpartanMetrics:** Displays version details, system description, author credits, and direct documentation links.


### v1.5.1 Theme & Help Additions
- **Themes Menu**: Organized U.S. States into regional submenus (**Northeast**, **Midwest**, **South**, **West**) with cached state flags, alongside **4 South Florida Pro Teams** (Florida Panthers, Inter Miami CF, Miami Heat, Miami Marlins) and **15 College Teams**.
- **In-Form Help (F1)**: Press F1 or click ? in **Reports**, **Add Race**, **Race Goals**, and **Goals** for worked examples and field guidance.

### Race Pace & Split Calculator (`Training` Menu)
- **Purpose:** Standalone multi-sport calculator (`RacePaceCalculatorForm`) for computing target pace, average speed, and distance-bounded checkpoint splits across **Run**, **Bike**, **Swim**, **Triathlon** (*Sprint*, *Olympic*, *Half Ironman 70.3*, *Full Ironman 140.6*), and **Fixed-Time** duration-capped events.
- **Workflow & Controls:**
  - **1. Event & Mode:** Select a discipline or standard race preset (switching presets automatically resets inputs), or check **Fixed Time** on **Run** or **Bike** to calculate required pace/speed milestones across a fixed `H : M : S` duration.
  - **2. Target Time & Calculate:** Enter target finish duration (`h`, `m`, `s`)—pressing `Tab` highlights the active spinner value for instant entry—and view live KPI summary cards (**Target Pace**, **Average Speed**, **Distance & Goal**) alongside a striped checkpoint split grid.
  - **3. Distance(s):** Enter distances in miles/kilometers for **Run** and **Bike**, yards/meters for **Swim** and **Open Water Swim**, or individual **Swim (`yd`/`m`)**, **Bike (`mi`/`km`)**, and **Run (`mi`/`km`)** legs for **Triathlon**.

### Running Pace Chart & Finish Time Matrix (`Training` Menu)
- **Purpose:** Magazine-style tabular pace reference chart (`RunningPaceMatrixForm`) displaying projected finish times across 19 standard running distances (*1 Mile* through *100 Miles*).
- **Workflow & Controls:**
  - **1. Pace Range & Increment:** Filter columns by pace bracket (**Competitive `5:00–7:30 /mi`**, **Recreational `7:30–10:00 /mi`**, **Endurance / Ultra `10:00–13:00 /mi`**, or **All Paces `5:00–13:00 /mi`**) and toggle **15 sec** or **30 sec** column increments. Each column header displays both **`min/mi`** and **`min/km`** equivalents.
  - **2. Goal Pace Column Highlight:** Enable **Highlight Goal Pace** and set a target `min/mi` pace to highlight the nearest pace column in gold across every distance row.