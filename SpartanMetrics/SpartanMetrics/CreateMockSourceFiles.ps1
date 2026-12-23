# ============================================================================
# File:        CreateMockSourceFiles.ps1
# Project:     SpartanMetrics
# Author:      Christina Austin
# Date:        December 23, 2026
# Description: Generates 30 unique, non-overlapping full-telemetry test files
#              across AppleWatch, Zwift, WahooKICKR, Oura, PolarFlow, and
#              UltraSignup with Pace, HR, Cadence, Ascent, Aerobic TE, and
#              Calories.
# ============================================================================

$baseDir = Join-Path ([Environment]::GetFolderPath("Desktop")) "SpartanMetrics_TestSources"
$folders = @("AppleWatch", "Zwift", "WahooKICKR", "Oura", "PolarFlow", "UltraSignup")
foreach ($f in $folders) {
    New-Item -ItemType Directory -Force -Path (Join-Path $baseDir $f) | Out-Null
}

function Get-FitCrc([byte[]]$bytes, [int]$offset, [int]$length) {
    $crcTable = @(0x0000, 0xCC01, 0xD801, 0x1400, 0xF001, 0x3C00, 0x2800, 0xE401,
                  0xA001, 0x6C00, 0x7800, 0xB401, 0x5000, 0x9C01, 0x8801, 0x4400)
    [uint16]$crc = 0
    for ($i = $offset; $i -lt ($offset + $length); $i++) {
        $b = $bytes[$i]
        $tmp = $crcTable[$crc -band 0xF]
        $crc = ($crc -shr 4) -band 0x0FFF
        $crc = $crc -bxor $tmp -bxor $crcTable[$b -band 0xF]
        $tmp = $crcTable[$crc -band 0xF]
        $crc = ($crc -shr 4) -band 0x0FFF
        $crc = $crc -bxor $tmp -bxor $crcTable[($b -shr 4) -band 0xF]
    }
    return $crc
}

function New-MockFitFile {
    param(
        [string]$FilePath,
        [datetime]$StartTimeUtc,
        [byte]$SportId,
        [uint32]$DurationSec,
        [uint32]$DistanceCm,
        [byte]$AvgHr,
        [byte]$MaxHr,
        [byte]$AvgCadence,
        [uint16]$TotalAscentM,
        [byte]$AerobicTeTenths,
        [uint16]$Calories
    )

    $fitEpoch = [datetime]::new(1989, 12, 31, 0, 0, 0, [DateTimeKind]::Utc)
    $startTs = [uint32]($StartTimeUtc - $fitEpoch).TotalSeconds
    $endTs = [uint32]($startTs + $DurationSec)
    $elapsedMs = [uint32]($DurationSec * 1000)

    $ms = New-Object System.IO.MemoryStream
    $bw = New-Object System.IO.BinaryWriter($ms)

    $bw.Write([byte]14); $bw.Write([byte]0x20); $bw.Write([uint16]2132); $bw.Write([uint32]0)
    $bw.Write([byte[]][char[]]".FIT"); $bw.Write([uint16]0)

    $bw.Write([byte]0x40); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]0); $bw.Write([byte]3)
    $bw.Write([byte]0); $bw.Write([byte]1); $bw.Write([byte]0)
    $bw.Write([byte]1); $bw.Write([byte]2); $bw.Write([byte]132)
    $bw.Write([byte]4); $bw.Write([byte]4); $bw.Write([byte]134)

    $bw.Write([byte]0x00); $bw.Write([byte]4); $bw.Write([uint16]1); $bw.Write([uint32]$startTs)

    $bw.Write([byte]0x41); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]18); $bw.Write([byte]13)
    $bw.Write([byte]253); $bw.Write([byte]4); $bw.Write([byte]134)
    $bw.Write([byte]2);   $bw.Write([byte]4); $bw.Write([byte]134)
    $bw.Write([byte]5);   $bw.Write([byte]1); $bw.Write([byte]0)
    $bw.Write([byte]7);   $bw.Write([byte]4); $bw.Write([byte]134)
    $bw.Write([byte]8);   $bw.Write([byte]4); $bw.Write([byte]134)
    $bw.Write([byte]9);   $bw.Write([byte]4); $bw.Write([byte]134)
    $bw.Write([byte]11);  $bw.Write([byte]2); $bw.Write([byte]132)
    $bw.Write([byte]16);  $bw.Write([byte]1); $bw.Write([byte]2)
    $bw.Write([byte]17);  $bw.Write([byte]1); $bw.Write([byte]2)
    $bw.Write([byte]18);  $bw.Write([byte]1); $bw.Write([byte]2)
    $bw.Write([byte]22);  $bw.Write([byte]2); $bw.Write([byte]132)
    $bw.Write([byte]24);  $bw.Write([byte]1); $bw.Write([byte]2)
    $bw.Write([byte]14);  $bw.Write([byte]2); $bw.Write([byte]132)

    $avgSpeedMmPerSec = [uint16][Math]::Min(65534, [Math]::Round(($DistanceCm * 10.0) / [Math]::Max(1, $DurationSec)))

    $bw.Write([byte]0x01)
    $bw.Write([uint32]$endTs); $bw.Write([uint32]$startTs); $bw.Write([byte]$SportId)
    $bw.Write([uint32]$elapsedMs); $bw.Write([uint32]$elapsedMs); $bw.Write([uint32]$DistanceCm)
    $bw.Write([uint16]$Calories); $bw.Write([byte]$AvgHr); $bw.Write([byte]$MaxHr)
    $bw.Write([byte]$AvgCadence); $bw.Write([uint16]$TotalAscentM); $bw.Write([byte]$AerobicTeTenths)
    $bw.Write([uint16]$avgSpeedMmPerSec)

    $raw = $ms.ToArray()
    [uint32]$dataSize = $raw.Length - 14
    [Array]::Copy([BitConverter]::GetBytes($dataSize), 0, $raw, 4, 4)
    [uint16]$hdrCrc = Get-FitCrc $raw 0 12
    [Array]::Copy([BitConverter]::GetBytes($hdrCrc), 0, $raw, 12, 2)
    [uint16]$fileCrc = Get-FitCrc $raw 0 $raw.Length

    $finalBytes = New-Object byte[] ($raw.Length + 2)
    [Array]::Copy($raw, 0, $finalBytes, 0, $raw.Length)
    [Array]::Copy([BitConverter]::GetBytes($fileCrc), 0, $finalBytes, $raw.Length, 2)
    [System.IO.File]::WriteAllBytes($FilePath, $finalBytes)
    $bw.Dispose(); $ms.Dispose()
}

# 1. APPLE WATCH (4 XML workouts + 4 HealthFit .FIT files)
$appleDoc = New-Object System.Xml.XmlDocument
$appleDoc.AppendChild($appleDoc.CreateXmlDeclaration("1.0", "UTF-8", $null)) | Out-Null
$healthRoot = $appleDoc.CreateElement("HealthData")
$healthRoot.SetAttribute("locale", "en_US")
$appleDoc.AppendChild($healthRoot) | Out-Null

$appleWorkouts = @(
    @{ Type = "HKWorkoutActivityTypeRunning";  Dur = "54.0";  Dist = "6.45"; Kcal = "710"; Start = "2026-12-22 06:10:00 -0700"; End = "2026-12-22 07:04:00 -0700"; AvgHr = "156 bpm"; MaxHr = "178 bpm"; Cad = "176 spm"; Elev = "435 ft";  Te = "3.9" },
    @{ Type = "HKWorkoutActivityTypeCycling";  Dur = "72.0";  Dist = "22.8"; Kcal = "815"; Start = "2026-12-20 08:00:00 -0700"; End = "2026-12-20 09:12:00 -0700"; AvgHr = "148 bpm"; MaxHr = "171 bpm"; Cad = "89 rpm";  Elev = "1120 ft"; Te = "3.7" },
    @{ Type = "HKWorkoutActivityTypeSwimming"; Dur = "42.5";  Dist = "1.42"; Kcal = "490"; Start = "2026-12-18 11:30:00 -0700"; End = "2026-12-18 12:12:30 -0700"; AvgHr = "141 bpm"; MaxHr = "162 bpm"; Cad = "32 spm";  Elev = "0 ft";    Te = "3.2" },
    @{ Type = "HKWorkoutActivityTypeHiking";   Dur = "115.0"; Dist = "5.80"; Kcal = "790"; Start = "2026-12-14 07:30:00 -0700"; End = "2026-12-14 09:25:00 -0700"; AvgHr = "134 bpm"; MaxHr = "158 bpm"; Cad = "122 spm"; Elev = "1680 ft"; Te = "3.4" }
)

foreach ($w in $appleWorkouts) {
    $wElem = $appleDoc.CreateElement("Workout")
    $wElem.SetAttribute("workoutActivityType", $w.Type)
    $wElem.SetAttribute("duration", $w.Dur)
    $wElem.SetAttribute("durationUnit", "min")
    $wElem.SetAttribute("totalDistance", $w.Dist)
    $wElem.SetAttribute("totalDistanceUnit", "mi")
    $wElem.SetAttribute("totalEnergyBurned", $w.Kcal)
    $wElem.SetAttribute("totalEnergyBurnedUnit", "kcal")
    $wElem.SetAttribute("sourceName", "Apple Watch")
    $wElem.SetAttribute("startDate", $w.Start)
    $wElem.SetAttribute("endDate", $w.End)

    $metaMap = [ordered]@{
        HKAverageHeartRate      = $w.AvgHr
        HKMaximumHeartRate      = $w.MaxHr
        HKAverageCadence        = $w.Cad
        HKElevationAscended     = $w.Elev
        HKAerobicTrainingEffect = $w.Te
    }
    foreach ($k in $metaMap.Keys) {
        $mElem = $appleDoc.CreateElement("MetadataEntry")
        $mElem.SetAttribute("key", $k)
        $mElem.SetAttribute("value", $metaMap[$k])
        $wElem.AppendChild($mElem) | Out-Null
    }
    $healthRoot.AppendChild($wElem) | Out-Null
}
$appleDoc.Save((Join-Path $baseDir "AppleWatch\apple_health_export.xml"))

New-MockFitFile -FilePath (Join-Path $baseDir "AppleWatch\healthfit_01_tempo_run.fit")     -StartTimeUtc ([datetime]"2026-12-19T14:00:00Z") -SportId 1  -DurationSec 2820 -DistanceCm 852952  -AvgHr 164 -MaxHr 182 -AvgCadence 89  -TotalAscentM 110 -AerobicTeTenths 41 -Calories 615
New-MockFitFile -FilePath (Join-Path $baseDir "AppleWatch\healthfit_02_long_run.fit")      -StartTimeUtc ([datetime]"2026-12-13T14:15:00Z") -SportId 1  -DurationSec 6480 -DistanceCm 1931213 -AvgHr 151 -MaxHr 170 -AvgCadence 86  -TotalAscentM 245 -AerobicTeTenths 44 -Calories 1340
New-MockFitFile -FilePath (Join-Path $baseDir "AppleWatch\healthfit_03_pool_swim.fit")     -StartTimeUtc ([datetime]"2026-12-11T18:30:00Z") -SportId 5  -DurationSec 2400 -DistanceCm 201168  -AvgHr 138 -MaxHr 159 -AvgCadence 30  -TotalAscentM 0   -AerobicTeTenths 31 -Calories 450
New-MockFitFile -FilePath (Join-Path $baseDir "AppleWatch\healthfit_04_core_strength.fit") -StartTimeUtc ([datetime]"2026-12-09T23:00:00Z") -SportId 10 -DurationSec 2700 -DistanceCm 0       -AvgHr 116 -MaxHr 142 -AvgCadence 0   -TotalAscentM 0   -AerobicTeTenths 21 -Calories 310

# 2. ZWIFT (4 unique .FIT files)
New-MockFitFile -FilePath (Join-Path $baseDir "Zwift\zwift_01_alpe_du_zwift.fit")     -StartTimeUtc ([datetime]"2026-12-21T13:00:00Z") -SportId 2 -DurationSec 4620 -DistanceCm 3460089 -AvgHr 161 -MaxHr 183 -AvgCadence 88 -TotalAscentM 1035 -AerobicTeTenths 45 -Calories 1020
New-MockFitFile -FilePath (Join-Path $baseDir "Zwift\zwift_02_watopia_flat_loop.fit") -StartTimeUtc ([datetime]"2026-12-17T13:30:00Z") -SportId 2 -DurationSec 3300 -DistanceCm 3540557 -AvgHr 147 -MaxHr 166 -AvgCadence 94 -TotalAscentM 185  -AerobicTeTenths 35 -Calories 690
New-MockFitFile -FilePath (Join-Path $baseDir "Zwift\zwift_03_makuri_islands.fit")    -StartTimeUtc ([datetime]"2026-12-12T15:00:00Z") -SportId 2 -DurationSec 4200 -DistanceCm 4184294 -AvgHr 153 -MaxHr 175 -AvgCadence 91 -TotalAscentM 440  -AerobicTeTenths 40 -Calories 885
New-MockFitFile -FilePath (Join-Path $baseDir "Zwift\zwift_04_treadmill_5k.fit")      -StartTimeUtc ([datetime]"2026-12-07T14:00:00Z") -SportId 1 -DurationSec 1560 -DistanceCm 500000  -AvgHr 166 -MaxHr 184 -AvgCadence 90 -TotalAscentM 25   -AerobicTeTenths 37 -Calories 365

# 3. WAHOO KICKR (4 unique .FIT files)
New-MockFitFile -FilePath (Join-Path $baseDir "WahooKICKR\wahoo_01_sweetspot_intervals.fit") -StartTimeUtc ([datetime]"2026-12-21T23:15:00Z") -SportId 2 -DurationSec 3600 -DistanceCm 3621024 -AvgHr 155 -MaxHr 176 -AvgCadence 93 -TotalAscentM 290 -AerobicTeTenths 39 -Calories 760
New-MockFitFile -FilePath (Join-Path $baseDir "WahooKICKR\wahoo_02_vo2max_microbursts.fit")  -StartTimeUtc ([datetime]"2026-12-16T23:00:00Z") -SportId 2 -DurationSec 3000 -DistanceCm 2977286 -AvgHr 163 -MaxHr 185 -AvgCadence 96 -TotalAscentM 210 -AerobicTeTenths 43 -Calories 695
New-MockFitFile -FilePath (Join-Path $baseDir "WahooKICKR\wahoo_03_endurance_z2_ride.fit")   -StartTimeUtc ([datetime]"2026-12-10T14:30:00Z") -SportId 2 -DurationSec 5400 -DistanceCm 5149901 -AvgHr 139 -MaxHr 154 -AvgCadence 90 -TotalAscentM 360 -AerobicTeTenths 38 -Calories 980
New-MockFitFile -FilePath (Join-Path $baseDir "WahooKICKR\wahoo_04_recovery_spin.fit")       -StartTimeUtc ([datetime]"2026-12-05T16:00:00Z") -SportId 2 -DurationSec 2100 -DistanceCm 1770278 -AvgHr 118 -MaxHr 132 -AvgCadence 85 -TotalAscentM 75  -AerobicTeTenths 19 -Calories 310

# 4. OURA RING (5 unique JSON workouts)

$ouraObj = @{
data = @(
@{ id = "oura-01"; activity = "running";  start_datetime = "2026-12-22T16:30:00-07:00"; end_datetime = "2026-12-22T17:16:00-07:00"; distance = 7563.92;  calories = 520; average_heart_rate = 153; max_heart_rate = 172; average_cadence = 173; elevation_gain = 82.3;  aerobic_training_effect = 3.5 },
@{ id = "oura-02"; activity = "walking";  start_datetime = "2026-12-19T17:30:00-07:00"; end_datetime = "2026-12-19T18:20:00-07:00"; distance = 4506.16;  calories = 265; average_heart_rate = 110; max_heart_rate = 126; average_cadence = 120; elevation_gain = 54.9;  aerobic_training_effect = 1.9 },
@{ id = "oura-03"; activity = "cycling";  start_datetime = "2026-12-15T07:45:00-07:00"; end_datetime = "2026-12-15T08:45:00-07:00"; distance = 28968.19; calories = 640; average_heart_rate = 144; max_heart_rate = 165; average_cadence = 87;  elevation_gain = 243.8; aerobic_training_effect = 3.3 },
@{ id = "oura-04"; activity = "hiking";   start_datetime = "2026-12-08T08:00:00-07:00"; end_datetime = "2026-12-08T09:40:00-07:00"; distance = 8368.59;  calories = 690; average_heart_rate = 131; max_heart_rate = 155; average_cadence = 116; elevation_gain = 411.5; aerobic_training_effect = 3.1 },
@{ id = "oura-05"; activity = "strength"; start_datetime = "2026-12-04T17:00:00-07:00"; end_datetime = "2026-12-04T17:45:00-07:00"; distance = 0;        calories = 295; average_heart_rate = 119; max_heart_rate = 146; average_cadence = 0;   elevation_gain = 0;     aerobic_training_effect = 2.0 }
)
}
$ouraObj | ConvertTo-Json -Depth 4 | Set-Content -Path (Join-Path $baseDir "Oura\oura_workouts_full.json") -Encoding UTF8

# 5. POLAR FLOW (2 TCX activities built via XmlDocument + 3 .FIT files)

$tcxNs = "http://garmin.com"
$tcxDoc = New-Object System.Xml.XmlDocument
$tcxDoc.AppendChild($tcxDoc.CreateXmlDeclaration("1.0", "UTF-8", $null)) | Out-Null
$tcxRoot = $tcxDoc.CreateElement("TrainingCenterDatabase", $tcxNs)
$tcxDoc.AppendChild($tcxRoot) | Out-Null
$activitiesElem = $tcxDoc.CreateElement("Activities", $tcxNs)
$tcxRoot.AppendChild($activitiesElem) | Out-Null
$polarTcxList = @(
@{ Sport = "Running"; Id = "2026-12-15T14:15:00Z"; End = "2026-12-15T15:12:00Z"; Sec = "3420"; Dist = "10460.74"; MaxSpd = "4.25"; Kcal = "730"; AvgHr = "159"; MaxHr = "179"; Cad = "89"; Alt1 = "340.0"; Alt2 = "510.0" },
@{ Sport = "Biking";  Id = "2026-12-06T15:00:00Z"; End = "2026-12-06T16:20:00Z"; Sec = "4800"; Dist = "43452.29"; MaxSpd = "12.4"; Kcal = "940"; AvgHr = "150"; MaxHr = "173"; Cad = "91"; Alt1 = "380.0"; Alt2 = "795.0" }
)
foreach ($p in $polarTcxList) {
$act = $tcxDoc.CreateElement("Activity", $tcxNs)
$act.SetAttribute("Sport", $p.Sport)
$idEl = $tcxDoc.CreateElement("Id", $tcxNs); $idEl.InnerText = $p.Id; $act.AppendChild($idEl) | Out-Null
$lap = $tcxDoc.CreateElement("Lap", $tcxNs)
$lap.SetAttribute("StartTime", $p.Id)
foreach ($tag in @("TotalTimeSeconds", "DistanceMeters", "MaximumSpeed", "Calories", "Cadence")) {
$el = $tcxDoc.CreateElement($tag, $tcxNs)
$el.InnerText = switch ($tag) {
"TotalTimeSeconds" { $p.Sec }
"DistanceMeters"   { $p.Dist }
"MaximumSpeed"     { $p.MaxSpd }
"Calories"         { $p.Kcal }
"Cadence"          { $p.Cad }
}
$lap.AppendChild($el) | Out-Null
}
$avgHrEl = $tcxDoc.CreateElement("AverageHeartRateBpm", $tcxNs)
$avgVal = $tcxDoc.CreateElement("Value", $tcxNs); $avgVal.InnerText = $p.AvgHr; $avgHrEl.AppendChild($avgVal) | Out-Null
$lap.AppendChild($avgHrEl) | Out-Null
$maxHrEl = $tcxDoc.CreateElement("MaximumHeartRateBpm", $tcxNs)
$maxVal = $tcxDoc.CreateElement("Value", $tcxNs); $maxVal.InnerText = $p.MaxHr; $maxHrEl.AppendChild($maxVal) | Out-Null
$lap.AppendChild($maxHrEl) | Out-Null
$track = $tcxDoc.CreateElement("Track", $tcxNs)
foreach ($pt in @(@{ T = $p.Id; A = $p.Alt1; D = "0.0" }, @{ T = $p.End; A = $p.Alt2; D = $p.Dist })) {
$tp = $tcxDoc.CreateElement("Trackpoint", $tcxNs)
$tEl = $tcxDoc.CreateElement("Time", $tcxNs); $tEl.InnerText = $pt.T; $tp.AppendChild($tEl) | Out-Null
$aEl = $tcxDoc.CreateElement("AltitudeMeters", $tcxNs); $aEl.InnerText = $pt.A; $tp.AppendChild($aEl) | Out-Null
$dEl = $tcxDoc.CreateElement("DistanceMeters", $tcxNs); $dEl.InnerText = $pt.D; $tp.AppendChild($dEl) | Out-Null
$track.AppendChild($tp) | Out-Null
}
$lap.AppendChild($track) | Out-Null
$act.AppendChild($lap) | Out-Null
$activitiesElem.AppendChild($act) | Out-Null
}
$tcxDoc.Save((Join-Path $baseDir "PolarFlow\polar_flow_activities.tcx"))
New-MockFitFile -FilePath (Join-Path $baseDir "PolarFlow\polar_01_vantage_tempo.fit") -StartTimeUtc ([datetime]"2026-12-11T14:00:00Z") -SportId 1  -DurationSec 2940 -DistanceCm 885139  -AvgHr 161 -MaxHr 180 -AvgCadence 88 -TotalAscentM 125 -AerobicTeTenths 40 -Calories 645
New-MockFitFile -FilePath (Join-Path $baseDir "PolarFlow\polar_02_gravel_climb.fit")  -StartTimeUtc ([datetime]"2026-12-03T15:30:00Z") -SportId 2  -DurationSec 5100 -DistanceCm 4506163 -AvgHr 152 -MaxHr 176 -AvgCadence 87 -TotalAscentM 680 -AerobicTeTenths 42 -Calories 1010
New-MockFitFile -FilePath (Join-Path $baseDir "PolarFlow\polar_03_recovery_walk.fit") -StartTimeUtc ([datetime]"2026-12-01T23:30:00Z") -SportId 11 -DurationSec 2400 -DistanceCm 354056  -AvgHr 106 -MaxHr 121 -AvgCadence 59 -TotalAscentM 40  -AerobicTeTenths 16 -Calories 215

# 6. ULTRASIGNUP (4 unique race CSV rows)

$ultraLines = @(
'EventDate,EventName,DistanceMiles,FinishTime,AvgHR,MaxHR,Cadence,AscentFeet,AerobicTE,Calories',
'2026-12-12,Phoenix Marathon,26.2,03:48:15,157,174,173,1040,4.8,2680',
'2026-11-14,McDowell Mountain 50K,31.1,05:12:40,148,169,166,3450,5.0,3390',
'2026-10-18,Javelina Jundred 100K,62.1,11:34:20,141,164,162,4820,5.0,6450',
'2026-09-26,Flagstaff Sky Peaks 26K,16.2,02:49:10,154,175,168,3890,4.5,1920'
)
$ultraLines | Set-Content -Path (Join-Path $baseDir "UltraSignup\ultrasignup_results.csv") -Encoding UTF8
Write-Host "Generated 30 unique full-telemetry workouts in: $baseDir" -ForegroundColor Green



