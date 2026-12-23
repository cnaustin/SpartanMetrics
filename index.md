---
title: SpartanMetrics Documentation
description: Windows desktop endurance analytics dashboard for Garmin Connect, .FIT files, and Strava.
---

# SpartanMetrics Documentation

**SpartanMetrics** is a Windows desktop endurance analytics dashboard built on **.NET 11**, **ScottPlot 5**, **Garmin FIT SDK**, and **ClosedXML** to sync, chart, inspect, and export your Garmin Connect, local `.FIT`, and Strava workouts.

## Explore the Documentation

* **[User Guide & Fitness/Form Modeling](ARCHITECTURE.md)** — Learn how to import workouts, track gear mileage, group multi-sport bricks, and interpret **Fitness (CTL), Fatigue (ATL), and Form (TSB)**.
* **[Fitness & Form (CTL / ATL / TSB) Guide](training-load.md)** — Detailed breakdown of daily Training Stress Score (`hrTSS`), 42-day fitness, 7-day fatigue, and race-taper readiness zones.
* **[C# API Reference](api/SpartanMetrics.yml)** — Auto-generated XML documentation for `DashboardLogic`, `WorkoutHelper`, `GarminApiClient`, `StravaApiClient`, `ExcelReport`, and `LocalDocsServer`.

## Key Features

* **Multi-Platform Sync & Deduplication:** Combines Garmin Connect API, local `.FIT` files, Strava Web Sync, and Strava bulk `.ZIP`/`.CSV` archives while automatically suppressing duplicate uploads.
* **Interactive Analytics & Telemetry:** Cumulative distance, pace vs. heart-rate scatter, sport distribution, weekly volume, **Fitness/Fatigue/Form (CTL/ATL/TSB)** trends, lap splits, and GPS route/elevation profiles.
* **Gear & Multi-Sport Tracking:** Automatic mileage alerts, subjective RPE/nutrition/weather logs, and multi-sport brick / stage-race detection.
* **Excel Reporting:** One-click four-sheet `.xlsx` exports via ClosedXML.
