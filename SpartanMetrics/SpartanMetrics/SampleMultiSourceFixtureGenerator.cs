// ============================================================================
// File:        SampleMultiSourceFixtureGenerator.cs
// Purpose:     Generates synthetic binary .FIT, Oura .JSON, Polar .TCX, and
//              Apple Health .XML sample files on disk so multi-source importing
//              and deduplication can be tested offline without physical hardware.
// Author:      Christina Austin
// Date:        December 23, 2026
// Revision History:
//   2026-12-23 - Initial creation with synthetic multi-source test fixture generator.
// ============================================================================

using System;
using System.IO;
using Dynastream.Fit;

namespace SpartanMetrics {

    /// <summary>
    /// Generates realistic sample files for Zwift (.FIT), Wahoo KICKR (.FIT), Apple Watch (.FIT and XML),
    /// Oura Ring (.JSON), and Polar (.TCX) so all sources and deduplication can be tested without hardware.
    /// </summary>
    public static class SampleMultiSourceFixtureGenerator {

        /// <summary>
        /// Creates a full set of mock multi-source files on the user's Desktop (or specified root folder),
        /// including an intentional triple-recorded ride to verify cross-source deduplication.
        /// </summary>
        /// <param name="rootOutputFolder">Optional target directory; defaults to Desktop\SpartanMetrics_TestSources.</param>
        /// <returns>Full path to the generated root test directory.</returns>
        public static string GenerateAllSampleFiles(string rootOutputFolder = null) {
            if(string.IsNullOrWhiteSpace(rootOutputFolder))
                rootOutputFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "SpartanMetrics_TestSources");

            Directory.CreateDirectory(rootOutputFolder!);

            // Base timestamp for a simulated morning triple-recorded indoor ride (Zwift + Wahoo + Apple Watch)
            System.DateTime sharedRideUtc = new System.DateTime(2026, 12, 22, 14, 0, 0, DateTimeKind.Utc);

            // 1. Zwift .FIT ride (60 min, 22.0 miles = 35,405.5 m, 148 bpm, 215W)
            WriteBinaryFitFile(
                Path.Combine(rootOutputFolder, "Zwift", "2026-12-22-07-00-00.fit"),
                Manufacturer.Zwift,
                Sport.Cycling,
                sharedRideUtc,
                durationSeconds: 3600,
                distanceMeters: 35405.5,
                avgHr: 148,
                avgPower: 215);

            // 2. Wahoo KICKR .FIT duplicate of the exact same ride 1 minute later (should deduplicate)
            WriteBinaryFitFile(
                Path.Combine(rootOutputFolder, "Wahoo", "wahoo_kickr_ride_01.fit"),
                Manufacturer.WahooFitness,
                Sport.Cycling,
                sharedRideUtc.AddMinutes(1),
                durationSeconds: 3590,
                distanceMeters: 35250.0,
                avgHr: 147,
                avgPower: 214);

            // 3. Apple Watch (HealthFit) .FIT duplicate of the same ride (should also deduplicate)
            WriteBinaryFitFile(
                Path.Combine(rootOutputFolder, "AppleWatch", "healthfit_indoor_ride.fit"),
                255,
                Sport.Cycling,
                sharedRideUtc.AddMinutes(2),
                durationSeconds: 3610,
                distanceMeters: 0,
                avgHr: 149,
                avgPower: 0);

            // 4. Apple Watch standalone transition run 10 minutes after the ride ends (must NOT deduplicate)
            WriteBinaryFitFile(
                Path.Combine(rootOutputFolder, "AppleWatch", "healthfit_brick_run.fit"),
                255,
                Sport.Running,
                sharedRideUtc.AddMinutes(70),
                durationSeconds: 1800,
                distanceMeters: 5632.7,
                avgHr: 156,
                avgPower: 0);

            // 5. Oura Ring API v2 sample JSON (Strength session + Walk)
            string ouraFolder = Path.Combine(rootOutputFolder, "Oura");
            Directory.CreateDirectory(ouraFolder!);
            string ouraJson = @"{
  ""data"": [
    {
      ""id"": ""oura-wk-1001"",
      ""activity"": ""strength_training"",
      ""start_datetime"": ""2026-12-21T16:30:00-07:00"",
      ""end_datetime"": ""2026-12-21T17:15:00-07:00"",
      ""distance"": 0,
      ""average_heart_rate"": 112
    },
    {
      ""id"": ""oura-wk-1002"",
      ""activity"": ""walking"",
      ""start_datetime"": ""2026-12-22T17:00:00-07:00"",
      ""end_datetime"": ""2026-12-22T17:40:00-07:00"",
      ""distance"": 3218.69,
      ""average_heart_rate"": 104
    }
  ]
}";
            System.IO.File.WriteAllText(Path.Combine(ouraFolder, "oura_workouts_sample.json"), ouraJson);

            // 6. Polar Flow TCX sample file (10-mile outdoor run)
            string polarFolder = Path.Combine(rootOutputFolder, "Polar");
            Directory.CreateDirectory(polarFolder!);
            string polarTcx = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<TrainingCenterDatabase xmlns=""http://www.garmin.com/xmlschemas/TrainingCenterDatabase/v2"">
  <Activities>
    <Activity Sport=""Running"">
      <Id>2026-12-20T14:00:00Z</Id>
      <Lap StartTime=""2026-12-20T14:00:00Z"">
        <TotalTimeSeconds>5400</TotalTimeSeconds>
        <DistanceMeters>16093.44</DistanceMeters>
        <AverageHeartRateBpm><Value>144</Value></AverageHeartRateBpm>
      </Lap>
    </Activity>
  </Activities>
</TrainingCenterDatabase>";
            System.IO.File.WriteAllText(Path.Combine(polarFolder, "polar_flow_run.tcx"), polarTcx);

            // 7. Apple Health export.xml sample snippet (Pool Swim)
            string appleHealthXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<HealthData>
  <Workout workoutActivityType=""HKWorkoutActivityTypeSwimming"" duration=""45"" durationUnit=""min"" totalDistance=""1.2"" totalDistanceUnit=""mi"" startDate=""2026-12-19 08:00:00 -0700"" />
</HealthData>";
            System.IO.File.WriteAllText(Path.Combine(rootOutputFolder, "AppleWatch", "apple_health_export.xml"), appleHealthXml);

            return rootOutputFolder;
        }

        /// <summary>
        /// Writes a valid binary .FIT activity file stamped with the specified Manufacturer ID.
        /// </summary>
        /// <param name="fullPath">Output file path ending in .fit.</param>
        /// <param name="manufacturerId">FIT Manufacturer code (e.g., Manufacturer.Zwift).</param>
        /// <param name="sport">FIT Sport enum value.</param>
        /// <param name="startTimeUtc">Activity start timestamp in UTC.</param>
        /// <param name="durationSeconds">Total elapsed duration in seconds.</param>
        /// <param name="distanceMeters">Total distance covered in meters.</param>
        /// <param name="avgHr">Average heart rate in beats per minute.</param>
        /// <param name="avgPower">Average cycling/running power in watts.</param>
        public static void WriteBinaryFitFile(
            string fullPath,
            ushort manufacturerId,
            Sport sport,
            System.DateTime startTimeUtc,
            double durationSeconds,
            double distanceMeters,
            byte avgHr,
            ushort avgPower) {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            using FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
            Encode encoder = new Encode(ProtocolVersion.V20);
            encoder.Open(stream);

            Dynastream.Fit.DateTime fitStart = new Dynastream.Fit.DateTime(startTimeUtc);
            Dynastream.Fit.DateTime fitEnd = new Dynastream.Fit.DateTime(startTimeUtc.AddSeconds(durationSeconds));

            // Write FileIdMesg to identify simulated hardware manufacturer
            FileIdMesg fileId = new FileIdMesg();
            fileId.SetType(Dynastream.Fit.File.Activity);
            fileId.SetManufacturer(manufacturerId);
            fileId.SetProduct(1);
            fileId.SetSerialNumber(987654);
            fileId.SetTimeCreated(fitStart);
            encoder.Write(fileId);

            // Write SessionMesg with aggregate workout telemetry
            SessionMesg session = new SessionMesg();
            session.SetMessageIndex(0);
            session.SetTimestamp(fitEnd);
            session.SetStartTime(fitStart);
            session.SetTotalElapsedTime((float)durationSeconds);
            session.SetTotalTimerTime((float)durationSeconds);
            session.SetSport(sport);
            session.SetTotalDistance((float)distanceMeters);
            session.SetAvgHeartRate(avgHr);
            session.SetAvgPower(avgPower);
            encoder.Write(session);

            // Write ActivityMesg to finalize the FIT stream
            ActivityMesg activity = new ActivityMesg();
            activity.SetTimestamp(fitEnd);
            activity.SetTotalTimerTime((float)durationSeconds);
            activity.SetNumSessions(1);
            encoder.Write(activity);

            encoder.Close();
        }
    }
}





