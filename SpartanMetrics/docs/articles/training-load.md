---
title: Fitness & Form (CTL / ATL / TSB)
description: How SpartanMetrics models Chronic Training Load, Acute Training Load, and Training Stress Balance.
author: Christina Austin
date: 2026-12-21
---

# Fitness & Form (CTL / ATL / TSB)

The **Fitness & Form** chart models how your body adapts to cumulative training stress and recovery over time, helping you build endurance safely and peak at the right moment for race day.

---

## How Daily Training Stress (TSS) Is Calculated

Every workout in SpartanMetrics is assigned a **Training Stress Score (TSS)** based on both duration and physiological intensity:

* **Heart-Rate Based (`hrTSS`):** When heart-rate data is recorded, SpartanMetrics calculates your effort using Heart Rate Reserve (Banister TRIMP) normalized so that **1 hour sustained at lactate threshold heart rate equals 100 TSS**.
* **Duration Fallback:** For workouts without heart-rate monitor data (such as pool swims or strength sessions), stress is estimated from active duration and sport category (~50 TSS/hour for aerobic sports; ~35 TSS/hour for strength training, walking, or yoga).

---

## Understanding the Three Trend Lines

SpartanMetrics steps through your history **day by day—including rest days**—using a 60-day warm-up window prior to your selected start date so the exponential averages are calibrated on Day 1:

| Metric | Line Color | Time Window | What It Represents |
| :--- | :--- | :--- | :--- |
| **Fitness (`CTL`)** | Blue | **42-day** EWMA | Long-term aerobic conditioning and durability built over weeks of consistent training. |
| **Fatigue (`ATL`)** | Orange | **7-day** EWMA | Short-term physiological strain from recent long runs, hard workouts, or brick sessions. |
| **Form (`TSB`)** | Green | `CTL − ATL` | Net freshness balance indicating whether you are carrying fatigue or tapering toward peak readiness. |

---

## Interpreting Your Form (`TSB`) Score

* **`+5` or higher — Fresh / Race Ready:** Short-term fatigue has cleared while long-term fitness remains high—the ideal target window for key races.
* **`-10` to `+5` — Optimal Training:** Balanced training load suitable for steady, sustainable week-to-week progress.
* **`-25` to `-10` — Productive Overload:** Expected during heavy build blocks and peak marathon or ultra-marathon training weeks.
* **Below `-25` — High Fatigue / Taper Needed:** Heavy accumulated strain; consider scheduling extra recovery days to absorb your training and reduce injury risk.

---

## Interactive Chart Tips

* **Hover for Daily Breakdown:** Move your cursor across the chart to snap to any calendar day and view that date's exact **Daily TSS**, **Fitness**, **Fatigue**, and **Form** in the chart header.
* **Filter by Sport or Date Range:** Use the top **Source**, **Activity**, and **Date Preset** filters to isolate running-specific load or analyze combined multi-sport load across any timeframe.
