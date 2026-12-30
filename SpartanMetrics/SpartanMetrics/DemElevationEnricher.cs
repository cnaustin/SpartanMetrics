// =============================================================================
// File: DemElevationEnricher.cs
// Author: Christina Austin
// Date: 12/27/2026
// Description: Enriches 2D GPX courses lacking elevation tags via batched
//              Open-Meteo SRTM lookup with local JSON caching.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SpartanMetrics {
    /// <summary>
    /// Fetches and caches Digital Elevation Model (DEM) altitudes for 2D GPX files.
    /// </summary>
    public static class DemElevationEnricher {
        /// <summary>
        /// Shared HTTP client configured for DEM elevation lookups.
        /// </summary>
        private static readonly HttpClient SharedHttpClient = CreateClient();

        /// <summary>
        /// Gets the last error message if a DEM lookup fails.
        /// </summary>
        public static string LastErrorMessage { get; private set; } = string.Empty;

        /// <summary>
        /// Creates an HttpClient with a valid User-Agent header.
        /// </summary>
        /// <returns>Configured <see cref="HttpClient"/>.</returns>
        private static HttpClient CreateClient() {
            HttpClient client = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5), MaxConnectionsPerServer = 6 }) { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SpartanMetrics/1.0");
            return client;
        }

        /// <summary>
        /// Populates elevation values on a parsed GPX course using cached or remote SRTM data.
        /// </summary>
        /// <param name="course">The parsed GPX course to enrich.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>True if elevation data was successfully applied; otherwise false.</returns>
        public static async Task<bool> EnrichElevationAsync(ParsedGpxCourse course, CancellationToken cancellationToken = default) {
            LastErrorMessage = string.Empty;

            if(course == null || course.TrackPoints.Count == 0)
                return false;

            string cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpartanMetrics", "DemCache");
            Directory.CreateDirectory(cacheDir);
            string rawName = $"{Path.GetFileNameWithoutExtension(course.SourceFilePath)}_{course.TrackPoints.Count}_{course.TotalDistanceKm:F2}.json";
            string cachePath = Path.Combine(cacheDir, SanitizeFileName(rawName));

            if(await TryLoadCachedElevationsAsync(course, cachePath, cancellationToken))
                return true;

            try {
                int targetSamples = Math.Min(240, course.TrackPoints.Count);
                List<int> sampleIndices = BuildSampleIndices(course.TrackPoints.Count, targetSamples);
                List<double> sampledElevations = new List<double>(sampleIndices.Count);

                List<List<int>> batches = Enumerable.Range(0, (sampleIndices.Count + 79) / 80).Select(b => sampleIndices.Skip(b * 80).Take(80).ToList()).ToList();
                double[]?[] results = await Task.WhenAll(batches.Select(b => FetchBatchAsync(course, b, cancellationToken)));

                foreach(double[]? res in results) {
                    if(res == null)
                        return false;
                    sampledElevations.AddRange(res);
                }

                if(sampledElevations.Count != sampleIndices.Count) {
                    LastErrorMessage = "Incomplete elevation sample count returned.";
                    return false;
                }

                await Task.Run(() => { InterpolateSampledElevations(course, sampleIndices, sampledElevations); course.HasElevationData = true; GpxCourseParser.RecalculateElevationMetrics(course); SyncCheckpointElevations(course); }, cancellationToken);

                List<double> allElevations = course.TrackPoints.Select(tp => Math.Round(tp.RawElevationMeters, 2)).ToList();
                await File.WriteAllTextAsync(cachePath, JsonSerializer.Serialize(allElevations), cancellationToken);
                return true;
            }
            catch(Exception ex) {
                LastErrorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Fetches a single batch of DEM altitudes from Open-Meteo.
        /// </summary>
        private static async Task<double[]?> FetchBatchAsync(ParsedGpxCourse course, List<int> batch, CancellationToken token) {
            string lats = string.Join(",", batch.Select(i => course.TrackPoints[i].Latitude.ToString("F5", CultureInfo.InvariantCulture)));
            string lons = string.Join(",", batch.Select(i => course.TrackPoints[i].Longitude.ToString("F5", CultureInfo.InvariantCulture)));
            var ub = new UriBuilder("https", "https://open-meteo.com", 443, "v1/elevation") { Query = $"latitude={lats}&longitude={lons}" };
            using HttpResponseMessage resp = await SharedHttpClient.GetAsync(ub.Uri, HttpCompletionOption.ResponseHeadersRead, token);

            if(!resp.IsSuccessStatusCode) {
                LastErrorMessage = $"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase})";
                return null;
            }

            using JsonDocument doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(token));
            return doc.RootElement.GetProperty("elevation").EnumerateArray().Select(x => x.GetDouble()).ToArray();
        }

        /// <summary>
        /// Attempts to load previously cached SRTM elevations from disk.
        /// </summary>
        /// <param name="course">Target GPX course.</param>
        /// <param name="cachePath">Local cache file path.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>True if valid cached elevations were loaded; otherwise false.</returns>
        private static async Task<bool> TryLoadCachedElevationsAsync(ParsedGpxCourse course, string cachePath, CancellationToken token) {
            if(!File.Exists(cachePath))
                return false;

            try {
                string cachedJson = await File.ReadAllTextAsync(cachePath, token);
                List<double>? cached = JsonSerializer.Deserialize<List<double>>(cachedJson);

                if(cached == null || cached.Count != course.TrackPoints.Count)
                    return false;

                for(int i = 0; i < course.TrackPoints.Count; i++) {
                    course.TrackPoints[i].RawElevationMeters = cached[i];
                    course.TrackPoints[i].HasElevation = true;
                }

                course.HasElevationData = true;
                GpxCourseParser.RecalculateElevationMetrics(course);
                SyncCheckpointElevations(course);
                return true;
            }
            catch {
                return false;
            }
        }

        /// <summary>
        /// Selects evenly spaced trackpoint indices for batch DEM elevation lookup.
        /// </summary>
        /// <param name="totalPoints">Total trackpoint count.</param>
        /// <param name="targetSamples">Maximum sample count to request.</param>
        /// <returns>Ordered list of trackpoint indices.</returns>
        private static List<int> BuildSampleIndices(int totalPoints, int targetSamples) {
            List<int> indices = new List<int>(targetSamples);
            double step = (double)(totalPoints - 1) / Math.Max(1, targetSamples - 1);

            for(int i = 0; i < targetSamples; i++) {
                int idx = Math.Min(totalPoints - 1, (int)Math.Round(i * step));

                if(indices.Count == 0 || indices[indices.Count - 1] != idx)
                    indices.Add(idx);
            }

            return indices;
        }

        /// <summary>
        /// Linearly interpolates sampled DEM altitudes across intermediate trackpoints.
        /// </summary>
        /// <param name="course">Target GPX course.</param>
        /// <param name="sampleIndices">Sampled trackpoint indices.</param>
        /// <param name="sampledElevations">Retrieved altitudes in meters.</param>
        private static void InterpolateSampledElevations(ParsedGpxCourse course, List<int> sampleIndices, List<double> sampledElevations) {
            for(int s = 0; s < sampleIndices.Count - 1; s++) {
                int startIdx = sampleIndices[s];
                int endIdx = sampleIndices[s + 1];
                double startEle = sampledElevations[s];
                double endEle = sampledElevations[s + 1];
                int span = Math.Max(1, endIdx - startIdx);

                for(int k = startIdx; k <= endIdx; k++) {
                    double t = (double)(k - startIdx) / span;
                    course.TrackPoints[k].RawElevationMeters = startEle + t * (endEle - startEle);
                    course.TrackPoints[k].HasElevation = true;
                }
            }
        }

        /// <summary>
        /// Updates checkpoint altitudes from enriched trackpoint elevations.
        /// </summary>
        /// <param name="course">Target GPX course.</param>
        private static void SyncCheckpointElevations(ParsedGpxCourse course) {
            foreach(CourseCheckpoint cp in course.Checkpoints) {
                CourseTrackPoint pt = CourseGeoMath.InterpolateTrackPointAtDistance(course.TrackPoints, cp.DistanceKm);
                cp.ElevationMeters = pt.SmoothedElevationMeters;
            }
        }

        /// <summary>
        /// Replaces invalid file system characters in a cache file name.
        /// </summary>
        /// <param name="name">Raw file name.</param>
        /// <returns>Sanitized file name safe for Windows paths.</returns>
        private static string SanitizeFileName(string name) {
            foreach(char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name;
        }
    }
}

