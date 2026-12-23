# SpartanMetrics - Multi-Source Endurance Workout Analyzer & Training Planner

**Author:** Christina Austin | **Platform:** .NET 11 Windows Desktop (WinForms + ScottPlot 5 + ClosedXML)

## Key Features
- **Multi-Source Import & Deduplication:** Imports .FIT, .TCX, .XML, .JSON, and .CSV files from Garmin, Strava, Apple Watch, Zwift, Wahoo, Oura, and UltraSignup, automatically merging duplicate uploads.
- **Interactive Analytics Dashboard:** Live search bar, sortable columns with white sort arrows, Race/Note badges, Imperial/Metric unit sync, and Muted Nordic ScottPlot charts including Fitness/Fatigue/Form (CTL/ATL/TSB).
- **Weekly & Monthly Training Plans:** Drag-and-drop workouts across days (top/middle/bottom insertion), Ctrl+C / Ctrl+V and right-click copy/paste with live clipboard badge, Delete-key removal, and auto-matching.
- **Race Goals & Excel Export:** Multi-sheet ClosedXML Excel reports with sport-aware pace/speed and bold TOTAL rows.

## How to Run Today's App
1. Download and extract **Archive/SpartanMetrics-Release-2026-12-23.zip** on a Windows 10/11 PC.
2. Double-click **SpartanMetrics.exe** (requires .NET 11 Desktop Runtime).
3. Or build from source: `dotnet run --project .\SpartanMetrics\SpartanMetrics.csproj`

## API Documentation
Generated via DocFX in **docs/_site/index.html**.
