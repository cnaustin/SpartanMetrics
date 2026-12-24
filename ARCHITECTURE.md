[&larr; Back to SpartanMetrics Documentation](index.html)

# SpartanMetrics &mdash; Software Architecture

Welcome to SpartanMetrics, an all-in-one Windows desktop endurance analytics, reporting, and race-planning application built on .NET 11 (C# / Windows Forms), ScottPlot 5, and ClosedXML. SpartanMetrics unifies workout telemetry, recovery biometrics, and official race results across connected apps and devices&mdash;including Garmin (.FIT files and API), Strava (OAuth2 API, WebView2 sync, and archive exports), Apple Watch, Zwift, Wahoo KICKR, Polar, Oura Ring, and UltraSignup&mdash;into a single local-first performance dashboard, adaptive training planner, race calculator, and multi-sheet Excel & Markdown report generator.

## 1. Technology Stack

- **Desktop UI (.NET 11 WinForms):** Multi-theme desktop views, custom-drawn controls, interactive charts, and grids
- **Charts & Visualization (ScottPlot 5):** Interactive PMC (CTL/ATL/TSB) zones, pain markers, HR trends, splits, and GPS elevation
- **Embedded Browser (Microsoft Edge WebView2):** Authenticated session capture for Strava and DOM/iframe scraping for UltraSignup
- **Binary & Multi-Source Telemetry:** Garmin FIT SDK, `AdditionalSourceImporter`, and `BiometricImporterMapper` parsing `.FIT`, `.TCX`, `.XML`, `.CSV`, and `.JSON` across Garmin, Strava, Zwift, Wahoo, Apple, Polar, and Oura
- **Spreadsheet & Digest Export:** ClosedXML 8-sheet `.xlsx` workbooks with live formulas plus `TrainingDigestGenerator` Markdown/text digests
- **Local Persistence (`%AppData%\SpartanMetrics\`):** Offline-first JSON storage for workouts, biometrics, plans, PRs, pain logs, gear, and race goals
- **API & User Documentation:** DocFX + `LocalDocsServer` local HTTP documentation server with path-traversal protection

## 2. High-Level System Architecture

```mermaid
%%{init: {"theme": "base", "themeVariables": {"fontSize": "16px", "primaryColor": "#1d4ed8", "primaryTextColor": "#ffffff", "primaryBorderColor": "#93c5fd", "lineColor": "#93c5fd", "secondaryColor": "#1e3a8a", "tertiaryColor": "#0f172a"}}}%%
flowchart TB
    subgraph Sources["1. Connected Apps, Devices & Local Files"]
        S1["Garmin (.FIT & API)"]
        S2["Strava (OAuth2, WebView2 & ZIP/CSV)"]
        S3["Zwift & Wahoo KICKR (.FIT)"]
        S4["Apple Watch & Polar (.FIT / .TCX / .XML)"]
        S5["Oura Ring & Biometrics (.JSON)"]
        S6["UltraSignup (WebView2 PRs)"]
    end
    subgraph Ingestion["2. Data Ingestion & Normalization Layer"]
        I1["GarminReader / GarminFitReader / GarminApiClient"]
        I2["StravaService / StravaApiClient / StravaArchiveImporter"]
        I3["AdditionalSourceImporter & BiometricImporterMapper"]
        I4["UltraSignupClient"]
    end
    subgraph Storage["3. Local JSON Storage (%AppData%\\SpartanMetrics\\)"]
        DB[("garmin_workouts.json, strava_workouts.json, additional_workouts.json<br/>biometrics_history.json, pain_injury_log.json, ignored_pr_medals.json<br/>weekly_plan.json, ultrasignup_prs.json, workout_notes_gear.json")]
    end
    subgraph Logic["4. Core Business Logic & Analytics Layer"]
        L1["DashboardLogic (Deduplication, CTL/ATL/TSB, Taper Math)"]
        L2["PerformanceAnalyticsEngine & PmcChartEnhancer (Readiness, Ramp Alerts, PR Medals)"]
        L3["WeeklyPlanManager & TrainingPlanTemplateEngine (Backward Plans & Smart Rebalancing)"]
        L4["RaceFuelingAndEnvironmentEngine & WorkoutHelper (Heat/Grade Pace, Fueling, Bricks & Gear)"]
    end
    subgraph UI["5. Presentation & Export Layer (WinForms + DocFX)"]
        U1["MainForm & MainForm.AnalyticsHooks (Dashboard, Charts, Readiness Badge & PR Medals Tab)"]
        U2["PainInjuryDialogForm, TrainingDigestDialogForm, PlanTemplatesDialogForm & RaceFuelingDialogForm"]
        U3["WeeklyTrainingPlanForm, MonthlyTrainingPlanForm, RaceGoalsForm & UltraSignupPrForm"]
        U4["ExcelReport (ClosedXML 8-Sheet) & LocalDocsServer (DocFX)"]
    end
    Sources --> Ingestion --> Storage --> Logic --> UI
    classDef blueNode fill:#1d4ed8,stroke:#93c5fd,stroke-width:1.5px,color:#ffffff;
    classDef dbNode fill:#1e40af,stroke:#93c5fd,stroke-width:2px,color:#ffffff;
    class S1,S2,S3,S4,S5,S6,I1,I2,I3,I4,L1,L2,L3,L4,U1,U2,U3,U4 blueNode;
    class DB dbNode;
    style Sources fill:#cbd5e1,stroke:#1d4ed8,stroke-width:2px,color:#0f172a;
    style Ingestion fill:#cbd5e1,stroke:#1d4ed8,stroke-width:2px,color:#0f172a;
    style Storage fill:#cbd5e1,stroke:#1d4ed8,stroke-width:2px,color:#0f172a;
    style Logic fill:#cbd5e1,stroke:#1d4ed8,stroke-width:2px,color:#0f172a;
    style UI fill:#cbd5e1,stroke:#1d4ed8,stroke-width:2px,color:#0f172a;
```

## 3. Architectural Layers & Component Responsibilities

### A. Presentation Layer (WinForms UI)
- **MainForm & MainForm.AnalyticsHooks:** Primary dashboard shell hosting date/sport/source filters, KPI cards, interactive ScottPlot 5 charts (60-day warmup CTL/ATL/TSB Form zones, 7-day ramp alerts, and pain correlation markers), the live Readiness Score badge, the PR Medals tab, and the global Light/Dark `ThemePalette` switcher (8 named themes x 2 modes = 16 palettes).
- **Analytics & Planning Dialogs:** `PainInjuryDialogForm` (interactive anatomical soreness body map), `TrainingDigestDialogForm` (Weekly/Monthly executive digests), `PlanTemplatesDialogForm` (backward-scheduled 4-week plans with +1d smart rebalancing), and `RaceFuelingDialogForm` (grade/heat pace normalization and carb/fluid/sodium targets).
- **Calendar & Race Dialogs:** `WeeklyTrainingPlanForm` & `MonthlyTrainingPlanForm` (Monday-Sunday weekly board and monthly calendar with Planned vs. Completed tracking and 16 sport icons), `RaceGoalsForm` (race countdowns and goal split paces), and `UltraSignupPrForm` (official ultra-marathon PR history).

### B. Core Business Logic & Analytics Layer
- **DashboardLogic:** Multi-source workout filtering, cross-source deduplication (`All (Unique Entries Only)`), `hrTSS` / TRIMP `CTL/ATL/TSB` modeling, race taper scheduling, and heart-rate zone color mapping.
- **PerformanceAnalyticsEngine & PmcChartEnhancer:** Computes 7-day CTL ramp rate alerts (`>5.0` Elevated, `>8.0` High Risk), synthesizes daily Readiness scores (`1-100`) from HRV/RHR/Sleep/TSB, extracts 90-Day, Yearly, and All-Time PR medals, and renders shaded Form bands and pain triangles.
- **WeeklyPlanManager & TrainingPlanTemplateEngine:** Manages `weekly_plan.json` persistence, automatic workout-to-plan matching (`AutoMatchRange`), canonical Imperial/Metric conversions, backward-scheduled mesocycle generation, and collision-free schedule rebalancing.
- **RaceFuelingAndEnvironmentEngine & WorkoutHelper:** Normalizes raw pace for uphill grade, temperature, and humidity; calculates hourly carb, fluid, and sodium targets; detects multi-sport bricks (15-45 minute transition gap) and stage races; and tracks shoe/bike mileage.

### C. Data Ingestion & External Services Layer
- **GarminReader, GarminFitReader & GarminApiClient:** Decodes binary `.FIT` activity files and syncs incremental activities from Garmin Connect.
- **StravaService, StravaApiClient & StravaArchiveImporter:** Supports Strava OAuth2 token refresh, WebView2 session sync, and bulk `.ZIP` / `.CSV` archive imports.
- **AdditionalSourceImporter & BiometricImporterMapper:** Imports workouts and recovery biometrics from Zwift, Wahoo KICKR / ELEMNT, Apple Watch (HealthFit `.FIT` & `export.xml`), Oura Ring (`.JSON`), and Polar Flow (`.TCX` / `.FIT`), with automatic resting HR baseline fallback.
- **UltraSignupClient:** Queries public participant pages via WebView2, normalizes ultra distances (50K, 50 Mile, 100K, 100 Mile, 24 Hour, Spartathlon), and computes official PRs.

### D. Reporting & Local Documentation Layer
- **ExcelReport & TrainingDigestGenerator:** Exports formatted 8-sheet `.xlsx` workbooks with live Excel formulas (`COUNTIF`, `SUMIF`, `AVERAGEIFS`) alongside copyable/exportable Weekly and Monthly Markdown training digests.
- **LocalDocsServer:** Hosts compiled DocFX static documentation locally over `HttpListener` with canonical path validation.

## 4. Data Sync & Deduplication Sequence

```mermaid
%%{init: {"theme": "base", "themeVariables": {"fontSize": "16px", "actorFontSize": "16px", "messageFontSize": "15px", "actorBkg": "#1d4ed8", "actorBorder": "#93c5fd", "actorTextColor": "#ffffff", "background": "#cbd5e1", "mainBkg": "#cbd5e1", "signalColor": "#1e3a8a", "signalTextColor": "#0f172a", "actorLineColor": "#1d4ed8", "sequenceNumberColor": "#ffffff", "labelBoxBkgColor": "#1e293b", "labelTextColor": "#ffffff"}}}%%
sequenceDiagram
    autonumber
    actor Athlete
    participant UI as MainForm &<br/>Analytics Dialogs
    participant Sync as Connected Apps<br/>& Devices
    participant Store as Local JSON<br/>(%AppData%)
    participant Engine as Analytics &<br/>Load Engines
    Athlete->>+UI: Launch App or Trigger Sync / Import
    UI->>+Sync: Fetch workouts, biometrics & race PRs
    Sync-->>-UI: Parsed WorkoutSummary & Biometric lists
    UI->>Store: Merge & persist deduplicated JSON caches
    UI->>+Engine: Deduplicate, compute CTL/ATL/TSB, Readiness & PRs
    Engine-->>-UI: Metrics, Form zones, Readiness & PR Medals
    UI-->>-Athlete: Update KPIs, Charts, Readiness Badge & PR Grid
```

## 5. Local Storage Schema (`%AppData%\SpartanMetrics\`)

- `garmin_workouts.json` (`MainForm` / `GarminApiClient`): Cached Garmin `.FIT` and API workout summaries
- `strava_workouts.json` (`MainForm` / `StravaApiClient`): Cached Strava API and `.ZIP` / `.CSV` workout summaries
- `additional_workouts.json` (`AdditionalSourceImporter`): Cached Zwift, Wahoo KICKR, Apple Watch, Oura, and Polar workouts
- `biometrics_history.json` (`BiometricImporterMapper`): Daily Oura / Apple Health HRV, resting heart rate, and sleep scores
- `pain_injury_log.json` (`PainInjuryDialogForm`): Anatomical soreness region, severity (`1-10`), date, and notes
- `ignored_pr_medals.json` (`PeakPerformanceTabBuilder`): User-deleted/hidden PR medal keys
- `weekly_plan.json` (`WeeklyPlanManager`): Scheduled training sessions, templates, Focus notes, and completion status
- `ultrasignup_prs.json` (`UltraSignupClient`): Runner profile filter and official UltraSignup race finish history
- `workout_notes_gear.json` (`WorkoutHelper`): Subjective tags (`Key`, `Race`, `Brick`), RPE, weather/nutrition notes, gear, and race goals

## 6. Cross-Cutting Design Decisions

1. **Canonical Imperial Storage with Dynamic Unit Projection:** Distances and elevations are stored canonically in miles and feet across models and JSON caches, then projected dynamically at the UI, chart, PR Medal, and export boundaries via `isMetricUnits` (`km`, `m`, `min/km`, `/100m`, `km/h`).
2. **Centralized Multi-Theme Palette (`ThemePalette`):** All forms, custom-drawn controls, WinForms `DataGridView` grids, and title bars bind to a unified Light/Dark color palette.
3. **Resource Lifecycle Management:** Shared GDI+ bitmaps (activity icons) and cached fonts are pooled and released deterministically in `Dispose(bool)` to prevent GDI handle leaks.
