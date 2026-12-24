---
title: Installation
description: Quick Download and Build from Source instructions for SpartanMetrics
---

[&larr; Back to SpartanMetrics Documentation](../index.html)

# Installation

> View this section directly on GitHub: [SpartanMetrics README &mdash; Installation](https://github.com/cnaustin/SpartanMetrics)

## Option 1: Quick Download (Windows 10 / 11 - No Setup Required)

1. Go to the [Latest Release](https://github.com/cnaustin/SpartanMetrics) page and download SpartanMetrics-v1.1.0-win-x64.zip under **Assets**.
2. Right-click the .zip archive, select **Extract All...**, and choose a folder on your PC (for example, C:\Apps\SpartanMetrics\).
3. Open the extracted folder and double-click SpartanMetrics.exe.

> **First-Time Launch Note (Windows SmartScreen):** Because SpartanMetrics.exe is an unsigned open-source release, Windows may display a *'Windows protected your PC'* popup the first time you run it. Click **More info &rarr; Run anyway** to launch the app (Windows will remember your choice for future launches).

## Option 2: Build from Source

### Prerequisites
- **Windows 10 / Windows 11**
- **.NET 11.0 SDK** (or newer) with Windows Desktop workload (
et11.0-windows)
- **Microsoft Edge WebView2 Runtime** (pre-installed on Windows 11; used for Strava and UltraSignup browser capture)
- **Visual Studio 2026** (or latest Visual Studio with .NET 11.0 SDK support) or the dotnet CLI

### Build & Run

1. Open a **Windows Command Prompt (cmd.exe)** or **PowerShell** terminal window, clone the repository, and navigate to the solution folder:
   ```powershell
   git clone https://github.com/cnaustin/SpartanMetrics
   cd SpartanMetrics/SpartanMetrics
   ```
2. Restore NuGet packages and build the solution:
   ```powershell
   dotnet restore
   dotnet build --configuration Release
   ```
3. Run the application:
   ```powershell
   dotnet run --project SpartanMetrics
   ```
4. *(Optional)* Run the xUnit test suite:
   ```powershell
   dotnet test
   ```


