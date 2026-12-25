# SpartanMetrics

[![Download Latest Release](https://shields.io/github/v/release/cnaustin/SpartanMetrics?label=Download%20Latest%20Release&style=for-the-badge&color=dc2626)](https://github.com/cnaustin/SpartanMetrics/releases/latest)

**SpartanMetrics** is a local-first, privacy-focused multi-sport endurance analytics desktop application built with **.NET 11 / C# Windows Forms**. Designed for runners, cyclists, triathletes, and ultra-endurance athletes, it unifies workouts and biometrics across major fitness ecosystems without requiring cloud subscriptions.

## Pro & Elite Endurance Analytics Suite (v1.3.0)
* **Structured Interval Workout Builder & Exporter (`StructuredWorkoutEngine`, `StructuredWorkoutBuilderForm`):** Build custom step-by-step workouts (`Warmup`, `Steady`, `Intervals`, `Cooldown`) for **Bike (`% FTP`)**, **Run (`% Threshold Pace`)**, and **Swim (`% CSS`)** with live total duration, estimated TSS, color-coded interval profile preview, and export to **Garmin (`.fit` with USB `GARMIN\NewFiles` auto-detect)**, **Zwift (`.zwo`)**, and **Wahoo KICKR / TrainerRoad (`.mrc`)**.
* **Mean Maximal Pace & Power Duration Curve (`DurationCurveEngine`, `DurationCurveForm`):** Compare **All-Time PR**, **Last 90 Days**, and **Last 30 Days** performance curves (`1m` to `3h`) across **Running**, **Cycling**, and **Swimming**, estimating **Critical Pace (`CS`)**, **Critical Swim Speed (`CSS`)**, **eFTP (Watts)**, and **D' / W' Anaerobic Reserve**.
* **Aerobic Decoupling & 80/20 Polarized Zone Audit (`PolarizedAndDecouplingEngine`, `PolarizedAndDecouplingForm`):** Audits **Zone 1 (`< LT1`)**, **Zone 2 (`Grey Zone`)**, and **Zone 3 (`> LT2`)** distribution against the elite **Seiler 80/20 Polarized** benchmark and scores long sessions (`>= 45 min`) for **Efficiency Factor (`EF`)** and **Cardiac Drift %**.
* **Future Taper PMC Simulator & ACWR Injury Guardrails (`TaperAndAcwrEngine`, `TaperAndAcwrForm`):** Tracks current **CTL**, **ATL**, **TSB**, and **ACWR (`ATL / CTL`)** injury-risk guardrails and projects CTL/ATL/TSB forward to a target race date with a shaded `+10 to +25` peak race-readiness zone.

## Multi-Source Aggregation, UI & Getting Started
* **7-Platform Import & Deduplication:** Garmin, Strava, Wahoo KICKR, Apple Health / Fitness, Zwift, Polar Flow, and Oura Ring, plus **Daily Readiness Score (`0–100`)**, **Race Fueling Calculator**, **UltraSignup PR Lookup**, **Pain & Injury Body Map**, and **Shoe & Bike Gear Mileage Tracker**.
* **OS & Data-Source Themes + Persistent Date Formats:** Default (Windows), Apple (macOS), Linux (Ubuntu), Garmin, Strava, Wahoo, Apple Fitness, Zwift, Polar, Oura, **Custom Theme Builder**, persistent **Dark Mode**, and global **Date Format** presets.

```powershell
dotnet build .\SpartanMetrics\SpartanMetrics.csproj
dotnet run --project .\SpartanMetrics\SpartanMetrics.csproj
```


