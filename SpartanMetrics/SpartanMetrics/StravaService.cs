// ============================================================================
// File:        StravaService.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 20, 2026
// Description: Handles Strava OAuth 2.0 authentication, persistent token
//              storage in %AppData%\SpartanMetrics\strava.json, automatic token
//              refresh, and conversion of Strava v3 API activities into
//              WorkoutSummary records.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SpartanMetrics {

    /// <summary>
    /// Stores Strava API credentials and OAuth tokens on disk.
    /// </summary>
    public sealed class StravaConfig {

        /// <summary>
        /// Gets or sets the OAuth application Client ID registered with the API provider.
        /// </summary>
        public string ClientId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the OAuth application Client Secret used during authorization code and token refresh exchanges.
        /// </summary>
        public string ClientSecret { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the short-lived OAuth bearer access token used to authenticate API requests.
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the long-lived OAuth refresh token used to obtain a new access token upon expiration.
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Unix timestamp (in seconds since UTC epoch) when <see cref="AccessToken"/> expires.
        /// </summary>
        public long ExpiresAt { get; set; }
    }

    /// <summary>
    /// Provides OAuth 2.0 authentication and activity retrieval from the Strava v3 REST API.
    /// </summary>
    public sealed class StravaService {

        /// <summary>
        /// Gets the most recent error message recorded during OAuth authentication, token refresh, or activity sync.
        /// </summary>
        public string LastError { get; private set; } = string.Empty;

        /// <summary>
        /// Full file path to the persisted Strava OAuth configuration file (<c>%AppData%\SpartanMetrics\strava.json</c>).
        /// </summary>
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "strava.json");

        /// <summary>
        /// Local loopback OAuth callback URI registered with the Strava API application.
        /// </summary>
        private const string RedirectUri = "http://localhost:8085/callback";

        /// <summary>
        /// Shared <see cref="HttpClient"/> instance used for Strava token and activity REST API requests.
        /// </summary>
        private readonly HttpClient httpClient = new();

        /// <summary>
        /// Gets the active Strava OAuth configuration and token state loaded from <see cref="ConfigPath"/>.
        /// </summary>
        public StravaConfig Config { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="StravaService"/> class and loads any saved
        /// OAuth credentials from disk.
        /// </summary>
        public StravaService() {
            Config = LoadConfig();
        }

        /// <summary>
        /// Gets a value indicating whether both a Strava OAuth Client ID and Client Secret have been configured.
        /// </summary>
        public bool HasCredentials =>
            !string.IsNullOrWhiteSpace(Config.ClientId) &&
            !string.IsNullOrWhiteSpace(Config.ClientSecret);

        /// <summary>
        /// Gets a value indicating whether an active OAuth refresh token is stored for Strava API access.
        /// </summary>
        public bool IsConnected => !string.IsNullOrWhiteSpace(Config.RefreshToken);

        /// <summary>
        /// Trims and persists the Strava OAuth Client ID and Client Secret to disk.
        /// </summary>
        /// <param name="clientId">The Strava API application Client ID.</param>
        /// <param name="clientSecret">The Strava API application Client Secret.</param>
        public void SaveCredentials(string clientId, string clientSecret) {
            Config.ClientId = clientId.Trim();
            Config.ClientSecret = clientSecret.Trim();
            SaveConfig();
        }

        /// <summary>
        /// Clears stored OAuth access and refresh tokens while preserving the configured Client ID and Client Secret.
        /// </summary>
        public void Disconnect() {
            Config.AccessToken = string.Empty;
            Config.RefreshToken = string.Empty;
            Config.ExpiresAt = 0;
            SaveConfig();
        }

        /// <summary>
        /// Loads the persisted <see cref="StravaConfig"/> from <see cref="ConfigPath"/>, returning a default
        /// empty configuration if the file does not exist or cannot be deserialized.
        /// </summary>
        /// <returns>The deserialized <see cref="StravaConfig"/> instance.</returns>
        private static StravaConfig LoadConfig() {
            try {
                if(File.Exists(ConfigPath)) {
                    string json = File.ReadAllText(ConfigPath);
                    return JsonSerializer.Deserialize<StravaConfig>(json) ?? new StravaConfig();
                }
            }
            catch {
            }
            return new StravaConfig();
        }

        /// <summary>
        /// Executes the SaveConfig operation.
        /// </summary>
        private void SaveConfig() {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
                string json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch {
            }
        }

        /// <summary>
        /// Launches the Strava OAuth authorization flow in the user's default browser, listens on
        /// <see cref="RedirectUri"/> for the authorization callback code, and exchanges it for access
        /// and refresh tokens.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if authorization succeeded and tokens were saved; otherwise, <see langword="false"/>
        /// (with details recorded in <see cref="LastError"/>).
        /// </returns>
        public async Task<bool> AuthenticateAsync() {
            if(!HasCredentials)
                return false;

            string baseHost = "https://" + "www.strava.com";
            string authUrl =
                baseHost + "/oauth/authorize?client_id=" + Uri.EscapeDataString(Config.ClientId) +
                "&response_type=code&redirect_uri=" + Uri.EscapeDataString(RedirectUri) +
                "&approval_prompt=force&scope=activity:read_all";

            using var listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8085/callback/");
            listener.Start();

            Process.Start(new ProcessStartInfo { FileName = authUrl, UseShellExecute = true });

            HttpListenerContext context = await listener.GetContextAsync();
            string? code = context.Request.QueryString["code"];

            string html = "<html><body style='font-family:Segoe UI,sans-serif;padding:24px;'><h2>Strava connected!</h2><p>You can close this browser tab and return to <b>SpartanMetrics</b>.</p></body></html>";
            byte[] buffer = Encoding.UTF8.GetBytes(html);
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();
            listener.Stop();

            if(string.IsNullOrWhiteSpace(code))
                return false;

            return await ExchangeTokenAsync(new Dictionary<string, string> {
                { "client_id", Config.ClientId },
                { "client_secret", Config.ClientSecret },
                { "code", code },
                { "grant_type", "authorization_code" }
            });
        }

        /// <summary>
        /// Executes the GetValidAccessTokenAsync operation.
        /// </summary>
        /// <returns>The result of GetValidAccessTokenAsync.</returns>
        private async Task<string?> GetValidAccessTokenAsync() {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if(!string.IsNullOrWhiteSpace(Config.AccessToken) && now < Config.ExpiresAt - 60)
                return Config.AccessToken;

            if(string.IsNullOrWhiteSpace(Config.RefreshToken) || !HasCredentials)
                return null;

            bool refreshed = await ExchangeTokenAsync(new Dictionary<string, string> {
                { "client_id", Config.ClientId },
                { "client_secret", Config.ClientSecret },
                { "refresh_token", Config.RefreshToken },
                { "grant_type", "refresh_token" }
            });

            return refreshed ? Config.AccessToken : null;
        }

        /// <summary>
        /// Executes the ExchangeTokenAsync operation.
        /// </summary>
        /// <param name="Dictionarystring">The Dictionarystring parameter.</param>
        /// <param name="payload">The payload parameter.</param>
        /// <returns>The result of ExchangeTokenAsync.</returns>
        private async Task<bool> ExchangeTokenAsync(Dictionary<string, string> payload) {
            string tokenUrl = new UriBuilder("https", "www.strava.com") {
                Path = "oauth/token"
            }.Uri.ToString();

            HttpResponseMessage response = await httpClient.PostAsync(
                tokenUrl,
                new FormUrlEncodedContent(payload));

            if(!response.IsSuccessStatusCode) {
                string errBody = await response.Content.ReadAsStringAsync();
                LastError = $"Token exchange failed ({(int)response.StatusCode}): {errBody}";
                return false;
            }

            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            Config.AccessToken = root.GetProperty("access_token").GetString() ?? string.Empty;
            Config.RefreshToken = root.GetProperty("refresh_token").GetString() ?? string.Empty;
            Config.ExpiresAt = root.GetProperty("expires_at").GetInt64();
            SaveConfig();
            return true;
        }

        /// <summary>
        /// Retrieves a paginated page of athlete activities from the Strava v3 REST API, automatically
        /// refreshing the OAuth access token first if needed.
        /// </summary>
        /// <param name="page">The 1-based page number to request from Strava's <c>/athlete/activities</c> endpoint (default <c>1</c>).</param>
        /// <param name="perPage">The maximum number of activities to return per page, up to Strava's limit of <c>200</c> (default <c>200</c>).</param>
        /// <returns>
        /// A List of WorkoutSummary of normalized <see cref="WorkoutSummary"/> records on success, or <see langword="null"/>
        /// if authentication or the HTTP request failed (with details recorded in <see cref="LastError"/>).
        /// </returns>
        public async Task<List<WorkoutSummary>?> FetchActivitiesAsync(int page = 1, int perPage = 200) {
            string? token = await GetValidAccessTokenAsync();
            if(string.IsNullOrWhiteSpace(token))
                return null;

            string activitiesUrl = new UriBuilder("https", "www.strava.com") {
                Path = "api/v3/athlete/activities",
                Query = $"page={page}&per_page={perPage}"
            }.Uri.ToString();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                activitiesUrl);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await httpClient.SendAsync(request);
            if(!response.IsSuccessStatusCode) {
                string errBody = await response.Content.ReadAsStringAsync();
                LastError = $"Activities fetch failed ({(int)response.StatusCode}): {errBody}";
                return null;
            }

            string json = await response.Content.ReadAsStringAsync();
            return ParseActivitiesJson(json);
        }

        /// <summary>
        /// Executes the ParseActivitiesJson operation.
        /// </summary>
        /// <param name="json">The json parameter.</param>
        /// <returns>The result of ParseActivitiesJson.</returns>
        private static List<WorkoutSummary> ParseActivitiesJson(string json) {
            var results = new List<WorkoutSummary>();
            using JsonDocument doc = JsonDocument.Parse(json);

            foreach(JsonElement item in doc.RootElement.EnumerateArray()) {
                string stravaId = item.GetProperty("id").GetInt64().ToString();
                string rawStart = item.GetProperty("start_date_local").GetString() ?? string.Empty;
                DateTime startDate = DateTime.TryParse(rawStart, out DateTime parsedDate) ? parsedDate : DateTime.Now;

                double meters = item.TryGetProperty("distance", out JsonElement distProp) ? distProp.GetDouble() : 0;
                int movingSeconds = item.TryGetProperty("moving_time", out JsonElement timeProp) ? timeProp.GetInt32() : 0;
                double elevMeters = item.TryGetProperty("total_elevation_gain", out JsonElement elevProp) ? elevProp.GetDouble() : 0;

                double miles = meters * 0.000621371;
                double mph = movingSeconds > 0 ? miles / (movingSeconds / 3600.0) : 0;
                double pace = miles > 0 ? (movingSeconds / 60.0) / miles : 0;

                string rawSport = item.TryGetProperty("sport_type", out JsonElement sportProp)
                    ? sportProp.GetString() ?? "Other"
                    : "Other";
                string sportName = NormalizeStravaSport(rawSport);

                int avgHr = item.TryGetProperty("average_heartrate", out JsonElement avgHrProp) && avgHrProp.ValueKind == JsonValueKind.Number
                    ? (int)Math.Round(avgHrProp.GetDouble())
                    : 0;
                int maxHr = item.TryGetProperty("max_heartrate", out JsonElement maxHrProp) && maxHrProp.ValueKind == JsonValueKind.Number
                    ? (int)Math.Round(maxHrProp.GetDouble())
                    : 0;

                int rawCadence = item.TryGetProperty("average_cadence", out JsonElement cadProp) && cadProp.ValueKind == JsonValueKind.Number
                    ? (int)Math.Round(cadProp.GetDouble())
                    : 0;
                int cadence = sportName.Equals("Running", StringComparison.OrdinalIgnoreCase)
                    ? rawCadence * 2
: rawCadence;
                int calories = item.TryGetProperty("kilojoules", out JsonElement kjProp) && kjProp.ValueKind == JsonValueKind.Number
                ? (int)Math.Round(kjProp.GetDouble())
                : 0;
                results.Add(new WorkoutSummary {
                    Source = "Strava",
                    StravaActivityId = stravaId,
                    FileName = $"Strava #{stravaId}",
                    FullFilePath = string.Empty,
                    Date = startDate,
                    Sport = sportName,
                    DistanceMiles = Math.Round(miles, 2),
                    Duration = TimeSpan.FromSeconds(movingSeconds),
                    AvgPaceMinPerMile = Math.Round(pace, 2),
                    AvgSpeedMph = Math.Round(mph, 2),
                    AvgHeartRate = avgHr,
                    MaxHeartRate = maxHr,
                    AvgCadence = cadence,
                    TotalAscentFeet = (int)Math.Round(elevMeters * 3.28084),
                    Calories = calories,
                    AerobicTrainingEffect = 0
                });
            }
            return results;
        }

        /// <summary>
        /// Executes the NormalizeStravaSport operation.
        /// </summary>
        /// <param name="stravaSport">The stravaSport parameter.</param>
        /// <returns>The result of NormalizeStravaSport.</returns>
        private static string NormalizeStravaSport(string stravaSport) {
            return stravaSport switch {
                "Run" or "TrailRun" or "VirtualRun" => "Running",
                "Ride" or "VirtualRide" or "GravelRide" or "MountainBikeRide" or "EBikeRide" => "Cycling",
                "Swim" => "Swimming",
                "Walk" => "Walking",
                "Hike" => "Hiking",
                "WeightTraining" or "Workout" => "Strength Training",
                _ => stravaSport
            };
        }
    }
}





